// ========================================
// 项目名称：节拍·Takt.EcnTxt
// 命名空间：Takt.Models.Dtos.Biz
// 文件名称：TaktEcnHeaderPreviewDtos.cs
// 创建时间：2026-12-22
// 创建人：Takt365(Cursor AI)
// 功能描述：主表 TXT 预览行。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

namespace Takt.Models.Dtos.Biz;

/// <summary>
/// 主表 TXT 预览行。
/// </summary>
/// <remarks>
/// 字段与 ec.txt 固定长度 layout 对应；SourceLineNo / ParseMessage 为解析辅助字段。
/// </remarks>
public sealed class TaktEcnHeaderPreviewDto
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
    /// 机种。
    /// </summary>
    public string SourceModel { get; set; } = "ALL";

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
    public DateTime SourceIssueDate { get; set; } = new(1900, 1, 1);

    /// <summary>
    /// TCJ担当。
    /// </summary>
    public string? SourceTcjOwner { get; set; }

    /// <summary>
    /// TCJ依赖。
    /// </summary>
    public string? SourceTcjDependency { get; set; }

    /// <summary>
    /// 设变会议。
    /// </summary>
    public string? SourceEcMeeting { get; set; }

    /// <summary>
    /// PP番号。
    /// </summary>
    public string? SourcePpCode { get; set; }

    /// <summary>
    /// 技联书。
    /// </summary>
    public string? SourceTechnicalNoticeCode { get; set; }

    /// <summary>
    /// 实施。
    /// </summary>
    public string? SourceImplementation { get; set; }

    /// <summary>
    /// 主变更理由。
    /// </summary>
    public string? SourceMainChangeReason { get; set; }

    /// <summary>
    /// 次变更理由。
    /// </summary>
    public string? SourceSecondaryChangeReason { get; set; }

    /// <summary>
    /// 安规。
    /// </summary>
    public string? SourceSafetyRegulation { get; set; }

    /// <summary>
    /// 进行状况。
    /// </summary>
    public string? SourceProgressStatus { get; set; }

    /// <summary>
    /// 机番管理。
    /// </summary>
    public string? SourceSerialNumberControl { get; set; }

    /// <summary>
    /// 客户承认。
    /// </summary>
    public string? SourceCustomerApproval { get; set; }

    /// <summary>
    /// 服务手册订正。
    /// </summary>
    public string? SourceServiceManualRevision { get; set; }

    /// <summary>
    /// 用户手册订正。
    /// </summary>
    public string? SourceUserManualRevision { get; set; }

    /// <summary>
    /// 宣传手册订正。
    /// </summary>
    public string? SourcePromotionManualRevision { get; set; }

    /// <summary>
    /// 标准书订正。
    /// </summary>
    public string? SourceStandardDocumentRevision { get; set; }

    /// <summary>
    /// 情报发行。
    /// </summary>
    public string? SourceInformationRelease { get; set; }

    /// <summary>
    /// 成本变动。
    /// </summary>
    public string? SourceCostChange { get; set; }

    /// <summary>
    /// 单位成本。
    /// </summary>
    public decimal SourceUnitCost { get; set; } = 0;

    /// <summary>
    /// 模具装备改修费。
    /// </summary>
    public decimal SourceToolingModificationCost { get; set; } = 0;

    /// <summary>
    /// 相关图纸。
    /// </summary>
    public string? SourceRelatedDrawing { get; set; }

    /// <summary>
    /// 设变内容。
    /// </summary>
    public string SourceEcContent { get; set; } = string.Empty;

    /// <summary>
    /// 解析消息。
    /// </summary>
    /// <remarks>
    /// 空表示解析正常；非空表示该行存在问题，导入时跳过。
    /// </remarks>
    public string ParseMessage { get; set; } = string.Empty;
}
