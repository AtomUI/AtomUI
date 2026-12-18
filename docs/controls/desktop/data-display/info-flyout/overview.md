# InfoFlyout 桌面版架构设计

本文档定义 `InfoFlyout` 桌面版的最新设计定位、公共契约、状态模型、视觉主题关系和兼容边界。通用控件研发约束见 [控件研发标准](../../../../engineering/development/control-development-guidelines.md)，内部实现原理见 [InfoFlyout 桌面版实现原理](implementation.md)，InfoFlyout Token 的专项设计见 [InfoFlyout Token 设计](token.md)，设计和契约变化记录见 [InfoFlyout Changelog](changelog.md)。

该控件的 Popup 钉住打开属于共享弹层契约，详见 [Popup 钉住打开设计](../../other/popup/popup-pinned-open-design.md)。本控件的语义 owner 为 `FlyoutHost`，其 `IsPopupPinnedOpen` 已公开（先例：AbstractColorPicker），供测试诊断与 Gallery 语义预览钉住弹层使用；设置为 true 时保持 Flyout open state 并 relay 到 Flyout Popup，设置为 false 时只解除关闭拦截。控件卸载、锚点失效、TopLevel 改变和模板重建仍按共享生命周期规则清理。

InfoFlyout 公开 5 个 Semantic Part（`root`、`popup.root`、`popup.container`、`popup.content`、`popup.arrow`），与 Ant Design Popover 的 Semantic Part 语义对齐（上游 `title` 槽位因 InfoFlyout 无标题节点而省略）；完整 Part 表、存在条件、Selector 用法与定制边界见 [InfoFlyout Semantic Part 契约](semantic-part.md)。

## 1. 控件定位

| 项 | 值 |
| --- | --- |
| NuGet 包 | `AtomUI.Desktop.Controls` |
| .NET 命名空间 | `AtomUI.Desktop.Controls` |
| AXAML 命名空间 | `https://atomui.net` |
| Gallery 页面 | `controlgallery/AtomUIGallery/ShowCases/DataDisplay/InfoFlyout` |
| 控件状态 | Stable |

InfoFlyout 是 AtomUI 桌面控件体系中的信息浮出层家族，用于从目标元素弹出普通内容、菜单内容或树形内容。

InfoFlyout 不负责 Dialog 模态系统、Tooltip 简短提示或导航菜单本体。这些职责应由业务层、组合控件或更专用的 AtomUI 控件承担。

主要源码入口：

- `src/AtomUI.Desktop.Controls/Flyouts`

## 2. 设计语言

Ant Design、PrimeNG 和 Shadcn 共用触发、定位、关闭和数据契约。样式、明暗和密度决定间距、颜色、描边及阴影。
例如 Shadcn 菜单使用带轮廓的阴影及独立边框，普通内容弹层使用 Popover 阴影。应用可以覆盖宿主或单独的容器主题。

## 3. API 与契约模型

| 入口 | 调用方提供的内容 | 使用场景 |
| --- | --- | --- |
| `FlyoutHost` | `Content` 是锚点控件，`Flyout` 是弹层 | 为已有控件附加触发行为 |
| `Flyout` | `Content` 是弹层正文 | 使用宿主，或通过 `ShowAt(target)` 直接打开 |
| `MenuFlyout` | 菜单项或数据源 | 命令、分组、子菜单及可滚动菜单 |
| `TreeViewFlyout` | 树节点或分层数据源 | 层级浏览与选择 |

`FlyoutHost.TriggerType` 默认为 `Click`。选择 `Hover` 时，`MouseEnterDelay` 和 `MouseLeaveDelay` 默认均为 200 毫秒。
`Focus` 跟踪锚点与弹层内的焦点。可通过 `ShowFlyout(immediately)` 和 `HideFlyout(immediately)` 控制是否跳过输入延迟。
宿主默认向上定位。独立使用 `Flyout` 时，`RequestedPlacement` 启用 AtomUI 定位，清空后使用继承的 `Placement`。

菜单和树接受直接添加的 `Items` 或绑定的 `ItemsSource`。设置数据源前须清空直接添加的项目，绑定期间集合只读。
`ItemTemplate` 描述数据，`ItemContainerTheme` 设置生成的容器主题，`FlyoutPresenterTheme` 设置整个菜单或树的呈现器主题。
后两项默认均为空，可在打开期间更换或清空。菜单点击由 `MenuFlyout.MenuItemClicked` 转发，树节点点击由
`TreeViewFlyoutPresenter.TreeViewItemClicked` 路由，事件携带实际容器。

### 打开与关闭动效配置

FlyoutHost 提供 OpenMotion/CloseMotion；托管组合在 Host 配置，独立 Flyout/MenuFlyout/TreeViewFlyout 使用 Flyout 继承的入口。

配置类型均为 `AbstractMotion?`，通过 AddOwner 复用 Popup 的现有属性注册，不启用逻辑树自动继承。未配置时采用本组件主题默认；显式 `null` 禁用对应方向，ClearValue 恢复主题默认，Style/绑定/本地值遵循正常优先级。

配置归属、继承边界与内存门禁见[共享弹层契约](../../../../architecture/systems/motion/popup-motion.md)；设计与源码/Gallery 的符合程度由[验证状态](../../../../architecture/systems/motion/verification.md#弹层组件动效接入状态)单独维护。

## 4. 行为与状态模型

- 单击再次触发时关闭，悬停允许指针从锚点进入弹层，焦点转入弹层内容时保持打开。
- 同一 Flyout 可依次在多个宿主显示。打开方接管定位、动效和输入处理。其他宿主卸载或请求关闭不影响当前锚点。
- 同一锚点重复请求打开保持当前内容。退出动效中重开会反向恢复，已关闭后重开才开始新的打开周期。
- 打开前替换 Flyout 会取消原请求。等待期间替换锚点、改触发方式或离树会撤销旧延时。
- `IsPopupPinnedOpen` 用于固定预览。关闭此选项只解除固定。宿主隐藏、禁用或离树仍释放实际弹层。

## 5. 视觉与主题模型

普通正文由 `FlyoutPresenter` 呈现，公开部件见 [Semantic Part 契约](semantic-part.md)。菜单和树由各自的
Presenter 提供容器及布局，外层使用 `ArrowDecoratedBox`。箭头须同时满足 `IsArrowVisible` 和定位支持条件。
边缘翻转改变箭头方向，指针定位不显示箭头。默认使用 Overlay，可通过 `PopupHostMode=Native` 请求独立弹窗。平台不支持时回退至 Overlay。

## 6. 控件家族或集成关系

`PopupConfirm` 从 `FlyoutHost` 继承触发与定位。DropdownButton、SplitButton、导航弹层及 DataGrid 筛选复用
Flyout 的打开与关闭机制。菜单命令、导航选择和筛选提交分别由对应控件处理。

## 7. 兼容性不变量

触发方式与弹层内容独立。改变主题不改变打开目标、菜单选择或树节点身份。关闭和取消打开须释放本次定位资源，
离树的宿主不再控制共享弹层。显式设置的主题值清空后重新参与正常的主题查找。

## 8. 专项模型

弹层开关、动画反转与固定显示遵循 [Popup 钉住打开设计](../../other/popup/popup-pinned-open-design.md)。
菜单滚动高度由 `IsScrollEnabled`、`MenuFlyoutPresenter.DisplayPageSize`、行高和内边距决定。
树形弹层的宽高约束来自 [Presenter Token](token.md)。

## 9. 文档导航与验证策略

关联文档：

- [InfoFlyout 桌面版实现原理](implementation.md)
- [InfoFlyout Semantic Part 契约](semantic-part.md)
- [InfoFlyout Token 设计](token.md)
- [InfoFlyout Changelog](changelog.md)

验证策略：

| 改动类型 | 验证要求 |
| --- | --- |
| 文档改动 | 运行 `git diff --check`，检查相对链接存在。 |
| Public API | 覆盖属性默认值、事件触发、命令和继承语义。 |
| 状态模型 | 覆盖 open/close、collection/filter、motion、visual option、disabled、hover、pressed、focus 以及控件特有状态。 |
| AXAML/Theme | 检查 template part、伪类、资源 key、Light/Dark 主题和 Browser 主题。 |
| Token | 检查 TokenKey、AXAML token resource、Token 类型、生成数据和 文档同步。 |
| Gallery | 走查对应 ShowCase 示例和源码片段入口。 |
