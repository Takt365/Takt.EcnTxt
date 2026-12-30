// ========================================
// 项目名称：节拍·Takt.EcnTxt
// 命名空间：Takt.Services.Implementations.Auth
// 文件名称：TaktSourceEcLineService.cs
// 创建时间：2026-12-23
// 创建人：Takt365(Cursor AI)
// 功能描述：设变子表 服务实现。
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
/// 设变子表 服务实现。
/// </summary>
/// <remarks>
/// 对应 TaktSourceEcLineDtos。
/// </remarks>
public sealed class TaktSourceEcLineService : ITaktSourceEcLineService
{
    private readonly ITaktRepository<TaktSourceEcLine> _sourceEcLineRepository;

    /// <summary>
    /// 构造设变子表 服务。
    /// </summary>
    /// <param name="repository">
    /// 通用实体仓储。
    /// </param>
    /// <param name="dbOptions">
    /// 数据库配置。
    /// </param>
    public TaktSourceEcLineService(ITaktRepository<TaktSourceEcLine> repository, TaktDbOptions dbOptions)
    {
        var options = dbOptions ?? throw new ArgumentNullException(nameof(dbOptions));
        _sourceEcLineRepository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    /// <summary>
    /// 分页查询设变子表。
    /// </summary>
    /// <param name="query">
    /// 查询条件。日期条件使用 Start、End 后缀。
    /// </param>
    /// <returns>
    /// 分页结果。
    /// </returns>
    public async Task<TaktPagedResult<TaktSourceEcLineDto>> GetSourceEcLineListAsync(TaktSourceEcLineQueryDto? query)
    {
        query ??= new TaktSourceEcLineQueryDto();
        var predicate = QueryExpression(query);
        var (data, total) = await _sourceEcLineRepository.GetPagedAsync(query.PageIndex, query.PageSize, predicate).ConfigureAwait(false);
        var pageIndex = query.PageIndex < 1 ? 1 : query.PageIndex;
        var pageSize = query.PageSize;
        return new TaktPagedResult<TaktSourceEcLineDto>
        {
            Items = data.Adapt<List<TaktSourceEcLineDto>>(),
            PageIndex = pageSize <= 0 ? 1 : pageIndex,
            PageSize = pageSize <= 0 ? data.Count : pageSize,
            TotalCount = total
        };
    }

    /// <summary>
    /// 读取一条设变子表。
    /// </summary>
    /// <param name="id">
    /// 主键 Id。
    /// </param>
    /// <returns>
    /// 找到的行；没有时为 null。
    /// </returns>
    public async Task<TaktSourceEcLineDto?> GetSourceEcLineByIdAsync(long id)
    {
        var entity = await _sourceEcLineRepository.GetByIdAsync(id).ConfigureAwait(false);
        return entity?.Adapt<TaktSourceEcLineDto>();
    }

    /// <summary>
    /// 新增设变子表。
    /// </summary>
    /// <param name="dto">
    /// 新增传输对象。
    /// </param>
    /// <returns>
    /// 新增后的行。
    /// </returns>
    public async Task<TaktSourceEcLineDto> CreateSourceEcLineAsync(TaktSourceEcLineCreateDto dto)
    {
        TaktDtoValidator.EnsureValid(dto);
        var entity = dto.Adapt<TaktSourceEcLine>();
        entity = await _sourceEcLineRepository.CreateAsync(entity).ConfigureAwait(false);
        return entity.Adapt<TaktSourceEcLineDto>();
    }

    /// <summary>
    /// 更新设变子表。
    /// </summary>
    /// <param name="dto">
    /// 更新传输对象。
    /// </param>
    /// <returns>
    /// 更新后的行。
    /// </returns>
    public async Task<TaktSourceEcLineDto> UpdateSourceEcLineAsync(TaktSourceEcLineUpdateDto dto)
    {
        TaktDtoValidator.EnsureValid(dto);
        var entity = await _sourceEcLineRepository.GetByIdAsync(dto.Id).ConfigureAwait(false)
            ?? throw new InvalidOperationException("ui.text.recorddoesnotexist.message");
        var keptExtField = entity.ExtField;
        var keptRemark = entity.Remark;
        dto.Adapt(entity);
        entity.ExtField ??= keptExtField;
        entity.Remark ??= keptRemark;
        await _sourceEcLineRepository.UpdateAsync(entity).ConfigureAwait(false);
        return entity.Adapt<TaktSourceEcLineDto>();
    }

    /// <summary>
    /// 删除设变子表。
    /// </summary>
    /// <param name="id">
    /// 主键 Id。
    /// </param>
    public async Task DeleteSourceEcLineAsync(long id)
    {
        await _sourceEcLineRepository.DeleteAsync(id).ConfigureAwait(false);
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
    public Task<(string fileName, byte[] content)> GetSourceEcLineTemplateAsync(string? sheetName = null, string? fileName = null)
        => Task.Run(() => TaktExcelHelper.BuildTemplate(typeof(TaktSourceEcLineImportDto), sheetName, fileName));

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
    public Task<(int success, int fail, List<string> errors)> ImportSourceEcLineAsync(Stream fileStream, string? sheetName = null)
        => Task.Run(() => TaktExcelHelper.ImportFile<TaktSourceEcLineImportDto>(fileStream, sheetName, TaktDtoValidator.EnsureValid, row => _sourceEcLineRepository.CreateAsync(row.Adapt<TaktSourceEcLine>()).GetAwaiter().GetResult()));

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
    public async Task<(string fileName, byte[] fileContent)> ExportSourceEcLineAsync(TaktSourceEcLineQueryDto? query = null, string? sheetName = null, string? fileName = null)
    {
        var predicate = QueryExpression(query);
        var list = await _sourceEcLineRepository.GetListForExportAsync(predicate).ConfigureAwait(false);
        return TaktExcelHelper.BuildExport(list.Adapt<List<TaktSourceEcLineExportDto>>(), sheetName, fileName);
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
    private static Expression<Func<TaktSourceEcLine, bool>> QueryExpression(TaktSourceEcLineQueryDto? queryDto)
    {
        queryDto ??= new TaktSourceEcLineQueryDto();
        var exp = Expressionable.Create<TaktSourceEcLine>();

        var keyword = TaktKeyword.Normalize(queryDto.Keyword);
        if (keyword.Length > 0)
        {
            exp = exp.And(x =>
                (x.SourceEcCode != null && x.SourceEcCode.Contains(keyword)) ||
                (x.SourceRootMaterialCode != null && x.SourceRootMaterialCode.Contains(keyword)) ||
                (x.SourceParentMaterialCode != null && x.SourceParentMaterialCode.Contains(keyword)) ||
                (x.SourceOldMaterialCode != null && x.SourceOldMaterialCode.Contains(keyword)) ||
                (x.SourceOldMaterialDescription != null && x.SourceOldMaterialDescription.Contains(keyword)) ||
                (x.SourceOldItemPosition != null && x.SourceOldItemPosition.Contains(keyword)) ||
                (x.SourceNewMaterialCode != null && x.SourceNewMaterialCode.Contains(keyword)) ||
                (x.SourceNewMaterialDescription != null && x.SourceNewMaterialDescription.Contains(keyword)) ||
                (x.SourceNewItemPosition != null && x.SourceNewItemPosition.Contains(keyword)) ||
                (x.SourceBomCode != null && x.SourceBomCode.Contains(keyword)) ||
                (x.SourceCompatibility != null && x.SourceCompatibility.Contains(keyword)) ||
                (x.Source2ndVendor != null && x.Source2ndVendor.Contains(keyword)) ||
                (x.SourceInstruction != null && x.SourceInstruction.Contains(keyword)) ||
                (x.SourceOldPartDisposition != null && x.SourceOldPartDisposition.Contains(keyword)) ||
                (x.CreatedBy != null && x.CreatedBy.Contains(keyword)) ||
                (x.CreatedIpAddr != null && x.CreatedIpAddr.Contains(keyword)) ||
                (x.UpdatedBy != null && x.UpdatedBy.Contains(keyword)) ||
                (x.UpdatedIpAddr != null && x.UpdatedIpAddr.Contains(keyword)) ||
                (x.DeletedBy != null && x.DeletedBy.Contains(keyword)) ||
                (x.DeletedIpAddr != null && x.DeletedIpAddr.Contains(keyword)));
        }

        if (queryDto.SourceEcHeaderId is not null)
            exp = exp.And(x => x.SourceEcHeaderId == queryDto.SourceEcHeaderId.Value);

        if (!string.IsNullOrWhiteSpace(queryDto.SourceEcCode))
            exp = exp.And(x => x.SourceEcCode != null && x.SourceEcCode.Contains(queryDto.SourceEcCode.Trim()));

        if (queryDto.LineNumber is not null)
            exp = exp.And(x => x.LineNumber == queryDto.LineNumber.Value);

        if (!string.IsNullOrWhiteSpace(queryDto.SourceRootMaterialCode))
            exp = exp.And(x => x.SourceRootMaterialCode != null && x.SourceRootMaterialCode.Contains(queryDto.SourceRootMaterialCode.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.SourceParentMaterialCode))
            exp = exp.And(x => x.SourceParentMaterialCode != null && x.SourceParentMaterialCode.Contains(queryDto.SourceParentMaterialCode.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.SourceOldMaterialCode))
            exp = exp.And(x => x.SourceOldMaterialCode != null && x.SourceOldMaterialCode.Contains(queryDto.SourceOldMaterialCode.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.SourceOldMaterialDescription))
            exp = exp.And(x => x.SourceOldMaterialDescription != null && x.SourceOldMaterialDescription.Contains(queryDto.SourceOldMaterialDescription.Trim()));

        if (queryDto.SourceOldUsageQuantity is not null)
            exp = exp.And(x => x.SourceOldUsageQuantity == queryDto.SourceOldUsageQuantity.Value);

        if (!string.IsNullOrWhiteSpace(queryDto.SourceOldItemPosition))
            exp = exp.And(x => x.SourceOldItemPosition != null && x.SourceOldItemPosition.Contains(queryDto.SourceOldItemPosition.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.SourceNewMaterialCode))
            exp = exp.And(x => x.SourceNewMaterialCode != null && x.SourceNewMaterialCode.Contains(queryDto.SourceNewMaterialCode.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.SourceNewMaterialDescription))
            exp = exp.And(x => x.SourceNewMaterialDescription != null && x.SourceNewMaterialDescription.Contains(queryDto.SourceNewMaterialDescription.Trim()));

        if (queryDto.SourceNewUsageQuantity is not null)
            exp = exp.And(x => x.SourceNewUsageQuantity == queryDto.SourceNewUsageQuantity.Value);

        if (!string.IsNullOrWhiteSpace(queryDto.SourceNewItemPosition))
            exp = exp.And(x => x.SourceNewItemPosition != null && x.SourceNewItemPosition.Contains(queryDto.SourceNewItemPosition.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.SourceBomCode))
            exp = exp.And(x => x.SourceBomCode != null && x.SourceBomCode.Contains(queryDto.SourceBomCode.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.SourceCompatibility))
            exp = exp.And(x => x.SourceCompatibility != null && x.SourceCompatibility.Contains(queryDto.SourceCompatibility.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.Source2ndVendor))
            exp = exp.And(x => x.Source2ndVendor != null && x.Source2ndVendor.Contains(queryDto.Source2ndVendor.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.SourceInstruction))
            exp = exp.And(x => x.SourceInstruction != null && x.SourceInstruction.Contains(queryDto.SourceInstruction.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.SourceOldPartDisposition))
            exp = exp.And(x => x.SourceOldPartDisposition != null && x.SourceOldPartDisposition.Contains(queryDto.SourceOldPartDisposition.Trim()));

        if (queryDto.SourceBomValidFromStart is not null)
            exp = exp.And(x => x.SourceBomValidFrom >= queryDto.SourceBomValidFromStart.Value);

        if (queryDto.SourceBomValidFromEnd is not null)
        {
            var sourceBomValidFromEnd = queryDto.SourceBomValidFromEnd.Value;
            if (sourceBomValidFromEnd.TimeOfDay == TimeSpan.Zero)
            {
                var sourceBomValidFromNext = sourceBomValidFromEnd.Date.AddDays(1);
                exp = exp.And(x => x.SourceBomValidFrom < sourceBomValidFromNext);
            }
            else
            {
                exp = exp.And(x => x.SourceBomValidFrom <= sourceBomValidFromEnd);
            }
        }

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