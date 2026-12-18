# SplitView 桌面版架构设计

## 1. 控件定位

`AtomUI.Desktop.Controls.SplitView` 在同一视图中排列侧面板和主内容。常见用途是可折叠导航或检查器。
应用通过 `Pane` 提供侧面板，通过 `Content` 提供主内容。

## 2. 设计语言

Ant Design、PrimeNG 和 Shadcn 共享同一个模板、交互和状态模型。颜色、面板长度和动效默认值来自当前作用域的主题。

## 3. API 与契约模型

| 属性 | 用途 |
| --- | --- |
| `IsPaneOpen` | 默认关闭。默认双向绑定，显式指定的绑定模式优先。 |
| `PanePlacement` | 使用物理边 `Left`、`Right`、`Top` 或 `Bottom`。 |
| `DisplayMode` | 默认 `Overlay`。覆盖模式把面板放在主内容上方，内联模式给面板留出空间。 |
| `OpenPaneLength`、`CompactPaneLength` | 展开长度和紧凑长度，默认分别为 320 和 48 DIP。 |
| `PaneDismissTriggers` | 默认 `All`，可组合 `PointerOutside`、`Escape`、`Back`。设为 `None` 时保留程序主动关闭。 |
| `UseLightDismissOverlayMode` | 控制覆盖层是否变暗。透明覆盖层也会阻挡主内容上的指针输入。 |

下面的面板允许 Escape 和返回关闭，点击面板外部后保持展开。

```xml
<atom:SplitView IsPaneOpen="{Binding IsNavigationOpen}"
                PanePlacement="Left"
                DisplayMode="CompactOverlay"
                PaneDismissTriggers="Escape, Back">
    <atom:SplitView.Pane>
        <Button Content="导航" />
    </atom:SplitView.Pane>
    <TextBlock Text="工作区" />
</atom:SplitView>
```

## 4. 行为与状态模型

开合请求先触发可取消的 `PaneOpening` 或 `PaneClosing`。控件提交状态后立即触发 `PaneOpened` 或
`PaneClosed`，动效可能仍在进行。相同值不重复触发事件。取消用户的关闭请求时保留展开状态及绑定源。
如果应用已先写入业务状态，事件否决只约束控件。需要保证两端一致时，应在写入业务状态前校验。

## 5. 视觉与主题模型

`IsMotionEnabled` 控制动效。`PaneOpenMotionDuration` 和 `PaneCloseMotionDuration` 分别控制展开和收起，
非正时长立即完成。`PaneMotionEasing` 控制缓动。切换方向复用现有面板和内容，文本保持调用方的书写方向。

## 6. 控件家族与集成关系

面板和内容沿用 Avalonia 的模板与数据上下文契约。需要独立的跨层面板或嵌套推移时可使用 [Drawer](../../feedback/drawer/overview.md)。

## 7. 兼容性不变量

`Overlay` 和 `CompactOverlay` 仅在展开时响应自动关闭。`Inline` 和 `CompactInline` 完全由调用方控制开合。
禁用的关闭来源不会触发 `PaneClosing`。程序开合始终可用。

## 8. 指针与焦点

同一主指针必须在面板外按下并松开。右键、跨区松手和捕获丢失都不会关闭。面板内和弹出内容内的交互保持独立。
收起时，若焦点仍位于即将隐藏的区域，控件优先恢复到打开前的有效目标。用户已移动焦点时保留其选择。
完全折叠后的区域退出 Tab 导航，紧凑模式保留可用入口。

## 9. 文档导航与验证策略

查阅[实现原理](implementation.md)和[变更记录](changelog.md)。验收时联动四方向、四模式和绑定模式，
检查点击、Escape、返回、取消、切换方向及重新挂载。
