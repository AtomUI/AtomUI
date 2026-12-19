# Collapse 桌面版实现原理

## 1. 实现定位与源码分工

| 路径 | 职责 |
| --- | --- |
| `src/AtomUI.Controls/Collapse/AbstractCollapse.cs` | 选择模型、初始展开、生成容器与数据映射 |
| `src/AtomUI.Controls/Collapse/AbstractCollapseItem.cs` | 可选中面板的共享属性和 `SelectableMixin` |
| `src/AtomUI.Controls/Collapse/ICollapseItemData.cs` | 数据契约 |
| `src/AtomUI.Desktop.Controls/Collapse/Collapse.cs` | 桌面外观、容器作用域、首尾分隔线与圆角 |
| `src/AtomUI.Desktop.Controls/Collapse/CollapseItem.cs` | 面板输入、自动化、模板退役和间距覆盖 |
| `src/AtomUI.Desktop.Controls/Collapse/CollapseItemData.cs` | 桌面默认数据记录 |
| `src/AtomUI.Desktop.Controls/Collapse/Themes` | 组框架与面板的 ControlTheme |
| `src/AtomUI.Desktop.Controls/Collapse/Collapse.SemanticParts.cs` | 语义部件描述与选择器路由 |
| `src/AtomUI.Desktop.Controls/Collapse/CollapseToken.cs` | 组件 Token 定义 |
| `src/DesignLanguages` | 各语言的 CollapseTokenRule 与动效方案 |

## 2. 选择与数据

`SelectingItemsControl.Selection` 保存展开状态。`CollapseSelectionModel` 在数据进入集合时处理初始选择，
并在集合移动时保留移动区间内已选项的相对位置。相等的数据对象也能按位置区分。
初始值的读取时机与容器创建解耦。容器因更换模板重新生成时，由选择模型恢复当前状态。
手风琴启用前先取最小已选索引，再收缩为单选，避免保留最早点击但显示位置靠后的面板。

自带面板保留本地内容、绑定和模板。生成面板直接从条目取得正文，标题按 `ICollapseItemData`、
`IHeadered`、`IReadOnlyHeadered` 及普通数据的顺序解析。视觉对象只作为正文。
`ItemTemplate` 作用于正文，面板自身的显式 `ContentTemplate` 优先。
`ColorPickerCollapse` 通过初始选择入口读取 `IsOpen`。调色板的标题由 `IReadOnlyHeadered` 提供。

## 3. 模板与部件

| 所属模板 | 部件 | 类型与作用 |
| --- | --- | --- |
| Collapse | `PART_Frame` | PixelAlignedBorder 投影根背景、边框、内边距与圆角 |
| Collapse | `PART_ItemsPresenter` | ItemsPresenter 默认使用垂直 StackPanel |
| CollapseItem | `PART_MainLayout`、`PART_HeaderLayout` | ExpandableContentPanel 分配标题与视口，Grid 为标题保留可伸缩的中间列 |
| CollapseItem | `PART_HeaderDecorator` | PixelAlignedBorder 提供标题背景、内边距和焦点边界 |
| CollapseItem | `PART_ExpandButton` | IconButton 按阅读方向定位，空图标通过模板提供默认箭头 |
| CollapseItem | `PART_HeaderPresenter`、`PART_AddOnContentPresenter` | ContentPresenter 分别呈现标题与附加操作 |
| CollapseItem | `PART_ContentViewport` | ContentViewport 负责自然测量、裁剪和开合进度 |
| CollapseItem | `PART_ContentFrame`、`PART_ContentPresenter` | PixelAlignedBorder 绘制背景和顶边线，ContentPresenter 接收原始正文、模板及对齐设置 |

`CollapseItem` 与 [Expander](../expander/implementation.md) 共用内部布局 `ExpandableContentPanel`。
标题停靠在顶部。重新测量改变标题高度时，即使面板总高度固定，布局也会重新分配正文视口的起点和高度。

`CollapseItem` 是透明 Token 宿主。组设置在准备容器时投影，运行期间只更新当前容器。
标题和正文的间距分别以面板值、组值、主题值为优先顺序。显式零值仍然生效。
`:custom-header-padding` 与 `:custom-content-padding` 仅在存在面板或组覆盖时成立。
清除覆盖后 ControlTheme 立即读取当前尺寸、密度与语言的资源。参见 [Token 设计](token.md)。

## 4. 输入与状态提交

标题模式下的鼠标主键按下、触摸或笔的轻击、键盘 Enter 和空格都检查来源。
事件源必须属于当前模板的标题，子控件的操作不会向外层重复提交。图标模式由当前模板按钮接受操作。
正文点击可能让焦点停留在同一面板，隧道路由区分正文和标题的焦点来源。
面板使用 `SetCurrentValue` 保留绑定，选择模型协调相邻面板。自动化同时提供列表项选择和展开状态，
显式名称与标签优先于字符串标题。设置目标状态不会合成点击。

## 5. 边线与动效

每个非末项由外层边框绘制底线。正文顶线始终属于正文框，开合过程中随正文一起裁剪。
新建和索引变化时按位置计算边缘。数量变化还需更新索引未变的旧末项或新末项。
集合变化不需要遍历所有项来修正首尾状态。

`IsSelected` 驱动 `:selected`、标题活动色、箭头旋转及 `Motion.IsVisible`。
`InlineExpand` 与 `InlineCollapse` 从当前动效方案解析。正文可见时标题仅保留上圆角，
收起过程中仍按视口实际可见性处理，末帧才恢复标题下圆角。
自然高度、裁剪和动画反转由[共享内容动效](../../../../architecture/systems/control-infrastructure/content-expansion.md)负责。
手风琴互斥在选择变化时生效，无需等待动画结束。

## 6. 生命周期与 AOT

直接提供的面板可能跳过生成容器清理回调。离开逻辑父级时释放旧组提供的模板和外观，
生成面板再由容器清理入口撤销数据映射。语义作用域随容器归属建立与清除。
模板根实际移除时解除旧节点对宿主的主题订阅，并断开基类保留的呈现器与旧布局之间的连接。
临时卸载允许复用相同模板。旧按钮不能操作新模板。

属性与模板使用静态注册和编译绑定。语义样式由生成器提供，见[部件契约](semantic-part.md)。
模板退役复用已有固定框架成员适配器。发布验收需要在 NativeAOT 产物中执行换模板、切设计语言和样式命中。

## 7. 验证入口

`--verify-collapse-states` 验证箭头与附加内容的替换、正文视口复用、分隔线和间距。
`--suite collapse` 覆盖单项、多项、手风琴、嵌套与 Gallery 组合。
状态或模板改动还应在实际窗口核对输入、焦点、动效反转、资源回收及 ColorPicker 预设分组。
用户可见用法见[控件概览](overview.md)，升级说明见[变更记录](changelog.md)。
