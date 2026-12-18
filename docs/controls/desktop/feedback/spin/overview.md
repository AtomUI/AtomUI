# Spin 桌面版架构设计

## 1. 控件定位

在 `AtomUI.Desktop.Controls` 中，`Spin` 让内容留在原位，并在其上方显示加载反馈。
只需要加载图形时使用 `SpinIndicator`。调用方负责启动、取消和完成业务任务。

## 2. 设计语言

Ant Design、PrimeNG 和 Shadcn 共用控件与模板，分别提供尺寸、主色和遮罩色。
切换明暗、风格或紧凑密度时，未覆盖的值随当前主题更新。加载指示器的默认周期始终为 1.2 秒。
PrimeNG Nora 采用即时状态过渡，加载指示器仍会持续旋转。

## 3. API 与契约模型

| 入口 | 用法与默认行为 |
| --- | --- |
| `Spin.Content`、`ContentTemplate` | 放置需要遮罩的内容。没有内容时仍可单独显示加载区域。 |
| `IsSpinning`、`Tip`、`IsTipVisible` | 加载和提示开关默认关闭。需同时开启才能看到提示文字，单独设置 `Tip` 不会开启提示。 |
| `IsMaskBlurEnabled`、`IsMaskBackgroundEnabled` | 两者默认关闭。前者在模糊与降低透明度之间选择，后者决定是否绘制遮罩底色。 |
| `SizeType` | 两种控件均默认使用 `Middle`。`Small`、`Large` 使用相应预设。`Custom` 可由样式或实例接管尺寸。 |
| `CustomIndicator`、`CustomIndicatorTemplate` | 可直接提供控件，或用数据与模板构造指示器。内容为空时显示内置四点。 |
| `SpinIndicator.IndicatorSize`、`DotSize`、`DotBgBrush` | 分别控制指示区域边长、单点直径与四点填充。清除局部值后恢复当前样式与主题值。 |
| `MotionDuration`、`MotionEasingCurve` | 默认线性旋转。非正周期停止默认旋转和四点明暗变化。 |

两种控件不定义业务完成事件。派生控件的动画扩展见第 8 节。

## 4. 行为与状态模型

`IsSpinning` 控制遮罩与其内的指示器。启动时透明遮罩也会拦截内容区域的指针点击，结束后内容重新接收点击。
默认加载时内容透明度为 0.5，开启模糊后改为半径 5 的模糊并保持内容原有不透明度。
`IsMotionEnabled` 仅控制透明度过渡。它与表示任务仍在进行的旋转动画相互独立。

## 5. 视觉与主题模型

独立指示器默认靠左上，嵌入时居中显示在提示上方。直接提供的 `PathIcon` 和数据模板根部的
`PathIcon` 都按同一规则排列。未指定宽高时采用预设边长，单独设置一边时另一边与它相等，两边都设置时分别保留。
0 是有效尺寸，`NaN` 表示自动。指示区边长取 `IndicatorSize` 和图标宽高中的最大值，图标居中。
例如只设置 `Width="17"` 会得到 17 × 17 的图标。清除尺寸后恢复预设，绑定和原始值不变。
普通自定义内容与嵌套图标保留自身布局。

`Spin` 公开内容、遮罩、提示区、指示器和文字五个语义区域。`SpinIndicator` 的 `content` 覆盖两种
指示器实现。专用 Style 示例见 [Semantic Part 契约](semantic-part.md)。

## 6. 控件家族或集成关系

DataGrid 和 ListView 传入操作状态、提示及自定义图标。Mentions、QRCode 和 ImagePreviewer 通过
加载区域的可见性决定何时显示指示器。宿主仍管理数据与内容的主题作用域。

## 7. 兼容性不变量

切换主题、换模板、隐藏祖先及重新挂载都应保留调用方的值和绑定。仅设置模板时四点仍可见。
切换内容不能改变语义部件数，也不能把图标尺寸带到下一位使用者。

## 8. 专项模型

`SpinIndicator.AnimationMode` 默认是 `IndicatorAnimationMode.Rotate`，同时支持内置和自定义内容。
`Custom` 供派生类实现 `StartCustomAnimation` 和 `StopCustomAnimation`。每次成功启动对应一次停止，
启动返回 `false` 时无需清理。启停时序和模板目标见[实现原理](implementation.md)。

## 9. 文档导航与验证策略

- [Token 设计](token.md)说明预设、局部覆盖和设计语言切换。
- [Gallery 示例](../../../../../controlgallery/AtomUIGallery/ShowCases/Feedback/Spin/Views/SpinShowCase.axaml)覆盖独立、嵌入、提示、自定义指示器和部件样式。
- [变更记录](changelog.md)列出已有图标尺寸与自定义样式的迁移方式。
