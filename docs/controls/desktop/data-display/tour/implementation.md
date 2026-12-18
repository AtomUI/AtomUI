# Tour 桌面版实现原理

本文档描述 Tour 桌面版的内部实现范围、源码职责、状态流、生命周期、资源边界和维护规则。公共设计与 API 契约见 [Tour 桌面版架构设计](overview.md)，Semantic Part 契约见 [Tour Semantic Part 契约](semantic-part.md)，变化记录见 [Tour Changelog](changelog.md)。涉及控件 Token 的实现应同时阅读 [Tour Token 设计](token.md)。

## 1. 状态与数据流

`Tour` 维护打开请求和索引。`TourStepsView` 是 `ItemsControl`，负责生成卡片、更新页脚并把导航请求交给 Tour。
`PART_Popup` 承载卡片，`PART_ArrowDecorator` 根据实际放置方向和翻转结果显示箭头。
模板通过 `CurrentStyleType` 统一卡片与导航按钮的样式。视图不维护第二份选择索引。

`StepCollection` 先把集合编辑交给现有项呈现器，再由 Tour 确定总数和当前项。这个顺序保证空集合收到第一步时，
挂起的打开请求不会让同一个容器同时经过初始物化和增量添加。切换数据源后重新计算索引。
已显示的步骤发生移动时按对象身份定位，数据相等的不同对象仍是不同步骤。

当前步骤的选项按局部值、控件有效值的顺序取值。自定义数据的 `DescriptionTemplate` 只替换说明区。
直接声明的步骤自行呈现内容。只有当前项需要通知 Tour 重新计算有效设置，切换时先退订旧项。

## 2. 弹层与输入

`OnTemplateChanged` 在旧模板拆除前释放展示资源，保留打开请求。`OnApplyTemplate` 解除旧弹层事件、
清空旧视图的容器和操作，再把当前步骤投射到新模板。卸载时即使钉住也会关闭。详见[钉住打开契约](../../other/popup/popup-pinned-open-design.md)。

切换时，`BringIntoView` 可以先改变滚动偏移，下一次布局才更新目标位置。用目标变换后的矩形和裁剪范围判断是否可见。
目标尚未进入视口时暂时居中，布局完成后交给 Popup 定位。遮罩先求目标可见区域，再变换到遮罩坐标系并扩展间距。
`TourLayer` 根据 `GapRadius` 的四个分量构造圆角路径，相邻圆角重叠时同比例缩小。
绘制和指针命中共用相同的遮罩几何。目标矩形单独保存动画终点，避免布局事件重复启动过渡。
`TourTheme` 将 `Gap` 绑定到 Popup 的内部 `PlacementTargetGap`，基础间距由 `PopupMarginToAnchor` 提供。
Popup 在处理方向镜像和翻转后选用实际一侧的间距，再约束到可见区域。其他弹层的附加间距默认为零。

同一 `VisualLayerManager` 复用一层遮罩。后打开的 Tour 先关闭原拥有者，再通过 `TourLayer.Attach` 取得逻辑归属。
关闭时 `Release` 只释放当前拥有者的遮罩。目标布局、卸载、窗口尺寸和键盘事件都随展示结束退订。
钉住状态通过模板绑定传递给 Popup。焦点仍在卡片中时，关闭会尝试恢复原焦点。层级见[视觉层规范](../../../../architecture/systems/rendering/visual-layers.md)。

## 3. 模板与语义部件

| 位置 | 部件与职责 |
| --- | --- |
| Tour 与 ArrowDecoratedBox | 弹层根、内容面板和箭头。内容面板来自装饰框模板。 |
| TourStep | 标题栏、标题、关闭按钮、封面和说明。 |
| TourStepsView | 页脚、操作区、指示器宿主。自定义操作随页脚进出视觉树建立和解除关联。按索引、总数和有效样式三者的组合去重，挂载后首次通知，脱离时清除上次状态。 |
| DefaultTourIndicator | 步骤数量改变时增删圆点。仅索引改变时更新前后两个圆点的激活状态。 |
| TourLayer | 以逻辑父链匹配跨根样式。遮罩可见性变化时通知语义预览重新获取跨根节点。 |

内置主题用常规选择器绘制默认样式。应用使用生成的[专用语义样式](semantic-part.md)。
动态圆点没有模板父级，圆点样式放在 `DotsLayout.Styles` 中，通过逻辑祖先读取指示器属性。
可替换的指示器只接收步数、索引、样式和动效的当前值，不保留到旧 Tour 的绑定。

## 4. 维护验证

使用带视觉层宿主的 AtomUI 窗口验证直接步骤与数据步骤、首次添加、移动与删除当前项、键盘导航、滚动裁剪、
重套模板和多实例接管。验证主题切换时同时检查卡片、导航和遮罩。运行时数据路径通过类型化接口与编译绑定实现，
无需按字符串扫描步骤属性。控件测试按[单元测试与验收规范](../../../../engineering/development/test-value-and-lifecycle.md)处置。

## 配色与对比度

Primary 风格的关闭图标在悬停与按下时取 Token `PrimaryCloseIconHoverColor`。它是主题配对：各语言的 `TourTokenRule` 以 `IndicatorOnFill` 规则，把 `ColorTextLightSolid` 配到关闭按钮的 `ColorBgTextHover`、`ColorBgTextActive` 叠在 `ColorPrimary` 面板上的底色，运行期不再求值。Primary 面板上下一步按钮的底色 `ColorWhite` 同样由 `SolidLabel` 规则与 `ColorPrimary` 配对。[实例配色与对比度](../../../../architecture/systems/theming/instance-surface-contrast.md)
