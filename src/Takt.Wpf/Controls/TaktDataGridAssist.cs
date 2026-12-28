// ========================================
// 项目名称：节拍·Takt.EcnTxt
// 命名空间：Takt.Wpf.Controls
// 文件名称：TaktDataGridAssist.cs
// 创建时间：2026-12-15
// 创建人：Takt365(Cursor AI)
// 功能描述：DataGrid 附加属性：自动列套用可选中样式，行加载时写入悬停全文。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Helpers;
using CommunityToolkit.WinUI.UI.Controls;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;

namespace Takt.Wpf.Controls;

/// <summary>
/// DataGrid 附加行为：自动生成文本列可选中复制；行加载后为单元格写入 ToolTip 全文。
/// </summary>
/// <remarks>
/// WinUI 的 Style Setter 不能对 <c>ToolTipService.ToolTip</c> 使用 <c>{Binding}</c>
///（会解析到 Setter 自身并报 BindingExpression path error），故 ToolTip 在 <see cref="DataGrid.LoadingRow"/> 中设置。
/// </remarks>
public static class TaktDataGridAssist
{
    private const string CellTextStyleKey = "TaktDataGridCellTextStyle";

    /// <summary>
    /// 标识是否为 DataGrid 是否启用可复制文本列样式。
    /// </summary>
    public static readonly DependencyProperty CopyableCellsProperty =
        DependencyProperty.RegisterAttached(
            "CopyableCells",
            typeof(bool),
            typeof(TaktDataGridAssist),
            new PropertyMetadata(false, OnCopyableCellsChanged));

    /// <summary>
    /// 设置是否启用可复制文本列。
    /// </summary>
    /// <param name="element">
    /// 目标 DataGrid。
    /// </param>
    /// <param name="value">
    /// 为 true 时套用单元格文本样式。
    /// </param>
    public static void SetCopyableCells(DependencyObject element, bool value) =>
        element.SetValue(CopyableCellsProperty, value);

    /// <summary>
    /// 读取是否已是否启用可复制文本列。
    /// </summary>
    /// <param name="element">
    /// 目标 DataGrid。
    /// </param>
    /// <returns>
    /// 已是否启用时为 true。
    /// </returns>
    public static bool GetCopyableCells(DependencyObject element) =>
        (bool)element.GetValue(CopyableCellsProperty);

    private static void OnCopyableCellsChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is not DataGrid grid)
            return;

        grid.AutoGeneratingColumn -= OnAutoGeneratingColumn;
        grid.LoadingRow -= OnLoadingRow;
        if (e.NewValue is not true)
            return;

        grid.AutoGeneratingColumn += OnAutoGeneratingColumn;
        grid.LoadingRow += OnLoadingRow;
        foreach (var column in grid.Columns)
            ApplyElementStyle(column);
    }

    private static void OnAutoGeneratingColumn(object? sender, DataGridAutoGeneratingColumnEventArgs e) =>
        ApplyElementStyle(e.Column);

    private static void OnLoadingRow(object? sender, DataGridRowEventArgs e)
    {
        var row = e.Row;
        void Apply() => ApplyToolTips(row);

        if (row.IsLoaded)
            Apply();
        else
            row.Loaded += OnRowLoadedOnce;

        void OnRowLoadedOnce(object s, RoutedEventArgs _)
        {
            row.Loaded -= OnRowLoadedOnce;
            Apply();
        }
    }

    private static void ApplyToolTips(DependencyObject root)
    {
        TaktVisualTree.Walk(root, current =>
        {
            if (current is TextBlock textBlock && textBlock.IsTextSelectionEnabled)
            {
                var text = textBlock.Text;
                ToolTipService.SetToolTip(
                    textBlock,
                    TaktStringHelper.IsNullOrWhiteSpace(text) ? null : text);
            }

            return true;
        });
    }

    private static void ApplyElementStyle(DataGridColumn column)
    {
        if (column is DataGridCheckBoxColumn || column is not DataGridBoundColumn bound)
            return;

        if (TryGetCellTextStyle(out var style))
            bound.ElementStyle = style;

        column.Width = new DataGridLength(1, DataGridLengthUnitType.Star);
        if (column.MinWidth < 80)
            column.MinWidth = 80;
    }

    private static bool TryGetCellTextStyle(out Style style)
    {
        style = null!;
        if (Application.Current?.Resources.TryGetValue(CellTextStyleKey, out var resource) != true
            || resource is not Style resolved)
            return false;

        style = resolved;
        return true;
    }
}
