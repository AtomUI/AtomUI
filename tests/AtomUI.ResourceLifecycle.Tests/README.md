# AtomUI 资源生命周期专项

本工程独立引用工作区控件包和三套设计语言。`LifecycleApplication` 用原生桌面生命周期启动常驻监测窗口。
[DemoWindow.axaml](DemoWindow.axaml) 的根元素是 `atom:Window`。测试在第二个可见窗口操作，关闭后继续在同一进程检查。
启动页和独立对话框走产品自己的窗口入口。工程不引用 Gallery、GalleryKit 或无头平台。图片样本在内存生成，
上传缩略图还需本地预览 URI，该用例在系统临时目录创建样本并在退出时删除。
请在有图形桌面的环境串行运行。窗口会切换焦点，避免同时进行输入及其他桌面测试。

## 命令

在仓库根目录运行。使用仓库的开发目标框架和 Release 配置。默认主题为 `AntDesign.Light.Normal`。

```bash
python3 scripts/verification/lifecycle.py inventory
python3 scripts/verification/lifecycle.py self-test
python3 scripts/verification/lifecycle.py startup
python3 scripts/verification/lifecycle.py controls --select AtomUI.Desktop.Controls.Slider --repeat 20
python3 scripts/verification/lifecycle.py windows --select Slider
python3 scripts/verification/lifecycle.py windows --select icons
python3 scripts/verification/lifecycle.py windows --select icons --icon-batch 40
python3 scripts/verification/lifecycle.py owners --select range-drag-detach
python3 scripts/verification/lifecycle.py owners --select SliderThumb
python3 scripts/verification/lifecycle.py owners --select group-ungroup
python3 scripts/verification/lifecycle.py owners --select editable-cancel-commit
python3 scripts/verification/lifecycle.py owners --variant '*' --select columns
python3 scripts/verification/lifecycle.py owners --variant '*' --select operation-column-remove
python3 scripts/verification/lifecycle.py owners --variant '*' --select Dialog
python3 scripts/verification/lifecycle.py owners --variant '*' --select BackTopFloatButton
python3 scripts/verification/lifecycle.py owners --select changes --variant '*'
python3 scripts/verification/lifecycle.py owners --select ScrollViewer --repeat 3
python3 scripts/verification/lifecycle.py owners --variant PrimeNG.Aura.Dark.Compact --select Drawer
python3 scripts/verification/lifecycle.py stress --select widgets --repeat 20
python3 scripts/verification/lifecycle.py all --variant '*'
```

| 命令 | 运行内容 | 判读 |
| --- | --- | --- |
| `inventory` | 枚举产品程序集内具体、闭合的 Control 类型，核对公开类型和场景登记 | 建清单不启动桌面，也不计通过。 |
| `self-test` | 两个独立的真实窗口分别执行释放、静态持有、解除持有 | 四轮检查后的存活数依次为 0、1、0。所有实测命令也先做同一校准。 |
| `startup` | 观察 SplashWindow 的创建、平台句柄与关闭 | 只在应用启动时测一次。 |
| `controls` | 逐类型构造后放弃，挂载、隐藏、离树、换 DataContext 和重挂，最后移除 | 保留窗口，检查旧控件及模板后代。支持单类型、`icons`、`widgets`。 |
| `windows` | 首实例操作、同位置替换新实例、第二次操作、整个窗口关闭 | 默认将 `widgets` 和 `icons` 分进程执行。跟踪两代控件、数据上下文、窗口及原生句柄。图标使用各自工厂并切换 Spin/Pulse。 |
| `owners` | 执行下表的控件专属场景，按类名、完整类型名、路径或分组选取 | `regular` 跑常规场景。`isolated` 单独跑可能终止进程的 Dialog 路径。默认分进程执行两组。 |
| `stress` | 重复 `controls` 操作，校准后不主动 GC | 以自然采样观察堆、分配、RSS、线程和 Gen2 次数。存活不作失败判据。 |
| `all` | 顺序执行 startup、controls、windows、owners 和 stress，输出未观察类型 | 未观察内部类型要逐项解释。默认一次不能替代长时间压力或发布验收。 |

`--variant '*'` 展开三套设计语言的全部已登记变种。`--repeat` 指定每个主题的轮数，启动和校准只执行一次。
`--timeout` 是每个进程的外部超时秒数，默认 7200。长跑前按单轮耗时调整。`--output` 是仓库外的父目录，
默认在系统临时目录中建立本次私有目录。保存的计划、原始日志和汇总仅用于当次核查，提炼结论后删除。
进程中途退出也要核对未执行键。退出码 0 表示声明范围通过，1 表示断言失败，2 表示证据缺项，3 表示执行失败。
图标换窗默认每批 160 个。`--icon-batch` 可单独比较同时播放动画的图标数量对渲染与关闭的影响。
不同批量的结果单列，减少负载后的成功不能覆盖原有失败。

## 释放与复用回归

- `columns` 在同一张表中对每类列分别执行 20 次新增和删除。确认单元格已经生成后才记录弱引用。保持表格存活，逐类核对旧列及内容。单次删除入口为 `operation-column-remove`。
- `Dialog` 包括窗口及浮层反复开关、打开时离树、已发起关闭时离树和独立调用 `OpenAsync` 后移除定位目标。前两种离树时序可用 `isolated` 单独运行。断言内容退出视觉树、关闭次数和会话结果。
- `BackTopFloatButton` 覆盖换绑、同轮移除父子、复用滚动目标与重新挂载。保活目标，检查旧按钮回收。单独选择 `ScrollViewer` 可对比纯 Avalonia 兄弟节点在同轮移除和跨帧移除时的差异。
- `windows --select icons` 保留默认批量和帧超时，逐批执行旋转、脉冲、实例替换与关窗。对照时同时核对退出码、完成记录、预期路径和四轮回收数据。

## 新增独立路径

先读[工程规范](../../docs/engineering/development/resource-lifecycle-testing.md)和控件源码、基类、主题以及资源所有者。
把资源种类、获取点、真实触发方式、异步顺序、应释放者、保活者、退出时机和反向刺激写成独立的操作与断言。
同一控件的失败、取消、离树和重新挂载分别验证。不能从挂载成功推断所有交互已覆盖。

| 分组 | 维护入口与示例 |
| --- | --- |
| `owners` | [窗口和弹层](OwnerCases.cs)以及[上传](UploadCases.cs)。打开、关闭、重开、打开中移除、取消、重试、流归还。 |
| `interactions` | [指针和集合](InteractionCases.cs)。Slider 使用真实窗口内的路由指针事件与捕获，覆盖提交、禁用、捕获丢失和离树。未注入操作系统级硬件输入。 |
| `resources` | [资源、动画和虚拟化](ResourceCases.cs)及[异步操作](AsyncCases.cs)。保活旧源、发出迟到结果，断言旧回调不再写入。 |
| `workflows` | [复合流程](WorkflowCases.cs)。校验、提交、重置、换目标、同轮离树、跨帧离树和纯 Avalonia 对照。 |
| `layout` | [布局](LayoutCases.cs)。自适应、栅格、换父、重排、替换和遮罩。 |
| `composite` | [组合控件](CompositeCases.cs)。组合选择、上传触发器、浮层和局部主题。 |
| `parts` | [专用部件](PartCases.cs)。DataGrid 分组行、标题栏、标签页及跨根树形浮层。 |
| `state` | [状态切换](StateCases.cs)。日历、文本编辑、进度、图标切换、重新获得焦点与提交。 |
| `content` | [内容替换](ContentCases.cs)。分页、数值、选择、超链接、滚动和头像。 |
| `changes` | [状态变化](ChangeCases.cs)。选项分组、标签溢出、取消关窗、图片列表、筛选浮层、列编辑及取消表单校验。 |
| `teardown` | [部件移除](TeardownCases.cs)。操作列、可删除表单项、导航浮层内分组和离树字形的释放。 |
| `columns` | [列回收对照](TeardownCases.cs)。在同一张表中连续添加和移除 20 代文本、操作、详情和行排序列。分别记录旧列及单元格内容，保活表格后再释放。 |

每个 `Scenario` 登记目标类型、路径名和驱动方法。模板或组合中的协作类型在 [Participants.cs](Participants.cs) 登记。
运行器与日志检查器分别核对被测对象及每个指定部件。默认跟踪目标本身。保活宿主或使用框架对照时，
通过 `Subject` 明确实际应回收的类型，例如导航中的 NavNode 或纯 Avalonia 对照中的 Border。
支持直接用参与类型选择父场景。例如 `owners --select SliderThumb` 到达 Slider 切换多手柄场景。
`Observation.Tree` 记录检查点所在树中真实的控件类型。跨根、离树前被替换的对象需单独跟踪。
`Keep` 保留外部发布者，不能把待测对象意外捕获在同一个闭包里。旧对象仍在用时要验证其行为。
场景结束必须返回到调用者再检查弱引用，避免持有局部变量。等候实际事件和帧，固定延时只能补充观察。

保活条件下仍有残留的行保留失败标记。`after-release` 在不再保活外部源后重新测量，只用于归因。
独立复测时可给子进程设置 `ATOMUI_LIFECYCLE_HOLD`，指向仓库外尚不存在的信号文件。
发现存活对象后最多等 3 分钟，在此期间通过输出的进程号抓取堆证据，创建信号文件后继续运行。
原始转储、图像、日志不得入库。核查时明确区别已触发、已完成、被持有、发生无界增长这四件事。
