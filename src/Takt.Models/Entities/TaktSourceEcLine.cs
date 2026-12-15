// ========================================
// 项目名称：节拍·Takt.EcnTxt
// 命名空间：Takt.Models
// 文件名称：TaktSourceEcLine.cs
// 创建时间：2026-12-14
// 创建人：Takt365(Cursor AI)
// 功能描述：设变子表实体，字段与 ec-sub.txt layout 一一对应。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using SqlSugar;

namespace Takt.Models.Entities;

/// <summary>
/// 设变子表。
/// </summary>
/// <remarks>
/// 表名：Takt_EcnTxt_EcLine。对应文件：ec-sub.txt。
/// SourceEcHeaderId / LineNumber 为库表关联字段。
/// </remarks>
[SugarTable("Takt_EcnTxt_EcLine", "设变子表")]
[SugarIndex("ix_Takt_EcnTxt_EcLine_HeaderId", nameof(SourceEcHeaderId), OrderByType.Asc, false)]
public class TaktSourceEcLine
{
    /// <summary>
    /// 主键 Id。
    /// </summary>
    [SugarColumn(ColumnName = "Id", IsPrimaryKey = true, ColumnDataType = "bigint", IsNullable = false)]
    public long Id { get; set; }

    /// <summary>
    /// 主表主键 Id。
    /// </summary>
    [SugarColumn(ColumnName = "SourceEcHeaderId", ColumnDescription = "主表Id", ColumnDataType = "bigint", IsNullable = false)]
    public long SourceEcHeaderId { get; set; }

    /// <summary>
    /// 设变号码。
    /// </summary>
    /// <remarks>
    /// TXT：From=1，Len=6，To=6。
    /// </remarks>
    [SugarColumn(ColumnName = "SourceEcCode", ColumnDescription = "设变号码", Length = 6, ColumnDataType = "nvarchar", IsNullable = false)]
    public string SourceEcCode { get; set; } = string.Empty;

    /// <summary>
    /// 行号。
    /// </summary>
    /// <remarks>
    /// 库表字段；固定步长=10。
    /// </remarks>
    [SugarColumn(ColumnName = "LineNumber", ColumnDescription = "行号", ColumnDataType = "int", IsNullable = false)]
    public int LineNumber { get; set; } = 10;

    /// <summary>
    /// 完成品。
    /// </summary>
    /// <remarks>
    /// TXT：From=7，Len=20，To=26。
    /// </remarks>
    [SugarColumn(ColumnName = "SourceRootMaterialCode", ColumnDescription = "完成品", Length = 20, ColumnDataType = "nvarchar", IsNullable = false)]
    public string SourceRootMaterialCode { get; set; } = string.Empty;

    /// <summary>
    /// 上阶品号。
    /// </summary>
    /// <remarks>
    /// TXT：From=27，Len=20，To=46。
    /// </remarks>
    [SugarColumn(ColumnName = "SourceParentMaterialCode", ColumnDescription = "上阶品号", Length = 20, ColumnDataType = "nvarchar", IsNullable = false)]
    public string SourceParentMaterialCode { get; set; } = string.Empty;

    /// <summary>
    /// 旧品号。
    /// </summary>
    /// <remarks>
    /// TXT：From=47，Len=20，To=66。
    /// </remarks>
    [SugarColumn(ColumnName = "SourceOldMaterialCode", ColumnDescription = "旧品号", Length = 20, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? SourceOldMaterialCode { get; set; }

    /// <summary>
    /// 旧品名。
    /// </summary>
    /// <remarks>
    /// TXT：From=67，Len=40，To=106。
    /// </remarks>
    [SugarColumn(ColumnName = "SourceOldMaterialDescription", ColumnDescription = "旧品名", Length = 40, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? SourceOldMaterialDescription { get; set; }

    /// <summary>
    /// 旧数量。
    /// </summary>
    /// <remarks>
    /// TXT：From=107，Len=13，To=119；小数点以下 2 位。
    /// </remarks>
    [SugarColumn(ColumnName = "SourceOldUsageQuantity", ColumnDescription = "旧数量", ColumnDataType = "decimal", Length = 13, DecimalDigits = 2, IsNullable = true)]
    public decimal? SourceOldUsageQuantity { get; set; }

    /// <summary>
    /// 旧位置。
    /// </summary>
    /// <remarks>
    /// TXT：From=120，Len=40，To=159。
    /// </remarks>
    [SugarColumn(ColumnName = "SourceOldItemPosition", ColumnDescription = "旧位置", Length = 40, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? SourceOldItemPosition { get; set; }

    /// <summary>
    /// 新品号。
    /// </summary>
    /// <remarks>
    /// TXT：From=160，Len=20，To=179。
    /// </remarks>
    [SugarColumn(ColumnName = "SourceNewMaterialCode", ColumnDescription = "新品号", Length = 20, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? SourceNewMaterialCode { get; set; }

    /// <summary>
    /// 新品名。
    /// </summary>
    /// <remarks>
    /// TXT：From=180，Len=40，To=219。
    /// </remarks>
    [SugarColumn(ColumnName = "SourceNewMaterialDescription", ColumnDescription = "新品名", Length = 40, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? SourceNewMaterialDescription { get; set; }

    /// <summary>
    /// 新数量。
    /// </summary>
    /// <remarks>
    /// TXT：From=220，Len=13，To=232；小数点以下 2 位。
    /// </remarks>
    [SugarColumn(ColumnName = "SourceNewUsageQuantity", ColumnDescription = "新数量", ColumnDataType = "decimal", Length = 13, DecimalDigits = 2, IsNullable = true)]
    public decimal? SourceNewUsageQuantity { get; set; }

    /// <summary>
    /// 新位置。
    /// </summary>
    /// <remarks>
    /// TXT：From=233，Len=40，To=272。
    /// </remarks>
    [SugarColumn(ColumnName = "SourceNewItemPosition", ColumnDescription = "新位置", Length = 40, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? SourceNewItemPosition { get; set; }

    /// <summary>
    /// BOM番号。
    /// </summary>
    /// <remarks>
    /// TXT：From=273，Len=4，To=276。
    /// </remarks>
    [SugarColumn(ColumnName = "SourceBomCode", ColumnDescription = "BOM番号", Length = 4, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? SourceBomCode { get; set; }

    /// <summary>
    /// 互换性。
    /// </summary>
    /// <remarks>
    /// TXT：From=277，Len=4，To=280。
    /// </remarks>
    [SugarColumn(ColumnName = "SourceCompatibility", ColumnDescription = "互换性", Length = 4, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? SourceCompatibility { get; set; }

    /// <summary>
    /// 区分。
    /// </summary>
    /// <remarks>
    /// TXT：From=281，Len=4，To=284。
    /// </remarks>
    [SugarColumn(ColumnName = "Source2ndVendor", ColumnDescription = "区分", Length = 4, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? Source2ndVendor { get; set; }

    /// <summary>
    /// 安排指示。
    /// </summary>
    /// <remarks>
    /// TXT：From=285，Len=4，To=288。
    /// </remarks>
    [SugarColumn(ColumnName = "SourceInstruction", ColumnDescription = "安排指示", Length = 4, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? SourceInstruction { get; set; }

    /// <summary>
    /// 旧部品处理。
    /// </summary>
    /// <remarks>
    /// TXT：From=289，Len=4，To=292。
    /// </remarks>
    [SugarColumn(ColumnName = "SourceOldPartDisposition", ColumnDescription = "旧部品处理", Length = 4, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? SourceOldPartDisposition { get; set; }

    /// <summary>
    /// BOM生效日期。
    /// </summary>
    /// <remarks>
    /// TXT：From=293，Len=8，To=300；格式 yyyymmdd。
    /// </remarks>
    [SugarColumn(ColumnName = "SourceBomValidFrom", ColumnDescription = "BOM生效日期", ColumnDataType = "date", IsNullable = true)]
    public DateTime? SourceBomValidFrom { get; set; }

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

