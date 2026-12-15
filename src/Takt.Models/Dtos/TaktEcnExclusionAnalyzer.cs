// ========================================
// 项目名称：节拍·Takt.EcnTxt
// 命名空间：Takt.Models.Dtos
// 文件名称：TaktEcnExclusionAnalyzer.cs
// 创建时间：2026-12-15
// 创建人：Takt365(Cursor AI)
// 功能描述：从预览结果识别缺失/不完整/孤儿/悬挂；子表仅统计不复制全量列表。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

namespace Takt.Models.Dtos;

/// <summary>
/// 预览排除分析（导入与同步共用同一规则）。
/// </summary>
public static class TaktEcnExclusionAnalyzer
{
    /// <summary>
    /// 分析预览：产出可写库主表、合法设变号、子表行数与排除清单（不复制百万子表行）。
    /// </summary>
    /// <param name="preview">预览结果。</param>
    /// <returns>分析结果。</returns>
    public static TaktEcnExclusionAnalysis Analyze(TaktEcnPreviewResult preview)
    {
        ArgumentNullException.ThrowIfNull(preview);
        var result = new TaktEcnExclusionAnalysis();

        var headersByCode = new Dictionary<string, List<TaktEcnHeaderRow>>(StringComparer.OrdinalIgnoreCase);
        foreach (var header in preview.Headers)
        {
            var code = NormalizeEcCode(header.SourceEcCode);
            if (code.Length == 0)
            {
                result.Exclusions.Add(Create(
                    TaktEcnExclusionKind.MissingData,
                    "主表",
                    header.SourceLineNo,
                    string.Empty,
                    "没有设变号码，主表禁止导入/同步。",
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
                    "主表",
                    dup.SourceLineNo,
                    code,
                    "重复设变号，仅保留首次出现的主表行。",
                    SummarizeHeader(dup)));
            }

            if (!string.IsNullOrWhiteSpace(first.ParseMessage))
            {
                unusableCodes.Add(code);
                result.Exclusions.Add(Create(
                    TaktEcnExclusionKind.IncompleteReference,
                    "主表",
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
                    "子表",
                    line.SourceLineNo,
                    string.Empty,
                    "没有设变号码，子表禁止导入/同步。",
                    SummarizeLine(line)));
                continue;
            }

            if (!string.IsNullOrWhiteSpace(line.ParseMessage))
            {
                result.Exclusions.Add(Create(
                    TaktEcnExclusionKind.IncompleteReference,
                    "子表",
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
                    .FirstOrDefault(m => !string.IsNullOrWhiteSpace(m))
                    ?.Trim() ?? "主表解析失败";
                result.Exclusions.Add(Create(
                    TaktEcnExclusionKind.IncompleteReference,
                    "子表",
                    line.SourceLineNo,
                    code,
                    $"主表设变号解析失败（{headerReason}），对应子表禁止导入/同步。",
                    SummarizeLine(line)));
                continue;
            }

            result.Exclusions.Add(Create(
                TaktEcnExclusionKind.OrphanData,
                "子表",
                line.SourceLineNo,
                code,
                "主表无子表有：设变号在主表中不存在，禁止导入/同步。",
                SummarizeLine(line)));
        }

        var headersMissingLines = result.ValidHeaders
            .Where(h => !linesByValidCode.Contains(NormalizeEcCode(h.SourceEcCode)))
            .ToList();
        foreach (var header in headersMissingLines)
        {
            result.Exclusions.Add(Create(
                TaktEcnExclusionKind.IncompleteReference,
                "主表",
                header.SourceLineNo,
                NormalizeEcCode(header.SourceEcCode),
                "主表有子表无：无对应子表行，禁止导入/同步。",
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
    /// <param name="kind">类别。</param>
    /// <returns>显示名。</returns>
    public static string GetKindName(TaktEcnExclusionKind kind)
        => kind switch
        {
            TaktEcnExclusionKind.MissingData => "缺失数据",
            TaktEcnExclusionKind.IncompleteReference => "引用不完整",
            TaktEcnExclusionKind.OrphanData => "孤儿数据",
            TaktEcnExclusionKind.DanglingReference => "悬挂引用",
            _ => kind.ToString()
        };

    private static TaktEcnExclusionItem Create(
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

    private static string SummarizeHeader(TaktEcnHeaderRow row)
        => $"机种={row.SourceModel}; 标题={row.SourceTitle}; 状态={row.SourceStatus}";

    private static string SummarizeLine(TaktEcnLineRow row)
        => $"完成品={row.SourceRootMaterialCode}; 上阶={row.SourceParentMaterialCode}; 旧品={row.SourceOldMaterialCode}; 新品={row.SourceNewMaterialCode}";
}
