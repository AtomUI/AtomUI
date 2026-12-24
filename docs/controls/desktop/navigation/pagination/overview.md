# Pagination 桌面版架构设计

## 1. 控件定位

`AtomUI.Desktop.Controls` 包在同名命名空间提供两个分页控件。`Pagination` 适合直接选择页码、查看条目范围、
切换每页条数和快速跳转。`SimplePagination` 适合只显示位置和前后导航的窄区域，也可直接输入页码。
业务层或宿主控件负责加载、过滤、排序和切分数据。AXAML 使用 `https://atomui.net`。

## 2. 设计语言

Ant Design、PrimeNG 和 Shadcn 使用相同的分页规则。页码选中态、按钮圆角、禁用色和切换动效取自当前作用域。
例如 PrimeNG 的 Aura 和 Lara 使用圆形常规页码，Nora 使用主题圆角。明暗、密度、风格和主色切换只改变呈现。

## 3. API 与契约模型

| 入口 | 约定 |
| --- | --- |
| `Total` | 非负整数，默认 0。数据为空时隐藏分页内容。 |
| `CurrentPage`、`PageSize` | 默认双向绑定，初值分别是 1、10。页码必须为正，每页条数为 0 时禁用分页并隐藏内容，负值无效。 |
| `PageCount` | 只读页数。禁用分页或空数据为 0，此时 `CurrentPage` 为 1。 |
| `CurrentPageChanged` | 初始化完成后，有效页码或每页条数发生变化时通知一次。`PageChangedEventArgs.PageIndex` 从 1 开始，`TotalPages` 和 `PageSize` 给出同次更新的页数和有效条数。 |
| `IsHideOnSinglePage` | 默认关闭。打开后只在至少两页时显示分页内容。 |
| `IsShowLessItems`、`IsShowPrevNextJumpers` | 完整版默认显示常规数量的页码和跨页按钮。精简数量时跳转步长从 5 页变为 3 页。 |
| `IsTotalInfoVisible`、`IsShowSizeChanger`、`IsShowQuickJumper` | 分别显示总数、每页条数选择器、跳转框，默认均关闭。 |
| `PageText` | 可通过本地值、绑定、样式覆盖的页单位。用于选择器、快速跳转和页码的无障碍名称。清除覆盖后跟随语言资源。 |
| `TotalInfoFormat`、`TotalInfoText` | 前者是可本地化的格式字符串，后者是只读结果。隐藏、禁用分页、无数据或格式为 `null` 时结果为 `null`。 |
| `SimplePagination.IsReadOnly` | 默认开启。只读时仍可使用前后按钮。关闭后显示当前页输入框。 |

## 4. 行为与状态模型

初始化期间可先设置页码，再提供总数和每页条数。初始化结束时将页码限制在有效范围内。
总数减小或每页条数增加时，优先保留当前页，超出范围则转到末页。即使一次修改同时改变页码和每页条数，
事件也只携带最终结果。单独更新总数且页码未变、重复请求当前页、重套模板均不触发翻页通知。
需要首屏数据的调用方在初始化时自行加载。

鼠标在同一导航项内按下并释放，或在聚焦项上按 Enter、空格，可执行导航。移出后释放、失去捕获和禁用态不提交。
编辑框按 Enter 提交十进制整数，合法数字超出范围时取最近一页。空白、含其他字符或超出 `Int32` 的输入不翻页。
完整版提交后清空输入，简洁版显示生效的页码。

## 5. 视觉与主题模型

`Align` 支持 `Start`、`Center`、`End`，默认 `Start`。RTL 随视觉树镜像。
`SizeType` 默认为 `Middle`，另支持 `Small`、`Large` 和 `Custom`。大号的导航项与内置输入使用同一高度。
`IsMotionEnabled` 控制页码、边框及跳转图标的过渡。

两个控件都支持 `root` 和 `item`。虚线边框、背景与内边距由根控件设置。`PaginationItemStyle` 定制页码和前后按钮，
不包含跨页按钮。简洁版用 `SimplePaginationItemStyle` 定制前后按钮，用 `SimplePaginationInfoStyle` 定制位置文本。
具体选择器与示例见 [Semantic Part 契约](semantic-part.md)。

## 6. 控件家族或集成关系

`AbstractPagination` 负责分页计算和通知。`ListView` 的上下分页器共享视图的每页条数，视图索引为页码减一。
`DataGrid` 把分页请求换算为数据起点和条数，并将已应用的范围同步到上下两端。
两种宿主都要区分来自分页器的请求和数据源回放。

## 7. 兼容性不变量

对外暴露的页码始终从 1 开始。用户操作和自动校正保留外部绑定。视图层重新生成、尺寸切换、语言资源刷新不产生数据请求。
自定义每页条数模板只更换输入组件。控件继续负责有效值、可见性和通知。

## 8. 专项模型

### 总数与范围

`TotalInfoFormat` 支持 `${Total}`、`${RangeStart}` 和 `${RangeEnd}`。范围是从 1 开始的闭区间。
85 条记录按每页 20 条显示，第一页为 1–20，第五页为 81–85。

### 每页条数选择器

`PageSizeOptions` 默认为 `null`，使用 10、20、50、100。自定义列表必须全为正数，按首次出现顺序去重。
当前有效值不在列表中时临时放在首位，切回列表值后移除。要更换候选项，请赋予新的列表。

`SizeChangerTemplate` 默认为 `null`，使用内置 ComboBox。提供模板时，以 `PaginationSizeChangerContext` 为数据类型，
将输入值双向绑定到 `PageSize`，可读取只读 `SizeType`。只有当前模板上下文提交的正整数能更新分页器。
禁用态由视觉树传播。模板自己管理候选、格式和输入控件的无障碍说明。

## 9. 文档导航与验证策略

- [实现原理](implementation.md) 说明通知时序、页码窗口、输入和容器复用。
- [Token 设计](token.md) 和 [Semantic Part 契约](semantic-part.md) 说明视觉定制边界。
- [变更记录](changelog.md) 列出迁移要点。
- Gallery 位于 `controlgallery/AtomUIGallery/ShowCases/Navigation/Pagination`。验证双向绑定、总数、自定义模板和导航时，
  同时核对页面实际显示、事件参数与宿主数据。主题验证覆盖三种内置语言的风格、明暗和两种密度，以及局部覆盖的清除。

## 改变每页条数时保留阅读位置

默认保留原页码并在必要时收敛到末页。`CurrentPageChanged` 的 `RecommendedPage` 指向包含原页首项的新页，普通翻页、无记录和停用或恢复分页时为 `null`。例如第 4 页每页 10 条时首项为第 31 条，改成每页 20 条后推荐第 2 页。

在实际操作的分页器上设置 `IsPagePositionPreserved="True"` 可直接采用建议，只发出最终页码。ListView 可在 `TopPagination` 和 `BottomPagination` 分别开启。DataGrid 可用作用域内的 `Pagination` 样式设置两处分页器。宿主直接替换数据源或发起指定范围查询时仍以宿主为准。
