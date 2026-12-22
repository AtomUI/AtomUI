# SideNav Changelog

本文档记录 SideNav 控件级设计、API、主题契约、Token 和实现结构的变化。
它不替代仓库根目录 CHANGELOG.md，也不作为正式版本发布说明。

## 2026-12-21

- 新增 `SideNav.PopupMinWidth`，可统一设置折叠导航首层弹出菜单与级联子菜单的最小宽度。未设置时保留当前主题的宽度下限。

## 2026-12-19

- 折叠弹层的标题模板直接接收当前节点。容器继承父级数据上下文时，自定义节点仍显示自己的标题。

## 2026-12-18

- 自定义节点实现 `INavNode.SetParentNode`。内置节点通过集合维护只读父引用，移除时仅解除仍指向原父节点的引用。

## 2026-12-13

- API 迁移
  - 将 `NavNode.Children.Add(child)` 改为 `NavNode.Entries.Add(child)`，对象初始化器也改用 `Entries`。分组内的修改写入对应 `NavGroup.Entries`。只读 `Children` 保留索引和集合变更通知。
  - 删除 `NavNodeKey`，节点的 `ItemKey` 使用 `EntityKey`。自定义节点必须实现 `INavNode.UpdateParentNode`。内置节点由条目集合维护父链。
  - 普通 `DataTemplate` 可用于 `ItemTemplate`。行内项和弹层模板都接收节点，层级由 `Entries` 提供。
- 行为与实现
  - 修正 PrimeNG 和 Shadcn 深色导航及弹层中已选项禁用后文字接近背景色的问题。
  - 先选中后加入节点时补齐祖先标记。键盘漫游滚动到活动标题，钉住弹层跟随可用项。自动化区分选择、调用、原地展开和图标栏弹层。
  - 共享容器索引、指针提交、命令观察与资源释放。追加只观察新分支。选择回调使节点失效后不再执行其命令。

## 2026-12-07

- Docs
  - `SideNav` 从 `NavMenu` 拆分而来：`NavMenu` 的 `Inline` 模式成为 `SideNav`，`Horizontal` 模式成为 `TopNav`（见 [TopNav Changelog](../top-nav/changelog.md)），`Vertical` 模式没有替代控件，命令菜单使用 `Menu` / `MenuFlyout`。`NavMenu` 及其文档目录已删除，不提供兼容层。
  - 新建 `overview.md`、`implementation.md`、`item-activation-design.md`（由 NavMenu 的项激活事务设计改写，去掉三种模式的表述）、`semantic-part.md`、`token.md`。条目数据模型与导航弹层的正式说明由本目录维护，`TopNav` 文档只链接。
- API
  - 下表列出旧 API 到新 API 的对应关系。

    | `NavMenu`（旧） | `SideNav`（新） |
    | --- | --- |
    | `NavMenu` | `SideNav`（只保留原地展开一种子项呈现） |
    | `Mode`、`NavMenuMode` | 删除：`Inline` → `SideNav`，`Horizontal` → `TopNav`，`Vertical` → 无替代 |
    | `IsInlineCollapsed` | `IsCollapsed` |
    | `InlineCollapsedWidth` | 删除：宿主拥有宽度；`SideNavToken.InlineCollapsedWidth` Token 保留给宿主使用 |
    | `IsAccordionMode` | `IsAccordion` |
    | `DefaultOpenPaths` | `DefaultExpandedPaths`（只在首次加载时应用） |
    | `SelectedItem`、`DefaultSelectedPath` | 保留；选择不再展开祖先（见 Behavior） |
    | `NavMenuNodeSelected` / `NavMenuNodeSelectedEvent` | `NodeSelected` / `NodeSelectedEvent` |
    | `NavMenuItemClick` / `NavMenuItemClickEvent` | `ItemClick` / `ItemClickEvent` |
    | `NavMenuNodeSelectedEventArgs.NavMenuNode` | `NavNodeSelectedEventArgs.Node` |
    | `NavMenuItemClickEventArgs.NavMenuItem`（`INavMenuItem`） | `NavItemClickEventArgs.Node`（`INavNode`） |
    | `IsCollapsedTooltipEnabled` | 保留 |
    | `CollapsedTooltipPlacement`、`CollapsedTooltipShowDelay`、`CollapsedTooltipBetweenShowDelay` | 删除：改为在 `SideNav` 上设置 `ToolTip.Placement`、`ToolTip.ShowDelay`、`ToolTip.BetweenShowDelay` 附加属性；未设置时为右侧、400 ms、100 ms |
    | `ShouldUseOverlayPopup` | 删除：折叠弹层由 `FlyoutHost` 与 `Menu` 家族承载 |
    | `IsPopupPinnedOpen` | 保留，转发给顶层项的 `FlyoutHost`，只在折叠时生效 |
    | `Close()` | 删除；清空选择改为把 `SelectedItem` 设为 `null` |
    | `IsDarkStyle`、`IsItemBackgroundEnabled`、`IsMotionEnabled`、`Header`、`HeaderTemplate`、`Footer`、`FooterTemplate`、`ItemSpacing` | 保留 |
    | — | 新增 `IsNodeExpanded(INavNode)`、`SetNodeExpanded(INavNode, bool)` |
    | `INavMenu`、`INavMenuItem`、`INavMenuElement` | 删除 |
    | `BaseNavMenuItemHeader`、`InlineNavMenuItemHeader`、`HorizontalNavMenuItemHeader` | 删除；项标题是 internal 类型 |
    | `NavMenuPseudoClass`、`NavMenuItemPseudoClass` | `SideNavPseudoClass`：`:dark`、`:light`、`:collapsed`（替代 `:inline-collapsed`）、`:expanded`、`:toplevel`、`:selected`、`:selected-path`、`:keyboard-active`；`:inline-mode`、`:vertical-mode`、`:horizontal-mode`、`:separator` 删除，`:icon` 不再公开 |
    | `INavMenuEntry`、`INavMenuNode`、`NavMenuNode`、`NavMenuGroup`、`NavMenuDivider` | `INavEntry`、`INavNode`、`NavNode`、`NavGroup`、`NavDivider`（只改名，成员不变） |
    | `NavNodeKey` | 保留 |
    | Semantic Style `NavMenu*Style` | `SideNav*Style`（如 `SideNavItemStyle`、`SideNavSubMenuItemStyle`、`SideNavPopupRootStyle`） |
- Behavior
  - 选择不再展开祖先：赋值 `SelectedItem` 或应用 `DefaultSelectedPath` 只标记选中节点与祖先路径，不展开任何节点。`NavMenu` 在这两种情况下会打开选中节点的每个祖先。需要显示选中节点时，同时使用 `DefaultExpandedPaths` 或 `SetNodeExpanded`。
  - `NodeSelected` 由用户激活叶子、赋值 `SelectedItem` 和应用 `DefaultSelectedPath` 派发；`ItemClick` 只由用户激活派发，带子条目的节点被指针激活时也派发。
  - `DefaultSelectedPath` 与 `NavMenu` 相同，在每次加载且没有选择时应用；`DefaultExpandedPaths` 只在首次加载时应用一次。因此清空选择后重新加载，默认选择会恢复并再次派发 `NodeSelected`。
  - 折叠是样式变化：不重建容器、不缓存或回放展开路径；折叠期间被隐藏的子项让出节点图标，供弹层显示。
  - 控件不再设置或强制自身 `Width` / `MinWidth`，也不播放宽度动画；宿主（如 `Border`）拥有宽度与宽度过渡。
  - 折叠时顶层项的子条目由 `FlyoutHost` 打开的级联导航弹层（`NavFlyout`，`MenuFlyout` 子类）呈现，悬停打开与关闭延时 400 ms；控件不创建 `Popup`、不订阅全局输入、不实现悬停计时器。
  - 弹层中带子条目的节点只打开子菜单，不执行命令、不派发 `ItemClick`。
  - 键盘：整个控件是一个 Tab 停靠点；Up / Down / Home / End 移动，Right / Left 展开、收起或回到父节点，Enter / Space 激活。自动化控件类型为列表，不再是菜单。
- Theme
  - 主题拆为 `SideNavTheme`、`SideNavItemTheme`（嵌套项与带 `PART_FlyoutHost` 的顶层项两个模板）、`SideNavItemHeaderTheme`、`SideNavGroupItemTheme`、`SideNavDividerItemTheme`；Vertical / Horizontal 模板、`PART_Popup`、`PART_PopupFrame`、`PART_HorizontalLine`、`PART_ActiveIndicator` 不再属于本控件。
  - Semantic Part：`SideNav` 声明 `item`、`itemIcon`、`itemContent`、`itemTitle`、`list`、`subMenu.*` 与 `popup.root`，`Since` 为 `6.3.4`。`subMenu.*` 同时覆盖原地嵌套项与折叠弹层中的项。`ContractType` 相对 `NavMenu`（`Since` 为 `6.2.0`）的变化：`item` 由 `HeaderedSelectingItemsControl` 变为 `HeaderedItemsControl`，`subMenu.item` 变为 `ItemsControl`，`popup.root` 由 `Border` 变为 `Control`。
- Token
  - `NavMenuToken` 拆为 `SideNavToken`、`TopNavToken` 与 `NavFlyoutPresenterToken`；三套设计语言的 `NavMenuTokenRule` 对应拆分。
  - 弹层 Token（`MenuPopupBg`、`DarkMenuPopupBg`、`MenuPopupShadows`、`MenuPopupContentPadding`、`MenuPopupMinWidth`、`MenuPopupMaxWidth`、`MenuPopupMaxHeight`、`TopLevelItemPopupMarginToAnchor`、`SubMenuItemBorderRadius`）移到 `NavFlyoutPresenterToken`，后者的 owner 是新的 public sealed 类型 `NavFlyoutPresenter`。
  - 横向导航 Token（`MenuHorizontalHeight`、`Horizontal*`、`ActiveBar*`、`IconMargin`）移到 `TopNavToken`。
  - 删除保留 Token `CollapsedWidth` 与 `MenuSubMenuBg`（没有读取者）。
  - `InlineCollapsedWidth` 保留在 `SideNavToken`，标记为 `[ReservedToken]`：没有 SideNav 主题读取它，宿主用它作为折叠宽度。
