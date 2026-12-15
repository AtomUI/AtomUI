# Button Token 设计

本文档定义 `AtomUI.Desktop.Controls.ButtonToken` 的 Button 专属语义、分类、使用范围和兼容边界。控件 Token 的通用分层、命名、计算、Theme Variables 边界和预设色规则见 [AtomUI 控件 Token 设计规范](../../../../engineering/development/control-token-guidelines.md)。Button 整体架构见 [Button 桌面版架构设计](overview.md)，内部实现原理见 [Button 桌面版实现原理](implementation.md)，设计和契约变化记录见 [Button Changelog](changelog.md)。

## 1. 定位

ButtonToken 是 Button 的组件级设计变量层。它把全局设计体系中的颜色、尺寸、间距、字体和阴影转换为 Button 可消费的语义值。

ButtonToken 服务以下主题和控件：

- `ButtonTheme.axaml`
- `DropdownButtonTheme.axaml`
- `SplitButtonTheme.axaml`
- `HyperLinkButtonTheme.axaml`
- Button 家族控件中的 icon、额外内容、下拉间距和状态视觉

ButtonToken 不承载 `IsPressed`、`IsPointerOver`、`IsLoading`、`EffectiveColor`、`EffectiveVariant` 等实例状态。这些状态由 Button 状态模型和主题变量处理。

## 2. Token 分类

ButtonToken 当前按 Button 语义分为八类。

### 2.1 排版 Token

- `FontWeight`
- `ContentFontSize`
- `ContentFontSizeLG`
- `ContentFontSizeSM`
- `ContentLineHeight`
- `ContentLineHeightLG`
- `ContentLineHeightSM`

用于控制 Button 内容文本的字体大小、行高和字重。Ant Design 下字体大小默认来自 SharedToken，行高根据字体大小计算；这些取值
写在取值包 `AtomUI.Desktop.Controls.Themes.AntDesign` 的按钮推导里（几何与字体部分在共享辅助类 `ButtonGeometryTokenCalculator`，由
`ButtonTokenRule` 等终端推导调用），`ButtonToken` 本身只声明属性。

`FontWeight` 的类型是 `FontWeight`（默认 `Normal`，配置可写 `500` 或 `Medium`），由 `ButtonTheme` 写入 Button 自身的
`FontWeight`，内容经文本属性继承得到它；Button 实例上的本地 `FontWeight` 仍然优先。

### 2.2 尺寸与间距 Token

- `Padding`
- `PaddingLG`
- `PaddingSM`
- `CirclePadding`
- `IconOnlyPadding`
- `IconOnlyPaddingLG`
- `IconOnlyPaddingSM`
- `IconMargin`
- `IconEndMargin`

用于 Button 的尺寸密度、icon-only 内边距和圆形按钮内边距。下拉指示器外边距与弹层间距由拥有它们的控件表达：
DropdownButton 的 `ExtraContentMargin*` 与 `MarginToAnchor`，SplitButton 的 `GutterToFlyout`。

`SizeType=Custom` 不新增 ButtonToken。Custom 复用 `Middle` 档的字体、Padding、圆角和 icon Token，不继承 Button
预设档的 `MinHeight` 基线；实例级定制通过 Button 现有布局、排版以及 `IconWidth`、`IconHeight` 属性完成，Token 仍只
表达稳定设计指标，不决定 Custom 的最终高度。

### 2.3 Icon Token 与 SharedToken 依赖

ButtonToken 提供：

- `OnlyIconSize`
- `OnlyIconSizeLG`
- `OnlyIconSizeSM`

SharedToken 依赖：

- `IconSize`
- `IconSizeLG`
- `IconSizeSM`

`IconSizeLG`、`IconSize`、`IconSizeSM` 是用户 icon 与普通 loading icon 的默认尺寸，也用于非 loading 的 icon-only 用户图标。`OnlyIconSizeLG`、`OnlyIconSize`、`OnlyIconSizeSM` 只用于 `:icononly:loading` 状态下的 loading icon 默认尺寸，不改变普通 icon-only 用户图标的既有视觉。

Theme 把上述 ButtonToken 或 SharedToken 资源设置到 Button 自身的 `IconWidth`、`IconHeight`，模板中的用户 icon 与 loading icon 再通过 `TemplateBinding` 消费。Token 只提供默认值；Button 实例上的本地 `IconWidth`、`IconHeight` 具有更高优先级，并同时覆盖两个图标节点。宽高属性相互独立，Token 默认值为正方形不限制用户设置非正方形尺寸。

### 2.4 默认按钮颜色 Token

- `DefaultColor`
- `DefaultBg`
- `DefaultBorderColor`
- `DefaultBorderColorDisabled`
- `DefaultHoverBg`
- `DefaultHoverColor`
- `DefaultHoverBorderColor`
- `DefaultActiveBg`
- `DefaultActiveColor`
- `DefaultActiveBorderColor`
- `BorderColorDisabled`

用于普通动作的文本、背景、边框及 hover / active / disabled 状态。该组 Token 服务 `ButtonType=Default`、`ButtonType=Dashed` 和 `Color=Default` 的基础视觉。

禁用边框按颜色区分：`Color=Default`（含 Default / Dashed 类型）使用 `DefaultBorderColorDisabled`，Primary、Danger 与预设色
使用 `BorderColorDisabled`；两者默认都来自 `ColorBorder`。

### 2.5 主色与危险 Token

- `PrimaryColor`
- `PrimaryHoverColor`
- `PrimaryActiveColor`
- `DangerColor`
- `SuccessColor`
- `WarningColor`
- `PrimaryShadow`
- `DangerShadow`

主色实底的三个前景分别与当前控件视图的 `ColorPrimary`、`ColorPrimaryHover`、`ColorPrimaryActive` 配对。`DangerColor`、
`SuccessColor`、`WarningColor` 是 Danger、Success、Warning 实底三态共用的文字色，各语言的 Button 系取值规则最后经
`ButtonSolidLabels.Fit` 按 `SolidLabelStates` 规则与该语言的三态底色配对（取最难读的一态；带配方的语言取软底
`ColorErrorBg` / `ColorErrorBgHover`）；应用显式设置时原样使用。Dropdown、Submit、Reset 按钮映射到同名 Token。应用显式给出的 `PrimaryColor` 是共享前景，显式状态前景可以单独覆盖。升级控件包时相应取值包须针对新 Token Schema 重编。危险语义优先级高，不应通过普通样式覆盖隐式消失。

### 2.6 Ghost、Text、Link Token

- `DefaultGhostColor`
- `GhostBg`
- `DefaultGhostBorderColor`
- `SolidTextColor`
- `TextTextColor`
- `TextTextHoverColor`
- `TextTextActiveColor`
- `TextHoverBg`
- `LinkHoverBg`

用于 ghost 背景策略、文本按钮、链接按钮和实心按钮前景策略。Ghost 是背景呈现策略，Text / Link 是低强调动作表达。

Text Token 必须保持以下语义：

- `ButtonType=Text` 等价于 `Color=Default + Variant=Text`，文字使用 `TextTextColor`、
  `TextTextHoverColor` 和 `TextTextActiveColor`，默认都来自 `ColorText`，不隐式跟随品牌主色。
- `TextHoverBg` 默认来自 `ColorFillTertiary`；pressed 背景使用 `ColorFill`。
- `Color=Primary + Variant=Text` 的文字从主色及其状态色起算。透明、`ColorPrimaryBg` 和
  `ColorPrimaryBorder` 分别作为常态、悬停和按下背景。视觉变量按对应底色修正低对比文字。
- Danger Text 的 hover 背景使用 `ColorErrorBg`，pressed 背景使用 `ColorErrorBgActive`。

### 2.7 结构协同 Token

- `DefaultShadow`
- `GroupBorderColor`

用于默认按钮阴影和按钮组边框协调。该组 Token 影响 Button 与 Button 家族或周边控件的视觉关系。

Shadcn 的常态按钮默认平贴。Vega 的中性描边按钮使用 `shadow-xs`，`DefaultShadow` 仍然是中性描边、实心和虚线变体共用的配置入口。局部或应用资源及 `ThemeConfigProvider` 提供的显式值按资源优先级生效，空阴影也可用于覆盖 Vega 的默认阴影。键盘焦点环独立使用当前样式的描边与环宽。

`GroupBorderColor` 为 Reserved（`[ReservedToken]`）：紧凑空间中相邻主按钮之间的组分隔线尚未绘制，设置它当前没有视觉效果，
不属于可调 Token 列表；接通分隔线后转为 Active。

### 2.8 行为 Token

- `RecipeVariants`
- `OutlineOnlyDefaultShadow`
- `DisabledByOpacity`
- `DisabledOpacity`
- `PressMoves`
- `UnderlineLinkOnHover`
- `UnderlineLinkAtRest`

由设计语言选择的交互行为，声明在 `AbstractButtonGeometryToken`，Button、DropdownButton、SubmitButton、ResetButton 各自一份。
`RecipeVariants` 为真时使用配方配色（柔和的危险填充、填充变体文字取 `ControlItemColorActive`、无状态阴影、弹层打开时保持
默认配色）；`OutlineOnlyDefaultShadow` 让默认阴影只出现在描边变体；`DisabledByOpacity` 为真时禁用按钮保留自身配色并以
`DisabledOpacity` 显示，否则使用灰色禁用配色；`PressMoves` 为真时按下下移 1 像素而不切换按下配色；两个下划线 Token 控制
链接按钮在悬停与常态时的下划线。Ant Design 全部为默认值（`false`，`DisabledOpacity` 为 `1.0`）；Shadcn 打开配方配色、
半透明禁用（0.5）、按压位移与悬停下划线，Vega 只在描边变体保留阴影，Sera 常态即有下划线；PrimeNG 以 0.6 透明度禁用并
在悬停时加下划线。按钮在主题快照变化时读取一次，不经资源查找。

## 3. Button 多彩模型中的 Token 使用

Button 多彩模型不在 ButtonToken 中展开所有颜色与 variant 组合。

ButtonToken 保留 Button 组件常用语义值，例如 default、primary、danger、text、link、shadow、padding。Preset color 的 base / hover / active / light / shadow 来源于全局 palette 或通用 preset palette resource。

Button 颜色状态按以下职责使用 Token：

```text
ButtonToken
  提供 default / primary / danger / text / link 等组件语义值

Palette
  提供 preset color 色阶

Effective color resolver
  根据 EffectiveColor 选择 ButtonToken、SharedToken 或 Palette 值

Variant resolver
  将颜色变量映射到文字、背景、边框和阴影变量

ControlTheme
  只把最终主题变量投影到 normal、hover、pressed 和 disabled 视觉
```

ButtonToken 不定义 `BlueSolidHoverBg`、`PurpleFilledActiveBg` 这类组合 Token。

品牌实底按钮以颜色变体的文字 Token 和同一作用域的浅色、深色 Token 为输入。框架优先使用白色系前景，并为常态、
悬停与按下保留同一个选择。必要时微调低对比状态底色的明度。显式状态前景继续使用应用指定的值。

Shadcn 暗色的 Button 在控件级分别派生链接的普通、悬停与按下文字色。危险描边和虚线变体的文字与边框共用可读的悬停色，按下色与对应的实底文字保持对比。显式设置的状态 Token 继续按现有优先级覆盖。

## 4. Button 家族影响

ButtonToken 当前被 Button 家族主题共同引用。Token 变更必须评估：

- 默认 Button
- DropdownButton
- SplitButton
- HyperLinkButton
- IconButton 相关主题

如果某个值只服务特定家族控件，应确认它是否仍属于 Button 体系共享语义。只有共享语义值才应进入 ButtonToken。

Button 家族控件支持 Custom 尺寸时，应复用 Middle 档中适用于该控件的非高度 Token，并由各自主题明确是否提供高度
基线；设置本地属性时由本地值覆盖。DropdownButton 继承 Button 的 `IconWidth`、`IconHeight` 语义，但其
`OpenIndicator` 保持独立尺寸职责。不得为家族控件私自复制一组 Custom 专属 Token，除非该值已经证明是稳定的家族级
语义。

## 5. 兼容性要求

ButtonToken 属于 Button 主题契约。`ButtonToken` 是公开类，主题算法的控件阶段会直接写它的属性，因此类型本身、生成的 `ButtonTokenKind` 和 AXAML resource 使用点已经形成稳定依赖。

ButtonToken 变更要求：

- 不擅自重命名既有 Token。
- 不擅自删除既有 Token。
- 不改变既有 Token 的语义含义。
- 不把实例状态迁移到 Token。
- 不在 ButtonToken 中硬编码 Button 私有 preset 色表。
- 需要破坏性变更时，必须先说明影响范围并获得授权。

## 6. 承诺面裁决

2026-11-08 Button 家族迁移按[承诺面](../../../../engineering/development/control-token-guidelines.md#own-token-承诺面)裁决了
没有消费者的 Own Token：

| Token | 裁决 |
| --- | --- |
| `FontWeight` | Active：类型改为 `FontWeight`，驱动 Button 字重 |
| `DefaultBorderColorDisabled` | Active：Default 颜色的禁用边框 |
| `GroupBorderColor` | Reserved：组分隔线尚未绘制 |
| `ExtraContentItemSpacing`、`ExtraContentMargin`、`ExtraContentMarginLG`、`ExtraContentMarginSM` | 删除：Button 模板没有额外内容区，DropdownButton 保留自己的同名 Token |
| `GutterToFlyout` | 删除：Button 不拥有弹层，DropdownButton / SplitButton 各有自己的间距 Token |
| `HyperLinkButtonToken.BorderColorDisabled` | 删除：HyperLinkButton 模板不绘制边框 |

删除项记录在仓库 `CHANGELOG.md` 的 Breaking Changes 中。受影响的 Active Own Token 与消费的 Global Token
按[主题生效测试规范](../../../../engineering/development/theme-effect-tests.md)验收。

## 7. 验证策略

| 改动类型 | 验证要求 |
| --- | --- |
| 新增 ButtonToken | 检查生成的 `ButtonTokenKind`、AXAML 引用和默认值计算。 |
| 修改 ButtonToken 计算 | 覆盖 light / dark 主题，检查 Button 与 Button 家族视觉。 |
| 删除或重命名 ButtonToken | 默认不允许；如获授权，需同步所有 AXAML 引用和生成文件。 |
| 多彩按钮 Token 调整 | 验证 default、primary、danger、preset color 与各 variant 的状态映射。 |
| Icon Token 投影调整 | 覆盖 Large / Middle / Small / Custom、普通 icon-only、icon-only loading、本地 `IconWidth` / `IconHeight` 覆盖，以及桌面 / Browser / DropdownButton 模板。 |

## 独立 Token 身份与共享计算

Button、DropdownButton、SubmitButton、ResetButton 各有独立 Own 身份；共享抽象层只复用变体与尺寸的属性声明，取值规则由取值包里的
共享辅助类（Ant Design：`ButtonVariantTokenCalculator`、`ButtonGeometryTokenCalculator`、
`StandardButtonTokenCalculator`）复用，各终端推导分别调用。
Submit/Reset 使用标准按钮层，Dropdown 保留自己的额外内容间距与弹层间距；`GroupBorderColor` Reserved 只保留在原 Button 终端。
变体的颜色/阴影与全局值使用同一终端身份；显式给出的字体、行高、padding 在该终端的推导运行之前冻结，由它们派生的值随之跟随。

SplitButton 的两个实际子控件仍是公开 Button：两半的颜色与动效经 `Controls[Button]` 设置，SplitButton 自己控制接缝、尺寸与弹层。
SearchEdit 的内嵌公开 Button 同样保留 Button 颜色与动效身份。对这些真实子控件的实例属性投射仍按原公共组合契约生效。
原 Button 覆盖不会再影响独立 DropdownButton、SubmitButton 或 ResetButton。
