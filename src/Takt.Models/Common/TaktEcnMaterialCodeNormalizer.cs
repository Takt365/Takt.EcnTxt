// ========================================
// 项目名称：节拍·Takt.EcnTxt
// 命名空间：Takt.Models.Common
// 文件名称：TaktEcnMaterialCodeNormalizer.cs
// 创建时间：2026-12-15
// 创建人：Takt365(Cursor AI)
// 功能描述：品号全数字时去除前缀 0（预览/导入/同步共用）。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Helpers;

namespace Takt.Models.Common;

/// <summary>
/// 物料品号规范化。
/// </summary>
/// <remarks>
/// 适用于 <c>SourceRootMaterialCode</c> / <c>SourceParentMaterialCode</c> /
/// <c>SourceOldMaterialCode</c> / <c>SourceNewMaterialCode</c>：
/// 仅当整段为数字时去掉前导 0（如 <c>000000001918622041</c> → <c>1918622041</c>）。
/// </remarks>
public static class TaktEcnMaterialCodeNormalizer
{
    /// <summary>
    /// 全数字品号去前缀 0；含非数字则原样返回（仅 Trim）。
    /// </summary>
    /// <param name="value">
    /// 原始品号。
    /// </param>
    /// <returns>
    /// 规范化后的品号；输入空白时返回 null。
    /// </returns>
    public static string? Normalize(string? value)
    {
        if (TaktStringHelper.IsNullOrWhiteSpace(value))
            return null;

        var trimmed = value.Trim();
        if (trimmed.Length == 0)
            return null;

        for (var i = 0; i < trimmed.Length; i++)
        {
            if (!char.IsAsciiDigit(trimmed[i]))
                return trimmed;
        }

        var stripped = trimmed.TrimStart('0');
        return stripped.Length == 0 ? "0" : stripped;
    }

    /// <summary>
    /// 必填品号规范化；空白时返回空串。
    /// </summary>
    /// <param name="value">
    /// 原始品号。
    /// </param>
    /// <returns>
    /// 规范化结果，不为 null。
    /// </returns>
    public static string NormalizeRequired(string? value)
        => Normalize(value) ?? string.Empty;
}
