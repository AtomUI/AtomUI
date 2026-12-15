# Card 桌面控件重构与验收

2026-12-15，用户在审阅方案后回复「我同意」（`call_94e0b5a43ec749f4abcea903cbd4e5d6`），授权破坏性迁移，
以及从本地 `release/6.0` 的 `c5f9ed08a` 创建 `optimize/Card` 与工作树
`/Users/chinboy/.codex/worktrees/optimize-Card/AtomUI`。工作树于 19:16 创建。本次不含提交、合并和推送。

## 变更和基线

迁移方式见 [Card Changelog](../../controls/desktop/data-display/card/changelog.md)。在本机 macOS arm64、
.NET 10 Release 下复用原版 Gallery 和性能产物，并核对程序集提交号。对照本地
`/Users/chinboy/Projects/ReferenceProjects/Avalonia` 的 12.2.1、`/Users/chinboy/Projects/ReferenceProjects/ant-design`
的 6.7.0，以及同包的 TabControl、Descriptions 和 Collapse。没有新增反射入口或兼容层。

原版 `AtomUI.Performance --verify-card-states` 报出 23 条失败。静态槽位、标题框类型和正文呈现器查找条件与当前模板不符。
改用有效可见性、占位高度、真实子项和父级、顺序、动效开关及加载结束后的恢复状态。节点成本单独按相同场景比较。

临时驱动复用 Gallery 的 [48 组变种](../../../tools/performances/AtomUI.GalleryPerformance/DesignLanguageVariants.cs)。
原版在 1,584 项中失败 96 项。每一组都出现小号网格及页签卡重复应用正文内边距、网格总开关关闭后仍显示悬停反馈。
各组按实际生效的语言、风格、外观和密度核对，渲染结果允许不同预设共用相同颜色。

| 原版操作 | 结果和原因 |
| --- | --- |
| 操作集合默认清空、重新添加，再明确设置 Reset 行为并清空 | 默认清空发送 Remove，显式 Reset 触发 NotSupportedException |
| 两个声明页签切换到可观察数据源 | 内层 Items 已有条目，切入 ItemsSource 抛出 InvalidOperationException |
| 显式禁用并设置单格尺寸，再挂载、清除尺寸和移除旧格 | 本地值被网格绑定覆盖，旧格仍接收启用状态 |
| 替换数据后移除并重新应用网格模板 | 在 Grid.ValidateDefinitionsLayout 抛出空引用。旧行列集合已经过首次测量，新面板缺少自己的布局状态 |
| 加载中移除模板 | 旧面板仍持有 Skeleton |
| 网格内容与自定义圆角组合 | BorderBeam 读到完整圆角，实际外框下沿为直角 |

保留 Card 实例，替换内容、操作和模板后检查旧对象。首轮候选的功能与主题检查通过，但旧模板仍保留对象。
堆分析定位到 Card 的样式类监听器通过 StyleClassActivator、旧标题框和布局树持有原有内容。
将条件判断和样式值放在同一个所有者上，模板节点通过 TemplateBinding 读取值或在自身切换样式。

## 功能、变种与资源释放

候选桌面程序集 SHA-256 前缀 `27d6ccda9be4`。使用该工作树重新链接的 Gallery 主程序集和临时 AtomUI Window 驱动。
切换控件程序集后，旧 Gallery 启动映像会拒绝清单不匹配的控件包。此类启动不计入控件结果。
桌面控件与共享控件两个目录的成员审计覆盖 13 个文件、8 个控件，最终 0 项。检查了注册顺序、默认值以及属性包装器顺序。
原有文件按职责整理，没有拆分或增加生产类。

| 设计语言 | 样式 | 变种 | 通过项 |
| --- | --- | ---: | ---: |
| Ant Design | Default | 4 | 132/132 |
| PrimeNG | Aura、Lara、Nora | 12 | 396/396 |
| Shadcn | Vega、Nova、Maia、Lyra、Mira、Luma、Sera、Rhea | 32 | 1,056/1,056 |

每种样式覆盖浅色和深色，以及标准和紧凑密度。在同一窗口切换主题，核对实际生效状态、三档尺寸的标题和内边距、
描边和无边框、内嵌、封面、Meta、加载、操作区、网格、标签页、指针移入和复位。以 Headless + Skia 渲染每组画面，
采样正文填色与当前卡面颜色比较。48 次渲染取得 48 个不同的整图摘要，主题身份按实际应用的变种字段验证。

- 另行检查 73/73。操作排序、批量移动、清空、重加、点击及 Enter 各触发一次的检查通过。标签页在声明项和外部集合之间切换，
  外部空集合不会回退，移除选中项后选择有效。重套模板、替换数据、动态修改行列及宽度、本地尺寸恢复、禁用状态、移除旧项、
  加载中清空模板、正文间距与 BorderBeam 几何均通过。临时 AXAML 用专用样式逐一命中 Card 六个及 Meta 四个语义区域，
  标题样式没有串用。局部覆盖 BodyPadding 为 31，ColorBgContainer 为 #FF354677，外部不变，清除后恢复。
- 保持 Card 存活时，旧单格、网格、加载宿主、Skeleton、操作按钮回收 5/5。Gallery 的真实 CardShowCase 三轮挂载与移除，
  每轮物化 11 个示例及 20 张卡，核对 7 格、240 DIP 封面、语义样式和加载开关。旧页面、示例、网格和封面卡存活 0/12。
- `dotnet .artifacts/bin/Release/net10.0/AtomUI.Performance.dll --verify-card-states` 通过。共享层和桌面控件分别构建成功，零警告、零错误。

## 原生绘制检查

在 macOS 原生 AtomUI 窗口中以 674 × 662 DIP、2× 缩放对照。使用原封面图及标题，240 DIP 卡片，四列两行、七个格子、一个禁用悬停及一个留空位置。
通过 Avalonia 路由输入快速进出 8 轮，保留动效，窗口帧完成后用 `screencapture -l` 采样。两版同状态复拍、移动 1 DIP 和复位差异均为
0、303,705、0。校准失败的采集和仍显示前一个主题的帧已排除。同一状态对比原版和候选，Ant Design、PrimeNG Aura、Shadcn Luma
各自浅色与深色的静止、悬停、移出后共 18 对画面中，17 对 RGB 逐像素一致。Ant Design 深色悬停帧的封面卡左下圆角有 3 个像素不同，
最大通道差 2。查看了代表帧。封面可见区域始终为 238 × 298 DIP。

严格比较同一版的移入前和移出后，各有 77/79 项通过。两项差异均出现在 Luma 网格左上圆角，浅色 11 个像素、深色 5 个像素，
各通道最大差 1。两版差异位置和值一致，单列为既有绘制差异，不计为零差复位通过。


## 性能调查

原版操作集合经过两级复制。重构后直接维护显示列，标签页通过单一数据源更新，网格不再给每个单元格强加启用状态。
第一版为消除跨模板监听而引入多处样式类绑定，导致纯正文和七格场景的每份分配分别增加约 9.3 和 29.5 KiB。
最终使用模板绑定直接投影视觉值，操作区可见时才应用颜色、尺寸及过渡，分隔线由一条非零填充路径画出。
按相同场景比较创建到首次布局，视觉节点数不变。

使用既有 `paired.py`，每轮每场景 20 份、五轮交替对照。两边都用标准 Grid 附加属性和当前场景源码。分别编译共享层、
桌面层和相匹配的启动映像。原版独立编译的宿主会重复登记 Avalonia 引用，专项只对原版宿主禁用清单再生成，
使用基准程序已解析的同一份依赖清单，底层工具逐文件验证。下表为固定源码后的首份 Release 专项回执，测量摘要前缀 `b0edacd30af6`。单位为每份分配量和每批首次布局耗时的中位数。
组合场景每份包含 18 张卡。首次测量时曾因同步更新本文导致输入指纹变化，已排除那次回执。

| 场景 | 原版 KiB/份 | 重构后 KiB/份 | 降幅 | 视觉节点/份 | 原版 ms/批 | 重构后 ms/批 |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| ContentOnly | 194.83 | 186.95 | 4.04% | 17 | 32.21 | 24.66 |
| HeaderExtra | 342.24 | 334.75 | 2.19% | 25 | 64.30 | 52.06 |
| Borderless | 340.56 | 333.41 | 2.10% | 25 | 75.48 | 77.86 |
| CoverMeta | 238.18 | 229.19 | 3.78% | 22 | 40.21 | 46.00 |
| Actions3 | 602.05 | 599.32 | 0.45% | 46 | 115.31 | 105.05 |
| LoadingFalse | 621.49 | 618.76 | 0.44% | 47 | 115.14 | 112.29 |
| LoadingTrue | 620.00 | 617.48 | 0.41% | 45 | 109.47 | 104.77 |
| Grid7 | 739.30 | 720.48 | 2.55% | 63 | 131.47 | 114.40 |
| Tabs | 873.56 | 862.04 | 1.32% | 60 | 150.85 | 197.91 |
| GalleryShape.Batch18 | 8077.92 | 7925.73 | 1.88% | 598 | 1531.72 | 1675.40 |

各场景每轮分配均有下降。耗时受本机负载影响较大。标签卡实际耗时中位数增加 47.06 ms，未超过组内较大的中位绝对偏差 50.35 ms。
为区分实际耗时与线程执行成本，另用相同场景源码在 AtomUI Window 下以系统线程 CPU 时钟进行五轮配对，仍为每批 20 份。
标签卡线程时间中位数从 232.52 降至 178.90 ms，五对中四对低。组合场景从 1969.06 降至 1773.08 ms，五对均低。
不同宿主的观察分开记录，不据此声称整体提速。

rid7 | 739.30 | 720.48 | 2.55% | 63 | 131.47 | 114.40 |
| Tabs | 873.56 | 862.04 | 1.32% | 60 | 150.85 | 197.91 |
| GalleryShape.Batch18 | 8077.92 | 7925.73 | 1.88% | 598 | 1531.72 | 1675.40 |


首次清理后的 Release 模块构建中，临时解决方案清除了部分引用项目的父配置，导致 net8.0 工程引用仅构建 net10.0 的依赖。
按仓库已有做法为本次验证进程保留父配置，不改项目构建属性。验证环境属于回执的一部分，以下两步使用同一环境并固定源码。
详细结果由工作树的 `.artifacts/verification/specialist.json` 和 `.artifacts/verification/latest.json` 记录。

```sh
export ShouldUnsetParentConfigurationAndPlatform=false
python3 scripts/verification/test.py check --id performance-card --configuration Release -- python3 scripts/verification/performance/verify_card.py
python3 scripts/verification/test.py run --scope iterate --configuration Release \
  --path src/AtomUI.Controls/Card --path src/AtomUI.Desktop.Controls/Card \
  --path controlgallery/AtomUIGallery/ShowCases/DataDisplay/Card \
  --path tools/performances/AtomUI.Performance/Suites/Card \
  --path scripts/verification/performance/verify_card.py --path scripts/verification/test-policy.json \
  --path scripts/verification/tests/test_policy_contracts.py \
  --include-test tests/AtomUI.Generator.Tests/BuildInfrastructure/ReflectionBoundaryTests.cs
```
