// ========================================
// 项目名称：节拍·Takt.EcnTxt
// 命名空间：Takt.Models.Dtos
// 文件名称：TaktEcnFieldChange.cs
// 创建时间：2026-12-15
// 创建人：Takt365(Cursor AI)
// 功能描述：单列旧值 / 新值对照（导入与同步审计）。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

namespace Takt.Models.Dtos;

/// <summary>
/// 单字段旧值与新值。
/// </summary>
public sealed class TaktEcnFieldChange
{
    /// <summary>
    /// 列名。
    /// </summary>
    public string Field { get; set; } = string.Empty;

    /// <summary>
    /// 更新前的值；新增时为空串。
    /// </summary>
    public string Old { get; set; } = string.Empty;

    /// <summary>
    /// 写入后的值。
    /// </summary>
    public string New { get; set; } = string.Empty;

    /// <summary>
    /// 旧值与新值是否不同。
    /// </summary>
    public bool Changed { get; set; }
}
