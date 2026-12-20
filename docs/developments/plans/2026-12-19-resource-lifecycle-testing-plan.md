# AtomUI 资源生命周期专项实施计划

版本 1.0 · 2026-12-19 · 规划基线 `6357935f2` · 首轮平台 macOS arm64

[设计方案](../specs/2026-12-19-resource-lifecycle-testing-design.md)定义 RL-01 至 RL-06、使用路径、测量方法及判据。
长期规则见[资源生命周期与泄漏测试规范](../../engineering/development/resource-lifecycle-testing.md)。
已完成 LIFE-01、独立原生 Demo 工程和首轮分批执行。逐控件覆盖、异常和待补工作以
[macOS 实测记录](../progress/2026-12-19-resource-lifecycle-report.md)为准。Gallery 只计集成，不能填补控件专属路径。

## 一、实施边界

- 第一阶段交付可长期维护的专项测试能力和首轮验证报告。先冻结被测产品，再建设专项。
  产品缺陷在报告中独立登记，首次基线中不混入修复。修复前后需能用同一场景重放。
- 本机具备 .NET SDK 11.0.100、.NET 10 运行时以及 `dotnet-dump`、`dotnet-gcdump`、`dotnet-trace`、
  `lsof`、`vmmap`、`leaks`、`xctrace`。工具存在仅是预检信息。附加权限、符号可用性和原生采集效果需由试点验证。
- 主线工作区不创建额外分支。常驻专项只保留设计允许的源码和文字材料。
  不调整产品对外 API 或包依赖。验收结果与正式发布决定分别记录。

## 二、任务和验收矩阵

每个任务使用下表中的稳定 ID。初始定义均为 `@1`。表中负责方为职责分工，实施时登记实际执行人。
平台中立任务产出一次，带 MAC 的任务须在实际 macOS 完成。所列验收点的实测记录由对应任务维护。

| 任务 / 责任范围 | 需求 | 消费的前置产物 | 交付及验收点 |
| --- | --- | --- | --- |
| LIFE-01 工程规范 | RL-06 | 当前测试与提交规则、本次长期维护决定 | AC-01 专项准入及反例检查生效。普通控件用例、临时产物和截图仍受原限制。 |
| LIFE-02 控件清单 | RL-01 | 候选产品程序集、源码、主题及 Gallery | AC-02 类型、宿主、路径和主题清单可重建。加入遗漏、重名、缺包和过期条目的样例能逐项报警。 |
| LIFE-03 测试基础设施 | RL-02、RL-05 | LIFE-01 准入和 LIFE-02 清单格式 | AC-03 操作可达、回收观测及自检有效，检测器能区分合法复用、故意保留和缺失证据。 |
| LIFE-04 控件试点 | RL-03 | LIFE-03 宿主和判定器 | AC-04 下表试点能独立启动和重放。每类资源存在正向释放证据及能被判定器识别的失败对照。 |
| LIFE-MAC-01 平台试点 | RL-04 | LIFE-04 试点和候选指纹 | AC-M1 真实窗口、文件描述符及原生分配观测可用，得到各类负载耗时、噪声与资源峰值，冻结首轮执行参数。 |
| LIFE-05 各控件模块 | RL-01、RL-03 | LIFE-02 类型索引、LIFE-04 试点模板 | AC-05 各批次的逐控件 Demo、专属路径与释放断言登记齐全。清单预演不存在无归属类型或空场景。 |
| LIFE-06 Gallery 集成工具 | RL-04 | LIFE-02 路由清单、LIFE-03 观测与报告接口 | AC-06 默认加载、完整挂载及混合导航可重放。缺页、缺示例、异常和非零残留均能阻止误判通过。 |
| LIFE-MAC-02 控件执行 | RL-02、RL-03、RL-04 | LIFE-05 全部场景、AC-M1 参数和平台能力 | AC-M2 对照设计第 7 节执行 L1–L4，逐项登记证据。发现缺陷继续独立批次，保留异常和所有缺口。 |
| LIFE-MAC-03 Gallery 执行 | RL-04 | LIFE-06 导航工具、LIFE-MAC-02 已完成批次清单及同一候选 | AC-M3 执行 L5，验证各路由、前代页面、关键内部对象与平台资源；异常按种子和实际序列复现。 |
| LIFE-07 验收报告 | RL-05 | AC-M2、AC-M3 的实际记录与 AC-02 期望清单 | AC-07 总表、逐控件明细、缺陷证据、未测范围和清理结果可复核。报告完整性与产品是否通过分别判定。 |

LIFE-01 与 LIFE-02 可独立开展。LIFE-05 按模块分批维护，LIFE-06 复用同一份观测逻辑。
清单合并、共享驱动和检测策略各由一个维护方串行修改。平台采样期间独占被测进程和桌面输入。
同一台机器不并行跑其他压力负载。Windows、Linux 的原生结果分别保留后续入口 `LIFE-WIN-01`、`LIFE-LINUX-01`，
待对应环境和范围明确后单独取证，不计入本次 macOS 通过数。

## 三、先落实专项准入与工具约束

### LIFE-01　规范与准入

1. 已将专项准入加入[单元测试与验收规范](../../engineering/development/test-value-and-lifecycle.md)，同步
   [协作规范](../../engineering/contributing/agent-guidelines.md)、[项目约定](../../../AGENTS.md)和
   [资源生命周期技能](../../../.agents/skills/atomui-resource-lifecycle/SKILL.md)。原有内核单测准入条件不变。
2. 检查 [staged_test_audit.py](../../../scripts/verification/affected/staged_test_audit.py)、
   [test_value_audit.py](../../../scripts/verification/affected/test_value_audit.py) 和
   [repository.py](../../../scripts/verification/affected/repository.py) 的路径与项目识别。
   专项显式登记到验证体系，验证发现逻辑不能依靠工程名称或路径遗漏来取得准入。
3. 用隔离样例验证允许最小生命周期场景，拒绝夹带普通控件快照、临时文件、嵌入图像、原始测量或二进制转储。
   核对专项不会进入[默认全量套件](../../../scripts/run-full-regression.sh)。变更提交前仍需正常执行 `audit --staged` 和 hook。
4. 约定长期维护责任。控件新增、改名、删除或新增资源入口时，同步增删类型到场景的映射。保留历史问题的最小复现路径；
   等价场景合并时记录替代的场景 ID 与覆盖理由。禁止仅为消除缺口而移除预期项。

### LIFE-02、LIFE-03　清单与执行器

- 采集被测版本、差异摘要、SDK、运行时、程序集指纹及实际主题清单。以当前产品产物重算设计第 3 节的类型分布。
  核对每个模块的公开和非公开类型、泛型消费方、非 Visual 资源目标、服务入口、内部宿主及组件文档。逐项解释与预估数量的差异。
- 从生产程序集和源码独立建立期望集合，场景注册表提供实际可执行集合。新增无 Demo 类型、同名异程序集类型、
  单路径缺一个主题、路由枚举遗漏、子进程崩溃、空报告、重复行、到期未结束必须使核验失败或不完整。
- 固定父子进程协议。父进程记录计划并分配唯一执行键。每项至少回传开始、触发状态、退出信号、回收计数和结果。
  子进程异常时父进程记录最后完成的步骤，继续其余独立批次，不能把之前的成功记录当作本轮结果。
- 自检含空宿主、正常释放、静态集合持有、持续事件订阅、未释放的受控资源、可淘汰缓存和只执行一半的场景。
  受控故障在隔离进程注入，检查后释放测试持有。保留内核测试中的等价能力，避免双份断言。

## 四、试点及规模化执行

### LIFE-04、LIFE-MAC-01　先验证检错能力

| 试点 | 关键触发方式 | 必须观察到的结果 |
| --- | --- | --- |
| Button、Slider | 空宿主对照、反复挂载、拖动中移除、再挂载操作 | 测试驱动不持有旧实例，捕获解除，重新操作无重复回调 |
| Watermark、NavNode | 资源通知中同步移除、共享字形换主、导航容器重建、旧令牌延迟释放 | 重入后当前绑定仍更新，旧源停止通知，旧宿主回收 |
| DataGrid | 长寿命集合、虚拟化、冻结列、移除列与列组、替换 ItemsSource | 分清缓存行和淘汰行，旧源和旧列不再持有网格 |
| Select、Popup、Window | 打开弹层后移除锚点、父窗口先关、重复开关 | 浮层及旧宿主释放，复用窗口仍可交互，核实真实平台窗口归属 |
| Upload、Image | 本地可控延迟、失败、取消、换源和迟到完成 | 自有流、图形资源和任务释放，借用对象不被误关 |

每类先选一个可复现路径，校准后跑全主题试点。记录启动成本、每百次耗时、内存峰值、最大稳定等待和各类对照波动。
按各类实测中位耗时乘执行量，加独立进程开销与长跑时间估算总工时。先核实诊断权限，再确定可用的根链和原生采样方式。
若已知保留无法检出，或阴性对照自身持续残留，先修正驱动。无法证明的原生项单独保留缺口，其他确定性检查可继续。
正式执行前冻结参数、场景版本和复测预算。调整后只复用输入和判据一致的证据。

### LIFE-05、LIFE-MAC-02　控件批次

| 批次 | 维护范围 | 专项补充 |
| --- | --- | --- |
| B1 | Core、Shared、基础控件、图标、字体与资源服务 | 生成图标逐类型实例化，绑定、主题租约、动效、图形缓存 |
| B2 | 常规、布局、导航、窗口 | 重排、换模板、节点复用、服务创建对象、原生窗口退出 |
| B3 | 数据录入与表单、ColorPicker | 选择弹层、验证、异步加载、上传取消和重试 |
| B4 | 数据展示、DataGrid | 大集合、视口滚动、分组、编辑、列与容器复用 |
| B5 | 反馈、其他、Extras 及剩余类型 | 通知队列、延迟关闭、注销和现有分类遗漏核对 |

以类型清单为准，每个类型指定一个负责批次，跨批次复用场景只记一次执行。逐批核对
`期望集合 − 有效实测集合` 及反向差集。先交付可以重放的故障清单。最终分母必须包括所有适用路径及主题。

### LIFE-06、LIFE-MAC-03　Gallery 集成

- 从[路由定义](../../../tools/performances/AtomUI.GalleryPerformance/Program.cs)和 Gallery 的真实导航清单双向核对。
  启动时核实进程路径、窗口及程序集与候选一致。使用相同输入分别验证默认延迟加载和绑定完成后完整挂载。
- [旧页面探针](../../../tools/performances/AtomUI.GalleryPerformance/GalleryAuditProbe.cs)仅作交叉验证。
  单独运行泄漏检查，避免截图参数切换执行分支。验证逐页往返、混合导航和窗口关闭三种退出边界。
  首轮记录重页面的列、节点及已卸载示例代际。异常记录种子、最短复现序列和保留链。

## 五、操作入口和交付检查

在有图形桌面的工作区根目录运行[专项入口](../../../scripts/verification/lifecycle.py)。
操作路径、负责人和新增用例要求见[独立 Demo 说明](../../../tests/AtomUI.ResourceLifecycle.Tests/README.md)。

```bash
python3 scripts/verification/lifecycle.py inventory
python3 scripts/verification/lifecycle.py self-test
python3 scripts/verification/lifecycle.py owners --select range-drag-detach
python3 scripts/verification/lifecycle.py owners --select group-ungroup
python3 scripts/verification/lifecycle.py windows --select icons
python3 scripts/verification/lifecycle.py stress --select widgets --repeat 20
python3 scripts/verification/lifecycle.py controls --variant '*'
python3 scripts/verification/lifecycle.py all --variant '*'
```

默认一次只跑 AntDesign.Light.Normal。用 `--output` 指定仓库外目录。多路径公用同一个 Demo 时按路径名选择。
`all` 遍历专项已登记场景。Gallery 独立取证。尚未提供断点续跑或全部使用分支的自动完备性证明。

### LIFE-07　验收报告

主报告放在 `docs/developments/progress/`，按类型和路径提供可检索的 Markdown 明细。以设计第 8 节为字段定义。
按任务版本、候选、运行证据和验收点关联每次观测。临时原始证据清理前先核对文本复现步骤和关键数值已保存。

- [ ] 期望集合中每个键有结果或明确的缺口原因。各批合计与总表一致，无合并时静默覆盖的重复行。
- [ ] 单独报告绝对残留和相对变化。逐项解释缓存所有者、容量、淘汰结果和未查明的持有者。
- [ ] 缺陷按根因归并，列出受影响的控件、主题、最小步骤、责任源码和复测方法。所有失败轮次均可追溯。
- [ ] 控件验证、平台验证、Gallery 验证独立签收。报告可以完整交付并明确存在泄漏，不能据此宣告产品通过。
- [ ] 核对仅剩可长期维护的源码、配置和文字记录。临时进程已退出，截图和内存转储未进入 Git。
