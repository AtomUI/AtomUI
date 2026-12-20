# AtomUI OSS 同步后资源生命周期专项复测

2026-12-19 · macOS 27.2.1 arm64 · .NET 10.0.14 · Avalonia 12.2.2 · Release

[同步前全库报告](2026-12-19-oss-resource-lifecycle-review.md) · [逐控件记录](2026-12-19-oss-resource-lifecycle-matrix.md) · [独立 Demo](../../../tests/AtomUI.ResourceLifecycle.Tests/README.md)

**同步后的 macOS 专项共 5,616 项，全部通过。** 原有八种内部类型已直接验证，框架对照在 AtomUI 应用中没有残留。DataGrid 复现了取消前失焦导致提前提交的情况，已分开验证提交与取消。

## 版本与范围

在保留本地改动的前提下，将 `release/6.0` 从 `ba46d8648` 快进至 `10a0771ae`，合入 Popup 定位、DWM 计时器与 Border 卸载处理。复核合并后的窗口场景仍包含远端标题栏检查。以下测量使用同步后的工作区，未在 Windows 或 Linux 上运行。

同步前确实发现了资源滞留，包括窗口拖动预览、保活内容反向持有旧宿主和标签页旧投影。修复后的全库主批中，228,433 项产品回收检查的第四轮存活数均为零。其中 3 项另有行为断言失败。框架对照另计，当时有 192 / 384 项未通过。本次只重跑遗留问题、改动及相邻路径，不覆盖原来的数量、失败和原生采样记录。

[独立窗口](../../../tests/AtomUI.ResourceLifecycle.Tests/DemoWindow.axaml) 在常驻进程内串行显示。每个测试进程先核对 NSWindow 句柄和静态持有校准，再逐条核验实际对象、行为、保活条件和四轮回收。解除保活后的复测只用于定位。按主题、类型、路径和轮次核对清单与进程结束记录。

## 八个内部类型的直接实例

[DirectPartCases](../../../tests/AtomUI.ResourceLifecycle.Tests/DirectPartCases.cs) 在测试端反射构造确切类型。每个场景核对目标完整类型、挂载、行为及回收，48 个组合下每次都观察到一个对应实例。384 项的四轮存活数均为零。

| 内部类型 | 实际操作 | 通过 / 实测 |
| --- | --- | ---: |
| LayeredScrollContentPresenter | 创建装饰层，滚动并检查跟随偏移，替换长内容，保活旧内容并确认层复用 | 48 / 48 |
| ImagePreviewBaseToolbar | 切换图片数量并更换模板，旧按钮失效，新按钮触发一次请求 | 48 / 48 |
| ImagePreviewerOverlayHost | 借用已打开的图片会话，取消一次关闭，重套模板，旧关闭按钮失效，新按钮关闭一次 | 48 / 48 |
| WindowResizer | 绑定真实窗口，核验八个方向及厚度，替换模板，解除窗口引用 | 48 / 48 |
| WindowsCaptionButton | 切换最大化与正常状态，离树重挂后点击一次 | 48 / 48 |
| WindowContentBackdrop | 依次借用圆角和直角边框，停用后检查引用已清空 | 48 / 48 |
| WindowVisualLayerClip | 调整阴影厚度，检查裁剪收缩、替换和清空 | 48 / 48 |
| WindowTitleBarShadowBackground | 设置标题栏绘制参数，验证两代裁剪及空区域清理 | 48 / 48 |

前后两批覆盖同一份 1,339 种类型清单。1,086 种公开类型包括 242 种非图标控件和 844 种图标。253 种内部类型中，原有 244 种弱引用记录，本次补 8 种，合计 252 种。WaveOutline 单独核验池租用与归还。macOS 默认选择独立图片窗口并关闭客户端装饰。直接构造、使用绘制参数或触发路由事件不能证明其他平台的装饰选择、原生窗口命令和硬件输入。

## DataGrid 的退出顺序

在 `PrimeNG.Lara.Light.Compact` 下给旧操作增加退出事件记录，比较取消前是否把焦点移到表格外。保持焦点时 5 / 5 正常取消。移出焦点时 5 / 5 重现原写回断言失败，均在调用取消前已经收到 Commit，值从 Original 变为 Changed，随后 CancelEdit 返回 true，值保持 Changed。

[HandleLostFocus](../../../src/AtomUI.Desktop.Controls.DataGrid/DataGrid.Keyboard.cs) 在焦点离开表格时提交正在编辑的普通文本行。[EndCellEdit 与 EndRowEdit](../../../src/AtomUI.Desktop.Controls.DataGrid/DataGrid.Editing.cs) 在没有活动编辑时可直接返回成功。旧测试在改值和取消之间等待一帧，只检查返回值和最终值，无法区分取消期间写入和取消之前已提交。原始单次记录缺少焦点和退出事件，因此能确认这一复现机制，无法追溯当时唯一的触发因素。

保留产品的失焦提交语义。[编辑场景](../../../tests/AtomUI.ResourceLifecycle.Tests/ChangeCases.cs) 在同一张表上依次执行下表操作。每个动作开始前均确认窗口已激活、编辑尚未结束。48 个组合均匹配每一项，192 次退出事件正确，所有旧编辑器可回收。

| 操作 | 本次退出 | 写入次数 | 结束值 |
| --- | --- | ---: | --- |
| 改成 Changed 后立即取消 | Cancel | 0 | Original |
| 改成 Changed 后主动提交 | Commit | 1 | Changed |
| 改成 Next，跨帧移出焦点，随后调用取消 | Commit | 1 | Next |
| 重新进入编辑，改成 Changed，跨帧再取消 | Cancel | 0 | Next |

## 旧内容与宿主

沿用同步得到的 [Core 卸载处理](../../../src/AtomUI.Core/Reflection/BorderReflectionExtensions.cs)。处理器只在已接入 AtomUI 的应用中，清理由视觉树卸载、当前合成节点也已消失的 Border 缓存。移除同步前的临时清理类、三个包的额外注册及各处调用。保留 [TabItem 退出投影同步](../../../src/AtomUI.Controls/TabControl/AbstractTabItem.cs) 和 [TreeView 拖动装饰器解绑](../../../src/AtomUI.Desktop.Controls/TreeView/TreeView.DragAndDrop.cs)。

只用上述卸载处理验证 52 种内容宿主时，AntDesign.Light.Normal 有 50 种通过。ButtonSpinner 和 SplitButton 各有两个旧宿主四轮均存活，放开内容后才回收。两者在创建模板时把调用方的控件转发给嵌套控件，模板父级遍历将它们纳入了模板。分别在 [ButtonSpinner](../../../src/AtomUI.Desktop.Controls/ButtonSpinner/Themes/ButtonSpinnerTheme.axaml) 和 [SplitButton](../../../src/AtomUI.Desktop.Controls/Buttons/Themes/SplitButtonTheme.axaml) 的 ControlTheme 中，改由对应部件的 Style 设置相同的 TemplateBinding。这样能在模板父级分配后转发内容，无需干预调用方原有的模板关系。相同主题复测 52 / 52 通过，扩展至 48 个组合共 2,496 / 2,496 通过。

[转发内容重挂场景](../../../tests/AtomUI.ResourceLifecycle.Tests/PresentedContentCases.cs) 还检查调用方子树的 TemplatedParent、离树时更换数据模板、重挂后生成新内容和旧内容的独立复用。用相同驱动换回旧模板，两个场景都命中模板父级错误，各留 1 个旧宿主，四轮均存活。释放外部内容后归零。修正模板后 96 / 96 项通过。

## Avalonia Border 持有链

[兄弟节点用例](../../../tests/AtomUI.ResourceLifecycle.Tests/WorkflowCases.cs) 保活纯 Avalonia ScrollViewer，跟踪原本与它共享父面板的 Border。[内容用例](../../../tests/AtomUI.ResourceLifecycle.Tests/BoundaryCases.cs) 另用 Avalonia Border 作为宿主和内容。继续保活子内容时检查旧宿主。两组均以实际的框架对象作为弱引用目标，同样执行失败断言。

| 保活窗口中的纯 Avalonia 路径 | 同步前通过 | 同步后通过 |
| --- | ---: | ---: |
| 同轮移除兄弟节点与面板 | 0 / 48 | 48 / 48 |
| 移除兄弟节点后等待两帧 | 48 / 48 | 48 / 48 |
| 复用同一内容，同轮清空并移除 | 0 / 48 | 48 / 48 |
| 清空内容后等待两帧 | 48 / 48 | 48 / 48 |
| 先移除宿主再清空内容 | 0 / 48 | 48 / 48 |
| 重挂整树再替换 | 48 / 48 | 48 / 48 |
| 保留 20 份独立内容 | 0 / 48 | 48 / 48 |
| 20 份内容重挂到新面板 | 48 / 48 | 48 / 48 |
| 合计 | 192 / 384 | 384 / 384 |

### 排除应用侧处理的源码对照

在仓库外导出 Avalonia `12.2.2` 对应的 `544998eebf83ef4682b3201b40118a5554f9a69d`。逐个核对 Avalonia.Controls 下全部 544 个 C# 文件。使用临时 net10.0 工程，引用相同版本包内的 Avalonia.Base 和 Avalonia.Remote.Protocol，以同样配置编译原始源码与单文件改动版。后者只在 [Border.cs 的对照片段](2026-12-20-windows11-scrollviewer-composition-retention.md#上游修复实验) 去掉对合成节点的额外缓存，圆角变化时使用当前节点。对照的 AtomUI.Core 使用 `617735477` 的启动和 Border 实现，排除应用级卸载处理。独立目录中只替换对照程序集，不改工作区依赖、NuGet 缓存或参考仓库。

在 AntDesign.Light.Normal 下，以上四条曾经滞留的路径和一条重挂对照各重复三次。官方 NuGet 包和原始源码版分别在四条路径上 12 / 12 复现。前三条每次四轮均余 1 个目标，独立内容每次四轮均余 20 个。放开外部引用后全部回收。两份重挂对照各 3 / 3 通过。仅去掉 Border 的额外缓存后 15 / 15 通过，四轮均为零。由此把责任定位到已脱离视觉树的 Border 仍通过旧合成节点到达父链。应用中的兼容处理截断了这条引用链。正式构建仍使用官方 Avalonia 12.2.2，未替换上游包。升级 Avalonia 时需要重新验证私有字段及回收行为。

## 复测清单与重放

本轮正式测量的 AtomUI.Desktop.Controls MVID 为 `039c25de-2f20-45e1-9d9b-de11deb4df7b`。首个驱动 `5efe4c69-b199-45de-bf51-5cfbf28ea7c0` 有 455 条专属路径。第二个驱动 `382f4479-5836-48ed-87c0-cadfc2588bb1` 仅增加两条转发内容重挂路径，共 457 条。逐条比对原有登记、逐文件比对两批产品程序集，并确认常规 Release 重建与第二批一致。以下按不同的主题、目标和路径计数，排除试跑、修复前版本和框架源码对照。

| 分组或路径 | 内容 | 通过 / 实测 |
| --- | --- | ---: |
| `direct-parts` | 八个内部类型 | 384 / 384 |
| `editable-cancel-commit` | DataGrid 四次编辑 | 48 / 48 |
| `presented` | 52 种宿主的释放与两个转发内容重挂用例 | 2,592 / 2,592 |
| `boundaries` | 同轮和间隔两帧，含 96 项框架对照 | 960 / 960 |
| `owner-first` | 先移除宿主和整树重挂，含 96 项框架对照 | 960 / 960 |
| `retained-content` | 每项 20 份独立内容，含 96 项框架对照 | 192 / 192 |
| `removed-sibling-control`、`removed-sibling-after-frame` | 兄弟节点框架对照 | 96 / 96 |
| `addon-spin-toggle`、`flyout-content-swap`、`tab-move-selection` | 附加内容、弹层替换、标签选择移动 | 144 / 144 |
| `tree-drag` | 松开指针、丢失捕获、离树、关闭窗口 | 192 / 192 |
| `number-range-precision` | NumericUpDown 的派生主题、输入面板和嵌入式编辑器 | 48 / 48 |
| 合计 | 117 条路径 × 48 个组合 | 5,616 / 5,616 |

其中产品场景 5,232 项，框架对照 384 项。无缺项、意外项、重复项或断言失败，逐项四轮存活数均为零。单独在 AntDesign.Light.Normal 验证同窗连续 20 代拖动与窗口隐藏重开，前者追踪 20 棵树、20 个预览和 20 个装饰器，后者核对唯一可见标题栏、关闭次数与原生句柄。两项均通过且四轮均为零，不计入上表。

在前台图形桌面运行以下命令。`presented` 已包括两条重挂案例。框架对照在接入 AtomUI 的正式应用中运行，复现无兼容处理的情况需使用上文所述独立对照版本。

```bash
python3 scripts/verification/lifecycle.py inventory
for group in direct-parts editable-cancel-commit presented boundaries owner-first retained-content \
    removed-sibling-control removed-sibling-after-frame addon-spin-toggle flyout-content-swap \
    tab-move-selection tree-drag number-range-precision
do
    python3 scripts/verification/lifecycle.py owners --select "$group" --variant '*' || exit 1
done
python3 scripts/verification/lifecycle.py owners --select drag-stress
python3 scripts/verification/lifecycle.py owners --select show-hide-reopen-close
```

## 构建与清理

- 桌面控件 net8.0 和专项 Demo net10.0 的 Release 构建均为零警告、零错误。net8.0 首次跳过还原时缺少目标资产，使用 Release 还原后重新构建通过。
- 专项脚本 14 项测试通过。针对改动路径的 `test.py run --scope iterate` 通过，含验证工具自测及 4 个项目共 427 项 .NET 测试。注释检查和 `git diff --check` 通过。
- 保留长期 Demo 和文字记录，删除临时驱动、对照程序集、原始测量和临时源码。没有将截图、转储或可执行文件纳入改动。同步前原生采样中 CoreCLR 的固定分配仍单列，当前证据不能排除任意业务模板、长期原生内存增长或其他平台特有问题。
