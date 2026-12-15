// ========================================
// 项目名称：节拍·Takt.EcnTxt
// 命名空间：Takt.Infrastructure
// 文件名称：TaktOperLogService.cs
// 创建时间：2026-12-14
// 创建人：Takt365(Cursor AI)
// 功能描述：Serilog 输出，并落库 Takt_EcnTxt_OperLog。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================




using Serilog;
using Takt.Infrastructure.Db;
using Takt.Models.Entities;
using Takt.Models.Security;
using Takt.Services.Interfaces;

namespace Takt.Services;

/// <summary>
/// 操作日志服务实现。
/// </summary>
public sealed class TaktOperLogService : ITaktOperLogService
{
    /// <summary>
    /// 本机信息采集。
    /// </summary>
    private readonly ITaktHostInfoService _hostInfoService;

    /// <summary>
    /// 构造函数。
    /// </summary>
    /// <param name="hostInfoService">本机信息采集。</param>
    public TaktOperLogService(ITaktHostInfoService? hostInfoService = null)
    {
        _hostInfoService = hostInfoService ?? new TaktHostInfoService();
    }

    /// <summary>
    /// 写入操作日志：先输出 Serilog；连接串非空时再落库 Takt_EcnTxt_OperLog。
    /// </summary>
    /// <param name="operType">操作类型。</param>
    /// <param name="operMethod">操作方法名。</param>
    /// <param name="requestParam">入参摘要（须已脱敏）。</param>
    /// <param name="jsonResult">结果摘要。</param>
    /// <param name="errorMsg">错误消息；成功时可空。</param>
    /// <param name="success">是否成功。</param>
    /// <param name="elapsedMs">耗时毫秒。</param>
    /// <param name="connectionString">可选连接串；为空则仅写 Serilog。</param>
    /// <param name="initDb">落库前是否执行 InitDb。</param>
    /// <param name="exception">失败时的异常；非空则 Serilog 写入完整堆栈。</param>
    public void Write(
        string operType,
        string operMethod,
        string requestParam,
        string jsonResult,
        string errorMsg,
        bool success,
        int elapsedMs,
        string? connectionString = null,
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
        var entity = new TaktOperLog
        {
            OperType = operType,
            OperMethod = operMethod,
            RequestParam = safeRequest,
            JsonResult = safeResult,
            ErrorMsg = safeError,
            OperStatus = success ? 1 : 0,
            ElapsedMs = elapsedMs,
            MachineName = host.MachineName,
            SystemInfo = host.SystemInfo,
            OsUiLanguage = host.OsUiLanguage,
            CpuId = host.CpuId,
            CreatedBy = host.UserDisplayName,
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

        if (string.IsNullOrWhiteSpace(connectionString))
            return;

        try
        {
            using var db = new TaktDbContext(connectionString);
            db.InitDb(initDb);
            // 仅补操作日志表；禁止对 PP_Sap* 同步实体 InitTables。
            db.Client.CodeFirst.InitTables(typeof(TaktOperLog));
            db.Client.Insertable(entity).ExecuteCommand();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "写入 Takt_EcnTxt_OperLog 失败");
        }
    }
}



