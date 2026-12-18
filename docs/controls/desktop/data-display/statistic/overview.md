# Statistic 桌面版架构设计

## 1. 控件定位

`AtomUI.Desktop.Controls` 提供三个统计显示控件。业务层负责计算指标，控件负责显示。

| 使用场景 | 控件 | 输入 |
| --- | --- | --- |
| 显示金额、数量或文本 | `Statistic` | `Value` 或自定义 `Content` |
| 以动画过渡到新数值 | `StatisticCountUp` | 有限的 `double` 目标 `EndValue` |
| 显示距离截止时间或起始时间的时长 | `TimerStatistic` | 绝对时间 `Value` |

## 2. 设计语言

Ant Design、PrimeNG 和 Shadcn 共用控件 API 和模板。标题采用次要文字颜色，数值行采用标题色，前后缀随数值行排版。切换样式、外观和密度会更新有效 Token，保留当前数值、动画目标和计时方向。

## 3. API 与契约模型

`AbstractStatistic` 管理标题、加载状态、前后缀内容及其模板、数值区排版和外框。数字格式由 `Statistic` 与 `StatisticCountUp` 共享。

| 属性 | 默认值 | 约定 |
| --- | --- | --- |
| `Precision` | 0 | 小数位数，范围 0 到 99。按原数值类型的标准数字格式舍入 |
| `GroupSeparator` | `,` | 整数每三位分组，空字符串取消分隔 |
| `DecimalSeparator` | `.` | 小数分隔符，必须非空 |
| `Statistic.Formatter` | `null` | 接收 `StatisticFormatContext`，可读 `Owner`、`Value`。返回 null 时清空数值区 |
| `Statistic.EffectiveContent` | `null` | 只读。呈现器收到的内容对象，可通过 TemplateBinding 读取 |
| `TimerStatistic.Format` | `null` | 使用 .NET `TimeSpan` 格式，例如 `hh\:mm\:ss\.fff` |
| `TimerStatistic.Formatter` | `null` | 接收 `TimerStatisticFormatContext`，可读 `Owner` 和剩余或累计的 `Duration`，优先于 `Format` |
| `TimerStatistic.RefreshInterval` | `null` | 自动调度。显式间隔为 1 至 2,147,483,647 的整数毫秒，0 无效 |

两个 `Formatter` 都是可绑定属性，替换与清除会重新计算有效显示。计时控件的 `CountdownFinished` 是 .NET 事件，无需注册命令。

样式可用 `x:Static` 引用静态委托属性。两个上下文的 `FormatDefault()` 按当前控件设置调用内置算法，适合只定制部分值。

```csharp
public static Func<StatisticFormatContext, string?> Amount { get; } =
    static context => context.FormatDefault() ?? "—";
public static Func<TimerStatisticFormatContext, string?> Countdown { get; } =
    static context => context.Duration == TimeSpan.Zero ? "已结束" : context.FormatDefault();
```

`RefreshInterval="250"` 每 250 毫秒刷新。设置 `{x:Null}` 覆盖样式并采用自动调度，清除本地值后恢复样式。
自动模式按显示精度对齐整秒或十分之一秒。两位及以上小数、标准时长格式与自定义回调采用约 10 毫秒的间隔。

## 4. 行为与状态模型

- `Statistic` 先显示非空 `Content`，否则调用 `Formatter`，最后使用内置格式。清除自定义内容时使用最新输入。生成文本不会写回 `Content` 或其绑定源。
- `StatisticCountUp` 初始显示零。加载时读取最新目标，播放中修改目标会从当前帧继续。关闭主题动效后直接显示终值。
- `TimerStatistic` 以设置目标时的时钟判定方向。未来时间倒计时，过去时间正计时，默认值清空并停止。完成时先停止刷新并显示零，再通知一次。更改格式或刷新间隔不会重新开始计时。
- `IsLoading` 仅替换数值行，标题仍可见。控件不添加点击、键盘或焦点操作，自定义内容保留自身的输入行为。

## 5. 视觉与主题模型

`ContentFontSize` 和 `ContentForeground` 作用于数值行。直接作为前后缀的 AtomUI 图标跟随所在区域的有效字号和颜色，本地尺寸及画刷优先。外框接收背景、边框、圆角、内边距和 `StrokeDashArray`。

`Statistic` 提供根以及 `header`、`title`、`content`、`value`、`prefix`、`suffix` 六个显式部件。各部件使用生成的专用样式，详见[语义部件契约](semantic-part.md)。计时和动画控件各有独立主题。

## 6. 控件家族或集成关系

在 `Statistic` 内放置 `StatisticCountUp` 时，直接把目标绑定到页面数据。嵌套计数器通过 `:nested` 使用数值区域的排版。独立使用时读取自己的字号和颜色。

```xml
<atom:Statistic Header="账户余额" ValuePrefixAddOn="¥">
    <atom:StatisticCountUp EndValue="{Binding Balance}" Precision="2" />
</atom:Statistic>
```

## 7. 兼容性不变量

内容替换不能覆盖调用方的 `DataContext`、字号或画刷绑定。自动格式化的数字保持从左到右，前后缀、普通文本和自定义内容遵循页面方向。模板重套、主题切换和重新挂载不能重新定义截止时间。接口迁移见[变更记录](changelog.md)。

## 8. 专项模型

**数值输入。** 内置格式直接处理整数、浮点数和 `decimal`。字符串按固定文化的十进制表示读取，可使用小数点和指数。显示分隔符不用于解析输入。例如 `Value="11.28"` 在使用逗号小数点的系统上仍表示 11.28。其他文本原样显示，区域化输入可在业务层先转换为数值。

**时间输入。** UTC 目标按 UTC 时钟计算，本地和未指定种类的目标按本地时钟计算。默认显示分、秒，满一小时显示累计小时数。自定义 `hh` 仅显示天内小时。若需保留天数可使用 `d\.hh\:mm\:ss`。隐藏或脱离视觉树期间停止刷新，恢复可见时用当前时钟重算，期间到期的倒计时在此时触发完成通知。

## 9. 文档导航与验证策略

- [实现原理](implementation.md)说明数值、动画和计时状态的来源，以及订阅释放时机。
- [Token 设计](token.md)说明各控件字号、颜色、间距和动效的取值边界。
- [语义部件契约](semantic-part.md)说明专用样式及可定制范围。
- [变更记录](changelog.md)列出接口和主题迁移。

验证应覆盖数字精度、内容优先级、动画中途改值、隐藏跨期和单次完成事件。通过 Gallery 的基础、单位、卡片、动画、计时和语义示例核对各设计语言样式的明暗与密度组合。
