// ========================================
// 项目名称：节拍·Takt.EcnTxt
// 命名空间：Takt.Services.Interfaces.Biz
// 文件名称：ITaktEcnImportService.cs
// 创建时间：2026-12-14
// 创建人：Takt365(Cursor AI)
// 功能描述：TXT 预览数据导入 MSSQL 服务接口。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Dtos.Auth;
using Takt.Models.Dtos.Biz;

namespace Takt.Services.Interfaces.Biz;

/// <summary>
/// TXT 导入数据库服务。
/// </summary>
public interface ITaktEcnImportService
{
    /// <summary>
    /// 将预览数据写入 MSSQL。
    /// </summary>
    /// <param name="preview">
    /// 预览结果。
    /// </param>
    /// <param name="scope">
    /// 导入参数（连接串）。
    /// </param>
    /// <param name="cancellationToken">
    /// 取消令牌。
    /// </param>
    /// <returns>
    /// 导入统计结果。
    /// </returns>
    Task<TaktEcnImportResultDto> ImportAsync(
        TaktEcnPreviewDto preview,
        TaktEcnImportScopeDto scope,
        CancellationToken cancellationToken = default);
}

