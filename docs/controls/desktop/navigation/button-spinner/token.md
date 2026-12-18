# ButtonSpinner Token 设计

## 1. 定位

`AbstractButtonSpinnerToken` 定义十个手柄参数。`ButtonSpinnerToken` 和 `NumericUpDownToken` 分别派生，
各自拥有独立的覆盖范围。通用取值规则见[控件 Token 规范](../../../../engineering/development/control-token-guidelines.md)。

## 2. Token 分类

| 用途 | 参数 |
| --- | --- |
| 手柄与箭头 | `HandleWidth` 决定自动测量的宽度下限，`HandleIconSize` 决定上下箭头尺寸。 |
| 常态 | `HandleBg` 和 `FilledHandleBg` 分别用于普通与填充外观，`HandleIconColor` 用于箭头。 |
| 指针反馈 | 悬停使用 `HandleHoverBg` 和 `HandleHoverColor`，按下使用 `HandleActiveBg` 和 `HandlePressedColor`。 |
| 分隔线 | `HandleBorderColor` 用于内容侧竖线和上下按钮之间的横线。 |

`ControlWidth` 是 ButtonSpinner 的保留字段。默认宽度由内容和宿主布局决定，模板不读取该字段。

## 3. 控件专项模型中的 Token 使用

`SpinnerHandleWidth` 默认为 null。`ButtonSpinnerTheme` 将 `HandleWidth` 作为自动测量的下限传给手柄。
帧占位与手柄宽度读取同一个有效值。`ButtonSpinnerHandleTheme` 依据按钮状态选择背景与箭头色。
分隔线粗细来自宿主的 `BorderThickness`，PrimeNG 使用透明分隔线。

### 图标尺寸与主题作用域

| 档位 | 主内容内边距 | 帧最小高度 | 附加图标 |
| --- | --- | --- | --- |
| Large | `InputPaddingLG` | `ControlHeightLG` | `IconSizeLG` |
| Middle | `InputPadding` | `ControlHeight` | `IconSize` |
| Small | `InputPaddingSM` | `ControlHeightSM` | `IconSizeSM` |

Custom 使用基础 Setter，未覆盖的值与 Middle 一致。四个附加槽的直接图标共享宿主尺寸。内容模板、局部宽高和手柄箭头各自独立。

## 4. 控件家族影响

`NumericUpDownSpinnerTheme` 基于 ButtonSpinner 主题，重新提供数值控件自己的手柄参数。
数值输入的左右按钮使用 `NumericUpDownToken.IconSize`，其分隔线取自输入框边界。
两种宿主的全局参数都在各自的有效作用域内解析。

## 5. 兼容性要求

保留共享参数的视觉含义与各自的资源身份。手柄宽度、显隐和位置由实例决定，主题默认值接受局部覆盖，清除后重新求值。

## 6. 验证策略

按[主题生效测试规范](../../../../engineering/development/theme-effect-tests.md)在对应状态验证参数。
切换设计语言、明暗和密度时，核对两种宿主的图标、手柄宽度、分隔线及禁用反馈，检查局部覆盖和恢复。
