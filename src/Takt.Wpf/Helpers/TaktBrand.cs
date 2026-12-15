// ========================================
// 项目名称：节拍·Takt.EcnTxt
// 命名空间：Takt.Wpf.Helpers
// 文件名称：TaktBrand.cs
// 创建时间：2026-12-15
// 创建人：Takt365(Cursor AI)
// 功能描述：产品品牌文案；产品名来自 Directory.Build.props → AssemblyProduct。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Reflection;

namespace Takt.Wpf.Helpers;

/// <summary>
/// 产品品牌展示文案。
/// </summary>
public static class TaktBrand
{
    private static readonly Assembly Asm = typeof(TaktBrand).Assembly;

    /// <summary>
    /// 产品名（<c>Directory.Build.props</c> 的 <c>Product</c> / AssemblyProduct）。
    /// </summary>
    public static string ProductName { get; } = ResolveProductName();

    /// <summary>
    /// 品牌口号。
    /// </summary>
    public const string Slogan = "让产线，踩准客户的节拍。";

    /// <summary>
    /// 品牌副标。
    /// </summary>
    public const string Tagline = "算节拍 · 调平衡 · 稳产线";

    /// <summary>
    /// 从程序集读取 Product；空白时回落。
    /// </summary>
    private static string ResolveProductName()
    {
        var fromAsm = Asm.GetCustomAttribute<AssemblyProductAttribute>()
            ?.Product
            ?.Trim();
        if (!string.IsNullOrEmpty(fromAsm))
            return fromAsm;

        return "设变导入";
    }
}
