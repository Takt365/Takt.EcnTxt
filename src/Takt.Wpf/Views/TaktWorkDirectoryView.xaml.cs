// ========================================
// 项目名称：节拍·Takt.EcnTxt
// 命名空间：Takt.Wpf.Views
// 文件名称：TaktWorkDirectoryView.xaml.cs
// 创建时间：2026-12-18
// 创建人：Takt365(Cursor AI)
// 功能描述：工作目录：导入目录 + BackFile 备份目录。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Helpers;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Takt.Services.Interfaces.Auth;
using Takt.Services.Interfaces.Biz;
using Takt.Wpf.ViewModels;
using WinRT.Interop;
using Windows.Storage.Pickers;
using Takt.Wpf.Services;

namespace Takt.Wpf.Views;

/// <summary>
/// 工作目录：导入目录 + BackFile 备份目录。
/// </summary>
public sealed partial class TaktWorkDirectoryView : UserControl
{
    /// <summary>
    /// 页面视图模型。
    /// </summary>
    public TaktEcnImportViewModel ViewModel { get; private set; } = null!;

    public TaktWorkDirectoryView()
    {
        InitializeComponent();
    }

    public void Attach(TaktEcnImportViewModel viewModel)
    {
        ViewModel = viewModel;
        DataContext = viewModel;
    }

    private async void OnSwitchDirectoryClick(object sender, RoutedEventArgs e)
    {
        if (ViewModel is null || !ViewModel.CanSwitchDirectory)
            return;
        if (!ViewModel.CanSwitchWorkDirectory())
            return;

        var picker = new FolderPicker
        {
            SuggestedStartLocation = PickerLocationId.Desktop,
            ViewMode = PickerViewMode.List
        };
        picker.FileTypeFilter.Add("*");
        InitializeWithWindow.Initialize(picker, TaktWindowHandleHelper.Hwnd);

        var folder = await picker.PickSingleFolderAsync();
        if (folder is null || TaktStringHelper.IsNullOrWhiteSpace(folder.Path))
            return;

        if (!ViewModel.TryApplyWorkDirectory(folder.Path, out var error))
            ViewModel.ShowDirectoryMessage(error);
    }
}
