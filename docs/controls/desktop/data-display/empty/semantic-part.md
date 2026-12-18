# Empty Semantic Part 契约

本文档定义 Empty 对应用公开的 Semantic Part、Selector、类型约束、数量语义和定制边界。Empty 的整体设计见
[Empty 桌面版架构设计](overview.md)，真实模板节点与生命周期见 [Empty 桌面版实现原理](implementation.md)，系统级规则见
[AtomUI Semantic Part 系统设计](../../../../architecture/systems/theming/semantic-parts.md)。

## 1. Semantic Parts

Empty 公开 `root`、`image`、`description` 和 `footer` 四个 Semantic Part。该契约以 AtomUI 的 public API、静态
ControlTemplate 和 Avalonia 样式优先级作为实现事实。

### 1.1 `Empty`

#### `root`

| 字段 | 值 |
| --- | --- |
| Owner | `Empty` |
| Part | `root` |
| Selector | Empty 本身 |
| SelectorRoute | 不适用 |
| Style Type | 不适用（root 不生成 Style） |
| ContractType | `Empty` |
| Cardinality | `Single` |
| Customization | `Root` |
| CrossVisualRoot | `false` |
| RuntimeCreated | `false` |
| AtomUI 节点 | Empty owner |
| 职责 | 空状态的根布局、整体对齐、可见性和根视觉样式 owner。 |
| 相关 API | `Background`、`BorderBrush`、`BorderThickness`、`CornerRadius`、`Padding`、`StrokeDashArray` 及标准布局属性 |
| 相关 Token | EmptyToken、SharedToken |
| 稳定性 | stable since 6.2.0 |

#### `image`

| 字段 | 值 |
| --- | --- |
| Owner | `Empty` |
| Part | `image` |
| Selector | `.semantic-image` |
| SelectorRoute | `/template/ .semantic-image` |
| Style Type | `EmptyImageStyle` |
| ContractType | `Control` |
| Cardinality | `Multiple` |
| Customization | `Selector` |
| CrossVisualRoot | `false` |
| RuntimeCreated | `false` |
| AtomUI 节点 | `Svg#PART_SvgImage` 和 `ContentPresenter#ImageContent` |
| 职责 | 承载预设、外部 SVG 或自定义内容，同一时刻最多显示一个节点。 |
| 相关 API | `PresetImage`、`SvgPath`、`SvgMarkup`、`Image`、`ImageTemplate`、`IsImageVisible`、`SizeType` |
| 相关 Token | `EmptyImgHeight`、`EmptyImgHeightMD`、`EmptyImgHeightSM`、图形颜色资源 |
| 稳定性 | stable since 6.2.0 |

#### `description`

| 字段 | 值 |
| --- | --- |
| Owner | `Empty` |
| Part | `description` |
| Selector | `.semantic-description` |
| SelectorRoute | `/template/ .semantic-description` |
| Style Type | `EmptyDescriptionStyle` |
| ContractType | `ContentPresenter` |
| Cardinality | `Single` |
| Customization | `Selector` |
| CrossVisualRoot | `false` |
| RuntimeCreated | `false` |
| AtomUI 节点 | 描述 `ContentPresenter#Description` |
| 职责 | 展示本地化默认描述或调用方提供的 `Description`，文字与自定义内容都在该节点内（对应 Ant Design `.ant-empty-description`）。 |
| 相关 API | `Description`、`IsDescriptionVisible`、`IsDescriptionSpaceReserved`、`SizeType` |
| 相关 Token | `DescriptionMargin`、`DescriptionMarginSM`、SharedToken 文本颜色 |
| 稳定性 | stable since 6.2.0 |

#### `footer`

| 字段 | 值 |
| --- | --- |
| Owner | `Empty` |
| Part | `footer` |
| Selector | `.semantic-footer` |
| SelectorRoute | `/template/ .semantic-footer` |
| Style Type | `EmptyFooterStyle` |
| ContractType | `ContentPresenter` |
| Cardinality | `Single` |
| Customization | `Selector` |
| CrossVisualRoot | `false` |
| RuntimeCreated | `false` |
| AtomUI 节点 | Footer `ContentPresenter` |
| 职责 | 承载创建、刷新、返回或其他空状态后续操作。 |
| 相关 API | `Footer`、`FooterTemplate` |
| 相关 Token | `FooterMargin`、SharedToken |
| 稳定性 | stable since 6.2.0 |

## 2. Part 说明

### 2.1 `root`

`root` 是 Empty 控件实例本身，不增加 `.semantic-root` marker。它适合定制 `Background`、`BorderBrush`、
`BorderThickness`、`CornerRadius`、`Padding`、`StrokeDashArray`、`Margin`、`HorizontalAlignment`、`VerticalAlignment`、
`Opacity` 和整体可见性。背景、边框、圆角、Padding 和虚线节奏由模板私有表面 `DashedBorder` 投影；
调用方不得依赖该 `DashedBorder` 或内部 `StackPanel`，它们只是当前表面承载和纵向排列的实现节点。

### 2.2 `image`

两个节点都静态标记为 `semantic-image`。`EmptyImageStyle` 对它们设置相同的高度、透明度或变换。
需要分类设置时，在 `EmptyImageStyle` 中分别嵌套 `^:is(Svg)` 与 `^:is(ContentPresenter)`。同一属性只在公共层或分类层设置一次。移除外层类时两类设置都应撤销，说明和页脚不受影响。
应用通过 `ImageTemplate` 定制内容内部的布局。不要在语义样式中改写 SVG 来源或强制显示隐藏的节点。
同一模板切换来源和摘挂时两个节点保持身份，重套模板后样式命中新节点。
图片同步规则见[生命周期与模板接入](implementation.md#6-生命周期与模板接入)。

### 2.3 `description`

`EmptyDescriptionStyle` 命中描述呈现器。字符串由 AtomUI `TextBlock` 展示，继承呈现器的文字颜色、对齐和换行设置。
控件或模板化数据也由同一呈现器承载。用户内容的本地值优先于继承值。
空白内容默认收起，IsDescriptionSpaceReserved 可为其保留一行。IsDescriptionVisible=false 总会收起描述。

### 2.4 `footer`

`footer` marker 静态放置在 Footer `ContentPresenter`。`Footer=null` 时 Presenter 隐藏，非空时由 `FooterTemplate`、显式 Control、
字符串或 Avalonia DataTemplate 机制生成内容。Presenter 始终由 Empty owner 管理，用户 Footer 内容创建的子树不继承 `footer`
身份，也不属于 Empty 的其他 Semantic Part。

## 3. Selector 用法

生成的 Semantic Style 封装 owner-relative `SelectorRoute`，用户只需要在普通 Empty owner Style 中嵌套目标 Style，并显式提供
`x:SetterTargetType`：

```xml
<Application.Styles>
    <Style Selector="atom|Empty">
        <atom:EmptyImageStyle x:SetterTargetType="Control">
            <Setter Property="Opacity" Value="0.72" />
        </atom:EmptyImageStyle>

        <atom:EmptyDescriptionStyle x:SetterTargetType="ContentPresenter">
            <Setter Property="Foreground" Value="DarkSlateBlue" />
        </atom:EmptyDescriptionStyle>

        <atom:EmptyFooterStyle x:SetterTargetType="ContentPresenter">
            <Setter Property="Margin" Value="0,16,0,0" />
        </atom:EmptyFooterStyle>
    </Style>
</Application.Styles>
```

对特定业务 class 定制时，把限定条件放在 owner 一侧：

```xml
<Style Selector="atom|Empty.compact-empty">
    <atom:EmptyImageStyle x:SetterTargetType="Control">
        <Setter Property="Height" Value="40" />
    </atom:EmptyImageStyle>
</Style>
```

不得使用以下写法：

- `.semantic-root` 或模板外层 `StackPanel` selector。
- `Svg#PART_SvgImage`、`ContentPresenter#Description` 或 Footer Presenter Name。
- `Control.semantic-image`、`:is(Control).semantic-image` 等类型前缀。
- 复制 `/template/ .semantic-*` 完整 route 作为主要用户写法。
- 进入 Footer 用户内容、SVG 内部绘制树或其他嵌套控件模板继续匹配 Empty Part。

## 4. 状态与数量语义

| 状态 | root | image | description | footer |
| --- | --- | --- | --- | --- |
| 默认描述、无 Footer | 1 | 2，显示预设 | 1，可见 | 1，隐藏 |
| `IsDescriptionVisible=false` 或 `Description=null` | 1 | 2 | 1，隐藏 | 1，按内容决定可见性 |
| `Description=""` | 1 | 2 | 1，空文本 | 1，按内容决定可见性 |
| `Footer` 非空 | 1 | 2 | 1 | 1，可见 |
| Default、Simple、SvgPath、SvgMarkup | 1 | 2，仅 SVG 可见 | 1 | 1 |
| 自定义 Image | 1 | 2，仅内容呈现器可见 | 1 | 1 |
| 清空所有图片来源 | 1 | 2，均隐藏 | 1 | 1 |

数量统计的是模板节点。尺寸和可见性只影响布局，模板更换才会创建一组新节点。

## 5. 尺寸、布局与 Token 边界

Empty 只支持 `Large`、`Middle`、`Small` 三档 `SizeType`：

| SizeType | image 高度 | description 上边距 | footer 上边距 |
| --- | --- | --- | --- |
| Large | `EmptyImgHeight` | `DescriptionMargin` | `FooterMargin` |
| Middle | `EmptyImgHeightMD` | `DescriptionMarginSM` | `FooterMargin` |
| Small | `EmptyImgHeightSM` | `DescriptionMarginSM` | `FooterMargin` |

无图片时默认描述外距为零。Footer 间距不随 SizeType 改变，用于保持 footer 与前一内容区域之间的稳定 spacing。Semantic Style 可以覆盖 image `Height`、
description/footer `Margin` 等布局属性；最终 Measure/Arrange 仍受 root 对齐、调用方约束和 Footer 内容自身尺寸影响。
默认主题不得通过本地值或 C# 写入压制应用级 Semantic Setter。

## 6. 定制边界

以下区域明确不属于 Empty Semantic Part：

- 模板表面 `DashedBorder`、内部 `StackPanel`、`PART_SvgImage` 名称和 Description/Footer 节点 Name。
- 内置 Default/Simple SVG 的 path、shape、brush 和绘制子树。
- Footer 用户内容创建的 Button、文本、布局容器或 DataTemplate 子树。
- `BuiltInImageBuilder`、内部颜色属性和 `OwnerTokenSet` 等实现细节。
- 使用 Empty 作为 ListBox、ListView、TreeView 或 Cascader 默认 empty indicator 时的外部 Presenter。

Empty 不提供 Semantic Part Theme 替换，也不跨 VisualRoot。所有非 root Part 均使用 Selector customization；默认 ControlTheme 不得
消费 `.semantic-*` 作为自身样式机制。

## 7. 兼容性与验证

删除或重命名 Part、修改 selector class、收窄 `ContractType`、改变 cardinality、移除任一 marker，或者使 Footer API 与 Presenter
语义不一致，均属于公共主题契约变更。

验证至少覆盖：

- descriptor 中只有 `root`、`description`、`footer`、`image`，字段值与本文一致。
- `EmptyImageStyle`、`EmptyDescriptionStyle`、`EmptyFooterStyle` 生成并能在 AXAML 中编译。
- 默认模板四个非根节点的 marker 均为静态 `Classes.semantic-*="True"`，不出现 `.semantic-root`。
- `IsDescriptionVisible` 和空描述共同控制 description 节点可见性，模板应用前设置、运行时切换和 re-template 后都正确。
- Footer 支持 `null`、字符串、Control、`FooterTemplate` 和运行时替换，且旧内容不被 owner 保留。
- 预设、路径、内联 SVG 和自定义图片切换时，两个 image 节点的身份和样式保持，且最多一个可见。
- 同一模板实例摘挂后图片恢复，生成的专用 Style 仍命中同一 target，不通过代码设置图片节点的样式属性补偿。
- Large、Middle、Small 的 image 高度、description margin 和 footer margin 使用完整一致的尺寸基线。
- root 的背景、边框、圆角、Padding 和 `StrokeDashArray` 投影生效，三个生成 Style 在 Application、局部 Styles 与
  owner class scope 中遵循 Avalonia 样式优先级。
- Gallery Semantic Preview 只在首次选择 Semantic Parts Tab 后创建。
- 默认主题不消费 `.semantic-*`；未声明用户 Semantic Style 时不增加 VisualTree 搜索、反射或运行时 selector 组装。
