// ========================================
// 项目名称：节拍·Takt.EcnTxt
// 命名空间：Takt.Wpf.Services
// 文件名称：TaktDialogMessage.cs
// 创建时间：2026-12-15
// 创建人：Takt365(Cursor AI)
// 功能描述：弹窗正文分段排版（标题 + 缩进行，段间空行）。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Helpers;
using System.Text;
using Takt.Models.Dtos.Auth;
using Takt.Models.Dtos.Biz;
using Takt.Wpf.Localization;

namespace Takt.Wpf.Services;

/// <summary>
/// 弹窗可读正文构造：分段、缩进，避免单行堆砌。
/// </summary>
public static class TaktDialogMessage
{
    /// <summary>
    /// 一段：标题行 + 缩进明细行。
    /// </summary>
    /// <param name="title">
    /// 段标题。
    /// </param>
    /// <param name="lines">
    /// 明细；空行忽略。
    /// </param>
    /// <returns>
    /// 段文本。
    /// </returns>
    public static string Section(string title, params string?[] lines)
    {
        var sb = new StringBuilder();
        sb.Append(title.Trim());
        foreach (var line in lines)
        {
            if (TaktStringHelper.IsNullOrWhiteSpace(line))
                continue;
            sb.AppendLine();
            sb.Append("  ");
            sb.Append(line.Trim());
        }

        return sb.ToString();
    }

    /// <summary>
    /// 多段用空行拼接。
    /// </summary>
    /// <param name="sections">
    /// 各段；空白段跳过。
    /// </param>
    /// <returns>
    /// 完整正文。
    /// </returns>
    public static string JoinSections(params string?[] sections)
    {
        var parts = sections
            .Where(s => !TaktStringHelper.IsNullOrWhiteSpace(s))
            .Select(s => s!.Trim())
            .ToArray();
        return string.Join(Environment.NewLine + Environment.NewLine, parts);
    }

    /// <summary>
    /// 预览成功正文。
    /// </summary>
    /// <param name="headerTotal">
    /// 主表合计。
    /// </param>
    /// <param name="headerValid">
    /// 主表可导入。
    /// </param>
    /// <param name="lineTotal">
    /// 子表合计。
    /// </param>
    /// <param name="lineValid">
    /// 子表可导入。
    /// </param>
    /// <param name="uiCap">
    /// 界面显示上限。
    /// </param>
    /// <param name="exclusionCount">
    /// 排除条数。
    /// </param>
    /// <param name="ecParseMode">
    /// ec 解析方式。
    /// </param>
    /// <param name="ecSubParseMode">
    /// ec-sub 解析方式。
    /// </param>
    /// <param name="directoryPath">
    /// 目录。
    /// </param>
    /// <returns>
    /// 排版后正文。
    /// </returns>
    public static string PreviewSuccess(
        int headerTotal,
        int headerValid,
        int lineTotal,
        int lineValid,
        int uiCap,
        int exclusionCount,
        string ecParseMode,
        string ecSubParseMode,
        string directoryPath)
    {
        var uiLine = lineTotal > uiCap
            ? TaktLocalizer.Fill(
                "ui.text.interfacedisplayfirstuicapn0rowtotallinec23445.message",
                ("uiCap:N0", uiCap.ToString("N0")),
                ("lineTotal:N0", lineTotal.ToString("N0")))
            : TaktLocalizer.Fill(
                "ui.text.interfacedisplayalllinetotaln0lines.message",
                ("lineTotal:N0", lineTotal.ToString("N0")));

        return JoinSections(
            "ui.text.previewcompleted.success",
            Section(
                "ui.text.maintable.label",
                TaktLocalizer.Fill("ui.text.totalheadertotaln0rows.message", ("headerTotal:N0", headerTotal.ToString("N0"))),
                TaktLocalizer.Fill("ui.text.importableheadervalidn0lines.message", ("headerValid:N0", headerValid.ToString("N0")))),
            Section(
                "ui.text.subtable.label",
                TaktLocalizer.Fill("ui.text.totallinetotaln0rows.message", ("lineTotal:N0", lineTotal.ToString("N0"))),
                uiLine,
                TaktLocalizer.Fill("ui.text.importablelinevalidn0lines.message", ("lineValid:N0", lineValid.ToString("N0")))),
            Section(
                "ui.text.exclude.message",
                TaktLocalizer.Fill("ui.text.exclusioncountn0items.message", ("exclusionCount:N0", exclusionCount.ToString("N0")))),
            Section(
                "ui.text.parsingmethod.message",
                "ec.txt：" + TaktLocalizer.T(ecParseMode),
                "ec-sub.txt：" + TaktLocalizer.T(ecSubParseMode)),
            Section("ui.text.directory.label", directoryPath));
    }

    /// <summary>
    /// 导入/同步结果正文（按结果字段排版，不依赖 Messages 堆砌）。
    /// </summary>
    /// <param name="result">
    /// 写入结果。
    /// </param>
    /// <param name="actionTitle">
    /// 首行标题，如「导入完成」。
    /// </param>
    /// <returns>
    /// 排版后正文。
    /// </returns>
    public static string WriteResult(TaktEcnImportResultDto result, string actionTitle)
    {
        ArgumentNullException.ThrowIfNull(result);
        var sections = new List<string?>
        {
            actionTitle.Trim(),
            Section("ui.text.targettable.message", result.Target),
            Section(
                "ui.text.writestatistics.message",
                TaktLocalizer.Fill("ui.text.addedtothemaintableresultheaderinsertedn0.message", ("result.HeaderInserted:N0", result.HeaderInserted.ToString("N0"))),
                TaktLocalizer.Fill("ui.text.maintableupdateresultheaderupdatedn0.message", ("result.HeaderUpdated:N0", result.HeaderUpdated.ToString("N0"))),
                TaktLocalizer.Fill("ui.text.newsubtableresultlineinsertedn0.message", ("result.LineInserted:N0", result.LineInserted.ToString("N0"))),
                TaktLocalizer.Fill("ui.text.subtableupdateresultlineupdatedn0.message", ("result.LineUpdated:N0", result.LineUpdated.ToString("N0"))),
                TaktLocalizer.Fill("ui.text.subtablesoftdeletionresultlinedeletedn0.message", ("result.LineDeleted:N0", result.LineDeleted.ToString("N0"))),
                TaktLocalizer.Fill("ui.text.excluderesultexclusionscountn0items.message", ("result.Exclusions.Count:N0", result.Exclusions.Count.ToString("N0"))))
        };

        if (result.HeaderInsertedCodes.Count > 0)
        {
            sections.Add(Section(
                "ui.text.addnewnumberchange.message",
                string.Join("、", result.HeaderInsertedCodes)));
        }

        if (result.HeaderUpdatedCodes.Count > 0)
        {
            sections.Add(Section(
                "ui.text.updatesettingnumber.message",
                string.Join("、", result.HeaderUpdatedCodes)));
        }

        var updates = result.HeaderChanges
            .Where(x => x.Action == "update")
            .Select(x => TaktLocalizer.Fill(
                "ui.text.letxsourceeccodechangechangethexchangedff93231.message",
                ("x.SourceEcCode", x.SourceEcCode),
                ("x.ChangedFieldCount:N0", x.ChangedFieldCount.ToString("N0"))))
            .ToArray();
        if (updates.Length > 0)
            sections.Add(Section("ui.text.maintablechangedetails.message", updates));

        return JoinSections(sections.ToArray());
    }

    /// <summary>
    /// 导出完成正文。
    /// </summary>
    /// <param name="label">
    /// 导出类型。
    /// </param>
    /// <param name="rowCount">
    /// 行数。
    /// </param>
    /// <param name="path">
    /// 文件路径。
    /// </param>
    /// <returns>
    /// 排版后正文。
    /// </returns>
    public static string ExportSuccess(string label, int rowCount, string path)
        => JoinSections(
            "ui.text.exportcompleted.success",
            Section(
                "ui.text.content.message",
                TaktLocalizer.Fill("ui.text.typelabel.message", ("label", TaktLocalizer.T(label))),
                TaktLocalizer.Fill("ui.text.numberoflinesrowcountn0.message", ("rowCount:N0", rowCount.ToString("N0")))),
            Section("ui.text.file.message", path));

    /// <summary>
    /// 连接/初始化成功正文。
    /// </summary>
    /// <param name="title">
    /// 首行标题。
    /// </param>
    /// <param name="server">
    /// 服务器。
    /// </param>
    /// <param name="database">
    /// 数据库。
    /// </param>
    /// <param name="modeName">
    /// 工作模式。
    /// </param>
    /// <param name="extra">
    /// 附加说明；可空。
    /// </param>
    /// <returns>
    /// 排版后正文。
    /// </returns>
    public static string ConnectionSuccess(
        string title,
        string server,
        string database,
        string modeName,
        string? extra = null)
    {
        var lines = new List<string?>
        {
            TaktLocalizer.Fill("ui.text.serverserver.message", ("server", server)),
            TaktLocalizer.Fill("ui.text.databasedatabase.message", ("database", database)),
            TaktLocalizer.Fill("ui.text.workingmodemodename.message", ("modeName", TaktLocalizer.T(modeName)))
        };
        if (!TaktStringHelper.IsNullOrWhiteSpace(extra))
            lines.Add(extra.Trim());

        return JoinSections(title.Trim(), Section("ui.text.connectioninformation.message", lines.ToArray()));
    }
}
