# AdornerLayer Token 设计

## 定位

`AdornerLayerToken` 对应 Avalonia 的 `AdornerLayer` 主题身份。它配置默认键盘焦点框。
作用域图层只提供布局，不从这些资源取得水印、抽屉或对话框的外观。

## Token 分类

| 用途 | 资源 | 语义 |
| --- | --- | --- |
| 颜色 | 有效全局 `ColorFocusBorder` | 描边画刷 |
| 粗细 | 有效全局 `LineWidthFocus` | 描边宽度，单位 DIP |
| 外间距 | 组件 `FocusOutlineOffset` | 目标边缘与外描边之间的距离，单位 DIP |

## 控件专项模型中的 Token 使用

通用路径在装饰层作用域读取三项资源。Ant Design 和 Shadcn 的通用外间距取 `LineWidth`。
PrimeNG 通过预设决定间距，Aura 和 Nora 使用两倍线宽，Lara 紧贴边缘。
内描边把整条描边放在目标内部，忽略外间距。

## 控件家族影响

启用按钮配方时，颜色与粗细先取按钮的显式覆盖，再取按钮作用域内对装饰层的显式覆盖，
再取装饰层自身的显式覆盖，最后使用按钮配方。外间距仅使用两处对装饰层的显式覆盖，默认贴边。
实心危险按钮在无显式颜色时从 `ColorError` 派生明暗描边，边框宽度来自 `LineWidth`。
树与导航的活动项也使用当前视觉根的默认焦点模板。

## 兼容性要求

保持独立的装饰层 Token 身份。应用替换焦点模板后，自定义模板选择自己的资源来源。

## 验证策略

覆盖三套设计语言的明暗和密度切换，分别修改根级和控件级资源并清除，核对描边颜色、宽度、偏移和实际绘制。
通用要求见[控件 Token 规范](../../../../engineering/development/control-token-guidelines.md)。
