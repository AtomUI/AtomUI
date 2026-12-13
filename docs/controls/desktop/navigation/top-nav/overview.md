# TopNav 桌面版架构设计

本文档定义 `AtomUI.Desktop.Controls.TopNav` 桌面版的设计定位、公共契约、状态模型、视觉主题关系和兼容边界。通用控件研发约束见 [控件研发标准](../../../../engineering/development/control-development-guidelines.md)，内部实现原理见 [TopNav 桌面版实现原理](implementation.md)，Semantic Part 契约见 [TopNav Semantic Part 契约](semantic-part.md)，Token 设计见 [TopNav Token 设计](token.md)，设计和契约变化记录见 [TopNav Changelog](changelog.md)。

`TopNav` 与 `SideNav` 共用条目数据模型、选择状态、项激活事务和导航弹层。这些共享契约由 SideNav 文档维护，本文只说明 `TopNav` 的差异：

- 条目数据模型：[SideNav 桌面版架构设计第 8.1 节](../side-nav/overview.md#81-条目数据模型)。
- 项激活事务：[SideNav 项激活事务设计](../side-nav/item-activation-design.md)。
- 导航弹层与 `NavFlyoutPresenterToken`：[SideNav 实现原理第 5.3 节](../side-nav/implementation.md#53-导航弹层)、[SideNav Token 设计第 7 节](../side-nav/token.md#7-navflyoutpresentertoken)。

## 1. 控件定位

| 项 | 值 |
| --- | --- |
| NuGet 包 | `AtomUI.Desktop.Controls` |
| .NET 命名空间 | `AtomUI.Desktop.Controls` |
| AXAML 命名空间 | `https://atomui.net` |
| Gallery 页面 | `controlgallery/AtomUIGallery/ShowCases/Navigation/Nav`（与 `SideNav` 示例同页） |
| 控件状态 | Stable |

`TopNav` 是顶部导航控件：把条目树的顶层节点排成一行，标出选中节点所在的顶层项（Light 样式使用活动指示条）。带子条目的顶层节点在项下方打开级联导航弹层。

它只为顶层条目生成容器，子条目不生成导航容器，只出现在弹层中。它不负责：

- 路由、页面生命周期和业务命令编排（同 `SideNav`）。
- 自身宽度与高度：控件从不设置或强制 `Width` / `Height`，项所在行的最小高度来自 `MenuHorizontalHeight` Token，`Padding`、边框与底部分隔线在此之外叠加。
- 溢出折叠：放不下的项不会收进溢出菜单。
- 弹层交互：级联、悬停延时、窗口失活关闭和弹层滚动属于 `Menu` 家族；控件不创建 `Popup`、不订阅全局输入、不实现悬停计时器。

## 2. 设计语言

`TopNav` 表达“一级模块切换 + 当前所在模块”的语义。被选中的顶层项显示选中状态；子孙被选中的顶层项显示“位于选中路径”的状态，二者视觉相同。Light 样式在行底部绘制分隔线，Ant Design 和 Shadcn 通过指示条表达悬浮、打开与选中路径，PrimeNG 通过背景强调活动项；Dark 样式使用选中背景，不显示指示条与底部分隔线。

## 3. API 与契约模型

### 3.1 控件 API

| API | 类型 | 语义 |
| --- | --- | --- |
| `ItemTemplate` | `IDataTemplate?` | 标题模板，接收当前 `INavNode`。节点的 `HeaderTemplate` 优先，两者均为空时显示 `Header`。同样适用于弹层。 |
| `SelectedItem` | `INavNode?` | 已提交的选择，双向绑定入口。选中顶层节点时该项为 `:selected`；选中更深的节点时其顶层祖先的项为 `:selected-path`；不打开任何弹层。 |
| `DefaultSelectedPath` | `TreeNodePath?` | 每次加载且无选择时选中的路径，完全匹配才选中；不打开弹层。 |
| `IsDarkStyle` | `bool` | 行、项与弹层使用 Dark Token。 |
| `IsMotionEnabled` | `bool` | 项的状态过渡与弹层开关动效；未设置时取 `EnableMotion` Token。 |
| `IsPopupPinnedOpen` | `bool` | 让一个顶层项的弹层保持打开：保留已打开或已钉住的弹层，否则由第一个可用且带子条目的顶层项打开；值转发给该项的 `FlyoutHost`。 |

`TopNav` 没有 `Header` / `Footer`、`ItemSpacing`、`IsItemBackgroundEnabled`、`IsAccordion`、`DefaultExpandedPaths` 或折叠状态；项之间的间距来自 `HorizontalItemMargin` Token。

### 3.2 事件

| 事件 | 参数 | 语义 |
| --- | --- | --- |
| `NodeSelected` | `NavNodeSelectedEventArgs`（`Node`） | 与 `SideNav` 相同：用户激活叶子（行内或弹层中）、赋值 `SelectedItem`、应用 `DefaultSelectedPath`。 |
| `ItemClick` | `NavItemClickEventArgs`（`Node`） | 每次用户激活节点、命令执行之后派发。叶子跟在选择与 `NodeSelected` 之后；被指针激活的带子条目顶层节点跟在打开弹层之后。键盘打开弹层不派发。 |

### 3.3 伪类与模板部件

`TopNavPseudoClass`：控件上的 `:dark`、`:light`，项上的 `:selected`、`:selected-path`、`:keyboard-active`、`:open`（弹层打开）。项容器是 internal 类型。

| Template Part | 所在模板 | 职责 |
| --- | --- | --- |
| `PART_ItemsPresenter` | `TopNav` | 承载顶层条目，默认横向 `StackPanel`。 |
| `PART_HorizontalLine` | `TopNav` | Light 样式下的底部分隔线；Dark 样式隐藏。 |
| `PART_FlyoutHost` | 项 | 在项下方打开导航弹层的 `FlyoutHost`。 |
| `PART_Header` | 项 | 项的命中与锚点区域，承载图标、文字与指示条。 |
| `PART_ActiveIndicator` | 项 | 底部活动指示条。 |

### 3.4 Semantic Part 契约摘要

`TopNav` 是唯一 public owner，声明 `root`（隐式）、行内顶层项 `item`、`itemIcon`、`itemContent`，弹层内容 `subMenu.item`、`subMenu.itemIcon`、`subMenu.itemContent`、`subMenu.itemTitle`、`subMenu.list`，以及 `popup.root`。行内没有分组标题和分组列表，因此没有顶层 `itemTitle` / `list`。完整定义见 [TopNav Semantic Part 契约](semantic-part.md)。

## 4. 行为与状态模型

可先绑定 `SelectedItem` 再加入数据。节点随后接入树时，控件会补齐已显示祖先的选中标记，保持子菜单开合状态，也不会重复派发 `NodeSelected`。删除、替换或重置集合后，已离开树的选择会清空。节点按实例区分，重新加入同键节点不会自动恢复选择。

钉住弹层时，原入口被禁用、移除或失去全部子项后，控件会按显示顺序选出可用入口。没有候选项时关闭弹层，出现候选项后恢复钉住。

### 4.1 根分组与分隔线

- 根层 `NavGroup` 被展平：其条目按顺序作为顶层条目放入行中，分组标题不显示。因此同一棵条目树可以交给 `TopNav` 或 `SideNav`。
- 根层 `NavDivider` 显示为两个项之间的竖线。
- 弹层中的分组与分隔线按 `Menu` 家族的分组与分隔线呈现（[导航弹层](../side-nav/implementation.md#53-导航弹层)）。

### 4.2 项激活

`TopNav` 使用与 `SideNav` 相同的激活事务与提交序列，差异只在父动作和键盘入口：

| 激活目标与入口 | 行为 |
| --- | --- |
| 叶子：指针释放 / Enter / Space | 提交序列：选择、`NodeSelected`、命令、`ItemClick`。 |
| 带子条目的顶层节点：指针释放 | 打开该项的弹层（已打开则保持），再执行命令、派发 `ItemClick`；选择不变。 |
| 带子条目的顶层节点：Down / Enter / Space | 只打开弹层并把焦点移入第一项，不执行命令、不派发 `ItemClick`。 |
| 弹层中的叶子 | 提交序列，然后关闭弹层。 |
| 弹层中带子条目的节点 | 由 `Menu` 家族打开子菜单，不提交。 |

### 4.3 键盘

整个控件是一个 Tab 停靠点并自己持有焦点。Right / Left 在可用的顶层项之间移动并循环（RTL 布局下互换）；Down、Enter、Space 打开 active 父项的弹层并把焦点移入；Enter / Space 激活 active 叶子；焦点在控件上时 Escape 关闭打开的弹层。叶子上的 Down、Up、Home、End 不被使用。弹层内的按键属于 `Menu` 家族；键盘打开的弹层关闭后（含弹层内 Escape），焦点回到该项。焦点描边规则与 `SideNav` 相同。

### 4.4 弹层

- 第一层弹层通过项的 `FlyoutHost` 在项下方打开（`Bottom`，间距 `TopLevelItemPopupMarginToAnchor`），宽度不小于该项；悬停打开与离开关闭各 400 ms 延时。
- 第一层弹层打开时向下滑入、关闭时向上滑出（`MotionDurationMid`）；级联子菜单按 placement 与 RTL 原点规则缩放。规格见 [弹层组件动效架构](../../../../architecture/systems/motion/popup-motion.md)。
- 弹层在首次打开时创建；弹层中的项以 `:nav-selected` 标出选中节点，以 `:selected-path` 标出其祖先。

### 4.5 交互状态

`Disabled` 由节点 `IsEnabled`、命令 `CanExecute` 和祖先禁用共同决定。悬浮、`:open`、`:selected`、`:selected-path` 驱动文字、背景与指示条。按住与 `:keyboard-active` 在行内项上没有专属背景，键盘 active 项由焦点描边表达。动效开启时背景使用 `StateTransitionDurationSlow`，文字与指示条颜色使用 `StateTransitionDuration` 过渡。自动化提供单选列表和列表项选择。叶子项可调用，父项可展开或收起弹层。查询未呈现的深层选择不会打开菜单。

## 5. 视觉与主题模型

| 主题文件 | 职责 |
| --- | --- |
| `TopNav/Themes/TopNavTheme.axaml` | 行：背景、高度、底部分隔线、横向 ItemsPanel；Dark 背景并隐藏分隔线。 |
| `TopNav/Themes/TopNavItemTheme.axaml` | 项：`FlyoutHost`、图标、文字、指示条，状态颜色与指示条动效，弹层宿主设置。 |
| `TopNav/Themes/TopNavGroupItemTheme.axaml` | 根分组：只有 `ItemsPresenter`，延续行。 |
| `TopNav/Themes/TopNavDividerItemTheme.axaml` | 竖向分隔线。 |
| `Nav/Flyout/Themes/*.axaml` | 导航弹层外观（与 `SideNav` 共用）。 |

主题映射规则：

- 行背景 `ItemBg`，Dark 为 `DarkMenuBg`。
- Light：悬浮或 `:open` 时背景 `HorizontalItemHoverBg`；选中或位于选中路径时文字 `HorizontalItemSelectedColor`、背景 `HorizontalItemSelectedBg`。活动指示条只在 Light 样式显示，悬浮、`:open`、选中或位于选中路径时着色为 `HorizontalActiveBarColor`，宽度 `ActiveBarScaleX`、高度 `ActiveBarHeight`。
- Dark：选中或位于选中路径时文字 `DarkItemSelectedColor`、背景 `DarkItemSelectedBg`；不显示指示条。
- 未选中且不在选中路径时悬浮文字为 `ItemHoverColor` / `DarkItemHoverColor`。
- 危险项使用 `DangerItemColor` / `DangerItemHoverColor` 及 Dark 对应 Token；禁用文字颜色优先于选中与路径文字颜色，保留当前位置标记。
- 项圆角 `HorizontalItemBorderRadius`，项外边距 `HorizontalItemMargin`。

## 6. 控件家族或集成关系

- `SideNav`：共用数据模型、选择状态、激活、键盘焦点状态与导航弹层，不共享控件基类。
- `Menu` 家族：弹层是 `MenuFlyout` 的导航子类，由 `FlyoutHost` 打开。
- Popup 钉住打开：`IsPopupPinnedOpen` 遵循 [Popup 钉住打开设计](../../other/popup/popup-pinned-open-design.md)，供 Gallery 语义预览使用。
- Gallery：Nav ShowCase（侧栏标签 “SideNav / TopNav”）展示 TopNav 基本用法与 Dark、默认选中路径、ItemsSource、命令与 `ItemClick`、分组/分割线/危险项、语义样式示例和钉住弹层的 Semantic Parts 预览。

## 7. 兼容性不变量

- 只为顶层条目生成容器；根分组展平，标题不显示。
- 不设置自身 `Width` / `Height`；不做溢出折叠。
- 选择不打开弹层；选中更深的节点时顶层祖先显示选中路径。
- 提交顺序、superseded 规则和程序化选择边界与 [项激活事务设计](../side-nav/item-activation-design.md) 一致。
- 键盘打开带子条目的顶层项时不执行命令、不派发 `ItemClick`。
- 控件不创建 `Popup`、不订阅全局输入、不实现悬停计时器；弹层首次打开时创建。
- 第一层弹层在项下方打开并向下滑入。

## 8. 专项模型

不适用：`TopNav` 没有独立于第 3、4 节的专项模型；条目数据模型、项激活与导航弹层由 SideNav 文档维护（见文首链接）。

## 9. 文档导航与验证策略

关联文档：

- [TopNav 桌面版实现原理](implementation.md)
- [TopNav Semantic Part 契约](semantic-part.md)
- [TopNav Token 设计](token.md)
- [TopNav Changelog](changelog.md)
- [SideNav 项激活事务设计](../side-nav/item-activation-design.md)

| 层次 | 验证内容 |
| --- | --- |
| 文档 | `git diff --check`；相对链接有效。 |
| Public API | `TopNav` 属性、事件与本文一致。 |
| 结构 | 只生成顶层容器；根分组展平；根分隔线为竖线。 |
| 激活与键盘 | 第 4.2、4.3 节的矩阵与按键表；RTL；弹层关闭后焦点返回。 |
| 弹层 | 在项下方打开、宽度不小于项、向下滑入；首次打开才创建；钉住打开。 |
| Semantic Part | descriptor 与 [Semantic Part 契约](semantic-part.md) 一致；`item*` 不命中弹层内容。 |
| Token / Theme | `TopNavToken`、`NavFlyoutPresenterToken` 与三套设计语言；Light / Dark 指示条与选中路径视觉。 |
| 性能与状态 | `--verify-sidenav-states` 中的 TopNav 检查（弹层惰性创建、全局输入订阅）。 |
| Gallery | Nav ShowCase 的 TopNav 示例走查。 |
