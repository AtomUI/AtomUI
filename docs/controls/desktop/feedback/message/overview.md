# Message 桌面版架构设计

## 1. 控件定位

Message 在窗口边缘或页面内短暂展示一段可选择的文字和状态图标，适合提交结果、复制提示和加载状态。
需要标题、操作按钮或进度条时可使用 [Notification](../notification/overview.md)。

## 2. 设计语言

AntDesign 与 Shadcn 以中性卡片和状态图标区分消息类型。PrimeNG 的 Aura、Lara 使用带色表面，
Nora 使用实色表面。三种语言共享展示、暂停与关闭行为，各自提供颜色和进出场动效。

## 3. API 与契约模型

类型位于 `AtomUI.Desktop.Controls`。在 UI 线程创建 `WindowMessageManager`，窗口级管理器传入
`TopLevel`，内联管理器可在 AXAML 中直接声明。窗口或页面的所有者负责在结束使用时调用 `Dispose()`。

```csharp
manager.Show(new Message("保存成功", MessageType.Success));

manager.Show(new Message("网络连接中断", MessageType.Warning)
{
    Expiration = TimeSpan.FromSeconds(5)
});
```

`Message` 构造时只需提供正文。类型、图标、时长和关闭回调可通过可选参数或对象初始化器设置。
同一选项以初始化器的值为准。需要携带业务数据时可继承 `Message` 或自行实现 `IMessage`。
实现 `IMessage` 只需提供 `Content`，类型与时长沿用 `Message` 的默认值，图标与关闭回调默认为空。
`IMessageManager.Show` 每次读取一次输入，创建独立卡片，可追加样式类。更改输入对象不会更新已显示的消息。
图标是控件实例，同时显示的卡片应分别提供实例。

## 4. 行为与状态模型

- 默认类型为 `Information`，默认时长为 3 秒。时长小于或等于零时常驻。
- `MessageCard.Icon` 表示自定义图标。为空时，卡片随 `MessageType` 更新内置图标。
  清除自定义图标后恢复当前类型的默认图标。加载图标使用旋转动效。
- 调用 `MessageCard.Close()` 或将 `IsCloseRequested` 设为 `true` 开始关闭。
  `IsClosing` 在开始时变为真，`IsClosed` 在完成时变为真。两者只读。
  `MessageClosed` 冒泡一次。管理器移除本卡、解除订阅后调用 `OnClose`。
- `manager.Close(message)` 通过对象引用查找最早展示且仍活动的一张卡片。同一实例多次展示时，
  每次只关一张。跳过正在关闭的项，没有匹配项时不操作。
- `DestroyAll()` 从最新项开始关闭调用时已有的消息。回调可以追加下一条消息。
  `Dispose()` 直接释放，不触发关闭回调。释放后的管理器忽略展示和批量关闭请求。

在页面中直接声明卡片时，可用视图模型的布尔属性请求关闭。

```xml
<atom:MessageCard Message="正在保存"
                  IsCloseRequested="{Binding IsCompleted}" />
```

`IsCloseRequested` 默认为 `false`。卡片不会回写绑定源。将请求改回 `false` 不会取消关闭或重新打开卡片。
如需再次展示，请创建新卡片。

## 5. 视觉与主题模型

`MessageCard` 的模板使用 `PART_Frame` 绘制边框与背景，`PART_HeaderContainer` 排列
`PART_IconContent` 和 `PART_Message`。正文随可用宽度换行并支持选择复制。五种状态伪类为
`:information`、`:success`、`:warning`、`:error` 和 `:loading`。

`WindowMessageManager` 的 `PART_Items` 承载队列。通过管理器的 `Padding` 设置边缘间隔。
默认状态底色在语言取值阶段与卡片底面合成，避免下层标题或正文透出。显式半透明样式保留指定的透明度。

## 6. 控件家族或集成关系

Message 与 Notification 共用[反馈栈](../../../../architecture/systems/control-infrastructure/feedback-stack.md)。
同一窗口有多个管理器时，最近展示消息的管理器整组置顶。普通消息和堆叠示例使用独立管理器，可分别清空。

## 7. 兼容性不变量

模板重建保持活动卡片及剩余时长。自定义图标、样式和绑定在切换类型时继续生效。
禁用动效时同步关闭。模板保留六个语义部件，背板不参与命中。

## 8. 堆叠与计时

默认位置为 `TopCenter`。六个位置按物理边缘定位，文字继承阅读方向。
`MaxItems` 默认为零，非正数不限量。展示新消息超过正数上限时，关闭最旧的活动项。

`IsStackEnabled` 默认关闭。`StackThreshold` 默认为 3，最小有效值为 1。开启堆叠且活动数严格超过阈值时，
显示最新一张卡片和至多两层背板。指针进入队列或卡片间隙时展开，离开时收拢。
`HoverPauseMode` 默认为 `Auto`。普通模式只暂停当前卡片，堆叠模式暂停整个队列，移出后从剩余时长续计。
可用 `HoveredCard` 只暂停命中的卡片，`AllCards` 在队列或间隙内暂停整组，`None` 保持计时。堆叠展开独立生效。

## 9. 文档导航与验证策略

[实现原理](implementation.md)说明状态与资源归属，[语义部件](semantic-part.md)和
[Token](token.md)说明样式定制，[变更记录](changelog.md)提供迁移信息。
验证覆盖公开调用、默认与自定义图标、类型切换、嵌套关闭、超时、原生窗口堆叠、主题切换以及 Gallery 页面释放。
