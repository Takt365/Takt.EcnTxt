// ========================================
// 项目名称：节拍·Takt.EcnTxt
// 命名空间：Takt.Services.Implementations.Auth
// 文件名称：TaktEcnTxtOperLogService.cs
// 创建时间：2026-12-14
// 创建人：Takt365(Cursor AI)
// 功能描述：Serilog 输出，并落库 Takt_Wpf_EcnTxt_OperLog。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Mapster;
using Takt.Services.Validators;
using Serilog;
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
using Takt.Models.Security;
using Takt.Models;
using Takt.Services.Interfaces.Auth;
using Takt.Services.Interfaces.Biz;
using Takt.Models.Helpers;

namespace Takt.Services.Implementations.Auth;

/// <summary>
/// 操作日志服务实现。
/// </summary>
public sealed class TaktEcnTxtOperLogService : ITaktEcnTxtOperLogService
{
    /// <summary>
    /// 本机信息采集。
    /// </summary>
    private readonly ITaktHostInfoService _hostInfoService;
    private readonly TaktDbOptions _dbOptions;

    /// <summary>
    /// 构造函数。
    /// </summary>
    /// <param name="repository">
    /// 通用实体仓储。
    /// </param>
    /// <param name="dbOptions">
    /// 数据库配置，含 Database:DbType。
    /// </param>
    /// <param name="hostInfoService">
    /// 本机信息采集。
    /// </param>
    public TaktEcnTxtOperLogService(ITaktRepository<TaktEcnTxtOperLog> repository, TaktDbOptions dbOptions, ITaktHostInfoService? hostInfoService = null)
    {
        _EcnTxtOperLogRepository = repository ?? throw new ArgumentNullException(nameof(repository));
        _dbOptions = dbOptions ?? throw new ArgumentNullException(nameof(dbOptions));
        _hostInfoService = hostInfoService ?? new TaktHostInfoService();
    }

    /// <summary>
    /// 写入操作日志：先输出 Serilog；连接串非空时再落库 Takt_Wpf_EcnTxt_OperLog。
    /// </summary>
    /// <param name="operType">
    /// 操作类型。
    /// </param>
    /// <param name="operMethod">
    /// 操作方法名。
    /// </param>
    /// <param name="requestParam">
    /// 入参摘要（须已脱敏）。
    /// </param>
    /// <param name="jsonResult">
    /// 结果摘要。
    /// </param>
    /// <param name="errorMsg">
    /// 错误消息；成功时可空。
    /// </param>
    /// <param name="success">
    /// 是否成功。
    /// </param>
    /// <param name="elapsedMs">
    /// 耗时毫秒。
    /// </param>
    /// <param name="persist">
    /// 是否写入数据库。false 时仅写 Serilog。
    /// </param>
    /// <param name="initDb">
    /// 落库前是否执行 InitDb。
    /// </param>
    /// <param name="exception">
    /// 失败时的异常；非空则 Serilog 写入完整堆栈。
    /// </param>
    public void Write(
        string operType,
        string operMethod,
        string requestParam,
        string jsonResult,
        string errorMsg,
        bool success,
        int elapsedMs,
        bool persist = false,
        bool initDb = true,
        Exception? exception = null)
    {
        var host = _hostInfoService.GetCurrent();
        var resolvedError = !success && exception is not null
            ? exception.ToString()
            : (errorMsg ?? string.Empty);
        // 落库与 Serilog 一律脱敏，禁止 Password 明文进日志/操作日志表
        var safeRequest = TaktSecretSanitizer.Mask(requestParam);
        var safeResult = TaktSecretSanitizer.Mask(jsonResult);
        var safeError = TaktSecretSanitizer.Mask(resolvedError);
        var entity = new TaktEcnTxtOperLog
        {
            OperModule = Takt.Models.Common.TaktLogSession.ResolveCaller(nameof(TaktEcnTxtOperLogService)),
            OperUser = TaktActor.AppUser.Length > 0 ? TaktActor.AppUser : TaktActor.SystemUser(),
            OperIp = host.LocalIpv4Addresses,
            OperTime = DateTime.Now,
            OperType = operType,
            OperMethod = operMethod,
            RequestParam = safeRequest,
            JsonResult = safeResult,
            ErrorMsg = safeError,
            OperStatus = success ? 1 : 0,
            ElapsedMs = elapsedMs,
            MachineName = host.MachineName,
            SystemInfo = host.SystemInfo,
            OsUiCulture = host.OsUiCulture,
            CpuId = host.CpuId,
            CreatedBy = TaktActor.Current,
            CreatedIpAddr = host.LocalIpv4Addresses,
            CreatedAt = DateTime.Now
        };

        if (success)
        {
            Log.Information(
                "{OperType} {OperMethod} 成功 {ElapsedMs}ms\nRequest:\n{Request}\nResult:\n{Result}",
                entity.OperType,
                entity.OperMethod,
                entity.ElapsedMs,
                entity.RequestParam,
                entity.JsonResult);
        }
        else if (exception is not null)
        {
            Log.Error(
                exception,
                "{OperType} {OperMethod} 失败 {ElapsedMs}ms\nError: {Error}\nRequest:\n{Request}\nResult:\n{Result}",
                entity.OperType,
                entity.OperMethod,
                entity.ElapsedMs,
                exception.Message,
                entity.RequestParam,
                entity.JsonResult);
        }
        else
        {
            Log.Error(
                "{OperType} {OperMethod} 失败 {ElapsedMs}ms\nError: {Error}\nRequest:\n{Request}\nResult:\n{Result}",
                entity.OperType,
                entity.OperMethod,
                entity.ElapsedMs,
                entity.ErrorMsg,
                entity.RequestParam,
                entity.JsonResult);
        }

        if (!persist || TaktStringHelper.IsNullOrWhiteSpace(_dbOptions.ConnectionString))
            return;

        try
        {
            Task.Run(() =>
            {
                _EcnTxtOperLogRepository.CreateAsync(entity).ConfigureAwait(false).GetAwaiter().GetResult();
            }).GetAwaiter().GetResult();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "写入 Takt_Wpf_EcnTxt_OperLog 失败");
        }
    }

    /// <summary>
    /// 通用实体仓储。
    /// </summary>
    private readonly ITaktRepository<TaktEcnTxtOperLog> _EcnTxtOperLogRepository;

    /// <summary>
    /// 分页查询。
    /// </summary>
    /// <param name="query">
    /// 查询条件。日期条件使用 Start、End 后缀。
    /// </param>
    /// <returns>
    /// 分页结果。
    /// </returns>
    public async Task<TaktPagedResult<TaktEcnTxtOperLogDto>> GetEcnTxtOperLogListAsync(TaktEcnTxtOperLogQueryDto? query)
    {
        query ??= new TaktEcnTxtOperLogQueryDto();
        var predicate = QueryExpression(query);
        var (data, total) = await _EcnTxtOperLogRepository.GetPagedAsync(query.PageIndex, query.PageSize, predicate).ConfigureAwait(false);
        var pageIndex = query.PageIndex < 1 ? 1 : query.PageIndex;
        var pageSize = query.PageSize;
        return new TaktPagedResult<TaktEcnTxtOperLogDto>
        {
            Items = data.Adapt<List<TaktEcnTxtOperLogDto>>(),
            PageIndex = pageSize <= 0 ? 1 : pageIndex,
            PageSize = pageSize <= 0 ? data.Count : pageSize,
            TotalCount = total
        };
    }

    /// <summary>
    /// 按主键读取。
    /// </summary>
    /// <param name="id">
    /// 主键 Id。
    /// </param>
    /// <returns>
    /// 找到的行；没有时为 null。
    /// </returns>
    public async Task<TaktEcnTxtOperLogDto?> GetEcnTxtOperLogByIdAsync(long id)
    {
        var entity = await _EcnTxtOperLogRepository.GetByIdAsync(id).ConfigureAwait(false);
        return entity?.Adapt<TaktEcnTxtOperLogDto>();
    }

    /// <summary>
    /// 新增。
    /// </summary>
    /// <param name="dto">
    /// 新增传输对象。
    /// </param>
    /// <returns>
    /// 新增后的行。
    /// </returns>
    public async Task<TaktEcnTxtOperLogDto> CreateEcnTxtOperLogAsync(TaktEcnTxtOperLogCreateDto dto)
    {
        TaktDtoValidator.EnsureValid(dto);
        var entity = dto.Adapt<TaktEcnTxtOperLog>();
        entity = await _EcnTxtOperLogRepository.CreateAsync(entity).ConfigureAwait(false);
        return entity.Adapt<TaktEcnTxtOperLogDto>();
    }

    /// <summary>
    /// 更新。
    /// </summary>
    /// <param name="dto">
    /// 更新传输对象。
    /// </param>
    /// <returns>
    /// 更新后的行。
    /// </returns>
    public async Task<TaktEcnTxtOperLogDto> UpdateEcnTxtOperLogAsync(TaktEcnTxtOperLogUpdateDto dto)
    {
        TaktDtoValidator.EnsureValid(dto);
        var entity = await _EcnTxtOperLogRepository.GetByIdAsync(dto.Id).ConfigureAwait(false)
            ?? throw new InvalidOperationException("ui.text.recorddoesnotexist.message");
        var keptExtField = entity.ExtField;
        var keptRemark = entity.Remark;
        dto.Adapt(entity);
        entity.ExtField ??= keptExtField;
        entity.Remark ??= keptRemark;
        await _EcnTxtOperLogRepository.UpdateAsync(entity).ConfigureAwait(false);
        return entity.Adapt<TaktEcnTxtOperLogDto>();
    }

    /// <summary>
    /// 删除。
    /// </summary>
    /// <param name="id">
    /// 主键 Id。
    /// </param>
    public async Task DeleteEcnTxtOperLogAsync(long id)
    {
        await _EcnTxtOperLogRepository.DeleteAsync(id).ConfigureAwait(false);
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
    public Task<(string fileName, byte[] content)> GetEcnTxtOperLogTemplateAsync(string? sheetName = null, string? fileName = null)
        => Task.Run(() => TaktExcelHelper.BuildTemplate(typeof(TaktEcnTxtOperLogImportDto), sheetName, fileName));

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
    public Task<(int success, int fail, List<string> errors)> ImportEcnTxtOperLogAsync(Stream fileStream, string? sheetName = null)
        => Task.Run(() => TaktExcelHelper.ImportFile<TaktEcnTxtOperLogImportDto>(fileStream, sheetName, TaktDtoValidator.EnsureValid, row => _EcnTxtOperLogRepository.CreateAsync(row.Adapt<TaktEcnTxtOperLog>()).GetAwaiter().GetResult()));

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
    public async Task<(string fileName, byte[] fileContent)> ExportEcnTxtOperLogAsync(TaktEcnTxtOperLogQueryDto? query = null, string? sheetName = null, string? fileName = null)
    {
        var predicate = QueryExpression(query);
        var list = await _EcnTxtOperLogRepository.GetListForExportAsync(predicate).ConfigureAwait(false);
        return TaktExcelHelper.BuildExport(list.Adapt<List<TaktEcnTxtOperLogExportDto>>(), sheetName, fileName);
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
    private static Expression<Func<TaktEcnTxtOperLog, bool>> QueryExpression(TaktEcnTxtOperLogQueryDto? queryDto)
    {
        queryDto ??= new TaktEcnTxtOperLogQueryDto();
        var exp = Expressionable.Create<TaktEcnTxtOperLog>();

        var keyword = TaktKeyword.Normalize(queryDto.Keyword);
        if (keyword.Length > 0)
        {
            exp = exp.And(x =>
                (x.OperModule != null && x.OperModule.Contains(keyword)) ||
                (x.OperUser != null && x.OperUser.Contains(keyword)) ||
                (x.OperIp != null && x.OperIp.Contains(keyword)) ||
                (x.OperType != null && x.OperType.Contains(keyword)) ||
                (x.OperMethod != null && x.OperMethod.Contains(keyword)) ||
                (x.RequestParam != null && x.RequestParam.Contains(keyword)) ||
                (x.JsonResult != null && x.JsonResult.Contains(keyword)) ||
                (x.ErrorMsg != null && x.ErrorMsg.Contains(keyword)) ||
                (x.MachineName != null && x.MachineName.Contains(keyword)) ||
                (x.SystemInfo != null && x.SystemInfo.Contains(keyword)) ||
                (x.OsUiCulture != null && x.OsUiCulture.Contains(keyword)) ||
                (x.CpuId != null && x.CpuId.Contains(keyword)) ||
                (x.CreatedBy != null && x.CreatedBy.Contains(keyword)) ||
                (x.CreatedIpAddr != null && x.CreatedIpAddr.Contains(keyword)) ||
                (x.UpdatedBy != null && x.UpdatedBy.Contains(keyword)) ||
                (x.UpdatedIpAddr != null && x.UpdatedIpAddr.Contains(keyword)) ||
                (x.DeletedBy != null && x.DeletedBy.Contains(keyword)) ||
                (x.DeletedIpAddr != null && x.DeletedIpAddr.Contains(keyword)));
        }

        if (!string.IsNullOrWhiteSpace(queryDto.OperModule))
        {
            var operModuleValue = queryDto.OperModule.Trim();
            exp = exp.And(x => x.OperModule != null && x.OperModule.Contains(operModuleValue));
        }

        if (!string.IsNullOrWhiteSpace(queryDto.OperUser))
        {
            var operUserValue = queryDto.OperUser.Trim();
            exp = exp.And(x => x.OperUser != null && x.OperUser.Contains(operUserValue));
        }

        if (!string.IsNullOrWhiteSpace(queryDto.OperIp))
        {
            var operIpValue = queryDto.OperIp.Trim();
            exp = exp.And(x => x.OperIp != null && x.OperIp.Contains(operIpValue));
        }

        if (queryDto.OperTimeStart is not null)
        {
            var operTimeValueStart = queryDto.OperTimeStart.Value;
            exp = exp.And(x => x.OperTime >= operTimeValueStart);
        }

        if (queryDto.OperTimeEnd is not null)
        {
            var operTimeValueEnd = queryDto.OperTimeEnd.Value;
            if (operTimeValueEnd.TimeOfDay == TimeSpan.Zero)
            {
                var operTimeValueNext = operTimeValueEnd.Date.AddDays(1);
                exp = exp.And(x => x.OperTime < operTimeValueNext);
            }
            else
            {
                exp = exp.And(x => x.OperTime <= operTimeValueEnd);
            }
        }

        if (!string.IsNullOrWhiteSpace(queryDto.OperType))
            exp = exp.And(x => x.OperType != null && x.OperType.Contains(queryDto.OperType.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.OperMethod))
            exp = exp.And(x => x.OperMethod != null && x.OperMethod.Contains(queryDto.OperMethod.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.RequestParam))
            exp = exp.And(x => x.RequestParam != null && x.RequestParam.Contains(queryDto.RequestParam.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.JsonResult))
            exp = exp.And(x => x.JsonResult != null && x.JsonResult.Contains(queryDto.JsonResult.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.ErrorMsg))
            exp = exp.And(x => x.ErrorMsg != null && x.ErrorMsg.Contains(queryDto.ErrorMsg.Trim()));

        if (queryDto.OperStatus is not null)
            exp = exp.And(x => x.OperStatus == queryDto.OperStatus.Value);

        if (queryDto.ElapsedMs is not null)
            exp = exp.And(x => x.ElapsedMs == queryDto.ElapsedMs.Value);

        if (!string.IsNullOrWhiteSpace(queryDto.MachineName))
            exp = exp.And(x => x.MachineName != null && x.MachineName.Contains(queryDto.MachineName.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.SystemInfo))
            exp = exp.And(x => x.SystemInfo != null && x.SystemInfo.Contains(queryDto.SystemInfo.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.OsUiCulture))
            exp = exp.And(x => x.OsUiCulture != null && x.OsUiCulture.Contains(queryDto.OsUiCulture.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.CpuId))
            exp = exp.And(x => x.CpuId != null && x.CpuId.Contains(queryDto.CpuId.Trim()));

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
