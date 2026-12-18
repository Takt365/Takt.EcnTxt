// ========================================
// 项目名称：节拍·Takt.EcnTxt
// 命名空间：Takt.Wpf.Views
// 文件名称：TaktMessageWindow.xaml.cs
// 创建时间：2026-12-15
// 创建人：Takt365(Cursor AI)
// 功能描述：提示/错误窗（TitleBar 关闭；点正文可关）。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Takt.Wpf.Helpers;

namespace Takt.Wpf.Views;

/// <summary>
/// 提示/错误弹出窗：Mica + TitleBar；无底栏按钮。
/// </summary>
public sealed partial class TaktMessageWindow : Window
{
    /// <summary>
    /// 消息种类（决定图标与主题色）。
    /// </summary>
    public enum MessageKind
    {
        /// <summary>成功/提示。</summary>
        Success,

        /// <summary>错误。</summary>
        Error
    }

    private readonly TaskCompletionSource _closed = new();

    /// <summary>
    /// 构造并绑定标题、正文、种类样式。
    /// </summary>
    /// <param name="title">标题。</param>
    /// <param name="message">正文。</param>
    /// <param name="kind">种类。</param>
    public TaktMessageWindow(string title, string message, MessageKind kind)
    {
        InitializeComponent();
        TaktThemeHelper.Register(this);

        ExtendsContentIntoTitleBar = true;
        SetTitleBar(AppTitleBar);
        AppWindow.SetIcon("Assets/takt-txt.ico");

        if (AppWindow.Presenter is OverlappedPresenter presenter)
        {
            presenter.IsMinimizable = false;
            presenter.IsMaximizable = false;
            presenter.IsResizable = false;
        }

        var safeTitle = string.IsNullOrWhiteSpace(title)
            ? (kind == MessageKind.Error ? "错误" : "提示")
            : title.Trim();

        Title = safeTitle;
        AppTitleBar.Title = safeTitle;
        KindTitleText.Text = safeTitle;
        MessageText.Text = message ?? string.Empty;
        ApplyKindChrome(kind);

        TaktWindowPlacementHelper.CenterOnWorkArea(AppWindow, 560, 320);
        Closed += (_, _) => _closed.TrySetResult();
    }

    /// <summary>
    /// 显示窗口并在关闭后完成。
    /// </summary>
    /// <returns>关闭后完成的任务。</returns>
    public Task WaitClosedAsync()
    {
        Activate();
        return _closed.Task;
    }

    /// <summary>
    /// 正文点击：无选中文字时关闭。
    /// </summary>
    private void OnBodyTapped(object sender, TappedRoutedEventArgs e)
    {
        if (MessageText.SelectedText.Length > 0)
            return;
        Close();
    }

    /// <summary>
    /// 按种类设置图标与主题前景色。
    /// </summary>
    private void ApplyKindChrome(MessageKind kind)
    {
        if (kind == MessageKind.Error)
        {
            KindIcon.Symbol = Symbol.Important;
            if (TryGetThemeBrush("SystemFillColorCriticalBrush", out var critical))
                KindIcon.Foreground = critical;
            return;
        }

        KindIcon.Symbol = Symbol.Accept;
        if (TryGetThemeBrush("SystemFillColorSuccessBrush", out var success))
            KindIcon.Foreground = success;
    }

    /// <summary>
    /// 从应用资源取画刷。
    /// </summary>
    private static bool TryGetThemeBrush(string key, out Brush brush)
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
