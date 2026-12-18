# PopupConfirm 桌面版实现原理

## 1. 实现定位

[PopupConfirm](overview.md) 为 `FlyoutHost` 增加确认消息和两种操作。触发、悬停延时、定位、钉住打开、阴影及动效继续走共享弹层路径。

## 2. 源码文件结构

[控件目录](../../../../../src/AtomUI.Desktop.Controls/PopupConfirm)中，
`PopupConfirm.cs` 定义属性、路由事件和提交入口，`PopupConfirmFlyout.cs` 负责按需创建消息容器，
`PopupConfirmContainer.cs` 负责逻辑树作用域和按钮识别。`Themes` 中两份主题分别绘制触发器和弹层消息。
`PopupConfirm.SemanticParts.cs` 声明跨根定制契约，`PopupConfirmToken.cs` 与 `PopupConfirmPseudoClass.cs` 定义模板使用的间距和状态。

## 3. 核心类职责

| 类型 | 拥有的状态 | 生命周期边界 |
| --- | --- | --- |
| `PopupConfirm` | 标题、正文、状态、按钮配置和业务事件 | 挂接时为未配置 Flyout 的控件提供默认实例，保留外部绑定 |
| `FlyoutHost` | 当前 Flyout 的位置、宿主、动效与触发方式 | 挂接与更换时注册，替换或卸载时关闭旧弹层并撤销转发 |
| `PopupConfirmFlyout` | 缓存的呈现内容、关闭请求序号 | 首次创建 presenter 时生成容器，关闭请求使之前操作持有的序号失效 |
| `PopupConfirmContainer` | 当前逻辑祖先 `Owner`、用于选择样式的正文和状态 | 在逻辑树挂接期间持有 owner，脱离时先释放再让子节点离树 |

后两种类型仅在控件包内部使用。默认弹层通过基类的 `Content` 绑定呈现消息容器，不另行写入 presenter 的绑定目标。

## 4. 状态与数据流

`Owner` 是容器只读的 DirectProperty。模板通过编译绑定读取标题、标题模板、按钮属性、自定义图标和正文模板。
容器仅为 `Description` 与 `ConfirmStatus` 复用属性注册，前者驱动正文呈现和 `:empty-content`，
后者供状态色选择器使用。其余值直接来自 owner，宿主的业务数据上下文仍沿原路径继承。

## 5. 组合结构模型

| 位置 | 节点与类型 | 职责 |
| --- | --- | --- |
| 触发模板 | `PART_ContentPresenter`，ContentPresenter | 呈现触发控件 |
| 弹层框体 | FlyoutPresenter → PopupConfirmContainer | 提供箭头、阴影和内容面 |
| 消息模板 | `PART_MainLayout`，DockPanel | 先为底部操作区留出高度，再排列图标与文本 |
| 消息区 | `PART_IconPresenter`，IconPresenter | 呈现传入的 PathIcon，空值回退到模板实例的感叹号 |
| 文字区 | `PART_Title` 和 `PART_Content` 均为 ContentPresenter | 依次排列标题、正文，分别控制可见性 |
| 操作区 | `PART_ButtonLayout`，StackPanel | 水平排列两枚 Small 按钮 |
| 操作按钮 | `PART_OkButton` 和 `PART_CancelButton`，Button | 确定操作需要前者，启用取消操作时需要后者 |

按钮名与所属模板共同标识操作。其他节点由内置样式和[语义部件](semantic-part.md)定位，不需要缓存实例引用。
标题和正文的模板分别接收对应的原始数据。标题为 `null` 或空白时由内容转换器隐藏。
按钮默认文案由主题的语言资源提供，切换语言时重新计算 `OkText` 和 `CancelText` 的有效值。
隐藏正文或取消按钮仅切换静态槽位的可见性。按钮宽高由其主题和内容确定。

## 6. 生命周期与模板接入

`FlyoutHost` 单独负责转发 `PopupHostMode`。首次显示前只配置 Flyout，修改外点关闭策略时只同步已经存在的 Popup。
`CreatePopup` 会在创建时读取最新配置。两种宿主下的逻辑路径都从容器经 presenter、Popup、锚点回到 `PopupConfirm`。

关闭时，模板中的正文呈现器只有在仍连接逻辑树时才能随内容变化释放数据上下文。容器在自己的
`OnDetachedFromLogicalTree` 中先置空 `Owner`，使内容绑定在子节点离树前失效。仅等待祖先绑定自行失效可能晚于呈现器脱离。
这使调用方即使保留旧 Flyout，也无需保留上次正文。再次挂接后从当前逻辑祖先读取新值。

## 7. 交互与事件处理

容器的类处理器只接收当前模板内已挂接、可见且有效启用的操作按钮。正文中的按钮属于业务内容。
控件进一步核对启用状态、已打开的 Flyout 与 Popup、容器身份和当前锚点，然后在控件上发出
`Confirmed` 或 `Cancelled`，再发出 `PopupClick`。两者的来源都指向当前控件，DataGrid 依靠这一点区分操作列中的两个确认框。

## 8. 内部算法与关键流程

操作提交前保存 Flyout 身份和关闭请求序号。两个事件返回后，仅当原实例仍打开且序号未变时才请求关闭。
回调可能先关闭再重开原实例。退出动效被反向取消时，框架可以保持同一个物理宿主，也可以不再发出 `Opened`。
因此按关闭请求判断本次操作是否还应关闭，不能只比较对象、最终开关值或打开事件次数。

## 9. 资源、性能与 AOT 边界

正文与按钮配置由模板读取，默认图标由生成的图标提供器构建。专用样式使用生成的路由。
本控件不通过反射读取私有字段，不为每个按钮安装实例事件处理器。首次显示才承担弹层内容的构建成本。
重开时需要恢复当前数据绑定，性能验证应分别测量首次显示、再次显示和 Gallery 首次导航。

## 10. 维护不变量

- [主题间距](token.md)由消息和操作区分别消费。仅标题时仍保留操作间距。
- 替换、卸载、重套模板后，旧节点不能提交结果。业务回调中的新弹层保留自身的开关决定。
- 弹层根和消息区都必须能被生成的专用 Style 命中。模板不消费应用侧语义类作为默认样式。
- [钉住打开](../../other/popup/popup-pinned-open-design.md)只拦截普通关闭，宿主失效仍须释放。

## 11. 测试与验证

通过性能工具的 `--verify-popupconfirm-states`、`--verify-flyout-states` 检查延迟创建、槽位复用与按钮事件。
涉及开关或绑定时，另用真实窗口检查外点、键盘、重入、旧数据回收和语言切换。
主题变更需要核验专用样式、两种宿主与各语言变种的渲染，按[验收规范](../../../../engineering/development/test-value-and-lifecycle.md)处理临时证据。
