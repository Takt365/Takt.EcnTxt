// ========================================
// 项目名称：节拍·Takt.EcnTxt
// 命名空间：Takt.Services.Validators.Auth
// 文件名称：TaktSourceEcHeaderValidators.cs
// 创建时间：2026-12-23
// 创建人：Takt365(Cursor AI)
// 功能描述：TaktSourceEcHeader 新增、更新、导入 FluentValidation 验证器。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using FluentValidation;
using Takt.Models.Dtos.Auth;
using Takt.Models.Security;

namespace Takt.Services.Validators.Auth;

/// <summary>
/// 新增TaktSourceEcHeader验证器。
/// </summary>
public sealed class TaktSourceEcHeaderCreateValidator : AbstractValidator<TaktSourceEcHeaderCreateDto>
{
    /// <summary>
    /// 初始化新增校验规则。
    /// </summary>
    public TaktSourceEcHeaderCreateValidator()
    {
        RuleFor(x => x.ExtField)
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.extrafieldcontainsspecialcharacterspleas.invalid");
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("ui.text.n5002.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.remarkcontainsspecialcharacterspleaserev.invalid");
        RuleFor(x => x.SourceEcCode)
            .NotEmpty().WithMessage("ui.text.ecnnumbercannotbeempty.required")
            .MaximumLength(6).WithMessage("ui.text.n6.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.ecnnumbercontainsspecialcharacterspl.invalid");
        RuleFor(x => x.SourceModel)
            .MaximumLength(10).WithMessage("ui.text.n10.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.modelcontainsspecialcharactersplease.invalid");
        RuleFor(x => x.SourceTitle)
            .MaximumLength(40).WithMessage("ui.text.n402.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.titlecontainsspecialcharactersplease.invalid");
        RuleFor(x => x.SourceStatus)
            .MaximumLength(40).WithMessage("ui.text.n4024.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.statuscontainsspecialcharacterspleas.invalid");
        RuleFor(x => x.SourceTcjOwner)
            .MaximumLength(20).WithMessage("ui.text.tcj20.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.tcjresponsiblecontainsspecialcharact.invalid");
        RuleFor(x => x.SourceTcjDependency)
            .MaximumLength(20).WithMessage("ui.text.tcj202.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.tcjdependencycontainsspecialcharacte.invalid");
        RuleFor(x => x.SourceEcMeeting)
            .MaximumLength(20).WithMessage("ui.text.n207.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.ecnmeetingcontainsspecialcharactersp.invalid");
        RuleFor(x => x.SourcePpCode)
            .MaximumLength(10).WithMessage("ui.text.pp10.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.ppnumbercontainsspecialcharactersple.invalid");
        RuleFor(x => x.SourceTechnicalNoticeCode)
            .MaximumLength(10).WithMessage("ui.text.n102.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.techlinkbookcontainsspecialcharacter.invalid");
        RuleFor(x => x.SourceImplementation)
            .MaximumLength(40).WithMessage("ui.text.n4017.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.implementcontainsspecialcharacterspl.invalid");
        RuleFor(x => x.SourceMainChangeReason)
            .MaximumLength(40).WithMessage("ui.text.n4023.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.mainreasonforchangecontainsspecialch.invalid");
        RuleFor(x => x.SourceSecondaryChangeReason)
            .MaximumLength(40).WithMessage("ui.text.n407.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.reasonforchangecontainsspecialcharac.invalid");
        RuleFor(x => x.SourceSafetyRegulation)
            .MaximumLength(40).WithMessage("ui.text.n40.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.safetyregulationscontainsspecialchar.invalid");
        RuleFor(x => x.SourceProgressStatus)
            .MaximumLength(40).WithMessage("ui.text.n4011.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.progressstatuscontainsspecialcharact.invalid");
        RuleFor(x => x.SourceSerialNumberControl)
            .MaximumLength(40).WithMessage("ui.text.n409.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.flightmanagementcontainsspecialchara.invalid");
        RuleFor(x => x.SourceCustomerApproval)
            .MaximumLength(40).WithMessage("ui.text.n4015.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.customeracknowledgescontainsspecialc.invalid");
        RuleFor(x => x.SourceServiceManualRevision)
            .MaximumLength(40).WithMessage("ui.text.n408.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.servicemanualrevisioncontainsspecial.invalid");
        RuleFor(x => x.SourceUserManualRevision)
            .MaximumLength(40).WithMessage("ui.text.n4022.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.usermanualrevisioncontainsspecialcha.invalid");
        RuleFor(x => x.SourcePromotionManualRevision)
            .MaximumLength(40).WithMessage("ui.text.n4021.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.revisionofbrochurecontainsspecialcha.invalid");
        RuleFor(x => x.SourceStandardDocumentRevision)
            .MaximumLength(40).WithMessage("ui.text.n403.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.standardbookrevisioncontainsspecialc.invalid");
        RuleFor(x => x.SourceInformationRelease)
            .MaximumLength(40).WithMessage("ui.text.n4016.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.informationreleasecontainsspecialcha.invalid");
        RuleFor(x => x.SourceCostChange)
            .MaximumLength(40).WithMessage("ui.text.n405.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.costchangescontainsspecialcharacters.invalid");
        RuleFor(x => x.SourceRelatedDrawing)
            .MaximumLength(210).WithMessage("ui.text.n210.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.relateddrawingscontainsspecialcharac.invalid");
        RuleFor(x => x.SourceEcContent)
            .MaximumLength(4000).WithMessage("ui.text.n40002.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.changecontentcontainsspecialcharacte.invalid");
        RuleFor(x => x.CreatedBy)
            .MaximumLength(200).WithMessage("ui.text.n2002.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.creatorcontainsspecialcharactersplea.invalid");
        RuleFor(x => x.CreatedIpAddr)
            .MaximumLength(200).WithMessage("ui.text.ip200.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.ip.invalid");
    }
}

/// <summary>
/// 更新TaktSourceEcHeader验证器。
/// </summary>
public sealed class TaktSourceEcHeaderUpdateValidator : AbstractValidator<TaktSourceEcHeaderUpdateDto>
{
    /// <summary>
    /// 初始化更新校验规则。
    /// </summary>
    public TaktSourceEcHeaderUpdateValidator()
    {
        RuleFor(x => x.ExtField)
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.extrafieldcontainsspecialcharacterspleas.invalid");
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("ui.text.n5002.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.remarkcontainsspecialcharacterspleaserev.invalid");
        RuleFor(x => x.SourceEcCode)
            .NotEmpty().WithMessage("ui.text.ecnnumbercannotbeempty.required")
            .MaximumLength(6).WithMessage("ui.text.n6.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.ecnnumbercontainsspecialcharacterspl.invalid");
        RuleFor(x => x.SourceModel)
            .MaximumLength(10).WithMessage("ui.text.n10.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.modelcontainsspecialcharactersplease.invalid");
        RuleFor(x => x.SourceTitle)
            .MaximumLength(40).WithMessage("ui.text.n402.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.titlecontainsspecialcharactersplease.invalid");
        RuleFor(x => x.SourceStatus)
            .MaximumLength(40).WithMessage("ui.text.n4024.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.statuscontainsspecialcharacterspleas.invalid");
        RuleFor(x => x.SourceTcjOwner)
            .MaximumLength(20).WithMessage("ui.text.tcj20.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.tcjresponsiblecontainsspecialcharact.invalid");
        RuleFor(x => x.SourceTcjDependency)
            .MaximumLength(20).WithMessage("ui.text.tcj202.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.tcjdependencycontainsspecialcharacte.invalid");
        RuleFor(x => x.SourceEcMeeting)
            .MaximumLength(20).WithMessage("ui.text.n207.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.ecnmeetingcontainsspecialcharactersp.invalid");
        RuleFor(x => x.SourcePpCode)
            .MaximumLength(10).WithMessage("ui.text.pp10.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.ppnumbercontainsspecialcharactersple.invalid");
        RuleFor(x => x.SourceTechnicalNoticeCode)
            .MaximumLength(10).WithMessage("ui.text.n102.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.techlinkbookcontainsspecialcharacter.invalid");
        RuleFor(x => x.SourceImplementation)
            .MaximumLength(40).WithMessage("ui.text.n4017.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.implementcontainsspecialcharacterspl.invalid");
        RuleFor(x => x.SourceMainChangeReason)
            .MaximumLength(40).WithMessage("ui.text.n4023.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.mainreasonforchangecontainsspecialch.invalid");
        RuleFor(x => x.SourceSecondaryChangeReason)
            .MaximumLength(40).WithMessage("ui.text.n407.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.reasonforchangecontainsspecialcharac.invalid");
        RuleFor(x => x.SourceSafetyRegulation)
            .MaximumLength(40).WithMessage("ui.text.n40.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.safetyregulationscontainsspecialchar.invalid");
        RuleFor(x => x.SourceProgressStatus)
            .MaximumLength(40).WithMessage("ui.text.n4011.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.progressstatuscontainsspecialcharact.invalid");
        RuleFor(x => x.SourceSerialNumberControl)
            .MaximumLength(40).WithMessage("ui.text.n409.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.flightmanagementcontainsspecialchara.invalid");
        RuleFor(x => x.SourceCustomerApproval)
            .MaximumLength(40).WithMessage("ui.text.n4015.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.customeracknowledgescontainsspecialc.invalid");
        RuleFor(x => x.SourceServiceManualRevision)
            .MaximumLength(40).WithMessage("ui.text.n408.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.servicemanualrevisioncontainsspecial.invalid");
        RuleFor(x => x.SourceUserManualRevision)
            .MaximumLength(40).WithMessage("ui.text.n4022.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.usermanualrevisioncontainsspecialcha.invalid");
        RuleFor(x => x.SourcePromotionManualRevision)
            .MaximumLength(40).WithMessage("ui.text.n4021.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.revisionofbrochurecontainsspecialcha.invalid");
        RuleFor(x => x.SourceStandardDocumentRevision)
            .MaximumLength(40).WithMessage("ui.text.n403.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.standardbookrevisioncontainsspecialc.invalid");
        RuleFor(x => x.SourceInformationRelease)
            .MaximumLength(40).WithMessage("ui.text.n4016.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.informationreleasecontainsspecialcha.invalid");
        RuleFor(x => x.SourceCostChange)
            .MaximumLength(40).WithMessage("ui.text.n405.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.costchangescontainsspecialcharacters.invalid");
        RuleFor(x => x.SourceRelatedDrawing)
            .MaximumLength(210).WithMessage("ui.text.n210.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.relateddrawingscontainsspecialcharac.invalid");
        RuleFor(x => x.SourceEcContent)
            .MaximumLength(4000).WithMessage("ui.text.n40002.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.changecontentcontainsspecialcharacte.invalid");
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
/// 导入TaktSourceEcHeader验证器。
/// </summary>
public sealed class TaktSourceEcHeaderImportValidator : AbstractValidator<TaktSourceEcHeaderImportDto>
{
    /// <summary>
    /// 初始化导入校验规则。
    /// </summary>
    public TaktSourceEcHeaderImportValidator()
    {
        RuleFor(x => x.ExtField)
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.extrafieldcontainsspecialcharacterspleas.invalid");
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("ui.text.n5002.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.remarkcontainsspecialcharacterspleaserev.invalid");
        RuleFor(x => x.SourceEcCode)
            .NotEmpty().WithMessage("ui.text.ecnnumbercannotbeempty.required")
            .MaximumLength(6).WithMessage("ui.text.n6.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.ecnnumbercontainsspecialcharacterspl.invalid");
        RuleFor(x => x.SourceModel)
            .MaximumLength(10).WithMessage("ui.text.n10.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.modelcontainsspecialcharactersplease.invalid");
        RuleFor(x => x.SourceTitle)
            .MaximumLength(40).WithMessage("ui.text.n402.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.titlecontainsspecialcharactersplease.invalid");
        RuleFor(x => x.SourceStatus)
            .MaximumLength(40).WithMessage("ui.text.n4024.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.statuscontainsspecialcharacterspleas.invalid");
        RuleFor(x => x.SourceTcjOwner)
            .MaximumLength(20).WithMessage("ui.text.tcj20.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.tcjresponsiblecontainsspecialcharact.invalid");
        RuleFor(x => x.SourceTcjDependency)
            .MaximumLength(20).WithMessage("ui.text.tcj202.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.tcjdependencycontainsspecialcharacte.invalid");
        RuleFor(x => x.SourceEcMeeting)
            .MaximumLength(20).WithMessage("ui.text.n207.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.ecnmeetingcontainsspecialcharactersp.invalid");
        RuleFor(x => x.SourcePpCode)
            .MaximumLength(10).WithMessage("ui.text.pp10.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.ppnumbercontainsspecialcharactersple.invalid");
        RuleFor(x => x.SourceTechnicalNoticeCode)
            .MaximumLength(10).WithMessage("ui.text.n102.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.techlinkbookcontainsspecialcharacter.invalid");
        RuleFor(x => x.SourceImplementation)
            .MaximumLength(40).WithMessage("ui.text.n4017.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.implementcontainsspecialcharacterspl.invalid");
        RuleFor(x => x.SourceMainChangeReason)
            .MaximumLength(40).WithMessage("ui.text.n4023.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.mainreasonforchangecontainsspecialch.invalid");
        RuleFor(x => x.SourceSecondaryChangeReason)
            .MaximumLength(40).WithMessage("ui.text.n407.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.reasonforchangecontainsspecialcharac.invalid");
        RuleFor(x => x.SourceSafetyRegulation)
            .MaximumLength(40).WithMessage("ui.text.n40.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.safetyregulationscontainsspecialchar.invalid");
        RuleFor(x => x.SourceProgressStatus)
            .MaximumLength(40).WithMessage("ui.text.n4011.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.progressstatuscontainsspecialcharact.invalid");
        RuleFor(x => x.SourceSerialNumberControl)
            .MaximumLength(40).WithMessage("ui.text.n409.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.flightmanagementcontainsspecialchara.invalid");
        RuleFor(x => x.SourceCustomerApproval)
            .MaximumLength(40).WithMessage("ui.text.n4015.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.customeracknowledgescontainsspecialc.invalid");
        RuleFor(x => x.SourceServiceManualRevision)
            .MaximumLength(40).WithMessage("ui.text.n408.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.servicemanualrevisioncontainsspecial.invalid");
        RuleFor(x => x.SourceUserManualRevision)
            .MaximumLength(40).WithMessage("ui.text.n4022.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.usermanualrevisioncontainsspecialcha.invalid");
        RuleFor(x => x.SourcePromotionManualRevision)
            .MaximumLength(40).WithMessage("ui.text.n4021.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.revisionofbrochurecontainsspecialcha.invalid");
        RuleFor(x => x.SourceStandardDocumentRevision)
            .MaximumLength(40).WithMessage("ui.text.n403.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.standardbookrevisioncontainsspecialc.invalid");
        RuleFor(x => x.SourceInformationRelease)
            .MaximumLength(40).WithMessage("ui.text.n4016.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.informationreleasecontainsspecialcha.invalid");
        RuleFor(x => x.SourceCostChange)
            .MaximumLength(40).WithMessage("ui.text.n405.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.costchangescontainsspecialcharacters.invalid");
        RuleFor(x => x.SourceRelatedDrawing)
            .MaximumLength(210).WithMessage("ui.text.n210.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.relateddrawingscontainsspecialcharac.invalid");
        RuleFor(x => x.SourceEcContent)
            .MaximumLength(4000).WithMessage("ui.text.n40002.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.changecontentcontainsspecialcharacte.invalid");
        RuleFor(x => x.CreatedBy)
            .MaximumLength(200).WithMessage("ui.text.n2002.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.creatorcontainsspecialcharactersplea.invalid");
        RuleFor(x => x.CreatedIpAddr)
            .MaximumLength(200).WithMessage("ui.text.ip200.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.ip.invalid");
    }
}
