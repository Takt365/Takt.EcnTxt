// ========================================
// 项目名称：节拍·Takt.EcnTxt
// 命名空间：Takt.Services.Interfaces.Biz
// 文件名称：ITaktEcnExclusionExcelService.cs
// 创建时间：2026-12-15
// 创建人：Takt365(Cursor AI)
// 功能描述：预览（双 Sheet）与排除清单 EPPlus Excel 导出接口。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Dtos.Auth;
using Takt.Models.Dtos.Biz;

namespace Takt.Services.Interfaces.Biz;

/// <summary>
/// 预览与排除清单 Excel 导出。
/// </summary>
public interface ITaktEcnExclusionExcelService
{
    /// <summary>
    /// 导出排除清单。
    /// </summary>
    /// <param name="exclusions">
    /// 排除项。
    /// </param>
    /// <param name="filePath">
    /// 目标 .xlsx 路径。
    /// </param>
    /// <param name="localize">
    /// 工作表名与表头的当前语言翻译；为空时写出简体原文。
    /// </param>
    void ExportExclusions(
        IReadOnlyList<TaktEcnExclusionItemDto> exclusions,
        string filePath,
        Func<string, string>? localize = null);

    /// <summary>
    /// 导出预览：同一文件含「主表预览」「子表预览」两个 Sheet。
    /// </summary>
    /// <param name="headers">
    /// 主表预览行。
    /// </param>
    /// <param name="lines">
    /// 子表预览行。
    /// </param>
    /// <param name="filePath">
    /// 目标 .xlsx 路径。
    /// </param>
    /// <param name="localize">
    /// 工作表名与表头的当前语言翻译；为空时写出简体原文。
    /// </param>
    void ExportPreview(
        IReadOnlyList<TaktEcnHeaderPreviewDto> headers,
        IReadOnlyList<TaktEcnLinePreviewDto> lines,
        string filePath,
        Func<string, string>? localize = null);
}
