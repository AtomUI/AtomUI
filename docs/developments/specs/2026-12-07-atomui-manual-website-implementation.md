# AtomUI 编程手册网站技术实施方案

**正式送审稿 · 2026 年 12 月 7 日**

本方案交付一条可验证的阅读路径：读者打开 6.0 系列首页，进入「AtomUI 项目介绍」或「变更日志」，按文中的代码和步骤复现操作、查看真实运行截图，并可在提供预览的文章中操作案例。导航按已定稿的篇、章、节和顺序接入。控件归属和升级页清单由[编程手册内容方案](2026-12-07-atomui-programming-manual.md)维护。

[现状与目标](#现状与目标) · [文章与版本](#文章与版本) · [在线示例](#在线示例) · [截图来源](#截图来源) · [发布与恢复](#发布与恢复) · [实施与验收](#实施与验收)

## 现状与目标

```mermaid
flowchart LR
    M["手册文章、导航与配图"] --> D["DocsKit 版本与语言快照"]
    D --> R["手册阅读器"]
    E["ManualExamples 源码"] --> B["Showcase 构建与校验"]
    B --> P["案例快照：预览、源码与运行入口"]
    P --> R
    T["按文章需求搭建的临时 Demo"] --> C["脚本驱动、截图、压缩为 WebP"]
    C --> I["文章目录下的 images/"]
    I --> M
```

| 系统 | 已核对的能力 | 首版要交付的结果 |
| --- | --- | --- |
| AtomUIProgrammingBible | 官方手册仓库采用 DocsKit 的 ABP Docs 布局，正文根为 `src`。简体中文有 `Index.md`、`docs-nav.json` 和 `docs-params.json`，已有一级 `changelog` 路径。 | 首页直达项目介绍和变更日志，目录与内容方案逐项对齐，文章、图片及旧入口可公开读回。 |
| AtomIdeaCMS / DocsKit | 同步器遍历目录，读取 Markdown、标题和相对图片，按手册版本与语言激活快照。阅读器支持按文章 path 直接打开。 | 发布 6.0 系列的中文活动快照，并给读者提供稳定链接。 |
| AtomUI.ManualExamples | 官方 `release/6.0@6f044fb9` 的 `catalog.json` 仅登记 `Button_Basic`。独立 Browser 工程引用 AtomUI 6.1.2 和 Avalonia.Browser 12.1.0。 | 按需承载试讲、验证、截图和在线演示。正式稿可以仅发布正文、关键代码与交付图。 |
| AtomIdeaCMS / Showcase | 已有 catalog 同步、构建任务、案例包、版本快照、公开解析、运行会话及阅读器嵌入能力。 | 复用现有服务，在候选环境走通“文章 → 案例 → 源码 → 实际交互 → 离页清理”。 |
| 桌面配图 | CMS 项目有桌面截图产线设计草案，描述了场景、就绪信号、导出和归档。 | 按本节需求在临时目录搭建 Demo，脚本驱动并截图，交付文章所用的 WebP。 |

**公开状态抽查（2026-12-07）。** 手册版本列表返回 `6.0-snapshot`。API Reference 同名版本的源码提交为 `da3e6a151bb0…`。`release/6.0 / AtomUIManualExamples / Button_Basic` 查询返回 HTTP 200，业务可用性为 `Unavailable`，诊断 `AtomIdea.Showcase:050101`，运行描述为空。该结果只能定位到“公开解析不可用”，具体原因由实施阶段检查库、版本、条目和案例包逐层确认。[手册版本](https://www.atomui.net/api/public/docskit/manuals/AtomUIProgrammingBible/versions) · [API 版本](https://www.atomui.net/api/public/docskit/apireference/AtomUIOSS/versions) · [案例查询](https://www.atomui.net/api/public/showcase/examples/release-6.0/AtomUIManualExamples/Button_Basic)

## 文章与版本

### 手册输入

| 输入 | 实施约定 |
| --- | --- |
| 版本和语言 | 正文在 `AtomUIProgrammingBible/release/6.0` 持续维护。发布根为 `src`，语言登记在 `docs-langs.json`，首版发布 `zh-Hans`。 |
| 首页与导航 | `src/zh-Hans/Index.md` 提供「AtomUI 项目介绍」和「变更日志」直达链接。前者使用第 1 章同一篇正文，后者沿用 `changelog/index.md`。在 `docs-nav.json` 保留六篇正文、一级变更日志与附录，沿用内容方案的顺序、层级和短标题。 |
| 文章与图片 | 文章写明确标题，避免阅读器标题与正文一级标题重复。控件教学图放在当前文章目录的 `images/` 中，文中用 `./images/<文件名>.webp` 引用。目录项、图片引用与 Git 文件名的大小写一致。 |
| 升级页面 | 五个固定页面与每版详情各有路径。例如 `changelog/upgrade-path.md` 和 `changelog/releases/6-3-3.md`。跨版入口按数值版本升序浏览，发布索引倒序展示。首版由 Markdown 链接完成，校验区间内每个已收录版本都有可抵达的详情。 |

### 同步与读取

1. 在候选环境按手册键 `AtomUIProgrammingBible`、目标源码 ref、语言和提交同步。DocsKit 从导航收集文章与资源，成功后激活该“版本 × 语言”的快照。核查同步结果中的文档及资源错误。
2. 从公开版本与语言列表取得实际的版本段。阅读器已有 `/manual/{manualKey}/{version}/{language}` 路由，文章由 `path` 查询参数定位。CMS 种子中的 `6.0` 与当前公开的 `6.0-snapshot` 分别记录，上线时由实际已发布的版本段组装链接。
3. 以匿名访问检查目录与正文。可先读取 `GET /api/public/docskit/manuals/{key}/{version}/{language}/toc`，再使用其真实 path 读取同版本的 `documents?path=…`。在阅读器实际打开首页、项目介绍、变更日志和一个深链，刷新后应回到相同文章。
4. API 链接按独立的 API Reference 已发布版本和源提交校验。遇到参考版本早于文章的成员，先提供该成员的发行源码链接，待对应 API 快照发布后补齐入口。文章发布记录登记手册和所用 API 版本，选用在线案例的文章另登记对应案例身份。

## 在线示例

### 源码与产物

| 环节 | 技术约定 |
| --- | --- |
| 示例工程 | 浏览器例沿用 `entries/` 下的独立可执行工程，以自身 `.csproj` 和锁定依赖还原、构建。需要共享演示源码时可使用 AtomUI.ManualExamples；仅用于文章取图的桌面 Demo 在系统临时目录创建。 |
| 案例登记 | 根 `catalog.json` 使用 `showcase-catalog-v1`，库键为 `AtomUIManualExamples`。每项提供稳定 key、工程路径、预览尺寸、公开源码文件清单和主文件。主文件应包含在清单中。 |
| 构建与发布 | Showcase 同步指定 ref 的 catalog，构建任务固定源提交、catalog 快照及 Builder。首例按项目执行锁定还原与 Release 发布。案例包包含 runtime、亮暗预览、`source.json` 和 `source.zip`。构建、校验及发布交接成功后，源码版本的当前案例快照更新。 |
| 版本选择 | 文章选用在线预览时引用相应源码版本的已发布快照。需要固定交互版本的个别文章可引用已登记的发行标签。历史升级说明以正式手册快照、产品版本及文中的迁移步骤供查阅。 |

**预览打样（选用时）。** 已有 `Button_Basic` 展示五种按钮外观。仓库校验脚本仍要求旧的 `schemaVersion`、`productKey` 等字段，实际 catalog 使用 `schema`、`libraryKey` 和 `entries`。先校齐脚本与 CMS 接受的契约，再用选定的 6.x 稳定包验证工程。基础外观保留原 key。若新增“点击后更新状态”的独立任务，分配新 key 并将文章指向实际演示。校验脚本差异与线上不可用分别取证。[现有案例目录](https://github.com/AtomUI/AtomUI.ManualExamples/blob/6f044fb9e2bb3ec8c83e89506e5b9cfb62cdbeb6/catalog.json) · [示例工程](https://github.com/AtomUI/AtomUI.ManualExamples/blob/6f044fb9e2bb3ec8c83e89506e5b9cfb62cdbeb6/entries/controls/button/basic/AtomUI.ManualExamples.Controls.Button.Basic.csproj) · [校验脚本](https://github.com/AtomUI/AtomUI.ManualExamples/blob/6f044fb9e2bb3ec8c83e89506e5b9cfb62cdbeb6/scripts/verify-repository.sh)

### 示例管理

**默认交付。** 本地运行、试讲或截图用的演示可以在验收后结束，不必为正式手册登记 catalog、发布 CaseBundle 或长期交付完整工程。按下文的教学截图流程把最终 WebP 放入文章的 `images/`。关键代码与操作步骤随文章保存。仅当页面决定提供在线操作时才执行上述案例登记、构建和发布流程。

案例 key 标识一项可独立学习的任务。同一任务可以被多个小节引用。一个任务的初始、错误、成功等状态由同一工程准备，截图场景用该工程内部的名称标记。章节编号、截图状态和产品小版本分别由导航、场景和发布记录维护。下表是首批拟用的管理实例，新增 key 待交付时登记。

| 案例 | 初始状态与操作 | 复用位置 |
| --- | --- | --- |
| `Button_Basic`（已有） | 查看五种按钮外观。更新依赖时保留原条目的演示目的。 | 9.1 基础外观。 |
| `Button_SaveCommand`（拟建） | 初始保存次数为 0，点击后变为 1。选定另一设计语言后再次点击，变为 2。亮暗、设计语言的受控截图均可来自此工程。 | 9.1 讲命令，24.2–24.3 讲启用和切换设计语言。 |
| `Order_Edit`（拟建） | 选中固定订单，在局部 Drawer 里编辑名称。可准备打开、字段校验失败、保存完成三个状态，并提供恢复初始数据的操作。 | 16.2 讲校验、22.5 讲宿主、31.3 讲保存与取消。各页给出自己的起点和动作。 |

**在线条目的维护位置。** 工程与公开文件清单在示例仓库登记，参与演示的 AXAML、绑定命令和示例数据应可随主文件找到。选用在线预览的文章保存案例引用；截图来源随手册交付图记录。要查某个 key 影响哪些页面，直接在手册仓库检索 `case-preview` 中的该 key。结束线上演示时，先查仍在提供的手册版本中对该 key 的引用，将相关页面改为代码、步骤与手册自有图片，或换成可用的新入口。同步后从实际页面读回，确认无失效预览、下载链接或依赖案例包的图片，再停用案例。

**更新范围。** 改正文措辞只重新同步文章。改演示逻辑、UI 文案、依赖或主题时，重建受影响条目、复验引用它的操作并重拍受影响的状态图；多个条目消费同一数据或资源时，连同实际依赖它的条目一起检查。对仍提供在线操作的文章，发布记录同时记录案例源提交和已发布快照。同一张案例封面随案例包复用，具有教学含义的状态图随文章版本保留。

### 文章嵌入

作者为可选在线预览在 Markdown 中放置独立、自闭合的 `case-preview` 块。下例使用已登记 key 演示语法，可用性以该版本公开查询和实际运行结果为准。

```html
<case-preview version="release/6.0" library="AtomUIManualExamples" key="Button_Basic" height="120" source="true" />
```

必填属性是 `version`、`library`、`key`。可选 `height` 取 120–1200 的整数，表示这一处预览的最小高度。`source` 默认为 `true`。版本填写案例库识别的源码 ref。阅读器从服务端描述取得实际产物路径。正文提供关键代码、运行步骤与预期结果。读者需要查看仍在维护的演示时，再附相应源码链接。

### 运行与故障定位

| 读者看到的现象 | 实际链路及检查 |
| --- | --- |
| 标签成为普通文字 | 确认位于 Markdown 独立块、语法完整且不在代码围栏内，再查阅读器路由是否注入 Showcase Markdown 扩展。 |
| 预览卡片不可用 | 用 `POST /api/public/showcase/resolve` 或 `GET /api/public/showcase/examples/{versionSegment}/{libraryKey}/{entryKey}` 查询同一标识。检查库、版本 ref、已发布快照、条目与 CaseBundle。读取业务状态与诊断码。 |
| 封面可见，无法操作 | 当前手册路径在预览进入视口后解析，具备 `runtime.canLaunch` 时尝试自动启动。检查 `POST /api/public/showcase/launch` 和运行会话、实际 frame 就绪状态，然后验证示例中的动作。 |
| 源码与演示不符 | 从当前快照取公开源码描述及下载包，核对主文件、白名单、源提交与实际构建工程。读者看到的片段须能在相同提交找到。 |
| 换页后残留旧示例 | 在同一阅读器内切换文章、返回并重新操作。核查组件销毁、视口监听解除和运行 frame 的释放。 |

## 截图来源

**控件用法的默认图源是按文章需求搭建的临时 Demo。** 一张图说明一个可观察的状态，例如 Drawer 只覆盖右侧详情区。普通控件内容可以从真实渲染帧取图；系统标题栏、独立 Popup 或多个窗口的相对位置，要在文章声明的桌面系统上运行，并截取包含相应窗口的区域。

**在线预览封面**仍由 Showcase Builder 对 Browser 应用取亮、暗两张 WebP，放入案例包的 `preview/`。文章教学图走下面的独立流程，即使该文章没有在线预览也可以交稿。

### 教学截图操作

1. **定画面。** 写清要说明的用法、操作和预期结果。例如“在右侧详情区打开 Drawer，左侧订单列表仍可见”。据此决定宿主、窗口尺寸和取图范围。
2. **搭临时 Demo。** 在系统临时目录使用目标 AtomUI 版本和真实主题，放入必要控件、固定样本数据和最小交互。保留与用法有关的容器尺寸、滚动区或弹层宿主。同一控件的几个状态可共用这个 Demo。
3. **脚本驱动并截图。** 通过公开 API、命令或框架输入推进到目标状态，检查打开状态、选中值或错误提示等可观测结果。等字体、布局和相关动效完成后捕获画面，在临时目录保存 PNG。Drawer 示意图要同时看得到左侧列表和右侧抽屉。若状态未到达，先修正场景再取图。
4. **压缩并入稿。** 将选定的 PNG 转成 WebP。检查压缩后文字、细线、焦点框和必要窗口边界是否清晰，把通过的 WebP 复制到手册文章目录下的 `images/`，正文写相对路径和说明图意的替代文本。
5. **收尾。** 在文章预览中确认图片可读、路径和大小写正确，再关掉 Demo，清理临时工程、驱动、原始 PNG 和中间产物。正式文档只保留交付 WebP 和正文中的引用。

**Drawer 示例。** 以下命令在系统临时工作目录执行，`drawer-local-open.png` 为上一步取得的实际截图，`article_dir` 指向正在撰写的 Drawer 文章所在目录。文字和细边框较多时可用无损 WebP。

```sh
cwebp -lossless drawer-local-open.png -o drawer-local-open.webp
mkdir -p "$article_dir/images"
cp drawer-local-open.webp "$article_dir/images/drawer-local-open.webp"
```

按现有手册布局，该图的交付位置示例为 `AtomUIProgrammingBible/src/zh-Hans/reference/controls/drawer/images/drawer-local-open.webp`。同目录文章中写：

```markdown
![抽屉覆盖右侧详情区，左侧订单列表仍可见](./images/drawer-local-open.webp)
```

需要讲多设计语言时，用同一 Demo、相同数据和视口，固定亮色，只切换 Ant Design 与 Shadcn，分别取图。图注点明比较的是设计语言。保存命令的行为由脚本检查，WebP 展示两种呈现结果。

## 发布与恢复

1. **准备候选。** 登记文章提交、语言、手册 ref、包版本、图片场景与 API 版本。有在线预览时再登记示例 ref/提交和案例 key。历史升级示例记录其自己的目标版本。
2. **按需准备示例。** 文章选用在线预览时，在候选环境同步并构建案例。纯图文页面直接进入文章同步。记录该版本的快照和案例包，确认封面、源码和实际交互可用。涉及已有已发布分支时评估快照替换对当前文章的影响。
3. **再同步文章。** DocsKit 激活候选的版本/语言快照。深链打开项目介绍、变更日志、跨版路线和引用案例的控件页，检查正文、相对图片和窄屏源码阅读。
4. **发布与读回。** 发布维护者按授权在目标环境交付对应快照，匿名从实际系列入口复验。在不打开演示的情况下走完正文步骤，核对交付图。被正式文章引用的在线案例另做真实交互读回。
5. **失败与恢复。** 按故障归属恢复相应资源。文章问题用已知可用的正文和图片版本重新同步。案例问题从匹配的示例提交重建并验证可公开解析的版本快照。分支型引用可能随重建改变，恢复后用同一文章重新验证。运行暂不可用时，正文的图文和本地步骤仍可使用。

## 实施与验收

| 次序 | 负责人及交付物 | 可观察的完成条件 |
| --- | --- | --- |
| 1　文章链路 | 手册编辑、DocsKit 维护者。首页、项目介绍与变更日志候选页 | 两个入口均能从首页一次点击进入。目录、直接访问、刷新、前后文与相对图片均指向同一版本/语言。 |
| 2　在线样例（选用时） | 示例作者、Showcase 维护者。先修 catalog 校验，再交付 Button 交互任务 | 正文中的实际 ref、库、key 可解析。两张预览正确，源码可读，点击后结果可见。切换文章后再返回仍能操作。 |
| 3　教学配图 | 文章作者按用法搭建临时 Demo，以局部 Drawer 为首例。 | 脚本到达指定状态，实际截图压缩为 WebP。文章的 `images/` 中有交付图，相对引用可读，画面能看清覆盖边界。 |
| 4　候选联验 | 编辑、技术审校与网站维护者。接入入门、Button、Drawer、DataGrid 样章及跨版入口 | 检查窄屏、文中代码、交付图、API 版本、升级页和回退路径。对选用预览的页面另验源码与交互。 |
| 5　正式交付 | 发布维护者。手册快照、文章配图，以及仍被引用的可选案例 | 从公开的 6.0 系列入口读回实页，检验文章和配图。只对仍有在线引用的页面执行第 2 项。未满足的项目按实际依赖保留待验状态。 |

**评审范围。** 正式图文页按文章、代码、截图和引用验收；选用在线演示时，加验示例构建、运行与退出后的页面行为。本文交付技术实施设计。真实构建、候选联验与上线属于实施阶段。

### 实现依据

本地 `AtomIdeaCMS develop@a8de0bf85250` 的以下文件分别定位文章、运行与截图链路。两份源码仓库使用本轮核对的官方发布分支提交，见[参考源码记录](../progress/2026-12-07-programming-manual-reference-sources.md)。

- 手册配置、同步与读取：[手册种子](../../../../AtomIdeaCMS/sites/atomui/src/AtomUINET.DataSeeding/Assets/DocsKit/Manuals/manuals.json)、[同步器](../../../../AtomIdeaCMS/modules/docskit/src/AtomIdea.DocsKit.ManualSyncEngine/Execution/ManualSyncExecutor.cs)、[阅读器路由](../../../../AtomIdeaCMS/angular/modules/docskit/src/lib/public/routes.ts)。
- 示例发现与发布：[案例库种子](../../../../AtomIdeaCMS/sites/atomui/src/AtomUINET.DataSeeding/Assets/Showcase/Libraries/libraries.json)、[catalog 解析](../../../../AtomIdeaCMS/modules/showcase/src/AtomIdea.Showcase.Worker/Catalog/ShowcaseCatalogParser.cs)、[版本快照](../../../../AtomIdeaCMS/docs/modules/showcase/publication-snapshot.md)。
- 嵌入与执行：[标签解析](../../../../AtomIdeaCMS/modules/showcase/src/AtomIdea.Showcase.Public.Application.Contracts/Preview/ShowcasePreviewMarkdownParser.cs)、[阅读器嵌入组件](../../../../AtomIdeaCMS/angular/modules/showcase/src/lib/public/markdown/showcase-preview-hydrator.ts)、[组件运行状态](../../../../AtomIdeaCMS/angular/modules/showcase/src/lib/public/stores/showcase-preview.store.ts)、[公开案例解析](../../../../AtomIdeaCMS/modules/showcase/src/AtomIdea.Showcase.Public.Application/Preview/ShowcasePreviewPublicAppService.cs)。
- 截图：[Browser 构建脚本](../../../../AtomIdeaCMS/modules/showcase/src/AtomIdea.Showcase.Worker/Builder/scripts/package-case.py)、[桌面截图产线草案](../../../../AtomIdeaCMS/docs/modules/docskit/user-manual/desktop-demo-screenshot-pipeline.md)。
