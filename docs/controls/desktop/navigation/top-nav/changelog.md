# TopNav Changelog

本文档记录 TopNav 控件级设计、API、主题契约、Token 和实现结构的变化。
它不替代仓库根目录 CHANGELOG.md，也不作为正式版本发布说明。

## 2026-12-19

- 修复导航弹层中的自定义节点可能显示父项标题的问题。模板取值规则见 [SideNav 的弹层实现](../side-nav/implementation.md#6-生命周期与模板接入)。

## 2026-12-18

- 将 `MenuHorizontalHeight` 改为 `Height`，继续表示项所在行的最小高度。控件自身的 `Height` 仍由布局决定。
- 下列键去掉 `Horizontal` 前缀，分别为 `ItemHoverBg`、`ItemSelectedColor`、`ItemSelectedBg`、`ActiveBarColor`、`ItemBorderRadius`、`ItemMargin` 和 `LineHeight`。悬停前景仍用 `ItemHoverColor`。自定义主题和资源引用需使用新键。

## 2026-12-13

- API 迁移
  - 共享条目模型改用 `Entries` 写入，节点键统一为 `EntityKey`。详见 [SideNav 迁移说明](../side-nav/changelog.md#2026-12-13)。
  - 移除未被控件消费的 `HorizontalItemHoverColor`，使用 `ItemHoverColor`。保留各设计语言原有的选中背景和指示条差异。
- 行为与实现
  - 修正 PrimeNG 和 Shadcn 深色导航及弹层中已选项禁用后文字接近背景色的问题。
  - 动态子项变更更新对应入口，先选中后插入也能标出祖先路径。钉住的入口失效时重新选择可用项。
  - 弹层支持动态标题模板和导航作用域资源。自动化提供单选、调用、展开和收起。指示条缩放由主题绑定。
  - Gallery 的数据源示例可移除和恢复默认选中的子项。

## 2026-12-07

- Docs
  - `TopNav` 从 `NavMenu` 拆分而来：`NavMenu` 的 `Horizontal` 模式成为 `TopNav`，`Inline` 模式成为 `SideNav`（见 [SideNav Changelog](../side-nav/changelog.md)），`Vertical` 模式没有替代控件，命令菜单使用 `Menu` / `MenuFlyout`。`NavMenu` 已删除，不提供兼容层。
  - 新建 `overview.md`、`implementation.md`、`semantic-part.md`、`token.md`。项激活事务、条目数据模型与导航弹层的正式说明由 `side-nav/` 维护。
- API
  - 下表列出旧 API 到新 API 的对应关系。

    | `NavMenu`（旧，`Mode=Horizontal`） | `TopNav`（新） |
    | --- | --- |
    | `NavMenu` + `Mode="Horizontal"` | `TopNav`（只生成顶层容器） |
    | `Mode`、`NavMenuMode` | 删除 |
    | `SelectedItem`、`DefaultSelectedPath` | 保留；选择不再打开祖先弹层（见 Behavior） |
    | `NavMenuNodeSelected` / `NavMenuNodeSelectedEvent` | `NodeSelected` / `NodeSelectedEvent` |
    | `NavMenuItemClick` / `NavMenuItemClickEvent` | `ItemClick` / `ItemClickEvent` |
    | `NavMenuNodeSelectedEventArgs.NavMenuNode` | `NavNodeSelectedEventArgs.Node` |
    | `NavMenuItemClickEventArgs.NavMenuItem`（`INavMenuItem`） | `NavItemClickEventArgs.Node`（`INavNode`） |
    | `IsDarkStyle`、`IsMotionEnabled` | 保留 |
    | `IsPopupPinnedOpen` | 保留，转发给顶层项的 `FlyoutHost` |
    | `Header`、`HeaderTemplate`、`Footer`、`FooterTemplate` | 删除：`TopNav` 没有左右停靠区，需要时由外部布局放在行两侧 |
    | `ItemSpacing` | 删除：项间距来自 `HorizontalItemMargin` Token |
    | `IsItemBackgroundEnabled`、`IsAccordionMode`、`DefaultOpenPaths`、`IsInlineCollapsed`、`InlineCollapsedWidth`、折叠提示相关属性 | 删除：只对原 `Inline` 模式有意义，见 `SideNav` |
    | `ShouldUseOverlayPopup` | 删除：弹层由 `FlyoutHost` 与 `Menu` 家族承载 |
    | `Close()` | 删除 |
    | `INavMenu`、`INavMenuItem`、`INavMenuElement`、`HorizontalNavMenuItemHeader`、`BaseNavMenuItemHeader` | 删除；项是 internal 类型 |
    | `NavMenuPseudoClass`、`NavMenuItemPseudoClass` | `TopNavPseudoClass`：`:dark`、`:light`、`:selected`、`:selected-path`、`:keyboard-active`、`:open`；`:horizontal-mode`、`:toplevel` 等删除 |
    | 条目类型 `INavMenuEntry`、`INavMenuNode`、`NavMenuNode`、`NavMenuGroup`、`NavMenuDivider` | `INavEntry`、`INavNode`、`NavNode`、`NavGroup`、`NavDivider`（只改名） |
    | `NavNodeKey` | 保留 |
    | Semantic Style `NavMenu*Style` | `TopNav*Style`（如 `TopNavItemStyle`、`TopNavSubMenuItemStyle`、`TopNavPopupRootStyle`） |
- Behavior
  - 选择不再打开祖先：赋值 `SelectedItem` 或应用 `DefaultSelectedPath` 只标记选中节点所在的顶层项，不打开弹层。`NavMenu` 在这两种情况下会打开选中节点的每个祖先子菜单。
  - `NodeSelected` 由用户激活叶子（行内或弹层中）、赋值 `SelectedItem` 和应用 `DefaultSelectedPath` 派发；`ItemClick` 只由用户激活派发，被指针激活的带子条目顶层项也派发。
  - 根层 `NavGroup` 被展平：其条目作为行内顶层项，标题不显示。
  - 弹层由项模板中的 `FlyoutHost` 在项下方打开，悬停延时 400 ms，宽度不小于该项，首次打开时创建；控件不创建 `Popup`、不订阅全局输入、不实现悬停计时器。第一层弹层向下滑入。
  - 弹层中带子条目的节点只打开子菜单，不执行命令、不派发 `ItemClick`。
  - 键盘：Right / Left 在顶层项之间移动并循环；Down、Enter、Space 打开父项弹层并把焦点移入，Enter / Space 激活叶子，焦点在控件上时 Escape 关闭弹层；弹层内按键属于 `Menu` 家族，键盘打开的弹层关闭后焦点回到该项。`NavMenu` 横向模式中叶子上的 Down（移到下一项）与 Up（移到上一项）不再提供。
  - 不提供溢出折叠。
- Theme
  - 主题为 `TopNavTheme`、`TopNavItemTheme`、`TopNavGroupItemTheme`、`TopNavDividerItemTheme`；`PART_HorizontalLine`、`PART_ActiveIndicator` 保留，项的弹层由 `PART_FlyoutHost` 承载。
  - Semantic Part：`TopNav` 声明 `item`、`itemIcon`、`itemContent`、`subMenu.item`、`subMenu.itemIcon`、`subMenu.itemContent`、`subMenu.itemTitle`、`subMenu.list`、`popup.root`，`Since` 为 `6.3.4`；顶层 `itemTitle` / `list` 不再声明。一级 Part 不再命中弹层内容。`item` 的 `ContractType` 为 `TemplatedControl`，`subMenu.item` 为 `MenuItem`，`popup.root` 为 `Control`。
- Token
  - `NavMenuToken` 的横向导航部分（`MenuHorizontalHeight`、`HorizontalItemSelectedColor`、`HorizontalItemSelectedBg`、`HorizontalItemHoverBg`、`HorizontalItemHoverColor`、`HorizontalActiveBarColor`、`HorizontalItemMargin`、`HorizontalItemBorderRadius`、`HorizontalLineHeight`、`ActiveBarScaleX`、`ActiveBarHeight`、`IconMargin`）与行内项需要的颜色进入 `TopNavToken`；弹层 Token 进入 `NavFlyoutPresenterToken`（见 [SideNav Token 设计第 7 节](../side-nav/token.md#7-navflyoutpresentertoken)）。
