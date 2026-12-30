// ========================================
// 项目名称：节拍·Takt.EcnTxt
// 命名空间：Takt.Services.Validators.Auth
// 文件名称：TaktSourceEcLineValidators.cs
// 创建时间：2026-12-23
// 创建人：Takt365(Cursor AI)
// 功能描述：TaktSourceEcLine 新增、更新、导入 FluentValidation 验证器。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using FluentValidation;
using Takt.Models.Dtos.Auth;
using Takt.Models.Security;

namespace Takt.Services.Validators.Auth;

/// <summary>
/// 新增TaktSourceEcLine验证器。
/// </summary>
public sealed class TaktSourceEcLineCreateValidator : AbstractValidator<TaktSourceEcLineCreateDto>
{
    /// <summary>
    /// 初始化新增校验规则。
    /// </summary>
    public TaktSourceEcLineCreateValidator()
    {
        RuleFor(x => x.ExtField)
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.extrafieldcontainsspecialcharacterspleas.invalid");
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("ui.text.n5002.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.remarkcontainsspecialcharacterspleaserev.invalid");
        RuleFor(x => x.SourceEcCode)
            .NotEmpty().WithMessage("ui.text.Ecnnumbercannotbeempty.required")
            .MaximumLength(6).WithMessage("ui.text.n6.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.Ecnnumbercontainsspecialcharacterspl.invalid");
        RuleFor(x => x.SourceRootMaterialCode)
            .NotEmpty().WithMessage("ui.text.finishedgoodscannotbeempty.required")
            .MaximumLength(20).WithMessage("ui.text.n208.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.finishedproductcontainsspecialcharac.invalid");
        RuleFor(x => x.SourceParentMaterialCode)
            .MaximumLength(20).WithMessage("ui.text.n205.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.uppergradeproductnumbercontainsspeci.invalid");
        RuleFor(x => x.SourceOldMaterialCode)
            .MaximumLength(20).WithMessage("ui.text.n202.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.oldproductnumbercontainsspecialchara.invalid");
        RuleFor(x => x.SourceOldMaterialDescription)
            .MaximumLength(40).WithMessage("ui.text.n4013.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.oldproductnamecontainsspecialcharact.invalid");
        RuleFor(x => x.SourceOldUsageQuantity)
            .GreaterThanOrEqualTo(0).WithMessage("ui.text.n0.message");
        RuleFor(x => x.SourceOldItemPosition)
            .MaximumLength(40).WithMessage("ui.text.n4014.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.oldlocationcontainsspecialcharacters.invalid");
        RuleFor(x => x.SourceNewMaterialCode)
            .MaximumLength(20).WithMessage("ui.text.n209.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.newproductnumbercontainsspecialchara.invalid");
        RuleFor(x => x.SourceNewMaterialDescription)
            .MaximumLength(40).WithMessage("ui.text.n4019.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.newproductnamecontainsspecialcharact.invalid");
        RuleFor(x => x.SourceNewUsageQuantity)
            .GreaterThanOrEqualTo(0).WithMessage("ui.text.n03.message");
        RuleFor(x => x.SourceNewItemPosition)
            .MaximumLength(40).WithMessage("ui.text.n4020.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.newlocationcontainsspecialcharacters.invalid");
        RuleFor(x => x.SourceBomCode)
            .MaximumLength(4).WithMessage("ui.text.bom4.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.bomnumbercontainsspecialcharacterspl.invalid");
        RuleFor(x => x.SourceCompatibility)
            .MaximumLength(4).WithMessage("ui.text.n42.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.interchangeabilitycontainsspecialcha.invalid");
        RuleFor(x => x.Source2ndVendor)
            .MaximumLength(4).WithMessage("ui.text.n44.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.distinguishcontainsspecialcharacters.invalid");
        RuleFor(x => x.SourceInstruction)
            .MaximumLength(4).WithMessage("ui.text.n4.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.arrangementinstructionscontainsspeci.invalid");
        RuleFor(x => x.SourceOldPartDisposition)
            .MaximumLength(4).WithMessage("ui.text.n43.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.disposalofoldpartscontainsspecialcha.invalid");
        RuleFor(x => x.CreatedBy)
            .MaximumLength(200).WithMessage("ui.text.n2002.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.creatorcontainsspecialcharactersplea.invalid");
        RuleFor(x => x.CreatedIpAddr)
            .MaximumLength(200).WithMessage("ui.text.ip200.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.ip.invalid");
    }
}

/// <summary>
/// 更新TaktSourceEcLine验证器。
/// </summary>
public sealed class TaktSourceEcLineUpdateValidator : AbstractValidator<TaktSourceEcLineUpdateDto>
{
    /// <summary>
    /// 初始化更新校验规则。
    /// </summary>
    public TaktSourceEcLineUpdateValidator()
    {
        RuleFor(x => x.ExtField)
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.extrafieldcontainsspecialcharacterspleas.invalid");
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("ui.text.n5002.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.remarkcontainsspecialcharacterspleaserev.invalid");
        RuleFor(x => x.SourceEcCode)
            .NotEmpty().WithMessage("ui.text.Ecnnumbercannotbeempty.required")
            .MaximumLength(6).WithMessage("ui.text.n6.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.Ecnnumbercontainsspecialcharacterspl.invalid");
        RuleFor(x => x.SourceRootMaterialCode)
            .NotEmpty().WithMessage("ui.text.finishedgoodscannotbeempty.required")
            .MaximumLength(20).WithMessage("ui.text.n208.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.finishedproductcontainsspecialcharac.invalid");
        RuleFor(x => x.SourceParentMaterialCode)
            .MaximumLength(20).WithMessage("ui.text.n205.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.uppergradeproductnumbercontainsspeci.invalid");
        RuleFor(x => x.SourceOldMaterialCode)
            .MaximumLength(20).WithMessage("ui.text.n202.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.oldproductnumbercontainsspecialchara.invalid");
        RuleFor(x => x.SourceOldMaterialDescription)
            .MaximumLength(40).WithMessage("ui.text.n4013.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.oldproductnamecontainsspecialcharact.invalid");
        RuleFor(x => x.SourceOldUsageQuantity)
            .GreaterThanOrEqualTo(0).WithMessage("ui.text.n0.message");
        RuleFor(x => x.SourceOldItemPosition)
            .MaximumLength(40).WithMessage("ui.text.n4014.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.oldlocationcontainsspecialcharacters.invalid");
        RuleFor(x => x.SourceNewMaterialCode)
            .MaximumLength(20).WithMessage("ui.text.n209.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.newproductnumbercontainsspecialchara.invalid");
        RuleFor(x => x.SourceNewMaterialDescription)
            .MaximumLength(40).WithMessage("ui.text.n4019.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.newproductnamecontainsspecialcharact.invalid");
        RuleFor(x => x.SourceNewUsageQuantity)
            .GreaterThanOrEqualTo(0).WithMessage("ui.text.n03.message");
        RuleFor(x => x.SourceNewItemPosition)
            .MaximumLength(40).WithMessage("ui.text.n4020.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.newlocationcontainsspecialcharacters.invalid");
        RuleFor(x => x.SourceBomCode)
            .MaximumLength(4).WithMessage("ui.text.bom4.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.bomnumbercontainsspecialcharacterspl.invalid");
        RuleFor(x => x.SourceCompatibility)
            .MaximumLength(4).WithMessage("ui.text.n42.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.interchangeabilitycontainsspecialcha.invalid");
        RuleFor(x => x.Source2ndVendor)
            .MaximumLength(4).WithMessage("ui.text.n44.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.distinguishcontainsspecialcharacters.invalid");
        RuleFor(x => x.SourceInstruction)
            .MaximumLength(4).WithMessage("ui.text.n4.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.arrangementinstructionscontainsspeci.invalid");
        RuleFor(x => x.SourceOldPartDisposition)
            .MaximumLength(4).WithMessage("ui.text.n43.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.disposalofoldpartscontainsspecialcha.invalid");
        RuleFor(x => x.CreatedBy)
            .MaximumLength(200).WithMessage("ui.text.n2002.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.creatorcontainsspecialcharactersplea.invalid");
        RuleFor(x => x.CreatedIpAddr)
            .MaximumLength(200).WithMessage("ui.text.ip200.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.ip.invalid");
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("ui.text.id.label");
    }
}

/// <summary>
/// 导入TaktSourceEcLine验证器。
/// </summary>
public sealed class TaktSourceEcLineImportValidator : AbstractValidator<TaktSourceEcLineImportDto>
{
    /// <summary>
    /// 初始化导入校验规则。
    /// </summary>
    public TaktSourceEcLineImportValidator()
    {
        RuleFor(x => x.ExtField)
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.extrafieldcontainsspecialcharacterspleas.invalid");
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("ui.text.n5002.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.remarkcontainsspecialcharacterspleaserev.invalid");
        RuleFor(x => x.SourceEcCode)
            .NotEmpty().WithMessage("ui.text.Ecnnumbercannotbeempty.required")
            .MaximumLength(6).WithMessage("ui.text.n6.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.Ecnnumbercontainsspecialcharacterspl.invalid");
        RuleFor(x => x.SourceRootMaterialCode)
            .NotEmpty().WithMessage("ui.text.finishedgoodscannotbeempty.required")
            .MaximumLength(20).WithMessage("ui.text.n208.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.finishedproductcontainsspecialcharac.invalid");
        RuleFor(x => x.SourceParentMaterialCode)
            .MaximumLength(20).WithMessage("ui.text.n205.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.uppergradeproductnumbercontainsspeci.invalid");
        RuleFor(x => x.SourceOldMaterialCode)
            .MaximumLength(20).WithMessage("ui.text.n202.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.oldproductnumbercontainsspecialchara.invalid");
        RuleFor(x => x.SourceOldMaterialDescription)
            .MaximumLength(40).WithMessage("ui.text.n4013.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.oldproductnamecontainsspecialcharact.invalid");
        RuleFor(x => x.SourceOldUsageQuantity)
            .GreaterThanOrEqualTo(0).WithMessage("ui.text.n0.message");
        RuleFor(x => x.SourceOldItemPosition)
            .MaximumLength(40).WithMessage("ui.text.n4014.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.oldlocationcontainsspecialcharacters.invalid");
        RuleFor(x => x.SourceNewMaterialCode)
            .MaximumLength(20).WithMessage("ui.text.n209.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.newproductnumbercontainsspecialchara.invalid");
        RuleFor(x => x.SourceNewMaterialDescription)
            .MaximumLength(40).WithMessage("ui.text.n4019.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.newproductnamecontainsspecialcharact.invalid");
        RuleFor(x => x.SourceNewUsageQuantity)
            .GreaterThanOrEqualTo(0).WithMessage("ui.text.n03.message");
        RuleFor(x => x.SourceNewItemPosition)
            .MaximumLength(40).WithMessage("ui.text.n4020.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.newlocationcontainsspecialcharacters.invalid");
        RuleFor(x => x.SourceBomCode)
            .MaximumLength(4).WithMessage("ui.text.bom4.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.bomnumbercontainsspecialcharacterspl.invalid");
        RuleFor(x => x.SourceCompatibility)
            .MaximumLength(4).WithMessage("ui.text.n42.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.interchangeabilitycontainsspecialcha.invalid");
        RuleFor(x => x.Source2ndVendor)
            .MaximumLength(4).WithMessage("ui.text.n44.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.distinguishcontainsspecialcharacters.invalid");
        RuleFor(x => x.SourceInstruction)
            .MaximumLength(4).WithMessage("ui.text.n4.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.arrangementinstructionscontainsspeci.invalid");
        RuleFor(x => x.SourceOldPartDisposition)
            .MaximumLength(4).WithMessage("ui.text.n43.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.disposalofoldpartscontainsspecialcha.invalid");
        RuleFor(x => x.CreatedBy)
            .MaximumLength(200).WithMessage("ui.text.n2002.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.creatorcontainsspecialcharactersplea.invalid");
        RuleFor(x => x.CreatedIpAddr)
            .MaximumLength(200).WithMessage("ui.text.ip200.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.ip.invalid");
    }
}
