# 输入控件共享架构设计

本文档定义 AtomUI 桌面数据录入控件共享的文本输入逻辑层、输入表面视觉层、状态归一、组合控件边界、Token 资源边界和 Form/native validation 集成规则。`LineEdit` 输入家族的具体 API 与 TextArea 行为见 [LineEdit 桌面版架构设计](line-edit/overview.md)；Select、NumericUpDown、DatePicker、TimePicker、Cascader、TreeSelect 等控件只在各自文档中描述业务状态和专用布局，不重复定义本架构的输入表面规则。

## 1. 设计定位

AtomUI 的输入控件由两个正交层组成：

```text
Avalonia.Controls.TextBox
        ↓
AbstractTextInput
        ↓
TextBox / LineEdit / TextArea
        ↓
InputControlFrame
        ↓
AddOnDecoratedBox 及其专用派生类型
```

`AbstractTextInput` 是文本输入逻辑和共有状态的唯一 owner；`InputControlFrame` 是输入表面视觉和有效状态的唯一 owner。`Select`、`ComboBox`、`NumericUpDown`、日期/时间选择器等组合控件保留各自的业务状态，但必须通过同一套 `FormStatus`、`DataValidationErrors` 和 frame 绑定接入输入表面。各层通过稳定的属性绑定、template part 和接口协作，不能互相读取对方的私有模板节点，也不能形成第二套状态源。

## 2. 设计原则

1. 文本值、选择、光标、密码、滚动、placeholder、清除、reveal、字数统计、Form value 和文本 viewport 度量由 `AbstractTextInput` 或其具体文本控件维护。
2. 边框、背景、圆角、focus shadow、hover、pressed、disabled、error、warning、CompactSpace 和 motion 由 `InputControlFrame` 维护。
3. `AddOnDecoratedBox` 只负责 AddOn、内部前后缀、操作区和专用布局；派生 decorated box 不重复实现 frame 的状态归一或主题 selector。
4. `DataValidationErrors` 是 native error 的唯一真源。显式 `Status` 不写入 native validation；Form warning 进入 `FormStatus`，不修改 `ExplicitStatus`，由统一有效状态优先级决定最终视觉。
5. Token 只表达稳定的组件值，不承载文本值、实例状态、Form 状态、搜索运行状态或当前交互状态。
6. 内部 frame 不作为公共 Semantic Part；公共控件只暴露稳定的输入、placeholder、clear、reveal、feedback 和 count 语义区域。
7. 模板结构通过 AXAML、TemplateBinding、compiled binding、稳定 part 和生成器注册表达，不使用运行时反射扫描或动态主题发现。

## 3. 逻辑层模型

框内前后缀通过 `AtomUI.Controls.IInputAffixes` 统一设置。文本、数值、日期时间、选择、自动完成、提及和步进输入控件的 `InnerLeftContent`、`InnerRightContent` 复用 Avalonia TextBox 的属性，左右 `InnerLeftContentTemplate` 和 `InnerRightContentTemplate` 也分别共享注册。原 `ContentLeftAddOn`、`ContentRightAddOn` 及其模板使用上述新名称。第三方控件可自行实现四个成员。仅支持内容的 TextBox 不实现该接口。

```csharp
static void SetUnit(IInputAffixes input, string unit)
{
    input.InnerRightContent = unit;
}
```

对使用共享注册的内置控件，`editor.SetCurrentValue(LineEdit.InnerRightContentProperty, "kg")` 可保留既有绑定。外接块继续使用 `LeftAddOn`、`RightAddOn` 及各自的模板。SearchEdit 的右侧外接位置由搜索按钮占用，框内单位、清除按钮和校验反馈可独立显示。

### 3.1 `AbstractTextInput`

`AbstractTextInput` 是公开但不作为直接实例化入口的抽象文本输入基类，统一拥有以下能力：

- `StyleVariant`、`Status`、`SizeType`、`IsMotionEnabled`。
- `IsClearButtonEnabled`、`ClearIcon`、`IsRevealButtonEnabled` 和字数统计。两个按钮开关默认关闭。是否显示明文由 `RevealPassword` 决定。
- placeholder、Form value 读写、Form feedback 接入和 native validation 订阅。
- `FormStatus`、CompactSpace 状态和文本 viewport 度量。
- 清除按钮有效性、模板重应用、旧 part 解绑和通用清除行为。

具体控件只增加自己的语义：`TextBox` 提供基础单行编辑，`LineEdit` 提供 AddOn 与单行布局，`TextArea` 提供多行、固定行数、自动高度和 resize。`SearchEdit` 继承 `LineEdit`；`EmbeddedTextBox` 继承 `TextBox`；AutoComplete 的文本输入 box 继承对应的 `LineEdit` 或 `TextArea`。

### 3.2 `InputControlFrame`

`InputControlFrame` 是 internal composition control，统一接收：

- `StyleVariant`、`SizeType`、`IsMotionEnabled`。
- `Status`、`FormStatus` 和绑定到 frame 的 `DataValidationErrors`；其中三者分别对应显式状态、Form 扩展状态和 native validation 状态。
- `IsEnabled`、focus-within、pointer over、pressed 和 CompactSpace 状态。

它输出 `EffectiveStatus` 和视觉伪类，不拥有 `Text`、候选集合、搜索任务、Form value 或 AddOn 内容。

表面画刷里随 variant 与有效状态变化的部分，由 frame 算成 internal 主题变量：`FrameBorderBrush`、`FrameBackground`、`FrameHoverBorderBrush`、`FrameHoverBackground`、`FrameActiveBorderBrush`、`FrameActiveShadow`。

- **取值：** 按当前 `StyleVariant` 和 `EffectiveStatus` 读取 owner 的 Effective Global Token，资源键、owner 解析和无 owner 时的回落都与 `OwnerTokenResource` 相同。资源、作用域、主题变体或 owner 变化时随之刷新。
- **投射：** `InputControlFrameTheme` 只用 variant 伪类加 hover / focus-within / pressed 选择器，把变量投射到 `BorderBrush`、`Background`、`BoxShadow`，不再为每种 variant × status × 交互组合各写一条样式。disabled、附加区和根画刷样式保持不变。
- **定制：** Token、`ThemeConfig.Controls`、`ThemeConfigProvider` 和 `TokenTransitions` 的定制路径与原状态矩阵一致。
- **存储：** 变量是 DirectProperty，由一个 `OwnerTokenSet` 供值：每个 frame 只有一组 owner 订阅，条目在第一次读取时才解析，也不经过 Avalonia 绑定，因此 frame 不会多出 value store 条目。

## 4. 状态模型

状态来源严格分为三类：

| 状态来源 | owner | 说明 |
| --- | --- | --- |
| `NativeValidationStatus` | `DataValidationErrors` | native error 的唯一来源；外部绑定错误和 Form-owned error 共享该通道。 |
| `FormStatus` | Form 集成层 | Form 的 warning、success、validating 和 feedback 投影；Form reset 只清理 Form 自己写入的状态。 |
| `ExplicitStatus` | `AbstractTextInput.Status` | 用户显式的 error/warning 请求；不写入 native validation，也不清除 native error。 |

有效状态优先级为：

```text
Native Error / Form Error
    > Form Warning
    > Explicit Warning
    > Explicit Error
    > Default
```

只有最终 `EffectiveStatus=Warning` 时才设置 `:warning`。`FormStatus=Success/Validating` 主要驱动 feedback 和 Form 扩展视觉，不伪造 native error，也不改变显式 error/warning 的优先级。`Status=Error` 不能覆盖或伪造 `DataValidationErrors`；native error 出现时，warning、success 或显式状态只能作为被遮蔽的低优先级来源保留。

## 5. 输入表面与变体

`InputControlFrame` 统一表达四种输入表面：

| `StyleVariant` | frame 语义 |
| --- | --- |
| `Outlined` | 边框、圆角、hover/focus shadow 和 CompactSpace 边框折叠。 |
| `Filled` | 填充背景、无独立外框的状态变化和相邻布局折叠；focus 只改变边框与背景，不绘制 focus shadow。 |
| `Borderless` | 透明背景、透明边框、无 focus shadow；适用于嵌入式文本输入。 |
| `Underlined` | 只保留下划线状态，状态色和动效仍由 frame 统一处理；不绘制 focus shadow。 |

`EmbeddedTextBox` 使用 `StyleVariant=Borderless` 表达无 chrome 语义：背景透明、边框透明、`BorderThickness=0`、不绘制 focus shadow，也不重复绘制外部 frame。

焦点表现与 Ant Design 一致，只由 frame 表达：

- focus-within 时 frame 边框切换为状态主色；只有 `Outlined` 叠加 `0 0 0 ControlOutlineWidth` 的 `InputActiveShadow`（Error / Warning 对应 `InputErrorActiveShadow` / `InputWarningActiveShadow`）。focus shadow 的 Setter 必须带 `Outlined` 变体条件，嵌入式输入因此天然拿不到阴影。
- `LineEdit`、`SearchEdit` 和 `TextArea` 的模板将装饰框设为 `Focusable="False"`。点击文字或内边距时，焦点沿视觉树落到编辑器。仅设置 `IsTabStop="False"` 仍允许装饰框获得指针焦点。`AbstractTextInput.OnKeyDown` 只处理来源为编辑器自身的按键，确保附件按钮上的退格或回车不会修改正文。
- Frame 使用内部 `:input-focus-within` 合并宿主与实际子树的键盘焦点。Avalonia 独立维护 `:focus-within`，两者的通知顺序不会重复触发输入框的焦点样式。焦点阴影出现或消失时以透明度过渡，保持轮廓尺寸。
- 日期和时间选择器在弹层打开时向外框提供激活状态。焦点在失焦过渡的首帧前返回，且当前边框、背景和阴影与主题解析出的新目标都相同时，外框结束多余的往返过渡。存在实际视觉差异时保留动画。
- 输入家族在键盘聚焦时不叠加共享焦点描边（`FocusOutlineAdorner`），以下三层都把 `FocusAdorner` 设为空：
  - **宿主**：文本输入、选择器、日期 / 时间选择器、步进输入等的主题；
  - **外框**：`InputControlFrameTheme` 统一设置，所以模板为了接收内边距点击而把外框设为可聚焦时，也不会出现焦点框；
  - **嵌入式输入**：`SelectFilterTextBox`、可编辑 ComboBox 的 `ComboBoxTextBox`。
- 键盘停靠点与 Ant Design 一致：输入本身，以及出现时的清除按钮。
  - `ComboBox`、`NumericUpDown` 等组合控件可让外框接收内边距点击，并通过 `IsTabStop=False` 排除额外停靠点。下拉箭头、数值步进按钮也不作停靠点。日期和时间选择器的外框不参与 Tab 导航，焦点依次进入输入框、可用的第二输入框和可见的清除按钮。
  - 清除按钮 `InputClearIconButton` 可聚焦，Enter / Space 触发，自动化名称由其 ControlTheme setter 绑定 `CommonLangResourceKind.Clear` 语言资源（应用 Style 与本地值可覆盖）。清除按钮在 frame 模板中排在内容之前（DockPanel 顺序），需要“输入 → 清除”顺序的宿主把 frame 设为 `TabNavigation=Local` 并用 `TabIndex` 排序，例如 ComboBox、日期/时间选择器；NumericUpDown 的宿主本身就是 `Local` 分组。
  - `AddOnDecoratedBox` 作为 `Local` 分组时，左附加 presenter 成为最小 `TabIndex` 的分组、右附加成为最大值的分组，附加内容的可聚焦控件按视觉位置排在 frame 内停靠点的前后；宿主内附加（InnerLeftContent / InnerRightContent）的 presenter 在宿主模板中，由宿主按位置分配 `TabIndex`（ComboBox 已分配；日期/时间选择器尚未分配，其内附加排在清除按钮与右附加之后）。
  - 清除后焦点回到输入：宿主在按钮点击前取 `InputClearIconButton.GetFocusReturnMethod()`（按钮有焦点时返回键盘或指针方式），清除后据此聚焦输入，避免按钮隐藏导致焦点丢失。
- focus shadow 绘制在 frame 外侧，宿主不得裁剪它：派生自 `TemplatedControl` 的宿主默认 `ClipToBounds=True`，主题需显式设为 `False`。
- 模板把内层 `AddOnContentPresenter` 作为外层 add-on 内容时，外层可见性跟随内层控件的 `IsVisible`；空的前缀/后缀不保留 margin 和面板间距。

## 6. 组合控件边界

`AddOnDecoratedBox` 是 `InputControlFrame` 的布局扩展。以下派生类型只扩展各自内容，不重新拥有输入表面状态：

- `SearchEditDecoratedBox`：搜索按钮和搜索输入一体化布局。
- `TextAreaDecoratedBox`：多行 padding、scroll viewer 和 resize 布局。
- `SelectAddOnDecoratedBox`、`HierarchicalSelectDecoratedBox`：选择结果、handle、tag 和 popup 入口布局。
- `ButtonSpinnerDecoratedBox`：步进 action、handle 和数值输入布局。

NumericUpDown、Select、ComboBox、TreeSelect、Cascader、DatePicker、TimePicker、SearchEdit、AutoComplete 和 Mentions 等控件可以拥有各自的业务状态和按钮/弹层状态，但其输入表面状态必须投射到同一个 `InputControlFrame` 语义，不得在专用 decorated box、Button 或内部 TextBox 中复制另一套 error/warning/disabled/variant owner。

## 7. Form 与验证数据流

```text
Form.SetValue / user input
        ↓
AbstractTextInput value owner
        ↓
IFormItemAware.ValueChanged

Form validator error
        ↓
Form-owned DataValidationErrors entry
        ↓
NativeValidationStatus
        ↓
InputControlFrame.EffectiveStatus

Form warning/success/validating
        ↓
FormStatus
        ↓
InputControlFrame + FormFeedback
```

Form 不维护与 native validation 并行的 error 真源。Form reset、重新验证和 detach 只能移除 Form 自己写入的 error、`FormStatus`、feedback 订阅和资源，不得清理外部 binding 或业务代码写入的 native error。

## 8. Token、主题和 AOT 边界

- `SharedToken` 和 `InputControlFrameTheme` 提供输入表面共享值。
- `TextBoxToken`、`LineEditToken`、`TextAreaToken` 只提供文本尺寸、padding 和 TextArea resize 等稳定差异。
- 选择、搜索、日期、时间和数值控件的 Own Token 只表达各自业务布局，不复制 frame 的通用边框和状态 Token。
- `InputControlFrame` 是 internal composition control，不新增公共 Semantic Part 或运行时反射入口。
- 新增基类、frame、主题叶子和 Token resource 由 AtomUI Generator 显式注册到主题 asset/descriptor；不使用程序集扫描、字符串类型发现或动态主题 fallback。
- 控件局部 Token scope 允许通过控件主题把 `ColorPrimary`、hover 或透明背景等值投射到 frame；这类 selector 只改变 frame 的主题输入，必须继续以 `EffectiveStatus`、focus、hover 和 variant 为条件，不能重新计算或保存状态。

## 9. 兼容性与定制边界

- `TextBox`、`LineEdit`、`TextArea` 及其派生控件继续保留各自的文本编辑、单行、多行和业务布局语义；共有输入状态只能通过 `AbstractTextInput` 与 `InputControlFrame` 的分层契约表达。
- `InputControlFrame`、`AddOnDecoratedBox` 及其专用派生类型属于内部组合实现。它们可以作为稳定 template part 存在，但不作为用户直接依赖的公共 Semantic Part，也不向外暴露内部 `TextPresenter`、`ScrollViewer` 或 NameScope。
- 主题定制通过 `InputControlFrameTheme`、控件主题和 Token resource 完成。专用 decorated box 可以增加布局和业务内容 selector，但不能替换 frame 的 variant、effective status、error、warning、disabled 或 motion owner。
- 输入表面的 root 定制通道是 owner 上的标准 `Background` / `BorderBrush`：宿主模板把它们绑定到 frame 的 internal `HostBorderBrush` / `HostBackground`，`InputControlFrame` 以 `:host-border-brush` / `:host-background` 伪类标记，`InputControlFrameTheme` 在全部状态画刷之后投射到 frame（TextBox / LineEdit / SearchEdit / TextArea / ButtonSpinner / NumericUpDown 与 Select / ComboBox / Cascader / TreeSelect 相同）；定制期间交互态变色让位于根画刷，置空后伪类撤销、恢复状态机；focus 的 `BoxShadow` 反馈作用在独立属性槽。派生装饰盒主题（Select 家族）若在状态样式之后再写 `BorderBrush`，须在其后重新投射。输入主题不在 owner 层携带这两个属性的默认值——owner 值同时是“是否定制”的判定输入，不引入平行定制属性。
- `StyleVariant` 的四种值、`DataValidationErrors` 的 native error 语义、Form-owned error 的清理边界和 `EffectiveStatus` 优先级属于所有输入表面的共同契约；内部模板重组不得引入第二套状态源。
- `InputControlFrame` 的公共协作只依赖稳定属性、绑定和 template part。消费方不得通过运行时反射、程序集扫描或 VisualTree 遍历推断内部输入结构。

## 10. 维护与验证

维护输入控件时必须同时验证：

| 层次 | 验证内容 |
| --- | --- |
| 逻辑层 | 文本值、选择、清除、reveal、count、Form value、native validation、FormStatus 和 viewport metrics。 |
| 鼠标与键盘 | 分别点击文字和内边距，核对键盘焦点与按键来源。全选、退格后检查编辑器文本、表单校验和提交结果。Browser 还需核对画布与隐藏输入元素，单看 DOM 值可能漏掉旧值提交。 |
| frame 层 | 四种 `StyleVariant`、EffectiveStatus 优先级、hover/focus/pressed/disabled、CompactSpace、motion 和 Light/Dark 主题。 |
| 组合层 | AddOn、搜索按钮、handle、tag、popup、resize 和内部内容布局不重复绘制 frame。 |
| 生命周期 | template reapply 负责旧 part、模板事件和模板 binding 的替换；logical attach/detach 负责外部 owner、Form feedback、popup 和窗口级订阅的获取与释放；Form reset 只清理 Form-owned 状态。 |
| AOT/文档 | generator registration、主题 asset、Semantic Part 边界、overview/implementation/token/changelog 术语一致。 |

具体控件文档只描述本控件的业务状态和专用模板；当它引用输入表面、状态优先级、Form error 或 Token 共享规则时，以本文档为唯一共享定义。

关联文档：

- [Data Entry 控件入口](overview.md)
- [LineEdit 桌面版架构设计](line-edit/overview.md) / [实现原理](line-edit/implementation.md) / [Token 设计](line-edit/token.md)
- [SearchEdit 桌面版架构设计](search-edit/overview.md) / [实现原理](search-edit/implementation.md)
- [AutoComplete 桌面版架构设计](auto-complete/overview.md) / [实现原理](auto-complete/implementation.md)
- [Mentions 桌面版架构设计](mentions/overview.md) / [实现原理](mentions/implementation.md) / [Token 设计](mentions/token.md)
- [NumericUpDown 桌面版架构设计](numeric-up-down/overview.md) / [实现原理](numeric-up-down/implementation.md) / [Token 设计](numeric-up-down/token.md)
- [Select 桌面版架构设计](select/overview.md) / [实现原理](select/implementation.md) / [Token 设计](select/token.md)
- [TreeSelect 桌面版架构设计](tree-select/overview.md) / [实现原理](tree-select/implementation.md) / [Token 设计](tree-select/token.md)
- [Cascader 桌面版架构设计](cascader/overview.md) / [实现原理](cascader/implementation.md) / [Token 设计](cascader/token.md)
- [DatePicker 桌面版架构设计](date-picker/overview.md) / [实现原理](date-picker/implementation.md) / [Token 设计](date-picker/token.md)
- [TimePicker 桌面版架构设计](time-picker/overview.md) / [实现原理](time-picker/implementation.md) / [Token 设计](time-picker/token.md)
- [Form 桌面版架构设计](form/overview.md) / [实现原理](form/implementation.md)
- [OtpLineEdit 桌面版架构设计](otp-line-edit/overview.md) / [实现原理](otp-line-edit/implementation.md) / [Token 设计](otp-line-edit/token.md)
