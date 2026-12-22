# SideNav 桌面版架构设计

本文档定义 `AtomUI.Desktop.Controls.SideNav` 桌面版的设计定位、公共契约、导航状态模型、视觉主题关系和兼容边界。通用控件研发约束见 [控件研发标准](../../../../engineering/development/control-development-guidelines.md)，内部实现原理见 [SideNav 桌面版实现原理](implementation.md)，项激活的提交契约见 [SideNav 项激活事务设计](item-activation-design.md)，Semantic Part 契约见 [SideNav Semantic Part 契约](semantic-part.md)，Token 设计见 [SideNav Token 设计](token.md)，设计和契约变化记录见 [SideNav Changelog](changelog.md)。

顶部导航 `TopNav` 与本控件共用条目数据模型、选择状态、项激活事务和导航弹层，其差异见 [TopNav 桌面版架构设计](../top-nav/overview.md)。条目数据模型（第 8.1 节）与导航弹层（[实现原理第 5.3 节](implementation.md#53-导航弹层)）的正式契约由本控件文档维护，`TopNav` 文档只链接。

## 1. 控件定位

| 项 | 值 |
| --- | --- |
| NuGet 包 | `AtomUI.Desktop.Controls` |
| .NET 命名空间 | `AtomUI.Desktop.Controls` |
| AXAML 命名空间 | `https://atomui.net` |
| Gallery 页面 | `controlgallery/AtomUIGallery/ShowCases/Navigation/Nav`（与 `TopNav` 示例同页） |
| 控件状态 | Stable |

`SideNav` 是 AtomUI 桌面导航体系中的侧边导航控件，用于表达应用页面、模块或功能入口之间的层级关系。它以树形条目为数据模型，带子条目的节点只在原地展开：子项显示在父项标题下方。

`SideNav` 的职责是生成条目容器、维护展开状态和选择状态、执行项激活事务、绘制导航视觉，并在折叠为图标栏时通过级联导航弹层呈现顶层节点的子条目。它不负责：

- 路由切换、页面生命周期、权限过滤、数据懒加载和业务命令编排；业务导航通过节点 `Command`、`NodeSelected`、`ItemClick` 或外部 ViewModel 处理。
- 弹层交互。折叠态的级联弹层、悬停延时、窗口失活关闭和弹层滚动属于 `Menu` 家族；`SideNav` 不创建 `Popup`、不订阅全局输入、不实现悬停计时器。
- “纵向排列 + 侧向弹出”的命令菜单形态。该形态使用 `Menu` / `MenuFlyout`。

条目通过两种方式提供：直接放入 `SideNav.Items`，或通过 `ItemsSource` 绑定 `INavEntry` 集合。

## 2. 设计语言

`SideNav` 表达“层级入口 + 当前路径”的导航语义。用户通过文字、图标、缩进、选中态、悬浮态和展开状态理解当前位置、可进入的下级路径以及层级关系。

| 形态 | 语义 | 典型场景 |
| --- | --- | --- |
| 展开（`IsCollapsed=false`） | 子条目在父项下方原地展开，呈现完整层级。 | 管理后台侧栏主导航、模块导航。 |
| 折叠（`IsCollapsed=true`） | 图标栏：顶层项只显示图标或标题首字符，子条目通过级联弹层呈现。 | 窄侧栏、需要让出内容区宽度的工作区。 |

折叠是同一控件的样式变化，不是第二种导航形态：容器、展开状态和选择状态都保持不变。

Light 与 Dark 不是简单反色。Dark 样式有独立的根背景、子项背景、选中背景和文字颜色 Token（见 [Token 设计](token.md)）。

`IsItemBackgroundEnabled` 控制子项背景块模型：开启时，展开节点的子项区域使用 `SubMenuItemBg` / `DarkSubMenuItemBg` 形成连续层级背景；关闭时该区域透明，但标题文字颜色、选中路径颜色和交互状态保持。

## 3. API 与契约模型

### 3.1 控件 API

| API | 类型 | 语义 |
| --- | --- | --- |
| `ItemTemplate` | `IDataTemplate?` | 标题模板，接收当前 `INavNode`。节点的 `HeaderTemplate` 优先，两者均为空时显示 `Header`。同样适用于弹层。 |
| `SelectedItem` | `INavNode?` | 已提交的选择，双向绑定入口（第 4.3 节）。 |
| `DefaultSelectedPath` | `TreeNodePath?` | 每次加载且 `SelectedItem` 为空时选中的路径。路径段按节点 `ItemKey` 从顶层逐级匹配，完全匹配才选中。 |
| `DefaultExpandedPaths` | `IList<TreeNodePath>?` | 首次加载时展开的路径集合；路径上每个节点（含最后一个）都展开，不完全匹配的路径停在最后匹配的节点。之后的加载和值变化不生效。 |
| `IsAccordion` | `bool` | 顶层节点互斥展开：展开一个顶层节点会收起其他顶层节点，嵌套节点不受影响；开启时收起全部顶层节点。默认 `false`。 |
| `IsCollapsed` | `bool` | 图标栏状态，默认 `false`（第 4.4 节）。 |
| `IsCollapsedTooltipEnabled` | `bool` | 折叠时无子条目的顶层项是否显示提示，默认 `true`。 |
| `IsDarkStyle` | `bool` | 使用 Dark Token 绘制控件与弹层。 |
| `IsItemBackgroundEnabled` | `bool` | 子项背景块模型，默认 `true`。 |
| `IsMotionEnabled` | `bool` | 展开收起与颜色过渡动效；未设置时由主题取 `EnableMotion` Token。 |
| `CollapseMotion` / `ExpandMotion` | `AbstractMotion?` | 折叠为图标栏与展开时的宽度动效；主题取设计语言的 `SideNavCollapse` / `SideNavExpand` 槽位，`null` 表示立即到位（第 4.4、5.2 节）。 |
| `SubMenuOpenMotion` / `SubMenuCloseMotion` | `AbstractMotion?` | 子项列表展开与收起的动效；主题取 `InlineExpand` / `InlineCollapse` 槽位，`null` 表示立即到位。 |
| `Header` / `HeaderTemplate` | `object?` / `IDataTemplate?` | 条目区上方的固定内容，为 `null` 时不占位。 |
| `Footer` / `FooterTemplate` | `object?` / `IDataTemplate?` | 条目区下方的固定内容，为 `null` 时不占位；折叠时隐藏。 |
| `ItemSpacing` | `double` | 顶层项之间、每个展开节点与分组内各项之间的间距；未设置时取 `VerticalItemsPanelSpacing` Token。该属性向子容器继承。 |
| `PopupMinWidth` | `double` | 折叠时首层弹出菜单和各级子菜单的最小宽度，单位为 DIP。接受非负有限值，默认取 `NavFlyoutPresenterToken.MenuPopupMinWidth`。 |
| `IsPopupPinnedOpen` | `bool` | 折叠时让一个顶层项的弹层保持打开，供 Gallery 语义预览检查弹层部件（第 6 节）。 |
| `IsNodeExpanded(INavNode)` | method | 返回节点是否展开，与容器是否存在无关。 |
| `SetNodeExpanded(INavNode, bool)` | method | 展开或收起节点；状态在容器不存在时也保留，后创建的容器读取它。`IsAccordion` 为真时展开顶层节点会收起其他顶层节点。 |

### 3.2 事件

| 事件 | 参数 | 语义 |
| --- | --- | --- |
| `NodeSelected` | `NavNodeSelectedEventArgs`（`Node`） | 提交选择后、`SelectedItem` 仍指向该节点时派发：用户激活叶子节点、赋值 `SelectedItem`、应用 `DefaultSelectedPath`。再次激活已选中节点、赋值 `null`、或属性通知后 `SelectedItem` 已被改写时不派发。 |
| `ItemClick` | `NavItemClickEventArgs`（`Node`） | 每次用户激活节点、在节点命令执行之后派发。叶子节点跟在选择与 `NodeSelected` 之后；带子条目的节点跟在展开切换（折叠时为打开弹层）之后，选择不变。 |

两个事件都是冒泡路由事件。程序化选择（`SelectedItem`、`DefaultSelectedPath`）只派发 `NodeSelected`，不执行节点命令，也不派发 `ItemClick`。完整顺序见 [项激活事务设计](item-activation-design.md)。

### 3.3 条目 API

条目数据模型位于 `src/AtomUI.Desktop.Controls/Nav/`，由 `SideNav` 与 `TopNav` 共用，正式契约见第 8.1 节。

| API | 类型 | 语义 |
| --- | --- | --- |
| `INavEntry` | interface | 有序条目的共同标记契约，不带选择、命令或路径语义；不是自定义容器注册点。 |
| `INavNode` | interface | 可交互导航节点：`Header`、`HeaderTemplate`、`Tooltip`、`IsTooltipEnabled`、`ItemKey`、`Icon`、`IsEnabled`、`IsDanger`、`Command`、`CommandParameter`、`Entries`、`Children`。 |
| `NavNode` | class | 内置节点；`Entries` 是唯一有序可写的子条目集合，也是 XAML content 属性。 |
| `NavGroup` | class | 带标题的透明结构分组：`Header`、`HeaderTemplate`、`Entries`。 |
| `NavDivider` | class | 不可交互的分隔线。 |
| `EntityKey` | struct | `ItemKey` 的键类型，键文本用于匹配路径段。 |

### 3.4 伪类与模板部件

`SideNavPseudoClass` 是公开的伪类名称常量：控件上的 `:dark`、`:light`、`:collapsed`，项容器上的 `:expanded`、`:toplevel`、`:selected`、`:selected-path`、`:keyboard-active`。项容器与项标题是 internal 类型，伪类只用于主题 selector，不作为应用可直接定位的类型契约。

稳定 template part：

| Template Part | 所在模板 | 职责 |
| --- | --- | --- |
| `PART_HeaderPresenter` | `SideNav` | 固定头部；内容为空时折叠。 |
| `PART_ItemsPresenter` | `SideNav` | 承载顶层条目容器，位于滚动区内。 |
| `PART_FooterPresenter` | `SideNav` | 固定尾部；内容为空或折叠时隐藏。 |
| `PART_Header` | 项容器 | 项标题，承载图标、文字、箭头和交互视觉。 |
| `PART_FlyoutHost` | 顶层项容器 | 折叠时打开导航弹层的 `FlyoutHost`，只存在于顶层项模板。 |
| `PART_ChildItemsViewport` | 项容器 | 子项展开收起的 `ContentViewport`。 |
| `PART_ChildItemsFrame` | 项容器 | 子项背景块。 |

### 3.5 Semantic Part 契约摘要

`SideNav` 是唯一 public owner，声明 `root`（隐式）与 11 个键路径：一级 `item`、`itemIcon`、`itemContent`、`itemTitle`、`list`，嵌套层级 `subMenu.item`、`subMenu.itemIcon`、`subMenu.itemContent`、`subMenu.itemTitle`、`subMenu.list`，以及 `popup.root`。`item*` 是第一层条目（含顶层分组内的项），`subMenu.*` 是第一层以下的条目，既包括原地展开的嵌套项，也包括折叠时弹层中的项；`popup.root` 是折叠时每个弹层（含级联子弹层）的框体。完整定义见 [SideNav Semantic Part 契约](semantic-part.md)。

## 4. 行为与状态模型

可先绑定 `SelectedItem` 再加入数据。节点随后接入树时，控件会补齐已显示祖先的选中标记，保持子菜单开合状态，也不会重复派发 `NodeSelected`。删除、替换或重置集合后，已离开树的选择会清空。节点按实例区分，重新加入同键节点不会自动恢复选择。

钉住弹层时，原入口被禁用、移除或失去全部子项后，控件会按显示顺序选出可用入口。没有候选项时关闭弹层，出现候选项后恢复钉住。

### 4.1 状态 owner

| 状态 | 语义 | Owner | 公开性 |
| --- | --- | --- | --- |
| Selected / selected path | 已提交选择及其祖先路径。 | 控件内按节点保存的选择状态。 | `SelectedItem` |
| Expanded | 节点是否展开。 | 控件内按节点保存的展开状态。 | `IsNodeExpanded`、`SetNodeExpanded` |
| Keyboard active | 键盘漫游的当前节点。 | 键盘导航。 | 否 |
| Press candidate / pointer hold | 激活事务的待提交项及其按住视觉。 | 指针激活事务。 | 否 |
| Collapsed | 图标栏状态。 | `IsCollapsed`。 | 是 |

选择和展开都按节点保存，不按容器保存：容器在准备时读取当前状态，回收或重新生成容器不会丢失状态，也不需要按路径回放。

### 4.2 展开

- `DefaultExpandedPaths`、`SetNodeExpanded`、自动化展开与收起以及用户操作（合法释放带子条目的项、键盘 Right/Left/Enter/Space）改变展开状态。
- 展开与收起在子项视口上播放 `SubMenuOpenMotion` / `SubMenuCloseMotion`（默认取 `InlineExpand` / `InlineCollapse` 槽位，与 `Collapse`、`Expander`、`TreeView` 一致），`IsMotionEnabled=false` 或动效为 `null` 时立即到达终态；`DefaultExpandedPaths` 的初始展开不播放动效。
- 条目变化移除节点时，被移除节点的展开记录随之清理。

### 4.3 选择

- 选择不展开任何节点：赋值 `SelectedItem` 或应用 `DefaultSelectedPath` 只标记选中节点及其祖先路径（祖先收起时同样带 `:selected-path`），不展开祖先，也不创建容器。展开只来自 `DefaultExpandedPaths`、`SetNodeExpanded` 和用户操作。
- `SelectedItem` 优先于 `DefaultSelectedPath`；`DefaultSelectedPath` 在每次加载且无选择时应用。
- 条目变化把已选节点移出导航时，`SelectedItem` 回到 `null`。
- `SelectedItem` 赋值不校验节点是否属于本控件；不在条目树中的节点同样被记录并派发 `NodeSelected`，但没有容器显示它。
- 项标记在属性观察者运行前更新；观察者在属性通知中改选其他节点时，事件留给更新后的选择。

### 4.4 折叠（图标栏）

`IsCollapsed=true` 是样式变化：

- 顶层项标题只显示图标（`CollapsedIconSize`）或无图标时标题首字符（节点 `Header` 文本去掉首尾空白后的第一个文本元素，代理对与组合字符不被拆开，跟随 `Header` 变化），标题和箭头立即收起；子项视口隐藏；根层分组标题隐藏；`Footer` 隐藏，`Header` 保持可见。
- 折叠与展开播放 `CollapseMotion` / `ExpandMotion`。定义为 `NavigationRailMotion` 时：`FoldsOpenLists` 为真则已展开的子项列表随宽度一起以子项动效收起、展开时恢复（同 rc-menu），为假则立即隐藏与显示；`TitleMotion` 在展开时作用于顶层项标题与箭头。
- 容器不重建，各节点的展开状态保留；重新展开时已展开的节点自然恢复。
- 带子条目的顶层项通过其 `PART_FlyoutHost` 在右侧打开级联导航弹层，内容是该节点的子条目树。弹层在首次打开时才创建；指针悬停打开与离开关闭都有 400 ms 延时，由 `FlyoutHost` 执行。
- 被隐藏的子项在折叠期间释放节点图标：`PathIcon` 只能有一个视觉父级，弹层项需要显示同一图标。子项列表收起动效播放期间保留图标，结束（或该顶层项先创建弹层）后才释放；展开前弹层先归还图标，展开后子项重新显示。
- 无子条目的顶层项在 `IsCollapsedTooltipEnabled=true` 时显示提示：节点 `Tooltip`，未设置时回退到 `Header`；节点 `IsTooltipEnabled=false` 时不显示。提示默认放置在右侧，显示延时 400 ms，连续提示切换窗口 100 ms。在 `SideNav` 上设置 AtomUI 的 `ToolTip.Placement`、`ToolTip.ShowDelay`、`ToolTip.BetweenShowDelay` 附加属性（XAML 中写作 `atom:ToolTip.Placement` 等）即替换对应的值，例如 `<atom:SideNav IsCollapsed="True" atom:ToolTip.Placement="Bottom" atom:ToolTip.ShowDelay="200" />`；未设置的属性保持上述默认值，清除后恢复默认值。这三个值只作用于折叠态提示。

### 4.5 交互状态

- 指针：所有项共用项激活事务，按下只准备，合法释放才提交；详见 [项激活事务设计](item-activation-design.md)。
- 键盘：整个控件是一个 Tab 停靠点并自己持有焦点。Up / Down 在可见可用节点间移动并循环，Home / End 到首尾，滚动区会将活动项标题带入视口；Right 展开，Left 收起已展开节点或回到父节点；Enter / Space 按指针合法释放的方式激活。RTL 布局下 Left / Right 互换。折叠时只有图标栏节点可见：Right / Enter / Space 对带子条目的节点只打开弹层并把焦点移入，Enter / Space 激活叶子，Left 被消费但无效果，Escape 关闭打开的弹层；弹层内的按键属于 `Menu` 家族，键盘打开的弹层关闭后焦点回到该项。
- 焦点描边：键盘焦点可见时（导航键被处理，或通过 Tab / 方向导航获得焦点），描边画在 active 项标题上，没有 active 项时画在控件自身；指针按下、控件失焦和 detach 时隐藏。
- `Disabled` 由节点 `IsEnabled`、节点命令 `CanExecute` 和祖先的禁用状态共同决定；禁用项不参与键盘漫游，也不能被激活。
- 自动化提供单选列表、列表项选择和叶子调用。展开状态下的父项控制子项列表，图标栏上的父项只开关弹层。查询选择仅返回已经生成的项，不触发展开。

### 4.6 结构条目

分组和分隔线不产生选择、键盘 active、展开、`ItemKey` 或命令。分组中的节点以最近的节点祖先为 `ParentNode`；分组不增加层级，也不进入 `TreeNodePath`。

## 5. 视觉与主题模型

### 5.1 主题分层

| 主题文件 | 职责 |
| --- | --- |
| `SideNav/Themes/SideNavTheme.axaml` | 根模板：固定 Header、滚动条目区、固定 Footer；根背景、内边距、Dark 背景与折叠时的拉伸和 Footer 隐藏。 |
| `SideNav/Themes/SideNavItemTheme.axaml` | 项容器模板：嵌套项模板与带 `FlyoutHost` 的顶层项模板，子项视口、子项背景块、弹层宿主设置。 |
| `SideNav/Themes/SideNavItemHeaderTheme.axaml` | 项标题：文字、图标、缩进、箭头旋转、hover / selected / selected path / pointer hold / keyboard active / danger / disabled 视觉，折叠时的图标与首字符。 |
| `SideNav/Themes/SideNavGroupItemTheme.axaml` | 分组标题与分组列表；折叠时根层分组标题隐藏。 |
| `SideNav/Themes/SideNavDividerItemTheme.axaml` | 横向分隔线。 |
| `Nav/Flyout/Themes/NavFlyoutPresenterTheme.axaml`、`NavFlyoutItemTheme.axaml` | 折叠弹层的导航外观，与 `TopNav` 共用（[实现原理第 5.3 节](implementation.md#53-导航弹层)）。 |

主题映射规则：

- 根背景使用 `ItemBg`，Dark 根背景使用 `DarkMenuBg`。
- 标题默认背景透明，hover / selected / pointer hold / keyboard active 背景由标题状态控制；子项背景块是独立职责，不与标题背景混用一个 selector。
- Pointer hold 使用 `ItemPressedBg`（Dark 使用 `DarkItemPressedBg`）且不改变文字颜色；三套设计语言都把它派生为 selected 背景（`ItemSelectedBg` / `DarkItemSelectedBg`），因此按住时背景与选中一致。keyboard active 使用 `ItemActiveBg`（Dark 使用 `DarkItemHoverBg`）。两者优先级都低于真实 selected，互不覆盖。
- 危险项（节点 `IsDanger=true`）：文字 `DangerItemColor`，未选中时悬浮文字 `DangerItemHoverColor`，按住背景 `DangerItemActiveBg`，选中文字与背景 `DangerItemSelectedColor` / `DangerItemSelectedBg`；Dark 使用对应 `DarkDanger*` Token；禁用视觉优先。
- 弹层使用 `NavFlyoutPresenterToken`，不使用 `SideNavToken`。

### 5.2 宽度与宿主

宽度行为对齐 antd 内联菜单：菜单自身 `width: 100%`，`inlineCollapsed` 时宽度为 `collapsedWidth` 并带宽度过渡；应用只切换 `inlineCollapsed`，不写宽度动画。

- `SideNav` 默认水平拉伸，展开时填满布局给出的宽度；对齐方式不随折叠切换。
- 折叠时模板根部的 `SideNavCollapseFrame` 把绘制的导航收窄到 `SideNavToken.InlineCollapsedWidth`，靠起始边。拉伸的导航在原布局槽内收窄，槽本身不变；其他对齐方式的导航把收窄中的宽度作为期望宽度报告给布局，周围布局随之移动。
- 宽度变化由 `CollapseMotion` / `ExpandMotion` 驱动：`SideNavCollapseFrame` 实现 `IMotionLayout`，动效的 `Collapse(Direction.Right)` / `Expand(Direction.Right)` 布局轨道收窄到图标栏宽度或恢复。动效关闭或为 `null` 时立即到位。控件从不设置自身 `Width` / `MinWidth`。
- 各设计语言的默认值：AntDesign 宽度 `MotionDurationSlow`、`cubic-bezier(0.2, 0, 0, 1)`，子项列表随之收起与展开，展开时标题以 `MotionDurationSlow`、`MotionEaseInOut` 淡入；PrimeNG 宽度取 `StateTransitionDuration`（PrimeUIX `transition.duration`，Aura、Lara 为 0.2s，Nora 为 0）与 CSS `ease`，其余同 AntDesign；Shadcn 宽度 200 ms 线性，子项列表立即隐藏，标题不淡入（同 shadcn/ui Sidebar 的图标模式）。
- 应用给 `SideNav` 一个普通容器提供展开宽度，再切换 `IsCollapsed`。

```xml
<Border Width="256" HorizontalAlignment="Left">
    <atom:SideNav ItemsSource="{Binding Entries}"
                  SelectedItem="{Binding Current}"
                  PopupMinWidth="240"
                  IsCollapsed="{Binding IsSidebarCollapsed}" />
</Border>
```

示例中的弹出菜单至少宽 240 DIP，长标题仍可撑宽菜单。`PopupMinWidth` 不改变图标栏和展开侧栏的宽度。如果自定义标题用 `Grid` 分两列排列文字和标签，可设置 `ColumnSpacing="8"` 保留列间距。

需要让出内容区宽度的外壳（如 antd 的 `Layout.Sider`）自己拥有并动画侧栏窗格宽度，折叠宽度读取 `InlineCollapsedWidth`；Gallery 外壳 `GalleryShellView` 以这种方式拥有侧栏宽度（见 [Shell 与平台集成](https://github.com/AtomUI/AtomUI.GalleryKit/blob/release/6.0/docs/modules/desktop/shell-and-platform.md)）。

### 5.3 动效

- 子项展开收起：内容视口的高度与透明度共用同一进度，反转从当前呈现值接续；共享机制见 [内容展开与收起动效设计](../../../../architecture/systems/control-infrastructure/content-expansion.md)。
- 折叠弹层：`NavigationMenuOpen` / `NavigationMenuClose`，按 placement 与 RTL 原点规则使用 ZoomBig、`MotionDurationMid`。规格见 [弹层组件动效架构](../../../../architecture/systems/motion/popup-motion.md) 与 [组件规格矩阵](../../../../architecture/systems/motion/built-in-motion.md#弹层组件选择)。
- 标题背景过渡使用 `StateTransitionDurationSlow`，文字颜色与箭头旋转使用 `StateTransitionDuration`；hover 灰在按下后平滑进入按住背景，释放时才提交选择。

## 6. 控件家族或集成关系

- `TopNav`：共用条目数据模型、选择状态、项激活、键盘焦点状态和导航弹层；不共用控件基类，两者之间没有按形态分支的代码。
- `Menu` 家族：折叠弹层是 `MenuFlyout` 的导航子类 `NavFlyout`，由 `FlyoutHost` 打开；级联、悬停延时、窗口失活关闭、弹层滚动和弹层内键盘行为都属于 `Menu` 家族。
- Popup 钉住打开：`IsPopupPinnedOpen` 是弹层家族共用的公开契约（[Popup 钉住打开设计](../../other/popup/popup-pinned-open-design.md)）。`SideNav` 只在折叠时生效：保留已打开或已钉住的弹层，否则由第一个可用且带子条目的顶层项打开并钉住；值转发给该项的 `FlyoutHost`。
- Resource Host：`NavNode` 与 `NavGroup` 使用 scoped resource-host generator，节点 `Header`、`Tooltip` 等动态资源跟随当前控件资源域，容器回收时释放。
- Gallery：Nav ShowCase 展示展开、手风琴、折叠（宿主 `Border` 拥有宽度）、Dark、ItemsSource、默认选中与展开路径、Header/Footer、分组与分隔线、Semantic Part 预览。

`SideNav` 不实现 Form、CompactSpace 或 Button 家族接口。

## 7. 兼容性不变量

- `SideNav` 不设置、强制或动画自身 `Width` / `MinWidth`。
- 折叠不重建容器、不清除展开或选择状态、不回放路径。
- 选择不展开祖先；展开不改变选择。
- `SelectedItem` 优先于 `DefaultSelectedPath`；默认路径不依赖固定时间延迟。
- `NodeSelected` 开始派发时 `SelectedItem` 必须是事件节点；用户激活的叶子提交顺序为选择、`NodeSelected`、节点命令、`ItemClick`，`NodeSelected` 处理器改写选择后原节点的命令与 `ItemClick` 不再执行。
- 程序化选择不执行节点命令，不派发 `ItemClick`。
- 键盘 active 与 pointer hold 不进入公共 API，不改变 `SelectedItem`。
- 控件不创建 `Popup`、不订阅全局输入、不实现悬停计时器；导航弹层在首次打开时创建。
- `IsAccordion` 只影响顶层展开互斥，不改变选择。
- `IsItemBackgroundEnabled=false` 只关闭子项背景块，不关闭标题文字、hover、selected、selected path 或 disabled 视觉。
- 条目数据模型的类型边界、结构 owner 唯一性和 `Entries` / `Children` 关系（第 8.1 节）不变。
- 根、子项和分组的 ItemsPanel 必须是非虚拟化面板（默认面板满足）；选择标记、键盘漫游和展开都以呈现层级的容器全部生成为前提。

## 8. 专项模型

### 8.1 条目数据模型

```text
INavEntry
  INavNode     可交互导航节点
  NavGroup     透明结构分组
  NavDivider   不可交互分隔线
```

- 类型边界：根 `Items`、根 `ItemsSource`、`NavNode.Entries` 和 `NavGroup.Entries` 中的每一项必须是 `INavNode`、`NavGroup` 或 `NavDivider`；`null`、普通业务对象、生成的容器和仅实现 `INavEntry` 的其他类型在进入集合或容器生成前抛出包含来源和索引的 `InvalidOperationException`。条目种类封闭为这三类，扩展交互节点应实现 `INavNode`。
- `NavNode.Entries` 和 `NavGroup.Entries` 是各自唯一可写的子条目集合。`NavNode.Children` 是随集合更新的 `IReadOnlyList<INavNode>`，展开同层分组、跳过分隔线，保留各节点的后代层级。普通 `DataTemplate` 可直接用作标题模板，子项来自 `Entries`。
- 分组透明：分组可以出现在根、任意节点或另一个分组中，只改变视觉组合。分组中的节点以分组外最近的节点为 `ParentNode`，根分组中的节点 `ParentNode=null`；选择路径、展开、默认路径、手风琴同层判断和键盘遍历都忽略结构条目。
- 结构 owner 唯一：同一个内置 `NavNode` / `NavGroup` 实例同时只能有一个直接结构 owner（根控件、节点或分组），不能在同一集合重复，也不能同时挂到两处；移除后可以重新挂载。同一条目树可以先后交给 `SideNav` 或 `TopNav`，不能同时交给两个控件。`NavDivider` 无状态，可以复用。
- 自定义 `INavNode` 必须实现 `SetParentNode`，在调用返回前更新 `ParentNode`。仅含节点的实现可以沿用 `Entries` 的默认值 `Children`。自定义节点下的内置条目仍接受结构唯一性和循环校验。
- 写入原子性：`Entries` 的 Add、Insert、Replace 与批量初始化先完成类型、循环、owner 和批次重复校验，失败时不产生部分写入；成功写入先同步结构 owner，再投影父节点，最后发送集合通知。
- 结构 owner 和集合订阅都是弱引用，外部长期持有节点不会保留已卸载的控件。
- 节点命令：节点只保存 `Command` 和 `CommandParameter`；激活时由控件执行。`CommandParameter=null` 是显式空参数，不回退到 `ItemKey`。`CanExecute=false` 让该项显示为禁用，该节点及其后代都不能激活，但不写回节点 `IsEnabled`；`CanExecuteChanged` 在 UI 线程以 Input 优先级合并，同一同步周期内的 `false -> true` 只投影最终状态。

### 8.2 项激活事务模型

| 输入入口 | 事务建立 | 提交 |
| --- | --- | --- |
| 指针 | 按下：记录待提交项、显示 `ItemPressedBg` 背景（三套设计语言中与选中背景相同）且保持文字颜色、在标题上捕获指针；事务不移动焦点，Avalonia 把焦点交给控件自身。 | 合法释放：同一指针、主按钮、释放点命中待提交项标题。 |
| 键盘 | 方向键移动 active 项。 | Enter / Space。 |
| 弹层 | `Menu` 家族的菜单项点击。 | 叶子项被调用。 |
| 程序化选择 | — | `SelectedItem` 赋值只更新选择，不属于项激活。 |

上述用户入口与自动化 Invoke 汇入同一提交序列；完整契约见 [SideNav 项激活事务设计](item-activation-design.md)。

## 9. 文档导航与验证策略

关联文档：

- [SideNav 桌面版实现原理](implementation.md)
- [SideNav 项激活事务设计](item-activation-design.md)
- [SideNav Semantic Part 契约](semantic-part.md)
- [SideNav Token 设计](token.md)
- [SideNav Changelog](changelog.md)
- [TopNav 桌面版架构设计](../top-nav/overview.md)

验证策略：

| 层次 | 验证内容 |
| --- | --- |
| 文档 | `git diff --check`；本目录与 `top-nav/` 相对链接有效。 |
| Public API | `SideNav`、条目类型、事件参数与文档一致；`NodeSelected` / `ItemClick` 的派发条件。 |
| 条目数据 | direct `Items`、`ItemsSource`、节点与分组 `Entries` 的类型拒绝、结构 owner 唯一性和原子写入。 |
| 激活 | 按下零副作用、合法释放单次提交、提交顺序、同步重入 superseded、取消路径、pointer hold 与 keyboard active 独立。 |
| 展开与选择 | `DefaultExpandedPaths`、`DefaultSelectedPath`、`SetNodeExpanded`、`IsAccordion`；选择不展开祖先；条目移除清理选择与展开。 |
| 折叠 | 不设置自身宽度；容器与展开状态保留；弹层首次打开才创建；子项图标在弹层与原位之间转移；钉住打开。 |
| 键盘 | 展开与折叠下的按键表、RTL、焦点描边、弹层关闭后焦点返回。 |
| AXAML / Theme | template part、伪类、Light / Dark、danger、`IsItemBackgroundEnabled` 与三套设计语言的展开外观。 |
| Semantic Part | descriptor 与 [Semantic Part 契约](semantic-part.md) 一致；`item*` 不命中嵌套项与弹层项。 |
| Token | `SideNavToken`、`NavFlyoutPresenterToken` 与三套设计语言 TokenRule。 |
| 性能与状态 | `tools/performances/AtomUI.Performance` 的 `--verify-sidenav-states`（默认展开与选中路径、弹层惰性创建、不订阅全局输入、容器绑定与弹层生命周期）和 `--suite sidenav` 基准。 |
| Gallery | Nav ShowCase 的 SideNav 示例与 Gallery 外壳侧栏折叠走查。 |
