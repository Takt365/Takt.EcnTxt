// ========================================
// 项目名称：节拍·Takt.EcnTxt
// 命名空间：Takt.Models.Dtos.Auth
// 文件名称：TaktSourceEcLineDtos.cs
// 创建时间：2026-12-23
// 创建人：Takt365(Cursor AI)
// 功能描述：设变子表 Dto / QueryDto / CreateDto / UpdateDto / ImportDto / ExportDto。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Common;

namespace Takt.Models.Dtos.Auth;

/// <summary>
/// 设变子表。
/// </summary>
/// <remarks>
/// 对应实体 TaktSourceEcLine，表 Takt_Wpf_EcnTxt_EcLine。
/// SourceEcHeaderId / LineNumber 为库表关联字段。
/// </remarks>
public sealed class TaktSourceEcLineDto
{
    /// <summary>
    /// 主键 Id。
    /// </summary>
    public long Id { get; set; } = 0;

    /// <summary>
    /// 主表主键 Id。
    /// </summary>
    public long SourceEcHeaderId { get; set; } = 0;

    /// <summary>
    /// 设变号码。
    /// </summary>
    /// <remarks>
    /// TXT：From=1，Len=6，To=6。
    /// </remarks>
    public string SourceEcCode { get; set; } = string.Empty;

    /// <summary>
    /// 行号。
    /// </summary>
    /// <remarks>
    /// 库表字段；固定步长=10。
    /// </remarks>
    public int LineNumber { get; set; } = 10;

    /// <summary>
    /// 完成品。
    /// </summary>
    /// <remarks>
    /// TXT：From=7，Len=20，To=26。
    /// </remarks>
    public string SourceRootMaterialCode { get; set; } = string.Empty;

    /// <summary>
    /// 上阶品号。
    /// </summary>
    /// <remarks>
    /// TXT：From=27，Len=20，To=46。
    /// </remarks>
    public string SourceParentMaterialCode { get; set; } = string.Empty;

    /// <summary>
    /// 旧品号。
    /// </summary>
    /// <remarks>
    /// TXT：From=47，Len=20，To=66。
    /// </remarks>
    public string? SourceOldMaterialCode { get; set; }

    /// <summary>
    /// 旧品名。
    /// </summary>
    /// <remarks>
    /// TXT：From=67，Len=40，To=106。
    /// </remarks>
    public string? SourceOldMaterialDescription { get; set; }

    /// <summary>
    /// 旧数量。
    /// </summary>
    /// <remarks>
    /// TXT：From=107，Len=13，To=119；小数点以下 2 位。
    /// </remarks>
    public decimal? SourceOldUsageQuantity { get; set; } = null;

    /// <summary>
    /// 旧位置。
    /// </summary>
    /// <remarks>
    /// TXT：From=120，Len=40，To=159。
    /// </remarks>
    public string? SourceOldItemPosition { get; set; }

    /// <summary>
    /// 新品号。
    /// </summary>
    /// <remarks>
    /// TXT：From=160，Len=20，To=179。
    /// </remarks>
    public string? SourceNewMaterialCode { get; set; }

    /// <summary>
    /// 新品名。
    /// </summary>
    /// <remarks>
    /// TXT：From=180，Len=40，To=219。
    /// </remarks>
    public string? SourceNewMaterialDescription { get; set; }

    /// <summary>
    /// 新数量。
    /// </summary>
    /// <remarks>
    /// TXT：From=220，Len=13，To=232；小数点以下 2 位。
    /// </remarks>
    public decimal? SourceNewUsageQuantity { get; set; } = null;

    /// <summary>
    /// 新位置。
    /// </summary>
    /// <remarks>
    /// TXT：From=233，Len=40，To=272。
    /// </remarks>
    public string? SourceNewItemPosition { get; set; }

    /// <summary>
    /// BOM番号。
    /// </summary>
    /// <remarks>
    /// TXT：From=273，Len=4，To=276。
    /// </remarks>
    public string? SourceBomCode { get; set; }

    /// <summary>
    /// 互换性。
    /// </summary>
    /// <remarks>
    /// TXT：From=277，Len=4，To=280。
    /// </remarks>
    public string? SourceCompatibility { get; set; }

    /// <summary>
    /// 区分。
    /// </summary>
    /// <remarks>
    /// TXT：From=281，Len=4，To=284。
    /// </remarks>
    public string? Source2ndVendor { get; set; }

    /// <summary>
    /// 安排指示。
    /// </summary>
    /// <remarks>
    /// TXT：From=285，Len=4，To=288。
    /// </remarks>
    public string? SourceInstruction { get; set; }

    /// <summary>
    /// 旧部品处理。
    /// </summary>
    /// <remarks>
    /// TXT：From=289，Len=4，To=292。
    /// </remarks>
    public string? SourceOldPartDisposition { get; set; }

    /// <summary>
    /// BOM生效日期。
    /// </summary>
    /// <remarks>
    /// TXT：From=293，Len=8，To=300；格式 yyyymmdd。
    /// </remarks>
    public DateTime? SourceBomValidFrom { get; set; }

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
/// 设变子表查询。
/// </summary>
/// <remarks>
/// 普通查询只使用 Keyword。
/// 高级查询使用除主键外的实体字段。空值表示该字段不过滤。
/// 日期条件使用 Start、End 后缀表示期间。
/// </remarks>
public sealed class TaktSourceEcLineQueryDto : TaktPagedQuery
{
    /// <summary>
    /// 主表主键 Id。
    /// </summary>
    public long? SourceEcHeaderId { get; set; }

    /// <summary>
    /// 设变号码。
    /// </summary>
    /// <remarks>
    /// TXT：From=1，Len=6，To=6。
    /// </remarks>
    public string SourceEcCode { get; set; } = string.Empty;

    /// <summary>
    /// 行号。
    /// </summary>
    /// <remarks>
    /// 库表字段；固定步长=10。
    /// </remarks>
    public int? LineNumber { get; set; }

    /// <summary>
    /// 完成品。
    /// </summary>
    /// <remarks>
    /// TXT：From=7，Len=20，To=26。
    /// </remarks>
    public string SourceRootMaterialCode { get; set; } = string.Empty;

    /// <summary>
    /// 上阶品号。
    /// </summary>
    /// <remarks>
    /// TXT：From=27，Len=20，To=46。
    /// </remarks>
    public string SourceParentMaterialCode { get; set; } = string.Empty;

    /// <summary>
    /// 旧品号。
    /// </summary>
    /// <remarks>
    /// TXT：From=47，Len=20，To=66。
    /// </remarks>
    public string? SourceOldMaterialCode { get; set; }

    /// <summary>
    /// 旧品名。
    /// </summary>
    /// <remarks>
    /// TXT：From=67，Len=40，To=106。
    /// </remarks>
    public string? SourceOldMaterialDescription { get; set; }

    /// <summary>
    /// 旧数量。
    /// </summary>
    /// <remarks>
    /// TXT：From=107，Len=13，To=119；小数点以下 2 位。
    /// </remarks>
    public decimal? SourceOldUsageQuantity { get; set; }

    /// <summary>
    /// 旧位置。
    /// </summary>
    /// <remarks>
    /// TXT：From=120，Len=40，To=159。
    /// </remarks>
    public string? SourceOldItemPosition { get; set; }

    /// <summary>
    /// 新品号。
    /// </summary>
    /// <remarks>
    /// TXT：From=160，Len=20，To=179。
    /// </remarks>
    public string? SourceNewMaterialCode { get; set; }

    /// <summary>
    /// 新品名。
    /// </summary>
    /// <remarks>
    /// TXT：From=180，Len=40，To=219。
    /// </remarks>
    public string? SourceNewMaterialDescription { get; set; }

    /// <summary>
    /// 新数量。
    /// </summary>
    /// <remarks>
    /// TXT：From=220，Len=13，To=232；小数点以下 2 位。
    /// </remarks>
    public decimal? SourceNewUsageQuantity { get; set; }

    /// <summary>
    /// 新位置。
    /// </summary>
    /// <remarks>
    /// TXT：From=233，Len=40，To=272。
    /// </remarks>
    public string? SourceNewItemPosition { get; set; }

    /// <summary>
    /// BOM番号。
    /// </summary>
    /// <remarks>
    /// TXT：From=273，Len=4，To=276。
    /// </remarks>
    public string? SourceBomCode { get; set; }

    /// <summary>
    /// 互换性。
    /// </summary>
    /// <remarks>
    /// TXT：From=277，Len=4，To=280。
    /// </remarks>
    public string? SourceCompatibility { get; set; }

    /// <summary>
    /// 区分。
    /// </summary>
    /// <remarks>
    /// TXT：From=281，Len=4，To=284。
    /// </remarks>
    public string? Source2ndVendor { get; set; }

    /// <summary>
    /// 安排指示。
    /// </summary>
    /// <remarks>
    /// TXT：From=285，Len=4，To=288。
    /// </remarks>
    public string? SourceInstruction { get; set; }

    /// <summary>
    /// 旧部品处理。
    /// </summary>
    /// <remarks>
    /// TXT：From=289，Len=4，To=292。
    /// </remarks>
    public string? SourceOldPartDisposition { get; set; }

    /// <summary>
    /// BOM生效日期期间开始。
    /// </summary>
    /// <remarks>
    /// 空值表示不限制开始时间。
    /// </remarks>
    public DateTime? SourceBomValidFromStart { get; set; }

    /// <summary>
    /// BOM生效日期期间结束。
    /// </summary>
    /// <remarks>
    /// 空值表示不限制结束时间。
    /// </remarks>
    public DateTime? SourceBomValidFromEnd { get; set; }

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
/// 设变子表新增。
/// </summary>
/// <remarks>
/// 不包含主键。
/// </remarks>
public class TaktSourceEcLineCreateDto
{
    /// <summary>
    /// 主表主键 Id。
    /// </summary>
    public long SourceEcHeaderId { get; set; } = 0;

    /// <summary>
    /// 设变号码。
    /// </summary>
    /// <remarks>
    /// TXT：From=1，Len=6，To=6。
    /// </remarks>
    public string SourceEcCode { get; set; } = string.Empty;

    /// <summary>
    /// 行号。
    /// </summary>
    /// <remarks>
    /// 库表字段；固定步长=10。
    /// </remarks>
    public int LineNumber { get; set; } = 10;

    /// <summary>
    /// 完成品。
    /// </summary>
    /// <remarks>
    /// TXT：From=7，Len=20，To=26。
    /// </remarks>
    public string SourceRootMaterialCode { get; set; } = string.Empty;

    /// <summary>
    /// 上阶品号。
    /// </summary>
    /// <remarks>
    /// TXT：From=27，Len=20，To=46。
    /// </remarks>
    public string SourceParentMaterialCode { get; set; } = string.Empty;

    /// <summary>
    /// 旧品号。
    /// </summary>
    /// <remarks>
    /// TXT：From=47，Len=20，To=66。
    /// </remarks>
    public string? SourceOldMaterialCode { get; set; }

    /// <summary>
    /// 旧品名。
    /// </summary>
    /// <remarks>
    /// TXT：From=67，Len=40，To=106。
    /// </remarks>
    public string? SourceOldMaterialDescription { get; set; }

    /// <summary>
    /// 旧数量。
    /// </summary>
    /// <remarks>
    /// TXT：From=107，Len=13，To=119；小数点以下 2 位。
    /// </remarks>
    public decimal? SourceOldUsageQuantity { get; set; } = null;

    /// <summary>
    /// 旧位置。
    /// </summary>
    /// <remarks>
    /// TXT：From=120，Len=40，To=159。
    /// </remarks>
    public string? SourceOldItemPosition { get; set; }

    /// <summary>
    /// 新品号。
    /// </summary>
    /// <remarks>
    /// TXT：From=160，Len=20，To=179。
    /// </remarks>
    public string? SourceNewMaterialCode { get; set; }

    /// <summary>
    /// 新品名。
    /// </summary>
    /// <remarks>
    /// TXT：From=180，Len=40，To=219。
    /// </remarks>
    public string? SourceNewMaterialDescription { get; set; }

    /// <summary>
    /// 新数量。
    /// </summary>
    /// <remarks>
    /// TXT：From=220，Len=13，To=232；小数点以下 2 位。
    /// </remarks>
    public decimal? SourceNewUsageQuantity { get; set; } = null;

    /// <summary>
    /// 新位置。
    /// </summary>
    /// <remarks>
    /// TXT：From=233，Len=40，To=272。
    /// </remarks>
    public string? SourceNewItemPosition { get; set; }

    /// <summary>
    /// BOM番号。
    /// </summary>
    /// <remarks>
    /// TXT：From=273，Len=4，To=276。
    /// </remarks>
    public string? SourceBomCode { get; set; }

    /// <summary>
    /// 互换性。
    /// </summary>
    /// <remarks>
    /// TXT：From=277，Len=4，To=280。
    /// </remarks>
    public string? SourceCompatibility { get; set; }

    /// <summary>
    /// 区分。
    /// </summary>
    /// <remarks>
    /// TXT：From=281，Len=4，To=284。
    /// </remarks>
    public string? Source2ndVendor { get; set; }

    /// <summary>
    /// 安排指示。
    /// </summary>
    /// <remarks>
    /// TXT：From=285，Len=4，To=288。
    /// </remarks>
    public string? SourceInstruction { get; set; }

    /// <summary>
    /// 旧部品处理。
    /// </summary>
    /// <remarks>
    /// TXT：From=289，Len=4，To=292。
    /// </remarks>
    public string? SourceOldPartDisposition { get; set; }

    /// <summary>
    /// BOM生效日期。
    /// </summary>
    /// <remarks>
    /// TXT：From=293，Len=8，To=300；格式 yyyymmdd。
    /// </remarks>
    public DateTime? SourceBomValidFrom { get; set; }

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
/// 设变子表更新。
/// </summary>
/// <remarks>
/// 继承新增字段，并按 Id 更新。
/// </remarks>
public sealed class TaktSourceEcLineUpdateDto : TaktSourceEcLineCreateDto
{
    /// <summary>
    /// 主键 Id。
    /// </summary>
    public long Id { get; set; } = 0;
}

/// <summary>
/// 设变子表导入。
/// </summary>
/// <remarks>
/// 导入字段与新增字段一致，不包含主键。
/// </remarks>
public sealed class TaktSourceEcLineImportDto
{
    /// <summary>
    /// 主表主键 Id。
    /// </summary>
    public long SourceEcHeaderId { get; set; } = 0;

    /// <summary>
    /// 设变号码。
    /// </summary>
    /// <remarks>
    /// TXT：From=1，Len=6，To=6。
    /// </remarks>
    public string SourceEcCode { get; set; } = string.Empty;

    /// <summary>
    /// 行号。
    /// </summary>
    /// <remarks>
    /// 库表字段；固定步长=10。
    /// </remarks>
    public int LineNumber { get; set; } = 10;

    /// <summary>
    /// 完成品。
    /// </summary>
    /// <remarks>
    /// TXT：From=7，Len=20，To=26。
    /// </remarks>
    public string SourceRootMaterialCode { get; set; } = string.Empty;

    /// <summary>
    /// 上阶品号。
    /// </summary>
    /// <remarks>
    /// TXT：From=27，Len=20，To=46。
    /// </remarks>
    public string SourceParentMaterialCode { get; set; } = string.Empty;

    /// <summary>
    /// 旧品号。
    /// </summary>
    /// <remarks>
    /// TXT：From=47，Len=20，To=66。
    /// </remarks>
    public string? SourceOldMaterialCode { get; set; }

    /// <summary>
    /// 旧品名。
    /// </summary>
    /// <remarks>
    /// TXT：From=67，Len=40，To=106。
    /// </remarks>
    public string? SourceOldMaterialDescription { get; set; }

    /// <summary>
    /// 旧数量。
    /// </summary>
    /// <remarks>
    /// TXT：From=107，Len=13，To=119；小数点以下 2 位。
    /// </remarks>
    public decimal? SourceOldUsageQuantity { get; set; } = null;

    /// <summary>
    /// 旧位置。
    /// </summary>
    /// <remarks>
    /// TXT：From=120，Len=40，To=159。
    /// </remarks>
    public string? SourceOldItemPosition { get; set; }

    /// <summary>
    /// 新品号。
    /// </summary>
    /// <remarks>
    /// TXT：From=160，Len=20，To=179。
    /// </remarks>
    public string? SourceNewMaterialCode { get; set; }

    /// <summary>
    /// 新品名。
    /// </summary>
    /// <remarks>
    /// TXT：From=180，Len=40，To=219。
    /// </remarks>
    public string? SourceNewMaterialDescription { get; set; }

    /// <summary>
    /// 新数量。
    /// </summary>
    /// <remarks>
    /// TXT：From=220，Len=13，To=232；小数点以下 2 位。
    /// </remarks>
    public decimal? SourceNewUsageQuantity { get; set; } = null;

    /// <summary>
    /// 新位置。
    /// </summary>
    /// <remarks>
    /// TXT：From=233，Len=40，To=272。
    /// </remarks>
    public string? SourceNewItemPosition { get; set; }

    /// <summary>
    /// BOM番号。
    /// </summary>
    /// <remarks>
    /// TXT：From=273，Len=4，To=276。
    /// </remarks>
    public string? SourceBomCode { get; set; }

    /// <summary>
    /// 互换性。
    /// </summary>
    /// <remarks>
    /// TXT：From=277，Len=4，To=280。
    /// </remarks>
    public string? SourceCompatibility { get; set; }

    /// <summary>
    /// 区分。
    /// </summary>
    /// <remarks>
    /// TXT：From=281，Len=4，To=284。
    /// </remarks>
    public string? Source2ndVendor { get; set; }

    /// <summary>
    /// 安排指示。
    /// </summary>
    /// <remarks>
    /// TXT：From=285，Len=4，To=288。
    /// </remarks>
    public string? SourceInstruction { get; set; }

    /// <summary>
    /// 旧部品处理。
    /// </summary>
    /// <remarks>
    /// TXT：From=289，Len=4，To=292。
    /// </remarks>
    public string? SourceOldPartDisposition { get; set; }

    /// <summary>
    /// BOM生效日期。
    /// </summary>
    /// <remarks>
    /// TXT：From=293，Len=8，To=300；格式 yyyymmdd。
    /// </remarks>
    public DateTime? SourceBomValidFrom { get; set; }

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
/// 设变子表导出。
/// </summary>
/// <remarks>
/// 导出列表字段。
/// </remarks>
public sealed class TaktSourceEcLineExportDto
{
    /// <summary>
    /// 主键 Id。
    /// </summary>
    public long Id { get; set; } = 0;

    /// <summary>
    /// 主表主键 Id。
    /// </summary>
    public long SourceEcHeaderId { get; set; } = 0;

    /// <summary>
    /// 设变号码。
    /// </summary>
    /// <remarks>
    /// TXT：From=1，Len=6，To=6。
    /// </remarks>
    public string SourceEcCode { get; set; } = string.Empty;

    /// <summary>
    /// 行号。
    /// </summary>
    /// <remarks>
    /// 库表字段；固定步长=10。
    /// </remarks>
    public int LineNumber { get; set; } = 10;

    /// <summary>
    /// 完成品。
    /// </summary>
    /// <remarks>
    /// TXT：From=7，Len=20，To=26。
    /// </remarks>
    public string SourceRootMaterialCode { get; set; } = string.Empty;

    /// <summary>
    /// 上阶品号。
    /// </summary>
    /// <remarks>
    /// TXT：From=27，Len=20，To=46。
    /// </remarks>
    public string SourceParentMaterialCode { get; set; } = string.Empty;

    /// <summary>
    /// 旧品号。
    /// </summary>
    /// <remarks>
    /// TXT：From=47，Len=20，To=66。
    /// </remarks>
    public string? SourceOldMaterialCode { get; set; }

    /// <summary>
    /// 旧品名。
    /// </summary>
    /// <remarks>
    /// TXT：From=67，Len=40，To=106。
    /// </remarks>
    public string? SourceOldMaterialDescription { get; set; }

    /// <summary>
    /// 旧数量。
    /// </summary>
    /// <remarks>
    /// TXT：From=107，Len=13，To=119；小数点以下 2 位。
    /// </remarks>
    public decimal? SourceOldUsageQuantity { get; set; } = null;

    /// <summary>
    /// 旧位置。
    /// </summary>
    /// <remarks>
    /// TXT：From=120，Len=40，To=159。
    /// </remarks>
    public string? SourceOldItemPosition { get; set; }

    /// <summary>
    /// 新品号。
    /// </summary>
    /// <remarks>
    /// TXT：From=160，Len=20，To=179。
    /// </remarks>
    public string? SourceNewMaterialCode { get; set; }

    /// <summary>
    /// 新品名。
    /// </summary>
    /// <remarks>
    /// TXT：From=180，Len=40，To=219。
    /// </remarks>
    public string? SourceNewMaterialDescription { get; set; }

    /// <summary>
    /// 新数量。
    /// </summary>
    /// <remarks>
    /// TXT：From=220，Len=13，To=232；小数点以下 2 位。
    /// </remarks>
    public decimal? SourceNewUsageQuantity { get; set; } = null;

    /// <summary>
    /// 新位置。
    /// </summary>
    /// <remarks>
    /// TXT：From=233，Len=40，To=272。
    /// </remarks>
    public string? SourceNewItemPosition { get; set; }

    /// <summary>
    /// BOM番号。
    /// </summary>
    /// <remarks>
    /// TXT：From=273，Len=4，To=276。
    /// </remarks>
    public string? SourceBomCode { get; set; }

    /// <summary>
    /// 互换性。
    /// </summary>
    /// <remarks>
    /// TXT：From=277，Len=4，To=280。
    /// </remarks>
    public string? SourceCompatibility { get; set; }

    /// <summary>
    /// 区分。
    /// </summary>
    /// <remarks>
    /// TXT：From=281，Len=4，To=284。
    /// </remarks>
    public string? Source2ndVendor { get; set; }

    /// <summary>
    /// 安排指示。
    /// </summary>
    /// <remarks>
    /// TXT：From=285，Len=4，To=288。
    /// </remarks>
    public string? SourceInstruction { get; set; }

    /// <summary>
    /// 旧部品处理。
    /// </summary>
    /// <remarks>
    /// TXT：From=289，Len=4，To=292。
    /// </remarks>
    public string? SourceOldPartDisposition { get; set; }

    /// <summary>
    /// BOM生效日期。
    /// </summary>
    /// <remarks>
    /// TXT：From=293，Len=8，To=300；格式 yyyymmdd。
    /// </remarks>
    public DateTime? SourceBomValidFrom { get; set; }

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
