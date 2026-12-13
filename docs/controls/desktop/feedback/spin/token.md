# Spin Token 设计

## 1. 定位

`SpinToken` 定义指示区域、圆点和旋转周期。`SpinIndicator` 对宿主的 Token owner 透明，
独立与嵌入用法都通过 `SpinTokenResource` 获取 Spin 的有效值。
通用规则见[控件 Token 设计规范](../../../../engineering/development/control-token-guidelines.md)。

## 2. Token 分类

| 尺寸 | 指示区域边长（DIP） | 圆点直径（DIP） |
| --- | --- | --- |
| Small | `IndicatorSizeSM` | `DotSizeSM` |
| Middle | `IndicatorSize` | `DotSize` |
| Large | `IndicatorSizeLG` | `DotSizeLG` |
| Custom | 未指定时沿用标准边长 | 未指定时沿用标准直径 |

`IndicatorDuration` 是旋转一周的时长，也是单点由暗到亮所需的时长。三套内置语言均取 1200 毫秒。
尺寸由各语言根据控件高度与间距计算，支持紧凑密度。

## 3. 控件专项模型中的 Token 使用

默认 Setter 提供标准尺寸。Small 和 Large 的选择器覆盖两个尺寸值，Custom 使用基础 Setter，
从而允许外层普通样式接管。`IndicatorSize` 用于四点面板和自定义内容区域，
`DotSize` 只参与四点布局。

`ColorPrimary` 决定圆点和提示的默认颜色，`SpacingXXS` 决定提示间距，`ColorBgMask` 用于开启底色的遮罩。
`EnableMotion` 与 `StateTransitionDuration` 控制内容淡入淡出。圆点的透明度在 0.3 和 1 之间变化，
两个端点属于动画编排。

## 4. 控件家族影响

嵌入时 `Spin` 把尺寸档、周期和缓动传给 `SpinIndicator`。控件局部主色使用
`ControlTokenResourceKey.Global(SpinTokens.Identity, SharedTokenKind.ColorPrimary)`。
图标可自行选色。Gallery 中的 `LoadingOutlined` 显式使用 Spin 主色。

## 5. 兼容性要求

保持七个自有 Token 的单位与用途。`DotBgBrush` 的局部值优先于主题，清除后恢复当前作用域的画刷。
业务内容中的注册控件保留自身主题身份。

## 6. 验证策略

对每个设计风格切换明暗和密度，核对[尺寸与颜色](overview.md)及实际圆点边界。
对比独立和内嵌指示器，检查局部资源覆盖、运行时清除、关闭过渡以及切换主题后的持续旋转。
