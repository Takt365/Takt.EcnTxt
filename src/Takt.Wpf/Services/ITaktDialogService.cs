// ========================================
// 项目名称：节拍·Takt.EcnTxt
// 命名空间：Takt.Wpf.Services
// 文件名称：ITaktDialogService.cs
// 创建时间：2026-12-15
// 创建人：Takt365(Cursor AI)
// 功能描述：对话框服务契约。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Microsoft.UI.Xaml;

namespace Takt.Wpf.Services;

/// <summary>
/// 对话框服务：附着窗口 + 提示/错误弹窗。
/// </summary>
public interface ITaktDialogService
{
    /// <summary>
    /// 附着到活动窗口：更新 HWND，并在 Content.Loaded 后绑定 XamlRoot。
    /// </summary>
    /// <param name="window">登录窗或主窗。</param>
    void Attach(Window window);

    /// <summary>
    /// 显示成功提示（消息窗：图标 + 标题；TitleBar 关闭）。
    /// </summary>
    /// <param name="title">标题。</param>
    /// <param name="message">正文。</param>
    /// <returns>对话框关闭后完成的任务。</returns>
    Task ShowInfoAsync(string title, string message);

    /// <summary>
    /// 显示错误提示（消息窗：图标 + 标题；TitleBar 关闭）。
    /// </summary>
    /// <param name="title">标题。</param>
    /// <param name="message">正文。</param>
    /// <returns>对话框关闭后完成的任务。</returns>
    Task ShowErrorAsync(string title, string message);

    /// <summary>
    /// 显示确认对话框（ContentDialog：警告图标 + 标题；主按钮=确认，关闭=取消）。
    /// </summary>
    /// <param name="title">标题。</param>
    /// <param name="message">正文（风险说明）。</param>
    /// <param name="primaryButtonText">确认按钮文案。</param>
    /// <param name="closeButtonText">取消按钮文案。</param>
    /// <returns>用户点确认则为 true；取消或无法显示则为 false。</returns>
    Task<bool> ConfirmAsync(
        string title,
        string message,
        string primaryButtonText = "确认",
        string closeButtonText = "取消");
}
