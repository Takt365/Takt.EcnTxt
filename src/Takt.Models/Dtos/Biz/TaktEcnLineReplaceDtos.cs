// ========================================
// 项目名称：节拍·Takt.EcnTxt
// 命名空间：Takt.Models.Dtos.Biz
// 文件名称：TaktEcnLineReplaceDtos.cs
// 创建时间：2026-12-22
// 创建人：Takt365(Cursor AI)
// 功能描述：同一设变号下子表 Upsert 结果：行数必记；明细仅在小数据量时填充。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

namespace Takt.Models.Dtos.Biz;

/// <summary>
/// 同一设变号下子表 Upsert 结果：行数必记；明细仅在小数据量时填充。
/// </summary>
public sealed class TaktEcnLineReplaceDto
{
    /// <summary>
    /// 设变号。
    /// </summary>
    public string SourceEcCode { get; set; } = string.Empty;

    /// <summary>
    /// Upsert 前有效子表行数。
    /// </summary>
    public int OldLineCount { get; set; } = 0;

    /// <summary>
    /// 本次处理的子表行数（新增+更新）。
    /// </summary>
    public int NewLineCount { get; set; } = 0;

    /// <summary>
    /// 为 true 时仅有行数统计，无逐行明细（大数据路径）。
    /// </summary>
    public bool DetailsTruncated { get; set; }

    /// <summary>
    /// 替换前有效子表行明细（小数据量）；大数据为空。
    /// </summary>
    public List<Dictionary<string, string>> OldLines { get; set; } = [];

    /// <summary>
    /// 本次写入的子表行明细（小数据量）；大数据为空。
    /// </summary>
    public List<Dictionary<string, string>> NewLines { get; set; } = [];
}
