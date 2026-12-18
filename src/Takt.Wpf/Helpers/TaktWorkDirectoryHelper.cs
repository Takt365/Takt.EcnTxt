// ========================================
// 项目名称：节拍·Takt.EcnTxt
// 命名空间：Takt.Wpf.Helpers
// 文件名称：TaktWorkDirectoryHelper.cs
// 创建时间：2026-12-18
// 创建人：Takt365(Cursor AI)
// 功能描述：导入目录 + 其下 BackFile 备份目录。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Infrastructure.Config;
using Takt.Models.Security;

namespace Takt.Wpf.Helpers;

/// <summary>
/// 工作目录：导入目录存放 ec.txt；备份目录为导入目录下 BackFile。
/// </summary>
public static class TaktWorkDirectoryHelper
{
    public const string BackupFolderName = "BackFile";

    /// <summary>
    /// 校验导入目录并确保 BackFile 存在。
    /// </summary>
    public static bool TryApply(
        string workPath,
        out string workDirectory,
        out string backupDirectory,
        out string error)
    {
        workDirectory = string.Empty;
        backupDirectory = string.Empty;
        error = string.Empty;
        if (string.IsNullOrWhiteSpace(workPath))
        {
            error = "请选择导入目录。";
            return false;
        }

        try
        {
            var work = Path.GetFullPath(workPath.Trim());
            Directory.CreateDirectory(work);
            var backup = Path.Combine(work, BackupFolderName);
            Directory.CreateDirectory(backup);
            workDirectory = work;
            backupDirectory = backup;
            return true;
        }
        catch (Exception ex)
        {
            error = "目录无效：" + TaktSecretSanitizer.Mask(ex.Message);
            return false;
        }
    }

    public static void SaveDirs(string workDirectory, string backupDirectory)
        => TaktEcnDirsConfig.SaveDirs(workDirectory, backupDirectory);

    /// <summary>
    /// 优先读已保存目录；否则用配置默认导入目录。
    /// </summary>
    public static bool TryResolveInitial(
        string? configuredDefault,
        out string workDirectory,
        out string backupDirectory,
        out string error)
    {
        if (TaktEcnDirsConfig.TryLoadDirs(out var savedWork, out _)
            && TryApply(savedWork, out workDirectory, out backupDirectory, out error))
            return true;

        if (!string.IsNullOrWhiteSpace(configuredDefault)
            && TryApply(configuredDefault, out workDirectory, out backupDirectory, out error))
            return true;

        workDirectory = string.Empty;
        backupDirectory = string.Empty;
        error = "尚未选择导入目录。";
        return false;
    }
}
