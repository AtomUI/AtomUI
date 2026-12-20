# 资源泄漏检测方法调研与对照实验

2026-12-19 · 适用于[首轮专项设计](../specs/2026-12-19-resource-lifecycle-testing-design.md)。
本记录是[正式规范](../../engineering/development/resource-lifecycle-testing.md)的调研依据。没有运行 AtomUI 控件或 Gallery 专项。

## 1. .NET 检测边界

- 从 GC 根追至实例，区分局部引用环和长寿命发布者。对照[事件订阅](https://learn.microsoft.com/en-us/dotnet/csharp/programming-guide/events/how-to-subscribe-to-and-unsubscribe-from-events)、
  [短弱引用](https://learn.microsoft.com/en-us/dotnet/standard/garbage-collection/weak-references)和
  [KeepAlive](https://learn.microsoft.com/en-us/dotnet/api/system.gc.keepalive?view=net-10.0)，检查应存活的发布者没有被提前回收。
  同时核查[依赖注入作用域](https://learn.microsoft.com/en-us/dotnet/core/extensions/dependency-injection-guidelines)及
  [弱表](https://learn.microsoft.com/en-us/dotnet/api/system.runtime.compilerservices.conditionalweaktable-2?view=net-10.0)键的真实寿命。
- [取消注册](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken.register?view=net-10.0)可捕获执行上下文，令牌已经取消时可能在注册调用内同步执行回调。
  [注销注册](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtokenregistration.dispose?view=net-10.0)涉及在途回调等待，
  [释放取消源](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtokensource.dispose?view=net-10.0)本身不发出取消请求。
  分别记录取消信号、旧操作退出、资源归还。检查 UI 线程与回调间的相互等待。
- [线程池计时器释放](https://learn.microsoft.com/en-us/dotnet/api/system.threading.timer.dispose?view=net-10.0)后仍可能执行已排队回调。
  分别观察在途回调和新调度。用[数组归还](https://learn.microsoft.com/en-us/dotnet/api/system.buffers.arraypool-1.return?view=net-10.0)、
  [GCHandle](https://learn.microsoft.com/en-us/dotnet/api/system.runtime.interopservices.gchandle?view=net-10.0)和
  [非托管资源释放](https://learn.microsoft.com/en-us/dotnet/standard/garbage-collection/unmanaged)核对归还方及释放时点。
- 运行时趋势可用 [dotnet-counters](https://learn.microsoft.com/en-us/dotnet/core/diagnostics/dotnet-counters) 观察。
  [dotnet-gcdump](https://learn.microsoft.com/en-us/dotnet/core/diagnostics/dotnet-gcdump) 会触发第 2 代 GC，且事件采集有缓冲开销。
  将其与自然增长测试分开。对照[泄漏诊断流程](https://learn.microsoft.com/en-us/dotnet/core/diagnostics/debug-memory-leak)和
  [dotnet-dump](https://learn.microsoft.com/en-us/dotnet/core/diagnostics/dotnet-dump)，在诊断副本按类型、实例、根链定位，异步场景补查状态机。

## 2. Avalonia 与 AtomUI 对照

本地参考源码位于 `/Users/chinboy/Projects/ReferenceProjects/Avalonia`，版本 12.1.6，提交 `cf8e564674`。
核对其中 `tests/Avalonia.LeakTests/ControlTests.cs` 和 `tests/Avalonia.Headless.UnitTests/LeakTests.cs` 的隔离与保活方式。
[当前依赖](../../../build/Versions.props)为 12.2.2。涉及实现细节时使用 `ilspycmd` 检查本机 NuGet 包
`avalonia/12.2.2/lib/net10.0` 的 Base、Controls 和 Markup.Xaml 程序集。升级时需要重查。

| 核查点 | 对首轮场景的影响 |
| --- | --- |
| [生命周期事件](https://docs.avaloniaui.net/docs/events/lifecycle-events)、[窗口](https://docs.avaloniaui.net/controls/primitives/window)及 `Window.Hide`、`CloseInternal` 相关清理 | 隐藏保留可复用窗口。关闭需确认未被取消，并观测实际平台释放。`Popup.CloseCore` 处置本次 open state，清理宿主及事件。单独判断由 Popup 持有的可复用内容。 |
| [属性观察](https://docs.avaloniaui.net/api/avalonia/avaloniaobjectextensions)与 `AvaloniaPropertyObservable` | 弱引用指向源。初始化还会接入属性事件。长寿命源和观察者之间仍需实测，另查转换器、缓存值和[类处理器](https://docs.avaloniaui.net/docs/properties/metadata-and-callbacks)闭包。 |
| `DynamicResourceExtension.ProvideValue` 和 `DynamicResourceExpression.StartCore/StopCore` | 追查目标、锚点、提供者 Owner 及变更通知。字典主题覆盖会影响订阅。对照 [TokenResourceBinder](../../../src/AtomUI.Core/Data/TokenResourceBinder.cs) 和 [TokenResourceObservable](../../../src/AtomUI.Core/Theme/Resources/TokenResourceObservable.cs)，区分共享键、查询回退及发布者。 |
| [DispatcherTimer](https://docs.avaloniaui.net/api/avalonia/threading/dispatchertimer)、[调度模型](https://docs.avaloniaui.net/docs/app-development/threading)和 `Animation.RunAsync` | Stop 会处理待调度操作及计时器注册。外部仍持有的计时器还要检查 Tick 订阅。动画主动取消可使任务正常结束，应另查订阅与时钟。对照 [Feedback 调度](../../../src/AtomUI.Controls/Feedback/FeedbackLifetimeScheduler.cs)和[文字动效会话](../../../src/AtomUI.Controls/TextEffects/Playback/TextEffectClock.cs)。 |
| `Bitmap.Dispose`、[上传批次](../../../src/AtomUI.Desktop.Controls/Upload/UploadInputBatchOperation.cs)和[平台输入](../../../src/AtomUI.Native/MacOS/MacOSPopupShadowPassThrough.cs) | 分别跟踪图形实现引用、文件与源租约、轮询和原始输入订阅。注入一个清理失败，检查同批其他资源。覆盖平台窗口已先销毁的顺序。 |

## 3. 仓库外合成实验

使用独立 `net10.0` Release 控制台工程引用上述 Avalonia.Base。在 macOS 上使用 .NET 10.0.14，
`dotnet build -c Release --no-restore` 无警告和错误。连续启动三个独立进程，每个进程按同一顺序运行以下十组。
每组使用禁止内联的创建、释放和读弱引用方法，收集前退出创建方法。每个观察点执行完整 GC、等待终结器和第二次完整 GC。
发布者或表按用例保活。每组一个受测目标。三次记录一致。

| 组 | 操作 | 第一次观察 → 退出后再观察 |
| --- | --- | --- |
| 1 | 长寿命事件源发布一次，随后移除处理器并再次发布 | 存活 → 回收，迟到回调 0 |
| 2 | 保留注册，注销并放开注册，再请求取消 | 存活 → 回收，回调 0 |
| 3 | 分配普通强 GCHandle，随后 Free | 存活 → 回收 |
| 4 | 静态弱表的值反向引用键，放开外部键和值 | 回收 → 回收 |
| 5 | 启动长间隔 DispatcherTimer，测试只持计时器弱引用，取回并 Stop | Tick 目标存活 → 回收 |
| 6 | 保留属性订阅，收初值和一次变更，解除后再改值 | 存活 → 回收，解除前 2 次，解除后 0 次 |
| 7 | 丢弃属性订阅令牌，仅保留属性源，再放开源 | 观察者存活 → 回收，源存活时收到 2 次通知 |
| 8 | 丢弃取消注册令牌，保留取消源，再直接 Dispose 源 | 存活 → 回收，取消回调 0 次 |
| 9 | 模拟租约计数加一，故意漏调 Dispose | 回收 → 回收，未归还 1 |
| 10 | 相同模拟租约，显式 Dispose | 回收 → 回收，未归还 0 |

第 7、8 组隔离测试代码自行保留令牌的影响。第 9、10 组使用计数模拟资源，并未分配原生句柄。
两组的弱引用结果一致，借还计数能够检出差异。该试验验证检测思路，未验证桌面消息循环、真实平台释放、产品控件或长时间压力。
