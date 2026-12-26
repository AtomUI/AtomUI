# 按改动影响选择验证

本文定义 AtomUI 日常验证入口、影响选择规则和结果有效性。Bug 修复采用“精确复现 → 模块迭代 → 测试去留与清理 → 最终模块验证”；
不能把 `dotnet test AtomUI.slnx` 当作默认或完整测试清单。测试项目由仓库实际 `.csproj` 发现，不依赖解决方案是否收录。

测试是否长期保留及 Bug 修复完成条件由[单元测试与验收规范](../development/test-value-and-lifecycle.md)定义。
常驻资源专项按[资源生命周期与泄漏测试规范](../development/resource-lifecycle-testing.md)单独选测、核对覆盖并记录结论。
普通模块验证和全量回归的成功记录仅证明其中实际执行的范围。
临时复现测试验证完成后默认删除，最终模块验证认证清理后的工作树；缺少有效证据、测试处置或清理不能宣称修复完成。
全量仅在用户明确要求或发版时运行，不是每次修复的默认收尾步骤。

## 日常入口

在仓库根目录使用 Python 3.9+；工具仅使用标准库。测试与构建沿用仓库 .NET SDK 和现有 VSTest/xUnit。

```bash
# 查看本地暂存、未暂存、新增、删除和重命名输入对应的计划
python3 scripts/verification/test.py plan

# Bug 修复开发过程：必须显式限制到缺陷模块，可重复传入 --path
python3 scripts/verification/test.py run --scope iterate \
  --path src/AtomUI.Desktop.Controls/Popup

# 全量回归：仅在用户明确要求或发版时运行；Bug 修复与普通改动只验证所修改的模块
scripts/run-full-regression.sh

# 分支/CI affected 比较：必须显式提供比较基线
python3 scripts/verification/test.py run --scope change --base origin/main

# 需要额外验证时只追加，不替换自动选择的测试
python3 scripts/verification/test.py run --scope iterate \
  --path src/AtomUI.Desktop.Controls/ListView \
  --include-test 'tests/AtomUI.Controls.Shared.Tests/ListCollectionViews/**/*.cs'
```

`origin/main` 是基线参数示例，使用实际目标分支。`--base` 使用与 HEAD 的 merge-base；默认 HEAD 只比较工作区，
工作区干净时报告 `no-changes`，不会声称已验证整个分支。所有运行认证**当前工作树**；暂存版本与工作树不同的文件
单独列出，不能用这份报告声称暂存快照已经验证。

`plan --path <path>` 可以反复传入路径试算，输出明确标记为 preview。`run --scope iterate --path <path>` 是实际的
Bug 修复模块验证，只认证这些显式路径；它不读取工作树中的其他改动来扩大范围，也不能作为 change/full 证据。
`--json` 输出全部测试类、源文件、命中理由、编译项目、覆盖缺口和专项义务。

CLI 硬拒绝以下误用：iterate 未传 `--path`、focused `--path` 搭配 change/full、本地无 `--base` 的 change、以及 agent
通过 `test.py run --scope full` 发起全量。`--tests-only` 保留给 CI test phase；agent 不得把它作为本地绕过参数。
iterate 只使用模块自身的所有权、符号和测试文件关系，不自动扩大到跨模块显式规则和消费者传播；这些关系用于
显式分支/CI change 计划或已获授权的全量。适用专项义务按独立流程验证，不因 focused 通过而免除，也不自动触发全量。

明确请求或发版执行的全量若出现失败，当前全量进程继续执行以一次收集完整失败清单。每个失败分别回到精确测试和 focused 模块验证；
所有失败局部转绿后，只再运行一次最终全量确认。不得在每个失败修复后分别启动全量，也不得因全量失败而丢弃已经收集的其他项目结果。

## 固定成员访问检查

`fixed-reflection-boundary` 在 CI 选择中把运行时、Gallery 和工具的 C# 变更关联到
`ReflectionBoundaryTests`。定向开发用以下命令验证该架构契约。

```bash
dotnet test tests/AtomUI.Generator.Tests --framework net10.0 --filter FullyQualifiedName~ReflectionBoundaryTests
```

检查以 Roslyn 语法树识别直接私有访问、宽泛保留和危险的动态构造。性能工具同样检查
`UnsafeAccessor`。明确记录已有兼容入口的文件和操作，禁止整包豁免。语法检查不能证明私有签名匹配、
委托可创建或发布后仍可调用，运行验证见[固定框架成员规范](../development/aot-programming-guidelines.md#固定框架成员)。

## 选择依据

策略位于 `scripts/verification/test-policy.json`；实现位于 `scripts/verification/affected/`。

1. **所有权**：维护生产源码根与测试源文件模式，按控件家族或基础设施子域分组。基础控件与 Desktop 同一家族
   可以共享所有权，测试项目不必与生产项目同名。
2. **消费关系**：C# 类型、扩展方法与 AXAML 资源声明提供正向影响线索。项目依赖方向限制运行时消费关系，
   向外传播以实际改动文件的新旧声明为起点，保留直接控件家族的测试；消费者仅由实际引用文件的声明选择，
   不连带同目录中无关类型。直接消费者进入验证范围，继承关系继续传播。组合控件的整个公开类型不会无限传播，否则一个 Button 容易把所有
   窗口及窗口内所有控件重新带入全量。
3. **源码读取测试**：测试代码引用的输入文件名建立独立索引，不受 `ProjectReference` 限制。它只增加选择，
   不用于排除测试；同名文件可能保守地多选。文件读取关系优先于普通文档忽略规则。
4. **显式共享规则**：Catalog/XLIFF、Gallery 结构、共享生成源码、图片加载、资源生命周期、
   没有项目引用的本地化集成测试等，使用明确的附加规则。目录扫描和动态依赖不能仅靠符号匹配推断。
5. **保守退回**。直接改动没有精确测试归属时，若所有者有测试，运行完整所有者测试组。策略显式声明
   `tests: []` 且未命中相关测试时，以及间接消费者没有对应测试时，纳入编译并标记只有编译证据。无法找到所有者、
   规则引用不存在的 suite 时，报告 gap 并拒绝运行成功。

符号分析是保守的静态辅助，不是完整 C#/XAML 语义分析器，也不保证发现任意反射、配置拼接、资源 key 计算或
外部程序的依赖。新增这类路径必须增加显式策略，评审时解释其消费边界。发布/显式全量基线发现选测遗漏后，应先把
遗漏关系加入策略和工具回归测试，再修复产品问题，避免相同路径再次漏选。

测试类从真实 C# 声明发现，支持 partial、嵌套类、块命名空间和组合 Fact/Theory 属性，不从文件名猜类名。
测试 helper、全局初始化、AssemblyInfo、snapshot、测试资源等发生变化时，扩大到所属测试项目。

## 测试与构建成本

runner 用临时 solution 汇总选中项目，一次构建共享依赖；构建保留各项目声明的 TFM，不能把 netstandard 生成器
强制构建成 net10。随后测试使用 net10 与 `--no-build --no-restore`，并在 runsettings 中保存过滤器，避免命令行
长度限制。Restore 交给增量构建判断，不通过永久 `--no-restore` 隐藏新依赖。

构建与测试串行持有当前 checkout 的 OS 文件锁。保持原有 UI 程序集的串行测试约束，不通过关闭隔离约束提速。
该锁只协调统一入口；外部直接 `dotnet build` 不遵守锁，所以执行器同时检查 build 后与测试结束时的产物指纹。

无新改动时可以复用成功 receipt，但必须同时匹配：

- HEAD、暂存差异、所有 Git 管理/未忽略输入的当前内容；删除和新文件也参与。
- 完整测试计划、配置、SDK 信息、Python、平台和环境变量指纹。
- 选中构建图与测试运行依赖的产物内容，包括生成器与其他 TFM；产物被删除、替换或重建后重新验证。
  集成测试新建的独立 fixture 产物不属于被锁定的测试依赖，允许正常生成。

环境变量只保存摘要，不写入报告。`--fresh` 禁用 receipt 复用；CI 始终使用 fresh。
规划过程中、规划后、验证过程中输入变化都不能认证成功；缓存复用时也重新检查输入。

## 结果契约

报告位于忽略的 `.artifacts/verification/latest.json`；`receipt.json` 保存最近一份可复用成功证据，
`history.json` 最多保留 100 条耗时记录，CLI 的总耗时包含仓库发现、审计和影响规划。`metrics` 命令显示历史。日志、临时 solution、runsettings、TRX 全部放在
系统临时目录，正常退出、测试失败和可处理的中断后清理；强制杀进程后遵循系统临时目录清理策略。

| 状态 | 含义 | 退出码 |
| --- | --- | --- |
| `passed` | 本次计划内检查完成，不代表整个仓库已验证 | 0 |
| `reused` | 相同输入/配置/产物匹配已有通过证据，保留原验证时间 | 0 |
| `iteration-passed` | 指定模块验证通过，不代表 change/full；Bug 修复还需满足测试价值规范的完成门禁 | 0 |
| `tests-passed` | 显式 `--tests-only` 的测试阶段通过，专项义务仍单独列出 | 0 |
| `no-changes` | 当前比较范围没有改动，没有执行测试 | 0 |
| `pending` | 测试通过，但仍有专项验证义务 | 2 |
| `blocked` | 影响规则有缺口或指向不存在的 suite | 2 |
| `failed` | 构建、测试、证据或快照一致性失败 | 1 |

测试进程退出 0 不足以成功：必须有 TRX，选中测试数大于零，每个选中类有实际通过的结果，计数与逐项结果一致，
不存在失败、跳过或未执行结果。默认不把跳过的测试折算为通过。新增平台 skip 必须明确调整验证范围或提供对应
平台证据，不能通过忽略返回码解决。

常规模块计划在生成 VSTest 过滤器时排除测试属性显式声明 `Explicit = true` 的测量方法，报告列出方法名。
同一测试类中的普通方法仍需要通过。仅选中显式测量时，使用[性能工具中的专项命令](../../../tools/performances/README.md#设计语言编译与切换)实际执行。

普通文档可以得到不运行 .NET 测试的计划；被测试或生成器消费的文档先按输入关系选择验证。
每次收尾仍执行 `git diff --check`，并保留原始 UX/手动验证要求。

## 专项义务

发布注册、生成器、共享编译源码、产品项目配置、native 能力、打包资产等会产生 `obligations`。这些义务不因为
单元测试通过而消失，runner 返回 pending；单元测试证据可以复用，但不代表专项已完成。执行报告指定的真实 publish、package 或平台
验证，按 [AOT 编程规范](../development/aot-programming-guidelines.md)、
[Gallery 发布流程](gallery-aot-release-workflow.md) 和受影响平台文档汇报独立证据。

`check --id <计划中的义务 ID> -- <验证命令及参数>` 只执行与策略中该义务的 `verifier` 数组**完全相同**的命令，
记录当前输入/环境、完整命令、退出状态、耗时和输出摘要。多步骤义务必须先实现并审查覆盖全部步骤的验证脚本，
再将其完整 argv 注册到策略；不能用 quick 命令、单独 publish、启动进程或说明文字冒充完整验证。
当前发布/平台义务跨越多个现有手动流程，策略没有为它们预注册未经验证的统一 verifier；默认保留 pending，
按现有专项流程提供独立证据。工具拒绝未注册命令，不提供临时绕过。注册 verifier 的策略修改本身也需评审和验证。
随后再次执行同一 `run`，已通过的单测可以复用，当前输入下通过的专项证据附在报告中；失败或输入改变后的旧证据
不能满足义务。CI 需要专项检查时，同样在 `run` 前调用对应 `check`，使用已经验证的发布/平台脚本。

`avalonia-xaml-integrity` 是已注册完整 verifier 的义务：修改 `build/AtomUI.AvaloniaXamlIntegrity.targets`、其校验任务、
任务协议与宿主、Avalonia 版本或验证脚本后，在构建出 toolchain 的工作树上执行
`python3 scripts/verification/test.py check --id avalonia-xaml-integrity -- python3 scripts/verification/avalonia-xaml-integrity/verify.py`。
脚本只在系统临时目录中构建一次性项目，覆盖连续增量构建、中断、并发删除引用、检查前与检查和复制之间的改写、未来时间
输出和 `publish --no-build`；toolchain 任务程序集旧于其源码时脚本拒绝运行，背景见[Avalonia XAML 编译增量完整性案例](../case-studies/2026-12-09-avalonia-xaml-incremental-integrity.md)。

### 通用性能对照

`performance` 负责核验可比的实测结果。`test-policy.json` 的 `measurement.coverage` 列出已登记的输入文件。
通用核验按测量场景分别登记回执。混合改动需要每项命中的回执，未登记的文件仍返回 `pending`。
同一个运行目录中的两个测量宿主按各自的依赖清单计算哈希。
Gallery 测量工具使用自身包解析得到的 Avalonia.Base，桌面应用的作用域主题适配版保留在桌面应用专属输出目录。

| 入口 | 文件 | 验证内容 |
| --- | --- | --- |
| `performance` | DatePicker 的场景及状态检查 | 11 个日期选择器场景 |
| `performance-autocomplete` | AutoComplete 的场景及状态检查 | 三种编辑器的延迟枚举、开合和卸载状态，以及 6 个关闭态与 2 个真实展开场景的节点数、分配和耗时 |
| `performance-breadcrumb` | `AtomUI.Performance/Suites/Breadcrumb/` 的场景、状态与回归清单 | 末项状态、分隔符归属和七个场景的视觉节点数、分配与耗时 |
| `performance-button` | `AtomUI.Performance/Suites/Button/` 的场景和状态检查 | 按钮图标、加载、描边和反馈状态，16 组创建和首次布局对照 |
| `performance-dropdownbutton` | `AtomUI.Performance/Suites/DropdownButton/` 的场景和状态检查 | 菜单注册、点击转发和 7 个关闭态场景的视觉节点数、分配与耗时 |
| `performance-empty` | `AtomUI.Performance/Suites/Empty/` 的场景与状态检查 | 以相同场景对照共享层、桌面模板与 Ant Design 规则，验证图源和描述状态并比较九组分配、耗时及视觉节点数 |
| `performance-buttonspinner` | `AtomUI.Performance/Suites/ButtonSpinner/` 的场景和状态检查 | 手柄与附加内容状态，含 24 实例和 NumericUpDown 在内的 12 个场景。 |
| `performance-tabcontrol` | TabControl 的场景与状态检查 | 独立页签标题、图标槽、关闭与添加按钮、溢出菜单生命周期，以及 14 个页签场景的节点数、分配和耗时 |
| `performance-expander` | `AtomUI.Performance/Suites/Expander/` 的场景和状态检查 | 6 个场景、标题与正文状态、两版的视觉节点数 |
| `performance-groupbox` | `AtomUI.Performance/Suites/GroupBox/` 的场景和状态检查 | 7 个场景、标题状态及两版的视觉节点数 |
| `performance-icon` | `AtomUI.Performance/Suites/Icon/` 的场景和状态检查 | 14 个图标场景、图标显示及缓存两项状态检查 |
| `performance-gallery` | `AtomUI.GalleryPerformance/Program.cs` 和同目录的项目文件 | 从 Overview 点击侧栏进入 RadioButton 页，核对每次导航和完整页面结构 |

AutoComplete 用 `python3 scripts/verification/test.py check --id performance-autocomplete -- python3 scripts/verification/performance/verify_autocomplete.py`。
以 `c5f9ed08a` 中的 AutoComplete 源码和主题为对照，两侧共用当前宿主和依赖，先检查新版三种输入框，
再交替运行三轮，每个场景每轮 3 个实例。要求实际执行场景和视觉节点数一致，分别报告时长与分配变化。

Breadcrumb 使用同一个测量程序对照当前实现和 `c5f9ed08ab05818267d242ae172802e8a2281e3b` 的控件源码。每轮每种路径创建 60 个根实例，交替运行三轮。
运行 `python3 scripts/verification/test.py check --id performance-breadcrumb --configuration Release -- python3 scripts/verification/performance/verify_breadcrumb.py`。

Button 以 `c5f9ed08a` 作为对照，使用相同的场景入口，三轮各测 30 份，分别核对两版的视觉节点数。执行
`python3 scripts/verification/test.py check --id performance-button -- python3 scripts/verification/performance/verify_button.py`。

Expander 以 `883785c8bc465856ccdb81e1c3c002051db56b77` 为基线。验证器使用同一套场景源码，
仅在编译历史宿主时将三种外观映射到两个旧开关。每轮每个场景 60 个根，交替运行三轮。
默认展开和组合场景的视觉节点分别从 18 个、260 个变为 17 个、259 个。其余四组的节点数不变。
运行 `python3 scripts/verification/test.py check --id performance-expander -- python3 scripts/verification/performance/verify_expander.py`。

图标以 `3d80c786079707f305c49cf5696ed34e088e7bb5` 为固定基线，
只还原 `AtomUI.Controls/Icon/IconPresenter.cs`，每个场景 60 份。
Gallery 以 `98803871a69f5e795f78aef0c437e13fb6bae0e8` 为基线，
只还原被测页面使用的 `AtomUI.Desktop.Controls/RadioButton/Themes`，两侧使用同一版本的 GalleryKit，
两侧均使用当前统计器和默认无界面绘图后端。各运行三轮，轮换先后顺序。每轮 Gallery 先进入一次，再预热 5 次、
计时 30 次。核验逐次检查页面、触发方式、序号、结构和时长、分配总量，重算两侧各 90 次导航的 P95。
P95 使用最近秩法，单位为 100 ns。该结果用于比较相同负载，原生窗口需另行实测。

以下命令核验图标和 Gallery 导航负载。两项均支持 Debug 和 Release，省略配置时默认 Debug。
同一次核验的 `check` 和 `run` 使用同一配置。回执按配置分开保存，不能跨配置使用。

```sh
python3 scripts/verification/test.py check --id performance-icon --configuration Release -- python3 scripts/verification/performance/verify_performance.py icon
python3 scripts/verification/test.py check --id performance-gallery --configuration Release -- python3 scripts/verification/performance/verify_performance.py gallery
python3 scripts/verification/test.py run --scope iterate --configuration Release \
  --path tools/performances/AtomUI.Performance/Suites/Icon/IconVerifications.cs \
  --path tools/performances/AtomUI.GalleryPerformance/Program.cs \
  --path src/AtomUI.Desktop.Controls/RadioButton/Themes
```

GroupBox 以 `5fa13302430b1a4cb94721b402921b4e31425eb8` 为基线，仅还原
`src/AtomUI.Desktop.Controls/GroupBox`。同一个测量宿主先验证候选的标题、图标复用与对齐，
再交替运行三轮，每个场景每轮每侧 60 份。每轮核对视觉节点数，基础等五个场景从 11 变为 9，
带图标场景从 12 变为 10，组合场景从 103 变为 85。回执校验可比性，分配和时间变化另行评估。

`measurement.suiteIndex` 指定共享说明文件。只有唯一的 `Suites/GroupBox/` 条目描述发生变化时，
该文件才归入 GroupBox 专项。混入其他行、改名或删除条目时仍要求通用性能验证。

```sh
python3 scripts/verification/test.py check --id performance-groupbox --configuration Release -- python3 scripts/verification/performance/verify_groupbox.py
python3 scripts/verification/test.py run --scope iterate --configuration Release \
  --path src/AtomUI.Desktop.Controls/GroupBox \
  --path tools/performances/AtomUI.Performance/Suites/GroupBox \
  --path tools/performances/README.md
```

历史源码与当前依赖的布尔属性名不一致时，按各基线产品的 `isPrefixProperties` 清单，
仅在临时 C# 和 AXAML 输入中为指定属性及对应的 `Property` 字段补上 `Is` 前缀。
Transfer 和 ListView 对齐自动滚动属性，ListView 还对齐循环选择和圆角裁剪属性，DatePicker 对齐周数显示属性。
未命中的映射会使核验失败。历史提交、场景和分配预算保持不变。

日期选择器沿用固定 Debug 配置。

```sh
python3 scripts/verification/test.py check --id performance -- python3 scripts/verification/performance/verify_performance.py
python3 scripts/verification/test.py run --scope iterate --path tools/performances/AtomUI.Performance/Suites/DatePicker
```

在同一工作区和构建环境执行。若还有控件改动，最后一步带上原来的全部模块路径。
基线固定为 InfoPickerInput 重构前的 `22e12e74331767fead18e1686ac0d8f8d39a1761`。使用 Debug/net10.0，
保留当前测量代码，恢复基线版本的日期、时间、共享输入、输入外框及 Ant Design 对应取值规则。
两版 Token 结构不同，基线宿主需针对基线控件和主题包重新生成启动映像。核验器检查两层编译引用、
两侧产物身份以及其余运行依赖的哈希，执行候选的 `--verify-datepicker-states`，再交替运行三轮，每轮每侧 11 个场景、每场景 20 份。

`compare-workload` 要求场景顺序、份数、运行时和每个场景的视觉节点数一致，分配量、耗时和节点数都必须有效。
验证器根据原始轮次复算分配和耗时中位数。缺轮次、状态检查失败、工作量不同或汇总与原始数据不符时，核验失败。
通过表示对照有效。命令行逐项列出分配增加的场景，完整数据见 `.artifacts/verification/specialist.json` 中的
日期选择器的 `performance.measurement`、图标的 `performance-icon:配置.measurement` 和 Gallery 的 `performance-gallery:配置.measurement`。按实测差额判断收益。Form、Transfer、ListView、LineEdit 和 NumericUpDown 仍各自要求分配不增加。

通用采样逻辑、未登记的共享宿主改动或其他未登记的性能文件即使与日期或对话框场景一起改动，也会保留 `pending` 并列出未覆盖路径。
扩展范围时须同时登记相应的固定基线、产品输入、场景及判定规则，不能只把新文件加入现有覆盖清单。
修改共用的配对构建或比较逻辑会同时触发日期、Mentions、菜单、图标、Gallery、对话框、消息、通知、控件属性对照和五个分配专项，需要逐一取得匹配的回执。

### 清除按钮与显密按钮性能对照

`performance-input-accessories` 覆盖状态快照、AddOnDecoratedBox 的生命周期与场景、Cascader 和 ColorPicker 场景、
Select 的场景与交互，共 7 个文件。共享宿主只有在项目文件、入口和选项的完整内容均匹配登记的变更，
且同时核验附件生命周期时才归入本项。其他共享宿主改动仍需单独登记。

```bash
python3 scripts/verification/test.py check --id performance-input-accessories -- python3 scripts/verification/performance/verify_input_accessories.py
```

使用改名前的 `8d799e097cf6a1627441b179ed24e8411d9b1000` 和当前候选，分别在临时目录运行相同的 Debug/net10.0 测量宿主。
旧侧仅在宿主中转换属性引用，统一快照标题，保留 Rate 的独立语义。两侧都要通过状态检查、15 种控件的逐图哈希比对，
以及 Select 空值和已选可清除两种状态的每轮各 100 次更新。状态不符、额外布局失效或期望尺寸改变均失败。只保留数据和哈希。

按 AB、BA、AB、BA、AB 测量 addon、cascader、colorpicker、select、input、icon 共 102 项，每项每侧每轮 12 份。
ColorPicker 的 16 项分别启动独立进程预热和测量，避免前一项的延迟工作影响下一项。
`--input-fixed-frames` 固定两个渲染批次，核对每项的布局次数、面板尺寸与视觉节点数。按 `compare-workload` 保留原始差额，
逐项核对五对差值和两侧中位绝对偏差。单凭工作量一致不能判断分配是否退化。

`input_baselines.py` 也负责 AutoComplete、Mentions、Form、LineEdit 和 NumericUpDown 五个独立专项。
保持各自的固定提交、场景和判定规则。旧属性、事件和模板契约只在临时编译副本中适配，未命中映射即停止。
Form 的旧隐藏开关取反，提交和重置按钮共用当前主题资源。LineEdit 共用当前 SearchEdit 语言文件。
NumericUpDown 共用当前 Token 和语义部件声明，旧侧保留原有的图标创建时机与两套微调按钮布局。
共享适配器改动需要重新执行上述五项及本项。

### DropdownButton 性能对照

`performance-dropdownbutton` 使用 `883785c8b` 的触发器、两份模板、相关 Button 属性和 Flyout 实现。
基线与当前产品使用相同的场景源码。仅在历史性能宿主中定义 `ATOMUI_DROPDOWNBUTTON_BASELINE` 以引用当时的指示器属性。
控件布尔属性专项的历史宿主也编译这些场景，使用相同的编译条件。默认 Debug，可显式选择 Release。

每轮每侧创建 60 份场景，三轮交替顺序。分别核对单个按钮、四按钮定位网格与六按钮组合的节点数。
这项检查只计量关闭态创建与布局，菜单打开、焦点和回收须在实际交互中验证。

```sh
python3 scripts/verification/test.py check --id performance-dropdownbutton -- python3 scripts/verification/performance/verify_dropdownbutton.py
python3 scripts/verification/test.py run --scope iterate --path tools/performances/AtomUI.Performance/Suites/DropdownButton
```

### Mentions 性能对照

`performance-mentions` 覆盖 Mentions 的场景、状态检查和专用校验入口。基线为重构前的 `fa517fbff`，
仅还原 `src/AtomUI.Desktop.Controls/Mentions`。两侧使用同一份当前性能宿主和依赖。先在新版上运行
`--verify-mentions-states`，要求退出成功且明确报告零失败。随后在 Debug/net10.0 下交替采样三轮，
每轮每侧各 3 份，覆盖 6 个关闭场景、实际打开的弹层和 Gallery 组合布局。按 `compare-workload`
核对原始样本与中位数，分配增加会逐项列出。

`PerfModels.cs` 和 `PerfRunner.cs` 是共享宿主。只有与 `MentionsScenarios.cs` 一起核验这两个文件，
且宿主内容与 `e6a7e7abd` 中登记的窗口工厂改动完全一致时，才由 Mentions 专项覆盖。比较起点的宿主
必须与 `fa517fbff` 一致。合入后用 `iterate` 定向复核时也接受 HEAD 已包含这份宿主。历史版本不可读、
文件不齐或存在其他宿主改动时，通用性能义务仍保留。先取得专项回执，再运行同一工作区的模块验证。

```sh
python3 scripts/verification/test.py check --id performance-mentions -- python3 scripts/verification/performance/verify_mentions.py
python3 scripts/verification/test.py run --scope iterate \
  --path src/AtomUI.Desktop.Controls/Mentions \
  --path controlgallery/AtomUIGallery/ShowCases/DataEntry/Mentions \
  --path tools/performances/AtomUI.Performance/Suites/Mentions \
  --path tools/performances/AtomUI.Performance/Core/PerfModels.cs \
  --path tools/performances/AtomUI.Performance/Core/PerfRunner.cs
```

### Menu 性能对照

`performance-menu` 覆盖 Menu 的场景定义、状态核验和专用入口。基线为 `98803871a`，还原桌面控件包内的
`Menu/`、`Flyouts/MenuFlyout.cs` 和 `Flyouts/MenuFlyoutPresenter.cs`。两侧使用同一份性能宿主二进制和依赖，
候选须先通过 `--verify-menu-states`。Debug/net10.0 交替采集三轮，每轮每侧 10 个场景、每个场景 60 份。
按通用 `compare-workload` 校验场景顺序、工作量和视觉节点，并报告分配及耗时差异。

```bash
python3 scripts/verification/test.py check --id performance-menu -- python3 scripts/verification/performance/verify_menu.py
python3 scripts/verification/test.py run --scope iterate --path tools/performances/AtomUI.Performance/Suites/Menu
```

### Dialog 和 MessageBox 性能对照

`performance-dialog` 仅覆盖两个套件中的 `DialogScenarios.cs`、`DialogStateVerification.cs`、
`MessageBoxScenarios.cs`、`MessageBoxStateVerification.cs`、`Dialog/Regression.md` 和登记的验证脚本。
按目录验证时，回归清单随所属套件一起核验。性能回执仅证明下面的对照，不代表清单中未勾选的平台已验收。
先生成回执，再执行原来的定向命令。
单独核验两个套件可运行以下命令。

```bash
python3 scripts/verification/test.py check --id performance-dialog -- python3 scripts/verification/performance/verify_dialog.py
python3 scripts/verification/test.py run --scope iterate \
  --path tools/performances/AtomUI.Performance/Suites/Dialog \
  --path tools/performances/AtomUI.Performance/Suites/MessageBox
```

固定基线为重构前的 `3d80c786079707f305c49cf5696ed34e088e7bb5`。按 Debug/net10.0 构建两版控件及
Ant Design 取值包，使用当前测量源码分别编译宿主。只有基线宿主定义 `ATOMUI_MESSAGEBOX_STYLE_BASELINE`，
在相同操作中写入旧属性 `Style`。候选以 `--verify-dialog-states` 核对 Dialog 和 MessageBox 生命周期。
`--suite dialog` 包含三个按钮组场景、关闭的加载框和完整的六个 MessageBox 场景，两个套件的重复场景只运行一次。
交替测量三轮，每个场景每侧六份。

`compare-workload` 默认要求每轮两侧节点数相同。对已确认的结构变化，`visualNodesPerRoot` 可逐场景登记
两侧各自的精确正整数，任一侧偏离即失败。MessageBox 的旧模板含一个空面板，关闭场景每根节点数为 2 → 1，
窗口场景的声明宿主为 13 → 12。窗口节点数统计以测量根为界，独立窗口的生命周期由状态检查验证。
Dialog 按钮组去掉三个分组各自的空白填充控件。确定与取消、多标准按钮、自定义按钮三个场景分别固定为
29 → 26、119 → 116、39 → 36 个节点，实际按钮数量保持 2、11、3。日期选择器仍要求各轮两侧一致。回执同时保留原始轮次、分配变化和耗时，分配增长会列出。

### NumericUpDown 与 Gallery 导航

`performance-numericupdown` 覆盖 NumericUpDown 的场景定义、状态检查和专用核验脚本。Gallery 共用入口只在差异限于已登记的 NumberUpDown 页计数就绪条件时进入该专项。合并后定向复核时，若该文件与 `HEAD` 相同，则用 `HEAD^1` 与当前文件比较。显式分支比较沿用指定基线。无法读取基线、同时改动其他页面、计时或导航逻辑时仍需通用对照。

```bash
python3 scripts/verification/test.py check --id performance-numericupdown -- python3 scripts/verification/performance/verify_numericupdown.py
python3 scripts/verification/test.py run --scope iterate --path tools/performances/AtomUI.Performance/Suites/NumericUpDown --path tools/performances/AtomUI.GalleryPerformance/Program.cs
```

同时改动控件或核验工具时，向 `run` 追加对应的 `--path`。Release 使用独立回执，先执行 `python3 scripts/verification/test.py check --id performance-numericupdown-release -- python3 scripts/verification/performance/verify_numericupdown.py --release`，再对同一组路径执行 `run --configuration Release`。临时解决方案中未列入的依赖若回落到 Debug，应在两条命令的环境中都设置 `ShouldUnsetParentConfigurationAndPlatform=false`。其他只登记 Debug 的性能专项仍只接受对应配置。

基线固定为 `3d80c786079707f305c49cf5696ed34e088e7bb5`。两侧复用当前宿主和依赖，只替换共享数值基类和桌面 NumericUpDown 的历史输入。候选先通过状态检查，16 个场景按固定顺序交替测量三轮，每场景每侧每轮 15 份。各场景的分配中位数分别不能增加，时间必须为正。每侧的视觉节点数必须稳定，允许精简模板改变两侧节点数。

NumericUpDown 与 Gallery 宿主都使用 `net11.0`。Gallery 在同一示例页上复用这两份控件产物，每侧三轮，每轮预热 5 次、实测 10 次。只比较侧栏点击触发的重复导航。控件、外框和示例卡片数量须达到下限且各次一致。每轮原始记录与中位数、Gallery 运行文件指纹一同保存，后续 `run` 重新校验。导航耗时用于诊断。

### Message 性能专项

`performance-message` 用同一份测量代码比较五种卡片、空管理器、单条展示和限量展示。
基线为 `98803871a69f5e795f78aef0c437e13fb6bae0e8` 的 Message 目录。
两侧使用当前共享队列。核验器只在临时历史源码中适配请求引用槽位、入队参数及悬停布尔值到枚举的映射。
在 Debug/net10.0 下，核验器先执行新版 `--verify-message-states`，再交替运行三轮，每场景每侧每轮 20 份。
按 `compare-workload` 复核场景顺序、节点数、分配和用时。对照有效与性能收益分别判断。

```bash
python3 scripts/verification/test.py check --id performance-message -- python3 scripts/verification/performance/verify_message.py
python3 scripts/verification/test.py run --scope iterate --path tools/performances/AtomUI.Performance/Suites/Message
```

修改共用的 Gallery 堆叠探针时，还要执行下方的 Notification 专项。两侧共用位置伪类映射
`NotificationPseudoClass.cs`，使当前 Message 可以与历史通知实现一起编译。通知的布局、动效和计时仍按各自版本构建。

### Notification 性能专项

`performance-notification` 覆盖 `Suites/Notification/NotificationScenarios.cs`、
`NotificationStateVerification.cs`、Gallery 的 `FeedbackStackPerformanceProbe.cs` 及对应核验脚本。
修改共享执行器或未登记的其他场景时，保留它们各自的验证要求。

```bash
python3 scripts/verification/test.py check --id performance-notification -- python3 scripts/verification/performance/verify_notification.py
python3 scripts/verification/test.py run --scope iterate \
  --path tools/performances/AtomUI.Performance/Suites/Notification \
  --path tools/performances/AtomUI.GalleryPerformance/FeedbackStackPerformanceProbe.cs
```

控件或验证工具同时改动时，将其路径追加到同一次 `run`。基线固定为重构前的
`3d80c786079707f305c49cf5696ed34e088e7bb5`。核验器使用临时 MSBuild 导入恢复历史调度器、通知和共享堆叠，
以两版控件分别编译当前的测量代码和 Gallery 启动映像。基线侧在临时测量源码中将 `IsProgressBarEnabled`
按所属类型映射到模型的 `ShowProgress` 和卡片的 `IsShowProgress`，同时适配参与编译的状态检查。
共享堆叠同时服务两类管理器。历史侧使用对应的消息管理器及接口，保留当前消息卡片和模板，
仅在卡片临时副本中移除历史队列没有的请求引用槽位。
两边使用同一 Gallery 运行依赖清单，核对编译引用、实际加载的控件路径和运行文件哈希。
两个无头宿主共用输出目录。按照模块验证的构建顺序，先构建 GalleryPerformance，再构建 AtomUI.Performance，
确保实测与最终验证使用同一个 Avalonia.Base。桌面 Gallery 的适配版本保留在独立输出目录。

Debug/net11.0 先执行新版通知状态检查，再交替运行 3 轮。每轮每侧执行 10 个单卡和管理器场景，每个场景 20 份。
另外在真实 Gallery 测量宿主中预热 5 次，测量 20 批 Message 和 Notification 的创建、收展与清空。
每批创建和清空 24 张永久卡片，收展 20 轮，检查折叠可命中数和清空终态。
这 6 项的单位是每批，节点数取该批排版后的视觉树。命令按 `compare-workload` 复核 16 项的顺序、样本数、
耗时、分配及视觉节点，列出分配上升项。通过表示对照有效，收益按实际差值判断。
两个宿主中任一产物变化均需重测。

### 控件布尔属性迁移的性能与浏览器验证

`performance-control-properties` 只登记此次迁移涉及的 Badge、Calendar、ComboBox、DataGrid、Flyouts、
InfoFlyout、PopupConfirm、TextBlock 场景文件和状态检查。先通过当前控件的状态检查，再用相同的场景源码交替运行三轮。
每轮每侧每场景 3 份，总计 64 个场景。核验器从 `3d80c786079707f305c49cf5696ed34e088e7bb5`
恢复相关控件，在临时测量输入中映射旧 API，核实各层编译引用、运行依赖和节点数。分配增减按场景单列。
共享对照工具改动时该专项与其他相关专项同时生效。

DropdownButton 和布尔属性对照会还原按钮基类、变体计算、配套的表单主题与 AntDesign 取值规则，
让历史模板读取同一版本的 Token。切换图标沿用现行模板，以匹配两侧共用的 `UncheckedIcon`。
布尔属性对照按每个实际创建的普通按钮减少一层布局容器计算节点差异。
例如 Badge 组合中有 6 个按钮，目标节点数由 401 降为 395。Flyouts 组合包含 3 个触发按钮、
两组各 12 个方位按钮及分段按钮的两段，节点数从 367 降为 338。

`platform-browser-menu` 针对 BrowserGalleryView 的方向菜单。脚本临时指定浏览器入口，使用 Chrome 或 Chromium
加载实际发布的 Gallery，确认菜单位于同一个顶层的覆盖层中，依次切换从右到左、从左到右和跟随语言，
检查单选结果和收起。其余浏览器宿主改动仍触发相应的平台验证。

```bash
python3 scripts/verification/test.py check --id platform-browser-menu -- python3 scripts/verification/browser-gallery/verify_menu.py
python3 scripts/verification/test.py check --id performance-control-properties -- python3 scripts/verification/performance/verify_control_properties.py
```

同一工作树内完成所有相关专项后，使用原有全部 `--path` 执行 `run --scope iterate`。
浏览器验证须先于性能验证执行，防止平台构建替换已采样的运行依赖。

### ImagePreviewer 性能专项

`ImagePreviewerScenarios.cs`、`ImagePreviewerStateVerification.cs` 和 `verify_imagepreviewer.py` 触发
`performance-imagepreviewer`。同目录未登记文件和共享宿主仍由通用性能检查处理。修改共用配对构建或比较器时也会触发本专项。

在仓库根目录运行以下命令。Debug 和 Release 分开记录，省略配置时使用 Debug。若临时解决方案的引用项目回落到 Debug，
在两条 Release 命令的环境中都设置 `ShouldUnsetParentConfigurationAndPlatform=false`。

```bash
python3 scripts/verification/test.py check --id performance-imagepreviewer --configuration Release -- python3 scripts/verification/performance/verify_imagepreviewer.py
python3 scripts/verification/test.py run --scope iterate --configuration Release \
  --path src/AtomUI.Desktop.Controls/ImagePreviewer \
  --path tools/performances/AtomUI.Performance/Suites/ImagePreviewer
```

基线固定为 `5fa13302430b1a4cb94721b402921b4e31425eb8`。配对测量器只替换桌面 ImagePreviewer 目录的历史源码与主题，
两侧使用同一份 net10.0 测量宿主和运行依赖。候选须通过 `--verify-imagepreviewer-states`，再交替运行五轮。
每轮每侧各运行六个场景，每个场景 20 份实例。预热和计量都要等本批次封面加载成功。单封面、双 SVG、组合场景
分别要求每份实例有 1、2、6 个封面，数量不符、加载失败或超时均不能生成通过回执。
逐场景比较 UI 线程分配字节数的中位数，任一场景增加即失败。
耗时和视觉节点数用于诊断。原始结果见 `.artifacts/verification/specialist.json` 的
`performance-imagepreviewer:Release` 或 `performance-imagepreviewer:Debug` 条目。

### Form 性能专项

`tools/performances/AtomUI.Performance/Suites/Form/**` 与 Form 性能 verifier 本身触发 `performance-form`。Transfer、ListView 和 LineEdit 的专项见下文。其他性能工具按[通用性能对照](#通用性能对照)处理，混合变更保留各自的义务。

在仓库根目录依次运行：

```bash
python3 scripts/verification/test.py check --id performance-form -- python3 scripts/verification/performance/verify_form.py
python3 scripts/verification/test.py run --scope iterate --path src/AtomUI.Controls/Form --path src/AtomUI.Desktop.Controls/Form --path tools/performances/AtomUI.Performance/Suites/Form
```

策略固定原始基线 `8027c9e0f9c1f3acb8f33df6675310abd74686fc`、Debug/net10.0、8 个场景及每个场景 6 份实例。需能在本地 Git 对象库读取该提交。verifier 在当前工作区构建候选，再在临时目录编译基线提交的 Form C# 与 AXAML；其余源码、测量工具和运行依赖与候选一致。每侧各跑三轮独立进程，交替测量顺序，并运行候选的 `--verify-form-states`。

测量工具通过 `--json <文件>` 输出每个场景的原始分配字节、实例数、耗时和每份视觉节点数。对相同实例数逐场景比较三轮总字节的中位数，任一候选中位数高于基线即失败。报告中的 `deltaBytesPerInstance` 是中位数差除以实例数。耗时和视觉节点仅供诊断。缺场景、缺轮次或比较条件不一致同样导致 `check` 失败。

`.artifacts/verification/specialist.json` 的 `performance-form` 条目保存测量规则、基线 SHA、源码与工具链指纹、程序集哈希、原始轮次及逐项差额。单次调用编号、shell 嵌套层级 `SHLVL` 和调用方提供的临时报告路径从性能测量的环境与指纹中一并移除。验证器分配独立报告路径，构建及运行参数仍参与匹配。注册命令成功并且证据仍匹配时，原定向 `run` 返回 `iteration-passed`。测量失败或回执失效时，`run` 保留 `pending` 并列出重测命令。其他配置不能复用 Debug 的测量结果。

### Transfer 性能专项

`tools/performances/AtomUI.Performance/Suites/Transfer/**` 和 `verify_transfer.py` 触发 `performance-transfer`。共用的配对构建脚本与回执比较器变更会同时触发日期、对话框、通知、控件布尔属性对照、Form、Transfer、ListView、LineEdit 和 NumericUpDown。共享测量宿主和未登记套件的变动仍触发通用 `performance`。

```bash
python3 scripts/verification/test.py check --id performance-transfer -- python3 scripts/verification/performance/verify_transfer.py
python3 scripts/verification/test.py run --scope iterate --path src/AtomUI.Desktop.Controls/Transfer --path tools/performances/AtomUI.Performance/Suites/Transfer
```

基线固定为 `c1876ca8bf2dfd283bf49417e5ebad9e2eda3454`。两侧使用同一份 Debug/net10.0 宿主和依赖，只为基线重编译 `AtomUI.Desktop.Controls/Transfer` 的历史 C#、AXAML。候选须通过 `--verify-transfer-states`。每轮每侧使用独立进程，先在单独控件上预热一次，再在 720 × 450 的 Headless 窗口里预选 128 行中的键 0–7，触发一次模板右移按钮。计数和分配只覆盖这次点击的同步路径。

| 判定项 | 基线 | 候选 |
| --- | --- | --- |
| 每轮原始源枚举、根选择事件次数 | 16、8 | 1、1 |
| 点击结果 | 左侧键 8–127，右侧及目标集合为 0–7，公开勾选为空，目标集合身份保留 | 同基线，并检查两侧实际勾选均已清空 |
| 回调时刻 | 记录旧版本的事件语义 | 两侧事件勾选及公开勾选均为空，目标集合已包含最终的八个键 |
| 点击分配 | 三轮字节数中位数 | 不高于同次实测基线中位数 |

`specialist.json` 保存三轮的双方原始数据。耗时和视觉节点供诊断。缺场景、缺轮次、错误基线或任一轮行为不符均不能取得通过回执。原定向 run 只在测试通过且当前输入、工具链与产物仍匹配回执时返回 `iteration-passed`。

### ListView 性能专项

`tools/performances/AtomUI.Performance/Suites/ListView/**` 和 `verify_listview.py` 触发 `performance-listview`。混合修改其他性能 suite 或测量宿主时，CLI 还会保留相应的专项或通用 performance 义务。

```bash
python3 scripts/verification/test.py check --id performance-listview -- python3 scripts/verification/performance/verify_listview.py
python3 scripts/verification/test.py run --scope iterate --path src/AtomUI.Controls.Shared/Data/ListCollectionViews --path src/AtomUI.Desktop.Controls/ListView --path tools/performances/AtomUI.Performance/Suites/ListView
```

基线固定为 `19631e65bfdd13ba114b902cb3cd7d000cd56885`。配对构建先还原 Shared 中的集合视图和虚拟化接口，再还原 Desktop 中的 ListView。临时基线输入对齐 `AutoScrollToSelectedItem`、`WrapSelection`、`ClipContentToCornerRadius` 的 `Is` 前缀，不改工作量和分配预算。`SelectCandidateList` 是未参与这九个场景的派生控件，两侧使用同一份当前实现，与当前 Select 和候选列表接口配套。构建时核对 Desktop 编译器实际引用的 Shared 路径，并核对测量目录中的两个历史程序集哈希。候选须通过 `--verify-listview-states`。

两侧使用同一 Debug/net10.0 宿主，每侧运行三轮独立进程，每轮交替先后顺序。每个场景预热 5 份，实测 12 份。九个场景覆盖默认列表、选中指示、禁用行、空列表、分组、过滤、排序、2,000 行分页和 Gallery 组合。每项候选总分配字节的中位数都须小于或等于该项基线；耗时和每根视觉节点数随原始轮次记录。回执的失效与复测遵循上文 Form 的规则。

ListView 专项向两侧宿主传入 `--listview-fixed-frames`。虚拟 UI 调度器、Avalonia 动画钟和合成器时钟一起推进。窗口显示后以及显式布局后各请求一个合成批次，每次推进两个 17 ms 间隔，并检查该批次已完成渲染。窗口关闭后在计数区间外再完成清理批次，避免上一个窗口的工作进入下一次采样。耗时仍用真实秒表。回执记录帧协议、已渲染批次数、宿主面板的测量和排列次数及尺寸，只有各轮两侧完成相同工作量才比较分配。Form 和 Transfer 继续使用各自原有采样方式。

### LineEdit 性能专项

`Suites/Input/InputScenarios.cs`、`Suites/Input/InputStateVerification.cs` 和 `verify_lineedit.py` 触发 `performance-lineedit`。Input 目录中的其他文件和共享宿主仍触发通用 `performance`。

```bash
python3 scripts/verification/test.py check --id performance-lineedit -- python3 scripts/verification/performance/verify_lineedit.py
python3 scripts/verification/test.py run --scope iterate \
  --path src/AtomUI.Controls/Input \
  --path src/AtomUI.Desktop.Controls/Input \
  --path src/AtomUI.Desktop.Controls/Tooltip/OverflowTip.cs \
  --path tools/performances/AtomUI.Performance/Suites/Input/InputStateVerification.cs
```

基线固定为 `ee66e18d46b86e53838e80d357351194f5f96a70`。先还原 Controls 的 Input 和 Localization/Common，核对
`AtomUILanguage` 与编译器 `AdditionalFiles` 中的历史 XLIFF，再还原 Desktop 的 Input 和 `Tooltip/OverflowTip.cs`，
核对 Desktop 的编译引用指向基线 Controls。两侧使用同一套当前 SearchEdit 宿主、装饰框和装饰框模板，
以匹配 AddOnDecoratedBox 的边框契约。验证码和数值输入控件位于 Desktop 的 Input 目录之外，两侧都使用当前
`Input/AbstractOtpInput.cs` 和 `Input/AbstractNumericUpDown.cs`，使这两个控件与各自的基类配套。LineEdit 主体、模板、公共文本输入、
OverflowTip 和语言资源仍按固定基线还原。候选必须通过 `--verify-input-states`。

两侧使用同一 Debug/net10.0 宿主执行 `--suite input --count 12`。每个进程按原顺序预热全部 27 项（每项 5 份），
再按相同顺序实测全部 27 项（每项 12 份）。共三轮，每轮交替先后顺序。回执保留双方的完整结果并校验场景顺序。
只对第 7 至 12 项 `LineEdit.Default`、`AllowClear`、`Reveal`、`Count`、`InnerLeftRight`、`OuterAddOns`
逐项比较三轮总分配字节中位数。每项均不得高于基线。耗时、视觉节点和其他 21 项的分配仅供诊断。
重测开始即撤销旧回执。失败、中断或回执失效时，定向验证保持 `pending`，重新通过专项和定向验证后返回 `iteration-passed`。

工具不提供 `--ignore-obligations` 或仅凭文字声明生成成功 receipt 的开关。NativeAOT publish 也不等于 UI 行为验证；
hover、滚动、裁剪、资源释放等仍保留原始复现条件和交互/生命周期检查。

依赖与 SDK 变更需要目标平台/TFM 验证；全量回归仍只在用户明确要求或发版时运行，focused 执行不会为了扩大范围自动运行全量。

## 全量、CI 和维护

```bash
# 仅在用户明确要求或版本发布时使用；默认不含端到端 AtomUI.Localization.IntegrationTests
scripts/run-full-regression.sh
# 仅用户明确要求包含端到端集成测试时使用；发版和变更范围不自动触发
scripts/run-full-regression.sh --with-integration

# 维护影响规则时的快速检查
python3 scripts/verification/test.py audit
python3 scripts/verification/test.py self-test
python3 scripts/verification/test.py metrics
```

`.github/workflows/verify-affected.yml` 只验证库，传入 `--without-gallery` 排除依赖 Gallery 的项目。
Gallery 由 `.github/workflows/verify-gallery.yml` 单独验证。前者在 PR 上按基线选择测试，保存短期紧凑报告；手动 workflow 的 full test phase
是 CI 例外，仍使用 `test.py --tests-only` 生成机器可读证据。agent 本地最终全量只使用带进度、ETA、继续收集失败的脚本。
全量脚本失败时通过 `[DIAGNOSTICS]` 输出系统临时目录中的项目日志路径，保留完整异常、断言与清理阶段的栈；
不得只根据测试名推断失败原因。成功项目日志自动清理，失败日志在完成排障后清理，不写入仓库测试产物目录。
CI 没有定期全量任务，不改仓库 branch protection；是否要求该 job 通过由仓库管理员配置。
该 job 明确命名为 `Selected tests and impact report`，使用 `--tests-only`，成功只表示选中的测试阶段通过；
专项义务仍保留在 JSON 中，必须由发布/平台检查单独覆盖。这个 job 不承担发布可用性 gate，不能把它的绿色结果
当成 NativeAOT、package 或平台行为已经验证。普通本地 `run` 不带此参数，专项未满足时仍返回 pending/退出码 2。

新增测试项目必须有生产路径映射；新增生产根必须有所有者或显式规则。audit 校验全仓库映射与测试项目发现，
不会因为当前 PR 没有触碰遗漏路径就放过新缺口。修改选择器时运行真实临时 Git 仓库和进程边界测试；测试必须
证明漏选、旧产物、空结果或错误输入会被识别，不能只断言配置文件包含某行文字。

收尾报告说明实际范围、命令、通过数量、耗时、复用情况、只有编译证据的消费者和未完成专项；Bug 修复同时提供
测试价值规范要求的测试处置与清理记录。CLI 成功仅是执行证据，不自动完成价值审查和修复验收。
若精确选择频繁退回整个 owner，先完善对应功能域与共享规则，再考虑拆分测试项目。按测试价值规范删除低价值或
临时测试，但不得靠削弱仍有效的契约或原始复现条件降低耗时；清理同步维护映射，不能忽略 gap 或零测试。

存量控件用例迁移前，runner 继续按当前映射选测。迁移某个区域时，更新映射以如实反映仍有的内核测试、编译覆盖及
适用专项，按本次改动记录控件验收证据。工具无法表达该区域的覆盖时，先处理选测与报告能力，再移除旧测试映射。

<a id="conditional-registration-backends"></a>

## Conditional registration backends

`src/AtomUI.Toolchain/Backends/ILLink8`、`src/AtomUI.Toolchain/Backends/ILC8`、
`src/AtomUI.Toolchain/Common/Registration` 与 `scripts/registration` 有独立的策略所有权。
这四个区域的 `tests: []` 表示目前没有可以直接证明其编译器闭包语义的常驻单测；
它不是忽略项，也不把其他后端的测试冒充为这些实现的覆盖。计划保留
`conditional-registration-engines`、`native-aot` 和 `package-layout` 专项义务；
即使编译成功或没有可选单测，也不能把结果称为后端验收通过。

已有测试继续属于其真实实现：`AtomUI.TypeMap.Linker.Tests` 验证官方 net10 后端的
元数据、物化和回执契约；`AtomUI.Build.Tasks.Tests` 验证工具身份、任务进程、链接输入
和发布回执；生成器测试验证生成的公共注册契约。修改这些模块时，现有区域映射仍选择
对应测试。Toolchain 的 Common 由相应 profile 编译复用，需验证真正消费被改文件的 Tasks、ILLink8、ILLink10
或 ILC8 构建入口。统一项目的默认 Tasks build 不等于验证其他 profile；只有 Common 的零测试计划不提供
全部工具 profile 的编译或运行证据。

`src/AtomUI.Toolchain` 根区域维护单一项目和 profile 接线，继续选择已有的任务宿主、生成器注入边界与
TypeMap 后端测试。`Common/Localization` 和 `Common/SourceGeneration` 分别选择其已有语言模型、代码命名与
资源 wrapper 测试；最长路径归属使这些规则不会吞并 ILLink8/ILC8 的按需专项边界。
策略中的 `toolchain-consolidated-source-deletions` 仅为工程合并保留旧路径删除的影响选择：Git 仍跟踪的
旧文件删除会触发原有 Tasks/TypeMap 测试。它不表示旧目录或项目仍存在，也不创建兼容源码副本。

专项按实际改动选择，不能用 .NET 10 单测或手工标记来注销 .NET 8 引擎义务：

| 影响范围 | 必须执行的专项与现有入口 |
| --- | --- |
| ILLink8 hook、Common binder、Core8 发布视图 | SDK 选择的官方 ILLink 8.x 真实 SDK trim；覆盖实例化、反射/type checks、泛型晚到达、static/signature-only 否定、传递闭包/循环/组请求、选中 thunk 的 builder 参数，以及实际执行和输出 PE；输入/模板变坏必须在 Mark 前失败。构建入口及冷消费要求见 [Toolchain 构建与验证](../../modules/toolchain/build-and-verification.md)和注册契约。 |
| ILC8 adapter、driver、upstream 或 maintainer bootstrap | 按 `src/AtomUI.Toolchain/Backends/ILC8/README.md` 构建固定源码/工具，并执行 `verification/verify_backend.py --compiler-output <owned-output>`；scanner 与 no-scanner、优化、原生表/GC/预初始化分别验证。该机制脚本只证明其实际执行的组合，正式字符串 ABI、SDK 输入、资源和冷包仍须独立消费。 |
| net10 混合 ABI bridge、SDK 输入/输出阶段 | 用预编译 net8-only 包验证所改 managed/NativeAOT/Browser 路径，记录原件→转换副本→实际引擎输入→正式输出→部署字节；纯 net10 不依赖桥工具且不改写；伪造 accessor、缺协议、未知模板和工具冲突须拒绝。Browser AOT 的 IL stripping 是新的编译输出阶段，不能与转换前 DLL 哈希混为一谈。 |
| 工具打包或消费 targets | 正常构建的 nupkg、全新包/HTTP cache、一次 restore、随后 `publish --no-restore`；不手工补 cache/包文件，不在消费者里构建 runtime 或工具。核对应用运行依赖不含工具，验证实际最终输出、平台启动与资源行为。 |

以上义务包含依赖主机和平台的多阶段检查，当前没有一个固定、无参数命令能完整验证全部
组合，因此没有在策略中把某个部分脚本登记为完整 `verifier`。runner 会保留 pending；
交付记录须逐项说明实际命令、输入版本、运行结果、未验证平台及临时测试清理。
不得注入旧日志或伪造 specialist receipt 使 pending 消失。临时消费者和探针仍按测试生命周期
规范在验证后删除；必要的短日志与版本摘要不进入默认测试集合。
