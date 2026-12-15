// ========================================
// 项目名称：节拍·Takt.EcnTxt
// 命名空间：Takt.Infrastructure
// 文件名称：TaktSqlSugarFactory.cs
// 创建时间：2026-12-14
// 创建人：Takt365(Cursor AI)
// 功能描述：创建 MSSQL SqlSugar 客户端。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using SqlSugar;

namespace Takt.Infrastructure.Db;

/// <summary>
/// SqlSugar 客户端工厂。
/// </summary>
public static class TaktSqlSugarFactory
{
    /// <summary>
    /// 按连接串创建 SqlSugarScope。
    /// </summary>
    /// <param name="connectionString">MSSQL 连接串。</param>
    /// <returns>SqlSugar 作用域客户端。</returns>
    /// <remarks>
    /// <see cref="InitKeyType.Attribute"/>：主键/列定义取自实体特性，配合 CodeFirst 建表。
    /// </remarks>
    public static SqlSugarScope Create(string connectionString)
    {
        return new SqlSugarScope(new ConnectionConfig
        {
            ConnectionString = connectionString,
            DbType = DbType.SqlServer,
            IsAutoCloseConnection = true,
            InitKeyType = InitKeyType.Attribute,
            MoreSettings = new ConnMoreSettings
            {
                SqlServerCodeFirstNvarchar = true
            }
        });
    }
}
