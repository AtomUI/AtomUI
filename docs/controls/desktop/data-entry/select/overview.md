# Select 桌面版架构设计

本文档定义 `AtomUI.Desktop.Controls.Select` 的最新设计定位、公共契约、状态模型、视觉主题关系和兼容边界。共享输入分层见 [输入控件共享架构设计](../input-control-architecture-design.md)，通用控件研发约束见 [控件研发标准](../../../../engineering/development/control-development-guidelines.md)，内部实现原理见 [Select 桌面版实现原理](implementation.md)，鼠标与键盘的统一候选状态见 [Select 候选交互设计](candidate-interaction-design.md)，Select Token 的专项设计见 [Select Token 设计](token.md)，设计和契约变化记录见 [Select Changelog](changelog.md)。

该控件的 Popup 钉住打开属于共享弹层契约，详见 [Popup 钉住打开设计](../../other/popup/popup-pinned-open-design.md)。公开属性 `AbstractSelect.IsPopupPinnedOpen` 通过模板绑定传给 `PART_Popup`。设为 true 时保持展开，设为 false 时解除关闭拦截。控件卸载、锚点失效、TopLevel 改变和模板重建仍按共享生命周期规则清理。

Select 公开 13 个 Semantic Part（`root`、`prefix`、`content`、`placeholder`、`input`、`suffix`、`clear`、`item`、`itemContent`、`itemRemove`、`popup.root`、`popup.list`、`popup.listItem`），与 Ant Design Select 的 Semantic Part 语义对齐；完整 Part 表、Selector 用法与定制边界见 [Select Semantic Part 契约](semantic-part.md)。

## 1. 控件定位

| 项 | 值 |
| --- | --- |
| NuGet 包 | `AtomUI.Desktop.Controls` |
| .NET 命名空间 | `AtomUI.Desktop.Controls` |
| AXAML 命名空间 | `https://atomui.net` |
| Gallery 页面 | `controlgallery/AtomUIGallery/ShowCases/DataEntry/Select` |
| 控件状态 | Stable |

Select 是 AtomUI 桌面数据录入体系中的选项选择控件，用于在受控选项集合中完成单选、多选和标签化选择。它由输入壳体、已选结果区域、过滤输入、候选弹层、候选列表、异步加载和 Form / CompactSpace 集成组成，面向表单、筛选器、配置项和可搜索选项输入场景。

Select 的职责是选择一个或多个 `ISelectOption`，或在 `Tags` 模式下基于用户输入临时创建动态选项。它不负责远程服务协议、权限过滤、业务对象持久化、复杂树形选择、级联选择或富文本标签编辑；这些能力应由业务层或 TreeSelect / Cascader 等专用控件承担。

`IsDropDownOpen` 默认 false，按双向模式绑定。视图模型可以在模板准备前请求初次展开。
程序、键盘或鼠标触发的开关会同步绑定源。取消 `DropDownOpening` 或 `DropDownClosing` 后，
控件和绑定源恢复原状态。在弹层外点击也会回写关闭状态。

## 2. 设计语言

Select 的设计语言来自输入框、已选结果和候选弹层的组合。

| 维度 | 含义 | 典型表达 |
| --- | --- | --- |
| 选择模式 | 控件选择单个选项、多个选项或允许用户创建标签。 | `Mode=Single/Multiple/Tags`。 |
| 选项数据 | 候选项可来自本地集合、内容子项或异步 loader。 | `OptionsSource`、`Options`、`OptionsLoader`。 |
| 选择结果 | 单选结果显示为文本，多选和 Tags 显示为可关闭标签。 | `SelectedOption`、`SelectedOptions`、`MaxTagCount`。 |
| 搜索过滤 | 输入搜索文本后过滤候选项。 | `IsSearchEnabled`、`FilterValue`、`Filter`、`FilterValueSelector`。 |
| 输入表面 | 控件边框、背景、尺寸、状态和附加内容。 | `StyleVariant`、`Status`、`SizeType`、Addon。 |
| 弹层语义 | 候选列表按 placement 打开，并可匹配控件宽度。 | `IsDropDownOpen`、`Placement`、`IsPopupMatchSelectWidth`。 |
| 异步加载 | 打开控件时按上下文加载候选数据。 | `OptionsLoader`、`OptionsAsyncLoadContext`、`IsLoading`。 |

`SizeType=Custom` 使用基础字号和当前选择模式的默认内边距。设置 `Height` 或 `MaxHeight` 后，主题按可用高度收缩默认上下内边距。实例或样式指定的 `Padding`（包括零值）直接传给输入外框。

## 3. API 与契约模型

Select 的公共 API 分布在 `AbstractSelect` 和 `Select` 两层。`AbstractSelect` 提供输入壳体、弹层、清除、状态、尺寸、Addon、Form 和 CompactSpace 契约；`Select` 提供选项、选择、过滤、分组、异步加载和模式契约。

选项与选择 API：

| API | 类型 | 语义 |
| --- | --- | --- |
| `Mode` | `SelectMode` | 选择模式，默认 `Single`。 |
| `OptionsSource` | `IEnumerable<ISelectOption>?` | 外部候选项集合。Select 只读取该集合，不把 Tags 运行时动态选项写回该集合。 |
| `Options` | `ItemCollection` | XAML 内容子项入口。它表达用户声明的静态候选项，不承载 Tags 模式运行时动态选项。 |
| `OptionTemplate` | `IDataTemplate?` | 候选项显示模板，默认显示 `ISelectOption.Header`。 |
| `SelectedOption` | `ISelectOption?` | 单选模式当前选项，默认 `TwoWay` 绑定并启用 Avalonia data validation。 |
| `SelectedOptions` | `IList<ISelectOption>?` | 多选和 Tags 模式当前选项集合，默认 `TwoWay` 绑定并启用 Avalonia data validation。 |
| `DefaultValues` | `IList<object>?` | 加载后按值匹配默认选中项。 |
| `DefaultValueCompareFn` | `Func<object, ISelectOption, bool>?` | 默认值匹配自定义比较函数。 |
| `SelectionChanged` | event | `SelectedOption` 或 `SelectedOptions` 改变时触发。 |

过滤与列表 API：

| API | 类型 | 语义 |
| --- | --- | --- |
| `IsSearchEnabled` | `bool` | 是否启用搜索过滤。`Tags` 模式始终形成有效过滤能力。 |
| `FilterValue` | `object?` | 当前过滤输入值。 |
| `Filter` | `IValueFilter?` | 默认按标题匹配子串，忽略大小写。显式设置为 `null` 可关闭本地过滤。 |
| `FilterValueSelector` | `DefaultFilterValueSelector?` | 从候选项中提取过滤文本。默认使用 `HeaderFilterPropertySelector`。 |
| `IsGroupEnabled` | `bool` | 是否启用候选项分组。 |
| `GroupPropertySelector` | `DefaultFilterValueSelector?` | 分组值 selector。 |
| `IsDefaultActiveFirstOption` | `bool` | 默认关闭。启用后，展开或过滤时高亮首个可用项，确认后才提交。 |
| `IsSearchClearedOnSelect` | `bool` | 默认开启。多选和 Tags 下用户选中一项后清空查询。设为 false 可连续选择匹配项。 |
| `OptionFontSize` | `double` | 候选行与已选标签字号，默认取同名 Token。 |
| `EmptyIndicatorPadding` | `Thickness` | 空内容内边距，未覆盖时由列表尺寸主题提供。 |
| `IsHideSelectedOptions` | `bool` | 多选候选列表中隐藏已选项。 |
| `IsAutoScrollToSelectedOptions` | `bool` | 候选列表打开或选择同步时滚动到已选项。 |
| `DisplayPageSize` | `int` | 候选弹层可视行数，用于计算最大高度，默认 `10`。 |
| `MaxCount` | `int` | 多选最大可选数量，默认 `int.MaxValue`。 |

选择绑定语义：

- `SelectedOption` 是 `Mode=Single` 的唯一选择状态入口；用户选择、清除、Form 写值和 ViewModel 写值都通过该属性同步。
- `SelectedOptions` 是 `Mode=Multiple/Tags` 的唯一选择状态入口；用户选择变化会回写绑定源，绑定源替换集合或对 `INotifyCollectionChanged` 集合执行 `Add` / `Remove` / `Reset` 时，Select 会同步标签、候选列表和计数状态。
- `OptionsSource` 始终只是候选项来源。即使 `SelectedOptions` 绑定到可变集合，Tags 模式运行时动态选项也只进入选择集合和内部有效候选集合，不写回 `OptionsSource`。

弹层与异步 API：

| API | 类型 | 语义 |
| --- | --- | --- |
| `IsDropDownOpen` | `bool` | 候选弹层打开状态。 |
| `Placement` | `SelectPopupPlacement` | 候选弹层展开位置。省略此属性时沿阅读起始边向下展开，属性默认值为 `BottomEdgeAlignedLeft`。显式位置的 Left 和 Right 指物理边。 |
| `IsPopupMatchSelectWidth` | `bool` | 弹层最小宽度是否匹配 Select 宽度，默认 `true`。 |
| `PopupHostMode` | `PopupHostMode` | 默认 `Overlay`。设为 `Native` 请求原生弹窗，平台不支持时使用覆盖层。 |
| `OptionsLoader` | `ISelectOptionsAsyncLoader?` | 每个上下文首次打开时加载完整集合。 |
| `OptionsProvider` | `SelectOptionsProvider?` | 按本次查询返回候选项。 |
| `QueryDelay` | `TimeSpan` | 外部查询的等待间隔，默认零。 |
| `Populating` | event | 可用 `SetOptions` 同步或异步提供结果。 |
| `Populated` | event | 成功后的候选快照 `Options` 为只读列表。 |
| `OptionsAsyncLoadContext` | `object?` | 传给异步 loader 的上下文。 |
| `QueryTimeout` | `TimeSpan` | 异步加载超时时间，默认 `10` 秒。 |
| `IsLoading` | `bool` | 异步加载或 loading 状态，只读公开。 |
| `OptionsLoading` / `OptionsLoaded` | event | 调用加载器前触发可取消的开始事件。仅当前请求报告完成，开始时取消不触发完成事件。 |
| `DropDownOpening` / `DropDownClosing` | event | 弹层打开/关闭前通知，可取消。 |
| `DropDownOpened` / `DropDownClosed` | event | 弹层打开/关闭后通知。 |

输入表面 API：

| API | 类型 | 语义 |
| --- | --- | --- |
| `SizeType` | `CustomizableSizeType` | 输入尺寸密度，支持 `Large/Middle/Small/Custom`。 |
| `StyleVariant` | `InputControlStyleVariant` | 输入表面样式。 |
| `Status` | `InputControlStatus` | 显式输入反馈状态；最终视觉由 `InputControlFrame.EffectiveStatus` 计算，native validation error 以 `DataValidationErrors` 为唯一真源。 |
| `PlaceholderText` / `PlaceholderForeground` | `string?` / `IBrush?` | 空选择时的占位文本和颜色。 |
| `IsClearButtonEnabled` / `ClearIcon` | `bool` / `PathIcon?` | 清除入口和图标。 |
| `SuffixIcon` / `SuffixLoadingIcon` | `PathIcon?` | 普通展开指示和 loading 指示。 |
| `LeftAddOn` / `RightAddOn` | `object?` | 外部左右 AddOn。 |
| `InnerLeftContent` / `InnerRightContent` | `object?` | 内部左右内容。 |
| `IsMotionEnabled` | `bool` | 输入壳体、handle、候选列表和 popup 动效开关。 |
| `IsShowOverflowTip` | `bool` | 选中结果文本或多选 tag 视觉溢出时是否显示完整内容 tooltip，默认 `true`。 |
| `OverflowTipDelay` | `int` | 溢出 tooltip 打开前的延迟时间，单位毫秒，默认 `1200`。 |
| `OverflowTipPlacement` | `PlacementMode` | 溢出 tooltip 相对选中结果文本或多选 tag 的位置，默认 `TopEdgeAlignedLeft`。 |

多选标签 API：

| API | 类型 | 语义 |
| --- | --- | --- |
| `MaxTagCount` | `int?` | 最大直接展示标签数量。 |
| `IsResponsiveTagMode` | `bool` | 使用响应式标签布局。 |
| `MaxTagPlaceholder` | `string?` | 固定上限和响应式折叠共用的提示文字，默认为 `null`，显示隐藏数量。 |
| `IsShowMaxCountIndicator` | `bool` | 是否展示最大数量指示。 |

候选项契约：

| 类型 | 语义 |
| --- | --- |
| `ISelectOption.Header` | 候选项显示内容。 |
| `ListItemData.Content` | 候选项值和默认值匹配的主要输入。 |
| `ListItemData.ItemKey` | 候选项稳定标识，优先用于选项替换后的选择映射。 |
| `ListItemData.IsEnabled` | 候选项启用状态。 |
| `ISelectOption.IsDynamicAdded` | Tags 模式下用户输入生成的运行时动态选项标记。 |

稳定 template part：

| Template Part | 类型 | 职责 |
| --- | --- | --- |
| `PART_InputControlFrame` | `SelectAddOnDecoratedBox` | `InputControlFrame` / AddOnDecoratedBox 组合、Addon、EffectiveStatus、CompactSpace 和 hover/pressed 状态承载；选择专用节点只扩展内容布局。 |
| `PART_SingleFilterInput` | `SelectFilterTextBox` | 单选模式结果显示和搜索输入。 |
| `SelectedOptionsBox` | `SelectResultOptionsBox` | 多选和 Tags 模式已选标签与搜索输入。 |
| `PART_SelectMaxCountIndicator` | `SelectMaxCountIndicator` | 最大选择数量提示。 |
| `PART_ContentRightAddOnPresenter` | `ContentPresenter` | 用户内部右侧内容承载。 |
| `PART_SelectHandle` | `SelectHandle` | 展开、loading、清除和 Form feedback 图标入口。 |
| `PART_Popup` | `Popup` | 候选弹层宿主。 |
| `PopupFrame` | `Border` | 由模板创建的候选弹层外壳。 |
| `PART_CandidateList` | `SelectCandidateList` | 懒创建的候选项列表、键盘导航和提交/取消。 |

Select 的稳定伪类包括 `:dropdownopen`；输入表面通过 `InputControlFrame` 统一表达 `StyleVariant`、`EffectiveStatus`、`:pressed`、`:disabled` 和 CompactSpace，选择专用伪类只表达 popup、候选和结果状态。

### 打开与关闭动效配置

AbstractSelect 声明 OpenMotion/CloseMotion，Select、Cascader、TreeSelect 继承同一配置契约。

配置类型均为 `AbstractMotion?`，通过 AddOwner 复用 Popup 的现有属性注册，不启用逻辑树自动继承。未配置时采用本组件主题默认；显式 `null` 禁用对应方向，ClearValue 恢复主题默认，Style/绑定/本地值遵循正常优先级。

配置归属、继承边界与内存门禁见[共享弹层契约](../../../../architecture/systems/motion/popup-motion.md)；设计与源码/Gallery 的符合程度由[验证状态](../../../../architecture/systems/motion/verification.md#弹层组件动效接入状态)单独维护。

## 4. 行为与状态模型

Select 的核心状态流：

```text
OptionsSource / Options / OptionsLoader
      ↓
用户选项源
      ↓
Effective options = 用户选项源 + Tags 运行时动态选项
      ↓
SelectCandidateList
      ↓
SelectedOption / SelectedOptions
      ↓
SingleFilterInput / SelectedOptionsBox
      ↓
Form value + SelectionChanged
```

选择模式语义：

- `Single` 使用 `SelectedOption` 作为唯一表单值，内部单行过滤输入负责展示当前 `Header`。
- `Multiple` 使用 `SelectedOptions` 作为表单值，已选项以 `SelectTag` 展示。
- `Tags` 以 `Multiple` 为基础，始终启用有效过滤，并在过滤结果为空且输入非空时创建 `IsDynamicAdded=true` 的运行时动态选项。

`IsDropDownOpen` 统一接收程序、鼠标和键盘的开关请求。模板尚未应用时，首次展开等到弹层就绪才触发 `DropDownOpening`。
处理器取消打开或关闭时，控件恢复原状态。外点关闭由实际弹层回写，祖先隐藏和窗口失活也会请求关闭。

当前模式的选择发生变化时才通知 Form 和 `SelectionChanged`。外部集合更新保留输入焦点和搜索文本。离开 Tags 模式会移除临时创建的标签。

键盘行为：

- 先处理下拉开关快捷键。弹层展开时，将普通方向键、确认键和取消键交给候选列表。
- `Enter` 在单选模式提交活动候选，在多选模式切换其选中状态。没有可用的活动候选时，Enter 保留原值和弹层。
- `Escape` 取消候选并关闭弹层。
- `F4` 或 `Alt+Up/Down` 切换弹层。
- 弹层关闭时，`Up/Down`、`Enter`、`Space` 可打开弹层。
- 多选和 Tags 模式下，过滤输入为空时 `Backspace/Delete` 删除最后一个已选项。

候选交互：

- `SelectCandidateList` 维护唯一 active candidate，鼠标移动和键盘导航必须更新同一个候选状态。
- 鼠标在可用候选项上实际移动时，该项成为 active candidate；鼠标路径不滚动候选列表，也不提交公共选择。
- `Up/Down` 在当前有效候选视图中移动 active candidate，并可以把键盘候选滚动到可见区域。
- `Enter` 只提交或切换当前 active candidate，候选视觉目标和提交目标必须一致。
- active candidate 与已确认选择相互独立；已选项继续保持 selected 视觉和公共选择语义。
- `:pointerover` 只表达指针命中事实，不能与 `IsActiveCandidate` 分别绘制两个候选高亮。

完整状态、Theme、虚拟化、性能和验证边界见 [Select 候选交互设计](candidate-interaction-design.md)。

清除行为通过 `SelectHandle.ClearRequestedEvent` 冒泡到 Select，并调用 `ClearValue()` 清空 `SelectedOption` 和 `SelectedOptions`。

## 5. 视觉与主题模型

Select 的默认视觉由 Select 专属主题、`InputControlFrame` / AddOnDecoratedBox、ListView 和 PopupHost 协作完成。

| 主题或资源 | 职责 |
| --- | --- |
| `SelectTheme.axaml` | 根模板、输入壳体、单选输入、多选结果区域、handle、popup 和基础 selector。 |
| `InputControlFrameTheme.axaml` | 输入框 variant、effective status、hover、pressed、disabled、CompactSpace 和 motion。 |
| `SelectAddOnDecoratedBoxTheme.axaml` | dropdown open、多选 padding、handle 和选择结果布局；不重复实现 frame 状态 selector。 |
| `SelectResultOptionsBoxTheme.axaml` | 多选标签布局、响应式标签布局和搜索输入承载。 |
| `SelectCandidateListTheme.axaml` | 候选列表基础 ListView 主题和默认候选模板。 |
| `SelectCandidateListItemTheme.axaml` | 候选项 active、selected、disabled 和隐藏已选项视觉；active 只由统一候选状态驱动。 |
| `SelectTagTheme.axaml` | 多选标签高度、背景、关闭按钮和禁用态。 |
| `SelectHandleTheme.axaml` | 展开、loading、清除、过滤指示和 Form feedback 图标。 |
| `PopupHostToken` | popup 阴影、圆角和 anchor margin。 |
| `SelectToken` | 多选标签、候选项、popup padding 和输入 padding。 |

选中结果的完整内容提示复用 `OverflowTip` attached behavior。模板只在单选文本和多选 tag 上声明 `IsShowOverflowTip` / `OverflowTipDelay` / `OverflowTipPlacement`，实际 tooltip 只在文本视觉宽度不足时写入 `ToolTip.Tip`，且不会覆盖用户手动设置的 tooltip。

模板应用后，`PART_Popup` 已包含空的 `PopupFrame`。首次实际打开时创建 `PART_CandidateList` 并放入框内。普通关闭后复用该列表，重套模板或卸载时释放列表及其绑定。

### 弹层动效契约

Select 的候选弹层采用 Slide、MotionDurationMid；实际下方为 SlideUp，上方为 SlideDown。该规格同时适用于 Single、Multiple 和 Tags，不改变过滤、标签和候选交互模型。

共享方向/原点、覆盖优先级与宿主规则见[弹层组件动效架构](../../../../architecture/systems/motion/popup-motion.md)，轨迹与时长由[组件规格矩阵](../../../../architecture/systems/motion/built-in-motion.md#弹层组件选择)统一定义。

## 6. 控件家族或集成关系

Select 属于 Data Entry 选择控件家族，与 LineEdit、NumericUpDown、DatePicker、TimePicker、TreeSelect 等共享输入尺寸、variant、status、Addon、Form 和 CompactSpace 语义。

集成关系：

- `AbstractSelect`：Select 家族选择、弹层、Form、CompactSpace、Motion 和业务状态契约，并把输入状态投射到 shared frame。
- `SelectCandidateList`：基于 `ListView` 的候选列表，负责过滤、分组、虚拟化、候选导航和提交取消。
- `SelectResultOptionsBox`：多选和 Tags 已选结果展示。
- `SelectHandle`：右侧操作入口，负责展开指示、loading、清除和 Form feedback。
- `ISelectOptionsAsyncLoader`：异步候选加载边界。
- `IFormItemAware` / `IFormItemFeedbackAware`：将选择值、Form 扩展状态和 feedback 接入 Form；error 由 `DataValidationErrors` 投射到 `InputControlFrame`。
- `ICustomizableSizeTypeAware`：接入支持 `Custom` 的输入尺寸模型。

## 7. 兼容性不变量

维护 Select 时必须保持以下不变量：

- `Mode=Single` 使用 `SelectedOption`，`Mode=Multiple/Tags` 使用 `SelectedOptions`。
- `SelectedOption` 与 `SelectedOptions` 必须保持默认 `TwoWay` 绑定；`SelectedOptions` 绑定到 `INotifyCollectionChanged` 集合时，集合原地变化也必须刷新内部选择投影。
- `SelectionChanged` 必须在选择属性变化时继续触发，并包含模式、旧值和新值。
- `OptionsSource`、`Options` 和异步加载结果表达用户选项源；Tags 模式运行时动态选项不得写入这些用户选项源。
- 候选列表必须使用用户选项源和 Tags 运行时动态选项合成后的有效选项源。
- `OptionsSource` 变化优先按 `ItemKey` 映射已有选择，空文本也属于有效键。仅当双方均无键时回退到 `Content` 文本匹配；已选 Tags 动态选项在没有正式选项可映射时必须保留。
- `DefaultValues` 只在当前选择为空时应用。
- `Tags` 模式必须保持有效过滤能力，并只在该模式下创建动态选项。
- `MaxCount` 达到上限时，未选候选项不可继续选择，已选候选项仍可取消。
- `IsHideSelectedOptions` 不能隐藏分组标题导致空状态判断错误。
- 鼠标和键盘必须共享唯一 active candidate，任意时刻最多显示一个未确认候选高亮。
- `:pointerover` 不能独立成为 Select 候选视觉或提交状态 owner。
- active candidate 变化不能提前修改 `SelectedOption` 或 `SelectedOptions`，`Enter` 必须提交当前视觉候选。
- 弹层打开、关闭事件的取消语义不能被绕过。
- 窗口失活、控件不可见或祖先不可见时必须关闭弹层。
- 重新套用模板或 detach 时必须释放旧 popup 内容、候选列表事件订阅、opened 期间订阅和 TopLevel deactivation 订阅。
- `SizeType=Custom` 必须继续以 `Middle` 作为未显式覆盖时的默认视觉基线。
- Template part、Token 名称、伪类和主题 selector 不得在未授权情况下重命名或删除。

如果实现某项能力时无法保持这些不变量，应先停止实现，说明原因、影响范围、替代方案和迁移方式，并获得授权。

## 8. 专项模型

### 8.1 选择模式模型

`SelectMode` 定义三种模式：

- `Single`：候选列表为单选，提交后关闭弹层，结果显示在 `PART_SingleFilterInput`。
- `Multiple`：候选列表为多选，结果显示为 `SelectTag` 集合，提交和关闭相互独立。
- `Tags`：多选基础上允许把过滤输入创建为运行时动态选项。动态选项属于 Select 内部状态，不属于用户 `Options` / `OptionsSource`。

### 8.2 过滤与 Tags 动态选项模型

`FilterValue` 来自单选过滤输入或多选结果区域内的搜索输入。`Tags` 模式在候选总数为 0 且过滤文本非空时创建运行时动态选项，该选项的 `Header` 和 `Content` 都等于输入文本，并标记为 `IsDynamicAdded=true`。

Select 必须保持三层选项模型：

```text
用户选项源 = Options / OptionsSource / OptionsLoader result
运行时动态选项 = Tags 模式由输入创建的 IsDynamicAdded 选项
有效候选选项 = 用户选项源 + 运行时动态选项
```

候选列表只消费有效候选选项。动态选项的创建、选择、删除和清理只能影响运行时动态选项集合及有效候选选项，不能修改用户传入的 `OptionsSource` 或 XAML 内容子项 `Options`。当新的用户选项源中出现与已选动态选项相同 identity 的正式选项时，Select 可以把选择映射到正式选项，并清理对应动态选项，避免候选项重复。

### 8.3 按输入查询

`IsSearchEnabled` 控制输入，`FilterValue` 默认双向绑定。本地完整集合由 `OptionsSource` 或内联 `Options` 提供。
默认按标题忽略大小写匹配子串。通过 `FilterValueSelector` 选择比较值，设 `Filter = null` 可禁用本地筛选。

1. 配置 `OptionsProvider` 后，控件以当前过滤值和取消令牌调用委托。
2. 否则触发 `Populating`。在处理器返回前调用一次 `e.SetOptions(options)` 或 `e.SetOptions(task)` 即可接管本次查询。
3. 没有提供结果时，控件筛选本地集合。显式空结果保持为空。外部结果保留原序，直接供列表显示。

```xml
<atom:Select Mode="Multiple" IsSearchEnabled="True"
             FilterValue="{Binding Query}" OptionsProvider="{Binding FindPeople}"
             QueryDelay="0:0:0.2" QueryTimeout="0:0:5" />
```

```csharp
public SelectOptionsProvider FindPeople => async (filter, token) =>
    await people.SearchAsync(filter?.ToString() ?? string.Empty, token);

// Event-based alternative for a service returning Task<List<SelectOption>>.
private void HandlePopulating(object? sender, SelectPopulatingEventArgs e)
{
    e.SetOptions(people.SearchAsync(e.FilterValue?.ToString() ?? string.Empty, e.CancellationToken));
}
```

新查询、切换上下文、关闭或卸载都会取消先前请求。超时和异常通过 `OptionsLoaded.Result` 报告，
过期结果不触发完成事件。当前查询成功后触发 `Populated`。外部结果不会替换完整集合或清除上次查询的选择，
服务每次创建新对象时应提供稳定的 `ItemKey`。直接替换 `OptionsSource` 仍遵循换源规则。

多选和 Tags 模式下，只有用户新增选择才按 `IsSearchClearedOnSelect` 清空搜索词。取消选择和程序回填保留搜索词。
Tags 在本次查询成功且没有匹配项时提供新标签。打开时 `IsAutoScrollToSelectedOptions` 默认关闭，
开启后按当前视图的选择锚点定位。

### 8.4 首次加载完整集合


鼠标、键盘和程序设置 `IsDropDownOpen=true` 都请求打开同一个下拉框。配置 loader 后，首次请求加载期间弹层保持关闭，重复请求共用这次加载。调用加载器前，`OptionsLoading` 的处理器可以设置 `Cancel=true` 结束本次请求，下次打开可重新加载。成功数据先写入 `OptionsSource`，再触发 `OptionsLoaded`。成功的空结果也会缓存。允许搜索、使用 Tags 或订阅 `Populating` 时，空集合仍然可以展开输入。其他情况下只有数据非空才会打开。当前请求失败或超时时保留原数据，报告一次结果，下次打开可以重试。

替换选项源、loader 或加载上下文会使成功缓存失效。加载中发生这些替换、请求关闭、重套模板或卸载时，Select 取消当前请求，忽略迟到的结果。

### 8.5 Custom SizeType 模型

`SelectAddOnDecoratedBox` 使用宿主的有效内边距。`SelectFilterTextBox` 继承宿主字号，多选和 Tags 模式下的 `SelectTag` 按内容区域限制高度。清除显式内边距后，主题根据选择模式和选中状态重新计算默认值。

## 9. 文档导航与验证策略

关联文档：

- [Select 桌面版实现原理](implementation.md)
- [Select 候选交互设计](candidate-interaction-design.md)
- [Select Semantic Part 契约](semantic-part.md)
- [Select Token 设计](token.md)
- [Select Changelog](changelog.md)

验证策略：

| 层次 | 验证内容 |
| --- | --- |
| Public API | `Mode`、选项源、选择值、过滤、异步加载、弹层事件、Form 和 CompactSpace 语义。 |
| 状态行为 | 单选、多选、Tags、清除、统一 active candidate、鼠标/键盘切换、最大选择数、隐藏已选项、默认值映射和动态选项清理。 |
| AXAML / Template | 稳定 template part、`:dropdownopen`、AddOnDecoratedBox selector、PopupFrame 和懒创建候选列表。 |
| Token | 多选标签、候选项、popup padding、输入 padding 和 `Custom` 尺寸默认分支。 |
| Gallery / Docs | Select API 摘要、Token 语义、ShowCase 示例和本目录文档链接。 |

## 批量输入

`Mode="Multiple"` 配合 `IsSearchEnabled="True"`，或使用 `Mode="Tags"`。`TokenSeparators` 取分隔字符组成的字符串，默认关闭。在 C# 中可设为 `",;\t\r\n"`。命中分隔符时整段输入一次提交，去除首尾空白、空项和重复项。`TokenParser` 优先于分隔符，接收未裁剪的原文，返回分项集合或 `null` 以继续普通筛选。带引号的 CSV 应由解析器处理。

默认按筛选字段精确匹配，设置 `DefaultValueCompareFn` 后按自定义规则匹配。Multiple 只选当前可用项，Tags 为缺失项创建标签。禁用、无匹配或超出 `MaxCount` 的文本通过 `TokensRejected` 一次返回。实际选择有变动时只发出一次 `SelectionChanged`。

## 键盘和选项语义

启用清除且已有选择时，键盘聚焦后可用 Tab 进入清除按钮。用空格清除并返回宿主。Select、TreeSelect 与 Cascader 共享此行为。Select 的选项向自动化层报告名称、从 1 开始的位置和当前视图总数。Esc 关闭下拉后焦点保留在选择器中。
