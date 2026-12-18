// ========================================
// 项目名称：节拍·Takt.EcnTxt
// 命名空间：Takt.Wpf.Services
// 文件名称：TaktDialogService.cs
// 创建时间：2026-12-15
// 创建人：Takt365(Cursor AI)
// 功能描述：提示窗 TitleBar；确认用 Gallery ContentDialog。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Serilog;
using Takt.Models.Security;
using Takt.Wpf.Helpers;
using Takt.Wpf.Views;
using WinRT.Interop;

namespace Takt.Wpf.Services;

/// <summary>
/// 对话框服务：提示/错误走消息窗；确认走 ContentDialog。
/// </summary>
public sealed class TaktDialogService : ITaktDialogService
{
    private Window? _window;
    private XamlRoot? _xamlRoot;
    private FrameworkElement? _root;
    private RoutedEventHandler? _loadedHandler;

    /// <summary>
    /// 附着窗口：写 HWND；Loaded 后写 XamlRoot。
    /// </summary>
    /// <param name="window">活动窗口。</param>
    public void Attach(Window window)
    {
        DetachRootHandler();
        _window = window;
        _xamlRoot = null;
        TaktWindowHandleHelper.Hwnd = WindowNative.GetWindowHandle(window);

        if (window.Content is not FrameworkElement root)
            return;

        _root = root;
        if (root.XamlRoot is not null)
        {
            _xamlRoot = root.XamlRoot;
            return;
        }

        _loadedHandler = OnRootLoaded;
        root.Loaded += _loadedHandler;
    }

    /// <summary>
    /// Content Loaded：缓存 XamlRoot 并刷新 HWND。
    /// </summary>
    private void OnRootLoaded(object sender, RoutedEventArgs e)
    {
        DetachRootHandler();
        if (sender is FrameworkElement fe)
            _xamlRoot = fe.XamlRoot;
        if (_window is not null)
            TaktWindowHandleHelper.Hwnd = WindowNative.GetWindowHandle(_window);
    }

    /// <summary>
    /// 解除根元素 Loaded 订阅。
    /// </summary>
    private void DetachRootHandler()
    {
        if (_root is not null && _loadedHandler is not null)
            _root.Loaded -= _loadedHandler;
        _root = null;
        _loadedHandler = null;
    }

    /// <summary>
    /// 显示成功提示（消息窗：TitleBar × / 点正文关闭）。
    /// </summary>
    public Task ShowInfoAsync(string title, string message)
        => ShowMessageWindowAsync(
            title,
            TaktSecretSanitizer.Mask(message),
            TaktMessageWindow.MessageKind.Success);

    /// <summary>
    /// 显示错误提示（消息窗：TitleBar × / 点正文关闭）。
    /// </summary>
    public Task ShowErrorAsync(string title, string message)
        => ShowMessageWindowAsync(
            title,
            TaktSecretSanitizer.Mask(message),
            TaktMessageWindow.MessageKind.Error);

    /// <summary>
    /// 确认框（Gallery ContentDialog：主钮 Primary，取消 Info）。
    /// </summary>
    public async Task<bool> ConfirmAsync(
        string title,
        string message,
        string primaryButtonText = "确认",
        string closeButtonText = "取消")
    {
        var xamlRoot = ResolveXamlRoot();
        if (xamlRoot is null)
        {
            Log.Warning("TaktDialogService 未附着 XamlRoot，确认框视为取消：{Title}", title);
            return false;
        }

        var safeTitle = string.IsNullOrWhiteSpace(title) ? "确认" : title.Trim();
        var dialog = CreateConfirmDialog(xamlRoot);
        dialog.Title = CreateConfirmTitle(safeTitle);
        dialog.Content = CreateConfirmBody(TaktSecretSanitizer.Mask(message), xamlRoot);
        dialog.PrimaryButtonText = primaryButtonText;
        dialog.CloseButtonText = closeButtonText;
        dialog.DefaultButton = ContentDialogButton.Primary;
        dialog.PrimaryButtonStyle = RequireStyle("PrimaryButtonStyle");
        dialog.CloseButtonStyle = RequireStyle("InfoButtonStyle");

        try
        {
            var result = await dialog.ShowAsync();
            return result == ContentDialogResult.Primary;
        }
        catch (Exception ex)
        {
            Log.Warning(ex, "确认对话框显示失败：{Title}", title);
            return false;
        }
    }

    /// <summary>
    /// 打开消息窗并等待关闭。
    /// </summary>
    private async Task ShowMessageWindowAsync(
        string title,
        string message,
        TaktMessageWindow.MessageKind kind)
    {
        try
        {
            var window = new TaktMessageWindow(title, message, kind);
            await window.WaitClosedAsync();
        }
        catch (Exception ex)
        {
            Log.Warning(ex, "消息窗显示失败：{Title}", title);
        }
    }

    /// <summary>
    /// 创建确认用 ContentDialog（资源键控制宽，520–640）。
    /// </summary>
    private static ContentDialog CreateConfirmDialog(XamlRoot xamlRoot)
    {
        var rootW = xamlRoot.Size.Width;
        var maxW = rootW > 0 ? Math.Clamp(rootW * 0.72, 520, 640) : 640;
        var dialog = new ContentDialog
        {
            XamlRoot = xamlRoot,
            FullSizeDesired = false
        };
        dialog.Resources["ContentDialogMinWidth"] = 520.0;
        dialog.Resources["ContentDialogMaxWidth"] = maxW;
        TaktThemeHelper.ApplyToContentDialog(dialog);
        return dialog;
    }

    /// <summary>
    /// 确认框标题：警告图标 + 文案。
    /// </summary>
    private static UIElement CreateConfirmTitle(string title)
    {
        var panel = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            Spacing = 12
        };

        var icon = new SymbolIcon
        {
            Symbol = Symbol.Important,
            VerticalAlignment = VerticalAlignment.Center
        };
        if (TryFindBrush("SystemFillColorCautionBrush", out var brush))
            icon.Foreground = brush;
        panel.Children.Add(icon);

        panel.Children.Add(new TextBlock
        {
            Text = title,
            FontSize = 20,
            FontWeight = FontWeights.SemiBold,
            VerticalAlignment = VerticalAlignment.Center,
            TextWrapping = TextWrapping.WrapWholeWords
        });

        return panel;
    }

    /// <summary>
    /// 确认框正文：可滚动可选中文本。
    /// </summary>
    private static UIElement CreateConfirmBody(string message, XamlRoot xamlRoot)
    {
        var rootH = xamlRoot.Size.Height;
        var maxBodyHeight = rootH > 0
            ? Math.Clamp(rootH * 0.4, 180, 360)
            : 280;

        return new ScrollViewer
        {
            VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
            HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
            MaxHeight = maxBodyHeight,
            Content = new TextBlock
            {
                Text = message,
                TextWrapping = TextWrapping.WrapWholeWords,
                IsTextSelectionEnabled = true,
                FontSize = 14,
                LineHeight = 24
            }
        };
    }

    private XamlRoot? ResolveXamlRoot()
    {
        if (_window?.Content is FrameworkElement fe && fe.XamlRoot is not null)
        {
            _xamlRoot = fe.XamlRoot;
            return _xamlRoot;
        }

        return _xamlRoot;
    }

    private static Style RequireStyle(string key)
    {
        if (TryFindStyle(key, out var style))
            return style;

        throw new InvalidOperationException(
            $"未找到按钮样式 `{key}`。请确认 TaktApp.xaml 已合并 TaktButtonStyles.xaml。");
    }

    private static bool TryFindStyle(string key, out Style style)
    {
        style = null!;
        var resources = Application.Current?.Resources;
        if (resources is null)
            return false;

        if (resources.TryGetValue(key, out var direct) && direct is Style found)
        {
            style = found;
            return true;
        }

        foreach (var dict in resources.MergedDictionaries)
        {
            if (dict.TryGetValue(key, out var nested) && nested is Style nestedStyle)
            {
                style = nestedStyle;
                return true;
            }
        }

        return false;
    }

    private static bool TryFindBrush(string key, out Brush brush)
    {
        brush = null!;
        var resources = Application.Current?.Resources;
        if (resources is null)
            return false;

        if (resources.TryGetValue(key, out var direct) && direct is Brush found)
        {
            brush = found;
            return true;
        }

        foreach (var dict in resources.MergedDictionaries)
        {
            if (dict.TryGetValue(key, out var nested) && nested is Brush nestedBrush)
            {
                brush = nestedBrush;
                return true;
            }
        }

        return false;
    }
}
