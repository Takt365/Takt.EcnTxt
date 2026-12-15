// ========================================
// 项目名称：节拍·Takt.EcnTxt
// 命名空间：Takt.Wpf.Helpers
// 文件名称：TaktDialogMessage.cs
// 创建时间：2026-12-15
// 创建人：Takt365(Cursor AI)
// 功能描述：弹窗正文分段排版（标题 + 缩进行，段间空行）。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Text;
using Takt.Models.Dtos;

namespace Takt.Wpf.Helpers;

/// <summary>
/// 弹窗可读正文构造：分段、缩进，避免单行堆砌。
/// </summary>
public static class TaktDialogMessage
{
    /// <summary>
    /// 一段：标题行 + 缩进明细行。
    /// </summary>
    /// <param name="title">段标题。</param>
    /// <param name="lines">明细；空行忽略。</param>
    /// <returns>段文本。</returns>
    public static string Section(string title, params string?[] lines)
    {
        var sb = new StringBuilder();
        sb.Append(title.Trim());
        foreach (var line in lines)
        {
            if (string.IsNullOrWhiteSpace(line))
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
    /// <param name="sections">各段；空白段跳过。</param>
    /// <returns>完整正文。</returns>
    public static string JoinSections(params string?[] sections)
    {
        var parts = sections
            .Where(s => !string.IsNullOrWhiteSpace(s))
            .Select(s => s!.Trim())
            .ToArray();
        return string.Join(Environment.NewLine + Environment.NewLine, parts);
    }

    /// <summary>
    /// 预览成功正文。
    /// </summary>
    /// <param name="headerTotal">主表合计。</param>
    /// <param name="headerValid">主表可导入。</param>
    /// <param name="lineTotal">子表合计。</param>
    /// <param name="lineValid">子表可导入。</param>
    /// <param name="uiCap">界面显示上限。</param>
    /// <param name="exclusionCount">排除条数。</param>
    /// <param name="ecParseMode">ec 解析方式。</param>
    /// <param name="ecSubParseMode">ec-sub 解析方式。</param>
    /// <param name="directoryPath">目录。</param>
    /// <returns>排版后正文。</returns>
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
            ? $"界面显示：前 {uiCap:N0} 行（共 {lineTotal:N0} 行）"
            : $"界面显示：全部 {lineTotal:N0} 行";

        return JoinSections(
            "预览完成",
            Section(
                "主表",
                $"合计：{headerTotal:N0} 行",
                $"可导入：{headerValid:N0} 行"),
            Section(
                "子表",
                $"合计：{lineTotal:N0} 行",
                uiLine,
                $"可导入：{lineValid:N0} 行"),
            Section("排除", $"{exclusionCount:N0} 条"),
            Section(
                "解析方式",
                $"ec.txt：{ecParseMode}",
                $"ec-sub.txt：{ecSubParseMode}"),
            Section("目录", directoryPath));
    }

    /// <summary>
    /// 导入/同步结果正文（按结果字段排版，不依赖 Messages 堆砌）。
    /// </summary>
    /// <param name="result">写入结果。</param>
    /// <param name="actionTitle">首行标题，如「导入完成」。</param>
    /// <returns>排版后正文。</returns>
    public static string WriteResult(TaktEcnImportResult result, string actionTitle)
    {
        ArgumentNullException.ThrowIfNull(result);
        var sections = new List<string?>
        {
            actionTitle.Trim(),
            Section("目标表", result.Target),
            Section(
                "写入统计",
                $"主表新增：{result.HeaderInserted:N0}",
                $"主表更新：{result.HeaderUpdated:N0}",
                $"子表新增：{result.LineInserted:N0}",
                $"子表更新：{result.LineUpdated:N0}",
                $"子表软删：{result.LineDeleted:N0}",
                $"排除：{result.Exclusions.Count:N0} 条")
        };

        if (result.HeaderInsertedCodes.Count > 0)
        {
            sections.Add(Section(
                "新增设变号",
                string.Join("、", result.HeaderInsertedCodes)));
        }

        if (result.HeaderUpdatedCodes.Count > 0)
        {
            sections.Add(Section(
                "更新设变号",
                string.Join("、", result.HeaderUpdatedCodes)));
        }

        var updates = result.HeaderChanges
            .Where(x => x.Action == "update")
            .Select(x => $"设变 {x.SourceEcCode}：变更 {x.ChangedFieldCount:N0} 列")
            .ToArray();
        if (updates.Length > 0)
            sections.Add(Section("主表变更明细", updates));

        return JoinSections(sections.ToArray());
    }

    /// <summary>
    /// 导出完成正文。
    /// </summary>
    /// <param name="label">导出类型。</param>
    /// <param name="rowCount">行数。</param>
    /// <param name="path">文件路径。</param>
    /// <returns>排版后正文。</returns>
    public static string ExportSuccess(string label, int rowCount, string path)
        => JoinSections(
            "导出完成",
            Section("内容", $"类型：{label}", $"行数：{rowCount:N0}"),
            Section("文件", path));

    /// <summary>
    /// 连接/初始化成功正文。
    /// </summary>
    /// <param name="title">首行标题。</param>
    /// <param name="server">服务器。</param>
    /// <param name="database">数据库。</param>
    /// <param name="modeName">工作模式。</param>
    /// <param name="extra">附加说明；可空。</param>
    /// <returns>排版后正文。</returns>
    public static string ConnectionSuccess(
        string title,
        string server,
        string database,
        string modeName,
        string? extra = null)
    {
        var lines = new List<string?>
        {
            $"服务器：{server}",
            $"数据库：{database}",
            $"工作模式：{modeName}"
        };
        if (!string.IsNullOrWhiteSpace(extra))
            lines.Add(extra.Trim());

        return JoinSections(title.Trim(), Section("连接信息", lines.ToArray()));
    }
}
