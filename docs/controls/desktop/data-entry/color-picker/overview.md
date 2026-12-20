# ColorPicker 桌面版架构设计

本文档定义 `ColorPicker` 桌面版的最新设计定位、公共契约、状态模型、视觉主题关系和兼容边界。通用控件研发约束见 [控件研发标准](../../../../engineering/development/control-development-guidelines.md)，内部实现原理见 [ColorPicker 桌面版实现原理](implementation.md)，ColorPicker Token 的专项设计见 [ColorPicker Token 设计](token.md)，设计和契约变化记录见 [ColorPicker Changelog](changelog.md)。

纯色与渐变选择器通过 `IsNeedConfirm` 控制显式确认：面板编辑候选值，宿主 `Value` 保存提交值。完整模式矩阵、事件、取消及宿主边界见 [ColorPicker 确认与取消设计](confirmation-design.md)。

该控件的 Popup 钉住打开属于共享弹层契约，详见 [Popup 钉住打开设计](../../other/popup/popup-pinned-open-design.md)。`AbstractColorPicker` 提供 public `IsPopupPinnedOpen`：设置为 true 时保持 picker open state 并 relay 到 color panel Popup，使 Gallery 语义预览等场景可以持续展示 `popup.root` 部件；设置为 false 时只解除关闭拦截。控件卸载、锚点失效、TopLevel 改变和模板重建仍按共享生命周期规则清理。

ColorPicker 与 GradientColorPicker 各自公开 5 个 Semantic Part（`root`、`body`、`content`、`description`、`popup.root`），与上游 ColorPicker 的公开语义 API 逐一对齐；完整 Part 表、Selector 用法与定制边界见 [ColorPicker Semantic Part 契约](semantic-part.md)。

## 1. 控件定位

| 项 | 值 |
| --- | --- |
| NuGet 包 | `AtomUI.Desktop.Controls.ColorPicker` |
| .NET 命名空间 | `AtomUI.Desktop.Controls` |
| AXAML 命名空间 | `https://atomui.net` |
| Gallery 页面 | `controlgallery/AtomUIGallery/ShowCases/DataEntry/ColorPicker` |
| 控件状态 | Stable |

ColorPicker 是 AtomUI 桌面控件体系中的颜色选择控件，用于选择纯色、透明度、预设色和渐变色。

ColorPicker 不负责通用绘图编辑器或业务调色板持久化协议。这些职责应由业务层、组合控件或更专用的 AtomUI 控件承担。

主要源码入口：

- `src/AtomUI.Desktop.Controls.ColorPicker`

## 2. 设计语言

Ant Design、PrimeNG 的 Aura、Lara、Nora 和 Shadcn 的 Vega、Nova、Maia、Lyra、Mira、Luma、Sera、Rhea 共用同一套颜色编辑和提交规则。切换浅色、深色与密度时，主题控制边框、文字、间距和动效，用户选择的颜色和渐变方向保持不变。

输入行的格式选择器、通道编辑器和透明度框使用同一行高和间距。Shadcn 的 Luma、Rhea 使用透明描边和填充背景，Sera 只画底边。数字框与 HEX 文本框分别从 NumericUpDown 和 LineEdit 的主题取得这些值。

## 3. API 与契约模型

纯色和渐变选择器的 `PopupHostMode` 均默认使用 `Overlay`。设置 `Native` 请求平台弹窗，平台不支持时回退至覆盖层。

| 入口 | 值和职责 |
| --- | --- |
| `ColorPicker` | `Color?`，支持即时写回、关闭写回和确认。 |
| `GradientColorPicker` | `LinearGradientBrush?`，支持即时写回和确认。 |
| `ColorPickerView` | 独立编辑 `Color`，默认白色。指针、键盘、输入框和色板均更新双向绑定的 `Value`。 |
| `GradientColorPickerView` | 独立编辑线性渐变，`Value` 默认双向绑定。选中色标后可拖动或按 Delete 删除，至少保留一个色标。 |

选择器和独立面板的 `Value` 默认双向绑定。提供 `DefaultValue` 的控件只在初始化且未设置 `Value` 时采用默认值。显式或绑定提供的 null 表示空选择。清空之后重新挂载或重新应用模板会保留空值。两类选择器和独立面板的 `SpectrumAxes` 使用 `ColorSpectrumComponents`，默认采用 `SaturationValue`，横轴为饱和度，纵轴为明度。两种面板均支持六种轴排列，第三通道滑杆跟随轴选择。隐藏格式选择器时仍使用指定的 `Format`。

`TextFormatter` 是可绑定的实例属性。纯色回调接收 `Color`，渐变回调接收整支 `LinearGradientBrush`，第二个参数都是当前 `ColorFormat`。渐变回调返回完整文字，选择器不再添加分隔符或高亮单个色标。设为 `null` 恢复内置格式和色标高亮。

`GradientColorPicker` 挂载期间，直接修改 `Value` 的色标颜色、位置，增删色标或替换 `GradientStops` 都会同步更新预览和文字。外部修改已提交的渐变时，已打开的编辑面板会按最新值重建草稿。卸载后选择器解除订阅，重新挂载时读取当前值。

```csharp
picker.IsTextVisible = true;
picker.TextFormatter = static (color, _) => color.ToString();
gradientPicker.IsTextVisible = true;
gradientPicker.TextFormatter = static (brush, _) => string.Join(" → ", brush.GradientStops.Select(stop => stop.Color));
gradientPicker.SpectrumAxes = ColorSpectrumComponents.HueSaturation;
```

`IsClearButtonEnabled` 控制纯色和渐变面板的清除按钮，默认关闭。宿主将开关传给弹层中的面板，独立使用面板时也可以直接设置。

`ColorPicker.Value` 和 `GradientColorPicker.Value` 是用户拥有的提交值：纯色选择器使用 `Color?`，渐变选择器使用 `LinearGradientBrush?`。两个 `Value` CLR wrapper 均可公开设置，默认 `TwoWay` 绑定，并接入 Avalonia `DataValidationErrors`。Form clear 和外部绑定写入 `null` 直接清空提交值；面板清除在确认模式下先将候选值置为 `null`，确认后才清空提交值。清空提交值必须由 `Value=null` 驱动文字、色块和 Form 状态，不能只清空视觉。

`AbstractColorPicker.IsNeedConfirm` 是默认值为 `false` 的布尔 Avalonia 属性，由 `ColorPicker` 和 `GradientColorPicker` 共同继承。为 `false` 时保留原有值同步与关闭事件语义；为 `true` 时仅显式确认提交，并优先于纯色选择器的 `ValueSyncStrategy`。`ValueSyncStrategy` 默认 `Immediate`，`OnCompleted` 表示关闭时提交，两者均不是取消策略；渐变选择器不因此增加 `ValueSyncStrategy`。

`ValueChanged` / `GradientValueChanged` 报告提交值变化。确认模式下，面板编辑与取消不触发宿主值事件，确认非空值后 `ValueSelected` 触发一次；确认清空通过值变化事件报告 `null`，保持既有事件参数契约。默认模式保留原有关闭时 `ValueSelected` 的语义。

`StyleVariant` 支持 Outlined、Filled、Borderless 和 Underlined。原生校验错误优先，Form 的提示与调用方设置的 `Status` 分开保存。Filled 使用背景色提示错误或警告，Borderless 始终隐藏描边，Underlined 保留原布局空间并只画一条底线。

稳定 template part：

| Template Part | 类型 | 职责 |
| --- | --- | --- |
| `PART_AlphaInput` | `?` | 承载文本输入、过滤、显示或编辑入口。 |
| `PART_BValueInput` | `?` | 承载文本输入、过滤、显示或编辑入口。 |
| `PART_CheckedMark` | `?` | 稳定模板协作入口，重命名前必须同步主题和实现。 |
| `PART_ClearColor` | `?` | 稳定模板协作入口，重命名前必须同步主题和实现。 |
| `PART_ColorFormatComboBox` | `?` | 稳定模板协作入口，重命名前必须同步主题和实现。 |
| `PART_ColorIndicator` | `?` | 展示指示器、进度、分页或状态反馈。 |
| `PART_ColorPreview` | `?` | 稳定模板协作入口，重命名前必须同步主题和实现。 |
| `PART_ColorPreviewFrame` | `?` | 承载根视觉、边框、背景或尺寸基线。 |
| `PART_ColorText` | `?` | 承载文本输入、过滤、显示或编辑入口。 |
| `PART_ColorTextPanel` | `?` | 承载集合项、布局面板或虚拟化内容。 |
| `PART_DecreaseButton` | `?` | 承载用户触发入口、导航或关闭动作。 |
| `PART_EmptyColorFrame` | `?` | 承载根视觉、边框、背景或尺寸基线。 |
| `PART_Frame` | `?` | 承载根视觉、边框、背景或尺寸基线。 |
| `PART_GValueInput` | `?` | 承载文本输入、过滤、显示或编辑入口。 |
| `PART_GradientColorSlider` | `?` | 稳定模板协作入口，重命名前必须同步主题和实现。 |
| `PART_HValueInput` | `?` | 承载文本输入、过滤、显示或编辑入口。 |
| `PART_HexValueInput` | `?` | 承载文本输入、过滤、显示或编辑入口。 |
| `PART_HsvValuePanel` | `?` | 承载集合项、布局面板或虚拟化内容。 |
| `PART_IncreaseButton` | `?` | 承载用户触发入口、导航或关闭动作。 |
| `PART_InnerEllipse` | `?` | 稳定模板协作入口，重命名前必须同步主题和实现。 |
| `PART_InputTarget` | `?` | 承载文本输入、过滤、显示或编辑入口。 |
| `PART_LayoutRoot` | `?` | 承载根视觉、边框、背景或尺寸基线。 |
| `PART_PaletteGroup` | `?` | 稳定模板协作入口，重命名前必须同步主题和实现。 |
| `PART_Popup` | `?` | 承载弹层宿主、打开关闭或候选内容。 |
| 其他 part | 10 项 | 参见源码和主题文件；维护时按同一生命周期规则检查。 |

控件专属或内部伪类包括 `ColorPickerPseudoClass.FlyoutOpen`、`ColorSliderPseudoClass.DarkSelector`、`ColorSliderPseudoClass.LightSelector`、`ColorSpectrumPseudoClass.DarkSelector`、`ColorSpectrumPseudoClass.LargeSelector`、`ColorSpectrumPseudoClass.LightSelector`、`ColorSpectrumPseudoClass.Pressed`、`DarkSelector=:dark-selector`、`FlyoutOpen=:flyout-open`、`LargeSelector=:large-selector`、`LightSelector=:light-selector`、`Pressed=:pressed`。这些伪类属于主题 selector 可观察契约，不能在未同步主题和 Gallery 的情况下重命名或删除。

### 打开与关闭动效配置

AbstractColorPicker 声明 OpenMotion/CloseMotion，两类颜色选择器继承；普通 Button 不因此新增同名 API。

配置类型均为 `AbstractMotion?`，通过 AddOwner 复用 Popup 的现有属性注册，不启用逻辑树自动继承。未配置时采用本组件主题默认；显式 `null` 禁用对应方向，ClearValue 恢复主题默认，Style/绑定/本地值遵循正常优先级。

配置归属、继承边界与内存门禁见[共享弹层契约](../../../../architecture/systems/motion/popup-motion.md)；设计与源码/Gallery 的符合程度由[验证状态](../../../../architecture/systems/motion/verification.md#弹层组件动效接入状态)单独维护。

**滑轨高度。** `ColorPickerView` 与 `GradientColorPickerView` 提供 `SliderTrackHeight`，可通过实例值、绑定或样式设置。
默认值来自各自的 `ColorPickerSliderTrackSize` Token。清除覆盖值后，恢复当前主题的滑轨高度。

```xml
<atom:ColorPickerView SliderTrackHeight="6" />
```

## 4. 行为与状态模型

ColorPicker 的状态流按以下路径收敛：

```text
Public API / inherited command / item source / user input
  -> 控件实例状态
  -> effective state / pseudo-class / template property
  -> ControlTheme selector / presenter / renderer
  -> Gallery 可观察行为
```

状态维护规则：

- Disabled 或不可交互状态优先屏蔽 pointer、keyboard、motion 和提交类反馈。
- open/close、collection/filter、input/value、motion、visual option 状态由控件实例或明确的数据 owner 推导，不能在 template part 之间双向竞争。
- `IsPickerOpen` 是 picker 的业务打开状态，`Popup.IsOpen` 是物理宿主状态；pinned 期间普通关闭不能改变业务状态，锚点隐藏、detach 或 TopLevel 失效仍可关闭物理宿主，并在有效性恢复后重新打开。
- `Value`、trigger 色块、trigger 文本和 Form 值由宿主提交值派生。确认模式下，picker presenter 的输入与预览由独立候选值派生；候选值不能通过 TwoWay 绑定提前写回宿主。
- 确认模式下，取消、Escape、外点、失焦等普通关闭丢弃草稿；重开从当前提交值重新开始。外部值写入与确认配置变化重置草稿，生命周期结束清理草稿及订阅。钉住弹层中的确认与取消不改变钉住打开契约，详见确认专项设计。
- 模板重套用时必须把 public API 对应状态回放到新的 part、伪类和主题变量。
- 集合、弹层、异步、动效或窗口相关状态必须能处理 reset、close、cancel、detach 和 owner 释放。

## 5. 视觉与主题模型

ColorPicker 的视觉模型由控件模板、ControlTheme、SharedToken 和 ColorPicker Own Token 共同构成。

| 主题文件 | 职责 |
| --- | --- |
| `AbstractColorPickerTheme.axaml` | 提供控件模板、selector、资源绑定和状态视觉。 |
| `ColorBlockTheme.axaml` | 提供控件模板、selector、资源绑定和状态视觉。 |
| `ColorPickerPaletteGroupTheme.axaml` | 提供控件模板、selector、资源绑定和状态视觉。 |
| `ColorPickerTheme.axaml` | 提供控件模板、selector、资源绑定和状态视觉。 |
| `AbstractColorPickerSliderTrackTheme.axaml` | 提供控件模板、selector、资源绑定和状态视觉。 |
| `ColorPickerSliderTrackTheme.axaml` | 提供控件模板、selector、资源绑定和状态视觉。 |
| `ColorSliderTheme.axaml` | 提供控件模板、selector、资源绑定和状态视觉。 |
| `ColorSliderThumbTheme.axaml` | 提供控件模板、selector、资源绑定和状态视觉。 |
| `GradientColorPickerTrackTheme.axaml` | 提供控件模板、selector、资源绑定和状态视觉。 |
| `GradientColorSliderTheme.axaml` | 提供控件模板、selector、资源绑定和状态视觉。 |
| `AbstractColorPickerViewTheme.axaml` | 提供控件模板、selector、资源绑定和状态视觉。 |
| `ColorPickerInput.axaml` | 提供控件模板、selector、资源绑定和状态视觉。 |
| `ColorPickerViewTheme.axaml` | 提供控件模板、selector、资源绑定和状态视觉。 |
| `ColorSpectrumTheme.axaml` | 提供控件模板、selector、资源绑定和状态视觉。 |
| `GradientColorPickerViewTheme.axaml` | 提供控件模板、selector、资源绑定和状态视觉。 |
| `GradientColorPickerTheme.axaml` | 提供控件模板、selector、资源绑定和状态视觉。 |
| `PaletteColorItemTheme.axaml` | 定义集合项、容器项或局部单元的状态视觉。 |

ColorPicker 拥有独立 Control identity；`ColorPickerToken` 只表达 ColorPicker Own Token 语义，不承载 open/close、collection/filter、input/value、motion 或 visual option 运行时状态。Control 级 Global Token 覆盖与 Own Token 通过 `ColorPickerTokenResource` 统一读取。

主题维护规则：

- 不删除或重命名已经稳定的 ControlTheme key、template part、伪类和资源 key。
- 不把可由 AXAML 表达的模板状态迁移为 C# 动态创建视觉。
- 不把 hover、pressed、selected、expanded、loading、filter、popup open 等运行时状态写入 Token。
- Browser 或平台特化主题必须保持同一 API 的语义一致。
- 确认模式的“取消 / 确定”操作区声明在面板 ControlTheme 中，默认模式不占布局空间；原有调色区、预设色、输入区和 trigger 尺寸保持原契约。按钮文案使用控件本地化资源，视觉复用 Button 与 SharedToken。

## 6. 控件家族或集成关系

- 触发器和独立面板各自拥有 ControlTheme 和 Token 身份。运行时创建的面板从宿主接收格式、透明度、清除、色板和动效配置。
- `ColorPickerPalette` 描述一个预设组，`Label`、`IsOpen` 与 `Colors` 分别控制标题、初始展开状态和颜色序列。
- 渐变触发器的色块与编辑轨道都从左到右展示色标，左端对应 0%，右端对应 100%。打开弹层时，色块继续显示已提交的渐变。调用方画刷和提交值保留各自的起点、终点。
- 外部样式通过[语义部件](semantic-part.md)定制触发器及弹层。内部色谱、滑杆和输入框由所属面板维护。

## 7. 兼容性不变量

维护 ColorPicker 时必须保持以下不变量：

- 不擅自新增、删除、重命名或改变 public/protected API、Avalonia 属性、事件和默认值。
- 不破坏 template part、伪类、ControlTheme key、Token 名称和资源 key。
- 不改变 Gallery 已展示的 XAML 用法、默认外观、交互顺序和状态优先级。
- Template part 重新应用、集合替换、弹层关闭、窗口失活和控件 detach 时必须释放旧订阅和资源宿主。
- 不通过隐藏延迟、强制刷新或吞异常掩盖状态同步问题。
- 不引入运行时反射扫描作为 API、Token 或数据路径发现机制。
- 文档只描述当前稳定设计；历史变化记录在 `changelog.md`。

## 8. 专项模型

### 8.1 选择与当前项模型

ColorPicker 的提交值由宿主唯一拥有，打开期间候选值由面板编辑状态唯一拥有；颜色预览与已提交 trigger 分别投影对应状态。纯色、渐变、空值及确认模式的状态转换见 [确认与取消设计](confirmation-design.md)。

### 8.2 弹层与宿主模型

ColorPicker 涉及弹层、窗口或 overlay 宿主时，打开状态、取消事件、定位和宿主释放必须保持一致。重复打开、关闭、窗口失活和 template reapply 都必须释放旧宿主引用。

### 8.3 集合与数据同步模型

ColorPicker 的集合状态必须能处理 source replace、reset、clear 和 container recycle。业务数据对象不应反向持有视觉对象，虚拟化或懒创建路径必须在容器回收时清理旧状态。

### 8.4 动效模型

ColorPicker 弹层遵循其 Popover 承载语义：ZoomBig、MotionDurationMid，原点来自实际 alignment 与箭头 Token 偏移，不把所有标准方位统一为居中 Zoom。颜色面板候选与确认模型独立保留。

共享方向/原点、覆盖优先级与宿主规则见[弹层组件动效架构](../../../../architecture/systems/motion/popup-motion.md)，轨迹与时长由[组件规格矩阵](../../../../architecture/systems/motion/built-in-motion.md#弹层组件选择)统一定义。

### 8.5 视觉选项模型

ColorPicker、GradientColorPicker 和两种公开 View 分别拥有独立 Token 身份。trigger 设置不会隐式覆盖嵌套的公开 View；面板范围通过对应 View 配置。面板中的 NumericUpDown / LineEdit 等公开编辑器保留自身 palette 与动效，View 只明确提供紧凑编辑器字号及输入装配尺寸。字段迁移和默认值见 [Token 设计](token.md)。


ColorPicker 的视觉选项通过 public API 归一为 theme variables、伪类或模板绑定。Token 保存组件语义值，不能保存实例运行时状态或业务色值。

## 9. 文档导航与验证策略

关联文档：

- [ColorPicker 桌面版实现原理](implementation.md)
- [ColorPicker 确认与取消设计](confirmation-design.md)
- [ColorPicker Semantic Part 契约](semantic-part.md)
- [ColorPicker Token 设计](token.md)
- [ColorPicker Changelog](changelog.md)

验证策略：

| 改动类型 | 验证要求 |
| --- | --- |
| 文档改动 | 运行 `git diff --check`，检查相对链接存在。 |
| Public API | 覆盖属性默认值、事件触发、命令和继承语义。 |
| 状态模型 | 覆盖 open/close、collection/filter、input/value、motion、visual option、disabled、hover、pressed、focus 以及控件特有状态。 |
| AXAML/Theme | 检查 template part、伪类、资源 key、Light/Dark 主题和 Browser 主题。 |
| Token | 检查 TokenKey、AXAML token resource、Token 类型、生成数据和 token.md和文档同步。 |
| Gallery | 走查对应 ShowCase 示例和源码片段入口。 |
