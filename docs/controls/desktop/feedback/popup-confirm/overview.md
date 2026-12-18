# PopupConfirm 桌面版架构设计

## 1. 控件定位

`AtomUI.Desktop.Controls.PopupConfirm` 在触发控件旁显示一条需要用户确认的消息，适用于删除一行、放弃编辑等局部操作。
它随 `AtomUI.Desktop.Controls` 分发，AXAML 命名空间为 `https://atomui.net`。

```xml
<atom:PopupConfirm Title="删除这条记录？"
                   Description="删除后无法恢复。"
                   Confirmed="HandleDelete">
    <atom:Button Content="删除" IsDanger="True" />
</atom:PopupConfirm>
```

## 2. 设计语言

Ant Design、PrimeNG 和 Shadcn 使用相同的触发器、消息和事件模型。
当前作用域决定图标大小、间距、颜色、按钮反馈和弹层动效，应用可以在弹层打开期间切换主题。

## 3. API 与契约模型

| 入口 | 用法与默认行为 |
| --- | --- |
| `Content`、`ContentTemplate` | 放置触发控件并定义其呈现。将按钮、超链接等控件作为锚点。 |
| `Title`、`TitleTemplate` | 标题支持字符串、控件和数据对象。标题模板接收原始对象。空字符串、纯空白或 `null` 隐藏标题并收回间距。 |
| `Description`、`DescriptionTemplate` | 正文可为字符串、控件或数据对象。数据对象用模板呈现。`Description` 为 `null` 时隐藏正文，仅有标题时使用常规字重。 |
| `Icon`、`ConfirmStatus` | 默认使用实心感叹号。状态默认为 `Warning`，另有 `Info` 和 `Error`。状态选择图标颜色，图形由 `Icon` 指定。 |
| `OkText`、`CancelText` | 未设置、`null`、空字符串和纯空白均显示当前语言的默认文案。自定义文案在切换语言时保持不变。 |
| `OkButtonType`、`IsCancelButtonVisible` | 确定按钮默认为 `Primary`。取消按钮默认可见，设为 `False` 时只保留确定操作，按钮重新显示后使用最新的绑定值。 |

`PopupConfirm` 继承 `FlyoutHost`。使用内置确认界面时让控件提供默认 Flyout。显式提供自定义 Flyout 时，
其内容和操作由调用方定义。内部呈现类型与模板名称见[实现原理](implementation.md)。

## 4. 行为与状态模型

默认单击触发器打开弹层，`TriggerType` 也支持悬停和获得焦点。代码可调用 `ShowFlyout` 和 `HideFlyout`。
进入弹层后可用键盘操作按钮。用户选择操作时，控件按以下顺序发出冒泡事件。

| 输入 | 首个事件 | 聚合事件 | 后续行为 |
| --- | --- | --- | --- |
| 确定 | `Confirmed` | `PopupClick`，`IsConfirmed=true` | 请求关闭本次弹层 |
| 取消 | `Cancelled` | `PopupClick`，`IsConfirmed=false` | 请求关闭本次弹层 |
| 外点、Esc、程序关闭 | 无 | 无 | 遵循共享关闭策略 |

标记单个事件为已处理只影响它的路由。回调可以移除行、替换弹层或主动关闭后重开，原操作不会再关闭新弹层。
禁用控件、隐藏的取消按钮、正文内的普通按钮和已经卸载的旧按钮均不能提交确认结果。

## 5. 视觉与主题模型

标题与正文共用消息区，图标靠近首行，操作区在下方靠右。只有标题与正文同时显示时才有两者之间的间距。
操作区与消息之间的间距独立计算。位置默认在上方，`IsPointAtCenter` 默认开启，边缘对齐时箭头仍指向锚点中心。
位置受可用空间约束。默认使用 Overlay，可通过 `PopupHostMode=Native` 请求独立弹层。平台不支持时回退至 Overlay。

## 6. 控件家族或集成关系

`FlyoutHost` 统一管理定位、阴影、鼠标延迟、焦点与钉住打开。DataGrid 操作列通过 `Confirmed` 的事件来源区分删除与取消编辑。
Gallery 的 [PopupConfirm](../../../../../controlgallery/AtomUIGallery/ShowCases/Feedback/PopupConfirm) 和
[Space](../../../../../controlgallery/AtomUIGallery/ShowCases/Layout/Space) 示例使用相同的声明方式。

## 7. 兼容性不变量

不同语言共用同一组公开属性、事件顺序和语义选择器。正文数据和模板随实例更新，外部样式、绑定和资源可在清除显式值后重新生效。
`popup.content` 表示框体内容面，`popup.description` 表示消息正文。根和八个弹层部件的定制入口见[语义部件契约](semantic-part.md)。

## 8. 专项模型

`OpenMotion` 和 `CloseMotion` 分别控制入场和退出。显式设为 `null` 可关闭一个方向的动效，清除后回到当前主题。
`IsPopupPinnedOpen` 继承自 `FlyoutHost`，钉住期间拦截普通关闭请求，解除钉住不会强制关闭。
卸载、窗口销毁和锚点失效遵循[共享弹层生命周期](../../other/popup/popup-pinned-open-design.md)。

## 9. 文档导航与验证策略

维护时对照[实现原理](implementation.md)、[Token 设计](token.md)和[迁移记录](changelog.md)。
验收应经过真实触发器，覆盖两种宿主、状态切换、键鼠操作、回调重入、语义样式和卸载回收。
