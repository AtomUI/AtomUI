# TopNav Semantic Part 契约

本文档定义 `TopNav` 对应用公开的 Semantic Part、Selector、类型约束、数量语义和定制边界，是该契约的唯一完整来源。整体设计见 [TopNav 桌面版架构设计](overview.md)，descriptor 与模板节点的映射见 [TopNav 桌面版实现原理](implementation.md)，系统级规则见 [AtomUI Semantic Part 系统设计](../../../../architecture/systems/theming/semantic-parts.md)。

Part 名称沿用上游 Menu horizontal 形态的键路径，层级含义与 [SideNav Semantic Part 契约](../side-nav/semantic-part.md) 相同：`item*` 是第一层（行内项，含根分组贡献的项），`subMenu.*` 是弹层中的内容，`popup.root` 是弹层框体。行内没有分组标题和分组列表——根分组在行内展平——因此不声明顶层 `itemTitle` 与 `list`。

`TopNav` 是唯一 public owner。`TopNavItem` 等容器与弹层项是 internal 类型，`ContractType` 取最近的 public 基类：行内项为 `TemplatedControl`，弹层项为 `MenuItem`。

准备行内项时添加 `.semantic-item`；`NavFlyoutPresenter` 给弹层容器设置子菜单层级，使它们只带 `.semantic-sub-menu-item` / `.semantic-sub-menu-group`，一级 Part 不会进入弹层。弹层项的标题 `NavFlyoutItemHeader` 带 `.semantic-scope-header` 路由跳点。所有非 root Part 的 route 以 `>>` 开头并声明 `CrossNestedOwners=true`；弹层内容在运行时创建的弹层视觉根中，逻辑父链经项的 `FlyoutHost` 回到 `TopNav`，因此 `subMenu.*` 与 `popup.root` 声明 `CrossVisualRoot=true`。

## 1. Semantic Parts

### 1.1 `TopNav`

#### `root`

| 字段 | 值 |
| --- | --- |
| Owner | `TopNav` |
| Part | `root` |
| Selector | 不适用（隐式 Part，无 marker） |
| SelectorRoute | 不适用 |
| ContractType | `TopNav` |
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
| Owner | `TopNav` |
| Part | `item` |
| Selector | `.semantic-item` |
| SelectorRoute | `>> .semantic-item` |
| ContractType | `TemplatedControl` |
| Cardinality | `Multiple` |
| Customization | `Selector` |
| CrossVisualRoot | `false` |
| RuntimeCreated | `true` |
| AtomUI 节点 | 行内项容器 `TopNavItem`（含根分组贡献的项） |
| 职责 | 第一层导航项的整体容器 |
| 相关 API | `Items`、`SelectedItem` |
| 相关 Token | `TopNavToken` |
| 生成 Style | `TopNavItemStyle` |
| 稳定性 | stable since 6.3.4 |

#### `itemIcon`

| 字段 | 值 |
| --- | --- |
| Owner | `TopNav` |
| Part | `itemIcon` |
| Selector | `.semantic-item-icon` |
| SelectorRoute | `>> .semantic-item /template/ .semantic-item-icon` |
| ContractType | `IconPresenter` |
| Cardinality | `Multiple` |
| Customization | `Selector` |
| CrossVisualRoot | `false` |
| RuntimeCreated | `true` |
| AtomUI 节点 | `TopNavItem` 模板中的 `IconPresenter#ItemIconPresenter` |
| 职责 | 第一层项图标 |
| 相关 API | `INavNode.Icon` |
| 相关 Token | `ItemIconSize`、`IconMargin` |
| 生成 Style | `TopNavItemIconStyle` |
| 稳定性 | stable since 6.3.4 |

#### `itemContent`

| 字段 | 值 |
| --- | --- |
| Owner | `TopNav` |
| Part | `itemContent` |
| Selector | `.semantic-item-content` |
| SelectorRoute | `>> .semantic-item /template/ .semantic-item-content` |
| ContractType | `ContentPresenter` |
| Cardinality | `Multiple` |
| Customization | `Selector` |
| CrossVisualRoot | `false` |
| RuntimeCreated | `true` |
| AtomUI 节点 | `TopNavItem` 模板中的 `ContentPresenter#ItemTextPresenter` |
| 职责 | 第一层项标题文字或自定义标题内容 |
| 相关 API | `INavNode.Header`、`INavNode.HeaderTemplate`、导航控件的 `ItemTemplate` |
| 相关 Token | `ItemColor` 系列、`HorizontalLineHeight` |
| 生成 Style | `TopNavItemContentStyle` |
| 稳定性 | stable since 6.3.4 |

#### `subMenu.item`

| 字段 | 值 |
| --- | --- |
| Owner | `TopNav` |
| Part | `subMenu.item` |
| Selector | `.semantic-sub-menu-item` |
| SelectorRoute | `>> .semantic-sub-menu-item` |
| ContractType | `MenuItem` |
| Cardinality | `Multiple` |
| Customization | `Selector` |
| CrossVisualRoot | `true` |
| RuntimeCreated | `true` |
| AtomUI 节点 | 弹层中任意深度的 `NavFlyoutItem`（含分组内的项） |
| 职责 | 弹层导航项的整体容器 |
| 相关 API | `INavNode.Entries`、`SelectedItem` |
| 相关 Token | `NavFlyoutPresenterToken` |
| 生成 Style | `TopNavSubMenuItemStyle` |
| 稳定性 | stable since 6.3.4 |

#### `subMenu.itemIcon`

| 字段 | 值 |
| --- | --- |
| Owner | `TopNav` |
| Part | `subMenu.itemIcon` |
| Selector | `.semantic-sub-menu-item-icon` |
| SelectorRoute | `>> .semantic-sub-menu-item /template/ .semantic-scope-header /template/ .semantic-sub-menu-item-icon` |
| ContractType | `IconPresenter` |
| Cardinality | `Multiple` |
| Customization | `Selector` |
| CrossVisualRoot | `true` |
| RuntimeCreated | `true` |
| AtomUI 节点 | `NavFlyoutItemHeader` 中的 `IconPresenter#ItemIconPresenter` |
| 职责 | 弹层项图标 |
| 相关 API | `INavNode.Icon` |
| 相关 Token | `ItemIconSize` |
| 生成 Style | `TopNavSubMenuItemIconStyle` |
| 稳定性 | stable since 6.3.4 |

#### `subMenu.itemContent`

| 字段 | 值 |
| --- | --- |
| Owner | `TopNav` |
| Part | `subMenu.itemContent` |
| Selector | `.semantic-sub-menu-item-content` |
| SelectorRoute | `>> .semantic-sub-menu-item /template/ .semantic-scope-header /template/ .semantic-sub-menu-item-content` |
| ContractType | `ContentPresenter` |
| Cardinality | `Multiple` |
| Customization | `Selector` |
| CrossVisualRoot | `true` |
| RuntimeCreated | `true` |
| AtomUI 节点 | `NavFlyoutItemHeader` 中的 `ContentPresenter#ItemTextPresenter` |
| 职责 | 弹层项标题文字或自定义标题内容 |
| 相关 API | `INavNode.Header`、`INavNode.HeaderTemplate`、导航控件的 `ItemTemplate` |
| 相关 Token | `ItemColor` 系列 |
| 生成 Style | `TopNavSubMenuItemContentStyle` |
| 稳定性 | stable since 6.3.4 |

#### `subMenu.itemTitle`

| 字段 | 值 |
| --- | --- |
| Owner | `TopNav` |
| Part | `subMenu.itemTitle` |
| Selector | `.semantic-sub-menu-item-title` |
| SelectorRoute | `>> .semantic-sub-menu-group /template/ .semantic-sub-menu-item-title` |
| ContractType | `ContentPresenter` |
| Cardinality | `Multiple` |
| Customization | `Selector` |
| CrossVisualRoot | `true` |
| RuntimeCreated | `true` |
| AtomUI 节点 | 弹层 `NavFlyoutItemGroup` 的 `ContentPresenter#GroupTitlePresenter` |
| 职责 | 弹层中的分组标题 |
| 相关 API | `NavGroup.Header` |
| 相关 Token | `GroupTitleColor` 系列 |
| 生成 Style | `TopNavSubMenuItemTitleStyle` |
| 稳定性 | stable since 6.3.4 |

#### `subMenu.list`

| 字段 | 值 |
| --- | --- |
| Owner | `TopNav` |
| Part | `subMenu.list` |
| Selector | `.semantic-sub-menu-list` |
| SelectorRoute | `>> .semantic-sub-menu-group /template/ .semantic-sub-menu-list` |
| ContractType | `ItemsPresenter` |
| Cardinality | `Multiple` |
| Customization | `Selector` |
| CrossVisualRoot | `true` |
| RuntimeCreated | `true` |
| AtomUI 节点 | 弹层 `NavFlyoutItemGroup` 的 `ItemsPresenter#PART_ItemsPresenter` |
| 职责 | 弹层中的分组列表 |
| 相关 API | `NavGroup.Entries` |
| 相关 Token | 无专属 Token |
| 生成 Style | `TopNavSubMenuListStyle` |
| 稳定性 | stable since 6.3.4 |

#### `popup.root`

| 字段 | 值 |
| --- | --- |
| Owner | `TopNav` |
| Part | `popup.root` |
| Selector | `.semantic-popup-root` |
| SelectorRoute | `>> .semantic-popup-root` |
| ContractType | `Control` |
| Cardinality | `Multiple` |
| Customization | `Selector` |
| CrossVisualRoot | `true` |
| RuntimeCreated | `true` |
| AtomUI 节点 | 弹层第一层的 `ArrowDecoratedBox` 与级联子菜单的 `Border#PopupFrame` |
| 职责 | 导航弹层框体 |
| 相关 API | `IsPopupPinnedOpen` |
| 相关 Token | `MenuPopupBg`、`MenuPopupShadows`、`MenuPopupContentPadding` |
| 生成 Style | `TopNavPopupRootStyle` |
| 稳定性 | stable since 6.3.4 |


## 2. Part 说明

- `item`：行内顶层项的整个容器（含 `FlyoutHost`、命中区、图标、文字与活动指示条）。根分组贡献的项同样带 `.semantic-item`；根分组容器与分隔线容器不带 marker。
- `itemIcon` / `itemContent`：行内项模板中的图标与文字节点。图标节点常驻，节点没有 `Icon` 时不显示。
- `subMenu.item`：弹层中任意深度的 `NavFlyoutItem`，包括分组内的项。
- `subMenu.itemIcon` / `subMenu.itemContent`：弹层项标题中的图标与文字节点。
- `subMenu.itemTitle` / `subMenu.list`：弹层中分组的标题与列表。
- `popup.root`：第一层弹层的 `ArrowDecoratedBox` 与每个级联子菜单的 `Border#PopupFrame`；契约类型为二者共同的 `Control`。

不属于任何 Part 的节点：`PART_HorizontalLine`、`PART_ActiveIndicator`、`PART_FlyoutHost`、`Panel#PART_Header`、根分组容器、分隔线、弹层滚动宿主。

## 3. Selector 用法

```xml
<Style Selector="atom|TopNav.custom-top-nav">
    <atom:TopNavItemStyle x:SetterTargetType="TemplatedControl">
        <Setter Property="Background" Value="{atom:SharedTokenResource ColorInfoBg}" />
    </atom:TopNavItemStyle>
    <atom:TopNavItemIconStyle x:SetterTargetType="atom:IconPresenter">
        <Setter Property="IconBrush" Value="{atom:SharedTokenResource ColorInfoText}" />
    </atom:TopNavItemIconStyle>
    <atom:TopNavSubMenuItemStyle x:SetterTargetType="atom:MenuItem">
        <Setter Property="FontWeight" Value="Bold" />
    </atom:TopNavSubMenuItemStyle>
    <atom:TopNavPopupRootStyle x:SetterTargetType="Control">
        <Setter Property="Margin" Value="4" />
    </atom:TopNavPopupRootStyle>
</Style>
```

`popup.root` 的两种框体类型不同（第一层是 `ContentControl` 派生的 `ArrowDecoratedBox`，级联子菜单是 `Border`），`ContractType` 因此是 `Control`，Setter 应只使用两者都支持的属性。直接写 selector 时使用 descriptor 的完整 route。默认主题不消费 `.semantic-*`。

## 4. 状态与数量语义

| Part | 数量 |
| --- | --- |
| `item`、`itemIcon`、`itemContent` | 每个行内顶层项一个。 |
| `subMenu.item` 及其图标、文字 | 弹层打开时每个弹层项一个；弹层从未打开时为 0。 |
| `subMenu.itemTitle`、`subMenu.list` | 弹层打开时每个弹层分组一个。 |
| `popup.root` | 每个打开的弹层与级联子菜单一个。 |

`:selected`、`:selected-path`、`:open`、`:keyboard-active`、`:nav-selected` 等状态不改变 Part 的数量和 marker。

## 5. 定制边界

- 改变 `item` 的外边距或高度会影响行高与活动指示条的位置；项所在行至少为 `MenuHorizontalHeight` 高，更高的 `item` 会撑高这一行。
- `popup.root` 的定制作用于第一层与所有级联子菜单。
- 应用放进 `TopNav` 逻辑子树的普通菜单会被 `>>` route 命中，需要自己的作用域。
- 替换相关 ControlTheme 的实现方负责保留 marker 与 route 跳点。

## 6. 兼容性与验证

- Part 名称、Selector、route、`ContractType` 和 cardinality 与生成 descriptor 一致；顶层 `itemTitle` / `list` 不存在。
- 一级 marker 只出现在行内项上；`item*` Style 不得命中弹层项、弹层分组或 `MenuFlyout` 等普通菜单的项。
- 验证：descriptor 与本文一致；钉住打开的弹层下各 Part 可达且数量正确；一级 Style 对弹层内容的否定断言；Gallery Menu ShowCase 的 TopNav Semantic Parts 预览。
