// ========================================
// 项目名称：节拍·Takt.EcnTxt
// 命名空间：Takt.Models.Common
// 文件名称：TaktEcnOperLogPayload.cs
// 创建时间：2026-12-15
// 创建人：Takt365(Cursor AI)
// 功能描述：导入 / 同步操作日志的完整 RequestParam、JsonResult 构造。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Helpers;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using Takt.Models.Security;

using Takt.Models.Dtos.Auth;
using Takt.Models.Dtos.Biz;

namespace Takt.Models.Common;

/// <summary>
/// 导入 / 同步操作日志载荷构造。
/// </summary>
public static class TaktEcnOperLogPayload
{
    private static readonly JsonSerializerSettings JsonOptions = new()
    {
        Formatting = Newtonsoft.Json.Formatting.Indented,
        ContractResolver = new CamelCasePropertyNamesContractResolver(),
        // 日志给人读：中文 / 标点不转 \uXXXX
        StringEscapeHandling = StringEscapeHandling.Default
    };

    /// <summary>
    /// 构造完整入参 JSON（连接串须已脱敏）。
    /// </summary>
    /// <param name="preview">
    /// 预览结果。
    /// </param>
    /// <param name="maskedConnection">
    /// 脱敏后的连接串。
    /// </param>
    /// <param name="initDb">
    /// 是否 InitDb。
    /// </param>
    /// <param name="workMode">
    /// 工作模式显示名。
    /// </param>
    /// <param name="target">
    /// 目标表说明。
    /// </param>
    /// <returns>
    /// RequestParam JSON。
    /// </returns>
    public static string BuildRequest(
        TaktEcnPreviewDto preview,
        string maskedConnection,
        bool initDb,
        string workMode,
        string target)
    {
        var validHeaders = preview.Headers
            .Where(x => string.IsNullOrWhiteSpace(x.ParseMessage) && !string.IsNullOrWhiteSpace(x.SourceEcCode))
            .GroupBy(x => x.SourceEcCode, StringComparer.OrdinalIgnoreCase)
            .Select(g => g.Key)
            .OrderBy(x => x, StringComparer.OrdinalIgnoreCase)
            .ToList();

        var validLineCount = preview.Lines.Count(x =>
            TaktStringHelper.IsNullOrWhiteSpace(x.ParseMessage) && !TaktStringHelper.IsNullOrWhiteSpace(x.SourceEcCode));

        // 只写摘要：禁止再序列化全部 headers/lines（会与预览数据双倍占内存，易 OOM）
        return SafeSerialize(new
        {
            target,
            workMode,
            initDb,
            connection = maskedConnection,
            directoryPath = preview.DirectoryPath,
            ecFilePath = preview.EcFilePath,
            ecSubFilePath = preview.EcSubFilePath,
            ecParseMode = preview.EcParseMode,
            ecSubParseMode = preview.EcSubParseMode,
            headerTotal = preview.Headers.Count,
            headerValid = validHeaders.Count,
            lineTotal = preview.Lines.Count,
            lineValid = validLineCount,
            ecCodes = validHeaders,
            previewErrors = preview.Errors
        });
    }

    /// <summary>
    /// 构造结果 JSON（统计 + 设变号 + 消息；明细过大时降级为摘要以免 OOM）。
    /// </summary>
    /// <param name="result">
    /// 导入 / 同步结果。
    /// </param>
    /// <returns>
    /// JsonResult JSON。
    /// </returns>
    public static string BuildResult(TaktEcnImportResultDto result)
    {
        ArgumentNullException.ThrowIfNull(result);
        // 预防：明细过大时直接写摘要，禁止先完整序列化再等 OOM
        var detailCount = result.HeaderChanges.Count
                          + result.LineReplacements.Count
                          + result.Exclusions.Count;
        if (detailCount > 200)
        {
            return SafeSerialize(new
            {
                target = result.Target,
                headerInserted = result.HeaderInserted,
                headerUpdated = result.HeaderUpdated,
                lineInserted = result.LineInserted,
                lineUpdated = result.LineUpdated,
                lineDeleted = result.LineDeleted,
                lineSkippedNoHeader = result.LineSkippedNoHeader,
                headerInsertedCodes = result.HeaderInsertedCodes,
                headerUpdatedCodes = result.HeaderUpdatedCodes,
                messages = result.Messages,
                messagesText = string.Join('\n', result.Messages),
                headerChangeCount = result.HeaderChanges.Count,
                lineReplacementCount = result.LineReplacements.Count,
                exclusionCount = result.Exclusions.Count,
                truncated = true,
                reason = "明细超过 200 项，已省略以防内存溢出"
            });
        }

        try
        {
            TaktResourceGuard.EnsureFreeMemoryForRows(detailCount, bytesPerRow: 2048);
            return JsonConvert.SerializeObject(new
            {
                target = result.Target,
                headerInserted = result.HeaderInserted,
                headerUpdated = result.HeaderUpdated,
                lineInserted = result.LineInserted,
                lineUpdated = result.LineUpdated,
                lineDeleted = result.LineDeleted,
                lineSkippedNoHeader = result.LineSkippedNoHeader,
                headerInsertedCodes = result.HeaderInsertedCodes,
                headerUpdatedCodes = result.HeaderUpdatedCodes,
                messages = result.Messages,
                messagesText = string.Join('\n', result.Messages),
                headerChanges = result.HeaderChanges,
                lineReplacements = result.LineReplacements,
                exclusions = result.Exclusions
            }, JsonOptions);
        }
        catch (OutOfMemoryException)
        {
            return SafeSerialize(new
            {
                target = result.Target,
                headerInserted = result.HeaderInserted,
                headerUpdated = result.HeaderUpdated,
                lineInserted = result.LineInserted,
                lineUpdated = result.LineUpdated,
                lineDeleted = result.LineDeleted,
                lineSkippedNoHeader = result.LineSkippedNoHeader,
                headerInsertedCodes = result.HeaderInsertedCodes,
                headerUpdatedCodes = result.HeaderUpdatedCodes,
                messages = result.Messages,
                messagesText = string.Join('\n', result.Messages),
                headerChangeCount = result.HeaderChanges.Count,
                lineReplacementCount = result.LineReplacements.Count,
                exclusionCount = result.Exclusions.Count,
                truncated = true,
                reason = "OutOfMemory：明细已省略"
            });
        }
    }

    /// <summary>
    /// 序列化；若内存不足则回落极简 JSON，避免二次撑爆。
    /// </summary>
    private static string SafeSerialize<T>(T payload)
    {
        try
        {
            return JsonConvert.SerializeObject(payload, JsonOptions);
        }
        catch (OutOfMemoryException)
        {
            return "{\"truncated\":true,\"reason\":\"OutOfMemory\"}";
        }
    }

    /// <summary>
    /// 构造失败时的结果 JSON（含已收集到的统计，可空）。
    /// </summary>
    /// <param name="errorMessage">
    /// 异常消息。
    /// </param>
    /// <param name="partial">
    /// 部分结果；失败时尚无结果时传 null。
    /// </param>
    /// <returns>
    /// JsonResult JSON。
    /// </returns>
    public static string BuildFailure(string errorMessage, TaktEcnImportResultDto? partial = null)
    {
        // 失败摘要不序列化 partial，避免内存不足时二次分配失败
        _ = partial;
        return SafeSerialize(new { error = TaktSecretSanitizer.Mask(errorMessage) });
    }

    /// <summary>
    /// 构造失败结果 JSON：异常类型、消息、完整 ToString（含 Inner）。
    /// </summary>
    /// <param name="ex">
    /// 异常。
    /// </param>
    /// <param name="partial">
    /// 部分结果；失败时尚无结果时传 null。
    /// </param>
    /// <returns>
    /// JsonResult JSON。
    /// </returns>
    public static string BuildFailure(Exception ex, TaktEcnImportResultDto? partial = null)
    {
        ArgumentNullException.ThrowIfNull(ex);
        // 失败日志不带 partial 大对象，避免 OOM 后再分配失败
        _ = partial;
        return SafeSerialize(new
        {
            error = TaktSecretSanitizer.Mask(ex.Message),
            exceptionType = ex.GetType().FullName,
            detail = TaktSecretSanitizer.Mask(ex.ToString())
        });
    }

    /// <summary>
    /// 失败 ErrorMsg 字段：完整异常文本（含堆栈与 Inner），已脱敏。
    /// </summary>
    /// <param name="ex">
    /// 异常。
    /// </param>
    /// <returns>
    /// 可落库的错误全文。
    /// </returns>
    public static string FormatErrorMsg(Exception ex)
    {
        ArgumentNullException.ThrowIfNull(ex);
        return TaktSecretSanitizer.Mask(ex.ToString());
    }
}
