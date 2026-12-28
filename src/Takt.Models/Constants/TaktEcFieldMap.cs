// ========================================
// 项目名称：节拍·Takt.EcnTxt
// 命名空间：Takt.Models.Constants
// 文件名称：TaktEcFieldMap.cs
// 创建时间：2026-12-14
// 创建人：Takt365(Cursor AI)
// 功能描述：TXT/实体属性与设变表 Sap 列名内部映射。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Entities;
using Takt.Models.Entities.Auth;
using Takt.Models.Entities.Biz;

namespace Takt.Models.Constants;

/// <summary>
/// 单字段映射：实体属性 ↔ Sap 列名。
/// </summary>
/// <param name="PropertyName">
/// 实体属性名（本工具表列名）。
/// </param>
/// <param name="SapCode">
/// 短码，如 Z001 / S001。
/// </param>
/// <param name="SapColumnName">
/// 现有表列名，如 D_SAP_ZPABD_Z001。
/// </param>
public readonly record struct TaktEcFieldMapping(string PropertyName, string SapCode, string SapColumnName);

/// <summary>
/// 主表 / 子表字段映射表。
/// </summary>
/// <remarks>
/// 顺序与 <see cref="TaktEcTxtLayout"/> 一致。
/// <para><b>仅同步</b>使用 Sap 列名（D_SAP_ZPABD_Z* / S*）；导入/初始化不走本映射。</para>
/// <para>PropertyNames 可供排除清单等引用业务属性名；Guid、Remark、Id、LineNumber、审计列为孤儿列。</para>
/// </remarks>
public static class TaktEcFieldMap
{
    /// <summary>
    /// Sap 列名前缀。
    /// </summary>
    public const string SapColumnPrefix = "D_SAP_ZPABD_";

    /// <summary>
    /// 主表映射（Z001–Z027）。
    /// </summary>
    public static readonly TaktEcFieldMapping[] HeaderMappings =
    [
        new(nameof(TaktSourceEcHeader.SourceEcCode), "Z001", SapColumnPrefix + "Z001"),
        new(nameof(TaktSourceEcHeader.SourceModel), "Z002", SapColumnPrefix + "Z002"),
        new(nameof(TaktSourceEcHeader.SourceTitle), "Z003", SapColumnPrefix + "Z003"),
        new(nameof(TaktSourceEcHeader.SourceStatus), "Z004", SapColumnPrefix + "Z004"),
        new(nameof(TaktSourceEcHeader.SourceIssueDate), "Z005", SapColumnPrefix + "Z005"),
        new(nameof(TaktSourceEcHeader.SourceTcjOwner), "Z006", SapColumnPrefix + "Z006"),
        new(nameof(TaktSourceEcHeader.SourceTcjDependency), "Z007", SapColumnPrefix + "Z007"),
        new(nameof(TaktSourceEcHeader.SourceEcMeeting), "Z008", SapColumnPrefix + "Z008"),
        new(nameof(TaktSourceEcHeader.SourcePpCode), "Z009", SapColumnPrefix + "Z009"),
        new(nameof(TaktSourceEcHeader.SourceTechnicalNoticeCode), "Z010", SapColumnPrefix + "Z010"),
        new(nameof(TaktSourceEcHeader.SourceImplementation), "Z011", SapColumnPrefix + "Z011"),
        new(nameof(TaktSourceEcHeader.SourceMainChangeReason), "Z012", SapColumnPrefix + "Z012"),
        new(nameof(TaktSourceEcHeader.SourceSecondaryChangeReason), "Z013", SapColumnPrefix + "Z013"),
        new(nameof(TaktSourceEcHeader.SourceSafetyRegulation), "Z014", SapColumnPrefix + "Z014"),
        new(nameof(TaktSourceEcHeader.SourceProgressStatus), "Z015", SapColumnPrefix + "Z015"),
        new(nameof(TaktSourceEcHeader.SourceSerialNumberControl), "Z016", SapColumnPrefix + "Z016"),
        new(nameof(TaktSourceEcHeader.SourceCustomerApproval), "Z017", SapColumnPrefix + "Z017"),
        new(nameof(TaktSourceEcHeader.SourceServiceManualRevision), "Z018", SapColumnPrefix + "Z018"),
        new(nameof(TaktSourceEcHeader.SourceUserManualRevision), "Z019", SapColumnPrefix + "Z019"),
        new(nameof(TaktSourceEcHeader.SourcePromotionManualRevision), "Z020", SapColumnPrefix + "Z020"),
        new(nameof(TaktSourceEcHeader.SourceStandardDocumentRevision), "Z021", SapColumnPrefix + "Z021"),
        new(nameof(TaktSourceEcHeader.SourceInformationRelease), "Z022", SapColumnPrefix + "Z022"),
        new(nameof(TaktSourceEcHeader.SourceCostChange), "Z023", SapColumnPrefix + "Z023"),
        new(nameof(TaktSourceEcHeader.SourceUnitCost), "Z024", SapColumnPrefix + "Z024"),
        new(nameof(TaktSourceEcHeader.SourceToolingModificationCost), "Z025", SapColumnPrefix + "Z025"),
        new(nameof(TaktSourceEcHeader.SourceRelatedDrawing), "Z026", SapColumnPrefix + "Z026"),
        new(nameof(TaktSourceEcHeader.SourceEcContent), "Z027", SapColumnPrefix + "Z027"),
    ];

    /// <summary>
    /// 子表映射（S001–S017）。
    /// </summary>
    public static readonly TaktEcFieldMapping[] LineMappings =
    [
        new(nameof(TaktSourceEcLine.SourceEcCode), "S001", SapColumnPrefix + "S001"),
        new(nameof(TaktSourceEcLine.SourceRootMaterialCode), "S002", SapColumnPrefix + "S002"),
        new(nameof(TaktSourceEcLine.SourceParentMaterialCode), "S003", SapColumnPrefix + "S003"),
        new(nameof(TaktSourceEcLine.SourceOldMaterialCode), "S004", SapColumnPrefix + "S004"),
        new(nameof(TaktSourceEcLine.SourceOldMaterialDescription), "S005", SapColumnPrefix + "S005"),
        new(nameof(TaktSourceEcLine.SourceOldUsageQuantity), "S006", SapColumnPrefix + "S006"),
        new(nameof(TaktSourceEcLine.SourceOldItemPosition), "S007", SapColumnPrefix + "S007"),
        new(nameof(TaktSourceEcLine.SourceNewMaterialCode), "S008", SapColumnPrefix + "S008"),
        new(nameof(TaktSourceEcLine.SourceNewMaterialDescription), "S009", SapColumnPrefix + "S009"),
        new(nameof(TaktSourceEcLine.SourceNewUsageQuantity), "S010", SapColumnPrefix + "S010"),
        new(nameof(TaktSourceEcLine.SourceNewItemPosition), "S011", SapColumnPrefix + "S011"),
        new(nameof(TaktSourceEcLine.SourceBomCode), "S012", SapColumnPrefix + "S012"),
        new(nameof(TaktSourceEcLine.SourceCompatibility), "S013", SapColumnPrefix + "S013"),
        new(nameof(TaktSourceEcLine.Source2ndVendor), "S014", SapColumnPrefix + "S014"),
        new(nameof(TaktSourceEcLine.SourceInstruction), "S015", SapColumnPrefix + "S015"),
        new(nameof(TaktSourceEcLine.SourceOldPartDisposition), "S016", SapColumnPrefix + "S016"),
        new(nameof(TaktSourceEcLine.SourceBomValidFrom), "S017", SapColumnPrefix + "S017"),
    ];

    /// <summary>
    /// 主表业务属性名（Z001–Z027），导入/同步/审计仅认此集合。
    /// </summary>
    public static IReadOnlyList<string> HeaderPropertyNames { get; } =
        HeaderMappings.Select(x => x.PropertyName).ToArray();

    /// <summary>
    /// 子表业务属性名（S001–S017），不含库内关联列。
    /// </summary>
    public static IReadOnlyList<string> LinePropertyNames { get; } =
        LineMappings.Select(x => x.PropertyName).ToArray();

    /// <summary>
    /// 主表 Sap 业务列名（D_SAP_ZPABD_Z001–Z027）。
    /// </summary>
    public static IReadOnlyList<string> HeaderSapColumnNames { get; } =
        HeaderMappings.Select(x => x.SapColumnName).ToArray();

    /// <summary>
    /// 子表 Sap 业务列名（D_SAP_ZPABD_S001–S017）。
    /// </summary>
    public static IReadOnlyList<string> LineSapColumnNames { get; } =
        LineMappings.Select(x => x.SapColumnName).ToArray();
}

