using System.Diagnostics;
using System.Text.Encodings.Web;
using System.Text.Json;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Media;
using Serilog;
using Takt.Services.Interfaces;
using Takt.Wpf.Helpers;
using Takt.Wpf.Services;
using Takt.Wpf.ViewModels;

namespace Takt.Wpf.Views;

public sealed partial class TaktMainWindow : Window
{
    private const double PaneOpenWidth = 240;
    private const double PaneCompactWidth = 72;

    private static readonly JsonSerializerOptions ExitLogJsonOptions = new()
    {
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    private OverlappedPresenterState? _lastPresenterState;
    private bool _isCentering;
    private readonly TaktLoginViewModel _loginViewModel;
    private readonly ITaktOperLogService _operLogService;
    private readonly Stopwatch _sessionWatch = Stopwatch.StartNew();
    private TaktHostInfoWindow? _userInfo;
    private bool _themeSwitchSyncing;
    private bool _paneOpen = true;
    private bool _exitLogged;
    private string _exitMethod = "Close";

    public TaktMainViewModel ViewModel { get; }

    public TaktMainWindow(
        TaktMainViewModel viewModel,
        ITaktDialogService dialogs,
        TaktLoginViewModel loginViewModel,
        ITaktOperLogService operLogService)
    {
        ViewModel = viewModel;
        _loginViewModel = loginViewModel;
        _operLogService = operLogService;
        InitializeComponent();
        TaktThemeHelper.Register(this);
        Title = TaktBrand.ProductName;
        AppTitleText.Text = TaktBrand.ProductName;
        ToolTipService.SetToolTip(
            UserNavButton,
            string.IsNullOrWhiteSpace(loginViewModel.UserDisplayName)
                ? "当前登录用户与本机信息"
                : loginViewModel.UserDisplayName);
        ExtendsContentIntoTitleBar = true;
        SetTitleBar(AppTitleBar);
        SyncThemeSwitch();
        SyncPaneColumn();
        RootNav.Expanding += OnNavExpanding;
        TaktThemeHelper.ThemeChanged += OnThemeChanged;
        AppWindow.SetIcon("Assets/takt-txt.ico");
        AppWindow.SetPresenter(AppWindowPresenterKind.Overlapped);

        if (TaktDocsScreenshotMode.Enabled)
        {
            SystemBackdrop = null;
            if (Content is Panel rootPanel)
                rootPanel.Background = new SolidColorBrush(Microsoft.UI.Colors.White);
        }

        TaktWindowPlacementHelper.CenterOnWorkArea(
            AppWindow,
            TaktDocsScreenshotMode.Enabled ? 0.62 : 0.9);
        if (AppWindow.Presenter is OverlappedPresenter startup)
        {
            _lastPresenterState = startup.State;
            if (!TaktDocsScreenshotMode.Enabled)
            {
                startup.Maximize();
                _lastPresenterState = OverlappedPresenterState.Maximized;
            }
        }

        AppWindow.Changed += OnAppWindowChanged;

        ImportView.DataContext = ViewModel.Import;
        QueryView.DataContext = ViewModel.Query;
        DirsView.Attach(ViewModel.Import);
        SystemView.Attach(ViewModel.Import);
        dialogs.Attach(this);
        ShowPage("Import");

        Closed += (_, _) =>
        {
            EnsureExitLogged(_exitMethod);
            TaktThemeHelper.ThemeChanged -= OnThemeChanged;
            TaktWindowCloseHelper.TryClose(_userInfo);
            _userInfo = null;
        };
    }

    private void OnExitClick(object sender, RoutedEventArgs e)
    {
        _exitMethod = "Exit";
        EnsureExitLogged("Exit");
        Close();
    }

    private void EnsureExitLogged(string operMethod)
    {
        if (_exitLogged)
            return;
        _exitLogged = true;

        string? connectionString = null;
        var initDb = true;
        string maskedConnection = string.Empty;
        try
        {
            connectionString = ViewModel.Import.Connection.BuildConnectionString();
            initDb = ViewModel.Import.Connection.InitDb;
            maskedConnection = ViewModel.Import.Connection.MaskedConnectionString();
        }
        catch (Exception ex)
        {
            Log.Debug(ex, "退出操作日志：获取连接信息失败");
        }

        var requestParam = JsonSerializer.Serialize(new
        {
            source = operMethod,
            userDisplayName = _loginViewModel.UserDisplayName,
            machineName = _loginViewModel.MachineName,
            hostName = _loginViewModel.HostName,
            localIpv4Addresses = _loginViewModel.LocalIpv4Addresses,
            systemInfo = _loginViewModel.SystemInfo,
            osLanguage = _loginViewModel.OsLanguage,
            cpuName = _loginViewModel.CpuName,
            cpuId = _loginViewModel.CpuId,
            architecture = _loginViewModel.Architecture,
            frameworkDescription = _loginViewModel.FrameworkDescription,
            capturedAt = _loginViewModel.CapturedAtText,
            connection = maskedConnection
        }, ExitLogJsonOptions);

        _operLogService.Write(
            "exit",
            operMethod,
            requestParam,
            """{"outcome":"success","message":"退出程序"}""",
            string.Empty,
            success: true,
            (int)_sessionWatch.ElapsedMilliseconds,
            connectionString,
            initDb);
    }

    private void OnPaneToggleClick(object sender, RoutedEventArgs e)
    {
        _paneOpen = !_paneOpen;
        SyncPaneColumn();
    }

    private void SyncPaneColumn()
    {
        // 不关 IsPaneOpen：左栏 NavigationView 合上会丢图标；改为缩窄 OpenPaneLength
        var width = _paneOpen ? PaneOpenWidth : PaneCompactWidth;
        PaneColumn.Width = new GridLength(width);
        TitlePaneSpacer.Width = new GridLength(width);
        RootNav.IsPaneOpen = true;
        RootNav.OpenPaneLength = width;
        RootNav.CompactPaneLength = PaneCompactWidth;
        PaneToggleButton.HorizontalContentAlignment = _paneOpen
            ? HorizontalAlignment.Left
            : HorizontalAlignment.Center;
        PaneToggleButton.Padding = _paneOpen
            ? new Thickness(12, 0, 0, 0)
            : new Thickness(0);
        UserNavButton.HorizontalContentAlignment = _paneOpen
            ? HorizontalAlignment.Left
            : HorizontalAlignment.Center;
        UserNavButton.Padding = _paneOpen
            ? new Thickness(12, 10, 0, 10)
            : new Thickness(0, 10, 0, 10);
        if (!_paneOpen)
            HelpNavItem.IsExpanded = false;
    }

    private void OnNavExpanding(NavigationView sender, NavigationViewItemExpandingEventArgs args)
    {
        if (_paneOpen || !ReferenceEquals(args.ExpandingItemContainer, HelpNavItem))
            return;

        // 合栏宽度不够内联展开，改为右侧弹出下级菜单
        DispatcherQueue.TryEnqueue(() =>
        {
            HelpNavItem.IsExpanded = false;
            ShowHelpSubmenuFlyout();
        });
    }

    private Flyout? _helpSubmenuFlyout;

    private void ShowHelpSubmenuFlyout()
    {
        // 合栏时下级同样只显示图标按钮（文案进 Tooltip）
        var panel = new StackPanel { Spacing = 4 };
        panel.Children.Add(CreateHelpIconButton("查看文档", "\uE8A5", TaktHelpHelper.TagView));
        panel.Children.Add(CreateHelpIconButton("查看许可", "\uE8D7", TaktHelpHelper.TagLicense));
        panel.Children.Add(CreateHelpIconButton("关于程序", "\uE946", TaktHelpHelper.TagAbout));

        _helpSubmenuFlyout = new Flyout
        {
            Content = panel,
            Placement = FlyoutPlacementMode.RightEdgeAlignedTop
        };
        _helpSubmenuFlyout.ShowAt(HelpNavItem);
    }

    private Button CreateHelpIconButton(string tip, string glyph, string tag)
    {
        var button = new Button
        {
            Tag = tag,
            Content = new FontIcon { Glyph = glyph, FontSize = 16 },
            Padding = new Thickness(10),
            MinWidth = 40,
            MinHeight = 40,
            HorizontalAlignment = HorizontalAlignment.Stretch
        };
        if (Application.Current?.Resources.TryGetValue("SubtleButtonStyle", out var styleObj) == true
            && styleObj is Style style)
            button.Style = style;
        ToolTipService.SetToolTip(button, tip);
        button.Click += OnHelpFlyoutItemClick;
        return button;
    }

    private async void OnHelpFlyoutItemClick(object sender, RoutedEventArgs e)
    {
        if (sender is not Button { Tag: string tag })
            return;

        _helpSubmenuFlyout?.Hide();
        _helpSubmenuFlyout = null;

        RestoreCurrentPageSelection();
        var root = Content?.XamlRoot;
        if (root is null)
            return;

        await TaktHelpHelper.HandleMenuTagAsync(
            tag,
            root,
            this,
            error => ViewModel.Import.ShowDirectoryMessage(error));
    }

    private void OnUserFooterClick(object sender, RoutedEventArgs e)
    {
        RestoreCurrentPageSelection();
        ShowUserInfo();
    }

    private void OnThemeChanged(ElementTheme _) => SyncThemeSwitch();

    private void SyncThemeSwitch()
    {
        _themeSwitchSyncing = true;
        ThemeSwitch.IsOn = TaktThemeHelper.Current == ElementTheme.Dark;
        ThemeSwitch.OnContent = null;
        ThemeSwitch.OffContent = null;
        _themeSwitchSyncing = false;
        ToolTipService.SetToolTip(ThemeSwitch, ThemeSwitch.IsOn ? "当前：暗黑" : "当前：明亮");
        AppTitleText.Foreground = TaktThemeHelper.GetTextPrimaryBrush();
    }

    private void OnThemeSwitchToggled(object sender, RoutedEventArgs e)
    {
        if (_themeSwitchSyncing)
            return;
        TaktThemeHelper.SetTheme(ThemeSwitch.IsOn ? ElementTheme.Dark : ElementTheme.Light);
    }

    private async void OnNavigationItemInvoked(NavigationView sender, NavigationViewItemInvokedEventArgs args)
    {
        if (args.InvokedItemContainer is not NavigationViewItem { Tag: string tag })
            return;

        if (tag is TaktHelpHelper.TagView or TaktHelpHelper.TagLicense or TaktHelpHelper.TagAbout)
        {
            RestoreCurrentPageSelection();
            var root = Content?.XamlRoot;
            if (root is null)
                return;

            await TaktHelpHelper.HandleMenuTagAsync(
                tag,
                root,
                this,
                error => ViewModel.Import.ShowDirectoryMessage(error));
            return;
        }

        ShowPage(tag);
    }

    private void ShowUserInfo()
    {
        if (_userInfo is null)
        {
            _userInfo = new TaktHostInfoWindow(_loginViewModel);
            _userInfo.Closed += (_, _) => _userInfo = null;
        }

        TaktWindowPlacementHelper.ShowAboveOwner(_userInfo, this);
    }

    private void ShowPage(string tag)
    {
        HelpNavItem.IsExpanded = false;
        ImportView.Visibility = tag == "Import" ? Visibility.Visible : Visibility.Collapsed;
        QueryView.Visibility = tag == "Query" ? Visibility.Visible : Visibility.Collapsed;
        DirsView.Visibility = tag == "Dirs" ? Visibility.Visible : Visibility.Collapsed;
        SystemView.Visibility = tag == "System" ? Visibility.Visible : Visibility.Collapsed;
    }

    private void RestoreCurrentPageSelection()
    {
        if (ImportView.Visibility == Visibility.Visible)
            RootNav.SelectedItem = ImportNavItem;
        else if (QueryView.Visibility == Visibility.Visible)
            RootNav.SelectedItem = QueryNavItem;
        else if (DirsView.Visibility == Visibility.Visible)
            RootNav.SelectedItem = DirsNavItem;
        else if (SystemView.Visibility == Visibility.Visible)
            RootNav.SelectedItem = SystemNavItem;
        else
            RootNav.SelectedItem = ImportNavItem;
    }

    private void OnAppWindowChanged(AppWindow sender, AppWindowChangedEventArgs args)
    {
        if (sender.Presenter is not OverlappedPresenter presenter)
            return;

        var state = presenter.State;
        var leftMaximized = _lastPresenterState == OverlappedPresenterState.Maximized
                            && state == OverlappedPresenterState.Restored;
        _lastPresenterState = state;
        if (!leftMaximized || _isCentering)
            return;

        DispatcherQueue.TryEnqueue(DispatcherQueuePriority.Normal, () =>
        {
            if (_isCentering)
                return;
            if (AppWindow.Presenter is not OverlappedPresenter current
                || current.State != OverlappedPresenterState.Restored)
                return;

            _isCentering = true;
            try
            {
                TaktWindowPlacementHelper.CenterOnWorkArea(AppWindow, 0.9);
            }
            finally
            {
                _isCentering = false;
            }
        });
    }
}
