# 实例配色与对比度

本文是控件实例在运行时提供颜色时，前景与底色如何求值的正式规范。它与主题编译期的取值互补：设计语言在
`DeriveGlobal` 和[控件 Token 取值规则](control-token-rules.md)中配好的颜色对直接作为资源消费；只有实例带来主题编译时
未知的颜色或画刷时，才进入本文的求值路径。控件作者的开发检查清单见[多设计语言控件配色与对比度规范](../../../engineering/development/control-color-contrast-guidelines.md)。

## 1. 适用范围

| 输入 | 举例 | 是否适用 |
| --- | --- | --- |
| 实例命名的颜色（种子） | `Tag.TagColor`、`CountBadge.BadgeColor`、`RibbonBadge.RibbonColor`、`FloatButton.BadgeColor`、`ToolTip.PresetColor` / `ToolTip.Color`、Button 预设色 | 适用，控件路径（第 6 节） |
| 实例提供的画刷 | 应用设置的 `ListBox` 的 `ItemSelectedBg`、`ItemHoverBg`（含 CandidateList），`ListView` / TransferListView 的 `ItemSelectedBg`、`ItemHoverBg`，`Avatar.Background`、`AvatarGroup.FoldInfoAvatarBackground`，Tag、CheckableTag 与 ToolTip 的 `Background`，Button 的 `Background` 与替换的底色资源，OptionButton 的 `Background` 与 `OutlineCheckedFill`，ToggleSwitch 的 `GrooveBackground`，Window 的 `TitleBarFrameBackground`，ProgressBar 的 `StrokeBrush`、`GrooveBrush`（含 `TrailColor`），`CalendarRangeBar.Background`，`HighlightableTextBlock.HighlightBackground`，ColorPicker 色板色块 | 适用；底色保持不变，只适配前景 |
| 设计语言配好的 Token 颜色对 | Button 的 Primary、Default 与状态色（Danger、Success、Warning）各态，默认选中行，默认头像，徽标默认底色，ProgressBar 主题进度条与内嵌标签候选，Primary 风格 Tour 的关闭图标 | 不适用，直接消费 Token，任何路径都不改写 |
| 不承载前景的实例颜色 | DotBadge、Timeline 圆点、Rate、分隔线、QRCode、ColorPicker 的颜色块（色板色块的勾标除外） | 不适用 |
| 内容容器的底色 | `Popup.SurfaceBackground`、`Window.Background`、Card、Space、Dialog 的内容与页眉页脚表面等承载任意内容的表面 | 不适用。容器不掌握其内容的前景，应用设置容器底色时同时负责内容的前景（如在容器上设置 `Foreground`） |
| 只由宿主主题设置的内部部位底色 | `SelectTag.TagBackground`、`TreeViewItemHeader.NodeSelectedBackground`（所属类型为内部类型，应用无法设置） | 不适用，按主题配对；部位仍须声明底色来源，使主题配对不被模板路径改写 |

控件代码不得直接调用 `ColorContrast` 的具体函数（`OnSolid`、`FitBrandSurface`、`FitForeground` 等）或
`ColorUtils.Readability` 为实例颜色求值。所有实例配色经本文的设施完成，使同一用途在所有控件和所有设计语言下得到同一规则。

## 2. 术语

| 术语 | 含义 |
| --- | --- |
| 种子颜色 | 实例按名称或数值指定的颜色：预设名（`green`）、状态名（`success`）或颜色值（`#52c41a`）。种子默认可以沿其色阶调整，`ColorFit.Mode="Preserve"` 时按原色绘制（5.6） |
| 显式画刷 | 应用直接提供的画刷或资源。显式画刷视为固定值，任何规则都不改变它 |
| 色阶 | 种子所在的十级色板。预设色取预设色板，自定义色与状态色由其颜色按外观的色板算法生成 |
| 相邻色 | 底色可以移动到的两个较暗颜色：色阶第 6 号在较暗一侧的两个相邻色，见 5.2 |
| 墨色 | 前景候选：首选前景、语言浅色墨（`ColorWhite`）、语言深色墨（`ColorBlack`） |
| 背板 | 半透明底色下方的不透明表面，默认取 `ColorBgContainer` |
| 用途 | 前景在底色上绘制的内容，决定门槛和可调成员，见第 3 节 |
| 求值规则 | 某一用途的纯函数 `SurfaceSolver`，由设计语言提供或使用框架规则 |

## 3. 绘制用途

控件按模板实际绘制的内容为每个部位声明一个 `SurfaceUsage`。用途是规范性的：选错用途等同于选错门槛。

| `SurfaceUsage` | 绘制内容 | 门槛 | 可调成员 | 框架规则（`SurfaceSolvers`） |
| --- | --- | --- | --- | --- |
| `SolidLabel` | 单一彩色实底上的标签：实底 Tag、CountBadge、Ribbon、彩色 ToolTip；底色固定时：应用底色上的 Avatar、Tag、CheckableTag、ToolTip 文字，应用进度条上的 ProgressBar 内嵌标签，CalendarRangeBar 标签，应用画刷与 `Background` 上的 Button 文字 | 文字 4.5∶1 | 底色沿色阶，随后前景；底色固定时只选墨色 | `WhiteFirst` |
| `SolidLabelStates` | 常态、悬停、按下三态共用前景的彩色实底：预设色 Button | 文字 4.5∶1，取三态最低值 | 三态底色，随后共用前景 | `WhiteFirst` |
| `LabelOnFill` | 底色保持不变、允许微调色相的文字：浅染与描边 Tag、列表与候选列表的选中与悬停文字、预设色 Button 的非实底变体、高亮文本 | 文字 4.5∶1；半透明底再加 `TranslucentTextMargin`（0.06） | 仅前景 | `TextOnFixedFills` |
| `IndicatorOnFill` | 底色保持不变、独立表达状态的标记：列表勾标、Tour 关闭图标、色板色块勾标 | 图形 3∶1 | 仅前景 | `IndicatorOnFixedFills` |

同一画刷同时用于文字和图标时，按文字用途求值。

### 3.1 框架规则

**`WhiteFirst`（白色系优先）**

1. 底色是种子时：首选浅色墨。若底色已可读，保留底色；否则在相邻色中从较亮者起寻找可读的最浅颜色，并在
   达到门槛处细调明度。相邻色与底色色相相差超过 45° 的颜色不作候选。
2. 色阶中没有可让浅色墨达标的颜色时，底色保持不变，前景改用可读的深色墨。
3. 底色全部被固定时（显式画刷），底色不变：首选前景可读则保留；否则在语言浅色墨、深色墨中取最低对比度较高者；
   两者都不达标时再取纯白或纯黑中较高者。半透明底色合成到背板后求值，门槛加 `TranslucentTextMargin`（0.06），与
   `TextOnFixedFills` 相同。
4. 显式指定的前景原样保留，即使不达标。

**`TextOnFixedFills` / `IndicatorOnFixedFills`**

底色保持不变，先把半透明底色合成到背板上，以所有状态中最难读的底色为准，把首选前景向中性色最小幅度调整到门槛；
仍不达标时改用语言浅色墨或深色墨中较好者。

## 4. 分层与职责

| 层 | 类型 | 职责 |
| --- | --- | --- |
| Core（`AtomUI.Media`） | `SurfaceUsage`、`SurfaceSolver`、`SurfaceSolvers` | 用途目录、求值函数签名与框架规则。纯颜色运算，不引用控件 |
| Core（`AtomUI.Theme.Languages`） | `SurfaceContrastScheme`、`DesignLanguage.SurfaceContrastScheme`、`TokenEvaluationContext.SurfaceSolver`、`SurfaceSolverExtensions` | 设计语言按用途替换求值规则的扩展点，编译期取值规则取用同一规则 |
| Shared（`AtomUI.Controls.Shared/Paint`） | `InstanceColor`、`SurfaceScale`、`SurfaceInks`、`InstanceSurface`、`InstanceSurfaceTracker`、`PresetColorPalette`、`ColorFit` | 解析种子、取色阶、读墨色、按语言规则求值、跟踪主题、保持原色选项 |
| Shared（`AtomUI.Controls.Shared/Data`） | `ContrastAwareForegroundBinding` | 模板只拿到一支画刷时，在 ControlTheme Setter 上适配前景 |
| 控件 | 各控件 | 声明部位与用途，决定写回位置，在颜色、主题、挂载变化时触发求值 |
| 设计语言 | 语言包 | 可选地提供 `SurfaceContrastScheme`；不得为某个具体控件分支 |

依赖方向为 Core ← Shared ← Controls ← Desktop / Mobile。求值规则不得引用 Shared 或控件包的类型。

## 5. 求值输入

### 5.1 解析种子

`InstanceColor.TryParse` 忽略大小写和首尾空白，按以下顺序解析：

1. 预设名：`red`、`volcano`、`orange`、`gold`、`yellow`、`lime`、`green`、`cyan`、`blue`、`geekblue`、`purple`、
   `pink`、`magenta`、`grey`。与 Avalonia 命名颜色同名时（如 `Red`）按预设处理。
2. 状态名：`primary`、`success`、`info`（别名 `processing`）、`warning`、`error`（别名 `danger`）。
3. 颜色值：`Color.TryParse` 接受的任意格式。

无法解析或为空时，控件回到主题默认值，不报错。以类型而非名称指定种子的接口（ToolTip 的 `PresetColor` 与 `Color`、
Button 的预设色枚举）按其类型解析，不接受状态名；它们的色阶与求值规则与名称解析的种子相同。不承载前景的部位（DotBadge 圆点）同样经 `InstanceColor` 解析、
以 `SurfaceScale.Base` 按名称取色，不调整。

### 5.2 色阶与相邻色

`SurfaceScale.Resolve` 由主题快照给出 `Base`、`NextShade`、`FarShade`：

| 种子 | `Base` | 相邻色 |
| --- | --- | --- |
| 预设 | 预设色板第 6 号 | 第 6 号在**较暗一侧**的两个相邻色 |
| 自定义 | 种子本身 | 按外观生成色板后，第 6 号在较暗一侧的两个相邻色 |
| 状态 | 状态色（控件视图的有效 Global；Tag 取自身的状态色 Token） | 由状态色按外观生成色阶后，第 6 号在较暗一侧的两个相邻色 |
| 显式画刷 | 画刷颜色（`SurfaceScale.Fixed`） | 无 |

较暗一侧按第 5 号与第 7 号的明度比较确定：浅色色板向第 7、8 号加深，暗色色板向第 5、4 号加深。不得按固定序号
取相邻色，否则暗色主题下的候选比底色更亮，白色系优先规则永远找不到候选。

色阶的外观取控件视图的外观。控件外观与所在作用域一致时，预设色板取主题快照的色板；控件以配置单独固定了外观时，
取框架该外观的预设色板，自定义色按该外观的算法生成。不得用作用域的外观为单独固定外观的控件取色阶。

### 5.3 墨色与背板

`SurfaceInks.Read` 按控件视图读取有效 Global（`Controls[...]` 与作用域覆盖生效）。控件视图由
`SurfaceInks.ControlSlot(snapshot, element)` 唯一确定，控件路径与模板路径都使用它：先取元素的 Token owner——它的
Token 资源与背板也按它解析（注册控件是自己的 owner；宿主模板中的标签、列表项、文本块属于宿主）；没有 owner 时取
元素类型层次中最近的注册类型；都没有时读取快照 Global。

| 成员 | 来源 |
| --- | --- |
| `Preferred` | 绘制前景的部位所用前景 Token 的有效值（如 CountBadge 的 `TextColor`、ToolTip 的 `ToolTipColor`），从绘制部位查找，查不到时从控件查找；部位没有自己的前景 Token 时为 `ColorTextLightSolid` |
| `Light` / `Dark` | `ColorWhite` / `ColorBlack` |
| `Backdrop` | `ColorBgContainer`；模板绑定路径取 Token owner 作用域中的同名资源 |

### 5.4 显式值

显式身份来自来源，不得由颜色相等推断。相等只用于确认来源给出的身份仍然适用（见下文计算前景一条），不能单独认定
显式：

- 控件属性上的本地值、应用样式值，以及当前资源作用域实际命中的配置或资源覆盖，均为固定值。
- 固定值以 `SurfaceColor.IsFixed` 传入求值规则。固定的底色不移动，固定的前景不替换。
- 部位前景 Token 被显式设置时，控件路径必须以它为固定前景求值：底色为该前景调整，而不是为浅色墨调整。
- 模板路径的前景由控件计算（`OnInstanceFill` 的属性形式）时，以 `labelToken` 按控件当前状态给出它所来自的前景
  Token：Tag 随颜色类别与变体而变（有色实底为 `ColorTextLightSolid`，浅染与描边状态为自身状态色 Token，无色时为主题
  的文字 Token），CandidateList 由宿主主题发布（`ItemSelectedColorTokenKey`）。该 Token 的显式身份来自资源来源；计算
  前景正是它的值时保留，不再求值——相等只用于确认控件当前仍在使用该 Token。资源作用域变化时（包括新增或撤销一个与
  当前值相同的显式值）重新读取显式身份。`SharedTokenKind` 在控件 Token owner 的作用域中查找。
- 控件自身的状态色 Token 被显式设置且用作浅染、描边状态的文字时，该文字固定。
- 控件自身的状态色 Token 被显式设置时（如 `Controls[Tag].SuccessColor`），该底色固定。全局状态色是种子，仍可调整。
- 显式前景与显式底色冲突时两者都保留，由配置方负责。
- 非激活状态的界面（禁用态、非激活窗口的标题）不受对比度门槛约束：其前景保持主题值，不在应用底色上求值，取值规则
  也不为其配对。

### 5.5 不可判定的输入

底色有透明度时先与背板合成（颜色 Alpha × `Brush.Opacity`）。背板不是不透明纯色、底色是渐变或图像、前景完全透明时，
不求值，保留原画刷。

### 5.6 保持原色

`ColorFit.Mode`（`AtomUI.Controls.ColorFit`，可继承的附加属性）决定种子颜色的绘制方式：

| 值 | 底色 | 前景 |
| --- | --- | --- |
| `Fit`（默认） | 按用途规则沿色阶调整 | 随底色求值 |
| `Preserve` | 按原色绘制，作为固定底色传入求值规则 | 首选前景可读则保留，否则取语言浅色墨或深色墨 |

控件必须从自身（ToolTip 从其宿主）读取该值，并在其变化时重新求值。设置在容器上时作用于其中所有控件。

## 6. 交付路径

| 路径 | 何时使用 | 做法 |
| --- | --- | --- |
| 控件路径 | 用途可能改变底色（`SolidLabel`、`SolidLabelStates`），或控件掌握种子 | 控件调用 `InstanceSurface.Resolve` 或 `InstanceSurface.TryResolveSolidLabel`，把底色与前景作为本地值写入模板消费的内部属性（如 Tag 的 `Calculated*`、Adorner 的 `BadgeColor`、ToolTip 的 `ColorBackground` / `ColorForeground`），主题经非触发 Setter 投射，样式与本地值优先级不变 |
| 模板路径 | 模板只拿到一支画刷，没有色阶 | ControlTheme Setter 使用 `ContrastAwareForegroundBinding` 的 `OnInstanceFill`（底色来自主题或应用，须声明主题底色）或 `OnSolidFill`（底色只来自主题或控件路径），只调整前景 |

规则：

1. 能改变底色的用途必须走控件路径；模板路径只能调整前景。
2. 底色与前景必须出自同一次求值。控件路径算出的前景必须随底色一起交给绘制部位，不得只交底色、再由模板按部位
   Token 另选前景：部位 Token 的前景可能是设计语言为另一种底色配的墨色。前景由模板 Setter 绘制的部位（如徽标
   Adorner）以内部属性接收控件给出的前景，`OnSolidFill` 在前景 Token 未被显式设置且部位启用时原样使用它，否则使用
   主题前景；它自身不求值。
3. 主题自身的前景与底色配对由设计语言负责，任何路径都不得改写，即使其对比度低于门槛。模板路径只为应用提供的底色求值。
4. 底色可能来自主题、也可能来自应用的部位，必须声明底色来源：主题把自己的底色发布在内部属性上（如 Avatar 的
   `ThemeBackground`、ListBox 的 `ThemeItemSelectedBg`、ListView 的 `ItemSelectedBgColor`、ProgressBar 的
   `ThemeStrokeBrush` / `ThemeGrooveBrush`），再以非触发 Setter 投射到消费的属性；模板路径使用
   `OnInstanceFill(token, background, themeFill, usage)`，仅当有效底色不是主题发布的那支画刷实例时才求值。控件路径
   按同一判定在主题底色上使用 Token 声明的配对。来源以画刷实例判定，不得以颜色相等推断；应用使用与主题同一实例的
   画刷时视为主题底色。消费的属性带颜色过渡时，以基础值（`GetBaseValue`，不含动画帧）判定来源并求值；没有基础值
   （如控件以 `SetCurrentValue` 写入）时取有效值；有效值是动画帧时（样式重新应用的瞬间基础值会短暂缺失）视为没有底色，
   不得把过渡中的一帧当作应用底色求值。底色只会来自应用的部位（色板色块）使用 `OnApplicationFill`，总是求值。
   控件以代码生成各状态外观时（Button），以基础值是否为外观中的某个状态底色判定来源，应用底色时为各状态文字求值；外观
   之外的主题底色（禁用、弹出层打开、宿主为按钮部位设置的底色）同样发布在内部属性（`ThemeFill`）并投射，不得直接写入
   `Background`。主题经宿主的公开属性为部位设置底色时（窗口主题经 `TitleBarFrameBackground` 为标题栏设置底色），同样
   发布在宿主的内部属性（`ThemeTitleBarFrameBackground`）并投射，由宿主作为部位的主题底色交出。主题底色经投射写入消费属性，消费属性可能先于主题底色属性通知订阅者：判定来源时两者都读取求值时的
   当前值，不得使用上一次通知的值。
5. 求值结果与上次相同时不写回，避免无谓的属性变更与过渡动画。
6. 写回值不得覆盖应用在公开属性上设置的值；公开属性始终优先于内部计算值。
7. 宿主借用其他控件的部位（如 FloatButton 的计数徽标）时，没有实例颜色就不得替换该部位的默认底色：部位保留其主题
   与前景配好的底色，宿主只在控件路径求出底色与前景时把两者一起交给部位。
8. 主题以两个候选 Token 而不是一个前景声明配对时（ProgressBar 内嵌标签的 `InnerLabelColor` 与 `ColorTextLightSolid`），
   控件在主题底色上以 `SurfaceSolvers.ThemeCandidate` 选择：首选候选可读则保留，否则取两者中较可读者，不得取候选以外
   的颜色。

## 7. 设计语言扩展

设计语言通过重写 `DesignLanguage.SurfaceContrastScheme` 替换某个用途的规则：

```csharp
public sealed class MyLanguage : DesignLanguage<MyToken>
{
    public override SurfaceContrastScheme? SurfaceContrastScheme { get; } = new MyContrastScheme();
}

internal sealed class MyContrastScheme : SurfaceContrastScheme
{
    // 预设色实底一律保留原色与语言前景，不做白色系优先调整。
    public override bool TryGetSolver(SurfaceUsage usage, in DesignVariant variant, out SurfaceSolver? solver)
    {
        solver = usage == SurfaceUsage.SolidLabel
            ? (palette, inputs, _) => new BrandSurfaceColors(inputs.Foreground.Color, inputs.Rest.Color,
                inputs.Rest.Color, inputs.Rest.Color)
            : null;
        return solver is not null;
    }
}
```

编译期与运行期必须使用同一套规则。控件取值规则通过 `TokenEvaluationContext.SurfaceSolver(usage)` 取得当前语言的
规则，为有实例颜色路径的控件配对默认前景与底色（徽标默认底色、Ribbon 与 Tag 实底文字、Tag 主色文字、ToolTip
文字、Avatar 文字、列表选中文字与勾标、Button 主色与状态色实底文字、Primary 风格 Tour 的关闭图标），不得直接调用
`ColorContrast` 的具体函数。只需一个前景时使用 `SurfaceSolverExtensions.OnFixedFill`；常态、悬停、按下三态共用一个
前景时使用 `OnFixedFills`，以最难读的一态为准，半透明底色合成到背板上。Button 的状态色标签（`DangerColor`、
`SuccessColor`、`WarningColor`）由各语言的 Button 系取值规则最后调用 `ButtonSolidLabels.Fit` 配对。语言的
`DeriveGlobal` 通过同一上下文取得的也是本语言的规则。

运行期求值规则所用的 `DesignVariant` 是控件视图被编译时的变体：控件以配置单独固定外观或密度时，运行期取该变体而
不是作用域的变体（`SurfaceContrastSelection.Resolve` 经 `SurfaceInks.ViewSlot`），使编译期与运行期得到同一条规则。

语言可以有意保留一个低于门槛的主题配对，不经本语言规则配对；保留的配对须在取值规则中注明，并记入实施记录。它仍是
主题配对，运行期不改写，只有应用替换其底色时才求值。现有的例外：未选中开关的内容颜色（AntDesign 为白色，与 antd
一致）。

`DeriveGlobal` 中的全局颜色对（如 `ColorPrimaryText`、`ColorTextLightSolid`）是语言自身的派生，不受本节约束；凡是
有实例颜色路径的部位，控件取值规则必须以本语言规则在控件视图中重新配对其默认颜色（如 Tag 的 `ColorPrimaryText`），
不得直接消费未经配对的全局颜色对。

- 返回 `false` 表示继承：依次查找语言 Token 类型的基类型对应的语言，最后使用框架规则。
- 求值规则必须是纯函数：相同输入得到相同输出，不读写控件、资源或全局状态，可并发调用。
- 求值规则必须遵守 `SurfaceColor.IsFixed`，不得改变固定成员。
- 规则可以按 `DesignVariant`（风格、外观、密度）区分，但不得依赖控件类型或任何外部状态。操作系统的高对比度模式
  或更高的门槛（如 7∶1）只能经 `DesignVariant` 进入规则，规则本身不得读取系统设置。

语言可替换的范围限于四种用途的求值规则。以下由框架固定，语言不能替换：相邻色的取法（第 5.2 节，规则只看到框架给出
的相邻色）；两个候选 Token 的主题配对选择（`SurfaceSolvers.ThemeCandidate`，第 6 节规则 8）；
`SurfaceSolverExtensions.OnFixedFill` / `OnFixedFills` 省略墨色参数时使用纯白、纯黑，取值规则应显式传入语言的
`ColorWhite` / `ColorBlack`；以公开构造函数创建、没有语言描述的 `TokenEvaluationContext` 使用框架规则。

没有控件可供解析语言的位置（例如 MultiBinding 转换器）不得在运行期为主题配对求值：该配对改为语言取值规则中的
Token（如 Tour 的 `PrimaryCloseIconHoverColor`）。

修改框架规则、色阶取法或 `WhiteFirst` 的候选范围，必须同步修改本文第 3、5 节。

## 8. 生命周期

- 控件路径使用 `InstanceSurfaceTracker`。控件挂载且存在实例颜色时调用 `Track(true)`：订阅主题快照，并立即求值一次，
  以补上脱离可视树期间错过的主题变更。主题发布、主题作用域变化时重新求值。卸载或颜色清空时 `Track(false)` /
  `Dispose()` 释放订阅。
- 实例颜色属性变化时，控件立即重新求值，并据新值决定是否继续跟踪。`ColorFit.Mode` 变化同样触发重新求值；ToolTip
  在打开期间跟随宿主该值的变化。
- 模板路径的订阅由绑定持有：目标属性、前景资源、启用状态与可变纯色画刷的 `Color` / `Opacity`。可变画刷使用弱订阅，
  画刷被替换时解除旧订阅；Setter 失效时 Avalonia 释放全部订阅。
- “挂载”指元素附加到可视树；Button 的主题外观订阅随逻辑树附加，是第 8 节所列的例外。
- 控件路径的默认状态（无实例颜色）不创建订阅，不分配求值对象：控件只在有实例颜色时跟踪主题。模板路径的绑定随
  Setter 存在，即使底色是主题画刷也持有其订阅（底色、主题底色、首选前景与资源作用域）；它只在底色来自应用时求值。
  不承载前景的部位只在命名颜色
  （预设名、状态名）时跟踪，颜色值不随主题变化。
- 控件已因自身外观订阅主题快照时（Button 的主题外观），实例颜色在该订阅中一并求值，不另建跟踪器。
- “存在实例颜色”指颜色能由 `InstanceColor` 解析；无法解析的值回到主题默认，不跟踪。
- 部位由控件代码构建、无法使用模板绑定时（CalendarRangeBar 标签、ProgressBar 内嵌标签），控件只在存在应用底色时以
  `InstanceSurfaceTracker` 跟踪主题，并以 `SolidFillObserver` 订阅可变纯色画刷的 `Color` / `Opacity`，画刷集合变化或
  卸载时解除订阅。

## 9. 使用边界

- 半透明的应用底色一律合成到控件视图的 `ColorBgContainer` 上求值。部位实际位于其他表面（弹层、彩色卡片、自定义面板）
  上时，计算的对比度会有偏差；应用应使用不透明底色，或同时设置前景。
- `ColorFit.Mode` 只影响种子颜色。要在应用画刷上保留自己的前景，应用直接设置该部位的 `Foreground` 或其前景 Token；
  显式前景总是保留（第 5.4 节）。
- 渐变、图像等不可判定的应用底色不求值（第 5.5 节），前景保持为主题或控件给出的值；应用使用这类底色时应同时设置前景。
- 本文的设施（`InstanceColor`、`SurfaceInks`、`InstanceSurface`、`InstanceSurfaceTracker`、`ContrastAwareForegroundBinding`）
  为框架内部类型，供 AtomUI 控件包使用；第三方控件库不能直接接入，其控件按自身的方式保证可读性。

## 10. 控件接入要求

新增或修改的控件只要满足第 1 节的适用条件，必须：

1. 为每个承载前景的部位确定 `SurfaceUsage`，并在实现文档中写明。
2. 实例颜色是种子时走控件路径，经 `InstanceColor` 与 `SurfaceScale` 取色阶；不得自行解析预设名或状态名。
3. 实例只提供画刷时走模板路径，使用 `ContrastAwareForegroundBinding`；部位由控件代码构建时按第 8 节在控件中求值与跟踪。
4. 默认外观由主题 Token 配对时不得被改写；底色可能来自主题或应用的部位按第 6 节规则 4 声明底色来源。
5. 保留显式前景、显式底色与禁用态前景；控件路径从绘制部位读取前景 Token 及其显式身份。
6. 支持 `ColorFit.Mode`。
7. 使用 `InstanceSurfaceTracker` 跟随主题，不自行订阅 `ThemeTokenResolver`（第 8 节所列的已有外观订阅除外）。
8. 控件的编译期取值规则以 `TokenEvaluationContext.SurfaceSolver` 配对同一部位的默认颜色。
