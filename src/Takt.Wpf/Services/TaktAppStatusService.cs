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

using System.Diagnostics;
using System.Text;
using Serilog;
using Takt.Models.Security;

namespace Takt.Wpf.Services;

/// <summary>
/// 应用状态栏实现（单例）。
/// </summary>
public sealed class TaktAppStatusService : ITaktAppStatusService
{
    /// <summary>
    /// 状态栏左侧文案最大字数。
    /// </summary>
    public const int StatusBarMaxLength = 40;

    /// <inheritdoc />
    public string Message { get; private set; } = "就绪";

    /// <inheritdoc />
    public string DetailMessage { get; private set; } = "就绪";

    /// <inheritdoc />
    public event EventHandler? Changed;

    /// <inheritdoc />
    public void Set(string message, string? detail = null)
    {
        var status = string.IsNullOrWhiteSpace(message) ? "就绪" : Normalize(message);
        status = TaktSecretSanitizer.Mask(status);

        var full = string.IsNullOrWhiteSpace(detail)
            ? status
            : TaktSecretSanitizer.Mask(Normalize(detail));

        if (status.Length > StatusBarMaxLength)
        {
            Log.Warning(
                "状态栏文案超过 {Max} 字（调用方应直接给出短文案）。原文：{Status}",
                StatusBarMaxLength,
                status);
            if (string.IsNullOrWhiteSpace(detail))
                full = status;
            status = TruncateForStatusBar(status);
        }

        Message = status;
        DetailMessage = full;
        Debug.Assert(Message.Length <= StatusBarMaxLength);

        Log.Information("状态：{Status}；详情：{StatusDetail}", Message, DetailMessage);
        Changed?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>
    /// 兜底截断（调用方应直接给出 ≤40 字状态文案）。
    /// </summary>
    public static string TruncateForStatusBar(string? text, int maxLength = StatusBarMaxLength)
    {
        if (maxLength < 1)
            maxLength = 1;

        if (string.IsNullOrWhiteSpace(text))
            return string.Empty;

        text = Normalize(text);
        if (text.Length <= maxLength)
            return text;

        if (maxLength == 1)
            return "…";

        return string.Concat(text.AsSpan(0, maxLength - 1), "…");
    }

    private static string Normalize(string text)
    {
        var sb = new StringBuilder(text.Length);
        var pendingSpace = false;
        foreach (var ch in text.Trim())
        {
            if (ch is '\r' or '\n' or '\t')
            {
                pendingSpace = sb.Length > 0;
                continue;
            }

            if (char.IsWhiteSpace(ch))
            {
                pendingSpace = sb.Length > 0;
                continue;
            }

            if (pendingSpace)
            {
                sb.Append(' ');
                pendingSpace = false;
            }

            sb.Append(ch);
        }

        return sb.ToString();
    }
}
