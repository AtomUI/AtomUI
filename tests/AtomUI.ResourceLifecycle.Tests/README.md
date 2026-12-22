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
python3 scripts/verification/lifecycle.py themes --select widgets --variant '*'
python3 scripts/verification/lifecycle.py owners --select ReactiveWindow
python3 scripts/verification/lifecycle.py owners --select full-screen-title-bar-remount
python3 scripts/verification/lifecycle.py owners --select tree-drag --variant '*'
python3 scripts/verification/lifecycle.py owners --select drag-stress
python3 scripts/verification/lifecycle.py owners --select motion-source-swap-detach
python3 scripts/verification/lifecycle.py owners --select autoplay-detach-restart --variant '*'
python3 scripts/verification/lifecycle.py owners --select autoplay-pause-source-restart --variant '*'
python3 scripts/verification/lifecycle.py owners --select presented --variant '*'
python3 scripts/verification/lifecycle.py owners --select forwarded-content-remount --variant '*'
python3 scripts/verification/lifecycle.py owners --select direct-parts --variant '*'
python3 scripts/verification/lifecycle.py owners --select boundaries --variant '*'
python3 scripts/verification/lifecycle.py owners --select owner-first --variant '*'
python3 scripts/verification/lifecycle.py owners --select retained-content --variant '*'
python3 scripts/verification/lifecycle.py owners --select removed-sibling-control --variant '*'
python3 scripts/verification/lifecycle.py owners --select removed-sibling-after-frame --variant '*'
python3 scripts/verification/lifecycle.py owners --select keep-content-same-turn
python3 scripts/verification/lifecycle.py owners --select remove-owner-clear-content
python3 scripts/verification/lifecycle.py owners --select keep-distinct-content
python3 scripts/verification/lifecycle.py owners --select avalonia-keep-distinct-content
python3 scripts/verification/lifecycle.py owners --select range-drag-detach
python3 scripts/verification/lifecycle.py owners --select SliderThumb
python3 scripts/verification/lifecycle.py owners --select group-ungroup
python3 scripts/verification/lifecycle.py owners --select editable-cancel-commit --variant '*'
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
| `inventory` | 枚举产品程序集内的非抽象 Control 类型，开放泛型登记定义，测量时验证实际闭合类型 | 每个公开非图标控件必须有自己的场景或启动路径。只作为其他场景的参与者不能通过清单检查。 |
| `self-test` | 两个独立的真实窗口分别执行释放、静态持有、解除持有 | 四轮检查后的存活数依次为 0、1、0。所有实测命令也先做同一校准。 |
| `startup` | 观察 SplashWindow 的创建、平台句柄与关闭 | 只在应用启动时测一次。 |
| `controls` | 逐类型构造后放弃，挂载、隐藏、离树、换 DataContext 和重挂，最后移除 | 保留窗口，检查旧控件及模板后代。支持单类型、`icons`、`widgets`。 |
| `windows` | 首实例操作、同位置替换新实例、第二次操作、整个窗口关闭 | 默认将 `widgets` 和 `icons` 分进程执行。跟踪两代控件、数据上下文、窗口及原生句柄。图标使用各自工厂并切换 Spin/Pulse。 |
| `owners` | 执行下表的控件专属场景，按类名、完整类型名、路径或分组选取 | `regular` 跑常规场景。`isolated` 单独跑可能终止进程的 Dialog 路径。默认分进程执行两组。 |
| `stress` | 重复 `controls` 操作，校准后不主动 GC | 以自然采样观察堆、分配、RSS、线程和 Gen2 次数。存活不作失败判据。 |
| `themes` | 在已挂载的同一批控件上切换设计语言、明暗与密度，再切回原主题，随后离树重挂 | 核对主题指纹、原窗口和挂载状态。记录中间主题及三个阶段的树，重复观察同一对象不能算多个独立实例。 |
| `all` | 顺序执行 startup、controls、windows、themes、owners 和 stress，输出未观察类型 | 未观察内部类型要逐项解释。默认一次不能替代长时间压力或发布验收。 |

`--variant '*'` 展开三套设计语言的全部已登记变种。`--repeat` 指定每个主题的轮数，启动和校准只执行一次。
`--timeout` 是每个进程的外部超时秒数，默认 7200。长跑前按单轮耗时调整。`--output` 是仓库外的父目录，
默认在系统临时目录中建立本次私有目录。保存的计划、原始日志和汇总仅用于当次核查，提炼结论后删除。
进程中途退出也要核对未执行键。退出码 0 表示声明范围通过，1 表示断言失败，2 表示证据缺项，3 表示执行失败。
图标换窗默认每批 160 个。`--icon-batch` 可单独比较同时播放动画的图标数量对渲染与关闭的影响。
不同批量的结果单列，减少负载后的成功不能覆盖原有失败。

## 释放与复用回归

- `tree-drag` 从实际标题坐标发送路由输入，分别松开指针、丢失捕获、拖动时离树及关闭窗口。保持窗口时仍应回收树、预览和装饰器。`drag-stress` 在同一窗口交替执行两种中断，共 20 代。
- `boundaries` 保活同一内容，依次挂入三个宿主，对比同轮清空与多渲染两帧。`owner-first` 对比先移除宿主再清空、原树重挂再替换。`retained-content` 分别保留 20 个不同内容，再对比重新挂载。这三组中的六条 `avalonia-` 路径与两条 `removed-sibling-` 路径都以 Avalonia Border 为回收目标。它们在启用了 AtomUI 的应用内运行，受应用级兼容处理影响，均参与失败计数。
- `forwarded-content-remount` 检查 ButtonSpinner 与 SplitButton 转发的调用方控件及其子节点没有被赋予宿主模板父级。移除宿主后换用数据模板，重挂后再清空，原内容必须能独立复用。该路径已包含在 `presented` 分组内。
- `direct-parts` 在测试端通过反射构造八个内部类型的确切实例。按真实帧验证内容或模板替换、旧事件失效、几何更新以及离树释放。预览浮层借用当前图片会话，窗口部件显式挂入 Demo。结果只说明这些实例在当前系统上的行为，不代表其他系统的窗口装饰、原生输入或宿主自动选择已经验证。
- 波纹池以 `leases` 记录借用次数。检查实际归还、复用数和按钮回收。池内允许存活的对象不能替代应回收对象的弱引用证据。
- `Carousel` 的默认活动源在应用失焦时暂停。分别验证前台自动播放、离树停止、再次挂载后继续播放，以及显式活动源的暂停、恢复与离树后订阅清零。前台累计等待和重新激活各限三秒，超时均保留失败结果。
- `editable-cancel-commit` 在同一张表格分别主动取消、主动提交、移出焦点后再调用取消、重新进入编辑后跨帧取消。逐次检查动作前仍在编辑、退出事件恰好一次、写入次数依次为 0、1、1、0，核对最终值并检查旧编辑器回收。失焦已经提交后，空闲时取消不应回滚上次提交。
- `confirm-show-dismiss`、`confirm-popup-content` 和 `confirm-popup-surface` 等待实际开窗信号，并记录宿主失活状态。主动关闭前已经消失的确认框仍按失败处理。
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
| `owners` | [窗口和弹层](OwnerCases.cs)以及[上传](UploadCases.cs)。打开、关闭、重开、打开中移除、取消、重试、流归还。全屏标题栏重套模板时保活窗口和应用控件，检查旧宿主与呈现器回收。关闭后保活应用控件，检查新宿主与窗口回收。 |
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
| `commands` | [命令](CommandCases.cs)。更换命令、离树后发布、重挂及复用发布者。检查旧消费者是否仍接收通知。 |
| `reparent` | [换主](ReparentCases.cs)。在两个存活面板之间迁移，分别触发每类控件的状态变化与重新挂载。 |
| `hosted` | [宿主内操作](HostedCases.cs)。更换内容、重新生成容器、开合浮层、退役反馈卡及重新定位。 |
| `containers` | [容器部件](ContainerCases.cs)。按类型触发 DataGrid 表头、行头、行、单元格和详情变化，另测断点、表单操作区、树装饰和穿梭项。 |
| `presented` | [内容呈现](PresentedContentCases.cs)。保活两份旧内容，同时验证同轮移除与先移除宿主。折叠面板、标签、展开器和自适应面板通过实际宿主或展开状态呈现。 |
| `internals` | [内部控件](InternalCases.cs)。从默认容器工厂、浮层、分页、过滤、菜单和窗口入口取得实例。 |
| `primitives` | [内部构造契约](PrimitiveCases.cs)。仅在测试端直接构造指示滚动器和位图替身，不计作产品模板命中。 |
| `direct-parts` | [内部部件直接验证](DirectPartCases.cs)。滚动内容层、图片预览工具栏及浮层、窗口缩放边缘、标题按钮、背景、视觉层裁剪和标题阴影。 |
| `transient`、`tree-drag`、`drag-stress` | [短期对象](TransientCases.cs)。退出动画、焦点、波纹、拖动及中断。 |
| `reactive` | [泛型窗口](ReactiveCases.cs)。校验激活、替换、清空、停用重入、关闭与平台句柄。 |
| `activity` | [运动状态源](ActivityCases.cs)。在活动期间切换继承的来源，检查旧源解绑、暂停、离树后通知与订阅归零。 |
| `boundaries`、`owner-first`、`retained-content` | [内容所有权](BoundaryCases.cs)。控制父子退出顺序、留存数量和重挂时机。 |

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
