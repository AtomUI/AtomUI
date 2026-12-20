# Win11 资源生命周期 21 条失败路径归因

**[修复后复测](#正式修复与复测)通过 192 / 193 条。** 19 条动效路径及 Window 均已通过，剩余的 [ScrollViewer 同帧卸载](2026-12-20-windows11-scrollviewer-composition-retention.md) 单独跟踪。

2026-12-20 · `release/6.0` · [ba3d0e3b4](https://github.com/AtomUI/AtomUI/commit/ba3d0e3b4465bc517a72c8be210f2faf59b2b851) · [原始验收记录](2026-12-20-v6.4.0-windows11-acceptance.md#资源生命周期)

**21 条失败归为 3 类。** 按[专项规范](../../engineering/development/resource-lifecycle-testing.md)在所有者仍存活时检查，19 条确认 AtomUI 渲染线程在动效结束后仍持有旧控件，1 条确认 Avalonia 合成树保留了已移除的兄弟节点，1 条为测试遗漏参与对象。前两类都有实际的强引用链。重复操作没有显示同一所有者持续累积所有历史实例。

| 归属 | 路径数 | 直接证据 | 建议 |
| --- | ---: | --- | --- |
| AtomUI 渲染线程 | 19 | Windows DWM 计时线程的栈保留上一批帧回调。在临时副本中缩短委托局部变量的存活范围后，两轮均为 0 残留 | 优先修复共享帧回调并补空闲回收用例 |
| Avalonia 合成树 | 1 | 纯 Avalonia 控件也能复现。保活的兄弟节点经旧合成树引用已移除的 `Border` | 单列框架对照，保留同帧失败证据 |
| 测试观察范围 | 1 | 子窗口视觉子树遗漏标题栏，同一呈现根能找到它。5 次实际跟踪均能回收 | 按所属呈现根识别标题栏 |

## 复现与对照

- Windows 11 x64 10.0.26300，150% 缩放，.NET SDK 10.0.300，运行时 10.0.8，Avalonia 12.2.2，Release，`AntDesign.Light.Normal`。正式运行无调试器，使用真实 AtomUI 窗口、HWND 和渲染帧。桌面控件模块标识 `144ef9fd-bd1f-4672-8234-fb42316bf6b4`。
- 用 `scripts/verification/lifecycle.py inventory` 构建并校验清单，先运行 `self-test`。原始套件可用 `python3 scripts/verification/lifecycle.py owners` 复现。本次串行运行该入口对应的 Release 宿主，参数分别为 `owners AntDesign.Light.Normal regular 1` 和 `owners AntDesign.Light.Normal isolated 1`，以同一脚本的 `audit` 核对。常规 191 条，隔离 2 条，共 193 条，517 种对象类型，9,144 条弱引用记录，无缺项、重复或额外路径。唯一参与对象缺口为标题栏。
- [原始分批](../../../tests/AtomUI.ResourceLifecycle.Tests/OwnerCases.cs#L65)每批 6 条，最后一批按余数。每批等待 600 ms 后执行 [4 轮回收](../../../tests/AtomUI.ResourceLifecycle.Tests/Observation.cs#L52)，每轮推进窗口帧、完整 GC、等待终结器、再完整 GC。原有外部发布者保持存活。校准对照为释放样本 0、强持有样本 1、解除后 0。保留正式失败判据，所有额外等待、重挂和行为干预只用于归因。

| 实验 | 通过 / 计划 | 第四轮存活记录 | 缺少参与对象 |
| --- | ---: | ---: | ---: |
| 当前提交，正式宿主 | 172 / 193 | 887 | 1 |
| 临时重编相同 Core 源码，替换同一宿主目录副本中的 Core | 172 / 193 | 887 | 1 |
| 只把帧事件调用移到独立且禁止内联的实例方法，第 1 轮 | 191 / 193 | 1 | 1 |
| 同一改动，第 2 轮 | 191 / 193 | 1 | 1 |
| 原始二进制，仅本次子进程设置 `DOTNET_TieredCompilation=0` | 191 / 193 | 1 | 1 |

最后三次仍未通过的均为 ScrollViewer 和 Window。编译模式对照表明现象对 JIT 生成的局部变量存活范围敏感。正式产品仍使用默认设置。以下试验没有向仓库写入产品或用例改动。

## 19 条路径共用同一渲染线程根

[WindowsRenderPacing](../../../src/AtomUI.Core/Utils/WindowsRenderPacing.cs#L51) 在 Windows 上接入 [DwmVsyncRenderTimer](../../../src/AtomUI.Core/Utils/DwmVsyncRenderTimer.cs#L90)。`Run()` 是长期运行的循环，帧开始时执行 `FrameStarted?.Invoke()`。渲染空闲时线程进入 `_attached.WaitOne()`。即使 [MotionFrameDriver.Stop](../../../src/AtomUI.Core/Animations/Motion/Playback/MotionFrameDriver.cs#L56) 已结束工作，且 [SetPresentationClock](../../../src/AtomUI.Core/Animations/Motion/Playback/MotionFrameDriver.cs#L138) 已退订，栈上仍可能存在最后一批回调。

实际持有链为 `DwmVsyncRenderTimer.Run` 的线程栈 → `System.Action`（多播时经调用列表）→ `MotionFrameDriver` → `_target` → 旧模板、弹层或控件树。导航弹层的一个实例经 `PopupSurface`、`OverlayPopupHost`、`PopupPositionRequest.Target` 到达 `TopNavItem`。Dialog 的一个多播委托同时指向遮罩和内容。

在临时副本中用弱句柄标记观察目标。独立的 ClrMD 4.2.751201 进程在第四轮回收之后读取托管堆，从根遍历引用并核对存活对象。每次采样内按对象地址去重，不跨 GC 使用地址。原始 19 条路径共 886 条存活记录，按路径去重后合计 636 个对象。表中“对照”指隔离帧回调后两轮分别存活的记录数。

| 控件 | 路径 | 原始记录 | 去重对象 | 动效目标 | 对照 |
| --- | --- | ---: | ---: | --- | --- |
| AutoComplete | open-close-reopen-close | 49 | 35 | PopupSurface | 0 / 0 |
| BackTopFloatButton | scroll-button-reattach | 4 | 4 | Panel | 0 / 0 |
| Cascader | filter-multiple-clear | 71 | 71 | PopupSurface | 0 / 0 |
| Cascader | open-close-reopen-close | 75 | 48 | PopupSurface | 0 / 0 |
| Collapse | source-mutate-reset-replace | 9 | 9 | ContentViewport | 0 / 0 |
| Dialog | open-close-reopen-close | 35 | 32 | Border、OverlayDialogMask | 0 / 0 |
| Dialog | open-detach | 25 | 25 | Border、OverlayDialogMask | 0 / 0 |
| Drawer | open-detach | 16 | 16 | Border | 0 / 0 |
| DropdownButton | menu-flyout-reopen | 52 | 29 | PopupSurface | 0 / 0 |
| Expander | expand-reverse-remove | 12 | 12 | ContentViewport | 0 / 0 |
| GradientColorPicker | open-close-reopen-close | 228 | 118 | PopupSurface | 0 / 0 |
| MessageBox | confirm-dismiss | 41 | 35 | Border、OverlayDialogMask | 0 / 0 |
| NavFlyoutPresenter | grouped-flyout-remove | 50 | 29 | PopupSurface | 0 / 0 |
| PopupConfirm | confirm-show-dismiss | 4 | 4 | PopupSurface | 0 / 0 |
| Select | multiple-to-tags | 86 | 57 | PopupSurface | 0 / 0 |
| Select | open-close-reopen-close | 66 | 49 | PopupSurface | 0 / 0 |
| ToolTip | tip-replace-dismiss | 4 | 4 | PopupSurface | 0 / 0 |
| TreeSelect | open-detach | 50 | 50 | PopupSurface | 0 / 0 |
| WindowNotificationManager | notification-expire-dispose | 9 | 9 | Border | 0 / 0 |

### 渲染线程在空闲时保留了什么

再次按原顺序跑完 193 条路径，带栈帧采样的诊断宿主与正式宿主逐条结果一致。19 次异常动效采样中，636 / 636 个去重对象都能追到 `DwmVsyncRenderTimer.Run()` 栈槽中的委托。每次采样该线程都停在 `WaitOne()`，计时器的 `FrameStarted`、`_tick` 已为空，`_framesInFlight` 为 0。共检查 22 个 `MotionFrameDriver` 实例，全部满足 `_presentationClock == null`、`_subscription == null`、`_framePulseQueued == 0`。这排除了仍在运行的动效或仍注册的帧事件对这些对象的持有。以上数量为不同批次合计，不能用来估算某一刻的驻留对象数或内存字节数。

首轮堆诊断还复现了原验收中偶发的 `AvatarGroup.overflow-regroup`，额外 3 条记录对应 3 个对象，根同样经 `MotionFrameDriver` 到达 `PopupSurface`。该轮通过 171 / 193。正式复现和第二轮堆诊断均通过 172 / 193。偶发项单列，不计入两轮原验收共有的 21 条。

### 重复操作与释放边界

分别用独立进程连续执行 5 次，保留每轮弱引用，按相同的等待和回收规则检查新旧样本。数组按创建顺序列出各轮存活记录。

| 检查点 | Dialog.open-detach | NavFlyoutPresenter.grouped-flyout-remove |
| --- | --- | --- |
| 第 5 次操作结束 | 0 / 0 / 0 / 0 / 25 | 0 / 0 / 0 / 0 / 50 |
| 空闲 2.3 秒 | 同上 | 同上 |
| 关闭样本宿主，保留监测窗口，等待 1.8 秒 | 同上 | 同上 |
| 释放测试保活的发布者，再空闲 3.2 秒 | 同上 | 同上 |
| 同进程另开窗口运行一次 PopupConfirm 动效并关闭后 | 0 / 0 / 0 / 0 / 0 | 0 / 0 / 0 / 0 / 0 |

两条路径在空闲和关闭后均能直接看到渲染线程上的旧委托。只要后续没有新动效覆盖该栈槽，最后一批目标就可能长期存活。连续操作中旧批次能释放，当前证据支持最后一批回调滞留，未观察到随操作次数线性增长。正式验收仍应在启动下一次动效之前判断释放。

临时对照只将 `FrameStarted?.Invoke()` 移入标有 `MethodImplOptions.NoInlining` 的无参实例方法，委托的读取和调用都在该方法内完成，返回后对应栈帧结束。建议以此为修复方向，保留原有帧顺序，补测最后一次动效结束后空闲时能回收、下次动效仍能启动，并复核帧节奏。关闭分层编译仅用于交叉验证。

## ScrollViewer.removed-sibling-control

[原用例](../../../tests/AtomUI.ResourceLifecycle.Tests/WorkflowCases.cs#L202)直接创建 `Avalonia.Controls.ScrollViewer`，内容为 `Border`，并在同一个 `StackPanel` 上放置一个兄弟 `Border`。移除兄弟节点后，套件在同一轮清空样本容器，并按约定保活滚动控件。第四轮仍有 1 个已移除的兄弟节点存活，释放保活来源后归零。

实测强引用链为 `Observation._publishers` → `Avalonia.Controls.ScrollViewer` → `ScrollViewportPresenter` → 内容 `Border` → `_borderVisual` → 沿 `_parent` 到旧合成树祖先 → `Children` → 旧兄弟的 `CompositionBorderVisual` → `Visual` → 已移除的 `Border`。此时该兄弟的视觉父节点已为空。

| 额外对照，每次独立建树并保活留下的控件 | 存活兄弟数 / 次数 |
| --- | ---: |
| 同帧移除兄弟并卸载父容器 | 5 / 5 |
| 移除兄弟后再推进两帧才卸载父容器 | 0 / 5 |
| 检查回收时父容器仍挂载 | 0 / 5 |
| 改用普通 Avalonia Border，完全没有滚动操作，同帧卸载 | 5 / 5 |
| 改用空 StackPanel，同帧卸载 | 0 / 5 |

保活来源不变时，重新挂载这些父容器即可全部释放。复用同一滚动控件和父容器连续执行 8 次，第 8 次为 `0 / 0 / 0 / 0 / 0 / 0 / 0 / 1`，再挂载后全部归零。当多个独立的旧树分别被保活时，每棵都可能留下对象。

本地 Avalonia 参考源码 `5d9e6d1b0e`（12.2.0）中，`Visual.Composition.cs` 的 `DetachFromCompositor` 会清空合成视觉对象，`SynchronizeCompositionChildVisuals` 在其为空时提前返回，`Border.cs` 还缓存了 `_borderVisual`。这为同帧卸载时合成子列表未及时更新提供了解释。实际运行版本为 12.2.2，归因以运行时引用链和纯 Avalonia 对照为准。

正式套件已有的 `removed-sibling-after-frame` 四轮均为 0。建议将这对同帧和跨帧场景明确标记为 Avalonia 基线，再用 AtomUI 的 ScrollViewer 做对应比较。当前证据能确认底层合成树持有，无法据此认定 AtomUI 的 ScrollViewer 有独立泄漏。直接取消保活或延迟卸载会掩盖原场景。

## Window.show-hide-reopen-close

[WindowCycle](../../../tests/AtomUI.ResourceLifecycle.Tests/OwnerCases.cs#L140) 只调用 [row.Tree(child)](../../../tests/AtomUI.ResourceLifecycle.Tests/Observation.cs#L29)，未覆盖[要求跟踪的 WindowTitleBar](../../../tests/AtomUI.ResourceLifecycle.Tests/Participants.cs#L169)。正式用例跟踪到的 10 条记录全部回收，失败原因是缺少标题栏参与证据。

临时用例保持显示、隐藏、重开、关闭语义。5 次均在子窗口视觉子树中找到 0 个标题栏，在 `child.GetPresentationSource().RootVisual`（`Avalonia.Controls.TopLevelHost`）中找到唯一 1 个已加载、实际可见、高度为正的标题栏。它与子窗口的呈现源引用相同，`TopLevel.GetTopLevel(bar)` 返回空。将其单独纳入跟踪后，5 次均只触发一次关闭，平台句柄已释放，所有跟踪对象存活数均为 0。建议按呈现源对象身份查找并验证唯一性，保留原参与对象要求。

## 初次诊断范围

初次排查限定于 Win11 默认主题下的托管对象可达性。未测量长时间自然内存增长或非托管资源总量。此阶段仅对临时副本或单独的测试子进程做干预，正式套件有 21 条未通过。诊断宿主、临时源码、堆引用链与运行日志已清理。

## 正式修复与复测

2026-12-20 在 `ba3d0e3b4` 的工作区应用两处修改，使用相同的 Windows 11 桌面和 Release 配置复测。

- [DwmVsyncRenderTimer.RenderFrame](../../../src/AtomUI.Core/Utils/DwmVsyncRenderTimer.cs#L103) 用禁止内联的单帧方法读取并调用 `FrameStarted` 和 `Tick`。长期运行的循环不保存回调快照。DWM 等待、等待后重读 Tick、帧时间更新、事件调用顺序及 `finally` 清空在途帧计数均保持原样。
- [WindowCycle](../../../tests/AtomUI.ResourceLifecycle.Tests/OwnerCases.cs#L140) 仍跟踪子窗口原有视觉树，在同一呈现源下核验唯一已加载、可见且有实际高度的标题栏。仅当标题栏在子窗口视觉子树以外时，单独跟踪该对象。保留隐藏、重开、关闭次数和平台句柄断言。

### 原生资源生命周期

运行 `python3 scripts/verification/lifecycle.py owners`。Release 构建无警告、无错误。常规和隔离进程均报告 HWND，校准的释放、强持有、解除持有分别为 0、1、0。宿主模块标识为 `d379d1d5-c821-4c5a-92a0-15b7392ccf17`。

| 范围 | 实测 / 计划 | 通过 | 失败 | 证据缺口 |
| --- | ---: | ---: | ---: | ---: |
| 常规 | 191 / 191 | 190 | 1 | 0 |
| 隔离 | 2 / 2 | 2 | 0 | 0 |
| 合计 | 193 / 193 | 192 | 1 | 0 |

默认主题下覆盖 124 个场景所属类型，实际观察 518 种对象，共 9,145 条弱引用记录。没有缺失、重复或额外路径。前表的 19 条动效路径四轮全部为 0，原验收偶发的 AvatarGroup 也为 0。Window 从原先的 10 条记录增加到 11 条，包含 1 个 WindowTitleBar，四轮均为 0。仅 [ScrollViewer 同帧卸载](2026-12-20-windows11-scrollviewer-composition-retention.md) 仍有 1 个 Border 存活，故专项进程按原判据返回 1。

另用正式宿主按路径筛选复核，以下次数不计入 193 条。修复前单跑 PopupConfirm 存活 4 条，修复后为 0。单独筛选 `open-detach` 改变了分批顺序，修复前 18 条中 DatePicker、TreeSelect、Dialog 各留 162、50、25 条，修复后 18 / 18 通过。Window 在 AntDesign.Light.Normal 连续 5 次，PrimeNG.Aura.Dark.Compact 和 Shadcn.Vega.Light.Normal 各 1 次，均只跟踪到 1 个标题栏，四轮存活数均为 0。

### 帧回调与动效

在临时原生宿主内对独立 DWM 计时器重复挂接同一接收者的两种回调。确认先收到帧开始再收到 Tick，至少交付 4 帧后清空 Tick 并退订帧事件，保持计时器存活，等空闲后做 4 轮完整 GC。在任何下一次挂接前检查弱引用及帧计数。每个进程重复 3 次，五组对照中原版本 15 / 15 次保留最后一个接收者，修复后 15 / 15 次回收。两侧回收期间帧计数均未增加。

使用同一临时桌面宿主，仅替换 Core 程序集。原版模块标识 `ed7fddc4-6ec2-4f30-9418-7339c69eb519`，修复版 `22a33d50-6761-4fb1-957c-7169c227d717`，后者与正式复测目录中的 Core 文件哈希一致。两侧都使用默认分层编译和正式 DWM 帧时钟。窗口为 1170 × 800 DIP，150% 缩放，约 240 Hz。每侧 5 个独立进程，顺序为 AB、BA、AB、BA、AB。窗口保持激活，先预热展开和收起，再连续平移动画并以 480 ms 间隔切换 Expander，记录 12 段共 5.76 秒。A 为原版，B 为修复版。

| 轮次 | 帧间隔样本数 A / B | 平均间隔 ms A / B | P95 ms A / B | 超过 1.5 个刷新周期的次数 A / B |
| --- | ---: | ---: | ---: | ---: |
| 1 | 1241 / 1276 | 4.637 / 4.510 | 8.894 / 8.790 | 139 / 104 |
| 2 | 1235 / 1151 | 4.659 / 4.996 | 8.886 / 9.068 | 145 / 227 |
| 3 | 783 / 1333 | 7.334 / 4.317 | 9.545 / 4.362 | 595 / 48 |
| 4 | 1287 / 1234 | 4.471 / 4.663 | 8.773 / 8.989 | 93 / 146 |
| 5 | 1236 / 816 | 4.652 / 7.053 | 8.991 / 9.696 | 143 / 559 |

按每轮结果取中位数，平均帧间隔从 4.652 ms 到 4.663 ms，P95 从 8.894 ms 到 8.989 ms，P99 从 9.292 ms 到 9.310 ms，超过 1.5 个刷新周期的比例从 11.57% 到 11.83%。含约 600 ms 预热的进程 CPU 时间中位数从 2.59 秒到 2.09 秒，进程托管分配量除以采样 UI 帧数约为 9,927 和 9,994 字节。分配量包含演示控件和采集器，无法单独归给计时器。

总计采得 5,782 和 5,810 个渲染帧间隔。原版最长 12.66 ms，修复版有两帧超过 16.67 ms，分别为 17.14 和 16.84 ms。原版第 3 轮与修复版第 5 轮波动较大，第 3 轮的两次采样与验证计划分析有时间重叠，所有样本均予保留。配对方向不一致，未发现稳定的帧间隔退化，无法据此保证每帧达到显示器刷新率。这里测量的是帧开始回调间隔，未测物理呈现延迟。

每侧 60 次展开或收起均到达预期终态，每段记录 21 至 42 个不同的中间高度及 20 至 39 个中间透明度样本。每个进程再验证空闲 350 ms 不增帧、唤醒、展开中途反向收回和重新展开。修复版 5 / 5 次均能从中间高度回到 0，再恢复到约 228.67 DIP。未发现动效卡死或终态错误。

### 清理及最终模块验证

保留原生生命周期专项的 193 条路径和原断言，修正 Window 对已登记参与对象的观察。现有的 19 条路径已经能暴露帧回调持有问题。用于区分栈根和测量帧间隔的临时桌面宿主依赖 Windows DWM 和交互桌面，验证后已清理源码、构建副本和原始数据，未新增全局单元测试。

清理后在 Release 下以 `FullyQualifiedName~AtomUI.Core.Tests.RenderLoopReflectionTests` 筛选渲染计时器交接测试，1 / 1 通过。重新构建生命周期宿主无警告、无错误，再次运行 `show-hide-reopen-close`，11 条观察记录四轮均为 0。`python3 scripts/verification/test.py audit` 与 `git diff --check` 通过。
