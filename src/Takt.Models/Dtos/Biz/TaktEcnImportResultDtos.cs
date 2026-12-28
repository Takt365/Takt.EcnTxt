// ========================================
// 项目名称：节拍·Takt.EcnTxt
// 命名空间：Takt.Models.Dtos.Biz
// 文件名称：TaktEcnImportResultDtos.cs
// 创建时间：2026-12-22
// 创建人：Takt365(Cursor AI)
// 功能描述：TXT 导入 / 设变同步结果。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

namespace Takt.Models.Dtos.Biz;

/// <summary>
/// TXT 导入 / 设变同步结果。
/// </summary>
public sealed class TaktEcnImportResultDto
{
    /// <summary>
    /// 目标表说明（如 Takt_Wpf_EcnTxt_* / PP_SapEcn）。
    /// </summary>
    public string Target { get; set; } = string.Empty;

    /// <summary>
    /// 主表新增行数。
    /// </summary>
    public int HeaderInserted { get; set; } = 0;

    /// <summary>
    /// 主表更新行数。
    /// </summary>
    public int HeaderUpdated { get; set; } = 0;

    /// <summary>
    /// 子表新增行数。
    /// </summary>
    public int LineInserted { get; set; } = 0;

    /// <summary>
    /// 子表更新行数。
    /// </summary>
    public int LineUpdated { get; set; } = 0;

    /// <summary>
    /// 子表软删行数（本次未再出现的旧行）。
    /// </summary>
    public int LineDeleted { get; set; } = 0;

    /// <summary>
    /// 因无对应主表而跳过的子表行数。
    /// </summary>
    public int LineSkippedNoHeader { get; set; } = 0;

    /// <summary>
    /// 主表新增的设变号列表。
    /// </summary>
    public List<string> HeaderInsertedCodes { get; set; } = [];

    /// <summary>
    /// 主表更新的设变号列表。
    /// </summary>
    public List<string> HeaderUpdatedCodes { get; set; } = [];

    /// <summary>
    /// 结果消息列表。
    /// </summary>
    public List<string> Messages { get; set; } = [];

    /// <summary>
    /// 主表每行全字段旧/新对照。
    /// </summary>
    public List<TaktEcnHeaderChangeDto> HeaderChanges { get; set; } = [];

    /// <summary>
    /// 子表按设变号：替换前旧行与本次新行（全列）。
    /// </summary>
    public List<TaktEcnLineReplaceDto> LineReplacements { get; set; } = [];

    /// <summary>
    /// 已排除清单（缺失 / 不完整 / 孤儿 / 悬挂）。
    /// </summary>
    public List<TaktEcnExclusionItemDto> Exclusions { get; set; } = [];
}
