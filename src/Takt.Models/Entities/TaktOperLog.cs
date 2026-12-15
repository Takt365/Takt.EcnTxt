// ========================================
// 项目名称：节拍·Takt.EcnTxt
// 命名空间：Takt.Models
// 文件名称：TaktOperLog.cs
// 创建时间：2026-12-14
// 创建人：Takt365(Cursor AI)
// 功能描述：操作日志实体，对应数据表 Takt_EcnTxt_OperLog。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using SqlSugar;

namespace Takt.Models.Entities;

/// <summary>
/// 操作日志。
/// </summary>
/// <remarks>
/// 表名：Takt_EcnTxt_OperLog。
/// </remarks>
[SugarTable("Takt_EcnTxt_OperLog", "操作日志")]
public class TaktOperLog
{
    /// <summary>
    /// 主键 Id。
    /// </summary>
    [SugarColumn(ColumnName = "Id", IsPrimaryKey = true, IsIdentity = true, ColumnDataType = "bigint")]
    public long Id { get; set; }

    /// <summary>
    /// 操作类型。
    /// </summary>
    /// <remarks>
    /// 如 preview、import、connect。
    /// </remarks>
    [SugarColumn(ColumnName = "OperType", ColumnDescription = "操作类型", Length = 40, ColumnDataType = "varchar", IsNullable = false)]
    public string OperType { get; set; } = string.Empty;

    /// <summary>
    /// 操作方法。
    /// </summary>
    [SugarColumn(ColumnName = "OperMethod", ColumnDescription = "操作方法", Length = 200, ColumnDataType = "nvarchar", IsNullable = false)]
    public string OperMethod { get; set; } = string.Empty;

    /// <summary>
    /// 入参摘要。
    /// </summary>
    [SugarColumn(ColumnName = "RequestParam", ColumnDescription = "请求参数", ColumnDataType = "nvarchar", Length = -1, IsNullable = false)]
    public string RequestParam { get; set; } = string.Empty;

    /// <summary>
    /// 结果摘要。
    /// </summary>
    [SugarColumn(ColumnName = "JsonResult", ColumnDescription = "返回结果", ColumnDataType = "nvarchar", Length = -1, IsNullable = false)]
    public string JsonResult { get; set; } = string.Empty;

    /// <summary>
    /// 错误消息。
    /// </summary>
    [SugarColumn(ColumnName = "ErrorMsg", ColumnDescription = "错误消息", ColumnDataType = "nvarchar", Length = -1, IsNullable = false)]
    public string ErrorMsg { get; set; } = string.Empty;

    /// <summary>
    /// 操作状态。
    /// </summary>
    /// <remarks>
    /// 0=失败，1=成功。
    /// </remarks>
    [SugarColumn(ColumnName = "OperStatus", ColumnDescription = "操作状态", ColumnDataType = "int", IsNullable = false)]
    public int OperStatus { get; set; }

    /// <summary>
    /// 耗时毫秒。
    /// </summary>
    [SugarColumn(ColumnName = "ElapsedMs", ColumnDescription = "耗时毫秒", ColumnDataType = "int", IsNullable = false)]
    public int ElapsedMs { get; set; }

    /// <summary>
    /// 机器名。
    /// </summary>
    [SugarColumn(ColumnName = "MachineName", ColumnDescription = "机器名", Length = 100, ColumnDataType = "nvarchar", IsNullable = false)]
    public string MachineName { get; set; } = string.Empty;

    /// <summary>
    /// 系统信息（产品名 + 显示版本）。
    /// </summary>
    [SugarColumn(ColumnName = "SystemInfo", ColumnDescription = "系统", Length = 200, ColumnDataType = "nvarchar", IsNullable = false)]
    public string SystemInfo { get; set; } = string.Empty;

    /// <summary>
    /// 系统 UI 语言（如 zh-CN）。
    /// </summary>
    [SugarColumn(ColumnName = "OsUiLanguage", ColumnDescription = "语言", Length = 20, ColumnDataType = "nvarchar", IsNullable = false)]
    public string OsUiLanguage { get; set; } = string.Empty;

    /// <summary>
    /// CPU ID（WMI ProcessorId）。
    /// </summary>
    [SugarColumn(ColumnName = "CpuId", ColumnDescription = "CPUID", Length = 200, ColumnDataType = "nvarchar", IsNullable = false)]
    public string CpuId { get; set; } = string.Empty;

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

