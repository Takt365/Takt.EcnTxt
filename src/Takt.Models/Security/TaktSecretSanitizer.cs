// ========================================
// 项目名称：节拍·Takt.EcnTxt
// 命名空间：Takt.Models.Security
// 文件名称：TaktSecretSanitizer.cs
// 创建时间：2026-12-15
// 创建人：Takt365(Cursor AI)
// 功能描述：日志/弹窗/落库文本中的连接串密码脱敏。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Text.RegularExpressions;

namespace Takt.Models.Security;

/// <summary>
/// 敏感信息脱敏（连接串 Password/Pwd）。
/// </summary>
public static partial class TaktSecretSanitizer
{
    /// <summary>
    /// 将文本中的 Password/Pwd 取值替换为 ***；空输入原样返回。
    /// </summary>
    /// <param name="text">可能含连接串的文本。</param>
    /// <returns>脱敏后的文本。</returns>
    public static string Mask(string? text)
    {
        if (string.IsNullOrEmpty(text))
            return text ?? string.Empty;

        return PasswordValueRegex().Replace(text, "$1=***");
    }

    [GeneratedRegex("(Password|Pwd)\\s*=\\s*[^;\\s\\r\\n]*", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex PasswordValueRegex();
}
