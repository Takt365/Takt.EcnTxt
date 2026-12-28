// ========================================
// 项目名称：节拍·Takt.EcnTxt
// 命名空间：Takt.Services.Interfaces.Biz
// 文件名称：ITaktEcnFileService.cs
// 创建时间：2026-12-14
// 创建人：Takt365(Cursor AI)
// 功能描述：TXT 文件读取与固定长度解析服务接口。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Dtos.Auth;
using Takt.Models.Dtos.Biz;

namespace Takt.Services.Interfaces.Biz;

/// <summary>
/// TXT 文件读取与解析服务。
/// </summary>
public interface ITaktEcnFileService
{
    /// <summary>
    /// 从目录读取 ec.txt / ec-sub.txt 并生成预览结果。
    /// </summary>
    /// <param name="directoryPath">
    /// 含 TXT 的目录。
    /// </param>
    /// <returns>
    /// 预览结果。
    /// </returns>
    TaktEcnPreviewDto LoadPreview(string directoryPath);
}

