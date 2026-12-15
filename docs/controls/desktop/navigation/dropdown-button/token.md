# DropdownButton Token 设计

## 1. 定位

`DropdownButtonToken` 继承 `AbstractButtonGeometryToken`，具有独立的控件身份。
[控件 Token 设计规范](../../../../engineering/development/control-token-guidelines.md) 定义通用分层和作用域。

## 2. Token 分类

| 职责 | 取值与消费位置 |
| --- | --- |
| 按钮几何 | 基础尺寸与三档尺寸使用对应的高度、字号、内边距、圆角和图标尺寸。 |
| 指示器 | `ExtraContentMarginSM`、`ExtraContentMargin`、`ExtraContentMarginLG` 控制尾端图标间距，图标宽高取 `IconSizeSM`。 |
| 菜单定位 | `MarginToAnchor` 控制按钮与菜单间距，单位为 DIP。 |
| 外观与反馈 | 颜色、阴影、禁用反馈和链接下划线使用当前按钮身份的有效值。 |

## 3. 控件专项模型中的 Token 使用

Small 和 Large 分别选用 SM 和 LG 间距，Middle 与 Custom 使用基础间距。用户图标和加载槽共用
`IconWidth`、`IconHeight`，预设尺寸的纯图标加载态使用对应的 `OnlyIconSize` 系列。
自定义主图标尺寸不改变尾端指示器。隐藏指示器时其间距一起退出布局。

三套语言规则分别计算本语言的按钮几何和配色。PrimeNG 在预设覆盖内边距后重新计算关联间距。
主题将菜单间距设为按钮属性的默认值，调用方可覆盖，清除覆盖后使用当前主题值。

## 4. 控件家族影响

`Controls[DropdownButton]` 管理触发按钮的局部覆盖。普通 Button 有自己的身份。
菜单表面、菜单行与子菜单的视觉取值由 [Menu](../menu/token.md) 和对应的 presenter 管理。

## 5. 兼容性要求

默认图标、用户图标和加载内容分别遵循自身的属性优先级。菜单实际宽度、开合状态、当前锚点与焦点均为运行时状态。

## 6. 验证策略

验证各档尺寸切换前后指示器间距、图标尺寸和主题回落。改变 `MarginToAnchor` 时测量弹层相对锚点的位移。
同时检查作用域内外的 DropdownButton 和相邻 Button，确认局部覆盖只影响目标实例。

参见[架构设计](overview.md)、[实现原理](implementation.md)和[变更记录](changelog.md)。
