// ========================================
// 项目名称：节拍·Takt.EcnTxt
// 命名空间：Takt.Models.Common
// 文件名称：TaktEcnExclusionAnalyzer.cs
// 创建时间：2026-12-15
// 创建人：Takt365(Cursor AI)
// 功能描述：从预览结果识别缺失/不完整/孤儿/悬挂；子表仅统计不复制全量列表。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Helpers;
using Takt.Models.Dtos.Auth;
using Takt.Models.Dtos.Biz;

namespace Takt.Models.Common;

/// <summary>
/// 预览排除分析（导入与同步共用同一规则）。
/// </summary>
public static class TaktEcnExclusionAnalyzer
{
    /// <summary>
    /// 分析预览：产出可写库主表、合法设变号、子表行数与排除清单（不复制百万子表行）。
    /// </summary>
    /// <param name="preview">
    /// 预览结果。
    /// </param>
    /// <returns>
    /// 分析结果。
    /// </returns>
    public static TaktEcnExclusionAnalysisDto Analyze(TaktEcnPreviewDto preview)
    {
        ArgumentNullException.ThrowIfNull(preview);
        var result = new TaktEcnExclusionAnalysisDto();

        var headersByCode = new Dictionary<string, List<TaktEcnHeaderPreviewDto>>(StringComparer.OrdinalIgnoreCase);
        foreach (var header in preview.Headers)
        {
            var code = NormalizeEcCode(header.SourceEcCode);
            if (code.Length == 0)
            {
                result.Exclusions.Add(Create(
                    TaktEcnExclusionKind.MissingData,
                    "ui.text.maintable.label",
                    header.SourceLineNo,
                    string.Empty,
                    "ui.text.withoutachangenumberimportsynchronizatio8e4f85.empty",
                    SummarizeHeader(header)));
                continue;
            }

            if (!headersByCode.TryGetValue(code, out var list))
            {
                list = [];
                headersByCode[code] = list;
            }

            list.Add(header);
        }

        var validCodes = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var unusableCodes = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (var (code, rows) in headersByCode)
        {
            var first = rows[0];
            for (var i = 1; i < rows.Count; i++)
            {
                var dup = rows[i];
                result.Exclusions.Add(Create(
                    TaktEcnExclusionKind.IncompleteReference,
                    "ui.text.maintable.label",
                    dup.SourceLineNo,
                    code,
                    "ui.text.repeatthechangesigntoretainonlythefirsto36ad58.message",
                    SummarizeHeader(dup)));
            }

            if (!TaktStringHelper.IsNullOrWhiteSpace(first.ParseMessage))
            {
                unusableCodes.Add(code);
                result.Exclusions.Add(Create(
                    TaktEcnExclusionKind.IncompleteReference,
                    "ui.text.maintable.label",
                    first.SourceLineNo,
                    code,
                    first.ParseMessage.Trim(),
                    SummarizeHeader(first)));
                continue;
            }

            validCodes.Add(code);
            result.ValidHeaders.Add(first);
        }

        var linesByValidCode = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var validLineCount = 0;
        foreach (var line in preview.Lines)
        {
            var code = NormalizeEcCode(line.SourceEcCode);
            if (code.Length == 0)
            {
                result.Exclusions.Add(Create(
                    TaktEcnExclusionKind.MissingData,
                    "ui.text.subtable.label",
                    line.SourceLineNo,
                    string.Empty,
                    "ui.text.withoutachangenumberimportsynchronizatio206b97.empty",
                    SummarizeLine(line)));
                continue;
            }

            if (!TaktStringHelper.IsNullOrWhiteSpace(line.ParseMessage))
            {
                result.Exclusions.Add(Create(
                    TaktEcnExclusionKind.IncompleteReference,
                    "ui.text.subtable.label",
                    line.SourceLineNo,
                    code,
                    line.ParseMessage.Trim(),
                    SummarizeLine(line)));
                continue;
            }

            if (validCodes.Contains(code))
            {
                validLineCount++;
                linesByValidCode.Add(code);
                continue;
            }

            if (unusableCodes.Contains(code))
            {
                var headerReason = headersByCode[code]
                    .Select(h => h.ParseMessage)
                    .FirstOrDefault(m => !TaktStringHelper.IsNullOrWhiteSpace(m))
                    ?.Trim() ?? "ui.text.maintableparsingfailed.error";
                result.Exclusions.Add(Create(
                    TaktEcnExclusionKind.IncompleteReference,
                    "ui.text.subtable.label",
                    line.SourceLineNo,
                    code,
                    TaktUiRuntime.Fill(
                        "ui.text.themaintablesetvariablenumberresolutionf2a3573.error",
                        ("headerReason", headerReason)),
                    SummarizeLine(line)));
                continue;
            }

            result.Exclusions.Add(Create(
                TaktEcnExclusionKind.OrphanData,
                "ui.text.subtable.label",
                line.SourceLineNo,
                code,
                "ui.text.themaintablehasnosubtablesifthevariablen13c82c.message",
                SummarizeLine(line)));
        }

        var headersMissingLines = result.ValidHeaders
            .Where(h => !linesByValidCode.Contains(NormalizeEcCode(h.SourceEcCode)))
            .ToList();
        foreach (var header in headersMissingLines)
        {
            result.Exclusions.Add(Create(
                TaktEcnExclusionKind.IncompleteReference,
                "ui.text.maintable.label",
                header.SourceLineNo,
                NormalizeEcCode(header.SourceEcCode),
                "ui.text.themaintablehassubtablesbutnosubtablesthafdbbd.message",
                SummarizeHeader(header)));
        }

        result.ValidHeaders = result.ValidHeaders
            .Where(h =>
            {
                var code = NormalizeEcCode(h.SourceEcCode);
                return code.Length > 0 && linesByValidCode.Contains(code);
            })
            .ToList();
        result.ValidEcCodes = new HashSet<string>(
            result.ValidHeaders.Select(h => NormalizeEcCode(h.SourceEcCode)),
            StringComparer.OrdinalIgnoreCase);
        result.ValidLineCount = validLineCount;

        return result;
    }

    /// <summary>
    /// 设变号规范化：Trim；空白视为没有设变号码。
    /// </summary>
    public static string NormalizeEcCode(string? sourceEcCode)
        => sourceEcCode?.Trim() ?? string.Empty;

    /// <summary>
    /// 排除类别中文名。
    /// </summary>
    /// <param name="kind">
    /// 类别。
    /// </param>
    /// <returns>
    /// 显示名。
    /// </returns>
    public static string GetKindName(TaktEcnExclusionKind kind)
        => kind switch
        {
            TaktEcnExclusionKind.MissingData => "ui.text.missingdata.message",
            TaktEcnExclusionKind.IncompleteReference => "ui.text.incompletecitation.message",
            TaktEcnExclusionKind.OrphanData => "ui.text.orphandata.message",
            TaktEcnExclusionKind.DanglingReference => "ui.text.danglingreference.message",
            _ => kind.ToString()
        };

    private static TaktEcnExclusionItemDto Create(
        TaktEcnExclusionKind kind,
        string sourceTable,
        int sourceLineNo,
        string sourceEcCode,
        string reason,
        string detail)
        => new()
        {
            Kind = kind,
            KindName = GetKindName(kind),
            SourceTable = sourceTable,
            SourceLineNo = sourceLineNo,
            SourceEcCode = sourceEcCode,
            Reason = reason,
            Detail = detail
        };

    private static string SummarizeHeader(TaktEcnHeaderPreviewDto row)
        => TaktUiRuntime.Fill(
            "ui.text.modelrowsourcemodeltitlerowsourcetitlest92a67e.message",
            ("row.SourceModel", row.SourceModel),
            ("row.SourceTitle", row.SourceTitle),
            ("row.SourceStatus", row.SourceStatus));

    private static string SummarizeLine(TaktEcnLinePreviewDto row)
        => TaktUiRuntime.Fill(
            "ui.text.completedproductrowsourcerootmaterialcod90110d.success",
            ("row.SourceRootMaterialCode", row.SourceRootMaterialCode),
            ("row.SourceParentMaterialCode", row.SourceParentMaterialCode),
            ("row.SourceOldMaterialCode", row.SourceOldMaterialCode),
            ("row.SourceNewMaterialCode", row.SourceNewMaterialCode));
}
