// ========================================
// 项目名称：节拍·Takt.EcnTxt
// 命名空间：Takt.Models.Dtos.Biz
// 文件名称：TaktEcnLinePreviewDtos.cs
// 创建时间：2026-12-22
// 创建人：Takt365(Cursor AI)
// 功能描述：子表 TXT 预览行。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

namespace Takt.Models.Dtos.Biz;

/// <summary>
/// 子表 TXT 预览行。
/// </summary>
/// <remarks>
/// 字段与 ec-sub.txt 固定长度 layout 对应；SourceLineNo / ParseMessage 为解析辅助字段。
/// </remarks>
public sealed class TaktEcnLinePreviewDto
{
    /// <summary>
    /// 主键 Id。
    /// </summary>
    /// <remarks>
    /// 列表主键。
    /// </remarks>
    public long Id { get; set; } = 0;


    /// <summary>
    /// 源文件行号。
    /// </summary>
    public int SourceLineNo { get; set; } = 0;

    /// <summary>
    /// 设变号码。
    /// </summary>
    public string SourceEcCode { get; set; } = string.Empty;

    /// <summary>
    /// 完成品。
    /// </summary>
    public string SourceRootMaterialCode { get; set; } = string.Empty;

    /// <summary>
    /// 上阶品号。
    /// </summary>
    public string SourceParentMaterialCode { get; set; } = string.Empty;

    /// <summary>
    /// 旧品号。
    /// </summary>
    public string? SourceOldMaterialCode { get; set; }

    /// <summary>
    /// 旧品名。
    /// </summary>
    public string? SourceOldMaterialDescription { get; set; }

    /// <summary>
    /// 旧数量。
    /// </summary>
    public decimal? SourceOldUsageQuantity { get; set; } = null;

    /// <summary>
    /// 旧位置。
    /// </summary>
    public string? SourceOldItemPosition { get; set; }

    /// <summary>
    /// 新品号。
    /// </summary>
    public string? SourceNewMaterialCode { get; set; }

    /// <summary>
    /// 新品名。
    /// </summary>
    public string? SourceNewMaterialDescription { get; set; }

    /// <summary>
    /// 新数量。
    /// </summary>
    public decimal? SourceNewUsageQuantity { get; set; } = null;

    /// <summary>
    /// 新位置。
    /// </summary>
    public string? SourceNewItemPosition { get; set; }

    /// <summary>
    /// BOM番号。
    /// </summary>
    public string? SourceBomCode { get; set; }

    /// <summary>
    /// 互换性。
    /// </summary>
    public string? SourceCompatibility { get; set; }

    /// <summary>
    /// 区分。
    /// </summary>
    public string? Source2ndVendor { get; set; }

    /// <summary>
    /// 安排指示。
    /// </summary>
    public string? SourceInstruction { get; set; }

    /// <summary>
    /// 旧部品处理。
    /// </summary>
    public string? SourceOldPartDisposition { get; set; }

    /// <summary>
    /// BOM生效日期。
    /// </summary>
    public DateTime? SourceBomValidFrom { get; set; }

    /// <summary>
    /// 解析消息。
    /// </summary>
    /// <remarks>
    /// 空表示解析正常；非空表示该行存在问题，导入时跳过。
    /// </remarks>
    public string ParseMessage { get; set; } = string.Empty;
}
