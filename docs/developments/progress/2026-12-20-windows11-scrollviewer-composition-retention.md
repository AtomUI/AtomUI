# Win11 同帧卸载后 Avalonia 合成树保留兄弟节点

2026-12-20 · `release/6.0` · Windows 11 x64 10.0.26300 · .NET 10.0.8 · Avalonia 12.2.2 · `AntDesign.Light.Normal`

**状态为未解决。** [资源生命周期专项](../../../tests/AtomUI.ResourceLifecycle.Tests/WorkflowCases.cs#L27)登记在 `AtomUI.Desktop.Controls.ScrollViewer` 下，但 [Sibling](../../../tests/AtomUI.ResourceLifecycle.Tests/WorkflowCases.cs#L202) 实际构造的是 `Avalonia.Controls.ScrollViewer`。原始场景已证实存在强引用滞留，目前没有证据指向 AtomUI 的滚动逻辑。该问题独立于 Windows DWM 帧回调滞留。

## 最小复现

1. 在真实窗口中挂载 `StackPanel`。第一个子项为高 180 的 Avalonia ScrollViewer，内容为高 1600 的 Border。第二个子项为蓝色 48 × 48 的 Border。
2. 滚到底部并等到渲染完成，确认偏移量大于 50 且兄弟节点已加载。用弱引用跟踪后者。
3. 移除兄弟节点，滚回顶部，保留滚动控件的强引用。在同一轮 UI 操作里将父容器从窗口卸载。
4. 等待 600 ms，执行四轮推进窗口帧、完整 GC、等待终结器、再完整 GC。兄弟节点的视觉父节点已经为空，预期其可回收。

在仓库根目录运行 `python3 scripts/verification/lifecycle.py owners --select ScrollViewer`，比较 `removed-sibling-control` 和 `removed-sibling-after-frame`。前者同帧卸载，后者插入两帧后卸载。保留两者及原始保活条件。

## 直接证据

在 [ba3d0e3b4 的堆诊断](2026-12-20-windows11-resource-lifecycle-diagnosis.md#scrollviewerremoved-sibling-control) 中，保活的滚动控件通过 `ScrollViewportPresenter` 到达内容 Border，再从其 `_borderVisual` 沿 `_parent` 上溯至旧合成树祖先。祖先的 `Children` 仍包含兄弟节点的 `CompositionBorderVisual`，后者的 `Visual` 属性指回已移除的 Border。

| 对照 | 存活数 / 样本数 |
| --- | ---: |
| 独立父容器，同帧卸载 | 5 / 5 |
| 独立父容器，跨两帧卸载 | 0 / 5 |
| 回收时保持父容器挂载 | 0 / 5 |
| 用普通 Border 取代滚动控件，去掉滚动操作，同帧卸载 | 5 / 5 |
| 用空 StackPanel 取代滚动控件，同帧卸载 | 0 / 5 |

保活来源不变时，重新挂载原父容器后存活数归零。同一个父容器复用 8 次，只有末次移除的对象存活。保活多棵旧树时，每棵旧树均可能留下对象。

## 计时器修复后的复测

2026-12-20 在 Win11 上执行 `python3 scripts/verification/lifecycle.py owners`。同帧路径四轮的存活数为 `1 / 1 / 1 / 1`，唯一对象为 `Avalonia.Controls.Border`。释放外部保活来源后存活数为 0。跨帧路径为 `0 / 0 / 0 / 0`。这两条路径都实际执行，判据与修复前一致。

## 处置与复核

同帧用例维持原失败断言，跨帧用例维持原通过断言。没有跳过、放宽检查或提前释放发布者。后续应以当前 Avalonia 版本的最小程序核查合成子列表同步与脱离合成器的先后顺序，并对比 AtomUI ScrollViewer。修复验收要求在未重挂、未释放保活来源的情况下，同帧及跨帧两条路径均能回收。
