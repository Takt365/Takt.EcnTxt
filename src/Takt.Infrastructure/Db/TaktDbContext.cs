// ========================================
// 项目名称：节拍·Takt.EcnTxt
// 命名空间：Takt.Infrastructure.Db
// 文件名称：TaktDbContext.cs
// 创建时间：2026-12-14
// 创建人：Takt365(Cursor AI)
// 功能描述：MSSQL SqlSugar 连接管理与 CodeFirst。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Helpers;
using Serilog;
using SqlSugar;
using Takt.Models.Enums;
using Takt.Models.Entities;
using Takt.Models.Entities.Auth;
using Takt.Models.Entities.Biz;
using Takt.Models.Security;
using Takt.Models.Options;

using Takt.Models.Repositories;

namespace Takt.Infrastructure.Db;

/// <summary>
/// 数据库上下文。
/// </summary>
/// <remarks>
/// 使用 SqlSugar CodeFirst：库不存在则创建，再按实体特性初始化表结构。
/// CodeFirst <b>仅</b> 针对 <c>Takt_Wpf_EcnTxt_*</c>。
/// <c>TaktPpSapEcn</c> / <c>TaktPpSapEcnSub</c> 仅供同步读写既有表，<b>永远不得</b> 进入 InitTables。
/// </remarks>
public sealed class TaktDbContext : ITaktDbContext, IDisposable
{
    /// <summary>
    /// CodeFirst 允许建表的实体。
    /// </summary>
    /// <remarks>
    /// 由 Auth 目录自动扫描得到。
    /// </remarks>
    private static readonly Type[] CodeFirstEntityTypes = TaktAuthEntities.Types;

    private readonly TaktDbOptions _dbOptions;
    private readonly object _clientGate = new();
    private SqlSugarScope? _client;

    /// <summary>
    /// 延迟创建的 SqlSugar 客户端。
    /// </summary>
    private SqlSugarScope _db
    {
        get
        {
            if (_client is not null)
                return _client;
            lock (_clientGate)
            {
                if (_client is null)
                {
                    if (TaktStringHelper.IsNullOrWhiteSpace(_dbOptions.ConnectionString))
                        throw new InvalidOperationException("数据库连接字符串不能为空。");
                    _client = TaktSqlSugarFactory.Create(_dbOptions.ConnectionString, _dbOptions.DbType);
                }

                return _client;
            }
        }
    }

    /// <summary>
    /// 已完成表结构补齐的连接串。
    /// </summary>
    private static readonly HashSet<string> ReadySchemas = new(StringComparer.Ordinal);

    /// <summary>
    /// 表结构补齐缓存锁。
    /// </summary>
    private static readonly object SchemaGate = new();

    /// <summary>
    /// 当前连接串。
    /// </summary>
    public string ConnectionString => _dbOptions.ConnectionString;

    /// <summary>
    /// SqlSugar 客户端。
    /// </summary>
    public ISqlSugarClient Client => _db;

    /// <summary>
    /// 构造函数。
    /// </summary>
    /// <param name="dbOptions">
    /// 数据库配置，含当前连接串与 Database:DbType。
    /// </param>
    public TaktDbContext(TaktDbOptions dbOptions)
    {
        _dbOptions = dbOptions ?? throw new ArgumentNullException(nameof(dbOptions));
    }

    /// <summary>
    /// SqlSugar CodeFirst：创建数据库（若不存在）并按实体建表/补列。
    /// </summary>
    /// <param name="enabled">
    /// 是否执行；仅由调用方传入的 InitDb 决定，与同步映射无关。
    /// </param>
    /// <returns>
    /// 执行结果（禁用 / 有数据跳过 / 已执行）。
    /// </returns>
    /// <remarks>
    /// 仅初始化 <see cref="CodeFirstEntityTypes"/>（Takt_Wpf_EcnTxt_*）；禁止 PP_Sap*。
    /// 业务表已有数据时跳过 InitTables。不含任何 Sap 列名映射。
    /// </remarks>
    public TaktInitDbResult InitDb(bool enabled = true)
    {
        if (IsSchemaReady("init"))
            return enabled ? TaktInitDbResult.Executed : TaktInitDbResult.SkippedDisabled;

        Log.Information("InitDb 开始 Enabled={Enabled}", enabled);
        if (!enabled)
        {
            Log.Information("InitDb 已关闭，跳过建库建表");
            MarkSchemaReady("init");
            return TaktInitDbResult.SkippedDisabled;
        }

        EnsureCodeFirstExcludesSyncOnlyEntities(CodeFirstEntityTypes);

        try
        {
            Log.Information("开始创建数据库");
            _db.DbMaintenance.CreateDatabase();
            Log.Information("创建数据库完成");
        }
        catch (Exception ex)
        {
            Log.Warning(ex, "CreateDatabase 未完成，继续创建 EcnTxt 应用表");
        }

        if (HasBusinessData())
        {
            Log.Information("开始初始化表：已有业务数据，补齐缺失表");
            EnsureMissingAuthTables();
            EnsureCodeFirstColumnDefaults();
            EnsureCurrentMenuColumns();
            MarkSchemaReady("perm");
            MarkSchemaReady("culture");
            MarkSchemaReady("init");
            Log.Information("初始化表完成");
            return TaktInitDbResult.SkippedHasData;
        }

        Log.Information("开始初始化表 Tables={Tables}", string.Join(", ", CodeFirstEntityTypes.Select(type => type.Name)));
        _db.CodeFirst
            .SetStringDefaultLength(200)
            .InitTables(CodeFirstEntityTypes);
        Log.Information("初始化表完成");
        EnsureCodeFirstColumnDefaults();
        EnsureCurrentMenuColumns();
        MarkSchemaReady("perm");
        MarkSchemaReady("culture");
        MarkSchemaReady("init");
        return TaktInitDbResult.Executed;
    }

    /// <summary>
    /// 补齐菜单信息、用户、角色、角色用户与角色菜单表。不建 PP_Sap*。
    /// </summary>
    /// <remarks>
    /// CodeFirst 初始化 Takt_Wpf_EcnTxt_Menu、Takt_Wpf_EcnTxt_User、Takt_Wpf_EcnTxt_Role、Takt_Wpf_EcnTxt_UserRole、Takt_Wpf_EcnTxt_RoleMenu 与 Takt_Wpf_EcnTxt_OperLog。
    /// </remarks>
    public void EnsurePermTables()
    {
        if (IsSchemaReady("perm"))
            return;

        Log.Information("开始初始化表 Tables={Tables}", string.Join(", ", CodeFirstEntityTypes.Select(type => type.Name)));
        _db.CodeFirst.SetStringDefaultLength(200).InitTables(CodeFirstEntityTypes);
        Log.Information("初始化表完成");
        EnsureCodeFirstColumnDefaults();
        EnsureCurrentMenuColumns();
        MarkSchemaReady("perm");
    }

    /// <summary>
    /// 补齐语言信息与翻译表。不建 PP_Sap*。
    /// </summary>
    /// <remarks>
    /// CodeFirst 初始化 Takt_Wpf_EcnTxt_Culture 与 Takt_Wpf_EcnTxt_Translation。
    /// </remarks>
    public void EnsureCultureTables()
    {
        if (IsSchemaReady("culture"))
            return;

        Log.Information("开始初始化表 Tables={Tables}", string.Join(", ", CodeFirstEntityTypes.Select(type => type.Name)));
        _db.CodeFirst.SetStringDefaultLength(200).InitTables(CodeFirstEntityTypes);
        Log.Information("初始化表完成");
        EnsureCodeFirstColumnDefaults();
        MarkSchemaReady("culture");
    }

    /// <summary>
    /// 按 SeedData 开关写入或更新角色、用户、角色用户、菜单、角色菜单、语言与翻译。
    /// </summary>
    /// <param name="enabled">
    /// 是否写入种子；对应 Database:SeedData。
    /// </param>
    /// <param name="userName">
    /// 写入 CreatedBy 的用户编码。
    /// </param>
    /// <remarks>
    /// 与 <see cref="InitDb"/> 平级。
    /// 先补齐权限表与语言表，enabled 为 false 时不写种子行。
    /// </remarks>
    public void Seed(bool enabled, string userName)
    {
        if (IsSchemaReady("seed"))
            return;

        Log.Information("Seed 开始 Enabled={Enabled}", enabled);
        EnsurePermTables();
        EnsureCultureTables();
        EnsureCodeFirstColumnDefaults();
        EnsureCurrentMenuColumns();
        if (!enabled)
        {
            Log.Information("Seed 已关闭，跳过种子写入");
            MarkSchemaReady("seed");
            return;
        }
        TaktDbSeed.Apply(this, userName);
        MarkSchemaReady("seed");
        Log.Information("Seed 完成");
    }

    /// <summary>
    /// 补建缺失的 Auth 实体表。
    /// </summary>
    /// <remarks>
    /// 已有业务数据时不改已存在的表，只创建尚未建立的 Auth 表。
    /// </remarks>
    private void EnsureMissingAuthTables()
    {
        var missing = CodeFirstEntityTypes
            .Where(type => !_db.DbMaintenance.IsAnyTable(_db.EntityMaintenance.GetEntityInfo(type).DbTableName, false))
            .ToArray();
        if (missing.Length > 0)
            _db.CodeFirst.SetStringDefaultLength(200).InitTables(missing);
        _db.CodeFirst.SetStringDefaultLength(200).InitTables(typeof(TaktEcnTxtCulture), typeof(TaktEcnTxtTranslation), typeof(TaktEcnTxtOperLog));
        EnsureCurrentMenuColumns();
    }

    /// <summary>
    /// 业务表（主表 / 子表）是否已有任意行。
    /// </summary>
    /// <returns>
    /// 任一张业务表存在且含数据时为 true。
    /// </returns>
    private bool HasBusinessData()
    {
        var headerTable = _db.EntityMaintenance.GetEntityInfo(typeof(TaktSourceEcHeader)).DbTableName;
        if (_db.DbMaintenance.IsAnyTable(headerTable, false)
            && _db.Queryable<TaktSourceEcHeader>().Any())
            return true;

        var lineTable = _db.EntityMaintenance.GetEntityInfo(typeof(TaktSourceEcLine)).DbTableName;
        if (_db.DbMaintenance.IsAnyTable(lineTable, false)
            && _db.Queryable<TaktSourceEcLine>().Any())
            return true;

        return false;
    }

    /// <summary>
    /// 校验 CodeFirst 类型都来自 Auth 目录。
    /// </summary>
    /// <param name="types">
    /// 待 InitTables 的类型。
    /// </param>
    private static void EnsureCodeFirstExcludesSyncOnlyEntities(IReadOnlyList<Type> types)
    {
        foreach (var type in types)
        {
            if (!TaktAuthEntities.Types.Contains(type))
                throw new InvalidOperationException(type.Name + " 不在 Auth 目录中，禁止 InitDb / CodeFirst 建表。");
        }
    }

    /// <summary>
    /// 测试连接。
    /// </summary>
    /// <returns>
    /// 是否连通。
    /// </returns>
    public bool TestConnection()
    {
        return _db.Ado.Connection.State == System.Data.ConnectionState.Open
               || TryOpenQuiet();
    }

    /// <summary>
    /// 尝试打开连接并立即关闭，用于连通性探测。
    /// </summary>
    /// <returns>
    /// 是否可连通。
    /// </returns>
    private bool TryOpenQuiet()
    {
        try
        {
            _db.Ado.Open();
            return true;
        }
        catch (Exception ex)
        {
            Log.Error(ex, "数据库连通性探测失败");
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
    /// 菜单表只保留当前 ParentId 列。
    /// </summary>
    /// <remarks>
    /// 表名：Takt_Wpf_EcnTxt_Menu。
    /// 跳过 InitTables 后若缺少 ParentId，按当前列补齐，默认值为 1。
    /// 存在 ParentCode 列时删除该列。
    /// </remarks>
    private void EnsureCurrentMenuColumns()
    {
        const string table = "Takt_Wpf_EcnTxt_Menu";
        if (!_db.DbMaintenance.IsAnyTable(table, false))
            return;
        if (!_db.DbMaintenance.IsAnyColumn(table, "ParentId", false))
        {
            _db.DbMaintenance.AddColumn(table, new DbColumnInfo
            {
                DbColumnName = "ParentId",
                DataType = "bigint",
                IsNullable = false,
                DefaultValue = "1",
                ColumnDescription = "父菜单 Id"
            });
        }

        if (_db.DbMaintenance.IsAnyColumn(table, "ParentCode", false))
            _db.DbMaintenance.DropColumn(table, "ParentCode");
    }

    /// <summary>
    /// 按实体 DefaultValue 补齐 CodeFirst 表的 SQL DEFAULT 约束。
    /// </summary>
    /// <remarks>
    /// 仅处理 Takt_Wpf_EcnTxt_* 白名单表，不改 PP_Sap*。
    /// 自增 Id 不写 DefaultValue。
    /// 列上已有 DEFAULT 时不再重复添加。
    /// 业务表已有数据而跳过 InitTables 时仍补 DEFAULT。
    /// </remarks>
    private void EnsureCodeFirstColumnDefaults()
    {
        foreach (var type in CodeFirstEntityTypes)
        {
            var entityInfo = _db.EntityMaintenance.GetEntityInfo(type);
            if (!_db.DbMaintenance.IsAnyTable(entityInfo.DbTableName, false))
                continue;
            _db.DbMaintenance.AddDefaultValue(entityInfo);
        }
    }

    /// <summary>
    /// 仅补齐操作日志表。
    /// </summary>
    /// <remarks>
    /// 不对 PP_Sap* 同步实体执行 InitTables。
    /// </remarks>
    public void EnsureOperLogTable()
    {
        Log.Information("开始初始化表 Tables={Tables}", string.Join(", ", CodeFirstEntityTypes.Select(type => type.Name)));
        Client.CodeFirst.InitTables(CodeFirstEntityTypes);
        Log.Information("初始化表完成");
    }

    /// <summary>
    /// 同一连接串的表结构补齐是否已完成。
    /// </summary>
    /// <param name="kind">
    /// 补齐类别：perm 或 culture。
    /// </param>
    /// <returns>
    /// 已完成时为 true。
    /// </returns>
    private bool IsSchemaReady(string kind)
    {
        lock (SchemaGate)
            return ReadySchemas.Contains(kind + "\n" + ConnectionString);
    }

    /// <summary>
    /// 记录同一连接串的表结构补齐已完成。
    /// </summary>
    /// <param name="kind">
    /// 补齐类别：perm 或 culture。
    /// </param>
    private void MarkSchemaReady(string kind)
    {
        lock (SchemaGate)
            ReadySchemas.Add(kind + "\n" + ConnectionString);
    }

    /// <summary>
    /// 释放 SqlSugar 客户端。
    /// </summary>
    public void Dispose()
    {
        lock (_clientGate)
        {
            _client?.Dispose();
            _client = null;
        }
    }
}
