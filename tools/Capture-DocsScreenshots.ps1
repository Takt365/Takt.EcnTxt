# 以文档截图模式启动程序（界面敏感字段已是 ***），再抓取 login/main。
$ErrorActionPreference = "Stop"
$root = Split-Path $PSScriptRoot -Parent
$capture = Join-Path $PSScriptRoot "Capture-Window.ps1"
if (-not (Test-Path $capture)) {
    throw "Missing Capture-Window.ps1"
}

$exeDir = Join-Path $root "src\Takt.Wpf\bin\Debug\net10.0-windows10.0.26100.0\win-x64"
$images = Join-Path $root "docs\images"
$mainTitle = "设变导入"
$exe = Join-Path $exeDir "Takt.Wpf.exe"
if (-not (Test-Path $exe)) {
    throw "Executable not found: $exe"
}

New-Item -ItemType Directory -Force -Path $images | Out-Null
Get-Process -Name "Takt.Wpf" -ErrorAction SilentlyContinue | Stop-Process -Force
Start-Sleep -Seconds 1

$env:TAKT_DOCS_SCREENSHOT = "1"
$p = Start-Process -FilePath $exe -WorkingDirectory $exeDir -PassThru -ArgumentList "--docs-screenshot"
Start-Sleep -Seconds 5

& powershell -NoProfile -ExecutionPolicy Bypass -File $capture `
    -ProcessName "Takt.Wpf" `
    -ProcessId $p.Id `
    -OutputPath (Join-Path $images "login.png") `
    -WindowTitleContains "登录 — 设变导入"

Add-Type -AssemblyName UIAutomationClient
Add-Type -AssemblyName UIAutomationTypes
$proc = Get-Process -Id $p.Id -ErrorAction Stop
$deadline = (Get-Date).AddSeconds(15)
while ($proc.MainWindowHandle -eq [IntPtr]::Zero -and (Get-Date) -lt $deadline) {
    Start-Sleep -Milliseconds 400
    $proc.Refresh()
}
if ($proc.MainWindowHandle -eq [IntPtr]::Zero) {
    throw "EcnTxt login window handle not ready."
}

$rootEl = [System.Windows.Automation.AutomationElement]::FromHandle($proc.MainWindowHandle)
$btnCond = New-Object System.Windows.Automation.PropertyCondition(
    [System.Windows.Automation.AutomationElement]::ControlTypeProperty,
    [System.Windows.Automation.ControlType]::Button)
$buttons = $rootEl.FindAll([System.Windows.Automation.TreeScope]::Descendants, $btnCond)
$content = @()
foreach ($b in $buttons) {
    if ($b.Current.ClassName -eq "Button" -and [string]::IsNullOrEmpty($b.Current.AutomationId)) {
        $r = $b.Current.BoundingRectangle
        if (-not [double]::IsInfinity($r.X) -and $r.Width -gt 50) { $content += $b }
    }
}
if ($content.Count -eq 0) {
    throw "Login button not found."
}
($content | Sort-Object { $_.Current.BoundingRectangle.X } | Select-Object -Last 1).
    GetCurrentPattern([System.Windows.Automation.InvokePattern]::Pattern).Invoke()

# 等主窗与样例行出现（文档模式会填充脱敏预览行）
$readyDeadline = (Get-Date).AddSeconds(25)
$mainReady = $false
while ((Get-Date) -lt $readyDeadline) {
    $proc.Refresh()
    if ($proc.MainWindowHandle -ne [IntPtr]::Zero) {
        try {
            $mainEl = [System.Windows.Automation.AutomationElement]::FromHandle($proc.MainWindowHandle)
            $navHit = $mainEl.FindFirst(
                [System.Windows.Automation.TreeScope]::Descendants,
                (New-Object System.Windows.Automation.PropertyCondition(
                    [System.Windows.Automation.AutomationElement]::NameProperty,
                    "TXT 导入")))
            $sampleHit = $mainEl.FindFirst(
                [System.Windows.Automation.TreeScope]::Descendants,
                (New-Object System.Windows.Automation.PropertyCondition(
                    [System.Windows.Automation.AutomationElement]::NameProperty,
                    "EC******01")))
            if ($null -ne $navHit -and $null -ne $sampleHit) {
                $mainReady = $true
                break
            }
            if ($null -ne $navHit) {
                # 导航已就绪；样例可能只在 DataGrid 单元格、Name 不可见，再等一轮后放行
                $mainReady = $true
            }
        } catch {
            # 句柄切换中
        }
    }
    Start-Sleep -Milliseconds 500
}
if (-not $mainReady) {
    throw "Main window UI (TXT 导入) not ready."
}

# 展开「系统帮助」，让文档截图带出子菜单
try {
    $proc.Refresh()
    $mainEl = [System.Windows.Automation.AutomationElement]::FromHandle($proc.MainWindowHandle)
    $helpItem = $mainEl.FindFirst(
        [System.Windows.Automation.TreeScope]::Descendants,
        (New-Object System.Windows.Automation.PropertyCondition(
            [System.Windows.Automation.AutomationElement]::NameProperty,
            "系统帮助")))
    if ($null -ne $helpItem) {
        $expand = $null
        try {
            $expand = $helpItem.GetCurrentPattern([System.Windows.Automation.ExpandCollapsePattern]::Pattern)
        } catch { }
        if ($null -ne $expand -and $expand.Current.ExpandCollapseState -ne [System.Windows.Automation.ExpandCollapseState]::Expanded) {
            $expand.Expand()
            Start-Sleep -Milliseconds 600
        }
    }
} catch {
    Write-Warning "Expand 系统帮助 failed: $($_.Exception.Message)"
}

Start-Sleep -Seconds 1

& powershell -NoProfile -ExecutionPolicy Bypass -File $capture `
    -ProcessName "Takt.Wpf" `
    -ProcessId $p.Id `
    -OutputPath (Join-Path $images "main.png") `
    -WindowTitleContains $mainTitle

Stop-Process -Id $p.Id -Force -ErrorAction SilentlyContinue
Remove-Item Env:TAKT_DOCS_SCREENSHOT -ErrorAction SilentlyContinue
Write-Output "Done: $images"
