# NavMenu 角色拆分设计方案

**草案 · 2026 年 12 月 6 日 · 未评审，未实施**

本方案把 `NavMenu` 拆成侧边导航 `SideNav` 和顶部导航 `TopNav` 两个控件，弹出层交给现有的 `MenuFlyout`。不考虑对现有 API 的兼容。

已确认两项决定：折叠态保持级联弹出，控件命名采用 `SideNav` 加 `TopNav`。文末的[待定问题](#待定问题)各有默认处理，不阻塞实施计划。

[问题](#问题) · [业界依据](#业界依据) · [目标与边界](#目标与边界) · [方案比较](#方案比较) · [设计](#设计) · [现有代码去向](#现有代码去向) · [实施阶段](#实施阶段) · [风险](#风险) · [待定问题](#待定问题)

## 问题

`src/AtomUI.Desktop.Controls/NavMenu/` 目录约 1.08 万行（C# 与 AXAML 主题）。`NavMenu` 用 `Mode` 属性切换三种形态：

| Mode | 顶层排列 | 子项呈现 |
| --- | --- | --- |
| `Horizontal` | 横向 | 弹出层，可级联 |
| `Vertical` | 纵向 | 弹出层，可级联 |
| `Inline` | 纵向 | 在父项下方原地展开 |

另有 `IsInlineCollapsed`：`Inline` 折叠成图标栏后，控件内部把生效模式改成 `Vertical`。

复杂度来自四处，均已在源码中核对：

1. **一个 `NavMenuItem` 承担两种子项呈现方式。** `NavMenuItemTheme.axaml` 按 `Mode` 切换三套模板，两套是“标题 + Popup”，一套是“标题 + 原地展开视口”。打开、关闭、焦点、动画、命中测试在 C# 中都要按模式分支。
2. **折叠使控件在运行时改变形态。** `NavMenu.UpdateEffectiveMode` 把折叠的 `Inline` 变成 `Vertical`，随后更换交互处理器、重建所有项的模板、缓存并恢复展开路径、重新对齐弹出层的固定打开状态。`NavMenu.cs` 中约 370 行只服务折叠宽度动画和展开路径的缓存恢复。
3. **状态必须在容器重建后恢复。** `NavMenuPinnedOpenCoordinator`（362 行）、`NavMenuSelectionCoordinator`（209 行）、`NavMenuEntryContainerCoordinator`（500 行）都按节点路径保存状态，再回放到新生成的容器上。它们的注释写明原因是模式切换和弹出层生命周期会重建容器。
4. **与 `Menu` 家族重复，语义混杂。** `DefaultNavMenuInteractionHandler`（328 行）重新实现了悬停延时、全局输入订阅和窗口失活关闭，而 `Menu/` 目录（4335 行）已有一套。`NavMenuItem` 还带有 `HotKey`、`InputGesture`、`IsChecked`、`StaysOpenOnClick` 这些命令菜单属性，自动化类型也标成 `Menu`。

两个旁证：

- 仓库内 AXAML 显式指定的模式是 `Inline` 11 处、`Vertical` 3 处、`Horizontal` 2 处，全部在 Gallery 的两个文件中。
- `GalleryShellView` 把侧栏宽度绑定到 `NavMenu.Width` 上，即外壳跟随菜单的宽度。宽度的归属是反的：`NavMenu` 为此覆盖了 `Width` 和 `MinWidth` 的强制值逻辑。

## 业界依据

调研覆盖 23 个 Web 组件库和 24 个桌面、XAML、原生框架，逐个读取了官方文档或源码。标为未核实的条目不影响下列结论。

| 角色 | 常见命名 | 代表 |
| --- | --- | --- |
| 侧边导航 | `SideNav` | Carbon、Spectrum、Atlassian |
| | `Nav`、`NavList`、`NavDrawer` | Fluent v9、Primer |
| | `NavMenu` | Ursa.Avalonia、MudBlazor、Fluent Blazor v4 |
| | `NavigationView` | WinUI、FluentAvalonia、ModernWpf、WPF UI |
| 顶部导航 | `NavigationMenu` | Radix、shadcn、Base UI |
| | `TopNav`、`Header`、`HeadMenu`、`Navbar` | Atlassian、Carbon、TDesign、Bootstrap |
| | 直接使用命令菜单 | Ursa、HandyControl、Telerik、Syncfusion、Radzen、Qt、Flutter |

- 把三种形态合进一个控件的只有 Ant Design 一系（Ant、Element Plus、Arco、Naive、Semi）和 WinUI 的 `NavigationView`。WinUI 的合并同样昂贵：`NavigationView.cpp` 6418 行，`NavigationViewItem.cpp` 1675 行。
- “纵向排列 + 侧向弹出”没有任何库为它提供独立的导航控件。它要么是命令菜单，要么是侧栏折叠后的状态。
- W3C 的 ARIA 实践指南指出，站点导航不应使用 menu 角色。menu 表示一组命令，导航表示链接加展开与收起。这是按角色拆分的原则依据。
- 折叠成图标栏时的宽度变化，业界放在侧栏容器上（Ant 的 `Sider`、shadcn 的 `Sidebar`、Vuetify 的 `rail`）。
- 折叠后的子菜单交给下拉菜单渲染有先例：Naive 和 Semi 的折叠子菜单通过各自的 Dropdown 渲染，Ant 的 `Dropdown` 直接接收 `Menu` 的配置。
- 最接近的同类 Ursa.Avalonia 的 `NavMenu` 只有侧栏一种形态，折叠用一个布尔属性表示，顶部栏使用 Avalonia 的 `Menu`。

## 目标与边界

**目标**

- 每个控件只有一种子项呈现方式，代码中不再出现按模式分支。
- 导航控件不实现级联弹出的交互。仓库内只保留 `Menu` 家族这一套实现。
- 折叠和展开不重建容器，不需要缓存和回放状态。
- 侧栏宽度由容器决定，导航控件不改写自己的宽度。

**不做**

- 不保留 `NavMenuMode`、`IsInlineCollapsed` 等现有 API，不提供兼容层。
- 不为“纵向 + 侧向弹出”提供导航控件。需要它的场景使用 `Menu` 家族。
- 不在本方案内简化条目数据模型，见[现有代码去向](#现有代码去向)的说明。
- 首版不做顶部导航的溢出折叠。现有实现也没有这项能力。

**不可接受的结果**

- 拆分后三套设计语言（Ant Design、Shadcn、PrimeNG）中任何一套的展开态外观发生非预期变化。
- 新控件之间通过共享基类重新引入模式分支。

## 方案比较

| 方案 | 做法 | 代价 | 结论 |
| --- | --- | --- | --- |
| 甲：拆成两个控件，弹出层用 `MenuFlyout` | 侧边导航只做原地展开，顶部导航只做横向排列，折叠态和顶部栏的子菜单由 `MenuFlyout` 呈现 | `MenuFlyout` 需要增加选中路径高亮和导航配色 | **采用，已确认** |
| 乙：拆成两个控件，弹出层内放原地展开的子树 | 同甲，但弹出层内容是同一个原地展开列表，不级联 | 折叠态不再是 Ant Design 的级联外观 | 不采用 |
| 丙：保留单控件，采用 WinUI 的做法 | 每种排列各有一套宿主，共享条目与选中模型，子项容器在原地与弹出层之间搬移 | WinUI 自身约 8000 行，模式分支仍在 | 不采用 |

采用甲的理由：它消除了问题一节的全部四个根因，同时保持 Ant Design 的折叠态外观。乙的代码更少，但折叠态要保持级联外观，这一点已于 2026 年 12 月 6 日确认，因此不采用。

## 设计

```mermaid
flowchart TB
    M["条目数据树：节点、分组、分割线"] --> S["SideNav：原地展开"]
    M --> T["TopNav：横向排列"]
    S -- "折叠态，顶层项的子项" --> F["MenuFlyout 导航外观"]
    T -- "顶层项的子项" --> F
    C["SplitView：面板宽度与开合动画"] -. "承载" .-> S
```

### 命名

控件命名采用 `SideNav` 加 `TopNav`，已于 2026 年 12 月 6 日确认。

| 用途 | 名称 |
| --- | --- |
| 侧边导航控件及其项容器 | `SideNav`、`SideNavItem` |
| 顶部导航控件及其项容器 | `TopNav`、`TopNavItem` |
| 共享数据模型 | `INavEntry`、`INavNode`、`NavNode`、`NavGroup`、`NavDivider` |
| 设计令牌 | `SideNavToken`、`TopNavToken` |

选择理由：

- 按角色命名，成对且无歧义。Atlassian 使用同一对名字，Carbon 和 Spectrum 的侧栏也叫 `SideNav`。
- 名字不含 Menu。弹出层由 `MenuFlyout` 呈现，仓库内还有 `Menu` 和 `ContextMenu`，导航控件的名字需要与命令菜单家族分开。
- 本次是不兼容的重写，新控件只保留旧 `NavMenu` 三种模式中的一种。沿用旧名会让使用者误以为是升级。

未采用的名字：

| 候选 | 原因 |
| --- | --- |
| `NavMenu`（Ursa、MudBlazor） | 在 .NET 生态中确实专指侧栏，但含 Menu，且沿用旧名会掩盖不兼容 |
| `NavigationView`（WinUI 一系） | 指整个导航外壳，自带内容区、面板和返回按钮。本方案把面板交给 `SplitView` |
| `Sidebar`（shadcn、Apple） | 指容器，不指其中的导航列表 |
| `NavigationMenu`（Radix、shadcn） | 含 Menu，与旧名过于接近 |
| `NavBar`（Bootstrap） | 有歧义。iOS 的 NavigationBar 是带返回按钮的标题栏，Material 3 的 NavigationBar 是底部栏 |

### 共享数据模型

保留现有的条目数据树，仅改名：`INavNode`、`NavNode`、`NavGroup`、`NavDivider`、`INavEntry`。两个控件接收同一种条目集合，应用可以把同一棵树交给任意一个。

选中状态按节点保存，不按容器保存：控件持有选中节点及其祖先集合，容器在生成时读取。因为不再有模式切换引起的容器重建，这里不需要回放逻辑。

节点上保留 `Command` 和 `CommandParameter`，作为导航回调的入口。

### SideNav

- **结构。** `SideNav` 是 `ItemsControl`，项容器 `SideNavItem` 是 `HeaderedItemsControl`，递归承载子项。分组和分割线各有自己的容器。
- **子项呈现。** 只有原地展开一种。项的状态属性叫 `IsExpanded`。
- **折叠。** `IsCollapsed` 为真时，标题切换成只显示图标的样式，顶层项的子项视口隐藏。这是样式变化，容器不重建，各项的 `IsExpanded` 保持不变，重新展开时自然恢复。
- **折叠态的子项。** 顶层项如有子项，悬停时通过 `FlyoutHost` 打开 `MenuFlyout`，内容是该节点的子树。没有子项的顶层项显示提示文字。`FlyoutHost` 已支持悬停触发、进入与离开延时以及固定打开（已核对）。
- **宽度。** `SideNav` 不设置自己的宽度，按内容和父容器布局。折叠宽度和开合动画由 `SplitView` 负责，它已有面板长度和开合动画属性（已核对）。
- **保留的属性。** `SelectedItem`、`DefaultSelectedPath`、`DefaultExpandedPaths`、`IsAccordion`、`IsCollapsed`、`Header`、`Footer` 及其模板、`ItemSpacing`、`IsDarkStyle`、`IsItemBackgroundEnabled`、`IsMotionEnabled`。
- **保留并改变实现的属性。** `IsPopupPinnedOpen` 是弹层家族共用的公开契约，Gallery 语义预览依赖它在 AXAML 中钉住弹层。它保留在 `SideNav` 和 `TopNav` 上，实现改为转发给 `FlyoutHost` 的同名属性，不再需要按节点路径回放的协调器。
- **删除的属性。** `Mode`、`InlineCollapsedWidth`、`ShouldUseOverlayPopup`，以及四个折叠提示属性中除开关以外的三个，后者改用 `ToolTip` 的附加属性。
- **键盘。** 上下键在可见项之间移动，右键展开，左键收起或回到父项，回车和空格激活，Home 和 End 跳到首尾。整个控件是一个 Tab 停靠点。
- **自动化。** 控件类型改为列表，带子项的项提供展开与收起模式。不再标成 `Menu`。

典型用法：

```xml
<atom:SplitView DisplayMode="CompactInline" IsPaneOpen="{Binding IsSidebarOpen}">
    <atom:SplitView.Pane>
        <atom:SideNav ItemsSource="{Binding Entries}"
                      SelectedItem="{Binding Current}"
                      IsCollapsed="{Binding !IsSidebarOpen}" />
    </atom:SplitView.Pane>
</atom:SplitView>
```

### TopNav

- **结构。** `TopNav` 是 `ItemsControl`，只为顶层条目生成容器 `TopNavItem`。子项不生成导航容器。
- **子项呈现。** 顶层项如有子项，通过 `FlyoutHost` 在下方打开 `MenuFlyout`。
- **选中指示。** 叶子项选中时显示指示条。子孙被选中的顶层项显示“位于选中路径”状态。
- **键盘。** 左右键在顶层项之间移动，下键或回车打开弹出层并把焦点交给菜单，Esc 关闭并把焦点还给顶层项。弹出层内的键盘行为由 `Menu` 家族负责。
- **属性。** `SelectedItem`、`DefaultSelectedPath`、`IsDarkStyle`、`IsMotionEnabled`。

```xml
<atom:TopNav ItemsSource="{Binding Entries}" SelectedItem="{Binding Current}" />
```

### 弹出层

两个控件都不拥有 `Popup`。它们把节点子树交给 `MenuFlyout`，由 `Menu` 家族处理级联、悬停延时、窗口失活关闭和滚动。

`MenuFlyout` 已支持数据驱动的条目（`IMenuItemData`，已核对）。需要新增三项：

1. **适配。** 把 `INavNode`、`NavGroup`、`NavDivider` 映射到 `IMenuItemData`、`MenuItemGroupData`、`MenuSeparatorData`。
2. **选中路径高亮。** 弹出层打开时，从导航控件的选中状态标出选中项及其祖先。现有 `MenuItem` 只有勾选状态，没有选中状态（已核对）。
3. **导航外观。** 一个使用导航配色的呈现器主题，包含深色样式。

点击弹出层中的叶子项后，由适配层把对应节点写回导航控件的 `SelectedItem`，并执行节点的 `Command`。

### 保持的既有契约

- **项激活事务。** 现有的[项激活事务设计](../../controls/desktop/navigation/nav-menu/item-activation-design.md)原样保留：指针按下只准备，合法释放才提交；叶子项按“提交选择、派发选中事件、执行节点命令、派发点击事件”的顺序执行；选中事件的处理器改写选择后，原节点尚未发生的命令和点击事件不再执行。
- **语义部件。** 两个控件各自声明语义部件。现有的 `item`、`itemIcon`、`itemContent`、`itemTitle`、`list` 及 `subMenu.*` 各键迁移到 `SideNav`，`popup.root` 按独立宿主弹层的路由方式声明。
- **条目归属。** 一个节点或分组实例同一时间只能属于一个父级，现有的归属校验保留。同一棵条目树可以先后交给任一控件，不能同时交给两个。

### 设计令牌

`NavMenuToken`（409 行）拆成 `SideNavToken` 和 `TopNavToken`，弹出层相关的令牌移到 `MenuFlyout` 的导航外观中。三套设计语言各自的 `NavMenuTokenRule` 随之拆分。

## 现有代码去向

| 去向 | 文件 | 行数 |
| --- | --- | ---: |
| 删除 | `DefaultNavMenuInteractionHandler`、`NavMenuPinnedOpenCoordinator`、`NavMenuPopupFrame` | 877 |
| 删除 | 纵向标题及其主题、`NavMenuMode`、`InlineNavMenuInteractionHandler`、`NavMenuIsSubMenuOpenConverter` | 176 |
| 删除 | `NavMenu.cs` 中的折叠宽度强制值、宽度动画、展开路径缓存与恢复 | 约 370 |
| 重写并缩小 | `NavMenu.cs`（1899）、`NavMenuItem.cs`（1305）、`NavMenuInteractionHandlerBase`（768）、`NavMenuSelectionCoordinator`（209）、`NavMenuEntryContainerCoordinator`（500） | 4681 |
| 改写为 `TopNavItem` 的标题 | 横向标题及其主题 | 307 |
| 保留并改名 | `NavMenuNode`、`NavMenuGroup`、`NavMenuEntry`、`NavNodeKey`、`NavMenuEntryGraph`、`NavMenuEntryValidation` | 931 |
| 保留，本方案不评估 | `NavMenuEntryOwnershipCoordinator`、`NavMenuEntryCollection`、`NavMenuNodeChildrenView` | 1162 |

可以直接删除的约 1400 行，其中 `NavMenu.cs` 的约 370 行同时计入了“重写并缩小”一行。重写部分会因模式分支消失而缩小，缩小多少要到实施时才能确定，这里不给估计。

最后一行的三个文件属于条目数据模型，其复杂度与角色混合无关，拆控件不会让它们变小。是否简化见待定问题 4。

**受影响的调用方**（已核对）：

- `controlgallery/AtomUIGallery` 的 `CaseNavigation.axaml` 和 `MenuShowCase`。
- `src/AtomUI.Toolkits.GalleryBase` 的 `GalleryShellView`、`IGallerySidebarNavMenuHost`、`GalleryNavigationMenuAdapter`、`GalleryNavigationViewModel`。其中外壳跟随菜单宽度的绑定要反过来。
- `tools/performances` 下的 NavMenu 性能套件和 `NativeMotionScenarios`。
- 三套设计语言的 `NavMenuTokenRule`。

`tests/` 目录下没有找到 NavMenu 的行为测试，只有令牌和生成器测试引用它。新控件的行为测试需要从头编写。

## 实施阶段

| 阶段 | 内容 | 完成标志 |
| --- | --- | --- |
| 1 | 条目数据模型改名 | 现有 Gallery 页面和 NavMenu 状态校验行为不变 |
| 2 | `SideNav` 展开态：结构、展开、手风琴、选中、激活、键盘、主题 | 展开态验收通过，三套设计语言外观与现有 `Inline` 模式一致 |
| 3 | `MenuFlyout` 的导航外观与适配层，`SideNav` 折叠态 | 折叠后顶层项可打开级联菜单，选中路径高亮正确，展开后各项的展开状态原样保留 |
| 4 | `TopNav` | 横向排列、选中指示和弹出层验收通过 |
| 5 | 迁移 Gallery 示例、GalleryBase 外壳、性能套件，删除 `NavMenu` 目录及其令牌和文档 | 仓库内不再引用 `NavMenu` |

阶段 2 之后 `SideNav` 的展开态即可独立使用。Gallery 外壳依赖折叠，所以它的迁移放在阶段 5。阶段 3 是工作量和不确定性最大的一段。

任务级的实施计划见 [NavMenu 角色拆分实施计划](../plans/2026-12-06-navmenu-role-split-implementation-plan.md)。

## 风险

- **`MenuFlyout` 的选中状态。** `Menu` 家族继承自 Avalonia 的菜单基类，没有选中概念。增加选中路径高亮时不能影响普通命令菜单。
- **悬停意图。** 折叠态下指针从顶层项移入弹出层的过程依赖 `FlyoutHost` 的延时。体验是否与现状一致需要实测。
- **每项一个 `FlyoutHost` 的开销。** 弹出层应在首次打开时创建，不能在容器生成时创建。
- **外观一致性。** 三套设计语言的弹出层外观目前来自 `NavMenuToken`，迁移到 `MenuFlyout` 的导航外观后需要逐套验收。
- **没有行为测试作为基线。** 拆分前后的行为对比只能依靠性能套件中的状态校验和人工验收。

## 待定问题

以下问题未确认时按“默认”一栏处理。

1. **顶部导航的溢出折叠。** 首版是否必须。现有实现没有。默认：首版不做。
2. **脱离 `SplitView` 使用时的折叠动画。** `SideNav` 单独放置时，折叠只会瞬间改变宽度。是否需要提供一个类似 Ant `Sider` 的轻量容器。默认：不提供。
3. **`Vertical` 模式。** 是否有 Gallery 以外的使用方。默认：直接删除。
4. **条目数据模型。** 约 1160 行的归属校验、集合和子节点视图是否纳入本次重构，还是另行评估。默认：不纳入，另行评估。

## 实施中的变更

实施结果与上文设计的差异，每条附原因。现行契约以控件文档为准：[SideNav](../../controls/desktop/navigation/side-nav/overview.md)、[TopNav](../../controls/desktop/navigation/top-nav/overview.md)。

- **`NavFlyoutPresenter` 成为 public 类型。** 弹层 Token 需要一个 owner：Token 生成器要求控件 Token 与同名 public 控件配对，`NavFlyout` 不是控件。因此新增 public 的 `NavFlyoutPresenter`（构造函数 internal）持有 `NavFlyoutPresenterToken`，`NavFlyout` 与弹层项保持 internal。
- **宿主不用 `SplitView`。** AtomUI 的 `SplitView` 标记为 `[UnsupportedOSPlatform("browser")]`，Browser Gallery 无法使用。Gallery 外壳与示例改用普通容器（`Border`）拥有宽度，在展开宽度与 `SideNavToken.InlineCollapsedWidth` 之间切换，动效开启时使用 `DoubleTransition`（`MotionDurationMid`，`CubicEaseOut`）。上文“设计”一节的 `SplitView` 用法不再推荐。
- **折叠宽度由 SideNav 自己拥有。** 与 antd 内联菜单一致（`inlineCollapsed` 时宽度为 `collapsedWidth`，`transition: width motionDurationSlow cubic-bezier(0.2, 0, 0, 1)`），SideNav 主题的 `SideNavCollapseFrame` 在折叠时把绘制的导航收窄到 `InlineCollapsedWidth` 并做宽度过渡；示例只切换 `IsCollapsed`，不再由宿主写宽度动画。拥有侧栏窗格的 Gallery 外壳（对应 antd 的 `Layout.Sider`）仍自己动画窗格宽度。
- **`Nav/` 增加不感知具体控件的共享辅助类型。** `NavCommandState`、`NavPointerActivation`、`NavNodeActivation`、`NavKeyboardFocus`、`NavItemFlyout` 等原本会在 `SideNav`、`TopNav` 和弹层项中各复制一份；放到 `Nav/` 后两个控件仍无共享基类、无按控件分支。
- **Semantic Part 键沿用旧的层级含义。** `item*` 表示第一层，`subMenu.*` 表示更深层级，包括弹层中的内容；弹层容器带子菜单层级 marker，一级 Part 不进入弹层。`TopNav` 因此声明 `subMenu.*` 与 `popup.root`，不声明顶层 `itemTitle` / `list`。
- **`TopNav` 展平根层分组。** 同一棵条目树要能交给任一控件；根层 `NavGroup` 的条目成为行内顶层项，标题不显示，而不是拒绝该树。
- **弹层中的选中标记使用 `:nav-selected`。** Avalonia 的 `MenuItem` 已用 `:selected` 表示指针或键盘高亮；选中节点改用 `:nav-selected`，祖先仍为 `:selected-path`。
- **选择不展开祖先。** 赋值 `SelectedItem` 与 `DefaultSelectedPath` 只标记选中路径，不展开节点、不打开弹层；展开只来自 `DefaultExpandedPaths`、`SetNodeExpanded` 和用户操作。这与旧 `NavMenu` 不同（它会打开每个祖先），记录在两个控件的 changelog 中。
- **删除 Shadcn 的菜单家族阴影理论测试。** 删除 `NavMenu` 后该理论测试必须改动一行，而暂存测试审计不允许在具体控件测试中新增行；按测试生命周期政策把它作为存量控件测试整体删除（删除记录在对应提交说明中），Shadcn 下 Menu / ContextMenu / MenuFlyoutPresenter 的阴影覆盖随之移除。
- **`TopNav` 第一层弹层向下滑入。** 弹层由 `FlyoutHost` 打开，旧的横向判定不再命中；`Popup` 改为在放置目标是 `TopNavItem` 模板部件时按横向菜单第一层处理，`NavigationMenuOpen` / `NavigationMenuClose` 因此选择向下滑入，其余层级缩放。
