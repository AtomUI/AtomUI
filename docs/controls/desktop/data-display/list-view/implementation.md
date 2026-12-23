# ListView 桌面版实现原理

本文档描述 ListView 桌面版的内部源码结构、数据视图归一、选择状态、分页、分组、过滤、容器生命周期、虚拟化上下文和主题接入。公共设计与 API 契约见 [ListView 桌面版架构设计](overview.md)，完整 Semantic Part 公共契约见 [ListView Semantic Part 契约](semantic-part.md)，完整选择设计见 [ListView 选择模型设计](selection-model-design.md)，Token 语义见 [ListView Token 设计](token.md)，变化记录见 [ListView Changelog](changelog.md)。

## 1. 实现定位

ListView 的实现目标是在 Avalonia `ItemsControl` 基础上增加 AtomUI 数据视图列表能力，并保持 public API、主题契约和容器生命周期稳定。实现文档覆盖 `ListView`、`ListViewItem`、选择 partial、分页 partial、虚拟化上下文、`ListCollectionView` 协作、ListView token 和 AXAML theme。

本文档不逐行复述属性注册、CLR wrapper 和小型 guard。维护具体行为时仍应直接阅读源码，尤其是 `ListView.Selecting.cs`、`ListCollectionView.cs` 和 `ListView.Pagination.cs`。

## 2. 源码文件结构

主要源码：

- `src/AtomUI.Desktop.Controls/ListView/ListView.cs`：public API、事件、ItemsSource 归一、collection view 订阅、分组、过滤、排序、容器生成、分割线同步、空状态、操作态和点击派发。
- `src/AtomUI.Desktop.Controls/ListView/ListView.Selecting.cs`：选择模型接入、source entry / view node 映射、SelectedIndex / SelectedIndexes / SelectedItem / SelectedItems / SelectedValue、键盘导航、文本搜索和容器 selected 状态同步。
- `src/AtomUI.Desktop.Controls/ListView/ListView.Pagination.cs`：PageIndex / PageSize、分页器接入、分页器属性同步和 page change 请求。
- `src/AtomUI.Desktop.Controls/ListView/ListView.Grouping.cs`：完整分组路径对应的收起状态、当前页可见行投影及条目索引映射。
- `src/AtomUI.Desktop.Controls/ListView/ListView.Virtualizing.cs`：根据当前行准备容器和回收时的本地值清理。
- `src/AtomUI.Desktop.Controls/ListView/ListViewItem.cs`：条目容器、selected attached property、点击 routed event、pointer selection、组标题状态、selected indicator、分割线状态和 motion 生命周期。
- `src/AtomUI.Desktop.Controls/ListView/ListViewSelectionModel.cs`：ListView canonical selection model，持有 selected EntryIds、anchor 和 active entry，并发布 source-index 与 item 投影。
- `src/AtomUI.Desktop.Controls/ListView/ListPaginationVisibility.cs`：分页器可见性枚举。
- `src/AtomUI.Desktop.Controls/ListView/ListPseudoClass.cs`：`:empty` 和 `:singleitem` 伪类常量。
- `src/AtomUI.Desktop.Controls/ListView/ListViewToken.cs`：ListView 专属 Token 定义。
- `src/AtomUI.Desktop.Controls/ListView/Themes/ListViewTheme.axaml`：root 模板、分页 presenter、Spin、ScrollViewer、ItemsPresenter、EmptyIndicator、默认 item / group template、root 圆角内容裁剪和 root 样式。
- `src/AtomUI.Desktop.Controls/ListView/Themes/ListViewItemTheme.axaml`：条目模板、selected indicator、普通内容、组标题状态、分割线和条目状态样式。
- `src/AtomUI.Controls.Shared/Data/ListCollectionViews/`：`IListCollectionView`、source entry、view node、entry/index 映射、排序、过滤、分组和数据项契约。

## 3. 核心类职责

`ListView` 是列表根控件，负责把 Avalonia `ItemsSource` 归一为 `IListCollectionView`，将排序、过滤、分组和分页 public API 写入 collection view，并把 collection view 状态同步到空状态、分页器、伪类和选择模型。

`ListViewItem` 是条目容器，继承 `ContentControl` 并实现 `ISelectable` 和 `ITransitionInitializationOwner`。它负责内容承载、pointer selection、点击事件、组标题标记、selected indicator 可见性和初始化 / loaded 阶段动效启停。

`ListViewSelectionModel` 是选择状态的唯一 owner。它以 EntryId 保存选中集合、anchor 和 active entry，接收 source-index 或容器交互请求，并向 ListView 投影 `SelectedIndex(es)`、`SelectedItem(s)` 和 `SelectedValue`。

`ListCollectionView` 位于 `AtomUI.Controls.Shared`，负责 source entry 生命周期、当前视图枚举、排序、过滤、分组、分页、源集合变化、entry/index 映射和 page change 事件。ListView 不直接实现这些集合算法。

`AbstractPagination` 实例由用户注入到 `TopPagination` 或 `BottomPagination`。ListView 不创建默认分页器，只在分页器存在时同步 total、page size、current page、align、enabled、motion 和 hide-on-single-page。

## 4. 状态与数据流

ItemsSource 归一流：

```text
ItemsSource changed
      ↓
Release this list's previous view subscription
      ↓
Use supplied IListCollectionView or wrap enumerable in ListCollectionView
      ↓
Apply explicitly configured descriptions and page size
      ↓
ConfigureGroupPresentation / SyncViewState
      ↓
Attach shared view subscription and restore selection by key
```

集合视图从源记录到可见行依次经过五层。

| 层 | 数据和职责 |
| --- | --- |
| 源条目 | `ListCollectionEntryStore` 为每次出现分配 EntryId，维护源位置和反向索引。 |
| 有序条目 | 组合过滤规则，对通过的条目稳定排序。普通视图直接复用源顺序。 |
| 分组成员 | `ListCollectionViewGroupRoot` 按组路径保存成员，同一个 EntryId 可以属于多个组。 |
| 当前页 | `Projection` 切分成员序列，添加本页需要的组头，维护页内行与源条目的映射。 |
| 可见行 | 每个 ListView 根据自己的折叠路径生成可见行，虚拟化面板按需准备容器。 |

`ListCollectionView.Source.cs` 管理订阅和源变更，`ListCollectionView.Editing.cs` 管理草稿和通过视图发起的编辑。`ListCollectionView.Notifications.cs` 在发布通知前统一提交计数、页码和映射。配置可以嵌套延迟刷新，最外层结束时只发布最终视图。规则求值失败时保留上一次成功的投影与源索引，调用方修正规则后可通过 `Refresh()` 恢复。源集合本身的修改可能已经完成。

容器生成流：

```text
Current view item
      ↓
CreateContainerForItemOverride -> ListViewItem / GroupHeaderItem
      ↓
PrepareContainerForItemOverride
  ItemsControl 设置内容和有效行模板，组标题按需覆盖模板
  读取行的启用状态与组标题状态
      ↓
ContainerForItemPreparedOverride / ContainerIndexChangedOverride
  按可见位置更新 EntryId、分割线、选中状态
      ↓
ListViewItemTheme 根据有效输入和行状态应用尺寸、颜色、选中标记与动效
```

分割线状态流：

```text
视图位置 / BottomPagination / IsBorderless
      ↓
ListView.ShouldShowSplitLine(isLastItem)
      ↓
ListViewItem.IsSplitLineVisible
      ↓
ListViewItem.ConfigureEffectiveBorderThickness
  IsSplitLineVisible && !IsGroupItem && BorderThickness.Bottom > 0
      ↓
IsSplitLineEffectiveVisible + EffectiveBorderThickness
      ↓
SplitLineFrame 底边线
```

选择状态流：

```text
Pointer / keyboard / text search / SelectedIndex / Selection command
      ↓
view node or source index
      ↓
EntryId
      ↓
ListViewSelectionModel
      ↓
SelectedIndex(es) / SelectedItem(s) / SelectedValue projections
      ↓
ListView.IsSelected attached property on container
      ↓
ListViewItem.IsSelectedIndicatorVisible
```

`SelectedIndex` 是 source-index 选择输入。`SelectedIndexes`、`SelectedItem`、`SelectedItems` 和 `SelectedValue` 是 canonical selection 的只读投影。Selection model 不从 item 或 selected value 反向查找 source entry，同一对象重复出现时可以生成多个独立选中结果。

分页流：

```text
PageSize
      ↓
IListCollectionView.PageSize
      ↓
Current view enumerates current page

Pagination.CurrentPageChanged
      ↓
IListCollectionView.MoveToPage(page - 1)
      ↓
PageChanged
      ↓
ListView.PageIndex
      ↓
TopPagination / BottomPagination CurrentPage
```

空状态流：

```text
CollectionChanged / TotalItemCount changed
ItemsSource changed
IsShowEmptyIndicator changed
      ↓
ConfigureEmptyIndicator
      ↓
IsEffectiveEmptyVisible = IsShowEmptyIndicator && TotalItemCount == 0
      ↓
PART_ScrollViewer hidden / EmptyIndicator shown
```

## 5. 生命周期与模板接入

`ListView` 静态构造完成以下配置：

- 覆盖默认 `ItemsPanel` 为 `VirtualizingStackPanel`。
- `ListViewItem.IsSelectedChangedEvent` 使用 `SelectableMixin` 实际派发的 `SelectingItemsControl.IsSelectedChangedEvent`。仅处理本列表的直接行，按条目标识检查状态差异后提交；禁用行、组标题或必选规则拒绝请求时回写有效值。
- 注册 `ListViewItem.ClickedEvent` class handler，收敛到 `ItemClicked`。
- 监听 `TotalItemCountProperty`，触发 `ItemCountChanged`。
- 监听 `ItemsSourceProperty`，进入 collection view 归一流程。

`Items.CollectionChanged` 刷新空状态和分割线。Add、Replace 只校验新条目，Reset 校验当前集合。

`HandleItemsSourcePropertyChanged` 切换数据视图并同步当前页、总数和选择。普通集合的包装视图由使用它的列表共同管理。`ViewSubscription` 对每个视图只注册一组事件，弱引用各列表；替换数据源时移除当前列表，最后一个使用者离开时暂停自建视图的源订阅，再次接入时按当前源执行 Reset。共享视图的每个列表独立完成选择恢复，同一通知中的其他列表收到变化后，调用方才会收到恢复错误。外部视图保留自己的配置，只有在列表显式指定相应值时才写入。

分组相关生命周期集中在 collection view 配置阶段：

- `ConfigureGroupInfo` 根据 `IsGroupEnabled` 和 `GroupPropertySelector` 写入或清理 `GroupDescriptions`。
- 默认分组选择器读取 `IGroupHeader.Group`。启用分组后，改变 `GroupPropertySelector` 会替换现有分组描述。
- `IsGroupEnabled` 变化后，ListView 使用 `_collectionView.DeferRefresh()` 合并分组重建，并刷新 view-node 映射。
- 分组只改变 view projection。selection model 始终以业务 source entries 为选择范围，组标题节点不进入该范围。

`OnApplyTemplate` 接入模板后初始化默认 `EmptyIndicator`，刷新伪类、空状态和分页器可见性。默认空状态是 `Empty` simple preset。

`PrepareContainerForItemOverride` 保留基类创建的有效行模板，包括由 `DisplayMemberBinding` 生成的模板。仅当有专用组标题模板时覆盖它。运行时清空 `GroupItemTemplate` 后，已实现的标题回到行模板。准备完成及位置变化时，`PrepareContainerState` 从当前投影读取条目标识和组头身份，计算分割线并投射选中状态。

列表在准备容器时向行传入尺寸、颜色、边距和动效的有效值。宿主输入变化时只更新已实现行，`ListViewItemTheme` 通过选择器和模板绑定决定外观。开启指示器时才为已实现行提供图标模板，换选只改变可见性。按下或释放时从实际所属列表读取 `ItemClickMode`。容器无需在每次复用时重建这些代码绑定。

默认行用 `ListViewItemPanel` 承载内容和尾部勾标。前景过渡产生的无变换、不可变纯色画刷由面板复制到同一个可变画刷，颜色和不透明度更新时文本仍能复用字形。应用传入的可变画刷、带变换的画刷和渐变直接透传。前景通过面板继承给内容，禁用行的内容样式保留更高优先级。

勾标显示时，已经测量过的单行文本若能完整放下，就沿用整行宽度的测量约束，再核对内容与勾标的实际宽度之和。剩余宽度不足、文本换行或内容类型不匹配时，按 DockPanel 的停靠顺序测量。排列始终按实际勾标宽度为内容分配空间。Transfer 和 Select 使用各自的行模板。

root 模板的 `Frame`（`PixelAlignedBorder`）开启 `IsCornerClippingEnabled`：内容被裁剪到外框圆角的内边缘，条目
hover / selected 背景不会溢出圆角口袋区，视觉上与 CSS `border-radius + overflow: hidden` 一致。外框环由 `Frame`
自身一次绘制（`BorderBrush` = `ColorSplit`，与分割线同色同粗细），不存在二次叠加。实现见 7.8。

`ClearContainerForItemOverride` 是容器回收清理入口。它先复位过渡会话，再移除条目标识，随后清理选择、启用与分组状态，最后由基类释放内容和模板。清理旧选择时容器已无条目标识，因而不会取消原数据项的选择。

### 5.1 Semantic Part 处置

Batch 2 Gate A 审计结论：ListView 家族以 Ant Design 6.6.0 新增的 `Listy` 组件为上游基线，公开 `root`、`item`、
`groupHeader` 三个 Semantic Part。旧 `List` 组件已被上游标记 deprecated（`List.Item` 的 `actions` / `extra` 不是
ListView 家族的上游契约），详见下方证据。

上游契约（唯一来源 `.referenceprojects/ant-design/components/listy`，6.6.0）：

- `Listy` 是高性能虚拟化列表（`import { Listy } from 'antd'`；`virtual` 只渲染可视行、支持分组吸顶与命令式滚动）。
- Semantic DOM：`classNames` / `styles` 均为 `{ root?, item?, groupHeader? }`，三个 key 全部自 6.6.0 公开
  （`index.en-US.md` API 表与 `demo/_semantic.tsx`）。
- 语义职责（`demo/_semantic.tsx` 文案逐字）：`root` 是"根元素，即滚动容器，设置字体与相对定位"；`item` 是
  "条目元素，设置内间距、分割线与悬浮背景"；`groupHeader` 是"分组标题元素，设置吸顶定位与背景色"。
- 样式基线（`style/index.ts`）：`.ant-listy` 为 `resetComponent` + `position: relative`；`.ant-listy-item` 为
  `padding: itemPaddingBlock × itemPaddingInline`（默认 `paddingSM × padding`）、`borderBottom: lineWidth lineType
  colorSplit`、hover `controlItemBgHover`、`motionDurationMid` 背景过渡；`.ant-listy-group-header` 为
  `padding: paddingXS × itemPaddingInline`、`color: colorTextDescription`、`fontWeight: fontWeightStrong`、
  `background: colorBgContainer` + `linear-gradient(colorFillAlter)`，`-sticky` 变体 `position: sticky; top: 0`。
  ComponentToken 只有 `itemPaddingBlock` / `itemPaddingInline`。
- 实现实际消费调用方传入的语义值：`index.tsx` 经 `useMergeSemantic` 合并 ConfigProvider 与 props 的
  `classNames` / `styles` 后传给 `RcListy`，root 类名并入根元素 —— 满足系统设计 2.1 的完整准入 Gate。

AtomUI 对应审计与映射：

- 上游 Listy 家族直接对应 `ListView` 家族（`ListView` + `ListViewItem` + 分组标题容器）与 `ListBox` 家族
  （`root` / `item` 映射，`groupHeader` 不适用——ListBox 没有分组功能），两者共享 Gallery 页面 `DataDisplay/List`；
  ListBox 侧的映射见 [ListBox 桌面版实现原理](../list-box/implementation.md)。
- `root` Part → `ListView` owner 本身。滚动容器结构（`Frame` + `ScrollViewer` + `ItemsPresenter`）已经存在，无结构
  差距；隐式 Part，不生成 Style，不添加 `.semantic-root`。
- `item` Part → 每个非分组 `ListViewItem` 容器。已有 `ItemPadding*` 三档、`ItemHoverBg` 与 `IsMotionEnabled` 背景
  过渡；与 Listy 基线的差距是条目底部分割线（`borderBottom: colorSplit`），默认视觉对齐见下。
- `groupHeader` Part → 每个分组标题容器（专用 `GroupHeaderItem`，internal、继承 `ListViewItem`，`IsGroupItem` 恒为
  true）。已有 `GroupHeaderColor`（`ColorTextDescription`，与 Listy 颜色一致）与 `GroupItemTemplate`；差距是背景
  （`ColorBgContainer` 上叠加 `ColorFillAlter`，对应 Listy 的 `backgroundColor: colorBgContainer` +
  `backgroundImage: linear-gradient(colorFillAlter, colorFillAlter)`）、`FontWeightStrong` 与 padding 基线。
- 行为 API 对照：`virtual`（ListView 默认 `VirtualizingStackPanel`）、`height`（`Height`）、`items` / `itemRender`
  （`ItemsSource` / `ItemTemplate`）、`rowKey`（`ItemKeySelector`）、`group.key` / `group.title`（`IsGroupEnabled` +
  `GroupPropertySelector` + `GroupItemTemplate`）、`onScroll`（ScrollViewer 事件）均有直接对应。`sticky` 吸顶分组与
  `scrollTo` 命令式滚动是行为功能而非 Semantic Part，不属于本轮范围，作为重新评估触发条件记录。
- marker 方案（遵守批次约束：容器 marker 不得在 prepare、选择或状态变化期间切换）：分组标题使用专用容器类型
  `GroupHeaderItem`（internal，继承 `ListViewItem`，构造时自带 `IsGroupItem=true`），非分组条目使用 `ListViewItem`；
  `.semantic-item` 与 `.semantic-group-header` 在 `CreateContainerForItemOverride` 创建路径用生成常量一次性添加。容器角色由类型决定，prepare、restore、recycle、分组开关都不切换
  marker。`CreateContainerForItemOverride` 按 item 类型（`IGroupListItemData.IsGroupItem`）创建对应容器，
  `NeedsContainerOverride` 的 recycle key 区分两类容器。两个 Part 声明 `RuntimeCreated=true`，SelectorRoute 为
  `> .semantic-item` / `> .semantic-group-header`（容器逻辑父级是 ListView owner，沿逻辑树一步直达，同 Collapse
  scope 路由事实）；`ContractType` 为公开 `ListViewItem`（`GroupHeaderItem` 的公开基类）。
- 默认视觉对齐（照 Listy 基线，属默认外观变更，随 Gate A 一并批准）：默认主题补齐条目底部分割线（`ColorSplit` /
  `LineWidth`）与分组标题背景（`ColorFillAlter` 叠加于 `ColorBgContainer`，同 Listy 的
  `backgroundColor: colorBgContainer` + `backgroundImage: linear-gradient(colorFillAlter, colorFillAlter)`）、字重
  （`FontWeightStrong`）与 padding；root 外框与分割线统一为
  `ColorSplit`、条目表面直角、`ContentPadding` / `ItemMargin` 归零、root `Frame` 开启 `IsCornerClippingEnabled`
  内容裁剪；最后一项分割线由 root 外框下边缘闭合（`BottomPagination` 或 `IsBorderless` 时保留）。内容裁剪对应 Listy
  style-class demo 的 `overflow: hidden`（背景不溢出圆角口袋区），最后项规则对应 antd `List` split 样式的
  `:last-child` 抑制（最后一项之后仍有内容时恢复分割线，映射为 `BottomPagination` 场景）；Gallery List 页面与既有
  测试断言按新基线同步。
- 排除范围：selection（`SelectedIndicator`）、pagination、empty/loading、普通条目 content，以及 Listy 的
  `-sticky` / `-fixed` / `-holder` / `-group-section` / `-scrollbar` 内部节点，均不发布为 Part。

重新评估触发条件：`sticky` 吸顶分组或 `scrollTo` 命令式滚动作为独立行为 API 需求进入时，按新批次重新规划；上游
新稳定版调整 `root` / `item` / `groupHeader` 语义键时重新核对契约。

## 6. 交互与事件处理

pointer selection：

- 鼠标左键和右键按下时立即通过 owner ListView 更新 selection。
- touch 和 pen 的普通点击延迟到 release，避免按下阶段阻断滚动手势。
- pen 右键按下按鼠标右键处理。
- 组标题项在 `UpdateSelectionFromEventSource` 中被跳过。

click event：

- `ItemClickMode=Press` 时左键按下触发 `ListViewItem.Clicked`。
- `ItemClickMode=Release` 时左键释放触发 `ListViewItem.Clicked`。
- ListView 通过 class handler 接收后调用 `NotifyItemClicked`，再触发 public `ItemClicked`。

keyboard navigation（契约见 [overview §8.5](overview.md#85-键盘焦点模型)）：

- `ListView.OnKeyDown` 处理方向键时不调用 `base.OnKeyDown`（`ItemsControl.OnKeyDown` 只会再移动一次焦点）。起点是焦点元素
  所在的条目容器，没有时 `↓` / `→` 取首项、`↑` / `←` 取末项；目标由 `GetNextControl` 在 `ItemsPanelRoot` 上查找，跳过
  不可聚焦（组标题）、禁用和不可见的容器，虚拟化面板实现并滚入目标。随后按提交策略调用 `UpdateSelection`（单选跟随、
  多选只在 `Shift` 时做范围选择），最后 `Focus(NavigationMethod.Directional)`。
- `MoveSelection` 保留为派生控件可用的 protected 入口（移动并选择），默认按键路径不再使用它。
- `IsFocusWrapEnabled=true` 时同步 Avalonia focus wrap 行为。
- 多选且 `SelectionAccess=Full` 时，平台 select-all 手势调用 `Selection.SelectAll()`。
- Space / Enter 只在事件源是本列表的非组标题条目时处理：多选切换，单选选中（已选中时不处理并继续冒泡）。
- `ContainerForItemPreparedOverride` 只在选择锚点有效（`AnchorIndex >= 0`）时把对应容器设为 Tab-once 目标；组标题没有
  source index，不会成为 Tab 目标。
- 普通行可聚焦。可展开的组标题把焦点交给开关，静态组头和 Select 候选行不夺取焦点。

文本搜索与自动定位

- 列表处理来自自身或直接行的未处理文本输入。用单调时钟判断距离上次输入是否已满一秒，换源、失焦、关闭搜索或离树时清空前缀。
- 对当前可见条目依次检查源索引和可用状态。配置了 `TextSearch.TextBinding` 或 `DisplayMemberBinding` 时，在一次搜索中复用求值器，逐条清除上下文并在退出时释放。默认匹配条目内容。
- 初始滚动使用当前模板的一次调度操作。执行时重新解析锚点和折叠后的行号。离树时取消未执行的操作，重套模板时丢弃旧请求。关闭自动滚动或锚点已隐藏时跳过定位。

pagination interaction：

- 分页器 `CurrentPageChanged` 只请求 collection view 移动页。
- 换源、集合变化和 `PageChanged` 都同步只读 `PageIndex` 及两个分页器。清空源后总数为 0，列表索引为 -1，分页器回到第 1 页。
- 分页器替换时必须解除旧分页器事件和 relay binding。

## 7. 内部算法与关键流程

### 7.1 Collection view 桥接

已有 `IListCollectionView` 直接作为数据视图，实现 `IListCollectionViewFactory` 的可枚举源通过 `CreateView()` 提供视图。其余源由内置视图包装。外部视图可以通过 `IListCollectionEntryView` 向选择模型提供源槽位与页面行的映射。`SetPresentationItemsSource` 将数据视图或折叠分组后的可见行集合交给 `ItemsControl`。

此路径要求维护者严格区分：

- 用户设置的原始数据源。
- ListView 当前持有的 `_collectionView`。
- 控件是否拥有 `_collectionView`。
- collection view 持有的 source entries 与当前 view nodes。
- selection model 持有的 EntryIds 与公开 source-index 投影。

### 7.2 FilterDescriptions 聚合

ListView 显式设置过滤条件时，`ConfigureFilterDescription` 重建 collection view 的 `FilterDescriptions`。当 `FilterValue` 和 `Filter` 同时存在时，创建 `ListFilterDescription`，并把 `FilterValueSelector` 或 `IListItemData.Content` 默认 selector 作为过滤值入口。

共享视图统一执行过滤。同一 `ListFilterDescription` 的条件按 OR 匹配，多条描述按 AND 组合，同时要求自定义谓词通过。清空描述后仍保留外部设置的谓词。对条件集合的修改会触发重新计算。内置视图通过弱引用关联规则集合和数据源，最后一个列表离开后暂停自建视图的源订阅。显式释放视图时解除规则、条件和源订阅。

### 7.3 分组视图

`GroupPropertySelector` 默认读取 `IGroupHeader.Group`。外部视图可以配置多层 `GroupDescriptions` 或通过 `GroupBySelector` 选择子组规则。每层对业务记录求键，集合键产生多份成员，空键跳过对应路径。显式组保留声明顺序和空组。默认键使用哈希索引，自定义规则通过 `KeysMatch` 匹配。

分页按成员顺序切片。每个非空分组片段只在页内生成一次 `GroupListItemData`，标题既不参加下一层规则求值，也不占分页名额。若 A 归属 G1 和 G2、B 只归属 G2，每页两条成员，则第一页展示 G1 的 A 和 G2 的 A，第二页展示 G2 的 B。选择按源槽位去重。

- `SourceCount` 统计源槽位，`FilteredCount` 统计通过过滤的记录，`TotalItemCount` 统计分页成员，`Count` 统计包含组头的当前页行。
- `AddNew` 为未提交记录分配身份并预留页尾业务行，折叠末组后草稿仍可见。提交后根据过滤、排序和分组规则重新定位，取消时按原始槽位删除。
- 翻页复用有序条目和成员关系，改变页大小后即使导航被取消也按新容量计算当前页。普通追加复用已有条目，排序插入按比较器和源位置二分定位。
- 按完整路径记录每个列表的折叠状态。折叠父组后重新展开，原先已折叠的子组继续保持收起。同名子组可分别控制。
- 分组规则通过独立弱事件接收变化，在 UI 线程发布通知。组头与业务行使用独立容器回收键，内距和启用状态按当前记录与主题重新应用。

### 7.4 排序视图

`SortDescriptions` 直接同步到 collection view 的 `SortDescriptions`。`ListSortDescription.FromPath` 支持 property path 排序；NativeAOT 场景优先使用生成的数据成员访问器或显式 comparer，避免依赖运行期反射。

### 7.5 Entry 与索引映射

ListCollectionView 维护 source-index、EntryId 和 view-index 三个域：

```text
source index -> source entry
EntryId -> source index
view index -> item node / group header node
EntryId -> first current-page index / all membership indexes
```

排序、过滤、分组和分页只重建 view node 顺序以及 `EntryId -> view index` 映射。公开选择索引始终由 `EntryId -> source index` 计算，不使用 `PageIndex * PageSize` 推测源位置，也不把 view item 传给 `IndexOf` 反查。

过滤或分页隐藏 entry 时，该 entry 没有当前 view index，但仍保留 source index 和选择状态。组标题只存在于 view node 序列，没有 source entry 映射。

### 7.6 SelectedValue

`SelectedValueBinding` 使用 `BindingEvaluator<object?>` 复用 evaluator。主选中 entry 变化或被 Replace 时，ListView 根据对应 item 计算 `SelectedValue`。`SelectedValue` 是只读投影，不按 value 遍历 items 反向选择条目。

选择模型保存按源索引排序的只读快照。批量修改只使快照失效，读取或最外层批次结束时才按需重建。集合变化提交后才比较前后快照并发布属性与业务事件。清空选择时同步清理值绑定求值器的数据上下文。

### 7.7 虚拟化容器

`VirtualizingStackPanel` 只实现视口附近的行。折叠和翻页都可能让同一显示下标对应另一条业务记录。容器准备时从当前行读取 `IsEnabled`，从当前节点读取组头身份，按 `EntryId` 同步选择。回收时清理行数据和选择，列表不为滚出视口的下标保留状态字典。普通 Select 的候选指示在准备容器时按当前候选和源条目计算。

### 7.8 条目分割线与圆角内容裁剪

`ListViewItem` 持有三个 internal DirectProperty：`IsSplitLineVisible`（ListView 写入的分割线决策）、
`IsSplitLineEffectiveVisible` 与 `EffectiveBorderThickness`（由 `ConfigureEffectiveBorderThickness` 合成）。
合成规则为 `showSplitLine = IsSplitLineVisible && !IsGroupItem && BorderThickness.Bottom > 0`；条目模板的
`SplitLineFrame` 只绑定 `EffectiveBorderThickness`、`IsSplitLineEffectiveVisible` 和 `BorderBrush`，因此 Semantic
Style 对容器 `BorderThickness` / `BorderBrush` 的覆盖直接作用到分割线。

`IsSplitLineVisible` 由 ListView 在容器准备完成或索引改变时按可见行号计算。
`IsBorderless || index < Items.Count - 1 || BottomPagination is not null`。无 `BottomPagination` 时最后一项的
分割线被抑制，由 root 外框下边缘承担闭合线；`BottomPagination` 存在时保留（分隔条目区与分页器）；`IsBorderless`
时保留（外框消失后由分割线承担闭合线）。容器回收后重新 prepare 会按新位置重算；集合变化（`Items.CollectionChanged`）、
`BottomPagination` 与 `IsBorderless` 变化时，ListView 对所有已实现容器重新同步，保证追加条目后原最后一项恢复分割线、
删除后新最后一项被抑制。

圆角闭合由内容裁剪承担：root 模板的 `Frame`（`PixelAlignedBorder`）设置 `IsCornerClippingEnabled="True"`，
`DashedBorder` 按 `Frame` 自身的 `BorderThickness` / `CornerRadius` 用
`RoundRectGeometryBuilder.CalculateRoundedCornersRectangleWinUI`（`BackgroundSizing.InnerBorderEdge`，即外框环的
内边缘：边界缩小一个边框厚度、半径减半线宽）构建圆角矩形几何并赋给内容（`DockPanel`）的 `Visual.Clip`。裁剪几何在
子内容坐标系中构建：子内容被 padding + 边框厚度内缩，因此先按 padding + 边框厚度把子内容边界膨胀回外框内边缘，
再交给 builder 内缩（两次抵消后裁剪矩形恰好是子内容边界加回 padding）。条目 hover / selected 背景因此被裁剪到
圆角内边缘，视觉上与 CSS `border-radius + overflow: hidden` 一致；滚动时裁剪随内容平移持续生效。外框环由 `Frame`
自身一次绘制，无任何叠加节点，`BorderBrush`（`ColorSplit`）与分割线同色同粗细。

裁剪会参与 Avalonia 组合器命中测试（`visual.Clip?.FillContains(point)`），因此 `DashedBorder` 在应用裁剪前用
裁剪图形自身探测平台几何命中能力（`FillContains(内部点) && !FillContains(外部点)`）：生产后端（Skia）对圆角几何的
包含判定正确，裁剪正常生效；若运行平台无法正确判定圆角几何包含（headless 测试平台的流式几何桩只跟踪 ArcTo 端点、
按连续三点三角扇近似），裁剪降级为不应用，保证列表内指针输入不受影响。探测点选择由 `SupportsGeometryClipHitTesting`
虚方法承载，测试可覆写以验证裁剪路径。

## 8. 资源、性能与 AOT 边界

ListView 不通过反射访问模板内部结构。模板接入依赖稳定 part 名称、template binding、theme selector 和 Avalonia 属性绑定。

列表主题负责 Token 和实例设置的优先级。普通行由 `ApplyRowTheme` 接收宿主的有效输入，组标题的前景和内距另由组标题主题绑定。外部传入的分页器可独立于模板使用，替换时由列表释放对应绑定并解除翻页事件。

默认 ItemsPanel 是 `VirtualizingStackPanel`。容器回收路径必须保持本地值对称清理，避免 selected、disabled、group item 和 content 状态泄漏到新数据项。

`ListCollectionView` 在首次载入时单次读取源。对无通知的数据源，外部修改后显式调用 `Refresh()`。检测到槽位变化时重建身份并由列表按唯一非空业务键恢复选择。

选择映射使用 source entries、`EntryId -> source index` 和 `EntryId -> view index` 索引表。容器准备、选中查询和选择到容器的映射不得执行基于 item equality 的线性 `IndexOf`。完整 Refresh 允许 O(n) 重建索引表；增量变化更新受影响区间并在同一 refresh transaction 中发布。

`ListSortDescription.FromPath` 存在运行期属性路径访问能力；NativeAOT 应优先使用 `GenerateDataMemberAccessors` 生成访问器，或使用 `ListSortDescription.FromComparer` 提供显式 comparer。

分页器 relay binding 和事件订阅必须在分页器替换时释放。collection view 事件订阅必须在 view 替换时释放，自建 view 必须释放其源集合弱转发器。

文本搜索 timer 不应成为长期后台工作；停止搜索时必须解除 tick 订阅并停止 timer。

## 9. 维护不变量

内部重构必须保持以下不变量：

- `ListView.cs` 保留 public API、事件、ItemsSource 归一、容器生命周期和 collection view 配置入口。
- `ListView.Selecting.cs` 保持选择模型接入、entry/index 映射、SelectedValue 和键盘 / 文本搜索职责，不把选择状态写入数据项或容器作为 owner。
- `ListViewSelectionModel` 是 selected EntryIds、anchor 和 active entry 的唯一 owner；公开属性不得维护平行选择状态。
- 标识映射路径不得使用 item `Equals`、对象引用、`IList.IndexOf` 或 `IListCollectionView.IndexOf` 解析 source entry。
- `SelectedItem`、`SelectedItems` 和 `SelectedValue` 只能从 canonical selection 投影，不作为反向选择输入。
- `ListView.Pagination.cs` 只处理分页器接入和 collection view page 状态同步，不执行数据请求。
- `ListViewItem.cs` 保持条目容器角色，不承载排序、过滤、分页或跨列表全局状态。
- collection view 替换时必须解绑旧 view 事件；只有具备 entry bridge 的 view 可以直接接入，且只有 ListView 自建 view 才能由 ListView dispose。
- `ConfigureFilterDescription`、`ConfigureSortDescriptions` 和 `ConfigureGroupInfo` 重建描述前必须清理旧描述。
- `IsGroupEnabled` 切换后只刷新 view projection，并保持组标题项没有 EntryId 且不进入业务选择结果。
- `GroupPropertySelector` 必须返回稳定 group key；需要兜底分组时由 selector 返回明确 key，不依赖 collection view 自动处理 `null`。
- `GroupListItemData` 是展示层合成项，不得写回用户源集合或被当作业务数据模型扩展点。
- 分页从全局成员序列切片，组头只在切片后生成。修改相同成员的多个显示位置时按 EntryId 统一同步选择。
- `PrepareContainerForItemOverride` 新增状态同步时，必须在 `ClearContainerForItemOverride` 或 virtualizing clear 路径中对称清理。
- EntryId 映射必须同时覆盖 selection change、container prepared、container index changed、auto scroll 和 selected indicator 同步。
- Add、Remove、Move 和 Replace 必须按 collection change index 更新 entries，不按 item equality 定位变化目标。
- Reset 和 ItemsSource 替换只通过唯一非空 item key 恢复选择，不按 item equality 或旧索引回退。
- 分页器替换时必须解除旧 `CurrentPageChanged` 和 relay binding。
- Token 变更必须同步 `ListViewTokenKey`、AXAML 引用和 token.md 语义说明。
- Semantic Part 边界：`ListView` 只发布 `root` / `item` / `groupHeader` 三个 Part；`item` 与 `groupHeader` 的 marker
  分别在 `ListViewItem` 与专用 `GroupHeaderItem` 容器构造时一次性建立，不随 `IsGroupItem` 状态切换，静态模板不增删
  marker，默认主题不消费 `.semantic-*` selector；selection、pagination、empty/loading 与条目 content 不属于 Part。
- 分割线状态机：`IsSplitLineVisible` 只由 ListView 按容器视图位置与 `BottomPagination` / `IsBorderless` 计算，容器
  不得自行决定；集合变化、分页器与 borderless 变化必须重新同步已实现容器；Semantic Style 不能绕过最后一项抑制。
- 条目模板保持 `SplitLineFrame` 绑定 `EffectiveBorderThickness` / `IsSplitLineEffectiveVisible`，默认分割线为 1 DIP
  `ColorSplit`；root 外框与分割线共享同一 `ColorSplit` 基线。
- root 模板保持 `Frame` 开启 `IsCornerClippingEnabled`：内容被裁剪到外框圆角内边缘，条目状态背景不溢出圆角
  口袋区；外框环由 `Frame` 自身一次绘制（`ColorSplit`，与分割线同色），不得再叠加任何覆盖节点。裁剪应用前必须通过
  `SupportsGeometryClipHitTesting` 探测平台几何命中能力，无法正确判定圆角几何包含的平台降级为不应用裁剪。
- 条目表面保持直角与贴边：不恢复条目圆角，`ContentPadding` / `ItemMargin` 保持 `Thickness(0)`。

## 10. 测试与验证

ListView 相关验证入口：

- `tools/performances/AtomUI.Performance/Suites/ListView/ListViewStateVerification.cs`
- `tools/performances/AtomUI.Performance/Suites/ListView/ListViewScenarios.cs`
- `controlgallery/AtomUIGallery/ShowCases/DataDisplay/List/`
- `tests/AtomUI.Controls.Shared.Tests/` 中与 collection view、排序、过滤或数据成员访问器相关的测试。
- ListView 选择和分页按[单元测试与验收规范](../../../../engineering/development/test-value-and-lifecycle.md)验收。

建议验证命令：

```bash
dotnet run --project tools/performances/AtomUI.Performance/AtomUI.Performance.csproj -c Debug --framework net10.0 --no-restore -- --verify-listview-states
dotnet run --project tools/performances/AtomUI.Performance/AtomUI.Performance.csproj -c Debug --framework net10.0 --no-build -- --suite listview --count 60
dotnet test tests/AtomUI.Controls.Shared.Tests/AtomUI.Controls.Shared.Tests.csproj --framework net10.0 --no-restore
python3 scripts/verification/test.py run --scope iterate --path src/AtomUI.Desktop.Controls/ListView
git diff --check
```

验证重点：

- ItemsSource 包装、替换、已有视图直连、外部配置保留和各自生命周期。
- 默认列表、空列表、操作态、分组、过滤、排序和分页显示。
- selected indicator 生命周期：选中、取消选中、切换选中项和虚拟化回收。
- selection 生命周期：重复 item、单选、多选、AlwaysSelected、`SelectionAccess=None`、SelectedValue、Reset key 恢复、分页和分组。
- pagination 生命周期：分页器替换、可见性、对齐、motion、page size、current page 和 detach 后不再被 mutation。
- 虚拟化回收后 disabled、group item、content template 和 selected 状态不串扰。
- Semantic Part 边界：N 个条目时 `semantic-item` 共 N 个、`semantic-group-header` 等于组数；空集合为 0；分组开关、
  容器复用/回收与 items 变化不增删 marker；root 表面投影生效；默认主题不消费 `.semantic-*` selector。
- 分割线与内容裁剪：hover / selected 背景不溢出圆角内边缘（被 `Frame` 的圆角内容裁剪约束）；无 `BottomPagination`
  时最后一项无分割线且外框下边缘为单一闭合线；`BottomPagination` / `IsBorderless` 时最后一项保留分割线；追加 / 删除
  条目后原最后一项恢复、新最后一项抑制；组标题无分割线；三档 SizeType 下规则一致。
- Gallery List ShowCase 的基础和进阶示例显示稳定。

## 状态动效初始化

`ListViewItem` 在构造阶段抑制过渡，覆盖 owner 准备容器时写入的初始选中外观；加载后恢复最新集合。父控件在清理容器之前复位会话，避免离树前的清理写入启动过渡。
共享目标与生命周期契约见 [状态动效初始化架构](../../../../architecture/systems/control-infrastructure/transition-initialization.md)。

## 配色与对比度

主题把选中底色发布在 `ItemSelectedBgColor` 并投射到 `ItemSelectedBg`。选中文字（`LabelOnFill`）与勾标（`IndicatorOnFill`）经 `ContrastAwareForegroundBinding.OnInstanceFill` 绑定，只为应用设置的 `ItemSelectedBg` 求值，主题配好的前景不被改写。悬停底色发布在 `ItemHoverBgColor` 并投射到 `ItemHoverBg`，悬停文字（`LabelOnFill`）只为应用设置的 `ItemHoverBg` 求值。[实例配色与对比度](../../../../architecture/systems/theming/instance-surface-contrast.md)

## 吸顶组头

默认模板在滚动区域内叠加独立组头，复用 GroupItemTemplate。按可见投影缓存组头位置，集合变化失效。布局只检查已实现行，二分查找组头。顶推距离按下一组与当前头实测高度计算。吸顶头复用原折叠动作，键盘仍走原始行，向上移动时给组头留出空间。关闭或卸载后解除订阅。替换或清空模板时还会释放旧的组头和滚动视口引用。
