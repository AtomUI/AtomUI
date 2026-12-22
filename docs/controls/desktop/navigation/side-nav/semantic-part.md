# SideNav Semantic Part 契约

本文档定义 `SideNav` 对应用公开的 Semantic Part、Selector、类型约束、数量语义和定制边界，是该契约的唯一完整来源。整体设计见 [SideNav 桌面版架构设计](overview.md)，descriptor 与真实模板节点的映射见 [SideNav 桌面版实现原理](implementation.md)，系统级规则见 [AtomUI Semantic Part 系统设计](../../../../architecture/systems/theming/semantic-parts.md)。

Part 名称沿用上游 Menu inline 形态的键路径：一级 `item`、`itemIcon`、`itemContent`、`itemTitle`、`list`，嵌套层级 `subMenu.item`、`subMenu.itemIcon`、`subMenu.itemContent`、`subMenu.itemTitle`、`subMenu.list`，以及 `popup.root`。键的层级含义：

- `item*` 是**第一层**条目：直接放在导航中的项，也包括顶层分组内的项；`itemTitle` / `list` 是**顶层分组**的标题与列表。
- `subMenu.*` 是**第一层以下**的条目：展开节点在原地显示的嵌套项与嵌套分组，以及折叠时导航弹层中的项与分组。
- `popup.root` 是折叠时导航弹层的框体，包括级联子菜单的框体。展开状态下没有弹层，实例数为 0。

`SideNav` 是唯一 public owner。项容器、分组容器、分隔线容器、项标题与弹层项都是 internal 类型，不能持有 descriptor，也不能作为 `ContractType`；容器级 Part 的 `ContractType` 取最近的 public 基类。

层级靠互斥 marker 区分：准备容器时，第一层项容器得到 `.semantic-item`、顶层分组得到 `.semantic-scope-group`，第一层以下得到 `.semantic-sub-menu-item` / `.semantic-sub-menu-group`；`NavFlyoutPresenter` 把弹层中的容器设为子菜单层级，使它们只带 `.semantic-sub-menu-*` marker。`.semantic-scope-group`、`.semantic-sub-menu-group` 与项标题上的 `.semantic-scope-header` 是路由跳点，不是 Part。

所有非 root Part 的 route 以 `>>` 开头：锚点是运行时生成的容器，`/template/` 无法到达，因此按生成器 route 语法声明 `CrossNestedOwners=true`。`subMenu.*` 与 `popup.root` 的目标在折叠时位于运行时创建的弹层视觉根中，因此声明 `CrossVisualRoot=true`；弹层的逻辑父链经项的 `FlyoutHost` 回到 `SideNav`，owner-scoped 的 `>>` route 可以到达。

## 1. Semantic Parts

### 1.1 `SideNav`

#### `root`

| 字段 | 值 |
| --- | --- |
| Owner | `SideNav` |
| Part | `root` |
| Selector | 不适用（隐式 Part，无 marker） |
| SelectorRoute | 不适用 |
| ContractType | `SideNav` |
| Cardinality | `Single` |
| Customization | `Root` |
| CrossVisualRoot | `false` |
| RuntimeCreated | `false` |
| AtomUI 节点 | 控件自身 |
| 职责 | 导航根表面 |
| 相关 API | owner 属性、owner-scoped Style、ControlTheme |
| 相关 Token | `ItemBg`、`DarkMenuBg` |
| 稳定性 | stable |

#### `item`

| 字段 | 值 |
| --- | --- |
| Owner | `SideNav` |
| Part | `item` |
| Selector | `.semantic-item` |
| SelectorRoute | `>> .semantic-item` |
| ContractType | `HeaderedItemsControl` |
| Cardinality | `Multiple` |
| Customization | `Selector` |
| CrossVisualRoot | `false` |
| RuntimeCreated | `true` |
| AtomUI 节点 | 第一层项容器 `SideNavItem`（含顶层分组内的项） |
| 职责 | 第一层导航项的整体容器 |
| 相关 API | `Items`、`SelectedItem`、`IsCollapsed` |
| 相关 Token | `SideNavToken` |
| 生成 Style | `SideNavItemStyle` |
| 稳定性 | stable since 6.3.4 |

#### `itemIcon`

| 字段 | 值 |
| --- | --- |
| Owner | `SideNav` |
| Part | `itemIcon` |
| Selector | `.semantic-item-icon` |
| SelectorRoute | `>> .semantic-item /template/ .semantic-scope-header /template/ .semantic-item-icon` |
| ContractType | `IconPresenter` |
| Cardinality | `Multiple` |
| Customization | `Selector` |
| CrossVisualRoot | `false` |
| RuntimeCreated | `true` |
| AtomUI 节点 | 第一层项标题中的 `IconPresenter#ItemIconPresenter` |
| 职责 | 第一层项图标 |
| 相关 API | `INavNode.Icon` |
| 相关 Token | `ItemIconSize`、`CollapsedIconSize` |
| 生成 Style | `SideNavItemIconStyle` |
| 稳定性 | stable since 6.3.4 |

#### `itemContent`

| 字段 | 值 |
| --- | --- |
| Owner | `SideNav` |
| Part | `itemContent` |
| Selector | `.semantic-item-content` |
| SelectorRoute | `>> .semantic-item /template/ .semantic-scope-header /template/ .semantic-item-content` |
| ContractType | `ContentPresenter` |
| Cardinality | `Multiple` |
| Customization | `Selector` |
| CrossVisualRoot | `false` |
| RuntimeCreated | `true` |
| AtomUI 节点 | 第一层项标题中的 `ContentPresenter#ItemTextPresenter` |
| 职责 | 第一层项标题文字或自定义标题内容 |
| 相关 API | `INavNode.Header`、`INavNode.HeaderTemplate`、导航控件的 `ItemTemplate` |
| 相关 Token | `ItemColor` 系列 |
| 生成 Style | `SideNavItemContentStyle` |
| 稳定性 | stable since 6.3.4 |

#### `itemTitle`

| 字段 | 值 |
| --- | --- |
| Owner | `SideNav` |
| Part | `itemTitle` |
| Selector | `.semantic-item-title` |
| SelectorRoute | `>> .semantic-scope-group /template/ .semantic-item-title` |
| ContractType | `ContentPresenter` |
| Cardinality | `Multiple` |
| Customization | `Selector` |
| CrossVisualRoot | `false` |
| RuntimeCreated | `true` |
| AtomUI 节点 | 顶层 `SideNavGroupItem` 的 `ContentPresenter#PART_HeaderPresenter` |
| 职责 | 顶层分组标题 |
| 相关 API | `NavGroup.Header`、`NavGroup.HeaderTemplate` |
| 相关 Token | `GroupTitleColor`、`GroupTitleFontSize`、`GroupTitleLineHeight` |
| 生成 Style | `SideNavItemTitleStyle` |
| 稳定性 | stable since 6.3.4 |

#### `list`

| 字段 | 值 |
| --- | --- |
| Owner | `SideNav` |
| Part | `list` |
| Selector | `.semantic-list` |
| SelectorRoute | `>> .semantic-scope-group /template/ .semantic-list` |
| ContractType | `ItemsPresenter` |
| Cardinality | `Multiple` |
| Customization | `Selector` |
| CrossVisualRoot | `false` |
| RuntimeCreated | `true` |
| AtomUI 节点 | 顶层 `SideNavGroupItem` 的 `ItemsPresenter#PART_ItemsPresenter` |
| 职责 | 顶层分组的条目列表 |
| 相关 API | `NavGroup.Entries` |
| 相关 Token | `VerticalItemsPanelSpacing` |
| 生成 Style | `SideNavListStyle` |
| 稳定性 | stable since 6.3.4 |

#### `subMenu.item`

| 字段 | 值 |
| --- | --- |
| Owner | `SideNav` |
| Part | `subMenu.item` |
| Selector | `.semantic-sub-menu-item` |
| SelectorRoute | `>> .semantic-sub-menu-item` |
| ContractType | `ItemsControl` |
| Cardinality | `Multiple` |
| Customization | `Selector` |
| CrossVisualRoot | `true` |
| RuntimeCreated | `true` |
| AtomUI 节点 | 第一层以下的 `SideNavItem`（展开时原地显示）与折叠弹层中的 `NavFlyoutItem` |
| 职责 | 嵌套导航项的整体容器 |
| 相关 API | `INavNode.Entries`、`SelectedItem` |
| 相关 Token | `SideNavToken` / `NavFlyoutPresenterToken` |
| 生成 Style | `SideNavSubMenuItemStyle` |
| 稳定性 | stable since 6.3.4 |

#### `subMenu.itemIcon`

| 字段 | 值 |
| --- | --- |
| Owner | `SideNav` |
| Part | `subMenu.itemIcon` |
| Selector | `.semantic-sub-menu-item-icon` |
| SelectorRoute | `>> .semantic-sub-menu-item /template/ .semantic-scope-header /template/ .semantic-sub-menu-item-icon` |
| ContractType | `IconPresenter` |
| Cardinality | `Multiple` |
| Customization | `Selector` |
| CrossVisualRoot | `true` |
| RuntimeCreated | `true` |
| AtomUI 节点 | 嵌套项标题或弹层项标题 `NavFlyoutItemHeader` 中的 `IconPresenter#ItemIconPresenter` |
| 职责 | 嵌套项图标 |
| 相关 API | `INavNode.Icon` |
| 相关 Token | `ItemIconSize` |
| 生成 Style | `SideNavSubMenuItemIconStyle` |
| 稳定性 | stable since 6.3.4 |

#### `subMenu.itemContent`

| 字段 | 值 |
| --- | --- |
| Owner | `SideNav` |
| Part | `subMenu.itemContent` |
| Selector | `.semantic-sub-menu-item-content` |
| SelectorRoute | `>> .semantic-sub-menu-item /template/ .semantic-scope-header /template/ .semantic-sub-menu-item-content` |
| ContractType | `ContentPresenter` |
| Cardinality | `Multiple` |
| Customization | `Selector` |
| CrossVisualRoot | `true` |
| RuntimeCreated | `true` |
| AtomUI 节点 | 嵌套项标题或弹层项标题中的 `ContentPresenter#ItemTextPresenter` |
| 职责 | 嵌套项标题文字或自定义标题内容 |
| 相关 API | `INavNode.Header`、`INavNode.HeaderTemplate`、导航控件的 `ItemTemplate` |
| 相关 Token | `ItemColor` 系列 |
| 生成 Style | `SideNavSubMenuItemContentStyle` |
| 稳定性 | stable since 6.3.4 |

#### `subMenu.itemTitle`

| 字段 | 值 |
| --- | --- |
| Owner | `SideNav` |
| Part | `subMenu.itemTitle` |
| Selector | `.semantic-sub-menu-item-title` |
| SelectorRoute | `>> .semantic-sub-menu-group /template/ .semantic-sub-menu-item-title` |
| ContractType | `ContentPresenter` |
| Cardinality | `Multiple` |
| Customization | `Selector` |
| CrossVisualRoot | `true` |
| RuntimeCreated | `true` |
| AtomUI 节点 | 嵌套 `SideNavGroupItem` 的 `PART_HeaderPresenter` 与弹层 `NavFlyoutItemGroup` 的 `GroupTitlePresenter` |
| 职责 | 节点子条目中的分组标题 |
| 相关 API | `NavGroup.Header` |
| 相关 Token | `GroupTitleColor` 系列 |
| 生成 Style | `SideNavSubMenuItemTitleStyle` |
| 稳定性 | stable since 6.3.4 |

#### `subMenu.list`

| 字段 | 值 |
| --- | --- |
| Owner | `SideNav` |
| Part | `subMenu.list` |
| Selector | `.semantic-sub-menu-list` |
| SelectorRoute | `>> .semantic-sub-menu-group /template/ .semantic-sub-menu-list` |
| ContractType | `ItemsPresenter` |
| Cardinality | `Multiple` |
| Customization | `Selector` |
| CrossVisualRoot | `true` |
| RuntimeCreated | `true` |
| AtomUI 节点 | 嵌套 `SideNavGroupItem` 与弹层 `NavFlyoutItemGroup` 的 `PART_ItemsPresenter` |
| 职责 | 节点子条目中的分组列表 |
| 相关 API | `NavGroup.Entries` |
| 相关 Token | `VerticalItemsPanelSpacing` |
| 生成 Style | `SideNavSubMenuListStyle` |
| 稳定性 | stable since 6.3.4 |

#### `popup.root`

| 字段 | 值 |
| --- | --- |
| Owner | `SideNav` |
| Part | `popup.root` |
| Selector | `.semantic-popup-root` |
| SelectorRoute | `>> .semantic-popup-root` |
| ContractType | `Control` |
| Cardinality | `Multiple` |
| Customization | `Selector` |
| CrossVisualRoot | `true` |
| RuntimeCreated | `true` |
| AtomUI 节点 | 弹层第一层的 `ArrowDecoratedBox` 与级联子菜单的 `Border#PopupFrame` |
| 职责 | 折叠时导航弹层的框体 |
| 相关 API | `IsCollapsed`、`PopupMinWidth`、`IsPopupPinnedOpen` |
| 相关 Token | `MenuPopupBg`、`MenuPopupShadows`、`MenuPopupContentPadding`、`MenuPopupMinWidth` |
| 生成 Style | `SideNavPopupRootStyle` |
| 稳定性 | stable since 6.3.4 |


## 2. Part 说明

- `item`：第一层项的整个容器，包括标题与展开时下方的子项区域。存在于每个第一层项，展开与折叠时都存在；折叠时它是图标栏项。适合定制 `Margin`、`Foreground` 等不改变容器测量契约的属性。项标题、`PART_ChildItemsViewport`、`PART_FlyoutHost` 是内部节点，不属于本 Part；嵌套项与弹层项不带 `.semantic-item`。
- `itemIcon`：第一层项标题中的图标节点。节点常驻，节点没有 `Icon` 时只是不显示，marker 不增删。折叠时图标按 `CollapsedIconSize` 居中，尺寸 Setter 会与该 Token 竞争。无图标时折叠标题显示的首字符由内部 `CollapsedTitlePresenter` 呈现，不属于本 Part。
- `itemContent`：第一层项标题中的文字或自定义标题内容。折叠时该节点被主题隐藏。
- `itemTitle` / `list`：顶层分组的标题与条目列表。折叠时顶层分组标题被主题隐藏，列表继续显示图标栏项。
- `subMenu.item`：第一层以下的项容器。展开时是原地显示的 `SideNavItem`（`HeaderedItemsControl`），折叠时是弹层中的 `NavFlyoutItem`（`MenuItem`），因此 `ContractType` 是二者共同的 public 基类 `ItemsControl`。折叠期间原地的嵌套项被隐藏，它们的 marker 保持；可见实例来自弹层。
- `subMenu.itemIcon` / `subMenu.itemContent`：嵌套项标题与弹层项标题中的图标和文字节点。两种标题都带 `.semantic-scope-header`，所以同一 route 同时命中。折叠期间原地嵌套项让出节点图标，弹层项显示它。
- `subMenu.itemTitle` / `subMenu.list`：节点子条目中的分组标题与列表，原地或在弹层中。
- `popup.root`：弹层第一层的 `ArrowDecoratedBox` 与每个级联子菜单的 `Border#PopupFrame`，二者共同的契约类型是 `Control`。弹层在首次打开时由代码创建，每个打开的弹层一个实例。

不属于任何 Part 的节点：根 `Header` / `Footer` 内容、`PART_ChildItemsViewport`、`PART_ChildItemsFrame`、展开箭头、折叠首字符、分隔线容器、弹层的滚动宿主。

## 3. Selector 用法

用户入口是生成的强类型 Semantic Style，在 `atom|SideNav` owner-scoped 普通 Style 中嵌套声明，并显式给出 `x:SetterTargetType`：

```xml
<Style Selector="atom|SideNav.custom-nav">
    <atom:SideNavItemStyle x:SetterTargetType="HeaderedItemsControl">
        <Setter Property="Margin" Value="0,2" />
    </atom:SideNavItemStyle>
    <atom:SideNavItemTitleStyle x:SetterTargetType="ContentPresenter">
        <Setter Property="TextElement.FontWeight" Value="SemiBold" />
    </atom:SideNavItemTitleStyle>
    <atom:SideNavSubMenuItemStyle x:SetterTargetType="ItemsControl">
        <Setter Property="Foreground" Value="{atom:SharedTokenResource ColorWarningText}" />
    </atom:SideNavSubMenuItemStyle>
    <atom:SideNavPopupRootStyle x:SetterTargetType="Control">
        <Setter Property="Margin" Value="4" />
    </atom:SideNavPopupRootStyle>
</Style>
```

需要直接写 selector 时使用 descriptor 的完整 route，例如 `atom|SideNav >> .semantic-sub-menu-item /template/ .semantic-scope-header /template/ .semantic-sub-menu-item-icon`，不使用省略 route 的普通后代 selector。默认主题不消费 `.semantic-*`。

## 4. 状态与数量语义

| Part | 展开 | 折叠 |
| --- | --- | --- |
| `item`、`itemIcon` | 每个第一层项一个。 | 同左（图标栏项）。 |
| `itemContent` | 每个第一层项一个。 | 节点存在但被隐藏。 |
| `itemTitle`、`list` | 每个顶层分组一个。 | 标题存在但被隐藏；列表显示。 |
| `subMenu.item` 及其图标、文字 | 每个已生成的嵌套项一个；收起分支的子项在首次展开前没有容器。 | 原地嵌套项隐藏；弹层打开时每个弹层项一个。 |
| `subMenu.itemTitle`、`subMenu.list` | 每个已生成的嵌套分组一个。 | 弹层打开时每个弹层分组一个。 |
| `popup.root` | 0。 | 每个打开的弹层与级联子菜单一个。 |

状态（selected、selected path、expanded、keyboard active、disabled、danger）通过伪类与属性表达，不改变 Part 的数量和 marker。

## 5. 定制边界

- Part 只描述稳定的视觉职责，不替代 StyledProperty、伪类、事件或 Token；颜色与尺寸优先通过 Token 或控件属性定制。
- 改变 `item` / `subMenu.item` 的高度、外边距或内边距会影响缩进、子项背景块和图标栏居中；调整后需要在展开、折叠与弹层三种呈现下检查测量。
- `popup.root` 的定制会作用于弹层第一层与所有级联子菜单。统一设置宽度下限时使用 `SideNav.PopupMinWidth`。若 `SideNavPopupRootStyle` 直接设置了框体的 `MinWidth`，该 Setter 优先于主题中读取 `PopupMinWidth` 的绑定。
- 应用把 `MenuFlyout` 等普通菜单放进 `SideNav` 的逻辑子树（例如自定义 `Header` 模板中）时，`item` 等 `>>` route 会命中其中带 `.semantic-item` 的菜单项；这类内容需要自己的作用域。
- 替换 `SideNav` 相关 ControlTheme 的实现方负责保留 marker 与 route 跳点；不保留时对应 Part 失效。

## 6. 兼容性与验证

- Part 名称、Selector、route、`ContractType` 和 cardinality 与生成 descriptor 一致；删除、改名、类型收窄或 route 变化都是破坏性变更。
- 一级 marker 不得出现在嵌套项或弹层项上；`item*` Style 不得命中嵌套项、弹层项或弹层分组。
- 容器准备、回收与模板重套不得重复添加或丢失 marker；容器转移层级时先移除另一层级的 marker。
- 验证：descriptor 与本文一致；展开、折叠、钉住打开的弹层三种呈现下各 Part 可达且数量正确；一级 Style 对嵌套项与弹层项的否定断言；Gallery Menu ShowCase 的 Semantic Parts 页（展开 SideNav、钉住弹层的折叠 SideNav）。
