# AtomUI OSS 原生窗口资源生命周期测试及复测

2026-12-19 · release/6.0 · 基于 `ba46d86482c4d48f5b96837b5c19dd2e43b49229` 的工作区

[逐控件路径与主题明细](2026-12-19-oss-resource-lifecycle-matrix.md) · [Demo 和重放入口](../../../tests/AtomUI.ResourceLifecycle.Tests/README.md) · [测试规范](../../engineering/development/resource-lifecycle-testing.md)

> 本文保留同步前的全部原始统计。远端更新后，八种内部类型的直接实例、Avalonia 持有链、模板修复与 DataGrid 对照见[同步后专项复测](2026-12-19-oss-resource-lifecycle-followup.md)。

## 同步前的结论与适用范围

- 用独立原生桌面 Demo 覆盖 242 种公开非图标控件和 844 种生成图标。过去只作为其他场景参与者的控件也能符合清单检查，本次改为要求独立目标或启动路径。每个图标验证实际类型、挂载、动画、替换、关闭及主题往返。
- 修复了 TreeView 结束拖动后窗口继续持有预览、可复用内容反向持有旧宿主、嵌套模板父级和已移除标签页内容未解除等问题。修复前的失败及持有条件见下文。
- 主批产品回收检查 228,433 项，第四轮预期释放对象全部归零。行为与释放断言同时通过 228,430 项。另有 3 项行为断言失败，详见下文。
- 同期检查有四条纯框架路径在 48 个组合下均有残留。它们在运行器中仍然报错，不能把整个 `all` 的退出码记为成功。另有八种内部类型没有直接实例证据。原生工具提示固定大小的运行时分配，未确认由控件造成。
- 范围限于本次清单内可达的资源获取、替换、转交、退出及反向使用路径。未推断任意业务模板、外部派生类、无限输入组合、其他操作系统、AOT 或所有原生资源均无泄漏。

## 环境、判据与版本

macOS 27.2.1（26B131）arm64，.NET 10.0.14，Avalonia 12.2.2，Release 桌面运行时。独立工程引用工作区产品，不依赖 Gallery 或无头平台。常驻监测窗口保留进程，第二个 [atom:Window](../../../tests/AtomUI.ResourceLifecycle.Tests/DemoWindow.axaml) 实际显示，核验 NSWindow 句柄及挂载状态。SplashWindow 使用启动入口，弹窗和 ReactiveWindow 通过各自宿主创建。拖动为渲染后按标题坐标派发路由指针及捕获事件，未模拟硬件驱动。

- 每个进程先校准。未持有对象四轮均为 0，静态持有对象四轮均为 1，解除后四轮均为 0。保活外部数据源、命令、内容或原窗口，离开操作栈后推进帧，在后台执行收集、等待终结、再收集，共四轮。行为错误、未命中、残留分别保留。解除外部持有后再测只用于归因。
- 普通控件同窗每批 12，生成图标每批 160，专属操作每批最多 6 条，批末留 600 ms，再进行逐帧回收。常规 UI 等待上限 15 秒，单个专属操作上限 18 秒。独立退出路径另启进程。自然压力在校准后不主动收集。观察点可能重复指向同一对象，除明确记录的独立代次外不当成唯一实例数。
- 核对程序集清单、专属目标及必达部件、场景 ID、主题起止、运行时、二进制、轮次、缺项、重复、未知项、四轮证据与结束记录。主题来自 12 个预设，AntDesign，PrimeNG 的 Aura、Lara、Nora，Shadcn 的 Vega、Nova、Maia、Lyra、Mira、Luma、Sera、Rhea。分别测试 Light、Dark 和 Normal、Compact 的组合。主题往返时改变设计语言、明暗和密度，检查指纹变化、同一窗口、实例已挂载及恢复到初始指纹。
- 下表按桌面产品模块的 MVID 区分执行阶段。修复前与修复中数据用于诊断和对照，未加进最终主批次。最终基础和压力驱动 MVID 为 `33cabe03-0ee7-4f7f-bd93-23a69ec6ca8a`，补充焦点前置条件后的专属驱动为 `c93d0e01-a335-47b4-8c5b-054e168c8acf`。两者产品文件和场景清单逐字节一致，当次 inventory 输出 SHA-256 为 `15ac26ee2cedd82b7ccc5b773f3dd48af3cc97975c8e98898f3e10e02a7130fb`。

| 产品阶段 | AtomUI.Desktop.Controls MVID | 证据范围 |
| --- | --- | --- |
| 原始 | `120cee4b-dee5-447f-a4d6-cfc8c404571b` | 原版全量基础、旧专属、拖动、内容持有两种顺序、52 个内容宿主 |
| 拖动修复 | `0ff61d6d-a03f-4498-b2ad-b040ad21c6ef` | 拖动复测、独立内容累积、长跑、原生分配、首轮 Gallery |
| 内容修复中 | `38ea2df6-669c-4ef2-b7cb-b7f53def98ec` | 徽标、最初一组内容宿主、命令、换主和控件复测 |
| 最终 | `9ae91cf9-6dff-42f3-aec7-b6baf1965dab` | 内容、嵌套模板、标签页、最终矩阵与 Gallery |

## 发现、原始证据与修复

### TreeView 拖动结束后预览仍由窗口持有

按住并移动树节点，出现实际预览后分别松开、丢失捕获或在拖动中移除树。断言开始和结束各一次。窗体继续使用时三条路径各 48 次，原版 144 次均失败，每次四轮记录均为 3。作为对照，先关闭所属窗口的 48 次均回收。连续交替丢失捕获与移除 20 代，四轮都留有 60 个观察目标，包含各 20 个 TreeView、DragPreviewAdorner 和 DragPreview。

堆根路径从 DemoWindow 的事件订阅，经 `AdornerHelper.AncestorPropertyChangesSubscription`、`AdornerLayer.AdornedElementInfo`、预览装饰器和预览内容到树节点标题与原树。仅从图层移除装饰器会错过 Avalonia 按所在图层解除订阅的时机。[FinishDrag](../../../src/AtomUI.Desktop.Controls/TreeView/TreeView.DragAndDrop.cs) 在装饰器还属于实际图层时先清空被装饰对象，再从图层移除。改后四条路径 192 次均通过。20 代场景在 48 个组合共 960 次拖动后，所有批次四轮存活均为 0。

### 外部保留旧内容时宿主未回收

保活实际显示过的内容，主动解除内容和宿主之间的逻辑、视觉关系，监测旧宿主。检查父节点、布局、是否真的显示过和重挂能否继续更新。最小对照组使用 RibbonBadge、CountBadge、DotBadge、GroupBox、CardGridItem、CarouselPage、Button、ScrollViewer 和 AdaptivePane。

| 仅统计 AtomUI 目标 | 修复前 | 修复后 |
| --- | --- | --- |
| 同一内容先后用在三代宿主，同轮清空并移除 | 432 / 432 失败，最后一代四轮均存活 | 432 / 432 通过 |
| 清空后等待两帧再移除 | 432 / 432 通过 | 432 / 432 通过 |
| 先移除宿主再清空 | 432 / 432 失败，每次留 1 个 | 432 / 432 通过 |
| 整树重挂后换内容 | 432 / 432 通过 | 432 / 432 通过 |
| RibbonBadge 保留 20 份不同内容 | 48 / 48 失败，每次四轮均留 20 个 | 48 / 48 通过 |
| 20 份内容重新挂入其他面板 | 48 / 48 通过 | 48 / 48 通过 |
| 52 个内容宿主，每个组合同时验证两种释放顺序 | 2,496 / 2,496 失败，四轮均有 4,992 个独立旧宿主 | 2,496 / 2,496 通过，四轮均为 0 |

同一内容重复使用只留最后一代。换成 20 份独立且继续保留的内容后，每一份都能留住原宿主，证实残留随保留内容数增长。解除保活后旧宿主全部回收。以上各组有重叠，不能相加作为受影响类型数。

- 堆根从用户继续持有的 Button 经模板 Panel、Border、缓存的 `CompositionBorderVisual` 和合成父链到 RibbonBadge。在渲染器同步前移除宿主，逻辑树已断开，旧合成父链仍可达。当时的临时实现 `ContentComposition` 在子内容被替换时捕获旧视觉对象，仅在真实脱离父节点后解除旧合成关系，整树临时离开保留复用。宿主先离开时借用已有的 [Border 兼容入口](../../../src/AtomUI.Core/Reflection/BorderReflectionExtensions.cs) 清理已离树且没有当前合成对象的 Border 缓存。框架升级时需重新确认该内部字段契约。
- [叠加徽标](../../../src/AtomUI.Controls/Badge/AbstractOverlayBadge.cs)和[缎带徽标](../../../src/AtomUI.Controls/Badge/AbstractRibbonBadge.cs)在移除直接子节点前登记清理。ContentControl 通过公共、桌面和 DataGrid 各自的包注册生命周期接入，限定所属产品程序集，注册交给包上下文释放。未给第三方 Avalonia 控件变更清理行为。
- 继续扩展到所有实际能显示 Control 内容的宿主时，ButtonSpinner、SplitButton 的转发模板还会让旧内容持有模板父级。堆中可见保留的 Border 直接指向 ButtonSpinner。仅解除与当前退出宿主相同的模板父级，保留调用方的其他模板关系。
- 已离树的 TabControl 停止监听选中项。原版替换内容后 48 / 48 次仍可观察到旧内容挂在呈现器上。[AbstractTabItem](../../../src/AtomUI.Controls/TabControl/AbstractTabItem.cs) 在父控件离树、选中容器及旧投影都匹配时同步更新。[AbstractTabControl](../../../src/AtomUI.Controls/TabControl/AbstractTabControl.cs) 在选中内容替换时登记旧内容的合成清理。标签换源、移动选择和呈现退出共 144 / 144 次专项复测通过。

上面四点描述同步前的实现。同步后沿用 Core 的应用级卸载处理，移除了临时清理类、包注册和各处调用。两个嵌套模板改为在主题中延后转发内容。标签页保留离树后同步选中内容的处理。

### 纯 Avalonia 复现与边界

纯框架对照在同一原生窗口内使用 Avalonia 的 Border、面板及子控件。用例挂在 ScrollViewer 和 RibbonBadge 名下以便筛选，实际监测目标是 Avalonia Border。四种留存路径各 48 次均失败，分别是 `removed-sibling-control`、`avalonia-keep-content-same-turn`、`avalonia-remove-owner-clear-content`、`avalonia-keep-distinct-content`。跨帧和重新挂载的四种对照各 48 次均通过。解除保活后所有对照存活数归零。保留原断言和非零退出码，未修改依赖源码。用户自行组合原生 Avalonia 容器仍可能遇到此行为。

## 初次失败和驱动校正

- 原版常规专属测量 9,168 项，90 项报错。除 48 项纯框架对照，还有 Carousel 38 项超时且缺少 152 项证据，Select 的标签切换 1 项、PopupConfirm 打开 2 项、LineEdit 显示密码 1 项未达预期。最后一项当次四轮有 19 个观察点存活。另起进程的 Dialog 96 项通过。
- 初筛有多个原生测试进程同时运行，焦点相关结果需要串行确认。另一次浮层初筛 624 项中确认框 8 项未打开，分页 2 项未生成。短期对象初筛 336 项中拖动有 84 项残留、18 项未触发，另有 1 项焦点未转移。按实际标题坐标重做拖动原版对照后，得到上文 144 项失败。密码、标签、确认框在原受影响主题中分别单独复测 20、10、10 次均通过。此类初筛失败不能只凭重跑推定唯一原因。
- 观察到 Carousel 前台活动源失活时自动播放计时器停止。默认路径等待应用真实激活，离树确认停止，重新挂载后验证继续播放。另加显式活动源，确认暂停、恢复和离树时订阅归零。未更改产品计时器。另一次早期驱动串行复测中，48 组轮播仍有 4 组超时。激活预检后，默认前台与受控活动源独立复验各 48 项通过。
- 初版宿主 1,440 项中 RibbonBadge 48 项确有残留，CompactSpaceFiller 48 项把故意保活的对象也作为回收对象跟踪。更正观察边界再测。另有试运行使用了不适合的 SliderTrack 单手柄数值、未进入 TabControl 的指示器动画、一次性文本动画在切源前就结束、将禁用默认波纹当成动作缺失等问题。分别改用真实状态、启用相应选项或按主题契约验证。保留命中断言，未命中的尝试不计为通过。
- 浮层串行复测 624 项中仍有 3 项在 250 ms 后检查时已看不到确认框，但实际加载事件曾捕获 PopupConfirmContainer，四轮无存活。补充等待宿主激活、开窗信号、关闭与窗口失活记录。在 Shadcn.Lyra.Dark.Normal、Shadcn.Sera.Light.Normal 和 Shadcn.Sera.Light.Compact 各 8 次均观察到打开、保持及关闭，24 项均通过。另测短期对象 192 项、标签、确认框、密码各 48 项均通过。
- 内容修复中使用 67 个 ContentControl 类型进行同轮移除探测。10 个通过，39 个仍有残留，18 个因样本未显示而无效。对其中的 CollapseItem、Expander 和 TabItem 补足真实父级或展开条件后纳入 52 个实际呈现内容的场景。其余 15 个未用该探测判定通过，只计各自可命中的独立场景。

## 同步前最终批次清单

扫描 Native、Localization、Core、Controls.Shared、Controls、Desktop.Controls、DataGrid、ColorPicker、Extras 及 Icons.AntDesign 十个运行程序集。以 1,339 个非抽象 Control 类型定义作为控件分母，包含开放泛型定义，检查闭合的 `ReactiveWindow<ActivationProbe>` 实例。非 Control 的服务、列、模板、图片流、外部命令等作为具体用例的资源方验证，不计进类型数。

| 类型 | 清单 | 观察方式 |
| --- | ---: | --- |
| 公开非图标 | 242 | 236 种独立控件。另有 Window、Popup、Watermark、NavFlyoutPresenter、ReactiveWindow 和 SplashWindow。241 种有专属操作，启动页单列 |
| 公开生成图标 | 844 | 每个类型单独建实例并按完整类名核对 |
| 内部 | 253 | 244 种弱引用观察，1 种池租用，8 种没有直接实例证据 |

| 阶段 | 通过 / 实测 | 判据 |
| --- | ---: | --- |
| 启动 | 1 / 1 | 打开关闭各一次，验证打开时原生句柄及关闭后的回收 |
| 基础 | 103,680 / 103,680 | 1,080 种，构造后放弃及挂载、隐藏、换上下文、重挂、移除 |
| 两代实例、关窗 | 51,840 / 51,840 | 非图标 11,328，图标 40,512，原窗口句柄释放 |
| 切换后返回原主题 | 51,840 / 51,840 | 检查同实例中间状态和恢复状态 |
| 产品专属 | 21,069 / 21,072 | 439 条 × 48。含 20 个以内部类型作为直接目标的场景 |
| 纯框架对照 | 192 / 384 | 8 条 × 48。失败条件详见上文 |
| 自然压力 | 103,680 / 103,680 | 仅记操作成功，校准后不主动 GC |

以上产品回收主批共 228,433 个执行项，未叠加自然压力、纯框架对照、Gallery 或重复诊断。仅核对清单中登记的路径，未穷举输入排列。计数按执行项计算，一个项可以检查多个对象。

### 需区分的主批失败与补测

主批产品专属场景共有 3 条未通过行为断言，原始失败保留在明细中。

1. `PrimeNG.Aura.Dark.Compact` 的 Carousel 在重新挂载后应用活动源变为非活动，计时器按契约停止，原驱动仍将后台时间计入超时，出现超时。补测改为只累计前台等待时间，三秒上限不重置，重新激活另设三秒超时，并保留整条场景的十八秒上限。自动播放和恢复都必须真的翻页。默认前台 48 / 48，显式活动源 48 / 48 通过。补测默认路径全程活动，未再次触发系统失焦。
2. `PrimeNG.Lara.Light.Compact` 的 DataGrid 编辑写回值与预期不符。最初没有记录实际退出事件，无法仅凭这条记录判定原因。[HandleLostFocus](../../../src/AtomUI.Desktop.Controls.DataGrid/DataGrid.Keyboard.cs) 在焦点离开表格时会提交文本单元格。后续增加窗口激活前置条件，分别测主动取消、主动提交、焦点转移，要求操作前没有提前退出、退出事件恰好一次、动作类型和值正确，旧编辑器可回收。原主题连续 5 次以及全部 48 个组合均通过。未改动写回行为。
3. `Shadcn.Sera.Light.Compact` 的 PopupConfirm 在主动关闭前已关闭，记录到宿主窗口失活。四轮存活均为 0。该控件的自动关闭行为受窗口失活影响。在原主题保持前台重放 8 次，均验证实际打开、保持、主动关闭和回收。

复测使用相同产品、相同路径清单。轮播补测驱动 MVID 为 `6f224457-c578-4b2c-9dd4-33bb2543c6bd`，DataGrid 与确认框补测为 `5ea5a951-4e39-4281-86d5-c993112a4006`。未把复测结果覆盖到主批次，也未把初次未解释的写回异常定性为已修复的产品问题。

### 内部观察边界

- AntDesign 的 WaveOutline 为池对象。四个组合每组触发两轮各 12 个租用，第二轮重复使用 8 个。96 个租用观察点均完成离树。其余 44 个组合的默认按钮不启用该效果，另外执行显式 Ripple。没有将可复用池的存活等同于泄漏。
- IndicatorScrollViewer 和 MotionBitmapGhostControl 在测试端直接构造，验证滚动和外部位图复用，未当成产品工厂实例化。
- LayeredScrollContentPresenter 和 ImagePreviewBaseToolbar 在现有模板中通过 ScrollViewportPresenter、TabScrollContentPresenter 及 ImagePreviewToolbar、ImagePreviewFloatToolbar 触发。基类本身缺少精确类型实例。
- [ImagePreviewSession](../../../src/AtomUI.Desktop.Controls/ImagePreviewer/ImagePreviewSession.cs) 在支持原生窗口时创建独立对话框，未触发 ImagePreviewerOverlayHost。[Window](../../../src/AtomUI.Desktop.Controls/Window/Window.cs) 在 macOS 关闭客户端装饰。WindowsCaptionButton、WindowContentBackdrop、WindowResizer、WindowTitleBarShadowBackground、WindowVisualLayerClip 需在相应装饰和平台分支实测，不计为通过。

## 压力与原生采样

先在拖动修复版本运行相互独立的压力批次。表中内存为 MiB，分别从首轮末至末轮末。FD 为 lsof 采样中编号文件描述符的末值。使用这些进程级指标观察趋势，不据此替代逐对象回收或资源归还断言。

| 场景 | 操作数 | 托管堆 | RSS | 线程 | Gen2 累计 | FD |
| --- | ---: | --- | --- | --- | --- | ---: |
| AntDesign.Light.Normal 控件 20 轮 | 9,440 | 82.4 → 93.8 | 342.8 → 418.6 | 29 → 23 | 20 → 88 | 215 |
| PrimeNG.Aura.Dark.Compact 控件 20 轮 | 9,440 | 97.1 → 103.5 | 348.0 → 419.2 | 26 → 23 | 20 → 91 | 215 |
| Shadcn.Mira.Dark.Normal 控件 20 轮 | 9,440 | 71.7 → 81.1 | 344.8 → 399.1 | 29 → 23 | 20 → 91 | 215 |
| AntDesign.Light.Normal 图标 20 轮 | 33,760 | 40.3 → 29.9 | 247.6 → 267.4 | 28 → 24 | 16 → 36 | 189 |
| AntDesign.Light.Normal 控件自然 120 轮 | 56,640 | 84.9 → 93.3 | 341.8 → 425.0 | 24 → 22 | 20 → 458 | 217 |
| AntDesign.Light.Normal 控件主动回收 30 轮 | 14,160 | 34.0 → 33.8 | 309.1 → 366.1 | 24 → 23 | 177 → 4,846 | 215 |
| 最终版 AntDesign.Light.Normal 控件自然 30 轮 | 14,160 | 84.7 → 83.6 | 341.6 → 400.8 | 24 → 23 | 20 → 128 | 215 |
| 最终版 AntDesign.Light.Normal 控件主动回收 30 轮 | 14,160 | 34.1 → 33.9 | 309.0 → 366.2 | 24 → 22 | 177 → 4,846 | 215 |

120 轮自然压力的 RSS 在第 80 轮末为 439.0 MiB，最后回落至 425.0 MiB。主动回收时第 10、20、30 轮末托管堆均约 33.8 MiB，所有预期死亡的观察对象在第四轮都已回收。RSS 仍高于起点，这些结果不足以证明所有长期原生内存都会回落。

使用 `MallocStackLogging=1` 及 Apple `leaks` 对拖动修复版本的九个单独进程采样。工具均返回 1，受系统限制只能读取允许的内容。两次仅校准、图标窗口 1 轮与 5 轮、拖动 5 组各 20 代均报告 2 块共 480 字节。全类型基础 1 轮和 5 轮、普通控件关窗 1 轮和 5 轮均报告 3 块共 1,120 字节。22 条分配栈都经过 CoreCLR 的 `GetTLSIndexForThreadStatic`。相对校准多出的 640 字节未随五倍轮数增长。将其列为运行时分配待核实，不能认定为 AtomUI 控件泄漏，也不能宣称原生工具零报告。

## Gallery 集成

使用独立 Release 桌面程序，通过仓库启动脚本确认可执行路径、进程、NSWindow 和产品 MVID。仅在临时构建中注入导航及离开后的弱引用采集。未引用 Gallery 作为控件 Demo。对 81 个实际路由按 48 个组合执行两种导航，Overview 作为返回点单列。默认按固定次序每页返回，另一组关闭延迟加载，按起始种子 13 至 60 逐组合打乱，连续切换至多 10 页再返回。每次核对已加载页面和非占位展示块，分批四轮回收，记录旧页、已载入部件、展示块及表格列。页面命中不能替代专属交互。

首轮拖动修复版访问 7,776 次，旧页及部件存活均为 0。最终构建另跑下表，两轮分别核对主题、路由、开始及结束记录。统计访问与弱引用，不含截图。

| 最终构建 | 访问 | 实际加载展示块 / 实有 | 部件观察点 | 旧页存活 | 部件存活 |
| --- | ---: | ---: | ---: | ---: | ---: |
| 默认加载 | 3,888 | 39,744 / 39,744 | 1,831,796 | 0 | 0 |
| 全量加载、连续导航 | 3,888 | 39,744 / 39,744 | 2,971,332 | 0 | 0 |

## 复现与验收

在图形桌面前台、仓库根目录串行运行。同步前的常规完整执行包含纯框架失败。下面的局部命令可重放主要问题，定位失败时按[专项说明](../../../tests/AtomUI.ResourceLifecycle.Tests/README.md)查看实际 subject、阶段和四轮证据。

```bash
python3 scripts/verification/lifecycle.py inventory
python3 scripts/verification/lifecycle.py all --variant '*' --timeout 8400
python3 scripts/verification/lifecycle.py owners --select tree-drag --variant '*'
python3 scripts/verification/lifecycle.py owners --select drag-stress --variant '*'
python3 scripts/verification/lifecycle.py owners --select presented --variant '*'
python3 scripts/verification/lifecycle.py owners --select boundaries --variant '*'
python3 scripts/verification/lifecycle.py owners --select owner-first --variant '*'
python3 scripts/verification/lifecycle.py owners --select retained-content --variant '*'
python3 scripts/verification/lifecycle.py owners --select ReactiveWindow --variant '*'
python3 scripts/verification/lifecycle.py stress --select widgets --repeat 120
python3 scripts/verification/lifecycle.py controls --select widgets --repeat 30
```

- 资源工程 Release net10.0 构建通过，DataGrid 依赖链另做 net8.0 Release 构建。专项脚本 14 个检查通过。按改动文件指定路径执行 `test.py run --scope iterate`，验证工具自测及 6 个项目合计 540 项 .NET 测试通过。命令返回 2，状态为 `pending`，唯一待外部核实的专项为 `native-aot`。本地专项证据另列，未修改验证回执。
- 按 [Gallery 发布流程](../../engineering/workflows/gallery-aot-release-workflow.md) 将未插桩的 Gallery 发布至仓库外目录。osx-arm64 NativeAOT 产物检查通过，经二进制路径和进程号核对，连续 12 次观测到 1300 × 900 的可见主窗口，程序正常退出。ReactiveUI 及 ReactiveUI.Avalonia 各有 IL2104 和 IL3053 汇总警告。NativeAOT 证据仅涵盖发布及实际启动，逐控件与逐页矩阵在常规 Release 中运行。
- 保留在 `tests/AtomUI.ResourceLifecycle.Tests` 的是常驻专项 Demo 和驱动。移除本轮诊断插桩，重新构建常规 Gallery。诊断数据、原始日志、转储和发布产物均在仓库外临时目录采集并按规范清理。无截图、视频或二进制证据入库。
