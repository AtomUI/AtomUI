# 实例配色与对比度基础设施

2026-12-08 · 已批准（三项决定均按建议）· 已实施，Mobile 除外，见第 7 节

> 本文保留设计过程与实施记录。现行规范见[实例配色与对比度](../../architecture/systems/theming/instance-surface-contrast.md)。

本文补齐[品牌色、控件状态与对比度的取值架构](2026-11-29-brand-color-contrast-architecture-design.md)中尚未落地的一层：**控件实例在运行时提供颜色**时，前景与底色如何求值。主题编译期的取值（设计语言 `DeriveGlobal`、控件 `IControlTokenRule.Apply`、`[ControlTokenSurface]` 成组写入）保持不变。实施后需要同步[多设计语言控件配色与对比度规范](../../engineering/development/control-color-contrast-guidelines.md)第 1 节的第三行。

## 1. 问题

Badge 页的绿色计数、Ribbon 预设色和自定义语义样式显示黑字（2026-12-08 Gallery 截图）。原因是徽标的实例底色走 `SurfaceForegroundBinding.ForSolidLabel` → `ColorContrast.OnSolid`：白字低于 4.5∶1 时直接二选一取黑。同一个框架里，实底 Tag 对同样的输入使用 `ColorContrast.FitBrandSurface`：先在色阶的相邻色里找能让白字达标的底色，找不到才用深字。两条路径给出不同的画面。

这不是一个控件的疏漏。凡是实例在运行时带来颜色的地方，每个控件都自己完成以下五步，并各自选择了算法：

1. 把输入（预设名、状态名、hex、`Color`、画刷）解析成颜色；
2. 找到这个颜色所在的色阶（相邻色、浅染、描边色）；
3. 从当前控件视图读取首选前景、浅/深墨色和背板；
4. 按绘制用途选择算法并求值，同时保留显式值；
5. 订阅主题快照，在颜色、主题或挂载变化时重算，再写回模板消费的属性。

编译期这五步已经有唯一的落点。运行期没有共用设施，所以同类问题会在不同控件上反复出现。

## 2. 全局盘点

范围：`src/` 下所有在运行时读取实例颜色并计算前景或底色的位置，以及只换底色却没有适配前景的位置。主题编译期的约 100 个取值规则文件不在本次迁移范围内，它们已经遵循成组写入契约。

| 控件 | 实例输入 | 现有算法 | 问题 |
| --- | --- | --- | --- |
| Tag（Solid） | `TagColor`：预设 / 状态 / hex | `FitBrandSurface`，预设与自定义传第 7、8 级色；状态不传相邻色 | 状态实底无法走白字优先，色阶来源与 Badge 不一致 |
| Tag（其余变体） | 同上 | `FitForeground`，合成 `ColorBgContainer` 背板 | 正确，作为"固定底上的文字"基线 |
| CountBadge、RibbonBadge、FloatButton 徽标 | `BadgeColor`、`RibbonColor`：预设 / 状态 / hex | 2026-12-08 起控件侧用白字优先原型调底色，Adorner 绑定 `OnSolid` 兜底 | 原型已修复画面；解析、墨色读取、主题订阅仍是控件私有实现 |
| Button（预设色） | `Color` 预设 | `SurfacePalette.FitBrand(preset.Shades)`，三态 | 正确，作为"多态实底"基线 |
| Button（Primary + 应用画刷） | 应用替换的 Background 资源 | `PrimaryLabel` → `OnSolid` | 与 Badge 同类：直接黑白二选一，不走白字优先 |
| Button（Default / 其他） | 同上 | `FitTextOnFixedFills`、`UseBrandSurface`、`FitForeground` + 半透明余量 | 规则正确，但用途选择散在控件代码中 |
| ToolTip、FloatButton 的 `TooltipColor` | `PresetColor`、`Color` | 只写 `ColorBackground`，前景固定为 `ToolTipColor` | **不适配前景**：Yellow、Lime、Gold 等浅色预设上是白字 |
| ListBox、ListView、TransferListView 选中项 | 实例 `ItemSelectedBg` 画刷 | `SurfaceForegroundBinding.ForSelection` → `FitForeground` | 正确；按 2026-11-29 §8 计划迁入 Shared，尚未执行 |
| ProgressBar 百分比标签 | `StrokeBrush` / `GrooveBrush` | `SelectMostReadable` 在两种墨色中取较高者 | 无门槛、无背板合成、不保留显式值 |
| Tour 关闭图标 | 按钮底与表面 | 私有转换器，`MinimumIconContrast`，合成背板 | 规则等价于"图形 3∶1"，但独立实现 |
| Avatar | 应用设置的 `Background` | 前景固定为 `AvatarColor` | 不适配前景；antd 演示同时设置前景与底色，需定义只设底色时的行为 |
| AtomUI.Mobile `BadgeAdorner` | `BadgeColor` | 前景固定 | 与桌面 Badge 同类（2026-11-29 §8 已列为首个移动接入点） |

不涉及前景对比的实例颜色不在范围内：DotBadge、Timeline 圆点、Rate、Separator 线色、QRCode（扫码对比是另一类约束）、ColorPicker 色块、BorderBeam。

由此可以归纳出三类不一致：

- **同一用途选了不同算法。** "彩色实底上的标签"在 Tag 是白字优先，在 Badge（修复前）和 Button 应用画刷路径是黑白二选一。
- **同一颜色解析出不同色阶。** 状态色在 Tag 不带相邻色，在 Badge（修复后）带 Hover/Active；预设色的取法在 Badge、Tag、ToolTip、Button 各写一遍。
- **有的路径根本没有适配。** ToolTip、Avatar、Mobile Badge 换了底色，前景仍是主题默认值。

## 3. 设计决定

**运行期与编译期使用同一套用途和算法，只是输入到达的时间不同。** 共享层负责"解析颜色 → 取色阶 → 读墨色 → 按用途求值 → 跟踪主题"，控件只声明部位、用途和写回位置。Core 的颜色算法保持纯函数，不感知控件和设计语言名称。

### 3.1 绘制用途

用途决定门槛和"能不能动底色"。控件按模板实际绘制的内容声明用途，不再直接挑 `ColorContrast` 的某个函数。

| 用途 | 门槛 | 可调成员 | 对应现有算法 | 典型部位 |
| --- | --- | --- | --- | --- |
| `SolidLabel` | 文字 4.5∶1 | 底色沿色阶调整，再选前景 | `FitBrandSurface(adjacentShades)` | 实底 Tag、CountBadge、Ribbon、彩色 ToolTip |
| `SolidLabelStates` | 文字 4.5∶1，三态取最低 | 三态底色 + 共用前景 | `SurfacePalette.FitBrand(shades)` | Button 预设、Button 应用画刷 |
| `LabelOnFill` | 文字 4.5∶1 | 只调前景 | `FitForeground` / `FitOnFixedFills` | 浅染 Tag、列表选中文字、Avatar、进度标签 |
| `IndicatorOnFill` | 图形 3∶1 | 只调前景 | `FitForeground(minimum: Indicator)` | 列表勾标、Tour 关闭图标 |

规则沿用现行规范：半透明底先与背板合成（颜色 Alpha × `Brush.Opacity`）；渐变、图像、未知背板保留原画刷；显式值优先，冲突时保留固定成员；共用前景按所有状态的最低比值验收。

### 3.2 设计语言可以替换算法

现行架构要求"当前选中的设计语言和取值包决定如何配色"，但运行期路径目前把算法写死在控件里。方案沿用 MotionScheme 的做法：

- `DesignLanguage` 新增可重写的 `SurfaceContrastScheme`，按用途返回 `SurfaceStateSolver`（已有的公开委托类型）。
- 基类返回框架默认规则，即上表的"对应现有算法"。AntDesign、PrimeNG、Shadcn 默认不重写，画面与现在一致；之后若某语言要照搬原色（例如 antd 在预设色上一律白字），在自己的语言包里重写，不改控件。
- 编译期规则也可以从同一 Scheme 取 solver，保证同一语言在编译期和运行期对同一用途给出相同结果。这一步是可选收口，不阻塞运行期迁移。

### 3.3 组成部分

| 部分 | 职责 | 位置 |
| --- | --- | --- |
| `SurfaceUsage` 枚举、`SurfaceContrastScheme` | 用途目录与按语言选择的 solver | `AtomUI.Core`（`AtomUI.Media` / `AtomUI.Theme.Languages`） |
| `InstanceColor` | 解析预设名、状态名、hex、`Color`、纯色画刷；一处维护预设与状态名单 | `AtomUI.Controls.Shared/Paint` |
| `SurfaceScale` | 由快照给出颜色的色阶：主色、可调相邻色（预设与自定义取第 7、8 级，状态取 Hover/Active）、浅染（第 1 级）、浅描边（第 3 级）、文字色（第 7 级） | 同上；`PresetColorPalette` 从 `AtomUI.Controls` 下移到这里 |
| `SurfaceInks` | 按控件视图读取首选前景、浅墨、深墨与背板（有效 Global，带控件 slot），以及它们是否为显式值 | 同上；吸收本次的 `SolidLabelInks` 与 Tag 的 `SolidTagInks` |
| `InstanceSurface.Resolve` | 输入 `SurfaceScale` + 用途 + 墨色 + 各成员的固定标记；经 Scheme 取 solver；输出底色（逐态）与前景（逐态） | 同上；吸收本次的 `SolidLabelSurface` |
| `InstanceSurfaceTracker` | 挂载时订阅主题快照，颜色、主题、挂载变化时重算；结果相等时不写；卸载时释放 | 同上；取代各控件自写的 `s_themeTokenResolver.Subscribe` 片段 |
| `ContrastAwareForegroundBinding` | 模板侧只知道一支实例画刷时，按 `LabelOnFill` / `IndicatorOnFill` 适配前景，保留显式资源与禁用前景 | `AtomUI.Controls.Shared/Data`，即 2026-11-29 §8 计划，由 `SurfaceForegroundBinding` 迁入 |

依赖方向不变：Core ← Shared ← Controls ← Desktop / Mobile。Shared 已对 Controls、Desktop、DataGrid 开放内部可见性，Mobile 按 §8 的既有安排接入。

### 3.4 两条交付路径的分工

- **控件路径**：凡是**可能改变底色**的用途（`SolidLabel`、`SolidLabelStates`）必须在控件里求值，因为只有控件知道颜色名和色阶。控件把底色和前景作为本地值写入现有的 `Calculated*` / Adorner 属性，主题经非触发 Setter 投射，样式与本地值优先级不变（Tag 现行做法）。
- **模板路径**：模板只拿到一支画刷、没有色阶时，只能调整前景。`ContrastAwareForegroundBinding` 处理这类情况，并作为控件路径的最后一道保护：控件路径已经让浅色字可读时，绑定原样保留。

这条分工直接排除了 Badge 修复前的结构：只有一支画刷的绑定，被用来处理本该调整底色的用途。

### 3.5 显式值

统一用"来源"表达显式身份，不用颜色相等推断：

- 控件属性上的本地值或样式值（Avalonia 优先级）→ 固定；
- 当前作用域实际命中的配置或资源覆盖（`ThemeTokenResourceProvider.FindSource` / `SourcedResource.IsFixed`）→ 固定；
- 其余为语言默认值，可调。

Button 现有的 `IsFixedPaint`、绑定中的 `TryFindExplicitTokenResource`、Tag 依赖的属性优先级，都收敛为 `SurfaceInks` 和 `InstanceSurface` 输入上的 `SurfaceColor.IsFixed`。

## 4. 迁移

按风险从低到高，每步删除对应的旧实现，不保留并行路径。

| 步骤 | 内容 | 预期画面变化 |
| --- | --- | --- |
| 1 | 建立 Shared 的 `InstanceColor`、`SurfaceScale`、`SurfaceInks`、`InstanceSurface`、`InstanceSurfaceTracker` 与 Core 的 `SurfaceUsage`、默认 Scheme；把 `PresetColorPalette` 下移；长期测试覆盖解析、色阶、用途映射、固定成员和订阅释放 | 无 |
| 2 | Badge 家族（CountBadge、RibbonBadge、FloatButton 徽标）改用设施，删除 `BadgeColorUtils` 的颜色解析与本次的 `SolidLabelSurface` | 无（与 2026-12-08 修复后一致） |
| 3 | Tag 改用设施；状态实底统一带 Hover/Active 相邻色 | 状态实底 Tag 在白字可读的相邻色存在时改为白字（例如 error），需逐语言截图确认 |
| 4 | Button：预设路径改为 `SolidLabelStates`；Primary + 应用画刷路径从 `OnSolid` 改为 `SolidLabelStates`（白字优先） | 应用把主按钮底色换成中等亮度颜色时，可能由黑字变为白字、底色微调；显式前景不变 |
| 5 | ToolTip 与 FloatButton `TooltipColor` 接入 `SolidLabel` | 浅色预设与自定义色由不可读白字变为可读配色 |
| 6 | `SurfaceForegroundBinding` 迁入 Shared 为 `ContrastAwareForegroundBinding`；ListBox、ListView、TransferListView、Badge Adorner 改用；ProgressBar 标签、Tour 关闭图标、Avatar 改用 `LabelOnFill` / `IndicatorOnFill` | ProgressBar 标签可能换色；Avatar 仅在只设底色、默认前景不可读时变化 |
| 7 | 规范与文档：改写控件配色规范第 1 节第三行，增加"实例颜色接入"小节；更新 Badge、Tag、Button、ToolTip 的 implementation 文档 | 无 |
| 8 | Mobile：发布含该设施的 Shared 包后，`BadgeAdorner` 接入 | 移动端徽标与桌面一致 |

步骤 3～6 改变既有画面，每步单独提交，便于回看和回退。

## 5. 验收

1. **长期测试（Core / Shared）。** 用途 → solver 映射；三种语言默认 Scheme 的输出与迁移前一致；预设、状态、hex、画刷的解析与色阶；浅/深主题；半透明合成；渐变保留；同值显式覆盖的加入与撤销；冲突时保留固定成员；主题切换与卸载后的订阅释放。
2. **结构检查。** 控件源码中不再直接调用 `ColorContrast.OnSolid`、`FitBrandSurface`、`ColorUtils.Readability` 来做实例配色；每个实例颜色都能追到一处 `InstanceSurface.Resolve` 或一处 `ContrastAwareForegroundBinding`。
3. **画面。** AntDesign、PrimeNG、Shadcn × 浅/深主题，逐控件截图：预设 13 色、状态 4 色、自定义深浅各 2 色、显式前景、禁用。逐项记录前景/底色的实测对比度，以及无法达到门槛的颜色（如金色只能用深字）。
4. **临时测试。** 具体控件的验收用例放在 `tests/*/Temporary/`，验收后删除（现有 `BadgeSolidLabelTests` 并入）。
5. **性能。** 2 万项虚拟化列表滚动与切换主题时，默认画刷复用、零重复求值的既有记录不退化。

## 6. 需要确认的决定

1. **语言可替换算法（3.2）是否纳入本期。** 纳入则运行期也遵守"语言决定配色"，代价是 Core 多一个 Scheme 类型；不纳入则运行期固定使用框架规则，以后再加。建议纳入，因为 Badge 讨论中已经出现"AntDesign 是否照搬原色"的需求。
2. **状态实底 Tag 改为带相邻色（步骤 3）。** 这会改变现有状态实底 Tag 的画面，但能与 Badge、Button 的状态色统一。
3. **Avatar 只设底色时是否适配前景。** antd 不适配，由使用者自己设置前景；按框架规范应适配。建议适配，但保留显式前景。

## 7. 实施记录

2026-12-08 按第 6 节的建议实施。与方案的差异如下。

| 项 | 实际做法 | 原因 |
| --- | --- | --- |
| Solver 形状 | 新增 `SurfaceSolver(SurfacePalette, SurfaceStateInputs, ReadOnlySpan<Color> shades)`，未复用 `SurfaceStateSolver` | 实例颜色带自己的色阶，需随调用传入；编译期规则的 `SurfaceStateSolver` 不变 |
| 种子与画刷 | 3.5 节补充：实例命名的颜色是可调种子，应用提供的画刷与资源是固定值 | Button 的"主按钮 + 应用画刷"路径因此保留应用底色，只按 `SolidLabel` 在语言墨色间选择，不调整底色（第 4 节步骤 4 原写"底色微调"不成立） |
| `SolidLabel` 的固定底色 | 全部底色固定时，可读的首选前景保留，否则在语言浅色、深色墨色中择优，再退到黑白 | `FitBrandSurface` 会以白字替换可读的深色首选前景，不符合"固定表面优先保留语言文字色" |
| 半透明余量 | Button 的 0.06 余量移入 `SurfaceSolvers.TextOnFixedFills`（`TranslucentTextMargin`） | 渲染合成取整对所有半透明文字底相同 |
| Button 主色与状态色 | 语言取值规则经本语言规则配对（后续见 7.6），运行期不再调用 `ColorContrast.UseBrandSurface` | 这两类是语言发布的色阶，不是实例颜色 |
| `SurfaceScale` | 只提供主色与两个相邻色；浅染、描边仍由 Tag 色表提供 | 目前只有 Tag 消费浅染和描边 |
| 相邻色方向 | `SurfaceScale` 取第 6 号色在较暗一侧的两个相邻色：浅色色板为第 7、8 号，暗色色板为第 5、4 号；Tag 实底改用同一来源 | 多语言复验时发现暗色主题的第 7、8 号色比第 6 号更亮，白字优先找不到候选，绿、青、橙等实底 Tag 与 ToolTip 一律变成深色字。修正后暗色主题保持白字，浅色主题结果不变 |
| 底色与前景同一次求值 | 徽标家族由控件把求出的前景经 `InstanceLabelColor` 随底色交给 Adorner，`OnSolidFill` 在前景 Token 未被显式设置时原样使用 | 多语言复验时发现 PrimeNG、Shadcn 暗色下自定义 `#696FC7` Ribbon 为黑字：控件按白字求了底色，Adorner 却按 Ribbon Token 视图的 `ColorTextLightSolid`（语言为浅色主色配的深色墨）另选前景 |
| Tour 关闭图标 | 转换器无法解析语言，使用框架 `IndicatorOnFill` 规则；结果可能是首选色向中性色的调和，而非原回退画刷 | MultiBinding 转换器没有 owner |
| Avatar（第 6 节决定 3） | **未接入** | Ant Design 默认 `AvatarBg` 为半透明灰，与白字的默认配对约 1.8∶1。模板绑定无法区分主题底色和应用底色，接入会把所有默认头像改成深色字。需要先提供"底色来自应用"的来源信息再接入 |
| Mobile `BadgeAdorner` | 未接入 | 需要发布含本设施的 Shared 包，跨仓库进行 |

新增与删除的代码位置：

- Core：`Media/SurfaceUsage.cs`（`SurfaceUsage`、`SurfaceSolver`、`SurfaceSolvers`）、`Theme/Languages/SurfaceContrastScheme.cs`、`DesignLanguage.SurfaceContrastScheme`。
- Shared：`Paint/InstanceSurface.cs`（`InstanceColor`、`SurfaceScale`、`SurfaceInks`、`InstanceSurface`、`InstanceSurfaceTracker`）、`Paint/PresetColorPalette.cs`（自 `AtomUI.Controls/Primitives` 迁入，命名空间不变）、`Data/ContrastAwareForegroundBinding.cs`。
- 删除：`AtomUI.Desktop.Controls/Primitives/SurfaceForegroundBinding.cs`，以及 2026-12-08 的 `SolidLabelSurface` 原型。

### 7.1 接入情况

| 控件 | 部位 | 用途 | 路径 |
| --- | --- | --- | --- |
| Tag | Solid 及 Filled 状态实底 | `SolidLabel` | 控件 |
| Tag | Filled、Outlined 浅染与描边 | `LabelOnFill` | 控件 |
| CountBadge、RibbonBadge、FloatButton 徽标 | 标签 | `SolidLabel` | 控件，Adorner 上叠加 `OnSolidFill` |
| Button | 预设色实底 | `SolidLabelStates` | 控件 |
| Button | Default 实底、状态文字 | `LabelOnFill` | 控件 |
| Button | 应用替换的主按钮底色 | `SolidLabel`（固定底色） | 控件 |
| ToolTip、FloatButton `TooltipColor` | 气泡文字 | `SolidLabel` | 控件 |
| ListBox、ListView、TransferListView | 选中文字 / 勾标 | `LabelOnFill` / `IndicatorOnFill` | 模板 |
| ProgressBar | 内嵌百分比标签 | `SolidLabel`（固定底色） | 控件 |
| Tour | 关闭图标 | `IndicatorOnFill`，框架规则 | 转换器 |

Button 的主色与状态色实底是语言发布的色阶，不属于实例颜色；其文字由语言取值规则经本语言规则配对（7.6），运行期不改写。

尚未接入：

- **AtomUI.Mobile `BadgeAdorner`**：需发布含本设施的 Shared 包后在移动端仓库接入。

### 7.2 长期测试与验收

| 层级 | 要求 | 现有测试 |
| --- | --- | --- |
| 求值规则 | 每个用途的框架规则：沿色阶移动、可读底色保留、无可读相邻色取深色墨、固定底色保留可读首选前景、显式前景保留、半透明余量、图形门槛、无语言时的规则映射 | `tests/AtomUI.Core.Tests/Media/SurfaceSolverTests.cs` |
| 种子与色阶 | 预设、状态、别名、颜色值、未知输入；浅色与暗色色板的相邻色方向 | `tests/AtomUI.Controls.Shared.Tests/Paint/InstanceColorTests.cs`、`SurfaceScaleTests.cs` |
| 编译后的主题 | AntDesign、PrimeNG、Shadcn × 浅色、暗色：每个预设的相邻色均比底色暗，标签对比度不低于 4.5∶1 | `tests/AtomUIGallery.Tests/Theme/InstanceSurfaceAppearanceTests.cs`（不提交，见第 8 节末） |
| 具体控件 | 预设、状态、自定义深浅色、显式前景、禁用、主题往返 | 放在 `tests/*/Temporary/`，验收后删除 |
| 画面 | 各内置语言与预设 × 浅色、暗色 × 常规、紧凑，逐部位记录前景与底色的实测对比度，以及无法达标而使用深色墨的颜色 | 验收记录 |

### 7.3 多语言复验结果

2026-12-08，Gallery 实际页面，AntDesign（浅/深 × 常规/紧凑）、PrimeNG Aura（浅、深、深紧凑）、PrimeNG Nora（浅、深）、
Shadcn Vega（浅、深、深紧凑）共 12 个变体：

- Badge 基础、Ribbon、语义样式，Tag 彩色、状态，Button 颜色变体共 72 张渲染全部检查。
- ToolTip 14 个预设色 × 12 个变体共 168 组，对比度均不低于 4.5∶1；暗色变体全部为白字，浅色变体中 Gold、Yellow、Lime 用深色字。
- 自定义 `#696FC7` Ribbon 12 个变体均为白字，最低 4.52∶1。
- Button 实底 12 个变体不透明底色均不低于 4.5∶1；Shadcn Danger 的半透明底色合成后为 4.56∶1 至 6.85∶1。
- PrimeNG Aura 暗色的状态实底 Tag 与 Danger 按钮为浅色底配深色字，是该语言自身的状态色设计，对比度达标。

### 7.4 方案复评后的修正

2026-12-08 复评发现六处缺陷，全部修正：

| 缺陷 | 修正 |
| --- | --- |
| 控件路径的首选前景一律取 `ColorTextLightSolid`，没有取部位的前景 Token | 首选前景取绘制部位的前景 Token（CountBadge `TextColor`、Ribbon 的 `ColorTextLightSolid` 视图、ToolTip `ToolTipColor`）：`SurfaceInks.ReadPreferred` |
| 应用显式设置文字 Token 时，底色仍按白字调整 | 显式 Token 以固定前景传入，底色为它调整 |
| 编译期与运行期未共用同一规则 | `TokenEvaluationContext.SurfaceSolver(usage)`；三种语言的 CountBadge、RibbonBadge、Tag、ToolTip、Avatar、ListBox、ListView 取值规则改用它；`SurfaceSolverExtensions.OnFixedFill` |
| 用户无法要求按原色绘制 | 新增可继承附加属性 `ColorFit.Mode`（`Fit` / `Preserve`），Badge、Ribbon、FloatButton、Tag、Button 预设色、ToolTip 支持 |
| 缺少底色来源，Avatar 无法接入 | `ContrastAwareForegroundBinding.OnInstanceFill`：主题把底色发布在 `ThemeBackground` 并投射到 `Background`，仅应用底色时求值；Avatar 接入 |
| 徽标家族每次刷新都写入新画刷 | `BadgeColorUtils.SetSolidIfChanged`，颜色未变时不写回 |

复评中核实的风险成立：控件以配置单独固定暗色外观时，色阶取了作用域的浅色色板。`SurfaceScale` 改为按控件视图的外观取色阶。

同类问题一并修正：Tag 的浅染与描边颜色由 Tag 色表读取，色表改为按“快照 × 控件视图外观”建立，自定义色的色板也按控件视图外观生成。

复评修正后重新验证（同 12 个变体）：ToolTip 168 组均不低于 4.5∶1；自定义 `#696FC7` Ribbon 均为白字，最低 4.52∶1；Button 不透明实底均达标，
Shadcn Danger 半透明底与修正前相同；三种语言 × 浅/深的实底状态 Tag 共 24 个均不低于 4.5∶1。临时测试覆盖：保持原色、显式文字 Token、
Avatar 主题配对与应用底色、控件单独固定暗色外观（CountBadge、Tag 三种变体）。

### 7.5 第二次复评后的修正

| 问题 | 修正 |
| --- | --- |
| 规范第 6 节规则 3（模板路径可改写不可读的默认前景）与规则 4（主题配对不得改写）矛盾；列表与徽标绑定未声明底色来源 | 规则 3 改为主题配对一律不改写。ListBox 新增 `ThemeItemSelectedBg` 并投射到 `ItemSelectedBg`，ListBox、ListView、TransferListView 的选中文字与勾标改用 `OnInstanceFill`；徽标 Adorner 的 `OnSolidFill` 不再自行求值，只在控件路径交来前景时使用它 |
| `DeriveGlobal` 的上下文没有语言信息 | `DeriveGlobalCore` 接收语言描述与语言列表，编译器传入；新增编译级测试 |
| 设施行为只有临时测试 | 新增长期测试 `tests/AtomUIGallery.Tests/Theme/InstanceSurfaceBehaviorTests.cs`（保持原色及其继承、首选前景的显式身份、显式前景下的底色、主题底色不改写而应用底色求值、实例前景交接与显式 Token 和禁用态、单独固定外观的色阶）与 `tests/AtomUI.Core.Tests/Media/SurfaceContrastSchemeTests.cs` 的全局求值用例 |
| 公开 API 缺少使用文档 | Badge、Tag、Tooltip、Button 概览，主题定制指南“实例颜色与可读性”，编写设计语言指南“自定义控件配色” |
| 性能未测 | Release 下单次求值：自定义色 9.5 µs / 216 B，预设色 8.2 µs / 120 B，其中色板生成 1.1 µs / 96 B；缓存色板只能节省约一成，未加缓存。1,000 个已实现的自定义色控件在主题切换时约 9.5 ms，虚拟化列表只为已实现项求值 |
| ToolTip 不跟随宿主 `ColorFit.Mode` 变化 | 静态订阅该属性变化，宿主的打开中的 ToolTip 立即重新求值 |

### 7.6 一致性矩阵复审后的修正

按第 8 节矩阵逐格复审，修正全部未满足的格：

| 缺陷 | 修正 |
| --- | --- |
| 状态色 Button 的文字只有一个 `ColorTextLightSolid`，运行期改写语言配对 | Button 新增 `SuccessColor`、`WarningColor` 标签 Token（`DangerColor` 已有）；各语言 12 条 Button 系取值规则最后调用 `ButtonSolidLabels.Fit`，按 `SolidLabelStates` 以 `OnFixedFills` 为三态配对；Shadcn 配方的 Danger 按下底改为软底 `ColorErrorBgHover` |
| PrimeNG 列表勾标、Tag 主色文字、Tour 浅色墨直接调用 `ColorContrast` | 改用 `context.SurfaceSolver(IndicatorOnFill / LabelOnFill / SolidLabel)` |
| Tour 关闭图标在转换器中以框架规则改写主题配对 | 删除 `TourCloseIconBrushConverter`；新增 Token `PrimaryCloseIconHoverColor`，由语言规则按 `IndicatorOnFill` 在悬停、按下底上配对 |
| CandidateList 选中文字覆盖为未求值的 `ItemSelectedColor` | `CandidateListItemThemeBindings.SelectedForeground`（`OnInstanceFill` 属性形式，`LabelOnFill`） |
| ProgressBar 主题进度条的标签被改写，候选 Token 的显式身份丢失 | 新增 `ThemeStrokeBrush` / `ThemeGrooveBrush` 并投射；以基础值判定来源，主题进度条按 Token 声明的候选配对，应用进度条按 `SolidLabel` 求值；候选带显式身份；数值离开 0 时重新求值 |
| `OnInstanceFill` 属性形式不检查显式前景 Token | 新增 `labelToken`：计算前景等于该 Token 的显式值时保留；Tag 传 `ColorTextLightSolid`，ToolTip 传 `ToolTipColor` |
| DotBadge 直接订阅主题、每次写回 | 使用 `InstanceSurfaceTracker`（仅命名颜色），`SetSolidIfChanged` |
| ToolTip 打开期间宿主的 `Color` / `PresetColor` 变化不生效 | 静态订阅两属性，重新求值 |
| Tag 自行按名称查色表 | 经 `InstanceColor.TryParse` 解析后按预设、状态查表 |
| FloatButton 计数徽标的前景 Token 未从绘制部位读取 | 传入徽标部位；部位创建后重新求值 |
| `CalendarRangeBar.Background` 上的标签固定为 `ColorTextLightSolid` | 每条范围条按 `SolidLabel` 选墨；显式 `RangeBarLabelForeground` 与显式 `ColorTextLightSolid` 保留 |

真实控件的临时检查：`tests/AtomUIGallery.Tests/Temporary/InstanceSurfaceMatrixTests.cs`（ProgressBar 主题与应用进度条、数值离开 0、
Tag 显式标签 Token、ToolTip 宿主颜色变化、CalendarRangeBar 三种底色、DotBadge 跟踪条件、三语言 × 明暗的 Tour 关闭图标），以及
`InstanceSurfaceControlTests` 的状态色 Button 与 Shadcn Danger 用例。

### 7.7 独立复审后的修正

另一位审查者不参照本矩阵，从源码重建入口清单后逐格复审，发现七处不满足，全部修正：

| 缺陷 | 修正 |
| --- | --- |
| Tag 的模板绑定只声明 `ColorTextLightSolid`，无色 Tag 显式设置的 `DefaultColor` 在应用底色上被改写 | `labelToken` 改为按控件状态取值的委托；Tag 记录当前文字来自的 Token（有色实底、浅染描边状态色、无色时的主题文字 Token） |
| FloatButton 默认计数徽标以自身作用域的 `ColorError` 替换徽标部位的底色，与部位文字不成对 | 删除该主题值；只有实例颜色时写入底色，否则清除，部位保留 `IndicatorColor` 与 `TextColor` 配对（规范 §6 规则 7） |
| CalendarRangeBar 与 ProgressBar 的应用底色标签不随主题切换、不随可变画刷变化 | 两者在存在应用底色时使用 `InstanceSurfaceTracker`，并以新的 `SolidFillObserver` 订阅可变画刷（规范 §8） |
| CandidateList 选中文字未声明来源 Token | 宿主主题发布 `ItemSelectedColorTokenKey`（AutoComplete 三种主题、Mentions 为各自的 `OptionSelectedColor`，默认 `ColorText`）；AutoComplete、Mentions 实现文档写明用途 |
| ProgressBar 在控件中直接比较可读性以选择主题候选 | Core 新增 `SurfaceSolvers.ThemeCandidate`（规范 §6 规则 8） |
| Tag、CountBadge、Ribbon、FloatButton 对无法解析的颜色也跟踪主题 | 以 `InstanceColor.TryParse` 判定（`BadgeColorUtils.IsInstanceColor`） |
| Tag 在 `InstanceColor` 之后又按字符串匹配状态名 | 状态求值改为接收 `InstanceStatusColor` |

审查同时指出的规范缺口已补入规范：两个候选的主题配对（§6 规则 8）、控件代码构建部位的生命周期（§8、§10.3）、依状态或宿主
而变的前景 Token（§5.4）、显式状态色作文字（§5.4）、宿主借用部位（§6 规则 7）、`DeriveGlobal` 全局颜色对的边界（§7）。

真实控件的临时检查（`InstanceSurfaceMatrixTests`）新增：无色 Tag 显式 `DefaultColor`、描边状态 Tag 的显式状态色文字、Tag 仅解析成功时
跟踪、三语言 FloatButton 默认徽标与 CountBadge 同一配对、范围条随主题切换、ProgressBar 随可变画刷、带范围条的 Calendar 布局收敛。

### 7.8 适用范围补全

复审列出的七处底色入口逐一核对并接入：

| 入口 | 结论与修正 |
| --- | --- |
| `ListBox` / `ListView` / TransferListView 的 `ItemHoverBg` | 应用可设置。ListBox 新增 `ThemeItemHoverBg` 并投射；悬停文字改为 `OnInstanceFill`（`LabelOnFill`），只为应用底色求值；三种语言 9 条列表取值规则以 `LabelOnFill` 配对 `ItemHoverColor`。CandidateList 设置 `ThemeItemHoverBg`，键盘高亮项文字按宿主发布的 `ItemColorTokenKey` 求值 |
| Button 的 `Background` | 应用可设置。基础值不是外观中的状态底色时，Button 按 `SolidLabel` 为各状态文字求值并写入外观；显式文字成员、应用 `Foreground` 与禁用态保留；订阅可变画刷 |
| `SelectTag.TagBackground` | 所属类型为内部类型，应用无法设置，不纳入。核对中发现其底色直接写入 `Background`，Tag 的模板绑定把主题底色当作应用底色改写文字；改为写入 `CalculatedBackground` |
| `TreeViewItemHeader.NodeSelectedBackground` | 所属类型为内部类型，应用无法设置，不纳入；选中文字为主题配对 |
| `HighlightableTextBlock.HighlightBackground` | 公开且只来自应用。高亮文字按 `LabelOnFill` 求值，文本块上显式设置的 `HighlightForeground` 保留；跟踪主题并订阅可变画刷 |
| CheckableTag 的 `Background` | 应用可设置。各状态发布 `ThemeBackground`、`ThemeLabel`，文字经 `OnInstanceFill`（`SolidLabel`），按状态取文字 Token；三种语言的取值规则配对选中三态与悬停文字 |
| ColorPicker 色板勾标 | 色块颜色来自应用。勾标改为 `OnApplicationFill`（`IndicatorOnFill`），`#AAAAAA` 上不再是 2.3∶1 的白色 |

设施随之调整：`ContrastAwareForegroundBinding` 以基础值判定来源（颜色过渡不再在动画帧上改写文字），没有基础值时取有效值；新增
`OnApplicationFill`。临时检查（`InstanceSurfaceMatrixTests`）新增：ListBox 悬停的主题配对与应用底色、ListView 悬停、Button 两种应用
底色与显式 `Foreground`、CheckableTag 主题配对与应用底色、高亮文字与显式前景、三种色块的勾标。

### 7.9 补全后的复审修正

对 7.8 的独立复审发现六处问题，全部修正：

| 问题 | 修正 |
| --- | --- |
| 模板路径在主题状态切换时，消费属性先于主题底色属性通知，按旧主题底色把新主题底色当作应用底色求值一帧 | 求值时读取主题底色与首选前景的当前值（规范 §6 规则 4） |
| Button 把外观之外的主题底色（禁用、弹出层打开、SearchEdit 附加按钮、Tour 按钮、SearchButton）当作应用底色 | 新增内部属性 `ThemeFill`，这些样式发布并投射；去掉按启用状态判定的捷径，以透明度表现禁用时保留求出的文字 |
| HighlightableTextBlock 卸载时仍跟踪主题；应用样式设置的 `HighlightForeground` 不算显式；继承前景过渡时每帧重建文本 | 卸载时显式释放；按有效值的优先级判定显式；继承前景变化只重新着色高亮片段 |
| CheckableTag 取值规则未带全局 Token 的显式身份 | 改用 `target.FromGlobal` |
| SelectTag 继承了 Tag 的文字 Token，与其实际文字 `ColorText` 不符 | SelectTag 声明 `ColorText` |
| Cascader 过滤列表用 ListBox 的悬停文字配 ListView 的悬停底色 | 改为 ListView 的同一对 |

临时检查新增：主题底色不被当作应用底色（禁用按钮、SearchEdit 错误状态附加按钮）、Shadcn 以透明度禁用时保留求出的文字、
高亮文本卸载释放与应用样式前景、CheckableTag 状态切换期间不出现求出的文字。

### 7.10 整体复评后的修正

整体复评（盘点全部公开画刷与颜色属性，并独立复审方案整体）后修正：

| 问题 | 修正 |
| --- | --- |
| ToggleSwitch `GrooveBackground`、OptionButton `Background` / `OutlineCheckedFill`、Window `TitleBarFrameBackground` 上的文字不随应用底色求值 | 三者按主题底色来源模式接入：主题发布底色与文字（`ThemeGrooveBackground` / `ThemeContentColor`、`ThemeBackground` / `ThemeOutlineCheckedFill` / `ThemeLabel`、WindowTitleBar 的 `ThemeBackground` / `ThemeLabel`）并投射，文字只为应用底色求值；Linux 客户端装饰下标题栏透明时，Window 把实际绘制的底色交给 `PaintedBackground`。三种语言以本语言规则配对开关选中内容、选项按钮选中文字与标题文字 |
| 子类控件的控件路径退回快照 Global，两条路径可能按不同控件视图配对 | `SurfaceInks.ControlSlot(snapshot, element)`：类型层次中最近的注册类型，否则继承的 Token owner；控件路径与模板路径共用 |
| 运行期按作用域变体选规则，编译期按控件变体 | 控件快照保存编译时的 `DesignVariant`；`SurfaceInks.ViewSlot` 携带控件视图，运行期按其变体选规则 |
| 新增或撤销与当前值相同的显式文字 Token 时，属性形式的绑定不重新判断 | 有 `labelToken` 时订阅资源作用域变化 |
| SolidLabel 在固定的半透明底色上没有半透明余量 | `WhiteFirst` 固定底色分支加 `TranslucentTextMargin` |
| 规范：§5.4 相等与显式的关系、§8 订阅范围与“挂载”含义、语言可替换范围、类型化种子、使用边界、内容容器 | 已写入规范（§1、§3.1、§5.1、§5.3、§5.4、§7、§8、§9） |
| 实施记录关于 Button 主色仍用 `UseBrandSurface` 的旧描述 | 已更正 |
| 关键保证只有临时测试，“编译期与运行期规则相同”的测试只与自身比较 | 见下方长期测试 |

新增测试（合成部位与纯函数）。其中提交到仓库的只有 Core 与 Shared 测试项目中的部分；Gallery 与 Controls 测试项目中的
文件按仓库的提交检查（新增于这些项目的测试类视为控件测试）不提交，与临时检查一样在验收后删除：

- `tests/AtomUI.Core.Tests/Media/SurfaceContrastSchemeTests.cs`：规则随所问的变体选择、无答复的语言继承基语言的规则、
  单独固定外观的控件保留编译时的变体、无快照时取框架规则（替换原先与自身比较的测试）。
- `tests/AtomUI.Core.Tests/Media/SurfaceSolverTests.cs`：`ThemeCandidate` 只在两个候选中选择、固定半透明底色上的
  SolidLabel 半透明余量。
- `tests/AtomUIGallery.Tests/Theme/InstanceSurfaceContractTests.cs`（不提交）：计算前景的显式 Token 保留且在资源作用域变化
  （含同值显式的新增与撤销）时重新读取、`OnApplicationFill` 总是求值、颜色过渡帧不被当作应用底色、新主题底色不按
  旧主题底色判定、渐变底色不求值、可变画刷的变化通知与退订、长期存在的应用画刷不使已移除的部位存活、两条路径共用的
  控件视图（派生类型取基控件视图，未注册元素取 Token owner）。

按“长期测试只用合成部位”的约定，以下控件专属的保证仍只由临时检查证明，验收删除临时测试后不再有测试：Button 的
`ThemeFill` 来源判定、FloatButton 借用部位不替换默认底色、ToolTip 跟随宿主的颜色与 `ColorFit.Mode`、DotBadge 只为
命名颜色跟踪、各控件的主题底色投射（ListBox、ListView、CheckableTag、OptionButton、ToggleSwitch、WindowTitleBar、
ProgressBar、CalendarRangeBar、HighlightableTextBlock、ColorPicker 色板）。

核对中发现：注册控件的派生类型附加到可视树时会被 Token 资源拒绝（“未在主题 Schema 中注册”），所以“派生控件读取
基控件视图”目前只对查找本身成立；派生控件的整体支持不属于本设施的范围。

### 7.11 复评修正后的核对

对 7.10 的修正再做独立核对，修正：

| 问题 | 修正 |
| --- | --- |
| 非激活窗口标题被配对为纯黑（暗色为纯白），反而比激活标题醒目 | 非激活界面不受门槛约束：取值规则不配对 `InactiveColor`，主题在非激活状态直接取它，不在应用底色上求值（规范 §5.4） |
| 控件视图先按类型再按 Token owner，SelectTag、SelectCandidateList 的墨色取自 Tag / ListView 视图而背板与显式键取自宿主 | 先取 Token owner，再取类型层次 |
| 图片预览对话框以主题值设置 `TitleBarFrameBackground`，被当作应用底色；Linux 客户端装饰下没有底色时以透明判定 | 新增 `ThemeTitleBarFrameBackground` 发布与投射，Window 将其作为标题栏的主题底色交出；无底色时 `PaintedBackground` 取标题栏的主题底色 |
| 编译器为无配置的控件复用父单元格只比较外观，单元格记录的变体可能不是子作用域的 | 比较完整变体 |
| 应用底色上每次求值都发布新画刷 | 颜色相同时沿用上次的画刷 |
| 主题底色属性先于投射通知时，按旧底色判定一帧 | 投射尚未到达时，背景仍是上一支主题画刷，也视为主题底色 |
| `WhiteFirst` 固定底色分支可能以更差的墨色替换首选墨色 | 只在新墨色在各状态上更可读时替换 |
| ToggleSwitch 的不确定状态取了未选中的文字 Token | 与主题一致，只有 `IsChecked=False` 取未选中 Token |

长期测试新增：主题底色先于投射通知时仍判定为主题底色、颜色相同时不重复发布。临时检查新增：ToggleSwitch、OptionButton
（Solid 与 Outline）、WindowTitleBar（激活标题在应用底色上、非激活标题保持主题色）。

### 7.12 保留的主题配对

按用户决定，未选中开关的内容颜色保留语言的值（AntDesign 为白色，与 antd 一致），不经本语言规则配对：配对后为深色字
（约 6∶1），保留后为浅灰轨道上的白字（约 1.8∶1）。它是主题配对，运行期不改写；应用设置 `GrooveBackground` 时仍按
`SolidLabel` 求值。规范第 7 节据此允许语言保留有意的低对比配对，并要求注明。

## 8. 一致性矩阵

2026-12-08。行是 `src/` 中全部实例颜色入口，列是正式规范的规则；每格给出满足方式与证据，`—` 表示不适用。

规则：R1 不直接调用 `ColorContrast` / `Readability`（§1）；R2 部位声明用途并写入实现文档（§3、§10.1）；R3 种子经
`InstanceColor` 解析（§5.1）；R4 色阶取暗侧邻色、按控件视图外观（§5.2）；R5 首选前景来自部位 Token 并带显式身份（§5.3、
§5.4）；R6 支持 `ColorFit.Mode`（§5.6）；R7 底色与前景同一次求值（§6 规则 2）；R8 主题配对不改写、声明底色来源（§6 规则
3、4）；R9 未变不写回（§6 规则 5）；R10 仅有实例颜色时跟踪、使用 `InstanceSurfaceTracker`（§8、§10.7）；R11 编译期同一规则
（§7）。

| 入口 | R1 | R2 | R3 | R4 | R5 | R6 | R7 | R8 | R9 | R10 | R11 |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Tag 实底（预设、自定义、状态） | ✓ | ✓ tag/implementation | ✓ a | ✓ b | ✓ c | ✓ | ✓ Calculated* | ✓ d | ✓ 相等跳过 | ✓ | ✓ TagTokenRule |
| Tag 浅染、描边 | ✓ | ✓ | ✓ a | ✓ b | — | — | ✓ | ✓ d | ✓ | ✓ | ✓ 主色文字 |
| CountBadge | ✓ | ✓ badge | ✓ | ✓ | ✓ e | ✓ | ✓ f | ✓ g | ✓ h | ✓ | ✓ CountBadgeTokenRule |
| RibbonBadge | ✓ | ✓ badge | ✓ | ✓ | ✓ e | ✓ | ✓ f | ✓ g | ✓ h | ✓ i | ✓ RibbonBadgeTokenRule |
| FloatButton 计数徽标 | ✓ | ✓ float-button | ✓ | ✓ | ✓ e | ✓ | ✓ f | ✓ g | ✓ h | ✓ i | ✓ |
| FloatButton 点状徽标、DotBadge | ✓ | ✓ | ✓ j | ✓ 原色 | — | — | — | — | ✓ h | ✓ s | — |
| Button 预设色实底 | ✓ | ✓ button | ✓ 预设枚举 | ✓ k | ✓ IsFixedPaint | ✓ | ✓ | ✓ | ✓ | ✓ t | — |
| Button Primary、Default、状态色 | ✓ | ✓ button | — | — | ✓ | — | — | ✓ l | ✓ | — | ✓ u |
| Button 非实底变体 | ✓ | ✓ button | — | — | ✓ | — | — | ✓ l | ✓ | — | — |
| ToolTip、FloatButton TooltipColor | ✓ | ✓ tooltip | ✓ | ✓ | ✓ v | ✓ m | ✓ | ✓ n | ✓ SetPaint | ✓ | ✓ ToolTipTokenRule |
| Avatar | ✓ | ✓ avatar | — | — | ✓ AvatarColor | — | — | ✓ o | ✓ | — | ✓ AvatarTokenRule |
| AvatarGroup 折叠头像 | ✓ | ✓ avatar | — | — | ✓ | — | — | ✓ p | ✓ | — | ✓ |
| ListBox、CandidateList | ✓ | ✓ list-box、auto-complete、mentions | — | — | ✓ q | — | — | ✓ q | ✓ | — | ✓ ListBoxTokenRule、PrimeNG 勾标 |
| ListView、TransferListView、SelectCandidateList | ✓ | ✓ list-view、transfer | — | — | ✓ | — | — | ✓ r | ✓ | — | ✓ ListViewTokenRule |
| ProgressBar 内嵌标签 | ✓ w | ✓ progress-bar | — | — | ✓ w | — | — | ✓ x | ✓ | ✓ x | — |
| CalendarRangeBar 标签 | ✓ | ✓ calendar | — | — | ✓ y | — | — | ✓ 底色只来自应用 | ✓ | ✓ y | — |
| Tour 关闭图标 | ✓ | ✓ tour | — | — | — | — | — | ✓ z | — | — | ✓ TourTokenRule |
| ListBox、ListView 悬停文字 | ✓ | ✓ list-box、list-view、transfer | — | — | ✓ | — | — | ✓ q | ✓ | — | ✓ 9 条列表规则 |
| Button 应用 `Background` | ✓ | ✓ button | — | — | ✓ IsFixedPaint | — | — | ✓ aa | ✓ | ✓ t | — |
| CheckableTag | ✓ | ✓ checkable-tag | — | — | ✓ ab | — | — | ✓ ab | ✓ | — | ✓ CheckableTagTokenRule |
| HighlightableTextBlock 高亮 | ✓ | ✓ text-block | — | — | ✓ ac | — | — | ✓ 底色只来自应用 | ✓ | ✓ ac | — |
| ColorPicker 色板勾标 | ✓ | ✓ color-picker | — | — | — | — | — | ✓ 底色只来自应用 | ✓ | — | — |
| ToggleSwitch 内容 | ✓ | ✓ toggle-switch | — | — | ✓ ad | — | — | ✓ ad | ✓ | — | ✓ ToggleSwitchTokenRule |
| OptionButton 文字 | ✓ | ✓ option-button | — | — | ✓ ae | — | — | ✓ ae | ✓ | — | ✓ OptionButtonTokenRule |
| Window 标题 | ✓ | ✓ window | — | — | ✓ af | — | — | ✓ af | ✓ | — | ✓ WindowTitleBarTokenRule |

证据。“设施契约”指 `tests/AtomUIGallery.Tests/Theme` 中以合成部位验证设施行为的测试，不代表某个控件已接入；这些文件与
`BadgeColorTests` 因仓库提交检查不提交，与临时检查一同在验收后删除；
控件接入由列出的临时检查（`tests/AtomUIGallery.Tests/Temporary`）证明，验收后删除。

- a. `InstanceColor.TryParse` 一次解析，再按预设、状态查 Tag 色表；色表按控件视图外观建立。
- b. `SurfaceScale.Resolve`（`AbstractTag.SolidShades`）；状态色经其生成色阶。设施契约：`SurfaceScaleTests`、
  `InstanceSurfaceAppearanceTests`、`A_Status_Name_Moves_Along_The_Darker_Side_Of_Its_Own_Scale`、
  `A_Control_With_A_Fixed_Appearance_Reads_The_Scales_Of_That_Appearance`。临时检查：`Solid_Status_Tags_Read`、
  `A_Tag_With_A_Fixed_Dark_Appearance_Matches_A_Dark_Scope`。
- c. `ColorTextLightSolid` 经 `SurfaceInks.ReadPreferred` 读取，显式时固定；自身状态色 Token 显式时底色固定。设施契约：
  `The_Preferred_Ink_Carries_Whether_Its_Token_Is_Explicit`、`An_Explicit_Preferred_Ink_Is_Kept_And_The_Fill_Is_Fitted_For_It`。
- d. 应用 `Background` 经 `TagThemeBindings.LabelForeground`（`OnInstanceFill` 属性形式，`labelToken` 取 `AbstractTag.LabelTokenKey`）。
  设施契约：`A_Public_Background_Wins_Over_The_Computed_Fill_And_Gets_A_Fitted_Label`。临时检查：
  `A_Tag_Label_Token_Set_Explicitly_Is_Kept_On_An_App_Background`、`An_Explicit_Default_Tag_Color_Is_Kept_On_An_App_Background`、
  `An_Explicit_Own_Status_Color_Is_Kept_As_Outlined_Text`。
- e. `LabelTokenKey` / `BadgeLabelTokenKey` 经 `ReadPreferred`，从绘制部位（Adorner、FloatButton 徽标部位）读取。FloatButton 无实例
  颜色时不替换部位底色。临时检查：`An_Explicit_Label_Token_Is_Kept_And_The_Fill_Is_Fitted_For_It`、
  `The_Default_FloatButton_Badge_Keeps_The_Count_Badge_Pair`。
- f. `InstanceLabelColor` 随底色交给 Adorner。设施契约：
  `The_Solid_Label_Path_Draws_The_Control_Label_Unless_The_Token_Is_Explicit_Or_The_Part_Disabled`。临时检查：
  `A_Custom_Ribbon_And_Badge_Label_Comes_From_The_Same_Decision_As_The_Fill`、`BadgeSolidLabelTests`。
- g. `OnSolidFill` 不求值，只用控件交来的前景或主题前景。
- h. `BadgeColorUtils.SetSolidIfChanged`（徽标家族与 DotBadge）。测试：`BadgeColorTests.An_Unchanged_Fitted_Color_Raises_No_Property_Change`。
- i. 仅有可解析的 `RibbonColor` / `BadgeColor` / `TagColor` 时跟踪。临时检查：`A_Tag_Tracks_The_Theme_Only_For_A_Parsable_Color`。设施契约：`The_Tracker_Resolves_On_Start_Follows_Themes_And_Catches_Up_After_A_Detached_Switch`。
- j. `BadgeColorUtils.CalculateColor` 经 `InstanceColor`，含 `info` / `processing`。测试：`BadgeColorTests`。
- k. 预设色板与相邻色按控件视图外观经 `SurfaceScale`；Preserve 时三态固定。设施契约：
  `Fixed_State_Fills_Are_Kept_And_Share_A_Label_That_Reads_On_All`。临时检查：`A_Control_With_A_Fixed_Dark_Appearance_Uses_Dark_Scales`。
- l. 只在 `FromApplication` 时求值；不再调用 `UseBrandSurface`。状态色标签取 `DangerColor`、`SuccessColor`、`WarningColor`。
- m. 读取宿主的 `ColorFit.Mode`，打开期间跟随变化。临时检查：`An_Open_ToolTip_Follows_Its_Host_ColorFit`。
- n. `ToolTipThemeBindings.LabelForeground`：应用 `Background` 时求值，`labelToken` 为 `ToolTipColor`。
- o. `ThemeBackground` 投射，`OnInstanceFill`（`SolidLabel`）。设施契约：`The_Template_Path_Fits_Only_An_Application_Fill`。临时检查：
  `The_Default_Avatar_Keeps_The_Theme_Pair_And_An_App_Fill_Gets_A_Readable_Label`。
- p. 组发布 `ThemeFoldInfoAvatarBackground`；应用未设 `FoldInfoAvatarForeground` 时由头像自身规则给出文字。
- q. `ThemeItemSelectedBg` 投射，`OnInstanceFill`；CandidateList 设置 `ThemeItemSelectedBg`，选中文字经
  `CandidateListItemThemeBindings.SelectedForeground`，来源 Token 由宿主发布（`ItemSelectedColorTokenKey`）。
- r. `ItemSelectedBgColor` 投射，`OnInstanceFill`。
- s. 仅命名颜色时经 `InstanceSurfaceTracker` 跟踪。临时检查：`A_Dot_Badge_Tracks_The_Theme_Only_For_A_Named_Color`。
- t. Button 因主题外观已订阅主题快照，预设色在该订阅中一并求值（规范 §8）；随变体刷新。
- u. 主色三态用 `SolidLabel`，状态色三态由 `ButtonSolidLabels.Fit` 用 `SolidLabelStates`。临时检查：`Solid_Status_Buttons_Report`、
  `Shadcn_Danger_Keeps_Its_Destructive_Text_On_The_Soft_Fill`。
- v. `ToolTipColor` 经 `ReadPreferred`；宿主 `Color` / `PresetColor` 变化时重新求值。临时检查：
  `A_ToolTip_Follows_A_Host_Color_Changed_While_It_Is_Set_Up`、`A_Preset_ToolTip_Label_Reads`。
- w. 候选 `InnerLabelColor` 与 `ColorTextLightSolid` 带显式身份传入；主题底色上经 `SurfaceSolvers.ThemeCandidate` 选择。
- x. `ThemeStrokeBrush` / `ThemeGrooveBrush` 投射，以基础值判定；主题进度条按 Token 候选配对。临时检查：
  `A_Theme_Progress_Bar_Keeps_A_Token_Candidate_And_An_App_Bar_Gets_A_Readable_Label`、
  `A_Progress_Bar_Label_Follows_The_Bar_It_Sits_On_After_The_Value_Leaves_Zero`、`A_Progress_Label_Follows_A_Mutated_App_Brush`。
- y. 显式 `RangeBarLabelForeground` 与显式 `ColorTextLightSolid` 保留；有应用底色时跟踪主题并订阅可变画刷。临时检查：
  `A_Calendar_Range_Bar_Label_Reads_On_Its_Bar`、`A_Range_Bar_Label_Follows_A_Theme_Switch`、`A_Calendar_With_Range_Bars_Settles`。
- z. 主题配对，运行期不求值：`PrimaryCloseIconHoverColor` 由语言规则配对。临时检查：
  `The_Primary_Tour_Close_Icon_Reads_On_The_Hover_Fills`。

- aa. 基础值既不是外观中的状态底色也不是发布的 `ThemeFill` 即为应用底色（`UpdateApplicationBackground`）。临时检查：
  `A_Button_Label_Reads_On_An_App_Background`、`Theme_Fills_Outside_The_Appearance_Are_Not_Taken_For_Application_Fills`、
  `A_Button_Disabled_With_Opacity_Keeps_The_Label_Fitted_To_Its_App_Background`。
- ab. `ThemeBackground` / `ThemeLabel` 投射；文字 Token 按状态。临时检查：`A_Checkable_Tag_Keeps_The_Theme_Pair_And_Reads_On_An_App_Background`、
  `A_Checkable_Tag_Never_Shows_A_Fitted_Label_While_Its_Theme_State_Changes`。
- ac. 应用设置的 `HighlightForeground` 为显式值；卸载释放。临时检查：`Highlighted_Text_Reads_On_An_App_Highlight_Background_Unless_Its_Foreground_Is_Explicit`、
  `A_Detached_Highlight_Releases_Its_Theme_Tracking_And_Keeps_A_Styled_Foreground`。
  列表悬停与色板勾标的临时检查：`A_List_Box_Hover_Text_Keeps_The_Theme_Pair_And_Reads_On_An_App_Hover_Fill`、
  `A_List_View_Hover_Text_Reads_On_An_App_Hover_Fill`、`A_Palette_Swatch_Check_Mark_Reaches_The_Graphic_Target`。

- ad. `ThemeGrooveBackground` / `ThemeContentColor` 投射；文字 Token 按选中状态。临时检查：`Switch_Content_Keeps_The_Theme_Pair_And_Reads_On_An_App_Groove`。
- ae. `ThemeBackground` / `ThemeLabel` 投射，Outline 选中另以 `ThemeOutlineCheckedFill` 投射到 `OutlineCheckedFill`（`LabelOnFill`）；文字 Token 按样式与状态。临时检查：`Option_Button_Text_Reads_On_App_Fills`。
- af. WindowTitleBar 的 `ThemeBackground` / `ThemeLabel` 投射；以 `PaintedBackground` 判定，Linux 客户端装饰下为窗口的标题栏底色；非激活标题不求值；窗口主题的标题栏底色经 `ThemeTitleBarFrameBackground` 作为主题底色交出。临时检查：
  `A_Window_Title_Reads_On_The_App_Title_Bar_And_An_Inactive_Title_Keeps_Its_Theme_Color`。

提交到仓库的长期测试：`SurfaceSolverTests`（规则、主题候选、半透明余量）、`SurfaceContrastSchemeTests`（语言规则、变体、
继承、编译期与全局求值、控件单独固定外观的变体）、`InstanceColorTests`（解析）、`SurfaceScaleTests`（色阶方向）。
`InstanceSurfaceAppearanceTests`、`InstanceSurfaceBehaviorTests`、`InstanceSurfaceContractTests` 与 `BadgeColorTests`
需要实时主题或位于控件测试项目，按仓库的提交检查不提交，只用于本次验收。