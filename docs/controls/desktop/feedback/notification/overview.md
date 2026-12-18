# Notification 桌面版架构设计

## 1. 控件定位

`AtomUI.Desktop.Controls` 中的 Notification 在窗口边缘或内联区域呈现可关闭的通知。通知可以携带状态图标、
可选正文、操作区和剩余时间条。需要简短消息时使用 Message，需要占用页面布局的提示时使用 Alert。

## 2. 设计语言

三种内置设计语言共用内容、计时、堆叠和关闭契约。AntDesign 和 Shadcn 使用普通卡片底色及状态图标。
PrimeNG 按预设区分状态色、描边、前缘色条和阴影。内置状态表面在静止时不透明，卡片重叠时不会透出后层正文。
主题切换保留当前队列、已消耗时长和应用设置的自定义图标。

## 3. API 与契约模型

`Notification` 描述一次展示。构造函数只要求标题，正文默认为空，类型默认为 `NotificationType.Default`。
可直接继承 `Notification` 携带业务字段，或实现 `INotification` 的 `Title` 和 `Content`。
接口与具体类的默认值一致，图标、操作区、操作模板和两个回调默认为空。
`INotificationManager.Show` 在 UI 线程读取 `INotification`，将内容、回调和可选样式类交给新卡片。
这是浅拷贝，同时展示多张卡片时应为每张卡片创建独立的视觉对象，或复用数据模板。

```csharp
var notice = new Notification("上传完成", "文件已成功上传", NotificationType.Success)
{
    Expiration = TimeSpan.FromSeconds(5),
    IsProgressBarEnabled = true
};
manager.Show(notice);
```

`WindowNotificationManager` 接受窗口宿主，也可通过无参构造内联使用。默认位置为 `TopRight`，
支持六个物理位置。默认关闭堆叠，`StackThreshold` 默认为 3，有效最小值为 1。
`MaxItems` 默认为 0，非正值表示不限量。正值在添加新通知时淘汰最旧的活动项。

## 4. 行为与状态模型

- `Expiration` 默认 4.5 秒，非正值永久展示。管理器挂载后开始计时。倒计时不改变配置值。
- `HoverPauseMode` 默认 `Auto`，普通列表只暂停命中的卡片，启用堆叠时悬停列表或间隙会暂停整组。
  `HoveredCard` 只暂停命中的卡片，`AllCards` 暂停整组，`None` 让计时继续。三种显式模式均不影响堆叠展开。
- `manager.Close(notice)` 通过对象引用关闭最早展示且仍活动的一张卡片。没有匹配项时不操作。
  同一对象多次展示时，可重复调用，已在关闭的卡片会被跳过。
- `OnClick` 在主指针完成点击时触发，不会自动关闭。拖出、右键、子按钮操作和嵌套卡片点击不会激活外层卡片。
- 调用 `NotificationCard.Close()` 或将 `IsCloseRequested` 设为 `true` 发起关闭。`IsClosing` 从请求开始保持为真，`IsClosed` 在退出完成时变为真。
  两者只读。`NotificationClosed` 冒泡，管理器移除对应卡片后调用一次 `OnClose`。
- `DestroyAll()` 对调用时的卡片从新到旧发起关闭。回调中新建的项不属于该批次。
  `Dispose()` 立即释放管理器及卡片，不执行关闭回调。释放后展示和清空操作均无效。

```xml
<atom:NotificationCard Title="同步中" IsCloseRequested="{Binding IsCompleted}" />
```

`IsCloseRequested` 默认值为 `false`。卡片不回写绑定源。复位请求不会撤销关闭，也不会重开卡片。

## 5. 视觉与主题模型

`NotificationCard` 的 `Icon` 只表示调用方提供的图标。没有自定义值时，模板按
`NotificationType` 显示对应状态图标，默认类型不显示图标。长标题可换行，标题预留关闭按钮空间。
字符串正文可选择和复制，空正文隐藏。操作区通过 `Actions` 和 `ActionsTemplate` 呈现。

托管卡片的 `Expiration` 表示总时长。改为另一正数时从完整的新时长计时，同值赋值保留剩余量。
暂停期间修改时长，恢复后才开始消耗。设为空、零或负数会取消自动关闭并移除进度条。
这些变更不会写回原始通知，也不能重新激活已经开始关闭的卡片。

`IsProgressBarEnabled` 默认关闭。启用且总时长为正时，卡片底部显示剩余比例。独立创建的
`NotificationCard` 可以用于静态预览，自身不启动计时。入场和退场由当前设计语言提供，
`EnterMotion`、`LeaveMotion` 可分别覆盖，显式空值禁用对应方向。

## 6. 控件家族或集成关系

Notification 和 Message 共用[反馈堆叠基础设施](../../../../architecture/systems/control-infrastructure/feedback-stack.md)。
同窗最近展示通知的管理器位于反馈层顶部。管理器持有窗口关系，页面离开时应释放所创建的窗口管理器。
Gallery 的示例位于 `controlgallery/AtomUIGallery/ShowCases/Feedback/Notification`。

## 7. 兼容性不变量

- 关闭完成、批量淘汰和销毁回调具有单一归属。嵌套通知冒泡的关闭事件不能移除外层通知。
- 进度显隐、重套模板、暂停与继续都不重置截止时间。堆叠不删除尚未关闭的旧卡片。
- 应用显式设置的 `Padding`、图标绑定和语义样式保持原有优先级，清除覆盖后恢复当前主题值。

## 8. 专项模型

启用堆叠且活动数超过阈值时，折叠后最多显示最新三张真实卡片。展开时按各自高度排列。
从折叠切换到展开，背层裁剪随位移恢复，避免较高的后层卡片先从前卡上方露出。底部位置采用镜像几何。

语义定制使用两个所有者。卡片提供 `root`、`wrapper`、`icon`、`section`、`title`、
`description`、`actions`、`close` 和 `progress`，管理器提供 `root`、`listContent`。
窗口反馈层在页面视觉树之外，应用应将专用样式附加在管理器、窗口或应用作用域。

## 9. 文档导航与验证策略

- [实现原理](implementation.md)说明状态与资源归属。验证正常关闭、动效打断、重入、重挂和释放。
- [语义部件](semantic-part.md)给出样式路由。用 AXAML 专用样式核对两组所有者和动态进度部件。
- [Token 设计](token.md)说明表面、阴影和进度。验证内置样式的明暗、密度组合及热切换。
- [变更记录](changelog.md)提供 API 迁移说明。文档更新后检查相对链接和 `git diff --check`。
