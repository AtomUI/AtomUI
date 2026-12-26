# AtomUI Performance Tools

本目录存放 AtomUI 性能测量和验证工具。工具分为两类，数据口径不能混用。

## 工具分类

| 工具 | 类型 | 用途 | 数据口径 |
| --- | --- | --- | --- |
| [AtomUI.Performance](AtomUI.Performance/AtomUI.Performance.csproj) | 控件级基准 | 批量创建单个控件或小组合，观测实例化、布局、visual tree、分配和专项行为验证 | 微基准，不代表 Gallery 页面打开体验 |
| [AtomUI.Localization.Performance](AtomUI.Localization.Performance/AtomUI.Localization.Performance.csproj) | Localization 基准 | 测量 Registry/Snapshot 构建、`ILocalizer.Get`、语言切换和 Snapshot 内存增长 | 纯 Localization 运行时基线，不加载桌面控件主题 |
| [AtomUI.GalleryPerformance](AtomUI.GalleryPerformance/AtomUI.GalleryPerformance.csproj) | Gallery 场景复现 | 启动 Gallery Workspace，走真实 route/view/XAML，测量 showcase 从导航触发到视觉树和布局稳定 | 体验路径基准，必须复现 Gallery 真实使用方式 |
| [AtomUI.ControlBaseline](AtomUI.ControlBaseline/AtomUI.ControlBaseline.csproj) | 单控件成本普查 | 对每个可默认构造的控件类型测单实例的构造、挂载、套模板和布局成本，可切换 AtomUI 主题或 Avalonia 原生 Fluent 主题 | 同一套代码分两个进程跑，用来判断控件本身相对原生控件的轻重；不代表页面体验 |
| [AtomUI.StartupPerformance](AtomUI.StartupPerformance/README.md) | 启动基准 | 冷启动进程：平台初始化、AtomUI 初始化、窗口首帧与渲染批次、UI 线程最长阻塞 | 独立进程交错采样；单次运行只作 smoke |

## 选择测量框架

多目标工具的命令行 Debug 构建默认跟随 `AtomUIDevelopTargetFramework`。SDK 11 可以同时还原
`net11.0` 和 `net10.0`，SDK 10 只还原 `net10.0`。使用 `--no-build` 前先构建所选框架。
历史对照以 [专项配置](../../scripts/verification/test-policy.json) 的 `framework` 为准，两侧运行时必须相同。
NumericUpDown 和 Notification 与 Gallery 一起测量，使用 `net11.0`。

```bash
dotnet build tools/performances/AtomUI.Performance/AtomUI.Performance.csproj -c Debug -f net11.0
dotnet build tools/performances/AtomUI.Performance/AtomUI.Performance.csproj -c Debug -f net10.0
```

## AtomUI.Performance 结构

`AtomUI.Performance` 按职责和控件体系拆分：

- `Program.cs`: 入口、参数解析后的调度，不放具体控件创建和验证逻辑。
- `Core/`: runner、结果模型、树统计、Markdown/table 渲染。
- `Suites/AddOnDecoratedBox/`: AddOnDecoratedBox、LineEdit、TextArea、SearchEdit、CompactSpace 相关场景和专项验证。
- `Suites/Button/`: Button、DropdownButton、SplitButton 相关场景和状态/模板验证。
- `Suites/ButtonSpinner/`: ButtonSpinner、Gallery shape batch、NumericUpDown 联动基线。
- `Suites/Drawer/`: Drawer 关闭态、extra/footer、嵌套场景基线。
- `Suites/GroupBox/`: GroupBox 标题图标复用、Gallery 组合和状态切换验证。
- `Suites/Icon/`: Icon micro benchmark、隐藏 icon slot、AntDesign metadata、provider cache 验证。
- `Suites/ImagePreviewer/`: ImagePreviewer 关闭态 source list lazy、Gallery shape 和状态/生命周期验证。
- `Suites/SideNav/`: SideNav/TopNav 默认展开与选中路径、折叠态 NavFlyout 首次打开才创建、附加时不订阅全局输入且 flyout 打开再关闭后不残留订阅、container binding 与 flyout 生命周期验证。
- `Suites/ScrollViewer/`: ScrollViewer/ScrollBar 模板、overlay host、lite/auto-hide 和 motion 状态验证。
- `TestSupport/`: 断言、测试 brush、marker template、probe icon 等测试辅助类型。

新增控件级基准时优先在 `Suites/<ControlName>/` 下建文件；跨控件复用能力放到 `Core/` 或 `TestSupport/`。

## 使用原则

- 控件优化先用 `AtomUI.Performance` 建立低噪声控件级基线，定位单实例和批量实例化成本。
- Gallery 体验结论必须用 `AtomUI.GalleryPerformance` 或同类 Gallery 场景工具确认。
- Gallery 场景工具必须加载真实 Gallery XAML，不能用合成控件替代真实 showcase。
- Gallery 场景工具需要在结果里输出源 XAML 形态和运行时视觉树形态，用来证明测量对象一致。
- `Cold first navigation` 必须用 `--cold-iterations <N>` 做独立进程多样本统计；单样本只用于 smoke，不能作为优化提升或回退结论。
- 启动结论必须用 `AtomUI.StartupPerformance` 的独立进程交错采样（`run_samples.py`，每变体至少 10 轮）；单次运行只作 smoke。采样期间不得并行构建或测试。
- 启动期的 UI 卡顿不得用 `DispatcherTimer` 测量：它由平台 runloop 服务，主循环开始前在 macOS 上几乎不触发，会得到恒为 0 的假结果。用 `AtomUI.StartupPerformance` 的后台心跳探针（`Mark.FirstUiPump` / `Mark.MaxUiGap`）。
- 文档中必须说明触发点、是否包含鼠标事件、是否包含 GPU 上屏、是否是 headless。

## 当前命令

### 设计语言编译与切换

在支持该场景的基线和候选构建中使用 `tests/AtomUIGallery.Tests` 的 Release `net10.0` 产物。
采样期间暂停并行构建和测试。`baseline` 和 `candidate` 为对应构建工作目录的绝对路径。

```bash
out=$(mktemp -d)
sample_language() {
  ATOMUI_MEASURE_OUTPUT="$out/$2-$3.txt" ATOMUI_MEASURE_LABEL="$2" \
    dotnet "$1/.artifacts/bin/Release/net10.0/AtomUIGallery.Tests.dll" \
    -explicit only -method '*.DesignLanguageScenarioMeasurement.Measure_Design_Language_Scenarios'
}
sample_language "$baseline" baseline 1 && sample_language "$candidate" candidate 1 &&
  sample_language "$candidate" candidate 2 && sample_language "$baseline" baseline 2
```

默认每项 15 个样本、3 次预热。场景报告 Ant Design → Shadcn →
PrimeNG → Ant Design 的冷切换和缓存命中、Ant Design 两种 idiom 冷编译、Button 固定外观与覆盖种子的独立求值，
以及局部作用域单 Alias 变更的读集命中和重算。切换由公开主题 API 触发，窗口在 Headless 宿主内显示，不采样鼠标输入
和 GPU 上屏。局部场景在每次计时前清快照缓存，计时包含 scope 挂载和惰性控件求值。
单 Alias 输出将有读集的重算、缺读集时的保守重算与替换的空控件结果分开。
启动另见 [启动采样](AtomUI.StartupPerformance/README.md#设计语言启动对比)。

### 原生 Gallery 动效采样

`AtomUI.GalleryPerformance --native-motion` 是单独的原生宿主模式，运行真实 `GalleryApplication`、Workspace和页面。
原有导航/构建模式仍为Headless，两种口径分开使用。场景为 `sidebar`、`submenu`、`progress`、`statistic`、
`beam`、`popup`、`beam-offscreen`、`all`；所有动作通过公开控件API驱动，不测原生鼠标输入延迟。
`sidebar` 通过导航的折叠按钮切换 `SideNav.IsCollapsed`，采样 Gallery 外壳侧栏容器 `Border` 的 `Width` 过渡；
`submenu` 通过 `SetNodeExpanded` 开合第一个父节点；`popup` 在折叠的 `SideNav` 上用 `IsPopupPinnedOpen` 打开
第一个父节点的真实 NavFlyout Popup，必须出现真实动画中间值；缺失默认动效会明确失败，不接收静态终值作为动画样本。
离屏循环允许零更新，且必须通过真实viewport几何断言，不用隐藏控件模拟离屏。

```bash
dotnet build tools/performances/AtomUI.GalleryPerformance/AtomUI.GalleryPerformance.csproj -c Release --framework net11.0
python3 tools/performances/run_native_motion.py \
  --binary .artifacts/bin/Release/net11.0/AtomUI.GalleryPerformance \
  --output-dir /tmp/atomui-motion-baseline --label baseline --scenario sidebar \
  --processes 3 --warmup 5 --iterations 30 --sample-ms 450 --refresh-rate 60
# 修改后使用相同参数和新的输出目录，可追加：
# --compare /tmp/atomui-motion-baseline/summary.json
```

原生公开API采样期间，窗口必须保持激活且不能收到未编排的输入。窗口失活后菜单正常关闭属于交互合同；
探针将整批测量标记为 `Interrupted`、`AcceptedSamples=0`，以 exit 3 结束，runner 不重试、不生成聚合 summary。
这不关闭产品的hover/失焦策略。开始前让布局稳定，采样期间保持测试窗口前台，避免鼠标、键盘和滚轮操作。
Schema 4 在合成批次提交前订阅其 `Processed` 和 `Rendered`，避免提交完成后读取已被渲染线程清空的字段。
采样器的回调随真实提交运行，每个样本结束时移除尚未运行的回调。聚合使用 Schema 4 的完整报告。
声明相同屏幕刷新率时仍要检查自适应刷新差异。两组实际动画回调间隔中位数相差超过 10% 时拒绝成本比较。
原生 CPU 数据还会受每个动作的 tick 数影响，精确帧成本应结合固定 tick 实验。

`--refresh-rate` 是调用方核实后的屏幕频率声明，不是工具自动检测值；不传时不计算刷新预算。
每个进程保留身份、程序集SHA、产品差异摘要、窗口/DPI/主题、场景树形态及原始时间序列，聚合输出中位/P95/P99、
超过1.5/2个刷新预算的次数、每动作CPU/分配/GC和实际布局pass耗时。首次创建和稳态窗口分开，单次结果只作smoke。
使用同版本独立进程做A/A噪声对照，测量期间避免并行构建/测试或切换系统负载；长期结论需足够样本。
有限动画必须包含跨时刻的真实中间值与多个绘制完成批次，不能用一次终值跳变冒充动画。
聚合与比较同时核对宿主、实际目标类型、观测属性和动画合同；非等价场景明确拒绝比较。

采样器只订阅已存在的batch，不调用RequestAnimationFrame/RequestCommit来制造帧。
Processed/Rendered分别是合成批次处理/绘制完成，均不是显示器present；不把SceneInvalidated通知数称为FPS。
CPU和分配包含诊断回调开销，前后必须使用同一版本工具，不能拿不同观测配置相减。
布局/合成诊断读取当前Avalonia内部钩子，只在这个JIT工具中存在；版本升级后必须核验，钩子变化明确失败，不静默输出0。
工具不进入产品运行依赖，不提供AOT/trim验证。缺失原生平台只能标为未验，Headless不能替代。
输出和取证媒体放系统临时目录，完成分析后清理；相同输出目录中的旧进程文件不会被覆盖。

控件级 AddOnDecoratedBox/LineEdit 基准：

```bash
dotnet run --project tools/performances/AtomUI.Performance/AtomUI.Performance.csproj \
  -c Debug --framework net10.0 --no-build -- \
  --count 60 \
  --markdown /tmp/atomui-addon-control.md
```

控件级 Icon 基准：

```bash
dotnet run --project tools/performances/AtomUI.Performance/AtomUI.Performance.csproj \
  -c Debug --framework net10.0 --no-build -- \
  --suite icon --count 60 \
  --markdown /tmp/icon-micro-baseline.md
```

控件级 Button 基准：

```bash
dotnet run --project tools/performances/AtomUI.Performance/AtomUI.Performance.csproj \
  -c Debug --framework net10.0 --no-build -- \
  --suite button --count 60 \
  --markdown /tmp/atomui-button-control.md
```

Icon / AddOn 专项行为验证：

```bash
dotnet run --project tools/performances/AtomUI.Performance/AtomUI.Performance.csproj \
  -c Debug --framework net10.0 --no-build -- \
  --verify-accessories --verify-effective-brushes --verify-addon-states \
  --verify-antdesign-metadata --verify-icon-hidden-slots --verify-icon-provider-cache
```

Button 状态和模板验证：

```bash
dotnet run --project tools/performances/AtomUI.Performance/AtomUI.Performance.csproj \
  -c Debug --framework net10.0 --no-build -- \
  --verify-button-states
```

ButtonSpinner 状态和生命周期验证：

```bash
dotnet run --project tools/performances/AtomUI.Performance/AtomUI.Performance.csproj \
  -c Debug --framework net10.0 --no-build -- \
  --verify-buttonspinner-states
```

控件级 ButtonSpinner 基准：

```bash
dotnet run --project tools/performances/AtomUI.Performance/AtomUI.Performance.csproj \
  -c Debug --framework net10.0 --no-build -- \
  --suite buttonspinner --count 60 \
  --markdown /tmp/atomui-buttonspinner-control.md
```

控件级 Select 基准与 handle 输入状态传播测量：

```bash
dotnet run --project tools/performances/AtomUI.Performance/AtomUI.Performance.csproj \
  -c Debug --framework net10.0 --no-build -- \
  --suite select --count 60 \
  --markdown /tmp/atomui-select-control.md

dotnet run --project tools/performances/AtomUI.Performance/AtomUI.Performance.csproj \
  -c Debug --framework net10.0 --no-build -- \
  --measure-select-interactions --count 1000 \
  --markdown /tmp/select-interactions-current.md
```

控件级 Breadcrumb 基准与状态验证：

```bash
dotnet run --project tools/performances/AtomUI.Performance/AtomUI.Performance.csproj \
  -c Debug --framework net10.0 --no-build -- \
  --suite breadcrumb --count 60 \
  --markdown /tmp/atomui-breadcrumb-control.md

dotnet run --project tools/performances/AtomUI.Performance/AtomUI.Performance.csproj \
  -c Debug --framework net10.0 --no-build -- \
  --verify-breadcrumb-states
```

控件级 SideNav / TopNav 基准与状态验证：

```bash
dotnet run --project tools/performances/AtomUI.Performance/AtomUI.Performance.csproj \
  -c Debug --framework net10.0 --no-build -- \
  --suite sidenav --count 80 \
  --markdown /tmp/atomui-sidenav-control.md

dotnet run --project tools/performances/AtomUI.Performance/AtomUI.Performance.csproj \
  -c Debug --framework net10.0 --no-build -- \
  --verify-sidenav-states
```

控件级 Drawer 基准：

```bash
dotnet run --project tools/performances/AtomUI.Performance/AtomUI.Performance.csproj \
  -c Debug --framework net10.0 --no-build -- \
  --suite drawer --count 60 \
  --markdown /tmp/drawer-control-baseline.md
```

控件级 ImagePreviewer 基准：

```bash
dotnet run --project tools/performances/AtomUI.Performance/AtomUI.Performance.csproj \
  -c Debug --framework net10.0 --no-build -- \
  --suite imagepreviewer --count 60 \
  --markdown /tmp/atomui-imagepreviewer-control.md
```

ImagePreviewer 状态和生命周期验证：

```bash
dotnet run --project tools/performances/AtomUI.Performance/AtomUI.Performance.csproj \
  -c Debug --framework net10.0 --no-build -- \
  --verify-imagepreviewer-states
```

控件级 ScrollViewer 基准与状态验证：

```bash
dotnet run --project tools/performances/AtomUI.Performance/AtomUI.Performance.csproj \
  -c Debug --framework net10.0 --no-build -- \
  --suite scrollviewer --count 220 \
  --markdown /tmp/atomui-scrollviewer-control.md

dotnet run --project tools/performances/AtomUI.Performance/AtomUI.Performance.csproj \
  -c Debug --framework net10.0 --no-build -- \
  --verify-scrollviewer-states
```

Localization 运行时基线与状态验证：

```bash
dotnet run --project tools/performances/AtomUI.Localization.Performance/AtomUI.Localization.Performance.csproj \
  -c Debug --framework net10.0 --no-build -- \
  --suite localization --count 10 \
  --verify-localization-states \
  --markdown /tmp/atomui-localization-baseline.md
```

该工具直接使用编译后的 Catalog descriptor 和字符串表，不初始化控件主题，也不解析 XLIFF。指标口径如下：

- `Snapshot startup build` 测量使用预先构造的 descriptor 和翻译表建立 Registry 与初始语言索引的耗时和当前线程分配。切换与内存测量前会预热所有语言和目录。
- `ILocalizer.Get`: 预热后的强类型查询吞吐与分配；`--count` 会换算为至少 1,000 次调用。
- `Language switch commit`: 已预构建 Snapshot 之间切换的提交耗时、分配、资源通知和语言事件数量。
- `Snapshot memory`: 单轴 Catalog、unit、language 扫描及组合规模下的保留内存粗测、逻辑文本字节和 Snapshot slot 数量。`Retained KiB` 是 16 个同时存活 runtime 的平均值，仍受 GC 与进程噪声影响；线性规模判断以 `Logical text KiB` 和 `Snapshot slots` 为稳定信号。
- NuGet 包和 NativeAOT 发布体积必须从真实 `pack`/`publish` 产物记录，不使用进程内微基准估算。

Gallery 真实 `LineEditShowCase` 导航基准：

```bash
dotnet run --project tools/performances/AtomUI.GalleryPerformance/AtomUI.GalleryPerformance.csproj \
  -c Debug --framework net11.0 --no-build -- \
  --showcase lineedit --label optimized --cold-iterations 10 --iterations 30 --warmup 5 --timeout-ms 30000 \
  --markdown /tmp/lineedit-showcase-navigation-optimized.md
```

Gallery 真实 `IconShowCase` 导航基准：

```bash
dotnet run --project tools/performances/AtomUI.GalleryPerformance/AtomUI.GalleryPerformance.csproj \
  -c Debug --framework net11.0 --no-build -- \
  --showcase icon --label icon-baseline --cold-iterations 10 \
  --iterations 10 --warmup 5 --timeout-ms 30000 \
  --markdown /tmp/icon-showcase-navigation-baseline.md
```

Gallery 真实 `ImagePreviewerShowCase` 导航基准：

```bash
dotnet run --project tools/performances/AtomUI.GalleryPerformance/AtomUI.GalleryPerformance.csproj \
  -c Debug --framework net11.0 --no-build -- \
  --showcase imagepreviewer --label imagepreviewer \
  --cold-iterations 10 --iterations 40 --warmup 6 --timeout-ms 45000 \
  --markdown /tmp/atomui-imagepreviewer-gallery.md
```

Gallery 工具支持多个真实 ShowCase，常用例子包括 `lineedit`、`icon`、`button`、`space`、`select`、`cascader`、`drawer`、`groupbox`、`imagepreviewer`、`menu`、`breadcrumb`。`menu` 页面启用延迟加载，只物化视口及其 600 DIP 缓冲区内的示例（本工具窗口尺寸下为前 10 个），其余示例保持占位直到滚动到附近；ready 条件要求这些示例中的两个 SideNav 示例已显示（8 个项头和 8 个子项视口），避免把未完全显示的形态误判为完成。
导航由 Headless 指针在侧栏 `SideNav` 叶子项头上按下并抬起触发（Trigger 列为 `SideNavLeafClick`），与用户点击走同一激活事务。
展开祖先节点、滚动到可见、一次渲染 tick 和命中测试在 GC、分配基线和计时开始之前完成，计时只包含指针按下/抬起和等待路由就绪。
侧栏折叠或项头无法命中时回退到导航命令（`NavigateToCommand`）。
例如验证 Icon Phase 4 影响到的控件真实场景：

```bash
dotnet run --project tools/performances/AtomUI.GalleryPerformance/AtomUI.GalleryPerformance.csproj \
  -c Debug --framework net11.0 --no-build -- \
  --showcase select --label phase4-icon-slots \
  --iterations 10 --warmup 2 --timeout-ms 30000 \
  --markdown /tmp/select-showcase-navigation-phase4.md
```

### 全量 ShowCase 审计

`AtomUI.GalleryPerformance --audit` 在一个进程里依次导航全部（或 `--audit-showcases a,b,c` 指定的）ShowCase。
它只计导航触发和布局泵的时间与当前线程分配，就绪判定用的视觉树统计不计入，因此数字低于单页导航模式，两者不能混比。
`首次访问` 是进程内第一次进入该页，受访问顺序影响，不是冷进程数据。

- `--audit-full`：关闭 Gallery 的分批延迟挂载，物化页面上全部 ShowCaseItem。
- `--audit-loose-ready`：任意非空且形态稳定的路由即视为就绪，用于专用就绪条件已过期的 ShowCase。
- `--audit-reverse`：反向访问顺序，用来估计顺序对首次访问的影响。
- `--json` / `--markdown`：输出每页的 visual 数、类型分布、首次与稳态耗时、分配量。

```bash
dotnet build tools/performances/AtomUI.GalleryPerformance/AtomUI.GalleryPerformance.csproj -c Release --framework net11.0
dotnet .artifacts/bin/Release/net11.0/AtomUI.GalleryPerformance.dll --audit --audit-loose-ready \
  --iterations 12 --warmup 2 --timeout-ms 40000 \
  --json /tmp/atomui-audit.json --markdown /tmp/atomui-audit.md
```

### 单控件成本普查

`AtomUI.ControlBaseline` 每个类型建 `--count` 个实例（默认 100）放进 `WrapPanel`，减去空窗口底噪后给出单实例的
visual 数、耗时和分配量。`ContentControl` 填入字符串内容，`ItemsControl` 为空，所以它测的是默认关闭态的固定成本。
`--filter A,B` 只测指定类型名。
输出的 `gc/sample` 是计时区间内发生的 gen0 回收次数。前后对比时两侧次数不同，计时差异可能来自回收时机而非控件本身；
可用 `DOTNET_GCgen0size=0x40000000` 让计时区间内不发生回收，单独比较 CPU 工作量。前后对比应使用两份独立构建交替运行。
`cpu=` 列是计时区间内的进程 CPU 时间（含 GC 线程）。机器负载高时，它比墙钟时间更少受到等待 CPU 的影响，但仍会随 GC 并行度波动。负载高时以分配量为主要依据，耗时用多轮交替的配对比较判断方向。

`--frame-matrix <文件>` 对每个输入宿主，按 4 种 variant × 3 种 status × 8 种交互状态（以及 Large / Small 尺寸），输出内部输入 frame 与附加区的边框、背景、阴影、内边距、圆角和可见性。每种组合一行，两份构建的输出可直接 `diff`。

```bash
dotnet build tools/performances/AtomUI.ControlBaseline/AtomUI.ControlBaseline.csproj -c Release --framework net11.0
dotnet .artifacts/bin/Release/net11.0/AtomUI.ControlBaseline.dll --mode fluent --json /tmp/baseline-fluent.json
dotnet .artifacts/bin/Release/net11.0/AtomUI.ControlBaseline.dll --mode atomui --json /tmp/baseline-atomui.json
```

### 性能改动的视觉与泄漏守卫

性能改动必须视觉零差异、无资源泄漏。`run_perf_guards.sh` 把未优化构建（例如基点提交的 worktree）与当前构建放在一起检查：

```bash
tools/performances/run_perf_guards.sh <未优化构建的 Release 输出目录> .artifacts/bin/Release/net11.0 /tmp/perf-guard
```

- 页面视觉：`AtomUI.GalleryPerformance --audit --audit-full --snapshot-dir` 物化全部 ShowCaseItem，按整页高度截图；两侧各截两次。
- 状态视觉：`AtomUI.ControlBaseline --state-snapshots` 对每个控件类型渲染默认态、各视觉枚举取值（逐个）、常见视觉布尔属性、禁用态，
  以及强制的 `:pointerover`、`:pressed`、`:focus`、`:focus-within`、`:focus-visible`、`:checked`、`:selected`；能关的动效全部关闭。
- `compare_snapshots.py` 把同一构建两次截图之间不同的像素当作动画遮罩，其余像素必须完全一致；`away px` 列是离动画像素较远的差异，
  需要逐个解释。只靠两次截图的遮罩覆盖不全，动画附近偶有漏网像素时，重截几次确认是否稳定。
- 泄漏：`--leak-check N` 反复进入、离开每个页面后强制 GC，统计仍存活的页面实例；`AtomUI.ControlBaseline --leak` 对每个控件类型
  显示后关闭窗口再统计存活实例。`--leak-selftest` 故意保留实例，用来确认检测本身有效。候选构建的存活数不得多于基线。
- 状态截图默认先稳定 6 轮再截。环境变量 `ATOMUI_STATE_SETTLE_PASSES=60` 可以延长稳定轮数，让正在进行的过渡走完，用来区分“截到过渡中途”和“稳定差异”。
- 守卫不测时间；运行期间不要重新构建被检查的输出目录，也不要编辑正在执行的脚本。
- 可选的第 5～7 个参数是设计语言变体（`<设计语言> <明暗> <密度>`，取值见
  `AtomUI.GalleryPerformance --list-variants`）：页面截图、状态截图与泄漏检查都在该变体下进行。Gallery 页面经 Gallery 自己的
  菜单命令切换，并与解析器路径比对主题指纹（这一比对是设计语言重构期间的临时机制）；状态截图走同一个解析器路径。
- 环境变量 `SNAPSHOT_TOOL_ARGS` 追加到两种截图命令，`SNAPSHOT_COMPARE_ARGS` 追加到 `compare_snapshots.py`；默认为空，行为不变。
  - `--freeze-loading-icons`：截图前停止加载图标的持续旋转并复位角度，使同一构建的多次截图逐像素一致。基线构建也必须支持
    这个参数，否则两边一边旋转一边静止。
  - `--ignore-near-animation`：离自带动画像素 `--near`（默认 6）像素以内的变化照常列出但不计失败，更远的仍计失败。
- `REPEAT_UNSTABLE_PAGES=1` 对已观察到同构建帧差且首轮像素检查失败的页面，每侧补拍两次。比较器要求每一张补拍到齐，按真实的
  同构建帧差更新动画遮罩，尺寸和剩余稳定像素仍须相等。
- `NORMALIZE_PALETTE_NAMESPACE=1` 只用于设计语言迁移时与 M0 基线比较。候选工具抓拍 Palette 时把已批准改名的
  `PresetPalettes` 命名空间标签写为基线文字，正常运行时仍显示当前命名空间。
- 状态图和泄漏记录会核对两侧实际覆盖。设计语言守卫还检查 M0 已知的四项状态图采集失败名单。页面泄漏测量缺行、
  控件泄漏 JSON 缺项或候选新增测量错误均导致失败。

### 设计语言守卫

设计语言重构期间，用 `run_design_language_guards.sh` 对每个设计语言变体跑一遍上面的守卫，并比对全部编译后的 Token 取值：

```bash
tools/performances/run_design_language_guards.sh <基线构建的 Release 输出目录> .artifacts/bin/Release/net11.0 /tmp/dl-guard \
  [页面列表] [变体正则]
```

- 默认 48 个变体全跑；第 5 个参数是匹配 `--list-variants` 输出行的扩展正则，例如 `"^Shadcn.Nova "` 只跑 Nova 的 4 个变体。
- 自动带上 `--freeze-loading-icons` 与 `--ignore-near-animation`；状态截图的稳定轮数默认 40（`ATOMUI_STATE_SETTLE_PASSES`
  可覆盖），机器繁忙时 6 轮可能截到禁用按钮颜色过渡的中途。每次截图约多 11 秒。
- 取值比对：两边各运行一次 `AtomUI.GalleryPerformance --dump-tokens <dir>`（48 个变体 × 种子组合，共 484 个文件，格式同
  `tests/Shared/ThemeSnapshotDump.cs`），再由 `compare_token_dumps.py` 按键比对。同目录下存在
  `design_language_token_renames.txt`（每行 `旧键 -> 新键`）或 `design_language_token_exceptions.txt`（每行一个键）时自动带上；
  环境变量 `ALLOW_ADDED_TOKENS=1` 时，只有候选有的新键只列出、不计失败。
- 结果在输出目录的 `summary.txt`：每个变体一行 PASS/FAIL 与耗时，最后是取值比对与总结果。

## 扩展建议

- 新控件先补控件级 scenario，再补对应 Gallery showcase scenario。
- 多个控件共享的基础能力，例如 addon、popup、selector、虚拟化，应优先在控件级工具里做小样本和批量样本对照。
- 对用户可感知的打开、切换、弹出、滚动路径，应在 Gallery 工具里用真实页面复现。
