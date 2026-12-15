// ========================================
// 项目名称：节拍·Takt.EcnTxt
// 命名空间：Takt.Infrastructure
// 文件名称：TaktEcnRepository.cs
// 创建时间：2026-12-14
// 创建人：Takt365(Cursor AI)
// 功能描述：设变主表/子表查询仓储。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Infrastructure.Db;
using Takt.Models.Entities;

namespace Takt.Infrastructure.Repositories;

/// <summary>
/// 设变数据仓储。
/// </summary>
public sealed class TaktEcnRepository
{
    /// <summary>
    /// 按设变号码模糊查询主表（表达式条件，禁止拼接 SQL；take 硬封顶 500）。
    /// </summary>
    /// <param name="connectionString">连接串。</param>
    /// <param name="sourceEcCode">设变号模糊条件；空则不过滤号。</param>
    /// <param name="take">返回行数；小于 1 时按 200，大于 500 时按 500。</param>
    /// <returns>主表行。</returns>
    public List<TaktSourceEcHeader> QueryHeaders(
        string connectionString,
        string? sourceEcCode,
        int take = 200)
    {
        take = take < 1 ? 200 : Math.Min(take, 500);
        using var db = new TaktDbContext(connectionString);
        var q = db.Client.Queryable<TaktSourceEcHeader>()
            .Where(x => x.IsDeleted == 0);
        if (!string.IsNullOrWhiteSpace(sourceEcCode))
        {
            var code = sourceEcCode.Trim();
            q = q.Where(x => x.SourceEcCode.Contains(code));
        }

        return q.OrderBy(x => x.SourceEcCode)
            .Take(take)
            .ToList();
    }

    /// <summary>
    /// 按主表主键查询子表（排除已软删除）；优先 HeaderId，兼按设变号兜底。
    /// </summary>
    /// <param name="connectionString">连接串。</param>
    /// <param name="headerId">主表 Id。</param>
    /// <param name="sourceEcCode">设变号（HeaderId 无行时兜底）。</param>
    /// <returns>子表行。</returns>
    public List<TaktSourceEcLine> QueryLines(
        string connectionString,
        long headerId,
        string? sourceEcCode = null)
    {
        using var db = new TaktDbContext(connectionString);
        var byHeader = db.Client.Queryable<TaktSourceEcLine>()
            .Where(x => x.SourceEcHeaderId == headerId && x.IsDeleted == 0)
            .OrderBy(x => x.LineNumber)
            .ToList();
        if (byHeader.Count > 0 || string.IsNullOrWhiteSpace(sourceEcCode))
            return byHeader;

        return db.Client.Queryable<TaktSourceEcLine>()
            .Where(x => x.SourceEcCode == sourceEcCode.Trim() && x.IsDeleted == 0)
            .OrderBy(x => x.LineNumber)
            .ToList();
    }
}
