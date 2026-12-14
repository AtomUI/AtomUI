# Rate 重构与验收

2026-12-14，用户审阅方案并回复“我同意”后，于上海时间 09:59 从本地 `release/6.0` 的
`723934dab` 创建 `optimize/Rate` 和 `/Users/chinboy/.codex/worktrees/optimize-Rate/AtomUI`。
本次允许不兼容重构。用户收到验收报告后授权提交本次 Rate 的全部改动，合入 `release/6.0`，验证通过后清理分支和工作树。

## 改动范围与迁移

评分归一、事件和默认值的变化见 [Rate 变更记录](../../controls/desktop/data-entry/rate/changelog.md)。
[控件设计](../../controls/desktop/data-entry/rate/overview.md)和[实现原理](../../controls/desktop/data-entry/rate/implementation.md)
分别给出使用方式和所有权。原来的全局输入订阅改为路由输入，宿主负责两份字形和缩放目标。
聚焦的星项通过既有底层矩形画虚线，星数变化只增减末尾。控件目录内 C# 行数由 1,485 降至 1,103，
AXAML 由 125 降至 117。没有新增控制类、分拆文件、控制回调的标志或可释放字段。

本地依赖源码取自 `/Users/chinboy/Projects/ReferenceProjects/Avalonia` 的 `12.2.1` 标签，
与实际 NuGet 包的 `f82550b9` 对应。核对了隐式捕获、属性强制取值、模板移除和长按计时器路径。

## 行为和资源验证

在同一工作树用 macOS arm64、.NET 10 Release 和相同操作序列验证。运行
`AtomUI.Performance --verify-rate-states` 时，基线报五项失败。两项提示断言读取了 Avalonia 的附加属性，
以 AtomUI 的提示读取实际值时已通过。修正既有工具的类型引用后，保留原有断言。其余三项为焦点框与容器复用。
最终状态工具通过。临时驱动使用 AtomUI Window、真实路由输入和 Gallery 页面。

| 场景 | 改动前或中间复现 | 最终结果 |
| --- | --- | --- |
| 程序赋 3 分后悬停第 2 星前半边再退出 | 程序赋值误报预览 2，随后报告 1、2 | 仅报告 1.5、3，未额外提交 |
| 2.5 分关闭半星 | 值和星项仍为 2.5 | 3 分，重新开启时按属性源重新计算 |
| 离树时星数从 5 改为 3，再挂载 | 仍有 5 星 | 3 星，保留原前三项 |
| 按下期间减少星数再松开 | 仍提交旧手势 | 手势取消，回调观察到更新后的星数 |
| 提示开启时缩短列表 | 旧星项保留打开请求 | 提示和请求均清除 |
| 清空或重套模板 | 单独清空后旧宿主仍存活，跨模板尺寸样式也曾保留旧树 | 旧宿主、星项与字形均可回收 |
| 连续点击并移除 8 个实例 | 只执行排队任务时长按计时器仍持有部分实例 | 用调度循环处理计时器后 8 个弱引用均失效 |
| Gallery 选中 3 星后切界面语言 | 说明被重置 | 简中、英文、繁中、葡语下保持 3 分和对应说明 |

其余覆盖 Form 读写与清空、绑定验证、只读和有效禁用、重复点击、失去命中、缩放、裁剪、遮挡、
跨窗、重入、RTL 半星与左右键、动效开关、画刷回落、图标、文字和空字形恢复。

## 设计语言与视觉

完整批次共 739 项临时断言通过，其中主题矩阵 670 项。AntDesign 默认样式，PrimeNG 的 Aura、Lara、
Nora，Shadcn 的 Vega、Nova、Maia、Lyra、Mira、Luma、Sera、Rhea，分别交叉浅色与深色、标准与紧凑密度。
实际切换主题 48 组，检查主题提交结果与请求、三档尺寸、星色和底色、半星区域像素、缩放、
点击、方向键以及焦点虚线。切换后先核验焦点，移焦确认虚线消失再按同一像素判据检查半星。
离屏渲染使用 Skia。最后精简 Gallery 说明和调整标签控件后，单独复跑页面 8 项断言均通过。
4 份 XLIFF 各 31 个键，源文一致。核对生成的 7 个示例源码入口及提示绑定和只读、禁用片段。

原生 macOS AtomUI 窗口为 355 × 330 DIP，缩放 2 倍。核对 PID、窗口编号与工作树 Release DLL 的 SHA-256。
原生窗口采样同状态差异为 0，移动 1 DIP 后差异 1,258 像素，恢复后差异 0。
按主题选中色检查半星左右两侧，通道容差 8。AntDesign 浅色、深色分别为 237/0、237/0，
PrimeNG Lara 深色紧凑为 189/0，Shadcn Sera 浅色标准为 371/0，恢复 AntDesign 浅色为 237/0。
人工复核了对应画面。原生窗口只覆盖以上代表组合。

## 性能对比

同一机器和 Release 配置，控件用 `AtomUI.Performance --suite rate --count 60`。
星数往返使用 8 次预热和 100 次测量，含实际布局。降幅为（基线 − 最终）÷ 基线。
分配量为当前线程累计分配，不能解释为常驻内存。

| 指标 | 基线 | 最终 | 降幅 |
| --- | ---: | ---: | ---: |
| 默认五星每控件视觉节点 | 30 | 25 | 16.7% |
| 默认五星每控件分配 | 419.1 KB | 327.3 KB | 21.9% |
| 3.5 分半星每控件分配 | 455.6 KB | 347.8 KB | 23.7% |
| 每批 20 个默认控件分配 | 9,195.8 KB | 7,235.8 KB | 21.3% |
| 每次 5 → 3 → 5 分配 | 403,565 B | 122,986 B | 69.5% |
| 真实 Gallery 重复进入平均分配 | 61,925 KB | 51,139.40 KB | 17.4% |
| 真实 Gallery 重复进入中位耗时 | 161.83 ms | 100.19 ms | 38.1% |

`AtomUI.GalleryPerformance --showcase rate --cold-iterations 10 --iterations 30 --warmup 5 --timeout-ms 30000`
使用 1300 × 900 的 Headless Gallery。从概览进入 Rate，每轮等待布局稳定。冷启动为 10 个独立进程。

| 进入场景 | 基线均值 / 中位数 / P95，ms | 最终均值 / 中位数 / P95，ms |
| --- | --- | --- |
| 首次 | 1180.59 / 1066.18 / 1787.72 | 468.22 / 471.82 / 487.65 |
| 重复 | 183.45 / 161.83 / 299.83 | 113.71 / 100.19 / 177.12 |

冷样本的基线混有侧栏点击和导航命令，最终均由导航命令触发，不能据此宣称冷启动加速。
重复样本均为侧栏点击。页面实例从 10 个增加到 11 个，节点从 598 个降至 578 个。
初版整页分配曾上升到 68,819 KB。在旧页面上单换控件，5 次诊断均值从 61,971 降到 61,436 KB。
分配采样显示字体匹配与文本测量开销突出。精简重复说明、使用普通标签后按原参数重测。
页面文案、布局和机器负载均会影响耗时，页面降幅包含示例调整的影响。

## 发布及清理

使用 Gallery 的 `PublishToLocal.ps1` 发布 osx-arm64 NativeAOT，输出校验通过，启动后确认
1300 × 900 的主窗口。ReactiveUI 和 ReactiveUI.Avalonia 各有 IL2104、IL3053 警告。
此项验证覆盖控件重构及初版示例。最后的文案和标签调整通过 Release 构建及页面复测。
控件交互矩阵在 JIT 上执行。

临时验收用例、编译驱动、命令文件、截图、堆快照、分配跟踪、发布目录以及专用进程均已清理。
复用既有状态工具，没有新增常驻控件用例。未运行全仓回归。
对两个 Rate 源码目录执行成员审查，7 个 C# 文件、4 个识别控件，零问题。复核了注册字段及初始化顺序。
对比 15 份 C# 和 AXAML 的注释规则，未新增违规。Gallery 原有的 43 项缺失 XML 注释仍在。

## 清理后模块验证

```sh
ShouldUnsetParentConfigurationAndPlatform=false python3 scripts/verification/test.py run \
  --scope iterate --configuration Release \
  --path src/AtomUI.Controls/Rate \
  --path src/AtomUI.Desktop.Controls/Rate \
  --path controlgallery/AtomUIGallery/ShowCases/DataEntry/Rate \
  --path tools/performances/AtomUI.Performance/Suites/Rate/RateStateVerification.cs
```

Release 构建及聚焦测试共 82.856 秒。Generator 的 `MigratedFamilyAnalyzerGateTests` 通过 385/385，
Gallery 的 `GeneratedStartupQueryTests` 通过 3/3。总计 388/388，无测试失败或映射缺口。验证临时目录已删除。

验证器返回 `pending`（退出码 2），仅剩通用 `performance` 专项。修改 Rate 的既有状态工具触发了该专项。
[策略](../../../scripts/verification/test-policy.json)没有为其登记自动验证命令，
[执行器](../../../scripts/verification/affected/runner.py)只接收策略已登记的完整命令。
已执行的对比测量见上表。未改写策略或生成替代凭据。
