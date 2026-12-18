// ========================================
// 项目名称：节拍·Takt.EcnTxt
// 命名空间：Takt.Wpf.Views
// 文件名称：TaktLoginWindow.xaml.cs
// 创建时间：2026-12-15
// 创建人：Takt365(Cursor AI)
// 功能描述：启动登录窗。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Takt.Wpf.Helpers;
using Takt.Wpf.Services;
using Takt.Wpf.ViewModels;

namespace Takt.Wpf.Views;

/// <summary>
/// 启动登录窗体。
/// </summary>
public sealed partial class TaktLoginWindow : Window
{
    private bool _completed;
    private bool _themeSwitchSyncing;
    private TaktHostInfoWindow? _hostInfo;

    /// <summary>
    /// 登录结束；true=成功。
    /// </summary>
    public event Action<bool>? LoginCompleted;

    /// <summary>
    /// 绑定的 ViewModel。
    /// </summary>
    public TaktLoginViewModel ViewModel { get; }

    /// <summary>
    /// 产品名（登录品牌区）。
    /// </summary>
    public string ProductName => TaktBrand.ProductName;

    /// <summary>
    /// 品牌副标。
    /// </summary>
    public string Tagline => TaktBrand.Tagline;

    /// <summary>
    /// 品牌口号。
    /// </summary>
    public string Slogan => TaktBrand.Slogan;

    /// <summary>
    /// 构造函数。
    /// </summary>
    public TaktLoginWindow(TaktLoginViewModel viewModel, ITaktDialogService dialogs)
    {
        ViewModel = viewModel;
        InitializeComponent();
        TaktThemeHelper.Register(this);
        if (Content is FrameworkElement root)
            root.Loaded += (_, _) => TaktThemeHelper.Reapply(this);

        Title = $"登录 — {TaktBrand.ProductName}";
        AppTitleBar.Title = Title;

        ExtendsContentIntoTitleBar = true;
        SetTitleBar(AppTitleBar);
        SyncThemeSwitch();
        TaktThemeHelper.ThemeChanged += OnThemeChanged;
        AppWindow.SetIcon("Assets/takt-txt.ico");

        if (TaktDocsScreenshotMode.Enabled)
        {
            SystemBackdrop = null;
            if (Content is Microsoft.UI.Xaml.Controls.Panel rootPanel)
                rootPanel.Background = new Microsoft.UI.Xaml.Media.SolidColorBrush(Microsoft.UI.Colors.White);
        }

        if (AppWindow.Presenter is OverlappedPresenter presenter)
        {
            presenter.IsMinimizable = false;
            presenter.IsMaximizable = false;
            presenter.IsResizable = false;
        }

        TaktWindowPlacementHelper.CenterOnWorkArea(AppWindow, 0.5);
        dialogs.Attach(this);

        ViewModel.CloseRequested += accepted =>
        {
            _completed = true;
            LoginCompleted?.Invoke(accepted);
        };
        ViewModel.ShowHostInfoRequested += () =>
        {
            if (_hostInfo is null)
            {
                _hostInfo = new TaktHostInfoWindow(ViewModel);
                _hostInfo.Closed += (_, _) => _hostInfo = null;
            }

            TaktWindowPlacementHelper.ShowAboveOwner(_hostInfo, this);
        };

        Closed += (_, _) =>
        {
            TaktThemeHelper.ThemeChanged -= OnThemeChanged;
            TaktWindowCloseHelper.TryClose(_hostInfo);
            _hostInfo = null;
            ViewModel.EnsureFailureLoggedOnAbort();
            if (!_completed)
                LoginCompleted?.Invoke(false);
        };
    }

    private void OnThemeChanged(ElementTheme _) => SyncThemeSwitch();

    private void SyncThemeSwitch()
    {
        _themeSwitchSyncing = true;
        ThemeSwitch.IsOn = TaktThemeHelper.Current == ElementTheme.Dark;
        ThemeSwitch.OnContent = null;
        ThemeSwitch.OffContent = null;
        _themeSwitchSyncing = false;
        ToolTipService.SetToolTip(ThemeSwitch, ThemeSwitch.IsOn ? "当前：暗黑" : "当前：明亮");
    }

    private void OnThemeSwitchToggled(object sender, RoutedEventArgs e)
    {
        if (_themeSwitchSyncing)
            return;
        TaktThemeHelper.SetTheme(ThemeSwitch.IsOn ? ElementTheme.Dark : ElementTheme.Light);
        TaktThemeHelper.Reapply(this);
    }
}
