// ========================================
// 项目名称：节拍·Takt.EcnTxt
// 命名空间：Takt.Models.Dtos
// 文件名称：TaktEcnHeaderChangeDetail.cs
// 创建时间：2026-12-15
// 创建人：Takt365(Cursor AI)
// 功能描述：主表一行导入/同步的全字段旧新明细。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

namespace Takt.Models.Dtos;

/// <summary>
/// 主表单行变更明细（含全部业务列旧/新）。
/// </summary>
public sealed class TaktEcnHeaderChangeDetail
{
    /// <summary>
    /// 动作：insert / update。
    /// </summary>
    public string Action { get; set; } = string.Empty;

    /// <summary>
    /// 设变号。
    /// </summary>
    public string SourceEcCode { get; set; } = string.Empty;

    /// <summary>
    /// 发生变化的列数。
    /// </summary>
    public int ChangedFieldCount { get; set; }

    /// <summary>
    /// 全部业务列（每列均有 Old / New）。
    /// </summary>
    public List<TaktEcnFieldChange> Fields { get; set; } = [];
}
