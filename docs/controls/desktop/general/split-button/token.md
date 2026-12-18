# SplitButton Token 设计

## 1. 定位

[SplitButton](overview.md) 的专属 Token 由 `SplitButtonToken` 定义。公共规则见
[控件 Token 设计规范](../../../../engineering/development/control-token-guidelines.md)。

## 2. Token 分类

| 用途 | Token | 消费端 |
| --- | --- | --- |
| 弹层定位 | `GutterToFlyout` | 按钮与弹层之间的间距，单位为 DIP，三套语言均取 `UniformlyMarginXXS` |
| 实心分隔 | `SolidSeparatorColor`、`DangerSeparatorColor` | 实心主色和危险色按最终颜色为 `SplitSeparatorBrush` 提供默认值。其他贯通分隔线采用当前副按钮的悬停色 |
| 布局 | `InsetSeparator` | 是否在组合的自然宽度中为内嵌分隔线预留独立空间 |

## 3. 控件专项模型中的 Token 使用

Ant Design 在 SplitButton 范围内为副按钮推导 `ColorPrimaryHover` 和 `ColorErrorHover`。
默认悬停色与实心底色过近时调整到至少 1.37∶1，分隔线默认复用对应的悬停色。
显式悬停色保持原值。单独覆盖分隔色或 `SplitSeparatorBrush` 只改变竖线，普通 Button 的配色不受影响。

PrimeNG 的接缝常态使用主色或预设的危险色。副按钮高亮时接缝跟随其背景，危险色取同一预设的悬停阶。
Shadcn 开启内嵌分隔，普通实心线使用带透明度的配对前景色，危险线使用带透明度的错误色。
副按钮的悬停和菜单展开沿用 Button 自身的配色，内嵌线持续可见。

接缝槽宽度取组合的左边框厚度。贯通线沿用该逻辑宽度，默认由 `LineWidth` 提供 1 DIP。
内嵌线保持一个物理像素。槽宽为零时不绘制。实例覆盖画刷只改变颜色。

## 4. 控件家族影响

专属值作用于组合与副按钮弹层的连接处。两段的字体、图标和状态配色仍遵循 Button 主题。
菜单内容由 MenuFlyout 和菜单项主题负责。模板映射见 [实现原理](implementation.md)。

## 5. 兼容性要求

四个槽位由每套语言提供。切换风格时应重新求值，已设置的实例间距和画刷仍然有效。
清除显式值后应使用当前作用域的默认值。历史变化见 [变更记录](changelog.md)。

## 6. 验证策略

在相同尺寸下比较实心、危险实心及描边按钮，核对内嵌槽、接缝颜色和两段的实际边界。
打开弹层后改变间距，检查当前锚点位置。切换主题时同时检查弹层打开态和实例覆盖的优先级。
