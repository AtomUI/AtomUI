# AtomUI 资源生命周期修复与回归

2026-12-19 · macOS arm64 · .NET 10.0.14 · Avalonia 12.2.2 · 基于 `release/6.0` 的 `6357935f2ed7` 工作区

本轮复现并处理[首轮实测](2026-12-19-resource-lifecycle-report.md)的四类问题。原始失败保留在[逐控件记录](2026-12-19-resource-lifecycle-controls.md)。
用[独立桌面程序](../../../tests/AtomUI.ResourceLifecycle.Tests/README.md)运行 Release 构建。真实 `atom:Window` 挂载和渲染，未引入 Gallery 页面或无头替代。
所有计数按路径和负载分列。一次通过只证明该路径在本次条件下达到了退出要求。

## 结果摘要

针对本轮改动，在 Ant Design、PrimeNG 和 Shadcn 共 48 个主题组合中，按主题、类型、路径和轮次核对并去重，41,088 项通过。
核对了真实 NSWindow 标识、主题提交、校准、四轮回收记录、参与对象、错误、漏测与重复执行。各批使用相同的桌面控件程序集，
模块版本标识为 `42f1b11c-1694-41fc-8cad-f06bfbb1320c`。

| 目标 | 每组路径数 | 完成 / 应测 | 退出条件 |
| --- | ---: | ---: | --- |
| DataGrid | 5 | 240 / 240 | 单次和重复删除，表格保活 |
| BackTopFloatButton | 4 | 192 / 192 | 换绑、同轮移除、连续复用、整树与单按钮重挂 |
| Dialog | 3 | 144 / 144 | 打开和关闭期间移除，以及单独移除定位目标 |
| 图标 | 844 | 40,512 / 40,512 | 两代实例、两种动画、换窗关闭 |

表内只计 `teardown` 的操作列单次移除，未混入其余三个场景。以下补测、复测、对照、开发期诊断不重复累加。

- 默认主题中，Dialog 的浮层和原生窗口反复开关及三种强制退出共五条，各跑两轮。BackTop 四条各跑两轮，重新挂载后分别断言滚到顶部隐藏、滚到底部显示。全部通过。
- AntDesign.Light.Normal、PrimeNG.Aura.Dark.Compact、Shadcn.Mira.Dark.Normal 各跑 Spin、Splash、MarqueeLabel 和 TabControl 共六条路径，合计 18 项通过。另测启动窗口正常打开、关闭及下述两种失败恢复场景。
- **纯 Avalonia 同轮移除对照仍复现。** 默认主题跑两轮，滚动内容替换和跨帧移除均通过。纯 Avalonia ScrollViewer 与 Border 同轮移除两次都保留最后一个 Border，四轮计数均为 1。保留失败断言，`owners --select ScrollViewer --repeat 2` 返回 1。复用框架控件的其他组合仍可能受影响，未修改外部 Avalonia 包。
- 这是修复专项。当前独立程序登记 193 条专属场景，首轮记录的内部部件与分支覆盖缺口仍需另行验证。

## DataGrid 删列后旧列和单元格仍然存活

修复前，操作列、详情展开列和行排序列在默认主题各删除 20 代。每类有 20 个旧列及 100 个已实现的内容控件存活。
普通文本列对照为 0。取消对表格的保活后，上述残留消失。此前的根路径显示表格的属性通知仍通过
`IndexerBindingExpression` 引用已移除的内容，继而保留单元格和旧列。

整行永久退出原本就调用列的 `ReleaseElement`，单独删列只断开单元格与行的关系。
现在[单元格集合](../../../src/AtomUI.Desktop.Controls.DataGrid/Cell/DataGridCellCollection.cs)移除元素时，在清除所属行前调用
[单元格](../../../src/AtomUI.Desktop.Controls.DataGrid/Cell/DataGridCell.cs)的 `ReleaseColumnElement`。永久丢弃行共用此入口。
列自己的清理逻辑继续负责撤销绑定，行虚拟化回收和重新显示的行为保留。

| 48 个主题组合的同表重复删列 | 受测旧列 | 受测内容控件 | 修复前存活的列 / 内容 | 修复后存活的列 / 内容 |
| --- | ---: | ---: | ---: | ---: |
| 操作列 | 960 | 5,880 | 960 / 5,880 | 0 / 0 |
| 详情展开列 | 960 | 5,880 | 960 / 5,880 | 0 / 0 |
| 行排序列 | 960 | 5,880 | 960 / 5,880 | 0 / 0 |
| 普通文本列 | 960 | 5,880 | 0 / 0 | 0 / 0 |

`columns` 四条路径共 192 项。单次删除操作列另覆盖 48 个旧列和 294 个操作按钮，和其他拆卸场景组成的 `teardown` 组也完成 192 项。
均在表格保活的第一次检查中通过。默认主题下另跑 DataGrid 专项 13 条，包含分组、编辑提交与取消、筛选及移除。

## 返回顶部按钮与滚动目标同轮离树

故障需要保活滚动目标，并在同一个调度周期先移除按钮再移除父容器。事件解绑后，旧合成父节点仍有机会通过兄弟视觉对象保留按钮。
纯 Avalonia 的 `ScrollViewer` 与 `Border` 对照也能复现。父容器再多渲染两帧后便可回收，首轮复用 1,000 次只剩最后一个，未见按次数累积。

[AbstractBackTopFloatButton](../../../src/AtomUI.Controls/FloatButton/AbstractBackTopFloatButton.cs)在单独移除时，
趁旧父节点和按钮仍有对应的合成对象，从旧容器的子集合解除该按钮。整个子树一起离树时保留父子关系，原有的解除滚动订阅及取消动画仍然执行。
原换绑、同轮移除、复用 20 次三条路径跨 48 组共 144 项，追踪的 1,056 个按钮全部回收。

默认主题另外用同一目标连续挂载并移除 1,000 个按钮。将临时测试副本的循环次数从 20 改为 1,000，
只延长该整条压力用例的看门狗到三分钟，单帧等待及四轮回收规则不变。实际观察 1,000 个按钮，四轮存活依次为 0、0、0、0。
随后移除临时构建注入并重新构建，标准用例再次记录 20 个按钮。

启用 `MallocStackLogging`，分别在空宿主校准完成与千次复用完成、窗口和消息循环仍存活时运行 macOS `leaks`。
两次均返回 1，各报告两块共 480 字节，分别为 320 和 160 字节，均来自 `libcoreclr` 的 `GetTLSIndexForThreadStatic`。
两次未观察到分配增量。工具提示对受限进程只能显示或保存只读内存内容，这两次快照不能证明全部原生分配都已释放。

## Dialog 打开和关闭期间离树

修复前 48 组在打开时移除 Dialog 后均无法完成布局。正文按钮等文本失去资源作用域，字重降到 0，此时弹层仍在布局。
[OverlayDialogPresenter](../../../src/AtomUI.Desktop.Controls/Dialog/OverlayHost/OverlayDialogPresenter.cs)跟踪实际提供资源的 Dialog 或定位目标。
资源提供者离树时同步移除弹层并注销订阅，异步会话继续执行关闭流程。没有为字体赋予硬编码默认值。
回归同时要求正文已经上屏、移除当下不再属于窗口，且每次会话只通知一次关闭。
上述两条离树路径在 48 个主题组合共 96 项全部完成，2,400 条弱引用观测在第四轮均已回收。
独立调用 `OpenAsync` 时仅挂载定位目标，令其离树后继续保活该目标。48 组均同步移除弹层，返回 `PlacementTargetDetached`，关闭一次且旧会话的受测对象均已回收。

## 高并发图标动画

原负载为每批最多 160 个图标，先播放 Spin，再换为新实例播放 Pulse 并关闭窗口。默认主题修复前再次出现 15 秒帧超时，进程退出码为 134。
临时首次异常探针先记录到渲染线程在 `ServerCompositorAnimations.AddToClock` 调用 `HashSet.AddIfNotPresent` 时抛出越界异常，
随后才出现处理时钟时的空引用。先查本地 Avalonia 参考源码，再用本次加载的 `Avalonia.Base.dll` 核对 12.2.2 的实现。
该版本的 `StopAnimation` 会在调用线程直接操作服务端动画，而渲染线程同时可能正在添加动画。

[合成动画复位](../../../src/AtomUI.Core/Animations/CompositionAnimationReset.cs)通过合成批次提交最终属性值，使渲染线程处理旧动画的移除。
当客户端值已经等于目标值时，先在同一批次内标记属性变化，避免相等值被跳过。
[Icon](../../../src/AtomUI.Core/Controls/Icon/Icon.cs)启动时交给新动画替换旧动画，停止时复位旋转角度。
同一做法用于 Spin、Splash、TabSelectionIndicator，MarqueeLabel 共用原有的批次复位方式。
默认主题附带诊断探针的三次 844 个图标测试均完成，无上述首次异常。正式复测移除探针，保留每批 160 个和原帧超时。
48 组各 844 项，共 40,512 项完成全部四轮检查，残留 0。每组五批 160 个和一批 44 个，每批均记录首代与替换实例，共核对 576 条批次阶段记录。

### Splash 启动失败恢复

在独立进程的主窗口工厂内将启动窗口及合成节点透明度置为 0，关闭命中与置顶，分别保持显示和先隐藏，再令工厂返回指定异常。
两次均确认已进入工厂且存在真实 NSWindow。错误界面再次可见，显示注入的错误信息，窗口与合成节点透明度均恢复为 1，命中和置顶恢复。
关闭错误窗口后均收到原始异常。最初独立编译的探针因缺少工程主题注册提前退出，排除这些运行后使用工程生成器构建测试入口。
临时入口和外部副本已移除。

## 复测方式

在仓库根目录运行以下命令。脚本按程序实际登记的主题和控件清单核对完成情况。测试过程可直接运行同一 Release 可执行程序，
用 `lifecycle.py` 的 `audit` 逐次核验原始事件。每次运行先校准可回收、刻意保活、解除保活三种状态，预期存活数依次为 0、1、0。
对照组独立记账，不计入产品通过数。

```bash
python3 scripts/verification/lifecycle.py owners --variant '*' --select columns
python3 scripts/verification/lifecycle.py owners --variant '*' --select teardown
python3 scripts/verification/lifecycle.py owners --variant '*' --select BackTopFloatButton
python3 scripts/verification/lifecycle.py owners --variant '*' --select isolated
python3 scripts/verification/lifecycle.py owners --variant '*' --select placement-target-detach
python3 scripts/verification/lifecycle.py windows --variant '*' --select icons
python3 scripts/verification/lifecycle.py owners --select ScrollViewer --repeat 2
```

## 工程核查

删除临时诊断入口后重新构建 Release 专项程序，0 警告、0 错误，再次确认正常启动窗口打开一次、关闭一次并回收。
保留独立测试源码和本记录，未入库截图、堆转储、原始事件、采样或临时应用。
以 `--scope iterate` 指定资源生命周期工程和本轮变更的产品文件，6 个项目共 603 项通过。
另外运行证据检查脚本的 11 项单元测试，全部通过。涉及的源码注释检查与 `git diff --check` 通过。
模块测试中的 Gallery 测试项目只计入工程核查。以上生命周期结论全部来自独立桌面进程。
