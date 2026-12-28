// ========================================
// 项目名称：节拍·Takt.EcnTxt
// 命名空间：Takt.Models.Constants
// 文件名称：TaktMenuSeed.cs
// 创建时间：2026-12-25
// 创建人：Takt365(Cursor AI)
// 功能描述：菜单信息初始化种子数据。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Entities.Auth;

namespace Takt.Models.Constants;

/// <summary>
/// EcnTxt 菜单信息初始化种子。
/// </summary>
/// <remarks>
/// MenuType 种子值：dir、menu、btn。
/// 顶级菜单 ParentId 为 1、MenuLevel 为 1：主页、系统设置、TXT导入、设变查询、身份认证、本地化、系统日志、系统帮助。
/// 按钮行挂在所属菜单下，Permission 是该菜单需要的权限标识。
/// 菜单编码、翻译键、权限标识分别使用 DIR_/dir:、MENU_/menu:、BTN_/btn: 前缀。
/// </remarks>
public static class TaktMenuSeed
{
    /// <summary>
    /// 菜单信息种子。
    /// </summary>
    public static readonly TaktEcnTxtMenu[] Catalog =
    [
        Row(TaktPermCodes.MenuCodeHome, "主页", TaktMenuTypes.Menu, null, 1, TaktPermCodes.MenuHome, 1, "entity.menu.ecntxt_home", "Home", 0),
        Row("DIR_ECNTXT_SETTINGS", "系统设置", TaktMenuTypes.Directory, null, 1, TaktPermCodes.MenuSettings, 10, "entity.dir.ecntxt_settings", "Settings", 0),
        Row("MENU_ECNTXT_DIRS", "工作目录", TaktMenuTypes.Menu, "DIR_ECNTXT_SETTINGS", 2, TaktPermCodes.MenuDirs, 11, "entity.menu.ecntxt_dirs", "Dirs", 0),
        Row("BTN_ECNTXT_DIRS_SWITCH", "切换工作目录", TaktMenuTypes.Button, "MENU_ECNTXT_DIRS", 3, TaktPermCodes.ActionDirsSwitch, 12, "entity.btn.ecntxt_dirs_switch", null, 1),
        Row("MENU_ECNTXT_PARAMS", "系统参数", TaktMenuTypes.Menu, "DIR_ECNTXT_SETTINGS", 2, TaktPermCodes.MenuParams, 13, "entity.menu.ecntxt_params", "Params", 0),
        Row("BTN_ECNTXT_PARAMS_TEST", "测试数据库连接", TaktMenuTypes.Button, "MENU_ECNTXT_PARAMS", 3, TaktPermCodes.ActionSystemTest, 14, "entity.btn.ecntxt_params_test", null, 1),
        Row("MENU_ECNTXT_PASSWORDS", "密码管理", TaktMenuTypes.Menu, "DIR_ECNTXT_SETTINGS", 2, TaktPermCodes.MenuPasswords, 15, "entity.menu.ecntxt_passwords", "Passwords", 0),
        Row("BTN_ECNTXT_PASSWORDS_DATABASE", "更新数据库密码", TaktMenuTypes.Button, "MENU_ECNTXT_PASSWORDS", 3, TaktPermCodes.ActionPasswordsDatabase, 16, "entity.btn.ecntxt_passwords_database", null, 1),
        Row("MENU_ECNTXT_IMPORT", "TXT导入", TaktMenuTypes.Menu, null, 1, TaktPermCodes.MenuImport, 20, "entity.menu.ecntxt_import", "Import", 0),
        Row("BTN_ECNTXT_IMPORT_BROWSE", "浏览导入目录", TaktMenuTypes.Button, "MENU_ECNTXT_IMPORT", 2, TaktPermCodes.ActionImportBrowse, 21, "entity.btn.ecntxt_import_browse", null, 1),
        Row("BTN_ECNTXT_IMPORT_PREVIEW", "读取并预览", TaktMenuTypes.Button, "MENU_ECNTXT_IMPORT", 2, TaktPermCodes.ActionImportPreview, 22, "entity.btn.ecntxt_import_preview", null, 1),
        Row("BTN_ECNTXT_IMPORT_IMPORT", "导入数据库", TaktMenuTypes.Button, "MENU_ECNTXT_IMPORT", 2, TaktPermCodes.ActionImportImport, 23, "entity.btn.ecntxt_import_import", null, 1),
        Row("BTN_ECNTXT_IMPORT_SYNC", "同步到设变数据库", TaktMenuTypes.Button, "MENU_ECNTXT_IMPORT", 2, TaktPermCodes.ActionImportSync, 24, "entity.btn.ecntxt_import_sync", null, 1),
        Row("BTN_ECNTXT_IMPORT_DOWNLOADPREVIEW", "预览下载", TaktMenuTypes.Button, "MENU_ECNTXT_IMPORT", 2, TaktPermCodes.ActionImportDownloadPreview, 25, "entity.btn.ecntxt_import_downloadpreview", null, 1),
        Row("BTN_ECNTXT_IMPORT_DOWNLOADEXCLUSIONS", "下载排除清单", TaktMenuTypes.Button, "MENU_ECNTXT_IMPORT", 2, TaktPermCodes.ActionImportDownloadExclusions, 26, "entity.btn.ecntxt_import_downloadexclusions", null, 1),
        Row("BTN_ECNTXT_IMPORT_RELOAD", "刷新导入预览", TaktMenuTypes.Button, "MENU_ECNTXT_IMPORT", 2, TaktPermCodes.ActionImportReload, 27, "entity.btn.ecntxt_import_reload", null, 1),
        Row("MENU_ECNTXT_QUERY", "设变查询", TaktMenuTypes.Menu, null, 1, TaktPermCodes.MenuQuery, 30, "entity.menu.ecntxt_query", "Query", 0),
        Row("BTN_ECNTXT_QUERY_SEARCH", "设变查询", TaktMenuTypes.Button, "MENU_ECNTXT_QUERY", 2, TaktPermCodes.ActionQuerySearch, 31, "entity.btn.ecntxt_query_search", null, 1),
        Row("BTN_ECNTXT_QUERY_RESET", "设变查询重置", TaktMenuTypes.Button, "MENU_ECNTXT_QUERY", 2, TaktPermCodes.ActionQueryReset, 32, "entity.btn.ecntxt_query_reset", null, 1),
        Row("BTN_ECNTXT_QUERY_RELOAD", "设变查询刷新", TaktMenuTypes.Button, "MENU_ECNTXT_QUERY", 2, TaktPermCodes.ActionQueryReload, 33, "entity.btn.ecntxt_query_reload", null, 1),
        Row("BTN_ECNTXT_QUERY_LINES", "查看子表明细", TaktMenuTypes.Button, "MENU_ECNTXT_QUERY", 2, TaktPermCodes.ActionQueryLines, 34, "entity.btn.ecntxt_query_lines", null, 1),
        Row(TaktPermCodes.MenuCodeIdentity, "身份认证", TaktMenuTypes.Directory, null, 1, TaktPermCodes.MenuPerm, 40, "entity.dir.ecntxt_perm", "Perm", 0),
        Row("MENU_ECNTXT_IDENTITY_USER", "系统用户", TaktMenuTypes.Menu, TaktPermCodes.MenuCodeIdentity, 2, TaktPermCodes.MenuUser, 41, "entity.menu.ecntxt_user", "User", 0),
        Row("BTN_ECNTXT_IDENTITY_USER_QUERY", "系统用户查询", TaktMenuTypes.Button, "MENU_ECNTXT_IDENTITY_USER", 3, TaktPermCodes.ActionUserQuery, 42, "entity.btn.ecntxt_user_query", null, 1),
        Row("BTN_ECNTXT_IDENTITY_USER_RESET", "系统用户重置", TaktMenuTypes.Button, "MENU_ECNTXT_IDENTITY_USER", 3, TaktPermCodes.ActionUserReset, 43, "entity.btn.ecntxt_user_reset", null, 1),
        Row("BTN_ECNTXT_IDENTITY_USER_RELOAD", "系统用户刷新", TaktMenuTypes.Button, "MENU_ECNTXT_IDENTITY_USER", 3, TaktPermCodes.ActionUserReload, 44, "entity.btn.ecntxt_user_reload", null, 1),
        Row("BTN_ECNTXT_IDENTITY_USER_CREATE", "系统用户新增", TaktMenuTypes.Button, "MENU_ECNTXT_IDENTITY_USER", 3, TaktPermCodes.ActionUserCreate, 45, "entity.btn.ecntxt_user_create", null, 1),
        Row("BTN_ECNTXT_IDENTITY_USER_UPDATE", "系统用户更新", TaktMenuTypes.Button, "MENU_ECNTXT_IDENTITY_USER", 3, TaktPermCodes.ActionUserUpdate, 46, "entity.btn.ecntxt_user_update", null, 1),
        Row("BTN_ECNTXT_IDENTITY_USER_DELETE", "系统用户删除", TaktMenuTypes.Button, "MENU_ECNTXT_IDENTITY_USER", 3, TaktPermCodes.ActionUserDelete, 47, "entity.btn.ecntxt_user_delete", null, 1),
        Row("BTN_ECNTXT_IDENTITY_USER_IMPORT", "系统用户导入", TaktMenuTypes.Button, "MENU_ECNTXT_IDENTITY_USER", 3, TaktPermCodes.ActionUserImport, 48, "entity.btn.ecntxt_user_import", null, 1),
        Row("BTN_ECNTXT_IDENTITY_USER_EXPORT", "系统用户导出", TaktMenuTypes.Button, "MENU_ECNTXT_IDENTITY_USER", 3, TaktPermCodes.ActionUserExport, 49, "entity.btn.ecntxt_user_export", null, 1),
        Row("MENU_ECNTXT_IDENTITY_MENU", "系统菜单", TaktMenuTypes.Menu, TaktPermCodes.MenuCodeIdentity, 2, TaktPermCodes.MenuCatalog, 50, "entity.menu.ecntxt_menu", "Menu", 0),
        Row("BTN_ECNTXT_IDENTITY_MENU_QUERY", "系统菜单查询", TaktMenuTypes.Button, "MENU_ECNTXT_IDENTITY_MENU", 3, TaktPermCodes.ActionMenuQuery, 51, "entity.btn.ecntxt_menu_query", null, 1),
        Row("BTN_ECNTXT_IDENTITY_MENU_RESET", "系统菜单重置", TaktMenuTypes.Button, "MENU_ECNTXT_IDENTITY_MENU", 3, TaktPermCodes.ActionMenuReset, 52, "entity.btn.ecntxt_menu_reset", null, 1),
        Row("BTN_ECNTXT_IDENTITY_MENU_RELOAD", "系统菜单刷新", TaktMenuTypes.Button, "MENU_ECNTXT_IDENTITY_MENU", 3, TaktPermCodes.ActionMenuReload, 53, "entity.btn.ecntxt_menu_reload", null, 1),
        Row("BTN_ECNTXT_IDENTITY_MENU_CREATE", "系统菜单新增", TaktMenuTypes.Button, "MENU_ECNTXT_IDENTITY_MENU", 3, TaktPermCodes.ActionMenuCreate, 54, "entity.btn.ecntxt_menu_create", null, 1),
        Row("BTN_ECNTXT_IDENTITY_MENU_UPDATE", "系统菜单更新", TaktMenuTypes.Button, "MENU_ECNTXT_IDENTITY_MENU", 3, TaktPermCodes.ActionMenuUpdate, 55, "entity.btn.ecntxt_menu_update", null, 1),
        Row("BTN_ECNTXT_IDENTITY_MENU_DELETE", "系统菜单删除", TaktMenuTypes.Button, "MENU_ECNTXT_IDENTITY_MENU", 3, TaktPermCodes.ActionMenuDelete, 56, "entity.btn.ecntxt_menu_delete", null, 1),
        Row("BTN_ECNTXT_IDENTITY_MENU_IMPORT", "系统菜单导入", TaktMenuTypes.Button, "MENU_ECNTXT_IDENTITY_MENU", 3, TaktPermCodes.ActionMenuImport, 57, "entity.btn.ecntxt_menu_import", null, 1),
        Row("BTN_ECNTXT_IDENTITY_MENU_EXPORT", "系统菜单导出", TaktMenuTypes.Button, "MENU_ECNTXT_IDENTITY_MENU", 3, TaktPermCodes.ActionMenuExport, 58, "entity.btn.ecntxt_menu_export", null, 1),
        Row("MENU_ECNTXT_IDENTITY_ROLE", "系统角色", TaktMenuTypes.Menu, TaktPermCodes.MenuCodeIdentity, 2, TaktPermCodes.MenuRole, 59, "entity.menu.ecntxt_role", "Role", 0),
        Row("BTN_ECNTXT_IDENTITY_ROLE_QUERY", "系统角色查询", TaktMenuTypes.Button, "MENU_ECNTXT_IDENTITY_ROLE", 3, TaktPermCodes.ActionRoleQuery, 60, "entity.btn.ecntxt_role_query", null, 1),
        Row("BTN_ECNTXT_IDENTITY_ROLE_RESET", "系统角色重置", TaktMenuTypes.Button, "MENU_ECNTXT_IDENTITY_ROLE", 3, TaktPermCodes.ActionRoleReset, 61, "entity.btn.ecntxt_role_reset", null, 1),
        Row("BTN_ECNTXT_IDENTITY_ROLE_RELOAD", "系统角色刷新", TaktMenuTypes.Button, "MENU_ECNTXT_IDENTITY_ROLE", 3, TaktPermCodes.ActionRoleReload, 62, "entity.btn.ecntxt_role_reload", null, 1),
        Row("BTN_ECNTXT_IDENTITY_ROLE_CREATE", "系统角色新增", TaktMenuTypes.Button, "MENU_ECNTXT_IDENTITY_ROLE", 3, TaktPermCodes.ActionRoleCreate, 63, "entity.btn.ecntxt_role_create", null, 1),
        Row("BTN_ECNTXT_IDENTITY_ROLE_UPDATE", "系统角色更新", TaktMenuTypes.Button, "MENU_ECNTXT_IDENTITY_ROLE", 3, TaktPermCodes.ActionRoleUpdate, 64, "entity.btn.ecntxt_role_update", null, 1),
        Row("BTN_ECNTXT_IDENTITY_ROLE_DELETE", "系统角色删除", TaktMenuTypes.Button, "MENU_ECNTXT_IDENTITY_ROLE", 3, TaktPermCodes.ActionRoleDelete, 65, "entity.btn.ecntxt_role_delete", null, 1),
        Row("BTN_ECNTXT_IDENTITY_ROLE_IMPORT", "系统角色导入", TaktMenuTypes.Button, "MENU_ECNTXT_IDENTITY_ROLE", 3, TaktPermCodes.ActionRoleImport, 66, "entity.btn.ecntxt_role_import", null, 1),
        Row("BTN_ECNTXT_IDENTITY_ROLE_EXPORT", "系统角色导出", TaktMenuTypes.Button, "MENU_ECNTXT_IDENTITY_ROLE", 3, TaktPermCodes.ActionRoleExport, 67, "entity.btn.ecntxt_role_export", null, 1),
        Row("MENU_ECNTXT_IDENTITY_USERROLE", "用户角色", TaktMenuTypes.Menu, TaktPermCodes.MenuCodeIdentity, 2, TaktPermCodes.MenuUserRole, 68, "entity.menu.ecntxt_userrole", "UserRole", 0),
        Row("BTN_ECNTXT_IDENTITY_USERROLE_QUERY", "用户角色查询", TaktMenuTypes.Button, "MENU_ECNTXT_IDENTITY_USERROLE", 3, TaktPermCodes.ActionUserRoleQuery, 69, "entity.btn.ecntxt_userrole_query", null, 1),
        Row("BTN_ECNTXT_IDENTITY_USERROLE_RESET", "用户角色重置", TaktMenuTypes.Button, "MENU_ECNTXT_IDENTITY_USERROLE", 3, TaktPermCodes.ActionUserRoleReset, 70, "entity.btn.ecntxt_userrole_reset", null, 1),
        Row("BTN_ECNTXT_IDENTITY_USERROLE_RELOAD", "用户角色刷新", TaktMenuTypes.Button, "MENU_ECNTXT_IDENTITY_USERROLE", 3, TaktPermCodes.ActionUserRoleReload, 71, "entity.btn.ecntxt_userrole_reload", null, 1),
        Row("BTN_ECNTXT_IDENTITY_USERROLE_CREATE", "用户角色新增", TaktMenuTypes.Button, "MENU_ECNTXT_IDENTITY_USERROLE", 3, TaktPermCodes.ActionUserRoleCreate, 72, "entity.btn.ecntxt_userrole_create", null, 1),
        Row("BTN_ECNTXT_IDENTITY_USERROLE_UPDATE", "用户角色更新", TaktMenuTypes.Button, "MENU_ECNTXT_IDENTITY_USERROLE", 3, TaktPermCodes.ActionUserRoleUpdate, 73, "entity.btn.ecntxt_userrole_update", null, 1),
        Row("BTN_ECNTXT_IDENTITY_USERROLE_DELETE", "用户角色删除", TaktMenuTypes.Button, "MENU_ECNTXT_IDENTITY_USERROLE", 3, TaktPermCodes.ActionUserRoleDelete, 74, "entity.btn.ecntxt_userrole_delete", null, 1),
        Row("BTN_ECNTXT_IDENTITY_USERROLE_IMPORT", "用户角色导入", TaktMenuTypes.Button, "MENU_ECNTXT_IDENTITY_USERROLE", 3, TaktPermCodes.ActionUserRoleImport, 75, "entity.btn.ecntxt_userrole_import", null, 1),
        Row("BTN_ECNTXT_IDENTITY_USERROLE_EXPORT", "用户角色导出", TaktMenuTypes.Button, "MENU_ECNTXT_IDENTITY_USERROLE", 3, TaktPermCodes.ActionUserRoleExport, 76, "entity.btn.ecntxt_userrole_export", null, 1),
        Row("BTN_ECNTXT_IDENTITY_USERROLE_ASSIGN", "用户角色分配", TaktMenuTypes.Button, "MENU_ECNTXT_IDENTITY_USERROLE", 3, TaktPermCodes.ActionUserRoleAssign, 77, "entity.btn.ecntxt_userrole_assign", null, 1),
        Row("MENU_ECNTXT_IDENTITY_ROLEMENU", "角色菜单", TaktMenuTypes.Menu, TaktPermCodes.MenuCodeIdentity, 2, TaktPermCodes.MenuRoleMenu, 78, "entity.menu.ecntxt_rolemenu", "RoleMenu", 0),
        Row("BTN_ECNTXT_IDENTITY_ROLEMENU_QUERY", "角色菜单查询", TaktMenuTypes.Button, "MENU_ECNTXT_IDENTITY_ROLEMENU", 3, TaktPermCodes.ActionRoleMenuQuery, 79, "entity.btn.ecntxt_rolemenu_query", null, 1),
        Row("BTN_ECNTXT_IDENTITY_ROLEMENU_RESET", "角色菜单重置", TaktMenuTypes.Button, "MENU_ECNTXT_IDENTITY_ROLEMENU", 3, TaktPermCodes.ActionRoleMenuReset, 80, "entity.btn.ecntxt_rolemenu_reset", null, 1),
        Row("BTN_ECNTXT_IDENTITY_ROLEMENU_RELOAD", "角色菜单刷新", TaktMenuTypes.Button, "MENU_ECNTXT_IDENTITY_ROLEMENU", 3, TaktPermCodes.ActionRoleMenuReload, 81, "entity.btn.ecntxt_rolemenu_reload", null, 1),
        Row("BTN_ECNTXT_IDENTITY_ROLEMENU_CREATE", "角色菜单新增", TaktMenuTypes.Button, "MENU_ECNTXT_IDENTITY_ROLEMENU", 3, TaktPermCodes.ActionRoleMenuCreate, 82, "entity.btn.ecntxt_rolemenu_create", null, 1),
        Row("BTN_ECNTXT_IDENTITY_ROLEMENU_UPDATE", "角色菜单更新", TaktMenuTypes.Button, "MENU_ECNTXT_IDENTITY_ROLEMENU", 3, TaktPermCodes.ActionRoleMenuUpdate, 83, "entity.btn.ecntxt_rolemenu_update", null, 1),
        Row("BTN_ECNTXT_IDENTITY_ROLEMENU_DELETE", "角色菜单删除", TaktMenuTypes.Button, "MENU_ECNTXT_IDENTITY_ROLEMENU", 3, TaktPermCodes.ActionRoleMenuDelete, 84, "entity.btn.ecntxt_rolemenu_delete", null, 1),
        Row("BTN_ECNTXT_IDENTITY_ROLEMENU_IMPORT", "角色菜单导入", TaktMenuTypes.Button, "MENU_ECNTXT_IDENTITY_ROLEMENU", 3, TaktPermCodes.ActionRoleMenuImport, 85, "entity.btn.ecntxt_rolemenu_import", null, 1),
        Row("BTN_ECNTXT_IDENTITY_ROLEMENU_EXPORT", "角色菜单导出", TaktMenuTypes.Button, "MENU_ECNTXT_IDENTITY_ROLEMENU", 3, TaktPermCodes.ActionRoleMenuExport, 86, "entity.btn.ecntxt_rolemenu_export", null, 1),
        Row("BTN_ECNTXT_IDENTITY_ROLEMENU_GRANT", "角色菜单授权", TaktMenuTypes.Button, "MENU_ECNTXT_IDENTITY_ROLEMENU", 3, TaktPermCodes.ActionRoleMenuGrant, 87, "entity.btn.ecntxt_rolemenu_grant", null, 1),
        Row(TaktPermCodes.MenuCodeLocale, "本地化", TaktMenuTypes.Directory, null, 1, TaktPermCodes.MenuLocale, 90, "entity.dir.ecntxt_locale", "Language", 0),
        Row("MENU_ECNTXT_LANGUAGE", "本地化语言", TaktMenuTypes.Menu, TaktPermCodes.MenuCodeLocale, 2, TaktPermCodes.MenuLanguage, 91, "entity.menu.ecntxt_language", "Language", 0),
        Row("BTN_ECNTXT_LANGUAGE_RELOAD", "本地化语言刷新", TaktMenuTypes.Button, "MENU_ECNTXT_LANGUAGE", 3, TaktPermCodes.ActionLanguageReload, 92, "entity.btn.ecntxt_language_reload", null, 1),
        Row("BTN_ECNTXT_LANGUAGE_QUERY", "本地化语言查询", TaktMenuTypes.Button, "MENU_ECNTXT_LANGUAGE", 3, TaktPermCodes.ActionLanguageQuery, 93, "entity.btn.ecntxt_language_query", null, 1),
        Row("BTN_ECNTXT_LANGUAGE_RESET", "本地化语言重置", TaktMenuTypes.Button, "MENU_ECNTXT_LANGUAGE", 3, TaktPermCodes.ActionLanguageReset, 94, "entity.btn.ecntxt_language_reset", null, 1),
        Row("BTN_ECNTXT_LANGUAGE_CREATE", "本地化语言新增", TaktMenuTypes.Button, "MENU_ECNTXT_LANGUAGE", 3, TaktPermCodes.ActionLanguageCreate, 95, "entity.btn.ecntxt_language_create", null, 1),
        Row("BTN_ECNTXT_LANGUAGE_UPDATE", "本地化语言更新", TaktMenuTypes.Button, "MENU_ECNTXT_LANGUAGE", 3, TaktPermCodes.ActionLanguageUpdate, 96, "entity.btn.ecntxt_language_update", null, 1),
        Row("BTN_ECNTXT_LANGUAGE_DELETE", "本地化语言删除", TaktMenuTypes.Button, "MENU_ECNTXT_LANGUAGE", 3, TaktPermCodes.ActionLanguageDelete, 97, "entity.btn.ecntxt_language_delete", null, 1),
        Row("BTN_ECNTXT_LANGUAGE_IMPORT", "本地化语言导入", TaktMenuTypes.Button, "MENU_ECNTXT_LANGUAGE", 3, TaktPermCodes.ActionLanguageImport, 98, "entity.btn.ecntxt_language_import", null, 1),
        Row("BTN_ECNTXT_LANGUAGE_EXPORT", "本地化语言导出", TaktMenuTypes.Button, "MENU_ECNTXT_LANGUAGE", 3, TaktPermCodes.ActionLanguageExport, 99, "entity.btn.ecntxt_language_export", null, 1),
        Row("MENU_ECNTXT_TRANSLATION", "本地化翻译", TaktMenuTypes.Menu, TaktPermCodes.MenuCodeLocale, 2, TaktPermCodes.MenuTranslation, 100, "entity.menu.ecntxt_translation", "Translation", 0),
        Row("BTN_ECNTXT_TRANSLATION_RELOAD", "本地化翻译刷新", TaktMenuTypes.Button, "MENU_ECNTXT_TRANSLATION", 3, TaktPermCodes.ActionTranslationReload, 101, "entity.btn.ecntxt_translation_reload", null, 1),
        Row("BTN_ECNTXT_TRANSLATION_QUERY", "本地化翻译查询", TaktMenuTypes.Button, "MENU_ECNTXT_TRANSLATION", 3, TaktPermCodes.ActionTranslationQuery, 102, "entity.btn.ecntxt_translation_query", null, 1),
        Row("BTN_ECNTXT_TRANSLATION_RESET", "本地化翻译重置", TaktMenuTypes.Button, "MENU_ECNTXT_TRANSLATION", 3, TaktPermCodes.ActionTranslationReset, 103, "entity.btn.ecntxt_translation_reset", null, 1),
        Row("BTN_ECNTXT_TRANSLATION_CREATE", "本地化翻译新增", TaktMenuTypes.Button, "MENU_ECNTXT_TRANSLATION", 3, TaktPermCodes.ActionTranslationCreate, 104, "entity.btn.ecntxt_translation_create", null, 1),
        Row("BTN_ECNTXT_TRANSLATION_UPDATE", "本地化翻译更新", TaktMenuTypes.Button, "MENU_ECNTXT_TRANSLATION", 3, TaktPermCodes.ActionTranslationUpdate, 105, "entity.btn.ecntxt_translation_update", null, 1),
        Row("BTN_ECNTXT_TRANSLATION_DELETE", "本地化翻译删除", TaktMenuTypes.Button, "MENU_ECNTXT_TRANSLATION", 3, TaktPermCodes.ActionTranslationDelete, 106, "entity.btn.ecntxt_translation_delete", null, 1),
        Row("BTN_ECNTXT_TRANSLATION_IMPORT", "本地化翻译导入", TaktMenuTypes.Button, "MENU_ECNTXT_TRANSLATION", 3, TaktPermCodes.ActionTranslationImport, 107, "entity.btn.ecntxt_translation_import", null, 1),
        Row("BTN_ECNTXT_TRANSLATION_EXPORT", "本地化翻译导出", TaktMenuTypes.Button, "MENU_ECNTXT_TRANSLATION", 3, TaktPermCodes.ActionTranslationExport, 108, "entity.btn.ecntxt_translation_export", null, 1),
        Row("DIR_ECNTXT_LOG", "系统日志", TaktMenuTypes.Directory, null, 1, TaktPermCodes.MenuLog, 110, "entity.dir.ecntxt_log", "Log", 0),
        Row("MENU_ECNTXT_LOG_OPER", "操作日志", TaktMenuTypes.Menu, "DIR_ECNTXT_LOG", 2, TaktPermCodes.MenuLogOper, 111, "entity.menu.ecntxt_log_oper", "OperLog", 0),
        Row("BTN_ECNTXT_LOG_OPER_QUERY", "操作日志查询", TaktMenuTypes.Button, "MENU_ECNTXT_LOG_OPER", 3, TaktPermCodes.ActionLogOperQuery, 112, "entity.btn.ecntxt_log_oper_query", null, 1),
        Row("BTN_ECNTXT_LOG_OPER_RESET", "操作日志重置", TaktMenuTypes.Button, "MENU_ECNTXT_LOG_OPER", 3, TaktPermCodes.ActionLogOperReset, 113, "entity.btn.ecntxt_log_oper_reset", null, 1),
        Row("BTN_ECNTXT_LOG_OPER_RELOAD", "操作日志刷新", TaktMenuTypes.Button, "MENU_ECNTXT_LOG_OPER", 3, TaktPermCodes.ActionLogOperReload, 114, "entity.btn.ecntxt_log_oper_reload", null, 1),
        Row("BTN_ECNTXT_LOG_OPER_EXPORT", "操作日志导出", TaktMenuTypes.Button, "MENU_ECNTXT_LOG_OPER", 3, TaktPermCodes.ActionLogOperExport, 115, "entity.btn.ecntxt_log_oper_export", null, 1),
        Row("MENU_ECNTXT_LOG_RUN", "运行日志", TaktMenuTypes.Menu, "DIR_ECNTXT_LOG", 2, TaktPermCodes.MenuLogRun, 116, "entity.menu.ecntxt_log_run", "RuntimeLog", 0),
        Row("BTN_ECNTXT_LOG_RUN_QUERY", "运行日志查询", TaktMenuTypes.Button, "MENU_ECNTXT_LOG_RUN", 3, TaktPermCodes.ActionLogRunQuery, 117, "entity.btn.ecntxt_log_run_query", null, 1),
        Row("BTN_ECNTXT_LOG_RUN_RESET", "运行日志重置", TaktMenuTypes.Button, "MENU_ECNTXT_LOG_RUN", 3, TaktPermCodes.ActionLogRunReset, 118, "entity.btn.ecntxt_log_run_reset", null, 1),
        Row("BTN_ECNTXT_LOG_RUN_RELOAD", "运行日志刷新", TaktMenuTypes.Button, "MENU_ECNTXT_LOG_RUN", 3, TaktPermCodes.ActionLogRunReload, 119, "entity.btn.ecntxt_log_run_reload", null, 1),
        Row("BTN_ECNTXT_LOG_RUN_EXPORT", "运行日志导出", TaktMenuTypes.Button, "MENU_ECNTXT_LOG_RUN", 3, TaktPermCodes.ActionLogRunExport, 120, "entity.btn.ecntxt_log_run_export", null, 1),
        Row(TaktPermCodes.MenuCodeHelp, "系统帮助", TaktMenuTypes.Directory, null, 1, TaktPermCodes.MenuHelp, 130, "entity.dir.ecntxt_help", "Help", 0),
        Row("MENU_ECNTXT_HELP_DOC", "查看文档", TaktMenuTypes.Menu, TaktPermCodes.MenuCodeHelp, 2, TaktPermCodes.MenuHelpDoc, 131, "entity.menu.ecntxt_help_doc", "HelpView", 0),
        Row("MENU_ECNTXT_HELP_LICENSE", "查看许可", TaktMenuTypes.Menu, TaktPermCodes.MenuCodeHelp, 2, TaktPermCodes.MenuHelpLicense, 132, "entity.menu.ecntxt_help_license", "HelpLicense", 0),
        Row("MENU_ECNTXT_HELP_ABOUT", "关于设变数据", TaktMenuTypes.Menu, TaktPermCodes.MenuCodeHelp, 2, TaktPermCodes.MenuHelpAbout, 133, "entity.menu.ecntxt_help_about", "HelpAbout", 0),
        Row("MENU_ECNTXT_SYSTEM", "系统信息", TaktMenuTypes.Menu, TaktPermCodes.MenuCodeHelp, 2, TaktPermCodes.MenuSystem, 134, "entity.menu.ecntxt_system", "System", 0),
        Row("BTN_ECNTXT_SYSTEM_RELOAD", "系统信息刷新", TaktMenuTypes.Button, "MENU_ECNTXT_SYSTEM", 3, TaktPermCodes.ActionSystemReload, 135, "entity.btn.ecntxt_system_reload", null, 1)
    ];

    /// <summary>
    /// 构造一条菜单种子。
    /// </summary>
    /// <param name="menuCode">
    /// 菜单编码。
    /// </param>
    /// <param name="menuName">
    /// 菜单名称。
    /// </param>
    /// <param name="menuType">
    /// 菜单类型编码。
    /// </param>
    /// <param name="parentCode">
    /// 父菜单编码，仅用于拼 MenuPath。顶级菜单为空，ParentId 写 1。
    /// </param>
    /// <param name="menuLevel">
    /// 菜单层级。
    /// </param>
    /// <param name="permission">
    /// 权限编码。
    /// </param>
    /// <param name="sortOrder">
    /// 排序号。
    /// </param>
    /// <param name="i18nKey">
    /// 多语言键。
    /// </param>
    /// <param name="routePath">
    /// 路由路径。
    /// </param>
    /// <param name="isLeaf">
    /// 1=叶子，0=非叶子。
    /// </param>
    /// <param name="isVisible">
    /// 1=可见，0=隐藏。
    /// </param>
    /// <returns>
    /// 菜单种子行。
    /// </returns>
    private static TaktEcnTxtMenu Row(
        string menuCode,
        string menuName,
        string menuType,
        string? parentCode,
        int menuLevel,
        string permission,
        int sortOrder,
        string i18nKey,
        string? routePath,
        int isLeaf,
        int isVisible = 1) => new()
    {
        MenuCode = menuCode,
        MenuName = menuName,
        I18nKey = i18nKey,
        ParentId = TaktPermCodes.RootParentId,
        MenuLevel = menuLevel,
        MenuPath = parentCode is null ? menuCode : parentCode + "/" + menuCode,
        IsLeaf = isLeaf,
        MenuType = menuType,
        Permission = permission,
        RoutePath = routePath,
        IsVisible = isVisible,
        IsBuiltin = 1,
        SortOrder = sortOrder,
        IsEnabled = 1
    };

    /// <summary>
    /// 按种子层级与已写入行解析父菜单 Id。
    /// </summary>
    /// <param name="item">
    /// 菜单种子行。
    /// </param>
    /// <param name="idByCode">
    /// 菜单编码到主键 Id。
    /// </param>
    /// <returns>
    /// 父菜单 Id。顶级菜单为 1。
    /// </returns>
    public static long ResolveParentId(TaktEcnTxtMenu item, IReadOnlyDictionary<string, long> idByCode)
    {
        ArgumentNullException.ThrowIfNull(item);
        ArgumentNullException.ThrowIfNull(idByCode);
        if (item.MenuLevel <= 1)
            return TaktPermCodes.RootParentId;

        var path = item.MenuPath ?? string.Empty;
        var slash = path.LastIndexOf('/');
        if (slash <= 0)
            return TaktPermCodes.RootParentId;

        var parentCode = path[..slash];
        return idByCode.TryGetValue(parentCode, out var parentId) && parentId > 0
            ? parentId
            : TaktPermCodes.RootParentId;
    }
}
