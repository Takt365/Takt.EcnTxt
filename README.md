# Takt.EcnTxt

内部工具：仅将固定长度 TXT（`ec.txt` / `ec-sub.txt`，SAP 4110 / UTF-8）上传到 MSSQL。

## 所需组件

依据 `Takt.Wpf.csproj`、`build\Ensure-MsvcTools.ps1`、`build.bat`、`publish.bat`、`package.bat`、`setup/Takt.EcnTxt.iss`（Inno Setup **7**）与 [微软 Unpackaged 部署说明](https://learn.microsoft.com/windows/apps/windows-app-sdk/deployment-architecture)。  
分三类：**开发机**、**打安装包的机器**、**安装包目标机**。

---

### C++ 相关（务必分清「生成工具」与「运行库」）

| 名称 | 用途 | 谁需要 | 判定 / 安装 |
|------|------|--------|-------------|
| **MSVC 生成工具**（C++ Build Tools） | 编译 WinUI XAML 时 `GetLatestMSVCVersion` 枚举 `VC\Tools\MSVC` | **仅开发机 / 打包机** | 目录存在且含版本号子目录，例如 `...\VC\Tools\MSVC\14.xx.xxxxx` |
| 工作负载 **VCTools** | Build Tools 上的 C++ 工具集 | 开发 / 打包 | 组件 ID：`Microsoft.VisualStudio.Workload.VCTools`（`Ensure-MsvcTools.ps1` 实际安装项） |
| 工作负载 **NativeDesktop** | 完整 VS 上的「使用 C++ 的桌面开发」 | 开发（可选） | 组件 ID：`Microsoft.VisualStudio.Workload.NativeDesktop`；与 VCTools 二选一即可 |
| **MSVC x64/x86 生成工具** | 具体编译器工具链 | 开发 / 打包 | 组件 ID：`Microsoft.VisualStudio.Component.VC.Tools.x86.x64`（含在上述工作负载中） |
| **Windows 10/11 SDK** | WinUI 目标平台 `10.0.26100` 等 | 开发 / 打包 | 随 C++ 工作负载「推荐」组件安装（脚本 `--includeRecommended`） |
| **Visual C++ 可再发行组件**（vc_redist） | 运行期 CRT（`vcruntime140.dll` 等） | **安装包目标机** | [最新受支持下载](https://learn.microsoft.com/cpp/windows/latest-supported-vc-redist)；Unpackaged 应用官方要求 |

**对照（验证结论）：**

- 只装 **VC++ 可再发行组件** → **不能**编译（没有 `VC\Tools\MSVC`）。
- 只装 **MSVC 生成工具** → 能编译；目标机还要有 **VC++ 可再发行组件**（或系统已带）。
- 本仓库检测生成工具的唯一硬条件：存在非空的 `VC\Tools\MSVC\*`（见 `Ensure-MsvcTools.ps1`）。

---

### 1. 开发机（编译 / 调试）

用于 `.\build.bat`、`.\startup.bat`、VS F5。

| 组件 | 是否必须 | 下载 / 说明 |
|------|----------|-------------|
| Windows 10 19041+ | 必须 | `TargetPlatformMinVersion=10.0.19041.0` |
| **.NET 10 SDK** | 必须 | https://dotnet.microsoft.com/download/dotnet/10.0 ；x64：https://aka.ms/dotnet/10.0/sdk/win-x64 |
| **C++：MSVC 生成工具**（上表） | 必须 | Build Tools：https://aka.ms/vs/17/release/vs_BuildTools.exe ，勾选 **「使用 C++ 的桌面开发 / MSVC 生成工具」**；或完整 VS 勾选同一工作负载 |
| Visual Studio IDE | 非必须 | 有 C++ 工作负载即可；无 IDE 用 Build Tools |
| NuGet（Windows App SDK 等） | 自动 | `dotnet restore` |
| 本机 MSSQL | **不需要** | 连连接串里的服务器即可 |

`.\build.bat` 自动安装：`.NET 10 SDK` + `Microsoft.VisualStudio.BuildTools`（`--add Microsoft.VisualStudio.Workload.VCTools --includeRecommended`）。

### 2. 发布与打安装包的机器（`.\publish.bat` → `.\package.bat`）

在「开发机」齐全基础上额外：

| 组件 | 是否必须 | 下载 / 说明 |
|------|----------|-------------|
| **Inno Setup 7** | 必须（仅 `package.bat`） | https://jrsoftware.org/isdl.php ；`winget install JRSoftware.InnoSetup.7` |

顺序：**先** `.\publish.bat` 产出 `artifacts\publish\`，**再** `.\package.bat` 生成 Setup（`package.bat` 内部也会先调用 `publish.bat`）。  
产物：`artifacts\setup\Takt.EcnTxt-Setup-*.exe`（内含 win-x86 / win-x64 / win-arm64）。

### 3. 安装包目标机（最终用户）

只装 Setup 时本机环境。发布：`--self-contained` + `WindowsAppSDKSelfContained=true` + Unpackaged。

| 组件 | 是否必须 | 说明 |
|------|----------|------|
| Windows 10 **19041+** | 必须 | `MinVersion=10.0.19041` |
| 管理员权限（首次安装） | 必须 | `PrivilegesRequired=admin` |
| x86 / x64 / ARM64 | 必须 | Setup 只解压本机架构 |
| **C++：Visual C++ 可再发行组件（x86/x64/ARM64 与本机一致）** | **必须**（系统未自带时） | [官方下载](https://learn.microsoft.com/cpp/windows/latest-supported-vc-redist)；微软对 **Unpackaged** 应用的运行要求 |
| .NET 运行时 | 不需要单独装 | 自包含已打进包 |
| Windows App SDK 运行时 | 不需要单独装 | `WindowsAppSDKSelfContained=true` |
| MSVC **生成工具** / VS / SDK / Inno | **不需要** | 只给开发/打包用 |
| 本机 MSSQL | **不需要** | 客户端连远程库 |

### 明确不需要（对照）

| 场景 | 不需要 |
|------|--------|
| 开发编译 | 用 VC++ **运行库**代替 MSVC **生成工具**；本机装 MSSQL |
| 开发 / 打包 | 启用 MSIX |
| 最终用户 | .NET Runtime、WASDK Runtime、MSVC 生成工具、VS、Inno、本机 MSSQL |

## 技术栈

- .NET 10 / **Takt.Wpf**（WinUI 3 + Windows App SDK 2.7，Unpackaged）
- 目标：`net10.0-windows10.0.26100.0`
- UI 对照：[WinUI Gallery](https://github.com/microsoft/WinUI-Gallery)
- 分层：`Takt.Models` → `Takt.Infrastructure` → `Takt.Services` → `Takt.Wpf`
- SqlSugar / Serilog / CommunityToolkit.Mvvm / Microsoft.Extensions.DependencyInjection

## 解决方案结构

```
Takt.EcnTxt.slnx
src/
├── Takt.Models
├── Takt.Infrastructure
├── Takt.Services
└── Takt.Wpf            # 启动项目（WinUI 3）
```

依赖方向：`Wpf → Services → Infrastructure → Models`

## 使用

1. 复制 `src/Takt.Wpf/appsettings.example.json` 为 `appsettings.json`，填入本地连接串（`appsettings.json` 不入库）。
2. 补齐上方「开发 / 编译」组件后：

```bat
.\build.bat
.\startup.bat
.\publish.bat
.\package.bat
```

| 脚本 | 作用 |
|------|------|
| `build.bat` | 缺组件则安装（.NET 10 SDK、MSVC Build Tools），再编译 |
| `startup.bat` | `dotnet watch --project src/Takt.Wpf run` |
| `publish.bat` | 自包含发布 win-x86 / win-x64 / win-arm64 → `artifacts\publish\` |
| `package.bat` | 先调用 `publish.bat`，再用 **Inno Setup 7** 生成 `artifacts\setup\Takt.EcnTxt-Setup-*.exe` |

## 配置

| 节点 | 说明 |
|------|------|
| `ConnectionStrings:Default` | MSSQL 连接串（见 `appsettings.example.json`，真实值只写本地 `appsettings.json`） |
| `Database:InitDb` | `true` 建库建表 |
| `Import:DefaultDirectory` | 默认 TXT 目录 |
