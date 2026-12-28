// ========================================
// 项目名称：节拍·Takt.EcnTxt
// 命名空间：Takt.Wpf.Views
// 文件名称：TaktEcnQueryView.xaml.cs
// 创建时间：2026-12-15
// 创建人：Takt365(Cursor AI)
// 功能描述：设变查询页。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Takt.Models.Dtos.Auth;
using Takt.Models.Dtos.Biz;
using Takt.Wpf.ViewModels;

namespace Takt.Wpf.Views;

/// <summary>
/// 设变查询页。
/// </summary>
public sealed partial class TaktEcnQueryView : UserControl
{
    /// <summary>
    /// 构造函数。
    /// </summary>
    public TaktEcnQueryView()
    {
        InitializeComponent();
    }

    /// <summary>
    /// 打开主表选中行的子表明细。
    /// </summary>
    /// <param name="sender">
    /// 明细按钮。
    /// </param>
    /// <param name="e">
    /// 路由事件。
    /// </param>
    private void OnShowOrderLinesClick(object sender, RoutedEventArgs e)
    {
        if (sender is FrameworkElement { DataContext: TaktEcnOrderDto row }
            && DataContext is TaktEcnQueryViewModel vm
            && vm.CanShowLines())
        {
            vm.SelectedOrder = row;
            tabQuery.SelectedItem = tbiLines;
        }
    }
}
