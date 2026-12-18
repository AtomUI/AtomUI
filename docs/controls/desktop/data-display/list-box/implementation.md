# ListBox 桌面版实现原理

本文档描述 ListBox 桌面版的内部源码结构、状态流转、容器生命周期、过滤、点击、空状态和 CandidateList 复用边界。公共设计与 API 契约见 [ListBox 桌面版架构设计](overview.md)，Semantic Part 契约见 [ListBox Semantic Part 契约](semantic-part.md)，Token 语义见 [ListBox Token 设计](token.md)，变化记录见 [ListBox Changelog](changelog.md)。

## 1. 实现定位

ListBox 的实现目标是在 Avalonia `ListBox` 基类上增加 AtomUI 的视觉、Token、空状态、选中指示器、过滤高亮和候选列表复用能力，并保持 Avalonia selection model 与 keyboard navigation 语义稳定。

本文档覆盖 `ListBox`、`ListBoxItem`、ListBox token、AXAML theme、虚拟化上下文接口和 CandidateList 继承关系。具体属性注册、CLR wrapper 和小型 guard 逻辑仍应直接阅读源码。

## 2. 源码文件结构

主要源码：

- `src/AtomUI.Desktop.Controls/ListBox/ListBox.cs`：public API、事件、容器生成、分割线同步、空状态、过滤、选择拦截、键盘导航和容器释放。
- `src/AtomUI.Desktop.Controls/ListBox/ListBoxItem.cs`：条目容器、点击 routed event、选中指示器状态、过滤文本展示状态、分割线状态、pointer selection 协同和动效启停。
- `src/AtomUI.Desktop.Controls/ListBox/ListBoxItemClickedEventArgs.cs`：`ItemClicked` 事件参数。
- `src/AtomUI.Desktop.Controls/ListBox/ListBoxToken.cs`：ListBox 专属 Token 定义。
- `src/AtomUI.Desktop.Controls/ListBox/Themes/ListBoxTheme.axaml`：root 模板、ScrollViewer、ItemsPresenter、EmptyIndicator、root 圆角内容裁剪和 root 样式。
- `src/AtomUI.Desktop.Controls/ListBox/Themes/ListBoxItemTheme.axaml`：条目模板、选中指示器、普通内容、过滤高亮文本、分割线和条目状态样式。
- `src/AtomUI.Desktop.Controls/Primitives/CandidateList/CandidateList.cs`：基于 ListBox 的候选项列表扩展。
- `src/AtomUI.Desktop.Controls/ListBox/ListBox.Filter.cs`：按源位置维护匹配结果，提交过滤状态和已实现行的展示。

## 3. 核心类职责

`ListBox` 是列表根控件，负责注册 token scope、创建 `ListBoxItem` 容器、绑定 root 状态到 item 状态、处理空状态、过滤条目、阻止不可选择状态下的 selection 更新、派发 `ItemClicked` 和释放退休容器。

`ListBoxItem` 是条目容器，继承 Avalonia `ListBoxItem`。它负责承载内容、选中状态、pointer 输入、点击 routed event、选中指示器可见性、过滤文本展示输入和条目动效。

`ListBoxToken` 是组件级设计变量层，为 root、item、selected indicator 和 filter highlighter 提供组件语义值。

`CandidateList` 继承 ListBox，增加候选项导航、候选项临时高亮、commit / cancel 事件和最大选择数量控制。它复用 ListBox 的容器生成、过滤、空状态和 item theme。

## 4. 状态与数据流

容器生成流：

```text
Items / ItemsSource
      ↓
ListBox.CreateContainerForItemOverride
      ↓
ListBoxItem
      ↓
PrepareContainerForItemOverride
  生成容器读取当前内容、模板和数据启用状态
  调用方提供的容器保留自身内容和模板
  已实现行同步分割线、过滤状态和候选位置
      ↓
条目 ControlTheme 按尺寸、选中、悬停与过滤状态读取所属列表的外观属性
```

分割线状态流：

```text
视图位置 / IsBorderless
      ↓
ListBox.ApplyRowPresentation / RefreshRowPresentation
      ↓
ListBoxItem.IsSplitLineVisible
      ↓
ListBoxItem.ConfigureEffectiveBorderThickness
  IsSplitLineVisible && BorderThickness.Bottom > 0
      ↓
IsSplitLineEffectiveVisible + EffectiveBorderThickness
      ↓
SplitLineFrame 底边线
```

选择状态流：

```text
Pointer / keyboard event
      ↓
ListBoxItem.OnPointerPressed / OnPointerReleased 或 ListBox.OnKeyDown
      ↓
ListBox.UpdateSelectionFromPointerEvent / UpdateSelectionFromEvent
      ↓
Avalonia Selection model
      ↓
ListBoxItem.IsSelected
      ↓
IsSelectedIndicatorVisible = IsShowSelectedIndicator && IsSelected
```

过滤状态流：

```text
Filter / FilterValue / FilterValueSelector / Items.CollectionChanged / data item changes
      ↓
ListBox.UpdateFilter
      ↓
FilterValueSelector 或默认文本取值
      ↓
IValueFilter.Filter(value, FilterValue)
      ↓
ListBoxItem.FilterHighlightQuery / IsFiltering / IsVisible
      ↓
FilterResultCount + IsEffectiveEmptyVisible
```

空状态流：

```text
ItemCount changed
ItemsSource changed
IsFiltering changed
FilterResultCount changed
      ↓
ConfigureEmptyIndicator
      ↓
IsEffectiveEmptyVisible
      ↓
PART_ScrollViewer hidden / EmptyIndicator shown
```

## 5. 生命周期与模板接入

`ListBox` 静态构造注册三类 class handler：

- `ListBoxItem.ClickedEvent` 收敛到 `HandleListBoxItemClicked`。
- `IsSelectableProperty.Changed` 在关闭可选状态时清空选择。
- `ItemCountProperty.Changed` 触发 `ItemCountChanged`。

`Items.CollectionChanged` 驱动匹配表的增量更新和当前可见容器的分割线刷新。进入视觉树时先计算现有过滤条件，再进行首次布局；重新挂载时按当前数据重算。默认过滤器为 Contains。

`PrepareContainerForItemOverride` 处理当前槽位的数据启用态、分割线和过滤状态。外观由条目主题从逻辑祖先获取；选中标记、悬停配色和过滤高亮只在对应状态取值。退休模板失去模板父级时结束旧 ItemsPresenter 和 ScrollViewer 的注册。

root 模板的 `Frame`（`PixelAlignedBorder`）开启 `IsCornerClippingEnabled`：内容被裁剪到外框圆角的内边缘，条目
hover / selected 背景不会溢出圆角口袋区，视觉上与 CSS `border-radius + overflow: hidden` 一致。外框环由 `Frame`
自身一次绘制（`BorderBrush` = `ColorSplit`，与分割线同色同粗细），不存在二次叠加。实现见 7.6。

`ContainerForItemPreparedOverride` 调用基类同步选择后才进入 `OnItemPrepared`。列表记录行的准备归属。正常回收与虚拟化面板退出共用释放路径，先结束归属再调用 `OnItemClearing`，避免重入重复清理。虚拟化面板从 ItemsPresenter 脱离时还会移除遗留的逻辑子级。仅视觉树临时卸载时保留行的使用关系。

`ClearContainerForItemOverride` 重置行的过滤、输入和动效状态。数据生成的容器还清理内容与启用值。直接提供的行以自身作为不可池化的容器，离开视口时脱离面板，重新实现时使用原实例并与当前选择模型同步。

`ListBoxItem.OnInitialized` 初始化选中指示器状态；初始过渡由共享初始化会话管理，见下节。

### 5.1 Semantic Part 处置

Batch 2 Gate A 审计结论：ListBox 以 Ant Design 6.6.0 新增的 `Listy` 组件为上游基线，公开 `root`、`item` 两个
Semantic Part；`groupHeader` 不适用（ListBox 没有分组功能）。上游证据与 ListView 共用同一基线，详见
[ListView 桌面版实现原理](../list-view/implementation.md) 的 Semantic Part 处置一节（`classNames` / `styles` 均为
`{ root?, item?, groupHeader? }`，全部 6.6.0；`.ant-listy` 为滚动容器，`.ant-listy-item` 为内间距 `itemPaddingBlock ×
itemPaddingInline` + 底部分割线 `colorSplit` + hover `controlItemBgHover`）。

AtomUI 对应审计与映射：

- `root` Part → `ListBox` owner 本身。滚动容器结构（`Frame` + `PART_ScrollViewer` + `ItemsPresenter`）已经存在，
  无结构差距；隐式 Part，不生成 Style，不添加 `.semantic-root`。
- `item` Part → 每个 `ListBoxItem` 容器。已有 `ItemPadding*` 三档、`ItemHoverBg` / `ItemSelectedBg` 与
  `IsMotionEnabled` 背景过渡；与 Listy 基线的差距是条目底部分割线（`borderBottom: colorSplit`），默认视觉对齐与
  ListView 的同一决策一并批准：外框与分割线统一 `ColorSplit`、条目表面直角、`ContentPadding` / `ItemMargin` 归零、
  root `Frame` 开启 `IsCornerClippingEnabled` 内容裁剪、最后一项分割线由 root 外框下边缘闭合（`IsBorderless` 时
  保留）。marker `.semantic-item`
  在 `PrepareContainerForItemOverride` 中用生成常量幂等设置
  （覆盖用户直接提供容器与 `CandidateListItem` 派生容器的路径，与 Collapse `.semantic-scope-item` 的建立纪律一致；
  ListBoxItem 只有一种身份，不存在切换）。Part 声明 `RuntimeCreated=true`，SelectorRoute 为 `> .semantic-item`
  （容器逻辑父级是 ListBox owner，沿逻辑树一步直达），`ContractType` 为公开 `ListBoxItem`，`Cardinality` 为
  `Multiple`。
- `groupHeader` 不适用于 ListBox：ListBox 是轻量选择列表，只有选择、过滤与 CandidateList 基座职责，没有分组
  功能，不虚构 Part。
- 行为 API 对照：`virtual`（默认虚拟化 ItemsPanel）、`height`（`Height`）、`items` / `itemRender`（`ItemsSource` /
  `ItemTemplate`）、`rowKey`（Avalonia selection 语义）、`onScroll`（ScrollViewer 事件）均有直接对应；`group`、
  `sticky`、`scrollTo` 不适用或不在本轮范围。
- 排除范围：selection（`SelectedIndicator`）、filter 高亮（`HighlightableTextBlock` 与
  `HighlightForeground` / `HighlightMode`）、empty 展示节点，均不发布为 Part。

重新评估触发条件：ListBox 新增分组能力时，重新评估 `groupHeader` 映射；上游新稳定版调整语义键时重新核对契约。

## 6. 交互与事件处理

pointer selection：

- 鼠标左键和右键按下时立即通过 owner ListBox 更新 selection。
- 触摸和笔输入延迟到 release，避免按下阶段阻断滚动手势。
- 触摸或笔尖释放时核对同一指针、平台 tap 容差和行边界。拖出容差、丢失捕获或回收均取消待提交轻点。

click event：

- 鼠标左键按下或有效轻点释放时，ListBoxItem 派发一次 `ClickedEvent`。
- ListBox 只接收逻辑父级为自身的行，调用 `NotifyListBoxItemClicked`，再触发 public `ItemClicked`。
- CandidateList 通过重写 `NotifyListBoxItemClicked` 在单选模式提交候选项。

keyboard navigation（契约见 [overview §8.4](overview.md#84-键盘焦点模型)）：

- `ListBox.OnKeyDown` 自己处理方向键、select-all 手势和条目上的 Space / Enter，处理这些按键时不调用 `base.OnKeyDown`：
  Avalonia `ListBox.OnKeyDown` 对方向键不检查 `Handled` 就再执行一次 `MoveSelection`（会让一次按键移动两项），
  `ItemsControl.OnKeyDown` 会再移动一次焦点；select-all 在 Avalonia 中也不检查 `IsSelectable`。其他按键仍交给基类。
- 方向键：起点是焦点元素所在的条目容器（`GetContainerFromEventSource`），没有时退回选择锚点容器；以
  `IndexFromContainer >= 0` 判断容器已实现（自身即容器的条目未实现时 `ContainerFromIndex` 仍会返回它）。没有起点时
  `↓` / `→` 取首项、`↑` / `←` 取末项。目标由 `ItemsControl.GetNextControl` 在 `ItemsPanelRoot`（`INavigableContainer`）上查找，
  它跳过不可聚焦、禁用和不可见的容器，虚拟化面板在查找时实现并滚入目标。随后按 §8.4 的提交策略调用 `UpdateSelection`，
  最后 `Focus(NavigationMethod.Directional)`，使主题焦点描边显示。
- Space / Enter：只在事件源就是条目容器时处理。Avalonia `ListBoxItem.OnKeyDown` 会先通过
  `UpdateSelectionFromEvent` 提交（多选时整体替换选择），因此 `UpdateSelectionFromEvent` 拒绝 `KeyEventArgs`，键盘提交统一
  在 `ListBox.OnKeyDown` 按提交策略执行。
- `IsSelectable=false` 时，方向键只移动焦点，不进入任何选择路径。
- 焦点描边由主题完成：`ListBoxItemTheme` 不再关闭 `Focusable`，`Frame` 是模板焦点目标并内侧绘制；CandidateList、
  Cascader 搜索结果列表的条目主题固定 `Focusable=False`。

context request：

- ListBoxItem 右键 release 且事件 source 为当前 item 时，创建 `ContextRequestedEventArgs` 并 raise context request。

## 7. 内部算法与关键流程

### 7.1 Effective border thickness

`IsBorderless` 和 `BorderThickness` 合成 `EffectiveBorderThickness`。模板只绑定 effective 值，从而保持 borderless 模式与普通边框模式共享同一 root 模板。

### 7.2 过滤值选择

匹配以源槽位为单位，按以下顺序取值。

1. 提供 `FilterValueSelector` 时传入数据项，直接提供的行则传入其 `Content`。
2. 对 `IListItemData` 使用 `Content?.ToString()`。
3. 对字符串内容直接使用字符串。
4. 其他内容使用 item content 本身。

该路径服务轻量文本列表。复杂模板场景应通过 `FilterValueSelector` 提供稳定文本值。

### 7.3 过滤上下文

匹配表只保存每个源位置的布尔结果。Add、Replace 计算新条目，Remove 扣除原结果，Move 移动已有结果，Reset、换源及查询变化重新计算。筛选回调引发重入时放弃过期计算，从当前数据重新开始。改变展示策略只更新已实现行和空态。

行通过可见性约束叠加未命中状态，保留应用设置的可见性和绑定。非空列表在仅高亮模式下即使零命中也继续展示。切换过滤不会修改现有业务选择。

同一源槽位的文本展示和匹配结果分开维护。未指定模板的字符串与 `IListItemData` 由 `ItemText` 同时承担显示和高亮。可观察数据通过主题的编译绑定更新，普通数据在准备和显式刷新时读取。其他内容进入 `ContentPresenter`，不因查询变化切换模板。只向命中的文本行提供高亮查询，禁用行保留禁用文字色。

启用 `IsLiveFilteringEnabled` 且筛选有效时，`LiveFilterIndex` 按对象引用维护每个数据项的一次弱事件订阅和所有出现位置。增删只变更受影响的订阅，移动仅调整索引。数据属性通知经 Avalonia 派发回 UI 线程，对该对象求值一次后统一发布命中数、空状态和行表现。专用候选列表同时复查活动项。直接行仅在内容变化时走自身刷新路径。

筛选停用、列表卸载或关闭实时筛选时解除数据项订阅。重新挂载或开启时按当前集合校准。重置与换源会废弃原索引，旧订阅迟到的消息不能改写当前结果。

数据源可能在选择器抛出异常前已完成等长替换。异常向调用方传播，同时使匹配表失效，下一次更新重新读取所有槽位。显式调用 `RefreshFilter()` 也会全量求值。

### 7.4 容器回收

数据项再次实现时从当前数据读取启用状态。调用方提供的行保留内容、模板与属性绑定。在离屏期间模型选择发生变化时，用当前源槽位更新原行；调用方在离屏期间主动改变的行选择仍可作为输入。

### 7.5 CandidateList 扩展点

活动候选按源槽位跟踪。插入和删除其他项会调整索引，Move 跟随原出现位置，活动槽位的 Remove、Replace、Reset 或换源会清除候选。回收行按新索引重新准备候选高亮。键盘与指针共用可用性判定，Mentions 的 `ItemEnabledResolver` 和多选 `MaxCount` 限制同时作用于已实现行与候选导航。

集合变化通知可能先于面板更新容器索引。仍在源中的活动项只更新索引，原行携带高亮移动，新实现的行在准备阶段按索引恢复高亮。键盘通过 `ScrollIntoView` 请求滚动，鼠标只迁移高亮。列表先写入活动对象和索引，再通知观察者。回调换源或改选后，旧操作停止发布过期索引，也不会清空新选择。

### 7.6 条目分割线与圆角内容裁剪

`ListBoxItem` 持有三个 internal DirectProperty：`IsSplitLineVisible`（ListBox 写入的分割线决策）、
`IsSplitLineEffectiveVisible` 与 `EffectiveBorderThickness`（由 `ConfigureEffectiveBorderThickness` 合成）。
合成规则为 `showSplitLine = IsSplitLineVisible && BorderThickness.Bottom > 0`；条目模板的 `SplitLineFrame` 只绑定
`EffectiveBorderThickness`、`IsSplitLineEffectiveVisible` 和 `BorderBrush`，因此 Semantic Style 对容器
`BorderThickness` / `BorderBrush` 的覆盖直接作用到分割线。

`RefreshRowPresentation` 在隐藏未命中行时查找最后一个匹配槽位，其余情况采用源末项。带边框时该位置由外框闭合，`IsBorderless` 时保留分割线。集合通知先于虚拟化面板的索引调整，增量更新期间已经显示的行保留原有匹配结果。`ContainerIndexChangedOverride` 使用新位置同步移动后的行，新增行由容器准备路径接管。

圆角闭合由内容裁剪承担：root 模板的 `Frame`（`PixelAlignedBorder`）设置 `IsCornerClippingEnabled="True"`，
`DashedBorder` 按 `Frame` 自身的 `BorderThickness` / `CornerRadius` 用
`RoundRectGeometryBuilder.CalculateRoundedCornersRectangleWinUI`（`BackgroundSizing.InnerBorderEdge`，即外框环的
内边缘：边界缩小一个边框厚度、半径减半线宽）构建圆角矩形几何并赋给内容的 `Visual.Clip`。裁剪几何在子内容坐标系
中构建：子内容被 padding + 边框厚度内缩，因此先按 padding + 边框厚度把子内容边界膨胀回外框内边缘，再交给 builder
内缩（两次抵消后裁剪矩形恰好是子内容边界加回 padding）。条目 hover / selected 背景因此被裁剪到圆角内边缘，视觉上
与 CSS `border-radius + overflow: hidden` 一致；滚动时裁剪随内容平移持续生效。外框环由 `Frame` 自身一次绘制，无
任何叠加节点，`BorderBrush`（`ColorSplit`）与分割线同色同粗细。

裁剪会参与 Avalonia 组合器命中测试（`visual.Clip?.FillContains(point)`），因此 `DashedBorder` 在应用裁剪前用
裁剪图形自身探测平台几何命中能力（`FillContains(内部点) && !FillContains(外部点)`）：生产后端（Skia）对圆角几何的
包含判定正确，裁剪正常生效；若运行平台无法正确判定圆角几何包含（headless 测试平台的流式几何桩只跟踪 ArcTo 端点、
按连续三点三角扇近似），裁剪降级为不应用，保证列表内指针输入不受影响。探测点选择由 `SupportsGeometryClipHitTesting`
虚方法承载，测试可覆写以验证裁剪路径。

## 8. 资源、性能与 AOT 边界

模板接入依赖稳定 part 名称和 Avalonia 属性绑定。框架登记的 Presenter 和 Scroll 在部件失去模板父级时进行身份检查，
仅在仍指向退役对象时通过 ItemsControl 与 ListBox 的专用适配器清除引用。

条目主题通过编译绑定读取所属列表的外观属性。绑定跟随样式与容器的生命周期。行离开列表时重置过滤和输入状态，直接提供的行在清理时移除列表添加的语义标记。

选中指示器、过滤高亮和空状态内容是 AXAML 静态模板节点。隐藏状态依赖 `IsVisible`，不通过 C# 动态创建和销毁模板子节点。

`IsVisible=false` 的节点不参与 measure、arrange 和 render；因此过滤空状态、隐藏未命中项和默认隐藏选中指示器可以优先使用静态模板 + visible state 模式。

过滤和虚拟化路径不得引入固定延时、dispatcher timing hack 或全局订阅。新增缓存必须有明确失效点，并在 collection change、container clear 或 detach 相关路径中清理。

## 9. 维护不变量

内部重构必须保持以下不变量：

- `ListBox.cs` 保留 public API、事件、容器生命周期和选择入口。
- `ListBoxItem.cs` 保持容器角色，不承载业务数据源请求、排序、分页或跨列表全局状态。
- `PrepareContainerForItemOverride` 新增状态同步时，必须在 `ClearContainerForItemOverride` 或条目离开列表的路径对称清理。
- `FilterValueSelector` 是复杂数据项的过滤值入口，不应在 ListBox 内部硬编码业务数据类型。
- `HighlightMode` 只控制过滤展示，不改变 selection model。
- 选中指示器可见性只能由 `IsShowSelectedIndicator && IsSelected` 推导。
- `ItemClicked` 派发顺序必须允许 CandidateList 在 public event 前执行 `NotifyListBoxItemClicked`。
- `IsBorderless` 影响边框厚度和尾项分割线，不改变 root padding、corner radius 或 scroll behavior。
- Semantic Part 边界：`ListBox` 只发布 `root` / `item` 两个 Part；`item` 的 marker 在 prepare 路径
  幂等建立、不随状态切换，静态模板不增删 marker，默认主题不消费 `.semantic-*` selector；selection、filter 高亮与
  empty 不属于 Part。
- 分割线状态机：`IsSplitLineVisible` 只由 ListBox 按容器视图位置与 `IsBorderless` 计算，容器不得自行决定；集合变化
  与 borderless 变化必须重新同步已实现容器；Semantic Style 不能绕过最后一项抑制。
- 条目模板保持 `SplitLineFrame` 绑定 `EffectiveBorderThickness` / `IsSplitLineEffectiveVisible`，默认分割线为 1 DIP
  `ColorSplit`；root 外框与分割线共享同一 `ColorSplit` 基线。
- root 模板保持 `Frame` 开启 `IsCornerClippingEnabled`：内容被裁剪到外框圆角内边缘，条目状态背景不溢出圆角
  口袋区；外框环由 `Frame` 自身一次绘制（`ColorSplit`，与分割线同色），不得再叠加任何覆盖节点。裁剪应用前必须通过
  `SupportsGeometryClipHitTesting` 探测平台几何命中能力，无法正确判定圆角几何包含的平台降级为不应用裁剪。
- 条目表面保持直角与贴边：不恢复条目圆角，`ContentPadding` / `ItemMargin` 保持 `Thickness(0)`。
- Token 变更必须同步 `ListBoxTokenKey`、AXAML 引用和 token.md 语义说明。

## 10. 测试与验证

ListBox 相关验证入口：

- `tools/performances/AtomUI.Performance/Suites/ListBox/ListBoxStateVerification.cs`
- `tools/performances/AtomUI.Performance/Suites/ListBox/ListBoxScenarios.cs`
- `controlgallery/AtomUIGallery/ShowCases/DataDisplay/List/`
- AutoComplete、Mentions 和 Cascader 中使用 CandidateList / ListBox 派生控件的场景。

建议验证命令：

```bash
dotnet run --project tools/performances/AtomUI.Performance/AtomUI.Performance.csproj -c Debug --framework net10.0 --no-restore -- --verify-listbox-states
dotnet run --project tools/performances/AtomUI.Performance/AtomUI.Performance.csproj -c Debug --framework net10.0 --no-build -- --suite listbox --count 60
python3 scripts/verification/test.py run --scope iterate --path src/AtomUI.Desktop.Controls/ListBox
git diff --check
```

验证重点：

- 默认文本节点可见且无高亮。筛选、清除时节点身份保持稳定，选中指示器按需显示。
- selected indicator 生命周期：选中、取消选中、切换选中项。
- filter 生命周期：进入过滤、清除过滤、隐藏未命中、空结果。
- CandidateList keyboard navigation、commit、cancel 和 empty navigation。
- 虚拟化回收后 disabled、selected indicator、candidate selected 和 filter 状态不串扰。
- Semantic Part 边界：N 个条目时 `semantic-item` 共 N 个；空集合为 0；容器复用/回收与 items 变化不增删 marker；
  root 表面投影生效；默认主题不消费 `.semantic-*` selector。
- 分割线与内容裁剪：hover / selected 背景不溢出圆角内边缘（被 `Frame` 的圆角内容裁剪约束）；最后一项无分割线且外框
  下边缘为单一闭合线；`IsBorderless` 时最后一项保留分割线；追加 / 删除条目后原最后一项恢复、新最后一项抑制；
  三档 SizeType 下规则一致。
- Gallery List ShowCase、AutoComplete、Mentions、Cascader 相关候选列表显示稳定。

## 状态动效初始化

`ListBoxItem` 在构造阶段抑制过渡，覆盖生成容器挂载后才写入的初始选择；自身加载完成后恢复最新集合。父控件在清理容器之前复位会话，使虚拟化清理和下次挂载共用初始化边界。
共享目标与生命周期契约见 [状态动效初始化架构](../../../../architecture/systems/control-infrastructure/transition-initialization.md)。

## 配色与对比度

主题把选中底色发布在 `ThemeItemSelectedBg` 并投射到 `ItemSelectedBg`，再传给每个 `ListBoxItem`。选中文字（`LabelOnFill`）与勾标（`IndicatorOnFill`）经 `ContrastAwareForegroundBinding.OnInstanceFill` 绑定：底色是主题发布的画刷时使用主题配好的前景，应用设置的 `ItemSelectedBg` 才求值。悬停底色同理：主题发布在 `ThemeItemHoverBg` 并投射到 `ItemHoverBg`，悬停文字（`LabelOnFill`）只为应用设置的 `ItemHoverBg` 求值。派生主题（如 CandidateList）设置 `ThemeItemSelectedBg`、`ThemeItemHoverBg` 而不是消费属性；CandidateList 键盘高亮项的文字在悬停底色上按同一规则求值，来源 Token 由宿主发布（`ItemColorTokenKey`）。[实例配色与对比度](../../../../architecture/systems/theming/instance-surface-contrast.md)
