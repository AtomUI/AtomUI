# ToggleSwitch 桌面版架构设计

## 1. 控件定位

`AtomUI.Desktop.Controls.ToggleSwitch` 在用户操作时立即更新一个可空布尔值，适合设置页和表单。应用负责保存数据，可在保存期间设置 `IsLoading`。控件通过 `IFormItemAware` 接入表单。

控件来自 `AtomUI.Desktop.Controls` 包。AXAML 命名空间为 `https://atomui.net`。Gallery 示例位于 `ShowCases/DataEntry/ToggleSwitch`。

## 2. 设计语言

三种内置设计语言共用状态模型和默认模板，轨道、把手、内容颜色和反馈由各自的 Token 规则决定。

| 设计语言 | 主要差异 |
| --- | --- |
| Ant Design | 按下时把手向内伸展，当前标签同步让位。 |
| PrimeNG | Aura、Lara、Nora 各有尺寸或配色规则。Nora 使用内描边，悬停时保持轨道底色。 |
| Shadcn | 各样式按自身字高和控件高度确定尺寸。按住时把手保持原宽，切换时仍可滑动。 |

## 3. API 与契约模型

| 入口 | 契约 |
| --- | --- |
| `IsChecked` | 继承 `ToggleButton` 的 `bool?` 值，默认 `false`，支持双向绑定。`true` 显示开，`false` 和 `null` 显示关。 |
| `OnContent`、`OffContent` | 分别接收两个状态的文字、图标或数据对象。对应的 `OnContentTemplate`、`OffContentTemplate` 决定呈现方式。 |
| `IsLoading` | 默认为 `false`。设为 `true` 时显示加载指示并阻止用户激活。`StartLoading()`、`StopLoading()` 使用相同状态，保留绑定和调用方设置的启用条件。 |
| `SizeType` | 默认 `Middle`。`Small` 使用小号值，`Large` 使用普通值，`Custom` 接受实例或样式指定的尺寸。 |
| `TrackHeight`、`TrackMinWidth`、`TrackPadding`、`KnobSize` | 控制轨道自然高度、自然最小宽度、把手水平端距及静止尺寸，单位为 DIP。 |
| `GrooveBackground`、`GrooveBorderBrush`、`GrooveBorderThickness` | 设置轨道填充和内描边。`TrackCornerRadius` 和 `HandleCornerRadius` 分别控制轨道和把手圆角。 |
| `IsMotionEnabled`、`IsVisualFeedbackEnabled` | 分别控制状态过渡和用户激活反馈，默认值来自当前主题。 |

`KnobRenderTransform` 和 `KnobWidthExtension` 决定把手位置与按压宽度。
`OnContentOffset` 和 `OffContentOffset` 是只读的实时位移，包括动画中间帧。
可继承 `ToggleSwitchContentPanel` 定制内容区，保留 `PART_MainContainer` 和两个内容呈现器的名称，
默认主题会自动传入位移。完整替换主题时，需继承默认主题或显式将面板的同名可写属性绑定到宿主。

独立的 `SwitchKnob` 可直接设置 `IsLoading`。作为模板部件时单向绑定宿主，
选中、未选中和不确定状态都由 `ToggleSwitch.IsChecked` 决定。

```xml
<atom:SwitchKnob Name="PART_SwitchKnob"
                 Classes.semantic-indicator="True"
                 IsLoading="{TemplateBinding IsLoading}" />
```

## 4. 行为与状态模型

一次有效激活由 `ToggleButton` 处理选中值、点击事件和命令。设置 `IsThreeState` 后可进入 `null`，表单清空也保留 `null`。此时 `:indeterminate` 和辅助功能的未确定状态仍可观察，轨道、把手、文字和图标统一使用关闭态。

加载、祖先禁用或命令不可执行都会使开关失去有效启用状态。已经按下的手势随之取消，恢复后松手不会补发点击。绑定和表单仍可写入新值。结束加载时重新评估外部 `IsEnabled` 和命令状态。

## 5. 视觉与主题模型

`SwitchTrack` 绘制轨道。内容面板裁剪滑出的标签，把手位于这个裁剪边界之外。圆角未指定时轨道为胶囊形，焦点轮廓跟随轨道。禁用和加载共用整体透明度。加载弧独立于状态过渡，在隐藏、脱离视觉树或应用进入后台时停止播放。

应用可直接设置根控件属性。`ToggleSwitchContentStyle` 同时定制两个标签，`ToggleSwitchIndicatorStyle` 定制把手。使用方式见 [Semantic Part 契约](semantic-part.md)。

## 6. 控件家族或集成关系

`AbstractToggleSwitch` 持有开关值、布局计算和输入契约。桌面类型提供主题配色入口。表单通过 `IsChecked` 读取、写入和清空值，`ValueChanged` 只随该值变化。即时保存、业务校验和失败回退由调用方决定。

## 7. 兼容性不变量

- 保留可空值和已有双向绑定。加载状态不改写调用方的 `IsEnabled`。
- 用户激活与程序赋值分开处理。加载时不触发用户点击或命令。
- 首帧、重新挂载和换模板按当前值定位，后续切换遵循主题动效。
- 完整替换模板时，模板负责安排各层及声明绑定。部件关系见[实现原理](implementation.md)，旧模板迁移见[变更记录](changelog.md)。

## 8. 专项模型

### 内容与尺寸

无内容时使用轨道自然最小宽度。有内容时按两侧较宽的标签加边距计算，避免开关切换引起宽度跳动。显式宽度和父布局约束决定最终宽度。普通字符串按可见字形居中，自定义内容保留自身排版。直接传入的图标使用主题尺寸和前景色，图标上的本地值和绑定优先。

### 自定义把手

`Custom` 未覆盖的属性使用普通尺寸基线。把手按最终轨道高度垂直居中。负的 `TrackPadding` 允许把手越过左右端点，超出轨道的部分不扩大命中区域。

```xml
<atom:ToggleSwitch SizeType="Custom" TrackHeight="14" TrackMinWidth="32"
                   KnobSize="20,20" TrackPadding="-3" IsChecked="True" />
```

## 9. 文档导航与验证策略

| 文档 | 维护内容 |
| --- | --- |
| [实现原理](implementation.md) | 模板结构、状态流、测量、动画和释放时机 |
| [Semantic Part 契约](semantic-part.md) | 公开的定制区域、基数及专用样式用法 |
| [Token 设计](token.md) | 尺寸、调色、描边和动效的取值规则 |
| [变更记录](changelog.md) | 破坏性变更与迁移方式 |

验证时覆盖三种内置设计语言的全部预设、明暗外观及标准和紧凑密度。专项检查值绑定、命令次数、输入中断、主题切换、文本与图标、布局边界、回收和 Gallery 真实示例。
