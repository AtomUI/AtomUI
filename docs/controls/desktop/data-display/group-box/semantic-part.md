# GroupBox Semantic Part 契约

本文档定义 `GroupBox` 对应用公开的 Semantic Part、选择器、类型约束、数量语义和定制边界。GroupBox 的整体设计见
[GroupBox 桌面版架构设计](overview.md)，真实模板与生命周期见 [GroupBox 桌面版实现原理](implementation.md)，系统级规则见
[AtomUI Semantic Part 系统设计](../../../../architecture/systems/theming/semantic-parts.md)。

## 1. Semantic Parts

`GroupBox` 公开 `root`、`header`、`icon`、`title`、`content` 五个职责区域：

| Part | Selector | ContractType | Cardinality | Customization | AtomUI 节点 |
| --- | --- | --- | --- | --- | --- |
| `root` | 控件本身 | `GroupBox` | `Single` | `Root` | `GroupBox` owner |
| `header` | `.semantic-header` | `Border` | `Single` | `Selector` | `Border#PART_HeaderContent` |
| `icon` | `.semantic-icon` | `IconPresenter` | `Single` | `Selector` | `IconPresenter#PART_HeaderIconPresenter` |
| `title` | `.semantic-title` | `TextBlock` | `Single` | `Selector` | `TextBlock#PART_HeaderPresenter` |
| `content` | `.semantic-content` | `ContentPresenter` | `Single` | `Selector` | `ContentPresenter#PART_ContentPresenter` |

五个区域都属于 `GroupBox`，从 6.2.0 起提供。根区域直接使用控件属性。

### 1.1 `GroupBox`

#### `root`

| 字段 | 值 |
| --- | --- |
| Owner | `GroupBox` |
| Part | `root` |
| Selector | GroupBox 本身 |
| SelectorRoute | 不适用 |
| Style Type | 不适用（root 不生成 Style） |
| ContractType | `GroupBox` |
| Cardinality | `Single` |
| Customization | `Root` |
| CrossVisualRoot | `false` |
| RuntimeCreated | `false` |
| AtomUI 节点 | `GroupBox` owner（可见边框与背景由 owner `Render` 自绘，无模板节点承载） |
| 职责 | GroupBox root 是分组边框、背景、圆角、内容内边距与标题位置的统一 owner。 |
| 相关 API | `HeaderTitle`、`HeaderTitleColor`、`HeaderIcon`、`HeaderTitlePosition`、`HeaderFontSize`、`HeaderFontStyle`、`HeaderFontWeight`、`Background`、`BackgroundSizing`、`BorderBrush`、`BorderThickness`、`CornerRadius`、`Padding`、`Content`、`ContentTemplate` |
| 相关 Token | GroupBoxToken、SharedToken |
| 稳定性 | stable since 6.2.0 |

#### `header`

| 字段 | 值 |
| --- | --- |
| Owner | `GroupBox` |
| Part | `header` |
| Selector | `.semantic-header` |
| SelectorRoute | `/template/ .semantic-header` |
| Style Type | `GroupBoxHeaderStyle` |
| ContractType | `Border` |
| Cardinality | `Single` |
| Customization | `Selector` |
| CrossVisualRoot | `false` |
| RuntimeCreated | `false` |
| AtomUI 节点 | `Border#PART_HeaderContent` |
| 职责 | 统一表示 Header 内容区域（图标与标题的承载区域）的背景、内边距与水平对齐；该区域的 bounds 同时是边框缺口的几何来源。 |
| 相关 API | `HeaderTitle`、`HeaderIcon`、`HeaderTitlePosition`、`HeaderFontSize`、`HeaderFontStyle`、`HeaderFontWeight` |
| 相关 Token | `HeaderContentPadding`、`HeaderContainerMargin`、SharedToken |
| 稳定性 | stable since 6.2.0 |

#### `icon`

| 字段 | 值 |
| --- | --- |
| Owner | `GroupBox` |
| Part | `icon` |
| Selector | `.semantic-icon` |
| SelectorRoute | `/template/ .semantic-icon` |
| Style Type | `GroupBoxIconStyle` |
| ContractType | `IconPresenter` |
| Cardinality | `Single` |
| Customization | `Selector` |
| CrossVisualRoot | `false` |
| RuntimeCreated | `false` |
| AtomUI 节点 | `IconPresenter#PART_HeaderIconPresenter` |
| 职责 | 统一表示 Header 图标的尺寸、颜色与间距。 |
| 相关 API | `HeaderIcon` |
| 相关 Token | `HeaderIconMargin`、`IconSizeLG`、SharedToken |
| 稳定性 | stable since 6.2.0 |

#### `title`

| 字段 | 值 |
| --- | --- |
| Owner | `GroupBox` |
| Part | `title` |
| Selector | `.semantic-title` |
| SelectorRoute | `/template/ .semantic-title` |
| Style Type | `GroupBoxTitleStyle` |
| ContractType | `TextBlock` |
| Cardinality | `Single` |
| Customization | `Selector` |
| CrossVisualRoot | `false` |
| RuntimeCreated | `false` |
| AtomUI 节点 | `TextBlock#PART_HeaderPresenter` |
| 职责 | 统一表示标题文字的布局、颜色、字体与对齐。 |
| 相关 API | `HeaderTitle`、`HeaderTitleColor`、`HeaderFontSize`、`HeaderFontStyle`、`HeaderFontWeight` |
| 相关 Token | SharedToken（`ColorText`、`FontSize`） |
| 稳定性 | stable since 6.2.0 |

#### `content`

| 字段 | 值 |
| --- | --- |
| Owner | `GroupBox` |
| Part | `content` |
| Selector | `.semantic-content` |
| SelectorRoute | `/template/ .semantic-content` |
| Style Type | `GroupBoxContentStyle` |
| ContractType | `ContentPresenter` |
| Cardinality | `Single` |
| Customization | `Selector` |
| CrossVisualRoot | `false` |
| RuntimeCreated | `false` |
| AtomUI 节点 | `ContentPresenter#PART_ContentPresenter` |
| 职责 | 统一表示分组内容区域的内边距、背景与内容呈现。 |
| 相关 API | `Content`、`ContentTemplate`、`Padding`、`HorizontalContentAlignment`、`VerticalContentAlignment` |
| 相关 Token | `ContentPadding`、SharedToken |
| 稳定性 | stable since 6.2.0 |

`root` 是隐式 Part，不添加 `.semantic-root`。`ContractType` 只定义 Setter 可以稳定依赖的最低 public 类型，并通过
`x:SetterTargetType` 提供 AXAML 编译期类型上下文；它不参与 `.semantic-*` 的身份匹配。`header` 的承载节点是公开的
`Border`，`icon` 是公开的 `IconPresenter`，`content` 是公开的 `ContentPresenter`；`title` 的 `ContractType` 取
`Avalonia.Controls.TextBlock` 而不是节点自身的派生类型 `AtomUI.Desktop.Controls.TextBlock`——派生类型同样满足该契约，
取基类可以让后续把节点替换为普通 `TextBlock` 保持兼容；收窄到派生类型属于破坏性变更。

`header`、`icon`、`title`、`content` 全部是 `GroupBoxTheme.axaml` 单一 `ControlTemplate` 内的静态节点，`TemplatedParent`
为 GroupBox owner 本身，因此四个 Part 声明 `RuntimeCreated=false` 且不携带显式 `SelectorRoute`；生成器按
[Semantic Part Generator §2.3](../../../../modules/generator/semantic-part-generator.md)把静态根模板 Part 的 route 规范化为
`/template/ .<SelectorClass>`。`icon` 与 `title` 在模板中位于 `header` 节点内部（`Border` → 内部标题面板），
但都不跨越第二层模板边界，`TemplatedParent` 仍是 GroupBox owner，因此单一 `/template/` 路由已经足够，不需要为它们声明
更宽的 logical descendant 路由。GroupBox 没有任何由 C# 创建并注入 marker 的 Part，也不存在跨视觉根 Part。

GroupBox 只有一个叶子主题资产（`src/AtomUI.Desktop.Controls/GroupBox/Themes/GroupBoxTheme.axaml`），没有第二个
`ControlTemplate` 变体、没有 Browser 变体、没有派生模板，也不存在用于聚合的 `*Themes.axaml` 参与校验；因此不存在
marker 覆盖缺口。

## 2. Part 说明

### 2.1 root

分组自行绘制外框和背景。通过控件或限定到该控件的普通 Style 设置边框、底色、圆角、默认正文内边距和标题位置。
根区域不生成专用 Style。

### 2.2 header

`GroupBoxHeaderStyle` 定制标题块的背景、内边距和外边距。标题块的实际边界决定缺口宽度。
`Padding` 会扩大缺口，`Margin` 只影响标题块的布局位置。空标题且无图标时，整个标题块隐藏。

### 2.3 icon

`GroupBoxIconStyle` 定制呈现器的 `Width`、`Height` 和 `IconBrush`。该呈现器随模板创建。
移除图标时它不占布局空间，再次指定图标时会复用。只有图标时默认没有图文间距。

### 2.4 title

`GroupBoxTitleStyle` 定制标题的前景、字体、装饰和省略方式。目标契约类型是 `Avalonia.Controls.TextBlock`。
标题宽度受图标和剩余空间约束，单行显示，省略只影响呈现，不修改 `HeaderTitle` 或无障碍名称。

### 2.5 content

`GroupBoxContentStyle` 定制正文呈现器。其 `Padding` 覆盖从分组接收的内边距，不与之相加。
分组的内容对齐属性传给呈现器。正文模板生成的后代属于应用，不属于此部件的选择器范围。

## 3. Selector 用法

应用级样式先限定 GroupBox owner，再通过生成的 Semantic Style 进入 Part。生成类型已经封装 owner 类型保护与
`SelectorRoute`，用户不需要复制模板路径：

```xml
<Application.Styles>
    <Style Selector="atom|GroupBox">
        <atom:GroupBoxHeaderStyle x:SetterTargetType="Border">
            <Setter Property="Background" Value="#F0F0F0" />
            <Setter Property="Padding" Value="12,2" />
        </atom:GroupBoxHeaderStyle>

        <atom:GroupBoxTitleStyle x:SetterTargetType="TextBlock">
            <Setter Property="Foreground" Value="#141414" />
        </atom:GroupBoxTitleStyle>

        <atom:GroupBoxIconStyle x:SetterTargetType="atom:IconPresenter">
            <Setter Property="Width" Value="18" />
            <Setter Property="Height" Value="18" />
            <Setter Property="IconBrush" Value="#1677FF" />
        </atom:GroupBoxIconStyle>

        <atom:GroupBoxContentStyle x:SetterTargetType="ContentPresenter">
            <Setter Property="Padding" Value="16" />
        </atom:GroupBoxContentStyle>
    </Style>
</Application.Styles>
```

使用类选择器或属性选择器限定分组实例，例如 `atom|GroupBox[HeaderTitlePosition=Center]`。
专用 Style 通过语义类命中模板节点。设置在目标部件上的本地值优先于 Style，触发式 Setter 可以覆盖模板投影。
同一优先级下按实际样式顺序决定有效值。

## 4. 状态与数量语义

内置模板下四个非根部件均为 `Single`。标题为空白时隐藏文字。没有图标时隐藏呈现器。
两者均为空时，标题块一起隐藏。标题位置、正文、背景变化和模板重套均不增加部件数量。

## 5. 尺寸基线

分组没有独立尺寸档。自然高度由边框、可见标题行及其外边距、正文内边距和正文期望尺寸组成。
`HeaderContainerMargin` 设置标题块外边距，`HeaderContentPadding` 决定标题块内边距。
图标和文字并列时 `HeaderIconMargin` 决定图文间距。各语言默认值见 [Token 设计](token.md)。

## 6. 定制边界

`PART_Frame` 是布局用的 `DockPanel`。图文排布、缺口几何和应用提供的图标内部都不单独发布为语义区域。
父子分组的部件分别限定到各自的模板。自定义标题背景可以透明或半透明，缺口始终通过几何排除形成。

## 7. 兼容性与验证

变更部件名称、类型、数量或路由需要同步更新描述符和模板。验证四个专用 Style 每个都只命中一个节点，
并检查实际的标题内边距、字重、图标尺寸和正文内边距。在明暗、双向布局、透明背景、模板重套及 NativeAOT 下，
分别检查部件是否存在、是否可见、实际占位与缺口是否一致。
