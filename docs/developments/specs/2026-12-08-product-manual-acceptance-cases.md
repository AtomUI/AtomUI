# 产品手册接入案例与平台适配

**验收案例 · 2026 年 12 月 8 日**　[内容规范](2026-12-08-product-manual-content-standard.md) · [技术交付规范](2026-12-08-product-manual-delivery-standard.md) · [四项技能设计](2026-12-08-product-manual-skills-design.md)

首个综合验收案例指定为 **《AtomUI 编程手册》**。AtomUI 和 MachGrid 是同一套规范与技能的两个使用方，前者先验收，后者可用于复用检查。下文中的目录、版本、路径、产品差异和平台源码只作用于对应案例。首轮的实际执行范围见[本地首验结果](#本地首验结果)。

## 首个案例 · AtomUI 编程手册

<a id="first-acceptance"></a>

**输入基线。** 复用已定稿的 6 篇、36 章、171 节，首页可直接到项目介绍和独立变更日志。正文在 `AtomUIProgrammingBible` 的 `release/6.0` 按 6.x 系列滚动维护。本次示范从正式发行范围选择 6.2.15 → 6.3.3。具体执行前核查当次授权的内容提交、候选目标及前一个可恢复版本。[产品内容方案](2026-12-07-atomui-programming-manual.md) · [产品网站实施方案](2026-12-07-atomui-manual-website-implementation.md)

| 阶段 | 交付与验收 |
| --- | --- |
| 定目录 | 手册主流程读入已定稿目录，比对层级、编号、标题与顺序。项目介绍、独立变更日志与附录均保留。输出与基线的对照结果即可进入定内容。 |
| 定内容、写书稿 | 取一个入门任务与代表控件页，例如从空窗口使进度值变化、在详情区打开 Drawer。交代依赖、文件位置、起点、读者动作和结果。由试读者仅凭稿件复现。 |
| 教学截图 | 给 22.5《抽屉》搭临时 Demo，脚本驱动局部宿主打开。成图保留左侧列表与右侧抽屉。压缩为 WebP，放入文章 `images/`，检查相对引用并清理临时产物。 |
| 跨版升级 | 对 6.2.15 → 6.3.3 核对 6.3.0、6.3.1、6.3.2、6.3.3 四个节点。用 Ant Design、DataGrid、Flex 和字体的实际依赖筛选迁移动作。按目标包验证工作台，并记录前一可恢复版本。[路线依据](../plans/2026-12-07-programming-manual-upgrade-pages.md) |
| 在线演示 | 专项试题为“按钮初始计数 0，点击后显示 1”。复用适用工程或另建新条目。已登记的 `Button_Basic` 演示外观，新任务的 key 待实际登记。候选文章验证封面、允许展示的源码、实际点击、离页再返回。案例缺少运行描述时记录该专项待验，正文继续按图文交付。 |
| 候选部署与验收 | 记录产品键、系列、语言、手册提交及实际候选 URL/快照。打开首页、项目介绍、控件配图和升级页，刷新深链。如本次包含在线演示，另在候选文章复验交互。 |
| 正式上线与恢复 | 在有该目标的上线授权时交付同一已验内容，记录生产入口、活动内容身份与前一可用版本。从读者入口复验，失败按对应产品和语言恢复。只有正式读回通过才登记“已上线”。候选通过和线上读回状态分别记录。 |

本案例可用于检验四项技能，并分别记录“通过、待验及原因”。其他产品是否采用 UI 示例、在线预览、相同站点和版本件数，由各自的接入资料和任务决定。

### AtomIdeaCMS 源码核对

**实现首个案例的 AtomIdeaCMS 适配时，先研究本地相关模块，再写入适配指令与验收步骤。** 本次已定位的源码基线为 `develop@7a21cc113`。实施时记录实际采用的提交，沿用户操作核对配置、实现、调用方及相应测试。区分已实现行为、设计草案和仍待目标环境验证的部分。

| 技能 | 相关模块与源码入口 | 实现时要回答的问题与验收证据 |
| --- | --- | --- |
| 手册全流程 | DocsKit [手册同步器](../../../../AtomIdeaCMS/modules/docskit/src/AtomIdea.DocsKit.ManualSyncEngine/Execution/ManualSyncExecutor.cs)、[公开手册服务](../../../../AtomIdeaCMS/modules/docskit/src/AtomIdea.DocsKit.Public.Application/Manuals/ManualPublicAppService.cs)、[阅读器](../../../../AtomIdeaCMS/angular/modules/docskit/src/lib/public/features/manual-reader-page.component.ts)，以及目标站点的种子配置和部署 runbook。 | 查清版本与语言如何选中、哪一步激活快照、文章 path 怎样进入阅读器。用同一候选提交从目录打开文章并刷新深链。涉及客户专属内容时，另核对目标站点的真实授权链及资源直链。 |
| 教学截图 | DocsKit 同步器及[公开正文资源解析](../../../../AtomIdeaCMS/modules/docskit/src/AtomIdea.DocsKit.Public.Application/Documents/DocumentPublicAppService.cs)。在线封面生成另见 [Showcase 打包脚本](../../../../AtomIdeaCMS/modules/showcase/src/AtomIdea.Showcase.Worker/Builder/scripts/package-case.py)。 | 追踪文章的 `./images/*.webp` 从仓库到读者可见图片的路径。在候选文章中核对交付图。临时 Demo 的脚本驱动和 WebP 压缩可独立完成，纯静态配图无需案例库。 |
| 跨版本升级 | Product [公开发行记录](../../../../AtomIdeaCMS/modules/product/src/AtomIdea.Product.Public.Application/ReleaseInfos/ProductReleasePublicAppService.cs)与 DocsKit [版本化 API 参考](../../../../AtomIdeaCMS/modules/docskit/src/AtomIdea.DocsKit.Public.Application/ApiReference/ApiReferencePublicAppService.cs)。 | 核对产品、发行渠道与站点可见记录的关系，区分产品发行版本、手册版本段和 API 文档版本。单版迁移动作回到产品发行制品和变更资料取证。用一个起止区间核对升级页链接及历史版本。 |
| 在线演示 | Showcase 的 [catalog 解析](../../../../AtomIdeaCMS/modules/showcase/src/AtomIdea.Showcase.Worker/Catalog/ShowcaseCatalogParser.cs)、[源码同步](../../../../AtomIdeaCMS/modules/showcase/src/AtomIdea.Showcase.Worker/Execution/ShowcaseSourceSyncExecutor.cs)、[构建](../../../../AtomIdeaCMS/modules/showcase/src/AtomIdea.Showcase.Worker/Execution/ShowcaseBuildExecutor.cs)、[快照发布](../../../../AtomIdeaCMS/modules/showcase/src/AtomIdea.Showcase.Admin.Application/Publication/ShowcaseDeliveryPublisher.cs)、[公开解析](../../../../AtomIdeaCMS/modules/showcase/src/AtomIdea.Showcase.Public.Application/Preview/ShowcasePreviewPublicAppService.cs)、[运行会话](../../../../AtomIdeaCMS/modules/showcase/src/AtomIdea.Showcase.Public.Application/Preview/ShowcaseLaunchPublicAppService.cs)及阅读器的[嵌入组件](../../../../AtomIdeaCMS/angular/modules/showcase/src/lib/public/markdown/showcase-preview-hydrator.ts)。 | 从案例 key 追到产物、嵌入块与文章中的运行实例。查清哪个动作会替换活动快照，以及缺版本、缺条目或缺案例包时公开端返回什么。候选验收分别观察封面、允许公开的源码、实际交互和离页释放。 |

核对结论随对应 skill 的平台适配参考记录源码提交、入口和验证结果。静态检查可以证明文章引用或标签格式正确。关于公开可读、客户权限和案例可运行的结论，分别用相应身份与环境的实际读回取证。平台实现变化时只复查受影响链路。

**本案例的在线嵌入。** 当前阅读器支持独立的 `case-preview` 块，按库、源 ref 与 key 解析案例。以下为拟用 key 的语法示范，交付时以实际已登记、可启动的条目验收。

```html
<case-preview version="release/6.0" library="AtomUIManualExamples" key="Button_SaveCommand" source="true" />
```

### 本地首验结果

2026-12-08，在 DevSkills 工作树实现三项新技能并扩展发布说明技能。使用临时项目级安装副本与合成订单，按已定稿的 6 篇、36 章、171 节核对。以下结果分别记录本地可运行证据和正式环境待验项。

| 项目 | 已观察的结果 |
| --- | --- |
| 发现与调用 | 四项均通过 `skills-ref validate` 和静态资源检查。Codex CLI 在项目作用域发现四项，显式调用与四类自然请求均读到相应 skill。代码事实核查和简单计算未调用这四项，单版 Changelog 仍进入发布说明技能。Claude Code 注册了四个命令；模型调用遇到登录错误或超时，未签收该客户端的生成结果。 |
| 手册主流程 | 生成 22.5《抽屉》样稿，包含 `IsOpen` 回写和 `OpenOn` 局部宿主。目录基线逐项一致。本机候选页面可从首页到达项目介绍、变更日志、升级页与配图。模拟候选缺图得到 404，切回前一制品后图片内容摘要一致。 |
| 教学配图 | 在真实 Avalonia Browser / Skia 画面中打开右侧 Drawer。视口 980 × 540，宿主左界为 230，正文左界为 616；检查画面时左侧订单列表与右侧编辑区域同时可见。临时验收文章通过 `./images/drawer-local-open.webp` 读入 10,272 字节的无损 WebP。关闭状态的反例未覆盖已验图。 |
| 跨版本 | 路线含 6.3.0、6.3.1、6.3.2、6.3.3 四个节点。6.2.15 基线与迁移后的 6.3.3 消费程序均在本地 Headless / Skia 运行，显示三笔订单，首行 `ORD-1001` 可见。窗口从 700 拉宽至 800，表格宽度同步变化，程序使用 Alibaba Sans。另查数值版本排序及只有摘要的 6.0.5。 |
| 在线演示 | 本地 Release WebAssembly 工程、catalog 与文章嵌入块通过原 CMS 的目录和 Markdown 解析代码匹配。源码 JSON 与 ZIP 和白名单一致。Chromium 内从本机文章进入实际运行的 frame，点击保存计数从 0 到 1，离页再进入可重新操作。CMS 预编译测试中与 catalog、嵌入标记及公开解析相关的 14 项通过。 |
| 待验 | 本机直接调用 Builder 的批量截图未在两分钟内产出首图，已结束该次捕获；按浏览器真实帧就绪后分别取得两张不同的亮暗 WebP。目标 Builder 构建发布与真实站点文章嵌入仍需候选环境验证。匿名读回已有手册成功，既有 `Button_Basic` 返回 HTTP 200、业务 `Unavailable`、无运行描述。本轮未进行线上写入或正式发布。 |

## 后续案例 · MachGrid

### 案例边界

选择 **AtomUI.MachGrid 商业桌面表格**。可选取有本地标签及归档包可查的 **1.0.0-alpha.3 预览**做完整演练设计。目标是在产品指定的正式站点提供一部明确标注“预览”的开发手册。候选地址、生产映射、手册仓库归属与访问策略由产品及站点负责人在接入时确认。下文的页面和产物为拟议交付，不是已部署记录。

**已核对的产品事实。** 商业控件的公开类型为 `AtomUI.MachGrid.DataGrid`。本地 Gallery 的 BasicGrid 有初始化、设置列和按行键接入数据的实例。运行需要产品许可或试用，试用时有水印。alpha.3 的本地归档主包对应提交 `fb7b3c586cd7`，其 NuGet 元数据声明 AtomUI 桌面控件依赖 6.3.0、AtomUI.License 依赖 1.0.4。该归档记录用于本次取证，部署时另核对读者实际取得的制品。产品功能许可与站点文章能否匿名阅读分别确认。[产品说明](../../../../AtomUI.MachGrid/README.nuget.md) · [技术概览](../../../../AtomUI.MachGrid/docs/overview.md) · [BasicGrid 示例](../../../../AtomUI.MachGrid/controlgallery/AtomUI.MachGrid.Gallery/ShowCases/BasicGrid/Views/BasicGridShowCase.axaml.cs)

### 端到端走查

| 阶段 | MachGrid 的具体交付 | 负责人如何判定可以往下走 |
| --- | --- | --- |
| 1. 定范围 | 服务于首次集成商业表格的桌面应用团队。用合成订单做案例，记录预览版本、包获取渠道、试用或许可条件、哪些页面与下载可公开。 | 核对包的实际身份及能力。待确认的客户专属资源单列。 |
| 2. 定目录 | 提交短标题目录和每项能力的归属。首页可直达项目介绍、首张表格与升级。 | 产品负责人审定目录。后续写作比对这份基线。 |
| 3. 定内容 | 先做《首张表格》《冻结列》和《跨版本升级》三张章节说明，下面给出实际输入、输出与验证。 | 审稿人知道在哪个宿主、对哪份数据、以什么现象判断完成。 |
| 4. 写稿与配图 | 主流程交付关键代码与样本行。截图技能把冻结列的真实运行图放入文章的 `images/`。升级技能交付 alpha.1 → alpha.3 的影响清单。 | 在带有效试用或授权的消费程序复现表格。图清晰、源码可定位，升级资料可反查。正式稿即使没有在线 Demo 也能阅读。 |
| 5. 候选部署 | 假设选择已有 DocsKit 站点接入新产品：登记独立手册键、内容根、语言、预览版本和访问策略，提交同一候选稿给候选环境。若需站点程序发版，则交给其部署 runbook。 | 取得候选 URL、手册键、预览版本、语言和内容提交/快照，并核对这些值互相匹配。 |
| 6. 候选验收 | 从候选首页进入《首张表格》，刷新《冻结列》深链并打开图片，从发行日志到达升级路线。按实际策略验证公开页与任何确实受限的资源。 | 编辑和技术负责人签收这次候选。受限交付须有符合目标权益的访问证据。公开部分可独立验收。 |
| 7. 正式上线 | 在已有授权的产品、站点和预览渠道内，部署同一制品或从同一提交同步。若同步会立即公开，提交同步前核对目标。再接入产品页导航。 | 留下正式 URL、当前公开内容标识、发布时间、前一良好版本或首次撤回入口。 |
| 8. 生产读回与恢复 | 从正式产品页按真实读者身份重走首次接入、图片与升级入口。若发现错版或缺图，按产品/版本/语言恢复之前的有效内容。首次发布可撤回新导航并恢复旧入口。 | 读回内容和权限正确才登记“已上线”。发生恢复时记录“已恢复”及实际复验结果。 |

**可选交互路线。** 若希望读者在《冻结列》页亲自横向滚动，先确认 MachGrid 在目标 Browser 宿主中能运行，且试用授权及素材分发范围允许该种展示。条件成立时，由在线演示技能为该产品独立库键创建或复用案例，以实际滚动和左列保持可见为验收点。当前取证针对桌面产品，以上述 WebP 和正文即可独立走到上线。网页交互另行验证后再嵌入。

### 目录与章节样例

下面是供后续 MachGrid 接入时审阅的目录示意。是否定稿由该产品负责人决定。

| 篇或入口 | 短标题示例 |
| --- | --- |
| 入门 | 项目概览、获取与许可、首张表格 |
| 数据与交互 | 行与列、冻结列、选择、排序、筛选、编辑 |
| 扩展与交付 | 主题、诊断、发布与裁剪 |
| 变更日志 | 发布记录、跨版本升级、手册修订 |

| 页面 | 起点与写法 | 可观察的验收点 |
| --- | --- | --- |
| **首张表格** · 拟用 `get-started/first-grid.md` | 已有能运行的 Avalonia 桌面工程与试用或产品许可。根据目标包登记控件及设计语言取值包，用 `SetColumns` 配置订单号、客户和金额列，用 `SetItems` 传入三笔合成订单及其稳定行键。 | 从干净消费工程还原、编译、启动，显示三行订单及预定列，能找到 `ORD-1001`。试用环境如实保留水印。 |
| **冻结列** · 拟用 `controls/frozen-columns.md` | 沿用同一数据，用 `DataGridColumnPlacement.LeftFrozen` 将订单号固定在左侧，限定视口，横向滚动至金额列。脚本确认已横向滚动，待画面稳定后截图。 | 左侧仍见订单号，右侧金额列已滚入。同一画面可读。交付 `controls/images/frozen-order-column.webp`，正文引用 `./images/frozen-order-column.webp`。临时 Demo 在图文核对后清理。 |
| **跨版本升级** · 拟用 `changelog/upgrade-path.md` | 演练明确选预览渠道。从 `1.0.0-alpha.1` 升到 `alpha.3`，读全 `alpha.2` 和 `alpha.3`。alpha.2 的日志涉及 License 1.0.2 及包发现，alpha.3 涉及 License 1.0.4 及相关 CI Lease 说明。在目标包上一次完成依赖对齐。 | 检查实际解析的包和运行时许可行为，重开原订单页并操作冻结列。只有 CI 构建或测试确实消费许可凭据时才加入对应配置步骤。恢复时使用原依赖配置和既有可运行产物。[产品变更日志](../../../../AtomUI.MachGrid/CHANGELOG.md) |

**一处真实的取证分歧。** 源码 CHANGELOG 把升级到 AtomUI 6.3.0 的主题架构列入 `Unreleased`，而本地 alpha.3 标签的项目配置和归档主包已声明 6.3.0。因此可以记录“该归档包的依赖是 6.3.0”。要写“公开渠道从哪一版开始如此”，还需核对向读者分发的相应制品。同理，手册路径以拟案列出，实际 DocsKit 配置需取得该产品自己的注册信息。[依赖配置](../../../../AtomUI.MachGrid/build/Version.props) · [包版本配置](../../../../AtomUI.MachGrid/Directory.Packages.props)

**部署走查的证据。** 交付记录用实际值填写产品、渠道、语言、候选 URL 与提交、生产 URL 与活动内容标识、前一可用内容及读回结果。以相同候选再次上线时先读活动标识，已生效就直接验证。候选提交已变化则重新验受影响范围。若有客户专属页，分别验证读者权限以及图片或下载直链。现有 CMS 的公开文档端点支持匿名访问，客户资料在已验证的受保护入口交付。[DocsKit 公开接口](../../../../AtomIdeaCMS/modules/docskit/src/AtomIdea.DocsKit.Public.HttpApi/Documents/DocumentPublicController.cs) · [站点部署手册](../../../../AtomIdeaCMS/docs/deployment/runbook.md)

## 复用检查

首验结果记入 AtomUI 案例的执行记录。后续若开展 MachGrid 验收，使用它自己的读者任务、预览版本、商业访问策略、示例及发布入口，复用同一套规范。两者的取证记录与上线状态分别维护。
