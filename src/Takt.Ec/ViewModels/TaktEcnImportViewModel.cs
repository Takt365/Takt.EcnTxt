// ========================================
// 项目名称：节拍·Takt.EcnTxt
// 命名空间：Takt.Ec.ViewModels
// 文件名称：TaktEcnImportViewModel.cs
// 创建时间：2026-12-15
// 创建人：Takt365(Cursor AI)
// 功能描述：TXT 导入页 ViewModel（预览 / 导入）。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Diagnostics;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.Configuration;
using Serilog;
using Takt.Models.Common;
using Takt.Models.Constants;
using Takt.Models.Dtos.Auth;
using Takt.Models.Dtos.Biz;
using Takt.Models.Options;
using Takt.Services.Interfaces.Auth;
using Takt.Services.Interfaces.Biz;
using Takt.Ec.Services;
using WinRT.Interop;
using Windows.Storage.Pickers;

using Takt.Models.Ports;
using Takt.Ec.Localization;
using Takt.Ec.Controls;
using Takt.Models.Helpers;

namespace Takt.Ec.ViewModels;

/// <summary>
/// TXT 导入 ViewModel。
/// </summary>
public partial class TaktEcnImportViewModel : ObservableObject
{
    private readonly ITaktEcnFileService _fileService;
    private readonly ITaktEcnImportService _importService;
    private readonly ITaktEcnSapSyncService _sapSyncService;
    private readonly ITaktEcnExclusionExcelService _exclusionExcelService;
    private readonly ITaktEcnTxtOperLogService _operLogService;
    private readonly ITaktAppStatusService _appStatus;
    private readonly ITaktDialogService _dialogs;
    private readonly TaktImportOptions _importOptions;
    private readonly ITaktRbacService _rbac;
    private readonly ITaktEcnDirsConfig _dirs;
    private TaktEcnPreviewDto? _preview;
    private bool _importSucceeded;
    private bool _suppressDirectoryStatus;
    /// <summary>
    /// 预览子表全量行数。
    /// </summary>
    private int _previewLineTotal = 0;

    /// <summary>
    /// 共享数据库连接。
    /// </summary>
    public TaktDbConnectionViewModel Connection { get; }

    /// <summary>
    /// 导入目录（ec.txt / ec-sub.txt）。
    /// </summary>
    [ObservableProperty]
    public partial string DirectoryPath { get; set; } = string.Empty;

    /// <summary>
    /// 备份目录（导入目录下 BackFile）。
    /// </summary>
    [ObservableProperty]
    public partial string BackupDirectoryText { get; set; } = string.Empty;

    /// <summary>
    /// 系统信息页：当前内部库摘要。
    /// </summary>
    public string EnvironmentDbText { get; }

    /// <summary>
    /// 工作目录页是否可切换（空闲且具备切换权限）。
    /// </summary>
    public bool CanSwitchDirectory => !IsBusy && _rbac.Has(TaktPermCodes.ActionDirsSwitch);

    /// <summary>
    /// 工作目录页切换。
    /// </summary>
    /// <returns>
    /// 有切换权限时为 true；无权限时提示并返回 false。
    /// </returns>
    public bool CanSwitchWorkDirectory()
    {
        if (_rbac.TryDemand(TaktPermCodes.ActionDirsSwitch, out var deny))
            return true;
        ShowDirectoryMessage(deny);
        return false;
    }

    /// <summary>
    /// 状态文本。
    /// </summary>
    [ObservableProperty]
    public partial string StatusText { get; set; } = string.Empty;

    /// <summary>
    /// 忙碌。
    /// </summary>
    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(BrowseCommand))]
    [NotifyCanExecuteChangedFor(nameof(PreviewCommand))]
    [NotifyCanExecuteChangedFor(nameof(ReloadPreviewCommand))]
    [NotifyCanExecuteChangedFor(nameof(ImportCommand))]
    [NotifyCanExecuteChangedFor(nameof(SyncToChangeDbCommand))]
    [NotifyCanExecuteChangedFor(nameof(DownloadExclusionsCommand))]
    [NotifyCanExecuteChangedFor(nameof(DownloadPreviewCommand))]
    [NotifyPropertyChangedFor(nameof(CanSwitchDirectory))]
    public partial bool IsBusy { get; set; }

    /// <summary>
    /// 主表预览。
    /// </summary>
    public TaktPagedSource<TaktEcnHeaderPreviewDto> Headers { get; } = new();

    /// <summary>
    /// 子表预览。
    /// </summary>
    public TaktPagedSource<TaktEcnLinePreviewDto> Lines { get; } = new();

    /// <summary>
    /// 排除清单（缺失 / 不完整 / 孤儿 / 悬挂）。
    /// </summary>
    public TaktPagedSource<TaktEcnExclusionItemDto> Exclusions { get; } = new();

    /// <summary>
    /// 构造函数。
    /// </summary>
    /// <param name="configuration">
    /// 应用配置。
    /// </param>
    /// <param name="connection">
    /// 共享数据库连接。
    /// </param>
    /// <param name="fileService">
    /// TXT 文件服务。
    /// </param>
    /// <param name="importService">
    /// 导入服务。
    /// </param>
    /// <param name="sapSyncService">
    /// 设变库同步服务。
    /// </param>
    /// <param name="exclusionExcelService">
    /// 排除清单导出服务。
    /// </param>
    /// <param name="operLogService">
    /// 操作日志服务。
    /// </param>
    /// <param name="appStatus">
    /// 状态栏服务。
    /// </param>
    /// <param name="dialogs">
    /// 对话框服务。
    /// </param>
    /// <param name="importOptions">
    /// 导入上限配置。
    /// </param>
    /// <param name="rbac">
    /// 权限服务。
    /// </param>
    /// <param name="dirs">
    /// 目录记忆。
    /// </param>
    public TaktEcnImportViewModel(
        IConfiguration configuration,
        TaktDbConnectionViewModel connection,
        ITaktEcnFileService fileService,
        ITaktEcnImportService importService,
        ITaktEcnSapSyncService sapSyncService,
        ITaktEcnExclusionExcelService exclusionExcelService,
        ITaktEcnTxtOperLogService operLogService,
        ITaktAppStatusService appStatus,
        ITaktDialogService dialogs,
        TaktImportOptions importOptions,
        ITaktRbacService rbac,
        ITaktEcnDirsConfig dirs)
    {
        _dirs = dirs;
        Connection = connection;
        _fileService = fileService;
        _importService = importService;
        _sapSyncService = sapSyncService;
        _exclusionExcelService = exclusionExcelService;
        _operLogService = operLogService;
        _appStatus = appStatus;
        _dialogs = dialogs;
        _importOptions = importOptions ?? throw new ArgumentNullException(nameof(importOptions));
        _rbac = rbac;

        EnvironmentDbText = TaktDocsScreenshotMode.Enabled
            ? TaktLocalizer.T(TaktDocsScreenshotMode.MaskDb)
            : BuildEnvironmentDbText();

        var configured = configuration["Import:DefaultDirectory"];
        _suppressDirectoryStatus = true;
        if (TaktWorkDirectoryHelper.TryResolveInitial(_dirs, configured, out var work, out var backup, out _))
        {
            DirectoryPath = work;
            BackupDirectoryText = backup;
            _importOptions.DefaultDirectory = work;
            TaktWorkDirectoryHelper.SaveDirs(_dirs, work, backup);
        }
        else if (!TaktStringHelper.IsNullOrWhiteSpace(configured))
        {
            DirectoryPath = configured;
        }

        if (TaktDocsScreenshotMode.Enabled)
        {
            DirectoryPath = TaktDocsScreenshotMode.MaskImportDir;
            BackupDirectoryText = TaktDocsScreenshotMode.MaskBackupDir;
            SeedDocsScreenshotSample();
        }

        _suppressDirectoryStatus = false;
    }

    /// <summary>
    /// 文档截图：填充脱敏样例行，避免主表空白。
    /// </summary>
    private void SeedDocsScreenshotSample()
    {
        Headers.SetItems(
        [
            new TaktEcnHeaderPreviewDto
            {
                Id = 1,
                SourceLineNo = 1,
                SourceEcCode = "EC******01",
                SourceModel = "ALL",
                SourceTitle = "***样例设变标题***",
                SourceStatus = "发行",
                SourceIssueDate = new DateTime(2026, 1, 15),
                SourceTcjOwner = "***",
                SourcePpCode = "PP***"
            },
            new TaktEcnHeaderPreviewDto
            {
                Id = 2,
                SourceLineNo = 2,
                SourceEcCode = "EC******02",
                SourceModel = "M***",
                SourceTitle = "***样例设变标题 2***",
                SourceStatus = "发行",
                SourceIssueDate = new DateTime(2026, 2, 20),
                SourceTcjOwner = "***",
                SourcePpCode = "PP***"
            },
            new TaktEcnHeaderPreviewDto
            {
                Id = 3,
                SourceLineNo = 3,
                SourceEcCode = "EC******03",
                SourceModel = "ALL",
                SourceTitle = "***样例设变标题 3***",
                SourceStatus = "草稿",
                SourceIssueDate = new DateTime(2026, 3, 8),
                SourceTcjOwner = "***",
                SourcePpCode = "PP***"
            }
        ]);
        Lines.Clear();
        Exclusions.Clear();
        StatusText = "ui.text.ready.message";
    }

    /// <summary>
    /// 组装当前内部库摘要。
    /// </summary>
    /// <returns>
    /// 服务器 / 数据库（工作模式）。
    /// </returns>
    private string BuildEnvironmentDbText()
    {
        var mode = TaktDbWorkModeHelper.GetDisplayName(Connection.WorkMode);
        return $"{Connection.Server} / {Connection.Database}（{mode}）";
    }

    /// <summary>
    /// 应用导入目录并确保 BackFile；供工作目录页与浏览共用。
    /// </summary>
    /// <param name="workPath">
    /// 导入目录。
    /// </param>
    /// <param name="error">
    /// 失败说明。
    /// </param>
    /// <returns>
    /// 应用成功时为 true。
    /// </returns>
    public bool TryApplyWorkDirectory(string workPath, out string error)
    {
        if (!TaktWorkDirectoryHelper.TryApply(workPath, out var work, out var backup, out error))
            return false;

        _suppressDirectoryStatus = true;
        DirectoryPath = work;
        BackupDirectoryText = backup;
        _importOptions.DefaultDirectory = work;
        _suppressDirectoryStatus = false;
        TaktWorkDirectoryHelper.SaveDirs(_dirs, work, backup);
        SetStatus("ui.text.importdirectoryswitched.message", "ui.text.importdirectoryhasbeenswitched.message" + work);
        return true;
    }

    /// <summary>
    /// 工作目录页消息。
    /// </summary>
    /// <param name="message">
    /// 提示文本。
    /// </param>
    public void ShowDirectoryMessage(string message) => SetStatus("ui.text.directoryprompt.message", message);

    /// <summary>
    /// 导入成功后按时间戳复制源 TXT 到 BackFile。
    /// </summary>
    /// <returns>
    /// 备份结果说明；无需备份时为空。
    /// </returns>
    private string TryBackupAfterImport()
    {
        try
        {
            if (TaktStringHelper.IsNullOrWhiteSpace(DirectoryPath))
                return string.Empty;

            if (!TaktWorkDirectoryHelper.TryApply(DirectoryPath, out _, out var backup, out var error))
                return "ui.text.backupnotperformed.message" + error;

            BackupDirectoryText = backup;
            var notes = new List<string>();
            var paths = TaktEcnFileBackupHelper.BackupImportedFiles(
                DirectoryPath,
                backup,
                msg => notes.Add(msg));
            if (paths.Count == 0)
                return notes.Count > 0
                    ? "ui.text.backup2.message" + string.Join("；", notes)
                    : "ui.text.backupnobackupableectxtecsubtxtfound.message";
            return "ui.text.backup2.message" + string.Join("；", notes);
        }
        catch (Exception ex)
        {
            Log.Warning(ex, "导入后备份失败 Work={Work}", DirectoryPath);
            return "ui.text.backupfailed.error" + ex.Message;
        }
    }

    /// <summary>
    /// 目录变更时更新状态栏（用户操作后）。
    /// </summary>
    /// <param name="value">
    /// 新的导入目录。
    /// </param>
    partial void OnDirectoryPathChanged(string value)
    {
        // 目录变更后旧预览失效；不清 GC（PropertyChanged 可能逐字触发）。
        DiscardPreviewState(releasePressure: false);

        if (!_suppressDirectoryStatus
            && !TaktStringHelper.IsNullOrWhiteSpace(value)
            && TaktWorkDirectoryHelper.TryApply(value, out _, out var backup, out _))
            BackupDirectoryText = backup;

        if (_suppressDirectoryStatus || TaktStringHelper.IsNullOrWhiteSpace(value))
            return;
        SetStatus("ui.text.directoryselected.message", "ui.text.directoryselected2.message" + value);
    }

    /// <summary>
    /// 更新本页状态与状态栏。
    /// </summary>
    /// <param name="status">
    /// 短状态。
    /// </param>
    /// <param name="detail">
    /// 详细说明。
    /// </param>
    private void SetStatus(string status, string? detail = null)
    {
        var full = TaktStringHelper.IsNullOrWhiteSpace(detail) ? status : detail;
        StatusText = full;
        _appStatus.Set(status, full);
    }

    /// <summary>
    /// 丢弃预览/导入大对象（含 UI 绑定集合）；可选强制 LOH 回收。
    /// </summary>
    /// <param name="releasePressure">
    /// 为 true 时触发托管堆压缩回收。
    /// </param>
    private void DiscardPreviewState(bool releasePressure)
    {
        _preview = null;
        _importSucceeded = false;
        _previewLineTotal = 0;
        Headers.Clear();
        Lines.Clear();
        Exclusions.Clear();
        NotifyPreviewDependentCommands();
        if (releasePressure)
            TaktMemoryGuard.ReleasePressure();
    }

    /// <summary>
    /// 释放预览/导入大对象并回收内存压力。
    /// </summary>
    private void ClearHeavyState()
        => DiscardPreviewState(releasePressure: true);

    /// <summary>
    /// 内存/堆栈耗尽：清空大对象、写简短日志、状态栏与弹窗提示。
    /// </summary>
    /// <param name="operType">
    /// 操作类型。
    /// </param>
    /// <param name="method">
    /// 方法名。
    /// </param>
    /// <param name="requestParam">
    /// 已脱敏入参。
    /// </param>
    /// <param name="initDb">
    /// 是否 InitDb。
    /// </param>
    /// <param name="elapsedMs">
    /// 耗时。
    /// </param>
    /// <param name="ex">
    /// 资源耗尽异常。
    /// </param>
    /// <returns>
    /// 处理任务。
    /// </returns>
    private async Task HandleResourceExhaustedAsync(
        string operType,
        string method,
        string requestParam,
        bool initDb,
        int elapsedMs,
        Exception ex)
    {
        ClearHeavyState();
        var userMsg = TaktMemoryGuard.UserMessageFor(ex);
        var status = TaktMemoryGuard.IsStackExhausted(ex) ? "ui.text.stackexhausted.message" : "ui.text.outofmemory.message";
        try
        {
            _operLogService.Write(operType, method, requestParam, TaktMemoryGuard.IsStackExhausted(ex) ? """{"error":"StackOverflow"}""" : """{"error":"OutOfMemory"}""", userMsg, false, elapsedMs, true, initDb, ex);
        }
        catch (Exception logEx)
        {
            Log.Debug(logEx, "资源耗尽后写操作日志失败");
        }

        SetStatus(status, userMsg);
        var dialogTitle = operType switch
        {
            "preview" => "ui.text.previewfailed.error",
            "import" => "ui.text.importfailed.error",
            "sync" => "ui.text.syncfailed.error",
            _ => "ui.text.operationfailed.error"
        };
        try
        {
            await _dialogs.ShowErrorAsync(dialogTitle, userMsg);
        }
        catch (Exception dialogEx)
        {
            Log.Debug(dialogEx, "资源耗尽后弹窗失败");
        }
    }

    /// <summary>
    /// 空闲时可执行浏览。
    /// </summary>
    /// <returns>
    /// 非忙碌且具备浏览权限时为 true。
    /// </returns>
    private bool CanBrowse() => !IsBusy && _rbac.Has(TaktPermCodes.ActionImportBrowse);

    /// <summary>
    /// 空闲时可执行预览。
    /// </summary>
    /// <returns>
    /// 非忙碌且具备预览权限时为 true。
    /// </returns>
    private bool CanPreview() => !IsBusy && _rbac.Has(TaktPermCodes.ActionImportPreview);

    /// <summary>
    /// 是否允许刷新导入预览。
    /// </summary>
    /// <returns>
    /// 空闲且具备刷新权限时为 true。
    /// </returns>
    private bool CanReloadPreview() => !IsBusy && _rbac.Has(TaktPermCodes.ActionImportReload);

    /// <summary>
    /// 导入：空闲且已成功预览（无解析错误）。
    /// </summary>
    /// <returns>
    /// 可导入时为 true。
    /// </returns>
    private bool CanImport() =>
        !IsBusy && _preview is not null && _preview.Errors.Count == 0 && _rbac.Has(TaktPermCodes.ActionImportImport);

    /// <summary>
    /// 同步：空闲、预览有效，且本目录已导入成功。
    /// </summary>
    /// <returns>
    /// 可同步时为 true。
    /// </returns>
    private bool CanSync() => CanImport() && _importSucceeded && _rbac.Has(TaktPermCodes.ActionImportSync);

    /// <summary>
    /// 空闲且排除清单非空时可下载。
    /// </summary>
    /// <returns>
    /// 可下载排除清单时为 true。
    /// </returns>
    private bool CanDownloadExclusions() => !IsBusy && Exclusions.Count > 0 && _rbac.Has(TaktPermCodes.ActionImportDownloadExclusions);

    /// <summary>
    /// 空闲且主表或子表预览非空时可下载。
    /// </summary>
    /// <returns>
    /// 可下载预览时为 true。
    /// </returns>
    private bool CanDownloadPreview() => !IsBusy && (Headers.Count > 0 || Lines.Count > 0) && _rbac.Has(TaktPermCodes.ActionImportDownloadPreview);

    /// <summary>
    /// 刷新排除清单绑定。
    /// </summary>
    /// <param name="items">
    /// 排除项。
    /// </param>
    private void ReplaceExclusions(IEnumerable<TaktEcnExclusionItemDto> items)
    {
        var rows = items as IList<TaktEcnExclusionItemDto> ?? [.. items];
        for (var i = 0; i < rows.Count; i++)
        {
            if (rows[i].Id == 0)
                rows[i].Id = i + 1;
        }

        Exclusions.SetItems(rows);
        DownloadExclusionsCommand.NotifyCanExecuteChanged();
    }

    /// <summary>
    /// 子表网格只绑定前 N 行，避免百万行撑爆 UI；全量仍在 <see cref="_preview"/>。
    /// </summary>
    /// <param name="allLines">
    /// 预览全量子表。
    /// </param>
    private void BindPreviewLinesSample(IReadOnlyList<TaktEcnLinePreviewDto> allLines)
    {
        var cap = _importOptions.MaxUiPreviewLines < 1 ? 2_000 : _importOptions.MaxUiPreviewLines;
        var take = Math.Min(allLines.Count, cap);
        var sample = new List<TaktEcnLinePreviewDto>(take);
        for (var i = 0; i < take; i++)
            sample.Add(allLines[i]);
        Lines.SetItems(sample);
    }

    /// <summary>
    /// 预览结果变更后刷新依赖预览的命令可用状态。
    /// </summary>
    private void NotifyPreviewDependentCommands()
    {
        DownloadPreviewCommand.NotifyCanExecuteChanged();
        DownloadExclusionsCommand.NotifyCanExecuteChanged();
        ImportCommand.NotifyCanExecuteChanged();
        SyncToChangeDbCommand.NotifyCanExecuteChanged();
    }

    /// <summary>
    /// 浏览目录。
    /// </summary>
    /// <returns>
    /// 浏览任务。
    /// </returns>
    [RelayCommand(CanExecute = nameof(CanBrowse))]
    private async Task BrowseAsync()
    {
        if (!_rbac.TryDemand(TaktPermCodes.ActionImportBrowse, out var denyBrowse))
        {
            await _dialogs.ShowErrorAsync("ui.text.insufficientperms.message", denyBrowse);
            return;
        }

        var picker = new FolderPicker
        {
            SuggestedStartLocation = PickerLocationId.Desktop,
            ViewMode = PickerViewMode.List
        };
        picker.FileTypeFilter.Add("*");
        InitializeWithWindow.Initialize(picker, TaktWindowHandleHelper.Hwnd);

        var folder = await picker.PickSingleFolderAsync();
        if (folder is not null && !TaktStringHelper.IsNullOrWhiteSpace(folder.Path))
        {
            if (!TryApplyWorkDirectory(folder.Path, out var error))
                SetStatus("ui.text.directoryisinvalid.invalid", error);
        }
        else
        {
            SetStatus("ui.text.directorydeselected.message");
        }
    }

    /// <summary>
    /// 按刷新权限重新读取并预览。
    /// </summary>
    /// <returns>
    /// 刷新任务。
    /// </returns>
    [RelayCommand(CanExecute = nameof(CanReloadPreview))]
    private async Task ReloadPreviewAsync()
    {
        if (!_rbac.TryDemand(TaktPermCodes.ActionImportReload, out var denyReload))
        {
            await _dialogs.ShowErrorAsync("ui.text.insufficientperms.message", denyReload);
            return;
        }

        await PreviewAsync();
    }

    /// <summary>
    /// 读取并预览。
    /// </summary>
    /// <returns>
    /// 预览任务。
    /// </returns>
    [RelayCommand(CanExecute = nameof(CanPreview))]
    private async Task PreviewAsync()
    {
        if (!_rbac.TryDemand(TaktPermCodes.ActionImportPreview, out var denyPreview))
        {
            await _dialogs.ShowErrorAsync("ui.text.insufficientperms.message", denyPreview);
            return;
        }

        var sw = Stopwatch.StartNew();
        try
        {
            TaktMemoryGuard.EnsureExecutionStack();
            IsBusy = true;
            SetStatus("ui.text.previewing.status");
            // 先丢掉上一次全量预览，避免会话内重复预览造成内存叠加
            DiscardPreviewState(releasePressure: true);
            _preview = _fileService.LoadPreview(DirectoryPath.Trim());
            _importSucceeded = false;
            _previewLineTotal = _preview.Lines.Count;
            Headers.SetItems(_preview.Headers);
            // UI 只绑样本行；全量保留在 _preview 供导入/同步分批写库
            BindPreviewLinesSample(_preview.Lines);
            NotifyPreviewDependentCommands();
            sw.Stop();

            if (_preview.Errors.Count > 0)
            {
                ReplaceExclusions([]);
                var msg = TaktDialogMessage.JoinSections(
                    "ui.text.previewfailedtocomplete.success",
                    TaktDialogMessage.Section("ui.text.errordetails.error", _preview.Errors.ToArray()));
                _operLogService.Write("preview", nameof(PreviewAsync), DirectoryPath, string.Empty, msg, false, (int)sw.ElapsedMilliseconds, true, Connection.InitDb);
                SetStatus("ui.text.previewfailed.error");
                await _dialogs.ShowErrorAsync("ui.text.previewfailed.error", msg);
                return;
            }

            var analysis = TaktEcnExclusionAnalyzer.Analyze(_preview);
            ReplaceExclusions(analysis.Exclusions);
            var uiCap = _importOptions.MaxUiPreviewLines < 1 ? 2_000 : _importOptions.MaxUiPreviewLines;
            var result = TaktDialogMessage.PreviewSuccess(
                _preview.Headers.Count,
                analysis.ValidHeaders.Count,
                _previewLineTotal,
                analysis.ValidLineCount,
                uiCap,
                analysis.Exclusions.Count,
                _preview.EcParseMode,
                _preview.EcSubParseMode,
                DirectoryPath.Trim());
            _operLogService.Write("preview", nameof(PreviewAsync), DirectoryPath, result, string.Empty, true, (int)sw.ElapsedMilliseconds, true, Connection.InitDb);
            SetStatus("ui.text.previewsuccessful.success");
            await _dialogs.ShowInfoAsync("ui.text.previewresults.message", result);
        }
        catch (Exception ex) when (TaktMemoryGuard.IsResourceExhausted(ex))
        {
            sw.Stop();
            await HandleResourceExhaustedAsync(
                "preview",
                nameof(PreviewAsync),
                DirectoryPath,
                Connection.InitDb,
                (int)sw.ElapsedMilliseconds,
                ex);
        }
        catch (Exception ex)
        {
            sw.Stop();
            _operLogService.Write("preview", nameof(PreviewAsync), DirectoryPath, TaktEcnOperLogPayload.BuildFailure(ex), TaktEcnOperLogPayload.FormatErrorMsg(ex), false, (int)sw.ElapsedMilliseconds, true, Connection.InitDb, ex);
            SetStatus("ui.text.previewfailed.error");
            await _dialogs.ShowErrorAsync("ui.text.previewfailed.error", ex.Message);
        }
        finally
        {
            IsBusy = false;
        }
    }

    /// <summary>
    /// 导入到当前库（Takt_Wpf_EcnTxt_*）；是否建表仅看 <c>Database:InitDb</c>，无列名映射。
    /// </summary>
    /// <returns>
    /// 导入任务。
    /// </returns>
    [RelayCommand(CanExecute = nameof(CanImport))]
    private async Task ImportAsync()
    {
        if (!_rbac.TryDemand(TaktPermCodes.ActionImportImport, out var denyImport))
        {
            await _dialogs.ShowErrorAsync("ui.text.insufficientperms.message", denyImport);
            return;
        }

        if (_preview is null || _preview.Errors.Count > 0)
        {
            await _dialogs.ShowErrorAsync("ui.text.importfailed.error", "ui.text.pleasepreviewsuccessfullybeforeproceeding.success");
            return;
        }

        var initDb = Connection.InitDb;
        var workMode = TaktDbWorkModeHelper.GetDisplayName(Connection.WorkMode);
        const string target = "Takt_Wpf_EcnTxt_EcHeader / Takt_Wpf_EcnTxt_EcLine";
        var confirmed = await _dialogs.ConfirmAsync(
            "ui.text.confirmimport.confirm",
            TaktDialogMessage.JoinSections(
                "ui.text.itisabouttobewrittenintothebusinesstable.message",
                TaktDialogMessage.Section(
                    "ui.text.targetlibrary.message",
                    TaktLocalizer.Fill("ui.text.serverconnectionserver.message", ("Connection.Server", Connection.Server)),
                    TaktLocalizer.Fill("ui.text.databaseconnectiondatabase.message", ("Connection.Database", Connection.Database)),
                    TaktLocalizer.Fill("ui.text.workingmodeworkmode.message", ("workMode", TaktLocalizer.T(workMode)))),
                TaktDialogMessage.Section(
                    "ui.text.writerange.message",
                    TaktLocalizer.Fill("ui.text.tabletarget.message", ("target", target)),
                    TaktLocalizer.Fill("ui.text.maintablepreviewheaderscountn0row.message", ("_preview.Headers.Count:N0", _preview.Headers.Count.ToString("N0"))),
                    TaktLocalizer.Fill("ui.text.subtablepreviewlinetotaln0rowswritteninbatches.message", ("_previewLineTotal:N0", _previewLineTotal.ToString("N0"))))),
            "ui.text.confirmimport.confirm",
            "ui.text.cancel.label",
            "ui.text.msgbusinessdataupsert.message");
        if (!confirmed)
        {
            SetStatus("ui.text.importcanceled.message");
            return;
        }

        var requestParam = TaktEcnOperLogPayload.BuildRequest(
            _preview,
            Connection.MaskedConnectionString(),
            initDb,
            workMode,
            target);
        var sw = Stopwatch.StartNew();
        try
        {
            TaktMemoryGuard.EnsureExecutionStack();
            IsBusy = true;
            SetStatus("ui.text.importingdatabase.status");
            var scope = new TaktEcnImportScopeDto
            {
                InitDb = initDb
            };
            var result = await _importService.ImportAsync(_preview, scope);
            sw.Stop();
            _importSucceeded = true;
            SyncToChangeDbCommand.NotifyCanExecuteChanged();
            ReplaceExclusions(result.Exclusions);
            var message = TaktDialogMessage.WriteResult(result, "ui.text.importcompleted.success");
            var backupNote = TryBackupAfterImport();
            var backupFailed = backupNote.StartsWith("ui.text.backupfailed.error", StringComparison.Ordinal)
                || backupNote.StartsWith("ui.text.backupnotperformed.message", StringComparison.Ordinal);
            if (!backupFailed && !TaktStringHelper.IsNullOrWhiteSpace(backupNote))
                message = message + Environment.NewLine + Environment.NewLine + backupNote;
            _operLogService.Write("import", nameof(ImportAsync), requestParam, TaktEcnOperLogPayload.BuildResult(result), string.Empty, true, (int)sw.ElapsedMilliseconds, true, initDb);
            SetStatus("ui.text.importsuccessful.success");
            if (backupFailed)
                await _dialogs.ShowWarningAsync("ui.text.importresults.message", message, backupNote);
            else
                await _dialogs.ShowInfoAsync("ui.text.importresults.message", message);
        }
        catch (Exception ex) when (TaktMemoryGuard.IsResourceExhausted(ex))
        {
            sw.Stop();
            await HandleResourceExhaustedAsync(
                "import",
                nameof(ImportAsync),
                requestParam,
                initDb,
                (int)sw.ElapsedMilliseconds,
                ex);
        }
        catch (Exception ex)
        {
            sw.Stop();
            _importSucceeded = false;
            SyncToChangeDbCommand.NotifyCanExecuteChanged();
            _operLogService.Write("import", nameof(ImportAsync), requestParam, TaktEcnOperLogPayload.BuildFailure(ex), TaktEcnOperLogPayload.FormatErrorMsg(ex), false, (int)sw.ElapsedMilliseconds, true, initDb, ex);
            SetStatus("ui.text.importfailed.error");
            await _dialogs.ShowErrorAsync("ui.text.importfailed.error", ex.Message);
        }
        finally
        {
            IsBusy = false;
        }
    }

    /// <summary>
    /// 下载预览 Excel（主表预览 + 子表预览 两个 Sheet）。
    /// </summary>
    /// <returns>
    /// 导出任务。
    /// </returns>
    [RelayCommand(CanExecute = nameof(CanDownloadPreview))]
    private async Task DownloadPreviewAsync()
    {
        if (!_rbac.TryDemand(TaktPermCodes.ActionImportDownloadPreview, out var denyDl))
        {
            await _dialogs.ShowErrorAsync("ui.text.insufficientperms.message", denyDl);
            return;
        }

        await ExportExcelAsync(
            "ui.text.exportpreview.message",
            TaktDownloadName.Text("ui.text.ecnpreviewfile.message") + "_" + TaktDateHelper.FormatStampSeparated(DateTime.Now) + ".xlsx",
            path => _exclusionExcelService.ExportPreview(Headers.ToList(), Lines.ToList(), path, TaktDownloadName.Text),
            Headers.Count + Lines.Count,
            _previewLineTotal > Lines.Count
                ? TaktLocalizer.Fill(
                    "ui.text.previewinterfacesample.message",
                    ("Lines.Count:N0", Lines.Count.ToString("N0")),
                    ("_previewLineTotal:N0", _previewLineTotal.ToString("N0")))
                : "ui.text.preview.message");
    }

    /// <summary>
    /// 下载排除清单 Excel（EPPlus）。
    /// </summary>
    /// <returns>
    /// 导出任务。
    /// </returns>
    [RelayCommand(CanExecute = nameof(CanDownloadExclusions))]
    private async Task DownloadExclusionsAsync()
    {
        if (!_rbac.TryDemand(TaktPermCodes.ActionImportDownloadExclusions, out var denyEx))
        {
            await _dialogs.ShowErrorAsync("ui.text.insufficientperms.message", denyEx);
            return;
        }

        await ExportExcelAsync(
            "ui.text.exportexclusionlist.message",
            TaktDownloadName.Text("ui.text.ecnexclusionfile.message") + "_" + TaktDateHelper.FormatStampSeparated(DateTime.Now) + ".xlsx",
            path => _exclusionExcelService.ExportExclusions(Exclusions.ToList(), path, TaktDownloadName.Text),
            Exclusions.Count,
            "ui.text.exclusionlist.label");
    }

    /// <summary>
    /// 统一 FileSavePicker + EPPlus 导出。
    /// </summary>
    /// <param name="_">
    /// 操作名，当前未使用。
    /// </param>
    /// <param name="defaultFileName">
    /// 建议文件名。
    /// </param>
    /// <param name="export">
    /// 写出 Excel 的回调。
    /// </param>
    /// <param name="rowCount">
    /// 导出行数。
    /// </param>
    /// <param name="label">
    /// 状态栏标签。
    /// </param>
    /// <returns>
    /// 导出任务。
    /// </returns>
    private async Task ExportExcelAsync(
        string _,
        string defaultFileName,
        Action<string> export,
        int rowCount,
        string label)
    {
        if (rowCount <= 0)
            return;

        var picker = new FileSavePicker
        {
            SuggestedStartLocation = PickerLocationId.DocumentsLibrary,
            SuggestedFileName = defaultFileName,
            DefaultFileExtension = ".xlsx"
        };
        picker.FileTypeChoices.Add(TaktDownloadName.ExcelWorkbook(), [".xlsx"]);
        InitializeWithWindow.Initialize(picker, TaktWindowHandleHelper.Hwnd);

        var file = await picker.PickSaveFileAsync();
        if (file is null || TaktStringHelper.IsNullOrWhiteSpace(file.Path))
        {
            SetStatus(TaktLocalizer.Fill("ui.text.exportcanceledlabel.message", ("label", TaktLocalizer.T(label))));
            return;
        }

        try
        {
            TaktMemoryGuard.EnsureExecutionStack();
            TaktMemoryGuard.EnsureFreeMemoryForRows(rowCount);
            IsBusy = true;
            export(file.Path);
            SetStatus(TaktLocalizer.Fill("ui.text.labelexportsuccessful.success", ("label", TaktLocalizer.T(label))));
            await _dialogs.ShowInfoAsync(
                "ui.text.exportresults.message",
                TaktDialogMessage.ExportSuccess(label, rowCount, file.Path));
        }
        catch (Exception ex) when (TaktMemoryGuard.IsResourceExhausted(ex))
        {
            TaktMemoryGuard.ReleasePressure();
            SetStatus(TaktMemoryGuard.IsStackExhausted(ex) ? "ui.text.stackexhausted.message" : "ui.text.outofmemory.message");
            await _dialogs.ShowErrorAsync("ui.text.exportfailed.error", TaktMemoryGuard.UserMessageFor(ex));
        }
        catch (Exception ex)
        {
            SetStatus(TaktLocalizer.Fill("ui.text.labelexportfailed.error", ("label", TaktLocalizer.T(label))));
            await _dialogs.ShowErrorAsync("ui.text.exportfailed.error", ex.Message);
        }
        finally
        {
            IsBusy = false;
        }
    }

    /// <summary>
    /// 同步到设变数据库（PP_SapEcn / PP_SapEcnSub，不 InitDb）。
    /// </summary>
    /// <returns>
    /// 同步任务。
    /// </returns>
    [RelayCommand(CanExecute = nameof(CanSync))]
    private async Task SyncToChangeDbAsync()
    {
        if (!_rbac.TryDemand(TaktPermCodes.ActionImportSync, out var denySync))
        {
            await _dialogs.ShowErrorAsync("ui.text.insufficientperms.message", denySync);
            return;
        }

        if (!_importSucceeded || _preview is null || _preview.Errors.Count > 0)
        {
            await _dialogs.ShowErrorAsync("ui.text.syncfailed.error", "ui.text.pleaseimportsuccessfullybeforesynchronizing.success");
            return;
        }

        var workMode = TaktDbWorkModeHelper.GetDisplayName(Connection.WorkMode);
        const string target = "PP_SapEcn / PP_SapEcnSub";
        var confirmed = await _dialogs.ConfirmAsync(
            "ui.text.confirmsynchronizationtosettingdb.confirm",
            TaktDialogMessage.JoinSections(
                "ui.text.thiswillwritetotheofficialengineeringcha.message",
                TaktDialogMessage.Section(
                    "ui.text.targetlibrary.message",
                    TaktLocalizer.Fill("ui.text.serverconnectionserver.message", ("Connection.Server", Connection.Server)),
                    TaktLocalizer.Fill("ui.text.databaseconnectiondatabase.message", ("Connection.Database", Connection.Database)),
                    TaktLocalizer.Fill("ui.text.workingmodeworkmode.message", ("workMode", TaktLocalizer.T(workMode)))),
                TaktDialogMessage.Section(
                    "ui.text.writerange.message",
                    TaktLocalizer.Fill("ui.text.tabletarget.message", ("target", target)))),
            "ui.text.confirmsynchronization.confirm",
            "ui.text.cancel.label",
            "ui.text.msgecndataoverwritten.message\nui.text.msgdbwillnotinitialize.message");
        if (!confirmed)
        {
            SetStatus("ui.text.synccanceled.message");
            return;
        }

        var requestParam = TaktEcnOperLogPayload.BuildRequest(
            _preview,
            Connection.MaskedConnectionString(),
            initDb: false,
            workMode,
            target);
        var sw = Stopwatch.StartNew();
        try
        {
            TaktMemoryGuard.EnsureExecutionStack();
            IsBusy = true;
            SetStatus("ui.text.synchronizingtodb.status");
            var result = await _sapSyncService.SyncAsync(_preview);
            sw.Stop();
            ReplaceExclusions(result.Exclusions);
            var message = TaktDialogMessage.WriteResult(result, "ui.text.synchronizationcompleted.success");
            _operLogService.Write("sync", nameof(SyncToChangeDbAsync), requestParam, TaktEcnOperLogPayload.BuildResult(result), string.Empty, true, (int)sw.ElapsedMilliseconds, true, false);
            // 同步完成后全量预览不再需要，立即释放以免长时驻留导致内存枯竭
            ClearHeavyState();
            SetStatus("ui.text.synchronizationsuccessful.success");
            await _dialogs.ShowInfoAsync("ui.text.synchronizationresults.message", message);
        }
        catch (Exception ex) when (TaktMemoryGuard.IsResourceExhausted(ex))
        {
            sw.Stop();
            await HandleResourceExhaustedAsync(
                "sync",
                nameof(SyncToChangeDbAsync),
                requestParam,
                initDb: false,
                (int)sw.ElapsedMilliseconds,
                ex);
        }
        catch (Exception ex)
        {
            sw.Stop();
            _operLogService.Write("sync", nameof(SyncToChangeDbAsync), requestParam, TaktEcnOperLogPayload.BuildFailure(ex), TaktEcnOperLogPayload.FormatErrorMsg(ex), false, (int)sw.ElapsedMilliseconds, true, false, ex);
            SetStatus("ui.text.syncfailed.error");
            await _dialogs.ShowErrorAsync("ui.text.syncfailed.error", ex.Message);
        }
        finally
        {
            IsBusy = false;
        }
    }
}

