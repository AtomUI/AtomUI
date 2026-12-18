# Expander Semantic Part 契约

本文档定义 `Expander` 对应用公开的 Semantic Part、选择器、类型约束、数量语义和定制边界。Expander 的整体设计见
[Expander 桌面版架构设计](overview.md)，真实模板与生命周期见 [Expander 桌面版实现原理](implementation.md)，系统级规则见
[AtomUI Semantic Part 系统设计](../../../../architecture/systems/theming/semantic-parts.md)。

## 1. Semantic Parts

五个区域都属于当前 `Expander`。根节点由生成器隐式登记，其余四个区域在同一个模板中声明。
应用通过生成的专用 Style 访问各区域，嵌套面板使用各自的模板作用域。

### 1.1 `Expander`

#### `root`

| 字段 | 值 |
| --- | --- |
| Owner | `Expander` |
| Part | `root` |
| Selector | Expander 本身 |
| SelectorRoute | 不适用 |
| Style Type | 不适用（root 不生成 Style） |
| ContractType | `Expander` |
| Cardinality | `Single` |
| Customization | `Root` |
| CrossVisualRoot | `false` |
| RuntimeCreated | `false` |
| AtomUI 节点 | Expander owner（根边框投影到 `PART_Frame`） |
| 职责 | Expander root 是单面板展开状态、展开方向、视觉模式与根边框样式的统一 owner。 |
| 相关 API | `IsExpanded`、`ExpandDirection`、`StyleVariant`、`BorderBrush`、`BorderThickness`、`CornerRadius`、`TriggerType`、`ExpandIconPosition`、`SizeType`、`IsMotionEnabled`、`HeaderPadding`、`ContentPadding`、`Header`、`Content`、`AddOnContent` |
| 相关 Token | ExpanderToken、SharedToken |
| 稳定性 | stable since 6.2.0 |

#### `header`

| 字段 | 值 |
| --- | --- |
| Owner | `Expander` |
| Part | `header` |
| Selector | `.semantic-header` |
| SelectorRoute | `/template/ .semantic-header` |
| Style Type | `ExpanderHeaderStyle` |
| ContractType | `PixelAlignedBorder` |
| Cardinality | `Single` |
| Customization | `Selector` |
| CrossVisualRoot | `false` |
| RuntimeCreated | `false` |
| AtomUI 节点 | `PixelAlignedBorder#PART_HeaderDecorator` |
| 职责 | 统一表示头部区域的背景、内边距、字体/行高与命中光标。 |
| 相关 API | `SizeType`、`HeaderPadding`、`TriggerType`、`StyleVariant`、`IsEnabled`、`ExpandDirection` |
| 相关 Token | `HeaderBg`、`HeaderFontWeight`、`HeaderPadding`、`HeaderPaddingSM`、`HeaderPaddingLG`、SharedToken |
| 稳定性 | stable since 6.2.0 |

#### `icon`

| 字段 | 值 |
| --- | --- |
| Owner | `Expander` |
| Part | `icon` |
| Selector | `.semantic-icon` |
| SelectorRoute | `/template/ .semantic-icon` |
| Style Type | `ExpanderIconStyle` |
| ContractType | `IconButton` |
| Cardinality | `Single` |
| Customization | `Selector` |
| CrossVisualRoot | `false` |
| RuntimeCreated | `false` |
| AtomUI 节点 | `IconButton#PART_ExpandButton` |
| 职责 | 统一表示展开/收起箭头的大小、位置、边距与旋转视觉。 |
| 相关 API | `ExpandIcon`、`ExpandIconPosition`、`IsExpandIconVisible`、`IsExpanded`、`ExpandDirection`、`HeaderPadding`、`TriggerType`、`IsEnabled` |
| 相关 Token | `IconSizeSM`、`LeftExpandButtonHMargin`、`RightExpandButtonHMargin`、SharedToken |
| 稳定性 | stable since 6.2.0 |

#### `title`

| 字段 | 值 |
| --- | --- |
| Owner | `Expander` |
| Part | `title` |
| Selector | `.semantic-title` |
| SelectorRoute | `/template/ .semantic-title` |
| Style Type | `ExpanderTitleStyle` |
| ContractType | `ContentPresenter` |
| Cardinality | `Single` |
| Customization | `Selector` |
| CrossVisualRoot | `false` |
| RuntimeCreated | `false` |
| AtomUI 节点 | `ContentPresenter#PART_HeaderPresenter` |
| 职责 | 统一表示标题文字的布局、颜色、字体与对齐。 |
| 相关 API | `Header`、`HeaderTemplate`、`SizeType`、`IsEnabled`、`HeaderPadding` |
| 相关 Token | `HeaderColor`、`ColorTextDisabled`、SharedToken |
| 稳定性 | stable since 6.2.0 |

#### `body`

| 字段 | 值 |
| --- | --- |
| Owner | `Expander` |
| Part | `body` |
| Selector | `.semantic-body` |
| SelectorRoute | `/template/ .semantic-body` |
| Style Type | `ExpanderBodyStyle` |
| ContractType | `ContentPresenter` |
| Cardinality | `Optional` |
| Customization | `Selector` |
| CrossVisualRoot | `false` |
| RuntimeCreated | `false` |
| AtomUI 节点 | `ContentPresenter#PART_ContentPresenter` |
| 职责 | 统一表示内容区域的内边距、背景与内容呈现。 |
| 相关 API | `Content`、`ContentTemplate`、`ContentPadding`、`SizeType`、`StyleVariant` |
| 相关 Token | `ContentPadding`、`ContentPaddingSM`、`ContentPaddingLG`、`ContentBg`、`HeaderBg`、SharedToken |
| 稳定性 | stable since 6.2.0 |

根节点由类型选择器命中，无需额外标记。`ContractType` 为 Setter 提供编译期类型。
四个专用样式均使用[生成器的模板路由](../../../../modules/generator/semantic-part-generator.md)。
标题经过旋转宿主，正文经过视口，两者的模板所有者仍然是当前面板。

## 2. Part 说明

- `root` 提供状态、边框与圆角。默认模板的外框统一裁剪内部背景，标题和正文可以使用不透明画刷。
- `header` 包含图标、标题和附加内容。横向展开时整个区域旋转，选择器仍以面板为模板宿主。
- `icon` 对应按钮，适合设置图标宽高和画刷。按钮的位置、可见性和旋转受面板状态控制。
- `title` 是标题数据的呈现区域，默认单行标题按剩余宽度省略。附加内容有独立的呈现器。
- `body` 接收正文数据及模板，在靠近标题的一侧绘制分隔线。外层视口只负责展示、裁剪和动效。

## 3. Selector 用法

在应用的样式作用域内限定目标面板。生成的样式负责解析模板路由。

```xml
<StackPanel.Styles>
    <Style Selector="atom|Expander.details">
        <Setter Property="CornerRadius" Value="10" />
        <atom:ExpanderHeaderStyle x:SetterTargetType="atom:PixelAlignedBorder">
            <Setter Property="Background" Value="{atom:SharedTokenResource ColorInfoBg}" />
        </atom:ExpanderHeaderStyle>
        <atom:ExpanderIconStyle x:SetterTargetType="atom:IconButton">
            <Setter Property="IconWidth" Value="18" />
            <Setter Property="IconHeight" Value="18" />
        </atom:ExpanderIconStyle>
        <atom:ExpanderTitleStyle x:SetterTargetType="ContentPresenter">
            <Setter Property="FontWeight" Value="Bold" />
        </atom:ExpanderTitleStyle>
        <atom:ExpanderBodyStyle x:SetterTargetType="ContentPresenter">
            <Setter Property="Padding" Value="16,12" />
        </atom:ExpanderBodyStyle>
    </Style>
</StackPanel.Styles>
```

## 4. 状态与数量语义

标题栏、图标按钮和标题呈现器各有一个。隐藏图标只取消显示和布局占位。
首次展开前，正文可能尚未接入视觉树。首次展开后正文恰有一个，再次收起时仍可保留已创建的节点。
`body` 的可选数量仅描述该呈现历史。控件切换主题、触发方式或尺寸时不会创建第二个正文。

## 5. 定制边界

正文的语义标记位于 Expander 生成的呈现器。视口自身模板中的同名呈现器不属于该区域。
使用根属性设置方向和外观，使用专用样式设置部件属性。内层布局面板及其停靠关系由模板维护。
用户提供的标题、正文子控件可以设置自己的本地样式。

## 6. 兼容性与验证

替换模板后核对标记、类型和路径。四个专用样式应分别命中当前实例的目标，
并在隐藏图标、首次展开、重新收起、切换方向和嵌套面板时保持作用域隔离。
使用实际窗口检查高对比背景在外框圆角处的裁剪。默认间距和颜色见 [Token 设计](token.md)。
