// ========================================
// 项目名称：节拍·Takt.EcnTxt
// 命名空间：Takt.Wpf
// 文件名称：TaktApp.xaml.cs
// 创建时间：2026-12-15
// 创建人：Takt365(Cursor AI)
// 功能描述：应用入口：登录 → 主窗。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Xaml;
using Takt.Infrastructure.DependencyInjection;
using Takt.Infrastructure.Logging;
using Takt.Models.Options;
using Takt.Services.DependencyInjection;
using Takt.Wpf.Composition;
using Takt.Wpf.Helpers;
using Takt.Wpf.Services;
using Takt.Wpf.Views;

namespace Takt.Wpf;

/// <summary>
/// 应用程序入口。
/// </summary>
public partial class TaktApp : Application
{
    private ServiceProvider? _services;
    private TaktLoginWindow? _loginWindow;
    private TaktMainWindow? _mainWindow;

    /// <summary>
    /// 全局配置。
    /// </summary>
    public static IConfiguration Configuration { get; private set; } = null!;

    /// <summary>
    /// DI 根。
    /// </summary>
    public static IServiceProvider Services { get; private set; } = null!;

    /// <summary>
    /// 构造函数。
    /// </summary>
    public TaktApp()
    {
        TaktThemeHelper.Initialize();
        TaktThemeHelper.ApplyApplicationThemeBeforeInit();
        InitializeComponent();
        UnhandledException += OnUnhandledException;
    }

    private void OnUnhandledException(object sender, Microsoft.UI.Xaml.UnhandledExceptionEventArgs e)
    {
        if (!TaktMemoryGuard.IsResourceExhausted(e.Exception))
            return;

        e.Handled = true;
        try
        {
            TaktMemoryGuard.ReleasePressure();
            var status = TaktMemoryGuard.IsStackExhausted(e.Exception) ? "堆栈耗尽" : "内存不足";
            _services?.GetService<ITaktAppStatusService>()?.Set(status, e.Exception.Message);
            Serilog.Log.Error(e.Exception, "未捕获资源耗尽：{Status}", status);
        }
        catch (Exception ex)
        {
            Serilog.Log.Warning(ex, "处理未捕获资源耗尽时二次失败");
        }
    }

    /// <summary>
    /// 启动。
    /// </summary>
    protected override void OnLaunched(LaunchActivatedEventArgs args)
    {
        TaktDocsScreenshotMode.Initialize();
        TaktThemeHelper.Initialize();

        Configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .Build();

        TaktSerilogBootstrap.Initialize(Configuration);

        var dbOptions = new TaktDbOptions();
        Configuration.GetSection(TaktDbOptions.SectionName).Bind(dbOptions);

        var importOptions = new TaktImportOptions();
        Configuration.GetSection(TaktImportOptions.SectionName).Bind(importOptions);
        if (importOptions.MaxFileBytes <= 0)
            importOptions.MaxFileBytes = 512L * 1024 * 1024;
        if (importOptions.MaxTotalFileBytes <= 0)
            importOptions.MaxTotalFileBytes = 768L * 1024 * 1024;
        if (importOptions.MaxHeaderRows < 1)
            importOptions.MaxHeaderRows = 100;
        if (importOptions.MaxLineRows < 1)
            importOptions.MaxLineRows = 1_000_000;
        if (importOptions.MaxOperLogDetailItems < 1)
            importOptions.MaxOperLogDetailItems = 200;
        if (importOptions.LineWriteBatchSize < 100)
            importOptions.LineWriteBatchSize = 5_000;
        if (importOptions.LineDetailLogMaxRows < 0)
            importOptions.LineDetailLogMaxRows = 100;
        if (importOptions.MaxUiPreviewLines < 1)
            importOptions.MaxUiPreviewLines = 2_000;
        if (importOptions.MaxQueryTake < 1)
            importOptions.MaxQueryTake = 500;

        var services = new ServiceCollection();
        services.AddSingleton(Configuration);
        services.AddSingleton(dbOptions);
        services.AddSingleton(importOptions);
        services.AddTaktInfrastructure();
        services.AddTaktServices();
        services.AddTaktWpf();
        _services = services.BuildServiceProvider();
        Services = _services;

        _loginWindow = _services.GetRequiredService<TaktLoginWindow>();
        _loginWindow.LoginCompleted += OnLoginCompleted;
        _loginWindow.Activate();
    }

    private void OnLoginCompleted(bool success)
    {
        if (_loginWindow is not null)
            _loginWindow.LoginCompleted -= OnLoginCompleted;

        if (!success || _services is null)
        {
            TaktWindowCloseHelper.TryClose(_loginWindow);
            _loginWindow = null;
            ExitApp();
            return;
        }

        _mainWindow = _services.GetRequiredService<TaktMainWindow>();
        _mainWindow.Closed += OnMainWindowClosed;
        _mainWindow.Activate();

        TaktWindowCloseHelper.TryClose(_loginWindow);
        _loginWindow = null;
    }

    private void OnMainWindowClosed(object sender, WindowEventArgs args)
    {
        if (_mainWindow is not null)
            _mainWindow.Closed -= OnMainWindowClosed;
        _mainWindow = null;
        ExitApp();
    }

    private void ExitApp()
    {
        _services?.Dispose();
        TaktSerilogBootstrap.Close();
        Current.Exit();
    }
}
