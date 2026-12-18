# Separator 桌面版实现原理

## 1. 实现定位

桌面主题决定哪些元素可见、用什么值绘制，模板面板负责几何分配，线段独立绘制。
对外行为见[架构设计](overview.md)，接口变动见[变更记录](changelog.md)。

## 2. 源码文件结构

- [共享控件](../../../../../src/AtomUI.Controls/Separator) 中的 `AbstractSeparator.cs` 声明属性，
  `SeparatorEnums.cs` 和 `SeparatorPseudoClass.cs` 定义线型、位置与状态名。
  `SeparatorPanel.cs` 和 `SeparatorLayout.cs` 实现布局，`SeparatorRail.cs` 负责绘制。
- [桌面控件](../../../../../src/AtomUI.Desktop.Controls/Separator) 中的 `Separator.cs` 提供两个入口，
  `SeparatorToken.cs` 声明取值，`Separator.SemanticParts.cs` 声明语义区域，
  `Themes/SeparatorTheme.axaml` 定义模板和状态样式。

## 3. 核心类职责

`AbstractSeparator` 维护 `:has-title` 并把影响几何的属性变化传给当前模板根。
`SeparatorPanel` 从模板父级读取布局输入，直接排列三个子元素。根控件不缓存旧模板部件。
`VerticalSeparator` 使用方向属性元数据和样式键复用同一条路径。

## 4. 状态与数据流

水平且有标题的主题分支提供显隐、字号、字重、文字留白和默认边距比例。
`IsPlain` 只替换字号与字重。竖线分支提供横向占位和默认上下内缩。
`TemplateBinding` 把有效值传给标题与线段。主题改变和局部覆盖走相同的属性通知路径。

## 5. 组合结构模型

```text
Separator / VerticalSeparator
└── SeparatorPanel
    ├── PART_RailStart
    ├── PART_Title
    └── PART_RailEnd
```

| 协作节点 | 边界 | 职责 |
| --- | --- | --- |
| SeparatorPanel | internal-observable | 模板内部布局，按固定顺序识别三个子元素 |
| PART_RailStart、PART_RailEnd | template-stable | 两条 SeparatorRail 各绘制一个线段 |
| PART_Title | template-stable | TextBlock 显示文字，窄宽时裁剪并省略 |

公开定制使用[专用语义样式](semantic-part.md)。完整模板中，若两个同名 `SeparatorRail` 与标题 `TextBlock` 共享同一个普通 `Panel` 父节点，
控件按名称识别三者，沿用默认布局计算。测量保留外部容器占用的空间，排列使用该面板的实际尺寸。
构建新模板时释放旧节点。使用 Grid 或其他自定义布局容器时，由容器自行排列。

## 6. 生命周期与模板接入

主题将状态 Setter 作用于控件本身，再由模板绑定传递给文字节点。这样条件选择器只观察控件自身，
旧标题无需跨模板监听宿主属性。模板替换后面板通过当前模板父级读取输入。
卸载与重挂由框架管理模板绑定和动态资源的订阅。

## 7. 交互与事件处理

分隔线没有独立的指针、键盘、选择或动画状态。标题方向随布局方向变化，物理边位置保持稳定。

## 8. 内部算法与关键流程

- 无标题横线高度为起始段有效线宽的三倍。有标题时取标题期望高度与参与线段有效宽度的最大值。无界宽度按
  （文字自然宽度 + 两侧留白）÷ 0.75 请求，使排列后仍能显示完整标题。
- 文字和两侧留白最多占总宽的四分之三。每侧留白最多占该区域的三分之一。居中时平分剩余宽度，
  显式靠边距离落在标题布局框近端，短线只使用扣除留白后的剩余宽度。RTL 下将物理边映射到局部坐标。启用布局舍入时对文字起点、宽度和
  线段长度按布局比例取整，避免起点与尺寸独立取整导致越界。
- 竖线宽度为至少 1 DIP 的线宽加横向占位，无界高度取一个 em。上下内缩按可用高度截断，
  第一段承载竖线，第二段归零。
- 方向、线宽、字号、水平留白或竖线占位变化需要重新测量。位置、比例、方向镜像与上下内缩变化
  需要重新排列，面板外框不变时也要重新分配子元素。

## 9. 资源、性能与 AOT 边界

[布局 Token](token.md) 通过作用域主题资源解析。模板节点固定，语义描述和专用样式在构建时生成。
每条线段缓存一支画笔，画刷、线宽或线型变化即失效，绘制时另核对缩放后的粗细。空区域、
空画刷和零线宽跳过绘制。布局尺寸始终使用 DIP。

## 10. 维护不变量

默认模板和具名普通面板共用布局算法，测量与排列使用相同的标题宽度上限。隐藏与归零不改变静态标记数量。
保留自动内缩与显式零的区别，并允许宿主用 Custom 接管外距。

## 11. 测试与验证

沿原始 Gallery 示例检查语义样式、长标题和两种布局方向。验证同一实例切换设计语言、替换模板、
卸载重挂及旧节点回收。使用 Separator 性能场景和 Gallery 导航测量前后成本。
涉及模板及生成契约时检查 NativeAOT 发布和启动。
