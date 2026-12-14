# ProgressBar 家族重构与验收

2026-12-14 上海时间 11:40，用户审阅方案并回复“我同意”后，从本地 `release/6.0` 的 `1f556d405`
创建 `optimize/ProgressBar` 与 `/Users/chinboy/.codex/worktrees/optimize-ProgressBar/AtomUI`。
范围为线形、分步、圆环、仪表盘、相关主题、Gallery、文档及既有测量工具。独立 Splash 和通知进度控件不在范围内。
用户审查后授权提交本次全部改动、线性合入 `release/6.0`，主线验证通过后清理分支和工作树。
提交前将开发分支快进至主线 `0cd9b69df`，核对控件与示例差异未变，再校正与实现不符的注释。

[迁移说明](../../controls/desktop/feedback/progress-bar/changelog.md)记录删除的属性、计算结果只读化、集合通知和子类变更。
[实现](../../controls/desktop/feedback/progress-bar/implementation.md)说明状态优先级与模板生命周期。
未增加新的文件分层、运行时反射或全局主题规则。
本地核对 Avalonia 源码 `/Users/chinboy/Projects/ReferenceProjects/Avalonia` 的 `12.2.1` 标签
（`f82550b9`），包括根模板移除和 `ObjectConverters.Equal`。

## 行为和生命周期

macOS arm64，.NET SDK 11.0.100，net10.0 Release。复用 `AtomUI.Performance --verify-progressbar-states`。
原有工具报告 10 项失败，其中 9 项检查静态模板内图标呈现器的创建或销毁，1 项读取
未赋值的 Canvas.Left。工具改为验证结果图标是否实际显示、退出结果后图标是否解除父子关系、
标签换算到进度条坐标系后是否位于填充区中心，并执行真正的模板移除与重套。最终工具通过。

临时验收使用同一个 AtomUI 窗口驱动，引用工作树中的控件与三种取值包。首轮 37 项通过、15 项失败。
删除重复属性后改用单一入口验证覆盖与清除。修正了一个中途错误预期，圆环明确关闭百分比后应在退出未知模式时保持隐藏。
补充场景复现另 5 项失败。最终行为及交互断言 191 项通过。

| 场景 | 复现与结果 |
| --- | --- |
| 非零最小值与跨零范围 | 原版 20–120 在 20 未标记空轨，−20–20 在 0 被标为零。现在分别为 0% 与 50%，等端点为完成。 |
| 成功段 | 300 DIP 轨道中，25% 进度、80% 阈值曾绘制 240 DIP 成功段。现在与填充同为 75 DIP。十格进度的成功段随阈值、进度和范围变化，未知模式隐藏。 |
| 仪表盘 | 固定 50% 改缺口后路径宽为 112，重新赋值才变成 56。现在直接为 56。四向缺口保持物理方向。 |
| 尺寸和内容 | 圆环、分步显式改厚度后仍为 8，现分别为 17 和 22。分步在默认信息关闭时增加 73 DIP 内容，原宽度保持 94，现按内容预留。未知模式不再多留 8 DIP。 |
| 绑定 | 原版清空轨道颜色会丢失原画刷，内嵌标签颜色与圆形百分比开关会被回写。现由主题提供默认值并尊重显式设置。覆盖可观察列表增删、移动、替换、清空和换源。 |
| 模板与活动源 | 除控件字段外，堆根还显示控件 Classes 经 StyleClassActivator、StyleInstance 和图标呈现器持有旧模板。改用模板绑定后，排空渲染队列并回收，四个旧根弱引用失效。仅排空 Dispatcher 不足以判断渲染对象回收。 |
| 挂载与复用 | 离树期间切换方向后伪类同步。未知进度播放期间不改业务值，验证暂停、隐藏祖先、恢复、离树和重挂。活动实例只有一份活动源订阅，离树为零。外部保留画刷列表时旧分步控件可回收。 |
| 消费端 | 用内存文件与本地模拟传输检查 Upload 的未知进度、45% 和成功。AXAML 专用语义样式命中四个控件的 8 个轨道目标，含 5 个动态矩形。另对 15 种非根部件专用样式检查 23 项，全部通过。 |

## 设计语言和视觉

复用 `AtomUI.GalleryPerformance/DesignLanguageVariants.cs` 的真实请求，沿用同一批实例依次切换样式。
Ant Design 默认，PrimeNG 的 Aura、Lara、Nora，Shadcn 的 Vega、Nova、Maia、Lyra、Mira、Luma、Sera、Rhea，
逐项交叉浅色与深色、标准与紧凑。48 组 × 4 种控件共 192 个基础组合。核对主题身份、尺寸、画刷、百分比、图标、
禁用和未知状态，以及 Skia 离屏填充像素。追加七种 Shadcn 中性色、三种语言的品牌色设置与恢复。
合计 2,094 项断言通过。禁用底色有时与普通轨道相同，按有效禁用 Token 校验。
显式改变品牌种子时，线形 PrimeNG 随主色变化，Ant Design 的信息色和 Shadcn 的中性色按现有各自的规则取值。
Shadcn 分步和圆形仍遵守取值包的协调规则，未强制套用线形的专属取值。

原生窗口 440 × 475 DIP、2 倍缩放，进程 59863、窗口 3307，工作树 Release 程序集 SHA-256 与执行副本一致。
原生截图同状态差异 0，移动 1 DIP 后差异 14,203 像素，恢复后差异 0。按每通道容差 8 采样进度色，
结合状态断言和关键画面人工检查。Ant Design 浅色和深色、PrimeNG Lara 深色紧凑、Shadcn Sera 浅色标准、
切回 Ant Design 浅色，线形目标色像素分别为 4,772、4,772、11,968、1,228、4,772。两帧未知进度差异
24,258 像素，退出后恢复 50%。原生检查 37 项通过。完整矩阵在 JIT 下执行。

Gallery 保持 21 张卡片，修正尺寸示例标题，以 20–120 的四种形态替换重复的竖向分步示例。21 个标题键各不相同。
简中、繁中、英文和巴西葡语各 57 个键，与枚举一致，源文相同。核对专用语义样式及关键 Setter。

## 性能

基线中，四种默认控件均在模板阶段创建两份状态图标并绑定尺寸、颜色，真实 Gallery 页面有 98 个图标。
每次值变化都会让隐藏信息区的普通线形重新测量，连续 200 次更新产生 200 次测量和 149,536 B 当前线程分配。
改动后同序列为 0 次测量和 122,336 B，分配降低 18.2%。确定分步只更新变化的亮格，圆弧按视口及终点复用几何。

`dotnet run -c Release -f net10.0 --no-build --project tools/performances/AtomUI.Performance -- --suite progressbar --count 60`。
工具 Markdown 固定写 Debug，实际运行配置为 Release。首次改后计时与其他构建重叠，存在局部变慢，
因此追加同参数单独复测，分配以复测列出。降幅按（基线 − 复测）÷ 基线计算。时间列保留两次改后读数，
不把单轮耗时换算为确定的提速。分配量不是常驻内存。

| 场景 | 每根视觉节点 | 每项分配 KB | 分配降幅 | 每项 ms，基线 / 改后 / 复测 |
| --- | ---: | ---: | ---: | ---: |
| Line.Basic | 15.0 → 13.0 | 277.3 → 168.0 | 39.4% | 1.648 / 1.309 / 1.080 |
| Line.NoInfo | 13.0 → 11.0 | 217.4 → 123.0 | 43.4% | 1.227 / 0.829 / 0.689 |
| Line.Completed | 13.0 → 12.0 | 235.4 → 193.1 | 18.0% | 1.428 / 1.739 / 1.081 |
| Line.Exception | 13.0 → 12.0 | 235.3 → 193.4 | 17.8% | 1.551 / 1.632 / 1.051 |
| Line.InnerPositions | 46.0 → 40.0 | 808.7 → 516.2 | 36.2% | 6.148 / 4.181 / 3.813 |
| Steps.Basic | 20.0 → 18.0 | 349.3 → 235.8 | 32.5% | 1.850 / 2.404 / 1.401 |
| Steps.Vertical | 22.0 → 20.0 | 359.1 → 250.2 | 30.3% | 1.123 / 1.938 / 0.994 |
| Circle.Basic | 15.0 → 13.0 | 226.5 → 152.3 | 32.8% | 0.731 / 1.042 / 0.636 |
| Circle.Steps | 15.0 → 11.0 | 237.2 → 136.4 | 42.5% | 0.814 / 0.869 / 0.443 |
| Dashboard.Basic | 15.0 → 13.0 | 226.8 → 151.2 | 33.3% | 0.570 / 0.882 / 0.572 |
| Dashboard.Steps | 15.0 → 11.0 | 237.8 → 135.5 | 43.0% | 0.652 / 0.557 / 0.426 |
| GalleryShape.ProgressBarShowCase | 1916.0 → 1702.0 | 33078.7 → 23641.4 | 28.5% | 113.229 / 180.668 / 78.634 |

`AtomUI.GalleryPerformance --showcase progressbar --cold-iterations 10 --warmup 5 --iterations 30 --timeout-ms 30000`。
实际 Gallery 在 Headless、1300 × 900 下从概览侧栏导航，冷样本各自使用新进程。改后页面含新的示例和标题。
两批页面进入的视觉节点为 1,282 和 1,236，图标为 98 和 52。

| 场景 | 原版均值 / 中位数 / P95，ms | 改后均值 / 中位数 / P95，ms | 平均分配 KB |
| --- | --- | --- | --- |
| 首次 | 1698.60 / 1378.76 / 2980.23 | 1667.27 / 1745.17 / 1948.03 | 180869.99 → 166532.12 |
| 重复 | 558.05 / 413.48 / 1153.36 | 317.77 / 299.32 / 401.09 | 180022.61 → 165470.78 |

重复进入的中位数降低 27.6%，分配降低 8.1%。首次进入的中位数升高 26.6%，均值和 P95 下降。
主机负载存在波动，不能据此认定冷启动变快。

相同参数复测，首次的均值 / 中位数 / P95 为 2464.50 / 2241.02 / 4069.13 ms，重复为
457.31 / 407.10 / 889.39 ms。分配分别为 166,540.30 和 165,472.59 KB。两次改后重复进入中位数降幅为
27.6% 和 1.5%，绝对耗时随系统负载波动。

为区分冷启动变化和测量时段差异，在获准工作树内保存 Release 改版二进制，临时还原进度控件和示例至基线，
以同一 SDK 和目标生成原版的三个程序集。恢复改动后，24 个输入文件的二进制差异 SHA-256 与测试前一致。
用同一 GalleryPerformance 程序的 `--cold-child --showcase progressbar` 交替运行两版，各 10 次，
奇数轮先原版，偶数轮先改版。20 次均使用侧栏点击，节点数分别为 1,282 与 1,236，与各自完整测量相同。

| 交替冷启动 | 原版 | 改版 |
| --- | ---: | ---: |
| 均值 ms | 2836.39 | 2966.34 |
| 中位数 ms | 2473.59 | 2026.90 |
| 分配区间 KB | 180820.0–180885.2 | 166479.1–166550.1 |

10 对中 6 对改版较快，按对计算的耗时差中位数为 −79.09 ms。不同批次的计时方向不一致，
没有证据证明冷启动稳定加速或持续回退。10 对分配均降低约 7.9%。

## 发布与审查

`pwsh -NoLogo -NoProfile -File controlgallery/AtomUIGallery.Desktop/scripts/PublishToLocal.ps1 -publishRootPath <临时目录> -runtime osx-arm64 -buildType Release -publishAot true`
通过输出校验。启动独立 arm64 可执行文件，按进程号 99240 查询到 3463 号窗口，外框为 1302 × 902。
ReactiveUI 23.2.28 和 ReactiveUI.Avalonia 12.0.3 分别报告 IL2104 和 IL3053。该项覆盖发布与启动。
原生脚本与发布程序均已退出。

对 `src/AtomUI.Controls/ProgressBar` 和 `src/AtomUI.Desktop.Controls/ProgressBar` 运行
`check-member-layout.py`，31 个 C# 文件、7 个识别控件，62 项问题降到 0。
复核了注册字段、构造与绑定初始化顺序。共享层 C# 由 6,048 行降至 4,774 行。
两个控件目录与 ProgressBar 性能工具的注释检查为 0 项违规。Gallery 原有 87 项公开声明缺 XML 注释，
新增本地化键已有说明。未增加常驻控件测试。

## 清理后模块验证

临时验收工程、截图、堆快照、对照驱动、成对采样二进制、发布目录和专用进程均已清理。
对照后两份改版控件程序集与原生验收的 SHA-256 一致。执行下列命令，未运行全仓回归。

```sh
export ShouldUnsetParentConfigurationAndPlatform=false
export DOTNET_PROCESSOR_COUNT=4
dotnet test tests/AtomUI.Controls.Tests/AtomUI.Controls.Tests.csproj -c Release --framework net10.0 \
  --filter 'FullyQualifiedName~MotionGateTests' -m:2
python3 scripts/verification/test.py run --scope iterate --configuration Release \
  --path src/AtomUI.Controls/ProgressBar \
  --path src/AtomUI.Desktop.Controls/ProgressBar \
  --path controlgallery/AtomUIGallery/ShowCases/Feedback/ProgressBar \
  --path tools/performances/AtomUI.Performance/Suites/ProgressBar/ProgressBarScenarios.cs \
  --path tools/performances/AtomUI.Performance/Suites/ProgressBar/ProgressBarStateVerification.cs
git diff --check
```

MotionGate 13 项通过。清理后模块验证的 Release 构建为 0 警告、0 错误。Shadcn 47 项、生成器 385 项、
Gallery 42 项全部通过，共 474 项，最后一轮耗时 323.853 秒。两次执行同一模块检查只统计一次。
另计 MotionGate 共 487 项。`git diff --check` 通过。

验证器退出码为 2，状态 `pending`。唯一待登记项是修改测量工具触发的通用 `performance`。
[专项策略](../../../scripts/verification/test-policy.json) 没有为该项登记 verifier，
[运行器](../../../scripts/verification/affected/runner.py) 只接收策略登记的完整命令。
按[专项义务说明](../../engineering/workflows/affected-verification.md)单列上面的实测对照数据，未更改验证策略。
