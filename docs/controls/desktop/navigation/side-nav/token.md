# SideNav Token 设计

本文档定义 `AtomUI.Desktop.Controls.SideNavToken` 的专属语义、分类、使用范围和兼容边界，并维护 `SideNav` 与 `TopNav` 共用的导航弹层 Token `NavFlyoutPresenterToken`（第 7 节）。控件 Token 的通用分层、命名、计算、Theme Variables 边界和预设色规则见 [AtomUI 控件 Token 设计规范](../../../../engineering/development/control-token-guidelines.md)。整体架构见 [SideNav 桌面版架构设计](overview.md)，实现原理见 [SideNav 桌面版实现原理](implementation.md)，变化记录见 [SideNav Changelog](changelog.md)。

## 1. 定位

`SideNavToken`（scope `SideNav`，源码 `src/AtomUI.Desktop.Controls/SideNav/SideNavToken.cs`）把全局颜色、尺寸、间距、圆角、字体和动效转换为侧边导航可消费的语义值。三套设计语言分别通过 `SideNavTokenRule` 填充：

- `src/DesignLanguages/AntDesign/AtomUI.Desktop.Controls.Themes.AntDesign/SideNav/SideNavTokenRule.cs`
- `src/DesignLanguages/Shadcn/AtomUI.Desktop.Controls.Themes.Shadcn/SideNav/SideNavTokenRule.cs`
- `src/DesignLanguages/PrimeNG/AtomUI.Desktop.Controls.Themes.PrimeNG/SideNav/SideNavTokenRule.cs`

读取 `SideNavToken` 的主题：`SideNavTheme.axaml`、`SideNavItemTheme.axaml`、`SideNavItemHeaderTheme.axaml`、`SideNavGroupItemTheme.axaml`、`SideNavDividerItemTheme.axaml`。折叠弹层不读取 `SideNavToken`，使用 `NavFlyoutPresenterToken`。

Token 不承载 `SelectedItem`、展开、`IsCollapsed`、键盘 active、按住或层级等实例状态；这些状态由控件、容器和主题 selector 处理。

## 2. Token 分类

### 2.1 表面与背景块

| Token | 语义 |
| --- | --- |
| `ItemBg` / `DarkMenuBg` | 导航表面背景（Light / Dark），在透明的项标题与分组标题之后。 |
| `SubMenuItemBg` / `DarkSubMenuItemBg` | 展开节点子项区域的背景块；`IsItemBackgroundEnabled=false` 时不使用。 |
| `DarkItemBg` | Dark 样式下项标题的静止背景。 |

### 2.2 项文字与状态

| Token | 语义 |
| --- | --- |
| `ItemColor` / `DarkItemColor` | 可用项标题的静止文字。 |
| `ItemHoverColor` / `DarkItemHoverColor` | 指针悬浮文字。 |
| `ItemSelectedColor` / `DarkItemSelectedColor` | 选中项文字。 |
| `ItemSelectedPathColor` / `DarkItemSelectedPathColor` | 选中节点祖先的文字。 |
| `ItemDisabledColor` / `DarkItemDisabledColor` | 禁用项文字。PrimeNG 深色导航使用浅色选中背景时，先将禁用文字色与导航底色混合为不透明色，避免文字融入选中背景。Shadcn 深色主题将半透明文字叠加在实际背景上。弹层遵循相同规则。 |

### 2.3 项背景与交互

| Token | 语义 |
| --- | --- |
| `ItemHoverBg` / `DarkItemHoverBg` | 指针悬浮背景；Dark 样式下也用于键盘 active。 |
| `ItemActiveBg` | Light 样式下未选中项作为键盘 active 项时的背景。 |
| `ItemSelectedBg` / `DarkItemSelectedBg` | 选中项背景。 |
| `ItemPressedBg` / `DarkItemPressedBg` | 未选中项被指针按住时的背景；三套设计语言都派生为对应的 selected 背景。 |

### 2.4 危险项

| Token | 语义 |
| --- | --- |
| `DangerItemColor` / `DarkDangerItemColor` | 危险项静止文字。 |
| `DangerItemHoverColor` / `DarkDangerItemHoverColor` | 未选中危险项的悬浮文字。 |
| `DangerItemSelectedColor` / `DarkDangerItemSelectedColor` | 选中危险项文字。 |
| `DangerItemSelectedBg` / `DarkDangerItemSelectedBg` | 选中危险项背景。 |
| `DangerItemActiveBg` / `DarkDangerItemActiveBg` | 未选中危险项被按住时的背景。 |

### 2.5 尺寸、间距与圆角

| Token | 语义 |
| --- | --- |
| `ItemHeight` | 项标题高度。 |
| `ItemBorderRadius` | 项标题圆角。 |
| `ItemContentMargin` / `ItemContentPadding` | 项标题与分组标题行的外边距与内边距。 |
| `ItemMargin` | 标题中图标与文字周围的边距。 |
| `InlineItemIndentUnit` | 每一层嵌套增加的水平缩进。 |
| `VerticalItemsPanelSpacing` | 相邻项的默认间距（`ItemSpacing` 未设置时）。 |
| `VerticalChildItemsMargin` | 展开节点子项面板的外边距。 |
| `VerticalMenuContentPadding` | 导航条目区的内边距。 |

### 2.6 图标与箭头

| Token | 语义 |
| --- | --- |
| `ItemIconSize` | 标题图标尺寸。 |
| `MenuArrowSize` | 带子条目项的箭头尺寸。 |

### 2.7 分组

| Token | 语义 |
| --- | --- |
| `GroupTitleColor` / `DarkGroupTitleColor` | 分组标题文字。 |
| `GroupTitleFontSize` / `GroupTitleLineHeight` | 分组标题字号与行高。 |

### 2.8 折叠图标栏

| Token | 语义 |
| --- | --- |
| `CollapsedIconSize` | 折叠时顶层项图标的宽高。 |
| `InlineCollapsedWidth` | 折叠图标栏的宽度，对应 antd 的 `collapsedWidth`。SideNav 主题折叠时把绘制的导航收窄到它；拥有侧栏窗格的外壳也可读取它作为窗格折叠宽度。 |

## 3. 控件专项模型中的 Token 使用

### 3.1 表面、标题与背景块分离

导航表面（`ItemBg` / `DarkMenuBg`）、项标题背景（hover / selected / pressed / active）和子项背景块（`SubMenuItemBg`）是三个独立职责：标题默认透明，由状态决定背景；子项背景块由 `IsItemBackgroundEnabled` 控制，关闭时只移除背景块，不影响标题状态。分隔线使用全局 `ColorSplit` 与 `LineWidth`，没有专属 Token。

### 3.2 选择、按住与键盘 active

已提交选择使用 `ItemSelected*`，祖先路径只改变文字（`ItemSelectedPathColor`）。按住使用 `ItemPressedBg`，文字保持按下前颜色；键盘 active 使用 `ItemActiveBg`（Dark 为 `DarkItemHoverBg`）。两者都低于真实 selected。危险项在普通映射之后、Dark 映射之前应用，禁用优先。

### 3.3 折叠

`CollapsedIconSize` 由折叠时的标题主题读取。`InlineCollapsedWidth` 由 SideNav 主题的 `SideNavCollapseFrame` 读取，作为折叠时的绘制宽度；宽度动效不是 Token，来自设计语言的 `SideNavCollapse` / `SideNavExpand` 动效槽位；Gallery 外壳另外读取它作为侧栏窗格的折叠宽度（见 [SideNav 桌面版架构设计第 5.2 节](overview.md#52-宽度与宿主)）。

## 4. 控件家族影响

- `TopNav` 使用独立的 `TopNavToken`（[TopNav Token 设计](../top-nav/token.md)），两者不共享 Token 类；同名 Token 的值由各自 TokenRule 决定。
- 折叠弹层与 `TopNav` 弹层共用 `NavFlyoutPresenterToken`（第 7 节）。弹层项的文字、背景与几何只由它决定：覆盖 `SideNavToken` 的项颜色（如 `ItemSelectedBg`）不改变折叠弹层，需要同时覆盖 `NavFlyoutPresenterToken` 的同名 Token。
- Gallery 外壳读取 `InlineCollapsedWidth` 作为侧栏折叠宽度。

## 5. 兼容性要求

- Token 名称、类型和语义是公共主题契约；删除或改名是破坏性变更。
- 三套设计语言的展开外观保持与各自设计规格一致；修改 TokenRule 需要逐套检查 Light / Dark。
- SideNav 主题用 `InlineCollapsedWidth` 收窄绘制的导航，但不设置控件自身的 `Width`。
- 不把实例状态、展开或折叠状态写成 Token。

## 6. 验证策略

| 层次 | 验证内容 |
| --- | --- |
| Token 类型 | `SideNavToken` 属性、`[ReservedToken]` 原因与本文一致；生成器无 `ATOMUIGEN` 诊断。 |
| TokenRule | 三套设计语言都填充全部 Token，`ItemPressedBg` 派生关系保持。 |
| 主题 | Light / Dark、danger、disabled、selected path、`IsItemBackgroundEnabled` 与折叠图标在三套设计语言中的视觉。 |
| 文档 | Token 增删同步本文与 [SideNav Changelog](changelog.md)。 |

## 7. NavFlyoutPresenterToken

`NavFlyoutPresenterToken`（scope `NavFlyoutPresenter`，源码 `src/AtomUI.Desktop.Controls/Nav/Flyout/NavFlyoutPresenterToken.cs`）是导航弹层的 Token，由 `SideNav` 折叠弹层与 `TopNav` 弹层共用。它的 owner 是 public 的 `NavFlyoutPresenter`：生成器要求控件 Token 与同名 public 控件配对。三套设计语言通过 `Nav/NavFlyoutPresenterTokenRule.cs` 填充。导航主题读取弹层最小宽度，顶层项主题读取 `FlyoutHost` 的阴影与锚点间距，弹层与菜单项主题读取其余外观和布局值。

| 分类 | Token | 语义 |
| --- | --- | --- |
| 弹层框体 | `MenuPopupBg` / `DarkMenuPopupBg` | 弹层背景。 |
| | `MenuPopupShadows` | 弹层阴影。 |
| | `MenuPopupContentPadding` | 弹层内边距。 |
| | `MenuPopupMinWidth` | 弹层默认最小宽度。AntDesign 和 Shadcn 为 160 DIP，PrimeNG 为 200 DIP。`SideNav.PopupMinWidth` 可对单个侧栏覆盖此值。 |
| | `MenuPopupMaxWidth` / `MenuPopupMaxHeight` | 弹层最大宽度和高度，超出最大高度时滚动。 |
| | `TopLevelItemPopupMarginToAnchor` | `TopNav` 顶层项与其下方弹层的间距。 |
| 项几何 | `ItemHeight`、`ItemContentMargin`、`ItemContentPadding`、`ItemMargin`、`ItemIconSize`、`MenuArrowSize` | 弹层项的高度、边距、图标与箭头。 |
| | `SubMenuItemBorderRadius` | 弹层项圆角。 |
| 项文字 | `ItemColor`、`ItemHoverColor`、`ItemSelectedColor`、`ItemSelectedPathColor`、`ItemDisabledColor` 及对应 `Dark*` | 静止、悬浮、选中、选中路径与禁用文字。 |
| 项背景 | `ItemHoverBg`、`ItemSelectedBg`、`ItemPressedBg`、`DarkItemBg`、`DarkItemHoverBg`、`DarkItemSelectedBg`、`DarkItemPressedBg` | 悬浮（Dark 也用于键盘高亮）、选中、按住与 Dark 静止背景。 |
| 危险项 | `DangerItemColor`、`DangerItemHoverColor`、`DangerItemSelectedColor`、`DangerItemSelectedBg`、`DangerItemActiveBg` 及对应 `DarkDanger*` | 危险项文字与背景。 |
| 分组 | `GroupTitleColor` / `DarkGroupTitleColor`、`GroupTitleFontSize`、`GroupTitleLineHeight` | 弹层中的分组标题。 |

使用规则：

- 选中节点使用 `:nav-selected` 与 `ItemSelected*`，祖先使用 `:selected-path` 与 `ItemSelectedPathColor`；`:selected` 是菜单的高亮状态，不使用选中 Token。
- 弹层分隔线使用全局 `ColorSplit`，没有专属 Token。
- 弹层没有键盘 active 专属 Token；键盘高亮沿用普通 `MenuItem` 主题绘制的状态。
- 兼容性与验证要求同第 5、6 节；修改时同时检查 `SideNav` 折叠弹层与 `TopNav` 弹层。
