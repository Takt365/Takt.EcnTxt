// ========================================
// 项目名称：节拍·Takt.EcnTxt
// 命名空间：Takt.Models.Dtos.Auth
// 文件名称：TaktSourceEcHeaderDtos.cs
// 创建时间：2026-12-23
// 创建人：Takt365(Cursor AI)
// 功能描述：设变主表 Dto / QueryDto / CreateDto / UpdateDto / ImportDto / ExportDto。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Common;

namespace Takt.Models.Dtos.Auth;

/// <summary>
/// 设变主表。
/// </summary>
/// <remarks>
/// 对应实体 TaktSourceEcHeader，表 Takt_Wpf_EcnTxt_EcHeader。
/// </remarks>
public sealed class TaktSourceEcHeaderDto
{
    /// <summary>
    /// 主键 Id。
    /// </summary>
    public long Id { get; set; } = 0;

    /// <summary>
    /// 设变号码。
    /// </summary>
    /// <remarks>
    /// TXT：From=1，Len=6，To=6。
    /// </remarks>
    public string SourceEcCode { get; set; } = string.Empty;

    /// <summary>
    /// 机种。
    /// </summary>
    /// <remarks>
    /// TXT：From=7，Len=10，To=16。
    /// </remarks>
    public string SourceModel { get; set; } = "ALL";

    /// <summary>
    /// 标题。
    /// </summary>
    /// <remarks>
    /// TXT：From=17，Len=40，To=56。
    /// </remarks>
    public string SourceTitle { get; set; } = string.Empty;

    /// <summary>
    /// 状态。
    /// </summary>
    /// <remarks>
    /// TXT：From=57，Len=40，To=96。
    /// </remarks>
    public string SourceStatus { get; set; } = string.Empty;

    /// <summary>
    /// 发行日期。
    /// </summary>
    /// <remarks>
    /// TXT：From=97，Len=8，To=104；格式 yyyymmdd。
    /// </remarks>
    public DateTime SourceIssueDate { get; set; }

    /// <summary>
    /// TCJ担当。
    /// </summary>
    /// <remarks>
    /// TXT：From=105，Len=20，To=124。
    /// </remarks>
    public string? SourceTcjOwner { get; set; }

    /// <summary>
    /// TCJ依赖。
    /// </summary>
    /// <remarks>
    /// TXT：From=125，Len=20，To=144。
    /// </remarks>
    public string? SourceTcjDependency { get; set; }

    /// <summary>
    /// 设变会议。
    /// </summary>
    /// <remarks>
    /// TXT：From=145，Len=20，To=164。
    /// </remarks>
    public string? SourceEcMeeting { get; set; }

    /// <summary>
    /// PP番号。
    /// </summary>
    /// <remarks>
    /// TXT：From=165，Len=10，To=174。
    /// </remarks>
    public string? SourcePpCode { get; set; }

    /// <summary>
    /// 技联书。
    /// </summary>
    /// <remarks>
    /// TXT：From=175，Len=10，To=184。
    /// </remarks>
    public string? SourceTechnicalNoticeCode { get; set; }

    /// <summary>
    /// 实施。
    /// </summary>
    /// <remarks>
    /// TXT：From=185，Len=40，To=224。
    /// </remarks>
    public string? SourceImplementation { get; set; }

    /// <summary>
    /// 主变更理由。
    /// </summary>
    /// <remarks>
    /// TXT：From=225，Len=40，To=264。
    /// </remarks>
    public string? SourceMainChangeReason { get; set; }

    /// <summary>
    /// 次变更理由。
    /// </summary>
    /// <remarks>
    /// TXT：From=265，Len=40，To=304。
    /// </remarks>
    public string? SourceSecondaryChangeReason { get; set; }

    /// <summary>
    /// 安规。
    /// </summary>
    /// <remarks>
    /// TXT：From=305，Len=40，To=344。
    /// </remarks>
    public string? SourceSafetyRegulation { get; set; }

    /// <summary>
    /// 进行状况。
    /// </summary>
    /// <remarks>
    /// TXT：From=345，Len=40，To=384。
    /// </remarks>
    public string? SourceProgressStatus { get; set; }

    /// <summary>
    /// 机番管理。
    /// </summary>
    /// <remarks>
    /// TXT：From=385，Len=40，To=424。
    /// </remarks>
    public string? SourceSerialNumberControl { get; set; }

    /// <summary>
    /// 客户承认。
    /// </summary>
    /// <remarks>
    /// TXT：From=425，Len=40，To=464。
    /// </remarks>
    public string? SourceCustomerApproval { get; set; }

    /// <summary>
    /// 服务手册订正。
    /// </summary>
    /// <remarks>
    /// TXT：From=465，Len=40，To=504。
    /// </remarks>
    public string? SourceServiceManualRevision { get; set; }

    /// <summary>
    /// 用户手册订正。
    /// </summary>
    /// <remarks>
    /// TXT：From=505，Len=40，To=544。
    /// </remarks>
    public string? SourceUserManualRevision { get; set; }

    /// <summary>
    /// 宣传手册订正。
    /// </summary>
    /// <remarks>
    /// TXT：From=545，Len=40，To=584。
    /// </remarks>
    public string? SourcePromotionManualRevision { get; set; }

    /// <summary>
    /// 标准书订正。
    /// </summary>
    /// <remarks>
    /// TXT：From=585，Len=40，To=624。
    /// </remarks>
    public string? SourceStandardDocumentRevision { get; set; }

    /// <summary>
    /// 情报发行。
    /// </summary>
    /// <remarks>
    /// TXT：From=625，Len=40，To=664。
    /// </remarks>
    public string? SourceInformationRelease { get; set; }

    /// <summary>
    /// 成本变动。
    /// </summary>
    /// <remarks>
    /// TXT：From=665，Len=40，To=704。
    /// </remarks>
    public string? SourceCostChange { get; set; }

    /// <summary>
    /// 单位成本。
    /// </summary>
    /// <remarks>
    /// TXT：From=705，Len=13，To=717；小数点以下 2 位。
    /// </remarks>
    public decimal SourceUnitCost { get; set; } = 0;

    /// <summary>
    /// 模具装备改修费。
    /// </summary>
    /// <remarks>
    /// TXT：From=718，Len=13，To=730；小数点以下 2 位。
    /// </remarks>
    public decimal SourceToolingModificationCost { get; set; } = 0;

    /// <summary>
    /// 相关图纸。
    /// </summary>
    /// <remarks>
    /// TXT：From=731，Len=210，To=940。
    /// </remarks>
    public string? SourceRelatedDrawing { get; set; }

    /// <summary>
    /// 设变内容。
    /// </summary>
    /// <remarks>
    /// TXT：From=941，Len=4000，To=4940。
    /// </remarks>
    public string SourceEcContent { get; set; } = string.Empty;

    /// <summary>
    /// 创建人。
    /// </summary>
    public string CreatedBy { get; set; } = string.Empty;

    /// <summary>
    /// 创建 IP 地址。
    /// </summary>
    public string CreatedIpAddr { get; set; } = string.Empty;

    /// <summary>
    /// 创建时间。
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    /// <summary>
    /// 更新人。
    /// </summary>
    public string? UpdatedBy { get; set; }

    /// <summary>
    /// 更新 IP 地址。
    /// </summary>
    public string? UpdatedIpAddr { get; set; }

    /// <summary>
    /// 更新时间。
    /// </summary>
    public DateTime? UpdatedAt { get; set; }

    /// <summary>
    /// 是否删除。
    /// </summary>
    /// <remarks>
    /// 0=未删除，1=已删除。
    /// </remarks>
    public int IsDeleted { get; set; } = 0;

    /// <summary>
    /// 删除人。
    /// </summary>
    /// <remarks>
    /// 软删除时写入操作用户；未删除时为空。
    /// </remarks>
    public string? DeletedBy { get; set; }

    /// <summary>
    /// 删除 IP 地址。
    /// </summary>
    /// <remarks>
    /// 软删除时写入操作 IP；未删除时为空。
    /// </remarks>
    public string? DeletedIpAddr { get; set; }

    /// <summary>
    /// 删除时间。
    /// </summary>
    /// <remarks>
    /// 软删除时写入删除时刻；未删除时为空。
    /// </remarks>
    public DateTime? DeletedAt { get; set; }

    /// <summary>
    /// 扩展字段。
    /// </summary>
    /// <remarks>
    /// 扩展字段（JSON 履历等；nvarchar(max)；勿用 ntext——RTRIM/LTRIM/ISJSON 不支持，定时同步脚本会失败）。
    /// 可空。
    /// </remarks>
    public string? ExtField { get; set; }

    /// <summary>
    /// 备注。
    /// </summary>
    /// <remarks>
    /// 备注说明。最长 500 个字符，可空。
    /// </remarks>
    public string? Remark { get; set; }
}

/// <summary>
/// 设变主表查询。
/// </summary>
/// <remarks>
/// 普通查询只使用 Keyword。
/// 高级查询使用除主键外的实体字段。空值表示该字段不过滤。
/// 日期条件使用 Start、End 后缀表示期间。
/// </remarks>
public sealed class TaktSourceEcHeaderQueryDto : TaktPagedQuery
{
    /// <summary>
    /// 设变号码。
    /// </summary>
    /// <remarks>
    /// TXT：From=1，Len=6，To=6。
    /// </remarks>
    public string SourceEcCode { get; set; } = string.Empty;

    /// <summary>
    /// 机种。
    /// </summary>
    /// <remarks>
    /// TXT：From=7，Len=10，To=16。
    /// </remarks>
    public string SourceModel { get; set; } = string.Empty;

    /// <summary>
    /// 标题。
    /// </summary>
    /// <remarks>
    /// TXT：From=17，Len=40，To=56。
    /// </remarks>
    public string SourceTitle { get; set; } = string.Empty;

    /// <summary>
    /// 状态。
    /// </summary>
    /// <remarks>
    /// TXT：From=57，Len=40，To=96。
    /// </remarks>
    public string SourceStatus { get; set; } = string.Empty;

    /// <summary>
    /// 发行日期期间开始。
    /// </summary>
    /// <remarks>
    /// 空值表示不限制开始时间。
    /// </remarks>
    public DateTime? SourceIssueDateStart { get; set; }

    /// <summary>
    /// 发行日期期间结束。
    /// </summary>
    /// <remarks>
    /// 空值表示不限制结束时间。
    /// </remarks>
    public DateTime? SourceIssueDateEnd { get; set; }

    /// <summary>
    /// TCJ担当。
    /// </summary>
    /// <remarks>
    /// TXT：From=105，Len=20，To=124。
    /// </remarks>
    public string? SourceTcjOwner { get; set; }

    /// <summary>
    /// TCJ依赖。
    /// </summary>
    /// <remarks>
    /// TXT：From=125，Len=20，To=144。
    /// </remarks>
    public string? SourceTcjDependency { get; set; }

    /// <summary>
    /// 设变会议。
    /// </summary>
    /// <remarks>
    /// TXT：From=145，Len=20，To=164。
    /// </remarks>
    public string? SourceEcMeeting { get; set; }

    /// <summary>
    /// PP番号。
    /// </summary>
    /// <remarks>
    /// TXT：From=165，Len=10，To=174。
    /// </remarks>
    public string? SourcePpCode { get; set; }

    /// <summary>
    /// 技联书。
    /// </summary>
    /// <remarks>
    /// TXT：From=175，Len=10，To=184。
    /// </remarks>
    public string? SourceTechnicalNoticeCode { get; set; }

    /// <summary>
    /// 实施。
    /// </summary>
    /// <remarks>
    /// TXT：From=185，Len=40，To=224。
    /// </remarks>
    public string? SourceImplementation { get; set; }

    /// <summary>
    /// 主变更理由。
    /// </summary>
    /// <remarks>
    /// TXT：From=225，Len=40，To=264。
    /// </remarks>
    public string? SourceMainChangeReason { get; set; }

    /// <summary>
    /// 次变更理由。
    /// </summary>
    /// <remarks>
    /// TXT：From=265，Len=40，To=304。
    /// </remarks>
    public string? SourceSecondaryChangeReason { get; set; }

    /// <summary>
    /// 安规。
    /// </summary>
    /// <remarks>
    /// TXT：From=305，Len=40，To=344。
    /// </remarks>
    public string? SourceSafetyRegulation { get; set; }

    /// <summary>
    /// 进行状况。
    /// </summary>
    /// <remarks>
    /// TXT：From=345，Len=40，To=384。
    /// </remarks>
    public string? SourceProgressStatus { get; set; }

    /// <summary>
    /// 机番管理。
    /// </summary>
    /// <remarks>
    /// TXT：From=385，Len=40，To=424。
    /// </remarks>
    public string? SourceSerialNumberControl { get; set; }

    /// <summary>
    /// 客户承认。
    /// </summary>
    /// <remarks>
    /// TXT：From=425，Len=40，To=464。
    /// </remarks>
    public string? SourceCustomerApproval { get; set; }

    /// <summary>
    /// 服务手册订正。
    /// </summary>
    /// <remarks>
    /// TXT：From=465，Len=40，To=504。
    /// </remarks>
    public string? SourceServiceManualRevision { get; set; }

    /// <summary>
    /// 用户手册订正。
    /// </summary>
    /// <remarks>
    /// TXT：From=505，Len=40，To=544。
    /// </remarks>
    public string? SourceUserManualRevision { get; set; }

    /// <summary>
    /// 宣传手册订正。
    /// </summary>
    /// <remarks>
    /// TXT：From=545，Len=40，To=584。
    /// </remarks>
    public string? SourcePromotionManualRevision { get; set; }

    /// <summary>
    /// 标准书订正。
    /// </summary>
    /// <remarks>
    /// TXT：From=585，Len=40，To=624。
    /// </remarks>
    public string? SourceStandardDocumentRevision { get; set; }

    /// <summary>
    /// 情报发行。
    /// </summary>
    /// <remarks>
    /// TXT：From=625，Len=40，To=664。
    /// </remarks>
    public string? SourceInformationRelease { get; set; }

    /// <summary>
    /// 成本变动。
    /// </summary>
    /// <remarks>
    /// TXT：From=665，Len=40，To=704。
    /// </remarks>
    public string? SourceCostChange { get; set; }

    /// <summary>
    /// 单位成本。
    /// </summary>
    /// <remarks>
    /// TXT：From=705，Len=13，To=717；小数点以下 2 位。
    /// </remarks>
    public decimal? SourceUnitCost { get; set; }

    /// <summary>
    /// 模具装备改修费。
    /// </summary>
    /// <remarks>
    /// TXT：From=718，Len=13，To=730；小数点以下 2 位。
    /// </remarks>
    public decimal? SourceToolingModificationCost { get; set; }

    /// <summary>
    /// 相关图纸。
    /// </summary>
    /// <remarks>
    /// TXT：From=731，Len=210，To=940。
    /// </remarks>
    public string? SourceRelatedDrawing { get; set; }

    /// <summary>
    /// 设变内容。
    /// </summary>
    /// <remarks>
    /// TXT：From=941，Len=4000，To=4940。
    /// </remarks>
    public string SourceEcContent { get; set; } = string.Empty;

    /// <summary>
    /// 创建人。
    /// </summary>
    public string CreatedBy { get; set; } = string.Empty;

    /// <summary>
    /// 创建 IP 地址。
    /// </summary>
    public string CreatedIpAddr { get; set; } = string.Empty;

    /// <summary>
    /// 创建时间期间开始。
    /// </summary>
    /// <remarks>
    /// 空值表示不限制开始时间。
    /// </remarks>
    public DateTime? CreatedAtStart { get; set; }

    /// <summary>
    /// 创建时间期间结束。
    /// </summary>
    /// <remarks>
    /// 空值表示不限制结束时间。
    /// </remarks>
    public DateTime? CreatedAtEnd { get; set; }

    /// <summary>
    /// 更新人。
    /// </summary>
    public string? UpdatedBy { get; set; }

    /// <summary>
    /// 更新 IP 地址。
    /// </summary>
    public string? UpdatedIpAddr { get; set; }

    /// <summary>
    /// 更新时间期间开始。
    /// </summary>
    /// <remarks>
    /// 空值表示不限制开始时间。
    /// </remarks>
    public DateTime? UpdatedAtStart { get; set; }

    /// <summary>
    /// 更新时间期间结束。
    /// </summary>
    /// <remarks>
    /// 空值表示不限制结束时间。
    /// </remarks>
    public DateTime? UpdatedAtEnd { get; set; }

    /// <summary>
    /// 是否删除。
    /// </summary>
    /// <remarks>
    /// 0=未删除，1=已删除。
    /// </remarks>
    public int? IsDeleted { get; set; }

    /// <summary>
    /// 删除人。
    /// </summary>
    /// <remarks>
    /// 软删除时写入操作用户；未删除时为空。
    /// </remarks>
    public string? DeletedBy { get; set; }

    /// <summary>
    /// 删除 IP 地址。
    /// </summary>
    /// <remarks>
    /// 软删除时写入操作 IP；未删除时为空。
    /// </remarks>
    public string? DeletedIpAddr { get; set; }

    /// <summary>
    /// 删除时间期间开始。
    /// </summary>
    /// <remarks>
    /// 空值表示不限制开始时间。
    /// </remarks>
    public DateTime? DeletedAtStart { get; set; }

    /// <summary>
    /// 删除时间期间结束。
    /// </summary>
    /// <remarks>
    /// 空值表示不限制结束时间。
    /// </remarks>
    public DateTime? DeletedAtEnd { get; set; }

    /// <summary>
    /// 扩展字段。
    /// </summary>
    /// <remarks>
    /// 空值表示不过滤。
    /// </remarks>
    public string? ExtField { get; set; }

    /// <summary>
    /// 备注。
    /// </summary>
    /// <remarks>
    /// 空值表示不过滤。
    /// </remarks>
    public string? Remark { get; set; }
}

/// <summary>
/// 设变主表新增。
/// </summary>
/// <remarks>
/// 不包含主键。
/// </remarks>
public class TaktSourceEcHeaderCreateDto
{
    /// <summary>
    /// 设变号码。
    /// </summary>
    /// <remarks>
    /// TXT：From=1，Len=6，To=6。
    /// </remarks>
    public string SourceEcCode { get; set; } = string.Empty;

    /// <summary>
    /// 机种。
    /// </summary>
    /// <remarks>
    /// TXT：From=7，Len=10，To=16。
    /// </remarks>
    public string SourceModel { get; set; } = "ALL";

    /// <summary>
    /// 标题。
    /// </summary>
    /// <remarks>
    /// TXT：From=17，Len=40，To=56。
    /// </remarks>
    public string SourceTitle { get; set; } = string.Empty;

    /// <summary>
    /// 状态。
    /// </summary>
    /// <remarks>
    /// TXT：From=57，Len=40，To=96。
    /// </remarks>
    public string SourceStatus { get; set; } = string.Empty;

    /// <summary>
    /// 发行日期。
    /// </summary>
    /// <remarks>
    /// TXT：From=97，Len=8，To=104；格式 yyyymmdd。
    /// </remarks>
    public DateTime SourceIssueDate { get; set; }

    /// <summary>
    /// TCJ担当。
    /// </summary>
    /// <remarks>
    /// TXT：From=105，Len=20，To=124。
    /// </remarks>
    public string? SourceTcjOwner { get; set; }

    /// <summary>
    /// TCJ依赖。
    /// </summary>
    /// <remarks>
    /// TXT：From=125，Len=20，To=144。
    /// </remarks>
    public string? SourceTcjDependency { get; set; }

    /// <summary>
    /// 设变会议。
    /// </summary>
    /// <remarks>
    /// TXT：From=145，Len=20，To=164。
    /// </remarks>
    public string? SourceEcMeeting { get; set; }

    /// <summary>
    /// PP番号。
    /// </summary>
    /// <remarks>
    /// TXT：From=165，Len=10，To=174。
    /// </remarks>
    public string? SourcePpCode { get; set; }

    /// <summary>
    /// 技联书。
    /// </summary>
    /// <remarks>
    /// TXT：From=175，Len=10，To=184。
    /// </remarks>
    public string? SourceTechnicalNoticeCode { get; set; }

    /// <summary>
    /// 实施。
    /// </summary>
    /// <remarks>
    /// TXT：From=185，Len=40，To=224。
    /// </remarks>
    public string? SourceImplementation { get; set; }

    /// <summary>
    /// 主变更理由。
    /// </summary>
    /// <remarks>
    /// TXT：From=225，Len=40，To=264。
    /// </remarks>
    public string? SourceMainChangeReason { get; set; }

    /// <summary>
    /// 次变更理由。
    /// </summary>
    /// <remarks>
    /// TXT：From=265，Len=40，To=304。
    /// </remarks>
    public string? SourceSecondaryChangeReason { get; set; }

    /// <summary>
    /// 安规。
    /// </summary>
    /// <remarks>
    /// TXT：From=305，Len=40，To=344。
    /// </remarks>
    public string? SourceSafetyRegulation { get; set; }

    /// <summary>
    /// 进行状况。
    /// </summary>
    /// <remarks>
    /// TXT：From=345，Len=40，To=384。
    /// </remarks>
    public string? SourceProgressStatus { get; set; }

    /// <summary>
    /// 机番管理。
    /// </summary>
    /// <remarks>
    /// TXT：From=385，Len=40，To=424。
    /// </remarks>
    public string? SourceSerialNumberControl { get; set; }

    /// <summary>
    /// 客户承认。
    /// </summary>
    /// <remarks>
    /// TXT：From=425，Len=40，To=464。
    /// </remarks>
    public string? SourceCustomerApproval { get; set; }

    /// <summary>
    /// 服务手册订正。
    /// </summary>
    /// <remarks>
    /// TXT：From=465，Len=40，To=504。
    /// </remarks>
    public string? SourceServiceManualRevision { get; set; }

    /// <summary>
    /// 用户手册订正。
    /// </summary>
    /// <remarks>
    /// TXT：From=505，Len=40，To=544。
    /// </remarks>
    public string? SourceUserManualRevision { get; set; }

    /// <summary>
    /// 宣传手册订正。
    /// </summary>
    /// <remarks>
    /// TXT：From=545，Len=40，To=584。
    /// </remarks>
    public string? SourcePromotionManualRevision { get; set; }

    /// <summary>
    /// 标准书订正。
    /// </summary>
    /// <remarks>
    /// TXT：From=585，Len=40，To=624。
    /// </remarks>
    public string? SourceStandardDocumentRevision { get; set; }

    /// <summary>
    /// 情报发行。
    /// </summary>
    /// <remarks>
    /// TXT：From=625，Len=40，To=664。
    /// </remarks>
    public string? SourceInformationRelease { get; set; }

    /// <summary>
    /// 成本变动。
    /// </summary>
    /// <remarks>
    /// TXT：From=665，Len=40，To=704。
    /// </remarks>
    public string? SourceCostChange { get; set; }

    /// <summary>
    /// 单位成本。
    /// </summary>
    /// <remarks>
    /// TXT：From=705，Len=13，To=717；小数点以下 2 位。
    /// </remarks>
    public decimal SourceUnitCost { get; set; } = 0;

    /// <summary>
    /// 模具装备改修费。
    /// </summary>
    /// <remarks>
    /// TXT：From=718，Len=13，To=730；小数点以下 2 位。
    /// </remarks>
    public decimal SourceToolingModificationCost { get; set; } = 0;

    /// <summary>
    /// 相关图纸。
    /// </summary>
    /// <remarks>
    /// TXT：From=731，Len=210，To=940。
    /// </remarks>
    public string? SourceRelatedDrawing { get; set; }

    /// <summary>
    /// 设变内容。
    /// </summary>
    /// <remarks>
    /// TXT：From=941，Len=4000，To=4940。
    /// </remarks>
    public string SourceEcContent { get; set; } = string.Empty;

    /// <summary>
    /// 创建人。
    /// </summary>
    public string CreatedBy { get; set; } = string.Empty;

    /// <summary>
    /// 创建 IP 地址。
    /// </summary>
    public string CreatedIpAddr { get; set; } = string.Empty;

    /// <summary>
    /// 创建时间。
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    /// <summary>
    /// 扩展字段。
    /// </summary>
    /// <remarks>
    /// 扩展字段（JSON 履历等；nvarchar(max)；勿用 ntext——RTRIM/LTRIM/ISJSON 不支持，定时同步脚本会失败）。
    /// 可空。
    /// </remarks>
    public string? ExtField { get; set; }

    /// <summary>
    /// 备注。
    /// </summary>
    /// <remarks>
    /// 备注说明。最长 500 个字符，可空。
    /// </remarks>
    public string? Remark { get; set; }
}

/// <summary>
/// 设变主表更新。
/// </summary>
/// <remarks>
/// 继承新增字段，并按 Id 更新。
/// </remarks>
public sealed class TaktSourceEcHeaderUpdateDto : TaktSourceEcHeaderCreateDto
{
    /// <summary>
    /// 主键 Id。
    /// </summary>
    public long Id { get; set; } = 0;
}

/// <summary>
/// 设变主表导入。
/// </summary>
/// <remarks>
/// 导入字段与新增字段一致，不包含主键。
/// </remarks>
public sealed class TaktSourceEcHeaderImportDto
{
    /// <summary>
    /// 设变号码。
    /// </summary>
    /// <remarks>
    /// TXT：From=1，Len=6，To=6。
    /// </remarks>
    public string SourceEcCode { get; set; } = string.Empty;

    /// <summary>
    /// 机种。
    /// </summary>
    /// <remarks>
    /// TXT：From=7，Len=10，To=16。
    /// </remarks>
    public string SourceModel { get; set; } = "ALL";

    /// <summary>
    /// 标题。
    /// </summary>
    /// <remarks>
    /// TXT：From=17，Len=40，To=56。
    /// </remarks>
    public string SourceTitle { get; set; } = string.Empty;

    /// <summary>
    /// 状态。
    /// </summary>
    /// <remarks>
    /// TXT：From=57，Len=40，To=96。
    /// </remarks>
    public string SourceStatus { get; set; } = string.Empty;

    /// <summary>
    /// 发行日期。
    /// </summary>
    /// <remarks>
    /// TXT：From=97，Len=8，To=104；格式 yyyymmdd。
    /// </remarks>
    public DateTime SourceIssueDate { get; set; }

    /// <summary>
    /// TCJ担当。
    /// </summary>
    /// <remarks>
    /// TXT：From=105，Len=20，To=124。
    /// </remarks>
    public string? SourceTcjOwner { get; set; }

    /// <summary>
    /// TCJ依赖。
    /// </summary>
    /// <remarks>
    /// TXT：From=125，Len=20，To=144。
    /// </remarks>
    public string? SourceTcjDependency { get; set; }

    /// <summary>
    /// 设变会议。
    /// </summary>
    /// <remarks>
    /// TXT：From=145，Len=20，To=164。
    /// </remarks>
    public string? SourceEcMeeting { get; set; }

    /// <summary>
    /// PP番号。
    /// </summary>
    /// <remarks>
    /// TXT：From=165，Len=10，To=174。
    /// </remarks>
    public string? SourcePpCode { get; set; }

    /// <summary>
    /// 技联书。
    /// </summary>
    /// <remarks>
    /// TXT：From=175，Len=10，To=184。
    /// </remarks>
    public string? SourceTechnicalNoticeCode { get; set; }

    /// <summary>
    /// 实施。
    /// </summary>
    /// <remarks>
    /// TXT：From=185，Len=40，To=224。
    /// </remarks>
    public string? SourceImplementation { get; set; }

    /// <summary>
    /// 主变更理由。
    /// </summary>
    /// <remarks>
    /// TXT：From=225，Len=40，To=264。
    /// </remarks>
    public string? SourceMainChangeReason { get; set; }

    /// <summary>
    /// 次变更理由。
    /// </summary>
    /// <remarks>
    /// TXT：From=265，Len=40，To=304。
    /// </remarks>
    public string? SourceSecondaryChangeReason { get; set; }

    /// <summary>
    /// 安规。
    /// </summary>
    /// <remarks>
    /// TXT：From=305，Len=40，To=344。
    /// </remarks>
    public string? SourceSafetyRegulation { get; set; }

    /// <summary>
    /// 进行状况。
    /// </summary>
    /// <remarks>
    /// TXT：From=345，Len=40，To=384。
    /// </remarks>
    public string? SourceProgressStatus { get; set; }

    /// <summary>
    /// 机番管理。
    /// </summary>
    /// <remarks>
    /// TXT：From=385，Len=40，To=424。
    /// </remarks>
    public string? SourceSerialNumberControl { get; set; }

    /// <summary>
    /// 客户承认。
    /// </summary>
    /// <remarks>
    /// TXT：From=425，Len=40，To=464。
    /// </remarks>
    public string? SourceCustomerApproval { get; set; }

    /// <summary>
    /// 服务手册订正。
    /// </summary>
    /// <remarks>
    /// TXT：From=465，Len=40，To=504。
    /// </remarks>
    public string? SourceServiceManualRevision { get; set; }

    /// <summary>
    /// 用户手册订正。
    /// </summary>
    /// <remarks>
    /// TXT：From=505，Len=40，To=544。
    /// </remarks>
    public string? SourceUserManualRevision { get; set; }

    /// <summary>
    /// 宣传手册订正。
    /// </summary>
    /// <remarks>
    /// TXT：From=545，Len=40，To=584。
    /// </remarks>
    public string? SourcePromotionManualRevision { get; set; }

    /// <summary>
    /// 标准书订正。
    /// </summary>
    /// <remarks>
    /// TXT：From=585，Len=40，To=624。
    /// </remarks>
    public string? SourceStandardDocumentRevision { get; set; }

    /// <summary>
    /// 情报发行。
    /// </summary>
    /// <remarks>
    /// TXT：From=625，Len=40，To=664。
    /// </remarks>
    public string? SourceInformationRelease { get; set; }

    /// <summary>
    /// 成本变动。
    /// </summary>
    /// <remarks>
    /// TXT：From=665，Len=40，To=704。
    /// </remarks>
    public string? SourceCostChange { get; set; }

    /// <summary>
    /// 单位成本。
    /// </summary>
    /// <remarks>
    /// TXT：From=705，Len=13，To=717；小数点以下 2 位。
    /// </remarks>
    public decimal SourceUnitCost { get; set; } = 0;

    /// <summary>
    /// 模具装备改修费。
    /// </summary>
    /// <remarks>
    /// TXT：From=718，Len=13，To=730；小数点以下 2 位。
    /// </remarks>
    public decimal SourceToolingModificationCost { get; set; } = 0;

    /// <summary>
    /// 相关图纸。
    /// </summary>
    /// <remarks>
    /// TXT：From=731，Len=210，To=940。
    /// </remarks>
    public string? SourceRelatedDrawing { get; set; }

    /// <summary>
    /// 设变内容。
    /// </summary>
    /// <remarks>
    /// TXT：From=941，Len=4000，To=4940。
    /// </remarks>
    public string SourceEcContent { get; set; } = string.Empty;

    /// <summary>
    /// 创建人。
    /// </summary>
    public string CreatedBy { get; set; } = string.Empty;

    /// <summary>
    /// 创建 IP 地址。
    /// </summary>
    public string CreatedIpAddr { get; set; } = string.Empty;

    /// <summary>
    /// 创建时间。
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    /// <summary>
    /// 扩展字段。
    /// </summary>
    /// <remarks>
    /// 扩展字段（JSON 履历等；nvarchar(max)；勿用 ntext——RTRIM/LTRIM/ISJSON 不支持，定时同步脚本会失败）。
    /// 可空。
    /// </remarks>
    public string? ExtField { get; set; }

    /// <summary>
    /// 备注。
    /// </summary>
    /// <remarks>
    /// 备注说明。最长 500 个字符，可空。
    /// </remarks>
    public string? Remark { get; set; }
}

/// <summary>
/// 设变主表导出。
/// </summary>
/// <remarks>
/// 导出列表字段。
/// </remarks>
public sealed class TaktSourceEcHeaderExportDto
{
    /// <summary>
    /// 主键 Id。
    /// </summary>
    public long Id { get; set; } = 0;

    /// <summary>
    /// 设变号码。
    /// </summary>
    /// <remarks>
    /// TXT：From=1，Len=6，To=6。
    /// </remarks>
    public string SourceEcCode { get; set; } = string.Empty;

    /// <summary>
    /// 机种。
    /// </summary>
    /// <remarks>
    /// TXT：From=7，Len=10，To=16。
    /// </remarks>
    public string SourceModel { get; set; } = "ALL";

    /// <summary>
    /// 标题。
    /// </summary>
    /// <remarks>
    /// TXT：From=17，Len=40，To=56。
    /// </remarks>
    public string SourceTitle { get; set; } = string.Empty;

    /// <summary>
    /// 状态。
    /// </summary>
    /// <remarks>
    /// TXT：From=57，Len=40，To=96。
    /// </remarks>
    public string SourceStatus { get; set; } = string.Empty;

    /// <summary>
    /// 发行日期。
    /// </summary>
    /// <remarks>
    /// TXT：From=97，Len=8，To=104；格式 yyyymmdd。
    /// </remarks>
    public DateTime SourceIssueDate { get; set; }

    /// <summary>
    /// TCJ担当。
    /// </summary>
    /// <remarks>
    /// TXT：From=105，Len=20，To=124。
    /// </remarks>
    public string? SourceTcjOwner { get; set; }

    /// <summary>
    /// TCJ依赖。
    /// </summary>
    /// <remarks>
    /// TXT：From=125，Len=20，To=144。
    /// </remarks>
    public string? SourceTcjDependency { get; set; }

    /// <summary>
    /// 设变会议。
    /// </summary>
    /// <remarks>
    /// TXT：From=145，Len=20，To=164。
    /// </remarks>
    public string? SourceEcMeeting { get; set; }

    /// <summary>
    /// PP番号。
    /// </summary>
    /// <remarks>
    /// TXT：From=165，Len=10，To=174。
    /// </remarks>
    public string? SourcePpCode { get; set; }

    /// <summary>
    /// 技联书。
    /// </summary>
    /// <remarks>
    /// TXT：From=175，Len=10，To=184。
    /// </remarks>
    public string? SourceTechnicalNoticeCode { get; set; }

    /// <summary>
    /// 实施。
    /// </summary>
    /// <remarks>
    /// TXT：From=185，Len=40，To=224。
    /// </remarks>
    public string? SourceImplementation { get; set; }

    /// <summary>
    /// 主变更理由。
    /// </summary>
    /// <remarks>
    /// TXT：From=225，Len=40，To=264。
    /// </remarks>
    public string? SourceMainChangeReason { get; set; }

    /// <summary>
    /// 次变更理由。
    /// </summary>
    /// <remarks>
    /// TXT：From=265，Len=40，To=304。
    /// </remarks>
    public string? SourceSecondaryChangeReason { get; set; }

    /// <summary>
    /// 安规。
    /// </summary>
    /// <remarks>
    /// TXT：From=305，Len=40，To=344。
    /// </remarks>
    public string? SourceSafetyRegulation { get; set; }

    /// <summary>
    /// 进行状况。
    /// </summary>
    /// <remarks>
    /// TXT：From=345，Len=40，To=384。
    /// </remarks>
    public string? SourceProgressStatus { get; set; }

    /// <summary>
    /// 机番管理。
    /// </summary>
    /// <remarks>
    /// TXT：From=385，Len=40，To=424。
    /// </remarks>
    public string? SourceSerialNumberControl { get; set; }

    /// <summary>
    /// 客户承认。
    /// </summary>
    /// <remarks>
    /// TXT：From=425，Len=40，To=464。
    /// </remarks>
    public string? SourceCustomerApproval { get; set; }

    /// <summary>
    /// 服务手册订正。
    /// </summary>
    /// <remarks>
    /// TXT：From=465，Len=40，To=504。
    /// </remarks>
    public string? SourceServiceManualRevision { get; set; }

    /// <summary>
    /// 用户手册订正。
    /// </summary>
    /// <remarks>
    /// TXT：From=505，Len=40，To=544。
    /// </remarks>
    public string? SourceUserManualRevision { get; set; }

    /// <summary>
    /// 宣传手册订正。
    /// </summary>
    /// <remarks>
    /// TXT：From=545，Len=40，To=584。
    /// </remarks>
    public string? SourcePromotionManualRevision { get; set; }

    /// <summary>
    /// 标准书订正。
    /// </summary>
    /// <remarks>
    /// TXT：From=585，Len=40，To=624。
    /// </remarks>
    public string? SourceStandardDocumentRevision { get; set; }

    /// <summary>
    /// 情报发行。
    /// </summary>
    /// <remarks>
    /// TXT：From=625，Len=40，To=664。
    /// </remarks>
    public string? SourceInformationRelease { get; set; }

    /// <summary>
    /// 成本变动。
    /// </summary>
    /// <remarks>
    /// TXT：From=665，Len=40，To=704。
    /// </remarks>
    public string? SourceCostChange { get; set; }

    /// <summary>
    /// 单位成本。
    /// </summary>
    /// <remarks>
    /// TXT：From=705，Len=13，To=717；小数点以下 2 位。
    /// </remarks>
    public decimal SourceUnitCost { get; set; } = 0;

    /// <summary>
    /// 模具装备改修费。
    /// </summary>
    /// <remarks>
    /// TXT：From=718，Len=13，To=730；小数点以下 2 位。
    /// </remarks>
    public decimal SourceToolingModificationCost { get; set; } = 0;

    /// <summary>
    /// 相关图纸。
    /// </summary>
    /// <remarks>
    /// TXT：From=731，Len=210，To=940。
    /// </remarks>
    public string? SourceRelatedDrawing { get; set; }

    /// <summary>
    /// 设变内容。
    /// </summary>
    /// <remarks>
    /// TXT：From=941，Len=4000，To=4940。
    /// </remarks>
    public string SourceEcContent { get; set; } = string.Empty;

    /// <summary>
    /// 创建人。
    /// </summary>
    public string CreatedBy { get; set; } = string.Empty;

    /// <summary>
    /// 创建 IP 地址。
    /// </summary>
    public string CreatedIpAddr { get; set; } = string.Empty;

    /// <summary>
    /// 创建时间。
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    /// <summary>
    /// 更新人。
    /// </summary>
    public string? UpdatedBy { get; set; }

    /// <summary>
    /// 更新 IP 地址。
    /// </summary>
    public string? UpdatedIpAddr { get; set; }

    /// <summary>
    /// 更新时间。
    /// </summary>
    public DateTime? UpdatedAt { get; set; }

    /// <summary>
    /// 是否删除。
    /// </summary>
    /// <remarks>
    /// 0=未删除，1=已删除。
    /// </remarks>
    public int IsDeleted { get; set; } = 0;

    /// <summary>
    /// 删除人。
    /// </summary>
    /// <remarks>
    /// 软删除时写入操作用户；未删除时为空。
    /// </remarks>
    public string? DeletedBy { get; set; }

    /// <summary>
    /// 删除 IP 地址。
    /// </summary>
    /// <remarks>
    /// 软删除时写入操作 IP；未删除时为空。
    /// </remarks>
    public string? DeletedIpAddr { get; set; }

    /// <summary>
    /// 删除时间。
    /// </summary>
    /// <remarks>
    /// 软删除时写入删除时刻；未删除时为空。
    /// </remarks>
    public DateTime? DeletedAt { get; set; }

    /// <summary>
    /// 扩展字段。
    /// </summary>
    /// <remarks>
    /// 扩展字段（JSON 履历等；nvarchar(max)；勿用 ntext——RTRIM/LTRIM/ISJSON 不支持，定时同步脚本会失败）。
    /// 可空。
    /// </remarks>
    public string? ExtField { get; set; }

    /// <summary>
    /// 备注。
    /// </summary>
    /// <remarks>
    /// 备注说明。最长 500 个字符，可空。
    /// </remarks>
    public string? Remark { get; set; }
}
