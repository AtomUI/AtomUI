# AtomUI 编程手册写作规范与内容构成

供手册作者、示例作者和技术审阅者使用。设计基线为 2026-12-06，首版面向使用 AtomUI 6.x 开发 Avalonia 桌面应用的简体中文读者。读者应当能从空项目启动一个窗口，按任务选控件，解释一次状态变化，查到精确成员，并完成一次有依据的版本迁移。逐章产出和旧文迁移见[配套写作计划](../plans/2026-12-06-programming-manual-content-plan.md)。

## 一、七个文档站给出的编辑依据

阅读范围包含指定入口和下列具名页面。各站的页面结构是观察结果；注明“作者指南”的来源才是该站明确提出的写作要求。以下取舍针对 Avalonia、AXAML 和 DocsKit 的实际条件。

| 项目 | 阅读时看到的编辑选择 | AtomUI 作者如何使用 |
| --- | --- | --- |
| HeroUI | 简介语气简短，先用一句话说控件能完成的动作，接着用有名称的状态代替长篇形容。快速开始给出接入顺序。Button 将用法、变体、交互状态、样式参考和 API 分层；Modal 用 Anatomy 展示复合结构，名称与分部件参考对应。 | 简单控件先给最短用法。复杂控件在第一个示例附近画出读者能定制的区域，图中编号与 Semantic PART 表逐项对应。结构图只画公开契约。 [入门](https://heroui.com/en/docs/react/getting-started) · [快速开始](https://heroui.com/en/docs/react/getting-started/quick-start) · [Button](https://heroui.com/en/docs/react/components/button) · [Modal](https://heroui.com/en/docs/react/components/modal) |
| Material UI | 用法页用动词标题引出短示例，参考页则用精确的类型和条件句描述行为。独立 API 页从导入进入名称、类型、默认值与继承关系，并可回到示例。定制指南从单个实例走向可复用组件和全局主题。贡献指南说明 API 来自类型声明，并由编辑审阅文案。 | 页面回答“怎样用、何时生效”。详尽签名交给有版本的 API Reference，手册保留默认行为和组合约束。定制建议先说明影响一个实例、一种控件还是整个作用域。 [入口](https://mui.com/material-ui/getting-started/) · [Button 示例](https://mui.com/material-ui/react-button/) · [Button API](https://mui.com/material-ui/api/button/) · [定制指南](https://mui.com/material-ui/customization/how-to-customize/) · [贡献指南](https://github.com/mui/material-ui/blob/master/CONTRIBUTING.md#contributing-to-the-documentation) |
| Ant Design | 标题常是用户在做的选择，开头用一句话界定何时选它；细节用紧凑的例名和表格组织。总览以用途分组。Button 和 Modal 先写使用时机，再列例子、API、语义区域与 Token，成员表给出版本。产品文案规范强调读者能采取的行动和用词一致。 | 控件首段给出选型理由和相邻选项。将部件名、版本、应用范围写入可查询的表。版本列来自 AtomUI 自身的变更记录。 [组件索引](https://ant.design/components/overview/) · [Button](https://ant.design/components/button/) · [Modal](https://ant.design/components/modal/) · [文案原则](https://ant.design/docs/spec/copywriting/) |
| shadcn/ui | 短导语后很快出现可复制代码，具体变体直接用名字作小标题。Button 的安装和用法可独立复制。Data Table 把依赖、列定义、基础表格和后续功能串成一条可停在中途的路线。主题页用语义名解释颜色实际用于哪些位置。 | 对 DataGrid、Form 等提供一个累积案例，每个小节在上一步的可运行状态上增加一种能力。展示同一份数据和源码文件名。普通控件复用安装页，补上本控件专属的包或入口。 [入口](https://ui.shadcn.com/docs) · [Button](https://ui.shadcn.com/docs/components/button) · [Data Table](https://ui.shadcn.com/docs/components/data-table) · [主题](https://ui.shadcn.com/docs/theming) |
| PrimeNG | 常以一句话写“设置哪个属性会出现什么行为”，紧跟实例。安装步骤以显示一个 Button 验证接入。Select 从最小数据集走到筛选、模板、无效状态，按弹层关闭、打开和过滤输入分别列出键盘效果。Table 将选择、排序、分页、滚动拆成可独立查阅的小节。 | 入门有可见终点。组合控件按“起始状态／输入／焦点与值的结果”描述交互，涵盖鼠标以外的使用者。键盘行为、自动化名称和辅助技术结论须在 AtomUI 上取证。 [安装](https://primeng.dev/installation) · [Select](https://primeng.dev/select) · [Table](https://primeng.dev/table) · [无障碍指南](https://primeng.dev/guides/accessibility) |
| Angular | 教程直接说读者接下来要改什么，指南在代码旁边解释机制和例外。首页分别引导读教程和读概念。交互课每步要求读者修改一处并观察预览。Inputs 指南先交代前置知识，再解释默认值、必填、变换和双向绑定；API 独立记录签名。作者指南要求主动语态、有含义的链接和可构建代码。 | 为首次接入、已有 Avalonia 项目和查 API 的人设置不同入口。教学步骤用“改哪个文件、改什么、看到什么”，概念页解释原因和边界。教程可在本地工程中完成。 [首页](https://angular.dev/) · [组件练习](https://angular.dev/tutorials/learn-angular/1-components-in-angular) · [Inputs](https://angular.dev/guide/components/inputs) · [API](https://angular.dev/api/core/input) · [作者指南](https://github.com/angular/angular/blob/main/.agent/skills/adev-writing-guide/SKILL.md) |
| Flutter | 食谱标题是一个具体动作，步骤中先给能运行的增量，再解释它为什么有效。学习入口按经验分流。表单校验食谱从目标、依赖、步骤走到正确和错误输入的反馈，并附完整交互案例。类型参考标出构造、继承和弃用。作者指南说明链接文本与按语义断行。 | 单项任务以一个可观察的结果结束，同时交代失败时看到什么。分步片段与完整项目相互回链，桌面系统行为用本地运行验收。中文按语义分段，链接写明动作或目的地。 [文档入口](https://docs.flutter.dev/) · [学习路线](https://docs.flutter.dev/learn) · [表单校验](https://docs.flutter.dev/cookbook/forms/validation) · [类型参考](https://api.flutter.dev/flutter/material/TextFormField-class.html) · [写作指南](https://docs.flutter.dev/contribute/docs/writing) |

## 二、读者路线与内容所有权

| 入口 | 读者带来的问题 | 应交付的内容与出口 |
| --- | --- | --- |
| 开始使用 | 我第一次使用 AtomUI，或要接入已有 Avalonia 应用 | 版本、包、启动、最小窗口、单次交互、故障定位。终点是读者本机运行的项目，再进入控件或主题。 |
| 理解框架 | 谁持有状态？资源从哪里来？为什么弹层表现不同？ | 用一个小例子解释属性与绑定、命令和事件、资源作用域、控件与设计语言、宿主。链接到对应操作指南。 |
| 控件目录 | 该选哪个控件？默认怎样工作？怎样定制？ | 按任务分类，显示中文名称和精确类型名，支持用户从旧名称找到新页。家族页解释选择，成员细节链接 API。 |
| 主题与国际化 | 改全局主色、单个区域或视觉部件分别用什么入口？ | 设计语言、具名主题、明暗与密度、Token、作用域、Semantic PART、动效、字体、图标、语言与布局方向。 |
| 实战指南 | 如何完成一项跨控件工作？ | 以表单提交、数据工作台、弹层编辑、窗口启动等为题，给出完整运行路径。依赖的控件知识回链到各主页。 |
| 扩展与交付 | 怎样写可复用控件、主题或语言包？怎样测试及裁剪发布？ | 应用作者与包作者分别进入对应指南。公开契约与失败原因进手册，编译器内部实现留在框架工程文档。 |
| 参考、升级与诊断 | 某签名、包、版本差异、错误怎样查？ | 包与注册入口、平台矩阵、类型参考、术语、迁移和症状索引。链接到目标版本的 API、发布记录或已验证源码。 |

手册正文由 AtomUIProgrammingBible 维护，独立在线案例由 AtomUIManualExamples 维护。AtomUI 仓库的控件文档、AXAML、C# 声明和 Gallery 提供设计意图与可复核行为。DocsKit 提供版本化阅读和 API Reference，Showcase 提供已发布案例的预览与运行。读者文档直接描述操作与结果，调研经过和签收记录保存在计划或编辑台账。

## 三、文案与导航

1. 标题使读者能预测点进去会做什么，例如“在抽屉中编辑记录”“为当前区域切换主题”。控件主页用“按钮 Button”一类可检索标题。导航名可短，正文标题要能独立识别。
2. 首段写适用对象、动作和可见结果。前置条件只列本页实际消费的包、宿主、配置和知识。普通控件页用一个接入链接代替重复安装 .NET、Avalonia 的步骤。
3. 默认使用简体中文，直接写“安装”“绑定”“按 Esc”“打开‘查看源码’”。术语首次出现给出中文含义和精确英文名。类型、成员、包名、命令、路径使用行内代码，保留大小写。UI 文案使用读者所选语言中实际可见的名称。
4. 一段回答一个问题，一步只有一个主要动作。依赖顺序用编号，平级选择用项目符号，映射或默认值用表格。正文用完整短句，删去“非常强大”“显而易见”和祝贺式填充。警示只用于具体后果，紧接恢复步骤。
5. 行为描述须包含条件。写“在底部抽屉上启用拖动关闭，再向下拖动手柄”，并给出能够观察的结果。键盘表同时写明焦点起点。区分空值、缺省值、主题提供的值、绑定的回写时机和用户显式设置。
6. 同一中文概念全书用同一名称。将“设计语言”与“界面语言”、“输入验证”与“发布验证”、“手册版本”与“NuGet 版本”分开命名。平台支持写明宿主和已验证范围。数字、性能结论、弃用时间及发布状态都附版本依据。
7. 链接文本包含目标主题。相邻比较只在读者要做选择时出现，如 Dialog 的两种宿主。长文以稳定的主题小节划分，需要独立引用的深入案例拆为专题页。图、代码、提示和表格都应在紧邻的文字中说明读法。
8. 首页提供首次接入、已有项目、选控件、升级四条短路径。每页末尾指向实际下一步或关联 API。避免以“高级”“更多”“基础示例 2”作为唯一的导航信息。图片、代码围栏或嵌入失败时，正文仍交代做什么及预期结果。

## 四、页面模板与示范

| 文种 | 标题与章节顺序 | 完稿判据 |
| --- | --- | --- |
| 入门教程 | 目标和最终效果 → 环境与依赖 → 文件树 → 分步修改 → 运行与观察 → 常见失败 → 下一任务 | 从声明的空模板或已有工程起点可以走通。不看截图也能判断成功。 |
| 概念解释 | 待解释的问题 → 最小场景 → 机制和作用域 → 改一个条件后的结果 → 指南 | 用一对场景解释差异，如应用级主色及局部控件覆盖。术语与源代码可对应。 |
| 单项操作／食谱 | 目标 → 初始状态与数据 → 分步改动 → 成功和失败结果 → 完整项目 | 每段代码有落点，示例中的命令、绑定对象和数据均能找到。 |
| 控件主页 | 用途与选型 → 接入与最小例 → 常用任务 → 交互与状态 → 定制 → 常用成员 → 相关页面 | 基础用法可独立重现。按需加入数据模板、键盘和焦点、宿主差异、长列表、异常和空态。 |
| API 与配置参考 | 所属包、命名空间、宿主、版本 → 声明 → 成员或配置表 → 限制与关联示例 | 成员表逐行核对源码；继承、新增、弃用及样式默认值各有依据。详尽类型树交给版本对应的参考站。 |
| 迁移／排错 | 受影响版本与人群／可识别症状 → 原因 → 旧写法及新写法／修复 → 回验 | 读者能判断自己是否受影响，能用一个动作验证恢复。记录数据或行为有差异的情况。 |
| 分类入口 | 这组控件解决什么 → 按意图选择的表 → 家族差异 → 控件页链接 | 每个目录项有有效目的地。另有技术名称和旧名索引。 |

**控件作者表单**（底稿字段）。记录读者任务、目标版本、包、AXAML 前缀、公共类型和命名空间、默认状态、关键动作、结果、可选限制、示例来源和验收方式。可选字段包含关联事件、绑定方向、键盘和焦点、自动化名称、Token、Semantic PART、平台、变更版本。根据本页实际能力生成段落，空字段留在底稿。

**API 表写法示例**。以下是 Drawer 的摘录。登记值来自公共属性注册，页中另列主题或宿主产生的有效行为。 [Drawer 源码](../../../src/AtomUI.Desktop.Controls/Drawer/Drawer.cs)

| 成员 | 类型 | 注册默认值 | 在什么情况下使用 |
| --- | --- | --- | --- |
| `IsOpen` | `bool` | `false`，默认双向绑定 | 把抽屉的打开状态与视图模型同步。读者应能观察到关闭操作回写。 |
| `Placement` | `DrawerPlacement` | `Right` | 指定抽屉从哪一侧展开。演示底部操作时显式设置 `Bottom`。 |
| `OpenOn` | `Control?` | `null` | 指定承载抽屉的局部控件。截图应包含目标区域边界。 |

**用户页样稿片段**。下面的正文可放在“按钮 Button”的基本用法小节。该片段假定窗口已通过 `xmlns:atom="https://atomui.net"` 引入控件。

> 在编辑表单底部放置“保存”和“取消”。将主要操作设为实心，其余操作沿用主题默认外观。
>
> ```xml
> <StackPanel Orientation="Horizontal" Spacing="8">
>     <atom:Button Color="Primary" Variant="Solid" Content="保存" />
>     <atom:Button Content="取消" />
> </StackPanel>
> ```
>
> 运行后，“保存”显示为主色实心按钮。把焦点移到两个按钮上，观察焦点边框。此例只演示操作层级，提交行为在表单示例中接入命令。

该例的颜色与视觉强度来自 Button 的公共属性。展示内容区域的单独定制时，使用生成的 `ButtonContentStyle`，在 AXAML 中声明 Setter，注明目标类型与生效范围。读者可从 Gallery 找到完整选择器。 [Button 声明](../../../src/AtomUI.Desktop.Controls/Buttons/Button.cs) · [部件声明](../../../src/AtomUI.Desktop.Controls/Buttons/Button.SemanticParts.cs) · [Gallery 用例](../../../controlgallery/AtomUIGallery/ShowCases/General/Button/Views/ButtonShowCase.axaml)

## 五、AtomUI 技术内容的取证规则

| 写什么 | 首选核对入口 | 应写入读者页的区别 |
| --- | --- | --- |
| 安装和启动 | [版本配置](../../../build/Versions.props)、[目标框架](../../../build/ProjectDefaults.props)、[桌面 Gallery 配置](../../../controlgallery/AtomUIGallery.Desktop/GalleryApplication.cs)、[设计语言包指南](../../guides/theming/design-language-packages.md) | 本次源码为 AtomUI 6.3.2、Avalonia 12.2.1。区分开发目标框架、发布包目标框架及读者选用的 TFM。说明桌面控件包、对应的设计语言取值包、启动登记及选择。 |
| 类型和默认值 | 公共 CLR 包装、Avalonia 属性注册与 AddOwner、元数据覆盖、控件主题 Setter、对应 Gallery 示例 | 按公开 .NET 名、AXAML 名和所属包核对。默认元数据与主题实际外观有差异时解释两者。事件写触发时机、可取消性和对绑定的影响。 |
| 主题、动效与部件 | [主题指南](../../guides/theming/customization.md)、[主题系统](../../architecture/systems/theming/overview.md)、[Semantic PART 契约](../../architecture/systems/theming/semantic-parts.md) | 先说明修改对象和作用域。区分共享 Token、控件取到的有效值、控件专属 Token、公开属性、专用部件 Style。默认色值须标注设计语言、主题及状态。 |
| 数据和交互 | [筛选](../../guides/control-infrastructure/filtering.md)、[异步加载](../../guides/control-infrastructure/async-loading.md)、公开事件和数据契约、原 Gallery 页面 | 标明初始数据、谁持有选择、取消或重试的结果，以及加载／错误／空结果的区别。涉及滚动、焦点、弹层和拖动时保留原容器、约束与位置。 |
| 平台和交付 | [平台策略](../../architecture/foundations/runtime-platforms.md)、[窗口指南](../../guides/windowing/overview.md)、[AOT 与裁剪](../../architecture/foundations/aot-and-trimming.md)、[移动端边界](../../architecture/systems/mobile/overview.md) | Windows、macOS、Linux 的平台事实分列。Browser Gallery 和 WASM 示例证明相应浏览器场景。原生窗口、系统装饰等给出桌面运行方式。移动端入口导向其项目。 |
| 兼容与迁移 | [中文变更日志](../../../CHANGELOG.zh-CN.md)、[版本迁移索引](../../releases/overview.md)、目标版本对应的源文件与示例 | 记录适用版本、旧写法、替代方式和可见变化。例如当前桌面 Gallery 在 `UseAtomUI` 中分别调用 `UseDesktopControls()` 和 `UseAntDesign(...)`。 |
| 示范与复核 | [Gallery 组织](../../gallery/authoring/organization.md)、[项目验收标准](../../engineering/development/test-value-and-lifecycle.md) | 记录页面、SourceKey、源提交和宿主。若另行改造 Gallery，用 GalleryBase 的 ShowCasePanel 和 ShowCaseItem，整行用 IsOccupyEntireRow。手册摘录保留受演示行为所需的布局与绑定。 |

**三处容易写错的工程事实。** 局部主题的当前入口是 `ThemeConfigProvider.Config`。教程应让读者改变一个子树的配置，并观察相邻控件。DataGrid 的命名空间是 `AtomUI.Desktop.Controls`，它来自独立的 `AtomUI.Desktop.Controls.DataGrid` 包，注册入口是 `UseDesktopDataGrid()`。写“引入命名空间”时仍要交代取值包和启用步骤。Browser Gallery 使用单视图生命周期，桌面 Gallery 配置主窗口；两种宿主共用的控件行为和需要原生窗口的操作分别说明。 [局部主题源码](../../../src/AtomUI.Core/Theme/ThemeConfigProvider.cs) · [DataGrid 声明](../../../src/AtomUI.Desktop.Controls.DataGrid/DataGrid.cs) · [包注册](../../../src/AtomUI.Desktop.Controls.DataGrid/ThemeManagerBuilderExtensions.cs) · [Browser 宿主](../../../controlgallery/AtomUIGallery.Browser/BrowserGalleryApplication.cs)

**代码和媒体。** 区分完整可运行文件与插入片段。完整文件标明相对路径和起点；片段标明放在哪个元素或方法内，省略号仅用于明确标出的节选。AXAML 围栏用 `xml`，C# 用 `csharp`，命令注明 shell、目录和依赖版本。已有工程优先链接精确提交的源码。一个例子尽量改变一个变量；累积教程每一步应保持可运行。绑定示例写出 DataContext、编译绑定类型和命令来源。只在主题无法等价表达时使用项目允许的代码绑定。截图来自实际宿主，注明交互状态，为有信息量的图片写替代文本；静态图配文字描述，动图给出起止动作。原生行为按平台取证，涉及跨语言布局时覆盖相应文字方向。

**API、Token 与部件。** 常用 API 按任务分组，必要时补“允许值／绑定模式／变化版本”。事件的参数与时机单列。Token 表记录名称、类型、作用域、语义和适用状态；按选定主题给值或写“由当前设计语言计算”。部件表记录公开名称、专用 Style 类型、出现条件、目标契约与可定制项。主题结构和内部模板节点只用于解释公开行为。继承成员和枚举全集优先链接到同版本的 API Reference。遇到文档与源码冲突，追到正常入口和目标版本的实际行为，再决定正文表述。

## 六、DocsKit 稿件和 Showcase 在线案例

### 目录、标题与资源

目标手册使用 ABP Docs 布局。仓库根的 README 面向贡献者，发布根由 CMS 配置为 `src`。语言配置在 `src/docs-langs.json`，简体中文正文在 `src/zh-Hans/`，首页是 `Index.md`。目录在语言目录内的 `docs-nav.json`。当前 `docs-params.json` 为 `{}`，涉及参数替换的写法须先在目标阅读器验证。框架工程文档自己的 `overview.md` 命名约定适用于 AtomUI 仓库。

新页推荐 UTF-8、LF、简短英文 kebab-case 路径、文件开头填写 `title`；正文从导语和二级标题开始。同步器提取 front matter 的 `title`，阅读器单独显示文章标题。二至四级标题进入页内目录，其锚点按顺序产生，跨页引用优先使用稳定文章路径。不要把草拟的 front matter 字段当作站点筛选条件。正文中的多行代码和示范 Markdown 也要预览，确认围栏内的标题样式文本未混入目录。

示例文件为 `src/zh-Hans/reference/controls/button/overview.md`。

```markdown
---
title: 按钮 Button
---

在表单、工具栏或对话框中，用按钮触发一个明确的操作。

## 区分主要操作和次要操作
```

目录局部片段如下。此片段置于 `reference/controls` 的 `items` 下。子路径相对父节点解析；需要目录首页时使用 `isIndex` 并确认实际首页文件能在区分大小写的环境定位。

```json
{
  "text": "按钮 Button",
  "path": "button",
  "items": [
    { "text": "用法", "path": "overview.md" }
  ]
}
```

随正文提交相对路径图片，例如 `![底部抽屉打开后覆盖的内容区域](./images/drawer-bottom.webp)`。同步器将图片记录为快照资源，公开读取时解析访问地址。保持引用大小写与文件一致，避免链接构建机路径、带时效的图片 URL 和用户目录。文章链接按已验证阅读器路由落地；旧路径改名时保留有实质内容的兼容导航页，实测站内点击、刷新和上一页／下一页。可搜索标题和正文包含类型名、用户术语和必要旧名。现有搜索源、反馈 API、编辑和贡献者链接可供维护使用，具体展示随发布环境验证。

### 选择示例载体

| 读者要观察什么 | 作者交付 | 验收现象 |
| --- | --- | --- |
| 一行配置或属性差异 | AXAML 或 C# 片段与预期结果 | 可放进已说明的最小工程，独立读正文即可理解变化 |
| 浏览器内可复现的选择、表单、展开、排序等交互 | 正文步骤、Showcase 案例和允许公开的源码 | 精确 locator 可解析；读者可操作、查看对应文件，切走后宿主资源释放 |
| 窗口装饰、系统模态或平台输入等原生行为 | 桌面 Gallery 路径或完整项目、平台说明、必要的截图或录屏 | 在标注的桌面宿主复现，图注标明测试系统和动作 |
| 只有图像或源码就绪，或公开案例暂不可用 | 静态例、源码入口和本地操作 | 正文仍能完成任务。在线支持状态在案例发布后单独签收 |

### 可嵌入标签和版本

下面是**语法样例**，使用本地现有目录中的真实 key。把标签作为 Markdown 的独立块写入时，阅读器会尝试装载案例；放入代码围栏只会展示语法。

```html
<case-preview version="release/6.0" library="AtomUIManualExamples" key="Button_Basic" height="120" source="true" />
```

必填属性为 `version`、`library`、`key`；可选 `height` 是 120–1200 的整数，表示这一处的最小预览高度，`source` 为 `true` 或 `false`，默认 `true`。版本取案例库识别的 Git ref，分支型引用跟随该 ref 的已发布快照。普通数字手册版本、`latest`、`current`、提交 SHA、任意 iframe 地址和运行参数都不适合作为此标签的版本或属性。不要把前端组件名、旧 `product-demo` 或 `avalonia-project-preview` 写进新稿。案例作者在 `showcase-catalog-v1` 的 `catalog.json` 声明稳定 key、项目、预览尺寸和允许公开的源码；主文件必须在清单中。

阅读器路由注入 Showcase Markdown 提供器。当前 Hydrator 按出现位置创建组件并启用视口触发。进入视口后解析，已发布且运行描述符允许启动时会尝试自动启动；工具栏提供源码操作。旧设计页中“只在点击后启动”的叙述与这条手册路径不同。作者应将运行步骤写成“预览就绪后……”，提供本地入口；页面有多个较重案例时，把各自的独立任务分到专题页。解析成功、源码可读、WASM 启动和业务交互成功是四项独立结果。

### 编辑如何定位预览失败

| 观察 | 检查入口与下一步 |
| --- | --- |
| 正文能打开，标签仅显示为文本 | 查是否放在代码围栏内、是否独立成块并以 `/>` 结束，再查是不是从注入了 Showcase 扩展的阅读器打开。GitHub 源文件视图用于审稿。 |
| 案例占位出现但返回不可用 | 用同一 ref、library 和 key 查 `POST /api/public/showcase/resolve`；单例也可用公开 GET 的版本路径段。查返回体的 availability、diagnosticCode 和 runtime，依次核对库、已发布快照、条目和 CaseBundle。HTTP 200 只表示收到了查询结果。 |
| 能显示图片或源码，操作没有响应 | 核对运行描述符、启动会话和浏览器宿主能力。公开源码取自发布包的白名单，校对其入口文件与页面步骤。目标是运行已构建案例；业务交互验证单独记录。 |
| 源仓库有新文，公开页仍旧 | 查询手册公开版本与语言，再取对应 TOC 与文档。不把案例库重建当作手册同步。确认访问的是目标版本语言的活动快照。 |

### 版本化发布与核对

1. **锁定写作输入。** 登记手册 Git ref 和 commit、语言、依赖包及版本、案例库 ref 和 commit。API 列表还需其源提交。导航中写明“6.x”时，在版本说明给出实际验证的小版本。
2. **准备两类产物。** DocsKit 同步 TOC、文档、图片到指定版本／语言快照。Showcase 独立同步 catalog，构建并校验案例包（运行文件、亮暗预览、源码 JSON 和 ZIP），发布版本快照。案例 key 存在于 Git 只完成了发现。
3. **审阅候选。** 检查首页、目录、标题、文章路径、段内链接、图片、代码高亮和窄屏。对每个新 locator 检查 resolve 的 availability、预览、源码及运行描述符，进入视口后操作任务并回验。发布检查由编辑显式执行，避免将设计文档中的自动拦截视作部署事实。
4. **读回匹配版本。** 通过公开版本列表和语言列表取得可用段，TOC 与正文必须属于同一快照。API 链接通过公开参考站搜索到类型和成员；快照早于示例时给出当前源代码作为补充。发布后复查旧入口、回退阅读路径和已发布案例。
5. **保留一份证据。** 台账记录文章路径、源码提交、示例 locator、测试宿主、实际结果、日期和待办。手册稿只保留读者需要的版本、限制和链接。稿件、同步、公开可读、案例可运行各有自己的验收状态。

## 七、研究基线与复核入口

| 来源 | 本次核对的版本或定位 | 查证范围 |
| --- | --- | --- |
| AtomUI 主仓库 | 本地 `/Users/chinboy/Projects/dotnet/AtomUI`，`release/6.0@54f0bf78` | 版本配置、真实桌面启动、Button 声明与部件、Drawer 属性、Gallery、平台和升级资料。[启动配置](../../../controlgallery/AtomUIGallery.Desktop/GalleryApplication.cs) · [6.3.2 迁移说明](../../releases/6.3.2-api-changes.zh-CN.md) |
| AtomUIProgrammingBible | 本地同级仓库，`release/6.0@a4a89430` | 语言、目录、旧页面与配图。简体中文 294 个 Markdown 文件，53 个控件目录。 [手册基线](https://github.com/AtomUI/AtomUIProgrammingBible/tree/a4a894308ffb7b342df8a2c9a99cf452eeff2f06) |
| AtomUIManualExamples | 本地 `/Users/chinboy/Projects/dotnet/AtomUIManualExamples`，`release/6.0@e85af35` | catalog 仅登记 Button_Basic。其项目固定 AtomUI.Desktop.Controls 6.1.2、Avalonia.Browser 12.1.0；页内源码主要文件为 MainView.axaml。 |
| AtomIdeaCMS | 本地 `/Users/chinboy/Projects/dotnet/AtomIdeaCMS`，`develop@ddb59aa43` | 手册种子、同步与阅读器、Showcase 解析和运行、API Reference、搜索和反馈。下表路径均相对该仓库。 |

| CMS 实现定位 | 可核对的契约 |
| --- | --- |
| `sites/atomui/src/AtomUINET.DataSeeding/Assets/DocsKit/Manuals/manuals.json`、`Assets/Showcase/Libraries/libraries.json`（同一 DataSeeding 项目） | 手册根、默认文档、语言、版本发现、案例库标识和仓库地址。种子表达初始配置。 |
| `modules/docskit/src/AtomIdea.DocsKit.ManualSyncEngine/Execution/ManualSyncExecutor.cs`、`modules/docskit/src/AtomIdea.DocsKit.Public.Application/Manuals/ManualPublicAppService.cs` | TOC 遍历、标题提取、资源收集、快照切换，以及公开版本和语言筛选。 |
| `angular/modules/docskit/src/lib/public/routes.ts`、同目录 `features/manual-reader-page.component.ts`、`utils/manual-reader-view.utils.ts` | 带版本的阅读器路由、文章 path 查询、上一页／下一页及 H2–H4 页内导航。 |
| `angular/projects/AtomUINET/src/app/app.routes.ts`、`angular/modules/showcase/src/lib/public/markdown/showcase-preview-hydrator.ts`、同模块 `components/showcase-preview.component.ts` 与 `stores/showcase-preview.store.ts` | DocsKit 路由的实际注入、视口启动条件、源码切换和退出清理。 |
| `modules/showcase/src/AtomIdea.Showcase.Public.Application.Contracts/Preview/ShowcasePreviewMarkdownParser.cs`、`modules/showcase/src/AtomIdea.Showcase.Public.Application/Preview/ShowcasePreviewPublicAppService.cs` | 独立自闭合标签、属性白名单、已发布版本快照、条目及 CaseBundle 检查。 |
| `modules/docskit/src/AtomIdea.DocsKit.Public.HttpApi/ApiReference/ApiReferencePublicController.cs`、`modules/docskit/src/AtomIdea.DocsKit.Domain/Search/DocsKitSearchDocumentSource.cs`、`modules/docskit/src/AtomIdea.DocsKit.Public.HttpApi/Documents/DocumentFeedbackPublicController.cs` | API 版本、目录、类型与成员搜索，手册搜索来源及读者反馈入口。 |

**公开状态抽查（2026-12-06）**。匿名 GET 查到手册版本 `6.0-snapshot`，简体中文目录返回 302 个节点，首页可读。用种子中的 `6.0` 请求目录返回版本不存在。节点数含分类和索引，不等于 Markdown 文件数。API Reference 的 `AtomUIOSS/6.0-snapshot` 返回源提交 `da3e6a15`，与本次框架基线不同。案例查询按 `release-6.0/AtomUIManualExamples/Button_Basic` 请求，HTTP 200，但业务状态为 Unavailable，诊断 `AtomIdea.Showcase:050101`，无运行描述符。本次没有可签收的线上运行会话。 [手册版本](https://www.atomui.net/api/public/docskit/manuals/AtomUIProgrammingBible/versions) · [公开目录](https://www.atomui.net/api/public/docskit/manuals/AtomUIProgrammingBible/6.0-snapshot/zh-Hans/toc) · [API 版本](https://www.atomui.net/api/public/docskit/apireference/AtomUIOSS/versions) · [案例查询](https://www.atomui.net/api/public/showcase/examples/release-6.0/AtomUIManualExamples/Button_Basic)
