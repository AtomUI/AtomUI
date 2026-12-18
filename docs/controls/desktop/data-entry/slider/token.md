# Slider Token 设计

[控件概览](overview.md)定义用户操作，[实现原理](implementation.md)描述布局和资源路径，
[多滑块设计](multi-handle-design.md)说明区间规则。定制特定区域见[语义部件契约](semantic-part.md)，
版本变化见[变更记录](changelog.md)。

## 1. 定位

`SliderToken` 负责轨道、把手、焦点环、标记和留白。数值、可用性、吸附、刻度文案及提示格式由控件和数据决定。
实例画刷 `SegmentBrush` 控制分段，`SelectionBackground` 控制下层整体选区。

## 2. Token 分类

| 区域 | Token | 生效位置 |
| --- | --- | --- |
| 轨道尺寸 | `RailSize`、`SliderPaddingHorizontal`、`SliderPaddingVertical` | 背景和选区共用轨道厚度，按方向预留空间 |
| 轨道背景 | `RailBg`、`RailHoverBg` | 全长背景的普通及悬停画刷 |
| 活动分段 | `TrackBg`、`TrackHoverBg`、`TrackBgDisabled` | 分段默认、悬停及整控件禁用状态 |
| 刻度与标记 | `MarkSize`、`MarkBorderColor`、`MarkBorderColorHover`、`MarkBorderColorActive` | 点的直径、普通边框、悬停边框及选区内边框 |
| 把手尺寸 | `ThumbSize`、`ThumbCircleSize`、`ThumbCircleSizeHover`、`ThumbCornerRadius` | 命中盒、内部图形、悬停及焦点图形、可选圆角 |
| 把手边框 | `ThumbCircleBorderThickness`、`ThumbCircleBorderThicknessHover` | 普通及交互边框，普通厚度也用于刻度点 |
| 把手颜色 | `ThumbBg`、`ThumbCircleBorderColor`、`ThumbCircleBorderHoverColor`、`ThumbCircleBorderActiveColor`、`ThumbCircleBorderColorDisabled` | 填充、普通、轨道悬停、把手悬停或焦点、禁用 |
| 轮廓 | `ThumbOutlineColor`、`ThumbOutlineThickness`、`ThumbHoverOutlineThickness` | 轮廓颜色、焦点宽度、悬停宽度 |

另有两个带 `ReservedToken` 的预留字段。`SliderTrackSize` 不参与轨道厚度计算，
`MarginPartWithMark` 不参与标签排版。控件分别采用 `RailSize` 和实际测出的文字大小。

## 3. 控件专项模型中的 Token 使用

轨道在横轴或纵轴的垂直方向为 `ThumbCircleSizeHover` 和两侧 Padding 预留空间。可用轴长扣除
`ThumbSize`，确保端点处仍容得下整个把手。把手的命中盒应覆盖最大图形、边框和焦点环，避免局部重绘裁掉轮廓。
`ThumbCornerRadius` 为空时绘制圆形，指定时按实际尺寸约束圆角。

标记填充读取 `ColorBgElevated`，标签读取 `ColorText` 或 `ColorTextDisabled`。单独指定的
`SliderMark.LabelBrush` 在启用时优先。整控件禁用时标记边框也读取 `ThumbCircleBorderColorDisabled`。
`IsIncluded` 关闭后隐藏活动分段和整体选区，同时取消点的激活色。

## 4. 控件家族影响

`SliderTrack` 和 `SliderThumb` 通过透明 Token 所有者机制消费 Slider 作用域。
`SliderTheme` 声明轨道和标记的画刷过渡，`SliderThumbTheme` 声明边框和轮廓过渡。
动效遵循 `EnableMotion`、`StateTransitionDuration` 和 `StateTransitionDurationFast`。

Ant Design 与 Shadcn 使用各自全局颜色和尺寸推导轨道及把手。PrimeNG 将轨道设为 3 DIP，
Aura 使用较大的把手，Lara 和 Nora 使用较小的把手。三种预设的悬停与焦点轮廓分别取值。

## 5. 定制边界

将控件级 Token 配置写入 Slider 的作用域。实例设置的 `SegmentBrush` 优先于默认状态画刷，
清除以后重新使用当前主题。整体选区默认透明。应用还可通过专用语义样式覆盖对应节点的背景和透明度。

## 6. 验证策略

验证明暗、密度和设计语言切换时，分别检查轨道高度、布局留白、点颜色、把手命中盒和轮廓。
在同一状态下逐项改变生效 Token，观察渲染结果及相关节点的有效属性。定制画刷需同时验证设置和清除后的回落。
