# AtomUI 独立窗口资源生命周期实测

2026-12-19 · macOS arm64 · `release/6.0` · 产品提交 `6357935f2ed7` · **首轮专项未通过**

本文保留修复前的原始结论。对应改动、复测与外部依赖对照见[资源生命周期修复记录](2026-12-19-resource-lifecycle-fixes.md)。

[逐控件记录](2026-12-19-resource-lifecycle-controls.md)列出每个公开控件的场景、触发入口、实测主题数和结果。
[专项工程](../../../tests/AtomUI.ResourceLifecycle.Tests/README.md)及[运行脚本](../../../scripts/verification/lifecycle.py)可独立复测。
[长期规范](../../engineering/development/resource-lifecycle-testing.md)、[设计目标](../specs/2026-12-19-resource-lifecycle-testing-design.md)、
[检测方法与校准实验](2026-12-19-resource-lifecycle-research.md)分别记录判定方法、计划负载及技术依据。

## 结论

- 已确认 DataGrid 在移除操作列、详情展开列、行排序列后，通过属性绑定持续持有已经离树的旧内容。普通文本列对照可回收。
- Dialog 在保持打开状态时随宿主离树，48 个主题组合都出现正文按钮字重为 0 的布局异常，无法取得这一路径的回收结论。
- 批量替换动画图标时出现帧超时和退出异常。默认负载存在成功与失败两种结果，不能放行。
- 滚动相关的两条产品路径和一条 Avalonia 对照路径有条件性保留。复用同一个滚动目标 1,000 次，只剩 1 个按钮，
  放开目标后为 0。此处未观察到持续累积。原生采样中的分配没有足够依据归到某个 AtomUI 控件。

## 范围与证据

使用 .NET 10.0.14、Avalonia 12.2.2、Release、macOS 27.2.1 (26B131)。
基础、压力及首批专属用例中 `AtomUI.Desktop.Controls` 的模块标识为 `1cc40cd0-6a48-4ff6-a58e-5bf083879bfc`。
重新构建后，隔离、补充及关窗复测使用 `b7c9c860-9a8a-42c0-b506-a2e986faa7a0`。用 PEReader 逐一比较了该程序集 37,035 个方法体与托管资源，两次构建一致。
测试程序分批增加用例，未在这些批次间修改产品代码。保留同一产品的首次异常，单项复测不累加到覆盖率。
每次启动保留监测窗口，在其他可见 [atom:Window](../../../tests/AtomUI.ResourceLifecycle.Tests/DemoWindow.axaml)
操作控件。记录原生句柄类型 `NSWindow` 及主题实际切换结果。测试工程直接引用产品及设计语言项目，没有 Gallery 或无头平台依赖。

- 枚举指定产品程序集中的 1,338 个具体、非开放泛型 Control 类型。241 个公开非图标、844 个公开生成图标、253 个内部类型。
  可独立构造的非图标控件有 236 个。Window、Popup、Watermark、NavFlyoutPresenter 和 SplashWindow 走各自宿主路径。
- 124 个公开非图标控件是专属场景入口，另有启动窗口。117 个参与类型按实际所有者登记，LineEdit 同时有直接入口和 Form 参与路径。
  合并后为 241 个。通过真实父场景检查部件，不能把父场景当作每个部件都有独立交互用例。
  例如 SliderThumb 在 Slider 的手柄变化时验证，另有按下、移动、提交、禁用、离树及捕获丢失测试。
- 12 个预设包括 AntDesign，PrimeNG 的 Aura、Lara、Nora 和 Shadcn 的 Vega、Nova、Maia、Lyra、Mira、Luma、Sera、Rhea。
  各自展开 Light、Dark 和 Normal、Compact，共 48 组。
- [观测器](../../../tests/AtomUI.ResourceLifecycle.Tests/Observation.cs)使用窗口关闭后立刻释放、故意静态保留及清除静态引用三个步骤。
  每个步骤四轮结束时预期存活数为 0、1、0。操作方法返回并经过真实帧后，在工作线程执行强制 GC、等待终结和再 GC。
  取四轮后的弱引用存活数判断。需要时继续保活外部发布者，再解除保活做归因。补测不会抹去首次失败。
- 脚本按主题、完整类型、路径、轮次核对结果，检查实际弱引用类型、指定部件、校准及起止事件。主批次先运行了 162 条常规路径，
  后增加对照主体与部件检查，使用原始逐行记录重新核对。再独立执行[变化场景](../../../tests/AtomUI.ResourceLifecycle.Tests/ChangeCases.cs)和[部件移除场景](../../../tests/AtomUI.ResourceLifecycle.Tests/TeardownCases.cs)。
  记录行数含重复主题，不能用来表示独立使用路径数。一次结果可以包含窗口、控件、模板后代和数据源等多个弱引用。

## 分批结果

| 批次 | 实际结果 | 判定 |
| --- | ---: | --- |
| 实例构造与窗口内重挂 | 1,080 类 × 2 路径 × 48 = 103,680 | 全部通过 |
| 非图标替换和关窗 | 236 类 × 48 = 11,328 | 全部通过 |
| 图标替换和关窗，每窗 40 个 | 844 类 × 48 = 40,512 | 此负载全部通过 |
| 图标每窗 160 个 | 首次默认主题 844 项通过，后续复测中途退出 | 渲染失败，跨主题矩阵未完成 |
| 启动窗口 | 1 | 通过 |
| 专属常规路径 | 189 × 48 = 9,072 | 8,736 通过，192 条 DataGrid 失败，144 条滚动相关失败 |
| 专属隔离路径 | Dialog 每组独立进程，共 48 次 | 全部出现布局异常，回收检查未完成 |

本轮登记 190 个专属场景，含 2 个纯 Avalonia 滚动对照。常规批次为 162、19、4、4 条互不重复的路径。
按登记清单逐键复核已完成批次，未发现缺项、重复、未知路径或未命中指定部件。
启动、基础、普通控件换窗、每窗 40 个图标换窗和常规场景合计 164,593 条完成回收观测的记录。
其中 336 条首次检查失败，另有上表单列的隔离异常与高负载渲染失败。自然回收压力、诊断对照、重复试跑和 Gallery 不计入上述数字。
所有公开类型均有记录。253 个内部类型观察到 223 个，未观察到 30 个。

## 发现与复现

### 1. 已确认 DataGrid 动态删列后存在托管泄漏

```bash
python3 scripts/verification/lifecycle.py owners --select operation-column-remove
python3 scripts/verification/lifecycle.py owners --select columns --variant '*'
```

[复现用例](../../../tests/AtomUI.ResourceLifecycle.Tests/TeardownCases.cs)保留一张有数据和固定文本列的表，动态追加一列，
确认生成了单元格后移除，等待一帧，核对列数和单元格离树。先在单次操作列移除时观察到残留。
对照实验在同一张表上连续执行 20 代，最后移除数据源并使表格离树，仍由测试代表应用保留表格。
每个类型使用独立的表，均复用其自身的 20 代。每代的旧列和可见单元格内容都以弱引用记录。

| 追加的列 | 默认主题的列存活 / 跟踪 | 默认主题的内容存活 / 跟踪 | 内容类型 |
| --- | ---: | ---: | --- |
| 普通文本 | 0 / 20 | 0 / 100 | TextBlock |
| 行操作 | 20 / 20 | 100 / 100 | DataGridOperationButtons |
| 详情展开 | 20 / 20 | 100 / 100 | DataGridRowExpander |
| 行排序 | 20 / 20 | 100 / 100 | DataGridRowReorderHandle |

48 个组合全部重现。因密度和模板差异，每代实际创建 5、7 或 8 个可见单元格内容。
跨 48 组，每类列分别跟踪了 960 代和 5,880 个内容实例。三类专用列在四轮检查中各有 960 个旧列和 5,880 个内容存活，
文本列相应计数为 0。192 个数据源在表格仍保活时已回收。解除表格保活后，144 条重复移除异常和 48 条单次移除异常的存活数全部降至 0。

默认主题下在保活表格时采集了单列和重复移除两份独立堆转储。重复实验中用 `dumpheap` 查到上述三类列各 20 个、
三类内容各 100 个。每类抽取一个旧实例执行 `gcroot`，六条样本都能从保活表格到达。重复出现的链如下。

- 表格 → Avalonia 属性变更事件 → IndexerBindingExpression → 旧按钮、展开器或排序手柄。
- 表格 → 同一类绑定 → ValueStore → DataGridCell → 已移除的列。

[删列代码](../../../src/AtomUI.Desktop.Controls.DataGrid/DataGrid.Columns.cs#L1110)调用
[DataGridCellCollection.RemoveAt](../../../src/AtomUI.Desktop.Controls.DataGrid/Cell/DataGridCellCollection.cs#L42)，
释放单元格到行的绑定并从集合删除。对照[整行释放逻辑](../../../src/AtomUI.Desktop.Controls.DataGrid/Row/DataGridRow.Privates.cs#L758)，
后者会遍历仍在集合中的单元格，调用列的 `ReleaseElement`。已经删掉的单元格不在这次遍历中。
[操作列](../../../src/AtomUI.Desktop.Controls.DataGrid/Column/DataGridOperationColumn.cs#L64)、
[详情列](../../../src/AtomUI.Desktop.Controls.DataGrid/Column/DataGridDetailExpanderColumn.cs#L46)、
[排序列](../../../src/AtomUI.Desktop.Controls.DataGrid/Column/DataGridRowReorderColumn.cs#L50)
分别用这个入口释放到表格的绑定。

残留数量随代数增长，旧对象已不能再参与当前表格，具有实际持有链和普通文本列对照。
即使表格释放后能回收，这仍是长寿命表格内的泄漏。修复应在永久丢弃单元格前完成对应的列级清理，
区分用于回收复用的行。验收时须在保活表格的条件下就能收回旧列和内容。此轮只记录和复现，未修改产品实现。

### 2. 弹层 Dialog 打开时直接移除

```bash
python3 scripts/verification/lifecycle.py owners --select isolated --variant '*'
```

[最小场景](../../../tests/AtomUI.ResourceLifecycle.Tests/OwnerCases.cs)使用按钮作为定位目标，创建 Overlay 模式的 Dialog，
包含正文按钮和 OkCancel 操作。打开后等待真实帧，保留打开状态直接从宿主移除，推进下一次布局。
[离树回调](../../../src/AtomUI.Desktop.Controls/Dialog/Dialog.Lifecycle.cs#L478)会请求强制关闭。

在同一原生应用中为各组合分别新建进程。48/48 进程校准成功并在此路径抛出 `ArgumentException: Font weight must be > 0.`，
均在出现回收记录前退出。此处是布局异常，缺少回收结论。正常显式关闭后再打开、独立窗口模式和 MessageBox 场景都已通过。

移除前后记录实际 TextBlock 的宿主、字重和加载状态。正文按钮移除前字重 400、500、600、700 分别有 4、32、8、4 组，
移除后 48 组仍在树中参加布局的正文按钮文本字重全部变成 0。以默认主题为例，标题从 600 变为 700，正文从 400 变为 0。
随后 `TextBlock.CreateTextLayout` 构造 Typeface 时失败。检查[按钮外观资源](../../../src/AtomUI.Desktop.Controls/Buttons/Themes/ButtonAppearanceResources.axaml#L22)
和[默认字重](../../../src/AtomUI.Desktop.Controls/Buttons/Button.Properties.cs#L22)可见字重来自令牌，
模板继续使用 DefaultFontWeight。需核对强制关闭动画期间令牌宿主与浮层子树的释放先后，当前证据不能证明是哪一次退订导致。

在默认主题下各做一项对照，单独把正文换为纯文本，或保留按钮并禁用 Dialog 动画。两项都完成布局和回收检查，
未触发异常。这两处仅在隔离诊断版本中变更，保留真实故障路径用于回归。

### 3. 滚动目标仍存活时，同轮离树的对象被保留

```bash
python3 scripts/verification/lifecycle.py owners --select BackTopFloatButton --repeat 3
python3 scripts/verification/lifecycle.py owners --select ScrollViewer --repeat 3
```

[操作和对照](../../../tests/AtomUI.ResourceLifecycle.Tests/WorkflowCases.cs)在同一窗口改变移除顺序。首次四轮检查时继续保活滚动目标。

| 路径 | 退出条件 | 结果 |
| --- | --- | --- |
| `scroll-retarget` | 滚动 A，换绑 B，移除按钮，允许父容器提交后续帧 | 旧按钮回收 |
| `scroll-retarget-remove-together` | 同一轮移除按钮和容器 | 四轮均有 BackTopFloatButton、IconPresenter、VerticalAlignTopOutlined 和 BackTopProgressRing 各一条 |
| `scroll-reuse-same-viewer` | 同一滚动目标，连续创建并移除 20 个按钮 | 每组四轮均保留 1 个按钮，另外 19 个已回收 |
| `removed-sibling-control` | 纯 Avalonia ScrollViewer 与 Border 作为兄弟节点，同轮移除 | 四轮均保留 1 个 Border |
| `removed-sibling-after-frame` | 同一对照，移除 Border 后让父容器继续渲染两帧 | Border 回收 |

前述对照只复用 AtomUI 窗口，未实例化 AtomUI ScrollViewer。AtomUI 的 `scroll-content-replace` 另行检查。
解除外部强引用后重复四轮，48 组共 144 条首次残留记录全部归零。同轮退出（含纯框架对照）仍标为失败，不能用后测结果冲销。

[按钮源码](../../../src/AtomUI.Controls/FloatButton/AbstractBackTopFloatButton.cs#L163)在离树和换目标时执行 ScrollChanged 退订。
早期带 Gallery 依赖的试验宿主中，GC 对象图给出的候选关系从测试保活的 ScrollViewer，经 ScrollViewportPresenter、
Border、CompositionBorderVisual、CompositionVisualCollection 等合成对象到按钮。该次 `gcdump` 有数据损失提示，
不能把候选关系当成唯一根链。独立工程重现了同样的生命周期差异。现有证据支持末次视觉对象受滚动目标生命周期影响，
未证明按次数累积，也不能由此直接认定是事件未退订。额外的独立诊断将同一滚动目标的循环从 20 次增至 1,000 次，仅延长驱动超时，回收预算不变。
1,000 个不同实例中，四轮均剩 1 个，放开目标后为 0。要确认根因仍需在保活滚动目标的相同条件下对比完整堆根和合成提交前后对象图。

### 4. 批量替换正在播放动画的图标时绘制超时

```bash
python3 scripts/verification/lifecycle.py windows --select icons
python3 scripts/verification/lifecycle.py windows --select icons --icon-batch 40 --variant '*'
```

[换窗场景](../../../tests/AtomUI.ResourceLifecycle.Tests/WindowCases.cs)先显示图标，切换 Spin 和 Pulse，
通过 `CreateInstance` 构造同类型替代实例，换入原位置，最终关闭窗口。
早期默认主题单独运行时完成全部 844 个图标，后续在同一主题的 4 次高负载复测中发生相同异常，
其中 2 次先测普通控件、2 次只测图标。先测普通控件的两次均在进入图标批次后失败，只测图标的两次均在完成 160 项后失败。
首次通过不能说明原负载稳定。

附加诊断定位在第 2 批（CodepenSquareFilled 至 FileSyncOutlined）的替换实例阶段。15 秒内未收到下一次帧回调。
超时后退出窗口时，`MediaContext.SyncDisposeCompositionTarget` 触发同步渲染，
`ServerCompositorAnimations.Process` 抛出 NullReferenceException，退出码 134。
帧超时先出现，不能把关闭栈当成首次故障的根因。没有故障批次的完整回收数据，这些用例也不能算内存泄漏。

默认主题每批 160 个，单独取消 Spin 和 Pulse 后 844 项完成。保留动画每批改成 40 个，同样完成 844 项。
在 48 个组合中以每批 40 个图标完成 40,512 项，均通过并完成回收检查。较小负载下的成功不能证明原异常已经解决。
需要进一步对比[图标动画的启动、重启及离树停止](../../../src/AtomUI.Core/Controls/Icon/Icon.cs#L452)与合成器提交顺序。
保留默认的 160 个负载及原阈值。运行入口将普通控件与图标关窗分进程，避免互相阻断。

## 资源检查与压力

[Upload](../../../tests/AtomUI.ResourceLifecycle.Tests/UploadCases.cs)通过受控传输读取真实流，核对每次打开都有归还、结束次数和取消次数。
成功、失败再试、取消、移除、传输中离树均有单独用例。另测待加入队列时离树。
[异步场景](../../../tests/AtomUI.ResourceLifecycle.Tests/AsyncCases.cs)覆盖迟到查询和打开中的流被替换。
[资源场景](../../../tests/AtomUI.ResourceLifecycle.Tests/ResourceCases.cs)把带 DynamicResource 的 NavNode 在两个保活的导航控件间往返，
检查旧资源改动不再写入，并单独观察节点。TimerStatistic 检查离树停表和重入恢复。
这些用例有行为或归还断言，其他大多数用例主要验证弱引用和状态。

下表为采样首值、末值和峰值，内存单位 MiB。RSS 取进程工作集，托管内存取 `GC.GetTotalMemory(false)`。
首值为首批操作后样本。各行来自不同进程，运行时间、预热及缓存状态不同。

| 批次 | 样本 | RSS 首 / 末 / 峰 | 托管内存首 / 末 / 峰 | 线程首 / 末 / 峰 | Gen2 首 → 末 |
| --- | ---: | --- | --- | --- | --- |
| 48 组基础强制回收 | 1,248 | 220.0 / 434.8 / 439.5 | 10.7 / 60.3 / 64.0 | 29 / 26 / 30 | 24 → 10,003 |
| 162 条常规路径 × 48 组 | 1,296 | 240.0 / 553.3 / 553.7 | 12.2 / 62.5 / 63.2 | 27 / 23 / 39 | 24 → 10,823 |
| 19 条补充路径 × 48 组 | 192 | 256.3 / 366.5 / 368.9 | 15.3 / 34.4 / 37.0 | 29 / 24 / 36 | 24 → 1,552 |
| 236 个控件 × 48 组换窗 | 960 | 222.6 / 427.7 / 432.0 | 8.6 / 54.8 / 59.2 | 28 / 24 / 28 | 24 → 7,716 |
| 图标每窗 40 个 × 48 组 | 1,056 | 224.5 / 296.2 / 296.2 | 8.0 / 19.7 / 21.3 | 28 / 23 / 28 | 24 → 8,464 |
| 部件移除 4 条 × 48 组 | 48 | 263.6 / 334.7 / 335.4 | 18.5 / 31.0 / 32.6 | 28 / 26 / 28 | 24 → 776 |
| 四类列连续移除 × 48 组 | 48 | 302.6 / 361.9 / 377.2 | 106.6 / 145.9 / 168.1 | 30 / 26 / 30 | 25 → 844 |
| 236 个非图标独立控件，20 轮自然回收 | 400 | 222.6 / 391.0 / 416.0 | 12.6 / 86.6 / 135.4 | 30 / 24 / 31 | 16 → 89 |
| Slider 100 轮自然回收 | 100 | 222.3 / 230.1 / 230.2 | 11.7 / 16.5 / 16.7 | 30 / 28 / 30 | 16 → 16 |
| Slider 100 轮强制回收 | 100 | 218.7 / 230.9 / 230.9 | 10.4 / 10.5 / 10.5 | 29 / 25 / 31 | 24 → 816 |

自然回收批次分别为 9,440 和 200 行，校准后未主动触发 GC。Slider 强制回收对照 200 行均通过。
自然回收时保留的对象受回收时机影响，不能计为回收通过或泄漏。RSS 包含运行时、原生分配和渲染缓存。

首批专属场景执行期间，每约 10 秒记录一次进程数字文件描述符，共 207 次。去掉启动前两分钟的 12 个样本，
剩余 195 次均为 219 个。`vmmap -summary` 在完成第 26 组和第 47 组后各取一次。物理占用从 617.7M 到 654.3M，
IOSurface 从 14 个区域、87.7M 常驻变为 17 个区域、131.5M 常驻。两次处于不同 UI 阶段，不能排除图形缓存，
也不足以说明原生图形资源已全部归还。

`leaks` 在未启用分配栈的千次复用测试中报告 2 块共 384 字节。启用 `MallocStackLogging` 后，
两次空宿主对照、20 次和 1,000 次复用各一次，四个独立进程均报告两块 320 和 160 字节的分配，
均来自 .NET 的 `GetTLSIndexForThreadStatic`。同配置下未观察到相对空宿主的增量。
补做同样未启用分配栈的空宿主，亦报告 256 和 128 字节各一块。首次无栈的两块无法逐块确认归属。此项只检查所采样的进程和时点。

## 调整过的测试及补充证据

- PrimeNG.Aura.Dark.Compact 下，Drawer 关窗后固定等 350 毫秒，两次仍可见。改为等待 Closed 并检查状态，
  单项三轮共六次约 511–525 毫秒，四轮回收均无残留。原断言早于关闭动画完成。
- AsyncImage 的延迟流工厂曾通过测试闭包持有旧控件。对象图指向测试委托，将流源工厂独立后原场景三次复测无残留。
  TourLayer 属于可复用层，退出条件为隐藏和脱离本次所有者。对长期持有的 UI 项，区分仍在 Items 中和清空后的状态。
- Gallery 仅作为前期集成观察，与首批独立用例使用的模块标识不同。81 页 × 48 组共 3,888 次导航，固定种子 640，另有默认主题 81 页。
  在固定等待后，有 6 组及默认批次的 Upload 页面仍存活。转储可追到 TimerQueue、Task.Delay、UploadMockTransport、
  UploadScheduler、Upload 和页面。[控件契约](../../../src/AtomUI.Desktop.Controls/Upload/Upload.cs#L839)允许进行中的传输在离树后结束。
  7 次定向复测都检测到实际进度，完成后可回收。重放其中 6 组完整路线共 486 次导航，另复测默认路线 81 次，
  等待活动传输结束后未复现残留，其中一次等待约 19.3 秒。独立测试另有受控传输用例，统计互不混用。

- 溢出菜单打开时，改选只刷新快照，需让触发按钮获得焦点再按 Escape。移除选项时菜单自动关闭。
  Upload 图片缩略图需要成功传输和预览 URI，测试生成本地 PNG 并在 finally 中删除，分别核对流归还与图片解码。
  DataGrid 编辑需要绑定及可编辑列，改用自动生成的列、可写描述符并显式关闭列只读，先取消再提交并检查对象上的值。
  早期缺失前置条件的用例未计入覆盖，三组代表主题各 19 条复测通过。

## 尚未覆盖和验证边界

- 以[逐控件明细](2026-12-19-resource-lifecycle-controls.md)为准。未命中的内部类型逐项列出。算法枚举不包括开放泛型、抽象类和全部非 Control 对象。
  非可视对象只在所列场景中跟踪。模板状态、业务数据和每个 API 的全部组合尚未穷举。
- 使用真实桌面窗口与 Avalonia 路由事件，没有注入 OS 级硬件输入。系统文件选择器、跨进程拖放、真实网络故障、
  平台特定标题栏、其他系统、AOT 及独立 GPU 资源计数仍需相应环境。缺少统一的空载原生噪声校准和逐分配栈证据。
- 此轮常规矩阵每个组合执行一次。未完成设计中每条路径十次预热、二十次重复、全部高频路径长时间运行、
  全部主题切回初态、所有平台的压力和双模式 Gallery 复测。当前结果不能作为完整发布放行结论。

## 工程核查

基线测试保留在专项工程中。校准、SliderThumb 参与路径和 TopNav 独立复测通过。登记及结果脚本以反例验证漏项、重复、
校准失效、部件缺测、只有宿主而没有目标对象等情况。执行了专项准入审计、注释检查和按改动路径限定的工程验证。
本次没有修改产品或 Gallery 源码。转储、原始采样、临时诊断版本和临时测试数据均在工作区外或可删除的构建目录中处理。
