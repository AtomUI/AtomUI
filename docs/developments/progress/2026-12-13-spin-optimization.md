# Spin 重构与验收记录

2026-12-13，用户在方案汇报后的请求 `call_897f4e4fb9b94ee8b8a1ce037200986c` 回复「我同意」，
授权从本地 `release/6.0` 的 `250fa98ed` 创建 `optimize/Spin` 和独立工作区
`/Users/chinboy/.codex/worktrees/optimize-Spin/AtomUI`。上海时间 18:45:36 创建，原工作区的 SplitButton 改动未参与。
验收后用户授权本地提交、合入 `release/6.0`，并在主线验证后删除分支及对应工作区。

## 原始问题与验证

使用同一套临时 net10.0 驱动、AtomUI Window 和真实模板。对照本地
`/Users/chinboy/Projects/ReferenceProjects/Avalonia` 中 12.2.1 标签 `f82550b9c` 的
`TemplatedControl.ApplyTemplate`、`ContentPresenter` 与 `Layoutable`。完整设计见[实现原理](../../controls/desktop/feedback/spin/implementation.md)。

| 场景 | 原始证据 | 结果 |
| --- | --- | --- |
| `--verify-spin-states` | 19 项失败。固定主色与实际 `#126bee` 不同，错误使用全局键覆盖作用域主色，通过非公开反射设置公开画刷，且要求已卸载实例的私有呈现器字段为空 | 改用有效资源键、公开属性、实际视觉树与窗口帧，专项通过。分别验证停止、重挂、移除旧根与最终回收 |
| 自定义图标 | 17×19 被改成 36×36。切尺寸时绑定外的高度被改写，复用时仍留有 15 DIP 而主题默认 14 DIP | 显式维度、动态绑定、清除与复用均正确。直接子图标和模板根图标均随缺省尺寸缩放 |
| `Custom` 的外层普通样式 | 37/13 被中号分支替换为 22/6.75，清除局部值后仍不恢复 | 指示区域与点直径均恢复为 37/13 |
| 动画运行中清空模板 | 派生动画仍持有已移除目标 | 清空时立即配对停止，重套后使用新目标。启动和停止回调内变更属性均通过 |
| 动态布局取整 | 中间版本关闭取整后 7.5 DIP 仍显示为 8，直到再次改变直径 | 取整开关触发面板重测，立即恢复 7.5，后续 7.75 同步生效 |
| 提示可读性 | 三种设计语言的 Gallery 快照均可见自定义描述与 Alert 正文重叠 | 保留正文，仅该示例开启模糊。自定义图标改用 Spin 主色，语义部件示例仍保留显式配色 |

最初 28 项边界检查中 7 项失败。第一版图标样式跨模板无法命中，三档图标均停在 14 DIP，
移入呈现器的逻辑子树后通过。四点直径绑定从 8 条减少到 1 条，减少 87.5%。
合并前后的 192 组面板与圆点矩形完全一致。运行库 C# 净减 253 行，指示器模板净减 8 行。
增加一个私有枚举区分启停及重入。模板根集合与实例同寿命，活动订阅在脱离时释放，
目标尺寸订阅在停止时释放。未新增动态视觉、反射、公开属性或兼容转发。

## 设计语言、交互与原生画面

复用 [Gallery 变种表](../../../tools/performances/AtomUI.GalleryPerformance/DesignLanguageVariants.cs)。
每个风格分别切换 Light、Dark 与 Normal、Compact 的四种组合，检查实际语言、风格、密度和主题身份。
同一批控件核对四档尺寸、圆点、图标、周期、提示、居中、透明遮罩和带背景的模糊模式。

| 设计语言 | 风格 | 组数 | 每轮检查 |
| --- | --- | ---: | ---: |
| Ant Design | Default | 4 | 112 |
| PrimeNG | Aura、Lara、Nora | 12 | 336 |
| Shadcn | Vega、Nova、Maia、Lyra、Mira、Luma、Sera、Rhea | 32 | 896 |

原版基础矩阵 1,344 项通过。最终 JIT 和 NativeAOT 分别通过 1,344 + 68 = 1,412 项。
扩展检查包括隐藏祖先、前后台、非正周期、关闭界面过渡、重入、六个生成部件样式、
遮罩左中右实际命中和点击恢复、DataGrid、ListView、Mentions、QRCode 和 ImagePreviewer。
外部保留活动源，回收后订阅数为 0，旧指示器、呈现器、图标和面板四个弱引用均失效。
Gallery 整页进出 3 次，旧页存活数 0。整页 Skia 快照覆盖 Ant Design、PrimeNG Aura 浅色普通、
PrimeNG Nora 与 Shadcn Lyra 深色紧凑。

macOS 原生窗口 4660，480 × 330 DIP，缩放 2，`screencapture -l`。
静态区域同状态、移动 1 DIP、恢复后分别相差 0、144、0 像素。四个代表变种共 47 帧，
内置与自定义区域的 43 对相邻采样均有变化，提示主色通道误差为 0。核对透明度合成后，
每帧四点区域至少 1,019 个像素符合主色，单通道容差 8。已查看关键帧。
PrimeNG Aura 浅色绿色品牌场景保留 90 × 34 DIP 的 BorderBeam 内容。32 帧采样间隔中位数 195.55 毫秒，
按四点角分布和自定义图标重心分别测得 299.72°/秒与 299.73°/秒。采样用于确认实际旋转，不代表屏幕帧率。

专项宿主使用 .NET SDK 10.0.403、macOS 26.5 SDK，`dotnet publish -c Debug -r osx-arm64 -p:PublishAot=true`，
实际运行 Mach-O arm64。临时宿主的截屏取证代码读取 `Assembly.Location` 产生一条 IL3000，
控件和 Gallery 常规构建均为 0 警告、0 错误。未发布完整 Gallery。

## 性能

`AtomUI.Performance --suite spin --count 60`，Debug/net10.0，前后各 3 个独立进程取中位数。
时间覆盖整组创建、套模板与初次布局，分配为当前线程每个根控件的分配。降幅按（原值 − 新值）÷ 原值计算。

| 场景 | 毫秒/60 实例 | 耗时降幅 | KiB/实例 | 分配降幅 | 节点/实例（不变） |
| --- | ---: | ---: | ---: | ---: | ---: |
| 内置四点 | 19.40 → 16.47 | 15.1% | 100.8 → 96.5 | 4.27% | 8 |
| 自定义图标 | 26.57 → 25.90 | 2.5% | 126.9 → 126.5 | 0.32% | 9 |
| 空闲内容 | 23.57 → 21.97 | 6.8% | 98.6 → 97.3 | 1.32% | 9 |
| 带提示加载 | 59.44 → 48.74 | 18.0% | 203.1 → 198.7 | 2.17% | 16 |
| 模糊遮罩 | 62.05 → 52.04 | 16.1% | 200.8 → 196.4 | 2.19% | 16 |
| Gallery 组合 | 410.19 → 373.68 | 8.9% | 1167.2 → 1152.2 | 1.29% | 87 |

`AtomUI.GalleryPerformance --showcase spin`，1300 × 900，真实页面 521 个视觉节点。
首开各 10 个独立进程，重复导航预热 5 次、测量 25 次。单位均为毫秒。

| 采样 | 平均 | 中位数 | P95 |
| --- | ---: | ---: | ---: |
| 首开 | 673.89 → 636.43 | 624.67 → 585.65 | 932.43 → 866.97 |
| 重复进入 | 178.00 → 147.55 | 154.38 → 139.39 | 280.95 → 165.86 |

启用示例模糊前的重复进入中位数为 142.78 毫秒。最终示例首次测量与其他编译重叠，
平均 429.56、中位数 406.49、P95 765.25 毫秒。复测前后编译与 .NET 进程 CPU 合计分别为 10% 和 4%，
表中采用该次独立复测。整页包含导航和其它控件，不能将全部时间差归因于 Spin。

## 清理与最终验证

临时驱动、原生与 Headless 截图、原始日志、临时用例和 AOT 产物均已删除，无新增常驻单测。
保留更新后的现有专项工具与[验收清单](../../../tools/performances/AtomUI.Performance/Suites/Spin/Regression.md)。
成员审计覆盖 `src/AtomUI.Controls/Spin` 与 `src/AtomUI.Desktop.Controls/Spin`，9 个文件、3 个识别出的控件声明，
0 项问题。已核对属性注册顺序、面板 `AddOwner` 和布局失效注册，改动路径注释检查零违规。

```sh
python3 scripts/verification/test.py run --scope iterate \
  --path src/AtomUI.Controls/Spin \
  --path src/AtomUI.Desktop.Controls/Spin \
  --path controlgallery/AtomUIGallery/ShowCases/Feedback/Spin \
  --path tools/performances/AtomUI.Performance/Suites/Spin
.artifacts/bin/Debug/net10.0/AtomUI.Performance --verify-spin-states
```

清理后定向验证用时 101.22 秒。Controls 34 项、Generator 385 项、Gallery 42 项，共 461 项通过。
专项状态检查通过，两个控件程序集的 SHA-256 前缀分别为 `9c1f6b52` 和 `bff15c4d`，与验收时一致。
文档相对链接和 `git diff --check` 通过。未运行全仓回归。

统一验证状态仍为 `pending`（退出码 2），错误列表为空。唯一未登记项为 `performance`。
[当前策略](../../../scripts/verification/test-policy.json)未为通用性能项注册自动核验命令，
[执行器](../../../scripts/verification/affected/runner.py)仅允许已登记的完整命令。上面的前后实测作为独立证据保留。
