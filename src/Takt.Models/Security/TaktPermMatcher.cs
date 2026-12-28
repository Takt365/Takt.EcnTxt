// ========================================
// 项目名称：节拍·Takt.EcnTxt
// 命名空间：Takt.Models.Security
// 文件名称：TaktPermMatcher.cs
// 创建时间：2026-12-19
// 创建人：Takt365(Cursor AI)
// 功能描述：权限编码精确匹配。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Helpers;

namespace Takt.Models.Security;

/// <summary>
/// 权限编码匹配。
/// </summary>
/// <remarks>
/// 已授予码与所需码精确匹配。
/// </remarks>
public static class TaktPermMatcher
{
    /// <summary>
    /// 判断已授予码是否覆盖所需码。
    /// </summary>
    /// <param name="granted">
    /// 已授予权限编码。
    /// </param>
    /// <param name="required">
    /// 当前校验权限编码。
    /// </param>
    /// <returns>
    /// 覆盖时为 true。
    /// </returns>
    public static bool Matches(string granted, string required)
    {
        if (TaktStringHelper.IsNullOrWhiteSpace(granted) || TaktStringHelper.IsNullOrWhiteSpace(required))
            return false;

        granted = granted.Trim();
        required = required.Trim();
        return string.Equals(granted, required, StringComparison.OrdinalIgnoreCase);
    }
}
