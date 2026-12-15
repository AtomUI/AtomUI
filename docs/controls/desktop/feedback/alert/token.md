# Alert Token 设计

## 1. 定位

[AlertToken](../../../../../src/AtomUI.Desktop.Controls/Alert/AlertToken.cs) 定义 18 个视觉参数。设计语言取值包给出每种状态对应的颜色和度量，[模板](../../../../../src/AtomUI.Desktop.Controls/Alert/Themes/AlertTheme.axaml) 按提示类型与描述是否存在选取有效值。

## 2. Token 分类

| 参数 | 作用 |
| --- | --- |
| `SuccessMessageColor`、`InfoMessageColor`、`WarningMessageColor`、`ErrorMessageColor` | 对应状态的标题、描述和常态关闭图标前景。 |
| `SuccessIconColor`、`InfoIconColor`、`WarningIconColor`、`ErrorIconColor` | 对应状态的前导图标填色。 |
| `TextFontWeight` | 在 Alert 上设置字重，允许内容区与标题分别覆盖。 |
| `DefaultPadding`、`WithDescriptionPadding` | 只有标题和带描述时的内边距。 |
| `DefaultIconSize`、`WithDescriptionIconSize` | 两种布局下的状态图标边长。 |
| `IconDefaultMargin`、`IconWithDescriptionMargin` | 两种布局下的状态图标外边距。 |
| `DescriptionLabelMargin` | 描述与标题之间的间距。 |
| `CloseIconSize`、`ExtraElementMargin` | 关闭图标边长和关闭按钮外边距。 |

## 3. 设计语言与取值

- [AntDesign](../../../../../src/DesignLanguages/AntDesign/AtomUI.Desktop.Controls.Themes.AntDesign/Alert/AlertTokenRule.cs) 和 [Shadcn](../../../../../src/DesignLanguages/Shadcn/AtomUI.Desktop.Controls.Themes.Shadcn/Alert/AlertTokenRule.cs) 以各自的正文色和状态色为起点。信息图标使用品牌色。文字和图标分别按所在状态底色计算可读前景。
- [PrimeNG](../../../../../src/DesignLanguages/PrimeNG/AtomUI.Desktop.Controls.Themes.PrimeNG/Alert/AlertTokenRule.cs) 通过[反馈取值规则](../../../../../src/DesignLanguages/PrimeNG/AtomUI.Desktop.Controls.Themes.PrimeNG/Stages/PrimeNGFeedbackTokens.cs) 先确定状态底色，再配对文字和图标。Aura、Lara 的半透明底色与容器色合成，Nora 使用实底。文字与图标共用满足文字阈值的默认颜色，两者都可单独覆盖。

## 4. 控件家族影响

状态背景和边框、圆角、字号、行高、按钮反馈和间距使用 Alert 作用域的全局 Token。关闭按钮沿用 IconButton 的输入与动效，标题沿用 MarqueeLabel 的播放参数。其他反馈控件有各自的取值规则。

## 5. 覆盖边界

控件级配置使用 `AlertTokens.Identity`。显式设置的专属 Token 优先于推导值。实例上设置的前景、背景和语义样式继续遵循 Avalonia 的属性优先级。显式指定冲突的颜色时，由应用决定如何调整。

## 6. 验证策略

对各语言的明暗和紧凑布局分别检查四种状态。用实际模板画刷核对文字、状态图标与关闭图标的对比度。切换主题、局部覆盖单项并清除后，检查相邻实例隔离以及默认值恢复。颜色规则见[控件配色与对比度规范](../../../../engineering/development/control-color-contrast-guidelines.md)。

[控件 Token 设计规范](../../../../engineering/development/control-token-guidelines.md) · [架构设计](overview.md) · [实现原理](implementation.md) · [语义部件](semantic-part.md) · [变更记录](changelog.md)
