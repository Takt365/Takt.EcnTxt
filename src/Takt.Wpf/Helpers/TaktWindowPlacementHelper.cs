// ========================================
// 项目名称：节拍·Takt.EcnTxt
// 命名空间：Takt.Wpf.Helpers
// 文件名称：TaktWindowPlacementHelper.cs
// 创建时间：2026-12-15
// 创建人：Takt365(Cursor AI)
// 功能描述：窗口相对显示器工作区居中（MoveAndResize）。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Microsoft.UI.Windowing;
using Windows.Graphics;

namespace Takt.Wpf.Helpers;

/// <summary>
/// AppWindow 工作区居中放置。
/// </summary>
public static class TaktWindowPlacementHelper
{
    /// <summary>
    /// 按固定像素宽高，相对最近显示器工作区居中。
    /// </summary>
    /// <param name="appWindow">目标 AppWindow。</param>
    /// <param name="width">宽度（像素）。</param>
    /// <param name="height">高度（像素）。</param>
    public static void CenterOnWorkArea(AppWindow appWindow, int width, int height)
    {
        ArgumentNullException.ThrowIfNull(appWindow);
        if (width < 1 || height < 1)
            throw new ArgumentOutOfRangeException(nameof(width), "宽高必须为正。");

        var work = DisplayArea.GetFromWindowId(appWindow.Id, DisplayAreaFallback.Nearest).WorkArea;
        width = Math.Min(width, work.Width);
        height = Math.Min(height, work.Height);
        var x = work.X + (work.Width - width) / 2;
        var y = work.Y + (work.Height - height) / 2;
        appWindow.MoveAndResize(new RectInt32(x, y, width, height));
    }

    /// <summary>
    /// 按工作区宽高比例居中（例如 0.9 表示占工作区九成）。
    /// </summary>
    /// <param name="appWindow">目标 AppWindow。</param>
    /// <param name="widthRatio">宽度比例（0–1）。</param>
    /// <param name="heightRatio">高度比例（0–1）；缺省与宽度相同。</param>
    public static void CenterOnWorkArea(AppWindow appWindow, double widthRatio, double? heightRatio = null)
    {
        ArgumentNullException.ThrowIfNull(appWindow);
        var wr = Math.Clamp(widthRatio, 0.2, 1.0);
        var hr = Math.Clamp(heightRatio ?? widthRatio, 0.2, 1.0);
        var work = DisplayArea.GetFromWindowId(appWindow.Id, DisplayAreaFallback.Nearest).WorkArea;
        var width = Math.Max(1, (int)Math.Round(work.Width * wr));
        var height = Math.Max(1, (int)Math.Round(work.Height * hr));
        CenterOnWorkArea(appWindow, width, height);
    }
}
