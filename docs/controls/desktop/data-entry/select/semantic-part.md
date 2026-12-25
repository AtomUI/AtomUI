# Select Semantic Part 契约

本文档定义 Select 控件公开的 Semantic Part、Selector、类型约束、数量语义和定制边界。控件整体设计见
[Select 桌面版架构设计](overview.md)，真实模板、marker 映射与状态流见
[Select 桌面版实现原理](implementation.md)，系统级规则见
[AtomUI Semantic Part 系统设计](../../../../architecture/systems/theming/semantic-parts.md)。

## 1. Semantic Parts

Select 是唯一 Semantic owner，公开 13 个 Semantic Part（语义对齐：`item` / `itemContent` /
`itemRemove` 对应上游多选标签的 `item` 分组，`popup.*` 对应上游 `popup` 分组的 `root` / `list` /
`listItem`）。声明位于 `Select.SemanticParts.cs` partial 文件。

触发区部件的 marker 位于 `SelectTheme.axaml` 宿主模板内：`prefix` / `suffix` 借用共享
`AddOnDecoratedBoxTheme` 的 `.semantic-scope-prefix` / `.semantic-scope-suffix` scope 锚点路由到宿主模板
投影给 decorated box 的内容节点（与 Cascader 同构）；`content` / `placeholder` / `input` 直接标注宿主模板
节点。`input` 额外在多选/标签模式的运行时搜索框上注入同一 marker（`SelectResultOptionsBox` 创建搜索框时注入），
使过滤输入在非单选态同样可被语义高亮与样式命中。`clear` / `item` / `itemContent` / `itemRemove` 声明 `CrossNestedOwners=true`：`clear` 的物理节点在
共享 `SelectHandle` 自有模板内；多选标签的物理节点在共享标签机制内——`item` 的标记由
`SelectResultOptionsBox` 在标签容器创建时注入，`itemContent` / `itemRemove` 的标记位于共享 `TagTheme`
模板（`SelectTag : Tag` 复用其模板），二者经 `item` 部件（RuntimeCreated，ContractType=`Tag`）承转主题链
完成校验。弹层三部件位于 owner 自有的 Popup 模板内：`popup.root` 标注在宿主模板的 `PopupFrame` 静态节点上，
`popup.list` 与 `popup.listItem` 的 marker 在运行时容器创建路径注入。

#### `root`

| 字段 | 值 |
| --- | --- |
| Owner | `Select` |
| Part | `root` |
| Selector | Select 本身 |
| SelectorRoute | 不适用 |
| Style Type | 不适用（root 不生成 Style） |
| ContractType | `Select` |
| Cardinality | `Single` |
| Customization | `Root` |
| CrossVisualRoot | `false` |
| RuntimeCreated | `false` |
| AtomUI 节点 | Select owner |
| 职责 | Select root 是数据源、选择、过滤、弹层与状态的组织边界。 |
| 相关 API | 全部 Select public API |
| 相关 Token | SelectToken、SharedToken |
| 稳定性 | stable since 6.2.0 |

**根边框与背景定制：** 可见外框由共享 `AddOnDecoratedBox` 帧绘制，其状态机拥有 `BorderBrush` 与
`Background`。owner 的 `BorderBrush` / `Background` 由模板绑定到帧的 `HostBorderBrush` / `HostBackground`，帧主题在全部
状态画刷之后把它们投射到帧上（对齐上游 root border/background 语义与输入族的根表面投射），因此在 owner-scoped Style
里直接写根 `Setter Property="BorderBrush"` / `Property="Background"` 即可定制外框：

```xml
<Style Selector="atom|Select.semantic-root-border">
    <Setter Property="BorderBrush" Value="#1677FF" />
    <Setter Property="Background" Value="#F0F5FF" />
</Style>
```

定制期间外框的 hover / focus / open 变色让位于根画刷，focus 的 `BoxShadow` 光晕不受影响；置空（或不设置）后恢复帧
状态机。投射发生在控件自身的模板内，嵌套 owner 各自投射到自己的帧。


#### `prefix`

| 字段 | 值 |
| --- | --- |
| Owner | `Select` |
| Part | `prefix` |
| Selector | `.semantic-prefix` |
| SelectorRoute | `/template/ .semantic-scope-input /template/ .semantic-scope-prefix > .semantic-prefix` |
| Style Type | `SelectPrefixStyle` |
| ContractType | `ContentPresenter` |
| Cardinality | `Single` |
| Customization | `Selector` |
| CrossVisualRoot | `false` |
| RuntimeCreated | `false` |
| AtomUI 节点 | `SelectTheme.axaml` 中投影给 `SelectAddOnDecoratedBox.InnerLeftContent` 的 `AddOnContentPresenter`（经 `$parent[atom:Select]` 编译绑定呈现公共 API 值） |
| 职责 | 选择框内容前缀区域，承载 `InnerLeftContent` 用户内容，在内容框内联展示。 |
| 相关 API | `InnerLeftContent`、`InnerLeftContentTemplate` |
| 相关 Token | SharedToken |
| 稳定性 | stable since 6.2.0 |

#### `content`

| 字段 | 值 |
| --- | --- |
| Owner | `Select` |
| Part | `content` |
| Selector | `.semantic-content` |
| SelectorRoute | `/template/ .semantic-content` |
| Style Type | `SelectContentStyle` |
| ContractType | `Panel` |
| Cardinality | `Single` |
| Customization | `Selector` |
| CrossVisualRoot | `false` |
| RuntimeCreated | `false` |
| AtomUI 节点 | `SelectTheme.axaml` 中 decorated box 内容面板 |
| 职责 | 选择内容面板，承载占位符、单选结果文本、搜索输入与多选标签盒。 |
| 相关 API | `PlaceholderText`、`SelectedOption`、`SelectedOptions` |
| 相关 Token | SharedToken |
| 稳定性 | stable since 6.2.0 |

#### `placeholder`

| 字段 | 值 |
| --- | --- |
| Owner | `Select` |
| Part | `placeholder` |
| Selector | `.semantic-placeholder` |
| SelectorRoute | `/template/ .semantic-content > .semantic-placeholder` |
| Style Type | `SelectPlaceholderStyle` |
| ContractType | `TextBlock` |
| Cardinality | `Single` |
| Customization | `Selector` |
| CrossVisualRoot | `false` |
| RuntimeCreated | `false` |
| AtomUI 节点 | `SelectTheme.axaml` 中 `PlaceholderText` |
| 职责 | 未选择任何项时显示的占位符文本。 |
| 相关 API | `PlaceholderText`、`PlaceholderForeground` |
| 相关 Token | SharedToken（ColorTextPlaceholder） |
| 稳定性 | stable since 6.2.0 |

#### `input`

| 字段 | 值 |
| --- | --- |
| Owner | `Select` |
| Part | `input` |
| Selector | `.semantic-input` |
| SelectorRoute | `/template/ .semantic-content >> .semantic-input` |
| Style Type | `SelectInputStyle` |
| ContractType | `TextBox` |
| Cardinality | `Single` |
| Customization | `Selector` |
| CrossVisualRoot | `false` |
| RuntimeCreated | `false` |
| AtomUI 节点 | 单选：`SelectTheme.axaml` 中 `PART_SingleFilterInput`；多选/标签：`SelectResultOptionsBox` 运行时创建的搜索 `SelectFilterTextBox`（两处均 internal，公共契约承诺 Avalonia `TextBox`） |
| 职责 | 过滤模式（`IsSearchEnabled`）下渲染的搜索输入框；单选时同一节点兼作只读结果展示，多选和标签模式使用标签盒内的运行时编辑框。`SelectInputStyle` 沿内容区后代匹配两种输入框。 |
| 相关 API | `IsSearchEnabled`、`Filter`、`FilterValue` |
| 相关 Token | SharedToken |
| 稳定性 | stable since 6.2.0 |

#### `suffix`

| 字段 | 值 |
| --- | --- |
| Owner | `Select` |
| Part | `suffix` |
| Selector | `.semantic-suffix` |
| SelectorRoute | `/template/ .semantic-scope-input /template/ .semantic-scope-suffix > .semantic-suffix` |
| Style Type | `SelectSuffixStyle` |
| ContractType | `StackPanel` |
| Cardinality | `Single` |
| Customization | `Selector` |
| CrossVisualRoot | `false` |
| RuntimeCreated | `false` |
| AtomUI 节点 | `SelectTheme.axaml` 中 `InnerRightContent` StackPanel |
| 职责 | 内容后缀区域，承载最大数量指示、用户 `InnerRightContent` 与选择 handle。 |
| 相关 API | `InnerRightContent`、`InnerRightContentTemplate`、`MaxCount` |
| 相关 Token | SharedToken `ColorTextQuaternary`（默认前景）、`ColorTextDescription`（Shadcn Luma 默认前景） |
| 稳定性 | stable since 6.2.0 |

下拉指示箭头与后缀内容继承 suffix 区的默认前景色 `ColorTextQuaternary`。Shadcn Luma 默认使用
`ColorTextDescription` 对应上游的 `muted-foreground`，应用显式提供的 `ColorTextQuaternary` 优先。
在 `SelectSuffixStyle` 上设置 `TextElement.Foreground` 可以同时定制箭头与后缀内容颜色（例如
`#1890FF` 蓝色箭头，与上游语义样式示例一致）。清除按钮、表单校验反馈与最大数量指示各自维护颜色，
不随该前景色变化。

#### `clear`

| 字段 | 值 |
| --- | --- |
| Owner | `Select` |
| Part | `clear` |
| Selector | `.semantic-clear` |
| SelectorRoute | `>> .semantic-scope-handle /template/ .semantic-clear` |
| Style Type | `SelectClearStyle` |
| ContractType | `Button` |
| Cardinality | `Single` |
| Customization | `Selector` |
| CrossVisualRoot | `false` |
| RuntimeCreated | `false` |
| AtomUI 节点 | `SelectHandleTheme.axaml` 中 `PART_ClearButton`（internal `InputClearIconButton`，公共契约承诺 Avalonia `Button`） |
| 职责 | 后缀 handle 内的清除按钮，`IsClearButtonEnabled` 启用、非空选择且输入区 hover / pressed 时可见。 |
| 相关 API | `IsClearButtonEnabled`、`Clear()` |
| 相关 Token | SharedToken |
| 稳定性 | stable since 6.2.0 |

#### `item`

| 字段 | 值 |
| --- | --- |
| Owner | `Select` |
| Part | `item` |
| Selector | `.semantic-item` |
| SelectorRoute | `/template/ .semantic-scope-tags /template/ .semantic-scope-tag-panel > .semantic-item` |
| Style Type | `SelectItemStyle` |
| ContractType | `Tag` |
| Cardinality | `Multiple` |
| Customization | `Selector` |
| CrossVisualRoot | `false` |
| RuntimeCreated | `true` |
| AtomUI 节点 | internal `SelectTag` 实例（`SelectResultOptionsBox` 创建标签容器时注入 marker），公共契约承诺 public `Tag` |
| 职责 | 多选模式下选择器中的选中标签。 |
| 相关 API | `Mode=Multiple`、`SelectedOptions`、`MaxTagCount`、`IsResponsiveTagMode` |
| 相关 Token | AbstractSelectInputToken（MultipleItemBg、FilledMultipleItemBg、MultipleItemHeight*） |
| 稳定性 | stable since 6.2.0 |

#### `itemContent`

| 字段 | 值 |
| --- | --- |
| Owner | `Select` |
| Part | `itemContent` |
| Selector | `.semantic-item-content` |
| SelectorRoute | `/template/ .semantic-scope-tags /template/ .semantic-scope-tag-panel > .semantic-item /template/ .semantic-item-content` |
| Style Type | `SelectItemContentStyle` |
| ContractType | `TextBlock` |
| Cardinality | `Single` |
| Customization | `Selector` |
| CrossVisualRoot | `false` |
| RuntimeCreated | `false` |
| AtomUI 节点 | `TagBaseTheme.axaml` 中 `TagTextLabel`（`SelectTag : Tag` 复用其模板） |
| 职责 | 选中标签内的文本内容。 |
| 相关 API | 无（随 tag 展示） |
| 相关 Token | TagToken（TagLineHeight） |
| 稳定性 | stable since 6.2.0 |

#### `itemRemove`

| 字段 | 值 |
| --- | --- |
| Owner | `Select` |
| Part | `itemRemove` |
| Selector | `.semantic-item-remove` |
| SelectorRoute | `/template/ .semantic-scope-tags /template/ .semantic-scope-tag-panel > .semantic-item /template/ .semantic-item-remove` |
| Style Type | `SelectItemRemoveStyle` |
| ContractType | `IconButton` |
| Cardinality | `Single` |
| Customization | `Selector` |
| CrossVisualRoot | `false` |
| RuntimeCreated | `false` |
| AtomUI 节点 | `TagBaseTheme.axaml` 中 `PART_CloseButton`（`IsClosable=false` 时隐藏但模板节点存在） |
| 职责 | 选中标签内的移除按钮。 |
| 相关 API | `IsClosable`（经标签机制） |
| 相关 Token | SharedToken（IconSizeXS） |
| 稳定性 | stable since 6.2.0 |

#### `popup.root`

| 字段 | 值 |
| --- | --- |
| Owner | `Select` |
| Part | `popup.root` |
| Selector | `.semantic-popup-root` |
| SelectorRoute | `/template/ .semantic-popup-root` |
| Style Type | `SelectPopupRootStyle` |
| ContractType | `Border` |
| Cardinality | `Single` |
| Customization | `Selector` |
| CrossVisualRoot | `true` |
| RuntimeCreated | `false` |
| AtomUI 节点 | `SelectTheme.axaml` 中 `PopupFrame`（`PART_Popup` 直接子节点） |
| 职责 | 候选弹层根 `Border`，可定制弹层边框、背景与宽度。 |
| 相关 API | `MaxPopupHeight`、`EffectivePopupWidth`、`PopupContentPadding` |
| 相关 Token | PopupTokenResource（PopupCornerRadius）、SharedToken（ColorBgElevated） |
| 稳定性 | stable since 6.2.0 |

#### `popup.list`

| 字段 | 值 |
| --- | --- |
| Owner | `Select` |
| Part | `popup.list` |
| Selector | `.semantic-popup-list` |
| SelectorRoute | `/template/ .semantic-popup-root > .semantic-popup-list` |
| Style Type | `SelectPopupListStyle` |
| ContractType | `Control` |
| Cardinality | `Single` |
| Customization | `Selector` |
| CrossVisualRoot | `true` |
| RuntimeCreated | `true` |
| AtomUI 节点 | internal `SelectCandidateList`（`EnsurePopupContent` 创建并注入 marker），公共契约承诺 `Control` |
| 职责 | 弹层内候选列表容器，承载过滤后的候选项。 |
| 相关 API | `OptionsSource`、`Filter`、`IsGroupEnabled` |
| 相关 Token | SelectToken（OptionPadding、OptionSelectedBg） |
| 稳定性 | stable since 6.2.0 |

#### `popup.listItem`

| 字段 | 值 |
| --- | --- |
| Owner | `Select` |
| Part | `popup.listItem` |
| Selector | `.semantic-popup-list-item` |
| SelectorRoute | `/template/ .semantic-popup-root > .semantic-popup-list > .semantic-popup-list-item` |
| Style Type | `SelectPopupListItemStyle` |
| ContractType | `TemplatedControl` |
| Cardinality | `Multiple` |
| Customization | `Selector` |
| CrossVisualRoot | `true` |
| RuntimeCreated | `true` |
| AtomUI 节点 | internal `SelectCandidateListItem`（`CreateContainerForItemOverride` 注入 marker），公共祖先承诺 `TemplatedControl` |
| 职责 | 候选列表中的单个选项条目，运行时容器创建，虚拟化回收复用时 marker 保持。 |
| 相关 API | `OptionTemplate`、`IsHideSelectedOptions` |
| 相关 Token | SelectToken（OptionPadding、HeaderHeight、OptionSelectedBg） |
| 稳定性 | stable since 6.2.0 |

`ContractType` 给出 `x:SetterTargetType` 的类型下界。生成器据此排除不兼容的样式键。实现节点为 internal 类型时，
公共契约承诺到最低 public 基类（`input`→`TextBox`、`item`→`Tag`、`popup.list`→`Control`、
`popup.listItem`→`TemplatedControl`）。

## 2. 职责与存在条件

- `prefix` / `suffix` 的路由借用共享 `AddOnDecoratedBoxTheme` 的 `.semantic-scope-prefix` /
  `.semantic-scope-suffix` 锚点，marker 本体在宿主模板内，不声明 `CrossNestedOwners`。
- `clear` 的锚点 `.semantic-scope-handle` 位于宿主模板 SelectHandle 节点；`>>` 首步进覆盖锚点节点位于
  owner 模板属性值子树（无 `TemplatedParent` 传播）的场景，生成器沿锚点类型链在 `SelectHandleTheme`
  校验 marker 数量与类型。
- `item` / `popup.list` / `popup.listItem` 为 `RuntimeCreated=true`：多选标签由 `SelectResultOptionsBox`
  运行时创建，候选列表由 `EnsurePopupContent` 运行时创建，候选条目由 `SelectCandidateList` 容器创建路径
  注入，生成器豁免宿主模板 marker 校验，由控件行为测试兜底。
- `itemContent` / `itemRemove` 的路由经中间跳步 `.semantic-item` 承转：该跳步是同控件已声明的
  RuntimeCreated 部件 `item`（ContractType=`Tag`），生成器以 sibling 部件的 ContractType 继续解析主题链
  至 `TagTheme` 完成静态校验；运行时按 `/template/` 命中标签实例的模板节点。
- 标签路由逐级前进，不使用 `>>`：标签框（`.semantic-scope-tags`）在 owner 模板内，标签面板
  （`.semantic-scope-tag-panel`，`SelectWrapPanel` 与响应式模式的 `SelectMaxTagAwarePanel` 两处）在标签框模板内，
  标签是面板的逻辑子节点。`>>` 会让 owner 子树中每个节点为每个逻辑祖先保留 class activator，并命中嵌套在
  owner 内容中的同类控件的标签；逐级路由只在这条链上的节点保留 activator，也不进入嵌套 owner。
- `popup.root` 是 `PART_Popup` 的静态直接子节点，承载弹层内容根视觉；`popup.list` 由代码在
  `EnsurePopupContent` 中装入该根节点，其 `TemplatedParent` 显式设为 Select，保证跨视觉根路由可达。

## 3. 数量语义

`root`、`prefix`、`content`、`placeholder`、`input`、`suffix`、`clear`、`itemContent`、`itemRemove`、
`popup.root`、`popup.list` 均为静态模板节点或每弹层唯一容器，`Single`；状态变化（`Mode`、
`IsSearchEnabled`、`IsClearButtonEnabled`、选择非空、disabled、`IsClosable`）只切换可见性或有效视觉值，不增删
marker。`item` / `popup.listItem` 为 `Multiple`：`item` 随选中项集合在标签区创建与销毁；`popup.listItem`
条目数量随选项与过滤结果变化，虚拟化回收复用容器时 marker 保持不变。

## 4. Selector 用法

生成的 Semantic Style 类型命名为 `Select<PartPathPascalCase>Style`，如 `SelectPopupRootStyle`、
`SelectPopupListItemStyle`、`SelectClearStyle`（命名空间 `AtomUI.Theme.Styling`，AXAML 命名空间
`https://atomui.net`）。`root` 不生成 Style 类型，owner 级 Setter 写在外层普通 Style 上。

推荐写法（owner 嵌套 Style + 语义 class，与 Gallery
`ShowCases/DataEntry/Select` 的「自定义语义结构的样式」示例一致，对齐上游 object / function styles 示例）：

```xml
<StackPanel.Styles>
    <Style Selector="atom|Select.semantic-styles-demo">
        <atom:SelectPrefixStyle x:SetterTargetType="ContentPresenter">
            <Style Selector="^ atom|Icon">
                <Setter Property="StrokeBrush" Value="#1890FF" />
            </Style>
        </atom:SelectPrefixStyle>
        <atom:SelectSuffixStyle x:SetterTargetType="StackPanel">
            <Setter Property="TextElement.Foreground" Value="#1890FF" />
        </atom:SelectSuffixStyle>
    </Style>
    <Style Selector="atom|Select.semantic-styles-filled-demo">
        <atom:SelectPrefixStyle x:SetterTargetType="ContentPresenter">
            <Style Selector="^ atom|Icon">
                <Setter Property="StrokeBrush" Value="#722ED1" />
            </Style>
        </atom:SelectPrefixStyle>
        <atom:SelectSuffixStyle x:SetterTargetType="StackPanel">
            <Setter Property="TextElement.Foreground" Value="#722ED1" />
        </atom:SelectSuffixStyle>
        <atom:SelectPopupRootStyle x:SetterTargetType="Border">
            <Setter Property="BorderBrush" Value="#722ED1" />
            <Setter Property="BorderThickness" Value="1" />
        </atom:SelectPopupRootStyle>
    </Style>
</StackPanel.Styles>
<atom:Select Classes="semantic-styles-demo"
             InnerLeftContent="{antdicons:AntDesignIconProvider Kind=MehOutlined}" ... />
<atom:Select Classes="semantic-styles-demo semantic-styles-filled-demo"
             StyleVariant="Filled"
             InnerLeftContent="{antdicons:AntDesignIconProvider Kind=MehOutlined}" ... />
```

`prefix` 为文本内容时，`SelectPrefixStyle` 上的 `TextElement.Foreground` 可着色前缀文本；`prefix` 为
`Icon` 时，AtomUI 图标由 `StrokeBrush` / `FillBrush` 驱动而非 `Foreground`，因此图标前缀在
`SelectPrefixStyle` 内嵌套 `<Style Selector="^ atom|Icon">` 设置 `StrokeBrush` 着色（上游 `prefix.color`
依赖 `currentColor`，AtomUI 图标尚未桥接 `TextElement.Foreground` 到 `StrokeBrush`）。`suffix` 的生成
Style 命中 `SelectHandle` 内的 `IconPresenter`，其 `IconBrush` 已桥接 `TextElement.Foreground`，故
`SelectSuffixStyle.TextElement.Foreground` 可同时着色下拉箭头与后缀内容。

`clear` / `prefix` / `suffix` 的生成 Style 由 `Nesting()` 经 scope 锚点跨越模板边界命中目标。不得使用
以下写法：

- `.semantic-root`、`PART_*`、Name selector、internal 类型或视觉祖先顺序作为应用主题契约。
- 把 `Border.semantic-popup-root` 等 `ContractType` 写入 Part 身份 selector。
- 直接复制 `/template/ .semantic-scope-*` route；scope class 只用于生成 Style 的 owner-relative 路由。
- 穿过 `OptionTemplate`、`LeftAddOnTemplate` 等用户模板继续匹配内部 Visual。

## 5. 定制边界

以下区域不属于 Select Semantic Part：

- **多选标签的内部实现节点**：`item` / `itemContent` / `itemRemove` 只承诺标签容器与模板内内容 /
  移除节点；标签的更多内部结构（图标、边框 frame 等）由共享 Tag 机制拥有，不经 Select 发布。
- **展开图标 / loading 图标 / 勾选框**：由 `SuffixIcon`、`SuffixLoadingIcon` 属性与 `Mode` 行为 API
  承担（上游同样以 prop 而非 semantic key 发布）。
- **空状态**：候选列表的 empty indicator 由 `SelectCandidateList` 的 empty 展示 API 承担，不发布 Part。
- **弹层 Popup 宿主与定位**：候选 Popup 的定位、钉住打开、动画由共享 Popup 契约承担，`popup.root` 只覆盖
  弹层内容根 Border 的视觉。
- `PART_*` 名称、internal 类型、`.semantic-scope-*` 路由标记与模板层级。

默认主题不消费 `.semantic-*` selector；静态 marker 只提供应用样式命中点，不改变默认属性优先级或增加状态
订阅。Semantic Style 服从 Avalonia 原生属性优先级。

## 6. 兼容性与验证

删除或重命名 Part、修改 selector class / route、收窄 `ContractType`（含把公共基类承诺收窄为具体实现
类型）、改变 cardinality，或让任一内置模板变体缺少 marker，均属于公共主题契约变更。

验证至少覆盖：

- owner descriptor 只包含 §1 的 13 个 Part，字段值与本文一致。
- `SelectTheme.axaml` 携带 `prefix` / `content` / `placeholder` / `input` / `suffix` / `popup.root`
  的静态 marker 与 `clear` / `item` / 弹层路由所需的 scope 锚点；`SelectHandleTheme.axaml` 携带
  `clear` marker；`TagBaseTheme.axaml` 携带 `itemContent` / `itemRemove` marker。
- `item` / `popup.list` / `popup.listItem` 的 marker 在运行时容器创建路径注入
  （`SelectResultOptionsBox` 标签创建、`Select.EnsurePopupContent` 候选列表创建、`SelectCandidateList`
  容器创建）。
- 生成的 `Select*Style` 可编译并命中目标节点。
- 钉住弹层在打开前抑制 light-dismiss 遮罩；重开与模板重应用后弹层部件 marker 保持。
- 状态变化（单选/多选、过滤、`IsClearButtonEnabled`、disabled）不改变 marker 身份与数量语义。
- 默认主题不消费 `.semantic-*`，未声明用户 Semantic Style 时不增加 selector activator。
- Gallery Semantic Parts Tab 延迟创建 Preview，弹层钉住常开并以多选预选呈现标签，13 个 Part 均可解析
  高亮。
- descriptor、生成 Style 与 NativeAOT 路径使用编译期生成数据，不依赖运行时反射或 VisualTree 扫描。
