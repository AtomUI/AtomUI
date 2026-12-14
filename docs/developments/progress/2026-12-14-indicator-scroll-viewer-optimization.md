# IndicatorScrollViewer 重构与验收

2026-12-14 14:22（UTC+8），用户审阅方案并回复“我同意”后，从本地 `release/6.0` 的
`1014db897` 创建 `optimize/IndicatorScrollViewer` 和
`/Users/chinboy/.codex/worktrees/optimize-IndicatorScrollViewer/AtomUI`。允许内部不兼容重构。
复现禁用轴仍可滚动后，用户另行同意修复共享呈现器并验证三条路径。

## 交互与模板

- 指示器仍在内容右侧占位，位置和粗细不随悬停改变。自动隐藏开启时，指针在控件上或拖动期间可见。
  关闭时保持显示，滚动条自身能否出现仍由 `VerticalScrollBarVisibility` 与可滚动范围决定。
- 删除 `IndicatorScrollBar` 和 `IndicatorScrollBarThumb` 及其类型键主题。专用样式改为
  `IndicatorScrollViewer` 的局部资源，使用桌面 `ScrollBar` 和 Avalonia `Thumb`。
  需要定位模板部件时使用 `PART_VerticalScrollBar`、`PART_Track`、`PART_Thumb`。
  生成清单中的指示器主题资产从 3 个降到 1 个，保留对 ScrollViewer Token 的依赖。
- 纵向条统一负责透明度与滑块颜色过渡。控件没有独立 Token 身份，使用 `ScrollViewerTokens.Identity`
  解析动效时长。轨道宽度和滑块最小高度同源，滑块横向铺满轨道。未增加公开 API、状态字段、手动订阅或计时器。
- `ScrollViewportPresenter` 在向 Viewer 发布物理范围前限定禁用轴，保留另一轴的真实范围。
  空内容仍走原来的归零路径，逻辑滚动子控件仍提供自己的度量。复用已有的 `set_Extent` 访问器。
  核对本地 `/Users/chinboy/Projects/ReferenceProjects/Avalonia` 的 `12.2.1` 标签，
  升级时复核 `ScrollContentPresenter` 用子元素 Bounds 计算 Extent 和通知 Viewer 的时机。

## 同场景前后对照

在同一工作树先后构建两个 Release 版本，使用临时工程直接实例化内部控件，宿主为 AtomUI Window。
macOS arm64、.NET 10、Skia Headless。通过临时程序的 `matrix`、`probe`、`gutter`、`tokens`、
`more`、`disabled`、`logical`、`events`、`life` 参数分别运行。总计 1,038 项断言，基线失败 179 项，
新版全部通过。失败数包含同一原因在各变体和路径的重复验证。

| 场景 | 基线 | 新版 |
| --- | --- | --- |
| 260 × 120 容器、900 高内容，关闭自动隐藏并移出 | 条已展开，Viewer 未展开，透明度 0 | 两者展开，透明度 1，视口 258 × 120 |
| 2 DIP 空轨道，指针位于窗口坐标 (359, 214) | 命中窗口 Panel，指示器消失，滚轮失效 | 命中条内 Border，悬停与滚轮有效 |
| 禁用嵌套滚动链，内层到底，指针在空轨道 | 外层偏移增加 50 | 外层保持 0 |
| 显式关闭动效后覆盖并移除颜色资源 | 滑块背景仍有过渡 | 立即应用并恢复颜色 |
| 局部覆盖 ScrollViewer 动效时长为 617 ms | 透明度和背景仍用 200 ms | 两者均为 617 ms，作用域整体覆盖 428 ms 也生效 |
| 640 × 900 固定内容，先滚动 50，再从 Hidden 切换为 Disabled | 禁用轴偏移仍为 50，回到顶部后滚轮还能移动 | 偏移与上限均为 0，启用的横轴仍可滚动 |
| 禁用横轴，连续滚动纵轴四次 | 横向可滚动范围为 382 | Viewer 仅报告纵向偏移变化，横向范围保持 0 |

单独将空轨道 Border 设为透明背景，命中、悬停和滚轮三项从全部失败变为全部通过。保留此输入区域。
验证 Indicator、桌面 ScrollViewer 和 Avalonia ScrollViewer 的 AtomUI 主题三条路径，覆盖双轴禁用、
重新启用、逻辑范围仅剩一项、逻辑内容切回物理内容。另测行左中右命中、键盘翻页、触控和惯性开关、
延迟拖动、拖出后释放、失捕、替换模板、清空及替换内容、1× 与 2× 缩放和滚动链开关。
8 轮挂载、卸载、重挂后，Viewer、Presenter、滚动条和滑块的 32 个弱引用全部释放。

## 设计语言及渲染

复用 Gallery 的 `DesignLanguageVariants.All`，在同一窗口依次应用各组合，核对实际生效的语言、风格、
明暗和密度。每组均测自动隐藏开关，验证视口、滑块几何、圆角、背景、悬停、滚轮、拖出和释放。
矩阵关闭动效以便同步检查端点，动效开关、过渡时长和默认动效下的实窗另测。

| 设计语言 | 风格 | 浅色及深色 × 常规及紧凑 | 基础场景 |
| --- | --- | ---: | ---: |
| Ant Design | Default | 4 | 8 |
| PrimeNG | Aura、Lara、Nora | 12 | 24 |
| Shadcn | Vega、Nova、Maia、Lyra、Mira、Luma、Sera、Rhea | 32 | 64 |

矩阵 912 项断言通过，96 份悬停画面逐组对比 260 × 120 区域，像素摘要全部一致。
局部覆盖 `ThumbBg`、`LiteModeThumbThickness` 和 `IndicatorThumbCornerRadius`，
分别改变 32、66、4 个像素，移除后均回到原图。

macOS 原生窗口使用 NSWindow 编号截取 2× 画面，实际加载程序集 SHA-256 与工作树构建输出相同。
丢弃标题栏激活状态变化的采样。最终采样中窗口保持未激活，同态差 0 像素，平移 1 DIP 后差 136 像素，
还原后差 0。Ant Design 浅色 → PrimeNG Aura 深色 → Nora 浅色紧凑 → Shadcn Vega、Rhea 深色紧凑
→ Ant Design 浅色，滑块中心像素与 Token 合成结果最大通道差为 0。共 19 项通过，已查看关键帧。
Shadcn 深色沿用半透明配色，在测试背景上滑块较淡。

## 创建、挂载和布局成本

临时程序 `perf` 参数，固定 `DOTNET_TieredCompilation=0`。每场景预热 12 次，连续创建、替换内容并布局
150 次。五对独立进程交错顺序，各列分别取五轮中位数。分配为 UI 线程每次操作的字节数。
变化率按（新版 − 基线）÷ 基线计算。各场景均包含上一实例的卸载成本。

| 260 × 120 视口外框 | 平均耗时 ms | 中位耗时 ms | P95 ms | 分配 B | 分配变化 | 视觉节点 |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| 内容高 900 | 0.2888 → 0.2791 | 0.2108 → 0.1917 | 0.4310 → 0.4679 | 116,281 → 111,168 | −4.4% | 9 → 9 |
| 内容高 90 | 0.1588 → 0.1758 | 0.1218 → 0.1295 | 0.2579 → 0.2838 | 73,519 → 74,837 | +1.8% | 5 → 5 |

有溢出时中位耗时降低 9.1%，P95 增加 8.6%。无溢出时中位耗时增加 6.3%，分配增加 1,318 B。
计时样本有波动。条件启用过渡和重复转发框架已有绑定都没有改善无溢出成本，已撤回。
未发现直接实例化指示器的 Gallery 页面，未测整页导航，不据此推算整页性能或滚动帧率。

## 构建、发布与清理

- Release 控件与性能工具构建 0 错误、0 警告。`AtomUI.Performance --verify-scrollviewer-states` 通过。
- 对 `src/AtomUI.Desktop.Controls/Primitives/IndicatorScrollViewer` 和
  `src/AtomUI.Desktop.Controls/ScrollViewer/ScrollViewportPresenter.cs` 运行成员审查与注释检查。
  两个 C# 文件均无本地 Avalonia 属性注册，审查器的注册控件计数为 0，语法、控制流和注释无违规。
  人工复核构造与初始化顺序，无新增静态初始化、模板事件订阅或动态反射。
- 经 `PublishToLocal.ps1 -runtime osx-arm64 -buildType Release -publishAot true` 发布 Gallery，
  restore 和 NativeAOT 产物检查通过。ReactiveUI 和 ReactiveUI.Avalonia 各报告 IL2104、IL3053。
  启动 Mach-O arm64 产物，10 秒后主窗口为 1300 × 900，运行日志为空。此项验证 Gallery 发布与启动，
  指示器的功能、主题和视觉验收使用 JIT。
- 已停止本次验证进程，删除临时项目、截图、采样和发布目录。没有新增常驻控件测试，未运行全仓回归。
  清理后模块验证使用七个改动的生产文件路径，含删除的旧类型与主题，并追加指示器所在的主题分析门禁。

```sh
opts=()
while IFS= read -r changed; do
    opts+=(--path "$changed")
done < <(git diff HEAD --name-only -- src/AtomUI.Desktop.Controls/Primitives/IndicatorScrollViewer \
    src/AtomUI.Desktop.Controls/ScrollViewer/ScrollViewportPresenter.cs)
ShouldUnsetParentConfigurationAndPlatform=false python3 scripts/verification/test.py run \
    --scope iterate --configuration Release "${opts[@]}" \
    --include-test tests/AtomUI.Generator.Tests/ThemeAssets/MigratedFamilyAnalyzerGateTests.cs
```

验证范围为 `TypeMapIntegrationTests` 和 `MigratedFamilyAnalyzerGateTests` 两个测试类。
首次 437 项通过后，验证器发现运行期间补写了本记录，拒绝为变化后的工作树签发结果。
固定记录后按上面同一命令复验，最终状态、耗时和测试数以本次交付说明及工作树
`.artifacts/verification/latest.json` 为准。
