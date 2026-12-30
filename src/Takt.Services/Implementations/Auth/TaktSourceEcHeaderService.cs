// ========================================
// 项目名称：节拍·Takt.EcnTxt
// 命名空间：Takt.Services.Implementations.Auth
// 文件名称：TaktSourceEcHeaderService.cs
// 创建时间：2026-12-23
// 创建人：Takt365(Cursor AI)
// 功能描述：设变主表 服务实现。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Mapster;
using Takt.Services.Validators;
using SqlSugar;
using System.Linq.Expressions;
using Takt.Models.Dtos.Auth;
using Takt.Models.Dtos.Biz;
using Takt.Models.Entities;
using Takt.Models.Entities.Auth;
using Takt.Models.Entities.Biz;
using Takt.Models.Common;
using Takt.Models.Options;
using Takt.Models.Repositories;
using Takt.Models;
using Takt.Services.Interfaces.Auth;
using Takt.Services.Interfaces.Biz;
using Takt.Models.Helpers;

namespace Takt.Services.Implementations.Auth;

/// <summary>
/// 设变主表 服务实现。
/// </summary>
/// <remarks>
/// 对应 TaktSourceEcHeaderDtos。
/// </remarks>
public sealed class TaktSourceEcHeaderService : ITaktSourceEcHeaderService
{
    private readonly ITaktRepository<TaktSourceEcHeader> _sourceEcHeaderRepository;

    /// <summary>
    /// 构造设变主表 服务。
    /// </summary>
    /// <param name="repository">
    /// 通用实体仓储。
    /// </param>
    /// <param name="dbOptions">
    /// 数据库配置。
    /// </param>
    public TaktSourceEcHeaderService(ITaktRepository<TaktSourceEcHeader> repository, TaktDbOptions dbOptions)
    {
        var options = dbOptions ?? throw new ArgumentNullException(nameof(dbOptions));
        _sourceEcHeaderRepository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    /// <summary>
    /// 分页查询设变主表。
    /// </summary>
    /// <param name="query">
    /// 查询条件。日期条件使用 Start、End 后缀。
    /// </param>
    /// <returns>
    /// 分页结果。
    /// </returns>
    public async Task<TaktPagedResult<TaktSourceEcHeaderDto>> GetSourceEcHeaderListAsync(TaktSourceEcHeaderQueryDto? query)
    {
        query ??= new TaktSourceEcHeaderQueryDto();
        var predicate = QueryExpression(query);
        var (data, total) = await _sourceEcHeaderRepository.GetPagedAsync(query.PageIndex, query.PageSize, predicate).ConfigureAwait(false);
        var pageIndex = query.PageIndex < 1 ? 1 : query.PageIndex;
        var pageSize = query.PageSize;
        return new TaktPagedResult<TaktSourceEcHeaderDto>
        {
            Items = data.Adapt<List<TaktSourceEcHeaderDto>>(),
            PageIndex = pageSize <= 0 ? 1 : pageIndex,
            PageSize = pageSize <= 0 ? data.Count : pageSize,
            TotalCount = total
        };
    }

    /// <summary>
    /// 读取一条设变主表。
    /// </summary>
    /// <param name="id">
    /// 主键 Id。
    /// </param>
    /// <returns>
    /// 找到的行；没有时为 null。
    /// </returns>
    public async Task<TaktSourceEcHeaderDto?> GetSourceEcHeaderByIdAsync(long id)
    {
        var entity = await _sourceEcHeaderRepository.GetByIdAsync(id).ConfigureAwait(false);
        return entity?.Adapt<TaktSourceEcHeaderDto>();
    }

    /// <summary>
    /// 新增设变主表。
    /// </summary>
    /// <param name="dto">
    /// 新增传输对象。
    /// </param>
    /// <returns>
    /// 新增后的行。
    /// </returns>
    public async Task<TaktSourceEcHeaderDto> CreateSourceEcHeaderAsync(TaktSourceEcHeaderCreateDto dto)
    {
        TaktDtoValidator.EnsureValid(dto);
        var entity = dto.Adapt<TaktSourceEcHeader>();
        entity = await _sourceEcHeaderRepository.CreateAsync(entity).ConfigureAwait(false);
        return entity.Adapt<TaktSourceEcHeaderDto>();
    }

    /// <summary>
    /// 更新设变主表。
    /// </summary>
    /// <param name="dto">
    /// 更新传输对象。
    /// </param>
    /// <returns>
    /// 更新后的行。
    /// </returns>
    public async Task<TaktSourceEcHeaderDto> UpdateSourceEcHeaderAsync(TaktSourceEcHeaderUpdateDto dto)
    {
        TaktDtoValidator.EnsureValid(dto);
        var entity = await _sourceEcHeaderRepository.GetByIdAsync(dto.Id).ConfigureAwait(false)
            ?? throw new InvalidOperationException("ui.text.recorddoesnotexist.message");
        var keptExtField = entity.ExtField;
        var keptRemark = entity.Remark;
        dto.Adapt(entity);
        entity.ExtField ??= keptExtField;
        entity.Remark ??= keptRemark;
        await _sourceEcHeaderRepository.UpdateAsync(entity).ConfigureAwait(false);
        return entity.Adapt<TaktSourceEcHeaderDto>();
    }

    /// <summary>
    /// 删除设变主表。
    /// </summary>
    /// <param name="id">
    /// 主键 Id。
    /// </param>
    public async Task DeleteSourceEcHeaderAsync(long id)
    {
        await _sourceEcHeaderRepository.DeleteAsync(id).ConfigureAwait(false);
    }

    /// <summary>
    /// 下载导入模板。
    /// </summary>
    /// <param name="sheetName">
    /// 工作表名。为空时使用默认名称。
    /// </param>
    /// <param name="fileName">
    /// 文件名。为空时使用默认名称。
    /// </param>
    /// <returns>
    /// 文件名与文件内容。
    /// </returns>
    public Task<(string fileName, byte[] content)> GetSourceEcHeaderTemplateAsync(string? sheetName = null, string? fileName = null)
        => Task.Run(() => TaktExcelHelper.BuildTemplate(typeof(TaktSourceEcHeaderImportDto), sheetName, fileName));

    /// <summary>
    /// 从 Excel 导入。
    /// </summary>
    /// <param name="fileStream">
    /// Excel 文件流。
    /// </param>
    /// <param name="sheetName">
    /// 工作表名。为空时读取第一张工作表。
    /// </param>
    /// <returns>
    /// 成功数、失败数与错误说明。
    /// </returns>
    public Task<(int success, int fail, List<string> errors)> ImportSourceEcHeaderAsync(Stream fileStream, string? sheetName = null)
        => Task.Run(() => TaktExcelHelper.ImportFile<TaktSourceEcHeaderImportDto>(fileStream, sheetName, TaktDtoValidator.EnsureValid, row => _sourceEcHeaderRepository.CreateAsync(row.Adapt<TaktSourceEcHeader>()).GetAwaiter().GetResult()));

    /// <summary>
    /// 导出 Excel。
    /// </summary>
    /// <param name="query">
    /// 查询条件。
    /// </param>
    /// <param name="sheetName">
    /// 工作表名。为空时使用默认名称。
    /// </param>
    /// <param name="fileName">
    /// 文件名。为空时使用默认名称。
    /// </param>
    /// <returns>
    /// 文件名与文件内容。
    /// </returns>
    public async Task<(string fileName, byte[] fileContent)> ExportSourceEcHeaderAsync(TaktSourceEcHeaderQueryDto? query = null, string? sheetName = null, string? fileName = null)
    {
        var predicate = QueryExpression(query);
        var list = await _sourceEcHeaderRepository.GetListForExportAsync(predicate).ConfigureAwait(false);
        return TaktExcelHelper.BuildExport(list.Adapt<List<TaktSourceEcHeaderExportDto>>(), sheetName, fileName);
    }

    /// <summary>
    /// 组装查询表达式。
    /// </summary>
    /// <param name="queryDto">
    /// 查询条件。空值不过滤。
    /// </param>
    /// <returns>
    /// 实体查询表达式。
    /// </returns>
    /// <remarks>
    /// Keyword 匹配字符串字段。日期条件使用 Start、End 后缀。未指定删除标记时排除已删除行。
    /// </remarks>
    private static Expression<Func<TaktSourceEcHeader, bool>> QueryExpression(TaktSourceEcHeaderQueryDto? queryDto)
    {
        queryDto ??= new TaktSourceEcHeaderQueryDto();
        var exp = Expressionable.Create<TaktSourceEcHeader>();

        var keyword = TaktKeyword.Normalize(queryDto.Keyword);
        if (keyword.Length > 0)
        {
            exp = exp.And(x =>
                (x.SourceEcCode != null && x.SourceEcCode.Contains(keyword)) ||
                (x.SourceModel != null && x.SourceModel.Contains(keyword)) ||
                (x.SourceTitle != null && x.SourceTitle.Contains(keyword)) ||
                (x.SourceStatus != null && x.SourceStatus.Contains(keyword)) ||
                (x.SourceTcjOwner != null && x.SourceTcjOwner.Contains(keyword)) ||
                (x.SourceTcjDependency != null && x.SourceTcjDependency.Contains(keyword)) ||
                (x.SourceEcMeeting != null && x.SourceEcMeeting.Contains(keyword)) ||
                (x.SourcePpCode != null && x.SourcePpCode.Contains(keyword)) ||
                (x.SourceTechnicalNoticeCode != null && x.SourceTechnicalNoticeCode.Contains(keyword)) ||
                (x.SourceImplementation != null && x.SourceImplementation.Contains(keyword)) ||
                (x.SourceMainChangeReason != null && x.SourceMainChangeReason.Contains(keyword)) ||
                (x.SourceSecondaryChangeReason != null && x.SourceSecondaryChangeReason.Contains(keyword)) ||
                (x.SourceSafetyRegulation != null && x.SourceSafetyRegulation.Contains(keyword)) ||
                (x.SourceProgressStatus != null && x.SourceProgressStatus.Contains(keyword)) ||
                (x.SourceSerialNumberControl != null && x.SourceSerialNumberControl.Contains(keyword)) ||
                (x.SourceCustomerApproval != null && x.SourceCustomerApproval.Contains(keyword)) ||
                (x.SourceServiceManualRevision != null && x.SourceServiceManualRevision.Contains(keyword)) ||
                (x.SourceUserManualRevision != null && x.SourceUserManualRevision.Contains(keyword)) ||
                (x.SourcePromotionManualRevision != null && x.SourcePromotionManualRevision.Contains(keyword)) ||
                (x.SourceStandardDocumentRevision != null && x.SourceStandardDocumentRevision.Contains(keyword)) ||
                (x.SourceInformationRelease != null && x.SourceInformationRelease.Contains(keyword)) ||
                (x.SourceCostChange != null && x.SourceCostChange.Contains(keyword)) ||
                (x.SourceRelatedDrawing != null && x.SourceRelatedDrawing.Contains(keyword)) ||
                (x.SourceEcContent != null && x.SourceEcContent.Contains(keyword)) ||
                (x.CreatedBy != null && x.CreatedBy.Contains(keyword)) ||
                (x.CreatedIpAddr != null && x.CreatedIpAddr.Contains(keyword)) ||
                (x.UpdatedBy != null && x.UpdatedBy.Contains(keyword)) ||
                (x.UpdatedIpAddr != null && x.UpdatedIpAddr.Contains(keyword)) ||
                (x.DeletedBy != null && x.DeletedBy.Contains(keyword)) ||
                (x.DeletedIpAddr != null && x.DeletedIpAddr.Contains(keyword)));
        }

        if (!string.IsNullOrWhiteSpace(queryDto.SourceEcCode))
        {
            var sourceEcCode = TaktKeyword.Fold(queryDto.SourceEcCode);
            exp = exp.And(x => x.SourceEcCode != null && x.SourceEcCode.ToUpper().Contains(sourceEcCode));
        }

        if (!string.IsNullOrWhiteSpace(queryDto.SourceModel))
            exp = exp.And(x => x.SourceModel != null && x.SourceModel.Contains(queryDto.SourceModel.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.SourceTitle))
            exp = exp.And(x => x.SourceTitle != null && x.SourceTitle.Contains(queryDto.SourceTitle.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.SourceStatus))
            exp = exp.And(x => x.SourceStatus != null && x.SourceStatus.Contains(queryDto.SourceStatus.Trim()));

        if (queryDto.SourceIssueDateStart is not null)
            exp = exp.And(x => x.SourceIssueDate >= queryDto.SourceIssueDateStart.Value);

        if (queryDto.SourceIssueDateEnd is not null)
        {
            var sourceIssueDateEnd = queryDto.SourceIssueDateEnd.Value;
            if (sourceIssueDateEnd.TimeOfDay == TimeSpan.Zero)
            {
                var sourceIssueDateNext = sourceIssueDateEnd.Date.AddDays(1);
                exp = exp.And(x => x.SourceIssueDate < sourceIssueDateNext);
            }
            else
            {
                exp = exp.And(x => x.SourceIssueDate <= sourceIssueDateEnd);
            }
        }

        if (!string.IsNullOrWhiteSpace(queryDto.SourceTcjOwner))
            exp = exp.And(x => x.SourceTcjOwner != null && x.SourceTcjOwner.Contains(queryDto.SourceTcjOwner.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.SourceTcjDependency))
            exp = exp.And(x => x.SourceTcjDependency != null && x.SourceTcjDependency.Contains(queryDto.SourceTcjDependency.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.SourceEcMeeting))
            exp = exp.And(x => x.SourceEcMeeting != null && x.SourceEcMeeting.Contains(queryDto.SourceEcMeeting.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.SourcePpCode))
            exp = exp.And(x => x.SourcePpCode != null && x.SourcePpCode.Contains(queryDto.SourcePpCode.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.SourceTechnicalNoticeCode))
            exp = exp.And(x => x.SourceTechnicalNoticeCode != null && x.SourceTechnicalNoticeCode.Contains(queryDto.SourceTechnicalNoticeCode.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.SourceImplementation))
            exp = exp.And(x => x.SourceImplementation != null && x.SourceImplementation.Contains(queryDto.SourceImplementation.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.SourceMainChangeReason))
            exp = exp.And(x => x.SourceMainChangeReason != null && x.SourceMainChangeReason.Contains(queryDto.SourceMainChangeReason.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.SourceSecondaryChangeReason))
            exp = exp.And(x => x.SourceSecondaryChangeReason != null && x.SourceSecondaryChangeReason.Contains(queryDto.SourceSecondaryChangeReason.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.SourceSafetyRegulation))
            exp = exp.And(x => x.SourceSafetyRegulation != null && x.SourceSafetyRegulation.Contains(queryDto.SourceSafetyRegulation.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.SourceProgressStatus))
            exp = exp.And(x => x.SourceProgressStatus != null && x.SourceProgressStatus.Contains(queryDto.SourceProgressStatus.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.SourceSerialNumberControl))
            exp = exp.And(x => x.SourceSerialNumberControl != null && x.SourceSerialNumberControl.Contains(queryDto.SourceSerialNumberControl.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.SourceCustomerApproval))
            exp = exp.And(x => x.SourceCustomerApproval != null && x.SourceCustomerApproval.Contains(queryDto.SourceCustomerApproval.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.SourceServiceManualRevision))
            exp = exp.And(x => x.SourceServiceManualRevision != null && x.SourceServiceManualRevision.Contains(queryDto.SourceServiceManualRevision.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.SourceUserManualRevision))
            exp = exp.And(x => x.SourceUserManualRevision != null && x.SourceUserManualRevision.Contains(queryDto.SourceUserManualRevision.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.SourcePromotionManualRevision))
            exp = exp.And(x => x.SourcePromotionManualRevision != null && x.SourcePromotionManualRevision.Contains(queryDto.SourcePromotionManualRevision.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.SourceStandardDocumentRevision))
            exp = exp.And(x => x.SourceStandardDocumentRevision != null && x.SourceStandardDocumentRevision.Contains(queryDto.SourceStandardDocumentRevision.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.SourceInformationRelease))
            exp = exp.And(x => x.SourceInformationRelease != null && x.SourceInformationRelease.Contains(queryDto.SourceInformationRelease.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.SourceCostChange))
            exp = exp.And(x => x.SourceCostChange != null && x.SourceCostChange.Contains(queryDto.SourceCostChange.Trim()));

        if (queryDto.SourceUnitCost is not null)
            exp = exp.And(x => x.SourceUnitCost == queryDto.SourceUnitCost.Value);

        if (queryDto.SourceToolingModificationCost is not null)
            exp = exp.And(x => x.SourceToolingModificationCost == queryDto.SourceToolingModificationCost.Value);

        if (!string.IsNullOrWhiteSpace(queryDto.SourceRelatedDrawing))
            exp = exp.And(x => x.SourceRelatedDrawing != null && x.SourceRelatedDrawing.Contains(queryDto.SourceRelatedDrawing.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.SourceEcContent))
            exp = exp.And(x => x.SourceEcContent != null && x.SourceEcContent.Contains(queryDto.SourceEcContent.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.CreatedBy))
            exp = exp.And(x => x.CreatedBy != null && x.CreatedBy.Contains(queryDto.CreatedBy.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.CreatedIpAddr))
            exp = exp.And(x => x.CreatedIpAddr != null && x.CreatedIpAddr.Contains(queryDto.CreatedIpAddr.Trim()));

        if (queryDto.CreatedAtStart is not null)
            exp = exp.And(x => x.CreatedAt >= queryDto.CreatedAtStart.Value);

        if (queryDto.CreatedAtEnd is not null)
        {
            var createdAtEnd = queryDto.CreatedAtEnd.Value;
            if (createdAtEnd.TimeOfDay == TimeSpan.Zero)
            {
                var createdAtNext = createdAtEnd.Date.AddDays(1);
                exp = exp.And(x => x.CreatedAt < createdAtNext);
            }
            else
            {
                exp = exp.And(x => x.CreatedAt <= createdAtEnd);
            }
        }

        if (!string.IsNullOrWhiteSpace(queryDto.UpdatedBy))
            exp = exp.And(x => x.UpdatedBy != null && x.UpdatedBy.Contains(queryDto.UpdatedBy.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.UpdatedIpAddr))
            exp = exp.And(x => x.UpdatedIpAddr != null && x.UpdatedIpAddr.Contains(queryDto.UpdatedIpAddr.Trim()));

        if (queryDto.UpdatedAtStart is not null)
            exp = exp.And(x => x.UpdatedAt >= queryDto.UpdatedAtStart.Value);

        if (queryDto.UpdatedAtEnd is not null)
        {
            var updatedAtEnd = queryDto.UpdatedAtEnd.Value;
            if (updatedAtEnd.TimeOfDay == TimeSpan.Zero)
            {
                var updatedAtNext = updatedAtEnd.Date.AddDays(1);
                exp = exp.And(x => x.UpdatedAt < updatedAtNext);
            }
            else
            {
                exp = exp.And(x => x.UpdatedAt <= updatedAtEnd);
            }
        }

        if (queryDto.IsDeleted is not null)
            exp = exp.And(x => x.IsDeleted == queryDto.IsDeleted.Value);

        if (!string.IsNullOrWhiteSpace(queryDto.DeletedBy))
            exp = exp.And(x => x.DeletedBy != null && x.DeletedBy.Contains(queryDto.DeletedBy.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.DeletedIpAddr))
            exp = exp.And(x => x.DeletedIpAddr != null && x.DeletedIpAddr.Contains(queryDto.DeletedIpAddr.Trim()));

        if (queryDto.DeletedAtStart is not null)
            exp = exp.And(x => x.DeletedAt >= queryDto.DeletedAtStart.Value);

        if (queryDto.DeletedAtEnd is not null)
        {
            var deletedAtEnd = queryDto.DeletedAtEnd.Value;
            if (deletedAtEnd.TimeOfDay == TimeSpan.Zero)
            {
                var deletedAtNext = deletedAtEnd.Date.AddDays(1);
                exp = exp.And(x => x.DeletedAt < deletedAtNext);
            }
            else
            {
                exp = exp.And(x => x.DeletedAt <= deletedAtEnd);
            }
        }

        if (!string.IsNullOrWhiteSpace(queryDto.ExtField))
            exp = exp.And(x => x.ExtField != null && x.ExtField.Contains(queryDto.ExtField.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.Remark))
            exp = exp.And(x => x.Remark != null && x.Remark.Contains(queryDto.Remark.Trim()));

        return exp.ToExpression();
    }
}