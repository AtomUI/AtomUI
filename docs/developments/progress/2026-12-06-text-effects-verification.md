# 通用文本效果实施验收

2026-12-06 · AtomUI `release/6.0` · 修改前源码 `73bd7ff3e` · Avalonia 12.2.1

范围为 `AtomUI.Controls` 下的 TextReveal、TextMorph、TextShimmer、公共注册和 Gallery 示例。依据 [模块设计](../../modules/controls/text-effects-design.md)
及[实施计划](../plans/2026-12-06-text-effects-implementation-plan.md)。

## 实现与设计核对

- 三项效果使用原生 `TextBlock` 排版、同一调度器、按视觉根划分的会话与同程序集的 `MotionGate`。设计语言的通用时间值和曲线通过公共控件的编译主题接入。
- 手写空 Token 会触发 `ATOMUIGEN052`，要求所有设计语言为它声明取值规则。最终通过各自的类型键主题资产生成控件身份和资源扩展。Ant Design、Shadcn 和 PrimeNG 的公共值包均可编译。
- Reveal 和 Morph 的通用缓动由 `TextEffectMotion.Easing` 承载，从 AXAML 读取曲线。运行许可单独观察实际主题作用域，覆盖更换默认 `ControlTheme` 的情况。

## 已取得的证据

| 验收 | 输入与结果 |
| --- | --- |
| 基线 | Debug/net10.0，改动前的原生 TextBlock 有有效视口且单行布局正常。公开效果类型断言失败，临时用例确实发现旧工作区缺少三项效果 |
| 定向功能 | `AtomUI.Controls.Tests` 中六项临时验证通过。覆盖类型、原生布局、静止布局重播、Morph 快速接管与旧布局释放、Shimmer 即时启用和禁用、替换默认主题后作用域禁用 |
| 实际绘制 | 单个临时纯 Avalonia 宿主使用 Headless 与 Skia。三项效果的中间像素均与静态不同，Reveal 完成帧及 Shimmer 禁用帧与原静态像素匹配。210 DIP 溢出滚动区域通过实际视口事件验证滚入、离开结算及重入复播。Shimmer 在添加下划线后回退为静态，移除下划线后恢复扫光的原场景先失败后通过 |
| 性能诊断 | 同一 Headless Skia 进程，字体 18 DIP，每组预热 12 帧后取 30 个帧泵样本。两次 20 实例的静态及 Shimmer p95 分别为 13.171/12.498 ms 和 6.573/9.380 ms。帧泵结果波动明显，真实 60 Hz 帧预算保持待验证 |
| Gallery 构建 | Desktop Debug 构建得 0 警告 0 错误。三个首版效果的示例使用现有 ShowCase 容器和源码展示入口 |
| 原生窗口 | 本地调试启动器确认当前工作区的可执行文件与 PID。进程在 Avalonia.Native 初始化显示计时器时退出，返回 `-6661`，因此未取得 macOS 原生窗口和显示器帧时证据 |
| NativeAOT | Desktop osx-arm64 Gallery 的发布脚本通过产物校验，编译报告包含 ReactiveUI 依赖的 IL2104、IL3053 警告。该次 Gallery 发布早于最后一项 Shimmer 样式恢复修正。用更新后的控件程序集发布独立 Headless Skia NativeAOT 消费者，并实际运行通过三项绘制、滚动与样式恢复场景 |
| 公共包 | 最终源码的 `AtomUI.Controls` Release/net10.0 构建为 0 警告、0 错误。生成并检查本地 6.3.2 NuGet 验证包，包内控件 DLL 与最终 Release DLL 字节一致，包含公共控件的 buildTransitive 资产 |
| 清理后模块验证 | 六项控件临时用例已移除。最终 `MotionGateTests` 13/13，Gallery 路由及语言目录 5/5。新增效果与 Gallery 示例的注释检查各为零违规 |

Windows 和 Linux XWayland 的亮暗主题脚本视觉验收已通过，Windows 另取得减动和系统 UI Automation 的证据。
Windows 系统高对比、Linux 原生 Wayland 与 Browser 的实际宿主行为、三项效果的真实 60 Hz 性能预算和
精细裁剪的单项消费正反场景仍需专项证据。
[Windows 脚本视觉验收](2026-12-07-windows-gesture-text-effects-visual-verification.md) ·
[Linux XWayland 脚本视觉验收](2026-12-07-linux-gesture-text-effects-visual-verification.md)

## macOS 原生窗口复验

### Gallery 启动

- 历史 `-6661` 出现在 Avalonia.Native 的显示计时器注册。从同一 Aqua 控制台会话复查时，内置 Retina 显示器处于活动状态，CoreVideo 的活动显示器和指定显示器两种 DisplayLink 创建均成功。历史失败时未保存显示器状态，因此此次证据只能定位异常发生层级和成功启动的环境条件。
- 用本地调试启动器重启原 Debug Gallery。保持显示器点亮后，切换为原逻辑分辨率 `1728 × 1117`、原物理分辨率 `3456 × 2234` 与固定 60 Hz，CoreVideo 报名义频率 60 Hz。采集到该 checkout 对应 PID 的 `1300 × 900` 原生主窗口。每次测试退出时恢复原显示模式。

### 原始场景与修正

| 现象 | 单变量证据 | 调整与复验 |
| --- | --- | --- |
| 内滚动标题入视口时 Wipe 过早显露整行 | 内层 210 DIP，滚轮令内层 Offset 从 0 到 213，外层 Offset 保持 0。标题进入时处于播放，控件宽 870 DIP，实际文字约 333.3 DIP。播放约 73 ms 时截图和终态标题区域像素差为 0 | 按行对齐、行宽与字形外伸计算裁切范围，并按排版代次缓存。原场景播放约 63.5 ms 时与终态相差 2727 像素，完全滚出再进入重播，内外滚动链通过 |
| Morph 快速从 Draft 切到 Ready for review 再切到已发布时，原生渲染中断 | 原生窗口报告 `Visual was invalidated during the render pass`。调用栈落在退场布局和当前文字的自然宽度变化后，从 `RenderTextLayout` 进入 `Settle` 又请求绘制 | 将绘制中的状态释放与帧间失效分开。由新文案造成的槽位宽度变化重建旧文案布局。该版本已通过构建，原生快速换词复验待补齐 |

固定 60 Hz 的原生截图夹具通过同状态 A/A 零差、1 DIP 正扰动和还原零差门槛。235/430 DIP 宽度的中英
Slide、Fade、Wipe 均有中间帧和匹配的终态。较早实帧还观察到 Shimmer 的移动高光、减动静态还原与暗色主题呈现。

12 月 6 日的性能采样在收集有效帧前因 `SecurityAgent` 系统对话框占住前台而中止。三项效果的原生 60 Hz p95 仍待有效采样。

12 月 7 日的 macOS 原生验收已通过 TextMorph 快速换词复验，以及 TextReveal 播放中退出视口后的修复复验。 [最终验收记录](2026-12-07-gesture-text-effects-visual-acceptance.md)
