# NumericUpDown 桌面版实现原理

本文档描述 NumericUpDown 桌面版的内部数值同步、string mode、模板切换、ButtonSpinner 接入和 Form / CompactSpace 集成。共享输入分层见 [输入控件共享架构设计](../input-control-architecture-design.md)，公共设计与 API 契约见 [NumericUpDown 桌面版架构设计](overview.md)，Token 语义见 [NumericUpDown Token 设计](token.md)，变化记录见 [NumericUpDown Changelog](changelog.md)，Semantic Part 契约见 [NumericUpDown Semantic Part 契约](semantic-part.md)。

## 1. 实现定位

NumericUpDown 的实现基于 Avalonia `NumericUpDown`，AtomUI 通过 `InputControlFrame` / `ButtonSpinner` 负责输入表面、Addon、浮动 Handle、清除按钮、string mode、Form、CompactSpace 和 spinner 展示模式。实现文档聚焦状态同步和模板接入，不重新说明 Avalonia 基类的数值算法。

## 2. 源码文件结构

主要源码：

- `src/AtomUI.Controls/Input/AbstractNumericUpDown.cs` 管理文本、数值、精度、转换器、校验和 Form 契约。
- `src/AtomUI.Desktop.Controls/NumericUpDown/NumericUpDown.cs` 管理桌面属性、清除按钮、键盘入口和 CompactSpace。
- `src/AtomUI.Desktop.Controls/NumericUpDown/NumericUpDown.SemanticParts.cs`：Semantic Part 声明（`root`、`prefix`、`input`、`suffix`、`suffixGroup`、`clear`）。
- `src/AtomUI.Desktop.Controls/NumericUpDown/NumericUpDownInputPanel.cs`：在步进柄留出的视口内分配编辑器和前后缀的空间。
- `src/AtomUI.Desktop.Controls/NumericUpDown/NumericUpDownSpinner.cs`：internal Spinner 子控件，复用 ButtonSpinner 的数值步进语义并承载 NumericUpDown 专用 inline 模板。
- `src/AtomUI.Desktop.Controls/NumericUpDown/NumericUpDownToken.cs`：NumericUpDown Token scope。
- `src/AtomUI.Desktop.Controls/NumericUpDown/Themes/NumericUpDownTheme.axaml`：两种模式共用的外层模板与状态样式。
- `src/AtomUI.Desktop.Controls/NumericUpDown/Themes/NumericUpDownSpinnerTheme.axaml`：NumericUpDownSpinner 的 inline 模板、分隔线、加减按钮和按钮状态视觉。
- `src/AtomUI.Desktop.Controls/ButtonSpinner/ButtonSpinner.cs`：输入壳体和 spin 入口。
- `src/AtomUI.Desktop.Controls/ButtonSpinner/ButtonSpinnerDecoratedBox.cs`：在 shared frame 上扩展浮动 Handle、Addon、CompactSpace 和 spinner 布局。
- `src/AtomUI.Desktop.Controls/ButtonSpinner/ButtonSpinnerHandle.cs`：Handle 按钮和上下箭头。
- `src/AtomUI.Desktop.Controls/Input/TextBox.cs`：文本编辑器。
- `src/AtomUI.Desktop.Controls/Input/InputClearIconButton.cs`：清除按钮。

## 3. 核心类职责

`NumericUpDown` 负责把 Avalonia 数值模型与 AtomUI 输入体系连接起来。它不复制 ButtonSpinner、TextBox 或 AddOnDecoratedBox 的视觉状态 selector。

`ButtonSpinner` 是 NumericUpDown 的输入组合边界，复用 `InputControlFrame` 的外观和 `EffectiveStatus`，负责外部 AddOn、内部内容、浮动 Handle 和 spin 入口；它不重新声明 variant/status/error/warning/disabled。

`NumericUpDownSpinner` 是 NumericUpDown 专用的 internal 子控件。它以 `ButtonSpinner` 为基础主题，在 `IsButtonSpinnerFloatable=False` 时提供 inline 三段式模板，并在自己的主题中维护 `PART_DecreaseButton`、`PART_IncreaseButton` 的视觉。NumericUpDown 父主题只传递属性和内容，不进入该子控件的模板内部。

`EmbeddedTextBox#PART_TextBox` 负责单行文本编辑。`NumericUpDownEditorTheme` 只在宿主主题内部生效，继承嵌入式编辑器的排版、选区、光标和滚动设置。模板保留 ScrollViewer、占位文本、选区图层和 TextPresenter。外框、前后缀、清除入口与校验外观只由 NumericUpDown 和 ButtonSpinner 提供，避免每个编辑器重复创建一层输入外框和一组附件。

## 4. 状态与数据流

数值同步流：

```text
TextBox text input
      ↓
NumericUpDown Text / TextConverter / ParsingNumberStyle
      ↓
Value
      ↓
FormatString / NumberFormat / TextConverter
      ↓
display Text
```

String mode 同步流：

```text
IsStringMode=true
  Text changed        → StringValue = raw text
  StringValue changed → Text = raw text, Value = parsed decimal? or null
  External value/spin → StringValue = raw decimal text
```

输入壳体状态：

- `SizeType` 使用 `CustomizableSizeType`，通过 `ButtonSpinner` 决定外框尺寸和手柄布局。
- `IsCustomFontSize` 控制宿主是否采用预设字号。内层编辑器始终使用 `Custom` 并绑定宿主字体。
- `StyleVariant`、`Status`、`FormStatus` 和 native validation 由 NumericUpDown 的输入适配层归一后传递给 `InputControlFrame`，再由 `ButtonSpinner` 和 Handle 消费；NumericUpDown 不另建一套与 shared frame 并行的输入表面状态源。
- `ShowButtonSpinner` 传递给 `ButtonSpinner.IsButtonSpinnerVisible`；默认输入模式由它控制浮动 Handle，spinner 模式由它控制左右 action 段。
- `Mode` 只驱动模板选择和模式专用 part 接入，不参与数值状态计算。
- CompactSpace 状态只作为输入壳体集成状态，不形成公开 API。

## 5. 生命周期与模板接入

外层主题在 `PART_Spinner` 的内容中声明前缀、后缀和编辑器。`PART_TextBox` 是数值编辑所需的文本框，`PART_Spinner` 提供步进入口，`PART_ClearButton` 是可选的按钮。模板更换时，宿主先解除旧按钮的 Click，再由基类接入新编辑器和 spinner。Tab 顺序在宿主的局部分组内固定为编辑器、可见的清除按钮。按钮图标、可见性、左右内容及其模板均由 AXAML 绑定。

仅当 `Mode=Spinner` 且 `ShowButtonSpinner=true` 时切换内部 spinner 模板。两侧按钮由 `ButtonSpinner` 管理。若更换外框使同一编辑器暂时脱离视觉树，布局完成时只在焦点仍空缺的情况下恢复编辑器和选区。完整替换宿主模板时，部件实例可以变化。语义部件的路径见 [Semantic Part 契约](semantic-part.md)。

## 6. 交互与事件处理

步进行为沿 Avalonia 基类的 `OnSpin` / `DoIncrement` / `DoDecrement` 语义更新 `Value`，并遵守 `Minimum`、`Maximum`、`Increment`、`IsReadOnly` 与 `AllowSpin`。

`IsKeyboardEnabled=false` 只拦截 `Up`、`Down`、`PageUp` 和 `PageDown` 的步进行为，不改变普通文本输入、焦点和鼠标行为。

清除按钮只在 `IsClearButtonEnabled=true`、`IsReadOnly=false` 且 `Text` 非空时显示。按钮和 Form 重置都清除编辑状态，即使数值已经为空。

`Mode=Spinner` 下左右按钮点击继续进入统一 spin 语义，不在 NumericUpDown 内直接执行 `Value += Increment` 或 `Value -= Increment`。

## 7. 内部算法与关键流程

### 7.1 String Mode

桌面普通数字沿用原生输入路径。字符串模式、固定精度或派生类的提交策略启用时，编辑来源决定写回方向。

| 来源 | 数值和显示 |
| --- | --- |
| 编辑文本 | 保留原文，解析成功才更新数值。未完成的输入保留上一次有效值。 |
| 外部字符串 | 原文替换当前内容，解析或范围检查失败时数值为空。 |
| Enter 或失焦 | 执行范围检查和精度舍入，字符串模式仍显示原文。 |
| 外部数值或步进 | 按当前区域生成数值文本。格式化输出不会再次作为用户输入解析。 |

应用转换器优先于默认解析。编辑策略在需要时安装适配器，让原生失焦处理复用已接受的数值。退出策略时恢复最近一次指定的应用转换器。转换错误按对象身份加入和移出 `DataValidationErrors`，外部错误独立保留。Form 通知由实际数值变化触发。

### 7.2 浮动 Handle

浮动 Handle 由 `ButtonSpinnerDecoratedBox` 控制：

- normal 状态默认隐藏。
- pointer hover 输入壳体时显示。
- 显示时通过 `HandleOpacity` 和 `HandleOffset` 动画进入，不改变控件整体布局尺寸。
- 仅在有效启用、显示 Handle、允许浮动且 hover 时产生侧内容偏移；关闭 Handle 或离开该状态时，目标偏移归零。
- 偏移按 Handle 宽度扣除已有内容 padding，并保留半个侧 padding 作为间距；不能仅按 padding 倍数推导，以免小尺寸或自定义 Handle 宽度时重叠。
- 禁用时取消悬停偏移，并按手柄显示开关保留禁用外观。

`NumericUpDownInputPanel` 按模板顺序测量前缀、后缀和编辑器。前缀从左侧分配，后缀靠右，编辑器占据两者之间的剩余宽度。只有非空槽位参与间距计算。`ButtonSpinnerContentViewport` 使用外框动画的当前左右偏移量，限制到可用宽度并按布局缩放舍入，再给编辑器分配剩余空间。后缀与编辑器共享同一排列边界，光标和滚动由实际文本视口管理。

面板挂接时订阅所在外框的属性变化，脱离时解除订阅并释放外框引用。左右位移仅使排列失效，不重测自然宽度，也不启动第二条动画。

### 7.3 Spinner Mode 按需模板

`NumericUpDownSpinnerTheme.BasedOn` 使用真实 `{x:Type ButtonSpinner}` key，生成器按相同 key/TargetType 的
默认导出与类型条件证明基础主题保留。查找保持环境作用域：Application.Resources 中对 ButtonSpinner 主题的替换
仍被派生主题继承；不得为声明依赖而加入会遮蔽该替换的局部 include。content padding、派生模板和控件局部属性优先级保持不变。

Spinner mode 使用独立模板创建三段式结构。左右 action 按钮的宽度通过编译绑定跟随自身实际高度，保持正方形；按钮内 padding 为零，标准尺寸图标在其中居中。分隔线由外层段边框另行占位，不计入按钮本体的正方形尺寸。Small、Middle、Large 和自定义高度均使用同一几何规则，不使用浮动 Handle 的固定宽度或输入横向 padding 决定按钮宽度。

spinner 模式的外层 content frame 必须保持零 padding，避免与左右 action 段和中间输入段自身 padding 叠加，导致控件高度超过输入控件标准高度。

左右按钮 enabled 状态由 `AllowSpin`、`IsEnabled`、`IsReadOnly` 和当前值是否达到 min/max 共同决定。

左右 action 段可见性由 `ShowButtonSpinner` 控制；隐藏时不应占用三段式布局宽度，也不改变中间输入段的数值和文本同步语义。

### 7.4 Form 集成

Form 集成流：

```text
Form.SetValue(decimal?) → NumericUpDown.Value
NumericUpDown.ValueChanged → Form value changed
Form.ClearValue() → NumericUpDown.Value = null
DataValidationErrors → InputControlFrame.EffectiveStatus
Form.ValidateStatus → FormStatus → InputControlFrame + feedback
```

`EditSource` 隔离显示刷新和用户输入。`EditState` 区分已同步、待解析原文与更新后的数值，避免切换模式时重新解析已提交的原文。同值表单回填显式更新编辑状态。Form 不直接使用 `StringValue`。需要提交原始字符串时，由业务层绑定 `StringValue`。

## 8. 资源、性能与 AOT 边界

NumericUpDown 不通过反射访问 ButtonSpinner、TextBox 或 AddOnDecoratedBox 内部状态。跨控件协同通过公开属性、稳定 template part 和接口完成。

`Mode=Input` 是默认路径，必须避免 spinner 模式额外节点和额外按钮事件订阅。共享视觉问题应修在 `InputControlFrameTheme` 或 ButtonSpinner 布局主题层；NumericUpDown 专用的 inline 按钮视觉应修在 NumericUpDownSpinnerTheme 中，不能在 NumericUpDown 主题中复制跨模板 selector。

Token 通过动态资源进入主题。NumericUpDown 不把实例状态、当前值、文本、按钮 enabled 状态或模板切换状态写入 Token。

`IsCustomFontSize` 只参与宿主主题的字号选择，不应引入全局资源、反射访问或跨模板缓存。

## 9. 维护不变量

内部重构必须保持以下不变量：

- `Value`、`Text`、`StringValue` 同步不递归、不丢失 raw text。
- 格式化文本只用于显示，程序赋值和切换显示精度不会提前舍入数值。
- `SizeType=Custom` 以 `Middle` 作为未显式覆盖时的默认视觉基线。
- `IsCustomFontSize=true` 不能被内部 `TextBox` 的 `SizeType` 字体样式覆盖。
- `IsKeyboardEnabled=false` 只影响步进快捷键。
- `Mode=Input` 不承担 spinner 模式成本。
- `Mode=Spinner` 不复制数值增减算法。
- `ShowButtonSpinner=false` 同时隐藏默认输入模式浮动 Handle 和 spinner 模式左右 action 段。
- NumericUpDown 本体不直接订阅 spinner 模式左右按钮事件。
- 清除按钮和 `InnerRightContent` 顺序不变。
- 禁用态保留已启用的手柄，按钮不可操作，文本使用禁用色。
- Filled Handle 背景来自 `FilledHandleBg`。
- CompactSpace 状态传递给输入壳体，不在 NumericUpDown 中另写边框折叠规则。

## 10. 测试与验证

验证范围：

- `IsStringMode` 开关时 `TextConverter` 保存与恢复。
- Large / Middle / Small / Custom 尺寸下 `ButtonSpinner`、内部 `TextBox`、Handle 和 spinner action 对齐。
- `IsCustomFontSize=true` 时用户设置的 `FontSize` 不被内部 `TextBox` 的 `SizeType` 样式覆盖。
- `StringValue`、`Text`、`Value` 的双向同步和高精度 raw text 保留。
- `IsKeyboardEnabled=false` 对方向键和 PageUp / PageDown 的拦截。
- 清除按钮可见性和清除行为。
- Form 设置、读取、清空、native validation error 投射和扩展状态映射。
- CompactSpace 中边框厚度、圆角和位置变化。
- `Mode=Input` 默认视觉树不创建 spinner 左右按钮。
- `Mode=Spinner` 下左右按钮、min/max、disabled、read-only 和 `AllowSpin=false` 状态。
- `ShowButtonSpinner=false` 在 `Mode=Input` 和 `Mode=Spinner` 两种模板中都能隐藏步进入口，并支持运行时切换。
- 模板切换后新 part 重新接入，旧 part 事件解绑。
- 文档改动运行 `git diff --check`。
