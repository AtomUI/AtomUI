# Select 桌面版实现原理

本文档描述 Select 桌面版的输入壳体、选项集合、选择同步、过滤、Tags 动态选项、候选弹层、异步加载、Form 和 Token 资源边界。共享输入分层见 [输入控件共享架构设计](../input-control-architecture-design.md)，公共设计与 API 契约见 [Select 桌面版架构设计](overview.md)，鼠标与键盘的统一候选状态见 [Select 候选交互设计](candidate-interaction-design.md)，Token 语义见 [Select Token 设计](token.md)，变化记录见 [Select Changelog](changelog.md)。

Popup 接入边界：`AbstractSelect` 负责业务状态和内容准备，`PART_Popup` 负责实际显示。钉住状态由模板绑定传递，模板替换时释放旧 Popup 的事件和可见性订阅；普通外点、Escape、失焦和业务关闭在 pinned 状态下被拦截，detach、窗口销毁、跨 TopLevel 和无效锚点必须走生命周期关闭并释放 Popup host。完整状态机见 [Popup 钉住打开设计](../../other/popup/popup-pinned-open-design.md)。

## 1. 实现定位

Select 的实现以 `AbstractSelect` 为选择与弹层基类，输入表面复用 `InputControlFrame` / `AddOnDecoratedBox`，`Select` 本体负责选择业务状态，候选列表和结果区域由内部控件承载。实现文档聚焦 Select 自身的状态编排、生命周期和维护边界，不重新说明 ListView 的通用虚拟化、shared frame 的输入外观或 PopupHost 的全局资源规则。

Tags 模式的动态选项必须作为 Select 自身运行时状态维护。用户声明的 `Options`、绑定的 `OptionsSource` 和异步加载结果都属于用户选项源，Select 不得为了创建自定义 tag 写入这些源集合。

## 2. 源码文件结构

主要源码：

- `src/AtomUI.Desktop.Controls/Select/AbstractSelect.cs`：输入壳体、弹层状态、公共输入属性、Form / CompactSpace / Motion 接口和 popup 生命周期。
- `src/AtomUI.Desktop.Controls/Select/Select.cs`：public Select API、protected 扩展 hook、弹层列表生命周期、选择与 Form 同步、过滤输入、键盘和指针处理。
- `src/AtomUI.Desktop.Controls/Select/Select.Options.cs`：映射换源后的选择，增量维护用户选项和 Tags 动态选项组成的候选集合。
- `src/AtomUI.Desktop.Controls/Select/Select.SemanticParts.cs`：Select 的 13 个 Semantic Part 声明（见 [Select Semantic Part 契约](semantic-part.md)）。
- `src/AtomUI.Desktop.Controls/Select/Select.AsyncOptionsLoad.cs`：异步候选加载和私有加载完成流程。
- `src/AtomUI.Desktop.Controls/Select/SelectOption.cs`：`ISelectOption` 和默认 `SelectOption`。
- `src/AtomUI.Desktop.Controls/Select/SelectCandidateList.cs`：统一 active candidate、鼠标与键盘候选导航、提交取消、最大选择数和隐藏已选项。
- `src/AtomUI.Desktop.Controls/Select/SelectCandidateListItem.cs`：active candidate 和 committed selection 的容器状态投影。
- `src/AtomUI.Desktop.Controls/Select/SelectResultOptionsBox.cs`：多选结果标签和过滤输入承载。
- `src/AtomUI.Desktop.Controls/Select/SelectHandle.cs`：右侧展开、loading、清除和 Form feedback 图标。
- `src/AtomUI.Desktop.Controls/Tooltip/OverflowTip.cs`：共享溢出 tooltip attached behavior，供单选结果和多选 tag 复用。
- `src/AtomUI.Desktop.Controls/Select/DataLoad/*`：异步候选加载接口、结果和事件参数。
- `src/AtomUI.Desktop.Controls/Select/SelectToken.cs`：Select 控件 Token。
- `src/AtomUI.Desktop.Controls/Select/Themes/*.axaml`：Select 根模板、候选列表、结果标签、handle、输入壳体和 token 样式。

## 3. 核心类职责

`AbstractSelect` 是 Select 家族的选择与弹层边界。它维护 `IsDropDownOpen`、popup placement、弹层打开/关闭事件、打开期间可见性订阅、TopLevel 失活订阅、Form 状态映射和 shared frame 的 CompactSpace 投射；它不重新计算输入表面有效状态。

`Select` 是选项选择协调器。它维护用户选项源、运行时动态选项、有效候选选项、`SelectedOption`、`SelectedOptions`、`Mode`、过滤值、默认值映射和候选列表同步。它不直接绘制候选项或标签，而是把状态传给内部控件。

`SelectCandidateList` 是候选选择边界。它继承 `ListView`，拥有唯一 active candidate，负责把鼠标移动和键盘导航映射到同一候选状态，并处理过滤、分组、虚拟化容器、最大选择数禁用和 `Committed/Canceled` 事件。完整交互不变量见 [Select 候选交互设计](candidate-interaction-design.md)。

`SelectResultOptionsBox` 是多选结果边界。它按选项引用保留未变化的标签前缀和后缀，只替换中间发生变化的部分。搜索编辑框留在面板内，外部写值不抢焦点。
固定上限仅创建可见标签。响应式面板先检查标签和编辑框能否完整排入一行，发生溢出时才测量实际提示文字并腾出位置。`SelectTag` 的底色（Filled 使用 `FilledMultipleItemBg`，其余外观使用 `MultipleItemBg`，经 `SelectTag.TagBackground` 继承）作为 Tag 的计算底色投射，文字保持主题配对，不在运行期求值；只有应用样式为标签设置的 `Background` 才求值。[实例配色与对比度](../../../../architecture/systems/theming/instance-surface-contrast.md)

预设尺寸下，多选和 Tags 模式用同一个首行高度预算。标签高于该尺寸的文本行高时，
`SelectAddOnDecoratedBox` 从上下内边距中扣除可容纳的差值。只要标签和过滤输入能放在一行，
首个标签就不会撑高输入框。`SelectWrapPanel` 根据可用宽度测量每一行，内容换行后仍会撑高输入框。

`OverflowTip` 是跨选择类控件复用的显示增强边界。Select 模板把 `IsShowOverflowTip`、`OverflowTipDelay`、`OverflowTipPlacement` 和当前展示文本传给该 attached behavior；单选显示节点以外层 `SelectAddOnDecoratedBox` 作为 `PlacementTarget`，避免 tooltip 左边按内部文本 padding 对齐；`SelectResultOptionsBox` 动态创建 tag 时把同一组设置绑定到每个 `SelectTag`。它只在视觉溢出时托管自己写入的 `ToolTip.Tip`，用户显式设置的 tooltip 不会被覆盖或清理。

`SelectHandle` 是右侧操作边界。它根据 loading、过滤、展开状态选择当前图标，并把清除按钮点击转换为 `ClearRequestedEvent`。

## 4. 状态与数据流

初始化流：

```text
Select()
  → RegisterTokenResourceScope(SelectToken)
OnInitialized()
  → if FilterValueSelector == null, use HeaderFilterPropertySelector
OnLoaded()
  → ConfigureDefaultValues()
```

选项源流：

```text
OptionsSource changed
  → remember current selection identity
  → update user option source
  → rebuild effective options from user option source + runtime tag options
  → remap selected option by ItemKey or Content, preserving runtime tag options when no user option matches
  → if no remap, ConfigureDefaultValues()
```

选择同步流：

```text
CandidateList.Committed / SelectionChanged
  → SelectedOption or SelectedOptions
  → update SelectedCount / placeholder / result visibility
  → sync CandidateList.SelectedItem / SelectedItems
  → notify Form for the active mode
  → raise SelectionChanged
```

候选交互流：

```text
PointerMoved / Up / Down
  → resolve enabled non-group candidate
  → update ActiveIndex + ActiveItem
  → project IsActiveCandidate to realized container
  → SelectCandidateListItemTheme active visual
Enter / pointer click
  → commit or toggle the same interaction target
  → SelectedOption / SelectedOptions
```

active candidate 是提交前交互状态，不写入 `ISelectOption`，也不提前改变 public selection。鼠标路径只迁移候选，不滚动列表；键盘路径在共享状态写入完成后把候选滚动到可见区域。

过滤流：

```text
SelectFilterTextBox.TextChanged
  → FilterValue = trimmed text or null
  → RefreshQuery cancels any superseded request
  → OptionsProvider, otherwise Populating
  → if unanswered, filter the local collection by Filter + FilterValue + FilterValueSelector
  → on success, allow a new tag when no option matched
  → project the active candidate and publish a read-only Populated.Options snapshot
```

Form 流：

```text
Form.SetValue(object?)
  → Single: SelectedOption
  → Multiple/Tags: SelectedOptions
Form.GetValue()
  → Single: SelectedOption
  → Multiple/Tags: SelectedOptions
Form.ClearValue()
  → clear current selection
DataValidationErrors
  → InputControlFrame.EffectiveStatus
ValidateStatus
  → FormStatus → InputControlFrame + feedback
FeedbackControl
  → FormFeedback → SelectHandle
```

## 5. 生命周期与模板接入

`AbstractSelect.OnApplyTemplate()` 负责稳定模板 part 接入：

- 重新计算 popup 最大高度。
- 解除旧 `Popup.Opened` / `Popup.Closed` 订阅。
- 获取新的 `PART_Popup` 和 `PART_AddOnDecoratedBox`（具体类型为 `SelectAddOnDecoratedBox`）。
- 订阅新 popup 的 opened / closed。

`Select.OnApplyTemplate()` 在基类接入前调用 `ClearPopupContent()`，确保旧候选列表及其绑定和事件订阅被释放。基类接入后，Select 获取 `PART_SingleFilterInput`，设置 `Popup.OverlayInputPassThroughElement`，并重新配置 placeholder、选择空状态、单选结果、伪类、过滤输入和有效搜索状态。

单选结果和多选 tag 的溢出提示不创建独立 popup 或 timer。模板和动态 tag 只声明 `OverflowTip` attached properties，实际展示延迟与位置继续由 `ToolTip.ShowDelay` 和 `ToolTip.Placement` 处理；禁用 `IsShowOverflowTip` 或文本不再溢出时只清理由 `OverflowTip` 自己写入的 tooltip。

模板应用后，`PART_Popup.Child` 已经是空的 `PopupFrame`。`EnsurePopupContent()` 在首次实际打开时创建候选列表、投射宿主属性并订阅选择事件，然后将列表挂到 `PopupFrame.Child`。普通关闭复用这个列表。

替换或清空模板、控件卸载时，`ClearPopupContent()` 先使旧列表失效，再解除选择、提交、取消事件和宿主属性绑定，清空列表的 `ItemsSource`、`TemplatedParent` 和外壳的 `Child`。多选勾选指示由候选列表自己的主题依据 `SelectionMode` 设置。

空候选状态由 `EnsurePopupContent()` 中的绑定驱动：`AbstractSelect.IsShowEmptyIndicator`、`EmptyIndicator` 和 `EmptyIndicatorTemplate` 绑定到候选列表的对应 `ListView` 属性。`SelectCandidateList.ConfigureEmptyIndicator()` 覆写必须同时维护 `IsEffectiveEmptyVisible` 与 `IsDefaultEmptyIndicatorVisible`：未提供自定义 `EmptyIndicator` / `EmptyIndicatorTemplate` 时显示主题内置的默认 `Empty`（`PresetImage=Simple`，对应 Ant Design 的 No data）；显式设置的 `EmptyIndicatorPadding` 传给当前候选列表，清除后恢复 `ListViewTheme` 按尺寸提供的默认值。

Popup 打开期间，`AbstractSelect.PopupOpened()` 通过 `SubscriptionsOnOpen` 订阅自身和祖先的可见性变化；Popup 关闭时清空这些订阅。控件 detach 时释放 TopLevel deactivation 订阅，窗口失活时关闭弹层。

## 6. 交互与事件处理

候选交互由 [Select 候选交互设计](candidate-interaction-design.md) 定义。`SelectCandidateList` 维护唯一 active candidate；`IsActiveCandidate` 是容器投影，`:pointerover` 只作为鼠标命中输入。

键盘路径：

- `Select.OnKeyDown()` 优先处理 `F4` 和 `Alt+Up/Down`。弹层打开时，其余候选导航、提交和取消由 `SelectCandidateList.ProcessKeyDown()` 处理。
- `Up/Down` 从当前视图位置按方向查找下一项，跳过组头、禁用项和隐藏项。一次最多遍历一圈，找到目标就停止，候选变化后滚动到可见区域。
- `Enter` 提交或切换当前 active candidate，不能从鼠标或键盘之外的视觉状态推导提交目标。
- 弹层关闭时 `Up/Down`、`Enter`、`Space` 打开弹层。
- 弹层打开时 `Escape` 关闭弹层。
- `SelectResultOptionsBox.KeyDownEvent` 在 tunnel / bubble 阶段进入 `HandleFilterInputKeyDown()`，用于多选删除最后一个 tag。

指针路径：

- 候选项 PointerMoved 只在鼠标进入另一个可用候选项时迁移 active candidate；同项移动必须快速返回。
- 鼠标候选迁移不调用 `ScrollCandidateItemIntoView()`，不提交选择，也不扫描全部候选容器。
- 指针移动到 group 或不可用候选项时保留原 active candidate；`:pointerover` 不独立绘制候选背景。
- popup 内部点击不关闭弹层。
- 多选 tag 的关闭按钮点击不触发外层打开/关闭切换。
- 控件按下时设置标准 `:pressed`，释放时根据状态打开或关闭弹层。

候选提交：

```text
SelectCandidateList.Committed
  → Single: SelectedOption = CandidateList.SelectedItem
  → Multiple/Tags: SelectedOptions = CandidateList.SelectedItems copy
  → IsDropDownOpen = false
```

`SelectedOption` 和 `SelectedOptions` 都是默认 `TwoWay` 的绑定入口。`SelectedOptions` 采用属性替换作为用户交互回写方式；如果外部绑定源提供 `INotifyCollectionChanged` 集合，集合原地 `Add` / `Remove` / `Reset` 也会进入同一条选择刷新路径，更新 Form 值通知、`SelectionChanged`、已选标签、候选列表选择和 `SelectedCount`。

候选取消：

```text
SelectCandidateList.Canceled
  → IsDropDownOpen = false
```

## 7. 内部算法与关键流程

### 7.1 默认值映射

`ConfigureDefaultValues()` 只在当前选择为空时使用 `DefaultValues`。单选取第一个默认值，多选和 Tags 遍历所有默认值。比较顺序为：

```text
DefaultValueCompareFn(defaultValue, option)
  else defaultValue.ToString() == option.Content?.ToString()
```

### 7.2 选项替换后的选择保留

`OptionsSource` 变化前，控件先把当前选择转换为稳定 identity：

```text
有 ItemKey（包括空文本键）→ 按 EntityKey 匹配
无 ItemKey 且有 Content → 按无键项的 Content 文本匹配
两者都缺失 → 仅保留同一实例
```

整体换源优先保留仍在源中的同一实例，其次按 identity 映射到新源的第一个匹配项。Tags 保留未匹配的已选动态项。没有保留下来的选择时应用默认值。映射前后实例和顺序一致时保留原选择集合。

同一选项集合的增删、替换和移动按变更范围更新有效候选。删除操作只从选择中剔除已经离开用户源的实例。这个检查由 Select 执行，弹层打开、关闭和尚未创建列表时具有相同行为。

### 7.3 用户选项源、运行时动态选项和有效候选选项

Select 必须分离三类选项状态：

```text
用户选项源
  = XAML 内容子项 Options
  + OptionsSource
  + OptionsLoader result

运行时动态选项
  = Tags 模式根据过滤输入创建的 IsDynamicAdded 选项

有效候选选项
  = 本地筛选时使用用户选项源和运行时动态选项
  = 外部提供时使用当前查询返回的有序快照
```

`SelectCandidateList.ItemsSource` 应消费有效候选选项，而不是直接消费 `Options`。这样可以保持 `OptionsSource` 的 ItemsSource 契约，避免在外部集合处于只读绑定语义时写入运行时 tag。

外部查询结果直接按返回顺序显示。控件使用 `ItemKey` 为新实例投影勾选状态，保留原有选择和表单值。查询中、失败、取消及过期的结果都不能触发新标签。

Tags 模式下，本地查询成功、搜索文本非空且当前候选列表没有结果时，控件创建 `IsDynamicAdded=true` 的 `SelectOption`，并加入运行时动态选项集合。如果该动态选项未被选中且输入内容不再匹配，或者选中项变化后不再包含它，控件只从运行时动态选项集合中移除。

删除 tag 时，如果被删除选项是动态选项，只更新 `SelectedOptions`、运行时动态选项集合和有效候选选项。不得修改用户 `OptionsSource`，也不得向 XAML 内容子项 `Options` 执行 `Add` / `Remove`。

`OptionsSource` 替换或异步加载结果到达后，Select 优先保留原实例，再按源顺序使用 `ItemKey` 匹配。仅在两项都没有键时回退到 `Content` 文本匹配。多选换源时，同键的新条目各自只供一次替换。已选动态选项在用户选项源中找到等价正式选项时应映射为正式选项，并清理对应动态选项；找不到时保留已选动态选项，保证用户已经创建的 tag 不因外部数据刷新丢失。

### 7.4 最大选择数

多选上限以宿主的 `SelectedOptions` 为准，包括外部绑定的禁用项和被过滤项。达到上限时仅允许取消可用的已选项。上限改变时更新已实现的容器，新建与回收后复用的行在恢复数据后应用相同规则。原本禁用的选项始终禁用。

### 7.5 弹层尺寸

`ConfigureMaxDropdownHeight()` 使用：

```text
MaxPopupHeight = ItemHeight * DisplayPageSize
               + PopupContentPadding.Top
               + PopupContentPadding.Bottom
```

`ConfigurePopupMinWith()` 在 `IsPopupMatchSelectWidth=true` 时把 `EffectivePopupWidth` 设置为 Select 排列后的宽度，展开期间随宽度变更更新。关闭宽度匹配后最小宽度恢复为 `0`。

### 7.6 右侧内容和 handle binding

Select 根模板中的稳定 template part 关系优先由 AXAML 表达。右侧内容区域位于 `SelectAddOnDecoratedBox.InnerRightContent` 内容边界内，内部节点不能依赖 `TemplateBinding` 取得 Select，因此使用 `$parent[atom:Select]` compiled ancestor binding：

- `SelectMaxCountIndicator` 通过 compiled ancestor binding 接收 `MaxCount`、`SelectedCount` 和 `IsShowMaxCountIndicator`。
- `PART_ContentRightAddOnPresenter` 通过 compiled ancestor binding 接收 `InnerRightContent`、`InnerRightContentTemplate`，并用 `ObjectConverters.IsNotNull` 控制显示。
- `SelectHandle` 通过 compiled ancestor binding 接收 Form feedback、loading 图标、展开图标、过滤状态、启用状态、motion、loading、clear、选择为空和下拉打开状态。

### 7.7 选择投射与回调重入

将选择或源变更投射到候选列表时，Select 暂停列表向宿主回写。用户选中或关闭标签时，按选项实例核对变化并保留原选择顺序。有效变化只向 Form 通知一次。回调中再次修改选择时，用选择的修订号识别最新值，并将它投射到当前列表。

## 8. 资源、性能与 AOT 边界

Select 不依赖运行时反射发现模板结构。模板协作通过固定 template part、显式类型、属性绑定和事件完成。

资源和生命周期边界：

- `SubscriptionsOnOpen` 只在 popup 打开期间持有可见性订阅，popup 关闭时清空。
- `_deactivationSubscription` 在 attach 时创建，detach 时释放。
- `_candidateList` 的事件订阅和 `ItemsSource` 必须在 `ClearPopupContent()` 中释放。
- active candidate 在 popup 关闭、popup 内容释放、detach、过滤上下文变化和候选失效时清除；容器回收只清理本地投影。
- `SelectHandle` 订阅 `FormFeedback.ValidateStatus` 时必须在 feedback 变化和 logical detach 时释放，并在 logical attach 时按当前 feedback 状态重新建立。
- 每个异步打开请求持有独立的取消令牌。调用加载器前触发 `OptionsLoading`，检查取消决定和请求身份。控件等待可取消的任务；换源、关闭、重套模板或卸载后立即结束等待。回到 UI 线程提交时，在写入数据和发送通知后都再次核对当前请求，防止用户回调中的新状态被覆盖。

AOT 边界：

- `SelectToken` 通过 token generator 显式注册，生成 `SelectTokenKey` 和 `SelectTokenResourceExtension`。
- API 与 Token 契约由控件文档、源码 public surface、Token 类型或生成数据维护。
- `OptionTemplate`、AddOn 模板和 EmptyIndicator 模板是 XAML 模板入口，不依赖运行时成员扫描。

候选交互热路径边界：

- 同一候选项内的 PointerMoved 使用 source index 比较后 O(1) 返回。
- 候选迁移只更新旧、新两个已准备容器；不得逐项写入全部 `ItemCount`。
- 鼠标路径不滚动，键盘路径每次候选变化最多执行一次滚动。
- 事件源解析和状态投影不创建长期订阅、每项 handler、timer 或运行时动态发现。

## 9. 维护不变量

内部重构必须保持以下不变量：

- `AbstractSelect` 继续持有输入壳体、弹层、Form、CompactSpace 和 Motion 的基础契约。
- `Select` 继续持有选择、过滤、用户选项源、Tags 运行时动态选项、有效候选选项和异步加载状态。
- `OptionsSource` 写入不能破坏 `Options` 的内容集合语义。
- Tags 运行时动态选项不能写入用户 `OptionsSource`，也不能写入 XAML 内容子项 `Options`。
- 候选列表必须绑定到有效候选选项源，不能直接绑定到只读用户选项源。
- `SelectCandidateList` 必须是 active candidate 的唯一 owner；鼠标和键盘不能分别维护候选状态。
- `ActiveIndex`、`ActiveItem` 和已准备容器的 `IsActiveCandidate` 必须指向同一候选。
- `:pointerover` 只能产生鼠标候选迁移请求，不能独立决定 Select 候选背景或 `Enter` 提交目标。
- active candidate 迁移不能提前修改 public selection，selected 视觉必须继续覆盖候选 active 视觉。
- 打开或关闭被取消时，恢复的请求值与弹层当前状态一致，不触发反向事件。模板接入、首次展开和回调内关闭都按此规则处理。
- `Tags` 动态选项只在 `Tags` 模式创建和清理，生命周期由 Select 内部运行时动态选项集合拥有。
- 单选过滤输入在弹层关闭时显示已选项文本，弹层打开且可过滤时清空为搜索输入。
- 多选搜索输入关闭弹层时只读并清空。
- 弹层取消事件必须能阻止打开或关闭。
- 重新套用模板和 detach 不能保留旧候选列表、旧 popup child、旧 template part 绑定或旧 TopLevel 订阅。
- Semantic Part marker 的维护边界：`SelectTheme.axaml` 承载触发区静态 marker（`semantic-scope-input`、`semantic-prefix`、`semantic-suffix`、`semantic-scope-handle`、`semantic-content`、`semantic-placeholder`、`semantic-input`、`semantic-scope-tags`、`semantic-popup-root`）；共享 `SelectHandleTheme.axaml` 承载清除按钮的 `semantic-clear` marker（`clear` Part 声明 `CrossNestedOwners=true`，生成器沿 SelectHandle 主题链校验）；共享 `TagTheme.axaml` 承载 `itemContent` / `itemRemove` marker；`SelectResultOptionsBoxTheme.axaml` 的两个标签面板承载 `semantic-scope-tag-panel` 路由锚点。运行时注入点：`SelectResultOptionsBox` 创建标签时追加 `SelectSemanticParts.ItemClass`；`Select.EnsurePopupContent` 创建候选列表时追加 `SelectSemanticParts.PopupListClass` 并显式 `SetTemplatedParent(this)`；`SelectCandidateList.CreateContainerForItemOverride()` 向容器追加 `SelectSemanticParts.PopupListItemClass`。marker 随容器实例创建一次，prepare/clear/recycle 路径不得增删。
- `SelectToken` 不承载选项数据、过滤值、loading、选择集合、popup 打开状态或 Form 状态。

### 弹层动效接入约束

AbstractSelect 上的公开配置由 Select 实例拥有，主题为其提供 Select Slide 默认并单向传入 PART_Popup；Popup 负责实际几何和播放。选择/搜索、候选列表限高、虚拟化与滚动职责不迁入动效配置。

固定模板关系优先用声明式绑定；运行时可替换目标的绑定随会话退役，配置对象与静态默认工厂不捕获控件。
具体数据流、坐标转换、默认准备与释放边界遵守[共享弹层接入契约](../../../../architecture/systems/motion/popup-motion.md)；模板更换后旧 Popup/Surface 必须可回收，本文不另设方向算法或播放状态机。

## 10. 测试与验证

验证范围：

- `SelectShowCasePageTests` 和 snapshot，覆盖 Gallery 示例和源码片段。
- 单选、多选、Tags 三种模式的选择、清除、默认值和过滤行为。
- 键盘候选后移动鼠标、鼠标候选后按方向键以及鼠标候选后按 `Enter` 的统一 active candidate 行为。
- 鼠标停留在旧项时，键盘候选必须成为唯一候选视觉；selected 项继续保持已确认选择视觉。
- group、disabled、hidden、`MaxCount` 不可新增选择项和虚拟化回收不能产生无效或残留 active candidate。
- `OptionsSource` 替换后的选择保留。
- `Mode=Tags`、`OptionsSource` 和无匹配过滤输入组合下，运行时动态 tag 创建、提交和删除不能修改用户选项源，也不能触发 ItemsSource 只读异常。
- `OptionsLoader` 成功、超时、取消和错误通知。
- `MaxCount`、`IsHideSelectedOptions`、`MaxTagCount`、`IsResponsiveTagMode`。
- `Large/Middle/Small/Custom` 尺寸下单选输入、多选 tag、handle 和 popup 对齐。
- native validation error、Form 扩展状态、feedback 图标、CompactSpace 边框折叠和 popup open/close 事件取消。
- 临时验收覆盖 descriptor 十三个 Part 契约、模板静态 marker 清单、默认主题不消费 semantic selector、生成 Style 命中触发区目标、标签部件样式命中、前缀部件内联呈现、popup 部件 marker 暴露。
- 文档改动至少运行 `git diff --check` 并检查相对链接存在。

组件默认由主题按样式实例创建独立定义，并直接设置 OpenMotion/CloseMotion；实际 Popup 在播放前消费值类型几何，
不向配置 owner 回传默认定义，不以条件默认值压过应用普通 Style。定义及创建模板不反向持有控件，释放约束见共享弹层契约。

## 批量输入提交

只有当前模板持有的搜索框才参与解析。选项内自定义编辑器冒泡的文字变化不改变筛选和选择。输入框在组词结束后才解析。配置跨行分隔符或解析器时，在单行输入框截断换行前读取剪贴板，并复核当前文本、焦点、选区和粘贴版本。普通输入继续使用原筛选流程。多项匹配从当前查询或有效选项与已有选择中查找，批量追加运行时标签，复用选中集合的同步、表单通知和清理。

自定义比较器按引用去重后顺序匹配候选。当前批次新增的每个标签只加入一次，以便后续文本按同一规则去重。默认精确匹配使用字典。

## 虚拟化与焦点

容器准备或索引更改时更新 `OptionPosition` 和 `OptionCount`，回收时把两者重置为 `-1`。分组或隐藏已选项时，缓存组头和已隐藏行的索引，按当前视图二分计算可访问选项的位置。视图和隐藏状态变化时刷新已生成的容器。主题从 `Header` 及容器的这两个属性读取自动化信息。清除手柄响应宿主的键盘焦点，清除前记住返回焦点的方式。
