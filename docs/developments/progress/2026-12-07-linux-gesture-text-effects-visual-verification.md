# Linux 手势与文本效果脚本视觉验收

2026-12-07 · AtomUI `release/6.0` · `54f0bf7846e92274cfee6472a0c0345eb372bcc5`

**Linux x86_64 / XWayland 脚本视觉验收通过，40/40 项，脚本退出码 0。** 本轮覆盖共用鼠标手势
`HoldGesture`、`HorizontalDragGesture`，以及 `TextReveal`、`TextMorph`、`TextShimmer`。
[手势验收契约](../../modules/controls/gesture-input-verification.md) · [文本效果验收契约](../../modules/controls/text-effects-design.md#8-验收契约)

## 环境与取证

- 临时 Demo 通过项目引用构建工作区源码，使用 .NET 10 Debug、Avalonia 12.2.1 和 Ant Design DaybreakBlue。
  运行时 `AtomUI.Controls.dll`、`AtomUI.Desktop.Controls.dll` 的 SHA-256 均与工作区构建产物一致。
- 使用 `AtomUI.Desktop.Controls.Window`。通过 `XGetImage` 按窗口 XID 采集 33 帧原生截图，分辨率为
  2224 × 1554 px，`RenderScaling` 为 2。采样校验中，同状态差异为 0 px，移动 1 DIP 后差异为 32 px，
  恢复位置后差异回到 0 px。
- 鼠标通过 Avalonia X11 的输入回调重放，时间戳取自 X server 的 `PropertyNotify`。文本样本以同字体、
  同布局约束、同主题下的原生 `TextBlock` 为对照，静态与终态逐像素比较。

## 通过场景

| 验收项 | 实测 |
| --- | --- |
| 长按（H01–H05） | 280 ms 门槛下，短按和越界均取消，进度满格仍等待松手，达标释放只确认一次，接管期间原生 `Click` 为 0。事件时间戳相隔 66 ms、UI 延迟到按下后 351 ms 才派发释放时，仍判定为 `EarlyRelease` |
| 横拖与滚轮（S01–S05） | 8 DIP 阈值内和纵轴先胜出的输入均让出。横拖首报 0，跟手 +100 DIP，按释放点结算 +75 DIP。捕获丢失只取消一次。RTL 逻辑 +40 DIP 在画面中左移 80 px。内层滚到 250 DIP 边界后，外层继续滚动 50 DIP |
| Reveal（L02–L05、D02–D05、V01） | 亮暗主题均取得 Slide、Fade、Wipe 的三处中间帧，Wipe 随 LTR 和 RTL 方向推进，终态像素差为 0。235/430 DIP 宽标题在 210 DIP 视口内完整显示，首次进入和完全离开后重入均播放，轻微滚动时保持终态 |
| Morph（L06、D06） | 首次更新后 67 ms（亮色）和 56 ms（暗色）切入新文案，均在 200 ms 动效结束前。终态只呈现最新文案，与原生对照的像素差为 0 |
| Shimmer（L07、D07） | 亮暗主题下高光均沿文字移动，字形外变化均为 0 px，停用后的像素差均为 0 |
| 排版与减动（L01、D01、L08、D08、L09A–E、D09A–E） | 静态样本及作用域禁用动效后的输出与原生对照一致。中英混排与字体回退、CRLF 换行、阿拉伯语 RTL、组合附标与 Emoji ZWJ、受限宽度省略样本的尺寸与像素均一致 |
| 主题切换（T01–T02） | 切换到暗色及切回亮色均返回 `Committed` |

本轮覆盖 XWayland 原生窗口上的脚本输入和渲染。Linux 原生 Wayland、物理鼠标到后端的事件链、其他平台、
系统高对比和性能未在本轮验证。临时输入驱动的构建只有启用 Avalonia 底层输入接口所产生的 AVA3001 警告。
首轮的长按失败项来自按钮装饰层命中，RTL 横拖失败项来自截图坐标未镜像。调整临时 Demo 后复跑通过。
Demo 及专用代码已删除，进程已退出，截图留在仓库外。
