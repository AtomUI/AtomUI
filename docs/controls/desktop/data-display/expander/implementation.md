# Expander 桌面版实现原理

## 1. 实现定位

默认模板把标题输入、正文呈现和可见性动效分开。展开值、方向、可取消事件和展开自动化模式由
Avalonia 基类负责。控件增加触发范围、外观、焦点形状和模板释放逻辑。公开用法见[架构设计](overview.md)，
模板演进见[变更记录](changelog.md)。

## 2. 源码文件结构

[控件目录](../../../../../src/AtomUI.Desktop.Controls/Expander/)中，`Expander.cs` 持有属性和事件处理入口，
`ExpanderPseudoClass.cs` 记录选择器名称，`Expander.SemanticParts.cs` 声明语义部件。
`ExpanderToken.cs` 描述[组件 Token](token.md)，[默认模板](../../../../../src/AtomUI.Desktop.Controls/Expander/Themes/ExpanderTheme.axaml)
负责视觉层次和状态选择器。三套语言各自的 `ExpanderTokenRule` 提供取值。

## 3. 核心类职责

`Expander` 提供输入和状态，`IconButton` 处理按钮点击，`ContentPresenter` 在模板作用域内展示用户数据。
`ContentViewport` 控制正文的可见长度和裁剪。动效时钟、布局租约和终态由
[共享内容展开机制](../../../../architecture/systems/control-infrastructure/content-expansion.md)管理。

## 4. 状态与数据流

输入通过 `SetCurrentValue(IsExpandedProperty, …)` 请求切换。基类处理取消与属性通知，并维护
`:expanded`、`:up`、`:down`、`:left`、`:right`。模板把展开状态绑定到 `Motion.IsVisible`。
图标旋转响应相同的方向和展开状态。业务事件与可见性动效使用各自的时序。

`HeaderPadding` 和 `ContentPadding` 的非空状态分别驱动 `:custom-header-padding` 和
`:custom-content-padding`。前者同时决定图标间距。默认箭头来自模板编译绑定的空值回退，
不会清除或替换应用的 `ExpandIcon` 绑定。普通字符串交给呈现器自动换行，用户模板仍取得原始数据。

## 5. 组合结构模型

```text
Expander
└─ PixelAlignedBorder PART_Frame
   └─ ExpandableContentPanel PART_MainLayout
      ├─ LayoutTransformControl PART_HeaderLayoutTransform
      │  └─ PixelAlignedBorder PART_HeaderDecorator
      │     └─ DockPanel PART_HeaderLayout
      │        ├─ IconButton PART_ExpandButton
      │        ├─ ContentPresenter PART_AddOnContentPresenter
      │        └─ ContentPresenter PART_HeaderPresenter
      └─ ContentViewport PART_ContentViewport
         └─ ContentPresenter PART_ContentPresenter
```

| 协作节点 | 职责及替换边界 |
| --- | --- |
| `PART_Frame` | `DashedBorder` 兼容类型。圆角裁剪覆盖所有背景，并提供焦点轮廓的外角。 |
| 标题布局和旋转宿主 | 主布局先停靠标题，视口填充剩余空间。标题布局先预留图标，再从末端预留附加内容，标题填充剩余宽度。 |
| `PART_HeaderDecorator`、`PART_ExpandButton` | 标题输入和图标点击的识别目标。自定义模板省略其中一个时，对应入口不可用。 |
| 标题和附加呈现器 | 各自接收内容及数据模板。附加槽为空时不占尺寸。 |
| 视口和正文呈现器 | 视口内的正文负责分隔线、背景、对齐和内边距。视口自身模板另有同名呈现器，查找正文必须匹配模板所有者。 |

这些名称属于默认模板的稳定协作契约。替换模板应保持[语义部件](semantic-part.md)的类型和路由。
控件没有集合、生成容器、弹层或异步数据源。

## 6. 生命周期与模板接入

套用模板时保存当前名称作用域并监听模板根移除。图标点击由类级路由处理器按当前部件身份判断，
按钮不持有指向面板的 Click 委托。临时脱离可能复用模板，不能仅因模板属性暂时为空就销毁部件。

实际移除时解除视觉集合监听，释放旧部件在宿主上的属性选择器订阅，再从旧布局分离基类登记的标题和正文呈现器。
基类会持有最后登记的呈现器直到下一次登记。断开这两条父子连接后，旧框架和按钮可独立回收。
最后清空名称作用域。重新挂载时由视口按当前值建立布局，旧动画不能写回新模板。

## 7. 交互与事件处理

隧道路由记录最近一次左键按下是否来自正文。焦点已在面板上时，第二次点击不会重复触发获得焦点事件，
因此仅在获得焦点时判断来源不足以区分正文与标题。非指针聚焦重新启用标题按键。
键盘事件要求来源为面板自身，且不带修饰键。

标题按下和触摸轻击都沿实际命中节点向上查找当前标题。遇到可聚焦子控件就交由它处理。
鼠标走按下路径，触摸和笔走轻击路径，滚动拖动不会在按下时切换。图标的 Click 只匹配当前可见按钮。
自动化同级对象保留基类角色和操作，字符串标题作为名称的最后来源。

## 8. 内部算法与关键流程

| 物理展开方向 | 标题位置 | 正文分隔线 | 动画轴 |
| --- | --- | --- | --- |
| Down | 上 | 顶边 | 高度 |
| Up | 下 | 底边 | 高度 |
| Left | 右 | 右边 | 宽度 |
| Right | 左 | 左边 | 宽度 |

RTL 下先交换左右局部方向，再由布局镜像映射到物理位置。横向标题顺时针旋转 90°，
焦点外角按局部方向与实际框架圆角计算。分隔线厚度取 `BorderThickness.Bottom`，只随边框、
外观和方向变化。收起时随视口隐藏，动效期间不重算厚度。

内部布局 [ExpandableContentPanel](../../../../../src/AtomUI.Desktop.Controls/Primitives/ExpandableContentPanel.cs)
沿用 `DockPanel` 的停靠规则和样式键。约束变化可能触发重新测量，同时保留上次的排列结果。
此时面板比较测量前后标题占用的高度（上下停靠）或宽度（左右停靠）。占用变化时，面板请求重新排列，
即使外框尺寸不变，正文视口也会贴合新的标题边缘。

`InlineExpand` 与 `InlineCollapse` 在自然排版尺寸上改变可见长度与透明度。快速反向沿用当前进度，
切换方向或关闭动效释放原布局租约。文字可用宽度由展开时的约束确定，不能随动画每帧重新排版。

## 9. 资源、性能与 AOT 边界

主题通过 `ExpanderTokenResource` 和模板绑定取值。图标由类型明确的图标提供器创建。
模板退役时复用框架适配器 `ReleaseTemplatedParentTheme`，控件不自行查找框架私有成员。
输入只检查命中点的祖先链。重套模板的释放逻辑不进入动画帧。

## 10. 维护不变量

- 只接受当前模板的按钮点击。清空模板后不保留旧视口和标题布局。
- 圆角由外框统一裁剪。分隔线属于正文，四个方向均贴着标题。
- 应用显式值、样式和绑定保持独立。实例覆盖不得写回共享资源。
- 样式和模板切换后，正文首次显示和再次展开均使用同一个语义目标。

## 11. 测试与验证

`AtomUI.Performance --verify-expander-states` 检查槽位、重用、间距和方向位置。
`--suite expander` 对照六个创建场景。交互验收保留 Gallery 方向示例的 300 DIP 高度及换行文本，
覆盖焦点、取消、触摸、嵌套、双向布局、重套和离页回收。在实际桌面窗口核对圆角、分隔线、
中间帧和反转。模板释放、编译绑定和语义样式同时在发布的 NativeAOT 宿主执行。
