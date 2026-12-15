// ========================================
// 项目名称：节拍·Takt.EcnTxt
// 命名空间：Takt.Services
// 文件名称：TaktEcnExclusionExcelService.cs
// 创建时间：2026-12-15
// 创建人：Takt365(Cursor AI)
// 功能描述：使用 EPPlus 导出预览双 Sheet 与排除清单。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using OfficeOpenXml;
using Takt.Models.Dtos;
using Takt.Models.Layouts;
using Takt.Models.Security;
using Takt.Services.Interfaces;

namespace Takt.Services;

/// <summary>
/// 预览与排除清单 Excel 导出（EPPlus）。
/// </summary>
public sealed class TaktEcnExclusionExcelService : ITaktEcnExclusionExcelService
{
    /// <summary>
    /// 导出排除清单。
    /// </summary>
    /// <param name="exclusions">排除项。</param>
    /// <param name="filePath">目标路径。</param>
    public void ExportExclusions(IReadOnlyList<TaktEcnExclusionItem> exclusions, string filePath)
    {
        ArgumentNullException.ThrowIfNull(exclusions);
        TaktResourceGuard.EnsureExecutionStack();
        TaktResourceGuard.EnsureFreeMemoryForRows(exclusions.Count, bytesPerRow: 256);
        using var package = CreatePackage(filePath);
        var sheet = package.Workbook.Worksheets.Add("排除清单");
        WriteHeaderRow(sheet, ["类别", "来源", "源文件行号", "设变号", "原因", "明细"]);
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
    /// <param name="headers">主表行。</param>
    /// <param name="lines">子表行。</param>
    /// <param name="filePath">目标路径。</param>
    public void ExportPreview(
        IReadOnlyList<TaktEcnHeaderRow> headers,
        IReadOnlyList<TaktEcnLineRow> lines,
        string filePath)
    {
        ArgumentNullException.ThrowIfNull(headers);
        ArgumentNullException.ThrowIfNull(lines);
        TaktResourceGuard.EnsureExecutionStack();
        TaktResourceGuard.EnsureFreeMemoryForRows(headers.Count + lines.Count, bytesPerRow: 768);
        using var package = CreatePackage(filePath);
        WriteHeaderSheet(package.Workbook.Worksheets.Add("主表预览"), headers);
        WriteLineSheet(package.Workbook.Worksheets.Add("子表预览"), lines);
        Save(package, filePath);
    }

    private static void WriteHeaderSheet(ExcelWorksheet sheet, IReadOnlyList<TaktEcnHeaderRow> headers)
    {
        var columns = new List<string> { "SourceLineNo" };
        columns.AddRange(TaktEcFieldMap.HeaderPropertyNames);
        columns.Add("ParseMessage");
        WriteHeaderRow(sheet, columns);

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

    private static void WriteLineSheet(ExcelWorksheet sheet, IReadOnlyList<TaktEcnLineRow> lines)
    {
        var columns = new List<string> { "SourceLineNo" };
        columns.AddRange(TaktEcFieldMap.LinePropertyNames);
        columns.Add("ParseMessage");
        WriteHeaderRow(sheet, columns);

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
        if (string.IsNullOrWhiteSpace(filePath))
            throw new InvalidOperationException("导出路径不能为空。");

        var fullPath = Path.GetFullPath(filePath);
        var dir = Path.GetDirectoryName(fullPath);
        if (string.IsNullOrWhiteSpace(dir))
            throw new InvalidOperationException("导出路径无效。");
        Directory.CreateDirectory(dir);

        ExcelPackage.License.SetNonCommercialOrganization("Takt");
        return new ExcelPackage();
    }

    private static void Save(ExcelPackage package, string filePath)
        => package.SaveAs(new FileInfo(Path.GetFullPath(filePath)));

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
