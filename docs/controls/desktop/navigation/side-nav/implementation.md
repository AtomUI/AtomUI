# SideNav 桌面版实现原理

本文档描述 `SideNav` 的内部实现原理、源码职责边界、关键状态流和维护规则。公共契约见 [SideNav 桌面版架构设计](overview.md)，项激活事务见 [SideNav 项激活事务设计](item-activation-design.md)，Semantic Part 契约见 [SideNav Semantic Part 契约](semantic-part.md)，Token 语义见 [SideNav Token 设计](token.md)，变化记录见 [SideNav Changelog](changelog.md)。

`src/AtomUI.Desktop.Controls/Nav/` 下的共享部分（条目数据模型、选择与展开状态、命令状态、指针激活事务、键盘焦点状态、导航弹层）由本文档维护，[TopNav 桌面版实现原理](../top-nav/implementation.md) 只描述 `TopNav` 自己的部分并链接这里。

## 1. 实现定位

本文覆盖 `SideNav` 的容器生成、选择与展开状态、项激活、键盘导航、折叠图标栏、导航弹层和主题接入。逐行逻辑、私有方法细节和动效执行器内部实现直接阅读源码。

实现遵守三条结构约束：

- 每种子项呈现方式只有一套实现：`SideNav` 只做原地展开，折叠时的级联弹层交给 `Menu` 家族。代码中没有按形态分支。
- `SideNav` 与 `TopNav` 不共享控件基类。共享代码限于 `Nav/` 下的数据模型、状态类和导航弹层，这些类型不感知具体控件，也没有按控件分支。
- 状态按节点保存，容器准备时读取，不存在按路径缓存再回放的逻辑。

## 2. 源码文件结构

`src/AtomUI.Desktop.Controls/SideNav/`：

| 文件 | 职责 |
| --- | --- |
| `SideNav.cs` | public 控件：属性、事件、选择与展开状态的 owner、条目变化处理、容器生成入口、内部协作 API。 |
| `SideNav.SemanticParts.cs` | Semantic Part 声明。 |
| `SideNavItem.cs` | internal 项容器（`HeaderedItemsControl`）：节点值投影、展开应用、选择标记、命令状态、折叠时的图标让出与提示、惰性弹层。 |
| `SideNavItemHeader.cs` | internal 项标题：缩进、图标、文字、箭头和交互状态输入。 |
| `SideNavGroupItem.cs` / `SideNavDividerItem.cs` | internal 分组与分隔线容器。 |
| `SideNavEntryContainers.cs` | 三个条目 owner（控件、项、分组）共用的容器创建、准备、清理与层级 marker。 |
| `NavAutomationPeer.cs`（共享） | 单选列表、叶子调用、选择和菜单展开。 |
| `SideNavKeyboardNavigator.cs` | 键盘导航的按键表与可见节点计算。 |
| `SideNavItemFlyout.cs` | 图标栏项的弹层：可打开条件、创建、统一释放、钉住打开。 |
| `SideNavItemAutomationPeer.cs` | 项的自动化 peer，带子条目时提供展开与收起模式。 |
| `SideNavPseudoClass.cs` / `SideNavToken.cs` | 伪类常量与控件 Token。 |
| `Themes/*.axaml` | 根、项、标题、分组、分隔线主题。 |

`src/AtomUI.Desktop.Controls/Nav/`（与 `TopNav` 共用）：

| 文件 | 职责 |
| --- | --- |
| `INavEntry.cs`、`NavNode.cs`、`NavGroup.cs` | 条目数据模型；`NavDivider` 与结构 owner 登记位于 `INavEntry.cs`。 |
| `NavEntryCollection.cs`、`NavNodeChildrenView.cs` | 节点与分组的 `Entries` 集合、`Children` 只读实时节点视图。 |
| `NavEntryOwnershipCoordinator.cs`、`NavEntryGraph.cs`、`NavEntryValidation.cs` | 类型边界、循环与结构 owner 唯一性校验，路径解析与节点遍历。 |
| `NavEntryTreeObserver.cs` | 弱订阅条目树中每个节点与分组的 `Entries`，把嵌套变化报告给控件。 |
| `NavEntryBinding.cs` | 容器与条目的绑定生命周期：随视觉树附着建立，脱离时释放。 |
| `NavSelectionState.cs`、`NavExpansionState.cs` | 按节点保存的选择与展开状态。 |
| `NavCommandState.cs` | 一个容器的节点命令 `CanExecute` 跟踪。 |
| `NavPointerActivation.cs`、`INavItem.cs` | 指针激活事务。 |
| `NavNodeActivation.cs`、`INavActivationOwner.cs` | 用户激活的唯一提交序列。 |
| `NavKeyboardFocus.cs` | 键盘 active 节点、active 标记与焦点描边。 |
| `NavEventArgs.cs` | `NavNodeSelectedEventArgs`、`NavItemClickEventArgs`。 |
| `Flyout/*` | 导航弹层（第 5.3 节）。 |

## 3. 核心类职责

| 类型 | 职责 | 不负责 |
| --- | --- | --- |
| `SideNav` | 持有 `NavSelectionState`、`NavExpansionState`；处理根与嵌套条目变化；把选择标记应用到已实现容器；提供 `CommitSelection` / `RaiseItemClick` 给激活序列。 | 宽度、弹层交互、悬停计时。 |
| `SideNavItem` | 从节点投影值；用只读 `IsExpanded` 呈现控件的展开状态；按 `IsNavCollapsed` 让出子项图标；为顶层项惰性创建弹层。 | 自行决定选择。 |
| `SideNavEntryContainers` | 按条目种类创建容器（回收键按种类区分）；准备时绑定条目、写入层级、选择标记与展开状态；清理时通知控件遗忘容器。 | 校验条目（由 owner 协调器完成）。 |
| `SideNav.ActivateNode` | 把指针事务、键盘与弹层的提交汇入 `NavNodeActivation.Commit`。 | 事务本身（`NavPointerActivation`）。 |
| `SideNavKeyboardNavigator` | 从条目树与展开状态计算可见可用节点并移动 active 节点。 | active 状态与描边（`NavKeyboardFocus`）。 |
| `SideNavItemFlyout` | 图标栏项的弹层可打开条件、创建、统一释放和钉住打开。 | 弹层生命周期（`NavItemFlyout`）。 |

## 4. 状态与数据流

```text
SelectedItem setter / DefaultSelectedPath / NavNodeActivation
  -> NavSelectionState.Set(node)
  -> 按新旧路径和节点索引更新已实现容器，通知弹层
  -> SelectedItem 属性通知
  -> NodeSelected（仍持有该节点时）

DefaultExpandedPaths / SetNodeExpanded / 用户操作
  -> NavExpansionState.Set(node)
  -> IsAccordion 时收起其他顶层节点
  -> 已实现容器 ApplyExpanded(animate)

容器准备
  -> 读取 NavSelectionState / NavExpansionState / 层级 / IsNavCollapsed
```

- 选中路径由选中节点的 `ParentNode` 链推导，不单独存储。
- 选择状态保存祖先快照。即使移除条目已经切断旧父链，仍可清除旧标记。先选择后插入时重新比较父链，只更新路径变化，不重复提交选择。
- 展开状态为纯集合；默认路径应用期间不播放动效。
- 根集合先同步结构所有权。条目树观察器仅为新增分支建立弱订阅，移动保留原订阅。移除、替换、重置时按现存源释放旧订阅，清理失效的展开、焦点和选择。

## 5. 组合结构模型

### 5.1 控件角色图

```text
SideNav (SideNavTheme.axaml)
  -> PixelAlignedBorder
     -> Grid
        -> ContentPresenter#PART_HeaderPresenter (template-stable)
        -> ScrollViewer
           -> ItemsPresenter#PART_ItemsPresenter (template-stable)
        -> ContentPresenter#PART_FooterPresenter (template-stable)

SideNavItem，嵌套层级 (SideNavItemTheme.axaml)
  -> StackPanel
     -> SideNavItemHeader#PART_Header .semantic-scope-header (template-stable)
     -> ContentViewport#PART_ChildItemsViewport (template-stable)
        -> Border#PART_ChildItemsFrame (template-stable)
           -> ItemsPresenter#ChildItemsPresenter

SideNavItem:toplevel (SideNavItemTheme.axaml)
  -> StackPanel
     -> FlyoutHost#PART_FlyoutHost (template-stable)
        -> SideNavItemHeader#PART_Header .semantic-scope-header (template-stable)
     -> ContentViewport#PART_ChildItemsViewport
        -> Border#PART_ChildItemsFrame
           -> ItemsPresenter#ChildItemsPresenter

SideNavItemHeader (SideNavItemHeaderTheme.axaml)
  -> Border#Frame
     -> Grid
        -> IconPresenter#ItemIconPresenter
        -> ContentPresenter#ItemTextPresenter
        -> ContentPresenter#CollapsedTitlePresenter
        -> Border#MenuIndicatorIconFrame -> RightOutlined#MenuIndicatorIcon

SideNavGroupItem (SideNavGroupItemTheme.axaml)
  -> StackPanel
     -> ContentPresenter#PART_HeaderPresenter
     -> ItemsPresenter#PART_ItemsPresenter

SideNavDividerItem (SideNavDividerItemTheme.axaml)
  -> PixelAlignedBorder
```

### 5.2 协作节点

| 节点 | 类型 | 来源 | 生命周期 owner | 影响的 public API | 稳定性 | Agent 使用边界 |
| --- | --- | --- | --- | --- | --- | --- |
| 项容器 | `SideNavItem` | `CreateContainerForItemOverride` | 所在 owner 的容器生成 | `SelectedItem`、展开、事件 | internal-observable | 用于理解行为；不得指导应用直接依赖。 |
| 项标题 | `SideNavItemHeader#PART_Header` | 项模板 | 项容器模板 | 标题视觉、激活命中区 | template-stable | 改名需同步主题、激活命中和 Semantic route。 |
| 弹层宿主 | `FlyoutHost#PART_FlyoutHost` | 顶层项模板 | 顶层项容器模板 | `IsCollapsed`、`IsPopupPinnedOpen` | template-stable | 只存在于顶层项模板。 |
| 子项视口 | `ContentViewport#PART_ChildItemsViewport` | 项模板 | 项容器模板 | 展开动效 | template-stable | 折叠时保留状态，只隐藏背景块。 |
| 分组容器 | `SideNavGroupItem` | 容器生成 | 所在 owner | 分组标题与列表 | internal-observable | 分组对层级透明。 |
| 导航弹层 | `NavFlyout` / `NavFlyoutPresenter` | 首次打开时由代码创建 | `NavItemFlyout` | 折叠子条目、`popup.root` | internal-observable / public presenter | 见第 5.3 节。 |

### 5.3 导航弹层

导航弹层是 `SideNav`（折叠图标栏）与 `TopNav`（顶层项）共用的级联弹层，位于 `src/AtomUI.Desktop.Controls/Nav/Flyout/`。

```text
FlyoutHost#PART_FlyoutHost（项模板）
  -> NavFlyout : MenuFlyout                       internal，首次打开时创建
     -> NavFlyoutPresenter : MenuFlyoutPresenter  public，构造函数 internal
        -> ArrowDecoratedBox .semantic-popup-root
           -> MenuPopupScrollHost -> ItemsPresenter
              -> NavFlyoutItem : MenuItem          节点；.semantic-sub-menu-item
                 -> NavFlyoutItemHeader .semantic-scope-header -> 图标 / 文字
                 -> Popup#PART_Popup 子菜单 -> Border#PopupFrame .semantic-popup-root
              -> NavFlyoutItemGroup : MenuItemGroup 分组；.semantic-sub-menu-group
              -> NavFlyoutSeparator : MenuSeparator 分隔线
```

| 类型 | 可见性 | 职责 |
| --- | --- | --- |
| `NavItemFlyout` | internal | 一个导航项的弹层：首次打开时创建 `NavFlyout` 并交给项模板中的 `FlyoutHost`；把叶子选择交给控件的激活序列后关闭弹层；中继 `IsDarkStyle`；键盘打开的弹层关闭后把焦点还给导航；在项离开视觉树、容器清理或节点失去子条目时释放。静态成员统一释放、关闭和钉住一个控件的全部项弹层。 |
| `NavFlyout` | internal | `MenuFlyout` 子类：以 `OwnerNode.Entries` 为数据源，从控件的 `NavSelectionState` 读取选中标记，叶子被调用时派发 `ItemInvoked`。它从不写选择、从不执行节点命令。为创建 `NavFlyoutPresenter` 重写 `CreatePresenter`，并重复 `MenuFlyout.CreatePresenter` 的属性中继绑定（`Menu/`、`Flyouts/` 目录不为导航修改）。 |
| `NavFlyoutPresenter` | public sealed | 弹层内容的 presenter 与 `NavFlyoutPresenterToken` 的 owner。生成器要求 Token 配对一个 public 控件，因此它是 public，但类型是 sealed、构造函数是 internal，应用不创建也不派生它。它把节点映射为 `NavFlyoutItem`、分组映射为 `NavFlyoutItemGroup`、分隔线映射为 `NavFlyoutSeparator`，并把容器层级设为子菜单，使导航的一级 Semantic Part 不进入弹层。 |
| `NavFlyoutItem` | internal | 节点菜单项：在视觉树中时读取节点的标题、模板、图标、可用状态和危险标记；节点子条目成为其子菜单；`:nav-selected` 标记选中节点，`:selected-path` 标记祖先。`:selected` 保留 Avalonia 的含义（指针或键盘高亮）。命令 `CanExecute=false` 时禁用。 |
| `NavFlyoutItemHeader` | internal | 弹层项的标题，带 `.semantic-scope-header`，使 `subMenu.itemIcon` / `subMenu.itemContent` 的同一 route 同时命中原地嵌套项与弹层项。 |

弹层行为边界：

- 级联、悬停打开与关闭延时、窗口失活关闭、弹层滚动和弹层内键盘导航都由 `Menu` 家族与 `FlyoutHost` 提供；导航控件和弹层类型不订阅全局输入、不持有计时器。
- 带子条目的弹层项只打开子菜单，不派发 `ItemInvoked`；叶子被调用后由拥有控件提交并关闭弹层（`Menu` 家族不会因为分组中的叶子被点击而关闭弹层）。
- 弹层内节点与分组在挂载期间使用所属导航控件的作用域资源，脱离或回收时释放附着。节点图标只能有一个视觉父级，打开前由控件让出图标。
- 弹层项的按住视觉来自 Avalonia `MenuItem` 的 `:pressed`；hover 与 active 填充只作用于普通 `MenuItem` 主题也绘制的状态，打开时不预先高亮第一项。
- 弹层第一层由 `FlyoutHost` 定位：`SideNav` 在右侧（`RightEdgeAlignedTop`，间距 `SpacingXS`），`TopNav` 在下方（`Bottom`，间距 `TopLevelItemPopupMarginToAnchor`，且最小宽度不小于该项宽度）。打开与关闭动效为 `NavigationMenuOpen` / `NavigationMenuClose`：`TopNav` 的第一层向下滑入，其余层级（含 `SideNav` 弹层与所有级联子菜单）按 placement 与 RTL 原点规则缩放。
- 弹层 Token 由 `NavFlyoutPresenterToken` 提供（[Token 设计第 7 节](token.md#7-navflyoutpresentertoken)）。
- `SideNav.PopupMinWidth` 通过 `AddOwner` 复用可继承的 `MenuPopupScrollHost.PopupMinWidth`。`SideNav` 与 `TopNav` 的主题分别从 `MenuPopupMinWidth` 取默认值。首层的 `ArrowDecoratedBox` 和各级 `Border#PopupFrame` 通过 `TemplateBinding` 读取模板宿主继承的宽度，打开期间也会随之重新测量。`TopNav` 的首层 presenter 仍单独以锚点项宽度为下限。

## 6. 生命周期与模板接入

`SideNavEntryContainers` 用节点的 `Entries` 提供子项。`NavEntryBinding` 同时观察节点的 `HeaderTemplate` 与导航的 `ItemTemplate`，前者清空时回到后者。两者均为空时，标题模板中的 `ContentPresenter` 使用本地数据模板显示节点标题。

`SideNav` 和 `TopNav` 共用的弹层从 `NavFlyoutItem.Node` 取得标题模板的数据。菜单项的 `Header` 保留节点标题，容器的 `DataContext` 可以继承自父级，两者都不能代替当前节点。容器回收时清空 `Node`。弹层显式提供默认模板，确保继承自 `Control` 的节点也能显示标题。自定义模板与节点类型不匹配时，仍使用同一个默认模板。

- 构造：创建所有权协调器、条目树观察者、激活与键盘导航；激活事务在构造时挂接控件的路由指针事件，随控件生命周期存在。
- 加载：首次加载应用 `DefaultExpandedPaths`（不播放动效）；每次加载在无选择时应用 `DefaultSelectedPath`。
- 容器准备：`SideNavEntryContainers.PrepareEntryContainer` 绑定条目（`NavEntryBinding` 在附着视觉树时建立、脱离时释放，节点动态资源随之解析到当前控件）、写入层级 marker、选择标记与展开状态（不播放动效）。
- 容器清理：先调用 `SideNav.ForgetItem` 让节点到容器的索引、激活事务与键盘导航放弃该容器，再释放绑定；项释放其弹层。
- 模板重套：项在新模板中重新取得 `PART_Header` 与 `PART_FlyoutHost`；旧宿主上的弹层被释放；键盘 active 项的焦点描边移到新标题。
- 视觉树：控件 detach 时重置键盘导航并取消指针事务；附着时重新应用钉住打开。项在 detach 时停止跟踪命令，`OnDetachedFromVisualTree` 内 `IsAttachedToVisualTree()` 仍为真，因此附着状态由项自己记录。

## 7. 交互与事件处理

### 7.1 指针

`NavPointerActivation` 在控件上处理路由的按下、移动和释放（按下包含已处理事件，保证任何新按下都能结束旧事务）。目标解析只接受位于本控件某个项标题内的事件源；子项区域位于父项容器内但不在父项标题内。事务细节见 [项激活事务设计](item-activation-design.md)。

### 7.2 键盘

`SideNav.OnKeyDown` 只把源为控件自身、无修饰键的按键交给 `SideNavKeyboardNavigator`；`Header` 等内部可聚焦元素的按键留给它们。可见节点由条目树与展开状态计算，不需要收起分支的容器；active 节点的容器在之后准备时取得标记。折叠时只有图标栏节点可见。`NavKeyboardFocus` 持有 active 节点、`IsKeyboardActive` 标记和描边；节点禁用、移除、收起或折叠切换时重新校验活动节点。方向键沿可见顺序查找目标，省去逐次生成列表，并对目标标题调用 `BringIntoView`。

### 7.3 折叠

`IsCollapsed` 变为假时先调用 `SideNavItemFlyout.ReleaseAll`，让弹层项先归还节点图标，再由项通过中继属性恢复原位显示；随后更新伪类、重新校验键盘 active 节点并重新应用钉住打开。项把 `IsNavCollapsed` 投影到：顶层项的 `IsChildItemsShown`（`IsExpanded` 且导航未折叠，子项视口的 `Motion.IsVisible` 跟随它）、第一层以下项的 `EffectiveIcon` 为空（让出图标）、顶层叶子的 `EffectiveCollapsedTooltip`。与 rc-menu 在 `inlineCollapsed` 切换时用折叠动效关闭、再用展开动效恢复内联子菜单一致：折叠时已展开的子项列表以收起动效退出，期间其中的项保留图标，动效结束（或该顶层项先创建弹层）后才让出；展开时按保留的展开状态以展开动效恢复。是否随宽度收起由 `CollapseMotion` / `ExpandMotion` 的 `NavigationRailMotion.FoldsOpenLists` 决定，为假（Shadcn）或动效为 `null` 时子项视口立即到位。`SideNav.OnApplyTemplate` 取得 `PART_CollapseFrame` 并按 `IsCollapsed` 直接到位；`IsCollapsed` 变化时在框架上播放对应动效，框架作为 `IMotionLayout` 把布局轨道的进度换算为收窄进度。展开时若定义带 `TitleMotion`，各顶层项标题部件（`ItemTextPresenter`、`MenuIndicatorIconFrame`）播放它；折叠时标题立即隐藏。折叠提示的放置与延时来自顶层项的 `CollapsedTooltipPlacement`、`CollapsedTooltipShowDelay`、`CollapsedTooltipBetweenShowDelay`，项模板把它们写到标题的 `ToolTip.Placement`、`ToolTip.ShowDelay`、`ToolTip.BetweenShowDelay` 上。这三个项属性由容器准备时建立的中继跟随控件上设置的同名 `ToolTip` 附加属性；控件上未设置时中继不提供值，项属性保持默认的右侧、400 ms、100 ms，不使用附加属性自身的默认值。

弹层惰性创建：首次打开前 `FlyoutHost` 没有弹层，会忽略指针；项在第一次悬停时创建弹层，并请求宿主在其自身的进入延时后打开。键盘与指针激活父节点时直接调用 `OpenFlyout`。

## 8. 内部算法与关键流程

### 8.1 容器查找

`NavSelectionState` 按节点引用维护已生成的容器索引。准备时登记，清理时只有映射仍指向原容器才移除。`FindRealizedItem` 只查索引，缺失时返回 `null`。弹层有独立的菜单容器，仅读取导航的选择与祖先标记。

### 8.2 条目校验

所有 entry owner 共用一个校验职责：根控件持有 `NavEntryOwnershipCoordinator`，每个 `NavEntryCollection` 在首次写入时创建自己的协调器，遍历自己的结构 scope（遇到自定义节点继续递归，遇到内置节点或分组由其自己的协调器负责）。内置集合在写入前完成校验；根 `ItemsView` 的通知是写入后的，因此根协调器确定性抛出异常但不重入修改调用方集合。只有末尾追加内置条目时走只校验新增项的增量路径，其他变化完整校验当前 scope。

### 8.3 命令状态

`NavCommandState` 只在容器处于活动状态（附着视觉树且绑定到某个控件的节点）时订阅 `CanExecuteChanged`，因此命令不会保留已脱离或已回收的容器。通知在 UI 线程以 Input 优先级合并，回调只重新读取一次 `CanExecute(CommandParameter)`。

## 9. 资源、性能与 AOT 边界

- 不使用反射、运行期类型扫描或动态发现；Semantic Part、Token 与主题资产都由生成器静态注册。
- 节点与分组通过 `[GenerateScopedResourceHost]` 生成资源宿主；容器绑定、资源附着和命令订阅三层各自释放。
- 条目树订阅与结构 owner 都是弱引用。
- 弹层每项至多一个，首次打开时才创建；折叠图标栏不为每项预建弹层。
- 每层条目在首次显示时全部生成容器，不做虚拟化；超大导航树使用支持虚拟化的 `TreeView`。
- 按下、移动和释放只更新固定数量的状态引用；移动时的命中判定对待提交标题做一次 first-hit 视觉命中。

## 10. 维护不变量

- 不新增按形态分支；`Nav/` 下的共享类型不感知具体控件。
- 不设置或强制 `SideNav` 的 `Width` / `MinWidth`。
- 选择与展开只存于按节点状态；容器只读取，不缓存路径。
- 选择不展开祖先。
- `NavNodeActivation.Commit` 是用户激活的唯一提交序列；`NavFlyout` 不写选择、不执行命令。
- 激活事务在调用用户代码前释放捕获与事务字段，按住视觉保留到提交返回。
- 容器清理先遗忘再释放绑定；释放路径覆盖 detach、模板重套、容器回收和条目移除。
- 弹层内节点与分组在挂载期间使用所属导航控件的作用域资源，脱离或回收时释放附着。节点图标只能有一个视觉父级，打开前由控件让出图标。
- 不修改 `Menu/`、`Flyouts/` 目录来适配导航；需要的扩展在导航子类中完成。
- Semantic Part 的一级 marker 不能出现在嵌套项或弹层项上。

## 11. 测试与验证

| 范围 | 验证方式 |
| --- | --- |
| 状态与生命周期 | `dotnet run --project tools/performances/AtomUI.Performance/AtomUI.Performance.csproj -c Debug --framework net10.0 --no-build -- --verify-sidenav-states`：默认展开与选中路径、弹层惰性创建、附着时不订阅全局输入且弹层开关后无残留订阅、容器绑定与弹层生命周期。 |
| 性能 | 同一工具的 `--suite sidenav` 基准；Gallery 性能工具的 `menu` ShowCase 与原生动效的 `sidebar` / `popup` / `submenu` 场景。 |
| 生成契约 | `tests/AtomUI.Generator.Tests` 的主题资产门禁（`SideNav`、`TopNav`、`NavFlyoutPresenter` 注册为控件身份，内部容器不注册）。 |
| 构建 | `dotnet build AtomUI.slnx` 无错误、无 `ATOMUIGEN` 诊断。 |
| Gallery | Menu ShowCase 的 SideNav 示例、Semantic Part 预览与 Gallery 外壳侧栏折叠。 |

`SideNav` 的行为（激活事务、键盘、折叠、Semantic Part 命中）目前没有常驻自动化测试；修改这些行为时应编写针对性的测试证明对应不变量。
