# Separator 桌面版架构设计

## 1. 控件定位

`AtomUI.Desktop.Controls` 包和同名命名空间中的 `Separator` 用一条线分隔相邻内容。
水平线可显示文字，竖线适合放在工具栏和行内元素之间。AXAML 命名空间为 `https://atomui.net`。
控件不管理相邻内容的排列，也没有专属命令和交互事件。

## 2. 设计语言

Ant Design、PrimeNG 与 Shadcn 共用桌面模板和布局规则。颜色、字重和间距由当前语言的取值包提供。
切换风格、明暗或密度时，显式的实例值优先，清除后使用当前作用域的值。具体差异见 [Token 设计](token.md)。

## 3. API 与契约模型

| 用途 | 契约 |
| --- | --- |
| 内容 | `Title` 接受字符串，也是 AXAML 内容属性。`TitleColor` 指定文字画刷。 |
| 标题位置 | `TitlePosition` 默认 `Center`。`Left`、`Right` 在 LTR 和 RTL 下始终指屏幕物理左、右两侧。 |
| 靠边距离 | `TitleEdgeDistance` 为可空距离。null 按主题比例与留白定位，显式值从物理边量到标题框，最大到居中位置。`IsTitleEdgeLineVisible` 默认 true，关闭时保留标题位置。居中标题忽略两项设置。 |
| 文字排版 | `IsPlain` 默认关闭，使用标题字号与字重。开启后使用正文字号和常规字重。实例 `FontWeight` 可覆盖主题，`FontSize` 是标题两侧 em 留白的基准。单独定制标题字号使用 `SeparatorContentStyle`。 |
| 线条 | `Variant` 默认 `Solid`，也支持 `Dotted`、`Dashed`。`LineWidth` 为有限非负 DIP 值，零不绘线。`LineColor` 和 `TitleColor` 显式设为 null 时，相应区域不着色。 |
| 竖线 | `TopInset` 和 `BottomInset` 各自接受有限非负 DIP 值或 null。零延伸到对应边缘，null 使用该端自动值。 |

## 4. 行为与状态模型

`Orientation` 默认为水平。`Title` 非 null 且非空串时设置 `:has-title`。只有水平且有标题时文字才可见。
切为竖线保留标题值，切回水平时恢复。无标题的水平线贯穿可用宽度。有限空间内为线段保留位置，
过长的标题在剩余空间内显示省略号。

竖线自动模式优先采用主题内缩。主题内缩为零时，显式指定高度或垂直拉伸会铺满高度。
其余情况在上下各留高度的五分之一，按 DIP 取整。

## 5. 视觉与主题模型

`SeparatorTheme.axaml` 以 `Separator` 类型为键。模板保留 `PART_RailStart`、`PART_Title` 和
`PART_RailEnd`。对外提供根、线段和文字三个区域，选择器、基数和定制方式见
[Semantic Part 契约](semantic-part.md)。

## 6. 控件家族与集成

`AbstractSeparator` 持有属性与可观察状态。`VerticalSeparator` 将默认方向改为垂直，复用
`Separator` 的主题。Gallery 示例卡片用靠左标题，放大层用居中标题。Drawer 通过
`SizeType="Custom"` 和宿主主题设置零外距。

## 7. 兼容性不变量

保持两个方向入口的相同主题契约、物理边语义、显式零与自动模式的区别。隐藏标题、缩短线段或切换
模板时都要维持语义部件的定制能力。修改契约时同步更新调用方与[迁移记录](changelog.md)。

## 8. 间距尺寸

`ICustomizableSizeTypeAware.SizeType` 默认 `Middle`。水平模式的 `Small`、`Middle` 和
`Large` 控制上下外距。仅大号有标题时改用标题专用外距。`Custom` 保留中号作为基础值，
允许实例或宿主作用域样式接管 `Margin`。竖线不应用这组外距。

## 9. 文档导航与验证策略

[实现原理](implementation.md) 说明测量、排列与资源释放。变更后应覆盖左右标题、方向切换、
局部资源回退和三种设计语言的全部桌面变体，并在
[Gallery 示例](../../../../../controlgallery/AtomUIGallery/ShowCases/General/Separator/Views/SeparatorShowCase.axaml)
检查样式定制、卡片标题和放大层。
