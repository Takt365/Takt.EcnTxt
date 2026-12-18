// ========================================
// 项目名称：节拍·Takt.EcnTxt
// 命名空间：Takt.Wpf.Views
// 文件名称：TaktSystemInfoView.xaml.cs
// 创建时间：2026-12-18
// 创建人：Takt365(Cursor AI)
// 功能描述：系统信息：当前内部库连接摘要。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Microsoft.UI.Xaml.Controls;
using Takt.Wpf.ViewModels;

namespace Takt.Wpf.Views;

/// <summary>
/// 系统信息：当前内部库连接摘要。
/// </summary>
public sealed partial class TaktSystemInfoView : UserControl
{
    public TaktEcnImportViewModel ViewModel { get; private set; } = null!;

    public TaktSystemInfoView()
    {
        InitializeComponent();
    }

    public void Attach(TaktEcnImportViewModel viewModel)
    {
        ViewModel = viewModel;
        DataContext = viewModel;
    }
}
