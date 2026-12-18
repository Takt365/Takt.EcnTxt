// ========================================
// 项目名称：节拍·Takt.EcnTxt
// 命名空间：Takt.Wpf.ViewModels
// 文件名称：TaktLoginViewModel.cs
// 创建时间：2026-12-15
// 创建人：Takt365(Cursor AI)
// 功能描述：启动登录：CreatedBy 用户名、本机信息、登录日志。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Diagnostics;
using System.Text.Encodings.Web;
using System.Text.Json;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Serilog;
using Takt.Models.Dtos;
using Takt.Services.Interfaces;
using Takt.Wpf.Helpers;
using Takt.Wpf.Services;

namespace Takt.Wpf.ViewModels;

/// <summary>
/// 启动登录 ViewModel。
/// </summary>
public partial class TaktLoginViewModel : ObservableObject
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    private readonly ITaktOperLogService _operLogService;
    private readonly ITaktDialogService _dialogs;
    private readonly TaktDbConnectionViewModel _connection;
    private readonly string _realUserDisplayName;
    private readonly Stopwatch _sessionWatch = Stopwatch.StartNew();
    private bool _loginLogged;

    /// <summary>
    /// 请求关闭登录窗。
    /// </summary>
    public event Action<bool>? CloseRequested;

    /// <summary>
    /// 请求弹出计算机信息。
    /// </summary>
    public event Action? ShowHostInfoRequested;

    /// <summary>界面显示用；文档截图模式下为 ***.</summary>
    public string UserDisplayName { get; }
    public string MachineName { get; }
    public string HostName { get; }
    public string LocalIpv4Addresses { get; }
    public string SystemInfo { get; }
    public string OsLanguage { get; }
    public string CpuName { get; }
    public string CpuId { get; }
    public string Architecture { get; }
    public string FrameworkDescription { get; }
    public string CapturedAtText { get; }

    /// <summary>
    /// 构造函数。
    /// </summary>
    public TaktLoginViewModel(
        ITaktHostInfoService hostInfoService,
        ITaktOperLogService operLogService,
        ITaktDialogService dialogs,
        TaktDbConnectionViewModel connection)
    {
        _operLogService = operLogService;
        _dialogs = dialogs;
        _connection = connection;

        var host = hostInfoService.GetCurrent();
        _realUserDisplayName = DisplayOrDash(host.UserDisplayName);
        UserDisplayName = TaktDocsScreenshotMode.Enabled
            ? TaktDocsScreenshotMode.MaskUser
            : _realUserDisplayName;
        MachineName = DisplayOrDash(host.MachineName);
        HostName = DisplayOrDash(host.HostName);
        LocalIpv4Addresses = DisplayOrDash(host.LocalIpv4Addresses);
        SystemInfo = DisplayOrDash(host.SystemInfo);
        OsLanguage = string.IsNullOrWhiteSpace(host.OsUiLanguageDisplayName)
            ? DisplayOrDash(host.OsUiLanguage)
            : $"{host.OsUiLanguageDisplayName} ({host.OsUiLanguage})";
        CpuName = DisplayOrDash(host.CpuName);
        CpuId = DisplayOrDash(host.CpuId);
        Architecture = $"{DisplayOrDash(host.OsArchitecture)} / 进程 {DisplayOrDash(host.ProcessArchitecture)}";
        FrameworkDescription = DisplayOrDash(host.FrameworkDescription);
        CapturedAtText = host.CapturedAt.ToString("yyyy-MM-dd HH:mm:ss");
    }

    [RelayCommand]
    private void ShowHostInfo() => ShowHostInfoRequested?.Invoke();

    [RelayCommand]
    private async Task LoginAsync()
    {
        if (IsUnknownUser())
        {
            WriteLoginLog(
                success: false,
                operMethod: "Login",
                jsonResult: """{"outcome":"failed","reason":"unknownUser"}""",
                errorMsg: "无法识别当前用户（CreatedBy / 域\\用户为空）。",
                markClosed: false);
            await _dialogs.ShowErrorAsync("登录失败", "无法识别当前用户，不能登录。");
            return;
        }

        try
        {
            WriteLoginLog(
                success: true,
                operMethod: "Login",
                jsonResult: """{"outcome":"success","message":"登录成功"}""",
                errorMsg: string.Empty);
            CloseRequested?.Invoke(true);
        }
        catch (Exception ex)
        {
            WriteLoginLog(
                success: false,
                operMethod: "Login",
                jsonResult: TaktEcnOperLogPayload.BuildFailure(ex),
                errorMsg: TaktEcnOperLogPayload.FormatErrorMsg(ex),
                exception: ex);
            await _dialogs.ShowErrorAsync("登录失败", ex.Message);
            CloseRequested?.Invoke(false);
        }
    }

    [RelayCommand]
    private void Cancel()
    {
        WriteLoginLog(
            success: false,
            operMethod: nameof(Cancel),
            jsonResult: """{"outcome":"failed","reason":"cancelled"}""",
            errorMsg: "用户取消登录。");
        CloseRequested?.Invoke(false);
    }

    /// <summary>
    /// 关窗且未记日志时记失败。
    /// </summary>
    public void EnsureFailureLoggedOnAbort()
    {
        if (_loginLogged)
            return;

        WriteLoginLog(
            success: false,
            operMethod: "Abort",
            jsonResult: """{"outcome":"failed","reason":"windowClosed"}""",
            errorMsg: "关闭登录窗，未完成登录。");
    }

    private void WriteLoginLog(
        bool success,
        string operMethod,
        string jsonResult,
        string errorMsg,
        Exception? exception = null,
        bool markClosed = true)
    {
        if (markClosed && _loginLogged)
            return;
        if (markClosed)
            _loginLogged = true;

        string? connectionString = null;
        try
        {
            connectionString = _connection.BuildConnectionString();
        }
        catch (Exception ex)
        {
            Log.Debug(ex, "登录操作日志：构建连接串失败，将不附带连接串");
        }

        _operLogService.Write(
            "login",
            operMethod,
            BuildRequestParam(),
            jsonResult,
            errorMsg,
            success,
            (int)_sessionWatch.ElapsedMilliseconds,
            connectionString,
            _connection.InitDb,
            exception);
    }

    private string BuildRequestParam()
        => JsonSerializer.Serialize(new
        {
            userDisplayName = UserDisplayName,
            machineName = MachineName,
            hostName = HostName,
            localIpv4Addresses = LocalIpv4Addresses,
            systemInfo = SystemInfo,
            osLanguage = OsLanguage,
            cpuName = CpuName,
            cpuId = CpuId,
            architecture = Architecture,
            frameworkDescription = FrameworkDescription,
            capturedAt = CapturedAtText,
            connection = SafeMaskedConnection()
        }, JsonOptions);

    /// <summary>
    /// 脱敏连接串；失败时返回空串并记 Debug 日志（不阻断登录请求参数序列化）。
    /// </summary>
    /// <returns>脱敏连接串；失败为空串。</returns>
    private string SafeMaskedConnection()
    {
        try
        {
            return _connection.MaskedConnectionString();
        }
        catch (Exception ex)
        {
            Log.Debug(ex, "登录请求参数：脱敏连接串失败");
            return string.Empty;
        }
    }

    private bool IsUnknownUser()
        => string.IsNullOrWhiteSpace(_realUserDisplayName) || _realUserDisplayName == "-";

    private static string DisplayOrDash(string? value)
        => string.IsNullOrWhiteSpace(value) ? "-" : value.Trim();
}
