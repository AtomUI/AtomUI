# 折叠与浮动按钮动效可配置化设计方案

**2026 年 12 月 8 日 · 已实施（未提交）**

## 实施记录

实施时与下文草案的差异：

- **每种设计语言都显式声明六个新槽位。** AntDesign 原本没有 `MotionScheme`，现新增 `AntDesignMotionScheme`，其值与内置默认相同；PrimeNG、Shadcn 不再“沿用内置默认”，各自给出依据源码的定义（见[设计语言默认值](#设计语言默认值)）。`ComponentMotionCoverageTests` 对三种语言的每个变体检查六个槽位都已声明及关键取值。
- **PrimeNG 的取值。** 宽度取 `StateTransitionDuration`（PrimeUIX `transition.duration`：Aura、Lara 0.2s，Nora 0）与 CSS `ease`，Nora 因此没有宽度动画；浮动按钮菜单同 SpeedDial（PrimeUIX 3.1.1：从 0 缩放 200 ms、`cubic-bezier(0.4, 0, 0.2, 1)`，整体缩放代替逐项缩放）；回到顶部同 ScrollTop（300 ms `ease` 淡入淡出）。
- **Shadcn 的取值。** 没有浮动按钮与回到顶部组件：菜单沿用其锚定浮层的 `AnchoredMotion`，回到顶部为进出 Token 的淡入淡出。
- **标题动效。** 没有在宽度动效里加透明度轨道，而是 `NavigationRailMotion.TitleMotion` 属性：展开时在各顶层项的标题与箭头上播放。默认 `null`；AntDesign 与 PrimeNG 设为淡入，Shadcn 不设。
- **自定义定义类型。** 公开的内置类型为 `NavigationRailMotion`（`IsCollapsing`、`FoldsOpenLists`、`TitleMotion`）与 `FloatButtonMenuMotion`（`IsEntering`，实现 `IPlacementAwareMotion`），位于 `AtomUI.Core`，设计语言程序集可直接构造。
- **时长属性。** `ExpandMotionDuration`、`MenuMotionDuration`、`MotionDuration` 不再由主题设置；为 0 时不覆盖，动效用自身时长。共享的 `MotionDuration` 默认 200 ms，`AbstractBackTopFloatButton` 与其宿主因此把该属性的默认值改为 0。
- **待定问题按默认处理：** 1 加 `FoldsOpenLists`；2 保留 `ExpandMotionDuration` 作为时长覆盖；3 Gallery 外壳不纳入。
- **未覆盖：** Shadcn 分组标题在图标模式下的淡出上移（`-mt-8 opacity-0`）没有实现，AtomUI 折叠时仍立即隐藏根层分组标题。

本方案让四处写死的组件动效改为可配置：`SideNav` 折叠与展开、`SideNav` 子项列表的收起与展开、`FloatButtonGroup` 菜单的出现与收起、`BackTop` 的出现与隐藏。每处都由设计语言给出默认值，应用可以按实例或样式覆盖，也可以关闭。

[问题](#问题) · [业界依据](#业界依据) · [原则](#原则) · [设计](#设计) · [设计语言默认值](#设计语言默认值) · [实施阶段](#实施阶段) · [待定问题](#待定问题)

## 问题

AtomUI 已有一套组件动效的选取机制：`MotionSlot` 标识一个组件动效，设计语言通过 `MotionScheme.TryGetMotion` 给出自己的定义，未给出时用 `PopupMotionDefaults.CreateForSlot` 的内置默认。控件以 `{atom:MotionResource Slot}` 或 `ComponentMotionSelection.TryResolve(owner, property, slot)` 取用。`TreeView` 的 `OpenMotion` / `CloseMotion`、`Collapse` 与 `Expander` 的内容视口、各弹层的 `OpenMotion` / `CloseMotion` 都走这套机制。

下面四处绕开了它，动效写死，设计语言无法指定，应用也无法替换：

| 位置 | 现状 |
| --- | --- |
| `SideNav` 折叠宽度 | 工作区中的 `SideNavTheme.axaml` 用 `DoubleTransition` 写死 `MotionDurationSlow` 与 `0.2,0,0,1`。 |
| `SideNav` 子项列表 | `SideNavItemTheme.axaml` 在 `Motion.Enter` / `Motion.Leave` 中直接写 `<atom:ExpandMotion />` / `<atom:CollapseMotion />`，不走 `InlineExpand` / `InlineCollapse`。 |
| `FloatButtonGroup` 菜单 | `FloatButtonGroup.cs:874-884` 在代码中按 `MenuPlacement` 构造 `Move*InMotion` / `Move*OutMotion`，缓动写死为 `CubicEaseOut` / `CubicEaseIn`，时长为 `MotionDurationMid`。 |
| `BackTop` | `BackTopFloatButtonTheme.axaml` 两套模板中直接写 `FadeInMotion` / `FadeOutMotion`，缓动写死为 `QuadraticEaseOut`。 |

其中三处的写死值与 antd 不一致（见下节）。

## 业界依据

以下均已在源码中核对：antd 为本地 `ReferenceProjects/ant-design`（`dfe2d557a8`），rc-menu 为 `@rc-component/menu@1.6.3`，shadcn/ui 为 `apps/v4/registry/new-york-v4/ui/sidebar.tsx`（main 分支）。

**antd Menu（`inlineCollapsed`）**

- 宽度：菜单根 `transition: width motionDurationSlow cubic-bezier(0.2, 0, 0, 1)`（`menu/style/index.ts:599`），折叠时 `width: collapsedWidth`（`vertical.ts:167`）。应用只切换 `inlineCollapsed`。
- 已展开的内联子菜单：rc-menu 在模式切换时缓存展开键并关闭子菜单，`InlineSubMenuList` 以 collapse 动效（高度与透明度，`motionDurationMid`）收起，动效结束后才移除；展开时恢复缓存的展开键并以同一动效展开（`Menu.js:129-156`、`InlineSubMenuList.js`）。
- 标题：折叠时立即隐藏，展开时 `opacity motionDurationSlow motionEaseInOut` 淡入（`index.ts:445-450`）。

**antd FloatButton**

- `BackTop`：`motionName: fade`（`BackTop.tsx:104`），fade 动效为 `motionDurationMid`、`linear`（`style/motion/fade.ts:59-70`）。
- 分组菜单：`transition: all motionDurationSlow`（CSS 默认缓动 `ease`），出现时从触发按钮一侧平移一个按钮尺寸并淡入，收起时反向（`float-button/style/group.ts:86-140`）。

**shadcn/ui Sidebar（`collapsible="icon"`）**

- 宽度：`transition-[width] duration-200 ease-linear`（第 221、232 行），`SIDEBAR_WIDTH_ICON = 3rem`。
- 分组标题：`transition-[margin,opacity] duration-200 ease-linear`，图标模式下 `-mt-8 opacity-0`（第 408-409 行）。
- 子菜单：图标模式下 `hidden`，立即隐藏，没有收起动效（第 647 行）。
- 菜单按钮标题：`overflow-hidden` 截断，没有淡入淡出（第 477 行）。

三套规格在时长、缓动和子菜单是否有动效上都不同，所以这些动效需要由设计语言决定。

## 原则

沿用 `TreeView` 已有的约定，不新造机制：

1. **取值顺序。** 实例或样式设置的动效属性优先；未设置时取当前设计语言 `MotionScheme` 给出的槽位定义；设计语言未给出时取内置默认（以 antd 为准）。设计语言返回 `true` 且定义为 `null` 表示该语言关闭这个动效。
2. **属性为 `null` 表示不播放**，状态直接到位。
3. **总开关不变。** 控件的 `IsMotionEnabled` 与全局 `EnableMotion` 关闭时一律不播放。
4. **时长属性保留为覆盖入口。** 已有的 `ExpandMotionDuration`、`MenuMotionDuration`、`MotionDuration` 仍以 `Motion.DurationOverride` 覆盖时长，默认值改为读取槽位定义自身的时长 Token，不再在主题里另写一个 Token，以免与设计语言的定义冲突。
5. **控件自己负责自身的动效。** 示例与应用只切换状态，不为控件补写动画。

## 设计

### 1. 新增槽位

在 `MotionSlot` 末尾追加（追加不改变既有枚举值）：

| 槽位 | 用途 |
| --- | --- |
| `SideNavCollapse`、`SideNavExpand` | `SideNav` 折叠为图标栏与展开时的宽度及标题动效 |
| `FloatButtonMenuOpen`、`FloatButtonMenuClose` | `FloatButtonGroup` 菜单的出现与收起 |
| `BackTopShow`、`BackTopHide` | `BackTop` 的出现与隐藏 |

`SideNav` 子项列表不新增槽位，复用已有的 `InlineExpand` / `InlineCollapse`，与 `Collapse`、`Expander`、`TreeView` 一致。

### 2. `SideNav`

**公共属性**

| 属性 | 类型 | 默认 |
| --- | --- | --- |
| `CollapseMotion` | `AbstractMotion?` | 未设置时取 `SideNavCollapse` 槽位 |
| `ExpandMotion` | `AbstractMotion?` | 未设置时取 `SideNavExpand` 槽位 |
| `SubMenuOpenMotion` | `AbstractMotion?` | 未设置时取 `InlineExpand` 槽位 |
| `SubMenuCloseMotion` | `AbstractMotion?` | 未设置时取 `InlineCollapse` 槽位 |

子项列表的两个属性放在 `SideNav` 上而不是 `SideNavItem` 上：`SideNavItem` 由控件生成，应用不直接接触，`TreeView` 也是在根控件上配置子项动效。`SideNavItem` 按 `TreeViewItem.HandleExpandedChanged` 的方式，用 `ComponentMotionSelection.TryResolve` 从所属 `SideNav` 解析并写入视口的 `Motion.Enter` / `Motion.Leave`。

**宽度动效的播放**

- `SideNavCollapseFrame` 改为实现 `IMotionLayout`，去掉主题中的 `CollapseProgress` 过渡。`IsCollapsed` 变化时，控件解析 `CollapseMotion` 或 `ExpandMotion`，用 `ComponentMotionSelection.Play` 在框架上播放；动效中的 `Collapse(Direction.Right)` / `Expand(Direction.Right)` 布局轨道驱动收窄进度。
- `IMotionLayout` 的约定补一句：收起后的尺寸由控件决定。`ContentViewport` 收起为 0，`SideNavCollapseFrame` 收起为 `InlineCollapsedWidth`。
- 中途反向由动效系统的取消与替换处理，控件不另存播放状态。
- 定义为 `null` 或动效关闭时，进度直接到 0 或 1。

**标题与分组标题**

标题、箭头和分组标题的淡入淡出作为宽度动效的一部分：同一个动效定义里，除布局轨道外再声明作用于标题的透明度轨道。这样“折叠/展开”一个动作只有一处配置。内置默认对应 antd：折叠时标题立即隐藏，展开时以 `MotionDurationSlow`、`MotionEaseInOut` 淡入。实现上 `SideNavItemHeader` 以附加属性接收来自 `SideNav` 的标题进度，替换当前写在主题里的 `Opacity` 过渡。

### 3. `FloatButtonGroup`

**公共属性**：`MenuOpenMotion`、`MenuCloseMotion`（`AbstractMotion?`），未设置时取 `FloatButtonMenuOpen` / `FloatButtonMenuClose` 槽位。

平移方向和距离取决于 `MenuPlacement` 与触发按钮尺寸，这是运行时数值，不能写进静态的槽位定义。槽位定义因此实现 `IPlacementAwareMotion`：`Resolve` 接收的 `PlacementMotionContext` 中，`Placement` 由 `MenuPlacement` 映射（`Top` → `PlacementMode.Top` 等），`AnchorBounds` 为触发按钮的尺寸，定义据此计算方向与距离。现有 `UpdateMenuMotion` 中的 `switch` 移入内置默认定义。

### 4. `BackTop`

**公共属性**：`ShowMotion`、`HideMotion`（`AbstractMotion?`），未设置时取 `BackTopShow` / `BackTopHide` 槽位。主题中的两段 `FadeInMotion` / `FadeOutMotion` 改为 `{atom:MotionResource BackTopShow}` / `{atom:MotionResource BackTopHide}`，由控件属性优先覆盖。

### 5. 应用用法

```xml
<!-- 默认：跟随设计语言 -->
<atom:SideNav IsCollapsed="{Binding Collapsed}" />

<!-- 关闭宽度动效，子项列表动效保留 -->
<atom:SideNav CollapseMotion="{x:Null}" ExpandMotion="{x:Null}" />

<!-- 自定义宽度动效 -->
<atom:SideNav>
    <atom:SideNav.CollapseMotion>
        <atom:SideNavWidthMotion Collapsing="True" Easing="CubicEaseOut" DurationToken="MotionDurationMid" />
    </atom:SideNav.CollapseMotion>
</atom:SideNav>
```

`SideNavWidthMotion` 是公开的内置定义类型，带 `Collapsing`、`TitleFade` 等开关，便于应用在不写 `Build` 的情况下调整。

## 设计语言默认值

| 动效 | AntDesign（与内置默认相同） | PrimeNG | Shadcn |
| --- | --- | --- | --- |
| `SideNavCollapse` / `SideNavExpand` | 宽度 `MotionDurationSlow`，`0.2,0,0,1`；子项列表随之收起与展开；展开时标题 `MotionDurationSlow` `MotionEaseInOut` 淡入 | 宽度 `StateTransitionDuration`（Aura、Lara 0.2s，Nora 0），CSS `ease`；子项列表随之收起与展开；标题同时长淡入 | 宽度 200 ms 线性；子项列表立即隐藏与显示；标题不淡入 |
| `FloatButtonMenuOpen` / `Close` | 按钮尺寸位移加淡入淡出，`MotionDurationSlow`，CSS `ease` | 从 0 缩放加淡入淡出，200 ms，`cubic-bezier(0.4, 0, 0.2, 1)`（SpeedDial） | 4 px 位移加淡入淡出，进出 Token（`AnchoredMotion`） |
| `BackTopShow` / `BackTopHide` | 淡入淡出，`MotionDurationMid`，线性 | 淡入淡出，300 ms，CSS `ease`（ScrollTop） | 淡入淡出，进出 Token |

`SideNav` 子项列表沿用 `InlineExpand` / `InlineCollapse` 槽位，三种语言的定义不变（均为内置默认）。

与现状相比，AntDesign 有两处改变：`FloatButtonGroup` 菜单时长由 `MotionDurationMid` 改为 `MotionDurationSlow`、缓动改为 `ease`；`BackTop` 缓动由 `QuadraticEaseOut` 改为线性。

## 实施阶段

1. 新增槽位与内置默认定义（`SideNavWidthMotion`、浮动按钮菜单与 `BackTop` 的定义），`IMotionLayout` 约定补充。
2. `SideNav`：四个动效属性、`SideNavCollapseFrame` 实现 `IMotionLayout`、标题进度、子项列表改走槽位；删除主题中的 `CollapseProgress` 过渡与标题 `Opacity` 过渡。
3. `FloatButtonGroup` 与 `BackTop`：动效属性与槽位。
4. Shadcn `MotionScheme` 增加 `SideNavCollapse` / `SideNavExpand` 定义。
5. 文档：SideNav overview 第 5.2 节与 token.md、FloatButton 文档、`IMotionLayout` 注释、角色拆分设计的偏离记录。

**测试**

- 每种设计语言下每个槽位解析到的定义（类型、时长、缓动）。
- 属性设置优先于槽位；设为 `null` 时状态直接到位。
- `SideNav`：折叠全程绘制宽度不超过起始宽度；中途反向；非拉伸对齐时期望宽度随动效变化；Shadcn 下子项列表立即隐藏。
- `FloatButtonGroup`：四个 `MenuPlacement` 的平移方向与距离。
- 关闭 `IsMotionEnabled` 后均不播放。

## 待定问题

1. **Shadcn 下 `SideNav` 折叠时子项列表的处理。** shadcn 在图标模式下直接隐藏子菜单。若只改 `SideNav` 的行为而不改 `InlineCollapse` 槽位，需要一个只在折叠时生效的开关（例如 `SideNavWidthMotion.FoldsOpenLists`）。默认：加这个开关，Shadcn 定义设为 `false`，内置默认为 `true`。
2. **`SideNavItem.ExpandMotionDuration` 的去留。** 子项动效改由 `SideNav` 的属性和槽位提供后，它只剩覆盖时长的作用。默认：保留，作为 `Motion.DurationOverride` 的入口，与 `Collapse.MotionDuration` 一致。
3. **Gallery 外壳侧栏宽度。** `GalleryShellView` 在代码中写死 `CubicEaseOut` 与 `MotionDurationMid`，对应 antd `Layout.Sider` 的 `transition: all motionDurationMid`（缓动 `ease`）。默认：不纳入本方案，单独改为 `ease` 并在注释中注明依据。

## 全局排查与修复（2026 年 12 月 8 日）

在上述四处之后，对全部控件程序集（`AtomUI.Controls`、`AtomUI.Controls.Shared`、`AtomUI.Desktop.Controls`、DataGrid、ColorPicker、Extras）逐一排查了每个动效与过渡的入口：主题中的 `Motion.Enter` / `Leave`、`OpenMotion` / `CloseMotion` 与 `MotionResource`，代码中的 `Motion.Set*`、`PlayAsync`、`ComponentMotionSelection`、直接构造的动效与关键帧动画，以及字面量时长与缓动。排查口径：动效是否由设计语言决定、应用能否覆盖、主题是否覆盖了设计语言的时长、方向是否随放置与翻转、设计语言是否漏写槽位。

**已修复**

| 问题 | 修复 |
| --- | --- |
| Collapse、Expander、TreeView 的主题把内部 `MotionDuration` 设为 `MotionDurationSlow` 并作为时长覆盖，设计语言给 `InlineExpand` / `InlineCollapse` 的时长不生效 | 主题不再设置；三者的 `MotionDuration` 默认 0，经 `MotionDurationOverrideConverter` 只在大于 0 时覆盖。AntDesign 因此回到 antd collapse 动效的 `motionDurationMid` |
| TreeView 在设计语言未声明时用自带的 `CubicEaseOut` / `CubicEaseIn` 兜底，与 Collapse、Expander 不一致 | 改用 `ComponentMotionSelection.Resolve`，与其他控件同取内置默认；保留其自上而下的布局方向 |
| Badge 的出现与消失写死 `ExponentialEaseOut` / `In`，不可配置，也与 antd 不符 | 新增 `BadgeShow` / `BadgeHide` 槽位与 `CountBadge`、`DotBadge` 的 `ShowMotion` / `HideMotion`；未设置时取槽位，显式设置（含 `null`）优先。AntDesign 同 antd：`MotionDurationSlow`、`motionEaseOutBack` |
| PrimeNG、Shadcn 未声明 14 个槽位（`HorizontalMenu`、`NavigationMenu`、`Drawer`、`OverlayMask`、`InlineExpand/Collapse`、`Message`、`Notification`），悄悄退回 antd | 逐项按源码声明（见下表）；新增公开的 `EdgeSlideMotion`，供设计语言描述抽屉与 Toast |
| Masonry、Tabs 指示条写死 `CubicEaseOut` | 读取全局 `MotionEaseOut` Token |
| Tabs 拖动排序预览写死 160 ms `CubicEaseOut` | 读取 `MotionDurationMid` 与 `MotionEaseOut` |
| 滚动条分隔块淡入写死 0.1s | 使用 `MotionDurationFast` Token（antd 同为 0.1s） |

**检查后无需修改**：Popup、Drawer、Dialog、Message、Notification 只把时长作为后备值；Drawer 在从右到左时不镜像，滑入方向正确；Notification 位置是屏幕边缘，从右到左时的镜像是有意的；按钮按下的缓动有 Token 覆盖；Wave 效果由各语言的 `GetInteractionEffect` 决定；进度条循环、Switch 加载、Carousel 进度、MarqueeLabel、BorderBeam、文字特效、全屏标题栏与回到顶部的滚动动画属于循环、特效或平台行为，时长由属性或 Token 控制，不属于设计语言的组件动效槽位。

**PrimeNG 与 Shadcn 的新增声明**

| 槽位 | PrimeNG（PrimeUIX 3.1.1） | Shadcn（shadcn/ui、tw-animate-css 1.4.0、sonner 2.0.8） |
| --- | --- | --- |
| `HorizontalMenu*`、`NavigationMenu*` | 同其他锚定浮层（`p-anchored-overlay`）：缩放淡入，进出 Token | 同其他锚定浮层：`AnchoredMotion` |
| `Drawer*` | 平移 100%，0.5s，`cubic-bezier(0.32, 0.72, 0, 1)`，不淡入 | Sheet：平移 100%，打开 500 ms、关闭 300 ms，`ease-in-out`，不淡入 |
| `OverlayMask*` | 0.3s `ease`（`mask.transition.duration`） | 150 ms `ease`（`fade-in-0`） |
| `InlineExpand/Collapse` | 0.2s `ease-out`（`p-collapsible`） | 0.2s `ease-out`（`accordion-down/up`） |
| `Message*`、`Notification*` | Toast：自上或下边缘平移 100% 并淡入，0.3s `ease` | Sonner：自上或下边缘平移 100% 并淡入，400 ms `ease` |
| `BadgeShow/Hide` | 声明为关闭（徽标无动画） | 声明为关闭（徽标无动画） |

`ComponentMotionCoverageTests` 现检查：PrimeNG 与 Shadcn 在每个变体中声明全部槽位（只有 Badge 可声明为关闭）；AntDesign 的每个槽位都能解析到动效（自身声明或内置的 antd 定义）。
