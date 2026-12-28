// ========================================
// 项目名称：节拍·Takt.EcnTxt
// 命名空间：Takt.Infrastructure.Config
// 文件名称：TaktEcnDirsConfig.cs
// 创建时间：2026-12-18
// 创建人：Takt365(Cursor AI)
// 功能描述：导入/备份目录记忆（EcnTxtDirs.xml）。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Helpers;
using System.Xml;
using Serilog;
using Takt.Models.Security;

namespace Takt.Infrastructure.Config;

/// <summary>
/// 导入目录与备份目录持久化。
/// </summary>
public static class TaktEcnDirsConfig
{
    /// <summary>
    /// 目录记忆文件名。
    /// </summary>
    public const string DirsFileName = "EcnTxtDirs.xml";

    /// <summary>
    /// 目录记忆文件绝对路径。
    /// </summary>
    public static string DirsPath
        => Path.Combine(AppContext.BaseDirectory, DirsFileName);

    /// <summary>
    /// 读取上次导入/备份目录。文件不存在或字段空时返回 false。
    /// </summary>
    public static bool TryLoadDirs(out string workDirectory, out string backupDirectory)
    {
        workDirectory = string.Empty;
        backupDirectory = string.Empty;
        var path = DirsPath;
        if (File.Exists(path))
        {
            workDirectory = (Read(path, "/Root/Dirs", "Work") ?? string.Empty).Trim();
            backupDirectory = (Read(path, "/Root/Dirs", "Backup") ?? string.Empty).Trim();
        }

        if (TaktStringHelper.IsNullOrWhiteSpace(workDirectory)
            && TaktAppSettingsConfig.TryLoadDirectory(out workDirectory))
            backupDirectory = Path.Combine(workDirectory, "BackFile");

        return !TaktStringHelper.IsNullOrWhiteSpace(workDirectory) && !TaktStringHelper.IsNullOrWhiteSpace(backupDirectory);
    }

    /// <summary>
    /// 保存导入/备份目录。
    /// </summary>
    public static void SaveDirs(string workDirectory, string backupDirectory)
    {
        var path = DirsPath;
        var doc = new XmlDocument();
        doc.AppendChild(doc.CreateXmlDeclaration("1.0", "utf-8", null));
        var root = doc.CreateElement("Root");
        doc.AppendChild(root);
        var node = doc.CreateElement("Dirs");
        node.SetAttribute("Work", workDirectory.Trim());
        node.SetAttribute("Backup", backupDirectory.Trim());
        root.AppendChild(node);
        doc.Save(path);
        TaktAppSettingsConfig.SaveDirectory(workDirectory);
        Log.Information(
            "目录已保存 File={File} Work={Work} Backup={Backup}",
            path,
            workDirectory,
            backupDirectory);
    }

    private static string? Read(string path, string xpath, string attribute)
    {
        try
        {
            var doc = TaktConfigGuard.LoadXml(path);
            var node = doc.SelectSingleNode(xpath) as XmlElement;
            return node?.GetAttribute(attribute);
        }
        catch (Exception ex)
        {
            Log.Warning(ex, "读取目录配置失败 Path={Path}", path);
            return null;
        }
    }
}
