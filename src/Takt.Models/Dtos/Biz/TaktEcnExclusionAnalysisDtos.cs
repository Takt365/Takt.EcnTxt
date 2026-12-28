// ========================================
// 项目名称：节拍·Takt.EcnTxt
// 命名空间：Takt.Models.Dtos.Biz
// 文件名称：TaktEcnExclusionAnalysisDtos.cs
// 创建时间：2026-12-22
// 创建人：Takt365(Cursor AI)
// 功能描述：排除分析结果（子表大数据：不复制 ValidLines 列表，仅给出合法设变号与行数）。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

namespace Takt.Models.Dtos.Biz;

/// <summary>
/// 排除分析结果（子表大数据：不复制 ValidLines 列表，仅给出合法设变号与行数）。
/// </summary>
public sealed class TaktEcnExclusionAnalysisDto
{
    /// <summary>
    /// 可导入/同步的主表行（已去重，且存在合法子表）。
    /// </summary>
    public List<TaktEcnHeaderPreviewDto> ValidHeaders { get; set; } = [];

    /// <summary>
    /// 可写库的设变号集合（主表合法且至少有一行合法子表）。
    /// </summary>
    public HashSet<string> ValidEcCodes { get; set; } = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>
    /// 可导入/同步的子表行数（不落地全量列表，避免百万行双倍占内存）。
    /// </summary>
    public int ValidLineCount { get; set; } = 0;

    /// <summary>
    /// 排除清单。
    /// </summary>
    public List<TaktEcnExclusionItemDto> Exclusions { get; set; } = [];
}
