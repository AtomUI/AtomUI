# QRCode 桌面版架构设计

## 1. 控件定位

`AtomUI.Desktop.Controls.QRCode` 将文本或 URL 显示为二维码，适用于登录、分享等需要展示扫码状态的场景。
宿主负责提供内容、判定是否过期、处理扫码结果和刷新请求。控件不访问 URL，也不采集摄像头输入。

## 2. 设计语言

Ant Design、PrimeNG 和 Shadcn 共用一个方形码面和一套交互契约。边线、内距、圆角、码色及遮罩随作用域变化。
外框大小由实例决定，紧凑密度可以改变框内可用空间。刷新按钮和加载指示器沿用所在设计语言的反馈。

## 3. API 与契约模型

| 入口 | 契约 |
| --- | --- |
| `Value`、`EccLevel` | 原样编码可空文本，包括空格。纠错等级为 L、M、Q、H，默认 M。 |
| `Size`、`IsBordered` | 外框默认边长 160 DIP，最小 1。默认有边框，无边框模式下默认边线透明、内距和圆角为零。 |
| `CodeBrush`、`Background` | 前者填充码点，后者绘制整个底面。两者均接受画刷。底面默认透明。 |
| `Icon`、`IconSize`、`IconBackground` | 图像由调用方持有。IconSize 默认 null，自动取外框边长的四分之一。显式 0 隐藏图标。EffectiveIconSize 只读，限制在 0 与外框边长的三分之一之间，按整数向下取整。图标背景默认透明。 |
| `Status`、`RefreshRequested` | 由宿主写入状态。默认过期按钮激活时通知宿主一次。 |

```xml
<atom:QRCode Value="{Binding LoginUrl}"
             EccLevel="H"
             Size="192"
             Icon="{Binding Logo}"
             IconSize="40"
             Status="{Binding LoginStatus}"
             RefreshRequested="HandleRefreshRequested" />
```

## 4. 行为与状态模型

`null`、空串或超过当前纠错等级容量的输入立即清除码图与图标，外框和状态保持不变。再次提供有效值即可恢复。
切换纠错等级可能改变给定文本能否编码。未定义的状态和等级不能作为属性值。

| Status | 默认显示 | 自定义入口 |
| --- | --- | --- |
| Active（默认） | 仅码面 | 无遮罩 |
| Loading | 加载指示器 | `LoadingContent`、`LoadingContentTemplate` |
| Expired | 本地化过期提示和刷新按钮 | `ExpiredContent`、`ExpiredContentTemplate` |
| Scanned | 本地化已扫描提示 | `ScannedContent`、`ScannedContentTemplate` |

只呈现当前状态的非空内容。单独提供内容模板时沿用默认内容。退出状态会卸下自定义子节点，属性仍保留其值。
默认按钮支持鼠标和键盘操作。禁用、隐藏、离树或已移除的按钮无法请求刷新。自定义过期内容自行处理交互。
刷新处理程序负责更新 `Value` 和 `Status`。

## 5. 视觉与主题模型

控件以 `{x:Type atom:QRCode}` 为主题键。`Foreground` 控制默认状态文字，单设 `CodeBrush` 只改变码点。
显式空画刷回退到作用域文字色，清除本地值后重新应用样式和主题。外框与遮罩分别通过 `root` 和
`cover` 定制，详见 [Semantic Part 契约](semantic-part.md) 和 [Token 设计](token.md)。

## 6. 控件家族或集成关系

[共享基类](../../../../../src/AtomUI.Controls/QRCode/AbstractQRCode.cs) 定义数据和状态。
[桌面控件](../../../../../src/AtomUI.Desktop.Controls/QRCode/QRCode.cs) 提供主题身份。
[Gallery](../../../../../controlgallery/AtomUIGallery/ShowCases/DataDisplay/QRCode) 演示输入、纠错、图标、刷新、语义样式和浮层中的无边框用法。

## 7. 兼容性不变量

同一模板的 `cover` 始终只有一个，位于内容内距之外。替换模板只更换遮罩目标。
可选的 `PART_RefreshButton` 类型为 Avalonia `Button`。模板省略该部件时不提供内置刷新入口。
控件未定义专属伪类。设计语言切换不改变已提交的业务值或触发刷新。

## 8. 专项模型

二维码与图标按同一比例缩入边框和内距所留的方形区域。图标为零或未提供时不挖孔。
用图标覆盖数据会降低可读性，建议选择 H，并用最终背景、尺寸和目标扫码设备验证。无边框时由宿主留足四周空白。
Gallery 允许缩到 48 DIP 以展示布局边界，这一档带图标时不能保证可读。用于扫码时应优先增大边长并保证前景与底色有足够对比。
复杂渐变和反色显示也可能影响识别。

## 9. 文档导航与验证策略

见[实现原理](implementation.md)和[迁移记录](changelog.md)。验证应从最终渲染图读回原文，并覆盖清空、超容量恢复、
主题切换、图标挖孔、四态、自定义内容替换和重复挂载。

## 按模块留白

`QuietZone` 指定码图每侧的空白模块数。默认 0，负数按 0 处理。例如 `<atom:QRCode Value="abc" Size="232" QuietZone="4" />`。`Size` 保持不变，码图和中心图标一起缩小，外部 `Padding` 仍按设备无关单位计算。留白透出背景，建议选择与码点对比清晰的纯色背景。
