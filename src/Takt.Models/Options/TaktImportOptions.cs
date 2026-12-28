// ========================================
// 项目名称：节拍·Takt.EcnTxt
// 命名空间：Takt.Models.Options
// 文件名称：TaktImportOptions.cs
// 创建时间：2026-12-15
// 创建人：Takt365(Cursor AI)
// 功能描述：TXT 导入安全上限与默认目录配置。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

namespace Takt.Models.Options;

/// <summary>
/// 导入相关配置（对应 <c>Import</c> 节）。含内存/行数硬上限，用于 OOM 预防。
/// </summary>
/// <remarks>
/// 业务上限：主表最多 100 行；子表单文件可达约 18 万行/设变，硬上限 100 万行。
/// </remarks>
public sealed class TaktImportOptions
{
    /// <summary>
    /// 配置节名称。
    /// </summary>
    public const string SectionName = "Import";

    /// <summary>
    /// 默认 TXT 目录。
    /// </summary>
    public string DefaultDirectory { get; set; } = string.Empty;

    /// <summary>
    /// 单个 TXT（ec.txt / ec-sub.txt）最大字节数；超出拒绝读入。
    /// </summary>
    /// <remarks>
    /// 默认 512 MiB，以容纳约 100 万子表行。
    /// </remarks>
    public long MaxFileBytes { get; set; } = 512L * 1024 * 1024;

    /// <summary>
    /// ec.txt + ec-sub.txt 合计最大字节数；超出拒绝预览。
    /// </summary>
    /// <remarks>
    /// 默认 768 MiB。
    /// </remarks>
    public long MaxTotalFileBytes { get; set; } = 768L * 1024 * 1024;

    /// <summary>
    /// 主表最大解析行数；超出中止。
    /// </summary>
    /// <remarks>
    /// 业务上限 100。
    /// </remarks>
    public int MaxHeaderRows { get; set; } = 100;

    /// <summary>
    /// 子表最大解析行数；超出中止。
    /// </summary>
    /// <remarks>
    /// 业务上限 100 万（单设变可达约 18 万行）。
    /// </remarks>
    public int MaxLineRows { get; set; } = 1_000_000;

    /// <summary>
    /// 操作日志明细（变更/排除）序列化行数上限；超出只写摘要。
    /// </summary>
    public int MaxOperLogDetailItems { get; set; } = 200;

    /// <summary>
    /// 子表写入批大小（导入/同步分批 Insert，避免百万行一次装入）。
    /// </summary>
    public int LineWriteBatchSize { get; set; } = 5_000;

    /// <summary>
    /// 单设变号子表变更明细最大行数；超过则只记行数不记逐行字段。
    /// </summary>
    public int LineDetailLogMaxRows { get; set; } = 100;

    /// <summary>
    /// UI 预览网格最多展示的子表行数（全量仍保留在内存供导入/同步）。
    /// </summary>
    public int MaxUiPreviewLines { get; set; } = 2_000;

    /// <summary>
    /// 设变查询主表最大返回行数上限（仓储硬封顶）。
    /// </summary>
    public int MaxQueryTake { get; set; } = 500;
}
