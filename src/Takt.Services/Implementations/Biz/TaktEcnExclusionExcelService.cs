// ========================================
// 项目名称：节拍·Takt.EcnTxt
// 命名空间：Takt.Services.Implementations.Biz
// 文件名称：TaktEcnExclusionExcelService.cs
// 创建时间：2026-12-15
// 创建人：Takt365(Cursor AI)
// 功能描述：使用 EPPlus 导出预览双 Sheet 与排除清单。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Helpers;
using OfficeOpenXml;
using Takt.Models.Common;
using Takt.Models.Dtos.Auth;
using Takt.Models.Dtos.Biz;
using Takt.Models.Constants;
using Takt.Models.Security;
using Takt.Services.Interfaces.Auth;
using Takt.Services.Interfaces.Biz;

namespace Takt.Services.Implementations.Biz;

/// <summary>
/// 预览与排除清单 Excel 导出（EPPlus）。
/// </summary>
public sealed class TaktEcnExclusionExcelService : ITaktEcnExclusionExcelService
{
    /// <summary>
    /// 导出排除清单。
    /// </summary>
    /// <param name="exclusions">
    /// 排除项。
    /// </param>
    /// <param name="filePath">
    /// 目标路径。
    /// </param>
    /// <param name="localize">
    /// 工作表名与表头的当前语言翻译；为空时写出简体原文。
    /// </param>
    public void ExportExclusions(
        IReadOnlyList<TaktEcnExclusionItemDto> exclusions,
        string filePath,
        Func<string, string>? localize = null)
    {
        ArgumentNullException.ThrowIfNull(exclusions);
        TaktResourceGuard.EnsureExecutionStack();
        TaktResourceGuard.EnsureFreeMemoryForRows(exclusions.Count, bytesPerRow: 256);
        var text = localize ?? (static value => value);
        using var package = CreatePackage(filePath);
        var sheet = package.Workbook.Worksheets.Add(text("ui.text.exclusionlist.label"));
        string[] exclusionHeaders = ["ui.text.category.message", "ui.text.source.message", "ui.text.sourcefilelinenumber.message", "ui.text.Ecnno.label", "ui.text.reason.message", "ui.text.details.hint"];
        WriteHeaderRow(sheet, exclusionHeaders.Select(text).ToArray());
        for (var i = 0; i < exclusions.Count; i++)
        {
            var row = exclusions[i];
            var r = i + 2;
            sheet.Cells[r, 1].Value = row.KindName;
            sheet.Cells[r, 2].Value = row.SourceTable;
            sheet.Cells[r, 3].Value = row.SourceLineNo;
            sheet.Cells[r, 4].Value = row.SourceEcCode;
            sheet.Cells[r, 5].Value = row.Reason;
            sheet.Cells[r, 6].Value = row.Detail;
        }

        AutoFit(sheet, exclusions.Count, 6);
        Save(package, filePath);
    }

    /// <summary>
    /// 导出预览：主表预览 + 子表预览两个 Sheet。
    /// </summary>
    /// <param name="headers">
    /// 主表行。
    /// </param>
    /// <param name="lines">
    /// 子表行。
    /// </param>
    /// <param name="filePath">
    /// 目标路径。
    /// </param>
    /// <param name="localize">
    /// 工作表名与表头的当前语言翻译；为空时写出简体原文。
    /// </param>
    public void ExportPreview(
        IReadOnlyList<TaktEcnHeaderPreviewDto> headers,
        IReadOnlyList<TaktEcnLinePreviewDto> lines,
        string filePath,
        Func<string, string>? localize = null)
    {
        ArgumentNullException.ThrowIfNull(headers);
        ArgumentNullException.ThrowIfNull(lines);
        TaktResourceGuard.EnsureExecutionStack();
        TaktResourceGuard.EnsureFreeMemoryForRows(headers.Count + lines.Count, bytesPerRow: 768);
        var text = localize ?? (static value => value);
        using var package = CreatePackage(filePath);
        WriteHeaderSheet(package.Workbook.Worksheets.Add(text("ui.text.maintablepreview.title")), headers, text);
        WriteLineSheet(package.Workbook.Worksheets.Add(text("ui.text.subtablepreview.title")), lines, text);
        Save(package, filePath);
    }

    /// <summary>
    /// 写出主表预览工作表。
    /// </summary>
    /// <param name="sheet">
    /// 目标工作表。
    /// </param>
    /// <param name="headers">
    /// 主表行。
    /// </param>
    /// <param name="localize">
    /// 表头当前语言翻译。
    /// </param>
    private static void WriteHeaderSheet(
        ExcelWorksheet sheet,
        IReadOnlyList<TaktEcnHeaderPreviewDto> headers,
        Func<string, string> localize)
    {
        var columns = new List<string> { "SourceLineNo" };
        columns.AddRange(TaktEcFieldMap.HeaderPropertyNames);
        columns.Add("ParseMessage");
        WriteHeaderRow(sheet, columns.Select(localize).ToList());

        for (var i = 0; i < headers.Count; i++)
        {
            var row = headers[i];
            var map = TaktEcnChangeLog.HeaderMap(row);
            var r = i + 2;
            var c = 1;
            sheet.Cells[r, c++].Value = row.SourceLineNo;
            foreach (var name in TaktEcFieldMap.HeaderPropertyNames)
            {
                map.TryGetValue(name, out var value);
                sheet.Cells[r, c++].Value = value ?? string.Empty;
            }

            sheet.Cells[r, c].Value = row.ParseMessage;
        }

        AutoFit(sheet, headers.Count, columns.Count);
    }

    /// <summary>
    /// 写出子表预览工作表。
    /// </summary>
    /// <param name="sheet">
    /// 目标工作表。
    /// </param>
    /// <param name="lines">
    /// 子表行。
    /// </param>
    /// <param name="localize">
    /// 表头当前语言翻译。
    /// </param>
    private static void WriteLineSheet(
        ExcelWorksheet sheet,
        IReadOnlyList<TaktEcnLinePreviewDto> lines,
        Func<string, string> localize)
    {
        var columns = new List<string> { "SourceLineNo" };
        columns.AddRange(TaktEcFieldMap.LinePropertyNames);
        columns.Add("ParseMessage");
        WriteHeaderRow(sheet, columns.Select(localize).ToList());

        for (var i = 0; i < lines.Count; i++)
        {
            var row = lines[i];
            var map = TaktEcnChangeLog.LineMap(row);
            var r = i + 2;
            var c = 1;
            sheet.Cells[r, c++].Value = row.SourceLineNo;
            foreach (var name in TaktEcFieldMap.LinePropertyNames)
            {
                map.TryGetValue(name, out var value);
                sheet.Cells[r, c++].Value = value ?? string.Empty;
            }

            sheet.Cells[r, c].Value = row.ParseMessage;
        }

        AutoFit(sheet, lines.Count, columns.Count);
    }

    private static ExcelPackage CreatePackage(string filePath)
    {
        if (TaktStringHelper.IsNullOrWhiteSpace(filePath))
            throw new InvalidOperationException("ui.text.theexportpathcannotbeempty.required");

        var fullPath = Takt.Models.Security.TaktPathGuard.RequireLocalPath(filePath);
        var dir = Path.GetDirectoryName(fullPath);
        if (TaktStringHelper.IsNullOrWhiteSpace(dir))
            throw new InvalidOperationException("ui.text.theexportpathisinvalid.invalid");
        Directory.CreateDirectory(dir);

        ExcelPackage.License.SetNonCommercialOrganization("Takt");
        return new ExcelPackage();
    }

    private static void Save(ExcelPackage package, string filePath)
        => package.SaveAs(new FileInfo(Takt.Models.Security.TaktPathGuard.RequireLocalPath(filePath)));

    private static void WriteHeaderRow(ExcelWorksheet sheet, IReadOnlyList<string> titles)
    {
        for (var i = 0; i < titles.Count; i++)
            sheet.Cells[1, i + 1].Value = titles[i];
        using var headerRange = sheet.Cells[1, 1, 1, titles.Count];
        headerRange.Style.Font.Bold = true;
    }

    private static void AutoFit(ExcelWorksheet sheet, int dataRows, int columns)
    {
        if (dataRows <= 0 || columns <= 0)
            return;
        sheet.Cells[1, 1, dataRows + 1, columns].AutoFitColumns();
    }
}
