# MarqueeLabel Token 设计

## 定位

[MarqueeLabelToken](../../../../../src/AtomUI.Desktop.Controls/MarqueeLabel/MarqueeLabelToken.cs) 定义桌面标签的循环间隔与滚动速度，遵循[控件 Token 规范](../../../../engineering/development/control-token-guidelines.md)。

## Token 分类

| 控件 Token | 三种内置语言的值 | 对应属性 | 单位 |
| --- | ---: | --- | --- |
| `MaxAutoRepeatSpacing` | 32 | 自动间距上限 | DIP |
| `ScrollSpeed` | 37.5 | `ScrollSpeed` | DIP/s |

## 滚动模型

[默认主题](../../../../../src/AtomUI.Desktop.Controls/MarqueeLabel/Themes/MarqueeLabelTheme.axaml)把两个 Token 分别设为样式默认值。增加间距会延长每轮时间，保持阅读速度。启动延时和悬停策略由实例属性决定。

## 控件家族影响

独立标签与 Alert 的滚动标题复用同一主题。Alert 控制标题的字体和颜色。各语言分别在 [Ant Design](../../../../../src/DesignLanguages/AntDesign/AtomUI.Desktop.Controls.Themes.AntDesign/MarqueeLabel/MarqueeLabelTokenRule.cs)、[PrimeNG](../../../../../src/DesignLanguages/PrimeNG/AtomUI.Desktop.Controls.Themes.PrimeNG/MarqueeLabel/MarqueeLabelTokenRule.cs) 和 [Shadcn](../../../../../src/DesignLanguages/Shadcn/AtomUI.Desktop.Controls.Themes.Shadcn/MarqueeLabel/MarqueeLabelTokenRule.cs) 取值。

## 兼容性要求

保留 Token 与属性的单位对应关系。替换整个 ControlTheme 时，如需沿用这些默认值，应继承默认主题或显式提供两个 Setter。没有主题赋值时，共享属性的注册默认值为间距 NaN、上限 32、速度 37.5。

## 验证策略

调整速度后测量单位时间位移。调整间距后核对相邻副本距离。设置本地值再切换主题，核对覆盖仍然有效，并在清除本地值后核对样式或当前主题恢复。
