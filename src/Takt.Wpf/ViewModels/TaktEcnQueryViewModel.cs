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

using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Takt.Infrastructure.Repositories;
using Takt.Models.Dtos;
using Takt.Models.Entities;
using Takt.Wpf.Services;

namespace Takt.Wpf.ViewModels;

/// <summary>
/// 设变查询 ViewModel。
/// </summary>
public partial class TaktEcnQueryViewModel : ObservableObject
{
    private readonly TaktEcnRepository _repository;
    private readonly ITaktAppStatusService _appStatus;
    private readonly ITaktDialogService _dialogs;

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
    public partial bool IsBusy { get; set; }

    /// <summary>
    /// 选中主表行。
    /// </summary>
    [ObservableProperty]
    public partial TaktEcnOrder? SelectedOrder { get; set; }

    /// <summary>
    /// 主表结果。
    /// </summary>
    public ObservableCollection<TaktEcnOrder> Orders { get; } = [];

    /// <summary>
    /// 子表结果。
    /// </summary>
    public ObservableCollection<TaktSourceEcLine> Lines { get; } = [];

    /// <summary>
    /// 构造函数。
    /// </summary>
    public TaktEcnQueryViewModel(
        TaktDbConnectionViewModel connection,
        TaktEcnRepository repository,
        ITaktAppStatusService appStatus,
        ITaktDialogService dialogs)
    {
        Connection = connection;
        _repository = repository;
        _appStatus = appStatus;
        _dialogs = dialogs;
    }

    partial void OnSourceEcCodeChanged(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return;
        SetStatus("设变号关键字", "设变号关键字：" + value);
    }

    private void SetStatus(string status, string? detail = null)
    {
        var full = string.IsNullOrWhiteSpace(detail) ? status : detail;
        StatusText = full;
        _appStatus.Set(status, full);
    }

    partial void OnSelectedOrderChanged(TaktEcnOrder? value)
        => _ = LoadLinesForOrderAsync(value);

    /// <summary>
    /// 按选中主表加载子表。
    /// </summary>
    /// <param name="order">主表行；空则清空子表。</param>
    private async Task LoadLinesForOrderAsync(TaktEcnOrder? order)
    {
        Lines.Clear();
        if (order is null || order.Id <= 0)
            return;

        try
        {
            var connectionString = Connection.BuildConnectionString();
            var rows = _repository.QueryLines(
                connectionString,
                order.Id,
                order.SourceEcCode);
            foreach (var row in rows)
                Lines.Add(row);
            SetStatus(
                "子表已加载",
                $"主表选中 {order.SourceEcCode}，子表 {rows.Count} 行。");
        }
        catch (Exception ex)
        {
            await _dialogs.ShowErrorAsync("加载子表失败", ex.Message);
            SetStatus("加载子表失败", "加载子表失败：" + ex.Message);
        }
    }

    private bool CanSearch() => !IsBusy;

    /// <summary>
    /// 查询主表。
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanSearch))]
    private async Task SearchAsync()
    {
        string connectionString;
        try
        {
            connectionString = Connection.BuildConnectionString();
        }
        catch (Exception ex)
        {
            await _dialogs.ShowErrorAsync("连接失败", ex.Message);
            return;
        }

        try
        {
            IsBusy = true;
            var keyword = string.IsNullOrWhiteSpace(SourceEcCode) ? "(全部)" : SourceEcCode;
            SetStatus("正在查询", "正在查询设变号：" + keyword);
            Orders.Clear();
            Lines.Clear();
            SelectedOrder = null;

            var headers = _repository.QueryHeaders(
                connectionString,
                SourceEcCode);
            foreach (var h in headers)
            {
                Orders.Add(new TaktEcnOrder
                {
                    Id = h.Id,
                    SourceEcCode = h.SourceEcCode,
                    SourceModel = h.SourceModel,
                    SourceTitle = h.SourceTitle,
                    SourceStatus = h.SourceStatus,
                    SourceIssueDate = h.SourceIssueDate
                });
            }

            if (Orders.Count > 0)
            {
                SelectedOrder = Orders[0];
            }
            else
            {
                SetStatus("查询完成", "查询完成：主表 0 行。");
            }
        }
        catch (Exception ex)
        {
            await _dialogs.ShowErrorAsync("查询失败", ex.Message);
            SetStatus("查询失败", "查询失败：" + ex.Message);
        }
        finally
        {
            IsBusy = false;
        }
    }
}