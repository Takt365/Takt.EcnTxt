// ========================================
// 项目名称：节拍·Takt.EcnTxt
// 命名空间：Takt.Ec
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
using Takt.Infrastructure.Config;
using Takt.Infrastructure.DependencyInjection;
using Takt.Infrastructure.Logging;
using Takt.Infrastructure.Security;
using Takt.Models.Helpers;
using Takt.Models.Options;
using Takt.Models.Security;
using Takt.Models.Repositories;
using Takt.Services.DependencyInjection;
using Takt.Services.Interfaces.Auth;
using Takt.Services.Interfaces.Biz;
using Takt.Ec.Composition;
using Takt.Ec.Services;
using Takt.Ec.ViewModels;
using Takt.Ec.Views;
using Takt.Services.Implementations.Auth;
using Takt.Ec.Localization;

namespace Takt.Ec;

/// <summary>
/// 应用程序入口。
/// </summary>
public partial class TaktApp : Application
{
    private ServiceProvider? _services;
    private TaktLoginWindow? _loginWindow;
    private TaktMainWindow? _mainWindow;
    private string? _startupError;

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
        TaktExceptionGuard.RegisterDomainHandlers();
    }

    /// <summary>
    /// 处理界面未捕获异常。
    /// </summary>
    /// <param name="sender">
    /// 事件源。
    /// </param>
    /// <param name="e">
    /// 异常参数。
    /// </param>
    /// <remarks>
    /// 记录日志后标记 Handled=true，进程继续运行。
    /// </remarks>
    private void OnUnhandledException(object sender, Microsoft.UI.Xaml.UnhandledExceptionEventArgs e)
        => TaktExceptionGuard.HandleUi(e);

    /// <summary>
    /// 启动登录窗并绑定配置。
    /// </summary>
    /// <param name="args">
    /// 启动参数。
    /// </param>
    protected override async void OnLaunched(LaunchActivatedEventArgs args)
    {
        try
        {
        TaktDocsScreenshotMode.Initialize();
        TaktThemeHelper.Initialize();

        Configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .Build();

        var securityOptions = new TaktSecurityOptions();
        Configuration.GetSection(TaktSecurityOptions.SectionName).Bind(securityOptions);
        TaktSecurityRuntime.Apply(securityOptions);
        TaktConfigGuard.EnsureSafePairs(Configuration.AsEnumerable());

        TaktSerilogBootstrap.Initialize(Configuration);

        var dbOptions = new TaktDbOptions();
        Configuration.GetSection(TaktDbOptions.SectionName).Bind(dbOptions);
        var startupSecrets = await ResolveStartupPasswordsAsync(
            dbOptions.DbType,
            TaktDbOptions.RequireConnectionString(
                dbOptions.DbType,
                Configuration.GetConnectionString(TaktDbOptions.GetConnectionName(dbOptions.DbType))));
        if (startupSecrets.Rebound)
        {
            Serilog.Log.Information("启动密码已按当前 Windows 用户重新加密，等待重新打开程序");
            await TaktStartupDialogHelper.ShowInfoAsync(
                "ui.text.dialoginfo.title",
                "ui.text.dialogpasswordsverified.success",
                "ui.text.dialogreopenprogram.message");
            ExitApp();
            return;
        }

        dbOptions.ConnectionString = startupSecrets.ConnectionString;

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
        services.AddSingleton(securityOptions);
        services.AddTaktInfrastructure();
        services.AddTaktServices();
        services.AddTaktEc();
        _services = services.BuildServiceProvider();
        Services = _services;
        var translation = _services.GetRequiredService<Takt.Services.Interfaces.Auth.ITaktEcnTxtTranslationService>();
        var culture = _services.GetRequiredService<Takt.Services.Interfaces.Auth.ITaktEcnTxtCultureService>();
        Serilog.Log.Information("开始读取本机信息");
        var host = _services.GetRequiredService<Takt.Services.Interfaces.Auth.ITaktHostInfoService>().GetCurrent();
        Serilog.Log.Information("本机信息读取完成 Machine={Machine}", host.MachineName);
        culture.PrepareLocalCatalog(host.OsUiCulture);
        translation.PrepareLocalCatalog();
        TaktLocalizer.Bind(translation, culture);
        TaktCultureDictionary.Attach(translation, culture);
        TaktExceptionGuard.BindStatus(_services.GetService<ITaktAppStatusService>());

        if (!InitializeDatabase())
        {
            await TaktStartupDialogHelper.ShowErrorAsync(
                "ui.text.databaseinitializationfailed.error",
                TaktStringHelper.IsNullOrWhiteSpace(_startupError) ? "ui.text.databaseinitializationfailed.error" : _startupError);
            ExitApp();
            return;
        }

        _loginWindow = _services.GetRequiredService<TaktLoginWindow>();
        _loginWindow.LoginCompleted += OnLoginCompleted;
        _loginWindow.Activate();
        Serilog.Log.Information("登录界面已打开");
        }
        catch (Exception ex)
        {
            try
            {
                Serilog.Log.Error(ex, "启动失败");
            }
            catch
            {
            }

            await TaktStartupDialogHelper.ShowErrorAsync("ui.text.startupfailed.error", ex.Message);
            ExitApp();
        }
    }

    /// <summary>
    /// 解密当前数据库连接串。当前用户解不开时，在对话框中输入后再重新加密。
    /// </summary>
    /// <param name="dbType">
    /// 当前数据库类型。
    /// </param>
    /// <param name="configured">
    /// 配置中的连接串，Password 为 DPAPI 密文。
    /// </param>
    /// <returns>
    /// ConnectionString 为 Password 已替换成明文的连接串。Rebound 为 true 表示本次已重新加密，调用方应提示成功并退出，等待重新打开程序。
    /// </returns>
    private static async Task<(string ConnectionString, bool Rebound)> ResolveStartupPasswordsAsync(SqlSugar.DbType dbType, string configured)
    {
        try
        {
            return (TaktDbConnectionSecret.UnprotectPassword(configured), false);
        }
        catch (InvalidOperationException ex) when (TaktDbConnectionSecret.IsCurrentUserDecryptFailure(ex))
        {
            var entered = await TaktStartupDialogHelper.PromptSecretsAsync(
            [
                new TaktStartupSecretField
                {
                    Id = "database",
                    LabelKey = "ui.text.databasepassword.label",
                    PlaceholderKey = "ui.text.databasepassword.placeholder",
                    HintKey = "ui.text.databasepassword.hint",
                    RequiredKey = "ui.text.databasepassword.required"
                }
            ]);
            if (entered is null)
                throw new InvalidOperationException("ui.text.bindlocalpasswordscancelled.error");

            var protectedText = TaktDbConnectionSecret.ProtectPassword(configured, entered["database"]);
            TaktAppSettingsConfig.SaveConnectionString(TaktDbOptions.GetConnectionName(dbType), protectedText);
            return (TaktDbConnectionSecret.UnprotectPassword(protectedText), true);
        }
    }

    /// <summary>
    /// 在登录界面打开前验证数据库上下文，并按需建库建表、写入种子。
    /// </summary>
    /// <returns>
    /// 验证与初始化成功为 true；失败为 false。
    /// </returns>
    /// <remarks>
    /// 成功与失败都写日志。失败弹出消息框，不打开登录窗。
    /// 后续业务一律使用本进程已创建的 <see cref="ITaktDbContext"/>。
    /// </remarks>
    private bool InitializeDatabase()
    {
        if (_services is null)
            return false;

        var watch = System.Diagnostics.Stopwatch.StartNew();
        try
        {
            var dbOptions = _services.GetRequiredService<TaktDbOptions>();
            var db = _services.GetRequiredService<ITaktDbContext>();
            Serilog.Log.Information("开始验证数据库上下文");
            if (TaktStringHelper.IsNullOrWhiteSpace(db.ConnectionString))
                throw new InvalidOperationException("ui.text.thedatabaseconnectionstringcannotbeempty.required");

            var parsed = TaktConnectionSettings.FromConnectionString(db.ConnectionString);
            Serilog.Log.Information(
                "数据库信息 Server={Server} Database={Database} DbType={DbType} InitDb={InitDb} SeedData={SeedData}",
                parsed.Server,
                parsed.Database,
                dbOptions.DbType,
                dbOptions.InitDb,
                dbOptions.SeedData);

            Serilog.Log.Information("开始验证数据库连接");
            if (!db.TestConnection())
                throw new InvalidOperationException("ui.text.databaseconnectionfailed.error");
            Serilog.Log.Information("数据库连接验证成功 Server={Server} Database={Database}", parsed.Server, parsed.Database);

            Serilog.Log.Information("开始建库建表 InitDb={InitDb} SeedData={SeedData}", dbOptions.InitDb, dbOptions.SeedData);
            var init = db.InitDb(dbOptions.InitDb);
            Serilog.Log.Information("建库建表完成 Result={Result}", init);
            var seed = _services.GetRequiredService<ITaktSeedService>();
            seed.Apply(string.Empty);
            Serilog.Log.Information("数据库初始化完成 ElapsedMs={ElapsedMs}", watch.ElapsedMilliseconds);
            _services.GetRequiredService<Takt.Services.Interfaces.Auth.ITaktLogMaintenanceService>().Start();
            return true;
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "数据库初始化失败 ElapsedMs={ElapsedMs}", watch.ElapsedMilliseconds);
            _startupError = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// 登录完成后打开主窗。
    /// </summary>
    /// <param name="success">
    /// 登录是否成功。
    /// </param>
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

        TaktCultureDictionary.Apply();
        _mainWindow = _services.GetRequiredService<TaktMainWindow>();
        _mainWindow.Closed += OnMainWindowClosed;
        _mainWindow.Activate();

        TaktWindowCloseHelper.TryClose(_loginWindow);
        _loginWindow = null;
    }

    /// <summary>
    /// 主窗关闭后退出应用。
    /// </summary>
    /// <param name="sender">
    /// 事件源。
    /// </param>
    /// <param name="args">
    /// 关闭参数。
    /// </param>
    private void OnMainWindowClosed(object sender, WindowEventArgs args)
    {
        if (_mainWindow is not null)
            _mainWindow.Closed -= OnMainWindowClosed;
        _mainWindow = null;
        ExitApp();
    }

    /// <summary>
    /// 释放服务并退出。
    /// </summary>
    private void ExitApp()
    {
        _services?.Dispose();
        TaktSerilogBootstrap.Close();
        Current.Exit();
    }
}
