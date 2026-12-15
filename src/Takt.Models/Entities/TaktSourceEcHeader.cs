// ========================================
// 项目名称：节拍·Takt.EcnTxt
// 命名空间：Takt.Models
// 文件名称：TaktSourceEcHeader.cs
// 创建时间：2026-12-14
// 创建人：Takt365(Cursor AI)
// 功能描述：设变主表实体，字段与 ec.txt layout 一一对应。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using SqlSugar;

namespace Takt.Models.Entities;

/// <summary>
/// 设变主表。
/// </summary>
/// <remarks>
/// 表名：Takt_EcnTxt_EcHeader。对应文件：ec.txt。
/// </remarks>
[SugarTable("Takt_EcnTxt_EcHeader", "设变主表")]
[SugarIndex("ux_Takt_EcnTxt_EcHeader_SourceEcCode", nameof(SourceEcCode), OrderByType.Asc, true)]
public class TaktSourceEcHeader
{
    /// <summary>
    /// 主键 Id。
    /// </summary>
    [SugarColumn(ColumnName = "Id", IsPrimaryKey = true, ColumnDataType = "bigint", IsNullable = false)]
    public long Id { get; set; }

    /// <summary>
    /// 设变号码。
    /// </summary>
    /// <remarks>
    /// TXT：From=1，Len=6，To=6。
    /// </remarks>
    [SugarColumn(ColumnName = "SourceEcCode", ColumnDescription = "设变号码", Length = 6, ColumnDataType = "nvarchar", IsNullable = false)]
    public string SourceEcCode { get; set; } = string.Empty;

    /// <summary>
    /// 机种。
    /// </summary>
    /// <remarks>
    /// TXT：From=7，Len=10，To=16。
    /// </remarks>
    [SugarColumn(ColumnName = "SourceModel", ColumnDescription = "机种", Length = 10, ColumnDataType = "nvarchar", IsNullable = false)]
    public string SourceModel { get; set; } = "ALL";

    /// <summary>
    /// 标题。
    /// </summary>
    /// <remarks>
    /// TXT：From=17，Len=40，To=56。
    /// </remarks>
    [SugarColumn(ColumnName = "SourceTitle", ColumnDescription = "标题", Length = 40, ColumnDataType = "nvarchar", IsNullable = false)]
    public string SourceTitle { get; set; } = string.Empty;

    /// <summary>
    /// 状态。
    /// </summary>
    /// <remarks>
    /// TXT：From=57，Len=40，To=96。
    /// </remarks>
    [SugarColumn(ColumnName = "SourceStatus", ColumnDescription = "状态", Length = 40, ColumnDataType = "nvarchar", IsNullable = false)]
    public string SourceStatus { get; set; } = string.Empty;

    /// <summary>
    /// 发行日期。
    /// </summary>
    /// <remarks>
    /// TXT：From=97，Len=8，To=104；格式 yyyymmdd。
    /// </remarks>
    [SugarColumn(ColumnName = "SourceIssueDate", ColumnDescription = "发行日期", ColumnDataType = "date", IsNullable = false)]
    public DateTime SourceIssueDate { get; set; }

    /// <summary>
    /// TCJ担当。
    /// </summary>
    /// <remarks>
    /// TXT：From=105，Len=20，To=124。
    /// </remarks>
    [SugarColumn(ColumnName = "SourceTcjOwner", ColumnDescription = "TCJ担当", Length = 20, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? SourceTcjOwner { get; set; }

    /// <summary>
    /// TCJ依赖。
    /// </summary>
    /// <remarks>
    /// TXT：From=125，Len=20，To=144。
    /// </remarks>
    [SugarColumn(ColumnName = "SourceTcjDependency", ColumnDescription = "TCJ依赖", Length = 20, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? SourceTcjDependency { get; set; }

    /// <summary>
    /// 设变会议。
    /// </summary>
    /// <remarks>
    /// TXT：From=145，Len=20，To=164。
    /// </remarks>
    [SugarColumn(ColumnName = "SourceEcMeeting", ColumnDescription = "设变会议", Length = 20, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? SourceEcMeeting { get; set; }

    /// <summary>
    /// PP番号。
    /// </summary>
    /// <remarks>
    /// TXT：From=165，Len=10，To=174。
    /// </remarks>
    [SugarColumn(ColumnName = "SourcePpCode", ColumnDescription = "PP番号", Length = 10, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? SourcePpCode { get; set; }

    /// <summary>
    /// 技联书。
    /// </summary>
    /// <remarks>
    /// TXT：From=175，Len=10，To=184。
    /// </remarks>
    [SugarColumn(ColumnName = "SourceTechnicalNoticeCode", ColumnDescription = "技联书", Length = 10, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? SourceTechnicalNoticeCode { get; set; }

    /// <summary>
    /// 实施。
    /// </summary>
    /// <remarks>
    /// TXT：From=185，Len=40，To=224。
    /// </remarks>
    [SugarColumn(ColumnName = "SourceImplementation", ColumnDescription = "实施", Length = 40, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? SourceImplementation { get; set; }

    /// <summary>
    /// 主变更理由。
    /// </summary>
    /// <remarks>
    /// TXT：From=225，Len=40，To=264。
    /// </remarks>
    [SugarColumn(ColumnName = "SourceMainChangeReason", ColumnDescription = "主变更理由", Length = 40, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? SourceMainChangeReason { get; set; }

    /// <summary>
    /// 次变更理由。
    /// </summary>
    /// <remarks>
    /// TXT：From=265，Len=40，To=304。
    /// </remarks>
    [SugarColumn(ColumnName = "SourceSecondaryChangeReason", ColumnDescription = "次变更理由", Length = 40, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? SourceSecondaryChangeReason { get; set; }

    /// <summary>
    /// 安规。
    /// </summary>
    /// <remarks>
    /// TXT：From=305，Len=40，To=344。
    /// </remarks>
    [SugarColumn(ColumnName = "SourceSafetyRegulation", ColumnDescription = "安规", Length = 40, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? SourceSafetyRegulation { get; set; }

    /// <summary>
    /// 进行状况。
    /// </summary>
    /// <remarks>
    /// TXT：From=345，Len=40，To=384。
    /// </remarks>
    [SugarColumn(ColumnName = "SourceProgressStatus", ColumnDescription = "进行状况", Length = 40, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? SourceProgressStatus { get; set; }

    /// <summary>
    /// 机番管理。
    /// </summary>
    /// <remarks>
    /// TXT：From=385，Len=40，To=424。
    /// </remarks>
    [SugarColumn(ColumnName = "SourceSerialNumberControl", ColumnDescription = "机番管理", Length = 40, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? SourceSerialNumberControl { get; set; }

    /// <summary>
    /// 客户承认。
    /// </summary>
    /// <remarks>
    /// TXT：From=425，Len=40，To=464。
    /// </remarks>
    [SugarColumn(ColumnName = "SourceCustomerApproval", ColumnDescription = "客户承认", Length = 40, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? SourceCustomerApproval { get; set; }

    /// <summary>
    /// 服务手册订正。
    /// </summary>
    /// <remarks>
    /// TXT：From=465，Len=40，To=504。
    /// </remarks>
    [SugarColumn(ColumnName = "SourceServiceManualRevision", ColumnDescription = "服务手册订正", Length = 40, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? SourceServiceManualRevision { get; set; }

    /// <summary>
    /// 用户手册订正。
    /// </summary>
    /// <remarks>
    /// TXT：From=505，Len=40，To=544。
    /// </remarks>
    [SugarColumn(ColumnName = "SourceUserManualRevision", ColumnDescription = "用户手册订正", Length = 40, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? SourceUserManualRevision { get; set; }

    /// <summary>
    /// 宣传手册订正。
    /// </summary>
    /// <remarks>
    /// TXT：From=545，Len=40，To=584。
    /// </remarks>
    [SugarColumn(ColumnName = "SourcePromotionManualRevision", ColumnDescription = "宣传手册订正", Length = 40, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? SourcePromotionManualRevision { get; set; }

    /// <summary>
    /// 标准书订正。
    /// </summary>
    /// <remarks>
    /// TXT：From=585，Len=40，To=624。
    /// </remarks>
    [SugarColumn(ColumnName = "SourceStandardDocumentRevision", ColumnDescription = "标准书订正", Length = 40, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? SourceStandardDocumentRevision { get; set; }

    /// <summary>
    /// 情报发行。
    /// </summary>
    /// <remarks>
    /// TXT：From=625，Len=40，To=664。
    /// </remarks>
    [SugarColumn(ColumnName = "SourceInformationRelease", ColumnDescription = "情报发行", Length = 40, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? SourceInformationRelease { get; set; }

    /// <summary>
    /// 成本变动。
    /// </summary>
    /// <remarks>
    /// TXT：From=665，Len=40，To=704。
    /// </remarks>
    [SugarColumn(ColumnName = "SourceCostChange", ColumnDescription = "成本变动", Length = 40, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? SourceCostChange { get; set; }

    /// <summary>
    /// 单位成本。
    /// </summary>
    /// <remarks>
    /// TXT：From=705，Len=13，To=717；小数点以下 2 位。
    /// </remarks>
    [SugarColumn(ColumnName = "SourceUnitCost", ColumnDescription = "单位成本", ColumnDataType = "decimal", Length = 13, DecimalDigits = 2, IsNullable = false)]
    public decimal SourceUnitCost { get; set; }

    /// <summary>
    /// 模具装备改修费。
    /// </summary>
    /// <remarks>
    /// TXT：From=718，Len=13，To=730；小数点以下 2 位。
    /// </remarks>
    [SugarColumn(ColumnName = "SourceToolingModificationCost", ColumnDescription = "模具装备改修费", ColumnDataType = "decimal", Length = 13, DecimalDigits = 2, IsNullable = false)]
    public decimal SourceToolingModificationCost { get; set; }

    /// <summary>
    /// 相关图纸。
    /// </summary>
    /// <remarks>
    /// TXT：From=731，Len=210，To=940。
    /// </remarks>
    [SugarColumn(ColumnName = "SourceRelatedDrawing", ColumnDescription = "相关图纸", Length = 210, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? SourceRelatedDrawing { get; set; }

    /// <summary>
    /// 设变内容。
    /// </summary>
    /// <remarks>
    /// TXT：From=941，Len=4000，To=4940。
    /// </remarks>
    [SugarColumn(ColumnName = "SourceEcContent", ColumnDescription = "设变内容", Length = 4000, ColumnDataType = "nvarchar", IsNullable = false)]
    public string SourceEcContent { get; set; } = string.Empty;

    /// <summary>
    /// 创建人。
    /// </summary>
    [SugarColumn(ColumnName = "CreatedBy", ColumnDescription = "创建人", Length = 100, ColumnDataType = "nvarchar", IsNullable = false)]
    public string CreatedBy { get; set; } = string.Empty;

    /// <summary>
    /// 创建 IP 地址。
    /// </summary>
    [SugarColumn(ColumnName = "CreatedIpAddr", ColumnDescription = "创建IP", Length = 200, ColumnDataType = "nvarchar", IsNullable = false)]
    public string CreatedIpAddr { get; set; } = string.Empty;

    /// <summary>
    /// 创建时间。
    /// </summary>
    [SugarColumn(ColumnName = "CreatedAt", ColumnDescription = "创建时间", ColumnDataType = "datetime", IsNullable = false)]
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    /// <summary>
    /// 更新人。
    /// </summary>
    [SugarColumn(ColumnName = "UpdatedBy", ColumnDescription = "更新人", Length = 100, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? UpdatedBy { get; set; }

    /// <summary>
    /// 更新 IP 地址。
    /// </summary>
    [SugarColumn(ColumnName = "UpdatedIpAddr", ColumnDescription = "更新IP", Length = 200, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? UpdatedIpAddr { get; set; }

    /// <summary>
    /// 更新时间。
    /// </summary>
    [SugarColumn(ColumnName = "UpdatedAt", ColumnDescription = "更新时间", ColumnDataType = "datetime", IsNullable = true)]
    public DateTime? UpdatedAt { get; set; }

    /// <summary>
    /// 是否删除。
    /// </summary>
    /// <remarks>
    /// 0=未删除，1=已删除。
    /// </remarks>
    [SugarColumn(ColumnName = "IsDeleted", ColumnDescription = "是否删除", ColumnDataType = "int", IsNullable = false)]
    public int IsDeleted { get; set; }

    /// <summary>
    /// 删除人。
    /// </summary>
    [SugarColumn(ColumnName = "DeletedBy", ColumnDescription = "删除人", Length = 100, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? DeletedBy { get; set; }

    /// <summary>
    /// 删除 IP 地址。
    /// </summary>
    [SugarColumn(ColumnName = "DeletedIpAddr", ColumnDescription = "删除IP", Length = 200, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? DeletedIpAddr { get; set; }

    /// <summary>
    /// 删除时间。
    /// </summary>
    [SugarColumn(ColumnName = "DeletedAt", ColumnDescription = "删除时间", ColumnDataType = "datetime", IsNullable = true)]
    public DateTime? DeletedAt { get; set; }
}

