# ProgressBar 不确定进度实现方案

**2026-12-03 · 方案基线 `release/6.0`（`edb61e566`）**

第 1–6 节保留设计时的基线与验收计划。实施提交和已核对的验证结果见第 7 节。

## 1. 目标与交付范围

当任务仍在进行、完成比例未知时，四种桌面进度条都通过循环指示表达这一状态。获得实际进度后，业务可用同一个控件恢复确定进度。支持通过实例属性、绑定或样式配置指示段长度和 easing。

[Issue #555](https://github.com/AtomUI/AtomUI/issues/555) 报告的是线形进度条缺少 Gallery 示例。当前普通线形 `ProgressBar` 已支持横向和纵向扫动，使用 35% 的段长和 1.6 秒周期。`StepsProgressBar`、`CircleProgress` 和 `DashboardProgress` 继承了 `IsIndeterminate`，默认百分比会隐藏，已填充的轨道仍由数值决定。扩展三种形态以及新增配置属于本方案的新增功能。Gallery 的线形示例可以先独立交付。

交付范围包括四种 Desktop 控件的共用行为、默认主题消费、Gallery 示例及控件文档。横竖方向、已有圆弧分段与仪表盘缺口设置都在范围内。`ProgressStatus.Active` 的动效、移动端单独验收、全局减少动效机制、公开周期参数和新的主题扩展槽位另行评估。

## 2. 公共属性

三项属性由 `AbstractProgressBar` 统一注册。后两项为本方案拟新增的普通 `StyledProperty`，可通过 XAML、C#、Binding 和 Style Setter 设置。

| 属性 | 类型与默认值 | 契约 |
| --- | --- | --- |
| `IsIndeterminate` | 现有 `bool`，默认 `false` | 请求显示不确定进度。保留现有属性和 `:indeterminate` 伪类。 |
| `IndeterminateSegmentRatio` | `double`，默认 `double.NaN` | `NaN` 表示采用形态默认值。显式值必须满足 `0 < ratio < 1`，由属性注册校验。线形按可用长度，圆环按整周，仪表盘按扣除缺口的可用圆弧计量。分段量化为整格。 |
| `IndeterminateEasing` | `Avalonia.Animation.Easings.Easing?`，默认 `null` | `null` 使用线性节奏。有效曲线映射一轮内的时间相位，对分段表现为不同的停留节奏。各形态的循环周期与指示段长度独立于曲线。 |

本地值、绑定和样式按 Avalonia 属性优先级求值。清除实例值后回落到该实例的有效样式或注册默认值。普通进度状态可以预先设置这两项属性，并在进入不确定状态时消费。播放中更新比例或曲线时，用当前相位重新计算显示位置和长度，保留现有播放订阅。比例、easing 和形态设置均不写入 `Value`。

实例可直接指定段长与缓动。

~~~xml
<atom:ProgressBar IsIndeterminate="True"
                  IndeterminateSegmentRatio="0.30"
                  IndeterminateEasing="SineEaseInOut" />
~~~

默认线性使环形每一圈连续匀速。[Avalonia 的 easing 契约](https://docs.avaloniaui.net/docs/graphics-animation/easing-functions) 可直接复用。对于允许回摆或过冲的曲线，将有限输出限制在 `[0, 1]`，非有限输出回退到该帧的线性相位。

## 3. 状态与动效规则

### 3.1 数据与状态优先级

| 状态 | 轨道与进度信息 |
| --- | --- |
| `IsIndeterminate=false` | 走现有确定进度路径。 |
| `IsIndeterminate=true`，`Status=Normal/Active` | 显示循环或静态未知指示。隐藏默认百分比、按数值推导的完成图标及成功分段。保留显式的 `ProgressInfoContent`，例如「正在连接」。`Value=Maximum` 时也继续显示未知指示，直到应用切换模式或显式给出结果。 |
| 显式 `Status=Success/Exception` | 显式结果优先，停止未知指示。按现有规则呈现进度、结果颜色、图标和自定义内容。进度信息设置仍按现有方式生效。恢复到 `Normal/Active` 且仍请求不确定时，重新启用未知指示。 |

`Minimum`、`Maximum`、`Value`、`Percentage` 和根据数值设置的 `:completed` 继续表达业务状态。动画只驱动私有相位，不发出业务进度变化。退出有效的不确定状态时，首帧直接读当前有效的 `Value`，继承现有确定进度过渡规则。动画中传入的新进度值照常保留。

显式终态优先和未知期间抑制推导出的完成颜色属于组合态行为修正。现有调用方若依赖 `IsIndeterminate=true` 与显式完成或异常同时播放，应在评审时核对这些用法。属性、伪类名称、成功阈值语义和确定进度场景保持兼容。

### 3.2 各形态的轨道算法

设 `u` 为经过 easing 的归一化相位，`r` 为有效指示段比例。线形与仪表盘使用开口轨道。在归一化轨道上，起点为 `(1 + r) × u − r`，终点为起点加 `r`，显示该区间与 `[0, 1]` 的交集。这样指示段从起点进入，从终点退出，下轮回到起点。环形使用闭合轨道，固定段长随相位转一圈。

| 形态 | 默认段长与周期 | 播放规则 |
| --- | --- | --- |
| `ProgressBar` | 可用线长 35%，1.6 秒 | 沿当前轨道方向扫动。横向遵循既有 FlowDirection，纵向沿用当前纵向排布与行进方向。保留线帽和现有最小可见长度策略。可用轨道允许绘制时，将过小的显式比例提高到最小可见长度。 |
| `StepsProgressBar` | 格数 20%，1.8 秒。10 格时为相邻 2 格 | 以整格移动。沿既有步序进出两端，可见格数在边缘自然减少。 |
| `CircleProgress` | 整周 28%，1.6 秒。连续圆弧约 101° | 从顶部起步，固定长度的短弧按现有圆形方向约定绕行，经过接缝保持连续。启用圆形分段时，保留段间隔，高亮在最后一格与第一格之间环绕。 |
| `DashboardProgress` | 可用圆弧 35%，1.6 秒。默认 75° 缺口时短弧约 100° | 沿缺口两端之间的实际圆弧扫动，终点退出后从起点进入。启用分段时仍保留缺口和各段间隔，跨轮时按开口轨道顺序重启。 |

分段时，用 `Round(N × r, AwayFromZero)` 把比例换算为亮格数。`N ≥ 2` 时限制在 `[1, N−1]`，留出迁移空间。开口轨道的首个高亮索引为 `floor((N + K) × u) − K`，再与实际索引相交。闭合环形的首个索引为 `floor(N × u)`，并按格数取模。单格只需要明暗脉动。分段数据为空或几何暂无尺寸时等待正常布局，避免产生无效绘制。轨道画刷、分段画刷、厚度、圆角和缺口继续由现有属性和主题提供。

### 3.3 生命周期

- 有效不确定状态进入可见、已挂接、活动宿主时，按需启动一个 `MotionGate` 和一个 `PlayLoop`。同一实例只持有一份播放订阅。以线性时钟推进内部相位，渲染时再计算 easing，可在换曲线时复用同一播放实例。
- 祖先隐藏或实际活动源暂停时停止驱动，保留识别为未知的静态指示。开口轨道显示居中短段，环形显示固定短弧，分段显示居中亮格。再次允许播放时从起点开始一轮。退出模式、脱离树或销毁时释放 gate、样式订阅与模板引用，模板重套只把当前状态交给新部件。
- `EnableMotion` 和现有 `IsMotionEnabled` 继续控制常规属性过渡。功能性未知指示沿用现有线形运行条件，禁用态颜色也继续由主题决定。静态路径通过现有 `MotionActivity.Source` 驱动。本次沿用宿主活动源，并以真正隐藏祖先和活动源暂停验证生命周期。

## 4. 实现落点

| 模块或文件 | 职责 |
| --- | --- |
| [`AbstractProgressBar.cs`](../../../src/AtomUI.Controls/ProgressBar/AbstractProgressBar.cs) | 公共属性的 Avalonia 注册字段与 CLR 包装放进主声明公共属性区，添加 XML 契约说明。集中计算未知模式的有效状态，统一管理已有持续播放与模板生命周期。四种内置渲染路径通过内部入口启用一个共用相位，直接从基类扩展的其他控件保留原有行为。默认确定进度实例不创建 gate、动画、帧订阅或相位相关缓存。 |
| [`AbstractGeneralProgressBar.cs`](../../../src/AtomUI.Controls/ProgressBar/AbstractGeneralProgressBar.cs)、[`LineProgressPanel.cs`](../../../src/AtomUI.Controls/ProgressBar/LineProgressPanel.cs) | 迁移现有线形播放所有权，复用现有轨道矩形、最小长度以及只刷新填充部件的路径。对齐默认模板和无绘制面板时的 fallback，避免循环帧引起 owner 的重新测量。 |
| [`AbstractGeneralStepsProgressBar.cs`](../../../src/AtomUI.Controls/ProgressBar/AbstractGeneralStepsProgressBar.cs)、[`StepsProgressPanel.cs`](../../../src/AtomUI.Controls/ProgressBar/StepsProgressPanel.cs) | 用相位生成量化区间。复用已经存在的矩形和语义标记，仅在高亮区间变化时更新受影响的格。`Steps` 变化仍走现有子项同步，动画帧不新增或替换子项。fallback 用同一亮格计算。 |
| [`AbstractCircleProgress.cs`](../../../src/AtomUI.Controls/ProgressBar/AbstractCircleProgress.cs)、[`AbstractGeneralCircleProgress.cs`](../../../src/AtomUI.Controls/ProgressBar/AbstractGeneralCircleProgress.cs)、[`AbstractGeneralDashboardProgress.cs`](../../../src/AtomUI.Controls/ProgressBar/AbstractGeneralDashboardProgress.cs) | 连续圆弧保持稳定的轨道与中心线，采用相位驱动描边窗口的路径。优先验证用既有 `Path` 的 dash pattern 和 offset 提供闭环旋转或开口扫动，只在尺寸、厚度、缺口或比例变化时刷新路径配置。dash 值按有效描边厚度换算到笔画单位，起止和环接缝以实际 Skia 渲染校验。圆弧分段只在格索引变化时更新填充几何，保留现有轨道缓存。fallback 使用相同角度和裁剪规则。 |
| [`Themes/`](../../../src/AtomUI.Desktop.Controls/ProgressBar/Themes) | 保留四个 leaf ControlTheme 的类型键及既有 `BasedOn` 装载。有效状态可由样式表达的标签、图标、成功层和颜色在 AXAML 声明。运行时算出的轨道配置优先通过可达的编译绑定供给现有部件。确实需要代码协作时，注明无法由主题等价完成的原因，绑定由当前模板持有，退出模式和换模板时释放，恢复应用的原有优先级与值。 |

保留 `PART_ProgressTrack`、`PART_ProgressRail`、`PART_ProgressSuccess` 及现有语义样式的目标类型、路由和标记。连续圆弧的最低成本验证先确认环形接缝、仪表盘边界、描边帽和布局计数。如果原生 dash 路径无法满足其中一项，归因到该项，再选同一个轨道部件内的渲染刷新方式。避免让每帧重建轨道几何或改动模板契约。属性注册、强类型 easing、XAML 编译和现有主题资源沿用原入口，AOT 路径不加入反射、动态加载或新注册机制。

## 5. Gallery 与文档

1. 在线形版 `ProgressBarShowCase` 先加入「不确定进度」示例，展示 `IsIndeterminate` 与已知数值的切换。这张卡片是 #555 的交付物，使用已有的 `ShowCaseItem.DeferredContentTemplate` 和带类型的 ViewModel 绑定。
2. 三种新形态验收后，把它们加到同一张卡片。给其中一个实例展示显式比例和 easing，保留默认实例便于比较。切换到确定进度时统一显示可核对的数值。示例提供可读的状态标签，循环帧无需新增业务或辅助技术通知。补齐 `en-US`、`zh-CN`、`zh-TW`、`pt-BR` 四份 Gallery 文案。
3. 实现后同步 [`overview.md`](../../controls/desktop/feedback/progress-bar/overview.md) 与 [`implementation.md`](../../controls/desktop/feedback/progress-bar/implementation.md)。更新把 `IsIndeterminate` 描述成仅设置伪类的旧段落，记录四种形态、属性默认值、状态优先级和配置示例。主题继续使用现有画刷资源，本方案的两个实例属性不登记成新 Token。

## 6. 实施顺序与验收

| 任务 | 环境与前置 | 交付及验收 |
| --- | --- | --- |
| `PB-555-GALLERY` | 共享，复用现有线形实现 | 线形卡片与本地化文案。AC-01。 |
| `PB-555-CONTROLS` | 共享，评审同意 API 与状态组合规则后执行 | 公共属性、共用相位、四种轨道、默认主题及控件文档。AC-02 至 AC-06。 |
| `PB-555-GALLERY-VARIANTS` | 共享，消费前两项的卡片与已验收控件 | 卡片加入三种新形态及配置示例。AC-07。 |
| `PB-555-VIS-MAC` | macOS 桌面，消费全部 Gallery 及控件产出 | 真实 Gallery 窗口验收，留档模板、环境和观测结果。AC-08。 |

| 验收点 | 可观察判据 |
| --- | --- |
| AC-01 线形示例 | 用 Gallery 正常导航进入 ProgressBar。切换时轨道由滑动短段恢复到已知值，文案通过现有 Catalog 覆盖检查。 |
| AC-02 数据与状态 | 用非零起始范围对照开启前后的业务值、百分比、完成伪类与自定义内容。未知期间更新 `Value`，退出后显示当前值。分别检查 `Value=Maximum`、显式成功、异常与成功阈值的呈现，确认循环帧没有数值通知。 |
| AC-03 比例和 easing | 用相同的手动相位对照默认值、显式比例、线性和 `SineEaseInOut`。确认段长和周期独立，曲线改变采样位置。用 XAML Setter、绑定与 C# 赋值验证优先级、清除后的回落、非法比例和活动中更新。 |
| AC-04 轨道和方向 | 横线、竖线、一个 RTL 横线、10 格与单格、环形及环形分段、带缺口仪表盘及仪表盘分段各复用一条确定性相位序列。断言尺寸与裁剪、格索引、圆环接缝和缺口两端，所有新版形态至少覆盖一次循环回绕。 |
| AC-05 生命周期与成本 | 覆盖隐藏祖先、活动源暂停恢复、脱离重挂、关开模式和重套模板。活动控件最多一个循环，旧部件不再更新。普通进度不创建播放订阅，线形和连续圆弧的相位更新不反复测量 owner，分段在相同索引时不刷新。 |
| AC-06 主题与兼容 | 默认主题及一个仓库内已有预设消费同一公有契约。验证现有轨道目标仍能命中 Semantic Part 专用 Style，已知进度与现有叠加样式照常。确认类型化 Easing 的 Gallery AXAML 编译及 AOT 分析无新增相关诊断。 |
| AC-07 新形态示例 | 默认动画和带配置示例通过正常入口运行。显示未知时可辨认三个轨道动作，退出后显示同一实际进度，页面状态文案可读。 |
| AC-08 窗口验收 | 在当前 checkout 的本地 Gallery 核对真实动效，包括停留节奏、环形首尾连续、仪表盘跨轮留空缺口、分段亮块移动、离开页面停止工作以及返回后恢复。会话原型作为效果参考，真实窗口和控件树用于验收。 |

先用一次临时测试记录当前基线，确认三种形态只隐藏文字且仍填充确定数值。用同一套参数化用例覆盖新路径，复用已有播放与 `MotionGateTests` 验证。几何和生命周期优先用可控相位与可控活动源验证。Desktop 模板场景可放到已有 Gallery 测试项目的临时目录，复用其 Desktop 依赖。完成取证后清理临时用例、媒体和专用产物，再在清理后的工作树按实际改动范围合批验证。

~~~bash
python3 scripts/verification/test.py run --scope iterate \
  --path src/AtomUI.Controls/ProgressBar \
  --path src/AtomUI.Desktop.Controls/ProgressBar \
  --path controlgallery/AtomUIGallery/ShowCases/Feedback/ProgressBar
git diff --check
~~~

仅交付线形示例时，iterate 只传 Gallery 路径。当前的选测预览没有选中 `AtomUI.Controls.Tests`。完整实现验收时，若清理后的选测仍未覆盖现有 `MotionGateTests`，用下列精确筛选补齐复用机制的回归。

~~~bash
dotnet test tests/AtomUI.Controls.Tests/AtomUI.Controls.Tests.csproj \
  --framework net10.0 --filter 'FullyQualifiedName~MotionGateTests'
~~~

验收结果和测试去留集中写入本方案的交付记录或对应 PR，按[测试与验收规范](../../engineering/development/test-value-and-lifecycle.md)附上源码版本、环境、实际命令、结果与清理后复验。

## 7. 评审与当前状态

四种进度条、两个配置属性、Gallery 示例及四种语言的文案已由 `fc5c2e1f9` 交付（#555）。实现行为见[控件文档](../../controls/desktop/feedback/progress-bar/implementation.md#77-不确定进度)。

2026-12-03 的模块验证记录覆盖 MotionGate（13 项）、Shadcn 控件取值（47 项）和主题资产分析（393 项），共 453 项通过。该记录未列出 AC-01 至 AC-08 的逐项结果，尤其是 AC-08 真实窗口动效验收，仍需对应记录确认。
