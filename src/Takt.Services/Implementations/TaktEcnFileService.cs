// ========================================
// 项目名称：节拍·Takt.EcnTxt
// 命名空间：Takt.Services
// 文件名称：TaktEcnFileService.cs
// 创建时间：2026-12-14
// 创建人：Takt365(Cursor AI)
// 功能描述：按制表符或固定长度 layout 解析 ec.txt / ec-sub.txt。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Globalization;
using System.Text;
using Takt.Models.Dtos;
using Takt.Models.Entities;
using Takt.Models.Layouts;
using Takt.Models.Options;
using Takt.Models.Security;
using Takt.Services.Interfaces;

namespace Takt.Services;

/// <summary>
/// 解析 ec.txt / ec-sub.txt。
/// </summary>
/// <remarks>
/// 先整文件检测是否含制表符：有则全程严格按 Tab 列顺序映射；无则全程严格按
/// <see cref="TaktEcTxtLayout"/> 固定宽截取。编码为 SAP 4110（UTF-8）。
/// 读取前校验路径落在所选目录内，并按 <see cref="TaktImportOptions.MaxFileBytes"/> 拒绝过大文件。
/// </remarks>
public sealed class TaktEcnFileService : ITaktEcnFileService
{
    private readonly TaktImportOptions _importOptions;

    /// <summary>
    /// 构造函数。
    /// </summary>
    /// <param name="importOptions">导入安全上限。</param>
    public TaktEcnFileService(TaktImportOptions importOptions)
    {
        _importOptions = importOptions ?? throw new ArgumentNullException(nameof(importOptions));
    }

    /// <summary>
    /// SAP 代码页 4110 = UTF-8。
    /// </summary>
    private static readonly Encoding FileEncoding = new UTF8Encoding(
        encoderShouldEmitUTF8Identifier: false,
        throwOnInvalidBytes: false);

    /// <summary>
    /// 主表行最小字节长度（固定宽模式，截取到 SourceRelatedDrawing 字段末尾）。
    /// </summary>
    private static readonly int HeaderMinLen =
        TaktEcTxtLayout.HeaderFields
            .First(x => x.PropertyName == nameof(TaktSourceEcHeader.SourceRelatedDrawing))
            .From
        + TaktEcTxtLayout.HeaderFields
            .First(x => x.PropertyName == nameof(TaktSourceEcHeader.SourceRelatedDrawing))
            .Len
        - 1;

    /// <summary>
    /// 从指定目录读取 ec.txt / ec-sub.txt，按制表符或固定宽 layout 解析并生成预览。
    /// </summary>
    /// <param name="directoryPath">含 TXT 的目录路径。</param>
    /// <returns>预览结果（含解析模式、主表/子表行与错误列表）。</returns>
    public TaktEcnPreviewResult LoadPreview(string directoryPath)
    {
        TaktResourceGuard.EnsureExecutionStack();
        var result = new TaktEcnPreviewResult { DirectoryPath = directoryPath };
        if (string.IsNullOrWhiteSpace(directoryPath))
        {
            result.Errors.Add("目录不存在。");
            return result;
        }

        string root;
        try
        {
            root = Path.GetFullPath(directoryPath.Trim());
        }
        catch (Exception)
        {
            result.Errors.Add("目录路径非法。");
            return result;
        }

        if (!Directory.Exists(root))
        {
            result.Errors.Add("目录不存在。");
            return result;
        }

        result.DirectoryPath = root;
        var ecPath = FindFileUnderRoot(root, "ec.txt");
        var ecSubPath = FindFileUnderRoot(root, "ec-sub.txt");
        if (ecPath is null) result.Errors.Add("未找到 ec.txt。");
        if (ecSubPath is null) result.Errors.Add("未找到 ec-sub.txt。");
        if (result.Errors.Count > 0) return result;

        try
        {
            EnsureFileWithinRoot(root, ecPath!);
            EnsureFileWithinRoot(root, ecSubPath!);
            var ecLen = EnsureReadableSize(ecPath!, _importOptions.MaxFileBytes);
            var ecSubLen = EnsureReadableSize(ecSubPath!, _importOptions.MaxFileBytes);
            var totalMax = _importOptions.MaxTotalFileBytes > 0
                ? _importOptions.MaxTotalFileBytes
                : _importOptions.MaxFileBytes;
            if (ecLen + ecSubLen > totalMax)
            {
                throw new InvalidOperationException(
                    $"两文件合计过大（{ecLen + ecSubLen:N0} 字节），上限 {totalMax:N0} 字节。");
            }

            // 读盘+解析对象前预留内存，不足则直接失败（预防 OOM）
            TaktResourceGuard.EnsureFreeMemoryForFile(ecLen + ecSubLen);
        }
        catch (Exception ex)
        {
            result.Errors.Add(ex.Message);
            return result;
        }

        result.EcFilePath = ecPath!;
        result.EcSubFilePath = ecSubPath!;
        try
        {
            var (headers, ecUseTab) = ParseHeaders(ecPath!);
            var (lines, ecSubUseTab) = ParseLines(ecSubPath!);
            result.Headers = headers;
            result.Lines = lines;
            result.EcParseMode = FormatParseMode(ecUseTab);
            result.EcSubParseMode = FormatParseMode(ecSubUseTab);
        }
        catch (Exception ex) when (ex is OutOfMemoryException
                                       or InsufficientExecutionStackException
                                       or InvalidOperationException)
        {
            result.Headers = [];
            result.Lines = [];
            result.Errors.Add(ex.Message);
        }

        return result;
    }

    /// <summary>
    /// 解析方式显示文案。
    /// </summary>
    private static string FormatParseMode(bool useTab)
        => useTab ? "按制表符" : "按固定宽 layout";

    /// <summary>
    /// 在目录顶层按文件名查找（忽略大小写），返回规范化全路径。
    /// </summary>
    /// <param name="rootFullPath">已规范化的目录全路径。</param>
    /// <param name="fileName">目标文件名。</param>
    /// <returns>文件全路径；未找到为 null。</returns>
    private static string? FindFileUnderRoot(string rootFullPath, string fileName)
    {
        var hit = Directory.EnumerateFiles(rootFullPath, "*", SearchOption.TopDirectoryOnly)
            .FirstOrDefault(x => string.Equals(Path.GetFileName(x), fileName, StringComparison.OrdinalIgnoreCase));
        return hit is null ? null : Path.GetFullPath(hit);
    }

    /// <summary>
    /// 确认文件全路径落在根目录之下，禁止路径穿越。
    /// </summary>
    /// <param name="rootFullPath">根目录全路径。</param>
    /// <param name="fileFullPath">文件全路径。</param>
    private static void EnsureFileWithinRoot(string rootFullPath, string fileFullPath)
    {
        var root = rootFullPath.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar)
                   + Path.DirectorySeparatorChar;
        if (!fileFullPath.StartsWith(root, StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException($"文件不在选定目录内：{Path.GetFileName(fileFullPath)}");
    }

    /// <summary>
    /// 读取前校验文件大小，避免一次性装入过大 TXT 导致 OOM。
    /// </summary>
    /// <param name="path">文件路径。</param>
    /// <param name="maxBytes">允许的最大字节数。</param>
    /// <returns>文件字节长度。</returns>
    private static long EnsureReadableSize(string path, long maxBytes)
    {
        if (maxBytes <= 0)
            throw new InvalidOperationException("Import:MaxFileBytes 配置无效。");

        var length = new FileInfo(path).Length;
        if (length > maxBytes)
        {
            throw new InvalidOperationException(
                $"文件过大（{length:N0} 字节），上限 {maxBytes:N0} 字节：{Path.GetFileName(path)}");
        }

        return length;
    }

    /// <summary>
    /// 解析主表 ec.txt：先整文件判定制表符模式；行数硬上限 + 周期栈预检。
    /// </summary>
    /// <param name="path">ec.txt 全路径。</param>
    /// <returns>行列表与是否制表符模式。</returns>
    private (List<TaktEcnHeaderRow> Rows, bool UseTab) ParseHeaders(string path)
    {
        var fileBytes = ReadFileBytes(path);
        var useTab = FileContainsTab(fileBytes);
        var maxRows = _importOptions.MaxHeaderRows < 1 ? 100 : _importOptions.MaxHeaderRows;
        var rows = new List<TaktEcnHeaderRow>();
        var lineNo = 0;
        foreach (var lineBytes in SplitLines(fileBytes))
        {
            lineNo++;
            TaktResourceGuard.EnsureExecutionStackEvery(lineNo);
            if (rows.Count >= maxRows)
            {
                throw new InvalidOperationException(
                    $"主表超过上限 {maxRows} 行，已中止以防内存溢出。");
            }

            var row = new TaktEcnHeaderRow { SourceLineNo = lineNo };

            Dictionary<string, string>? f = null;
            if (useTab)
            {
                if (!TryTabMap(lineBytes, TaktEcTxtLayout.HeaderFields, out f, out var tabError))
                {
                    row.ParseMessage = tabError;
                    rows.Add(row);
                    continue;
                }
            }
            else
            {
                if (lineBytes.Length < HeaderMinLen)
                {
                    row.ParseMessage =
                        $"主表行字节不足：实际 {lineBytes.Length}，至少需要 {HeaderMinLen}（到 {nameof(TaktSourceEcHeader.SourceRelatedDrawing)}）。";
                    rows.Add(row);
                    continue;
                }

                f = SliceMap(lineBytes, TaktEcTxtLayout.HeaderFields);
            }

            row.SourceEcCode = Truncate(f, nameof(TaktSourceEcHeader.SourceEcCode));
            row.SourceModel = string.IsNullOrWhiteSpace(Get(f, nameof(TaktSourceEcHeader.SourceModel)))
                ? "ALL"
                : Truncate(f, nameof(TaktSourceEcHeader.SourceModel));
            row.SourceTitle = Truncate(f, nameof(TaktSourceEcHeader.SourceTitle));
            row.SourceStatus = Truncate(f, nameof(TaktSourceEcHeader.SourceStatus));
            row.SourceIssueDate = ParseDateYyyymmdd(Get(f, nameof(TaktSourceEcHeader.SourceIssueDate)))
                                  ?? new DateTime(1900, 1, 1);
            row.SourceTcjOwner = NullIfEmpty(Truncate(f, nameof(TaktSourceEcHeader.SourceTcjOwner)));
            row.SourceTcjDependency = NullIfEmpty(Truncate(f, nameof(TaktSourceEcHeader.SourceTcjDependency)));
            row.SourceEcMeeting = NullIfEmpty(Truncate(f, nameof(TaktSourceEcHeader.SourceEcMeeting)));
            row.SourcePpCode = NullIfEmpty(Truncate(f, nameof(TaktSourceEcHeader.SourcePpCode)));
            row.SourceTechnicalNoticeCode = NullIfEmpty(Truncate(f, nameof(TaktSourceEcHeader.SourceTechnicalNoticeCode)));
            row.SourceImplementation = NullIfEmpty(Truncate(f, nameof(TaktSourceEcHeader.SourceImplementation)));
            row.SourceMainChangeReason = NullIfEmpty(Truncate(f, nameof(TaktSourceEcHeader.SourceMainChangeReason)));
            row.SourceSecondaryChangeReason = NullIfEmpty(Truncate(f, nameof(TaktSourceEcHeader.SourceSecondaryChangeReason)));
            row.SourceSafetyRegulation = NullIfEmpty(Truncate(f, nameof(TaktSourceEcHeader.SourceSafetyRegulation)));
            row.SourceProgressStatus = NullIfEmpty(Truncate(f, nameof(TaktSourceEcHeader.SourceProgressStatus)));
            row.SourceSerialNumberControl = NullIfEmpty(Truncate(f, nameof(TaktSourceEcHeader.SourceSerialNumberControl)));
            row.SourceCustomerApproval = NullIfEmpty(Truncate(f, nameof(TaktSourceEcHeader.SourceCustomerApproval)));
            row.SourceServiceManualRevision = NullIfEmpty(Truncate(f, nameof(TaktSourceEcHeader.SourceServiceManualRevision)));
            row.SourceUserManualRevision = NullIfEmpty(Truncate(f, nameof(TaktSourceEcHeader.SourceUserManualRevision)));
            row.SourcePromotionManualRevision = NullIfEmpty(Truncate(f, nameof(TaktSourceEcHeader.SourcePromotionManualRevision)));
            row.SourceStandardDocumentRevision = NullIfEmpty(Truncate(f, nameof(TaktSourceEcHeader.SourceStandardDocumentRevision)));
            row.SourceInformationRelease = NullIfEmpty(Truncate(f, nameof(TaktSourceEcHeader.SourceInformationRelease)));
            row.SourceCostChange = NullIfEmpty(Truncate(f, nameof(TaktSourceEcHeader.SourceCostChange)));
            row.SourceUnitCost = ParseDecimal(Get(f, nameof(TaktSourceEcHeader.SourceUnitCost))) ?? 0m;
            row.SourceToolingModificationCost = ParseDecimal(Get(f, nameof(TaktSourceEcHeader.SourceToolingModificationCost))) ?? 0m;
            row.SourceRelatedDrawing = NullIfEmpty(Truncate(f, nameof(TaktSourceEcHeader.SourceRelatedDrawing)));
            row.SourceEcContent = Get(f, nameof(TaktSourceEcHeader.SourceEcContent));
            if (string.IsNullOrWhiteSpace(row.SourceEcCode))
                row.ParseMessage = "设变号码为空，导入时跳过。";
            rows.Add(row);
        }

        return (rows, useTab);
    }

    /// <summary>
    /// 解析子表 ec-sub.txt：先整文件判定制表符模式；行数硬上限 + 周期栈预检。
    /// </summary>
    /// <param name="path">ec-sub.txt 全路径。</param>
    /// <returns>行列表与是否制表符模式。</returns>
    private (List<TaktEcnLineRow> Rows, bool UseTab) ParseLines(string path)
    {
        var fileBytes = ReadFileBytes(path);
        var useTab = FileContainsTab(fileBytes);
        var maxRows = _importOptions.MaxLineRows < 1 ? 1_000_000 : _importOptions.MaxLineRows;
        var rows = new List<TaktEcnLineRow>();
        var lineNo = 0;
        foreach (var lineBytes in SplitLines(fileBytes))
        {
            lineNo++;
            TaktResourceGuard.EnsureExecutionStackEvery(lineNo);
            if (rows.Count >= maxRows)
            {
                throw new InvalidOperationException(
                    $"子表超过上限 {maxRows} 行，已中止以防内存溢出。");
            }

            var row = new TaktEcnLineRow { SourceLineNo = lineNo };

            Dictionary<string, string>? f = null;
            if (useTab)
            {
                if (!TryTabMap(lineBytes, TaktEcTxtLayout.LineFields, out f, out var tabError))
                {
                    row.ParseMessage = tabError;
                    rows.Add(row);
                    continue;
                }
            }
            else
            {
                if (lineBytes.Length < TaktEcTxtLayout.LineTotalLen)
                {
                    row.ParseMessage =
                        $"子表行字节不足：实际 {lineBytes.Length}，需要 {TaktEcTxtLayout.LineTotalLen}。";
                    rows.Add(row);
                    continue;
                }

                f = SliceMap(lineBytes, TaktEcTxtLayout.LineFields);
            }

            row.SourceEcCode = Truncate(f, nameof(TaktSourceEcLine.SourceEcCode));
            row.SourceRootMaterialCode = TaktEcnMaterialCodeNormalizer.NormalizeRequired(
                Truncate(f, nameof(TaktSourceEcLine.SourceRootMaterialCode)));
            row.SourceParentMaterialCode = TaktEcnMaterialCodeNormalizer.NormalizeRequired(
                Truncate(f, nameof(TaktSourceEcLine.SourceParentMaterialCode)));
            row.SourceOldMaterialCode = TaktEcnMaterialCodeNormalizer.Normalize(
                Truncate(f, nameof(TaktSourceEcLine.SourceOldMaterialCode)));
            row.SourceOldMaterialDescription = NullIfEmpty(Truncate(f, nameof(TaktSourceEcLine.SourceOldMaterialDescription)));
            row.SourceOldUsageQuantity = ParseDecimal(Get(f, nameof(TaktSourceEcLine.SourceOldUsageQuantity)));
            row.SourceOldItemPosition = NullIfEmpty(Truncate(f, nameof(TaktSourceEcLine.SourceOldItemPosition)));
            row.SourceNewMaterialCode = TaktEcnMaterialCodeNormalizer.Normalize(
                Truncate(f, nameof(TaktSourceEcLine.SourceNewMaterialCode)));
            row.SourceNewMaterialDescription = NullIfEmpty(Truncate(f, nameof(TaktSourceEcLine.SourceNewMaterialDescription)));
            row.SourceNewUsageQuantity = ParseDecimal(Get(f, nameof(TaktSourceEcLine.SourceNewUsageQuantity)));
            row.SourceNewItemPosition = NullIfEmpty(Truncate(f, nameof(TaktSourceEcLine.SourceNewItemPosition)));
            row.SourceBomCode = NullIfEmpty(Truncate(f, nameof(TaktSourceEcLine.SourceBomCode)));
            row.SourceCompatibility = NullIfEmpty(Truncate(f, nameof(TaktSourceEcLine.SourceCompatibility)));
            row.Source2ndVendor = NullIfEmpty(Truncate(f, nameof(TaktSourceEcLine.Source2ndVendor)));
            row.SourceInstruction = NullIfEmpty(Truncate(f, nameof(TaktSourceEcLine.SourceInstruction)));
            row.SourceOldPartDisposition = NullIfEmpty(Truncate(f, nameof(TaktSourceEcLine.SourceOldPartDisposition)));
            row.SourceBomValidFrom = ParseDateYyyymmdd(Get(f, nameof(TaktSourceEcLine.SourceBomValidFrom)));
            if (string.IsNullOrWhiteSpace(row.SourceEcCode))
                row.ParseMessage = "设变号码为空，导入时跳过。";
            rows.Add(row);
        }

        return (rows, useTab);
    }

    /// <summary>
    /// 读取 TXT 文件字节：先按体积预留内存，再装入；不足则抛 OOM（预防硬崩溃）。
    /// </summary>
    /// <param name="path">文件路径。</param>
    /// <returns>文件全部字节。</returns>
    /// <exception cref="OutOfMemoryException">预检或读取时内存不足。</exception>
    private static byte[] ReadFileBytes(string path)
    {
        var length = new FileInfo(path).Length;
        TaktResourceGuard.EnsureExecutionStack();
        TaktResourceGuard.EnsureFreeMemoryForFile(length);
        try
        {
            return File.ReadAllBytes(path);
        }
        catch (OutOfMemoryException)
        {
            throw new OutOfMemoryException($"读取文件时内存不足：{Path.GetFileName(path)}");
        }
    }

    /// <summary>
    /// 整文件是否含制表符（0x09）；跳过 UTF-8 BOM 后扫描。
    /// </summary>
    private static bool FileContainsTab(byte[] fileBytes)
    {
        var start = SkipUtf8Bom(fileBytes);
        for (var i = start; i < fileBytes.Length; i++)
        {
            if (fileBytes[i] == (byte)'\t')
                return true;
        }

        return false;
    }

    /// <summary>
    /// 严格按制表符切列：列数必须等于 layout 字段数。
    /// </summary>
    private static bool TryTabMap(
        byte[] lineBytes,
        TaktFixedField[] fields,
        out Dictionary<string, string> map,
        out string error)
    {
        var line = FileEncoding.GetString(lineBytes);
        var parts = line.Split('\t');
        if (parts.Length != fields.Length)
        {
            map = new Dictionary<string, string>(StringComparer.Ordinal);
            error = $"制表符列数不符：实际 {parts.Length}，需要 {fields.Length}。";
            return false;
        }

        map = new Dictionary<string, string>(fields.Length, StringComparer.Ordinal);
        for (var i = 0; i < fields.Length; i++)
            map[fields[i].PropertyName] = CleanFieldValue(parts[i]);
        error = string.Empty;
        return true;
    }

    /// <summary>
    /// 列值清洗：去除尾部空格；仅当首字符/末字符为 <c>"</c> 时去掉（中间的 <c>"</c> 保留）。
    /// </summary>
    private static string CleanFieldValue(string value)
    {
        if (string.IsNullOrEmpty(value))
            return string.Empty;

        value = value.TrimEnd();

        if (value.Length > 0 && value[0] == '"')
            value = value[1..];

        if (value.Length > 0 && value[^1] == '"')
            value = value[..^1];

        return value.TrimEnd();
    }

    /// <summary>
    /// UTF-8 BOM 起始下标。
    /// </summary>
    private static int SkipUtf8Bom(byte[] bytes)
        => bytes.Length >= 3
           && bytes[0] == 0xEF
           && bytes[1] == 0xBB
           && bytes[2] == 0xBF
            ? 3
            : 0;

    /// <summary>
    /// 按 CR/LF 分行（跳过 UTF-8 BOM）。
    /// </summary>
    private static IEnumerable<byte[]> SplitLines(byte[] fileBytes)
    {
        var start = SkipUtf8Bom(fileBytes);
        for (var i = start; i < fileBytes.Length; i++)
        {
            if (fileBytes[i] != (byte)'\n' && fileBytes[i] != (byte)'\r')
                continue;

            var len = i - start;
            if (len > 0)
                yield return CopyRange(fileBytes, start, len);

            if (fileBytes[i] == (byte)'\r' && i + 1 < fileBytes.Length && fileBytes[i + 1] == (byte)'\n')
                i++;
            start = i + 1;
        }

        if (start < fileBytes.Length)
            yield return CopyRange(fileBytes, start, fileBytes.Length - start);
    }

    /// <summary>
    /// 复制字节区间。
    /// </summary>
    private static byte[] CopyRange(byte[] source, int start, int length)
    {
        var buffer = new byte[length];
        Buffer.BlockCopy(source, start, buffer, 0, length);
        return buffer;
    }

    /// <summary>
    /// 按 layout 将一行字节切分为属性名→文本映射（固定宽）。
    /// </summary>
    private static Dictionary<string, string> SliceMap(byte[] lineBytes, TaktFixedField[] fields)
    {
        var map = new Dictionary<string, string>(fields.Length, StringComparer.Ordinal);
        foreach (var field in fields)
            map[field.PropertyName] = SliceField(lineBytes, field);
        return map;
    }

    /// <summary>
    /// 按 layout 的 From/Len 截取字节并按 UTF-8（SAP 4110）解码，再清洗列值。
    /// </summary>
    private static string SliceField(byte[] lineBytes, TaktFixedField field)
    {
        var start = field.ZeroBasedStart;
        if (start >= lineBytes.Length)
            return string.Empty;

        var len = Math.Min(field.Len, lineBytes.Length - start);
        if (len <= 0)
            return string.Empty;

        return CleanFieldValue(FileEncoding.GetString(lineBytes, start, len));
    }

    /// <summary>
    /// 从映射取值；不存在返回空串。
    /// </summary>
    private static string Get(IReadOnlyDictionary<string, string> map, string propertyName)
        => map.TryGetValue(propertyName, out var value) ? value : string.Empty;

    /// <summary>
    /// 按 layout Len 截断字段文本。
    /// </summary>
    private static string Truncate(IReadOnlyDictionary<string, string> map, string propertyName)
    {
        var value = Get(map, propertyName);
        var field = TaktEcTxtLayout.HeaderFields
            .Concat(TaktEcTxtLayout.LineFields)
            .First(x => x.PropertyName == propertyName);
        return value.Length <= field.Len ? value : value[..field.Len];
    }

    /// <summary>
    /// 空白转 null。
    /// </summary>
    private static string? NullIfEmpty(string value)
        => string.IsNullOrWhiteSpace(value) ? null : value;

    /// <summary>
    /// 解析 yyyyMMdd 日期。
    /// </summary>
    private static DateTime? ParseDateYyyymmdd(string value)
    {
        value = value.Trim();
        if (string.IsNullOrWhiteSpace(value) || value.Length != 8)
            return null;
        return DateTime.TryParseExact(
            value,
            "yyyyMMdd",
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out var dt)
            ? dt.Date
            : null;
    }

    /// <summary>
    /// 解析十进制数值。
    /// </summary>
    private static decimal? ParseDecimal(string value)
    {
        value = value.Trim();
        if (string.IsNullOrWhiteSpace(value))
            return null;
        return decimal.TryParse(value, NumberStyles.Any, CultureInfo.InvariantCulture, out var d)
            ? d
            : null;
    }
}
