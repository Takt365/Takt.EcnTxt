// ========================================
// 项目名称：节拍·Takt.EcnTxt
// 命名空间：Takt.Models.Constants
// 文件名称：TaktEcTxtLayout.cs
// 创建时间：2026-12-14
// 创建人：Takt365(Cursor AI)
// 功能描述：按实体属性定义 ec.txt / ec-sub.txt 固定长度 From/Len（SAP 4110/UTF-8 字节）。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Entities;
using Takt.Models.Entities.Auth;
using Takt.Models.Entities.Biz;

namespace Takt.Models.Constants;

/// <summary>
/// 固定长度 TXT 字段定义。
/// </summary>
/// <param name="PropertyName">
/// 对应实体属性名。
/// </param>
/// <param name="From">
/// 起始位置（1-based）。
/// </param>
/// <param name="Len">
/// 字节长度（SAP 4110 / UTF-8）。
/// </param>
/// <remarks>
/// PropertyName 与 TaktSourceEcHeader / TaktSourceEcLine 属性一一对应。
/// From 为 1-based；Len 为字节长度。
/// </remarks>
public readonly record struct TaktFixedField(string PropertyName, int From = 0, int Len = 0)
{
    /// <summary>
    /// 0-based 起始下标。
    /// </summary>
    public int ZeroBasedStart => From - 1;
}

/// <summary>
/// 主表 ec.txt / 子表 ec-sub.txt 的 layout。
/// </summary>
/// <remarks>
/// 字段名直接引用实体属性，避免与实体定义脱节。
/// 整文件无制表符时严格按 From/Len 固定宽；有制表符时严格按本数组顺序映射各列。
/// </remarks>
public static class TaktEcTxtLayout
{
    /// <summary>
    /// 主表一行理论总长度（含设变内容字段）。
    /// </summary>
    /// <remarks>
    /// 对应 To=4940。
    /// </remarks>
    public const int HeaderTotalLen = 4940;

    /// <summary>
    /// 子表一行总长度。
    /// </summary>
    /// <remarks>
    /// 对应 To=300。
    /// </remarks>
    public const int LineTotalLen = 300;

    /// <summary>
    /// 主表字段定义（与 <see cref="TaktSourceEcHeader"/> 业务属性一一对应）。
    /// </summary>
    public static readonly TaktFixedField[] HeaderFields =
    [
        new(nameof(TaktSourceEcHeader.SourceEcCode), 1, 6),
        new(nameof(TaktSourceEcHeader.SourceModel), 7, 10),
        new(nameof(TaktSourceEcHeader.SourceTitle), 17, 40),
        new(nameof(TaktSourceEcHeader.SourceStatus), 57, 40),
        new(nameof(TaktSourceEcHeader.SourceIssueDate), 97, 8),
        new(nameof(TaktSourceEcHeader.SourceTcjOwner), 105, 20),
        new(nameof(TaktSourceEcHeader.SourceTcjDependency), 125, 20),
        new(nameof(TaktSourceEcHeader.SourceEcMeeting), 145, 20),
        new(nameof(TaktSourceEcHeader.SourcePpCode), 165, 10),
        new(nameof(TaktSourceEcHeader.SourceTechnicalNoticeCode), 175, 10),
        new(nameof(TaktSourceEcHeader.SourceImplementation), 185, 40),
        new(nameof(TaktSourceEcHeader.SourceMainChangeReason), 225, 40),
        new(nameof(TaktSourceEcHeader.SourceSecondaryChangeReason), 265, 40),
        new(nameof(TaktSourceEcHeader.SourceSafetyRegulation), 305, 40),
        new(nameof(TaktSourceEcHeader.SourceProgressStatus), 345, 40),
        new(nameof(TaktSourceEcHeader.SourceSerialNumberControl), 385, 40),
        new(nameof(TaktSourceEcHeader.SourceCustomerApproval), 425, 40),
        new(nameof(TaktSourceEcHeader.SourceServiceManualRevision), 465, 40),
        new(nameof(TaktSourceEcHeader.SourceUserManualRevision), 505, 40),
        new(nameof(TaktSourceEcHeader.SourcePromotionManualRevision), 545, 40),
        new(nameof(TaktSourceEcHeader.SourceStandardDocumentRevision), 585, 40),
        new(nameof(TaktSourceEcHeader.SourceInformationRelease), 625, 40),
        new(nameof(TaktSourceEcHeader.SourceCostChange), 665, 40),
        new(nameof(TaktSourceEcHeader.SourceUnitCost), 705, 13),
        new(nameof(TaktSourceEcHeader.SourceToolingModificationCost), 718, 13),
        new(nameof(TaktSourceEcHeader.SourceRelatedDrawing), 731, 210),
        new(nameof(TaktSourceEcHeader.SourceEcContent), 941, 4000),
    ];

    /// <summary>
    /// 子表字段定义（与 <see cref="TaktSourceEcLine"/> 业务属性一一对应）。
    /// </summary>
    /// <remarks>
    /// 不含 SourceEcHeaderId / LineNumber / IsObsolete（库表字段，非 TXT）。
    /// </remarks>
    public static readonly TaktFixedField[] LineFields =
    [
        new(nameof(TaktSourceEcLine.SourceEcCode), 1, 6),
        new(nameof(TaktSourceEcLine.SourceRootMaterialCode), 7, 20),
        new(nameof(TaktSourceEcLine.SourceParentMaterialCode), 27, 20),
        new(nameof(TaktSourceEcLine.SourceOldMaterialCode), 47, 20),
        new(nameof(TaktSourceEcLine.SourceOldMaterialDescription), 67, 40),
        new(nameof(TaktSourceEcLine.SourceOldUsageQuantity), 107, 13),
        new(nameof(TaktSourceEcLine.SourceOldItemPosition), 120, 40),
        new(nameof(TaktSourceEcLine.SourceNewMaterialCode), 160, 20),
        new(nameof(TaktSourceEcLine.SourceNewMaterialDescription), 180, 40),
        new(nameof(TaktSourceEcLine.SourceNewUsageQuantity), 220, 13),
        new(nameof(TaktSourceEcLine.SourceNewItemPosition), 233, 40),
        new(nameof(TaktSourceEcLine.SourceBomCode), 273, 4),
        new(nameof(TaktSourceEcLine.SourceCompatibility), 277, 4),
        new(nameof(TaktSourceEcLine.Source2ndVendor), 281, 4),
        new(nameof(TaktSourceEcLine.SourceInstruction), 285, 4),
        new(nameof(TaktSourceEcLine.SourceOldPartDisposition), 289, 4),
        new(nameof(TaktSourceEcLine.SourceBomValidFrom), 293, 8),
    ];
}

