# InfoFlyout 桌面版实现原理

## 1. 实现定位

InfoFlyout 是 Gallery 中普通内容弹层的名称。控件家族由非视觉的 `Flyout`、可选的触发宿主和按需创建的
Presenter 组成。公开用法见[架构设计](overview.md)，契约变化见[更新记录](changelog.md)。

## 2. 源码文件结构

[Flyouts 目录](../../../../../src/AtomUI.Desktop.Controls/Flyouts)按协作对象组织。

| 文件 | 职责 |
| --- | --- |
| `Flyout.cs`、`PopupFlyoutBaseReflectionExtensions.cs` | 开关与定位会话、Popup 工厂、固定的框架成员访问 |
| `FlyoutHost.cs`、`FlyoutStateHelper.cs` | 配置交接、触发器、焦点与延迟请求 |
| `FlyoutPresenter.cs`、`FlyoutHost.SemanticParts.cs` | 普通内容、箭头和跨视觉根的部件标记 |
| `FlyoutItemsSource.cs`、`MenuFlyout.cs`、`TreeViewFlyout.cs` | 稳定集合视图和呈现器连接 |
| `MenuFlyoutPresenter.cs`、`TreeViewFlyoutPresenter.cs` | 菜单项与树节点的布局、输入及路由事件 |
| `Themes/`、`FlyoutHostToken.cs`、`MenuFlyoutPresenterToken.cs`、`TreeViewFlyoutPresenterToken.cs` | 静态模板、间距、尺寸和表面外观 |

## 3. 核心类职责

`FlyoutHost` 把内容控件作为锚点。它与 `DropdownButton`、`SplitButton` 都通过 `FlyoutStateHelper` 处理输入。
`IFlyoutConfigurationOwner` 允许当前宿主在交接前释放独有的绑定与事件。每个 Flyout 同时只有一个配置所有者。
定位目标决定当前资源作用域，实际弹层的显示、翻转、遮罩与退出动效由 `Popup` 负责。

## 4. 状态与数据流

触发器确认锚点有效后，先释放其他宿主的配置，再由发起方接管。释放可能引发 `Closed`，回调返回后必须重新核对
锚点、实例和所有者。共享同一实例的其他宿主不能通过挂载覆盖当前配置，也不能通过卸载关闭当前弹层。

菜单和树的 `ItemsSource` 驱动各自的 `ItemCollection`。`FlyoutItemsSource` 将同一集合包装为稳定的列表，
通过弱事件传递集合变化。这样替换数据源时，呈现器仍能看到新的底层列表。替换呈现器时先移除旧监听和仍由
适配器持有的 `ItemsSource`，再把已有容器交给新呈现器。

## 5. 组合结构模型

| 入口 | 运行时组合 |
| --- | --- |
| `FlyoutHost` | 模板中的 `PART_ContentPresenter` 展示锚点。弹层挂在定位目标的逻辑树下 |
| `Flyout` | Popup → FlyoutPresenter → ArrowDecoratedBox 的内容、箭头与边框 |
| `MenuFlyout` | Popup → MenuFlyoutPresenter → PART_ArrowDecorator → MenuPopupScrollHost → PART_ItemsPresenter |
| `TreeViewFlyout` | Popup → TreeViewFlyoutPresenter → PART_ArrowDecorator → ItemsPresenter |

普通内容的语义标记在创建和套用模板时加入，避免污染共享箭头框体。应用通过[专用语义样式](semantic-part.md)定制。

## 6. 生命周期与模板接入

首次打开时才创建 Popup 和呈现器，普通关闭保留可复用内容。菜单和树通过 `BindItemsPresenter` 连接运行时目标，
共享项模板、容器主题、箭头、动效和固定显示的单向传递。菜单再连接滚动和子菜单弹层选项，导航菜单沿用此路径。
`FlyoutPresenterTheme` 在首次打开前可以预设，实例化后可替换。清空时释放局部主题值，恢复当前样式查找。

## 7. 交互与事件处理

Click 使用按钮自身的 Click 语义，其他锚点响应指针或键盘。Hover 在锚点和弹层之间移动时撤销等待中的关闭。
进入和离开计时器按需创建，停止时解除 Tick。切换实例、锚点、触发方式或离树都会停止等待。
Focus 等待当前输入分发完成再检查焦点，处理前校验原订阅和弹层身份。

菜单使用 `MenuContainer` 准备和清理容器。树节点由 `TreeView` 负责动效属性和回收。
菜单点击由呈现器路由并转发至菜单弹层，树节点在呈现器上触发 `TreeViewItemClicked`。

## 8. 内部算法与关键流程

同一目标的打开请求不会重复触发开关事件。退出动效中重开时取消退出。取消打开或在 `Opening` 内替换实例时，
清理原来的逻辑父级和定位关联。关闭回调同步发起另一轮打开后，新定位会话保留自身的目标与资源。
固定预览的临时关闭和恢复遵循 [Popup 钉住打开设计](../../other/popup/popup-pinned-open-design.md)。

箭头方向使用请求方位或原生方位、锚点、重力和实际翻转状态。改变锚点或重力须同时更新有效可见性和方向。
`MarginToAnchor`、箭头占位和内容内边距分别参与定位与布局。测量时分开记录箭尖净距和主体边缘距离。

## 9. 资源、性能与 AOT 边界

非视觉 Flyout 通过定位目标监听资源。默认阴影和动效时长使用 Template 优先级，Pointer 的资源偏移使用
Style 优先级。关闭或取消打开时释放订阅。等待可见的固定弹层保留会话，直到实际打开或取消等待。
Popup 通过逻辑父级查找资源，打开会话负责转发目标的资源变化。动效配置见[共享弹层接入契约](../../../../architecture/systems/motion/popup-motion.md)。

框架私有工厂、回调和默认目标清理集中在固定成员适配器。调整这些路径时核对实际框架签名、裁剪保留和发布产物。
模板与 Token 使用编译期注册，详见 [Token 设计](token.md)。

## 10. 维护不变量

- 旧宿主、旧集合和旧定位目标无法改变当前弹层。解除绑定后旧页面可回收。
- 祖先隐藏、禁用和锚点离树时，固定显示不能阻止资源清理。
- 改变主题、密度或箭头方向不改变数据身份、触发策略和点击通知次数。

## 11. 测试与验证

复用 Flyouts 和 InfoFlyout 状态检查验证延迟创建、呈现器复用与释放。通过真实窗口验证宿主交接、回调重入、
焦点、滚动、主题更新、固定显示与独立 PopupRoot。结构调整须覆盖菜单、树、导航和筛选派生路径。
临时验收与清理见[单元测试与验收规范](../../../../engineering/development/test-value-and-lifecycle.md)。
