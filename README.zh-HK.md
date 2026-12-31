# 設變數據

[English](README.md) · [简体中文](README.zh-CN.md) · [繁體中文](README.zh-HK.md) · [日本語](README.ja-JP.md)

<p align="center">
  <img src="src/Takt.Ec/Assets/takt-txt.png" alt="設變數據" width="96" />
</p>

<p align="center"><strong>算節拍 · 調平衡 · 穩產線</strong></p>

讀取定長 `ec.txt` 與 `ec-sub.txt`（SAP 4110 / UTF-8），匯入業務表，需要時可同步到設變資料庫。

Windows 10.0.17763 或更高 · WinUI 3 · 自包含發佈

> [!NOTE]
> 工程 **Takt.EcnTxt** · 版本 **0.1.0.1** · 開發者 **Takt365**。
> 把 `appsettings.example.json` 複製為 `appsettings.json` 並填寫本機連接串。不要提交 `appsettings.json`。

<p align="center">
  <img src="src/Takt.Ec/Docs/Images/zh-HK/main.png" alt="主介面" width="860" />
</p>

<p align="center"><em>主介面。左側：主頁、系統設定、TXT 匯入、設變查詢、身份認證、本地化、系統日誌、系統幫助。</em></p>

[要點](#要點) ·
[安裝](#安裝) ·
[首次執行](#首次執行) ·
[日常使用](#日常使用) ·
[處理流程](#處理流程) ·
[設定](#設定) ·
[所需元件](#所需元件) ·
[工程結構](#工程結構) ·
[開發](#開發) ·
[幫助](#幫助) ·
[截圖](#截圖) ·
[許可](#許可)

---

## 要點

### 先預覽，再匯入
確認匯入目錄後預覽主表和子表，再匯入業務表。需要時可同步到設變資料庫。

### 源檔保留
匯入成功後，程式把帶時間戳的檔案**複製**到 `BackFile`。源檔留在匯入目錄，便於再次預覽或匯入。

### 按設變號查詢
可按設變號及其他條件查詢已匯入資料，並支援匯出。

---

## 安裝

1. 執行 `Takt.EcnTxt-{版本}-win-x86_64.exe` 或 `Takt.EcnTxt-{版本}-win-arm64.exe`。也可以解壓 `artifacts\publish\{tfm}\win-x86`、`win-x64` 或 `win-arm64` 後執行 `Takt.Ec.exe`。
2. 確認安裝目錄已有帶本機連接串的 `appsettings.json`。

安裝程式先核對本機 OS、架構、.NET Desktop Runtime 8.0 或更高、Visual C++ 可再發行元件。不匹配時提示目前版本、需要版本，以及如何安裝和升級。

首次安裝需要系統管理員權限。請安裝與本機架構一致的安裝包。

---

## 首次執行

<p align="center">
  <img src="src/Takt.Ec/Docs/Images/zh-HK/login.png" alt="登入視窗" width="640" />
</p>

<p align="center"><em>登入窗：目前網域使用者，取消 / 登入。</em></p>

1. 啟動程式，用目前網域使用者登入。
2. 進入主介面。
3. 打開「系統設定 → 工作目錄」，確認放置 `ec.txt`、`ec-sub.txt` 的匯入目錄。備份目錄為該目錄下的 `BackFile`。

---

## 日常使用

| 頁面 | 作用 |
|---|---|
| 主頁 | 常用任務入口。 |
| 系統設定 | 分頁：工作目錄、系統參數、密碼管理。工作目錄切換匯入目錄，備份目錄隨之變為該目錄下的 `BackFile`。系統參數顯示目前資料庫環境。 |
| TXT 匯入 | 預覽 `ec.txt` / `ec-sub.txt`，再匯入業務表。需要時可同步到設變資料庫。 |
| 設變查詢 | 按設變號及其他條件查詢已匯入資料，支援匯出。 |
| 系統幫助 | 分頁：文件、許可、關於、系統資訊。 |

---

## 處理流程

1. 確認匯入目錄後「預覽」。
2. 核對主表和子表後「匯入」寫入業務表。
3. 需要時「同步到設變資料庫」。

匯入成功後，源檔會**複製**到備份目錄。檔名形如：

- `yyyyMMddHHmm_manual_ec.txt`
- `yyyyMMddHHmm_manual_ec-sub.txt`

同名已存在時自動追加 `_序號`。源檔保留在匯入目錄。

---

## 設定

| 節點 | 用途 |
|---|---|
| `ConnectionStrings:Default` | MSSQL 連接串。見 `appsettings.example.json`。真實值只寫本機 `appsettings.json`。 |
| `Database:InitDb` | `true` 建庫建表。 |
| `Import:DefaultDirectory` | 預設 TXT 目錄。 |

版本與版權以根目錄 `Directory.Build.props` 為準。

---

## 所需元件

請分清**產生工具**與**執行庫**。只裝 Visual C++ 可再發行元件不能編譯。只裝 MSVC 產生工具可以編譯；目標機仍需要 Visual C++ 可再發行元件。

### 開發機

用於 `.\build.bat`、`.\startup.bat`、Visual Studio F5。

| 元件 | 是否必須 | 說明 |
|---|---|---|
| Windows 10.0.17763 或更高 | 必須 | `TargetPlatformMinVersion=10.0.17763.0` |
| .NET 10 SDK | 必須 | https://dotnet.microsoft.com/download/dotnet/10.0 |
| MSVC 產生工具 | 必須 | Build Tools：https://aka.ms/vs/17/release/vs_BuildTools.exe 。勾選「使用 C++ 的桌面開發 / MSVC 產生工具」。 |
| Visual Studio IDE | 可選 | 有 C++ 工作負載即可。無 IDE 時用 Build Tools。 |
| 本機 MSSQL | 不需要 | 連連接串裡的伺服器即可。 |

`.\build.bat` 會安裝缺失的 .NET 10 SDK 與 MSVC Build Tools。

### 打包機

在開發機齊全的基礎上額外需要：

| 元件 | 是否必須 | 說明 |
|---|---|---|
| Inno Setup 7 | 必須（僅 `package.bat`） | https://jrsoftware.org/isdl.php · `winget install JRSoftware.InnoSetup.7` |
| MSVC ARM64 產生工具 | 必須（打包 ARM） | `Microsoft.VisualStudio.Component.VC.Tools.ARM64`。`publish.bat` 會檢查。 |

### 最終使用者機

發佈使用 `--self-contained` + `WindowsAppSDKSelfContained=true` + Unpackaged。

| 元件 | 是否必須 | 說明 |
|---|---|---|
| Windows 10.0.17763 或更高 | 必須 | 安裝程式先核對已安裝版本。 |
| 匹配架構 | 必須 | 安裝與本機架構一致的安裝包。 |
| Visual C++ 可再發行元件 | 系統未自帶時必須 | [最新受支援下載](https://learn.microsoft.com/cpp/windows/latest-supported-vc-redist) |
| .NET Desktop Runtime 8.0 或更高 | 必須 | 不匹配時提示安裝對應架構。 |
| Windows App SDK 執行階段 | 不需要單獨裝 | 由 `WindowsAppSDKSelfContained=true` 自帶。 |
| MSVC 產生工具、Visual Studio、SDK、Inno Setup | 不需要 | 只給開發與打包用。 |
| 本機 MSSQL | 不需要 | 用戶端連遠端資料庫。 |

---

## 工程結構

```
Takt.EcnTxt.slnx
src/
├── Takt.Models          ← 貧血實體（SqlSugar 特性）+ Dto/常數與種子/列舉/分頁與通用工具；倉儲與連接埠介面、RBAC、設定選項
├── Takt.Infrastructure  ← SqlSugar 內容與建表、通用倉儲 TaktRepository<T>（含事務）、設定、Serilog 記錄、DPAPI 加密與目前使用者
├── Takt.Services        ← 業務用例與介面：Auth/Biz 服務介面與實作、FluentValidation 驗證、Mapster 對應；注入 ITaktRepository<T> 協調倉儲，不持資料庫連線
└── Takt.Ec            ← 啟動專案（WinUI 3）：視窗/頁面/控制項、ViewModel(MVVM)、命令/繫結/導覽、本地化；業務走 Services，連線測試/密碼重加密/設定讀寫直達 Infrastructure
    └── Docs
        ├── Images/{語言}/              ← README 與手冊共用截圖
        └── Guides/{語言}/index.html    ← 應用內手冊
```

依賴方向：`Takt.Ec → Takt.Services → Takt.Models`、`Takt.Ec → Takt.Infrastructure → Takt.Models`（UI 同時引用 Services 與 Infrastructure）。  
目標：`net8.0-windows10.0.26100.0`、`net9.0-windows10.0.26100.0`、`net10.0-windows10.0.26100.0`。

---

## 開發

```bat
.\build.bat
.\startup.bat
.\publish.bat
.\package.bat
```

| 指令碼 | 作用 |
|---|---|
| `build.bat` | 缺元件則安裝 .NET 10 SDK 與 MSVC Build Tools，再編譯 |
| `startup.bat` | `dotnet watch --project src/Takt.Ec run` |
| `publish.bat` | 自包含發佈：.NET 8/9/10 × win-x86 / win-x64 / win-arm64 → `artifacts\publish\{tfm}\{rid}` |
| `package.bat` | 先呼叫 `publish.bat`，再用 Inno Setup 7 打出 `-win-x86_64` 與 `-win-arm64` 兩個安裝包 |

```text
.\package.bat
→ artifacts\setup\Takt.EcnTxt-{版本}-win-x86_64.exe
→ artifacts\setup\Takt.EcnTxt-{版本}-win-arm64.exe
```

---

## 幫助

打開左側「系統幫助」：

- **文件**：應用內手冊，載入 `Docs\Guides\{語言}\index.html`。
- **許可**：專有許可與版權說明。
- **關於**：產品名、版本、開發者。
- **系統資訊**：目前資料庫環境。

---

## 截圖

應用內手冊按目前語言載入 `src/Takt.Ec/Docs/Guides/{語言}/index.html`。截圖只放在 `src/Takt.Ec/Docs/Images/{語言}/`，手冊與本 README 共用這一份。其餘語言目錄內容相同、介面語言不同：`zh-CN`、`en-US`、`ja-JP`、`zh-HK`。

<p align="center">
  <img src="src/Takt.Ec/Docs/Images/zh-HK/import.png" alt="TXT 匯入" width="860" />
</p>

<p align="center"><em>TXT 匯入</em></p>

<p align="center">
  <img src="src/Takt.Ec/Docs/Images/zh-HK/query.png" alt="設變查詢" width="860" />
</p>

<p align="center"><em>設變查詢</em></p>

<p align="center">
  <img src="src/Takt.Ec/Docs/Images/zh-HK/dirs.png" alt="工作目錄" width="860" />
</p>

<p align="center"><em>系統設定 → 工作目錄</em></p>

<p align="center">
  <img src="src/Takt.Ec/Docs/Images/zh-HK/system.png" alt="系統資訊" width="860" />
</p>

<p align="center"><em>系統幫助 → 系統資訊</em></p>

<p align="center">
  <img src="src/Takt.Ec/Docs/Images/zh-HK/perm.png" alt="身份認證" width="860" />
</p>

<p align="center"><em>身份認證</em></p>

<p align="center">
  <img src="src/Takt.Ec/Docs/Images/zh-HK/culture.png" alt="本地化" width="860" />
</p>

<p align="center"><em>本地化</em></p>

<p align="center">
  <img src="src/Takt.Ec/Docs/Images/zh-HK/help.png" alt="文件" width="860" />
</p>

<p align="center"><em>文件</em></p>

<p align="center">
  <img src="src/Takt.Ec/Docs/Images/zh-HK/license.png" alt="許可" width="860" />
</p>

<p align="center"><em>許可</em></p>

<p align="center">
  <img src="src/Takt.Ec/Docs/Images/zh-HK/about.png" alt="關於" width="860" />
</p>

<p align="center"><em>關於</em></p>

更新截圖，儲存到 `src\Takt.Ec\Docs\Images\{語言}`，並同步到輸出目錄 `Docs\Images`：

```powershell
.\tools\Capture-DocsScreenshots.ps1
```

---

## 許可

| 項 | 內容 |
|---|---|
| 專案名稱 | Takt.EcnTxt |
| 產品名稱 | 設變數據 |
| 開發者 | Takt365 |
| 版本號 | 0.1.0.1 |
| 許可 | 專有軟體。未經授權不得複製、修改、分發或用於其他用途。 |
| 版權 | Copyright (c) 2025-2026 節拍科技有限公司。保留所有權利。 |

讓產線，踩準客戶的節拍。
