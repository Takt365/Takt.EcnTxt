// ========================================
// 项目名称：节拍·Takt.EcnTxt
// 命名空间：Takt.Wpf.ViewModels
// 文件名称：TaktDbConnectionViewModel.cs
// 创建时间：2026-12-15
// 创建人：Takt365(Cursor AI)
// 功能描述：只读数据库会话：连接串来自 ConnectionStrings:Default；提供测试连接。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Diagnostics;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.Configuration;
using Takt.Infrastructure.Db;
using Takt.Models.Dtos;
using Takt.Models.Options;
using Takt.Models.Security;
using Takt.Services.Interfaces;
using Takt.Wpf.Helpers;
using Takt.Wpf.Services;

namespace Takt.Wpf.ViewModels;

/// <summary>
/// 数据库会话（连接串/InitDb 只读自配置；可测试连通性）。
/// </summary>
/// <remarks>
/// 连接串唯一来源：<c>ConnectionStrings:Default</c>。
/// 行为开关：<c>Database:InitDb</c>（测试连接不执行 InitDb）。
/// </remarks>
public partial class TaktDbConnectionViewModel : ObservableObject
{
    private readonly string _connectionString;
    private readonly TaktDbOptions _dbOptions;
    private readonly TaktConnectionSettings _parsed;
    private readonly ITaktOperLogService _operLogService;
    private readonly ITaktAppStatusService _appStatus;
    private readonly ITaktDialogService _dialogs;

    /// <summary>
    /// 服务器（自连接串解析，仅供提示文案）。
    /// </summary>
    public string Server => _parsed.Server;

    /// <summary>
    /// 数据库（自连接串解析，仅供提示文案）。
    /// </summary>
    public string Database => _parsed.Database;

    /// <summary>
    /// 是否执行 InitDb（<c>Database:InitDb</c>）。
    /// </summary>
    public bool InitDb => _dbOptions.InitDb;

    /// <summary>
    /// 由 InitDb 推导的工作模式（仅展示文案）。
    /// </summary>
    public TaktDbWorkMode WorkMode => TaktDbWorkModeHelper.FromOptions(InitDb);

    /// <summary>
    /// 测试连接忙碌。
    /// </summary>
    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(TestConnectionCommand))]
    public partial bool IsBusy { get; set; }

    /// <summary>
    /// 构造函数。
    /// </summary>
    /// <param name="configuration">应用配置。</param>
    /// <param name="dbOptions"><c>Database</c> 节。</param>
    /// <param name="operLogService">操作日志。</param>
    /// <param name="appStatus">状态栏。</param>
    /// <param name="dialogs">对话框。</param>
    public TaktDbConnectionViewModel(
        IConfiguration configuration,
        TaktDbOptions dbOptions,
        ITaktOperLogService operLogService,
        ITaktAppStatusService appStatus,
        ITaktDialogService dialogs)
    {
        ArgumentNullException.ThrowIfNull(configuration);
        _dbOptions = dbOptions ?? throw new ArgumentNullException(nameof(dbOptions));
        _operLogService = operLogService ?? throw new ArgumentNullException(nameof(operLogService));
        _appStatus = appStatus ?? throw new ArgumentNullException(nameof(appStatus));
        _dialogs = dialogs ?? throw new ArgumentNullException(nameof(dialogs));

        var raw = configuration.GetConnectionString(TaktDbOptions.DefaultConnectionName);
        if (string.IsNullOrWhiteSpace(raw))
        {
            throw new InvalidOperationException(
                $"缺少连接串配置 ConnectionStrings:{TaktDbOptions.DefaultConnectionName}。");
        }

        _connectionString = raw.Trim();
        _parsed = TaktConnectionSettings.FromConnectionString(_connectionString);
    }

    /// <summary>
    /// 返回 <c>ConnectionStrings:Default</c> 原文。
    /// </summary>
    public string BuildConnectionString() => _connectionString;

    /// <summary>
    /// 脱敏连接串摘要（密码替换为 ***）。
    /// </summary>
    public string MaskedConnectionString() => TaktSecretSanitizer.Mask(_connectionString);

    /// <summary>
    /// 测试 <c>ConnectionStrings:Default</c> 连通性（不执行 InitDb）。
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanTest))]
    private async Task TestConnectionAsync()
    {
        var sw = Stopwatch.StartNew();
        try
        {
            IsBusy = true;
            _appStatus.Set("正在连接", $"正在连接：{Server} / {Database}");

            using var db = new TaktDbContext(_connectionString);
            if (!db.TestConnection())
                throw new InvalidOperationException("数据库连接失败。");

            sw.Stop();
            var modeName = TaktDbWorkModeHelper.GetDisplayName(WorkMode);
            var body = TaktDialogMessage.ConnectionSuccess(
                "连接成功",
                Server,
                Database,
                modeName,
                "仅测试连通性，未执行 InitDb");
            _operLogService.Write(
                "connect",
                nameof(TestConnectionAsync),
                MaskedConnectionString(),
                body,
                string.Empty,
                true,
                (int)sw.ElapsedMilliseconds,
                _connectionString,
                InitDb);
            _appStatus.Set("连接成功", body);
            await _dialogs.ShowInfoAsync("连接结果", body);
        }
        catch (Exception ex)
        {
            sw.Stop();
            _operLogService.Write(
                "connect",
                nameof(TestConnectionAsync),
                MaskedConnectionString(),
                TaktEcnOperLogPayload.BuildFailure(ex),
                TaktEcnOperLogPayload.FormatErrorMsg(ex),
                false,
                (int)sw.ElapsedMilliseconds,
                _connectionString,
                InitDb,
                ex);
            _appStatus.Set("连接失败", "连接失败：" + ex.Message);
            await _dialogs.ShowErrorAsync("连接失败", ex.Message);
        }
        finally
        {
            IsBusy = false;
        }
    }

    private bool CanTest() => !IsBusy;
}
