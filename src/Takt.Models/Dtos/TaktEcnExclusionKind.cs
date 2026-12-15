// ========================================
// 项目名称：节拍·Takt.EcnTxt
// 命名空间：Takt.Models.Dtos
// 文件名称：TaktEcnExclusionKind.cs
// 创建时间：2026-12-15
// 创建人：Takt365(Cursor AI)
// 功能描述：导入/同步排除类别（缺失 / 不完整 / 孤儿 / 悬挂）。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

namespace Takt.Models.Dtos;

/// <summary>
/// 排除类别。
/// </summary>
public enum TaktEcnExclusionKind
{
    /// <summary>
    /// 关键字段缺失（如设变号为空）。
    /// </summary>
    MissingData = 0,

    /// <summary>
    /// 解析/引用不完整（ParseMessage、重复设变号、主表有子表无）。
    /// </summary>
    IncompleteReference = 1,

    /// <summary>
    /// 孤儿数据：主表无、子表有。
    /// </summary>
    OrphanData = 2,

    /// <summary>
    /// 悬挂引用（保留枚举值；现统一归入引用不完整文案，不再单独使用）。
    /// </summary>
    DanglingReference = 3
}
