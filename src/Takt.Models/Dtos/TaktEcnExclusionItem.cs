// ========================================
// 项目名称：节拍·Takt.EcnTxt
// 命名空间：Takt.Models.Dtos
// 文件名称：TaktEcnExclusionItem.cs
// 创建时间：2026-12-15
// 创建人：Takt365(Cursor AI)
// 功能描述：单条排除记录（清单展示与 Excel 导出）。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

namespace Takt.Models.Dtos;

/// <summary>
/// 导入/同步排除项。
/// </summary>
public sealed class TaktEcnExclusionItem
{
    /// <summary>
    /// 排除类别。
    /// </summary>
    public TaktEcnExclusionKind Kind { get; set; }

    /// <summary>
    /// 类别显示名。
    /// </summary>
    public string KindName { get; set; } = string.Empty;

    /// <summary>
    /// 来源：主表 / 子表。
    /// </summary>
    public string SourceTable { get; set; } = string.Empty;

    /// <summary>
    /// 源文件行号。
    /// </summary>
    public int SourceLineNo { get; set; }

    /// <summary>
    /// 设变号（可空）。
    /// </summary>
    public string SourceEcCode { get; set; } = string.Empty;

    /// <summary>
    /// 排除原因。
    /// </summary>
    public string Reason { get; set; } = string.Empty;

    /// <summary>
    /// 补充摘要（如机种、品号）。
    /// </summary>
    public string Detail { get; set; } = string.Empty;
}
