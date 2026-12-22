# ComboBox 桌面版架构设计

本文档定义 `ComboBox` 桌面版的最新设计定位、公共契约、状态模型、视觉主题关系和兼容边界。输入表面共享状态见 [输入控件共享架构设计](../../data-entry/input-control-architecture-design.md)。通用控件研发约束见 [控件研发标准](../../../../engineering/development/control-development-guidelines.md)，候选列表统一交互见 [候选列表统一交互设计](../../data-entry/select/candidate-interaction-design.md)，内部实现原理见 [ComboBox 桌面版实现原理](implementation.md)，ComboBox Token 的专项设计见 [ComboBox Token 设计](token.md)，设计和契约变化记录见 [ComboBox Changelog](changelog.md)。

该控件的 Popup 钉住打开属于共享弹层契约，详见 [Popup 钉住打开设计](../../other/popup/popup-pinned-open-design.md)。本控件的语义 owner 为 `ComboBox`，其 `IsPopupPinnedOpen` 为 public（与 `Select` / `AutoComplete` / `Mentions` 等同族控件一致），设置为 true 时在弹层打开前抑制 light-dismiss 并保持 open state（由模板把钉住状态传给 Popup），设置为 false 时只解除关闭拦截。控件卸载、锚点失效、TopLevel 改变和模板重建仍按共享生命周期规则清理。

ComboBox 公开 13 个 Semantic Part：隐式 `root` 加 12 个非 root 部件（`clear`、`prefix`、`frame`、`content`、`placeholder`、`input`、`suffix`、`indicator`、`popup.root`、`popup.list`、`popup.listItem`、`popup.empty`）。区域分组参考 Ant Design Select 已公开的 Semantic DOM 词汇，只发布 ComboBox 自身确实拥有的区域；完整 Part 表、Selector 用法与定制边界见 [ComboBox Semantic Part 契约](semantic-part.md)。

> **准入定性：** ComboBox 的 Semantic Part 纳入**不是 §2.1 准入 Gate 通过**。上游 6.6.0 没有公开 `ComboBox` owner，原排除判定中「`Select` 的 internal combobox mode 不能作为公开 owner」继续有效；本次依据是用户指令加上 ComboBox 自身即职责完整的独立 public owner。范围记录见[全量改造设计 §2.4](../../../../developments/specs/2026-08-12-semantic-part-control-rollout-design.md) 的 2026-09-16 范围变更段。

## 1. 控件定位

| 项 | 值 |
| --- | --- |
| NuGet 包 | `AtomUI.Desktop.Controls` |
| .NET 命名空间 | `AtomUI.Desktop.Controls` |
| AXAML 命名空间 | `https://atomui.net` |
| Gallery 页面 | `controlgallery/AtomUIGallery/ShowCases/Navigation/ComboBox` |
| 控件状态 | Stable |

ComboBox 是 AtomUI 桌面控件体系中的组合框控件，用于在可输入文本框和候选列表之间完成选择。

ComboBox 不负责远程自动完成、树形选择或多列数据选择。这些职责应由业务层、组合控件或更专用的 AtomUI 控件承担。

主要源码入口：

- `src/AtomUI.Desktop.Controls/ComboBox`

## 2. 设计语言

ComboBox 的设计语言围绕控件职责、可观察状态和主题契约组织，而不是围绕模板节点组织。

| 维度 | 含义 | ComboBox 中的表达 |
| --- | --- | --- |
| 产品语义 | 控件在界面中承担的稳定职责。 | ComboBox 是 AtomUI 桌面控件体系中的组合框控件，用于在可输入文本框和候选列表之间完成选择。 |
| 内容承载 | 用户数据、展示内容、集合项或操作入口如何进入控件。 | `InnerLeftContent`、`InnerLeftContentTemplate`、`InnerRightContent`、`InnerRightContentTemplate`、`FilterValue`、`FilterValueSelector`、`LeftAddOnTemplate`、`OptionFontSize` 等 9 项。 |
| 状态反馈 | public API、内部状态和伪类如何形成用户可感知反馈。 | open/close、collection/filter、input/value、motion、visual option。 |
| 主题语义 | ControlTheme、SharedToken、控件 Token 和模板绑定如何表达视觉。 | ComboBox Token + ControlTheme。 |

## 3. API 与契约模型

ComboBox 的公共契约由 public/protected 类型成员、Avalonia 属性、事件、命令、template part、伪类、ControlTheme key 和资源 key 共同组成。维护时应先确认这些契约是否已经被源码、Gallery 示例或文档暴露。

核心 public surface 按语义分组维护：

| 契约组 | 代表成员 | 维护含义 |
| --- | --- | --- |
| 内容与数据 | `InnerLeftContent`、`InnerLeftContentTemplate`、`InnerRightContent`、`InnerRightContentTemplate`、`FilterValue`、`FilterValueSelector`、`LeftAddOnTemplate`、`OptionFontSize`、`RightAddOnTemplate` | 定义控件展示内容、输入数据、模板或业务对象入口。 |
| 空态 | `IsShowEmptyIndicator`、`EmptyIndicator`、`EmptyIndicatorTemplate`、`EmptyIndicatorPadding` | 控制空态开关、内容、模板和内容区域内边距；显示条件见 §4.1。 |
| 选项模板 | `DropDownItemTemplate` | 只影响下拉行，按 `ItemsSource` 的元素类型推导绑定。 |
| 选择与集合 | `SelectedItem`、`SelectedIndex`、`SelectedValue`、`SelectedValueBinding`、`DropDownDisplayPageSize`、`Filter`、`IsFilterEnabled` | 维护选择、展开、过滤、分页、分组或集合状态。 |
| 下拉与编辑 | `IsDropDownOpen`、`IsEditable`、`IsPopupPinnedOpen`、`PopupHostMode` | 分别控制展开状态、文本编辑、钉住和弹层宿主。指针操作遵循[主体与箭头的开合规则](#42-主体与箭头的开合规则)。 |
| 交互与状态 | `IsClearButtonEnabled`、`IsMotionEnabled`、`Status`、`IsShowOverflowTip`、`OverflowTipDelay`、`OverflowTipPlacement` | 控制清除入口、动效、状态反馈和非编辑态选中内容的溢出提示。Form 校验扩展状态进入内部 `FormStatus`，不覆盖显式 `Status`。 |
| 视觉与布局 | `SizeType`、`StyleVariant` | 影响尺寸、位置、颜色、形状、密度和模板视觉变量。 |
| 其他稳定入口 | `LeftAddOn`、`RightAddOn` | 保留为 public surface，变更前需确认 Gallery 和用户 XAML 依赖。 |

`SelectionChanged` 表示选择发生变化。`SelectionCommitted` 在用户按 Enter、点击或轻触有效候选并完成处理后触发一次。再次确认同一项仍会触发。方向键预览、取消、回填和程序选择不算确认。回调中切换到其他项或换源会取消原候选的确认通知。

`StyleVariant` 支持 Outlined、Filled、Borderless 和 Underlined。`DropDownDisplayPageSize` 默认为 10，主题用行数、行高和弹层上下内边距计算默认最大高度。显式设置的 `MaxDropDownHeight` 优先，清除后回到当前主题的计算值。单行的 `Height`、`FontSize` 和 `ContentTemplate` 也接受应用覆盖。

主要公开类型与枚举：

- 类型：`ComboBox`、`ComboBoxItem`。`ComboBoxHandle`、`ComboBoxTextBox` 为 internal 协作类型，不是公共契约；`ComboBoxToken` 是公开类，只供主题算法的控件阶段写入，应用通过生成资源与主题配置定制，不直接使用它。
- 枚举：无。

稳定 template part：

| Template Part | 类型 | 职责 |
| --- | --- | --- |
| `PART_ClearButton` | `InputClearIconButton` | 清空文本和选择，焦点返回输入目标。 |
| `PART_ContentLeftAddOnPresenter` | `AddOnContentPresenter` | 显示输入框内的前缀。 |
| `PART_ComboBoxHandle` | `ComboBoxHandle` | 将箭头按钮的点击转交给组合框。 |
| `PART_ContentRightAddOnPresenter` | `AddOnContentPresenter` | 展示用户内容、文本、图标或模板化数据。 |
| `PART_EditableTextBox` | `ComboBoxTextBox` | 承载文本输入、过滤、显示或编辑入口。 |
| `PART_EmptyIndicator` | `Border` | 承载默认或自定义空态，保持 `popup.empty` 的语义节点身份。 |
| `PART_FormFeedBack` | `ContentPresenter` | 稳定模板协作入口，重命名前必须同步主题和实现。 |
| `PART_ItemsPresenter` | `ItemsPresenter` | 展示用户内容、文本、图标或模板化数据。 |
| `PART_OpenIndicatorButton` | `IconButton` | 在箭头区域触发展开或收起。 |
| `PART_Popup` | `Popup` | 承载弹层宿主、打开关闭或候选内容。 |
| `PART_TextPresenter` | `TextPresenter` | 展示用户内容、文本、图标或模板化数据。 |

当前未抽取到控件专属伪类；主题主要依赖 Avalonia 标准伪类、模板绑定和内部 StyledProperty。

### 3.1 空态 API

空态 API 与 `ListView`、`Select` 保持同名和同义；所有属性均为 `StyledProperty`，默认绑定模式为单向，支持样式、绑定与实例值，遵循 Avalonia 属性优先级。

| 属性 | 类型 | 注册默认值 | 语义 |
| --- | --- | --- | --- |
| `IsShowEmptyIndicator` | `bool` | `true` | 允许显示空态；不改变过滤结果、选择值或弹层开合状态。 |
| `EmptyIndicator` | `object?` | `null` | 自定义空态内容，由空态内容 presenter 呈现。 |
| `EmptyIndicatorTemplate` | `IDataTemplate?` | `null` | 应用于 `EmptyIndicator` 的内容模板；仅设置模板时也使用自定义呈现路径。 |
| `EmptyIndicatorPadding` | `Thickness` | `default(Thickness)`，即零内边距 | 默认主题通过 SharedToken `Padding` 提供有效值；修改后影响空态区域布局。 |

`EmptyIndicator` 与 `EmptyIndicatorTemplate` 均为 `null` 时显示默认 `Empty`（`SizeType=Small`、`PresetImage=Simple`）；任一非空时使用自定义呈现路径，并隐藏默认视觉。模板选择遵循 `IDataTemplate.Match`。仅设置模板时内容为 `null`，模板须匹配 `null`，不隐式使用选中项或数据源作为模板数据；无内容绑定的空态可使用不声明数据类型的 `DataTemplate`，带类型约束的模板应同时提供匹配的 `EmptyIndicator` 数据。清空两项后恢复默认视觉。

开关、内容、模板和内边距的运行时变更必须立即更新呈现与布局，不要求重建控件、重新打开弹层或修改 `ItemsSource`。空态不增加公开事件或 Token；`IsEffectiveEmptyVisible` 保持只由控件内部推导的只读状态。

### 3.2 Semantic Parts

ComboBox 的公共 Semantic Part 契约如下。契约字段（Selector、ContractType、Cardinality、CrossVisualRoot、RuntimeCreated、CrossNestedOwners）的完整定义与每个部件的数据以 [ComboBox Semantic Part 契约](semantic-part.md) 为唯一真源，本节只做摘要。

| Part | 类型 | 职责 |
| --- | --- | --- |
| `root` | `ComboBox` | 数据源、选择、过滤、弹层与输入框状态的组织边界；不生成 Style。 |
| `prefix` | `ContentPresenter` | 内容框内联前缀区，承载 `InnerLeftContent`。 |
| `frame` | `PixelAlignedBorder` | 输入框边框盒，决定边框颜色、宽度、圆角与背景（最常用定制点）。 |
| `content` | `Panel` | 输入内容面板，承载占位符、非编辑态选中内容与编辑态输入框。 |
| `placeholder` | `Avalonia.Controls.TextBlock` | 未选择且非编辑态时的占位符文本。 |
| `input` | `Avalonia.Controls.TextBox` | `IsEditable=true` 时的编辑 / 过滤输入框。 |
| `suffix` | `StackPanel` | 右侧后缀区，承载用户后缀内容、Form 反馈与下拉指示器。 |
| `clear` | `IconButton` | 清空选中值与编辑文本的按钮，位于右侧后缀区。 |
| `indicator` | `IconButton` | 下拉展开指示器（箭头按钮），位于 `ComboBoxHandle` 自有模板内。 |
| `popup.root` | `Border` | 弹层框体，承载候选列表与空态。 |
| `popup.list` | `Avalonia.Controls.ScrollViewer` | 候选列表滚动区，与空态互斥。 |
| `popup.listItem` | `ComboBoxItem` | 单个候选项容器，运行时容器创建时注入 marker。 |
| `popup.empty` | `Border` | 数据源为空或有效过滤无可见匹配项时的弹层空态承载区，受 `IsShowEmptyIndicator` 控制。 |

**明确不发布的区域**：`frame` 的 hover / focus / 校验态状态色（由共享主题驱动）、非编辑态选中内容节点、Form 反馈节点、内置 AddOn 区、`ComboBoxItem` 作为独立 owner、`atom:Empty` 内部视觉、弹层宿主与定位。逐项理由见 [ComboBox Semantic Part 契约 §5](semantic-part.md)。

**定制入口**：应用使用生成的语义专用 Style（`ComboBoxFrameStyle`、`ComboBoxPrefixStyle`、`ComboBoxIndicatorStyle`、`ComboBoxPopupRootStyle` 等，命名空间 `AtomUI.Theme.Styling`，AXAML 命名空间 `https://atomui.net`）在 AXAML 中声明式定制。禁止在 code-behind 中获取节点后直接设置 `Background` / `Foreground` / `Padding` / `CornerRadius` 等属性作为定制手段。

### 清除值

`IsClearButtonEnabled` 默认 `false`。启用后，有选中项（包括值为 null 的项），或编辑态存在非空文本时，hover 或键盘焦点在控件内会显示清除按钮；禁用、无可清除值或关闭该选项时隐藏。箭头仍可展开或收起下拉列表。启用清除时预留入口空间，hover / focus 不移动 Auto Width 控件的下拉箭头。

清除会将 `SelectedIndex` 置为 `-1`、`SelectedItem` 置为 null，并清空 `Text`；应用对这些属性的绑定继续有效。过滤模式通过既有文本流清空 `FilterValue`，恢复候选。点击清除不切换弹层开关，已打开或钉住的弹层保持其状态；焦点回到输入区域。清除按钮支持 `ComboBoxClearStyle` 声明式定制，不改变既有部件的身份。

### 打开与关闭动效配置

ComboBox 自身通过 AddOwner 复用 Popup 的两项注册，不改变 AvaloniaComboBox 继承关系。

配置类型均为 `AbstractMotion?`，通过 AddOwner 复用 Popup 的现有属性注册，不启用逻辑树自动继承。未配置时采用本组件主题默认；显式 `null` 禁用对应方向，ClearValue 恢复主题默认，Style/绑定/本地值遵循正常优先级。

配置归属、继承边界与内存门禁见[共享弹层契约](../../../../architecture/systems/motion/popup-motion.md)；设计与源码/Gallery 的符合程度由[验证状态](../../../../architecture/systems/motion/verification.md#弹层组件动效接入状态)单独维护。

## 4. 行为与状态模型

ComboBox 的状态流按以下路径收敛：

```text
Public API / inherited command / item source / user input
  -> 控件实例状态
  -> effective state / pseudo-class / template property
  -> ControlTheme selector / presenter / renderer
  -> Gallery 可观察行为
```

状态维护规则：

- Disabled 或不可交互状态优先屏蔽 pointer、keyboard、motion 和提交类反馈。
- `DataValidationErrors` 是 native error 唯一真源；`FormStatus` 承载 Form 的 warning、success、validating 和 error 投影，`Status` 只表示用户显式请求。输入表面通过 `InputControlState.ResolveEffectiveStatus` 计算有效状态，native/Form error 优先于 Form warning，再优先于显式 warning/error。
- open/close、collection/filter、input/value、motion、visual option 状态由控件实例或明确的数据 owner 推导，不能在 template part 之间双向竞争。
- 单选结果由 `SelectedItem` 和 `SelectedIndex` 表达。Form 默认读写选中对象，配置 `SelectedValueBinding` 时读写选中键。
- 下拉项的 active candidate 与 `SelectedItem` / `SelectedIndex` 分离。鼠标移动和键盘 `Up` / `Down` 共享同一个 active candidate；迁移只改变候选视觉，`Enter` 才提交 `SelectedItem`。`:pointerover` 不得形成第二个候选高亮，selected 视觉优先于 active 视觉。
- 模板重套用时必须把 public API 对应状态回放到新的 part、伪类和主题变量。
- 集合、弹层、异步、动效或窗口相关状态必须能处理 reset、close、cancel、detach 和 owner 释放。

### 4.1 候选与空态

空态是候选数据状态的视觉反馈，由 `ComboBox` 统一计算；过滤应用、过滤清理和模板节点均不能各自维护一份显示判定。

```text
有效过滤 = IsEditable && IsFilterEnabled && Filter != null
           && FilterValue 的字符串表示非 null、非空字符串
候选为空 = Items.Count == 0 ||（有效过滤 && 没有可见匹配项）
显示空态 = IsShowEmptyIndicator && 候选为空
```

空白字符串沿用过滤器现有语义，不额外执行 Trim。可见匹配项沿用过滤与容器可见性判定，不能把用户原本隐藏的条目恢复为可见。非过滤状态按 `Items.Count` 判空，不额外推导“非空集合全部被应用手动隐藏”的空态。

| 数据与过滤状态 | `IsShowEmptyIndicator` | 呈现 |
| --- | --- | --- |
| 集合为空，有效过滤开启或关闭 | `true` | 空态区域。 |
| 集合非空，未启用有效过滤 | `true` | 候选列表。 |
| 集合非空，有效过滤存在可见匹配项 | `true` | 过滤后的候选列表。 |
| 集合非空，有效过滤无可见匹配项 | `true` | 空态区域。 |
| 任意数据与过滤状态 | `false` | 隐藏空态，候选列表仍按原过滤结果呈现，可以为空。 |

列表和空态区域互斥，默认空态与自定义空态内容互斥。清空过滤值、禁用过滤或退出编辑态后，重新按当前集合数量判断空态。空态不写入 `SelectedItem` / `SelectedIndex`，不自动开合弹层；弹层关闭时节点存在与状态计算不代表用户可见。

远程请求和加载状态由业务层负责；空集合统一按空数据处理，不在 ComboBox 中增加请求或加载状态机。

### 4.2 主体与箭头的开合规则

非编辑态下，展开和收起列表应使用相同的点击区域。主体包括输入框内的空白、占位文字和选中内容。
主体和箭头都在有效点击完成时切换一次 `IsDropDownOpen`。单纯展开或收起应保留选中值和编辑文本，不触发
`SelectionCommitted`。

| 操作区域 | 交互约定 |
| --- | --- |
| 主体 | 鼠标主键在主体内按下并在主体内释放，或在主体内轻触，关闭时展开，展开时收起。 |
| 箭头 | 在编辑态和非编辑态均可独立切换列表。一次箭头点击只生效一次。 |
| 可编辑文本框 | 点击定位光标，拖动选择文本。编辑、过滤和输入法操作由文本框处理，点击本身不切换列表。 |
| 清除按钮、可交互的前后缀和附加内容 | 清除按钮按[清除值](#清除值)处理。其他子控件执行自己的操作，组合框不追加开合动作。 |
| 弹层内部 | 有效候选按选择规则提交。滚动条、空态和列表空白处的操作不触发主体开合。 |
| 控件与弹层之外 | 由弹层处理外部点击关闭。钉住时遵循[钉住打开契约](../../other/popup/popup-pinned-open-design.md)。 |

从主体按下后拖到外部或箭头上释放，应取消这次点击。按压期间若程序、绑定或键盘已经改变展开状态，松手时应保留
新的状态。右键保留上下文菜单语义。禁用时不响应开合操作，钉住时点击主体或箭头均保持展开。

## 5. 视觉与主题模型

ComboBox 的视觉模型由控件模板、ControlTheme、SharedToken 和必要的控件 Token 共同构成。

| 主题文件 | 职责 |
| --- | --- |
| `ComboBoxTextBoxTheme.axaml` | 编辑区和占位文字，同时考虑文本和输入法预编辑内容。 |
| `ComboBoxHandleTheme.axaml` | 定义局部操作入口、按钮或 handle 的状态视觉。 |
| `ComboBoxItemTheme.axaml` | 定义集合项、容器项或局部单元的状态视觉。 |
| `ComboBoxTheme.axaml` | 定义布局、内容承载或框架节点视觉。 |

非编辑态选中内容的完整文本提示复用共享 `OverflowTip` attached behavior。模板只在 `SelectedContentPresenter` 上接入 `IsShowOverflowTip`、`OverflowTipDelay`、`OverflowTipPlacement` 和 `SelectionBoxItem`；`IsEditable=true` 时编辑输入框不默认启用该提示。

空态沿用现有 `PART_EmptyIndicator` 外层 `Border`，内部承载默认 `Empty` 与自定义内容 presenter；内容、模板、内边距及显隐关系在 ControlTheme 中声明。`EmptyIndicatorPadding` 作用于空态内容区域，`PopupContentPadding` 保持弹层框体内边距职责，两者不互相替代。空态切换沿用候选行尺寸、弹层宽度与最大高度、定位、滚动及键盘选择契约。

ComboBox 使用 `ComboBoxToken` 作为控件 Token scope。Token 只表达组件视觉语义，不承载 open/close、collection/filter、input/value、motion、visual option 运行时状态。

主题维护规则：

- 不删除或重命名已经稳定的 ControlTheme key、template part、伪类和资源 key。
- 不把可由 AXAML 表达的模板状态迁移为 C# 动态创建视觉。
- 不把 hover、pressed、selected、expanded、loading、filter、popup open 等运行时状态写入 Token。
- Browser 或平台特化主题必须保持同一 API 的语义一致。

## 6. 控件家族或集成关系

ComboBox 与同分类控件共享尺寸、状态、Token、Gallery 展示和验证规则。组合或派生控件应显式说明哪些 API 被继承、覆盖或不支持。

主要协作类型：

- `ComboBox` 管理展开、编辑、候选和选择状态。
- `ComboBoxHandle` 转发箭头点击，由 `ComboBox` 决定是否切换列表。
- `ComboBoxItem` 呈现单个候选项，向 `ComboBox` 提交选择请求。
- `ComboBoxToken`：控件 Token scope，负责从全局 token 派生控件语义变量。

集成关系：

- 与 ThemeManager、SharedToken、ControlTheme、控件文档和 Gallery ShowCase 示例保持一致。
- 涉及 ItemsSource、Popup、Flyout、Window、Form 或 CompactSpace 的路径必须保持生命周期释放和数据状态同步。
- 源码目录中的共享基类和内部协作类型形成维护边界，不能只修改桌面包装类而忽略共享状态 owner。

## 7. 兼容性不变量

维护 ComboBox 时必须保持以下不变量：

- 不擅自新增、删除、重命名或改变 public/protected API、Avalonia 属性、事件和默认值。
- 不破坏 template part、伪类、ControlTheme key、Token 名称和资源 key。
- 不改变 Gallery 已展示的 XAML 用法、默认外观、交互顺序和状态优先级。
- Template part 重新应用、集合替换、弹层关闭、窗口失活和控件 detach 时必须释放旧订阅和资源宿主。
- 不通过隐藏延迟、强制刷新或吞异常掩盖状态同步问题。
- 不引入运行时反射扫描作为 API、Token 或数据路径发现机制。
- 文档只描述当前稳定设计；历史变化记录在 `changelog.md`。

## 8. 专项模型

### 8.1 弹层与宿主模型

ComboBox 涉及弹层、窗口或 overlay 宿主时，打开状态、取消事件、定位和宿主释放必须保持一致。重复打开、关闭、窗口失活和 template reapply 都必须释放旧宿主引用。

启用过滤时，选中回填产生的新查询不会重排正在离场的候选视图。业务值和绑定正常提交，列表保持当前自然布局完成关闭；物理关闭后再应用最新过滤结果。鼠标、Enter、零时长关闭与快速重开遵循同一提交与展示边界，钉住弹层继续实时过滤。

ComboBox 的 active candidate 归属于当前 popup 的候选视图。popup 关闭、ItemsSource / filter 重建或容器回收时清除失效候选；重新打开后从当前视图重新建立候选，不继承旧容器的 active 投影。

### 8.2 集合与数据同步模型

ComboBox 的集合状态必须能处理 source replace、reset、clear 和 container recycle。业务数据对象不应反向持有视觉对象，虚拟化或懒创建路径必须在容器回收时清理旧状态。

### 8.3 Form 值模型

未指定 `SelectedValueBinding` 时，`IFormItemAware` 读写 `SelectedItem`。指定映射时读写有效选中项的 `SelectedValue`，回填重复键按源顺序匹配第一项。没有匹配项时即使 `SelectedValue` 保留请求键，表单也返回 `null`。选中空键同样返回 `null`。清空和重置同时清理实际选择与保留的键，继续接受绑定更新。

字段值变化才触发 `ValueChanged`。两个对象映射到同一键时，用户切换对象可以触发选择变化和确认事件，表单不会重复通知。单独改变行模板、选中区域的呈现对象或编辑文字也不会产生新的表单值。

### 下拉行模板

下面的示例在下拉行显示城市代码和名称，选中区域只显示名称，表单读取代码。模板内可以从 `ItemsSource` 推导城市类型。

```xml
<atom:ComboBox ItemsSource="{Binding Cities}"
               DisplayMemberBinding="{CompiledBinding Name, DataType={x:Type local:City}}"
               SelectedValueBinding="{CompiledBinding Code, DataType={x:Type local:City}}"
               SelectionCommitted="HandleCitySelectionCommitted">
    <atom:ComboBox.DropDownItemTemplate>
        <DataTemplate>
            <StackPanel Orientation="Horizontal" Spacing="12">
                <TextBlock Text="{Binding Code}" />
                <TextBlock Text="{Binding Name}" />
            </StackPanel>
        </DataTemplate>
    </atom:ComboBox.DropDownItemTemplate>
</atom:ComboBox>
```

直接绑定页面提供的模板时，使用 `DropDownItemTemplate="{Binding RowTemplate, DataType={x:Type local:PageModel}}"` 明确绑定源类型。这样页面属性和模板内部的数据项绑定可以分别编译。

下拉行优先使用匹配的单项 `ContentTemplate` 或行样式模板，其次使用 `DropDownItemTemplate`，再尝试共享 `ItemTemplate` 或 `DisplayMemberBinding`，最后使用默认呈现。共享模板和显示成员绑定保持互斥。字符串原样传入模板，现成控件保留自身内容。移除行样式、清空模板都会重新选择有效回退项。收起区独立使用 `SelectionBoxItemTemplate`。

### 8.4 动效模型

候选弹层采用 Select 对应的 Slide、MotionDurationMid：实际位于下方使用 SlideUp，位于上方使用 SlideDown。方向读取最终定位与翻转结果，不能统一套用居中 ZoomBig。

共享方向/原点、覆盖优先级与宿主规则见[弹层组件动效架构](../../../../architecture/systems/motion/popup-motion.md)，轨迹与时长由[组件规格矩阵](../../../../architecture/systems/motion/built-in-motion.md#弹层组件选择)统一定义。

### 8.5 视觉选项模型

ComboBox 的视觉选项通过 public API 归一为 theme variables、伪类或模板绑定。Token 保存组件语义值，不能保存实例运行时状态或业务色值。

## 9. 文档导航与验证策略

关联文档：

- [ComboBox 桌面版实现原理](implementation.md)
- [ComboBox Semantic Part 契约](semantic-part.md)
- [ComboBox Token 设计](token.md)
- [ComboBox Changelog](changelog.md)

改输入框边框颜色有**两个入口**，按场景选择：直接设置 `ComboBox.BorderBrush` / `Background` 是输入族标准做法（控件把这两个根表面画刷以 `LocalValue` 中继到共享输入帧，压过帧的 hover / focus / 校验状态机）；需要按语义节点精确控制边框宽度、圆角、背景或状态色时，用 `frame` 部件（`ComboBoxFrameStyle`）。两者落在同一帧节点上，`LocalValue` 优先级高于 `Style`，同时使用时根中继胜出。细节见
[ComboBox Semantic Part 契约](semantic-part.md) §5 与 [ComboBox 实现](implementation.md) §5.2。

验证策略：

| 改动类型 | 验证要求 |
| --- | --- |
| 文档改动 | 运行 `git diff --check`，检查相对链接存在。 |
| Public API | 覆盖属性默认值、事件触发、命令和继承语义。 |
| 状态模型 | 覆盖 open/close、collection/filter、input/value、motion、visual option、disabled、hover、pressed、focus 以及控件特有状态。 |
| 指针开合 | 按 [§4.2](#42-主体与箭头的开合规则) 验证同一区域连续点击、跨区域取消和子控件独立操作，详见[指针交互验收](implementation.md#指针交互验收)。 |
| 空态 | 覆盖 §4.1 状态矩阵、集合增删与替换、过滤清空、空态 API 运行时变更，以及模板重应用与弹层重开。 |
| AXAML/Theme | 检查 template part、伪类、资源 key、Light/Dark 主题和 Browser 主题。 |
| Semantic Part | 检查 descriptor 声明与 `semantic-part.md` 一致、静态 marker 与运行时 marker 就位、生成专用 Style 恰好命中目标节点，并确认不存在 code-behind 属性回退。 |
| Token | 检查 TokenKey、AXAML token resource、Token 类型、生成数据和 token.md和文档同步。 |
| Gallery | 走查对应 ShowCase 示例和源码片段入口。 |
