# CheckBox Token 设计

## 1. 定位

`CheckBoxToken` 定义指示框、勾选与半选标记和标签间距。主控件和内部指示器共同读取 CheckBox 作用域，组布局另用 CheckBoxGroup 作用域。选择数据和交互动效的触发条件见[实现原理](implementation.md)。

## 2. Token 分类

| 类别 | Token | 作用 |
| --- | --- | --- |
| 指示框 | `CheckIndicatorSize` | 指示框的宽高，单位为 DIP |
| 勾选 | `CheckedMarkSize` | 勾选图标的宽高 |
| 半选 | `IndicatorTristateMarkSize`、`IndicatorTristateMarkHeight` | 标记宽度与可选的独立高度 |
| 状态颜色 | `IndicatorTristateMarkColor`、`IndicatorHoverBorderColor` | 启用时的半选标记色、未选与半选悬停边框色 |
| 标签 | `TextMargin` | 内容呈现器的外边距 |

## 3. 控件专项模型中的 Token 使用

### 指示框和勾选标记

Ant Design 与 Shadcn 的指示框取 `ControlInteractiveSize`，勾选标记取其 60%。PrimeNG 的 Aura、Nora 使用 18 / 12 DIP，Lara 使用 20 / 14 DIP。布局在当前显示缩放下对齐像素，Token 保留计算精度。

Shadcn 在 CheckBox 作用域独立设置 `BorderRadiusSM`。Vega、Nova、Mira 取 4，Luma、Rhea 取 5，Maia 取 6，Lyra、Sera 取 0。应用调整按钮圆角时应保留这里的方形轮廓。

启用且选中时底色为 `ColorPrimary`，悬停取 `ColorPrimaryHover`，勾选标记取 `ColorTextLightSolid`。取值规则为主色表面配对前景色，深色或 Noir 主色下需要检查标记与背景的对比。

### 半选标记与禁用态

半选宽度默认取 `FontSizeLG / 2`。高度为 `null` 时使用相同宽度，提供独立高度可显示横杠。启用时颜色由当前容器底色与主色推导。禁用时两种标记都使用 `ColorTextDisabled`，底色使用 `ColorBgContainerDisabled`。

## 4. 控件家族影响

`CheckBoxGroup` 从自己的 `SpacingXS` 取得同行间隔和行间隔。组内静态子项、数据容器以及 Menu、TreeView、Transfer 和 DataGrid 使用的复选框均读取 CheckBox 的外观资源。

## 5. 兼容性要求

应用可以在 `Controls[CheckBox]` 作用域调整七个组件值和相应共享值，或通过[语义样式](semantic-part.md)局部覆盖指示框与标签。组级颜色不会替代项级资源。外部取值包应按相同的 Token schema 构建，并完整提供半选尺寸和颜色。

## 6. 验证策略

在各预设的浅色、深色、标准和紧凑组合下，核对实际生效的宽高、圆角、标签外边距、悬停和禁用配色。覆盖自定义品牌色与连续切换，检查勾选图标和半选标记在缩放后的居中与可读性。
