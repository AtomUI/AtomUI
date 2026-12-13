# SplitView 重构与验收记录

2026-12-13，方案汇报后用户回复「我同意」。上海时间 15:47:45 从 `release/6.0` 的 `f1cd11592` 创建
`optimize/SplitView` 和工作树 `/Users/chinboy/.codex/worktrees/optimize-SplitView/AtomUI`。
保留原工作区的 Steps 改动。验收汇报后，用户授权提交全部 SplitView 改动、合入 `release/6.0` 并清理对应分支与工作树。

## 设计与复现

[SplitView](../../../src/AtomUI.Desktop.Controls/SplitView/SplitView.cs) 沿用基类的开合、取消、键盘、内容和事件模型。
[默认主题](../../../src/AtomUI.Desktop.Controls/SplitView/Themes/SplitViewTheme.axaml) 使用单一模板。
中心格同时容纳内容和覆盖式面板，紧凑覆盖只为折叠区留出空间。内联面板使用对应边的自动尺寸行或列。
布局按物理边定位，两个内容呈现器各自继承文字方向。公开属性、事件、Token 和命名部件保留。
依赖旧 Grid 坐标、跨度或换边时重建模板的定制需要重新核对。两个内部过渡属性合并为 `PaneTransitions`。

| 操作 | 基线 | 重构后 |
| --- | --- | --- |
| 聚焦面板内的控件，再从左换到右 | 面板根被替换，焦点丢失 | 保留原面板和焦点 |
| 关闭时修改打开时长 | 正在使用的关闭过渡也被替换 | 关闭过渡保持，下一次打开使用新时长 |
| 打开时长设为零 | 仍安装过渡 | 立即到达目标，无过渡。非正时长按此处理 |
| 保持展开并移除、挂回，再点击外部 | 面板不关闭 | 正常关闭，绑定回写，重复挂接无重复开合事件 |

在本地 `/Users/chinboy/Projects/ReferenceProjects/Avalonia` 核对了与 NuGet 包一致的 12.2.1 标签
（`f82550b9c`）。基类在脱离视觉树时取消顶层指针和返回事件监听，同一模板重新挂接时没有对应的恢复入口。
控件用 `UnsafeAccessor` 调用基类的 `InvalidateLightDismissSubscription`，让基类继续管理注册及释放。
升级 Avalonia 时需复核该私有方法和挂接路径。未新增第二套输入监听或反射查找。

## 验收范围

macOS arm64，.NET 10，Debug。沿用[仓库变种清单](../../../tools/performances/AtomUI.GalleryPerformance/DesignLanguageVariants.cs)，
每个风格均覆盖 Light、Dark 与 Normal、Compact 的四种组合。使用真实 AtomUI Window 和控件程序集，未新增 Gallery 页面。

| 设计语言 | 风格 | 变种数 | 四边 × 四模式 × 开合 |
| --- | --- | ---: | ---: |
| AntDesign | Default | 4 | 128 |
| PrimeNG | Aura、Lara、Nora | 12 | 384 |
| Shadcn | Vega、Nova、Maia、Lyra、Mira、Luma、Sera、Rhea | 32 | 1,024 |

保留 420 × 220 和 420 × 260 DIP 宿主、默认 320/48 DIP 长度，核对可见范围、内容占位、分隔线、遮罩、
面板内三处与外部的实际命中。另用 120/32 DIP 检查 RTL 与交互。原版部分 Grid 跨度被截短，默认主题 32 个状态的
实际几何和命中仍正确。原检查仅断言左侧跨度，现有[专项检查](../../../tools/performances/AtomUI.Performance/Suites/SplitView/SplitViewStateVerification.cs)
改读实际面板和内容边界、应用到面板的过渡，移除了对私有属性名称的反射依赖。

切换主题之后立即连续替换窗口内容时，Headless 偶发命中窗口全尺寸背景 Panel。原版和重构版均可观察到，
节点在 SplitView 之外。稳态测试在切换后推进渲染时钟 800 ms，保留原命中坐标和断言。换肤中的逐帧命中仍未定性，
不计入本次修复。产品没有加入延迟或重试。

## 性能

模板数量从 4 降至 1，AXAML 从 449 行降至 141 行。36 处以 TemplatedParent 为源的路径绑定声明已全部移除。
展开长度和紧凑长度使用 TemplateBinding，普通折叠态长度为零。过渡只在加载后的首次有效开合按需建立，
通过 ControlTheme 的 Style Setter 应用。禁用动效、跨轴或脱离时清除。反转时直接调整同一过渡的时长。
第一轮模板合并仍在关闭时重建尺寸路径绑定，动画开合的分配中位数一度升到 5,321 B，最终通过上述直接绑定消除。

[现有场景](../../../tools/performances/AtomUI.Performance/Suites/SplitView/SplitViewScenarios.cs)使用
`AtomUI.Performance --suite splitview --count 60`，前后各三个进程，取各场景中位数。
下表统计创建、模板应用和首次布局，批量场景按整组计。降幅为（基线 − 最终）÷ 基线。
前后机器并发负载不同，耗时仅供参考，不据此推断页面加载或帧率变化。

| 场景 | 耗时 ms，基线 → 最终 | 线程分配 KiB，基线 → 最终 | 分配降幅 |
| --- | ---: | ---: | ---: |
| 左侧覆盖，收起 | 6.710 → 2.623 | 203.4 → 167.2 | 17.8% |
| 左侧覆盖，展开 | 12.115 → 3.330 | 210.6 → 176.8 | 16.0% |
| 左侧紧凑内联，收起 | 15.659 → 4.111 | 209.7 → 175.8 | 16.2% |
| 左侧内联，展开 | 11.477 → 3.897 | 208.2 → 174.8 | 16.0% |
| 右侧紧凑覆盖，展开 | 7.522 → 4.271 | 211.5 → 178.0 | 15.8% |
| 顶部覆盖，展开 | 7.413 → 3.232 | 206.6 → 176.2 | 14.7% |
| 底部覆盖，展开 | 9.914 → 4.538 | 208.3 → 177.8 | 14.6% |
| 禁用动效，展开 | 9.048 → 3.123 | 210.3 → 176.6 | 16.0% |
| 八个收起实例 | 61.904 → 25.438 | 1,725.1 → 1,460.2 | 15.4% |

临时驱动在已加载控件上重复操作，按当前线程分配计数取三轮中位数。开合样本在每次操作后推进渲染，
测量属性写入和布局，每轮 200 次。换边和时长样本每轮 400 次，依次切换四边，随后交替写入 200/201 ms。
基线换边分配随轮次从约 1.13 MB 增至 4.25 MB，表中的换边数据仅代表该连续压力场景。

| 每次操作 | 基线 B | 最终 B | 分配降幅 |
| --- | ---: | ---: | ---: |
| 开合，启用动效 | 5,099 | 3,301 | 35.3% |
| 开合，禁用动效 | 6,806 | 5,706 | 16.2% |
| 连续换边 | 2,688,564 | 2,390 | 99.9% |
| 修改打开时长 | 2,696 | 80 | 97.0% |

## 验证结果

原始 774 项检查中有 5 项失败，分别为换边后的面板身份、焦点、另一侧时长变更、零时长和重新挂载后的外部关闭。
修改后同一组检查全部通过。最终 Headless 驱动在 1,536 个状态和交互流程上共执行 17,220 个断言，失败 0。
验证包含实际主题身份、状态切换、事件取消、Esc、双向绑定、显式覆盖与清除、模板和内容替换、重复挂载与回收。
在同一实例上采样快速反转，宽度从 118 DIP 反向降至 0，没有先跳到 320 DIP。
现有 `AtomUI.Performance --verify-splitview-states` 通过。

临时验收程序以 `dotnet publish -c Debug -r osx-arm64 -p:PublishAot=true` 发布，使用与最终控件构建一致的 DLL。
本机默认 SDK 的链接器不识别部分架构标记，本次进程选用 Xcode 自带的 macOS 26.5 SDK 后发布成功，未更改系统设置。
实际执行 NativeAOT 二进制的 613 项交互和生命周期断言，失败 0，覆盖私有方法调用、重挂载和跨轴过渡。
该证据限于本次 SplitView 宿主。

原生截图采用 macOS `screencapture -l`，窗口 540 × 510 DIP，缩放 2。每次验证均确认相同状态两帧相同，
移动 1 DIP 产生差异，恢复后与原图一致。对 48 个变种分别采集展开的 CompactOverlay，面板长 160 DIP，
浅色普通、浅色紧凑、深色普通、深色紧凑分别采左、右、上、下。每个变种对照其实际 Token 验证背景、
边线和遮罩，240 项检查通过。基线与最终版本 48 对图的 SplitView 区域逐像素相同，44 对整窗相同。
另外 4 对差异局限在 macOS 标题栏（物理像素 y=28–54），涉及 AntDesign 浅色普通和
PrimeNG Aura、Shadcn Luma、Shadcn Rhea 的浅色紧凑。已人工复核三种设计语言的关键帧。

## 清理和模块检查

已关闭临时宿主，删除临时程序、专项用例、截图、采样输出和发布目录。保留现有性能工具的验证更新，
没有新增常驻单测。成员布局审查覆盖 `src/AtomUI.Desktop.Controls/SplitView` 下 2 个 C# 文件、1 个控件，
0 个问题。公共属性注册顺序不变，两个内部只读属性各自使用实例字段。控件及专项检查目录注释违规为 0。
`git diff --check` 通过。

```sh
python3 scripts/verification/test.py run --scope iterate --path src/AtomUI.Desktop.Controls/SplitView --path tools/performances/AtomUI.Performance/Suites/SplitView
```

清理后模块构建成功，`MigratedFamilyAnalyzerGateTests` 通过 385/385，错误列表为空。最终控件程序集 SHA-256
以 `0f968e177ada76e9` 开头，与验收版本一致。再次执行 `--verify-splitview-states` 通过。
统一入口退出码 2，唯一待登记项为 `performance`。[验证策略](../../../scripts/verification/test-policy.json)
未给通用性能项注册自动验收命令，故报告仍为 `pending`。上文记录了实际完成的基线与最终版本三轮专项结果。
未运行全仓回归。
