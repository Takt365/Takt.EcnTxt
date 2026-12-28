// ========================================
// 项目名称：节拍·Takt.EcnTxt
// 命名空间：Takt.Infrastructure.Config
// 文件名称：TaktEcnDirsConfigStore.cs
// 创建时间：2026-12-23
// 创建人：Takt365(Cursor AI)
// 功能描述：导入/备份目录记忆实现。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Ports;

namespace Takt.Infrastructure.Config;

/// <summary>
/// 导入目录与备份目录持久化实现。
/// </summary>
public sealed class TaktEcnDirsConfigStore : ITaktEcnDirsConfig
{
    /// <summary>
    /// 读取上次导入/备份目录。
    /// </summary>
    /// <param name="workDirectory">
    /// 导入目录。
    /// </param>
    /// <param name="backupDirectory">
    /// 备份目录。
    /// </param>
    /// <returns>
    /// 文件不存在或字段空时返回 false。
    /// </returns>
    public bool TryLoadDirs(out string workDirectory, out string backupDirectory)
        => TaktEcnDirsConfig.TryLoadDirs(out workDirectory, out backupDirectory);

    /// <summary>
    /// 保存导入/备份目录。
    /// </summary>
    /// <param name="workDirectory">
    /// 导入目录。
    /// </param>
    /// <param name="backupDirectory">
    /// 备份目录。
    /// </param>
    public void SaveDirs(string workDirectory, string backupDirectory)
        => TaktEcnDirsConfig.SaveDirs(workDirectory, backupDirectory);
}
