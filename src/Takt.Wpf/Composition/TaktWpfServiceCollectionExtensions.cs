// ========================================
// 项目名称：节拍·Takt.EcnTxt
// 命名空间：Takt.Wpf.Composition
// 文件名称：TaktWpfServiceCollectionExtensions.cs
// 创建时间：2026-12-15
// 创建人：Takt365(Cursor AI)
// 功能描述：WinUI 层 MS.DI 注册。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Microsoft.Extensions.DependencyInjection;
using Takt.Wpf.Services;
using Takt.Wpf.ViewModels;
using Takt.Wpf.Views;

namespace Takt.Wpf.Composition;

/// <summary>
/// WinUI 服务注册扩展。
/// </summary>
public static class TaktWpfServiceCollectionExtensions
{
    /// <summary>
    /// 注册状态栏、对话框、只读数据库会话与各页 ViewModel、窗口。
    /// </summary>
    /// <param name="services">
    /// 服务集合。
    /// </param>
    /// <returns>
    /// 同一 <paramref name="services"/>。
    /// </returns>
    public static IServiceCollection AddTaktWpf(this IServiceCollection services)
    {
        services.AddSingleton<ITaktAppStatusService, TaktAppStatusService>();
        services.AddSingleton<ITaktDialogService, TaktDialogService>();
        services.AddSingleton<TaktDbConnectionViewModel>();
        services.AddTransient<TaktLoginViewModel>();
        services.AddTransient<TaktLoginWindow>();
        services.AddSingleton<TaktEcnImportViewModel>();
        services.AddSingleton<TaktEcnQueryViewModel>();
        services.AddSingleton<TaktPermViewModel>();
        services.AddSingleton<TaktLanguageManageViewModel>();
        services.AddSingleton<TaktTranslationManageViewModel>();
        services.AddSingleton<TaktSystemLogViewModel>();
        services.AddSingleton<TaktMainViewModel>();
        services.AddTransient<TaktMainWindow>();
        return services;
    }
}
