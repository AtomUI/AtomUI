# AdornerLayer 重构与验收

2026-12-15 上海时间。方案汇报后，用户回复「我同意」，授权从本地 `release/6.0` 的 `c5f9ed08a`
创建 `optimize/AdornerLayer` 和 `/Users/chinboy/.codex/worktrees/optimize-AdornerLayer/AtomUI`。
19:23 创建并关联工作树。范围为作用域装饰层、内置滚动呈现器和默认键盘焦点框。
[迁移说明](../../controls/desktop/other/adorner-layer/changelog.md)列出附加属性类型变化。

## 原始失败与复验

本地 macOS arm64，.NET SDK 10.0.403，Release net10.0。按本地
`/Users/chinboy/Projects/ReferenceProjects/Avalonia` 的 12.2.1 标签核对框架的模板物化、
子项替换与焦点退出顺序。临时驱动使用工作树的项目引用和 AtomUI Window。
原版桌面库、共享库 SHA-256 前缀为 `f3b8193b40c72aa4`、`052c75ebaecad491`。
重构后的 JIT 与 AOT 发布输入分别为 `2ddd522c5fbc363e`、`10b379fb6692aee6`，与工作树产物一致。

`life more` 在渲染帧提交后检查几何与回收，原版 51 项中 13 项失败。
模板递归单独在子进程复现。动态内描边由像素变化复现。

| 触发 | 原版 | 改后 |
| --- | --- | --- |
| 带数据模板的滚动内容首次挂载装饰 | 包装函数重复读取已被替换的模板，栈溢出 | 保留原 Child 和模板，无重复构建。替换数据后旧装饰离树 |
| 带边距的目标，祖先往右移 68 DIP | 目标已在 x=102，装饰留在 x=34 | 位置一致。替换和原地修改平移变换、跨根重挂、RTL 均对齐 |
| 替换层内子项、设置逻辑父级时清空 | 新装饰尺寸为零，取消后仍留有目标引用 | 新子项按 98 × 40 DIP 排列，取消时解除关联 |
| 显式移除、使用自有变换及裁剪 | 层改写业务变换和矩形，移除后仍生效 | 图层只负责排列与临时裁剪，移除后业务值保持不变 |
| 滚动后替换内容 | 旧内容继续占用内容槽，新目标无法挂载 | 保持偏移 95、范围 290 × 900、视口 290 × 180 DIP，后续内容更新生效 |
| 托管目标离树 | 焦点框继续保留目标 | 自动退出。自定义模板、键盘转鼠标、切换目标通过 |
| 同一目标动态切换内描边，1× 横向取样 | 三帧均在边缘外第 2 至 4 个像素 | 坐标依次为 −4 至 −2、0 至 2、−4 至 −2 |

初次无头检查在渲染提交前读取命中与弱引用，出现假失败。只改变采样时机并保留原操作，
原版和改版都通过左中右命中、内部滚动及到达边界后外层接管。旧子项可回收，
四次循环中的 12 个旧目标、装饰及焦点框存活数为 0。未据此认定原版内存泄漏。
局部 Drawer 随滚动移动、Dialog 固定视口、顶层 Drawer 与独立表面焦点层均已复验。

## 性能

复用 `AtomUI.Performance --suite adornerlayer --count 60`，同一工具与配置按 AB、BA、AB 交替。
用临时驱动另测每轮预热 80 次、采样 400 次的操作，交替五轮。下表为 UI 线程分配中位数。

| 场景 | 原版 B | 改后 B | 变化 |
| --- | ---: | ---: | ---: |
| 每根查层 16 次 | 28,625 | 28,300 | −1.1% |
| 每根挂载 8 项 | 175,963 | 154,092 | −12.4% |
| 每根打开局部 Drawer | 496,388 | 492,879 | −0.7% |
| 托管焦点显示并隐藏一次 | 17,548 | 17,108 | −2.5% |
| 单次挂载、布局与移除 | 10,760 | 9,392 | −12.7% |
| 单次移动祖先并布局 | 289 | 417 | +128 B，原版没有更新装饰位置 |

前三项视觉节点数均保持 5、20、37。焦点切换、装饰挂载和祖先移动的耗时中位数分别为
79.5 → 84.3、82.9 → 70.8、5.5 → 11.6 微秒。对应各轮 P95 的中位数为
671 → 409.1、677.3 → 164.7、6.5 → 12.6 微秒。机器并发负载高，焦点 P95 跨轮从百微秒到十余毫秒。
未对耗时作提速结论。移动祖先增加的工作用于恢复遗漏的定位，位置变化仅使排列失效。

## 专项边界

AdornerLayer、Watermark、Badge 三项原有状态检查通过。额外执行的 `--verify-tabcontrol-states`
在原版和改版都于 `VerifyTabItemLazySlots` 直接挂载孤立 `TabItem` 时抛出
`Invalid FontRenderingEmSize`，实际字号为 0，尚未进入本次修改的滚动呈现器。该专项未通过。
另测真实 TabControl 的 16 个标签，原版设置装饰替换了原 Child，改版维持原 Child 和滚动范围。
两版单独选择末项后的偏移均为 0。显式滚动 70 DIP 后，改版的装饰与目标对齐。

## 作用域、主题与原生渲染

JIT 的 `life template more matrix inset perf` 共 481 项通过，`tab` 另有 9 项通过，包括
Shadcn 按钮局部覆盖、装饰层覆盖、清除与优先级。额外运行实际 GalleryBase 吸顶栏、SideNav、
TreeView 共 10 项通过。吸顶栏在内容偏移 270 和 340 DIP 时保持位置和实际命中，回滚后复位。
导航与树在 Home 和向下键切换活动项时保持控件焦点，目标切换后仅有一个焦点框，失焦后移除。

复用 Gallery 48 组定义，另加 Daybreak Blue。每个主题条目都覆盖浅色、深色和两种密度。
按实际提交的主题身份、样式、密度、资源和描边核对，同一窗口热切换。另测品牌色、Shadcn 中性色、
根级与控件级覆盖。配置颜色、线宽和偏移后检查绘制，再清除配置。

原生窗口为 550 × 410 DIP，2×。首次只取得离屏结果，第二次因窗口失焦导致复位差异 4,861 像素，
均作废。原生事件循环与激活状态一致后，按 NSWindow 编号采集的同状态、平移 1 DIP、复位
差异依次为 0、1,208、0 像素。52 组内外描边与覆盖检查共 634 项通过。复看了 Lara 深色、
Vega 浅色、Daybreak Blue 深色紧凑和显式覆盖画面。仅对焦点框取样，未把整窗其他控件计作视觉验收。

成员布局审查检查 AdornerLayer 目录、ScopeAwareAdornerLayer、LayeredScrollContentPresenter、
ScrollViewportPresenter 和 TabScrollContentPresenter，共 8 个 C# 文件，识别 3 个控件，5 处问题降至 0。
静态资源键先于显式覆盖键初始化。注释检查无违规，文档相对链接有效。

## 发布与清理后验证

`dotnet publish Driver.csproj -c Release -r osx-arm64 -p:PublishAot=true -p:BuildProjectReferences=false`
发布后执行 `life template more matrix inset tab`，运行时报告 `jit=False`，490 项通过。
临时驱动打印程序集位置触发单文件发布的 IL3000 警告，产品项目构建无警告。
JIT、NativeAOT、原生窗口三种方式各自覆盖以下 52 组。

| 设计语言 | 条目 | JIT | NativeAOT | 原生像素 |
| --- | --- | ---: | ---: | ---: |
| Ant Design | 默认、Daybreak Blue | 8/8 | 8/8 | 8/8 |
| PrimeNG | Aura、Lara、Nora | 12/12 | 12/12 | 12/12 |
| Shadcn | Vega、Nova、Maia、Lyra、Mira、Luma、Sera、Rhea | 32/32 | 32/32 | 32/32 |

临时控件用例、脚本、原始采样、截图及专用构建目录已删除，无新增常驻控件测试。
最终定向检查包含反射边界。未运行全量回归。

```sh
export ShouldUnsetParentConfigurationAndPlatform=false
python3 scripts/verification/test.py run --scope iterate --configuration Release \
 --path src/AtomUI.Controls/Primitives/VisualLayers/ScopeAwareAdornerLayer.cs \
 --path src/AtomUI.Controls/Primitives/VisualLayers/LayeredScrollContentPresenter.cs \
 --path src/AtomUI.Desktop.Controls/AdornerLayer \
 --path src/AtomUI.Desktop.Controls/ScrollViewer/ScrollViewportPresenter.cs \
 --path src/AtomUI.Desktop.Controls/TabControl/TabScrollContentPresenter.cs \
 --include-test tests/AtomUI.Generator.Tests/BuildInfrastructure/ReflectionBoundaryTests.cs
```
