// ========================================
// 项目名称：节拍·Takt.EcnTxt
// 命名空间：Takt.Wpf.Services
// 文件名称：ITaktAppStatusService.cs
// 创建时间：2026-12-15
// 创建人：Takt365(Cursor AI)
// 功能描述：主窗口状态栏左侧动态执行状态。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

namespace Takt.Wpf.Services;

/// <summary>
/// 应用状态栏（左侧动态文案）。
/// </summary>
public interface ITaktAppStatusService
{
    /// <summary>
    /// 状态栏显示文案（调用方保证 ≤40 字）。
    /// </summary>
    string Message { get; }

    /// <summary>
    /// 完整状态文案（界面悬停 / 详情）。
    /// </summary>
    string DetailMessage { get; }

    /// <summary>
    /// 状态变更。
    /// </summary>
    event EventHandler? Changed;

    /// <summary>
    /// 写入状态。message 应为 ≤40 字的状态提示；detail 为完整说明（日志与界面悬停）。
    /// detail 为空时与 message 相同。
    /// </summary>
    void Set(string message, string? detail = null);
}
