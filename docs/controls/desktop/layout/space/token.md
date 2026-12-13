# Space Token 设计

本文说明 [Space](overview.md) 与 `CompactSpaceAddOn` 的 Token 归属。布局和订阅生命周期见
[实现原理](implementation.md)，通用规则见 [控件 Token 规范](../../../../engineering/development/control-token-guidelines.md)。

## 1. 定位

`SpaceToken` 控制普通布局的间距。`CompactSpaceAddOnToken` 控制紧凑组附加内容的背景和内边距。
两个控件拥有独立的资源标识，`CompactSpace` 的轨道长度来自子项的 `ItemSize`。

## 2. Token 分类

| 资源所有者 | 控件 Token | 默认来源与用途 |
| --- | --- | --- |
| `Space` | `GapSmallSize`、`GapMiddleSize`、`GapLargeSize` | 分别取 `SpacingXS`、`Spacing`、`SpacingLG`，同时提供项间距和行间距。 |
| `CompactSpaceAddOn` | `AddonBg` | 取 `ColorFillAlter`，用于描边和填充变体的常规背景。 |
| `CompactSpaceAddOn` | `AddOnPaddingSM`、`AddOnPadding`、`AddOnPaddingLG` | 水平内边距依次取 `ControlPaddingHorizontalSM`、`UniformlyPaddingSM`、`ControlPaddingHorizontal`，垂直内边距为零。 |

## 3. 控件专项模型中的 Token 使用

`Space` 挂载时监听当前档位的一个间距资源。`Small`、`Middle`、`Large` 的条件 Setter 优先于模板绑定。
`Custom` 退出预设分支，两个轴各自接受应用样式、模板绑定和本地值，未指定的轴使用 `Small`。
本地值优先于全部预设。清除本地值后按当前档位重新求值。

应用可以通过公开的控件标识覆盖局部间距。下面的键同时影响 `Small` 和 `Custom` 未指定的轴。

```csharp
var key = ControlTokenResourceKey.Own(SpaceTokens.Identity, SpaceTokenKind.GapSmallSize);
space.Resources[key] = 12d;
```

`CompactSpaceAddOn` 的字号、圆角、内边距和最小高度在 `Custom` 下使用普通主题默认值，
允许较高优先级的模板绑定和实例值接管。下划线变体始终使用零有效圆角。警告和错误分别改变描边变体的
边框与填充变体的背景。禁用样式使用有效的 `ColorBgContainerDisabled` 和 `ColorTextDisabled`。

## 4. 控件家族影响

`Controls[Space]` 的间距变化触发布局更新，不改变紧凑组的尺寸或颜色。
`Controls[CompactSpaceAddOn]` 可单独设置附加内容的资源。按钮和输入框仍使用各自的主题。

## 5. 兼容性要求

尺寸档位、分隔符可见范围和焦点归属由控件管理。主题只提供对应的视觉值。
设计语言包各自计算默认值，局部覆盖应使用与消费端相同的资源键。

## 6. 验证策略

覆盖三个预设、`Custom` 单轴回退、本地值清除、局部字典更新与脱树重挂。
对每个风格分别验证明暗与密度切换后的实际间距、内边距、有效圆角、前景和背景。
启用与禁用背景可能同色，须按资源所有者核对各状态的有效 Token。
