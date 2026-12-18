# MarqueeLabel 桌面版架构设计

## 控件定位

`AtomUI.Desktop.Controls.MarqueeLabel` 在有限宽度内显示单行文本。正文放得下时保持静止，超出内容区域时向左循环滚动。它适合通知栏和长度不确定的单行标题。需要同时阅读多行或操作行内控件时，使用普通文本布局。

## 设计语言

Ant Design、PrimeNG 和 Shadcn 共用同一套排版、悬停和播放规则。三者分别提供[默认间距和速度](token.md)。明暗或密度变化引起字号变化时，控件按新排版判断是否仍然溢出。

## API 与契约模型

五项配置均为可绑定的 StyledProperty，文本、前景色、字体和内边距沿用 Avalonia TextBlock。

| 属性 | 桌面默认值 | 行为 |
| --- | --- | --- |
| `ScrollSpeed` | 37.5 | 每秒移动的 DIP 数。非正、非有限或周期无法表示时停播 |
| `RepeatSpacing` | NaN | 自动间距取排列后扣除 Padding 的宽度的四分之一，受主题上限约束。有限非负值按指定 DIP 距离使用，负值和无穷按零处理 |
| `StartDelay` | 零 | 每次开始或恢复前等待的时长。非正值立即开始。等待时改值会按新时长重新计时 |
| `IsPausedOnPointerOver` | true | 指针留在标签内时暂停，副本间的空白区域也可命中 |
| `IsMotionEnabled` | true | 控制本实例是否允许滚动，内置主题不把它绑定到全局过渡开关 |

```xml
<atom:MarqueeLabel Width="240" Text="{Binding Announcement}"
                   ScrollSpeed="40" RepeatSpacing="32" StartDelay="0:0:1" />
```

## 行为与状态模型

文本换行、显示多行、已折叠省略、包含行内控件或没有可用空间时，保持普通排版。只有溢出的单行才会等待或播放。悬停、暂停动效、宿主失活、祖先隐藏或离开视口会取消等待并停止推进。恢复后从暂停位置继续，等待不计入位移。替换 `Text`、内容重新放得下或卸载时归零。

## 视觉与主题模型

[默认主题](../../../../../src/AtomUI.Desktop.Controls/MarqueeLabel/Themes/MarqueeLabelTheme.axaml)只设置速度和间距。应用样式和本地值可以覆盖它们。控件复用单份文本排版，视口内可以同时出现上一轮的末尾和下一轮的开头。间距大于内容区宽度时，两轮之间会出现全空白帧。

## 控件家族与集成

[Alert](../../feedback/alert/overview.md) 的 `IsMessageMarqueeEnabled` 在同一个标题上切换换行与单行滚动。两种模式共用 [AlertTitleStyle](../../feedback/alert/semantic-part.md)。MarqueeLabel 自身没有额外的公开语义部件。

## 维护约束

保持单一文本内容和辅助功能名称。滚动不改变布局尺寸、文本值、焦点或外层滚动行为。字号、速度和间距的实时变化不得叠加播放任务。

## 文档导航与验证

[实现原理](implementation.md) · [Token 设计](token.md) · [变更记录](changelog.md)。验收时同时检查独立控件和 Gallery 的 Alert「Loop Banner」，核对静态帧、连续位移、暂停恢复及主题切换。
