// ========================================
// 项目名称：节拍·Takt.EcnTxt
// 命名空间：Takt.Infrastructure
// 文件名称：ITaktOperLogService.cs
// 创建时间：2026-12-14
// 创建人：Takt365(Cursor AI)
// 功能描述：操作日志写入接口（Serilog + Takt_EcnTxt_OperLog）。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

namespace Takt.Services.Interfaces;

/// <summary>
/// 操作日志服务。
/// </summary>
public interface ITaktOperLogService
{
    /// <summary>
    /// 写入操作日志。
    /// </summary>
    /// <param name="operType">操作类型。</param>
    /// <param name="operMethod">操作方法。</param>
    /// <param name="requestParam">入参摘要。</param>
    /// <param name="jsonResult">结果摘要。</param>
    /// <param name="errorMsg">错误消息。</param>
    /// <param name="success">是否成功。</param>
    /// <param name="elapsedMs">耗时毫秒。</param>
    /// <param name="connectionString">可选连接串；为空则仅写 Serilog。</param>
    /// <param name="initDb">落库前是否执行 InitDb。</param>
    /// <param name="exception">失败时的异常；非空则 Serilog 写入完整堆栈。</param>
    void Write(
        string operType,
        string operMethod,
        string requestParam,
        string jsonResult,
        string errorMsg,
        bool success,
        int elapsedMs,
        string? connectionString = null,
        bool initDb = true,
        Exception? exception = null);
}
