# NumericUpDown Token 设计

本文档定义 `AtomUI.Desktop.Controls.NumericUpDownToken` 的 NumericUpDown 专属语义、分类、使用范围和兼容边界。共享输入表面分层见 [输入控件共享架构设计](../input-control-architecture-design.md)，控件 Token 的通用分层、命名、计算、Theme Variables 边界和预设色规则见 [AtomUI 控件 Token 设计规范](../../../../engineering/development/control-token-guidelines.md)。NumericUpDown 整体架构见 [NumericUpDown 桌面版架构设计](overview.md)，内部实现原理见 [NumericUpDown 桌面版实现原理](implementation.md)，设计和契约变化记录见 [NumericUpDown Changelog](changelog.md)。

## 1. Scope 与边界

`NumericUpDownToken` 与 `ButtonSpinnerToken` 继承 `AbstractButtonSpinnerToken`。它们的 Own 值由各自的控件取值规则按该终端的有效
Global Token 给出（Ant Design 以共享辅助类 `ButtonSpinnerTokenCalculator` 复用抽象层的取值规则）；`Controls[ButtonSpinner]` 不改变 NumericUpDown 的步进柄，NumericUpDown 的配置也不改变独立 ButtonSpinner。

## 2. Own Token

- `HandleWidth`、`HandleIconSize`：浮动步进柄的自动宽度下限与上下箭头尺寸。
- `HandleBg`、`FilledHandleBg`、`HandleHoverBg`、`HandleActiveBg`、`HandleIconColor`、`HandleHoverColor`、`HandlePressedColor`、`HandleBorderColor`：正常、Filled、悬停、按下、图标与边框视觉。
- `FilledHandleBg` 根据该终端的有效 `HandleBg` 派生；显式给出的 `HandleBg` 在推导之前冻结，派生值随之跟随。

- `InputFontSizeSM`：Small 字号，默认等于 `FontSize`（与 antd 一致：小号输入框不缩小字号）；PrimeNG 取 `FontSizeSM`。

NumericUpDown 只有 Small 一个 `InputFontSize*` Own Token，也没有承诺默认控件宽度。已有 `ButtonSpinner.ControlWidth` 仍为 Reserved，
不向新终端复制这个无消费者字段。

### 轮廓范围与时机

`OutlineEdges` 选择 `All` 或 `Bottom`。各边按 `BorderThickness` 占位，厚度为零的边不绘制。
`OutlineVisibility` 默认使用 `Always`。选择 `WhenActive` 时，仅启用状态下聚焦、按下、警告和错误显示轮廓。
`WhenHoveredOrActive` 还会在指针悬停时显示。隐藏轮廓时填充背景延伸至边缘。
显式画刷和状态色仅用于可见边线，焦点阴影单独配置。上述两项只作用于 `Outlined`，不改变 `Underlined`。

Ant Design 和 PrimeNG 使用 `All`、`Always`。Shadcn 的 Luma 和 Rhea 使用 `All`、`WhenActive`，Sera 使用 `Bottom`、`Always`。
旧 `IsOutlineBottomOnly` 的真、假值分别映射到 `Bottom`、`All`，旧 `IsOutlineBorderTransparent` 的真、假值分别映射到 `WhenActive`、`Always`。
两个维度可以单独覆盖，移除局部配置后恢复父级值。

```csharp
var config = new ControlThemeConfigBuilder()
    .WithToken("OutlineEdges", "Bottom")
    .WithToken("OutlineVisibility", "WhenActive")
    .WithToken("BorderThickness", "2")
    .Build();
```

## 3. 输入与步进柄

输入框、frame、禁用/错误/警告、focus shadow 与动效读取 NumericUpDown 的有效 Global Token。共享柄的具体样式输入由终端
AXAML 设置；嵌套的 IconButton 仍保留独立身份，宿主明确控制柄图标几何与状态色。

内嵌 `EmbeddedTextBox` 保持 `SizeType=Custom`、无额外 chrome，字号由 NumericUpDown 提供：Small 使用 `InputFontSizeSM`（默认等于
`FontSize`），Middle 使用 `FontSize`（默认14），Large 使用 `FontSizeLG`（默认16）。`IsCustomFontSize` 与调用方显式字号仍可接管。内部编辑器不再把
宿主默认的 `IsCustomFontSize=false` 传回自己的 Custom 分支并覆盖宿主的大号字号。

`Mode=Spinner` 的加减按钮使用普通 `IconSize`，不使用浮动柄的 `HandleIconSize` 或 `HandleWidth`；分隔线、悬停与按下分别使用
该 NumericUpDown 的 `HandleBorderColor`、`HandleHoverColor`、`HandleActiveBg`。现有尺寸、内容避让与滚动行为不变。

## 4. 兼容与验证

原先以 `Controls[ButtonSpinner]` 定制 NumericUpDown 步进柄的配置应移到 `Controls[NumericUpDown]`，字段名称不变。
验证覆盖真实悬停显示的浮动柄、inline Spinner、三档字号、显式派生基值和两身份隔离；不把读取成功当成视觉效果。
