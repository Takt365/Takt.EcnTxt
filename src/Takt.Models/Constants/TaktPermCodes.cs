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
/// 目录：dir:Ecn:{业务}:list。
/// 菜单：menu:Ecn:{业务}:list。
/// 按钮：btn:Ecn:{业务}:{动作}。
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
    public const string Domain = "Ecn";

    /// <summary>
    /// 身份认证按钮权限前缀。
    /// </summary>
    /// <remarks>
    /// 值为 btn:Ecn:perm:。
    /// </remarks>
    public const string BtnPermPrefix = "btn:Ecn:perm:";

    /// <summary>
    /// 身份认证菜单编码。
    /// </summary>
    public const string MenuCodeIdentity = "DIR_EcnTXT_IDENTITY";

    /// <summary>
    /// 系统帮助菜单编码。
    /// </summary>
    public const string MenuCodeHelp = "DIR_EcnTXT_HELP";

    /// <summary>
    /// 主页菜单编码。
    /// </summary>
    public const string MenuCodeHome = "MENU_EcnTXT_HOME";

    /// <summary>
    /// 本地化菜单编码。
    /// </summary>
    public const string MenuCodeLocale = "DIR_EcnTXT_LOCALE";

    /// <summary>
    /// 主页。
    /// </summary>
    /// <remarks>
    /// 值为 menu:Ecn:home:list。
    /// </remarks>
    public const string MenuHome = "menu:Ecn:home:list";

    /// <summary>
    /// 系统设置。
    /// </summary>
    /// <remarks>
    /// 值为 dir:Ecn:settings:list。
    /// 页面内工作目录、系统参数、密码管理使用对应菜单权限。
    /// </remarks>
    public const string MenuSettings = "dir:Ecn:settings:list";

    /// <summary>
    /// 工作目录。
    /// </summary>
    public const string MenuDirs = "menu:Ecn:dirs:list";

    /// <summary>
    /// 系统参数。
    /// </summary>
    /// <remarks>
    /// 值为 menu:Ecn:params:list。
    /// </remarks>
    public const string MenuParams = "menu:Ecn:params:list";

    /// <summary>
    /// 密码管理。
    /// </summary>
    /// <remarks>
    /// 值为 menu:Ecn:passwords:list。
    /// </remarks>
    public const string MenuPasswords = "menu:Ecn:passwords:list";

    /// <summary>
    /// 系统信息。
    /// </summary>
    /// <remarks>
    /// 值为 menu:Ecn:system:list。
    /// 帮助选择器栏末尾的系统信息。
    /// </remarks>
    public const string MenuSystem = "menu:Ecn:system:list";

    /// <summary>
    /// 系统日志。
    /// </summary>
    public const string MenuLog = "dir:Ecn:log:list";

    /// <summary>
    /// 登录日志菜单。
    /// </summary>
    /// <remarks>
    /// 权限码：menu:Ecn:loglogin:list。
    /// </remarks>
    public const string MenuLogLogin = "menu:Ecn:loglogin:list";

    /// <summary>
    /// 操作日志。
    /// </summary>
    public const string MenuLogOper = "menu:Ecn:logoper:list";

    /// <summary>
    /// 执行日志。
    /// </summary>
    public const string MenuLogRun = "menu:Ecn:logrun:list";

    /// <summary>
    /// TXT导入。
    /// </summary>
    public const string MenuImport = "menu:Ecn:import:list";

    /// <summary>
    /// 设变查询。
    /// </summary>
    public const string MenuQuery = "menu:Ecn:query:list";

    /// <summary>
    /// 身份认证。
    /// </summary>
    public const string MenuPerm = "dir:Ecn:perm:list";

    /// <summary>
    /// 系统用户。
    /// </summary>
    public const string MenuUser = "menu:Ecn:user:list";

    /// <summary>
    /// 系统菜单。
    /// </summary>
    public const string MenuCatalog = "menu:Ecn:menu:list";

    /// <summary>
    /// 系统角色。
    /// </summary>
    public const string MenuRole = "menu:Ecn:role:list";

    /// <summary>
    /// 用户角色。
    /// </summary>
    public const string MenuUserRole = "menu:Ecn:userrole:list";

    /// <summary>
    /// 角色菜单。
    /// </summary>
    public const string MenuRoleMenu = "menu:Ecn:rolemenu:list";

    /// <summary>
    /// 本地化。
    /// </summary>
    /// <remarks>
    /// 值为 dir:Ecn:locale:list。
    /// 页面内本地化语言、本地化翻译使用对应菜单权限。
    /// </remarks>
    public const string MenuLocale = "dir:Ecn:locale:list";

    /// <summary>
    /// 本地化语言。
    /// </summary>
    public const string MenuCulture = "menu:Ecn:culture:list";

    /// <summary>
    /// 本地化翻译。
    /// </summary>
    public const string MenuTranslation = "menu:Ecn:translation:list";

    /// <summary>
    /// 系统帮助。
    /// </summary>
    public const string MenuHelp = "dir:Ecn:help:list";

    /// <summary>
    /// 查看文档。
    /// </summary>
    public const string MenuHelpDoc = "menu:Ecn:helpdoc:list";

    /// <summary>
    /// 查看许可。
    /// </summary>
    public const string MenuHelpLicense = "menu:Ecn:helplicense:list";

    /// <summary>
    /// 关于设变数据。
    /// </summary>
    public const string MenuHelpAbout = "menu:Ecn:helpabout:list";

    /// <summary>
    /// 测试数据库连接。
    /// </summary>
    public const string ActionSystemTest = "btn:Ecn:system:test";

    /// <summary>
    /// 切换工作目录。
    /// </summary>
    public const string ActionDirsSwitch = "btn:Ecn:dirs:switch";

    /// <summary>
    /// 更新数据库密码。
    /// </summary>
    /// <remarks>
    /// 值为 btn:Ecn:passwords:database。挂在密码管理菜单下。
    /// </remarks>
    public const string ActionPasswordsDatabase = "btn:Ecn:passwords:database";

    /// <summary>
    /// 浏览导入目录。
    /// </summary>
    public const string ActionImportBrowse = "btn:Ecn:import:browse";

    /// <summary>
    /// 读取并预览。
    /// </summary>
    public const string ActionImportPreview = "btn:Ecn:import:preview";

    /// <summary>
    /// 导入数据库。
    /// </summary>
    public const string ActionImportImport = "btn:Ecn:import:import";

    /// <summary>
    /// 同步到设变数据库。
    /// </summary>
    public const string ActionImportSync = "btn:Ecn:import:sync";

    /// <summary>
    /// 预览下载。
    /// </summary>
    public const string ActionImportDownloadPreview = "btn:Ecn:import:downloadpreview";

    /// <summary>
    /// 下载排除清单。
    /// </summary>
    public const string ActionImportDownloadExclusions = "btn:Ecn:import:downloadexclusions";

    /// <summary>
    /// 刷新导入预览表。
    /// </summary>
    public const string ActionImportReload = "btn:Ecn:import:reload";

    /// <summary>
    /// 设变查询。
    /// </summary>
    public const string ActionQuerySearch = "btn:Ecn:query:search";

    /// <summary>
    /// 查看子表明细。
    /// </summary>
    public const string ActionQueryLines = "btn:Ecn:query:lines";

    /// <summary>
    /// 系统用户查询。
    /// </summary>
    public const string ActionUserQuery = "btn:Ecn:user:query";

    /// <summary>
    /// 系统用户重置。
    /// </summary>
    public const string ActionUserReset = "btn:Ecn:user:reset";

    /// <summary>
    /// 系统用户刷新。
    /// </summary>
    public const string ActionUserReload = "btn:Ecn:user:reload";

    /// <summary>
    /// 系统用户新增。
    /// </summary>
    public const string ActionUserCreate = "btn:Ecn:user:create";

    /// <summary>
    /// 系统用户更新。
    /// </summary>
    public const string ActionUserUpdate = "btn:Ecn:user:update";

    /// <summary>
    /// 系统用户删除。
    /// </summary>
    public const string ActionUserDelete = "btn:Ecn:user:delete";

    /// <summary>
    /// 系统用户导入。
    /// </summary>
    public const string ActionUserImport = "btn:Ecn:user:import";

    /// <summary>
    /// 系统用户导出。
    /// </summary>
    public const string ActionUserExport = "btn:Ecn:user:export";

    /// <summary>
    /// 系统菜单查询。
    /// </summary>
    public const string ActionMenuQuery = "btn:Ecn:menu:query";

    /// <summary>
    /// 系统菜单重置。
    /// </summary>
    public const string ActionMenuReset = "btn:Ecn:menu:reset";

    /// <summary>
    /// 系统菜单刷新。
    /// </summary>
    public const string ActionMenuReload = "btn:Ecn:menu:reload";

    /// <summary>
    /// 系统菜单新增。
    /// </summary>
    public const string ActionMenuCreate = "btn:Ecn:menu:create";

    /// <summary>
    /// 系统菜单更新。
    /// </summary>
    public const string ActionMenuUpdate = "btn:Ecn:menu:update";

    /// <summary>
    /// 系统菜单删除。
    /// </summary>
    public const string ActionMenuDelete = "btn:Ecn:menu:delete";

    /// <summary>
    /// 系统菜单导入。
    /// </summary>
    public const string ActionMenuImport = "btn:Ecn:menu:import";

    /// <summary>
    /// 系统菜单导出。
    /// </summary>
    public const string ActionMenuExport = "btn:Ecn:menu:export";

    /// <summary>
    /// 系统角色查询。
    /// </summary>
    public const string ActionRoleQuery = "btn:Ecn:role:query";

    /// <summary>
    /// 系统角色重置。
    /// </summary>
    public const string ActionRoleReset = "btn:Ecn:role:reset";

    /// <summary>
    /// 系统角色刷新。
    /// </summary>
    public const string ActionRoleReload = "btn:Ecn:role:reload";

    /// <summary>
    /// 系统角色新增。
    /// </summary>
    public const string ActionRoleCreate = "btn:Ecn:role:create";

    /// <summary>
    /// 系统角色更新。
    /// </summary>
    public const string ActionRoleUpdate = "btn:Ecn:role:update";

    /// <summary>
    /// 系统角色删除。
    /// </summary>
    public const string ActionRoleDelete = "btn:Ecn:role:delete";

    /// <summary>
    /// 系统角色导入。
    /// </summary>
    public const string ActionRoleImport = "btn:Ecn:role:import";

    /// <summary>
    /// 系统角色导出。
    /// </summary>
    public const string ActionRoleExport = "btn:Ecn:role:export";

    /// <summary>
    /// 用户角色查询。
    /// </summary>
    public const string ActionUserRoleQuery = "btn:Ecn:userrole:query";

    /// <summary>
    /// 用户角色重置。
    /// </summary>
    public const string ActionUserRoleReset = "btn:Ecn:userrole:reset";

    /// <summary>
    /// 用户角色刷新。
    /// </summary>
    public const string ActionUserRoleReload = "btn:Ecn:userrole:reload";

    /// <summary>
    /// 用户角色新增。
    /// </summary>
    public const string ActionUserRoleCreate = "btn:Ecn:userrole:create";

    /// <summary>
    /// 用户角色更新。
    /// </summary>
    public const string ActionUserRoleUpdate = "btn:Ecn:userrole:update";

    /// <summary>
    /// 用户角色删除。
    /// </summary>
    public const string ActionUserRoleDelete = "btn:Ecn:userrole:delete";

    /// <summary>
    /// 用户角色导入。
    /// </summary>
    public const string ActionUserRoleImport = "btn:Ecn:userrole:import";

    /// <summary>
    /// 用户角色导出。
    /// </summary>
    public const string ActionUserRoleExport = "btn:Ecn:userrole:export";

    /// <summary>
    /// 用户角色分配。
    /// </summary>
    public const string ActionUserRoleAssign = "btn:Ecn:userrole:assign";

    /// <summary>
    /// 角色菜单查询。
    /// </summary>
    public const string ActionRoleMenuQuery = "btn:Ecn:rolemenu:query";

    /// <summary>
    /// 角色菜单重置。
    /// </summary>
    public const string ActionRoleMenuReset = "btn:Ecn:rolemenu:reset";

    /// <summary>
    /// 角色菜单刷新。
    /// </summary>
    public const string ActionRoleMenuReload = "btn:Ecn:rolemenu:reload";

    /// <summary>
    /// 角色菜单新增。
    /// </summary>
    public const string ActionRoleMenuCreate = "btn:Ecn:rolemenu:create";

    /// <summary>
    /// 角色菜单更新。
    /// </summary>
    public const string ActionRoleMenuUpdate = "btn:Ecn:rolemenu:update";

    /// <summary>
    /// 角色菜单删除。
    /// </summary>
    public const string ActionRoleMenuDelete = "btn:Ecn:rolemenu:delete";

    /// <summary>
    /// 角色菜单导入。
    /// </summary>
    public const string ActionRoleMenuImport = "btn:Ecn:rolemenu:import";

    /// <summary>
    /// 角色菜单导出。
    /// </summary>
    public const string ActionRoleMenuExport = "btn:Ecn:rolemenu:export";

    /// <summary>
    /// 角色菜单授权。
    /// </summary>
    public const string ActionRoleMenuGrant = "btn:Ecn:rolemenu:grant";

    /// <summary>
    /// 本地化语言查询。
    /// </summary>
    public const string ActionCultureQuery = "btn:Ecn:culture:query";

    /// <summary>
    /// 本地化语言刷新。
    /// </summary>
    public const string ActionCultureReload = "btn:Ecn:culture:reload";

    /// <summary>
    /// 本地化语言新增。
    /// </summary>
    public const string ActionCultureCreate = "btn:Ecn:culture:create";

    /// <summary>
    /// 本地化语言更新。
    /// </summary>
    public const string ActionCultureUpdate = "btn:Ecn:culture:update";

    /// <summary>
    /// 本地化语言删除。
    /// </summary>
    public const string ActionCultureDelete = "btn:Ecn:culture:delete";

    /// <summary>
    /// 本地化语言导入。
    /// </summary>
    public const string ActionCultureImport = "btn:Ecn:culture:import";

    /// <summary>
    /// 本地化语言导出。
    /// </summary>
    public const string ActionCultureExport = "btn:Ecn:culture:export";

    /// <summary>
    /// 本地化翻译查询。
    /// </summary>
    public const string ActionTranslationQuery = "btn:Ecn:translation:query";

    /// <summary>
    /// 本地化翻译刷新。
    /// </summary>
    public const string ActionTranslationReload = "btn:Ecn:translation:reload";

    /// <summary>
    /// 本地化翻译新增。
    /// </summary>
    public const string ActionTranslationCreate = "btn:Ecn:translation:create";

    /// <summary>
    /// 本地化翻译更新。
    /// </summary>
    public const string ActionTranslationUpdate = "btn:Ecn:translation:update";

    /// <summary>
    /// 本地化翻译删除。
    /// </summary>
    public const string ActionTranslationDelete = "btn:Ecn:translation:delete";

    /// <summary>
    /// 本地化翻译导入。
    /// </summary>
    public const string ActionTranslationImport = "btn:Ecn:translation:import";

    /// <summary>
    /// 本地化翻译导出。
    /// </summary>
    public const string ActionTranslationExport = "btn:Ecn:translation:export";

    /// <summary>
    /// 查询登录日志。
    /// </summary>
    /// <remarks>
    /// 权限码：btn:Ecn:loglogin:query。
    /// </remarks>
    public const string ActionLogLoginQuery = "btn:Ecn:loglogin:query";

    /// <summary>
    /// 重置登录日志。
    /// </summary>
    /// <remarks>
    /// 权限码：btn:Ecn:loglogin:reset。
    /// </remarks>
    public const string ActionLogLoginReset = "btn:Ecn:loglogin:reset";

    /// <summary>
    /// 刷新登录日志。
    /// </summary>
    /// <remarks>
    /// 权限码：btn:Ecn:loglogin:reload。
    /// </remarks>
    public const string ActionLogLoginReload = "btn:Ecn:loglogin:reload";

    /// <summary>
    /// 导出登录日志。
    /// </summary>
    /// <remarks>
    /// 权限码：btn:Ecn:loglogin:export。
    /// </remarks>
    public const string ActionLogLoginExport = "btn:Ecn:loglogin:export";

    /// <summary>
    /// 删除登录日志。
    /// </summary>
    /// <remarks>
    /// 权限码：btn:Ecn:loglogin:delete。
    /// </remarks>
    public const string ActionLogLoginDelete = "btn:Ecn:loglogin:delete";

    /// <summary>
    /// 操作日志查询。
    /// </summary>
    public const string ActionLogOperQuery = "btn:Ecn:logoper:query";

    /// <summary>
    /// 操作日志重置。
    /// </summary>
    public const string ActionLogOperReset = "btn:Ecn:logoper:reset";

    /// <summary>
    /// 操作日志刷新。
    /// </summary>
    public const string ActionLogOperReload = "btn:Ecn:logoper:reload";

    /// <summary>
    /// 操作日志导出。
    /// </summary>
    public const string ActionLogOperExport = "btn:Ecn:logoper:export";

    /// <summary>
    /// 删除操作日志。
    /// </summary>
    /// <remarks>
    /// 权限码：btn:Ecn:logoper:delete。
    /// </remarks>
    public const string ActionLogOperDelete = "btn:Ecn:logoper:delete";

    /// <summary>
    /// 执行日志查询。
    /// </summary>
    public const string ActionLogRunQuery = "btn:Ecn:logrun:query";

    /// <summary>
    /// 执行日志重置。
    /// </summary>
    public const string ActionLogRunReset = "btn:Ecn:logrun:reset";

    /// <summary>
    /// 执行日志刷新。
    /// </summary>
    public const string ActionLogRunReload = "btn:Ecn:logrun:reload";

    /// <summary>
    /// 执行日志导出。
    /// </summary>
    public const string ActionLogRunExport = "btn:Ecn:logrun:export";

    /// <summary>
    /// 删除执行日志。
    /// </summary>
    /// <remarks>
    /// 权限码：btn:Ecn:logrun:delete。
    /// </remarks>
    public const string ActionLogRunDelete = "btn:Ecn:logrun:delete";

    /// <summary>
    /// 设变查询重置。
    /// </summary>
    public const string ActionQueryReset = "btn:Ecn:query:reset";

    /// <summary>
    /// 设变查询刷新。
    /// </summary>
    public const string ActionQueryReload = "btn:Ecn:query:reload";

    /// <summary>
    /// 本地化语言重置。
    /// </summary>
    public const string ActionCultureReset = "btn:Ecn:culture:reset";

    /// <summary>
    /// 本地化翻译重置。
    /// </summary>
    public const string ActionTranslationReset = "btn:Ecn:translation:reset";

    /// <summary>
    /// 系统信息刷新。
    /// </summary>
    public const string ActionSystemReload = "btn:Ecn:system:reload";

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
        "Culture" or "Locale" => MenuLocale,
        "Translation" => MenuTranslation,
        "Log" => MenuLog,
        "LoginLog" => MenuLogLogin,
        "OperLog" => MenuLogOper,
        "RunLog" => MenuLogRun,
        "Help" => MenuHelp,
        "HelpView" => MenuHelpDoc,
        "HelpLicense" => MenuHelpLicense,
        "HelpAbout" => MenuHelpAbout,
        "HelpSystem" => MenuSystem,
        "System" => MenuSystem,
        _ => null
    };
}
