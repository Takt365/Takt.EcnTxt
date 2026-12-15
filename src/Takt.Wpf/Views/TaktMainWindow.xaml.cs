// ========================================
// 项目名称：节拍·Takt.EcnTxt
// 命名空间：Takt.Wpf.Views
// 文件名称：TaktMainWindow.xaml.cs
// 创建时间：2026-12-15
// 创建人：Takt365(Cursor AI)
// 功能描述：主窗口（默认最大化；还原前先写入居中还原矩形）。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Microsoft.UI.Dispatching;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Takt.Wpf.Helpers;
using Takt.Wpf.Services;
using Takt.Wpf.ViewModels;

namespace Takt.Wpf.Views;

/// <summary>
/// 主窗口。
/// </summary>
public sealed partial class TaktMainWindow : Window
{
    private OverlappedPresenterState? _lastPresenterState;
    private bool _isCentering;

    /// <summary>
    /// 主 ViewModel。
    /// </summary>
    public TaktMainViewModel ViewModel { get; }

    /// <summary>
    /// 构造函数。
    /// </summary>
    public TaktMainWindow(TaktMainViewModel viewModel, ITaktDialogService dialogs)
    {
        ViewModel = viewModel;
        InitializeComponent();

        Title = TaktBrand.ProductName;
        AppTitleBar.Title = TaktBrand.ProductName;

        ExtendsContentIntoTitleBar = true;
        SetTitleBar(AppTitleBar);
        AppWindow.SetIcon("Assets/takt-logo.ico");
        AppWindow.SetPresenter(AppWindowPresenterKind.Overlapped);

        // 必须先写入「还原时」的居中矩形，再 Maximize；
        // 否则还原会回到系统默认左上角位置（截图即此现象）。
        TaktWindowPlacementHelper.CenterOnWorkArea(AppWindow, 0.9);
        if (AppWindow.Presenter is OverlappedPresenter startup)
        {
            _lastPresenterState = startup.State;
            startup.Maximize();
            _lastPresenterState = OverlappedPresenterState.Maximized;
        }

        AppWindow.Changed += OnAppWindowChanged;

        ImportView.DataContext = ViewModel.Import;
        QueryView.DataContext = ViewModel.Query;
        dialogs.Attach(this);
    }

    /// <summary>
    /// 从最大化还原时，推迟一拍再居中，避免被 Windows 还原矩形盖掉。
    /// </summary>
    private void OnAppWindowChanged(AppWindow sender, AppWindowChangedEventArgs args)
    {
        if (sender.Presenter is not OverlappedPresenter presenter)
            return;

        var state = presenter.State;
        var leftMaximized = _lastPresenterState == OverlappedPresenterState.Maximized
                            && state == OverlappedPresenterState.Restored;
        _lastPresenterState = state;

        if (!leftMaximized)
            return;
        if (_isCentering)
            return;

        // Windows 会在 Presenter 切换后异步套用旧还原位置；下一消息泵再居中才能生效
        DispatcherQueue.TryEnqueue(DispatcherQueuePriority.Normal, () =>
        {
            if (_isCentering)
                return;
            if (AppWindow.Presenter is not OverlappedPresenter p
                || p.State != OverlappedPresenterState.Restored)
                return;

            _isCentering = true;
            try
            {
                TaktWindowPlacementHelper.CenterOnWorkArea(AppWindow, 0.9);
            }
            finally
            {
                _isCentering = false;
            }
        });
    }

    private void OnNavSelectionChanged(NavigationView sender, NavigationViewSelectionChangedEventArgs args)
    {
        if (args.SelectedItem is not NavigationViewItem item || item.Tag is not string tag)
            return;

        var import = tag == "Import";
        ImportView.Visibility = import ? Visibility.Visible : Visibility.Collapsed;
        QueryView.Visibility = import ? Visibility.Collapsed : Visibility.Visible;
    }
}
