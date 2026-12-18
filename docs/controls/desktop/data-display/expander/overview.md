# Expander 桌面版架构设计

## 1. 控件定位

`AtomUI.Desktop.Controls.Expander` 在标题旁展开或收起一段内容，适合设置、详情或分步说明。
每个面板独立持有展开状态。多面板联动、互斥展开和项目集合由 [Collapse](../collapse/overview.md) 管理。

## 2. 设计语言

AntDesign、PrimeNG 和 Shadcn 共用交互、模板与样式入口。设计语言提供颜色、字重、圆角、间距和动效。
同一面板可在运行时切换外观、亮暗、密度或语言。局部样式和显式内边距在切换时保持有效。

## 3. API 与契约模型

```xml
<atom:Expander Header="通知设置"
               StyleVariant="Borderless"
               IsExpanded="{Binding IsOpen, Mode=TwoWay}"
               ExpandIconPosition="End">
    <atom:Expander.AddOnContent>
        <atom:CheckBox Content="固定" />
    </atom:Expander.AddOnContent>
    <atom:TextBlock Text="管理通知的接收方式。" />
</atom:Expander>
```

| 用途 | 入口与默认值 |
| --- | --- |
| 标题、附加内容、正文 | `Header`、`AddOnContent`、`Content` 配合各自的 `HeaderTemplate`、`AddOnContentTemplate`、`ContentTemplate`。模板取得原始对象，包括字符串。 |
| 展开 | 继承 `Avalonia.Controls.Expander` 的 `IsExpanded`，默认收起，默认双向绑定。`ExpandDirection` 默认 `Down`，也可设为 `Up`、`Left`、`Right`。 |
| 触发 | `TriggerType` 默认 `Header`，也可设为 `Icon`。`IsExpandIconVisible` 默认开启。 |
| 图标 | `ExpandIcon` 接受 `PathIcon`，默认 `null` 时由模板显示右箭头。`ExpandIconPosition` 默认 `Start`，可选 `End`。 |
| 外观 | `StyleVariant` 使用 `FrameStyleVariant`，默认 `Outlined`，另有 `Borderless` 和 `Ghost`。 |
| 尺寸 | `SizeType` 使用 `CustomizableSizeType`。`HeaderPadding`、`ContentPadding` 默认均为 `null`，分别跟随尺寸档。`Thickness(0)` 明确取消对应内边距。 |
| 动效 | `IsMotionEnabled` 默认跟随主题的 `EnableMotion`。关闭时直接切换到目标布局。 |

默认主题以 `Expander` 类型为键。模板通过 `PART_HeaderDecorator`、`PART_ExpandButton`、`PART_Frame`
提供触发区域和焦点形状。应用用[专用语义样式](semantic-part.md)定制标题栏、按钮、标题文本和正文。

## 4. 行为与状态模型

- 标题模式下，鼠标左键按下标题、触摸或笔轻触标题、面板获得键盘焦点后按 Enter 或空格均可切换。
  点击正文空白使面板得到焦点时，按键不会误收起正文。子按钮、输入框和嵌套面板处理自己的交互。
- 图标模式下只有图标按钮参与切换和 Tab 导航。隐藏图标后应用通过 `IsExpanded` 控制面板。
  两种模式均保留附加控件和正文自身的键盘导航。禁用面板不接受用户切换。
- `Expanding`、`Collapsing` 允许取消，`Expanded`、`Collapsed` 沿用基类异步通知。
  应用读取 `IsExpanded` 判定目标状态，不能用通知时间推断视口动效已经播放完毕。
- 自动化沿用展开与收起模式。显式名称和关联标签优先，未指定时使用字符串标题。

## 5. 视觉与主题模型

| 外观 | 外框和分隔线 | 标题背景 | 正文背景 |
| --- | --- | --- | --- |
| `Outlined` | 显示 | `HeaderBg` | `ContentBg` |
| `Borderless` | 隐藏 | `HeaderBg` | `HeaderBg` |
| `Ghost` | 隐藏 | 透明 | 透明 |

`BorderBrush` 同时控制框线和分隔线。外框使用 `BorderThickness`，分隔线使用其下边厚度。
`CornerRadius` 控制整个面板的圆角裁剪。标题在可用宽度不足时显示省略号，普通字符串正文自动换行。
`HorizontalContentAlignment` 和 `VerticalContentAlignment` 控制正文在可用空间中的位置。

## 6. 控件家族或集成关系

`IconButton` 提供图标反馈，`ContentViewport` 与共享 Motion 协作展开正文。
DataGrid 行详情和树节点有独立的状态模型。嵌套 Expander 不共享状态或图标。

## 7. 兼容性不变量

切换外观不会改写边框输入。清空图标或间距后恢复当前主题默认值。内外面板的输入只切换目标面板。
正文首次呈现前可缺席，展开后只有一个语义正文。替换模板时旧按钮不能控制新面板。

## 8. 专项模型

左右方向对应屏幕物理方向。图标的起止位置跟随阅读顺序，旋转后的标题沿用局部坐标中的间距。
`Small`、`Middle`、`Large` 选择尺寸档，`Custom` 使用常规档作为未覆盖项的默认值。
详见[方向和动效](implementation.md#8-内部算法与关键流程)与 [Token 设计](token.md)。

## 9. 文档导航与验证策略

[实现原理](implementation.md)说明部件、状态和释放路径。[语义部件](semantic-part.md)给出样式示例。
[变更记录](changelog.md)提供迁移说明。核对 Gallery 的方向、嵌套、外观、触发和语义示例时，
同时检查亮暗切换、紧凑密度、键盘停靠点与模板替换。


## 外框与展开图标

`Collapse` 和 `Expander` 的 `StyleVariant` 可绑定同一个 `FrameStyleVariant`。
默认 `Outlined` 绘制外框与标题分隔线。`Borderless` 去掉外框和标题分隔线，折叠组保留面板间的分隔线。
`Ghost` 使用透明背景并去掉分隔线。单个面板通过 `IsExpandIconVisible` 控制箭头，默认显示。
`ExpandIcon` 为空时模板绘制默认箭头。隐藏期间图标及其绑定继续保留，再次显示时使用最新值。
`ExpandIconPosition` 的 `Start` 和 `End` 指定图标在标题行的阅读顺序起点或终点。
