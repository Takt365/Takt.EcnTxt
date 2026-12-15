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

        Title = $"登录 — {TaktBrand.ProductName}";
        AppTitleBar.Title = Title;

        ExtendsContentIntoTitleBar = true;
        SetTitleBar(AppTitleBar);
        AppWindow.SetIcon("Assets/takt-logo.ico");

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
            _hostInfo ??= new TaktHostInfoWindow(ViewModel);
            _hostInfo.Activate();
        };

        Closed += (_, _) =>
        {
            TaktWindowCloseHelper.TryClose(_hostInfo);
            _hostInfo = null;
            ViewModel.EnsureFailureLoggedOnAbort();
            if (!_completed)
                LoginCompleted?.Invoke(false);
        };
    }

}
