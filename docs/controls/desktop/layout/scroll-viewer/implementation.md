# ScrollViewer 桌面版实现原理

## 1. 实现定位

本文说明滚动指标、拖动与主题之间的配合。对外行为见[架构设计](overview.md)，变更见[记录](changelog.md)。

## 2. 源码文件结构

- [基础层](../../../../../src/AtomUI.Controls/ScrollViewer)在 Avalonia 之上处理范围校正、拖动与动效开关。
- [桌面层](../../../../../src/AtomUI.Desktop.Controls/ScrollViewer)提供 Lite 模式、视口和语义部件。
- [主题目录](../../../../../src/AtomUI.Desktop.Controls/ScrollViewer/Themes)分别声明桌面控件模板、Avalonia 适配模板和透明翻页按钮。
- [内部指示条](../../../../../src/AtomUI.Desktop.Controls/Primitives/IndicatorScrollViewer)使用自己的局部主题。

## 3. 核心类职责

`AbstractScrollViewer` 保存两轴共享的拖动可见性与滚动条透明度。`AbstractScrollBar` 观察原生展开值，
处理单轴的范围与拖动生命周期。`ScrollViewportPresenter` 负责物理滚动指标；
启用逻辑滚动的内容自行解释项目单位。

## 4. 状态与数据流

内容尺寸及视口决定各轴最大值。Avalonia 将每根条的范围、视口、步长和数值关联到 Viewer，
`Track.Value` 双向绑定单条的 `Value`。拖动或点击翻页按钮改变数值后，Viewer 更新对应的偏移分量。
`AllowAutoHide` 由模板传给两条，Viewer 将其 `IsExpanded` 按逻辑或汇总。
`OnIsExpandedChanged` 在基类处理属性变化后取得旧值和新值，不回写原生状态。

## 5. 组合结构模型

```text
ScrollViewer
└─ ScopeAwareOverlayLayerPanel#PART_ContentHost
   └─ Grid#PART_ScrollLayout
      ├─ Panel#PART_ScrollContentHost
      │  └─ ScrollViewportPresenter#PART_ContentPresenter
      ├─ ScrollBar#PART_HorizontalScrollBar
      ├─ ScrollBar#PART_VerticalScrollBar
      └─ Panel#ScrollBarsSeparator

ScrollBar
└─ Border#Frame
   └─ Track#PART_Track
      ├─ ScrollBarThumb#PART_Thumb
      │  └─ Border#Frame
      ├─ ScrollBarRepeatButton#PART_PageUpButton
      └─ ScrollBarRepeatButton#PART_PageDownButton
```

| 节点 | 边界 | 职责 |
| --- | --- | --- |
| 内容宿主与视口 | internal-observable | 外层覆盖整个 Viewer，内层在覆盖模式下跨两行与两列 |
| 两轴滚动条 | template-stable | 保持原生命名，供 Viewer 订阅展开值 |
| 轨道与滑块 | template-stable | 外层 Border 带有轨道标记，滑块自身带有滑块标记，见[语义契约](semantic-part.md) |
| 翻页按钮与分隔角 | internal-observable | 前者透明且参与命中，后者只绘制两轴交界 |

内部节点用于理解和维护模板。变更稳定部件时同步核对控制逻辑、主题和文档。

## 6. 生命周期与模板接入

滚动条仅在自动可见模式订阅所属顶层的缩放变更，模式切换和脱离视觉树时解除对应订阅。
按下滑块时记录指针；在旧模板仍连接时释放滑块的捕获，让 `DragCompleted` 沿旧路由到达原生滚动条。
完成、重套或脱离均释放本条设置的拖动状态。另一轴的拖动仍可独立保持可见性。

整个视图移出逻辑树时，局部样式可能比捕获更早解除。原生计时器以结束拖动当时的有效
`HideDelay` 为准。若样式已解除，此次等待会使用默认值；重新挂载不会重启已经开始的等待。
在独立滚动条上直接设置的局部值不受样式解除影响。

## 7. 交互与事件处理

原生滚动条控制进入、移出和拖动完成后的计时。滑块模板根据 `:pointerover` 和 `:pressed`
设置颜色与厚度。Viewer 主题联合检查 Lite 模式、允许自动隐藏、未展开、无拖动且指针在外，
只有同时满足这些条件才将目标透明度设为零。启用自动隐藏且任一轴展开时显示分隔角。

## 8. 内部算法与关键流程

物理内容为空时，视口同时更新范围与可见尺寸。禁用某方向滚动时，该方向的物理范围不会超出可见尺寸。
自动模式下，单轴最大值与最小值之间不足或等于一个物理像素的差异按舍入误差处理。
逻辑滚动的一个单位可能对应完整项目，必须跳过该校正。

## 9. 资源、性能与 AOT 边界

粗细、颜色与过渡时长由[主题令牌](token.md)和主题样式管理。过渡声明在样式 Setter 中。
展开观察与拖动结束依赖 Avalonia 公开事件，不访问私有计时器。视口内部兼容层对物理指标使用固定签名委托，
升级 Avalonia 时需复核对应成员及裁剪保留。

## 10. 维护不变量

保持两个模板中同名 `Frame` 的职责区分。不要给透明翻页按钮禁用命中，不要把拖动状态存成不分轴的局部覆盖值。
滑块重新套用模板后应可再次拖动；移除一个滚动条不能阻止另一条的延迟收起。

## 11. 测试与验证

运行性能宿主的 `--verify-scrollviewer-states` 验证双轴布局、拖动可见性、浮层释放与动效转发。
用真实指针检查失捕、模板移除、嵌套滚轮传递及两轴错峰收起。Gallery 的 FloatButton 页面可检查内容与浮层的相对位置。
影响固定成员或资源注册的修改还需验证相应裁剪或 NativeAOT 目标。
