// ========================================
// 项目名称：节拍·Takt.EcnTxt
// 命名空间：Takt.Wpf.Services
// 文件名称：TaktAppStatusService.cs
// 创建时间：2026-12-15
// 创建人：Takt365(Cursor AI)
// 功能描述：主窗口状态栏左侧动态执行状态实现。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Security;

namespace Takt.Wpf.Services;

/// <summary>
/// 应用状态栏实现（单例）。
/// </summary>
public sealed class TaktAppStatusService : ITaktAppStatusService
{
    /// <summary>
    /// 当前状态栏左侧执行状态文案；默认「就绪」。
    /// </summary>
    public string Message { get; private set; } = "就绪";

    /// <summary>
    /// 状态文案变更时触发，供主窗口刷新绑定。
    /// </summary>
    public event EventHandler? Changed;

    /// <summary>
    /// 写入状态栏左侧文案；空白时回落为「就绪」，并触发 <see cref="Changed"/>。写入前脱敏连接串密码。
    /// </summary>
    /// <param name="message">状态文案。</param>
    public void Set(string message)
    {
        var text = string.IsNullOrWhiteSpace(message) ? "就绪" : message.Trim();
        Message = TaktSecretSanitizer.Mask(text);
        Changed?.Invoke(this, EventArgs.Empty);
    }
}
