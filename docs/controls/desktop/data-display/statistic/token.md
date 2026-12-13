# Statistic Token 设计

## 1. 定位

三个终端控件分别读取自己的排版、颜色和动效资源。数值、精度、计时目标以及刷新间隔由实例维护。通用取值规则见[控件 Token 设计规范](../../../../engineering/development/control-token-guidelines.md)。

## 2. Token 分类

| 自有 Token | 使用者 | 各内置设计语言的默认来源 |
| --- | --- | --- |
| `TitleFontSize` | `Statistic`、`TimerStatistic` 的标题 | 当前控件的 `FontSize` |
| `ContentFontSize` | 两种数值行与独立 `StatisticCountUp` | 当前控件的 `FontSizeHeading3` |

`AbstractStatisticValueToken` 声明数值字号，`AbstractStatisticToken` 在其上声明标题字号。两个抽象层只复用定义，各控件独立解析覆盖值。

## 3. 控件专项模型中的 Token 使用

- 共享主题通过 `OwnerTokenResource` 读取标题的 `ColorTextDescription` 与数值的 `ColorTextHeading`。数值行通过文本属性传递字号和颜色。
- 两个叶子主题分别读取自己的 `SpacingXXS` 作为行内间距及标题间距。加载时标题与骨架之间改用 `Spacing`。
- 计数器使用 `MotionDurationVerySlow` 和 `StateTransitionEasingOverride` 驱动过渡。主题关闭动效时目标仍更新。计时刷新不依赖动效开关。

## 4. 控件家族影响

独立计数器读取 `StatisticCountUpToken` 的数值字号与有效标题色。作为 `Statistic.Content` 时，计数器继承数值呈现器排版，因而能跟随宿主的 `ContentFontSize`、`ContentForeground` 和[语义样式](semantic-part.md)。计数器自己的本地值优先。

## 5. 兼容性要求

`Statistic`、`TimerStatistic` 和 `StatisticCountUp` 保持独立标识。标题和数值的字号覆盖互不影响。清除实例覆盖后按当前作用域重新取值。默认主题不使用语义标记设置基线。

## 6. 验证策略

逐款切换设计语言、样式、明暗与密度，核对实际呈现器和图标。分别覆盖三个控件的字号，验证独立计数器、嵌套计数器、显式值和清除回落。更改动效开关后核对终值与计时刷新是否独立。

相关说明见[架构设计](overview.md)、[实现原理](implementation.md)和[变更记录](changelog.md)。
