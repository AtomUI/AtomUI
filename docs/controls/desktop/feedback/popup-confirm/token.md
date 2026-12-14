# PopupConfirm Token 设计

## 1. 定位

`PopupConfirmToken` 为[确认框](overview.md)提供消息区和操作区的间距。尺寸使用 DIP。
全局值与控件值的归属见[控件 Token 设计规范](../../../../engineering/development/control-token-guidelines.md)。

## 2. Token 分类

| 区域 | 控件 Token | 使用条件 |
| --- | --- | --- |
| 消息图标 | `IconMargin` | 影响首行对齐以及图标和文字之间的距离。 |
| 标题 | `TitleMargin` | 仅在标题与正文同时可见时分隔两者。 |
| 正文 | `ContentContainerMargin` | 正文可见时的独立外边距。内置规则默认为零。 |
| 操作区 | `ButtonContainerMargin` | 消息区到按钮行的间距，只有标题时仍生效。 |
| 按钮 | `ButtonSpacing` | 水平排列时两个可见按钮之间的间距。 |

## 3. 控件专项模型中的 Token 使用

默认模板只在按钮行上计算消息到操作区的间隔，避免正文底边距与按钮顶边距叠加。
应用显式设置正文外边距时，它会与按钮行的间距共同参与布局。

| 设计语言 | 标题到正文 | 消息到操作区 | 按钮间距 |
| --- | --- | --- | --- |
| Ant Design | `UniformlyMarginXXS` | `UniformlyMarginXS` | `UniformlyMarginXS` |
| PrimeNG Aura、Nora | `UniformlyMarginXS` | 10 | 6 |
| PrimeNG Lara | `UniformlyMarginXS` | 14 | 8 |
| Shadcn 各样式 | `UniformlyMarginXS` | `UniformlyMarginXS` | `UniformlyMarginXS` |

图标读取 `IconSizeLG`。PrimeNG 对确认框提供 20 DIP 的局部值，Lara 图标后留 14 DIP，Aura、Nora 留 8 DIP。
`Info`、`Warning`、`Error` 分别使用 `ColorPrimary`、`ColorWarning`、`ColorError`。
标题取 `ColorTextHeading`，有正文时使用 `FontWeightStrong`。无正文时由 `:empty-content` 选择常规字重并清除标题间距。

## 4. 控件家族影响

`PopupConfirmTheme` 使用 FlyoutHost 的锚点间距与阴影，使用确认框作用域的 `MotionDurationMid` 与 `EnableMotion`。
`PopupConfirmContainerTheme` 通过 `PopupConfirmTokenResource` 读取上表的有效值，按钮自身的 Small 尺寸由按钮主题决定。

## 5. 兼容性要求

语言包负责为全部五个控件 Token 提供值。覆盖全局同名值时应限定在确认框作用域，避免影响邻近弹层。
实例属性与[语义样式](semantic-part.md)的覆盖优先级由 Avalonia 属性系统决定。

## 6. 验证策略

对每种样式分别验证明暗与密度。比较实际边距、图标尺寸和颜色与该实例的有效 Token，
再切换正文、取消按钮和主题，核对布局回落及用户样式。模板与作用域的关系见[实现原理](implementation.md)。
