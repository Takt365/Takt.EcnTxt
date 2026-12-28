// ========================================
// 项目名称：节拍·Takt.EcnTxt
// 命名空间：Takt.Wpf.Services
// 文件名称：TaktEcnFileBackupHelper.cs
// 创建时间：2026-12-18
// 创建人：Takt365(Cursor AI)
// 功能描述：导入成功后按时间戳复制 ec.txt / ec-sub.txt 到备份目录。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Globalization;
using Serilog;
using Takt.Models.Helpers;

namespace Takt.Wpf.Services;

/// <summary>
/// 时间戳备份：<c>yyyyMMddHHmm_manual_{原文件名}</c>，冲突追加序号。
/// </summary>
public static class TaktEcnFileBackupHelper
{
    private static readonly string[] TargetNames = ["ec.txt", "ec-sub.txt"];

    /// <summary>
    /// 将导入目录下的 ec.txt / ec-sub.txt 复制到备份目录。
    /// </summary>
    public static IReadOnlyList<string> BackupImportedFiles(
        string workDirectory,
        string backupDirectory,
        Action<string>? progress = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(workDirectory);
        ArgumentException.ThrowIfNullOrWhiteSpace(backupDirectory);

        var work = Takt.Models.Security.TaktPathGuard.RequireLocalPath(workDirectory);
        var backup = Takt.Models.Security.TaktPathGuard.RequireLocalPath(backupDirectory);
        Directory.CreateDirectory(backup);

        var written = new List<string>();
        foreach (var name in TargetNames)
        {
            var source = FindFileUnderRoot(work, name);
            if (source is null)
            {
                var skip = "ui.text.backupskippednotfound.message" + name;
                progress?.Invoke(skip);
                Log.Information("{Msg} Work={Work}", skip, work);
                continue;
            }

            var baseName = BuildBackupBaseName(Path.GetFileName(source));
            var (backupName, backupPath) = UniqueBackup(backup, baseName);
            File.Copy(source, backupPath, overwrite: false);
            written.Add(backupPath);
            var msg = "ui.text.backedup.message" + backupName;
            progress?.Invoke(msg);
            Log.Information("TXT 备份完成 Src={Src} Dest={Dest}", source, backupPath);
        }

        return written;
    }

    /// <summary>
    /// 备份基名：yyyyMMddHHmm_manual_{fileName}。
    /// </summary>
    public static string BuildBackupBaseName(string fileName)
    {
        var stamp = TaktDateHelper.FormatStampMinute(DateTime.Now, CultureInfo.InvariantCulture);
        return stamp + "_manual_" + fileName;
    }

    public static (string Name, string Path) UniqueBackup(string backupDir, string baseName)
    {
        var name = baseName;
        var path = Takt.Models.Security.TaktPathGuard.CombineInside(backupDir, Takt.Models.Security.TaktPathGuard.RequireFileName(name));
        if (!File.Exists(path))
            return (name, path);

        var stem = Path.GetFileNameWithoutExtension(baseName);
        var ext = Path.GetExtension(baseName);
        for (var seq = 1; seq < int.MaxValue; seq++)
        {
            name = stem + "_" + seq + ext;
            path = Takt.Models.Security.TaktPathGuard.CombineInside(backupDir, Takt.Models.Security.TaktPathGuard.RequireFileName(name));
            if (!File.Exists(path))
                return (name, path);
        }

        throw new IOException("ui.text.unabletogenerateuniquefilenamesintheback43f21c.message" + baseName);
    }

    private static string? FindFileUnderRoot(string root, string fileName)
    {
        foreach (var path in Directory.EnumerateFiles(root, "*", SearchOption.TopDirectoryOnly))
        {
            if (string.Equals(Path.GetFileName(path), fileName, StringComparison.OrdinalIgnoreCase))
                return path;
        }

        return null;
    }
}
