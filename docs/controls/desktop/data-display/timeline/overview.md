# Timeline 桌面版架构设计

## 1. 控件定位

`AtomUI.Desktop.Controls.Timeline` 用带节点和连接线的列表展示按源顺序排列的事件。
AXAML 命名空间为 `https://atomui.net`。应用负责排序和业务状态。时间轴保留内容中的交互，不提供选择或时间刻度。

## 2. 设计语言

普通事件使用空心圆，特殊事件可用图标。标签与正文支持多行，轴线连接实际可见节点。默认进行中节点使用旋转图标。
Ant Design 与 Shadcn 采用各自的全局配色和尺寸推导。PrimeNG 由预设提供连接线颜色和宽度。详见 [Token 设计](token.md)。

## 3. API 与契约模型

| 所有者 | 属性 | 默认与行为 |
| --- | --- | --- |
| Timeline | `Items`、`ItemsSource` | 沿用 ItemsControl 集合契约。支持显式节点和数据项。索引和计数只包含业务项 |
| Timeline | `ItemTemplate`、`ItemContainerTheme` | 生成项的内容模板和容器主题，可在容器主题上绑定标签与图标 |
| Timeline | `Orientation`、`Mode`、`IsReverse` | 默认 Vertical、Start、false。反转视觉顺序，不写回源集合 |
| Timeline | `PendingContent`、`PendingContentTemplate` | 可空内容和独立的数据模板。仅 null 取消附加节点。更新非空值复用当前容器 |
| Timeline | `PendingIconTemplate` | 主题默认提供旋转图标。应用模板自行决定动画，显式 null 显示圆点 |
| TimelineItem | `Label`、`LabelTemplate` | 可空对象与可空数据模板，支持字符串、控件或模型。空白字符串和 null 不占用标签 |
| TimelineItem | `Content`、`ContentTemplate` | 正文原样传给呈现器，未指定模板的字符串自动换行 |
| TimelineItem | `IndicatorIconTemplate`、`IndicatorColor` | 图标模板为空时显示圆点。显式画刷优先，否则使用当前主题的主色 |

图标使用 `IconTemplate`。同一模板可用于多个节点，每个呈现器拥有自己的图标实例。
沿用 ItemsControl 的容器事件。交互内容保留自己的焦点和命令。

## 4. 行为与状态模型

按业务顺序排列，存在 PendingContent 时追加一个独立节点，再过滤不可见节点，并按需反转。
首尾、奇偶、交替侧和 PendingContent 相邻间距都按最终顺序计算。只有 PendingContent 时显示一个节点且没有连接线。
清空数据不清除 PendingContent。独立节点不进入业务集合，也不接受业务项的内容模板。

## 5. 视觉与主题模型

水平和垂直共用模板。纵向有任何可见标签时，所有节点共用双侧布局。水平方向每个可见节点等宽，长文本在槽内换行。
方向、模式、RTL 和连接线的精确规则见[方向与布局设计](orientation-layout-design.md)。
[语义部件](semantic-part.md)保留 root、item、itemWrapper、itemSection、itemHeader、itemLabel、itemContent、itemIcon 和 itemRail。
标题与正文均通过 ContentPresenter 定制，连接线不参与命中。

## 6. 控件家族或集成关系

`AtomUI.Controls` 承担容器、测量与顺序计算。桌面包提供 TimelineItem、默认图标、主题和语义部件。
内部 ScrollViewer 保持垂直 Auto、水平 Disabled 和原有滚动链配置。节点内按钮和链接仍可交互。

## 7. 兼容性不变量

切换方向、模式和主题不更改源集合。隐藏节点不占槽位。改变图标模板不重建业务容器。
使用专用语义样式定制，不依赖内部类名或模板节点顺序。旧属性迁移见[变更记录](changelog.md)。

## 8. 专项模型

`PendingIconTemplate`、`IndicatorIconTemplate` 与 `IconTemplatePresenter.IconTemplate` 均使用 `IIconTemplate`。
可在 AXAML 声明 `IconTemplate`，也可传入 `IconFuncTemplate` 或自定义实现。每次构建都应返回独立的图标。
`TimelineItemLabelStyle` 以 `ContentPresenter` 为目标，仅定制 `itemLabel`。空白标签不占位。

业务事件与待处理记录采用独立模板。以下示例中的 PendingContent 由 CurrentTask 的值决定。

```xml
<atom:Timeline ItemsSource="{Binding Events}" PendingContent="{Binding CurrentTask}">
    <atom:Timeline.ItemTemplate>
        <DataTemplate x:DataType="vm:Event">
            <TextBlock Text="{Binding Description}" TextWrapping="Wrap" />
        </DataTemplate>
    </atom:Timeline.ItemTemplate>
</atom:Timeline>
```

## 9. 文档导航与验证策略

[实现原理](implementation.md)说明容器和资源释放。验证覆盖源集合更新、重挂和重套模板、
方向与模式、运行时切换设计语言、九个语义部件的路由及 NativeAOT 下的 Gallery 消费。
