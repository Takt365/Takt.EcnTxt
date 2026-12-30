# Ecデータ

[English](README.md) · [简体中文](README.zh-CN.md) · [繁體中文](README.zh-HK.md) · [日本語](README.ja-JP.md)

<p align="center">
  <img src="src/Takt.Ec/Assets/takt-txt.png" alt="Ecデータ" width="96" />
</p>

<p align="center"><strong>タクトを算出 · バランスを調整 · 生産ラインを安定化</strong></p>

固定長の `ec.txt` と `ec-sub.txt`（SAP 4110 / UTF-8）を読み込み、業務テーブルへ取り込み、必要に応じて設変データベースへ同期します。

Windows 10.0.17763 以降 · WinUI 3 · 自己完結発行

> [!NOTE]
> プロジェクト **Takt.EcnTxt** · バージョン **0.1.0.0** · 開発者 **Takt365**。
> `appsettings.example.json` を `appsettings.json` にコピーし、ローカル接続文字列を記入します。`appsettings.json` は提出しないでください。

<p align="center">
  <img src="src/Takt.Ec/Docs/Images/ja-JP/main.png" alt="メイン画面" width="860" />
</p>

<p align="center"><em>メイン画面。左側：ホーム、設定、取込、設変検索、ユーザー認証、ローカライズ、ログ、ヘルプ。</em></p>

[要点](#要点) ·
[インストール](#インストール) ·
[初回起動](#初回起動) ·
[日常操作](#日常操作) ·
[処理の流れ](#処理の流れ) ·
[設定](#設定) ·
[必要なコンポーネント](#必要なコンポーネント) ·
[プロジェクト構成](#プロジェクト構成) ·
[開発](#開発) ·
[ヘルプ](#ヘルプ) ·
[スクリーンショット](#スクリーンショット) ·
[ライセンス](#ライセンス)

---

## 要点

### プレビューしてから取り込む
取込フォルダーを確認し、設変ヘッダと設変明細行をプレビューしてから業務テーブルへ取り込みます。必要なら設変データベースへ同期します。

### 元ファイルは残す
取込成功後、タイムスタンプ付きファイルを `BackFile` へ**コピー**します。元ファイルは取込フォルダーに残り、再度プレビューや取込ができます。

### 設変番号で照会
設変番号などの条件で取込済みデータを照会できます。出力にも対応します。

---

## インストール

1. `Takt.EcnTxt-{バージョン}-win-x86_64.exe` または `Takt.EcnTxt-{バージョン}-win-arm64.exe` を実行します。`artifacts\publish\{tfm}\win-x86`、`win-x64`、`win-arm64` を展開して `Takt.Ec.exe` を実行することもできます。
2. インストールフォルダーに、ローカル接続文字列を書いた `appsettings.json` があることを確認します。

セットアップは先に、本機の OS、アーキテクチャ、.NET Desktop Runtime 8.0 以降、Visual C++ 再頒布可能パッケージを確認します。一致しない場合は、現在のバージョン、必要なバージョン、インストールとアップグレード方法を表示します。

初回インストールには管理者権限が必要です。本機のアーキテクチャに合うインストーラーを使ってください。

---

## 初回起動

<p align="center">
  <img src="src/Takt.Ec/Docs/Images/ja-JP/login.png" alt="ログイン画面" width="640" />
</p>

<p align="center"><em>ログイン画面：現在のドメインユーザー、キャンセル / ログイン。</em></p>

1. アプリを起動し、現在のドメインユーザーでログインします。
2. メイン画面に入ります。
3. 「設定 → フォルダ」を開き、`ec.txt`、`ec-sub.txt` を置く取込フォルダーを確認します。バックアップフォルダーはその下の `BackFile` です。

---

## 日常操作

| 画面 | 役割 |
|---|---|
| ホーム | よく使う作業への入口。 |
| 設定 | タブ：フォルダ、構成、パスワード。フォルダで取込フォルダーを切り替えます。バックアップはその下の `BackFile` になります。構成は現在のデータベース環境を表示します。 |
| 取込 | `ec.txt` / `ec-sub.txt` をプレビューし、業務テーブルへ取り込みます。必要なら設変データベースへ同期します。 |
| 設変検索 | 設変番号などの条件で取込済みデータを照会します。出力に対応します。 |
| ヘルプ | タブ：ドキュメント、ライセンス、バージョン情報、システム情報。 |

---

## 処理の流れ

1. 取込フォルダーを確認し、「プレビュー」を選びます。
2. 設変ヘッダと設変明細行を確認し、「取込」で業務テーブルへ書き込みます。
3. 必要なら「設変データベースへ同期」します。

取込成功後、元ファイルはバックアップフォルダーへ**コピー**されます。ファイル名は次のとおりです。

- `yyyyMMddHHmm_manual_ec.txt`
- `yyyyMMddHHmm_manual_ec-sub.txt`

同じ名前が既にある場合は `_番号` を付けます。元ファイルは取込フォルダーに残ります。

---

## 設定

| ノード | 用途 |
|---|---|
| `ConnectionStrings:Default` | MSSQL 接続文字列。`appsettings.example.json` を参照。実値はローカルの `appsettings.json` だけに書きます。 |
| `Database:InitDb` | `true` でデータベースとテーブルを作成します。 |
| `Import:DefaultDirectory` | 既定の TXT フォルダー。 |

バージョンと著作権はルートの `Directory.Build.props` に従います。

---

## 必要なコンポーネント

**ビルドツール**と**ランタイム**を分けてください。Visual C++ 再頒布可能パッケージだけではコンパイルできません。MSVC ビルドツールだけならコンパイルできます。対象機には Visual C++ 再頒布可能パッケージがまだ必要です。

### 開発機

`.\build.bat`、`.\startup.bat`、Visual Studio F5 で使います。

| コンポーネント | 必須 | 説明 |
|---|---|---|
| Windows 10.0.17763 以降 | 必須 | `TargetPlatformMinVersion=10.0.17763.0` |
| .NET 10 SDK | 必須 | https://dotnet.microsoft.com/download/dotnet/10.0 |
| MSVC ビルドツール | 必須 | Build Tools：https://aka.ms/vs/17/release/vs_BuildTools.exe 。「C++ によるデスクトップ開発 / MSVC ビルドツール」を選びます。 |
| Visual Studio IDE | 任意 | C++ ワークロードがあれば足ります。IDE がなければ Build Tools を使います。 |
| ローカル MSSQL | 不要 | 接続文字列のサーバーへ接続します。 |

`.\build.bat` は不足している .NET 10 SDK と MSVC Build Tools を入れます。

### パッケージ機

開発機が揃ったうえで、追加で必要です。

| コンポーネント | 必須 | 説明 |
|---|---|---|
| Inno Setup 7 | 必須（`package.bat` のみ） | https://jrsoftware.org/isdl.php · `winget install JRSoftware.InnoSetup.7` |
| MSVC ARM64 ビルドツール | 必須（ARM パッケージ） | `Microsoft.VisualStudio.Component.VC.Tools.ARM64`。`publish.bat` が確認します。 |

### 最終ユーザー機

発行は `--self-contained` + `WindowsAppSDKSelfContained=true` + Unpackaged です。

| コンポーネント | 必須 | 説明 |
|---|---|---|
| Windows 10.0.17763 以降 | 必須 | セットアップが先にインストール済みバージョンを確認します。 |
| 一致するアーキテクチャ | 必須 | 本機のアーキテクチャに合うインストーラーを使います。 |
| Visual C++ 再頒布可能パッケージ | OS にない場合は必須 | [最新のサポート対象ダウンロード](https://learn.microsoft.com/cpp/windows/latest-supported-vc-redist) |
| .NET Desktop Runtime 8.0 以降 | 必須 | 一致しない場合、対応アーキテクチャのインストールを案内します。 |
| Windows App SDK ランタイム | 別途不要 | `WindowsAppSDKSelfContained=true` で同梱されます。 |
| MSVC ビルドツール、Visual Studio、SDK、Inno Setup | 不要 | 開発とパッケージ専用です。 |
| ローカル MSSQL | 不要 | クライアントはリモートデータベースへ接続します。 |

---

## プロジェクト構成

```
Takt.EcnTxt.slnx
src/
├── Takt.Models          ← 貧血エンティティ（SqlSugar 属性）+ Dto/定数とシード/列挙/ページングと共通ユーティリティ；リポジトリとポートインターフェース、RBAC、設定オプション
├── Takt.Infrastructure  ← SqlSugar コンテキストとテーブル作成、汎用リポジトリ TaktRepository<T>（トランザクション含む）、設定、Serilog ログ、DPAPI 暗号化と現在ユーザー
├── Takt.Services        ← 業務ユースケースとインターフェース：Auth/Biz サービスインターフェースと実装、FluentValidation、Mapster；ITaktRepository<T> を注入してリポジトリを調整（DB 接続は持たない）
└── Takt.Ec            ← 起動プロジェクト（WinUI 3）：ウィンドウ/ページ/コントロール、ViewModel(MVVM)、コマンド/バインディング/ナビゲーション、ローカライズ；業務は Services 経由、接続テスト/パスワード再暗号化/設定読書きは Infrastructure を直接使用
    └── Docs
        ├── Images/{言語}/              ← README とマニュアル共用のスクリーンショット
        └── Guides/{言語}/index.html    ← アプリ内マニュアル
```

依存方向：`Takt.Ec → Takt.Services → Takt.Models`、`Takt.Ec → Takt.Infrastructure → Takt.Models`（UI は Services と Infrastructure の両方を参照）。  
対象：`net8.0-windows10.0.26100.0`、`net9.0-windows10.0.26100.0`、`net10.0-windows10.0.26100.0`。

---

## 開発

```bat
.\build.bat
.\startup.bat
.\publish.bat
.\package.bat
```

| スクリプト | 役割 |
|---|---|
| `build.bat` | 不足している .NET 10 SDK と MSVC Build Tools を入れ、その後コンパイル |
| `startup.bat` | `dotnet watch --project src/Takt.Ec run` |
| `publish.bat` | 自己完結発行：.NET 8/9/10 × win-x86 / win-x64 / win-arm64 → `artifacts\publish\{tfm}\{rid}` |
| `package.bat` | 先に `publish.bat` を呼び、Inno Setup 7 で `-win-x86_64` と `-win-arm64` の 2 つのインストーラーを作成 |

```text
.\package.bat
→ artifacts\setup\Takt.EcnTxt-{バージョン}-win-x86_64.exe
→ artifacts\setup\Takt.EcnTxt-{バージョン}-win-arm64.exe
```

---

## ヘルプ

左側の「ヘルプ」を開きます。

- **ドキュメント**：アプリ内マニュアル。`Docs\Guides\{言語}\index.html` を読み込みます。
- **ライセンス**：専有ライセンスと著作権の説明。
- **バージョン情報**：製品名、バージョン、開発者。
- **システム情報**：現在のデータベース環境。

---

## スクリーンショット

アプリ内マニュアルは現在の言語で `src/Takt.Ec/Docs/Guides/{言語}/index.html` を読み込みます。スクリーンショットは `src/Takt.Ec/Docs/Images/{言語}/` だけに置き、マニュアルと本 README で共用します。他言語フォルダーは内容が同じで、画面言語だけが異なります：`zh-CN`、`en-US`、`ja-JP`、`zh-HK`。

<p align="center">
  <img src="src/Takt.Ec/Docs/Images/ja-JP/import.png" alt="TXT 取込" width="860" />
</p>

<p align="center"><em>取込</em></p>

<p align="center">
  <img src="src/Takt.Ec/Docs/Images/ja-JP/query.png" alt="設変照会" width="860" />
</p>

<p align="center"><em>設変検索</em></p>

<p align="center">
  <img src="src/Takt.Ec/Docs/Images/ja-JP/dirs.png" alt="作業フォルダー" width="860" />
</p>

<p align="center"><em>設定 → フォルダ</em></p>

<p align="center">
  <img src="src/Takt.Ec/Docs/Images/ja-JP/system.png" alt="システム情報" width="860" />
</p>

<p align="center"><em>ヘルプ → システム情報</em></p>

<p align="center">
  <img src="src/Takt.Ec/Docs/Images/ja-JP/perm.png" alt="認証" width="860" />
</p>

<p align="center"><em>認証</em></p>

<p align="center">
  <img src="src/Takt.Ec/Docs/Images/ja-JP/culture.png" alt="ローカライズ" width="860" />
</p>

<p align="center"><em>ローカライズ</em></p>

<p align="center">
  <img src="src/Takt.Ec/Docs/Images/ja-JP/help.png" alt="ドキュメント" width="860" />
</p>

<p align="center"><em>ドキュメント</em></p>

<p align="center">
  <img src="src/Takt.Ec/Docs/Images/ja-JP/license.png" alt="ライセンス" width="860" />
</p>

<p align="center"><em>ライセンス</em></p>

<p align="center">
  <img src="src/Takt.Ec/Docs/Images/ja-JP/about.png" alt="バージョン情報" width="860" />
</p>

<p align="center"><em>バージョン情報</em></p>

スクリーンショットを更新し、`src\Takt.Ec\Docs\Images\{言語}` に保存して出力先 `Docs\Images` へ同期：

```powershell
.\tools\Capture-DocsScreenshots.ps1
```

---

## ライセンス

| 項目 | 内容 |
|---|---|
| プロジェクト名 | Takt.EcnTxt |
| 製品名 | Ecデータ |
| 開発者 | Takt365 |
| バージョン | 0.1.0.0 |
| ライセンス | 専有ソフトウェア。許可なく複製、改変、配布、その他の利用はできません。 |
| 著作権 | Copyright (c) 2025-2026 節拍科技有限公司。無断転載を禁じます。 |

生産ラインを、顧客のタクトに合わせる。
