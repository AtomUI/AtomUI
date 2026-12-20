# Mentions 桌面版架构设计

本文档定义 `AtomUI.Desktop.Controls.Mentions` 的最新设计定位、公共契约、状态模型、视觉主题关系和兼容边界。共享输入分层见 [输入控件共享架构设计](../input-control-architecture-design.md)，通用控件研发约束见 [控件研发标准](../../../../engineering/development/control-development-guidelines.md)，候选列表统一交互见 [候选列表统一交互设计](../select/candidate-interaction-design.md)，内部实现原理见 [Mentions 桌面版实现原理](implementation.md)，Token 专项设计见 [Mentions Token 设计](token.md)，设计和契约变化记录见 [Mentions Changelog](changelog.md)。

`Mentions.IsPopupPinnedOpen` 通过模板绑定传给弹层。设为 `true` 时阻止普通关闭，设为 `false` 时解除拦截。卸载、锚点失效、切换 TopLevel 和模板重建遵循[弹层钉住契约](../../other/popup/popup-pinned-open-design.md)。

Mentions 公开 9 个 Semantic Part（`root`、`prefix`、`content`、`placeholder`、`input`、`clear`、`popup.root`、`popup.list`、`popup.listItem`），输入区部件复用 TextArea 的跨嵌套 owner 路由，弹层部件与 AutoComplete 同构；完整 Part 表、Selector 用法与定制边界见 [Mentions Semantic Part 契约](semantic-part.md)。

## 1. 控件定位

| 项 | 值 |
| --- | --- |
| NuGet 包 | `AtomUI.Desktop.Controls` |
| .NET 命名空间 | `AtomUI.Desktop.Controls` |
| AXAML 命名空间 | `https://atomui.net` |
| Gallery 页面 | `controlgallery/AtomUIGallery/ShowCases/DataEntry/Mentions` |
| 控件状态 | Stable |

Mentions 是 AtomUI 桌面数据录入体系中的提及输入控件，用于在多行文本输入中识别触发前缀，展示候选项弹层，并把用户选择的候选项插入到文本中。它以 `TextArea` / `AbstractTextInput` 为逻辑输入层，以 `InputControlFrame` 为输入表面，结合 `Popup`、`CandidateList`、同步/异步数据加载、过滤、Form 和 Token 体系，提供类似 `@user`、`#tag` 的文本提及体验。

Mentions 的职责是编辑单个字符串值，并在触发上下文中完成候选项选择和文本插入。它不负责远程服务协议、权限判断、富文本 token 渲染、结构化 mention 实体存储、消息发送或搜索结果管理。业务层需要保存结构化 mention 信息时，应在 `Value` 文本和业务数据之间建立自己的解析模型。

## 2. 设计语言

Mentions 的设计语言来自文本区域、触发符和候选弹层的组合。

| 维度 | 含义 | 典型表达 |
| --- | --- | --- |
| 文本语义 | 用户编辑包含 mention 标记的普通文本。 | `Value`、`DefaultValue`、`PlaceholderText`。 |
| 触发语义 | 输入触发符后进入候选选择上下文。 | `TriggerPrefix`、`CandidateTriggered`、查询词。 |
| 候选数据 | 候选项可来自本地集合或异步 loader。 | `OptionsSource`、`OptionsAsyncLoader`、`Populating`、`Populated`。 |
| 输入表面 | 输入框边框、背景和反馈状态。 | `StyleVariant`、`Status`、`SizeType`。 |
| 弹层位置 | 候选弹层相对触发位置向上或向下展开。 | `Placement=Top/Bottom`。 |
| 多行输入 | 输入区域可固定行数或自动高度。 | `PreferredLines`、`MinLines`、`MaxLines`、`IsAutoSize`。 |
| 加载状态 | 异步候选加载时弹层展示 loading。 | `IsLoading`、`QueryDelay`、`QueryTimeout`。 |

`Custom` 尺寸不是 Mentions 的第四套专属 Token。它沿用 TextArea 的 Custom size 规则：未显式设置时以 `Middle` 为视觉基线，用户可通过常规尺寸属性覆盖实际大小。

## 3. API 与契约模型

Mentions 的公共 API 由文本值、触发符、候选数据、过滤、弹层、输入表面和 Form 集成组成。属性不应被机械理解为独立功能；它们共同描述 mention 输入的状态机。

文本与输入 API：

| API | 类型 | 语义 |
| --- | --- | --- |
| `Value` | `string?` | 当前文本值，默认 `TwoWay` 绑定到内部 `MentionTextArea.Text`，并接入 Avalonia `DataValidationErrors`。 |
| `DefaultValue` | `string?` | 初始化时 `Value` 为空时写入的默认文本。 |
| `PlaceholderText` | `string?` | 空文本状态的占位提示。 |
| `IsReadOnly` | `bool` | 只读状态，内部文本区域不可编辑。 |
| `IsClearButtonEnabled` / `ClearIcon` | `bool` / `PathIcon?` | 清除按钮入口和图标。 |
| `IsAutoFocus` | `bool` | 控件加载后请求内部文本区域焦点。 |
| `IsAutoSize` | `bool` | 内部 TextArea 根据内容自动调整高度。 |
| `PreferredLines` / `MinLines` / `MaxLines` | `int` | 首选行数必须为正，默认 1。测量时受行数边界约束，自动模式保留首选值。 |

候选与触发 API：

| API | 类型 | 语义 |
| --- | --- | --- |
| `TriggerPrefix` | `IList<string>?` | mention 触发前缀。可同时设置单字符和多字符前缀。默认值为 `["@"]`。 |
| `Split` | `string?` | 插入候选项时使用的分隔字符串。空字符串或 null 使用一个空格。 |
| `OptionsSource` | `IEnumerable<IMentionOption>?` | 本地候选项集合。集合变更会同步到内部缓存和候选视图。 |
| `OptionsAsyncLoader` | `IMentionOptionsAsyncLoader?` | 异步候选加载器。存在时，触发候选弹层会优先使用异步加载。 |
| `OptionTemplate` | `IDataTemplate?` | 候选项显示模板。默认模板显示 `IMentionOption.Header`。 |
| `Filter` | `IValueFilter?` | 候选过滤器。为空时使用 contains 过滤。 |
| `FilterValueSelector` | `DefaultFilterValueSelector?` | 从候选项提取过滤文本的 selector。 |
| `MaxVisibleOptions` | `int` | 弹层可显示的候选项数量，必须大于零，用于计算最大高度。默认 `10`。 |

弹层与异步 API：

| API | 类型 | 语义 |
| --- | --- | --- |
| `Placement` | `MentionsPlacementMode` | 候选弹层相对触发位置的展开方向，默认 `Bottom`。 |
| `IsDropDownOpen` | `bool` | 候选弹层打开状态。 |
| `PopupHostMode` | `PopupHostMode` | 默认 `Overlay`。设为 `Native` 请求原生弹窗，平台不支持时使用覆盖层。 |
| `QueryDelay` | `TimeSpan` | 本地与远程共用的防抖时间，默认零。连续输入重新计时，范围为 0 到 4294967294 毫秒。 |
| `QueryTimeout` | `TimeSpan` | 异步加载超时时间，默认 10 秒。零或 `Timeout.InfiniteTimeSpan` 关闭超时。 |
| `IsLoading` | `bool` | 异步或事件填充过程中的内部 loading 状态，只读公开。 |

输入表面 API：

| API | 类型 | 语义 |
| --- | --- | --- |
| `SizeType` | `CustomizableSizeType` | 输入尺寸密度。 |
| `StyleVariant` | `InputControlStyleVariant` | 输入表面样式。 |
| `Status` | `InputControlStatus` | 显式输入反馈状态；最终视觉由 `InputControlFrame.EffectiveStatus` 计算，native validation error 以 `DataValidationErrors` 为唯一真源。 |
| `InnerLeftContent` / `InnerRightContent` | `object?` | 内部左右附加内容，传递给内部 `MentionTextArea`。 |
| `InnerLeftContentTemplate` / `InnerRightContentTemplate` | `IDataTemplate?` | 内部左右附加内容模板。 |
| `IsMotionEnabled` | `bool` | 内部输入和候选列表的动效开关。默认弹层不播放开关动效。 |

候选项契约：

| 类型 | 语义 |
| --- | --- |
| `IMentionOption.Key` | 候选项稳定 key，可作为过滤候选值回退。 |
| `IMentionOption.Header` | 候选项显示内容，默认模板显示该值。 |
| `IMentionOption.Value` | 插入文本时优先使用的值。 |
| `IMentionOption.IsEnabled` | 候选项启用状态。`false` 的候选项以禁用视觉呈现（容器 `IsEnabled=false`，文字为 `ColorTextDisabled`），不会成为打开时的预选项，键盘导航、指针悬停和点击都会跳过它，因此不会被提交。该值在候选项准备容器时读取，不监听运行期变化；需要切换时重新提供候选集合。 |

事件契约：

| 事件 | 语义 |
| --- | --- |
| `CandidateTriggered` | 新前缀或触发位置激活时触发，`TriggerChar` 返回完整前缀。 |
| `Populating` | 未指定加载器时调用，处理程序用 `SetOptions` 提供同步结果或异步任务。 |
| `Populated` | 候选视图刷新后触发，事件参数包含只读候选视图。 |
| `OptionsLoaded` | 加载器或手动提交的异步任务完成后触发，包含加载结果或错误状态。 |
| `OptionClicked` | 指针点击可用项时触发，提供 `Option` 和完整的 `TriggerPrefix`。 |
| `MentionInserting` | 点击或 Enter 确认时触发。可设置 `Cancel` 取消或修改 `Text`，正文不含前缀和分隔符。 |
| `MentionInserted` | 成功后提供 `Option`、`TriggerPrefix` 和实际插入的 `Text`。悬停、预选和取消均不触发。 |
| `DropDownOpening` / `DropDownClosing` | 弹层打开/关闭前触发，可取消。 |
| `DropDownOpened` / `DropDownClosed` | 弹层打开/关闭后触发。 |

稳定 template part：

| Template Part | 类型 | 职责 |
| --- | --- | --- |
| `PART_TextArea` | `MentionTextArea` | 文本输入、触发符识别、过滤值同步和候选插入。 |
| `PART_Popup` | `Popup` | 候选弹层宿主。 |
| `PART_CandidateList` | `ICandidateList` / `CandidateList` | 候选项展示、键盘导航、提交和取消。 |
| `PopupFrame` | `Border` | 候选弹层背景、圆角、宽度、高度和 padding。 |
| `LoadingIndicator` | `Spin` | 异步候选加载状态展示。 |

零匹配时，`IsShowEmptyIndicator`（默认开启）控制空态可见性。`EmptyIndicator` 和 `EmptyIndicatorTemplate` 定制内容，均为空时显示默认空态。`EmptyIndicatorPadding` 默认取主题的 `Padding`。加载期间只显示加载指示器。

## 4. 行为与状态模型

输入框从光标向前找最近的前缀末端。同一处结束的多个前缀取最长项，例如 `@` 和 `@@` 同时存在时，`@@al` 使用 `@@`。空白、控制字符或配置的分隔符结束查询。在前缀后直接输入时，查询词由空字符串逐步变为已输入的内容。手动展开但没有前缀时查询词为 null。

| 数据方式 | 输入变化 | 结果归属 |
| --- | --- | --- |
| 本地 | 从 `OptionsSource` 取得候选，经 `Filter` 过滤。 | 数据源归调用方，集合通知使本地快照失效。 |
| 事件 | 在 `Populating` 中调用 `e.SetOptions(options)` 或 `e.SetOptions(task)`。无需设置 `Cancel`。 | 取本次查询的首次提交，按原顺序采用。单独设置 `Cancel` 则停止本次查询。 |
| 异步 | 设置 `OptionsAsyncLoader` 后，每次查询经防抖调用加载器，跳过 `Populating`。 | `OptionsLoaded` 报告当前请求的结果。成功后按原顺序显示，失败或超时清空候选。移除加载器后复用本地源。 |

`OptionsSource` 保留调用方的绑定。成功填充后 `Populated.Options` 给出只读列表。查询变化立即取消前一次请求，即使新请求还在防抖中。关闭、卸载和切换加载器同样会令旧请求失效。

可先处理本地别名匹配。下面的 `SearchPeopleAsync` 返回 `Task<IReadOnlyList<IMentionOption>>`，
检索结果中的“张三”无需包含查询词“zs”。

```csharp
mentions.Populating += (_, e) =>
{
    if (e.Predicate == "zs")
    {
        e.SetOptions([new MentionOption { Header = "张三", Value = "zhangsan" }]);
    }
    else if (!string.IsNullOrEmpty(e.Predicate))
    {
        e.SetOptions(SearchPeopleAsync(e.Predicate));
    }
};
mentions.MentionInserting += (_, e) =>
{
    if (e.TriggerPrefix == "@@" && e.Option.Header is string label)
    {
        e.Text = label;
    }
};
```

键盘行为：

- 弹层打开时，按键优先交给 `CandidateList.ProcessKeyDown()`。
- `Escape` 取消候选并关闭弹层。
- 首次打开时预选首个可用项。更新候选时优先保留仍可用的活动项，全部禁用时不预选。
- `Up` / `Down` 在启用的候选项之间移动 active candidate，跨越视口与首尾回绕时跳过禁用项。
- `Enter` 提交活动候选。未导航时目标为第一个可用项。全部禁用时按 Enter 保留当前输入和弹层，可按 Escape 退出。
- `F4` 切换弹层打开状态。
- 弹层关闭时，`Down` 可打开弹层，除非该按键被 XY focus 导航占用。

Form 集成以 `Value` 作为表单值。`Value` 是用户拥有的受控文本值，默认双向绑定；错误校验状态通过 `DataValidationErrors` 投射到 shared `InputControlFrame.EffectiveStatus`，驱动外层输入表面和内部 `MentionTextArea`；`NotifyValidateStatus` 只同步 warning、success、validating 等 Form 扩展状态。Form feedback 控件传递给内部 `MentionTextArea`。

## 5. 视觉与主题模型

Mentions 的默认视觉由 `MentionsTheme.axaml` 和内部 TextArea 主题协作：

| 主题或资源 | 职责 |
| --- | --- |
| `MentionsTheme.axaml` | 根模板、`MentionTextArea`、popup、loading、候选列表和 MentionsToken 资源绑定。 |
| `TextAreaTheme.axaml` | 输入表面、placeholder、清除按钮、Form feedback、多行高度和状态视觉。 |
| `CandidateList` 主题 | 候选项容器、选中项、键盘导航和提交取消事件。 |
| `PopupHostToken` | popup 阴影、圆角和 anchor margin。 |
| `MentionsToken` | popup 内容 padding、候选项高度和最小宽度。 |

输入框本体不由 Mentions 自己重写边框和文本 presenter，而是通过内部 `MentionTextArea` 复用 TextArea 的 `AbstractTextInput` 与 `InputControlFrame` 体系。Mentions 的控件级 Token 只服务候选弹层，不承载文本高度、输入边框、状态颜色或 Form feedback。

## 6. 控件家族或集成关系

Mentions 属于 Data Entry 文本输入控件家族，与 LineEdit/TextArea 共享输入表面、状态、尺寸、清除按钮和 Form 语义。

集成关系：

- `MentionTextArea` 继承 `TextArea`，复用多行输入能力，并增加 trigger scan、过滤值同步和候选插入。
- `Popup` 提供候选弹层宿主，可通过 `PopupHostMode` 选择 overlay 宿主。
- `CandidateList` 提供候选项展示、键盘导航、提交和取消。
- `AsyncSearchLoadCoordinator` 协调异步加载、跳过过期结果、取消和超时。
- `IFormItemAware` / `IFormItemFeedbackAware` 将 `Value`、Form 扩展状态和 feedback 接入 Form；error 由 `DataValidationErrors` 投射到 shared `InputControlFrame` 和内部输入框。
- `MentionsToken` 定义候选弹层尺寸和行文字颜色。

## 7. 兼容性不变量

维护 Mentions 时必须保持以下不变量：

- `Value` 必须继续与内部 `MentionTextArea.Text` 双向同步。
- `DefaultValue` 只在初始化且 `Value` 为空时写入。
- `TriggerPrefix` 默认值为 `["@"]`，支持多个非空字符串前缀。
- 触发扫描不能跨越空白或控制字符。
- `OptionsSource` 集合变化必须同步到内部缓存和候选视图。
- `OptionsAsyncLoader` 存在时必须优先走异步加载，并通过 `OptionsLoaded` 报告结果。
- `QueryDelay` 变化必须释放旧 timer，避免重复填充。
- 重新套用模板必须解绑旧 `MentionTextArea`、旧 `Popup` 和旧 `CandidateList` 事件。
- 弹层打开期间的可见性、启用状态和窗口失活必须关闭弹层。
- 候选提交必须通过 `MentionTextArea.InsertMentionOption()` 写回文本，保持 undo/redo 快照和 caret/selection 语义。
- MentionsToken 不承载输入文本、过滤值、候选数据、loading、Form 状态或交互状态。

## 8. 专项模型

### 8.1 候选过滤模型

默认按包含关系匹配。`FilterValueSelector` 存在时使用它的结果，否则依次尝试 `Header`、`Value`、`Key`。空查询保留全部候选。替换过滤器或取值函数会重新筛选已打开的列表。

### 8.2 候选插入模型

插入值优先取 `Value`，其次取 `Header`。以当前前缀起点到光标为替换区间，保留后文。已有相同分隔符时复用它，行首不加前导空格，换行前后不重复添加空格。提交可以一次撤销或重做。

### 8.3 Popup 定位模型

`Placement=Bottom` 映射为 `PlacementMode.BottomEdgeAlignedLeft`，`Placement=Top` 映射为 `PlacementMode.TopEdgeAlignedLeft`。打开候选弹层时，控件根据触发字符 bounds 和 text presenter bounds 计算 popup 偏移，使候选弹层对齐当前触发位置。

## 9. 文档导航与验证策略

关联文档：

- [Mentions 桌面版实现原理](implementation.md)
- [Mentions Semantic Part 契约](semantic-part.md)
- [Mentions Token 设计](token.md)
- [Mentions Changelog](changelog.md)
- [LineEdit Token 设计](../line-edit/token.md)

完整 Part 表、SelectorRoute 与定制边界见 [Mentions Semantic Part 契约](semantic-part.md)。

验证策略：

| 层次 | 验证内容 |
| --- | --- |
| Public API | `Value`、`TriggerPrefix`、候选数据、异步 loader、弹层、输入表面、Form 和事件契约。 |
| 状态 | 触发符识别、过滤值、弹层打开/关闭、loading、disabled、readonly、error、warning、auto-size。 |
| AXAML/Theme | `PART_TextArea`、`PART_Popup`、`PART_CandidateList`、loading、popup shadow、SizeType、StyleVariant。 |
| Token | `PopupContentPadding`、`OptionHeight`、`MinPopupWidth` 的默认值、生成 TokenKey、Token 类型、生成数据和主题引用。 |
| Gallery | 走查基础、variant、异步加载、自定义触发符、disabled/read-only、placement、status、auto-size 和 clear 示例。 |
| 回归测试 | 以临时驱动验证真实输入、异步竞态和卸载，再执行控件专项、模块验证和 `git diff --check`。 |
