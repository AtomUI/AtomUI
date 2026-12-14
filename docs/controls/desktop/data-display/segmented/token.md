# Segmented Token 设计

## 1. 定位

`SegmentedToken` 描述分段轨道、滑块和选项的视觉值。控件用 `SegmentedTokenResource` 解析当前作用域的值。
`SegmentedItem` 共享组的 Token 作用域。索引、方向、形状、扩展模式、滑块几何和移动状态由控件管理。
通用分层见 [控件 Token 设计规范](../../../../engineering/development/control-token-guidelines.md)。

## 2. Token 分类

| 部位 | 取值及用途 |
| --- | --- |
| 轨道 | `TrackBg`、`TrackBorderColor`、`TrackBorderThickness`、`TrackPadding` 提供背景、边框和选项区域内边距。 |
| 滑块 | `ItemSelectedBg` 绑定到 `SelectedThumbBackground`，`ItemSelectedBorderColor` 与 `ItemSelectedBorderThickness` 控制内描边。阴影使用组作用域的 `BoxShadowsTertiary`。 |
| 文字和图标 | 常态用 `ItemColor`，悬停用 `ItemHoverColor`，按下与选中用 `ItemSelectedColor`，禁用用 `ColorTextDisabled`。图标默认跟随选项前景。 |
| 交互底色 | 未选中的可用选项使用 `ItemHoverBg`、`ItemActiveBg`。滑块移动时撤去悬停和按下背景。 |
| 尺寸 | `ItemMinHeightLG`、`ItemMinHeight`、`ItemMinHeightSM` 分别控制大、中、小档最小高度。默认取对应控件高度减去轨道上下内边距。 |
| 间距 | `SegmentedItemPadding` 和 `SegmentedItemPaddingSM` 提供常规与小档选项内边距。有图标时 `SegmentedItemContentMargin` 为标签留出间隔。 |

## 3. 控件专项模型中的 Token 使用

根和选项主题在基础 Setter 上提供可覆盖的中档默认值。Large、Small 按各自尺寸调整。Custom 不激活预设选择器。
胶囊形状采用足够大的半径，绘制滑块时按实际短边限制。圆角及几何流程见[实现原理](implementation.md)。

`EnableMotion` 提供组动效开关。指示矩形过渡使用 `MotionDurationSlow` 和 `MotionEaseInOut`，
选项背景与前景过渡使用 `StateTransitionDuration`。图标共用前景过渡。
`IndicatorMotionMode=None` 保留启用的颜色过渡。

## 4. 控件家族影响

Ant Design 与 PrimeNG 使用各自的全局布局背景和文字层级。Shadcn 的轨道使用本语言的 Muted，
常态标签通过 LabelOnFill 配色规则与生效轨道配对。每种语言在自己的取值包中实现 `SegmentedTokenRule`。
组内共享覆盖，其他组继续读取各自作用域。

## 5. 兼容性要求

保持轨道与滑块的底色、边框和圆角可独立配置。显式值优先，撤销后恢复当前主题值。
选项样式通过[专用语义 Style](semantic-part.md)设置。滑块外观从根的 `SelectedThumb*` 属性设置。

## 6. 验证策略

对各内置风格交叉明暗外观和密度，核对常态、悬停、按下、禁用与选中画刷，使用实际表面检查文字对比度。
覆盖局部配置与撤销、同级实例隔离、明暗切换、图标替换、三档尺寸与 Custom。检查更改边框或
内边距后滑块仍位于轨道内，清空阴影或背景后局部值可撤销。
