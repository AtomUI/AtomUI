# Masonry 桌面版实现原理

本文档描述 Masonry 桌面版的内部布局引擎、两种自动列分配策略、响应式状态解析、item container 元数据、Semantic Part marker 和布局变化通知。公共设计与 API 契约见 [Masonry 桌面版架构设计](overview.md)，Semantic Part 契约见 [Masonry Semantic Part 契约](semantic-part.md)，变化记录见 [Masonry Changelog](changelog.md)。

## 1. 实现定位

Masonry 的实现由公开 `ItemsControl` 外壳和 internal `Panel` 布局引擎组成。`Masonry` 暴露布局属性、attached property 和事件；`MasonryPanel` 负责实际 `MeasureOverride` / `ArrangeOverride`。

实现文档聚焦布局计算、稳定列快照、响应式订阅、container 元数据读取、`.semantic-item` marker 生命周期和事件派发，不描述子项控件自身的渲染、图片加载或业务状态。

## 2. 源码文件结构

主要源码：

- `src/AtomUI.Desktop.Controls/Masonry/Masonry.cs`：公开控件类型、布局属性、attached property、`LayoutChanged` 事件入口和 item container prepare marker。
- `src/AtomUI.Desktop.Controls/Masonry/MasonryLayoutStrategy.cs`：公开布局策略枚举，定义稳定列与经典重排语义。
- `src/AtomUI.Desktop.Controls/Masonry/Masonry.SemanticParts.cs`：`item` Semantic Part descriptor；`root` 由生成器隐式补齐。
- `src/AtomUI.Desktop.Controls/Masonry/MasonryPanel.cs`：internal 布局引擎，执行测量、排列、item 入场淡入、响应式断点监听和布局结果比较。
- `src/AtomUI.Desktop.Controls/Masonry/MasonryItemSpan.cs`：子项 span 枚举。
- `src/AtomUI.Desktop.Controls/Masonry/MasonryLayoutChangedEventArgs.cs`：布局结果事件参数。
- `src/AtomUI.Desktop.Controls/Masonry/Themes/MasonryTheme.axaml`：默认 ControlTheme，装配 root chrome `PixelAlignedBorder`、`ItemsPresenter`、离场 ghost 层和 `MasonryPanel`，并提供动效时长 token Setter。

## 3. 核心类职责

`Masonry` 是公共 API 与 Semantic owner 宿主，不直接计算子项矩形。它定义 `ColumnCount`、`ColumnInfo`、`MinColumnWidth`、`MaxColumnCount`、`ColumnGap`、`RowGap`、`Gutter`、`LayoutStrategy` 和 `Masonry.Column` / `Masonry.Span`，并通过继承自 `ItemsControl` 的 `Background`、`BorderBrush`、`BorderThickness`、`CornerRadius`、`Padding` 驱动 root chrome。`PrepareContainerForItemOverride` 负责为已准备 item container 补齐 `.semantic-item` marker。

`MasonryPanel` 是默认布局引擎。它只读取自身 `Children` 中的 item container，不进入 `ItemTemplate` 内部查找 attached property。这样直接子元素和 `ItemsSource` 两种模式可以共享同一布局路径。

`MasonryLayoutChangedEventArgs` 表达有效布局分配，不表达像素矩形。业务 key 由用户数据模型维护，事件和查询都保留排列时的数据项、容器、索引、有效列和整行状态。面板在排列完成时从 ItemsView 捕获原始数据引用，后续查询从已提交的记录构造只读结果，不读取容器的当前 DataContext。只有面板与宿主都具有有效布局并且面板仍归当前模板使用时，GetLayoutSnapshot() 才返回结果。没有订阅和查询时无需分配公开快照。

## 4. 状态与数据流

布局状态流：

```text
Masonry layout properties
  ColumnCount / ColumnInfo / MinColumnWidth / MaxColumnCount
  ColumnGap / RowGap / Gutter / LayoutStrategy
      ↓ theme binding
MasonryPanel properties
      ↓
Resolve effective breakpoint values
      ↓
Resolve effective column count, gaps and LayoutStrategy
      ↓
Measure children and build candidate layout
      ↓
Arrange children and commit StableColumns snapshot
      ↓
Compare effective assignment snapshot and post LayoutChanged outside layout pass

Masonry root chrome properties
  Background / BorderBrush / BorderThickness / CornerRadius / Padding
      ↓ theme binding
PixelAlignedBorder#PART_RootBorder properties
```

响应式属性在当前断点有有效值时覆盖固定配置。`ColumnInfo` 未命中时回退 `ColumnCount` 或容器自适应列数；`Gutter` 未命中或某个维度未声明时回退 `ColumnGap` / `RowGap`。

`MasonryPanel` 同时拥有两类不同生命周期的布局状态：

- Measure→Arrange 候选布局：保存本轮矩形、有效列、整行标记和有效宽度，只跨越当前布局周期。
- `StableColumns` 已提交快照：按容器引用记录最终矩形、有效列和整行状态。最近的排列矩形同时为动效提供位置，列策略失效不影响离场定位。

候选布局用于避免同一 Measure→Arrange 周期重复计算；稳定列快照用于定义跨 resize 和内容尺寸变化的列归属。两者不得合并为同一缓存，也不得在 Measure 阶段提交稳定状态。

Semantic Part 数据流：

```text
Items / ItemsSource
      ↓
Avalonia ItemsControl container resolution
      ↓
Masonry.PrepareContainerForItemOverride
      ↓
container.Classes += MasonrySemanticParts.ItemClass
      ↓
MasonryPanel.Children layout + owner-scoped MasonryItemStyle matching
```

`Masonry.SemanticParts.cs` 只声明 `item`；生成器为 Masonry 隐式补齐 `root` descriptor、`MasonrySemanticParts` 常量和 `MasonryItemStyle`。

## 5. 生命周期与模板接入

`MasonryTheme.axaml` 通过默认 `ItemsPanel` 装配 `MasonryPanel`，并用 `PixelAlignedBorder` 作为 root chrome 承载层。列数、间距和 `LayoutStrategy` 等布局属性通过 binding 从 `Masonry` 传递到 `MasonryPanel`，root chrome 属性则直接绑定到 `PixelAlignedBorder`，避免在 `Masonry` 中重复布局或 chrome 计算。

`MasonryPanel` 在进入可用视觉树后查找最近的媒体断点宿主，订阅断点变化并触发 `InvalidateMeasure`。宿主替换、detached 或控件释放时必须解除订阅。detached 同时清除候选布局和稳定列快照，不能通过字典继续持有已离开布局引擎的 item container。

Masonry 不 override `ItemsControl` 的 `NeedsContainer` 或 `CreateContainer`，不主动创建包装容器。两种内容提供方式的容器层级仍由 Avalonia 基类决定。`PrepareContainerForItemOverride` 先释放容器原有的离场托管，再委托基类准备容器并幂等添加 `.semantic-item` class；该 marker 覆盖直接子元素和 `ItemsSource` generated `ContentPresenter` 两条路径。

## 6. 交互与事件处理

Masonry 不拦截 pointer、keyboard、focus、drag/drop、context menu 或子项动画事件。所有交互保留给子项控件和外层页面。

`LayoutChanged` 派发必须避开 Avalonia layout pass。布局过程中只记录最新有效分配快照；需要通知时通过 dispatcher 或等价机制延后派发，避免用户 handler 修改属性造成 layout re-entry。事件比较不包含像素矩形，因此 `StableColumns` 下仅有宽高或纵向位置变化时不派发；`Reflow` 重新计算后若有效列分配未变化，也不派发。

面板在有订阅者时比较每一项的数据和容器引用、顺序、列和跨列状态。每个面板至多排队一次，回调在布局外检查排列是否仍然有效，再比较最终分配并生成独立只读快照。待派发时发生的新布局会合并到最终结果。面板脱离视觉树时取消回调、清除历史快照。

空集合也是有效布局状态。从非空布局变为空布局时派发一次空结果；布局持续为空时不重复派发。

## 7. 内部算法与关键流程

布局算法由 Avalonia `MeasureOverride` 与 `ArrangeOverride` 驱动：

```text
MeasureOverride(availableSize)
  resolve width
  resolve effective columns and gaps
  if the input width is unchanged and an arranged width is recorded:
    measure children with the recorded arranged width
  for each visible child in order:
    resolve span and explicit column
    measure child with column width or full width
    resolve automatic column through LayoutStrategy
    compute rect and update per-column heights
  cache rects for arrange
  return Size(resolvedWidth, maxColumnHeight)

ArrangeOverride(finalSize)
  record the final effective width
  reuse the Measure layout when the effective width is unchanged
  otherwise remeasure and recompute for the final width
  arrange each child using cached rect
  commit StableColumns container-to-column assignments
  compare the public LayoutChanged assignment snapshot
  return finalSize
```

`MeasureOverride` 将矩形、列和整行状态写入可复用的值类型数组，另存有效宽度、高度、列数和条目数量。列高缓冲区按有效列数清零。`ArrangeOverride` 先解析最终尺寸对应的有效宽度；如果宽度和条目数量与测量结果一致，直接复用该结果，不再重复遍历 item 和列高集合。若宿主以无限宽度 Measure、再以有限视口宽度 Arrange，子项必须按最终列宽重新 Measure 后计算布局，不能复用基于另一宽度产生的 DesiredSize。候选缓存只跨越当前 Measure→Arrange 周期，Arrange 消费后即失效，缓冲区可在下次测量中复用。

Measure 约束宽度与 Arrange 最终宽度不一致很常见：Avalonia 布局取整只对 Arrange 尺寸向上取整，小数测量约束（奇数宽度的星号列、小数宽度宿主、分数缩放）会得到更宽的排列宽度；可横向滚动的 `ScrollViewer` 则以无限宽度 Measure、再以视口宽度 Arrange。Arrange 按最终列宽重测后，宽度相关子项（Uniform 图片、Skeleton、换行文本等）的 DesiredSize 变化会使面板 Measure 失效；若下一轮仍按原约束测量，子项尺寸来回翻转，形成永久布局循环——触发 Avalonia layout cycle 告警，且窗口内每次无关布局请求都会重测全部子项多轮。因此 Arrange 记录本次有效宽度；之后 Measure 输入宽度不变时按该宽度测量子项，使 Measure 与 Arrange 收敛到同一列宽。返回的 DesiredSize 宽度仍按 Measure 约束解析，不使用记录的排列宽度，避免无限宽度宿主把旧排列宽度当作内容 extent 保留（视口缩小后出现多余横向滚动）。Measure 输入宽度变化、断点变化或 detached 时清除该记录。

有效列数：

```text
if ColumnInfo hits current breakpoint:
  EffectiveColumnCount = ColumnInfo
else if ColumnCount > 0:
  EffectiveColumnCount = ColumnCount
else:
  EffectiveColumnCount = floor((AvailableWidth + EffectiveColumnGap) / (MinColumnWidth + EffectiveColumnGap))
  EffectiveColumnCount = clamp(EffectiveColumnCount, 1, MaxColumnCount)
```

有效列宽：

```text
EffectiveColumnWidth =
  (AvailableWidth - EffectiveColumnGap * (EffectiveColumnCount - 1)) / EffectiveColumnCount
```

排列规则：

1. 按 `Children` 顺序处理子元素。
2. 不可见子元素不参与列高计算。
3. 普通子元素以有效列宽、无限高度测量。
4. `Masonry.Span=Full` 子元素以完整有效宽度、无限高度测量。
5. 指定 `Masonry.Column` 的子元素放入有效列；未指定列的子元素按有效 `LayoutStrategy` 解析列。
6. 多列等高时选择索引最小列。
7. 整行项从当前最高列之后开始，并将所有列高度同步到该子项底部。

自动列策略：

```text
Reflow
  every CalculateLayout call:
    assign each automatic item to the current shortest column
    do not read or commit cross-layout column assignments

StableColumns
  no committed assignment or changed effective column count:
    assign automatic items with the shortest-column algorithm
  unchanged effective column count:
    reuse the committed column for every existing item container
    assign only previously unseen item containers to the current shortest column
  after Arrange:
    commit the item-container-to-column snapshot
```

`Reflow` 保留经典 shortest-column 语义，但“重新计算”不等于每次都会产生不同结果；只有宽度、测量高度、item 集合或布局规则使最短列选择发生变化时，最终列归属才会变化。

稳定列快照以直接 item container 实例为 key，不使用数据索引或业务 key。这样删除或插入子项时，仍存在的 container 不会因索引移动而换列；新 container 才参与最短列选择。快照只在 Arrange 完成后提交，Measure 中间结果不成为下一轮布局的稳定状态。每次排列更新现有映射，移除容器时即删除对应记录。列数相同且原记录为可见单列项时直接复用原列，省去最短列查找。隐藏条目的列号为 `-1`，再次显示时重新选列。

`StableColumns` 不等待异步内容进入最终状态。图片占位、延迟文本或其他内容第一次完成 Arrange 后，当前列分配即成为已提交状态；后续 DesiredSize 变化重新计算列高、矩形和同列后续子项的纵向位置，但不改变现存 container 的列。若调用方需要初始列平衡接近最终内容，应提供宽高比、稳定占位尺寸或显式选择 `Reflow`。

稳定列失效规则：

| 触发条件 | 稳定列处理 | 下一次布局 |
| --- | --- | --- |
| `LayoutStrategy` 改变 | 立即使稳定列归属失效。 | 按目标策略重新计算；切换到 `StableColumns` 时在 Arrange 后提交新快照。 |
| 有效列数改变 | 旧列索引不再复用。 | 全部自动子项按新列数重新计算并提交。 |
| 直接 item container 的 `Masonry.Column` 或 `Masonry.Span` 改变 | 使全部稳定列归属失效并调用 InvalidateMeasure。 | attached property 优先，其他自动子项按当前策略重新计算。 |
| 可用宽度、子项 DesiredSize 或间距改变，但有效列数不变 | 保留快照。 | 现存 container 保持列，只重新计算尺寸和纵向位置。 |
| 新增或删除 item container | 保留仍存在 container 的提交列。 | 新 container 进入当前最短列；删除项在集合变化时移除。 |
| item container 变为不可见 | 本轮提交时记录为隐藏。 | 再次可见时作为未提交项进入当前最短列。 |
| `MasonryPanel` detached | 清空快照和候选布局。 | 重新接入后从无提交状态开始。 |

Measure 与 Arrange 的布局结果必须对同一输入保持一致。缓存不能跨越影响布局的属性变更、子元素变更或可用宽度变更。

## 8. Item 动效

Masonry 的 item 支持入场淡入与离场淡出。**重新布局不做任何 item 动画**：内容高度变化（例如图片加载完成）、宽度变化（拖拽缩放）、列数或断点
变化、增删 item 引起的位置变化，既有 item 都直接就位，不做位置滑动，也不淡入。排列矩形使用面板局部坐标。RTL 由视觉树统一镜像，离场占位将原矩形变换到托管层坐标。

不做重新布局动画的原因：拖拽缩放每帧都会重新布局，图片陆续加载也会连续移动同列后续 item。逐项位置动画（每项一个
`Animation`）会让 item 持续落后于布局位置（视觉滞后、缩放时列间距错乱），并随移动 item 数量线性占用 UI 线程。
脚本化渲染验证（真实 MasonryShowCase 图片示例，60 帧拖拽缩放）中，去掉位置动画后 UI 线程忙碌时间约下降 30%，渲染帧与
完全禁用动效逐像素一致。

时长与缓动来源：

- `MotionDuration`（入场）：ControlTheme Setter 取 `MotionDurationSlow` token，默认 300ms。
- `LeaveMotionDuration`（离场）：ControlTheme Setter 取 `MotionDurationFast` token，默认 100ms。
- 缓动取设计语言的全局 `MotionEaseOut` Token（antd `motionEaseOut = cubic-bezier(0.215, 0.61, 0.355, 1)`），主题外回退到 `CubicEaseOut`。
- 全局 `EnableMotion=false` 时 token 值归零，全部动效退化为瞬时（无预置、无动画、立即移除）。

驱动模型（`MasonryPanel`）：

```text
ArrangeOverride
  → 已知视口时，为范围内新容器启动淡入
  → 提交容器矩形与列分配
EffectiveViewportChanged
  → 首次获得视口时，仅启动范围内的入场淡入
  → 视口移动后，结束已经远离范围的入场淡入
```

动效范围是面板最近一次 `EffectiveViewportChanged` 报告的有效视口向四周各扩展一个视口尺寸，用于避免一次挂载大量 item
时为不可见 item 创建入场动画。首次 Arrange 早于视口通知时先记录容器矩形，收到首个有效视口后再决定入场范围。非有限视口按可见处理。视口为空（面板整体不可见）时不创建动效。面板只持有一个视口订阅，进入 Masonry
视觉树时订阅，detached 时解除。

入场时机来自 Arrange 运行时状态（是否首次排列、是否接近可见区域），ControlTheme 无法表达，因此在面板代码驱动；时长值由
ControlTheme 从 token Setter 提供（`MasonryTheme.axaml`）。起始值以 Animation 优先级预置避免首帧闪烁；结束后通过
`SetValue` 返回的 `IDisposable` 句柄释放——`AvaloniaObject.SetValue` 对非 LocalValue 优先级的 `UnsetValue` 是静默忽略的，
必须 Dispose 句柄才能回落用户样式基值（样式值/本地值在动效结束后自动接管）。每次入场运行持有独立状态（取消源、预置句柄），
正常结束、取消、视口裁剪和 detached 都通过同一释放路径归还句柄。

离场淡出（ghost 层托管，`Masonry`）：

```text
item 从集合移除
  → MasonryPanel.ChildrenChanged 在基类移除视觉节点后取消入场并取出已提交矩形
  → Masonry.RemoveItem 在时长有效、容器可见且具备有效矩形时托管离场
  → 控件创建瞬态 ghost host Border，承载被移除容器，置于模板 PART_MotionGhostLayer 的原位置
  → Opacity 1→0 淡出（LeaveMotionDuration）
  → 释放：host.Child 置空并从 ghost 层移除
```

ghost host 是控件创建的瞬态承载节点，不属于语义部件；淡出期间容器保留 `.semantic-item` marker（antd CSSMotion leave
期间节点仍在 DOM）。同一容器在淡出期间加入原控件或另一 Masonry 时，新所有者在容器准备阶段通过实际父级找到托管对象，同步取消动画并归还容器。直接子项已在逻辑子集合中时，还要恢复正确的逻辑父级。模板变化、离树和关闭动效都会释放在途托管。`Children` 集合的 `ResetBehavior.Remove` 保证 `Clear()` 产生逐项 Remove 事件，离场路径统一，无需 Reset 分支。

## 9. 资源、性能与 AOT 边界

Masonry 不使用反射读取 item template 内部元素，不创建不可见测量控件，不通过透明元素扩展命中区域。Semantic Part 常量、descriptor 和 `MasonryItemStyle` 均由源生成器在编译期生成，不依赖运行时程序集扫描。

面板独自维护以容器引用为键的已排列数据。容器移除时删除其记录，面板离树时清空全部记录。测量缓冲区仅存放值类型，事件快照独立于缓冲区。

响应式 resolver 必须保持纯计算属性，不依赖 VisualTree、主题资源或控件实例默认值。控件级 fallback 始终保留在 Masonry effective state 层。

布局变化通知比较维度只包含 item container 数量、顺序、有效列和 `IsFullSpan`。不把像素矩形作为事件比较维度，可以避免宽度变化、字体渲染或子项高度细微变化造成高频事件。

## 10. 维护不变量

内部重构必须保持以下不变量：

- `MasonryPanel` 保持 internal。
- `MasonryPanel` 只读取直接 child 上的 `Masonry.Column` 和 `Masonry.Span`。
- 直接子元素模式不额外包装子项；`.semantic-item` marker 加在用户直接子 `Control` 上。
- `ItemsSource` 模式通过基类生成 `ContentPresenter`，Masonry 不重写容器生成；`.semantic-item` marker 加在 generated container 上。
- `MasonryItemStyle` 的 `ContractType` 保持 `Control`，不得收窄到 `ContentPresenter` 或任何具体 item 控件。
- root chrome 由默认主题中的 `PixelAlignedBorder` 承载；`Background`、`BorderBrush`、`BorderThickness`、`CornerRadius` 和 `Padding` 仍然属于 Masonry 的 inherited root 属性，不要改成 item 属性。
- 响应式断点变化只触发布局失效，不在断点回调中执行完整布局或派发事件。
- Measure→Arrange 同一有效宽度必须复用已测量的布局结果；不得在正常布局周期中无条件重复执行第二次 `O(items × columns)` 计算。
- 布局缓存不得跨越宽度、断点或下一次 Measure；Arrange 消费后必须释放缓存引用。
- `LayoutChanged` 不在 layout pass 内同步派发。
- `LayoutChanged` 只比较数据与容器引用、数量、顺序、有效列和整行状态，不因像素矩形、列宽或列内纵向位置变化派发。
- `StableColumns` 的持久状态只由 `MasonryPanel` 拥有，并按 item container 引用关联；不得退化为按索引保存。
- `StableColumns` 只在 Arrange 后提交分配；Measure 不得修改已提交快照。
- `StableColumns` 不等待异步内容加载完成；调用方通过尺寸约束控制首次分配依据。
- `Reflow` 每次布局计算都从当前高度状态执行 shortest-column 分配，不读取稳定列快照。
- 替换 `ItemsPanel` 等价于替换布局引擎，Masonry-specific 布局语义不再由默认面板保证。
- item 动效时长只来自 ControlTheme token Setter（`MotionDurationSlow` / `MotionDurationFast`）；动画优先级持有必须能释放回用户样式基值，释放 `SetValue` 预置必须 Dispose 返回句柄。
- 新项只入场淡入；重新布局（内容高度、宽度、列数、断点、增删 item 引起的位置变化）不做任何 item 动画，既有 item 直接就位；移除项由 ghost 层在原位置淡出且保留 marker。
- 入场淡入只在动效范围（有效视口四周各扩展一个视口尺寸）内创建；动效数量不得随 item 总数线性增长。面板只持有一个 `EffectiveViewportChanged` 订阅。
- Measure 输入宽度不变时必须按上次 Arrange 有效宽度测量子项，避免 Measure/Arrange 宽度来回翻转形成布局循环；DesiredSize 宽度仍按 Measure 约束解析。
- ghost host 由控件创建，不参与命中测试；容器重加入必须在生成器挂载容器之前释放 ghost；`Masonry` detached 时清空全部 ghost。
- RTL 通过继承的视觉变换作用于排列及托管层。逻辑顺序、列索引与布局算法维持同一模型。

## 11. 测试与验证

验证范围：

- 默认值和无效值归一：列数、列宽、最大列数、水平/垂直间距。
- 响应式：`ColumnInfo`、`Gutter`、partial breakpoint map、水平/垂直维度独立 fallback。
- 布局：shortest-column、显式列、整行项、不可见子项、无限宽度、tie-break、Measure/Arrange 宽度不一致时不形成布局循环且不保留过期 extent。
- 策略：默认 `StableColumns`、同列数 resize 和 DesiredSize 变化保持列、增删 container 保持现存列、`Reflow` 重新计算、列数及 attached property 变化重建分配、策略切换清空快照。
- 容器：直接子元素、`ItemsSource`、`ItemContainerTheme`、替换 `ItemsPanel`、`.semantic-item` marker 和 `MasonryItemStyle` route。
- 事件：有效布局分配变化、空集合通知、重复通知合并、layout pass 外派发。
- 动效：时长 token 管道、入场起点预置与结束后样式基值回落、重新布局不做 item 动画、零时长退化、离场 ghost 原位淡出/释放/重加入归还/Clear 全托管、RTL 镜像。
- Gallery：图片加载、异步高度变化、响应式示例、整行项示例、Semantic Part Preview 和 Semantic Style 示例。
- 文档改动：运行 `git diff --check`。
