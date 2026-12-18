# QRCode Token 设计

## 1. 定位

桌面 `QRCode` 的 Token 身份为 `QRCode`。控件遵循[通用 Token 分层](../../../../engineering/development/control-token-guidelines.md)，
由[桌面模板](../../../../../src/AtomUI.Desktop.Controls/QRCode/Themes/QRCodeTheme.axaml)读取当前作用域的值。

## 2. Token 分类

| 专属 Token | 消费者 | 默认推导 |
| --- | --- | --- |
| `QRCodeTextColor` | 码点画刷和状态文字前景 | 当前控件有效的 `ColorText` |
| `QRCodeMaskBackgroundColor` | Loading、Expired、Scanned 共用的遮罩 | 有效 `ColorBgContainer` 的 RGB，Alpha 为 244/255 |

## 3. 控件专项模型中的 Token 使用

`CodeBrush`、`Foreground` 可分别覆盖码点和文字。显式设置 `CodeBrush="{x:Null}"` 时，
路径填充直接使用当前 QRCode 的有效 `QRCodeTextColor`。清除本地值后恢复样式或默认 `QRCodeTextColor`。
主题切换、局部配置发布和画刷原位修改只影响绘制。

边线宽度取 `BorderThickness`。有边框时，边线、圆角、内距分别取 `ColorSplit`、`BorderRadiusLG` 和
`PaddingSM`。无边框时边线透明，圆角和内距默认为零。内容尺寸、图标开孔与纠错等级由实例确定。

## 4. 控件家族影响

Ant Design 和 Shadcn 使用各自的有效全局值。PrimeNG 使用预设内容边线色和基础圆角覆盖
`ColorSplit` 与 `BorderRadiusLG`。内置 Button 和 Spin 仍使用各自的主题身份。

## 5. 兼容性要求

两个专属 Token 都是颜色。模板必须允许本地画刷及 [QRCodeCoverStyle](semantic-part.md) 分别覆盖对应区域。
码点和图标挖孔始终允许外框背景透出。

## 6. 验证策略

按[主题生效测试规范](../../../../engineering/development/theme-effect-tests.md)，在实际消费状态逐项修改专属颜色和五项全局值，
比较控件区域像素，并检查清除后的恢复。验证显式空值回退时单独修改 `ColorText`。
相关行为见[控件设计](overview.md)和[实现原理](implementation.md)。
