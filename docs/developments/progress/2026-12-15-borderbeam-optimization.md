# BorderBeam 重构与验收记录

2026-12-15 上海时间 19:16，用户在方案汇报后的请求 `call_e250c48aea9b4750b9d3c77b0cb99b73` 回复「我同意」。
从本地 `release/6.0` 的 `c5f9ed08a` 创建 `optimize/BorderBeam` 和
`/Users/chinboy/.codex/worktrees/optimize-BorderBeam/AtomUI`。用户在 API 变动说明后授权本地提交、线性合入主线及清理该分支和工作区。

## 范围与取舍

保留单 Presenter、共享相位、切线方向渐变条、四角独立裁剪与内容输入。沿用 Gallery 的 9 组示例和三个取值包。
先核对历史 [转角与卡片贴合记录](2026-11-17-borderbeam-corner-path.md) 的最终结论，再核对
Card、CarouselPageIndicator 与 StepsItemIndicator 的几何、持续动画和资源订阅。没有改动通用动画、Card、主题引擎或生成器。
当前契约与实现见[控件文档](../../controls/desktop/other/border-beam/overview.md)和[实现原理](../../controls/desktop/other/border-beam/implementation.md)。

本地参考 `/Users/chinboy/Projects/ReferenceProjects/Avalonia` 的 12.2.1 标签 `f82550b9c`。
BorderBeam 直接继承 TemplatedControl 的线宽与圆角。旧二进制读自有注册字段时实测
`MissingFieldException`，重新编译宿主后同名属性及清除回落生效。不保留兼容转发。
替换 ColorStops 仍发属性通知，原地编辑走集合事件。动态色标由生成的资源宿主跟随当前呈现器。
同时显示且资源作用域不同的光束应各用自己的动态色标。

## 原版复现与交互

使用临时 net10.0 参数化驱动，引用本工作区的桌面控件、三个取值包和 Gallery 变体清单。
Debug 控件 DLL 的 SHA-256 前缀分别为 `2defa3f49258` 和 `569ea48ac8cf`。
运行 `dotnet AtomUI.Performance.dll core`，保留相同的 AtomUI Window、真实模板、输入和操作顺序。
仅强制渲染计时器时，可见控件也会间歇漏采。改为每个状态运行 350 ms 的 DispatcherFrame，前后都用该方式重测。
原版 64 项中 15 项失败，改后 64 项通过。

| 原始场景 | 原版 | 改后 |
| --- | --- | --- |
| 外部持有感知内容，控件从未挂树或已卸载后再赋值 | 从未挂树仍有 1 个回调，强制 GC 后控件存活。卸载后赋值再次订阅 | 无挂树订阅，弱引用失效。替换、重挂及几何变更只回调一次 |
| 零光束长度、零边框、内缩至无面积、透明度零、透明单色、透明渐变 | 分别收到 18、17、18、17、11、10 次进度通知 | 六种状态均为 0 次，均无动画样式。恢复后各有 1 条循环 |
| 可见状态改变光束数量、外扩 | 外扩替换播放样式 | 复用同一播放样式，保持相位 |
| 动态资源按 XAML 的 Application 锚点创建，局部红、全局蓝 | 误取蓝色，局部更新、重复项、转移和回收失败 | 局部优先，移除后恢复应用值。重复引用保留到最后一次删除，跨宿主来回移动生效。移除的色标可回收 |
| 替换集合、移动、重置、停靠点原地编辑、清空模板和重新套用 | 原始可用行为作为对照 | 旧模板无进度通知。外部保留集合与内容时旧控件和 Presenter 均可回收 |
| 悬停启停、左中右三处点击、祖先隐藏、非正周期、数量下限 | 保留原交互与布局 | 三处均命中内容，点击 3 次。祖先隐藏无进度更新。静态光束可见，外扩不改布局 |

## 设计语言与渲染

`matrix` 复用 [Gallery 变体清单](../../../tools/performances/AtomUI.GalleryPerformance/DesignLanguageVariants.cs)，
在同一窗口切换主题，检查实际语言、风格、主题 ID、明暗、密度、两个主色、边框、圆角、动画、画刷和像素。
局部覆盖、品牌色、各专属 Token 扰动及清除回落另计。JIT 原版和重新编译的候选各通过 585 项。

| 设计语言 | 风格 | 浅色、深色分别配普通、紧凑 |
| --- | --- | ---: |
| Ant Design | Default | 4 |
| PrimeNG | Aura、Lara、Nora | 12 |
| Shadcn | Vega、Nova、Maia、Lyra、Mira、Luma、Sera、Rhea | 32 |

`path` 对照 360×160、320×160、180×60、90×34、160×320、180×180 和 300×142 DIP。
每组取 721 个位置和单位切线，另取 73 帧独立 Skia 光束图像。5,047 个位置的最大差为 0.03068 DIP，
单位切线的最大向量差为 0.000604，分别小于 0.06 DIP 和 0.002 的比较界限。
七组逐帧均有光束，各组最低着色像素数与原版一致，最小值 104。

## 原生窗口与 Gallery

原生 macOS AtomUI Window 21959，500×470 DIP，缩放 2，使用 `screencapture -x -o -l`。
第一次全窗口校准时窗口失焦，标题栏变灰。检查原图后固定内容区域，以相同像素值逐点比较。
同状态、移动 1 DIP、复原分别相差 0、144、0 像素。
Ant Design 浅色普通、PrimeNG Nora 深色紧凑、Shadcn Luma 浅色普通、Maia 深色紧凑及 Lyra 浅色紧凑各 6 帧。
每帧核对半径 8 的单束、半径 26 的三束和上圆下直的双束。90 个区域均有高光，最少 604 个匹配像素。
边界外 4 像素带和向内缩进 30 DIP 的内容区内均为 0 个匹配像素。结合有效几何、可见性、相邻帧进度，
共 95 项通过。抽查了关键帧。截图间隔受系统负载影响，不用于估算帧率。

`AtomUI.GalleryPerformance --audit --audit-full --audit-showcases borderbeam --snapshot-dir …`
经过真实 Gallery 路由，Ant Design 浅色普通、PrimeNG Nora 深色紧凑和 Shadcn Luma 浅色普通均能生成整页图像。
强制一次性构建延迟模板时自定义颜色示例空白。同一个页面驱动在原版和候选均读到 6 个预设，但选择器有 0 项、
光束有 0 个色标。此模式在设置模板时立即创建内容，早于常规页面挂载。未改共享诊断工具，也未用这张图判定数据绑定。
保留实际 1300×900 窗口及默认分批加载，导航并滚动至该卡片，选择器高度由 4 变为 32 DIP。
Ocean、Sunset、Aurora、Forest、Ember、Nebula 再回到 Ocean 共 7 次检查，均有 6 个选项，标题和三个颜色与选中预设一致。

`--leak-check 3` 进入并退出页面三次，强制回收后旧页面存活 0 个。
`--native-motion` 的 `beam` 和 `beam-offscreen` 两个批次因窗口失去激活被拒收，各 0 份有效性能样本。
另用功能驱动导航到同一原生 WorkspaceWindow，不改变控件可见性。首个 360×160 DIP 的 Presenter
在 1011×859 DIP 视口内、滚至视口外、回到原位时，Y 坐标分别为 291、−1552.5、291。
三次各观察 1.2 秒，进度事件为 27、0、20 次，动画样式为 1、0、1。后两次窗口均未激活。
该对照只验证视口启停，不作为前台性能数据。

## 性能对照

`perf` 在 .NET 10 Debug、Skia 和同一 300×142 DIP 控件上运行。预热后每进程每项测 5 批，
每批 7,200 次路径采样、720 次绘制、1,000 次色标增删或 400 次实例构造。取批次中位数，
原版 A 与候选 B 按 AB、BA、AB、BA、AB 交替，取各侧 5 个独立进程的中位数。
分配使用当前线程分配计数。机器并发负载高，使用 macOS 当前线程 CPU 时钟区分计算开销与调度等待。
百分比均按原版与候选之差除以原版计算。

| 场景 | 原版 | 候选 | 绝对减少 | 降幅 |
| --- | ---: | ---: | ---: | ---: |
| 圆角路径采样，BeamSize 56，微秒 CPU | 2.725 | 0.153 | 2.572 | 94.4% |
| 椭圆路径采样，BeamSize 100，微秒 CPU | 3.864 | 0.203 | 3.661 | 94.7% |
| 单色切换并绘制，字节 | 6,376.2 | 760 | 5,616.2 | 88.1% |
| 已有六个色标时增加并移除一个，字节 | 2,112 | 1,128 | 984 | 46.6% |
| 仅构造控件，字节 | 2,163.5 | 1,176 | 987.5 | 45.6% |

以上项目五对均改善。椭圆路径缓存 65 个累计距离，随边界或光束长度变化重新生成。
两类路径采样均无逐点分配。稳态单束和三束每次绘制仍分别分配 360 和 920 字节，含 Skia 绘制上下文。
单束每帧 CPU 从 28.72 到 28.62 微秒，低于 4.10 微秒的中位绝对偏差。三束从 58.09 到 53.90 微秒，
五对均减少，较大一侧中位绝对偏差为 3.00 微秒。墙钟耗时的单束中位数为 541→582 微秒，三束为 649→1,051 微秒，
两项均三对变慢、两对变快。未得到稳定的整帧延迟结论，不据此推断屏幕帧率。

## 发布与交付检查

- 本机旧 SDKROOT 指向已移除的 macOS 26.5，验证命令使用已安装的 27.2 SDK，不改用户配置。并行构建曾出现 MSB4166，改用单节点构建。
- `dotnet build src/AtomUI.Desktop.Controls -f net10.0` 和 `dotnet build tools/performances/AtomUI.GalleryPerformance -f net10.0` 对应的 Debug 产物均成功，0 警告、0 错误。
- 专项宿主复用已构建的项目引用，采用仓库注册目标和原生链接设置，执行 `dotnet publish -c Debug -r osx-arm64 -p:PublishAot=true -p:BuildProjectReferences=false`。实际运行 Mach-O arm64 的 `core` 与 `matrix`，分别通过 64 和 585 项。未发布完整 Gallery。
- `dotnet test tests/AtomUI.Generator.Tests -f net10.0 --filter FullyQualifiedName~ReflectionBoundaryTests` 通过 3 项。未增加私有框架访问、运行时反射或代码绑定。
- `python3 .agents/skills/atomui-control-optimization/scripts/check-member-layout.py --path src/AtomUI.Desktop.Controls/BorderBeam` 检查 8 个文件、3 个控件类型，修正绘制参数字段的分区和相邻性后 0 个问题。检查了静态注册与初始化顺序，实例色标集合保持独立，主题键只在挂树时读取。未拆分控件文件。
- 临时验证属于单控件验收，无新增常驻测试或测试策略改动。仅做模块复验，无全库回归。
- 已停止专项进程并删除临时宿主、脚本、截图、原始采样和专用发布产物。清理后执行
  `python3 scripts/verification/test.py run --scope iterate --path src/AtomUI.Desktop.Controls/BorderBeam`，
  返回 `iteration-passed`，共 1,095.303 秒。Debug 构建 0 警告、0 错误，net10.0 下
  `MigratedFamilyAnalyzerGateTests` 通过 379 项，测试耗时 33.035 秒，无未完成的专项义务。
  检查 5 份文档的 20 个相对链接和 `git diff --check`，均通过。
