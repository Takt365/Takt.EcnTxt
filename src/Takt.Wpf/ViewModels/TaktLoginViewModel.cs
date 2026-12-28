// ========================================
// 项目名称：节拍·Takt.EcnTxt
// 命名空间：Takt.Wpf.ViewModels
// 文件名称：TaktLoginViewModel.cs
// 创建时间：2026-12-15
// 创建人：Takt365(Cursor AI)
// 功能描述：启动登录：CreatedBy 用户编码、本机信息、登录日志。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Diagnostics;
using System.Globalization;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Serilog;
using Takt.Models.Common;
using Takt.Models.Options;
using Takt.Models.Security;
using Takt.Services.Interfaces.Auth;
using Takt.Services.Interfaces.Biz;
using Takt.Wpf.Services;
using Takt.Wpf.Localization;
using Takt.Models.Helpers;

namespace Takt.Wpf.ViewModels;

/// <summary>
/// 启动登录 ViewModel。
/// </summary>
public partial class TaktLoginViewModel : ObservableObject
{
    private static readonly JsonSerializerSettings JsonOptions = new()
    {
        Formatting = Newtonsoft.Json.Formatting.Indented,
        ContractResolver = new CamelCasePropertyNamesContractResolver(),
        StringEscapeHandling = StringEscapeHandling.Default
    };

    private readonly ITaktEcnTxtOperLogService _operLogService;
    private readonly ITaktDialogService _dialogs;
    private readonly TaktDbConnectionViewModel _connection;
    private readonly ITaktRbacService _rbac;
    private readonly ITaktEcnTxtLanguageService _language;
    private readonly ITaktEcnTxtTranslationService _translation;
    private readonly string _osUiLanguageCode;
    private readonly string _realUserDisplayName;
    private readonly Stopwatch _sessionWatch = Stopwatch.StartNew();
    private bool _loginLogged;
    private bool _rememberReady;

    /// <summary>
    /// 请求关闭登录窗。
    /// </summary>
    public event Action<bool>? CloseRequested;

    /// <summary>
    /// 请求弹出计算机信息。
    /// </summary>
    public event Action? ShowHostInfoRequested;

    /// <summary>
    /// 登录用户编码。
    /// </summary>
    [ObservableProperty]
    public partial string UserName { get; set; } = string.Empty;

    /// <summary>
    /// 是否记住登录用户。
    /// </summary>
    /// <remarks>
    /// true=下次启动回填应用用户编码。变更后立即写入本地配置。
    /// </remarks>
    [ObservableProperty]
    public partial bool RememberLoginUser { get; set; }

    /// <summary>
    /// 是否正在登录。
    /// </summary>
    /// <remarks>
    /// true=登录过程进行中，登录窗显示加载遮罩。
    /// </remarks>
    [ObservableProperty]
    public partial bool IsBusy { get; set; }

    /// <summary>
    /// 登录过程中的前置资源加载进度。
    /// </summary>
    /// <remarks>
    /// 按验证用户、角色、权限、语言、翻译、主题的顺序更新。
    /// </remarks>
    [ObservableProperty]
    public partial string LoginProgressText { get; set; } = string.Empty;

    /// <summary>
    /// 系统用户；只读，来自 Windows 当前登录用户。
    /// </summary>
    public string SystemUserName { get; }

    /// <summary>
    /// 界面显示用应用用户编码；未登录前为空。
    /// </summary>
    public string UserDisplayName { get; private set; } = string.Empty;
    public string MachineName { get; }
    public string HostName { get; }
    public string LocalIpv4Addresses { get; }
    public string SystemInfo { get; }
    public string OsLanguage { get; }
    public string CpuName { get; }
    public string CpuId { get; }

    /// <summary>
    /// CPU 颗数。
    /// </summary>
    public string CpuPackageCount { get; }

    /// <summary>
    /// 物理核心数。
    /// </summary>
    public string CpuCoreCount { get; }

    /// <summary>
    /// 逻辑处理器数。
    /// </summary>
    public string CpuLogicalCount { get; }
    public string Architecture { get; }
    public string FrameworkDescription { get; }
    public string CapturedAtText { get; }

    /// <summary>
    /// 构造函数。
    /// </summary>
    /// <param name="hostInfoService">
    /// 本机信息。
    /// </param>
    /// <param name="operLogService">
    /// 操作日志。
    /// </param>
    /// <param name="dialogs">
    /// 对话框。
    /// </param>
    /// <param name="connection">
    /// 数据库连接。
    /// </param>
    /// <param name="rbac">
    /// 权限服务。
    /// </param>
    /// <param name="language">
    /// 语言服务。
    /// </param>
    /// <param name="translation">
    /// 翻译服务。
    /// </param>
    public TaktLoginViewModel(
        ITaktHostInfoService hostInfoService,
        ITaktEcnTxtOperLogService operLogService,
        ITaktDialogService dialogs,
        TaktDbConnectionViewModel connection,
        ITaktRbacService rbac,
        ITaktEcnTxtLanguageService language,
        ITaktEcnTxtTranslationService translation)
    {
        _operLogService = operLogService;
        _dialogs = dialogs;
        _connection = connection;
        _rbac = rbac;
        _language = language;
        _translation = translation;

        var host = hostInfoService.GetCurrent();
        _osUiLanguageCode = host.OsUiLanguage;
        _realUserDisplayName = DisplayOrDash(host.UserDisplayName);
        SystemUserName = TaktDocsScreenshotMode.Enabled
            ? TaktDocsScreenshotMode.MaskUser
            : _realUserDisplayName;
        MachineName = DisplayOrDash(host.MachineName);
        HostName = DisplayOrDash(host.HostName);
        LocalIpv4Addresses = DisplayOrDash(host.LocalIpv4Addresses);
        SystemInfo = DisplayOrDash(host.SystemInfo);
        OsLanguage = FormatHostOsLanguage(host);
        CpuName = DisplayOrDash(host.CpuName);
        CpuId = DisplayOrDash(host.CpuId);
        CpuPackageCount = DisplayCount(host.CpuPackageCount);
        CpuCoreCount = DisplayCount(host.CpuCoreCount);
        CpuLogicalCount = DisplayCount(host.CpuLogicalCount);
        Architecture = TaktLocalizer.Fill(
            "ui.text.displayordashhostosarchitectureprocessdi070406.message",
            ("DisplayOrDash(host.OsArchitecture)", DisplayOrDash(host.OsArchitecture)),
            ("DisplayOrDash(host.ProcessArchitecture)", DisplayOrDash(host.ProcessArchitecture)));
        FrameworkDescription = DisplayOrDash(host.FrameworkDescription);
        CapturedAtText = TaktDateHelper.FormatDateTime(host.CapturedAt);
        _language.PrepareLocalCatalog(_osUiLanguageCode);
        _translation.PrepareLocalCatalog();
        LoadRememberedLogin();
    }

    /// <summary>
    /// 记住登录用户勾选变化后立即持久化。
    /// </summary>
    /// <param name="value">
    /// 是否记住。
    /// </param>
    partial void OnRememberLoginUserChanged(bool value)
    {
        if (!_rememberReady)
            return;
        PersistRememberedLogin();
    }

    /// <summary>
    /// 读取上次记住的登录用户。
    /// </summary>
    /// <remarks>
    /// 截图模式不回填。Remember=true 且用户编码非空时勾选并填入用户编码。
    /// </remarks>
    private void LoadRememberedLogin()
    {
        if (!TaktDocsScreenshotMode.Enabled)
        {
            TaktLoginRememberHelper.Load(out var remember, out var userName);
            RememberLoginUser = remember;
            if (remember)
                UserName = userName;
        }

        _rememberReady = true;
    }

    /// <summary>
    /// 按当前勾选和用户编码写入本地配置。
    /// </summary>
    private void PersistRememberedLogin()
        => TaktLoginRememberHelper.Save(RememberLoginUser, UserName);

    /// <summary>
    /// 请求显示本机信息。
    /// </summary>
    [RelayCommand]
    private void ShowHostInfo() => ShowHostInfoRequested?.Invoke();

    /// <summary>
    /// 校验用户编码并完成登录。
    /// </summary>
    /// <remarks>
    /// 用户编码经过输入清洗和暴力破解锁定检查。登录失败会记入操作日志。
    /// </remarks>
    [RelayCommand]
    private async Task LoginAsync()
    {
        if (IsBusy)
            return;

        if (IsUnknownUser())
        {
            WriteLoginLog(
                success: false,
                operMethod: "Login",
                jsonResult: """{"outcome":"failed","reason":"unknownUser"}""",
                errorMsg: "ui.text.unabletoidentifysystemuserdomainuserisempty.message",
                markClosed: false);
            await _dialogs.ShowErrorAsync("ui.text.loginfailed.error", "ui.text.thesystemusercannotbeidentifiedandcannotlogin.message");
            return;
        }

        string loginUserName;
        try
        {
            loginUserName = Takt.Models.Security.TaktInputGuard.Clean(UserName.Trim(), "ui.text.username.label", 100);
            Takt.Models.Security.TaktBruteForceGuard.EnsureAllowed(loginUserName);
        }
        catch (Exception ex)
        {
            WriteLoginLog(
                success: false,
                operMethod: "Login",
                jsonResult: """{"outcome":"failed","reason":"guard"}""",
                errorMsg: ex.Message,
                exception: ex,
                markClosed: false);
            IsBusy = false;
            await _dialogs.ShowErrorAsync("ui.text.loginfailed.error", ex.Message);
            return;
        }

        if (loginUserName.Length > 0 && !TaktRegexHelper.IsUserName(loginUserName))
        {
            WriteLoginLog(
                success: false,
                operMethod: "Login",
                jsonResult: """{"outcome":"failed","reason":"invalidUserName"}""",
                errorMsg: "ui.text.username.invalid",
                markClosed: false);
            await _dialogs.ShowErrorAsync("ui.text.loginfailed.error", "ui.text.username.invalid");
            return;
        }

        if (loginUserName.Length == 0)
        {
            WriteLoginLog(
                success: false,
                operMethod: "Login",
                jsonResult: """{"outcome":"failed","reason":"emptyUserName"}""",
                errorMsg: "ui.text.pleaseenterausername.required",
                markClosed: false);
            await _dialogs.ShowErrorAsync("ui.text.loginfailed.error", "ui.text.pleaseenterausername.required");
            return;
        }

        IsBusy = true;
        try
        {
            await Takt.Wpf.Controls.TaktWaitOverlay.WaitForFrameAsync();
            Serilog.Log.Information("开始登录 UserName={UserName}", loginUserName);
            await Task.Run(() => _rbac.LoadUser(loginUserName)).ConfigureAwait(true);
            UserDisplayName = loginUserName;
            Takt.Models.Security.TaktBruteForceGuard.RecordSuccess(loginUserName);
            await ShowLoginProgressAsync("ui.text.userverified.success", "ui.text.userverifiedsigninuser.message" + loginUserName).ConfigureAwait(true);

            await Task.Run(() => _rbac.LoadRoles()).ConfigureAwait(true);
            WriteRoleLog(loginUserName);
            await ShowLoginProgressAsync("ui.text.rolesloaded.success", null).ConfigureAwait(true);

            await Task.Run(() => _rbac.LoadPermissions()).ConfigureAwait(true);
            WriteRbacLog(loginUserName);
            await ShowLoginProgressAsync("ui.text.permissionsloaded.success", null).ConfigureAwait(true);

            await Task.Run(() => _language.EnsureAndLoad(loginUserName, _osUiLanguageCode)).ConfigureAwait(true);
            Serilog.Log.Information("语言加载完成 当前语言={Language}", _language.CurrentLanguage);
            await ShowLoginProgressAsync("ui.text.languagesloaded.success", null).ConfigureAwait(true);

            await Task.Run(() => _translation.EnsureAndLoad(loginUserName)).ConfigureAwait(true);
            Takt.Wpf.Localization.TaktLanguageDictionary.Apply();
            Serilog.Log.Information("翻译加载完成 当前语言={Language}", _language.CurrentLanguage);
            await ShowLoginProgressAsync("ui.text.translationsloaded.success", null).ConfigureAwait(true);

            TaktThemeHelper.Initialize();
            Serilog.Log.Information("主题加载完成 当前主题={Theme}", TaktThemeHelper.Current);
            await ShowLoginProgressAsync("ui.text.themeloaded.success", null).ConfigureAwait(true);
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "登录前置资源加载失败 UserName={UserName}", loginUserName);
            Takt.Models.Security.TaktBruteForceGuard.RecordFailure(loginUserName);
            TaktActor.SetAppUser(string.Empty);
            WriteLoginLog(
                success: false,
                operMethod: "Login",
                jsonResult: TaktEcnOperLogPayload.BuildFailure(ex),
                errorMsg: TaktEcnOperLogPayload.FormatErrorMsg(ex),
                exception: ex,
                markClosed: false);
            IsBusy = false;
            await _dialogs.ShowErrorAsync("ui.text.loginfailed.error", ex.Message);
            return;
        }

        PersistRememberedLogin();
        WriteLoginLog(true, "Login", """{"outcome":"success"}""", string.Empty);
        WriteLoginSuccessLog(loginUserName);
        await Task.Delay(400).ConfigureAwait(true);
        CloseRequested?.Invoke(true);
    }

    /// <summary>
    /// 取消登录并关闭登录窗。
    /// </summary>
    [RelayCommand]
    private void Cancel()
    {
        WriteLoginLog(
            success: false,
            operMethod: nameof(Cancel),
            jsonResult: """{"outcome":"failed","reason":"cancelled"}""",
            errorMsg: "ui.text.usercancelslogin.message");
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
            errorMsg: "ui.text.closetheloginwindowandtheloginisnotcompleted.error");
    }

    /// <summary>
    /// 更新登录加载进度并留出一帧显示时间。
    /// </summary>
    /// <param name="key">
    /// 进度文案翻译键。
    /// </param>
    /// <param name="logMessage">
    /// 额外日志；为空时不重复记录。
    /// </param>
    /// <returns>
    /// 进度显示完成任务。
    /// </returns>
    private async Task ShowLoginProgressAsync(string key, string? logMessage)
    {
        LoginProgressText = Takt.Wpf.Localization.TaktLocalizer.T(key);
        if (!string.IsNullOrEmpty(logMessage))
            Serilog.Log.Information("{Progress}", logMessage);
        await Takt.Wpf.Controls.TaktWaitOverlay.WaitForFrameAsync().ConfigureAwait(true);
        await Task.Delay(180).ConfigureAwait(true);
    }

    /// <summary>
    /// 记录登录后加载到的角色。
    /// </summary>
    /// <param name="loginUserName">
    /// 登录用户编码。
    /// </param>
    private void WriteRoleLog(string loginUserName)
    {
        var snapshot = _rbac.CurrentSnapshot;
        var roles = snapshot.Roles
            .Select(role => string.IsNullOrWhiteSpace(role.RoleName) ? role.RoleCode : role.RoleCode + "/" + role.RoleName)
            .ToList();
        Serilog.Log.Information(
            "角色加载完成 登录用户{LoginUser} 角色数={RoleCount} 角色={Roles}",
            loginUserName,
            roles.Count,
            roles.Count == 0 ? "ui.text.none.label" : string.Join(",", roles));
    }

    /// <summary>
    /// 记录登录后加载到的角色与权限。
    /// </summary>
    /// <param name="loginUserName">
    /// 登录用户编码。
    /// </param>
    private void WriteRbacLog(string loginUserName)
    {
        var snapshot = _rbac.CurrentSnapshot;
        var roles = snapshot.Roles
            .Select(role => string.IsNullOrWhiteSpace(role.RoleName) ? role.RoleCode : role.RoleCode + "/" + role.RoleName)
            .ToList();
        var permissions = snapshot.Grants
            .Where(grant => grant.IsGranted != 0)
            .Select(grant => grant.PermCode)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(code => code, StringComparer.OrdinalIgnoreCase)
            .ToList();
        Serilog.Log.Information(
            "权限加载完成 登录用户{LoginUser} 角色数={RoleCount} 角色={Roles} 权限数={PermCount} 权限={Permissions}",
            loginUserName,
            roles.Count,
            roles.Count == 0 ? "ui.text.none.label" : string.Join(",", roles),
            permissions.Count,
            permissions.Count == 0 ? "ui.text.none.label" : string.Join(",", permissions));
    }

    /// <summary>
    /// 记录登录成功及已加载的 RBAC 信息。
    /// </summary>
    /// <param name="loginUserName">
    /// 登录用户编码。
    /// </param>
    private void WriteLoginSuccessLog(string loginUserName)
    {
        var snapshot = _rbac.CurrentSnapshot;
        var roles = snapshot.Roles
            .Select(role => string.IsNullOrWhiteSpace(role.RoleName) ? role.RoleCode : role.RoleCode + "/" + role.RoleName)
            .ToList();
        var permissions = snapshot.Grants
            .Where(grant => grant.IsGranted != 0)
            .Select(grant => grant.PermCode)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(code => code, StringComparer.OrdinalIgnoreCase)
            .ToList();
        Serilog.Log.Information(
            "登录完成 登录用户{LoginUser} 角色数={RoleCount} 角色={Roles} 权限数={PermCount} 权限={Permissions}",
            loginUserName,
            roles.Count,
            roles.Count == 0 ? "ui.text.none.label" : string.Join(",", roles),
            permissions.Count,
            permissions.Count == 0 ? "ui.text.none.label" : string.Join(",", permissions));
    }

    /// <summary>
    /// 写入登录操作日志。
    /// </summary>
    /// <param name="success">
    /// 登录是否成功。
    /// </param>
    /// <param name="operMethod">
    /// 操作方法名。
    /// </param>
    /// <param name="jsonResult">
    /// 结果 JSON。
    /// </param>
    /// <param name="errorMsg">
    /// 错误说明。
    /// </param>
    /// <param name="exception">
    /// 关联异常。
    /// </param>
    /// <param name="markClosed">
    /// 为 true 时标记本次登录窗已记录关闭日志。
    /// </param>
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

        _operLogService.Write("login", operMethod, BuildRequestParam(), jsonResult, errorMsg, success, (int)_sessionWatch.ElapsedMilliseconds, true, _connection.InitDb, exception);
    }

    /// <summary>
    /// 组装登录请求参数 JSON。
    /// </summary>
    /// <returns>
    /// 登录请求参数 JSON。
    /// </returns>
    private string BuildRequestParam()
        => JsonConvert.SerializeObject(new
        {
            userName = UserName,
            userDisplayName = UserDisplayName,
            systemUserName = SystemUserName,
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
    /// <returns>
    /// 脱敏连接串；失败为空串。
    /// </returns>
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
        => TaktStringHelper.IsNullOrWhiteSpace(_realUserDisplayName) || _realUserDisplayName == "-";

    private static string DisplayOrDash(string? value)
        => TaktStringHelper.IsNullOrWhiteSpace(value) ? "-" : value.Trim();

    /// <summary>
    /// 格式化主机信息窗的操作系统语言。
    /// </summary>
    /// <param name="host">
    /// 本机信息。
    /// </param>
    /// <returns>
    /// 语言显示名与编码。
    /// </returns>
    /// <remarks>
    /// 主机信息窗属于登录界面。英文界面使用 EnglishName，避免夹入中文显示名。系统信息页仍显示采集原文。
    /// </remarks>
    private static string FormatHostOsLanguage(TaktHostInfo host)
    {
        if (TaktStringHelper.IsNullOrWhiteSpace(host.OsUiLanguageDisplayName))
            return DisplayOrDash(host.OsUiLanguage);

        var display = host.OsUiLanguageDisplayName;
        if (string.Equals(TaktLocalizer.CurrentLanguage, "en-US", StringComparison.OrdinalIgnoreCase)
            && !TaktStringHelper.IsNullOrWhiteSpace(host.OsUiLanguage))
        {
            try
            {
                display = CultureInfo.GetCultureInfo(host.OsUiLanguage).EnglishName;
            }
            catch (CultureNotFoundException)
            {
            }
        }

        return $"{display} ({host.OsUiLanguage})";
    }

    /// <summary>
    /// 把计数显示为文本。
    /// </summary>
    /// <param name="value">
    /// 颗数、核心数或逻辑处理器数。
    /// </param>
    /// <returns>
    /// 大于 0 的数字；否则为 "-".
    /// </returns>
    private static string DisplayCount(int value)
        => value > 0 ? value.ToString() : "-";
}

