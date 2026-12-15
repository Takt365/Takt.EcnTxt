// ========================================
// 项目名称：节拍·Takt.EcnTxt
// 命名空间：Takt.Models.Dtos
// 文件名称：TaktEcnExclusionAnalysis.cs
// 创建时间：2026-12-15
// 创建人：Takt365(Cursor AI)
// 功能描述：预览排除分析结果（可导入主表 + 合法设变号集 + 排除清单）。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

namespace Takt.Models.Dtos;

/// <summary>
/// 排除分析结果（子表大数据：不复制 ValidLines 列表，仅给出合法设变号与行数）。
/// </summary>
public sealed class TaktEcnExclusionAnalysis
{
    /// <summary>
    /// 可导入/同步的主表行（已去重，且存在合法子表）。
    /// </summary>
    public List<TaktEcnHeaderRow> ValidHeaders { get; set; } = [];

    /// <summary>
    /// 可写库的设变号集合（主表合法且至少有一行合法子表）。
    /// </summary>
    public HashSet<string> ValidEcCodes { get; set; } = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>
    /// 可导入/同步的子表行数（不落地全量列表，避免百万行双倍占内存）。
    /// </summary>
    public int ValidLineCount { get; set; }

    /// <summary>
    /// 排除清单。
    /// </summary>
    public List<TaktEcnExclusionItem> Exclusions { get; set; } = [];
}
