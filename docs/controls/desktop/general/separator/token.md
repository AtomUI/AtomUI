# Separator Token 设计

## 1. 定位

`SeparatorToken` 为水平分割线定义标题和外距，为竖线定义占位与内缩。取值由三种设计语言各自的
桌面取值包提供。分层和覆盖规则见[控件 Token 设计规范](../../../../engineering/development/control-token-guidelines.md)。

## 2. Token 分类

| 作用区域 | Token | 语义 |
| --- | --- | --- |
| 水平标题 | `TextPaddingInline` | 每侧留白，以分割线自身字号为一个 em |
| 靠边标题 | `OrientationMarginPercent` | 自动模式下近侧线长占总宽的比例，默认 0.05，受剩余空间限制 |
| 标题字重 | `TitleFontWeight` | 非 Plain 标题的默认字重 |
| 水平外距 | `HorizontalMarginBlockSM`、`HorizontalMarginBlock`、`HorizontalMarginBlockLG` | 小、中、大档上下外距，中档同时提供 Custom 的基础值 |
| 大号带标题外距 | `HorizontalWithTextGutterMargin` | 仅在水平、大号且有标题时覆盖大号外距 |
| 竖线占位 | `VerticalMarginInline` | 竖线厚度之外的水平总宽，单位 DIP |
| 竖线上下内缩 | `VerticalMarginBlock` | 自动模式在顶部和底部预留的距离，单位 DIP |

## 3. 控件专项模型中的 Token 使用

桌面主题仅在水平且有标题时读取文字布局参数，显式 `TitleEdgeDistance` 优先于自动比例。
标题字号从 `FontSizeLG` 取得，Plain 使用 `FontSize` 和常规字重。标题字号不改变留白的 em 基准。
竖线主题把 `VerticalMarginBlock` 传给内部默认值。`TopInset` 和 `BottomInset` 各自为 null 时才采用对应端的自动值。
主题默认内缩为零时，行内竖线按[自动模式](overview.md)计算。

线色、标题色与线宽分别取当前控件作用域的 `ColorSplit`、`ColorTextHeading` 与 `LineWidth`。
Ant Design 与 Shadcn 从当前全局间距生成各档外距，标题字重默认为 Medium。
PrimeNG 使用内容边框色和 Normal 字重。Aura 和 Nora 的中档上下外距、竖线额外占位为
14 DIP，Lara 为 18 DIP。大号带标题的外距独立取值。

## 4. 控件家族影响

`Separator`、`VerticalSeparator` 共用主题。Gallery 示例卡片和放大层使用标题样式，
Drawer 通过 Custom 覆盖结构分割线外距。

## 5. 兼容性要求

保持比例、em、DIP 三种单位的区别。预设间距仅作用于水平分割线，主题刷新不得覆盖用户显式值。
名称和取值语义发生变化时同步检查各语言取值包及[变更记录](changelog.md)。

## 6. 验证策略

切换设计语言、风格、明暗与密度，核对生效的线色、字重、四档间距和竖线尺寸。
在同一实例上设置、替换、移除局部 Token，检查标题与线段能否重新排列，并检查重挂后的资源解析。
