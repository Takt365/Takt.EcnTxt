// ========================================
// 项目名称：节拍·Takt.EcnTxt
// 命名空间：Takt.Infrastructure
// 文件名称：TaktSerilogBootstrap.cs
// 创建时间：2026-12-14
// 创建人：Takt365(Cursor AI)
// 功能描述：初始化 Serilog（Console + File）。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Microsoft.Extensions.Configuration;
using Serilog;

namespace Takt.Infrastructure.Logging;

/// <summary>
/// Serilog 启动器。
/// </summary>
/// <remarks>
/// 本层不依赖 Services，避免 Infrastructure ↔ Services 循环引用。
/// </remarks>
public static class TaktSerilogBootstrap
{
    /// <summary>
    /// 根据配置初始化全局日志。
    /// </summary>
    public static void Initialize(IConfiguration configuration)
    {
        var logsDir = Path.Combine(AppContext.BaseDirectory, "logs");
        Directory.CreateDirectory(logsDir);

        Log.Logger = new LoggerConfiguration()
            .ReadFrom.Configuration(configuration)
            .Enrich.FromLogContext()
            .WriteTo.Console(
                outputTemplate: "[{Timestamp:yyyy-MM-dd HH:mm:ss.fff} {Level:u3}] {Message:lj}{NewLine}{Exception}")
            .WriteTo.File(
                path: Path.Combine(logsDir, "takt-ecntxt-.log"),
                rollingInterval: RollingInterval.Day,
                retainedFileCountLimit: 30,
                shared: true,
                outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} [{Level:u3}] {Message:lj}{NewLine}{Exception}")
            .CreateLogger();

        Log.Information(
            "Serilog 已启动 | Machine={Machine} | User={User}",
            Environment.MachineName,
            Environment.UserName);
    }

    /// <summary>
    /// 关闭日志。
    /// </summary>
    public static void Close() => Log.CloseAndFlush();
}
