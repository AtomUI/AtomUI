# Statistic Changelog

本文档记录 Statistic 控件级设计、API、主题契约、Token 和实现结构的变化。它不替代仓库根目录 `CHANGELOG.md`，也不作为正式版本发布说明。

## 2026-12-13

- API 与迁移
  - 将 `Precision`、`GroupSeparator`、`DecimalSeparator` 的注册所有者从 `AbstractStatistic` 移到 `Statistic`，计数器通过 `AddOwner` 共享。以基类为目标的数字样式需改用具体控件。移除计时控件上无效的数字配置。请重新编译使用旧属性的程序集与 AXAML。
  - `Statistic.Formatter` 与 `TimerStatistic.Formatter` 改为可绑定属性。直接赋值的语法不变，替换与清除立即影响有效显示。原先按字段访问计时格式化器的代码需改为属性访问。
  - `Content` 专供调用方输入。需要读取业务值时使用 `Value`，需要显示自定义内容时设置 `Content`。定制数值外观可使用 [StatisticValueStyle](semantic-part.md)。从头编写外部模板时应自行呈现业务值，内置的有效内容属性为内部契约。嵌套计数器沿用页面数据上下文，原先从上下文读取宿主的绑定应显式引用宿主。
  - `RefreshDuration` 默认改为零，表示自动调度。需要固定频率时显式指定至少一毫秒的正间隔。未设置目标时数值区为空。
- 行为与主题
  - 数字按原类型格式化，字符串使用固定文化解析。区域化文本应先转换为数值。动画初值显示零，中途改值后停在最新目标。
  - 计时方向在设置目标时确定。隐藏跨期或重新挂载后保留完成状态，同一目标只通知一次。
  - 两侧图标与嵌套计数器继承所在区域排版。计时外框支持内边距、边框和虚线。语义部件名称与三套控件 Token 标识保持不变。
- Gallery
  - 动画示例用同一绑定展示整数和两位小数，计时示例区分毫秒显示和日级格式。短倒计时在示例卡片首次创建时读取截止时间，避免滚动到该卡片时已经到期。

## 2026-12-01

- 生成的数字在 RTL 保持负号、千分位和小数符号的原顺序，前后修饰继续沿阅读方向布局。

## 2026-11-10

- Theme：终端 Own 与实际 owner 对齐，共享计算不传播其他控件的覆盖；字段迁移与保留范围见 [Token 设计](token.md)。

## 2026-11-08

- Token
  - 主题改读控件有效 Token：Statistic、TimerStatistic、StatisticCountUp 以各自 identity 读取全局 Token；共同基础主题带 `owner:` 标记。
    数值外层的 Skeleton 已是 Token owner 透明控件，数值内容保持 Statistic 为 owner。默认渲染不变。

## 2026-08-25

- Fixed
  - Pause TimerStatistic refresh while effectively invisible and recompute from absolute time before resuming.
- Docs
  - Document hidden-page timer behavior and time-drift prevention.

## 2026-08-14

- Semantic Part
  - Publish `root`, `header`, `title`, `content`, `value`, `prefix` and `suffix` for `Statistic`.
  - Keep all six selector targets as static leaf-template nodes and keep the default theme independent from `.semantic-*` selectors.
- API and Theme
  - Add `StrokeDashArray` to `AbstractStatistic` and project the standard root surface through `DashedBorder`.
  - Move the `Statistic` template to its leaf ControlTheme while retaining shared family selectors in `AbstractStatisticTheme`.
  - Let content typography and foreground inherit through the semantic content region so value, prefix, suffix and icons stay aligned.
- Gallery
  - Add the deferred Semantic Part preview and align the semantic styling example with the corresponding public upstream 6.6.0 Statistic demo.
  - Replace React-specific semantic DOM wording with AtomUI owner-scoped Semantic Part terminology.

## 2026-06-26

- Docs
  - Add LLMS metadata, semantic parts and export source mapping for `Statistic`.
  - Align generated output paths with `controls/statistic/index-cn.md` and `controls/statistic/semantic-cn.md`.

## 2026-06-24

- Docs
  - Complete Statistic desktop architecture and implementation docs with source-derived API groups, template parts, state flow and verification boundaries.
  - Establish Statistic desktop architecture documentation under `docs/controls/desktop/data-display/statistic/overview.md`.
  - Add Statistic implementation documentation covering source ownership, state flow, lifecycle, resources, AOT boundaries and maintenance invariants.
  - Add Statistic control-level changelog.
  - Add Statistic Token documentation covering StatisticToken.
