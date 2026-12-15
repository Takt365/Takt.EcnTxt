// ========================================
// 项目名称：节拍·Takt.EcnTxt
// 命名空间：Takt.Models
// 文件名称：TaktEcnOrder.cs
// 创建时间：2026-12-14
// 创建人：Takt365(Cursor AI)
// 功能描述：查询页主表列表项。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

namespace Takt.Models.Dtos;

/// <summary>
/// 查询页列表项（主表摘要）。
/// </summary>
public sealed class TaktEcnOrder
{
    /// <summary>
    /// 主键。
    /// </summary>
    public long Id { get; set; }

    /// <summary>
    /// 设变号码。
    /// </summary>
    public string SourceEcCode { get; set; } = string.Empty;

    /// <summary>
    /// 机种。
    /// </summary>
    public string SourceModel { get; set; } = string.Empty;

    /// <summary>
    /// 标题。
    /// </summary>
    public string SourceTitle { get; set; } = string.Empty;

    /// <summary>
    /// 状态。
    /// </summary>
    public string SourceStatus { get; set; } = string.Empty;

    /// <summary>
    /// 发行日期。
    /// </summary>
    public DateTime SourceIssueDate { get; set; }
}
