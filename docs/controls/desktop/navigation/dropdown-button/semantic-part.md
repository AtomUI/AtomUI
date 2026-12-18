# DropdownButton Semantic Part 契约

本文档定义 DropdownButton 控件公开的 Semantic Part、Selector、类型约束、数量语义和定制边界。控件整体设计见
[DropdownButton 桌面版架构设计](overview.md)，真实模板、marker 映射与状态流见
[DropdownButton 桌面版实现原理](implementation.md)，系统级规则见
[AtomUI Semantic Part 系统设计](../../../../architecture/systems/theming/semantic-parts.md)。

## 1. Semantic Parts

DropdownButton 是唯一 Semantic owner，公开 5 个 Semantic Part，语义对齐上游 Dropdown 的 Semantic DOM
（`root` / `itemTitle` / `item` / `itemContent` / `itemIcon`）。上游 Dropdown 语义部件全部位于弹层侧——
`root` 是弹层根、`itemTitle` 是菜单分组标题、`item` / `itemIcon` / `itemContent` 是菜单项及菜单项内部槽位，
触发节点不是 Dropdown 的语义部件。AtomUI 保留 `root` 作为 owner 自身的隐式 Part（由生成器统一注册），因此
上游的弹层根 `root` 映射为 `popup.root`；`itemTitle` 对应上游的分组标题（`ant-menu-item-group-title`），
由 `MenuItemGroup` 的标题 ContentPresenter 承载。声明位于
`DropdownButton.SemanticParts.cs` partial 文件；`root` 为隐式 Part，不在该文件中显式声明。

五个部件都声明 `CrossVisualRoot=true` 和 `RuntimeCreated=true`。实际目标随菜单创建，标记来自三个位置。

- `MenuFlyoutPresenter` 应用模板时为弹层根 `ArrowDecoratedBox` 添加 `popup.root` 标记。
- 菜单容器准备路径为顶层、分组与子菜单中的菜单项添加 `item` 标记。
- `MenuItemTheme` 在 `ItemIconPresenter` 和 `ItemTextPresenter` 上声明图标及内容标记。
  `MenuItemGroupTheme` 在 `GroupTitlePresenter` 上声明标题标记，分组容器带 `semantic-item-title-group` 中间标记类。

#### `root`

| 字段 | 值 |
| --- | --- |
| Owner | `DropdownButton` |
| Part | `root` |
| Selector | DropdownButton 本身 |
| SelectorRoute | 不适用 |
| Style Type | 不适用（root 不生成 Style） |
| ContractType | `DropdownButton` |
| Cardinality | `Single` |
| Customization | `Root` |
| CrossVisualRoot | `false` |
| RuntimeCreated | `false` |
| AtomUI 节点 | DropdownButton owner |
| 职责 | DropdownButton root 是动作内容、菜单数据、弹层与状态的组织边界。 |
| 相关 API | 全部 DropdownButton public API |
| 相关 Token | DropdownButtonToken、SharedToken |
| 稳定性 | stable since 6.2.0 |

#### `popup.root`

| 字段 | 值 |
| --- | --- |
| Owner | `DropdownButton` |
| Part | `popup.root` |
| Selector | `.semantic-popup-root` |
| SelectorRoute | `>> .semantic-popup-root` |
| Style Type | `DropdownButtonPopupRootStyle` |
| ContractType | `ArrowDecoratedBox` |
| Cardinality | `Single` |
| Customization | `Selector` |
| CrossVisualRoot | `true` |
| RuntimeCreated | `true` |
| AtomUI 节点 | `MenuFlyoutPresenter.OnApplyTemplate` 定位到的弹层根视觉面 `ArrowDecoratedBox`（模板应用时注入 marker，其逻辑祖先链经 Popup `PlacementTarget` 回到 DropdownButton） |
| 职责 | 下拉菜单弹层的根视觉面，承载菜单项集合与弹层根视觉（边框 / 背景 / 圆角由 `ArrowDecoratedBox` 渲染，对应上游的 `root`）。 |
| 相关 API | `DropdownFlyout`、`Items`、`ItemTemplate`、`ItemContainerTheme` |
| 相关 Token | MenuToken、SharedToken |
| 稳定性 | stable since 6.2.0 |

#### `itemTitle`

| 字段 | 值 |
| --- | --- |
| Owner | `DropdownButton` |
| Part | `itemTitle` |
| Selector | `.semantic-item-title` |
| SelectorRoute | `>> .semantic-item-title-group /template/ .semantic-item-title` |
| Style Type | `DropdownButtonItemTitleStyle` |
| ContractType | `ContentPresenter` |
| Cardinality | `Multiple` |
| Customization | `Selector` |
| CrossVisualRoot | `true` |
| CrossNestedOwners | `true` |
| RuntimeCreated | `true` |
| AtomUI 节点 | `MenuItemGroup` 模板 `GroupTitlePresenter`（`ContentPresenter`，`MenuItemGroupTheme` 声明 marker；分组容器本身带 `semantic-item-title-group` 中间标记类） |
| 职责 | 菜单分组标题节点（对应上游的 `itemTitle`，即 `ant-menu-item-group-title`）。 |
| 相关 API | `MenuItemGroup.Header`、`MenuItemGroup.HeaderTemplate` |
| 相关 Token | MenuToken、SharedToken |
| 稳定性 | stable since 6.2.0 |

#### `item`

| 字段 | 值 |
| --- | --- |
| Owner | `DropdownButton` |
| Part | `item` |
| Selector | `.semantic-item` |
| SelectorRoute | `>> .semantic-item` |
| Style Type | `DropdownButtonItemStyle` |
| ContractType | `MenuItem` |
| Cardinality | `Multiple` |
| Customization | `Selector` |
| CrossVisualRoot | `true` |
| RuntimeCreated | `true` |
| AtomUI 节点 | `MenuFlyoutPresenter.CreateContainerForItemOverride` / `PrepareContainerForItemOverride` 与 `MenuItem.CreateContainerForItemOverride` / `PrepareContainerForItemOverride` 容器路径生成的 `MenuItem`（顶层与任意嵌套层级的子菜单项，回收复用时 marker 保持不变） |
| 职责 | 弹层中的单个菜单项容器，承载该项的状态、内容、图标与子菜单（对应上游的 `item`）。 |
| 相关 API | `Items`、`MenuItem.Header`、`MenuItem.Icon`、`MenuItem.Items`、`ItemTemplate` |
| 相关 Token | MenuToken、SharedToken |
| 稳定性 | stable since 6.2.0 |

#### `itemIcon`

| 字段 | 值 |
| --- | --- |
| Owner | `DropdownButton` |
| Part | `itemIcon` |
| Selector | `.semantic-item-icon` |
| SelectorRoute | `>> .semantic-item /template/ .semantic-item-icon` |
| Style Type | `DropdownButtonItemIconStyle` |
| ContractType | `IconPresenter` |
| Cardinality | `Single` |
| Customization | `Selector` |
| CrossVisualRoot | `true` |
| CrossNestedOwners | `true` |
| RuntimeCreated | `true` |
| AtomUI 节点 | `MenuItem` 模板 `ItemIconPresenter`（`IconPresenter`，`MenuItemTheme` 声明 marker） |
| 职责 | 菜单项模板内的图标节点（对应上游的 `itemIcon`）。 |
| 相关 API | `MenuItem.Icon` |
| 相关 Token | MenuToken、SharedToken |
| 稳定性 | stable since 6.2.0 |

#### `itemContent`

| 字段 | 值 |
| --- | --- |
| Owner | `DropdownButton` |
| Part | `itemContent` |
| Selector | `.semantic-item-content` |
| SelectorRoute | `>> .semantic-item /template/ .semantic-item-content` |
| Style Type | `DropdownButtonItemContentStyle` |
| ContractType | `ContentPresenter` |
| Cardinality | `Single` |
| Customization | `Selector` |
| CrossVisualRoot | `true` |
| CrossNestedOwners | `true` |
| RuntimeCreated | `true` |
| AtomUI 节点 | `MenuItem` 模板 `ItemTextPresenter`（`ContentPresenter`，`MenuItemTheme` 声明 marker） |
| 职责 | 菜单项模板内的文本内容节点（对应上游的 `itemContent`）。 |
| 相关 API | `MenuItem.Header`、`MenuItem.HeaderTemplate`、`ItemTemplate` |
| 相关 Token | MenuToken、SharedToken |
| 稳定性 | stable since 6.2.0 |

## 2. 职责与存在条件

- `popup.root` / `itemTitle` / `item` / `itemIcon` / `itemContent` 为 `CrossVisualRoot=true` + `RuntimeCreated=true`：弹层由
  `MenuFlyout.CreatePresenter` 在打开时运行时创建，生成器豁免宿主模板 marker 校验，由控件行为测试兜底。`>>`
  首步进沿 Popup `PlacementTarget` 建立的逻辑祖先链从 owner 定位弹层根（沿用 FlyoutHost → FlyoutPresenter
  先例），owner-scoped Style 因此可达，无需另立 public host 契约。
- **子菜单跨视觉根**：嵌套子菜单在父 `MenuItem` 自有的 Popup（独立视觉根）中物化。`item` 的 marker 同时在
  `MenuFlyoutPresenter` 与 `MenuItem` 的 `CreateContainerForItemOverride` / `PrepareContainerForItemOverride`
  两条容器路径注入，任意嵌套层级的子菜单项都携带 `.semantic-item`；这些节点的逻辑祖先链经父 `MenuItem` 回到
  owner，`>> .semantic-item` 路由仍然可达。`popup.root` 只标注顶层弹层的 `ArrowDecoratedBox`（`Single`），
  子菜单层级不重复标注弹层根。
- `itemIcon` / `itemContent` 的路由经中间跳步 `.semantic-item` 承转：该跳步是同控件已声明的 RuntimeCreated
  部件 `item`（ContractType=`MenuItem`）。这两个部件同样标记 `RuntimeCreated=true`，与其余 `popup.*` 一致，
  生成器豁免宿主模板 marker 校验；`CrossNestedOwners=true` 让 owner-scoped Style 沿逻辑祖先链越过嵌套 owner
  边界，运行时按 descendant + `/template/` 命中菜单项实例的 `ItemIconPresenter` / `ItemTextPresenter`。
  模板重套用时，新节点带有相同的声明式标记。
- `itemTitle` 的路由经中间跳步 `.semantic-item-title-group` 承转：分组标题由 `MenuItemGroup` 承载，
  `MenuItemGroup` 容器本身带 `semantic-item-title-group` 中间标记类，标题 `GroupTitlePresenter` 在
  `MenuItemGroupTheme` 中声明 `.semantic-item-title`。`itemTitle` 声明 `CrossNestedOwners=true`，
  使 owner-scoped Style 沿逻辑祖先链越过嵌套 owner（分组可位于子菜单层级）命中分组标题节点。
- **存在条件**：`popup.*` 仅在弹层打开（或 Gallery 语义预览经 `IsPopupPinnedOpen` 钉住常开）时物化；
  `itemIcon` 仅在 `MenuItem.Icon` 非空时可见，`item` / `itemContent` 随菜单项集合创建、销毁与回收，
  `itemTitle` 仅随分组菜单项物化。

## 3. 数量语义

`popup.root`、`itemIcon`、`itemContent` 为 `Single`：每个弹层恰好一个弹层根视觉面，每个 `MenuItem` 模板
恰好一个图标节点 / 内容节点。状态变化（弹层开合、菜单项集合变化、图标有无）只切换物化范围或可见性，不改变
marker 身份。

`item`、`itemTitle` 为 `Multiple`：`item` 随菜单项集合在弹层中创建与销毁，顶层与任意嵌套子菜单层级统一注入
marker，容器回收复用时 marker 保持不变；`itemTitle` 随分组菜单项物化，每个 `MenuItemGroup` 恰好一个标题节点。

## 4. Selector 用法

生成的 Semantic Style 类型命名为 `DropdownButton<PartPathPascalCase>Style`，如 `DropdownButtonPopupRootStyle`、
`DropdownButtonItemTitleStyle`、`DropdownButtonItemStyle`、`DropdownButtonItemContentStyle`、
`DropdownButtonItemIconStyle`（命名空间 `AtomUI.Theme.Styling`，AXAML 命名空间 `https://atomui.net`）。`root`
不生成 Style 类型，owner 级 Setter 写在外层普通 Style 上。

Gallery 在按钮作用域中嵌套生成的专用 Style。设置 `x:SetterTargetType` 时，AtomUI 类型使用 `atom:` 前缀，Avalonia 类型不带前缀。

```xml
<StackPanel Spacing="24">
    <atom:DropdownButton Classes="semantic-object-style-demo"
                         PopupWidth="AtLeastButtonWidth"
                         Content="{product:DropdownButtonShowCaseLangResource SemanticStylesObjectButton}">
        <atom:DropdownButton.DropdownFlyout>
            <atom:MenuFlyout>
                <atom:MenuItemGroup Header="{product:DropdownButtonShowCaseLangResource SemanticPreviewGroupTitle}">
                    <atom:MenuItem Header="{product:DropdownButtonShowCaseLangResource SemanticStylesItemProfile}" />
                    <atom:MenuItem Header="{product:DropdownButtonShowCaseLangResource SemanticStylesItemSettings}"
                                   Icon="{antdicons:AntDesignIconProvider Kind=SettingOutlined}" />
                </atom:MenuItemGroup>
                <atom:MenuSeparator />
                <atom:MenuItem Header="{product:DropdownButtonShowCaseLangResource SemanticStylesItemLogout}"
                               Foreground="{atom:SharedTokenResource ColorError}"
                               Icon="{antdicons:AntDesignIconProvider Kind=LogoutOutlined}" />
            </atom:MenuFlyout>
        </atom:DropdownButton.DropdownFlyout>
        <atom:DropdownButton.Styles>
            <Style Selector="atom|DropdownButton.semantic-object-style-demo">
                <atom:DropdownButtonPopupRootStyle x:SetterTargetType="atom:ArrowDecoratedBox">
                    <Setter Property="BorderBrush" Value="#d9d9d9" />
                    <Setter Property="BorderThickness" Value="1" />
                    <Setter Property="CornerRadius" Value="4" />
                </atom:DropdownButtonPopupRootStyle>
                <atom:DropdownButtonItemTitleStyle x:SetterTargetType="ContentPresenter">
                    <Setter Property="FontWeight" Value="SemiBold" />
                </atom:DropdownButtonItemTitleStyle>
                <atom:DropdownButtonItemStyle x:SetterTargetType="atom:MenuItem">
                    <Setter Property="Foreground" Value="#1677ff" />
                </atom:DropdownButtonItemStyle>
                <atom:DropdownButtonItemIconStyle x:SetterTargetType="atom:IconPresenter">
                    <Setter Property="Opacity" Value="0.6" />
                </atom:DropdownButtonItemIconStyle>
                <atom:DropdownButtonItemContentStyle x:SetterTargetType="ContentPresenter">
                    <Setter Property="FontWeight" Value="Bold" />
                </atom:DropdownButtonItemContentStyle>
            </Style>
        </atom:DropdownButton.Styles>
    </atom:DropdownButton>

    <atom:DropdownButton Classes="semantic-function-style-demo"
                         ButtonType="Primary"
                         TriggerType="Click"
                         PopupWidth="AtLeastButtonWidth"
                         Content="{product:DropdownButtonShowCaseLangResource SemanticStylesFunctionButton}">
        <atom:DropdownButton.DropdownFlyout>
            <atom:MenuFlyout>
                <atom:MenuItem Header="{product:DropdownButtonShowCaseLangResource SemanticStylesItemProfile}" />
                <atom:MenuItem Header="{product:DropdownButtonShowCaseLangResource SemanticStylesItemSettings}"
                               Icon="{antdicons:AntDesignIconProvider Kind=SettingOutlined}" />
                <atom:MenuSeparator />
                <atom:MenuItem Header="{product:DropdownButtonShowCaseLangResource SemanticStylesItemLogout}"
                               Foreground="{atom:SharedTokenResource ColorError}"
                               Icon="{antdicons:AntDesignIconProvider Kind=LogoutOutlined}" />
            </atom:MenuFlyout>
        </atom:DropdownButton.DropdownFlyout>
        <atom:DropdownButton.Styles>
            <Style Selector="atom|DropdownButton.semantic-function-style-demo">
                <atom:DropdownButtonPopupRootStyle x:SetterTargetType="atom:ArrowDecoratedBox">
                    <Setter Property="BorderBrush" Value="#1890ff" />
                    <Setter Property="BorderThickness" Value="1" />
                    <Setter Property="CornerRadius" Value="8" />
                </atom:DropdownButtonPopupRootStyle>
            </Style>
        </atom:DropdownButton.Styles>
    </atom:DropdownButton>
</StackPanel>
```

Gallery 的第一个按钮用五种专用样式分别设置灰色边框和 4 DIP 圆角、分组标题字重、菜单项前景色、
图标透明度和内容字重。第二个按钮只设置弹层根的蓝色边框与 8 DIP 圆角，菜单项沿用自身样式。
两个按钮都使用 `PopupWidth="AtLeastButtonWidth"`。菜单可随按钮变宽，也能按内容继续撑开。

`x:SetterTargetType` 对应各部件的 `ContractType`。标题和内容均为 Avalonia 的 `ContentPresenter`。
弹层根的目标是 `ArrowDecoratedBox`。设置非零边框厚度时，
`ArrowDecoratedBox` 进入 `:bordered` 状态，将可见箭头纳入框体的连续描边。
`itemIcon` 的目标是 `IconPresenter`，着色需设置其 `IconBrush`
（`IconPresenter` 会把 `IconBrush` relay 到内部图标的 `StrokeBrush` / `FillBrush`），而非 `TextElement.Foreground`。

生成 Style 由 `Nesting()` 展开 `>>` 与 `/template/` 步进跨模板边界与视觉根命中目标。不得使用以下写法：

- `.semantic-root`、`PART_*`、Name selector、internal 类型或视觉祖先顺序作为应用主题契约（`root` 没有
  `.semantic-root` class，owner 级 Setter 写在外层普通 Style 上）。
- 把 `Control.semantic-item`、`:is(MenuItem).semantic-item` 等 `ContractType` 写入 Part 身份 selector；Part
  身份只写 `.semantic-*`。
- 手动复制 `>> .semantic-item /template/ .semantic-item-icon` 等完整 route；route 是
  生成 Style 的 owner-relative 内部路由，应用侧始终使用生成的 `DropdownButton*Style`。
- 穿过 `ItemTemplate`、`HeaderTemplate` 等用户模板继续匹配内部 Visual。

## 5. 定制边界

以下区域不属于 DropdownButton Semantic Part：

- **菜单项的内部实现节点**：`item` 只承诺 `MenuItem` 容器本体；`itemIcon` / `itemContent` 只承诺 `MenuItem`
  模板内的 `ItemIconPresenter` / `ItemTextPresenter` 节点。菜单项选中指示、快捷手势、子菜单箭头、分隔符等更深
  的内部结构由 Menu 家族（Menu / MenuItem / MenuFlyoutPresenter）拥有，不经 DropdownButton 重复发布。
- **弹层 Popup 宿主与定位**：弹层的定位、钉住打开、动画与滚动由共享 Popup / Flyout 契约承担，`popup.root` 只
  覆盖弹层根视觉面 `ArrowDecoratedBox`（边框 / 背景 / 圆角）。
- **触发侧布局与尺寸契约**：触发侧（按钮的 `Icon` / `Content` / `OpenIndicator` 箭头）不是 DropdownButton 的
  Semantic Part——对齐上游 antd，其视觉由 DropdownButton 主题与继承 Button 的尺寸契约管理，不公开语义样式入口。
- `PART_*` 名称、internal 类型与模板层级。

默认主题不消费 `.semantic-*` selector；运行时 marker 只提供应用样式命中点，不改变默认属性优先级或增加状态订阅。
Semantic Style 服从 Avalonia 原生属性优先级。

## 6. 兼容性与验证

删除或重命名 Part、修改 selector class / route、收窄 `ContractType`（含把公共基类承诺收窄为具体实现类型）、改变
cardinality，或让任一内置模板变体缺少 marker，均属于公共主题契约变更。

与上游 antd Dropdown `DropdownSemanticType` 的对照差异（有意保持）：

- 上游弹层根 `root` 映射为 AtomUI `popup.root`：AtomUI 的 `root` 是 owner 自身隐式 Part，语义与上游 Dropdown 的
  `root`（弹层根）不同，故以 `popup.root` 命名消歧，对应关系在 §1 明确标注。
- 上游弹层分组声明 `itemTitle` 分组标题槽；AtomUI 用 `MenuItemGroup` 承载分组标题（标题即 `itemTitle` 的
  `GroupTitlePresenter`，对应 antd 的 `ant-menu-item-group-title`），故保留 `itemTitle`。
- 上游没有触发侧语义部件；AtomUI 保持一致，不发布触发器 `icon` / `content` / `indicator` 部件。

验证至少覆盖：

- owner descriptor 只包含 §1 的 5 个 Part，字段值与本文一致（`item` / `itemTitle`=`Multiple`、
  `popup.*`=`CrossVisualRoot` + `RuntimeCreated`，`itemIcon` / `itemContent` / `itemTitle` 另含
  `CrossNestedOwners`）。
- `DropdownButtonTheme.axaml` 的统一触发器模板不发布弹层侧的语义标记。
- `popup.root` marker 在 `MenuFlyoutPresenter.OnApplyTemplate` 注入到弹层根视觉面 `ArrowDecoratedBox`；`item`
  marker 在 `MenuFlyoutPresenter` 与 `MenuItem` 容器路径注入，覆盖顶层与嵌套子菜单；`itemIcon` / `itemContent`
  标记在 `MenuItemTheme` 中声明，`itemTitle` 标记在 `MenuItemGroupTheme` 中声明，模板重套用后保持。
- 生成的 `DropdownButton*Style` 可编译并命中弹层目标节点（含钉住常开时 `popup.*` 的解析）。
- 弹层开合、子菜单物化与容器回收不改变 marker 身份与数量语义；默认主题不消费 `.semantic-*`，未声明用户
  Semantic Style 时不增加 selector activator。
- Gallery Semantic Parts Tab 经 `IsPopupPinnedOpen` 钉住弹层常开，5 个 Part 均可解析高亮；弹层根与
  嵌套子菜单弹层根由 Gallery 页面在 `Loaded` / `Opened` 时递归注册进 `SemanticPartPreview.AdditionalRoots`
  （`SemanticPartHighlightSession` 只自动发现 owner 模板内 Popup，Flyout 代码创建的弹层需显式注册，
  同 InfoFlyout 模式）。
- descriptor、生成 Style 与 NativeAOT 路径使用编译期生成数据，不依赖运行时反射或 VisualTree 扫描。
