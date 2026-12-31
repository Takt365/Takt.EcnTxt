// ========================================
// 项目名称：节拍·Takt.EcnTxt
// 命名空间：Takt.Models.Constants
// 文件名称：TaktEntityCatalog.cs
// 创建时间：2026-12-20
// 创建人：Takt365(Cursor AI)
// 功能描述：实体表、字段与字典四语言种子目录。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Entities.Auth;

namespace Takt.Models.Constants;

/// <summary>
/// 实体翻译种子目录。
/// </summary>
/// <remarks>
/// 每条依次给出语言代码、翻译键、译文。
/// 同一翻译键按 en-US、ja-JP、zh-CN、zh-HK 连续四行。
/// TransKey 使用 entity.table.*、entity.field.*、entity.user.*、entity.role.*、dict.*、culture.name.*。
/// </remarks>
public static class TaktEntityCatalog
{
    /// <summary>
    /// 实体翻译种子行。
    /// </summary>
    private static readonly TaktEntityText[] Texts =
    [
        new("en-US", "entity.table.takt_wpf_ecntxt_loginlog", "Login log table", "Entity", "TaktEcnTxtLoginLog"),
        new("ja-JP", "entity.table.takt_wpf_ecntxt_loginlog", "ログインログテーブル", "Entity", "TaktEcnTxtLoginLog"),
        new("zh-CN", "entity.table.takt_wpf_ecntxt_loginlog", "登录日志表", "Entity", "TaktEcnTxtLoginLog"),
        new("zh-HK", "entity.table.takt_wpf_ecntxt_loginlog", "登入日誌表", "Entity", "TaktEcnTxtLoginLog"),

        new("en-US", "entity.field.takt_wpf_ecntxt_loginlog.usercode", "Login user", "Entity", "TaktEcnTxtLoginLog.UserCode"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_loginlog.usercode", "ログインユーザー", "Entity", "TaktEcnTxtLoginLog.UserCode"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_loginlog.usercode", "登录用户", "Entity", "TaktEcnTxtLoginLog.UserCode"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_loginlog.usercode", "登入用戶", "Entity", "TaktEcnTxtLoginLog.UserCode"),

        new("en-US", "entity.field.takt_wpf_ecntxt_loginlog.systemuser", "System user", "Entity", "TaktEcnTxtLoginLog.SystemUser"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_loginlog.systemuser", "システムユーザー", "Entity", "TaktEcnTxtLoginLog.SystemUser"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_loginlog.systemuser", "系统用户", "Entity", "TaktEcnTxtLoginLog.SystemUser"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_loginlog.systemuser", "系統用戶", "Entity", "TaktEcnTxtLoginLog.SystemUser"),

        new("en-US", "entity.field.takt_wpf_ecntxt_loginlog.logintype", "Login type", "Entity", "TaktEcnTxtLoginLog.LoginType"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_loginlog.logintype", "ログイン種別", "Entity", "TaktEcnTxtLoginLog.LoginType"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_loginlog.logintype", "登录类型", "Entity", "TaktEcnTxtLoginLog.LoginType"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_loginlog.logintype", "登入類型", "Entity", "TaktEcnTxtLoginLog.LoginType"),

        new("en-US", "entity.field.takt_wpf_ecntxt_loginlog.loginstatus", "Login result", "Entity", "TaktEcnTxtLoginLog.LoginStatus"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_loginlog.loginstatus", "ログイン結果", "Entity", "TaktEcnTxtLoginLog.LoginStatus"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_loginlog.loginstatus", "登录结果", "Entity", "TaktEcnTxtLoginLog.LoginStatus"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_loginlog.loginstatus", "登入結果", "Entity", "TaktEcnTxtLoginLog.LoginStatus"),

        new("en-US", "entity.field.takt_wpf_ecntxt_loginlog.loginmessage", "Login message", "Entity", "TaktEcnTxtLoginLog.LoginMessage"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_loginlog.loginmessage", "ログインメッセージ", "Entity", "TaktEcnTxtLoginLog.LoginMessage"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_loginlog.loginmessage", "登录消息", "Entity", "TaktEcnTxtLoginLog.LoginMessage"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_loginlog.loginmessage", "登入訊息", "Entity", "TaktEcnTxtLoginLog.LoginMessage"),

        new("en-US", "entity.field.takt_wpf_ecntxt_loginlog.loginip", "Login IP", "Entity", "TaktEcnTxtLoginLog.LoginIp"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_loginlog.loginip", "ログインIP", "Entity", "TaktEcnTxtLoginLog.LoginIp"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_loginlog.loginip", "登录 IP", "Entity", "TaktEcnTxtLoginLog.LoginIp"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_loginlog.loginip", "登入 IP", "Entity", "TaktEcnTxtLoginLog.LoginIp"),

        new("en-US", "entity.field.takt_wpf_ecntxt_loginlog.loginat", "Login time", "Entity", "TaktEcnTxtLoginLog.LoginAt"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_loginlog.loginat", "ログイン日時", "Entity", "TaktEcnTxtLoginLog.LoginAt"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_loginlog.loginat", "登录时间", "Entity", "TaktEcnTxtLoginLog.LoginAt"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_loginlog.loginat", "登入時間", "Entity", "TaktEcnTxtLoginLog.LoginAt"),

        new("en-US", "entity.field.takt_wpf_ecntxt_loginlog.logoutat", "Logout time", "Entity", "TaktEcnTxtLoginLog.LogoutAt"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_loginlog.logoutat", "ログアウト日時", "Entity", "TaktEcnTxtLoginLog.LogoutAt"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_loginlog.logoutat", "退出时间", "Entity", "TaktEcnTxtLoginLog.LogoutAt"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_loginlog.logoutat", "登出時間", "Entity", "TaktEcnTxtLoginLog.LogoutAt"),

        new("en-US", "entity.field.takt_wpf_ecntxt_loginlog.sessionid", "Session ID", "Entity", "TaktEcnTxtLoginLog.SessionId"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_loginlog.sessionid", "セッションID", "Entity", "TaktEcnTxtLoginLog.SessionId"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_loginlog.sessionid", "会话标识", "Entity", "TaktEcnTxtLoginLog.SessionId"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_loginlog.sessionid", "會話標識", "Entity", "TaktEcnTxtLoginLog.SessionId"),

        new("en-US", "entity.field.takt_wpf_ecntxt_loginlog.elapsedms", "Elapsed milliseconds", "Entity", "TaktEcnTxtLoginLog.ElapsedMs"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_loginlog.elapsedms", "所要時間（ミリ秒）", "Entity", "TaktEcnTxtLoginLog.ElapsedMs"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_loginlog.elapsedms", "耗时毫秒", "Entity", "TaktEcnTxtLoginLog.ElapsedMs"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_loginlog.elapsedms", "耗時毫秒", "Entity", "TaktEcnTxtLoginLog.ElapsedMs"),

        new("en-US", "entity.field.takt_wpf_ecntxt_loginlog.hostname", "Host name", "Entity", "TaktEcnTxtLoginLog.HostName"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_loginlog.hostname", "ホスト名", "Entity", "TaktEcnTxtLoginLog.HostName"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_loginlog.hostname", "主机名", "Entity", "TaktEcnTxtLoginLog.HostName"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_loginlog.hostname", "主機名", "Entity", "TaktEcnTxtLoginLog.HostName"),

        new("en-US", "entity.field.takt_wpf_ecntxt_loginlog.macaddr", "MAC address", "Entity", "TaktEcnTxtLoginLog.MacAddr"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_loginlog.macaddr", "MACアドレス", "Entity", "TaktEcnTxtLoginLog.MacAddr"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_loginlog.macaddr", "MAC 地址", "Entity", "TaktEcnTxtLoginLog.MacAddr"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_loginlog.macaddr", "MAC 地址", "Entity", "TaktEcnTxtLoginLog.MacAddr"),

        new("en-US", "entity.field.takt_wpf_ecntxt_loginlog.cpuid", "CPUID", "Entity", "TaktEcnTxtLoginLog.CpuId"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_loginlog.cpuid", "CPUID", "Entity", "TaktEcnTxtLoginLog.CpuId"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_loginlog.cpuid", "CPUID", "Entity", "TaktEcnTxtLoginLog.CpuId"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_loginlog.cpuid", "CPUID", "Entity", "TaktEcnTxtLoginLog.CpuId"),

        new("en-US", "entity.field.takt_wpf_ecntxt_loginlog.machinename", "Machine name", "Entity", "TaktEcnTxtLoginLog.MachineName"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_loginlog.machinename", "マシン名", "Entity", "TaktEcnTxtLoginLog.MachineName"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_loginlog.machinename", "机器名", "Entity", "TaktEcnTxtLoginLog.MachineName"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_loginlog.machinename", "機器名", "Entity", "TaktEcnTxtLoginLog.MachineName"),

        new("en-US", "entity.field.takt_wpf_ecntxt_loginlog.systeminfo", "Operating system", "Entity", "TaktEcnTxtLoginLog.SystemInfo"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_loginlog.systeminfo", "オペレーティングシステム", "Entity", "TaktEcnTxtLoginLog.SystemInfo"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_loginlog.systeminfo", "操作系统", "Entity", "TaktEcnTxtLoginLog.SystemInfo"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_loginlog.systeminfo", "作業系統", "Entity", "TaktEcnTxtLoginLog.SystemInfo"),

        new("en-US", "entity.field.takt_wpf_ecntxt_loginlog.osuiculture", "System language", "Entity", "TaktEcnTxtLoginLog.OsUiCulture"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_loginlog.osuiculture", "システム言語", "Entity", "TaktEcnTxtLoginLog.OsUiCulture"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_loginlog.osuiculture", "系统语言", "Entity", "TaktEcnTxtLoginLog.OsUiCulture"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_loginlog.osuiculture", "系統語言", "Entity", "TaktEcnTxtLoginLog.OsUiCulture"),

        new("en-US", "entity.field.takt_wpf_ecntxt_loginlog.framework", "Framework", "Entity", "TaktEcnTxtLoginLog.Framework"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_loginlog.framework", "フレームワーク", "Entity", "TaktEcnTxtLoginLog.Framework"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_loginlog.framework", "运行框架", "Entity", "TaktEcnTxtLoginLog.Framework"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_loginlog.framework", "執行框架", "Entity", "TaktEcnTxtLoginLog.Framework"),

        new("en-US", "entity.field.takt_wpf_ecntxt_loginlog.appversion", "App version", "Entity", "TaktEcnTxtLoginLog.AppVersion"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_loginlog.appversion", "アプリバージョン", "Entity", "TaktEcnTxtLoginLog.AppVersion"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_loginlog.appversion", "程序版本", "Entity", "TaktEcnTxtLoginLog.AppVersion"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_loginlog.appversion", "程式版本", "Entity", "TaktEcnTxtLoginLog.AppVersion"),

        new("en-US", "entity.field.takt_wpf_ecntxt_loginlog.id", "Primary key ID", "Entity", "TaktEcnTxtLoginLog.Id"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_loginlog.id", "主キーID", "Entity", "TaktEcnTxtLoginLog.Id"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_loginlog.id", "主键 Id", "Entity", "TaktEcnTxtLoginLog.Id"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_loginlog.id", "主鍵 Id", "Entity", "TaktEcnTxtLoginLog.Id"),

        new("en-US", "entity.field.takt_wpf_ecntxt_loginlog.extfield", "Extra field", "Entity", "TaktEcnTxtLoginLog.ExtField"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_loginlog.extfield", "拡張フィールド", "Entity", "TaktEcnTxtLoginLog.ExtField"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_loginlog.extfield", "扩展字段", "Entity", "TaktEcnTxtLoginLog.ExtField"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_loginlog.extfield", "擴展欄位", "Entity", "TaktEcnTxtLoginLog.ExtField"),

        new("en-US", "entity.field.takt_wpf_ecntxt_loginlog.remark", "Remark", "Entity", "TaktEcnTxtLoginLog.Remark"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_loginlog.remark", "備考", "Entity", "TaktEcnTxtLoginLog.Remark"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_loginlog.remark", "备注", "Entity", "TaktEcnTxtLoginLog.Remark"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_loginlog.remark", "備註", "Entity", "TaktEcnTxtLoginLog.Remark"),

        new("en-US", "entity.field.takt_wpf_ecntxt_loginlog.createdby", "Creator", "Entity", "TaktEcnTxtLoginLog.CreatedBy"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_loginlog.createdby", "作成者", "Entity", "TaktEcnTxtLoginLog.CreatedBy"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_loginlog.createdby", "创建人", "Entity", "TaktEcnTxtLoginLog.CreatedBy"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_loginlog.createdby", "建立人", "Entity", "TaktEcnTxtLoginLog.CreatedBy"),

        new("en-US", "entity.field.takt_wpf_ecntxt_loginlog.createdipaddr", "Created IP", "Entity", "TaktEcnTxtLoginLog.CreatedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_loginlog.createdipaddr", "作成IP", "Entity", "TaktEcnTxtLoginLog.CreatedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_loginlog.createdipaddr", "创建 IP", "Entity", "TaktEcnTxtLoginLog.CreatedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_loginlog.createdipaddr", "建立 IP", "Entity", "TaktEcnTxtLoginLog.CreatedIpAddr"),

        new("en-US", "entity.field.takt_wpf_ecntxt_loginlog.createdat", "Creation Time", "Entity", "TaktEcnTxtLoginLog.CreatedAt"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_loginlog.createdat", "作成時間", "Entity", "TaktEcnTxtLoginLog.CreatedAt"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_loginlog.createdat", "创建时间", "Entity", "TaktEcnTxtLoginLog.CreatedAt"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_loginlog.createdat", "建立時間", "Entity", "TaktEcnTxtLoginLog.CreatedAt"),

        new("en-US", "entity.field.takt_wpf_ecntxt_loginlog.updatedby", "Updater", "Entity", "TaktEcnTxtLoginLog.UpdatedBy"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_loginlog.updatedby", "更新者", "Entity", "TaktEcnTxtLoginLog.UpdatedBy"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_loginlog.updatedby", "更新人", "Entity", "TaktEcnTxtLoginLog.UpdatedBy"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_loginlog.updatedby", "更新人", "Entity", "TaktEcnTxtLoginLog.UpdatedBy"),

        new("en-US", "entity.field.takt_wpf_ecntxt_loginlog.updatedipaddr", "Update IP", "Entity", "TaktEcnTxtLoginLog.UpdatedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_loginlog.updatedipaddr", "IPの更新", "Entity", "TaktEcnTxtLoginLog.UpdatedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_loginlog.updatedipaddr", "更新IP", "Entity", "TaktEcnTxtLoginLog.UpdatedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_loginlog.updatedipaddr", "更新IP", "Entity", "TaktEcnTxtLoginLog.UpdatedIpAddr"),

        new("en-US", "entity.field.takt_wpf_ecntxt_loginlog.updatedat", "Update time", "Entity", "TaktEcnTxtLoginLog.UpdatedAt"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_loginlog.updatedat", "更新時間", "Entity", "TaktEcnTxtLoginLog.UpdatedAt"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_loginlog.updatedat", "更新时间", "Entity", "TaktEcnTxtLoginLog.UpdatedAt"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_loginlog.updatedat", "更新時間", "Entity", "TaktEcnTxtLoginLog.UpdatedAt"),

        new("en-US", "entity.field.takt_wpf_ecntxt_loginlog.isdeleted", "Deleted", "Entity", "TaktEcnTxtLoginLog.IsDeleted"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_loginlog.isdeleted", "削除済み", "Entity", "TaktEcnTxtLoginLog.IsDeleted"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_loginlog.isdeleted", "是否删除", "Entity", "TaktEcnTxtLoginLog.IsDeleted"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_loginlog.isdeleted", "是否刪除", "Entity", "TaktEcnTxtLoginLog.IsDeleted"),

        new("en-US", "entity.field.takt_wpf_ecntxt_loginlog.deletedby", "Deleted by", "Entity", "TaktEcnTxtLoginLog.DeletedBy"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_loginlog.deletedby", "削除者", "Entity", "TaktEcnTxtLoginLog.DeletedBy"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_loginlog.deletedby", "删除人", "Entity", "TaktEcnTxtLoginLog.DeletedBy"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_loginlog.deletedby", "刪除人", "Entity", "TaktEcnTxtLoginLog.DeletedBy"),

        new("en-US", "entity.field.takt_wpf_ecntxt_loginlog.deletedipaddr", "Delete IP", "Entity", "TaktEcnTxtLoginLog.DeletedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_loginlog.deletedipaddr", "IPを削除する", "Entity", "TaktEcnTxtLoginLog.DeletedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_loginlog.deletedipaddr", "删除IP", "Entity", "TaktEcnTxtLoginLog.DeletedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_loginlog.deletedipaddr", "刪除IP", "Entity", "TaktEcnTxtLoginLog.DeletedIpAddr"),

        new("en-US", "entity.field.takt_wpf_ecntxt_loginlog.deletedat", "Delete time", "Entity", "TaktEcnTxtLoginLog.DeletedAt"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_loginlog.deletedat", "削除日時", "Entity", "TaktEcnTxtLoginLog.DeletedAt"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_loginlog.deletedat", "删除时间", "Entity", "TaktEcnTxtLoginLog.DeletedAt"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_loginlog.deletedat", "刪除時間", "Entity", "TaktEcnTxtLoginLog.DeletedAt"),

        new("en-US", "entity.table.takt_wpf_ecntxt_runlog", "Run log table", "Entity", "TaktEcnTxtRunLog"),
        new("ja-JP", "entity.table.takt_wpf_ecntxt_runlog", "実行ログテーブル", "Entity", "TaktEcnTxtRunLog"),
        new("zh-CN", "entity.table.takt_wpf_ecntxt_runlog", "执行日志表", "Entity", "TaktEcnTxtRunLog"),
        new("zh-HK", "entity.table.takt_wpf_ecntxt_runlog", "執行日誌表", "Entity", "TaktEcnTxtRunLog"),

        new("en-US", "entity.field.takt_wpf_ecntxt_runlog.loggedat", "Log time", "Entity", "TaktEcnTxtRunLog.LoggedAt"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_runlog.loggedat", "ログ日時", "Entity", "TaktEcnTxtRunLog.LoggedAt"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_runlog.loggedat", "日志时间", "Entity", "TaktEcnTxtRunLog.LoggedAt"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_runlog.loggedat", "日誌時間", "Entity", "TaktEcnTxtRunLog.LoggedAt"),

        new("en-US", "entity.field.takt_wpf_ecntxt_runlog.loglevel", "Log level", "Entity", "TaktEcnTxtRunLog.LogLevel"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_runlog.loglevel", "ログレベル", "Entity", "TaktEcnTxtRunLog.LogLevel"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_runlog.loglevel", "日志级别", "Entity", "TaktEcnTxtRunLog.LogLevel"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_runlog.loglevel", "日誌級別", "Entity", "TaktEcnTxtRunLog.LogLevel"),

        new("en-US", "entity.field.takt_wpf_ecntxt_runlog.logsource", "Log source", "Entity", "TaktEcnTxtRunLog.LogSource"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_runlog.logsource", "ログ出力元", "Entity", "TaktEcnTxtRunLog.LogSource"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_runlog.logsource", "日志来源", "Entity", "TaktEcnTxtRunLog.LogSource"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_runlog.logsource", "日誌來源", "Entity", "TaktEcnTxtRunLog.LogSource"),

        new("en-US", "entity.field.takt_wpf_ecntxt_runlog.logmessage", "Log content", "Entity", "TaktEcnTxtRunLog.LogMessage"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_runlog.logmessage", "ログ内容", "Entity", "TaktEcnTxtRunLog.LogMessage"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_runlog.logmessage", "日志内容", "Entity", "TaktEcnTxtRunLog.LogMessage"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_runlog.logmessage", "日誌內容", "Entity", "TaktEcnTxtRunLog.LogMessage"),

        new("en-US", "entity.field.takt_wpf_ecntxt_runlog.exceptiontext", "Exception", "Entity", "TaktEcnTxtRunLog.ExceptionText"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_runlog.exceptiontext", "例外情報", "Entity", "TaktEcnTxtRunLog.ExceptionText"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_runlog.exceptiontext", "异常信息", "Entity", "TaktEcnTxtRunLog.ExceptionText"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_runlog.exceptiontext", "異常資訊", "Entity", "TaktEcnTxtRunLog.ExceptionText"),

        new("en-US", "entity.field.takt_wpf_ecntxt_runlog.usercode", "Login user", "Entity", "TaktEcnTxtRunLog.UserCode"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_runlog.usercode", "ログインユーザー", "Entity", "TaktEcnTxtRunLog.UserCode"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_runlog.usercode", "登录用户", "Entity", "TaktEcnTxtRunLog.UserCode"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_runlog.usercode", "登入用戶", "Entity", "TaktEcnTxtRunLog.UserCode"),

        new("en-US", "entity.field.takt_wpf_ecntxt_runlog.sessionid", "Session ID", "Entity", "TaktEcnTxtRunLog.SessionId"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_runlog.sessionid", "セッションID", "Entity", "TaktEcnTxtRunLog.SessionId"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_runlog.sessionid", "会话标识", "Entity", "TaktEcnTxtRunLog.SessionId"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_runlog.sessionid", "會話標識", "Entity", "TaktEcnTxtRunLog.SessionId"),

        new("en-US", "entity.field.takt_wpf_ecntxt_runlog.processid", "Process ID", "Entity", "TaktEcnTxtRunLog.ProcessId"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_runlog.processid", "プロセスID", "Entity", "TaktEcnTxtRunLog.ProcessId"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_runlog.processid", "进程 ID", "Entity", "TaktEcnTxtRunLog.ProcessId"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_runlog.processid", "處理程序 ID", "Entity", "TaktEcnTxtRunLog.ProcessId"),

        new("en-US", "entity.field.takt_wpf_ecntxt_runlog.threadid", "Thread ID", "Entity", "TaktEcnTxtRunLog.ThreadId"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_runlog.threadid", "スレッドID", "Entity", "TaktEcnTxtRunLog.ThreadId"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_runlog.threadid", "线程 ID", "Entity", "TaktEcnTxtRunLog.ThreadId"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_runlog.threadid", "執行緒 ID", "Entity", "TaktEcnTxtRunLog.ThreadId"),

        new("en-US", "entity.field.takt_wpf_ecntxt_runlog.logip", "Local IP", "Entity", "TaktEcnTxtRunLog.LogIp"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_runlog.logip", "ローカルIP", "Entity", "TaktEcnTxtRunLog.LogIp"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_runlog.logip", "本机 IP", "Entity", "TaktEcnTxtRunLog.LogIp"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_runlog.logip", "本機 IP", "Entity", "TaktEcnTxtRunLog.LogIp"),

        new("en-US", "entity.field.takt_wpf_ecntxt_runlog.machinename", "Machine name", "Entity", "TaktEcnTxtRunLog.MachineName"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_runlog.machinename", "マシン名", "Entity", "TaktEcnTxtRunLog.MachineName"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_runlog.machinename", "机器名", "Entity", "TaktEcnTxtRunLog.MachineName"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_runlog.machinename", "機器名", "Entity", "TaktEcnTxtRunLog.MachineName"),

        new("en-US", "entity.field.takt_wpf_ecntxt_runlog.appversion", "App version", "Entity", "TaktEcnTxtRunLog.AppVersion"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_runlog.appversion", "アプリバージョン", "Entity", "TaktEcnTxtRunLog.AppVersion"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_runlog.appversion", "程序版本", "Entity", "TaktEcnTxtRunLog.AppVersion"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_runlog.appversion", "程式版本", "Entity", "TaktEcnTxtRunLog.AppVersion"),

        new("en-US", "entity.field.takt_wpf_ecntxt_runlog.id", "Primary key ID", "Entity", "TaktEcnTxtRunLog.Id"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_runlog.id", "主キーID", "Entity", "TaktEcnTxtRunLog.Id"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_runlog.id", "主键 Id", "Entity", "TaktEcnTxtRunLog.Id"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_runlog.id", "主鍵 Id", "Entity", "TaktEcnTxtRunLog.Id"),

        new("en-US", "entity.field.takt_wpf_ecntxt_runlog.extfield", "Extra field", "Entity", "TaktEcnTxtRunLog.ExtField"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_runlog.extfield", "拡張フィールド", "Entity", "TaktEcnTxtRunLog.ExtField"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_runlog.extfield", "扩展字段", "Entity", "TaktEcnTxtRunLog.ExtField"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_runlog.extfield", "擴展欄位", "Entity", "TaktEcnTxtRunLog.ExtField"),

        new("en-US", "entity.field.takt_wpf_ecntxt_runlog.remark", "Remark", "Entity", "TaktEcnTxtRunLog.Remark"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_runlog.remark", "備考", "Entity", "TaktEcnTxtRunLog.Remark"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_runlog.remark", "备注", "Entity", "TaktEcnTxtRunLog.Remark"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_runlog.remark", "備註", "Entity", "TaktEcnTxtRunLog.Remark"),

        new("en-US", "entity.field.takt_wpf_ecntxt_runlog.createdby", "Creator", "Entity", "TaktEcnTxtRunLog.CreatedBy"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_runlog.createdby", "作成者", "Entity", "TaktEcnTxtRunLog.CreatedBy"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_runlog.createdby", "创建人", "Entity", "TaktEcnTxtRunLog.CreatedBy"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_runlog.createdby", "建立人", "Entity", "TaktEcnTxtRunLog.CreatedBy"),

        new("en-US", "entity.field.takt_wpf_ecntxt_runlog.createdipaddr", "Created IP", "Entity", "TaktEcnTxtRunLog.CreatedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_runlog.createdipaddr", "作成IP", "Entity", "TaktEcnTxtRunLog.CreatedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_runlog.createdipaddr", "创建 IP", "Entity", "TaktEcnTxtRunLog.CreatedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_runlog.createdipaddr", "建立 IP", "Entity", "TaktEcnTxtRunLog.CreatedIpAddr"),

        new("en-US", "entity.field.takt_wpf_ecntxt_runlog.createdat", "Creation Time", "Entity", "TaktEcnTxtRunLog.CreatedAt"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_runlog.createdat", "作成時間", "Entity", "TaktEcnTxtRunLog.CreatedAt"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_runlog.createdat", "创建时间", "Entity", "TaktEcnTxtRunLog.CreatedAt"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_runlog.createdat", "建立時間", "Entity", "TaktEcnTxtRunLog.CreatedAt"),

        new("en-US", "entity.field.takt_wpf_ecntxt_runlog.updatedby", "Updater", "Entity", "TaktEcnTxtRunLog.UpdatedBy"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_runlog.updatedby", "更新者", "Entity", "TaktEcnTxtRunLog.UpdatedBy"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_runlog.updatedby", "更新人", "Entity", "TaktEcnTxtRunLog.UpdatedBy"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_runlog.updatedby", "更新人", "Entity", "TaktEcnTxtRunLog.UpdatedBy"),

        new("en-US", "entity.field.takt_wpf_ecntxt_runlog.updatedipaddr", "Update IP", "Entity", "TaktEcnTxtRunLog.UpdatedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_runlog.updatedipaddr", "IPの更新", "Entity", "TaktEcnTxtRunLog.UpdatedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_runlog.updatedipaddr", "更新IP", "Entity", "TaktEcnTxtRunLog.UpdatedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_runlog.updatedipaddr", "更新IP", "Entity", "TaktEcnTxtRunLog.UpdatedIpAddr"),

        new("en-US", "entity.field.takt_wpf_ecntxt_runlog.updatedat", "Update time", "Entity", "TaktEcnTxtRunLog.UpdatedAt"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_runlog.updatedat", "更新時間", "Entity", "TaktEcnTxtRunLog.UpdatedAt"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_runlog.updatedat", "更新时间", "Entity", "TaktEcnTxtRunLog.UpdatedAt"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_runlog.updatedat", "更新時間", "Entity", "TaktEcnTxtRunLog.UpdatedAt"),

        new("en-US", "entity.field.takt_wpf_ecntxt_runlog.isdeleted", "Deleted", "Entity", "TaktEcnTxtRunLog.IsDeleted"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_runlog.isdeleted", "削除済み", "Entity", "TaktEcnTxtRunLog.IsDeleted"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_runlog.isdeleted", "是否删除", "Entity", "TaktEcnTxtRunLog.IsDeleted"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_runlog.isdeleted", "是否刪除", "Entity", "TaktEcnTxtRunLog.IsDeleted"),

        new("en-US", "entity.field.takt_wpf_ecntxt_runlog.deletedby", "Deleted by", "Entity", "TaktEcnTxtRunLog.DeletedBy"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_runlog.deletedby", "削除者", "Entity", "TaktEcnTxtRunLog.DeletedBy"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_runlog.deletedby", "删除人", "Entity", "TaktEcnTxtRunLog.DeletedBy"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_runlog.deletedby", "刪除人", "Entity", "TaktEcnTxtRunLog.DeletedBy"),

        new("en-US", "entity.field.takt_wpf_ecntxt_runlog.deletedipaddr", "Delete IP", "Entity", "TaktEcnTxtRunLog.DeletedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_runlog.deletedipaddr", "IPを削除する", "Entity", "TaktEcnTxtRunLog.DeletedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_runlog.deletedipaddr", "删除IP", "Entity", "TaktEcnTxtRunLog.DeletedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_runlog.deletedipaddr", "刪除IP", "Entity", "TaktEcnTxtRunLog.DeletedIpAddr"),

        new("en-US", "entity.field.takt_wpf_ecntxt_runlog.deletedat", "Delete time", "Entity", "TaktEcnTxtRunLog.DeletedAt"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_runlog.deletedat", "削除日時", "Entity", "TaktEcnTxtRunLog.DeletedAt"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_runlog.deletedat", "删除时间", "Entity", "TaktEcnTxtRunLog.DeletedAt"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_runlog.deletedat", "刪除時間", "Entity", "TaktEcnTxtRunLog.DeletedAt"),

        new("en-US", "entity.field.takt_wpf_ecntxt_operlog.opermodule", "Operation module", "Entity", "TaktEcnTxtOperLog.OperModule"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_operlog.opermodule", "操作モジュール", "Entity", "TaktEcnTxtOperLog.OperModule"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_operlog.opermodule", "操作模块", "Entity", "TaktEcnTxtOperLog.OperModule"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_operlog.opermodule", "操作模組", "Entity", "TaktEcnTxtOperLog.OperModule"),

        new("en-US", "entity.field.takt_wpf_ecntxt_operlog.operuser", "Operator", "Entity", "TaktEcnTxtOperLog.OperUser"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_operlog.operuser", "操作ユーザー", "Entity", "TaktEcnTxtOperLog.OperUser"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_operlog.operuser", "操作用户", "Entity", "TaktEcnTxtOperLog.OperUser"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_operlog.operuser", "操作用戶", "Entity", "TaktEcnTxtOperLog.OperUser"),

        new("en-US", "entity.field.takt_wpf_ecntxt_operlog.operip", "Operation IP", "Entity", "TaktEcnTxtOperLog.OperIp"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_operlog.operip", "操作IP", "Entity", "TaktEcnTxtOperLog.OperIp"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_operlog.operip", "操作 IP", "Entity", "TaktEcnTxtOperLog.OperIp"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_operlog.operip", "操作 IP", "Entity", "TaktEcnTxtOperLog.OperIp"),

        new("en-US", "entity.field.takt_wpf_ecntxt_operlog.opertime", "Operation time", "Entity", "TaktEcnTxtOperLog.OperTime"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_operlog.opertime", "操作日時", "Entity", "TaktEcnTxtOperLog.OperTime"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_operlog.opertime", "操作时间", "Entity", "TaktEcnTxtOperLog.OperTime"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_operlog.opertime", "操作時間", "Entity", "TaktEcnTxtOperLog.OperTime"),

        new("en-US", "dict.menutype.dir", "Directory", "Dict", "菜单类型"),
        new("ja-JP", "dict.menutype.dir", "ディレクトリ", "Dict", "菜单类型"),
        new("zh-CN", "dict.menutype.dir", "目录", "Dict", "菜单类型"),
        new("zh-HK", "dict.menutype.dir", "目錄", "Dict", "菜单类型"),

        new("en-US", "dict.menutype.btn", "Button", "Dict", "菜单类型"),
        new("ja-JP", "dict.menutype.btn", "ボタン", "Dict", "菜单类型"),
        new("zh-CN", "dict.menutype.btn", "按钮", "Dict", "菜单类型"),
        new("zh-HK", "dict.menutype.btn", "按鈕", "Dict", "菜单类型"),

        new("en-US", "dict.menutype.menu", "Menu", "Dict", "菜单类型"),
        new("ja-JP", "dict.menutype.menu", "メニュー", "Dict", "菜单类型"),
        new("zh-CN", "dict.menutype.menu", "菜单", "Dict", "菜单类型"),
        new("zh-HK", "dict.menutype.menu", "選單", "Dict", "菜单类型"),

        new("en-US", "dict.usertype.enduser", "End user", "Dict", "用户类型"),
        new("ja-JP", "dict.usertype.enduser", "エンドユーザー", "Dict", "用户类型"),
        new("zh-CN", "dict.usertype.enduser", "终端用户", "Dict", "用户类型"),
        new("zh-HK", "dict.usertype.enduser", "終端用戶", "Dict", "用户类型"),

        new("en-US", "dict.usertype.guest", "Guest user", "Dict", "用户类型"),
        new("ja-JP", "dict.usertype.guest", "ゲストユーザー", "Dict", "用户类型"),
        new("zh-CN", "dict.usertype.guest", "来宾用户", "Dict", "用户类型"),
        new("zh-HK", "dict.usertype.guest", "來賓用戶", "Dict", "用户类型"),

        new("en-US", "dict.usertype.super", "Super user", "Dict", "用户类型"),
        new("ja-JP", "dict.usertype.super", "スーパーユーザー", "Dict", "用户类型"),
        new("zh-CN", "dict.usertype.super", "超级用户", "Dict", "用户类型"),
        new("zh-HK", "dict.usertype.super", "超級用戶", "Dict", "用户类型"),

        new("en-US", "entity.field.pp_sapecn.createtime", "New date", "Entity", "TaktPpSapEcn.CreateTime"),
        new("ja-JP", "entity.field.pp_sapecn.createtime", "作成日", "Entity", "TaktPpSapEcn.CreateTime"),
        new("zh-CN", "entity.field.pp_sapecn.createtime", "新建日期", "Entity", "TaktPpSapEcn.CreateTime"),
        new("zh-HK", "entity.field.pp_sapecn.createtime", "新建日期", "Entity", "TaktPpSapEcn.CreateTime"),

        new("en-US", "entity.field.pp_sapecn.creator", "New", "Entity", "TaktPpSapEcn.Creator"),
        new("ja-JP", "entity.field.pp_sapecn.creator", "新規作成", "Entity", "TaktPpSapEcn.Creator"),
        new("zh-CN", "entity.field.pp_sapecn.creator", "新建", "Entity", "TaktPpSapEcn.Creator"),
        new("zh-HK", "entity.field.pp_sapecn.creator", "新建", "Entity", "TaktPpSapEcn.Creator"),

        new("en-US", "entity.field.pp_sapecn.d_sap_zpabd_z001", "Ecn number", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z001"),
        new("ja-JP", "entity.field.pp_sapecn.d_sap_zpabd_z001", "設変番号", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z001"),
        new("zh-CN", "entity.field.pp_sapecn.d_sap_zpabd_z001", "设变号码", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z001"),
        new("zh-HK", "entity.field.pp_sapecn.d_sap_zpabd_z001", "設變號碼", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z001"),

        new("en-US", "entity.field.pp_sapecn.d_sap_zpabd_z002", "Model", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z002"),
        new("ja-JP", "entity.field.pp_sapecn.d_sap_zpabd_z002", "機種", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z002"),
        new("zh-CN", "entity.field.pp_sapecn.d_sap_zpabd_z002", "机种", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z002"),
        new("zh-HK", "entity.field.pp_sapecn.d_sap_zpabd_z002", "機種", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z002"),

        new("en-US", "entity.field.pp_sapecn.d_sap_zpabd_z003", "Title", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z003"),
        new("ja-JP", "entity.field.pp_sapecn.d_sap_zpabd_z003", "タイトル", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z003"),
        new("zh-CN", "entity.field.pp_sapecn.d_sap_zpabd_z003", "标题", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z003"),
        new("zh-HK", "entity.field.pp_sapecn.d_sap_zpabd_z003", "標題", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z003"),

        new("en-US", "entity.field.pp_sapecn.d_sap_zpabd_z004", "Status", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z004"),
        new("ja-JP", "entity.field.pp_sapecn.d_sap_zpabd_z004", "状態", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z004"),
        new("zh-CN", "entity.field.pp_sapecn.d_sap_zpabd_z004", "状态", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z004"),
        new("zh-HK", "entity.field.pp_sapecn.d_sap_zpabd_z004", "狀態", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z004"),

        new("en-US", "entity.field.pp_sapecn.d_sap_zpabd_z005", "Release date", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z005"),
        new("ja-JP", "entity.field.pp_sapecn.d_sap_zpabd_z005", "発売日", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z005"),
        new("zh-CN", "entity.field.pp_sapecn.d_sap_zpabd_z005", "发行日期", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z005"),
        new("zh-HK", "entity.field.pp_sapecn.d_sap_zpabd_z005", "發行日期", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z005"),

        new("en-US", "entity.field.pp_sapecn.d_sap_zpabd_z006", "TCJ Responsible", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z006"),
        new("ja-JP", "entity.field.pp_sapecn.d_sap_zpabd_z006", "TCJ担当", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z006"),
        new("zh-CN", "entity.field.pp_sapecn.d_sap_zpabd_z006", "TCJ担当", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z006"),
        new("zh-HK", "entity.field.pp_sapecn.d_sap_zpabd_z006", "TCJ擔當", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z006"),

        new("en-US", "entity.field.pp_sapecn.d_sap_zpabd_z007", "TCJ dependency", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z007"),
        new("ja-JP", "entity.field.pp_sapecn.d_sap_zpabd_z007", "TCJ依存", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z007"),
        new("zh-CN", "entity.field.pp_sapecn.d_sap_zpabd_z007", "TCJ依赖", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z007"),
        new("zh-HK", "entity.field.pp_sapecn.d_sap_zpabd_z007", "TCJ依賴", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z007"),

        new("en-US", "entity.field.pp_sapecn.d_sap_zpabd_z008", "Ecn meeting", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z008"),
        new("ja-JP", "entity.field.pp_sapecn.d_sap_zpabd_z008", "設変会議", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z008"),
        new("zh-CN", "entity.field.pp_sapecn.d_sap_zpabd_z008", "设变会议", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z008"),
        new("zh-HK", "entity.field.pp_sapecn.d_sap_zpabd_z008", "設變會議", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z008"),

        new("en-US", "entity.field.pp_sapecn.d_sap_zpabd_z009", "PP number", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z009"),
        new("ja-JP", "entity.field.pp_sapecn.d_sap_zpabd_z009", "PP番号", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z009"),
        new("zh-CN", "entity.field.pp_sapecn.d_sap_zpabd_z009", "PP番号", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z009"),
        new("zh-HK", "entity.field.pp_sapecn.d_sap_zpabd_z009", "PP番號", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z009"),

        new("en-US", "entity.field.pp_sapecn.d_sap_zpabd_z010", "Technical notice", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z010"),
        new("ja-JP", "entity.field.pp_sapecn.d_sap_zpabd_z010", "技連書", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z010"),
        new("zh-CN", "entity.field.pp_sapecn.d_sap_zpabd_z010", "技联书", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z010"),
        new("zh-HK", "entity.field.pp_sapecn.d_sap_zpabd_z010", "技聯書", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z010"),

        new("en-US", "entity.field.pp_sapecn.d_sap_zpabd_z011", "Implementation", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z011"),
        new("ja-JP", "entity.field.pp_sapecn.d_sap_zpabd_z011", "実施", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z011"),
        new("zh-CN", "entity.field.pp_sapecn.d_sap_zpabd_z011", "实施", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z011"),
        new("zh-HK", "entity.field.pp_sapecn.d_sap_zpabd_z011", "實施", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z011"),

        new("en-US", "entity.field.pp_sapecn.d_sap_zpabd_z012", "Main reason for change", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z012"),
        new("ja-JP", "entity.field.pp_sapecn.d_sap_zpabd_z012", "主変更理由", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z012"),
        new("zh-CN", "entity.field.pp_sapecn.d_sap_zpabd_z012", "主变更理由", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z012"),
        new("zh-HK", "entity.field.pp_sapecn.d_sap_zpabd_z012", "主變更理由", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z012"),

        new("en-US", "entity.field.pp_sapecn.d_sap_zpabd_z013", "Reason for change", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z013"),
        new("ja-JP", "entity.field.pp_sapecn.d_sap_zpabd_z013", "二次変更理由", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z013"),
        new("zh-CN", "entity.field.pp_sapecn.d_sap_zpabd_z013", "次变更理由", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z013"),
        new("zh-HK", "entity.field.pp_sapecn.d_sap_zpabd_z013", "次變更理由", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z013"),

        new("en-US", "entity.field.pp_sapecn.d_sap_zpabd_z014", "Safety regulations", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z014"),
        new("ja-JP", "entity.field.pp_sapecn.d_sap_zpabd_z014", "安全規格", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z014"),
        new("zh-CN", "entity.field.pp_sapecn.d_sap_zpabd_z014", "安规", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z014"),
        new("zh-HK", "entity.field.pp_sapecn.d_sap_zpabd_z014", "安規", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z014"),

        new("en-US", "entity.field.pp_sapecn.d_sap_zpabd_z015", "Progress status", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z015"),
        new("ja-JP", "entity.field.pp_sapecn.d_sap_zpabd_z015", "進行状況", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z015"),
        new("zh-CN", "entity.field.pp_sapecn.d_sap_zpabd_z015", "进行状况", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z015"),
        new("zh-HK", "entity.field.pp_sapecn.d_sap_zpabd_z015", "進行狀況", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z015"),

        new("en-US", "entity.field.pp_sapecn.d_sap_zpabd_z016", "Flight management", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z016"),
        new("ja-JP", "entity.field.pp_sapecn.d_sap_zpabd_z016", "機番管理", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z016"),
        new("zh-CN", "entity.field.pp_sapecn.d_sap_zpabd_z016", "机番管理", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z016"),
        new("zh-HK", "entity.field.pp_sapecn.d_sap_zpabd_z016", "機番管理", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z016"),

        new("en-US", "entity.field.pp_sapecn.d_sap_zpabd_z017", "Customer acknowledges", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z017"),
        new("ja-JP", "entity.field.pp_sapecn.d_sap_zpabd_z017", "顧客承認", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z017"),
        new("zh-CN", "entity.field.pp_sapecn.d_sap_zpabd_z017", "客户承认", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z017"),
        new("zh-HK", "entity.field.pp_sapecn.d_sap_zpabd_z017", "客戶承認", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z017"),

        new("en-US", "entity.field.pp_sapecn.d_sap_zpabd_z018", "Service Manual Revision", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z018"),
        new("ja-JP", "entity.field.pp_sapecn.d_sap_zpabd_z018", "サービスマニュアル訂正", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z018"),
        new("zh-CN", "entity.field.pp_sapecn.d_sap_zpabd_z018", "服务手册订正", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z018"),
        new("zh-HK", "entity.field.pp_sapecn.d_sap_zpabd_z018", "服務手冊訂正", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z018"),

        new("en-US", "entity.field.pp_sapecn.d_sap_zpabd_z019", "User manual revision", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z019"),
        new("ja-JP", "entity.field.pp_sapecn.d_sap_zpabd_z019", "ユーザーマニュアル訂正", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z019"),
        new("zh-CN", "entity.field.pp_sapecn.d_sap_zpabd_z019", "用户手册订正", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z019"),
        new("zh-HK", "entity.field.pp_sapecn.d_sap_zpabd_z019", "用戶手冊訂正", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z019"),

        new("en-US", "entity.field.pp_sapecn.d_sap_zpabd_z020", "Revision of brochure", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z020"),
        new("ja-JP", "entity.field.pp_sapecn.d_sap_zpabd_z020", "パンフレット訂正", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z020"),
        new("zh-CN", "entity.field.pp_sapecn.d_sap_zpabd_z020", "宣传手册订正", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z020"),
        new("zh-HK", "entity.field.pp_sapecn.d_sap_zpabd_z020", "宣傳手冊訂正", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z020"),

        new("en-US", "entity.field.pp_sapecn.d_sap_zpabd_z021", "Standard book revision", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z021"),
        new("ja-JP", "entity.field.pp_sapecn.d_sap_zpabd_z021", "標準書訂正", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z021"),
        new("zh-CN", "entity.field.pp_sapecn.d_sap_zpabd_z021", "标准书订正", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z021"),
        new("zh-HK", "entity.field.pp_sapecn.d_sap_zpabd_z021", "標準書訂正", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z021"),

        new("en-US", "entity.field.pp_sapecn.d_sap_zpabd_z022", "Information release", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z022"),
        new("ja-JP", "entity.field.pp_sapecn.d_sap_zpabd_z022", "情報発行", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z022"),
        new("zh-CN", "entity.field.pp_sapecn.d_sap_zpabd_z022", "情报发行", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z022"),
        new("zh-HK", "entity.field.pp_sapecn.d_sap_zpabd_z022", "情報發行", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z022"),

        new("en-US", "entity.field.pp_sapecn.d_sap_zpabd_z023", "Cost Changes", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z023"),
        new("ja-JP", "entity.field.pp_sapecn.d_sap_zpabd_z023", "原価変動", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z023"),
        new("zh-CN", "entity.field.pp_sapecn.d_sap_zpabd_z023", "成本变动", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z023"),
        new("zh-HK", "entity.field.pp_sapecn.d_sap_zpabd_z023", "成本變動", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z023"),

        new("en-US", "entity.field.pp_sapecn.d_sap_zpabd_z024", "Cost Unit", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z024"),
        new("ja-JP", "entity.field.pp_sapecn.d_sap_zpabd_z024", "原価単位", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z024"),
        new("zh-CN", "entity.field.pp_sapecn.d_sap_zpabd_z024", "成本单位", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z024"),
        new("zh-HK", "entity.field.pp_sapecn.d_sap_zpabd_z024", "成本單位", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z024"),

        new("en-US", "entity.field.pp_sapecn.d_sap_zpabd_z025", "Mold modification cost", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z025"),
        new("ja-JP", "entity.field.pp_sapecn.d_sap_zpabd_z025", "金型改修費用", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z025"),
        new("zh-CN", "entity.field.pp_sapecn.d_sap_zpabd_z025", "模具改修费用", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z025"),
        new("zh-HK", "entity.field.pp_sapecn.d_sap_zpabd_z025", "模具改修費用", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z025"),

        new("en-US", "entity.field.pp_sapecn.d_sap_zpabd_z026", "Related drawings", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z026"),
        new("ja-JP", "entity.field.pp_sapecn.d_sap_zpabd_z026", "関連図面", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z026"),
        new("zh-CN", "entity.field.pp_sapecn.d_sap_zpabd_z026", "相关图纸", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z026"),
        new("zh-HK", "entity.field.pp_sapecn.d_sap_zpabd_z026", "相關圖紙", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z026"),

        new("en-US", "entity.field.pp_sapecn.d_sap_zpabd_z027", "Engineering change content", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z027"),
        new("ja-JP", "entity.field.pp_sapecn.d_sap_zpabd_z027", "設変内容", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z027"),
        new("zh-CN", "entity.field.pp_sapecn.d_sap_zpabd_z027", "设变内容", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z027"),
        new("zh-HK", "entity.field.pp_sapecn.d_sap_zpabd_z027", "設變內容", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z027"),

        new("en-US", "entity.field.pp_sapecn.guid", "Primary key GUID", "Entity", "TaktPpSapEcn.Guid"),
        new("ja-JP", "entity.field.pp_sapecn.guid", "主キーGUID", "Entity", "TaktPpSapEcn.Guid"),
        new("zh-CN", "entity.field.pp_sapecn.guid", "主键 GUID", "Entity", "TaktPpSapEcn.Guid"),
        new("zh-HK", "entity.field.pp_sapecn.guid", "主鍵 GUID", "Entity", "TaktPpSapEcn.Guid"),

        new("en-US", "entity.field.pp_sapecn.isdelete", "Delete Mark", "Entity", "TaktPpSapEcn.IsDelete"),
        new("ja-JP", "entity.field.pp_sapecn.isdelete", "削除フラグ", "Entity", "TaktPpSapEcn.IsDelete"),
        new("zh-CN", "entity.field.pp_sapecn.isdelete", "删除标记", "Entity", "TaktPpSapEcn.IsDelete"),
        new("zh-HK", "entity.field.pp_sapecn.isdelete", "刪除標記", "Entity", "TaktPpSapEcn.IsDelete"),

        new("en-US", "entity.field.pp_sapecn.modifier", "Modify", "Entity", "TaktPpSapEcn.Modifier"),
        new("ja-JP", "entity.field.pp_sapecn.modifier", "変更", "Entity", "TaktPpSapEcn.Modifier"),
        new("zh-CN", "entity.field.pp_sapecn.modifier", "修改", "Entity", "TaktPpSapEcn.Modifier"),
        new("zh-HK", "entity.field.pp_sapecn.modifier", "修改", "Entity", "TaktPpSapEcn.Modifier"),

        new("en-US", "entity.field.pp_sapecn.modifytime", "Modification date", "Entity", "TaktPpSapEcn.ModifyTime"),
        new("ja-JP", "entity.field.pp_sapecn.modifytime", "変更日", "Entity", "TaktPpSapEcn.ModifyTime"),
        new("zh-CN", "entity.field.pp_sapecn.modifytime", "修改日期", "Entity", "TaktPpSapEcn.ModifyTime"),
        new("zh-HK", "entity.field.pp_sapecn.modifytime", "修改日期", "Entity", "TaktPpSapEcn.ModifyTime"),

        new("en-US", "entity.field.pp_sapecn.remark", "Remarks", "Entity", "TaktPpSapEcn.Remark"),
        new("ja-JP", "entity.field.pp_sapecn.remark", "備考説明", "Entity", "TaktPpSapEcn.Remark"),
        new("zh-CN", "entity.field.pp_sapecn.remark", "备注说明", "Entity", "TaktPpSapEcn.Remark"),
        new("zh-HK", "entity.field.pp_sapecn.remark", "備註說明", "Entity", "TaktPpSapEcn.Remark"),

        new("en-US", "entity.field.pp_sapecnsub.createtime", "New date", "Entity", "TaktPpSapEcnSub.CreateTime"),
        new("ja-JP", "entity.field.pp_sapecnsub.createtime", "作成日", "Entity", "TaktPpSapEcnSub.CreateTime"),
        new("zh-CN", "entity.field.pp_sapecnsub.createtime", "新建日期", "Entity", "TaktPpSapEcnSub.CreateTime"),
        new("zh-HK", "entity.field.pp_sapecnsub.createtime", "新建日期", "Entity", "TaktPpSapEcnSub.CreateTime"),

        new("en-US", "entity.field.pp_sapecnsub.creator", "New", "Entity", "TaktPpSapEcnSub.Creator"),
        new("ja-JP", "entity.field.pp_sapecnsub.creator", "新規作成", "Entity", "TaktPpSapEcnSub.Creator"),
        new("zh-CN", "entity.field.pp_sapecnsub.creator", "新建", "Entity", "TaktPpSapEcnSub.Creator"),
        new("zh-HK", "entity.field.pp_sapecnsub.creator", "新建", "Entity", "TaktPpSapEcnSub.Creator"),

        new("en-US", "entity.field.pp_sapecnsub.d_sap_zpabd_s001", "Ecn number", "Entity", "TaktPpSapEcnSub.D_SAP_ZPABD_S001"),
        new("ja-JP", "entity.field.pp_sapecnsub.d_sap_zpabd_s001", "設変番号", "Entity", "TaktPpSapEcnSub.D_SAP_ZPABD_S001"),
        new("zh-CN", "entity.field.pp_sapecnsub.d_sap_zpabd_s001", "设变号码", "Entity", "TaktPpSapEcnSub.D_SAP_ZPABD_S001"),
        new("zh-HK", "entity.field.pp_sapecnsub.d_sap_zpabd_s001", "設變號碼", "Entity", "TaktPpSapEcnSub.D_SAP_ZPABD_S001"),

        new("en-US", "entity.field.pp_sapecnsub.d_sap_zpabd_s002", "Main Material", "Entity", "TaktPpSapEcnSub.D_SAP_ZPABD_S002"),
        new("ja-JP", "entity.field.pp_sapecnsub.d_sap_zpabd_s002", "主品目", "Entity", "TaktPpSapEcnSub.D_SAP_ZPABD_S002"),
        new("zh-CN", "entity.field.pp_sapecnsub.d_sap_zpabd_s002", "主物料", "Entity", "TaktPpSapEcnSub.D_SAP_ZPABD_S002"),
        new("zh-HK", "entity.field.pp_sapecnsub.d_sap_zpabd_s002", "主物料", "Entity", "TaktPpSapEcnSub.D_SAP_ZPABD_S002"),

        new("en-US", "entity.field.pp_sapecnsub.d_sap_zpabd_s003", "Upper level", "Entity", "TaktPpSapEcnSub.D_SAP_ZPABD_S003"),
        new("ja-JP", "entity.field.pp_sapecnsub.d_sap_zpabd_s003", "上位", "Entity", "TaktPpSapEcnSub.D_SAP_ZPABD_S003"),
        new("zh-CN", "entity.field.pp_sapecnsub.d_sap_zpabd_s003", "上阶", "Entity", "TaktPpSapEcnSub.D_SAP_ZPABD_S003"),
        new("zh-HK", "entity.field.pp_sapecnsub.d_sap_zpabd_s003", "上階", "Entity", "TaktPpSapEcnSub.D_SAP_ZPABD_S003"),

        new("en-US", "entity.field.pp_sapecnsub.d_sap_zpabd_s004", "Old Materials", "Entity", "TaktPpSapEcnSub.D_SAP_ZPABD_S004"),
        new("ja-JP", "entity.field.pp_sapecnsub.d_sap_zpabd_s004", "旧品目", "Entity", "TaktPpSapEcnSub.D_SAP_ZPABD_S004"),
        new("zh-CN", "entity.field.pp_sapecnsub.d_sap_zpabd_s004", "旧物料", "Entity", "TaktPpSapEcnSub.D_SAP_ZPABD_S004"),
        new("zh-HK", "entity.field.pp_sapecnsub.d_sap_zpabd_s004", "舊物料", "Entity", "TaktPpSapEcnSub.D_SAP_ZPABD_S004"),

        new("en-US", "entity.field.pp_sapecnsub.d_sap_zpabd_s005", "Old Description", "Entity", "TaktPpSapEcnSub.D_SAP_ZPABD_S005"),
        new("ja-JP", "entity.field.pp_sapecnsub.d_sap_zpabd_s005", "旧説明", "Entity", "TaktPpSapEcnSub.D_SAP_ZPABD_S005"),
        new("zh-CN", "entity.field.pp_sapecnsub.d_sap_zpabd_s005", "旧描述", "Entity", "TaktPpSapEcnSub.D_SAP_ZPABD_S005"),
        new("zh-HK", "entity.field.pp_sapecnsub.d_sap_zpabd_s005", "舊描述", "Entity", "TaktPpSapEcnSub.D_SAP_ZPABD_S005"),

        new("en-US", "entity.field.pp_sapecnsub.d_sap_zpabd_s006", "Old Quantity", "Entity", "TaktPpSapEcnSub.D_SAP_ZPABD_S006"),
        new("ja-JP", "entity.field.pp_sapecnsub.d_sap_zpabd_s006", "旧数量", "Entity", "TaktPpSapEcnSub.D_SAP_ZPABD_S006"),
        new("zh-CN", "entity.field.pp_sapecnsub.d_sap_zpabd_s006", "旧数量", "Entity", "TaktPpSapEcnSub.D_SAP_ZPABD_S006"),
        new("zh-HK", "entity.field.pp_sapecnsub.d_sap_zpabd_s006", "舊數量", "Entity", "TaktPpSapEcnSub.D_SAP_ZPABD_S006"),

        new("en-US", "entity.field.pp_sapecnsub.d_sap_zpabd_s007", "Old Location", "Entity", "TaktPpSapEcnSub.D_SAP_ZPABD_S007"),
        new("ja-JP", "entity.field.pp_sapecnsub.d_sap_zpabd_s007", "旧位置", "Entity", "TaktPpSapEcnSub.D_SAP_ZPABD_S007"),
        new("zh-CN", "entity.field.pp_sapecnsub.d_sap_zpabd_s007", "旧位置", "Entity", "TaktPpSapEcnSub.D_SAP_ZPABD_S007"),
        new("zh-HK", "entity.field.pp_sapecnsub.d_sap_zpabd_s007", "舊位置", "Entity", "TaktPpSapEcnSub.D_SAP_ZPABD_S007"),

        new("en-US", "entity.field.pp_sapecnsub.d_sap_zpabd_s008", "New Material", "Entity", "TaktPpSapEcnSub.D_SAP_ZPABD_S008"),
        new("ja-JP", "entity.field.pp_sapecnsub.d_sap_zpabd_s008", "新品目", "Entity", "TaktPpSapEcnSub.D_SAP_ZPABD_S008"),
        new("zh-CN", "entity.field.pp_sapecnsub.d_sap_zpabd_s008", "新物料", "Entity", "TaktPpSapEcnSub.D_SAP_ZPABD_S008"),
        new("zh-HK", "entity.field.pp_sapecnsub.d_sap_zpabd_s008", "新物料", "Entity", "TaktPpSapEcnSub.D_SAP_ZPABD_S008"),

        new("en-US", "entity.field.pp_sapecnsub.d_sap_zpabd_s009", "New Description", "Entity", "TaktPpSapEcnSub.D_SAP_ZPABD_S009"),
        new("ja-JP", "entity.field.pp_sapecnsub.d_sap_zpabd_s009", "新説明", "Entity", "TaktPpSapEcnSub.D_SAP_ZPABD_S009"),
        new("zh-CN", "entity.field.pp_sapecnsub.d_sap_zpabd_s009", "新描述", "Entity", "TaktPpSapEcnSub.D_SAP_ZPABD_S009"),
        new("zh-HK", "entity.field.pp_sapecnsub.d_sap_zpabd_s009", "新描述", "Entity", "TaktPpSapEcnSub.D_SAP_ZPABD_S009"),

        new("en-US", "entity.field.pp_sapecnsub.d_sap_zpabd_s010", "New Quantity", "Entity", "TaktPpSapEcnSub.D_SAP_ZPABD_S010"),
        new("ja-JP", "entity.field.pp_sapecnsub.d_sap_zpabd_s010", "新数量", "Entity", "TaktPpSapEcnSub.D_SAP_ZPABD_S010"),
        new("zh-CN", "entity.field.pp_sapecnsub.d_sap_zpabd_s010", "新数量", "Entity", "TaktPpSapEcnSub.D_SAP_ZPABD_S010"),
        new("zh-HK", "entity.field.pp_sapecnsub.d_sap_zpabd_s010", "新數量", "Entity", "TaktPpSapEcnSub.D_SAP_ZPABD_S010"),

        new("en-US", "entity.field.pp_sapecnsub.d_sap_zpabd_s011", "New Location", "Entity", "TaktPpSapEcnSub.D_SAP_ZPABD_S011"),
        new("ja-JP", "entity.field.pp_sapecnsub.d_sap_zpabd_s011", "新位置", "Entity", "TaktPpSapEcnSub.D_SAP_ZPABD_S011"),
        new("zh-CN", "entity.field.pp_sapecnsub.d_sap_zpabd_s011", "新位置", "Entity", "TaktPpSapEcnSub.D_SAP_ZPABD_S011"),
        new("zh-HK", "entity.field.pp_sapecnsub.d_sap_zpabd_s011", "新位置", "Entity", "TaktPpSapEcnSub.D_SAP_ZPABD_S011"),

        new("en-US", "entity.field.pp_sapecnsub.d_sap_zpabd_s012", "BOM number", "Entity", "TaktPpSapEcnSub.D_SAP_ZPABD_S012"),
        new("ja-JP", "entity.field.pp_sapecnsub.d_sap_zpabd_s012", "BOM番号", "Entity", "TaktPpSapEcnSub.D_SAP_ZPABD_S012"),
        new("zh-CN", "entity.field.pp_sapecnsub.d_sap_zpabd_s012", "BOM番号", "Entity", "TaktPpSapEcnSub.D_SAP_ZPABD_S012"),
        new("zh-HK", "entity.field.pp_sapecnsub.d_sap_zpabd_s012", "BOM番號", "Entity", "TaktPpSapEcnSub.D_SAP_ZPABD_S012"),

        new("en-US", "entity.field.pp_sapecnsub.d_sap_zpabd_s013", "Interchangeability", "Entity", "TaktPpSapEcnSub.D_SAP_ZPABD_S013"),
        new("ja-JP", "entity.field.pp_sapecnsub.d_sap_zpabd_s013", "互換性", "Entity", "TaktPpSapEcnSub.D_SAP_ZPABD_S013"),
        new("zh-CN", "entity.field.pp_sapecnsub.d_sap_zpabd_s013", "互换性", "Entity", "TaktPpSapEcnSub.D_SAP_ZPABD_S013"),
        new("zh-HK", "entity.field.pp_sapecnsub.d_sap_zpabd_s013", "互換性", "Entity", "TaktPpSapEcnSub.D_SAP_ZPABD_S013"),

        new("en-US", "entity.field.pp_sapecnsub.d_sap_zpabd_s014", "Category", "Entity", "TaktPpSapEcnSub.D_SAP_ZPABD_S014"),
        new("ja-JP", "entity.field.pp_sapecnsub.d_sap_zpabd_s014", "区分", "Entity", "TaktPpSapEcnSub.D_SAP_ZPABD_S014"),
        new("zh-CN", "entity.field.pp_sapecnsub.d_sap_zpabd_s014", "区分", "Entity", "TaktPpSapEcnSub.D_SAP_ZPABD_S014"),
        new("zh-HK", "entity.field.pp_sapecnsub.d_sap_zpabd_s014", "區分", "Entity", "TaktPpSapEcnSub.D_SAP_ZPABD_S014"),

        new("en-US", "entity.field.pp_sapecnsub.d_sap_zpabd_s015", "Instructions", "Entity", "TaktPpSapEcnSub.D_SAP_ZPABD_S015"),
        new("ja-JP", "entity.field.pp_sapecnsub.d_sap_zpabd_s015", "指示", "Entity", "TaktPpSapEcnSub.D_SAP_ZPABD_S015"),
        new("zh-CN", "entity.field.pp_sapecnsub.d_sap_zpabd_s015", "指示", "Entity", "TaktPpSapEcnSub.D_SAP_ZPABD_S015"),
        new("zh-HK", "entity.field.pp_sapecnsub.d_sap_zpabd_s015", "指示", "Entity", "TaktPpSapEcnSub.D_SAP_ZPABD_S015"),

        new("en-US", "entity.field.pp_sapecnsub.d_sap_zpabd_s016", "Disposal of old parts", "Entity", "TaktPpSapEcnSub.D_SAP_ZPABD_S016"),
        new("ja-JP", "entity.field.pp_sapecnsub.d_sap_zpabd_s016", "旧部品処理", "Entity", "TaktPpSapEcnSub.D_SAP_ZPABD_S016"),
        new("zh-CN", "entity.field.pp_sapecnsub.d_sap_zpabd_s016", "旧部品处理", "Entity", "TaktPpSapEcnSub.D_SAP_ZPABD_S016"),
        new("zh-HK", "entity.field.pp_sapecnsub.d_sap_zpabd_s016", "舊部品處理", "Entity", "TaktPpSapEcnSub.D_SAP_ZPABD_S016"),

        new("en-US", "entity.field.pp_sapecnsub.d_sap_zpabd_s017", "BOM effective date", "Entity", "TaktPpSapEcnSub.D_SAP_ZPABD_S017"),
        new("ja-JP", "entity.field.pp_sapecnsub.d_sap_zpabd_s017", "BOM有効日", "Entity", "TaktPpSapEcnSub.D_SAP_ZPABD_S017"),
        new("zh-CN", "entity.field.pp_sapecnsub.d_sap_zpabd_s017", "BOM生效日期", "Entity", "TaktPpSapEcnSub.D_SAP_ZPABD_S017"),
        new("zh-HK", "entity.field.pp_sapecnsub.d_sap_zpabd_s017", "BOM生效日期", "Entity", "TaktPpSapEcnSub.D_SAP_ZPABD_S017"),

        new("en-US", "entity.field.pp_sapecnsub.guid", "Primary key GUID", "Entity", "TaktPpSapEcnSub.Guid"),
        new("ja-JP", "entity.field.pp_sapecnsub.guid", "主キーGUID", "Entity", "TaktPpSapEcnSub.Guid"),
        new("zh-CN", "entity.field.pp_sapecnsub.guid", "主键 GUID", "Entity", "TaktPpSapEcnSub.Guid"),
        new("zh-HK", "entity.field.pp_sapecnsub.guid", "主鍵 GUID", "Entity", "TaktPpSapEcnSub.Guid"),

        new("en-US", "entity.field.pp_sapecnsub.isdelete", "Delete Mark", "Entity", "TaktPpSapEcnSub.IsDelete"),
        new("ja-JP", "entity.field.pp_sapecnsub.isdelete", "削除フラグ", "Entity", "TaktPpSapEcnSub.IsDelete"),
        new("zh-CN", "entity.field.pp_sapecnsub.isdelete", "删除标记", "Entity", "TaktPpSapEcnSub.IsDelete"),
        new("zh-HK", "entity.field.pp_sapecnsub.isdelete", "刪除標記", "Entity", "TaktPpSapEcnSub.IsDelete"),

        new("en-US", "entity.field.pp_sapecnsub.modifier", "Modify", "Entity", "TaktPpSapEcnSub.Modifier"),
        new("ja-JP", "entity.field.pp_sapecnsub.modifier", "変更", "Entity", "TaktPpSapEcnSub.Modifier"),
        new("zh-CN", "entity.field.pp_sapecnsub.modifier", "修改", "Entity", "TaktPpSapEcnSub.Modifier"),
        new("zh-HK", "entity.field.pp_sapecnsub.modifier", "修改", "Entity", "TaktPpSapEcnSub.Modifier"),

        new("en-US", "entity.field.pp_sapecnsub.modifytime", "Modification date", "Entity", "TaktPpSapEcnSub.ModifyTime"),
        new("ja-JP", "entity.field.pp_sapecnsub.modifytime", "変更日", "Entity", "TaktPpSapEcnSub.ModifyTime"),
        new("zh-CN", "entity.field.pp_sapecnsub.modifytime", "修改日期", "Entity", "TaktPpSapEcnSub.ModifyTime"),
        new("zh-HK", "entity.field.pp_sapecnsub.modifytime", "修改日期", "Entity", "TaktPpSapEcnSub.ModifyTime"),

        new("en-US", "entity.field.pp_sapecnsub.remark", "Remarks", "Entity", "TaktPpSapEcnSub.Remark"),
        new("ja-JP", "entity.field.pp_sapecnsub.remark", "備考説明", "Entity", "TaktPpSapEcnSub.Remark"),
        new("zh-CN", "entity.field.pp_sapecnsub.remark", "备注说明", "Entity", "TaktPpSapEcnSub.Remark"),
        new("zh-HK", "entity.field.pp_sapecnsub.remark", "備註說明", "Entity", "TaktPpSapEcnSub.Remark"),

        new("en-US", "entity.field.takt_wpf_ecntxt_echeader.createdat", "Creation Time", "Entity", "TaktSourceEcHeader.CreatedAt"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_echeader.createdat", "作成時間", "Entity", "TaktSourceEcHeader.CreatedAt"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_echeader.createdat", "创建时间", "Entity", "TaktSourceEcHeader.CreatedAt"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_echeader.createdat", "建立時間", "Entity", "TaktSourceEcHeader.CreatedAt"),

        new("en-US", "entity.field.takt_wpf_ecntxt_echeader.createdby", "Creator", "Entity", "TaktSourceEcHeader.CreatedBy"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_echeader.createdby", "作成者", "Entity", "TaktSourceEcHeader.CreatedBy"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_echeader.createdby", "创建人", "Entity", "TaktSourceEcHeader.CreatedBy"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_echeader.createdby", "建立人", "Entity", "TaktSourceEcHeader.CreatedBy"),

        new("en-US", "entity.field.takt_wpf_ecntxt_echeader.createdipaddr", "Created IP", "Entity", "TaktSourceEcHeader.CreatedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_echeader.createdipaddr", "作成IP", "Entity", "TaktSourceEcHeader.CreatedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_echeader.createdipaddr", "创建 IP", "Entity", "TaktSourceEcHeader.CreatedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_echeader.createdipaddr", "建立 IP", "Entity", "TaktSourceEcHeader.CreatedIpAddr"),

        new("en-US", "entity.field.takt_wpf_ecntxt_echeader.deletedat", "Delete time", "Entity", "TaktSourceEcHeader.DeletedAt"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_echeader.deletedat", "削除日時", "Entity", "TaktSourceEcHeader.DeletedAt"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_echeader.deletedat", "删除时间", "Entity", "TaktSourceEcHeader.DeletedAt"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_echeader.deletedat", "刪除時間", "Entity", "TaktSourceEcHeader.DeletedAt"),

        new("en-US", "entity.field.takt_wpf_ecntxt_echeader.deletedby", "Deleted by", "Entity", "TaktSourceEcHeader.DeletedBy"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_echeader.deletedby", "削除者", "Entity", "TaktSourceEcHeader.DeletedBy"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_echeader.deletedby", "删除人", "Entity", "TaktSourceEcHeader.DeletedBy"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_echeader.deletedby", "刪除人", "Entity", "TaktSourceEcHeader.DeletedBy"),

        new("en-US", "entity.field.takt_wpf_ecntxt_echeader.deletedipaddr", "Delete IP", "Entity", "TaktSourceEcHeader.DeletedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_echeader.deletedipaddr", "IPを削除する", "Entity", "TaktSourceEcHeader.DeletedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_echeader.deletedipaddr", "删除IP", "Entity", "TaktSourceEcHeader.DeletedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_echeader.deletedipaddr", "刪除IP", "Entity", "TaktSourceEcHeader.DeletedIpAddr"),

        new("en-US", "entity.field.takt_wpf_ecntxt_echeader.extfield", "Extra field", "Entity", "TaktSourceEcHeader.ExtField"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_echeader.extfield", "拡張フィールド", "Entity", "TaktSourceEcHeader.ExtField"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_echeader.extfield", "扩展字段", "Entity", "TaktSourceEcHeader.ExtField"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_echeader.extfield", "擴展欄位", "Entity", "TaktSourceEcHeader.ExtField"),

        new("en-US", "entity.field.takt_wpf_ecntxt_echeader.isdeleted", "Deleted", "Entity", "TaktSourceEcHeader.IsDeleted"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_echeader.isdeleted", "削除済み", "Entity", "TaktSourceEcHeader.IsDeleted"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_echeader.isdeleted", "是否删除", "Entity", "TaktSourceEcHeader.IsDeleted"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_echeader.isdeleted", "是否刪除", "Entity", "TaktSourceEcHeader.IsDeleted"),

        new("en-US", "entity.field.takt_wpf_ecntxt_echeader.remark", "Remark", "Entity", "TaktSourceEcHeader.Remark"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_echeader.remark", "備考", "Entity", "TaktSourceEcHeader.Remark"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_echeader.remark", "备注", "Entity", "TaktSourceEcHeader.Remark"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_echeader.remark", "備註", "Entity", "TaktSourceEcHeader.Remark"),

        new("en-US", "entity.field.takt_wpf_ecntxt_echeader.sourcecostchange", "Cost Changes", "Entity", "TaktSourceEcHeader.SourceCostChange"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_echeader.sourcecostchange", "原価変動", "Entity", "TaktSourceEcHeader.SourceCostChange"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_echeader.sourcecostchange", "成本变动", "Entity", "TaktSourceEcHeader.SourceCostChange"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_echeader.sourcecostchange", "成本變動", "Entity", "TaktSourceEcHeader.SourceCostChange"),

        new("en-US", "entity.field.takt_wpf_ecntxt_echeader.sourcecustomerapproval", "Customer acknowledges", "Entity", "TaktSourceEcHeader.SourceCustomerApproval"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_echeader.sourcecustomerapproval", "顧客承認", "Entity", "TaktSourceEcHeader.SourceCustomerApproval"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_echeader.sourcecustomerapproval", "客户承认", "Entity", "TaktSourceEcHeader.SourceCustomerApproval"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_echeader.sourcecustomerapproval", "客戶承認", "Entity", "TaktSourceEcHeader.SourceCustomerApproval"),

        new("en-US", "entity.field.takt_wpf_ecntxt_echeader.sourceeccode", "Ecn number", "Entity", "TaktSourceEcHeader.SourceEcCode"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_echeader.sourceeccode", "設変番号", "Entity", "TaktSourceEcHeader.SourceEcCode"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_echeader.sourceeccode", "设变号码", "Entity", "TaktSourceEcHeader.SourceEcCode"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_echeader.sourceeccode", "設變號碼", "Entity", "TaktSourceEcHeader.SourceEcCode"),

        new("en-US", "entity.field.takt_wpf_ecntxt_echeader.sourceeccontent", "Engineering change content", "Entity", "TaktSourceEcHeader.SourceEcContent"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_echeader.sourceeccontent", "設変内容", "Entity", "TaktSourceEcHeader.SourceEcContent"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_echeader.sourceeccontent", "设变内容", "Entity", "TaktSourceEcHeader.SourceEcContent"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_echeader.sourceeccontent", "設變內容", "Entity", "TaktSourceEcHeader.SourceEcContent"),

        new("en-US", "entity.field.takt_wpf_ecntxt_echeader.sourceecmeeting", "Ecn meeting", "Entity", "TaktSourceEcHeader.SourceEcMeeting"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_echeader.sourceecmeeting", "設変会議", "Entity", "TaktSourceEcHeader.SourceEcMeeting"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_echeader.sourceecmeeting", "设变会议", "Entity", "TaktSourceEcHeader.SourceEcMeeting"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_echeader.sourceecmeeting", "設變會議", "Entity", "TaktSourceEcHeader.SourceEcMeeting"),

        new("en-US", "entity.field.takt_wpf_ecntxt_echeader.sourceimplementation", "Implementation", "Entity", "TaktSourceEcHeader.SourceImplementation"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_echeader.sourceimplementation", "実施", "Entity", "TaktSourceEcHeader.SourceImplementation"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_echeader.sourceimplementation", "实施", "Entity", "TaktSourceEcHeader.SourceImplementation"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_echeader.sourceimplementation", "實施", "Entity", "TaktSourceEcHeader.SourceImplementation"),

        new("en-US", "entity.field.takt_wpf_ecntxt_echeader.sourceinformationrelease", "Information release", "Entity", "TaktSourceEcHeader.SourceInformationRelease"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_echeader.sourceinformationrelease", "情報発行", "Entity", "TaktSourceEcHeader.SourceInformationRelease"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_echeader.sourceinformationrelease", "情报发行", "Entity", "TaktSourceEcHeader.SourceInformationRelease"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_echeader.sourceinformationrelease", "情報發行", "Entity", "TaktSourceEcHeader.SourceInformationRelease"),

        new("en-US", "entity.field.takt_wpf_ecntxt_echeader.sourceissuedate", "Release date", "Entity", "TaktSourceEcHeader.SourceIssueDate"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_echeader.sourceissuedate", "発売日", "Entity", "TaktSourceEcHeader.SourceIssueDate"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_echeader.sourceissuedate", "发行日期", "Entity", "TaktSourceEcHeader.SourceIssueDate"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_echeader.sourceissuedate", "發行日期", "Entity", "TaktSourceEcHeader.SourceIssueDate"),

        new("en-US", "entity.field.takt_wpf_ecntxt_echeader.sourcemainchangereason", "Main reason for change", "Entity", "TaktSourceEcHeader.SourceMainChangeReason"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_echeader.sourcemainchangereason", "主変更理由", "Entity", "TaktSourceEcHeader.SourceMainChangeReason"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_echeader.sourcemainchangereason", "主变更理由", "Entity", "TaktSourceEcHeader.SourceMainChangeReason"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_echeader.sourcemainchangereason", "主變更理由", "Entity", "TaktSourceEcHeader.SourceMainChangeReason"),

        new("en-US", "entity.field.takt_wpf_ecntxt_echeader.sourcemodel", "Model", "Entity", "TaktSourceEcHeader.SourceModel"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_echeader.sourcemodel", "機種", "Entity", "TaktSourceEcHeader.SourceModel"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_echeader.sourcemodel", "机种", "Entity", "TaktSourceEcHeader.SourceModel"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_echeader.sourcemodel", "機種", "Entity", "TaktSourceEcHeader.SourceModel"),

        new("en-US", "entity.field.takt_wpf_ecntxt_echeader.sourceppcode", "PP number", "Entity", "TaktSourceEcHeader.SourcePpCode"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_echeader.sourceppcode", "PP番号", "Entity", "TaktSourceEcHeader.SourcePpCode"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_echeader.sourceppcode", "PP番号", "Entity", "TaktSourceEcHeader.SourcePpCode"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_echeader.sourceppcode", "PP番號", "Entity", "TaktSourceEcHeader.SourcePpCode"),

        new("en-US", "entity.field.takt_wpf_ecntxt_echeader.sourceprogressstatus", "Progress status", "Entity", "TaktSourceEcHeader.SourceProgressStatus"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_echeader.sourceprogressstatus", "進行状況", "Entity", "TaktSourceEcHeader.SourceProgressStatus"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_echeader.sourceprogressstatus", "进行状况", "Entity", "TaktSourceEcHeader.SourceProgressStatus"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_echeader.sourceprogressstatus", "進行狀況", "Entity", "TaktSourceEcHeader.SourceProgressStatus"),

        new("en-US", "entity.field.takt_wpf_ecntxt_echeader.sourcepromotionmanualrevision", "Revision of brochure", "Entity", "TaktSourceEcHeader.SourcePromotionManualRevision"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_echeader.sourcepromotionmanualrevision", "パンフレット訂正", "Entity", "TaktSourceEcHeader.SourcePromotionManualRevision"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_echeader.sourcepromotionmanualrevision", "宣传手册订正", "Entity", "TaktSourceEcHeader.SourcePromotionManualRevision"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_echeader.sourcepromotionmanualrevision", "宣傳手冊訂正", "Entity", "TaktSourceEcHeader.SourcePromotionManualRevision"),

        new("en-US", "entity.field.takt_wpf_ecntxt_echeader.sourcerelateddrawing", "Related drawings", "Entity", "TaktSourceEcHeader.SourceRelatedDrawing"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_echeader.sourcerelateddrawing", "関連図面", "Entity", "TaktSourceEcHeader.SourceRelatedDrawing"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_echeader.sourcerelateddrawing", "相关图纸", "Entity", "TaktSourceEcHeader.SourceRelatedDrawing"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_echeader.sourcerelateddrawing", "相關圖紙", "Entity", "TaktSourceEcHeader.SourceRelatedDrawing"),

        new("en-US", "entity.field.takt_wpf_ecntxt_echeader.sourcesafetyregulation", "Safety regulations", "Entity", "TaktSourceEcHeader.SourceSafetyRegulation"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_echeader.sourcesafetyregulation", "安全規格", "Entity", "TaktSourceEcHeader.SourceSafetyRegulation"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_echeader.sourcesafetyregulation", "安规", "Entity", "TaktSourceEcHeader.SourceSafetyRegulation"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_echeader.sourcesafetyregulation", "安規", "Entity", "TaktSourceEcHeader.SourceSafetyRegulation"),

        new("en-US", "entity.field.takt_wpf_ecntxt_echeader.sourcesecondarychangereason", "Reason for change", "Entity", "TaktSourceEcHeader.SourceSecondaryChangeReason"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_echeader.sourcesecondarychangereason", "二次変更理由", "Entity", "TaktSourceEcHeader.SourceSecondaryChangeReason"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_echeader.sourcesecondarychangereason", "次变更理由", "Entity", "TaktSourceEcHeader.SourceSecondaryChangeReason"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_echeader.sourcesecondarychangereason", "次變更理由", "Entity", "TaktSourceEcHeader.SourceSecondaryChangeReason"),

        new("en-US", "entity.field.takt_wpf_ecntxt_echeader.sourceserialnumbercontrol", "Flight management", "Entity", "TaktSourceEcHeader.SourceSerialNumberControl"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_echeader.sourceserialnumbercontrol", "機番管理", "Entity", "TaktSourceEcHeader.SourceSerialNumberControl"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_echeader.sourceserialnumbercontrol", "机番管理", "Entity", "TaktSourceEcHeader.SourceSerialNumberControl"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_echeader.sourceserialnumbercontrol", "機番管理", "Entity", "TaktSourceEcHeader.SourceSerialNumberControl"),

        new("en-US", "entity.field.takt_wpf_ecntxt_echeader.sourceservicemanualrevision", "Service Manual Revision", "Entity", "TaktSourceEcHeader.SourceServiceManualRevision"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_echeader.sourceservicemanualrevision", "サービスマニュアル訂正", "Entity", "TaktSourceEcHeader.SourceServiceManualRevision"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_echeader.sourceservicemanualrevision", "服务手册订正", "Entity", "TaktSourceEcHeader.SourceServiceManualRevision"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_echeader.sourceservicemanualrevision", "服務手冊訂正", "Entity", "TaktSourceEcHeader.SourceServiceManualRevision"),

        new("en-US", "entity.field.takt_wpf_ecntxt_echeader.sourcestandarddocumentrevision", "Standard book revision", "Entity", "TaktSourceEcHeader.SourceStandardDocumentRevision"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_echeader.sourcestandarddocumentrevision", "標準書訂正", "Entity", "TaktSourceEcHeader.SourceStandardDocumentRevision"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_echeader.sourcestandarddocumentrevision", "标准书订正", "Entity", "TaktSourceEcHeader.SourceStandardDocumentRevision"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_echeader.sourcestandarddocumentrevision", "標準書訂正", "Entity", "TaktSourceEcHeader.SourceStandardDocumentRevision"),

        new("en-US", "entity.field.takt_wpf_ecntxt_echeader.sourcestatus", "Status", "Entity", "TaktSourceEcHeader.SourceStatus"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_echeader.sourcestatus", "状態", "Entity", "TaktSourceEcHeader.SourceStatus"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_echeader.sourcestatus", "状态", "Entity", "TaktSourceEcHeader.SourceStatus"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_echeader.sourcestatus", "狀態", "Entity", "TaktSourceEcHeader.SourceStatus"),

        new("en-US", "entity.field.takt_wpf_ecntxt_echeader.sourcetcjdependency", "TCJ dependency", "Entity", "TaktSourceEcHeader.SourceTcjDependency"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_echeader.sourcetcjdependency", "TCJ依存", "Entity", "TaktSourceEcHeader.SourceTcjDependency"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_echeader.sourcetcjdependency", "TCJ依赖", "Entity", "TaktSourceEcHeader.SourceTcjDependency"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_echeader.sourcetcjdependency", "TCJ依賴", "Entity", "TaktSourceEcHeader.SourceTcjDependency"),

        new("en-US", "entity.field.takt_wpf_ecntxt_echeader.sourcetcjowner", "TCJ Responsible", "Entity", "TaktSourceEcHeader.SourceTcjOwner"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_echeader.sourcetcjowner", "TCJ担当", "Entity", "TaktSourceEcHeader.SourceTcjOwner"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_echeader.sourcetcjowner", "TCJ担当", "Entity", "TaktSourceEcHeader.SourceTcjOwner"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_echeader.sourcetcjowner", "TCJ擔當", "Entity", "TaktSourceEcHeader.SourceTcjOwner"),

        new("en-US", "entity.field.takt_wpf_ecntxt_echeader.sourcetechnicalnoticecode", "Technical notice", "Entity", "TaktSourceEcHeader.SourceTechnicalNoticeCode"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_echeader.sourcetechnicalnoticecode", "技連書", "Entity", "TaktSourceEcHeader.SourceTechnicalNoticeCode"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_echeader.sourcetechnicalnoticecode", "技联书", "Entity", "TaktSourceEcHeader.SourceTechnicalNoticeCode"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_echeader.sourcetechnicalnoticecode", "技聯書", "Entity", "TaktSourceEcHeader.SourceTechnicalNoticeCode"),

        new("en-US", "entity.field.takt_wpf_ecntxt_echeader.sourcetitle", "Title", "Entity", "TaktSourceEcHeader.SourceTitle"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_echeader.sourcetitle", "タイトル", "Entity", "TaktSourceEcHeader.SourceTitle"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_echeader.sourcetitle", "标题", "Entity", "TaktSourceEcHeader.SourceTitle"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_echeader.sourcetitle", "標題", "Entity", "TaktSourceEcHeader.SourceTitle"),

        new("en-US", "entity.field.takt_wpf_ecntxt_echeader.sourcetoolingmodificationcost", "Mold equipment modification and repair costs", "Entity", "TaktSourceEcHeader.SourceToolingModificationCost"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_echeader.sourcetoolingmodificationcost", "金型設備の改造費用", "Entity", "TaktSourceEcHeader.SourceToolingModificationCost"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_echeader.sourcetoolingmodificationcost", "模具装备改修费", "Entity", "TaktSourceEcHeader.SourceToolingModificationCost"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_echeader.sourcetoolingmodificationcost", "模具裝備改修費", "Entity", "TaktSourceEcHeader.SourceToolingModificationCost"),

        new("en-US", "entity.field.takt_wpf_ecntxt_echeader.sourceunitcost", "Unit Cost", "Entity", "TaktSourceEcHeader.SourceUnitCost"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_echeader.sourceunitcost", "単価", "Entity", "TaktSourceEcHeader.SourceUnitCost"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_echeader.sourceunitcost", "单位成本", "Entity", "TaktSourceEcHeader.SourceUnitCost"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_echeader.sourceunitcost", "單位成本", "Entity", "TaktSourceEcHeader.SourceUnitCost"),

        new("en-US", "entity.field.takt_wpf_ecntxt_echeader.sourceusermanualrevision", "User manual revision", "Entity", "TaktSourceEcHeader.SourceUserManualRevision"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_echeader.sourceusermanualrevision", "ユーザーマニュアル訂正", "Entity", "TaktSourceEcHeader.SourceUserManualRevision"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_echeader.sourceusermanualrevision", "用户手册订正", "Entity", "TaktSourceEcHeader.SourceUserManualRevision"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_echeader.sourceusermanualrevision", "用戶手冊訂正", "Entity", "TaktSourceEcHeader.SourceUserManualRevision"),

        new("en-US", "entity.field.takt_wpf_ecntxt_echeader.updatedat", "Update time", "Entity", "TaktSourceEcHeader.UpdatedAt"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_echeader.updatedat", "更新時間", "Entity", "TaktSourceEcHeader.UpdatedAt"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_echeader.updatedat", "更新时间", "Entity", "TaktSourceEcHeader.UpdatedAt"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_echeader.updatedat", "更新時間", "Entity", "TaktSourceEcHeader.UpdatedAt"),

        new("en-US", "entity.field.takt_wpf_ecntxt_echeader.updatedby", "Updater", "Entity", "TaktSourceEcHeader.UpdatedBy"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_echeader.updatedby", "更新者", "Entity", "TaktSourceEcHeader.UpdatedBy"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_echeader.updatedby", "更新人", "Entity", "TaktSourceEcHeader.UpdatedBy"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_echeader.updatedby", "更新人", "Entity", "TaktSourceEcHeader.UpdatedBy"),

        new("en-US", "entity.field.takt_wpf_ecntxt_echeader.updatedipaddr", "Update IP", "Entity", "TaktSourceEcHeader.UpdatedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_echeader.updatedipaddr", "IPの更新", "Entity", "TaktSourceEcHeader.UpdatedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_echeader.updatedipaddr", "更新IP", "Entity", "TaktSourceEcHeader.UpdatedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_echeader.updatedipaddr", "更新IP", "Entity", "TaktSourceEcHeader.UpdatedIpAddr"),

        new("en-US", "entity.field.takt_wpf_ecntxt_ecline.createdat", "Creation Time", "Entity", "TaktSourceEcLine.CreatedAt"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_ecline.createdat", "作成時間", "Entity", "TaktSourceEcLine.CreatedAt"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_ecline.createdat", "创建时间", "Entity", "TaktSourceEcLine.CreatedAt"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_ecline.createdat", "建立時間", "Entity", "TaktSourceEcLine.CreatedAt"),

        new("en-US", "entity.field.takt_wpf_ecntxt_ecline.createdby", "Creator", "Entity", "TaktSourceEcLine.CreatedBy"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_ecline.createdby", "作成者", "Entity", "TaktSourceEcLine.CreatedBy"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_ecline.createdby", "创建人", "Entity", "TaktSourceEcLine.CreatedBy"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_ecline.createdby", "建立人", "Entity", "TaktSourceEcLine.CreatedBy"),

        new("en-US", "entity.field.takt_wpf_ecntxt_ecline.createdipaddr", "Created IP", "Entity", "TaktSourceEcLine.CreatedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_ecline.createdipaddr", "作成IP", "Entity", "TaktSourceEcLine.CreatedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_ecline.createdipaddr", "创建 IP", "Entity", "TaktSourceEcLine.CreatedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_ecline.createdipaddr", "建立 IP", "Entity", "TaktSourceEcLine.CreatedIpAddr"),

        new("en-US", "entity.field.takt_wpf_ecntxt_ecline.deletedat", "Delete time", "Entity", "TaktSourceEcLine.DeletedAt"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_ecline.deletedat", "削除日時", "Entity", "TaktSourceEcLine.DeletedAt"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_ecline.deletedat", "删除时间", "Entity", "TaktSourceEcLine.DeletedAt"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_ecline.deletedat", "刪除時間", "Entity", "TaktSourceEcLine.DeletedAt"),

        new("en-US", "entity.field.takt_wpf_ecntxt_ecline.deletedby", "Deleted by", "Entity", "TaktSourceEcLine.DeletedBy"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_ecline.deletedby", "削除者", "Entity", "TaktSourceEcLine.DeletedBy"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_ecline.deletedby", "删除人", "Entity", "TaktSourceEcLine.DeletedBy"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_ecline.deletedby", "刪除人", "Entity", "TaktSourceEcLine.DeletedBy"),

        new("en-US", "entity.field.takt_wpf_ecntxt_ecline.deletedipaddr", "Delete IP", "Entity", "TaktSourceEcLine.DeletedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_ecline.deletedipaddr", "IPを削除する", "Entity", "TaktSourceEcLine.DeletedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_ecline.deletedipaddr", "删除IP", "Entity", "TaktSourceEcLine.DeletedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_ecline.deletedipaddr", "刪除IP", "Entity", "TaktSourceEcLine.DeletedIpAddr"),

        new("en-US", "entity.field.takt_wpf_ecntxt_ecline.extfield", "Extra field", "Entity", "TaktSourceEcLine.ExtField"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_ecline.extfield", "拡張フィールド", "Entity", "TaktSourceEcLine.ExtField"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_ecline.extfield", "扩展字段", "Entity", "TaktSourceEcLine.ExtField"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_ecline.extfield", "擴展欄位", "Entity", "TaktSourceEcLine.ExtField"),

        new("en-US", "entity.field.takt_wpf_ecntxt_ecline.isdeleted", "Deleted", "Entity", "TaktSourceEcLine.IsDeleted"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_ecline.isdeleted", "削除済み", "Entity", "TaktSourceEcLine.IsDeleted"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_ecline.isdeleted", "是否删除", "Entity", "TaktSourceEcLine.IsDeleted"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_ecline.isdeleted", "是否刪除", "Entity", "TaktSourceEcLine.IsDeleted"),

        new("en-US", "entity.field.takt_wpf_ecntxt_ecline.linenumber", "Line #", "Entity", "TaktSourceEcLine.LineNumber"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_ecline.linenumber", "行番号", "Entity", "TaktSourceEcLine.LineNumber"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_ecline.linenumber", "行号", "Entity", "TaktSourceEcLine.LineNumber"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_ecline.linenumber", "行號", "Entity", "TaktSourceEcLine.LineNumber"),

        new("en-US", "entity.field.takt_wpf_ecntxt_ecline.remark", "Remark", "Entity", "TaktSourceEcLine.Remark"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_ecline.remark", "備考", "Entity", "TaktSourceEcLine.Remark"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_ecline.remark", "备注", "Entity", "TaktSourceEcLine.Remark"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_ecline.remark", "備註", "Entity", "TaktSourceEcLine.Remark"),

        new("en-US", "entity.field.takt_wpf_ecntxt_ecline.source2ndvendor", "Category", "Entity", "TaktSourceEcLine.Source2ndVendor"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_ecline.source2ndvendor", "区分", "Entity", "TaktSourceEcLine.Source2ndVendor"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_ecline.source2ndvendor", "区分", "Entity", "TaktSourceEcLine.Source2ndVendor"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_ecline.source2ndvendor", "區分", "Entity", "TaktSourceEcLine.Source2ndVendor"),

        new("en-US", "entity.field.takt_wpf_ecntxt_ecline.sourcebomcode", "BOM number", "Entity", "TaktSourceEcLine.SourceBomCode"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_ecline.sourcebomcode", "BOM番号", "Entity", "TaktSourceEcLine.SourceBomCode"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_ecline.sourcebomcode", "BOM番号", "Entity", "TaktSourceEcLine.SourceBomCode"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_ecline.sourcebomcode", "BOM番號", "Entity", "TaktSourceEcLine.SourceBomCode"),

        new("en-US", "entity.field.takt_wpf_ecntxt_ecline.sourcebomvalidfrom", "BOM effective date", "Entity", "TaktSourceEcLine.SourceBomValidFrom"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_ecline.sourcebomvalidfrom", "BOM有効日", "Entity", "TaktSourceEcLine.SourceBomValidFrom"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_ecline.sourcebomvalidfrom", "BOM生效日期", "Entity", "TaktSourceEcLine.SourceBomValidFrom"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_ecline.sourcebomvalidfrom", "BOM生效日期", "Entity", "TaktSourceEcLine.SourceBomValidFrom"),

        new("en-US", "entity.field.takt_wpf_ecntxt_ecline.sourcecompatibility", "Interchangeability", "Entity", "TaktSourceEcLine.SourceCompatibility"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_ecline.sourcecompatibility", "互換性", "Entity", "TaktSourceEcLine.SourceCompatibility"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_ecline.sourcecompatibility", "互换性", "Entity", "TaktSourceEcLine.SourceCompatibility"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_ecline.sourcecompatibility", "互換性", "Entity", "TaktSourceEcLine.SourceCompatibility"),

        new("en-US", "entity.field.takt_wpf_ecntxt_ecline.sourceeccode", "Ecn number", "Entity", "TaktSourceEcLine.SourceEcCode"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_ecline.sourceeccode", "設変番号", "Entity", "TaktSourceEcLine.SourceEcCode"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_ecline.sourceeccode", "设变号码", "Entity", "TaktSourceEcLine.SourceEcCode"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_ecline.sourceeccode", "設變號碼", "Entity", "TaktSourceEcLine.SourceEcCode"),

        new("en-US", "entity.field.takt_wpf_ecntxt_ecline.sourceecheaderid", "Header ID", "Entity", "TaktSourceEcLine.SourceEcHeaderId"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_ecline.sourceecheaderid", "ヘッダID", "Entity", "TaktSourceEcLine.SourceEcHeaderId"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_ecline.sourceecheaderid", "主表Id", "Entity", "TaktSourceEcLine.SourceEcHeaderId"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_ecline.sourceecheaderid", "主表Id", "Entity", "TaktSourceEcLine.SourceEcHeaderId"),

        new("en-US", "entity.field.takt_wpf_ecntxt_ecline.sourceinstruction", "Arrangement instructions", "Entity", "TaktSourceEcLine.SourceInstruction"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_ecline.sourceinstruction", "手配指示", "Entity", "TaktSourceEcLine.SourceInstruction"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_ecline.sourceinstruction", "安排指示", "Entity", "TaktSourceEcLine.SourceInstruction"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_ecline.sourceinstruction", "安排指示", "Entity", "TaktSourceEcLine.SourceInstruction"),

        new("en-US", "entity.field.takt_wpf_ecntxt_ecline.sourcenewitemposition", "New Location", "Entity", "TaktSourceEcLine.SourceNewItemPosition"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_ecline.sourcenewitemposition", "新位置", "Entity", "TaktSourceEcLine.SourceNewItemPosition"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_ecline.sourcenewitemposition", "新位置", "Entity", "TaktSourceEcLine.SourceNewItemPosition"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_ecline.sourcenewitemposition", "新位置", "Entity", "TaktSourceEcLine.SourceNewItemPosition"),

        new("en-US", "entity.field.takt_wpf_ecntxt_ecline.sourcenewmaterialcode", "New product number", "Entity", "TaktSourceEcLine.SourceNewMaterialCode"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_ecline.sourcenewmaterialcode", "新品番", "Entity", "TaktSourceEcLine.SourceNewMaterialCode"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_ecline.sourcenewmaterialcode", "新品号", "Entity", "TaktSourceEcLine.SourceNewMaterialCode"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_ecline.sourcenewmaterialcode", "新品號", "Entity", "TaktSourceEcLine.SourceNewMaterialCode"),

        new("en-US", "entity.field.takt_wpf_ecntxt_ecline.sourcenewmaterialdescription", "New product name", "Entity", "TaktSourceEcLine.SourceNewMaterialDescription"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_ecline.sourcenewmaterialdescription", "新品名", "Entity", "TaktSourceEcLine.SourceNewMaterialDescription"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_ecline.sourcenewmaterialdescription", "新品名", "Entity", "TaktSourceEcLine.SourceNewMaterialDescription"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_ecline.sourcenewmaterialdescription", "新品名", "Entity", "TaktSourceEcLine.SourceNewMaterialDescription"),

        new("en-US", "entity.field.takt_wpf_ecntxt_ecline.sourcenewusagequantity", "New Quantity", "Entity", "TaktSourceEcLine.SourceNewUsageQuantity"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_ecline.sourcenewusagequantity", "新数量", "Entity", "TaktSourceEcLine.SourceNewUsageQuantity"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_ecline.sourcenewusagequantity", "新数量", "Entity", "TaktSourceEcLine.SourceNewUsageQuantity"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_ecline.sourcenewusagequantity", "新數量", "Entity", "TaktSourceEcLine.SourceNewUsageQuantity"),

        new("en-US", "entity.field.takt_wpf_ecntxt_ecline.sourceolditemposition", "Old Location", "Entity", "TaktSourceEcLine.SourceOldItemPosition"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_ecline.sourceolditemposition", "旧位置", "Entity", "TaktSourceEcLine.SourceOldItemPosition"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_ecline.sourceolditemposition", "旧位置", "Entity", "TaktSourceEcLine.SourceOldItemPosition"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_ecline.sourceolditemposition", "舊位置", "Entity", "TaktSourceEcLine.SourceOldItemPosition"),

        new("en-US", "entity.field.takt_wpf_ecntxt_ecline.sourceoldmaterialcode", "Old product number", "Entity", "TaktSourceEcLine.SourceOldMaterialCode"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_ecline.sourceoldmaterialcode", "旧品番", "Entity", "TaktSourceEcLine.SourceOldMaterialCode"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_ecline.sourceoldmaterialcode", "旧品号", "Entity", "TaktSourceEcLine.SourceOldMaterialCode"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_ecline.sourceoldmaterialcode", "舊品號", "Entity", "TaktSourceEcLine.SourceOldMaterialCode"),

        new("en-US", "entity.field.takt_wpf_ecntxt_ecline.sourceoldmaterialdescription", "Old product name", "Entity", "TaktSourceEcLine.SourceOldMaterialDescription"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_ecline.sourceoldmaterialdescription", "旧品名", "Entity", "TaktSourceEcLine.SourceOldMaterialDescription"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_ecline.sourceoldmaterialdescription", "旧品名", "Entity", "TaktSourceEcLine.SourceOldMaterialDescription"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_ecline.sourceoldmaterialdescription", "舊品名", "Entity", "TaktSourceEcLine.SourceOldMaterialDescription"),

        new("en-US", "entity.field.takt_wpf_ecntxt_ecline.sourceoldpartdisposition", "Disposal of old parts", "Entity", "TaktSourceEcLine.SourceOldPartDisposition"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_ecline.sourceoldpartdisposition", "旧部品処理", "Entity", "TaktSourceEcLine.SourceOldPartDisposition"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_ecline.sourceoldpartdisposition", "旧部品处理", "Entity", "TaktSourceEcLine.SourceOldPartDisposition"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_ecline.sourceoldpartdisposition", "舊部品處理", "Entity", "TaktSourceEcLine.SourceOldPartDisposition"),

        new("en-US", "entity.field.takt_wpf_ecntxt_ecline.sourceoldusagequantity", "Old Quantity", "Entity", "TaktSourceEcLine.SourceOldUsageQuantity"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_ecline.sourceoldusagequantity", "旧数量", "Entity", "TaktSourceEcLine.SourceOldUsageQuantity"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_ecline.sourceoldusagequantity", "旧数量", "Entity", "TaktSourceEcLine.SourceOldUsageQuantity"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_ecline.sourceoldusagequantity", "舊數量", "Entity", "TaktSourceEcLine.SourceOldUsageQuantity"),

        new("en-US", "entity.field.takt_wpf_ecntxt_ecline.sourceparentmaterialcode", "Upper grade product number", "Entity", "TaktSourceEcLine.SourceParentMaterialCode"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_ecline.sourceparentmaterialcode", "上位品番", "Entity", "TaktSourceEcLine.SourceParentMaterialCode"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_ecline.sourceparentmaterialcode", "上阶品号", "Entity", "TaktSourceEcLine.SourceParentMaterialCode"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_ecline.sourceparentmaterialcode", "上階品號", "Entity", "TaktSourceEcLine.SourceParentMaterialCode"),

        new("en-US", "entity.field.takt_wpf_ecntxt_ecline.sourcerootmaterialcode", "Finished product", "Entity", "TaktSourceEcLine.SourceRootMaterialCode"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_ecline.sourcerootmaterialcode", "完成品", "Entity", "TaktSourceEcLine.SourceRootMaterialCode"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_ecline.sourcerootmaterialcode", "完成品", "Entity", "TaktSourceEcLine.SourceRootMaterialCode"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_ecline.sourcerootmaterialcode", "完成品", "Entity", "TaktSourceEcLine.SourceRootMaterialCode"),

        new("en-US", "entity.field.takt_wpf_ecntxt_ecline.updatedat", "Update time", "Entity", "TaktSourceEcLine.UpdatedAt"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_ecline.updatedat", "更新時間", "Entity", "TaktSourceEcLine.UpdatedAt"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_ecline.updatedat", "更新时间", "Entity", "TaktSourceEcLine.UpdatedAt"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_ecline.updatedat", "更新時間", "Entity", "TaktSourceEcLine.UpdatedAt"),

        new("en-US", "entity.field.takt_wpf_ecntxt_ecline.updatedby", "Updater", "Entity", "TaktSourceEcLine.UpdatedBy"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_ecline.updatedby", "更新者", "Entity", "TaktSourceEcLine.UpdatedBy"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_ecline.updatedby", "更新人", "Entity", "TaktSourceEcLine.UpdatedBy"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_ecline.updatedby", "更新人", "Entity", "TaktSourceEcLine.UpdatedBy"),

        new("en-US", "entity.field.takt_wpf_ecntxt_ecline.updatedipaddr", "Update IP", "Entity", "TaktSourceEcLine.UpdatedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_ecline.updatedipaddr", "IPの更新", "Entity", "TaktSourceEcLine.UpdatedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_ecline.updatedipaddr", "更新IP", "Entity", "TaktSourceEcLine.UpdatedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_ecline.updatedipaddr", "更新IP", "Entity", "TaktSourceEcLine.UpdatedIpAddr"),

        new("en-US", "entity.field.takt_wpf_ecntxt_culture.createdat", "Creation Time", "Entity", "TaktEcnTxtCulture.CreatedAt"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_culture.createdat", "作成時間", "Entity", "TaktEcnTxtCulture.CreatedAt"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_culture.createdat", "创建时间", "Entity", "TaktEcnTxtCulture.CreatedAt"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_culture.createdat", "建立時間", "Entity", "TaktEcnTxtCulture.CreatedAt"),

        new("en-US", "entity.field.takt_wpf_ecntxt_culture.createdby", "Creator", "Entity", "TaktEcnTxtCulture.CreatedBy"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_culture.createdby", "作成者", "Entity", "TaktEcnTxtCulture.CreatedBy"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_culture.createdby", "创建人", "Entity", "TaktEcnTxtCulture.CreatedBy"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_culture.createdby", "建立人", "Entity", "TaktEcnTxtCulture.CreatedBy"),

        new("en-US", "entity.field.takt_wpf_ecntxt_culture.createdipaddr", "Created IP", "Entity", "TaktEcnTxtCulture.CreatedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_culture.createdipaddr", "作成IP", "Entity", "TaktEcnTxtCulture.CreatedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_culture.createdipaddr", "创建 IP", "Entity", "TaktEcnTxtCulture.CreatedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_culture.createdipaddr", "建立 IP", "Entity", "TaktEcnTxtCulture.CreatedIpAddr"),

        new("en-US", "entity.field.takt_wpf_ecntxt_culture.deletedat", "Delete time", "Entity", "TaktEcnTxtCulture.DeletedAt"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_culture.deletedat", "削除日時", "Entity", "TaktEcnTxtCulture.DeletedAt"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_culture.deletedat", "删除时间", "Entity", "TaktEcnTxtCulture.DeletedAt"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_culture.deletedat", "刪除時間", "Entity", "TaktEcnTxtCulture.DeletedAt"),

        new("en-US", "entity.field.takt_wpf_ecntxt_culture.deletedby", "Deleted by", "Entity", "TaktEcnTxtCulture.DeletedBy"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_culture.deletedby", "削除者", "Entity", "TaktEcnTxtCulture.DeletedBy"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_culture.deletedby", "删除人", "Entity", "TaktEcnTxtCulture.DeletedBy"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_culture.deletedby", "刪除人", "Entity", "TaktEcnTxtCulture.DeletedBy"),

        new("en-US", "entity.field.takt_wpf_ecntxt_culture.deletedipaddr", "Delete IP", "Entity", "TaktEcnTxtCulture.DeletedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_culture.deletedipaddr", "IPを削除する", "Entity", "TaktEcnTxtCulture.DeletedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_culture.deletedipaddr", "删除IP", "Entity", "TaktEcnTxtCulture.DeletedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_culture.deletedipaddr", "刪除IP", "Entity", "TaktEcnTxtCulture.DeletedIpAddr"),

        new("en-US", "entity.field.takt_wpf_ecntxt_culture.extfield", "Extra field", "Entity", "TaktEcnTxtCulture.ExtField"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_culture.extfield", "拡張フィールド", "Entity", "TaktEcnTxtCulture.ExtField"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_culture.extfield", "扩展字段", "Entity", "TaktEcnTxtCulture.ExtField"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_culture.extfield", "擴展欄位", "Entity", "TaktEcnTxtCulture.ExtField"),

        new("en-US", "entity.field.takt_wpf_ecntxt_culture.id", "Primary key ID", "Entity", "TaktEcnTxtCulture.Id"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_culture.id", "主キーID", "Entity", "TaktEcnTxtCulture.Id"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_culture.id", "主键 Id", "Entity", "TaktEcnTxtCulture.Id"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_culture.id", "主鍵 Id", "Entity", "TaktEcnTxtCulture.Id"),

        new("en-US", "entity.field.takt_wpf_ecntxt_culture.isbuiltin", "Built-in", "Entity", "TaktEcnTxtCulture.IsBuiltin"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_culture.isbuiltin", "組み込みかどうか", "Entity", "TaktEcnTxtCulture.IsBuiltin"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_culture.isbuiltin", "是否内置", "Entity", "TaktEcnTxtCulture.IsBuiltin"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_culture.isbuiltin", "是否內置", "Entity", "TaktEcnTxtCulture.IsBuiltin"),

        new("en-US", "entity.field.takt_wpf_ecntxt_culture.isdefault", "Default", "Entity", "TaktEcnTxtCulture.IsDefault"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_culture.isdefault", "既定かどうか", "Entity", "TaktEcnTxtCulture.IsDefault"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_culture.isdefault", "是否默认", "Entity", "TaktEcnTxtCulture.IsDefault"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_culture.isdefault", "是否預設", "Entity", "TaktEcnTxtCulture.IsDefault"),

        new("en-US", "entity.field.takt_wpf_ecntxt_culture.isdeleted", "Deleted", "Entity", "TaktEcnTxtCulture.IsDeleted"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_culture.isdeleted", "削除済み", "Entity", "TaktEcnTxtCulture.IsDeleted"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_culture.isdeleted", "是否删除", "Entity", "TaktEcnTxtCulture.IsDeleted"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_culture.isdeleted", "是否刪除", "Entity", "TaktEcnTxtCulture.IsDeleted"),

        new("en-US", "entity.field.takt_wpf_ecntxt_culture.isenabled", "Enabled", "Entity", "TaktEcnTxtCulture.IsEnabled"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_culture.isenabled", "有効かどうか", "Entity", "TaktEcnTxtCulture.IsEnabled"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_culture.isenabled", "是否启用", "Entity", "TaktEcnTxtCulture.IsEnabled"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_culture.isenabled", "是否啟用", "Entity", "TaktEcnTxtCulture.IsEnabled"),

        new("en-US", "entity.field.takt_wpf_ecntxt_culture.culturecode", "Culture Code", "Entity", "TaktEcnTxtCulture.CultureCode"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_culture.culturecode", "言語コード", "Entity", "TaktEcnTxtCulture.CultureCode"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_culture.culturecode", "语言代码", "Entity", "TaktEcnTxtCulture.CultureCode"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_culture.culturecode", "語言代碼", "Entity", "TaktEcnTxtCulture.CultureCode"),

        new("en-US", "entity.field.takt_wpf_ecntxt_culture.cultureicon", "Culture Icon", "Entity", "TaktEcnTxtCulture.CultureIcon"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_culture.cultureicon", "言語アイコン", "Entity", "TaktEcnTxtCulture.CultureIcon"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_culture.cultureicon", "语言图标", "Entity", "TaktEcnTxtCulture.CultureIcon"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_culture.cultureicon", "語言圖示", "Entity", "TaktEcnTxtCulture.CultureIcon"),

        new("en-US", "entity.field.takt_wpf_ecntxt_culture.dateformat", "Date format", "Entity", "TaktEcnTxtCulture.DateFormat"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_culture.dateformat", "日付形式", "Entity", "TaktEcnTxtCulture.DateFormat"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_culture.dateformat", "日期格式", "Entity", "TaktEcnTxtCulture.DateFormat"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_culture.dateformat", "日期格式", "Entity", "TaktEcnTxtCulture.DateFormat"),

        new("en-US", "entity.field.takt_wpf_ecntxt_culture.currencycode", "Currency", "Entity", "TaktEcnTxtCulture.CurrencyCode"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_culture.currencycode", "通貨", "Entity", "TaktEcnTxtCulture.CurrencyCode"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_culture.currencycode", "货币", "Entity", "TaktEcnTxtCulture.CurrencyCode"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_culture.currencycode", "貨幣", "Entity", "TaktEcnTxtCulture.CurrencyCode"),

        new("en-US", "entity.field.takt_wpf_ecntxt_culture.calendar", "Calendar", "Entity", "TaktEcnTxtCulture.Calendar"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_culture.calendar", "暦法", "Entity", "TaktEcnTxtCulture.Calendar"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_culture.calendar", "历法", "Entity", "TaktEcnTxtCulture.Calendar"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_culture.calendar", "曆法", "Entity", "TaktEcnTxtCulture.Calendar"),

        new("en-US", "entity.field.takt_wpf_ecntxt_culture.culturename", "Culture name", "Entity", "TaktEcnTxtCulture.CultureName"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_culture.culturename", "言語名", "Entity", "TaktEcnTxtCulture.CultureName"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_culture.culturename", "语言名称", "Entity", "TaktEcnTxtCulture.CultureName"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_culture.culturename", "語言名稱", "Entity", "TaktEcnTxtCulture.CultureName"),

        new("en-US", "entity.field.takt_wpf_ecntxt_culture.nativename", "Local name", "Entity", "TaktEcnTxtCulture.NativeName"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_culture.nativename", "ローカル名", "Entity", "TaktEcnTxtCulture.NativeName"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_culture.nativename", "本地名称", "Entity", "TaktEcnTxtCulture.NativeName"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_culture.nativename", "本地名稱", "Entity", "TaktEcnTxtCulture.NativeName"),

        new("en-US", "entity.field.takt_wpf_ecntxt_culture.remark", "Remark", "Entity", "TaktEcnTxtCulture.Remark"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_culture.remark", "備考", "Entity", "TaktEcnTxtCulture.Remark"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_culture.remark", "备注", "Entity", "TaktEcnTxtCulture.Remark"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_culture.remark", "備註", "Entity", "TaktEcnTxtCulture.Remark"),

        new("en-US", "entity.field.takt_wpf_ecntxt_culture.sortorder", "Sort order", "Entity", "TaktEcnTxtCulture.SortOrder"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_culture.sortorder", "並び順", "Entity", "TaktEcnTxtCulture.SortOrder"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_culture.sortorder", "排序号", "Entity", "TaktEcnTxtCulture.SortOrder"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_culture.sortorder", "排序號", "Entity", "TaktEcnTxtCulture.SortOrder"),

        new("en-US", "entity.field.takt_wpf_ecntxt_culture.updatedat", "Update time", "Entity", "TaktEcnTxtCulture.UpdatedAt"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_culture.updatedat", "更新時間", "Entity", "TaktEcnTxtCulture.UpdatedAt"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_culture.updatedat", "更新时间", "Entity", "TaktEcnTxtCulture.UpdatedAt"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_culture.updatedat", "更新時間", "Entity", "TaktEcnTxtCulture.UpdatedAt"),

        new("en-US", "entity.field.takt_wpf_ecntxt_culture.updatedby", "Updater", "Entity", "TaktEcnTxtCulture.UpdatedBy"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_culture.updatedby", "更新者", "Entity", "TaktEcnTxtCulture.UpdatedBy"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_culture.updatedby", "更新人", "Entity", "TaktEcnTxtCulture.UpdatedBy"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_culture.updatedby", "更新人", "Entity", "TaktEcnTxtCulture.UpdatedBy"),

        new("en-US", "entity.field.takt_wpf_ecntxt_culture.updatedipaddr", "Update IP", "Entity", "TaktEcnTxtCulture.UpdatedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_culture.updatedipaddr", "IPの更新", "Entity", "TaktEcnTxtCulture.UpdatedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_culture.updatedipaddr", "更新IP", "Entity", "TaktEcnTxtCulture.UpdatedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_culture.updatedipaddr", "更新IP", "Entity", "TaktEcnTxtCulture.UpdatedIpAddr"),

        new("en-US", "entity.field.takt_wpf_ecntxt_operlog.cpuid", "CPUID", "Entity", "TaktEcnTxtOperLog.CpuId"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_operlog.cpuid", "CPUID", "Entity", "TaktEcnTxtOperLog.CpuId"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_operlog.cpuid", "CPUID", "Entity", "TaktEcnTxtOperLog.CpuId"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_operlog.cpuid", "CPUID", "Entity", "TaktEcnTxtOperLog.CpuId"),

        new("en-US", "entity.field.takt_wpf_ecntxt_operlog.createdat", "Creation Time", "Entity", "TaktEcnTxtOperLog.CreatedAt"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_operlog.createdat", "作成時間", "Entity", "TaktEcnTxtOperLog.CreatedAt"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_operlog.createdat", "创建时间", "Entity", "TaktEcnTxtOperLog.CreatedAt"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_operlog.createdat", "建立時間", "Entity", "TaktEcnTxtOperLog.CreatedAt"),

        new("en-US", "entity.field.takt_wpf_ecntxt_operlog.createdby", "Creator", "Entity", "TaktEcnTxtOperLog.CreatedBy"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_operlog.createdby", "作成者", "Entity", "TaktEcnTxtOperLog.CreatedBy"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_operlog.createdby", "创建人", "Entity", "TaktEcnTxtOperLog.CreatedBy"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_operlog.createdby", "建立人", "Entity", "TaktEcnTxtOperLog.CreatedBy"),

        new("en-US", "entity.field.takt_wpf_ecntxt_operlog.createdipaddr", "Created IP", "Entity", "TaktEcnTxtOperLog.CreatedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_operlog.createdipaddr", "作成IP", "Entity", "TaktEcnTxtOperLog.CreatedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_operlog.createdipaddr", "创建 IP", "Entity", "TaktEcnTxtOperLog.CreatedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_operlog.createdipaddr", "建立 IP", "Entity", "TaktEcnTxtOperLog.CreatedIpAddr"),

        new("en-US", "entity.field.takt_wpf_ecntxt_operlog.deletedat", "Delete time", "Entity", "TaktEcnTxtOperLog.DeletedAt"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_operlog.deletedat", "削除日時", "Entity", "TaktEcnTxtOperLog.DeletedAt"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_operlog.deletedat", "删除时间", "Entity", "TaktEcnTxtOperLog.DeletedAt"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_operlog.deletedat", "刪除時間", "Entity", "TaktEcnTxtOperLog.DeletedAt"),

        new("en-US", "entity.field.takt_wpf_ecntxt_operlog.deletedby", "Deleted by", "Entity", "TaktEcnTxtOperLog.DeletedBy"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_operlog.deletedby", "削除者", "Entity", "TaktEcnTxtOperLog.DeletedBy"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_operlog.deletedby", "删除人", "Entity", "TaktEcnTxtOperLog.DeletedBy"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_operlog.deletedby", "刪除人", "Entity", "TaktEcnTxtOperLog.DeletedBy"),

        new("en-US", "entity.field.takt_wpf_ecntxt_operlog.deletedipaddr", "Delete IP", "Entity", "TaktEcnTxtOperLog.DeletedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_operlog.deletedipaddr", "IPを削除する", "Entity", "TaktEcnTxtOperLog.DeletedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_operlog.deletedipaddr", "删除IP", "Entity", "TaktEcnTxtOperLog.DeletedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_operlog.deletedipaddr", "刪除IP", "Entity", "TaktEcnTxtOperLog.DeletedIpAddr"),

        new("en-US", "entity.field.takt_wpf_ecntxt_operlog.elapsedms", "Elapsed milliseconds", "Entity", "TaktEcnTxtOperLog.ElapsedMs"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_operlog.elapsedms", "所要時間（ミリ秒）", "Entity", "TaktEcnTxtOperLog.ElapsedMs"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_operlog.elapsedms", "耗时毫秒", "Entity", "TaktEcnTxtOperLog.ElapsedMs"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_operlog.elapsedms", "耗時毫秒", "Entity", "TaktEcnTxtOperLog.ElapsedMs"),

        new("en-US", "entity.field.takt_wpf_ecntxt_operlog.errormsg", "Error Message", "Entity", "TaktEcnTxtOperLog.ErrorMsg"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_operlog.errormsg", "エラーメッセージ", "Entity", "TaktEcnTxtOperLog.ErrorMsg"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_operlog.errormsg", "错误消息", "Entity", "TaktEcnTxtOperLog.ErrorMsg"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_operlog.errormsg", "錯誤消息", "Entity", "TaktEcnTxtOperLog.ErrorMsg"),

        new("en-US", "entity.field.takt_wpf_ecntxt_operlog.extfield", "Extra field", "Entity", "TaktEcnTxtOperLog.ExtField"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_operlog.extfield", "拡張フィールド", "Entity", "TaktEcnTxtOperLog.ExtField"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_operlog.extfield", "扩展字段", "Entity", "TaktEcnTxtOperLog.ExtField"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_operlog.extfield", "擴展欄位", "Entity", "TaktEcnTxtOperLog.ExtField"),

        new("en-US", "entity.field.takt_wpf_ecntxt_operlog.id", "Primary key ID", "Entity", "TaktEcnTxtOperLog.Id"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_operlog.id", "主キーID", "Entity", "TaktEcnTxtOperLog.Id"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_operlog.id", "主键 Id", "Entity", "TaktEcnTxtOperLog.Id"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_operlog.id", "主鍵 Id", "Entity", "TaktEcnTxtOperLog.Id"),

        new("en-US", "entity.field.takt_wpf_ecntxt_operlog.isdeleted", "Deleted", "Entity", "TaktEcnTxtOperLog.IsDeleted"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_operlog.isdeleted", "削除済み", "Entity", "TaktEcnTxtOperLog.IsDeleted"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_operlog.isdeleted", "是否删除", "Entity", "TaktEcnTxtOperLog.IsDeleted"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_operlog.isdeleted", "是否刪除", "Entity", "TaktEcnTxtOperLog.IsDeleted"),

        new("en-US", "entity.field.takt_wpf_ecntxt_operlog.jsonresult", "Return results", "Entity", "TaktEcnTxtOperLog.JsonResult"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_operlog.jsonresult", "結果を返す", "Entity", "TaktEcnTxtOperLog.JsonResult"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_operlog.jsonresult", "返回结果", "Entity", "TaktEcnTxtOperLog.JsonResult"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_operlog.jsonresult", "返回結果", "Entity", "TaktEcnTxtOperLog.JsonResult"),

        new("en-US", "entity.field.takt_wpf_ecntxt_operlog.machinename", "Machine name", "Entity", "TaktEcnTxtOperLog.MachineName"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_operlog.machinename", "マシン名", "Entity", "TaktEcnTxtOperLog.MachineName"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_operlog.machinename", "机器名", "Entity", "TaktEcnTxtOperLog.MachineName"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_operlog.machinename", "機器名", "Entity", "TaktEcnTxtOperLog.MachineName"),

        new("en-US", "entity.field.takt_wpf_ecntxt_operlog.opermethod", "How to operate", "Entity", "TaktEcnTxtOperLog.OperMethod"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_operlog.opermethod", "操作方法", "Entity", "TaktEcnTxtOperLog.OperMethod"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_operlog.opermethod", "操作方法", "Entity", "TaktEcnTxtOperLog.OperMethod"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_operlog.opermethod", "操作方法", "Entity", "TaktEcnTxtOperLog.OperMethod"),

        new("en-US", "entity.field.takt_wpf_ecntxt_operlog.operstatus", "Operating Status", "Entity", "TaktEcnTxtOperLog.OperStatus"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_operlog.operstatus", "操作状態", "Entity", "TaktEcnTxtOperLog.OperStatus"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_operlog.operstatus", "操作状态", "Entity", "TaktEcnTxtOperLog.OperStatus"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_operlog.operstatus", "操作狀態", "Entity", "TaktEcnTxtOperLog.OperStatus"),

        new("en-US", "entity.field.takt_wpf_ecntxt_operlog.opertype", "Operation type", "Entity", "TaktEcnTxtOperLog.OperType"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_operlog.opertype", "操作タイプ", "Entity", "TaktEcnTxtOperLog.OperType"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_operlog.opertype", "操作类型", "Entity", "TaktEcnTxtOperLog.OperType"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_operlog.opertype", "操作類型", "Entity", "TaktEcnTxtOperLog.OperType"),

        new("en-US", "entity.field.takt_wpf_ecntxt_operlog.osuiculture", "Culture", "Entity", "TaktEcnTxtOperLog.OsUiCulture"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_operlog.osuiculture", "言語", "Entity", "TaktEcnTxtOperLog.OsUiCulture"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_operlog.osuiculture", "语言", "Entity", "TaktEcnTxtOperLog.OsUiCulture"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_operlog.osuiculture", "語言", "Entity", "TaktEcnTxtOperLog.OsUiCulture"),

        new("en-US", "entity.field.takt_wpf_ecntxt_operlog.remark", "Remark", "Entity", "TaktEcnTxtOperLog.Remark"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_operlog.remark", "備考", "Entity", "TaktEcnTxtOperLog.Remark"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_operlog.remark", "备注", "Entity", "TaktEcnTxtOperLog.Remark"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_operlog.remark", "備註", "Entity", "TaktEcnTxtOperLog.Remark"),

        new("en-US", "entity.field.takt_wpf_ecntxt_operlog.requestparam", "Request parameters", "Entity", "TaktEcnTxtOperLog.RequestParam"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_operlog.requestparam", "リクエストパラメータ", "Entity", "TaktEcnTxtOperLog.RequestParam"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_operlog.requestparam", "请求参数", "Entity", "TaktEcnTxtOperLog.RequestParam"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_operlog.requestparam", "請求參數", "Entity", "TaktEcnTxtOperLog.RequestParam"),

        new("en-US", "entity.field.takt_wpf_ecntxt_operlog.systeminfo", "System", "Entity", "TaktEcnTxtOperLog.SystemInfo"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_operlog.systeminfo", "システム", "Entity", "TaktEcnTxtOperLog.SystemInfo"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_operlog.systeminfo", "系统", "Entity", "TaktEcnTxtOperLog.SystemInfo"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_operlog.systeminfo", "系統", "Entity", "TaktEcnTxtOperLog.SystemInfo"),

        new("en-US", "entity.field.takt_wpf_ecntxt_operlog.updatedat", "Update time", "Entity", "TaktEcnTxtOperLog.UpdatedAt"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_operlog.updatedat", "更新時間", "Entity", "TaktEcnTxtOperLog.UpdatedAt"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_operlog.updatedat", "更新时间", "Entity", "TaktEcnTxtOperLog.UpdatedAt"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_operlog.updatedat", "更新時間", "Entity", "TaktEcnTxtOperLog.UpdatedAt"),

        new("en-US", "entity.field.takt_wpf_ecntxt_operlog.updatedby", "Updater", "Entity", "TaktEcnTxtOperLog.UpdatedBy"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_operlog.updatedby", "更新者", "Entity", "TaktEcnTxtOperLog.UpdatedBy"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_operlog.updatedby", "更新人", "Entity", "TaktEcnTxtOperLog.UpdatedBy"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_operlog.updatedby", "更新人", "Entity", "TaktEcnTxtOperLog.UpdatedBy"),

        new("en-US", "entity.field.takt_wpf_ecntxt_operlog.updatedipaddr", "Update IP", "Entity", "TaktEcnTxtOperLog.UpdatedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_operlog.updatedipaddr", "IPの更新", "Entity", "TaktEcnTxtOperLog.UpdatedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_operlog.updatedipaddr", "更新IP", "Entity", "TaktEcnTxtOperLog.UpdatedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_operlog.updatedipaddr", "更新IP", "Entity", "TaktEcnTxtOperLog.UpdatedIpAddr"),

        new("en-US", "entity.field.takt_wpf_ecntxt_menu.createdat", "Creation Time", "Entity", "TaktEcnTxtMenu.CreatedAt"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_menu.createdat", "作成時間", "Entity", "TaktEcnTxtMenu.CreatedAt"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_menu.createdat", "创建时间", "Entity", "TaktEcnTxtMenu.CreatedAt"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_menu.createdat", "建立時間", "Entity", "TaktEcnTxtMenu.CreatedAt"),

        new("en-US", "entity.field.takt_wpf_ecntxt_menu.createdby", "Creator", "Entity", "TaktEcnTxtMenu.CreatedBy"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_menu.createdby", "作成者", "Entity", "TaktEcnTxtMenu.CreatedBy"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_menu.createdby", "创建人", "Entity", "TaktEcnTxtMenu.CreatedBy"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_menu.createdby", "建立人", "Entity", "TaktEcnTxtMenu.CreatedBy"),

        new("en-US", "entity.field.takt_wpf_ecntxt_menu.createdipaddr", "Created IP", "Entity", "TaktEcnTxtMenu.CreatedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_menu.createdipaddr", "作成IP", "Entity", "TaktEcnTxtMenu.CreatedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_menu.createdipaddr", "创建 IP", "Entity", "TaktEcnTxtMenu.CreatedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_menu.createdipaddr", "建立 IP", "Entity", "TaktEcnTxtMenu.CreatedIpAddr"),

        new("en-US", "entity.field.takt_wpf_ecntxt_menu.deletedat", "Delete time", "Entity", "TaktEcnTxtMenu.DeletedAt"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_menu.deletedat", "削除日時", "Entity", "TaktEcnTxtMenu.DeletedAt"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_menu.deletedat", "删除时间", "Entity", "TaktEcnTxtMenu.DeletedAt"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_menu.deletedat", "刪除時間", "Entity", "TaktEcnTxtMenu.DeletedAt"),

        new("en-US", "entity.field.takt_wpf_ecntxt_menu.deletedby", "Deleted by", "Entity", "TaktEcnTxtMenu.DeletedBy"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_menu.deletedby", "削除者", "Entity", "TaktEcnTxtMenu.DeletedBy"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_menu.deletedby", "删除人", "Entity", "TaktEcnTxtMenu.DeletedBy"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_menu.deletedby", "刪除人", "Entity", "TaktEcnTxtMenu.DeletedBy"),

        new("en-US", "entity.field.takt_wpf_ecntxt_menu.deletedipaddr", "Delete IP", "Entity", "TaktEcnTxtMenu.DeletedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_menu.deletedipaddr", "IPを削除する", "Entity", "TaktEcnTxtMenu.DeletedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_menu.deletedipaddr", "删除IP", "Entity", "TaktEcnTxtMenu.DeletedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_menu.deletedipaddr", "刪除IP", "Entity", "TaktEcnTxtMenu.DeletedIpAddr"),

        new("en-US", "entity.field.takt_wpf_ecntxt_menu.extfield", "Extra field", "Entity", "TaktEcnTxtMenu.ExtField"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_menu.extfield", "拡張フィールド", "Entity", "TaktEcnTxtMenu.ExtField"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_menu.extfield", "扩展字段", "Entity", "TaktEcnTxtMenu.ExtField"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_menu.extfield", "擴展欄位", "Entity", "TaktEcnTxtMenu.ExtField"),

        new("en-US", "entity.field.takt_wpf_ecntxt_menu.id", "Primary key ID", "Entity", "TaktEcnTxtMenu.Id"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_menu.id", "主キーID", "Entity", "TaktEcnTxtMenu.Id"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_menu.id", "主键 Id", "Entity", "TaktEcnTxtMenu.Id"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_menu.id", "主鍵 Id", "Entity", "TaktEcnTxtMenu.Id"),

        new("en-US", "entity.field.takt_wpf_ecntxt_menu.isdeleted", "Deleted", "Entity", "TaktEcnTxtMenu.IsDeleted"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_menu.isdeleted", "削除済み", "Entity", "TaktEcnTxtMenu.IsDeleted"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_menu.isdeleted", "是否删除", "Entity", "TaktEcnTxtMenu.IsDeleted"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_menu.isdeleted", "是否刪除", "Entity", "TaktEcnTxtMenu.IsDeleted"),

        new("en-US", "entity.field.takt_wpf_ecntxt_menu.isenabled", "Enabled", "Entity", "TaktEcnTxtMenu.IsEnabled"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_menu.isenabled", "有効かどうか", "Entity", "TaktEcnTxtMenu.IsEnabled"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_menu.isenabled", "是否启用", "Entity", "TaktEcnTxtMenu.IsEnabled"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_menu.isenabled", "是否啟用", "Entity", "TaktEcnTxtMenu.IsEnabled"),

        new("en-US", "entity.field.takt_wpf_ecntxt_menu.parentid", "Parent menu Id", "Entity", "TaktEcnTxtMenu.ParentId"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_menu.parentid", "親メニュー Id", "Entity", "TaktEcnTxtMenu.ParentId"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_menu.parentid", "父菜单 Id", "Entity", "TaktEcnTxtMenu.ParentId"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_menu.parentid", "父選單 Id", "Entity", "TaktEcnTxtMenu.ParentId"),

        new("en-US", "entity.field.takt_wpf_ecntxt_menu.menucode", "Menu code", "Entity", "TaktEcnTxtMenu.MenuCode"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_menu.menucode", "メニューコード", "Entity", "TaktEcnTxtMenu.MenuCode"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_menu.menucode", "菜单编码", "Entity", "TaktEcnTxtMenu.MenuCode"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_menu.menucode", "選單編碼", "Entity", "TaktEcnTxtMenu.MenuCode"),

        new("en-US", "entity.field.takt_wpf_ecntxt_menu.menuname", "Menu name", "Entity", "TaktEcnTxtMenu.MenuName"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_menu.menuname", "メニュー名", "Entity", "TaktEcnTxtMenu.MenuName"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_menu.menuname", "菜单名称", "Entity", "TaktEcnTxtMenu.MenuName"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_menu.menuname", "選單名稱", "Entity", "TaktEcnTxtMenu.MenuName"),

        new("en-US", "entity.field.takt_wpf_ecntxt_menu.menutype", "Menu type", "Entity", "TaktEcnTxtMenu.MenuType"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_menu.menutype", "メニュータイプ", "Entity", "TaktEcnTxtMenu.MenuType"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_menu.menutype", "菜单类型", "Entity", "TaktEcnTxtMenu.MenuType"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_menu.menutype", "選單類型", "Entity", "TaktEcnTxtMenu.MenuType"),
        new("en-US", "entity.field.takt_wpf_ecntxt_menu.permission", "Permission code", "Entity", "TaktEcnTxtMenu.Permission"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_menu.permission", "権限コード", "Entity", "TaktEcnTxtMenu.Permission"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_menu.permission", "权限编码", "Entity", "TaktEcnTxtMenu.Permission"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_menu.permission", "權限編碼", "Entity", "TaktEcnTxtMenu.Permission"),

        new("en-US", "entity.field.takt_wpf_ecntxt_menu.i18nkey", "Translation key", "Entity", "TaktEcnTxtMenu.I18nKey"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_menu.i18nkey", "多言語キー", "Entity", "TaktEcnTxtMenu.I18nKey"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_menu.i18nkey", "多语言键", "Entity", "TaktEcnTxtMenu.I18nKey"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_menu.i18nkey", "多語言鍵", "Entity", "TaktEcnTxtMenu.I18nKey"),

        new("en-US", "entity.field.takt_wpf_ecntxt_menu.icon", "Icon", "Entity", "TaktEcnTxtMenu.Icon"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_menu.icon", "アイコン", "Entity", "TaktEcnTxtMenu.Icon"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_menu.icon", "图标", "Entity", "TaktEcnTxtMenu.Icon"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_menu.icon", "圖示", "Entity", "TaktEcnTxtMenu.Icon"),

        new("en-US", "entity.field.takt_wpf_ecntxt_menu.menulevel", "Menu level", "Entity", "TaktEcnTxtMenu.MenuLevel"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_menu.menulevel", "メニュー階層", "Entity", "TaktEcnTxtMenu.MenuLevel"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_menu.menulevel", "菜单层级", "Entity", "TaktEcnTxtMenu.MenuLevel"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_menu.menulevel", "選單層級", "Entity", "TaktEcnTxtMenu.MenuLevel"),

        new("en-US", "entity.field.takt_wpf_ecntxt_menu.menupath", "Menu path", "Entity", "TaktEcnTxtMenu.MenuPath"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_menu.menupath", "メニューパス", "Entity", "TaktEcnTxtMenu.MenuPath"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_menu.menupath", "菜单路径", "Entity", "TaktEcnTxtMenu.MenuPath"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_menu.menupath", "選單路徑", "Entity", "TaktEcnTxtMenu.MenuPath"),

        new("en-US", "entity.field.takt_wpf_ecntxt_menu.isleaf", "Is leaf", "Entity", "TaktEcnTxtMenu.IsLeaf"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_menu.isleaf", "葉ノード", "Entity", "TaktEcnTxtMenu.IsLeaf"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_menu.isleaf", "是否叶子", "Entity", "TaktEcnTxtMenu.IsLeaf"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_menu.isleaf", "是否葉子", "Entity", "TaktEcnTxtMenu.IsLeaf"),

        new("en-US", "entity.field.takt_wpf_ecntxt_menu.routepath", "Route path", "Entity", "TaktEcnTxtMenu.RoutePath"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_menu.routepath", "ルートパス", "Entity", "TaktEcnTxtMenu.RoutePath"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_menu.routepath", "路由路径", "Entity", "TaktEcnTxtMenu.RoutePath"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_menu.routepath", "路由路徑", "Entity", "TaktEcnTxtMenu.RoutePath"),

        new("en-US", "entity.field.takt_wpf_ecntxt_menu.isvisible", "Visible", "Entity", "TaktEcnTxtMenu.IsVisible"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_menu.isvisible", "表示", "Entity", "TaktEcnTxtMenu.IsVisible"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_menu.isvisible", "是否可见", "Entity", "TaktEcnTxtMenu.IsVisible"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_menu.isvisible", "是否可見", "Entity", "TaktEcnTxtMenu.IsVisible"),

        new("en-US", "entity.field.takt_wpf_ecntxt_menu.isbuiltin", "Built-in", "Entity", "TaktEcnTxtMenu.IsBuiltin"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_menu.isbuiltin", "組み込み", "Entity", "TaktEcnTxtMenu.IsBuiltin"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_menu.isbuiltin", "是否内置", "Entity", "TaktEcnTxtMenu.IsBuiltin"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_menu.isbuiltin", "是否內置", "Entity", "TaktEcnTxtMenu.IsBuiltin"),


        new("en-US", "entity.field.takt_wpf_ecntxt_menu.remark", "Remark", "Entity", "TaktEcnTxtMenu.Remark"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_menu.remark", "備考", "Entity", "TaktEcnTxtMenu.Remark"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_menu.remark", "备注", "Entity", "TaktEcnTxtMenu.Remark"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_menu.remark", "備註", "Entity", "TaktEcnTxtMenu.Remark"),

        new("en-US", "entity.field.takt_wpf_ecntxt_menu.sortorder", "Sort order", "Entity", "TaktEcnTxtMenu.SortOrder"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_menu.sortorder", "並び順", "Entity", "TaktEcnTxtMenu.SortOrder"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_menu.sortorder", "排序号", "Entity", "TaktEcnTxtMenu.SortOrder"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_menu.sortorder", "排序號", "Entity", "TaktEcnTxtMenu.SortOrder"),

        new("en-US", "entity.field.takt_wpf_ecntxt_menu.updatedat", "Update time", "Entity", "TaktEcnTxtMenu.UpdatedAt"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_menu.updatedat", "更新時間", "Entity", "TaktEcnTxtMenu.UpdatedAt"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_menu.updatedat", "更新时间", "Entity", "TaktEcnTxtMenu.UpdatedAt"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_menu.updatedat", "更新時間", "Entity", "TaktEcnTxtMenu.UpdatedAt"),

        new("en-US", "entity.field.takt_wpf_ecntxt_menu.updatedby", "Updater", "Entity", "TaktEcnTxtMenu.UpdatedBy"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_menu.updatedby", "更新者", "Entity", "TaktEcnTxtMenu.UpdatedBy"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_menu.updatedby", "更新人", "Entity", "TaktEcnTxtMenu.UpdatedBy"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_menu.updatedby", "更新人", "Entity", "TaktEcnTxtMenu.UpdatedBy"),

        new("en-US", "entity.field.takt_wpf_ecntxt_menu.updatedipaddr", "Update IP", "Entity", "TaktEcnTxtMenu.UpdatedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_menu.updatedipaddr", "IPの更新", "Entity", "TaktEcnTxtMenu.UpdatedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_menu.updatedipaddr", "更新IP", "Entity", "TaktEcnTxtMenu.UpdatedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_menu.updatedipaddr", "更新IP", "Entity", "TaktEcnTxtMenu.UpdatedIpAddr"),

        new("en-US", "entity.field.takt_wpf_ecntxt_role.createdat", "Creation Time", "Entity", "TaktEcnTxtRole.CreatedAt"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_role.createdat", "作成時間", "Entity", "TaktEcnTxtRole.CreatedAt"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_role.createdat", "创建时间", "Entity", "TaktEcnTxtRole.CreatedAt"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_role.createdat", "建立時間", "Entity", "TaktEcnTxtRole.CreatedAt"),

        new("en-US", "entity.field.takt_wpf_ecntxt_role.createdby", "Creator", "Entity", "TaktEcnTxtRole.CreatedBy"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_role.createdby", "作成者", "Entity", "TaktEcnTxtRole.CreatedBy"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_role.createdby", "创建人", "Entity", "TaktEcnTxtRole.CreatedBy"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_role.createdby", "建立人", "Entity", "TaktEcnTxtRole.CreatedBy"),

        new("en-US", "entity.field.takt_wpf_ecntxt_role.createdipaddr", "Created IP", "Entity", "TaktEcnTxtRole.CreatedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_role.createdipaddr", "作成IP", "Entity", "TaktEcnTxtRole.CreatedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_role.createdipaddr", "创建 IP", "Entity", "TaktEcnTxtRole.CreatedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_role.createdipaddr", "建立 IP", "Entity", "TaktEcnTxtRole.CreatedIpAddr"),

        new("en-US", "entity.field.takt_wpf_ecntxt_role.deletedat", "Delete time", "Entity", "TaktEcnTxtRole.DeletedAt"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_role.deletedat", "削除日時", "Entity", "TaktEcnTxtRole.DeletedAt"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_role.deletedat", "删除时间", "Entity", "TaktEcnTxtRole.DeletedAt"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_role.deletedat", "刪除時間", "Entity", "TaktEcnTxtRole.DeletedAt"),

        new("en-US", "entity.field.takt_wpf_ecntxt_role.deletedby", "Deleted by", "Entity", "TaktEcnTxtRole.DeletedBy"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_role.deletedby", "削除者", "Entity", "TaktEcnTxtRole.DeletedBy"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_role.deletedby", "删除人", "Entity", "TaktEcnTxtRole.DeletedBy"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_role.deletedby", "刪除人", "Entity", "TaktEcnTxtRole.DeletedBy"),

        new("en-US", "entity.field.takt_wpf_ecntxt_role.deletedipaddr", "Delete IP", "Entity", "TaktEcnTxtRole.DeletedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_role.deletedipaddr", "IPを削除する", "Entity", "TaktEcnTxtRole.DeletedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_role.deletedipaddr", "删除IP", "Entity", "TaktEcnTxtRole.DeletedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_role.deletedipaddr", "刪除IP", "Entity", "TaktEcnTxtRole.DeletedIpAddr"),

        new("en-US", "entity.field.takt_wpf_ecntxt_role.extfield", "Extra field", "Entity", "TaktEcnTxtRole.ExtField"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_role.extfield", "拡張フィールド", "Entity", "TaktEcnTxtRole.ExtField"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_role.extfield", "扩展字段", "Entity", "TaktEcnTxtRole.ExtField"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_role.extfield", "擴展欄位", "Entity", "TaktEcnTxtRole.ExtField"),

        new("en-US", "entity.field.takt_wpf_ecntxt_role.id", "Primary key ID", "Entity", "TaktEcnTxtRole.Id"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_role.id", "主キーID", "Entity", "TaktEcnTxtRole.Id"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_role.id", "主键 Id", "Entity", "TaktEcnTxtRole.Id"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_role.id", "主鍵 Id", "Entity", "TaktEcnTxtRole.Id"),

        new("en-US", "entity.field.takt_wpf_ecntxt_role.isbuiltin", "Built-in", "Entity", "TaktEcnTxtRole.IsBuiltin"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_role.isbuiltin", "組み込みかどうか", "Entity", "TaktEcnTxtRole.IsBuiltin"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_role.isbuiltin", "是否内置", "Entity", "TaktEcnTxtRole.IsBuiltin"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_role.isbuiltin", "是否內置", "Entity", "TaktEcnTxtRole.IsBuiltin"),

        new("en-US", "entity.field.takt_wpf_ecntxt_role.isdeleted", "Deleted", "Entity", "TaktEcnTxtRole.IsDeleted"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_role.isdeleted", "削除済み", "Entity", "TaktEcnTxtRole.IsDeleted"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_role.isdeleted", "是否删除", "Entity", "TaktEcnTxtRole.IsDeleted"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_role.isdeleted", "是否刪除", "Entity", "TaktEcnTxtRole.IsDeleted"),

        new("en-US", "entity.field.takt_wpf_ecntxt_role.isenabled", "Enabled", "Entity", "TaktEcnTxtRole.IsEnabled"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_role.isenabled", "有効かどうか", "Entity", "TaktEcnTxtRole.IsEnabled"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_role.isenabled", "是否启用", "Entity", "TaktEcnTxtRole.IsEnabled"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_role.isenabled", "是否啟用", "Entity", "TaktEcnTxtRole.IsEnabled"),

        new("en-US", "entity.field.takt_wpf_ecntxt_role.remark", "Remark", "Entity", "TaktEcnTxtRole.Remark"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_role.remark", "備考", "Entity", "TaktEcnTxtRole.Remark"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_role.remark", "备注", "Entity", "TaktEcnTxtRole.Remark"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_role.remark", "備註", "Entity", "TaktEcnTxtRole.Remark"),

        new("en-US", "entity.field.takt_wpf_ecntxt_role.rolecode", "Role Code", "Entity", "TaktEcnTxtRole.RoleCode"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_role.rolecode", "ロールコード", "Entity", "TaktEcnTxtRole.RoleCode"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_role.rolecode", "角色编码", "Entity", "TaktEcnTxtRole.RoleCode"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_role.rolecode", "角色編碼", "Entity", "TaktEcnTxtRole.RoleCode"),

        new("en-US", "entity.field.takt_wpf_ecntxt_role.rolename", "Role name", "Entity", "TaktEcnTxtRole.RoleName"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_role.rolename", "ロール名", "Entity", "TaktEcnTxtRole.RoleName"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_role.rolename", "角色名称", "Entity", "TaktEcnTxtRole.RoleName"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_role.rolename", "角色名稱", "Entity", "TaktEcnTxtRole.RoleName"),

        new("en-US", "entity.field.takt_wpf_ecntxt_role.sortorder", "Sort order", "Entity", "TaktEcnTxtRole.SortOrder"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_role.sortorder", "並び順", "Entity", "TaktEcnTxtRole.SortOrder"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_role.sortorder", "排序号", "Entity", "TaktEcnTxtRole.SortOrder"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_role.sortorder", "排序號", "Entity", "TaktEcnTxtRole.SortOrder"),

        new("en-US", "entity.field.takt_wpf_ecntxt_role.updatedat", "Update time", "Entity", "TaktEcnTxtRole.UpdatedAt"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_role.updatedat", "更新時間", "Entity", "TaktEcnTxtRole.UpdatedAt"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_role.updatedat", "更新时间", "Entity", "TaktEcnTxtRole.UpdatedAt"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_role.updatedat", "更新時間", "Entity", "TaktEcnTxtRole.UpdatedAt"),

        new("en-US", "entity.field.takt_wpf_ecntxt_role.updatedby", "Updater", "Entity", "TaktEcnTxtRole.UpdatedBy"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_role.updatedby", "更新者", "Entity", "TaktEcnTxtRole.UpdatedBy"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_role.updatedby", "更新人", "Entity", "TaktEcnTxtRole.UpdatedBy"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_role.updatedby", "更新人", "Entity", "TaktEcnTxtRole.UpdatedBy"),

        new("en-US", "entity.field.takt_wpf_ecntxt_role.updatedipaddr", "Update IP", "Entity", "TaktEcnTxtRole.UpdatedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_role.updatedipaddr", "IPの更新", "Entity", "TaktEcnTxtRole.UpdatedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_role.updatedipaddr", "更新IP", "Entity", "TaktEcnTxtRole.UpdatedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_role.updatedipaddr", "更新IP", "Entity", "TaktEcnTxtRole.UpdatedIpAddr"),

        new("en-US", "entity.field.takt_wpf_ecntxt_rolemenu.createdat", "Creation Time", "Entity", "TaktEcnTxtRoleMenu.CreatedAt"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_rolemenu.createdat", "作成時間", "Entity", "TaktEcnTxtRoleMenu.CreatedAt"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_rolemenu.createdat", "创建时间", "Entity", "TaktEcnTxtRoleMenu.CreatedAt"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_rolemenu.createdat", "建立時間", "Entity", "TaktEcnTxtRoleMenu.CreatedAt"),

        new("en-US", "entity.field.takt_wpf_ecntxt_rolemenu.createdby", "Creator", "Entity", "TaktEcnTxtRoleMenu.CreatedBy"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_rolemenu.createdby", "作成者", "Entity", "TaktEcnTxtRoleMenu.CreatedBy"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_rolemenu.createdby", "创建人", "Entity", "TaktEcnTxtRoleMenu.CreatedBy"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_rolemenu.createdby", "建立人", "Entity", "TaktEcnTxtRoleMenu.CreatedBy"),

        new("en-US", "entity.field.takt_wpf_ecntxt_rolemenu.createdipaddr", "Created IP", "Entity", "TaktEcnTxtRoleMenu.CreatedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_rolemenu.createdipaddr", "作成IP", "Entity", "TaktEcnTxtRoleMenu.CreatedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_rolemenu.createdipaddr", "创建 IP", "Entity", "TaktEcnTxtRoleMenu.CreatedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_rolemenu.createdipaddr", "建立 IP", "Entity", "TaktEcnTxtRoleMenu.CreatedIpAddr"),

        new("en-US", "entity.field.takt_wpf_ecntxt_rolemenu.deletedat", "Delete time", "Entity", "TaktEcnTxtRoleMenu.DeletedAt"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_rolemenu.deletedat", "削除日時", "Entity", "TaktEcnTxtRoleMenu.DeletedAt"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_rolemenu.deletedat", "删除时间", "Entity", "TaktEcnTxtRoleMenu.DeletedAt"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_rolemenu.deletedat", "刪除時間", "Entity", "TaktEcnTxtRoleMenu.DeletedAt"),

        new("en-US", "entity.field.takt_wpf_ecntxt_rolemenu.deletedby", "Deleted by", "Entity", "TaktEcnTxtRoleMenu.DeletedBy"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_rolemenu.deletedby", "削除者", "Entity", "TaktEcnTxtRoleMenu.DeletedBy"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_rolemenu.deletedby", "删除人", "Entity", "TaktEcnTxtRoleMenu.DeletedBy"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_rolemenu.deletedby", "刪除人", "Entity", "TaktEcnTxtRoleMenu.DeletedBy"),

        new("en-US", "entity.field.takt_wpf_ecntxt_rolemenu.deletedipaddr", "Delete IP", "Entity", "TaktEcnTxtRoleMenu.DeletedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_rolemenu.deletedipaddr", "IPを削除する", "Entity", "TaktEcnTxtRoleMenu.DeletedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_rolemenu.deletedipaddr", "删除IP", "Entity", "TaktEcnTxtRoleMenu.DeletedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_rolemenu.deletedipaddr", "刪除IP", "Entity", "TaktEcnTxtRoleMenu.DeletedIpAddr"),

        new("en-US", "entity.field.takt_wpf_ecntxt_rolemenu.extfield", "Extra field", "Entity", "TaktEcnTxtRoleMenu.ExtField"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_rolemenu.extfield", "拡張フィールド", "Entity", "TaktEcnTxtRoleMenu.ExtField"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_rolemenu.extfield", "扩展字段", "Entity", "TaktEcnTxtRoleMenu.ExtField"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_rolemenu.extfield", "擴展欄位", "Entity", "TaktEcnTxtRoleMenu.ExtField"),

        new("en-US", "entity.field.takt_wpf_ecntxt_rolemenu.id", "Primary key ID", "Entity", "TaktEcnTxtRoleMenu.Id"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_rolemenu.id", "主キーID", "Entity", "TaktEcnTxtRoleMenu.Id"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_rolemenu.id", "主键 Id", "Entity", "TaktEcnTxtRoleMenu.Id"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_rolemenu.id", "主鍵 Id", "Entity", "TaktEcnTxtRoleMenu.Id"),

        new("en-US", "entity.field.takt_wpf_ecntxt_rolemenu.isdeleted", "Deleted", "Entity", "TaktEcnTxtRoleMenu.IsDeleted"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_rolemenu.isdeleted", "削除済み", "Entity", "TaktEcnTxtRoleMenu.IsDeleted"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_rolemenu.isdeleted", "是否删除", "Entity", "TaktEcnTxtRoleMenu.IsDeleted"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_rolemenu.isdeleted", "是否刪除", "Entity", "TaktEcnTxtRoleMenu.IsDeleted"),

        new("en-US", "entity.field.takt_wpf_ecntxt_rolemenu.isgranted", "Granted", "Entity", "TaktEcnTxtRoleMenu.IsGranted"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_rolemenu.isgranted", "付与済みかどうか", "Entity", "TaktEcnTxtRoleMenu.IsGranted"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_rolemenu.isgranted", "是否授予", "Entity", "TaktEcnTxtRoleMenu.IsGranted"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_rolemenu.isgranted", "是否授予", "Entity", "TaktEcnTxtRoleMenu.IsGranted"),

        new("en-US", "entity.field.takt_wpf_ecntxt_rolemenu.menucode", "Menu code", "Entity", "TaktEcnTxtRoleMenu.MenuCode"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_rolemenu.menucode", "メニューコード", "Entity", "TaktEcnTxtRoleMenu.MenuCode"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_rolemenu.menucode", "菜单编码", "Entity", "TaktEcnTxtRoleMenu.MenuCode"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_rolemenu.menucode", "選單編碼", "Entity", "TaktEcnTxtRoleMenu.MenuCode"),

        new("en-US", "entity.field.takt_wpf_ecntxt_rolemenu.remark", "Remark", "Entity", "TaktEcnTxtRoleMenu.Remark"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_rolemenu.remark", "備考", "Entity", "TaktEcnTxtRoleMenu.Remark"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_rolemenu.remark", "备注", "Entity", "TaktEcnTxtRoleMenu.Remark"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_rolemenu.remark", "備註", "Entity", "TaktEcnTxtRoleMenu.Remark"),

        new("en-US", "entity.field.takt_wpf_ecntxt_rolemenu.rolecode", "Role Code", "Entity", "TaktEcnTxtRoleMenu.RoleCode"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_rolemenu.rolecode", "ロールコード", "Entity", "TaktEcnTxtRoleMenu.RoleCode"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_rolemenu.rolecode", "角色编码", "Entity", "TaktEcnTxtRoleMenu.RoleCode"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_rolemenu.rolecode", "角色編碼", "Entity", "TaktEcnTxtRoleMenu.RoleCode"),

        new("en-US", "entity.field.takt_wpf_ecntxt_rolemenu.updatedat", "Update time", "Entity", "TaktEcnTxtRoleMenu.UpdatedAt"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_rolemenu.updatedat", "更新時間", "Entity", "TaktEcnTxtRoleMenu.UpdatedAt"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_rolemenu.updatedat", "更新时间", "Entity", "TaktEcnTxtRoleMenu.UpdatedAt"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_rolemenu.updatedat", "更新時間", "Entity", "TaktEcnTxtRoleMenu.UpdatedAt"),

        new("en-US", "entity.field.takt_wpf_ecntxt_rolemenu.updatedby", "Updater", "Entity", "TaktEcnTxtRoleMenu.UpdatedBy"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_rolemenu.updatedby", "更新者", "Entity", "TaktEcnTxtRoleMenu.UpdatedBy"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_rolemenu.updatedby", "更新人", "Entity", "TaktEcnTxtRoleMenu.UpdatedBy"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_rolemenu.updatedby", "更新人", "Entity", "TaktEcnTxtRoleMenu.UpdatedBy"),

        new("en-US", "entity.field.takt_wpf_ecntxt_rolemenu.updatedipaddr", "Update IP", "Entity", "TaktEcnTxtRoleMenu.UpdatedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_rolemenu.updatedipaddr", "IPの更新", "Entity", "TaktEcnTxtRoleMenu.UpdatedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_rolemenu.updatedipaddr", "更新IP", "Entity", "TaktEcnTxtRoleMenu.UpdatedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_rolemenu.updatedipaddr", "更新IP", "Entity", "TaktEcnTxtRoleMenu.UpdatedIpAddr"),

        new("en-US", "entity.field.takt_wpf_ecntxt_translation.createdat", "Creation Time", "Entity", "TaktEcnTxtTranslation.CreatedAt"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_translation.createdat", "作成時間", "Entity", "TaktEcnTxtTranslation.CreatedAt"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_translation.createdat", "创建时间", "Entity", "TaktEcnTxtTranslation.CreatedAt"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_translation.createdat", "建立時間", "Entity", "TaktEcnTxtTranslation.CreatedAt"),

        new("en-US", "entity.field.takt_wpf_ecntxt_translation.createdby", "Creator", "Entity", "TaktEcnTxtTranslation.CreatedBy"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_translation.createdby", "作成者", "Entity", "TaktEcnTxtTranslation.CreatedBy"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_translation.createdby", "创建人", "Entity", "TaktEcnTxtTranslation.CreatedBy"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_translation.createdby", "建立人", "Entity", "TaktEcnTxtTranslation.CreatedBy"),

        new("en-US", "entity.field.takt_wpf_ecntxt_translation.createdipaddr", "Created IP", "Entity", "TaktEcnTxtTranslation.CreatedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_translation.createdipaddr", "作成IP", "Entity", "TaktEcnTxtTranslation.CreatedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_translation.createdipaddr", "创建 IP", "Entity", "TaktEcnTxtTranslation.CreatedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_translation.createdipaddr", "建立 IP", "Entity", "TaktEcnTxtTranslation.CreatedIpAddr"),

        new("en-US", "entity.field.takt_wpf_ecntxt_translation.deletedat", "Delete time", "Entity", "TaktEcnTxtTranslation.DeletedAt"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_translation.deletedat", "削除日時", "Entity", "TaktEcnTxtTranslation.DeletedAt"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_translation.deletedat", "删除时间", "Entity", "TaktEcnTxtTranslation.DeletedAt"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_translation.deletedat", "刪除時間", "Entity", "TaktEcnTxtTranslation.DeletedAt"),

        new("en-US", "entity.field.takt_wpf_ecntxt_translation.deletedby", "Deleted by", "Entity", "TaktEcnTxtTranslation.DeletedBy"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_translation.deletedby", "削除者", "Entity", "TaktEcnTxtTranslation.DeletedBy"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_translation.deletedby", "删除人", "Entity", "TaktEcnTxtTranslation.DeletedBy"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_translation.deletedby", "刪除人", "Entity", "TaktEcnTxtTranslation.DeletedBy"),

        new("en-US", "entity.field.takt_wpf_ecntxt_translation.deletedipaddr", "Delete IP", "Entity", "TaktEcnTxtTranslation.DeletedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_translation.deletedipaddr", "IPを削除する", "Entity", "TaktEcnTxtTranslation.DeletedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_translation.deletedipaddr", "删除IP", "Entity", "TaktEcnTxtTranslation.DeletedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_translation.deletedipaddr", "刪除IP", "Entity", "TaktEcnTxtTranslation.DeletedIpAddr"),

        new("en-US", "entity.field.takt_wpf_ecntxt_translation.description", "Description", "Entity", "TaktEcnTxtTranslation.Description"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_translation.description", "説明", "Entity", "TaktEcnTxtTranslation.Description"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_translation.description", "说明", "Entity", "TaktEcnTxtTranslation.Description"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_translation.description", "說明", "Entity", "TaktEcnTxtTranslation.Description"),

        new("en-US", "entity.field.takt_wpf_ecntxt_translation.extfield", "Extra field", "Entity", "TaktEcnTxtTranslation.ExtField"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_translation.extfield", "拡張フィールド", "Entity", "TaktEcnTxtTranslation.ExtField"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_translation.extfield", "扩展字段", "Entity", "TaktEcnTxtTranslation.ExtField"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_translation.extfield", "擴展欄位", "Entity", "TaktEcnTxtTranslation.ExtField"),

        new("en-US", "entity.field.takt_wpf_ecntxt_translation.id", "Primary key ID", "Entity", "TaktEcnTxtTranslation.Id"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_translation.id", "主キーID", "Entity", "TaktEcnTxtTranslation.Id"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_translation.id", "主键 Id", "Entity", "TaktEcnTxtTranslation.Id"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_translation.id", "主鍵 Id", "Entity", "TaktEcnTxtTranslation.Id"),

        new("en-US", "entity.field.takt_wpf_ecntxt_translation.isdeleted", "Deleted", "Entity", "TaktEcnTxtTranslation.IsDeleted"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_translation.isdeleted", "削除済み", "Entity", "TaktEcnTxtTranslation.IsDeleted"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_translation.isdeleted", "是否删除", "Entity", "TaktEcnTxtTranslation.IsDeleted"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_translation.isdeleted", "是否刪除", "Entity", "TaktEcnTxtTranslation.IsDeleted"),

        new("en-US", "entity.field.takt_wpf_ecntxt_translation.culturecode", "Culture Code", "Entity", "TaktEcnTxtTranslation.CultureCode"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_translation.culturecode", "言語コード", "Entity", "TaktEcnTxtTranslation.CultureCode"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_translation.culturecode", "语言代码", "Entity", "TaktEcnTxtTranslation.CultureCode"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_translation.culturecode", "語言代碼", "Entity", "TaktEcnTxtTranslation.CultureCode"),

        new("en-US", "entity.field.takt_wpf_ecntxt_translation.module", "Module", "Entity", "TaktEcnTxtTranslation.Module"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_translation.module", "モジュール", "Entity", "TaktEcnTxtTranslation.Module"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_translation.module", "模块", "Entity", "TaktEcnTxtTranslation.Module"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_translation.module", "模組", "Entity", "TaktEcnTxtTranslation.Module"),

        new("en-US", "entity.field.takt_wpf_ecntxt_translation.remark", "Remark", "Entity", "TaktEcnTxtTranslation.Remark"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_translation.remark", "備考", "Entity", "TaktEcnTxtTranslation.Remark"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_translation.remark", "备注", "Entity", "TaktEcnTxtTranslation.Remark"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_translation.remark", "備註", "Entity", "TaktEcnTxtTranslation.Remark"),

        new("en-US", "entity.field.takt_wpf_ecntxt_translation.sortorder", "Sort order", "Entity", "TaktEcnTxtTranslation.SortOrder"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_translation.sortorder", "並び順", "Entity", "TaktEcnTxtTranslation.SortOrder"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_translation.sortorder", "排序号", "Entity", "TaktEcnTxtTranslation.SortOrder"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_translation.sortorder", "排序號", "Entity", "TaktEcnTxtTranslation.SortOrder"),

        new("en-US", "entity.field.takt_wpf_ecntxt_translation.transkey", "Translation Key", "Entity", "TaktEcnTxtTranslation.TransKey"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_translation.transkey", "翻訳キー", "Entity", "TaktEcnTxtTranslation.TransKey"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_translation.transkey", "翻译键", "Entity", "TaktEcnTxtTranslation.TransKey"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_translation.transkey", "翻譯鍵", "Entity", "TaktEcnTxtTranslation.TransKey"),

        new("en-US", "entity.field.takt_wpf_ecntxt_translation.transvalue", "Translation Value", "Entity", "TaktEcnTxtTranslation.TransValue"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_translation.transvalue", "翻訳値", "Entity", "TaktEcnTxtTranslation.TransValue"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_translation.transvalue", "翻译值", "Entity", "TaktEcnTxtTranslation.TransValue"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_translation.transvalue", "翻譯值", "Entity", "TaktEcnTxtTranslation.TransValue"),

        new("en-US", "entity.field.takt_wpf_ecntxt_translation.updatedat", "Update time", "Entity", "TaktEcnTxtTranslation.UpdatedAt"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_translation.updatedat", "更新時間", "Entity", "TaktEcnTxtTranslation.UpdatedAt"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_translation.updatedat", "更新时间", "Entity", "TaktEcnTxtTranslation.UpdatedAt"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_translation.updatedat", "更新時間", "Entity", "TaktEcnTxtTranslation.UpdatedAt"),

        new("en-US", "entity.field.takt_wpf_ecntxt_translation.updatedby", "Updater", "Entity", "TaktEcnTxtTranslation.UpdatedBy"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_translation.updatedby", "更新者", "Entity", "TaktEcnTxtTranslation.UpdatedBy"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_translation.updatedby", "更新人", "Entity", "TaktEcnTxtTranslation.UpdatedBy"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_translation.updatedby", "更新人", "Entity", "TaktEcnTxtTranslation.UpdatedBy"),

        new("en-US", "entity.field.takt_wpf_ecntxt_translation.updatedipaddr", "Update IP", "Entity", "TaktEcnTxtTranslation.UpdatedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_translation.updatedipaddr", "IPの更新", "Entity", "TaktEcnTxtTranslation.UpdatedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_translation.updatedipaddr", "更新IP", "Entity", "TaktEcnTxtTranslation.UpdatedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_translation.updatedipaddr", "更新IP", "Entity", "TaktEcnTxtTranslation.UpdatedIpAddr"),

        new("en-US", "entity.field.takt_wpf_ecntxt_user.avatar", "Avatar", "Entity", "TaktEcnTxtUser.Avatar"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_user.avatar", "アバター", "Entity", "TaktEcnTxtUser.Avatar"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_user.avatar", "头像", "Entity", "TaktEcnTxtUser.Avatar"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_user.avatar", "頭像", "Entity", "TaktEcnTxtUser.Avatar"),

        new("en-US", "entity.field.takt_wpf_ecntxt_user.createdat", "Creation Time", "Entity", "TaktEcnTxtUser.CreatedAt"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_user.createdat", "作成時間", "Entity", "TaktEcnTxtUser.CreatedAt"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_user.createdat", "创建时间", "Entity", "TaktEcnTxtUser.CreatedAt"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_user.createdat", "建立時間", "Entity", "TaktEcnTxtUser.CreatedAt"),

        new("en-US", "entity.field.takt_wpf_ecntxt_user.createdby", "Creator", "Entity", "TaktEcnTxtUser.CreatedBy"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_user.createdby", "作成者", "Entity", "TaktEcnTxtUser.CreatedBy"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_user.createdby", "创建人", "Entity", "TaktEcnTxtUser.CreatedBy"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_user.createdby", "建立人", "Entity", "TaktEcnTxtUser.CreatedBy"),

        new("en-US", "entity.field.takt_wpf_ecntxt_user.createdipaddr", "Created IP", "Entity", "TaktEcnTxtUser.CreatedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_user.createdipaddr", "作成IP", "Entity", "TaktEcnTxtUser.CreatedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_user.createdipaddr", "创建 IP", "Entity", "TaktEcnTxtUser.CreatedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_user.createdipaddr", "建立 IP", "Entity", "TaktEcnTxtUser.CreatedIpAddr"),

        new("en-US", "entity.field.takt_wpf_ecntxt_user.deletedat", "Delete time", "Entity", "TaktEcnTxtUser.DeletedAt"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_user.deletedat", "削除日時", "Entity", "TaktEcnTxtUser.DeletedAt"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_user.deletedat", "删除时间", "Entity", "TaktEcnTxtUser.DeletedAt"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_user.deletedat", "刪除時間", "Entity", "TaktEcnTxtUser.DeletedAt"),

        new("en-US", "entity.field.takt_wpf_ecntxt_user.deletedby", "Deleted by", "Entity", "TaktEcnTxtUser.DeletedBy"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_user.deletedby", "削除者", "Entity", "TaktEcnTxtUser.DeletedBy"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_user.deletedby", "删除人", "Entity", "TaktEcnTxtUser.DeletedBy"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_user.deletedby", "刪除人", "Entity", "TaktEcnTxtUser.DeletedBy"),

        new("en-US", "entity.field.takt_wpf_ecntxt_user.deletedipaddr", "Delete IP", "Entity", "TaktEcnTxtUser.DeletedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_user.deletedipaddr", "IPを削除する", "Entity", "TaktEcnTxtUser.DeletedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_user.deletedipaddr", "删除IP", "Entity", "TaktEcnTxtUser.DeletedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_user.deletedipaddr", "刪除IP", "Entity", "TaktEcnTxtUser.DeletedIpAddr"),

        new("en-US", "entity.field.takt_wpf_ecntxt_user.email", "Email address", "Entity", "TaktEcnTxtUser.Email"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_user.email", "メールアドレス", "Entity", "TaktEcnTxtUser.Email"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_user.email", "邮件地址", "Entity", "TaktEcnTxtUser.Email"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_user.email", "郵件地址", "Entity", "TaktEcnTxtUser.Email"),

        new("en-US", "entity.field.takt_wpf_ecntxt_user.displayname", "Display name", "Entity", "TaktEcnTxtUser.DisplayName"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_user.displayname", "表示名", "Entity", "TaktEcnTxtUser.DisplayName"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_user.displayname", "显示名称", "Entity", "TaktEcnTxtUser.DisplayName"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_user.displayname", "顯示名稱", "Entity", "TaktEcnTxtUser.DisplayName"),

        new("en-US", "entity.field.takt_wpf_ecntxt_user.extfield", "Extra field", "Entity", "TaktEcnTxtUser.ExtField"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_user.extfield", "拡張フィールド", "Entity", "TaktEcnTxtUser.ExtField"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_user.extfield", "扩展字段", "Entity", "TaktEcnTxtUser.ExtField"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_user.extfield", "擴展欄位", "Entity", "TaktEcnTxtUser.ExtField"),

        new("en-US", "entity.field.takt_wpf_ecntxt_user.id", "Primary key ID", "Entity", "TaktEcnTxtUser.Id"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_user.id", "主キーID", "Entity", "TaktEcnTxtUser.Id"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_user.id", "主键 Id", "Entity", "TaktEcnTxtUser.Id"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_user.id", "主鍵 Id", "Entity", "TaktEcnTxtUser.Id"),

        new("en-US", "entity.field.takt_wpf_ecntxt_user.isbuiltin", "Built-in", "Entity", "TaktEcnTxtUser.IsBuiltin"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_user.isbuiltin", "組み込みかどうか", "Entity", "TaktEcnTxtUser.IsBuiltin"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_user.isbuiltin", "是否内置", "Entity", "TaktEcnTxtUser.IsBuiltin"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_user.isbuiltin", "是否內置", "Entity", "TaktEcnTxtUser.IsBuiltin"),

        new("en-US", "entity.field.takt_wpf_ecntxt_user.isdeleted", "Deleted", "Entity", "TaktEcnTxtUser.IsDeleted"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_user.isdeleted", "削除済み", "Entity", "TaktEcnTxtUser.IsDeleted"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_user.isdeleted", "是否删除", "Entity", "TaktEcnTxtUser.IsDeleted"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_user.isdeleted", "是否刪除", "Entity", "TaktEcnTxtUser.IsDeleted"),

        new("en-US", "entity.field.takt_wpf_ecntxt_user.isenabled", "Enabled", "Entity", "TaktEcnTxtUser.IsEnabled"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_user.isenabled", "有効かどうか", "Entity", "TaktEcnTxtUser.IsEnabled"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_user.isenabled", "是否启用", "Entity", "TaktEcnTxtUser.IsEnabled"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_user.isenabled", "是否啟用", "Entity", "TaktEcnTxtUser.IsEnabled"),

        new("en-US", "entity.field.takt_wpf_ecntxt_user.passwordhash", "Password hash", "Entity", "TaktEcnTxtUser.PasswordHash"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_user.passwordhash", "パスワードハッシュ", "Entity", "TaktEcnTxtUser.PasswordHash"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_user.passwordhash", "密码哈希", "Entity", "TaktEcnTxtUser.PasswordHash"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_user.passwordhash", "密碼雜湊", "Entity", "TaktEcnTxtUser.PasswordHash"),

        new("en-US", "entity.field.takt_wpf_ecntxt_user.remark", "Remark", "Entity", "TaktEcnTxtUser.Remark"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_user.remark", "備考", "Entity", "TaktEcnTxtUser.Remark"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_user.remark", "备注", "Entity", "TaktEcnTxtUser.Remark"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_user.remark", "備註", "Entity", "TaktEcnTxtUser.Remark"),

        new("en-US", "entity.field.takt_wpf_ecntxt_user.sortorder", "Sort order", "Entity", "TaktEcnTxtUser.SortOrder"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_user.sortorder", "並び順", "Entity", "TaktEcnTxtUser.SortOrder"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_user.sortorder", "排序号", "Entity", "TaktEcnTxtUser.SortOrder"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_user.sortorder", "排序號", "Entity", "TaktEcnTxtUser.SortOrder"),

        new("en-US", "entity.field.takt_wpf_ecntxt_user.updatedat", "Update time", "Entity", "TaktEcnTxtUser.UpdatedAt"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_user.updatedat", "更新時間", "Entity", "TaktEcnTxtUser.UpdatedAt"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_user.updatedat", "更新时间", "Entity", "TaktEcnTxtUser.UpdatedAt"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_user.updatedat", "更新時間", "Entity", "TaktEcnTxtUser.UpdatedAt"),

        new("en-US", "entity.field.takt_wpf_ecntxt_user.updatedby", "Updater", "Entity", "TaktEcnTxtUser.UpdatedBy"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_user.updatedby", "更新者", "Entity", "TaktEcnTxtUser.UpdatedBy"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_user.updatedby", "更新人", "Entity", "TaktEcnTxtUser.UpdatedBy"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_user.updatedby", "更新人", "Entity", "TaktEcnTxtUser.UpdatedBy"),

        new("en-US", "entity.field.takt_wpf_ecntxt_user.updatedipaddr", "Update IP", "Entity", "TaktEcnTxtUser.UpdatedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_user.updatedipaddr", "IPの更新", "Entity", "TaktEcnTxtUser.UpdatedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_user.updatedipaddr", "更新IP", "Entity", "TaktEcnTxtUser.UpdatedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_user.updatedipaddr", "更新IP", "Entity", "TaktEcnTxtUser.UpdatedIpAddr"),

        new("en-US", "entity.field.takt_wpf_ecntxt_user.username", "User code", "Entity", "TaktEcnTxtUser.UserName"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_user.username", "ユーザーコード", "Entity", "TaktEcnTxtUser.UserName"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_user.username", "用户编码", "Entity", "TaktEcnTxtUser.UserName"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_user.username", "用戶編碼", "Entity", "TaktEcnTxtUser.UserName"),

        new("en-US", "entity.field.takt_wpf_ecntxt_user.usertype", "User type", "Entity", "TaktEcnTxtUser.UserType"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_user.usertype", "ユーザータイプ", "Entity", "TaktEcnTxtUser.UserType"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_user.usertype", "用户类型", "Entity", "TaktEcnTxtUser.UserType"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_user.usertype", "用戶類型", "Entity", "TaktEcnTxtUser.UserType"),

        new("en-US", "entity.field.takt_wpf_ecntxt_userrole.createdat", "Creation Time", "Entity", "TaktEcnTxtUserRole.CreatedAt"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_userrole.createdat", "作成時間", "Entity", "TaktEcnTxtUserRole.CreatedAt"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_userrole.createdat", "创建时间", "Entity", "TaktEcnTxtUserRole.CreatedAt"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_userrole.createdat", "建立時間", "Entity", "TaktEcnTxtUserRole.CreatedAt"),

        new("en-US", "entity.field.takt_wpf_ecntxt_userrole.createdby", "Creator", "Entity", "TaktEcnTxtUserRole.CreatedBy"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_userrole.createdby", "作成者", "Entity", "TaktEcnTxtUserRole.CreatedBy"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_userrole.createdby", "创建人", "Entity", "TaktEcnTxtUserRole.CreatedBy"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_userrole.createdby", "建立人", "Entity", "TaktEcnTxtUserRole.CreatedBy"),

        new("en-US", "entity.field.takt_wpf_ecntxt_userrole.createdipaddr", "Created IP", "Entity", "TaktEcnTxtUserRole.CreatedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_userrole.createdipaddr", "作成IP", "Entity", "TaktEcnTxtUserRole.CreatedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_userrole.createdipaddr", "创建 IP", "Entity", "TaktEcnTxtUserRole.CreatedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_userrole.createdipaddr", "建立 IP", "Entity", "TaktEcnTxtUserRole.CreatedIpAddr"),

        new("en-US", "entity.field.takt_wpf_ecntxt_userrole.deletedat", "Delete time", "Entity", "TaktEcnTxtUserRole.DeletedAt"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_userrole.deletedat", "削除日時", "Entity", "TaktEcnTxtUserRole.DeletedAt"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_userrole.deletedat", "删除时间", "Entity", "TaktEcnTxtUserRole.DeletedAt"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_userrole.deletedat", "刪除時間", "Entity", "TaktEcnTxtUserRole.DeletedAt"),

        new("en-US", "entity.field.takt_wpf_ecntxt_userrole.deletedby", "Deleted by", "Entity", "TaktEcnTxtUserRole.DeletedBy"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_userrole.deletedby", "削除者", "Entity", "TaktEcnTxtUserRole.DeletedBy"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_userrole.deletedby", "删除人", "Entity", "TaktEcnTxtUserRole.DeletedBy"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_userrole.deletedby", "刪除人", "Entity", "TaktEcnTxtUserRole.DeletedBy"),

        new("en-US", "entity.field.takt_wpf_ecntxt_userrole.deletedipaddr", "Delete IP", "Entity", "TaktEcnTxtUserRole.DeletedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_userrole.deletedipaddr", "IPを削除する", "Entity", "TaktEcnTxtUserRole.DeletedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_userrole.deletedipaddr", "删除IP", "Entity", "TaktEcnTxtUserRole.DeletedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_userrole.deletedipaddr", "刪除IP", "Entity", "TaktEcnTxtUserRole.DeletedIpAddr"),

        new("en-US", "entity.field.takt_wpf_ecntxt_userrole.extfield", "Extra field", "Entity", "TaktEcnTxtUserRole.ExtField"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_userrole.extfield", "拡張フィールド", "Entity", "TaktEcnTxtUserRole.ExtField"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_userrole.extfield", "扩展字段", "Entity", "TaktEcnTxtUserRole.ExtField"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_userrole.extfield", "擴展欄位", "Entity", "TaktEcnTxtUserRole.ExtField"),

        new("en-US", "entity.field.takt_wpf_ecntxt_userrole.id", "Primary key ID", "Entity", "TaktEcnTxtUserRole.Id"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_userrole.id", "主キーID", "Entity", "TaktEcnTxtUserRole.Id"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_userrole.id", "主键 Id", "Entity", "TaktEcnTxtUserRole.Id"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_userrole.id", "主鍵 Id", "Entity", "TaktEcnTxtUserRole.Id"),

        new("en-US", "entity.field.takt_wpf_ecntxt_userrole.isdeleted", "Deleted", "Entity", "TaktEcnTxtUserRole.IsDeleted"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_userrole.isdeleted", "削除済み", "Entity", "TaktEcnTxtUserRole.IsDeleted"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_userrole.isdeleted", "是否删除", "Entity", "TaktEcnTxtUserRole.IsDeleted"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_userrole.isdeleted", "是否刪除", "Entity", "TaktEcnTxtUserRole.IsDeleted"),

        new("en-US", "entity.field.takt_wpf_ecntxt_userrole.remark", "Remark", "Entity", "TaktEcnTxtUserRole.Remark"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_userrole.remark", "備考", "Entity", "TaktEcnTxtUserRole.Remark"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_userrole.remark", "备注", "Entity", "TaktEcnTxtUserRole.Remark"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_userrole.remark", "備註", "Entity", "TaktEcnTxtUserRole.Remark"),

        new("en-US", "entity.field.takt_wpf_ecntxt_userrole.rolecode", "Role Code", "Entity", "TaktEcnTxtUserRole.RoleCode"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_userrole.rolecode", "ロールコード", "Entity", "TaktEcnTxtUserRole.RoleCode"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_userrole.rolecode", "角色编码", "Entity", "TaktEcnTxtUserRole.RoleCode"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_userrole.rolecode", "角色編碼", "Entity", "TaktEcnTxtUserRole.RoleCode"),

        new("en-US", "entity.field.takt_wpf_ecntxt_userrole.updatedat", "Update time", "Entity", "TaktEcnTxtUserRole.UpdatedAt"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_userrole.updatedat", "更新時間", "Entity", "TaktEcnTxtUserRole.UpdatedAt"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_userrole.updatedat", "更新时间", "Entity", "TaktEcnTxtUserRole.UpdatedAt"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_userrole.updatedat", "更新時間", "Entity", "TaktEcnTxtUserRole.UpdatedAt"),

        new("en-US", "entity.field.takt_wpf_ecntxt_userrole.updatedby", "Updater", "Entity", "TaktEcnTxtUserRole.UpdatedBy"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_userrole.updatedby", "更新者", "Entity", "TaktEcnTxtUserRole.UpdatedBy"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_userrole.updatedby", "更新人", "Entity", "TaktEcnTxtUserRole.UpdatedBy"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_userrole.updatedby", "更新人", "Entity", "TaktEcnTxtUserRole.UpdatedBy"),

        new("en-US", "entity.field.takt_wpf_ecntxt_userrole.updatedipaddr", "Update IP", "Entity", "TaktEcnTxtUserRole.UpdatedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_userrole.updatedipaddr", "IPの更新", "Entity", "TaktEcnTxtUserRole.UpdatedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_userrole.updatedipaddr", "更新IP", "Entity", "TaktEcnTxtUserRole.UpdatedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_userrole.updatedipaddr", "更新IP", "Entity", "TaktEcnTxtUserRole.UpdatedIpAddr"),

        new("en-US", "entity.field.takt_wpf_ecntxt_userrole.username", "User code", "Entity", "TaktEcnTxtUserRole.UserName"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_userrole.username", "ユーザーコード", "Entity", "TaktEcnTxtUserRole.UserName"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_userrole.username", "用户编码", "Entity", "TaktEcnTxtUserRole.UserName"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_userrole.username", "用戶編碼", "Entity", "TaktEcnTxtUserRole.UserName"),

        new("en-US", "entity.role.enduser", "End user", "User", "角色用户"),
        new("ja-JP", "entity.role.enduser", "エンドユーザー", "User", "角色用户"),
        new("zh-CN", "entity.role.enduser", "终端用户", "User", "角色用户"),
        new("zh-HK", "entity.role.enduser", "終端用戶", "User", "角色用户"),

        new("en-US", "entity.role.guest", "Guest user", "User", "角色用户"),
        new("ja-JP", "entity.role.guest", "ゲストユーザー", "User", "角色用户"),
        new("zh-CN", "entity.role.guest", "来宾用户", "User", "角色用户"),
        new("zh-HK", "entity.role.guest", "來賓用戶", "User", "角色用户"),

        new("en-US", "entity.role.super", "Super user", "User", "角色用户"),
        new("ja-JP", "entity.role.super", "スーパーユーザー", "User", "角色用户"),
        new("zh-CN", "entity.role.super", "超级用户", "User", "角色用户"),
        new("zh-HK", "entity.role.super", "超級用戶", "User", "角色用户"),

        new("en-US", "entity.table.pp_sapecn", "SAP master engineering change table", "Entity", "TaktPpSapEcn"),
        new("ja-JP", "entity.table.pp_sapecn", "SAP主設計変更表", "Entity", "TaktPpSapEcn"),
        new("zh-CN", "entity.table.pp_sapecn", "SAP主设变表", "Entity", "TaktPpSapEcn"),
        new("zh-HK", "entity.table.pp_sapecn", "SAP主設變表", "Entity", "TaktPpSapEcn"),

        new("en-US", "entity.table.pp_sapecnsub", "SAP secondary engineering change table", "Entity", "TaktPpSapEcnSub"),
        new("ja-JP", "entity.table.pp_sapecnsub", "SAP二次設計変更表", "Entity", "TaktPpSapEcnSub"),
        new("zh-CN", "entity.table.pp_sapecnsub", "SAP次设变表", "Entity", "TaktPpSapEcnSub"),
        new("zh-HK", "entity.table.pp_sapecnsub", "SAP次設變表", "Entity", "TaktPpSapEcnSub"),

        new("en-US", "entity.table.takt_wpf_ecntxt_echeader", "EcHeader", "Entity", "TaktSourceEcHeader"),
        new("ja-JP", "entity.table.takt_wpf_ecntxt_echeader", "設変ヘッダ", "Entity", "TaktSourceEcHeader"),
        new("zh-CN", "entity.table.takt_wpf_ecntxt_echeader", "设变主表", "Entity", "TaktSourceEcHeader"),
        new("zh-HK", "entity.table.takt_wpf_ecntxt_echeader", "設變主表", "Entity", "TaktSourceEcHeader"),

        new("en-US", "entity.table.takt_wpf_ecntxt_ecline", "EcLine", "Entity", "TaktSourceEcLine"),
        new("ja-JP", "entity.table.takt_wpf_ecntxt_ecline", "設変明細行", "Entity", "TaktSourceEcLine"),
        new("zh-CN", "entity.table.takt_wpf_ecntxt_ecline", "设变子表", "Entity", "TaktSourceEcLine"),
        new("zh-HK", "entity.table.takt_wpf_ecntxt_ecline", "設變子表", "Entity", "TaktSourceEcLine"),

        new("en-US", "entity.table.takt_wpf_ecntxt_culture", "Culture Information Table", "Entity", "TaktEcnTxtCulture"),
        new("ja-JP", "entity.table.takt_wpf_ecntxt_culture", "言語情報表", "Entity", "TaktEcnTxtCulture"),
        new("zh-CN", "entity.table.takt_wpf_ecntxt_culture", "语言信息表", "Entity", "TaktEcnTxtCulture"),
        new("zh-HK", "entity.table.takt_wpf_ecntxt_culture", "語言資訊表", "Entity", "TaktEcnTxtCulture"),

        new("en-US", "entity.table.takt_wpf_ecntxt_operlog", "Operation log table", "Entity", "TaktEcnTxtOperLog"),
        new("ja-JP", "entity.table.takt_wpf_ecntxt_operlog", "操作ログテーブル", "Entity", "TaktEcnTxtOperLog"),
        new("zh-CN", "entity.table.takt_wpf_ecntxt_operlog", "操作日志表", "Entity", "TaktEcnTxtOperLog"),
        new("zh-HK", "entity.table.takt_wpf_ecntxt_operlog", "操作日誌表", "Entity", "TaktEcnTxtOperLog"),

        new("en-US", "entity.table.takt_wpf_ecntxt_menu", "Menu information table", "Entity", "TaktEcnTxtMenu"),
        new("ja-JP", "entity.table.takt_wpf_ecntxt_menu", "メニュー情報表", "Entity", "TaktEcnTxtMenu"),
        new("zh-CN", "entity.table.takt_wpf_ecntxt_menu", "系统菜单表", "Entity", "TaktEcnTxtMenu"),
        new("zh-HK", "entity.table.takt_wpf_ecntxt_menu", "系統選單表", "Entity", "TaktEcnTxtMenu"),

        new("en-US", "entity.table.takt_wpf_ecntxt_role", "Role information table", "Entity", "TaktEcnTxtRole"),
        new("ja-JP", "entity.table.takt_wpf_ecntxt_role", "ロール情報テーブル", "Entity", "TaktEcnTxtRole"),
        new("zh-CN", "entity.table.takt_wpf_ecntxt_role", "系统角色表", "Entity", "TaktEcnTxtRole"),
        new("zh-HK", "entity.table.takt_wpf_ecntxt_role", "系統角色表", "Entity", "TaktEcnTxtRole"),

        new("en-US", "entity.table.takt_wpf_ecntxt_rolemenu", "Role Menus table", "Entity", "TaktEcnTxtRoleMenu"),
        new("ja-JP", "entity.table.takt_wpf_ecntxt_rolemenu", "ロールメニュー表", "Entity", "TaktEcnTxtRoleMenu"),
        new("zh-CN", "entity.table.takt_wpf_ecntxt_rolemenu", "角色菜单表", "Entity", "TaktEcnTxtRoleMenu"),
        new("zh-HK", "entity.table.takt_wpf_ecntxt_rolemenu", "角色選單表", "Entity", "TaktEcnTxtRoleMenu"),

        new("en-US", "entity.table.takt_wpf_ecntxt_translation", "Translation information table", "Entity", "TaktEcnTxtTranslation"),
        new("ja-JP", "entity.table.takt_wpf_ecntxt_translation", "翻訳情報テーブル", "Entity", "TaktEcnTxtTranslation"),
        new("zh-CN", "entity.table.takt_wpf_ecntxt_translation", "翻译信息表", "Entity", "TaktEcnTxtTranslation"),
        new("zh-HK", "entity.table.takt_wpf_ecntxt_translation", "翻譯資訊表", "Entity", "TaktEcnTxtTranslation"),

        new("en-US", "entity.table.takt_wpf_ecntxt_user", "User information table", "Entity", "TaktEcnTxtUser"),
        new("ja-JP", "entity.table.takt_wpf_ecntxt_user", "ユーザー情報表", "Entity", "TaktEcnTxtUser"),
        new("zh-CN", "entity.table.takt_wpf_ecntxt_user", "系统用户表", "Entity", "TaktEcnTxtUser"),
        new("zh-HK", "entity.table.takt_wpf_ecntxt_user", "系統用戶表", "Entity", "TaktEcnTxtUser"),

        new("en-US", "entity.table.takt_wpf_ecntxt_userrole", "User Roles table", "Entity", "TaktEcnTxtUserRole"),
        new("ja-JP", "entity.table.takt_wpf_ecntxt_userrole", "ユーザーロールテーブル", "Entity", "TaktEcnTxtUserRole"),
        new("zh-CN", "entity.table.takt_wpf_ecntxt_userrole", "角色用户表", "Entity", "TaktEcnTxtUserRole"),
        new("zh-HK", "entity.table.takt_wpf_ecntxt_userrole", "角色用戶表", "Entity", "TaktEcnTxtUserRole"),

        new("en-US", "entity.user.100313", "100313", "User", "用户显示名称"),
        new("ja-JP", "entity.user.100313", "100313", "User", "用户显示名称"),
        new("zh-CN", "entity.user.100313", "100313", "User", "用户显示名称"),
        new("zh-HK", "entity.user.100313", "100313", "User", "用户显示名称"),

        new("en-US", "entity.user.100315", "100315", "User", "用户显示名称"),
        new("ja-JP", "entity.user.100315", "100315", "User", "用户显示名称"),
        new("zh-CN", "entity.user.100315", "100315", "User", "用户显示名称"),
        new("zh-HK", "entity.user.100315", "100315", "User", "用户显示名称"),

        new("en-US", "entity.user.admin", "Administrator", "User", "用户显示名称"),
        new("ja-JP", "entity.user.admin", "管理者", "User", "用户显示名称"),
        new("zh-CN", "entity.user.admin", "管理员", "User", "用户显示名称"),
        new("zh-HK", "entity.user.admin", "管理員", "User", "用户显示名称"),

        new("en-US", "entity.user.guest", "Guest user", "User", "用户显示名称"),
        new("ja-JP", "entity.user.guest", "ゲストユーザー", "User", "用户显示名称"),
        new("zh-CN", "entity.user.guest", "来宾用户", "User", "用户显示名称"),
        new("zh-HK", "entity.user.guest", "來賓用戶", "User", "用户显示名称"),

        new("en-US", "culture.name.en_us", "English", "Culture", "语言名称"),
        new("ja-JP", "culture.name.en_us", "英語", "Culture", "语言名称"),
        new("zh-CN", "culture.name.en_us", "英语", "Culture", "语言名称"),
        new("zh-HK", "culture.name.en_us", "英語", "Culture", "语言名称"),

        new("en-US", "culture.name.ja_jp", "Japanese", "Culture", "语言名称"),
        new("ja-JP", "culture.name.ja_jp", "日本語", "Culture", "语言名称"),
        new("zh-CN", "culture.name.ja_jp", "日语", "Culture", "语言名称"),
        new("zh-HK", "culture.name.ja_jp", "日語", "Culture", "语言名称"),

        new("en-US", "culture.name.zh_cn", "Simplified Chinese", "Culture", "语言名称"),
        new("ja-JP", "culture.name.zh_cn", "簡体字中国語", "Culture", "语言名称"),
        new("zh-CN", "culture.name.zh_cn", "简体中文", "Culture", "语言名称"),
        new("zh-HK", "culture.name.zh_cn", "簡體中文", "Culture", "语言名称"),

        new("en-US", "culture.name.zh_hk", "Traditional Chinese", "Culture", "语言名称"),
        new("ja-JP", "culture.name.zh_hk", "繁体字中国語", "Culture", "语言名称"),
        new("zh-CN", "culture.name.zh_hk", "繁体中文", "Culture", "语言名称"),
        new("zh-HK", "culture.name.zh_hk", "繁體中文", "Culture", "语言名称"),

        new("en-US", "dict.currency.usd", "USD - US dollar", "Dict", "货币"),
        new("ja-JP", "dict.currency.usd", "USD - 米ドル", "Dict", "货币"),
        new("zh-CN", "dict.currency.usd", "USD - 美元", "Dict", "货币"),
        new("zh-HK", "dict.currency.usd", "USD - 美元", "Dict", "货币"),

        new("en-US", "dict.currency.cny", "CNY - Chinese yuan", "Dict", "货币"),
        new("ja-JP", "dict.currency.cny", "CNY - 人民元", "Dict", "货币"),
        new("zh-CN", "dict.currency.cny", "CNY - 人民币", "Dict", "货币"),
        new("zh-HK", "dict.currency.cny", "CNY - 人民幣", "Dict", "货币"),

        new("en-US", "dict.currency.jpy", "JPY - Japanese yen", "Dict", "货币"),
        new("ja-JP", "dict.currency.jpy", "JPY - 日本円", "Dict", "货币"),
        new("zh-CN", "dict.currency.jpy", "JPY - 日元", "Dict", "货币"),
        new("zh-HK", "dict.currency.jpy", "JPY - 日圓", "Dict", "货币"),

        new("en-US", "dict.currency.hkd", "HKD - Hong Kong dollar", "Dict", "货币"),
        new("ja-JP", "dict.currency.hkd", "HKD - 香港ドル", "Dict", "货币"),
        new("zh-CN", "dict.currency.hkd", "HKD - 港元", "Dict", "货币"),
        new("zh-HK", "dict.currency.hkd", "HKD - 港元", "Dict", "货币"),

        new("en-US", "dict.currency.eur", "EUR - Euro", "Dict", "货币"),
        new("ja-JP", "dict.currency.eur", "EUR - ユーロ", "Dict", "货币"),
        new("zh-CN", "dict.currency.eur", "EUR - 欧元", "Dict", "货币"),
        new("zh-HK", "dict.currency.eur", "EUR - 歐元", "Dict", "货币"),

        new("en-US", "dict.currency.gbp", "GBP - British pound", "Dict", "货币"),
        new("ja-JP", "dict.currency.gbp", "GBP - 英ポンド", "Dict", "货币"),
        new("zh-CN", "dict.currency.gbp", "GBP - 英镑", "Dict", "货币"),
        new("zh-HK", "dict.currency.gbp", "GBP - 英鎊", "Dict", "货币"),

        new("en-US", "dict.currency.twd", "TWD - New Taiwan dollar", "Dict", "货币"),
        new("ja-JP", "dict.currency.twd", "TWD - 新台湾ドル", "Dict", "货币"),
        new("zh-CN", "dict.currency.twd", "TWD - 新台币", "Dict", "货币"),
        new("zh-HK", "dict.currency.twd", "TWD - 新台幣", "Dict", "货币"),

        new("en-US", "dict.currency.mop", "MOP - Macanese pataca", "Dict", "货币"),
        new("ja-JP", "dict.currency.mop", "MOP - マカオ・パタカ", "Dict", "货币"),
        new("zh-CN", "dict.currency.mop", "MOP - 澳门元", "Dict", "货币"),
        new("zh-HK", "dict.currency.mop", "MOP - 澳門元", "Dict", "货币"),

        new("en-US", "dict.currency.krw", "KRW - South Korean won", "Dict", "货币"),
        new("ja-JP", "dict.currency.krw", "KRW - 韓国ウォン", "Dict", "货币"),
        new("zh-CN", "dict.currency.krw", "KRW - 韩元", "Dict", "货币"),
        new("zh-HK", "dict.currency.krw", "KRW - 韓圜", "Dict", "货币"),

        new("en-US", "dict.currency.sgd", "SGD - Singapore dollar", "Dict", "货币"),
        new("ja-JP", "dict.currency.sgd", "SGD - シンガポールドル", "Dict", "货币"),
        new("zh-CN", "dict.currency.sgd", "SGD - 新加坡元", "Dict", "货币"),
        new("zh-HK", "dict.currency.sgd", "SGD - 新加坡元", "Dict", "货币"),

        new("en-US", "dict.currency.thb", "THB - Thai baht", "Dict", "货币"),
        new("ja-JP", "dict.currency.thb", "THB - タイバーツ", "Dict", "货币"),
        new("zh-CN", "dict.currency.thb", "THB - 泰铢", "Dict", "货币"),
        new("zh-HK", "dict.currency.thb", "THB - 泰銖", "Dict", "货币"),

        new("en-US", "dict.currency.myr", "MYR - Malaysian ringgit", "Dict", "货币"),
        new("ja-JP", "dict.currency.myr", "MYR - マレーシアリンギット", "Dict", "货币"),
        new("zh-CN", "dict.currency.myr", "MYR - 马来西亚林吉特", "Dict", "货币"),
        new("zh-HK", "dict.currency.myr", "MYR - 馬來西亞令吉", "Dict", "货币"),

        new("en-US", "dict.currency.vnd", "VND - Vietnamese dong", "Dict", "货币"),
        new("ja-JP", "dict.currency.vnd", "VND - ベトナムドン", "Dict", "货币"),
        new("zh-CN", "dict.currency.vnd", "VND - 越南盾", "Dict", "货币"),
        new("zh-HK", "dict.currency.vnd", "VND - 越南盾", "Dict", "货币"),

        new("en-US", "dict.currency.idr", "IDR - Indonesian rupiah", "Dict", "货币"),
        new("ja-JP", "dict.currency.idr", "IDR - インドネシアルピア", "Dict", "货币"),
        new("zh-CN", "dict.currency.idr", "IDR - 印尼盾", "Dict", "货币"),
        new("zh-HK", "dict.currency.idr", "IDR - 印尼盾", "Dict", "货币"),

        new("en-US", "dict.currency.php", "PHP - Philippine peso", "Dict", "货币"),
        new("ja-JP", "dict.currency.php", "PHP - フィリピンペソ", "Dict", "货币"),
        new("zh-CN", "dict.currency.php", "PHP - 菲律宾比索", "Dict", "货币"),
        new("zh-HK", "dict.currency.php", "PHP - 菲律賓披索", "Dict", "货币"),

        new("en-US", "dict.currency.inr", "INR - Indian rupee", "Dict", "货币"),
        new("ja-JP", "dict.currency.inr", "INR - インドルピー", "Dict", "货币"),
        new("zh-CN", "dict.currency.inr", "INR - 印度卢比", "Dict", "货币"),
        new("zh-HK", "dict.currency.inr", "INR - 印度盧比", "Dict", "货币"),

        new("en-US", "dict.currency.aud", "AUD - Australian dollar", "Dict", "货币"),
        new("ja-JP", "dict.currency.aud", "AUD - 豪ドル", "Dict", "货币"),
        new("zh-CN", "dict.currency.aud", "AUD - 澳元", "Dict", "货币"),
        new("zh-HK", "dict.currency.aud", "AUD - 澳元", "Dict", "货币"),

        new("en-US", "dict.currency.cad", "CAD - Canadian dollar", "Dict", "货币"),
        new("ja-JP", "dict.currency.cad", "CAD - カナダドル", "Dict", "货币"),
        new("zh-CN", "dict.currency.cad", "CAD - 加元", "Dict", "货币"),
        new("zh-HK", "dict.currency.cad", "CAD - 加元", "Dict", "货币"),

        new("en-US", "dict.currency.chf", "CHF - Swiss franc", "Dict", "货币"),
        new("ja-JP", "dict.currency.chf", "CHF - スイスフラン", "Dict", "货币"),
        new("zh-CN", "dict.currency.chf", "CHF - 瑞士法郎", "Dict", "货币"),
        new("zh-HK", "dict.currency.chf", "CHF - 瑞士法郎", "Dict", "货币"),

        new("en-US", "dict.calendar.gregorian", "Gregorian calendar", "Dict", "历法"),
        new("ja-JP", "dict.calendar.gregorian", "グレゴリオ暦", "Dict", "历法"),
        new("zh-CN", "dict.calendar.gregorian", "公历", "Dict", "历法"),
        new("zh-HK", "dict.calendar.gregorian", "公曆", "Dict", "历法"),

        new("en-US", "dict.calendar.japanese", "Japanese calendar", "Dict", "历法"),
        new("ja-JP", "dict.calendar.japanese", "和暦", "Dict", "历法"),
        new("zh-CN", "dict.calendar.japanese", "日本和历", "Dict", "历法"),
        new("zh-HK", "dict.calendar.japanese", "日本和曆", "Dict", "历法"),

        new("en-US", "dict.calendar.korean", "Korean calendar", "Dict", "历法"),
        new("ja-JP", "dict.calendar.korean", "檀君紀元", "Dict", "历法"),
        new("zh-CN", "dict.calendar.korean", "韩国檀君纪年", "Dict", "历法"),
        new("zh-HK", "dict.calendar.korean", "韓國檀君紀年", "Dict", "历法"),

        new("en-US", "dict.calendar.thaibuddhist", "Thai Buddhist calendar", "Dict", "历法"),
        new("ja-JP", "dict.calendar.thaibuddhist", "タイ仏暦", "Dict", "历法"),
        new("zh-CN", "dict.calendar.thaibuddhist", "泰国佛历", "Dict", "历法"),
        new("zh-HK", "dict.calendar.thaibuddhist", "泰國佛曆", "Dict", "历法"),

        new("en-US", "dict.calendar.hijri", "Hijri calendar", "Dict", "历法"),
        new("ja-JP", "dict.calendar.hijri", "ヒジュラ暦", "Dict", "历法"),
        new("zh-CN", "dict.calendar.hijri", "伊斯兰历", "Dict", "历法"),
        new("zh-HK", "dict.calendar.hijri", "伊斯蘭曆", "Dict", "历法"),

        new("en-US", "dict.calendar.umalqura", "Umm al-Qura calendar", "Dict", "历法"),
        new("ja-JP", "dict.calendar.umalqura", "ウンム・アル＝クラー暦", "Dict", "历法"),
        new("zh-CN", "dict.calendar.umalqura", "乌姆库拉历", "Dict", "历法"),
        new("zh-HK", "dict.calendar.umalqura", "烏姆庫拉曆", "Dict", "历法"),

        new("en-US", "dict.calendar.persian", "Persian calendar", "Dict", "历法"),
        new("ja-JP", "dict.calendar.persian", "ペルシャ暦", "Dict", "历法"),
        new("zh-CN", "dict.calendar.persian", "波斯历", "Dict", "历法"),
        new("zh-HK", "dict.calendar.persian", "波斯曆", "Dict", "历法"),

        new("en-US", "dict.calendar.hebrew", "Hebrew calendar", "Dict", "历法"),
        new("ja-JP", "dict.calendar.hebrew", "ヘブライ暦", "Dict", "历法"),
        new("zh-CN", "dict.calendar.hebrew", "希伯来历", "Dict", "历法"),
        new("zh-HK", "dict.calendar.hebrew", "希伯來曆", "Dict", "历法"),

        new("en-US", "dict.transmodule.frontend", "Frontend - Frontend", "Dict", "翻译模块"),
        new("ja-JP", "dict.transmodule.frontend", "Frontend - フロントエンド", "Dict", "翻译模块"),
        new("zh-CN", "dict.transmodule.frontend", "Frontend - 前端", "Dict", "翻译模块"),
        new("zh-HK", "dict.transmodule.frontend", "Frontend - 前端", "Dict", "翻译模块"),

        new("en-US", "dict.transmodule.ui", "Ui - UI text", "Dict", "翻译模块"),
        new("ja-JP", "dict.transmodule.ui", "Ui - 画面文言", "Dict", "翻译模块"),
        new("zh-CN", "dict.transmodule.ui", "Ui - 界面文案", "Dict", "翻译模块"),
        new("zh-HK", "dict.transmodule.ui", "Ui - 介面文案", "Dict", "翻译模块"),

        new("en-US", "dict.transmodule.entity", "Entity - Entities and fields", "Dict", "翻译模块"),
        new("ja-JP", "dict.transmodule.entity", "Entity - エンティティと項目", "Dict", "翻译模块"),
        new("zh-CN", "dict.transmodule.entity", "Entity - 实体与字段", "Dict", "翻译模块"),
        new("zh-HK", "dict.transmodule.entity", "Entity - 實體與欄位", "Dict", "翻译模块"),

        new("en-US", "dict.transmodule.dict", "Dict - Dictionary data", "Dict", "翻译模块"),
        new("ja-JP", "dict.transmodule.dict", "Dict - 辞書データ", "Dict", "翻译模块"),
        new("zh-CN", "dict.transmodule.dict", "Dict - 字典数据", "Dict", "翻译模块"),
        new("zh-HK", "dict.transmodule.dict", "Dict - 字典資料", "Dict", "翻译模块"),

        new("en-US", "dict.transmodule.user", "User - Roles and users", "Dict", "翻译模块"),
        new("ja-JP", "dict.transmodule.user", "User - ロールとユーザー", "Dict", "翻译模块"),
        new("zh-CN", "dict.transmodule.user", "User - 角色与用户", "Dict", "翻译模块"),
        new("zh-HK", "dict.transmodule.user", "User - 角色與用戶", "Dict", "翻译模块"),

        new("en-US", "dict.transmodule.culture", "Culture - Culture names", "Dict", "翻译模块"),
        new("ja-JP", "dict.transmodule.culture", "Culture - 言語名", "Dict", "翻译模块"),
        new("zh-CN", "dict.transmodule.culture", "Culture - 语言名称", "Dict", "翻译模块"),
        new("zh-HK", "dict.transmodule.culture", "Culture - 語言名稱", "Dict", "翻译模块"),

    ];

    /// <summary>
    /// 生成实体翻译种子。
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
            rows.Add(Row(item.CultureCode, item.Key, item.Value, item.Module, item.Description, sort++));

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
    /// <param name="module">
    /// 模块。
    /// </param>
    /// <param name="description">
    /// 说明。
    /// </param>
    /// <param name="sortOrder">
    /// 排序号。
    /// </param>
    /// <returns>
    /// 翻译实体行。
    /// </returns>
    private static TaktEcnTxtTranslation Row(
        string cultureCode,
        string transKey,
        string transValue,
        string module,
        string description,
        int sortOrder) =>
        new()
        {
            CultureCode = cultureCode,
            TransKey = transKey,
            TransValue = transValue,
            Module = module,
            Description = description,
            SortOrder = sortOrder
        };
}

/// <summary>
/// 一条实体翻译种子。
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
/// <param name="Module">
/// 模块。
/// </param>
/// <param name="Description">
/// 说明。
/// </param>
internal readonly record struct TaktEntityText(string CultureCode, string Key, string Value, string Module, string Description);

