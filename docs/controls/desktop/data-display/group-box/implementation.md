# GroupBox 桌面版实现原理

参见[架构设计](overview.md)、[语义部件](semantic-part.md)、[Token 设计](token.md)和[变更记录](changelog.md)。

## 1. 实现定位

分组由一个 `ContentControl` 和一个静态模板构成。布局由模板负责，控件使用标题块的实际位置绘制背景和带缺口的边框。
标题位置和尺寸都可能在分组外部尺寸不变时改变。

## 2. 源码文件结构

| 文件 | 职责 |
| --- | --- |
| `GroupBox.cs` | 标题属性、可见状态、自动化节点、模板生命周期和边框绘制 |
| `GroupBox.SemanticParts.cs` | 四个可用专用 Style 定制的区域 |
| `GroupBoxToken.cs` | 内容、标题、图标间距与标题字重 |
| `Themes/GroupBoxTheme.axaml` | 静态模板、属性投影、方向和资源选择器 |
| 各设计语言桌面主题包的 `GroupBox/GroupBoxTokenRule.cs` | 从语言预设和全局值派生组件默认值 |

## 3. 核心类职责

`GroupBox` 只在有标题部件的模板上绘制分组外观。`IconPresenter` 负责给图标传递尺寸和画刷并断开被替换的图标。
`ContentPresenter` 接收正文或数据模板。`GroupBoxAutomationPeer` 在辅助技术查询时提供分组角色和名称。

## 4. 状态与数据流

`HeaderTitle` 是否包含非空白文字决定 `:has-title`，`HeaderIcon` 是否有值决定 `:has-icon`。
主题根据这两个状态隐藏对应节点。图标存在时才应用其画刷和尺寸资源。只有标题与图标同时存在时，才应用图文间距。
没有标题和图标时，整个标题块隐藏，布局同时收回该块的外边距。静态语义节点仍留在模板里。

`HeaderTitlePosition` 和 `FlowDirection` 共同决定标题块的对齐方式。右到左布局会镜像排列结果，
因此模板默认靠左，在从左到右布局选右侧或从右到左布局选左侧时切换为靠右。居中不受流向影响。

## 5. 组合结构模型

```text
GroupBox
└─ DockPanel PART_Frame
   ├─ Border PART_HeaderContent                    [header]
   │  └─ GroupBoxHeaderPanel
   │     ├─ IconPresenter PART_HeaderIconPresenter  [icon]
   │     └─ Panel → TextBlock PART_HeaderPresenter          [title]
   └─ ContentPresenter PART_ContentPresenter       [content]
```

| 节点 | 职责及稳定性 |
| --- | --- |
| `PART_Frame` | 内置模板的布局根，内部实现。外边距取 `BorderThickness`，为控件绘制预留空间。 |
| `PART_HeaderContent` | 缺口绘制接受任意 `Control`。内置模板采用顶部停靠的 `Border`，可替换模板省略它并自行绘制。 |
| `GroupBoxHeaderPanel` | 内部的 `DockPanel` 子类。以自然宽度测量图文组合，排列时把图标以外的剩余空间分配给标题。 |
| `PART_HeaderIconPresenter`、`PART_HeaderPresenter` | 图标与文字的静态承载节点。外部定制使用语义 Style。 |
| `PART_ContentPresenter` | 按 `ContentControl` 约定注册。接收内容、模板、内边距和两轴对齐。 |

## 6. 生命周期与模板接入

套用模板时从名称作用域查找标题块。它的 `Bounds` 或 `IsVisible` 改变会使分组绘制失效。
临时离开视觉树后可能复用同一个模板，因此以模板根从 `VisualChildren` 移除为释放时机。
这条路径也覆盖清空模板而没有下一次 `OnApplyTemplate` 的情况。

释放时取消两个事件订阅，通过现有 `ReleaseTemplatedParentTheme` 解除标题子树的模板选择器订阅，
再清空部件引用和几何缓存。基类保留最后注册的正文呈现器，直至下一次注册。
内置布局根移除时将该呈现器从旧面板分离，避免经由它保留旧标题。应用的 `Content` 和 `HeaderIcon` 值保持不变。

## 7. 交互与事件处理

标题不拦截内容输入。焦点、禁用和键盘导航由内容控件处理。辅助技术优先使用显式名称或关联标签，
否则读取未省略的完整标题。纯空白标题不提供名称。

## 8. 内部算法与关键流程

1. 框架测量模板根。外层 `DockPanel` 先给可见标题分配高度，再把余下空间交给正文。
   标题面板以无限水平空间测量单行文字，再将期望尺寸约束到实际可用空间。这让短标题在连续调宽时复用文本布局。
   排列阶段仍按最终宽度分配，标题超出剩余空间时省略。
   `Padding` 传入正文呈现器的同名属性，使对齐使用扣除内边距后的可用区。分组自身的 `Margin` 只由父布局消费。
2. 绘制时将可见标题块的实际矩形变换到分组坐标，取变换后的轴对齐包围盒。所有尺寸均为 DIP。
   外框从标题块的垂直中点延伸到控件底边。隐藏时从顶边开始。没有有效面积时跳过绘制。
3. `BorderUtils` 计算考虑缩放的绘制厚度。`RoundRectGeometryBuilder` 按描边中心线约束圆角并生成内外轮廓。
   默认背景使用内轮廓。外缘模式复用外轮廓，中线模式单独构造中线轮廓。
4. 边框使用外轮廓减内轮廓，再减标题矩形。没有内侧面积时保留外轮廓。零厚度只绘制背景。
   只有标题块可见且有上边框时需要缺口。缺口不改变底色。

## 9. 资源、性能与 AOT 边界

缓存键包括外框矩形、有效厚度、圆角和背景范围。轮廓更新时复用组合几何，水平移动标题时只更新矩形缺口。
画刷在绘制时读取，换色无需重建轮廓。缓存只属于当前控件，随模板移除而释放。

静态 AXAML、生成式资源和专用 Style 负责主题切换。模板退出通过已有框架适配入口释放样式，
控件不自行发现框架成员。发布验收要实际执行清空、重套和重复挂载。

## 10. 维护不变量

标题行的外边距不计入缺口。带图标的长标题应保留图标并受限于剩余宽度。标题移动不能依赖控件尺寸变化。
父控件的外边距和内容内边距各生效一次。语义部件定制后仍按真实排列矩形绘制。

## 11. 测试与验证

同时检查自动高度、显式约束、两轴对齐、空标题和图标替换。固定宽高切换位置及方向，核对旧缺口闭合和新缺口位置。
在明暗与紧凑模式下验证图标和标题的 Token、非对称圆角、透明背景及四个专用 Style 的命中。
保留控件引用，清空和重建模板后用弱引用检查旧标题子树，并验证正文和图标可重新挂接。
