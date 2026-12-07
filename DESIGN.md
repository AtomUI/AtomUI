---
version: alpha
name: AtomUI
description: AtomUI 多设计语言桌面界面指南，含 Ant Design、Shadcn 和 PrimeNG 的视觉取值与 Avalonia 控件用法。
---

# AtomUI 多设计语言设计指南

[简体中文](DESIGN.md) | [English](DESIGN.en-US.md)

## Overview

AtomUI 为 Avalonia/.NET 应用提供表单、导航、数据展示和反馈控件。**设计页面时先确定所在作用域使用的设计语言，再选择控件和状态。** 例如，“保存”始终是提交操作，但按钮的底色、字重、圆角和按下反馈取决于当前语言。Ant Design、Shadcn 和 PrimeNG 是平级的设计语言。控件通过同一套属性、事件和语义部件支持它们，页面可以复用字段、校验和提交逻辑。

[选择控件](#按任务选择控件) · [设计表单与提交反馈](#表单的标签与提交反馈) · [选择定制范围](#按影响范围定制)

| 设计语言 | 风格与视觉选择 | 用户可调种子 |
| --- | --- | --- |
| Ant Design | 单一风格 `Default`。Daybreak Blue 是该语言的具名主题，其蓝色用于主要操作和选中态，页面、容器与浮层各有表面层次。 | `ColorPrimary`，Daybreak Blue 为 `#1677FF` |
| Shadcn | 默认 `Nova`，另有 Vega、Maia、Lyra、Mira、Luma、Sera、Rhea。默认使用中性色，风格同时决定控件几何。例如 Nova 的中号按钮有圆角，Lyra 的为直角。 | `ColorPrimary`（默认 `#171717`）和语言种子 `BaseColor`（默认 `#737373`） |
| PrimeNG | 默认 `Aura`，另有 Lara、Nora。默认品牌色为接近黑色的石板色。Lara 的输入框更高，Nora 的小圆角与双线焦点环使轮廓更鲜明。 | `ColorPrimary`（默认 `#020617`） |

**风格、明暗、密度、形态**是四个不同的维度。三种语言都提供 Light / Dark 和 Default / Compact。Shadcn 与 PrimeNG 的 Compact 是 AtomUI 扩展。Ant Design 声明 Desktop 和 Mobile 形态，另两种语言声明 Desktop。本文的数值和示例针对桌面控件。移动控件由独立仓库维护。[语言及变体目录](docs/guides/theming/design-language-packages.md) · [Mobile 架构入口](docs/architecture/systems/mobile/overview.md)

后文 YAML 供静态设计工具读取。`ant-*`、`nova-*`、`aura-*` 分别取自 **Ant Design / Daybreak Blue、Shadcn / Nova、PrimeNG / Aura** 的桌面浅色、标准密度、无应用覆盖配置。只接受单个主色的工具可读取兼容键 `colors.primary`，它指向 Gallery 初始使用的 Ant Design 样本。生成指定语言的页面时选用同组的表面、文字和控件。运行时通过资源读取当前作用域的值。`px` 在这里对应 Avalonia DIP，八位颜色按 CSS 的 `#RRGGBBAA` 书写，写入 AXAML 时转为 `#AARRGGBB`。

## Colors

页面背景用 `ColorBgLayout`，内容表面用 `ColorBgContainer`，弹层用 `ColorBgElevated`。即使浅色下容器与弹层同为白色，也保留各自的资源角色。主要操作使用当前语言为实底配好的前景和背景，超链接读 `ColorLink`，输入框焦点读取控件视图的 `InputActiveBorderColor`。错误信息同时给出字段、原因和文字反馈。

```yaml
colors:
  primary: '{colors.ant-primary}'
  ant-layout: '#F5F5F5'
  ant-surface: '#FFFFFF'
  ant-text: '#000000E0'
  ant-primary: '#126BEE'
  ant-primary-hover: '#2072E9'
  ant-primary-active: '#0958D9'
  ant-on-primary: '#FFFFFF'
  nova-layout: '#FFFFFF'
  nova-surface: '#FFFFFF'
  nova-text: '#0A0A0A'
  nova-primary: '#171717'
  nova-primary-hover: '#454545'
  nova-on-primary: '#FAFAFA'
  aura-layout: '#F8FAFC'
  aura-surface: '#FFFFFF'
  aura-text: '#334155'
  aura-primary: '#020617'
  aura-primary-hover: '#1E293B'
  aura-primary-active: '#334155'
  aura-on-primary: '#FFFFFF'
```

品牌种子是推导输入。例如 Daybreak Blue 的 `#1677FF` 在上述配置中发布为常态实底 `#126BEE`，悬停为 `#2072E9`。蓝色资产、可点击文字、浅染选区和实心按钮各自使用对应角色。明暗切换时也要一起读取实底上的文字色。

| 暗色、标准密度（CSS 色值） | Ant Design / Daybreak Blue | Shadcn / Nova | PrimeNG / Aura |
| --- | --- | --- | --- |
| `ColorBgLayout` | `#000000` | `#0A0A0A` | `#09090B` |
| `ColorBgContainer` | `#141414` | `#0A0A0A` | `#09090B` |
| `ColorBgElevated` | `#1F1F1F` | `#171717` | `#18181B` |
| `ColorText` | `#FFFFFFD8` | `#FAFAFA` | `#FFFFFF` |
| `ColorPrimary` | `#1668DC` | `#E5E5E5` | `#FAFAFA` |
| `ColorTextLightSolid` | `#FFFFFF` | `#171717` | `#09090B` |

需要表示成功、警告、错误或信息时，选用 `ColorSuccess*`、`ColorWarning*`、`ColorError*` 或 `ColorInfo*` 中与文字、边框或浅底对应的角色。分类标签和图表系列使用当前语言的色板，保留状态色含义。

普通启用态文字在实际底面上至少达到 4.5∶1，独立传达状态的勾标或轨道至少达到 3∶1。同一前景用于多个状态时，逐一检查常态、悬停和按下。先合成前景、背景的透明度及画刷透明度，再计算对比度。禁用态按语言的禁用表现检查。[控件配色与对比度](docs/engineering/development/control-color-contrast-guidelines.md)

## Typography

用正文呈现字段值，用标题标识任务分组，把说明和错误放在关联字段附近。正文读取 `FontSize`，辅助文字读取 `FontSizeSM`，标题使用 `FontSizeHeading1..5`。三个基准的正文均为 14 DIP、行高 22 DIP，小号正文分别为 12、12.8 和 12 DIP。控件字重也有独立语义，同是中号主要按钮，Ant Design 为 400，Nova 和 Aura 为 500。

```yaml
typography:
  body-md: { fontFamily: &ui-font 'Alibaba Sans, Segoe UI, Segoe UI Symbol, Helvetica Neue, Noto Sans, Noto Sans CJK SC, 文泉驿正黑, Microsoft YaHei, PingFang SC, sans-serif', fontSize: 14px, fontWeight: 400, lineHeight: 22px }
  headline-md: { fontFamily: *ui-font, fontSize: 24px, fontWeight: 600, lineHeight: 32px }
  label-medium: { fontFamily: *ui-font, fontSize: 14px, fontWeight: 500, lineHeight: 22px }
```

`FontFamily` 决定字族回退顺序。需要固定中西文字形时，由宿主注册字体包并配置回退链。运行时的 `RelativeLineHeight*` 是倍率，写入 Avalonia `TextBlock.LineHeight` 时乘以对应字号。放大字号或更换字族后，应让标签、行和容器重新测量。[字体族解析](docs/architecture/systems/typography/font-family-resolution.md) · [字号与行高](docs/architecture/systems/typography/tokens-and-derivation.md)

## Layout

表单标签靠近字段，操作靠近其影响的对象。用 `Form` / `FormItem` 对齐字段和校验提示，用 `Space` 安排组内间距，用 `FlexPanel` 让工具栏换行。三个基准中的 `SpacingXS`、`Spacing`、`SpacingLG` 分别为 8、16、24 DIP。页面读取间距 Token，控件通过 `SizeType` 选尺寸。

```yaml
spacing:
  ant-control-height: 32px
  nova-control-height: 32px
  aura-control-height: 35px
  SpacingXS: 8px
  Spacing: 16px
  SpacingLG: 24px
```

| 小 / 中 / 大号高度基准（DIP） | Ant Design / Daybreak Blue | Shadcn / Nova | PrimeNG / Aura |
| --- | --- | --- | --- |
| `ControlHeightSM` / `ControlHeight` / `ControlHeightLG` | 24 / 32 / 40 | 28 / 32 / 36 | 28 / 35 / 42 |

高度基准用于最小尺寸、对齐和内边距推导。多行输入、换行标签、自定义内容可将控件撑高。YAML 内边距按 CSS 上、右、下、左书写，AXAML 的 `Thickness` 按左、上、右、下书写。例如 Aura 按钮的 `5.5px 11px` 对应 AXAML 的 `11,5.5`。

| 页面 | 布局与交互 |
| --- | --- |
| 表单或设置 | 校验消息留在字段旁，提交失败保留已填值，让焦点或滚动能到达首个错误。即时生效或统一保存应有明确反馈。 |
| 工具栏与表格 | 用 `Grid` 的 `Auto,*` 行把剩余高度分给 DataGrid，由表格负责滚动。工具栏可以换行，筛选和主要操作始终可达。DataGrid 使用 `IDataGridSource`，本地集合可通过 `DataGridLocalSource.Create(...)` 接入。[DataGrid](docs/controls/desktop/data-display/data-grid/overview.md) |
| 主从视图 | 宽窗口并排呈现列表与详情，窄窗口上下排列或进入详情。切换记录时保留列表选择、筛选与滚动位置。 |

### 表单的标签与提交反馈

用 `FormItem.LabelText` 给字段一个输入后仍可见的名称。下例用“显示名称”标明要填什么，用“请输入显示名称”说明怎样修正空值。示例格式放在 `PlaceholderText`，填写过程中仍要查阅的要求放在 `FormItem.Help`。只供查阅和复制的编号可用 `LineEdit.IsReadOnly`，暂时无法使用的字段则在附近说明可用条件。[LineEdit](docs/controls/desktop/data-entry/line-edit/overview.md) · [Carbon 的字段设计指南](https://www.carbondesignsystem.com/building-blocks/core/components/text-input/guidelines)

```xml
<atom:Form FormLayout="Vertical" ValidateTrigger="OnSubmit">
    <atom:FormItem LabelText="显示名称" FieldName="displayName" IsRequired="True">
        <atom:FormItem.Validators>
            <atom:FormValidatorProvider>
                <atom:FormStringNotEmptyValidator Message="请输入显示名称" />
            </atom:FormValidatorProvider>
        </atom:FormItem.Validators>
        <atom:LineEdit Text="{Binding DisplayName, Mode=TwoWay}" />
    </atom:FormItem>
    <atom:FormItem>
        <atom:SubmitButton Content="保存" ButtonType="Primary" />
    </atom:FormItem>
</atom:Form>
```

在使用 `xmlns:atom="https://atomui.net"` 的 View 中，`DisplayName` 由数据上下文提供。编译绑定通过 View 的 `x:DataType` 指定类型。

| 用户操作或结果 | 表单应给出的反馈 |
| --- | --- |
| 显示名称留空，点击“保存” | 本例的 `OnSubmit` 在提交时执行必填校验。把“请输入显示名称”留在字段旁，保留其他字段的值。 |
| 校验通过，保存请求尚在处理 | 从 `Form.Submitted` 开始业务保存。可给提交按钮设置 `IsLoading`，由应用在请求结束前防止重复提交。 |
| 保存完成或服务端拒绝 | 成功后显示“已保存”。如果名称重复，在字段旁说明“此显示名称已被使用，请换一个”。连接中断时保留输入并提供“重试保存”。 |

`Form.SubmitFailed` 可用于处理字段校验失败。后台保存错误由应用在业务请求返回时处理。[Form 提交契约](docs/controls/desktop/data-entry/form/overview.md)

## Elevation & Depth

把常规内容放在页面或容器表面上。菜单与 Select 面板锚定触发项，Dialog 的遮罩和焦点范围表达模态关系。阴影、描边和遮罩强度由当前语言在对应控件上取值。例如 Nova 的菜单将细描边环与菜单阴影叠合，ToolTip 使用逆色表面。宿主负责命中、裁剪、定位和关闭。

把状态过渡与控件进出场分开设计。Shadcn 的 Select 打开时沿锚点轻移，PrimeNG 的 Select 使用缩放。控件作者复用已有动效槽和 `MotionScheme`，普通属性过渡在 ControlTheme 的 Style Setter 中声明 `Transitions`。关闭动效后，展开、提交、关闭和焦点返回仍应完成。[设计语言动效覆盖](docs/architecture/systems/motion/design-language-overrides.md)

## Shapes

按钮和输入框的轮廓随语言、风格和尺寸变化。下面是同一中号按钮在三个基准中的有效圆角，实际模板读取其控件视图的 `BorderRadiusMD`。头像、圆形按钮和状态点使用各自控件的形状契约。

```yaml
rounded:
  ant-button: 6px
  nova-button: 10px
  aura-button: 6px
```

## Components

### 按任务选择控件

| 用户任务 | 选择与理由 | 随语言变化的表现 |
| --- | --- | --- |
| 保存表单或执行命令 | 表单内用 `SubmitButton` 进入 Form 校验，独立命令用 `Button`。一次决策突出一个主要操作。 | 实底、文字、字重、内边距和按下反馈 |
| 填写或选择一个值 | 自由输入用 `LineEdit`。固定选项需要并排比较时用 `RadioButton`，较长的选项列表用 `Select`。 | 输入边框、焦点环、选中标记与候选项底色 |
| 选择多个项目或切换设置 | 用 `CheckBox` 勾选稍后一起提交的项目。开关立即改变当前设置时用 `ToggleSwitch`，用稳定的设置名作标签，例如“桌面通知”。 | 勾标、轨道、拇指形状与反馈 |
| 在目的地、视图或记录之间移动 | 用侧栏 `SideNav` 或顶部 `TopNav` 进入目的地，用 `TabControl` 切换同一上下文的视图，用 `DataGrid` 的选中行指定当前记录。键盘焦点与当前选择应各自可辨。 | 导航指示线、活动页签、表头和选中行底色 |
| 分组内容、标记类别或说明异常 | 用 `Card` 聚合相关内容，用 `Tag` 标记类别，用 `Alert` 保留需要阅读的反馈。重要状态配文字或图标。 | 标题层次、语义色、留白和描边 |
| 解释、就地操作或请求决定 | 简短解释用 `ToolTip`，带操作的锚定面板用 `Flyout`。任务需要用户先作决定时用模态 `Dialog`，保留页面上下文查看较长详情时用 `Drawer`。 | 表面、圆角、阴影和进出场动效 |

按钮文案写出执行结果，如“保存更改”或“删除草稿”。只有图标的按钮也应有可访问名称，例如给刷新按钮设置 `AutomationProperties.Name="刷新列表"`。提示文字可以补充说明用途。[Fluent 2 按钮指南](https://fluent2.microsoft.design/components/web/react/core/button/usage)

瞬时操作结果用窗口的 `WindowMessageManager`，带标题和详情的通知用 `WindowNotificationManager`。局部主题中的反馈应传入实际 owner，让独立弹窗可以获得触发位置的主题上下文。[桌面控件目录](docs/controls/desktop/overview.md) · [主题与资源宿主](docs/architecture/systems/theming/application-resource-host.md)

### 主要按钮的三种呈现

**同一个主要操作使用同一段 AXAML。** 应用用 `Color` 和 `Variant` 指定意图。模板和取值包据此确定前景、实底、焦点表现和几何。下面的 `height` 为静态设计稿的基准，实际按钮使用 `MinHeight`。

```xml
<atom:Button Content="保存" Color="Primary" Variant="Solid" SizeType="Middle" />
```

```yaml
components:
  ant-page: { backgroundColor: '{colors.ant-layout}', textColor: '{colors.ant-text}', typography: '{typography.body-md}' }
  ant-content-heading: { backgroundColor: '{colors.ant-surface}', textColor: '{colors.ant-text}', typography: '{typography.headline-md}' }
  ant-button-primary: { backgroundColor: '{colors.ant-primary}', textColor: '{colors.ant-on-primary}', typography: '{typography.body-md}', rounded: '{rounded.ant-button}', height: '{spacing.ant-control-height}', padding: 4px 15px }
  ant-button-primary-hover: { backgroundColor: '{colors.ant-primary-hover}', textColor: '{colors.ant-on-primary}' }
  ant-button-primary-active: { backgroundColor: '{colors.ant-primary-active}', textColor: '{colors.ant-on-primary}' }
  nova-page: { backgroundColor: '{colors.nova-layout}', textColor: '{colors.nova-text}', typography: '{typography.body-md}' }
  nova-content-heading: { backgroundColor: '{colors.nova-surface}', textColor: '{colors.nova-text}', typography: '{typography.headline-md}' }
  nova-button-primary: { backgroundColor: '{colors.nova-primary}', textColor: '{colors.nova-on-primary}', typography: '{typography.label-medium}', rounded: '{rounded.nova-button}', height: '{spacing.nova-control-height}', padding: 4px 15px }
  nova-button-primary-hover: { backgroundColor: '{colors.nova-primary-hover}', textColor: '{colors.nova-on-primary}' }
  aura-page: { backgroundColor: '{colors.aura-layout}', textColor: '{colors.aura-text}', typography: '{typography.body-md}' }
  aura-content-heading: { backgroundColor: '{colors.aura-surface}', textColor: '{colors.aura-text}', typography: '{typography.headline-md}' }
  aura-button-primary: { backgroundColor: '{colors.aura-primary}', textColor: '{colors.aura-on-primary}', typography: '{typography.label-medium}', rounded: '{rounded.aura-button}', height: '{spacing.aura-control-height}', padding: 5.5px 11px }
  aura-button-primary-hover: { backgroundColor: '{colors.aura-primary-hover}', textColor: '{colors.aura-on-primary}' }
  aura-button-primary-active: { backgroundColor: '{colors.aura-primary-active}', textColor: '{colors.aura-on-primary}' }
```

Nova 的普通主要按钮按下时下移 1 DIP，保留当前常态或悬停底色。绘制按下帧时应保留这个位移，弹层触发按钮沿用自己的定位规则。[按钮取值](src/DesignLanguages/Shadcn/AtomUI.Desktop.Controls.Themes.Shadcn/Buttons/ButtonTokenCalculator.cs) · [按钮状态样式](src/AtomUI.Desktop.Controls/Buttons/Themes/ButtonAppearanceResources.axaml)

## Do's and Don'ts

- 设计稿标明语言、风格、明暗和密度。用长标签和放大后的文字走一遍任务，确认字段错误能完整显示，最后一个操作仍可滚动到达。
- 用 Tab 和 Shift+Tab 走一遍表单，确认焦点顺序与填写顺序一致。打开单选 Select 并移动到另一候选项，按 Esc 后应保留原值。再次打开，按 Enter 应提交当前候选项。[Select 键盘行为](docs/controls/desktop/data-entry/select/overview.md)
- 切换产品支持的语言后，已填值和命令应继续可用，局部样式应命中同一公开部件，同级区域应保持各自的取值。[多设计语言控件契约](docs/engineering/development/multi-language-control-contracts.md)

## Customization

### 按影响范围定制

| 设计需求 | AtomUI 入口 | 生效范围 |
| --- | --- | --- |
| 突出一个“保存”按钮 | 在实例上设置 `Color` 与 `Variant` | 该按钮 |
| 增加一张账户卡正文的留白 | 在该 Card 的 `Styles` 中使用生成的 `CardBodyStyle` | 该卡的公开 `body` 部件，见[部件示例](#稳定部件与模板) |
| 调整一个工具区的密度或按钮内边距 | 用 `ThemeConfigProvider` 包住工具区。用 `WithDensity` 改区域密度，用 `WithControl(ButtonTokens.Identity, …)` 改 Button 自身的内容留白 | 密度由子树继承，控件 Token 覆盖按 identity 匹配。`SubmitButton` 有自己的 identity |
| 在应用中复用一套品牌色 | 为目标语言建立具名主题，配置品牌种子 `ColorPrimary` | 采用该主题的作用域及其继承区域，各状态由该语言推导 |

需要改变一种语言下的控件结构时，进入[语言模板与部件契约](#稳定部件与模板)。[AtomUI 主题定制](docs/guides/theming/customization.md) · [Material UI 的定制范围指南](https://mui.com/material-ui/customization/how-to-customize/)

### 包与启动

| 归属 | 负责的设计内容 |
| --- | --- |
| 核心与控件包 | 核心声明全局 Token 词汇。控件包拥有公开属性、状态、事件、默认 ControlTheme、Own Token 声明与 Semantic Part 契约。 |
| `AtomUI.DesignLanguages.<Lang>` | 声明支持的轴、种子、语言专用 Token 和全局推导，登记该语言的官方具名主题。 |
| `<控件包>.Themes.<Lang>` | 引用对应的控件包和语言包，为 Own Token 及控件可见的全局 Token 提供取值，可贡献语言专用模板、行为或动效。 |
| 应用或品牌主题包 | 选择语言和风格。用具名主题或局部配置表达品牌色、字体和特定控件的覆盖。XML v2 的具名主题属于指定语言，可固定轴和锁定可调种子。[主题 XML v2](docs/reference/theming/theme-definition-xml-v2.md) |

种子先进入语言的全局推导，控件取值规则再产生该控件可见的全局值与 Own Token。显式配置的 Map、Alias 或 Own 值在对应阶段保留。运行时把结果发布为主题快照，模板通过资源读取。只改品牌色时，优先调整种子，让链接、焦点和各状态按当前语言的规则一起更新。[Token 求值顺序](docs/architecture/systems/theming/language-token-evaluation.md)

使用桌面基础控件的三语言应用引用 `AtomUI.Desktop.Controls.Themes.AntDesign`、`AtomUI.Desktop.Controls.Themes.Shadcn` 和 `AtomUI.Desktop.Controls.Themes.PrimeNG`。使用 DataGrid 或 ColorPicker 时，再启用各自的控件包并引用每种已启用语言的对应取值包。启动映像按“控件包 × 语言”匹配已引用的取值包。每种已启用语言都要覆盖所用控件的 Own Token，必需规则缺失会在启动时报告。多个候选用 `UseValues(...)` 明确选择。下例传给 `appBuilder.UseAtomUI(Configure)`。[实际 Gallery 启动配置](controlgallery/AtomUIGallery.Desktop/GalleryApplication.cs)

```csharp
using AtomUI;
using AtomUI.Desktop.Controls;
using AtomUI.DesignLanguages.AntDesign;
using AtomUI.DesignLanguages.PrimeNG;
using AtomUI.DesignLanguages.Shadcn;

static void Configure(IAtomUIBuilder builder)
{
    builder.UseDesktopControls();
    builder.UseAntDesign(ant => ant.WithDefaultTheme(AntDesignThemes.DaybreakBlue));
    builder.UseShadcn();
    builder.UsePrimeNG();
    builder.WithInitialDesignLanguage<AntDesignLanguage>();
}
```

### 选择语言与局部覆盖

用 `IThemeManager.Languages` 和 `Themes` 填充选择器。Shadcn 和 PrimeNG 可直接选择语言默认条目 `$Shadcn` 和 `$PrimeNG`。以下调用在已初始化的 UI 上切到 Nova 暗色紧凑模式。跟随系统明暗可用 `FollowSystemAppearance()`。风格属于语言，具名主题固定的轴及锁定的种子优先于用户选择。

```csharp
using AtomUI;
using AtomUI.DesignLanguages.Shadcn;
using AtomUI.Theme;
using AtomUI.Theme.Languages;
using Avalonia;

var manager = Application.Current!.GetThemeManager()!;
var result = await manager.ApplyAsync(
    ThemeSelection.Of<ShadcnLanguage>(ShadcnStyles.Nova)
                  .WithAppearance(ThemeAppearance.Dark)
                  .WithDensity(DesignDensity.Compact));
```

应用提交后根据 `result.Status` 更新选择器。`Committed` 和 `NoOp` 表示请求已生效。

根主题之下可以嵌套 `ThemeConfigProvider`。局部配置可用 `WithLanguage("Shadcn")` 为该区域选择已启用的语言，明暗与密度独立继承。例如父区域已是暗色，下面的配置压缩子树的密度，并为其中的 Button 提供专用留白。修改设置时整体替换不可变的 `Config`。[局部主题合并与发布](docs/architecture/systems/theming/runtime.md)

```csharp
using AtomUI.Desktop.Controls;
using AtomUI.Desktop.Controls.DesignTokens;
using AtomUI.Theme.Configuration;
using AtomUI.Theme.Languages;

public ThemeConfig LocalThemeConfig { get; } = new ThemeConfigBuilder()
    .WithDensity(DesignDensity.Compact)
    .WithControl(ButtonTokens.Identity, new ControlThemeConfigBuilder()
        .WithToken(nameof(ButtonToken.ContentPadding), "12,3")
        .Build())
    .Build();
```

```xml
<atom:ThemeConfigProvider Config="{Binding LocalThemeConfig}">
    <atom:Button Content="保存" Color="Primary" Variant="Solid" />
</atom:ThemeConfigProvider>
```

`SharedTokenResource` 读取当前作用域的全局值，`ButtonTokenResource` 读取 Button 的有效全局值和 Own Token，共享模板部件用 `OwnerTokenResource` 读取所属控件的有效全局值。控件级覆盖只影响该 identity 的取值，页面子树的主题边界由 `ThemeConfigProvider` 建立。[主题定制指南](docs/guides/theming/customization.md)

### 稳定部件与模板

只改 Card 正文区域的留白时，用生成的 `CardBodyStyle` 选择公开的 `body` 部件。此处让留白跟随所在作用域的间距。默认模板和语言覆盖模板都应让同一专用 Style 命中它承诺的部件。

```xml
<atom:Card Header="账户信息">
    <atom:Card.Styles>
        <Style Selector="atom|Card">
            <atom:CardBodyStyle x:SetterTargetType="Border">
                <Setter Property="Padding" Value="{atom:SharedTokenResource PaddingLG}" />
            </atom:CardBodyStyle>
        </Style>
    </atom:Card.Styles>
    <TextBlock Text="账户内容" />
</atom:Card>
```

若目标是换一套模板结构，语言取值包可以导出按控件类型键登记的编译 ControlTheme。框架先查当前语言，再查已登记的基语言，最后使用控件包默认主题。应用显式设置的主题遵循 Avalonia 的资源和属性优先级。[Semantic Part 契约](docs/architecture/systems/theming/semantic-parts.md) · [主题覆盖注册](docs/architecture/foundations/control-registration-contracts.md)

## Sources & Maintenance

三组基准取值的核对日期为 **2026-12-06**。`version: alpha` 标识 DESIGN.md 格式版本。更新语言种子、控件取值或模板时，从同一语言、风格、明暗、密度和形态的运行时读取有效值，再核对消费该值的控件状态。中英文版同步更新 YAML、对照表和代码示例，并检查格式与引用。

- 语言的依赖边界、求值顺序和显式覆盖优先级见[设计语言架构](docs/architecture/systems/theming/design-languages.md)。新增语言、控件取值包或派生规则见[编写设计语言](docs/guides/theming/writing-design-languages.md)。
- 三个样本的种子与风格分别见 [Daybreak Blue](src/DesignLanguages/AntDesign/AtomUI.DesignLanguages.AntDesign/Themes/DaybreakBlue.theme.xml)、[Shadcn 语言包](src/DesignLanguages/Shadcn/AtomUI.DesignLanguages.Shadcn/README.md)和 [PrimeNG 语言包](src/DesignLanguages/PrimeNG/AtomUI.DesignLanguages.PrimeNG/README.md)。
- 静态设计工具读取的字段与单位遵循 [DESIGN.md 格式规范](https://github.com/google-labs-code/design.md/blob/main/docs/spec.md)。
