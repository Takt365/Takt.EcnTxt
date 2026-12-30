// ========================================
// 项目名称：节拍·Takt.EcnTxt
// 命名空间：Takt.Models.Dtos.Biz
// 文件名称：TaktEcnExclusionItemDtos.cs
// 创建时间：2026-12-22
// 创建人：Takt365(Cursor AI)
// 功能描述：导入/同步排除类别与排除项。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

namespace Takt.Models.Dtos.Biz;

/// <summary>
/// 排除类别。
/// </summary>
public enum TaktEcnExclusionKind
{
    /// <summary>
    /// 关键字段缺失（如设变号为空）。
    /// </summary>
    MissingData = 0,

    /// <summary>
    /// 解析/引用不完整（ParseMessage、重复设变号、主表有子表无）。
    /// </summary>
    IncompleteReference = 1,

    /// <summary>
    /// 孤儿数据：主表无、子表有。
    /// </summary>
    OrphanData = 2,

    /// <summary>
    /// 悬挂引用（保留枚举值；现统一归入引用不完整文案，不再单独使用）。
    /// </summary>
    DanglingReference = 3
}

/// <summary>
/// 导入/同步排除项。
/// </summary>
public sealed class TaktEcnExclusionItemDto
{
    /// <summary>
    /// 主键 Id。
    /// </summary>
    /// <remarks>
    /// 列表主键。
    /// </remarks>
    public long Id { get; set; } = 0;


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
    public int SourceLineNo { get; set; } = 0;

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
