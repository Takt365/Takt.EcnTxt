// ========================================
// 项目名称：节拍·Takt.EcnTxt
// 命名空间：Takt.Services.Implementations.Biz
// 文件名称：TaktEcnImportService.cs
// 创建时间：2026-12-14
// 创建人：Takt365(Cursor AI)
// 功能描述：将预览数据写入 Takt_Wpf_EcnTxt_EcHeader / Takt_Wpf_EcnTxt_EcLine（子表分批）。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Helpers;
using SqlSugar;
using Takt.Services.Validators;
using Takt.Models.Common;
using Takt.Models.Dtos.Auth;
using Takt.Models.Dtos.Biz;
using Takt.Models.Entities;
using Takt.Models.Entities.Auth;
using Takt.Models.Entities.Biz;
using Takt.Models.Options;
using Takt.Models.Security;
using Takt.Services.Interfaces.Auth;
using Takt.Services.Interfaces.Biz;

using Takt.Models.Repositories;

namespace Takt.Services.Implementations.Biz;

/// <summary>
/// TXT 导入服务。
/// </summary>
/// <remarks>
/// 主表按 SourceEcCode Upsert；子表按 SourceEcHeaderId + LineNumber 按行 Upsert，
/// 未再出现的有效旧行软删。仅写入 Takt_Wpf_EcnTxt_*。
/// </remarks>
public sealed class TaktEcnImportService : ITaktEcnImportService
{
    private readonly ITaktHostInfoService _hostInfoService;
    private readonly TaktImportOptions _importOptions;
    private readonly TaktDbOptions _dbOptions;
    private readonly ITaktDbContext _dbContext;
    private readonly ITaktRepository<TaktSourceEcHeader> _headerRepository;
    private readonly ITaktRepository<TaktSourceEcLine> _lineRepository;

    /// <summary>
    /// 构造函数。
    /// </summary>
    /// <param name="hostInfoService">
    /// 本机信息（计算机名 / IP）。
    /// </param>
    /// <param name="importOptions">
    /// 导入批大小与明细上限。
    /// </param>
    /// <param name="dbOptions">
    /// 数据库配置，含 Database:DbType。
    /// </param>
    /// <param name="dbContext">
    /// 全局唯一数据上下文。
    /// </param>
    /// <param name="headerRepository">
    /// 设变主表仓储。
    /// </param>
    /// <param name="lineRepository">
    /// 设变子表仓储。
    /// </param>
    public TaktEcnImportService(
        ITaktHostInfoService hostInfoService,
        TaktImportOptions importOptions,
        TaktDbOptions dbOptions,
        ITaktDbContext dbContext,
        ITaktRepository<TaktSourceEcHeader> headerRepository,
        ITaktRepository<TaktSourceEcLine> lineRepository)
    {
        _hostInfoService = hostInfoService;
        _importOptions = importOptions ?? throw new ArgumentNullException(nameof(importOptions));
        _dbOptions = dbOptions ?? throw new ArgumentNullException(nameof(dbOptions));
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        _headerRepository = headerRepository ?? throw new ArgumentNullException(nameof(headerRepository));
        _lineRepository = lineRepository ?? throw new ArgumentNullException(nameof(lineRepository));
    }

    /// <summary>
    /// 将预览数据写入 MSSQL：主表按设变号 Upsert；子表按 HeaderId+LineNumber 按行 Upsert。
    /// </summary>
    /// <param name="preview">
    /// 预览结果。
    /// </param>
    /// <param name="scope">
    /// 导入范围（连接串、InitDb）。
    /// </param>
    /// <param name="cancellationToken">
    /// 取消令牌。
    /// </param>
    /// <returns>
    /// 导入统计结果。
    /// </returns>
    public async Task<TaktEcnImportResultDto> ImportAsync(
        TaktEcnPreviewDto preview,
        TaktEcnImportScopeDto scope,
        CancellationToken cancellationToken = default)
    {
        if (TaktStringHelper.IsNullOrWhiteSpace(_dbOptions.ConnectionString))
            throw new InvalidOperationException("ui.text.thedatabaseconnectionstringcannotbeempty.required");

        TaktResourceGuard.EnsureExecutionStack();
        var analysis = TaktEcnExclusionAnalyzer.Analyze(preview);
        var batchSize = _importOptions.LineWriteBatchSize < 100 ? 5_000 : _importOptions.LineWriteBatchSize;
        var detailMax = _importOptions.LineDetailLogMaxRows < 0 ? 0 : _importOptions.LineDetailLogMaxRows;
        TaktResourceGuard.EnsureFreeMemoryForRows(
            analysis.ValidHeaders.Count + Math.Min(analysis.ValidLineCount, batchSize),
            bytesPerRow: 1024);

        _dbContext.InitDb(scope.InitDb);

        var result = new TaktEcnImportResultDto
        {
            Target = "Takt_Wpf_EcnTxt_EcHeader / Takt_Wpf_EcnTxt_EcLine"
        };
        result.Exclusions = analysis.Exclusions;
        result.LineSkippedNoHeader = analysis.Exclusions.Count(x => x.SourceTable == "ui.text.subtable.label");

        var headerIdMap = new Dictionary<string, long>(StringComparer.OrdinalIgnoreCase);
        var lineReplaceByCode = new Dictionary<string, TaktEcnLineReplaceDto>(StringComparer.OrdinalIgnoreCase);
        var now = DateTime.Now;
        var host = _hostInfoService.GetCurrent();
        var createdBy = TaktActor.Current;
        var ipAddr = host.LocalIpv4Addresses;

        _headerRepository.BeginTran();
        try
        {
            var headerIndex = 0;
            foreach (var row in analysis.ValidHeaders)
            {
                headerIndex++;
                TaktResourceGuard.EnsureExecutionStackEvery(headerIndex);
                cancellationToken.ThrowIfCancellationRequested();
                await UpsertEntityHeaderAsync(row, now, createdBy, ipAddr, headerIdMap, result).ConfigureAwait(false);
            }

            await UpsertEntityLinesAsync(
                preview,
                analysis,
                headerIdMap,
                lineReplaceByCode,
                result,
                batchSize,
                detailMax,
                now,
                createdBy,
                ipAddr,
                cancellationToken).ConfigureAwait(false);

            foreach (var replace in lineReplaceByCode.Values)
            {
                if (replace.DetailsTruncated)
                {
                    replace.OldLines.Clear();
                    replace.NewLines.Clear();
                }
            }

            result.LineReplacements.AddRange(lineReplaceByCode.Values);
            _headerRepository.CommitTran();
            result.Messages.Add(
                TaktUiRuntime.Fill(
                    "ui.text.addresultheaderinsertedtothemaintableandb4c13b.message",
                    ("result.HeaderInserted", result.HeaderInserted.ToString()),
                    ("result.HeaderUpdated", result.HeaderUpdated.ToString())) +
                TaktUiRuntime.Fill(
                    "ui.text.subtableaddsresultlineinsertedupdatesreseaad0e.message",
                    ("result.LineInserted", result.LineInserted.ToString()),
                    ("result.LineUpdated", result.LineUpdated.ToString()),
                    ("result.LineDeleted", result.LineDeleted.ToString())) +
                TaktUiRuntime.Fill(
                    "ui.text.excluderesultexclusionscountitems.message",
                    ("result.Exclusions.Count", result.Exclusions.Count.ToString())));
            if (result.HeaderInsertedCodes.Count > 0)
                result.Messages.Add("ui.text.newlyaddednumberchange.message" + string.Join(", ", result.HeaderInsertedCodes));
            if (result.HeaderUpdatedCodes.Count > 0)
                result.Messages.Add("ui.text.updatesettingnumber2.message" + string.Join(", ", result.HeaderUpdatedCodes));
            foreach (var change in result.HeaderChanges.Where(x => x.Action == "update"))
                result.Messages.Add(TaktUiRuntime.Fill(
                    "ui.text.setchangesourceeccodetochangethenumberof2a9d76.message",
                    ("change.SourceEcCode", change.SourceEcCode),
                    ("change.ChangedFieldCount", change.ChangedFieldCount.ToString())));
            return result;
        }
        catch
        {
            _headerRepository.RollbackTran();
            throw;
        }
    }

    /// <summary>
    /// 主表按 SourceEcCode Upsert（含复活软删行）。
    /// </summary>
    private async Task UpsertEntityHeaderAsync(
        TaktEcnHeaderPreviewDto row,
        DateTime now,
        string createdBy,
        string ipAddr,
        IDictionary<string, long> headerIdMap,
        TaktEcnImportResultDto result)
    {
        var existing = (await _headerRepository.GetListAsync(x => x.SourceEcCode == row.SourceEcCode, true).ConfigureAwait(false))
            .OrderBy(x => x.IsDeleted)
            .FirstOrDefault();

        if (existing is null)
        {
            var entity = MapHeader(row, now, createdBy, ipAddr, isNew: true);
            entity.Id = SnowFlakeSingle.Instance.NextId();
            entity.IsDeleted = 0;
            TaktDtoValidator.EnsureEntityValid<TaktSourceEcHeaderImportDto>(entity);
            try
            {
                await _headerRepository.CreateAsync(entity).ConfigureAwait(false);
            }
            catch (InvalidOperationException ex)
            {
                throw new InvalidOperationException(
                    row.SourceEcCode + " " + ex.Message,
                    ex);
            }
            headerIdMap[row.SourceEcCode] = entity.Id;
            result.HeaderInserted++;
            result.HeaderInsertedCodes.Add(row.SourceEcCode);
            var insertFields = TaktEcnChangeLog.HeaderInsert(row);
            result.HeaderChanges.Add(new TaktEcnHeaderChangeDto
            {
                Action = "insert",
                SourceEcCode = row.SourceEcCode,
                ChangedFieldCount = insertFields.Count(x => x.Changed),
                Fields = insertFields
            });
            return;
        }

        var oldSnapshot = CloneHeaderBusiness(existing);
        var fields = TaktEcnChangeLog.HeaderUpdate(oldSnapshot, row);

        ApplyHeader(existing, row, now, createdBy, ipAddr, isNew: false);
        existing.IsDeleted = 0;
        existing.DeletedBy = null;
        existing.DeletedIpAddr = null;
        existing.DeletedAt = null;
        TaktDtoValidator.EnsureEntityValid<TaktSourceEcHeaderImportDto>(existing);
        try
        {
            await _headerRepository.UpdateAsync(existing).ConfigureAwait(false);
        }
        catch (InvalidOperationException ex)
        {
            throw new InvalidOperationException(
                row.SourceEcCode + " " + ex.Message,
                ex);
        }

        headerIdMap[row.SourceEcCode] = existing.Id;
        result.HeaderUpdated++;
        result.HeaderUpdatedCodes.Add(row.SourceEcCode);
        result.HeaderChanges.Add(new TaktEcnHeaderChangeDto
        {
            Action = "update",
            SourceEcCode = row.SourceEcCode,
            ChangedFieldCount = fields.Count(x => x.Changed),
            Fields = fields
        });
    }

    /// <summary>
    /// 子表按 HeaderId + LineNumber 按行 Upsert；未命中的有效旧行软删。
    /// </summary>
    private async Task UpsertEntityLinesAsync(
        TaktEcnPreviewDto preview,
        TaktEcnExclusionAnalysisDto analysis,
        IReadOnlyDictionary<string, long> headerIdMap,
        IDictionary<string, TaktEcnLineReplaceDto> lineReplaceByCode,
        TaktEcnImportResultDto result,
        int batchSize,
        int detailMax,
        DateTime now,
        string createdBy,
        string ipAddr,
        CancellationToken cancellationToken)
    {
        var headerIds = headerIdMap.Values.Distinct().ToList();
        if (headerIds.Count == 0)
            return;

        var existingAll = await _lineRepository.GetListAsync(x => headerIds.Contains(x.SourceEcHeaderId), true).ConfigureAwait(false);

        // HeaderId → LineNumber → 行（优先未删）
        var byHeader = new Dictionary<long, Dictionary<int, TaktSourceEcLine>>();
        foreach (var line in existingAll)
        {
            if (!byHeader.TryGetValue(line.SourceEcHeaderId, out var byLineNo))
            {
                byLineNo = new Dictionary<int, TaktSourceEcLine>();
                byHeader[line.SourceEcHeaderId] = byLineNo;
            }

            if (!byLineNo.TryGetValue(line.LineNumber, out var prev)
                || (prev.IsDeleted != 0 && line.IsDeleted == 0))
            {
                byLineNo[line.LineNumber] = line;
            }
        }

        foreach (var (code, headerId) in headerIdMap)
        {
            byHeader.TryGetValue(headerId, out var map);
            var activeCount = map?.Values.Count(x => x.IsDeleted == 0) ?? 0;
            if (!lineReplaceByCode.TryGetValue(code, out var replace))
            {
                replace = new TaktEcnLineReplaceDto { SourceEcCode = code };
                lineReplaceByCode[code] = replace;
            }

            replace.OldLineCount = activeCount;
            if (activeCount > 0 && activeCount <= detailMax && map is not null)
            {
                foreach (var old in map.Values.Where(x => x.IsDeleted == 0).OrderBy(x => x.LineNumber).Take(detailMax))
                    replace.OldLines.Add(TaktEcnChangeLog.LineMap(old));
            }
            else if (activeCount > detailMax)
            {
                replace.DetailsTruncated = true;
            }
        }

        var inserts = new List<TaktSourceEcLine>(batchSize);
        var updates = new List<TaktSourceEcLine>(batchSize);
        var matchedIds = new HashSet<long>();
        var lineNumberMap = new Dictionary<long, int>();
        var lineIndex = 0;

        async Task FlushAsync()
        {
            if (inserts.Count > 0)
            {
                await _lineRepository.CreateRangeAsync(inserts).ConfigureAwait(false);
                result.LineInserted += inserts.Count;
                inserts.Clear();
            }

            if (updates.Count > 0)
            {
                await _lineRepository.UpdateRangeAsync(updates).ConfigureAwait(false);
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
            if (!TaktStringHelper.IsNullOrWhiteSpace(row.ParseMessage))
                continue;
            if (!headerIdMap.TryGetValue(row.SourceEcCode, out var headerId)
                && !headerIdMap.TryGetValue(code, out headerId))
                continue;

            lineNumberMap.TryGetValue(headerId, out var lineNumber);
            lineNumber += 10;
            lineNumberMap[headerId] = lineNumber;

            if (!lineReplaceByCode.TryGetValue(code, out var replace))
            {
                replace = new TaktEcnLineReplaceDto { SourceEcCode = code };
                lineReplaceByCode[code] = replace;
            }

            replace.NewLineCount++;
            if (!replace.DetailsTruncated && replace.NewLines.Count < detailMax)
                replace.NewLines.Add(TaktEcnChangeLog.LineMap(row));
            else if (replace.NewLineCount > detailMax)
                replace.DetailsTruncated = true;

            if (byHeader.TryGetValue(headerId, out var byLineNo)
                && byLineNo.TryGetValue(lineNumber, out var existing))
            {
                ApplyLine(existing, row, headerId, lineNumber, now, createdBy, ipAddr, isNew: false);
                existing.IsDeleted = 0;
                existing.DeletedBy = null;
                existing.DeletedIpAddr = null;
                existing.DeletedAt = null;
                TaktDtoValidator.EnsureEntityValid<TaktSourceEcLineImportDto>(existing);
                updates.Add(existing);
                matchedIds.Add(existing.Id);
            }
            else
            {
                var line = MapLine(row, headerId, lineNumber, now, createdBy, ipAddr);
                TaktDtoValidator.EnsureEntityValid<TaktSourceEcLineImportDto>(line);
                inserts.Add(line);
            }

            if (inserts.Count + updates.Count >= batchSize)
                await FlushAsync().ConfigureAwait(false);
        }

        await FlushAsync().ConfigureAwait(false);

        var orphans = existingAll
            .Where(x => x.IsDeleted == 0 && !matchedIds.Contains(x.Id))
            .ToList();
        if (orphans.Count == 0)
            return;

        foreach (var orphan in orphans)
        {
            orphan.IsDeleted = 1;
            orphan.DeletedBy = createdBy;
            orphan.DeletedIpAddr = ipAddr;
            orphan.DeletedAt = now;
        }

        for (var i = 0; i < orphans.Count; i += batchSize)
        {
            var chunk = orphans.Skip(i).Take(batchSize).ToList();
            await _lineRepository.UpdateRangeAsync(chunk).ConfigureAwait(false);
            result.LineDeleted += chunk.Count;
        }
    }

    /// <summary>
    /// 仅拷贝主表业务列，供更新前 Old 快照（不共享引用）。
    /// </summary>
    private static TaktSourceEcHeader CloneHeaderBusiness(TaktSourceEcHeader source)
        => new()
        {
            SourceEcCode = source.SourceEcCode,
            SourceModel = source.SourceModel,
            SourceTitle = source.SourceTitle,
            SourceStatus = source.SourceStatus,
            SourceIssueDate = source.SourceIssueDate,
            SourceTcjOwner = source.SourceTcjOwner,
            SourceTcjDependency = source.SourceTcjDependency,
            SourceEcMeeting = source.SourceEcMeeting,
            SourcePpCode = source.SourcePpCode,
            SourceTechnicalNoticeCode = source.SourceTechnicalNoticeCode,
            SourceImplementation = source.SourceImplementation,
            SourceMainChangeReason = source.SourceMainChangeReason,
            SourceSecondaryChangeReason = source.SourceSecondaryChangeReason,
            SourceSafetyRegulation = source.SourceSafetyRegulation,
            SourceProgressStatus = source.SourceProgressStatus,
            SourceSerialNumberControl = source.SourceSerialNumberControl,
            SourceCustomerApproval = source.SourceCustomerApproval,
            SourceServiceManualRevision = source.SourceServiceManualRevision,
            SourceUserManualRevision = source.SourceUserManualRevision,
            SourcePromotionManualRevision = source.SourcePromotionManualRevision,
            SourceStandardDocumentRevision = source.SourceStandardDocumentRevision,
            SourceInformationRelease = source.SourceInformationRelease,
            SourceCostChange = source.SourceCostChange,
            SourceUnitCost = source.SourceUnitCost,
            SourceToolingModificationCost = source.SourceToolingModificationCost,
            SourceRelatedDrawing = source.SourceRelatedDrawing,
            SourceEcContent = source.SourceEcContent
        };

    /// <summary>
    /// 预览行映射为新主表实体。
    /// </summary>
    private static TaktSourceEcHeader MapHeader(
        TaktEcnHeaderPreviewDto row,
        DateTime now,
        string createdBy,
        string ipAddr,
        bool isNew)
    {
        var entity = new TaktSourceEcHeader();
        ApplyHeader(entity, row, now, createdBy, ipAddr, isNew);
        return entity;
    }

    /// <summary>
    /// 将预览行字段写入主表实体，并维护审计字段。
    /// </summary>
    private static void ApplyHeader(
        TaktSourceEcHeader entity,
        TaktEcnHeaderPreviewDto row,
        DateTime now,
        string createdBy,
        string ipAddr,
        bool isNew)
    {
        entity.SourceEcCode = row.SourceEcCode;
        entity.SourceModel = row.SourceModel;
        entity.SourceTitle = row.SourceTitle;
        entity.SourceStatus = row.SourceStatus;
        entity.SourceIssueDate = row.SourceIssueDate;
        entity.SourceTcjOwner = row.SourceTcjOwner;
        entity.SourceTcjDependency = row.SourceTcjDependency;
        entity.SourceEcMeeting = row.SourceEcMeeting;
        entity.SourcePpCode = row.SourcePpCode;
        entity.SourceTechnicalNoticeCode = row.SourceTechnicalNoticeCode;
        entity.SourceImplementation = row.SourceImplementation;
        entity.SourceMainChangeReason = row.SourceMainChangeReason;
        entity.SourceSecondaryChangeReason = row.SourceSecondaryChangeReason;
        entity.SourceSafetyRegulation = row.SourceSafetyRegulation;
        entity.SourceProgressStatus = row.SourceProgressStatus;
        entity.SourceSerialNumberControl = row.SourceSerialNumberControl;
        entity.SourceCustomerApproval = row.SourceCustomerApproval;
        entity.SourceServiceManualRevision = row.SourceServiceManualRevision;
        entity.SourceUserManualRevision = row.SourceUserManualRevision;
        entity.SourcePromotionManualRevision = row.SourcePromotionManualRevision;
        entity.SourceStandardDocumentRevision = row.SourceStandardDocumentRevision;
        entity.SourceInformationRelease = row.SourceInformationRelease;
        entity.SourceCostChange = row.SourceCostChange;
        entity.SourceUnitCost = row.SourceUnitCost;
        entity.SourceToolingModificationCost = row.SourceToolingModificationCost;
        entity.SourceRelatedDrawing = row.SourceRelatedDrawing;
        entity.SourceEcContent = row.SourceEcContent ?? string.Empty;

        if (isNew)
        {
            entity.CreatedBy = createdBy;
            entity.CreatedIpAddr = ipAddr;
            entity.CreatedAt = now;
        }

        entity.UpdatedBy = createdBy;
        entity.UpdatedIpAddr = ipAddr;
        entity.UpdatedAt = now;
    }

    /// <summary>
    /// 预览行映射为新子表实体。
    /// </summary>
    private static TaktSourceEcLine MapLine(
        TaktEcnLinePreviewDto row,
        long headerId,
        int lineNumber,
        DateTime now,
        string createdBy,
        string ipAddr)
    {
        var entity = new TaktSourceEcLine
        {
            Id = SnowFlakeSingle.Instance.NextId(),
            CreatedBy = createdBy,
            CreatedIpAddr = ipAddr,
            CreatedAt = now
        };
        ApplyLine(entity, row, headerId, lineNumber, now, createdBy, ipAddr, isNew: true);
        return entity;
    }

    /// <summary>
    /// 写入子表业务列与审计列。
    /// </summary>
    private static void ApplyLine(
        TaktSourceEcLine entity,
        TaktEcnLinePreviewDto row,
        long headerId,
        int lineNumber,
        DateTime now,
        string createdBy,
        string ipAddr,
        bool isNew)
    {
        entity.SourceEcHeaderId = headerId;
        entity.SourceEcCode = row.SourceEcCode;
        entity.LineNumber = lineNumber;
        entity.SourceRootMaterialCode = TaktEcnMaterialCodeNormalizer.NormalizeRequired(row.SourceRootMaterialCode);
        entity.SourceParentMaterialCode = TaktEcnMaterialCodeNormalizer.NormalizeRequired(row.SourceParentMaterialCode);
        entity.SourceOldMaterialCode = TaktEcnMaterialCodeNormalizer.Normalize(row.SourceOldMaterialCode);
        entity.SourceOldMaterialDescription = row.SourceOldMaterialDescription;
        entity.SourceOldUsageQuantity = row.SourceOldUsageQuantity;
        entity.SourceOldItemPosition = row.SourceOldItemPosition;
        entity.SourceNewMaterialCode = TaktEcnMaterialCodeNormalizer.Normalize(row.SourceNewMaterialCode);
        entity.SourceNewMaterialDescription = row.SourceNewMaterialDescription;
        entity.SourceNewUsageQuantity = row.SourceNewUsageQuantity;
        entity.SourceNewItemPosition = row.SourceNewItemPosition;
        entity.SourceBomCode = row.SourceBomCode;
        entity.SourceCompatibility = row.SourceCompatibility;
        entity.Source2ndVendor = row.Source2ndVendor;
        entity.SourceInstruction = row.SourceInstruction;
        entity.SourceOldPartDisposition = row.SourceOldPartDisposition;
        entity.SourceBomValidFrom = row.SourceBomValidFrom;
        entity.IsDeleted = 0;

        if (isNew)
        {
            entity.CreatedBy = createdBy;
            entity.CreatedIpAddr = ipAddr;
            entity.CreatedAt = now;
        }

        entity.UpdatedBy = createdBy;
        entity.UpdatedIpAddr = ipAddr;
        entity.UpdatedAt = now;
    }
}

