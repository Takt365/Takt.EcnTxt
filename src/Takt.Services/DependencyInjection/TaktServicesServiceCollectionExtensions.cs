// ========================================
// 项目名称：节拍·Takt.EcnTxt
// 命名空间：Takt.Services.DependencyInjection
// 文件名称：TaktServicesServiceCollectionExtensions.cs
// 创建时间：2026-12-15
// 创建人：Takt365(Cursor AI)
// 功能描述：Services 层 Microsoft.Extensions.DependencyInjection 注册。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Microsoft.Extensions.DependencyInjection;
using Takt.Services.Interfaces;

namespace Takt.Services.DependencyInjection;

/// <summary>
/// 业务服务注册扩展。
/// </summary>
public static class TaktServicesServiceCollectionExtensions
{
    /// <summary>
    /// 注册本机信息、操作日志、TXT 解析、导入、同步与预览/排除 Excel 导出等业务单例。
    /// </summary>
    /// <param name="services">服务集合。</param>
    /// <returns>同一 <paramref name="services"/>，便于链式调用。</returns>
    public static IServiceCollection AddTaktServices(this IServiceCollection services)
    {
        services.AddSingleton<ITaktHostInfoService, TaktHostInfoService>();
        services.AddSingleton<ITaktOperLogService, TaktOperLogService>();
        services.AddSingleton<ITaktEcnFileService, TaktEcnFileService>();
        services.AddSingleton<ITaktEcnImportService, TaktEcnImportService>();
        services.AddSingleton<ITaktEcnSapSyncService, TaktEcnSapSyncService>();
        services.AddSingleton<ITaktEcnExclusionExcelService, TaktEcnExclusionExcelService>();
        return services;
    }
}
