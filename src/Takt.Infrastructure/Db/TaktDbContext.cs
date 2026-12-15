// ========================================
// 项目名称：节拍·Takt.EcnTxt
// 命名空间：Takt.Infrastructure
// 文件名称：TaktDbContext.cs
// 创建时间：2026-12-14
// 创建人：Takt365(Cursor AI)
// 功能描述：MSSQL SqlSugar 连接管理与 CodeFirst。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Serilog;
using SqlSugar;
using Takt.Models.Entities;
using Takt.Models.Options;

namespace Takt.Infrastructure.Db;

/// <summary>
/// 数据库上下文。
/// </summary>
/// <remarks>
/// 使用 SqlSugar CodeFirst：库不存在则创建，再按实体特性初始化表结构。
/// CodeFirst <b>仅</b> 针对 <c>Takt_EcnTxt_*</c>。
/// <c>TaktPpSapEcn</c> / <c>TaktPpSapEcnSub</c> 仅供同步读写既有表，<b>永远不得</b> 进入 InitTables。
/// </remarks>
public sealed class TaktDbContext : IDisposable
{
    /// <summary>
    /// CodeFirst 允许建表的实体（仅本工具表）。
    /// </summary>
    private static readonly Type[] CodeFirstEntityTypes =
    [
        typeof(TaktSourceEcHeader),
        typeof(TaktSourceEcLine),
        typeof(TaktOperLog)
    ];

    /// <summary>
    /// 同步专用实体：禁止出现在任何 CodeFirst / InitTables 清单中。
    /// </summary>
    private static readonly Type[] SyncOnlyNeverCreateTableTypes =
    [
        typeof(TaktPpSapEcn),
        typeof(TaktPpSapEcnSub)
    ];

    private readonly SqlSugarScope _db;

    /// <summary>
    /// 当前连接串。
    /// </summary>
    public string ConnectionString { get; }

    /// <summary>
    /// SqlSugar 客户端。
    /// </summary>
    public ISqlSugarClient Client => _db;

    /// <summary>
    /// 构造函数。
    /// </summary>
    /// <param name="connectionString">MSSQL 连接串。</param>
    public TaktDbContext(string connectionString)
    {
        if (string.IsNullOrWhiteSpace(connectionString))
            throw new InvalidOperationException("数据库连接字符串不能为空。");

        ConnectionString = connectionString;
        _db = TaktSqlSugarFactory.Create(connectionString);
    }

    /// <summary>
    /// SqlSugar CodeFirst：创建数据库（若不存在）并按实体建表/补列。
    /// </summary>
    /// <param name="enabled">是否执行；仅由调用方传入的 InitDb 决定，与同步映射无关。</param>
    /// <returns>执行结果（禁用 / 有数据跳过 / 已执行）。</returns>
    /// <remarks>
    /// 仅初始化 <see cref="CodeFirstEntityTypes"/>（Takt_EcnTxt_*）；禁止 PP_Sap*。
    /// 业务表已有数据时跳过 InitTables。不含任何 Sap 列名映射。
    /// </remarks>
    public TaktInitDbResult InitDb(bool enabled = true)
    {
        if (!enabled)
            return TaktInitDbResult.SkippedDisabled;

        EnsureCodeFirstExcludesSyncOnlyEntities(CodeFirstEntityTypes);

        _db.DbMaintenance.CreateDatabase();

        if (HasBusinessData())
            return TaktInitDbResult.SkippedHasData;

        _db.CodeFirst
            .SetStringDefaultLength(200)
            .InitTables(CodeFirstEntityTypes);
        return TaktInitDbResult.Executed;
    }

    /// <summary>
    /// 业务表（主表 / 子表）是否已有任意行。
    /// </summary>
    /// <returns>任一张业务表存在且含数据时为 true。</returns>
    private bool HasBusinessData()
    {
        if (_db.DbMaintenance.IsAnyTable("Takt_EcnTxt_EcHeader", false)
            && _db.Queryable<TaktSourceEcHeader>().Any())
            return true;

        if (_db.DbMaintenance.IsAnyTable("Takt_EcnTxt_EcLine", false)
            && _db.Queryable<TaktSourceEcLine>().Any())
            return true;

        return false;
    }

    /// <summary>
    /// 确保 CodeFirst 类型列表不含同步专用实体（PP_SapEcn / PP_SapEcnSub）。
    /// </summary>
    /// <param name="types">待 InitTables 的类型。</param>
    /// <exception cref="InvalidOperationException">列表含同步专用实体时抛出。</exception>
    private static void EnsureCodeFirstExcludesSyncOnlyEntities(IReadOnlyList<Type> types)
    {
        foreach (var banned in SyncOnlyNeverCreateTableTypes)
        {
            if (types.Any(t => t == banned))
            {
                throw new InvalidOperationException(
                    $"{banned.Name} 仅用于同步既有设变表，禁止 InitDb / CodeFirst 建表。");
            }
        }
    }

    /// <summary>
    /// 测试连接。
    /// </summary>
    /// <returns>是否连通。</returns>
    public bool TestConnection()
    {
        return _db.Ado.Connection.State == System.Data.ConnectionState.Open
               || OpenQuiet();
    }

    /// <summary>
    /// 尝试打开连接并立即关闭，用于连通性探测。
    /// </summary>
    /// <returns>是否可连通。</returns>
    private bool OpenQuiet()
    {
        try
        {
            _db.Ado.Open();
            return true;
        }
        catch (Exception ex)
        {
            Log.Debug(ex, "数据库连通性探测失败");
            return false;
        }
        finally
        {
            try
            {
                _db.Ado.Close();
            }
            catch (Exception ex)
            {
                Log.Debug(ex, "关闭探测连接时忽略");
            }
        }
    }

    /// <summary>
    /// 释放 SqlSugar 客户端。
    /// </summary>
    public void Dispose() => _db.Dispose();
}


