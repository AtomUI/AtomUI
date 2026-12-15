# GroupBox 桌面控件优化与验收

2026-12-15，上海时间。方案汇报后，用户回复「我同意」，授权从本地 `release/6.0` 的 `5fa133024`
创建 `optimize/GroupBox` 和独立 worktree `/Users/chinboy/.codex/worktrees/optimize-GroupBox/AtomUI`。
14:29 创建。范围为桌面 GroupBox、模板、示例及其四种界面语言、控件文档和原有专项工具。
[变更记录](../../controls/desktop/data-display/group-box/changelog.md)列出自定义模板和内容间距迁移方式。
本轮没有为其他控件创建抽象、拆分主类或变更三套语言的取值公式。七个标题属性与五个组件 Token 保持原名和类型。

## 复现和修复

macOS arm64，.NET SDK 10.0.403，Release、net10.0。核对本地
`/Users/chinboy/Projects/ReferenceProjects/Avalonia` 的 12.2.1 标签。
在系统临时目录用一个参数化驱动引用本工作区及三个语言包，使用 AtomUI 窗口。
以相同驱动运行 `dotnet Driver.dll test life`，基线 25 项中失败 15 项，修复后 25 项通过。

| 场景 | 原实现 | 新实现 |
| --- | --- | --- |
| 400 DIP 宽、27 DIP 高子控件，外边距 11,13,17,19 | 高度从 70 增至 134 | 增至 102，标题和内容在组内的位置不变 |
| 动态改边框为 4,5,6,7 | 仍为 70 | 高度增至 80，边框预留跟随模板布局 |
| 400 × 112，44 × 27 的内容右下对齐 | 左上坐标 (178,55) | (347,76)，两轴各预留 8 DIP 内边距和 1 DIP 边框 |
| 宽度 160，标题为 90 个 M | 文字宽 1,098，越过右边界 | 图标先测，文字在可用宽度内省略 |
| 清空标题、添加图标、重新输入文字 | 空行仍占位，仅图标时有 4 DIP 多余间距 | 空行收起，纯图标居于缺口内，文字恢复后间距恢复 |
| 查询和修改标题 | 自动化角色 None，无默认名称 | Group，完整标题可更新，显式名称或关联标签优先 |
| 空模板或无标题部件的替换模板 | 仍绘制旧框，旧标题存活 | 不绘制旧框，清空与重套后旧标题均可回收 |
| 显式 BackgroundSizing 外缘 | 仍按内缘绘制 | 按选择的范围绘制 |

固定尺寸切换左右位置曾观察到标题移动而控件绘制次数仍为 1。仅计数受调度时机影响。
原生窗口另外检查旧缺口闭合、新缺口无穿线。新实现监听实际标题块的排列边界和可见性变化。

**回收路径。** 堆转储显示原有属性选择器通过分组的属性观察源保留已卸载的标题。
仅停止注册内容呈现器不能释放订阅。使用已有框架适配器清理旧模板的标题主题后，仍需在内置模板根移除时
将最后注册的正文呈现器从旧面板断开。基类的 `Presenter` 仍保留该呈现器本身，下一次注册时替换。
清理后复核剩余引用，发现测试栈持有 9 条标题和文字引用。将前置操作移入独立方法，退出该方法再回收，
同一断言在原版仍失败。补测三轮带图标和数据模板的清空、恢复、脱离、重挂，旧标题、文字和呈现图标的节点均可回收。

## 主题与界面

`test life more matrix` 复用 Gallery 的 48 组定义，另测命名主题 Daybreak Blue 的四种组合。
每组检查主题身份、亮暗、密度、Token、常驻部件、正文对齐、标题位置和缺口。
额外验证嵌套、双向位置、内容焦点和禁用、透明与半透明画刷、局部资源覆盖与清除。
另用 AXAML 应用四个专用 Style 并断言实际命中与覆盖值。

- Gallery 用 `--showcase groupbox` 经侧栏导航。用 `--audit --audit-showcases groupbox --snapshot-dir` 复看
  1300 × 2080 的 Headless Skia 页面，6 张卡片包含 16 个分组。旧版 14 个分组、429 个视觉节点，新版 16 个分组、419 个节点。
  内容数量和机器负载有差异，页面计时不作提速依据。
- `--audit --audit-showcases groupbox --leak-check 3` 离开后旧页面存活 0/3。
  从编译后的源码提供器读取 6 组示例，各有 1、1、3、4、3、4 个分组，核对新增图标和语义样式。
  四份 XLIFF 各 30 个键，源文一致。未手动操作源码抽屉。
- 原版 `--verify-groupbox-states` 的 5 条失败要求删除、重建图标呈现器，与静态单部件契约冲突。
  专项改为检查原呈现器隐藏时无占位、替换和清空时释放旧图标、重新显示时复用。
  同一版专项工具对重构前和最终控件都通过，工具修订没有当作产品修复计入。

| 语言 | 样式及命名主题 | JIT | NativeAOT | 原生窗口 |
| --- | --- | ---: | ---: | ---: |
| Ant Design | Default、Daybreak Blue | 8/8 | 8/8 | 8/8 |
| PrimeNG | Aura、Lara、Nora | 12/12 | 12/12 | 12/12 |
| Shadcn | Vega、Nova、Maia、Lyra、Mira、Luma、Sera、Rhea | 32/32 | 32/32 | 32/32 |

三条路径的 52 种组合分别全部提交成功。JIT 和 macOS arm64 NativeAOT 各通过 3,677 项检查。
发布命令为 `dotnet publish Driver.csproj -c Release -r osx-arm64 -p:PublishAot=true -p:BuildProjectReferences=false`，
链接时显式指定 Command Line Tools 的 SDKROOT 和 SysRoot。第一次链接未找到 libdl，指定已安装的 SDK 后
复用目标文件成功。标题布局最终调整后重新发布并运行。发布输入、JIT 和工作区的桌面控件程序集 SHA-256
均以 `71bced0618e6fcd4` 开头。

原生验收使用 560 × 620 DIP 的 AtomUI 窗口，2× 缩放，以 `screencapture -l` 采集本窗口并复核关键帧。
早期采样因失焦导致标题栏改变，改为每帧激活并等稳定。最终同状态、偏移 1 DIP、恢复的像素差为
0、38,266、0。52 组共通过 4,581 项检查。查看了标题从左到右、Nora 深色紧凑和 Luma 浅色紧凑等画面。
组内文字在 19 DIP 粗体下的自然宽度为 392 DIP，容器宽度 425 时实际文字空间只有 363 DIP，
此时仍须省略。回到 510 时文字恢复完整。复核用实际字宽和排列空间判定省略，避免用控件总宽度替代可用宽度。

## 性能对照

`AtomUI.Performance --suite groupbox --count 60` 按工具原顺序预热，每场景每批 60 个根。
同一套工具和依赖，A 为基线，B 为最终版本，按 AB、BA、AB、BA、AB 交替启动独立进程。
表中分配为每根 UI 线程分配的五轮中位数，计时包含创建、窗口挂载和布局。

| 场景 | 分配 B/根，前 → 后 | 降幅 | 视觉节点/根 | 耗时中位数 ms/根，前 → 后 |
| --- | ---: | ---: | ---: | ---: |
| 基础 | 143,645 → 131,308 | 8.6% | 11 → 9 | 0.75 → 0.72 |
| 无标题 | 128,409 → 112,501 | 12.4% | 11 → 9 | 0.66 → 0.59 |
| 带图标 | 179,742 → 167,867 | 6.6% | 12 → 10 | 0.91 → 0.84 |
| 居中 | 142,957 → 129,326 | 9.5% | 11 → 9 | 0.74 → 0.71 |
| 靠右 | 142,927 → 129,278 | 9.5% | 11 → 9 | 0.82 → 0.69 |
| 自定义字形 | 144,109 → 130,497 | 9.4% | 11 → 9 | 0.76 → 0.85 |
| 模拟 Gallery 组合 | 1,398,148 → 1,277,954 | 8.6% | 103 → 85 | 9.05 → 7.94 |

临时驱动额外测量 390 × 110 DIP 的标题和正文。每个场景预热 180 次后记录 600 次，
位置按三档轮换，宽度在 390 至 395 之间轮换。计时到同步布局和绘图命令记录结束，不含合成上屏。
下表给出五轮中位数和各轮 P95 的中位数。

| 场景 | 分配 B/次，前 → 后 | 中位耗时 μs，前 → 后 | P95 μs，前 → 后 |
| --- | ---: | ---: | ---: |
| 不变重绘 | 3,816 → 3,816 | 5.7 → 7.0 | 6.9 → 7.7 |
| 移动标题 | 9,853 → 5,109 | 68.1 → 42.5 | 88.3 → 47.7 |
| 连续调宽 | 12,954 → 9,919 | 135.6 → 161.5 | 192.5 → 199.8 |

标题移动减少 4,744 B（48.1%）和 25.6 μs（37.6%），五轮同向。连续调宽减少 3,035 B（23.4%）。
中间版本用普通 DockPanel 约束文字，调宽时布局分配约 6,326 B，五轮耗时均高于对照。
内部 `GroupBoxHeaderPanel` 只改测量宽度，保留 DockPanel 在排列时分配剩余宽度，
同一布局分配降至 3,746 B。调整前后 Gallery 快照逐字节相同。

**耗时风险。** 七个场景的分配在每一对中均下降。自定义字形的创建耗时五对有四对上升，
中位数增加约 0.09 ms。不变重绘耗时中位数增加 1.3 μs。调宽时原版中位数分布在 133.1 至 182.1 μs，
新版在 122.2 至 168.4 μs，最终三对更快、两对更慢，两侧中位数之差为 +25.9 μs。
测量在共享开发机上进行，不能从这些计时推断全部场景提速。

基础场景的中间版本在原顺序短测中出现 0.80 → 1.15 ms 的差异。增加预热后仍有分层编译和 GC 波动，
单独关闭分层编译的诊断也未证明差异仅由 JIT 引起。改为左对齐默认 Setter，保留居中和右对齐的条件选择器，
省去原有左对齐的两组属性条件。图标画刷、尺寸和间距只在需要时读取。
基础场景每根分配从中间版本约 136,037 B 降至 133,504 B，再降至 131,308 B。

**持续挂载。** 复用性能工具的原始创建、预热和测量方法。各进程按原顺序预热全部场景，
保留首批基础场景后再预热 76 批，记录后续 20 批。五对进程，每版合计 100 批、6,000 个分组。
每批 60 个分组，按每个分组折算。最终分配中位数从 138.00 降至 124.91 KiB。
耗时中位数从 0.1654 增至 0.1821 ms，五对均上升，P95 从 0.2075 增至 0.2226 ms。
包含回收、树统计与释放的整个测量方法的线程 CPU 时间中位数从 0.4799 降至 0.4386 ms，
这个口径比创建计时更宽。持续挂载多出的 16.7 μs 尚未归因。

## 验证范围和测试处置

未新增常驻控件单测。现有性能工具保留真实图标契约检查。成员布局检查覆盖控件目录、性能套件目录和
Gallery GroupBox 目录，8 个 C# 文件、1 个属性注册控件，零问题。七个属性的初始化顺序不变。
改动文件的注释检查、文档相对链接和 `git diff --check` 通过。未改动的 Gallery 页面后台和 ViewModel
仍有 7 条既有 XML 注释缺项。未执行全仓回归、独立语言包集成测试或其他平台发布。

系统临时目录下的驱动、对照程序集、NativeAOT 产物、堆转储、截图和原始样本已清理，
专项进程已退出。清理后执行下列模块验证。

```sh
ShouldUnsetParentConfigurationAndPlatform=false python3 scripts/verification/test.py run --scope iterate --configuration Release \
  --path src/AtomUI.Desktop.Controls/GroupBox \
  --path controlgallery/AtomUIGallery/ShowCases/DataDisplay/GroupBox \
  --path tools/performances/AtomUI.Performance/Suites/GroupBox/GroupBoxStateVerification.cs \
  --path tools/performances/README.md \
  --include-test tests/AtomUI.Generator.Tests/BuildInfrastructure/ReflectionBoundaryTests.cs \
  --include-test tests/AtomUI.Generator.Tests/ThemeAssets/MigratedFamilyAnalyzerGateTests.cs
```

Release 构建成功。生成器及反射边界 382 项、Gallery 42 项，共 424 项通过，耗时 109.741 秒。
清理后再次运行 `dotnet .artifacts/bin/Release/net10.0/AtomUI.Performance.dll --verify-groupbox-states` 通过。

### GroupBox 性能回执

首次验收的退出码为 2，唯一待办是 `performance`。当时 GroupBox 状态检查与共用 README 的改动
缺少专用核验入口。上面的五轮独立实测用于分析性能，自动回执另由[配对验证器](../../engineering/workflows/affected-verification.md#通用性能对照)签发。

`performance-groupbox` 固定重构前的 `5fa133024`，同一宿主和依赖分别加载历史控件与候选控件。
按原顺序运行全部 7 个场景，每轮每侧 60 份，共三轮。分别校验新旧节点数、分配、耗时和候选状态。
共享说明只匹配 `Suites/GroupBox/` 这一条描述的独立变更。策略测试覆盖其他套件、混合编辑、
未登记文件以及合入后按相同路径复核的情况。

代码和文档定稿后，在同一环境依次执行以下命令。验证器将原始轮次、配置与源码指纹记入
`.artifacts/verification/specialist.json`，模块验证结果见 `.artifacts/verification/latest.json`。
修改已登记输入、其他源码或文档后，须重新核对回执。

```sh
export ShouldUnsetParentConfigurationAndPlatform=false
python3 scripts/verification/test.py check --id performance-groupbox --configuration Release -- python3 scripts/verification/performance/verify_groupbox.py
python3 scripts/verification/test.py run --scope iterate --configuration Release \
  --path src/AtomUI.Desktop.Controls/GroupBox \
  --path controlgallery/AtomUIGallery/ShowCases/DataDisplay/GroupBox \
  --path tools/performances/AtomUI.Performance/Suites/GroupBox/GroupBoxStateVerification.cs \
  --path tools/performances/README.md \
  --path scripts/verification/affected/planner.py \
  --path scripts/verification/test-policy.json \
  --path scripts/verification/performance/verify_groupbox.py \
  --path scripts/verification/tests/test_policy_contracts.py \
  --include-test tests/AtomUI.Generator.Tests/BuildInfrastructure/ReflectionBoundaryTests.cs \
  --include-test tests/AtomUI.Generator.Tests/ThemeAssets/MigratedFamilyAnalyzerGateTests.cs
```

分支和独立工作区保留待审查。未提交、合并或推送，合并后验证与分支清理尚未执行。
