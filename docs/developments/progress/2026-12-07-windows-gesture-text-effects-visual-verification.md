# Windows 手势与文本效果脚本视觉验收

2026-12-07 · AtomUI `release/6.0` · `b7edc0eecc67ce30f4d773f147447d292e17b023`

**Windows x64 脚本视觉验收通过，45/45 项，脚本退出码 0。** 覆盖 `HoldGesture`、`HorizontalDragGesture`
及 `TextReveal`、`TextMorph`、`TextShimmer`。
[手势验收契约](../../modules/controls/gesture-input-verification.md) ·
[文本效果验收契约](../../modules/controls/text-effects-design.md#8-验收契约) ·
[Linux XWayland 验收](2026-12-07-linux-gesture-text-effects-visual-verification.md)

## 环境与取证

- 临时 Demo 引用当前工作区源码，在 Windows 10.0.26300.0 上使用 .NET 10.0.15 Debug、Avalonia 12.2.1 和
  Ant Design DaybreakBlue。构建为 0 警告、0 错误。运行时的 `AtomUI.Controls.dll` 和 `AtomUI.Desktop.Controls.dll`
  的 SHA-256 与工作区构建产物一致。
- 使用 `AtomUI.Desktop.Controls.Window`，向 Demo 自身的 HWND 投递鼠标消息，经 Win32 后端进入 Avalonia。
  截图在 DWM 同步后按前台 HWND 客户区取样，共 23 帧、1254 × 939 px，`RenderScaling` 为 1.5。
  内容区同状态差异为 0 px，移动 1 DIP 后差异为 84 px，复位后差异为 0 px。

## 通过场景

| 验收项 | 实测 |
| --- | --- |
| 长按（H01–H05） | 280 ms 门槛下，短按和超出 24 DIP 容差均取消。进度条满格后继续等待松手，达标释放只确认一次，接管期间原生 `Click` 为 0。按下与松手的 Win32 消息时间戳相隔 125 ms，UI 在按下后约 401 ms 才派发松手时，结果仍为 `EarlyRelease` |
| 横拖与滚轮（S01–S07） | 8 DIP 判轴阈值下，小幅移动和纵轴优先均让出。首次认领报告零位移，随后 +100 DIP 对应画面右移 150 px。以最后移动点之前的释放点结算为 +74.7 DIP。RTL 逻辑 +40 DIP 对应左移 60 px。捕获转移和祖先瞬时隐藏均只取消一次。内层滚至 280 DIP 边界后，外层继续滚动 50 DIP |
| Reveal（D02、L02、D07、L07、V01） | 亮暗主题下 Slide、Fade、LTR Wipe 和 RTL Wipe 各取得至少 4 个不同中间帧。235/430 DIP 标题的终态尺寸和像素与原生 `TextBlock` 一致。210 DIP 视口内，滚轮推进 200 DIP 触发首次播放，完全退出后重入复播，轻微滚动维持终态 |
| Morph（D03、L03） | 快速连续换词后获取到交接帧，最终只呈现最新文案 `已发布 · Published`，与原生对照的像素差为 0 |
| Shimmer（D04–D05、L04–L05） | 亮暗主题各取得 5 帧移动高光，停用后与原生对照的像素差均为 0。亮色动画的 5 帧累计有 62 个像素变化超出静态字形，均紧邻字形，最大单通道差为 2/255，距离字形超过 1 px 的变化为 0。边缘按单通道差不超过 8 的视觉阈值判定通过。暗色动画的静态字形外差异为 0 |
| 原生排版与减动（D01、L01、D06、L06） | 中英混排与字体回退、CRLF、阿拉伯语 RTL、组合附标与 Emoji ZWJ、定宽省略的尺寸和像素均与原生对照一致。禁用作用域动效时三项都保留静态文字，Shimmer 保留活动状态 |
| 主题与系统自动化（T01–T02、A01） | 明暗切换均返回 `Committed`。Windows UI Automation 分别读到三种效果各自唯一的当前文案节点 |

本轮覆盖 Windows 原生窗口的脚本鼠标输入和渲染。物理鼠标输入链、键盘长按、触控、系统高对比及性能基准未纳入。
临时 Demo 已退出并删除，仓库只登记文字结论与必要数值，原生截图留在仓库外。
