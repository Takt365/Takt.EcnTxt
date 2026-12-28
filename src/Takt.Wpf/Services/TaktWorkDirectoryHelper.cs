// ========================================
// 项目名称：节拍·Takt.EcnTxt
// 命名空间：Takt.Wpf.Services
// 文件名称：TaktWorkDirectoryHelper.cs
// 创建时间：2026-12-18
// 创建人：Takt365(Cursor AI)
// 功能描述：导入目录 + 其下 BackFile 备份目录。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Helpers;
using Takt.Models.Ports;
using Takt.Models.Security;

namespace Takt.Wpf.Services;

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
        if (TaktStringHelper.IsNullOrWhiteSpace(workPath))
        {
            error = "ui.text.pleaseselectanimportdirectory.required";
            return false;
        }

        try
        {
            var work = Takt.Models.Security.TaktPathGuard.RequireLocalPath(workPath);
            Directory.CreateDirectory(work);
            var backup = Path.Combine(work, BackupFolderName);
            Directory.CreateDirectory(backup);
            workDirectory = work;
            backupDirectory = backup;
            return true;
        }
        catch (Exception ex)
        {
            error = "ui.text.invaliddirectory.invalid" + TaktSecretSanitizer.Mask(ex.Message);
            return false;
        }
    }

    /// <summary>
    /// 保存导入目录与备份目录。
    /// </summary>
    /// <param name="dirs">
    /// 目录记忆。
    /// </param>
    /// <param name="workDirectory">
    /// 导入目录。
    /// </param>
    /// <param name="backupDirectory">
    /// 备份目录。
    /// </param>
    public static void SaveDirs(ITaktEcnDirsConfig dirs, string workDirectory, string backupDirectory)
        => dirs.SaveDirs(workDirectory, backupDirectory);

    /// <summary>
    /// 优先读已保存目录；否则用配置默认导入目录。
    /// </summary>
    /// <param name="dirs">
    /// 目录记忆。
    /// </param>
    /// <param name="configuredDefault">
    /// 配置中的默认导入目录。
    /// </param>
    /// <param name="workDirectory">
    /// 导入目录。
    /// </param>
    /// <param name="backupDirectory">
    /// 备份目录。
    /// </param>
    /// <param name="error">
    /// 失败原因。
    /// </param>
    /// <returns>
    /// 解析成功为 true。
    /// </returns>
    public static bool TryResolveInitial(
        ITaktEcnDirsConfig dirs,
        string? configuredDefault,
        out string workDirectory,
        out string backupDirectory,
        out string error)
    {
        if (dirs.TryLoadDirs(out var savedWork, out _)
            && TryApply(savedWork, out workDirectory, out backupDirectory, out error))
            return true;

        if (!TaktStringHelper.IsNullOrWhiteSpace(configuredDefault)
            && TryApply(configuredDefault, out workDirectory, out backupDirectory, out error))
            return true;

        workDirectory = string.Empty;
        backupDirectory = string.Empty;
        error = "ui.text.noimportdirectoryhasbeenselected.message";
        return false;
    }
}
