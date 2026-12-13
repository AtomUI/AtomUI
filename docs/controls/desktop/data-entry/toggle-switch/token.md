# ToggleSwitch Token 设计

本文档定义 `AtomUI.Desktop.Controls.ToggleSwitchToken` 的专属语义、分类、使用范围和兼容边界。控件 Token 的通用分层、命名、计算、Theme Variables 边界和预设色规则见 [AtomUI 控件 Token 设计规范](../../../../engineering/development/control-token-guidelines.md)。ToggleSwitch 整体架构见 [ToggleSwitch 桌面版架构设计](overview.md)，内部实现原理见 [ToggleSwitch 桌面版实现原理](implementation.md)，设计和契约变化记录见 [ToggleSwitch Changelog](changelog.md)。

## 1. 定位

ToggleSwitchToken 是 ToggleSwitch 的控件级 Token scope，描述轨道尺寸、把手尺寸、内容边距、图标尺寸、开关颜色、禁用透明度、内容字体、把手阴影和加载指示。

ToggleSwitchToken 不承载以下状态：

- `IsChecked`、`IsLoading`、`IsPressed`、`IsPointerOver`、`IsEnabled` 等实例状态。
- `OnContent`、`OffContent` 或内容模板。
- Form value、校验状态或业务异步状态。
- 当前把手位置、内容偏移、加载旋转角度或动画运行状态。

## 2. Token 分类

### 2.1 轨道尺寸 Token

- `TrackHeight`
- `TrackHeightSM`
- `TrackMinWidth`
- `TrackMinWidthSM`
- `TrackPadding`

`TrackPadding` 是把手与左右端点的水平距离。垂直居中使用实际轨道高度和把手高度。`TrackCornerRadius` 与 `HandleCornerRadius` 支持分别调整轨道和把手形状。

| 设计语言 | 普通高度 | 小号高度 |
| --- | --- | --- |
| Ant Design | 字号乘相对行高 | 控件高度的一半 |
| PrimeNG | Aura 和 Nora 为 22 DIP，Lara 为 24 DIP | 18 DIP，配 10 DIP 把手 |
| Shadcn | 字号乘相对行高 | 控件高度的一半与普通高度减 2 DIP 中的较小值，避免大表单行高让小号开关超过普通档 |

`AbstractToggleSwitch` 另公开同名的 owner 级属性 `TrackHeight`、`TrackMinWidth`、`TrackPadding`、`KnobSize`（对应 antd
Switch `ComponentToken` 的 `trackHeight` / `trackMinWidth` / `trackPadding` / `handleSize`）：Token 提供默认值与主题
分支，公开属性是 Semantic Style 的定制入口，二者同名但职责分层，参见
[ToggleSwitch Semantic Part 契约](semantic-part.md)。

### 2.2 把手 Token

- `HandleBg`
- `HandleCheckedBg`
- `HandleHoverBg` 和 `HandleCheckedHoverBg`
- `HandleShadow`
- `HandleSize`
- `HandleSizeSM`
- `EnableHandlePressStretch`

这些 Token 控制把手背景、阴影和普通/小号尺寸。`HandleCheckedBg` 是选中（`IsChecked=True`）时的把手背景，
默认等于 `HandleBg`，包括显式设置的 `HandleBg`。PrimeNG noir 暗色可通过此 Token 为近白轨道配置深色把手。

`EnableHandlePressStretch` 默认开启。按下时，把手朝轨道内侧横向伸展，可见内容同步让位。Shadcn 各套主题关闭该反馈，
按住时把手维持原始尺寸，可见内容保持原位。此 Token 对所有尺寸档生效，选中状态变化时仍按主题动效滑动。

### 2.3 内容边距 Token

- `InnerMinMargin`
- `InnerMaxMargin`
- `InnerMinMarginSM`
- `InnerMaxMarginSM`

这些 Token 控制 on/off 内容在轨道内与把手之间的可用空间。控件测量会把内容最大宽度与这组边距合并，确保文本或图标内容不与把手重叠。

### 2.4 图标和字体 Token

- `ContentIconSize`
- `ContentIconSizeSM`
- `ExtraInfoFontSize`
- `ExtraInfoFontSizeSM`

这些 Token 用于内部文字和图标内容。`OnContent` / `OffContent` 为 `PathIcon` 或 `Icon` 时，主题提供图标的默认宽高和前景色，图标本地值与绑定优先。

### 2.5 状态颜色和透明度 Token

- `SwitchColor`
- `TrackBg`
- `TrackHoverBg`
- `TrackCheckedBg`
- `TrackCheckedHoverBg`
- `TrackBorderColor`、`TrackCheckedBorderColor`、`TrackBorderThickness`
- `UncheckedContentColor`
- `SwitchDisabledOpacity`
- `OffStateLoadIndicatorColor`

`SwitchColor` 用于开启时的加载指示，也是 `TrackCheckedBg` 的默认来源。`TrackCheckedBg` 和 `TrackCheckedHoverBg` 分别用于开启和开启时悬停的轨道。`TrackBg` 与 `TrackHoverBg` 分别用于关闭和关闭时悬停的轨道。`SwitchDisabledOpacity` 用于禁用和加载状态的整体透明度。`OffStateLoadIndicatorColor` 用于关闭时的加载指示。

`null` 沿用关闭态颜色。关闭内容使用 `UncheckedContentColor`，开启内容使用有效的 `ColorTextLightSolid`。Nora 的内描边随选中状态切换，悬停时保持轨道底色。

Shadcn 的关闭轨道从次级文字色派生。浅色使用较深的关闭轨道衬托白色把手，悬停时再加深。深色将次级文字色与容器底色混合，悬停时略提亮。中性深色的开启轨道使用较柔和的亮度，轨道内容使用亮色前景。

### 2.6 加载动画 Token

- `LoadingAnimationDuration`

该 Token 控制 `SwitchKnob` loading arc 的旋转周期。它不表达当前旋转角度或动画是否运行。

仅加载时，根主题为把手提供有效的 `LineWidth` 和 `LoadingAnimationDuration`。加载弧与把手一起受根控件的 `SwitchDisabledOpacity` 影响。

## 3. 控件专项模型中的 Token 使用

`ToggleSwitchTheme` 直接把当前 Token 映射到轨道、把手和标签。基础 Setter 提供普通档，`Small` 选择器同时替换轨道、把手、内边距、文字和图标尺寸。`Custom` 保留未覆盖的基础值。切换设计语言时，模板通过当前作用域重新获得这些值。

## 4. 控件家族影响

ToggleSwitchToken 直接影响：

- `ToggleSwitchTheme.axaml`
- `SwitchKnobTheme.axaml` 中从 `KnobBoxShadow` 派生的默认阴影
- `AbstractToggleSwitch` 的测量、布局和渲染结果
- `SwitchKnob` 的把手绘制和 loading animation
- Gallery ToggleSwitch 示例和 token.md 语义说明

ToggleSwitchToken 不影响 Checkbox、Radio、Segmented、Button 或 Select。这些控件有独立状态选择模型和 Token。

## 5. 兼容性要求

ToggleSwitchToken 属于 ToggleSwitch 主题契约。`ToggleSwitchToken` 是公开类，主题算法的控件阶段会直接写它的属性，因此类型本身、生成的 `ToggleSwitchTokenKind`、AXAML resource 使用点和 token.md 语义说明已经形成稳定依赖。

Token 变更要求：

- 不擅自重命名、删除或迁移既有 Token。
- 不把 `IsChecked`、`IsLoading`、`IsPressed`、内容实例或 Form 值迁移为 Token。
- 不新增未经授权的 `Custom` 专属 Token 组。
- 分别保留开、关的悬停色，允许语言预设让悬停色与静止色相同。
- 调整尺寸 Token 时必须同时验证内容测量、把手位置、loading arc 和 Gallery 示例。
- 需要破坏性变更时，必须先说明影响范围并获得授权。

## 6. 验证策略

| 改动类型 | 验证要求 |
| --- | --- |
| 修改轨道尺寸 Token | 验证普通、小号和 Custom 默认尺寸下高度、最小宽度、hit test 和轨道绘制。 |
| 修改把手 Token | 验证把手位置、按下拉伸、loading arc 居中和 checked/unchecked 两端对齐。 |
| 修改内容边距 Token | 验证文字、图标、较长 on/off 内容和小号内容不与把手重叠。 |
| 修改图标或字体 Token | 验证 text content、PathIcon、Icon 的字号、尺寸和前景色同步。 |
| 修改状态颜色或透明度 Token | 验证 checked、unchecked、hover、disabled、loading 和 loading indicator 颜色。 |
| 修改加载动画 Token | 验证 loading animation 周期、attach/detach 取消和停止 loading 状态。 |
| 删除或重命名 Token | 默认不允许；如获授权，需同步 AXAML 引用、生成文件、Token 类型、生成数据和 控件文档。 |
| 文档改动 | 运行 `git diff --check`，检查文档链接存在。 |
