// ========================================
// 项目名称：节拍·Takt.EcnTxt
// 命名空间：Takt.Services.Interfaces
// 文件名称：ITaktEcnSapSyncService.cs
// 创建时间：2026-12-15
// 创建人：Takt365(Cursor AI)
// 功能描述：将源表字段同步到 Sap_Data.PP_SapEcn / PP_SapEcnSub。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Dtos;

namespace Takt.Services.Interfaces;

/// <summary>
/// 设变 DB 同步服务。
/// </summary>
/// <remarks>
/// 源：预览行（字段与 <c>TaktSourceEcHeader</c> / <c>TaktSourceEcLine</c> 一致）。
/// 目标：<c>PP_SapEcn</c> / <c>PP_SapEcnSub</c>，按设变号 Upsert，不 InitDb。
/// </remarks>
public interface ITaktEcnSapSyncService
{
    /// <summary>
    /// 将预览数据同步写入 PP_SapEcn / PP_SapEcnSub。
    /// </summary>
    /// <param name="preview">预览结果（业务字段与源表实体一致）。</param>
    /// <param name="connectionString">目标库连接串（Sap_Data）。</param>
    /// <param name="cancellationToken">取消令牌。</param>
    /// <returns>同步统计结果。</returns>
    Task<TaktEcnImportResult> SyncAsync(
        TaktEcnPreviewResult preview,
        string connectionString,
        CancellationToken cancellationToken = default);
}
