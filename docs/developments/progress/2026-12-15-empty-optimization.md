# Empty 桌面控件优化与验收

2026-12-15，方案汇报后用户回复「我同意」（`call_275723d01789469b940f8fcae686d290`），授权破坏性调整及从本地
`release/6.0` 的 `883785c8b` 创建 `optimize/Empty` 和工作树 `/Users/chinboy/.codex/worktrees/optimize-Empty/AtomUI`。
分支于 16:25 创建。审查后用户授权本地提交、线性合入 `release/6.0`，并在主线验证通过后删除该分支和工作树。

## 审查后的契约修正

桌面默认模板没有标题区域，但共享基类还供自定义模板和派生控件使用。`Title`、`TitleTemplate` 和两项
StyledProperty 注册保持原接口，保留 `DependsOn` 及标题变更触发重新测量的行为。桌面 `Empty` 沿用
`SizeType.Middle`，只将默认插画设为 `Default`。Ant Design 中号高度仍取 `ControlHeightLG`，大号描述上边距仍取
`UniformlyMarginXS`。默认尺寸和各档取值分别验证。

下文保留首轮优化的复现、性能、截图和发布证据。首轮默认值为 Large，首轮性能数据和 NativeAOT 产物不代表审查后的版本。
审查后复验单独记录在文末。

## 设计和原版复现

参考本地 `/Users/chinboy/Projects/ReferenceProjects/ant-design` 的 6.7.0 标签中 Empty 的默认插画、描述和尺寸，
以及本地 `/Users/chinboy/Projects/ReferenceProjects/Avalonia` 的 12.2.1 标签中 ContentPresenter 的空内容状态。
对照本仓库的 Result 和 Alert。公开变化和迁移方式集中在 [Empty 变更记录](../../controls/desktop/data-display/empty/changelog.md)。

在 macOS arm64、.NET 10、Release 下使用相同的临时 AtomUI 窗口。原版状态验证器在多来源冲突处因
`ApplicationException` 中止，描述可见性查找的是过期节点类型。修订后的验证器检查真实内容呈现器和来源清空结果。

| 原始操作 | 原版或中间结果 | 首轮优化结果 |
| --- | --- | --- |
| 空构造、显式清空、再清除本地值 | 无默认插画，图和描述同时清空后仍高 99 DIP | 当时默认选用 Large，图高 100 DIP，两者清空时高 0，清除本地值后恢复 |
| 自定义 Image、显式双来源冲突 | 自定义图片没有 image 标记，冲突类型不匹配 | 两个图片节点共享专用样式，显式冲突抛出 InvalidOperationException |
| Ant Design 中号，标准和紧凑 | 74 / 64.75 DIP | 40 / 35 DIP，DataGrid 标准空态总高由 99 变为 65 DIP |
| 移除模板并切换来源 | 旧 SVG 被写入，旧配色订阅仍在 | 放开旧节点，释放订阅，恢复模板后使用最新输入 |
| owner 存活时替换模板并回收旧内容 | 首轮实现有 2/5 个旧对象存活 | 最终 0/5 个存活 |

原版基础检查 12 项有 9 项未满足目标，最终 12/12。堆分析定位到旧 SVG 的条件样式通过
`PropertyEqualsActivator` 订阅 Empty。尺寸分支留在 owner，两个图片节点直接绑定同一个 `ImageKind`。
没有新增公开类型或绑定适配层。共享基类和桌面实现未拆分。缓存沿用既有 32 项上限，39 次色值变化后可恢复原图，未引入新缓存。

## 功能和主题

复用 [Gallery 的变种定义](../../../tools/performances/AtomUI.GalleryPerformance/DesignLanguageVariants.cs)。
逐组核对实际语言、样式、明暗与密度，对两种预设分别检查 Large、Middle、Small，核对 SVG 颜色、显示区域、文字与页脚。
原版和首轮优化版本执行相同的 1,275 项检查，8 个 Ant Design 中号高度差异均已消除。

| 设计语言 | 样式 | 变种数 | 预设与尺寸场景 |
| --- | --- | ---: | ---: |
| Ant Design | Default | 4 | 24/24 |
| PrimeNG | Aura、Lara、Nora | 12 | 72/72 |
| Shadcn | Vega、Nova、Maia、Lyra、Mira、Luma、Sera、Rhea | 32 | 192/192 |

- 在 420 × 260 DIP 窗口内分别对 Default、Simple、ListBox、ListView、TreeView、CascaderView 和 DataGrid 进行两次同实例摘挂。
  检查图源、节点身份、插画与描述边界。检查五个数据宿主从空到非空再清空，以及 ComboBox 打开、关闭与重开。六个宿主均能只显示一个自定义纯文字空态。
- 边界检查 31/31，补充检查 29/29。覆盖六对来源互斥、路径与内联切换、离树换肤、模板缺少 SVG、调色板暂缺和恢复、
  图像及页脚数据模板、空字符串、长文换行、焦点、Enter 与鼠标各一次激活。8 次跨语言切换共 8 次 SVG 写入，每次最多一次。
- 主题检查 70/70，含局部深色、PrimeNG 彩色主色、Shadcn Zinc。六项专属和六项直接消费的全局 Token 分别覆盖后渲染均有变化，
  作用域外实例保持原图，清除后恢复。离屏渲染以控件面积为分母，通道差大于 8 的变化像素均超过 0.5%。
- Gallery 路由检查 16/16。三轮从概览进入 Empty、物化全部 6 张卡片的 9 个实例、进入语义预览再返回。旧页面、卡片、控件存活 0/9。
  核对 AXAML 的生成样式和 Setter，图片 48 DIP、预览 60 DIP、粗体描述及 16 DIP 页脚间距实际命中，无代码定制回退。
  en-US、zh-CN、zh-TW、pt-BR 各 25 个资源键与枚举一致，临时语言切换测试 1/1，核对本地覆盖与清除。
- 原生窗口 `screencapture` 采样，620 × 560 DIP、缩放 2。桌面控件 DLL 摘要前缀 `213469e23b14` 与工作树一致。
  同状态、平移 1 DIP、复位的像素差为 0、11,635、0。三种语言的 9 个关键帧含返回首态，45/45 项状态与像素检查通过，已查看代表画面。
  48 组采用实际窗口控件状态、布局与 SVG 颜色检查，原生像素抽样单独计数。

## 性能对照

`python3 scripts/verification/test.py check --id performance-empty --configuration Release -- python3 scripts/verification/performance/verify_empty.py` 通过。
复用 paired.py，按三份生产程序集的原始源码和候选源码分别构建。相同宿主在每个场景每批创建 20 份，五轮交替配对，记录从创建到首次布局的批次耗时和当前线程分配。组合场景包含 6 个 Empty。
表中正数为改后增加。场景已经同步到真实 Footer 和显式纯文字，默认插画和中号尺寸按各自版本契约呈现。

| 场景 | 原版 KiB/份 | 改后 KiB/份 | 中位差 B/份 |
| --- | ---: | ---: | ---: |
| DefaultPreset | 210.15 | 210.21 | +61.2 |
| Simple.Small | 139.80 | 139.62 | −192 |
| Simple.Middle | 138.65 | 138.47 | −192.8 |
| Simple.Large | 139.16 | 138.91 | −256 |
| ImagePath | 292.23 | 292.32 | +88 |
| ImageSource | 105.58 | 105.73 | +152 |
| NoDescription | 195.15 | 194.90 | −256 |
| DescriptionOnly | 76.23 | 74.93 | −1,328 |
| GalleryShape | 1,372.67 | 1,371.46 | −1,240 |

单实例视觉节点数保持 8，无描述 7，组合场景 59。首轮模板增加的约 4 KiB 分配经合并尺寸分支和改用直接模板绑定去除。
三个小幅增加项最多约 0.14%。耗时专项中组合场景中位数从 179.01 增至 212.34 ms，五对均慢。为排除构建与负载影响，
在发布结束后使用保留的原版三份产物和相同的当前宿主重新配对，组合场景从 216.03 变为 204.28 ms，五对中四对快，
变化小于该组较大的中位绝对偏差 28.11 ms。内联 SVG 批次分别为 10.59 → 11.22 ms 和 13.96 → 15.28 ms，
复测三对慢且差值低于波动。没有稳定的整体耗时结论，不宣称提速。

## 发布与清理

Gallery 的 `PublishToLocal.ps1` 在 osx-arm64 发布 NativeAOT 并通过产物校验。ReactiveUI 和 ReactiveUI.Avalonia 各有 IL2104、IL3053 警告。
单独运行中间目录的原生程序缺少 libSkiaSharp，改用完整发布目录后按工作树路径验证启动，主程序摘要前缀为 `9f0ecc99d0d8`。
按完整路径连接自动化返回 `Invalid app`，按本地调试规范停止发布版页面操作。页面和视觉证据来自 Release 测试宿主。
未验证 Windows、Browser 或独立 Mobile 仓库，未运行全仓回归。

临时驱动、语言测试、堆转储、截图、专用发布副本和采样产物已清理，测试窗口和发布进程均已停止。
保留现有性能场景的修订、专项登记和验证工具路由自测，无新增常驻控件用例。成员审计覆盖
`src/AtomUI.Controls/Empty` 和 `src/AtomUI.Desktop.Controls/Empty` 的 6 个文件、2 个控件，6 项问题降至 0。

## 首轮清理后模块检查

`python3 scripts/verification/test.py run --scope iterate --configuration Release` 显式限定到两个 Empty 控件目录、Ant Design 的 Empty 规则、
Empty Gallery 页面、性能工具的 Empty 场景目录、`verify_empty.py`、`test-policy.json` 和 `test_policy_contracts.py`。
首轮清理后模块检查 933/933、验证工具自测 204/204、反射边界检查 3/3 通过。

## 审查后复验

原候选版本的两个临时测试分别检出共享标题属性缺失和尺寸默认为 `Large`。恢复后 `Temporary.EmptyTitleContract`
5/5 通过。编译的 AXAML 自定义控件模板通过 `TemplateBinding` 读取标题和数据模板，验证初始内容、运行时更新、
更换模板和清除属性。默认桌面模板仍无标题区域，两个标题属性变化均使控件重新测量。
同一驱动对实际启用的三种设计语言遍历 48 组样式、明暗和密度，逐组验证 Default 和 Simple 的默认中号、
显式小号和大号以及清除尺寸后的回退。Ant Design 标准密度中号为 40 DIP，紧凑密度为 35 DIP。

此次修正没有改动模板资产、语言规则、注册生成器或反射路径。清理临时 AXAML 与测试后，在 Release 下复核两个控件目录、
Gallery 的 Empty 页面、现有性能套件与反射边界。配对性能结果及模块测试数以工作树的
`.artifacts/verification/specialist.json` 与 `.artifacts/verification/latest.json` 为准。首轮原生截图和 NativeAOT 发布未重复执行。
