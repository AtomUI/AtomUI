# ProgressBar 桌面版实现原理

本文档描述 ProgressBar 家族桌面版的内部基类分层、进度归一化、Semantic target 投影、百分比文本布局、状态图标、Token 边界和维护规则。公共设计与 API 契约见 [ProgressBar 桌面版架构设计](overview.md)，公开主题区域见 [ProgressBar Semantic Part 契约](semantic-part.md)，Token 语义见 [ProgressBar Token 设计](token.md)，变化记录见 [ProgressBar Changelog](changelog.md)。

## 1. 实现定位

ProgressBar 的实现基于 Avalonia `RangeBase`。AtomUI 负责把 `Minimum`、`Maximum`、`Value` 转换为百分比、线形尺寸、圆形角度、步骤数量、状态图标和真实 Semantic target。

本文档覆盖 `AtomUI.Controls` 中的抽象基类和 `AtomUI.Desktop.Controls` 中的四个具体控件。具体几何构造、token 默认值和 AXAML selector 仍应直接阅读源码；本文只记录维护者必须理解的稳定结构、状态流和不变量。

## 2. 源码文件结构

共享实现位于 `src/AtomUI.Controls/ProgressBar/`。基类处理数值、呈现状态和绘制计算，三个面板负责默认模板的布局。
`ProgressBarEnums.cs` 和 `ProgressBarPseudoClass.cs` 定义调用方和主题使用的状态。

桌面入口位于 `src/AtomUI.Desktop.Controls/ProgressBar/`。四个具体类提供各自的 Token 键和语义部件声明，
`Themes/` 包含共享样式与四个具体模板。设计语言在各自取值包的 `ProgressBar/` 目录中计算 Token。
Gallery 示例位于 `controlgallery/AtomUIGallery/ShowCases/Feedback/ProgressBar/`。

## 3. 核心类职责

| 类型 | 职责 |
| --- | --- |
| `AbstractProgressBar` | 从范围和状态推导百分比、信息类型、伪类，管理不确定进度的播放与停止。 |
| `AbstractLineProgress` | 测量文字、图标和自定义内容，确定方向、档位与外置标签的空间。 |
| `AbstractGeneralProgressBar` | 计算线形填充、内嵌标签位置和默认文字颜色。 |
| `AbstractGeneralStepsProgressBar` | 计算单格尺寸、亮格区间与画刷，观察可通知的画刷列表。 |
| `AbstractCircleProgress` | 计算圆形尺寸、中心信息、连续与分段圆弧，复用几何。 |
| `AbstractGeneralCircleProgress` | 定义从正上方起始的闭合轨道和循环方式。 |
| `AbstractGeneralDashboardProgress` | 从缺口大小和方向计算开口轨道的起点、跨度与循环方式。 |
| `LineProgressPanel`、`StepsProgressPanel`、`CircleProgressPanel` | 各自排列轨道和信息区。分步面板还管理运行时创建的矩形。 |

## 4. 状态与数据流

`RangeBase` 管理范围和业务值。`CalculateProgressRatio` 将范围内的值转换为比例，
`Percentage` 发布对应百分比。空轨、完成和标签颜色使用同一基准。动画相位只驱动绘制，不写入业务属性。
显式成功或异常压过不确定模式，数值到顶仍保留 `:completed`。

`InfoKind` 选择一种信息内容。自定义内容优先，默认信息关闭或正在绘制未知进度时隐藏内置信息。
确定进度在线形内嵌模式保留百分比，其余情况按状态选择异常图标、成功图标或百分比。
每个选项还受对应的可见性开关和可用空间约束。控件只在需要百分比时格式化 `ProgressText`。
`IsProgressInfoPresented` 决定是否预留空间，测量与排列使用相同条件。

## 5. 生命周期与模板接入

四个模板都通过模板绑定取得百分比、自定义内容及其模板、图标和画刷。线形和圆形主题用
`InfoKind` 选择对应的图标模板。普通进度只保留空的图标呈现器，退出结果状态时释放由主题提供的图标。
应用显式设置的图标由应用持有。信息内容、状态和默认值均遵循属性优先级。

根节点移除时，`ReleaseTemplateParts` 逐层释放面板、路径和信息区引用。清空模板可能没有后续的
`OnApplyTemplate`。动态样式在控件上计算有效值，再由模板绑定投射给子节点，避免旧部件继续监听控件状态。
重新挂载时重新读取方向、尺寸和当前资源。默认模板缺少必要绘制部件时，控件直接绘制对应形态，
计算比例和几何时复用相同入口。

| 资源 | 建立与释放 |
| --- | --- |
| 尺寸 Token | 进入逻辑树后按模式创建 `OwnerTokenSet`，模式切换或离开逻辑树时释放。 |
| 内嵌文本底色 | 只跟踪当前实例的实色画刷。画刷替换、退出内嵌或离树时停止旧跟踪。 |
| 逐格画刷 | 进入视觉树后监听 `INotifyCollectionChanged`，换源先解绑旧集合，离树时解除。普通列表通过替换触发更新。 |
| 步块 | 面板挂载时同步个数和语义标记，离树时解除对控件的属性订阅并清空步块。 |
| 动画 | 每个活动实例只保留一个循环。失去有效可见性或活动状态时暂停，离树或退出模式时释放订阅和 `MotionGate`。 |

## 6. 交互与事件处理

进度控件展示外部计算的值。Gallery 的增减按钮、模式切换和 Upload 的上传回调都只更新输入属性。
进度控件本身不处理任务、键盘选择或表单提交。值更新不依赖重新创建模板或切换页面。

## 7. 内部算法与关键流程

### 7.1 进度归一化

比例为 `(value - Minimum) / (Maximum - Minimum)`，限制在 0 到 1。上下限相等时按完成处理。
`SuccessThreshold` 为 `NaN` 表示关闭成功段，否则将终点限定到已完成部分再归一化。分段显示将比例乘以格数，
用 `Math.Round` 取整，恰好在两个整数中间时取偶数。成功段、填充和轨道共用此坐标系。

### 7.2 线形布局

`GetTrackBounds` 从可用矩形中扣除外置信息和间距，并将轨道沿厚度方向居中。
`GetOuterInfoBounds` 给出外置标签的位置。内嵌模式按填充长度计算起点、中心或终点偏移，
短进度时将偏移限制在轨道范围内。竖向内嵌文本旋转 90°，自定义内容保留自己的方向。
`ProgressInfoPresenter` 将自定义内容的尺寸变化报告给控件，避免父级 Canvas 忽略子项尺寸变化。

`LineProgressPanel` 只排列当前轨道、填充、成功段和信息区。数值本身不强制控件重新测量。
标签尺寸、信息类型或有效厚度变化时才更新对应的布局约束。显式尺寸使用当前 Token 计算档位阈值，
主题提供的最小尺寸可由调用方覆盖。

### 7.3 步骤线形

单格长度取 `StepLength` 或当前档位预设，并受 `ProgressStepMinWidth` 约束。
厚度取 `StrokeThickness` 或默认厚度，横竖方向共用这两个量。总长度为
`Steps × 单格长度 + (Steps - 1) × 间距`，再加外置信息占用的空间。

`StepsProgressPanel` 在数量变化时只增减尾部矩形。进度变化只改写亮格区间差集。
画刷来源、范围、阈值或模式变化会重新投射画刷。成功画刷优先，其余已完成格按索引读取
`StepBrushes`，列表不足或当前条目为 null 时回落到 `StrokeBrush`。未完成格使用 `RailBrush`。直接绘制时仅未完成格填充底轨，透明画刷的效果与模板一致。

### 7.4 圆环和仪表盘

`CircleProgressPanel` 用短边减去描边厚度，得到三个路径共用的正方形视口，信息区单独居中。
圆环从 −90° 开始，跨度为 360°。仪表盘从缺口中心角加一半缺口角开始，跨度为 `360° - GapDegree`。
角度始终按物理坐标顺时针计算。连续轨道的填充角等于当前跨度乘以比例，更新缺口无需再改一次进度。

轨道几何的键包含视口、起点、跨度、分段数和间隔。填充及成功段还区分归一化终点或取整后的格数。
连续进度、分段进度和移动窗口共用弧段参数。每格可绘制角度为 `跨度 / StepCount - StepGap`，
小于等于零时没有可绘制的弧段。每个缓存只保留当前结果。

### 7.5 不确定进度

`AbstractProgressBar` 以一个内部线性相位驱动四种形态。实际绘制时先通过 `IndeterminateEasing` 映射相位，再按
`IndeterminateSegmentRatio` 计算轨道窗口。线形和仪表盘将窗口裁到开口轨道内，环形将窗口沿整周推进。
步骤进度和圆弧分段把比例量化为整格，单格用明暗脉动表示。

线形面板只重新排列填充部件。步骤面板复用原有矩形，只更新高亮变化的格。圆弧模板沿用原有 `Path` 部件，
连续模式复用中心线并移动描边窗口，分段模式按亮格范围复用 Geometry。主题负责把描边参数绑定到部件。

`MotionGate` 按挂树状态、有效可见性和宿主活动源控制 `PlayLoop`。暂停时显示静态未知指示，退出模式和脱离树时释放
播放。常规 `Value` 和画刷过渡仍使用 `IsMotionEnabled`。

## 8. 资源、性能与 AOT 边界

具体主题使用各自的 Token 键，共享主题通过当前控件获得全局 Token。线形、分步和圆形复用一种状态模型，
保留各语言的轨道厚度、圆角和配色。主题内使用类型化模板绑定及生成的语义样式，过渡声明在样式 Setter 中。
运行时矩形使用生成的标记，无需反射发现类型。

## 9. 维护不变量

- 数值、状态和未知进度的相位分别更新。禁止将视觉进度写回任务值。
- 模板和直接绘制使用相同的可用弧段、完成格数和成功段上限。
- 信息开关属于调用方。空间变化只能改变有效呈现，不能清除绑定。
- 每个部件由其面板负责排列。模板移除后旧节点应可回收，重新挂载只建立一份订阅。

## 10. Semantic Part 映射

| Owner | body | rail | track | indicator |
| --- | --- | --- | --- | --- |
| `ProgressBar` | 静态 `LineProgressPanel` | 静态 Border | 静态 Border | 静态 Panel |
| `StepsProgressBar` | 静态 Panel | 不声明 | runtime Rectangle，数量始终等于 Steps | 静态 Panel |
| `CircleProgress` | 静态 Panel | 静态 Shape，连续或组合分段 Geometry | 静态 Shape，连续或组合分段 Geometry | 静态 Panel |
| `DashboardProgress` | 静态 Panel | 静态 Shape，连续或组合分段缺口 Geometry | 静态 Shape，连续或组合分段缺口 Geometry | 静态 Panel |

四个 concrete owner 的同名 Part 不跨 owner 复用；`StepsProgressBar` 按官方 steps Semantic DOM 不声明 rail。
静态 marker 使用 `Classes.semantic-*="True"`；Steps runtime track marker 使用 `StepsProgressBarSemanticParts.TrackClass`，
不写重复字符串。

body 是 owner 模板 target；已声明的 rail、track 和 indicator 是 body 的直接 logical child，descriptor route 固定为
`/template/ .semantic-body > .semantic-<part>`。默认 ControlTheme 不消费 `.semantic-*`，只使用既有属性、伪类、Name 和 Token。

## 11. 测试与验证

状态工具 `AtomUI.Performance --verify-progressbar-states` 检查范围、伪类、内嵌标签坐标、结果图标及重套模板。
`--suite progressbar` 提供四种形态的实例化与布局测量。Gallery 使用 `AtomUI.GalleryPerformance --showcase progressbar`
验证真实页面导航。主题资产由 `MigratedFamilyAnalyzerGateTests` 检查。

行为变更需要覆盖非零起点、跨零和零跨度、动态厚度和缺口、集合替换、业务值在未知模式中的变化及恢复、
隐藏祖先、暂停、重挂和实际样式命中。跨语言验收同时核对当前主题、有效 Token 与最终渲染。

## 配色与对比度

内嵌标签在空轨上首选 `InnerLabelColor`，在进度段上首选 `ColorTextLightSolid`。控件以画刷基础值区分主题与应用设置。
主题画刷从两种候选色中选择可读颜色。应用提供的实色画刷按当前背景和调色板求解，显式设置的候选色按原值使用。
渐变画刷回落到前景色。主题把计算结果作为 `PercentageLabelBrush` 的默认值，调用方的样式和局部值仍然生效。
详见[实例配色与对比度](../../../../architecture/systems/theming/instance-surface-contrast.md)。
