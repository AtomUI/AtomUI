# GroupBox Token 设计

参见[架构设计](overview.md)、[实现原理](implementation.md)、[语义部件](semantic-part.md)及[变更记录](changelog.md)。

## 1. 定位

`GroupBoxToken` 定义标题行、图标和正文的留白及标题字重。取值遵循[控件 Token 规范](../../../../engineering/development/control-token-guidelines.md)。
颜色、边框、圆角、字号和图标尺寸从控件作用域的全局 Token 读取。

## 2. Token 分类

| Token | 类型 | 作用 |
| --- | --- | --- |
| `HeaderContainerMargin` | `Thickness` | 标题块外侧留白，隐藏标题行时不占位。 |
| `HeaderContentPadding` | `Thickness` | 标题块内部留白，计入缺口。 |
| `HeaderIconMargin` | `Thickness` | 图标与文字并列时的间距。 |
| `HeaderFontWeight` | `FontWeight` | 标题字重的主题默认值。 |
| `ContentPadding` | `Thickness` | 分组的默认 `Padding`，通过模板传给内容呈现器的 `Padding`。 |

## 3. 控件专项模型中的 Token 使用

各语言的 `GroupBoxTokenRule` 使用 `UniformlyMargin` 作为标题两侧外边距，顶部取 `UniformlyMarginXS`，底部为零。
下表以 DIP 表示内边距，四个值依次为左、上、右、下。两个值依次为水平和垂直。

| 设计语言 | 标题内边距 | 图文间距 | 字重 | 内容内边距 |
| --- | --- | --- | --- | --- |
| Ant Design、Shadcn | `UniformlyPaddingXXS`，0 | `UniformlyMarginXXS` | Normal | `PaddingXS` |
| PrimeNG Aura | 10，6 | 8 | SemiBold | 16，0，16，16 |
| PrimeNG Lara | 12，8 | 8 | Bold | 16，10，16，16 |
| PrimeNG Nora | 10，6 | 8 | Bold | 16，10，16，16 |

`ColorText` 分别提供图标和标题默认色。`IconSizeLG` 决定图标边长。`FontSize` 决定默认标题字号。
`ColorBorder`、`ColorBgContainer`、`BorderThickness` 和 `BorderRadius` 决定外框。PrimeNG 覆盖前两项，
使用预设的内容边框和浮层底色。标题缺口以最终布局为准，允许局部样式改变留白。

## 4. 控件家族影响

作用域为 `AtomUI.Desktop.Controls.GroupBox`。同一模板使用 `GroupBoxTokenResource` 读取组件值及其全局覆盖。
用户内容保留自己的控件作用域。

## 5. 兼容性要求

保留五个 Token 的类型、用途和资源键。标题位置、可见性和缺口几何由实例决定。
标题下的边框通过几何排除，任何主题都无需提供遮挡色。

## 6. 验证策略

切换各内置语言、明暗和密度时核对标题容器、图标、正文与实际资源值。验证局部覆盖、
清除后的回落、兄弟分组隔离、仅图标时的间距和透明底色下的缺口。
