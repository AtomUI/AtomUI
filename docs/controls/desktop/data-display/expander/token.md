# Expander Token 设计

## 1. 定位

`ExpanderToken` 描述单面板的视觉默认值。主题使用 `ExpanderTokenResource` 读取组件和当前作用域内的全局值。
`StyleVariant`、展开方向、焦点、输入触发方式和实例内容由控件持有。

## 2. Token 分类

| 组件 Token | 消费位置和选择条件 |
| --- | --- |
| `HeaderPadding`、`HeaderPaddingSM`、`HeaderPaddingLG` | 标题栏的常规、小号和大号内边距。 |
| `ContentPadding`、`ContentPaddingSM`、`ContentPaddingLG` | 正文呈现器的常规、小号和大号内边距。 |
| `HeaderBg`、`ContentBg` | 标题和正文的背景。无框外观两面均用 `HeaderBg`，透明外观两面均用 `ColorTransparent`。 |
| `HeaderColor`、`HeaderFontWeight` | 标题呈现器的前景色和标题栏内继承的字重。禁用时使用禁用前景。 |
| `ExpanderBorderRadius` | 为控件的 `CornerRadius` 提供默认值，外框用它绘制并裁剪子内容。 |
| `LeftExpandButtonHMargin`、`RightExpandButtonHMargin` | 分别用于局部布局的 `Start`、`End` 图标间距，跟随标题的旋转和镜像。 |

主题还读取作用域内的 `ColorBorder`、`BorderThickness`、`IconSizeSM`、`EnableMotion`、常规与大号的字体尺寸和行高。
图标状态颜色由 `IconButton` 的主题提供，正文动效由语言的 `InlineExpand`、`InlineCollapse` 提供。

## 3. 控件专项模型中的 Token 使用

`Middle` 和 `Custom` 使用常规内边距。小号改变内边距并沿用常规字体，大号同时改变字体和行高。
`HeaderPadding`、`ContentPadding` 的实例值只覆盖各自区域。显式标题内边距还决定图标与相邻内容之间的距离，
起始位置取左值，末尾位置取右值。恢复 `null` 后重新使用当前档位及主题的图标间距。

| 语言 | 标题和正文 |
| --- | --- |
| AntDesign | 标题使用 `ColorFillAlter`、`ColorTextHeading` 和常规字重。正文使用 `ColorBgContainer`。 |
| PrimeNG | Aura 使用半粗体，Lara 和 Nora 使用粗体。常规标题水平内边距 16 DIP，Lara 垂直 4 DIP，另两种 6 DIP。Aura 常规正文上边距为 0。Lara 标题背景取表面色，其余取浮层背景。 |
| Shadcn | 使用当前风格、明暗和密度推导出的基础间距、标题色、容器背景和圆角，保持常规标题字重。 |

## 4. 控件家族影响

该组 Token 仅供 Expander 使用。Collapse 的分组边界和行间距独立配置。
同一主题内的嵌套面板各自读取其资源作用域。

## 5. 兼容性要求

保持组件键的类型、尺寸档含义及应用覆盖优先级。更改边框、展开状态或方向时，只更新实际绘制和布局属性。
应用覆盖和动效临时值不能写回语言 Token。

## 6. 验证策略

每种语言风格同时核对亮暗与默认、紧凑密度。以生效资源对照实际标题、正文、文字、边框和间距，
验证覆盖与清除、切换外观及显式零内边距。圆角和半透明背景需要在实际渲染后端检查。
相关文档见[架构设计](overview.md)、[语义部件](semantic-part.md)和[实现原理](implementation.md)。
