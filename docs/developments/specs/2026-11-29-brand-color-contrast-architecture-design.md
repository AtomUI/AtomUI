# 品牌色、控件状态与对比度的取值架构

2026-11-29 · 架构设计与实施契约

本文保留设计依据与迁移过程。后续控件开发、评审和验收遵循[多设计语言控件配色与对比度规范](../../engineering/development/control-color-contrast-guidelines.md)。

## 1. 设计决定

**控件包定义要画什么，当前选中的设计语言和取值包决定如何配色。** 共享契约包括部位、交互状态、具名 Token、覆盖优先级和按用途检查的可读性。色阶、选中表面、首选前景、允许调整的颜色及状态层次由语言和预设决定。最终颜色在最后一个真实输入确定时求值。编译期每个角色只有一个写入者，实例画刷引入新底面时才需要在模板消费处适配。

当前 CheckBox 勾和主按钮可以消费同一品牌前景；某语言也可以通过 CheckBox 的控件视图为勾选择独立值。应用单独覆盖 OptionButton 悬停底色时，只有该控件的三态组合需要重新判断。用户给某个 ListView 指定选中背景时，只有这个实例才知道那支画刷。

本稿覆盖原会话最后一轮讨论的颜色求值、控件覆盖和实例取色。Spin 与 BorderBeam 动效独立于这条取值链。实施前的参照是当前工作树及原会话已有证据。[原始讨论](codex://threads/01a224f4-de2a-7dc1-badd-195485363af8) · [既有视觉记录](../progress/2026-11-29-brand-foreground-and-motion.md)

## 2. 现状与根因

1. **同一组颜色有两个写入者。** 四套语言的 OptionButton 取值包都把四个 Own Token 分别设为品牌前景、常态、悬停和按下底色。编译器随后调用描述符的 `NormalizeColors`，在控件类里读回四个值、查询冻结状态、再次配色和写入。生成器按嵌套类型和方法名发现这段代码。原会话的 20 个控件涉及 18 处计算实现，源码另有一处 RangeDateViewer 转发。三个内置语言 × 两种外观 × Teal/Cyan × 四个 OptionButton 字段的 **48 项默认值全部与全局映射相同**。独立 INT 的源码映射相同，此项数值对照只覆盖三个内置语言。[语言规则](../../../src/DesignLanguages/AntDesign/AtomUI.Desktop.Controls.Themes.AntDesign/OptionButtonGroup/OptionButtonTokenRule.cs) · [INT 规则](../../../../AtomUI.DesignLanguages.Int/src/AtomUI.Desktop.Controls.Themes.Int/Buttons/OptionButtonTokenRule.cs) · [控件回写](../../../src/AtomUI.Desktop.Controls/OptionButtonGroup/OptionButton.cs) · [编译器](../../../src/AtomUI.Core/Theme/Compilation/ThemeCompiler.cs)
2. **颜色值不足以表达用途与来源。** 当前 `SurfacePalette` 通过底色与品牌色的 ARGB 相等决定是否走品牌算法，`PreserveAuthoredColor` 通过与回退值的差异推断是否保留。普通选中底色可以碰巧等于品牌色，显式配置也可以恰好等于默认值。另一类混淆已经造成可复现错误：原会话里，白底上的 `#888888` 悬停页码以 3.545∶1 通过了图标门槛。当前工作树已把该调用改为文字门槛。用途必须来自消费部位，覆盖必须来自配置记录。[颜色算法](../../../src/AtomUI.Core/Media/ColorContrast.cs) · [分页模板](../../../src/AtomUI.Desktop.Controls/Pagination/Themes/PaginationNavItemTheme.axaml) · [阈值回归](../../../tests/AtomUI.Core.Tests/Media/BrandSurfaceContrastTests.cs)
3. **实例画刷确实会引入主题编译时未知的信息。** ListView 同一主题下可以有两个实例，一边使用默认勾色，另一边显式使用金色勾。日期宿主和弹层也有不同的已有回退。此前统一色组资源曾让这些局部需求进入模板键、资源查找和快照发布。原会话已有恢复单 Token 读取后的真实窗口与列表分配记录，可作为迁移基线。[宿主取值](../../../src/AtomUI.Desktop.Controls/Primitives/SurfaceForegroundBinding.cs) · [日期和列表的现有约定](../../architecture/systems/theming/control-token-rules.md)

## 3. 每层负责什么

现有注册机制已经能表达两个独立选择。应用按“控件包 × 设计语言”启用取值包，有多个候选时通过 `UseValues` 选定；该包内的规则按语言 Token 类型和控件身份匹配，在 `Apply` 中读取当前变体。PrimeNG 的 Nora 与 Aura 由 PrimeNG 自己选择配方。Core 和共享控件均无须枚举语言或风格。独立 INT 或后续语言使用同一公开契约，不要求修改框架或引用内置语言；可选 DataGrid 包维持独立。[包与依赖方向](../../architecture/systems/theming/design-languages.md#3-四类包与依赖规则) · [取值包选择](../../architecture/systems/theming/control-token-rules.md#生成注册与查找)

以同一 ListBox 选中行的两个具名 Token 为例，语言差异已经存在。

| 语言 | 选中底色和文字的默认来源 |
| --- | --- |
| Ant Design | `ControlItemBgActive / ControlItemColorActive` 默认来自 `ColorPrimaryBg / ColorText`，在品牌浅染底上使用正文色。[全局取值](../../../src/DesignLanguages/AntDesign/AtomUI.DesignLanguages.AntDesign/TokenEvaluation/AliasTokenRules.cs) |
| PrimeNG | 默认 Aura、Lara 的浅染高亮使用 `ColorPrimaryText`；Nora 的实底高亮使用 `ColorTextLightSolid`。同一语言的预设就能改变配色关系。[高亮角色](../../../src/DesignLanguages/PrimeNG/AtomUI.DesignLanguages.PrimeNG/TokenEvaluation/AliasTokenRules.cs) · [Aura](../../../src/DesignLanguages/PrimeNG/AtomUI.DesignLanguages.PrimeNG/Presets/PrimeNGAuraPreset.cs) · [Nora](../../../src/DesignLanguages/PrimeNG/AtomUI.DesignLanguages.PrimeNG/Presets/PrimeNGNoraPreset.cs) |
| Shadcn | 选中表面和文字从 `Accent / AccentForeground` 映射；主品牌表面另有自己的前景。两个角色即使恰好同色，也各有自己的来源。[角色映射](../../../src/DesignLanguages/Shadcn/AtomUI.DesignLanguages.Shadcn/TokenEvaluation/AliasTokenRules.cs) |
| 独立 INT | ListBox 取 INT 的选中配方，其中底色取 `BlueSelectionBg`，文字取有效的 `ControlItemColorActive`。测试和应用可通过相同的公开 Token 验证实际输出。[INT 选中配方](../../../../AtomUI.DesignLanguages.Int/src/AtomUI.DesignLanguages.Int/IntRecipes.cs) · [INT ListBox](../../../../AtomUI.DesignLanguages.Int/src/AtomUI.Desktop.Controls.Themes.Int/ListBox/ListBoxTokenRule.cs) |

| 位置 | 输入和职责 | 输出与调用时机 |
| --- | --- | --- |
| 设计语言的 `DeriveGlobal` | 品牌或状态种子、语言自己的色阶、风格、明暗、已生效的全局覆盖。语言选择品牌实底、浅染、表面及首选前景 | 每个求值单元形成最终的具名 Global Token。品牌三态沿用 `ColorPrimary`、`ColorPrimaryHover`、`ColorPrimaryActive` 和 `ColorTextLightSolid`。下游用最终有效值推导依赖项 |
| 控件包的 Token 契约 | 公开、具名、可独立定制的视觉部位与状态。确需联合求值的目标字段，用静态数据描述它们的关系 | 同一份定义供四套取值包使用。Token 类只声明属性和语义；控件类负责控件行为 |
| 各语言的 `IControlTokenRule.Apply` | 为控件选择颜色来源，区分直接跟随、独立指定和需要联合求值的项。输入是该控件实际可见的 Global、Own 及语言值 | 首次物化该控件时，写入最终的具名 Own Token，或现有契约允许的控件局部 Map/Alias。每组只在一个位置完成赋值 |
| Core 的颜色算法 | 只接收颜色、用途对应的门槛、有效底面、候选色阶及允许调整的成员 | 返回数值。现有公开 `FitBrandSurface` 和 `BrandSurfaceColors` 继续可供独立语言及实例路径调用；内部 `SliderTrack`、`ResolveRadioIndicator` 等以通用的前景或实底运算取代 |
| 主题编译器、模板 | 编译器已有的配置叠加、冻结、读取依赖、惰性物化和资源发布；AXAML 按交互状态选择具名 Token | 编译器执行 `Apply` 后即可建立值表。模板默认读取单个值。实例确实改变了底面时沿用宿主和绑定路径计算前景 |

**种子与成品颜色有不同的约束。** 根或作用域的 `ColorPrimary` 是语言色阶的输入，保留配置中的原始种子，允许语言得到与种子不同的可绘制实底。显式 Map/Alias 在全局推导前冻结。控件级种子或固定外观依现有规则创建局部求值单元，控件级显式种子在该控件视图中具有最终优先级。普通控件级 Map/Alias 覆盖只参与该控件的取值。这样不会因为给一个开关指定颜色而改变同级按钮。[单遍管线与作用域](../../architecture/systems/theming/design-languages.md#9-单遍管线与冻结语义)

## 4. 如何让规则只写一次

**普通单向依赖继续用 C# 赋值。** 若底色已确定，先给底色赋值，再从该属性读取有效底色，计算文字或图形前景。生成的 setter 已经能保留目标上的显式前景；后续派生读取的是实际生效的值。分页在自己的规则中分别用文字用途求选中页码和悬停页码。Slider 对常态和悬停分别用图形用途求填充段颜色，其底面是同态的剩余轨道与容器的合成色。两者都只需要从底色到前景的单向依赖。

**只有相互制约的成员才使用一次成组赋值。** OptionButton 的 Solid 模板为三态消费一个文字 Token 和三个底色 Token，这是目标字段的形状。Outline 模板则有逐状态的文字 Token，在 Aura/Lara 下保留透明底，Nora 使用自己的高亮底色和前景。共享 Schema 只描述模板确实消费的字段。每种语言在自己的规则内选择直接映射、保留给定底色或联合求解。[OptionButton 模板](../../../src/AtomUI.Desktop.Controls/OptionButtonGroup/Themes/OptionButtonTheme.axaml) · [PrimeNG 预设差异](../../../src/DesignLanguages/PrimeNG/AtomUI.Desktop.Controls.Themes.PrimeNG/Stages/PrimeNGOptionButtonTokens.cs)

当四个 Solid 字段中的任一项可被独立覆盖时，已有 setter 能保护单个显式值，其他默认值仍需顾及这个约束。建议在现有求值目标上提供一次强类型成组写入。生成器按声明的组名提供强类型扩展方法，输入和算法均由取值包选择。

```csharp
// 当前取值包的 OptionButtonTokenRule.Apply
target.SetSolidChecked(target.PrimarySurface, ColorContrast.UseBrandSurface);
```

- `SolidChecked` 是控件包描述该前景和三个背景字段的只读数据。在 Token 契约处用 `ControlTokenSurface` 和 `nameof` 一次声明成员及位置，由现有生成器验证所属类型、Color 类型与重复目标，在已有的 `OptionButtonTokens` 上生成写入方法。各语言选用全局品牌角色，或传入本语言的前景和状态色来源。映射仅用于编译期取值，不进入资源表。[现有生成位置](../../../src/AtomUI.Generator/DesignToken/ResourceKeyClassWriter.cs)
- `SurfaceStateInputs` 指明底色、前景和对应的上游来源。`SurfaceStateSolver` 是规则明确选择的纯函数，可复用公共算法，也可使用语言包自己的算法。求值目标只负责合并有效值与固定约束、保护显式输出及完成赋值。纯函数只收颜色和约束，无权写 Token；它在本次 `Apply` 内直接使用，不登记到控件描述符。语言包和取值包使用的接口对独立 INT 同样可见。
- 操作在这一行内完成。已冻结的目标读其有效值；其他目标从规则提供的来源取初值。若本语言明确选择沿用同一上游配方的成品，且当前视图没有会改变结果的局部输入，直接赋四个值。选择了另一配方，即使当前 RGBA 值相同，也须按选择的配方求值。出现局部输入时按约束求值，再通过现有 setter 写回。同色显式覆盖也有固定身份。后面的规则可以立即读取最终结果。
- 来源有明确含义。直接跟随某个 Token，就传该 Token 的身份；语言计算出的候选值按候选值传入；语言要求固定的美术色按保留值传入。精确状态上的显式配置优先于共享回退。回退的显式身份只沿声明为“跟随”的关系传播。运算产生的新颜色没有自动继承其所有原料的固定身份。这样 Steps 可以共享面板文字，也可以给某个状态独立设色。
- 实现沿既有 Schema accessor、配置和冻结记录取数。求值目标内部获得本次作用域与控件视图的覆盖信息，保留现有公开构造与 `Apply` 签名。覆盖信息只随本次求值存活。语言包无需判断 `IsFrozenName` 或知道 slot 编号。全局推导中需要联立的品牌输出使用相同的约束语义。语言先保存原始种子以生成色阶，在发布实底的同一步考虑显式 Map/Alias，再用最终实底推导依赖它的角色。仍依赖原始种子的浅染、文字、边框继续从原来的色阶取值。
- 只为确有双向制约的关系声明目标集合。固定底色上的一个前景用已有纯函数即可。选中表面是固定底色、浅染还是品牌实底，由语言在取值处选定。即使两种角色当时恰同色，使用的策略也明确。共用模板上的文字、勾标可从同一默认色开始，各自使用对应门槛。

例如只给 OptionButton 的悬停底色设白色时，常态和按下仍取自该语言，悬停白底必须保留。先检查原共用前景在三个底色上的最小对比度。若需要切换前景，则对允许调整的两个底色作最小必要调整。若用户同时指定白色前景和白色悬停底色，两项原样生效；验收单列这对显式冲突。该控件的结果写进四个既有 Token，同作用域其他控件继续消费原全局值。

另一个边界是控件模板直接消费 Global Token。CheckBox 默认可直接读取整组品牌结果。若控件级种子或 Map/Alias 覆盖使局部实底偏离该组，则在其现有规则内以实际可见的底色求勾色，只写有权限的局部 Alias。配色操作把只读来源（包括控件阶段的 Seed）视为固定输入。若有独立设计用途的底色也需要单独写入，应由公开的具名 Own Token 承载，并按新增 Token 的跨包规则单独评审。

**数据流只有一条：规则在取值点直接调用 → 求值目标读取约束 → 纯函数计算 → 具名字段。** 在 `Apply` 后扫描整张表、按 setter 顺序即时修改其他字段、把显式查询开放给每种语言自行分支，都会重新引入第二个写入者、顺序依赖或重复规则。成组操作的成本是一个跨包赋值契约和相应的生成器分析支持；其收益应由上述独立覆盖场景和四套规则的调用代码验证。

## 5. 颜色算法与实际画面

| 视觉用途 | 求值约束 |
| --- | --- |
| 品牌实底上的文字 | 模板共用一个前景时检查它在所有实际状态上的最小对比度；模板有独立状态字段时分别验收。语言可优先保留浅色前景并调整其相邻色阶，也可保留品牌底色并选择可读深字。已经配好的前景/底色、允许调节的方向和有意相同的状态都依照该语言预设 |
| 固定或浅染表面上的普通文字 | 保留底色，以 4.5∶1 检查实际合成后的色对。同一前景跨多个底色使用时，以整组最小对比度评估。优先保留语言给的文字色，仅在不足时调整 |
| 勾标、圆点、有效轨道 | 部件单独表达状态时按 3∶1 检查与实际相邻底面的色对。与普通文字共用同一画刷时执行较高的要求。禁用态沿用独立的禁用色和可见性约定 |
| 透明、显式冲突和不可解组合 | 有确定底面时先合成透明度（含 Brush.Opacity）。全透明且有意隐藏的元素保持隐藏。渐变、图像或未知底面保留原画刷，标记为无法用单一色对判定。若多个固定底色与共用前景要求无法同时满足，保留固定成员，在允许的候选中择最低对比度最高者，验收记录冲突与实测比值 |

CheckBox 的已选勾直接消费 `ColorTextLightSolid` 与 `ColorPrimary`。半选标记使用自己的画刷和实际底面，独立 INT 还定义了方形半选标记。两条路径应分别验收。ListBox 与 ListView 有实例选中背景输入，树读取宿主已编译的选中画刷。仅有新底面时才适配默认前景或勾色。保留显式画刷、父宿主回退、禁用和未选中语义，默认可读时复用原画刷。Button/Tag 的实例预设色与自定义色同样以实例输入决定求值时机。[CheckBox 主题](../../../src/AtomUI.Desktop.Controls/CheckBox/Themes/CheckBoxTheme.axaml) · [半选标记](../../../src/AtomUI.Desktop.Controls/CheckBox/Themes/CheckBoxIndicatorTheme.axaml) · [Button 实例颜色](../../../src/AtomUI.Desktop.Controls/Buttons/Button.Variants.cs)

## 6. 现有 20 个控件的迁移归属

| 当前覆盖 | 取值落点及必须保留的差异 |
| --- | --- |
| OptionButton、ToggleSwitch | 选中实底按所选语言映射；现有 OptionButton Solid 四套规则均可复用全局组合。独立指定的状态填充或前景触发局部成组求值。ToggleSwitch 的 `ColorTextLightSolid` 属于控件 Global 视图，`TrackCheckedBg` 可跟随 `SwitchColor` |
| Steps、RadioButton、Tag | Steps 分开处理进度数字和各面板文字，保留共享默认与各状态独立覆盖。RadioButton 按语言声明的表面处理圆点，保留 `RadioColor → RadioCheckedColor`。Tag 区分普通实底及实例选色，局部 `ColorBgSolid` 只影响当前视图 |
| Menu、NavMenu、Pagination | Menu 顶层选中与 NavMenu 普通、深色、横向的底面和前景分别取值。深色菜单用 `DarkMenuBg` 作实际底面。Pagination 选中和悬停都是文字 |
| Calendar、LunarCalendar、DateViewer、RangeDateViewer | 在现有日期家族取值规则复用相应配对。日历宿主转发自己的具名值；范围中段有独立文字和底色；RangeDatePicker 弹层保留原有 DateViewer 回退 |
| ListBox、ListView、TransferListView、Select、TreeView、TreeSelect | 规则给出选中文字、底色及存在的勾标 Token。宿主决定实际输入并通过现有模板传播。选择器内部的列表、树、Transfer 保留各自 owner，覆盖一处不串入另一处 |
| DataGrid、Slider | DataGrid 同时考虑选中行常态和悬停底色，保留 `TableSelectedRowBg → SelectedRowBackground`。Slider 以实际轨道为参照，分别计算常态和悬停的填充段 |

CheckBox、Button 等已在其他取值或实例路径上的消费点是交叉验收样本。原始视觉盘点的 86 个控件描述的是影响面，20 个描述的是本次应撤销的回调覆盖面。

## 7. 迁移与完成条件

1. **先锁定每种语言自己的证据。** Ant Design 的 Blue 白字、Lime 深字，PrimeNG 的 Nora 与 Aura 在 OptionButton Outline 上的填充差异，Shadcn 的 Accent 选中项，独立 INT 的选中配方与方形半选标记，各自与本语言迁移前的真实画面对照。分页白底灰字是已知阈值修正。历史 7,416 项相等是上轮代码搬迁的对照证据。
2. **先切通三条不同的数据流。** 同批验证 OptionButton 的联合覆盖、Pagination 文字与 Slider 轨道的单向计算、ListView 实例的实际底面。每迁移一个目标组合，同时删除该组合旧的回写。使用修改这四项后的内置取值包与独立 INT 源码做一次跨包验证，并追到实际模板。验收验证生成方法在独立取值包中的可达性。
3. **按上表迁移剩余家族。** 复用家族已有 calculator，保留四种语言的色阶和风格。最后一次性删除所有 `TokenColors.Normalize`、`ControlTokenDescriptor.NormalizeColors`、编译器调用、生成器的名字发现与引用分析特例。契约测试当前也显式执行同一回调，须同时删掉这次调用，否则 `ControlComplete` 会把规则漏赋值计为通过。[生成器发现](../../../src/AtomUI.Generator/DesignToken/ControlThemeInfo.cs) · [契约测试](../../../tests/AtomUI.Theme.ContractTests/DesignLanguageContract.cs)
4. **保住契约与惰性。** 成组赋值的静态目标纳入现有 `ATOMUIGEN050/051` 写入/先读后写检查，同时覆盖继承 Token 与局部 Global 目标。组内实际读取的来源及“是否显式”都计入读取依赖；同值新增或撤销覆盖应使相关 cell 失效，其他可复用 cell 继续复用。冷控件首次物化前保持零求值。沿用现有的静态访问器和单 Token 发布，验证源码语言包、编译主题消费路径及 AOT 可达性。公开 Token 名、资源键、现有纯函数调用方可沿用；旧取值包若依赖回调提供最终颜色，须升级配套包。成组契约进入已有 Schema 摘要；旧取值包记录的摘要与新控件包不匹配时，沿用现有启动校验报告包名和摘要。[读取依赖](../../architecture/systems/theming/lazy-materialization.md) · [编译主题](../../architecture/systems/theming/compiled-theme-packages/overview.md)
5. **验收以最终颜色和真实消费为准。** 四套语言复验浅深 Teal/Cyan、默认值、只覆盖前景、只覆盖单个底色、双方冲突、同值显式再撤销、嵌套作用域与实例自定义。会改变全局品牌算法时，再合批比较既有 478 组品牌配置。原会话 20,000 项列表的默认路径已有重复求值零分配记录，迁移后检查默认画刷复用、滚动与切主题；只有差异才补相应采样。核心求值、覆盖优先级保留长期测试，具体控件使用临时驱动并在验收后清理，再验证受影响模块。

另用同一个 ListBox 在相同种子下从 Shadcn 切到 INT，再切回，分别读取当时生效的选中前景、底色和实际画刷。外层使用一种语言、内层使用另一种语言时，各自的显式覆盖、缓存和实例选中背景应作用于各自的控件视图。可读性检查共用，预期来源与画面按语言、风格、明暗分别记录。

**结构验收要求控件源码中嵌套的 `TokenColors` 类型为零，生成器、描述符、编译器和契约测试中的 `NormalizeColors` 路径为零。** 任取一项最终绘制颜色，应能从模板追到当前取值包中唯一的写入位置，或追到其直接引用的全局角色。新语言可通过自己的语言包与取值包提供不同配方。

## 8. 跨平台实例前景绑定

2026-11-30 · 类名与源码归属已确认

### 8.1 归属与范围

将桌面端的 `SurfaceForegroundBinding` 迁入 **`src/AtomUI.Controls.Shared/Data/ContrastAwareForegroundBinding.cs`**，命名空间为 `AtomUI.Controls.Data`。它把控件实例的实际底色、启用状态和 Token 来源转换为供 ControlTheme Setter 使用的前景画刷，绑定目标使用 Avalonia 的控件和属性类型。Shared 拥有实例绑定及其订阅生命周期，Core 提供 Token 查找、来源判定和 `AtomUI.Media.ColorContrast` 纯颜色算法。控件与 ControlTheme 决定部位、状态、Token 键和底色属性，设计语言提供默认配色。桌面和移动控件通过现有依赖链及 Shared 的内部可见性使用该工厂。[Shared 模块](../../modules/controls-shared/overview.md) · [Shared 项目依赖与可见性](../../../src/AtomUI.Controls.Shared/AtomUI.Controls.Shared.csproj) · [当前桌面绑定](../../../src/AtomUI.Desktop.Controls/Primitives/SurfaceForegroundBinding.cs)

首批迁移现有 7 个桌面调用。其中 ListBox 有选中项文字和勾标，ListView 有选中项文字和勾标，TransferListView 有选中项文字，CountBadge 和 RibbonBadge 各有一处标签前景。移动端首个接入点为 `BadgeAdorner`，其模板已使用实例的 `BadgeColor` 绘制底面，文字前景当前读取 `SharedTokenKind.ColorTextLightSolid`。保留现有 Token 键和前景 Setter。DataGrid 选中行仍由设计语言为常态和悬停底色确定共用文字，适用第 5 节的主题求值路径。[Mobile Badge 主题](../../../../AtomUI.Mobile/src/AtomUI.Mobile.Controls/Badge/Themes/BadgeAdornerTheme.axaml) · [DataGrid 行主题](../../../src/AtomUI.Desktop.Controls.DataGrid/Themes/DataGridRowTheme.axaml)

### 8.2 绑定接口与取值契约

| 拟定内部入口 | 行为 |
| --- | --- |
| `FitForeground(object foregroundToken, StyledProperty<IBrush?> background, double minimum, SharedTokenKind? backdropToken = null)` | 使用 `ColorContrast.FitForeground`，由调用方按绘制用途传入文字 4.5∶1 或勾标 3∶1。取代以选中态命名的 `ForSelection`。列表的启用条件继续由 ControlTheme 选择。 |
| `ForSolidLabel(object foregroundToken, StyledProperty<IBrush?> background, SharedTokenKind? backdropToken = null)` | 使用 `ColorContrast.OnSolid`，默认门槛为 4.5∶1。目标有效禁用时返回原 Token 值，保留徽标的既有禁用行为。 |

ControlTheme 继续用 `x:Static` 声明 Setter，选择器、绑定目标、OneWay 模式和样式优先级沿用现状。`ContrastAwareForegroundBinding` 工厂的返回类型为 `BindingBase`，由基于 `$self` 的编译绑定为每个目标建立独立状态。普通 AXAML `MultiBinding` 只接收画刷值，无法区分默认前景与同色显式前景。绑定在资源通知到达时调用 Core 的 `ThemeTokenResourceProvider.FindSource`，从同一次查找获得实际命中的值和来源，再决定是否调整。值相等的发布差量只能在同时证明来源相等时用于跳过求值。[来源判定](../../../src/AtomUI.Core/Theme/Resources/ThemeTokenResourceProvider.cs) · [每目标编译绑定](../../../src/AtomUI.Core/Theme/Resources/OwnerTokenBinding.cs)

1. 优先保留目标上的高优先级属性值，以及在当前作用域实际命中的配置或资源覆盖。同值覆盖的加入和撤销均须生效。低对比度的显式组合由配置方决定，绑定返回其原画刷。
2. 底色为纯色时，以颜色 Alpha 与 `Brush.Opacity` 的乘积计算有效透明度。半透明底色需要调用方传入代表实际背板的 Token，按当前 owner 解析为不透明纯色后再合成。桌面迁移显式传入现用的 `ColorBgContainer`；Mobile Badge 背后可为任意内容，首个接入仅适配不透明底色。缺少有效输入、背景为渐变或图像、前景有意全透明时，保留原前景及原绑定回退。
3. 只有默认前景在确认的底面上低于对应门槛时才调整前景。已可读的默认值复用原画刷。计算结果仅回到当前 Setter，保持实际底色和其他实例的取值。

### 8.3 订阅和释放

绑定实例负责目标属性、资源和变体的订阅。仅在底色半透明且提供了背板 Token 时跟踪背板及其 owner。在可变纯色画刷上弱订阅 `Color` 与 `Opacity`，画刷被替换时解除旧订阅。Setter 停用或移除时，由 Avalonia 释放该目标的全部订阅。虚拟化容器复用后只消费当前项和宿主的状态。长寿命共享画刷持有期间，被移除的目标应可回收。实现先在当前版本确认 Setter 停用、主题重挂和列表复用的实际释放路径。不透明底面的默认路径保留原画刷复用，背板解析留在半透明路径。[资源与作用域机制](../../architecture/systems/theming/runtime.md#13-资源解析)

### 8.4 实施顺序与验收

| 步骤 | 交付与验收 |
| --- | --- |
| Shared 提取 | 先在现有桌面入口锁定前景、来源、底面和释放证据，再用 Shared 的工厂替换 7 处调用并删除旧实现。用共享绑定契约用例覆盖同值显式覆盖的加入与撤销、嵌套作用域、主题切换、阈值、透明输入以及旧画刷释放。对半透明背板只变更背板、只变更 owner 各做一次对照。现有实现若出现漏刷，记录可复现条件和修正带来的行为差异。 |
| 桌面消费 | 复用现有临时验收，核对列表文字和勾标的实际前景、两个相邻实例隔离、容器复用，以及 CountBadge 和 RibbonBadge 的自定义底色、显式前景与禁用状态。对照现有实际状态与画刷，复验虚拟化列表的默认画刷复用。清理本次临时用例后，仅验证 `AtomUI.Controls.Shared` 和 `AtomUI.Desktop.Controls` 的受影响模块。 |
| Mobile 消费 | 使用版本配套的 `AtomUI.Controls` 和含此实现的 `AtomUI.Controls.Shared` NuGet 包构建 `AtomUI.Mobile.Controls`。沿现有传递依赖解析 Shared，按其 `InternalsVisibleTo` 在 Badge 主题中接入。使用一条现有 iOS 或 Android 发布路径，在裁剪或 AOT 配置下运行 Badge 示例，核对默认外观、自定义亮暗底色、显式前景、禁用和深浅主题往返，确认编译后的 AXAML Setter 实际生效。移动端验证依赖可消费的包产物，结论随对应包版本记录。 |

验收通过后，在 Shared 模块文档的 `Data` 目录说明中登记这项基础设施，在控件配色规范中链接该入口。后续控件接入的条件是实例确实提供了主题编译时未知的底色。已由设计语言配对的颜色继续直接消费具名 Token。[控件配色规范](../../engineering/development/control-color-contrast-guidelines.md) · [验收及临时测试生命周期](../../engineering/development/test-value-and-lifecycle.md)
