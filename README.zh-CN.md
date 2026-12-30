# 设变数据

[English](README.md) · [简体中文](README.zh-CN.md) · [繁體中文](README.zh-HK.md) · [日本語](README.ja-JP.md)

<p align="center">
  <img src="src/Takt.Ec/Assets/takt-txt.png" alt="设变数据" width="96" />
</p>

<p align="center"><strong>算节拍 · 调平衡 · 稳产线</strong></p>

读取定长 `ec.txt` 与 `ec-sub.txt`（SAP 4110 / UTF-8），导入业务表，需要时可同步到设变数据库。

Windows 10.0.17763 或更高 · WinUI 3 · 自包含发布

> [!NOTE]
> 工程 **Takt.EcnTxt** · 版本 **0.1.0.0** · 开发者 **Takt365**。
> 把 `appsettings.example.json` 复制为 `appsettings.json` 并填写本地连接串。不要提交 `appsettings.json`。

<p align="center">
  <img src="src/Takt.Ec/Docs/Images/zh-CN/main.png" alt="主界面" width="860" />
</p>

<p align="center"><em>主界面。左侧：主页、系统设置、TXT 导入、设变查询、身份认证、本地化、系统日志、系统帮助。</em></p>

[要点](#要点) ·
[安装](#安装) ·
[首次运行](#首次运行) ·
[日常使用](#日常使用) ·
[处理流程](#处理流程) ·
[配置](#配置) ·
[所需组件](#所需组件) ·
[工程结构](#工程结构) ·
[开发](#开发) ·
[帮助](#帮助) ·
[截图](#截图) ·
[许可](#许可)

---

## 要点

### 先预览，再导入
确认导入目录后预览主表和子表，再导入业务表。需要时可同步到设变数据库。

### 源文件保留
导入成功后，程序把带时间戳的文件**复制**到 `BackFile`。源文件留在导入目录，便于再次预览或导入。

### 按设变号查询
可按设变号及其他条件查询已导入数据，并支持导出。

---

## 安装

1. 运行 `Takt.EcnTxt-{版本}-win-x86_64.exe` 或 `Takt.EcnTxt-{版本}-win-arm64.exe`。也可以解压 `artifacts\publish\{tfm}\win-x86`、`win-x64` 或 `win-arm64` 后运行 `Takt.Ec.exe`。
2. 确认安装目录已有带本地连接串的 `appsettings.json`。

安装程序先核对本机 OS、架构、.NET Desktop Runtime 8.0 或更高、Visual C++ 可再发行组件。不匹配时提示当前版本、需要版本，以及如何安装和升级。

首次安装需要管理员权限。请安装与本机架构一致的安装包。

---

## 首次运行

<p align="center">
  <img src="src/Takt.Ec/Docs/Images/zh-CN/login.png" alt="登录窗口" width="640" />
</p>

<p align="center"><em>登录窗：当前域用户，取消 / 登录。</em></p>

1. 启动程序，用当前域用户登录。
2. 进入主界面。
3. 打开「系统设置 → 工作目录」，确认放置 `ec.txt`、`ec-sub.txt` 的导入目录。备份目录为该目录下的 `BackFile`。

---

## 日常使用

| 页面 | 作用 |
|---|---|
| 主页 | 常用任务入口。 |
| 系统设置 | 分页：工作目录、系统参数、密码管理。工作目录切换导入目录，备份目录随之变为该目录下的 `BackFile`。系统参数显示当前数据库环境。 |
| TXT 导入 | 预览 `ec.txt` / `ec-sub.txt`，再导入业务表。需要时可同步到设变数据库。 |
| 设变查询 | 按设变号及其他条件查询已导入数据，支持导出。 |
| 系统帮助 | 分页：文档、许可、关于、系统信息。 |

---

## 处理流程

1. 确认导入目录后「预览」。
2. 核对主表和子表后「导入」写入业务表。
3. 需要时「同步到设变数据库」。

导入成功后，源文件会**复制**到备份目录。文件名形如：

- `yyyyMMddHHmm_manual_ec.txt`
- `yyyyMMddHHmm_manual_ec-sub.txt`

同名已存在时自动追加 `_序号`。源文件保留在导入目录。

---

## 配置

| 节点 | 用途 |
|---|---|
| `ConnectionStrings:Default` | MSSQL 连接串。见 `appsettings.example.json`。真实值只写本地 `appsettings.json`。 |
| `Database:InitDb` | `true` 建库建表。 |
| `Import:DefaultDirectory` | 默认 TXT 目录。 |

版本与版权以根目录 `Directory.Build.props` 为准。

---

## 所需组件

请分清**生成工具**与**运行库**。只装 Visual C++ 可再发行组件不能编译。只装 MSVC 生成工具可以编译；目标机仍需要 Visual C++ 可再发行组件。

### 开发机

用于 `.\build.bat`、`.\startup.bat`、Visual Studio F5。

| 组件 | 是否必须 | 说明 |
|---|---|---|
| Windows 10.0.17763 或更高 | 必须 | `TargetPlatformMinVersion=10.0.17763.0` |
| .NET 10 SDK | 必须 | https://dotnet.microsoft.com/download/dotnet/10.0 |
| MSVC 生成工具 | 必须 | Build Tools：https://aka.ms/vs/17/release/vs_BuildTools.exe 。勾选「使用 C++ 的桌面开发 / MSVC 生成工具」。 |
| Visual Studio IDE | 可选 | 有 C++ 工作负载即可。无 IDE 时用 Build Tools。 |
| 本机 MSSQL | 不需要 | 连连接串里的服务器即可。 |

`.\build.bat` 会安装缺失的 .NET 10 SDK 与 MSVC Build Tools。

### 打包机

在开发机齐全的基础上额外需要：

| 组件 | 是否必须 | 说明 |
|---|---|---|
| Inno Setup 7 | 必须（仅 `package.bat`） | https://jrsoftware.org/isdl.php · `winget install JRSoftware.InnoSetup.7` |
| MSVC ARM64 生成工具 | 必须（打包 ARM） | `Microsoft.VisualStudio.Component.VC.Tools.ARM64`。`publish.bat` 会检查。 |

### 最终用户机

发布使用 `--self-contained` + `WindowsAppSDKSelfContained=true` + Unpackaged。

| 组件 | 是否必须 | 说明 |
|---|---|---|
| Windows 10.0.17763 或更高 | 必须 | 安装程序先核对已安装版本。 |
| 匹配架构 | 必须 | 安装与本机架构一致的安装包。 |
| Visual C++ 可再发行组件 | 系统未自带时必须 | [最新受支持下载](https://learn.microsoft.com/cpp/windows/latest-supported-vc-redist) |
| .NET Desktop Runtime 8.0 或更高 | 必须 | 不匹配时提示安装对应架构。 |
| Windows App SDK 运行时 | 不需要单独装 | 由 `WindowsAppSDKSelfContained=true` 自带。 |
| MSVC 生成工具、Visual Studio、SDK、Inno Setup | 不需要 | 只给开发与打包用。 |
| 本机 MSSQL | 不需要 | 客户端连远程数据库。 |

---

## 工程结构

```
Takt.EcnTxt.slnx
src/
├── Takt.Models          ← 贫血实体（SqlSugar 特性）+ Dto/常量与种子/枚举/分页与通用工具；仓储与端口接口、RBAC、配置选项
├── Takt.Infrastructure  ← SqlSugar 上下文与建表、通用仓储 TaktRepository<T>（含事务）、配置、Serilog 日志、DPAPI 加密与当前用户
├── Takt.Services        ← 业务用例与接口：Auth/Biz 服务接口与实现、FluentValidation 校验、Mapster 映射；注入 ITaktRepository<T> 协调仓储，不持数据库连接
└── Takt.Ec            ← 启动项目（WinUI 3）：窗口/页面/控件、ViewModel(MVVM)、命令/绑定/导航、本地化；业务走 Services，连接测试/密码重加密/配置读写直达 Infrastructure
    └── Docs
        ├── Images/{语言}/              ← README 与手册共用截图
        └── Guides/{语言}/index.html    ← 应用内手册
```

依赖方向：`Takt.Ec → Takt.Services → Takt.Models`、`Takt.Ec → Takt.Infrastructure → Takt.Models`（UI 同时引用 Services 与 Infrastructure）。  
目标：`net8.0-windows10.0.26100.0`、`net9.0-windows10.0.26100.0`、`net10.0-windows10.0.26100.0`。

---

## 开发

```bat
.\build.bat
.\startup.bat
.\publish.bat
.\package.bat
```

| 脚本 | 作用 |
|---|---|
| `build.bat` | 缺组件则安装 .NET 10 SDK 与 MSVC Build Tools，再编译 |
| `startup.bat` | `dotnet watch --project src/Takt.Ec run` |
| `publish.bat` | 自包含发布：.NET 8/9/10 × win-x86 / win-x64 / win-arm64 → `artifacts\publish\{tfm}\{rid}` |
| `package.bat` | 先调用 `publish.bat`，再用 Inno Setup 7 打出 `-win-x86_64` 与 `-win-arm64` 两个安装包 |

```text
.\package.bat
→ artifacts\setup\Takt.EcnTxt-{版本}-win-x86_64.exe
→ artifacts\setup\Takt.EcnTxt-{版本}-win-arm64.exe
```

---

## 帮助

打开左侧「系统帮助」：

- **文档**：应用内手册，加载 `Docs\Guides\{语言}\index.html`。
- **许可**：专有许可与版权说明。
- **关于**：产品名、版本、开发者。
- **系统信息**：当前数据库环境。

---

## 截图

应用内手册按当前语言加载 `src/Takt.Ec/Docs/Guides/{语言}/index.html`。截图只放在 `src/Takt.Ec/Docs/Images/{语言}/`，手册与本 README 共用这一份。其余语言目录内容相同、界面语言不同：`zh-CN`、`en-US`、`ja-JP`、`zh-HK`。

<p align="center">
  <img src="src/Takt.Ec/Docs/Images/zh-CN/import.png" alt="TXT 导入" width="860" />
</p>

<p align="center"><em>TXT 导入</em></p>

<p align="center">
  <img src="src/Takt.Ec/Docs/Images/zh-CN/query.png" alt="设变查询" width="860" />
</p>

<p align="center"><em>设变查询</em></p>

<p align="center">
  <img src="src/Takt.Ec/Docs/Images/zh-CN/dirs.png" alt="工作目录" width="860" />
</p>

<p align="center"><em>系统设置 → 工作目录</em></p>

<p align="center">
  <img src="src/Takt.Ec/Docs/Images/zh-CN/system.png" alt="系统信息" width="860" />
</p>

<p align="center"><em>系统帮助 → 系统信息</em></p>

<p align="center">
  <img src="src/Takt.Ec/Docs/Images/zh-CN/perm.png" alt="身份认证" width="860" />
</p>

<p align="center"><em>身份认证</em></p>

<p align="center">
  <img src="src/Takt.Ec/Docs/Images/zh-CN/culture.png" alt="本地化" width="860" />
</p>

<p align="center"><em>本地化</em></p>

<p align="center">
  <img src="src/Takt.Ec/Docs/Images/zh-CN/help.png" alt="文档" width="860" />
</p>

<p align="center"><em>文档</em></p>

<p align="center">
  <img src="src/Takt.Ec/Docs/Images/zh-CN/license.png" alt="许可" width="860" />
</p>

<p align="center"><em>许可</em></p>

<p align="center">
  <img src="src/Takt.Ec/Docs/Images/zh-CN/about.png" alt="关于" width="860" />
</p>

<p align="center"><em>关于</em></p>

更新截图，保存到 `src\Takt.Ec\Docs\Images\{语言}`，并同步到输出目录 `Docs\Images`：

```powershell
.\tools\Capture-DocsScreenshots.ps1
```

---

## 许可

| 项 | 内容 |
|---|---|
| 项目名称 | Takt.EcnTxt |
| 产品名称 | 设变数据 |
| 开发者 | Takt365 |
| 版本号 | 0.1.0.0 |
| 许可 | 专有软件。未经授权不得复制、修改、分发或用于其他用途。 |
| 版权 | Copyright (c) 2025-2026 节拍科技有限公司。保留所有权利。 |

让产线，踩准客户的节拍。
