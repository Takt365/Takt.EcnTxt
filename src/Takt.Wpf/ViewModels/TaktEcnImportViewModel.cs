// ========================================
// 项目名称：节拍·Takt.EcnTxt
// 命名空间：Takt.Wpf.ViewModels
// 文件名称：TaktEcnImportViewModel.cs
// 创建时间：2026-12-15
// 创建人：Takt365(Cursor AI)
// 功能描述：TXT 导入页 ViewModel（预览 / 导入）。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Collections.ObjectModel;
using System.Diagnostics;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.Configuration;
using Serilog;
using Takt.Models.Dtos;
using Takt.Models.Options;
using Takt.Services.Interfaces;
using Takt.Wpf.Helpers;
using Takt.Wpf.Services;
using WinRT.Interop;
using Windows.Storage.Pickers;

namespace Takt.Wpf.ViewModels;

/// <summary>
/// TXT 导入 ViewModel。
/// </summary>
public partial class TaktEcnImportViewModel : ObservableObject
{
    private readonly ITaktEcnFileService _fileService;
    private readonly ITaktEcnImportService _importService;
    private readonly ITaktEcnSapSyncService _sapSyncService;
    private readonly ITaktEcnExclusionExcelService _exclusionExcelService;
    private readonly ITaktOperLogService _operLogService;
    private readonly ITaktAppStatusService _appStatus;
    private readonly ITaktDialogService _dialogs;
    private readonly TaktImportOptions _importOptions;
    private TaktEcnPreviewResult? _preview;
    private bool _importSucceeded;
    private bool _suppressDirectoryStatus;
    private int _previewLineTotal;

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
    /// 工作目录页是否可切换（空闲时）。
    /// </summary>
    public bool CanSwitchDirectory => !IsBusy;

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
    [NotifyCanExecuteChangedFor(nameof(ImportCommand))]
    [NotifyCanExecuteChangedFor(nameof(SyncToChangeDbCommand))]
    [NotifyCanExecuteChangedFor(nameof(DownloadExclusionsCommand))]
    [NotifyCanExecuteChangedFor(nameof(DownloadPreviewCommand))]
    [NotifyPropertyChangedFor(nameof(CanSwitchDirectory))]
    public partial bool IsBusy { get; set; }

    /// <summary>
    /// 主表预览。
    /// </summary>
    public ObservableCollection<TaktEcnHeaderRow> Headers { get; } = [];

    /// <summary>
    /// 子表预览。
    /// </summary>
    public ObservableCollection<TaktEcnLineRow> Lines { get; } = [];

    /// <summary>
    /// 排除清单（缺失 / 不完整 / 孤儿 / 悬挂）。
    /// </summary>
    public ObservableCollection<TaktEcnExclusionItem> Exclusions { get; } = [];

    /// <summary>
    /// 构造函数。
    /// </summary>
    public TaktEcnImportViewModel(
        IConfiguration configuration,
        TaktDbConnectionViewModel connection,
        ITaktEcnFileService fileService,
        ITaktEcnImportService importService,
        ITaktEcnSapSyncService sapSyncService,
        ITaktEcnExclusionExcelService exclusionExcelService,
        ITaktOperLogService operLogService,
        ITaktAppStatusService appStatus,
        ITaktDialogService dialogs,
        TaktImportOptions importOptions)
    {
        Connection = connection;
        _fileService = fileService;
        _importService = importService;
        _sapSyncService = sapSyncService;
        _exclusionExcelService = exclusionExcelService;
        _operLogService = operLogService;
        _appStatus = appStatus;
        _dialogs = dialogs;
        _importOptions = importOptions ?? throw new ArgumentNullException(nameof(importOptions));

        EnvironmentDbText = TaktDocsScreenshotMode.Enabled
            ? TaktDocsScreenshotMode.MaskDb
            : BuildEnvironmentDbText();

        var configured = configuration["Import:DefaultDirectory"];
        _suppressDirectoryStatus = true;
        if (TaktWorkDirectoryHelper.TryResolveInitial(configured, out var work, out var backup, out _))
        {
            DirectoryPath = work;
            BackupDirectoryText = backup;
            _importOptions.DefaultDirectory = work;
            TaktWorkDirectoryHelper.SaveDirs(work, backup);
        }
        else if (!string.IsNullOrWhiteSpace(configured))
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
        Headers.Clear();
        Lines.Clear();
        Exclusions.Clear();
        Headers.Add(new TaktEcnHeaderRow
        {
            SourceLineNo = 1,
            SourceEcCode = "EC******01",
            SourceModel = "ALL",
            SourceTitle = "***样例设变标题***",
            SourceStatus = "发行",
            SourceIssueDate = new DateTime(2026, 1, 15),
            SourceTcjOwner = "***",
            SourcePpCode = "PP***"
        });
        Headers.Add(new TaktEcnHeaderRow
        {
            SourceLineNo = 2,
            SourceEcCode = "EC******02",
            SourceModel = "M***",
            SourceTitle = "***样例设变标题 2***",
            SourceStatus = "发行",
            SourceIssueDate = new DateTime(2026, 2, 20),
            SourceTcjOwner = "***",
            SourcePpCode = "PP***"
        });
        Headers.Add(new TaktEcnHeaderRow
        {
            SourceLineNo = 3,
            SourceEcCode = "EC******03",
            SourceModel = "ALL",
            SourceTitle = "***样例设变标题 3***",
            SourceStatus = "草稿",
            SourceIssueDate = new DateTime(2026, 3, 8),
            SourceTcjOwner = "***",
            SourcePpCode = "PP***"
        });
        StatusText = "就绪";
    }

    private string BuildEnvironmentDbText()
    {
        var mode = TaktDbWorkModeHelper.GetDisplayName(Connection.WorkMode);
        return $"{Connection.Server} / {Connection.Database}（{mode}）";
    }

    /// <summary>
    /// 应用导入目录并确保 BackFile；供工作目录页与浏览共用。
    /// </summary>
    public bool TryApplyWorkDirectory(string workPath, out string error)
    {
        if (!TaktWorkDirectoryHelper.TryApply(workPath, out var work, out var backup, out error))
            return false;

        _suppressDirectoryStatus = true;
        DirectoryPath = work;
        BackupDirectoryText = backup;
        _importOptions.DefaultDirectory = work;
        _suppressDirectoryStatus = false;
        TaktWorkDirectoryHelper.SaveDirs(work, backup);
        SetStatus("已切换导入目录", "已切换导入目录：" + work);
        return true;
    }

    /// <summary>工作目录页消息。</summary>
    public void ShowDirectoryMessage(string message) => SetStatus("目录提示", message);

    /// <summary>
    /// 导入成功后按时间戳复制源 TXT 到 BackFile。
    /// </summary>
    private string TryBackupAfterImport()
    {
        try
        {
            if (string.IsNullOrWhiteSpace(DirectoryPath))
                return string.Empty;

            if (!TaktWorkDirectoryHelper.TryApply(DirectoryPath, out _, out var backup, out var error))
                return "备份未执行：" + error;

            BackupDirectoryText = backup;
            var notes = new List<string>();
            var paths = TaktEcnFileBackupHelper.BackupImportedFiles(
                DirectoryPath,
                backup,
                msg => notes.Add(msg));
            if (paths.Count == 0)
                return notes.Count > 0
                    ? "备份：" + string.Join("；", notes)
                    : "备份：未找到可备份的 ec.txt / ec-sub.txt。";
            return "备份：" + string.Join("；", notes);
        }
        catch (Exception ex)
        {
            Log.Warning(ex, "导入后备份失败 Work={Work}", DirectoryPath);
            return "备份失败：" + ex.Message;
        }
    }

    /// <summary>
    /// 目录变更时更新状态栏（用户操作后）。
    /// </summary>
    partial void OnDirectoryPathChanged(string value)
    {
        // 目录变更后旧预览失效；不清 GC（PropertyChanged 可能逐字触发）。
        DiscardPreviewState(releasePressure: false);

        if (!_suppressDirectoryStatus
            && !string.IsNullOrWhiteSpace(value)
            && TaktWorkDirectoryHelper.TryApply(value, out _, out var backup, out _))
            BackupDirectoryText = backup;

        if (_suppressDirectoryStatus || string.IsNullOrWhiteSpace(value))
            return;
        SetStatus("已选择目录", "已选择目录：" + value);
    }

    private void SetStatus(string status, string? detail = null)
    {
        var full = string.IsNullOrWhiteSpace(detail) ? status : detail;
        StatusText = full;
        _appStatus.Set(status, full);
    }

    /// <summary>
    /// 丢弃预览/导入大对象（含 UI 绑定集合）；可选强制 LOH 回收。
    /// </summary>
    /// <param name="releasePressure">为 true 时触发托管堆压缩回收。</param>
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
    /// <param name="operType">操作类型。</param>
    /// <param name="method">方法名。</param>
    /// <param name="requestParam">已脱敏入参。</param>
    /// <param name="connectionString">落库用连接串。</param>
    /// <param name="initDb">是否 InitDb。</param>
    /// <param name="elapsedMs">耗时。</param>
    /// <param name="ex">资源耗尽异常。</param>
    private async Task HandleResourceExhaustedAsync(
        string operType,
        string method,
        string requestParam,
        string connectionString,
        bool initDb,
        int elapsedMs,
        Exception ex)
    {
        ClearHeavyState();
        var userMsg = TaktMemoryGuard.UserMessageFor(ex);
        var status = TaktMemoryGuard.IsStackExhausted(ex) ? "堆栈耗尽" : "内存不足";
        try
        {
            _operLogService.Write(
                operType,
                method,
                requestParam,
                TaktMemoryGuard.IsStackExhausted(ex)
                    ? "{\"error\":\"StackOverflow\"}"
                    : "{\"error\":\"OutOfMemory\"}",
                userMsg,
                false,
                elapsedMs,
                connectionString,
                initDb,
                ex);
        }
        catch (Exception logEx)
        {
            Log.Debug(logEx, "资源耗尽后写操作日志失败");
        }

        SetStatus(status, userMsg);
        var dialogTitle = operType switch
        {
            "preview" => "预览失败",
            "import" => "导入失败",
            "sync" => "同步失败",
            _ => "操作失败"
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

    private bool CanExecuteWhenIdle() => !IsBusy;

    /// <summary>
    /// 导入：空闲且已成功预览（无解析错误）。
    /// </summary>
    private bool CanImport() =>
        !IsBusy && _preview is not null && _preview.Errors.Count == 0;

    /// <summary>
    /// 同步：空闲、预览有效，且本目录已导入成功。
    /// </summary>
    private bool CanSync() => CanImport() && _importSucceeded;

    private bool CanDownloadExclusions() => !IsBusy && Exclusions.Count > 0;

    private bool CanDownloadPreview() => !IsBusy && (Headers.Count > 0 || Lines.Count > 0);

    /// <summary>
    /// 刷新排除清单绑定。
    /// </summary>
    /// <param name="items">排除项。</param>
    private void ReplaceExclusions(IEnumerable<TaktEcnExclusionItem> items)
    {
        Exclusions.Clear();
        foreach (var item in items)
            Exclusions.Add(item);
        DownloadExclusionsCommand.NotifyCanExecuteChanged();
    }

    /// <summary>
    /// 子表网格只绑定前 N 行，避免百万行撑爆 UI；全量仍在 <see cref="_preview"/>。
    /// </summary>
    /// <param name="allLines">预览全量子表。</param>
    private void BindPreviewLinesSample(IReadOnlyList<TaktEcnLineRow> allLines)
    {
        Lines.Clear();
        var cap = _importOptions.MaxUiPreviewLines < 1 ? 2_000 : _importOptions.MaxUiPreviewLines;
        var take = Math.Min(allLines.Count, cap);
        for (var i = 0; i < take; i++)
            Lines.Add(allLines[i]);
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
    [RelayCommand(CanExecute = nameof(CanExecuteWhenIdle))]
    private async Task BrowseAsync()
    {
        var picker = new FolderPicker
        {
            SuggestedStartLocation = PickerLocationId.Desktop,
            ViewMode = PickerViewMode.List
        };
        picker.FileTypeFilter.Add("*");
        InitializeWithWindow.Initialize(picker, TaktWindowHandleHelper.Hwnd);

        var folder = await picker.PickSingleFolderAsync();
        if (folder is not null && !string.IsNullOrWhiteSpace(folder.Path))
        {
            if (!TryApplyWorkDirectory(folder.Path, out var error))
                SetStatus("目录无效", error);
        }
        else
        {
            SetStatus("已取消选择目录");
        }
    }

    /// <summary>
    /// 读取并预览。
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanExecuteWhenIdle))]
    private async Task PreviewAsync()
    {
        var sw = Stopwatch.StartNew();
        string connectionString;
        try
        {
            connectionString = Connection.BuildConnectionString();
        }
        catch (Exception ex)
        {
            await _dialogs.ShowErrorAsync("连接失败", ex.Message);
            return;
        }

        try
        {
            TaktMemoryGuard.EnsureExecutionStack();
            IsBusy = true;
            SetStatus("正在预览...");
            // 先丢掉上一次全量预览，避免会话内重复预览造成内存叠加
            DiscardPreviewState(releasePressure: true);
            _preview = _fileService.LoadPreview(DirectoryPath.Trim());
            _importSucceeded = false;
            _previewLineTotal = _preview.Lines.Count;
            Headers.Clear();
            foreach (var row in _preview.Headers)
                Headers.Add(row);
            // UI 只绑样本行；全量保留在 _preview 供导入/同步分批写库
            BindPreviewLinesSample(_preview.Lines);
            NotifyPreviewDependentCommands();
            sw.Stop();

            if (_preview.Errors.Count > 0)
            {
                ReplaceExclusions([]);
                var msg = TaktDialogMessage.JoinSections(
                    "预览未能完成",
                    TaktDialogMessage.Section("错误明细", _preview.Errors.ToArray()));
                _operLogService.Write(
                    "preview",
                    nameof(PreviewAsync),
                    DirectoryPath,
                    string.Empty,
                    msg,
                    false,
                    (int)sw.ElapsedMilliseconds,
                    connectionString,
                    Connection.InitDb);
                SetStatus("预览失败");
                await _dialogs.ShowErrorAsync("预览失败", msg);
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
            _operLogService.Write(
                "preview",
                nameof(PreviewAsync),
                DirectoryPath,
                result,
                string.Empty,
                true,
                (int)sw.ElapsedMilliseconds,
                connectionString,
                Connection.InitDb);
            SetStatus("预览成功");
            await _dialogs.ShowInfoAsync("预览结果", result);
        }
        catch (Exception ex) when (TaktMemoryGuard.IsResourceExhausted(ex))
        {
            sw.Stop();
            await HandleResourceExhaustedAsync(
                "preview",
                nameof(PreviewAsync),
                DirectoryPath,
                connectionString,
                Connection.InitDb,
                (int)sw.ElapsedMilliseconds,
                ex);
        }
        catch (Exception ex)
        {
            sw.Stop();
            _operLogService.Write(
                "preview",
                nameof(PreviewAsync),
                DirectoryPath,
                TaktEcnOperLogPayload.BuildFailure(ex),
                TaktEcnOperLogPayload.FormatErrorMsg(ex),
                false,
                (int)sw.ElapsedMilliseconds,
                connectionString,
                Connection.InitDb,
                ex);
            SetStatus("预览失败");
            await _dialogs.ShowErrorAsync("预览失败", ex.Message);
        }
        finally
        {
            IsBusy = false;
        }
    }

    /// <summary>
    /// 导入到当前库（Takt_EcnTxt_*）；是否建表仅看 <c>Database:InitDb</c>，无列名映射。
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanImport))]
    private async Task ImportAsync()
    {
        if (_preview is null || _preview.Errors.Count > 0)
        {
            await _dialogs.ShowErrorAsync("导入失败", "请先成功预览后再操作。");
            return;
        }

        string connectionString;
        try
        {
            connectionString = Connection.BuildConnectionString();
        }
        catch (Exception ex)
        {
            await _dialogs.ShowErrorAsync("连接失败", ex.Message);
            return;
        }

        var initDb = Connection.InitDb;
        var workMode = TaktDbWorkModeHelper.GetDisplayName(Connection.WorkMode);
        const string target = "Takt_EcnTxt_EcHeader / Takt_EcnTxt_EcLine";
        var confirmed = await _dialogs.ConfirmAsync(
            "确认导入",
            TaktDialogMessage.JoinSections(
                "即将写入业务表，请确认目标无误。",
                TaktDialogMessage.Section(
                    "目标库",
                    $"服务器：{Connection.Server}",
                    $"数据库：{Connection.Database}",
                    $"工作模式：{workMode}"),
                TaktDialogMessage.Section(
                    "写入范围",
                    $"表：{target}",
                    $"主表：{_preview.Headers.Count:N0} 行",
                    $"子表：{_previewLineTotal:N0} 行（分批写入）"),
                "此操作会新增或更新业务数据。"),
            "确认导入",
            "取消");
        if (!confirmed)
        {
            SetStatus("已取消导入");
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
            SetStatus("正在导入数据库...");
            var scope = new TaktEcnImportScope
            {
                ConnectionString = connectionString,
                InitDb = initDb
            };
            var result = await _importService.ImportAsync(_preview, scope);
            sw.Stop();
            _importSucceeded = true;
            SyncToChangeDbCommand.NotifyCanExecuteChanged();
            ReplaceExclusions(result.Exclusions);
            var message = TaktDialogMessage.WriteResult(result, "导入完成");
            var backupNote = TryBackupAfterImport();
            if (!string.IsNullOrWhiteSpace(backupNote))
                message = message + Environment.NewLine + Environment.NewLine + backupNote;
            _operLogService.Write(
                "import",
                nameof(ImportAsync),
                requestParam,
                TaktEcnOperLogPayload.BuildResult(result),
                string.Empty,
                true,
                (int)sw.ElapsedMilliseconds,
                scope.ConnectionString,
                initDb);
            SetStatus("导入成功");
            await _dialogs.ShowInfoAsync("导入结果", message);
        }
        catch (Exception ex) when (TaktMemoryGuard.IsResourceExhausted(ex))
        {
            sw.Stop();
            await HandleResourceExhaustedAsync(
                "import",
                nameof(ImportAsync),
                requestParam,
                connectionString,
                initDb,
                (int)sw.ElapsedMilliseconds,
                ex);
        }
        catch (Exception ex)
        {
            sw.Stop();
            _importSucceeded = false;
            SyncToChangeDbCommand.NotifyCanExecuteChanged();
            _operLogService.Write(
                "import",
                nameof(ImportAsync),
                requestParam,
                TaktEcnOperLogPayload.BuildFailure(ex),
                TaktEcnOperLogPayload.FormatErrorMsg(ex),
                false,
                (int)sw.ElapsedMilliseconds,
                connectionString,
                initDb,
                ex);
            SetStatus("导入失败");
            await _dialogs.ShowErrorAsync("导入失败", ex.Message);
        }
        finally
        {
            IsBusy = false;
        }
    }

    /// <summary>
    /// 下载预览 Excel（主表预览 + 子表预览 两个 Sheet）。
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanDownloadPreview))]
    private Task DownloadPreviewAsync()
        => ExportExcelAsync(
            "导出预览",
            $"Ecn预览_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx",
            path => _exclusionExcelService.ExportPreview(Headers.ToList(), Lines.ToList(), path),
            Headers.Count + Lines.Count,
            _previewLineTotal > Lines.Count
                ? $"预览（界面样本 {Lines.Count:N0}/{_previewLineTotal:N0}）"
                : "预览");

    /// <summary>
    /// 下载排除清单 Excel（EPPlus）。
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanDownloadExclusions))]
    private Task DownloadExclusionsAsync()
        => ExportExcelAsync(
            "导出排除清单",
            $"Ecn排除清单_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx",
            path => _exclusionExcelService.ExportExclusions(Exclusions.ToList(), path),
            Exclusions.Count,
            "排除清单");

    /// <summary>
    /// 统一 FileSavePicker + EPPlus 导出。
    /// </summary>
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
        picker.FileTypeChoices.Add("Excel 工作簿", [".xlsx"]);
        InitializeWithWindow.Initialize(picker, TaktWindowHandleHelper.Hwnd);

        var file = await picker.PickSaveFileAsync();
        if (file is null || string.IsNullOrWhiteSpace(file.Path))
        {
            SetStatus($"已取消导出{label}。");
            return;
        }

        try
        {
            TaktMemoryGuard.EnsureExecutionStack();
            TaktMemoryGuard.EnsureFreeMemoryForRows(rowCount);
            IsBusy = true;
            export(file.Path);
            SetStatus($"{label}导出成功");
            await _dialogs.ShowInfoAsync(
                "导出结果",
                TaktDialogMessage.ExportSuccess(label, rowCount, file.Path));
        }
        catch (Exception ex) when (TaktMemoryGuard.IsResourceExhausted(ex))
        {
            TaktMemoryGuard.ReleasePressure();
            SetStatus(TaktMemoryGuard.IsStackExhausted(ex) ? "堆栈耗尽" : "内存不足");
            await _dialogs.ShowErrorAsync("导出失败", TaktMemoryGuard.UserMessageFor(ex));
        }
        catch (Exception ex)
        {
            SetStatus($"{label}导出失败");
            await _dialogs.ShowErrorAsync("导出失败", ex.Message);
        }
        finally
        {
            IsBusy = false;
        }
    }

    /// <summary>
    /// 同步到设变 DB（PP_SapEcn / PP_SapEcnSub，不 InitDb）。
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanSync))]
    private async Task SyncToChangeDbAsync()
    {
        if (!_importSucceeded || _preview is null || _preview.Errors.Count > 0)
        {
            await _dialogs.ShowErrorAsync("同步失败", "请先成功导入后再同步。");
            return;
        }

        string connectionString;
        try
        {
            connectionString = Connection.BuildConnectionString();
        }
        catch (Exception ex)
        {
            await _dialogs.ShowErrorAsync("连接失败", ex.Message);
            return;
        }

        var workMode = TaktDbWorkModeHelper.GetDisplayName(Connection.WorkMode);
        const string target = "PP_SapEcn / PP_SapEcnSub";
        var confirmed = await _dialogs.ConfirmAsync(
            "确认同步到设变DB",
            TaktDialogMessage.JoinSections(
                "即将写入正式设变表，请确认目标无误。",
                TaktDialogMessage.Section(
                    "目标库",
                    $"服务器：{Connection.Server}",
                    $"数据库：{Connection.Database}",
                    $"工作模式：{workMode}",
                    "说明：同步不会执行 InitDb"),
                TaktDialogMessage.Section("写入范围", $"表：{target}"),
                "此操作会覆盖对应设变号的设变数据。"),
            "确认同步",
            "取消");
        if (!confirmed)
        {
            SetStatus("已取消同步");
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
            SetStatus("正在同步到设变DB...");
            var result = await _sapSyncService.SyncAsync(_preview, connectionString);
            sw.Stop();
            ReplaceExclusions(result.Exclusions);
            var message = TaktDialogMessage.WriteResult(result, "同步完成");
            _operLogService.Write(
                "sync",
                nameof(SyncToChangeDbAsync),
                requestParam,
                TaktEcnOperLogPayload.BuildResult(result),
                string.Empty,
                true,
                (int)sw.ElapsedMilliseconds,
                connectionString,
                initDb: false);
            // 同步完成后全量预览不再需要，立即释放以免长时驻留导致内存枯竭
            ClearHeavyState();
            SetStatus("同步成功");
            await _dialogs.ShowInfoAsync("同步结果", message);
        }
        catch (Exception ex) when (TaktMemoryGuard.IsResourceExhausted(ex))
        {
            sw.Stop();
            await HandleResourceExhaustedAsync(
                "sync",
                nameof(SyncToChangeDbAsync),
                requestParam,
                connectionString,
                initDb: false,
                (int)sw.ElapsedMilliseconds,
                ex);
        }
        catch (Exception ex)
        {
            sw.Stop();
            _operLogService.Write(
                "sync",
                nameof(SyncToChangeDbAsync),
                requestParam,
                TaktEcnOperLogPayload.BuildFailure(ex),
                TaktEcnOperLogPayload.FormatErrorMsg(ex),
                false,
                (int)sw.ElapsedMilliseconds,
                connectionString,
                initDb: false,
                exception: ex);
            SetStatus("同步失败");
            await _dialogs.ShowErrorAsync("同步失败", ex.Message);
        }
        finally
        {
            IsBusy = false;
        }
    }
}