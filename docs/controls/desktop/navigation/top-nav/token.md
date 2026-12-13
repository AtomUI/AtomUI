# TopNav Token 设计

本文档定义 `AtomUI.Desktop.Controls.TopNavToken` 的专属语义、分类、使用范围和兼容边界。控件 Token 的通用规则见 [AtomUI 控件 Token 设计规范](../../../../engineering/development/control-token-guidelines.md)。整体架构见 [TopNav 桌面版架构设计](overview.md)，实现原理见 [TopNav 桌面版实现原理](implementation.md)，变化记录见 [TopNav Changelog](changelog.md)。

## 1. 定位

`TopNavToken`（scope `TopNav`，源码 `src/AtomUI.Desktop.Controls/TopNav/TopNavToken.cs`）描述导航行的表面与高度、顶层项的几何与颜色、活动指示条，分 Light 与 Dark。三套设计语言通过各自的 `TopNav/TopNavTokenRule.cs` 填充（`src/DesignLanguages/{AntDesign,Shadcn,PrimeNG}/AtomUI.Desktop.Controls.Themes.*/TopNav/`）。

读取它的主题：`TopNavTheme.axaml`、`TopNavItemTheme.axaml`、`TopNavDividerItemTheme.axaml`。项的弹层使用 `NavFlyoutPresenterToken`，正式说明见 [SideNav Token 设计第 7 节](../side-nav/token.md#7-navflyoutpresentertoken)；`TopNav` 专用的 `TopLevelItemPopupMarginToAnchor`（顶层项与下方弹层的间距）也在其中。

Token 不承载选择、`:open`、键盘 active 等实例状态。

## 2. Token 分类

### 2.1 行

| Token | 语义 |
| --- | --- |
| `MenuHorizontalHeight` | 项所在行的最小高度；导航的 `Padding`、边框与底部分隔线在此之外叠加。 |
| `ItemBg` / `DarkMenuBg` | 行背景（Light / Dark）。 |

### 2.2 项文字

| Token | 语义 |
| --- | --- |
| `ItemColor` / `DarkItemColor` | 可用项静止文字。 |
| `ItemHoverColor` / `DarkItemHoverColor` | 未选中且不在选中路径的项的悬浮文字。 |
| `HorizontalItemSelectedColor` / `DarkItemSelectedColor` | 选中项或选中路径顶层项的文字。 |
| `ItemDisabledColor` / `DarkItemDisabledColor` | 禁用项文字。PrimeNG 深色导航使用浅色选中背景时，先将禁用文字色与导航底色混合为不透明色，避免文字融入选中背景。Shadcn 深色主题将半透明文字叠加在实际背景上。弹层遵循相同规则。 |
| `DangerItemColor` / `DarkDangerItemColor` | 危险项静止文字。 |
| `DangerItemHoverColor` / `DarkDangerItemHoverColor` | 未选中危险项的悬浮文字。 |

### 2.3 项背景与活动指示条

| Token | 语义 |
| --- | --- |
| `HorizontalItemHoverBg` | Light 样式下悬浮或弹层打开的项背景。 |
| `HorizontalItemSelectedBg` / `DarkItemSelectedBg` | 选中项或选中路径顶层项的背景。 |
| `HorizontalActiveBarColor` | Light 样式下悬浮、弹层打开、选中或位于选中路径时的指示条颜色。 |
| `ActiveBarScaleX` | 指示条宽度占项宽的比例（0–1），以中心缩放。 |
| `ActiveBarHeight` | 指示条高度；0 隐藏。 |

### 2.4 几何

| Token | 语义 |
| --- | --- |
| `HorizontalItemMargin` | 项框外边距，决定行内项的间距。 |
| `HorizontalItemBorderRadius` | 项圆角。 |
| `HorizontalLineHeight` | 标题行高，使文字在行内居中。 |
| `IconMargin` / `ItemIconSize` | 项图标的边距与尺寸。 |

## 3. 控件专项模型中的 Token 使用

- 选中与选中路径使用同一组 Token：顶层项无论自身被选中还是子孙被选中，都显示 `HorizontalItemSelected*`（Dark 为 `DarkItemSelected*`）。
- Light 样式下，Ant Design 和 Shadcn 默认显示活动指示条。PrimeNG 使用活动背景，默认将 `ActiveBarHeight` 设为 0。控件自身设置 `IsDarkStyle=true` 时隐藏指示条，使用深色选中背景。
- 底部分隔线与竖向分隔线使用全局 `ColorBorderSecondary` / `ColorSplit` 与 `LineWidth`，没有专属 Token；Dark 样式隐藏底部分隔线。
- 行内项没有按住与键盘 active 专属 Token。

## 4. 控件家族影响

- `SideNav` 使用独立的 `SideNavToken`；两个控件的同名 Token 互不影响。
- 弹层与 `SideNav` 折叠弹层共用 `NavFlyoutPresenterToken`。

## 5. 兼容性要求

- Token 名称、类型和语义是公共主题契约；删除或改名是破坏性变更。
- 不把选择、弹层打开或键盘状态写成 Token。
- 三套设计语言的外观保持与各自规格一致；修改 TokenRule 需逐套检查 Light / Dark 与指示条。

## 6. 验证策略

| 层次 | 验证内容 |
| --- | --- |
| Token 类型 | `TopNavToken` 属性与本文一致；生成器无 `ATOMUIGEN` 诊断。 |
| TokenRule | 三套设计语言填充全部 Token。 |
| 主题 | Light / Dark 的悬浮、打开、选中、选中路径、danger、disabled 与指示条。 |
| 文档 | Token 增删同步本文与 [TopNav Changelog](changelog.md)。 |
