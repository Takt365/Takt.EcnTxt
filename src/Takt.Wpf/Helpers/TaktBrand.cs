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

    /// <summary>工程简称。</summary>
    public const string ProjectName = "EcnTxt";

    /// <summary>开发者（AssemblyCompany）。</summary>
    public static string CompanyName { get; } = ResolveCompanyName();

    /// <summary>
    /// 品牌口号。
    /// </summary>
    public const string Slogan = "让产线，踩准客户的节拍。";

    /// <summary>
    /// 品牌副标。
    /// </summary>
    public const string Tagline = "算节拍 · 调平衡 · 稳产线";

    public const string LicenseSummary =
        "专有软件。未经授权不得复制、修改、分发或用于其他用途。";

    public const string TermsOfService =
        "使用本软件即表示您同意遵守以下服务条款：" + "\n\n"
        + "1. 本软件为专有软件，著作权归开发者所有。" + "\n"
        + "2. 未经授权不得复制、修改、分发、反向工程或用于其他用途。" + "\n"
        + "3. 仅限授权范围内的业务与环境使用。" + "\n"
        + "4. 因不当使用、擅自改动或越权部署造成的后果，由使用者自行承担。" + "\n"
        + "5. 开发者可在必要时更新本条款；继续使用即视为接受更新后的条款。";

    public static string LicenseStatusText =>
        "许可类型：专有许可" + Environment.NewLine
        + "许可状态：已授权（本机安装使用）" + Environment.NewLine
        + "产品：" + ProductName + Environment.NewLine
        + "工程：" + ProjectName + Environment.NewLine
        + "开发者：" + CompanyName;

    public static string AboutMenuLabel => "关于程序";

    public const string AppIconRelativePath = "Assets/takt-txt.ico";

    public const string AppImageMsAppxUri = "ms-appx:///Assets/takt-txt.png";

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

        return "设变数据";
    }

    private static string ResolveCompanyName()
    {
        var fromAsm = Asm.GetCustomAttribute<AssemblyCompanyAttribute>()?.Company?.Trim();
        return string.IsNullOrEmpty(fromAsm) ? "节拍科技有限公司" : fromAsm;
    }
}
