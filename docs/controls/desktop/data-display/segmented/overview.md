# Segmented 桌面版架构设计

## 1. 控件定位

`AtomUI.Desktop.Controls.Segmented` 在一行或一列中展示少量互斥选项，适合切换时间粒度、视图或展示方式。
应用通过 `https://atomui.net` 引用桌面控件。切换选项时控件只提交选择，关联视图由应用维护。

## 2. 设计语言

轨道容纳选项，滑块标出当前项。Ant Design、PrimeNG 与 Shadcn 共享单选、布局、键盘和动效契约。
设计语言提供颜色、圆角、密度、尺寸及过渡参数。切换风格或明暗外观时应保留选择，并按新布局校准滑块。

## 3. API 与契约模型

| 用途 | 契约 |
| --- | --- |
| 数据 | `Items` 可直接放置 `SegmentedItem`，也可通过 `ItemsSource` 与 `ItemTemplate` 展示数据。选项支持 `Icon`、`Content` 和 `ContentTemplate`。 |
| 选择 | 继承 `SelectedIndex`、`SelectedItem`、`SelectedValue`、`SelectedValueBinding` 和 `SelectionChanged`。选项用 `IsSelected` 表达选中状态。 |
| 布局 | `Orientation` 默认 Horizontal，`IsExpanding` 默认关闭，`Shape` 默认 Default。 |
| 尺寸 | `SizeType` 支持 Large、Middle、Small、Custom，默认 Middle。 |
| 动效 | `IsMotionEnabled` 跟随主题。指示器的 `IndicatorMotionMode` 默认 Slide，还支持 Stretch 和 None。 |
| 滑块 | `IndicatorBackground`、`IndicatorBoxShadows`、`IndicatorBorderBrush`、`IndicatorBorderThickness`、`IndicatorCornerRadius` 可通过本地值、绑定或样式设置。 |

桌面主题以 `Segmented` 和 `SegmentedItem` 的类型为键。根模板用 `PART_ItemsPresenter` 展示选项，
用 `PART_SelectedThumb` 承载选中背景。选项通过 `:selected`、`:pointerover`、`:pressed`、`:disabled`
和 `:has-icon` 呈现状态。公开的语义定制区域见 [Semantic Part 契约](semantic-part.md)。

## 4. 行为与状态模型

- 有明确选择时保留该选择。未指定选择的内联选项组可用 `IsSelected="True"` 预选。
  在没有选择输入的情况下，首次准备好非空选项组时选中第一个选项，包括延迟提供数据的场景。
- 绑定的空选择和主动清空都有效。清空后重套模板不恢复首选。要在多个相等值中精确指定位置，请使用索引。
- 鼠标、笔或触控主按键在当前可用选项内释放时提交。移出选项、进入裁剪区或事件已处理时不提交。
- 方向键循环选择并跳过隐藏或禁用选项。横向 RTL 按屏幕方向处理左右键。空格和 Enter 激活焦点选项。
- 隐藏选中项不改变业务选择。没有可显示的目标时隐藏滑块，目标重新可用时直接定位。

## 5. 视觉与主题模型

`Background`、`BorderBrush`、`BorderThickness`、`CornerRadius` 和 `Padding` 控制轨道。
`IndicatorBackground` 和 `IndicatorBoxShadows` 直接返回指示器使用的画刷和阴影。显式 null 取消填充，
`none` 取消阴影。清除本地值后恢复当前样式或主题。切到无选择时保留外观设置。
局部资源支持颜色、画刷和阴影的强类型值，也支持颜色和阴影文本。

`EffectiveCornerRadius` 与 `EffectiveIndicatorCornerRadius` 公布受实际几何限制的圆角。
滑块位于选项下方，不参与命中测试。选项的悬停和按下背景默认使用组的滑块圆角。选中项默认背景透明，文字和图标随状态切换。
显式设置滑块背景为 null 可取消填充，空阴影可关闭阴影。清除本地值后立即使用当前主题。

## 6. 控件家族或集成关系

共享层的 `AbstractSegmented` 和 `AbstractSegmentedItem` 负责选择、输入和几何。
桌面层创建 `SegmentedItem` 并提供默认模板。派生控件扩展 `PrepareSegmentedItem` 时需调用基类实现。
`IFormItemAware` 读写 `SelectedItem`，其值变更通知跟随实际选中项变化。清空表单会撤销选择。

## 7. 兼容性不变量

同一组至多选中一个选项。选择与通知次数不依赖模板创建次数。布局变化不产生业务选择事件。
只有选中容器的最终可见区域决定滑块目标。显式和生成容器使用相同的语义样式入口。

## 8. 专项模型

| 场景 | 布局与呈现 |
| --- | --- |
| 水平自然布局 | 选项按内容宽度连续排列，受限文本以省略号结尾。 |
| 水平扩展 | 仅可见选项等分可用宽度。无界宽度先测量自然尺寸，在最终有限宽度上等分。 |
| 纵向布局 | 选项纵向排列并使用轨道宽度。扩展只改变宽度，不拉伸高度。 |
| Custom | 基础值取中档。可覆盖选项最小高度、内边距、字号和圆角。默认形状下选项圆角优先，清除后回退到组的滑块圆角。 |
| Round | 默认主题提供胶囊圆角，轨道和滑块半径受各自短边的一半限制。 |
| 动效 | 初次出现与布局校准直接落位。Slide 同步改变位置和尺寸，Stretch 在运动轴上额外伸展，None 只关闭几何过渡。关闭总动效同时关闭颜色过渡。 |

## 9. 文档导航与验证策略

[实现原理](implementation.md) 说明状态和资源归属。[Token 设计](token.md) 说明样式来源。
[语义部件](semantic-part.md) 列出 root、item、icon、label 和专用 Style。
[变更记录](changelog.md) 说明破坏性变更和迁移。

验证覆盖初始选择、集合更新、表单、输入和自动化，检查模板部件、局部样式和 Token 覆盖。
在三种设计语言下交叉明暗外观与密度，复核 Gallery 的选项追加、尺寸切换、图文和语义示例。
