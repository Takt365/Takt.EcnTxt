// ========================================
// 项目名称：节拍·Takt.EcnTxt
// 命名空间：Takt.Wpf.ViewModels
// 文件名称：TaktMainViewModel.cs
// 创建时间：2026-12-15
// 创建人：Takt365(Cursor AI)
// 功能描述：主窗口状态栏与子页引用。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using CommunityToolkit.Mvvm.ComponentModel;
using Takt.Wpf.Helpers;
using Takt.Wpf.Services;

namespace Takt.Wpf.ViewModels;

/// <summary>
/// 主窗口 ViewModel。
/// </summary>
public partial class TaktMainViewModel : ObservableObject
{
    /// <summary>
    /// 导入页。
    /// </summary>
    public TaktEcnImportViewModel Import { get; }

    /// <summary>
    /// 查询页。
    /// </summary>
    public TaktEcnQueryViewModel Query { get; }

    /// <summary>
    /// 状态栏左侧执行状态（最多 40 字）。
    /// </summary>
    [ObservableProperty]
    public partial string ExecutionStatusText { get; set; } = "就绪";

    /// <summary>
    /// 完整状态文案（悬停提示）。
    /// </summary>
    [ObservableProperty]
    public partial string ExecutionStatusDetailText { get; set; } = "就绪";

    /// <summary>
    /// 状态栏中间版权文案。
    /// </summary>
    public string CopyrightText { get; } = TaktAppCopyright.Text;

    /// <summary>
    /// 状态栏右侧版本文案。
    /// </summary>
    public string VersionText { get; } = TaktAppCopyright.VersionText;

    /// <summary>
    /// 构造函数。
    /// </summary>
    public TaktMainViewModel(
        TaktEcnImportViewModel import,
        TaktEcnQueryViewModel query,
        ITaktAppStatusService appStatus)
    {
        Import = import;
        Query = query;
        appStatus.Changed += (_, _) => ApplyStatus(appStatus);
        appStatus.Set("就绪");
        ApplyStatus(appStatus);
    }

    private void ApplyStatus(ITaktAppStatusService appStatus)
    {
        ExecutionStatusText = TaktAppStatusService.TruncateForStatusBar(appStatus.Message);
        ExecutionStatusDetailText = appStatus.DetailMessage;
    }
}
