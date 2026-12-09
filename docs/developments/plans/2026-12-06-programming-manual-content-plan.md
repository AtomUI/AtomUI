# AtomUI 编程手册完整内容写作计划

目标是在已有 AtomUIProgrammingBible 中交付一部可导航、可运行、可升级的简体中文 AtomUI 6.x 应用开发手册。技术基线采用当前 AtomUI 6.3.2 / Avalonia 12.2.1；公开版本段以目标环境发布记录为准。本文交付目录、迁移归属、样章、工作顺序和验收，不代表所列正文已经写成。风格、作者模板、七站调研、CMS 实现依据及公开接口抽查统一见[写作规范](../specs/2026-12-06-programming-manual-authoring.md)。

## 1. 写什么、写在哪里

- **读者和仓库。** 主读者是桌面应用开发者，其次是主题与控件包作者。正文和图片落在 AtomUIProgrammingBible 的 `src/zh-Hans/`，目录为同级 `docs-nav.json`。本计划中的文件名是目标稿件位置。其他语言可以沿用相同页面路径，本期工作量以简体中文计。
- **正文边界。** 主线覆盖桌面控件、跨端共享能力、Browser 可运行示例、原生窗口、可选包、主题与本地化、集成与交付。独立 Mobile 产品和商业产品在生态入口给出归属。框架内部设计由工程文档维护，手册为扩展作者提供其需要的稳定契约和入口。
- **初始库存。** 旧手册有 294 个 Markdown 文件、53 个控件目录、385 个图片文件（本次统计 PNG、WebP、JPG、SVG、GIF）。4 个空文件分别是参考总览、控件总览、自定义控件、自定义图标包。已有控件概述中有错配文案，例如 TreeView 介绍了水印；入门工程仍引用 5.0.0。库存计数用于迁移对账。
- **覆盖基线。** 框架 `docs/controls/desktop/<分类>/<控件>/overview.md` 有 81 项，覆盖八类。下面逐项指定稿件和学习结果；再用运行库和 Gallery 补主题，例如 SplitView、滚动、文本动效、Splash 和菜单家族。页数由读者任务决定，公共类型全集由 API Reference 承载。
- **证据登记。** 执行时复用一份逐页清单，每行记录任务 ID、旧路径、目标路径、来源提交、案例／媒体、目标宿主、技术审校、编辑审校、公开读回和遗留问题。跨组引用同一条记录；API、案例及手册各自记录源版本。

## 2. 全书目录与分册产出

下表是目录编辑可以直接展开的稿件清单。括号内为相对该目录的文件 stem，每个 stem 对应一篇 Markdown；文件夹入口在目录 JSON 中显式登记。新页与旧页合并时，旧路径处置见第 5 节。控件篇单列在第 3 节。导航顺序采用开始使用、基础、控件、主题、实战、扩展、交付、参考与迁移。

| 任务／目标目录 | 计划页面 | 写作输入与可验收的读者成果 |
| --- | --- | --- |
| H0 根目录 | `Index.md`；阅读路线与示例使用方式（`reading-paths`） | 面向首次使用、已有项目、查控件、升级的四个入口。讲明宿主与版本标识、Gallery 与在线案例的使用方式。首页只依赖已发布的路由。 |
| H1 `get-started/` | 环境与支持范围（`requirements`）；选择包与安装（`installation`）；启动第一个桌面应用（`first-atomui-application/index`）；为已有应用接入（`existing-application`）；浏览 Gallery（`atomui-gallery`） | 从可还原的项目起点逐步加入对应设计语言取值包、AppBuilder 配置、partial Application、主窗口和本地运行命令；见到窗口并能改变进度值。标出主库与可选包差异。 |
| H2 `concepts/` | 框架、设计语言和宿主（`index`）；AXAML、命名空间与模板（`axaml`）；属性、值优先级与绑定（`properties-and-binding`）；命令、事件与异步状态（`commands-and-state`）；集合、项容器与数据模板（`items-and-templates`）；测量、滚动与命中（`layout-and-input`）；资源与作用域（`resources`）；平台选择（`supported-platforms`） | 对照 Core、Controls.Shared、公共控件与桌面包。通过同一窗口说明数据从哪里来、如何回写，以及弹层或子作用域为何需要宿主。原理与任务页交叉链接。 |
| H3 `reference/controls/` | 总览（`index`）；八类选型页（`by-task/<分类>.md`，分类键见 C1–C8）；第 3 节内全部家族、专题及相邻选型链接 | 从用户目标找到控件，运行最小例，查到公共 API、可定制项和真实宿主。 |
| H4 `development/themes/` | 概览（`index`）；安装设计语言与具名主题（`design-languages`）；更换品牌主色（`customize-theme`）；明暗、密度与风格（`appearance-and-density`）；嵌套作用域（`scoped-theme`）；控件级 Token（`control-tokens`）；语义部件（`semantic-parts`）；覆盖 ControlTheme（`control-theme`）；动效与动效开关（`motion`）；共用外部主题（`framework-theme-integration`） | 切换实现中登记的 Ant Design、PrimeNG、Shadcn；读者能只改变一个区域或一种控件，说明其他控件的结果。参考[设计语言包](../../guides/theming/design-language-packages.md)与[主题定制](../../guides/theming/customization.md)。 |
| H5 `guides/globalization/` | 应用语言与回退（`language-selection`）；运行时切换与作用域（`switch-language`）；日期数字与文化（`culture`）；左右书写方向（`layout-direction`）；字体注册与回退（`fonts`）；选用与呈现图标（`icons`） | 以可见文本、日期或布局为结果。区分语言标签、区域格式、主题、布局方向与字体。读者可在自己启用的语言间切换，保留一份可重现的样例数据。 |
| H6 `recipes/` | 表单验证与提交（`validated-form`）；搜索、取消与空态（`async-search`）；数据工作台（`data-workbench`）；在 Drawer 中编辑记录（`edit-in-drawer`）；分层确认与提示（`confirmation-and-feedback`）；响应式布局（`responsive-workspace`）；启动屏和主窗口交接（`splash-to-window`）；键盘完成表单（`keyboard-workflow`） | 每篇给初始数据、文件落点、操作顺序、成功与失败／取消路径。工作台沿用同一组行数据，逐步增加列、排序、选择与编辑。 |
| H7 `development/` | 创建第三方控件包（`create-custom-atomui-control`）；Token 与生成注册（`control-registration`）；设计语言与取值包（`create-design-language`）；自定义图标包（`create-custom-icon-package`）；字体包（`create-font-package`）；语言包（`create-language-pack`）；贡献与证据入口（`contributing`） | 从一个独立消费应用加载扩展包。控件作者能分辨公共属性、Token、主题资产和 Semantic PART 的职责，并确认生成的注册生效。遵循[第三方控件包指南](../../guides/theming/third-party-control-packages.md)。 |
| H8 `delivery/` | 桌面构建、运行与发布（`desktop`）；NativeAOT 与裁剪（`native-aot`）；Browser 示例的适用面（`browser`）；Headless 行为检查（`headless`）；外观、输入与无障碍验收（`interaction-checks`）；性能和资源生命周期（`performance-and-lifetime`） | 先给应用作者最短验证入口；分别写明验证的是编译、运行、渲染或实际交互。程序集裁剪须在对应发布物回验，读屏和系统窗口行为注明真实运行环境。 |
| H9 `reference/` | 参考总览（`index`）；包与启动入口（`packages`）；平台与宿主能力（`hosts`）；设计令牌索引（`design-token`）；API 查阅与版本匹配（`api-reference`）；术语与历史名称（`glossary`）；诊断入口（`troubleshooting`） | 提供可检索对照表。排错从“控件无主题”“语言未切换”“popup 定位异常”“案例不可用”“裁剪后缺控件”等具体症状寻找诊断与修复。 |
| H10 `changelog/` | 版本约定（`index`）；版本记录索引（`release-notes`）；5.x 使用者迁入 6.x（`migrate-from-5`）；6.x 内升级（`upgrade-within-6`） | 对包名、启动、设计语言、字体和控件成员给出成对例子与回验。保留历史适用版本；逐版 API Break 回链[正式迁移记录](../../releases/overview.md)，例如[6.3.2](../../releases/6.3.2-api-changes.zh-CN.md)。 |

**三条贯穿路径。** 新用户依次完成 H1 首个应用、按钮、H6 表单提交。已有用户从 H10 定位包和启动变化，经 H4 验证作用域，最后进入 H9 精确查成员。扩展作者从 H7 交付一个最小包，再按 H8 验证消费端与 AOT。目录验收分别从这三种起点走通，避免一切阅读都依赖从首页顺序翻页。

## 3. 控件篇逐项写作清单

按框架八类分工。表内 `slug` 对应框架 `docs/controls/desktop/<分类>/<slug>/overview.md`，作为查证入口；拟写手册主文统一落在 `reference/controls/<slug>/overview.md`。已有同一目标的旧文就地改写。不同家族的公开子类型、附加属性和相关事件归入对应主文或专题，本文表中的路径标识不代替 C# 类型名。每行是一份可独立签收的主页；任务列给出该页至少要让读者做成的一件事。

### C1 通用（general）

| slug | 页名 | 读者任务 |
| --- | --- | --- |
| button | 按钮 Button | 区分主要、次要和危险操作，组合 Color、Variant、图标与加载态。对照 ButtonType 兼容入口。 |
| float-button | 悬浮按钮 FloatButton | 放置单个和成组操作，说明与内容区边界的关系。 |
| icon | 图标 Icon | 引入已登记图标包，给按钮添加可辨认的图标和可访问名称。 |
| separator | 分隔线 Separator | 分隔内容区并呈现方向、标题位置和间距。 |
| split-button | 分裂按钮 SplitButton | 为主操作和附属菜单分别绑定操作，检查两侧输入区域。 |
| text-block | 文本 TextBlock | 选用字体与语义前景，检查长文、换行和空间受限时的结果。 |

### C2 布局（layout）

| slug | 页名 | 读者任务 |
| --- | --- | --- |
| flex-panel | 弹性布局 FlexPanel | 调整主轴、间距及子项伸缩，对照容器变窄前后的结果。 |
| grid | 栅格 Row 与 Col | 定义列跨度、间隔和响应式布局，说明与 Avalonia Grid 的选型。 |
| masonry | 瀑布流 Masonry | 用不同高度的卡片检查列分配与宽度变化。 |
| space | 间距 Space | 为连续控件设置一致的间距，比较方向和换行条件。 |
| splitter | 分割面板 Splitter | 设置面板尺寸约束并拖动分隔线，同时复核把手方向与面板排列。 |

### C3 导航（navigation）

| slug | 页名 | 读者任务 |
| --- | --- | --- |
| breadcrumb | 面包屑 Breadcrumb | 构造层级路径，将可返回节点与当前位置区分。 |
| button-spinner | 步进按钮 ButtonSpinner | 处理增减操作，区分步进输入外壳与数值校验逻辑。 |
| combo-box | 组合框 ComboBox | 绑定候选值，观察编辑文本、打开列表和选择之间的变化。 |
| dropdown-button | 下拉按钮 DropdownButton | 配置菜单、定位和选项命令，辨认与 SplitButton 的操作差异。 |
| menu | 菜单 Menu | 为同一动作构建普通菜单与上下文菜单，说明触发位置和关闭后焦点。 |
| nav-menu | 导航菜单 NavMenu | 从树形数据生成多级条目，分别管理展开路径和选中路径。 |
| pagination | 分页 Pagination | 改变页码或每页条数，观察列表查询参数。 |
| steps | 步骤 Steps | 表达当前、完成和异常步骤，页面内容与当前步骤同步。 |
| tab-control | 标签页 TabControl | 从数据创建内容页，处理选择、动态增删和关闭后选择。 |
| tab-strip | 标签栏 TabStrip | 单独使用条带管理选择，对比自主管理内容与 TabControl 托管内容。 |

### C4 数据输入（data-entry）

| slug | 页名 | 读者任务 |
| --- | --- | --- |
| auto-complete | 自动完成 AutoComplete | 根据输入提供候选，观察文本与确认项的差异。 |
| cascader | 级联选择 Cascader | 从多级数据选择路径，区分局部展开和最终值。 |
| check-box | 复选框 CheckBox | 绑定多选集合，演示全选、半选和禁用。 |
| color-picker | 颜色选择 ColorPicker | 启用可选包并选择颜色，说明输出与展示格式。 |
| date-picker | 日期与范围 DatePicker | 区分预览、确认和取消，演示范围值和文化格式。 |
| date-viewer | 日期面板 DateViewer | 在页面内放置单日期或范围面板，比较独立面板与弹层输入。 |
| form | 表单 Form | 绑定字段、验证输入，提交时定位错误，修正后重新提交。 |
| line-edit | 文本输入 LineEdit | 录入文本，设置提示、装饰内容和验证反馈。 |
| mentions | 提及输入 Mentions | 输入触发字符，选择候选并核对最终文本。 |
| numeric-up-down | 数值输入 NumericUpDown | 设置范围和步长，区分编辑文本与有效数值。 |
| otp-line-edit | 分格输入 OtpLineEdit | 键入或粘贴验证码，核对长度约束、焦点移动和过滤。 |
| radio-button | 单选 RadioButton | 绑定排他选项和当前值，比较选项按钮形态。 |
| rate | 评分 Rate | 设置分值与步进，比较只读显示与用户改分。 |
| search-edit | 搜索输入 SearchEdit | 输入、执行和清除搜索，说明触发搜索的时机。 |
| select | 选择器 Select | 指定项与值映射、筛选与选择；按展开状态记录键盘和焦点。 |
| slider | 滑块 Slider | 设置范围和刻度，检查方向变化对输入的影响。 |
| time-picker | 时间选择 TimePicker | 设置格式、步进和区间，展示确认后的值。 |
| toggle-switch | 开关 ToggleSwitch | 绑定开关值，区分处理中、禁用与当前开关状态。 |
| transfer | 穿梭选择 Transfer | 在两侧移动目标项，核对源集合与已选择键。 |
| tree-select | 树选择 TreeSelect | 从树中选值；解释子树展开、过滤与最终选择的关系。 |
| upload | 上传 Upload | 接入上传处理，演示进度、失败与重试，并明确文件传输归属。 |

### C5 数据展示（data-display）

| slug | 页名 | 读者任务 |
| --- | --- | --- |
| avatar | 头像 Avatar | 显示图片、文字与组合头像，处理缺图场景。 |
| badge | 徽标 Badge | 在目标上显示计数、溢出及独立状态。 |
| calendar | 日历 Calendar | 在日历上呈现内容，区分浏览月份和选中日期。 |
| card | 卡片 Card | 组合标题、内容、操作与加载状态。 |
| carousel | 轮播 Carousel | 切换内容并核对自动和手动切换的条件。 |
| collapse | 折叠面板 Collapse | 管理多个区段的展开，区分单开与多开。 |
| data-grid | 数据表格 DataGrid | 启用可选包，绑定列与行；从基础表进入选择、排序、编辑和滚动专题。 |
| descriptions | 描述列表 Descriptions | 为只读字段排版，检查窄宽度、标题和值的对齐。 |
| empty | 空状态 Empty | 对无数据、无搜索结果给出不同提示和后续操作。 |
| expander | 展开区 Expander | 将一个详情区与展开状态绑定，辨认和面板组的差异。 |
| group-box | 分组框 GroupBox | 将相关输入归组，展示标题与内容间的布局。 |
| image-previewer | 图片预览 ImagePreviewer | 打开图片组，切换、缩放与关闭；说明图像加载失败的反馈。 |
| info-flyout | 信息浮层 InfoFlyout | 选择触发方式和位置，对照 Tooltip 与带操作的浮层。 |
| list-box | 选择列表 ListBox | 模板化条目并绑定选择，区分禁用项与无选择。 |
| list-view | 列表视图 ListView | 展示行数据、分组、展开与分页，检查实际计数单位。 |
| qr-code | 二维码 QRCode | 提供数据，展示生成、失效和刷新场景。 |
| segmented | 分段选择 Segmented | 将紧凑选项与当前视图绑定，验证切换结果。 |
| statistic | 统计数值 Statistic | 设置数值格式、单位与变化，说明输入类型。 |
| tag | 标签 Tag | 表达分类或状态，并处理可关闭标签的集合变更。 |
| timeline | 时间线 Timeline | 以顺序、对齐、节点状态展示事件记录。 |
| tooltip | 工具提示 Tooltip | 为目标补充说明，检查指针或键盘触发、放置与关闭。 |
| tour | 引导 Tour | 把步骤关联到实际目标，完成或中止一次引导。 |
| tree-view | 树视图 TreeView | 绑定父子数据、选中与展开，观察节点模板和层级变化。 |

### C6 反馈（feedback）

| slug | 页名 | 读者任务 |
| --- | --- | --- |
| alert | 警告条 Alert | 在内容流中提示问题，配置说明、动作与关闭行为。 |
| drawer | 抽屉 Drawer | 局部／根宿主中编辑内容；分专题解释推叠和底部拖动关闭。 |
| message | 轻提示 Message | 在正确的宿主显示短反馈，更新或关闭后核对内容。 |
| modal | 对话框 Dialog 与 MessageBox | 选 Overlay 或独立窗口，处理确认、取消与异步关闭。 |
| notification | 通知 Notification | 在指定区域显示通知，配置持续时间、关闭与交互。 |
| popup-confirm | 气泡确认 PopupConfirm | 紧邻触发控件确认或取消，核对焦点返回和命令执行。 |
| progress-bar | 进度 ProgressBar | 表达确定与不确定进度，比较线形、分段、环形与仪表盘。 |
| result | 结果 Result | 为操作结果给出标题、描述和可执行的下一步。 |
| skeleton | 骨架占位 Skeleton | 在加载期间保留布局，切换为真实内容。 |
| spin | 加载提示 Spin | 对区域标记加载，解释指示器及内容遮罩的实际行为。 |
| watermark | 水印 Watermark | 为内容设置重复标记，检查层叠和可读性。 |

### C7 其他（other）与 C8 窗口（window）

| 分类／slug | 页名 | 读者任务 |
| --- | --- | --- |
| other / adorner-layer | 装饰层与焦点提示 | 识别焦点边框和覆盖范围，说明应用可用入口及内部对象边界。 |
| other / border-beam | 流动边框 BorderBeam | 为内容设置边框动效，保留尺寸、圆角和内容交互。 |
| other / popup | 弹层 Popup 与 Flyout | 选择宿主、锚点和关闭策略，核对嵌套弹层命中。 |
| window / window | 桌面窗口 Window | 启动窗口、选择装饰方案，运行原生窗口示例。 |
| window / window-title-bar | 标题栏 WindowTitleBar | 定制标题内容，保留拖动区、窗口命令和各平台行为。 |

### C9 从源码与 Gallery 补入的家族和专题

| 归属与目标路径（相对语言目录） | 必写内容与验证 |
| --- | --- |
| `reference/controls/split-view/overview.md`；`reference/controls/scroll-viewer/overview.md` | SplitView 的 pane 展开与内容区域，和 Splitter 的选型；ScrollViewer 的 viewport、extent、嵌套滚动及边界交接。SplitView 源码声明 Browser 不受支持，使用桌面例。 |
| `reference/controls/text-effects/overview.md`；`reference/controls/marquee-label/overview.md` | Gallery 的 TextEffects，结合 TextReveal、TextShimmer、TextMorph；滚动长文本另给 MarqueeLabel。动效说明应有静止时的可读文本。 |
| C1/button 及 C4/radio-button 的“相关类型” | 核对 IconButton、ToggleIconButton、HyperLinkButton、OptionButton 和 OptionButtonGroup 的真实声明。需要独立行为时给专题页，由主文链接。 |
| C5/image-previewer 与 H2/resources | 图片加载、缓存／失败占位按[图像加载架构](../../architecture/systems/image-loading/overview.md)说明；在应用级例子交代请求与资源释放。 |
| C5/data-grid 下 `columns`、`sorting-and-selection`、`editing`、`grouping-and-scrolling` 四个专题 | 使用同一份行数据，分别验证列生成、排序选择、提交／取消编辑、分组和冻结列滚动。H6/data-workbench 引用专题。 |
| C6/modal 下 `hosts`、`async-close`；C6/drawer 下 `local-host`、`drag-to-close` | 桌面窗口与 Overlay 分别说明。异步关闭保留错误反馈；Drawer 的局部区域要看得出宿主边界，拖动案例复核滚动与关闭条件。 |
| H6/splash-to-window、H4/customize-theme 与 H9/design-token | 吸收 Gallery 的 Splash、CustomizeTheme、Palette 页面。Gallery 的 Overview 和 Community 作为导航资源。 |
| H7/create-custom-atomui-control、H9/packages | 共享抽象的扩展示例包含 AbstractEllipsis 的消费边界。可选 Extras 列启用入口和实际发布资产；以具体公共类型、项目引用为依据分配页面。 |

**目录交叉核对。** C1–C8 分别覆盖 6、5、10、21、23、11、3、2 项，共 81 项。Gallery 将 DateViewer、ComboBox 等按其演示位置分组，手册以稳定家族为入口，并在任务相关分类交叉链接。C9 消化 Gallery／源码补项。执行盘点时，目标提交新增的可实例化控件或公共服务按“独立页／家族成员／跨控件指南／扩展契约”指定唯一落点。该盘点以冻结提交为界。

## 4. 打样与生产批次

以下角色是交付责任，实际人员可兼任。**当前状态均为计划项**。每个控件组可独立交编辑审阅，只有承诺了在线交互的页面依赖相应案例快照。

| 任务 | 依赖与负责角色 | 产物 | 关闭条件 |
| --- | --- | --- | --- |
| P0 库存冻结 | 技术编辑，输入为规范列出的四个仓库基线 | 逐页清单、旧 TOC 与文章映射、术语表、发布环境实际版本段 | 294 个旧 Markdown 每个有目标或历史归档理由，所有 81 个家族及 C9 补项有负责人；图片区分复用、重拍或随旧版保留。 |
| P1 信息架构与首次接入 | P0；主编、应用作者 | H0、H1、H2 初稿；可执行最小桌面工程；一组目录节点 | 从空项目复现窗口和一次状态变化；另一位读者从已有项目接入。首页、深链与回链在候选阅读器打开。 |
| P2-B Button 样章 | P0 与 H1 最小项目；控件作者、案例维护者 | C1/button，含基本用法、颜色和视觉强度、加载、部件及一个在线案例候选 | 核对当前公共 API、Gallery 与案例依赖。若目标为 6.3.2，先更新或重做案例并验证；若保留 6.1.2，标出差异。案例按 P6 签收。 |
| P2-D Drawer 样章 | P1、当前 Drawer 与原 Gallery 场景；桌面控件作者 | C6/drawer、局部宿主和底部拖动专题、桌面操作步骤 | 能分辨宿主、拖动起点、滚动区域和关闭条件。本地功能可独立签收；有 Browser 对等证据才为该场景加在线预览。 |
| P2-G DataGrid 样章 | P1、可选包、实际行数据；数据控件作者 | C5/data-grid、四个专题和 H6/data-workbench 的共享数据 | 可选包启用后运行，编辑提交／取消和排序结果可观察，各专题引用同一数据模型。 |
| P3 控件批量写作 | 三种样章的模板经技术和编辑复核；对应控件作者 | C1–C9 的全部剩余主文和专题，按组进站 | 每一行有最小例和对应的任务结果，复杂输入、弹层和窗口含条件适用的键盘／宿主结论。跨组 API 统一链接。 |
| P4 应用指南 | P1；主题、本地化、平台及应用作者 | H4、H5、H6、H8，复用 P2 的数据与案例 | 完成局部主题、换语言、表单校验及平台验收路径；可选宿主或辅助技术按实际证据标识。 |
| P5 扩展、参考、迁移 | P0、对应源码与公开参考版本；包作者、版本维护者 | H7、H9、H10，四个旧空页均有实际内容 | 第三方控件、图标、字体、语言包分别有消费验证；旧命令有可运行替代；公开参考与本地源码版本差异可见。 |
| P6 示例与媒体验收 | 某页候选稿及匹配案例源；示例维护者、CMS 维护者 | 原生截图／可重现项目，或 Showcase 已验证的案例包与读回结果 | 清单记录 locator、依赖、宿主和实际观察。公开查询可用、源码与图一致、运行可交互；降级时保留可完成任务的静态路径。 |
| P7 发布前读者走查 | 已进站的候选稿、目录和对应 P6 状态；技术编辑 | 三条阅读路线、迁移映射、导航和媒体检查结果 | 核对每页有可解析目标、无空稿和无主旧路径。分别走通新用户、已有用户、包作者三条完整路径，修复问题后复查受影响页。 |
| P8 公开读回 | 候选签收与实际发布授权；发布维护者 | 指定版本／语言的活动快照，带版本的 API 和案例清单 | 匿名从首页进入正文、查类型成员、完成在线样例与静态回退；未发布的页或案例单列检查结果。 |

**里程碑顺序。** 先固定库存与一次真实接入，再完成三篇不同类型的样章，以样章决定全书粒度。P4 和 P5 中具备独立输入的稿件可与控件写作并行。P6 随已定稿的案例进行；窗口与静态配图页可以先完成。最后合批检查导航和版本化发布。现阶段尚无每篇稿的改写量及各案例构建耗时；完成打样后按实际工时、复用比例和待建案例数估算，不按 Markdown 文件数推算工期。

**原生验收按需领取。** H8 或 C8 声明系统特定能力时，分别由 P6-WIN（Windows 窗口／输入）、P6-MAC（macOS 标题栏／窗口）、P6-LINUX（文稿指定 X11 或 Wayland 环境）验证该项，保留宿主、系统和实际现象。已有同版本、同场景证据可复用。单一系统的通过只覆盖其对应声明。Browser 交互按 P6 独立取证。

## 5. 旧手册迁移与地址保留

优先保留有外链的旧路径。文件名大小写按 Git 树核对。对于改名、拆页和合并，在旧入口保留通往新操作的文字和路径，或在阅读器已验证具体重定向后迁移。旧版本快照按自身历史事实呈现。以下对照覆盖全部 53 个旧控件目录。

| 旧 `reference/controls/` 下的目录 | 写作处置和新归属 |
| --- | --- |
| `alert`、`avatar`、`badge`、`breadcrumb`、`button`、`button-spinner`、`calendar`、`card`、`carousel`、`check-box`、`collapse` | 同 slug 的 C1–C6 主页；重写不匹配的概述，以新属性与典型任务重新核对截图。 |
| `date-picker`、`drawer`、`dropdown-button`、`empty`、`group-box`、`image-previewer`、`info-flyout`、`line-edit`、`list-box`、`menu`、`message`、`notification` | 同 slug 迁入对应主页。原 menu 中的导航树数据与展开路径指向 C3/nav-menu。 |
| `pagination`、`popup-confirm`、`progress-bar`、`radio-button`、`rate`、`result`、`segmented`、`separator`、`skeleton`、`slider`、`split-button` | 同 slug 保留读者意图，重新核对状态、行为和变体。 |
| `statistic`、`steps`、`tab-control`、`tag`、`time-picker`、`timeline`、`toggle-switch`、`tooltip`、`tree-view`、`watermark` | 同 slug 保留入口，分别用本控件的真实动作替换错配介绍与效果图。 |
| `box-panel`、`combobox`、`description`、`dialog` | 旧 BoxPanel 例按布局意图重写为 C2/flex-panel 或 space，验证布局等价。后三项分别导向 C3/combo-box、C5/descriptions、C6/modal。沿用用户熟悉的 Dialog 搜索词。 |
| `icons`、`loading-indicator`、`number-up-down`、`palette`、`qrcode` | 分别落到 C1/icon、C6/spin、C4/numeric-up-down、H4/H9 的颜色和令牌参考、C5/qr-code。旧名称登记作检索词；每个历史示例按实际行为重写。 |

旧的 `index.md`、`getting-started.md` 与专题页逐文件映射到上表的家族，保留有独立用户任务的专题。历史代码块中的 `UseOSSControls`、旧包名、旧字体注册及旧属性必须按新基线重新定位。首个应用保留“按钮改变进度”的可见终点，更新项目和启动手续。概念与平台页重新核对桌面、Browser 与独立 Mobile 仓库边界。旧版发布日志保留历史条目，另加 6.x 导航。四个空页按 H3、H7 和 H9 补齐内容。配图按引用反查：显示原生宿主、已失效属性或过时视觉的图片优先重拍；与新说明一致的图片可以复用。

## 6. 每批验收与维护

| 检查对象 | 怎么查 | 可以签收的证据 |
| --- | --- | --- |
| 文案和导航 | 按写作规范逐页检查标题、首段、任务、下一步；解析 docs-nav 并走真实阅读器 | 所有目标有正文，编辑底稿有归属；旧链接可到达正确任务。双重标题、目录误入代码、窄屏表格等问题有复查记录。 |
| 代码和 UI | 还原所标包版本，运行对应工程；对照源码、模板和 Gallery 完成文章步骤 | 片段有上下文，默认值与视觉值区分，点击／键盘／取消／错误时的真实结果与文稿一致。 |
| 主题和部件 | 用该页声明的主题与作用域，应用专用 Style 并观察目标；更换局部设置再看相邻控件 | 值命中正确部件和范围；示例只使用公共契约；截图的主题、宿主及状态有归属。 |
| 在线与降级 | 先查源 catalog，再查 Showcase 公开描述符；验证亮暗预览、源码开关与实际运行步骤；离页后再打开 | 版本、key、源码与预期行为可对应；失效场景仍可用本地项目或图文完成。当前 Button_Basic 需先解决目标版本与公开可用性。 |
| 发布与检索 | 用真实版本列表读取 TOC、文章和语言；通过页面入口和深链打开，查询类型名和旧名；核对 API 文档的源提交 | 记录手册快照／源版本、目标文章路径、案例与 API 版本。在授权的候选环境验证反馈入口，不向生产提交虚构反馈。 |
| 后续维护 | 框架增改公共 API、Token、语义部件、取值包、宿主或 Gallery 案例时，由版本维护者反查相应页和示例 | 在同一清单登记影响范围、替代用法、是否重拍或重发案例，已发布结论以实际读回为准。 |

首个可领取任务是 P0，已有基线和旧目录可以直接消费。首批样章选择 Button、Drawer、DataGrid，是为了分别校准基础控件、宿主相关交互和复杂可选包的篇幅与验收成本。研究阶段的公开读回记录见规范第七节；当前手册与 API 可读、单个案例暂不可用的状态只影响相应验收项。
