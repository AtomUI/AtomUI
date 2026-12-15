# Breadcrumb Token 设计

## 1. 定位

`BreadcrumbToken` 在桌面控件包中声明八项路径专属设计值。每种设计语言的桌面取值包为它们赋值。共享规则见[控件 Token 设计规范](../../../../engineering/development/control-token-guidelines.md)。

## 2. Token 分类

| 用途 | Token | 生效范围 |
| --- | --- | --- |
| 常态与末项 | `ItemColor`、`LastItemColor` | 前者用于普通项文字，后者用于无导航目标的末项文字 |
| 链接 | `LinkColor`、`LinkHoverColor`、`LinkHoverBgColor` | 常态链接文字、悬停时的文字和图标、悬停背景 |
| 条目布局 | `BreadcrumbItemContentPadding` | 图文和纯文字模板共用的条目内边距 |
| 分隔符 | `SeparatorColor`、`SeparatorMargin` | 相邻条目之间的呈现器前景与外边距 |

## 3. 控件专项模型中的 Token 使用

Ant Design 的普通文字和链接默认以 `ColorTextDescription` 为起点，按 `ColorBgContainer` 将对比度调整到至少 4.5∶1。显式配置的颜色优先。分隔符保持原来的描述色。Shadcn 使用各自风格的描述色与间距。

静止图标读取 Breadcrumb 作用域的 `ColorIcon`。Ant Design 保留调整前的图标色，PrimeNG 与 Shadcn 沿用条目色。显式设置的 `ItemColor` 同时影响普通项与默认图标。

PrimeNG 的 Aura、Lara、Nora 使用各自的分隔色，普通项与末项使用次级文字色，悬停背景透明，条目内边距为零，分隔符两侧各留 8 DIP。图标尺寸、图文间距与圆角取自 `BreadcrumbItem` 作用域的 `IconSizeSM`、`SpacingXXS`、`BorderRadius`。

## 4. 控件家族影响

`BreadcrumbTheme` 消费默认前景与动效开关，`BreadcrumbItemTheme` 应用条目状态。面板在所属 Breadcrumb 上解析分隔符资源，所有分隔符共享观察结果。分隔符内容与模板来自前一项，独立于颜色和外边距。

## 5. 兼容性要求

语言切换应保留业务显式值与[语义样式](semantic-part.md)。链接着色作用于内容呈现器，普通条目的前景覆盖不会替换链接状态色。修改 Token 需同步三个取值包及[变更记录](changelog.md)。

## 6. 验证策略

逐款核对明暗、密度、悬停进入与离开、普通末项和可导航末项，检查有效资源、模板实际画刷和间距。验证局部覆盖、清除和主题往返切换。布局与资源释放见[实现原理](implementation.md)，公共契约见[控件概述](overview.md)。
