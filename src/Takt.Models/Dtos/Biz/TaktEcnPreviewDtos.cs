// ========================================
// 项目名称：节拍·Takt.EcnTxt
// 命名空间：Takt.Models.Dtos.Biz
// 文件名称：TaktEcnPreviewDtos.cs
// 创建时间：2026-12-22
// 创建人：Takt365(Cursor AI)
// 功能描述：TXT 预览结果。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

namespace Takt.Models.Dtos.Biz;

/// <summary>
/// TXT 预览结果。
/// </summary>
public sealed class TaktEcnPreviewDto
{
    /// <summary>
    /// 源目录路径。
    /// </summary>
    public string DirectoryPath { get; set; } = string.Empty;

    /// <summary>
    /// ec.txt 完整路径。
    /// </summary>
    public string EcFilePath { get; set; } = string.Empty;

    /// <summary>
    /// ec-sub.txt 完整路径。
    /// </summary>
    public string EcSubFilePath { get; set; } = string.Empty;

    /// <summary>
    /// ec.txt 解析方式提示（按制表符 / 按固定宽 layout）。
    /// </summary>
    public string EcParseMode { get; set; } = string.Empty;

    /// <summary>
    /// ec-sub.txt 解析方式提示（按制表符 / 按固定宽 layout）。
    /// </summary>
    public string EcSubParseMode { get; set; } = string.Empty;

    /// <summary>
    /// 主表预览行。
    /// </summary>
    public List<TaktEcnHeaderPreviewDto> Headers { get; set; } = [];

    /// <summary>
    /// 子表预览行。
    /// </summary>
    public List<TaktEcnLinePreviewDto> Lines { get; set; } = [];

    /// <summary>
    /// 目录级错误（如文件缺失）。
    /// </summary>
    public List<string> Errors { get; set; } = [];
}
