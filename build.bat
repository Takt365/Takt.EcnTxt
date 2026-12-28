@echo off
setlocal EnableExtensions
cd /d "%~dp0"

set "CONFIG=Debug"
if /I "%~1"=="Release" set "CONFIG=Release"

echo [Takt] === 安装/补齐编译组件，然后编译 (%CONFIG%) ===
echo [Takt] 会检查并安装缺失项：.NET 10 SDK、MSVC 生成工具（Build Tools）

echo.
echo [Takt] --- 组件 1/2：.NET SDK ---
powershell.exe -NoProfile -ExecutionPolicy Bypass -File "%~dp0build\Ensure-DotNetSdk.ps1"
if errorlevel 1 exit /b 1
set "PATH=%ProgramFiles%\dotnet;%PATH%"

echo.
echo [Takt] --- 组件 2/2：MSVC 生成工具 ---
powershell.exe -NoProfile -ExecutionPolicy Bypass -File "%~dp0build\Ensure-MsvcTools.ps1"
if errorlevel 1 exit /b 1

echo.
echo [Takt] --- 开始编译 ---
dotnet restore "Takt.EcnTxt.slnx"
if errorlevel 1 exit /b 1
dotnet build "Takt.EcnTxt.slnx" -c %CONFIG% --no-restore
if errorlevel 1 (
  echo [Takt] 编译失败。
  exit /b 1
)

echo [Takt] 编译成功。
exit /b 0
