# Feedback 堆叠基础设施

本文定义 Message 与 Notification 共用的堆叠、生命周期计时、集合呈现和窗口反馈宿主激活契约。共享实现位于
`src/AtomUI.Desktop.Controls/Primitives/FeedbackStack`，控件管理器继续拥有各自的 public API、内容模型、位置和关闭事件。目录入口见
[Control 基础设施](overview.md)，控件入口见 [Message](../../../controls/desktop/feedback/message/overview.md) 与
[Notification](../../../controls/desktop/feedback/notification/overview.md)。

本文是两个反馈控件堆叠行为的唯一设计 owner。控件文档只描述各自差异和接入点，不复制共享算法。

## 1. 设计定位与不变量

反馈堆叠把按创建顺序保存的卡片集合投影为展开或折叠布局，并统一 Message 与 Notification 的卡片进入、退出和队列
重排动效。它不改变两个控件的内容、类型图标、关闭事件及 public 状态语义。

- 最新卡片始终靠近宿主边缘；Top 位置向下展开，Bottom 位置向上展开。
- `StackThreshold` 只决定何时折叠。只有当前活动卡片数严格大于阈值时才进入折叠态。
- 指针进入整个堆叠命中区域后展开全部活动卡片，离开后恢复折叠；卡片之间的 gap 也属于该命中区域。
- Message 折叠时只显示最新一张真实卡片，并用两层静态模板背板表达深度。
- Notification 折叠稳态最多显示最新三张真实卡片，实际可见数为 `Min(3, StackThreshold)`；更旧卡片保留在集合中，目标 opacity 为 `0` 且不参与命中和进度刷新。展开到折叠的过渡期内，这些旧卡片仍必须取得完整折叠投影，不能以未裁剪原尺寸穿过前层后再消失。
- 折叠仅改变视觉投影，不销毁旧项、不重置剩余时长、不改变 `MaxItems` 语义。
- Stack 配置与展示时长彼此独立：开启或进入折叠态不会把有限时长项改成永久项，也不会自行暂停 deadline。
- 计时使用单调时间和剩余时长；暂停后从剩余时长继续，不能重新开始完整时长。
- 一个管理器最多拥有一个惰性调度器；空集合、全部永久展示、detach 或 dispose 时不得保持活动 timer。
- 同一窗口反馈层中的多个 manager 以最近一次成功提交 `Show` 的 manager 为栈顶；manager 作为原子反馈组参与宿主排序，
  组内卡片继续由各自的 `FeedbackStackPanel` 排列，不跨 manager 交错成全局卡片队列。
- 跨 manager 顺序由 `WindowFeedbackLayer` 独占，card、presenter 和 Gallery 不得通过递增 `ZIndex`、全局注册表或重新挂载
  manager 复制这项职责。
- 布局热路径不得通过 LINQ、临时数组或逐帧重建视觉树产生分配。
- 卡片出现与队列让位必须是同一次连续反馈：新卡片从宿主边方向进入，已有卡片同步过渡到新的稳定位置，不允许先跳变
  Bounds 再单独播放新卡片动画。
- 进入和退出不得通过压缩卡片宽高制造弹出感；卡片 scale 在整个进入/退出阶段保持 `1`。
- 静态可声明的背板必须位于 AXAML；运行时只更新可见性与布局状态。

## 2. 角色、所有权与源码边界

| 角色 | 稳定职责 | 所有者 |
| --- | --- | --- |
| `FeedbackStack<TCard>` | 持有卡片集合和调度器，处理暂停、限量、批量关闭与重入 | 每个 manager 一个实例 |
| `WindowFeedbackHost` | 安装窗口反馈层，管理模板订阅、安全区和安装重试 | 仅带 TopLevel 的 manager |
| `FeedbackStackPresenter` | 保存稳定 `ItemsSource` 接入、堆叠 hover 状态和模板背板 | 共享内部呈现层 |
| `FeedbackStackPanel` | 测量、展开/折叠排列、命中几何和可见项裁剪 | 共享内部布局层 |
| `FeedbackLifetimeScheduler` | 单调截止时间、暂停/继续、最近截止唤醒和可选进度刷新 | 每个管理器一个内部实例 |
| `WindowFeedbackLayer` | 承载窗口级 Message / Notification manager，并维护跨 manager 的最近激活顺序 | owning `TopLevel` 的 `VisualLayerManager` |
| `IFeedbackStackItem` | 卡片关闭、剩余时长、进度和布局投影所需的强类型内部协作 | `MessageCard`、`NotificationCard` |
| 活动集合 | 创建顺序稳定的卡片；包含进入、展示和正在退出的项 | 对应 manager 的 `FeedbackStack<TCard>` |
| public 内容对象 | 文本、类型、图标、时长和用户回调 | `IMessage` / `INotification` |

除公开的悬停策略枚举外，共享实现均为 internal，不新增 public 基类。MessageCard 与 NotificationCard 通过显式内部接口协作，避免把两个控件的
public surface、模板结构或专属状态强行合并。共享层不引用 Gallery，不使用运行时反射或字符串成员发现。

```text
Show(public content)
  -> manager 创建 card 并加入稳定集合
  -> host layer 将当前 manager 原子激活到反馈层栈顶
  -> presenter / panel 根据 stack state 投影布局
  -> lifetime scheduler 登记单调截止时间
  -> close request -> card exit motion -> closed event
  -> manager 清理登记、回调、订阅和集合项
```

## 3. Public 配置与默认值

两个管理器公开同名配置，使 XAML 与代码调用保持一致：

| 配置 | Message 默认值 | Notification 默认值 | 语义 |
| --- | --- | --- | --- |
| `IsStackEnabled` | `false` | `false` | 是否允许超过阈值后折叠；两个控件均需显式开启 Stack |
| `StackThreshold` | `3` | `3` | 活动项数量严格大于该值时折叠；有效值最小为 `1` |
| `HoverPauseMode` | `Auto` | `Auto` | 通过 `FeedbackHoverPauseMode` 选择悬停时暂停的范围 |
| `MaxItems` | `0` | `0` | `<= 0` 表示不限制；正数表示达到上限时关闭最旧活动项 |
| `Position` | `TopCenter` | `TopRight` | 堆叠的宿主边和横向对齐 |
| `IsMotionEnabled` | SharedToken `EnableMotion` | SharedToken `EnableMotion` | 是否播放卡片和堆叠状态动效 |

`IMessageManager.Close(IMessage)` 与 `INotificationManager.Close(INotification)` 按请求引用匹配。
每次关闭最早的一张活动卡片。没有匹配项时忽略请求，已经开始关闭的卡片不参与匹配。
两个接口均公开 `DestroyAll()`。它为所有活动卡片发起正常关闭并释放计时登记；
已经关闭的卡片不会重复回调。Message 的默认展示时长为 3 秒，Notification 为 4.5 秒；时长为零表示永久展示。
Stack 开启、关闭、折叠或展开均不改写内容对象的时长：有限时长项继续自动关闭，零时长项不进入生命周期调度器。

本次契约允许修正旧默认值和移除基于轮询实现暴露的计时间隔属性。计时机制是实现细节，不属于控件可定制 API。

## 4. 状态模型

设活动项数为 `n`，有效阈值为 `t = Max(1, StackThreshold)`：

| 条件 | 状态 | Message 投影 | Notification 投影 |
| --- | --- | --- | --- |
| `IsStackEnabled == false` | 普通 | 全部按 16 DIP gap 展开 | 全部按 16 DIP gap 展开 |
| `n <= t` | 普通 | 全部展开 | 全部展开 |
| `n > t && !IsPointerOver` | 折叠 | 最新 1 张真实卡片 + 2 层背板 | 最新 `Min(3, t)` 张真实卡片 |
| `n > t && IsPointerOver` | 展开堆叠 | 全部展开 | 全部展开 |

正在退出的卡片在退出动效完成前仍由集合持有，但从 `IsClosing=true` 起不再计入活动数量、阈值和后续队列位置。
布局层必须保留它最后一次有效 offset、scale、clip、层级和宿主边锚点，使退出 actor 独立离场；其他活动卡片在关闭开始时
同步重排，不能等待 `IsClosed=true` 后才让位。完成后由 manager 一次性移除。运行时切换 `IsStackEnabled` 或
`StackThreshold` 立即重新投影当前集合，不重建卡片、不改变剩余时长。

Stack hover 属于 presenter 的独立指针状态，不由单个卡片竞争写入，也不缓存“进入时是否已折叠”。数量、Stack 开关或
阈值变化时都按当前指针命中重新派生展开态。计时策略独立于堆叠展开。

- `Auto` 依据 `IsStackEnabled` 选择范围。开启时等同 `AllCards`，未超过折叠阈值时同样生效。关闭时等同 `HoveredCard`。
- `HoveredCard` 只暂停实际命中的卡片，在间隙内继续计时。
- `AllCards` 在列表及卡片间隙内暂停当前管理器的全部活动项，包括暂停期间新增的有限时长项。
- `None` 不因悬停暂停，仍可在悬停时展开堆叠。

指针静止时切换 `HoverPauseMode`、`IsStackEnabled` 或改变布局与集合，队列按当前命中更新暂停状态。
切换时无需移出再进入，剩余时长按同一次展示延续。

## 5. 展开与折叠几何

布局单位均为 DIP。通用展开 gap 为 16，折叠 offset 为 8。最新项索引 `k=0`，更旧项依次为 `k=1,2...`。

### 5.1 展开态

Top 位置从顶部边距向下累计 `cardHeight + 16`；Bottom 位置从底部边距向上镜像累计。横向位置由
Left / Center / Right 决定。Message 的顶部边距为 8；Notification 对宿主各边的距离为 24。

Panel 使用稳定宿主边锚点排列卡片，并以 `RenderTransform` 表达每张卡片相对锚点的展开位置。新增、移除或高度变化时，
已有卡片的目标 transform 在同一布局周期更新，由 compositor 友好的 transform transition 完成让位；不得通过动画
`Bounds`、`Width`、`Height`、`Margin` 或在 Dispatcher 中补做第二次布局来模拟移动。新卡片的内容 actor 负责进入/退出，
外层卡片 transform 只负责队列位置和 Stack scale，两层 transform 必须保持职责正交。

`IsMotionEnabled=false` 时不需要为不可观察的中间位置维持动画锚点：Panel 直接把可见卡片排列到终态 Bounds，并让隐藏
卡片保持其展开态 Bounds/transform。每个子项仍完成一次有效 Arrange，不能通过跳过 Arrange 留下 layout-invalid 状态。
该快路径只减少属性写入与后续布局，不改变最终可见位置、层级、命中或 Stack 投影。

Items presenter 的 Bounds 覆盖所有可见卡片及卡片间 gap，使从一张卡片移动到另一张时不会产生 hover 抖动。
隐藏旧卡片不参与 hit test，也不能遮挡展开项。两种卡片的 ControlTheme 用 `:stack-hidden` 保持目标透明度为零，
过渡结束后仍须隐藏。验证时要让旧卡片宽于最新卡片，确认左右两侧没有残留正文。

### 5.2 Message 折叠态

最新真实卡片保持 scale 1 和完整 opacity。其后两层为 AXAML 静态背板，不能为每条 Message 动态创建：

| 层 | 顶部偏移 | 宽度变化 | 可见性 |
| --- | --- | --- | --- |
| 第一背板 | 最新卡片高度减 8 | 左右各缩进 8，总宽度减 16 | 折叠且至少 2 个活动项 |
| 第二背板 | 最新卡片高度 | 左右各缩进 16，总宽度减 32 | 折叠且至少 3 个活动项 |

背板高度为 16，使用 tertiary shadow，`IsHitTestVisible=false`。背板只表达堆叠深度，不承载内容、计时或关闭事件。
背板尺寸始终由最新活动卡片决定，展开时仍持续测量和排列，不能把宽度清零。模板用零尺寸 Panel 叠放背板，避免透明
背板扩大空队列、单项队列或展开队列的布局及 hover 范围。顶部模式以宿主顶边为锚点，Top margin 为 `h-8` / `h`；
底部模式以宿主底边为锚点，Top margin 为 `-h-8` / `-h-16`，其中 `h` 为最新卡片高度。

显隐由 opacity 和 RenderTransform 共同表达，不使用 `IsVisible` 切断过渡。展开目标为 opacity 0 和向远离宿主边方向
平移 16 DIP，折叠目标为 opacity 1 和零平移。二者使用 `MotionDurationFast`（默认 100ms）与 Ant ease-in-out，在卡片
收拢期间完成。只有最新卡片宽度变化才使用 `MotionDurationSlow`（默认 300ms）过渡；hover 切换不重启宽度动画。
关闭 motion 和全局 motion 禁用仍拥有更高优先级，并直接提交当前目标状态。

### 5.3 Notification 折叠态

Notification 必须使用每张真实卡片的测量高度生成投影，不能假设卡片等高。设 `h(k)` 为第 `k` 张卡片高度，`p(k)` 为
对应 placement 轴上的 inset（Top 使用 top inset，Bottom 使用 bottom inset），`e(k)` 为该层远离宿主边的一侧：

```text
p(0) = 0
e(0) = h(0)
p(k) = e(k - 1) + 8 - h(k),  k > 0
e(k) = p(k) + h(k)
```

该算法使不同高度卡片的相邻远端边始终相差 8 DIP。折叠触发条件仍为 `n > t`；参与折叠 extent 计算的层数为 `t`，但
实际绘制和命中的真实卡片最多为 `Min(3, t)`。所有活动卡片的折叠目标 scale 均按
`1 - Min(k, 2) * 0.06` 计算，因此前三层为 `1`、`0.94`、`0.88`，其余旧项也收敛到最深层 `0.88`，同时以 opacity `0`
退出可见投影。Top 位置的 transform origin 位于 center/bottom，Bottom 位置位于 center/top；展开方向与宿主边相反。
最新项保持完整裁剪；所有背层（包括折叠稳态不可见的旧项）都取得 placement-aware 半裁剪：Top 只保留靠下半部，Bottom
只保留靠上半部。

卡片转换使用 transform、opacity、clip 和 z-order，不通过逐帧 width、height 或 margin 动画触发布局风暴。展开时宿主
extent 先扩展再移动卡片；折叠和关闭时必须让卡片先取得连续目标并保留退出投影，宿主 extent 的收敛不得造成屏幕坐标
跳变。展开/折叠布局过渡为 200ms。

Notification 从展开态恢复折叠态时，最多为折叠稳态仍可见的三张真实卡片冻结一次内容像素。快照只包含卡片内部正文布局，
不包含由外层卡片负责的背景、阴影、clip、opacity 与 transform；真实正文继续参与 Measure / Arrange，但在过渡期间不绘制、
不命中，由一次性 `RenderTargetBitmap` 代替。位图固定为折叠开始前已经呈现的内容，随外层卡片完成原有投影动画。展开方向
不创建快照，中途重新展开会立即恢复真实正文。折叠途中插入或移除卡片时，投影目标改变或转为隐藏的卡片立即释放旧快照。
无需等待已经失效的目标矩阵。位图源矩形使用物理 `PixelSize`，目标矩形使用控件逻辑 Bounds，保证
RenderScaling 大于 1 时不会把局部像素错误放大。

快照的捕获范围必须使用内容已经排列完成的 `Bounds.Size`，再按当前 RenderScaling 转为物理像素尺寸；不能使用
内容的固有 `DesiredSize`。模板中 Stretch 的正文可能比固有尺寸更宽，按固有尺寸捕获再铺满实际 Bounds 会在切换
快照的第一帧改变文字比例。捕获与替代绘制必须对应同一块已排列区域。

裁剪目标由 Panel 独占，必须作为稳定的属性基值保存；过渡完成不能恢复旧默认值并触发反向裁剪。几何更新读取
属性的当前有效值，因为基值通知内部可能嵌套发布动画值，外层通知携带的目标不能覆盖已插值的当前帧。
关闭堆叠开关触发展开时，背层仍要保留裁剪几何，直到裁剪进度回到零。过早清除会让高卡片先从宿主边缘露出。
展开时先按自身高度放开被遮住的半张卡片，再释放阴影空间。收拢时顺序相反。固定的阴影预留距离不参与正文裁剪插值。
禁用 motion 时几何直接收敛，同时在目标变化时同步裁剪基值；重新启用 motion 不得把静止卡片重新投影到旧状态。

## 6. 生命周期调度

`FeedbackLifetimeScheduler` 为每个 manager 惰性创建，保存每个计时项的单调起点、剩余时长与暂停状态。它使用
单调时钟，不直接递减 public `Expiration`。调度顺序：

1. 新增有限时长项时记录起点和时长。按 `remaining - (now - startedAt)` 计算剩余量，
   避免 `TimeSpan.MaxValue` 与当前时刻相加溢出。超出整型毫秒范围的等待分段唤醒。永久项不登记。
2. 没有进度条刷新需求时，只安排距离最近 deadline 的单次唤醒，不执行固定频率全表扫描。
3. Notification 需要可见进度时，以受控刷新节奏只更新可见且活动的进度项；没有这类项时回到最近 deadline 模式。
   Panel 排列完成时汇总进度可见性变化，每轮最多通知调度器一次。进度重新可见时，即使禁用了悬停暂停也要恢复刷新。
   卡片重新挂载时重建进度条，保留本次展示的原始总时长和当前剩余时长。
4. 进入暂停状态时一次性计算并保存 remaining，取消当前唤醒；继续时从 remaining 建立新 deadline。
5. 到期批次逐项核对登记实例，移除仍有效的登记后请求关闭。前一项的关闭回调可取消或替换后一项的登记，
   旧登记不再发起关闭。本次唤醒结束时清空临时列表并统一安排下次唤醒。
6. 同步关闭回调结束后读取最新单调时刻计算下次唤醒，避免把回调耗时额外叠加到后续 deadline。
7. 项关闭或 `DestroyAll()` 时移除对应登记；manager 首次挂载前和离树时暂停唤醒。
   同轮重挂保留队列和剩余时长。离树级联结束后仍未挂载的 manager 发起正常关闭。
   `Dispose()` 清空登记、停止 timer 并解除 tick，直接释放卡片并跳过用户回调。

展示时读取一次请求时长。托管通知卡片随后可修改 `Expiration`，不同的正值重建完整时长，
空值或非正值取消自动关闭。生命周期暂停与悬停暂停分别生效，修改时长不会取消暂停。
仅开启堆叠、超过阈值或从展开恢复折叠不会暂停有限时长项。

调度器不拥有用户 delegate。manager 在调用 `OnClose` 前完成集合移除，并清空 delegate、卡片 owner 引用和事件订阅，
使回调重入不会重复提交关闭。回调异常不能阻止集合与调度资源清理。

`MaxItems` 按创建顺序固定本批最旧活动项，`DestroyAll()` 固定调用时的卡片批次并倒序发起关闭。只淘汰一项时直接关闭。
多项操作提前固定批次，保持 ItemsSource 不变。同步关闭与回调内嵌套关闭不得跳项或越界。
回调新增项不纳入外层批次。回调释放 manager 后，队列停止发出关闭请求。

### 6.1 跨 manager 激活顺序

带宿主构造的 `WindowMessageManager` 与 `WindowNotificationManager` 作为 `WindowFeedbackLayer` 的直接子项。一个 manager
成功把新 card 加入自己的稳定集合后，必须在生命周期登记、`MaxItems` 淘汰和可能触发用户回调之前请求宿主激活；这样回调
重入到另一个 manager 的后续 `Show` 会成为最终栈顶，不会被外层调用重新覆盖。

激活只调整现有直接子项的 collection order：当前 manager 已是最后一个子项时直接返回；否则先定位其索引，再通过
`Children.Move` 移到末尾。禁止用 `Remove` + `Add` 模拟移动，因为 manager detach 会暂停 scheduler 并进入延后卡片释放
路径；也禁止用递增 `ZIndex`、静态序号、timer 或 Dispatcher 延迟表达激活顺序。`Move` 不改变 visual/logical parent，
不重新应用模板，不取得新的资源，也不创建需要释放的订阅。

`WindowFeedbackLayer` 从最近激活的 manager 开始安排位置，按每组内容的实测宽高检查交集。最近激活的组保留锚点。
若两个组重叠，较早的组整体向窗口内部移动，顶部组向下、底部组向上，组间留出与展开卡片相同的间距。
窗口变宽或其他组关闭后，下一次布局恢复可用的原位。若安全区放不下所有组，优先保持安全区和激活顺序，仍可能局部重叠。

`VisualLayerManager` 不可用时，原生 `AdornerLayer` fallback 遵守同一直接子项移动规则。无宿主构造或传入 `null` 的 inline
manager 由应用视觉树负责层级，`Show` 不得越权重排其外部容器。尚未安装到 host layer 时激活请求不产生副作用；首次安装
仍按既有逻辑加入层末尾，之后每次可见 `Show` 均重新收敛顺序。

## 7. Template、资源与动效

`PART_Items` 保持稳定名称和 `ItemsControl` 级模板协作语义。Manager 持有稳定 collection 并绑定为 ItemsSource；
重新应用模板只替换 presenter，不会把卡片从旧 `Panel.Children` 搬运或丢失。

两个 manager 的 ControlTheme 用 `TemplateBinding` 将位置、堆叠开关、阈值和动效传给 presenter。
`Show` 创建卡片时填入位置与动效开关。之后只有管理器的这两个属性发生变化时，才按当时的队列快照更新仍在使用的卡片。
这样可以在关停动效同步触发关闭回调时安全重入，已经移除的卡片也不会接收后续更新。

共享 presenter 提供布局 panel 和间隙命中区域。Panel 在测量时统计活动项并确定折叠层数，排列沿用同一结果。
卡片开始关闭时必须让父面板重新测量，即使关闭前后总尺寸相同。
Message 的两层背板在 manager AXAML 中静态声明。Notification 折叠层由真实 item container 表达。状态从 manager 属性单向投影到 presenter，不能由模板节点反写 manager。

卡片进入/退出使用共享 `FeedbackCardMotion : AbstractMotion`，直接以实际阴影 Frame 为目标，并按 `Position` 选择位移轴与方向：TopCenter 从 `Y=-64 DIP`、
BottomCenter 从 `Y=+64 DIP`、Left 从 `X=-64 DIP`、Right 从 `X=+64 DIP` 进入，退出沿同一方向离场。起点/终点只改变
opacity 与 translate，scale 始终为 `1`。默认时长使用 SharedToken `MotionDurationMid`（默认 `200ms`），opacity 与
translate 在整个时长内连续变化，统一使用 `cubic-bezier(0.645, 0.045, 0.355, 1)`；不得增加使绝大部分透明度集中在
最后若干帧的中间关键帧。

进入时先以作用域透明度覆盖保持准备态，完成一次布局准备后，Motion 同步建立透明偏移起点并从原生时钟的零进度推进。
它不采用“先设置终点、等待 transition 启动”的路径，因此不需要另建 RAF 屏障或过渡订阅。
首 tick 前及首 tick 的透明度和矩阵必须保持起点；未挂载时保留准备态，附着后重新提交目标。
初始化过程中的临时 detach 不把尚未完成的进入动效标记为完成。

新增或移除卡片时，外层队列位置与内层卡片进入/退出并行过渡。展开/折叠和普通队列重排同样使用
`MotionDurationMid` 与上述 easing；中途再次变化时从当前呈现值连续转向新目标，不排队播放过时状态。

presenter 记录最后一次来自真实 pointer 事件的屏幕坐标。窗口 resize 或 placement 布局移动改变 presenter bounds 时，必须
用新的窗口坐标系重新验证该点是否仍位于 presenter 内；若已移出，则同步清除 Stack 展开状态与全局生命周期暂停。重复的
PointerEntered / PointerExited 不能被缓存布尔值直接丢弃，而应把 panel 和 manager 状态重新收敛到当前 pointer 事实。该机制
不订阅全局输入，不创建 timer，detach / retemplate 后不得保留 TopLevel 引用。

堆叠状态过渡只创建当前变换所需的 compositor 友好动画。`IsMotionEnabled=false`、首次稳定投影、有效时长不大于零、
template detach 和 dispose 时收敛并取消未完成动画。每个 card 的协调器只持有业务进入/关闭阶段、请求版本和当前 Frame；
Core 对同一目标执行整体替代，关闭从实际矩阵与透明度接续，不先清零或等待旧异步 finally。
retemplate/detach 使旧请求失效，只有当前版本、目标和业务状态一致的完成才能提交关闭。
Position/Duration 在播放中变化不重启当前动画，新配置从下一次请求生效。
禁用动效和显式 closed 状态立即释放准备覆盖与运行资源；关闭提交至多一次。

## 8. 生命周期与资源释放矩阵

| 获取点 | 资源 | 释放点 |
| --- | --- | --- |
| manager 安装到 TopLevel | host layer、safe-area / TopLevel 订阅 | 窗口换模板时重装，dispose 时解除订阅和取消重试 |
| `OnApplyTemplate` | 当前 presenter、pointer 与状态协作 | 退出或离树时结束指针跟踪，模板更换或 dispose 时解绑集合和事件 |
| Show 有限时长项 | scheduler entry、最近 deadline 唤醒 | 关闭、清空或释放，短暂离树暂停，持续离树关闭 |
| card 关闭接入 | closed 事件、owner 引用、用户回调 | 关闭完成；异常路径也清理 |
| Notification 可见进度 | 进度刷新登记 | 隐藏、关闭、禁用进度、重套模板、detach、dispose |
| 堆叠状态动效 | transform / card opacity / clip animation、弱引用投影快照 | 完成、卡片移除、状态替换、禁用 motion、detach、dispose |
| Notification 折叠内容快照 | 最多三张卡片各一个 `RenderTargetBitmap`、正文临时绘制/命中状态 | transform 到达目标、投影被替换、中途展开、关闭、重套模板、禁用 motion、detach、dispose 或捕获失败 |
| 卡片进入/退出 | 当前 Frame、请求版本、作用域准备覆盖；Core 拥有播放进度与属性句柄 | 完成、连续替代、retemplate、detach、dispose；旧任务不得提交新状态 |

`Dispose()` 可重复调用。detach 后 manager 可以重新 attach；旧 host、旧 presenter、旧 timer tick 和旧 card 不得被静态
事件、Dispatcher queue、动画 continuation 或 collection 间接保留。共享设施不创建全局 cache 或永久订阅。

宿主激活不保存 manager 引用、不建立事件订阅、不创建 disposable；manager 仍只由现有 host collection 持有，并在
rehost、TopLevel 模板重套用或 `Dispose()` 时通过既有移除路径释放。collection move 不得触发 manager attach/detach，
因此不能改变 scheduler pause、进入动效或卡片释放状态。

## 9. 性能边界

- manager collection 与 item container 在普通/折叠切换间保持稳定；不得通过 Clear/Add 或 reparent 重建。
- manager 已位于宿主层末尾时，激活必须以一次尾项引用比较完成，不发布 collection change；只有切换 manager 时才允许
  对直接 manager 子项执行一次索引查找和一次 `Move`。成本只随 manager 数量增长，不能扫描 card、创建临时集合、更新
  每张 card 的 `ZIndex`，也不能引入计数器、timer、异步任务或长期引用。
- `MeasureOverride` / `ArrangeOverride` 使用索引循环和复用状态；禁止 LINQ、闭包、临时列表与每帧 transform 创建。
- Notification 的 translate/fade 目标不得使用会在每个动画帧使 Measure 失效的布局动效；进出场只更新内部
  render transform 和 opacity。
- 默认关闭 Stack 的普通 Notification 路径不创建折叠裁剪状态；准备只跨越一次布局边界，不创建第二套帧调度或逐帧 Dispatcher 投递。
- 方向偏移是数值快照，矩阵载体每次播放创建并原位更新，不逐帧创建 ITransform。
- 卡片目标位置未变化时复用缓存 transform；每张卡片保留两个非 identity 目标槽位，以覆盖展开/折叠往返而不重复创建。
  只有稳定目标落在缓存外时才创建新 transform，由 Avalonia transition/compositor 插值，不注册逐帧 Dispatcher 回调。
- 折叠内容快照数量严格限制为折叠稳态可见层数，最多三个；最新卡片没有位移、缩放或裁剪变化时不捕获。快照完成条件由
  已有 `RenderTransform` 属性变化到本次目标矩阵驱动，不创建 timer、全局输入订阅或独立逐帧 managed callback。
- 显式快照是短生命周期资源，不是永久 `CacheMode`。每次折叠最多捕获一次；完成、打断及所有生命周期出口都必须先恢复
  真实正文，再对位图执行一次 `Dispose()` 并清空引用。
- motion-disabled 路径直接排列可见终态，并维持隐藏子项的有效展开布局，避免无效 Arrange 重试和无意义 transform 写入。
- 只有实际几何变化使布局失效；纯 opacity / scale 过渡不重复测量所有不可见旧项。
- 折叠稳态的不可见旧 Notification 仍保留逻辑状态，但跳过绘制、命中和进度刷新；折叠过渡的 transform、scale、clip 与
  card opacity 目标仍须同步提交。
- 性能验收同时比较 Message 与 Notification 的 show、close、stack toggle 和 Gallery 首帧。以不少于 10 次冷样本及
  多轮 mean / median / P95 判断；主要指标不得出现显著或无归因回退。可观察效果新增的可测量成本必须给出绝对值、
  缩放边界和对照样本，并继续消除与该效果无关的属性通知、布局或资源分配。
- 优化不能通过减少功能、缩短内容、取消动效或改变样本达到。内存验收必须证明重复 show/destroy/toggle/retemplate/
  detach 后 manager、presenter、card、timer 与旧 Gallery 均可回收。

## 10. AOT 与兼容边界

共享类型采用强类型属性、静态 AXAML 和已有注册机制，不使用运行时反射、动态程序集扫描、字符串属性访问或
运行时生成模板。若新内部 ControlTheme 或 Panel 进入链接注册范围，必须同步相应生成输入并执行 Gallery NativeAOT 验证。

本设计有意统一 Message 与 Notification 的 stack API，并调整 Message 的 Position、默认时长、MaxItems 默认值以及
Notification 的 MaxItems 默认值。除此之外，内容对象、类型枚举、关闭事件、卡片 public 状态和既有主题 key 保持稳定。

## 11. 验证契约

| 范围 | 必须证明的不变量 |
| --- | --- |
| 阈值 | `n == threshold` 不折叠，`n == threshold + 1` 折叠；运行时切换立即生效 |
| Message 折叠 | 仅最新真实卡片可见，两层背板尺寸、偏移、阴影、命中和过渡正确 |
| Notification 折叠 | 变高卡片位置、`Min(3, threshold)` 可见层、折叠 extent、scale、z-order、clip 与 Top/Bottom transform origin 正确；阈值外旧项同步取得最深层 scale、半裁剪和 card opacity 目标；平铺到折叠只冻结实际变化的可见正文，反向展开与打断立即恢复真实正文 |
| 进入/退出 | 四类宿主方向均从/向 `64 DIP` 偏移；全程 scale=1；opacity 和 translate 使用完整 200ms ease-in-out |
| 队列重排 | 新增、关闭、移除、展开和折叠只改变有效投影目标；退出项保留最后投影，其他卡片从关闭开始同步让位 |
| Hover | gap 内不塌缩；数量和阈值跨界时按当前指针状态重算；Stack 开启时仅在实际 hover 期间暂停全部 |
| 时钟 | 默认时长、零时长、Stack 开启但未 hover 时仍到期、暂停/继续、最近 deadline、多项同时到期和进度值正确 |
| 集合 | MaxItems 淘汰最旧活动项；DestroyAll 一次关闭全部；关闭回调只触发一次 |
| 模板 | retemplate 不丢项，旧 presenter 不再接收状态；禁用 motion 直接收敛 |
| 生命周期 | detach/reattach、rehost、dispose、回调异常及延迟 Dispatcher 操作均无保留链；折叠完成、打断、关闭和重套模板均释放内容位图 |
| manager 激活 | `A.Show -> B.Show -> A.Show` 后栈顶依次为 A、B、A；Message 与 Notification 混合时同样按最近成功提交的 manager 原子排序；组内卡片不跨 manager 交错 |
| 激活生命周期 | 已在栈顶的重复 `Show` 不发布 move；manager 切换只发布一次 collection `Move`，不触发 attach/detach、template reapply、scheduler pause 或卡片释放 |
| 性能 | 基线与优化样本同策略，show/close/toggle/首帧主要指标无可测量回退，热路径无新分配 |
| 平台 | Desktop 与 Browser 主题语义一致；链接注册或模板类型变化通过 NativeAOT 检查 |

自动化测试使用可控时钟验证剩余时间和 deadline，不依赖真实 sleep。内存测试以 `WeakReference` 和强制 GC 验证 owner
链释放以及移出 panel 的 card 不会被 transform cache、transition completion 或 cancellation source 保留；视觉测试同时
检查锚点 Bounds、目标 transform、opacity、IsVisible 与 hit-test，不能只断言单个伪类或最终集合数量。录像走查必须在
60fps 下覆盖连续快速新增、自动关闭、DestroyAll、阈值折叠和 hover 展开，并与参考动效比较进入方向、显现节奏和已有项
让位的连续性。
