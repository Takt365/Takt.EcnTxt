// ========================================
// 项目名称：节拍·Takt.EcnTxt
// 命名空间：Takt.Wpf.ViewModels
// 文件名称：TaktEcnQueryViewModel.cs
// 创建时间：2026-12-15
// 创建人：Takt365(Cursor AI)
// 功能描述：设变查询页 ViewModel。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Helpers;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Takt.Models.Common;
using Takt.Models.Constants;
using Takt.Models;
using Takt.Models.Dtos.Auth;
using Takt.Models.Dtos.Biz;
using Takt.Services.Interfaces.Auth;
using Takt.Services.Interfaces.Biz;
using Takt.Wpf.Services;
using Takt.Wpf.Controls;
using Takt.Wpf.Localization;

namespace Takt.Wpf.ViewModels;

/// <summary>
/// 设变查询 ViewModel。
/// </summary>
public partial class TaktEcnQueryViewModel : ObservableObject
{
    private readonly ITaktSourceEcHeaderService _headers;
    private readonly ITaktSourceEcLineService _lines;
    private readonly ITaktAppStatusService _appStatus;
    private readonly ITaktDialogService _dialogs;
    private readonly ITaktRbacService _rbac;

    /// <summary>
    /// 共享数据库连接。
    /// </summary>
    public TaktDbConnectionViewModel Connection { get; }

    /// <summary>
    /// 设变号码关键字。
    /// </summary>
    [ObservableProperty]
    public partial string SourceEcCode { get; set; } = string.Empty;

    /// <summary>
    /// 状态。
    /// </summary>
    [ObservableProperty]
    public partial string StatusText { get; set; } = string.Empty;

    /// <summary>
    /// 忙碌。
    /// </summary>
    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SearchCommand))]
    [NotifyCanExecuteChangedFor(nameof(ResetSearchCommand))]
    [NotifyCanExecuteChangedFor(nameof(ReloadSearchCommand))]
    public partial bool IsBusy { get; set; }

    /// <summary>
    /// 选中主表行。
    /// </summary>
    [ObservableProperty]
    public partial TaktEcnOrderDto? SelectedOrder { get; set; }

    /// <summary>
    /// 主表结果。
    /// </summary>
    public TaktPagedSource<TaktEcnOrderDto> Orders { get; } = new();

    /// <summary>
    /// 子表结果。
    /// </summary>
    public TaktPagedSource<TaktSourceEcLineDto> Lines { get; } = new();

    /// <summary>
    /// 构造函数。
    /// </summary>
    public TaktEcnQueryViewModel(
        TaktDbConnectionViewModel connection,
        ITaktSourceEcHeaderService headers,
        ITaktSourceEcLineService lines,
        ITaktAppStatusService appStatus,
        ITaktDialogService dialogs,
        ITaktRbacService rbac)
    {
        Connection = connection;
        _headers = headers;
        _lines = lines;
        _appStatus = appStatus;
        _dialogs = dialogs;
        _rbac = rbac;
    }

    partial void OnSourceEcCodeChanged(string value)
    {
        if (TaktStringHelper.IsNullOrWhiteSpace(value))
            return;
        SetStatus("ui.text.setthesignchangekeyword.message", "ui.text.assumethesignchangingkeyword.message" + value);
    }

    private void SetStatus(string status, string? detail = null)
    {
        var full = TaktStringHelper.IsNullOrWhiteSpace(detail) ? status : detail;
        StatusText = full;
        _appStatus.Set(status, full);
    }

    /// <summary>
    /// 操作列查看子表。
    /// </summary>
    public bool CanShowLines()
    {
        if (_rbac.TryDemand(TaktPermCodes.ActionQueryLines, out var deny))
            return true;
        SetStatus("ui.text.insufficientpermissions.message", deny);
        return false;
    }

    partial void OnSelectedOrderChanged(TaktEcnOrderDto? value)
        => _ = LoadLinesForOrderAsync(value);

    /// <summary>
    /// 按选中主表加载子表。
    /// </summary>
    /// <param name="order">
    /// 主表行；空则清空子表。
    /// </param>
    private async Task LoadLinesForOrderAsync(TaktEcnOrderDto? order)
    {
        Lines.Clear();
        if (order is null || order.Id <= 0)
            return;
        if (!_rbac.TryDemand(TaktPermCodes.ActionQueryLines, out var denyLines))
        {
            SetStatus("ui.text.insufficientpermissions.message", denyLines);
            return;
        }

        try
        {
            var rows = (await _lines.GetSourceEcLineListAsync(new TaktSourceEcLineQueryDto { SourceEcHeaderId = order.Id, PageIndex = 1, PageSize = 0 })).Items;
            if (rows.Count == 0 && !TaktStringHelper.IsNullOrWhiteSpace(order.SourceEcCode))
                rows = (await _lines.GetSourceEcLineListAsync(new TaktSourceEcLineQueryDto { SourceEcCode = order.SourceEcCode, PageIndex = 1, PageSize = 0 })).Items;
            Lines.SetItems(rows);
            SetStatus(
                "ui.text.subtableloaded.message",
                TaktLocalizer.Fill(
                    "ui.text.ordersourceeccodeisselectedinthemaintabled7720.message",
                    ("order.SourceEcCode", order.SourceEcCode),
                    ("rows.Count", rows.Count.ToString())));
        }
        catch (Exception ex)
        {
            await _dialogs.ShowErrorAsync("ui.text.failedtoloadsubtable.error", ex.Message);
            SetStatus("ui.text.failedtoloadsubtable.error", "ui.text.failedtoloadsubtable2.error" + ex.Message);
        }
    }

    /// <summary>
    /// 是否允许查询。
    /// </summary>
    /// <returns>
    /// 具备查询权限时为 true。
    /// </returns>
    private bool CanQuery() => _rbac.Has(TaktPermCodes.ActionQuerySearch);

    /// <summary>
    /// 是否允许重置。
    /// </summary>
    /// <returns>
    /// 具备重置权限时为 true。
    /// </returns>
    private bool CanReset() => _rbac.Has(TaktPermCodes.ActionQueryReset);

    /// <summary>
    /// 是否允许刷新。
    /// </summary>
    /// <returns>
    /// 具备刷新权限时为 true。
    /// </returns>
    private bool CanReload() => _rbac.Has(TaktPermCodes.ActionQueryReload);

    /// <summary>
    /// 查询主表。
    /// </summary>
    /// <remarks>
    /// 查询前把设变号转成半角；仓储按大写比较，大小写不同也能命中。
    /// </remarks>
    [RelayCommand(CanExecute = nameof(CanQuery))]
    private async Task SearchAsync()
    {
        if (!_rbac.TryDemand(TaktPermCodes.ActionQuerySearch, out var denySearch))
        {
            await _dialogs.ShowErrorAsync("ui.text.insufficientpermissions.message", denySearch);
            return;
        }

        await SearchCoreAsync();
    }

    /// <summary>
    /// 查询主表，不校验查询按钮权限。
    /// </summary>
    /// <remarks>
    /// 重置与刷新已各自校验对应按钮权限后调用本方法。
    /// </remarks>
    /// <returns>
    /// 查询任务。
    /// </returns>
    private async Task SearchCoreAsync()
    {
        try
        {
            IsBusy = true;
            var normalized = TaktKeyword.Fold(SourceEcCode);
            if (!string.Equals(SourceEcCode, normalized, StringComparison.Ordinal))
                SourceEcCode = normalized;
            var keyword = TaktStringHelper.IsNullOrWhiteSpace(SourceEcCode) ? "ui.text.all.message" : SourceEcCode;
            SetStatus("ui.text.querying.status", "ui.text.queryingthedevicenumber.status" + keyword);
            Orders.Clear();
            Lines.Clear();
            SelectedOrder = null;

            var headers = (await _headers.GetSourceEcHeaderListAsync(new TaktSourceEcHeaderQueryDto { SourceEcCode = SourceEcCode, PageIndex = 1, PageSize = 200 })).Items;
            var orders = new List<TaktEcnOrderDto>(headers.Count);
            foreach (var h in headers)
            {
                orders.Add(new TaktEcnOrderDto
                {
                    Id = h.Id,
                    SourceEcCode = h.SourceEcCode,
                    SourceModel = h.SourceModel,
                    SourceTitle = h.SourceTitle,
                    SourceStatus = h.SourceStatus,
                    SourceIssueDate = h.SourceIssueDate
                });
            }

            Orders.SetItems(orders);
            if (Orders.Count > 0)
            {
                SelectedOrder = Orders.AllItems[0];
            }
            else
            {
                SetStatus("ui.text.querycompleted.success", "ui.text.querycompletedrowsinmaintable.success");
            }
        }
        catch (Exception ex)
        {
            await _dialogs.ShowErrorAsync("ui.text.queryfailed.error", ex.Message);
            SetStatus("ui.text.queryfailed.error", "ui.text.queryfailed2.error" + ex.Message);
        }
        finally
        {
            IsBusy = false;
        }
    }

    /// <summary>
    /// 清空设变号并重新查询。
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanReset))]
    private async Task ResetSearchAsync()
    {
        if (!_rbac.TryDemand(TaktPermCodes.ActionQueryReset, out var denyReset))
        {
            await _dialogs.ShowErrorAsync("ui.text.insufficientpermissions.message", denyReset);
            return;
        }

        SourceEcCode = string.Empty;
        await SearchCoreAsync();
    }

    /// <summary>
    /// 刷新设变查询。
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanReload))]
    private async Task ReloadSearchAsync()
    {
        if (!_rbac.TryDemand(TaktPermCodes.ActionQueryReload, out var denyReload))
        {
            await _dialogs.ShowErrorAsync("ui.text.insufficientpermissions.message", denyReload);
            return;
        }

        await SearchCoreAsync();
    }
}

