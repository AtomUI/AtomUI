# SearchEdit Token 设计

## 字号

`SearchEditToken.InputFontSizeSM` 控制 `SizeType=Small` 的输入文字。Ant Design、PrimeNG 和 Shadcn 默认取当前搜索框的 `FontSize`。
默认尺寸与自定义尺寸使用基础字号，大号使用 `FontSizeLG`。`IsCustomFontSize=true` 时保留继承或显式设置的字号。

## 输入框和按钮

`SearchEdit` 使用自己的控件标识。`SearchEditTokenResource` 提供选区、占位符、计数和状态颜色。
外框遵循[共享输入表面](../input-control-architecture-design.md)的状态优先级。按钮沿用 Button 的基础资源，搜索主题负责拼接边框和状态反馈。
搜索文字、忙碌状态和表单反馈属于控件实例。

## 验证

切换尺寸、明暗和密度时，检查小号输入文字、占位符和按钮的对齐。分别覆盖和清除小号字号，核对恢复后的有效值以及相邻 LineEdit 的字号。
按钮定制入口见[语义部件](../line-edit/semantic-part.md)，模板分工见[实现原理](implementation.md)。
