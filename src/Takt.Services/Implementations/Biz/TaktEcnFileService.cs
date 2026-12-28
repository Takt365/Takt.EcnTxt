// ========================================
// 项目名称：节拍·Takt.EcnTxt
// 命名空间：Takt.Services.Implementations.Biz
// 文件名称：TaktEcnFileService.cs
// 创建时间：2026-12-14
// 创建人：Takt365(Cursor AI)
// 功能描述：按制表符或固定长度 layout 解析 ec.txt / ec-sub.txt。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Globalization;
using System.Reflection;
using System.Text;
using SqlSugar;
using Takt.Models.Common;
using Takt.Models.Dtos.Auth;
using Takt.Models.Dtos.Biz;
using Takt.Models.Entities;
using Takt.Models.Entities.Auth;
using Takt.Models.Entities.Biz;
using Takt.Models.Constants;
using Takt.Models.Options;
using Takt.Models.Security;
using Takt.Services.Interfaces.Auth;
using Takt.Services.Interfaces.Biz;
using Takt.Models.Helpers;

namespace Takt.Services.Implementations.Biz;

/// <summary>
/// 解析 ec.txt / ec-sub.txt。
/// </summary>
/// <remarks>
/// 先流式检测是否含制表符：有则全程严格按 Tab 列顺序映射；无则全程严格按
/// <see cref="TaktEcTxtLayout"/> 固定宽截取。编码为 SAP 4110（UTF-8）。
/// 读取前校验路径落在所选目录内，并按 <see cref="TaktImportOptions.MaxFileBytes"/> 拒绝过大文件。
/// 解析按行读取，不再把整文件装入字节数组。
/// </remarks>
public sealed class TaktEcnFileService : ITaktEcnFileService
{
    private readonly TaktImportOptions _importOptions;

    /// <summary>
    /// 构造函数。
    /// </summary>
    /// <param name="importOptions">
    /// 导入安全上限。
    /// </param>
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
    /// <param name="directoryPath">
    /// 含 TXT 的目录路径。
    /// </param>
    /// <returns>
    /// 预览结果（含解析模式、主表/子表行与错误列表）。
    /// </returns>
    public TaktEcnPreviewDto LoadPreview(string directoryPath)
    {
        TaktResourceGuard.EnsureExecutionStack();
        var result = new TaktEcnPreviewDto { DirectoryPath = directoryPath };
        if (TaktStringHelper.IsNullOrWhiteSpace(directoryPath))
        {
            result.Errors.Add("ui.text.directorydoesnotexist.message");
            return result;
        }

        string root;
        try
        {
            root = Takt.Models.Security.TaktPathGuard.RequireLocalPath(directoryPath);
        }
        catch (Exception)
        {
            result.Errors.Add("ui.text.thedirectorypathisillegal.message");
            return result;
        }

        if (!Directory.Exists(root))
        {
            result.Errors.Add("ui.text.directorydoesnotexist.message");
            return result;
        }

        result.DirectoryPath = root;
        var ecPath = FindFileUnderRoot(root, "ec.txt");
        var ecSubPath = FindFileUnderRoot(root, "ec-sub.txt");
        if (ecPath is null) result.Errors.Add("ui.text.ectxtnotfound.message");
        if (ecSubPath is null) result.Errors.Add("ui.text.ecsubtxtnotfound.message");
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
                    TaktUiRuntime.Fill(
                        "ui.text.thetotalsizeofthetwofilesistoolargeeclen3a99df.message",
                        ("ecLen + ecSubLen:N0", (ecLen + ecSubLen).ToString("N0")),
                        ("totalMax:N0", totalMax.ToString("N0"))));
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
        => useTab ? "ui.text.presstab.message" : "ui.text.accordingtofixedwidthlayout.message";

    /// <summary>
    /// 在目录顶层按文件名查找（忽略大小写），返回规范化全路径。
    /// </summary>
    /// <param name="rootFullPath">
    /// 已规范化的目录全路径。
    /// </param>
    /// <param name="fileName">
    /// 目标文件名。
    /// </param>
    /// <returns>
    /// 文件全路径；未找到为 null。
    /// </returns>
    private static string? FindFileUnderRoot(string rootFullPath, string fileName)
    {
        var hit = Directory.EnumerateFiles(rootFullPath, "*", SearchOption.TopDirectoryOnly)
            .FirstOrDefault(x => string.Equals(Path.GetFileName(x), fileName, StringComparison.OrdinalIgnoreCase));
        return hit is null ? null : Takt.Models.Security.TaktPathGuard.RequireLocalPath(hit);
    }

    /// <summary>
    /// 确认文件全路径落在根目录之下，禁止路径穿越。
    /// </summary>
    /// <param name="rootFullPath">
    /// 根目录全路径。
    /// </param>
    /// <param name="fileFullPath">
    /// 文件全路径。
    /// </param>
    private static void EnsureFileWithinRoot(string rootFullPath, string fileFullPath)
    {
        var root = rootFullPath.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar)
                   + Path.DirectorySeparatorChar;
        if (!fileFullPath.StartsWith(root, StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException(TaktUiRuntime.Fill(
                "ui.text.thefileisnotintheselecteddirectorypathgea775da.message",
                ("Path.GetFileName(fileFullPath)", Path.GetFileName(fileFullPath))));
    }

    /// <summary>
    /// 读取前校验文件大小，避免一次性装入过大 TXT 导致 OOM。
    /// </summary>
    /// <param name="path">
    /// 文件路径。
    /// </param>
    /// <param name="maxBytes">
    /// 允许的最大字节数。
    /// </param>
    /// <returns>
    /// 文件字节长度。
    /// </returns>
    private static long EnsureReadableSize(string path, long maxBytes)
    {
        if (maxBytes <= 0)
            throw new InvalidOperationException("ui.text.importmaxfilebytesconfigurationisinvalid.invalid");

        var length = new FileInfo(path).Length;
        if (length > maxBytes)
        {
            throw new InvalidOperationException(TaktUiRuntime.Fill(
                "ui.text.filetoolargelengthn0bytesupperlimitmaxbyb703e0.message",
                ("length:N0", length.ToString("N0")),
                ("maxBytes:N0", maxBytes.ToString("N0")),
                ("Path.GetFileName(path)", Path.GetFileName(path))));
        }

        return length;
    }

    /// <summary>
    /// 解析主表 ec.txt：先整文件判定制表符模式；行数硬上限 + 周期栈预检。
    /// </summary>
    /// <param name="path">
    /// ec.txt 全路径。
    /// </param>
    /// <returns>
    /// 行列表与是否制表符模式。
    /// </returns>
    private (List<TaktEcnHeaderPreviewDto> Rows, bool UseTab) ParseHeaders(string path)
    {
        var useTab = ContainsTab(path);
        var maxRows = _importOptions.MaxHeaderRows < 1 ? 100 : _importOptions.MaxHeaderRows;
        var rows = new List<TaktEcnHeaderPreviewDto>();
        var lineNo = 0;
        foreach (var lineBytes in ReadLines(path))
        {
            lineNo++;
            TaktResourceGuard.EnsureExecutionStackEvery(lineNo);
            if (rows.Count >= maxRows)
            {
                throw new InvalidOperationException(TaktUiRuntime.Fill(
                    "ui.text.maintableexceedslimitmaxrowsrowsabortedt49d3ec.message",
                    ("maxRows", maxRows.ToString())));
            }

            var row = new TaktEcnHeaderPreviewDto { SourceLineNo = lineNo };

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
                    row.ParseMessage = TaktUiRuntime.Fill(
                        "ui.text.notenoughmaintablerowbytesactuallinebyte9af038.message",
                        ("lineBytes.Length", lineBytes.Length.ToString()),
                        ("HeaderMinLen", HeaderMinLen.ToString()),
                        ("nameof(TaktSourceEcHeader.SourceRelatedDrawing)", nameof(TaktSourceEcHeader.SourceRelatedDrawing)));
                    rows.Add(row);
                    continue;
                }

                f = SliceMap(lineBytes, TaktEcTxtLayout.HeaderFields);
            }

            row.SourceEcCode = Truncate(f, nameof(TaktSourceEcHeader.SourceEcCode));
            row.SourceModel = TaktStringHelper.IsNullOrWhiteSpace(Get(f, nameof(TaktSourceEcHeader.SourceModel)))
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
            ReplaceDisallowedSqlFields(row);
            if (TaktStringHelper.IsNullOrWhiteSpace(row.SourceEcCode))
                row.ParseMessage = "ui.text.setthevariablenumbertoemptyandskipitduringimport.message";
            else
                MarkUnsafeSqlFields(row);
            rows.Add(row);
        }

        return (rows, useTab);
    }

    /// <summary>
    /// 解析子表 ec-sub.txt：先整文件判定制表符模式；行数硬上限 + 周期栈预检。
    /// </summary>
    /// <param name="path">
    /// ec-sub.txt 全路径。
    /// </param>
    /// <returns>
    /// 行列表与是否制表符模式。
    /// </returns>
    private (List<TaktEcnLinePreviewDto> Rows, bool UseTab) ParseLines(string path)
    {
        var useTab = ContainsTab(path);
        var maxRows = _importOptions.MaxLineRows < 1 ? 1_000_000 : _importOptions.MaxLineRows;
        var rows = new List<TaktEcnLinePreviewDto>();
        var lineNo = 0;
        foreach (var lineBytes in ReadLines(path))
        {
            lineNo++;
            TaktResourceGuard.EnsureExecutionStackEvery(lineNo);
            if (rows.Count >= maxRows)
            {
                throw new InvalidOperationException(TaktUiRuntime.Fill(
                    "ui.text.subtableexceedslimitmaxrowsrowsandaborte9f5bc4.message",
                    ("maxRows", maxRows.ToString())));
            }

            var row = new TaktEcnLinePreviewDto { SourceLineNo = lineNo };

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
                    row.ParseMessage = TaktUiRuntime.Fill(
                        "ui.text.insufficientbytesforsubtablerowlinebytes55b331.message",
                        ("lineBytes.Length", lineBytes.Length.ToString()),
                        ("TaktEcTxtLayout.LineTotalLen", TaktEcTxtLayout.LineTotalLen.ToString()));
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
            ReplaceDisallowedSqlFields(row);
            if (TaktStringHelper.IsNullOrWhiteSpace(row.SourceEcCode))
                row.ParseMessage = "ui.text.setthevariablenumbertoemptyandskipitduringimport.message";
            else
                MarkUnsafeSqlFields(row);
            rows.Add(row);
        }

        return (rows, useTab);
    }

    /// <summary>
    /// 把预览行里不允许的数据库语句片段换成允许字符。
    /// </summary>
    /// <param name="row">
    /// 主表或子表预览行。
    /// </param>
    /// <remarks>
    /// --> 换成 ->，其余 -- 收成 -。替换后预览和导入使用同一份文本。
    /// </remarks>
    private static void ReplaceDisallowedSqlFields(object row)
    {
        foreach (var prop in row.GetType().GetProperties(BindingFlags.Instance | BindingFlags.Public))
        {
            if (prop.PropertyType != typeof(string) || !prop.CanRead || !prop.CanWrite || prop.Name is "ParseMessage")
                continue;
            var value = (string?)prop.GetValue(row);
            if (value is null)
                continue;
            var replaced = TaktInputGuard.StripWrappingQuotes(TaktSqlGuard.ReplaceDisallowedFragments(value));
            if (!string.Equals(replaced, value, StringComparison.Ordinal))
                prop.SetValue(row, replaced);
        }
    }

    /// <summary>
    /// 预览阶段检查字符串字段是否含不允许的数据库语句片段。
    /// </summary>
    /// <param name="row">
    /// 主表或子表预览行。
    /// </param>
    /// <remarks>
    /// 命中后写入 ParseMessage，预览错误列表会带上命中字符、编码和上下文。
    /// </remarks>
    private static void MarkUnsafeSqlFields(object row)
    {
        var entityType = row is TaktEcnLinePreviewDto
            ? typeof(TaktSourceEcLine)
            : typeof(TaktSourceEcHeader);
        foreach (var prop in row.GetType().GetProperties(BindingFlags.Instance | BindingFlags.Public))
        {
            if (prop.PropertyType != typeof(string) || prop.Name is "ParseMessage")
                continue;
            var value = (string?)prop.GetValue(row);
            var fieldName = BuildPreviewFieldName(entityType, prop.Name);
            if (!TaktSqlGuard.TryDescribeInjection(value, fieldName, out var message))
                continue;

            var parseMessage = row.GetType().GetProperty("ParseMessage");
            parseMessage?.SetValue(row, message);
            return;
        }
    }

    /// <summary>
    /// 预览错误里使用的字段名。
    /// </summary>
    /// <param name="entityType">
    /// 对应实体类型。
    /// </param>
    /// <param name="propertyName">
    /// 预览属性名。
    /// </param>
    /// <returns>
    /// 有列说明时写成「设变内容（SourceEcContent）」，否则只用属性名。
    /// </returns>
    private static string BuildPreviewFieldName(Type entityType, string propertyName)
    {
        var entityProp = entityType.GetProperty(propertyName);
        var column = entityProp?.GetCustomAttribute<SugarColumn>();
        if (string.IsNullOrWhiteSpace(column?.ColumnDescription))
            return propertyName;
        return column.ColumnDescription.Trim() + "（" + propertyName + "）";
    }

    /// <summary>
    /// 打开 TXT 只读流。
    /// </summary>
    /// <param name="path">
    /// 文件路径。
    /// </param>
    /// <returns>
    /// 顺序读取流。
    /// </returns>
    private static FileStream OpenRead(string path)
        => new(path, FileMode.Open, FileAccess.Read, FileShare.Read, 64 * 1024, FileOptions.SequentialScan);

    /// <summary>
    /// 跳过 UTF-8 BOM；没有 BOM 时回到文件开头。
    /// </summary>
    /// <param name="stream">
    /// 文件流。
    /// </param>
    private static void SkipUtf8Bom(FileStream stream)
    {
        var bom = new byte[3];
        var read = stream.Read(bom, 0, 3);
        if (read == 3 && bom[0] == 0xEF && bom[1] == 0xBB && bom[2] == 0xBF)
            return;

        stream.Position = 0;
    }

    /// <summary>
    /// 整文件是否含制表符（0x09）；跳过 UTF-8 BOM 后扫描。
    /// </summary>
    /// <param name="path">
    /// 文件路径。
    /// </param>
    /// <returns>
    /// 含制表符时为 true。
    /// </returns>
    private static bool ContainsTab(string path)
    {
        using var stream = OpenRead(path);
        SkipUtf8Bom(stream);
        var buffer = new byte[64 * 1024];
        int read;
        while ((read = stream.Read(buffer, 0, buffer.Length)) > 0)
        {
            for (var i = 0; i < read; i++)
            {
                if (buffer[i] == (byte)'\t')
                    return true;
            }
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
            error = TaktUiRuntime.Fill(
                "ui.text.tabcolumnnumbermismatchactualpartslength0eee83.message",
                ("parts.Length", parts.Length.ToString()),
                ("fields.Length", fields.Length.ToString()));
            return false;
        }

        map = new Dictionary<string, string>(fields.Length, StringComparer.Ordinal);
        for (var i = 0; i < fields.Length; i++)
            map[fields[i].PropertyName] = CleanFieldValue(parts[i]);
        error = string.Empty;
        return true;
    }

    /// <summary>
    /// 列值清洗：去掉首尾空白，并把首尾 <c>"</c> 替换成空。
    /// </summary>
    /// <param name="value">
    /// 原始列值。
    /// </param>
    /// <returns>
    /// 去掉首尾空白和首尾引号后的文本。中间的 <c>"</c> 保留。
    /// </returns>
    private static string CleanFieldValue(string value)
    {
        if (TaktStringHelper.IsNullOrEmpty(value))
            return string.Empty;

        return TaktInputGuard.StripWrappingQuotes(value);
    }

    /// <summary>
    /// 按 CR/LF 流式分行（跳过 UTF-8 BOM）。
    /// </summary>
    /// <param name="path">
    /// 文件路径。
    /// </param>
    /// <returns>
    /// 每一行的字节；空行不返回。
    /// </returns>
    private static IEnumerable<byte[]> ReadLines(string path)
    {
        var length = new FileInfo(path).Length;
        TaktResourceGuard.EnsureExecutionStack();
        TaktResourceGuard.EnsureFreeMemoryForFile(length, overheadFactor: 2);
        using var stream = OpenRead(path);
        SkipUtf8Bom(stream);
        var buffer = new byte[64 * 1024];
        var line = new List<byte>(256);
        int read;
        var pendingCr = false;
        while ((read = stream.Read(buffer, 0, buffer.Length)) > 0)
        {
            for (var i = 0; i < read; i++)
            {
                var value = buffer[i];
                if (pendingCr)
                {
                    pendingCr = false;
                    if (value == (byte)'\n')
                        continue;
                }

                if (value == (byte)'\r')
                {
                    pendingCr = true;
                    if (line.Count > 0)
                    {
                        yield return line.ToArray();
                        line.Clear();
                    }

                    continue;
                }

                if (value == (byte)'\n')
                {
                    if (line.Count > 0)
                    {
                        yield return line.ToArray();
                        line.Clear();
                    }

                    continue;
                }

                line.Add(value);
            }
        }

        if (line.Count > 0)
            yield return line.ToArray();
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
        => TaktStringHelper.IsNullOrWhiteSpace(value) ? null : value;

    /// <summary>
    /// 解析 yyyyMMdd 日期。
    /// </summary>
    private static DateTime? ParseDateYyyymmdd(string value)
    {
        value = value.Trim();
        if (TaktStringHelper.IsNullOrWhiteSpace(value) || value.Length != 8)
            return null;
        return TaktDateHelper.TryParse(
            value,
            TaktDateHelper.CompactDatePattern,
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
        if (TaktStringHelper.IsNullOrWhiteSpace(value))
            return null;
        return decimal.TryParse(value, NumberStyles.Any, CultureInfo.InvariantCulture, out var d)
            ? d
            : null;
    }
}
