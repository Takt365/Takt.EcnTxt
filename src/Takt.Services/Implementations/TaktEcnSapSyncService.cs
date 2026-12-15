// ========================================
// 项目名称：节拍·Takt.EcnTxt
// 命名空间：Takt.Services
// 文件名称：TaktEcnSapSyncService.cs
// 创建时间：2026-12-15
// 创建人：Takt365(Cursor AI)
// 功能描述：将源表字段同步到 PP_SapEcn / PP_SapEcnSub（子表分批）。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Globalization;
using SqlSugar;
using Takt.Infrastructure.Db;
using Takt.Models.Dtos;
using Takt.Models.Entities;
using Takt.Models.Options;
using Takt.Models.Security;
using Takt.Services.Interfaces;

namespace Takt.Services;

/// <summary>
/// 设变 DB 同步服务。
/// </summary>
/// <remarks>
/// 主表按 <c>D_SAP_ZPABD_Z001</c> Upsert；子表按业务键（设变号+物料/位置）按行 Upsert，
/// 未再出现的有效旧行软删。
/// </remarks>
public sealed class TaktEcnSapSyncService : ITaktEcnSapSyncService
{
    private readonly ITaktHostInfoService _hostInfoService;
    private readonly TaktImportOptions _importOptions;

    /// <summary>
    /// 构造函数。
    /// </summary>
    /// <param name="hostInfoService">本机信息（登录用户等）。</param>
    /// <param name="importOptions">批大小与明细上限。</param>
    public TaktEcnSapSyncService(ITaktHostInfoService hostInfoService, TaktImportOptions importOptions)
    {
        _hostInfoService = hostInfoService;
        _importOptions = importOptions ?? throw new ArgumentNullException(nameof(importOptions));
    }

    /// <summary>
    /// 将预览数据同步写入 PP_SapEcn / PP_SapEcnSub。
    /// </summary>
    /// <param name="preview">预览结果。</param>
    /// <param name="connectionString">目标库连接串。</param>
    /// <param name="cancellationToken">取消令牌。</param>
    /// <returns>同步统计结果。</returns>
    public async Task<TaktEcnImportResult> SyncAsync(
        TaktEcnPreviewResult preview,
        string connectionString,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(connectionString))
            throw new InvalidOperationException("数据库连接字符串不能为空。");

        TaktResourceGuard.EnsureExecutionStack();
        var analysis = TaktEcnExclusionAnalyzer.Analyze(preview);
        var batchSize = _importOptions.LineWriteBatchSize < 100 ? 5_000 : _importOptions.LineWriteBatchSize;
        var detailMax = _importOptions.LineDetailLogMaxRows < 0 ? 0 : _importOptions.LineDetailLogMaxRows;
        TaktResourceGuard.EnsureFreeMemoryForRows(
            analysis.ValidHeaders.Count + Math.Min(analysis.ValidLineCount, batchSize),
            bytesPerRow: 1024);

        using var db = new TaktDbContext(connectionString);
        db.InitDb(false);
        var client = db.Client;

        var result = new TaktEcnImportResult
        {
            Target = "PP_SapEcn / PP_SapEcnSub"
        };
        result.Exclusions = analysis.Exclusions;
        result.LineSkippedNoHeader = analysis.Exclusions.Count(x => x.SourceTable == "子表");

        var syncedCodes = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var lineReplaceByCode = new Dictionary<string, TaktEcnLineReplaceDetail>(StringComparer.OrdinalIgnoreCase);
        var now = DateTime.Now;
        var host = _hostInfoService.GetCurrent();
        var operatorName = Truncate(host.UserDisplayName, 50) ?? string.Empty;

        await client.Ado.BeginTranAsync();
        try
        {
            var headerIndex = 0;
            foreach (var row in analysis.ValidHeaders)
            {
                headerIndex++;
                TaktResourceGuard.EnsureExecutionStackEvery(headerIndex);
                cancellationToken.ThrowIfCancellationRequested();
                await UpsertHeaderAsync(client, row, now, operatorName, result);
                syncedCodes.Add(TaktEcnExclusionAnalyzer.NormalizeEcCode(row.SourceEcCode));
            }

            await UpsertSapLinesAsync(
                client,
                preview,
                analysis,
                syncedCodes,
                lineReplaceByCode,
                result,
                batchSize,
                detailMax,
                now,
                operatorName,
                cancellationToken);

            foreach (var replace in lineReplaceByCode.Values)
            {
                if (replace.DetailsTruncated)
                {
                    replace.OldLines.Clear();
                    replace.NewLines.Clear();
                }
            }

            result.LineReplacements.AddRange(lineReplaceByCode.Values);
            await client.Ado.CommitTranAsync();
            result.Messages.Add(
                $"同步设变DB：主表新增 {result.HeaderInserted}，更新 {result.HeaderUpdated}；" +
                $"子表新增 {result.LineInserted}，更新 {result.LineUpdated}，软删 {result.LineDeleted}；" +
                $"排除 {result.Exclusions.Count} 条。");
            if (result.HeaderInsertedCodes.Count > 0)
                result.Messages.Add("新增设变号：" + string.Join(", ", result.HeaderInsertedCodes));
            if (result.HeaderUpdatedCodes.Count > 0)
                result.Messages.Add("更新设变号：" + string.Join(", ", result.HeaderUpdatedCodes));
            foreach (var change in result.HeaderChanges.Where(x => x.Action == "update"))
                result.Messages.Add($"设变 {change.SourceEcCode} 变更列数：{change.ChangedFieldCount}");
            return result;
        }
        catch
        {
            await client.Ado.RollbackTranAsync();
            throw;
        }
    }

    /// <summary>
    /// 子表按业务键 Upsert；未命中的有效旧行软删。
    /// </summary>
    /// <remarks>
    /// 业务键：设变号 + 主物料 + 上阶 + 旧物料 + 旧位置 + 新物料 + 新位置。
    /// </remarks>
    private static async Task UpsertSapLinesAsync(
        ISqlSugarClient client,
        TaktEcnPreviewResult preview,
        TaktEcnExclusionAnalysis analysis,
        HashSet<string> syncedCodes,
        IDictionary<string, TaktEcnLineReplaceDetail> lineReplaceByCode,
        TaktEcnImportResult result,
        int batchSize,
        int detailMax,
        DateTime now,
        string operatorName,
        CancellationToken cancellationToken)
    {
        if (syncedCodes.Count == 0)
            return;

        var codeList = syncedCodes.ToList();
        var existingAll = await client.Queryable<TaktPpSapEcnSub>()
            .Where(x => codeList.Contains(x.D_SAP_ZPABD_S001!))
            .ToListAsync();

        // EC → 业务键 → 行（优先未删）
        var byEc = new Dictionary<string, Dictionary<string, TaktPpSapEcnSub>>(StringComparer.OrdinalIgnoreCase);
        foreach (var line in existingAll)
        {
            var ec = TaktEcnExclusionAnalyzer.NormalizeEcCode(line.D_SAP_ZPABD_S001);
            if (ec.Length == 0)
                continue;

            if (!byEc.TryGetValue(ec, out var byKey))
            {
                byKey = new Dictionary<string, TaktPpSapEcnSub>(StringComparer.Ordinal);
                byEc[ec] = byKey;
            }

            var key = BuildSapLineKey(line);
            if (!byKey.TryGetValue(key, out var prev)
                || (prev.IsDelete != 0 && line.IsDelete == 0))
            {
                byKey[key] = line;
            }
        }

        foreach (var ecCode in syncedCodes)
        {
            byEc.TryGetValue(ecCode, out var map);
            var activeCount = map?.Values.Count(x => x.IsDelete == 0) ?? 0;
            if (!lineReplaceByCode.TryGetValue(ecCode, out var replace))
            {
                replace = new TaktEcnLineReplaceDetail { SourceEcCode = ecCode };
                lineReplaceByCode[ecCode] = replace;
            }

            replace.OldLineCount = activeCount;
            if (activeCount > 0 && activeCount <= detailMax && map is not null)
            {
                foreach (var old in map.Values.Where(x => x.IsDelete == 0).Take(detailMax))
                    replace.OldLines.Add(TaktEcnChangeLog.SapLineMap(old));
            }
            else if (activeCount > detailMax)
            {
                replace.DetailsTruncated = true;
            }
        }

        var inserts = new List<TaktPpSapEcnSub>(batchSize);
        var updates = new List<TaktPpSapEcnSub>(batchSize);
        var matchedGuids = new HashSet<Guid>();
        var lineIndex = 0;

        async Task FlushAsync()
        {
            if (inserts.Count > 0)
            {
                await client.Insertable(inserts).ExecuteCommandAsync();
                result.LineInserted += inserts.Count;
                inserts.Clear();
            }

            if (updates.Count > 0)
            {
                await client.Updateable(updates)
                    .IgnoreColumns(x => new
                    {
                        x.Remark,
                        x.Creator,
                        x.CreateTime
                    })
                    .ExecuteCommandAsync();
                result.LineUpdated += updates.Count;
                updates.Clear();
            }
        }

        foreach (var row in preview.Lines)
        {
            lineIndex++;
            TaktResourceGuard.EnsureExecutionStackEvery(lineIndex);
            cancellationToken.ThrowIfCancellationRequested();

            var code = TaktEcnExclusionAnalyzer.NormalizeEcCode(row.SourceEcCode);
            if (code.Length == 0 || !analysis.ValidEcCodes.Contains(code))
                continue;
            if (!string.IsNullOrWhiteSpace(row.ParseMessage))
                continue;
            if (!syncedCodes.Contains(code))
                continue;

            if (!lineReplaceByCode.TryGetValue(code, out var replace))
            {
                replace = new TaktEcnLineReplaceDetail { SourceEcCode = code };
                lineReplaceByCode[code] = replace;
            }

            var key = BuildSapLineKey(row);
            replace.NewLineCount++;

            if (byEc.TryGetValue(code, out var byKey) && byKey.TryGetValue(key, out var existing))
            {
                ApplyLine(existing, row, now, operatorName, isNew: false);
                existing.IsDelete = 0;
                updates.Add(existing);
                matchedGuids.Add(existing.Guid);
                if (!replace.DetailsTruncated && replace.NewLines.Count < detailMax)
                    replace.NewLines.Add(TaktEcnChangeLog.SapLineMap(existing));
            }
            else
            {
                var entity = MapLine(row, now, operatorName);
                inserts.Add(entity);
                if (!replace.DetailsTruncated && replace.NewLines.Count < detailMax)
                    replace.NewLines.Add(TaktEcnChangeLog.SapLineMap(entity));
            }

            if (replace.NewLineCount > detailMax)
                replace.DetailsTruncated = true;

            if (inserts.Count + updates.Count >= batchSize)
                await FlushAsync();
        }

        await FlushAsync();

        var orphans = existingAll
            .Where(x => x.IsDelete == 0 && !matchedGuids.Contains(x.Guid))
            .ToList();
        if (orphans.Count == 0)
            return;

        foreach (var orphan in orphans)
        {
            orphan.IsDelete = 1;
            orphan.Modifier = operatorName;
            orphan.ModifyTime = now;
        }

        for (var i = 0; i < orphans.Count; i += batchSize)
        {
            var chunk = orphans.Skip(i).Take(batchSize).ToList();
            await client.Updateable(chunk)
                .UpdateColumns(x => new
                {
                    x.IsDelete,
                    x.Modifier,
                    x.ModifyTime
                })
                .ExecuteCommandAsync();
            result.LineDeleted += chunk.Count;
        }
    }

    /// <summary>
    /// 主表按设变号存在则更新、不存在则新增。
    /// </summary>
    private static async Task UpsertHeaderAsync(
        ISqlSugarClient client,
        TaktEcnHeaderRow row,
        DateTime now,
        string operatorName,
        TaktEcnImportResult result)
    {
        var existing = await client.Queryable<TaktPpSapEcn>()
            .Where(x => x.D_SAP_ZPABD_Z001 == row.SourceEcCode)
            .OrderBy(x => x.IsDelete)
            .FirstAsync();

        if (existing is null)
        {
            var entity = MapHeader(row, now, operatorName, isNew: true);
            await client.Insertable(entity).ExecuteCommandAsync();
            result.HeaderInserted++;
            result.HeaderInsertedCodes.Add(row.SourceEcCode);
            var insertFields = TaktEcnChangeLog.SapHeaderInsert(entity);
            result.HeaderChanges.Add(new TaktEcnHeaderChangeDetail
            {
                Action = "insert",
                SourceEcCode = row.SourceEcCode,
                ChangedFieldCount = insertFields.Count(x => x.Changed),
                Fields = insertFields
            });
            return;
        }

        var oldSnapshot = TaktEcnChangeLog.SapHeaderMap(existing);
        ApplyHeader(existing, row, now, operatorName, isNew: false);
        existing.IsDelete = 0;
        await client.Updateable(existing)
            .IgnoreColumns(x => new
            {
                x.Remark,
                x.Creator,
                x.CreateTime
            })
            .ExecuteCommandAsync();
        result.HeaderUpdated++;
        result.HeaderUpdatedCodes.Add(row.SourceEcCode);
        var fields = TaktEcnChangeLog.SapHeaderUpdate(oldSnapshot, existing);
        result.HeaderChanges.Add(new TaktEcnHeaderChangeDetail
        {
            Action = "update",
            SourceEcCode = row.SourceEcCode,
            ChangedFieldCount = fields.Count(x => x.Changed),
            Fields = fields
        });
    }

    /// <summary>
    /// 预览主表行 → PP_SapEcn。
    /// </summary>
    private static TaktPpSapEcn MapHeader(TaktEcnHeaderRow row, DateTime now, string operatorName, bool isNew)
    {
        var entity = new TaktPpSapEcn { Guid = Guid.NewGuid() };
        ApplyHeader(entity, row, now, operatorName, isNew);
        return entity;
    }

    /// <summary>
    /// 写入主表业务列与审计列（与 DDL / FieldMap 一一对应）。
    /// </summary>
    private static void ApplyHeader(
        TaktPpSapEcn entity,
        TaktEcnHeaderRow row,
        DateTime now,
        string operatorName,
        bool isNew)
    {
        entity.D_SAP_ZPABD_Z001 = Truncate(row.SourceEcCode, 6);
        entity.D_SAP_ZPABD_Z002 = Truncate(row.SourceModel, 40);
        entity.D_SAP_ZPABD_Z003 = Truncate(row.SourceTitle, 40);
        entity.D_SAP_ZPABD_Z004 = Truncate(row.SourceStatus, 40);
        entity.D_SAP_ZPABD_Z005 = row.SourceIssueDate.ToString("yyyyMMdd", CultureInfo.InvariantCulture);
        entity.D_SAP_ZPABD_Z006 = Truncate(row.SourceTcjOwner, 40);
        entity.D_SAP_ZPABD_Z007 = Truncate(row.SourceTcjDependency, 20);
        entity.D_SAP_ZPABD_Z008 = Truncate(row.SourceEcMeeting, 20);
        entity.D_SAP_ZPABD_Z009 = Truncate(row.SourcePpCode, 10);
        entity.D_SAP_ZPABD_Z010 = Truncate(row.SourceTechnicalNoticeCode, 10);
        entity.D_SAP_ZPABD_Z011 = Truncate(row.SourceImplementation, 40);
        entity.D_SAP_ZPABD_Z012 = Truncate(row.SourceMainChangeReason, 40);
        entity.D_SAP_ZPABD_Z013 = Truncate(row.SourceSecondaryChangeReason, 40);
        entity.D_SAP_ZPABD_Z014 = Truncate(row.SourceSafetyRegulation, 40);
        entity.D_SAP_ZPABD_Z015 = Truncate(row.SourceProgressStatus, 40);
        entity.D_SAP_ZPABD_Z016 = Truncate(row.SourceSerialNumberControl, 40);
        entity.D_SAP_ZPABD_Z017 = Truncate(row.SourceCustomerApproval, 40);
        entity.D_SAP_ZPABD_Z018 = Truncate(row.SourceServiceManualRevision, 40);
        entity.D_SAP_ZPABD_Z019 = Truncate(row.SourceUserManualRevision, 40);
        entity.D_SAP_ZPABD_Z020 = Truncate(row.SourcePromotionManualRevision, 40);
        entity.D_SAP_ZPABD_Z021 = Truncate(row.SourceStandardDocumentRevision, 40);
        entity.D_SAP_ZPABD_Z022 = Truncate(row.SourceInformationRelease, 40);
        entity.D_SAP_ZPABD_Z023 = Truncate(row.SourceCostChange, 40);
        entity.D_SAP_ZPABD_Z024 = Truncate(FormatDecimal(row.SourceUnitCost), 40);
        entity.D_SAP_ZPABD_Z025 = Truncate(FormatDecimal(row.SourceToolingModificationCost), 13);
        entity.D_SAP_ZPABD_Z026 = Truncate(row.SourceRelatedDrawing, 210);
        entity.D_SAP_ZPABD_Z027 = Truncate(row.SourceEcContent, 4000);
        entity.IsDelete = 0;

        if (isNew)
        {
            entity.Creator = operatorName;
            entity.CreateTime = now;
            entity.Modifier = null;
            entity.ModifyTime = null;
        }
        else
        {
            entity.Modifier = operatorName;
            entity.ModifyTime = now;
        }
    }

    /// <summary>
    /// 预览子表行 → 新 PP_SapEcnSub。
    /// </summary>
    private static TaktPpSapEcnSub MapLine(TaktEcnLineRow row, DateTime now, string operatorName)
    {
        var entity = new TaktPpSapEcnSub { Guid = Guid.NewGuid() };
        ApplyLine(entity, row, now, operatorName, isNew: true);
        return entity;
    }

    /// <summary>
    /// 写入子表业务列与审计列。
    /// </summary>
    private static void ApplyLine(
        TaktPpSapEcnSub entity,
        TaktEcnLineRow row,
        DateTime now,
        string operatorName,
        bool isNew)
    {
        entity.D_SAP_ZPABD_S001 = Truncate(row.SourceEcCode, 6);
        entity.D_SAP_ZPABD_S002 = Truncate(TaktEcnMaterialCodeNormalizer.NormalizeRequired(row.SourceRootMaterialCode), 20);
        entity.D_SAP_ZPABD_S003 = Truncate(TaktEcnMaterialCodeNormalizer.NormalizeRequired(row.SourceParentMaterialCode), 20);
        entity.D_SAP_ZPABD_S004 = Truncate(TaktEcnMaterialCodeNormalizer.Normalize(row.SourceOldMaterialCode), 20);
        entity.D_SAP_ZPABD_S005 = Truncate(row.SourceOldMaterialDescription, 40);
        entity.D_SAP_ZPABD_S006 = row.SourceOldUsageQuantity ?? 0m;
        entity.D_SAP_ZPABD_S007 = Truncate(row.SourceOldItemPosition, 120);
        entity.D_SAP_ZPABD_S008 = Truncate(TaktEcnMaterialCodeNormalizer.Normalize(row.SourceNewMaterialCode), 20);
        entity.D_SAP_ZPABD_S009 = Truncate(row.SourceNewMaterialDescription, 40);
        entity.D_SAP_ZPABD_S010 = row.SourceNewUsageQuantity ?? 0m;
        entity.D_SAP_ZPABD_S011 = Truncate(row.SourceNewItemPosition, 120);
        entity.D_SAP_ZPABD_S012 = Truncate(row.SourceBomCode, 4);
        entity.D_SAP_ZPABD_S013 = Truncate(row.SourceCompatibility, 4);
        entity.D_SAP_ZPABD_S014 = Truncate(row.Source2ndVendor, 4);
        entity.D_SAP_ZPABD_S015 = Truncate(row.SourceInstruction, 4);
        entity.D_SAP_ZPABD_S016 = Truncate(row.SourceOldPartDisposition, 4);
        entity.D_SAP_ZPABD_S017 = row.SourceBomValidFrom?.ToString("yyyyMMdd", CultureInfo.InvariantCulture);
        entity.IsDelete = 0;

        if (isNew)
        {
            entity.Creator = operatorName;
            entity.CreateTime = now;
            entity.Modifier = null;
            entity.ModifyTime = null;
        }
        else
        {
            entity.Modifier = operatorName;
            entity.ModifyTime = now;
        }
    }

    /// <summary>
    /// 同步子表业务键（不含数量等易变字段）。
    /// </summary>
    private static string BuildSapLineKey(TaktEcnLineRow row)
        => string.Join(
            '\u001f',
            TaktEcnExclusionAnalyzer.NormalizeEcCode(row.SourceEcCode),
            NormKey(TaktEcnMaterialCodeNormalizer.NormalizeRequired(row.SourceRootMaterialCode)),
            NormKey(TaktEcnMaterialCodeNormalizer.NormalizeRequired(row.SourceParentMaterialCode)),
            NormKey(TaktEcnMaterialCodeNormalizer.Normalize(row.SourceOldMaterialCode)),
            NormKey(row.SourceOldItemPosition),
            NormKey(TaktEcnMaterialCodeNormalizer.Normalize(row.SourceNewMaterialCode)),
            NormKey(row.SourceNewItemPosition));

    /// <summary>
    /// 库中子表业务键。
    /// </summary>
    private static string BuildSapLineKey(TaktPpSapEcnSub line)
        => string.Join(
            '\u001f',
            TaktEcnExclusionAnalyzer.NormalizeEcCode(line.D_SAP_ZPABD_S001),
            NormKey(line.D_SAP_ZPABD_S002),
            NormKey(line.D_SAP_ZPABD_S003),
            NormKey(line.D_SAP_ZPABD_S004),
            NormKey(line.D_SAP_ZPABD_S007),
            NormKey(line.D_SAP_ZPABD_S008),
            NormKey(line.D_SAP_ZPABD_S011));

    /// <summary>
    /// 业务键字段规范化。
    /// </summary>
    private static string NormKey(string? value)
        => string.IsNullOrWhiteSpace(value) ? string.Empty : value.Trim().ToUpperInvariant();

    /// <summary>
    /// decimal → 不变区域文化字符串（写入 nvarchar 成本列）。
    /// </summary>
    private static string FormatDecimal(decimal value)
        => value.ToString("0.##", CultureInfo.InvariantCulture);

    /// <summary>
    /// 按目标列长度截断；空串返回 null。
    /// </summary>
    private static string? Truncate(string? value, int maxLength)
    {
        if (string.IsNullOrWhiteSpace(value))
            return null;

        var trimmed = value.Trim();
        return trimmed.Length <= maxLength ? trimmed : trimmed[..maxLength];
    }
}
