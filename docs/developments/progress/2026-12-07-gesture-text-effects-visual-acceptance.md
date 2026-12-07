# 手势与文本效果的 macOS 脚本视觉验收

2026-12-07 · `release/6.0` · `54f0bf784` · macOS 27.2.1 arm64 · .NET 10 Debug · Avalonia 12.2.1

本轮 macOS 验收的最终结论为手势 **2/2 通过**，文本效果 **5/5 通过**。文本效果首轮通过 4 项。F2 在原 210 DIP 嵌套滚动场景复现后修复，Slide、Fade、Wipe 及关闭重复播放的对照均通过复验。 [TextReveal 修复复验](#textreveal-重入修复复验)

## 实际宿主与取证

仓外临时工程引用工作区源码，以 `AtomUI.Desktop.Controls.Window` 和 Ant Design 运行。验收窗口的客户区为 910 × 720 DIP，设备缩放为 2，原生截图为 1820 × 1440 px。运行程序集 SHA-256 与工作区 `.artifacts/bin/Debug/net10.0/` 一致。

| 程序集 | SHA-256 |
| --- | --- |
| `AtomUI.Controls.dll` | `25c88dc4f7511c63942821d574a5bbe3b57ad397a7d40127927412dc1e327583` |
| `AtomUI.Desktop.Controls.dll` | `291ff2a3c7a8e91bc51ec4787b740fe05721704062b2b7e00aebc9d32a05b0ac` |

鼠标和滚轮通过 Avalonia 12.2.1 的窗口输入入口注入原始事件，实际经过命中、路由和捕获。时间戳取自临时驱动的单调时钟。文本操作走公开属性和 `Replay()`，视口与动画诊断只读。

按 NSWindow 编号调用 `screencapture -x -o -l`。本机截图工具写完 PNG 后仍滞留，驱动校验 PNG 已写至 IEND 后读取并结束该子进程。采样前检查原生窗口可见性，截图期间要求焦点状态稳定。完整窗口像素校准多轮一致：A/A **0 px**，水平偏移 1 DIP **7,858 px**，复位后 **0 px**。对比使用原始截图坐标和精确 RGBA。逐项打开关键截图复核，包括滚轮链、快进快出失败与延时对照。

构建完成，0 个错误。两个 `NU1900` 警告来自 NuGet 漏洞元数据服务不可达。工作区相关源码在验收期间没有修改。验收采用当前桌面原始输入路径，范围包括下面七项。触控、系统设备输入接入、其他平台、屏幕阅读器和帧率预算未作本轮验证。

## 手势库

契约来源为专用长按表面、释放时判定和横拖捕获约定。首次以默认按钮模板直接作为长按表面时，点击事件触发而长按未认领。随后采用文档约定的专用表面，脚本记录三轮起手的事件源与捕获对象均为该表面。 [手势输入公共契约](../../modules/controls/gesture-input-contracts.md)

| AC | 操作与预期 | 实测与视觉复核 | 结果 |
| --- | --- | --- | --- |
| G1 长按 | 阈值 1,000 ms。早放取消。进度条填满后等待释放，区域内松手才确认。满进度后移出则取消 | 201 ms 早放得到 `EarlyRelease`，可见进度条清空。中间帧绿色宽 385 px，满格 720 px，满格截图显示等待释放。1,613 ms 在区域内释放后确认一次，进度保留。满格后越界得到 `OutsideArea`，进度清空。三轮原生 `Button.Click` 共 0 次 | 脚本与视觉通过 |
| G2 横拖 | 低于阈值保持静默。纵向先过阈值时让出。横向认领从 0 开始，支持往返和释放位置结算。丢失捕获时取消 | 纵向先行无更新或终态，轨道差 0 px。横向认领无捕获丢失通知，位移为 0、+60、−36 DIP，滑块移动 +120、−72 px。释放结算 −30 DIP 并解除捕获。另一轮在 +31 DIP 丢失捕获，滑块复位差 0 px | 脚本与视觉通过 |

## 文本效果库

保留已有 235/430 DIP 中英标题、210 DIP 嵌套滚动，以及快速换词场景。滚轮序列保留外层与内层的真实滚动、裁剪和回链。 [模块设计](../../modules/controls/text-effects-design.md) · [上一轮记录](2026-12-06-text-effects-verification.md)

| AC | 操作与预期 | 实测与视觉复核 | 结果 |
| --- | --- | --- | --- |
| F1 TextReveal 手动重播 | 两个约束宽度分别播放 Slide、Fade、Wipe。布局不随播放改变，终态完整 | Slide 与 Fade 可见分段出现，Wipe 可见固定位置横向裁切。相对静态帧的动效中间差分别为 14,097/20,096、12,661/17,075、280/674 px。六个终态均 0 px 差，布局尺寸保持 | 脚本与视觉通过 |
| F2 TextReveal 视口触发 | 嵌套滚轮先滚内层，边界处由外层承接。标题进入即播放，完整离开后再进入应重播 | 内层视口 870 × 210 DIP，范围 870 × 447 DIP，滚动条可见。第一次滚动使内层到 213 DIP、外层为 0，Wipe 相对终态差 450 px。内层到 237 DIP 边界后滚轮将外层滚到 300 DIP。快速退出重入时标题直接显示完整，重入与终态差 0 px | 首次触发与滚轮链通过。重入脚本与视觉失败 |
| F3 TextMorph 快速换词 | `Draft → Ready for review → 已发布`。上一轮交接期间更新，最终显示最新文字 | 两次赋值间隔 47 ms，默认动效时长 200 ms。中间与终态差 3,933 px。终态与同位原生 `TextBlock` 差 0 px。中间、终态和对照均为 144 × 26 DIP。自动化名称为“已发布”。本轮未出现历史绘制异常 | 脚本与视觉通过 |
| F4 TextShimmer 扫光与静态回退 | 高光从左向右移动。父作用域减动时保留清晰文字。下划线期间静态，移除后恢复。停用回到原画面 | 两帧高光变化中心横坐标为 63、235 px。减动和停用与原静态均差 0 px。下划线可见，启用与静态下划线截图差 0 px。移除后扫光恢复，较纯静态差 1,367 px | 脚本与视觉通过 |
| F5 明暗主题 | 切到 Ant Design 暗色，确认扫光，切回浅色 | 两次主题切换均提交，实际变体为 Dark / Light。暗色静态与扫光差 1,372 px，文字可读 | 脚本与视觉通过 |

### F2 重入故障

1. 从内外偏移均为 0 起手。内层向下滚至 213 DIP 触发首次显现，再到 237 DIP 边界。继续滚轮使外层偏移到 300 DIP，标题完全退出并进入待播。
2. 在内层之外向上滚外层至 0 DIP，内层仍在 237 DIP。标题因此露出并再次开始 Wipe。实测播放到 33.2 ms 时，立即向上滚内层到 0 DIP，标题完全退出。此时读取 `playing=false`、`pending=false`。
3. 再向下滚内层到 213 DIP，快照前后均为 `playing=false`、`pending=false`，标题直接以完整形态显示。冻结已呈现帧再做原生截图，仍与终态差 0 px。
4. 对照组在第 2 步外层归零后仅增加 400 ms 等待，再执行原来的滚动。该轮 Wipe 完成后离开，读取到 `pending=true`。同样重入时动画在 49.9 ms，截图可见裁切前缀，较终态差 3,823 px。原序列仍以退出码 2 失败，对照以退出码 0 结束。

`Evaluate()` 在播放中因出视口调用 `Finish()`，清掉 `_pending` 后从播放分支返回，同一次出视口处理未执行后面的重复触发登记。已静止时离开走登记分支。这与两组状态和截图一致。 [TextReveal.Evaluate](../../../src/AtomUI.Controls/TextEffects/Reveal/TextReveal.cs#L355) · [TextReveal.Finish](../../../src/AtomUI.Controls/TextEffects/Reveal/TextReveal.cs#L463)

## 本轮执行入口

以下是取证时执行的命令。临时目录会随本轮验收清理。

```sh
demo=/private/tmp/atomui-gestures-text-acceptance.LMT9iQ
run=/private/tmp/scripted-visual-acceptance-kw5t7o9i
dotnet build "$demo/Acceptance.csproj" -c Debug
"$demo/run.sh" "$PWD" "$run" all
"$demo/run.sh" "$PWD" "$run" followup
ACCEPTANCE_PREFIX=repro- "$demo/run.sh" "$PWD" "$run" viewport
ACCEPTANCE_PREFIX=wait- ACCEPTANCE_REENTER_WAIT_MS=400 "$demo/run.sh" "$PWD" "$run" viewport
```

## 清理与定向验证

已停止验收进程，删除临时工程、97 张截图及拼图和取证目录。Git 暂存区与工作区的取证审计无发现。仓库只新增本记录。清理后的 `git diff --check` 通过。

```sh
dotnet test tests/AtomUI.Controls.Tests/AtomUI.Controls.Tests.csproj --framework net10.0 --no-restore --filter 'FullyQualifiedName~GestureDeliveryTests|FullyQualifiedName~DeviceClockTests|FullyQualifiedName~MotionGateTests' --verbosity minimal
```

定向回归 25 项全部通过，0 失败、0 跳过，执行耗时 958 ms。F2 原生场景仍按上文判定失败。

## TextReveal 重入修复复验

2026-12-07 · 基线 `54f0bf784` · macOS 27.2.1 arm64 · Avalonia 12.2.1 · .NET 10 Debug · Ant Design 浅色

`Evaluate()` 在结束活动动画后继续处理同一次视口变化。对于启用重复播放且完全离开视口的实例，当前播放完成清理后，原有视口分支立即登记下一次进入。一次性播放的状态路径保持原契约。执行顺序只涉及 `TextReveal`，未增加公开属性、主题配置或计时器。 [修复位置](../../../src/AtomUI.Controls/TextEffects/Reveal/TextReveal.cs#L359)

同一个仓外可执行 demo 在基线和修复工作树使用同样的宿主、内容、默认动效和原始 Avalonia 滚轮输入轨迹。原生客户端 910 × 720 DIP，2 倍缩放。内层视口 870 × 210 DIP、内容范围 870 × 447 DIP，8 × 210 DIP 竖向滚动条可见。外层视口 910 × 680 DIP、内容范围 910 × 1275 DIP。每个模式分别命中 `ScrollContentPresenter`，内外路由计数为 5/6。先让内层滚至 213 DIP 并保持外层偏移 0，再到内层 237 DIP 边界，随后外层承接至 300 DIP。外层归零时标题重新开始播放，保持原步骤立即向上滚内层至 0，再向下滚回 213 DIP。

原生截图按 NSWindow 编号采集。基线与最终产物的全窗 A/A、1 DIP 扰动、恢复差值均为 0 / 7,858 / 0 像素。首次校准期间窗口焦点发生变化，差值位于标题栏按钮。有效复验的两边都使用可见且焦点稳定的同类窗口，保持相同的输入及采样顺序。基线及最终运行的 `AtomUI.Controls.dll` SHA-256 分别为 `25c88dc4f7511c63942821d574a5bbe3b57ad397a7d40127927412dc1e327583` 和 `6ff34cc91ce3ce3e584933e80a971db13535de623a0e4aa2c297c51a32559e38`，均与对应工作区构建匹配。

| AC | 基线 | 修复后实测 | 视觉复核 |
| --- | --- | --- | --- |
| Slide 重入 | 完全退出后未待播，重入帧与终态差 0 px | 约 33.1 ms 时滚出，重入重新播放。66.8 ms 时与终态差 10,081 px | 分词从下方向基线上移，最终显示全文。通过 |
| Fade 重入 | 完全退出后未待播，重入帧与终态差 0 px | 约 16.6 ms 时滚出，重入重新播放。49.9 ms 时与终态差 9,300 px | 字词位置固定，分段淡入，最终显示全文。通过 |
| Wipe 重入 | 完全退出后未待播，重入帧与终态差 0 px | 约 16.5 ms 时滚出，重入重新播放。66.8 ms 时与终态差 2,755 px | 文字位置固定，横向裁切逐步展开，最终显示全文。通过 |
| Wipe 一次性播放 | 关闭 `RepeatOnViewportEntry` 后，活动动画滚出并重入时直接显示全文 | 修复后的同一对照在退出时无待播，重入时无活动动画，重入帧与终态差 0 px | 完整文字正常呈现。通过 |

三模式的首次进入、滚轮传递和终态核对均通过。基线与最终版本每种模式的初始帧、首次播放终态、重入终态在全窗口范围均逐像素一致。基线退出码为 2，三种重复播放模式均失败，一次性对照通过。最终退出码为 0，四项均通过。控件结构检查覆盖 1 文件、1 控件，0 问题。

以下为执行时的入口，demo 为一次性验证工程。

```sh
demo=/private/tmp/atomui-textreveal-reentry-acceptance.YjLMRf
run=/private/tmp/scripted-visual-acceptance-9eqsjpzm
dotnet build src/AtomUI.Controls/AtomUI.Controls.csproj -f net10.0 -c Debug --no-restore -p:BuildProjectReferences=false
dotnet build "$demo/RevealAcceptance.csproj" -c Debug --no-restore -p:BuildProjectReferences=false
"$demo/run.sh" "$run" before
"$demo/run.sh" "$run" final
```

临时验收项目、80 张截图和拼图、构建输出及取证目录均已删除，本轮进程已退出。取证审计无仓内二进制。清理后运行：

```sh
dotnet test tests/AtomUI.Controls.Tests/AtomUI.Controls.Tests.csproj --framework net10.0 --no-restore --filter 'FullyQualifiedName~MotionGateTests' --verbosity minimal
```

`MotionGateTests` 13 项通过，0 失败、0 跳过，耗时 449 ms。控件注释检查 0 违规，`git diff --check` 通过。
