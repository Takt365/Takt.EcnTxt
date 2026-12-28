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
| Windows 10.0.17763 或更高 | 必须 | `TargetPlatformMinVersion=10.0.17763.0` |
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
| **MSVC ARM64 生成工具** | 必须（打包 ARM） | `Microsoft.VisualStudio.Component.VC.Tools.ARM64`；`publish.bat` 会检查 |

顺序：**先** `.\publish.bat` 产出 `artifacts\publish\{tfm}\{rid}`，**再** `.\package.bat` 生成 Setup（`package.bat` 内部也会先调用 `publish.bat`）。  
产物：`artifacts\setup\Takt.EcnTxt-*-win-x86_64.exe` 与 `Takt.EcnTxt-*-win-arm64.exe`。支持 .NET 8 及以上。

### 3. 安装包目标机（最终用户）

目标安装版本：Windows 10.0.17763 或更高。安装程序先核对该机器已安装的 OS、架构、.NET Desktop Runtime 8.0 或更高、Visual C++ 可再发行组件；不匹配时提示当前版本、需要版本，以及如何安装和升级。

只装 Setup 时本机环境。发布：`--self-contained` + `WindowsAppSDKSelfContained=true` + Unpackaged。

| 组件 | 是否必须 | 说明 |
|------|----------|------|
| Windows 10.0.17763 或更高 | 必须 | 安装程序先核对该机器已安装版本；不匹配时提示当前版本、需要版本和升级方法 |
| 管理员权限（首次安装） | 必须 | `PrivilegesRequired=admin` |
| x86_64 / ARM64 | 必须 | 按安装包架构安装 |
| **C++：Visual C++ 可再发行组件（x86_64/ARM64 与本机一致）** | **必须**（系统未自带时） | [官方下载](https://learn.microsoft.com/cpp/windows/latest-supported-vc-redist)；微软对 **Unpackaged** 应用的运行要求 |
| .NET Desktop Runtime 8.0 或更高 | 必须 | 安装程序核对本机已安装版本；不匹配时提示安装与架构一致的 .NET 8 Desktop Runtime 或更高版本 |
| Windows App SDK 运行时 | 不需要单独装 | `WindowsAppSDKSelfContained=true` |
| MSVC **生成工具** / VS / SDK / Inno | **不需要** | 只给开发/打包用 |
| 本机 MSSQL | **不需要** | 客户端连远程库 |

### 明确不需要（对照）

| 场景 | 不需要 |
|------|--------|
| 开发编译 | 用 VC++ **运行库**代替 MSVC **生成工具**；本机装 MSSQL |
| 开发 / 打包 | 是否启用 MSIX |
| 最终用户 | WASDK Runtime、MSVC 生成工具、VS、Inno、本机 MSSQL |

## 技术栈

- .NET 8 / 9 / 10 / **Takt.Wpf**（WinUI 3 + Windows App SDK 2.7，Unpackaged）
- 目标：`net8.0-windows10.0.26100.0`、`net9.0-windows10.0.26100.0`、`net10.0-windows10.0.26100.0`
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
    └── Docs
        ├── Images/{语言}/     # README 与手册共用截图
        └── Guides/{语言}/index.html # 应用内手册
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
| `publish.bat` | 自包含发布 .NET 8/9/10 × win-x86 / win-x64 / win-arm64 → `artifacts\publish\{tfm}\{rid}` |
| `package.bat` | 先调用 `publish.bat`，再用 **Inno Setup 7** 打出 `-win-x86_64` 与 `-win-arm64` 两个安装包 |

## 配置

| 节点 | 说明 |
|------|------|
| `ConnectionStrings:Default` | MSSQL 连接串（见 `appsettings.example.json`，真实值只写本地 `appsettings.json`） |
| `Database:InitDb` | `true` 建库建表 |
| `Import:DefaultDirectory` | 默认 TXT 目录 |

## 截图

应用内手册按当前语言加载 `src/Takt.Wpf/Docs/Guides/{语言}/index.html`。截图只放在 `src/Takt.Wpf/Docs/Images/{语言}/`，手册与 README 共用这一份。其余语言目录内容相同、界面语言不同。

<p align="center">
  <img src="src/Takt.Wpf/Assets/takt-txt.png" alt="设变数据" width="96" />
</p>

<p align="center">
  <img src="src/Takt.Wpf/Docs/Images/zh-CN/login.png" alt="登录窗口" width="640" />
</p>

<p align="center">
  <img src="src/Takt.Wpf/Docs/Images/zh-CN/main.png" alt="主界面" width="860" />
</p>

<p align="center">
  <img src="src/Takt.Wpf/Docs/Images/zh-CN/dirs.png" alt="工作目录" width="860" />
</p>

<p align="center">
  <img src="src/Takt.Wpf/Docs/Images/zh-CN/system.png" alt="系统信息" width="860" />
</p>

<p align="center">
  <img src="src/Takt.Wpf/Docs/Images/zh-CN/import.png" alt="TXT 导入" width="860" />
</p>

<p align="center">
  <img src="src/Takt.Wpf/Docs/Images/zh-CN/query.png" alt="设变查询" width="860" />
</p>

<p align="center">
  <img src="src/Takt.Wpf/Docs/Images/zh-CN/perm.png" alt="身份认证" width="860" />
</p>

<p align="center">
  <img src="src/Takt.Wpf/Docs/Images/zh-CN/language.png" alt="本地化" width="860" />
</p>

<p align="center">
  <img src="src/Takt.Wpf/Docs/Images/zh-CN/help.png" alt="查看文档" width="860" />
</p>

<p align="center">
  <img src="src/Takt.Wpf/Docs/Images/zh-CN/license.png" alt="查看许可" width="860" />
</p>

<p align="center">
  <img src="src/Takt.Wpf/Docs/Images/zh-CN/about.png" alt="关于" width="860" />
</p>

| 文件 | 说明 |
|------|------|
| `src/Takt.Wpf/Assets/takt-txt.png` | 产品图标 |
| `src/Takt.Wpf/Docs/Images/{语言}/login.png` | 登录窗口 |
| `src/Takt.Wpf/Docs/Images/{语言}/main.png` | 主界面 |
| `src/Takt.Wpf/Docs/Images/{语言}/dirs.png` | 工作目录 |
| `src/Takt.Wpf/Docs/Images/{语言}/system.png` | 系统信息 |
| `src/Takt.Wpf/Docs/Images/{语言}/import.png` | TXT 导入 |
| `src/Takt.Wpf/Docs/Images/{语言}/query.png` | 设变查询 |
| `src/Takt.Wpf/Docs/Images/{语言}/perm.png` | 身份认证 |
| `src/Takt.Wpf/Docs/Images/{语言}/language.png` | 本地化 |
| `src/Takt.Wpf/Docs/Images/{语言}/help.png` | 查看文档 |
| `src/Takt.Wpf/Docs/Images/{语言}/license.png` | 查看许可 |
| `src/Takt.Wpf/Docs/Images/{语言}/about.png` | 关于 |

语言目录：`zh-CN`、`en-US`、`ja-JP`、`zh-HK`。

更新截图，保存到 `src\Takt.Wpf\Docs\Images\{语言}`，并同步到输出目录 `Docs\Images`：

```powershell
.\tools\Capture-DocsScreenshots.ps1
```
