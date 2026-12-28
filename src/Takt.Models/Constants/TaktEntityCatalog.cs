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
/// TransKey 使用 entity.table.*、entity.field.*、entity.user.*、entity.role.*、entity.perm.*、entity.dir.*、entity.menu.*、entity.btn.*、dict.*、language.name.*。
/// </remarks>
public static class TaktEntityCatalog
{
    /// <summary>
    /// 实体翻译种子行。
    /// </summary>
    private static readonly TaktEntityText[] Texts =
    [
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

        new("en-US", "entity.field.pp_sapecn.d_sap_zpabd_z001", "ECN number", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z001"),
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

        new("en-US", "entity.field.pp_sapecn.d_sap_zpabd_z008", "ECN meeting", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z008"),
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

        new("en-US", "entity.field.pp_sapecnsub.d_sap_zpabd_s001", "ECN number", "Entity", "TaktPpSapEcnSub.D_SAP_ZPABD_S001"),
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

        new("en-US", "entity.field.takt_wpf_ecntxt_echeader.sourceeccode", "ECN number", "Entity", "TaktSourceEcHeader.SourceEcCode"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_echeader.sourceeccode", "設変番号", "Entity", "TaktSourceEcHeader.SourceEcCode"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_echeader.sourceeccode", "设变号码", "Entity", "TaktSourceEcHeader.SourceEcCode"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_echeader.sourceeccode", "設變號碼", "Entity", "TaktSourceEcHeader.SourceEcCode"),

        new("en-US", "entity.field.takt_wpf_ecntxt_echeader.sourceeccontent", "Engineering change content", "Entity", "TaktSourceEcHeader.SourceEcContent"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_echeader.sourceeccontent", "設変内容", "Entity", "TaktSourceEcHeader.SourceEcContent"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_echeader.sourceeccontent", "设变内容", "Entity", "TaktSourceEcHeader.SourceEcContent"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_echeader.sourceeccontent", "設變內容", "Entity", "TaktSourceEcHeader.SourceEcContent"),

        new("en-US", "entity.field.takt_wpf_ecntxt_echeader.sourceecmeeting", "ECN meeting", "Entity", "TaktSourceEcHeader.SourceEcMeeting"),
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

        new("en-US", "entity.field.takt_wpf_ecntxt_ecline.sourceeccode", "ECN number", "Entity", "TaktSourceEcLine.SourceEcCode"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_ecline.sourceeccode", "設変番号", "Entity", "TaktSourceEcLine.SourceEcCode"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_ecline.sourceeccode", "设变号码", "Entity", "TaktSourceEcLine.SourceEcCode"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_ecline.sourceeccode", "設變號碼", "Entity", "TaktSourceEcLine.SourceEcCode"),

        new("en-US", "entity.field.takt_wpf_ecntxt_ecline.sourceecheaderid", "Main table ID", "Entity", "TaktSourceEcLine.SourceEcHeaderId"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_ecline.sourceecheaderid", "メインテーブルID", "Entity", "TaktSourceEcLine.SourceEcHeaderId"),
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

        new("en-US", "entity.field.takt_wpf_ecntxt_language.createdat", "Creation Time", "Entity", "TaktEcnTxtLanguage.CreatedAt"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_language.createdat", "作成時間", "Entity", "TaktEcnTxtLanguage.CreatedAt"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_language.createdat", "创建时间", "Entity", "TaktEcnTxtLanguage.CreatedAt"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_language.createdat", "建立時間", "Entity", "TaktEcnTxtLanguage.CreatedAt"),

        new("en-US", "entity.field.takt_wpf_ecntxt_language.createdby", "Creator", "Entity", "TaktEcnTxtLanguage.CreatedBy"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_language.createdby", "作成者", "Entity", "TaktEcnTxtLanguage.CreatedBy"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_language.createdby", "创建人", "Entity", "TaktEcnTxtLanguage.CreatedBy"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_language.createdby", "建立人", "Entity", "TaktEcnTxtLanguage.CreatedBy"),

        new("en-US", "entity.field.takt_wpf_ecntxt_language.deletedat", "Delete time", "Entity", "TaktEcnTxtLanguage.DeletedAt"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_language.deletedat", "削除日時", "Entity", "TaktEcnTxtLanguage.DeletedAt"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_language.deletedat", "删除时间", "Entity", "TaktEcnTxtLanguage.DeletedAt"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_language.deletedat", "刪除時間", "Entity", "TaktEcnTxtLanguage.DeletedAt"),

        new("en-US", "entity.field.takt_wpf_ecntxt_language.deletedby", "Deleted by", "Entity", "TaktEcnTxtLanguage.DeletedBy"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_language.deletedby", "削除者", "Entity", "TaktEcnTxtLanguage.DeletedBy"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_language.deletedby", "删除人", "Entity", "TaktEcnTxtLanguage.DeletedBy"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_language.deletedby", "刪除人", "Entity", "TaktEcnTxtLanguage.DeletedBy"),

        new("en-US", "entity.field.takt_wpf_ecntxt_language.extfield", "Extra field", "Entity", "TaktEcnTxtLanguage.ExtField"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_language.extfield", "拡張フィールド", "Entity", "TaktEcnTxtLanguage.ExtField"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_language.extfield", "扩展字段", "Entity", "TaktEcnTxtLanguage.ExtField"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_language.extfield", "擴展欄位", "Entity", "TaktEcnTxtLanguage.ExtField"),

        new("en-US", "entity.field.takt_wpf_ecntxt_language.id", "Primary key ID", "Entity", "TaktEcnTxtLanguage.Id"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_language.id", "主キーID", "Entity", "TaktEcnTxtLanguage.Id"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_language.id", "主键 Id", "Entity", "TaktEcnTxtLanguage.Id"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_language.id", "主鍵 Id", "Entity", "TaktEcnTxtLanguage.Id"),

        new("en-US", "entity.field.takt_wpf_ecntxt_language.isbuiltin", "Built-in", "Entity", "TaktEcnTxtLanguage.IsBuiltin"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_language.isbuiltin", "組み込みかどうか", "Entity", "TaktEcnTxtLanguage.IsBuiltin"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_language.isbuiltin", "是否内置", "Entity", "TaktEcnTxtLanguage.IsBuiltin"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_language.isbuiltin", "是否內置", "Entity", "TaktEcnTxtLanguage.IsBuiltin"),

        new("en-US", "entity.field.takt_wpf_ecntxt_language.isdefault", "Default", "Entity", "TaktEcnTxtLanguage.IsDefault"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_language.isdefault", "既定かどうか", "Entity", "TaktEcnTxtLanguage.IsDefault"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_language.isdefault", "是否默认", "Entity", "TaktEcnTxtLanguage.IsDefault"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_language.isdefault", "是否預設", "Entity", "TaktEcnTxtLanguage.IsDefault"),

        new("en-US", "entity.field.takt_wpf_ecntxt_language.isdeleted", "Deleted", "Entity", "TaktEcnTxtLanguage.IsDeleted"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_language.isdeleted", "削除済み", "Entity", "TaktEcnTxtLanguage.IsDeleted"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_language.isdeleted", "是否删除", "Entity", "TaktEcnTxtLanguage.IsDeleted"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_language.isdeleted", "是否刪除", "Entity", "TaktEcnTxtLanguage.IsDeleted"),

        new("en-US", "entity.field.takt_wpf_ecntxt_language.isenabled", "Enabled", "Entity", "TaktEcnTxtLanguage.IsEnabled"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_language.isenabled", "有効かどうか", "Entity", "TaktEcnTxtLanguage.IsEnabled"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_language.isenabled", "是否启用", "Entity", "TaktEcnTxtLanguage.IsEnabled"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_language.isenabled", "是否啟用", "Entity", "TaktEcnTxtLanguage.IsEnabled"),

        new("en-US", "entity.field.takt_wpf_ecntxt_language.languagecode", "Language Code", "Entity", "TaktEcnTxtLanguage.LanguageCode"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_language.languagecode", "言語コード", "Entity", "TaktEcnTxtLanguage.LanguageCode"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_language.languagecode", "语言代码", "Entity", "TaktEcnTxtLanguage.LanguageCode"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_language.languagecode", "語言代碼", "Entity", "TaktEcnTxtLanguage.LanguageCode"),

        new("en-US", "entity.field.takt_wpf_ecntxt_language.languageicon", "Language Icon", "Entity", "TaktEcnTxtLanguage.LanguageIcon"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_language.languageicon", "言語アイコン", "Entity", "TaktEcnTxtLanguage.LanguageIcon"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_language.languageicon", "语言图标", "Entity", "TaktEcnTxtLanguage.LanguageIcon"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_language.languageicon", "語言圖示", "Entity", "TaktEcnTxtLanguage.LanguageIcon"),

        new("en-US", "entity.field.takt_wpf_ecntxt_language.languagename", "Language name", "Entity", "TaktEcnTxtLanguage.LanguageName"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_language.languagename", "言語名", "Entity", "TaktEcnTxtLanguage.LanguageName"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_language.languagename", "语言名称", "Entity", "TaktEcnTxtLanguage.LanguageName"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_language.languagename", "語言名稱", "Entity", "TaktEcnTxtLanguage.LanguageName"),

        new("en-US", "entity.field.takt_wpf_ecntxt_language.nativename", "Local name", "Entity", "TaktEcnTxtLanguage.NativeName"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_language.nativename", "ローカル名", "Entity", "TaktEcnTxtLanguage.NativeName"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_language.nativename", "本地名称", "Entity", "TaktEcnTxtLanguage.NativeName"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_language.nativename", "本地名稱", "Entity", "TaktEcnTxtLanguage.NativeName"),

        new("en-US", "entity.field.takt_wpf_ecntxt_language.remark", "Remark", "Entity", "TaktEcnTxtLanguage.Remark"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_language.remark", "備考", "Entity", "TaktEcnTxtLanguage.Remark"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_language.remark", "备注", "Entity", "TaktEcnTxtLanguage.Remark"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_language.remark", "備註", "Entity", "TaktEcnTxtLanguage.Remark"),

        new("en-US", "entity.field.takt_wpf_ecntxt_language.sortorder", "Sort order", "Entity", "TaktEcnTxtLanguage.SortOrder"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_language.sortorder", "並び順", "Entity", "TaktEcnTxtLanguage.SortOrder"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_language.sortorder", "排序号", "Entity", "TaktEcnTxtLanguage.SortOrder"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_language.sortorder", "排序號", "Entity", "TaktEcnTxtLanguage.SortOrder"),

        new("en-US", "entity.field.takt_wpf_ecntxt_language.updatedat", "Update time", "Entity", "TaktEcnTxtLanguage.UpdatedAt"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_language.updatedat", "更新時間", "Entity", "TaktEcnTxtLanguage.UpdatedAt"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_language.updatedat", "更新时间", "Entity", "TaktEcnTxtLanguage.UpdatedAt"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_language.updatedat", "更新時間", "Entity", "TaktEcnTxtLanguage.UpdatedAt"),

        new("en-US", "entity.field.takt_wpf_ecntxt_language.updatedby", "Updater", "Entity", "TaktEcnTxtLanguage.UpdatedBy"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_language.updatedby", "更新者", "Entity", "TaktEcnTxtLanguage.UpdatedBy"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_language.updatedby", "更新人", "Entity", "TaktEcnTxtLanguage.UpdatedBy"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_language.updatedby", "更新人", "Entity", "TaktEcnTxtLanguage.UpdatedBy"),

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

        new("en-US", "entity.field.takt_wpf_ecntxt_operlog.osuilanguage", "Language", "Entity", "TaktEcnTxtOperLog.OsUiLanguage"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_operlog.osuilanguage", "言語", "Entity", "TaktEcnTxtOperLog.OsUiLanguage"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_operlog.osuilanguage", "语言", "Entity", "TaktEcnTxtOperLog.OsUiLanguage"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_operlog.osuilanguage", "語言", "Entity", "TaktEcnTxtOperLog.OsUiLanguage"),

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

        new("en-US", "entity.field.takt_wpf_ecntxt_menu.deletedat", "Delete time", "Entity", "TaktEcnTxtMenu.DeletedAt"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_menu.deletedat", "削除日時", "Entity", "TaktEcnTxtMenu.DeletedAt"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_menu.deletedat", "删除时间", "Entity", "TaktEcnTxtMenu.DeletedAt"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_menu.deletedat", "刪除時間", "Entity", "TaktEcnTxtMenu.DeletedAt"),

        new("en-US", "entity.field.takt_wpf_ecntxt_menu.deletedby", "Deleted by", "Entity", "TaktEcnTxtMenu.DeletedBy"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_menu.deletedby", "削除者", "Entity", "TaktEcnTxtMenu.DeletedBy"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_menu.deletedby", "删除人", "Entity", "TaktEcnTxtMenu.DeletedBy"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_menu.deletedby", "刪除人", "Entity", "TaktEcnTxtMenu.DeletedBy"),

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

        new("en-US", "entity.field.takt_wpf_ecntxt_role.createdat", "Creation Time", "Entity", "TaktEcnTxtRole.CreatedAt"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_role.createdat", "作成時間", "Entity", "TaktEcnTxtRole.CreatedAt"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_role.createdat", "创建时间", "Entity", "TaktEcnTxtRole.CreatedAt"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_role.createdat", "建立時間", "Entity", "TaktEcnTxtRole.CreatedAt"),

        new("en-US", "entity.field.takt_wpf_ecntxt_role.createdby", "Creator", "Entity", "TaktEcnTxtRole.CreatedBy"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_role.createdby", "作成者", "Entity", "TaktEcnTxtRole.CreatedBy"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_role.createdby", "创建人", "Entity", "TaktEcnTxtRole.CreatedBy"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_role.createdby", "建立人", "Entity", "TaktEcnTxtRole.CreatedBy"),

        new("en-US", "entity.field.takt_wpf_ecntxt_role.deletedat", "Delete time", "Entity", "TaktEcnTxtRole.DeletedAt"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_role.deletedat", "削除日時", "Entity", "TaktEcnTxtRole.DeletedAt"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_role.deletedat", "删除时间", "Entity", "TaktEcnTxtRole.DeletedAt"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_role.deletedat", "刪除時間", "Entity", "TaktEcnTxtRole.DeletedAt"),

        new("en-US", "entity.field.takt_wpf_ecntxt_role.deletedby", "Deleted by", "Entity", "TaktEcnTxtRole.DeletedBy"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_role.deletedby", "削除者", "Entity", "TaktEcnTxtRole.DeletedBy"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_role.deletedby", "删除人", "Entity", "TaktEcnTxtRole.DeletedBy"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_role.deletedby", "刪除人", "Entity", "TaktEcnTxtRole.DeletedBy"),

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

        new("en-US", "entity.field.takt_wpf_ecntxt_rolemenu.createdat", "Creation Time", "Entity", "TaktEcnTxtRoleMenu.CreatedAt"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_rolemenu.createdat", "作成時間", "Entity", "TaktEcnTxtRoleMenu.CreatedAt"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_rolemenu.createdat", "创建时间", "Entity", "TaktEcnTxtRoleMenu.CreatedAt"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_rolemenu.createdat", "建立時間", "Entity", "TaktEcnTxtRoleMenu.CreatedAt"),

        new("en-US", "entity.field.takt_wpf_ecntxt_rolemenu.createdby", "Creator", "Entity", "TaktEcnTxtRoleMenu.CreatedBy"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_rolemenu.createdby", "作成者", "Entity", "TaktEcnTxtRoleMenu.CreatedBy"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_rolemenu.createdby", "创建人", "Entity", "TaktEcnTxtRoleMenu.CreatedBy"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_rolemenu.createdby", "建立人", "Entity", "TaktEcnTxtRoleMenu.CreatedBy"),

        new("en-US", "entity.field.takt_wpf_ecntxt_rolemenu.deletedat", "Delete time", "Entity", "TaktEcnTxtRoleMenu.DeletedAt"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_rolemenu.deletedat", "削除日時", "Entity", "TaktEcnTxtRoleMenu.DeletedAt"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_rolemenu.deletedat", "删除时间", "Entity", "TaktEcnTxtRoleMenu.DeletedAt"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_rolemenu.deletedat", "刪除時間", "Entity", "TaktEcnTxtRoleMenu.DeletedAt"),

        new("en-US", "entity.field.takt_wpf_ecntxt_rolemenu.deletedby", "Deleted by", "Entity", "TaktEcnTxtRoleMenu.DeletedBy"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_rolemenu.deletedby", "削除者", "Entity", "TaktEcnTxtRoleMenu.DeletedBy"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_rolemenu.deletedby", "删除人", "Entity", "TaktEcnTxtRoleMenu.DeletedBy"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_rolemenu.deletedby", "刪除人", "Entity", "TaktEcnTxtRoleMenu.DeletedBy"),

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

        new("en-US", "entity.field.takt_wpf_ecntxt_translation.createdat", "Creation Time", "Entity", "TaktEcnTxtTranslation.CreatedAt"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_translation.createdat", "作成時間", "Entity", "TaktEcnTxtTranslation.CreatedAt"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_translation.createdat", "创建时间", "Entity", "TaktEcnTxtTranslation.CreatedAt"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_translation.createdat", "建立時間", "Entity", "TaktEcnTxtTranslation.CreatedAt"),

        new("en-US", "entity.field.takt_wpf_ecntxt_translation.createdby", "Creator", "Entity", "TaktEcnTxtTranslation.CreatedBy"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_translation.createdby", "作成者", "Entity", "TaktEcnTxtTranslation.CreatedBy"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_translation.createdby", "创建人", "Entity", "TaktEcnTxtTranslation.CreatedBy"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_translation.createdby", "建立人", "Entity", "TaktEcnTxtTranslation.CreatedBy"),

        new("en-US", "entity.field.takt_wpf_ecntxt_translation.deletedat", "Delete time", "Entity", "TaktEcnTxtTranslation.DeletedAt"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_translation.deletedat", "削除日時", "Entity", "TaktEcnTxtTranslation.DeletedAt"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_translation.deletedat", "删除时间", "Entity", "TaktEcnTxtTranslation.DeletedAt"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_translation.deletedat", "刪除時間", "Entity", "TaktEcnTxtTranslation.DeletedAt"),

        new("en-US", "entity.field.takt_wpf_ecntxt_translation.deletedby", "Deleted by", "Entity", "TaktEcnTxtTranslation.DeletedBy"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_translation.deletedby", "削除者", "Entity", "TaktEcnTxtTranslation.DeletedBy"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_translation.deletedby", "删除人", "Entity", "TaktEcnTxtTranslation.DeletedBy"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_translation.deletedby", "刪除人", "Entity", "TaktEcnTxtTranslation.DeletedBy"),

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

        new("en-US", "entity.field.takt_wpf_ecntxt_translation.languagecode", "Language Code", "Entity", "TaktEcnTxtTranslation.LanguageCode"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_translation.languagecode", "言語コード", "Entity", "TaktEcnTxtTranslation.LanguageCode"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_translation.languagecode", "语言代码", "Entity", "TaktEcnTxtTranslation.LanguageCode"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_translation.languagecode", "語言代碼", "Entity", "TaktEcnTxtTranslation.LanguageCode"),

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

        new("en-US", "entity.field.takt_wpf_ecntxt_user.deletedat", "Delete time", "Entity", "TaktEcnTxtUser.DeletedAt"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_user.deletedat", "削除日時", "Entity", "TaktEcnTxtUser.DeletedAt"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_user.deletedat", "删除时间", "Entity", "TaktEcnTxtUser.DeletedAt"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_user.deletedat", "刪除時間", "Entity", "TaktEcnTxtUser.DeletedAt"),

        new("en-US", "entity.field.takt_wpf_ecntxt_user.deletedby", "Deleted by", "Entity", "TaktEcnTxtUser.DeletedBy"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_user.deletedby", "削除者", "Entity", "TaktEcnTxtUser.DeletedBy"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_user.deletedby", "删除人", "Entity", "TaktEcnTxtUser.DeletedBy"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_user.deletedby", "刪除人", "Entity", "TaktEcnTxtUser.DeletedBy"),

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

        new("en-US", "entity.field.takt_wpf_ecntxt_userrole.deletedat", "Delete time", "Entity", "TaktEcnTxtUserRole.DeletedAt"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_userrole.deletedat", "削除日時", "Entity", "TaktEcnTxtUserRole.DeletedAt"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_userrole.deletedat", "删除时间", "Entity", "TaktEcnTxtUserRole.DeletedAt"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_userrole.deletedat", "刪除時間", "Entity", "TaktEcnTxtUserRole.DeletedAt"),

        new("en-US", "entity.field.takt_wpf_ecntxt_userrole.deletedby", "Deleted by", "Entity", "TaktEcnTxtUserRole.DeletedBy"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_userrole.deletedby", "削除者", "Entity", "TaktEcnTxtUserRole.DeletedBy"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_userrole.deletedby", "删除人", "Entity", "TaktEcnTxtUserRole.DeletedBy"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_userrole.deletedby", "刪除人", "Entity", "TaktEcnTxtUserRole.DeletedBy"),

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

        new("en-US", "entity.field.takt_wpf_ecntxt_userrole.username", "User code", "Entity", "TaktEcnTxtUserRole.UserName"),
        new("ja-JP", "entity.field.takt_wpf_ecntxt_userrole.username", "ユーザーコード", "Entity", "TaktEcnTxtUserRole.UserName"),
        new("zh-CN", "entity.field.takt_wpf_ecntxt_userrole.username", "用户编码", "Entity", "TaktEcnTxtUserRole.UserName"),
        new("zh-HK", "entity.field.takt_wpf_ecntxt_userrole.username", "用戶編碼", "Entity", "TaktEcnTxtUserRole.UserName"),

        new("en-US", "entity.menu.ecntxt_home", "Home", "Menu", "菜单名称"),
        new("ja-JP", "entity.menu.ecntxt_home", "ホーム", "Menu", "菜单名称"),
        new("zh-CN", "entity.menu.ecntxt_home", "主页", "Menu", "菜单名称"),
        new("zh-HK", "entity.menu.ecntxt_home", "主頁", "Menu", "菜单名称"),

        new("en-US", "entity.dir.ecntxt_settings", "Settings", "Menu", "菜单名称"),
        new("ja-JP", "entity.dir.ecntxt_settings", "設定", "Menu", "菜单名称"),
        new("zh-CN", "entity.dir.ecntxt_settings", "系统设置", "Menu", "菜单名称"),
        new("zh-HK", "entity.dir.ecntxt_settings", "系統設定", "Menu", "菜单名称"),

        new("en-US", "entity.menu.ecntxt_dirs", "Directory", "Menu", "菜单名称"),
        new("ja-JP", "entity.menu.ecntxt_dirs", "フォルダ", "Menu", "菜单名称"),
        new("zh-CN", "entity.menu.ecntxt_dirs", "工作目录", "Menu", "菜单名称"),
        new("zh-HK", "entity.menu.ecntxt_dirs", "工作目錄", "Menu", "菜单名称"),

        new("en-US", "entity.btn.ecntxt_dirs_switch", "Switch working directory", "Menu", "菜单名称"),
        new("ja-JP", "entity.btn.ecntxt_dirs_switch", "作業ディレクトリを切り替える", "Menu", "菜单名称"),
        new("zh-CN", "entity.btn.ecntxt_dirs_switch", "切换工作目录", "Menu", "菜单名称"),
        new("zh-HK", "entity.btn.ecntxt_dirs_switch", "切換工作目錄", "Menu", "菜单名称"),

        new("en-US", "entity.menu.ecntxt_params", "Configs", "Menu", "菜单名称"),
        new("ja-JP", "entity.menu.ecntxt_params", "構成", "Menu", "菜单名称"),
        new("zh-CN", "entity.menu.ecntxt_params", "系统参数", "Menu", "菜单名称"),
        new("zh-HK", "entity.menu.ecntxt_params", "系統參數", "Menu", "菜单名称"),

        new("en-US", "entity.btn.ecntxt_params_test", "Test database connection", "Menu", "菜单名称"),
        new("ja-JP", "entity.btn.ecntxt_params_test", "データベース接続のテスト", "Menu", "菜单名称"),
        new("zh-CN", "entity.btn.ecntxt_params_test", "测试数据库连接", "Menu", "菜单名称"),
        new("zh-HK", "entity.btn.ecntxt_params_test", "測試資料庫連線", "Menu", "菜单名称"),

        new("en-US", "entity.menu.ecntxt_passwords", "Password management", "Menu", "菜单名称"),
        new("ja-JP", "entity.menu.ecntxt_passwords", "パスワード管理", "Menu", "菜单名称"),
        new("zh-CN", "entity.menu.ecntxt_passwords", "密码管理", "Menu", "菜单名称"),
        new("zh-HK", "entity.menu.ecntxt_passwords", "密碼管理", "Menu", "菜单名称"),

        new("en-US", "entity.btn.ecntxt_passwords_database", "Update database password", "Menu", "菜单名称"),
        new("ja-JP", "entity.btn.ecntxt_passwords_database", "データベースパスワードを更新", "Menu", "菜单名称"),
        new("zh-CN", "entity.btn.ecntxt_passwords_database", "更新数据库密码", "Menu", "菜单名称"),
        new("zh-HK", "entity.btn.ecntxt_passwords_database", "更新資料庫密碼", "Menu", "菜单名称"),

        new("en-US", "entity.menu.ecntxt_import", "TXT import", "Menu", "菜单名称"),
        new("ja-JP", "entity.menu.ecntxt_import", "TXTインポート", "Menu", "菜单名称"),
        new("zh-CN", "entity.menu.ecntxt_import", "TXT导入", "Menu", "菜单名称"),
        new("zh-HK", "entity.menu.ecntxt_import", "TXT匯入", "Menu", "菜单名称"),

        new("en-US", "entity.btn.ecntxt_import_browse", "Browse the import directory", "Menu", "菜单名称"),
        new("ja-JP", "entity.btn.ecntxt_import_browse", "インポートディレクトリを参照", "Menu", "菜单名称"),
        new("zh-CN", "entity.btn.ecntxt_import_browse", "浏览导入目录", "Menu", "菜单名称"),
        new("zh-HK", "entity.btn.ecntxt_import_browse", "瀏覽匯入目錄", "Menu", "菜单名称"),

        new("en-US", "entity.btn.ecntxt_import_preview", "Read and preview", "Menu", "菜单名称"),
        new("ja-JP", "entity.btn.ecntxt_import_preview", "読んでプレビューする", "Menu", "菜单名称"),
        new("zh-CN", "entity.btn.ecntxt_import_preview", "读取并预览", "Menu", "菜单名称"),
        new("zh-HK", "entity.btn.ecntxt_import_preview", "讀取並預覽", "Menu", "菜单名称"),

        new("en-US", "entity.btn.ecntxt_import_import", "Import database", "Menu", "菜单名称"),
        new("ja-JP", "entity.btn.ecntxt_import_import", "インポートデータベース", "Menu", "菜单名称"),
        new("zh-CN", "entity.btn.ecntxt_import_import", "导入数据库", "Menu", "菜单名称"),
        new("zh-HK", "entity.btn.ecntxt_import_import", "匯入資料庫", "Menu", "菜单名称"),

        new("en-US", "entity.btn.ecntxt_import_sync", "Sync engineering change database", "Menu", "菜单名称"),
        new("ja-JP", "entity.btn.ecntxt_import_sync", "設計変更データベースに同期", "Menu", "菜单名称"),
        new("zh-CN", "entity.btn.ecntxt_import_sync", "同步到设变数据库", "Menu", "菜单名称"),
        new("zh-HK", "entity.btn.ecntxt_import_sync", "同步到設變資料庫", "Menu", "菜单名称"),

        new("en-US", "entity.btn.ecntxt_import_downloadpreview", "Preview download", "Menu", "菜单名称"),
        new("ja-JP", "entity.btn.ecntxt_import_downloadpreview", "プレビューのダウンロード", "Menu", "菜单名称"),
        new("zh-CN", "entity.btn.ecntxt_import_downloadpreview", "预览下载", "Menu", "菜单名称"),
        new("zh-HK", "entity.btn.ecntxt_import_downloadpreview", "預覽下載", "Menu", "菜单名称"),

        new("en-US", "entity.btn.ecntxt_import_downloadexclusions", "Download exclusion list", "Menu", "菜单名称"),
        new("ja-JP", "entity.btn.ecntxt_import_downloadexclusions", "除外リストをダウンロード", "Menu", "菜单名称"),
        new("zh-CN", "entity.btn.ecntxt_import_downloadexclusions", "下载排除清单", "Menu", "菜单名称"),
        new("zh-HK", "entity.btn.ecntxt_import_downloadexclusions", "下載排除清單", "Menu", "菜单名称"),

        new("en-US", "entity.btn.ecntxt_import_reload", "Refresh import preview", "Menu", "菜单名称"),
        new("ja-JP", "entity.btn.ecntxt_import_reload", "インポートプレビューを更新", "Menu", "菜单名称"),
        new("zh-CN", "entity.btn.ecntxt_import_reload", "刷新导入预览", "Menu", "菜单名称"),
        new("zh-HK", "entity.btn.ecntxt_import_reload", "重新整理匯入預覽", "Menu", "菜单名称"),

        new("en-US", "entity.menu.ecntxt_query", "Engineering change query", "Menu", "菜单名称"),
        new("ja-JP", "entity.menu.ecntxt_query", "設変検索", "Menu", "菜单名称"),
        new("zh-CN", "entity.menu.ecntxt_query", "设变查询", "Menu", "菜单名称"),
        new("zh-HK", "entity.menu.ecntxt_query", "設變查詢", "Menu", "菜单名称"),

        new("en-US", "entity.btn.ecntxt_query_search", "Engineering change query", "Menu", "菜单名称"),
        new("ja-JP", "entity.btn.ecntxt_query_search", "設変検索", "Menu", "菜单名称"),
        new("zh-CN", "entity.btn.ecntxt_query_search", "设变查询", "Menu", "菜单名称"),
        new("zh-HK", "entity.btn.ecntxt_query_search", "設變查詢", "Menu", "菜单名称"),

        new("en-US", "entity.btn.ecntxt_query_reset", "Reset engineering change query", "Menu", "菜单名称"),
        new("ja-JP", "entity.btn.ecntxt_query_reset", "設変検索をリセット", "Menu", "菜单名称"),
        new("zh-CN", "entity.btn.ecntxt_query_reset", "设变查询重置", "Menu", "菜单名称"),
        new("zh-HK", "entity.btn.ecntxt_query_reset", "設變查詢重設", "Menu", "菜单名称"),

        new("en-US", "entity.btn.ecntxt_query_reload", "Refresh engineering change query", "Menu", "菜单名称"),
        new("ja-JP", "entity.btn.ecntxt_query_reload", "設変検索を更新", "Menu", "菜单名称"),
        new("zh-CN", "entity.btn.ecntxt_query_reload", "设变查询刷新", "Menu", "菜单名称"),
        new("zh-HK", "entity.btn.ecntxt_query_reload", "設變查詢重新整理", "Menu", "菜单名称"),

        new("en-US", "entity.btn.ecntxt_query_lines", "View sub-display details", "Menu", "菜单名称"),
        new("ja-JP", "entity.btn.ecntxt_query_lines", "サブディスプレイの詳細を表示する", "Menu", "菜单名称"),
        new("zh-CN", "entity.btn.ecntxt_query_lines", "查看子表明细", "Menu", "菜单名称"),
        new("zh-HK", "entity.btn.ecntxt_query_lines", "查看子表明細", "Menu", "菜单名称"),

        new("en-US", "entity.dir.ecntxt_perm", "Identity", "Menu", "菜单名称"),
        new("ja-JP", "entity.dir.ecntxt_perm", "ユーザー認証", "Menu", "菜单名称"),
        new("zh-CN", "entity.dir.ecntxt_perm", "身份认证", "Menu", "菜单名称"),
        new("zh-HK", "entity.dir.ecntxt_perm", "身份認證", "Menu", "菜单名称"),

        new("en-US", "entity.menu.ecntxt_user", "System user", "Menu", "菜单名称"),
        new("ja-JP", "entity.menu.ecntxt_user", "システムユーザー", "Menu", "菜单名称"),
        new("zh-CN", "entity.menu.ecntxt_user", "系统用户", "Menu", "菜单名称"),
        new("zh-HK", "entity.menu.ecntxt_user", "系統用戶", "Menu", "菜单名称"),
        new("en-US", "entity.btn.ecntxt_user_query", "Query system user", "Menu", "菜单名称"),
        new("ja-JP", "entity.btn.ecntxt_user_query", "システムユーザーを検索", "Menu", "菜单名称"),
        new("zh-CN", "entity.btn.ecntxt_user_query", "系统用户查询", "Menu", "菜单名称"),
        new("zh-HK", "entity.btn.ecntxt_user_query", "系統用戶查詢", "Menu", "菜单名称"),
        new("en-US", "entity.btn.ecntxt_user_reset", "Reset system user", "Menu", "菜单名称"),
        new("ja-JP", "entity.btn.ecntxt_user_reset", "システムユーザーをリセット", "Menu", "菜单名称"),
        new("zh-CN", "entity.btn.ecntxt_user_reset", "系统用户重置", "Menu", "菜单名称"),
        new("zh-HK", "entity.btn.ecntxt_user_reset", "系統用戶重設", "Menu", "菜单名称"),
        new("en-US", "entity.btn.ecntxt_user_reload", "Refresh system user", "Menu", "菜单名称"),
        new("ja-JP", "entity.btn.ecntxt_user_reload", "システムユーザーを更新", "Menu", "菜单名称"),
        new("zh-CN", "entity.btn.ecntxt_user_reload", "系统用户刷新", "Menu", "菜单名称"),
        new("zh-HK", "entity.btn.ecntxt_user_reload", "系統用戶重新整理", "Menu", "菜单名称"),
        new("en-US", "entity.btn.ecntxt_user_create", "Add system user", "Menu", "菜单名称"),
        new("ja-JP", "entity.btn.ecntxt_user_create", "システムユーザーを追加", "Menu", "菜单名称"),
        new("zh-CN", "entity.btn.ecntxt_user_create", "系统用户新增", "Menu", "菜单名称"),
        new("zh-HK", "entity.btn.ecntxt_user_create", "系統用戶新增", "Menu", "菜单名称"),
        new("en-US", "entity.btn.ecntxt_user_update", "Update system user", "Menu", "菜单名称"),
        new("ja-JP", "entity.btn.ecntxt_user_update", "システムユーザーを更新", "Menu", "菜单名称"),
        new("zh-CN", "entity.btn.ecntxt_user_update", "系统用户更新", "Menu", "菜单名称"),
        new("zh-HK", "entity.btn.ecntxt_user_update", "系統用戶更新", "Menu", "菜单名称"),
        new("en-US", "entity.btn.ecntxt_user_delete", "Delete system user", "Menu", "菜单名称"),
        new("ja-JP", "entity.btn.ecntxt_user_delete", "システムユーザーを削除", "Menu", "菜单名称"),
        new("zh-CN", "entity.btn.ecntxt_user_delete", "系统用户删除", "Menu", "菜单名称"),
        new("zh-HK", "entity.btn.ecntxt_user_delete", "系統用戶刪除", "Menu", "菜单名称"),
        new("en-US", "entity.btn.ecntxt_user_import", "Import system user", "Menu", "菜单名称"),
        new("ja-JP", "entity.btn.ecntxt_user_import", "システムユーザーをインポート", "Menu", "菜单名称"),
        new("zh-CN", "entity.btn.ecntxt_user_import", "系统用户导入", "Menu", "菜单名称"),
        new("zh-HK", "entity.btn.ecntxt_user_import", "系統用戶匯入", "Menu", "菜单名称"),
        new("en-US", "entity.btn.ecntxt_user_export", "Export system user", "Menu", "菜单名称"),
        new("ja-JP", "entity.btn.ecntxt_user_export", "システムユーザーをエクスポート", "Menu", "菜单名称"),
        new("zh-CN", "entity.btn.ecntxt_user_export", "系统用户导出", "Menu", "菜单名称"),
        new("zh-HK", "entity.btn.ecntxt_user_export", "系統用戶匯出", "Menu", "菜单名称"),
        new("en-US", "entity.menu.ecntxt_menu", "System menu", "Menu", "菜单名称"),
        new("ja-JP", "entity.menu.ecntxt_menu", "システムメニュー", "Menu", "菜单名称"),
        new("zh-CN", "entity.menu.ecntxt_menu", "系统菜单", "Menu", "菜单名称"),
        new("zh-HK", "entity.menu.ecntxt_menu", "系統選單", "Menu", "菜单名称"),
        new("en-US", "entity.btn.ecntxt_menu_query", "Query system menu", "Menu", "菜单名称"),
        new("ja-JP", "entity.btn.ecntxt_menu_query", "システムメニューを検索", "Menu", "菜单名称"),
        new("zh-CN", "entity.btn.ecntxt_menu_query", "系统菜单查询", "Menu", "菜单名称"),
        new("zh-HK", "entity.btn.ecntxt_menu_query", "系統選單查詢", "Menu", "菜单名称"),
        new("en-US", "entity.btn.ecntxt_menu_reset", "Reset system menu", "Menu", "菜单名称"),
        new("ja-JP", "entity.btn.ecntxt_menu_reset", "システムメニューをリセット", "Menu", "菜单名称"),
        new("zh-CN", "entity.btn.ecntxt_menu_reset", "系统菜单重置", "Menu", "菜单名称"),
        new("zh-HK", "entity.btn.ecntxt_menu_reset", "系統選單重設", "Menu", "菜单名称"),
        new("en-US", "entity.btn.ecntxt_menu_reload", "Refresh system menu", "Menu", "菜单名称"),
        new("ja-JP", "entity.btn.ecntxt_menu_reload", "システムメニューを更新", "Menu", "菜单名称"),
        new("zh-CN", "entity.btn.ecntxt_menu_reload", "系统菜单刷新", "Menu", "菜单名称"),
        new("zh-HK", "entity.btn.ecntxt_menu_reload", "系統選單重新整理", "Menu", "菜单名称"),
        new("en-US", "entity.btn.ecntxt_menu_create", "Add system menu", "Menu", "菜单名称"),
        new("ja-JP", "entity.btn.ecntxt_menu_create", "システムメニューを追加", "Menu", "菜单名称"),
        new("zh-CN", "entity.btn.ecntxt_menu_create", "系统菜单新增", "Menu", "菜单名称"),
        new("zh-HK", "entity.btn.ecntxt_menu_create", "系統選單新增", "Menu", "菜单名称"),
        new("en-US", "entity.btn.ecntxt_menu_update", "Update system menu", "Menu", "菜单名称"),
        new("ja-JP", "entity.btn.ecntxt_menu_update", "システムメニューを更新", "Menu", "菜单名称"),
        new("zh-CN", "entity.btn.ecntxt_menu_update", "系统菜单更新", "Menu", "菜单名称"),
        new("zh-HK", "entity.btn.ecntxt_menu_update", "系統選單更新", "Menu", "菜单名称"),
        new("en-US", "entity.btn.ecntxt_menu_delete", "Delete system menu", "Menu", "菜单名称"),
        new("ja-JP", "entity.btn.ecntxt_menu_delete", "システムメニューを削除", "Menu", "菜单名称"),
        new("zh-CN", "entity.btn.ecntxt_menu_delete", "系统菜单删除", "Menu", "菜单名称"),
        new("zh-HK", "entity.btn.ecntxt_menu_delete", "系統選單刪除", "Menu", "菜单名称"),
        new("en-US", "entity.btn.ecntxt_menu_import", "Import system menu", "Menu", "菜单名称"),
        new("ja-JP", "entity.btn.ecntxt_menu_import", "システムメニューをインポート", "Menu", "菜单名称"),
        new("zh-CN", "entity.btn.ecntxt_menu_import", "系统菜单导入", "Menu", "菜单名称"),
        new("zh-HK", "entity.btn.ecntxt_menu_import", "系統選單匯入", "Menu", "菜单名称"),
        new("en-US", "entity.btn.ecntxt_menu_export", "Export system menu", "Menu", "菜单名称"),
        new("ja-JP", "entity.btn.ecntxt_menu_export", "システムメニューをエクスポート", "Menu", "菜单名称"),
        new("zh-CN", "entity.btn.ecntxt_menu_export", "系统菜单导出", "Menu", "菜单名称"),
        new("zh-HK", "entity.btn.ecntxt_menu_export", "系統選單匯出", "Menu", "菜单名称"),
        new("en-US", "entity.menu.ecntxt_role", "System role", "Menu", "菜单名称"),
        new("ja-JP", "entity.menu.ecntxt_role", "システムロール", "Menu", "菜单名称"),
        new("zh-CN", "entity.menu.ecntxt_role", "系统角色", "Menu", "菜单名称"),
        new("zh-HK", "entity.menu.ecntxt_role", "系統角色", "Menu", "菜单名称"),
        new("en-US", "entity.btn.ecntxt_role_query", "Query system role", "Menu", "菜单名称"),
        new("ja-JP", "entity.btn.ecntxt_role_query", "システムロールを検索", "Menu", "菜单名称"),
        new("zh-CN", "entity.btn.ecntxt_role_query", "系统角色查询", "Menu", "菜单名称"),
        new("zh-HK", "entity.btn.ecntxt_role_query", "系統角色查詢", "Menu", "菜单名称"),
        new("en-US", "entity.btn.ecntxt_role_reset", "Reset system role", "Menu", "菜单名称"),
        new("ja-JP", "entity.btn.ecntxt_role_reset", "システムロールをリセット", "Menu", "菜单名称"),
        new("zh-CN", "entity.btn.ecntxt_role_reset", "系统角色重置", "Menu", "菜单名称"),
        new("zh-HK", "entity.btn.ecntxt_role_reset", "系統角色重設", "Menu", "菜单名称"),
        new("en-US", "entity.btn.ecntxt_role_reload", "Refresh system role", "Menu", "菜单名称"),
        new("ja-JP", "entity.btn.ecntxt_role_reload", "システムロールを更新", "Menu", "菜单名称"),
        new("zh-CN", "entity.btn.ecntxt_role_reload", "系统角色刷新", "Menu", "菜单名称"),
        new("zh-HK", "entity.btn.ecntxt_role_reload", "系統角色重新整理", "Menu", "菜单名称"),
        new("en-US", "entity.btn.ecntxt_role_create", "Add system role", "Menu", "菜单名称"),
        new("ja-JP", "entity.btn.ecntxt_role_create", "システムロールを追加", "Menu", "菜单名称"),
        new("zh-CN", "entity.btn.ecntxt_role_create", "系统角色新增", "Menu", "菜单名称"),
        new("zh-HK", "entity.btn.ecntxt_role_create", "系統角色新增", "Menu", "菜单名称"),
        new("en-US", "entity.btn.ecntxt_role_update", "Update system role", "Menu", "菜单名称"),
        new("ja-JP", "entity.btn.ecntxt_role_update", "システムロールを更新", "Menu", "菜单名称"),
        new("zh-CN", "entity.btn.ecntxt_role_update", "系统角色更新", "Menu", "菜单名称"),
        new("zh-HK", "entity.btn.ecntxt_role_update", "系統角色更新", "Menu", "菜单名称"),
        new("en-US", "entity.btn.ecntxt_role_delete", "Delete system role", "Menu", "菜单名称"),
        new("ja-JP", "entity.btn.ecntxt_role_delete", "システムロールを削除", "Menu", "菜单名称"),
        new("zh-CN", "entity.btn.ecntxt_role_delete", "系统角色删除", "Menu", "菜单名称"),
        new("zh-HK", "entity.btn.ecntxt_role_delete", "系統角色刪除", "Menu", "菜单名称"),
        new("en-US", "entity.btn.ecntxt_role_import", "Import system role", "Menu", "菜单名称"),
        new("ja-JP", "entity.btn.ecntxt_role_import", "システムロールをインポート", "Menu", "菜单名称"),
        new("zh-CN", "entity.btn.ecntxt_role_import", "系统角色导入", "Menu", "菜单名称"),
        new("zh-HK", "entity.btn.ecntxt_role_import", "系統角色匯入", "Menu", "菜单名称"),
        new("en-US", "entity.btn.ecntxt_role_export", "Export system role", "Menu", "菜单名称"),
        new("ja-JP", "entity.btn.ecntxt_role_export", "システムロールをエクスポート", "Menu", "菜单名称"),
        new("zh-CN", "entity.btn.ecntxt_role_export", "系统角色导出", "Menu", "菜单名称"),
        new("zh-HK", "entity.btn.ecntxt_role_export", "系統角色匯出", "Menu", "菜单名称"),
        new("en-US", "entity.menu.ecntxt_userrole", "User role", "Menu", "菜单名称"),
        new("ja-JP", "entity.menu.ecntxt_userrole", "ユーザーロール", "Menu", "菜单名称"),
        new("zh-CN", "entity.menu.ecntxt_userrole", "用户角色", "Menu", "菜单名称"),
        new("zh-HK", "entity.menu.ecntxt_userrole", "用戶角色", "Menu", "菜单名称"),
        new("en-US", "entity.btn.ecntxt_userrole_query", "Query user role", "Menu", "菜单名称"),
        new("ja-JP", "entity.btn.ecntxt_userrole_query", "ユーザーロールを検索", "Menu", "菜单名称"),
        new("zh-CN", "entity.btn.ecntxt_userrole_query", "用户角色查询", "Menu", "菜单名称"),
        new("zh-HK", "entity.btn.ecntxt_userrole_query", "用戶角色查詢", "Menu", "菜单名称"),
        new("en-US", "entity.btn.ecntxt_userrole_reset", "Reset user role", "Menu", "菜单名称"),
        new("ja-JP", "entity.btn.ecntxt_userrole_reset", "ユーザーロールをリセット", "Menu", "菜单名称"),
        new("zh-CN", "entity.btn.ecntxt_userrole_reset", "用户角色重置", "Menu", "菜单名称"),
        new("zh-HK", "entity.btn.ecntxt_userrole_reset", "用戶角色重設", "Menu", "菜单名称"),
        new("en-US", "entity.btn.ecntxt_userrole_reload", "Refresh user role", "Menu", "菜单名称"),
        new("ja-JP", "entity.btn.ecntxt_userrole_reload", "ユーザーロールを更新", "Menu", "菜单名称"),
        new("zh-CN", "entity.btn.ecntxt_userrole_reload", "用户角色刷新", "Menu", "菜单名称"),
        new("zh-HK", "entity.btn.ecntxt_userrole_reload", "用戶角色重新整理", "Menu", "菜单名称"),
        new("en-US", "entity.btn.ecntxt_userrole_create", "Add user role", "Menu", "菜单名称"),
        new("ja-JP", "entity.btn.ecntxt_userrole_create", "ユーザーロールを追加", "Menu", "菜单名称"),
        new("zh-CN", "entity.btn.ecntxt_userrole_create", "用户角色新增", "Menu", "菜单名称"),
        new("zh-HK", "entity.btn.ecntxt_userrole_create", "用戶角色新增", "Menu", "菜单名称"),
        new("en-US", "entity.btn.ecntxt_userrole_update", "Update user role", "Menu", "菜单名称"),
        new("ja-JP", "entity.btn.ecntxt_userrole_update", "ユーザーロールを更新", "Menu", "菜单名称"),
        new("zh-CN", "entity.btn.ecntxt_userrole_update", "用户角色更新", "Menu", "菜单名称"),
        new("zh-HK", "entity.btn.ecntxt_userrole_update", "用戶角色更新", "Menu", "菜单名称"),
        new("en-US", "entity.btn.ecntxt_userrole_delete", "Delete user role", "Menu", "菜单名称"),
        new("ja-JP", "entity.btn.ecntxt_userrole_delete", "ユーザーロールを削除", "Menu", "菜单名称"),
        new("zh-CN", "entity.btn.ecntxt_userrole_delete", "用户角色删除", "Menu", "菜单名称"),
        new("zh-HK", "entity.btn.ecntxt_userrole_delete", "用戶角色刪除", "Menu", "菜单名称"),
        new("en-US", "entity.btn.ecntxt_userrole_import", "Import user role", "Menu", "菜单名称"),
        new("ja-JP", "entity.btn.ecntxt_userrole_import", "ユーザーロールをインポート", "Menu", "菜单名称"),
        new("zh-CN", "entity.btn.ecntxt_userrole_import", "用户角色导入", "Menu", "菜单名称"),
        new("zh-HK", "entity.btn.ecntxt_userrole_import", "用戶角色匯入", "Menu", "菜单名称"),
        new("en-US", "entity.btn.ecntxt_userrole_export", "Export user role", "Menu", "菜单名称"),
        new("ja-JP", "entity.btn.ecntxt_userrole_export", "ユーザーロールをエクスポート", "Menu", "菜单名称"),
        new("zh-CN", "entity.btn.ecntxt_userrole_export", "用户角色导出", "Menu", "菜单名称"),
        new("zh-HK", "entity.btn.ecntxt_userrole_export", "用戶角色匯出", "Menu", "菜单名称"),
        new("en-US", "entity.btn.ecntxt_userrole_assign", "Assign user roles", "Menu", "菜单名称"),
        new("ja-JP", "entity.btn.ecntxt_userrole_assign", "ユーザーロールを割り当て", "Menu", "菜单名称"),
        new("zh-CN", "entity.btn.ecntxt_userrole_assign", "用户角色分配", "Menu", "菜单名称"),
        new("zh-HK", "entity.btn.ecntxt_userrole_assign", "用戶角色分配", "Menu", "菜单名称"),
        new("en-US", "entity.menu.ecntxt_rolemenu", "Role menu", "Menu", "菜单名称"),
        new("ja-JP", "entity.menu.ecntxt_rolemenu", "ロールメニュー", "Menu", "菜单名称"),
        new("zh-CN", "entity.menu.ecntxt_rolemenu", "角色菜单", "Menu", "菜单名称"),
        new("zh-HK", "entity.menu.ecntxt_rolemenu", "角色選單", "Menu", "菜单名称"),
        new("en-US", "entity.btn.ecntxt_rolemenu_query", "Query role menu", "Menu", "菜单名称"),
        new("ja-JP", "entity.btn.ecntxt_rolemenu_query", "ロールメニューを検索", "Menu", "菜单名称"),
        new("zh-CN", "entity.btn.ecntxt_rolemenu_query", "角色菜单查询", "Menu", "菜单名称"),
        new("zh-HK", "entity.btn.ecntxt_rolemenu_query", "角色選單查詢", "Menu", "菜单名称"),
        new("en-US", "entity.btn.ecntxt_rolemenu_reset", "Reset role menu", "Menu", "菜单名称"),
        new("ja-JP", "entity.btn.ecntxt_rolemenu_reset", "ロールメニューをリセット", "Menu", "菜单名称"),
        new("zh-CN", "entity.btn.ecntxt_rolemenu_reset", "角色菜单重置", "Menu", "菜单名称"),
        new("zh-HK", "entity.btn.ecntxt_rolemenu_reset", "角色選單重設", "Menu", "菜单名称"),
        new("en-US", "entity.btn.ecntxt_rolemenu_reload", "Refresh role menu", "Menu", "菜单名称"),
        new("ja-JP", "entity.btn.ecntxt_rolemenu_reload", "ロールメニューを更新", "Menu", "菜单名称"),
        new("zh-CN", "entity.btn.ecntxt_rolemenu_reload", "角色菜单刷新", "Menu", "菜单名称"),
        new("zh-HK", "entity.btn.ecntxt_rolemenu_reload", "角色選單重新整理", "Menu", "菜单名称"),
        new("en-US", "entity.btn.ecntxt_rolemenu_create", "Add role menu", "Menu", "菜单名称"),
        new("ja-JP", "entity.btn.ecntxt_rolemenu_create", "ロールメニューを追加", "Menu", "菜单名称"),
        new("zh-CN", "entity.btn.ecntxt_rolemenu_create", "角色菜单新增", "Menu", "菜单名称"),
        new("zh-HK", "entity.btn.ecntxt_rolemenu_create", "角色選單新增", "Menu", "菜单名称"),
        new("en-US", "entity.btn.ecntxt_rolemenu_update", "Update role menu", "Menu", "菜单名称"),
        new("ja-JP", "entity.btn.ecntxt_rolemenu_update", "ロールメニューを更新", "Menu", "菜单名称"),
        new("zh-CN", "entity.btn.ecntxt_rolemenu_update", "角色菜单更新", "Menu", "菜单名称"),
        new("zh-HK", "entity.btn.ecntxt_rolemenu_update", "角色選單更新", "Menu", "菜单名称"),
        new("en-US", "entity.btn.ecntxt_rolemenu_delete", "Delete role menu", "Menu", "菜单名称"),
        new("ja-JP", "entity.btn.ecntxt_rolemenu_delete", "ロールメニューを削除", "Menu", "菜单名称"),
        new("zh-CN", "entity.btn.ecntxt_rolemenu_delete", "角色菜单删除", "Menu", "菜单名称"),
        new("zh-HK", "entity.btn.ecntxt_rolemenu_delete", "角色選單刪除", "Menu", "菜单名称"),
        new("en-US", "entity.btn.ecntxt_rolemenu_import", "Import role menu", "Menu", "菜单名称"),
        new("ja-JP", "entity.btn.ecntxt_rolemenu_import", "ロールメニューをインポート", "Menu", "菜单名称"),
        new("zh-CN", "entity.btn.ecntxt_rolemenu_import", "角色菜单导入", "Menu", "菜单名称"),
        new("zh-HK", "entity.btn.ecntxt_rolemenu_import", "角色選單匯入", "Menu", "菜单名称"),
        new("en-US", "entity.btn.ecntxt_rolemenu_export", "Export role menu", "Menu", "菜单名称"),
        new("ja-JP", "entity.btn.ecntxt_rolemenu_export", "ロールメニューをエクスポート", "Menu", "菜单名称"),
        new("zh-CN", "entity.btn.ecntxt_rolemenu_export", "角色菜单导出", "Menu", "菜单名称"),
        new("zh-HK", "entity.btn.ecntxt_rolemenu_export", "角色選單匯出", "Menu", "菜单名称"),
        new("en-US", "entity.btn.ecntxt_rolemenu_grant", "Grant role menus", "Menu", "菜单名称"),
        new("ja-JP", "entity.btn.ecntxt_rolemenu_grant", "ロールメニューを付与", "Menu", "菜单名称"),
        new("zh-CN", "entity.btn.ecntxt_rolemenu_grant", "角色菜单授权", "Menu", "菜单名称"),
        new("zh-HK", "entity.btn.ecntxt_rolemenu_grant", "角色選單授權", "Menu", "菜单名称"),

        new("en-US", "entity.dir.ecntxt_locale", "Localization", "Menu", "菜单名称"),
        new("ja-JP", "entity.dir.ecntxt_locale", "ローカライズ", "Menu", "菜单名称"),
        new("zh-CN", "entity.dir.ecntxt_locale", "本地化", "Menu", "菜单名称"),
        new("zh-HK", "entity.dir.ecntxt_locale", "本地化", "Menu", "菜单名称"),

        new("en-US", "entity.menu.ecntxt_language", "Localization language", "Menu", "菜单名称"),
        new("ja-JP", "entity.menu.ecntxt_language", "ローカライズ言語", "Menu", "菜单名称"),
        new("zh-CN", "entity.menu.ecntxt_language", "本地化语言", "Menu", "菜单名称"),
        new("zh-HK", "entity.menu.ecntxt_language", "本地化語言", "Menu", "菜单名称"),

        new("en-US", "entity.btn.ecntxt_language_reload", "Refresh localization language", "Menu", "菜单名称"),
        new("ja-JP", "entity.btn.ecntxt_language_reload", "ローカライズ言語を更新", "Menu", "菜单名称"),
        new("zh-CN", "entity.btn.ecntxt_language_reload", "本地化语言刷新", "Menu", "菜单名称"),
        new("zh-HK", "entity.btn.ecntxt_language_reload", "本地化語言重新整理", "Menu", "菜单名称"),

        new("en-US", "entity.btn.ecntxt_language_query", "Query localization language", "Menu", "菜单名称"),
        new("ja-JP", "entity.btn.ecntxt_language_query", "ローカライズ言語を検索", "Menu", "菜单名称"),
        new("zh-CN", "entity.btn.ecntxt_language_query", "本地化语言查询", "Menu", "菜单名称"),
        new("zh-HK", "entity.btn.ecntxt_language_query", "本地化語言查詢", "Menu", "菜单名称"),

        new("en-US", "entity.btn.ecntxt_language_reset", "Reset localization language", "Menu", "菜单名称"),
        new("ja-JP", "entity.btn.ecntxt_language_reset", "ローカライズ言語をリセット", "Menu", "菜单名称"),
        new("zh-CN", "entity.btn.ecntxt_language_reset", "本地化语言重置", "Menu", "菜单名称"),
        new("zh-HK", "entity.btn.ecntxt_language_reset", "本地化語言重設", "Menu", "菜单名称"),

        new("en-US", "entity.btn.ecntxt_language_create", "Add localization language", "Menu", "菜单名称"),
        new("ja-JP", "entity.btn.ecntxt_language_create", "ローカライズ言語を追加", "Menu", "菜单名称"),
        new("zh-CN", "entity.btn.ecntxt_language_create", "本地化语言新增", "Menu", "菜单名称"),
        new("zh-HK", "entity.btn.ecntxt_language_create", "本地化語言新增", "Menu", "菜单名称"),

        new("en-US", "entity.btn.ecntxt_language_update", "Update localization language", "Menu", "菜单名称"),
        new("ja-JP", "entity.btn.ecntxt_language_update", "ローカライズ言語を更新", "Menu", "菜单名称"),
        new("zh-CN", "entity.btn.ecntxt_language_update", "本地化语言更新", "Menu", "菜单名称"),
        new("zh-HK", "entity.btn.ecntxt_language_update", "本地化語言更新", "Menu", "菜单名称"),

        new("en-US", "entity.btn.ecntxt_language_delete", "Delete localization language", "Menu", "菜单名称"),
        new("ja-JP", "entity.btn.ecntxt_language_delete", "ローカライズ言語を削除", "Menu", "菜单名称"),
        new("zh-CN", "entity.btn.ecntxt_language_delete", "本地化语言删除", "Menu", "菜单名称"),
        new("zh-HK", "entity.btn.ecntxt_language_delete", "本地化語言刪除", "Menu", "菜单名称"),

        new("en-US", "entity.btn.ecntxt_language_import", "Import localization language", "Menu", "菜单名称"),
        new("ja-JP", "entity.btn.ecntxt_language_import", "ローカライズ言語をインポート", "Menu", "菜单名称"),
        new("zh-CN", "entity.btn.ecntxt_language_import", "本地化语言导入", "Menu", "菜单名称"),
        new("zh-HK", "entity.btn.ecntxt_language_import", "本地化語言匯入", "Menu", "菜单名称"),

        new("en-US", "entity.btn.ecntxt_language_export", "Export localization language", "Menu", "菜单名称"),
        new("ja-JP", "entity.btn.ecntxt_language_export", "ローカライズ言語をエクスポート", "Menu", "菜单名称"),
        new("zh-CN", "entity.btn.ecntxt_language_export", "本地化语言导出", "Menu", "菜单名称"),
        new("zh-HK", "entity.btn.ecntxt_language_export", "本地化語言匯出", "Menu", "菜单名称"),

        new("en-US", "entity.menu.ecntxt_translation", "Localization translation", "Menu", "菜单名称"),
        new("ja-JP", "entity.menu.ecntxt_translation", "ローカライズ翻訳", "Menu", "菜单名称"),
        new("zh-CN", "entity.menu.ecntxt_translation", "本地化翻译", "Menu", "菜单名称"),
        new("zh-HK", "entity.menu.ecntxt_translation", "本地化翻譯", "Menu", "菜单名称"),

        new("en-US", "entity.btn.ecntxt_translation_reload", "Refresh localization translation", "Menu", "菜单名称"),
        new("ja-JP", "entity.btn.ecntxt_translation_reload", "ローカライズ翻訳を更新", "Menu", "菜单名称"),
        new("zh-CN", "entity.btn.ecntxt_translation_reload", "本地化翻译刷新", "Menu", "菜单名称"),
        new("zh-HK", "entity.btn.ecntxt_translation_reload", "本地化翻譯重新整理", "Menu", "菜单名称"),

        new("en-US", "entity.btn.ecntxt_translation_query", "Query localization translation", "Menu", "菜单名称"),
        new("ja-JP", "entity.btn.ecntxt_translation_query", "ローカライズ翻訳を検索", "Menu", "菜单名称"),
        new("zh-CN", "entity.btn.ecntxt_translation_query", "本地化翻译查询", "Menu", "菜单名称"),
        new("zh-HK", "entity.btn.ecntxt_translation_query", "本地化翻譯查詢", "Menu", "菜单名称"),

        new("en-US", "entity.btn.ecntxt_translation_reset", "Reset localization translation", "Menu", "菜单名称"),
        new("ja-JP", "entity.btn.ecntxt_translation_reset", "ローカライズ翻訳をリセット", "Menu", "菜单名称"),
        new("zh-CN", "entity.btn.ecntxt_translation_reset", "本地化翻译重置", "Menu", "菜单名称"),
        new("zh-HK", "entity.btn.ecntxt_translation_reset", "本地化翻譯重設", "Menu", "菜单名称"),

        new("en-US", "entity.btn.ecntxt_translation_create", "Add localization translation", "Menu", "菜单名称"),
        new("ja-JP", "entity.btn.ecntxt_translation_create", "ローカライズ翻訳を追加", "Menu", "菜单名称"),
        new("zh-CN", "entity.btn.ecntxt_translation_create", "本地化翻译新增", "Menu", "菜单名称"),
        new("zh-HK", "entity.btn.ecntxt_translation_create", "本地化翻譯新增", "Menu", "菜单名称"),

        new("en-US", "entity.btn.ecntxt_translation_update", "Update localization translation", "Menu", "菜单名称"),
        new("ja-JP", "entity.btn.ecntxt_translation_update", "ローカライズ翻訳を更新", "Menu", "菜单名称"),
        new("zh-CN", "entity.btn.ecntxt_translation_update", "本地化翻译更新", "Menu", "菜单名称"),
        new("zh-HK", "entity.btn.ecntxt_translation_update", "本地化翻譯更新", "Menu", "菜单名称"),

        new("en-US", "entity.btn.ecntxt_translation_delete", "Delete localization translation", "Menu", "菜单名称"),
        new("ja-JP", "entity.btn.ecntxt_translation_delete", "ローカライズ翻訳を削除", "Menu", "菜单名称"),
        new("zh-CN", "entity.btn.ecntxt_translation_delete", "本地化翻译删除", "Menu", "菜单名称"),
        new("zh-HK", "entity.btn.ecntxt_translation_delete", "本地化翻譯刪除", "Menu", "菜单名称"),

        new("en-US", "entity.btn.ecntxt_translation_import", "Import localization translation", "Menu", "菜单名称"),
        new("ja-JP", "entity.btn.ecntxt_translation_import", "ローカライズ翻訳をインポート", "Menu", "菜单名称"),
        new("zh-CN", "entity.btn.ecntxt_translation_import", "本地化翻译导入", "Menu", "菜单名称"),
        new("zh-HK", "entity.btn.ecntxt_translation_import", "本地化翻譯匯入", "Menu", "菜单名称"),

        new("en-US", "entity.btn.ecntxt_translation_export", "Export localization translation", "Menu", "菜单名称"),
        new("ja-JP", "entity.btn.ecntxt_translation_export", "ローカライズ翻訳をエクスポート", "Menu", "菜单名称"),
        new("zh-CN", "entity.btn.ecntxt_translation_export", "本地化翻译导出", "Menu", "菜单名称"),
        new("zh-HK", "entity.btn.ecntxt_translation_export", "本地化翻譯匯出", "Menu", "菜单名称"),

        new("en-US", "entity.dir.ecntxt_log", "Logs", "Menu", "菜单名称"),
        new("ja-JP", "entity.dir.ecntxt_log", "ログ", "Menu", "菜单名称"),
        new("zh-CN", "entity.dir.ecntxt_log", "系统日志", "Menu", "菜单名称"),
        new("zh-HK", "entity.dir.ecntxt_log", "系統日誌", "Menu", "菜单名称"),

        new("en-US", "entity.menu.ecntxt_log_oper", "Oper Log", "Menu", "菜单名称"),
        new("ja-JP", "entity.menu.ecntxt_log_oper", "操作履歴", "Menu", "菜单名称"),
        new("zh-CN", "entity.menu.ecntxt_log_oper", "操作日志", "Menu", "菜单名称"),
        new("zh-HK", "entity.menu.ecntxt_log_oper", "操作日誌", "Menu", "菜单名称"),
        new("en-US", "entity.btn.ecntxt_log_oper_query", "Query operation logs", "Menu", "菜单名称"),
        new("ja-JP", "entity.btn.ecntxt_log_oper_query", "操作ログを検索", "Menu", "菜单名称"),
        new("zh-CN", "entity.btn.ecntxt_log_oper_query", "操作日志查询", "Menu", "菜单名称"),
        new("zh-HK", "entity.btn.ecntxt_log_oper_query", "操作日誌查詢", "Menu", "菜单名称"),
        new("en-US", "entity.btn.ecntxt_log_oper_reset", "Reset operation logs", "Menu", "菜单名称"),
        new("ja-JP", "entity.btn.ecntxt_log_oper_reset", "操作ログをリセット", "Menu", "菜单名称"),
        new("zh-CN", "entity.btn.ecntxt_log_oper_reset", "操作日志重置", "Menu", "菜单名称"),
        new("zh-HK", "entity.btn.ecntxt_log_oper_reset", "操作日誌重設", "Menu", "菜单名称"),
        new("en-US", "entity.btn.ecntxt_log_oper_reload", "Refresh operation logs", "Menu", "菜单名称"),
        new("ja-JP", "entity.btn.ecntxt_log_oper_reload", "操作ログを更新", "Menu", "菜单名称"),
        new("zh-CN", "entity.btn.ecntxt_log_oper_reload", "操作日志刷新", "Menu", "菜单名称"),
        new("zh-HK", "entity.btn.ecntxt_log_oper_reload", "操作日誌重新整理", "Menu", "菜单名称"),
        new("en-US", "entity.btn.ecntxt_log_oper_export", "Export operation logs", "Menu", "菜单名称"),
        new("ja-JP", "entity.btn.ecntxt_log_oper_export", "操作ログをエクスポート", "Menu", "菜单名称"),
        new("zh-CN", "entity.btn.ecntxt_log_oper_export", "操作日志导出", "Menu", "菜单名称"),
        new("zh-HK", "entity.btn.ecntxt_log_oper_export", "操作日誌匯出", "Menu", "菜单名称"),
        new("en-US", "entity.menu.ecntxt_log_run", "Runtime Log", "Menu", "菜单名称"),
        new("ja-JP", "entity.menu.ecntxt_log_run", "実行ログ", "Menu", "菜单名称"),
        new("zh-CN", "entity.menu.ecntxt_log_run", "运行日志", "Menu", "菜单名称"),
        new("zh-HK", "entity.menu.ecntxt_log_run", "執行日誌", "Menu", "菜单名称"),
        new("en-US", "entity.btn.ecntxt_log_run_query", "Query runtime logs", "Menu", "菜单名称"),
        new("ja-JP", "entity.btn.ecntxt_log_run_query", "実行ログを検索", "Menu", "菜单名称"),
        new("zh-CN", "entity.btn.ecntxt_log_run_query", "运行日志查询", "Menu", "菜单名称"),
        new("zh-HK", "entity.btn.ecntxt_log_run_query", "運行日誌查詢", "Menu", "菜单名称"),
        new("en-US", "entity.btn.ecntxt_log_run_reset", "Reset runtime logs", "Menu", "菜单名称"),
        new("ja-JP", "entity.btn.ecntxt_log_run_reset", "実行ログをリセット", "Menu", "菜单名称"),
        new("zh-CN", "entity.btn.ecntxt_log_run_reset", "运行日志重置", "Menu", "菜单名称"),
        new("zh-HK", "entity.btn.ecntxt_log_run_reset", "運行日誌重設", "Menu", "菜单名称"),
        new("en-US", "entity.btn.ecntxt_log_run_reload", "Refresh runtime logs", "Menu", "菜单名称"),
        new("ja-JP", "entity.btn.ecntxt_log_run_reload", "実行ログを更新", "Menu", "菜单名称"),
        new("zh-CN", "entity.btn.ecntxt_log_run_reload", "运行日志刷新", "Menu", "菜单名称"),
        new("zh-HK", "entity.btn.ecntxt_log_run_reload", "運行日誌重新整理", "Menu", "菜单名称"),
        new("en-US", "entity.btn.ecntxt_log_run_export", "Export runtime logs", "Menu", "菜单名称"),
        new("ja-JP", "entity.btn.ecntxt_log_run_export", "実行ログをエクスポート", "Menu", "菜单名称"),
        new("zh-CN", "entity.btn.ecntxt_log_run_export", "运行日志导出", "Menu", "菜单名称"),
        new("zh-HK", "entity.btn.ecntxt_log_run_export", "運行日誌匯出", "Menu", "菜单名称"),

        new("en-US", "entity.dir.ecntxt_help", "Help", "Menu", "菜单名称"),
        new("ja-JP", "entity.dir.ecntxt_help", "ヘルプ", "Menu", "菜单名称"),
        new("zh-CN", "entity.dir.ecntxt_help", "系统帮助", "Menu", "菜单名称"),
        new("zh-HK", "entity.dir.ecntxt_help", "系統幫助", "Menu", "菜单名称"),

        new("en-US", "entity.menu.ecntxt_help_doc", "Docs", "Menu", "菜单名称"),
        new("ja-JP", "entity.menu.ecntxt_help_doc", "ドキュメント", "Menu", "菜单名称"),
        new("zh-CN", "entity.menu.ecntxt_help_doc", "文档", "Menu", "菜单名称"),
        new("zh-HK", "entity.menu.ecntxt_help_doc", "文件", "Menu", "菜单名称"),

        new("en-US", "entity.menu.ecntxt_help_license", "License", "Menu", "菜单名称"),
        new("ja-JP", "entity.menu.ecntxt_help_license", "ライセンス", "Menu", "菜单名称"),
        new("zh-CN", "entity.menu.ecntxt_help_license", "许可", "Menu", "菜单名称"),
        new("zh-HK", "entity.menu.ecntxt_help_license", "許可", "Menu", "菜单名称"),

        new("en-US", "entity.menu.ecntxt_help_about", "About ECN data", "Menu", "菜单名称"),
        new("ja-JP", "entity.menu.ecntxt_help_about", "概要", "Menu", "菜单名称"),
        new("zh-CN", "entity.menu.ecntxt_help_about", "关于设变数据", "Menu", "菜单名称"),
        new("zh-HK", "entity.menu.ecntxt_help_about", "關於設變資料", "Menu", "菜单名称"),

        new("en-US", "entity.menu.ecntxt_system", "System Info", "Menu", "菜单名称"),
        new("ja-JP", "entity.menu.ecntxt_system", "システム情報", "Menu", "菜单名称"),
        new("zh-CN", "entity.menu.ecntxt_system", "系统信息", "Menu", "菜单名称"),
        new("zh-HK", "entity.menu.ecntxt_system", "系統資訊", "Menu", "菜单名称"),

        new("en-US", "entity.btn.ecntxt_system_reload", "Refresh system information", "Menu", "菜单名称"),
        new("ja-JP", "entity.btn.ecntxt_system_reload", "システム情報を更新", "Menu", "菜单名称"),
        new("zh-CN", "entity.btn.ecntxt_system_reload", "系统信息刷新", "Menu", "菜单名称"),
        new("zh-HK", "entity.btn.ecntxt_system_reload", "系統資訊重新整理", "Menu", "菜单名称"),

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

        new("en-US", "entity.table.takt_wpf_ecntxt_echeader", "ECN master", "Entity", "TaktSourceEcHeader"),
        new("ja-JP", "entity.table.takt_wpf_ecntxt_echeader", "設計変更マスター", "Entity", "TaktSourceEcHeader"),
        new("zh-CN", "entity.table.takt_wpf_ecntxt_echeader", "设变主表", "Entity", "TaktSourceEcHeader"),
        new("zh-HK", "entity.table.takt_wpf_ecntxt_echeader", "設變主表", "Entity", "TaktSourceEcHeader"),

        new("en-US", "entity.table.takt_wpf_ecntxt_ecline", "Engineering change line table", "Entity", "TaktSourceEcLine"),
        new("ja-JP", "entity.table.takt_wpf_ecntxt_ecline", "設計変更サブテーブル", "Entity", "TaktSourceEcLine"),
        new("zh-CN", "entity.table.takt_wpf_ecntxt_ecline", "设变子表", "Entity", "TaktSourceEcLine"),
        new("zh-HK", "entity.table.takt_wpf_ecntxt_ecline", "設變子表", "Entity", "TaktSourceEcLine"),

        new("en-US", "entity.table.takt_wpf_ecntxt_language", "Language Information Table", "Entity", "TaktEcnTxtLanguage"),
        new("ja-JP", "entity.table.takt_wpf_ecntxt_language", "言語情報表", "Entity", "TaktEcnTxtLanguage"),
        new("zh-CN", "entity.table.takt_wpf_ecntxt_language", "语言信息表", "Entity", "TaktEcnTxtLanguage"),
        new("zh-HK", "entity.table.takt_wpf_ecntxt_language", "語言資訊表", "Entity", "TaktEcnTxtLanguage"),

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

        new("en-US", "entity.table.takt_wpf_ecntxt_rolemenu", "Role menu table", "Entity", "TaktEcnTxtRoleMenu"),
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

        new("en-US", "entity.table.takt_wpf_ecntxt_userrole", "User role table", "Entity", "TaktEcnTxtUserRole"),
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

        new("en-US", "language.name.en_us", "English", "Language", "语言名称"),
        new("ja-JP", "language.name.en_us", "英語", "Language", "语言名称"),
        new("zh-CN", "language.name.en_us", "英语", "Language", "语言名称"),
        new("zh-HK", "language.name.en_us", "英語", "Language", "语言名称"),

        new("en-US", "language.name.ja_jp", "Japanese", "Language", "语言名称"),
        new("ja-JP", "language.name.ja_jp", "日本語", "Language", "语言名称"),
        new("zh-CN", "language.name.ja_jp", "日语", "Language", "语言名称"),
        new("zh-HK", "language.name.ja_jp", "日語", "Language", "语言名称"),

        new("en-US", "language.name.zh_cn", "Simplified Chinese", "Language", "语言名称"),
        new("ja-JP", "language.name.zh_cn", "簡体字中国語", "Language", "语言名称"),
        new("zh-CN", "language.name.zh_cn", "简体中文", "Language", "语言名称"),
        new("zh-HK", "language.name.zh_cn", "簡體中文", "Language", "语言名称"),

        new("en-US", "language.name.zh_hk", "Traditional Chinese", "Language", "语言名称"),
        new("ja-JP", "language.name.zh_hk", "繁体字中国語", "Language", "语言名称"),
        new("zh-CN", "language.name.zh_hk", "繁体中文", "Language", "语言名称"),
        new("zh-HK", "language.name.zh_hk", "繁體中文", "Language", "语言名称"),

        new("en-US", "entity.perm.menu.ecn.home.list", "Menu-Home", "Perm", "菜单名称"),
        new("ja-JP", "entity.perm.menu.ecn.home.list", "メニュー-ホーム", "Perm", "菜单名称"),
        new("zh-CN", "entity.perm.menu.ecn.home.list", "菜单-主页", "Perm", "菜单名称"),
        new("zh-HK", "entity.perm.menu.ecn.home.list", "選單-主頁", "Perm", "菜单名称"),

        new("en-US", "entity.perm.dir.ecn.settings.list", "Menu-Settings", "Perm", "菜单名称"),
        new("ja-JP", "entity.perm.dir.ecn.settings.list", "メニュー-設定", "Perm", "菜单名称"),
        new("zh-CN", "entity.perm.dir.ecn.settings.list", "菜单-系统设置", "Perm", "菜单名称"),
        new("zh-HK", "entity.perm.dir.ecn.settings.list", "選單-系統設定", "Perm", "菜单名称"),

        new("en-US", "entity.perm.menu.ecn.dirs.list", "Directory", "Perm", "菜单名称"),
        new("ja-JP", "entity.perm.menu.ecn.dirs.list", "フォルダ", "Perm", "菜单名称"),
        new("zh-CN", "entity.perm.menu.ecn.dirs.list", "工作目录", "Perm", "菜单名称"),
        new("zh-HK", "entity.perm.menu.ecn.dirs.list", "工作目錄", "Perm", "菜单名称"),

        new("en-US", "entity.perm.btn.ecn.dirs.switch", "Switch working directory", "Perm", "菜单名称"),
        new("ja-JP", "entity.perm.btn.ecn.dirs.switch", "作業ディレクトリを切り替える", "Perm", "菜单名称"),
        new("zh-CN", "entity.perm.btn.ecn.dirs.switch", "切换工作目录", "Perm", "菜单名称"),
        new("zh-HK", "entity.perm.btn.ecn.dirs.switch", "切換工作目錄", "Perm", "菜单名称"),

        new("en-US", "entity.perm.menu.ecn.params.list", "Configs", "Perm", "菜单名称"),
        new("ja-JP", "entity.perm.menu.ecn.params.list", "構成", "Perm", "菜单名称"),
        new("zh-CN", "entity.perm.menu.ecn.params.list", "系统参数", "Perm", "菜单名称"),
        new("zh-HK", "entity.perm.menu.ecn.params.list", "系統參數", "Perm", "菜单名称"),

        new("en-US", "entity.perm.btn.ecn.system.test", "Test database connection", "Perm", "菜单名称"),
        new("ja-JP", "entity.perm.btn.ecn.system.test", "データベース接続のテスト", "Perm", "菜单名称"),
        new("zh-CN", "entity.perm.btn.ecn.system.test", "测试数据库连接", "Perm", "菜单名称"),
        new("zh-HK", "entity.perm.btn.ecn.system.test", "測試資料庫連線", "Perm", "菜单名称"),

        new("en-US", "entity.perm.menu.ecn.import.list", "Menu-TXT import", "Perm", "菜单名称"),
        new("ja-JP", "entity.perm.menu.ecn.import.list", "メニュー-TXTインポート", "Perm", "菜单名称"),
        new("zh-CN", "entity.perm.menu.ecn.import.list", "菜单-TXT导入", "Perm", "菜单名称"),
        new("zh-HK", "entity.perm.menu.ecn.import.list", "選單-TXT匯入", "Perm", "菜单名称"),

        new("en-US", "entity.perm.btn.ecn.import.browse", "Browse the import directory", "Perm", "菜单名称"),
        new("ja-JP", "entity.perm.btn.ecn.import.browse", "インポートディレクトリを参照", "Perm", "菜单名称"),
        new("zh-CN", "entity.perm.btn.ecn.import.browse", "浏览导入目录", "Perm", "菜单名称"),
        new("zh-HK", "entity.perm.btn.ecn.import.browse", "瀏覽匯入目錄", "Perm", "菜单名称"),

        new("en-US", "entity.perm.btn.ecn.import.preview", "Read and preview", "Perm", "菜单名称"),
        new("ja-JP", "entity.perm.btn.ecn.import.preview", "読んでプレビューする", "Perm", "菜单名称"),
        new("zh-CN", "entity.perm.btn.ecn.import.preview", "读取并预览", "Perm", "菜单名称"),
        new("zh-HK", "entity.perm.btn.ecn.import.preview", "讀取並預覽", "Perm", "菜单名称"),

        new("en-US", "entity.perm.btn.ecn.import.import", "Import database", "Perm", "菜单名称"),
        new("ja-JP", "entity.perm.btn.ecn.import.import", "インポートデータベース", "Perm", "菜单名称"),
        new("zh-CN", "entity.perm.btn.ecn.import.import", "导入数据库", "Perm", "菜单名称"),
        new("zh-HK", "entity.perm.btn.ecn.import.import", "匯入資料庫", "Perm", "菜单名称"),

        new("en-US", "entity.perm.btn.ecn.import.sync", "Sync engineering change database", "Perm", "菜单名称"),
        new("ja-JP", "entity.perm.btn.ecn.import.sync", "設計変更データベースに同期", "Perm", "菜单名称"),
        new("zh-CN", "entity.perm.btn.ecn.import.sync", "同步到设变数据库", "Perm", "菜单名称"),
        new("zh-HK", "entity.perm.btn.ecn.import.sync", "同步到設變資料庫", "Perm", "菜单名称"),

        new("en-US", "entity.perm.btn.ecn.import.downloadpreview", "Preview download", "Perm", "菜单名称"),
        new("ja-JP", "entity.perm.btn.ecn.import.downloadpreview", "プレビューのダウンロード", "Perm", "菜单名称"),
        new("zh-CN", "entity.perm.btn.ecn.import.downloadpreview", "预览下载", "Perm", "菜单名称"),
        new("zh-HK", "entity.perm.btn.ecn.import.downloadpreview", "預覽下載", "Perm", "菜单名称"),

        new("en-US", "entity.perm.btn.ecn.import.downloadexclusions", "Download exclusion list", "Perm", "菜单名称"),
        new("ja-JP", "entity.perm.btn.ecn.import.downloadexclusions", "除外リストをダウンロード", "Perm", "菜单名称"),
        new("zh-CN", "entity.perm.btn.ecn.import.downloadexclusions", "下载排除清单", "Perm", "菜单名称"),
        new("zh-HK", "entity.perm.btn.ecn.import.downloadexclusions", "下載排除清單", "Perm", "菜单名称"),

        new("en-US", "entity.perm.btn.ecn.import.reload", "Refresh import preview", "Perm", "菜单名称"),
        new("ja-JP", "entity.perm.btn.ecn.import.reload", "インポートプレビューを更新", "Perm", "菜单名称"),
        new("zh-CN", "entity.perm.btn.ecn.import.reload", "刷新导入预览", "Perm", "菜单名称"),
        new("zh-HK", "entity.perm.btn.ecn.import.reload", "重新整理匯入預覽", "Perm", "菜单名称"),

        new("en-US", "entity.perm.menu.ecn.query.list", "Menu-Engineering change query", "Perm", "菜单名称"),
        new("ja-JP", "entity.perm.menu.ecn.query.list", "設変検索", "Perm", "菜单名称"),
        new("zh-CN", "entity.perm.menu.ecn.query.list", "菜单-设变查询", "Perm", "菜单名称"),
        new("zh-HK", "entity.perm.menu.ecn.query.list", "選單-設變查詢", "Perm", "菜单名称"),

        new("en-US", "entity.perm.btn.ecn.query.search", "Engineering change query", "Perm", "菜单名称"),
        new("ja-JP", "entity.perm.btn.ecn.query.search", "設変検索", "Perm", "菜单名称"),
        new("zh-CN", "entity.perm.btn.ecn.query.search", "设变查询", "Perm", "菜单名称"),
        new("zh-HK", "entity.perm.btn.ecn.query.search", "設變查詢", "Perm", "菜单名称"),

        new("en-US", "entity.perm.btn.ecn.query.reset", "Reset engineering change query", "Perm", "菜单名称"),
        new("ja-JP", "entity.perm.btn.ecn.query.reset", "設変検索をリセット", "Perm", "菜单名称"),
        new("zh-CN", "entity.perm.btn.ecn.query.reset", "设变查询重置", "Perm", "菜单名称"),
        new("zh-HK", "entity.perm.btn.ecn.query.reset", "設變查詢重設", "Perm", "菜单名称"),

        new("en-US", "entity.perm.btn.ecn.query.reload", "Refresh engineering change query", "Perm", "菜单名称"),
        new("ja-JP", "entity.perm.btn.ecn.query.reload", "設変検索を更新", "Perm", "菜单名称"),
        new("zh-CN", "entity.perm.btn.ecn.query.reload", "设变查询刷新", "Perm", "菜单名称"),
        new("zh-HK", "entity.perm.btn.ecn.query.reload", "設變查詢重新整理", "Perm", "菜单名称"),

        new("en-US", "entity.perm.btn.ecn.query.lines", "View sub-display details", "Perm", "菜单名称"),
        new("ja-JP", "entity.perm.btn.ecn.query.lines", "サブディスプレイの詳細を表示する", "Perm", "菜单名称"),
        new("zh-CN", "entity.perm.btn.ecn.query.lines", "查看子表明细", "Perm", "菜单名称"),
        new("zh-HK", "entity.perm.btn.ecn.query.lines", "查看子表明細", "Perm", "菜单名称"),

        new("en-US", "entity.perm.dir.ecn.perm.list", "Menu-Identity", "Perm", "菜单名称"),
        new("ja-JP", "entity.perm.dir.ecn.perm.list", "メニュー-ユーザー認証", "Perm", "菜单名称"),
        new("zh-CN", "entity.perm.dir.ecn.perm.list", "菜单-身份认证", "Perm", "菜单名称"),
        new("zh-HK", "entity.perm.dir.ecn.perm.list", "選單-身份認證", "Perm", "菜单名称"),

        new("en-US", "entity.perm.menu.ecn.user.list", "Menu-System user", "Perm", "菜单名称"),
        new("ja-JP", "entity.perm.menu.ecn.user.list", "メニュー-システムユーザー", "Perm", "菜单名称"),
        new("zh-CN", "entity.perm.menu.ecn.user.list", "菜单-系统用户", "Perm", "菜单名称"),
        new("zh-HK", "entity.perm.menu.ecn.user.list", "選單-系統用戶", "Perm", "菜单名称"),

        new("en-US", "entity.perm.btn.ecn.user.query", "Query system user", "Perm", "菜单名称"),
        new("ja-JP", "entity.perm.btn.ecn.user.query", "システムユーザーを検索", "Perm", "菜单名称"),
        new("zh-CN", "entity.perm.btn.ecn.user.query", "系统用户查询", "Perm", "菜单名称"),
        new("zh-HK", "entity.perm.btn.ecn.user.query", "系統用戶查詢", "Perm", "菜单名称"),

        new("en-US", "entity.perm.btn.ecn.user.reset", "Reset system user", "Perm", "菜单名称"),
        new("ja-JP", "entity.perm.btn.ecn.user.reset", "システムユーザーをリセット", "Perm", "菜单名称"),
        new("zh-CN", "entity.perm.btn.ecn.user.reset", "系统用户重置", "Perm", "菜单名称"),
        new("zh-HK", "entity.perm.btn.ecn.user.reset", "系統用戶重設", "Perm", "菜单名称"),

        new("en-US", "entity.perm.btn.ecn.user.reload", "Refresh system user", "Perm", "菜单名称"),
        new("ja-JP", "entity.perm.btn.ecn.user.reload", "システムユーザーを更新", "Perm", "菜单名称"),
        new("zh-CN", "entity.perm.btn.ecn.user.reload", "系统用户刷新", "Perm", "菜单名称"),
        new("zh-HK", "entity.perm.btn.ecn.user.reload", "系統用戶重新整理", "Perm", "菜单名称"),

        new("en-US", "entity.perm.btn.ecn.user.create", "Add system user", "Perm", "菜单名称"),
        new("ja-JP", "entity.perm.btn.ecn.user.create", "システムユーザーを追加", "Perm", "菜单名称"),
        new("zh-CN", "entity.perm.btn.ecn.user.create", "系统用户新增", "Perm", "菜单名称"),
        new("zh-HK", "entity.perm.btn.ecn.user.create", "系統用戶新增", "Perm", "菜单名称"),

        new("en-US", "entity.perm.btn.ecn.user.update", "Update system user", "Perm", "菜单名称"),
        new("ja-JP", "entity.perm.btn.ecn.user.update", "システムユーザーを更新", "Perm", "菜单名称"),
        new("zh-CN", "entity.perm.btn.ecn.user.update", "系统用户更新", "Perm", "菜单名称"),
        new("zh-HK", "entity.perm.btn.ecn.user.update", "系統用戶更新", "Perm", "菜单名称"),

        new("en-US", "entity.perm.btn.ecn.user.delete", "Delete system user", "Perm", "菜单名称"),
        new("ja-JP", "entity.perm.btn.ecn.user.delete", "システムユーザーを削除", "Perm", "菜单名称"),
        new("zh-CN", "entity.perm.btn.ecn.user.delete", "系统用户删除", "Perm", "菜单名称"),
        new("zh-HK", "entity.perm.btn.ecn.user.delete", "系統用戶刪除", "Perm", "菜单名称"),

        new("en-US", "entity.perm.btn.ecn.user.import", "Import system user", "Perm", "菜单名称"),
        new("ja-JP", "entity.perm.btn.ecn.user.import", "システムユーザーをインポート", "Perm", "菜单名称"),
        new("zh-CN", "entity.perm.btn.ecn.user.import", "系统用户导入", "Perm", "菜单名称"),
        new("zh-HK", "entity.perm.btn.ecn.user.import", "系統用戶匯入", "Perm", "菜单名称"),

        new("en-US", "entity.perm.btn.ecn.user.export", "Export system user", "Perm", "菜单名称"),
        new("ja-JP", "entity.perm.btn.ecn.user.export", "システムユーザーをエクスポート", "Perm", "菜单名称"),
        new("zh-CN", "entity.perm.btn.ecn.user.export", "系统用户导出", "Perm", "菜单名称"),
        new("zh-HK", "entity.perm.btn.ecn.user.export", "系統用戶匯出", "Perm", "菜单名称"),

        new("en-US", "entity.perm.menu.ecn.menu.list", "Menu-System menu", "Perm", "菜单名称"),
        new("ja-JP", "entity.perm.menu.ecn.menu.list", "メニュー-システムメニュー", "Perm", "菜单名称"),
        new("zh-CN", "entity.perm.menu.ecn.menu.list", "菜单-系统菜单", "Perm", "菜单名称"),
        new("zh-HK", "entity.perm.menu.ecn.menu.list", "選單-系統選單", "Perm", "菜单名称"),

        new("en-US", "entity.perm.btn.ecn.menu.query", "Query system menu", "Perm", "菜单名称"),
        new("ja-JP", "entity.perm.btn.ecn.menu.query", "システムメニューを検索", "Perm", "菜单名称"),
        new("zh-CN", "entity.perm.btn.ecn.menu.query", "系统菜单查询", "Perm", "菜单名称"),
        new("zh-HK", "entity.perm.btn.ecn.menu.query", "系統選單查詢", "Perm", "菜单名称"),

        new("en-US", "entity.perm.btn.ecn.menu.reset", "Reset system menu", "Perm", "菜单名称"),
        new("ja-JP", "entity.perm.btn.ecn.menu.reset", "システムメニューをリセット", "Perm", "菜单名称"),
        new("zh-CN", "entity.perm.btn.ecn.menu.reset", "系统菜单重置", "Perm", "菜单名称"),
        new("zh-HK", "entity.perm.btn.ecn.menu.reset", "系統選單重設", "Perm", "菜单名称"),

        new("en-US", "entity.perm.btn.ecn.menu.reload", "Refresh system menu", "Perm", "菜单名称"),
        new("ja-JP", "entity.perm.btn.ecn.menu.reload", "システムメニューを更新", "Perm", "菜单名称"),
        new("zh-CN", "entity.perm.btn.ecn.menu.reload", "系统菜单刷新", "Perm", "菜单名称"),
        new("zh-HK", "entity.perm.btn.ecn.menu.reload", "系統選單重新整理", "Perm", "菜单名称"),

        new("en-US", "entity.perm.btn.ecn.menu.create", "Add system menu", "Perm", "菜单名称"),
        new("ja-JP", "entity.perm.btn.ecn.menu.create", "システムメニューを追加", "Perm", "菜单名称"),
        new("zh-CN", "entity.perm.btn.ecn.menu.create", "系统菜单新增", "Perm", "菜单名称"),
        new("zh-HK", "entity.perm.btn.ecn.menu.create", "系統選單新增", "Perm", "菜单名称"),

        new("en-US", "entity.perm.btn.ecn.menu.update", "Update system menu", "Perm", "菜单名称"),
        new("ja-JP", "entity.perm.btn.ecn.menu.update", "システムメニューを更新", "Perm", "菜单名称"),
        new("zh-CN", "entity.perm.btn.ecn.menu.update", "系统菜单更新", "Perm", "菜单名称"),
        new("zh-HK", "entity.perm.btn.ecn.menu.update", "系統選單更新", "Perm", "菜单名称"),

        new("en-US", "entity.perm.btn.ecn.menu.delete", "Delete system menu", "Perm", "菜单名称"),
        new("ja-JP", "entity.perm.btn.ecn.menu.delete", "システムメニューを削除", "Perm", "菜单名称"),
        new("zh-CN", "entity.perm.btn.ecn.menu.delete", "系统菜单删除", "Perm", "菜单名称"),
        new("zh-HK", "entity.perm.btn.ecn.menu.delete", "系統選單刪除", "Perm", "菜单名称"),

        new("en-US", "entity.perm.btn.ecn.menu.import", "Import system menu", "Perm", "菜单名称"),
        new("ja-JP", "entity.perm.btn.ecn.menu.import", "システムメニューをインポート", "Perm", "菜单名称"),
        new("zh-CN", "entity.perm.btn.ecn.menu.import", "系统菜单导入", "Perm", "菜单名称"),
        new("zh-HK", "entity.perm.btn.ecn.menu.import", "系統選單匯入", "Perm", "菜单名称"),

        new("en-US", "entity.perm.btn.ecn.menu.export", "Export system menu", "Perm", "菜单名称"),
        new("ja-JP", "entity.perm.btn.ecn.menu.export", "システムメニューをエクスポート", "Perm", "菜单名称"),
        new("zh-CN", "entity.perm.btn.ecn.menu.export", "系统菜单导出", "Perm", "菜单名称"),
        new("zh-HK", "entity.perm.btn.ecn.menu.export", "系統選單匯出", "Perm", "菜单名称"),

        new("en-US", "entity.perm.menu.ecn.role.list", "Menu-System role", "Perm", "菜单名称"),
        new("ja-JP", "entity.perm.menu.ecn.role.list", "メニュー-システムロール", "Perm", "菜单名称"),
        new("zh-CN", "entity.perm.menu.ecn.role.list", "菜单-系统角色", "Perm", "菜单名称"),
        new("zh-HK", "entity.perm.menu.ecn.role.list", "選單-系統角色", "Perm", "菜单名称"),

        new("en-US", "entity.perm.btn.ecn.role.query", "Query system role", "Perm", "菜单名称"),
        new("ja-JP", "entity.perm.btn.ecn.role.query", "システムロールを検索", "Perm", "菜单名称"),
        new("zh-CN", "entity.perm.btn.ecn.role.query", "系统角色查询", "Perm", "菜单名称"),
        new("zh-HK", "entity.perm.btn.ecn.role.query", "系統角色查詢", "Perm", "菜单名称"),

        new("en-US", "entity.perm.btn.ecn.role.reset", "Reset system role", "Perm", "菜单名称"),
        new("ja-JP", "entity.perm.btn.ecn.role.reset", "システムロールをリセット", "Perm", "菜单名称"),
        new("zh-CN", "entity.perm.btn.ecn.role.reset", "系统角色重置", "Perm", "菜单名称"),
        new("zh-HK", "entity.perm.btn.ecn.role.reset", "系統角色重設", "Perm", "菜单名称"),

        new("en-US", "entity.perm.btn.ecn.role.reload", "Refresh system role", "Perm", "菜单名称"),
        new("ja-JP", "entity.perm.btn.ecn.role.reload", "システムロールを更新", "Perm", "菜单名称"),
        new("zh-CN", "entity.perm.btn.ecn.role.reload", "系统角色刷新", "Perm", "菜单名称"),
        new("zh-HK", "entity.perm.btn.ecn.role.reload", "系統角色重新整理", "Perm", "菜单名称"),

        new("en-US", "entity.perm.btn.ecn.role.create", "Add system role", "Perm", "菜单名称"),
        new("ja-JP", "entity.perm.btn.ecn.role.create", "システムロールを追加", "Perm", "菜单名称"),
        new("zh-CN", "entity.perm.btn.ecn.role.create", "系统角色新增", "Perm", "菜单名称"),
        new("zh-HK", "entity.perm.btn.ecn.role.create", "系統角色新增", "Perm", "菜单名称"),

        new("en-US", "entity.perm.btn.ecn.role.update", "Update system role", "Perm", "菜单名称"),
        new("ja-JP", "entity.perm.btn.ecn.role.update", "システムロールを更新", "Perm", "菜单名称"),
        new("zh-CN", "entity.perm.btn.ecn.role.update", "系统角色更新", "Perm", "菜单名称"),
        new("zh-HK", "entity.perm.btn.ecn.role.update", "系統角色更新", "Perm", "菜单名称"),

        new("en-US", "entity.perm.btn.ecn.role.delete", "Delete system role", "Perm", "菜单名称"),
        new("ja-JP", "entity.perm.btn.ecn.role.delete", "システムロールを削除", "Perm", "菜单名称"),
        new("zh-CN", "entity.perm.btn.ecn.role.delete", "系统角色删除", "Perm", "菜单名称"),
        new("zh-HK", "entity.perm.btn.ecn.role.delete", "系統角色刪除", "Perm", "菜单名称"),

        new("en-US", "entity.perm.btn.ecn.role.import", "Import system role", "Perm", "菜单名称"),
        new("ja-JP", "entity.perm.btn.ecn.role.import", "システムロールをインポート", "Perm", "菜单名称"),
        new("zh-CN", "entity.perm.btn.ecn.role.import", "系统角色导入", "Perm", "菜单名称"),
        new("zh-HK", "entity.perm.btn.ecn.role.import", "系統角色匯入", "Perm", "菜单名称"),

        new("en-US", "entity.perm.btn.ecn.role.export", "Export system role", "Perm", "菜单名称"),
        new("ja-JP", "entity.perm.btn.ecn.role.export", "システムロールをエクスポート", "Perm", "菜单名称"),
        new("zh-CN", "entity.perm.btn.ecn.role.export", "系统角色导出", "Perm", "菜单名称"),
        new("zh-HK", "entity.perm.btn.ecn.role.export", "系統角色匯出", "Perm", "菜单名称"),

        new("en-US", "entity.perm.menu.ecn.userrole.list", "Menu-User role", "Perm", "菜单名称"),
        new("ja-JP", "entity.perm.menu.ecn.userrole.list", "メニュー-ユーザーロール", "Perm", "菜单名称"),
        new("zh-CN", "entity.perm.menu.ecn.userrole.list", "菜单-用户角色", "Perm", "菜单名称"),
        new("zh-HK", "entity.perm.menu.ecn.userrole.list", "選單-用戶角色", "Perm", "菜单名称"),

        new("en-US", "entity.perm.btn.ecn.userrole.query", "Query user role", "Perm", "菜单名称"),
        new("ja-JP", "entity.perm.btn.ecn.userrole.query", "ユーザーロールを検索", "Perm", "菜单名称"),
        new("zh-CN", "entity.perm.btn.ecn.userrole.query", "用户角色查询", "Perm", "菜单名称"),
        new("zh-HK", "entity.perm.btn.ecn.userrole.query", "用戶角色查詢", "Perm", "菜单名称"),

        new("en-US", "entity.perm.btn.ecn.userrole.reset", "Reset user role", "Perm", "菜单名称"),
        new("ja-JP", "entity.perm.btn.ecn.userrole.reset", "ユーザーロールをリセット", "Perm", "菜单名称"),
        new("zh-CN", "entity.perm.btn.ecn.userrole.reset", "用户角色重置", "Perm", "菜单名称"),
        new("zh-HK", "entity.perm.btn.ecn.userrole.reset", "用戶角色重設", "Perm", "菜单名称"),

        new("en-US", "entity.perm.btn.ecn.userrole.reload", "Refresh user role", "Perm", "菜单名称"),
        new("ja-JP", "entity.perm.btn.ecn.userrole.reload", "ユーザーロールを更新", "Perm", "菜单名称"),
        new("zh-CN", "entity.perm.btn.ecn.userrole.reload", "用户角色刷新", "Perm", "菜单名称"),
        new("zh-HK", "entity.perm.btn.ecn.userrole.reload", "用戶角色重新整理", "Perm", "菜单名称"),

        new("en-US", "entity.perm.btn.ecn.userrole.create", "Add user role", "Perm", "菜单名称"),
        new("ja-JP", "entity.perm.btn.ecn.userrole.create", "ユーザーロールを追加", "Perm", "菜单名称"),
        new("zh-CN", "entity.perm.btn.ecn.userrole.create", "用户角色新增", "Perm", "菜单名称"),
        new("zh-HK", "entity.perm.btn.ecn.userrole.create", "用戶角色新增", "Perm", "菜单名称"),

        new("en-US", "entity.perm.btn.ecn.userrole.update", "Update user role", "Perm", "菜单名称"),
        new("ja-JP", "entity.perm.btn.ecn.userrole.update", "ユーザーロールを更新", "Perm", "菜单名称"),
        new("zh-CN", "entity.perm.btn.ecn.userrole.update", "用户角色更新", "Perm", "菜单名称"),
        new("zh-HK", "entity.perm.btn.ecn.userrole.update", "用戶角色更新", "Perm", "菜单名称"),

        new("en-US", "entity.perm.btn.ecn.userrole.delete", "Delete user role", "Perm", "菜单名称"),
        new("ja-JP", "entity.perm.btn.ecn.userrole.delete", "ユーザーロールを削除", "Perm", "菜单名称"),
        new("zh-CN", "entity.perm.btn.ecn.userrole.delete", "用户角色删除", "Perm", "菜单名称"),
        new("zh-HK", "entity.perm.btn.ecn.userrole.delete", "用戶角色刪除", "Perm", "菜单名称"),

        new("en-US", "entity.perm.btn.ecn.userrole.import", "Import user role", "Perm", "菜单名称"),
        new("ja-JP", "entity.perm.btn.ecn.userrole.import", "ユーザーロールをインポート", "Perm", "菜单名称"),
        new("zh-CN", "entity.perm.btn.ecn.userrole.import", "用户角色导入", "Perm", "菜单名称"),
        new("zh-HK", "entity.perm.btn.ecn.userrole.import", "用戶角色匯入", "Perm", "菜单名称"),

        new("en-US", "entity.perm.btn.ecn.userrole.export", "Export user role", "Perm", "菜单名称"),
        new("ja-JP", "entity.perm.btn.ecn.userrole.export", "ユーザーロールをエクスポート", "Perm", "菜单名称"),
        new("zh-CN", "entity.perm.btn.ecn.userrole.export", "用户角色导出", "Perm", "菜单名称"),
        new("zh-HK", "entity.perm.btn.ecn.userrole.export", "用戶角色匯出", "Perm", "菜单名称"),

        new("en-US", "entity.perm.btn.ecn.userrole.assign", "Assign user roles", "Perm", "菜单名称"),
        new("ja-JP", "entity.perm.btn.ecn.userrole.assign", "ユーザーロールを割り当て", "Perm", "菜单名称"),
        new("zh-CN", "entity.perm.btn.ecn.userrole.assign", "用户角色分配", "Perm", "菜单名称"),
        new("zh-HK", "entity.perm.btn.ecn.userrole.assign", "用戶角色分配", "Perm", "菜单名称"),

        new("en-US", "entity.perm.menu.ecn.rolemenu.list", "Menu-Role menu", "Perm", "菜单名称"),
        new("ja-JP", "entity.perm.menu.ecn.rolemenu.list", "メニュー-ロールメニュー", "Perm", "菜单名称"),
        new("zh-CN", "entity.perm.menu.ecn.rolemenu.list", "菜单-角色菜单", "Perm", "菜单名称"),
        new("zh-HK", "entity.perm.menu.ecn.rolemenu.list", "選單-角色選單", "Perm", "菜单名称"),

        new("en-US", "entity.perm.btn.ecn.rolemenu.query", "Query role menu", "Perm", "菜单名称"),
        new("ja-JP", "entity.perm.btn.ecn.rolemenu.query", "ロールメニューを検索", "Perm", "菜单名称"),
        new("zh-CN", "entity.perm.btn.ecn.rolemenu.query", "角色菜单查询", "Perm", "菜单名称"),
        new("zh-HK", "entity.perm.btn.ecn.rolemenu.query", "角色選單查詢", "Perm", "菜单名称"),

        new("en-US", "entity.perm.btn.ecn.rolemenu.reset", "Reset role menu", "Perm", "菜单名称"),
        new("ja-JP", "entity.perm.btn.ecn.rolemenu.reset", "ロールメニューをリセット", "Perm", "菜单名称"),
        new("zh-CN", "entity.perm.btn.ecn.rolemenu.reset", "角色菜单重置", "Perm", "菜单名称"),
        new("zh-HK", "entity.perm.btn.ecn.rolemenu.reset", "角色選單重設", "Perm", "菜单名称"),

        new("en-US", "entity.perm.btn.ecn.rolemenu.reload", "Refresh role menu", "Perm", "菜单名称"),
        new("ja-JP", "entity.perm.btn.ecn.rolemenu.reload", "ロールメニューを更新", "Perm", "菜单名称"),
        new("zh-CN", "entity.perm.btn.ecn.rolemenu.reload", "角色菜单刷新", "Perm", "菜单名称"),
        new("zh-HK", "entity.perm.btn.ecn.rolemenu.reload", "角色選單重新整理", "Perm", "菜单名称"),

        new("en-US", "entity.perm.btn.ecn.rolemenu.create", "Add role menu", "Perm", "菜单名称"),
        new("ja-JP", "entity.perm.btn.ecn.rolemenu.create", "ロールメニューを追加", "Perm", "菜单名称"),
        new("zh-CN", "entity.perm.btn.ecn.rolemenu.create", "角色菜单新增", "Perm", "菜单名称"),
        new("zh-HK", "entity.perm.btn.ecn.rolemenu.create", "角色選單新增", "Perm", "菜单名称"),

        new("en-US", "entity.perm.btn.ecn.rolemenu.update", "Update role menu", "Perm", "菜单名称"),
        new("ja-JP", "entity.perm.btn.ecn.rolemenu.update", "ロールメニューを更新", "Perm", "菜单名称"),
        new("zh-CN", "entity.perm.btn.ecn.rolemenu.update", "角色菜单更新", "Perm", "菜单名称"),
        new("zh-HK", "entity.perm.btn.ecn.rolemenu.update", "角色選單更新", "Perm", "菜单名称"),

        new("en-US", "entity.perm.btn.ecn.rolemenu.delete", "Delete role menu", "Perm", "菜单名称"),
        new("ja-JP", "entity.perm.btn.ecn.rolemenu.delete", "ロールメニューを削除", "Perm", "菜单名称"),
        new("zh-CN", "entity.perm.btn.ecn.rolemenu.delete", "角色菜单删除", "Perm", "菜单名称"),
        new("zh-HK", "entity.perm.btn.ecn.rolemenu.delete", "角色選單刪除", "Perm", "菜单名称"),

        new("en-US", "entity.perm.btn.ecn.rolemenu.import", "Import role menu", "Perm", "菜单名称"),
        new("ja-JP", "entity.perm.btn.ecn.rolemenu.import", "ロールメニューをインポート", "Perm", "菜单名称"),
        new("zh-CN", "entity.perm.btn.ecn.rolemenu.import", "角色菜单导入", "Perm", "菜单名称"),
        new("zh-HK", "entity.perm.btn.ecn.rolemenu.import", "角色選單匯入", "Perm", "菜单名称"),

        new("en-US", "entity.perm.btn.ecn.rolemenu.export", "Export role menu", "Perm", "菜单名称"),
        new("ja-JP", "entity.perm.btn.ecn.rolemenu.export", "ロールメニューをエクスポート", "Perm", "菜单名称"),
        new("zh-CN", "entity.perm.btn.ecn.rolemenu.export", "角色菜单导出", "Perm", "菜单名称"),
        new("zh-HK", "entity.perm.btn.ecn.rolemenu.export", "角色選單匯出", "Perm", "菜单名称"),

        new("en-US", "entity.perm.btn.ecn.rolemenu.grant", "Grant role menus", "Perm", "菜单名称"),
        new("ja-JP", "entity.perm.btn.ecn.rolemenu.grant", "ロールメニューを付与", "Perm", "菜单名称"),
        new("zh-CN", "entity.perm.btn.ecn.rolemenu.grant", "角色菜单授权", "Perm", "菜单名称"),
        new("zh-HK", "entity.perm.btn.ecn.rolemenu.grant", "角色選單授權", "Perm", "菜单名称"),

        new("en-US", "entity.perm.dir.ecn.locale.list", "Menu-Localization", "Perm", "菜单名称"),
        new("ja-JP", "entity.perm.dir.ecn.locale.list", "メニュー-ローカライズ", "Perm", "菜单名称"),
        new("zh-CN", "entity.perm.dir.ecn.locale.list", "菜单-本地化", "Perm", "菜单名称"),
        new("zh-HK", "entity.perm.dir.ecn.locale.list", "選單-本地化", "Perm", "菜单名称"),

        new("en-US", "entity.perm.menu.ecn.language.list", "Menu-Localization language", "Perm", "菜单名称"),
        new("ja-JP", "entity.perm.menu.ecn.language.list", "メニュー-ローカライズ言語", "Perm", "菜单名称"),
        new("zh-CN", "entity.perm.menu.ecn.language.list", "菜单-本地化语言", "Perm", "菜单名称"),
        new("zh-HK", "entity.perm.menu.ecn.language.list", "選單-本地化語言", "Perm", "菜单名称"),

        new("en-US", "entity.perm.btn.ecn.language.reload", "Refresh localization language", "Perm", "菜单名称"),
        new("ja-JP", "entity.perm.btn.ecn.language.reload", "ローカライズ言語を更新", "Perm", "菜单名称"),
        new("zh-CN", "entity.perm.btn.ecn.language.reload", "本地化语言刷新", "Perm", "菜单名称"),
        new("zh-HK", "entity.perm.btn.ecn.language.reload", "本地化語言重新整理", "Perm", "菜单名称"),

        new("en-US", "entity.perm.btn.ecn.language.query", "Query localization language", "Perm", "菜单名称"),
        new("ja-JP", "entity.perm.btn.ecn.language.query", "ローカライズ言語を検索", "Perm", "菜单名称"),
        new("zh-CN", "entity.perm.btn.ecn.language.query", "本地化语言查询", "Perm", "菜单名称"),
        new("zh-HK", "entity.perm.btn.ecn.language.query", "本地化語言查詢", "Perm", "菜单名称"),

        new("en-US", "entity.perm.btn.ecn.language.reset", "Reset localization language", "Perm", "菜单名称"),
        new("ja-JP", "entity.perm.btn.ecn.language.reset", "ローカライズ言語をリセット", "Perm", "菜单名称"),
        new("zh-CN", "entity.perm.btn.ecn.language.reset", "本地化语言重置", "Perm", "菜单名称"),
        new("zh-HK", "entity.perm.btn.ecn.language.reset", "本地化語言重設", "Perm", "菜单名称"),

        new("en-US", "entity.perm.btn.ecn.language.create", "Add localization language", "Perm", "菜单名称"),
        new("ja-JP", "entity.perm.btn.ecn.language.create", "ローカライズ言語を追加", "Perm", "菜单名称"),
        new("zh-CN", "entity.perm.btn.ecn.language.create", "本地化语言新增", "Perm", "菜单名称"),
        new("zh-HK", "entity.perm.btn.ecn.language.create", "本地化語言新增", "Perm", "菜单名称"),

        new("en-US", "entity.perm.btn.ecn.language.update", "Update localization language", "Perm", "菜单名称"),
        new("ja-JP", "entity.perm.btn.ecn.language.update", "ローカライズ言語を更新", "Perm", "菜单名称"),
        new("zh-CN", "entity.perm.btn.ecn.language.update", "本地化语言更新", "Perm", "菜单名称"),
        new("zh-HK", "entity.perm.btn.ecn.language.update", "本地化語言更新", "Perm", "菜单名称"),

        new("en-US", "entity.perm.btn.ecn.language.delete", "Delete localization language", "Perm", "菜单名称"),
        new("ja-JP", "entity.perm.btn.ecn.language.delete", "ローカライズ言語を削除", "Perm", "菜单名称"),
        new("zh-CN", "entity.perm.btn.ecn.language.delete", "本地化语言删除", "Perm", "菜单名称"),
        new("zh-HK", "entity.perm.btn.ecn.language.delete", "本地化語言刪除", "Perm", "菜单名称"),

        new("en-US", "entity.perm.btn.ecn.language.import", "Import localization language", "Perm", "菜单名称"),
        new("ja-JP", "entity.perm.btn.ecn.language.import", "ローカライズ言語をインポート", "Perm", "菜单名称"),
        new("zh-CN", "entity.perm.btn.ecn.language.import", "本地化语言导入", "Perm", "菜单名称"),
        new("zh-HK", "entity.perm.btn.ecn.language.import", "本地化語言匯入", "Perm", "菜单名称"),

        new("en-US", "entity.perm.btn.ecn.language.export", "Export localization language", "Perm", "菜单名称"),
        new("ja-JP", "entity.perm.btn.ecn.language.export", "ローカライズ言語をエクスポート", "Perm", "菜单名称"),
        new("zh-CN", "entity.perm.btn.ecn.language.export", "本地化语言导出", "Perm", "菜单名称"),
        new("zh-HK", "entity.perm.btn.ecn.language.export", "本地化語言匯出", "Perm", "菜单名称"),

        new("en-US", "entity.perm.menu.ecn.translation.list", "Menu-Localization translation", "Perm", "菜单名称"),
        new("ja-JP", "entity.perm.menu.ecn.translation.list", "メニュー-ローカライズ翻訳", "Perm", "菜单名称"),
        new("zh-CN", "entity.perm.menu.ecn.translation.list", "菜单-本地化翻译", "Perm", "菜单名称"),
        new("zh-HK", "entity.perm.menu.ecn.translation.list", "選單-本地化翻譯", "Perm", "菜单名称"),

        new("en-US", "entity.perm.btn.ecn.translation.reload", "Refresh localization translation", "Perm", "菜单名称"),
        new("ja-JP", "entity.perm.btn.ecn.translation.reload", "ローカライズ翻訳を更新", "Perm", "菜单名称"),
        new("zh-CN", "entity.perm.btn.ecn.translation.reload", "本地化翻译刷新", "Perm", "菜单名称"),
        new("zh-HK", "entity.perm.btn.ecn.translation.reload", "本地化翻譯重新整理", "Perm", "菜单名称"),

        new("en-US", "entity.perm.btn.ecn.translation.query", "Query localization translation", "Perm", "菜单名称"),
        new("ja-JP", "entity.perm.btn.ecn.translation.query", "ローカライズ翻訳を検索", "Perm", "菜单名称"),
        new("zh-CN", "entity.perm.btn.ecn.translation.query", "本地化翻译查询", "Perm", "菜单名称"),
        new("zh-HK", "entity.perm.btn.ecn.translation.query", "本地化翻譯查詢", "Perm", "菜单名称"),

        new("en-US", "entity.perm.btn.ecn.translation.reset", "Reset localization translation", "Perm", "菜单名称"),
        new("ja-JP", "entity.perm.btn.ecn.translation.reset", "ローカライズ翻訳をリセット", "Perm", "菜单名称"),
        new("zh-CN", "entity.perm.btn.ecn.translation.reset", "本地化翻译重置", "Perm", "菜单名称"),
        new("zh-HK", "entity.perm.btn.ecn.translation.reset", "本地化翻譯重設", "Perm", "菜单名称"),

        new("en-US", "entity.perm.btn.ecn.translation.create", "Add localization translation", "Perm", "菜单名称"),
        new("ja-JP", "entity.perm.btn.ecn.translation.create", "ローカライズ翻訳を追加", "Perm", "菜单名称"),
        new("zh-CN", "entity.perm.btn.ecn.translation.create", "本地化翻译新增", "Perm", "菜单名称"),
        new("zh-HK", "entity.perm.btn.ecn.translation.create", "本地化翻譯新增", "Perm", "菜单名称"),

        new("en-US", "entity.perm.btn.ecn.translation.update", "Update localization translation", "Perm", "菜单名称"),
        new("ja-JP", "entity.perm.btn.ecn.translation.update", "ローカライズ翻訳を更新", "Perm", "菜单名称"),
        new("zh-CN", "entity.perm.btn.ecn.translation.update", "本地化翻译更新", "Perm", "菜单名称"),
        new("zh-HK", "entity.perm.btn.ecn.translation.update", "本地化翻譯更新", "Perm", "菜单名称"),

        new("en-US", "entity.perm.btn.ecn.translation.delete", "Delete localization translation", "Perm", "菜单名称"),
        new("ja-JP", "entity.perm.btn.ecn.translation.delete", "ローカライズ翻訳を削除", "Perm", "菜单名称"),
        new("zh-CN", "entity.perm.btn.ecn.translation.delete", "本地化翻译删除", "Perm", "菜单名称"),
        new("zh-HK", "entity.perm.btn.ecn.translation.delete", "本地化翻譯刪除", "Perm", "菜单名称"),

        new("en-US", "entity.perm.btn.ecn.translation.import", "Import localization translation", "Perm", "菜单名称"),
        new("ja-JP", "entity.perm.btn.ecn.translation.import", "ローカライズ翻訳をインポート", "Perm", "菜单名称"),
        new("zh-CN", "entity.perm.btn.ecn.translation.import", "本地化翻译导入", "Perm", "菜单名称"),
        new("zh-HK", "entity.perm.btn.ecn.translation.import", "本地化翻譯匯入", "Perm", "菜单名称"),

        new("en-US", "entity.perm.btn.ecn.translation.export", "Export localization translation", "Perm", "菜单名称"),
        new("ja-JP", "entity.perm.btn.ecn.translation.export", "ローカライズ翻訳をエクスポート", "Perm", "菜单名称"),
        new("zh-CN", "entity.perm.btn.ecn.translation.export", "本地化翻译导出", "Perm", "菜单名称"),
        new("zh-HK", "entity.perm.btn.ecn.translation.export", "本地化翻譯匯出", "Perm", "菜单名称"),

        new("en-US", "entity.perm.dir.ecn.log.list", "Logs", "Perm", "菜单名称"),
        new("ja-JP", "entity.perm.dir.ecn.log.list", "ログ", "Perm", "菜单名称"),
        new("zh-CN", "entity.perm.dir.ecn.log.list", "系统日志", "Perm", "菜单名称"),
        new("zh-HK", "entity.perm.dir.ecn.log.list", "系統日誌", "Perm", "菜单名称"),

        new("en-US", "entity.perm.menu.ecn.logoper.list", "Oper Log", "Perm", "菜单名称"),
        new("ja-JP", "entity.perm.menu.ecn.logoper.list", "操作履歴", "Perm", "菜单名称"),
        new("zh-CN", "entity.perm.menu.ecn.logoper.list", "操作日志", "Perm", "菜单名称"),
        new("zh-HK", "entity.perm.menu.ecn.logoper.list", "操作日誌", "Perm", "菜单名称"),

        new("en-US", "entity.perm.btn.ecn.logoper.query", "Query operation logs", "Perm", "菜单名称"),
        new("ja-JP", "entity.perm.btn.ecn.logoper.query", "操作ログを検索", "Perm", "菜单名称"),
        new("zh-CN", "entity.perm.btn.ecn.logoper.query", "操作日志查询", "Perm", "菜单名称"),
        new("zh-HK", "entity.perm.btn.ecn.logoper.query", "操作日誌查詢", "Perm", "菜单名称"),

        new("en-US", "entity.perm.btn.ecn.logoper.reset", "Reset operation logs", "Perm", "菜单名称"),
        new("ja-JP", "entity.perm.btn.ecn.logoper.reset", "操作ログをリセット", "Perm", "菜单名称"),
        new("zh-CN", "entity.perm.btn.ecn.logoper.reset", "操作日志重置", "Perm", "菜单名称"),
        new("zh-HK", "entity.perm.btn.ecn.logoper.reset", "操作日誌重設", "Perm", "菜单名称"),

        new("en-US", "entity.perm.btn.ecn.logoper.reload", "Refresh operation logs", "Perm", "菜单名称"),
        new("ja-JP", "entity.perm.btn.ecn.logoper.reload", "操作ログを更新", "Perm", "菜单名称"),
        new("zh-CN", "entity.perm.btn.ecn.logoper.reload", "操作日志刷新", "Perm", "菜单名称"),
        new("zh-HK", "entity.perm.btn.ecn.logoper.reload", "操作日誌重新整理", "Perm", "菜单名称"),

        new("en-US", "entity.perm.btn.ecn.logoper.export", "Export operation logs", "Perm", "菜单名称"),
        new("ja-JP", "entity.perm.btn.ecn.logoper.export", "操作ログをエクスポート", "Perm", "菜单名称"),
        new("zh-CN", "entity.perm.btn.ecn.logoper.export", "操作日志导出", "Perm", "菜单名称"),
        new("zh-HK", "entity.perm.btn.ecn.logoper.export", "操作日誌匯出", "Perm", "菜单名称"),

        new("en-US", "entity.perm.menu.ecn.logrun.list", "Runtime Log", "Perm", "菜单名称"),
        new("ja-JP", "entity.perm.menu.ecn.logrun.list", "実行ログ", "Perm", "菜单名称"),
        new("zh-CN", "entity.perm.menu.ecn.logrun.list", "运行日志", "Perm", "菜单名称"),
        new("zh-HK", "entity.perm.menu.ecn.logrun.list", "執行日誌", "Perm", "菜单名称"),

        new("en-US", "entity.perm.btn.ecn.logrun.query", "Query runtime logs", "Perm", "菜单名称"),
        new("ja-JP", "entity.perm.btn.ecn.logrun.query", "実行ログを検索", "Perm", "菜单名称"),
        new("zh-CN", "entity.perm.btn.ecn.logrun.query", "运行日志查询", "Perm", "菜单名称"),
        new("zh-HK", "entity.perm.btn.ecn.logrun.query", "運行日誌查詢", "Perm", "菜单名称"),

        new("en-US", "entity.perm.btn.ecn.logrun.reset", "Reset runtime logs", "Perm", "菜单名称"),
        new("ja-JP", "entity.perm.btn.ecn.logrun.reset", "実行ログをリセット", "Perm", "菜单名称"),
        new("zh-CN", "entity.perm.btn.ecn.logrun.reset", "运行日志重置", "Perm", "菜单名称"),
        new("zh-HK", "entity.perm.btn.ecn.logrun.reset", "運行日誌重設", "Perm", "菜单名称"),

        new("en-US", "entity.perm.btn.ecn.logrun.reload", "Refresh runtime logs", "Perm", "菜单名称"),
        new("ja-JP", "entity.perm.btn.ecn.logrun.reload", "実行ログを更新", "Perm", "菜单名称"),
        new("zh-CN", "entity.perm.btn.ecn.logrun.reload", "运行日志刷新", "Perm", "菜单名称"),
        new("zh-HK", "entity.perm.btn.ecn.logrun.reload", "運行日誌重新整理", "Perm", "菜单名称"),

        new("en-US", "entity.perm.btn.ecn.logrun.export", "Export runtime logs", "Perm", "菜单名称"),
        new("ja-JP", "entity.perm.btn.ecn.logrun.export", "実行ログをエクスポート", "Perm", "菜单名称"),
        new("zh-CN", "entity.perm.btn.ecn.logrun.export", "运行日志导出", "Perm", "菜单名称"),
        new("zh-HK", "entity.perm.btn.ecn.logrun.export", "運行日誌匯出", "Perm", "菜单名称"),

        new("en-US", "entity.perm.dir.ecn.help.list", "Menu-Help", "Perm", "菜单名称"),
        new("ja-JP", "entity.perm.dir.ecn.help.list", "メニュー-ヘルプ", "Perm", "菜单名称"),
        new("zh-CN", "entity.perm.dir.ecn.help.list", "菜单-系统帮助", "Perm", "菜单名称"),
        new("zh-HK", "entity.perm.dir.ecn.help.list", "選單-系統幫助", "Perm", "菜单名称"),

        new("en-US", "entity.perm.menu.ecn.helpdoc.list", "Docs", "Perm", "菜单名称"),
        new("ja-JP", "entity.perm.menu.ecn.helpdoc.list", "ドキュメント", "Perm", "菜单名称"),
        new("zh-CN", "entity.perm.menu.ecn.helpdoc.list", "文档", "Perm", "菜单名称"),
        new("zh-HK", "entity.perm.menu.ecn.helpdoc.list", "文件", "Perm", "菜单名称"),

        new("en-US", "entity.perm.menu.ecn.helplicense.list", "License", "Perm", "菜单名称"),
        new("ja-JP", "entity.perm.menu.ecn.helplicense.list", "ライセンス", "Perm", "菜单名称"),
        new("zh-CN", "entity.perm.menu.ecn.helplicense.list", "许可", "Perm", "菜单名称"),
        new("zh-HK", "entity.perm.menu.ecn.helplicense.list", "許可", "Perm", "菜单名称"),

        new("en-US", "entity.perm.menu.ecn.helpabout.list", "Menu-About ECN data", "Perm", "菜单名称"),
        new("ja-JP", "entity.perm.menu.ecn.helpabout.list", "メニュー-概要", "Perm", "菜单名称"),
        new("zh-CN", "entity.perm.menu.ecn.helpabout.list", "菜单-关于设变数据", "Perm", "菜单名称"),
        new("zh-HK", "entity.perm.menu.ecn.helpabout.list", "選單-關於設變資料", "Perm", "菜单名称"),

        new("en-US", "entity.perm.menu.ecn.system.list", "Menu-System Info", "Perm", "菜单名称"),
        new("ja-JP", "entity.perm.menu.ecn.system.list", "システム情報", "Perm", "菜单名称"),
        new("zh-CN", "entity.perm.menu.ecn.system.list", "菜单-系统信息", "Perm", "菜单名称"),
        new("zh-HK", "entity.perm.menu.ecn.system.list", "選單-系統資訊", "Perm", "菜单名称"),

        new("en-US", "entity.perm.btn.ecn.system.reload", "Refresh system information", "Perm", "菜单名称"),
        new("ja-JP", "entity.perm.btn.ecn.system.reload", "システム情報を更新", "Perm", "菜单名称"),
        new("zh-CN", "entity.perm.btn.ecn.system.reload", "系统信息刷新", "Perm", "菜单名称"),
        new("zh-HK", "entity.perm.btn.ecn.system.reload", "系統資訊重新整理", "Perm", "菜单名称"),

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
            rows.Add(Row(item.LanguageCode, item.Key, item.Value, item.Module, item.Description, sort++));

        return rows;
    }

    /// <summary>
    /// 构造一条翻译种子。
    /// </summary>
    /// <param name="languageCode">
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
        string languageCode,
        string transKey,
        string transValue,
        string module,
        string description,
        int sortOrder) =>
        new()
        {
            LanguageCode = languageCode,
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
/// <param name="LanguageCode">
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
internal readonly record struct TaktEntityText(string LanguageCode, string Key, string Value, string Module, string Description);
