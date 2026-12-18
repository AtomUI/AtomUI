# ScrollViewer 桌面版架构设计

## 1. 控件定位

`AtomUI.Desktop.Controls` 包的同名命名空间提供 `ScrollViewer`、`ScrollBar` 与 `ScrollBarThumb`。
前者限制内容的可见区域，向应用报告可滚动范围和偏移。每根滚动条表示一个方向，也可独立绑定数值。

## 2. 设计语言

普通模式持续显示可用滚动条。Lite 模式以细滑块提示滚动范围，悬停或按下滑块时立即开始加粗。
两种模式都可以覆盖内容。需要对齐内容右边界并为滚动条留出固定区域时，使用普通模式并关闭自动隐藏。

## 3. API 与契约模型

`Extent`、`Viewport`、`Offset` 和 `ScrollChanged` 沿用 Avalonia。先由水平、垂直方向各自的
`ScrollBarVisibility` 决定哪些滚动条可见，再应用下列显示策略。独立滚动条使用
`Minimum`、`Maximum`、`Value` 和 `ViewportSize`；从 `Scroll` 事件可区分翻页、拖动和拖动结束。

| IsLiteMode | AllowAutoHide | 内容布局 | 指针离开视口后 |
| --- | --- | --- | --- |
| False | False | 为可见滚动条留位 | 保持可见 |
| False | True | 覆盖内容 | 保持可见 |
| True | False | 覆盖内容 | 保持可见，滑块恢复细条 |
| True | True | 覆盖内容 | 无拖动且两轴都收起后淡出 |

## 4. 行为与状态模型

原生只读 `IsExpanded` 表示单条的展开状态。Viewer 的同名属性汇总两个方向，任一展开即为真。
启用自动隐藏时，指针一进入视口就显示 Lite 滚动条。进入滚动条后才开始 `ShowDelay`，默认 500 毫秒。
短暂经过、尚未展开便离开视口时可立即隐藏。已展开时，移出滚动条开始 `HideDelay`，默认 2 秒。
拖动时移出视口仍保持可见，在外部释放或失去捕获时再等待收起。零延迟仍由事件循环处理。

关闭自动隐藏会取消等待并立即展开。重新开启后，各轴根据指针位置同步状态。
`IsMotionEnabled` 只控制过渡效果。展开时刻、滑块粗细和透明度变化的完成时刻可以不同。

## 5. 视觉与主题模型

两轴共享 `ScrollViewerToken` 的粗细、内距和滑块颜色。通过 `ThemeConfigProvider` 统一一片区域时，
其中的嵌套实例也会采用该配置。仅定制一个实例时，使用 `ScrollBar` 的
[`track` 与 `thumb` 专用样式](semantic-part.md)，分别设置轨道背景和滑块外观。

## 6. 控件家族与集成

`ScrollViewer.IsLiteMode` 是附加属性，默认值为 `false`，不自动继承。
宿主模板负责转发到 Viewer，Viewer 再向两轴和滑块传递。Avalonia 原生模板与内部指示条使用独立模板。
嵌套滚动区域是否把边界上的滚轮输入交给外层，取决于 `IsScrollChainingEnabled`。

## 7. 兼容性不变量

派生类可重写 `AbstractScrollBar.OnIsExpandedChanged(bool oldValue, bool newValue)`。
仅原生状态实际改变时调用一次，回调内已可读取新值。基类默认实现为空，无需调基类来维持计时器。
关心每次策略变动的派生类应另行观察 `AllowAutoHideProperty`。设置策略而展开状态保持不变时不会触发展开回调。

## 8. 按宿主配置延迟

以下片段使用 `xmlns:atom="https://atomui.net"`。限定到指定 Viewer 模板内的滚动条，
可分别控制两轴的展开与收起时间，也能避免改动内容里的嵌套滚动区。

```xml
<atom:ScrollViewer Classes="delays" Width="260" Height="120"
                   IsLiteMode="True" AllowAutoHide="True"
                   HorizontalScrollBarVisibility="Auto" VerticalScrollBarVisibility="Auto">
    <atom:ScrollViewer.Styles>
        <Style Selector="atom|ScrollViewer.delays /template/ atom|ScrollBar">
            <Setter Property="ShowDelay" Value="0:0:0.150" />
            <Setter Property="HideDelay" Value="0:0:0.250" />
        </Style>
    </atom:ScrollViewer.Styles>
    <Border Width="640" Height="900" />
</atom:ScrollViewer>
```

## 9. 文档导航与验证策略

- [实现原理](implementation.md)覆盖布局、模板替换与捕获处理。验收时对照上表测量视口，核对状态通知、短停、拖出与释放。
- [Semantic Part 契约](semantic-part.md)给出 AXAML 示例。应编译样式，并验证实际命中和宿主隔离。
- [Token 设计](token.md)说明局部主题与样式优先级。切换局部主题时需检查悬停及按下颜色。
- [变更记录](changelog.md)记录契约变化。调整源码或模板时同步核对各文档与代码示例。
