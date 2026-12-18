# AtomUI 大版本 API Review 决策实施

继续实施 AtomUI 大版本 API Review 已经全部确认的设计方案。

本次任务是正式实施，API Review 已经结束，无需重新逐项评审或要求我重新确认已经批准的设计。

## 一、工作目录与关联仓库

主要工作目录：

/Users/chinboy/Projects/dotnet/AtomUI

关联工作目录：

/Users/chinboy/Projects/dotnet/AtomUI.GalleryKit

我已经明确授权同步修改 AtomUI.GalleryKit，以完成 #061、#248 及其他确实依赖 GalleryKit 的已确认决定，并允许通过本地预览 NuGet 包完成跨仓库验证。

两个仓库均不得自行提交、推送或发布。

参考项目源码目录：

/Users/chinboy/Projects/ReferenceProjects

优先使用本地参考项目源码，特别是匹配当前依赖版本的 Avalonia 源码。

## 二、首先恢复项目上下文

开始工作前，必须读取以下内容。

1. AtomUI 仓库根目录 AGENTS.md。
2. AtomUI.GalleryKit 仓库根目录 AGENTS.md。
3. $atomui-api-review 技能及相关参考文档。
4. $atomui-control-development-guidelines 技能及相关参考文档。
5. API Review 的完整评审台账。
6. 两个仓库当前分支、工作区状态、已有修改和未跟踪文件。
7. 根据实际涉及的模块读取项目要求的架构、主题、Token、资源生命周期、AOT、测试和代码规范文档。

API Review 技能位置：

/Users/chinboy/.agents/skills/atomui-api-review/SKILL.md

评审台账：

/Users/chinboy/Projects/dotnet/AtomUI/docs/developments/progress/2026-12-16-api-review-v6.3.5.md

该文档是本轮实施的唯一权威决策依据。

请先运行：

python3 /Users/chinboy/.agents/skills/atomui-api-review/scripts/review_progress.py docs/developments/progress/2026-12-16-api-review-v6.3.5.md

评审基线固定为：

- v6.3.5（3d1a78e4d）
- 评审目标版本 782406455

保持评审基线不变。

当前工作区已经有评审目标之后的正常演进，包括 Avalonia 12.2.2 升级。实施时以当前工作区源码为基础，保护这些已有修改，不得将工作区恢复到评审目标版本。

## 三、当前评审进度

评审已全部完成：

- 共 251 项
- 已确认 251 项
- 未确认 0 项
- 待实施 216 项
- 保留现状 32 项，其中 1 项已经验证
- 已实施、已验证、未提交 3 项

已实施的项目是 #001、#002、#004。

#003 已确认保留现状并完成验证。

编号中包含 180-T、187-T，不能仅按数字范围统计项目数量。

请从决策清单的实际状态实时统计实施进度。

注意 review_progress.py 统计的是设计确认进度，不能直接用它代替实施进度统计。

## 四、开发任务

按照评审台账中的最终确认方案，合理划分实施批次，完成剩余全部 216 项。

每一批必须完整落实相关设计，包括适用的：

- 公开和受保护 API
- AvaloniaProperty 注册字段
- CLR 属性包装
- 默认值与绑定模式
- 事件及事件参数
- 继承和扩展契约
- 内部调用链
- 状态同步及冲突处理
- 生命周期与资源释放
- 控件模板和主题
- 三种设计语言
- Token 定义、推导及生成器
- Semantic PART
- Gallery 示例及源码展示
- API 表格和 Token 表格
- 多语言资源
- 性能验证程序
- 测试及相关文档
- 构建工具、裁剪和 NativeAOT 相关契约

不要仅仅完成 API 改名，必须落实对应行为。

每一项都要核对其原始设计目的和最终确认条件。

### 决策读取原则

不能只读取台账前面的表格。

每项实施前同时核对：

1. 决策清单中的选项及摘要。
2. 评审详情中的最终确认契约。
3. 用户的补充意见及复议结果。
4. 实施与验收章节中的要求。
5. 关联项目的已确认决策。
6. 当前源码、主题、Gallery、测试和调用链。

用户最后确认的完整契约优先。

候选方案、早期建议、历史版本复现代码、临时原型及未确认的优化建议，不能作为已批准的方案直接实施。

发现已经确认的决定互相矛盾时，明确指出具体编号、冲突及影响，提交给我决策。其他不受影响的项目继续实施。

对于没有改变已确认设计的内部实现细节，自主作出合理工程判断，不需要逐项询问我。

## 五、核心设计原则

1. 这是大版本升级，设计优美性和易用性优先，不考虑旧版本兼容性和迁移成本。

2. 不增加兼容别名、废弃包装、旧 API 转发层或仅用于兼容的冗余类型。

3. 优先保证语义完整，在此基础上追求简洁。

4. 从普通开发者的真实使用视角实现 API，尤其关注 C#、AXAML、MVVM、数据绑定、样式定制和扩展开发体验。

5. 尊重 Avalonia 的设计惯例，同时保持 AtomUI 自身的一致性。

6. AtomUI 自有布尔属性使用 Is 前缀。框架规定的接口、基类成员及外部契约保留其规定名称。

7. 保留有价值的功能。不能因为实现困难而删除已确认应保留的能力。

8. 避免无意义的新类型、新抽象、重复属性和多余概念。

9. 不让普通开发者在 AXAML 中接触不必要的内部实现细节、抽象基类或技术概念。

10. 外部 API 简单自然，状态同步、生命周期管理和内部复杂度由框架承担。

11. 严格落实多个 API 同时配置时的优先级、默认行为、冲突处理、显式 null、重置和状态同步规则。

12. 不得通过内部赋值破坏用户绑定、样式优先级或现有资源引用。

13. 方法命名遵守项目规范：
    - On 用于派生类生命周期、状态变化及事件回调。
    - Notify 用于跨对象主动通知。
    - Handle 用于私有事件处理器。
    - 主动操作使用明确的动作动词。
    - 判断方法使用 Is、Has、Can。
    - 重新计算使用 Update。
    - 同步已有状态使用 Sync。

14. 保持独立工程判断，发现真实问题应主动调查和解决。

## 六、必须特别注意的最终复议决定

以下内容容易因为历史讨论和早期候选方案产生误解。

### #020 日期范围类型

DateViewerRange 统一更名为 DateTimeRange。

保留 sealed record 及两个可空 DateTime? 端点 Start、End。

同步共享类型、类型转发、DateViewer、日期范围选择器、Form、Gallery 及其他所有消费者。

### #199 Skeleton

IsActive 更名为 IsShimmerEnabled，默认 false。

新增 protected void UpdateShimmerState() 承接旧的实际重评能力。

恢复三个独立可覆盖的渐变画刷：

- SkeletonTokenKey.LoadingBackgroundStart
- SkeletonTokenKey.LoadingBackgroundMiddle
- SkeletonTokenKey.LoadingBackgroundEnd

必须与 #248 最终决定一致。

### #248 主题资源键

最终选择 B，只保留 TokenKey。

统一使用：

- SharedTokenKey
- XxxTokenKey

取消 SharedTokenKind 及各控件 XxxTokenKind，不保留兼容别名，不再提供两套重复资源键枚举。

DesignTokenKind 继续承担 Seed、Map、Alias 分类职责，不能误删。

每个控件的 XxxTokenKey 同时提供自有 Token 和可用全局 Token。

C#、AXAML、资源字典、动态资源、MarkupExtension、局部覆盖和控件作用域必须使用一致的实际资源身份。

保持真正全局资源、控件作用域内有效全局值和控件自有资源三种语义。

不要求维护跨版本稳定的枚举编号，不建立历史编号保留表或兼容映射表。

同步生成器、Schema、运行时资源解析、TypeMap、工具链、所有主题、Gallery、GalleryKit 和测试。

必须验证局部覆盖、动态更新、移除回退、错误 owner、错误 Token 名称、裁剪与 NativeAOT。

具体契约以台账 #248 为准。

### #249 抽象基类

最终选择 B。

支持第三方完整实现的抽象基类使用 protected 构造函数。

六个框架内部专用继承层使用 private protected 无参构造函数：

- AbstractCountBadge
- AbstractDotBadge
- AbstractRibbonBadge
- AbstractFloatButton
- AbstractBackTopFloatButton
- AbstractCircleProgress

保留类型的 public abstract 声明。

其他需要统一调整的十二个 public 构造函数和 DataGridColumn 的 protected internal 构造函数，严格按照台账明细处理。

保留可供外部开发者使用的具体控件构造函数和完整派生入口。

不额外开放圆弧内部几何协议，不增加新的友元程序集授权。

## 七、已有实施现场，必须先检查并接续

上一轮开发已经被我主动中止。

目前工作区存在尚未完成整批验收的正式源码修改。

这些修改需要保留、审查、修正和接续，不能一律撤销，也不能直接视为已完成。

交接时 AtomUI 工作区实际状态：

- 当前分支 release/6.0
- HEAD 为 baa1e6e5c
- 相对远程已有 1 个本地提交
- 86 个已修改文件
- 1 个已删除文件
- 4 个未跟踪文件
- 暂存区为空

已有本地提交属于原工作区现场，不得改写、撤销或推送。

四个未跟踪文件包括：

src/AtomUI.Controls.Shared/Dates/DateTimeRange.cs

src/AtomUI.Desktop.Controls.DataGrid/Column/DataGridFilterEvaluator.cs

src/AtomUI.Desktop.Controls/Primitives/FeedbackStack/FeedbackHoverPauseMode.cs

src/AtomUI.Desktop.Controls/Primitives/InfoPickerInput/RangeEndpoint.cs

被删除的原 DateViewerRange.cs 与 DateTimeRange.cs 更名有关。

AtomUI.GalleryKit 交接时工作区干净，当前 HEAD 为 8743a8c，尚未开始正式修改。

请重新执行 git status 和 git diff，以实时现场为准。

### 7.1 消息与通知

涉及：

#005、#006、#007、#009、#010、#011、#012、#014、#246

已经开始修改：

- IMessage
- IMessageManager
- INotification
- INotificationManager
- Notification
- MessageCard
- NotificationCard
- WindowMessageManager
- WindowNotificationManager
- FeedbackStack
- FeedbackStackPresenter
- IFeedbackStackItem
- FeedbackLifetimeScheduler
- FeedbackHoverPauseMode
- 部分 Gallery 及性能验证调用

已完成部分实现：

- 接口属性默认实现
- Notification 构造函数和继承能力
- 按对象引用关闭请求
- NotificationCard.IsCloseRequested
- IsProgressBarEnabled
- HoverPauseMode 四种暂停策略
- 动态修改托管卡片 Expiration
- 超长 TimeSpan 的计时处理

已有阶段性验证：

执行过：

dotnet build tools/performances/AtomUI.Performance/AtomUI.Performance.csproj -f net10.0 --no-restore

当时构建通过，0 警告、0 错误。

执行过：

dotnet .artifacts/bin/Debug/net10.0/AtomUI.Performance.dll --verify-message-states --verify-notification-states

两个状态验证均通过。

已有真实缺陷复现：

1. 托管通知原时长 2 秒，修改为 55 毫秒后，旧实现等待 150 毫秒仍未关闭。
2. 两个管理器传入 TimeSpan.MaxValue 时均抛出 OverflowException，并残留已经入队的卡片。

修改后的临时 Headless 验证中，使用 Dispatcher.UIThread.MainLoop 驱动真实计时器，动态修改时长场景已经能够正常关闭，两个管理器接受 TimeSpan.MaxValue 不再抛出原异常。

注意单独调用 Dispatcher.UIThread.RunJobs 不足以验证 DispatcherTimer 到期行为。

仍需重点完成：

- 四种 HoverPauseMode 的完整行为验证。
- 静止指针切换模式、堆叠状态及布局变化。
- 卡片间隙命中与整组暂停。
- 暂停期间新增卡片。
- 动态时长、永久通知与有限时长互相切换。
- 暂停期间修改时长及进度恢复。
- 重套模板、短暂重挂、持续离树与释放。
- 手动关闭、淘汰、回调重入及只调用一次。
- 同一个请求对象多次 Show 后的单条关闭范围。
- 当前初步实现按引用关闭最早的活动匹配卡片，需要结合台账核对和验证此边界。
- 检查 TimeSpan.MaxValue 的长期调度、暂停及恢复行为。
- 检查 Gallery 示例和真实编译 AXAML。
- 更新相关正式文档及历史性能基线适配脚本。
- 检查 scripts/verification/performance/verify_notification.py 对旧版 ShowProgress 和 IsShowProgress 的适配，避免新成员名导致历史测量失效。
- 复核调度器性能、重入和资源释放。

不得将已有阶段性通过视为整批验收完成。

### 7.2 日期与时间选择器

已经开始涉及：

#020、#023–029、#055、#057–059

已经修改部分共享日期模型、InfoPickerInput、RangeInfoPickerInput、DatePicker、RangeDatePicker、TimePicker、RangeTimePicker、主题、Gallery、本地化、文档及验证代码。

包含 DateViewerRange 更名和 RangeEndpoint 新类型。

临时验证日志显示最后一次第一批外部原型通过 115 项检查。

此前出现过取消编辑和活动端点相关的失败。请检查原始失败、后续修正及验证条件，确认没有通过弱化测试掩盖失败。

尚未完成正式整批验收和台账状态更新。

继续完成其余日期与时间相关决定，包括：

#017–029、#050、#052–059、#227、#242、#243

以台账实际内容和现有修改为准。

### 7.3 DataGrid

已经开始涉及：

#030–035、#046、#048、#049

部分修改已经覆盖筛选 API、委托、字段冲突检测、筛选参数、排序回调、Token、主题、Gallery 和文档。

新增 DataGridFilterEvaluator.cs。

修改前发现过：

- SetFilter(field, null) 抛出 ArgumentNullException。
- 同字段不同筛选委托的冲突被忽略。
- 禁止用户排序时程序排序也受到错误限制。

已有阶段性证据：

- 筛选外部临时原型通过 39 项检查。
- DataGrid 定向测试通过 53 项，失败 0 项，跳过 0 项。
- 阶段性构建通过。

请复核具体测试覆盖和最终工作区状态。

尚需完成冻结列、隐藏列、显示顺序、权限、自动生成列等相关决定，特别注意 #036–043。

不要将第一批筛选测试通过当作整个 DataGrid 批次完成。

### 7.4 Token 系统

#248 尚未正式完成产品代码切换。

交接时已修改：

tests/AtomUI.Generator.Tests/Registration/TypeMapIntegrationTests.cs

新增或调整的测试：

Generated_Token_Extension_Uses_The_Same_Keys_As_Local_Overrides

该测试在旧实现上已经实际失败，属于需要解决的明确复现。

不得删除或弱化这个失败用例来获得绿色结果。

请检查临时生成器修改脚本，但不要未经审查直接执行。

当前 AtomUI.GalleryKit.Desktop 6.4.0-preview.4 的程序集实际引用 SharedTokenKind、SideNavTokenKind，并使用历史双枚举生成结果。

完成 #248 时必须同步 GalleryKit 源码及生成结果，使用新 AtomUI 产物进行本地 NuGet 包验证。

不得为了让旧 GalleryKit 二进制继续运行而保留 TokenKind 兼容别名。

GalleryKit 中的 GalleryCodeViewer 已经迁移出 AtomUI 主仓库，因此 #061 应在 GalleryKit 中实施，并同步检查主仓库消费者。

## 八、上一次开发留下的临时验证材料

以下系统临时目录在中止时仍然存在，可能包含可以复用的原型、脚本和验证日志：

/tmp/atomui-api-implementation.GW2AND4h

/tmp/AtomPickers.iN5uEvlx

/tmp/atomui-grid.P2dWImau

/tmp/atomui-keys.P4db2HAr

分别对应：

- 消息与通知、通用 Headless 原型、构建协调脚本。
- 日期与时间选择器。
- DataGrid 筛选及测试结果。
- Token 统一的失败测试和准备中的脚本。

其中可重点查看：

- atomui-api-implementation.GW2AND4h/probe/Program.cs
- atomui-api-implementation.GW2AND4h/pre
- atomui-api-implementation.GW2AND4h/loop
- atomui-api-implementation.GW2AND4h/b1
- atomui-api-implementation.GW2AND4h/st1
- AtomPickers.iN5uEvlx/test1.log
- AtomPickers.iN5uEvlx/test2.log
- AtomPickers.iN5uEvlx/test3.log
- atomui-grid.P2dWImau/filter
- atomui-grid.P2dWImau/firstbatch
- atomui-grid.P2dWImau/results/gridfilter.trx
- atomui-keys.P4db2HAr/before.log
- atomui-keys.P4db2HAr/before.trx
- atomui-keys.P4db2HAr/tokens.py

临时目录可能被操作系统清理，不应将其视为永久依赖。

临时原型和脚本均需审查后复用。完成对应验收后按项目规定清理本次任务专属临时产物，并对清理后的正式源码重新进行必要验证。

不得删除无关临时目录或其他任务的文件。

## 九、建议实施批次

按依赖关系合理分批，允许根据真实源码调整批次，但必须覆盖全部待实施编号。

建议划分如下。

### 第一批：完成已有实施现场

优先审查并收敛上一轮已经开始的修改。

- 消息与通知
- 日期与时间选择器第一阶段
- DataGrid 筛选第一阶段
- Token 统一的失败测试及依赖分析

优先恢复稳定可构建、可验证的工作区。

### 第二批：公共基础设施与跨模块契约

- #248 统一 TokenKey
- #249 抽象基类
- #060 通用布尔属性
- #061 GalleryCodeViewer
- 相关生成器、运行时、GalleryKit 及公共基础设施

#248 影响范围较大，必须做好所有消费方的同步调整，避免长时间留下不可编译状态。

### 第三批：日期、时间、日历及表单值

- #017–029
- #050–059 中待实施的决定
- #227 DateViewer
- #242–243 Calendar
- 与日期、时间范围值相关的 Form 集成

### 第四批：DataGrid、ListView 和共享数据层

- #030–049 中待实施的决定
- #118–123
- #247

### 第五批：弹层、对话框和引导

- Upload
- 弹层宿主选择
- Dialog
- MessageBox
- Tour
- Popup
- PopupConfirm
- ToolTip
- Drawer
- SplitView
- ArrowDecoratedBox

### 第六批：表单、输入和候选列表

- Form 和 FormItem
- Mentions
- AutoComplete
- Select
- TreeSelect
- Cascader
- CandidateList
- 输入附件
- SearchEdit
- TextArea
- NumericUpDown
- OtpLineEdit
- ComboBox
- RadioButtonGroup
- CheckableTagGroup

### 第七批：按钮、导航和交互控件

- Button 及各派生控件
- HyperLinkButton
- SplitButton
- DropdownButton
- FloatButton
- ToggleSwitch
- Slider
- ButtonSpinner
- Menu
- Breadcrumb
- TopNav
- Pagination
- OptionButton
- TabControl
- ListBox
- ScrollBar 和 ScrollViewer

### 第八批：数据展示、布局和反馈控件

- Avatar
- Timeline
- Collapse
- Expander
- HighlightableTextBlock
- SelectableTextBlock
- HyperLinkTextBlock
- Descriptions
- CompactSpace
- CardGridItem
- ImagePreviewer
- Statistic
- TimerStatistic
- ProgressBar
- QRCode
- Separator
- Skeleton
- Segmented
- Rate
- Badge
- Steps
- Carousel
- BorderBeam
- GroupBox
- Alert
- Tag
- Spin
- Result
- Empty
- MarqueeLabel
- Masonry
- ColorPicker 及 GradientColorPicker

该分组仅用于安排工程顺序。

实施前必须根据台账实际待实施编号建立覆盖映射。不能因为上述分组遗漏了某个控件名称，就跳过对应决策。

同一批次范围过大时继续拆分为可独立编译、独立验证的小批次。

## 十、每批实施的固定要求

每批开始前：

1. 列出本批涉及的明确编号。
2. 核对每项最终契约、关联项和验收条件。
3. 检查现有修改是否已经实现其中一部分。
4. 明确本批完成条件、真实剩余和排除范围。
5. 对已有缺陷先保留原始触发条件进行复现。

实施过程中：

1. 优先处理根因。
2. 不保留无意义的兼容层。
3. 保持源码、主题、生成器、Gallery 和文档一致。
4. 及时检查受影响的外部调用和生成代码。
5. 防止多个并行批次互相覆盖修改。

每批完成后：

1. 执行受影响模块构建。
2. 执行精确定向测试。
3. 对新功能或缺陷进行必要的临时验证。
4. 涉及 C# API 时验证独立消费程序集。
5. 涉及 AXAML 时验证真实编译型 AXAML。
6. 涉及 MVVM 时验证实际双向绑定、状态同步、显式空值、回填、重置及重入。
7. 涉及主题时验证模板生效、局部覆盖、动态更新和恢复。
8. 涉及交互时验证真实输入、命中测试及用户可观察行为。
9. 涉及资源生命周期时验证重挂、释放、取消订阅和必要的 GC 行为。
10. 涉及生成器、反射、裁剪或注册机制时进行相应 AOT 验证。
11. 清理该批临时测试和专用产物。
12. 对清理后的工作区重新进行必要模块验证。
13. 执行 git diff --check。
14. 将真实实施和验收结果同步写入原评审台账。

未经实际验证，不得声称已经通过。

不能仅凭编译成功就认定行为正确。

## 十一、实施台账更新规则

继续使用原来的评审台账，不要另建一份重复的实施台账。

每批更新：

- 已完成的具体编号。
- 对应最终 API 签名和实际修改。
- 必要的行为、默认值及同步规则。
- 受影响的主要模块。
- 实际验证命令和结果。
- 测试通过数量、失败情况。
- 临时原型及清理情况。
- 未覆盖范围、剩余风险或真实阻塞。
- 是否已经实施、验证、提交。

建议状态：

- 待实施
- 已实施、待验证
- 已实施、已验证，未提交
- 保留现状
- 保留现状，已验证

保持台账格式能够被 review_progress.py 正确解析。

不要将已经开始修改但尚未满足验收要求的项目标记为已实施、已验证。

每批结束后实时汇报：

API 实施｜本轮共 216 项｜已完成并验证 X 项｜实施中 Y 项｜待实施 Z 项｜当前批次及编号

其中 X、Y、Z 按互不重叠的项目统计，三者之和为 216。

原来已经完成的 #001、#002、#004 不重复计入这 216 项。

保留现状的 32 项需要在关联变更中保护其行为，但不重复计算为新增实施工作量。

## 十二、测试和验收约束

严格遵循仓库 AGENTS.md 及相关测试规范。

默认使用：

python3 scripts/verification/test.py run --scope iterate --path <明确的模块路径>

或针对模块的：

dotnet test <具体测试项目> --framework net10.0 --no-restore --filter '<精确过滤条件>'

禁止自行执行：

- 本地 change scope
- affected-wide regression
- 全量回归
- 每次修改后重复整套 AOT 发布

除非我另行明确要求。

对同一份稳定源码、依赖和构建配置复用已经有效的验证产物。

具体控件验收原则上使用临时测试，验收后清理。永久单元测试仅用于符合项目准入标准的内核契约。

功能缺陷必须有修改前的失败证据、修改后的通过证据以及清理后的最终模块验证。

不能为了测试通过而删除断言、降低标准、绕过诊断、隐藏警告或修改验收目标。

## 十三、主题和控件实现硬约束

1. 能够通过 AXAML ControlTheme 等价表达的模板和样式绑定，优先使用 ControlTheme。

2. 代码绑定仅用于 ControlTheme 确实不能表达的场景，并说明具体原因。

3. Transitions 必须放在 ControlTheme 的 Style Setter 中。

4. Semantic PART 样式定制必须使用生成器产出的专用 Style 类。

5. 不允许在 Gallery 或测试中通过查找节点后手动赋值来绕过失效的 Semantic PART Style。

6. Gallery 示例必须使用当前 GalleryKit 的正式组件和组织规范。

7. 设计语言应按照已确认决定提供默认模板、默认图标和必要的视觉兜底。

8. 所有公开和受保护 API 按项目注释规范提供英文 XML 文档。

9. C# 控制流语句必须使用大括号。

10. 同步处理绑定失效、内存泄漏、异步竞争、重复订阅和生命周期问题。

## 十四、允许使用并行子代理

我明确授权使用子代理并行处理独立模块。

所有子代理必须继承主代理当前使用的模型和推理强度，不能自行降级。

主代理负责：

- 批次规划和编号覆盖。
- 模块划分和依赖协调。
- 跨模块契约一致性。
- 共享文件的修改协调。
- 构建资源协调。
- 最终代码审查与验收。
- 统一更新评审台账。
- 统一向我报告进度。

子代理不得自行提交、切分支、创建 worktree 或覆盖其他代理的工作。

多个代理共用工作区时，必须避免并发写入相同构建产物。可以复用或重新实现临时构建锁。

对于 #248 这样的全局生成器调整，需要由主代理统一协调切换时机。

并行开发不能降低验证标准。

## 十五、Git 和工作区强制约束

1. 使用两个仓库当前工作目录和当前分支。

2. 不得自行创建分支。

3. 不得自行创建 worktree。

4. 不得通过临时 clone、隔离副本等方式绕过工作区约束。

5. 不得自行执行 git add、git commit、git push。

6. 不得自行执行 amend、rebase 或改写历史。

7. 不得使用 git reset --hard、git clean、git restore、git checkout 等操作丢弃当前工作区内容。

8. 不得自行 stash 当前修改。

9. 保留现有全部修改和未跟踪文件。

10. 不得发布 NuGet 包到外部源。

11. 允许为已授权的跨仓验证生成本地预览包，不得污染正式发布流程或把本机专用路径写入正式工程。

12. 不得新增跨仓库 ProjectReference。GalleryKit 继续遵守其 NuGet 依赖边界。

13. 任何提交、推送、正式发布均需要我之后单独明确授权。

## 十六、工作方式

不需要重新介绍整个 API Review 流程。

不需要重新给出每个问题的三个候选方案。

不需要每完成一批就询问我是否继续。

按照已经确认的设计持续推进，合理分批完成全部剩余工作。

允许在工程内部自主选择合理的技术实现，但不能擅自改变已经确认的公开 API 设计和行为契约。

如果遇到阻塞，先调查根因并尝试合理解决。单项阻塞只影响实际依赖它的范围，其他独立工作继续完成。

控制调查范围，避免无证据地扩大任务。

每批给出简洁、准确的实际进度，明确已完成、剩余、验证结果和需要关注的问题。

不要将部分完成描述为全部完成，也不要将原型验证描述为正式产品已经验收。

## 十七、现在开始

请先恢复上下文，核对当前 Git 工作区、完整台账和上一轮遗留修改。

使用 review_progress.py 核实设计确认进度，并单独统计 216 项实施进度。

根据实际依赖关系制定完整的分批实施计划，然后直接开始接续开发。

优先收敛当前已有代码修改及其验证，再持续推进后续批次。

最终目标是完整实施并验证所有已经确认且待实施的 216 项 API 决策，同步更新评审台账。

不要自行提交。
