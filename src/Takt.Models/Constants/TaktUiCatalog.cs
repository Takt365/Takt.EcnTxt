// ========================================
// 项目名称：节拍·Takt.EcnTxt
// 命名空间：Takt.Models.Constants
// 文件名称：TaktUiCatalog.cs
// 创建时间：2026-12-20
// 创建人：Takt365(Cursor AI)
// 功能描述：界面文案四语言种子目录。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Entities.Auth;

namespace Takt.Models.Constants;

/// <summary>
/// 界面文案种子目录。
/// </summary>
/// <remarks>
/// 每条依次给出语言代码、翻译键、译文。
/// 同一翻译键按 en-US、ja-JP、zh-CN、zh-HK 连续四行。
/// 启动时写入翻译表，界面只按键取值。
/// </remarks>
public static class TaktUiCatalog
{
    /// <summary>
    /// 界面翻译种子行。
    /// </summary>
    private static readonly TaktUiText[] Texts =
    [
        new("en-US", "ui.text.loginlog.title", "Login Log"),
        new("ja-JP", "ui.text.loginlog.title", "ログインログ"),
        new("zh-CN", "ui.text.loginlog.title", "登录日志"),
        new("zh-HK", "ui.text.loginlog.title", "登入日誌"),

        new("en-US", "ui.text.loginlog.hint", "View login logs"),
        new("ja-JP", "ui.text.loginlog.hint", "ログインログを表示"),
        new("zh-CN", "ui.text.loginlog.hint", "查看登录日志"),
        new("zh-HK", "ui.text.loginlog.hint", "查看登入日誌"),

        new("en-US", "ui.text.loginlogquerying.status", "Querying login logs."),
        new("ja-JP", "ui.text.loginlogquerying.status", "ログインログを検索しています。"),
        new("zh-CN", "ui.text.loginlogquerying.status", "正在查询登录日志。"),
        new("zh-HK", "ui.text.loginlogquerying.status", "正在查詢登入日誌。"),

        new("en-US", "ui.text.operlog.title", "Operation Log"),
        new("ja-JP", "ui.text.operlog.title", "操作ログ"),
        new("zh-CN", "ui.text.operlog.title", "操作日志"),
        new("zh-HK", "ui.text.operlog.title", "操作日誌"),

        new("en-US", "ui.text.operlog.hint", "View operation logs"),
        new("ja-JP", "ui.text.operlog.hint", "操作ログを表示"),
        new("zh-CN", "ui.text.operlog.hint", "查看操作日志"),
        new("zh-HK", "ui.text.operlog.hint", "查看操作日誌"),

        new("en-US", "ui.text.operlogquerying.status", "Querying operation logs."),
        new("ja-JP", "ui.text.operlogquerying.status", "操作ログを検索しています。"),
        new("zh-CN", "ui.text.operlogquerying.status", "正在查询操作日志。"),
        new("zh-HK", "ui.text.operlogquerying.status", "正在查詢操作日誌。"),

        new("en-US", "ui.text.runlog.title", "Run Log"),
        new("ja-JP", "ui.text.runlog.title", "実行ログ"),
        new("zh-CN", "ui.text.runlog.title", "执行日志"),
        new("zh-HK", "ui.text.runlog.title", "執行日誌"),

        new("en-US", "ui.text.runlog.hint", "View run logs"),
        new("ja-JP", "ui.text.runlog.hint", "実行ログを表示"),
        new("zh-CN", "ui.text.runlog.hint", "查看执行日志"),
        new("zh-HK", "ui.text.runlog.hint", "查看執行日誌"),

        new("en-US", "ui.text.runlogquerying.status", "Querying run logs."),
        new("ja-JP", "ui.text.runlogquerying.status", "実行ログを検索しています。"),
        new("zh-CN", "ui.text.runlogquerying.status", "正在查询执行日志。"),
        new("zh-HK", "ui.text.runlogquerying.status", "正在查詢執行日誌。"),

        new("en-US", "ui.text.logquerycompleted.status", "System log query completed: {name} {count} rows."),
        new("ja-JP", "ui.text.logquerycompleted.status", "システムログ検索完了：{name} {count} 行。"),
        new("zh-CN", "ui.text.logquerycompleted.status", "系统日志查询完成：{name} {count} 行。"),
        new("zh-HK", "ui.text.logquerycompleted.status", "系統日誌查詢完成：{name} {count} 行。"),

        new("en-US", "ui.text.logqueryallcompleted.status", "System log query completed (rows): Login Log {login}, Operation Log {oper}, Run Log {run}."),
        new("ja-JP", "ui.text.logqueryallcompleted.status", "システムログ検索完了（行）：ログインログ {login}、操作ログ {oper}、実行ログ {run}。"),
        new("zh-CN", "ui.text.logqueryallcompleted.status", "系统日志查询完成（行）：登录日志 {login}，操作日志 {oper}，执行日志 {run}。"),
        new("zh-HK", "ui.text.logqueryallcompleted.status", "系統日誌查詢完成（行）：登入日誌 {login}，操作日誌 {oper}，執行日誌 {run}。"),

        new("en-US", "ui.text.deletelog7.label", "Delete >7d"),
        new("ja-JP", "ui.text.deletelog7.label", "7日前削除"),
        new("zh-CN", "ui.text.deletelog7.label", "删除7天前"),
        new("zh-HK", "ui.text.deletelog7.label", "刪除7天前"),

        new("en-US", "ui.text.deletelog7.hint", "Delete logs older than 7 days"),
        new("ja-JP", "ui.text.deletelog7.hint", "7日より前のログを削除"),
        new("zh-CN", "ui.text.deletelog7.hint", "删除7天前的日志"),
        new("zh-HK", "ui.text.deletelog7.hint", "刪除7天前的日誌"),

        new("en-US", "ui.text.deletelog30.label", "Delete >30d"),
        new("ja-JP", "ui.text.deletelog30.label", "30日前削除"),
        new("zh-CN", "ui.text.deletelog30.label", "删除30天前"),
        new("zh-HK", "ui.text.deletelog30.label", "刪除30天前"),

        new("en-US", "ui.text.deletelog30.hint", "Delete logs older than 30 days"),
        new("ja-JP", "ui.text.deletelog30.hint", "30日より前のログを削除"),
        new("zh-CN", "ui.text.deletelog30.hint", "删除30天前的日志"),
        new("zh-HK", "ui.text.deletelog30.hint", "刪除30天前的日誌"),

        new("en-US", "ui.text.deletelogall.label", "Delete all"),
        new("ja-JP", "ui.text.deletelogall.label", "すべて削除"),
        new("zh-CN", "ui.text.deletelogall.label", "全部删除"),
        new("zh-HK", "ui.text.deletelogall.label", "全部刪除"),

        new("en-US", "ui.text.deletelogall.hint", "Delete all logs of this type"),
        new("ja-JP", "ui.text.deletelogall.hint", "この種類のログをすべて削除"),
        new("zh-CN", "ui.text.deletelogall.hint", "删除当前类型的全部日志"),
        new("zh-HK", "ui.text.deletelogall.hint", "刪除目前類型的全部日誌"),

        new("en-US", "ui.text.deletelogbefore.confirm", "Delete {count} {name} records older than {days} days?"),
        new("ja-JP", "ui.text.deletelogbefore.confirm", "{days}日より前の{name}{count}件を削除しますか？"),
        new("zh-CN", "ui.text.deletelogbefore.confirm", "确定删除{days}天前的{count}条{name}吗？"),
        new("zh-HK", "ui.text.deletelogbefore.confirm", "確定刪除{days}天前的{count}條{name}嗎？"),

        new("en-US", "ui.text.deletelogall.confirm", "Delete all {count} {name} records?"),
        new("ja-JP", "ui.text.deletelogall.confirm", "{name}{count}件をすべて削除しますか？"),
        new("zh-CN", "ui.text.deletelogall.confirm", "确定删除全部{count}条{name}吗？"),
        new("zh-HK", "ui.text.deletelogall.confirm", "確定刪除全部{count}條{name}嗎？"),

        new("en-US", "ui.text.deletelog.empty", "No logs to delete in this range."),
        new("ja-JP", "ui.text.deletelog.empty", "この範囲に削除するログはありません。"),
        new("zh-CN", "ui.text.deletelog.empty", "该范围内没有可删除的日志。"),
        new("zh-HK", "ui.text.deletelog.empty", "該範圍內沒有可刪除的日誌。"),

        new("en-US", "ui.text.deletelog.success", "Deleted {count} log records."),
        new("ja-JP", "ui.text.deletelog.success", "ログを{count}件削除しました。"),
        new("zh-CN", "ui.text.deletelog.success", "已删除{count}条日志。"),
        new("zh-HK", "ui.text.deletelog.success", "已刪除{count}條日誌。"),

        new("en-US", "ui.text.deletelog.error", "Failed to delete logs"),
        new("ja-JP", "ui.text.deletelog.error", "ログの削除に失敗しました"),
        new("zh-CN", "ui.text.deletelog.error", "删除日志失败"),
        new("zh-HK", "ui.text.deletelog.error", "刪除日誌失敗"),

        new("en-US", "ui.text.loginsucceeded.success", "Login succeeded"),
        new("ja-JP", "ui.text.loginsucceeded.success", "ログインに成功しました"),
        new("zh-CN", "ui.text.loginsucceeded.success", "登录成功"),
        new("zh-HK", "ui.text.loginsucceeded.success", "登入成功"),

        new("en-US", "ui.text.logtype.login.label", "Login"),
        new("ja-JP", "ui.text.logtype.login.label", "ログイン"),
        new("zh-CN", "ui.text.logtype.login.label", "登录"),
        new("zh-HK", "ui.text.logtype.login.label", "登入"),

        new("en-US", "ui.text.logtype.cancel.label", "Cancel login"),
        new("ja-JP", "ui.text.logtype.cancel.label", "ログイン取消"),
        new("zh-CN", "ui.text.logtype.cancel.label", "取消登录"),
        new("zh-HK", "ui.text.logtype.cancel.label", "取消登入"),

        new("en-US", "ui.text.logtype.abort.label", "Close login window"),
        new("ja-JP", "ui.text.logtype.abort.label", "ログイン画面を閉じる"),
        new("zh-CN", "ui.text.logtype.abort.label", "关闭登录窗口"),
        new("zh-HK", "ui.text.logtype.abort.label", "關閉登入視窗"),

        new("en-US", "ui.text.logtype.logout.label", "Logout"),
        new("ja-JP", "ui.text.logtype.logout.label", "ログアウト"),
        new("zh-CN", "ui.text.logtype.logout.label", "退出登录"),
        new("zh-HK", "ui.text.logtype.logout.label", "登出"),

        new("en-US", "ui.text.logtype.required", "Login type is required."),
        new("ja-JP", "ui.text.logtype.required", "ログイン種別は必須です。"),
        new("zh-CN", "ui.text.logtype.required", "登录类型不能为空。"),
        new("zh-HK", "ui.text.logtype.required", "登入類型不能為空。"),

        new("en-US", "ui.text.logfield.invalid", "Log field contains invalid characters."),
        new("ja-JP", "ui.text.logfield.invalid", "ログ項目に不正な文字が含まれています。"),
        new("zh-CN", "ui.text.logfield.invalid", "日志字段包含特殊字符。"),
        new("zh-HK", "ui.text.logfield.invalid", "日誌欄位包含特殊字元。"),

        new("en-US", "ui.text.logfieldlength.invalid", "Log field exceeds the allowed length."),
        new("ja-JP", "ui.text.logfieldlength.invalid", "ログ項目が許容長を超えています。"),
        new("zh-CN", "ui.text.logfieldlength.invalid", "日志字段超出允许长度。"),
        new("zh-HK", "ui.text.logfieldlength.invalid", "日誌欄位超出允許長度。"),

        new("en-US", "ui.text.logstatus.invalid", "Log status must be 0 or 1."),
        new("ja-JP", "ui.text.logstatus.invalid", "ログ状態は0または1です。"),
        new("zh-CN", "ui.text.logstatus.invalid", "日志状态只能为 0 或 1。"),
        new("zh-HK", "ui.text.logstatus.invalid", "日誌狀態只能為 0 或 1。"),

        new("en-US", "ui.text.logoutcompleted.success", "Logged out"),
        new("ja-JP", "ui.text.logoutcompleted.success", "ログアウトしました"),
        new("zh-CN", "ui.text.logoutcompleted.success", "已退出登录"),
        new("zh-HK", "ui.text.logoutcompleted.success", "已登出"),

        new("en-US", "ui.text.logfield.usercode.label", "Login user"),
        new("ja-JP", "ui.text.logfield.usercode.label", "ログインユーザー"),
        new("zh-CN", "ui.text.logfield.usercode.label", "登录用户"),
        new("zh-HK", "ui.text.logfield.usercode.label", "登入用戶"),

        new("en-US", "ui.text.logfield.systemuser.label", "System user"),
        new("ja-JP", "ui.text.logfield.systemuser.label", "システムユーザー"),
        new("zh-CN", "ui.text.logfield.systemuser.label", "系统用户"),
        new("zh-HK", "ui.text.logfield.systemuser.label", "系統用戶"),

        new("en-US", "ui.text.logfield.logintype.label", "Login type"),
        new("ja-JP", "ui.text.logfield.logintype.label", "ログイン種別"),
        new("zh-CN", "ui.text.logfield.logintype.label", "登录类型"),
        new("zh-HK", "ui.text.logfield.logintype.label", "登入類型"),

        new("en-US", "ui.text.logfield.loginstatus.label", "Login result"),
        new("ja-JP", "ui.text.logfield.loginstatus.label", "ログイン結果"),
        new("zh-CN", "ui.text.logfield.loginstatus.label", "登录结果"),
        new("zh-HK", "ui.text.logfield.loginstatus.label", "登入結果"),

        new("en-US", "ui.text.logfield.loginmessage.label", "Login message"),
        new("ja-JP", "ui.text.logfield.loginmessage.label", "ログインメッセージ"),
        new("zh-CN", "ui.text.logfield.loginmessage.label", "登录消息"),
        new("zh-HK", "ui.text.logfield.loginmessage.label", "登入訊息"),

        new("en-US", "ui.text.logfield.loginip.label", "Login IP"),
        new("ja-JP", "ui.text.logfield.loginip.label", "ログインIP"),
        new("zh-CN", "ui.text.logfield.loginip.label", "登录 IP"),
        new("zh-HK", "ui.text.logfield.loginip.label", "登入 IP"),

        new("en-US", "ui.text.logfield.loginat.label", "Login time"),
        new("ja-JP", "ui.text.logfield.loginat.label", "ログイン日時"),
        new("zh-CN", "ui.text.logfield.loginat.label", "登录时间"),
        new("zh-HK", "ui.text.logfield.loginat.label", "登入時間"),

        new("en-US", "ui.text.logfield.logoutat.label", "Logout time"),
        new("ja-JP", "ui.text.logfield.logoutat.label", "ログアウト日時"),
        new("zh-CN", "ui.text.logfield.logoutat.label", "退出时间"),
        new("zh-HK", "ui.text.logfield.logoutat.label", "登出時間"),

        new("en-US", "ui.text.logfield.sessionid.label", "Session ID"),
        new("ja-JP", "ui.text.logfield.sessionid.label", "セッションID"),
        new("zh-CN", "ui.text.logfield.sessionid.label", "会话标识"),
        new("zh-HK", "ui.text.logfield.sessionid.label", "會話標識"),

        new("en-US", "ui.text.logfield.elapsedms.label", "Elapsed milliseconds"),
        new("ja-JP", "ui.text.logfield.elapsedms.label", "所要時間（ミリ秒）"),
        new("zh-CN", "ui.text.logfield.elapsedms.label", "耗时毫秒"),
        new("zh-HK", "ui.text.logfield.elapsedms.label", "耗時毫秒"),

        new("en-US", "ui.text.logfield.hostname.label", "Host name"),
        new("ja-JP", "ui.text.logfield.hostname.label", "ホスト名"),
        new("zh-CN", "ui.text.logfield.hostname.label", "主机名"),
        new("zh-HK", "ui.text.logfield.hostname.label", "主機名"),

        new("en-US", "ui.text.logfield.macaddr.label", "MAC address"),
        new("ja-JP", "ui.text.logfield.macaddr.label", "MACアドレス"),
        new("zh-CN", "ui.text.logfield.macaddr.label", "MAC 地址"),
        new("zh-HK", "ui.text.logfield.macaddr.label", "MAC 地址"),

        new("en-US", "ui.text.logfield.cpuid.label", "CPUID"),
        new("ja-JP", "ui.text.logfield.cpuid.label", "CPUID"),
        new("zh-CN", "ui.text.logfield.cpuid.label", "CPUID"),
        new("zh-HK", "ui.text.logfield.cpuid.label", "CPUID"),

        new("en-US", "ui.text.logfield.machinename.label", "Machine name"),
        new("ja-JP", "ui.text.logfield.machinename.label", "マシン名"),
        new("zh-CN", "ui.text.logfield.machinename.label", "机器名"),
        new("zh-HK", "ui.text.logfield.machinename.label", "機器名"),

        new("en-US", "ui.text.logfield.systeminfo.label", "Operating system"),
        new("ja-JP", "ui.text.logfield.systeminfo.label", "オペレーティングシステム"),
        new("zh-CN", "ui.text.logfield.systeminfo.label", "操作系统"),
        new("zh-HK", "ui.text.logfield.systeminfo.label", "作業系統"),

        new("en-US", "ui.text.logfield.osuiculture.label", "System language"),
        new("ja-JP", "ui.text.logfield.osuiculture.label", "システム言語"),
        new("zh-CN", "ui.text.logfield.osuiculture.label", "系统语言"),
        new("zh-HK", "ui.text.logfield.osuiculture.label", "系統語言"),

        new("en-US", "ui.text.logfield.framework.label", "Framework"),
        new("ja-JP", "ui.text.logfield.framework.label", "フレームワーク"),
        new("zh-CN", "ui.text.logfield.framework.label", "运行框架"),
        new("zh-HK", "ui.text.logfield.framework.label", "執行框架"),

        new("en-US", "ui.text.logfield.appversion.label", "App version"),
        new("ja-JP", "ui.text.logfield.appversion.label", "アプリバージョン"),
        new("zh-CN", "ui.text.logfield.appversion.label", "程序版本"),
        new("zh-HK", "ui.text.logfield.appversion.label", "程式版本"),

        new("en-US", "ui.text.logfield.loggedat.label", "Log time"),
        new("ja-JP", "ui.text.logfield.loggedat.label", "ログ日時"),
        new("zh-CN", "ui.text.logfield.loggedat.label", "日志时间"),
        new("zh-HK", "ui.text.logfield.loggedat.label", "日誌時間"),

        new("en-US", "ui.text.logfield.loglevel.label", "Log level"),
        new("ja-JP", "ui.text.logfield.loglevel.label", "ログレベル"),
        new("zh-CN", "ui.text.logfield.loglevel.label", "日志级别"),
        new("zh-HK", "ui.text.logfield.loglevel.label", "日誌級別"),

        new("en-US", "ui.text.logfield.logsource.label", "Log source"),
        new("ja-JP", "ui.text.logfield.logsource.label", "ログ出力元"),
        new("zh-CN", "ui.text.logfield.logsource.label", "日志来源"),
        new("zh-HK", "ui.text.logfield.logsource.label", "日誌來源"),

        new("en-US", "ui.text.logfield.logmessage.label", "Log content"),
        new("ja-JP", "ui.text.logfield.logmessage.label", "ログ内容"),
        new("zh-CN", "ui.text.logfield.logmessage.label", "日志内容"),
        new("zh-HK", "ui.text.logfield.logmessage.label", "日誌內容"),

        new("en-US", "ui.text.logfield.exceptiontext.label", "Exception"),
        new("ja-JP", "ui.text.logfield.exceptiontext.label", "例外情報"),
        new("zh-CN", "ui.text.logfield.exceptiontext.label", "异常信息"),
        new("zh-HK", "ui.text.logfield.exceptiontext.label", "異常資訊"),

        new("en-US", "ui.text.logfield.processid.label", "Process ID"),
        new("ja-JP", "ui.text.logfield.processid.label", "プロセスID"),
        new("zh-CN", "ui.text.logfield.processid.label", "进程 ID"),
        new("zh-HK", "ui.text.logfield.processid.label", "處理程序 ID"),

        new("en-US", "ui.text.logfield.threadid.label", "Thread ID"),
        new("ja-JP", "ui.text.logfield.threadid.label", "スレッドID"),
        new("zh-CN", "ui.text.logfield.threadid.label", "线程 ID"),
        new("zh-HK", "ui.text.logfield.threadid.label", "執行緒 ID"),

        new("en-US", "ui.text.logfield.logip.label", "Local IP"),
        new("ja-JP", "ui.text.logfield.logip.label", "ローカルIP"),
        new("zh-CN", "ui.text.logfield.logip.label", "本机 IP"),
        new("zh-HK", "ui.text.logfield.logip.label", "本機 IP"),

        new("en-US", "ui.text.logfield.opermodule.label", "Operation module"),
        new("ja-JP", "ui.text.logfield.opermodule.label", "操作モジュール"),
        new("zh-CN", "ui.text.logfield.opermodule.label", "操作模块"),
        new("zh-HK", "ui.text.logfield.opermodule.label", "操作模組"),

        new("en-US", "ui.text.logfield.operuser.label", "Operator"),
        new("ja-JP", "ui.text.logfield.operuser.label", "操作ユーザー"),
        new("zh-CN", "ui.text.logfield.operuser.label", "操作用户"),
        new("zh-HK", "ui.text.logfield.operuser.label", "操作用戶"),

        new("en-US", "ui.text.logfield.operip.label", "Operation IP"),
        new("ja-JP", "ui.text.logfield.operip.label", "操作IP"),
        new("zh-CN", "ui.text.logfield.operip.label", "操作 IP"),
        new("zh-HK", "ui.text.logfield.operip.label", "操作 IP"),

        new("en-US", "ui.text.logfield.opertime.label", "Operation time"),
        new("ja-JP", "ui.text.logfield.opertime.label", "操作日時"),
        new("zh-CN", "ui.text.logfield.opertime.label", "操作时间"),
        new("zh-HK", "ui.text.logfield.opertime.label", "操作時間"),

        new("en-US", "ui.text.logfield.id.label", "ID"),
        new("ja-JP", "ui.text.logfield.id.label", "ID"),
        new("zh-CN", "ui.text.logfield.id.label", "主键 Id"),
        new("zh-HK", "ui.text.logfield.id.label", "主鍵 Id"),

        new("en-US", "ui.text.i18nkey.label", "Translation key"),
        new("ja-JP", "ui.text.i18nkey.label", "多言語キー"),
        new("zh-CN", "ui.text.i18nkey.label", "多语言键"),
        new("zh-HK", "ui.text.i18nkey.label", "多語言鍵"),

        new("en-US", "ui.text.menuicon.label", "Icon"),
        new("ja-JP", "ui.text.menuicon.label", "アイコン"),
        new("zh-CN", "ui.text.menuicon.label", "图标"),
        new("zh-HK", "ui.text.menuicon.label", "圖示"),

        new("en-US", "ui.text.menulevel.label", "Menu level"),
        new("ja-JP", "ui.text.menulevel.label", "メニュー階層"),
        new("zh-CN", "ui.text.menulevel.label", "菜单层级"),
        new("zh-HK", "ui.text.menulevel.label", "選單層級"),

        new("en-US", "ui.text.menupath.label", "Menu path"),
        new("ja-JP", "ui.text.menupath.label", "メニューパス"),
        new("zh-CN", "ui.text.menupath.label", "菜单路径"),
        new("zh-HK", "ui.text.menupath.label", "選單路徑"),

        new("en-US", "ui.text.isleaf.label", "Is leaf"),
        new("ja-JP", "ui.text.isleaf.label", "葉ノード"),
        new("zh-CN", "ui.text.isleaf.label", "是否叶子"),
        new("zh-HK", "ui.text.isleaf.label", "是否葉子"),

        new("en-US", "ui.text.routepath.label", "Route path"),
        new("ja-JP", "ui.text.routepath.label", "ルートパス"),
        new("zh-CN", "ui.text.routepath.label", "路由路径"),
        new("zh-HK", "ui.text.routepath.label", "路由路徑"),

        new("en-US", "ui.text.isvisible.label", "Visible"),
        new("ja-JP", "ui.text.isvisible.label", "表示"),
        new("zh-CN", "ui.text.isvisible.label", "是否可见"),
        new("zh-HK", "ui.text.isvisible.label", "是否可見"),

        new("en-US", "ui.text.i18nkey.invalid", "Translation key is invalid."),
        new("ja-JP", "ui.text.i18nkey.invalid", "多言語キーが正しくありません。"),
        new("zh-CN", "ui.text.i18nkey.invalid", "多语言键不正确。"),
        new("zh-HK", "ui.text.i18nkey.invalid", "多語言鍵不正確。"),

        new("en-US", "ui.text.menuicon.invalid", "Icon is invalid."),
        new("ja-JP", "ui.text.menuicon.invalid", "アイコンが正しくありません。"),
        new("zh-CN", "ui.text.menuicon.invalid", "图标不正确。"),
        new("zh-HK", "ui.text.menuicon.invalid", "圖示不正確。"),

        new("en-US", "ui.text.routepath.invalid", "Route path is invalid."),
        new("ja-JP", "ui.text.routepath.invalid", "ルートパスが正しくありません。"),
        new("zh-CN", "ui.text.routepath.invalid", "路由路径不正确。"),
        new("zh-HK", "ui.text.routepath.invalid", "路由路徑不正確。"),

        new("en-US", "ui.text.isvisible.invalid", "Visible must be 0 or 1."),
        new("ja-JP", "ui.text.isvisible.invalid", "表示は 0 または 1 のみです。"),
        new("zh-CN", "ui.text.isvisible.invalid", "是否可见只能是 0 或 1。"),
        new("zh-HK", "ui.text.isvisible.invalid", "是否可見只能是 0 或 1。"),

        new("en-US", "ui.text.sortorder.invalid", "Sort order is invalid."),
        new("ja-JP", "ui.text.sortorder.invalid", "並び順が正しくありません。"),
        new("zh-CN", "ui.text.sortorder.invalid", "排序号不正确。"),
        new("zh-HK", "ui.text.sortorder.invalid", "排序號不正確。"),

        new("en-US", "ui.text.module.invalid", "Module is not in the dictionary."),
        new("ja-JP", "ui.text.module.invalid", "モジュールが辞書にありません。"),
        new("zh-CN", "ui.text.module.invalid", "模块不在字典内。"),
        new("zh-HK", "ui.text.module.invalid", "模組不在字典內。"),

        new("en-US", "ui.text.formpage.label", "Page {page}"),
        new("ja-JP", "ui.text.formpage.label", "{page} ページ"),
        new("zh-CN", "ui.text.formpage.label", "第 {page} 页"),
        new("zh-HK", "ui.text.formpage.label", "第 {page} 頁"),

        new("en-US", "ui.text.formpage.hint", "Switch to the fields on page {page}"),
        new("ja-JP", "ui.text.formpage.hint", "{page} ページの項目に切り替える"),
        new("zh-CN", "ui.text.formpage.hint", "切换到第 {page} 页的字段"),
        new("zh-HK", "ui.text.formpage.hint", "切換到第 {page} 頁的欄位"),

        new("en-US", "ui.text.msgimportstepdownload.message", "Download the template first."),
        new("ja-JP", "ui.text.msgimportstepdownload.message", "まずテンプレートをダウンロードしてください。"),
        new("zh-CN", "ui.text.msgimportstepdownload.message", "请先下载模板。"),
        new("zh-HK", "ui.text.msgimportstepdownload.message", "請先下載模板。"),

        new("en-US", "ui.text.msgimportstepfill.message", "Fill it in by header, then upload Excel."),
        new("ja-JP", "ui.text.msgimportstepfill.message", "ヘッダーに従って入力後、Excelをアップロードしてください。"),
        new("zh-CN", "ui.text.msgimportstepfill.message", "按表头填写后再上传 Excel。"),
        new("zh-HK", "ui.text.msgimportstepfill.message", "按表頭填寫後再上傳 Excel。"),

        new("en-US", "ui.text.msgconnectivitytestedonly.message", "Only connectivity was tested."),
        new("ja-JP", "ui.text.msgconnectivitytestedonly.message", "接続テストのみ実行しました。"),
        new("zh-CN", "ui.text.msgconnectivitytestedonly.message", "本次仅测试连通性。"),
        new("zh-HK", "ui.text.msgconnectivitytestedonly.message", "本次僅測試連通性。"),

        new("en-US", "ui.text.msgdbnotinitialized.message", "The database was not initialized."),
        new("ja-JP", "ui.text.msgdbnotinitialized.message", "データベースの初期化は行っていません。"),
        new("zh-CN", "ui.text.msgdbnotinitialized.message", "未执行数据库初始化。"),
        new("zh-HK", "ui.text.msgdbnotinitialized.message", "未執行資料庫初始化。"),

        new("en-US", "ui.text.msgbusinessdataupsert.message", "This adds or updates business data."),
        new("ja-JP", "ui.text.msgbusinessdataupsert.message", "この操作により、ビジネスデータが追加または更新されます。"),
        new("zh-CN", "ui.text.msgbusinessdataupsert.message", "此操作会新增或更新业务数据。"),
        new("zh-HK", "ui.text.msgbusinessdataupsert.message", "此操作會新增或更新業務資料。"),

        new("en-US", "ui.text.msgecndataoverwritten.message", "Data for matching ECNs is overwritten."),
        new("ja-JP", "ui.text.msgecndataoverwritten.message", "対応する設計変更番号のデータは上書きされます。"),
        new("zh-CN", "ui.text.msgecndataoverwritten.message", "对应设变号的设变数据会被覆盖。"),
        new("zh-HK", "ui.text.msgecndataoverwritten.message", "對應設變號的設變資料會被覆蓋。"),

        new("en-US", "ui.text.msgdbwillnotinitialize.message", "The database will not be initialized."),
        new("ja-JP", "ui.text.msgdbwillnotinitialize.message", "データベースの初期化は行いません。"),
        new("zh-CN", "ui.text.msgdbwillnotinitialize.message", "不会执行数据库初始化。"),
        new("zh-HK", "ui.text.msgdbwillnotinitialize.message", "不會執行資料庫初始化。"),

        new("en-US", "ui.text.msgimportfailedcount.message", "{count} record(s) failed to import."),
        new("ja-JP", "ui.text.msgimportfailedcount.message", "{count} 件のレコードのインポートに失敗しました。"),
        new("zh-CN", "ui.text.msgimportfailedcount.message", "有 {count} 条记录导入失败。"),
        new("zh-HK", "ui.text.msgimportfailedcount.message", "有 {count} 筆記錄匯入失敗。"),

        new("en-US", "ui.text.msgimportfixandretry.message", "Fix the errors above and import again."),
        new("ja-JP", "ui.text.msgimportfixandretry.message", "上記のエラーを修正して再度インポートしてください。"),
        new("zh-CN", "ui.text.msgimportfixandretry.message", "请按上述错误修正后重新导入。"),
        new("zh-HK", "ui.text.msgimportfixandretry.message", "請按上述錯誤修正後重新匯入。"),

        new("en-US", "ui.text.msgsettingsapplyafterrestart.message", "Settings apply after program restart."),
        new("ja-JP", "ui.text.msgsettingsapplyafterrestart.message", "設定はプログラムの再起動後に有効になります。"),
        new("zh-CN", "ui.text.msgsettingsapplyafterrestart.message", "配置将在重启程序后生效。"),
        new("zh-HK", "ui.text.msgsettingsapplyafterrestart.message", "設定將在重新啟動程式後生效。"),

        new("en-US", "ui.text.dialogadvancedquery.title", "Advanced Query"),
        new("ja-JP", "ui.text.dialogadvancedquery.title", "詳細検索"),
        new("zh-CN", "ui.text.dialogadvancedquery.title", "高级查询"),
        new("zh-HK", "ui.text.dialogadvancedquery.title", "進階查詢"),

        new("en-US", "ui.text.dialogimportdone.success", "Import completed"),
        new("ja-JP", "ui.text.dialogimportdone.success", "インポートが完了しました"),
        new("zh-CN", "ui.text.dialogimportdone.success", "导入完成"),
        new("zh-HK", "ui.text.dialogimportdone.success", "匯入完成"),

        new("en-US", "ui.text.dialogimportpartial.error", "Import completed with errors"),
        new("ja-JP", "ui.text.dialogimportpartial.error", "インポートが完了しましたが、エラーがあります"),
        new("zh-CN", "ui.text.dialogimportpartial.error", "导入完成，部分记录导入失败"),
        new("zh-HK", "ui.text.dialogimportpartial.error", "匯入完成，部分記錄匯入失敗"),

        new("en-US", "ui.text.dialogimportnone.error", "Import failed. No records were imported."),
        new("ja-JP", "ui.text.dialogimportnone.error", "インポートに失敗しました。取り込まれたレコードはありません。"),
        new("zh-CN", "ui.text.dialogimportnone.error", "导入失败，没有记录导入成功"),
        new("zh-HK", "ui.text.dialogimportnone.error", "匯入失敗，沒有記錄匯入成功"),

        new("en-US", "ui.text.dialogimporttotal.label", "Total"),
        new("ja-JP", "ui.text.dialogimporttotal.label", "合計"),
        new("zh-CN", "ui.text.dialogimporttotal.label", "共有"),
        new("zh-HK", "ui.text.dialogimporttotal.label", "共有"),

        new("en-US", "ui.text.dialogimporterrors.label", "Error details"),
        new("ja-JP", "ui.text.dialogimporterrors.label", "エラー詳細"),
        new("zh-CN", "ui.text.dialogimporterrors.label", "错误明细"),
        new("zh-HK", "ui.text.dialogimporterrors.label", "錯誤明細"),

        new("en-US", "ui.text.dialogimporterrorslimit.message", "Only the first {count} errors are shown."),
        new("ja-JP", "ui.text.dialogimporterrorslimit.message", "エラーは先頭の {count} 件のみ表示しています。"),
        new("zh-CN", "ui.text.dialogimporterrorslimit.message", "仅显示前 {count} 条错误。"),
        new("zh-HK", "ui.text.dialogimporterrorslimit.message", "僅顯示前 {count} 條錯誤。"),

        new("en-US", "ui.text.importrowerror.fragment", "Row {row}: "),
        new("ja-JP", "ui.text.importrowerror.fragment", "{row} 行目："),
        new("zh-CN", "ui.text.importrowerror.fragment", "第 {row} 行："),
        new("zh-HK", "ui.text.importrowerror.fragment", "第 {row} 行："),

        new("en-US", "ui.text.importrowcolumnsshort.invalid", "Row {row} does not have enough columns."),
        new("ja-JP", "ui.text.importrowcolumnsshort.invalid", "{row} 行目の列数が不足しています。"),
        new("zh-CN", "ui.text.importrowcolumnsshort.invalid", "第 {row} 行列数不足。"),
        new("zh-HK", "ui.text.importrowcolumnsshort.invalid", "第 {row} 行列數不足。"),

        new("en-US", "ui.text.enterusercode.required", "Please enter a valid user code."),
        new("ja-JP", "ui.text.enterusercode.required", "正しいユーザーコードを入力してください。"),
        new("zh-CN", "ui.text.enterusercode.required", "请输入正确的用户编码。"),
        new("zh-HK", "ui.text.enterusercode.required", "請輸入正確的用戶編碼。"),

        new("en-US", "ui.text.usercodeempty.required", "User code cannot be empty."),
        new("ja-JP", "ui.text.usercodeempty.required", "ユーザーコードは空にできません。"),
        new("zh-CN", "ui.text.usercodeempty.required", "用户编码不能为空。"),
        new("zh-HK", "ui.text.usercodeempty.required", "用戶編碼不能為空。"),

        new("en-US", "ui.text.usercodeandrolecodeempty.required", "User code and role code cannot be empty."),
        new("ja-JP", "ui.text.usercodeandrolecodeempty.required", "ユーザーコードとロールコードは空にできません。"),
        new("zh-CN", "ui.text.usercodeandrolecodeempty.required", "用户编码和角色编码不能为空。"),
        new("zh-HK", "ui.text.usercodeandrolecodeempty.required", "用戶編碼和角色編碼不能為空。"),

        new("en-US", "ui.text.usercodespecialchars.invalid", "User code contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.usercodespecialchars.invalid", "ユーザーコードに特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.usercodespecialchars.invalid", "用户编码包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.usercodespecialchars.invalid", "用戶編碼包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.selectyesorno.required", "Please select Yes or No."),
        new("ja-JP", "ui.text.selectyesorno.required", "「はい」または「いいえ」を選択してください。"),
        new("zh-CN", "ui.text.selectyesorno.required", "请先选择是或否。"),
        new("zh-HK", "ui.text.selectyesorno.required", "請先選擇是或否。"),

        new("en-US", "ui.text.menutypeallowed.invalid", "Menu type must be Directory, Menu, or Button."),
        new("ja-JP", "ui.text.menutypeallowed.invalid", "メニューの種類はディレクトリ、メニュー、ボタンのいずれかにしてください。"),
        new("zh-CN", "ui.text.menutypeallowed.invalid", "菜单类型必须是目录、菜单或按钮。"),
        new("zh-HK", "ui.text.menutypeallowed.invalid", "選單類型必須是目錄、選單或按鈕。"),

        new("en-US", "ui.text.excelheadermismatch.invalid", "The Excel header does not match the import template."),
        new("ja-JP", "ui.text.excelheadermismatch.invalid", "Excel のヘッダーがインポートテンプレートと一致しません。"),
        new("zh-CN", "ui.text.excelheadermismatch.invalid", "Excel 表头与导入模板不一致。"),
        new("zh-HK", "ui.text.excelheadermismatch.invalid", "Excel 表頭與匯入範本不一致。"),

        new("en-US", "ui.text.databasepasswordempty.required", "Database password cannot be empty."),
        new("ja-JP", "ui.text.databasepasswordempty.required", "データベースのパスワードは空にできません。"),
        new("zh-CN", "ui.text.databasepasswordempty.required", "数据库密码不能为空。"),
        new("zh-HK", "ui.text.databasepasswordempty.required", "資料庫密碼不能為空。"),

        new("en-US", "ui.text.inputtoolong.invalid", "{field} cannot exceed {limit} characters."),
        new("ja-JP", "ui.text.inputtoolong.invalid", "{field}は{limit}文字を超えることはできません。"),
        new("zh-CN", "ui.text.inputtoolong.invalid", "{field}长度不能超过 {limit}。"),
        new("zh-HK", "ui.text.inputtoolong.invalid", "{field}長度不能超過 {limit}。"),

        new("en-US", "ui.text.inputuimarkup.invalid", "{field} contains markup that is not allowed."),
        new("ja-JP", "ui.text.inputuimarkup.invalid", "{field}に許可されていないマークアップが含まれています。"),
        new("zh-CN", "ui.text.inputuimarkup.invalid", "{field}包含不允许的界面标记。"),
        new("zh-HK", "ui.text.inputuimarkup.invalid", "{field}包含不允許的介面標記。"),

        new("en-US", "ui.text.inputempty.required", "{field} cannot be empty."),
        new("ja-JP", "ui.text.inputempty.required", "{field}は空にできません。"),
        new("zh-CN", "ui.text.inputempty.required", "{field}不能为空。"),
        new("zh-HK", "ui.text.inputempty.required", "{field}不能為空。"),

        new("en-US", "ui.text.inputcommand.invalid", "{field} contains a command fragment that is not allowed."),
        new("ja-JP", "ui.text.inputcommand.invalid", "{field}に許可されていないコマンド断片が含まれています。"),
        new("zh-CN", "ui.text.inputcommand.invalid", "{field}包含不允许的命令片段。"),
        new("zh-HK", "ui.text.inputcommand.invalid", "{field}包含不允許的命令片段。"),

        new("en-US", "ui.text.usercodelength20.invalid", "User code cannot exceed 20 characters"),
        new("ja-JP", "ui.text.usercodelength20.invalid", "ユーザーコードは20文字を超えることはできません"),
        new("zh-CN", "ui.text.usercodelength20.invalid", "用户编码长度不能超过20个字符"),
        new("zh-HK", "ui.text.usercodelength20.invalid", "用戶編碼長度不能超過20個字元"),

        new("en-US", "ui.text.rememberloginuserchecked.message", "User code will auto-fill on next startup"),
        new("ja-JP", "ui.text.rememberloginuserchecked.message", "次回起動時にユーザーコードを自動入力します"),
        new("zh-CN", "ui.text.rememberloginuserchecked.message", "下次启动将自动填入用户编码"),
        new("zh-HK", "ui.text.rememberloginuserchecked.message", "下次啟動將自動填入用戶編碼"),

        new("en-US", "ui.text.rememberloginusercancelled.message", "Must re-enter user code on next startup"),
        new("ja-JP", "ui.text.rememberloginusercancelled.message", "次回起動時にユーザーコードを再入力する必要があります"),
        new("zh-CN", "ui.text.rememberloginusercancelled.message", "下次启动需要重新输入用户编码"),
        new("zh-HK", "ui.text.rememberloginusercancelled.message", "下次啟動需要重新輸入用戶編碼"),

        new("en-US", "ui.text.dialoginfo.title", "Information"),
        new("ja-JP", "ui.text.dialoginfo.title", "お知らせ"),
        new("zh-CN", "ui.text.dialoginfo.title", "提示"),
        new("zh-HK", "ui.text.dialoginfo.title", "提示"),

        new("en-US", "ui.text.dialognotice.title", "Notice"),
        new("ja-JP", "ui.text.dialognotice.title", "注意"),
        new("zh-CN", "ui.text.dialognotice.title", "注意"),
        new("zh-HK", "ui.text.dialognotice.title", "注意"),

        new("en-US", "ui.text.dialogwarning.title", "Warning"),
        new("ja-JP", "ui.text.dialogwarning.title", "警告"),
        new("zh-CN", "ui.text.dialogwarning.title", "警告"),
        new("zh-HK", "ui.text.dialogwarning.title", "警告"),

        new("en-US", "ui.text.dialogcreate.title", "Add"),
        new("ja-JP", "ui.text.dialogcreate.title", "新規追加"),
        new("zh-CN", "ui.text.dialogcreate.title", "新增"),
        new("zh-HK", "ui.text.dialogcreate.title", "新增"),

        new("en-US", "ui.text.dialogedit.title", "Edit"),
        new("ja-JP", "ui.text.dialogedit.title", "編集"),
        new("zh-CN", "ui.text.dialogedit.title", "编辑"),
        new("zh-HK", "ui.text.dialogedit.title", "編輯"),

        new("en-US", "ui.text.dialogdelete.title", "Delete"),
        new("ja-JP", "ui.text.dialogdelete.title", "削除"),
        new("zh-CN", "ui.text.dialogdelete.title", "删除"),
        new("zh-HK", "ui.text.dialogdelete.title", "刪除"),

        new("en-US", "ui.text.dialogassign.title", "Assign"),
        new("ja-JP", "ui.text.dialogassign.title", "割り当て"),
        new("zh-CN", "ui.text.dialogassign.title", "分配"),
        new("zh-HK", "ui.text.dialogassign.title", "分配"),

        new("en-US", "ui.text.dialogimport.title", "Import"),
        new("ja-JP", "ui.text.dialogimport.title", "インポート"),
        new("zh-CN", "ui.text.dialogimport.title", "导入"),
        new("zh-HK", "ui.text.dialogimport.title", "匯入"),

        new("en-US", "ui.text.dialogexport.title", "Export"),
        new("ja-JP", "ui.text.dialogexport.title", "エクスポート"),
        new("zh-CN", "ui.text.dialogexport.title", "导出"),
        new("zh-HK", "ui.text.dialogexport.title", "匯出"),

        new("en-US", "ui.text.dialogdownload.title", "Download"),
        new("ja-JP", "ui.text.dialogdownload.title", "ダウンロード"),
        new("zh-CN", "ui.text.dialogdownload.title", "下载"),
        new("zh-HK", "ui.text.dialogdownload.title", "下載"),

        new("en-US", "ui.text.dialogsync.title", "Sync"),
        new("ja-JP", "ui.text.dialogsync.title", "同期"),
        new("zh-CN", "ui.text.dialogsync.title", "同步"),
        new("zh-HK", "ui.text.dialogsync.title", "同步"),

        new("en-US", "ui.text.dialoglicense.title", "License"),
        new("ja-JP", "ui.text.dialoglicense.title", "ライセンス"),
        new("zh-CN", "ui.text.dialoglicense.title", "许可"),
        new("zh-HK", "ui.text.dialoglicense.title", "許可"),

        new("en-US", "ui.text.dialogterms.title", "Terms"),
        new("ja-JP", "ui.text.dialogterms.title", "利用規約"),
        new("zh-CN", "ui.text.dialogterms.title", "条款"),
        new("zh-HK", "ui.text.dialogterms.title", "條款"),

        new("en-US", "ui.text.dialogdeleteirreversible.message", "Deleted data cannot be recovered."),
        new("ja-JP", "ui.text.dialogdeleteirreversible.message", "削除後は復元できません。"),
        new("zh-CN", "ui.text.dialogdeleteirreversible.message", "删除后不可恢复。"),
        new("zh-HK", "ui.text.dialogdeleteirreversible.message", "刪除後不可恢復。"),

        new("en-US", "ui.text.dialogrowcount.label", "Records"),
        new("ja-JP", "ui.text.dialogrowcount.label", "件数"),
        new("zh-CN", "ui.text.dialogrowcount.label", "笔数"),
        new("zh-HK", "ui.text.dialogrowcount.label", "筆數"),

        new("en-US", "ui.text.dialogfilepath.label", "File path"),
        new("ja-JP", "ui.text.dialogfilepath.label", "ファイルパス"),
        new("zh-CN", "ui.text.dialogfilepath.label", "文件路径"),
        new("zh-HK", "ui.text.dialogfilepath.label", "檔案路徑"),

        new("en-US", "ui.text.dialogversion.label", "Version"),
        new("ja-JP", "ui.text.dialogversion.label", "バージョン"),
        new("zh-CN", "ui.text.dialogversion.label", "版本"),
        new("zh-HK", "ui.text.dialogversion.label", "版本"),

        new("en-US", "ui.text.dialogconfigsaved.success", "Database settings saved"),
        new("ja-JP", "ui.text.dialogconfigsaved.success", "データベース設定を保存しました"),
        new("zh-CN", "ui.text.dialogconfigsaved.success", "数据库配置已保存"),
        new("zh-HK", "ui.text.dialogconfigsaved.success", "資料庫設定已儲存"),

        new("en-US", "ui.text.dialogdbpasswordupdated.success", "Database password updated"),
        new("ja-JP", "ui.text.dialogdbpasswordupdated.success", "データベースパスワードを更新しました"),
        new("zh-CN", "ui.text.dialogdbpasswordupdated.success", "数据库密码已更新"),
        new("zh-HK", "ui.text.dialogdbpasswordupdated.success", "資料庫密碼已更新"),

        new("en-US", "ui.text.about.hint", "View information about this program"),
        new("ja-JP", "ui.text.about.hint", "このプログラムの情報を表示"),
        new("zh-CN", "ui.text.about.hint", "查看关于本程序的信息"),
        new("zh-HK", "ui.text.about.hint", "查看關於本程式的資訊"),
        new("en-US", "ui.text.about.message", "About"),
        new("ja-JP", "ui.text.about.message", "概要"),
        new("zh-CN", "ui.text.about.message", "关于"),
        new("zh-HK", "ui.text.about.message", "關於"),

        new("en-US", "ui.text.abouttheprogram.message", "About this program"),
        new("ja-JP", "ui.text.abouttheprogram.message", "プログラムについて"),
        new("zh-CN", "ui.text.abouttheprogram.message", "关于程序"),
        new("zh-HK", "ui.text.abouttheprogram.message", "關於程式"),

        new("en-US", "ui.text.aboutthissoftware.message", "About this software"),
        new("ja-JP", "ui.text.aboutthissoftware.message", "このソフトウェアについて"),
        new("zh-CN", "ui.text.aboutthissoftware.message", "关于本软件"),
        new("zh-HK", "ui.text.aboutthissoftware.message", "關於本軟件"),

        new("en-US", "ui.text.accordingtofixedwidthlayout.message", "According to fixed width layout"),
        new("ja-JP", "ui.text.accordingtofixedwidthlayout.message", "固定幅レイアウトによる"),
        new("zh-CN", "ui.text.accordingtofixedwidthlayout.message", "按固定宽 layout"),
        new("zh-HK", "ui.text.accordingtofixedwidthlayout.message", "按固定寬 layout"),

        new("en-US", "ui.text.add.message", "Add"),
        new("ja-JP", "ui.text.add.message", "追加"),
        new("zh-CN", "ui.text.add.message", "移入"),
        new("zh-HK", "ui.text.add.message", "移入"),

        new("en-US", "ui.text.addedtothemaintableresultheaderinsertedn0.message", "Added to the Header: {result.HeaderInserted:N0}"),
        new("ja-JP", "ui.text.addedtothemaintableresultheaderinsertedn0.message", "ヘッダに追加：{result.HeaderInserted:N0}"),
        new("zh-CN", "ui.text.addedtothemaintableresultheaderinsertedn0.message", "主表新增：{result.HeaderInserted:N0}"),
        new("zh-HK", "ui.text.addedtothemaintableresultheaderinsertedn0.message", "主表新增：{result.HeaderInserted:N0}"),

        new("en-US", "ui.text.addnewnumberchange.message", "Add engineering change number"),
        new("ja-JP", "ui.text.addnewnumberchange.message", "設計変更番号を追加"),
        new("zh-CN", "ui.text.addnewnumberchange.message", "新增设变号"),
        new("zh-HK", "ui.text.addnewnumberchange.message", "新增設變號"),

        new("en-US", "ui.text.addnewperms.message", "Add Menu"),
        new("ja-JP", "ui.text.addnewperms.message", "メニュー新規作成"),
        new("zh-CN", "ui.text.addnewperms.message", "新增系统菜单"),
        new("zh-HK", "ui.text.addnewperms.message", "新增系統選單"),

        new("en-US", "ui.text.addnewrole.message", "Add role"),
        new("ja-JP", "ui.text.addnewrole.message", "ロール新規作成"),
        new("zh-CN", "ui.text.addnewrole.message", "新增角色"),
        new("zh-HK", "ui.text.addnewrole.message", "新增角色"),

        new("en-US", "ui.text.addnewuser.message", "Add user"),
        new("ja-JP", "ui.text.addnewuser.message", "ユーザ新規作成"),
        new("zh-CN", "ui.text.addnewuser.message", "新增用户"),
        new("zh-HK", "ui.text.addnewuser.message", "新增用戶"),

        new("en-US", "ui.text.addnewuserrole.message", "Add user Roles"),
        new("ja-JP", "ui.text.addnewuserrole.message", "ユーザーロール新規作成"),
        new("zh-CN", "ui.text.addnewuserrole.message", "新增角色用户"),
        new("zh-HK", "ui.text.addnewuserrole.message", "新增角色用戶"),

        new("en-US", "ui.text.addtotheheaderandupdate.message", "Add {result.HeaderInserted} to the Header and update {result.HeaderUpdated};"),
        new("ja-JP", "ui.text.addtotheheaderandupdate.message", "ヘッダに{result.HeaderInserted}を追加し、{result.HeaderUpdated}を更新します。"),
        new("zh-CN", "ui.text.addtotheheaderandupdate.message", "主表新增 {result.HeaderInserted}，更新 {result.HeaderUpdated}；"),
        new("zh-HK", "ui.text.addtotheheaderandupdate.message", "主表新增 {result.HeaderInserted}，更新 {result.HeaderUpdated}；"),

        new("en-US", "ui.text.addroleperms.message", "Add Role Menuss"),
        new("ja-JP", "ui.text.addroleperms.message", "ロールメニュー新規作成"),
        new("zh-CN", "ui.text.addroleperms.message", "新增角色菜单"),
        new("zh-HK", "ui.text.addroleperms.message", "新增角色選單"),

        new("en-US", "ui.text.admincannotbedeleted.message", "Admin cannot be deleted."),
        new("ja-JP", "ui.text.admincannotbedeleted.message", "adminは削除できません。"),
        new("zh-CN", "ui.text.admincannotbedeleted.message", "admin 不能删除。"),
        new("zh-HK", "ui.text.admincannotbedeleted.message", "admin 不能刪除。"),

        new("en-US", "ui.text.admincannotbedisabled.message", "Admin cannot be disabled."),
        new("ja-JP", "ui.text.admincannotbedisabled.message", "adminは無効にできません。"),
        new("zh-CN", "ui.text.admincannotbedisabled.message", "admin 不能停用。"),
        new("zh-HK", "ui.text.admincannotbedisabled.message", "admin 不能停用。"),

        new("en-US", "ui.text.administrator.message", "Administrator"),
        new("ja-JP", "ui.text.administrator.message", "管理者"),
        new("zh-CN", "ui.text.administrator.message", "管理员"),
        new("zh-HK", "ui.text.administrator.message", "管理員"),

        new("en-US", "ui.text.adminmustmaintainthesuperuserrole.message", "Admin must maintain the superUser Roles."),
        new("ja-JP", "ui.text.adminmustmaintainthesuperuserrole.message", "adminはスーパーユーザーの役割を維持する必要があります。"),
        new("zh-CN", "ui.text.adminmustmaintainthesuperuserrole.message", "admin 必须保持超级角色用户。"),
        new("zh-HK", "ui.text.adminmustmaintainthesuperuserrole.message", "admin 必須保持超級角色用戶。"),

        new("en-US", "ui.text.advancedquery.hint", "Open advanced query conditions"),
        new("ja-JP", "ui.text.advancedquery.hint", "詳細検索条件を開く"),
        new("zh-CN", "ui.text.advancedquery.hint", "打开高级查询条件"),
        new("zh-HK", "ui.text.advancedquery.hint", "開啟進階查詢條件"),

        new("en-US", "ui.text.afterlogginginloadsystemuserssystemroles.message", "After logging in, load system users, system roles, system menus, User Roless and Role Menuss."),
        new("ja-JP", "ui.text.afterlogginginloadsystemuserssystemroles.message", "ログイン後、システムユーザー、システムロール、システムメニュー、ユーザーロール、およびロールメニューを読み込みます。"),
        new("zh-CN", "ui.text.afterlogginginloadsystemuserssystemroles.message", "登录后加载系统用户、系统角色、系统菜单、用户角色与角色菜单。"),
        new("zh-HK", "ui.text.afterlogginginloadsystemuserssystemroles.message", "登入後載入系統用戶、系統角色、系統選單、用戶角色與角色選單。"),

        new("en-US", "ui.text.all.hint", "Export all records"),
        new("ja-JP", "ui.text.all.hint", "すべてのレコードをエクスポート"),
        new("zh-CN", "ui.text.all.hint", "导出全部记录"),
        new("zh-HK", "ui.text.all.hint", "匯出全部記錄"),

        new("en-US", "ui.text.all.message", "(all)"),
        new("ja-JP", "ui.text.all.message", "(全員)"),
        new("zh-CN", "ui.text.all.message", "(全部)"),
        new("zh-HK", "ui.text.all.message", "(全部)"),

        new("en-US", "ui.text.all2.message", "All"),
        new("ja-JP", "ui.text.all2.message", "すべて"),
        new("zh-CN", "ui.text.all2.message", "全部"),
        new("zh-HK", "ui.text.all2.message", "全部"),

        new("en-US", "ui.text.all3.message", "All("),
        new("ja-JP", "ui.text.all3.message", "すべて("),
        new("zh-CN", "ui.text.all3.message", "全部("),
        new("zh-HK", "ui.text.all3.message", "全部("),

        new("en-US", "ui.text.allocate.label", "Allocate"),
        new("ja-JP", "ui.text.allocate.label", "割当"),
        new("zh-CN", "ui.text.allocate.label", "分配"),
        new("zh-HK", "ui.text.allocate.label", "分配"),
        new("en-US", "ui.text.allocate.message", "Allocate"),
        new("ja-JP", "ui.text.allocate.message", "割当"),
        new("zh-CN", "ui.text.allocate.message", "分配"),
        new("zh-HK", "ui.text.allocate.message", "分配"),

        new("en-US", "ui.text.allow.label", "Allow"),
        new("ja-JP", "ui.text.allow.label", "許可"),
        new("zh-CN", "ui.text.allow.label", "允许"),
        new("zh-HK", "ui.text.allow.label", "允許"),

        new("en-US", "ui.text.allperms.message", "All menus"),
        new("ja-JP", "ui.text.allperms.message", "すべてのメニュー"),
        new("zh-CN", "ui.text.allperms.message", "全部菜单"),
        new("zh-HK", "ui.text.allperms.message", "全部選單"),

        new("en-US", "ui.text.allpermscannotbedeleted.message", "All menus cannot be deleted."),
        new("ja-JP", "ui.text.allpermscannotbedeleted.message", "すべてのメニューは削除できません。"),
        new("zh-CN", "ui.text.allpermscannotbedeleted.message", "全部菜单不能删除。"),
        new("zh-HK", "ui.text.allpermscannotbedeleted.message", "全部選單不能刪除。"),

        new("en-US", "ui.text.applicationinfo.label", "Application"),
        new("ja-JP", "ui.text.applicationinfo.label", "アプリケーション"),
        new("zh-CN", "ui.text.applicationinfo.label", "程序信息"),
        new("zh-HK", "ui.text.applicationinfo.label", "程式資訊"),

        new("en-US", "ui.text.applicationusernameforpermissionassignment.hint", "Application user code for permission assignment"),
        new("ja-JP", "ui.text.applicationusernameforpermissionassignment.hint", "権限割当に使用するアプリケーションユーザーコード"),
        new("zh-CN", "ui.text.applicationusernameforpermissionassignment.hint", "应用用户编码，用于权限分配"),
        new("zh-HK", "ui.text.applicationusernameforpermissionassignment.hint", "應用用戶編碼，用於權限分配"),

        new("en-US", "ui.text.architecture.label", "Architecture"),
        new("ja-JP", "ui.text.architecture.label", "構造"),
        new("zh-CN", "ui.text.architecture.label", "架构"),
        new("zh-HK", "ui.text.architecture.label", "架構"),
        new("en-US", "ui.text.arrangementinstructions.message", "Arrangement instructions"),
        new("ja-JP", "ui.text.arrangementinstructions.message", "手配指示"),
        new("zh-CN", "ui.text.arrangementinstructions.message", "安排指示"),
        new("zh-HK", "ui.text.arrangementinstructions.message", "安排指示"),

        new("en-US", "ui.text.arrangementinstructionscontainsspeci.invalid", "Arrangement instructions contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.arrangementinstructionscontainsspeci.invalid", "手配指示に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.arrangementinstructionscontainsspeci.invalid", "安排指示包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.arrangementinstructionscontainsspeci.invalid", "安排指示包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.article.fragment", " records."),
        new("ja-JP", "ui.text.article.fragment", " 件。"),
        new("zh-CN", "ui.text.article.fragment", " 条。"),
        new("zh-HK", "ui.text.article.fragment", " 條。"),

        new("en-US", "ui.text.article2.fragment", " records:"),
        new("ja-JP", "ui.text.article2.fragment", " 件："),
        new("zh-CN", "ui.text.article2.fragment", " 条："),
        new("zh-HK", "ui.text.article2.fragment", " 條："),

        new("en-US", "ui.text.articleauthority.fragment", " records, system menus "),
        new("ja-JP", "ui.text.articleauthority.fragment", " 件、システムメニュー "),
        new("zh-CN", "ui.text.articleauthority.fragment", " 条，系统菜单 "),
        new("zh-HK", "ui.text.articleauthority.fragment", " 條，系統選單 "),

        new("en-US", "ui.text.articleroleperms.fragment", " records, Role Menuss "),
        new("ja-JP", "ui.text.articleroleperms.fragment", " 件、ロールメニュー "),
        new("zh-CN", "ui.text.articleroleperms.fragment", " 条，角色菜单 "),
        new("zh-HK", "ui.text.articleroleperms.fragment", " 條，角色選單 "),

        new("en-US", "ui.text.assignedperms.message", "Assigned system menus:"),
        new("ja-JP", "ui.text.assignedperms.message", "割当済みシステムメニュー："),
        new("zh-CN", "ui.text.assignedperms.message", "已分配系统菜单："),
        new("zh-HK", "ui.text.assignedperms.message", "已分配系統選單："),

        new("en-US", "ui.text.assignedroleperms.message", "Assigned Role Menuss:"),
        new("ja-JP", "ui.text.assignedroleperms.message", "割当済みロールメニュー："),
        new("zh-CN", "ui.text.assignedroleperms.message", "已分配角色菜单："),
        new("zh-HK", "ui.text.assignedroleperms.message", "已分配角色選單："),

        new("en-US", "ui.text.assignedroles.message", "Assigned roles:"),
        new("ja-JP", "ui.text.assignedroles.message", "割当済みロール："),
        new("zh-CN", "ui.text.assignedroles.message", "已分配角色："),
        new("zh-HK", "ui.text.assignedroles.message", "已分配角色："),

        new("en-US", "ui.text.assignedusers.message", "Assigned users:"),
        new("ja-JP", "ui.text.assignedusers.message", "割当済みユーザー："),
        new("zh-CN", "ui.text.assignedusers.message", "已分配用户："),
        new("zh-HK", "ui.text.assignedusers.message", "已分配用戶："),

        new("en-US", "ui.text.assignperms.hint", "Assign system menus to the selected role"),
        new("ja-JP", "ui.text.assignperms.hint", "選択したロールにシステムメニューを割り当て"),
        new("zh-CN", "ui.text.assignperms.hint", "为所选角色分配系统菜单"),
        new("zh-HK", "ui.text.assignperms.hint", "為所選角色分配系統選單"),

        new("en-US", "ui.text.assignperms.message", "Assign system menus"),
        new("ja-JP", "ui.text.assignperms.message", "システムメニュー割当"),
        new("zh-CN", "ui.text.assignperms.message", "分配系统菜单"),
        new("zh-HK", "ui.text.assignperms.message", "分配系統選單"),

        new("en-US", "ui.text.assignroleperms.message", "Assign Role Menuss"),
        new("ja-JP", "ui.text.assignroleperms.message", "ロールメニュー割当"),
        new("zh-CN", "ui.text.assignroleperms.message", "分配角色菜单"),
        new("zh-HK", "ui.text.assignroleperms.message", "分配角色選單"),

        new("en-US", "ui.text.assignroles.hint", "Assign roles to the selected user"),
        new("ja-JP", "ui.text.assignroles.hint", "選択したユーザーにロールを割り当て"),
        new("zh-CN", "ui.text.assignroles.hint", "为所选用户分配角色"),
        new("zh-HK", "ui.text.assignroles.hint", "為所選用戶分配角色"),

        new("en-US", "ui.text.assignroles.message", "Assign roles"),
        new("ja-JP", "ui.text.assignroles.message", "役割割当"),
        new("zh-CN", "ui.text.assignroles.message", "分配角色"),
        new("zh-HK", "ui.text.assignroles.message", "分配角色"),

        new("en-US", "ui.text.assignusers.hint", "Assign users to the selected role"),
        new("ja-JP", "ui.text.assignusers.hint", "選択したロールにユーザーを割り当て"),
        new("zh-CN", "ui.text.assignusers.hint", "为所选角色分配用户"),
        new("zh-HK", "ui.text.assignusers.hint", "為所選角色分配用戶"),

        new("en-US", "ui.text.assignusers.message", "Assign users"),
        new("ja-JP", "ui.text.assignusers.message", "ユーザー割当"),
        new("zh-CN", "ui.text.assignusers.message", "分配用户"),
        new("zh-HK", "ui.text.assignusers.message", "分配用戶"),

        new("en-US", "ui.text.assumethesignchangingkeyword.message", "Engineering change number keyword:"),
        new("ja-JP", "ui.text.assumethesignchangingkeyword.message", "設計変更番号のキーワード："),
        new("zh-CN", "ui.text.assumethesignchangingkeyword.message", "设变号关键字："),
        new("zh-HK", "ui.text.assumethesignchangingkeyword.message", "設變號關鍵字："),

        new("en-US", "ui.text.authorize.message", "Authorize"),
        new("ja-JP", "ui.text.authorize.message", "権限付与"),
        new("zh-CN", "ui.text.authorize.message", "授权"),
        new("zh-HK", "ui.text.authorize.message", "授權"),

        new("en-US", "ui.text.avatar.label", "Avatar"),
        new("ja-JP", "ui.text.avatar.label", "アバター"),
        new("zh-CN", "ui.text.avatar.label", "头像"),
        new("zh-HK", "ui.text.avatar.label", "頭像"),

        new("en-US", "ui.text.avatarcontainsspecialcharacterspleas.invalid", "Avatar contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.avatarcontainsspecialcharacterspleas.invalid", "アバターに特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.avatarcontainsspecialcharacterspleas.invalid", "头像包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.avatarcontainsspecialcharacterspleas.invalid", "頭像包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.avatarfiledoesnotexist.message", "Avatar file does not exist."),
        new("ja-JP", "ui.text.avatarfiledoesnotexist.message", "アバターファイルが存在しません。"),
        new("zh-CN", "ui.text.avatarfiledoesnotexist.message", "头像文件不存在。"),
        new("zh-HK", "ui.text.avatarfiledoesnotexist.message", "頭像檔案不存在。"),

        new("en-US", "ui.text.avataronlysupportssvggifpngandjpg.message", "Avatar only supports svg, gif, png, and jpg."),
        new("ja-JP", "ui.text.avataronlysupportssvggifpngandjpg.message", "アバターは svg、gif、png、jpg のみ対応しています。"),
        new("zh-CN", "ui.text.avataronlysupportssvggifpngandjpg.message", "头像只支持 svg、gif、png、jpg。"),
        new("zh-HK", "ui.text.avataronlysupportssvggifpngandjpg.message", "頭像只支援 svg、gif、png、jpg。"),

        new("en-US", "ui.text.backedup.message", "Backed up"),
        new("ja-JP", "ui.text.backedup.message", "バックアップ済み"),
        new("zh-CN", "ui.text.backedup.message", "已备份 "),
        new("zh-HK", "ui.text.backedup.message", "已備份 "),

        new("en-US", "ui.text.backup.label", "Backup"),
        new("ja-JP", "ui.text.backup.label", "バックアップ"),
        new("zh-CN", "ui.text.backup.label", "备份"),
        new("zh-HK", "ui.text.backup.label", "備份"),

        new("en-US", "ui.text.backup2.message", "Backup:"),
        new("ja-JP", "ui.text.backup2.message", "バックアップ:"),
        new("zh-CN", "ui.text.backup2.message", "备份："),
        new("zh-HK", "ui.text.backup2.message", "備份："),

        new("en-US", "ui.text.backupfailed.error", "Backup failed:"),
        new("ja-JP", "ui.text.backupfailed.error", "バックアップに失敗しました:"),
        new("zh-CN", "ui.text.backupfailed.error", "备份失败："),
        new("zh-HK", "ui.text.backupfailed.error", "備份失敗："),

        new("en-US", "ui.text.backupfailedafterimportworkwork.error", "Backup failed after import Work={Work}"),
        new("ja-JP", "ui.text.backupfailedafterimportworkwork.error", "インポート後にバックアップが失敗しました Work={Work}"),
        new("zh-CN", "ui.text.backupfailedafterimportworkwork.error", "导入后备份失败 Work={Work}"),
        new("zh-HK", "ui.text.backupfailedafterimportworkwork.error", "匯入後備份失敗 Work={Work}"),

        new("en-US", "ui.text.backupnobackupableectxtecsubtxtfound.message", "Backup: No backupable ec.txt/ec-sub.txt found."),
        new("ja-JP", "ui.text.backupnobackupableectxtecsubtxtfound.message", "バックアップ: バックアップ可能な ec.txt/ec-sub.txt が見つかりません。"),
        new("zh-CN", "ui.text.backupnobackupableectxtecsubtxtfound.message", "备份：未找到可备份的 ec.txt / ec-sub.txt。"),
        new("zh-HK", "ui.text.backupnobackupableectxtecsubtxtfound.message", "備份：未找到可備份的 ec.txt / ec-sub.txt。"),

        new("en-US", "ui.text.backupnotperformed.message", "Backup not performed:"),
        new("ja-JP", "ui.text.backupnotperformed.message", "バックアップが実行されませんでした:"),
        new("zh-CN", "ui.text.backupnotperformed.message", "备份未执行："),
        new("zh-HK", "ui.text.backupnotperformed.message", "備份未執行："),

        new("en-US", "ui.text.backupskippednotfound.message", "Backup skipped: not found"),
        new("ja-JP", "ui.text.backupskippednotfound.message", "バックアップがスキップされました: 見つかりませんでした"),
        new("zh-CN", "ui.text.backupskippednotfound.message", "备份跳过：未找到 "),
        new("zh-HK", "ui.text.backupskippednotfound.message", "備份跳過：未找到 "),

        new("en-US", "ui.text.baruserrole.fragment", " records, User Roless "),
        new("ja-JP", "ui.text.baruserrole.fragment", " 件、ユーザーロール "),
        new("zh-CN", "ui.text.baruserrole.fragment", " 条，角色用户 "),
        new("zh-HK", "ui.text.baruserrole.fragment", " 條，角色用戶 "),

        new("en-US", "ui.text.beattechnologycoltd.message", "Takt Technologies Co., Ltd."),
        new("ja-JP", "ui.text.beattechnologycoltd.message", "節拍科技有限公司"),
        new("zh-CN", "ui.text.beattechnologycoltd.message", "节拍科技有限公司"),
        new("zh-HK", "ui.text.beattechnologycoltd.message", "節拍科技有限公司"),

        new("en-US", "ui.text.bindlocalpasswords.hint", "Enter every password that the current Windows user cannot decrypt"),
        new("ja-JP", "ui.text.bindlocalpasswords.hint", "現在の Windows ユーザーが復号できないパスワードをすべて入力"),
        new("zh-CN", "ui.text.bindlocalpasswords.hint", "一次输入当前 Windows 用户无法解密的全部密码"),
        new("zh-HK", "ui.text.bindlocalpasswords.hint", "一次輸入目前 Windows 用戶無法解密的全部密碼"),

        new("en-US", "ui.text.bindlocalpasswordscancelled.error", "Password re-encryption was cancelled. The current Windows user cannot decrypt the packaged secrets."),
        new("ja-JP", "ui.text.bindlocalpasswordscancelled.error", "パスワードの再暗号化がキャンセルされました。現在の Windows ユーザーではパッケージ内の暗号文を復号できません。"),
        new("zh-CN", "ui.text.bindlocalpasswordscancelled.error", "已取消重新加密密码，当前 Windows 用户无法解密安装包中的密文。"),
        new("zh-HK", "ui.text.bindlocalpasswordscancelled.error", "已取消重新加密密碼，目前 Windows 用戶無法解密安裝包中的密文。"),

        new("en-US", "ui.text.bindlocalpasswords.title", "Bind local passwords"),
        new("ja-JP", "ui.text.bindlocalpasswords.title", "本機パスワードを登録"),
        new("zh-CN", "ui.text.bindlocalpasswords.title", "绑定本机密码"),
        new("zh-HK", "ui.text.bindlocalpasswords.title", "綁定本機密碼"),

        new("en-US", "ui.text.bindlocalpasswords.message", "Passwords in the installer were encrypted under another computer's Windows user, so the current user cannot decrypt them. Enter all required passwords in this dialog. The program will re-encrypt them with the current Windows user and write them back to the configuration. After success, reopen the program."),
        new("ja-JP", "ui.text.bindlocalpasswords.message", "インストールパッケージ内のパスワードは別のコンピューターの Windows ユーザーで暗号化されているため、現在のユーザーでは復号できません。必要なパスワードをこの画面で一度に入力してください。プログラムは現在の Windows ユーザーで再暗号化して設定に書き戻します。成功したらプログラムを再度開いてください。"),
        new("zh-CN", "ui.text.bindlocalpasswords.message", "安装包中的密码是在另一台电脑的 Windows 用户下加密的，当前用户无法解密。请在此一次输入需要的密码，程序会用当前 Windows 用户重新加密并写回配置。成功后请重新打开程序。"),
        new("zh-HK", "ui.text.bindlocalpasswords.message", "安裝包中的密碼是在另一台電腦的 Windows 用戶下加密的，目前用戶無法解密。請在此一次輸入需要的密碼，程式會用目前 Windows 用戶重新加密並寫回設定。成功後請重新開啟程式。"),
        new("en-US", "ui.text.biz.message", "Biz validation DTO is not configured:"),
        new("ja-JP", "ui.text.biz.message", "Biz 検証転送オブジェクトが設定されていません："),
        new("zh-CN", "ui.text.biz.message", "未配置 Biz 校验传输对象："),
        new("zh-HK", "ui.text.biz.message", "未設定 Biz 校驗傳輸對象："),

        new("en-US", "ui.text.bom4.invalid", "BOM number cannot exceed 4 characters"),
        new("ja-JP", "ui.text.bom4.invalid", "BOM番号は4文字を超えることはできません"),
        new("zh-CN", "ui.text.bom4.invalid", "BOM番号长度不能超过4个字符"),
        new("zh-HK", "ui.text.bom4.invalid", "BOM番號長度不能超過4個字元"),

        new("en-US", "ui.text.bomeffectivedate.message", "BOM effective date"),
        new("ja-JP", "ui.text.bomeffectivedate.message", "BOM有効日"),
        new("zh-CN", "ui.text.bomeffectivedate.message", "BOM生效日期"),
        new("zh-HK", "ui.text.bomeffectivedate.message", "BOM生效日期"),

        new("en-US", "ui.text.bomeffectivedateyyyymmddcontainsspec.invalid", "BOM effective date（yyyyMMdd） contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.bomeffectivedateyyyymmddcontainsspec.invalid", "BOM有効日（yyyyMMdd）に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.bomeffectivedateyyyymmddcontainsspec.invalid", "BOM生效日期（yyyyMMdd）包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.bomeffectivedateyyyymmddcontainsspec.invalid", "BOM生效日期（yyyyMMdd）包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.bomnumber.message", "BOM number"),
        new("ja-JP", "ui.text.bomnumber.message", "BOM番号"),
        new("zh-CN", "ui.text.bomnumber.message", "BOM番号"),
        new("zh-HK", "ui.text.bomnumber.message", "BOM番號"),

        new("en-US", "ui.text.bomnumbercontainsspecialcharacterspl.invalid", "BOM number contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.bomnumbercontainsspecialcharacterspl.invalid", "BOM番号に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.bomnumbercontainsspecialcharacterspl.invalid", "BOM番号包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.bomnumbercontainsspecialcharacterspl.invalid", "BOM番號包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.bomyyyymmdd8.invalid", "BOM effective date (yyyyMMdd) cannot exceed 8 characters"),
        new("ja-JP", "ui.text.bomyyyymmdd8.invalid", "BOM有効日（yyyyMMdd）は8文字を超えることはできません"),
        new("zh-CN", "ui.text.bomyyyymmdd8.invalid", "BOM生效日期（yyyyMMdd）长度不能超过8个字符"),
        new("zh-HK", "ui.text.bomyyyymmdd8.invalid", "BOM生效日期（yyyyMMdd）長度不能超過8個字元"),

        new("en-US", "ui.text.brandslogan.label", "Takt · Balance · Stability"),
        new("ja-JP", "ui.text.brandslogan.label", "タクト · バランス · 安定稼働"),
        new("zh-CN", "ui.text.brandslogan.label", "算节拍 · 调平衡 · 稳产线"),
        new("zh-HK", "ui.text.brandslogan.label", "算節拍 · 調平衡 · 穩產線"),
        new("en-US", "ui.text.browse.hint", "Choose the folder that contains the change TXT files"),
        new("ja-JP", "ui.text.browse.hint", "設変TXTファイルがあるフォルダーを選択"),
        new("zh-CN", "ui.text.browse.hint", "选择设变 TXT 所在文件夹"),
        new("zh-HK", "ui.text.browse.hint", "選擇設變 TXT 所在資料夾"),

        new("en-US", "ui.text.browse.label", "Browse"),
        new("ja-JP", "ui.text.browse.label", "参照"),
        new("zh-CN", "ui.text.browse.label", "浏览"),
        new("zh-HK", "ui.text.browse.label", "瀏覽"),

        new("en-US", "ui.text.browsetheimportdirectory.message", "Browse the import directory"),
        new("ja-JP", "ui.text.browsetheimportdirectory.message", "インポートディレクトリを参照"),
        new("zh-CN", "ui.text.browsetheimportdirectory.message", "浏览导入目录"),
        new("zh-HK", "ui.text.browsetheimportdirectory.message", "瀏覽匯入目錄"),

        new("en-US", "ui.text.builtin.label", "Built-in"),
        new("ja-JP", "ui.text.builtin.label", "組み込みかどうか"),
        new("zh-CN", "ui.text.builtin.label", "是否内置"),
        new("zh-HK", "ui.text.builtin.label", "是否內置"),

        new("en-US", "ui.text.builtinrolescannotbeadded.message", "Built-in roles cannot be added:"),
        new("ja-JP", "ui.text.builtinrolescannotbeadded.message", "組み込みの役割は追加できません："),
        new("zh-CN", "ui.text.builtinrolescannotbeadded.message", "内置角色不能新增："),
        new("zh-HK", "ui.text.builtinrolescannotbeadded.message", "內置角色不能新增："),

        new("en-US", "ui.text.builtinrolescannotbedeleted.message", "Built-in roles cannot be deleted:"),
        new("ja-JP", "ui.text.builtinrolescannotbedeleted.message", "組み込みの役割は削除できません："),
        new("zh-CN", "ui.text.builtinrolescannotbedeleted.message", "内置角色不能删除："),
        new("zh-HK", "ui.text.builtinrolescannotbedeleted.message", "內置角色不能刪除："),

        new("en-US", "ui.text.button.message", "Button"),
        new("ja-JP", "ui.text.button.message", "ボタン"),
        new("zh-CN", "ui.text.button.message", "按钮"),
        new("zh-HK", "ui.text.button.message", "按鈕"),

        new("en-US", "ui.text.buttonstylenotfoundpleaseconfirmthattakt.message", "Button style `{key}` not found. Please confirm that TaktApp.xaml has been merged with TaktButtonStyles.xaml."),
        new("ja-JP", "ui.text.buttonstylenotfoundpleaseconfirmthattakt.message", "ボタンのスタイル「{key}」が見つかりません。TaktApp.xamlがTaktButtonStyles.xamlにマージされていることを確認してください。"),
        new("zh-CN", "ui.text.buttonstylenotfoundpleaseconfirmthattakt.message", "未找到按钮样式 `{key}`。请确认 TaktApp.xaml 已合并 TaktButtonStyles.xaml。"),
        new("zh-HK", "ui.text.buttonstylenotfoundpleaseconfirmthattakt.message", "未找到按鈕樣式 `{key}`。請確認 TaktApp.xaml 已合並 TaktButtonStyles.xaml。"),

        new("en-US", "ui.text.byusingthissoftwareyouagreetoabidebythef.message", "By using this software, you agree to abide by the following terms of service:"),
        new("ja-JP", "ui.text.byusingthissoftwareyouagreetoabidebythef.message", "本ソフトウェアを使用することにより、以下のサービス利用規約に同意したものとみなされます。"),
        new("zh-CN", "ui.text.byusingthissoftwareyouagreetoabidebythef.message", "使用本软件即表示您同意遵守以下服务条款："),
        new("zh-HK", "ui.text.byusingthissoftwareyouagreetoabidebythef.message", "使用本軟件即表示您同意遵守以下服務條款："),

        new("en-US", "ui.text.cache.label", "Cache "),
        new("ja-JP", "ui.text.cache.label", "キャッシュ "),
        new("zh-CN", "ui.text.cache.label", "缓存 "),
        new("zh-HK", "ui.text.cache.label", "緩存 "),

        new("en-US", "ui.text.calendar.hint", "Calendar used by this culture"),
        new("ja-JP", "ui.text.calendar.hint", "このカルチャで使う暦法"),
        new("zh-CN", "ui.text.calendar.hint", "该 Culture 使用的历法"),
        new("zh-HK", "ui.text.calendar.hint", "該 Culture 使用的曆法"),
        new("en-US", "ui.text.calendar.invalid", "Calendar is invalid."),
        new("ja-JP", "ui.text.calendar.invalid", "暦法が正しくありません。"),
        new("zh-CN", "ui.text.calendar.invalid", "历法不正确。"),
        new("zh-HK", "ui.text.calendar.invalid", "曆法不正確。"),
        new("en-US", "ui.text.calendar.label", "Calendar"),
        new("ja-JP", "ui.text.calendar.label", "暦法"),
        new("zh-CN", "ui.text.calendar.label", "历法"),
        new("zh-HK", "ui.text.calendar.label", "曆法"),
        new("en-US", "ui.text.calendar.placeholder", "Calendar"),
        new("ja-JP", "ui.text.calendar.placeholder", "暦法"),
        new("zh-CN", "ui.text.calendar.placeholder", "历法"),
        new("zh-HK", "ui.text.calendar.placeholder", "曆法"),
        new("en-US", "ui.text.calendar.required", "Calendar is required."),
        new("ja-JP", "ui.text.calendar.required", "暦法は必須です。"),
        new("zh-CN", "ui.text.calendar.required", "历法不能为空。"),
        new("zh-HK", "ui.text.calendar.required", "曆法不能為空。"),
        new("en-US", "ui.text.calendarcontainsspecialcharacter.invalid", "Calendar contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.calendarcontainsspecialcharacter.invalid", "暦法に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.calendarcontainsspecialcharacter.invalid", "历法包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.calendarcontainsspecialcharacter.invalid", "曆法包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.cancel.label", "Cancel"),
        new("ja-JP", "ui.text.cancel.label", "キャンセル"),
        new("zh-CN", "ui.text.cancel.label", "取消"),
        new("zh-HK", "ui.text.cancel.label", "取消"),

        new("en-US", "ui.text.cancel.hint", "Discard the current action and close"),
        new("ja-JP", "ui.text.cancel.hint", "現在の操作を破棄して閉じる"),
        new("zh-CN", "ui.text.cancel.hint", "放弃当前操作并关闭"),
        new("zh-HK", "ui.text.cancel.hint", "放棄目前操作並關閉"),

        new("en-US", "ui.text.cancellogin.hint", "Discard sign-in and close"),
        new("ja-JP", "ui.text.cancellogin.hint", "ログインを破棄して閉じる"),
        new("zh-CN", "ui.text.cancellogin.hint", "放弃登录并关闭"),
        new("zh-HK", "ui.text.cancellogin.hint", "放棄登入並關閉"),

        new("en-US", "ui.text.create.fragment", "the new record"),
        new("ja-JP", "ui.text.create.fragment", "新規作成"),
        new("zh-CN", "ui.text.create.fragment", "新增"),
        new("zh-HK", "ui.text.create.fragment", "新增"),

        new("en-US", "ui.text.changes.fragment", "the changes"),
        new("ja-JP", "ui.text.changes.fragment", "変更"),
        new("zh-CN", "ui.text.changes.fragment", "更改"),
        new("zh-HK", "ui.text.changes.fragment", "變更"),

        new("en-US", "ui.text.discardandclose.hint", "Discard {Action} and close"),
        new("ja-JP", "ui.text.discardandclose.hint", "{Action}を破棄して閉じる"),
        new("zh-CN", "ui.text.discardandclose.hint", "放弃{Action}并关闭"),
        new("zh-HK", "ui.text.discardandclose.hint", "放棄{Action}並關閉"),

        new("en-US", "ui.text.cancelandclose.hint", "Cancel {Action} and close"),
        new("ja-JP", "ui.text.cancelandclose.hint", "{Action}をキャンセルして閉じる"),
        new("zh-CN", "ui.text.cancelandclose.hint", "取消{Action}并关闭"),
        new("zh-HK", "ui.text.cancelandclose.hint", "取消{Action}並關閉"),
        new("en-US", "ui.text.cannotbeblank.required", "Cannot be blank."),
        new("ja-JP", "ui.text.cannotbeblank.required", "空白にすることはできません。"),
        new("zh-CN", "ui.text.cannotbeblank.required", "不可空白。"),
        new("zh-HK", "ui.text.cannotbeblank.required", "不可空白。"),

        new("en-US", "ui.text.category.message", "Category"),
        new("ja-JP", "ui.text.category.message", "区分"),
        new("zh-CN", "ui.text.category.message", "类别"),
        new("zh-HK", "ui.text.category.message", "類別"),

        new("en-US", "ui.text.changecontent.message", "Engineering change content"),
        new("ja-JP", "ui.text.changecontent.message", "設変内容"),
        new("zh-CN", "ui.text.changecontent.message", "设变内容"),
        new("zh-HK", "ui.text.changecontent.message", "設變內容"),

        new("en-US", "ui.text.changecontentcontainsspecialcharacte.invalid", "Engineering change content contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.changecontentcontainsspecialcharacte.invalid", "設変内容に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.changecontentcontainsspecialcharacte.invalid", "设变内容包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.changecontentcontainsspecialcharacte.invalid", "設變內容包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.charactername.label", "Role name"),
        new("ja-JP", "ui.text.charactername.label", "ロール名"),
        new("zh-CN", "ui.text.charactername.label", "角色名称"),
        new("zh-HK", "ui.text.charactername.label", "角色名稱"),

        new("en-US", "ui.text.chooseavatar.message", "Choose avatar"),
        new("ja-JP", "ui.text.chooseavatar.message", "アバターを選択"),
        new("zh-CN", "ui.text.chooseavatar.message", "选择头像"),
        new("zh-HK", "ui.text.chooseavatar.message", "選擇頭像"),

        new("en-US", "ui.text.clearavatar.message", "Clear avatar"),
        new("ja-JP", "ui.text.clearavatar.message", "アバターをクリア"),
        new("zh-CN", "ui.text.clearavatar.message", "清除头像"),
        new("zh-HK", "ui.text.clearavatar.message", "清除頭像"),

        new("en-US", "ui.text.collectiontime.label", "Collection time"),
        new("ja-JP", "ui.text.collectiontime.label", "収集時間"),
        new("zh-CN", "ui.text.collectiontime.label", "采集时间"),
        new("zh-HK", "ui.text.collectiontime.label", "采集時間"),

        new("en-US", "ui.text.closetheloginwindowandtheloginisnotcompleted.error", "Closing the login window cancels login."),
        new("ja-JP", "ui.text.closetheloginwindowandtheloginisnotcompleted.error", "ログイン画面を閉じるとログインは完了しません。"),
        new("zh-CN", "ui.text.closetheloginwindowandtheloginisnotcompleted.error", "关闭登录窗，未完成登录。"),
        new("zh-HK", "ui.text.closetheloginwindowandtheloginisnotcompleted.error", "關閉登入窗，未完成登入。"),

        new("en-US", "ui.text.close.message", "Close"),
        new("ja-JP", "ui.text.close.message", "閉じる"),
        new("zh-CN", "ui.text.close.message", "关闭"),
        new("zh-HK", "ui.text.close.message", "關閉"),
        new("en-US", "ui.text.column.label", "Column"),
        new("ja-JP", "ui.text.column.label", "列"),
        new("zh-CN", "ui.text.column.label", "列"),
        new("zh-HK", "ui.text.column.label", "列"),

        new("en-US", "ui.text.ecntxthelpabout.menu", "About Ec Data"),
        new("ja-JP", "ui.text.ecntxthelpabout.menu", "設変データについて"),
        new("zh-CN", "ui.text.ecntxthelpabout.menu", "关于设变数据"),
        new("zh-HK", "ui.text.ecntxthelpabout.menu", "關於設變資料"),
        new("en-US", "ui.text.osandprocessarchitecture.message", "{Os} / process {Process}"),
        new("ja-JP", "ui.text.osandprocessarchitecture.message", "{Os} / プロセス {Process}"),
        new("zh-CN", "ui.text.osandprocessarchitecture.message", "{Os} / 进程 {Process}"),
        new("zh-HK", "ui.text.osandprocessarchitecture.message", "{Os} / 進程 {Process}"),

        new("en-US", "ui.text.oracle.label", "Oracle"),
        new("ja-JP", "ui.text.oracle.label", "Oracle"),
        new("zh-CN", "ui.text.oracle.label", "Oracle"),
        new("zh-HK", "ui.text.oracle.label", "Oracle"),

        new("en-US", "ui.text.ok.message", "OK"),
        new("ja-JP", "ui.text.ok.message", "確定"),
        new("zh-CN", "ui.text.ok.message", "确定"),
        new("zh-HK", "ui.text.ok.message", "確定"),

        new("en-US", "ui.text.ok.hint", "Confirm and close this dialog"),
        new("ja-JP", "ui.text.ok.hint", "確認してこのダイアログを閉じる"),
        new("zh-CN", "ui.text.ok.hint", "确认并关闭当前对话框"),
        new("zh-HK", "ui.text.ok.hint", "確認並關閉目前對話方塊"),

        new("en-US", "ui.text.none.label", "None"),
        new("ja-JP", "ui.text.none.label", "なし"),
        new("zh-CN", "ui.text.none.label", "无"),
        new("zh-HK", "ui.text.none.label", "無"),

        new("en-US", "ui.text.mysql.label", "MySql"),
        new("ja-JP", "ui.text.mysql.label", "MySql"),
        new("zh-CN", "ui.text.mysql.label", "MySql"),
        new("zh-HK", "ui.text.mysql.label", "MySql"),

        new("en-US", "ui.text.loginfailed.error", "Login failed"),
        new("ja-JP", "ui.text.loginfailed.error", "ログインに失敗しました"),
        new("zh-CN", "ui.text.loginfailed.error", "登录失败"),
        new("zh-HK", "ui.text.loginfailed.error", "登入失敗"),

        new("en-US", "ui.text.light.message", "Light"),
        new("ja-JP", "ui.text.light.message", "ライト"),
        new("zh-CN", "ui.text.light.message", "明亮"),
        new("zh-HK", "ui.text.light.message", "明亮"),

        new("en-US", "ui.text.lettheproductionlinefollowthecustomersrhythm.label", "Keep the production line on the customer's takt."),
        new("ja-JP", "ui.text.lettheproductionlinefollowthecustomersrhythm.label", "生産ラインを顧客のタクトに合わせる。"),
        new("zh-CN", "ui.text.lettheproductionlinefollowthecustomersrhythm.label", "让产线，踩准客户的节拍。"),
        new("zh-HK", "ui.text.lettheproductionlinefollowthecustomersrhythm.label", "讓產線，踩準客戶的節拍。"),

        new("en-US", "ui.text.ipv4.label", "IPv4"),
        new("ja-JP", "ui.text.ipv4.label", "IPv4"),
        new("zh-CN", "ui.text.ipv4.label", "IPv4"),
        new("zh-HK", "ui.text.ipv4.label", "IPv4"),

        new("en-US", "ui.text.hostphysicalcores.label", "Physical cores"),
        new("ja-JP", "ui.text.hostphysicalcores.label", "物理コア"),
        new("zh-CN", "ui.text.hostphysicalcores.label", "物理核心"),
        new("zh-HK", "ui.text.hostphysicalcores.label", "實體核心"),

        new("en-US", "ui.text.hostpackages.label", "CPU packages"),
        new("ja-JP", "ui.text.hostpackages.label", "CPU ソケット数"),
        new("zh-CN", "ui.text.hostpackages.label", "CPU 颗数"),
        new("zh-HK", "ui.text.hostpackages.label", "CPU 顆數"),

        new("en-US", "ui.text.hostname.label", "Hostname"),
        new("ja-JP", "ui.text.hostname.label", "ホスト名"),
        new("zh-CN", "ui.text.hostname.label", "主机名"),
        new("zh-HK", "ui.text.hostname.label", "主機名"),

        new("en-US", "ui.text.hostlogicalprocessors.label", "Logical processors"),
        new("ja-JP", "ui.text.hostlogicalprocessors.label", "論理プロセッサ"),
        new("zh-CN", "ui.text.hostlogicalprocessors.label", "逻辑处理器"),
        new("zh-HK", "ui.text.hostlogicalprocessors.label", "邏輯處理器"),

        new("en-US", "ui.text.error.error", "Error"),
        new("ja-JP", "ui.text.error.error", "エラー"),
        new("zh-CN", "ui.text.error.error", "错误"),
        new("zh-HK", "ui.text.error.error", "錯誤"),

        new("en-US", "ui.text.dm.label", "Dm"),
        new("ja-JP", "ui.text.dm.label", "Dm"),
        new("zh-CN", "ui.text.dm.label", "Dm"),
        new("zh-HK", "ui.text.dm.label", "Dm"),

        new("en-US", "ui.text.details.label", "Details"),
        new("ja-JP", "ui.text.details.label", "明細"),
        new("zh-CN", "ui.text.details.label", "明细"),
        new("zh-HK", "ui.text.details.label", "明細"),

        new("en-US", "ui.text.databasepassword.required", "Enter the database password."),
        new("ja-JP", "ui.text.databasepassword.required", "データベースパスワードを入力してください。"),
        new("zh-CN", "ui.text.databasepassword.required", "请输入数据库密码。"),
        new("zh-HK", "ui.text.databasepassword.required", "請輸入資料庫密碼。"),

        new("en-US", "ui.text.databasepassword.placeholder", "Enter the database password"),
        new("ja-JP", "ui.text.databasepassword.placeholder", "データベースパスワードを入力"),
        new("zh-CN", "ui.text.databasepassword.placeholder", "请输入数据库密码"),
        new("zh-HK", "ui.text.databasepassword.placeholder", "請輸入資料庫密碼"),

        new("en-US", "ui.text.databasepassword.label", "Database password"),
        new("ja-JP", "ui.text.databasepassword.label", "データベースパスワード"),
        new("zh-CN", "ui.text.databasepassword.label", "数据库密码"),
        new("zh-HK", "ui.text.databasepassword.label", "資料庫密碼"),

        new("en-US", "ui.text.databasepassword.hint", "Enter the database password to re-encrypt with the current Windows user"),
        new("ja-JP", "ui.text.databasepassword.hint", "現在の Windows ユーザーで再暗号化するデータベースパスワードを入力"),
        new("zh-CN", "ui.text.databasepassword.hint", "输入要用当前 Windows 用户重新加密的数据库密码"),
        new("zh-HK", "ui.text.databasepassword.hint", "輸入要用目前 Windows 用戶重新加密的資料庫密碼"),

        new("en-US", "ui.text.databaseinitializationfailed.error", "Database initialization failed."),
        new("ja-JP", "ui.text.databaseinitializationfailed.error", "データベースの初期化に失敗しました"),
        new("zh-CN", "ui.text.databaseinitializationfailed.error", "数据库初始化失败"),
        new("zh-HK", "ui.text.databaseinitializationfailed.error", "資料庫初始化失敗"),

        new("en-US", "ui.text.databaseconnectionfailed.error", "Database connection failed."),
        new("ja-JP", "ui.text.databaseconnectionfailed.error", "データベースへの接続に失敗しました。"),
        new("zh-CN", "ui.text.databaseconnectionfailed.error", "数据库连接失败。"),
        new("zh-HK", "ui.text.databaseconnectionfailed.error", "資料庫連線失敗。"),

        new("en-US", "ui.text.dark.message", "Dark"),
        new("ja-JP", "ui.text.dark.message", "ダーク"),
        new("zh-CN", "ui.text.dark.message", "暗黑"),
        new("zh-HK", "ui.text.dark.message", "暗黑"),

        new("en-US", "ui.text.culturesloaded.success", "Languages loaded"),
        new("ja-JP", "ui.text.culturesloaded.success", "言語の読み込みが完了しました"),
        new("zh-CN", "ui.text.culturesloaded.success", "语言加载完成"),
        new("zh-HK", "ui.text.culturesloaded.success", "語言載入完成"),

        new("en-US", "ui.text.culture.label", "Language"),
        new("ja-JP", "ui.text.culture.label", "言語"),
        new("zh-CN", "ui.text.culture.label", "语言"),
        new("zh-HK", "ui.text.culture.label", "語言"),

        new("en-US", "ui.text.culture.hint", "Choose the interface language"),
        new("ja-JP", "ui.text.culture.hint", "画面の表示言語を選択"),
        new("zh-CN", "ui.text.culture.hint", "选择界面显示语言"),
        new("zh-HK", "ui.text.culture.hint", "選擇介面顯示語言"),

        new("en-US", "ui.text.cpuid.label", "CPU ID"),
        new("ja-JP", "ui.text.cpuid.label", "CPU ID"),
        new("zh-CN", "ui.text.cpuid.label", "CPU ID"),
        new("zh-HK", "ui.text.cpuid.label", "CPU ID"),

        new("en-US", "ui.text.cpu.label", "CPU"),
        new("ja-JP", "ui.text.cpu.label", "CPU"),
        new("zh-CN", "ui.text.cpu.label", "CPU"),
        new("zh-HK", "ui.text.cpu.label", "CPU"),

        new("en-US", "ui.text.copyright.message", "Copyright (c) 2025-{DateTime.Now:yyyy} Takt Technologies Co., Ltd. All rights reserved."),
        new("ja-JP", "ui.text.copyright.message", "Copyright (c) 2025-{DateTime.Now:yyyy} 節拍科技有限公司。All rights reserved."),
        new("zh-CN", "ui.text.copyright.message", "Copyright (c) 2025-{DateTime.Now:yyyy} 节拍科技有限公司。保留所有权利。"),
        new("zh-HK", "ui.text.copyright.message", "Copyright (c) 2025-{DateTime.Now:yyyy} 節拍科技有限公司。保留所有權利。"),

        new("en-US", "ui.text.computername.label", "Computer Name"),
        new("ja-JP", "ui.text.computername.label", "コンピュータ名"),
        new("zh-CN", "ui.text.computername.label", "计算机名"),
        new("zh-HK", "ui.text.computername.label", "計算機名"),
        new("en-US", "ui.text.parsemessage.label", "Parse message"),
        new("ja-JP", "ui.text.parsemessage.label", "解析メッセージ"),
        new("zh-CN", "ui.text.parsemessage.label", "解析消息"),
        new("zh-HK", "ui.text.parsemessage.label", "解析訊息"),

        new("en-US", "ui.text.columnshouldbe.fragment", "Column should be"),
        new("ja-JP", "ui.text.columnshouldbe.fragment", "列は次のようにする必要があります"),
        new("zh-CN", "ui.text.columnshouldbe.fragment", " 列应为 "),
        new("zh-HK", "ui.text.columnshouldbe.fragment", " 列應為 "),

        new("en-US", "ui.text.columnvisibilitysettings.hint", "Show or hide table columns"),
        new("ja-JP", "ui.text.columnvisibilitysettings.hint", "テーブル列の表示/非表示を設定"),
        new("zh-CN", "ui.text.columnvisibilitysettings.hint", "设置表格列显示或隐藏"),
        new("zh-HK", "ui.text.columnvisibilitysettings.hint", "設定表格欄顯示或隱藏"),

        new("en-US", "ui.text.completedproductparentoldproductnewprodu.success", "Completed product={row.SourceRootMaterialCode}; Parent={row.SourceParentMaterialCode}; Old product={row.SourceOldMaterialCode}; New product={row.SourceNewMaterialCode}"),
        new("ja-JP", "ui.text.completedproductparentoldproductnewprodu.success", "完成品={row.SourceRootMaterialCode}；上階={row.SourceParentMaterialCode}；旧品={row.SourceOldMaterialCode}；新品={row.SourceNewMaterialCode}"),
        new("zh-CN", "ui.text.completedproductparentoldproductnewprodu.success", "完成品={row.SourceRootMaterialCode}; 上阶={row.SourceParentMaterialCode}; 旧品={row.SourceOldMaterialCode}; 新品={row.SourceNewMaterialCode}"),
        new("zh-HK", "ui.text.completedproductparentoldproductnewprodu.success", "完成品={row.SourceRootMaterialCode}; 上階={row.SourceParentMaterialCode}; 舊品={row.SourceOldMaterialCode}; 新品={row.SourceNewMaterialCode}"),

        new("en-US", "ui.text.compression.message", "Compression"),
        new("ja-JP", "ui.text.compression.message", "圧縮"),
        new("zh-CN", "ui.text.compression.message", "压缩"),
        new("zh-HK", "ui.text.compression.message", "壓縮"),

        new("en-US", "ui.text.confirm.confirm", "Confirm"),
        new("ja-JP", "ui.text.confirm.confirm", "確認"),
        new("zh-CN", "ui.text.confirm.confirm", "确认"),
        new("zh-HK", "ui.text.confirm.confirm", "確認"),

        new("en-US", "ui.text.confirm.hint", "Confirm and continue this action"),
        new("ja-JP", "ui.text.confirm.hint", "確認してこの操作を続行"),
        new("zh-CN", "ui.text.confirm.hint", "确认并继续本次操作"),
        new("zh-HK", "ui.text.confirm.hint", "確認並繼續本次操作"),

        new("en-US", "ui.text.confirmationdialogfailedtodisplaytitle.error", "Confirmation dialog failed to display: {Title}"),
        new("ja-JP", "ui.text.confirmationdialogfailedtodisplaytitle.error", "確認ダイアログの表示に失敗しました：{Title}"),
        new("zh-CN", "ui.text.confirmationdialogfailedtodisplaytitle.error", "确认对话框显示失败：{Title}"),
        new("zh-HK", "ui.text.confirmationdialogfailedtodisplaytitle.error", "確認對話框顯示失敗：{Title}"),

        new("en-US", "ui.text.confirmdeletepermission.confirm", "Confirm delete system menu"),
        new("ja-JP", "ui.text.confirmdeletepermission.confirm", "システムメニューの削除を確認する"),
        new("zh-CN", "ui.text.confirmdeletepermission.confirm", "确认删除系统菜单 "),
        new("zh-HK", "ui.text.confirmdeletepermission.confirm", "確認刪除系統選單 "),

        new("en-US", "ui.text.confirmdeleteselected.confirm", "Confirm deletion of the selected "),
        new("ja-JP", "ui.text.confirmdeleteselected.confirm", "選択した "),
        new("zh-CN", "ui.text.confirmdeleteselected.confirm", "确认删除选中的 "),
        new("zh-HK", "ui.text.confirmdeleteselected.confirm", "確認刪除選中的 "),

        new("en-US", "ui.text.confirmdeletionculture.confirm", "Confirm deletionCulture "),
        new("ja-JP", "ui.text.confirmdeletionculture.confirm", "言語の削除を確認 "),
        new("zh-CN", "ui.text.confirmdeletionculture.confirm", "确认删除语言 "),
        new("zh-HK", "ui.text.confirmdeletionculture.confirm", "確認刪除語言 "),

        new("en-US", "ui.text.confirmdeletionofuserrole.confirm", "Confirm deletion of User Roles"),
        new("ja-JP", "ui.text.confirmdeletionofuserrole.confirm", "ユーザーロールの削除を確認する"),
        new("zh-CN", "ui.text.confirmdeletionofuserrole.confirm", "确认删除角色用户 "),
        new("zh-HK", "ui.text.confirmdeletionofuserrole.confirm", "確認刪除角色用戶 "),

        new("en-US", "ui.text.confirmdeletiontranslationkey.confirm", "Confirm deletiontranslation key "),
        new("ja-JP", "ui.text.confirmdeletiontranslationkey.confirm", "翻訳キーの削除を確認 "),
        new("zh-CN", "ui.text.confirmdeletiontranslationkey.confirm", "确认删除翻译键 "),
        new("zh-HK", "ui.text.confirmdeletiontranslationkey.confirm", "確認刪除翻譯鍵 "),

        new("en-US", "ui.text.confirmimport.confirm", "Confirm import"),
        new("ja-JP", "ui.text.confirmimport.confirm", "インポートを確認"),
        new("zh-CN", "ui.text.confirmimport.confirm", "确认导入"),
        new("zh-HK", "ui.text.confirmimport.confirm", "確認匯入"),

        new("en-US", "ui.text.confirmroledeletion.confirm", "Confirm role deletion"),
        new("ja-JP", "ui.text.confirmroledeletion.confirm", "ロールの削除を確認する"),
        new("zh-CN", "ui.text.confirmroledeletion.confirm", "确认删除角色 "),
        new("zh-HK", "ui.text.confirmroledeletion.confirm", "確認刪除角色 "),

        new("en-US", "ui.text.confirmsynchronization.confirm", "Confirm synchronization"),
        new("ja-JP", "ui.text.confirmsynchronization.confirm", "同期を確認する"),
        new("zh-CN", "ui.text.confirmsynchronization.confirm", "确认同步"),
        new("zh-HK", "ui.text.confirmsynchronization.confirm", "確認同步"),

        new("en-US", "ui.text.confirmsynchronizationtosettingdb.confirm", "Confirm synchronization to engineering change database"),
        new("ja-JP", "ui.text.confirmsynchronizationtosettingdb.confirm", "設計変更データベースへの同期を確認する"),
        new("zh-CN", "ui.text.confirmsynchronizationtosettingdb.confirm", "确认同步到设变数据库"),
        new("zh-HK", "ui.text.confirmsynchronizationtosettingdb.confirm", "確認同步到設變資料庫"),

        new("en-US", "ui.text.confirmtodeleteroleperms.confirm", "Confirm to delete Role Menuss"),
        new("ja-JP", "ui.text.confirmtodeleteroleperms.confirm", "ロールメニューの削除を確認する"),
        new("zh-CN", "ui.text.confirmtodeleteroleperms.confirm", "确认删除角色菜单 "),
        new("zh-HK", "ui.text.confirmtodeleteroleperms.confirm", "確認刪除角色選單 "),

        new("en-US", "ui.text.confirmuserdeletion.confirm", "Confirm user deletion"),
        new("ja-JP", "ui.text.confirmuserdeletion.confirm", "ユーザーの削除を確認する"),
        new("zh-CN", "ui.text.confirmuserdeletion.confirm", "确认删除用户 "),
        new("zh-HK", "ui.text.confirmuserdeletion.confirm", "確認刪除用戶 "),

        new("en-US", "ui.text.connect.label", "Connect"),
        new("ja-JP", "ui.text.connect.label", "接続"),
        new("zh-CN", "ui.text.connect.label", "连接"),
        new("zh-HK", "ui.text.connect.label", "連線"),

        new("en-US", "ui.text.connecting.status", "Connecting"),
        new("ja-JP", "ui.text.connecting.status", "接続中"),
        new("zh-CN", "ui.text.connecting.status", "正在连接"),
        new("zh-HK", "ui.text.connecting.status", "正在連線"),

        new("en-US", "ui.text.connectingserverdatabase.status", "Connecting: {Server} / {Database}"),
        new("ja-JP", "ui.text.connectingserverdatabase.status", "接続中：{Server} / {Database}"),
        new("zh-CN", "ui.text.connectingserverdatabase.status", "正在连接：{Server} / {Database}"),
        new("zh-HK", "ui.text.connectingserverdatabase.status", "正在連線：{Server} / {Database}"),

        new("en-US", "ui.text.connectionfailed.error", "Connection failed"),
        new("ja-JP", "ui.text.connectionfailed.error", "接続に失敗しました"),
        new("zh-CN", "ui.text.connectionfailed.error", "连接失败"),
        new("zh-HK", "ui.text.connectionfailed.error", "連線失敗"),

        new("en-US", "ui.text.connectionfailed2.error", "Connection failed:"),
        new("ja-JP", "ui.text.connectionfailed2.error", "接続に失敗しました："),
        new("zh-CN", "ui.text.connectionfailed2.error", "连接失败："),
        new("zh-HK", "ui.text.connectionfailed2.error", "連線失敗："),

        new("en-US", "ui.text.connectioninformation.message", "Connection information"),
        new("ja-JP", "ui.text.connectioninformation.message", "接続情報"),
        new("zh-CN", "ui.text.connectioninformation.message", "连接信息"),
        new("zh-HK", "ui.text.connectioninformation.message", "連線資訊"),

        new("en-US", "ui.text.connectionresults.message", "Connection results"),
        new("ja-JP", "ui.text.connectionresults.message", "接続結果"),
        new("zh-CN", "ui.text.connectionresults.message", "连接结果"),
        new("zh-HK", "ui.text.connectionresults.message", "連線結果"),

        new("en-US", "ui.text.connectionsuccessful.success", "Connection successful"),
        new("ja-JP", "ui.text.connectionsuccessful.success", "接続に成功しました"),
        new("zh-CN", "ui.text.connectionsuccessful.success", "连接成功"),
        new("zh-HK", "ui.text.connectionsuccessful.success", "連線成功"),

        new("en-US", "ui.text.containsspecialcharactersretry.invalid", "Contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.containsspecialcharactersretry.invalid", "に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.containsspecialcharactersretry.invalid", "包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.containsspecialcharactersretry.invalid", "包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.content.message", "Content"),
        new("ja-JP", "ui.text.content.message", "内容"),
        new("zh-CN", "ui.text.content.message", "内容"),
        new("zh-HK", "ui.text.content.message", "內容"),

        new("en-US", "ui.text.copy.hint", "Copy system information"),
        new("ja-JP", "ui.text.copy.hint", "システム情報をコピー"),
        new("zh-CN", "ui.text.copy.hint", "复制系统信息"),
        new("zh-HK", "ui.text.copy.hint", "複製系統資訊"),

        new("en-US", "ui.text.copy.label", "Copy"),
        new("ja-JP", "ui.text.copy.label", "コピー"),
        new("zh-CN", "ui.text.copy.label", "复制"),
        new("zh-HK", "ui.text.copy.label", "複製"),

        new("en-US", "ui.text.costchanges.message", "Cost changes"),
        new("ja-JP", "ui.text.costchanges.message", "原価変動"),
        new("zh-CN", "ui.text.costchanges.message", "成本变动"),
        new("zh-HK", "ui.text.costchanges.message", "成本變動"),

        new("en-US", "ui.text.costchangescontainsspecialcharacters.invalid", "Cost changes contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.costchangescontainsspecialcharacters.invalid", "原価変動に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.costchangescontainsspecialcharacters.invalid", "成本变动包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.costchangescontainsspecialcharacters.invalid", "成本變動包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.costunit.message", "Cost unit"),
        new("ja-JP", "ui.text.costunit.message", "原価単位"),
        new("zh-CN", "ui.text.costunit.message", "成本单位"),
        new("zh-HK", "ui.text.costunit.message", "成本單位"),

        new("en-US", "ui.text.costunitcontainsspecialcharactersple.invalid", "Cost unit contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.costunitcontainsspecialcharactersple.invalid", "原価単位に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.costunitcontainsspecialcharactersple.invalid", "成本单位包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.costunitcontainsspecialcharactersple.invalid", "成本單位包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.cpuid200.invalid", "CPU ID cannot exceed 200 characters"),
        new("ja-JP", "ui.text.cpuid200.invalid", "CPU IDは200文字を超えることはできません"),
        new("zh-CN", "ui.text.cpuid200.invalid", "CPU ID长度不能超过200个字符"),
        new("zh-HK", "ui.text.cpuid200.invalid", "CPU ID長度不能超過200個字元"),

        new("en-US", "ui.text.cpuidcontainsspecialcharactersplease.invalid", "CPU ID contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.cpuidcontainsspecialcharactersplease.invalid", "CPU IDに特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.cpuidcontainsspecialcharactersplease.invalid", "CPU ID包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.cpuidcontainsspecialcharactersplease.invalid", "CPU ID包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.cpuusage.label", "CPU usage"),
        new("ja-JP", "ui.text.cpuusage.label", "CPU 使用率"),
        new("zh-CN", "ui.text.cpuusage.label", "CPU使用率"),
        new("zh-HK", "ui.text.cpuusage.label", "CPU使用率"),

        new("en-US", "ui.text.createdat.label", "Created at"),
        new("ja-JP", "ui.text.createdat.label", "作成日時"),
        new("zh-CN", "ui.text.createdat.label", "创建时间"),
        new("zh-HK", "ui.text.createdat.label", "建立時間"),

        new("en-US", "ui.text.createdby.label", "Created by"),
        new("ja-JP", "ui.text.createdby.label", "作成者"),
        new("zh-CN", "ui.text.createdby.label", "创建人"),
        new("zh-HK", "ui.text.createdby.label", "建立人"),

        new("en-US", "ui.text.createdipaddr.label", "Created IP"),
        new("ja-JP", "ui.text.createdipaddr.label", "作成IP"),
        new("zh-CN", "ui.text.createdipaddr.label", "创建 IP"),
        new("zh-HK", "ui.text.createdipaddr.label", "建立 IP"),

        new("en-US", "ui.text.createip.message", "Created IP"),
        new("ja-JP", "ui.text.createip.message", "作成IP"),
        new("zh-CN", "ui.text.createip.message", "创建 IP"),
        new("zh-HK", "ui.text.createip.message", "建立 IP"),

        new("en-US", "ui.text.creationtime.message", "Creation time"),
        new("ja-JP", "ui.text.creationtime.message", "作成時間"),
        new("zh-CN", "ui.text.creationtime.message", "创建时间"),
        new("zh-HK", "ui.text.creationtime.message", "建立時間"),

        new("en-US", "ui.text.creator.message", "Creator"),
        new("ja-JP", "ui.text.creator.message", "作成者"),
        new("zh-CN", "ui.text.creator.message", "创建人"),
        new("zh-HK", "ui.text.creator.message", "建立人"),

        new("en-US", "ui.text.creatorcontainsspecialcharactersplea.invalid", "Creator contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.creatorcontainsspecialcharactersplea.invalid", "作成者に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.creatorcontainsspecialcharactersplea.invalid", "创建人包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.creatorcontainsspecialcharactersplea.invalid", "建立人包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.csvfile.message", "CSV file"),
        new("ja-JP", "ui.text.csvfile.message", "CSV ファイル"),
        new("zh-CN", "ui.text.csvfile.message", "CSV 文件"),
        new("zh-HK", "ui.text.csvfile.message", "CSV 檔案"),

        new("en-US", "ui.text.current.hint", "Export records on the current page"),
        new("ja-JP", "ui.text.current.hint", "現在のページのレコードをエクスポート"),
        new("zh-CN", "ui.text.current.hint", "导出当前页记录"),
        new("zh-HK", "ui.text.current.hint", "匯出目前頁記錄"),

        new("en-US", "ui.text.currencycode.hint", "ISO 4217 currency code"),
        new("ja-JP", "ui.text.currencycode.hint", "ISO 4217 通貨コード"),
        new("zh-CN", "ui.text.currencycode.hint", "ISO 4217 货币代码"),
        new("zh-HK", "ui.text.currencycode.hint", "ISO 4217 貨幣代碼"),
        new("en-US", "ui.text.currencycode.invalid", "Currency code is invalid."),
        new("ja-JP", "ui.text.currencycode.invalid", "通貨コードが正しくありません。"),
        new("zh-CN", "ui.text.currencycode.invalid", "货币代码不正确。"),
        new("zh-HK", "ui.text.currencycode.invalid", "貨幣代碼不正確。"),
        new("en-US", "ui.text.currencycode.label", "Currency"),
        new("ja-JP", "ui.text.currencycode.label", "通貨"),
        new("zh-CN", "ui.text.currencycode.label", "货币"),
        new("zh-HK", "ui.text.currencycode.label", "貨幣"),
        new("en-US", "ui.text.currencycode.placeholder", "Currency"),
        new("ja-JP", "ui.text.currencycode.placeholder", "通貨"),
        new("zh-CN", "ui.text.currencycode.placeholder", "货币"),
        new("zh-HK", "ui.text.currencycode.placeholder", "貨幣"),
        new("en-US", "ui.text.currencycode.required", "Currency is required."),
        new("ja-JP", "ui.text.currencycode.required", "通貨は必須です。"),
        new("zh-CN", "ui.text.currencycode.required", "货币不能为空。"),
        new("zh-HK", "ui.text.currencycode.required", "貨幣不能為空。"),
        new("en-US", "ui.text.currencycodecontainsspecialcharacter.invalid", "Currency contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.currencycodecontainsspecialcharacter.invalid", "通貨に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.currencycodecontainsspecialcharacter.invalid", "货币包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.currencycodecontainsspecialcharacter.invalid", "貨幣包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.current.message", "Current ("),
        new("ja-JP", "ui.text.current.message", "現在("),
        new("zh-CN", "ui.text.current.message", "当前("),
        new("zh-HK", "ui.text.current.message", "目前("),

        new("en-US", "ui.text.currentdirectory.label", "Current directory:"),
        new("ja-JP", "ui.text.currentdirectory.label", "現在のディレクトリ:"),
        new("zh-CN", "ui.text.currentdirectory.label", "当前目录："),
        new("zh-HK", "ui.text.currentdirectory.label", "目前目錄："),

        new("en-US", "ui.text.currentinternallibraries.label", "Current internal database:"),
        new("ja-JP", "ui.text.currentinternallibraries.label", "現在の内部データベース："),
        new("zh-CN", "ui.text.currentinternallibraries.label", "当前内部数据库："),
        new("zh-HK", "ui.text.currentinternallibraries.label", "目前內部資料庫："),

        new("en-US", "ui.text.currentloggedinuserandmachineinformation.hint", "Current logged in user and machine information"),
        new("ja-JP", "ui.text.currentloggedinuserandmachineinformation.hint", "現在ログインしているユーザーとマシンの情報"),
        new("zh-CN", "ui.text.currentloggedinuserandmachineinformation.hint", "当前登录用户与本机信息"),
        new("zh-HK", "ui.text.currentloggedinuserandmachineinformation.hint", "目前登入用戶與本機資訊"),

        new("en-US", "ui.text.customeracknowledges.message", "Customer acknowledges"),
        new("ja-JP", "ui.text.customeracknowledges.message", "顧客承認"),
        new("zh-CN", "ui.text.customeracknowledges.message", "客户承认"),
        new("zh-HK", "ui.text.customeracknowledges.message", "客戶承認"),

        new("en-US", "ui.text.customeracknowledgescontainsspecialc.invalid", "Customer acknowledges contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.customeracknowledgescontainsspecialc.invalid", "顧客承認に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.customeracknowledgescontainsspecialc.invalid", "客户承认包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.customeracknowledgescontainsspecialc.invalid", "客戶承認包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.danglingreference.message", "Dangling reference"),
        new("ja-JP", "ui.text.danglingreference.message", "ぶら下げ引用"),
        new("zh-CN", "ui.text.danglingreference.message", "悬挂引用"),
        new("zh-HK", "ui.text.danglingreference.message", "懸掛引用"),

        new("en-US", "ui.text.database.message", "Database"),
        new("ja-JP", "ui.text.database.message", "データベース"),
        new("zh-CN", "ui.text.database.message", "数据库"),
        new("zh-HK", "ui.text.database.message", "資料庫"),

        new("en-US", "ui.text.dateformat.hint", "Date format used by this culture"),
        new("ja-JP", "ui.text.dateformat.hint", "このカルチャで使う日付形式"),
        new("zh-CN", "ui.text.dateformat.hint", "该 Culture 使用的日期格式"),
        new("zh-HK", "ui.text.dateformat.hint", "該 Culture 使用的日期格式"),
        new("en-US", "ui.text.dateformat.invalid", "Date format is invalid."),
        new("ja-JP", "ui.text.dateformat.invalid", "日付形式が正しくありません。"),
        new("zh-CN", "ui.text.dateformat.invalid", "日期格式不正确。"),
        new("zh-HK", "ui.text.dateformat.invalid", "日期格式不正確。"),
        new("en-US", "ui.text.dateformat.label", "Date format"),
        new("ja-JP", "ui.text.dateformat.label", "日付形式"),
        new("zh-CN", "ui.text.dateformat.label", "日期格式"),
        new("zh-HK", "ui.text.dateformat.label", "日期格式"),
        new("en-US", "ui.text.dateformat.placeholder", "Date format"),
        new("ja-JP", "ui.text.dateformat.placeholder", "日付形式"),
        new("zh-CN", "ui.text.dateformat.placeholder", "日期格式"),
        new("zh-HK", "ui.text.dateformat.placeholder", "日期格式"),
        new("en-US", "ui.text.dateformat.required", "Date format is required."),
        new("ja-JP", "ui.text.dateformat.required", "日付形式は必須です。"),
        new("zh-CN", "ui.text.dateformat.required", "日期格式不能为空。"),
        new("zh-HK", "ui.text.dateformat.required", "日期格式不能為空。"),
        new("en-US", "ui.text.dateformatcontainsspecialcharacter.invalid", "Date format contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.dateformatcontainsspecialcharacter.invalid", "日付形式に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.dateformatcontainsspecialcharacter.invalid", "日期格式包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.dateformatcontainsspecialcharacter.invalid", "日期格式包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.databaseconfig.label", "Database settings"),
        new("ja-JP", "ui.text.databaseconfig.label", "データベース設定"),
        new("zh-CN", "ui.text.databaseconfig.label", "数据库配置"),
        new("zh-HK", "ui.text.databaseconfig.label", "資料庫設定"),

        new("en-US", "ui.text.databaseconfigsaved.success", "Database settings saved."),
        new("ja-JP", "ui.text.databaseconfigsaved.success", "データベース設定を保存しました。"),
        new("zh-CN", "ui.text.databaseconfigsaved.success", "数据库配置已保存。"),
        new("zh-HK", "ui.text.databaseconfigsaved.success", "資料庫設定已儲存。"),

        new("en-US", "ui.text.databaseconnectiondatabase.message", "Database: {Connection.Database}"),
        new("ja-JP", "ui.text.databaseconnectiondatabase.message", "データベース：{Connection.Database}"),
        new("zh-CN", "ui.text.databaseconnectiondatabase.message", "数据库：{Connection.Database}"),
        new("zh-HK", "ui.text.databaseconnectiondatabase.message", "資料庫：{Connection.Database}"),

        new("en-US", "ui.text.databaseconnectivityprobefailed.error", "Database connectivity probe failed"),
        new("ja-JP", "ui.text.databaseconnectivityprobefailed.error", "データベースの接続性検出に失敗しました"),
        new("zh-CN", "ui.text.databaseconnectivityprobefailed.error", "数据库连通性探测失败"),
        new("zh-HK", "ui.text.databaseconnectivityprobefailed.error", "資料庫連通性探測失敗"),

        new("en-US", "ui.text.databasedatabase.message", "Database: {database}"),
        new("ja-JP", "ui.text.databasedatabase.message", "データベース：{database}"),
        new("zh-CN", "ui.text.databasedatabase.message", "数据库：{database}"),
        new("zh-HK", "ui.text.databasedatabase.message", "資料庫：{database}"),

        new("en-US", "ui.text.databasepasswordupdated.success", "Database password updated."),
        new("ja-JP", "ui.text.databasepasswordupdated.success", "データベースパスワードを更新しました。"),
        new("zh-CN", "ui.text.databasepasswordupdated.success", "数据库密码已更新。"),
        new("zh-HK", "ui.text.databasepasswordupdated.success", "資料庫密碼已更新。"),

        new("en-US", "ui.text.databasetype.hint", "Select the database type"),
        new("ja-JP", "ui.text.databasetype.hint", "データベースの種類を選択"),
        new("zh-CN", "ui.text.databasetype.hint", "选择数据库类型"),
        new("zh-HK", "ui.text.databasetype.hint", "選擇資料庫類型"),

        new("en-US", "ui.text.databasetype.label", "Database type"),
        new("ja-JP", "ui.text.databasetype.label", "データベースの種類"),
        new("zh-CN", "ui.text.databasetype.label", "数据库类型"),
        new("zh-HK", "ui.text.databasetype.label", "資料庫類型"),

        new("en-US", "ui.text.default.label", "Default"),
        new("ja-JP", "ui.text.default.label", "既定かどうか"),
        new("zh-CN", "ui.text.default.label", "是否默认"),
        new("zh-HK", "ui.text.default.label", "是否預設"),

        new("en-US", "ui.text.defaulticon.message", "Default icon"),
        new("ja-JP", "ui.text.defaulticon.message", "既定アイコン"),
        new("zh-CN", "ui.text.defaulticon.message", "默认图标"),
        new("zh-HK", "ui.text.defaulticon.message", "預設圖示"),

        new("en-US", "ui.text.defaultprinter.label", "Default printer"),
        new("ja-JP", "ui.text.defaultprinter.label", "既定のプリンター"),
        new("zh-CN", "ui.text.defaultprinter.label", "默认打印机"),
        new("zh-HK", "ui.text.defaultprinter.label", "預設印表機"),

        new("en-US", "ui.text.delete.hint", "Delete the selected records"),
        new("ja-JP", "ui.text.delete.hint", "選択したレコードを削除"),
        new("zh-CN", "ui.text.delete.hint", "删除所选记录"),
        new("zh-HK", "ui.text.delete.hint", "刪除所選記錄"),

        new("en-US", "ui.text.delete.label", "Delete"),
        new("ja-JP", "ui.text.delete.label", "削除"),
        new("zh-CN", "ui.text.delete.label", "删除"),
        new("zh-HK", "ui.text.delete.label", "刪除"),

        new("en-US", "ui.text.deletedat.label", "Deleted at"),
        new("ja-JP", "ui.text.deletedat.label", "削除日時"),
        new("zh-CN", "ui.text.deletedat.label", "删除时间"),
        new("zh-HK", "ui.text.deletedat.label", "刪除時間"),

        new("en-US", "ui.text.deletedby.label", "Deleted by"),
        new("ja-JP", "ui.text.deletedby.label", "削除者"),
        new("zh-CN", "ui.text.deletedby.label", "删除人"),
        new("zh-HK", "ui.text.deletedby.label", "刪除人"),

        new("en-US", "ui.text.deletedipaddr.label", "Deleted IP"),
        new("ja-JP", "ui.text.deletedipaddr.label", "削除IP"),
        new("zh-CN", "ui.text.deletedipaddr.label", "删除 IP"),
        new("zh-HK", "ui.text.deletedipaddr.label", "刪除 IP"),

        new("en-US", "ui.text.deleted.confirm", "Deleted"),
        new("ja-JP", "ui.text.deleted.confirm", "削除済み"),
        new("zh-CN", "ui.text.deleted.confirm", "是否删除"),
        new("zh-HK", "ui.text.deleted.confirm", "是否刪除"),

        new("en-US", "ui.text.deletedrecords.message", "Deleted "),
        new("ja-JP", "ui.text.deletedrecords.message", "削除しました "),
        new("zh-CN", "ui.text.deletedrecords.message", "已删除 "),
        new("zh-HK", "ui.text.deletedrecords.message", "已刪除 "),

        new("en-US", "ui.text.deletedrole.message", "Deleted role:"),
        new("ja-JP", "ui.text.deletedrole.message", "削除されたロール："),
        new("zh-CN", "ui.text.deletedrole.message", "已删除角色："),
        new("zh-HK", "ui.text.deletedrole.message", "已刪除角色："),

        new("en-US", "ui.text.deleteduser.message", "Deleted user:"),
        new("ja-JP", "ui.text.deleteduser.message", "削除されたユーザー："),
        new("zh-CN", "ui.text.deleteduser.message", "已删除用户："),
        new("zh-HK", "ui.text.deleteduser.message", "已刪除用戶："),

        new("en-US", "ui.text.deleteip.message", "Delete IP"),
        new("ja-JP", "ui.text.deleteip.message", "IPを削除する"),
        new("zh-CN", "ui.text.deleteip.message", "删除IP"),
        new("zh-HK", "ui.text.deleteip.message", "刪除IP"),

        new("en-US", "ui.text.deleteculture.label", "DeleteCulture"),
        new("ja-JP", "ui.text.deleteculture.label", "言語を削除"),
        new("zh-CN", "ui.text.deleteculture.label", "删除语言"),
        new("zh-HK", "ui.text.deleteculture.label", "刪除語言"),

        new("en-US", "ui.text.deleteculturefailed.error", "DeleteCulturefailed"),
        new("ja-JP", "ui.text.deleteculturefailed.error", "言語の削除に失敗しました"),
        new("zh-CN", "ui.text.deleteculturefailed.error", "删除语言失败"),
        new("zh-HK", "ui.text.deleteculturefailed.error", "刪除語言失敗"),

        new("en-US", "ui.text.deletemark.message", "Delete mark"),
        new("ja-JP", "ui.text.deletemark.message", "削除フラグ"),
        new("zh-CN", "ui.text.deletemark.message", "删除标记"),
        new("zh-HK", "ui.text.deletemark.message", "刪除標記"),

        new("en-US", "ui.text.deleteperms.message", "Delete system menus"),
        new("ja-JP", "ui.text.deleteperms.message", "システムメニューを削除する"),
        new("zh-CN", "ui.text.deleteperms.message", "删除系统菜单"),
        new("zh-HK", "ui.text.deleteperms.message", "刪除系統選單"),

        new("en-US", "ui.text.deleteperson.message", "Deleted by"),
        new("ja-JP", "ui.text.deleteperson.message", "削除者"),
        new("zh-CN", "ui.text.deleteperson.message", "删除人"),
        new("zh-HK", "ui.text.deleteperson.message", "刪除人"),

        new("en-US", "ui.text.deleterole.message", "Delete role"),
        new("ja-JP", "ui.text.deleterole.message", "ロールを削除"),
        new("zh-CN", "ui.text.deleterole.message", "删除角色"),
        new("zh-HK", "ui.text.deleterole.message", "刪除角色"),

        new("en-US", "ui.text.deletetime.message", "Delete time"),
        new("ja-JP", "ui.text.deletetime.message", "削除日時"),
        new("zh-CN", "ui.text.deletetime.message", "删除时间"),
        new("zh-HK", "ui.text.deletetime.message", "刪除時間"),

        new("en-US", "ui.text.deletetranslation.label", "DeleteTranslation"),
        new("ja-JP", "ui.text.deletetranslation.label", "翻訳を削除"),
        new("zh-CN", "ui.text.deletetranslation.label", "删除翻译"),
        new("zh-HK", "ui.text.deletetranslation.label", "刪除翻譯"),

        new("en-US", "ui.text.deletetranslationfailed.error", "DeleteTranslationfailed"),
        new("ja-JP", "ui.text.deletetranslationfailed.error", "翻訳の削除に失敗しました"),
        new("zh-CN", "ui.text.deletetranslationfailed.error", "删除翻译失败"),
        new("zh-HK", "ui.text.deletetranslationfailed.error", "刪除翻譯失敗"),

        new("en-US", "ui.text.deleteuser.message", "Delete user"),
        new("ja-JP", "ui.text.deleteuser.message", "ユーザーを削除"),
        new("zh-CN", "ui.text.deleteuser.message", "删除用户"),
        new("zh-HK", "ui.text.deleteuser.message", "刪除用戶"),

        new("en-US", "ui.text.deleteuserrole.message", "Delete User Roles"),
        new("ja-JP", "ui.text.deleteuserrole.message", "ユーザーの役割を削除"),
        new("zh-CN", "ui.text.deleteuserrole.message", "删除角色用户"),
        new("zh-HK", "ui.text.deleteuserrole.message", "刪除角色用戶"),

        new("en-US", "ui.text.description.label", "Description"),
        new("ja-JP", "ui.text.description.label", "説明"),
        new("zh-CN", "ui.text.description.label", "说明"),
        new("zh-HK", "ui.text.description.label", "說明"),

        new("en-US", "ui.text.descriptioncontainsspecialcharacters.invalid", "Description contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.descriptioncontainsspecialcharacters.invalid", "説明に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.descriptioncontainsspecialcharacters.invalid", "说明包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.descriptioncontainsspecialcharacters.invalid", "說明包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.descriptionsynchronizationwillnotexecuteinitdb.message", "Description: Synchronization will not execute InitDb"),
        new("ja-JP", "ui.text.descriptionsynchronizationwillnotexecuteinitdb.message", "説明：同期ではInitDbは実行されません"),
        new("zh-CN", "ui.text.descriptionsynchronizationwillnotexecuteinitdb.message", "说明：同步不会执行 InitDb"),
        new("zh-HK", "ui.text.descriptionsynchronizationwillnotexecuteinitdb.message", "說明：同步不會執行 InitDb"),

        new("en-US", "ui.text.details.hint", "View details of the selected record"),
        new("ja-JP", "ui.text.details.hint", "選択したレコードの明細を表示"),
        new("zh-CN", "ui.text.details.hint", "查看所选记录明细"),
        new("zh-HK", "ui.text.details.hint", "查看所選記錄明細"),

        new("en-US", "ui.text.developer.message", "Developer:"),
        new("ja-JP", "ui.text.developer.message", "開発者："),
        new("zh-CN", "ui.text.developer.message", "开发者："),
        new("zh-HK", "ui.text.developer.message", "開發者："),

        new("en-US", "ui.text.n5developersmayupdatethesetermswhenneces.message", "5. Developers may update these terms when necessary; continued use shall be deemed acceptance of the updated terms."),
        new("ja-JP", "ui.text.n5developersmayupdatethesetermswhenneces.message", "5. 開発者は必要に応じてこれらの規約を更新できます。継続して使用すると、更新された規約に同意したものとみなされます。"),
        new("zh-CN", "ui.text.n5developersmayupdatethesetermswhenneces.message", "5. 开发者可在必要时更新本条款；继续使用即视为接受更新后的条款。"),
        new("zh-HK", "ui.text.n5developersmayupdatethesetermswhenneces.message", "5. 開發者可在必要時更新本條款；繼續使用即視為接受更新後的條款。"),

        new("en-US", "ui.text.directory.label", "Directory"),
        new("ja-JP", "ui.text.directory.label", "ディレクトリ"),
        new("zh-CN", "ui.text.directory.label", "目录"),
        new("zh-HK", "ui.text.directory.label", "目錄"),

        new("en-US", "ui.text.directorydeselected.message", "Directory deselected"),
        new("ja-JP", "ui.text.directorydeselected.message", "カタログの選択がキャンセルされました"),
        new("zh-CN", "ui.text.directorydeselected.message", "已取消选择目录"),
        new("zh-HK", "ui.text.directorydeselected.message", "已取消選擇目錄"),

        new("en-US", "ui.text.directorydoesnotexist.message", "Directory does not exist."),
        new("ja-JP", "ui.text.directorydoesnotexist.message", "ディレクトリが存在しません。"),
        new("zh-CN", "ui.text.directorydoesnotexist.message", "目录不存在。"),
        new("zh-HK", "ui.text.directorydoesnotexist.message", "目錄不存在。"),

        new("en-US", "ui.text.directoryisinvalid.invalid", "Directory is invalid"),
        new("ja-JP", "ui.text.directoryisinvalid.invalid", "目录が無効です"),
        new("zh-CN", "ui.text.directoryisinvalid.invalid", "目录无效"),
        new("zh-HK", "ui.text.directoryisinvalid.invalid", "目錄無效"),

        new("en-US", "ui.text.directoryprompt.message", "Directory prompt"),
        new("ja-JP", "ui.text.directoryprompt.message", "ディレクトリのヒント"),
        new("zh-CN", "ui.text.directoryprompt.message", "目录提示"),
        new("zh-HK", "ui.text.directoryprompt.message", "目錄提示"),

        new("en-US", "ui.text.directorysavedfilefileworkworkbackupbackup.message", "Directory saved File={File} Work={Work} Backup={Backup}"),
        new("ja-JP", "ui.text.directorysavedfilefileworkworkbackupbackup.message", "ディレクトリが保存されました File={File} Work={Work} Backup={Backup}"),
        new("zh-CN", "ui.text.directorysavedfilefileworkworkbackupbackup.message", "目录已保存 File={File} Work={Work} Backup={Backup}"),
        new("zh-HK", "ui.text.directorysavedfilefileworkworkbackupbackup.message", "目錄已儲存 File={File} Work={Work} Backup={Backup}"),

        new("en-US", "ui.text.directoryselected.message", "Directory selected"),
        new("ja-JP", "ui.text.directoryselected.message", "選択済みのディレクトリ"),
        new("zh-CN", "ui.text.directoryselected.message", "已选择目录"),
        new("zh-HK", "ui.text.directoryselected.message", "已選擇目錄"),

        new("en-US", "ui.text.directoryselected2.message", "Directory selected:"),
        new("ja-JP", "ui.text.directoryselected2.message", "選択したディレクトリ："),
        new("zh-CN", "ui.text.directoryselected2.message", "已选择目录："),
        new("zh-HK", "ui.text.directoryselected2.message", "已選擇目錄："),

        new("en-US", "ui.text.disk.label", "Disk "),
        new("ja-JP", "ui.text.disk.label", "ディスク "),
        new("zh-CN", "ui.text.disk.label", "硬盘 "),
        new("zh-HK", "ui.text.disk.label", "硬盤 "),

        new("en-US", "ui.text.diskinfo.label", "Disk information"),
        new("ja-JP", "ui.text.diskinfo.label", "ディスク情報"),
        new("zh-CN", "ui.text.diskinfo.label", "硬盘信息"),
        new("zh-HK", "ui.text.diskinfo.label", "硬盤資訊"),

        new("en-US", "ui.text.diskusage.label", "Disk usage"),
        new("ja-JP", "ui.text.diskusage.label", "ディスク使用率"),
        new("zh-CN", "ui.text.diskusage.label", "硬盘使用率"),
        new("zh-HK", "ui.text.diskusage.label", "硬盤使用率"),

        new("en-US", "ui.text.displayname.invalid", "Display name format is invalid."),
        new("ja-JP", "ui.text.displayname.invalid", "表示名の形式が正しくありません。"),
        new("zh-CN", "ui.text.displayname.invalid", "显示名称格式不正确。"),
        new("zh-HK", "ui.text.displayname.invalid", "顯示名稱格式不正確。"),

        new("en-US", "ui.text.displayname.label", "Display name"),
        new("ja-JP", "ui.text.displayname.label", "表示名"),
        new("zh-CN", "ui.text.displayname.label", "显示名称"),
        new("zh-HK", "ui.text.displayname.label", "顯示名稱"),

        new("en-US", "ui.text.displaynamecannotbeempty.required", "Display name cannot be empty."),
        new("ja-JP", "ui.text.displaynamecannotbeempty.required", "表示名は空にできません。"),
        new("zh-CN", "ui.text.displaynamecannotbeempty.required", "显示名称不能为空。"),
        new("zh-HK", "ui.text.displaynamecannotbeempty.required", "顯示名稱不能為空。"),

        new("en-US", "ui.text.displaynamecontainsspecialcharacters.invalid", "Display name contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.displaynamecontainsspecialcharacters.invalid", "表示名に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.displaynamecontainsspecialcharacters.invalid", "显示名称包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.displaynamecontainsspecialcharacters.invalid", "顯示名稱包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.disposalofoldparts.message", "Disposal of old parts"),
        new("ja-JP", "ui.text.disposalofoldparts.message", "旧部品処理"),
        new("zh-CN", "ui.text.disposalofoldparts.message", "旧部品处理"),
        new("zh-HK", "ui.text.disposalofoldparts.message", "舊部品處理"),

        new("en-US", "ui.text.disposalofoldpartscontainsspecialcha.invalid", "Disposal of old parts contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.disposalofoldpartscontainsspecialcha.invalid", "旧部品処理に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.disposalofoldpartscontainsspecialcha.invalid", "旧部品处理包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.disposalofoldpartscontainsspecialcha.invalid", "舊部品處理包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.distinguish.message", "Category"),
        new("ja-JP", "ui.text.distinguish.message", "区分"),
        new("zh-CN", "ui.text.distinguish.message", "区分"),
        new("zh-HK", "ui.text.distinguish.message", "區分"),

        new("en-US", "ui.text.distinguishcontainsspecialcharacters.invalid", "Category contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.distinguishcontainsspecialcharacters.invalid", "区分に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.distinguishcontainsspecialcharacters.invalid", "区分包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.distinguishcontainsspecialcharacters.invalid", "區分包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.download.label", "Download"),
        new("ja-JP", "ui.text.download.label", "ダウンロード"),
        new("zh-CN", "ui.text.download.label", "下载"),
        new("zh-HK", "ui.text.download.label", "下載"),

        new("en-US", "ui.text.downloadexcludedchangelist.hint", "Download the excluded engineering change list."),
        new("ja-JP", "ui.text.downloadexcludedchangelist.hint", "除外された設計変更リストをダウンロードします。"),
        new("zh-CN", "ui.text.downloadexcludedchangelist.hint", "下载被排除的设变清单"),
        new("zh-HK", "ui.text.downloadexcludedchangelist.hint", "下載被排除的設變清單"),

        new("en-US", "ui.text.downloadexclusionlist.message", "Download exclusion list"),
        new("ja-JP", "ui.text.downloadexclusionlist.message", "除外リストをダウンロード"),
        new("zh-CN", "ui.text.downloadexclusionlist.message", "下载排除清单"),
        new("zh-HK", "ui.text.downloadexclusionlist.message", "下載排除清單"),

        new("en-US", "ui.text.downloadprevieweddatatoexcel.hint", "Download the previewed data to Excel."),
        new("ja-JP", "ui.text.downloadprevieweddatatoexcel.hint", "プレビューしたデータをExcelにダウンロードします。"),
        new("zh-CN", "ui.text.downloadprevieweddatatoexcel.hint", "将预览到的数据下载到Excel"),
        new("zh-HK", "ui.text.downloadprevieweddatatoexcel.hint", "將預覽到的資料下載到Excel"),

        new("en-US", "ui.text.draft.message", "Draft"),
        new("ja-JP", "ui.text.draft.message", "ドラフト"),
        new("zh-CN", "ui.text.draft.message", "草稿"),
        new("zh-HK", "ui.text.draft.message", "草稿"),

        new("en-US", "ui.text.driveletter.label", "Drive"),
        new("ja-JP", "ui.text.driveletter.label", "ドライブ"),
        new("zh-CN", "ui.text.driveletter.label", "盘符"),
        new("zh-HK", "ui.text.driveletter.label", "盤符"),

        new("en-US", "ui.text.drivername.label", "Driver"),
        new("ja-JP", "ui.text.drivername.label", "ドライバー"),
        new("zh-CN", "ui.text.drivername.label", "驱动"),
        new("zh-HK", "ui.text.drivername.label", "驅動"),

        new("en-US", "ui.text.driverversion.label", "Driver version"),
        new("ja-JP", "ui.text.driverversion.label", "ドライバーバージョン"),
        new("zh-CN", "ui.text.driverversion.label", "驱动版本"),
        new("zh-HK", "ui.text.driverversion.label", "驅動版本"),

        new("en-US", "ui.text.ecnexclusionfile.message", "Ecn exclusion list"),
        new("ja-JP", "ui.text.ecnexclusionfile.message", "Ecn除外リスト"),
        new("zh-CN", "ui.text.ecnexclusionfile.message", "Ecn排除清单"),
        new("zh-HK", "ui.text.ecnexclusionfile.message", "Ecn排除清單"),

        new("en-US", "ui.text.ecnexclusionlistdatetimenowyyyymmddhhmmssxlsx.message", "Ecn exclusion list_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx"),
        new("ja-JP", "ui.text.ecnexclusionlistdatetimenowyyyymmddhhmmssxlsx.message", "Ecn除外リスト_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx"),
        new("zh-CN", "ui.text.ecnexclusionlistdatetimenowyyyymmddhhmmssxlsx.message", "Ecn排除清单_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx"),
        new("zh-HK", "ui.text.ecnexclusionlistdatetimenowyyyymmddhhmmssxlsx.message", "Ecn排除清單_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx"),

        new("en-US", "ui.text.ecnmaster.message", "EcHeader"),
        new("ja-JP", "ui.text.ecnmaster.message", "設変ヘッダ"),
        new("zh-CN", "ui.text.ecnmaster.message", "设变主表"),
        new("zh-HK", "ui.text.ecnmaster.message", "設變主表"),

        new("en-US", "ui.text.ecnmeeting.message", "Ecn meeting"),
        new("ja-JP", "ui.text.ecnmeeting.message", "設変会議"),
        new("zh-CN", "ui.text.ecnmeeting.message", "设变会议"),
        new("zh-HK", "ui.text.ecnmeeting.message", "設變會議"),

        new("en-US", "ui.text.ecnmeetingcontainsspecialcharactersp.invalid", "Ecn meeting contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.ecnmeetingcontainsspecialcharactersp.invalid", "設変会議に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.ecnmeetingcontainsspecialcharactersp.invalid", "设变会议包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.ecnmeetingcontainsspecialcharactersp.invalid", "設變會議包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.ecnno.label", "Ecn No."),
        new("ja-JP", "ui.text.ecnno.label", "設計変更番号"),
        new("zh-CN", "ui.text.ecnno.label", "设变号"),
        new("zh-HK", "ui.text.ecnno.label", "設變號"),

        new("en-US", "ui.text.ecnnumber.message", "Ecn number"),
        new("ja-JP", "ui.text.ecnnumber.message", "設変番号"),
        new("zh-CN", "ui.text.ecnnumber.message", "设变号码"),
        new("zh-HK", "ui.text.ecnnumber.message", "設變號碼"),

        new("en-US", "ui.text.ecnnumbercontainsspecialcharacterspl.invalid", "Ecn number contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.ecnnumbercontainsspecialcharacterspl.invalid", "設変番号に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.ecnnumbercontainsspecialcharacterspl.invalid", "设变号码包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.ecnnumbercontainsspecialcharacterspl.invalid", "設變號碼包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.ecnpreviewdatetimenowyyyymmddhhmmssxlsx.message", "Ecn preview_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx"),
        new("ja-JP", "ui.text.ecnpreviewdatetimenowyyyymmddhhmmssxlsx.message", "Ecnプレビュー_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx"),
        new("zh-CN", "ui.text.ecnpreviewdatetimenowyyyymmddhhmmssxlsx.message", "Ecn预览_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx"),
        new("zh-HK", "ui.text.ecnpreviewdatetimenowyyyymmddhhmmssxlsx.message", "Ecn預覽_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx"),

        new("en-US", "ui.text.ecnpreviewfile.message", "Ecn preview"),
        new("ja-JP", "ui.text.ecnpreviewfile.message", "Ecnプレビュー"),
        new("zh-CN", "ui.text.ecnpreviewfile.message", "Ecn预览"),
        new("zh-HK", "ui.text.ecnpreviewfile.message", "Ecn預覽"),

        new("en-US", "ui.text.ecnquery.hint", "Open engineering change query"),
        new("ja-JP", "ui.text.ecnquery.hint", "設変検索を開く"),
        new("zh-CN", "ui.text.ecnquery.hint", "打开设变查询"),
        new("zh-HK", "ui.text.ecnquery.hint", "開啟設變查詢"),

        new("en-US", "ui.text.ecnquery.menu", "Ec Query"),
        new("ja-JP", "ui.text.ecnquery.menu", "設変検索"),
        new("zh-CN", "ui.text.ecnquery.menu", "设变查询"),
        new("zh-HK", "ui.text.ecnquery.menu", "設變查詢"),

        new("en-US", "ui.text.ecsubtxtnotfound.message", "Ec-sub.txt not found."),
        new("ja-JP", "ui.text.ecsubtxtnotfound.message", "ec-sub.txtが見つかりません。"),
        new("zh-CN", "ui.text.ecsubtxtnotfound.message", "未找到 ec-sub.txt。"),
        new("zh-HK", "ui.text.ecsubtxtnotfound.message", "未找到 ec-sub.txt。"),

        new("en-US", "ui.text.ectxtnotfound.message", "Ec.txt not found."),
        new("ja-JP", "ui.text.ectxtnotfound.message", "ec.txtが見つかりません。"),
        new("zh-CN", "ui.text.ectxtnotfound.message", "未找到 ec.txt。"),
        new("zh-HK", "ui.text.ectxtnotfound.message", "未找到 ec.txt。"),

        new("en-US", "ui.text.edit.hint", "Edit the selected record"),
        new("ja-JP", "ui.text.edit.hint", "選択したレコードを編集"),
        new("zh-CN", "ui.text.edit.hint", "编辑所选记录"),
        new("zh-HK", "ui.text.edit.hint", "編輯所選記錄"),

        new("en-US", "ui.text.edit.label", "Edit"),
        new("ja-JP", "ui.text.edit.label", "編集"),
        new("zh-CN", "ui.text.edit.label", "编辑"),
        new("zh-HK", "ui.text.edit.label", "編輯"),

        new("en-US", "ui.text.editculture.label", "Edit Culture"),
        new("ja-JP", "ui.text.editculture.label", "言語編集"),
        new("zh-CN", "ui.text.editculture.label", "编辑语言"),
        new("zh-HK", "ui.text.editculture.label", "編輯語言"),

        new("en-US", "ui.text.editperms.message", "Edit Menus"),
        new("ja-JP", "ui.text.editperms.message", "メニュー編集"),
        new("zh-CN", "ui.text.editperms.message", "编辑系统菜单"),
        new("zh-HK", "ui.text.editperms.message", "編輯系統選單"),

        new("en-US", "ui.text.editrole.message", "Edit role"),
        new("ja-JP", "ui.text.editrole.message", "役割編集"),
        new("zh-CN", "ui.text.editrole.message", "编辑角色"),
        new("zh-HK", "ui.text.editrole.message", "編輯角色"),

        new("en-US", "ui.text.editroleperms.message", "Edit Role Menuss"),
        new("ja-JP", "ui.text.editroleperms.message", "ロールメニュー編集"),
        new("zh-CN", "ui.text.editroleperms.message", "编辑角色菜单"),
        new("zh-HK", "ui.text.editroleperms.message", "編輯角色選單"),

        new("en-US", "ui.text.edittranslation.label", "Edit Translation"),
        new("ja-JP", "ui.text.edittranslation.label", "翻訳編集"),
        new("zh-CN", "ui.text.edittranslation.label", "编辑翻译"),
        new("zh-HK", "ui.text.edittranslation.label", "編輯翻譯"),

        new("en-US", "ui.text.edituser.message", "Edit user"),
        new("ja-JP", "ui.text.edituser.message", "ユーザーの編集"),
        new("zh-CN", "ui.text.edituser.message", "编辑用户"),
        new("zh-HK", "ui.text.edituser.message", "編輯用戶"),

        new("en-US", "ui.text.edituserrole.message", "Edit User Roles"),
        new("ja-JP", "ui.text.edituserrole.message", "ユーザー役割編集"),
        new("zh-CN", "ui.text.edituserrole.message", "编辑角色用户"),
        new("zh-HK", "ui.text.edituserrole.message", "編輯角色用戶"),

        new("en-US", "ui.text.enabled.label", "Enabled"),
        new("ja-JP", "ui.text.enabled.label", "有効かどうか"),
        new("zh-CN", "ui.text.enabled.label", "是否启用"),
        new("zh-HK", "ui.text.enabled.label", "是否啟用"),

        new("en-US", "ui.text.isdeleted.label", "Deleted"),
        new("ja-JP", "ui.text.isdeleted.label", "削除済み"),
        new("zh-CN", "ui.text.isdeleted.label", "是否删除"),
        new("zh-HK", "ui.text.isdeleted.label", "是否刪除"),

        new("en-US", "ui.text.enddate.placeholder", "End date"),
        new("ja-JP", "ui.text.enddate.placeholder", "終了日"),
        new("zh-CN", "ui.text.enddate.placeholder", "结束日期"),
        new("zh-HK", "ui.text.enddate.placeholder", "結束日期"),

        new("en-US", "ui.text.endtime.placeholder", "End time"),
        new("ja-JP", "ui.text.endtime.placeholder", "終了時刻"),
        new("zh-CN", "ui.text.endtime.placeholder", "结束时间"),
        new("zh-HK", "ui.text.endtime.placeholder", "結束時間"),

        new("en-US", "ui.text.enduser.message", "End user"),
        new("ja-JP", "ui.text.enduser.message", "エンドユーザー"),
        new("zh-CN", "ui.text.enduser.message", "终端用户"),
        new("zh-HK", "ui.text.enduser.message", "終端用戶"),

        new("en-US", "ui.text.engineering.message", "Engineering:"),
        new("ja-JP", "ui.text.engineering.message", "エンジニアリング:"),
        new("zh-CN", "ui.text.engineering.message", "工程："),
        new("zh-HK", "ui.text.engineering.message", "工程："),

        new("en-US", "ui.text.enter.message", "Enter"),
        new("ja-JP", "ui.text.enter.message", "入力"),
        new("zh-CN", "ui.text.enter.message", "录入"),
        new("zh-HK", "ui.text.enter.message", "錄入"),

        new("en-US", "ui.text.enterthepagenumberandpressenterorclickjump.message", "Enter the page number and press Enter or click Jump"),
        new("ja-JP", "ui.text.enterthepagenumberandpressenterorclickjump.message", "ページ番号を入力してからEnterキーを押すか、ジャンプをクリックしてください"),
        new("zh-CN", "ui.text.enterthepagenumberandpressenterorclickjump.message", "输入页码后回车或点跳转"),
        new("zh-HK", "ui.text.enterthepagenumberandpressenterorclickjump.message", "輸入頁碼後回車或點跳轉"),

        new("en-US", "ui.text.errordetails.error", "Error details"),
        new("ja-JP", "ui.text.errordetails.error", "エラーの詳細"),
        new("zh-CN", "ui.text.errordetails.error", "错误明细"),
        new("zh-HK", "ui.text.errordetails.error", "錯誤明細"),

        new("en-US", "ui.text.errormessage.error", "Error message"),
        new("ja-JP", "ui.text.errormessage.error", "エラーメッセージ"),
        new("zh-CN", "ui.text.errormessage.error", "错误消息"),
        new("zh-HK", "ui.text.errormessage.error", "錯誤消息"),

        new("en-US", "ui.text.excel.message", "The Excel file is empty."),
        new("ja-JP", "ui.text.excel.message", "Excel ファイルが空です。"),
        new("zh-CN", "ui.text.excel.message", "Excel 文件为空。"),
        new("zh-HK", "ui.text.excel.message", "Excel 檔案為空。"),

        new("en-US", "ui.text.excelworkbook.message", "Excel workbook"),
        new("ja-JP", "ui.text.excelworkbook.message", "Excel ブック"),
        new("zh-CN", "ui.text.excelworkbook.message", "Excel 工作簿"),
        new("zh-HK", "ui.text.excelworkbook.message", "Excel 工作簿"),

        new("en-US", "ui.text.exceptioncaughtsourcesource.message", "Exception caught Source={Source}"),
        new("ja-JP", "ui.text.exceptioncaughtsourcesource.message", "例外がキャッチされました Source={Source}"),
        new("zh-CN", "ui.text.exceptioncaughtsourcesource.message", "异常已捕获 Source={Source}"),
        new("zh-HK", "ui.text.exceptioncaughtsourcesource.message", "異常已捕獲 Source={Source}"),

        new("en-US", "ui.text.exclude.message", "Exclude"),
        new("ja-JP", "ui.text.exclude.message", "除外"),
        new("zh-CN", "ui.text.exclude.message", "排除"),
        new("zh-HK", "ui.text.exclude.message", "排除"),

        new("en-US", "ui.text.excluderesultexclusionscountitems.message", "Exclude {result.Exclusions.Count} items."),
        new("ja-JP", "ui.text.excluderesultexclusionscountitems.message", "{result.Exclusions.Count}件を除外します。"),
        new("zh-CN", "ui.text.excluderesultexclusionscountitems.message", "排除 {result.Exclusions.Count} 条。"),
        new("zh-HK", "ui.text.excluderesultexclusionscountitems.message", "排除 {result.Exclusions.Count} 條。"),

        new("en-US", "ui.text.excluderesultexclusionscountn0items.message", "Exclude: {result.Exclusions.Count:N0} items"),
        new("ja-JP", "ui.text.excluderesultexclusionscountn0items.message", "除外：{result.Exclusions.Count:N0}件"),
        new("zh-CN", "ui.text.excluderesultexclusionscountn0items.message", "排除：{result.Exclusions.Count:N0} 条"),
        new("zh-HK", "ui.text.excluderesultexclusionscountn0items.message", "排除：{result.Exclusions.Count:N0} 條"),

        new("en-US", "ui.text.exclusioncountn0items.message", "{exclusionCount:N0} items"),
        new("ja-JP", "ui.text.exclusioncountn0items.message", "{exclusionCount:N0} アイテム"),
        new("zh-CN", "ui.text.exclusioncountn0items.message", "{exclusionCount:N0} 条"),
        new("zh-HK", "ui.text.exclusioncountn0items.message", "{exclusionCount:N0} 條"),

        new("en-US", "ui.text.exclusionlist.hint", "View change orders excluded from this import"),
        new("ja-JP", "ui.text.exclusionlist.hint", "今回の取込から除外された設変を表示"),
        new("zh-CN", "ui.text.exclusionlist.hint", "查看本次导入排除的设变清单"),
        new("zh-HK", "ui.text.exclusionlist.hint", "查看本次匯入排除的設變清單"),

        new("en-US", "ui.text.exclusionlist.label", "Exclusion List"),
        new("ja-JP", "ui.text.exclusionlist.label", "除外リスト"),
        new("zh-CN", "ui.text.exclusionlist.label", "排除清单"),
        new("zh-HK", "ui.text.exclusionlist.label", "排除清單"),

        new("en-US", "ui.text.exclusionlist.title", "Exclusion List"),
        new("ja-JP", "ui.text.exclusionlist.title", "除外リスト"),
        new("zh-CN", "ui.text.exclusionlist.title", "排除清单"),
        new("zh-HK", "ui.text.exclusionlist.title", "排除清單"),

        new("en-US", "ui.text.execute.message", "Execute"),
        new("ja-JP", "ui.text.execute.message", "実行"),
        new("zh-CN", "ui.text.execute.message", "执行"),
        new("zh-HK", "ui.text.execute.message", "執行"),

        new("en-US", "ui.text.exitprogram.hint", "Exit the current program"),
        new("ja-JP", "ui.text.exitprogram.hint", "現在のプログラムを終了"),
        new("zh-CN", "ui.text.exitprogram.hint", "退出当前程序"),
        new("zh-HK", "ui.text.exitprogram.hint", "退出目前程式"),

        new("en-US", "ui.text.export.hint", "Export the current list"),
        new("ja-JP", "ui.text.export.hint", "現在の一覧をエクスポート"),
        new("zh-CN", "ui.text.export.hint", "导出当前列表"),
        new("zh-HK", "ui.text.export.hint", "匯出目前清單"),

        new("en-US", "ui.text.export.label", "Export"),
        new("ja-JP", "ui.text.export.label", "エクスポート"),
        new("zh-CN", "ui.text.export.label", "导出"),
        new("zh-HK", "ui.text.export.label", "匯出"),

        new("en-US", "ui.text.extfield.label", "Extra field"),
        new("ja-JP", "ui.text.extfield.label", "拡張フィールド"),
        new("zh-CN", "ui.text.extfield.label", "扩展字段"),
        new("zh-HK", "ui.text.extfield.label", "擴展欄位"),

        new("en-US", "ui.text.exportcanceled.message", "Export canceled"),
        new("ja-JP", "ui.text.exportcanceled.message", "エクスポートがキャンセルされました"),
        new("zh-CN", "ui.text.exportcanceled.message", "已取消导出"),
        new("zh-HK", "ui.text.exportcanceled.message", "已取消匯出"),

        new("en-US", "ui.text.exportcanceledlabel.message", "Export canceled {label}."),
        new("ja-JP", "ui.text.exportcanceledlabel.message", "{label}のエクスポートがキャンセルされました。"),
        new("zh-CN", "ui.text.exportcanceledlabel.message", "已取消导出{label}。"),
        new("zh-HK", "ui.text.exportcanceledlabel.message", "已取消匯出{label}。"),

        new("en-US", "ui.text.exportcanceledculture.success", "Export canceledCulture。"),
        new("ja-JP", "ui.text.exportcanceledculture.success", "言語のエクスポートをキャンセルしました。"),
        new("zh-CN", "ui.text.exportcanceledculture.success", "已取消导出语言。"),
        new("zh-HK", "ui.text.exportcanceledculture.success", "已取消匯出語言。"),

        new("en-US", "ui.text.exportcanceledtranslation.success", "Export canceledTranslation。"),
        new("ja-JP", "ui.text.exportcanceledtranslation.success", "翻訳のエクスポートをキャンセルしました。"),
        new("zh-CN", "ui.text.exportcanceledtranslation.success", "已取消导出翻译。"),
        new("zh-HK", "ui.text.exportcanceledtranslation.success", "已取消匯出翻譯。"),

        new("en-US", "ui.text.exportcompleted.success", "Export completed"),
        new("ja-JP", "ui.text.exportcompleted.success", "エクスポートが完了しました"),
        new("zh-CN", "ui.text.exportcompleted.success", "导出完成"),
        new("zh-HK", "ui.text.exportcompleted.success", "匯出完成"),

        new("en-US", "ui.text.exportdialogshowsfailedtitle.error", "Export dialog shows failed: {Title}"),
        new("ja-JP", "ui.text.exportdialogshowsfailedtitle.error", "エクスポートダイアログに失敗したと表示される: {Title}"),
        new("zh-CN", "ui.text.exportdialogshowsfailedtitle.error", "导出对话框显示失败：{Title}"),
        new("zh-HK", "ui.text.exportdialogshowsfailedtitle.error", "匯出對話框顯示失敗：{Title}"),

        new("en-US", "ui.text.exportexclusionlist.message", "Export exclusion list"),
        new("ja-JP", "ui.text.exportexclusionlist.message", "輸出除外リスト"),
        new("zh-CN", "ui.text.exportexclusionlist.message", "导出排除清单"),
        new("zh-HK", "ui.text.exportexclusionlist.message", "匯出排除清單"),

        new("en-US", "ui.text.exportfailed.error", "Export failed"),
        new("ja-JP", "ui.text.exportfailed.error", "エクスポートに失敗しました"),
        new("zh-CN", "ui.text.exportfailed.error", "导出失败"),
        new("zh-HK", "ui.text.exportfailed.error", "匯出失敗"),

        new("en-US", "ui.text.exportculturefailed.error", "ExportCulturefailed"),
        new("ja-JP", "ui.text.exportculturefailed.error", "言語のエクスポートに失敗しました"),
        new("zh-CN", "ui.text.exportculturefailed.error", "导出语言失败"),
        new("zh-HK", "ui.text.exportculturefailed.error", "匯出語言失敗"),

        new("en-US", "ui.text.exportpreview.message", "Export preview"),
        new("ja-JP", "ui.text.exportpreview.message", "プレビューのエクスポート"),
        new("zh-CN", "ui.text.exportpreview.message", "导出预览"),
        new("zh-HK", "ui.text.exportpreview.message", "匯出預覽"),

        new("en-US", "ui.text.exportresults.message", "Export results"),
        new("ja-JP", "ui.text.exportresults.message", "結果のエクスポート"),
        new("zh-CN", "ui.text.exportresults.message", "导出结果"),
        new("zh-HK", "ui.text.exportresults.message", "匯出結果"),

        new("en-US", "ui.text.exportsuccessful.success", "Export successful:"),
        new("ja-JP", "ui.text.exportsuccessful.success", "エクスポートが成功しました:"),
        new("zh-CN", "ui.text.exportsuccessful.success", "导出成功："),
        new("zh-HK", "ui.text.exportsuccessful.success", "匯出成功："),

        new("en-US", "ui.text.exporttranslationfailed.error", "ExportTranslationfailed"),
        new("ja-JP", "ui.text.exporttranslationfailed.error", "翻訳のエクスポートに失敗しました"),
        new("zh-CN", "ui.text.exporttranslationfailed.error", "导出翻译失败"),
        new("zh-HK", "ui.text.exporttranslationfailed.error", "匯出翻譯失敗"),

        new("en-US", "ui.text.failed.error", "Failed"),
        new("ja-JP", "ui.text.failed.error", "失敗"),
        new("zh-CN", "ui.text.failed.error", "失败"),
        new("zh-HK", "ui.text.failed.error", "失敗"),

        new("en-US", "ui.text.failedtoaddcharacter.error", "Failed to add character"),
        new("ja-JP", "ui.text.failedtoaddcharacter.error", "ロールの追加に失敗しました"),
        new("zh-CN", "ui.text.failedtoaddcharacter.error", "新增角色失败"),
        new("zh-HK", "ui.text.failedtoaddcharacter.error", "新增角色失敗"),

        new("en-US", "ui.text.failedtoaddpermission.error", "Failed to Add Menu"),
        new("ja-JP", "ui.text.failedtoaddpermission.error", "システムメニューの追加に失敗しました"),
        new("zh-CN", "ui.text.failedtoaddpermission.error", "新增系统菜单失败"),
        new("zh-HK", "ui.text.failedtoaddpermission.error", "新增系統選單失敗"),

        new("en-US", "ui.text.failedtoaddroleperms.error", "Failed to add Role Menuss"),
        new("ja-JP", "ui.text.failedtoaddroleperms.error", "ロールメニューの追加に失敗しました"),
        new("zh-CN", "ui.text.failedtoaddroleperms.error", "新增角色菜单失败"),
        new("zh-HK", "ui.text.failedtoaddroleperms.error", "新增角色選單失敗"),

        new("en-US", "ui.text.failedtoadduser.error", "Failed to add user"),
        new("ja-JP", "ui.text.failedtoadduser.error", "ユーザーの追加に失敗しました"),
        new("zh-CN", "ui.text.failedtoadduser.error", "新增用户失败"),
        new("zh-HK", "ui.text.failedtoadduser.error", "新增用戶失敗"),

        new("en-US", "ui.text.failedtoadduserrole.error", "Failed to Add user Roles"),
        new("ja-JP", "ui.text.failedtoadduserrole.error", "ユーザーロールの追加に失敗しました"),
        new("zh-CN", "ui.text.failedtoadduserrole.error", "新增角色用户失败"),
        new("zh-HK", "ui.text.failedtoadduserrole.error", "新增角色用戶失敗"),

        new("en-US", "ui.text.failedtoapplythemethemetheme.error", "Failed to apply theme Theme={Theme}"),
        new("ja-JP", "ui.text.failedtoapplythemethemetheme.error", "テーマの適用に失敗しました Theme={Theme}"),
        new("zh-CN", "ui.text.failedtoapplythemethemetheme.error", "套用主题失败 Theme={Theme}"),
        new("zh-HK", "ui.text.failedtoapplythemethemetheme.error", "套用主題失敗 Theme={Theme}"),

        new("en-US", "ui.text.failedtoapplythemetohelppagemodemode.error", "Failed to apply theme to help page Mode={Mode}"),
        new("ja-JP", "ui.text.failedtoapplythemetohelppagemodemode.error", "テーマをヘルプ ページに適用できませんでした Mode={Mode}"),
        new("zh-CN", "ui.text.failedtoapplythemetohelppagemodemode.error", "帮助页套用主题失败 Mode={Mode}"),
        new("zh-HK", "ui.text.failedtoapplythemetohelppagemodemode.error", "幫助頁套用主題失敗 Mode={Mode}"),

        new("en-US", "ui.text.failedtoassignperms.error", "Failed to assign system menus"),
        new("ja-JP", "ui.text.failedtoassignperms.error", "システムメニューの割当に失敗しました"),
        new("zh-CN", "ui.text.failedtoassignperms.error", "分配系统菜单失败"),
        new("zh-HK", "ui.text.failedtoassignperms.error", "分配系統選單失敗"),

        new("en-US", "ui.text.failedtoassignrole.error", "Failed to assign role"),
        new("ja-JP", "ui.text.failedtoassignrole.error", "役割の割当に失敗しました"),
        new("zh-CN", "ui.text.failedtoassignrole.error", "分配角色失败"),
        new("zh-HK", "ui.text.failedtoassignrole.error", "分配角色失敗"),

        new("en-US", "ui.text.failedtoassignroleperms.error", "Failed to assign Role Menuss"),
        new("ja-JP", "ui.text.failedtoassignroleperms.error", "ロールメニューの割当に失敗しました"),
        new("zh-CN", "ui.text.failedtoassignroleperms.error", "分配角色菜单失败"),
        new("zh-HK", "ui.text.failedtoassignroleperms.error", "分配角色選單失敗"),

        new("en-US", "ui.text.failedtoassignuser.error", "Failed to assign user"),
        new("ja-JP", "ui.text.failedtoassignuser.error", "ユーザー割当に失敗しました"),
        new("zh-CN", "ui.text.failedtoassignuser.error", "分配用户失败"),
        new("zh-HK", "ui.text.failedtoassignuser.error", "分配用戶失敗"),

        new("en-US", "ui.text.failedtodeletepermission.error", "Failed to delete system menu"),
        new("ja-JP", "ui.text.failedtodeletepermission.error", "システムメニューの削除に失敗しました"),
        new("zh-CN", "ui.text.failedtodeletepermission.error", "删除系统菜单失败"),
        new("zh-HK", "ui.text.failedtodeletepermission.error", "刪除系統選單失敗"),

        new("en-US", "ui.text.failedtodeleterole.error", "Failed to delete role"),
        new("ja-JP", "ui.text.failedtodeleterole.error", "ロールの削除に失敗しました"),
        new("zh-CN", "ui.text.failedtodeleterole.error", "删除角色失败"),
        new("zh-HK", "ui.text.failedtodeleterole.error", "刪除角色失敗"),

        new("en-US", "ui.text.failedtodeleteroleperms.error", "Failed to delete Role Menuss"),
        new("ja-JP", "ui.text.failedtodeleteroleperms.error", "ロールメニューの削除に失敗しました"),
        new("zh-CN", "ui.text.failedtodeleteroleperms.error", "删除角色菜单失败"),
        new("zh-HK", "ui.text.failedtodeleteroleperms.error", "刪除角色選單失敗"),

        new("en-US", "ui.text.failedtodeleteuser.error", "Failed to delete user"),
        new("ja-JP", "ui.text.failedtodeleteuser.error", "ユーザーの削除に失敗しました"),
        new("zh-CN", "ui.text.failedtodeleteuser.error", "删除用户失败"),
        new("zh-HK", "ui.text.failedtodeleteuser.error", "刪除用戶失敗"),

        new("en-US", "ui.text.failedtodeleteuserrole.error", "Failed to delete User Roles"),
        new("ja-JP", "ui.text.failedtodeleteuserrole.error", "ユーザーロールの削除に失敗しました"),
        new("zh-CN", "ui.text.failedtodeleteuserrole.error", "删除角色用户失败"),
        new("zh-HK", "ui.text.failedtodeleteuserrole.error", "刪除角色用戶失敗"),

        new("en-US", "ui.text.failedtoloadhelppathpath.error", "Failed to load help Path={Path}"),
        new("ja-JP", "ui.text.failedtoloadhelppathpath.error", "ヘルプの読み込みに失敗しました Path={Path}"),
        new("zh-CN", "ui.text.failedtoloadhelppathpath.error", "加载帮助失败 Path={Path}"),
        new("zh-HK", "ui.text.failedtoloadhelppathpath.error", "載入幫助失敗 Path={Path}"),

        new("en-US", "ui.text.failedtoloadmultipleculturesafterloggingin.error", "Failed to load multiple cultures after logging in"),
        new("ja-JP", "ui.text.failedtoloadmultipleculturesafterloggingin.error", "ログイン後に複数の言語をロードできませんでした"),
        new("zh-CN", "ui.text.failedtoloadmultipleculturesafterloggingin.error", "登录后加载多语言失败"),
        new("zh-HK", "ui.text.failedtoloadmultipleculturesafterloggingin.error", "登入後載入多語言失敗"),

        new("en-US", "ui.text.failedtoloadperms.error", "Failed to load system menus:"),
        new("ja-JP", "ui.text.failedtoloadperms.error", "システムメニューの読み込みに失敗しました："),
        new("zh-CN", "ui.text.failedtoloadperms.error", "加载系统菜单失败："),
        new("zh-HK", "ui.text.failedtoloadperms.error", "載入系統選單失敗："),

        new("en-US", "ui.text.failedtoloadsubtable.error", "Failed to load Line"),
        new("ja-JP", "ui.text.failedtoloadsubtable.error", "明細行の読み込みに失敗しました"),
        new("zh-CN", "ui.text.failedtoloadsubtable.error", "加载子表失败"),
        new("zh-HK", "ui.text.failedtoloadsubtable.error", "載入子表失敗"),

        new("en-US", "ui.text.failedtoloadsubtable2.error", "Failed to load Line:"),
        new("ja-JP", "ui.text.failedtoloadsubtable2.error", "明細行の読み込みに失敗しました："),
        new("zh-CN", "ui.text.failedtoloadsubtable2.error", "加载子表失败："),
        new("zh-HK", "ui.text.failedtoloadsubtable2.error", "載入子表失敗："),

        new("en-US", "ui.text.failedtoopenhelp.error", "Failed to open help:"),
        new("ja-JP", "ui.text.failedtoopenhelp.error", "ヘルプを開けませんでした:"),
        new("zh-CN", "ui.text.failedtoopenhelp.error", "打开帮助失败："),
        new("zh-HK", "ui.text.failedtoopenhelp.error", "開啟幫助失敗："),

        new("en-US", "ui.text.failedtoopenhelppathpath.error", "Failed to open help Path={Path}"),
        new("ja-JP", "ui.text.failedtoopenhelppathpath.error", "ヘルプ パス={Path}を開けませんでした"),
        new("zh-CN", "ui.text.failedtoopenhelppathpath.error", "打开帮助失败 Path={Path}"),
        new("zh-HK", "ui.text.failedtoopenhelppathpath.error", "開啟幫助失敗 Path={Path}"),

        new("en-US", "ui.text.failedtoreaddirectoryconfigurationpathpath.error", "Failed to read directory configuration Path={Path}"),
        new("ja-JP", "ui.text.failedtoreaddirectoryconfigurationpathpath.error", "ディレクトリ構成パス={Path}の読み取りに失敗しました"),
        new("zh-CN", "ui.text.failedtoreaddirectoryconfigurationpathpath.error", "读取目录配置失败 Path={Path}"),
        new("zh-HK", "ui.text.failedtoreaddirectoryconfigurationpathpath.error", "讀取目錄設定失敗 Path={Path}"),

        new("en-US", "ui.text.failedtoreadculturepathpath.error", "Failed to read culture Path={Path}"),
        new("ja-JP", "ui.text.failedtoreadculturepathpath.error", "言語の読み取りに失敗しました Path={Path}"),
        new("zh-CN", "ui.text.failedtoreadculturepathpath.error", "读取语言失败 Path={Path}"),
        new("zh-HK", "ui.text.failedtoreadculturepathpath.error", "讀取語言失敗 Path={Path}"),

        new("en-US", "ui.text.failedtoreadtopicpathpath.error", "Failed to read topic Path={Path}"),
        new("ja-JP", "ui.text.failedtoreadtopicpathpath.error", "テーマの読み取りに失敗しました Path={Path}"),
        new("zh-CN", "ui.text.failedtoreadtopicpathpath.error", "读取主题失败 Path={Path}"),
        new("zh-HK", "ui.text.failedtoreadtopicpathpath.error", "讀取主題失敗 Path={Path}"),

        new("en-US", "ui.text.failedtosavecharacter.error", "Failed to save character"),
        new("ja-JP", "ui.text.failedtosavecharacter.error", "キャラクターの保存に失敗しました"),
        new("zh-CN", "ui.text.failedtosavecharacter.error", "保存角色失败"),
        new("zh-HK", "ui.text.failedtosavecharacter.error", "儲存角色失敗"),

        new("en-US", "ui.text.failedtosaveculturepathpath.error", "Failed to save culture Path={Path}"),
        new("ja-JP", "ui.text.failedtosaveculturepathpath.error", "言語パス={Path}の保存に失敗しました"),
        new("zh-CN", "ui.text.failedtosaveculturepathpath.error", "保存语言失败 Path={Path}"),
        new("zh-HK", "ui.text.failedtosaveculturepathpath.error", "儲存語言失敗 Path={Path}"),

        new("en-US", "ui.text.failedtosaveperms.error", "Failed to save system menus"),
        new("ja-JP", "ui.text.failedtosaveperms.error", "システムメニューを保存できませんでした"),
        new("zh-CN", "ui.text.failedtosaveperms.error", "保存系统菜单失败"),
        new("zh-HK", "ui.text.failedtosaveperms.error", "儲存系統選單失敗"),

        new("en-US", "ui.text.failedtosaveroleperms.error", "Failed to save Role Menuss"),
        new("ja-JP", "ui.text.failedtosaveroleperms.error", "ロールメニューを保存できませんでした"),
        new("zh-CN", "ui.text.failedtosaveroleperms.error", "保存角色菜单失败"),
        new("zh-HK", "ui.text.failedtosaveroleperms.error", "儲存角色選單失敗"),

        new("en-US", "ui.text.failedtosavetopicpathpath.error", "Failed to save topic Path={Path}"),
        new("ja-JP", "ui.text.failedtosavetopicpathpath.error", "トピックのパス={Path}を保存できませんでした"),
        new("zh-CN", "ui.text.failedtosavetopicpathpath.error", "保存主题失败 Path={Path}"),
        new("zh-HK", "ui.text.failedtosavetopicpathpath.error", "儲存主題失敗 Path={Path}"),

        new("en-US", "ui.text.failedtosaveuser.error", "Failed to save user"),
        new("ja-JP", "ui.text.failedtosaveuser.error", "ユーザーの保存に失敗しました"),
        new("zh-CN", "ui.text.failedtosaveuser.error", "保存用户失败"),
        new("zh-HK", "ui.text.failedtosaveuser.error", "儲存用戶失敗"),

        new("en-US", "ui.text.failedtosaveuserrole.error", "Failed to save User Roles"),
        new("ja-JP", "ui.text.failedtosaveuserrole.error", "ユーザー役割の保存に失敗しました"),
        new("zh-CN", "ui.text.failedtosaveuserrole.error", "保存角色用户失败"),
        new("zh-HK", "ui.text.failedtosaveuserrole.error", "儲存角色用戶失敗"),

        new("en-US", "ui.text.failedtoswitchculturecodecode.error", "Failed to switch culture Code={Code}"),
        new("ja-JP", "ui.text.failedtoswitchculturecodecode.error", "言語の切り替えに失敗しました Code={Code}"),
        new("zh-CN", "ui.text.failedtoswitchculturecodecode.error", "切换语言失败 Code={Code}"),
        new("zh-HK", "ui.text.failedtoswitchculturecodecode.error", "切換語言失敗 Code={Code}"),

        new("en-US", "ui.text.failure.error", "Failure:"),
        new("ja-JP", "ui.text.failure.error", "失敗："),
        new("zh-CN", "ui.text.failure.error", "失败："),
        new("zh-HK", "ui.text.failure.error", "失敗："),

        new("en-US", "ui.text.fielddialogdisplayfailedtitle.error", "Field dialog display failed: {Title}"),
        new("ja-JP", "ui.text.fielddialogdisplayfailedtitle.error", "フィールドダイアログの表示に失敗しました：{Title}"),
        new("zh-CN", "ui.text.fielddialogdisplayfailedtitle.error", "字段对话框显示失败：{Title}"),
        new("zh-HK", "ui.text.fielddialogdisplayfailedtitle.error", "字段對話框顯示失敗：{Title}"),

        new("en-US", "ui.text.containsillegalcharactersandcontrolchara.message", "{fieldName} contains illegal characters (; ' \" and control characters are prohibited)."),
        new("ja-JP", "ui.text.containsillegalcharactersandcontrolchara.message", "{fieldName} には不正な文字が含まれています (; ' \" および制御文字は禁止されています)。"),
        new("zh-CN", "ui.text.containsillegalcharactersandcontrolchara.message", "{fieldName}含非法字符（禁止 ; ' \" 与控制符）。"),
        new("zh-HK", "ui.text.containsillegalcharactersandcontrolchara.message", "{fieldName}含非法字元（禁止 ; ' \" 與控制符）。"),

        new("en-US", "ui.text.fieldcontainssqldsnippet.error", "{field} contains a disallowed database statement fragment: {snippet} ({codes}). Context: {context}"),
        new("ja-JP", "ui.text.fieldcontainssqldsnippet.error", "{field}に許可されていないデータベース文の断片が含まれています：{snippet}（{codes}）。前後：{context}"),
        new("zh-CN", "ui.text.fieldcontainssqldsnippet.error", "{field}包含不允许的数据库语句片段：{snippet}（{codes}）。上下文：{context}"),
        new("zh-HK", "ui.text.fieldcontainssqldsnippet.error", "{field}包含不允許的資料庫語句片段：{snippet}（{codes}）。上下文：{context}"),

        new("en-US", "ui.text.file.message", "File"),
        new("ja-JP", "ui.text.file.message", "ファイル"),
        new("zh-CN", "ui.text.file.message", "文件"),
        new("zh-HK", "ui.text.file.message", "檔案"),

        new("en-US", "ui.text.filesystem.label", "File system"),
        new("ja-JP", "ui.text.filesystem.label", "ファイルシステム"),
        new("zh-CN", "ui.text.filesystem.label", "文件系统"),
        new("zh-HK", "ui.text.filesystem.label", "檔案系統"),

        new("en-US", "ui.text.filetoolargebytesupperlimitbytes.message", "File too large ({length:N0} bytes), upper limit {maxBytes:N0} bytes: {Path.GetFileName(path)}"),
        new("ja-JP", "ui.text.filetoolargebytesupperlimitbytes.message", "ファイルが大きすぎます（{length:N0}バイト）、上限は{maxBytes:N0}バイトです：{Path.GetFileName(path)}"),
        new("zh-CN", "ui.text.filetoolargebytesupperlimitbytes.message", "文件过大（{length:N0} 字节），上限 {maxBytes:N0} 字节：{Path.GetFileName(path)}"),
        new("zh-HK", "ui.text.filetoolargebytesupperlimitbytes.message", "檔案過大（{length:N0} 位元組），上限 {maxBytes:N0} 位元組：{Path.GetFileName(path)}"),

        new("en-US", "ui.text.filter.message", "Filter"),
        new("ja-JP", "ui.text.filter.message", "絞り込み"),
        new("zh-CN", "ui.text.filter.message", "筛选"),
        new("zh-HK", "ui.text.filter.message", "篩選"),

        new("en-US", "ui.text.finishedproduct.success", "Finished product"),
        new("ja-JP", "ui.text.finishedproduct.success", "完成品"),
        new("zh-CN", "ui.text.finishedproduct.success", "完成品"),
        new("zh-HK", "ui.text.finishedproduct.success", "完成品"),

        new("en-US", "ui.text.finishedproductcontainsspecialcharac.invalid", "Finished product contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.finishedproductcontainsspecialcharac.invalid", "完成品に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.finishedproductcontainsspecialcharac.invalid", "完成品包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.finishedproductcontainsspecialcharac.invalid", "完成品包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.firstpage.hint", "Go to the first page"),
        new("ja-JP", "ui.text.firstpage.hint", "最初のページへ移動"),
        new("zh-CN", "ui.text.firstpage.hint", "转到第一页"),
        new("zh-HK", "ui.text.firstpage.hint", "轉到第一頁"),

        new("en-US", "ui.text.flightmanagement.message", "Flight management"),
        new("ja-JP", "ui.text.flightmanagement.message", "機番管理"),
        new("zh-CN", "ui.text.flightmanagement.message", "机番管理"),
        new("zh-HK", "ui.text.flightmanagement.message", "機番管理"),

        new("en-US", "ui.text.flightmanagementcontainsspecialchara.invalid", "Flight management contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.flightmanagementcontainsspecialchara.invalid", "機番管理に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.flightmanagementcontainsspecialchara.invalid", "机番管理包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.flightmanagementcontainsspecialchara.invalid", "機番管理包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.format.invalid", "Is not in the correct format."),
        new("ja-JP", "ui.text.format.invalid", "の形式が正しくありません。"),
        new("zh-CN", "ui.text.format.invalid", "格式不正确。"),
        new("zh-HK", "ui.text.format.invalid", "格式不正確。"),

        new("en-US", "ui.text.freecapacity.label", "Free"),
        new("ja-JP", "ui.text.freecapacity.label", "空き"),
        new("zh-CN", "ui.text.freecapacity.label", "可用"),
        new("zh-HK", "ui.text.freecapacity.label", "可用"),

        new("en-US", "ui.text.gotopage.label", "Go to"),
        new("ja-JP", "ui.text.gotopage.label", "移動"),
        new("zh-CN", "ui.text.gotopage.label", "前往"),
        new("zh-HK", "ui.text.gotopage.label", "前往"),

        new("en-US", "ui.text.gpuinfo.label", "Graphics information"),
        new("ja-JP", "ui.text.gpuinfo.label", "グラフィックス情報"),
        new("zh-CN", "ui.text.gpuinfo.label", "显卡信息"),
        new("zh-HK", "ui.text.gpuinfo.label", "顯卡資訊"),

        new("en-US", "ui.text.grantrecords.fragment", " Role Menus records."),
        new("ja-JP", "ui.text.grantrecords.fragment", " 件のロールメニュー。"),
        new("zh-CN", "ui.text.grantrecords.fragment", " 条角色菜单。"),
        new("zh-HK", "ui.text.grantrecords.fragment", " 條角色選單。"),

        new("en-US", "ui.text.grantrecordsirreversible.fragment", " Role Menus records? They cannot be recovered after deletion."),
        new("ja-JP", "ui.text.grantrecordsirreversible.fragment", " 件のロールメニューを削除しますか？削除後は復元できません。"),
        new("zh-CN", "ui.text.grantrecordsirreversible.fragment", " 条角色菜单？删除后不可恢复。"),
        new("zh-HK", "ui.text.grantrecordsirreversible.fragment", " 條角色選單？刪除後不可恢復。"),

        new("en-US", "ui.text.guestuser.message", "Guest user"),
        new("ja-JP", "ui.text.guestuser.message", "ゲストユーザー"),
        new("zh-CN", "ui.text.guestuser.message", "来宾用户"),
        new("zh-HK", "ui.text.guestuser.message", "來賓用戶"),

        new("en-US", "ui.text.guid.message", "Primary key GUID is invalid"),
        new("ja-JP", "ui.text.guid.message", "主キー GUID が無効です"),
        new("zh-CN", "ui.text.guid.message", "主键 GUID无效"),
        new("zh-HK", "ui.text.guid.message", "主鍵 GUID無效"),

        new("en-US", "ui.text.help.hint", "View help"),
        new("ja-JP", "ui.text.help.hint", "ヘルプを表示"),
        new("zh-CN", "ui.text.help.hint", "查看系统帮助"),
        new("zh-HK", "ui.text.help.hint", "查看系統幫助"),

        new("en-US", "ui.text.help.menu", "Help"),
        new("ja-JP", "ui.text.help.menu", "ヘルプ"),
        new("zh-CN", "ui.text.help.menu", "系统帮助"),
        new("zh-HK", "ui.text.help.menu", "系統幫助"),

        new("en-US", "ui.text.help.title", "Help"),
        new("ja-JP", "ui.text.help.title", "ヘルプ"),
        new("zh-CN", "ui.text.help.title", "帮助"),
        new("zh-HK", "ui.text.help.title", "幫助"),

        new("en-US", "ui.text.helpfilenotfound.message", "Help file not found:"),
        new("ja-JP", "ui.text.helpfilenotfound.message", "ヘルプファイルが見つかりません："),
        new("zh-CN", "ui.text.helpfilenotfound.message", "未找到帮助文件："),
        new("zh-HK", "ui.text.helpfilenotfound.message", "未找到幫助檔案："),

        new("en-US", "ui.text.helptaktbrandproductname.message", "Help — {TaktBrand.ProductName}"),
        new("ja-JP", "ui.text.helptaktbrandproductname.message", "ヘルプ — {TaktBrand.ProductName}"),
        new("zh-CN", "ui.text.helptaktbrandproductname.message", "帮助 — {TaktBrand.ProductName}"),
        new("zh-HK", "ui.text.helptaktbrandproductname.message", "幫助 — {TaktBrand.ProductName}"),

        new("en-US", "ui.text.home.hint", "Open home"),
        new("ja-JP", "ui.text.home.hint", "ホームを開く"),
        new("zh-CN", "ui.text.home.hint", "打开主页"),
        new("zh-HK", "ui.text.home.hint", "開啟主頁"),

        new("en-US", "ui.text.home.menu", "Home"),
        new("ja-JP", "ui.text.home.menu", "ホーム"),
        new("zh-CN", "ui.text.home.menu", "主页"),
        new("zh-HK", "ui.text.home.menu", "主頁"),

        new("en-US", "ui.text.homeauth.message", "Manage system users, system roles, and system menus."),
        new("ja-JP", "ui.text.homeauth.message", "システムユーザー、システムロール、システムメニューを管理します。"),
        new("zh-CN", "ui.text.homeauth.message", "管理系统用户、系统角色与系统菜单"),
        new("zh-HK", "ui.text.homeauth.message", "管理系統用戶、系統角色與系統選單"),

        new("en-US", "ui.text.homeimport.message", "Import Ecn TXT files into the Ecn database."),
        new("ja-JP", "ui.text.homeimport.message", "設変 TXT ファイルを設変データベースへ取り込みます。"),
        new("zh-CN", "ui.text.homeimport.message", "导入设变 TXT 文件到设变数据库"),
        new("zh-HK", "ui.text.homeimport.message", "匯入設變 TXT 檔案到設變資料庫"),

        new("en-US", "ui.text.homelocalization.message", "Maintain cultures and UI translations."),
        new("ja-JP", "ui.text.homelocalization.message", "言語と画面の翻訳を管理します。"),
        new("zh-CN", "ui.text.homelocalization.message", "维护语言与界面翻译"),
        new("zh-HK", "ui.text.homelocalization.message", "維護語言與界面翻譯"),

        new("en-US", "ui.text.homelog.message", "View sign-in and operation logs."),
        new("ja-JP", "ui.text.homelog.message", "ログインと操作のログを確認します。"),
        new("zh-CN", "ui.text.homelog.message", "查看登录与操作日志"),
        new("zh-HK", "ui.text.homelog.message", "查看登入與操作日誌"),

        new("en-US", "ui.text.homemanual.message", "Read the user manual."),
        new("ja-JP", "ui.text.homemanual.message", "ユーザーマニュアルを確認します。"),
        new("zh-CN", "ui.text.homemanual.message", "查看系统使用手册"),
        new("zh-HK", "ui.text.homemanual.message", "查看系統使用手冊"),

        new("en-US", "ui.text.homequery.message", "Search Ecn records by condition."),
        new("ja-JP", "ui.text.homequery.message", "条件で設変記録を検索します。"),
        new("zh-CN", "ui.text.homequery.message", "按条件查询设变记录"),
        new("zh-HK", "ui.text.homequery.message", "按條件查詢設變記錄"),

        new("en-US", "ui.text.hostaccount.label", "User accounts"),
        new("ja-JP", "ui.text.hostaccount.label", "ユーザーアカウント"),
        new("zh-CN", "ui.text.hostaccount.label", "用户账户"),
        new("zh-HK", "ui.text.hostaccount.label", "用戶賬戶"),

        new("en-US", "ui.text.hostaccountname.label", "Account"),
        new("ja-JP", "ui.text.hostaccountname.label", "アカウント"),
        new("zh-CN", "ui.text.hostaccountname.label", "账户"),
        new("zh-HK", "ui.text.hostaccountname.label", "賬戶"),

        new("en-US", "ui.text.hostactivated.label", "Activated"),
        new("ja-JP", "ui.text.hostactivated.label", "有効化済み"),
        new("zh-CN", "ui.text.hostactivated.label", "已激活"),
        new("zh-HK", "ui.text.hostactivated.label", "已激活"),

        new("en-US", "ui.text.hostaddresswidth.label", "Address width"),
        new("ja-JP", "ui.text.hostaddresswidth.label", "アドレス幅"),
        new("zh-CN", "ui.text.hostaddresswidth.label", "地址宽度"),
        new("zh-HK", "ui.text.hostaddresswidth.label", "地址寬度"),

        new("en-US", "ui.text.hostasset.label", "Asset tag"),
        new("ja-JP", "ui.text.hostasset.label", "資産タグ"),
        new("zh-CN", "ui.text.hostasset.label", "资产标签"),
        new("zh-HK", "ui.text.hostasset.label", "資產標簽"),

        new("en-US", "ui.text.hostbattery.label", "Battery"),
        new("ja-JP", "ui.text.hostbattery.label", "バッテリー"),
        new("zh-CN", "ui.text.hostbattery.label", "电池"),
        new("zh-HK", "ui.text.hostbattery.label", "電池"),

        new("en-US", "ui.text.hostbatterystatus.label", "Battery status"),
        new("ja-JP", "ui.text.hostbatterystatus.label", "バッテリー状態"),
        new("zh-CN", "ui.text.hostbatterystatus.label", "电池状态"),
        new("zh-HK", "ui.text.hostbatterystatus.label", "電池狀態"),

        new("en-US", "ui.text.hostbiosmanufacturer.label", "BIOS manufacturer"),
        new("ja-JP", "ui.text.hostbiosmanufacturer.label", "BIOS メーカー"),
        new("zh-CN", "ui.text.hostbiosmanufacturer.label", "BIOS 制造商"),
        new("zh-HK", "ui.text.hostbiosmanufacturer.label", "BIOS 製造商"),

        new("en-US", "ui.text.hostbiosserial.label", "BIOS serial number"),
        new("ja-JP", "ui.text.hostbiosserial.label", "BIOS シリアル番号"),
        new("zh-CN", "ui.text.hostbiosserial.label", "BIOS 序列号"),
        new("zh-HK", "ui.text.hostbiosserial.label", "BIOS 序列號"),

        new("en-US", "ui.text.hostbiosversion.label", "BIOS version"),
        new("ja-JP", "ui.text.hostbiosversion.label", "BIOS バージョン"),
        new("zh-CN", "ui.text.hostbiosversion.label", "BIOS 版本"),
        new("zh-HK", "ui.text.hostbiosversion.label", "BIOS 版本"),

        new("en-US", "ui.text.hostboard.label", "Motherboard"),
        new("ja-JP", "ui.text.hostboard.label", "マザーボード"),
        new("zh-CN", "ui.text.hostboard.label", "主板"),
        new("zh-HK", "ui.text.hostboard.label", "主板"),

        new("en-US", "ui.text.hostboardmanufacturer.label", "Motherboard manufacturer"),
        new("ja-JP", "ui.text.hostboardmanufacturer.label", "マザーボードメーカー"),
        new("zh-CN", "ui.text.hostboardmanufacturer.label", "主板制造商"),
        new("zh-HK", "ui.text.hostboardmanufacturer.label", "主板製造商"),

        new("en-US", "ui.text.hostboardmodel.label", "Motherboard model"),
        new("ja-JP", "ui.text.hostboardmodel.label", "マザーボードモデル"),
        new("zh-CN", "ui.text.hostboardmodel.label", "主板型号"),
        new("zh-HK", "ui.text.hostboardmodel.label", "主板型號"),

        new("en-US", "ui.text.hostboardnumber.label", "Motherboard number"),
        new("ja-JP", "ui.text.hostboardnumber.label", "マザーボード番号"),
        new("zh-CN", "ui.text.hostboardnumber.label", "主板编号"),
        new("zh-HK", "ui.text.hostboardnumber.label", "主板編號"),

        new("en-US", "ui.text.hostboardserial.label", "Board number"),
        new("ja-JP", "ui.text.hostboardserial.label", "ボード番号"),
        new("zh-CN", "ui.text.hostboardserial.label", "编号"),
        new("zh-HK", "ui.text.hostboardserial.label", "編號"),

        new("en-US", "ui.text.hostbootable.label", "Bootable"),
        new("ja-JP", "ui.text.hostbootable.label", "起動可能"),
        new("zh-CN", "ui.text.hostbootable.label", "可启动"),
        new("zh-HK", "ui.text.hostbootable.label", "可啟動"),

        new("en-US", "ui.text.hostbuild.label", "Build"),
        new("ja-JP", "ui.text.hostbuild.label", "ビルド"),
        new("zh-CN", "ui.text.hostbuild.label", "内部版本"),
        new("zh-HK", "ui.text.hostbuild.label", "內部版本"),

        new("en-US", "ui.text.hostbus.label", "Bus"),
        new("ja-JP", "ui.text.hostbus.label", "バス"),
        new("zh-CN", "ui.text.hostbus.label", "总线"),
        new("zh-HK", "ui.text.hostbus.label", "總線"),

        new("en-US", "ui.text.hostcache.label", "Cache"),
        new("ja-JP", "ui.text.hostcache.label", "キャッシュ"),
        new("zh-CN", "ui.text.hostcache.label", "缓存"),
        new("zh-HK", "ui.text.hostcache.label", "緩存"),

        new("en-US", "ui.text.hostcapacity.label", "Capacity"),
        new("ja-JP", "ui.text.hostcapacity.label", "容量"),
        new("zh-CN", "ui.text.hostcapacity.label", "容量"),
        new("zh-HK", "ui.text.hostcapacity.label", "容量"),

        new("en-US", "ui.text.hostcaption.label", "Description"),
        new("ja-JP", "ui.text.hostcaption.label", "説明"),
        new("zh-CN", "ui.text.hostcaption.label", "说明"),
        new("zh-HK", "ui.text.hostcaption.label", "說明"),

        new("en-US", "ui.text.hostcd.label", "CD-ROM"),
        new("ja-JP", "ui.text.hostcd.label", "光学ディスク"),
        new("zh-CN", "ui.text.hostcd.label", "光盘"),
        new("zh-HK", "ui.text.hostcd.label", "光盤"),

        new("en-US", "ui.text.hostcharge.label", "Charge"),
        new("ja-JP", "ui.text.hostcharge.label", "残量"),
        new("zh-CN", "ui.text.hostcharge.label", "电量"),
        new("zh-HK", "ui.text.hostcharge.label", "電量"),

        new("en-US", "ui.text.hostchassis.label", "Chassis"),
        new("ja-JP", "ui.text.hostchassis.label", "シャーシ"),
        new("zh-CN", "ui.text.hostchassis.label", "机箱"),
        new("zh-HK", "ui.text.hostchassis.label", "機箱"),

        new("en-US", "ui.text.hostchassislock.label", "Chassis lock"),
        new("ja-JP", "ui.text.hostchassislock.label", "シャーシロック"),
        new("zh-CN", "ui.text.hostchassislock.label", "机箱锁"),
        new("zh-HK", "ui.text.hostchassislock.label", "機箱鎖"),

        new("en-US", "ui.text.hostchassistype.label", "Chassis type"),
        new("ja-JP", "ui.text.hostchassistype.label", "シャーシタイプ"),
        new("zh-CN", "ui.text.hostchassistype.label", "机箱类型"),
        new("zh-HK", "ui.text.hostchassistype.label", "機箱類型"),

        new("en-US", "ui.text.hostcodec.label", "Codec"),
        new("ja-JP", "ui.text.hostcodec.label", "コーデック"),
        new("zh-CN", "ui.text.hostcodec.label", "编解码器"),
        new("zh-HK", "ui.text.hostcodec.label", "編解碼器"),

        new("en-US", "ui.text.hostcomputer.label", "Computer"),
        new("ja-JP", "ui.text.hostcomputer.label", "コンピューター"),
        new("zh-CN", "ui.text.hostcomputer.label", "计算机"),
        new("zh-HK", "ui.text.hostcomputer.label", "計算機"),

        new("en-US", "ui.text.hostconfiguredclock.label", "Configured clock"),
        new("ja-JP", "ui.text.hostconfiguredclock.label", "設定クロック"),
        new("zh-CN", "ui.text.hostconfiguredclock.label", "配置频率"),
        new("zh-HK", "ui.text.hostconfiguredclock.label", "設定頻率"),

        new("en-US", "ui.text.hostcontroller.label", "Controller"),
        new("ja-JP", "ui.text.hostcontroller.label", "コントローラー"),
        new("zh-CN", "ui.text.hostcontroller.label", "控制器"),
        new("zh-HK", "ui.text.hostcontroller.label", "控制器"),

        new("en-US", "ui.text.hostcores.label", "Cores"),
        new("ja-JP", "ui.text.hostcores.label", "コア数"),
        new("zh-CN", "ui.text.hostcores.label", "核心数"),
        new("zh-HK", "ui.text.hostcores.label", "核心數"),

        new("en-US", "ui.text.hostperformancecores.label", "Performance cores"),
        new("ja-JP", "ui.text.hostperformancecores.label", "高性能コア"),
        new("zh-CN", "ui.text.hostperformancecores.label", "性能核心"),
        new("zh-HK", "ui.text.hostperformancecores.label", "性能核心"),

        new("en-US", "ui.text.hostefficiencycores.label", "Efficiency cores"),
        new("ja-JP", "ui.text.hostefficiencycores.label", "高効率コア"),
        new("zh-CN", "ui.text.hostefficiencycores.label", "能效核心"),
        new("zh-HK", "ui.text.hostefficiencycores.label", "能效核心"),

        new("en-US", "ui.text.hostthreadspercore.label", "Threads per core"),
        new("ja-JP", "ui.text.hostthreadspercore.label", "コアあたりスレッド"),
        new("zh-CN", "ui.text.hostthreadspercore.label", "每核线程"),
        new("zh-HK", "ui.text.hostthreadspercore.label", "每核線程"),

        new("en-US", "ui.text.hostcpucache.label", "Processor cache"),
        new("ja-JP", "ui.text.hostcpucache.label", "プロセッサキャッシュ"),
        new("zh-CN", "ui.text.hostcpucache.label", "处理器缓存"),
        new("zh-HK", "ui.text.hostcpucache.label", "處理器緩存"),

        new("en-US", "ui.text.hostcpumanufacturer.label", "CPU manufacturer"),
        new("ja-JP", "ui.text.hostcpumanufacturer.label", "CPU メーカー"),
        new("zh-CN", "ui.text.hostcpumanufacturer.label", "CPU 制造商"),
        new("zh-HK", "ui.text.hostcpumanufacturer.label", "CPU 製造商"),

        new("en-US", "ui.text.hostcpuserial.label", "CPU serial number"),
        new("ja-JP", "ui.text.hostcpuserial.label", "CPU シリアル番号"),
        new("zh-CN", "ui.text.hostcpuserial.label", "CPU 序列号"),
        new("zh-HK", "ui.text.hostcpuserial.label", "CPU 序列號"),

        new("en-US", "ui.text.hostcurrentclock.label", "Current clock"),
        new("ja-JP", "ui.text.hostcurrentclock.label", "現在のクロック"),
        new("zh-CN", "ui.text.hostcurrentclock.label", "当前频率"),
        new("zh-HK", "ui.text.hostcurrentclock.label", "目前頻率"),

        new("en-US", "ui.text.hostcurrentculture.label", "Current culture"),
        new("ja-JP", "ui.text.hostcurrentculture.label", "現在の言語"),
        new("zh-CN", "ui.text.hostcurrentculture.label", "当前语言"),
        new("zh-HK", "ui.text.hostcurrentculture.label", "目前語言"),

        new("en-US", "ui.text.hostdesignvoltage.label", "Design voltage"),
        new("ja-JP", "ui.text.hostdesignvoltage.label", "設計電圧"),
        new("zh-CN", "ui.text.hostdesignvoltage.label", "设计电压"),
        new("zh-HK", "ui.text.hostdesignvoltage.label", "設計電壓"),

        new("en-US", "ui.text.hostdesktop.label", "Desktop"),
        new("ja-JP", "ui.text.hostdesktop.label", "デスクトップ"),
        new("zh-CN", "ui.text.hostdesktop.label", "台式机"),
        new("zh-HK", "ui.text.hostdesktop.label", "臺式機"),

        new("en-US", "ui.text.hostdevice.label", "Device"),
        new("ja-JP", "ui.text.hostdevice.label", "デバイス"),
        new("zh-CN", "ui.text.hostdevice.label", "设备"),
        new("zh-HK", "ui.text.hostdevice.label", "設備"),

        new("en-US", "ui.text.hostdeviceid.label", "Device ID"),
        new("ja-JP", "ui.text.hostdeviceid.label", "デバイス ID"),
        new("zh-CN", "ui.text.hostdeviceid.label", "设备 ID"),
        new("zh-HK", "ui.text.hostdeviceid.label", "設備 ID"),

        new("en-US", "ui.text.hostdisk.label", "Disk"),
        new("ja-JP", "ui.text.hostdisk.label", "ディスク"),
        new("zh-CN", "ui.text.hostdisk.label", "硬盘"),
        new("zh-HK", "ui.text.hostdisk.label", "硬盤"),

        new("en-US", "ui.text.hostdiskcount.label", "Disk count"),
        new("ja-JP", "ui.text.hostdiskcount.label", "ディスク数"),
        new("zh-CN", "ui.text.hostdiskcount.label", "硬盘数量"),
        new("zh-HK", "ui.text.hostdiskcount.label", "硬盤數量"),

        new("en-US", "ui.text.hostdiskname.label", "Disk name"),
        new("ja-JP", "ui.text.hostdiskname.label", "ディスク名"),
        new("zh-CN", "ui.text.hostdiskname.label", "硬盘名称"),
        new("zh-HK", "ui.text.hostdiskname.label", "硬盤名稱"),

        new("en-US", "ui.text.hostdiskserial.label", "Disk serial number"),
        new("ja-JP", "ui.text.hostdiskserial.label", "ディスクシリアル番号"),
        new("zh-CN", "ui.text.hostdiskserial.label", "硬盘序列号"),
        new("zh-HK", "ui.text.hostdiskserial.label", "硬盤序列號"),

        new("en-US", "ui.text.hostdomain.label", "Domain"),
        new("ja-JP", "ui.text.hostdomain.label", "ドメイン"),
        new("zh-CN", "ui.text.hostdomain.label", "域"),
        new("zh-HK", "ui.text.hostdomain.label", "域"),

        new("en-US", "ui.text.hostdriveletter.label", "Drive"),
        new("ja-JP", "ui.text.hostdriveletter.label", "ドライブ"),
        new("zh-CN", "ui.text.hostdriveletter.label", "盘符"),
        new("zh-HK", "ui.text.hostdriveletter.label", "盤符"),

        new("en-US", "ui.text.hostdriverdate.label", "Driver date"),
        new("ja-JP", "ui.text.hostdriverdate.label", "ドライバー日付"),
        new("zh-CN", "ui.text.hostdriverdate.label", "驱动日期"),
        new("zh-HK", "ui.text.hostdriverdate.label", "驅動日期"),

        new("en-US", "ui.text.hostdriverversion.label", "Driver version"),
        new("ja-JP", "ui.text.hostdriverversion.label", "ドライバーバージョン"),
        new("zh-CN", "ui.text.hostdriverversion.label", "驱动版本"),
        new("zh-HK", "ui.text.hostdriverversion.label", "驅動版本"),

        new("en-US", "ui.text.hostdrivetype.label", "Drive type"),
        new("ja-JP", "ui.text.hostdrivetype.label", "ドライブ種類"),
        new("zh-CN", "ui.text.hostdrivetype.label", "驱动器类型"),
        new("zh-HK", "ui.text.hostdrivetype.label", "驅動器類型"),

        new("en-US", "ui.text.hostenabled.label", "Enabled"),
        new("ja-JP", "ui.text.hostenabled.label", "有効"),
        new("zh-CN", "ui.text.hostenabled.label", "已启用"),
        new("zh-HK", "ui.text.hostenabled.label", "已啟用"),

        new("en-US", "ui.text.hostenv.label", "Environment variables"),
        new("ja-JP", "ui.text.hostenv.label", "環境変数"),
        new("zh-CN", "ui.text.hostenv.label", "环境变量"),
        new("zh-HK", "ui.text.hostenv.label", "環境變量"),

        new("en-US", "ui.text.hostenvprocessors.label", "Environment processors"),
        new("ja-JP", "ui.text.hostenvprocessors.label", "環境プロセッサ数"),
        new("zh-CN", "ui.text.hostenvprocessors.label", "环境处理器数"),
        new("zh-HK", "ui.text.hostenvprocessors.label", "環境處理器數"),

        new("en-US", "ui.text.hostfan.label", "Fan"),
        new("ja-JP", "ui.text.hostfan.label", "ファン"),
        new("zh-CN", "ui.text.hostfan.label", "风扇"),
        new("zh-HK", "ui.text.hostfan.label", "風扇"),

        new("en-US", "ui.text.hostfilesystem.label", "File system"),
        new("ja-JP", "ui.text.hostfilesystem.label", "ファイルシステム"),
        new("zh-CN", "ui.text.hostfilesystem.label", "文件系统"),
        new("zh-HK", "ui.text.hostfilesystem.label", "檔案系統"),

        new("en-US", "ui.text.hostfirmware.label", "Firmware"),
        new("ja-JP", "ui.text.hostfirmware.label", "ファームウェア"),
        new("zh-CN", "ui.text.hostfirmware.label", "固件"),
        new("zh-HK", "ui.text.hostfirmware.label", "固件"),

        new("en-US", "ui.text.hostformfactor.label", "Form factor"),
        new("ja-JP", "ui.text.hostformfactor.label", "フォームファクター"),
        new("zh-CN", "ui.text.hostformfactor.label", "形态"),
        new("zh-HK", "ui.text.hostformfactor.label", "形態"),

        new("en-US", "ui.text.hostfreememory.label", "Available physical memory"),
        new("ja-JP", "ui.text.hostfreememory.label", "空き物理メモリ"),
        new("zh-CN", "ui.text.hostfreememory.label", "可用物理内存"),
        new("zh-HK", "ui.text.hostfreememory.label", "可用物理記憶體"),

        new("en-US", "ui.text.hostfreespace.label", "Free space"),
        new("ja-JP", "ui.text.hostfreespace.label", "空き容量"),
        new("zh-CN", "ui.text.hostfreespace.label", "可用空间"),
        new("zh-HK", "ui.text.hostfreespace.label", "可用空間"),

        new("en-US", "ui.text.hostgateway.label", "Gateway"),
        new("ja-JP", "ui.text.hostgateway.label", "ゲートウェイ"),
        new("zh-CN", "ui.text.hostgateway.label", "网关"),
        new("zh-HK", "ui.text.hostgateway.label", "網關"),

        new("en-US", "ui.text.hostgpu.label", "Graphics card"),
        new("ja-JP", "ui.text.hostgpu.label", "グラフィックカード"),
        new("zh-CN", "ui.text.hostgpu.label", "显卡"),
        new("zh-HK", "ui.text.hostgpu.label", "顯卡"),

        new("en-US", "ui.text.hostgpucount.label", "GPU count"),
        new("ja-JP", "ui.text.hostgpucount.label", "GPU 数"),
        new("zh-CN", "ui.text.hostgpucount.label", "GPU 数量"),
        new("zh-HK", "ui.text.hostgpucount.label", "GPU 數量"),

        new("en-US", "ui.text.hostgpumodel.label", "GPU model"),
        new("ja-JP", "ui.text.hostgpumodel.label", "GPU モデル"),
        new("zh-CN", "ui.text.hostgpumodel.label", "GPU 型号"),
        new("zh-HK", "ui.text.hostgpumodel.label", "GPU 型號"),

        new("en-US", "ui.text.hosthealth.label", "Health"),
        new("ja-JP", "ui.text.hosthealth.label", "正常性"),
        new("zh-CN", "ui.text.hosthealth.label", "健康状态"),
        new("zh-HK", "ui.text.hosthealth.label", "健康狀態"),

        new("en-US", "ui.text.hosthealthy.label", "Healthy"),
        new("ja-JP", "ui.text.hosthealthy.label", "正常"),
        new("zh-CN", "ui.text.hosthealthy.label", "正常"),
        new("zh-HK", "ui.text.hosthealthy.label", "正常"),

        new("en-US", "ui.text.hosthotfix.label", "System updates"),
        new("ja-JP", "ui.text.hosthotfix.label", "システム更新"),
        new("zh-CN", "ui.text.hosthotfix.label", "系统补丁"),
        new("zh-HK", "ui.text.hosthotfix.label", "系統補丁"),

        new("en-US", "ui.text.hosthotfixcount.label", "Update count"),
        new("ja-JP", "ui.text.hosthotfixcount.label", "更新数"),
        new("zh-CN", "ui.text.hosthotfixcount.label", "补丁数量"),
        new("zh-HK", "ui.text.hosthotfixcount.label", "補丁數量"),

        new("en-US", "ui.text.hosthub.label", "Hub"),
        new("ja-JP", "ui.text.hosthub.label", "ハブ"),
        new("zh-CN", "ui.text.hosthub.label", "集线器"),
        new("zh-HK", "ui.text.hosthub.label", "集線器"),

        new("en-US", "ui.text.hosthypervisor.label", "Hypervisor"),
        new("ja-JP", "ui.text.hosthypervisor.label", "ハイパーバイザー"),
        new("zh-CN", "ui.text.hosthypervisor.label", "虚拟机监控程序"),
        new("zh-HK", "ui.text.hosthypervisor.label", "虛擬機監控程式"),

        new("en-US", "ui.text.hostinfo.label", "Host"),
        new("ja-JP", "ui.text.hostinfo.label", "ホスト"),
        new("zh-CN", "ui.text.hostinfo.label", "主机信息"),
        new("zh-HK", "ui.text.hostinfo.label", "主機資訊"),

        new("en-US", "ui.text.hostinput.label", "Input devices"),
        new("ja-JP", "ui.text.hostinput.label", "入力デバイス"),
        new("zh-CN", "ui.text.hostinput.label", "输入设备"),
        new("zh-HK", "ui.text.hostinput.label", "輸入設備"),

        new("en-US", "ui.text.hostinstalldate.label", "Install date"),
        new("ja-JP", "ui.text.hostinstalldate.label", "インストール日時"),
        new("zh-CN", "ui.text.hostinstalldate.label", "安装时间"),
        new("zh-HK", "ui.text.hostinstalldate.label", "安裝時間"),

        new("en-US", "ui.text.hostinterface.label", "Interface"),
        new("ja-JP", "ui.text.hostinterface.label", "インターフェース"),
        new("zh-CN", "ui.text.hostinterface.label", "接口"),
        new("zh-HK", "ui.text.hostinterface.label", "接口"),

        new("en-US", "ui.text.hostkeyboard.label", "Keyboard"),
        new("ja-JP", "ui.text.hostkeyboard.label", "キーボード"),
        new("zh-CN", "ui.text.hostkeyboard.label", "键盘"),
        new("zh-HK", "ui.text.hostkeyboard.label", "鍵盤"),

        new("en-US", "ui.text.hostl2.label", "L2 cache"),
        new("ja-JP", "ui.text.hostl2.label", "L2 キャッシュ"),
        new("zh-CN", "ui.text.hostl2.label", "二级缓存"),
        new("zh-HK", "ui.text.hostl2.label", "二級緩存"),

        new("en-US", "ui.text.hostl3.label", "L3 cache"),
        new("ja-JP", "ui.text.hostl3.label", "L3 キャッシュ"),
        new("zh-CN", "ui.text.hostl3.label", "三级缓存"),
        new("zh-HK", "ui.text.hostl3.label", "三級緩存"),

        new("en-US", "ui.text.hostlaptop.label", "Notebook"),
        new("ja-JP", "ui.text.hostlaptop.label", "ノートブック"),
        new("zh-CN", "ui.text.hostlaptop.label", "笔记本"),
        new("zh-HK", "ui.text.hostlaptop.label", "筆記本"),

        new("en-US", "ui.text.hostlastboot.label", "Last boot"),
        new("ja-JP", "ui.text.hostlastboot.label", "前回起動"),
        new("zh-CN", "ui.text.hostlastboot.label", "上次启动"),
        new("zh-HK", "ui.text.hostlastboot.label", "上次啟動"),

        new("en-US", "ui.text.hostlevel.label", "Level"),
        new("ja-JP", "ui.text.hostlevel.label", "レベル"),
        new("zh-CN", "ui.text.hostlevel.label", "级别"),
        new("zh-HK", "ui.text.hostlevel.label", "級別"),

        new("en-US", "ui.text.hostlinkstatus.label", "Connection status"),
        new("ja-JP", "ui.text.hostlinkstatus.label", "接続状態"),
        new("zh-CN", "ui.text.hostlinkstatus.label", "连接状态"),
        new("zh-HK", "ui.text.hostlinkstatus.label", "連線狀態"),

        new("en-US", "ui.text.hostlocaldisk.label", "Local disk"),
        new("ja-JP", "ui.text.hostlocaldisk.label", "ローカルディスク"),
        new("zh-CN", "ui.text.hostlocaldisk.label", "本地磁盘"),
        new("zh-HK", "ui.text.hostlocaldisk.label", "本機磁碟"),

        new("en-US", "ui.text.hostlogicaldisk.label", "Logical disk"),
        new("ja-JP", "ui.text.hostlogicaldisk.label", "論理ディスク"),
        new("zh-CN", "ui.text.hostlogicaldisk.label", "逻辑磁盘"),
        new("zh-HK", "ui.text.hostlogicaldisk.label", "邏輯磁碟"),

        new("en-US", "ui.text.hostlogicalprocessorcount.label", "Logical processor count"),
        new("ja-JP", "ui.text.hostlogicalprocessorcount.label", "論理プロセッサ数"),
        new("zh-CN", "ui.text.hostlogicalprocessorcount.label", "逻辑处理器数量"),
        new("zh-HK", "ui.text.hostlogicalprocessorcount.label", "邏輯處理器數量"),

        new("en-US", "ui.text.hostmanufacturer.label", "Manufacturer"),
        new("ja-JP", "ui.text.hostmanufacturer.label", "メーカー"),
        new("zh-CN", "ui.text.hostmanufacturer.label", "制造商"),
        new("zh-HK", "ui.text.hostmanufacturer.label", "製造商"),

        new("en-US", "ui.text.hostmanufacturerversion.label", "Manufacturer version"),
        new("ja-JP", "ui.text.hostmanufacturerversion.label", "メーカーバージョン"),
        new("zh-CN", "ui.text.hostmanufacturerversion.label", "制造商版本"),
        new("zh-HK", "ui.text.hostmanufacturerversion.label", "製造商版本"),

        new("en-US", "ui.text.hostmaxcapacity.label", "Max capacity"),
        new("ja-JP", "ui.text.hostmaxcapacity.label", "最大容量"),
        new("zh-CN", "ui.text.hostmaxcapacity.label", "最大容量"),
        new("zh-HK", "ui.text.hostmaxcapacity.label", "最大容量"),

        new("en-US", "ui.text.hostmaxclock.label", "Max clock"),
        new("ja-JP", "ui.text.hostmaxclock.label", "最大クロック"),
        new("zh-CN", "ui.text.hostmaxclock.label", "最大频率"),
        new("zh-HK", "ui.text.hostmaxclock.label", "最大頻率"),

        new("en-US", "ui.text.hostmedia.label", "Media"),
        new("ja-JP", "ui.text.hostmedia.label", "メディア"),
        new("zh-CN", "ui.text.hostmedia.label", "介质"),
        new("zh-HK", "ui.text.hostmedia.label", "介質"),

        new("en-US", "ui.text.hostmedialoaded.label", "Media loaded"),
        new("ja-JP", "ui.text.hostmedialoaded.label", "メディア装着"),
        new("zh-CN", "ui.text.hostmedialoaded.label", "已装载介质"),
        new("zh-HK", "ui.text.hostmedialoaded.label", "已裝載介質"),

        new("en-US", "ui.text.hostmemory.label", "Memory"),
        new("ja-JP", "ui.text.hostmemory.label", "メモリ"),
        new("zh-CN", "ui.text.hostmemory.label", "内存"),
        new("zh-HK", "ui.text.hostmemory.label", "記憶體"),

        new("en-US", "ui.text.hostmemorycount.label", "Memory module count"),
        new("ja-JP", "ui.text.hostmemorycount.label", "メモリ枚数"),
        new("zh-CN", "ui.text.hostmemorycount.label", "内存条数量"),
        new("zh-HK", "ui.text.hostmemorycount.label", "記憶體條數量"),

        new("en-US", "ui.text.hostmemorymodule.label", "Memory module"),
        new("ja-JP", "ui.text.hostmemorymodule.label", "メモリモジュール"),
        new("zh-CN", "ui.text.hostmemorymodule.label", "内存条"),
        new("zh-HK", "ui.text.hostmemorymodule.label", "記憶體條"),

        new("en-US", "ui.text.hostmemoryslots.label", "Memory slots"),
        new("ja-JP", "ui.text.hostmemoryslots.label", "メモリスロット数"),
        new("zh-CN", "ui.text.hostmemoryslots.label", "内存插槽数"),
        new("zh-HK", "ui.text.hostmemoryslots.label", "記憶體插槽數"),

        new("en-US", "ui.text.hostmodel.label", "Model"),
        new("ja-JP", "ui.text.hostmodel.label", "モデル"),
        new("zh-CN", "ui.text.hostmodel.label", "型号"),
        new("zh-HK", "ui.text.hostmodel.label", "型號"),

        new("en-US", "ui.text.hostmonitor.label", "Monitor"),
        new("ja-JP", "ui.text.hostmonitor.label", "モニター"),
        new("zh-CN", "ui.text.hostmonitor.label", "显示器"),
        new("zh-HK", "ui.text.hostmonitor.label", "顯示器"),

        new("en-US", "ui.text.hostmonitormanufacturer.label", "Monitor manufacturer"),
        new("ja-JP", "ui.text.hostmonitormanufacturer.label", "モニターメーカー"),
        new("zh-CN", "ui.text.hostmonitormanufacturer.label", "显示器制造商"),
        new("zh-HK", "ui.text.hostmonitormanufacturer.label", "顯示器製造商"),

        new("en-US", "ui.text.hostmonitorname.label", "Monitor name"),
        new("ja-JP", "ui.text.hostmonitorname.label", "モニター名"),
        new("zh-CN", "ui.text.hostmonitorname.label", "显示器名称"),
        new("zh-HK", "ui.text.hostmonitorname.label", "顯示器名稱"),

        new("en-US", "ui.text.hostmonitorserial.label", "Monitor serial"),
        new("ja-JP", "ui.text.hostmonitorserial.label", "モニターシリアル"),
        new("zh-CN", "ui.text.hostmonitorserial.label", "显示器序列号"),
        new("zh-HK", "ui.text.hostmonitorserial.label", "顯示器序列號"),

        new("en-US", "ui.text.hostmouse.label", "Mouse"),
        new("ja-JP", "ui.text.hostmouse.label", "マウス"),
        new("zh-CN", "ui.text.hostmouse.label", "鼠标"),
        new("zh-HK", "ui.text.hostmouse.label", "滑鼠"),

        new("en-US", "ui.text.hostnamefield.label", "Name"),
        new("ja-JP", "ui.text.hostnamefield.label", "名前"),
        new("zh-CN", "ui.text.hostnamefield.label", "名称"),
        new("zh-HK", "ui.text.hostnamefield.label", "名稱"),

        new("en-US", "ui.text.hostnetwork.label", "Network"),
        new("ja-JP", "ui.text.hostnetwork.label", "ネットワーク"),
        new("zh-CN", "ui.text.hostnetwork.label", "网络"),
        new("zh-HK", "ui.text.hostnetwork.label", "網絡"),

        new("en-US", "ui.text.hostnic.label", "Network adapter"),
        new("ja-JP", "ui.text.hostnic.label", "ネットワークアダプター"),
        new("zh-CN", "ui.text.hostnic.label", "网卡"),
        new("zh-HK", "ui.text.hostnic.label", "網卡"),

        new("en-US", "ui.text.hostoptical.label", "Optical drive"),
        new("ja-JP", "ui.text.hostoptical.label", "光学ドライブ"),
        new("zh-CN", "ui.text.hostoptical.label", "光驱"),
        new("zh-HK", "ui.text.hostoptical.label", "光驅"),

        new("en-US", "ui.text.hostorganization.label", "Organization"),
        new("ja-JP", "ui.text.hostorganization.label", "組織"),
        new("zh-CN", "ui.text.hostorganization.label", "组织"),
        new("zh-HK", "ui.text.hostorganization.label", "組織"),

        new("en-US", "ui.text.hostos.label", "Operating system"),
        new("ja-JP", "ui.text.hostos.label", "オペレーティングシステム"),
        new("zh-CN", "ui.text.hostos.label", "操作系统"),
        new("zh-HK", "ui.text.hostos.label", "操作系統"),

        new("en-US", "ui.text.hostowner.label", "Owner"),
        new("ja-JP", "ui.text.hostowner.label", "所有者"),
        new("zh-CN", "ui.text.hostowner.label", "所有者"),
        new("zh-HK", "ui.text.hostowner.label", "所有者"),

        new("en-US", "ui.text.hostpagefile.label", "Page file"),
        new("ja-JP", "ui.text.hostpagefile.label", "ページファイル"),
        new("zh-CN", "ui.text.hostpagefile.label", "页面文件"),
        new("zh-HK", "ui.text.hostpagefile.label", "頁面檔案"),

        new("en-US", "ui.text.hostpagefilepeak.label", "Page file peak"),
        new("ja-JP", "ui.text.hostpagefilepeak.label", "ページファイル最大"),
        new("zh-CN", "ui.text.hostpagefilepeak.label", "页面文件峰值"),
        new("zh-HK", "ui.text.hostpagefilepeak.label", "頁面檔案峰值"),

        new("en-US", "ui.text.hostpagefilesize.label", "Page file size"),
        new("ja-JP", "ui.text.hostpagefilesize.label", "ページファイルサイズ"),
        new("zh-CN", "ui.text.hostpagefilesize.label", "页面文件大小"),
        new("zh-HK", "ui.text.hostpagefilesize.label", "頁面檔案大小"),

        new("en-US", "ui.text.hostpagefileused.label", "Page file in use"),
        new("ja-JP", "ui.text.hostpagefileused.label", "ページファイル使用量"),
        new("zh-CN", "ui.text.hostpagefileused.label", "页面文件当前使用"),
        new("zh-HK", "ui.text.hostpagefileused.label", "頁面檔案目前使用"),

        new("en-US", "ui.text.hostparallelport.label", "Parallel port"),
        new("ja-JP", "ui.text.hostparallelport.label", "パラレルポート"),
        new("zh-CN", "ui.text.hostparallelport.label", "并口"),
        new("zh-HK", "ui.text.hostparallelport.label", "並口"),

        new("en-US", "ui.text.hostpartition.label", "Disk partition"),
        new("ja-JP", "ui.text.hostpartition.label", "ディスクパーティション"),
        new("zh-CN", "ui.text.hostpartition.label", "磁盘分区"),
        new("zh-HK", "ui.text.hostpartition.label", "磁碟分割區"),

        new("en-US", "ui.text.hostpartitioncount.label", "Partition count"),
        new("ja-JP", "ui.text.hostpartitioncount.label", "パーティション数"),
        new("zh-CN", "ui.text.hostpartitioncount.label", "分区数"),
        new("zh-HK", "ui.text.hostpartitioncount.label", "分區數"),

        new("en-US", "ui.text.hostpartnumber.label", "Part number"),
        new("ja-JP", "ui.text.hostpartnumber.label", "部品番号"),
        new("zh-CN", "ui.text.hostpartnumber.label", "料号"),
        new("zh-HK", "ui.text.hostpartnumber.label", "料號"),

        new("en-US", "ui.text.hostpartofdomain.label", "Domain joined"),
        new("ja-JP", "ui.text.hostpartofdomain.label", "ドメイン参加"),
        new("zh-CN", "ui.text.hostpartofdomain.label", "已加入域"),
        new("zh-HK", "ui.text.hostpartofdomain.label", "已加入域"),

        new("en-US", "ui.text.hostphysicaldisk.label", "Physical disk"),
        new("ja-JP", "ui.text.hostphysicaldisk.label", "物理ディスク"),
        new("zh-CN", "ui.text.hostphysicaldisk.label", "物理磁盘"),
        new("zh-HK", "ui.text.hostphysicaldisk.label", "物理磁碟"),

        new("en-US", "ui.text.hostphysicalmemory.label", "Physical memory"),
        new("ja-JP", "ui.text.hostphysicalmemory.label", "物理メモリ"),
        new("zh-CN", "ui.text.hostphysicalmemory.label", "物理内存"),
        new("zh-HK", "ui.text.hostphysicalmemory.label", "物理記憶體"),

        new("en-US", "ui.text.hostphysicalnic.label", "Physical adapter"),
        new("ja-JP", "ui.text.hostphysicalnic.label", "物理アダプター"),
        new("zh-CN", "ui.text.hostphysicalnic.label", "物理网卡"),
        new("zh-HK", "ui.text.hostphysicalnic.label", "物理網卡"),

        new("en-US", "ui.text.hostpnp.label", "Plug and play devices"),
        new("ja-JP", "ui.text.hostpnp.label", "プラグアンドプレイデバイス"),
        new("zh-CN", "ui.text.hostpnp.label", "即插即用设备"),
        new("zh-HK", "ui.text.hostpnp.label", "即插即用設備"),

        new("en-US", "ui.text.hostport.label", "Port"),
        new("ja-JP", "ui.text.hostport.label", "ポート"),
        new("zh-CN", "ui.text.hostport.label", "端口"),
        new("zh-HK", "ui.text.hostport.label", "端口"),

        new("en-US", "ui.text.hostportable.label", "Portable"),
        new("ja-JP", "ui.text.hostportable.label", "ポータブル"),
        new("zh-CN", "ui.text.hostportable.label", "便携机"),
        new("zh-HK", "ui.text.hostportable.label", "便攜機"),

        new("en-US", "ui.text.hostports.label", "Ports and slots"),
        new("ja-JP", "ui.text.hostports.label", "ポートとスロット"),
        new("zh-CN", "ui.text.hostports.label", "端口与插槽"),
        new("zh-HK", "ui.text.hostports.label", "端口與插槽"),

        new("en-US", "ui.text.hostprimarypartition.label", "Primary partition"),
        new("ja-JP", "ui.text.hostprimarypartition.label", "プライマリパーティション"),
        new("zh-CN", "ui.text.hostprimarypartition.label", "主分区"),
        new("zh-HK", "ui.text.hostprimarypartition.label", "主分區"),

        new("en-US", "ui.text.hostprocess.label", "Processes"),
        new("ja-JP", "ui.text.hostprocess.label", "プロセス"),
        new("zh-CN", "ui.text.hostprocess.label", "进程"),
        new("zh-HK", "ui.text.hostprocess.label", "進程"),

        new("en-US", "ui.text.hostprocesscount.label", "Process count"),
        new("ja-JP", "ui.text.hostprocesscount.label", "プロセス数"),
        new("zh-CN", "ui.text.hostprocesscount.label", "进程数量"),
        new("zh-HK", "ui.text.hostprocesscount.label", "進程數量"),

        new("en-US", "ui.text.hostprocessor.label", "Processor"),
        new("ja-JP", "ui.text.hostprocessor.label", "プロセッサ"),
        new("zh-CN", "ui.text.hostprocessor.label", "处理器"),
        new("zh-HK", "ui.text.hostprocessor.label", "處理器"),

        new("en-US", "ui.text.hostprocessorcount.label", "Processor count"),
        new("ja-JP", "ui.text.hostprocessorcount.label", "プロセッサ数"),
        new("zh-CN", "ui.text.hostprocessorcount.label", "处理器数量"),
        new("zh-HK", "ui.text.hostprocessorcount.label", "處理器數量"),

        new("en-US", "ui.text.hostprocessorid.label", "Processor ID"),
        new("ja-JP", "ui.text.hostprocessorid.label", "プロセッサ ID"),
        new("zh-CN", "ui.text.hostprocessorid.label", "处理器 ID"),
        new("zh-HK", "ui.text.hostprocessorid.label", "處理器 ID"),

        new("en-US", "ui.text.hostprogram.label", "Program"),
        new("ja-JP", "ui.text.hostprogram.label", "プログラム"),
        new("zh-CN", "ui.text.hostprogram.label", "程序"),
        new("zh-HK", "ui.text.hostprogram.label", "程式"),

        new("en-US", "ui.text.hostprogramcount.label", "Program count"),
        new("ja-JP", "ui.text.hostprogramcount.label", "プログラム数"),
        new("zh-CN", "ui.text.hostprogramcount.label", "程序数量"),
        new("zh-HK", "ui.text.hostprogramcount.label", "程式數量"),

        new("en-US", "ui.text.hostprograms.label", "Installed programs"),
        new("ja-JP", "ui.text.hostprograms.label", "インストール済みプログラム"),
        new("zh-CN", "ui.text.hostprograms.label", "已安装程序"),
        new("zh-HK", "ui.text.hostprograms.label", "已安裝程式"),

        new("en-US", "ui.text.hostprovider.label", "Provider"),
        new("ja-JP", "ui.text.hostprovider.label", "プロバイダー"),
        new("zh-CN", "ui.text.hostprovider.label", "提供程序"),
        new("zh-HK", "ui.text.hostprovider.label", "提供者"),

        new("en-US", "ui.text.hostpurpose.label", "Purpose"),
        new("ja-JP", "ui.text.hostpurpose.label", "用途"),
        new("zh-CN", "ui.text.hostpurpose.label", "用途"),
        new("zh-HK", "ui.text.hostpurpose.label", "用途"),

        new("en-US", "ui.text.hostramdisk.label", "RAM disk"),
        new("ja-JP", "ui.text.hostramdisk.label", "RAM ディスク"),
        new("zh-CN", "ui.text.hostramdisk.label", "内存盘"),
        new("zh-HK", "ui.text.hostramdisk.label", "記憶體盤"),

        new("en-US", "ui.text.hostrate.label", "Rate"),
        new("ja-JP", "ui.text.hostrate.label", "速度"),
        new("zh-CN", "ui.text.hostrate.label", "速率"),
        new("zh-HK", "ui.text.hostrate.label", "速率"),

        new("en-US", "ui.text.hostrefresh.label", "Refresh rate"),
        new("ja-JP", "ui.text.hostrefresh.label", "リフレッシュレート"),
        new("zh-CN", "ui.text.hostrefresh.label", "刷新率"),
        new("zh-HK", "ui.text.hostrefresh.label", "刷新率"),

        new("en-US", "ui.text.hostregistereduser.label", "Registered user"),
        new("ja-JP", "ui.text.hostregistereduser.label", "登録ユーザー"),
        new("zh-CN", "ui.text.hostregistereduser.label", "注册用户"),
        new("zh-HK", "ui.text.hostregistereduser.label", "註冊用戶"),

        new("en-US", "ui.text.hostreleasedate.label", "Release date"),
        new("ja-JP", "ui.text.hostreleasedate.label", "リリース日"),
        new("zh-CN", "ui.text.hostreleasedate.label", "发布日期"),
        new("zh-HK", "ui.text.hostreleasedate.label", "發布日期"),

        new("en-US", "ui.text.hostremovable.label", "Removable"),
        new("ja-JP", "ui.text.hostremovable.label", "リムーバブル"),
        new("zh-CN", "ui.text.hostremovable.label", "可移动"),
        new("zh-HK", "ui.text.hostremovable.label", "可移動"),

        new("en-US", "ui.text.hostresolution.label", "Resolution"),
        new("ja-JP", "ui.text.hostresolution.label", "解像度"),
        new("zh-CN", "ui.text.hostresolution.label", "分辨率"),
        new("zh-HK", "ui.text.hostresolution.label", "分辨率"),

        new("en-US", "ui.text.hostsensor.label", "Sensors"),
        new("ja-JP", "ui.text.hostsensor.label", "センサー"),
        new("zh-CN", "ui.text.hostsensor.label", "传感器"),
        new("zh-HK", "ui.text.hostsensor.label", "傳感器"),

        new("en-US", "ui.text.hostserial.label", "Serial Number"),
        new("ja-JP", "ui.text.hostserial.label", "シリアル番号"),
        new("zh-CN", "ui.text.hostserial.label", "序列号"),
        new("zh-HK", "ui.text.hostserial.label", "序列號"),

        new("en-US", "ui.text.hostserialport.label", "Serial port"),
        new("ja-JP", "ui.text.hostserialport.label", "シリアルポート"),
        new("zh-CN", "ui.text.hostserialport.label", "串口"),
        new("zh-HK", "ui.text.hostserialport.label", "串口"),

        new("en-US", "ui.text.hostservices.label", "System services"),
        new("ja-JP", "ui.text.hostservices.label", "システムサービス"),
        new("zh-CN", "ui.text.hostservices.label", "系统服务"),
        new("zh-HK", "ui.text.hostservices.label", "系統服務"),

        new("en-US", "ui.text.hostshare.label", "Shares"),
        new("ja-JP", "ui.text.hostshare.label", "共有"),
        new("zh-CN", "ui.text.hostshare.label", "共享"),
        new("zh-HK", "ui.text.hostshare.label", "共享"),

        new("en-US", "ui.text.hostsmbios.label", "SMBIOS version"),
        new("ja-JP", "ui.text.hostsmbios.label", "SMBIOS バージョン"),
        new("zh-CN", "ui.text.hostsmbios.label", "SMBIOS 版本"),
        new("zh-HK", "ui.text.hostsmbios.label", "SMBIOS 版本"),

        new("en-US", "ui.text.hostsmbiosmajor.label", "SMBIOS major version"),
        new("ja-JP", "ui.text.hostsmbiosmajor.label", "SMBIOS メジャー"),
        new("zh-CN", "ui.text.hostsmbiosmajor.label", "SMBIOS 主版本"),
        new("zh-HK", "ui.text.hostsmbiosmajor.label", "SMBIOS 主版本"),

        new("en-US", "ui.text.hostsmbiosminor.label", "SMBIOS minor version"),
        new("ja-JP", "ui.text.hostsmbiosminor.label", "SMBIOS マイナー"),
        new("zh-CN", "ui.text.hostsmbiosminor.label", "SMBIOS 次版本"),
        new("zh-HK", "ui.text.hostsmbiosminor.label", "SMBIOS 次版本"),

        new("en-US", "ui.text.hostsocket.label", "Socket"),
        new("ja-JP", "ui.text.hostsocket.label", "ソケット"),
        new("zh-CN", "ui.text.hostsocket.label", "插槽"),
        new("zh-HK", "ui.text.hostsocket.label", "插槽"),

        new("en-US", "ui.text.hostsound.label", "Sound card"),
        new("ja-JP", "ui.text.hostsound.label", "サウンドカード"),
        new("zh-CN", "ui.text.hostsound.label", "声卡"),
        new("zh-HK", "ui.text.hostsound.label", "聲卡"),

        new("en-US", "ui.text.hostspec.label", "Specification"),
        new("ja-JP", "ui.text.hostspec.label", "仕様"),
        new("zh-CN", "ui.text.hostspec.label", "规格"),
        new("zh-HK", "ui.text.hostspec.label", "規格"),

        new("en-US", "ui.text.hostspeed.label", "Speed"),
        new("ja-JP", "ui.text.hostspeed.label", "速度"),
        new("zh-CN", "ui.text.hostspeed.label", "速度"),
        new("zh-HK", "ui.text.hostspeed.label", "速度"),

        new("en-US", "ui.text.hoststartup.label", "Startup items"),
        new("ja-JP", "ui.text.hoststartup.label", "スタートアップ"),
        new("zh-CN", "ui.text.hoststartup.label", "启动项"),
        new("zh-HK", "ui.text.hoststartup.label", "啟動項"),

        new("en-US", "ui.text.hoststatus.label", "Status"),
        new("ja-JP", "ui.text.hoststatus.label", "状態"),
        new("zh-CN", "ui.text.hoststatus.label", "状态"),
        new("zh-HK", "ui.text.hoststatus.label", "狀態"),

        new("en-US", "ui.text.hoststorage.label", "Storage media"),
        new("ja-JP", "ui.text.hoststorage.label", "ストレージメディア"),
        new("zh-CN", "ui.text.hoststorage.label", "存储介质"),
        new("zh-HK", "ui.text.hoststorage.label", "存儲介質"),

        new("en-US", "ui.text.hostsystemdir.label", "System directory"),
        new("ja-JP", "ui.text.hostsystemdir.label", "システムディレクトリ"),
        new("zh-CN", "ui.text.hostsystemdir.label", "系统目录"),
        new("zh-HK", "ui.text.hostsystemdir.label", "系統目錄"),

        new("en-US", "ui.text.hostsystemfamily.label", "System family"),
        new("ja-JP", "ui.text.hostsystemfamily.label", "システムファミリ"),
        new("zh-CN", "ui.text.hostsystemfamily.label", "系统系列"),
        new("zh-HK", "ui.text.hostsystemfamily.label", "系統系列"),

        new("en-US", "ui.text.hostsystemid.label", "System identifier"),
        new("ja-JP", "ui.text.hostsystemid.label", "システム識別番号"),
        new("zh-CN", "ui.text.hostsystemid.label", "系统识别号"),
        new("zh-HK", "ui.text.hostsystemid.label", "系統識別號"),

        new("en-US", "ui.text.hostsystemname.label", "System name"),
        new("ja-JP", "ui.text.hostsystemname.label", "システム名"),
        new("zh-CN", "ui.text.hostsystemname.label", "系统名称"),
        new("zh-HK", "ui.text.hostsystemname.label", "系統名稱"),

        new("en-US", "ui.text.hostsystemtype.label", "System type"),
        new("ja-JP", "ui.text.hostsystemtype.label", "システムタイプ"),
        new("zh-CN", "ui.text.hostsystemtype.label", "系统类型"),
        new("zh-HK", "ui.text.hostsystemtype.label", "系統類型"),

        new("en-US", "ui.text.hostsystemvendor.label", "System vendor"),
        new("ja-JP", "ui.text.hostsystemvendor.label", "システムベンダー"),
        new("zh-CN", "ui.text.hostsystemvendor.label", "系统厂商"),
        new("zh-HK", "ui.text.hostsystemvendor.label", "系統廠商"),

        new("en-US", "ui.text.hostsystemversion.label", "System version"),
        new("ja-JP", "ui.text.hostsystemversion.label", "システムバージョン"),
        new("zh-CN", "ui.text.hostsystemversion.label", "系统版本"),
        new("zh-HK", "ui.text.hostsystemversion.label", "系統版本"),

        new("en-US", "ui.text.hosttag.label", "Tag"),
        new("ja-JP", "ui.text.hosttag.label", "タグ"),
        new("zh-CN", "ui.text.hosttag.label", "标记"),
        new("zh-HK", "ui.text.hosttag.label", "標記"),

        new("en-US", "ui.text.hosttemperature.label", "Temperature"),
        new("ja-JP", "ui.text.hosttemperature.label", "温度"),
        new("zh-CN", "ui.text.hosttemperature.label", "温度"),
        new("zh-HK", "ui.text.hosttemperature.label", "溫度"),

        new("en-US", "ui.text.hosttempprobe.label", "Temperature probe"),
        new("ja-JP", "ui.text.hosttempprobe.label", "温度プローブ"),
        new("zh-CN", "ui.text.hosttempprobe.label", "温度探头"),
        new("zh-HK", "ui.text.hosttempprobe.label", "溫度探頭"),

        new("en-US", "ui.text.hosttimezone.label", "Time zone"),
        new("ja-JP", "ui.text.hosttimezone.label", "タイムゾーン"),
        new("zh-CN", "ui.text.hosttimezone.label", "时区"),
        new("zh-HK", "ui.text.hosttimezone.label", "時區"),

        new("en-US", "ui.text.hosttimezoneid.label", "Time zone ID"),
        new("ja-JP", "ui.text.hosttimezoneid.label", "タイムゾーン ID"),
        new("zh-CN", "ui.text.hosttimezoneid.label", "时区 ID"),
        new("zh-HK", "ui.text.hosttimezoneid.label", "時區 ID"),

        new("en-US", "ui.text.hosttype.label", "Type"),
        new("ja-JP", "ui.text.hosttype.label", "タイプ"),
        new("zh-CN", "ui.text.hosttype.label", "类型"),
        new("zh-HK", "ui.text.hosttype.label", "類型"),

        new("en-US", "ui.text.hostuilanguage.label", "UI culture"),
        new("ja-JP", "ui.text.hostuilanguage.label", "UI 言語"),
        new("zh-CN", "ui.text.hostuilanguage.label", "界面语言"),
        new("zh-HK", "ui.text.hostuilanguage.label", "界面語言"),

        new("en-US", "ui.text.hostunhealthy.label", "Unhealthy"),
        new("ja-JP", "ui.text.hostunhealthy.label", "異常"),
        new("zh-CN", "ui.text.hostunhealthy.label", "不健康"),
        new("zh-HK", "ui.text.hostunhealthy.label", "不健康"),

        new("en-US", "ui.text.hostuptime.label", "Uptime"),
        new("ja-JP", "ui.text.hostuptime.label", "稼働時間"),
        new("zh-CN", "ui.text.hostuptime.label", "运行时间"),
        new("zh-HK", "ui.text.hostuptime.label", "運行時間"),

        new("en-US", "ui.text.hostusercount.label", "User count"),
        new("ja-JP", "ui.text.hostusercount.label", "ユーザー数"),
        new("zh-CN", "ui.text.hostusercount.label", "用户数"),
        new("zh-HK", "ui.text.hostusercount.label", "用戶數"),

        new("en-US", "ui.text.hostuuid.label", "System UUID"),
        new("ja-JP", "ui.text.hostuuid.label", "システム UUID"),
        new("zh-CN", "ui.text.hostuuid.label", "系统 UUID"),
        new("zh-HK", "ui.text.hostuuid.label", "系統 UUID"),

        new("en-US", "ui.text.hostversion.label", "Version"),
        new("ja-JP", "ui.text.hostversion.label", "バージョン"),
        new("zh-CN", "ui.text.hostversion.label", "版本"),
        new("zh-HK", "ui.text.hostversion.label", "版本"),

        new("en-US", "ui.text.hostvirtualfree.label", "Available virtual memory"),
        new("ja-JP", "ui.text.hostvirtualfree.label", "空き仮想メモリ"),
        new("zh-CN", "ui.text.hostvirtualfree.label", "可用虚拟内存"),
        new("zh-HK", "ui.text.hostvirtualfree.label", "可用虛擬記憶體"),

        new("en-US", "ui.text.hostvirtualization.label", "Virtualization firmware"),
        new("ja-JP", "ui.text.hostvirtualization.label", "仮想化ファームウェア"),
        new("zh-CN", "ui.text.hostvirtualization.label", "虚拟化固件"),
        new("zh-HK", "ui.text.hostvirtualization.label", "虛擬化固件"),

        new("en-US", "ui.text.hostvirtualtotal.label", "Total virtual memory"),
        new("ja-JP", "ui.text.hostvirtualtotal.label", "仮想メモリ合計"),
        new("zh-CN", "ui.text.hostvirtualtotal.label", "虚拟内存总量"),
        new("zh-HK", "ui.text.hostvirtualtotal.label", "虛擬記憶體總量"),

        new("en-US", "ui.text.hostvoltageprobe.label", "Voltage probe"),
        new("ja-JP", "ui.text.hostvoltageprobe.label", "電圧プローブ"),
        new("zh-CN", "ui.text.hostvoltageprobe.label", "电压探头"),
        new("zh-HK", "ui.text.hostvoltageprobe.label", "電壓探頭"),

        new("en-US", "ui.text.hostvolume.label", "Volume label"),
        new("ja-JP", "ui.text.hostvolume.label", "ボリュームラベル"),
        new("zh-CN", "ui.text.hostvolume.label", "卷标"),
        new("zh-HK", "ui.text.hostvolume.label", "卷標"),

        new("en-US", "ui.text.hostvolumeserial.label", "Volume serial"),
        new("ja-JP", "ui.text.hostvolumeserial.label", "ボリュームシリアル"),
        new("zh-CN", "ui.text.hostvolumeserial.label", "卷序列号"),
        new("zh-HK", "ui.text.hostvolumeserial.label", "卷序列號"),

        new("en-US", "ui.text.hostvram.label", "Video memory"),
        new("ja-JP", "ui.text.hostvram.label", "ビデオメモリ"),
        new("zh-CN", "ui.text.hostvram.label", "显存"),
        new("zh-HK", "ui.text.hostvram.label", "顯存"),

        new("en-US", "ui.text.hostwarning.label", "Warning"),
        new("ja-JP", "ui.text.hostwarning.label", "警告"),
        new("zh-CN", "ui.text.hostwarning.label", "警告"),
        new("zh-HK", "ui.text.hostwarning.label", "警告"),

        new("en-US", "ui.text.hostwindowsdir.label", "Windows directory"),
        new("ja-JP", "ui.text.hostwindowsdir.label", "Windows ディレクトリ"),
        new("zh-CN", "ui.text.hostwindowsdir.label", "Windows 目录"),
        new("zh-HK", "ui.text.hostwindowsdir.label", "Windows 目錄"),

        new("en-US", "ui.text.hostworkgroup.label", "Workgroup"),
        new("ja-JP", "ui.text.hostworkgroup.label", "ワークグループ"),
        new("zh-CN", "ui.text.hostworkgroup.label", "工作组"),
        new("zh-HK", "ui.text.hostworkgroup.label", "工作組"),

        new("en-US", "ui.text.hostyear.label", "Year of manufacture"),
        new("ja-JP", "ui.text.hostyear.label", "製造年"),
        new("zh-CN", "ui.text.hostyear.label", "制造年份"),
        new("zh-HK", "ui.text.hostyear.label", "製造年份"),

        new("en-US", "ui.text.hours.label", " hours "),
        new("ja-JP", "ui.text.hours.label", " 時間 "),
        new("zh-CN", "ui.text.hours.label", " 小时 "),
        new("zh-HK", "ui.text.hours.label", " 小時 "),

        new("en-US", "ui.text.howtooperate.message", "How to operate"),
        new("ja-JP", "ui.text.howtooperate.message", "操作方法"),
        new("zh-CN", "ui.text.howtooperate.message", "操作方法"),
        new("zh-HK", "ui.text.howtooperate.message", "操作方法"),

        new("en-US", "ui.text.howtooperatecontainsspecialcharacter.invalid", "How to operate contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.howtooperatecontainsspecialcharacter.invalid", "操作方法に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.howtooperatecontainsspecialcharacter.invalid", "操作方法包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.howtooperatecontainsspecialcharacter.invalid", "操作方法包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.id.label", "Primary key Id is invalid"),
        new("ja-JP", "ui.text.id.label", "主キー Id が無効です"),
        new("zh-CN", "ui.text.id.label", "主键 Id无效"),
        new("zh-HK", "ui.text.id.label", "主鍵 Id無效"),

        new("en-US", "ui.text.ignorewhenclosingprobeconnection.message", "Ignore when closing probe connection"),
        new("ja-JP", "ui.text.ignorewhenclosingprobeconnection.message", "プローブ接続を閉じるときに無視します"),
        new("zh-CN", "ui.text.ignorewhenclosingprobeconnection.message", "关闭探测连接时忽略"),
        new("zh-HK", "ui.text.ignorewhenclosingprobeconnection.message", "關閉探測連線時忽略"),

        new("en-US", "ui.text.ignorewhenclosingwindowtargetmaybeclosed.message", "Ignore when closing window: target may be closed"),
        new("ja-JP", "ui.text.ignorewhenclosingwindowtargetmaybeclosed.message", "ウィンドウを閉じるときに無視します: ターゲットが閉じられている可能性があります"),
        new("zh-CN", "ui.text.ignorewhenclosingwindowtargetmaybeclosed.message", "关闭窗口时忽略：目标可能已关闭"),
        new("zh-HK", "ui.text.ignorewhenclosingwindowtargetmaybeclosed.message", "關閉視窗時忽略：目標可能已關閉"),

        new("en-US", "ui.text.implement.message", "Implementation"),
        new("ja-JP", "ui.text.implement.message", "実施"),
        new("zh-CN", "ui.text.implement.message", "实施"),
        new("zh-HK", "ui.text.implement.message", "實施"),

        new("en-US", "ui.text.implementcontainsspecialcharacterspl.invalid", "Implementation contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.implementcontainsspecialcharacterspl.invalid", "実施に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.implementcontainsspecialcharacterspl.invalid", "实施包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.implementcontainsspecialcharacterspl.invalid", "實施包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.import.hint", "Import records from a file"),
        new("ja-JP", "ui.text.import.hint", "ファイルからレコードをインポート"),
        new("zh-CN", "ui.text.import.hint", "从文件导入记录"),
        new("zh-HK", "ui.text.import.hint", "從檔案匯入記錄"),

        new("en-US", "ui.text.import.label", "Import"),
        new("ja-JP", "ui.text.import.label", "インポート"),
        new("zh-CN", "ui.text.import.label", "导入"),
        new("zh-HK", "ui.text.import.label", "匯入"),

        new("en-US", "ui.text.importableheadervalidn0lines.message", "Importable: {headerValid:N0} lines"),
        new("ja-JP", "ui.text.importableheadervalidn0lines.message", "インポート可能：{headerValid:N0}行"),
        new("zh-CN", "ui.text.importableheadervalidn0lines.message", "可导入：{headerValid:N0} 行"),
        new("zh-HK", "ui.text.importableheadervalidn0lines.message", "可匯入：{headerValid:N0} 行"),

        new("en-US", "ui.text.importablelinevalidn0lines.message", "Importable: {lineValid:N0} lines"),
        new("ja-JP", "ui.text.importablelinevalidn0lines.message", "インポート可能：{lineValid:N0}行"),
        new("zh-CN", "ui.text.importablelinevalidn0lines.message", "可导入：{lineValid:N0} 行"),
        new("zh-HK", "ui.text.importablelinevalidn0lines.message", "可匯入：{lineValid:N0} 行"),

        new("en-US", "ui.text.importcanceled.message", "Import canceled"),
        new("ja-JP", "ui.text.importcanceled.message", "インポートがキャンセルされました"),
        new("zh-CN", "ui.text.importcanceled.message", "已取消导入"),
        new("zh-HK", "ui.text.importcanceled.message", "已取消匯入"),

        new("en-US", "ui.text.importcanceledculture.success", "Import canceledCulture。"),
        new("ja-JP", "ui.text.importcanceledculture.success", "言語のインポートをキャンセルしました。"),
        new("zh-CN", "ui.text.importcanceledculture.success", "已取消导入语言。"),
        new("zh-HK", "ui.text.importcanceledculture.success", "已取消匯入語言。"),

        new("en-US", "ui.text.importcanceledtranslation.success", "Import canceledTranslation。"),
        new("ja-JP", "ui.text.importcanceledtranslation.success", "翻訳のインポートをキャンセルしました。"),
        new("zh-CN", "ui.text.importcanceledtranslation.success", "已取消导入翻译。"),
        new("zh-HK", "ui.text.importcanceledtranslation.success", "已取消匯入翻譯。"),

        new("en-US", "ui.text.importcompleted.success", "Import completed"),
        new("ja-JP", "ui.text.importcompleted.success", "インポートが完了しました"),
        new("zh-CN", "ui.text.importcompleted.success", "导入完成"),
        new("zh-HK", "ui.text.importcompleted.success", "匯入完成"),

        new("en-US", "ui.text.importdatabase.message", "Import database"),
        new("ja-JP", "ui.text.importdatabase.message", "インポートデータベース"),
        new("zh-CN", "ui.text.importdatabase.message", "导入数据库"),
        new("zh-HK", "ui.text.importdatabase.message", "匯入資料庫"),

        new("en-US", "ui.text.importdataintotables.hint", "Import the data into the data tables."),
        new("ja-JP", "ui.text.importdataintotables.hint", "データをデータテーブルにインポートします。"),
        new("zh-CN", "ui.text.importdataintotables.hint", "将数据导入到数据表中"),
        new("zh-HK", "ui.text.importdataintotables.hint", "將資料匯入到資料表中"),

        new("en-US", "ui.text.importdialogshowsfailedtitle.error", "Import dialog shows failed: {Title}"),
        new("ja-JP", "ui.text.importdialogshowsfailedtitle.error", "インポートダイアログに失敗したと表示される: {Title}"),
        new("zh-CN", "ui.text.importdialogshowsfailedtitle.error", "导入对话框显示失败：{Title}"),
        new("zh-HK", "ui.text.importdialogshowsfailedtitle.error", "匯入對話框顯示失敗：{Title}"),

        new("en-US", "ui.text.importdirectoryhasbeenswitched.message", "Import directory has been switched:"),
        new("ja-JP", "ui.text.importdirectoryhasbeenswitched.message", "インポートディレクトリが切り替えられました："),
        new("zh-CN", "ui.text.importdirectoryhasbeenswitched.message", "已切换导入目录："),
        new("zh-HK", "ui.text.importdirectoryhasbeenswitched.message", "已切換匯入目錄："),

        new("en-US", "ui.text.importdirectoryswitched.message", "Import directory switched"),
        new("ja-JP", "ui.text.importdirectoryswitched.message", "インポートディレクトリを切り替えました"),
        new("zh-CN", "ui.text.importdirectoryswitched.message", "已切换导入目录"),
        new("zh-HK", "ui.text.importdirectoryswitched.message", "已切換匯入目錄"),

        new("en-US", "ui.text.imported.message", "Imported"),
        new("ja-JP", "ui.text.imported.message", "インポート済み"),
        new("zh-CN", "ui.text.imported.message", "已导入"),
        new("zh-HK", "ui.text.imported.message", "已匯入"),

        new("en-US", "ui.text.importfailed.error", "Import failed"),
        new("ja-JP", "ui.text.importfailed.error", "インポートに失敗しました"),
        new("zh-CN", "ui.text.importfailed.error", "导入失败"),
        new("zh-HK", "ui.text.importfailed.error", "匯入失敗"),

        new("en-US", "ui.text.importingdatabase.status", "Importing database..."),
        new("ja-JP", "ui.text.importingdatabase.status", "データベースにインポート中..."),
        new("zh-CN", "ui.text.importingdatabase.status", "正在导入数据库..."),
        new("zh-HK", "ui.text.importingdatabase.status", "正在匯入資料庫..."),

        new("en-US", "ui.text.importculture.label", "ImportCulture"),
        new("ja-JP", "ui.text.importculture.label", "言語をインポート"),
        new("zh-CN", "ui.text.importculture.label", "导入语言"),
        new("zh-HK", "ui.text.importculture.label", "匯入語言"),

        new("en-US", "ui.text.importculturefailed.error", "ImportCulturefailed"),
        new("ja-JP", "ui.text.importculturefailed.error", "言語のインポートに失敗しました"),
        new("zh-CN", "ui.text.importculturefailed.error", "导入语言失败"),
        new("zh-HK", "ui.text.importculturefailed.error", "匯入語言失敗"),

        new("en-US", "ui.text.importmaxfilebytesconfigurationisinvalid.invalid", "Import:MaxFileBytes configuration is invalid."),
        new("ja-JP", "ui.text.importmaxfilebytesconfigurationisinvalid.invalid", "Import:MaxFileBytes の設定が無効です。"),
        new("zh-CN", "ui.text.importmaxfilebytesconfigurationisinvalid.invalid", "Import:MaxFileBytes 配置无效。"),
        new("zh-HK", "ui.text.importmaxfilebytesconfigurationisinvalid.invalid", "Import:MaxFileBytes 設定無效。"),

        new("en-US", "ui.text.importrecord.message", "Records"),
        new("ja-JP", "ui.text.importrecord.message", "件"),
        new("zh-CN", "ui.text.importrecord.message", "记录"),
        new("zh-HK", "ui.text.importrecord.message", "記錄"),

        new("en-US", "ui.text.importresults.message", "Import results"),
        new("ja-JP", "ui.text.importresults.message", "インポート結果"),
        new("zh-CN", "ui.text.importresults.message", "导入结果"),
        new("zh-HK", "ui.text.importresults.message", "匯入結果"),

        new("en-US", "ui.text.importsuccessful.success", "Import successful"),
        new("ja-JP", "ui.text.importsuccessful.success", "インポート成功"),
        new("zh-CN", "ui.text.importsuccessful.success", "导入成功"),
        new("zh-HK", "ui.text.importsuccessful.success", "匯入成功"),

        new("en-US", "ui.text.importtableheader.message", "Import table header"),
        new("ja-JP", "ui.text.importtableheader.message", "インポートテーブルヘッダー"),
        new("zh-CN", "ui.text.importtableheader.message", "导入表头第 "),
        new("zh-HK", "ui.text.importtableheader.message", "匯入表頭第 "),

        new("en-US", "ui.text.importtemplate.message", "Import template"),
        new("ja-JP", "ui.text.importtemplate.message", "テンプレートをインポートする"),
        new("zh-CN", "ui.text.importtemplate.message", "导入模板"),
        new("zh-HK", "ui.text.importtemplate.message", "匯入模板"),

        new("en-US", "ui.text.importtranslation.label", "ImportTranslation"),
        new("ja-JP", "ui.text.importtranslation.label", "翻訳をインポート"),
        new("zh-CN", "ui.text.importtranslation.label", "导入翻译"),
        new("zh-HK", "ui.text.importtranslation.label", "匯入翻譯"),

        new("en-US", "ui.text.importtranslationfailed.error", "ImportTranslationfailed"),
        new("ja-JP", "ui.text.importtranslationfailed.error", "翻訳のインポートに失敗しました"),
        new("zh-CN", "ui.text.importtranslationfailed.error", "导入翻译失败"),
        new("zh-HK", "ui.text.importtranslationfailed.error", "匯入翻譯失敗"),

        new("en-US", "ui.text.incompletecitation.message", "Incomplete citation"),
        new("ja-JP", "ui.text.incompletecitation.message", "参照が不完全です"),
        new("zh-CN", "ui.text.incompletecitation.message", "引用不完整"),
        new("zh-HK", "ui.text.incompletecitation.message", "引用不完整"),

        new("en-US", "ui.text.informationrelease.message", "Information release"),
        new("ja-JP", "ui.text.informationrelease.message", "情報発行"),
        new("zh-CN", "ui.text.informationrelease.message", "情报发行"),
        new("zh-HK", "ui.text.informationrelease.message", "情報發行"),

        new("en-US", "ui.text.informationreleasecontainsspecialcha.invalid", "Information release contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.informationreleasecontainsspecialcha.invalid", "情報発行に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.informationreleasecontainsspecialcha.invalid", "情报发行包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.informationreleasecontainsspecialcha.invalid", "情報發行包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.initialization.message", "Initialization"),
        new("ja-JP", "ui.text.initialization.message", "初期化"),
        new("zh-CN", "ui.text.initialization.message", "初始化"),
        new("zh-HK", "ui.text.initialization.message", "初始化"),

        new("en-US", "ui.text.initializedatabase.hint", "Choose whether to initialize the database on startup"),
        new("ja-JP", "ui.text.initializedatabase.hint", "起動時にデータベースを初期化するかを選択"),
        new("zh-CN", "ui.text.initializedatabase.hint", "选择启动时是否初始化数据库"),
        new("zh-HK", "ui.text.initializedatabase.hint", "選擇啟動時是否初始化資料庫"),

        new("en-US", "ui.text.initializedatabase.label", "Initialize database"),
        new("ja-JP", "ui.text.initializedatabase.label", "データベースを初期化"),
        new("zh-CN", "ui.text.initializedatabase.label", "初始化数据库"),
        new("zh-HK", "ui.text.initializedatabase.label", "初始化資料庫"),

        new("en-US", "ui.text.installlocation.message", "Install location"),
        new("ja-JP", "ui.text.installlocation.message", "インストール場所"),
        new("zh-CN", "ui.text.installlocation.message", "安装位置"),
        new("zh-HK", "ui.text.installlocation.message", "安裝位置"),

        new("en-US", "ui.text.instructions.message", "Instructions"),
        new("ja-JP", "ui.text.instructions.message", "指示"),
        new("zh-CN", "ui.text.instructions.message", "指示"),
        new("zh-HK", "ui.text.instructions.message", "指示"),

        new("en-US", "ui.text.instructionscontainsspecialcharacter.invalid", "Instructions contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.instructionscontainsspecialcharacter.invalid", "指示に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.instructionscontainsspecialcharacter.invalid", "指示包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.instructionscontainsspecialcharacter.invalid", "指示包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.insufficientbytesforlinerowactualrequire.message", "Insufficient bytes for Line row: {lineBytes.Length} actual, {TaktEcTxtLayout.LineTotalLen} required."),
        new("ja-JP", "ui.text.insufficientbytesforlinerowactualrequire.message", "明細行の行のバイト数が不足しています：実際 {lineBytes.Length}、必要 {TaktEcTxtLayout.LineTotalLen}。"),
        new("zh-CN", "ui.text.insufficientbytesforlinerowactualrequire.message", "子表行字节不足：实际 {lineBytes.Length}，需要 {TaktEcTxtLayout.LineTotalLen}。"),
        new("zh-HK", "ui.text.insufficientbytesforlinerowactualrequire.message", "子表行位元組不足：實際 {lineBytes.Length}，需要 {TaktEcTxtLayout.LineTotalLen}。"),

        new("en-US", "ui.text.insufficientmemoryavailablepreflightrequ.message", "Insufficient memory available (preflight requires ~{megabytes} MiB), aborted to prevent memory overflow."),
        new("ja-JP", "ui.text.insufficientmemoryavailablepreflightrequ.message", "使用可能なメモリが不足しています（プレチェックには約{megabytes} MiBが必要です）。メモリオーバーフローを防ぐために中止されました。"),
        new("zh-CN", "ui.text.insufficientmemoryavailablepreflightrequ.message", "可用内存不足（预检需要约 {megabytes} MiB），已中止以防内存溢出。"),
        new("zh-HK", "ui.text.insufficientmemoryavailablepreflightrequ.message", "可用記憶體不足（預檢需要約 {megabytes} MiB），已中止以防記憶體溢出。"),

        new("en-US", "ui.text.insufficientmemoryoperationabortedplease.message", "Insufficient memory, operation aborted. Please close other programs and try again, or reduce the amount of TXT data before operating again."),
        new("ja-JP", "ui.text.insufficientmemoryoperationabortedplease.message", "メモリ不足のため、操作が中止されました。他のプログラムを終了してからもう一度お試しいただくか、TXTデータの量を減らしてから操作してください。"),
        new("zh-CN", "ui.text.insufficientmemoryoperationabortedplease.message", "内存不足，操作已中止。请关闭其他程序后重试，或减少 TXT 数据量后再操作。"),
        new("zh-HK", "ui.text.insufficientmemoryoperationabortedplease.message", "記憶體不足，操作已中止。請關閉其他程式後重試，或減少 TXT 資料量後再操作。"),

        new("en-US", "ui.text.insufficientnumberofrowsandcolumns.fragment", "Insufficient number of rows and columns."),
        new("ja-JP", "ui.text.insufficientnumberofrowsandcolumns.fragment", "行と列の数が不十分です。"),
        new("zh-CN", "ui.text.insufficientnumberofrowsandcolumns.fragment", " 行列数不足。"),
        new("zh-HK", "ui.text.insufficientnumberofrowsandcolumns.fragment", " 行列數不足。"),

        new("en-US", "ui.text.insufficientperms.message", "Insufficient Perms"),
        new("ja-JP", "ui.text.insufficientperms.message", "権限が不足しています"),
        new("zh-CN", "ui.text.insufficientperms.message", "权限不足"),
        new("zh-HK", "ui.text.insufficientperms.message", "權限不足"),

        new("en-US", "ui.text.interchangeability.message", "Interchangeability"),
        new("ja-JP", "ui.text.interchangeability.message", "互換性"),
        new("zh-CN", "ui.text.interchangeability.message", "互换性"),
        new("zh-HK", "ui.text.interchangeability.message", "互換性"),

        new("en-US", "ui.text.interchangeabilitycontainsspecialcha.invalid", "Interchangeability contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.interchangeabilitycontainsspecialcha.invalid", "互換性に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.interchangeabilitycontainsspecialcha.invalid", "互换性包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.interchangeabilitycontainsspecialcha.invalid", "互換性包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.interfacedisplayalllinetotaln0lines.message", "Interface display: all {lineTotal:N0} lines"),
        new("ja-JP", "ui.text.interfacedisplayalllinetotaln0lines.message", "画面表示：{lineTotal:N0}行すべて"),
        new("zh-CN", "ui.text.interfacedisplayalllinetotaln0lines.message", "界面显示：全部 {lineTotal:N0} 行"),
        new("zh-HK", "ui.text.interfacedisplayalllinetotaln0lines.message", "界面顯示：全部 {lineTotal:N0} 行"),

        new("en-US", "ui.text.interfacedisplayfirstrowtotalrow.message", "Interface display: first {uiCap:N0} row (total {lineTotal:N0} row)"),
        new("ja-JP", "ui.text.interfacedisplayfirstrowtotalrow.message", "画面表示：最初の{uiCap:N0}行（合計{lineTotal:N0}行）"),
        new("zh-CN", "ui.text.interfacedisplayfirstrowtotalrow.message", "界面显示：前 {uiCap:N0} 行（共 {lineTotal:N0} 行）"),
        new("zh-HK", "ui.text.interfacedisplayfirstrowtotalrow.message", "界面顯示：前 {uiCap:N0} 行（共 {lineTotal:N0} 行）"),

        new("en-US", "ui.text.interfacenotcaptured.message", "Interface not captured"),
        new("ja-JP", "ui.text.interfacenotcaptured.message", "画面がキャプチャされていません"),
        new("zh-CN", "ui.text.interfacenotcaptured.message", "界面未捕获"),
        new("zh-HK", "ui.text.interfacenotcaptured.message", "界面未捕獲"),

        new("en-US", "ui.text.intotal.message", "Total"),
        new("ja-JP", "ui.text.intotal.message", "合計"),
        new("zh-CN", "ui.text.intotal.message", "共有"),
        new("zh-HK", "ui.text.intotal.message", "共有"),

        new("en-US", "ui.text.invaliddirectory.invalid", "Invalid directory:"),
        new("ja-JP", "ui.text.invaliddirectory.invalid", "ディレクトリが無効です："),
        new("zh-CN", "ui.text.invaliddirectory.invalid", "目录无效："),
        new("zh-HK", "ui.text.invaliddirectory.invalid", "目錄無效："),

        new("en-US", "ui.text.ip.invalid", "Created IP address contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.ip.invalid", "作成 IP アドレスに特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.ip.invalid", "创建 IP 地址包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.ip.invalid", "建立 IP 地址包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.ip2.invalid", "Created IP contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.ip2.invalid", "作成 IPに特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.ip2.invalid", "创建 IP包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.ip2.invalid", "建立 IP包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.ip200.invalid", "Created IP address cannot exceed 200 characters"),
        new("ja-JP", "ui.text.ip200.invalid", "作成 IP アドレスは200文字を超えることはできません"),
        new("zh-CN", "ui.text.ip200.invalid", "创建 IP 地址长度不能超过200个字符"),
        new("zh-HK", "ui.text.ip200.invalid", "建立 IP 地址長度不能超過200個字元"),

        new("en-US", "ui.text.ip2002.invalid", "Created IP cannot exceed 200 characters"),
        new("ja-JP", "ui.text.ip2002.invalid", "作成 IPは200文字を超えることはできません"),
        new("zh-CN", "ui.text.ip2002.invalid", "创建 IP长度不能超过200个字符"),
        new("zh-HK", "ui.text.ip2002.invalid", "建立 IP長度不能超過200個字元"),

        new("en-US", "ui.text.issue.message", "Issue"),
        new("ja-JP", "ui.text.issue.message", "問題"),
        new("zh-CN", "ui.text.issue.message", "发行"),
        new("zh-HK", "ui.text.issue.message", "發行"),

        new("en-US", "ui.text.itisabouttobewrittenintothebusinesstable.message", "It is about to be written into the business table, please confirm that the target is correct."),
        new("ja-JP", "ui.text.itisabouttobewrittenintothebusinesstable.message", "まもなく業務表に書き込まれます。対象が正しいことをご確認ください。"),
        new("zh-CN", "ui.text.itisabouttobewrittenintothebusinesstable.message", "即将写入业务表，请确认目标无误。"),
        new("zh-HK", "ui.text.itisabouttobewrittenintothebusinesstable.message", "即將寫入業務表，請確認目標無誤。"),

        new("en-US", "ui.text.thiswillwritetotheofficialengineeringcha.message", "This will write to the official engineering change tables. Confirm the target is correct."),
        new("ja-JP", "ui.text.thiswillwritetotheofficialengineeringcha.message", "まもなく正式な設計変更表に書き込まれます。対象が正しいことを確認してください。"),
        new("zh-CN", "ui.text.thiswillwritetotheofficialengineeringcha.message", "即将写入正式设变表，请确认目标无误。"),
        new("zh-HK", "ui.text.thiswillwritetotheofficialengineeringcha.message", "即將寫入正式設變表，請確認目標無誤。"),

        new("en-US", "ui.text.japanese.message", "Japanese"),
        new("ja-JP", "ui.text.japanese.message", "日本語"),
        new("zh-CN", "ui.text.japanese.message", "日语"),
        new("zh-HK", "ui.text.japanese.message", "日語"),

        new("en-US", "ui.text.jump.message", "Jump"),
        new("ja-JP", "ui.text.jump.message", "ジャンプ"),
        new("zh-CN", "ui.text.jump.message", "跳转"),
        new("zh-HK", "ui.text.jump.message", "跳轉"),

        new("en-US", "ui.text.jumptospecifiedpage.message", "Jump to specified page"),
        new("ja-JP", "ui.text.jumptospecifiedpage.message", "指定されたページにジャンプする"),
        new("zh-CN", "ui.text.jumptospecifiedpage.message", "跳转到指定页"),
        new("zh-HK", "ui.text.jumptospecifiedpage.message", "跳轉到指定頁"),

        new("en-US", "ui.text.keywords.message", "Keywords"),
        new("ja-JP", "ui.text.keywords.message", "キーワード"),
        new("zh-CN", "ui.text.keywords.message", "关键字"),
        new("zh-HK", "ui.text.keywords.message", "關鍵字"),

        new("en-US", "ui.text.labelexportfailed.error", "{label}Export failed"),
        new("ja-JP", "ui.text.labelexportfailed.error", "{label}エクスポートに失敗しました"),
        new("zh-CN", "ui.text.labelexportfailed.error", "{label}导出失败"),
        new("zh-HK", "ui.text.labelexportfailed.error", "{label}匯出失敗"),

        new("en-US", "ui.text.labelexportsuccessful.success", "{label}Export successful"),
        new("ja-JP", "ui.text.labelexportsuccessful.success", "{label}エクスポートに成功しました"),
        new("zh-CN", "ui.text.labelexportsuccessful.success", "{label}导出成功"),
        new("zh-HK", "ui.text.labelexportsuccessful.success", "{label}匯出成功"),

        new("en-US", "ui.text.culture.title", "Localization culture"),
        new("ja-JP", "ui.text.culture.title", "ローカライズ言語"),
        new("zh-CN", "ui.text.culture.title", "本地化语言"),
        new("zh-HK", "ui.text.culture.title", "本地化語言"),

        new("en-US", "ui.text.culture2.message", "Culture:"),
        new("ja-JP", "ui.text.culture2.message", "言語："),
        new("zh-CN", "ui.text.culture2.message", "语言："),
        new("zh-HK", "ui.text.culture2.message", "語言："),

        new("en-US", "ui.text.cultureandtranslation.hint", "Open localization and translation"),
        new("ja-JP", "ui.text.cultureandtranslation.hint", "ローカライズと言語翻訳を開く"),
        new("zh-CN", "ui.text.cultureandtranslation.hint", "打开本地化与翻译"),
        new("zh-HK", "ui.text.cultureandtranslation.hint", "開啟本地化與翻譯"),

        new("en-US", "ui.text.cultureandtranslation.menu", "Localization"),
        new("ja-JP", "ui.text.cultureandtranslation.menu", "ローカライズ"),
        new("zh-CN", "ui.text.cultureandtranslation.menu", "本地化"),
        new("zh-HK", "ui.text.cultureandtranslation.menu", "本地化"),

        new("en-US", "ui.text.culturecode.invalid", "Culture code format is invalid."),
        new("ja-JP", "ui.text.culturecode.invalid", "言語コードの形式が正しくありません。"),
        new("zh-CN", "ui.text.culturecode.invalid", "语言代码格式不正确。"),
        new("zh-HK", "ui.text.culturecode.invalid", "語言代碼格式不正確。"),

        new("en-US", "ui.text.culturecode.label", "Culture Code"),
        new("ja-JP", "ui.text.culturecode.label", "言語コード"),
        new("zh-CN", "ui.text.culturecode.label", "语言代码"),
        new("zh-HK", "ui.text.culturecode.label", "語言代碼"),

        new("en-US", "ui.text.culturecode.placeholder", "Culture code"),
        new("ja-JP", "ui.text.culturecode.placeholder", "言語コード"),
        new("zh-CN", "ui.text.culturecode.placeholder", "语言代码"),
        new("zh-HK", "ui.text.culturecode.placeholder", "語言代碼"),

        new("en-US", "ui.text.culturecodeandnamecannotbeempty.required", "Culture code and name cannot be empty."),
        new("ja-JP", "ui.text.culturecodeandnamecannotbeempty.required", "言語コードと名称は空にできません。"),
        new("zh-CN", "ui.text.culturecodeandnamecannotbeempty.required", "语言代码和名称不能为空。"),
        new("zh-HK", "ui.text.culturecodeandnamecannotbeempty.required", "語言代碼和名稱不能為空。"),

        new("en-US", "ui.text.culturecodeandtranslationkeycannotbeempty.required", "Culture code and translation key cannot be empty."),
        new("ja-JP", "ui.text.culturecodeandtranslationkeycannotbeempty.required", "言語コードと翻訳キーは空にできません。"),
        new("zh-CN", "ui.text.culturecodeandtranslationkeycannotbeempty.required", "语言代码和翻译键不能为空。"),
        new("zh-HK", "ui.text.culturecodeandtranslationkeycannotbeempty.required", "語言代碼和翻譯鍵不能為空。"),

        new("en-US", "ui.text.culturecodecontainsspecialcharacter.invalid", "Culture code contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.culturecodecontainsspecialcharacter.invalid", "言語コードに特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.culturecodecontainsspecialcharacter.invalid", "语言代码包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.culturecodecontainsspecialcharacter.invalid", "語言代碼包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.cultureicon.label", "Culture Icon"),
        new("ja-JP", "ui.text.cultureicon.label", "言語アイコン"),
        new("zh-CN", "ui.text.cultureicon.label", "语言图标"),
        new("zh-HK", "ui.text.cultureicon.label", "語言圖示"),

        new("en-US", "ui.text.cultureiconcontainsspecialcharacter.invalid", "Culture icon contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.cultureiconcontainsspecialcharacter.invalid", "言語アイコンに特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.cultureiconcontainsspecialcharacter.invalid", "语言图标包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.cultureiconcontainsspecialcharacter.invalid", "語言圖示包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.cultureinformationtable.message", "Culture information table"),
        new("ja-JP", "ui.text.cultureinformationtable.message", "言語情報表"),
        new("zh-CN", "ui.text.cultureinformationtable.message", "语言信息表"),
        new("zh-HK", "ui.text.cultureinformationtable.message", "語言資訊表"),

        new("en-US", "ui.text.culturename.invalid", "Culture name format is invalid."),
        new("ja-JP", "ui.text.culturename.invalid", "言語名の形式が正しくありません。"),
        new("zh-CN", "ui.text.culturename.invalid", "语言名称格式不正确。"),
        new("zh-HK", "ui.text.culturename.invalid", "語言名稱格式不正確。"),

        new("en-US", "ui.text.culturename.label", "Culture name"),
        new("ja-JP", "ui.text.culturename.label", "言語名"),
        new("zh-CN", "ui.text.culturename.label", "语言名称"),
        new("zh-HK", "ui.text.culturename.label", "語言名稱"),

        new("en-US", "ui.text.culturenamecontainsspecialcharacter.invalid", "Culture name contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.culturenamecontainsspecialcharacter.invalid", "言語名に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.culturenamecontainsspecialcharacter.invalid", "语言名称包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.culturenamecontainsspecialcharacter.invalid", "語言名稱包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.culturenotavailable.message", "Culture not available:"),
        new("ja-JP", "ui.text.culturenotavailable.message", "利用できない言語："),
        new("zh-CN", "ui.text.culturenotavailable.message", "语言不可用："),
        new("zh-HK", "ui.text.culturenotavailable.message", "語言不可用："),

        new("en-US", "ui.text.culturerecords.fragment", " culture records."),
        new("ja-JP", "ui.text.culturerecords.fragment", " 件の言語。"),
        new("zh-CN", "ui.text.culturerecords.fragment", " 条语言。"),
        new("zh-HK", "ui.text.culturerecords.fragment", " 條語言。"),

        new("en-US", "ui.text.culturerecordsirreversible.fragment", " culture records? They cannot be recovered after deletion."),
        new("ja-JP", "ui.text.culturerecordsirreversible.fragment", " 件の言語を削除しますか？削除後は復元できません。"),
        new("zh-CN", "ui.text.culturerecordsirreversible.fragment", " 条语言？删除后不可恢复。"),
        new("zh-HK", "ui.text.culturerecordsirreversible.fragment", " 條語言？刪除後不可恢復。"),

        new("en-US", "ui.text.culturetemplate.message", "Culture template"),
        new("ja-JP", "ui.text.culturetemplate.message", "言語テンプレート"),
        new("zh-CN", "ui.text.culturetemplate.message", "语言模板"),
        new("zh-HK", "ui.text.culturetemplate.message", "語言模板"),

        new("en-US", "ui.text.lastpage.hint", "Go to the last page"),
        new("ja-JP", "ui.text.lastpage.hint", "最後のページへ移動"),
        new("zh-CN", "ui.text.lastpage.hint", "转到最后一页"),
        new("zh-HK", "ui.text.lastpage.hint", "轉到最後一頁"),

        new("en-US", "ui.text.engineeringchangecolumnschanged.message", "Engineering change {x.SourceEcCode}: {x.ChangedFieldCount:N0} columns changed"),
        new("ja-JP", "ui.text.engineeringchangecolumnschanged.message", "設計変更{x.SourceEcCode}：{x.ChangedFieldCount:N0}列を変更"),
        new("zh-CN", "ui.text.engineeringchangecolumnschanged.message", "设变 {x.SourceEcCode}：变更 {x.ChangedFieldCount:N0} 列"),
        new("zh-HK", "ui.text.engineeringchangecolumnschanged.message", "設變 {x.SourceEcCode}：變更 {x.ChangedFieldCount:N0} 列"),

        new("en-US", "ui.text.licensestatus.hint", "View the current license status"),
        new("ja-JP", "ui.text.licensestatus.hint", "現在のライセンス状態を表示"),
        new("zh-CN", "ui.text.licensestatus.hint", "查看当前许可状态"),
        new("zh-HK", "ui.text.licensestatus.hint", "查看目前許可狀態"),

        new("en-US", "ui.text.licensestatus.message", "License status"),
        new("ja-JP", "ui.text.licensestatus.message", "ライセンス状態"),
        new("zh-CN", "ui.text.licensestatus.message", "许可状态"),
        new("zh-HK", "ui.text.licensestatus.message", "許可狀態"),

        new("en-US", "ui.text.licensestatusauthorizedforlocalinstallat.message", "License status: Authorized (for local installation and use)"),
        new("ja-JP", "ui.text.licensestatusauthorizedforlocalinstallat.message", "ライセンス状態：ライセンス供与済み（本機にインストールして使用）"),
        new("zh-CN", "ui.text.licensestatusauthorizedforlocalinstallat.message", "许可状态：已授权（本机安装使用）"),
        new("zh-HK", "ui.text.licensestatusauthorizedforlocalinstallat.message", "許可狀態：已授權（本機安裝使用）"),

        new("en-US", "ui.text.licensetypeproprietarylicense.message", "License Type: Proprietary License"),
        new("ja-JP", "ui.text.licensetypeproprietarylicense.message", "ライセンスの種類：独占的ライセンス"),
        new("zh-CN", "ui.text.licensetypeproprietarylicense.message", "许可类型：专有许可"),
        new("zh-HK", "ui.text.licensetypeproprietarylicense.message", "許可類型：專有許可"),

        new("en-US", "ui.text.linenumber.message", "Row"),
        new("ja-JP", "ui.text.linenumber.message", "Row"),
        new("zh-CN", "ui.text.linenumber.message", "行号"),
        new("zh-HK", "ui.text.linenumber.message", "行號"),

        new("en-US", "ui.text.loadedroleperms.message", "Loaded Role Menuss:"),
        new("ja-JP", "ui.text.loadedroleperms.message", "ロールメニューが読み込まれました："),
        new("zh-CN", "ui.text.loadedroleperms.message", "已载入角色菜单："),
        new("zh-HK", "ui.text.loadedroleperms.message", "已載入角色選單："),

        new("en-US", "ui.text.loaddatabaseconfigfailed.error", "Failed to load database settings"),
        new("ja-JP", "ui.text.loaddatabaseconfigfailed.error", "データベース設定の読み込みに失敗しました"),
        new("zh-CN", "ui.text.loaddatabaseconfigfailed.error", "读取数据库配置失败"),
        new("zh-HK", "ui.text.loaddatabaseconfigfailed.error", "讀取資料庫設定失敗"),

        new("en-US", "ui.text.loading.status", "Loading"),
        new("ja-JP", "ui.text.loading.status", "読み込み中"),
        new("zh-CN", "ui.text.loading.status", "正在加载"),
        new("zh-HK", "ui.text.loading.status", "正在載入"),

        new("en-US", "ui.text.localname.label", "Local name"),
        new("ja-JP", "ui.text.localname.label", "ローカル名"),
        new("zh-CN", "ui.text.localname.label", "本地名称"),
        new("zh-HK", "ui.text.localname.label", "本地名稱"),

        new("en-US", "ui.text.localnamecontainsspecialcharacterspl.invalid", "Local name contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.localnamecontainsspecialcharacterspl.invalid", "ローカル名に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.localnamecontainsspecialcharacterspl.invalid", "本地名称包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.localnamecontainsspecialcharacterspl.invalid", "本地名稱包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.logcontent.label", "Log content"),
        new("ja-JP", "ui.text.logcontent.label", "ログ内容"),
        new("zh-CN", "ui.text.logcontent.label", "日志内容"),
        new("zh-HK", "ui.text.logcontent.label", "日誌內容"),

        new("en-US", "ui.text.logfile.label", "Log file"),
        new("ja-JP", "ui.text.logfile.label", "ログファイル"),
        new("zh-CN", "ui.text.logfile.label", "日志文件"),
        new("zh-HK", "ui.text.logfile.label", "日誌檔案"),

        new("en-US", "ui.text.loginpagecanceled.message", "Login page canceled"),
        new("ja-JP", "ui.text.loginpagecanceled.message", "ログインページがキャンセルされました"),
        new("zh-CN", "ui.text.loginpagecanceled.message", "登录页取消"),
        new("zh-HK", "ui.text.loginpagecanceled.message", "登入頁取消"),

        new("en-US", "ui.text.loginpagelogin.message", "Login page login"),
        new("ja-JP", "ui.text.loginpagelogin.message", "ログインページへのログイン"),
        new("zh-CN", "ui.text.loginpagelogin.message", "登录页登录"),
        new("zh-HK", "ui.text.loginpagelogin.message", "登入頁登入"),

        new("en-US", "ui.text.loginpagesystemuser.message", "Login page system user"),
        new("ja-JP", "ui.text.loginpagesystemuser.message", "ログインページのシステムユーザー"),
        new("zh-CN", "ui.text.loginpagesystemuser.message", "登录页系统用户"),
        new("zh-HK", "ui.text.loginpagesystemuser.message", "登入頁系統用戶"),

        new("en-US", "ui.text.loginpagesystemuserprompts.message", "Login page system user prompts"),
        new("ja-JP", "ui.text.loginpagesystemuserprompts.message", "ログインページのシステムユーザープロンプト"),
        new("zh-CN", "ui.text.loginpagesystemuserprompts.message", "登录页系统用户提示"),
        new("zh-HK", "ui.text.loginpagesystemuserprompts.message", "登入頁系統用戶提示"),

        new("en-US", "ui.text.loginpageusername.message", "Login page user code"),
        new("ja-JP", "ui.text.loginpageusername.message", "ログインページのユーザーコード"),
        new("zh-CN", "ui.text.loginpageusername.message", "登录页用户编码"),
        new("zh-HK", "ui.text.loginpageusername.message", "登入頁用戶編碼"),

        new("en-US", "ui.text.loginpageusernameplaceholder.message", "Login page user code placeholder"),
        new("ja-JP", "ui.text.loginpageusernameplaceholder.message", "ログインページのユーザーコードのプレースホルダー"),
        new("zh-CN", "ui.text.loginpageusernameplaceholder.message", "登录页用户编码占位"),
        new("zh-HK", "ui.text.loginpageusernameplaceholder.message", "登入頁用戶編碼佔位"),

        new("en-US", "ui.text.loginpageusernameprompt.message", "Login page user code prompt"),
        new("ja-JP", "ui.text.loginpageusernameprompt.message", "ログインページのユーザーコードプロンプト"),
        new("zh-CN", "ui.text.loginpageusernameprompt.message", "登录页用户编码提示"),
        new("zh-HK", "ui.text.loginpageusernameprompt.message", "登入頁用戶編碼提示"),

        new("en-US", "ui.text.loginpagewelcome.message", "Login page welcome"),
        new("ja-JP", "ui.text.loginpagewelcome.message", "ログインページへようこそ"),
        new("zh-CN", "ui.text.loginpagewelcome.message", "登录页欢迎"),
        new("zh-HK", "ui.text.loginpagewelcome.message", "登入頁歡迎"),

        new("en-US", "ui.text.loginsuccessful.success", "Login successful"),
        new("ja-JP", "ui.text.loginsuccessful.success", "ログイン成功"),
        new("zh-CN", "ui.text.loginsuccessful.success", "登录成功"),
        new("zh-HK", "ui.text.loginsuccessful.success", "登入成功"),

        new("en-US", "ui.text.logintaktbrandproductname.message", "Login — {TaktBrand.ProductName}"),
        new("ja-JP", "ui.text.logintaktbrandproductname.message", "ログイン — {TaktBrand.ProductName}"),
        new("zh-CN", "ui.text.logintaktbrandproductname.message", "登录 — {TaktBrand.ProductName}"),
        new("zh-HK", "ui.text.logintaktbrandproductname.message", "登入 — {TaktBrand.ProductName}"),

        new("en-US", "ui.text.loginwindowtitle.message", "Login window title"),
        new("ja-JP", "ui.text.loginwindowtitle.message", "ログインウィンドウのタイトル"),
        new("zh-CN", "ui.text.loginwindowtitle.message", "登录窗标题"),
        new("zh-HK", "ui.text.loginwindowtitle.message", "登入窗標題"),

        new("en-US", "ui.text.logkeyword.placeholder", "Log keyword"),
        new("ja-JP", "ui.text.logkeyword.placeholder", "ログキーワード"),
        new("zh-CN", "ui.text.logkeyword.placeholder", "日志关键字"),
        new("zh-HK", "ui.text.logkeyword.placeholder", "日誌關鍵字"),

        new("en-US", "ui.text.loglevel.label", "Log level"),
        new("ja-JP", "ui.text.loglevel.label", "ログレベル"),
        new("zh-CN", "ui.text.loglevel.label", "日志级别"),
        new("zh-HK", "ui.text.loglevel.label", "日誌級別"),

        new("en-US", "ui.text.loglevelcontainsspecialcharactersple.invalid", "Log level contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.loglevelcontainsspecialcharactersple.invalid", "ログレベルに特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.loglevelcontainsspecialcharactersple.invalid", "日志级别包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.loglevelcontainsspecialcharactersple.invalid", "日誌級別包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.logsqueryfailed.error", "Logs query failed："),
        new("ja-JP", "ui.text.logsqueryfailed.error", "システムログの検索に失敗しました："),
        new("zh-CN", "ui.text.logsqueryfailed.error", "系统日志查询失败："),
        new("zh-HK", "ui.text.logsqueryfailed.error", "系統日誌查詢失敗："),

        new("en-US", "ui.text.machinename.message", "Machine name"),
        new("ja-JP", "ui.text.machinename.message", "マシン名"),
        new("zh-CN", "ui.text.machinename.message", "机器名"),
        new("zh-HK", "ui.text.machinename.message", "機器名"),

        new("en-US", "ui.text.machinenamecontainsspecialcharacters.invalid", "Machine name contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.machinenamecontainsspecialcharacters.invalid", "マシン名に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.machinenamecontainsspecialcharacters.invalid", "机器名包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.machinenamecontainsspecialcharacters.invalid", "機器名包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.mainmaterial.message", "Main material"),
        new("ja-JP", "ui.text.mainmaterial.message", "主品目"),
        new("zh-CN", "ui.text.mainmaterial.message", "主物料"),
        new("zh-HK", "ui.text.mainmaterial.message", "主物料"),

        new("en-US", "ui.text.mainmaterialcontainsspecialcharacter.invalid", "Main material contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.mainmaterialcontainsspecialcharacter.invalid", "主品目に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.mainmaterialcontainsspecialcharacter.invalid", "主物料包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.mainmaterialcontainsspecialcharacter.invalid", "主物料包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.mainreasonforchange.message", "Main reason for change"),
        new("ja-JP", "ui.text.mainreasonforchange.message", "主変更理由"),
        new("zh-CN", "ui.text.mainreasonforchange.message", "主变更理由"),
        new("zh-HK", "ui.text.mainreasonforchange.message", "主變更理由"),

        new("en-US", "ui.text.mainreasonforchangecontainsspecialch.invalid", "Main reason for change contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.mainreasonforchangecontainsspecialch.invalid", "主変更理由に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.mainreasonforchangecontainsspecialch.invalid", "主变更理由包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.mainreasonforchangecontainsspecialch.invalid", "主變更理由包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.maintable.hint", "View the engineering change header table"),
        new("ja-JP", "ui.text.maintable.hint", "設変主テーブルを表示"),
        new("zh-CN", "ui.text.maintable.hint", "查看设变主表"),
        new("zh-HK", "ui.text.maintable.hint", "查看設變主表"),

        new("en-US", "ui.text.maintable.label", "Header"),
        new("ja-JP", "ui.text.maintable.label", "ヘッダ"),
        new("zh-CN", "ui.text.maintable.label", "主表"),
        new("zh-HK", "ui.text.maintable.label", "主表"),

        new("en-US", "ui.text.maintable.title", "Header"),
        new("ja-JP", "ui.text.maintable.title", "ヘッダ"),
        new("zh-CN", "ui.text.maintable.title", "主表"),
        new("zh-HK", "ui.text.maintable.title", "主表"),

        new("en-US", "ui.text.maintablechangedetails.message", "Header change details"),
        new("ja-JP", "ui.text.maintablechangedetails.message", "ヘッダの変更明細"),
        new("zh-CN", "ui.text.maintablechangedetails.message", "主表变更明细"),
        new("zh-HK", "ui.text.maintablechangedetails.message", "主表變更明細"),

        new("en-US", "ui.text.headerexceedslimitrowsabortedtopreventme.message", "Header exceeds limit {maxRows} rows, aborted to prevent memory overflow."),
        new("ja-JP", "ui.text.headerexceedslimitrowsabortedtopreventme.message", "ヘッダが上限の{maxRows}行を超えたため、メモリオーバーフローを防ぐために中止されました。"),
        new("zh-CN", "ui.text.headerexceedslimitrowsabortedtopreventme.message", "主表超过上限 {maxRows} 行，已中止以防内存溢出。"),
        new("zh-HK", "ui.text.headerexceedslimitrowsabortedtopreventme.message", "主表超過上限 {maxRows} 行，已中止以防記憶體溢出。"),

        new("en-US", "ui.text.maintableid.message", "Header ID"),
        new("ja-JP", "ui.text.maintableid.message", "ヘッダID"),
        new("zh-CN", "ui.text.maintableid.message", "主表Id"),
        new("zh-HK", "ui.text.maintableid.message", "主表Id"),

        new("en-US", "ui.text.maintableparsingfailed.error", "Header parsing failed"),
        new("ja-JP", "ui.text.maintableparsingfailed.error", "ヘッダの解析に失敗しました"),
        new("zh-CN", "ui.text.maintableparsingfailed.error", "主表解析失败"),
        new("zh-HK", "ui.text.maintableparsingfailed.error", "主表解析失敗"),

        new("en-US", "ui.text.maintablepreview.hint", "Preview engineering change header rows"),
        new("ja-JP", "ui.text.maintablepreview.hint", "設変主テーブル行をプレビュー"),
        new("zh-CN", "ui.text.maintablepreview.hint", "预览设变主表数据"),
        new("zh-HK", "ui.text.maintablepreview.hint", "預覽設變主表資料"),

        new("en-US", "ui.text.maintablepreview.title", "Header preview"),
        new("ja-JP", "ui.text.maintablepreview.title", "ヘッダのプレビュー"),
        new("zh-CN", "ui.text.maintablepreview.title", "主表预览"),
        new("zh-HK", "ui.text.maintablepreview.title", "主表預覽"),

        new("en-US", "ui.text.maintablepreviewheaderscountn0row.message", "Header: {_preview.Headers.Count:N0} row"),
        new("ja-JP", "ui.text.maintablepreviewheaderscountn0row.message", "ヘッダ：{_preview.Headers.Count:N0}行"),
        new("zh-CN", "ui.text.maintablepreviewheaderscountn0row.message", "主表：{_preview.Headers.Count:N0} 行"),
        new("zh-HK", "ui.text.maintablepreviewheaderscountn0row.message", "主表：{_preview.Headers.Count:N0} 行"),

        new("en-US", "ui.text.maintableupdateresultheaderupdatedn0.message", "Header update: {result.HeaderUpdated:N0}"),
        new("ja-JP", "ui.text.maintableupdateresultheaderupdatedn0.message", "ヘッダの更新：{result.HeaderUpdated:N0}"),
        new("zh-CN", "ui.text.maintableupdateresultheaderupdatedn0.message", "主表更新：{result.HeaderUpdated:N0}"),
        new("zh-HK", "ui.text.maintableupdateresultheaderupdatedn0.message", "主表更新：{result.HeaderUpdated:N0}"),

        new("en-US", "ui.text.memorymodule.label", "Memory module "),
        new("ja-JP", "ui.text.memorymodule.label", "メモリモジュール "),
        new("zh-CN", "ui.text.memorymodule.label", "内存条 "),
        new("zh-HK", "ui.text.memorymodule.label", "記憶體條 "),

        new("en-US", "ui.text.memoryusage.label", "Memory usage"),
        new("ja-JP", "ui.text.memoryusage.label", "メモリ使用率"),
        new("zh-CN", "ui.text.memoryusage.label", "内存使用率"),
        new("zh-HK", "ui.text.memoryusage.label", "記憶體使用率"),

        new("en-US", "ui.text.menu.message", "Menu"),
        new("ja-JP", "ui.text.menu.message", "メニュー"),
        new("zh-CN", "ui.text.menu.message", "菜单"),
        new("zh-HK", "ui.text.menu.message", "選單"),

        new("en-US", "ui.text.millisecondstaken.message", "Elapsed milliseconds"),
        new("ja-JP", "ui.text.millisecondstaken.message", "所要時間（ミリ秒）"),
        new("zh-CN", "ui.text.millisecondstaken.message", "耗时毫秒"),
        new("zh-HK", "ui.text.millisecondstaken.message", "耗時毫秒"),

        new("en-US", "ui.text.minimizedtotray.message", "The program is still running. Click the notification area icon to restore the window."),
        new("ja-JP", "ui.text.minimizedtotray.message", "プログラムは実行中です。通知領域のアイコンをクリックしてウィンドウを再表示してください。"),
        new("zh-CN", "ui.text.minimizedtotray.message", "程序仍在运行。请点击系统托盘中的图标唤醒程序。"),
        new("zh-HK", "ui.text.minimizedtotray.message", "程式仍在執行。請點擊系統匣中的圖示喚醒程式。"),

        new("en-US", "ui.text.minimizedtotray.title", "Minimized to the notification area"),
        new("ja-JP", "ui.text.minimizedtotray.title", "通知領域に最小化しました"),
        new("zh-CN", "ui.text.minimizedtotray.title", "已最小化到通知区域"),
        new("zh-HK", "ui.text.minimizedtotray.title", "已最小化到通知區域"),

        new("en-US", "ui.text.missingdata.message", "Missing data"),
        new("ja-JP", "ui.text.missingdata.message", "データがありません"),
        new("zh-CN", "ui.text.missingdata.message", "缺失数据"),
        new("zh-HK", "ui.text.missingdata.message", "缺失資料"),

        new("en-US", "ui.text.model.message", "Model"),
        new("ja-JP", "ui.text.model.message", "機種"),
        new("zh-CN", "ui.text.model.message", "机种"),
        new("zh-HK", "ui.text.model.message", "機種"),

        new("en-US", "ui.text.modelcontainsspecialcharactersplease.invalid", "Model contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.modelcontainsspecialcharactersplease.invalid", "機種に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.modelcontainsspecialcharactersplease.invalid", "机种包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.modelcontainsspecialcharactersplease.invalid", "機種包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.modeltitlestatus.message", "Model={row.SourceModel}; Title={row.SourceTitle}; Status={row.SourceStatus}"),
        new("ja-JP", "ui.text.modeltitlestatus.message", "モデル={row.SourceModel};タイトル={row.SourceTitle};ステータス={row.SourceStatus}"),
        new("zh-CN", "ui.text.modeltitlestatus.message", "机种={row.SourceModel}; 标题={row.SourceTitle}; 状态={row.SourceStatus}"),
        new("zh-HK", "ui.text.modeltitlestatus.message", "機種={row.SourceModel}; 標題={row.SourceTitle}; 狀態={row.SourceStatus}"),

        new("en-US", "ui.text.modificationdate.message", "Modification date"),
        new("ja-JP", "ui.text.modificationdate.message", "変更日"),
        new("zh-CN", "ui.text.modificationdate.message", "修改日期"),
        new("zh-HK", "ui.text.modificationdate.message", "修改日期"),

        new("en-US", "ui.text.modify.message", "Modify"),
        new("ja-JP", "ui.text.modify.message", "変更"),
        new("zh-CN", "ui.text.modify.message", "修改"),
        new("zh-HK", "ui.text.modify.message", "修改"),

        new("en-US", "ui.text.module.label", "Module"),
        new("ja-JP", "ui.text.module.label", "モジュール"),
        new("zh-CN", "ui.text.module.label", "模块"),
        new("zh-HK", "ui.text.module.label", "模組"),

        new("en-US", "ui.text.modulecontainsspecialcharacterspleas.invalid", "Module contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.modulecontainsspecialcharacterspleas.invalid", "モジュールに特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.modulecontainsspecialcharacterspleas.invalid", "模块包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.modulecontainsspecialcharacterspleas.invalid", "模組包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.moldequipmentmodificationandrepaircosts.message", "Mold equipment modification and repair costs"),
        new("ja-JP", "ui.text.moldequipmentmodificationandrepaircosts.message", "金型設備の改造費用"),
        new("zh-CN", "ui.text.moldequipmentmodificationandrepaircosts.message", "模具装备改修费"),
        new("zh-HK", "ui.text.moldequipmentmodificationandrepaircosts.message", "模具裝備改修費"),

        new("en-US", "ui.text.moldmodificationcost.message", "Mold modification cost"),
        new("ja-JP", "ui.text.moldmodificationcost.message", "金型改修費用"),
        new("zh-CN", "ui.text.moldmodificationcost.message", "模具改修费用"),
        new("zh-HK", "ui.text.moldmodificationcost.message", "模具改修費用"),

        new("en-US", "ui.text.moldmodificationcostcontainsspecialc.invalid", "Mold modification cost contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.moldmodificationcostcontainsspecialc.invalid", "金型改修費用に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.moldmodificationcostcontainsspecialc.invalid", "模具改修费用包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.moldmodificationcostcontainsspecialc.invalid", "模具改修費用包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.monitor.label", "Monitor "),
        new("ja-JP", "ui.text.monitor.label", "モニター "),
        new("zh-CN", "ui.text.monitor.label", "显示器 "),
        new("zh-HK", "ui.text.monitor.label", "顯示器 "),

        new("en-US", "ui.text.n0.message", "Old quantity cannot be less than 0"),
        new("ja-JP", "ui.text.n0.message", "旧数量は 0 未満にできません"),
        new("zh-CN", "ui.text.n0.message", "旧数量不能小于 0"),
        new("zh-HK", "ui.text.n0.message", "舊數量不能小於 0"),

        new("en-US", "ui.text.n01.invalid", "Operation status must be 0 or 1"),
        new("ja-JP", "ui.text.n01.invalid", "操作状態は 0 または 1 のみです"),
        new("zh-CN", "ui.text.n01.invalid", "操作状态只能是 0 或 1"),
        new("zh-HK", "ui.text.n01.invalid", "操作狀態只能是 0 或 1"),

        new("en-US", "ui.text.n012.invalid", "Is default must be 0 or 1"),
        new("ja-JP", "ui.text.n012.invalid", "既定かどうかは 0 または 1 のみです"),
        new("zh-CN", "ui.text.n012.invalid", "是否默认只能是 0 或 1"),
        new("zh-HK", "ui.text.n012.invalid", "是否預設只能是 0 或 1"),

        new("en-US", "ui.text.n013.invalid", "Is built-in must be 0 or 1"),
        new("ja-JP", "ui.text.n013.invalid", "組み込みかどうかは 0 または 1 のみです"),
        new("zh-CN", "ui.text.n013.invalid", "是否内置只能是 0 或 1"),
        new("zh-HK", "ui.text.n013.invalid", "是否內置只能是 0 或 1"),

        new("en-US", "ui.text.n014.invalid", "Is enabled must be 0 or 1"),
        new("ja-JP", "ui.text.n014.invalid", "有効かどうかは 0 または 1 のみです"),
        new("zh-CN", "ui.text.n014.invalid", "是否启用只能是 0 或 1"),
        new("zh-HK", "ui.text.n014.invalid", "是否啟用只能是 0 或 1"),

        new("en-US", "ui.text.n015.invalid", "Is granted must be 0 or 1"),
        new("ja-JP", "ui.text.n015.invalid", "付与済みかどうかは 0 または 1 のみです"),
        new("zh-CN", "ui.text.n015.invalid", "是否授予只能是 0 或 1"),
        new("zh-HK", "ui.text.n015.invalid", "是否授予只能是 0 或 1"),

        new("en-US", "ui.text.n02.message", "Sort order cannot be less than 0"),
        new("ja-JP", "ui.text.n02.message", "並び順は 0 未満にできません"),
        new("zh-CN", "ui.text.n02.message", "排序号不能小于 0"),
        new("zh-HK", "ui.text.n02.message", "排序號不能小於 0"),

        new("en-US", "ui.text.n03.message", "New quantity cannot be less than 0"),
        new("ja-JP", "ui.text.n03.message", "新数量は 0 未満にできません"),
        new("zh-CN", "ui.text.n03.message", "新数量不能小于 0"),
        new("zh-HK", "ui.text.n03.message", "新數量不能小於 0"),

        new("en-US", "ui.text.n10.invalid", "Model cannot exceed 10 characters"),
        new("ja-JP", "ui.text.n10.invalid", "機種は10文字を超えることはできません"),
        new("zh-CN", "ui.text.n10.invalid", "机种长度不能超过10个字符"),
        new("zh-HK", "ui.text.n10.invalid", "機種長度不能超過10個字元"),

        new("en-US", "ui.text.n100.invalid", "Machine name cannot exceed 100 characters"),
        new("ja-JP", "ui.text.n100.invalid", "マシン名は100文字を超えることはできません"),
        new("zh-CN", "ui.text.n100.invalid", "机器名长度不能超过100个字符"),
        new("zh-HK", "ui.text.n100.invalid", "機器名長度不能超過100個字元"),

        new("en-US", "ui.text.n1002.invalid", "Menu name cannot exceed 100 characters"),
        new("ja-JP", "ui.text.n1002.invalid", "メニュー名は100文字を超えることはできません"),
        new("zh-CN", "ui.text.n1002.invalid", "菜单名称长度不能超过100个字符"),
        new("zh-HK", "ui.text.n1002.invalid", "選單名稱長度不能超過100個字元"),

        new("en-US", "ui.text.n1003.invalid", "Display name cannot exceed 100 characters"),
        new("ja-JP", "ui.text.n1003.invalid", "表示名は100文字を超えることはできません"),
        new("zh-CN", "ui.text.n1003.invalid", "显示名称长度不能超过100个字符"),
        new("zh-HK", "ui.text.n1003.invalid", "顯示名稱長度不能超過100個字元"),

        new("en-US", "ui.text.n1004.invalid", "User code cannot exceed 100 characters"),
        new("ja-JP", "ui.text.n1004.invalid", "ユーザーコードは100文字を超えることはできません"),
        new("zh-CN", "ui.text.n1004.invalid", "用户编码长度不能超过100个字符"),
        new("zh-HK", "ui.text.n1004.invalid", "用戶編碼長度不能超過100個字元"),

        new("en-US", "ui.text.n102.invalid", "Technical notice cannot exceed 10 characters"),
        new("ja-JP", "ui.text.n102.invalid", "技連書は10文字を超えることはできません"),
        new("zh-CN", "ui.text.n102.invalid", "技联书长度不能超过10个字符"),
        new("zh-HK", "ui.text.n102.invalid", "技聯書長度不能超過10個字元"),

        new("en-US", "ui.text.n103.invalid", "Log level cannot exceed 10 characters"),
        new("ja-JP", "ui.text.n103.invalid", "ログレベルは10文字を超えることはできません"),
        new("zh-CN", "ui.text.n103.invalid", "日志级别长度不能超过10个字符"),
        new("zh-HK", "ui.text.n103.invalid", "日誌級別長度不能超過10個字元"),

        new("en-US", "ui.text.n120.invalid", "Old location cannot exceed 120 characters"),
        new("ja-JP", "ui.text.n120.invalid", "旧位置は120文字を超えることはできません"),
        new("zh-CN", "ui.text.n120.invalid", "旧位置长度不能超过120个字符"),
        new("zh-HK", "ui.text.n120.invalid", "舊位置長度不能超過120個字元"),

        new("en-US", "ui.text.n1202.invalid", "New location cannot exceed 120 characters"),
        new("ja-JP", "ui.text.n1202.invalid", "新位置は120文字を超えることはできません"),
        new("zh-CN", "ui.text.n1202.invalid", "新位置长度不能超过120个字符"),
        new("zh-HK", "ui.text.n1202.invalid", "新位置長度不能超過120個字元"),

        new("en-US", "ui.text.n13.invalid", "Mold repair cost cannot exceed 13 characters"),
        new("ja-JP", "ui.text.n13.invalid", "金型改修費用は13文字を超えることはできません"),
        new("zh-CN", "ui.text.n13.invalid", "模具改修费用长度不能超过13个字符"),
        new("zh-HK", "ui.text.n13.invalid", "模具改修費用長度不能超過13個字元"),

        new("en-US", "ui.text.n20.invalid", "Role code cannot exceed 20 characters"),
        new("ja-JP", "ui.text.n20.invalid", "ロールコードは20文字を超えることはできません"),
        new("zh-CN", "ui.text.n20.invalid", "角色编码长度不能超过20个字符"),
        new("zh-HK", "ui.text.n20.invalid", "角色編碼長度不能超過20個字元"),

        new("en-US", "ui.text.n200.invalid", "Operation method cannot exceed 200 characters"),
        new("ja-JP", "ui.text.n200.invalid", "操作方法は200文字を超えることはできません"),
        new("zh-CN", "ui.text.n200.invalid", "操作方法长度不能超过200个字符"),
        new("zh-HK", "ui.text.n200.invalid", "操作方法長度不能超過200個字元"),

        new("en-US", "ui.text.n2000.invalid", "Translation value cannot exceed 2000 characters"),
        new("ja-JP", "ui.text.n2000.invalid", "翻訳値は2000文字を超えることはできません"),
        new("zh-CN", "ui.text.n2000.invalid", "翻译值长度不能超过2000个字符"),
        new("zh-HK", "ui.text.n2000.invalid", "翻譯值長度不能超過2000個字元"),

        new("en-US", "ui.text.n2002.invalid", "Created by cannot exceed 200 characters"),
        new("ja-JP", "ui.text.n2002.invalid", "作成者は200文字を超えることはできません"),
        new("zh-CN", "ui.text.n2002.invalid", "创建人长度不能超过200个字符"),
        new("zh-HK", "ui.text.n2002.invalid", "建立人長度不能超過200個字元"),

        new("en-US", "ui.text.n2003.invalid", "Password hash cannot exceed 200 characters"),
        new("ja-JP", "ui.text.n2003.invalid", "パスワードハッシュは200文字を超えることはできません"),
        new("zh-CN", "ui.text.n2003.invalid", "密码哈希长度不能超过200个字符"),
        new("zh-HK", "ui.text.n2003.invalid", "密碼雜湊長度不能超過200個字元"),

        new("en-US", "ui.text.n2004.invalid", "System information cannot exceed 200 characters"),
        new("ja-JP", "ui.text.n2004.invalid", "システム情報は200文字を超えることはできません"),
        new("zh-CN", "ui.text.n2004.invalid", "系统信息长度不能超过200个字符"),
        new("zh-HK", "ui.text.n2004.invalid", "系統資訊長度不能超過200個字元"),

        new("en-US", "ui.text.n2010.invalid", "New material cannot exceed 20 characters"),
        new("ja-JP", "ui.text.n2010.invalid", "新品目は20文字を超えることはできません"),
        new("zh-CN", "ui.text.n2010.invalid", "新物料长度不能超过20个字符"),
        new("zh-HK", "ui.text.n2010.invalid", "新物料長度不能超過20個字元"),

        new("en-US", "ui.text.n2011.invalid", "User type cannot exceed 20 characters"),
        new("ja-JP", "ui.text.n2011.invalid", "ユーザータイプは20文字を超えることはできません"),
        new("zh-CN", "ui.text.n2011.invalid", "用户类型长度不能超过20个字符"),
        new("zh-HK", "ui.text.n2011.invalid", "用戶類型長度不能超過20個字元"),

        new("en-US", "ui.text.n2012.invalid", "Culture code cannot exceed 20 characters"),
        new("ja-JP", "ui.text.n2012.invalid", "言語コードは20文字を超えることはできません"),
        new("zh-CN", "ui.text.n2012.invalid", "语言代码长度不能超过20个字符"),
        new("zh-HK", "ui.text.n2012.invalid", "語言代碼長度不能超過20個字元"),

        new("en-US", "ui.text.n2013.invalid", "Culture icon cannot exceed 20 characters"),
        new("ja-JP", "ui.text.n2013.invalid", "言語アイコンは20文字を超えることはできません"),
        new("zh-CN", "ui.text.n2013.invalid", "语言图标长度不能超过20个字符"),
        new("zh-HK", "ui.text.n2013.invalid", "語言圖示長度不能超過20個字元"),

        new("en-US", "ui.text.n2014.invalid", "Main material cannot exceed 20 characters"),
        new("ja-JP", "ui.text.n2014.invalid", "主品目は20文字を超えることはできません"),
        new("zh-CN", "ui.text.n2014.invalid", "主物料长度不能超过20个字符"),
        new("zh-HK", "ui.text.n2014.invalid", "主物料長度不能超過20個字元"),

        new("en-US", "ui.text.n202.invalid", "Old item no. cannot exceed 20 characters"),
        new("ja-JP", "ui.text.n202.invalid", "旧品番は20文字を超えることはできません"),
        new("zh-CN", "ui.text.n202.invalid", "旧品号长度不能超过20个字符"),
        new("zh-HK", "ui.text.n202.invalid", "舊品號長度不能超過20個字元"),

        new("en-US", "ui.text.n203.invalid", "Old material cannot exceed 20 characters"),
        new("ja-JP", "ui.text.n203.invalid", "旧品目は20文字を超えることはできません"),
        new("zh-CN", "ui.text.n203.invalid", "旧物料长度不能超过20个字符"),
        new("zh-HK", "ui.text.n203.invalid", "舊物料長度不能超過20個字元"),

        new("en-US", "ui.text.n204.invalid", "Menu type cannot exceed 20 characters"),
        new("ja-JP", "ui.text.n204.invalid", "メニュータイプは20文字を超えることはできません"),
        new("zh-CN", "ui.text.n204.invalid", "菜单类型长度不能超过20个字符"),
        new("zh-HK", "ui.text.n204.invalid", "選單類型長度不能超過20個字元"),

        new("en-US", "ui.text.n205.invalid", "Parent item no. cannot exceed 20 characters"),
        new("ja-JP", "ui.text.n205.invalid", "上位品番は20文字を超えることはできません"),
        new("zh-CN", "ui.text.n205.invalid", "上阶品号长度不能超过20个字符"),
        new("zh-HK", "ui.text.n205.invalid", "上階品號長度不能超過20個字元"),

        new("en-US", "ui.text.n206.invalid", "Parent cannot exceed 20 characters"),
        new("ja-JP", "ui.text.n206.invalid", "上位は20文字を超えることはできません"),
        new("zh-CN", "ui.text.n206.invalid", "上阶长度不能超过20个字符"),
        new("zh-HK", "ui.text.n206.invalid", "上階長度不能超過20個字元"),

        new("en-US", "ui.text.n207.invalid", "Ecn meeting cannot exceed 20 characters"),
        new("ja-JP", "ui.text.n207.invalid", "設変会議は20文字を超えることはできません"),
        new("zh-CN", "ui.text.n207.invalid", "设变会议长度不能超过20个字符"),
        new("zh-HK", "ui.text.n207.invalid", "設變會議長度不能超過20個字元"),

        new("en-US", "ui.text.n208.invalid", "Finished goods cannot exceed 20 characters"),
        new("ja-JP", "ui.text.n208.invalid", "完成品は20文字を超えることはできません"),
        new("zh-CN", "ui.text.n208.invalid", "完成品长度不能超过20个字符"),
        new("zh-HK", "ui.text.n208.invalid", "完成品長度不能超過20個字元"),

        new("en-US", "ui.text.n209.invalid", "New item no. cannot exceed 20 characters"),
        new("ja-JP", "ui.text.n209.invalid", "新品番は20文字を超えることはできません"),
        new("zh-CN", "ui.text.n209.invalid", "新品号长度不能超过20个字符"),
        new("zh-HK", "ui.text.n209.invalid", "新品號長度不能超過20個字元"),

        new("en-US", "ui.text.n210.invalid", "Related drawing cannot exceed 210 characters"),
        new("ja-JP", "ui.text.n210.invalid", "関連図面は210文字を超えることはできません"),
        new("zh-CN", "ui.text.n210.invalid", "相关图纸长度不能超过210个字符"),
        new("zh-HK", "ui.text.n210.invalid", "相關圖紙長度不能超過210個字元"),

        new("en-US", "ui.text.n4.invalid", "Scheduling instruction cannot exceed 4 characters"),
        new("ja-JP", "ui.text.n4.invalid", "手配指示は4文字を超えることはできません"),
        new("zh-CN", "ui.text.n4.invalid", "安排指示长度不能超过4个字符"),
        new("zh-HK", "ui.text.n4.invalid", "安排指示長度不能超過4個字元"),

        new("en-US", "ui.text.n40.invalid", "Safety standard cannot exceed 40 characters"),
        new("ja-JP", "ui.text.n40.invalid", "安全規格は40文字を超えることはできません"),
        new("zh-CN", "ui.text.n40.invalid", "安规长度不能超过40个字符"),
        new("zh-HK", "ui.text.n40.invalid", "安規長度不能超過40個字元"),

        new("en-US", "ui.text.n4000.invalid", "Log content cannot exceed 4000 characters"),
        new("ja-JP", "ui.text.n4000.invalid", "ログ内容は4000文字を超えることはできません"),
        new("zh-CN", "ui.text.n4000.invalid", "日志内容长度不能超过4000个字符"),
        new("zh-HK", "ui.text.n4000.invalid", "日誌內容長度不能超過4000個字元"),

        new("en-US", "ui.text.n40002.invalid", "Ecn content cannot exceed 4000 characters"),
        new("ja-JP", "ui.text.n40002.invalid", "設変内容は4000文字を超えることはできません"),
        new("zh-CN", "ui.text.n40002.invalid", "设变内容长度不能超过4000个字符"),
        new("zh-HK", "ui.text.n40002.invalid", "設變內容長度不能超過4000個字元"),

        new("en-US", "ui.text.n4010.invalid", "Model cannot exceed 40 characters"),
        new("ja-JP", "ui.text.n4010.invalid", "機種は40文字を超えることはできません"),
        new("zh-CN", "ui.text.n4010.invalid", "机种长度不能超过40个字符"),
        new("zh-HK", "ui.text.n4010.invalid", "機種長度不能超過40個字元"),

        new("en-US", "ui.text.n4011.invalid", "Progress status cannot exceed 40 characters"),
        new("ja-JP", "ui.text.n4011.invalid", "進行状況は40文字を超えることはできません"),
        new("zh-CN", "ui.text.n4011.invalid", "进行状况长度不能超过40个字符"),
        new("zh-HK", "ui.text.n4011.invalid", "進行狀況長度不能超過40個字元"),

        new("en-US", "ui.text.n4012.invalid", "Old description cannot exceed 40 characters"),
        new("ja-JP", "ui.text.n4012.invalid", "旧説明は40文字を超えることはできません"),
        new("zh-CN", "ui.text.n4012.invalid", "旧描述长度不能超过40个字符"),
        new("zh-HK", "ui.text.n4012.invalid", "舊描述長度不能超過40個字元"),

        new("en-US", "ui.text.n4013.invalid", "Old item name cannot exceed 40 characters"),
        new("ja-JP", "ui.text.n4013.invalid", "旧品名は40文字を超えることはできません"),
        new("zh-CN", "ui.text.n4013.invalid", "旧品名长度不能超过40个字符"),
        new("zh-HK", "ui.text.n4013.invalid", "舊品名長度不能超過40個字元"),

        new("en-US", "ui.text.n4014.invalid", "Old location cannot exceed 40 characters"),
        new("ja-JP", "ui.text.n4014.invalid", "旧位置は40文字を超えることはできません"),
        new("zh-CN", "ui.text.n4014.invalid", "旧位置长度不能超过40个字符"),
        new("zh-HK", "ui.text.n4014.invalid", "舊位置長度不能超過40個字元"),

        new("en-US", "ui.text.n4015.invalid", "Customer approval cannot exceed 40 characters"),
        new("ja-JP", "ui.text.n4015.invalid", "顧客承認は40文字を超えることはできません"),
        new("zh-CN", "ui.text.n4015.invalid", "客户承认长度不能超过40个字符"),
        new("zh-HK", "ui.text.n4015.invalid", "客戶承認長度不能超過40個字元"),

        new("en-US", "ui.text.n4016.invalid", "Information release cannot exceed 40 characters"),
        new("ja-JP", "ui.text.n4016.invalid", "情報発行は40文字を超えることはできません"),
        new("zh-CN", "ui.text.n4016.invalid", "情报发行长度不能超过40个字符"),
        new("zh-HK", "ui.text.n4016.invalid", "情報發行長度不能超過40個字元"),

        new("en-US", "ui.text.n4017.invalid", "Implementation cannot exceed 40 characters"),
        new("ja-JP", "ui.text.n4017.invalid", "実施は40文字を超えることはできません"),
        new("zh-CN", "ui.text.n4017.invalid", "实施长度不能超过40个字符"),
        new("zh-HK", "ui.text.n4017.invalid", "實施長度不能超過40個字元"),

        new("en-US", "ui.text.n4018.invalid", "New description cannot exceed 40 characters"),
        new("ja-JP", "ui.text.n4018.invalid", "新説明は40文字を超えることはできません"),
        new("zh-CN", "ui.text.n4018.invalid", "新描述长度不能超过40个字符"),
        new("zh-HK", "ui.text.n4018.invalid", "新描述長度不能超過40個字元"),

        new("en-US", "ui.text.n4019.invalid", "New item name cannot exceed 40 characters"),
        new("ja-JP", "ui.text.n4019.invalid", "新品名は40文字を超えることはできません"),
        new("zh-CN", "ui.text.n4019.invalid", "新品名长度不能超过40个字符"),
        new("zh-HK", "ui.text.n4019.invalid", "新品名長度不能超過40個字元"),

        new("en-US", "ui.text.n402.invalid", "Title cannot exceed 40 characters"),
        new("ja-JP", "ui.text.n402.invalid", "タイトルは40文字を超えることはできません"),
        new("zh-CN", "ui.text.n402.invalid", "标题长度不能超过40个字符"),
        new("zh-HK", "ui.text.n402.invalid", "標題長度不能超過40個字元"),

        new("en-US", "ui.text.n4020.invalid", "New location cannot exceed 40 characters"),
        new("ja-JP", "ui.text.n4020.invalid", "新位置は40文字を超えることはできません"),
        new("zh-CN", "ui.text.n4020.invalid", "新位置长度不能超过40个字符"),
        new("zh-HK", "ui.text.n4020.invalid", "新位置長度不能超過40個字元"),

        new("en-US", "ui.text.n4021.invalid", "Brochure revision cannot exceed 40 characters"),
        new("ja-JP", "ui.text.n4021.invalid", "パンフレット訂正は40文字を超えることはできません"),
        new("zh-CN", "ui.text.n4021.invalid", "宣传手册订正长度不能超过40个字符"),
        new("zh-HK", "ui.text.n4021.invalid", "宣傳手冊訂正長度不能超過40個字元"),

        new("en-US", "ui.text.n4022.invalid", "User manual revision cannot exceed 40 characters"),
        new("ja-JP", "ui.text.n4022.invalid", "ユーザーマニュアル訂正は40文字を超えることはできません"),
        new("zh-CN", "ui.text.n4022.invalid", "用户手册订正长度不能超过40个字符"),
        new("zh-HK", "ui.text.n4022.invalid", "用戶手冊訂正長度不能超過40個字元"),

        new("en-US", "ui.text.n4023.invalid", "Primary change reason cannot exceed 40 characters"),
        new("ja-JP", "ui.text.n4023.invalid", "主変更理由は40文字を超えることはできません"),
        new("zh-CN", "ui.text.n4023.invalid", "主变更理由长度不能超过40个字符"),
        new("zh-HK", "ui.text.n4023.invalid", "主變更理由長度不能超過40個字元"),

        new("en-US", "ui.text.n4024.invalid", "Status cannot exceed 40 characters"),
        new("ja-JP", "ui.text.n4024.invalid", "状態は40文字を超えることはできません"),
        new("zh-CN", "ui.text.n4024.invalid", "状态长度不能超过40个字符"),
        new("zh-HK", "ui.text.n4024.invalid", "狀態長度不能超過40個字元"),

        new("en-US", "ui.text.n403.invalid", "Standard document revision cannot exceed 40 characters"),
        new("ja-JP", "ui.text.n403.invalid", "標準書訂正は40文字を超えることはできません"),
        new("zh-CN", "ui.text.n403.invalid", "标准书订正长度不能超过40个字符"),
        new("zh-HK", "ui.text.n403.invalid", "標準書訂正長度不能超過40個字元"),

        new("en-US", "ui.text.n404.invalid", "Operation type cannot exceed 40 characters"),
        new("ja-JP", "ui.text.n404.invalid", "操作タイプは40文字を超えることはできません"),
        new("zh-CN", "ui.text.n404.invalid", "操作类型长度不能超过40个字符"),
        new("zh-HK", "ui.text.n404.invalid", "操作類型長度不能超過40個字元"),

        new("en-US", "ui.text.n405.invalid", "Cost change cannot exceed 40 characters"),
        new("ja-JP", "ui.text.n405.invalid", "原価変動は40文字を超えることはできません"),
        new("zh-CN", "ui.text.n405.invalid", "成本变动长度不能超过40个字符"),
        new("zh-HK", "ui.text.n405.invalid", "成本變動長度不能超過40個字元"),

        new("en-US", "ui.text.n406.invalid", "Cost unit cannot exceed 40 characters"),
        new("ja-JP", "ui.text.n406.invalid", "原価単位は40文字を超えることはできません"),
        new("zh-CN", "ui.text.n406.invalid", "成本单位长度不能超过40个字符"),
        new("zh-HK", "ui.text.n406.invalid", "成本單位長度不能超過40個字元"),

        new("en-US", "ui.text.n407.invalid", "Secondary change reason cannot exceed 40 characters"),
        new("ja-JP", "ui.text.n407.invalid", "二次変更理由は40文字を超えることはできません"),
        new("zh-CN", "ui.text.n407.invalid", "次变更理由长度不能超过40个字符"),
        new("zh-HK", "ui.text.n407.invalid", "次變更理由長度不能超過40個字元"),

        new("en-US", "ui.text.n408.invalid", "Service manual revision cannot exceed 40 characters"),
        new("ja-JP", "ui.text.n408.invalid", "サービスマニュアル訂正は40文字を超えることはできません"),
        new("zh-CN", "ui.text.n408.invalid", "服务手册订正长度不能超过40个字符"),
        new("zh-HK", "ui.text.n408.invalid", "服務手冊訂正長度不能超過40個字元"),

        new("en-US", "ui.text.n409.invalid", "Serial management cannot exceed 40 characters"),
        new("ja-JP", "ui.text.n409.invalid", "機番管理は40文字を超えることはできません"),
        new("zh-CN", "ui.text.n409.invalid", "机番管理长度不能超过40个字符"),
        new("zh-HK", "ui.text.n409.invalid", "機番管理長度不能超過40個字元"),

        new("en-US", "ui.text.n42.invalid", "Interchangeability cannot exceed 4 characters"),
        new("ja-JP", "ui.text.n42.invalid", "互換性は4文字を超えることはできません"),
        new("zh-CN", "ui.text.n42.invalid", "互换性长度不能超过4个字符"),
        new("zh-HK", "ui.text.n42.invalid", "互換性長度不能超過4個字元"),

        new("en-US", "ui.text.n43.invalid", "Old part handling cannot exceed 4 characters"),
        new("ja-JP", "ui.text.n43.invalid", "旧部品処理は4文字を超えることはできません"),
        new("zh-CN", "ui.text.n43.invalid", "旧部品处理长度不能超过4个字符"),
        new("zh-HK", "ui.text.n43.invalid", "舊部品處理長度不能超過4個字元"),

        new("en-US", "ui.text.n44.invalid", "Classification cannot exceed 4 characters"),
        new("ja-JP", "ui.text.n44.invalid", "区分は4文字を超えることはできません"),
        new("zh-CN", "ui.text.n44.invalid", "区分长度不能超过4个字符"),
        new("zh-HK", "ui.text.n44.invalid", "區分長度不能超過4個字元"),

        new("en-US", "ui.text.n45.invalid", "Instruction cannot exceed 4 characters"),
        new("ja-JP", "ui.text.n45.invalid", "指示は4文字を超えることはできません"),
        new("zh-CN", "ui.text.n45.invalid", "指示长度不能超过4个字符"),
        new("zh-HK", "ui.text.n45.invalid", "指示長度不能超過4個字元"),

        new("en-US", "ui.text.n50.invalid", "Local name cannot exceed 50 characters"),
        new("ja-JP", "ui.text.n50.invalid", "ローカル名は50文字を超えることはできません"),
        new("zh-CN", "ui.text.n50.invalid", "本地名称长度不能超过50个字符"),
        new("zh-HK", "ui.text.n50.invalid", "本地名稱長度不能超過50個字元"),

        new("en-US", "ui.text.n500.invalid", "Remark description cannot exceed 500 characters"),
        new("ja-JP", "ui.text.n500.invalid", "備考説明は500文字を超えることはできません"),
        new("zh-CN", "ui.text.n500.invalid", "备注说明长度不能超过500个字符"),
        new("zh-HK", "ui.text.n500.invalid", "備註說明長度不能超過500個字元"),

        new("en-US", "ui.text.n5002.invalid", "Remark cannot exceed 500 characters"),
        new("ja-JP", "ui.text.n5002.invalid", "備考は500文字を超えることはできません"),
        new("zh-CN", "ui.text.n5002.invalid", "备注长度不能超过500个字符"),
        new("zh-HK", "ui.text.n5002.invalid", "備註長度不能超過500個字元"),

        new("en-US", "ui.text.n5003.invalid", "Translation key cannot exceed 500 characters"),
        new("ja-JP", "ui.text.n5003.invalid", "翻訳キーは500文字を超えることはできません"),
        new("zh-CN", "ui.text.n5003.invalid", "翻译键长度不能超过500个字符"),
        new("zh-HK", "ui.text.n5003.invalid", "翻譯鍵長度不能超過500個字元"),

        new("en-US", "ui.text.n5004.invalid", "Description cannot exceed 500 characters"),
        new("ja-JP", "ui.text.n5004.invalid", "説明は500文字を超えることはできません"),
        new("zh-CN", "ui.text.n5004.invalid", "说明长度不能超过500个字符"),
        new("zh-HK", "ui.text.n5004.invalid", "說明長度不能超過500個字元"),

        new("en-US", "ui.text.n5005.invalid", "Avatar cannot exceed 500 characters"),
        new("ja-JP", "ui.text.n5005.invalid", "アバターは500文字を超えることはできません"),
        new("zh-CN", "ui.text.n5005.invalid", "头像长度不能超过500个字符"),
        new("zh-HK", "ui.text.n5005.invalid", "頭像長度不能超過500個字元"),

        new("en-US", "ui.text.n5006.invalid", "Source log path cannot exceed 500 characters"),
        new("ja-JP", "ui.text.n5006.invalid", "ソースログパスは500文字を超えることはできません"),
        new("zh-CN", "ui.text.n5006.invalid", "源日志路径长度不能超过500个字符"),
        new("zh-HK", "ui.text.n5006.invalid", "源日誌路徑長度不能超過500個字元"),

        new("en-US", "ui.text.n502.invalid", "Role name cannot exceed 50 characters"),
        new("ja-JP", "ui.text.n502.invalid", "ロール名は50文字を超えることはできません"),
        new("zh-CN", "ui.text.n502.invalid", "角色名称长度不能超过50个字符"),
        new("zh-HK", "ui.text.n502.invalid", "角色名稱長度不能超過50個字元"),

        new("en-US", "ui.text.n503.invalid", "Module cannot exceed 50 characters"),
        new("ja-JP", "ui.text.n503.invalid", "モジュールは50文字を超えることはできません"),
        new("zh-CN", "ui.text.n503.invalid", "模块长度不能超过50个字符"),
        new("zh-HK", "ui.text.n503.invalid", "模組長度不能超過50個字元"),

        new("en-US", "ui.text.n504.invalid", "Created by cannot exceed 50 characters"),
        new("ja-JP", "ui.text.n504.invalid", "作成者は50文字を超えることはできません"),
        new("zh-CN", "ui.text.n504.invalid", "新建人长度不能超过50个字符"),
        new("zh-HK", "ui.text.n504.invalid", "新建人長度不能超過50個字元"),

        new("en-US", "ui.text.n505.invalid", "Culture name cannot exceed 50 characters"),
        new("ja-JP", "ui.text.n505.invalid", "言語名は50文字を超えることはできません"),
        new("zh-CN", "ui.text.n505.invalid", "语言名称长度不能超过50个字符"),
        new("zh-HK", "ui.text.n505.invalid", "語言名稱長度不能超過50個字元"),

        new("en-US", "ui.text.n6.invalid", "Ecn number cannot exceed 6 characters"),
        new("ja-JP", "ui.text.n6.invalid", "設変番号は6文字を超えることはできません"),
        new("zh-CN", "ui.text.n6.invalid", "设变号码长度不能超过6个字符"),
        new("zh-HK", "ui.text.n6.invalid", "設變號碼長度不能超過6個字元"),

        new("en-US", "ui.text.n80.invalid", "Parent menu code cannot exceed 80 characters"),
        new("ja-JP", "ui.text.n80.invalid", "親メニューコードは80文字を超えることはできません"),
        new("zh-CN", "ui.text.n80.invalid", "父菜单编码长度不能超过80个字符"),
        new("zh-HK", "ui.text.n80.invalid", "父選單編碼長度不能超過80個字元"),

        new("en-US", "ui.text.n802.invalid", "Permission code cannot exceed 80 characters"),
        new("ja-JP", "ui.text.n802.invalid", "権限コードは80文字を超えることはできません"),
        new("zh-CN", "ui.text.n802.invalid", "权限编码长度不能超过80个字符"),
        new("zh-HK", "ui.text.n802.invalid", "權限編碼長度不能超過80個字元"),

        new("en-US", "ui.text.n803.invalid", "Permission code cannot exceed 80 characters"),
        new("ja-JP", "ui.text.n803.invalid", "権限コードは80文字を超えることはできません"),
        new("zh-CN", "ui.text.n803.invalid", "权限编码长度不能超过80个字符"),
        new("zh-HK", "ui.text.n803.invalid", "權限編碼長度不能超過80個字元"),

        new("en-US", "ui.text.name.label", "Name"),
        new("ja-JP", "ui.text.name.label", "名前"),
        new("zh-CN", "ui.text.name.label", "名称"),
        new("zh-HK", "ui.text.name.label", "名稱"),

        new("en-US", "ui.text.networkadapter.label", "Network adapter "),
        new("ja-JP", "ui.text.networkadapter.label", "ネットワークアダプター "),
        new("zh-CN", "ui.text.networkadapter.label", "网卡 "),
        new("zh-HK", "ui.text.networkadapter.label", "網卡 "),

        new("en-US", "ui.text.new.hint", "Create a new record"),
        new("ja-JP", "ui.text.new.hint", "新しいレコードを作成"),
        new("zh-CN", "ui.text.new.hint", "新建一条记录"),
        new("zh-HK", "ui.text.new.hint", "新建一條記錄"),

        new("en-US", "ui.text.new.label", "New"),
        new("ja-JP", "ui.text.new.label", "新規作成"),
        new("zh-CN", "ui.text.new.label", "新建"),
        new("zh-HK", "ui.text.new.label", "新建"),

        new("en-US", "ui.text.new2.hint", "Create a new record"),
        new("ja-JP", "ui.text.new2.hint", "新しいレコードを作成"),
        new("zh-CN", "ui.text.new2.hint", "新增一条记录"),
        new("zh-HK", "ui.text.new2.hint", "新增一條記錄"),

        new("en-US", "ui.text.new2.label", "New"),
        new("ja-JP", "ui.text.new2.label", "追加"),
        new("zh-CN", "ui.text.new2.label", "新增"),
        new("zh-HK", "ui.text.new2.label", "新增"),

        new("en-US", "ui.text.newdate.message", "New date"),
        new("ja-JP", "ui.text.newdate.message", "作成日"),
        new("zh-CN", "ui.text.newdate.message", "新建日期"),
        new("zh-HK", "ui.text.newdate.message", "新建日期"),

        new("en-US", "ui.text.newdescription.message", "New description"),
        new("ja-JP", "ui.text.newdescription.message", "新説明"),
        new("zh-CN", "ui.text.newdescription.message", "新描述"),
        new("zh-HK", "ui.text.newdescription.message", "新描述"),

        new("en-US", "ui.text.newdescriptioncontainsspecialcharact.invalid", "New description contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.newdescriptioncontainsspecialcharact.invalid", "新説明に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.newdescriptioncontainsspecialcharact.invalid", "新描述包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.newdescriptioncontainsspecialcharact.invalid", "新描述包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.newculture.label", "NewCulture"),
        new("ja-JP", "ui.text.newculture.label", "言語を追加"),
        new("zh-CN", "ui.text.newculture.label", "新增语言"),
        new("zh-HK", "ui.text.newculture.label", "新增語言"),

        new("en-US", "ui.text.newlocation.message", "New location"),
        new("ja-JP", "ui.text.newlocation.message", "新位置"),
        new("zh-CN", "ui.text.newlocation.message", "新位置"),
        new("zh-HK", "ui.text.newlocation.message", "新位置"),

        new("en-US", "ui.text.newlocationcontainsspecialcharacters.invalid", "New location contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.newlocationcontainsspecialcharacters.invalid", "新位置に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.newlocationcontainsspecialcharacters.invalid", "新位置包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.newlocationcontainsspecialcharacters.invalid", "新位置包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.newlyaddednumberchange.message", "Added engineering change number:"),
        new("ja-JP", "ui.text.newlyaddednumberchange.message", "新規設計変更番号："),
        new("zh-CN", "ui.text.newlyaddednumberchange.message", "新增设变号："),
        new("zh-HK", "ui.text.newlyaddednumberchange.message", "新增設變號："),

        new("en-US", "ui.text.newmaterial.message", "New material"),
        new("ja-JP", "ui.text.newmaterial.message", "新品目"),
        new("zh-CN", "ui.text.newmaterial.message", "新物料"),
        new("zh-HK", "ui.text.newmaterial.message", "新物料"),

        new("en-US", "ui.text.newmaterialcontainsspecialcharacters.invalid", "New material contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.newmaterialcontainsspecialcharacters.invalid", "新品目に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.newmaterialcontainsspecialcharacters.invalid", "新物料包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.newmaterialcontainsspecialcharacters.invalid", "新物料包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.newproductname.message", "New product name"),
        new("ja-JP", "ui.text.newproductname.message", "新品名"),
        new("zh-CN", "ui.text.newproductname.message", "新品名"),
        new("zh-HK", "ui.text.newproductname.message", "新品名"),

        new("en-US", "ui.text.newproductnamecontainsspecialcharact.invalid", "New product name contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.newproductnamecontainsspecialcharact.invalid", "新品名に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.newproductnamecontainsspecialcharact.invalid", "新品名包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.newproductnamecontainsspecialcharact.invalid", "新品名包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.newproductnumber.message", "New product number"),
        new("ja-JP", "ui.text.newproductnumber.message", "新品番"),
        new("zh-CN", "ui.text.newproductnumber.message", "新品号"),
        new("zh-HK", "ui.text.newproductnumber.message", "新品號"),

        new("en-US", "ui.text.newproductnumbercontainsspecialchara.invalid", "New product number contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.newproductnumbercontainsspecialchara.invalid", "新品番に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.newproductnumbercontainsspecialchara.invalid", "新品号包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.newproductnumbercontainsspecialchara.invalid", "新品號包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.newquantity.message", "New quantity"),
        new("ja-JP", "ui.text.newquantity.message", "新数量"),
        new("zh-CN", "ui.text.newquantity.message", "新数量"),
        new("zh-HK", "ui.text.newquantity.message", "新數量"),

        new("en-US", "ui.text.newrolepermshavebeenadded.message", "New Role Menuss have been added:"),
        new("ja-JP", "ui.text.newrolepermshavebeenadded.message", "ロールメニューが追加されました："),
        new("zh-CN", "ui.text.newrolepermshavebeenadded.message", "已新增角色菜单："),
        new("zh-HK", "ui.text.newrolepermshavebeenadded.message", "已新增角色選單："),

        new("en-US", "ui.text.newroleshavebeenadded.message", "New roles have been added:"),
        new("ja-JP", "ui.text.newroleshavebeenadded.message", "追加されたロール："),
        new("zh-CN", "ui.text.newroleshavebeenadded.message", "已新增角色："),
        new("zh-HK", "ui.text.newroleshavebeenadded.message", "已新增角色："),

        new("en-US", "ui.text.newsubtableresultlineinsertedn0.message", "New Line: {result.LineInserted:N0}"),
        new("ja-JP", "ui.text.newsubtableresultlineinsertedn0.message", "明細行の追加：{result.LineInserted:N0}"),
        new("zh-CN", "ui.text.newsubtableresultlineinsertedn0.message", "子表新增：{result.LineInserted:N0}"),
        new("zh-HK", "ui.text.newsubtableresultlineinsertedn0.message", "子表新增：{result.LineInserted:N0}"),

        new("en-US", "ui.text.newtranslation.label", "NewTranslation"),
        new("ja-JP", "ui.text.newtranslation.label", "翻訳を追加"),
        new("zh-CN", "ui.text.newtranslation.label", "新增翻译"),
        new("zh-HK", "ui.text.newtranslation.label", "新增翻譯"),

        new("en-US", "ui.text.newuserroleshavebeenadded.message", "New User Roless have been added:"),
        new("ja-JP", "ui.text.newuserroleshavebeenadded.message", "ユーザーの役割が追加されました："),
        new("zh-CN", "ui.text.newuserroleshavebeenadded.message", "已新增角色用户："),
        new("zh-HK", "ui.text.newuserroleshavebeenadded.message", "已新增角色用戶："),

        new("en-US", "ui.text.newusershavebeenadded.message", "New users have been added:"),
        new("ja-JP", "ui.text.newusershavebeenadded.message", "ユーザーが追加されました："),
        new("zh-CN", "ui.text.newusershavebeenadded.message", "已新增用户："),
        new("zh-HK", "ui.text.newusershavebeenadded.message", "已新增用戶："),

        new("en-US", "ui.text.nextpage.hint", "Go to the next page"),
        new("ja-JP", "ui.text.nextpage.hint", "次のページへ移動"),
        new("zh-CN", "ui.text.nextpage.hint", "转到下一页"),
        new("zh-HK", "ui.text.nextpage.hint", "轉到下一頁"),

        new("en-US", "ui.text.no.label", "No"),
        new("ja-JP", "ui.text.no.label", "いいえ"),
        new("zh-CN", "ui.text.no.label", "否"),
        new("zh-HK", "ui.text.no.label", "否"),

        new("en-US", "ui.text.no.message", "No."),
        new("ja-JP", "ui.text.no.message", "いいえ。"),
        new("zh-CN", "ui.text.no.message", "第 "),
        new("zh-HK", "ui.text.no.message", "第 "),

        new("en-US", "ui.text.no2.message", "No"),
        new("ja-JP", "ui.text.no2.message", "いいえ"),
        new("zh-CN", "ui.text.no2.message", "否"),
        new("zh-HK", "ui.text.no2.message", "否"),

        new("en-US", "ui.text.nodata.empty", "No data"),
        new("ja-JP", "ui.text.nodata.empty", "データなし"),
        new("zh-CN", "ui.text.nodata.empty", "无数据"),
        new("zh-HK", "ui.text.nodata.empty", "無資料"),

        new("en-US", "ui.text.nodiskdetected.label", "No disk detected"),
        new("ja-JP", "ui.text.nodiskdetected.label", "ディスクが検出されません"),
        new("zh-CN", "ui.text.nodiskdetected.label", "未检测到硬盘"),
        new("zh-HK", "ui.text.nodiskdetected.label", "未檢測到硬盤"),

        new("en-US", "ui.text.nogpudetected.label", "No graphics adapter detected"),
        new("ja-JP", "ui.text.nogpudetected.label", "グラフィックスが検出されません"),
        new("zh-CN", "ui.text.nogpudetected.label", "未检测到显卡"),
        new("zh-HK", "ui.text.nogpudetected.label", "未檢測到顯卡"),

        new("en-US", "ui.text.noimportdirectoryhasbeenselected.message", "No import directory has been selected."),
        new("ja-JP", "ui.text.noimportdirectoryhasbeenselected.message", "インポート先のディレクトリが選択されていません。"),
        new("zh-CN", "ui.text.noimportdirectoryhasbeenselected.message", "尚未选择导入目录。"),
        new("zh-HK", "ui.text.noimportdirectoryhasbeenselected.message", "尚未選擇匯入目錄。"),

        new("en-US", "ui.text.noprinterdetected.label", "No printer detected"),
        new("ja-JP", "ui.text.noprinterdetected.label", "プリンターが検出されません"),
        new("zh-CN", "ui.text.noprinterdetected.label", "未检测到打印机"),
        new("zh-HK", "ui.text.noprinterdetected.label", "未檢測到印表機"),

        new("en-US", "ui.text.notenoughheaderrowbytesactualatleastrequ.message", "Not enough Header row bytes: actual {lineBytes.Length}, at least {HeaderMinLen} required (to {nameof(TaktSourceEcHeader.SourceRelatedDrawing)})."),
        new("ja-JP", "ui.text.notenoughheaderrowbytesactualatleastrequ.message", "ヘッダの行のバイト数が不足しています：実際 {lineBytes.Length}、少なくとも {HeaderMinLen}（{nameof(TaktSourceEcHeader.SourceRelatedDrawing)}まで）が必要です。"),
        new("zh-CN", "ui.text.notenoughheaderrowbytesactualatleastrequ.message", "主表行字节不足：实际 {lineBytes.Length}，至少需要 {HeaderMinLen}（到 {nameof(TaktSourceEcHeader.SourceRelatedDrawing)}）。"),
        new("zh-HK", "ui.text.notenoughheaderrowbytesactualatleastrequ.message", "主表行位元組不足：實際 {lineBytes.Length}，至少需要 {HeaderMinLen}（到 {nameof(TaktSourceEcHeader.SourceRelatedDrawing)}）。"),

        new("en-US", "ui.text.notinitialized.message", "Not initialized"),
        new("ja-JP", "ui.text.notinitialized.message", "初期化されていません"),
        new("zh-CN", "ui.text.notinitialized.message", "不初始化"),
        new("zh-HK", "ui.text.notinitialized.message", "不初始化"),

        new("en-US", "ui.text.nounassignedusers.empty", "There are no users without assigned roles."),
        new("ja-JP", "ui.text.nounassignedusers.empty", "ロールが未割当のユーザーはいません。"),
        new("zh-CN", "ui.text.nounassignedusers.empty", "没有未分配角色的用户。"),
        new("zh-HK", "ui.text.nounassignedusers.empty", "沒有未分配角色的用戶。"),

        new("en-US", "ui.text.n2nounauthorizedcopyingmodificationdistr.message", "2. No unauthorized copying, modification, distribution, reverse engineering or other use is allowed."),
        new("ja-JP", "ui.text.n2nounauthorizedcopyingmodificationdistr.message", "2. 許可なく複製、改変、配布、リバースエンジニアリング、その他の使用を行うことはできません。"),
        new("zh-CN", "ui.text.n2nounauthorizedcopyingmodificationdistr.message", "2. 未经授权不得复制、修改、分发、反向工程或用于其他用途。"),
        new("zh-HK", "ui.text.n2nounauthorizedcopyingmodificationdistr.message", "2. 未經授權不得複製、修改、分發、反向工程或用於其他用途。"),

        new("en-US", "ui.text.numberoflinesrowcountn0.message", "Number of lines: {rowCount:N0}"),
        new("ja-JP", "ui.text.numberoflinesrowcountn0.message", "行数：{rowCount:N0}"),
        new("zh-CN", "ui.text.numberoflinesrowcountn0.message", "行数：{rowCount:N0}"),
        new("zh-HK", "ui.text.numberoflinesrowcountn0.message", "行數：{rowCount:N0}"),

        new("en-US", "ui.text.offline.message", "Offline"),
        new("ja-JP", "ui.text.offline.message", "オフライン"),
        new("zh-CN", "ui.text.offline.message", "离线"),
        new("zh-HK", "ui.text.offline.message", "離線"),

        new("en-US", "ui.text.ok2.message", "OK."),
        new("ja-JP", "ui.text.ok2.message", "わかりました。"),
        new("zh-CN", "ui.text.ok2.message", " 行。"),
        new("zh-HK", "ui.text.ok2.message", " 行。"),

        new("en-US", "ui.text.olddescription.message", "Old description"),
        new("ja-JP", "ui.text.olddescription.message", "旧説明"),
        new("zh-CN", "ui.text.olddescription.message", "旧描述"),
        new("zh-HK", "ui.text.olddescription.message", "舊描述"),

        new("en-US", "ui.text.olddescriptioncontainsspecialcharact.invalid", "Old description contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.olddescriptioncontainsspecialcharact.invalid", "旧説明に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.olddescriptioncontainsspecialcharact.invalid", "旧描述包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.olddescriptioncontainsspecialcharact.invalid", "舊描述包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.oldlocation.message", "Old location"),
        new("ja-JP", "ui.text.oldlocation.message", "旧位置"),
        new("zh-CN", "ui.text.oldlocation.message", "旧位置"),
        new("zh-HK", "ui.text.oldlocation.message", "舊位置"),

        new("en-US", "ui.text.oldlocationcontainsspecialcharacters.invalid", "Old location contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.oldlocationcontainsspecialcharacters.invalid", "旧位置に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.oldlocationcontainsspecialcharacters.invalid", "旧位置包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.oldlocationcontainsspecialcharacters.invalid", "舊位置包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.oldmaterials.message", "Old materials"),
        new("ja-JP", "ui.text.oldmaterials.message", "旧品目"),
        new("zh-CN", "ui.text.oldmaterials.message", "旧物料"),
        new("zh-HK", "ui.text.oldmaterials.message", "舊物料"),

        new("en-US", "ui.text.oldmaterialscontainsspecialcharacter.invalid", "Old materials contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.oldmaterialscontainsspecialcharacter.invalid", "旧品目に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.oldmaterialscontainsspecialcharacter.invalid", "旧物料包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.oldmaterialscontainsspecialcharacter.invalid", "舊物料包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.oldproductname.message", "Old product name"),
        new("ja-JP", "ui.text.oldproductname.message", "旧品名"),
        new("zh-CN", "ui.text.oldproductname.message", "旧品名"),
        new("zh-HK", "ui.text.oldproductname.message", "舊品名"),

        new("en-US", "ui.text.oldproductnamecontainsspecialcharact.invalid", "Old product name contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.oldproductnamecontainsspecialcharact.invalid", "旧品名に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.oldproductnamecontainsspecialcharact.invalid", "旧品名包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.oldproductnamecontainsspecialcharact.invalid", "舊品名包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.oldproductnumber.message", "Old product number"),
        new("ja-JP", "ui.text.oldproductnumber.message", "旧品番"),
        new("zh-CN", "ui.text.oldproductnumber.message", "旧品号"),
        new("zh-HK", "ui.text.oldproductnumber.message", "舊品號"),

        new("en-US", "ui.text.oldproductnumbercontainsspecialchara.invalid", "Old product number contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.oldproductnumbercontainsspecialchara.invalid", "旧品番に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.oldproductnumbercontainsspecialchara.invalid", "旧品号包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.oldproductnumbercontainsspecialchara.invalid", "舊品號包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.oldquantity.message", "Old quantity"),
        new("ja-JP", "ui.text.oldquantity.message", "旧数量"),
        new("zh-CN", "ui.text.oldquantity.message", "旧数量"),
        new("zh-HK", "ui.text.oldquantity.message", "舊數量"),

        new("en-US", "ui.text.onlyconnectivityistestedinitdbisnotexecuted.message", "Only connectivity is tested, InitDb is not executed"),
        new("ja-JP", "ui.text.onlyconnectivityistestedinitdbisnotexecuted.message", "接続性のみをテストし、InitDbは実行されませんでした"),
        new("zh-CN", "ui.text.onlyconnectivityistestedinitdbisnotexecuted.message", "仅测试连通性，未执行 InitDb"),
        new("zh-HK", "ui.text.onlyconnectivityistestedinitdbisnotexecuted.message", "僅測試連通性，未執行 InitDb"),

        new("en-US", "ui.text.n3onlyforbusinessandenvironmentusewithin.message", "3. Only for business and environment use within the authorized scope."),
        new("ja-JP", "ui.text.n3onlyforbusinessandenvironmentusewithin.message", "3. 許可された範囲内でのビジネスおよび環境での使用のみ。"),
        new("zh-CN", "ui.text.n3onlyforbusinessandenvironmentusewithin.message", "3. 仅限授权范围内的业务与环境使用。"),
        new("zh-HK", "ui.text.n3onlyforbusinessandenvironmentusewithin.message", "3. 僅限授權范圍內的業務與環境使用。"),

        new("en-US", "ui.text.onlyorcanbeentered.message", "Only 1 or 0 can be entered."),
        new("ja-JP", "ui.text.onlyorcanbeentered.message", "1または0のみ入力できます。"),
        new("zh-CN", "ui.text.onlyorcanbeentered.message", "只能填写 1 或 0。"),
        new("zh-HK", "ui.text.onlyorcanbeentered.message", "只能填寫 1 或 0。"),

        new("en-US", "ui.text.openandclosenavigation.hint", "Expand or collapse the left navigation"),
        new("ja-JP", "ui.text.openandclosenavigation.hint", "左側ナビゲーションを開閉"),
        new("zh-CN", "ui.text.openandclosenavigation.hint", "展开或收起左侧导航"),
        new("zh-HK", "ui.text.openandclosenavigation.hint", "展開或收起左側導航"),

        new("en-US", "ui.text.operatingstatus.message", "Operating status"),
        new("ja-JP", "ui.text.operatingstatus.message", "操作状態"),
        new("zh-CN", "ui.text.operatingstatus.message", "操作状态"),
        new("zh-HK", "ui.text.operatingstatus.message", "操作狀態"),

        new("en-US", "ui.text.operation.message", "Operation"),
        new("ja-JP", "ui.text.operation.message", "操作"),
        new("zh-CN", "ui.text.operation.message", "操作"),
        new("zh-HK", "ui.text.operation.message", "操作"),

        new("en-US", "ui.text.operationfailed.error", "Operation failed"),
        new("ja-JP", "ui.text.operationfailed.error", "操作が失敗しました"),
        new("zh-CN", "ui.text.operationfailed.error", "操作失败"),
        new("zh-HK", "ui.text.operationfailed.error", "操作失敗"),

        new("en-US", "ui.text.operationtype.message", "Operation type"),
        new("ja-JP", "ui.text.operationtype.message", "操作タイプ"),
        new("zh-CN", "ui.text.operationtype.message", "操作类型"),
        new("zh-HK", "ui.text.operationtype.message", "操作類型"),

        new("en-US", "ui.text.operationtypecontainsspecialcharacte.invalid", "Operation type contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.operationtypecontainsspecialcharacte.invalid", "操作タイプに特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.operationtypecontainsspecialcharacte.invalid", "操作类型包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.operationtypecontainsspecialcharacte.invalid", "操作類型包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.opticaldrive.label", "Optical drive "),
        new("ja-JP", "ui.text.opticaldrive.label", "光学ドライブ "),
        new("zh-CN", "ui.text.opticaldrive.label", "光驱 "),
        new("zh-HK", "ui.text.opticaldrive.label", "光驅 "),

        new("en-US", "ui.text.isselectedintheheaderandrowisselectedint.message", "{order.SourceEcCode} is selected in the Header, and {rows.Count} row is selected in the Line."),
        new("ja-JP", "ui.text.isselectedintheheaderandrowisselectedint.message", "ヘッダで{order.SourceEcCode}が選択され、明細行で{rows.Count}行が選択されています。"),
        new("zh-CN", "ui.text.isselectedintheheaderandrowisselectedint.message", "主表选中 {order.SourceEcCode}，子表 {rows.Count} 行。"),
        new("zh-HK", "ui.text.isselectedintheheaderandrowisselectedint.message", "主表選中 {order.SourceEcCode}，子表 {rows.Count} 行。"),

        new("en-US", "ui.text.orecnmenuimportlistorbtnecnimport.placeholder", "MENU_EcnTXT_IMPORT"),
        new("ja-JP", "ui.text.orecnmenuimportlistorbtnecnimport.placeholder", "MENU_EcnTXT_IMPORT"),
        new("zh-CN", "ui.text.orecnmenuimportlistorbtnecnimport.placeholder", "MENU_EcnTXT_IMPORT"),
        new("zh-HK", "ui.text.orecnmenuimportlistorbtnecnimport.placeholder", "MENU_EcnTXT_IMPORT"),

        new("en-US", "ui.text.orphandata.message", "Orphan data"),
        new("ja-JP", "ui.text.orphandata.message", "孤立したデータ"),
        new("zh-CN", "ui.text.orphandata.message", "孤儿数据"),
        new("zh-HK", "ui.text.orphandata.message", "孤兒資料"),

        new("en-US", "ui.text.outofmemory.message", "Out of memory"),
        new("ja-JP", "ui.text.outofmemory.message", "メモリ不足"),
        new("zh-CN", "ui.text.outofmemory.message", "内存不足"),
        new("zh-HK", "ui.text.outofmemory.message", "記憶體不足"),

        new("en-US", "ui.text.outofmemorydetailsomitted.message", "OutOfMemory: Details omitted"),
        new("ja-JP", "ui.text.outofmemorydetailsomitted.message", "OutOfMemory：詳細は省略しました"),
        new("zh-CN", "ui.text.outofmemorydetailsomitted.message", "OutOfMemory：明细已省略"),
        new("zh-HK", "ui.text.outofmemorydetailsomitted.message", "OutOfMemory：明細已省略"),

        new("en-US", "ui.text.outofmemorywhilereadingfilepathgetfilenamepath.message", "Out of memory while reading file: {Path.GetFileName(path)}"),
        new("ja-JP", "ui.text.outofmemorywhilereadingfilepathgetfilenamepath.message", "ファイル読み取り中にメモリ不足です：{Path.GetFileName(path)}"),
        new("zh-CN", "ui.text.outofmemorywhilereadingfilepathgetfilenamepath.message", "读取文件时内存不足：{Path.GetFileName(path)}"),
        new("zh-HK", "ui.text.outofmemorywhilereadingfilepathgetfilenamepath.message", "讀取檔案時記憶體不足：{Path.GetFileName(path)}"),

        new("en-US", "ui.text.pagenumber.hint", "Enter a page number to jump"),
        new("ja-JP", "ui.text.pagenumber.hint", "移動するページ番号を入力"),
        new("zh-CN", "ui.text.pagenumber.hint", "输入要跳转的页码"),
        new("zh-HK", "ui.text.pagenumber.hint", "輸入要跳轉的頁碼"),

        new("en-US", "ui.text.pagepageindexpagecount.message", "Page {PageIndex} / {PageCount}"),
        new("ja-JP", "ui.text.pagepageindexpagecount.message", "ページ {PageIndex} / {PageCount}"),
        new("zh-CN", "ui.text.pagepageindexpagecount.message", "第 {PageIndex} / {PageCount} 页"),
        new("zh-HK", "ui.text.pagepageindexpagecount.message", "第 {PageIndex} / {PageCount} 頁"),

        new("en-US", "ui.text.pagerprefix.fragment", "Page"),
        new("ja-JP", "ui.text.pagerprefix.fragment", "ページ"),
        new("zh-CN", "ui.text.pagerprefix.fragment", "第"),
        new("zh-HK", "ui.text.pagerprefix.fragment", "第"),

        new("en-US", "ui.text.pagersuffix.fragment", "of {PageCount}"),
        new("ja-JP", "ui.text.pagersuffix.fragment", "/ {PageCount}"),
        new("zh-CN", "ui.text.pagersuffix.fragment", "页，共 {PageCount} 页"),
        new("zh-HK", "ui.text.pagersuffix.fragment", "頁，共 {PageCount} 頁"),

        new("en-US", "ui.text.pagesize.hint", "Choose how many rows to show per page"),
        new("ja-JP", "ui.text.pagesize.hint", "1ページに表示する件数を選択"),
        new("zh-CN", "ui.text.pagesize.hint", "选择每页显示条数"),
        new("zh-HK", "ui.text.pagesize.hint", "選擇每頁顯示條數"),

        new("en-US", "ui.text.pagesizepagesizeitemspage.message", "{PageSize} / page"),
        new("ja-JP", "ui.text.pagesizepagesizeitemspage.message", "{PageSize} 件/ページ"),
        new("zh-CN", "ui.text.pagesizepagesizeitemspage.message", "{PageSize}条/页"),
        new("zh-HK", "ui.text.pagesizepagesizeitemspage.message", "{PageSize}條/頁"),

        new("en-US", "ui.text.pageunit.label", "Page"),
        new("ja-JP", "ui.text.pageunit.label", "ページ"),
        new("zh-CN", "ui.text.pageunit.label", "页"),
        new("zh-HK", "ui.text.pageunit.label", "頁"),

        new("en-US", "ui.text.parentid.label", "Parent Id"),
        new("ja-JP", "ui.text.parentid.label", "親 Id"),
        new("zh-CN", "ui.text.parentid.label", "父 Id"),
        new("zh-HK", "ui.text.parentid.label", "父 Id"),

        new("en-US", "ui.text.parentid.invalid", "Parent menu Id is invalid."),
        new("ja-JP", "ui.text.parentid.invalid", "親メニュー Id が正しくありません。"),
        new("zh-CN", "ui.text.parentid.invalid", "父菜单 Id 不正确。"),
        new("zh-HK", "ui.text.parentid.invalid", "父選單 Id 不正確。"),

        new("en-US", "ui.text.parentpermissioncode.message", "Parent menu code"),
        new("ja-JP", "ui.text.parentpermissioncode.message", "親メニューコード"),
        new("zh-CN", "ui.text.parentpermissioncode.message", "父菜单编码"),
        new("zh-HK", "ui.text.parentpermissioncode.message", "父選單編碼"),

        new("en-US", "ui.text.parentpermissioncodecontainsspecialc.invalid", "Parent menu code contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.parentpermissioncodecontainsspecialc.invalid", "親メニューコードに特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.parentpermissioncodecontainsspecialc.invalid", "父菜单编码包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.parentpermissioncodecontainsspecialc.invalid", "父選單編碼包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.parsingmethod.message", "Parsing method"),
        new("ja-JP", "ui.text.parsingmethod.message", "解析方法"),
        new("zh-CN", "ui.text.parsingmethod.message", "解析方式"),
        new("zh-HK", "ui.text.parsingmethod.message", "解析方式"),

        new("en-US", "ui.text.passworddecryptionciphertextisempty.message", "Password decryption: ciphertext is empty"),
        new("ja-JP", "ui.text.passworddecryptionciphertextisempty.message", "パスワードの復号化：暗号文が空です"),
        new("zh-CN", "ui.text.passworddecryptionciphertextisempty.message", "密码解密：密文为空"),
        new("zh-HK", "ui.text.passworddecryptionciphertextisempty.message", "密碼解密：密文為空"),

        new("en-US", "ui.text.passwordhash.message", "Password hash"),
        new("ja-JP", "ui.text.passwordhash.message", "パスワードハッシュ"),
        new("zh-CN", "ui.text.passwordhash.message", "密码哈希"),
        new("zh-HK", "ui.text.passwordhash.message", "密碼雜湊"),

        new("en-US", "ui.text.passwordinput.title", "Password input"),
        new("ja-JP", "ui.text.passwordinput.title", "パスワード入力"),
        new("zh-CN", "ui.text.passwordinput.title", "密码输入"),
        new("zh-HK", "ui.text.passwordinput.title", "密碼輸入"),
        new("en-US", "ui.text.passwordmanagement.hint", "Update the database password"),
        new("ja-JP", "ui.text.passwordmanagement.hint", "データベースパスワードを更新"),
        new("zh-CN", "ui.text.passwordmanagement.hint", "更新数据库密码"),
        new("zh-HK", "ui.text.passwordmanagement.hint", "更新資料庫密碼"),

        new("en-US", "ui.text.passwordmanagement.menu", "Password management"),
        new("ja-JP", "ui.text.passwordmanagement.menu", "パスワード管理"),
        new("zh-CN", "ui.text.passwordmanagement.menu", "密码管理"),
        new("zh-HK", "ui.text.passwordmanagement.menu", "密碼管理"),

        new("en-US", "ui.text.paused.message", "Paused"),
        new("ja-JP", "ui.text.paused.message", "一時停止"),
        new("zh-CN", "ui.text.paused.message", "暂停"),
        new("zh-HK", "ui.text.paused.message", "暫停"),

        new("en-US", "ui.text.permission.hint", "View system menus and buttons"),
        new("ja-JP", "ui.text.permission.hint", "システムメニューとボタンを表示"),
        new("zh-CN", "ui.text.permission.hint", "查看系统菜单与按钮"),
        new("zh-HK", "ui.text.permission.hint", "查看系統選單與按鈕"),

        new("en-US", "ui.text.permission.title", "Menu"),
        new("ja-JP", "ui.text.permission.title", "メニュー"),
        new("zh-CN", "ui.text.permission.title", "系统菜单"),
        new("zh-HK", "ui.text.permission.title", "系統選單"),

        new("en-US", "ui.text.permission2.message", "License"),
        new("ja-JP", "ui.text.permission2.message", "ライセンス"),
        new("zh-CN", "ui.text.permission2.message", "许可"),
        new("zh-HK", "ui.text.permission2.message", "許可"),

        new("en-US", "ui.text.permissionalreadyexists.message", "System menu already exists:"),
        new("ja-JP", "ui.text.permissionalreadyexists.message", "システムメニューは既に存在します："),
        new("zh-CN", "ui.text.permissionalreadyexists.message", "系统菜单已存在："),
        new("zh-HK", "ui.text.permissionalreadyexists.message", "系統選單已存在："),

        new("en-US", "ui.text.menucode.label", "Menu code"),
        new("ja-JP", "ui.text.menucode.label", "メニューコード"),
        new("zh-CN", "ui.text.menucode.label", "菜单编码"),
        new("zh-HK", "ui.text.menucode.label", "選單編碼"),

        new("en-US", "ui.text.menucode.hint", "Enter the menu code"),
        new("ja-JP", "ui.text.menucode.hint", "メニューコードを入力"),
        new("zh-CN", "ui.text.menucode.hint", "输入菜单编码"),
        new("zh-HK", "ui.text.menucode.hint", "輸入選單編碼"),

        new("en-US", "ui.text.menucode.invalid", "Menu code format is invalid."),
        new("ja-JP", "ui.text.menucode.invalid", "メニューコードの形式が正しくありません。"),
        new("zh-CN", "ui.text.menucode.invalid", "菜单编码格式不正确。"),
        new("zh-HK", "ui.text.menucode.invalid", "選單編碼格式不正確。"),

        new("en-US", "ui.text.menuname.label", "Menu name"),
        new("ja-JP", "ui.text.menuname.label", "メニュー名"),
        new("zh-CN", "ui.text.menuname.label", "菜单名称"),
        new("zh-HK", "ui.text.menuname.label", "選單名稱"),

        new("en-US", "ui.text.menutype.label", "Menu type"),
        new("ja-JP", "ui.text.menutype.label", "メニュータイプ"),
        new("zh-CN", "ui.text.menutype.label", "菜单类型"),
        new("zh-HK", "ui.text.menutype.label", "選單類型"),

        new("en-US", "ui.text.permissionencoding.label", "Permission code"),
        new("ja-JP", "ui.text.permissionencoding.label", "権限コード"),
        new("zh-CN", "ui.text.permissionencoding.label", "权限编码"),
        new("zh-HK", "ui.text.permissionencoding.label", "權限編碼"),

        new("en-US", "ui.text.permissioncode.label", "Permission code"),
        new("ja-JP", "ui.text.permissioncode.label", "権限コード"),
        new("zh-CN", "ui.text.permissioncode.label", "权限编码"),
        new("zh-HK", "ui.text.permissioncode.label", "權限編碼"),

        new("en-US", "ui.text.permissioncodecontainsspecialcharact.invalid", "Permission code contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.permissioncodecontainsspecialcharact.invalid", "権限コードに特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.permissioncodecontainsspecialcharact.invalid", "权限编码包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.permissioncodecontainsspecialcharact.invalid", "權限編碼包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.permissioncodenameandtypecannotbeempty.required", "Permission code, name and type cannot be empty."),
        new("ja-JP", "ui.text.permissioncodenameandtypecannotbeempty.required", "権限コード、名称、タイプは空にできません。"),
        new("zh-CN", "ui.text.permissioncodenameandtypecannotbeempty.required", "权限编码、名称和类型不能为空。"),
        new("zh-HK", "ui.text.permissioncodenameandtypecannotbeempty.required", "權限編碼、名稱和類型不能為空。"),

        new("en-US", "ui.text.permissioncodenametype.placeholder", "Menu code / name / type / permission code"),
        new("ja-JP", "ui.text.permissioncodenametype.placeholder", "メニューコード / 名前 / タイプ / 権限コード"),
        new("zh-CN", "ui.text.permissioncodenametype.placeholder", "菜单编码 / 名称 / 类型 / 权限编码"),
        new("zh-HK", "ui.text.permissioncodenametype.placeholder", "選單編碼 / 名稱 / 類型 / 權限編碼"),

        new("en-US", "ui.text.permissioncodeselected.message", "Permission code selected:"),
        new("ja-JP", "ui.text.permissioncodeselected.message", "選択済みの権限コード："),
        new("zh-CN", "ui.text.permissioncodeselected.message", "已选用权限编码："),
        new("zh-HK", "ui.text.permissioncodeselected.message", "已選用權限編碼："),

        new("en-US", "ui.text.permissiondoesnotexist.message", "System menu does not exist."),
        new("ja-JP", "ui.text.permissiondoesnotexist.message", "システムメニューが存在しません。"),
        new("zh-CN", "ui.text.permissiondoesnotexist.message", "系统菜单不存在。"),
        new("zh-HK", "ui.text.permissiondoesnotexist.message", "系統選單不存在。"),

        new("en-US", "ui.text.permissioninformationtable.message", "System menu table"),
        new("ja-JP", "ui.text.permissioninformationtable.message", "システムメニュー表"),
        new("zh-CN", "ui.text.permissioninformationtable.message", "系统菜单表"),
        new("zh-HK", "ui.text.permissioninformationtable.message", "系統選單表"),

        new("en-US", "ui.text.permissionmanagement.hint", "Open identity and permission management"),
        new("ja-JP", "ui.text.permissionmanagement.hint", "ユーザー認証と権限管理を開く"),
        new("zh-CN", "ui.text.permissionmanagement.hint", "打开身份认证与权限管理"),
        new("zh-HK", "ui.text.permissionmanagement.hint", "開啟身份認證與權限管理"),

        new("en-US", "ui.text.permissionmanagement.menu", "Identity"),
        new("ja-JP", "ui.text.permissionmanagement.menu", "ユーザー認証"),
        new("zh-CN", "ui.text.permissionmanagement.menu", "身份认证"),
        new("zh-HK", "ui.text.permissionmanagement.menu", "身份認證"),

        new("en-US", "ui.text.permissionname.message", "Menu name"),
        new("ja-JP", "ui.text.permissionname.message", "メニュー名"),
        new("zh-CN", "ui.text.permissionname.message", "菜单名称"),
        new("zh-HK", "ui.text.permissionname.message", "選單名稱"),

        new("en-US", "ui.text.permissionnameandtypecannotbeempty.required", "Menu name and type cannot be empty."),
        new("ja-JP", "ui.text.permissionnameandtypecannotbeempty.required", "メニュー名とタイプは空にできません。"),
        new("zh-CN", "ui.text.permissionnameandtypecannotbeempty.required", "菜单名称和类型不能为空。"),
        new("zh-HK", "ui.text.permissionnameandtypecannotbeempty.required", "選單名稱和類型不能為空。"),

        new("en-US", "ui.text.permissionnamecontainsspecialcharact.invalid", "Menu name contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.permissionnamecontainsspecialcharact.invalid", "メニュー名に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.permissionnamecontainsspecialcharact.invalid", "菜单名称包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.permissionnamecontainsspecialcharact.invalid", "選單名稱包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.permissionquery.message", "Query system menus"),
        new("ja-JP", "ui.text.permissionquery.message", "システムメニューの照会"),
        new("zh-CN", "ui.text.permissionquery.message", "系统菜单查询"),
        new("zh-HK", "ui.text.permissionquery.message", "系統選單查詢"),

        new("en-US", "ui.text.permshavebeenadded.message", "System menus have been added:"),
        new("ja-JP", "ui.text.permshavebeenadded.message", "システムメニューが追加されました："),
        new("zh-CN", "ui.text.permshavebeenadded.message", "已新增系统菜单："),
        new("zh-HK", "ui.text.permshavebeenadded.message", "已新增系統選單："),

        new("en-US", "ui.text.permshavebeenrefreshed.message", "System menus have been refreshed"),
        new("ja-JP", "ui.text.permshavebeenrefreshed.message", "システムメニューが更新されました"),
        new("zh-CN", "ui.text.permshavebeenrefreshed.message", "系统菜单已刷新"),
        new("zh-HK", "ui.text.permshavebeenrefreshed.message", "系統選單已重新整理"),

        new("en-US", "ui.text.permsloaded.success", "System menus loaded"),
        new("ja-JP", "ui.text.permsloaded.success", "システムメニューの読み込みが完了しました"),
        new("zh-CN", "ui.text.permsloaded.success", "系统菜单加载完成"),
        new("zh-HK", "ui.text.permsloaded.success", "系統選單載入完成"),
        new("en-US", "ui.text.permsrefresh.message", "Refresh system menus"),
        new("ja-JP", "ui.text.permsrefresh.message", "システムメニューの更新"),
        new("zh-CN", "ui.text.permsrefresh.message", "系统菜单刷新"),
        new("zh-HK", "ui.text.permsrefresh.message", "系統選單重新整理"),

        new("en-US", "ui.text.permsremoved.message", "System menus removed:"),
        new("ja-JP", "ui.text.permsremoved.message", "システムメニューが削除されました："),
        new("zh-CN", "ui.text.permsremoved.message", "已删除系统菜单："),
        new("zh-HK", "ui.text.permsremoved.message", "已刪除系統選單："),

        new("en-US", "ui.text.permissiontype.message", "Menu type"),
        new("ja-JP", "ui.text.permissiontype.message", "メニュータイプ"),
        new("zh-CN", "ui.text.permissiontype.message", "菜单类型"),
        new("zh-HK", "ui.text.permissiontype.message", "選單類型"),

        new("en-US", "ui.text.permissiontypecontainsspecialcharact.invalid", "Menu type contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.permissiontypecontainsspecialcharact.invalid", "メニュータイプに特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.permissiontypecontainsspecialcharact.invalid", "菜单类型包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.permissiontypecontainsspecialcharact.invalid", "選單類型包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.permissiontypemustbeallmenuorbutton.message", "Menu type must be All, Menu, or Button."),
        new("ja-JP", "ui.text.permissiontypemustbeallmenuorbutton.message", "メニュータイプは、すべて、メニュー、またはボタンのいずれかでなければなりません。"),
        new("zh-CN", "ui.text.permissiontypemustbeallmenuorbutton.message", "菜单类型必须是全部、菜单或按钮。"),
        new("zh-HK", "ui.text.permissiontypemustbeallmenuorbutton.message", "選單類型必須是全部、選單或按鈕。"),

        new("en-US", "ui.text.permname.invalid", "Menu name format is invalid."),
        new("ja-JP", "ui.text.permname.invalid", "メニュー名の形式が正しくありません。"),
        new("zh-CN", "ui.text.permname.invalid", "菜单名称格式不正确。"),
        new("zh-HK", "ui.text.permname.invalid", "選單名稱格式不正確。"),

        new("en-US", "ui.text.permrecords.fragment", " system menu records."),
        new("ja-JP", "ui.text.permrecords.fragment", " 件のシステムメニュー。"),
        new("zh-CN", "ui.text.permrecords.fragment", " 条系统菜单。"),
        new("zh-HK", "ui.text.permrecords.fragment", " 條系統選單。"),

        new("en-US", "ui.text.permrecordsirreversible.fragment", " system menu records? They cannot be recovered after deletion."),
        new("ja-JP", "ui.text.permrecordsirreversible.fragment", " 件のシステムメニューを削除しますか？削除後は復元できません。"),
        new("zh-CN", "ui.text.permrecordsirreversible.fragment", " 条系统菜单？删除后不可恢复。"),
        new("zh-HK", "ui.text.permrecordsirreversible.fragment", " 條系統選單？刪除後不可恢復。"),

        new("en-US", "ui.text.perpage.message", "Per page"),
        new("ja-JP", "ui.text.perpage.message", "1ページあたり"),
        new("zh-CN", "ui.text.perpage.message", "每页"),
        new("zh-HK", "ui.text.perpage.message", "每頁"),

        new("en-US", "ui.text.physicaldisk.label", "Physical disk "),
        new("ja-JP", "ui.text.physicaldisk.label", "物理ディスク "),
        new("zh-CN", "ui.text.physicaldisk.label", "物理磁盘 "),
        new("zh-HK", "ui.text.physicaldisk.label", "物理磁碟 "),

        new("en-US", "ui.text.pleaseenter.placeholder", "Enter {Name}"),
        new("ja-JP", "ui.text.pleaseenter.placeholder", "{Name}を入力してください"),
        new("zh-CN", "ui.text.pleaseenter.placeholder", "请输入{Name}"),
        new("zh-HK", "ui.text.pleaseenter.placeholder", "請輸入{Name}"),

        new("en-US", "ui.text.pleaseenterausername.required", "Please enter a user code."),
        new("ja-JP", "ui.text.pleaseenterausername.required", "ユーザーコードを入力してください。"),
        new("zh-CN", "ui.text.pleaseenterausername.required", "请输入用户编码。"),
        new("zh-HK", "ui.text.pleaseenterausername.required", "請輸入用戶編碼。"),
        new("en-US", "ui.text.pleaseenterkeywordquery.message", "Please enter a keyword to query"),
        new("ja-JP", "ui.text.pleaseenterkeywordquery.message", "キーワードを入力して検索してください"),
        new("zh-CN", "ui.text.pleaseenterkeywordquery.message", "请输入关键字查询"),
        new("zh-HK", "ui.text.pleaseenterkeywordquery.message", "請輸入關鍵字查詢"),

        new("en-US", "ui.text.pleaseenterthekeyword.message", "Please enter the keyword ("),
        new("ja-JP", "ui.text.pleaseenterthekeyword.message", "キーワードを入力してください（"),
        new("zh-CN", "ui.text.pleaseenterthekeyword.message", "请输入关键字（"),
        new("zh-HK", "ui.text.pleaseenterthekeyword.message", "請輸入關鍵字（"),

        new("en-US", "ui.text.pleaseenteruser.placeholder", "Please enter a user code"),
        new("ja-JP", "ui.text.pleaseenteruser.placeholder", "ユーザーコードを入力してください"),
        new("zh-CN", "ui.text.pleaseenteruser.placeholder", "请输入用户编码"),
        new("zh-HK", "ui.text.pleaseenteruser.placeholder", "請輸入用戶編碼"),

        new("en-US", "ui.text.pleasefillinthedatabase.required", "Please fill in the database."),
        new("ja-JP", "ui.text.pleasefillinthedatabase.required", "データベースを入力してください。"),
        new("zh-CN", "ui.text.pleasefillinthedatabase.required", "请填写数据库。"),
        new("zh-HK", "ui.text.pleasefillinthedatabase.required", "請填寫資料庫。"),

        new("en-US", "ui.text.pleasefillintheserver.required", "Please fill in the server."),
        new("ja-JP", "ui.text.pleasefillintheserver.required", "サーバーを入力してください。"),
        new("zh-CN", "ui.text.pleasefillintheserver.required", "请填写服务器。"),
        new("zh-HK", "ui.text.pleasefillintheserver.required", "請填寫伺服器。"),

        new("en-US", "ui.text.pleasefillintheuser.required", "Please fill in the database user."),
        new("ja-JP", "ui.text.pleasefillintheuser.required", "データベースユーザーを入力してください。"),
        new("zh-CN", "ui.text.pleasefillintheuser.required", "请填写数据库用户。"),
        new("zh-HK", "ui.text.pleasefillintheuser.required", "請填寫資料庫用戶。"),

        new("en-US", "ui.text.pleaseimportsuccessfullybeforesynchronizing.success", "Please import successfully before synchronizing."),
        new("ja-JP", "ui.text.pleaseimportsuccessfullybeforesynchronizing.success", "インポートが成功してから同期してください。"),
        new("zh-CN", "ui.text.pleaseimportsuccessfullybeforesynchronizing.success", "请先成功导入后再同步。"),
        new("zh-HK", "ui.text.pleaseimportsuccessfullybeforesynchronizing.success", "請先成功匯入後再同步。"),

        new("en-US", "ui.text.pleasepreviewsuccessfullybeforeproceeding.success", "Please preview successfully before proceeding."),
        new("ja-JP", "ui.text.pleasepreviewsuccessfullybeforeproceeding.success", "先にプレビューを完了してから操作してください。"),
        new("zh-CN", "ui.text.pleasepreviewsuccessfullybeforeproceeding.success", "请先成功预览后再操作。"),
        new("zh-HK", "ui.text.pleasepreviewsuccessfullybeforeproceeding.success", "請先成功預覽後再操作。"),

        new("en-US", "ui.text.pleasequerythedatafirstandthenexportit.message", "Please query the data first and then export it."),
        new("ja-JP", "ui.text.pleasequerythedatafirstandthenexportit.message", "データをエクスポートする前に、まずデータを検索してください。"),
        new("zh-CN", "ui.text.pleasequerythedatafirstandthenexportit.message", "请先查询出数据再导出。"),
        new("zh-HK", "ui.text.pleasequerythedatafirstandthenexportit.message", "請先查詢出資料再匯出。"),

        new("en-US", "ui.text.pleaseselect.placeholder", "Select {Name}"),
        new("ja-JP", "ui.text.pleaseselect.placeholder", "{Name}を選択してください"),
        new("zh-CN", "ui.text.pleaseselect.placeholder", "请选择{Name}"),
        new("zh-HK", "ui.text.pleaseselect.placeholder", "請選擇{Name}"),

        new("en-US", "ui.text.pleaseselectanimportdirectory.required", "Please select an import directory."),
        new("ja-JP", "ui.text.pleaseselectanimportdirectory.required", "インポートするディレクトリを選択してください。"),
        new("zh-CN", "ui.text.pleaseselectanimportdirectory.required", "请选择导入目录。"),
        new("zh-HK", "ui.text.pleaseselectanimportdirectory.required", "請選擇匯入目錄。"),

        new("en-US", "ui.text.pleaseselecttheexportscope.required", "Please select the export scope."),
        new("ja-JP", "ui.text.pleaseselecttheexportscope.required", "エクスポート範囲を選択してください。"),
        new("zh-CN", "ui.text.pleaseselecttheexportscope.required", "请选择导出范围。"),
        new("zh-HK", "ui.text.pleaseselecttheexportscope.required", "請選擇匯出范圍。"),

        new("en-US", "ui.text.pleaseselectthepermsyouwanttodeletefirst.message", "Please select the system menus you want to delete first."),
        new("ja-JP", "ui.text.pleaseselectthepermsyouwanttodeletefirst.message", "まず、削除するシステムメニューを選択してください。"),
        new("zh-CN", "ui.text.pleaseselectthepermsyouwanttodeletefirst.message", "请先选择要删除的系统菜单。"),
        new("zh-HK", "ui.text.pleaseselectthepermsyouwanttodeletefirst.message", "請先選擇要刪除的系統選單。"),

        new("en-US", "ui.text.pleaseselectthepermsyouwanttoeditfirst.message", "Please select the system menus you want to edit first."),
        new("ja-JP", "ui.text.pleaseselectthepermsyouwanttoeditfirst.message", "まず、編集するシステムメニューを選択してください。"),
        new("zh-CN", "ui.text.pleaseselectthepermsyouwanttoeditfirst.message", "请先选择要编辑的系统菜单。"),
        new("zh-HK", "ui.text.pleaseselectthepermsyouwanttoeditfirst.message", "請先選擇要編輯的系統選單。"),

        new("en-US", "ui.text.pleaseselecttherolemenusyouwanttodeletef.message", "Please select the Role Menuss you want to delete first."),
        new("ja-JP", "ui.text.pleaseselecttherolemenusyouwanttodeletef.message", "まず、削除するロールメニューを選択してください。"),
        new("zh-CN", "ui.text.pleaseselecttherolemenusyouwanttodeletef.message", "请先选择要删除的角色菜单。"),
        new("zh-HK", "ui.text.pleaseselecttherolemenusyouwanttodeletef.message", "請先選擇要刪除的角色選單。"),

        new("en-US", "ui.text.pleaseselecttherolepermsyouwanttoeditfirst.message", "Please select the Role Menuss you want to edit first."),
        new("ja-JP", "ui.text.pleaseselecttherolepermsyouwanttoeditfirst.message", "まず、編集するロールメニューを選択してください。"),
        new("zh-CN", "ui.text.pleaseselecttherolepermsyouwanttoeditfirst.message", "请先选择要编辑的角色菜单。"),
        new("zh-HK", "ui.text.pleaseselecttherolepermsyouwanttoeditfirst.message", "請先選擇要編輯的角色選單。"),

        new("en-US", "ui.text.pleaseselecttheroleyouwanttodeletefirst.message", "Please select the role you want to delete first."),
        new("ja-JP", "ui.text.pleaseselecttheroleyouwanttodeletefirst.message", "まず、削除するロールを選択してください。"),
        new("zh-CN", "ui.text.pleaseselecttheroleyouwanttodeletefirst.message", "请先选择要删除的角色。"),
        new("zh-HK", "ui.text.pleaseselecttheroleyouwanttodeletefirst.message", "請先選擇要刪除的角色。"),

        new("en-US", "ui.text.pleaseselecttheroleyouwanttoeditfirst.message", "Please select the role you want to edit first."),
        new("ja-JP", "ui.text.pleaseselecttheroleyouwanttoeditfirst.message", "まず、編集するロールを選択してください。"),
        new("zh-CN", "ui.text.pleaseselecttheroleyouwanttoeditfirst.message", "请先选择要编辑的角色。"),
        new("zh-HK", "ui.text.pleaseselecttheroleyouwanttoeditfirst.message", "請先選擇要編輯的角色。"),

        new("en-US", "ui.text.pleaseselecttheuserroletodeletefirst.message", "Please select the User Roles to delete first."),
        new("ja-JP", "ui.text.pleaseselecttheuserroletodeletefirst.message", "まず、削除するユーザーの役割を選択してください。"),
        new("zh-CN", "ui.text.pleaseselecttheuserroletodeletefirst.message", "请先选择要删除的角色用户。"),
        new("zh-HK", "ui.text.pleaseselecttheuserroletodeletefirst.message", "請先選擇要刪除的角色用戶。"),

        new("en-US", "ui.text.pleaseselecttheuserroleyouwanttoeditfirst.message", "Please select the User Roles you want to edit first."),
        new("ja-JP", "ui.text.pleaseselecttheuserroleyouwanttoeditfirst.message", "まず、編集するユーザーの役割を選択してください。"),
        new("zh-CN", "ui.text.pleaseselecttheuserroleyouwanttoeditfirst.message", "请先选择要编辑的角色用户。"),
        new("zh-HK", "ui.text.pleaseselecttheuserroleyouwanttoeditfirst.message", "請先選擇要編輯的角色用戶。"),

        new("en-US", "ui.text.pleaseselecttheusertodeletefirst.message", "Please select the user to delete first."),
        new("ja-JP", "ui.text.pleaseselecttheusertodeletefirst.message", "まず、削除するユーザーを選択してください。"),
        new("zh-CN", "ui.text.pleaseselecttheusertodeletefirst.message", "请先选择要删除的用户。"),
        new("zh-HK", "ui.text.pleaseselecttheusertodeletefirst.message", "請先選擇要刪除的用戶。"),

        new("en-US", "ui.text.pleaseselecttheusertoeditfirst.message", "Please select the user to edit first."),
        new("ja-JP", "ui.text.pleaseselecttheusertoeditfirst.message", "まず、編集するユーザーを選択してください。"),
        new("zh-CN", "ui.text.pleaseselecttheusertoeditfirst.message", "请先选择要编辑的用户。"),
        new("zh-HK", "ui.text.pleaseselecttheusertoeditfirst.message", "請先選擇要編輯的用戶。"),

        new("en-US", "ui.text.pleaseselectwhatyouwanttodeletefirst.status", "Please select what you want to delete firstTranslation。"),
        new("ja-JP", "ui.text.pleaseselectwhatyouwanttodeletefirst.status", "削除する翻訳を先に選択してください。"),
        new("zh-CN", "ui.text.pleaseselectwhatyouwanttodeletefirst.status", "请先选择要删除的翻译。"),
        new("zh-HK", "ui.text.pleaseselectwhatyouwanttodeletefirst.status", "請先選擇要刪除的翻譯。"),

        new("en-US", "ui.text.pleaseselectwhatyouwanttodeletefirst2.status", "Please select what you want to delete firstCulture。"),
        new("ja-JP", "ui.text.pleaseselectwhatyouwanttodeletefirst2.status", "削除する言語を先に選択してください。"),
        new("zh-CN", "ui.text.pleaseselectwhatyouwanttodeletefirst2.status", "请先选择要删除的语言。"),
        new("zh-HK", "ui.text.pleaseselectwhatyouwanttodeletefirst2.status", "請先選擇要刪除的語言。"),

        new("en-US", "ui.text.popupwindowfailsafterresourcesareexhausted.error", "Pop-up window fails after resources are exhausted"),
        new("ja-JP", "ui.text.popupwindowfailsafterresourcesareexhausted.error", "リソースが枯渇した後、ポップアップに失敗しました"),
        new("zh-CN", "ui.text.popupwindowfailsafterresourcesareexhausted.error", "资源耗尽后弹窗失败"),
        new("zh-HK", "ui.text.popupwindowfailsafterresourcesareexhausted.error", "資源耗盡後彈窗失敗"),

        new("en-US", "ui.text.port.label", "Port"),
        new("ja-JP", "ui.text.port.label", "ポート"),
        new("zh-CN", "ui.text.port.label", "端口"),
        new("zh-HK", "ui.text.port.label", "端口"),

        new("en-US", "ui.text.postgresql.label", "PostgreSQL"),
        new("ja-JP", "ui.text.postgresql.label", "PostgreSQL"),
        new("zh-CN", "ui.text.postgresql.label", "PostgreSQL"),
        new("zh-HK", "ui.text.postgresql.label", "PostgreSQL"),
        new("en-US", "ui.text.pp10.invalid", "PP number cannot exceed 10 characters"),
        new("ja-JP", "ui.text.pp10.invalid", "PP番号は10文字を超えることはできません"),
        new("zh-CN", "ui.text.pp10.invalid", "PP番号长度不能超过10个字符"),
        new("zh-HK", "ui.text.pp10.invalid", "PP番號長度不能超過10個字元"),

        new("en-US", "ui.text.ppnumber.message", "PP number"),
        new("ja-JP", "ui.text.ppnumber.message", "PP番号"),
        new("zh-CN", "ui.text.ppnumber.message", "PP番号"),
        new("zh-HK", "ui.text.ppnumber.message", "PP番號"),

        new("en-US", "ui.text.ppnumbercontainsspecialcharactersple.invalid", "PP number contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.ppnumbercontainsspecialcharactersple.invalid", "PP番号に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.ppnumbercontainsspecialcharactersple.invalid", "PP番号包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.ppnumbercontainsspecialcharactersple.invalid", "PP番號包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.presstab.message", "Press tab"),
        new("ja-JP", "ui.text.presstab.message", "タブを押します"),
        new("zh-CN", "ui.text.presstab.message", "按制表符"),
        new("zh-HK", "ui.text.presstab.message", "按制表符"),

        new("en-US", "ui.text.preview.message", "Preview"),
        new("ja-JP", "ui.text.preview.message", "プレビュー"),
        new("zh-CN", "ui.text.preview.message", "预览"),
        new("zh-HK", "ui.text.preview.message", "預覽"),

        new("en-US", "ui.text.previewcompleted.success", "Preview completed"),
        new("ja-JP", "ui.text.previewcompleted.success", "プレビューが完了しました"),
        new("zh-CN", "ui.text.previewcompleted.success", "预览完成"),
        new("zh-HK", "ui.text.previewcompleted.success", "預覽完成"),

        new("en-US", "ui.text.previewdownload.message", "Preview download"),
        new("ja-JP", "ui.text.previewdownload.message", "プレビューのダウンロード"),
        new("zh-CN", "ui.text.previewdownload.message", "预览下载"),
        new("zh-HK", "ui.text.previewdownload.message", "預覽下載"),

        new("en-US", "ui.text.previewfailed.error", "Preview failed"),
        new("ja-JP", "ui.text.previewfailed.error", "プレビューに失敗しました"),
        new("zh-CN", "ui.text.previewfailed.error", "预览失败"),
        new("zh-HK", "ui.text.previewfailed.error", "預覽失敗"),

        new("en-US", "ui.text.previewfailedtocomplete.success", "Preview failed to complete"),
        new("ja-JP", "ui.text.previewfailedtocomplete.success", "プレビューを完了できませんでした"),
        new("zh-CN", "ui.text.previewfailedtocomplete.success", "预览未能完成"),
        new("zh-HK", "ui.text.previewfailedtocomplete.success", "預覽未能完成"),

        new("en-US", "ui.text.previewing.status", "Previewing..."),
        new("ja-JP", "ui.text.previewing.status", "プレビュー中..."),
        new("zh-CN", "ui.text.previewing.status", "正在预览..."),
        new("zh-HK", "ui.text.previewing.status", "正在預覽..."),

        new("en-US", "ui.text.previewinterfacesample.message", "Preview (interface sample {Lines.Count:N0}/{_previewLineTotal:N0})"),
        new("ja-JP", "ui.text.previewinterfacesample.message", "プレビュー（画面サンプル {Lines.Count:N0}/{_previewLineTotal:N0}）"),
        new("zh-CN", "ui.text.previewinterfacesample.message", "预览（界面样本 {Lines.Count:N0}/{_previewLineTotal:N0}）"),
        new("zh-HK", "ui.text.previewinterfacesample.message", "預覽（界面樣本 {Lines.Count:N0}/{_previewLineTotal:N0}）"),

        new("en-US", "ui.text.previewresults.message", "Preview results"),
        new("ja-JP", "ui.text.previewresults.message", "プレビュー結果"),
        new("zh-CN", "ui.text.previewresults.message", "预览结果"),
        new("zh-HK", "ui.text.previewresults.message", "預覽結果"),

        new("en-US", "ui.text.previewsuccessful.success", "Preview successful"),
        new("ja-JP", "ui.text.previewsuccessful.success", "プレビューに成功しました"),
        new("zh-CN", "ui.text.previewsuccessful.success", "预览成功"),
        new("zh-HK", "ui.text.previewsuccessful.success", "預覽成功"),

        new("en-US", "ui.text.previouspage.hint", "Go to the previous page"),
        new("ja-JP", "ui.text.previouspage.hint", "前のページへ移動"),
        new("zh-CN", "ui.text.previouspage.hint", "转到上一页"),
        new("zh-HK", "ui.text.previouspage.hint", "轉到上一頁"),

        new("en-US", "ui.text.primarykeyguid.message", "Primary key GUID"),
        new("ja-JP", "ui.text.primarykeyguid.message", "主キーGUID"),
        new("zh-CN", "ui.text.primarykeyguid.message", "主键 GUID"),
        new("zh-HK", "ui.text.primarykeyguid.message", "主鍵 GUID"),

        new("en-US", "ui.text.primarykeyguid.label", "Primary key GUID"),
        new("ja-JP", "ui.text.primarykeyguid.label", "主キーGUID"),
        new("zh-CN", "ui.text.primarykeyguid.label", "主键 GUID"),
        new("zh-HK", "ui.text.primarykeyguid.label", "主鍵 GUID"),

        new("en-US", "ui.text.primarykeyid.label", "Primary key ID"),
        new("ja-JP", "ui.text.primarykeyid.label", "主キーID"),
        new("zh-CN", "ui.text.primarykeyid.label", "主键 Id"),
        new("zh-HK", "ui.text.primarykeyid.label", "主鍵 Id"),

        new("en-US", "ui.text.primarykeyid.message", "Primary key ID"),
        new("ja-JP", "ui.text.primarykeyid.message", "主キーID"),
        new("zh-CN", "ui.text.primarykeyid.message", "主键 Id"),
        new("zh-HK", "ui.text.primarykeyid.message", "主鍵 Id"),

        new("en-US", "ui.text.printerinfo.label", "Printer information"),
        new("ja-JP", "ui.text.printerinfo.label", "プリンター情報"),
        new("zh-CN", "ui.text.printerinfo.label", "打印机信息"),
        new("zh-HK", "ui.text.printerinfo.label", "印表機資訊"),

        new("en-US", "ui.text.printing.status", "Printing"),
        new("ja-JP", "ui.text.printing.status", "印刷中"),
        new("zh-CN", "ui.text.printing.status", "正在打印"),
        new("zh-HK", "ui.text.printing.status", "正在列印"),

        new("en-US", "ui.text.process.message", "Process"),
        new("ja-JP", "ui.text.process.message", "プロセス"),
        new("zh-CN", "ui.text.process.message", "处理"),
        new("zh-HK", "ui.text.process.message", "處理"),

        new("en-US", "ui.text.processing.status", "Processing"),
        new("ja-JP", "ui.text.processing.status", "処理中"),
        new("zh-CN", "ui.text.processing.status", "正在处理"),
        new("zh-HK", "ui.text.processing.status", "正在處理"),

        new("en-US", "ui.text.product.message", "Product"),
        new("ja-JP", "ui.text.product.message", "製品"),
        new("zh-CN", "ui.text.product.message", "产品"),
        new("zh-HK", "ui.text.product.message", "產品"),

        new("en-US", "ui.text.products.message", "Products:"),
        new("ja-JP", "ui.text.products.message", "製品:"),
        new("zh-CN", "ui.text.products.message", "产品："),
        new("zh-HK", "ui.text.products.message", "產品："),

        new("en-US", "ui.text.programpath.message", "Program path"),
        new("ja-JP", "ui.text.programpath.message", "プログラムパス"),
        new("zh-CN", "ui.text.programpath.message", "程序路径"),
        new("zh-HK", "ui.text.programpath.message", "程式路徑"),

        new("en-US", "ui.text.progressstatus.message", "Progress status"),
        new("ja-JP", "ui.text.progressstatus.message", "進行状況"),
        new("zh-CN", "ui.text.progressstatus.message", "进行状况"),
        new("zh-HK", "ui.text.progressstatus.message", "進行狀況"),

        new("en-US", "ui.text.progressstatuscontainsspecialcharact.invalid", "Progress status contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.progressstatuscontainsspecialcharact.invalid", "進行状況に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.progressstatuscontainsspecialcharact.invalid", "进行状况包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.progressstatuscontainsspecialcharact.invalid", "進行狀況包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.proprietarysoftwareunauthorizedcopyingmo.message", "Proprietary software. Unauthorized copying, modification, distribution or other use is prohibited."),
        new("ja-JP", "ui.text.proprietarysoftwareunauthorizedcopyingmo.message", "専用ソフトウェア。許可なく複製、改変、配布、またはその他の目的で使用することはできません。"),
        new("zh-CN", "ui.text.proprietarysoftwareunauthorizedcopyingmo.message", "专有软件。未经授权不得复制、修改、分发或用于其他用途。"),
        new("zh-HK", "ui.text.proprietarysoftwareunauthorizedcopyingmo.message", "專有軟件。未經授權不得複製、修改、分發或用於其他用途。"),

        new("en-US", "ui.text.query.fragment", ") to query"),
        new("ja-JP", "ui.text.query.fragment", "）で検索"),
        new("zh-CN", "ui.text.query.fragment", "）查询"),
        new("zh-HK", "ui.text.query.fragment", "）查詢"),

        new("en-US", "ui.text.query2.hint", "Query with the current conditions"),
        new("ja-JP", "ui.text.query2.hint", "現在の条件で検索"),
        new("zh-CN", "ui.text.query2.hint", "按当前条件查询"),
        new("zh-HK", "ui.text.query2.hint", "按目前條件查詢"),

        new("en-US", "ui.text.query2.label", "Query"),
        new("ja-JP", "ui.text.query2.label", "検索"),
        new("zh-CN", "ui.text.query2.label", "查询"),
        new("zh-HK", "ui.text.query2.label", "查詢"),

        new("en-US", "ui.text.querycompleted.success", "Query completed"),
        new("ja-JP", "ui.text.querycompleted.success", "クエリが完了しました"),
        new("zh-CN", "ui.text.querycompleted.success", "查询完成"),
        new("zh-HK", "ui.text.querycompleted.success", "查詢完成"),

        new("en-US", "ui.text.querycompletedrowsinmaintable.success", "Query completed: 0 rows in Header."),
        new("ja-JP", "ui.text.querycompletedrowsinmaintable.success", "クエリが完了しました: ヘッダに 0 行があります。"),
        new("zh-CN", "ui.text.querycompletedrowsinmaintable.success", "查询完成：主表 0 行。"),
        new("zh-HK", "ui.text.querycompletedrowsinmaintable.success", "查詢完成：主表 0 行。"),

        new("en-US", "ui.text.queryfailed.error", "Query failed"),
        new("ja-JP", "ui.text.queryfailed.error", "クエリが失敗しました"),
        new("zh-CN", "ui.text.queryfailed.error", "查询失败"),
        new("zh-HK", "ui.text.queryfailed.error", "查詢失敗"),

        new("en-US", "ui.text.queryfailed2.error", "Query failed:"),
        new("ja-JP", "ui.text.queryfailed2.error", "クエリが失敗しました:"),
        new("zh-CN", "ui.text.queryfailed2.error", "查询失败："),
        new("zh-HK", "ui.text.queryfailed2.error", "查詢失敗："),

        new("en-US", "ui.text.querying.status", "Querying"),
        new("ja-JP", "ui.text.querying.status", "照会中"),
        new("zh-CN", "ui.text.querying.status", "正在查询"),
        new("zh-HK", "ui.text.querying.status", "正在查詢"),

        new("en-US", "ui.text.queryinglogs.status", "Querying logs。"),
        new("ja-JP", "ui.text.queryinglogs.status", "システムログを検索しています。"),
        new("zh-CN", "ui.text.queryinglogs.status", "正在查询系统日志。"),
        new("zh-HK", "ui.text.queryinglogs.status", "正在查詢系統日誌。"),

        new("en-US", "ui.text.queryingsystemlog.status", "Querying logs"),
        new("ja-JP", "ui.text.queryingsystemlog.status", "システムログを照会中"),
        new("zh-CN", "ui.text.queryingsystemlog.status", "正在查询系统日志"),
        new("zh-HK", "ui.text.queryingsystemlog.status", "正在查詢系統日誌"),

        new("en-US", "ui.text.queryingthedevicenumber.status", "Querying engineering change number:"),
        new("ja-JP", "ui.text.queryingthedevicenumber.status", "設計変更番号を照会中："),
        new("zh-CN", "ui.text.queryingthedevicenumber.status", "正在查询设变号："),
        new("zh-HK", "ui.text.queryingthedevicenumber.status", "正在查詢設變號："),

        new("en-US", "ui.text.querysystemlog.message", "Query logs"),
        new("ja-JP", "ui.text.querysystemlog.message", "ログを照会"),
        new("zh-CN", "ui.text.querysystemlog.message", "查询系统日志"),
        new("zh-HK", "ui.text.querysystemlog.message", "查詢系統日誌"),

        new("en-US", "ui.text.readandpreview.hint", "Read TXT files in the folder and preview them"),
        new("ja-JP", "ui.text.readandpreview.hint", "フォルダー内のTXTを読み込んでプレビュー"),
        new("zh-CN", "ui.text.readandpreview.hint", "读取目录中的 TXT 并预览"),
        new("zh-HK", "ui.text.readandpreview.hint", "讀取目錄中的 TXT 並預覽"),

        new("en-US", "ui.text.readandpreview.label", "Read and preview"),
        new("ja-JP", "ui.text.readandpreview.label", "読んでプレビューする"),
        new("zh-CN", "ui.text.readandpreview.label", "读取并预览"),
        new("zh-HK", "ui.text.readandpreview.label", "讀取並預覽"),

        new("en-US", "ui.text.readonly.message", "Read only"),
        new("ja-JP", "ui.text.readonly.message", "読み取り専用"),
        new("zh-CN", "ui.text.readonly.message", "只读"),
        new("zh-HK", "ui.text.readonly.message", "只讀"),

        new("en-US", "ui.text.ready.message", "Ready"),
        new("ja-JP", "ui.text.ready.message", "準備完了"),
        new("zh-CN", "ui.text.ready.message", "就绪"),
        new("zh-HK", "ui.text.ready.message", "就緒"),

        new("en-US", "ui.text.reason.message", "Reason"),
        new("ja-JP", "ui.text.reason.message", "原因"),
        new("zh-CN", "ui.text.reason.message", "原因"),
        new("zh-HK", "ui.text.reason.message", "原因"),

        new("en-US", "ui.text.reasonforchange.message", "Reason for change"),
        new("ja-JP", "ui.text.reasonforchange.message", "二次変更理由"),
        new("zh-CN", "ui.text.reasonforchange.message", "次变更理由"),
        new("zh-HK", "ui.text.reasonforchange.message", "次變更理由"),

        new("en-US", "ui.text.reasonforchangecontainsspecialcharac.invalid", "Reason for change contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.reasonforchangecontainsspecialcharac.invalid", "二次変更理由に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.reasonforchangecontainsspecialcharac.invalid", "次变更理由包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.reasonforchangecontainsspecialcharac.invalid", "次變更理由包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.records.fragment", " records → "),
        new("ja-JP", "ui.text.records.fragment", " 件 → "),
        new("zh-CN", "ui.text.records.fragment", " 笔 → "),
        new("zh-HK", "ui.text.records.fragment", " 筆 → "),

        new("en-US", "ui.text.refresh.hint", "Reload the current list"),
        new("ja-JP", "ui.text.refresh.hint", "現在の一覧を再読み込み"),
        new("zh-CN", "ui.text.refresh.hint", "重新加载当前列表"),
        new("zh-HK", "ui.text.refresh.hint", "重新載入目前清單"),

        new("en-US", "ui.text.refresh.label", "Refresh"),
        new("ja-JP", "ui.text.refresh.label", "更新"),
        new("zh-CN", "ui.text.refresh.label", "刷新"),
        new("zh-HK", "ui.text.refresh.label", "重新整理"),

        new("en-US", "ui.text.reject.message", "Reject"),
        new("ja-JP", "ui.text.reject.message", "拒否"),
        new("zh-CN", "ui.text.reject.message", "拒绝"),
        new("zh-HK", "ui.text.reject.message", "拒絕"),

        new("en-US", "ui.text.relateddrawings.message", "Related drawings"),
        new("ja-JP", "ui.text.relateddrawings.message", "関連図面"),
        new("zh-CN", "ui.text.relateddrawings.message", "相关图纸"),
        new("zh-HK", "ui.text.relateddrawings.message", "相關圖紙"),

        new("en-US", "ui.text.relateddrawingscontainsspecialcharac.invalid", "Related drawings contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.relateddrawingscontainsspecialcharac.invalid", "関連図面に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.relateddrawingscontainsspecialcharac.invalid", "相关图纸包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.relateddrawingscontainsspecialcharac.invalid", "相關圖紙包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.releasedate.message", "Release date"),
        new("ja-JP", "ui.text.releasedate.message", "発売日"),
        new("zh-CN", "ui.text.releasedate.message", "发行日期"),
        new("zh-HK", "ui.text.releasedate.message", "發行日期"),

        new("en-US", "ui.text.releasedateyyyymmddcontainsspecialch.invalid", "Release date（yyyyMMdd） contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.releasedateyyyymmddcontainsspecialch.invalid", "発行日（yyyyMMdd）に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.releasedateyyyymmddcontainsspecialch.invalid", "发行日期（yyyyMMdd）包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.releasedateyyyymmddcontainsspecialch.invalid", "發行日期（yyyyMMdd）包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.remark.label", "Remark"),
        new("ja-JP", "ui.text.remark.label", "備考"),
        new("zh-CN", "ui.text.remark.label", "备注"),
        new("zh-HK", "ui.text.remark.label", "備註"),

        new("en-US", "ui.text.remarks.message", "Remarks"),
        new("ja-JP", "ui.text.remarks.message", "備考説明"),
        new("zh-CN", "ui.text.remarks.message", "备注说明"),
        new("zh-HK", "ui.text.remarks.message", "備註說明"),

        new("en-US", "ui.text.remarkscontainsspecialcharactersplea.invalid", "Remarks contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.remarkscontainsspecialcharactersplea.invalid", "備考説明に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.remarkscontainsspecialcharactersplea.invalid", "备注说明包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.remarkscontainsspecialcharactersplea.invalid", "備註說明包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.rememberloginuser.label", "Remember Me"),
        new("ja-JP", "ui.text.rememberloginuser.label", "ユーザーを記憶する"),
        new("zh-CN", "ui.text.rememberloginuser.label", "记住我"),
        new("zh-HK", "ui.text.rememberloginuser.label", "記住我"),

        new("en-US", "ui.text.rememberloginuser.hint", "Fill in this user code automatically next time"),
        new("ja-JP", "ui.text.rememberloginuser.hint", "次回起動時にこのユーザーコードを自動入力"),
        new("zh-CN", "ui.text.rememberloginuser.hint", "下次启动时自动填入当前用户编码"),
        new("zh-HK", "ui.text.rememberloginuser.hint", "下次啟動時自動填入目前用戶編碼"),
        new("en-US", "ui.text.remove.message", "Remove"),
        new("ja-JP", "ui.text.remove.message", "解除"),
        new("zh-CN", "ui.text.remove.message", "移出"),
        new("zh-HK", "ui.text.remove.message", "移出"),

        new("en-US", "ui.text.removeroleperms.message", "Remove Role Menuss"),
        new("ja-JP", "ui.text.removeroleperms.message", "ロールメニューを削除する"),
        new("zh-CN", "ui.text.removeroleperms.message", "删除角色菜单"),
        new("zh-HK", "ui.text.removeroleperms.message", "刪除角色選單"),

        new("en-US", "ui.text.reopenafterlocalpasswords.message", "All passwords passed verification. Click OK, then reopen the program"),
        new("ja-JP", "ui.text.reopenafterlocalpasswords.message", "すべてのパスワードの検証に成功しました。確定をクリックしてからプログラムを再度開いてください"),
        new("zh-CN", "ui.text.reopenafterlocalpasswords.message", "所有密码都验证通过，请点击确定后重新打开程序"),
        new("zh-HK", "ui.text.reopenafterlocalpasswords.message", "所有密碼都驗證通過，請點擊確定後重新開啟程式"),
        new("en-US", "ui.text.duplicateengineeringchangenumberonlythef.message", "Duplicate engineering change number; only the first Header row is kept."),
        new("ja-JP", "ui.text.duplicateengineeringchangenumberonlythef.message", "設計変更番号が重複しています。最初に現れたヘッダの行のみを保持します。"),
        new("zh-CN", "ui.text.duplicateengineeringchangenumberonlythef.message", "重复设变号，仅保留首次出现的主表行。"),
        new("zh-HK", "ui.text.duplicateengineeringchangenumberonlythef.message", "重複設變號，僅保留首次出現的主表行。"),

        new("en-US", "ui.text.requestparameters.message", "Request parameters"),
        new("ja-JP", "ui.text.requestparameters.message", "リクエストパラメータ"),
        new("zh-CN", "ui.text.requestparameters.message", "请求参数"),
        new("zh-HK", "ui.text.requestparameters.message", "請求參數"),

        new("en-US", "ui.text.reselecttheimportdirectorybackuptobackfi.hint", "Re-select the import directory (backup to BackFile in this directory)"),
        new("ja-JP", "ui.text.reselecttheimportdirectorybackuptobackfi.hint", "インポートディレクトリを再選択する（このディレクトリ内のBackFileとしてバックアップ）"),
        new("zh-CN", "ui.text.reselecttheimportdirectorybackuptobackfi.hint", "重选导入目录（备份为该目录下 BackFile）"),
        new("zh-HK", "ui.text.reselecttheimportdirectorybackuptobackfi.hint", "重選匯入目錄（備份為該目錄下 BackFile）"),

        new("en-US", "ui.text.reset.hint", "Clear the current query conditions"),
        new("ja-JP", "ui.text.reset.hint", "現在の検索条件をクリア"),
        new("zh-CN", "ui.text.reset.hint", "清空当前查询条件"),
        new("zh-HK", "ui.text.reset.hint", "清空目前查詢條件"),

        new("en-US", "ui.text.reset.label", "Reset"),
        new("ja-JP", "ui.text.reset.label", "リセット"),
        new("zh-CN", "ui.text.reset.label", "重置"),
        new("zh-HK", "ui.text.reset.label", "重設"),

        new("en-US", "ui.text.restartafterdatabaseconfig.message", "Restart the application for the new database settings to take effect."),
        new("ja-JP", "ui.text.restartafterdatabaseconfig.message", "新しいデータベース設定を有効にするには、アプリケーションを再起動してください。"),
        new("zh-CN", "ui.text.restartafterdatabaseconfig.message", "请重新启动程序后，新的数据库配置才会生效。"),
        new("zh-HK", "ui.text.restartafterdatabaseconfig.message", "請重新啟動程式後，新的資料庫設定才會生效。"),

        new("en-US", "ui.text.resolution.label", "Resolution"),
        new("ja-JP", "ui.text.resolution.label", "解像度"),
        new("zh-CN", "ui.text.resolution.label", "分辨率"),
        new("zh-HK", "ui.text.resolution.label", "分辨率"),

        new("en-US", "ui.text.returnresults.message", "Return results"),
        new("ja-JP", "ui.text.returnresults.message", "結果を返す"),
        new("zh-CN", "ui.text.returnresults.message", "返回结果"),
        new("zh-HK", "ui.text.returnresults.message", "返回結果"),

        new("en-US", "ui.text.revisionofbrochure.message", "Revision of brochure"),
        new("ja-JP", "ui.text.revisionofbrochure.message", "パンフレット訂正"),
        new("zh-CN", "ui.text.revisionofbrochure.message", "宣传手册订正"),
        new("zh-HK", "ui.text.revisionofbrochure.message", "宣傳手冊訂正"),

        new("en-US", "ui.text.revisionofbrochurecontainsspecialcha.invalid", "Revision of brochure contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.revisionofbrochurecontainsspecialcha.invalid", "パンフレット訂正に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.revisionofbrochurecontainsspecialcha.invalid", "宣传手册订正包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.revisionofbrochurecontainsspecialcha.invalid", "宣傳手冊訂正包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.role.hint", "View system roles"),
        new("ja-JP", "ui.text.role.hint", "システムロールを表示"),
        new("zh-CN", "ui.text.role.hint", "查看系统角色"),
        new("zh-HK", "ui.text.role.hint", "查看系統角色"),

        new("en-US", "ui.text.role.label", "Role"),
        new("ja-JP", "ui.text.role.label", "ロール"),
        new("zh-CN", "ui.text.role.label", "角色"),
        new("zh-HK", "ui.text.role.label", "角色"),

        new("en-US", "ui.text.role.title", "Role"),
        new("ja-JP", "ui.text.role.title", "ロール"),
        new("zh-CN", "ui.text.role.title", "系统角色"),
        new("zh-HK", "ui.text.role.title", "系統角色"),

        new("en-US", "ui.text.rolealreadyexists.message", "Role already exists:"),
        new("ja-JP", "ui.text.rolealreadyexists.message", "ロールは既に存在します："),
        new("zh-CN", "ui.text.rolealreadyexists.message", "角色已存在："),
        new("zh-HK", "ui.text.rolealreadyexists.message", "角色已存在："),

        new("en-US", "ui.text.rolecode.invalid", "Role code format is invalid."),
        new("ja-JP", "ui.text.rolecode.invalid", "ロールコードの形式が正しくありません。"),
        new("zh-CN", "ui.text.rolecode.invalid", "角色编码格式不正确。"),
        new("zh-HK", "ui.text.rolecode.invalid", "角色編碼格式不正確。"),

        new("en-US", "ui.text.rolecode.label", "Role Code"),
        new("ja-JP", "ui.text.rolecode.label", "ロールコード"),
        new("zh-CN", "ui.text.rolecode.label", "角色编码"),
        new("zh-HK", "ui.text.rolecode.label", "角色編碼"),

        new("en-US", "ui.text.rolecodeandpermissioncodecannotbeempty.required", "Role code and menu code cannot be empty."),
        new("ja-JP", "ui.text.rolecodeandpermissioncodecannotbeempty.required", "ロールコードとメニューコードは空にできません。"),
        new("zh-CN", "ui.text.rolecodeandpermissioncodecannotbeempty.required", "角色编码和菜单编码不能为空。"),
        new("zh-HK", "ui.text.rolecodeandpermissioncodecannotbeempty.required", "角色編碼和選單編碼不能為空。"),

        new("en-US", "ui.text.rolecodecannotbeempty.required", "Role code cannot be empty."),
        new("ja-JP", "ui.text.rolecodecannotbeempty.required", "ロールコードは空にできません。"),
        new("zh-CN", "ui.text.rolecodecannotbeempty.required", "角色编码不能为空。"),
        new("zh-HK", "ui.text.rolecodecannotbeempty.required", "角色編碼不能為空。"),

        new("en-US", "ui.text.rolecodecontainsspecialcharactersple.invalid", "Role code contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.rolecodecontainsspecialcharactersple.invalid", "ロールコードに特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.rolecodecontainsspecialcharactersple.invalid", "角色编码包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.rolecodecontainsspecialcharactersple.invalid", "角色編碼包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.rolecodename.placeholder", "Role code/name"),
        new("ja-JP", "ui.text.rolecodename.placeholder", "ロールコード/名前"),
        new("zh-CN", "ui.text.rolecodename.placeholder", "角色编码 / 名称"),
        new("zh-HK", "ui.text.rolecodename.placeholder", "角色編碼 / 名稱"),

        new("en-US", "ui.text.roledoesnotexist.message", "Role does not exist:"),
        new("ja-JP", "ui.text.roledoesnotexist.message", "ロールが存在しません："),
        new("zh-CN", "ui.text.roledoesnotexist.message", "角色不存在："),
        new("zh-HK", "ui.text.roledoesnotexist.message", "角色不存在："),

        new("en-US", "ui.text.rolehasbeendeactivated.message", "Role has been deactivated:"),
        new("ja-JP", "ui.text.rolehasbeendeactivated.message", "ロールが無効化されています："),
        new("zh-CN", "ui.text.rolehasbeendeactivated.message", "角色已停用："),
        new("zh-HK", "ui.text.rolehasbeendeactivated.message", "角色已停用："),

        new("en-US", "ui.text.roleinformationtable.message", "Role information table"),
        new("ja-JP", "ui.text.roleinformationtable.message", "ロール情報テーブル"),
        new("zh-CN", "ui.text.roleinformationtable.message", "系统角色表"),
        new("zh-HK", "ui.text.roleinformationtable.message", "系統角色表"),

        new("en-US", "ui.text.rolename.invalid", "Role name format is invalid."),
        new("ja-JP", "ui.text.rolename.invalid", "ロール名の形式が正しくありません。"),
        new("zh-CN", "ui.text.rolename.invalid", "角色名称格式不正确。"),
        new("zh-HK", "ui.text.rolename.invalid", "角色名稱格式不正確。"),

        new("en-US", "ui.text.rolenamecannotbeempty.required", "Role name cannot be empty."),
        new("ja-JP", "ui.text.rolenamecannotbeempty.required", "ロール名は空にできません。"),
        new("zh-CN", "ui.text.rolenamecannotbeempty.required", "角色名称不能为空。"),
        new("zh-HK", "ui.text.rolenamecannotbeempty.required", "角色名稱不能為空。"),

        new("en-US", "ui.text.rolenamecontainsspecialcharactersple.invalid", "Role name contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.rolenamecontainsspecialcharactersple.invalid", "ロール名に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.rolenamecontainsspecialcharactersple.invalid", "角色名称包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.rolenamecontainsspecialcharactersple.invalid", "角色名稱包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.roleperms.hint", "View menus granted to the role"),
        new("ja-JP", "ui.text.roleperms.hint", "ロールに付与されたメニューを表示"),
        new("zh-CN", "ui.text.roleperms.hint", "查看角色已授予的菜单"),
        new("zh-HK", "ui.text.roleperms.hint", "查看角色已授予的選單"),

        new("en-US", "ui.text.roleperms.title", "Role Menus"),
        new("ja-JP", "ui.text.roleperms.title", "ロールメニュー"),
        new("zh-CN", "ui.text.roleperms.title", "角色菜单"),
        new("zh-HK", "ui.text.roleperms.title", "角色選單"),

        new("en-US", "ui.text.rolepermsdonotexist.message", "Role Menuss do not exist."),
        new("ja-JP", "ui.text.rolepermsdonotexist.message", "ロールメニューが存在しません。"),
        new("zh-CN", "ui.text.rolepermsdonotexist.message", "角色菜单不存在。"),
        new("zh-HK", "ui.text.rolepermsdonotexist.message", "角色選單不存在。"),

        new("en-US", "ui.text.rolepermsremoved.message", "Role Menuss removed:"),
        new("ja-JP", "ui.text.rolepermsremoved.message", "ロールメニューが削除されました："),
        new("zh-CN", "ui.text.rolepermsremoved.message", "已删除角色菜单："),
        new("zh-HK", "ui.text.rolepermsremoved.message", "已刪除角色選單："),

        new("en-US", "ui.text.rolepermissiontable.message", "Role Menus table"),
        new("ja-JP", "ui.text.rolepermissiontable.message", "ロールメニュー表"),
        new("zh-CN", "ui.text.rolepermissiontable.message", "角色菜单表"),
        new("zh-HK", "ui.text.rolepermissiontable.message", "角色選單表"),

        new("en-US", "ui.text.rolerecords.fragment", " role records."),
        new("ja-JP", "ui.text.rolerecords.fragment", " 件のロール。"),
        new("zh-CN", "ui.text.rolerecords.fragment", " 条角色。"),
        new("zh-HK", "ui.text.rolerecords.fragment", " 條角色。"),

        new("en-US", "ui.text.rolerecordsirreversible.fragment", " role records? They cannot be recovered after deletion."),
        new("ja-JP", "ui.text.rolerecordsirreversible.fragment", " 件のロールを削除しますか？削除後は復元できません。"),
        new("zh-CN", "ui.text.rolerecordsirreversible.fragment", " 条角色？删除后不可恢复。"),
        new("zh-HK", "ui.text.rolerecordsirreversible.fragment", " 條角色？刪除後不可恢復。"),

        new("en-US", "ui.text.runtime.label", "Runtime"),
        new("ja-JP", "ui.text.runtime.label", "ランタイム"),
        new("zh-CN", "ui.text.runtime.label", "运行时"),
        new("zh-HK", "ui.text.runtime.label", "運行時"),

        new("en-US", "ui.text.rolesloaded.success", "Roles loaded"),
        new("ja-JP", "ui.text.rolesloaded.success", "ロールの読み込みが完了しました"),
        new("zh-CN", "ui.text.rolesloaded.success", "角色加载完成"),
        new("zh-HK", "ui.text.rolesloaded.success", "角色載入完成"),

        new("en-US", "ui.text.safetyregulations.message", "Safety regulations"),
        new("ja-JP", "ui.text.safetyregulations.message", "安全規格"),
        new("zh-CN", "ui.text.safetyregulations.message", "安规"),
        new("zh-HK", "ui.text.safetyregulations.message", "安規"),

        new("en-US", "ui.text.safetyregulationscontainsspecialchar.invalid", "Safety regulations contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.safetyregulationscontainsspecialchar.invalid", "安全規格に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.safetyregulationscontainsspecialchar.invalid", "安规包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.safetyregulationscontainsspecialchar.invalid", "安規包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.sampledesignchangetitle.message", "***Sample engineering change title 2***"),
        new("ja-JP", "ui.text.sampledesignchangetitle.message", "***サンプル設計変更タイトル2***"),
        new("zh-CN", "ui.text.sampledesignchangetitle.message", "***样例设变标题 2***"),
        new("zh-HK", "ui.text.sampledesignchangetitle.message", "***樣例設變標題 2***"),

        new("en-US", "ui.text.sampledesignchangetitle2.message", "***Sample engineering change title 3***"),
        new("ja-JP", "ui.text.sampledesignchangetitle2.message", "***サンプル設計変更タイトル3***"),
        new("zh-CN", "ui.text.sampledesignchangetitle2.message", "***样例设变标题 3***"),
        new("zh-HK", "ui.text.sampledesignchangetitle2.message", "***樣例設變標題 3***"),

        new("en-US", "ui.text.samplesettingtitle.message", "***Sample engineering change title***"),
        new("ja-JP", "ui.text.samplesettingtitle.message", "***サンプル設計変更タイトル***"),
        new("zh-CN", "ui.text.samplesettingtitle.message", "***样例设变标题***"),
        new("zh-HK", "ui.text.samplesettingtitle.message", "***樣例設變標題***"),

        new("en-US", "ui.text.sapmasterchangetable.message", "SAP master engineering change table"),
        new("ja-JP", "ui.text.sapmasterchangetable.message", "SAP主設計変更表"),
        new("zh-CN", "ui.text.sapmasterchangetable.message", "SAP主设变表"),
        new("zh-HK", "ui.text.sapmasterchangetable.message", "SAP主設變表"),

        new("en-US", "ui.text.sapsecondaryconfigurationtable.message", "SAP secondary engineering change table"),
        new("ja-JP", "ui.text.sapsecondaryconfigurationtable.message", "SAP二次設計変更表"),
        new("zh-CN", "ui.text.sapsecondaryconfigurationtable.message", "SAP次设变表"),
        new("zh-HK", "ui.text.sapsecondaryconfigurationtable.message", "SAP次設變表"),

        new("en-US", "ui.text.save.hint", "Save the current changes"),
        new("ja-JP", "ui.text.save.hint", "現在の変更を保存"),
        new("zh-CN", "ui.text.save.hint", "保存当前更改"),
        new("zh-HK", "ui.text.save.hint", "儲存目前變更"),

        new("en-US", "ui.text.save.label", "Save"),
        new("ja-JP", "ui.text.save.label", "保存"),
        new("zh-CN", "ui.text.save.label", "保存"),
        new("zh-HK", "ui.text.save.label", "儲存"),

        new("en-US", "ui.text.save.message", "Save"),
        new("ja-JP", "ui.text.save.message", "保存"),
        new("zh-CN", "ui.text.save.message", "保存"),
        new("zh-HK", "ui.text.save.message", "儲存"),

        new("en-US", "ui.text.savedcharacters.message", "Saved characters:"),
        new("ja-JP", "ui.text.savedcharacters.message", "保存されたロール："),
        new("zh-CN", "ui.text.savedcharacters.message", "已保存角色："),
        new("zh-HK", "ui.text.savedcharacters.message", "已儲存角色："),

        new("en-US", "ui.text.savedperms.message", "Saved system menus:"),
        new("ja-JP", "ui.text.savedperms.message", "保存済みのシステムメニュー："),
        new("zh-CN", "ui.text.savedperms.message", "已保存系统菜单："),
        new("zh-HK", "ui.text.savedperms.message", "已儲存系統選單："),

        new("en-US", "ui.text.savedroleperms.message", "Saved Role Menuss:"),
        new("ja-JP", "ui.text.savedroleperms.message", "保存済みのロールメニュー："),
        new("zh-CN", "ui.text.savedroleperms.message", "已保存角色菜单："),
        new("zh-HK", "ui.text.savedroleperms.message", "已儲存角色選單："),

        new("en-US", "ui.text.saveduserrole.message", "Saved User Roles:"),
        new("ja-JP", "ui.text.saveduserrole.message", "保存済みのユーザーロール："),
        new("zh-CN", "ui.text.saveduserrole.message", "已保存角色用户："),
        new("zh-HK", "ui.text.saveduserrole.message", "已儲存角色用戶："),

        new("en-US", "ui.text.savedusers.message", "Saved users:"),
        new("ja-JP", "ui.text.savedusers.message", "保存済みのユーザー："),
        new("zh-CN", "ui.text.savedusers.message", "已保存用户："),
        new("zh-HK", "ui.text.savedusers.message", "已儲存用戶："),

        new("en-US", "ui.text.savedatabaseconfigfailed.error", "Failed to save database settings"),
        new("ja-JP", "ui.text.savedatabaseconfigfailed.error", "データベース設定の保存に失敗しました"),
        new("zh-CN", "ui.text.savedatabaseconfigfailed.error", "保存数据库配置失败"),
        new("zh-HK", "ui.text.savedatabaseconfigfailed.error", "儲存資料庫設定失敗"),

        new("en-US", "ui.text.saveculturefailed.error", "SaveCulturefailed"),
        new("ja-JP", "ui.text.saveculturefailed.error", "言語の保存に失敗しました"),
        new("zh-CN", "ui.text.saveculturefailed.error", "保存语言失败"),
        new("zh-HK", "ui.text.saveculturefailed.error", "儲存語言失敗"),

        new("en-US", "ui.text.savepermissiongranted.message", "Save system menu grant"),
        new("ja-JP", "ui.text.savepermissiongranted.message", "システムメニューの付与を保存"),
        new("zh-CN", "ui.text.savepermissiongranted.message", "保存系统菜单授予"),
        new("zh-HK", "ui.text.savepermissiongranted.message", "儲存系統選單授予"),

        new("en-US", "ui.text.savetranslationfailed.error", "SaveTranslationfailed"),
        new("ja-JP", "ui.text.savetranslationfailed.error", "翻訳の保存に失敗しました"),
        new("zh-CN", "ui.text.savetranslationfailed.error", "保存翻译失败"),
        new("zh-HK", "ui.text.savetranslationfailed.error", "儲存翻譯失敗"),

        new("en-US", "ui.text.secondfailurewhencatchingexceptionsourcesource.error", "Second failure when catching exception Source={Source}"),
        new("ja-JP", "ui.text.secondfailurewhencatchingexceptionsourcesource.error", "例外をキャッチするときの 2 番目の失敗 Source={Source}"),
        new("zh-CN", "ui.text.secondfailurewhencatchingexceptionsourcesource.error", "捕获异常时二次失败 Source={Source}"),
        new("zh-HK", "ui.text.secondfailurewhencatchingexceptionsourcesource.error", "捕獲異常時二次失敗 Source={Source}"),

        new("en-US", "ui.text.seeddata.hint", "Choose whether to write seed data"),
        new("ja-JP", "ui.text.seeddata.hint", "シードデータを書き込むかを選択"),
        new("zh-CN", "ui.text.seeddata.hint", "选择是否写入种子数据"),
        new("zh-HK", "ui.text.seeddata.hint", "選擇是否寫入種子資料"),

        new("en-US", "ui.text.seeddata.label", "Seed data"),
        new("ja-JP", "ui.text.seeddata.label", "シードデータ"),
        new("zh-CN", "ui.text.seeddata.label", "种子数据"),
        new("zh-HK", "ui.text.seeddata.label", "種子資料"),

        new("en-US", "ui.text.select.hint", "Select this record"),
        new("ja-JP", "ui.text.select.hint", "このレコードを選択"),
        new("zh-CN", "ui.text.select.hint", "选用当前记录"),
        new("zh-HK", "ui.text.select.hint", "選用目前記錄"),

        new("en-US", "ui.text.selectallinvertselection.message", "Select all/invert selection"),
        new("ja-JP", "ui.text.selectallinvertselection.message", "すべて選択/選択解除"),
        new("zh-CN", "ui.text.selectallinvertselection.message", "全选/反选"),
        new("zh-HK", "ui.text.selectallinvertselection.message", "全選/反選"),

        new("en-US", "ui.text.selectatleastonerole.message", "Select at least one role."),
        new("ja-JP", "ui.text.selectatleastonerole.message", "ロールを少なくとも1つ選択してください。"),
        new("zh-CN", "ui.text.selectatleastonerole.message", "至少选择一个角色。"),
        new("zh-HK", "ui.text.selectatleastonerole.message", "至少選擇一個角色。"),

        new("en-US", "ui.text.selectatleastoneuser.message", "Select at least one user."),
        new("ja-JP", "ui.text.selectatleastoneuser.message", "ユーザーを少なくとも1人選択してください。"),
        new("zh-CN", "ui.text.selectatleastoneuser.message", "请至少选择一个用户。"),
        new("zh-HK", "ui.text.selectatleastoneuser.message", "請至少選擇一個用戶。"),

        new("en-US", "ui.text.selected.message", "Selected"),
        new("ja-JP", "ui.text.selected.message", "選択済み"),
        new("zh-CN", "ui.text.selected.message", "已选中"),
        new("zh-HK", "ui.text.selected.message", "已選中"),

        new("en-US", "ui.text.selectedrole.message", "Selected role:"),
        new("ja-JP", "ui.text.selectedrole.message", "選択済みのロール："),
        new("zh-CN", "ui.text.selectedrole.message", "已选用角色："),
        new("zh-HK", "ui.text.selectedrole.message", "已選用角色："),

        new("en-US", "ui.text.selectedusers.message", "Selected users:"),
        new("ja-JP", "ui.text.selectedusers.message", "選択済みのユーザー："),
        new("zh-CN", "ui.text.selectedusers.message", "已选用用户："),
        new("zh-HK", "ui.text.selectedusers.message", "已選用用戶："),

        new("en-US", "ui.text.sequencenumber.label", "Sort order"),
        new("ja-JP", "ui.text.sequencenumber.label", "並び順"),
        new("zh-CN", "ui.text.sequencenumber.label", "排序号"),
        new("zh-HK", "ui.text.sequencenumber.label", "排序號"),

        new("en-US", "ui.text.serilogstartedmachinemachineuseruser.message", "Serilog started | Machine={Machine} | User={User} | IpAddr={IpAddr}"),
        new("ja-JP", "ui.text.serilogstartedmachinemachineuseruser.message", "Serilog 起動 | Machine={Machine} | User={User} | IpAddr={IpAddr}"),
        new("zh-CN", "ui.text.serilogstartedmachinemachineuseruser.message", "Serilog 已启动 | Machine={Machine} | User={User} | IpAddr={IpAddr}"),
        new("zh-HK", "ui.text.serilogstartedmachinemachineuseruser.message", "Serilog 已啟動 | Machine={Machine} | User={User} | IpAddr={IpAddr}"),

        new("en-US", "ui.text.server.message", "Server"),
        new("ja-JP", "ui.text.server.message", "サーバー"),
        new("zh-CN", "ui.text.server.message", "服务器"),
        new("zh-HK", "ui.text.server.message", "伺服器"),

        new("en-US", "ui.text.serverconnectionserver.message", "Server: {Connection.Server}"),
        new("ja-JP", "ui.text.serverconnectionserver.message", "サーバー: {Connection.Server}"),
        new("zh-CN", "ui.text.serverconnectionserver.message", "服务器：{Connection.Server}"),
        new("zh-HK", "ui.text.serverconnectionserver.message", "伺服器：{Connection.Server}"),

        new("en-US", "ui.text.serverdatabaseuser.message", "Server *** Database *** User ***"),
        new("ja-JP", "ui.text.serverdatabaseuser.message", "サーバー *** データベース *** ユーザー ***"),
        new("zh-CN", "ui.text.serverdatabaseuser.message", "服务器 ***  数据库 ***  用户 ***"),
        new("zh-HK", "ui.text.serverdatabaseuser.message", "伺服器 ***  資料庫 ***  用戶 ***"),

        new("en-US", "ui.text.serverserver.message", "Server: {server}"),
        new("ja-JP", "ui.text.serverserver.message", "サーバー: {server}"),
        new("zh-CN", "ui.text.serverserver.message", "服务器：{server}"),
        new("zh-HK", "ui.text.serverserver.message", "伺服器：{server}"),

        new("en-US", "ui.text.servicemanualrevision.message", "Service Manual Revision"),
        new("ja-JP", "ui.text.servicemanualrevision.message", "サービスマニュアル訂正"),
        new("zh-CN", "ui.text.servicemanualrevision.message", "服务手册订正"),
        new("zh-HK", "ui.text.servicemanualrevision.message", "服務手冊訂正"),

        new("en-US", "ui.text.servicemanualrevisioncontainsspecial.invalid", "Service Manual Revision contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.servicemanualrevisioncontainsspecial.invalid", "サービスマニュアル訂正に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.servicemanualrevisioncontainsspecial.invalid", "服务手册订正包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.servicemanualrevisioncontainsspecial.invalid", "服務手冊訂正包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.engineeringchangecolumnschanged2.message", "Engineering change {change.SourceEcCode}: {change.ChangedFieldCount} columns changed"),
        new("ja-JP", "ui.text.engineeringchangecolumnschanged2.message", "設計変更{change.SourceEcCode} 変更列数：{change.ChangedFieldCount}"),
        new("zh-CN", "ui.text.engineeringchangecolumnschanged2.message", "设变 {change.SourceEcCode} 变更列数：{change.ChangedFieldCount}"),
        new("zh-HK", "ui.text.engineeringchangecolumnschanged2.message", "設變 {change.SourceEcCode} 變更列數：{change.ChangedFieldCount}"),

        new("en-US", "ui.text.setthesignchangekeyword.message", "Engineering change number keyword"),
        new("ja-JP", "ui.text.setthesignchangekeyword.message", "設計変更番号のキーワード"),
        new("zh-CN", "ui.text.setthesignchangekeyword.message", "设变号关键字"),
        new("zh-HK", "ui.text.setthesignchangekeyword.message", "設變號關鍵字"),

        new("en-US", "ui.text.setthevariablenumbertoemptyandskipitduringimport.message", "Engineering change number is empty; skipped during import."),
        new("ja-JP", "ui.text.setthevariablenumbertoemptyandskipitduringimport.message", "設計変更番号が空のため、インポート時にスキップされます。"),
        new("zh-CN", "ui.text.setthevariablenumbertoemptyandskipitduringimport.message", "设变号码为空，导入时跳过。"),
        new("zh-HK", "ui.text.setthevariablenumbertoemptyandskipitduringimport.message", "設變號碼為空，匯入時跳過。"),

        new("en-US", "ui.text.setvariabledata.label", "Ec Data"),
        new("ja-JP", "ui.text.setvariabledata.label", "設計変更データ"),
        new("zh-CN", "ui.text.setvariabledata.label", "设变数据"),
        new("zh-HK", "ui.text.setvariabledata.label", "設變資料"),
        new("en-US", "ui.text.setvariabletable.message", "EcLine"),
        new("ja-JP", "ui.text.setvariabletable.message", "設変明細行"),
        new("zh-CN", "ui.text.setvariabletable.message", "设变子表"),
        new("zh-HK", "ui.text.setvariabletable.message", "設變子表"),

        new("en-US", "ui.text.signing.status", "Signing in"),
        new("ja-JP", "ui.text.signing.status", "ログイン中"),
        new("zh-CN", "ui.text.signing.status", "正在登录"),
        new("zh-HK", "ui.text.signing.status", "正在登入"),

        new("en-US", "ui.text.signin.title", "Sign in"),
        new("ja-JP", "ui.text.signin.title", "ログイン"),
        new("zh-CN", "ui.text.signin.title", "登录"),
        new("zh-HK", "ui.text.signin.title", "登入"),

        new("en-US", "ui.text.signin.label", "Sign in"),
        new("ja-JP", "ui.text.signin.label", "ログイン"),
        new("zh-CN", "ui.text.signin.label", "登录"),
        new("zh-HK", "ui.text.signin.label", "登入"),

        new("en-US", "ui.text.signin.hint", "Sign in with the current user code"),
        new("ja-JP", "ui.text.signin.hint", "現在のユーザーコードでログイン"),
        new("zh-CN", "ui.text.signin.hint", "使用当前用户编码登录"),
        new("zh-HK", "ui.text.signin.hint", "使用目前用戶編碼登入"),
        new("en-US", "ui.text.simplifiedchinese.message", "Simplified Chinese"),
        new("ja-JP", "ui.text.simplifiedchinese.message", "簡体字中国語"),
        new("zh-CN", "ui.text.simplifiedchinese.message", "简体中文"),
        new("zh-HK", "ui.text.simplifiedchinese.message", "簡體中文"),

        new("en-US", "ui.text.source.message", "Source"),
        new("ja-JP", "ui.text.source.message", "ソース"),
        new("zh-CN", "ui.text.source.message", "来源"),
        new("zh-HK", "ui.text.source.message", "來源"),

        new("en-US", "ui.text.sourcefilelinenumber.message", "Source file Line #"),
        new("ja-JP", "ui.text.sourcefilelinenumber.message", "ソースファイルの行番号"),
        new("zh-CN", "ui.text.sourcefilelinenumber.message", "源文件行号"),
        new("zh-HK", "ui.text.sourcefilelinenumber.message", "源檔案行號"),

        new("en-US", "ui.text.sqlserver.label", "SqlServer"),
        new("ja-JP", "ui.text.sqlserver.label", "SqlServer"),
        new("zh-CN", "ui.text.sqlserver.label", "SqlServer"),
        new("zh-HK", "ui.text.sqlserver.label", "SqlServer"),
        new("en-US", "ui.text.stackexhausted.message", "Stack exhausted"),
        new("ja-JP", "ui.text.stackexhausted.message", "スタックが枯渇した"),
        new("zh-CN", "ui.text.stackexhausted.message", "堆栈耗尽"),
        new("zh-HK", "ui.text.stackexhausted.message", "堆棧耗盡"),

        new("en-US", "ui.text.standardbookrevision.message", "Standard book revision"),
        new("ja-JP", "ui.text.standardbookrevision.message", "標準書訂正"),
        new("zh-CN", "ui.text.standardbookrevision.message", "标准书订正"),
        new("zh-HK", "ui.text.standardbookrevision.message", "標準書訂正"),

        new("en-US", "ui.text.standardbookrevisioncontainsspecialc.invalid", "Standard book revision contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.standardbookrevisioncontainsspecialc.invalid", "標準書訂正に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.standardbookrevisioncontainsspecialc.invalid", "标准书订正包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.standardbookrevisioncontainsspecialc.invalid", "標準書訂正包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.startdate.placeholder", "Start date"),
        new("ja-JP", "ui.text.startdate.placeholder", "開始日"),
        new("zh-CN", "ui.text.startdate.placeholder", "开始日期"),
        new("zh-HK", "ui.text.startdate.placeholder", "開始日期"),

        new("en-US", "ui.text.startprocessing.message", "Start processing"),
        new("ja-JP", "ui.text.startprocessing.message", "処理を開始する"),
        new("zh-CN", "ui.text.startprocessing.message", "开始处理"),
        new("zh-HK", "ui.text.startprocessing.message", "開始處理"),

        new("en-US", "ui.text.starttime.placeholder", "Start time"),
        new("ja-JP", "ui.text.starttime.placeholder", "開始時刻"),
        new("zh-CN", "ui.text.starttime.placeholder", "开始时间"),
        new("zh-HK", "ui.text.starttime.placeholder", "開始時間"),

        new("en-US", "ui.text.startupfailed.error", "Startup failed"),
        new("ja-JP", "ui.text.startupfailed.error", "起動に失敗しました"),
        new("zh-CN", "ui.text.startupfailed.error", "启动失败"),
        new("zh-HK", "ui.text.startupfailed.error", "啟動失敗"),
        new("en-US", "ui.text.status.label", "Status"),
        new("ja-JP", "ui.text.status.label", "状態"),
        new("zh-CN", "ui.text.status.label", "状态"),
        new("zh-HK", "ui.text.status.label", "狀態"),

        new("en-US", "ui.text.statuscontainsspecialcharacterspleas.invalid", "Status contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.statuscontainsspecialcharacterspleas.invalid", "状態に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.statuscontainsspecialcharacterspleas.invalid", "状态包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.statuscontainsspecialcharacterspleas.invalid", "狀態包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.statusstatusdetailsstatusdetail.message", "Status: {Status}; Details: {StatusDetail}"),
        new("ja-JP", "ui.text.statusstatusdetailsstatusdetail.message", "ステータス：{Status}；詳細：{StatusDetail}"),
        new("zh-CN", "ui.text.statusstatusdetailsstatusdetail.message", "状态：{Status}；详情：{StatusDetail}"),
        new("zh-HK", "ui.text.statusstatusdetailsstatusdetail.message", "狀態：{Status}；詳情：{StatusDetail}"),

        new("en-US", "ui.text.striprole.fragment", " records, roles "),
        new("ja-JP", "ui.text.striprole.fragment", " 件、ロール "),
        new("zh-CN", "ui.text.striprole.fragment", " 条，角色 "),
        new("zh-HK", "ui.text.striprole.fragment", " 條，角色 "),

        new("en-US", "ui.text.subtable.hint", "View the engineering change line table"),
        new("ja-JP", "ui.text.subtable.hint", "設変サブテーブルを表示"),
        new("zh-CN", "ui.text.subtable.hint", "查看设变子表"),
        new("zh-HK", "ui.text.subtable.hint", "查看設變子表"),

        new("en-US", "ui.text.subtable.label", "Line"),
        new("ja-JP", "ui.text.subtable.label", "明細行"),
        new("zh-CN", "ui.text.subtable.label", "子表"),
        new("zh-HK", "ui.text.subtable.label", "子表"),

        new("en-US", "ui.text.subtable.title", "Line"),
        new("ja-JP", "ui.text.subtable.title", "明細行"),
        new("zh-CN", "ui.text.subtable.title", "子表"),
        new("zh-HK", "ui.text.subtable.title", "子表"),

        new("en-US", "ui.text.lineaddsupdatessoftdeletes.message", "Line adds {result.LineInserted}, updates {result.LineUpdated}, soft deletes {result.LineDeleted};"),
        new("ja-JP", "ui.text.lineaddsupdatessoftdeletes.message", "明細行に{result.LineInserted}を追加、{result.LineUpdated}を更新、{result.LineDeleted}をソフトデリート；"),
        new("zh-CN", "ui.text.lineaddsupdatessoftdeletes.message", "子表新增 {result.LineInserted}，更新 {result.LineUpdated}，软删 {result.LineDeleted}；"),
        new("zh-HK", "ui.text.lineaddsupdatessoftdeletes.message", "子表新增 {result.LineInserted}，更新 {result.LineUpdated}，軟刪 {result.LineDeleted}；"),

        new("en-US", "ui.text.lineexceedslimitrowsandabortedtopreventm.message", "Line exceeds limit {maxRows} rows and aborted to prevent memory overflow."),
        new("ja-JP", "ui.text.lineexceedslimitrowsandabortedtopreventm.message", "明細行が上限の{maxRows}行を超えたため、メモリオーバーフローを防ぐために中止されました。"),
        new("zh-CN", "ui.text.lineexceedslimitrowsandabortedtopreventm.message", "子表超过上限 {maxRows} 行，已中止以防内存溢出。"),
        new("zh-HK", "ui.text.lineexceedslimitrowsandabortedtopreventm.message", "子表超過上限 {maxRows} 行，已中止以防記憶體溢出。"),

        new("en-US", "ui.text.subtableloaded.message", "Line loaded"),
        new("ja-JP", "ui.text.subtableloaded.message", "明細行が読み込まれました"),
        new("zh-CN", "ui.text.subtableloaded.message", "子表已加载"),
        new("zh-HK", "ui.text.subtableloaded.message", "子表已載入"),

        new("en-US", "ui.text.subtablepreview.hint", "Preview engineering change line rows"),
        new("ja-JP", "ui.text.subtablepreview.hint", "設変サブテーブル行をプレビュー"),
        new("zh-CN", "ui.text.subtablepreview.hint", "预览设变子表数据"),
        new("zh-HK", "ui.text.subtablepreview.hint", "預覽設變子表資料"),

        new("en-US", "ui.text.subtablepreview.title", "Line preview"),
        new("ja-JP", "ui.text.subtablepreview.title", "明細行のプレビュー"),
        new("zh-CN", "ui.text.subtablepreview.title", "子表预览"),
        new("zh-HK", "ui.text.subtablepreview.title", "子表預覽"),

        new("en-US", "ui.text.subtablepreviewlinetotaln0rowswritteninbatches.message", "Line: {_previewLineTotal:N0} rows (written in batches)"),
        new("ja-JP", "ui.text.subtablepreviewlinetotaln0rowswritteninbatches.message", "明細行：{_previewLineTotal:N0}行（バッチ書き込み）"),
        new("zh-CN", "ui.text.subtablepreviewlinetotaln0rowswritteninbatches.message", "子表：{_previewLineTotal:N0} 行（分批写入）"),
        new("zh-HK", "ui.text.subtablepreviewlinetotaln0rowswritteninbatches.message", "子表：{_previewLineTotal:N0} 行（分批寫入）"),

        new("en-US", "ui.text.subtablesoftdeletionresultlinedeletedn0.message", "Line soft deletion: {result.LineDeleted:N0}"),
        new("ja-JP", "ui.text.subtablesoftdeletionresultlinedeletedn0.message", "明細行のソフトデリート：{result.LineDeleted:N0}"),
        new("zh-CN", "ui.text.subtablesoftdeletionresultlinedeletedn0.message", "子表软删：{result.LineDeleted:N0}"),
        new("zh-HK", "ui.text.subtablesoftdeletionresultlinedeletedn0.message", "子表軟刪：{result.LineDeleted:N0}"),

        new("en-US", "ui.text.subtableupdateresultlineupdatedn0.message", "Line update: {result.LineUpdated:N0}"),
        new("ja-JP", "ui.text.subtableupdateresultlineupdatedn0.message", "明細行の更新：{result.LineUpdated:N0}"),
        new("zh-CN", "ui.text.subtableupdateresultlineupdatedn0.message", "子表更新：{result.LineUpdated:N0}"),
        new("zh-HK", "ui.text.subtableupdateresultlineupdatedn0.message", "子表更新：{result.LineUpdated:N0}"),

        new("en-US", "ui.text.success.success", "Success"),
        new("ja-JP", "ui.text.success.success", "成功"),
        new("zh-CN", "ui.text.success.success", "成功"),
        new("zh-HK", "ui.text.success.success", "成功"),
        new("en-US", "ui.text.superuser.message", "Super user"),
        new("ja-JP", "ui.text.superuser.message", "スーパーユーザー"),
        new("zh-CN", "ui.text.superuser.message", "超级用户"),
        new("zh-HK", "ui.text.superuser.message", "超級用戶"),

        new("en-US", "ui.text.switch.label", "Switch"),
        new("ja-JP", "ui.text.switch.label", "切り替え"),
        new("zh-CN", "ui.text.switch.label", "切换"),
        new("zh-HK", "ui.text.switch.label", "切換"),

        new("en-US", "ui.text.switchworkingdirectory.message", "Switch working directory"),
        new("ja-JP", "ui.text.switchworkingdirectory.message", "作業ディレクトリを切り替える"),
        new("zh-CN", "ui.text.switchworkingdirectory.message", "切换工作目录"),
        new("zh-HK", "ui.text.switchworkingdirectory.message", "切換工作目錄"),

        new("en-US", "ui.text.sync.label", "Sync"),
        new("ja-JP", "ui.text.sync.label", "同期"),
        new("zh-CN", "ui.text.sync.label", "同步"),
        new("zh-HK", "ui.text.sync.label", "同步"),

        new("en-US", "ui.text.synccanceled.message", "Sync canceled"),
        new("ja-JP", "ui.text.synccanceled.message", "同期がキャンセルされました"),
        new("zh-CN", "ui.text.synccanceled.message", "已取消同步"),
        new("zh-HK", "ui.text.synccanceled.message", "已取消同步"),

        new("en-US", "ui.text.syncdatatosettingdb.hint", "Synchronize the data to the engineering change database."),
        new("ja-JP", "ui.text.syncdatatosettingdb.hint", "データを設計変更データベースに同期します。"),
        new("zh-CN", "ui.text.syncdatatosettingdb.hint", "将数据同步到设变数据库"),
        new("zh-HK", "ui.text.syncdatatosettingdb.hint", "將資料同步到設變資料庫"),

        new("en-US", "ui.text.syncfailed.error", "Sync failed"),
        new("ja-JP", "ui.text.syncfailed.error", "同期に失敗しました"),
        new("zh-CN", "ui.text.syncfailed.error", "同步失败"),
        new("zh-HK", "ui.text.syncfailed.error", "同步失敗"),

        new("en-US", "ui.text.synchronizationcompleted.success", "Synchronization completed"),
        new("ja-JP", "ui.text.synchronizationcompleted.success", "同期完了"),
        new("zh-CN", "ui.text.synchronizationcompleted.success", "同步完成"),
        new("zh-HK", "ui.text.synchronizationcompleted.success", "同步完成"),

        new("en-US", "ui.text.synchronizationresults.message", "Synchronization results"),
        new("ja-JP", "ui.text.synchronizationresults.message", "同期結果"),
        new("zh-CN", "ui.text.synchronizationresults.message", "同步结果"),
        new("zh-HK", "ui.text.synchronizationresults.message", "同步結果"),

        new("en-US", "ui.text.synchronizationsuccessful.success", "Synchronization successful"),
        new("ja-JP", "ui.text.synchronizationsuccessful.success", "同期に成功しました"),
        new("zh-CN", "ui.text.synchronizationsuccessful.success", "同步成功"),
        new("zh-HK", "ui.text.synchronizationsuccessful.success", "同步成功"),

        new("en-US", "ui.text.synchronizetheengineeringchangedatabasea.message", "Synchronize the engineering change database: add {result.HeaderInserted} to the Header and update {result.HeaderUpdated};"),
        new("ja-JP", "ui.text.synchronizetheengineeringchangedatabasea.message", "設計変更データベースを同期：ヘッダに{result.HeaderInserted}を追加し、{result.HeaderUpdated}を更新；"),
        new("zh-CN", "ui.text.synchronizetheengineeringchangedatabasea.message", "同步设变数据库：主表新增 {result.HeaderInserted}，更新 {result.HeaderUpdated}；"),
        new("zh-HK", "ui.text.synchronizetheengineeringchangedatabasea.message", "同步設變資料庫：主表新增 {result.HeaderInserted}，更新 {result.HeaderUpdated}；"),

        new("en-US", "ui.text.synchronizetosettingdb.message", "Sync engineering change database"),
        new("ja-JP", "ui.text.synchronizetosettingdb.message", "設計変更データベースに同期"),
        new("zh-CN", "ui.text.synchronizetosettingdb.message", "同步到设变数据库"),
        new("zh-HK", "ui.text.synchronizetosettingdb.message", "同步到設變資料庫"),

        new("en-US", "ui.text.synchronizingtodb.status", "Synchronizing to the engineering change database..."),
        new("ja-JP", "ui.text.synchronizingtodb.status", "設計変更データベースに同期中..."),
        new("zh-CN", "ui.text.synchronizingtodb.status", "正在同步到设变数据库..."),
        new("zh-HK", "ui.text.synchronizingtodb.status", "正在同步到設變資料庫..."),

        new("en-US", "ui.text.system.label", "System"),
        new("ja-JP", "ui.text.system.label", "システム"),
        new("zh-CN", "ui.text.system.label", "系统"),
        new("zh-HK", "ui.text.system.label", "系統"),
        new("en-US", "ui.text.systemhelp.message", "Help"),
        new("ja-JP", "ui.text.systemhelp.message", "ヘルプ"),
        new("zh-CN", "ui.text.systemhelp.message", "系统帮助"),
        new("zh-HK", "ui.text.systemhelp.message", "系統幫助"),

        new("en-US", "ui.text.systeminfocontainsspecialcharactersp.invalid", "System info contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.systeminfocontainsspecialcharactersp.invalid", "システム情報に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.systeminfocontainsspecialcharactersp.invalid", "系统信息包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.systeminfocontainsspecialcharactersp.invalid", "系統資訊包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.systeminfocopied.success", "System information copied."),
        new("ja-JP", "ui.text.systeminfocopied.success", "システム情報をコピーしました。"),
        new("zh-CN", "ui.text.systeminfocopied.success", "系统信息已复制。"),
        new("zh-HK", "ui.text.systeminfocopied.success", "系統資訊已複製。"),

        new("en-US", "ui.text.systeminfocopyfailed.error", "Failed to copy system information."),
        new("ja-JP", "ui.text.systeminfocopyfailed.error", "システム情報のコピーに失敗しました。"),
        new("zh-CN", "ui.text.systeminfocopyfailed.error", "复制系统信息失败。"),
        new("zh-HK", "ui.text.systeminfocopyfailed.error", "複製系統資訊失敗。"),

        new("en-US", "ui.text.systeminformation.hint", "View this computer and program information"),
        new("ja-JP", "ui.text.systeminformation.hint", "このコンピューターとプログラム情報を表示"),
        new("zh-CN", "ui.text.systeminformation.hint", "查看本机与程序信息"),
        new("zh-HK", "ui.text.systeminformation.hint", "查看本機與程式資訊"),

        new("en-US", "ui.text.systeminformation.menu", "System Info"),
        new("ja-JP", "ui.text.systeminformation.menu", "システム情報"),
        new("zh-CN", "ui.text.systeminformation.menu", "系统信息"),
        new("zh-HK", "ui.text.systeminformation.menu", "系統資訊"),

        new("en-US", "ui.text.systemlog.hint", "View logs"),
        new("ja-JP", "ui.text.systemlog.hint", "ログを表示"),
        new("zh-CN", "ui.text.systemlog.hint", "查看系统日志"),
        new("zh-HK", "ui.text.systemlog.hint", "查看系統日誌"),

        new("en-US", "ui.text.systemlog.menu", "Logs"),
        new("ja-JP", "ui.text.systemlog.menu", "ログ"),
        new("zh-CN", "ui.text.systemlog.menu", "系统日志"),
        new("zh-HK", "ui.text.systemlog.menu", "系統日誌"),

        new("en-US", "ui.text.systemlog.title", "Logs"),
        new("ja-JP", "ui.text.systemlog.title", "ログ"),
        new("zh-CN", "ui.text.systemlog.title", "系统日志"),
        new("zh-HK", "ui.text.systemlog.title", "系統日誌"),

        new("en-US", "ui.text.systemlogquery.hint", "Query system logs with the current conditions"),
        new("ja-JP", "ui.text.systemlogquery.hint", "現在の条件でシステムログを検索"),
        new("zh-CN", "ui.text.systemlogquery.hint", "按当前条件查询系统日志"),
        new("zh-HK", "ui.text.systemlogquery.hint", "按目前條件查詢系統日誌"),

        new("en-US", "ui.text.systemlogquery.label", "Query logs"),
        new("ja-JP", "ui.text.systemlogquery.label", "ログを照会"),
        new("zh-CN", "ui.text.systemlogquery.label", "查询系统日志"),
        new("zh-HK", "ui.text.systemlogquery.label", "查詢系統日誌"),

        new("en-US", "ui.text.systemlogquerycompleted.success", "Logs query completed"),
        new("ja-JP", "ui.text.systemlogquerycompleted.success", "システムログ照会完了"),
        new("zh-CN", "ui.text.systemlogquerycompleted.success", "系统日志查询完成"),
        new("zh-HK", "ui.text.systemlogquerycompleted.success", "系統日誌查詢完成"),

        new("en-US", "ui.text.systemlogqueryfailed.error", "Logs query failed"),
        new("ja-JP", "ui.text.systemlogqueryfailed.error", "システムログ照会失敗"),
        new("zh-CN", "ui.text.systemlogqueryfailed.error", "系统日志查询失败"),
        new("zh-HK", "ui.text.systemlogqueryfailed.error", "系統日誌查詢失敗"),

        new("en-US", "ui.text.systemparameters.hint", "Open system parameter settings"),
        new("ja-JP", "ui.text.systemparameters.hint", "システムパラメータ設定を開く"),
        new("zh-CN", "ui.text.systemparameters.hint", "打开系统参数设置"),
        new("zh-HK", "ui.text.systemparameters.hint", "開啟系統參數設定"),

        new("en-US", "ui.text.systemparameters.menu", "Configs"),
        new("ja-JP", "ui.text.systemparameters.menu", "構成"),
        new("zh-CN", "ui.text.systemparameters.menu", "系统参数"),
        new("zh-HK", "ui.text.systemparameters.menu", "系統參數"),

        new("en-US", "ui.text.systemsettings.hint", "View settings"),
        new("ja-JP", "ui.text.systemsettings.hint", "設定を表示"),
        new("zh-CN", "ui.text.systemsettings.hint", "查看系统设置"),
        new("zh-HK", "ui.text.systemsettings.hint", "查看系統設定"),

        new("en-US", "ui.text.systemsettings.menu", "Settings"),
        new("ja-JP", "ui.text.systemsettings.menu", "設定"),
        new("zh-CN", "ui.text.systemsettings.menu", "系统设置"),
        new("zh-HK", "ui.text.systemsettings.menu", "系統設定"),

        new("en-US", "ui.text.systemuilanguagecontainsspecialchara.invalid", "System UI Culture contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.systemuilanguagecontainsspecialchara.invalid", "システム UI 言語に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.systemuilanguagecontainsspecialchara.invalid", "系统 UI 语言包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.systemuilanguagecontainsspecialchara.invalid", "系統 UI 語言包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.systemuser.label", "User"),
        new("ja-JP", "ui.text.systemuser.label", "ユーザー"),
        new("zh-CN", "ui.text.systemuser.label", "系统用户"),
        new("zh-HK", "ui.text.systemuser.label", "系統用戶"),
        new("en-US", "ui.text.tabcolumnnumbermismatchactualexpected.message", "Tab column number mismatch: Actual {parts.Length}, expected {fields.Length}."),
        new("ja-JP", "ui.text.tabcolumnnumbermismatchactualexpected.message", "タブ列数が一致しません：実際 {parts.Length}、必要 {fields.Length}。"),
        new("zh-CN", "ui.text.tabcolumnnumbermismatchactualexpected.message", "制表符列数不符：实际 {parts.Length}，需要 {fields.Length}。"),
        new("zh-HK", "ui.text.tabcolumnnumbermismatchactualexpected.message", "制表符列數不符：實際 {parts.Length}，需要 {fields.Length}。"),

        new("en-US", "ui.text.tabletarget.message", "Table: {target}"),
        new("ja-JP", "ui.text.tabletarget.message", "テーブル: {target}"),
        new("zh-CN", "ui.text.tabletarget.message", "表：{target}"),
        new("zh-HK", "ui.text.tabletarget.message", "表：{target}"),

        new("en-US", "ui.text.taktdatatablepaginationpagesizepageitems.message", "TaktDataTable Pagination PageSize={PageSize} PageItems={PageItems} Display={Shown}"),
        new("ja-JP", "ui.text.taktdatatablepaginationpagesizepageitems.message", "TaktDataTable ページング PageSize={PageSize} PageItems={PageItems} 表示={Shown}"),
        new("zh-CN", "ui.text.taktdatatablepaginationpagesizepageitems.message", "TaktDataTable 分页 PageSize={PageSize} PageItems={PageItems} 显示={Shown}"),
        new("zh-HK", "ui.text.taktdatatablepaginationpagesizepageitems.message", "TaktDataTable 分頁 PageSize={PageSize} PageItems={PageItems} 顯示={Shown}"),

        new("en-US", "ui.text.taktmemoryguardreleasepressurerecyclingfailed.error", "TaktMemoryGuard.ReleasePressure recycling failed"),
        new("ja-JP", "ui.text.taktmemoryguardreleasepressurerecyclingfailed.error", "TaktMemoryGuard.ReleasePressure の回収に失敗しました"),
        new("zh-CN", "ui.text.taktmemoryguardreleasepressurerecyclingfailed.error", "TaktMemoryGuard.ReleasePressure 回收失败"),
        new("zh-HK", "ui.text.taktmemoryguardreleasepressurerecyclingfailed.error", "TaktMemoryGuard.ReleasePressure 回收失敗"),

        new("en-US", "ui.text.targetlibrary.message", "Design change database"),
        new("ja-JP", "ui.text.targetlibrary.message", "設変データベース"),
        new("zh-CN", "ui.text.targetlibrary.message", "设变数据库"),
        new("zh-HK", "ui.text.targetlibrary.message", "設變資料庫"),

        new("en-US", "ui.text.targettable.message", "Target table"),
        new("ja-JP", "ui.text.targettable.message", "対象テーブル"),
        new("zh-CN", "ui.text.targettable.message", "目标表"),
        new("zh-HK", "ui.text.targettable.message", "目標表"),

        new("en-US", "ui.text.tcj20.invalid", "TCJ owner cannot exceed 20 characters"),
        new("ja-JP", "ui.text.tcj20.invalid", "TCJ担当は20文字を超えることはできません"),
        new("zh-CN", "ui.text.tcj20.invalid", "TCJ担当长度不能超过20个字符"),
        new("zh-HK", "ui.text.tcj20.invalid", "TCJ擔當長度不能超過20個字元"),

        new("en-US", "ui.text.tcj202.invalid", "TCJ dependency cannot exceed 20 characters"),
        new("ja-JP", "ui.text.tcj202.invalid", "TCJ依存は20文字を超えることはできません"),
        new("zh-CN", "ui.text.tcj202.invalid", "TCJ依赖长度不能超过20个字符"),
        new("zh-HK", "ui.text.tcj202.invalid", "TCJ依賴長度不能超過20個字元"),

        new("en-US", "ui.text.tcj40.invalid", "TCJ owner cannot exceed 40 characters"),
        new("ja-JP", "ui.text.tcj40.invalid", "TCJ担当は40文字を超えることはできません"),
        new("zh-CN", "ui.text.tcj40.invalid", "TCJ担当长度不能超过40个字符"),
        new("zh-HK", "ui.text.tcj40.invalid", "TCJ擔當長度不能超過40個字元"),

        new("en-US", "ui.text.tcjdependency.message", "TCJ dependency"),
        new("ja-JP", "ui.text.tcjdependency.message", "TCJ依存"),
        new("zh-CN", "ui.text.tcjdependency.message", "TCJ依赖"),
        new("zh-HK", "ui.text.tcjdependency.message", "TCJ依賴"),

        new("en-US", "ui.text.tcjdependencycontainsspecialcharacte.invalid", "TCJ dependency contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.tcjdependencycontainsspecialcharacte.invalid", "TCJ依存に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.tcjdependencycontainsspecialcharacte.invalid", "TCJ依赖包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.tcjdependencycontainsspecialcharacte.invalid", "TCJ依賴包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.tcjresponsible.message", "TCJ Responsible"),
        new("ja-JP", "ui.text.tcjresponsible.message", "TCJ担当"),
        new("zh-CN", "ui.text.tcjresponsible.message", "TCJ担当"),
        new("zh-HK", "ui.text.tcjresponsible.message", "TCJ擔當"),

        new("en-US", "ui.text.tcjresponsiblecontainsspecialcharact.invalid", "TCJ Responsible contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.tcjresponsiblecontainsspecialcharact.invalid", "TCJ担当に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.tcjresponsiblecontainsspecialcharact.invalid", "TCJ担当包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.tcjresponsiblecontainsspecialcharact.invalid", "TCJ擔當包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.techlinkbook.message", "Technical notice"),
        new("ja-JP", "ui.text.techlinkbook.message", "技連書"),
        new("zh-CN", "ui.text.techlinkbook.message", "技联书"),
        new("zh-HK", "ui.text.techlinkbook.message", "技聯書"),

        new("en-US", "ui.text.techlinkbookcontainsspecialcharacter.invalid", "Techlink book contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.techlinkbookcontainsspecialcharacter.invalid", "技連書に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.techlinkbookcontainsspecialcharacter.invalid", "技联书包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.techlinkbookcontainsspecialcharacter.invalid", "技聯書包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.templatedownload.hint", "Download the import template"),
        new("ja-JP", "ui.text.templatedownload.hint", "インポートテンプレートをダウンロード"),
        new("zh-CN", "ui.text.templatedownload.hint", "下载导入模板"),
        new("zh-HK", "ui.text.templatedownload.hint", "下載匯入模板"),

        new("en-US", "ui.text.templatedownload.label", "Template"),
        new("ja-JP", "ui.text.templatedownload.label", "テンプレート"),
        new("zh-CN", "ui.text.templatedownload.label", "模板下载"),
        new("zh-HK", "ui.text.templatedownload.label", "模板下載"),

        new("en-US", "ui.text.templatedownload.message", "Template download"),
        new("ja-JP", "ui.text.templatedownload.message", "テンプレートのダウンロード"),
        new("zh-CN", "ui.text.templatedownload.message", "模板下载"),
        new("zh-HK", "ui.text.templatedownload.message", "模板下載"),

        new("en-US", "ui.text.templatedownloadcanceled.message", "Template download canceled."),
        new("ja-JP", "ui.text.templatedownloadcanceled.message", "テンプレートのダウンロードがキャンセルされました。"),
        new("zh-CN", "ui.text.templatedownloadcanceled.message", "已取消模板下载。"),
        new("zh-HK", "ui.text.templatedownloadcanceled.message", "已取消模板下載。"),

        new("en-US", "ui.text.templatedownloadfailed.error", "Template download failed"),
        new("ja-JP", "ui.text.templatedownloadfailed.error", "テンプレートのダウンロードに失敗しました"),
        new("zh-CN", "ui.text.templatedownloadfailed.error", "模板下载失败"),
        new("zh-HK", "ui.text.templatedownloadfailed.error", "模板下載失敗"),

        new("en-US", "ui.text.templatedownloadfailed2.error", "Template download failed:"),
        new("ja-JP", "ui.text.templatedownloadfailed2.error", "テンプレートのダウンロードに失敗しました："),
        new("zh-CN", "ui.text.templatedownloadfailed2.error", "模板下载失败："),
        new("zh-HK", "ui.text.templatedownloadfailed2.error", "模板下載失敗："),

        new("en-US", "ui.text.templatedownloadsuccessful.success", "Template download successful:"),
        new("ja-JP", "ui.text.templatedownloadsuccessful.success", "テンプレートのダウンロードに成功しました："),
        new("zh-CN", "ui.text.templatedownloadsuccessful.success", "模板下载成功："),
        new("zh-HK", "ui.text.templatedownloadsuccessful.success", "模板下載成功："),

        new("en-US", "ui.text.termsofservice.hint", "View the terms of service"),
        new("ja-JP", "ui.text.termsofservice.hint", "利用規約を表示"),
        new("zh-CN", "ui.text.termsofservice.hint", "查看服务条款"),
        new("zh-HK", "ui.text.termsofservice.hint", "查看服務條款"),

        new("en-US", "ui.text.termsofservice.message", "Terms of Service"),
        new("ja-JP", "ui.text.termsofservice.message", "利用規約"),
        new("zh-CN", "ui.text.termsofservice.message", "服务条款"),
        new("zh-HK", "ui.text.termsofservice.message", "服務條款"),

        new("en-US", "ui.text.testdatabaseconnection.hint", "Test whether the current database connection works"),
        new("ja-JP", "ui.text.testdatabaseconnection.hint", "現在のデータベース接続が使えるか確認"),
        new("zh-CN", "ui.text.testdatabaseconnection.hint", "测试当前数据库连接是否可用"),
        new("zh-HK", "ui.text.testdatabaseconnection.hint", "測試目前資料庫連線是否可用"),

        new("en-US", "ui.text.testdatabaseconnection.label", "Test"),
        new("ja-JP", "ui.text.testdatabaseconnection.label", "テスト"),
        new("zh-CN", "ui.text.testdatabaseconnection.label", "测试"),
        new("zh-HK", "ui.text.testdatabaseconnection.label", "測試"),

        new("en-US", "ui.text.testdatabaseconnection.message", "Test database connection"),
        new("ja-JP", "ui.text.testdatabaseconnection.message", "データベース接続のテスト"),
        new("zh-CN", "ui.text.testdatabaseconnection.message", "测试数据库连接"),
        new("zh-HK", "ui.text.testdatabaseconnection.message", "測試資料庫連線"),

        new("en-US", "ui.text.testtheconnectivityofthecurrentdatabasec.hint", "Test the connectivity of the current database connection string"),
        new("ja-JP", "ui.text.testtheconnectivityofthecurrentdatabasec.hint", "現在のデータベース接続文字列の接続をテストします。"),
        new("zh-CN", "ui.text.testtheconnectivityofthecurrentdatabasec.hint", "测试当前数据库连接串连通性"),
        new("zh-HK", "ui.text.testtheconnectivityofthecurrentdatabasec.hint", "測試目前資料庫連線串連通性"),

        new("en-US", "ui.text.translationstransposed.label", "Translations transposed"),
        new("ja-JP", "ui.text.translationstransposed.label", "翻訳を転置しました"),
        new("zh-CN", "ui.text.translationstransposed.label", "翻译已转置"),
        new("zh-HK", "ui.text.translationstransposed.label", "翻譯已轉置"),

        new("en-US", "ui.text.rolenamecannotbeempty2.required", "Role name cannot be empty"),
        new("ja-JP", "ui.text.rolenamecannotbeempty2.required", "ロール名は空にできません"),
        new("zh-CN", "ui.text.rolenamecannotbeempty2.required", "角色名称不能为空"),
        new("zh-HK", "ui.text.rolenamecannotbeempty2.required", "角色名稱不能為空"),

        new("en-US", "ui.text.culturedoesnotexist.message", "Culture does not exist:"),
        new("ja-JP", "ui.text.culturedoesnotexist.message", "言語が存在しません："),
        new("zh-CN", "ui.text.culturedoesnotexist.message", "语言不存在："),
        new("zh-HK", "ui.text.culturedoesnotexist.message", "語言不存在："),

        new("en-US", "ui.text.rolenameformatisinvalid.invalid", "Role name format is invalid"),
        new("ja-JP", "ui.text.rolenameformatisinvalid.invalid", "ロール名の形式が正しくありません"),
        new("zh-CN", "ui.text.rolenameformatisinvalid.invalid", "角色名称格式不正确"),
        new("zh-HK", "ui.text.rolenameformatisinvalid.invalid", "角色名稱格式不正確"),

        new("en-US", "ui.text.translationkeydeleted.success", "Translation key deleted:"),
        new("ja-JP", "ui.text.translationkeydeleted.success", "翻訳キーを削除しました："),
        new("zh-CN", "ui.text.translationkeydeleted.success", "已删除翻译键："),
        new("zh-HK", "ui.text.translationkeydeleted.success", "已刪除翻譯鍵："),

        new("en-US", "ui.text.translationvaluesforallcultures.confirm", " translation values for all cultures?"),
        new("ja-JP", "ui.text.translationvaluesforallcultures.confirm", " のすべての言語の翻訳値ですか？"),
        new("zh-CN", "ui.text.translationvaluesforallcultures.confirm", " 的全部语言翻译值？"),
        new("zh-HK", "ui.text.translationvaluesforallcultures.confirm", " 的全部語言翻譯值？"),

        new("en-US", "ui.text.loadculturesafterlogin.message", "Load cultures after login."),
        new("ja-JP", "ui.text.loadculturesafterlogin.message", "ログイン後に言語を読み込みます。"),
        new("zh-CN", "ui.text.loadculturesafterlogin.message", "登录后加载语言。"),
        new("zh-HK", "ui.text.loadculturesafterlogin.message", "登入後載入語言。"),

        new("en-US", "ui.text.rolecodeformatisinvalid.invalid", "Role code format is invalid"),
        new("ja-JP", "ui.text.rolecodeformatisinvalid.invalid", "ロールコードの形式が正しくありません"),
        new("zh-CN", "ui.text.rolecodeformatisinvalid.invalid", "角色编码格式不正确"),
        new("zh-HK", "ui.text.rolecodeformatisinvalid.invalid", "角色編碼格式不正確"),

        new("en-US", "ui.text.culturedoesnotexist2.message", "Culture does not exist."),
        new("ja-JP", "ui.text.culturedoesnotexist2.message", "言語が存在しません。"),
        new("zh-CN", "ui.text.culturedoesnotexist2.message", "语言不存在。"),
        new("zh-HK", "ui.text.culturedoesnotexist2.message", "語言不存在。"),

        new("en-US", "ui.text.culturenamecannotbeempty.required", "Culture name cannot be empty"),
        new("ja-JP", "ui.text.culturenamecannotbeempty.required", "言語名は空にできません"),
        new("zh-CN", "ui.text.culturenamecannotbeempty.required", "语言名称不能为空"),
        new("zh-HK", "ui.text.culturenamecannotbeempty.required", "語言名稱不能為空"),

        new("en-US", "ui.text.ecnnumbercannotbeempty.required", "Ecn number cannot be empty"),
        new("ja-JP", "ui.text.ecnnumbercannotbeempty.required", "設変番号は空にできません"),
        new("zh-CN", "ui.text.ecnnumbercannotbeempty.required", "设变号码不能为空"),
        new("zh-HK", "ui.text.ecnnumbercannotbeempty.required", "設變號碼不能為空"),

        new("en-US", "ui.text.exported.success", "Exported"),
        new("ja-JP", "ui.text.exported.success", "エクスポート済み"),
        new("zh-CN", "ui.text.exported.success", "已导出"),
        new("zh-HK", "ui.text.exported.success", "已匯出"),

        new("en-US", "ui.text.importfiledoesnothaveenoughrowsorcolumns.message", "Import file does not have enough rows or columns."),
        new("ja-JP", "ui.text.importfiledoesnothaveenoughrowsorcolumns.message", "インポートの行数または列数が不足しています。"),
        new("zh-CN", "ui.text.importfiledoesnothaveenoughrowsorcolumns.message", "导入行列数不足。"),
        new("zh-HK", "ui.text.importfiledoesnothaveenoughrowsorcolumns.message", "匯入行列數不足。"),

        new("en-US", "ui.text.rows.label", " rows"),
        new("ja-JP", "ui.text.rows.label", " 行"),
        new("zh-CN", "ui.text.rows.label", " 行"),
        new("zh-HK", "ui.text.rows.label", " 行"),

        new("en-US", "ui.text.rows.message", " rows:"),
        new("ja-JP", "ui.text.rows.message", " 行："),
        new("zh-CN", "ui.text.rows.message", " 行："),
        new("zh-HK", "ui.text.rows.message", " 行："),

        new("en-US", "ui.text.rolecodecannotbeempty2.required", "Role code cannot be empty"),
        new("ja-JP", "ui.text.rolecodecannotbeempty2.required", "ロールコードは空にできません"),
        new("zh-CN", "ui.text.rolecodecannotbeempty2.required", "角色编码不能为空"),
        new("zh-HK", "ui.text.rolecodecannotbeempty2.required", "角色編碼不能為空"),

        new("en-US", "ui.text.other.label", "Other"),
        new("ja-JP", "ui.text.other.label", "その他"),
        new("zh-CN", "ui.text.other.label", "其他"),
        new("zh-HK", "ui.text.other.label", "其他"),

        new("en-US", "ui.text.keepatleastoneenabledculture.message", "Keep at least one enabled culture."),
        new("ja-JP", "ui.text.keepatleastoneenabledculture.message", "有効な言語を少なくとも 1 つ残してください。"),
        new("zh-CN", "ui.text.keepatleastoneenabledculture.message", "至少保留一种启用语言。"),
        new("zh-HK", "ui.text.keepatleastoneenabledculture.message", "至少保留一種啟用語言。"),

        new("en-US", "ui.text.translationkeymustbelowercaseenglishwith.message", "Translation key must be lowercase English with at least three segments."),
        new("ja-JP", "ui.text.translationkeymustbelowercaseenglishwith.message", "翻訳キーは少なくとも 3 区分の小文字英字である必要があります。"),
        new("zh-CN", "ui.text.translationkeymustbelowercaseenglishwith.message", "翻译键必须是至少三段的全小写英文。"),
        new("zh-HK", "ui.text.translationkeymustbelowercaseenglishwith.message", "翻譯鍵必須是至少三段的全小寫英文。"),

        new("en-US", "ui.text.culturesrefreshed.label", "Cultures refreshed"),
        new("ja-JP", "ui.text.culturesrefreshed.label", "言語を更新しました"),
        new("zh-CN", "ui.text.culturesrefreshed.label", "语言已刷新"),
        new("zh-HK", "ui.text.culturesrefreshed.label", "語言已重新整理"),

        new("en-US", "ui.text.culturesexported.success", "Cultures exported"),
        new("ja-JP", "ui.text.culturesexported.success", "言語をエクスポートしました"),
        new("zh-CN", "ui.text.culturesexported.success", "语言已导出"),
        new("zh-HK", "ui.text.culturesexported.success", "語言已匯出"),

        new("en-US", "ui.text.permissioncodeformatisinvalid.invalid", "Permission code format is invalid"),
        new("ja-JP", "ui.text.permissioncodeformatisinvalid.invalid", "権限コードの形式が正しくありません"),
        new("zh-CN", "ui.text.permissioncodeformatisinvalid.invalid", "权限编码格式不正确"),
        new("zh-HK", "ui.text.permissioncodeformatisinvalid.invalid", "權限編碼格式不正確"),

        new("en-US", "ui.text.close.label", "Close"),
        new("ja-JP", "ui.text.close.label", "閉じる"),
        new("zh-CN", "ui.text.close.label", "关闭"),
        new("zh-HK", "ui.text.close.label", "關閉"),

        new("en-US", "ui.text.culturesfound.label", "Cultures found "),
        new("ja-JP", "ui.text.culturesfound.label", "言語の検索結果 "),
        new("zh-CN", "ui.text.culturesfound.label", "查询到语言 "),
        new("zh-HK", "ui.text.culturesfound.label", "查詢到語言 "),

        new("en-US", "ui.text.menunamecannotbeempty.required", "Menu name cannot be empty"),
        new("ja-JP", "ui.text.menunamecannotbeempty.required", "メニュー名は空にできません"),
        new("zh-CN", "ui.text.menunamecannotbeempty.required", "菜单名称不能为空"),
        new("zh-HK", "ui.text.menunamecannotbeempty.required", "選單名稱不能為空"),

        new("en-US", "ui.text.culturecodecannotbeempty.required", "Culture code cannot be empty."),
        new("ja-JP", "ui.text.culturecodecannotbeempty.required", "言語コードは空にできません。"),
        new("zh-CN", "ui.text.culturecodecannotbeempty.required", "语言代码不能为空。"),
        new("zh-HK", "ui.text.culturecodecannotbeempty.required", "語言代碼不能為空。"),

        new("en-US", "ui.text.displaynamecannotbeempty2.required", "Display name cannot be empty"),
        new("ja-JP", "ui.text.displaynamecannotbeempty2.required", "表示名は空にできません"),
        new("zh-CN", "ui.text.displaynamecannotbeempty2.required", "显示名称不能为空"),
        new("zh-HK", "ui.text.displaynamecannotbeempty2.required", "顯示名稱不能為空"),

        new("en-US", "ui.text.translationvaluecannotbeempty.required", " translation value cannot be empty."),
        new("ja-JP", "ui.text.translationvaluecannotbeempty.required", " の翻訳値は空にできません。"),
        new("zh-CN", "ui.text.translationvaluecannotbeempty.required", " 的翻译值不能为空。"),
        new("zh-HK", "ui.text.translationvaluecannotbeempty.required", " 的翻譯值不能為空。"),

        new("en-US", "ui.text.cultureadded.success", "Culture added:"),
        new("ja-JP", "ui.text.cultureadded.success", "言語を追加しました："),
        new("zh-CN", "ui.text.cultureadded.success", "已新增语言："),
        new("zh-HK", "ui.text.cultureadded.success", "已新增語言："),

        new("en-US", "ui.text.translationdoesnotexist.message", "Translation does not exist:"),
        new("ja-JP", "ui.text.translationdoesnotexist.message", "翻訳が存在しません："),
        new("zh-CN", "ui.text.translationdoesnotexist.message", "翻译不存在："),
        new("zh-HK", "ui.text.translationdoesnotexist.message", "翻譯不存在："),

        new("en-US", "ui.text.days.label", " days "),
        new("ja-JP", "ui.text.days.label", " 日 "),
        new("zh-CN", "ui.text.days.label", " 天 "),
        new("zh-HK", "ui.text.days.label", " 天 "),

        new("en-US", "ui.text.recorddoesnotexist.message", "Record does not exist."),
        new("ja-JP", "ui.text.recorddoesnotexist.message", "レコードが存在しません。"),
        new("zh-CN", "ui.text.recorddoesnotexist.message", "记录不存在。"),
        new("zh-HK", "ui.text.recorddoesnotexist.message", "記錄不存在。"),

        new("en-US", "ui.text.systemmenudoesnotexist.message", "System menu does not exist:"),
        new("ja-JP", "ui.text.systemmenudoesnotexist.message", "システムメニューが存在しません："),
        new("zh-CN", "ui.text.systemmenudoesnotexist.message", "系统菜单不存在："),
        new("zh-HK", "ui.text.systemmenudoesnotexist.message", "系統選單不存在："),

        new("en-US", "ui.text.selecttheculturetoeditfirst.status", "Select the culture to edit first."),
        new("ja-JP", "ui.text.selecttheculturetoeditfirst.status", "編集する言語を先に選択してください。"),
        new("zh-CN", "ui.text.selecttheculturetoeditfirst.status", "请先选择要编辑的语言。"),
        new("zh-HK", "ui.text.selecttheculturetoeditfirst.status", "請先選擇要編輯的語言。"),

        new("en-US", "ui.text.menunameformatisinvalid.invalid", "Menu name format is invalid"),
        new("ja-JP", "ui.text.menunameformatisinvalid.invalid", "メニュー名の形式が正しくありません"),
        new("zh-CN", "ui.text.menunameformatisinvalid.invalid", "菜单名称格式不正确"),
        new("zh-HK", "ui.text.menunameformatisinvalid.invalid", "選單名稱格式不正確"),

        new("en-US", "ui.text.culturedeleted.success", "Culture deleted:"),
        new("ja-JP", "ui.text.culturedeleted.success", "言語を削除しました："),
        new("zh-CN", "ui.text.culturedeleted.success", "已删除语言："),
        new("zh-HK", "ui.text.culturedeleted.success", "已刪除語言："),

        new("en-US", "ui.text.importfileheaderisincorrectexpected.invalid", "Import file header is incorrect. Expected:"),
        new("ja-JP", "ui.text.importfileheaderisincorrectexpected.invalid", "インポートファイルのヘッダーが正しくありません。期待値："),
        new("zh-CN", "ui.text.importfileheaderisincorrectexpected.invalid", "导入文件表头不正确，期望："),
        new("zh-HK", "ui.text.importfileheaderisincorrectexpected.invalid", "匯入檔案表頭不正確，期望："),

        new("en-US", "ui.text.translationkeyupdated.success", "Translation key updated:"),
        new("ja-JP", "ui.text.translationkeyupdated.success", "翻訳キーを更新しました："),
        new("zh-CN", "ui.text.translationkeyupdated.success", "已更新翻译键："),
        new("zh-HK", "ui.text.translationkeyupdated.success", "已更新翻譯鍵："),

        new("en-US", "ui.text.usercodecannotbeempty.required", "User code cannot be empty"),
        new("ja-JP", "ui.text.usercodecannotbeempty.required", "ユーザーコードは空にできません"),
        new("zh-CN", "ui.text.usercodecannotbeempty.required", "用户编码不能为空"),
        new("zh-HK", "ui.text.usercodecannotbeempty.required", "用戶編碼不能為空"),

        new("en-US", "ui.text.translationdoesnotexist2.message", "Translation does not exist."),
        new("ja-JP", "ui.text.translationdoesnotexist2.message", "翻訳が存在しません。"),
        new("zh-CN", "ui.text.translationdoesnotexist2.message", "翻译不存在。"),
        new("zh-HK", "ui.text.translationdoesnotexist2.message", "翻譯不存在。"),

        new("en-US", "ui.text.loadtranslationsafterlogin.message", "Load translations after login."),
        new("ja-JP", "ui.text.loadtranslationsafterlogin.message", "ログイン後に翻訳を読み込みます。"),
        new("zh-CN", "ui.text.loadtranslationsafterlogin.message", "登录后加载翻译。"),
        new("zh-HK", "ui.text.loadtranslationsafterlogin.message", "登入後載入翻譯。"),

        new("en-US", "ui.text.permissioncodecannotbeempty.required", "Permission code cannot be empty"),
        new("ja-JP", "ui.text.permissioncodecannotbeempty.required", "権限コードは空にできません"),
        new("zh-CN", "ui.text.permissioncodecannotbeempty.required", "权限编码不能为空"),
        new("zh-HK", "ui.text.permissioncodecannotbeempty.required", "權限編碼不能為空"),

        new("en-US", "ui.text.selectthetranslationtoeditfirst.status", "Select the translation to edit first."),
        new("ja-JP", "ui.text.selectthetranslationtoeditfirst.status", "編集する翻訳を先に選択してください。"),
        new("zh-CN", "ui.text.selectthetranslationtoeditfirst.status", "请先选择要编辑的翻译。"),
        new("zh-HK", "ui.text.selectthetranslationtoeditfirst.status", "請先選擇要編輯的翻譯。"),

        new("en-US", "ui.text.culturecodecannotbeempty2.required", "Culture code cannot be empty"),
        new("ja-JP", "ui.text.culturecodecannotbeempty2.required", "言語コードは空にできません"),
        new("zh-CN", "ui.text.culturecodecannotbeempty2.required", "语言代码不能为空"),
        new("zh-HK", "ui.text.culturecodecannotbeempty2.required", "語言代碼不能為空"),

        new("en-US", "ui.text.menutypecannotbeempty.required", "Menu type cannot be empty"),
        new("ja-JP", "ui.text.menutypecannotbeempty.required", "メニュータイプは空にできません"),
        new("zh-CN", "ui.text.menutypecannotbeempty.required", "菜单类型不能为空"),
        new("zh-HK", "ui.text.menutypecannotbeempty.required", "選單類型不能為空"),

        new("en-US", "ui.text.culturesexported2.success", "Cultures exported "),
        new("ja-JP", "ui.text.culturesexported2.success", "言語をエクスポートしました "),
        new("zh-CN", "ui.text.culturesexported2.success", "已导出语言 "),
        new("zh-HK", "ui.text.culturesexported2.success", "已匯出語言 "),

        new("en-US", "ui.text.finishedgoodscannotbeempty.required", "Finished goods cannot be empty"),
        new("ja-JP", "ui.text.finishedgoodscannotbeempty.required", "完成品は空にできません"),
        new("zh-CN", "ui.text.finishedgoodscannotbeempty.required", "完成品不能为空"),
        new("zh-HK", "ui.text.finishedgoodscannotbeempty.required", "完成品不能為空"),

        new("en-US", "ui.text.usertypecannotbeempty.required", "User type cannot be empty"),
        new("ja-JP", "ui.text.usertypecannotbeempty.required", "ユーザータイプは空にできません"),
        new("zh-CN", "ui.text.usertypecannotbeempty.required", "用户类型不能为空"),
        new("zh-HK", "ui.text.usertypecannotbeempty.required", "用戶類型不能為空"),

        new("en-US", "ui.text.submitteddatacannotbeempty.required", "Submitted data cannot be empty."),
        new("ja-JP", "ui.text.submitteddatacannotbeempty.required", "送信データは空にできません。"),
        new("zh-CN", "ui.text.submitteddatacannotbeempty.required", "提交的数据不能为空。"),
        new("zh-HK", "ui.text.submitteddatacannotbeempty.required", "提交的資料不能為空。"),

        new("en-US", "ui.text.printer.label", "Printer"),
        new("ja-JP", "ui.text.printer.label", "プリンター"),
        new("zh-CN", "ui.text.printer.label", "打印机"),
        new("zh-HK", "ui.text.printer.label", "印表機"),

        new("en-US", "ui.text.displaynameformatisinvalid.invalid", "Display name format is invalid"),
        new("ja-JP", "ui.text.displaynameformatisinvalid.invalid", "表示名の形式が正しくありません"),
        new("zh-CN", "ui.text.displaynameformatisinvalid.invalid", "显示名称格式不正确"),
        new("zh-HK", "ui.text.displaynameformatisinvalid.invalid", "顯示名稱格式不正確"),

        new("en-US", "ui.text.culturequeryreset.success", "Culture query reset."),
        new("ja-JP", "ui.text.culturequeryreset.success", "言語検索をリセットしました。"),
        new("zh-CN", "ui.text.culturequeryreset.success", "已重置语言查询。"),
        new("zh-HK", "ui.text.culturequeryreset.success", "已重設語言查詢。"),

        new("en-US", "ui.text.failedtoloadtranslations.error", "Failed to load translations:"),
        new("ja-JP", "ui.text.failedtoloadtranslations.error", "翻訳の読み込みに失敗しました："),
        new("zh-CN", "ui.text.failedtoloadtranslations.error", "加载翻译失败："),
        new("zh-HK", "ui.text.failedtoloadtranslations.error", "載入翻譯失敗："),

        new("en-US", "ui.text.translationkeysfound.label", "Translation keys found "),
        new("ja-JP", "ui.text.translationkeysfound.label", "翻訳キーの検索結果 "),
        new("zh-CN", "ui.text.translationkeysfound.label", "查询到翻译键 "),
        new("zh-HK", "ui.text.translationkeysfound.label", "查詢到翻譯鍵 "),

        new("en-US", "ui.text.cultureupdated.success", "Culture updated:"),
        new("ja-JP", "ui.text.cultureupdated.success", "言語を更新しました："),
        new("zh-CN", "ui.text.cultureupdated.success", "已更新语言："),
        new("zh-HK", "ui.text.cultureupdated.success", "已更新語言："),

        new("en-US", "ui.text.translationkeysloaded.success", "Translation keys loaded "),
        new("ja-JP", "ui.text.translationkeysloaded.success", "翻訳キーを読み込みました "),
        new("zh-CN", "ui.text.translationkeysloaded.success", "已加载翻译键 "),
        new("zh-HK", "ui.text.translationkeysloaded.success", "已載入翻譯鍵 "),

        new("en-US", "ui.text.logfilenamecontainsspecialcharactersplea.invalid", "Log file name contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.logfilenamecontainsspecialcharactersplea.invalid", "ログファイル名に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.logfilenamecontainsspecialcharactersplea.invalid", "日志文件名包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.logfilenamecontainsspecialcharactersplea.invalid", "日誌檔案名包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.cultureimporttemplatedownloaded.success", "Culture import template downloaded."),
        new("ja-JP", "ui.text.cultureimporttemplatedownloaded.success", "言語インポートテンプレートをダウンロードしました。"),
        new("zh-CN", "ui.text.cultureimporttemplatedownloaded.success", "已下载语言导入模板。"),
        new("zh-HK", "ui.text.cultureimporttemplatedownloaded.success", "已下載語言匯入模板。"),

        new("en-US", "ui.text.anasynchronousoperationdidnotstartcorrec.message", "An asynchronous operation did not start correctly"),
        new("ja-JP", "ui.text.anasynchronousoperationdidnotstartcorrec.message", "非同期操作が正常に開始されませんでした"),
        new("zh-CN", "ui.text.anasynchronousoperationdidnotstartcorrec.message", "某个异步操作没有正常启动"),
        new("zh-HK", "ui.text.anasynchronousoperationdidnotstartcorrec.message", "某個異步操作沒有正常啟動"),

        new("en-US", "ui.text.translationsexported.success", "Translations exported"),
        new("ja-JP", "ui.text.translationsexported.success", "翻訳をエクスポートしました"),
        new("zh-CN", "ui.text.translationsexported.success", "翻译已导出"),
        new("zh-HK", "ui.text.translationsexported.success", "翻譯已匯出"),

        new("en-US", "ui.text.translationkeyformatisinvalid.invalid", "Translation key format is invalid"),
        new("ja-JP", "ui.text.translationkeyformatisinvalid.invalid", "翻訳キーの形式が正しくありません"),
        new("zh-CN", "ui.text.translationkeyformatisinvalid.invalid", "翻译键格式不正确"),
        new("zh-HK", "ui.text.translationkeyformatisinvalid.invalid", "翻譯鍵格式不正確"),

        new("en-US", "ui.text.translationvalueformatisinvalid.invalid", "Translation value format is invalid"),
        new("ja-JP", "ui.text.translationvalueformatisinvalid.invalid", "翻訳値の形式が正しくありません"),
        new("zh-CN", "ui.text.translationvalueformatisinvalid.invalid", "翻译值格式不正确"),
        new("zh-HK", "ui.text.translationvalueformatisinvalid.invalid", "翻譯值格式不正確"),

        new("en-US", "ui.text.sourcelogpathcontainsillegalcharacters.message", "Source log path contains illegal characters"),
        new("ja-JP", "ui.text.sourcelogpathcontainsillegalcharacters.message", "ソースログパスに不正な文字が含まれています"),
        new("zh-CN", "ui.text.sourcelogpathcontainsillegalcharacters.message", "源日志路径包含非法字符"),
        new("zh-HK", "ui.text.sourcelogpathcontainsillegalcharacters.message", "源日誌路徑包含非法字元"),

        new("en-US", "ui.text.translationkeycannotbeempty.required", "Translation key cannot be empty"),
        new("ja-JP", "ui.text.translationkeycannotbeempty.required", "翻訳キーは空にできません"),
        new("zh-CN", "ui.text.translationkeycannotbeempty.required", "翻译键不能为空"),
        new("zh-HK", "ui.text.translationkeycannotbeempty.required", "翻譯鍵不能為空"),

        new("en-US", "ui.text.translationkeyalreadyexists.message", "Translation key already exists:"),
        new("ja-JP", "ui.text.translationkeyalreadyexists.message", "翻訳キーは既に存在します："),
        new("zh-CN", "ui.text.translationkeyalreadyexists.message", "翻译键已存在："),
        new("zh-HK", "ui.text.translationkeyalreadyexists.message", "翻譯鍵已存在："),

        new("en-US", "ui.text.translationqueryreset.success", "Translation query reset."),
        new("ja-JP", "ui.text.translationqueryreset.success", "翻訳検索をリセットしました。"),
        new("zh-CN", "ui.text.translationqueryreset.success", "已重置翻译查询。"),
        new("zh-HK", "ui.text.translationqueryreset.success", "已重設翻譯查詢。"),

        new("en-US", "ui.text.extrafieldcontainsspecialcharacterspleas.invalid", "Extra field contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.extrafieldcontainsspecialcharacterspleas.invalid", "拡張フィールドに特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.extrafieldcontainsspecialcharacterspleas.invalid", "扩展字段包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.extrafieldcontainsspecialcharacterspleas.invalid", "擴展欄位包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.remarkcontainsspecialcharacterspleaserev.invalid", "Remark contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.remarkcontainsspecialcharacterspleaserev.invalid", "備考に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.remarkcontainsspecialcharacterspleaserev.invalid", "备注包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.remarkcontainsspecialcharacterspleaserev.invalid", "備註包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.hasnosortorder.message", " has no sort order."),
        new("ja-JP", "ui.text.hasnosortorder.message", " に並び順がありません。"),
        new("zh-CN", "ui.text.hasnosortorder.message", " 没有排序号。"),
        new("zh-HK", "ui.text.hasnosortorder.message", " 沒有排序號。"),

        new("en-US", "ui.text.culturesloaded2.success", "Cultures loaded "),
        new("ja-JP", "ui.text.culturesloaded2.success", "言語を読み込みました "),
        new("zh-CN", "ui.text.culturesloaded2.success", "已加载语言 "),
        new("zh-HK", "ui.text.culturesloaded2.success", "已載入語言 "),

        new("en-US", "ui.text.builtinculturescannotbedeleted.message", "Built-in cultures cannot be deleted."),
        new("ja-JP", "ui.text.builtinculturescannotbedeleted.message", "組み込み言語は削除できません。"),
        new("zh-CN", "ui.text.builtinculturescannotbedeleted.message", "内置语言不能删除。"),
        new("zh-HK", "ui.text.builtinculturescannotbedeleted.message", "內置語言不能刪除。"),

        new("en-US", "ui.text.min.label", " min"),
        new("ja-JP", "ui.text.min.label", " 分"),
        new("zh-CN", "ui.text.min.label", " 分"),
        new("zh-HK", "ui.text.min.label", " 分"),

        new("en-US", "ui.text.culturecodeformatisinvalid.invalid", "Culture code format is invalid"),
        new("ja-JP", "ui.text.culturecodeformatisinvalid.invalid", "言語コードの形式が正しくありません"),
        new("zh-CN", "ui.text.culturecodeformatisinvalid.invalid", "语言代码格式不正确"),
        new("zh-HK", "ui.text.culturecodeformatisinvalid.invalid", "語言代碼格式不正確"),

        new("en-US", "ui.text.operationtypecannotbeempty.required", "Operation type cannot be empty"),
        new("ja-JP", "ui.text.operationtypecannotbeempty.required", "操作タイプは空にできません"),
        new("zh-CN", "ui.text.operationtypecannotbeempty.required", "操作类型不能为空"),
        new("zh-HK", "ui.text.operationtypecannotbeempty.required", "操作類型不能為空"),

        new("en-US", "ui.text.validatorisnotconfigured.message", "Validator is not configured:"),
        new("ja-JP", "ui.text.validatorisnotconfigured.message", "バリデーターが設定されていません："),
        new("zh-CN", "ui.text.validatorisnotconfigured.message", "未配置验证器："),
        new("zh-HK", "ui.text.validatorisnotconfigured.message", "未設定驗證器："),

        new("en-US", "ui.text.sourcelogpathcontainsspecialcharacterspl.invalid", "Source log path contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.sourcelogpathcontainsspecialcharacterspl.invalid", "ソースログパスに特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.sourcelogpathcontainsspecialcharacterspl.invalid", "源日志路径包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.sourcelogpathcontainsspecialcharacterspl.invalid", "源日誌路徑包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.translationimporttemplatedownloaded.success", "Translation import template downloaded."),
        new("ja-JP", "ui.text.translationimporttemplatedownloaded.success", "翻訳インポートテンプレートをダウンロードしました。"),
        new("zh-CN", "ui.text.translationimporttemplatedownloaded.success", "已下载翻译导入模板。"),
        new("zh-HK", "ui.text.translationimporttemplatedownloaded.success", "已下載翻譯匯入模板。"),

        new("en-US", "ui.text.loglevelcannotbeempty.required", "Log level cannot be empty"),
        new("ja-JP", "ui.text.loglevelcannotbeempty.required", "ログレベルは空にできません"),
        new("zh-CN", "ui.text.loglevelcannotbeempty.required", "日志级别不能为空"),
        new("zh-HK", "ui.text.loglevelcannotbeempty.required", "日誌級別不能為空"),

        new("en-US", "ui.text.maintainculturesfirst.status", "Maintain cultures first."),
        new("ja-JP", "ui.text.maintainculturesfirst.status", "先に言語を登録してください。"),
        new("zh-CN", "ui.text.maintainculturesfirst.status", "请先维护语言。"),
        new("zh-HK", "ui.text.maintainculturesfirst.status", "請先維護語言。"),

        new("en-US", "ui.text.translationkeyadded.success", "Translation key added:"),
        new("ja-JP", "ui.text.translationkeyadded.success", "翻訳キーを追加しました："),
        new("zh-CN", "ui.text.translationkeyadded.success", "已新增翻译键："),
        new("zh-HK", "ui.text.translationkeyadded.success", "已新增翻譯鍵："),

        new("en-US", "ui.text.usercodeformatisinvalid.invalid", "User code format is invalid"),
        new("ja-JP", "ui.text.usercodeformatisinvalid.invalid", "ユーザーコードの形式が正しくありません"),
        new("zh-CN", "ui.text.usercodeformatisinvalid.invalid", "用户编码格式不正确"),
        new("zh-HK", "ui.text.usercodeformatisinvalid.invalid", "用戶編碼格式不正確"),

        new("en-US", "ui.text.restoredtoanormaltable.message", "Restored to a normal table."),
        new("ja-JP", "ui.text.restoredtoanormaltable.message", "通常の表に戻しました。"),
        new("zh-CN", "ui.text.restoredtoanormaltable.message", "已恢复为普通表。"),
        new("zh-HK", "ui.text.restoredtoanormaltable.message", "已恢復為普通表。"),

        new("en-US", "ui.text.transposedtotranslationkeyrowsandculture.message", "Transposed to translation-key rows and culture columns "),
        new("ja-JP", "ui.text.transposedtotranslationkeyrowsandculture.message", "翻訳キー行と言語列に転置しました "),
        new("zh-CN", "ui.text.transposedtotranslationkeyrowsandculture.message", "已转置为翻译键行，语言列 "),
        new("zh-HK", "ui.text.transposedtotranslationkeyrowsandculture.message", "已轉置為翻譯鍵行，語言列 "),

        new("en-US", "ui.text.importfileheaderisincorrect.invalid", "Import file header is incorrect."),
        new("ja-JP", "ui.text.importfileheaderisincorrect.invalid", "インポートファイルのヘッダーが正しくありません。"),
        new("zh-CN", "ui.text.importfileheaderisincorrect.invalid", "导入文件表头不正确。"),
        new("zh-HK", "ui.text.importfileheaderisincorrect.invalid", "匯入檔案表頭不正確。"),

        new("en-US", "ui.text.failedtoloadcultures.error", "Failed to load cultures:"),
        new("ja-JP", "ui.text.failedtoloadcultures.error", "言語の読み込みに失敗しました："),
        new("zh-CN", "ui.text.failedtoloadcultures.error", "加载语言失败："),
        new("zh-HK", "ui.text.failedtoloadcultures.error", "載入語言失敗："),

        new("en-US", "ui.text.failedtoloadsystemmenus.error", "Failed to load system menus"),
        new("ja-JP", "ui.text.failedtoloadsystemmenus.error", "システムメニューの読み込みに失敗しました"),
        new("zh-CN", "ui.text.failedtoloadsystemmenus.error", "系统菜单加载失败"),
        new("zh-HK", "ui.text.failedtoloadsystemmenus.error", "系統選單載入失敗"),

        new("en-US", "ui.text.createdbycontainsspecialcharactersplease.invalid", "Created by contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.createdbycontainsspecialcharactersplease.invalid", "作成者に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.createdbycontainsspecialcharactersplease.invalid", "新建人包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.createdbycontainsspecialcharactersplease.invalid", "新建人包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.translationsexported2.success", "Translations exported "),
        new("ja-JP", "ui.text.translationsexported2.success", "翻訳をエクスポートしました "),
        new("zh-CN", "ui.text.translationsexported2.success", "已导出翻译 "),
        new("zh-HK", "ui.text.translationsexported2.success", "已匯出翻譯 "),

        new("en-US", "ui.text.translationsrefreshed.label", "Translations refreshed"),
        new("ja-JP", "ui.text.translationsrefreshed.label", "翻訳を更新しました"),
        new("zh-CN", "ui.text.translationsrefreshed.label", "翻译已刷新"),
        new("zh-HK", "ui.text.translationsrefreshed.label", "翻譯已重新整理"),

        new("en-US", "ui.text.culturenameformatisinvalid.invalid", "Culture name format is invalid"),
        new("ja-JP", "ui.text.culturenameformatisinvalid.invalid", "言語名の形式が正しくありません"),
        new("zh-CN", "ui.text.culturenameformatisinvalid.invalid", "语言名称格式不正确"),
        new("zh-HK", "ui.text.culturenameformatisinvalid.invalid", "語言名稱格式不正確"),

        new("en-US", "ui.text.thecallstackwasexhaustedandtheoperationw.message", "The call stack was exhausted and the operation was aborted. Please reduce the amount of data and try again."),
        new("ja-JP", "ui.text.thecallstackwasexhaustedandtheoperationw.message", "呼び出しスタックが枯渇したため、操作が中止されました。データ量を減らして再度お試しください。"),
        new("zh-CN", "ui.text.thecallstackwasexhaustedandtheoperationw.message", "调用堆栈耗尽，操作已中止。请减少数据量后重试。"),
        new("zh-HK", "ui.text.thecallstackwasexhaustedandtheoperationw.message", "調用堆棧耗盡，操作已中止。請減少資料量後重試。"),

        new("en-US", "ui.text.thecharactercodelengthcannotexceed.message", "The character code length cannot exceed 20."),
        new("ja-JP", "ui.text.thecharactercodelengthcannotexceed.message", "ロールコードの長さは20文字を超えてはなりません。"),
        new("zh-CN", "ui.text.thecharactercodelengthcannotexceed.message", "角色编码长度不能超过 20。"),
        new("zh-HK", "ui.text.thecharactercodelengthcannotexceed.message", "角色編碼長度不能超過 20。"),

        new("en-US", "ui.text.thecharacterdoesntexist.message", "The character doesn't exist."),
        new("ja-JP", "ui.text.thecharacterdoesntexist.message", "ロールが存在しません。"),
        new("zh-CN", "ui.text.thecharacterdoesntexist.message", "角色不存在。"),
        new("zh-HK", "ui.text.thecharacterdoesntexist.message", "角色不存在。"),

        new("en-US", "ui.text.thecurrentlyloggedinusercannotbedeleted.message", "The currently logged in user cannot be deleted."),
        new("ja-JP", "ui.text.thecurrentlyloggedinusercannotbedeleted.message", "現在ログインしているユーザーは削除できません。"),
        new("zh-CN", "ui.text.thecurrentlyloggedinusercannotbedeleted.message", "不能删除当前登录用户。"),
        new("zh-HK", "ui.text.thecurrentlyloggedinusercannotbedeleted.message", "不能刪除目前登入用戶。"),

        new("en-US", "ui.text.thecurrentuserdoesnothavepermission.message", "The current user does not have permission:"),
        new("ja-JP", "ui.text.thecurrentuserdoesnothavepermission.message", "現在のユーザーには権限がありません:"),
        new("zh-CN", "ui.text.thecurrentuserdoesnothavepermission.message", "当前用户没有权限："),
        new("zh-HK", "ui.text.thecurrentuserdoesnothavepermission.message", "目前用戶沒有權限："),

        new("en-US", "ui.text.thedatabaseconnectionstringcannotbeempty.required", "The database connection string cannot be empty."),
        new("ja-JP", "ui.text.thedatabaseconnectionstringcannotbeempty.required", "データベース接続文字列は空にできません。"),
        new("zh-CN", "ui.text.thedatabaseconnectionstringcannotbeempty.required", "数据库连接字符串不能为空。"),
        new("zh-HK", "ui.text.thedatabaseconnectionstringcannotbeempty.required", "資料庫連線字元串不能為空。"),

        new("en-US", "ui.text.thedirectorypathisillegal.message", "The directory path is illegal."),
        new("ja-JP", "ui.text.thedirectorypathisillegal.message", "ディレクトリパスが無効です。"),
        new("zh-CN", "ui.text.thedirectorypathisillegal.message", "目录路径非法。"),
        new("zh-HK", "ui.text.thedirectorypathisillegal.message", "目錄路徑非法。"),

        new("en-US", "ui.text.theexportpathcannotbeempty.required", "The export path cannot be empty."),
        new("ja-JP", "ui.text.theexportpathcannotbeempty.required", "エクスポートパスは空にできません。"),
        new("zh-CN", "ui.text.theexportpathcannotbeempty.required", "导出路径不能为空。"),
        new("zh-HK", "ui.text.theexportpathcannotbeempty.required", "匯出路徑不能為空。"),

        new("en-US", "ui.text.theexportpathisinvalid.invalid", "The export path is invalid."),
        new("ja-JP", "ui.text.theexportpathisinvalid.invalid", "エクスポート パスが無効です。"),
        new("zh-CN", "ui.text.theexportpathisinvalid.invalid", "导出路径无效。"),
        new("zh-HK", "ui.text.theexportpathisinvalid.invalid", "匯出路徑無效。"),

        new("en-US", "ui.text.thefileisnotintheselecteddirectory.message", "The file is not in the selected directory: {Path.GetFileName(fileFullPath)}"),
        new("ja-JP", "ui.text.thefileisnotintheselecteddirectory.message", "ファイルが選択したディレクトリにありません：{Path.GetFileName(fileFullPath)}"),
        new("zh-CN", "ui.text.thefileisnotintheselecteddirectory.message", "文件不在选定目录内：{Path.GetFileName(fileFullPath)}"),
        new("zh-HK", "ui.text.thefileisnotintheselecteddirectory.message", "檔案不在選定目錄內：{Path.GetFileName(fileFullPath)}"),

        new("en-US", "ui.text.theimportfiledoesnotexist.message", "The import file does not exist."),
        new("ja-JP", "ui.text.theimportfiledoesnotexist.message", "インポートファイルが存在しません。"),
        new("zh-CN", "ui.text.theimportfiledoesnotexist.message", "导入文件不存在。"),
        new("zh-HK", "ui.text.theimportfiledoesnotexist.message", "匯入檔案不存在。"),

        new("en-US", "ui.text.theimportfilehasnodata.message", "The import file has no data."),
        new("ja-JP", "ui.text.theimportfilehasnodata.message", "インポート ファイルにはデータがありません。"),
        new("zh-CN", "ui.text.theimportfilehasnodata.message", "导入文件没有数据。"),
        new("zh-HK", "ui.text.theimportfilehasnodata.message", "匯入檔案沒有資料。"),

        new("en-US", "ui.text.headerhaslinesbuttheengineeringchangenum.message", "Header has Lines but the engineering change number is missing from the Header; import/synchronization is blocked."),
        new("ja-JP", "ui.text.headerhaslinesbuttheengineeringchangenum.message", "ヘッダに明細行がない場合：ヘッダに設計変更番号が存在しないため、インポート/同期はできません。"),
        new("zh-CN", "ui.text.headerhaslinesbuttheengineeringchangenum.message", "主表无子表有：设变号在主表中不存在，禁止导入/同步。"),
        new("zh-HK", "ui.text.headerhaslinesbuttheengineeringchangenum.message", "主表無子表有：設變號在主表中不存在，禁止匯入/同步。"),

        new("en-US", "ui.text.theheaderhaslinesbutnolinestherearenocor.message", "The Header has Lines but no Lines: There are no corresponding Line rows and import/synchronization is prohibited."),
        new("ja-JP", "ui.text.theheaderhaslinesbutnolinestherearenocor.message", "ヘッダには明細行がありますが、明細行にはありません：対応する明細行の行がないため、インポート/同期はできません。"),
        new("zh-CN", "ui.text.theheaderhaslinesbutnolinestherearenocor.message", "主表有子表无：无对应子表行，禁止导入/同步。"),
        new("zh-HK", "ui.text.theheaderhaslinesbutnolinestherearenocor.message", "主表有子表無：無對應子表行，禁止匯入/同步。"),

        new("en-US", "ui.text.failedtoparsetheheaderengineeringchangen.error", "Failed to parse the Header engineering change number ({headerReason}); the matching Lines cannot be imported or synchronized."),
        new("ja-JP", "ui.text.failedtoparsetheheaderengineeringchangen.error", "ヘッダの設計変更番号の解析に失敗しました（{headerReason}）。対応する明細行のインポート/同期は禁止されています。"),
        new("zh-CN", "ui.text.failedtoparsetheheaderengineeringchangen.error", "主表设变号解析失败（{headerReason}），对应子表禁止导入/同步。"),
        new("zh-HK", "ui.text.failedtoparsetheheaderengineeringchangen.error", "主表設變號解析失敗（{headerReason}），對應子表禁止匯入/同步。"),

        new("en-US", "ui.text.themeloaded.success", "Theme loaded"),
        new("ja-JP", "ui.text.themeloaded.success", "テーマの読み込みが完了しました"),
        new("zh-CN", "ui.text.themeloaded.success", "主题加载完成"),
        new("zh-HK", "ui.text.themeloaded.success", "主題載入完成"),

        new("en-US", "ui.text.themedark.message", "Theme: Dark"),
        new("ja-JP", "ui.text.themedark.message", "テーマ：ダーク"),
        new("zh-CN", "ui.text.themedark.message", "主题：暗黑"),
        new("zh-HK", "ui.text.themedark.message", "主題：暗黑"),

        new("en-US", "ui.text.themebright.message", "Theme: bright"),
        new("ja-JP", "ui.text.themebright.message", "テーマ：明るい"),
        new("zh-CN", "ui.text.themebright.message", "主题：明亮"),
        new("zh-HK", "ui.text.themebright.message", "主題：明亮"),

        new("en-US", "ui.text.theme.hint", "Switch between light and dark themes"),
        new("ja-JP", "ui.text.theme.hint", "ライトテーマとダークテーマを切り替え"),
        new("zh-CN", "ui.text.theme.hint", "切换明亮或暗黑主题"),
        new("zh-HK", "ui.text.theme.hint", "切換明亮或暗黑主題"),
        new("en-US", "ui.text.themessagewindowdisplaysfailuretitle.error", "The message window displays failure: {Title}"),
        new("ja-JP", "ui.text.themessagewindowdisplaysfailuretitle.error", "メッセージウィンドウの表示に失敗しました：{Title}"),
        new("zh-CN", "ui.text.themessagewindowdisplaysfailuretitle.error", "消息窗显示失败：{Title}"),
        new("zh-HK", "ui.text.themessagewindowdisplaysfailuretitle.error", "消息窗顯示失敗：{Title}"),

        new("en-US", "ui.text.thenumberofimportedheadercolumnsisinsufficient.message", "The number of imported header columns is insufficient."),
        new("ja-JP", "ui.text.thenumberofimportedheadercolumnsisinsufficient.message", "インポートされたヘッダー列の数が不十分です。"),
        new("zh-CN", "ui.text.thenumberofimportedheadercolumnsisinsufficient.message", "导入表头列数不足。"),
        new("zh-HK", "ui.text.thenumberofimportedheadercolumnsisinsufficient.message", "匯入表頭列數不足。"),

        new("en-US", "ui.text.thepermissioncodemustbealllowercaseandha.message", "The permission code must be all lowercase and have at least three paragraphs, such as Ecn:system:list or Ecn:import:import."),
        new("ja-JP", "ui.text.thepermissioncodemustbealllowercaseandha.message", "権限コードはすべて小文字で、少なくとも3つのセクションで構成されている必要があります。例：Ecn:system:listまたはEcn:import:import。"),
        new("zh-CN", "ui.text.thepermissioncodemustbealllowercaseandha.message", "权限编码必须全部小写且最少三段，例如 Ecn:system:list 或 Ecn:import:import。"),
        new("zh-HK", "ui.text.thepermissioncodemustbealllowercaseandha.message", "權限編碼必須全部小寫且最少三段，例如 Ecn:system:list 或 Ecn:import:import。"),

        new("en-US", "ui.text.therearenoexportablerecordsforthecurrentpage.message", "There are no exportable records for the current page."),
        new("ja-JP", "ui.text.therearenoexportablerecordsforthecurrentpage.message", "現在のページにはエクスポート可能なレコードがありません。"),
        new("zh-CN", "ui.text.therearenoexportablerecordsforthecurrentpage.message", "当前页没有可导出的记录。"),
        new("zh-HK", "ui.text.therearenoexportablerecordsforthecurrentpage.message", "目前頁沒有可匯出的記錄。"),

        new("en-US", "ui.text.therearenoworksheetsavailableinexcel.message", "There are no worksheets available in Excel to import."),
        new("ja-JP", "ui.text.therearenoworksheetsavailableinexcel.message", "Excel にインポート可能なシートがありません。"),
        new("zh-CN", "ui.text.therearenoworksheetsavailableinexcel.message", "Excel 中没有可导入的工作表。"),
        new("zh-HK", "ui.text.therearenoworksheetsavailableinexcel.message", "Excel 中沒有可匯入的工作表。"),

        new("en-US", "ui.text.thesuperuserrolecannotbedeactivated.message", "The superUser Roles cannot be deactivated."),
        new("ja-JP", "ui.text.thesuperuserrolecannotbedeactivated.message", "スーパーユーザーの役割を非アクティブ化することはできません。"),
        new("zh-CN", "ui.text.thesuperuserrolecannotbedeactivated.message", "超级角色用户不能停用。"),
        new("zh-HK", "ui.text.thesuperuserrolecannotbedeactivated.message", "超級角色用戶不能停用。"),

        new("en-US", "ui.text.thesystemusercannotbeidentifiedandcannotlogin.message", "The system user cannot be identified and cannot log in."),
        new("ja-JP", "ui.text.thesystemusercannotbeidentifiedandcannotlogin.message", "システムユーザーを認識できないため、ログインできません。"),
        new("zh-CN", "ui.text.thesystemusercannotbeidentifiedandcannotlogin.message", "无法识别系统用户，不能登录。"),
        new("zh-HK", "ui.text.thesystemusercannotbeidentifiedandcannotlogin.message", "無法識別系統用戶，不能登入。"),
        new("en-US", "ui.text.thetotalsizeofthetwofilesistoolargebytes.message", "The total size of the two files is too large ({ecLen + ecSubLen:N0} bytes), the upper limit is {totalMax:N0} bytes."),
        new("ja-JP", "ui.text.thetotalsizeofthetwofilesistoolargebytes.message", "2つのファイルの合計サイズが大きすぎます（{ecLen + ecSubLen:N0}バイト）。上限は{totalMax:N0}バイトです。"),
        new("zh-CN", "ui.text.thetotalsizeofthetwofilesistoolargebytes.message", "两文件合计过大（{ecLen + ecSubLen:N0} 字节），上限 {totalMax:N0} 字节。"),
        new("zh-HK", "ui.text.thetotalsizeofthetwofilesistoolargebytes.message", "兩檔案合計過大（{ecLen + ecSubLen:N0} 位元組），上限 {totalMax:N0} 位元組。"),

        new("en-US", "ui.text.n4theusershallbeartheconsequencescausedb.message", "4. The user shall bear the consequences caused by improper use, unauthorized modification or unauthorized deployment."),
        new("ja-JP", "ui.text.n4theusershallbeartheconsequencescausedb.message", "4. ユーザーは、不適切な使用、不正な改造、または不正な展開によって引き起こされる結果を負担するものとします。"),
        new("zh-CN", "ui.text.n4theusershallbeartheconsequencescausedb.message", "4. 因不当使用、擅自改动或越权部署造成的后果，由使用者自行承担。"),
        new("zh-HK", "ui.text.n4theusershallbeartheconsequencescausedb.message", "4. 因不當使用、擅自改動或越權部署造成的後果，由使用者自行承擔。"),

        new("en-US", "ui.text.theusertypemustbesuperuserguestuserorenduser.message", "The user type must be Super User, Guest User, or End User."),
        new("ja-JP", "ui.text.theusertypemustbesuperuserguestuserorenduser.message", "ユーザータイプは、スーパーユーザー、ゲストユーザー、またはエンドユーザーである必要があります。"),
        new("zh-CN", "ui.text.theusertypemustbesuperuserguestuserorenduser.message", "用户类型必须是超级用户、来宾用户或终端用户。"),
        new("zh-HK", "ui.text.theusertypemustbesuperuserguestuserorenduser.message", "用戶類型必須是超級用戶、來賓用戶或終端用戶。"),

        new("en-US", "ui.text.thisoperationoverwritestheecdataforthema.message", "This operation overwrites the Ec Data for the matching engineering change number."),
        new("ja-JP", "ui.text.thisoperationoverwritestheecdataforthema.message", "この操作により、対応する設計変更番号の設計変更データが上書きされます。"),
        new("zh-CN", "ui.text.thisoperationoverwritestheecdataforthema.message", "此操作会覆盖对应设变号的设变数据。"),
        new("zh-HK", "ui.text.thisoperationoverwritestheecdataforthema.message", "此操作會覆蓋對應設變號的設變資料。"),

        new("en-US", "ui.text.n1thissoftwareisproprietarysoftwareandth.message", "1. This software is proprietary software and the copyright belongs to the developer."),
        new("ja-JP", "ui.text.n1thissoftwareisproprietarysoftwareandth.message", "1. このソフトウェアは独自のソフトウェアであり、著作権は開発者に属します。"),
        new("zh-CN", "ui.text.n1thissoftwareisproprietarysoftwareandth.message", "1. 本软件为专有软件，著作权归开发者所有。"),
        new("zh-HK", "ui.text.n1thissoftwareisproprietarysoftwareandth.message", "1. 本軟件為專有軟件，著作權歸開發者所有。"),

        new("en-US", "ui.text.tips.label", "Tips"),
        new("ja-JP", "ui.text.tips.label", "ヒント"),
        new("zh-CN", "ui.text.tips.label", "提示"),
        new("zh-HK", "ui.text.tips.label", "提示"),

        new("en-US", "ui.text.tips.title", "Tips"),
        new("ja-JP", "ui.text.tips.title", "ヒント"),
        new("zh-CN", "ui.text.tips.title", "提示"),
        new("zh-HK", "ui.text.tips.title", "提示"),

        new("en-US", "ui.text.title.message", "Title"),
        new("ja-JP", "ui.text.title.message", "タイトル"),
        new("zh-CN", "ui.text.title.message", "标题"),
        new("zh-HK", "ui.text.title.message", "標題"),

        new("en-US", "ui.text.titlecontainsspecialcharactersplease.invalid", "Title contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.titlecontainsspecialcharactersplease.invalid", "タイトルに特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.titlecontainsspecialcharactersplease.invalid", "标题包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.titlecontainsspecialcharactersplease.invalid", "標題包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.total.message", "Total"),
        new("ja-JP", "ui.text.total.message", "合計"),
        new("zh-CN", "ui.text.total.message", "合计"),
        new("zh-HK", "ui.text.total.message", "合計"),

        new("en-US", "ui.text.totalcapacity.label", "Total"),
        new("ja-JP", "ui.text.totalcapacity.label", "合計"),
        new("zh-CN", "ui.text.totalcapacity.label", "总量"),
        new("zh-HK", "ui.text.totalcapacity.label", "總量"),

        new("en-US", "ui.text.totalheadertotaln0rows.message", "Total: {headerTotal:N0} rows"),
        new("ja-JP", "ui.text.totalheadertotaln0rows.message", "合計: {headerTotal:N0} 行"),
        new("zh-CN", "ui.text.totalheadertotaln0rows.message", "合计：{headerTotal:N0} 行"),
        new("zh-HK", "ui.text.totalheadertotaln0rows.message", "合計：{headerTotal:N0} 行"),

        new("en-US", "ui.text.totallinetotaln0rows.message", "Total: {lineTotal:N0} rows"),
        new("ja-JP", "ui.text.totallinetotaln0rows.message", "合計: {lineTotal:N0} 行"),
        new("zh-CN", "ui.text.totallinetotaln0rows.message", "合计：{lineTotal:N0} 行"),
        new("zh-HK", "ui.text.totallinetotaln0rows.message", "合計：{lineTotal:N0} 行"),

        new("en-US", "ui.text.totaltotalcountitems.message", "Total {TotalCount}"),
        new("ja-JP", "ui.text.totaltotalcountitems.message", "全{TotalCount}件"),
        new("zh-CN", "ui.text.totaltotalcountitems.message", "共 {TotalCount} 条"),
        new("zh-HK", "ui.text.totaltotalcountitems.message", "共 {TotalCount} 條"),

        new("en-US", "ui.text.traditionalchinese.message", "Traditional Chinese"),
        new("ja-JP", "ui.text.traditionalchinese.message", "繁体字中国語"),
        new("zh-CN", "ui.text.traditionalchinese.message", "繁體中文"),
        new("zh-HK", "ui.text.traditionalchinese.message", "繁體中文"),

        new("en-US", "ui.text.translation.hint", "Maintain localization translations"),
        new("ja-JP", "ui.text.translation.hint", "ローカライズ翻訳を保守"),
        new("zh-CN", "ui.text.translation.hint", "维护本地化翻译"),
        new("zh-HK", "ui.text.translation.hint", "維護本地化翻譯"),

        new("en-US", "ui.text.translation.title", "Localization translation"),
        new("ja-JP", "ui.text.translation.title", "ローカライズ翻訳"),
        new("zh-CN", "ui.text.translation.title", "本地化翻译"),
        new("zh-HK", "ui.text.translation.title", "本地化翻譯"),

        new("en-US", "ui.text.translationinformationtable.message", "Translation information table"),
        new("ja-JP", "ui.text.translationinformationtable.message", "翻訳情報テーブル"),
        new("zh-CN", "ui.text.translationinformationtable.message", "翻译信息表"),
        new("zh-HK", "ui.text.translationinformationtable.message", "翻譯資訊表"),

        new("en-US", "ui.text.translationkey.label", "Translation Key"),
        new("ja-JP", "ui.text.translationkey.label", "翻訳キー"),
        new("zh-CN", "ui.text.translationkey.label", "翻译键"),
        new("zh-HK", "ui.text.translationkey.label", "翻譯鍵"),

        new("en-US", "ui.text.translationkey.placeholder", "Translation key"),
        new("ja-JP", "ui.text.translationkey.placeholder", "翻訳キー"),
        new("zh-CN", "ui.text.translationkey.placeholder", "翻译键"),
        new("zh-HK", "ui.text.translationkey.placeholder", "翻譯鍵"),

        new("en-US", "ui.text.translationkeycontainsspecialcharact.invalid", "Translation key contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.translationkeycontainsspecialcharact.invalid", "翻訳キーに特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.translationkeycontainsspecialcharact.invalid", "翻译键包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.translationkeycontainsspecialcharact.invalid", "翻譯鍵包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.translationrecords.fragment", " translation records."),
        new("ja-JP", "ui.text.translationrecords.fragment", " 件の翻訳。"),
        new("zh-CN", "ui.text.translationrecords.fragment", " 条翻译。"),
        new("zh-HK", "ui.text.translationrecords.fragment", " 條翻譯。"),

        new("en-US", "ui.text.translationrecordsirreversible.fragment", " translation records? They cannot be recovered after deletion."),
        new("ja-JP", "ui.text.translationrecordsirreversible.fragment", " 件の翻訳を削除しますか？削除後は復元できません。"),
        new("zh-CN", "ui.text.translationrecordsirreversible.fragment", " 条翻译？删除后不可恢复。"),
        new("zh-HK", "ui.text.translationrecordsirreversible.fragment", " 條翻譯？刪除後不可恢復。"),

        new("en-US", "ui.text.translationsloaded.success", "Translations loaded"),
        new("ja-JP", "ui.text.translationsloaded.success", "翻訳の読み込みが完了しました"),
        new("zh-CN", "ui.text.translationsloaded.success", "翻译加载完成"),
        new("zh-HK", "ui.text.translationsloaded.success", "翻譯載入完成"),
        new("en-US", "ui.text.translationtemplate.message", "Translation template"),
        new("ja-JP", "ui.text.translationtemplate.message", "翻訳テンプレート"),
        new("zh-CN", "ui.text.translationtemplate.message", "翻译模板"),
        new("zh-HK", "ui.text.translationtemplate.message", "翻譯模板"),

        new("en-US", "ui.text.translationvalue.label", "Translation Value"),
        new("ja-JP", "ui.text.translationvalue.label", "翻訳値"),
        new("zh-CN", "ui.text.translationvalue.label", "翻译值"),
        new("zh-HK", "ui.text.translationvalue.label", "翻譯值"),

        new("en-US", "ui.text.translationvaluecontainsspecialchara.invalid", "Translation value contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.translationvaluecontainsspecialchara.invalid", "翻訳値に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.translationvaluecontainsspecialchara.invalid", "翻译值包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.translationvaluecontainsspecialchara.invalid", "翻譯值包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.transpose.hint", "Transpose rows and columns"),
        new("ja-JP", "ui.text.transpose.hint", "行と列を転置"),
        new("zh-CN", "ui.text.transpose.hint", "转置当前表格的行列"),
        new("zh-HK", "ui.text.transpose.hint", "轉置目前表格的行列"),

        new("en-US", "ui.text.transvalue.invalid", "Translation value format is invalid."),
        new("ja-JP", "ui.text.transvalue.invalid", "翻訳値の形式が正しくありません。"),
        new("zh-CN", "ui.text.transvalue.invalid", "翻译值格式不正确。"),
        new("zh-HK", "ui.text.transvalue.invalid", "翻譯值格式不正確。"),

        new("en-US", "ui.text.trayexit.hint", "Exit the program from the tray icon"),
        new("ja-JP", "ui.text.trayexit.hint", "トレイアイコンからプログラムを終了"),
        new("zh-CN", "ui.text.trayexit.hint", "从托盘图标退出程序"),
        new("zh-HK", "ui.text.trayexit.hint", "從系統匣圖示退出程式"),

        new("en-US", "ui.text.trayexit.label", "Exit"),
        new("ja-JP", "ui.text.trayexit.label", "終了"),
        new("zh-CN", "ui.text.trayexit.label", "退出"),
        new("zh-HK", "ui.text.trayexit.label", "結束"),

        new("en-US", "ui.text.trayicon.hint", "Click to restore the window"),
        new("ja-JP", "ui.text.trayicon.hint", "クリックしてウィンドウを再表示"),
        new("zh-CN", "ui.text.trayicon.hint", "点击唤醒程序"),
        new("zh-HK", "ui.text.trayicon.hint", "點擊喚醒程式"),

        new("en-US", "ui.text.trayrestore.hint", "Open the main window"),
        new("ja-JP", "ui.text.trayrestore.hint", "メインウィンドウを開く"),
        new("zh-CN", "ui.text.trayrestore.hint", "打开主窗口"),
        new("zh-HK", "ui.text.trayrestore.hint", "開啟主視窗"),

        new("en-US", "ui.text.trayrestore.label", "Open"),
        new("ja-JP", "ui.text.trayrestore.label", "開く"),
        new("zh-CN", "ui.text.trayrestore.label", "打开"),
        new("zh-HK", "ui.text.trayrestore.label", "開啟"),

        new("en-US", "ui.text.txtbackupcompletedsrcsrcdestdest.success", "TXT backup completed Src={Src} Dest={Dest}"),
        new("ja-JP", "ui.text.txtbackupcompletedsrcsrcdestdest.success", "TXT バックアップ完了 Src={Src} Dest={Dest}"),
        new("zh-CN", "ui.text.txtbackupcompletedsrcsrcdestdest.success", "TXT 备份完成 Src={Src} Dest={Dest}"),
        new("zh-HK", "ui.text.txtbackupcompletedsrcsrcdestdest.success", "TXT 備份完成 Src={Src} Dest={Dest}"),

        new("en-US", "ui.text.txtimport.hint", "Open TXT import"),
        new("ja-JP", "ui.text.txtimport.hint", "TXT取込を開く"),
        new("zh-CN", "ui.text.txtimport.hint", "打开 TXT 导入"),
        new("zh-HK", "ui.text.txtimport.hint", "開啟 TXT 匯入"),

        new("en-US", "ui.text.txtimport.menu", "Import"),
        new("ja-JP", "ui.text.txtimport.menu", "取込"),
        new("zh-CN", "ui.text.txtimport.menu", "TXT 导入"),
        new("zh-HK", "ui.text.txtimport.menu", "TXT 匯入"),

        new("en-US", "ui.text.type.label", "Type"),
        new("ja-JP", "ui.text.type.label", "タイプ"),
        new("zh-CN", "ui.text.type.label", "类型"),
        new("zh-HK", "ui.text.type.label", "類型"),

        new("en-US", "ui.text.typelabel.message", "Type: {label}"),
        new("ja-JP", "ui.text.typelabel.message", "タイプ：{label}"),
        new("zh-CN", "ui.text.typelabel.message", "类型：{label}"),
        new("zh-HK", "ui.text.typelabel.message", "類型：{label}"),

        new("en-US", "ui.text.ui20.invalid", "System UI culture cannot exceed 20 characters"),
        new("ja-JP", "ui.text.ui20.invalid", "システム UI 言語は20文字を超えることはできません"),
        new("zh-CN", "ui.text.ui20.invalid", "系统 UI 语言长度不能超过20个字符"),
        new("zh-HK", "ui.text.ui20.invalid", "系統 UI 語言長度不能超過20個字元"),

        new("en-US", "ui.text.unabletogenerateuniquefilenamesintheback.message", "Unable to generate unique file names in the backup directory:"),
        new("ja-JP", "ui.text.unabletogenerateuniquefilenamesintheback.message", "バックアップ ディレクトリ内に一意のファイル名を生成できません:"),
        new("zh-CN", "ui.text.unabletogenerateuniquefilenamesintheback.message", "备份目录中无法生成不重复的文件名："),
        new("zh-HK", "ui.text.unabletogenerateuniquefilenamesintheback.message", "備份目錄中無法生成不重複的檔案名："),

        new("en-US", "ui.text.unabletoidentifysystemuserdomainuserisempty.message", "Unable to identify system user (domain\\user is empty)."),
        new("ja-JP", "ui.text.unabletoidentifysystemuserdomainuserisempty.message", "システムユーザーを認識できません（ドメイン\\ユーザーが空です）。"),
        new("zh-CN", "ui.text.unabletoidentifysystemuserdomainuserisempty.message", "无法识别系统用户（域\\用户为空）。"),
        new("zh-HK", "ui.text.unabletoidentifysystemuserdomainuserisempty.message", "無法識別系統用戶（域\\用戶為空）。"),
        new("en-US", "ui.text.unabletoopenhelpinwindow.message", "Unable to open help in window:"),
        new("ja-JP", "ui.text.unabletoopenhelpinwindow.message", "ウィンドウでヘルプを開くことができません："),
        new("zh-CN", "ui.text.unabletoopenhelpinwindow.message", "无法在窗口中打开帮助："),
        new("zh-HK", "ui.text.unabletoopenhelpinwindow.message", "無法在視窗中開啟幫助："),

        new("en-US", "ui.text.unassignedusers.message", "Unassigned users"),
        new("ja-JP", "ui.text.unassignedusers.message", "未割当のユーザー"),
        new("zh-CN", "ui.text.unassignedusers.message", "未分配用户"),
        new("zh-HK", "ui.text.unassignedusers.message", "未分配用戶"),

        new("en-US", "ui.text.unitcost.message", "Unit cost"),
        new("ja-JP", "ui.text.unitcost.message", "単価"),
        new("zh-CN", "ui.text.unitcost.message", "单位成本"),
        new("zh-HK", "ui.text.unitcost.message", "單位成本"),

        new("en-US", "ui.text.unknown.message", "Unknown"),
        new("ja-JP", "ui.text.unknown.message", "不明"),
        new("zh-CN", "ui.text.unknown.message", "未知"),
        new("zh-HK", "ui.text.unknown.message", "未知"),

        new("en-US", "ui.text.unselected.message", "Unselected"),
        new("ja-JP", "ui.text.unselected.message", "未選択"),
        new("zh-CN", "ui.text.unselected.message", "未选中"),
        new("zh-HK", "ui.text.unselected.message", "未選中"),

        new("en-US", "ui.text.updated.message", "Updated"),
        new("ja-JP", "ui.text.updated.message", "更新"),
        new("zh-CN", "ui.text.updated.message", "更新"),
        new("zh-HK", "ui.text.updated.message", "更新"),

        new("en-US", "ui.text.updatedat.label", "Updated at"),
        new("ja-JP", "ui.text.updatedat.label", "更新日時"),
        new("zh-CN", "ui.text.updatedat.label", "更新时间"),
        new("zh-HK", "ui.text.updatedat.label", "更新時間"),

        new("en-US", "ui.text.updatedby.label", "Updated by"),
        new("ja-JP", "ui.text.updatedby.label", "更新者"),
        new("zh-CN", "ui.text.updatedby.label", "更新人"),
        new("zh-HK", "ui.text.updatedby.label", "更新人"),

        new("en-US", "ui.text.updatedipaddr.label", "Updated IP"),
        new("ja-JP", "ui.text.updatedipaddr.label", "更新IP"),
        new("zh-CN", "ui.text.updatedipaddr.label", "更新 IP"),
        new("zh-HK", "ui.text.updatedipaddr.label", "更新 IP"),

        new("en-US", "ui.text.updatedatabasepassword.hint", "Re-encrypt and save the database password with the current Windows user"),
        new("ja-JP", "ui.text.updatedatabasepassword.hint", "現在の Windows ユーザーでデータベースパスワードを再暗号化して保存"),
        new("zh-CN", "ui.text.updatedatabasepassword.hint", "用当前 Windows 用户重新加密并保存数据库密码"),
        new("zh-HK", "ui.text.updatedatabasepassword.hint", "用目前 Windows 用戶重新加密並儲存資料庫密碼"),

        new("en-US", "ui.text.updatedatabasepassword.label", "Update"),
        new("ja-JP", "ui.text.updatedatabasepassword.label", "更新"),
        new("zh-CN", "ui.text.updatedatabasepassword.label", "更新"),
        new("zh-HK", "ui.text.updatedatabasepassword.label", "更新"),

        new("en-US", "ui.text.updatedatabasepasswordfailed.error", "Failed to update the database password."),
        new("ja-JP", "ui.text.updatedatabasepasswordfailed.error", "データベースパスワードの更新に失敗しました。"),
        new("zh-CN", "ui.text.updatedatabasepasswordfailed.error", "更新数据库密码失败。"),
        new("zh-HK", "ui.text.updatedatabasepasswordfailed.error", "更新資料庫密碼失敗。"),

        new("en-US", "ui.text.updateip.message", "Update IP"),
        new("ja-JP", "ui.text.updateip.message", "IPの更新"),
        new("zh-CN", "ui.text.updateip.message", "更新IP"),
        new("zh-HK", "ui.text.updateip.message", "更新IP"),

        new("en-US", "ui.text.updater.message", "Updater"),
        new("ja-JP", "ui.text.updater.message", "更新者"),
        new("zh-CN", "ui.text.updater.message", "更新人"),
        new("zh-HK", "ui.text.updater.message", "更新人"),

        new("en-US", "ui.text.updatesettingnumber.message", "Update engineering change number"),
        new("ja-JP", "ui.text.updatesettingnumber.message", "設計変更番号を更新"),
        new("zh-CN", "ui.text.updatesettingnumber.message", "更新设变号"),
        new("zh-HK", "ui.text.updatesettingnumber.message", "更新設變號"),

        new("en-US", "ui.text.updatesettingnumber2.message", "Update engineering change number:"),
        new("ja-JP", "ui.text.updatesettingnumber2.message", "設計変更番号を更新:"),
        new("zh-CN", "ui.text.updatesettingnumber2.message", "更新设变号："),
        new("zh-HK", "ui.text.updatesettingnumber2.message", "更新設變號："),

        new("en-US", "ui.text.updatetime.message", "Update time"),
        new("ja-JP", "ui.text.updatetime.message", "更新時間"),
        new("zh-CN", "ui.text.updatetime.message", "更新时间"),
        new("zh-HK", "ui.text.updatetime.message", "更新時間"),

        new("en-US", "ui.text.upload.hint", "Choose a file and upload it"),
        new("ja-JP", "ui.text.upload.hint", "ファイルを選択してアップロード"),
        new("zh-CN", "ui.text.upload.hint", "选择文件并上传"),
        new("zh-HK", "ui.text.upload.hint", "選擇檔案並上傳"),

        new("en-US", "ui.text.upload.message", "Upload"),
        new("ja-JP", "ui.text.upload.message", "アップロード"),
        new("zh-CN", "ui.text.upload.message", "上传"),
        new("zh-HK", "ui.text.upload.message", "上傳"),

        new("en-US", "ui.text.uppergradeproductnumber.message", "Upper grade product number"),
        new("ja-JP", "ui.text.uppergradeproductnumber.message", "上位品番"),
        new("zh-CN", "ui.text.uppergradeproductnumber.message", "上阶品号"),
        new("zh-HK", "ui.text.uppergradeproductnumber.message", "上階品號"),

        new("en-US", "ui.text.uppergradeproductnumbercontainsspeci.invalid", "Upper grade product number contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.uppergradeproductnumbercontainsspeci.invalid", "上位品番に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.uppergradeproductnumbercontainsspeci.invalid", "上阶品号包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.uppergradeproductnumbercontainsspeci.invalid", "上階品號包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.upperlevel.message", "Upper level"),
        new("ja-JP", "ui.text.upperlevel.message", "上位"),
        new("zh-CN", "ui.text.upperlevel.message", "上阶"),
        new("zh-HK", "ui.text.upperlevel.message", "上階"),

        new("en-US", "ui.text.upperlevelcontainsspecialcharactersp.invalid", "Upper level contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.upperlevelcontainsspecialcharactersp.invalid", "上位に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.upperlevelcontainsspecialcharactersp.invalid", "上阶包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.upperlevelcontainsspecialcharactersp.invalid", "上階包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.user.hint", "View system users"),
        new("ja-JP", "ui.text.user.hint", "システムユーザーを表示"),
        new("zh-CN", "ui.text.user.hint", "查看系统用户"),
        new("zh-HK", "ui.text.user.hint", "查看系統用戶"),

        new("en-US", "ui.text.user.title", "User"),
        new("ja-JP", "ui.text.user.title", "ユーザー"),
        new("zh-CN", "ui.text.user.title", "系统用户"),
        new("zh-HK", "ui.text.user.title", "系統用戶"),

        new("en-US", "ui.text.useralreadyexists.message", "User already exists:"),
        new("ja-JP", "ui.text.useralreadyexists.message", "ユーザーは既に存在します："),
        new("zh-CN", "ui.text.useralreadyexists.message", "用户已存在："),
        new("zh-HK", "ui.text.useralreadyexists.message", "用戶已存在："),

        new("en-US", "ui.text.usercode.placeholder", "Please enter a user code"),
        new("ja-JP", "ui.text.usercode.placeholder", "ユーザーコードを入力してください"),
        new("zh-CN", "ui.text.usercode.placeholder", "请输入用户编码"),
        new("zh-HK", "ui.text.usercode.placeholder", "請輸入用戶編碼"),

        new("en-US", "ui.text.usercode.label", "User Code"),
        new("ja-JP", "ui.text.usercode.label", "ユーザーコード"),
        new("zh-CN", "ui.text.usercode.label", "用户编码"),
        new("zh-HK", "ui.text.usercode.label", "用戶編碼"),

        new("en-US", "ui.text.usercode.hint", "Enter the user code used to sign in"),
        new("ja-JP", "ui.text.usercode.hint", "ログインに使うユーザーコードを入力"),
        new("zh-CN", "ui.text.usercode.hint", "输入用于登录的用户编码"),
        new("zh-HK", "ui.text.usercode.hint", "輸入用於登入的用戶編碼"),

        new("en-US", "ui.text.usercancelslogin.message", "User cancels login."),
        new("ja-JP", "ui.text.usercancelslogin.message", "ユーザーがログインをキャンセルしました。"),
        new("zh-CN", "ui.text.usercancelslogin.message", "用户取消登录。"),
        new("zh-HK", "ui.text.usercancelslogin.message", "用戶取消登入。"),
        new("en-US", "ui.text.userdeactivated.message", "User deactivated:"),
        new("ja-JP", "ui.text.userdeactivated.message", "ユーザーは無効化されています："),
        new("zh-CN", "ui.text.userdeactivated.message", "用户已停用："),
        new("zh-HK", "ui.text.userdeactivated.message", "用戶已停用："),

        new("en-US", "ui.text.userdisplayname.message", "User display name"),
        new("ja-JP", "ui.text.userdisplayname.message", "ユーザーの表示名"),
        new("zh-CN", "ui.text.userdisplayname.message", "用户显示名称"),
        new("zh-HK", "ui.text.userdisplayname.message", "用戶顯示名稱"),

        new("en-US", "ui.text.userdoesnotexist.message", "User does not exist."),
        new("ja-JP", "ui.text.userdoesnotexist.message", "ユーザーが存在しません。"),
        new("zh-CN", "ui.text.userdoesnotexist.message", "用户不存在。"),
        new("zh-HK", "ui.text.userdoesnotexist.message", "用戶不存在。"),

        new("en-US", "ui.text.userdoesnotexist2.message", "User does not exist:"),
        new("ja-JP", "ui.text.userdoesnotexist2.message", "ユーザーが存在しません："),
        new("zh-CN", "ui.text.userdoesnotexist2.message", "用户不存在："),
        new("zh-HK", "ui.text.userdoesnotexist2.message", "用戶不存在："),

        new("en-US", "ui.text.userinformation.title", "User information"),
        new("ja-JP", "ui.text.userinformation.title", "ユーザー情報"),
        new("zh-CN", "ui.text.userinformation.title", "用户信息"),
        new("zh-HK", "ui.text.userinformation.title", "用戶資訊"),
        new("en-US", "ui.text.userinformationtable.message", "User information table"),
        new("ja-JP", "ui.text.userinformationtable.message", "ユーザー情報表"),
        new("zh-CN", "ui.text.userinformationtable.message", "系统用户表"),
        new("zh-HK", "ui.text.userinformationtable.message", "系統用戶表"),

        new("en-US", "ui.text.userloaded.message", "User loaded"),
        new("ja-JP", "ui.text.userloaded.message", "ユーザーが読み込まれました"),
        new("zh-CN", "ui.text.userloaded.message", "已加载用户 "),
        new("zh-HK", "ui.text.userloaded.message", "已載入用戶 "),

        new("en-US", "ui.text.usermanualrevision.message", "User manual revision"),
        new("ja-JP", "ui.text.usermanualrevision.message", "ユーザーマニュアル訂正"),
        new("zh-CN", "ui.text.usermanualrevision.message", "用户手册订正"),
        new("zh-HK", "ui.text.usermanualrevision.message", "用戶手冊訂正"),

        new("en-US", "ui.text.usermanualrevisioncontainsspecialcha.invalid", "User manual revision contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.usermanualrevisioncontainsspecialcha.invalid", "ユーザーマニュアル訂正に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.usermanualrevisioncontainsspecialcha.invalid", "用户手册订正包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.usermanualrevisioncontainsspecialcha.invalid", "用戶手冊訂正包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.nickname.label", "Nick Name"),
        new("ja-JP", "ui.text.nickname.label", "ニックネーム"),
        new("zh-CN", "ui.text.nickname.label", "昵称"),
        new("zh-HK", "ui.text.nickname.label", "暱稱"),

        new("en-US", "ui.text.nickname.hint", "Enter the nickname"),
        new("ja-JP", "ui.text.nickname.hint", "ニックネームを入力"),
        new("zh-CN", "ui.text.nickname.hint", "输入昵称"),
        new("zh-HK", "ui.text.nickname.hint", "輸入暱稱"),

        new("en-US", "ui.text.nickname.invalid", "Nick name format is invalid."),
        new("ja-JP", "ui.text.nickname.invalid", "ニックネームの形式が正しくありません。"),
        new("zh-CN", "ui.text.nickname.invalid", "昵称格式不正确。"),
        new("zh-HK", "ui.text.nickname.invalid", "暱稱格式不正確。"),

        new("en-US", "ui.text.nicknamecannotbeempty.required", "Nick name cannot be empty."),
        new("ja-JP", "ui.text.nicknamecannotbeempty.required", "ニックネームは空にできません。"),
        new("zh-CN", "ui.text.nicknamecannotbeempty.required", "昵称不能为空。"),
        new("zh-HK", "ui.text.nicknamecannotbeempty.required", "暱稱不能為空。"),

        new("en-US", "ui.text.nicknamecannotexceed.invalid", "Nick name cannot exceed 40 characters"),
        new("ja-JP", "ui.text.nicknamecannotexceed.invalid", "ニックネームは40文字を超えることはできません"),
        new("zh-CN", "ui.text.nicknamecannotexceed.invalid", "昵称长度不能超过40个字符"),
        new("zh-HK", "ui.text.nicknamecannotexceed.invalid", "暱稱長度不能超過40個字元"),

        new("en-US", "ui.text.nicknamecontainsspecialcharacters.invalid", "Nick name contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.nicknamecontainsspecialcharacters.invalid", "ニックネームに特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.nicknamecontainsspecialcharacters.invalid", "昵称包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.nicknamecontainsspecialcharacters.invalid", "暱稱包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.email.label", "Email"),
        new("ja-JP", "ui.text.email.label", "メールアドレス"),
        new("zh-CN", "ui.text.email.label", "邮件地址"),
        new("zh-HK", "ui.text.email.label", "郵件地址"),

        new("en-US", "ui.text.email.hint", "Enter the email address"),
        new("ja-JP", "ui.text.email.hint", "メールアドレスを入力"),
        new("zh-CN", "ui.text.email.hint", "输入邮件地址"),
        new("zh-HK", "ui.text.email.hint", "輸入郵件地址"),

        new("en-US", "ui.text.email.invalid", "Email format is invalid."),
        new("ja-JP", "ui.text.email.invalid", "メールアドレスの形式が正しくありません。"),
        new("zh-CN", "ui.text.email.invalid", "邮件地址格式不正确。"),
        new("zh-HK", "ui.text.email.invalid", "郵件地址格式不正確。"),

        new("en-US", "ui.text.emailcannotbeempty.required", "Email cannot be empty."),
        new("ja-JP", "ui.text.emailcannotbeempty.required", "メールアドレスは空にできません。"),
        new("zh-CN", "ui.text.emailcannotbeempty.required", "邮件地址不能为空。"),
        new("zh-HK", "ui.text.emailcannotbeempty.required", "郵件地址不能為空。"),

        new("en-US", "ui.text.emailcontainsspecialcharacters.invalid", "Email contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.emailcontainsspecialcharacters.invalid", "メールアドレスに特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.emailcontainsspecialcharacters.invalid", "邮件地址包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.emailcontainsspecialcharacters.invalid", "郵件地址包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.usercode.invalid", "User code format is invalid."),
        new("ja-JP", "ui.text.usercode.invalid", "ユーザーコードの形式が正しくありません。"),
        new("zh-CN", "ui.text.usercode.invalid", "用户编码格式不正确。"),
        new("zh-HK", "ui.text.usercode.invalid", "用戶編碼格式不正確。"),

        new("en-US", "ui.text.username.invalid", "User name format is invalid."),
        new("ja-JP", "ui.text.username.invalid", "ユーザー名の形式が正しくありません。"),
        new("zh-CN", "ui.text.username.invalid", "用户名称格式不正确。"),
        new("zh-HK", "ui.text.username.invalid", "用戶名稱格式不正確。"),
        new("en-US", "ui.text.username.label", "User Name"),
        new("ja-JP", "ui.text.username.label", "ユーザー名"),
        new("zh-CN", "ui.text.username.label", "用户名称"),
        new("zh-HK", "ui.text.username.label", "用戶名稱"),

        new("en-US", "ui.text.usernameandrolecodecannotbeempty.required", "User code and role code cannot be empty."),
        new("ja-JP", "ui.text.usernameandrolecodecannotbeempty.required", "ユーザーコードとロールコードは空にできません。"),
        new("zh-CN", "ui.text.usernameandrolecodecannotbeempty.required", "用户编码和角色编码不能为空。"),
        new("zh-HK", "ui.text.usernameandrolecodecannotbeempty.required", "用戶編碼和角色編碼不能為空。"),

        new("en-US", "ui.text.usernamecannotbeempty.required", "User code cannot be empty."),
        new("ja-JP", "ui.text.usernamecannotbeempty.required", "ユーザーコードは空にできません。"),
        new("zh-CN", "ui.text.usernamecannotbeempty.required", "用户编码不能为空。"),
        new("zh-HK", "ui.text.usernamecannotbeempty.required", "用戶編碼不能為空。"),

        new("en-US", "ui.text.usernamecontainsspecialcharactersple.invalid", "User code contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.usernamecontainsspecialcharactersple.invalid", "ユーザーコードに特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.usernamecontainsspecialcharactersple.invalid", "用户编码包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.usernamecontainsspecialcharactersple.invalid", "用戶編碼包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.usernamedisplayname.placeholder", "User code / display name"),
        new("ja-JP", "ui.text.usernamedisplayname.placeholder", "ユーザーコード/表示名"),
        new("zh-CN", "ui.text.usernamedisplayname.placeholder", "用户编码 / 显示名称"),
        new("zh-HK", "ui.text.usernamedisplayname.placeholder", "用戶編碼 / 顯示名稱"),

        new("en-US", "ui.text.usernamerolecoderolename.placeholder", "User code/role code/role name"),
        new("ja-JP", "ui.text.usernamerolecoderolename.placeholder", "ユーザーコード/ロールコード/ロール名"),
        new("zh-CN", "ui.text.usernamerolecoderolename.placeholder", "用户编码 / 角色编码 / 角色名称"),
        new("zh-HK", "ui.text.usernamerolecoderolename.placeholder", "用戶編碼 / 角色編碼 / 角色名稱"),

        new("en-US", "ui.text.userrecords.fragment", " user records."),
        new("ja-JP", "ui.text.userrecords.fragment", " 件のユーザー。"),
        new("zh-CN", "ui.text.userrecords.fragment", " 条用户。"),
        new("zh-HK", "ui.text.userrecords.fragment", " 條用戶。"),

        new("en-US", "ui.text.userrecordsirreversible.fragment", " user records? They cannot be recovered after deletion."),
        new("ja-JP", "ui.text.userrecordsirreversible.fragment", " 件のユーザーを削除しますか？削除後は復元できません。"),
        new("zh-CN", "ui.text.userrecordsirreversible.fragment", " 条用户？删除后不可恢复。"),
        new("zh-HK", "ui.text.userrecordsirreversible.fragment", " 條用戶？刪除後不可恢復。"),

        new("en-US", "ui.text.userrole.hint", "View user-role assignments"),
        new("ja-JP", "ui.text.userrole.hint", "ユーザーとロールの割当を表示"),
        new("zh-CN", "ui.text.userrole.hint", "查看用户角色分配"),
        new("zh-HK", "ui.text.userrole.hint", "查看用戶角色分配"),

        new("en-US", "ui.text.userrole.title", "User Roles"),
        new("ja-JP", "ui.text.userrole.title", "ユーザーロール"),
        new("zh-CN", "ui.text.userrole.title", "用户角色"),
        new("zh-HK", "ui.text.userrole.title", "用戶角色"),

        new("en-US", "ui.text.userroledeleted.message", "User Roles deleted:"),
        new("ja-JP", "ui.text.userroledeleted.message", "削除されたユーザーロール："),
        new("zh-CN", "ui.text.userroledeleted.message", "已删除角色用户："),
        new("zh-HK", "ui.text.userroledeleted.message", "已刪除角色用戶："),

        new("en-US", "ui.text.userroledoesnotexist.message", "User Roles does not exist."),
        new("ja-JP", "ui.text.userroledoesnotexist.message", "ユーザーロールが存在しません。"),
        new("zh-CN", "ui.text.userroledoesnotexist.message", "角色用户不存在。"),
        new("zh-HK", "ui.text.userroledoesnotexist.message", "角色用戶不存在。"),

        new("en-US", "ui.text.userrolerecords.fragment", " User Roles records."),
        new("ja-JP", "ui.text.userrolerecords.fragment", " 件のユーザーロール。"),
        new("zh-CN", "ui.text.userrolerecords.fragment", " 条角色用户。"),
        new("zh-HK", "ui.text.userrolerecords.fragment", " 條角色用戶。"),

        new("en-US", "ui.text.userrolerecordsirreversible.fragment", " User Roles records? They cannot be recovered after deletion."),
        new("ja-JP", "ui.text.userrolerecordsirreversible.fragment", " 件のユーザーロールを削除しますか？削除後は復元できません。"),
        new("zh-CN", "ui.text.userrolerecordsirreversible.fragment", " 条角色用户？删除后不可恢复。"),
        new("zh-HK", "ui.text.userrolerecordsirreversible.fragment", " 條角色用戶？刪除後不可恢復。"),

        new("en-US", "ui.text.userroleselected.message", "User Roles selected:"),
        new("ja-JP", "ui.text.userroleselected.message", "選択済みのユーザーロール："),
        new("zh-CN", "ui.text.userroleselected.message", "已选用角色用户："),
        new("zh-HK", "ui.text.userroleselected.message", "已選用角色用戶："),

        new("en-US", "ui.text.userroletable.message", "User Roles table"),
        new("ja-JP", "ui.text.userroletable.message", "ユーザーロールテーブル"),
        new("zh-CN", "ui.text.userroletable.message", "角色用户表"),
        new("zh-HK", "ui.text.userroletable.message", "角色用戶表"),

        new("en-US", "ui.text.usertype.label", "User type"),
        new("ja-JP", "ui.text.usertype.label", "ユーザータイプ"),
        new("zh-CN", "ui.text.usertype.label", "用户类型"),
        new("zh-HK", "ui.text.usertype.label", "用戶類型"),

        new("en-US", "ui.text.usertypecontainsspecialcharactersple.invalid", "User type contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.usertypecontainsspecialcharactersple.invalid", "ユーザータイプに特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.usertypecontainsspecialcharactersple.invalid", "用户类型包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.usertypecontainsspecialcharactersple.invalid", "用戶類型包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.userverifiedsigninuser.message", "User verified Sign inUser"),
        new("ja-JP", "ui.text.userverifiedsigninuser.message", "ユーザー情報の検証が完了しました ログインユーザー"),
        new("zh-CN", "ui.text.userverifiedsigninuser.message", "用户信息验证完成 登录用户"),
        new("zh-HK", "ui.text.userverifiedsigninuser.message", "用戶資訊驗證完成 登入用戶"),

        new("en-US", "ui.text.userverified.success", "User verified"),
        new("ja-JP", "ui.text.userverified.success", "ユーザー情報の検証が完了しました"),
        new("zh-CN", "ui.text.userverified.success", "用户信息验证完成"),
        new("zh-HK", "ui.text.userverified.success", "用戶資訊驗證完成"),
        new("en-US", "ui.text.version.message", "Version"),
        new("ja-JP", "ui.text.version.message", "バージョン"),
        new("zh-CN", "ui.text.version.message", "版本"),
        new("zh-HK", "ui.text.version.message", "版本"),

        new("en-US", "ui.text.versionversion.message", "Version {Version}"),
        new("ja-JP", "ui.text.versionversion.message", "バージョン {Version}"),
        new("zh-CN", "ui.text.versionversion.message", "版本 {Version}"),
        new("zh-HK", "ui.text.versionversion.message", "版本 {Version}"),
        new("en-US", "ui.text.videomemory.label", "Video memory"),
        new("ja-JP", "ui.text.videomemory.label", "ビデオメモリ"),
        new("zh-CN", "ui.text.videomemory.label", "显存"),
        new("zh-HK", "ui.text.videomemory.label", "顯存"),

        new("en-US", "ui.text.videoprocessor.label", "Processor"),
        new("ja-JP", "ui.text.videoprocessor.label", "プロセッサ"),
        new("zh-CN", "ui.text.videoprocessor.label", "处理器"),
        new("zh-HK", "ui.text.videoprocessor.label", "處理器"),

        new("en-US", "ui.text.viewdocumentation.menu", "Docs"),
        new("ja-JP", "ui.text.viewdocumentation.menu", "ドキュメント"),
        new("zh-CN", "ui.text.viewdocumentation.menu", "文档"),
        new("zh-HK", "ui.text.viewdocumentation.menu", "文件"),

        new("en-US", "ui.text.viewhelpdocumentation.hint", "Open the user manual"),
        new("ja-JP", "ui.text.viewhelpdocumentation.hint", "ユーザーマニュアルを開く"),
        new("zh-CN", "ui.text.viewhelpdocumentation.hint", "打开使用文档"),
        new("zh-HK", "ui.text.viewhelpdocumentation.hint", "開啟使用文件"),

        new("en-US", "ui.text.viewlicense.hint", "View the software license"),
        new("ja-JP", "ui.text.viewlicense.hint", "ソフトウェアライセンスを表示"),
        new("zh-CN", "ui.text.viewlicense.hint", "查看软件许可"),
        new("zh-HK", "ui.text.viewlicense.hint", "查看軟體許可"),

        new("en-US", "ui.text.viewlicense.menu", "License"),
        new("ja-JP", "ui.text.viewlicense.menu", "ライセンス"),
        new("zh-CN", "ui.text.viewlicense.menu", "许可"),
        new("zh-HK", "ui.text.viewlicense.menu", "許可"),

        new("en-US", "ui.text.viewsubdisplaydetails.message", "View Line details"),
        new("ja-JP", "ui.text.viewsubdisplaydetails.message", "明細行の明細を表示する"),
        new("zh-CN", "ui.text.viewsubdisplaydetails.message", "查看子表明细"),
        new("zh-HK", "ui.text.viewsubdisplaydetails.message", "查看子表明細"),

        new("en-US", "ui.text.volumelabel.label", "Volume label"),
        new("ja-JP", "ui.text.volumelabel.label", "ボリュームラベル"),
        new("zh-CN", "ui.text.volumelabel.label", "卷标"),
        new("zh-HK", "ui.text.volumelabel.label", "卷標"),

        new("en-US", "ui.text.welcome.label", "Welcome"),
        new("ja-JP", "ui.text.welcome.label", "ようこそ"),
        new("zh-CN", "ui.text.welcome.label", "欢迎"),
        new("zh-HK", "ui.text.welcome.label", "歡迎"),
        new("en-US", "ui.text.whethertogrant.confirm", "Granted"),
        new("ja-JP", "ui.text.whethertogrant.confirm", "付与済みかどうか"),
        new("zh-CN", "ui.text.whethertogrant.confirm", "是否授予"),
        new("zh-HK", "ui.text.whethertogrant.confirm", "是否授予"),

        new("en-US", "ui.text.wideningtablecolumnnotcompleted.error", "Widening {Table}.{Column} Not completed"),
        new("ja-JP", "ui.text.wideningtablecolumnnotcompleted.error", "{Table}.{Column}の幅広げが未完了"),
        new("zh-CN", "ui.text.wideningtablecolumnnotcompleted.error", "加宽 {Table}.{Column} 未完成"),
        new("zh-HK", "ui.text.wideningtablecolumnnotcompleted.error", "加寬 {Table}.{Column} 未完成"),

        new("en-US", "ui.text.widthandheightmustbepositive.message", "Width and height must be positive."),
        new("ja-JP", "ui.text.widthandheightmustbepositive.message", "幅と高さは正の値でなければなりません。"),
        new("zh-CN", "ui.text.widthandheightmustbepositive.message", "宽高必须为正。"),
        new("zh-HK", "ui.text.widthandheightmustbepositive.message", "寬高必須為正。"),

        new("en-US", "ui.text.windowscurrentlyloggedinuserdomainuserreadonly.hint", "Windows currently logged in user (domain\\user), read-only"),
        new("ja-JP", "ui.text.windowscurrentlyloggedinuserdomainuserreadonly.hint", "Windows の現在のログオンユーザー（ドメイン\\ユーザー）、読み取り専用"),
        new("zh-CN", "ui.text.windowscurrentlyloggedinuserdomainuserreadonly.hint", "Windows 当前登录用户（域\\用户），只读"),
        new("zh-HK", "ui.text.windowscurrentlyloggedinuserdomainuserreadonly.hint", "Windows 目前登入用戶（域\\用戶），只讀"),
        new("en-US", "ui.text.noengineeringchangenumberlineimportsynch.empty", "No engineering change number; Line import/synchronization is blocked."),
        new("ja-JP", "ui.text.noengineeringchangenumberlineimportsynch.empty", "設計変更番号がないため、明細行のインポート/同期はできません。"),
        new("zh-CN", "ui.text.noengineeringchangenumberlineimportsynch.empty", "没有设变号码，子表禁止导入/同步。"),
        new("zh-HK", "ui.text.noengineeringchangenumberlineimportsynch.empty", "沒有設變號碼，子表禁止匯入/同步。"),

        new("en-US", "ui.text.noengineeringchangenumberheaderimportsyn.empty", "No engineering change number; Header import/synchronization is blocked."),
        new("ja-JP", "ui.text.noengineeringchangenumberheaderimportsyn.empty", "設計変更番号がないため、ヘッダのインポート/同期はできません。"),
        new("zh-CN", "ui.text.noengineeringchangenumberheaderimportsyn.empty", "没有设变号码，主表禁止导入/同步。"),
        new("zh-HK", "ui.text.noengineeringchangenumberheaderimportsyn.empty", "沒有設變號碼，主表禁止匯入/同步。"),

        new("en-US", "ui.text.workingdirectory.hint", "Open import and backup directory settings"),
        new("ja-JP", "ui.text.workingdirectory.hint", "取込とバックアップディレクトリ設定を開く"),
        new("zh-CN", "ui.text.workingdirectory.hint", "打开导入与备份目录设置"),
        new("zh-HK", "ui.text.workingdirectory.hint", "開啟匯入與備份目錄設定"),

        new("en-US", "ui.text.workingdirectory.menu", "Directory"),
        new("ja-JP", "ui.text.workingdirectory.menu", "フォルダ"),
        new("zh-CN", "ui.text.workingdirectory.menu", "工作目录"),
        new("zh-HK", "ui.text.workingdirectory.menu", "工作目錄"),

        new("en-US", "ui.text.workingmodemodename.message", "Working mode: {modeName}"),
        new("ja-JP", "ui.text.workingmodemodename.message", "動作モード: {modeName}"),
        new("zh-CN", "ui.text.workingmodemodename.message", "工作模式：{modeName}"),
        new("zh-HK", "ui.text.workingmodemodename.message", "工作模式：{modeName}"),

        new("en-US", "ui.text.workingmodeworkmode.message", "Working mode: {workMode}"),
        new("ja-JP", "ui.text.workingmodeworkmode.message", "動作モード: {workMode}"),
        new("zh-CN", "ui.text.workingmodeworkmode.message", "工作模式：{workMode}"),
        new("zh-HK", "ui.text.workingmodeworkmode.message", "工作模式：{workMode}"),

        new("en-US", "ui.text.writerange.message", "Write range"),
        new("ja-JP", "ui.text.writerange.message", "書き込み範囲"),
        new("zh-CN", "ui.text.writerange.message", "写入范围"),
        new("zh-HK", "ui.text.writerange.message", "寫入范圍"),

        new("en-US", "ui.text.writestatistics.message", "Write statistics"),
        new("ja-JP", "ui.text.writestatistics.message", "統計の書き込み"),
        new("zh-CN", "ui.text.writestatistics.message", "写入统计"),
        new("zh-HK", "ui.text.writestatistics.message", "寫入統計"),

        new("en-US", "ui.text.writingtotaktwpfecntxtoperlogfailed.error", "Writing to Takt_Wpf_EcnTxt_OperLog failed"),
        new("ja-JP", "ui.text.writingtotaktwpfecntxtoperlogfailed.error", "Takt_Wpf_EcnTxt_OperLogへの書き込みに失敗しました"),
        new("zh-CN", "ui.text.writingtotaktwpfecntxtoperlogfailed.error", "写入 Takt_Wpf_EcnTxt_OperLog 失败"),
        new("zh-HK", "ui.text.writingtotaktwpfecntxtoperlogfailed.error", "寫入 Takt_Wpf_EcnTxt_OperLog 失敗"),

        new("en-US", "ui.text.xlsx.message", "Only xlsx files can be imported."),
        new("ja-JP", "ui.text.xlsx.message", "xlsx ファイルのみインポートできます。"),
        new("zh-CN", "ui.text.xlsx.message", "只支持导入 xlsx 文件。"),
        new("zh-HK", "ui.text.xlsx.message", "只支援匯入 xlsx 檔案。"),

        new("en-US", "ui.text.yes.label", "Yes"),
        new("ja-JP", "ui.text.yes.label", "はい"),
        new("zh-CN", "ui.text.yes.label", "是"),
        new("zh-HK", "ui.text.yes.label", "是"),

        new("en-US", "ui.text.yes.message", "Yes"),
        new("ja-JP", "ui.text.yes.message", "はい"),
        new("zh-CN", "ui.text.yes.message", "是"),
        new("zh-HK", "ui.text.yes.message", "是"),

        new("en-US", "ui.text.yyyymmdd8.invalid", "Release date (yyyyMMdd) cannot exceed 8 characters"),
        new("ja-JP", "ui.text.yyyymmdd8.invalid", "発行日（yyyyMMdd）は8文字を超えることはできません"),
        new("zh-CN", "ui.text.yyyymmdd8.invalid", "发行日期（yyyyMMdd）长度不能超过8个字符"),
        new("zh-HK", "ui.text.yyyymmdd8.invalid", "發行日期（yyyyMMdd）長度不能超過8個字元"),

    ];

    /// <summary>
    /// 生成界面翻译种子。
    /// </summary>
    /// <param name="startSort">
    /// 起始排序号。
    /// </param>
    /// <returns>
    /// 四语言翻译行。
    /// </returns>
    public static IReadOnlyList<TaktEcnTxtTranslation> Rows(int startSort)
    {
        var rows = new List<TaktEcnTxtTranslation>();
        var sort = startSort;
        foreach (var item in Texts)
            rows.Add(Row(item.CultureCode, item.Key, item.Value, sort++));

        return rows;
    }

    /// <summary>
    /// 构造一条翻译种子。
    /// </summary>
    /// <param name="cultureCode">
    /// 语言代码。
    /// </param>
    /// <param name="transKey">
    /// 翻译键。
    /// </param>
    /// <param name="transValue">
    /// 翻译值。
    /// </param>
    /// <param name="sortOrder">
    /// 排序号。
    /// </param>
    /// <returns>
    /// 翻译实体行。
    /// </returns>
    private static TaktEcnTxtTranslation Row(string cultureCode, string transKey, string transValue, int sortOrder) =>
        new()
        {
            CultureCode = cultureCode,
            TransKey = transKey,
            TransValue = transValue,
            Module = "Ui",
            Description = "界面文案",
            SortOrder = sortOrder
        };
}

/// <summary>
/// 一条界面翻译种子。
/// </summary>
/// <param name="CultureCode">
/// 语言代码。
/// </param>
/// <param name="Key">
/// 翻译键。
/// </param>
/// <param name="Value">
/// 译文。
/// </param>
internal readonly record struct TaktUiText(string CultureCode, string Key, string Value);
