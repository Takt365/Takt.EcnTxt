// ========================================
// 项目名称：节拍·Takt.EcnTxt
// 命名空间：Takt.Models.Common
// 文件名称：TaktEcnChangeLog.cs
// 创建时间：2026-12-15
// 创建人：Takt365(Cursor AI)
// 功能描述：主表/子表业务列快照与旧新对照（仅 FieldMap，排除孤儿列）。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Globalization;
using Takt.Models.Entities;
using Takt.Models.Entities.Auth;
using Takt.Models.Entities.Biz;
using Takt.Models.Constants;

using Takt.Models.Dtos.Auth;
using Takt.Models.Dtos.Biz;
using Takt.Models.Helpers;

namespace Takt.Models.Common;

/// <summary>
/// 导入 / 同步审计：仅 <see cref="TaktEcFieldMap"/> 业务列的 Old / New。
/// </summary>
/// <remarks>
/// 排除 Guid / Remark / Id / SourceEcHeaderId / LineNumber / IsDelete / 审计列等孤儿列。
/// </remarks>
public static class TaktEcnChangeLog
{
    /// <summary>
    /// 由成对旧/新列值生成对照列表（每列都有值；Changed 标明是否变化）。
    /// </summary>
    /// <param name="pairs">
    /// 列名与旧/新字符串。
    /// </param>
    /// <returns>
    /// 字段对照列表。
    /// </returns>
    public static List<TaktEcnFieldChangeDto> Diff(
        IReadOnlyList<(string Field, string? Old, string? New)> pairs)
    {
        var list = new List<TaktEcnFieldChangeDto>(pairs.Count);
        foreach (var (field, oldRaw, newRaw) in pairs)
        {
            var oldVal = Normalize(oldRaw);
            var newVal = Normalize(newRaw);
            list.Add(new TaktEcnFieldChangeDto
            {
                Field = field,
                Old = oldVal,
                New = newVal,
                Changed = !string.Equals(oldVal, newVal, StringComparison.Ordinal)
            });
        }

        return list;
    }

    /// <summary>
    /// 新增：旧值空，新值取自预览主表业务列。
    /// </summary>
    /// <param name="row">
    /// 预览主表行。
    /// </param>
    /// <returns>
    /// 字段对照。
    /// </returns>
    public static List<TaktEcnFieldChangeDto> HeaderInsert(TaktEcnHeaderPreviewDto row)
        => Diff(HeaderPairs(old: null, row));

    /// <summary>
    /// 更新：旧值取库中实体，新值取预览行（业务列）。
    /// </summary>
    /// <param name="oldEntity">
    /// 更新前实体快照。
    /// </param>
    /// <param name="row">
    /// 预览主表行。
    /// </param>
    /// <returns>
    /// 字段对照。
    /// </returns>
    public static List<TaktEcnFieldChangeDto> HeaderUpdate(TaktSourceEcHeader oldEntity, TaktEcnHeaderPreviewDto row)
        => Diff(HeaderPairs(oldEntity, row));

    /// <summary>
    /// 同步新增：旧空，新值仅 Sap 业务列。
    /// </summary>
    /// <param name="newEntity">
    /// 即将写入的实体。
    /// </param>
    /// <returns>
    /// 字段对照。
    /// </returns>
    public static List<TaktEcnFieldChangeDto> SapHeaderInsert(TaktPpSapEcn newEntity)
        => Diff(SapHeaderPairs(old: null, newEntity));

    /// <summary>
    /// 同步更新：旧快照 vs 写入后实体（仅 Sap 业务列）。
    /// </summary>
    /// <param name="oldSnapshot">
    /// Apply 前的列快照。
    /// </param>
    /// <param name="newEntity">
    /// Apply 后的实体。
    /// </param>
    /// <returns>
    /// 字段对照。
    /// </returns>
    public static List<TaktEcnFieldChangeDto> SapHeaderUpdate(
        IReadOnlyDictionary<string, string> oldSnapshot,
        TaktPpSapEcn newEntity)
    {
        var neu = SapHeaderMap(newEntity);
        var pairs = new List<(string, string?, string?)>(neu.Count);
        foreach (var (field, newVal) in neu)
        {
            oldSnapshot.TryGetValue(field, out var oldVal);
            pairs.Add((field, oldVal, newVal));
        }

        return Diff(pairs);
    }

    /// <summary>
    /// 导出 PP_SapEcn 业务列快照（Z001–Z027；排除 Guid/Remark/审计/删除标记）。
    /// </summary>
    /// <param name="entity">
    /// 库中实体。
    /// </param>
    /// <returns>
    /// 列名→值。
    /// </returns>
    public static Dictionary<string, string> SapHeaderMap(TaktPpSapEcn entity)
        => new(StringComparer.Ordinal)
        {
            ["D_SAP_ZPABD_Z001"] = Normalize(entity.D_SAP_ZPABD_Z001),
            ["D_SAP_ZPABD_Z002"] = Normalize(entity.D_SAP_ZPABD_Z002),
            ["D_SAP_ZPABD_Z003"] = Normalize(entity.D_SAP_ZPABD_Z003),
            ["D_SAP_ZPABD_Z004"] = Normalize(entity.D_SAP_ZPABD_Z004),
            ["D_SAP_ZPABD_Z005"] = Normalize(entity.D_SAP_ZPABD_Z005),
            ["D_SAP_ZPABD_Z006"] = Normalize(entity.D_SAP_ZPABD_Z006),
            ["D_SAP_ZPABD_Z007"] = Normalize(entity.D_SAP_ZPABD_Z007),
            ["D_SAP_ZPABD_Z008"] = Normalize(entity.D_SAP_ZPABD_Z008),
            ["D_SAP_ZPABD_Z009"] = Normalize(entity.D_SAP_ZPABD_Z009),
            ["D_SAP_ZPABD_Z010"] = Normalize(entity.D_SAP_ZPABD_Z010),
            ["D_SAP_ZPABD_Z011"] = Normalize(entity.D_SAP_ZPABD_Z011),
            ["D_SAP_ZPABD_Z012"] = Normalize(entity.D_SAP_ZPABD_Z012),
            ["D_SAP_ZPABD_Z013"] = Normalize(entity.D_SAP_ZPABD_Z013),
            ["D_SAP_ZPABD_Z014"] = Normalize(entity.D_SAP_ZPABD_Z014),
            ["D_SAP_ZPABD_Z015"] = Normalize(entity.D_SAP_ZPABD_Z015),
            ["D_SAP_ZPABD_Z016"] = Normalize(entity.D_SAP_ZPABD_Z016),
            ["D_SAP_ZPABD_Z017"] = Normalize(entity.D_SAP_ZPABD_Z017),
            ["D_SAP_ZPABD_Z018"] = Normalize(entity.D_SAP_ZPABD_Z018),
            ["D_SAP_ZPABD_Z019"] = Normalize(entity.D_SAP_ZPABD_Z019),
            ["D_SAP_ZPABD_Z020"] = Normalize(entity.D_SAP_ZPABD_Z020),
            ["D_SAP_ZPABD_Z021"] = Normalize(entity.D_SAP_ZPABD_Z021),
            ["D_SAP_ZPABD_Z022"] = Normalize(entity.D_SAP_ZPABD_Z022),
            ["D_SAP_ZPABD_Z023"] = Normalize(entity.D_SAP_ZPABD_Z023),
            ["D_SAP_ZPABD_Z024"] = Normalize(entity.D_SAP_ZPABD_Z024),
            ["D_SAP_ZPABD_Z025"] = Normalize(entity.D_SAP_ZPABD_Z025),
            ["D_SAP_ZPABD_Z026"] = Normalize(entity.D_SAP_ZPABD_Z026),
            ["D_SAP_ZPABD_Z027"] = Normalize(entity.D_SAP_ZPABD_Z027)
        };

    /// <summary>
    /// 子表实体 → 业务列字典（排除 Id / SourceEcHeaderId / LineNumber / 审计）。
    /// </summary>
    /// <param name="line">
    /// 子表实体。
    /// </param>
    /// <returns>
    /// 列名→值。
    /// </returns>
    public static Dictionary<string, string> LineMap(TaktSourceEcLine line)
        => new(StringComparer.Ordinal)
        {
            ["SourceEcCode"] = Normalize(line.SourceEcCode),
            ["SourceRootMaterialCode"] = Normalize(line.SourceRootMaterialCode),
            ["SourceParentMaterialCode"] = Normalize(line.SourceParentMaterialCode),
            ["SourceOldMaterialCode"] = Normalize(line.SourceOldMaterialCode),
            ["SourceOldMaterialDescription"] = Normalize(line.SourceOldMaterialDescription),
            ["SourceOldUsageQuantity"] = FormatDecimal(line.SourceOldUsageQuantity),
            ["SourceOldItemPosition"] = Normalize(line.SourceOldItemPosition),
            ["SourceNewMaterialCode"] = Normalize(line.SourceNewMaterialCode),
            ["SourceNewMaterialDescription"] = Normalize(line.SourceNewMaterialDescription),
            ["SourceNewUsageQuantity"] = FormatDecimal(line.SourceNewUsageQuantity),
            ["SourceNewItemPosition"] = Normalize(line.SourceNewItemPosition),
            ["SourceBomCode"] = Normalize(line.SourceBomCode),
            ["SourceCompatibility"] = Normalize(line.SourceCompatibility),
            ["Source2ndVendor"] = Normalize(line.Source2ndVendor),
            ["SourceInstruction"] = Normalize(line.SourceInstruction),
            ["SourceOldPartDisposition"] = Normalize(line.SourceOldPartDisposition),
            ["SourceBomValidFrom"] = FormatDate(line.SourceBomValidFrom)
        };

    /// <summary>
    /// 预览子表行 → 业务列字典（排除 SourceLineNo / ParseMessage / LineNumber）。
    /// </summary>
    /// <param name="row">
    /// 预览子表行。
    /// </param>
    /// <returns>
    /// 列名→值。
    /// </returns>
    public static Dictionary<string, string> LineMap(TaktEcnLinePreviewDto row)
        => new(StringComparer.Ordinal)
        {
            ["SourceEcCode"] = Normalize(row.SourceEcCode),
            ["SourceRootMaterialCode"] = Normalize(row.SourceRootMaterialCode),
            ["SourceParentMaterialCode"] = Normalize(row.SourceParentMaterialCode),
            ["SourceOldMaterialCode"] = Normalize(row.SourceOldMaterialCode),
            ["SourceOldMaterialDescription"] = Normalize(row.SourceOldMaterialDescription),
            ["SourceOldUsageQuantity"] = FormatDecimal(row.SourceOldUsageQuantity),
            ["SourceOldItemPosition"] = Normalize(row.SourceOldItemPosition),
            ["SourceNewMaterialCode"] = Normalize(row.SourceNewMaterialCode),
            ["SourceNewMaterialDescription"] = Normalize(row.SourceNewMaterialDescription),
            ["SourceNewUsageQuantity"] = FormatDecimal(row.SourceNewUsageQuantity),
            ["SourceNewItemPosition"] = Normalize(row.SourceNewItemPosition),
            ["SourceBomCode"] = Normalize(row.SourceBomCode),
            ["SourceCompatibility"] = Normalize(row.SourceCompatibility),
            ["Source2ndVendor"] = Normalize(row.Source2ndVendor),
            ["SourceInstruction"] = Normalize(row.SourceInstruction),
            ["SourceOldPartDisposition"] = Normalize(row.SourceOldPartDisposition),
            ["SourceBomValidFrom"] = FormatDate(row.SourceBomValidFrom)
        };

    /// <summary>
    /// 预览主表行 → 业务列字典（排除 SourceLineNo / ParseMessage）。
    /// </summary>
    /// <param name="row">
    /// 预览主表行。
    /// </param>
    /// <returns>
    /// 列名→值。
    /// </returns>
    public static Dictionary<string, string> HeaderMap(TaktEcnHeaderPreviewDto row)
        => new(StringComparer.Ordinal)
        {
            ["SourceEcCode"] = Normalize(row.SourceEcCode),
            ["SourceModel"] = Normalize(row.SourceModel),
            ["SourceTitle"] = Normalize(row.SourceTitle),
            ["SourceStatus"] = Normalize(row.SourceStatus),
            ["SourceIssueDate"] = FormatDate(row.SourceIssueDate),
            ["SourceTcjOwner"] = Normalize(row.SourceTcjOwner),
            ["SourceTcjDependency"] = Normalize(row.SourceTcjDependency),
            ["SourceEcMeeting"] = Normalize(row.SourceEcMeeting),
            ["SourcePpCode"] = Normalize(row.SourcePpCode),
            ["SourceTechnicalNoticeCode"] = Normalize(row.SourceTechnicalNoticeCode),
            ["SourceImplementation"] = Normalize(row.SourceImplementation),
            ["SourceMainChangeReason"] = Normalize(row.SourceMainChangeReason),
            ["SourceSecondaryChangeReason"] = Normalize(row.SourceSecondaryChangeReason),
            ["SourceSafetyRegulation"] = Normalize(row.SourceSafetyRegulation),
            ["SourceProgressStatus"] = Normalize(row.SourceProgressStatus),
            ["SourceSerialNumberControl"] = Normalize(row.SourceSerialNumberControl),
            ["SourceCustomerApproval"] = Normalize(row.SourceCustomerApproval),
            ["SourceServiceManualRevision"] = Normalize(row.SourceServiceManualRevision),
            ["SourceUserManualRevision"] = Normalize(row.SourceUserManualRevision),
            ["SourcePromotionManualRevision"] = Normalize(row.SourcePromotionManualRevision),
            ["SourceStandardDocumentRevision"] = Normalize(row.SourceStandardDocumentRevision),
            ["SourceInformationRelease"] = Normalize(row.SourceInformationRelease),
            ["SourceCostChange"] = Normalize(row.SourceCostChange),
            ["SourceUnitCost"] = FormatDecimal(row.SourceUnitCost),
            ["SourceToolingModificationCost"] = FormatDecimal(row.SourceToolingModificationCost),
            ["SourceRelatedDrawing"] = Normalize(row.SourceRelatedDrawing),
            ["SourceEcContent"] = Normalize(row.SourceEcContent)
        };

    /// <summary>
    /// PP_SapEcnSub → 业务列字典（排除 Guid / Remark / IsDelete / 审计）。
    /// </summary>
    /// <param name="line">
    /// 同步子表实体。
    /// </param>
    /// <returns>
    /// 列名→值。
    /// </returns>
    public static Dictionary<string, string> SapLineMap(TaktPpSapEcnSub line)
        => new(StringComparer.Ordinal)
        {
            ["D_SAP_ZPABD_S001"] = Normalize(line.D_SAP_ZPABD_S001),
            ["D_SAP_ZPABD_S002"] = Normalize(line.D_SAP_ZPABD_S002),
            ["D_SAP_ZPABD_S003"] = Normalize(line.D_SAP_ZPABD_S003),
            ["D_SAP_ZPABD_S004"] = Normalize(line.D_SAP_ZPABD_S004),
            ["D_SAP_ZPABD_S005"] = Normalize(line.D_SAP_ZPABD_S005),
            ["D_SAP_ZPABD_S006"] = FormatDecimal(line.D_SAP_ZPABD_S006),
            ["D_SAP_ZPABD_S007"] = Normalize(line.D_SAP_ZPABD_S007),
            ["D_SAP_ZPABD_S008"] = Normalize(line.D_SAP_ZPABD_S008),
            ["D_SAP_ZPABD_S009"] = Normalize(line.D_SAP_ZPABD_S009),
            ["D_SAP_ZPABD_S010"] = FormatDecimal(line.D_SAP_ZPABD_S010),
            ["D_SAP_ZPABD_S011"] = Normalize(line.D_SAP_ZPABD_S011),
            ["D_SAP_ZPABD_S012"] = Normalize(line.D_SAP_ZPABD_S012),
            ["D_SAP_ZPABD_S013"] = Normalize(line.D_SAP_ZPABD_S013),
            ["D_SAP_ZPABD_S014"] = Normalize(line.D_SAP_ZPABD_S014),
            ["D_SAP_ZPABD_S015"] = Normalize(line.D_SAP_ZPABD_S015),
            ["D_SAP_ZPABD_S016"] = Normalize(line.D_SAP_ZPABD_S016),
            ["D_SAP_ZPABD_S017"] = Normalize(line.D_SAP_ZPABD_S017)
        };

    private static List<(string Field, string? Old, string? New)> HeaderPairs(
        TaktSourceEcHeader? old,
        TaktEcnHeaderPreviewDto row)
        =>
        [
            ("SourceEcCode", old?.SourceEcCode, row.SourceEcCode),
            ("SourceModel", old?.SourceModel, row.SourceModel),
            ("SourceTitle", old?.SourceTitle, row.SourceTitle),
            ("SourceStatus", old?.SourceStatus, row.SourceStatus),
            ("SourceIssueDate", FormatDate(old?.SourceIssueDate), FormatDate(row.SourceIssueDate)),
            ("SourceTcjOwner", old?.SourceTcjOwner, row.SourceTcjOwner),
            ("SourceTcjDependency", old?.SourceTcjDependency, row.SourceTcjDependency),
            ("SourceEcMeeting", old?.SourceEcMeeting, row.SourceEcMeeting),
            ("SourcePpCode", old?.SourcePpCode, row.SourcePpCode),
            ("SourceTechnicalNoticeCode", old?.SourceTechnicalNoticeCode, row.SourceTechnicalNoticeCode),
            ("SourceImplementation", old?.SourceImplementation, row.SourceImplementation),
            ("SourceMainChangeReason", old?.SourceMainChangeReason, row.SourceMainChangeReason),
            ("SourceSecondaryChangeReason", old?.SourceSecondaryChangeReason, row.SourceSecondaryChangeReason),
            ("SourceSafetyRegulation", old?.SourceSafetyRegulation, row.SourceSafetyRegulation),
            ("SourceProgressStatus", old?.SourceProgressStatus, row.SourceProgressStatus),
            ("SourceSerialNumberControl", old?.SourceSerialNumberControl, row.SourceSerialNumberControl),
            ("SourceCustomerApproval", old?.SourceCustomerApproval, row.SourceCustomerApproval),
            ("SourceServiceManualRevision", old?.SourceServiceManualRevision, row.SourceServiceManualRevision),
            ("SourceUserManualRevision", old?.SourceUserManualRevision, row.SourceUserManualRevision),
            ("SourcePromotionManualRevision", old?.SourcePromotionManualRevision, row.SourcePromotionManualRevision),
            ("SourceStandardDocumentRevision", old?.SourceStandardDocumentRevision, row.SourceStandardDocumentRevision),
            ("SourceInformationRelease", old?.SourceInformationRelease, row.SourceInformationRelease),
            ("SourceCostChange", old?.SourceCostChange, row.SourceCostChange),
            ("SourceUnitCost", FormatDecimal(old?.SourceUnitCost), FormatDecimal(row.SourceUnitCost)),
            ("SourceToolingModificationCost", FormatDecimal(old?.SourceToolingModificationCost), FormatDecimal(row.SourceToolingModificationCost)),
            ("SourceRelatedDrawing", old?.SourceRelatedDrawing, row.SourceRelatedDrawing),
            ("SourceEcContent", old?.SourceEcContent, row.SourceEcContent)
        ];

    private static List<(string Field, string? Old, string? New)> SapHeaderPairs(
        TaktPpSapEcn? old,
        TaktPpSapEcn neu)
    {
        var o = old is null ? null : SapHeaderMap(old);
        var n = SapHeaderMap(neu);
        var pairs = new List<(string, string?, string?)>(n.Count);
        foreach (var (field, newVal) in n)
        {
            string? oldVal = null;
            o?.TryGetValue(field, out oldVal);
            pairs.Add((field, oldVal, newVal));
        }

        return pairs;
    }

    private static string Normalize(string? value)
        => value?.Trim() ?? string.Empty;

    private static string FormatDate(DateTime? value)
        => value is null || value.Value.Year <= 1900
            ? string.Empty
            : TaktDateHelper.FormatDate(value.Value, CultureInfo.InvariantCulture);

    private static string FormatDecimal(decimal? value)
        => value is null
            ? string.Empty
            : value.Value.ToString("0.##", CultureInfo.InvariantCulture);
}
