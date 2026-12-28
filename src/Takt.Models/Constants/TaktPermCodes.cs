// ========================================
// 项目名称：节拍·Takt.EcnTxt
// 命名空间：Takt.Models.Constants
// 文件名称：TaktPermCodes.cs
// 创建时间：2026-12-19
// 创建人：Takt365(Cursor AI)
// 功能描述：EcnTxt 权限编码与菜单编码。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

namespace Takt.Models.Constants;

/// <summary>
/// EcnTxt 权限编码。
/// </summary>
/// <remarks>
/// 权限标识全部小写，最少四段。
/// 目录：dir:ecn:{业务}:list。
/// 菜单：menu:ecn:{业务}:list。
/// 按钮：btn:ecn:{业务}:{动作}。
/// 菜单编码：目录 DIR_，菜单 MENU_，按钮 BTN_。
/// </remarks>
public static class TaktPermCodes
{
    /// <summary>
    /// 种子超级用户用户编码。
    /// </summary>
    public const string UserAdmin = "admin";

    /// <summary>
    /// 种子普通用户编码 100313。
    /// </summary>
    public const string UserEndUser100313 = "100313";

    /// <summary>
    /// 种子普通用户编码 100315。
    /// </summary>
    public const string UserEndUser100315 = "100315";

    /// <summary>
    /// 种子终端用户。
    /// </summary>
    /// <remarks>
    /// 角色编码为 enduser，显示名称为终端用户。
    /// </remarks>
    public static readonly string[] EndUsers = [UserEndUser100313, UserEndUser100315];

    /// <summary>
    /// 种子来宾用户编码。
    /// </summary>
    /// <remarks>
    /// 角色编码为 guest，显示名称为来宾用户。
    /// </remarks>
    public const string UserGuest = "guest";

    /// <summary>
    /// 顶级菜单父 Id。
    /// </summary>
    /// <remarks>
    /// 顶级菜单如主页、系统设置的 ParentId 统一为 1。
    /// </remarks>
    public const long RootParentId = 1;

    /// <summary>
    /// 业务领域。
    /// </summary>
    public const string Domain = "ecn";

    /// <summary>
    /// 身份认证按钮权限前缀。
    /// </summary>
    /// <remarks>
    /// 值为 btn:ecn:perm:。
    /// </remarks>
    public const string BtnPermPrefix = "btn:ecn:perm:";

    /// <summary>
    /// 身份认证菜单编码。
    /// </summary>
    public const string MenuCodeIdentity = "DIR_ECNTXT_IDENTITY";

    /// <summary>
    /// 系统帮助菜单编码。
    /// </summary>
    public const string MenuCodeHelp = "DIR_ECNTXT_HELP";

    /// <summary>
    /// 主页菜单编码。
    /// </summary>
    public const string MenuCodeHome = "MENU_ECNTXT_HOME";

    /// <summary>
    /// 本地化菜单编码。
    /// </summary>
    public const string MenuCodeLocale = "DIR_ECNTXT_LOCALE";

    /// <summary>
    /// 菜单-主页。
    /// </summary>
    /// <remarks>
    /// 值为 menu:ecn:home:list。
    /// </remarks>
    public const string MenuHome = "menu:ecn:home:list";

    /// <summary>
    /// 菜单-系统设置。
    /// </summary>
    /// <remarks>
    /// 值为 dir:ecn:settings:list。
    /// 页面内工作目录、系统参数、密码管理使用对应菜单权限。
    /// </remarks>
    public const string MenuSettings = "dir:ecn:settings:list";

    /// <summary>
    /// 菜单-工作目录。
    /// </summary>
    public const string MenuDirs = "menu:ecn:dirs:list";

    /// <summary>
    /// 菜单-系统参数。
    /// </summary>
    /// <remarks>
    /// 值为 menu:ecn:params:list。
    /// </remarks>
    public const string MenuParams = "menu:ecn:params:list";

    /// <summary>
    /// 菜单-密码管理。
    /// </summary>
    /// <remarks>
    /// 值为 menu:ecn:passwords:list。
    /// </remarks>
    public const string MenuPasswords = "menu:ecn:passwords:list";

    /// <summary>
    /// 菜单-系统信息。
    /// </summary>
    /// <remarks>
    /// 值为 menu:ecn:system:list。
    /// 帮助选择器栏末尾的系统信息。
    /// </remarks>
    public const string MenuSystem = "menu:ecn:system:list";

    /// <summary>
    /// 菜单-系统日志。
    /// </summary>
    public const string MenuLog = "dir:ecn:log:list";

    /// <summary>
    /// 菜单-操作日志。
    /// </summary>
    public const string MenuLogOper = "menu:ecn:logoper:list";

    /// <summary>
    /// 菜单-运行日志。
    /// </summary>
    public const string MenuLogRun = "menu:ecn:logrun:list";

    /// <summary>
    /// 菜单-TXT导入。
    /// </summary>
    public const string MenuImport = "menu:ecn:import:list";

    /// <summary>
    /// 菜单-设变查询。
    /// </summary>
    public const string MenuQuery = "menu:ecn:query:list";

    /// <summary>
    /// 菜单-身份认证。
    /// </summary>
    public const string MenuPerm = "dir:ecn:perm:list";

    /// <summary>
    /// 菜单-系统用户。
    /// </summary>
    public const string MenuUser = "menu:ecn:user:list";

    /// <summary>
    /// 菜单-系统菜单。
    /// </summary>
    public const string MenuCatalog = "menu:ecn:menu:list";

    /// <summary>
    /// 菜单-系统角色。
    /// </summary>
    public const string MenuRole = "menu:ecn:role:list";

    /// <summary>
    /// 菜单-用户角色。
    /// </summary>
    public const string MenuUserRole = "menu:ecn:userrole:list";

    /// <summary>
    /// 菜单-角色菜单。
    /// </summary>
    public const string MenuRoleMenu = "menu:ecn:rolemenu:list";

    /// <summary>
    /// 菜单-本地化。
    /// </summary>
    /// <remarks>
    /// 值为 dir:ecn:locale:list。
    /// 页面内本地化语言、本地化翻译使用对应菜单权限。
    /// </remarks>
    public const string MenuLocale = "dir:ecn:locale:list";

    /// <summary>
    /// 菜单-本地化语言。
    /// </summary>
    public const string MenuLanguage = "menu:ecn:language:list";

    /// <summary>
    /// 菜单-本地化翻译。
    /// </summary>
    public const string MenuTranslation = "menu:ecn:translation:list";

    /// <summary>
    /// 菜单-系统帮助。
    /// </summary>
    public const string MenuHelp = "dir:ecn:help:list";

    /// <summary>
    /// 菜单-查看文档。
    /// </summary>
    public const string MenuHelpDoc = "menu:ecn:helpdoc:list";

    /// <summary>
    /// 菜单-查看许可。
    /// </summary>
    public const string MenuHelpLicense = "menu:ecn:helplicense:list";

    /// <summary>
    /// 菜单-关于设变数据。
    /// </summary>
    public const string MenuHelpAbout = "menu:ecn:helpabout:list";

    /// <summary>
    /// 测试数据库连接。
    /// </summary>
    public const string ActionSystemTest = "btn:ecn:system:test";

    /// <summary>
    /// 切换工作目录。
    /// </summary>
    public const string ActionDirsSwitch = "btn:ecn:dirs:switch";

    /// <summary>
    /// 更新数据库密码。
    /// </summary>
    /// <remarks>
    /// 值为 btn:ecn:passwords:database。挂在密码管理菜单下。
    /// </remarks>
    public const string ActionPasswordsDatabase = "btn:ecn:passwords:database";

    /// <summary>
    /// 浏览导入目录。
    /// </summary>
    public const string ActionImportBrowse = "btn:ecn:import:browse";

    /// <summary>
    /// 读取并预览。
    /// </summary>
    public const string ActionImportPreview = "btn:ecn:import:preview";

    /// <summary>
    /// 导入数据库。
    /// </summary>
    public const string ActionImportImport = "btn:ecn:import:import";

    /// <summary>
    /// 同步到设变数据库。
    /// </summary>
    public const string ActionImportSync = "btn:ecn:import:sync";

    /// <summary>
    /// 预览下载。
    /// </summary>
    public const string ActionImportDownloadPreview = "btn:ecn:import:downloadpreview";

    /// <summary>
    /// 下载排除清单。
    /// </summary>
    public const string ActionImportDownloadExclusions = "btn:ecn:import:downloadexclusions";

    /// <summary>
    /// 刷新导入预览表。
    /// </summary>
    public const string ActionImportReload = "btn:ecn:import:reload";

    /// <summary>
    /// 设变查询。
    /// </summary>
    public const string ActionQuerySearch = "btn:ecn:query:search";

    /// <summary>
    /// 查看子表明细。
    /// </summary>
    public const string ActionQueryLines = "btn:ecn:query:lines";

    /// <summary>
    /// 系统用户查询。
    /// </summary>
    public const string ActionUserQuery = "btn:ecn:user:query";

    /// <summary>
    /// 系统用户重置。
    /// </summary>
    public const string ActionUserReset = "btn:ecn:user:reset";

    /// <summary>
    /// 系统用户刷新。
    /// </summary>
    public const string ActionUserReload = "btn:ecn:user:reload";

    /// <summary>
    /// 系统用户新增。
    /// </summary>
    public const string ActionUserCreate = "btn:ecn:user:create";

    /// <summary>
    /// 系统用户更新。
    /// </summary>
    public const string ActionUserUpdate = "btn:ecn:user:update";

    /// <summary>
    /// 系统用户删除。
    /// </summary>
    public const string ActionUserDelete = "btn:ecn:user:delete";

    /// <summary>
    /// 系统用户导入。
    /// </summary>
    public const string ActionUserImport = "btn:ecn:user:import";

    /// <summary>
    /// 系统用户导出。
    /// </summary>
    public const string ActionUserExport = "btn:ecn:user:export";

    /// <summary>
    /// 系统菜单查询。
    /// </summary>
    public const string ActionMenuQuery = "btn:ecn:menu:query";

    /// <summary>
    /// 系统菜单重置。
    /// </summary>
    public const string ActionMenuReset = "btn:ecn:menu:reset";

    /// <summary>
    /// 系统菜单刷新。
    /// </summary>
    public const string ActionMenuReload = "btn:ecn:menu:reload";

    /// <summary>
    /// 系统菜单新增。
    /// </summary>
    public const string ActionMenuCreate = "btn:ecn:menu:create";

    /// <summary>
    /// 系统菜单更新。
    /// </summary>
    public const string ActionMenuUpdate = "btn:ecn:menu:update";

    /// <summary>
    /// 系统菜单删除。
    /// </summary>
    public const string ActionMenuDelete = "btn:ecn:menu:delete";

    /// <summary>
    /// 系统菜单导入。
    /// </summary>
    public const string ActionMenuImport = "btn:ecn:menu:import";

    /// <summary>
    /// 系统菜单导出。
    /// </summary>
    public const string ActionMenuExport = "btn:ecn:menu:export";

    /// <summary>
    /// 系统角色查询。
    /// </summary>
    public const string ActionRoleQuery = "btn:ecn:role:query";

    /// <summary>
    /// 系统角色重置。
    /// </summary>
    public const string ActionRoleReset = "btn:ecn:role:reset";

    /// <summary>
    /// 系统角色刷新。
    /// </summary>
    public const string ActionRoleReload = "btn:ecn:role:reload";

    /// <summary>
    /// 系统角色新增。
    /// </summary>
    public const string ActionRoleCreate = "btn:ecn:role:create";

    /// <summary>
    /// 系统角色更新。
    /// </summary>
    public const string ActionRoleUpdate = "btn:ecn:role:update";

    /// <summary>
    /// 系统角色删除。
    /// </summary>
    public const string ActionRoleDelete = "btn:ecn:role:delete";

    /// <summary>
    /// 系统角色导入。
    /// </summary>
    public const string ActionRoleImport = "btn:ecn:role:import";

    /// <summary>
    /// 系统角色导出。
    /// </summary>
    public const string ActionRoleExport = "btn:ecn:role:export";

    /// <summary>
    /// 用户角色查询。
    /// </summary>
    public const string ActionUserRoleQuery = "btn:ecn:userrole:query";

    /// <summary>
    /// 用户角色重置。
    /// </summary>
    public const string ActionUserRoleReset = "btn:ecn:userrole:reset";

    /// <summary>
    /// 用户角色刷新。
    /// </summary>
    public const string ActionUserRoleReload = "btn:ecn:userrole:reload";

    /// <summary>
    /// 用户角色新增。
    /// </summary>
    public const string ActionUserRoleCreate = "btn:ecn:userrole:create";

    /// <summary>
    /// 用户角色更新。
    /// </summary>
    public const string ActionUserRoleUpdate = "btn:ecn:userrole:update";

    /// <summary>
    /// 用户角色删除。
    /// </summary>
    public const string ActionUserRoleDelete = "btn:ecn:userrole:delete";

    /// <summary>
    /// 用户角色导入。
    /// </summary>
    public const string ActionUserRoleImport = "btn:ecn:userrole:import";

    /// <summary>
    /// 用户角色导出。
    /// </summary>
    public const string ActionUserRoleExport = "btn:ecn:userrole:export";

    /// <summary>
    /// 用户角色分配。
    /// </summary>
    public const string ActionUserRoleAssign = "btn:ecn:userrole:assign";

    /// <summary>
    /// 角色菜单查询。
    /// </summary>
    public const string ActionRoleMenuQuery = "btn:ecn:rolemenu:query";

    /// <summary>
    /// 角色菜单重置。
    /// </summary>
    public const string ActionRoleMenuReset = "btn:ecn:rolemenu:reset";

    /// <summary>
    /// 角色菜单刷新。
    /// </summary>
    public const string ActionRoleMenuReload = "btn:ecn:rolemenu:reload";

    /// <summary>
    /// 角色菜单新增。
    /// </summary>
    public const string ActionRoleMenuCreate = "btn:ecn:rolemenu:create";

    /// <summary>
    /// 角色菜单更新。
    /// </summary>
    public const string ActionRoleMenuUpdate = "btn:ecn:rolemenu:update";

    /// <summary>
    /// 角色菜单删除。
    /// </summary>
    public const string ActionRoleMenuDelete = "btn:ecn:rolemenu:delete";

    /// <summary>
    /// 角色菜单导入。
    /// </summary>
    public const string ActionRoleMenuImport = "btn:ecn:rolemenu:import";

    /// <summary>
    /// 角色菜单导出。
    /// </summary>
    public const string ActionRoleMenuExport = "btn:ecn:rolemenu:export";

    /// <summary>
    /// 角色菜单授权。
    /// </summary>
    public const string ActionRoleMenuGrant = "btn:ecn:rolemenu:grant";

    /// <summary>
    /// 本地化语言查询。
    /// </summary>
    public const string ActionLanguageQuery = "btn:ecn:language:query";

    /// <summary>
    /// 本地化语言刷新。
    /// </summary>
    public const string ActionLanguageReload = "btn:ecn:language:reload";

    /// <summary>
    /// 本地化语言新增。
    /// </summary>
    public const string ActionLanguageCreate = "btn:ecn:language:create";

    /// <summary>
    /// 本地化语言更新。
    /// </summary>
    public const string ActionLanguageUpdate = "btn:ecn:language:update";

    /// <summary>
    /// 本地化语言删除。
    /// </summary>
    public const string ActionLanguageDelete = "btn:ecn:language:delete";

    /// <summary>
    /// 本地化语言导入。
    /// </summary>
    public const string ActionLanguageImport = "btn:ecn:language:import";

    /// <summary>
    /// 本地化语言导出。
    /// </summary>
    public const string ActionLanguageExport = "btn:ecn:language:export";

    /// <summary>
    /// 本地化翻译查询。
    /// </summary>
    public const string ActionTranslationQuery = "btn:ecn:translation:query";

    /// <summary>
    /// 本地化翻译刷新。
    /// </summary>
    public const string ActionTranslationReload = "btn:ecn:translation:reload";

    /// <summary>
    /// 本地化翻译新增。
    /// </summary>
    public const string ActionTranslationCreate = "btn:ecn:translation:create";

    /// <summary>
    /// 本地化翻译更新。
    /// </summary>
    public const string ActionTranslationUpdate = "btn:ecn:translation:update";

    /// <summary>
    /// 本地化翻译删除。
    /// </summary>
    public const string ActionTranslationDelete = "btn:ecn:translation:delete";

    /// <summary>
    /// 本地化翻译导入。
    /// </summary>
    public const string ActionTranslationImport = "btn:ecn:translation:import";

    /// <summary>
    /// 本地化翻译导出。
    /// </summary>
    public const string ActionTranslationExport = "btn:ecn:translation:export";

    /// <summary>
    /// 操作日志查询。
    /// </summary>
    public const string ActionLogOperQuery = "btn:ecn:logoper:query";

    /// <summary>
    /// 操作日志重置。
    /// </summary>
    public const string ActionLogOperReset = "btn:ecn:logoper:reset";

    /// <summary>
    /// 操作日志刷新。
    /// </summary>
    public const string ActionLogOperReload = "btn:ecn:logoper:reload";

    /// <summary>
    /// 操作日志导出。
    /// </summary>
    public const string ActionLogOperExport = "btn:ecn:logoper:export";

    /// <summary>
    /// 运行日志查询。
    /// </summary>
    public const string ActionLogRunQuery = "btn:ecn:logrun:query";

    /// <summary>
    /// 运行日志重置。
    /// </summary>
    public const string ActionLogRunReset = "btn:ecn:logrun:reset";

    /// <summary>
    /// 运行日志刷新。
    /// </summary>
    public const string ActionLogRunReload = "btn:ecn:logrun:reload";

    /// <summary>
    /// 运行日志导出。
    /// </summary>
    public const string ActionLogRunExport = "btn:ecn:logrun:export";

    /// <summary>
    /// 设变查询重置。
    /// </summary>
    public const string ActionQueryReset = "btn:ecn:query:reset";

    /// <summary>
    /// 设变查询刷新。
    /// </summary>
    public const string ActionQueryReload = "btn:ecn:query:reload";

    /// <summary>
    /// 本地化语言重置。
    /// </summary>
    public const string ActionLanguageReset = "btn:ecn:language:reset";

    /// <summary>
    /// 本地化翻译重置。
    /// </summary>
    public const string ActionTranslationReset = "btn:ecn:translation:reset";

    /// <summary>
    /// 系统信息刷新。
    /// </summary>
    public const string ActionSystemReload = "btn:ecn:system:reload";

    /// <summary>
    /// 菜单 Tag 对应权限编码。
    /// </summary>
    /// <param name="tag">
    /// 导航 Tag。
    /// </param>
    /// <returns>
    /// 权限编码；无对应菜单时为 null。
    /// </returns>
    public static string? MenuCodeForTag(string tag) => tag switch
    {
        "Home" => MenuHome,
        "Settings" => MenuSettings,
        "Dirs" => MenuDirs,
        "Params" => MenuParams,
        "Passwords" => MenuPasswords,
        "Import" => MenuImport,
        "Query" => MenuQuery,
        "Perm" => MenuPerm,
        "User" => MenuUser,
        "Menu" => MenuCatalog,
        "Role" => MenuRole,
        "UserRole" => MenuUserRole,
        "RoleMenu" => MenuRoleMenu,
        "Language" or "Locale" => MenuLocale,
        "Translation" => MenuTranslation,
        "Log" => MenuLog,
        "OperLog" => MenuLogOper,
        "RuntimeLog" => MenuLogRun,
        "Help" => MenuHelp,
        "HelpView" => MenuHelpDoc,
        "HelpLicense" => MenuHelpLicense,
        "HelpAbout" => MenuHelpAbout,
        "HelpSystem" => MenuSystem,
        "System" => MenuSystem,
        _ => null
    };
}
