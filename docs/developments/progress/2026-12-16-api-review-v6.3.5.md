# AtomUI API 易用性评审

对照 `v6.3.5`（`3d1a78e4d`）与 `782406455`。评审后的工作区修改单独记录，基线保持不变。
每次讨论一个设计问题，按编号记录选择及其具体含义。确认后先列为待实施，收到「开始实施」指令后合批处理。
实施、验证和提交分别记录。

每次开始或恢复 API Review 时，先按下表实时计数，用一行播报「共 N 项｜已确认 M 项｜还剩 R 项（含当前项）｜当前 #编号 主题」。
每个可独立决策的设计问题计一项，同一决定关联的属性、注册字段和示例合计一项。总数按清单中的有效编号统计，剩余数等于总数减去已确认数。
当前正在讨论、待评审和暂缓的项均计入剩余。已确认且待实施的项不再计入剩余评审。新议题先核对现有条目，确需拆分或新增时再更新清单和总数。

## 实施时如何核对决定

本记录是这轮 API Review 的实施依据。恢复工作时先读[决策清单](#决策清单)，再按编号核对已确认的补充说明、关联决定和[实施与验收](#实施与验收)。以用户最后确认的完整契约为准，不能只看选项字母。候选方案、原型结果和未确认的优化建议均不视为已批准的变更。

- 实施前列出本批涉及的编号和依赖，逐项核对成员归属、签名、默认值、绑定语义、交互时机与明确排除的行为。已决定保留现状的契约也要保护。
- 关联项可以合批实现，验收仍按编号核对。记录每项的实际变更、验证依据和未覆盖范围，实施、验证、提交分别更新。临时原型通过不等于产品已验证。
- 发现决定互相矛盾或实现必须偏离已确认契约时，先说明受影响的编号、证据和可选处理，等用户确认后再改变该部分。其余独立项按原决定执行。

## 大版本评审原则

以 API 设计的优美性和易用性为首要标准，不将旧版兼容性和迁移成本纳入方案取舍。
按 [API 命名规范](../../engineering/development/code-style-guidelines.md#api-命名) 优先保证语义完整，再追求简洁。从常见的 C#、AXAML 和 MVVM 用法判断命名是否自然、类型与行为是否一致、调用方能否少写代码。
多个入口应各自解决明确的使用场景。避免仅为保留旧用法而增加重载、别名或隐式转换。
按 [API 方案比较](../../engineering/development/control-development-guidelines.md#api-方案比较) 至少比较 3 个经过逐一调研的实质性方案，每个方案提供同场景代码、优缺点和证据，再说明推荐理由及改选条件。
每项删除建议都按 [API 删除评审](../../engineering/development/control-development-guidelines.md#api-删除评审) 说明职责冗余的证据。仅发现实现缺陷时，优先给出保留能力的修复方案。

## 决策清单

| 编号 | 评审对象 | 选择 | 待评议题或已确认契约 | 状态 |
| --- | --- | --- | --- | --- |
| 001 | Message 构造函数 | C | 恢复 v6.3.5 的五参数签名及默认值，保留单参数构造与选项的 `init` 写法。 | 已实施、已验证，已提交 |
| 002 | Message 继承 | B | 取消 `sealed`，允许业务类型派生。 | 已实施、已验证，已提交 |
| 003 | Message 属性通知 | A | 维持移除 `INotifyPropertyChanged`，正文只读，展示时读取一次配置。 | 保留现状，已验证 |
| 004 | MessageCard 关闭请求 | C | 新增可绑定的 `IsCloseRequested`，为真时调用 `Close()`。保留只读 `IsClosing`、`IsClosed`，请求复位不重开。 | 已实施、已验证，已提交 |
| 005 | IMessageManager 单条关闭 | B | 增加 `Close(IMessage message)`，按对象引用匹配。不存在或已关闭的消息可安全忽略。保留 `DestroyAll()`。 | 已实施、已验证，已提交 |
| 006 | Notification 构造函数 | C | 采用 `Notification(string title, object? content = null, NotificationType type = NotificationType.Default)`。其他选项通过 `init` 设置。 | 已实施、已验证，已提交 |
| 007 | Notification 继承 | B | 取消 `sealed`，允许业务类型直接继承 `Notification`。 | 已实施、已验证，已提交 |
| 008 | Notification 属性通知 | A | 维持移除 `INotifyPropertyChanged`、`PropertyChanged` 和 `OnPropertyChanged`。管理器在展示时读取一次配置。 | 保留现状 |
| 009 | INotification 默认实现 | C | 只要求实现 `Title` 和 `Content`。其余八项提供默认实现，`Notification` 仍显式公开全部属性。 | 已实施、已验证，已提交 |
| 010 | IMessage 默认实现 | B | 只要求实现 `Content`。其余四项提供默认实现，`Message` 仍显式公开全部属性。 | 已实施、已验证，已提交 |
| 011 | NotificationCard 关闭请求 | C | 沿用第 004 条的设计，新增可绑定的 `IsCloseRequested`，为真时调用 `Close()`。保留只读 `IsClosing` 和 `IsClosed`，请求复位不重开。 | 已实施、已验证，已提交 |
| 012 | INotificationManager 单条关闭 | B | 增加 `Close(INotification notification)`，沿用第 005 条的对象引用匹配规则。忽略不存在或已关闭的通知，保留 `DestroyAll()`。 | 已实施、已验证，已提交 |
| 013 | NotificationCard 构造函数 | A | 接收 `WindowNotificationManager` 的构造函数保持 `internal`。独立卡片使用公开无参构造函数，托管通知通过 `Show` 展示。 | 保留现状 |
| 014 | 通知倒计时进度条开关 | B | `INotification`、`Notification` 和 `NotificationCard` 统一使用 `IsProgressBarEnabled`，卡片注册字段改为 `IsProgressBarEnabledProperty`。 | 已实施、已验证，已提交 |
| 015 | Notification.OnClick 触发时机 | A | 保留主指针完成有效点击后才触发回调的行为。右键、拖出、子按钮操作和嵌套卡片点击不触发外层回调。 | 保留现状 |
| 016 | TimePicker 单值时间类型 | A | `SelectedTime`、`DefaultTime` 和 `PickerDisplayTime` 统一保留 `TimeOnly?`。 | 保留现状 |
| 017 | RangeTimePicker 范围绑定 | C | 保留 `SelectedRange`（`TimeRange?`），增加可独立双向绑定的 `StartTime`、`EndTime`（`TimeOnly?`）。由控件负责同步，无需 ViewModel 桥接。 | 已实施、已验证，已提交 |
| 018 | RangeTimePicker 默认值 | C | 保留 `DefaultRange`（`TimeRange?`），增加 `DefaultStartTime` 和 `DefaultEndTime`（`TimeOnly?`），由控件协调两种配置。支持单端初始化与重置。 | 已实施、已验证，已提交 |
| 019 | RangeDatePicker 范围绑定 | C | 保留 `StartDateTime` 和 `EndDateTime` 的独立双向绑定，新增整段双向绑定 `SelectedRange`（`DateTimeRange?`，见第 020 条），由控件负责同步。 | 已实施、已验证，已提交 |
| 020 | 日期范围类型命名 | C | 将 `DateViewerRange` 统一更名为 `DateTimeRange`。保留 `sealed record` 和两个可空的 `DateTime?` 端点 `Start`、`End`。 | 已实施、已验证，已提交 |
| 021 | RangeDatePicker 默认值 | C | 保留 `DefaultStartDateTime`、`DefaultEndDateTime`，新增整段默认值 `DefaultRange`（`DateTimeRange?`），由控件协调两种配置。 | 已实施、已验证，已提交 |
| 022 | RangeDatePicker 表单值 | A | Form 回填、读取和变更通知与 `SelectedRange` 统一使用 `DateTimeRange?`。单端有值时保留该端，两端都为空时返回 `null`。 | 已实施、已验证，已提交 |
| 023 | 日期与时间选择器取消编辑 | B | 保留 `ClosePicker()` 的正常关闭语义，公开 `CancelEdit()`，与 Escape 共用取消路径。放弃未提交的编辑，保留已提交值。弹层固定打开时仅撤销编辑。 | 已实施、已验证，已提交 |
| 024 | InfoPickerInput 清除判断 | B | 将受保护的抽象方法 `ShowClearButtonPredicate()` 更名为 `HasValueToClear()`。派生类判断是否存在可清除的已提交值，基类决定按钮可见性。 | 已实施、已验证，已提交 |
| 025 | RangeInfoPickerInput 活动端点变更 | B | 公开 `RangeEndpoint` 枚举（`None`、`Start`、`End`），用可选重写的 `protected virtual void OnActiveEndpointChanged(RangeEndpoint endpoint)` 替代无参抽象方法。基类负责焦点同步与指示条定位。 | 已实施、已验证，已提交 |
| 026 | InfoPickerInput 开关回调 | B | 仅保留 `OnPickerOpening()` 和 `OnPickerClosing()` 两个受保护的虚方法。由基类在关闭时统一清理预览状态。 | 已实施、已验证，已提交 |
| 027 | InfoPickerInput 内容面板生命周期 | B | 保留 `CreatePickerPresenter()`，移除 `NotifyPickerPresenterCreated(...)`，释放回调改为 `protected virtual void OnPickerPresenterReleasing(Control presenter)`。 | 已实施、已验证，已提交 |
| 028 | InfoPickerInput 内容面板赋值 | B | `PickerPresenter` 公开只读。控件通过 `CreatePickerPresenter()` 创建面板并管理其生命周期，调用方可读取当前实例。 | 已实施、已验证，已提交 |
| 029 | 内置日期和时间选择器的面板工厂 | B | 基类保留抽象方法 `CreatePickerPresenter()`。`DatePicker`、`RangeDatePicker`、`TimePicker` 和 `RangeTimePicker` 的工厂方法使用 `protected sealed override`，控件本身仍可继承。 | 已实施、已验证，已提交 |
| 030 | DataGrid 设置筛选条件的方法命名 | B | 将 `DataGridColumn.Filter(...)` 和 `DataGrid.Filter(int, ...)` 更名为 `SetFilter(...)`，与字段标识入口统一。保留单值、多值和集合用法，以及 `ClearFilter(...)` 和 `ClearFilters()`。 | 已实施、已验证，已提交 |
| 031 | DataGrid 按字段名筛选 | B | 保留 `DataGridFieldId` 入口，为 `SetFilter` 和 `ClearFilter` 增加显式的字符串字段名重载，不添加隐式类型转换。 | 已实施、已验证，已提交 |
| 032 | DataGrid 空值筛选 | B | `SetFilter` 直接传入 `null` 表示一个空值筛选条件，`""` 表示空字符串。清除条件使用 `ClearFilter()` 或带列、字段参数的对应重载。 | 已实施、已验证，已提交 |
| 033 | DataGridColumn 本地筛选委托 | B | 定义 `public delegate bool DataGridFilterEvaluator(object row, object? filterValue)`，将 `FilterEvaluator` 及其注册字段的值类型统一为 `DataGridFilterEvaluator?`。 | 已实施、已验证，已提交 |
| 034 | DataGrid.Filtering 筛选值调整 | B | `DataGridColumnFilterEventArgs.FilterValues` 使用可整体赋值的 `IReadOnlyList<object?>`。构造和赋值均保存只读快照。未设置 `Handled` 时，由表格校验并提交最终值。 | 已实施、已验证，已提交 |
| 035 | DataGrid 筛选与排序回调 | C | 将 `NotifyColumnFiltering`、`NotifyColumnSorting` 分别改为 `OnFiltering`、`OnSorting`，保留 `protected internal virtual`。列头直接调用，不增加转发层。 | 已实施、已验证，已提交 |
| 036 | DataGrid 冻结列配置 | C | 保留表格的 `LeftFrozenColumnCount`、`RightFrozenColumnCount`，新增列级 `FrozenPosition`（`DataGridFrozenPosition.None/Left/Right`）。`IsFrozen`、`IsLeftFrozen`、`IsRightFrozen` 仍只读，反映实际冻结状态。 | 已实施、已验证，已提交 |
| 037 | DataGrid 冻结规则 | B | 表格的左右冻结数量分别表示各侧最低冻结列数。显式冻结优先并计入对应侧数量，不足时从该侧补齐，不能抢占显式冻结到另一侧的列。 | 已实施、已验证，已提交 |
| 038 | DataGrid 冻结列显示顺序 | B | 显式冻结时自动将列移到对应边缘，解除时恢复该列未显式冻结时应有的相对顺序。`Columns` 集合顺序不变，同侧冻结列保持稳定的相对顺序。 | 已实施、已验证，已提交 |
| 039 | DataGrid 隐藏列与冻结数量 | B | 只按可见列计算冻结数量。隐藏列不占名额，保留其 `FrozenPosition`。隐藏或恢复时自动重算并补齐，列数不足时以可用数量为限。 | 已实施、已验证，已提交 |
| 040 | DataGridColumn 用户操作开关 | B | 列级开关统一使用 `IsUserFilteringEnabled`、`IsUserSortingEnabled`、`IsUserResizingEnabled`、`IsUserReorderingEnabled`。表格级名称保留 `Column`。 | 已实施、已验证，已提交 |
| 041 | DataGrid 自动生成列 | B | 将 `IsAutoGenerateColumns` 更名为 `IsColumnAutoGenerationEnabled`，默认值保持 `false`，由调用方显式开启。 | 已实施、已验证，已提交 |
| 042 | DataGrid 用户操作权限 | B | `IsUser...Enabled` 开关只约束用户交互。程序调用独立于这些开关，仍须满足数据源能力、参数校验、编辑提交和布局约束。 | 已实施、已验证，已提交 |
| 043 | DataGridCell 列重排状态 | B | 将 `IsOwningColumnDragging` 更名为 `IsColumnBeingReordered`，保持对外只读，仅在所属列被拖动重排时为真。 | 已实施、已验证，已提交 |
| 044 | DataGridColumn 筛选值绑定 | A | 保留 `IList?` 类型的 `SelectedFilterValues` 和默认双向绑定。可写、可变长集合原地更新，使用 `INotifyCollectionChanged` 监听增删和清空。 | 保留现状 |
| 045 | DataGridColumn 初始筛选 | A | 初始化时同一字段已有的 `Query` 筛选优先。仅在该字段无筛选时应用列的非空初始值。挂载后列与查询双向同步。 | 保留现状 |
| 046 | DataGridColumn 同字段筛选 | B | 本地数据源中，同一字段的列共享筛选状态和唯一的 `FilterEvaluator`。允许仅一列指定或多列使用相同委托，遇到不同委托时明确报告配置冲突。 | 已实施、已验证，已提交 |
| 047 | DataGrid.Filtering | A | 仅用户通过表头提交筛选请求时触发 `Filtering`。程序调用、绑定回写和查询同步不触发该事件。通过 `QueryChanged` 观察实际查询变化。 | 保留现状 |
| 048 | DataGridColumnFilterEventArgs | B | 取消 `sealed`，保留对 `DataGridColumnEventArgs` 的继承及 `Column`、`Handled` 契约。筛选值按第 034 条允许整体替换。 | 已实施、已验证，已提交 |
| 049 | DataGridToken | B | 将 `HeaderActiveIconColor` 改为 `HeaderIconActiveColor`，排序和筛选共用该激活色。保留 `RowSelectedLinkColor`。 | 已实施、已验证，已提交 |
| 050 | 日期与时间选择器绑定校验 | B | 单值与范围选择器的选择值默认双向绑定并启用绑定数据验证，默认值默认单向绑定且不启用绑定数据验证。保留输入格式、上下限和步长等合法性检查。 | 已实施、已验证，已提交 |
| 051 | TimePicker 与 RangeTimePicker 格式优先级 | A | 显式 `Format` 统一决定显示、解析、时制与秒列。清除格式后恢复使用 `ClockIdentifier` 和 `IsShowSeconds`，保留原值及绑定。 | 保留现状 |
| 052 | TimePicker 与 RangeTimePicker 步长校验 | D | 增加 `IsStrictStepEnabled`，默认 `true`。关闭时面板仍按步长列出选项，允许手动提交不对齐步长的合法时间。保留格式、上下限和范围顺序校验，程序回填不自动取整。 | 已实施、已验证，已提交 |
| 053 | TimePicker 时间上下限 | D | 为单值选择器增加 `IsAllowOvernight`，默认关闭。启用后 `MinTime > MaxTime` 表示跨午夜可选时段，未启用时无可选时间。上下限均包含端点，相等时仅允许该时刻。动态调整边界不改写绑定值。 | 已实施、已验证，已提交 |
| 054 | RangeTimePicker 跨午夜范围 | B | 选择的完整区间必须落在允许的连续时段内。启用 `IsAllowOvernight` 时，结束早于开始表示次日结束，起止相等表示零时长。没有上下限时允许任意合法的跨午夜范围。面板与手动输入遵循相同规则。 | 已实施、已验证，已提交 |
| 055 | TimePicker 与 RangeTimePicker 滚动选择 | A | `IsChangeOnScroll` 改为 `IsScrollSelectionEnabled`（默认 `false`），`IsNeedConfirm` 改为 `IsConfirmationRequired`（默认 `true`）。保持现有提交时机，滚动选择仅更新候选值。 | 已实施、已验证，已提交 |
| 056 | 范围选择器单端操作 | B（复议） | `RangeTimePicker` 与 `RangeDatePicker` 保留整段 `Clear()`、`Reset()`，新增 `ClearEndpoint(RangeEndpoint? endpoint)`、`ResetEndpoint(RangeEndpoint? endpoint)`，复用第 025 条的枚举。null 或 None 无操作。 | 已实施、已验证，已提交 |
| 057 | InfoPickerInput 输入框访问 | B | 单值基类提供 `InputBox`，范围基类另提供 `SecondaryInputBox`、`ActiveInputBox`。三个属性均为 `protected TextBox?`，派生类可读、不可替换引用。模板部件由基类管理。 | 已实施、已验证，已提交 |
| 058 | InfoPickerInput 弹层配置 | C | 向派生类提供只读的 `protected Popup? PickerPopup { get; private set; }` 和无参虚方法 `OnPickerPopupReady()`。基类负责弹层的创建、替换和释放。 | 已实施、已验证，已提交 |
| 059 | 日期和时间选择器弹层间距 | B | 四个选择器统一使用 `PopupMarginToAnchor` 作为实例属性和控件 Token 名称，保留各自的主题默认值。底层 `Popup.MarginToAnchor` 不变。 | 已实施、已验证，已提交 |
| 060 | 通用控件布尔属性命名 | B | `DashedBorder.IsClipContentToCornerRadius` 改为 `IsCornerClippingEnabled`，`TextReveal.IsRepeatOnViewportEntry` 改为 `IsViewportReplayEnabled`。保留只读状态 `ScopeAwareOverlayLayer.IsInjecting`。 | 已实施、已验证，已提交 |
| 061 | GalleryCodeViewer 行号栏 | B | 将 `IsShowLineNumbers` 改为 `IsLineNumberColumnVisible`，默认值保持 `true`。底层 AvaloniaEdit 的 `ShowLineNumbers` 保持不变。 | 已实施、已验证，已提交 |
| 062 | Upload 自动上传 | B | `IsAutoUpload` 改为 `IsAutoUploadEnabled`，默认 `true`。仅在新增文件通过准入且已配置传输服务时自动入队。稍后打开开关或配置传输服务不补传已有文件。 | 已实施、已验证，已提交 |
| 063 | 弹层宿主选择 | A | 将跨控件的 `IsOverlayPopupEnabled` 统一改为枚举属性 `PopupHostMode`。可选值为 `Overlay`（默认）和 `Native`。平台不支持原生弹窗时自动回退至 `Overlay`。 | 已实施、已验证，已提交 |
| 064 | Dialog 打开与返回结果 | C | `OpenAsync()` 返回 `Task<DialogResult>`，`OpenAsync<T>()` 返回 `Task<DialogResult<T>>`。结果提供 `Reason`、`Value`、`IsAccepted` 和 `IsRejected`，泛型入口配套强类型结果提交。 | 已实施、已验证，已提交 |
| 065 | DialogStandardButton 标准按钮组合 | B | 保留 `[Flags]` 枚举，将零值 `NoButton` 改为 `None`。增加 `OkCancel`、`YesNo`、`YesNoCancel`、`RetryCancel`、`SaveCancel` 五个预设，仍支持自由组合。 | 已实施、已验证，已提交 |
| 066 | Dialog 快捷键配置 | C | 标准按钮由对话框的 `DefaultStandardButton` 和 `EscapeStandardButton` 集中指定。自定义 `DialogButton` 复用继承的 `IsDefault`、`IsCancel` 独立配置 Enter 和 Escape。 | 已实施、已验证，已提交 |
| 067 | Dialog 与 MessageBox 默认快捷键 | B | 未指定时根据标准按钮组合推导 Enter 和 Escape 的动作。显式指定的按钮优先，`None` 禁用对应快捷键。与第 066 条的自定义按钮配置协调。 | 已实施、已验证，已提交 |
| 068 | Dialog 与 MessageBox 动效选项 | A | `DialogOptions` 和 `MessageBoxOptions` 的 `IsMotionEnabled` 保持 `bool?`。省略或设为 `null` 时跟随主题，显式布尔值覆盖主题。控件实例属性仍为 `bool`。 | 保留现状 |
| 069 | Dialog 内容创建 | B | 维持移除 `DependencyResolver`，为 `ShowDialogAsync` 和 `ShowDialogModalAsync` 增加 `Func<Control>` 内容工厂重载。依赖解析由调用方负责，控件在 UI 线程调用工厂。 | 已实施、已验证，已提交 |
| 070 | MessageBox 消息类型与按钮组合 | C | 用 `Type` 表达消息性质，仅决定预设图标和颜色。通过 `StandardButtons` 独立选择按钮组合，快捷键遵循第 067 条。 | 已实施、已验证，已提交 |
| 071 | MessageBox 确定按钮外观 | B | `MessageBox` 与 `MessageBoxOptions` 的 `OkButtonType` 改用 `ButtonType?`，默认 `null` 时沿用标准按钮外观规则。显式设置仅覆盖 Ok 的外观，不改变快捷键。 | 已实施、已验证，已提交 |
| 072 | MessageBox 确认与取消 | A | 统一使用继承自 Dialog 的 `Accept()`、`Reject()` 及 `Accepted`、`Rejected` 事件，不引入同义入口。 | 保留现状 |
| 073 | MessageBox 图标与可见性 | B | `MessageBox` 和 `MessageBoxOptions` 统一使用 `PathIcon? Icon` 与 `bool IsIconVisible`（默认 `true`）。省略图标或赋 `null` 均使用当前消息类型的预设图标。设为不可见时保留图标和绑定。 | 已实施、已验证，已提交 |
| 074 | Tour 目标交互 | A | 将 `IsTargetInteractionEnabled` 统一改为 `IsInteractive`。Tour 默认为 `true`，步骤默认为 `null`，继承 Tour 的设置。 | 已实施、已验证，已提交 |
| 075 | Tour 遮罩与自动滚动 | B | 保留 `IsMaskVisible`，将 `IsScrollIntoViewEnabled` 改为 `IsAutoScrollEnabled`。两项在 Tour 上默认均为 `true`，步骤默认继承，允许独立覆盖。 | 已实施、已验证，已提交 |
| 076 | Tour 当前步骤索引 | A | 保留可读写、默认双向绑定的 `CurrentIndex`。有步骤时将越界值限制到最近的有效索引，空集合时为 `-1`。开关由 `IsOpen` 独立控制。 | 保留现状 |
| 077 | Tour 步骤与说明模板 | B | 保留 `Steps` 和 `StepsSource`，将 `Tour.ItemTemplate` 更名为 `DescriptionTemplate`。模板接收原始数据项，仅呈现数据步骤的说明区域。直接声明的 `TourStep` 保留自己的内容。 | 已实施、已验证，已提交 |
| 078 | Tour 自定义操作 | B | 保留 `AvaloniaList<Control> CustomActions`。`ITourAction` 必须实现 `NotifyAttached(Tour tour)` 和 `NotifyDetached()`，用提供默认空实现的 `NotifyStateChanged(int currentIndex, int stepCount, TourStyleType styleType)` 替代三个必写属性。 | 已实施、已验证，已提交 |
| 079 | ITourStepOption 默认实现 | B | 接口只要求实现只读的 `Title`、`Description`，其余 14 个选项提供返回 `null` 的默认实现。保留 `TourStepOption` 的可写属性和 `INotifyPropertyChanged`，自定义数据项按需实现变更通知。 | 已实施、已验证，已提交 |
| 080 | Tour 封面与关闭图标 | B | 保留 `Cover` 与 `CoverTemplate`。将 `IIconTemplate? CloseIcon` 统一更名为 `CloseIconTemplate`，步骤未指定时使用 Tour 的图标模板。 | 已实施、已验证，已提交 |
| 081 | Tour 事件 | B | 保留事件及触发顺序。`StepChanged` 使用 `TourStepChangedEventArgs` 提供 `OldIndex`、`NewIndex`。`Finished` 保持不变。`Closed` 使用 `TourClosedEventArgs` 提供 `IsFinished` 和复位前的 `LastIndex`。 | 已实施、已验证，已提交 |
| 082 | Tour 遮罩开孔 | B | 以 `Thickness Gap` 取代 `GapOffsetX`、`GapOffsetY`，将 `GapRadius` 改为 `CornerRadius`。支持各边、各角独立配置，所有分量均须有限且非负。 | 已实施、已验证，已提交 |
| 083 | ColorPicker | B | 保留可绑定的实例属性，将 `ColorPicker` 和 `GradientColorPicker` 的 `ColorTextFormatter` 统一更名为 `TextFormatter`。 | 已实施、已验证，已提交 |
| 084 | GradientColorPicker | B | `TextFormatter` 采用 `Func<LinearGradientBrush, ColorFormat, string>?`，传入完整渐变和当前格式，返回整段显示文本。 | 已实施、已验证，已提交 |
| 085 | ColorPicker | B | 纯色及渐变选择器和独立编辑面板的 `Value` 默认双向绑定。提供 `DefaultValue` 的控件仅在初始化且未设置 `Value` 时应用默认值，保留显式或绑定提供的 `null`。 | 已实施、已验证，已提交 |
| 086 | ColorPicker | B | 纯色和渐变选择器及其独立编辑面板统一公开 `SpectrumAxes`，沿用 `ColorSpectrumComponents` 枚举，默认 `SaturationValue`。切换轴时滑杆自动调整为剩余通道，当前颜色保持不变。 | 已实施、已验证，已提交 |
| 087 | ColorPicker | A | 仅通过纯色和渐变编辑面板的主题 Token `EditorSpacing` 统一控制格式选择器、各通道和透明度输入框之间的水平间距，不新增公开实例属性。 | 保留现状 |
| 088 | Cascader | A | `Cascader` 与 `CascaderView` 的 `OptionsSource` 统一保留 `IEnumerable<ICascaderOption>?`，支持内置选项和自定义接口实现。 | 保留现状 |
| 089 | ICascaderOption、INavNode | B | 两个接口的 `UpdateParentNode` 统一改为必需的 `SetParentNode`，传入 `null` 解除父引用。内置节点显式实现接口，`ParentNode` 对外只读，内置集合自动维护父子关系。 | 已实施、已验证，已提交 |
| 090 | NavNode | A | 保留 `Entries` 作为编辑节点、分组和分隔线的唯一集合入口及 AXAML 内容属性。`Children` 提供本级节点的实时只读视图，包含分组内节点，排除分隔线。 | 保留现状 |
| 091 | 导航节点 | A | 保留 `EntityKey?` 类型的 `NavNode.ItemKey`，C# 和 AXAML 均可直接使用字符串赋值，导航路径按键文本逐段匹配。不恢复 `NavNodeKey`。 | 保留现状 |
| 092 | SideNav、TopNav | A | 普通导航行和弹出子菜单的节点模板统一接收完整的 `INavNode`。优先使用节点的 `HeaderTemplate`，其次使用导航控件的 `ItemTemplate`，均未设置时显示 `Header`。支持普通 `DataTemplate`，层级由 `Entries` 提供。 | 保留现状 |
| 093 | TopNav | B | 保留 `ItemHoverColor`，不恢复 `HorizontalItemHoverColor`。将 `HorizontalItemHoverBg`、`HorizontalItemSelectedColor`、`HorizontalItemSelectedBg`、`HorizontalActiveBarColor`、`HorizontalItemBorderRadius`、`HorizontalItemMargin`、`HorizontalLineHeight` 分别去掉 `Horizontal` 前缀，`MenuHorizontalHeight` 改为 `Height`。 | 已实施、已验证，已提交 |
| 094 | ICollapseItemData | B | 将默认数据模型 `CollapseItemData` 从桌面包移入 `AtomUI.Controls` 项目和命名空间，与 `ICollapseItemData`、`AbstractCollapse` 一起供跨平台控件复用。 | 已实施、已验证，已提交 |
| 095 | AbstractCollapse | B | 保留共享基类的 `protected abstract AbstractCollapseItem CreateCollapseItem()`。桌面 `Collapse` 使用协变返回类型 `protected override CollapseItem CreateCollapseItem()`，默认创建 `CollapseItem`，允许派生类返回其子类。 | 已实施、已验证，已提交 |
| 096 | Collapse | B | 共享基类将初始展开判断更名为 `protected virtual bool IsItemInitiallyExpanded(object? item)`。桌面 `Collapse` 在默认容器准备完成后调用 `protected virtual void OnCollapseItemPrepared(CollapseItem container, object? item, int index)`，派生类无需转换类型或调用基类回调来完成默认初始化。 | 已实施、已验证，已提交 |
| 097 | Collapse、Expander | B | 两个控件的 `StyleVariant` 属性统一使用 `FrameStyleVariant` 枚举，默认 `Outlined`，另有 `Borderless` 和 `Ghost`。 | 已实施、已验证，已提交 |
| 098 | Collapse、Expander | A | 头部和正文内边距均保留 `Thickness?`。单项优先于 `Collapse` 的统一设置，再回退至当前尺寸的主题值。`Expander` 直接回退至主题值。`null` 表示跟随上一级，零明确取消内边距。 | 保留现状 |
| 099 | CollapseItem、Expander | B | 将 `IsShowExpandIcon` 统一改为 `IsExpandIconVisible`，默认 `true`。`ExpandIcon` 为 `null` 时由模板显示默认箭头，隐藏时保留图标及绑定。通过 `ExpandIconPosition` 的 `Start`、`End` 控制位置，头部布局由模板负责。 | 已实施、已验证，已提交 |
| 100 | Expander、CollapseItem | A | `ContentTemplate` 直接接收原始正文数据，包括字符串。未指定模板时由内置呈现器显示字符串并自动换行。 | 保留现状 |
| 101 | Pagination、SimplePagination | A | 初始化和重新应用模板均不触发 `CurrentPageChanged`。初始化后仅在有效页码或每页条数改变时通知。总数变化导致页码回退时也通知，同一次操作只报告一次最终状态。 | 保留现状 |
| 102 | Pagination、SimplePagination | B | `PageSize` 默认 10，零禁用分页并隐藏分页器，正数恢复分页，负数非法。只读 `PageCount` 在禁用分页或无数据时为 0。`CurrentPage` 从 1 开始，`RangeStart` 与 `RangeEnd` 表示从 1 开始的闭区间。 | 已实施、已验证，已提交 |
| 103 | Pagination | B | 将 `IsShowTotalInfo` 更名为 `IsTotalInfoVisible`，字符串属性 `TotalInfoTemplate` 更名为 `TotalInfoFormat`。保留只读的 `TotalInfoText`，不新增数据模板。 | 已实施、已验证，已提交 |
| 104 | AbstractPagination | B | 将 `OnPageStateChanged()` 改为默认空实现的 `protected virtual` 方法，派生类按需重写。基类统一计算分页状态并发布事件，不提供手工通知入口。模板初始化时的视觉刷新与状态回调分开。 | 已实施、已验证，已提交 |
| 105 | Form | C | `FormAssertValidator` 直接实现 `IFormValidator`，用 `FormValidateResult Result` 指定 `Success`、`Warning` 或 `Error`，移除 `IsAssertResult`。从 `IFormValidator` 移除 `IsWarningOnly`，普通校验器继续通过 `AbstractFormValidator` 提供此属性。 | 已实施、已验证，已提交 |
| 106 | Form | C | 公开可绑定的 `Form.ValidateScope`，使用 `FormValidateScope` 枚举，默认 `VisibleOnly`，可选 `All`。`FormItem.IsValidatedWhenHidden` 为 `bool?`，默认 `null` 跟随表单，显式值优先。隐藏字段的校验策略不改变表单值收集规则。 | 已实施、已验证，已提交 |
| 107 | FormItem | B | `IsValueItem="False"` 即可声明纯展示行，自动跳过内容类型检查、表单值收集、回填、重置和校验，不显示必填标记及删除按钮。无名值项仍可参与校验，仅具名值项进入表单值集合。 | 已实施、已验证，已提交 |
| 108 | Form | B | 新增可绑定的 `double? ItemSpacing`，由表单统一设置子项间距。`null` 跟随当前布局的主题默认值，零取消额外间距，正数指定间距。保留校验信息所需空间，避免重复计入间距。不恢复 `FormItem.ChildrenSpacing`。 | 已实施、已验证，已提交 |
| 109 | Form、FormItem | B | 保留 `StyledProperty<bool>`。将两处 `IsHideItemLabel` 改为正向的 `IsLabelVisible`（默认 `true`），单项可覆盖表单设置。`Form.IsShowColon` 改为 `IsColonVisible`（默认 `true`），`Form.IsShowItemDeleteButton` 改为 `IsDeleteButtonVisible`（默认 `false`）。 | 已实施、已验证，已提交 |
| 110 | Mentions | C | 用 `MentionsPopulatingEventArgs.SetOptions(...)` 接收同步候选列表或异步任务，替代 `Mentions.PopulateComplete(...)`。调用即接管本次查询，无需设置 `Cancel`。控件负责请求匹配、UI 线程更新、加载状态、异常及取消。保留 `OptionsAsyncLoader`。 | 已实施、已验证，已提交 |
| 111 | Mentions | B | 仅对本地 `OptionsSource` 执行控件过滤。`e.SetOptions(...)` 和 `OptionsAsyncLoader` 的结果按原顺序直接采用，不覆盖本地源。`OptionsLoaded` 报告异步加载结果，`Populated.Options` 提供最终候选的只读列表，无匹配时返回空集合。 | 已实施、已验证，已提交 |
| 112 | Mentions | D | 采用 D 并补充 C 的插入前事件。恢复 `MentionOptionClickedEventArgs` 并提供 `OptionClicked`。提供 `MentionInserting` 和 `MentionInserted`，分别使用 `MentionInsertingEventArgs`、`MentionInsertedEventArgs`。插入前可取消或修改插入文本，成功后通知。保留候选对象和完整触发前缀，不恢复 `ShowMentionCandidateRequestEventArgs`。 | 已实施、已验证，已提交 |
| 113 | Mentions、AutoComplete | B | 两个控件统一将 `DisplayCandidateCount` 改为 `MaxVisibleOptions`，`AsyncLoadDebounce` 改为 `QueryDelay`，`AsyncLoadTimeout` 改为 `QueryTimeout`。保留现有默认值、参数校验和零值行为。 | 已实施、已验证，已提交 |
| 114 | AutoComplete | A | 保留 `string? Value` 作为初始文本和当前文本的统一入口，默认双向绑定并支持数据校验。`SelectedOption` 表示选中的候选对象，不恢复 `DefaultValue`。 | 保留现状 |
| 115 | AutoComplete | C | 与第 110、111 条的 `Mentions` 保持一致。`Populating` 参数用 `SetOptions(...)` 接收同步候选或异步任务，保留 `OptionsAsyncLoader`。`OptionsSource` 只管理本地源，外部结果不二次筛选。`OptionsLoaded` 报告异步加载结果，`Populated.Data` 改为非空只读的 `IReadOnlyList<IAutoCompleteOption> Options`。 | 已实施、已验证，已提交 |
| 116 | AutoComplete | B | 用 `MinQueryLength` 替代 `MinimumPrefixLength`，默认 1，零允许空文本查询，负数非法。新增可绑定的 `IsQueryEnabled`，默认 `true`，关闭后仍可编辑文本。本地默认忽略大小写按前缀匹配，显式设 `Filter` 为 `null` 时关闭本地过滤，远程结果直接采用。 | 已实施、已验证，已提交 |
| 117 | AutoComplete | C | 用专用宽度值类型的 `PopupWidth` 取代 `IsPopupMatchSelectWidth`，支持 `MatchInput`（默认）、`Auto` 和固定数值。派生类通过 `protected virtual double GetPopupWidth(double inputWidth)` 返回结果，基类应用宽度。将 `TextInputBox` 改为 `InputBox`，与 `CandidateList` 均供派生类只读访问。 | 已实施、已验证，已提交 |
| 118 | ListView | B | 在 `IListViewSelection` 新增 `void Toggle(int sourceIndex)` 显式切换选中状态。重复调用 `Select(i)` 或设置 `SelectedIndex = i` 保持选中，`Deselect(i)` 明确取消选中。`SelectionMode.Toggle` 仅影响用户手势，所有操作遵守 `AlwaysSelected` 等选择约束。 | 已实施、已验证，已提交 |
| 119 | ListView | C | 用 `SelectionAccess` 枚举属性取代 `IsSelectable`。`Full`（默认）允许用户和程序选择，`ProgrammaticOnly` 保留已有选区并仅允许程序和绑定修改，`None` 清空选区并禁止选择。`SelectionMode` 继续决定单选、多选及手势行为。 | 已实施、已验证，已提交 |
| 120 | ListView、ListViewItem | C | 将 `IsSelectedChangedEvent` 的公开入口移至 `ListViewItem`，提供可通过 C# 和 AXAML 订阅的 `IsSelectedChanged` 事件，复用 Avalonia 的 `SelectingItemsControl.IsSelectedChangedEvent`。`ListView.SelectionChanged` 继续报告整体选区变化。 | 已实施、已验证，已提交 |
| 121 | ListView | C | 公开三个索引转换方法 `TryGetSourceIndex(int viewIndex, out int sourceIndex)`、`TryGetSourceIndex(Control container, out int sourceIndex)`、`TryGetViewIndex(int sourceIndex, out int viewIndex)`。均返回 `bool`，无法转换时返回 `false`，输出索引为 -1。 | 已实施、已验证，已提交 |
| 122 | ListView | B | 键盘选择和文本搜索沿用 `OnKeyDown`、`OnTextInput`。提供可选重写的 `OnItemPrepared(ListViewItem container, object? item, int viewIndex)` 和 `OnItemClearing(ListViewItem container)`，分别在默认状态准备完成后和清理前调用。基类独立完成初始化和回收，不要求派生类调用基类回调。 | 已实施、已验证，已提交 |
| 123 | ListView | B | 将 `IsAutoScrollToSelectedItem` 改为 `IsInitialScrollEnabled`（默认 `true`），初始布局时将选择锚点滚动到可见区域。将 `IsWrapSelection` 改为 `IsFocusWrapEnabled`（默认 `false`），控制键盘焦点在首尾之间循环。 | 已实施、已验证，已提交 |
| 124 | HighlightableTextBlock | A | 将 `HighlightQuery` 更名为 `HighlightText`，保留单个字面量匹配。使用 `IsCaseSensitive` 替代 `HighlightComparison`，默认 `false` 使用 `OrdinalIgnoreCase`，设为 `true` 使用 `Ordinal`。 | 已实施、已验证，已提交 |
| 125 | TextHighlightMode | B | 保留 `HighlightMode` 的 `None`、`Match`（默认）、`WholeText`。用 `FontWeight? HighlightFontWeight` 替代 `IsHighlightBoldEnabled`，默认 `Bold`，`null` 保留每段原始字重，非空时按指定字重呈现高亮范围。 | 已实施、已验证，已提交 |
| 126 | HighlightableTextBlock | C | 新增可绑定的 `IReadOnlyList<Range>? HighlightRanges`。为 `null` 时按 `HighlightText` 自动匹配，非空时优先采用指定区间，空集合表示无匹配。控件校验区间并保护 Unicode 字素边界，只读的 `IsMatchFound` 和 `MatchCount` 随有效匹配同步更新。 | 已实施、已验证，已提交 |
| 127 | ListBox、Cascader、CascaderView | B | 三个控件统一公开 `HighlightMode`、`HighlightFontWeight`、`HighlightForeground`、`HighlightBackground`，与 `HighlightableTextBlock` 同名同义，支持绑定和样式设置，通过模板传递。筛选与高亮独立，`ListBox.IsUnmatchedItemHidden` 继续控制未匹配行的可见性。 | 已实施、已验证，已提交 |
| 128 | SelectableTextBlock | B | 保留对 `Avalonia.Controls.SelectableTextBlock` 的继承及 Form 支持。在 `Select(int start, int length)` 之外增加 `Select(Range range)`。将 `CopyAsync()` 改为返回 `Task<bool>`，控件写入剪贴板成功返回 `true`，无选区、剪贴板不可用或事件被拦截返回 `false`，写入异常向调用方传播。 | 已实施、已验证，已提交 |
| 129 | HyperLinkTextBlock | B | 继承 `Avalonia.Controls.Button`，沿用其点击和命令机制。移除独立的 `Text` 属性，统一使用 `Content`，支持 `ContentTemplate` 和自定义内容。默认字符串由 `PART_Text` 呈现，保留文本对齐、换行、省略和语义样式。 | 已实施、已验证，已提交 |
| 130 | Timeline | B | 将 `Pending` 更名为 `PendingContent`，值为 `null` 时移除待处理节点。节点独立于 `Items` 和 `ItemsSource`，不计入 `ItemCount`，不占用业务索引。 | 已实施、已验证，已提交 |
| 131 | Timeline | B | `PendingIconTemplate`、`IndicatorIconTemplate` 和 `IconTemplatePresenter.IconTemplate` 统一使用 `IIconTemplate?`，同时支持 AXAML 的 `IconTemplate`、C# 的 `IconFuncTemplate` 及自定义实现。 | 已实施、已验证，已提交 |
| 132 | Timeline | B | 保留 `TimelineItem.Label` / `LabelTemplate` 和 `Content` / `ContentTemplate`，将 `Timeline.PendingTemplate` 更名为 `PendingContentTemplate`，与第 130 条的 `PendingContent` 配对。语义部件 `itemTitle` 同步更名为 `itemLabel`，专用样式改为 `TimelineItemLabelStyle`，目标仍为 `ContentPresenter`。 | 已实施、已验证，已提交 |
| 133 | CheckBoxGroup | A | 保留 `AbstractCheckBoxGroup` 对 Avalonia `ItemsControl` 的继承。通过 `Items` 直接声明子项或通过 `ItemsSource` 绑定数据，支持普通业务对象及可选的 `ICheckBoxOption`，沿用 `ItemTemplate` 和 `DisplayMemberBinding` 的互斥规则。 | 保留现状 |
| 134 | CheckBoxGroup | A | 保留 `IList? CheckedItems` 和默认双向绑定。未设置时采用子项的初始勾选状态，显式赋值或绑定提供的 `null`、空集合均清空选择，非空集合按成员勾选。清空后重新挂载不恢复默认勾选。 | 保留现状 |
| 135 | OptionButtonGroup | B | 由组管理互斥选择。将冒泡事件 `OptionCheckedChanged` 更名为 `OptionChecked`，使用 `OptionCheckedEventArgs` 提供 `Option` 和 `Index`。初始选中或切换至新选项时，等按钮容器就绪后通知。清空选择通过 `SelectionChanged` 观察。 | 已实施、已验证，已提交 |
| 136 | OptionButton | A | 使用 Avalonia 原生指针事件和 `IsPressed`、`IsPointerOver` 状态，不恢复 `OptionButtonPointerEventArgs` 或新增组级指针事件。 | 保留现状 |
| 137 | OptionButton | B | 公开只读的 `OptionButtonPosition GroupPosition`，取值为 `Single`、`First`、`Middle`、`Last`。与 `GroupOrientation`、`EffectiveCornerRadius` 一同支持 C# 读取、AXAML 绑定和样式选择器，位置由组根据集合顺序维护。 | 已实施、已验证，已提交 |
| 138 | Avatar、AsyncImage、IImageLoadControl | C | 图片加载状态统一使用只读的 `IsImageLoading`、`IsImageLoaded`、`IsImageLoadFailed`。控件的 `IsLoaded` 保留 Avalonia 生命周期语义。保留 `LoadState`、`LoadError` 和 `LoadProgress`。 | 已实施、已验证，已提交 |
| 139 | Avatar | B | 新增 `double IconSize`，默认 `double.NaN` 表示自动计算。显式图标尺寸优先，其次为显式 `Size` 的一半，否则使用当前 `SizeType` 对应的主题 Token。`Size` 不改写 `SizeType`，文字字号继续由 `FontSize` 独立控制。 | 已实施、已验证，已提交 |
| 140 | AvatarGroup | B | 将 `MaxDisplayCount` 更名为 `MaxVisibleCount`，将 `OverflowTriggerType` 更名为 `OverflowTrigger`，保留 `Hover`（默认）、`Click`、`Focus`。计数头像的颜色继续使用 `OverflowBackground` 和 `OverflowForeground`。 | 已实施、已验证，已提交 |
| 141 | Avatar、AvatarGroup | B | 保留现有七个专用语义样式，新增 `AvatarGroupItemStyle`，统一定制主行和折叠弹层内的成员头像。`+N` 计数头像仅由 `AvatarGroupOverflowStyle` 独立定制。 | 已实施、已验证，已提交 |
| 142 | TabControl、TabStrip | B | 用 `TabStripAlignment` 枚举属性取代 `IsTabStripCentered`，支持 `Start`（默认）、`Center`、`End`。两侧附加内容保持原位，标签在剩余空间内沿主轴对齐。保留独立的 `IsSelectedItemCentered`（默认 `false`），控制选中项滚动居中。 | 已实施、已验证，已提交 |
| 143 | TabControl | A | 保留 `ItemTemplate` 渲染数据页签标题，`ContentTemplate` 渲染选中页正文，两者均接收原始数据项。直接声明的 `TabItem` 保留自己的 `HeaderTemplate` 和 `ContentTemplate`，单项正文模板优先，溢出菜单沿用页签标题模板。 | 保留现状 |
| 144 | TabItem、TabStripItem | C | 尺寸档位统一由 `TabControl` 或 `TabStrip` 宿主设置，含卡片型。两种页签项均不公开单项 `SizeType` 设置入口。字号、内边距和图标尺寸使用同一宿主档位。独立项默认 `Middle`，标题字号资源缺失时沿用 Avalonia 默认字号。 | 已实施、已验证，已提交 |
| 145 | Select、TreeSelect、Cascader | B | 统一使用 `IsDropDownOpen` 表达初始展开和运行时开关状态，默认 `false`，默认双向绑定，不恢复 `IsDefaultOpen`。用户操作、程序控制和外部点击关闭均同步到绑定源，开关请求被取消时恢复原状态。 | 已实施、已验证，已提交 |
| 146 | Select | E | 采用精简版统一查询方案。用 `IsSearchEnabled` 控制搜索输入，保留 `object? FilterValue`、`Filter` 和 `FilterValueSelector`。`OptionsSource` 提供完整集合，默认按标题忽略大小写匹配子串。`Populating` 支持同步或异步 `SetOptions(...)`，MVVM 通过 `OptionsProvider` 绑定委托。查询结果独立于数据源与已选项，保留返回顺序，不二次筛选。 | 已实施、已验证，已提交 |
| 147 | Select | C | 将 `IsAutoClearSearchValue` 更名为 `IsSearchClearedOnSelect`（默认 `true`）。保留 `IsAutoScrollToSelectedOptions`（默认 `false`），明确候选列表初始定位的目标为已选项。 | 已实施、已验证，已提交 |
| 148 | Select、TreeSelect、Cascader | B | 将 `FilledMultipleItemBg` 上移至 `AbstractSelectInputToken`，三个控件共享普通与 Filled 外观的多选标签背景配置。各自的 `SelectInputStyle`、`TreeSelectInputStyle` 和 `CascaderInputStyle` 覆盖单选及多选搜索框，Select 同时覆盖 Tags 模式。 | 已实施、已验证，已提交 |
| 149 | Popup | C | 统一由 `Placement` 表达调用方的定位配置，移除 `Popup.RequestedPlacement` 这一重复入口。新增 `PlacementStrategy`，类型为 `PopupPlacementStrategy`，取值 `Enhanced`（默认）和 `Native`。内部定位所需的 `Custom` 模式不得改变公开值或破坏绑定。 | 已实施、已验证，已提交 |
| 150 | FlyoutHost | A | 保留 `TriggerType` 和 `TriggerTypeProperty`，沿用 `FlyoutTriggerType` 的 `Click`（默认）、`Hover`、`Focus` 三种触发方式。`PopupConfirm` 继承相同配置。 | 保留现状 |
| 151 | Flyout | A | 保留 `ShowAt` 的幂等行为。同一锚点重复请求不重复触发开关事件，关闭动画期间重开则取消退出。完整重开需等 `Closed` 后再次调用 `ShowAt`。更换锚点时结束旧会话，点击触发仍切换开关状态。 | 保留现状 |
| 152 | PopupConfirm | B | 将 `Title` 扩展为 `object?` 并新增 `IDataTemplate? TitleTemplate`，与 `Description`、`DescriptionTemplate` 对称。标题和描述均支持字符串、控件和数据对象，空标题不占位。`Content` 继续承载触发控件，`PopupConfirmPopupTitleStyle` 的目标类型改为 `ContentPresenter`。 | 已实施、已验证，已提交 |
| 153 | PopupConfirm | B | 保留 `OkText`、`CancelText` 和 `IsCancelButtonVisible`（默认 `true`）。文案未设置、为 `null`、空字符串或纯空白时使用当前语言的默认文案。隐藏取消按钮时保留文案及绑定。 | 已实施、已验证，已提交 |
| 154 | ToolTip | A | 保留 `SetPresetColor(Control, PresetColorType?)`。显式传入 `null` 取消预设色，依次回退到自定义色与主题背景。使用 `ClearValue(ToolTip.PresetColorProperty)` 移除本地赋值，恢复样式提供的值。 | 保留现状 |
| 155 | ToolTip、OverflowTip | B | 三个延时属性统一使用非负整数毫秒。`ToolTip.ShowDelay` 和 `OverflowTip.ShowDelay` 默认分别为 400、1200，零表示立即显示。`ToolTip.BetweenShowDelay` 默认 100，零禁用连续快速显示，直接切换宿主也遵守新宿主的 `ShowDelay`。 | 已实施、已验证，已提交 |
| 156 | ToolTip | B | 将 `IsShowOnDisabled` 改为 `IsShownWhenDisabled`，配套访问器为 `GetIsShownWhenDisabled` 和 `SetIsShownWhenDisabled`。保留 `IsServiceEnabled`。两者均可继承，默认值分别为 `false` 和 `true`。 | 已实施、已验证，已提交 |
| 157 | ToggleIconButton | A | 保留 `CheckedIcon`、`UncheckedIcon` 和统一的 `IconBrush`。仅选中时显示 `CheckedIcon`，未选中和不确定态均显示 `UncheckedIcon`。通过伪类样式配置各状态画刷，不新增独立的状态画刷属性。 | 保留现状 |
| 158 | Button | B | 公开可绑定的 `IsIconVisible` 和 `IsIconVisibleProperty`，默认 `true`。保留只读 `IsEffectiveIconVisible`，由是否有图标、显隐配置及加载状态共同决定。模板直接绑定该状态，不恢复旧转换器。 | 已实施、已验证，已提交 |
| 159 | Button | A | 保留 `ButtonType` 预设和 `Color`、`Variant` 独立配置，显式值优先。`ButtonType="Dashed"` 与 `Variant="Dashed"` 均可使用，默认主题统一使用 `AtomUI.Button.Template`，按最终外观切换虚线描边，不恢复独立虚线模板键。 | 保留现状 |
| 160 | Button | A | 保留修正后的 `IconOnlyPadding`、`IconOnlyPaddingSM`、`IconOnlyPaddingLG`。按钮、下拉按钮、提交按钮、重置按钮和链接按钮沿用统一的尺寸后缀。 | 保留现状 |
| 161 | 图标按钮 | C | `AbstractIconButton` 和 `AbstractToggleIconButton` 统一提供只读可绑定的 `IsFlyoutOpen`，仅当前按钮作为锚点打开时为真。两者实现 `ICustomHitTest`，公开 `HitTest(Point)` 转调 `protected virtual bool OnHitTest(Point point)`，默认按按钮本地边界命中。 | 已实施、已验证，已提交 |
| 162 | HyperLinkButton | B | 新增 `PathIcon? LoadingIcon` 和 `LoadingIconProperty`，非空图标优先，清空后恢复 `LoadingIndicatorTemplate`。主题默认使用旋转图标，显式空模板保留空槽。见[评审详情](#162-hyperlinkbutton-加载指示器)。 | 已实施、已验证，已提交 |
| 163 | SplitButton | B | 保留 `ButtonType` 和 `IsDanger`，新增宿主级 `ButtonColor? Color` 与 `ButtonVariant? Variant`，默认均为 `null`。显式值逐维优先，清除后按 Button 规则恢复。两段及接缝按最终外观同步。见[评审详情](#163-splitbutton-两段共用的外观配置)。 | 已实施、已验证，已提交 |
| 164 | SplitButton | B | 保留整体宽度、主操作快捷键与两个模板部件。命令可执行性只约束主操作，菜单保持可用，宿主或祖先禁用时两段均禁用。不增加独立开关。见[评审详情](#164-splitbutton-宽度与快捷键的作用范围)。 | 已实施、已验证，已提交 |
| 165 | DropdownButton | C | 保留 `IsOpenIndicatorVisible`（默认 true），与弹层尖角独立。用强类型 `PopupWidth` 取代 `IsPopupMatchButtonWidth`，支持 `Auto`（默认）、`AtLeastButtonWidth`、`MatchButton` 和固定 DIP 数值。见[评审详情](#165-dropdownbutton-展开指示与菜单宽度)。 | 已实施、已验证，已提交 |
| 166 | DropdownButton | B | 保留 `ContentPresenter#PART_LoadingIcon`。由 Button 注册 `PathIcon? LoadingIcon`，DropdownButton、SubmitButton、ResetButton、DialogButton 继承，HyperLinkButton 通过 AddOwner 共用。直接图标优先，清空后恢复模板。见[评审详情](#166-dropdownbutton-加载图标的模板宿主)。 | 已实施、已验证，已提交 |
| 167 | FloatButton | C+ | FloatButton 和 FloatButtonHost 通过 AddOwner 共用可绑定的 `Uri? NavigateUri`。非空 Command 接管点击，命令不可用或失败均不回退。默认导航不改写命令及参数，支持派生宿主按需接入，排除回顶控件。见[评审详情](#167-floatbutton-悬浮按钮导航)。 | 已实施、已验证，已提交 |
| 168 | BackTopFloatButtonHost | B | `Target` 仅保存显式配置。新增只读可绑定的 `EffectiveTarget`，优先采用显式值，否则查找最近的滚动容器。未挂载、已卸载或无目标时为 null。见[评审详情](#168-backtopfloatbuttonhost-回顶目标的配置与读取)。 | 已实施、已验证，已提交 |
| 169 | ToggleSwitch | B+ | 在 ToggleSwitch 上提供 `StartLoading()`、`StopLoading()`，公开 `SwitchKnob.IsLoading` 及注册字段。宿主是唯一选中状态来源，模板单向同步加载视觉。见[已确认契约](#169-toggleswitch-滑块状态)。 | 已实施、已验证，已提交 |
| 170 | ToggleSwitch | B | 宿主 OnContentOffset、OffContentOffset 以只读 DirectProperty 发布实时动画位移，动画留在内部 StyledProperty。允许继承 ToggleSwitchContentPanel，主题统一传递偏移。见[评审详情](#170-toggleswitch-内容偏移与自定义面板)。 | 已实施、已验证，已提交 |
| 171 | SliderTrack | B | 保留 Panel。Slider 与独立 SliderTrack 统一提供 RailBrush、SelectionBackground、SegmentBrush、IsRangeDragEnabled（默认 false）和 DragValueUpdateMode（Continuous 默认、OnRelease、Manual）。宿主与独立轨道复用计算且只有一方写值。保留专用语义样式。见[评审详情](#171-slidertrack-轨道配置与拖动写值)。 | 已实施、已验证，已提交 |
| 172 | SliderThumb | B | 保留 Thumb 原始事件和虚方法。Slider 与独立 SliderTrack 提供 DragStarted、DragPreviewChanged、DragCompleted 及对应的 protected virtual On… 回调。事件提供 HandleIndex、Value 或只读 RangeValues，完成时提供 IsCanceled。见[评审详情](#172-sliderthumb-拖动事件与派生扩展)。 | 已实施、已验证，已提交 |
| 173 | Slider | B | 保留默认双向的 RangeValues，用 IReadOnlyList<int>? DisabledHandleIndices 替代 DisabledHandles。禁用按数值升序后的零基索引生效，与 HandleIndex 一致。Slider 和独立 SliderTrack 统一按赋值快照更新。见[评审详情](#173-slider-手柄禁用与范围集合)。 | 已实施、已验证，已提交 |
| 174 | Slider | B3 | 恢复并接通额外视觉反馈开关，所有共享者统一使用 IsVisualFeedbackEnabled。IsMotionEnabled 为动效总开关。保留 InteractionEffect 类型和 EnableInteractionEffect 主题 Token。见[评审详情](#174-slider-动效与交互反馈)。 | 已实施、已验证，已提交 |
| 175 | OtpLineEdit | C | Text 使用默认双向绑定、启用数据校验的 StyledProperty。初始化统一按最终 Length 提交，不提前截断、回写或误报 Completed。运行时缩短长度永久裁剪，增大不恢复，Clear 清除待提交输入。见[评审详情](#175-otplineedit-文本属性与初始化顺序)。 | 已实施、已验证，已提交 |
| 176 | OtpLineEdit | B | 将 Formatter 拆成可选的 InputFormatter 与 TextFormatter，均为 Func<string, string>?。先处理输入片段并按有效格数覆盖，再格式化整段候选值，校验后一次提交。见[评审详情](#176-otplineedit-输入片段与完整值的格式化)。 | 已实施、已验证，已提交 |
| 177 | OtpLineEdit | B | OtpLineEditCellStyle 增加逻辑 CellIndex 筛选，CellTemplate 只替换字符呈现，绑定只读 OtpLineEditCellContext。恢复受保护的 GetVisualCellIndex 和可重写的 NormalizeLength。保留掩码、光标和编辑行为。见[评审详情](#177-otplineedit-单元格定制与索引扩展)。 | 已实施、已验证，已提交 |
| 178 | NumericUpDown | C | 保留四个 IDataTemplate? 模板和直接前缀路径。PrefixStyle、SuffixStyle 分别定制用户前后缀呈现器，SuffixGroupStyle 承接整个后缀容器的布局，ClearStyle 仍只定制清除按钮。见[评审详情](#178-numericupdown-附件模板和前后缀的样式选择器)。 | 已实施、已验证，已提交 |
| 179 | NumericUpDown | B+ | 共享基类统一处理编辑、显示、表单回填和校验。StringValue 默认双向并启用数据校验，保留原文与独立数值，模式切换不回写过期值。桌面直接继承，不新增公开入口。见[已确认契约](#179-numericupdown-字符串模式与属性归属)。 | 已实施、已验证，已提交 |
| 180 | NumericUpDown 清除图标 | B+ | 保留 PathIcon? ClearIcon，新增 IIconTemplate? ClearIconTemplate，默认 ControlTheme 通过动态资源 AtomUI.NumericUpDown.ClearIconTemplate 提供模板。实例图标优先，模板为空或未生成图标时回退内置圆叉。见[已确认契约](#180-组合方案)。 | 已实施、已验证，已提交 |
| 180-T | NumericUpDown 轮廓样式 | E | NumericUpDownToken 以 OutlineEdges（All、Bottom）和 OutlineVisibility（Always、WhenActive、WhenHoveredOrActive）替代两项布尔配置。BorderThickness 独立控制占位和线宽。保留 Outlined 布局及各设计语言默认值。见[已确认契约](#180-t-轮廓配置复议)。 | 已实施、已验证，已提交 |
| 181 | SearchEdit 和 AutoCompleteSearchEdit | B | 删除 SearchButtonText，两个控件统一使用 object? SearchButtonContent 和 IDataTemplate? SearchButtonContentTemplate。保留图标、部件样式和搜索行为。空白文案仅显示图标，补本地化无障碍名称。见[已确认契约](#181-searchedit-和-autocompletesearchedit-搜索按钮文案)。 | 已实施、已验证，已提交 |
| 182 | TextArea | B | 将 Lines 改为正整数 PreferredLines，IsAutoSize 独立控制自动高度。显式 Height 优先，MinLines 与 MaxLines 约束测量结果并保留请求值。同步 Mentions 和 AutoCompleteTextArea。见[已确认契约](#182-textarea-行数和自动高度)。 | 已实施、已验证，已提交 |
| 183 | Descriptions | C | ItemsSource 使用 IEnumerable?，增加 LabelBinding 和 ContentBinding 以支持普通对象的编译绑定，原生 DescriptionItem 保留直接路径。外部源为 null 才恢复当前本地 Items，空集合保持空白。见[已确认契约](#183-descriptions-数据源与本地条目)。 | 已实施、已验证，已提交 |
| 184 | CompactSpace | A | ItemSize 附加属性和 GetItemSize、SetItemSize 直接使用 Avalonia.Controls.GridLength，默认 Auto。清理实现中两个旧名别名，不恢复独立类型。见[已确认契约](#184-compactspace-子项长度类型)。 | 已实施、已验证，已提交 |
| 185 | CardGridItem | B | 恢复 Row、Column、RowSpan、ColumnSpan 和注册字段，各用 Grid 对应附加属性的 AddOwner 共享同一属性标识。保留原生读写、默认值、校验和绑定。见[已确认契约](#185-cardgriditem-行列位置和跨度)。 | 已实施、已验证，已提交 |
| 186 | ImagePreviewer | C | 单封面 int? CoverIndex 默认 null 跟随 CurrentIndex，显式值固定封面。增加 CoverAction，默认 OpenCover，OpenCurrent 恢复浏览进度。程序打开按 CurrentIndex，组图仍按命中项。见[已确认契约](#186-imagepreviewer-封面索引的归属与打开行为)。 | 已实施、已验证，已提交 |
| 187 | ImagePreviewer 封面遮罩 | B | 在 AbstractImagePreviewer 统一公开 bool IsCoverMaskEnabled，默认 true。悬停或键盘聚焦时按当前目标显示。关闭仅隐藏遮罩，保留整张封面的点击范围、手形指针与预览。见[已确认契约](#187-imagepreviewer-封面遮罩)。 | 已实施、已验证，已提交 |
| 187-T | ImagePreviewItem 和 ImageSwitchMode | C | 两个公开类型下移到 AtomUI.Controls.Shared 的 ImagePreview 目录，命名空间统一为 AtomUI.Controls，不恢复转发。预览内部状态与变换保留在 AtomUI.Controls。见[已确认契约](#187-t-imagepreviewitem-和-imageswitchmode-的归属)。 | 已实施、已验证，已提交 |
| 188 | Statistic | B | 保留 Value 与 Content 分工，公开只读 object? EffectiveContent 及 DirectProperty 注册字段，内容覆盖时跳过格式化，解除后使用最新值。数字属性由 Statistic 与 StatisticCountUp 共享。见[已确认契约](#188-statistic-数字格式与显示内容)。 | 已实施、已验证，已提交 |
| 189 | Statistic 和 TimerStatistic | C | 两个 Formatter 均为可样式化的单参数委托，分别接收只读 StatisticFormatContext 和 TimerStatisticFormatContext，提供 Owner、Value 或 Duration，以及按需调用的 FormatDefault()。见[已确认契约](#189-statistic-和-timerstatistic-的格式化委托)。 | 已实施、已验证，已提交 |
| 190 | TimerStatistic | C | 以 int? RefreshInterval 替代 RefreshDuration，单位毫秒，null 为自动，固定值至少 1。自动按实际显示精度调度，不误判字面量，倒计时最后一次等待受剩余时长限制。见[已确认契约](#190-timerstatistic-刷新间隔)。 | 已实施、已验证，已提交 |
| 191 | ProgressBar | B+ | 每个区域只用一个 IBrush? 属性，统一为 RailBrush、StrokeBrush、SuccessStrokeBrush 和线形控件的 PercentageLabelBrush。null 恢复主题或自动对比度，透明是显式配置。统一 StrokeThickness 和 StepLength，不增加颜色入口。见[已确认契约](#191-单画刷入口复议)。 | 已实施、已验证，已提交 |
| 192 | ProgressBar 分步画刷集合 | A | StepsStrokeBrush 改为可整体设置和绑定的 IReadOnlyList<IBrush?>? StepBrushes。可观察集合按通知原地更新，缺项和 null 元素回退 StrokeBrush，透明保留。见[已确认契约](#192-progressbar-分步画刷集合)。 | 已实施、已验证，已提交 |
| 193 | ProgressBar | C | 保持计算结果对外只读。按共同回调约定分离计算、派生回调与显隐判断，在 AbstractLineProgress 提供 AffectsProgressInfoSize<T>() 和 InvalidateProgressInfoSize()，合并尺寸刷新。见[已确认契约](#193-progressbar-只读结果与信息区扩展)。 | 已实施、已验证，已提交 |
| 194 | QRCode | B | ModuleBrush 和注册字段改为 CodeBrush、CodeBrushProperty，空画刷回退 QRCodeTextColor。保留 IconBackground、Background 与状态文字 Foreground，不增加同义入口。见[已确认契约](#194-qrcode-码点与图标背景画刷)。 | 已实施、已验证，已提交 |
| 195 | QRCode | B | int? IconSize 默认 null 按 Size / 4 自动计算，显式 0 隐藏。只读 EffectiveIconSize 限制在 0 至 Size / 3，缩放不得改写请求。保留清空与最小尺寸规则。见[已确认契约](#195-qrcode-空内容与尺寸边界)。 | 已实施、已验证，已提交 |
| 196 | Separator | B | double? TitleEdgeDistance 量到标题布局框，bool IsTitleEdgeLineVisible 默认 true。竖线改用独立的 double? TopInset、BottomInset。null 自动、0 贴边。见[已确认契约](#196-separator-标题边距与竖线内缩)。 | 已实施、已验证，已提交 |
| 197 | Separator | A | 不新增 SeparatorPresenter。默认用内部面板，自定义模板按三个标准命名部件复用布局计算。保留线宽校验，按线段有效宽度测量。见[已确认契约](#197-separator-线宽与自定义模板布局)。 | 已实施、已验证，已提交 |
| 198 | Skeleton | B | 保留 IReadOnlyList<Dimension>? 和尺寸校验。未指定行数时，非空行宽集合决定行数，空或 null 恢复主题默认。显式行数优先，保留逐行覆盖、末行回退和可通知集合。见[已确认契约](#198-skeleton-段落行宽集合与尺寸校验)。 | 已实施、已验证，已提交 |
| 199 | Skeleton | B | 将 IsActive 与注册字段更名为 IsShimmerEnabled、IsShimmerEnabledProperty，默认 false。用 protected void UpdateShimmerState() 保留旧重评能力。恢复三个 LoadingBackground 画刷，按 248 统一使用 SkeletonTokenKey。见[已确认契约](#199-skeleton-微光开关与渐变资源)。 | 已实施、已验证，已提交 |
| 200 | Skeleton | B+ | 简化模板根，保留专用语义样式。优先使用显式微光层，多块默认取最近共同视觉容器。桌面模板通过 Skeleton.IsShimmerBlock 标记块，复用同一注册。见[已确认契约](#200-skeleton-自定义模板根节点与语义样式)。 | 已实施、已验证，已提交 |
| 201 | Segmented | B | 指示器外观统一为 Indicator 前缀，背景和阴影直接读写生效值，圆角保留只读计算结果。修复局部资源字符串转换。见[已确认契约](#201-segmented-选中指示器的背景与阴影)。 | 已实施、已验证，已提交 |
| 202 | Rate | C | Value、DefaultValue 及注册字段改为 double?，默认 null。未评分与清空为 null，零分保留为 0。仅首次初始化且无 Value 来源时使用预设。见[已确认契约](#202-rate-初始评分与绑定优先级)。 | 已实施、已验证，已提交 |
| 203 | Rate | C | 新增可绑定只读 double? DisplayValue。ValueChanged 报告已提交评分，HoverValueChanged 只报告预览星数，结束为 null。事件参数 OldValue、NewValue 均为只读 double?。见[已确认契约](#203-rate-悬停预览与评分变更通知)。 | 已实施、已验证，已提交 |
| 204 | Badge | B1 | 保留 IsBadgeVisible 和 CountBadge.IsZeroVisible 两个独立输入。三种徽标均提供只读可绑定的 IsEffectiveBadgeVisible，退出开始即为 false。修复隐藏目标时的徽标残留。见[已确认契约](#204-badge-可见性输入与实际显示条件)。 | 已实施、已验证，已提交 |
| 205 | Badge | A | 保留 AbstractOverlayBadge 共享数量、圆点徽标的七项属性和装饰层生命周期，桌面 IsBordered 均默认 true，可显式关闭。RibbonBadge 保持独立。见[已确认契约](#205-badge-共享基类与圆点默认描边)。 | 已实施、已验证，已提交 |
| 206 | Steps | C | 保留继承的八项共享属性，公开只读可绑定的 EffectiveOrientation。方向伪类、面板和步骤项按实际方向同步，不回写 Orientation。禁止用 new 隐藏继承成员，包括 StepsItem.Owner。见[已确认契约](#206-steps-共享属性与方向样式)。 | 已实施、已验证，已提交 |
| 207 | Carousel | A1 | 保留 TransitionEffect，PageTransition 及注册字段改名为 PageTransitionOverride、PageTransitionOverrideProperty。非空自定义对象优先，null 恢复最新内置配置。保留选中项驱动和方向修复。见[已确认契约](#207-carousel-页面选择与自定义过渡)。 | 已实施、已验证，已提交 |
| 208 | Carousel | C | 执行 B 的导航部件更名、标准按钮自动状态和可选 PART_PaginationHost，在 Carousel 公开只读可绑定的 IsPreviousButtonVisible、IsNextButtonVisible。见[已确认契约](#208-carousel-模板宿主和导航部件的专用样式)。 | 已实施、已验证，已提交 |
| 209 | BorderBeam | B | 厚度和圆角默认分别跟随直接内容，可逐项覆盖。见[已确认契约](#209-borderbeam-边框与圆角的继承方式)。 | 已实施、已验证，已提交 |
| 210 | BorderBeamColorStop | B | 保留百分比色标，资源宿主显式实现，共享时首个仍在使用的控件决定颜色。见[已确认契约](#210-borderbeamcolorstop-色标资源与集合通知)。 | 已实施、已验证，已提交 |
| 211 | AdornerLayer | B | 保留现有 `Visual?` 被装饰目标和 `Control?` 装饰值，注册字段与访问器一致。见[已确认契约](#211-adornerlayer-被装饰目标的类型)。 | 保留现状 |
| 212 | 输入框附件 | C | 采用 B 的统一命名和共享注册，增加只含框内左右内容及模板的 `IInputAffixes`。见[已确认契约](#212-输入框附件的统一访问能力)。 | 已实施、已验证，已提交 |
| 213 | ListBox | B | 保留当前默认行模板，增加强类型 `OnItemPrepared`、`OnItemClearing`，由框架保证配对。见[已确认契约](#213-listbox-容器准备回调和默认行模板)。 | 已实施、已验证，已提交 |
| 214 | ListBox | C | 默认增量跟踪数据项通知，可用 `IsLiveFilteringEnabled` 关闭，保留 `RefreshFilter()`。见[已确认契约](#214-listbox-隐藏未匹配项与主动刷新筛选)。 | 已实施、已验证，已提交 |
| 215 | ScrollBar | B | 增加 `OnIsExpandedChanged`，保留原生计时与只读状态。Lite 关闭自动隐藏时常显，已展开时延迟收起。见[已确认契约](#215-scrollbar-自动隐藏、延迟与展开状态扩展点)。 | 已实施、已验证，已提交 |
| 216 | ScrollViewer | C | 在 `ScrollBar` 上生成 `ScrollBarTrackStyle` 与 `ScrollBarThumbStyle`，兼顾独立使用、按方向及指定宿主定制。见[已确认契约](#216-scrollviewer-滚动条轨道、滑块与局部主题的定制方式)。 | 已实施、已验证，已提交 |
| 217 | GroupBox | C | 放宽标题缺口部件至 `Control`，保留字符串 `HeaderTitle` 并提供 `HeaderTitleTemplate`。见[已确认契约](#217-groupbox-标题缺口、边框和内容间距的模板约定)。 | 已实施、已验证，已提交 |
| 218 | Alert | C | 保留实例 `CloseIcon`，增加 `CloseIconTemplate` 与动态主题资源。空白文本不占行，两行同时存在才留间距。见[已确认契约](#218-alert-默认关闭图标和空正文的显示语义)。 | 已实施、已验证，已提交 |
| 219 | Alert | C | `AlertTitleStyle` 保证单个 `MarqueeLabel`，`AlertDescriptionStyle` 使用 `ContentPresenter`，支持显式内容模板。见[已确认契约](#219-alert-标题与说明的语义样式目标)。 | 已实施、已验证，已提交 |
| 220 | Breadcrumb | C | 直接条目按非空单项模板、适用的父级模板、原生呈现回退。控件和空内容不自动套父级模板。见[已确认契约](#220-breadcrumb-直接条目与全局-itemtemplate-的优先级)。 | 已实施、已验证，已提交 |
| 221 | ComboBox | C | 新增 `SelectionCommitted`，表单默认读写 `SelectedItem`，指定 `SelectedValueBinding` 后读写有效选中值。见[已确认契约](#221-combobox-展示值、表单值和键盘提交事件的职责)。 | 已实施、已验证，已提交 |
| 222 | ComboBox | C | 新增仅定制下拉行的 `DropDownItemTemplate`。保留专用样式、原始模板数据和分层回退，修正嵌套隔离。见[已确认契约](#222-combobox-弹层及选项行的模板定制入口)。 | 已实施、已验证，已提交 |
| 223 | MenuItemData | B | `Children` 为仅可读取引用的 `ObservableCollection<IMenuItemData>`，同级用 `Move`，已有父级的节点用 `MoveTo` 显式迁移。见[已确认契约](#223-menuitemdata-子集合更新与重新挂载的规则)。 | 已实施、已验证，已提交 |
| 224 | Menu | C | 统一 `MaxVisibleRows`，新增 `MaxPopupHeight`，启用滚动时取较小上限，关闭时暂停两项限制。见[已确认契约](#224-menu-显示行数与禁用滚动)。 | 已实施、已验证，已提交 |
| 225 | Menu.Closed | C | 保留同步逻辑关闭，新增 `CloseAsync()` 和 `CloseCompleted`，以本轮全部弹层退出为完成条件。见[已确认契约](#225-menu-关闭回调与弹层离场的时序)。 | 已实施、已验证，已提交 |
| 226 | MenuItemGroup | C | 保留组内导航选择，关闭时清理。`MenuFlyout` 和 `TreeViewFlyout` 的 `ItemContainerTheme` 沿所属逻辑条目树传递，最近覆盖优先。见[已确认契约](#226-menuitemgroup-组内导航与两种-flyout-的容器主题)。 | 已实施、已验证，已提交 |
| 227 | DateViewer | B | 两种视图统一使用 `IsHeaderVisible` 与三态 `IsWeekNumberColumnVisible`。表头保留三个分组条件，增加两个只读单步按钮可见状态。见[已确认契约](#227-dateviewer-表头导航和周号列)。 | 已实施、已验证，已提交 |
| 228 | Tag | C | `IsClosable` 独立控制关闭。保留 `CloseIcon`，增加 `CloseIconTemplate`，公开只读 `EffectiveCloseIcon`。各设计语言必须提供关闭按钮的默认模板。见[已确认契约](#228-tag-关闭按钮和默认图标模板)。 | 已实施、已验证，已提交 |
| 229 | CheckableTagGroup | B+C | `CheckedChanged` 提供模式变化标识和前后选择快照。组公开只读、可绑定的 `EffectiveCheckedItems`，普通 `ItemsControl` 可承载标签。见[已确认契约](#229-checkabletaggroup-选择快照和集合宿主)。 | 已实施、已验证，已提交 |
| 230 | RadioButtonGroup | B | 保留双向 `CheckedItem` 和待匹配值，新增只读、可绑定的 `EffectiveCheckedItem`。显式 null 清空，移除已选项不恢复预选。见[已确认契约](#230-radiobuttongroup-初始选择和有效选中项)。 | 已实施、已验证，已提交 |
| 231 | RadioButtonGroup | B | `CheckedChanged` 跟随 230 的 `EffectiveCheckedItem`，前后值取实际选中对象。互斥与默认同步回写完成后按提交顺序通知。见[已确认契约](#231-radiobuttongroup-勾选变化的时机与前值)。 | 已实施、已验证，已提交 |
| 232 | CandidateList | B | `ActiveItem`、`ActiveIndex` 表达活动候选，提交保留选择，Escape 仅取消导航。`Committed`、`Canceled` 携带对象和源索引快照。见[已确认契约](#232-candidatelist-活动候选与确认选择)。 | 已实施、已验证，已提交 |
| 233 | ButtonSpinner | B | 四个附件位置保留原始输入并直接支持 `IIconTemplate`，各设计语言必须提供默认呈现兜底。见[已确认契约](#233-buttonspinner-原始附件与图标模板)。 | 已实施、已验证，已提交 |
| 234 | ButtonSpinner | C（命名 A） | `double? SpinnerHandleWidth` 为 null 时自动测量，设计语言宽度为下限。保留 Padding，新增 `IncreaseAutomationName`、`DecreaseAutomationName`。见[已确认契约](#234-buttonspinner-手柄布局和辅助功能名称)。 | 已实施、已验证，已提交 |
| 235 | ArrowDecoratedBox | B+C | 保留实时查询 `GetMaskBounds()`，增加只读 `ArrangedMaskBounds` 及指定坐标系的 `TryGetMaskBounds`。锚点间距归宿主管理。见[已确认契约](#235-arrowdecoratedbox-遮罩边界与锚点间距)。 | 已实施、已验证，已提交 |
| 236 | Spin | B | 显式图标尺寸优先，单边补齐为正方形，双边各自保留。指示区域以预设为下限，按需扩展。见[已确认契约](#236-spin-自定义图标尺寸和指示区域)。 | 已实施、已验证，已提交 |
| 237 | Result | B+C | 新增 `StatusImageTemplate`，各设计语言按状态提供动态模板，内置图形兜底。操作区按有效内容占位。见[已确认契约](#237-result-操作区与状态图片模板)。 | 已实施、已验证，已提交 |
| 238 | Empty | B | 图源按 `Image`、`SvgMarkup`、`SvgPath`、`PresetImage` 依次回退，增加 `IsImageVisible`。保留默认插图，显式 null 可取消预设。见[已确认契约](#238-empty-默认插图与图源优先级)。 | 已实施、已验证，已提交 |
| 239 | Empty | B | 说明默认空白收起，新增 `IsDescriptionSpaceReserved` 可保留一行。两种图片共用 `EmptyImageStyle`。见[已确认契约](#239-empty-说明文字留白与两种图像的样式入口)。 | 已实施、已验证，已提交 |
| 240 | MarqueeLabel | C | `ScrollSpeed` 使用 DIP/s，`RepeatSpacing` 默认自动，显式值指定固定距离。按最终排列更新播放。见[已确认契约](#240-marqueelabel-速度间距及播放更新的派生类约定)。 | 已实施、已验证，已提交 |
| 241 | Masonry | B | 保留 `LayoutChanged` 合并通知，`MasonryItemLayout.Item` 保存数据项身份，新增 `GetLayoutSnapshot()` 按需查询有效排列。见[已确认契约](#241-masonry-合并通知与最终布局快照)。 | 已实施、已验证，已提交 |
| 242 | Calendar | C | `DateTime Value` 保留完整时间和 Kind，选日只替换年月日。农历及选择事件按最终提交值同步。见[已确认契约](#242-calendar-时间保留与农历选择事件)。 | 已实施、已验证，已提交 |
| 243 | Calendar | C | 复用 `DateViewerPresentation`，周号列用两态 `IsWeekNumberColumnVisible`。农历采用三种 `HolidayDisplayMode`。见[已确认契约](#243-calendar-布局周号和农历显示)。 | 已实施、已验证，已提交 |
| 244 | Drawer | B | `Dimension PushDistance` 由父级配置。仅当前活动层响应自身遮罩，守住钉住状态，换宿主保留打开请求并清理旧输入。见[已确认契约](#244-drawer-嵌套推移遮罩关闭与宿主切换)。 | 已实施、已验证，已提交 |
| 245 | SplitView | C | `PaneDismissTriggers` 独立控制外部点击、Escape、返回。IsPaneOpen 默认双向，换边保留焦点，关闭移出隐藏区域。见[已确认契约](#245-splitview-方向切换焦点与轻触关闭)。 | 已实施、已验证，已提交 |
| 246 | 消息与通知 | B | 两个管理器共用 `HoverPauseMode`。Expiration 为总时长，托管通知卡片变更时同步到期计时和进度。见[已确认契约](#246-消息与通知悬停暂停策略与到期时间)。 | 已实施、已验证，已提交 |
| 247 | ListView | C | 新增 `CreateListCollectionView` 强类型工厂和局部描述器两个扩展重载。保留普通绑定自动推断，歧义不依赖首行或接口顺序。见[已确认契约](#247-listview-自定义集合的项类型推断与注册要求)。 | 已实施、已验证，已提交 |
| 248 | 主题枚举 | B | 复议后只保留 `SharedTokenKey` 和各控件的 `XxxTokenKey` 作为资源键，C# 与 AXAML 共用。编号仅在当前 Schema 中有效。同步修订 199。见[已确认契约](#248-主题枚举统一公开资源键)。 | 已实施、已验证，已提交 |
| 249 | 抽象基类 | B | 支持第三方实现的抽象基类使用 `protected` 构造函数，六个只供框架派生的共享基类使用 `private protected`。保留具体类型的公开构造入口。见[已确认契约](#249-抽象基类的构造函数可见性)。 | 已实施、已验证，已提交 |

## 评审详情

### 162 HyperLinkButton 加载指示器

同一任务是在“导出”链接加载时将默认图标换成旋转的 `SyncOutlined`，保留正文。旧版主题直接创建 `LoadingOutlined`。当前 [HyperLinkButton](../../../src/AtomUI.Desktop.Controls/Buttons/HyperLinkButton.cs) 通过 `AddOwner` 复用 Button 的可空 `IDataTemplate` 属性。[默认主题](../../../src/AtomUI.Desktop.Controls/Buttons/Themes/HyperLinkButtonTheme.axaml) 仅在加载时设置 `ContentTemplate`，没有向指示器传入 `Content`。

**A · 仅保留现有模板。** 适合样式复用或任意视觉。好处是每次按需创建，代价是换一个图标也要声明数据模板。默认没有业务数据，不能假定模板直接继承链接的 ViewModel。

```xml
<atom:HyperLinkButton Content="导出" IsLoading="True">
    <atom:HyperLinkButton.LoadingIndicatorTemplate>
        <DataTemplate>
            <antdicons:SyncOutlined LoadingAnimation="Spin" />
        </DataTemplate>
    </atom:HyperLinkButton.LoadingIndicatorTemplate>
</atom:HyperLinkButton>
```

**B · 新增 `PathIcon? LoadingIcon`，保留模板。** 与 [Icon](../../../src/AtomUI.Controls/Buttons/AbstractHyperLinkButton.cs) 对称。非空加载图标优先，清空后恢复模板。未配置模板时走主题，显式空模板仍保留空槽。通过 [IconPresenter](../../../src/AtomUI.Controls/Icon/IconPresenter.cs) 同步图标大小与画刷。适合单个按钮直接换图标。局部声明会提前构造实例，不能在多个按钮间共享同一个视觉实例，批量样式用模板。参考 [Ant Design Button 的加载图标](https://ant.design/components/button/) 和同库 `AbstractSelect.SuffixLoadingIcon`。

```xml
<atom:HyperLinkButton Content="导出" IsLoading="True"
    LoadingIcon="{antdicons:AntDesignIconProvider Kind=SyncOutlined, Animation=Spin}" />
```

**C · 新增 `object? LoadingIndicator`，与模板配对。** 参考 [Avalonia ContentControl](https://docs.avaloniaui.net/controls/data-display/contentcontrol) 和 [ComboBox 的内容、模板配对](../../../src/AtomUI.Desktop.Controls/ComboBox/Themes/ComboBoxTheme.axaml)。可直接放控件，也可把数据交给模板。适合需要进度数据等独立输入的场景。需将默认旋转图标改为按条件回退，确保它不会覆盖自定义内容。普通内容宿主也需额外处理图标画刷。

```xml
<atom:HyperLinkButton Content="导出" IsLoading="True">
    <atom:HyperLinkButton.LoadingIndicator>
        <antdicons:SyncOutlined LoadingAnimation="Spin" />
    </atom:HyperLinkButton.LoadingIndicator>
</atom:HyperLinkButton>
```

**证据与建议。** 在 Avalonia 12.2.1 的 Headless 环境验证当前 Ant Design 主题。无类型模板两次进入加载时各构建一次，退出后子元素移除。模板输入为 `null`，要求字符串数据的模板未生成子元素。显式空模板留下宽 14、右间距 4 的槽，清除本地值后恢复默认图标。独立验证 B、C 的宿主机制，图标宿主的宽度由 14 改为 20、画刷由红改蓝，子图标均跟随。通用宿主同时设置默认模板和自定义图标时显示默认图标，移除模板后才显示自定义图标。传入字符串配套匹配模板时可取得该字符串。B、C 是拟议接口，未实现。

已确认 B。本项确定 HyperLinkButton 的使用方式，直接换图标可复用普通图标语义，复杂视觉继续走模板。后续[第 166 项](#166-dropdownbutton-加载图标的模板宿主)已确认统一按钮家族的入口，合批实施时通过 `Button.LoadingIconProperty.AddOwner<HyperLinkButton>()` 共享注册。尚未实施。

### 163 SplitButton 两段共用的外观配置

用一个配置让“保存”和菜单触发段同时呈现实心主色，不分别设置两段。旧版的 `IsPrimaryButtonType` 只在 `Default`、`Primary` 之间切换，派生的 `EffectiveButtonType` 供读取和模板使用。当前 [SplitButton](../../../src/AtomUI.Desktop.Controls/SplitButton/SplitButton.cs) 复用 Button 的 `ButtonType` 注册，两段直接绑定同一预设。旧布尔源不能直接赋给枚举，可用[条件样式类](https://docs.avaloniaui.net/docs/styling/style-classes)绑定布尔值并由样式设置预设，代价是多一条样式规则。

**A · 保持现有预设。** `ButtonType` 提供 Default、Primary、Dashed、Text、Link，保留 `IsDanger`。常用外观只需一个值，不能直接表达成功色浅填充。参考 [Ant Design Dropdown.Button](https://4x.ant.design/components/dropdown/) 和 [SplitButton 主题](../../../src/AtomUI.Desktop.Controls/Buttons/Themes/SplitButtonTheme.axaml)。

```xml
<atom:SplitButton Content="保存" ButtonType="Primary" />
```

**B · 保留预设，按需覆盖。** 增加宿主级 `ButtonColor? Color` 和 `ButtonVariant? Variant`，默认均为空。与 [Button](../../../src/AtomUI.Desktop.Controls/Buttons/Button.cs) 和第 159 项相同，显式值分别覆盖对应维度，颜色优先于 `IsDanger`，清除覆盖后按当前预设计算。可统一业务外观，代价是需要明确优先级并同步两段、接缝和交互反馈。参考 [Ant Design Button](https://ant.design/components/button/) 的预设与组合关系，逐维覆盖遵循 AtomUI 的现有行为。

```xml
<atom:SplitButton Content="保存" ButtonType="Primary" />
<!-- 需要改变业务外观时，同一宿主即可表达 -->
<atom:SplitButton Content="保存" Color="Success" Variant="Filled" />
```

**C · 直接配置颜色和变体。** 外观由 `Color` 和 `Variant` 表达，保留 `IsDanger` 作为未指定颜色时的危险色开关。配置时不用协调预设与覆盖值，但丢失与 Button 共用单个 `ButtonType` 值的便利。参考 [PrimeNG SplitButton](https://github.com/primefaces/primeng/blob/c7b8c48edcaff4196749ab52626fa0a10ba89c89/packages/primeng/src/splitbutton/splitbutton.ts#L50-L76) 将颜色语义和描边独立传入两段，具体属性为拟议设计。

```xml
<atom:SplitButton Content="保存" Color="Primary" Variant="Solid" />
```

**证据与建议。** 在 Avalonia 12.2.1 Headless、Ant Design 主题下动态切换，五种预设均传入两段。仅 Primary 显示分隔线，开启危险色两段同步。单独验证普通 Button，Primary 与 Primary 色加 Solid 的静态背景均为 `#ff126bee`，可独立覆盖为 Dashed 并清除恢复。B 和 C 尚未在 SplitButton 实现。推荐 B，保留预设直用能力和同族一致性。若只需五种预设则 A 足够。B 或 C 应按最终变体和颜色处理 [SplitButtonPanel](../../../src/AtomUI.Desktop.Controls/SplitButton/SplitButtonPanel.cs) 的边框重叠、主题分隔线与悬停色，验证实心切虚线及反向切换，不引入逐段外观属性。

已确认 B。沿用第 159 项的预设与覆盖规则，不恢复 `IsPrimaryButtonType` 或 `EffectiveButtonType`，不提供逐段外观属性。

### 164 SplitButton 宽度与快捷键的作用范围

共同场景为宽 200 的“保存”按钮，Ctrl+S 触发主操作，副按钮的 `SaveMenu` 提供“另存为”。文件没有修改时 `SaveCommand.CanExecute` 为假，但“另存为”可执行。

旧版 Custom 会把 Width 和 MinWidth 复制给两个内部按钮。当前 [布局面板](../../../src/AtomUI.Desktop.Controls/SplitButton/SplitButtonPanel.cs) 将宽度用于整体，保留副按钮和接缝所需空间。当前 [SplitButton](../../../src/AtomUI.Desktop.Controls/SplitButton/SplitButton.cs) 显式声明两个 Button 类型的模板部件，主段执行默认操作，副段锚定 Flyout。HotKey 签名仍为 `KeyGesture?`，由复用 Avalonia Button 的注册改为宿主独立注册，窗口快捷键经过可取消的 Click。建议三个方案均保留这些变化。主命令不可执行时整组禁用是两版共有的行为，本项评估它与主操作边界的一致性。

**A · 命令控制整体，维持现状。** 适合同一权限覆盖整组动作的场景。开发者只需提供一个判断，但文档未修改时也无法打开“另存为”。本地 Avalonia 12.2.1 的 `SplitButton.IsEnabledCore` 与 AtomUI 均将命令可执行性计入整个控件的启用条件。

```xml
<atom:SplitButton Width="200" Content="保存" HotKey="Ctrl+S"
                  Command="{Binding SaveCommand}" Flyout="{StaticResource SaveMenu}" />
```

**B · 命令只控制主操作，整体由 IsEnabled 控制。** 同一调用即可保留菜单。整组需要锁定时可绑定宿主的 IsEnabled。没有新增属性。代价是只处理 Click 而不提供命令的场景无法直接单独禁用主段。参考 [MewUI 的命令与主段状态](https://github.com/aprillz/MewUI/blob/5a7f5b7c0e8d14f8158ca2dbe1da9f50be6e0abd/src/MewUI/Controls/SplitButton.cs#L152-L176)。

```xml
<atom:SplitButton Width="200" Content="保存" HotKey="Ctrl+S"
                  IsEnabled="{Binding IsDocumentOpen}"
                  Command="{Binding SaveCommand}" Flyout="{StaticResource SaveMenu}" />
```

**C · 在 B 上增加主段开关。** 新增 `bool IsPrimaryButtonEnabled`，默认 true。适用于只有 Click 事件或需要额外限制主操作的场景。开关只能进一步禁用，不能绕过 CanExecute 或父级禁用。代价是多一个绑定入口，容易重复维护同一业务条件。参考 [Fluent UI 的 primaryDisabled](https://github.com/microsoft/fluentui/blob/41c47efe2b07199f9fad2851a73b3dc4d6e40c68/packages/react/src/components/Button/BaseButton.tsx#L637-L650)。

```xml
<atom:SplitButton Width="200" Content="保存" HotKey="Ctrl+S"
                  IsPrimaryButtonEnabled="{Binding CanSave}"
                  Click="HandleSave" Flyout="{StaticResource SaveMenu}" />
```

**证据与建议。** Avalonia 12.2.1 Headless 下实测 A，Custom 分别设 Width=200 和 MinWidth=220 时组合宽度分别为 200 和 220。Ctrl+S 触发一次 Click 和一次命令，处理 Click 后不执行命令。主段 Enter 执行一次，副段 Enter 及主段 F4 均打开菜单，不额外执行命令。命令不可用时主副段均禁用，副段无法获得焦点。卸载后更改快捷键并重新挂载，仅新快捷键生效。推荐 B。若选择 B 或 C，验收需覆盖主段指针、Enter、Space、HotKey 和 Click 的同一禁用条件，副段保持可聚焦、键盘和指针可开菜单，整组禁用时所有入口都不可用。两个拟议方案尚未实施。

已确认 B。保留组合级 `IsEnabled`，由控件负责同步主按钮、键盘输入与快捷键的可执行性。

### 165 DropdownButton 展开指示与菜单宽度

场景为宽 200 的“导出”按钮，隐藏尾端图标，菜单至少与按钮等宽，长内容允许撑开。三案均保留 `IsOpenIndicatorVisible`（旧 `IsShowOpenIndicator`，默认 true）。它控制 [PART_DropdownIndicator](../../../src/AtomUI.Desktop.Controls/Buttons/Themes/DropdownButtonTheme.axaml) 并保留 `OpenIndicator` 配置。弹层尖角由 `IsArrowVisible` 单独控制，默认 false。

**A · 保留现有布尔开关。** `IsPopupMatchSelectWidth` 已改为 `IsPopupMatchButtonWidth`，默认 false。直接绑定布尔配置最方便，但 Match 容易让人以为菜单严格等宽。参考 [MUI Select 的 autoWidth](https://mui.com/material-ui/api/select/) 的两种行为，开关方向与本控件不同。[当前菜单测量](../../../src/AtomUI.Desktop.Controls/Flyouts/MenuFlyoutPresenter.cs) 只取内容和锚点宽度中的较大值。

```xml
<atom:DropdownButton Width="200" Content="导出" IsOpenIndicatorVisible="False"
                     DropdownFlyout="{StaticResource ExportMenu}"
                     IsPopupMatchButtonWidth="True" />
```

**B · 公开数值型 PopupMinWidth。** 默认 0 表示按钮不另加下限，菜单自身约束始终保留。既可绑定自身宽度也可直接指定数值下限。参考 Avalonia 12.2.1 Fluent 的 ComboBox 主题将弹层 MinWidth 绑定到控件 Bounds.Width。语义明确，但每个需要跟随按钮的调用方都要知道应绑定实际布局宽度。

```xml
<atom:DropdownButton Width="200" Content="导出" IsOpenIndicatorVisible="False"
                     DropdownFlyout="{StaticResource ExportMenu}"
                     PopupMinWidth="{Binding $self.Bounds.Width}" />
```

**C · 使用强类型 PopupWidth。** 沿用第 117 项的配置方式，支持 `Auto`（默认，按内容）、`AtLeastButtonWidth`（按钮作下限）、`MatchButton`（请求等宽）和固定数值（DIP）。参考 [Ant Design Select 的宽度配置](https://ant.design/components/select/) 与 [Flutter DropdownButton.menuWidth](https://api.flutter.dev/flutter/material/DropdownButton/menuWidth.html)，分开表达下限与指定宽度。调用方无需编写尺寸绑定，代价是需要实现类型转换、绑定和约束处理，旧布尔源也不能直接赋值。等宽和固定值仍受菜单自身及可用空间限制。

```xml
<atom:DropdownButton Width="200" Content="导出" IsOpenIndicatorVisible="False"
                     DropdownFlyout="{StaticResource ExportMenu}"
                     PopupWidth="AtLeastButtonWidth" />
```

**证据与建议。** Avalonia 12.2.1 Headless 下实测，虚线按钮隐藏指示器后自然宽度从 134 变为 114，原图标仍在。菜单自然宽 120 时启用 A 得到 200，调宽按钮后跟到 276。按钮恢复 200，长内容在开关两种状态下均为 338。菜单换到另一按钮后短内容按新锚点宽 152 展示。另用独立 MenuFlyoutPresenter 验证布局机制，长内容在下限 200 时宽 296，指定宽度 200、240 时分别为 200、240，清除后恢复 296。B、C 尚未实现。推荐 C，保留 A 的实际能力并允许显式选择等宽。若仅需要布尔切换则 A 更直接，若主要需求是任意数值下限则 B 更直接。验收需覆盖开关或模式切换、共享菜单换主、打开中改宽、原最小宽度与绑定保留。

已确认 C。宽度下限和等宽请求分别表达。沿用第 117 项的值类型设计方式，保留各控件自身的默认策略。

### 166 DropdownButton 加载图标的模板宿主

用例为“导出”下拉按钮加载时显示旋转的 SyncOutlined，正文和尾端展开指示器保持独立。旧版 DropdownButton 已继承 Button.LoadingIndicatorTemplate，但默认模板写死 LoadingOutlined。当前 [DropdownButtonTheme](../../../src/AtomUI.Desktop.Controls/Buttons/Themes/DropdownButtonTheme.axaml) 的 PART_LoadingIcon 是 ContentPresenter，[基础主题](../../../src/AtomUI.Desktop.Controls/Buttons/Themes/DropdownButtonBaseTheme.axaml) 在加载时接入模板。旧的图标类型选择器不再命中。三个方案都保留 ContentPresenter 和通用模板的能力，避免把可用内容限制为 PathIcon。

**A · 仅保留现有模板入口。** 适合主题批量配置和非图标视觉，按需创建独立内容。单个按钮换图标也要写 DataTemplate。参考 [Avalonia 内容模板](https://docs.avaloniaui.net/controls/data-display/contentcontrol) 和当前主题。

```xml
<atom:DropdownButton Content="导出" IsLoading="True">
    <atom:DropdownButton.LoadingIndicatorTemplate>
        <DataTemplate>
            <antdicons:SyncOutlined LoadingAnimation="Spin" />
        </DataTemplate>
    </atom:DropdownButton.LoadingIndicatorTemplate>
</atom:DropdownButton>
```

**B · 在 Button 上增加可绑定的 PathIcon? LoadingIcon。** DropdownButton 继承该入口。非空时在原槽内用 [IconPresenter](../../../src/AtomUI.Controls/Icon/IconPresenter.cs) 承载，按按钮尺寸与画刷同步。清空后恢复原有模板，显式空模板仍保留空槽。与第 162 项的语义一致。普通按钮及 SubmitButton、ResetButton、DialogButton 也会继承此属性。局部设置最简，但直接传入的视觉实例会提前创建，不能由多颗按钮同时挂载。共享样式继续用模板。参考 [Ant Design Button 自定义加载图标](https://ant.design/components/button/)。

```xml
<atom:DropdownButton Content="导出" IsLoading="True"
    LoadingIcon="{antdicons:AntDesignIconProvider Kind=SyncOutlined, Animation=Spin}" />
```

**C · 增加专用 IconTemplate? LoadingIconTemplate。** 参照 [Cascader 的图标模板](../../../src/AtomUI.Desktop.Controls/Cascader/Themes/CascaderViewItemTheme.axaml)，加载时优先用 IconTemplatePresenter 从共享模板生成独立的 PathIcon，未设置时回退 LoadingIndicatorTemplate。适合共享图标并自动同步尺寸与画刷。代价是存在两个名称接近的模板入口，单次配置仍需模板声明。

```xml
<atom:DropdownButton Content="导出" IsLoading="True">
    <atom:DropdownButton.LoadingIconTemplate>
        <atom:IconTemplate>
            <antdicons:SyncOutlined LoadingAnimation="Spin" />
        </atom:IconTemplate>
    </atom:DropdownButton.LoadingIconTemplate>
</atom:DropdownButton>
```

**证据与建议。** Avalonia 12.2.1 Headless 下实测当前虚线 DropdownButton。22 × 14 的加载槽可呈现 SyncOutlined 或 Border，两个按钮用同一数据模板得到不同实例。退出后槽的 Child 清空，普通图标恢复，尾端指示器始终可见且宽 12。用现有模板承载两个拟议内部机制，IconPresenter 能在再次加载时显示同一个局部图标，IconTemplatePresenter 能从同一模板生成两个独立图标。B、C 的公开属性、优先级和跨控件主题尚未实施。推荐 B，既保留通用模板，又与链接按钮的直接配置方式一致。若只做模板宿主调整且不扩大 Button 的公开 API，选 A。

已确认 B，统一按钮家族的加载图标入口。第 162 项的属性注册通过 Button.LoadingIconProperty.AddOwner 实现，保留原定优先级和显式空模板语义。

### 167 FloatButton 悬浮按钮导航

场景为从悬浮帮助按钮打开 `https://example.com/help`。在 v6.3.5 中，AbstractFloatButton 声明 `Uri? Href`，AbstractFloatButtonHost 添加属性所有者并转发地址，但没有点击导航实现。当前二者均移除了 Href 与 HrefProperty。旧实现的缺陷不足以判定声明式导航没有价值。

**A · 仅使用 Command，维持现状。** [Host](../../../src/AtomUI.Controls/FloatButton/AbstractFloatButtonHost.cs) 将命令、参数和数据上下文传给真实按钮。使用方提供接收 Uri 的 OpenLinkCommand，并在应用内调用导航服务。适合权限、内部路由或自定义失败处理，代价是静态地址也需要额外的命令实现。参见 [MVVM Toolkit 命令参数](https://learn.microsoft.com/en-us/dotnet/communitytoolkit/mvvm/generators/relaycommand#command-parameters)。

```xml
<atom:FloatButtonHost Tooltip="帮助" Command="{Binding OpenLinkCommand}"
                      CommandParameter="{Binding HelpUri}" />
```

**B · 恢复 Href 并补齐导航。** 恢复两个抽象基类的可绑定地址及注册字段，实际点击才请求导航。与 [Ant Design FloatButton](https://ant.design/components/float-button/) 的命名接近，自定义派生按钮也能直接使用。代价是 [回顶按钮](../../../src/AtomUI.Controls/FloatButton/AbstractBackTopFloatButton.cs) 和回顶宿主也会继承，必须明确地址与滚动动作的关系，且与库内 NavigateUri 用语不同。

```xml
<atom:FloatButtonHost Tooltip="帮助" Href="https://example.com/help" />
```

**C · 普通 FloatButton 和 FloatButtonHost 增加 NavigateUri。** 采用 `StyledProperty<Uri?>`，默认 null，宿主通过 AddOwner 共用并将值传给真实按钮。保留 Command 处理业务导航。与 [Avalonia HyperlinkButton](https://docs.avaloniaui.net/controls/input/buttons/hyperlinkbutton)、[AtomUI 链接按钮](../../../src/AtomUI.Controls/Buttons/AbstractHyperLinkButton.cs)和 BreadcrumbItem 命名一致。仅普通悬浮按钮及其宿主公开，分组内的普通子按钮可使用，回顶和分组宿主不新增导航职责。从抽象基类直接派生的类型不会自动获得该属性。

```xml
<atom:FloatButtonHost Tooltip="帮助" NavigateUri="https://example.com/help" />
```

**原推荐 C。** B、C 均建议由真实按钮处理激活。Click 已处理时不执行默认动作。配置 Command 时只走命令，命令不可执行时不回退到地址。未配置命令且地址有效时使用所属 TopLevel 的 Launcher，避免点击后卸载、换址或重挂导致旧请求打开。宿主只转发，不二次启动。

**验证边界。** Avalonia 12.2.1 Headless 实测当前 FloatButtonHost，Enter 每次触发一次命令，更新地址参数后收到新值，处理 Click 或禁用命令后均不执行。重新挂载重建真实按钮并获得最新参数。用路由结束时的计数器模拟无命令且 Click 未处理时的默认动作，仅该条件满足时记录一次。未调用外部启动器。B、C 均未实施。

#### C+ 默认导航与派生宿主复用

**已确认 C+。** 保留 C 的公开形态。普通按钮与宿主通过 `AddOwner` 复用 [AbstractHyperLinkButton.NavigateUriProperty](../../../src/AtomUI.Controls/Buttons/AbstractHyperLinkButton.cs)。地址为默认动作，业务命令接管时不再自动导航。不新增优先级开关，不写入或替换 Command、CommandParameter 绑定。Command 为 null 时恢复默认导航，命令不可执行或执行失败均不回退。NavigateUri 不作为隐式命令参数。

```xml
<atom:FloatButtonHost Tooltip="帮助" NavigateUri="{Binding HelpUri}" />
```

- 真实按钮统一处理激活。禁用或 Click 已处理时不启动导航。按实际命令值判断，非空命令即使不可执行也不能回退打开地址。点击期间命令或地址变化、排队期间卸载或换址均放弃旧请求。仅检查最终地址相等不足以识别先改后改回的情况。
- 普通第三方控件从 FloatButton、FloatButtonHost 派生即可继承。自定义宿主若直接继承 AbstractFloatButtonHost，可将同一属性 `AddOwner` 到自己的类型，提供 CLR 包装器并沿用 [BindFloatButtonProperties](../../../src/AtomUI.Controls/FloatButton/AbstractFloatButtonHost.cs)。拟由该方法仅在两端都注册了同一属性时自动转发，随挂载释放。无需每个宿主都实现点击或导航。回顶按钮和回顶宿主不注册此属性。
- 修正 C 的继承判断。没有友元权限的外部程序集不能直接实现 [AbstractFloatButton.CreateBadge](../../../src/AtomUI.Controls/FloatButton/AbstractFloatButton.cs) 的 `private protected abstract` 成员。v6.3.5 也有同样访问级别的 ConfigureBadge。直接派生具体按钮、具体宿主和抽象宿主均可编译。导航评审不改变徽标工厂的访问级别。
- 外部程序集编译验证直接实现抽象按钮时报 CS0534，尝试重写受限工厂时报 CS0115。Avalonia 12.2.1 Headless 临时原型用计数器代替外部启动器，验证命令和地址共存、命令禁用、Click 取消、点击中换址及改回、重新挂载、派生宿主注册和回顶控件隔离。实测宿主未赋命令时，真实按钮的 `IsSet(CommandProperty)` 仍可能为真，不能用作命令存在的判断。仅验证原型，正式接口及实际系统启动尚未实施。

### 168 BackTopFloatButtonHost 回顶目标的配置与读取

场景为回顶宿主位于嵌套滚动区，调用方需要读取实际回顶目标，允许临时指定外层容器、恢复自动选择和重新挂载。v6.3.5 在挂载时将默认找到的祖先写入 Target。当前 [BackTopFloatButtonHost](../../../src/AtomUI.Desktop.Controls/FloatButton/BackTopFloatButtonHost.cs) 在转发时解析最近的视觉祖先，读取宿主的 [Target](../../../src/AtomUI.Controls/FloatButton/AbstractBackTopFloatButtonHost.cs) 只得到外部配置。独立 BackTopFloatButton 的 Target 语义不变。

**A · 保持现状。** 自动选择不污染原始配置，常规回顶无需额外属性。要获知实际目标，调用方必须复现祖先查找和挂载规则，持续观察更难。适合只关心回顶行为的调用方。Avalonia 12.2.1 的 Popup.Open 也会在 PlacementTarget 为空时于内部查找默认目标。

```csharp
var viewer = host.IsAttachedToVisualTree()
    ? host.Target ?? host.FindAncestorOfType<Avalonia.Controls.ScrollViewer>()
    : null;
```

**B · 保留 Target，新增只读可绑定的 EffectiveTarget。** 在 AbstractBackTopFloatButtonHost 以只读 DirectProperty 暴露 `Avalonia.Controls.ScrollViewer?`。使用与实际按钮相同的一次解析结果，显式配置优先，配置为空时选择最近的视觉祖先。未挂载、已卸载或无目标时为 null，保留显式 Target 及其绑定。优点是配置与结果可分别绑定，代价是宿主负责同步和释放。参照 [Avalonia 的请求值与实际主题](https://docs.avaloniaui.net/docs/styling/theme-variants) 和 [AtomUI EffectiveStatus](../../../src/AtomUI.Controls/Steps/AbstractStepsItem.cs)。

```csharp
var viewer = host.EffectiveTarget;
```

```xml
<atom:BackTopFloatButtonHost x:Name="BackTop" />
<TextBlock Text="{Binding #BackTop.EffectiveTarget.Name, FallbackValue=无目标}" />
```

**C · 单一 Target 返回解析结果。** 通过 Avalonia 属性强制求值在挂载时补充空配置，卸载时重新计算。读取简短，适合单向配置，但难以从值区分手动指定和自动选择。参考 [WPF ContextMenu 的 PlacementTarget](https://learn.microsoft.com/en-us/dotnet/api/system.windows.controls.contextmenu.placementtarget?view=windowsdesktop-9.0) 由宿主补充目标的模式。双向绑定原型出现错误回写。

```csharp
var viewer = host.Target;
```

**原型验证。** Avalonia 12.2.1 Headless，内外滚动区的视口和内容高度分别为 180/650、300/900。当前 A 自动选择内层时 Target 为空，真实按钮使用内层。B 原型在显式指定外层、恢复自动选择、离树和重挂到外层时依次返回外层、内层、null、外层，绑定观察值与真实按钮一致，未回写自动结果。离树后即使显式 Target 保留，EffectiveTarget 也为空。C 的 CoerceValue 原型在双向绑定下把内层写回源，重挂到外层仍指向内层。只切换为单向绑定后恢复正常。B 和 C 均为临时原型，未改动产品代码。

已确认 B。在 AbstractBackTopFloatButtonHost 提供只读 DirectProperty，复用实际按钮的目标解析结果，自动查找不回写 Target 或绑定源。

### 169 ToggleSwitch 滑块状态

**已确认 B+，已实施、已验证，已提交。** 采用 B 的公开滑块加载属性，并将命令式操作放在宿主上。

- `ToggleSwitch` 提供 `public void StartLoading()` 和 `public void StopLoading()`，分别将宿主原有的 `IsLoading` 设为 true 和 false。使用 `SetCurrentValue` 保留现有绑定，反复开始或停止不重复启动动画。通过同一状态协调输入禁用、动画与视觉反馈，不改写开发者的 `IsEnabled` 值或绑定。
- 公开 `SwitchKnob.IsLoading` 和 `public static readonly StyledProperty<bool> IsLoadingProperty`，默认 false。模板使用单向 `IsLoading="{TemplateBinding IsLoading}"`。独立滑块提供有效的默认描边、画刷和动画时长。
- `ToggleSwitch.IsChecked` 是唯一选中状态来源，保留三态及宿主伪类。滑块不增加第二份选中状态，不恢复 `IsCheckedState`、`NotifyStartLoading()` 或 `NotifyStopLoading()`，也不在滑块上增加同义操作方法。

#### 原始候选与证据

场景为设置开关正在保存时锁定交互，已选中的滑块另设颜色并显示加载弧，第三方模板也能正确表现。v6.3.5 的 SwitchKnob.IsCheckedState 由模板绑定并参与颜色选择，NotifyStartLoading、NotifyStopLoading 由主控件调用，还直接改写滑块的 IsEnabled。当前 [主题](../../../src/AtomUI.Desktop.Controls/Switch/Themes/ToggleSwitchTheme.axaml) 改用宿主 :checked 和单向加载绑定，[SwitchKnob.IsLoading 及注册字段](../../../src/AtomUI.Controls/Switch/SwitchKnob.cs) 为 internal。外部程序集加载含该绑定的模板时抛出 FieldAccessException。三个方案都保留宿主 IsChecked 的空值、加载期间交互禁用与现有模板定制能力，均为提案。

**A · 只在开关公开状态，自动同步标准部件。** 控件负责将加载状态传给标准 PART_SwitchKnob，外部模板不需要访问内部属性。样式根据开关的 :checked 和 IsLoading 设置 [ToggleSwitchIndicatorStyle](../../../src/AtomUI.Desktop.Controls/Switch/ToggleSwitch.SemanticParts.cs)。适合仅作为模板部件使用的滑块，不能单独驱动独立滑块。Avalonia 12.2.1 Fluent 的 ToggleSwitch 同样在宿主处理选中样式。自动传递需修正，不能假定只移除原绑定即可。

```xml
<atom:ToggleSwitch IsChecked="{Binding Enabled}" IsLoading="{Binding IsSaving}" />
<!-- 自定义 ControlTemplate 中的滑块 -->
<atom:SwitchKnob Name="PART_SwitchKnob" Classes.semantic-indicator="True" />
```

**B · 仅公开滑块的 IsLoading。** 将现有 IsLoading 和 IsLoadingProperty 改为公开，默认 false。用 [TemplateBinding](https://docs.avaloniaui.net/docs/custom-controls/templated-controls) 单向传入视觉状态。选中效果沿用宿主 :checked、:unchecked、:indeterminate，不恢复 IsCheckedState。滑块可独立切换加载视觉，应用不必手动调用通知方法。代价是自定义模板必须声明绑定，显式覆盖可能造成视觉与宿主不同步。独立使用时需提供有效的默认描边、画刷和动画时长。

```xml
<atom:SwitchKnob Name="PART_SwitchKnob" Classes.semantic-indicator="True"
                 IsLoading="{TemplateBinding IsLoading}" />
```

**C · 两种状态均作为滑块的公开模板输入。** 公开 bool? IsChecked 与 bool IsLoading。自定义滑块可在自身样式中读取选中、未选中和空状态，无需访问宿主。代价是新增第二份选中状态，外部赋值可能与开关值及位置不一致。原型使用两条单向绑定验证三态同步。

```xml
<atom:SwitchKnob Name="PART_SwitchKnob" Classes.semantic-indicator="True"
                 IsChecked="{TemplateBinding IsChecked}"
                 IsLoading="{TemplateBinding IsLoading}" />
```

**原型验证。** 在独立消费程序集及 Headless 环境下，默认主题的加载和选中样式正常。去掉内部绑定后，自定义滑块的加载描边宽度为 1 但 IsLoading 仍为 false。临时公开包装器下 B 和 C 均能运行，选中且加载时专用样式命中，切换到 null 后取消选中颜色。单独使用的滑块即使 IsLoading 为 true，默认描边仍为 0，不会绘制加载弧。仅通过外部条件样式设置加载属性的实验中出现未命中，去掉该 Setter 后同一专用样式的其他 Setter 恢复，原因未定。验收需覆盖外部编译及真实加载模板、独立滑块的实际绘制、重套模板、语义样式，以及退出加载后保留显式禁用和绑定。未实施产品修改。

#### 169 补充核对：独立滑块与模板滑块的命令式调用

旧方法维护额外的 `_isLoading`，结束时无条件置 `IsEnabled = true`。临时原型将两方法改为对同一 `IsLoadingProperty` 调用 `SetCurrentValue`，不改写启用状态。独立滑块在开始和停止后均保留原显式禁用。单向 TemplateBinding 下直接停止滑块会出现宿主仍在加载、滑块已停止的状态，宿主后续变更仍可同步。双向绑定会反向改变宿主，停止滑块会提前解锁开关。对照实验使用普通属性赋值时，宿主后续切换到 false 后滑块仍为 true。

因此 B+ 的方法只操作开关自身的加载状态，模板滑块跟随宿主。独立滑块使用公开的 `IsLoading` 控制视觉。

### 170 ToggleSwitch 内容偏移与自定义面板

场景为第三方替换开关布局，显示“开”和“关”两侧内容。调用者需要观察切换过程，模板需要保持滑动、居中、按压和裁剪。下列面板片段省略相同的轨道和滑块，不能作为完整模板使用。

v6.3.5 的开关允许直接赋值 OnContentOffset 和 OffContentOffset，但重新排列会计算并覆盖值。旧版还为普通 Canvas 处理偏移。当前 [AbstractToggleSwitch](../../../src/AtomUI.Controls/Switch/AbstractToggleSwitch.cs) 收回两个 CLR setter，公开注册仍为可写的 StyledProperty，主题在宿主属性上执行 PointTransition。[ToggleSwitchContentPanel](../../../src/AtomUI.Controls/Switch/ToggleSwitchContentPanel.cs) 从 Canvas 改为 Panel，仍为 sealed。内容面板的同名属性是布局输入。两侧内容按 PART_OnContentPresenter 和 PART_OffContentPresenter 识别。外部 AXAML 把 PART_MainContainer 声明为普通 Canvas 或 Grid 均收到 AVLN2207。通用布局仍可放在标准内容面板外层。

**A · 维持当前显式绑定。** 面板如何接收位置一目了然，可替换绑定，现有动画路径不变。代价是外部仍能用 SetValue 改写宿主偏移，模板漏绑不会报错，两段内容会重叠。参考[默认主题](../../../src/AtomUI.Desktop.Controls/Switch/Themes/ToggleSwitchTheme.axaml)和 [Avalonia TemplateBinding](https://docs.avaloniaui.net/docs/custom-controls/templated-controls)。

```xml
<atom:ToggleSwitchContentPanel Name="PART_MainContainer" ClipToBounds="True"
    OnContentOffset="{TemplateBinding OnContentOffset}"
    OffContentOffset="{TemplateBinding OffContentOffset}">
    <ContentPresenter Name="PART_OnContentPresenter" Content="{TemplateBinding OnContent}" />
    <ContentPresenter Name="PART_OffContentPresenter" Content="{TemplateBinding OffContent}" />
</atom:ToggleSwitchContentPanel>
```

**B · 宿主公开只读实时值，主题统一连接面板。** 宿主两个 Point 属性改为无 setter 的 DirectProperty，发布实际动画位移。内部仍以 StyledProperty 做动画，面板保留独立的可写 StyledProperty，不能再直接 AddOwner 宿主的 DirectProperty。内置 ControlTheme 用匹配 PART_MainContainer 及其派生类型的样式 Setter 统一绑定。仅换 ControlTemplate 时免写两条绑定，完全替换 ControlTheme 时需继承或显式接入。允许继承 ToggleSwitchContentPanel，保留双标签测量和可见文字居中能力。优点是读取可靠，减少漏绑。代价是需要分离动画与公开通知，任意 Panel 仍不能直接充当内容面板。参考 [Avalonia 只读属性说明](https://docs.avaloniaui.net/docs/custom-controls/defining-properties)。

```xml
<atom:ToggleSwitchContentPanel Name="PART_MainContainer" ClipToBounds="True">
    <ContentPresenter Name="PART_OnContentPresenter" Content="{TemplateBinding OnContent}" />
    <ContentPresenter Name="PART_OffContentPresenter" Content="{TemplateBinding OffContent}" />
</atom:ToggleSwitchContentPanel>
```

**C · 在 B 上增加两侧相对微调。** 增加可绑定的 Point 属性 OnContentAdjustment 和 OffContentAdjustment，默认均为 0,0。仅对各自显示的位置做相对修正，隐藏位置继续由布局计算。适合图标、文字基线需要单独调整且不想更换模板的场景。代价是增加两个相近的概念，还需明确极端偏移和裁剪边界。原型已验证位移叠加和隐藏位置不受干扰。

```xml
<atom:ToggleSwitch OnContent="开" OffContent="关"
                   OnContentAdjustment="2,0" OffContentAdjustment="-2,0" />
```

**已确认 B，已实施、已验证，已提交。** 不新增 C 的相对调整属性。Avalonia 12.2.1 外部程序集与 Headless 实测，A 显式绑定与默认模板的位移一致，漏绑时开关两态的标签平移均为 0,0。用 SetValue 写入 333,444 后标签立即移动，再布局恢复 9,4。将 PointTransition 直接指向 DirectProperty 会抛 InvalidOperationException。B 的试验以现有动画属性驱动新增只读输出，主题 Setter 传递给内容面板。写入只读输出被拒绝，180 毫秒动画采样得到 9 个中间帧，25 次采样中开启标签位置与只读值一致。改宽、切到 null 与加长文本后的位置检查通过。C 原型加减 2 DIP 后仍可重排。尚未修改产品代码，派生面板和完整主题替换需在实施时验证。

### 171 SliderTrack 轨道配置与拖动写值

场景为横向范围滑块，范围 0–100，Selection 初值为 20、50、80。配置整条底轨、选区底色和相邻手柄之间的分段，允许拖动整个选区。还要检查独立 SliderTrack 如何在松手时才提交数值。第 172 项另议手柄事件与重写入口。

v6.3.5 的 SliderTrack 是 TemplatedControl。Slider 装入轨道后将 IgnoreThumbDrag 设为 true，自己负责写值。独立轨道仍能处理手柄事件。当前 [SliderTrack](../../../src/AtomUI.Desktop.Controls/Slider/SliderTrack.cs) 改为 Panel，保留 Padding 和 TrackBarBrush，移除独立拖动写值和 IsDraggableTrack、IgnoreThumbDrag、DeferThumbDrag、TracksBrush、TrackGrooveBrush 及相应注册字段。宿主的 IsDraggableTrack 和 TracksBrush 在旧版已存在。当前 [Slider 模板](../../../src/AtomUI.Desktop.Controls/Slider/Themes/SliderTheme.axaml) 提供 PART_Rail、PART_Tracks 和 PART_Marks，轨道生成分段和手柄。

**A · 保持当前分工。** 常规交互由 Slider 统一处理，SliderTrack 负责布局。整条底轨通过 SliderRailStyle 定制，TracksBrush 画整个选区的底层，TrackBarBrush 画其上的各分段。标准模板没有重复写值，但调用方需辨别名称相近的画刷。独立轨道需自行处理拖动事件、数值换算、提交与中断，已失去内置延迟写值能力。参考 [Ant Design Slider](https://ant.design/components/slider/) 的区间拖动与分层样式。结束通知不能代替延迟写值。

```xml
<StackPanel>
    <StackPanel.Styles>
        <Style Selector="atom|Slider.export">
            <atom:SliderRailStyle x:SetterTargetType="Border">
                <Setter Property="Background" Value="#C8D0DC" />
            </atom:SliderRailStyle>
        </Style>
    </StackPanel.Styles>
    <atom:Slider Classes="export" IsRangeMode="True" RangeValues="{Binding Selection}"
                 IsDraggableTrack="True" TracksBrush="#99CCFF" TrackBarBrush="#801677FF" />
</StackPanel>
```

**B · 统一配置，按使用方式确定唯一写值方。** SliderTrack 保持 Panel。Slider 和独立 SliderTrack 共用 RailBrush、SelectionBackground、SegmentBrush、IsRangeDragEnabled（默认 false）和 DragValueUpdateMode。模式为 Continuous（默认，实时更新）、OnRelease（移动时预览，正常松手提交一次）、Manual（只提供交互信号，不自动写值）。在模板中由 Slider 解释配置并写值，独立时由轨道复用同一套计算逻辑。独立轨道需补齐底轨、选区底层的呈现，不重复创建模板已有的部件。保留现有专用语义样式。优点是三层含义和写值时机清晰，代价是需要管理预览、取消及两种使用方式的生命周期。参考 [Telerik RadSlider](https://www.telerik.com/products/wpf/documentation/controls/radslider/declaration) 的延迟更新及下方原型。

```xml
<atom:Slider IsRangeMode="True" RangeValues="{Binding Selection}"
             IsRangeDragEnabled="True" DragValueUpdateMode="OnRelease"
             RailBrush="#C8D0DC" SelectionBackground="#99CCFF" SegmentBrush="#801677FF" />
```

独立轨道可以直接使用相同的配置。

```xml
<atom:SliderTrack Orientation="Horizontal" IsRangeMode="True"
                  RangeValues="{Binding Selection}" DragValueUpdateMode="OnRelease" />
```

**C · 轨道保持独立可模板化控件。** 恢复 SliderTrack 的 TemplatedControl 形态、独立画刷和写值路径。Slider 使用 IsDraggableTrack 和 IsDeferredDraggingEnabled。轨道单独提供 IsThumbDragUpdateEnabled 和 IsThumbDragUpdateDeferred，分别决定是否自动写值和是否延迟，宿主接管时关闭轨道的自动写值。适合把轨道嵌入其他控件并替换其完整模板的开发者。代价是两处配置和手势处理容易分歧，禁用自动写值时延迟开关无效。参考 Avalonia 12.2.1 的 Track.IgnoreThumbDrag、Track.DeferThumbDrag 及 Slider.OnApplyTemplate。配色沿用 A 的宿主与专用样式。

```xml
<atom:Slider Classes="export" IsRangeMode="True" RangeValues="{Binding Selection}"
             IsDraggableTrack="True" IsDeferredDraggingEnabled="True"
             TracksBrush="#99CCFF" TrackBarBrush="#801677FF" />
<atom:SliderTrack Orientation="Horizontal" IsRangeMode="True" RangeValues="{Binding Selection}"
                  IsThumbDragUpdateEnabled="True" IsThumbDragUpdateDeferred="True"
                  TrackGrooveBrush="#C8D0DC" TracksBrush="#99CCFF" TrackBarBrush="#801677FF" />
```

**已确认 B，已实施、已验证，已提交。** Avalonia 12.2.1 Headless 下核对与 v6.3.5 标签提交一致的 NuGet 包。独立水平轨道宽 400，手柄右移 32 DIP 时实时模式中间值由 50 变为 58.6，延迟模式松手才更新，忽略模式不更新。旧版内置 Slider 上即使设置轨道 DeferThumbDrag 也仍实时更新。当前独立轨道命中手柄且收到位移，数值仍是 50。当前 Slider 整段平移后约为 28.6、58.6、88.6。外部 AXAML 验证三个专用样式命中 1 个底轨、1 个选区底层、2 个分段。临时原型只验证独立中间手柄的三种写值时机，未验证新 API、完整预览、取消或重套模板。实施 B 时需核对独立轨道的旧模板使用场景，面板的布局和样式能力不能等同于完整的 Template 替换。

### 172 SliderThumb 拖动事件与派生扩展

同一场景为范围筛选器，拖动过程中预览结果，正常松手后只请求一次，丢失捕获时不请求。v6.3.5 的 SliderThumb 自行声明 DragStarted、DragDelta、DragCompleted、路由字段与 OnDrag… 虚方法。当前 [SliderThumb](../../../src/AtomUI.Desktop.Controls/Slider/SliderThumb.cs) 从 [通用 Thumb](../../../src/AtomUI.Controls/Primitives/Thumb.cs) 继承这些入口，外部派生类重写三个方法可编译。起点改为根视觉坐标，移动和完成报告相对起点的累计位移。旧 Slider 的 OnThumbDragStarted、OnThumbDragCompleted 两个可重写入口已移除，不能以事件仍可订阅为由忽略派生扩展场景。

三个方案均保留 Thumb 原始事件与虚方法，不重复声明同名路由字段。需要位移时仍可用 `slider.AddHandler(SliderThumb.DragDeltaEvent, handler)`。数值层由 Slider 或独立 SliderTrack 唯一发出，嵌入的轨道不重复报告。生命周期和数值维护由控件负责，派生类回调不承担启动和清理内部状态的义务。

**A · 按拖动对象分别提供入口。** 在宿主区分 ThumbDragStarted、ThumbDragPreviewChanged、ThumbDragCompleted 和 RangeDragStarted、RangeDragPreviewChanged、RangeDragCompleted，分别提供对应 On… 虚方法。空白轨道拖动归入接管的手柄。便于分开定制，统一处理需订阅两套事件。参考 Avalonia 12.2.1 Slider.OnThumbDragStarted、OnThumbDragCompleted 和旧版对应回调，区间事件为新增提案。

```csharp
slider.ThumbDragCompleted += Apply;
slider.RangeDragCompleted += Apply;
void Apply(object? sender, SliderDragCompletedEventArgs e)
{
    if (!e.IsCanceled && e.RangeValues is { } range)
    {
        ApplyFilter(range);
    }
}
```

**B · 按一次拖动的阶段提供统一入口。** 提供 DragStarted、DragPreviewChanged、DragCompleted 和对应的 protected virtual On… 方法。手柄用 HandleIndex 标识，整段拖动时为 null。事件提供单值 Value 或范围快照 RangeValues，结束时有 IsCanceled。业务可以只订阅结束事件。代价是需要统一手势边界、候选值和取消语义。参考 [Flutter RangeSlider](https://api.flutter.dev/flutter/material/RangeSlider/onChangeEnd.html) 的完成通知及 [WPF 拖动完成参数](https://learn.microsoft.com/dotnet/api/system.windows.controls.primitives.dragcompletedeventargs) 的取消标记。

```csharp
slider.DragCompleted += (_, e) =>
{
    if (!e.IsCanceled && e.RangeValues is { } range)
    {
        ApplyFilter(range);
    }
};
```

**C · 一个 DragChanged 事件和 OnDragChanged 虚方法。** 以 SliderDragPhase 的 Started、Updated、Completed、Canceled 区分阶段，沿用 B 的目标标识和数值信息。适合集中记录全过程，单独关心松手的调用方也要接收并筛选每次更新。参考 [.NET MAUI PanUpdated](https://learn.microsoft.com/en-us/dotnet/maui/fundamentals/gestures/pan?view=net-maui-10.0)。

```csharp
slider.DragChanged += (_, e) =>
{
    if (e.Phase == SliderDragPhase.Completed && e.RangeValues is { } range)
    {
        ApplyFilter(range);
    }
};
```

**已确认 B，已实施、已验证，已提交。** 第 171 项三种模式共用同一候选值计算。开始报告初始值，吸附、边界和禁用限制处理后候选值变化才报告预览。正常结束时 Continuous 已实时更新，OnRelease 先提交再通知，Manual 只提供候选值。取消不追加提交，丢弃未提交预览，不自动回滚 Continuous 已发布的值。程序赋值和键盘调值不伪造拖动事件。

**证据。** 在 Avalonia 12.2.1 Headless 下对比 v6.3.5 对应制品和当前版本，横向三个手柄初值 20、50、80。中间手柄右移两次各 16 DIP，当前 DragDelta 依次为 16、32，早于宿主对应的 RangeValues 更新。正常松手与丢失捕获均报告完成位移 32。两版的整段拖动和空白轨道起拖均改变值而不产生 Thumb 拖动事件。临时原型在三条路径分别验证正常松手和主动释放捕获，六例均只记录一次结束且可区分取消。原型验证的是现有实时路径的事件边界，未实施新 API 或第 171 项的全部模式。

### 173 Slider 手柄禁用与范围集合

场景为三个手柄 20、50、80，禁用中间手柄。Slider 的 RangeValues 与 DisabledHandles 仍分别是数值和布尔只读列表。v6.3.5 对已排序且在界内的数组可能直接保留引用。当前 [Slider](../../../src/AtomUI.Desktop.Controls/Slider/Slider.cs) 与 [AbstractSlider](../../../src/AtomUI.Controls/Slider/AbstractSlider.cs) 在赋值时保存快照，RangeValues 默认双向绑定，禁用状态按排序后的零基索引应用。[独立轨道](../../../src/AtomUI.Desktop.Controls/Slider/SliderTrack.cs) 的行为未完全统一。

**A · 保留布尔列表。** 适合每个手柄分别绑定一个开关，可直接按索引读写源配置。要找出少量禁用项需数清多个布尔值，增删位置时需同步维护列表。参考 [Ant Design Slider](https://ant.design/components/slider/) 和现有 Gallery 的布尔配置。

```csharp
slider.IsRangeMode = true;
slider.RangeValues = [20, 50, 80];
slider.DisabledHandles = [false, true, false];
```

**B · 用 DisabledHandleIndices 明确表示禁用位置。** 保留数值型 RangeValues，新增 `IReadOnlyList<int>? DisabledHandleIndices` 取代布尔列表。索引从 0 开始，与第 172 项 HandleIndex 一致。按升序值排列的逻辑位置计算，不随屏幕方向翻转。null 或空集合不禁用任何手柄。重复位置只计算一次，超出当前手柄数量的配置暂不生效，也不阻止整段拖动。优势是稀疏禁用简洁，代价是插入更小的值后禁用仍跟随位置。参考 [noUiSlider](https://refreshless.com/nouislider/more/) 按零基索引禁用手柄的方式，集合形态为 AtomUI 提案。

```csharp
slider.IsRangeMode = true;
slider.RangeValues = [20, 50, 80];
slider.DisabledHandleIndices = [1];
```

**C · 将值和可用性放进同一条手柄数据。** 通过 Handles 一次提供 SliderHandleValue 的只读快照。数值和状态一起裁剪、稳定排序，重复值保持输入次序。适合跟随特定业务节点的限制，代价是引入数据模型和数值投影。若采用此方案，需要明确与既有 RangeValues 双向绑定的衔接，不能让两份集合竞相写值。参考 [Telerik RadSlider 的多手柄集合](https://www.telerik.com/products/wpf/documentation/controls/radslider/features/multiple-thumbs)，这里使用数据对象而非视觉控件。

```csharp
slider.IsRangeMode = true;
slider.Handles = [new(20), new(50, IsEnabled: false), new(80)];
```

**已确认 B，已实施、已验证，已提交。** 统一 Slider 和独立 SliderTrack 的赋值快照，明确通过整体替换更新，避免由原集合的原地修改悄悄改变属性。RangeValues 保留排序、边界裁剪、重复值及非有限值保护。有效内容相同不重复通知或中断拖动。实际禁用条件使当前拖动失效时按第 172 项报告一次取消。范围内存在禁用手柄时，不允许整段平移。

**实测。** 使用 v6.3.5 对应制品和当前 Avalonia 12.2.1 Headless 环境。原地修改数组和 ObservableCollection 后，当前 Slider 的快照未变，独立轨道读值已变而手柄仍禁用。当前 Slider 拖动中赋予相同内容的新 RangeValues 不中断，重新赋予相同禁用列表却使手柄与整段拖动均在移动 16 DIP 时失去捕获。原型比较有效内容后两种拖动均继续到 32 DIP。对乱序 80、20、50 禁用第一项，B 的索引 0 禁用 20，C 随原记录禁用 80。B、C 只验证了临时映射与去重，产品尚未实施。

### 174 Slider 动效与交互反馈

场景为父容器指定了按压效果，滑块需要保留轨道和手柄状态过渡，但不播放额外水波。正常悬停、焦点、禁用提示及数值更新应始终成立。v6.3.5 公开 Slider.IsInteractionEffectEnabled 及注册字段，内置 Slider、轨道和手柄未读取。当前移除该属性并保留 IsMotionEnabled。[Slider 主题](../../../src/AtomUI.Desktop.Controls/Slider/Themes/SliderTheme.axaml) 把轨道及刻度画刷过渡从轨道移到宿主，并在启用动效时为手柄开启过渡。[手柄主题](../../../src/AtomUI.Desktop.Controls/Slider/Themes/SliderThumbTheme.axaml) 分别定义状态与过渡。

**A · 保持现状，只控制状态过渡。** Slider 不主动播放额外按压效果。配置最少，适合仅需要拖动过程和状态提示的界面。应用或设计语言提供的 InteractionEffect 也无法通过 Slider 的内置激活路径播放。参考 [Ant Design Slider](https://ant.design/components/slider/) 对手柄状态和轨道过渡的分工。

```xml
<atom:Slider Value="40" IsMotionEnabled="True" />
```

**B · 恢复开关并接通已有反馈机制。** Slider 实现 [IInteractionEffectAwareControl](../../../src/AtomUI.Controls.Shared/WaveSpirit/IInteractionEffectAware.cs)，恢复 IsInteractionEffectEnabled 与注册字段，默认跟随 EnableInteractionEffect。IsMotionEnabled 为总开关，关闭后状态立即生效且停止额外动效。只关闭 IsInteractionEffectEnabled 时保留状态过渡。实际效果由应用或设计语言提供，未指定时不额外播放默认波纹。符合 [AtomUI 多设计语言契约](../../engineering/development/multi-language-control-contracts.md)，能直接绑定布尔开关。代价是多一个属性并要处理反馈生命周期。

```xml
<atom:Slider Value="40" IsMotionEnabled="True"
             IsInteractionEffectEnabled="False" />
```

**C · 通过统一的附加属性选择效果。** 接入相同的反馈执行路径，不恢复 Slider 的布尔属性。使用 [InteractionEffect.None](../../../src/AtomUI.Core/Animations/InteractionEffects/InteractionEffect.cs) 屏蔽继承效果，清除本地配置后重新继承。能直接选择或禁用一种效果，适合以主题统一配置的界面。代价是布尔绑定需另做映射，局部禁用与局部效果选择共用一个属性。参考 [Flutter Slider 的独立装饰层](https://api.flutter.dev/flutter/material/SliderThemeData/overlayShape.html)。

```xml
<atom:Slider Value="40" IsMotionEnabled="True"
             atom:InteractionEffect.Effect="{x:Static atom:InteractionEffect.None}" />
```

**已确认 B 的行为及 B3 的命名。** 保留当前默认视觉，不给 Slider 强制增加水波纹。沿用第 172 项一次拖动的边界。手柄、整段和轨道起拖由宿主统一发起一次反馈，移动不反复触发。松手结束，中断、卸载或关闭开关时清理。反馈不得控制拖动、提交、手柄焦点提示或值提示框的可用性。关闭开关不丢失自定义效果和绑定。

**实测。** 使用匹配 v6.3.5 的 NuGet 包与当前程序集，在 Avalonia 12.2.1 Headless、Ant Design 主题下对比相同的悬停和拖动。两版手柄主体尺寸均从 10 变为 12，关闭动效时外圈立即从 0 变到 6，启用时经动画到 6。旧版额外反馈开关无论开关均未触发自定义效果。当前版在过渡中关闭动效，外圈立即到终值。拖动中切换动效仍能继续更新数值。相同效果用于 Button 时开启两项可观察到一次按压和一次激活，关闭任一开关或显式指定 None 则均为零。C 的附加属性可从外部 AXAML 解析。B、C 的 Slider 反馈机制尚未实现。

#### 174 反馈开关命名

以下均为 B 的命名候选。场景为保留状态过渡，仅关闭额外的水波、按压缩放等临时视觉效果。三者均保留布尔属性和 Is 前缀。

| 候选 | AXAML 示例 | 使用体验与依据 |
| --- | --- | --- |
| B1 | `<atom:Slider IsMotionEnabled="True" IsFeedbackEnabled="False" />` | 最短，但 Avalonia 12.2.1 的 PlatformFeedback 管理声音与触觉，[Flutter 的 enableFeedback](https://api.flutter.dev/flutter/material/InkResponse/enableFeedback.html) 也具有该含义，容易误以为同时关闭平台反馈。 |
| B2 | `<atom:Slider IsMotionEnabled="True" IsPressEffectEnabled="False" />` | 按压场景直观，但[共享效果](../../../src/AtomUI.Core/Animations/InteractionEffects/InteractionEffect.cs)还可直接响应激活。Button 实测 Enter 触发一次激活且无按压阶段，Space 则按压和激活各一次。 |
| B3 | `<atom:Slider IsMotionEnabled="True" IsVisualFeedbackEnabled="False" />` | 推荐。覆盖不同输入方式引发的视觉反馈，排除声音与触觉。需在属性注释中明确仅影响额外效果，焦点、悬停等基本状态提示不受影响。 |

**已确认 B3，已实施、已验证，已提交。** 所有共享此属性的控件、接口成员、注册字段 IsVisualFeedbackEnabledProperty、属性名常量和 AXAML 引用同步更名。不增加 Slider 专属别名。效果类型 InteractionEffect 和主题 Token EnableInteractionEffect 保持原名。

### 175 OtpLineEdit 文本属性与初始化顺序

场景为初始化八位验证码，Text 和 Length 可以来自 AXAML、C# 或双向绑定。v6.3.5 的 Text 为默认双向的 StyledProperty，Length 变化后重新强制求值。当前 [AbstractOtpInput](../../../src/AtomUI.Controls/Input/AbstractOtpInput.cs) 改为启用数据校验的可写 DirectProperty，OtpLineEdit 直接继承。默认 Length 为 6，最小 1。写入 Text 时立即按当时长度限制，改变长度仅对已经保留的文本再次过滤。第 176 项另议 Formatter 的输入范围。

**A · 保留即写即截的直接属性。** 先配置 Length 再设置 Text，当前即可使用，任何时刻的文本都满足当时长度。代价是依赖到达顺序，八位值先到可能丢失末尾两位并提前触发 Completed。实测对调两个绑定的声明顺序可改变结果，不能仅靠文档约定解决动态赋值。

```xml
<atom:OtpLineEdit Length="8" Text="12345678" />
```

**B · 保留直接属性，初始化结束时统一提交。** 单次初始化期间保留输入，使用最终长度校验并提交，禁止中间完成通知和截短回写。普通实例与绑定不再依赖书写顺序，代价是需要管理待提交输入及清除时机，仍不能使用带条件的文本样式 Setter。参考 [Avalonia 初始化生命周期](https://docs.avaloniaui.net/docs/events/lifecycle-events)。

```xml
<atom:OtpLineEdit Text="12345678" Length="8" />
```

**C · 使用可校验的 StyledProperty，保留 B 的初始化规则。** Text 仍是唯一公开文本值，默认 TwoWay，enableDataValidation 为 true。支持实例、绑定和条件样式。减少长度时永久裁剪已提交的文本，之后增大长度不能自动恢复旧字符。代价是必须协调样式优先级、内部编辑、绑定与校验，不能直接复用旧版 CoerceValue 逻辑。参考 [Avalonia 属性定义与校验](https://docs.avaloniaui.net/docs/custom-controls/defining-properties) 和 Avalonia 12.2.1 TextBox.Text 的注册方式。

```xml
<Style Selector="atom|OtpLineEdit.prefill">
    <Setter Property="Text" Value="12345678" />
</Style>
<atom:OtpLineEdit Classes="prefill" Length="8" />
```

**已确认 C，已实施、已验证，已提交。** 初始化只对最终有效值判定一次 Completed。保留 Completed 先于同次 TextChanged 的约定。Clear 应丢弃待提交值。完成初始化后的独立赋值按当前生效长度处理，不假定异步到达的两次赋值属于同一批。

**实测。** 外部 AXAML、C# 及 Avalonia 12.2.1 Headless 下，先给八位文本再设长度，v6.3.5 最终保留八位却在六位时误报完成，当前版留下六位并把绑定源改为六位。反向赋值两版均得到八位。无绑定实例长度从 8 改为 4 再回 8，旧版恢复了原八位，当前版仅保留四位。当前直接属性用于带类选择器的 Setter 时抛出 InvalidOperationException。以真实控件配合临时输入属性验证 B、C 的初始化提交，两种顺序和独立双向绑定均保留八位且只报一次正确完成，缩短再增长保留四位，清空后仍可绑定回填。C 原型的条件样式可加载。原型未替换产品 TextProperty，原生校验、样式反复切换和完整事件顺序仍需正式验收。

### 176 OtpLineEdit 输入片段与完整值的格式化

用例为从 123456 的第二格粘贴 9-8，去掉短横线后应得到 198456。另以只删除整段开头的零为测试规则，逐位输入 102 和一次性赋值应得到相同结果。该规则仅为区分调用语义，控件默认必须保留前导零。旧版先按原始片段长度覆盖，再格式化整段。当前 [AbstractOtpInput.InsertText](../../../src/AtomUI.Controls/Input/AbstractOtpInput.cs) 先归一化输入，再按有效文本元素数覆盖；直接赋值时 Formatter 收到整段。

**A · 维持当前 Formatter。** 适合大小写、移除分隔符等与位置无关的操作，简单且不重复处理已有字符。缺点是逐位输入时无法识别完整值的开头，逐位输入和整体赋值可能得到不同结果。参考 [input-otp 的 pasteTransformer](https://github.com/guilhermerodz/input-otp) 对粘贴片段的预处理。

```csharp
otp.Formatter = input => input.Replace("-", "").TrimStart('0');
```

**B · 拆分 InputFormatter 和 TextFormatter。** 均为可选的 `Func<string, string>?`。输入片段先经过 InputFormatter 和 InputMode，按有效格数覆盖。无有效输入则不改原文。TextFormatter 接收合并后的整段候选值，返回值仍须满足输入模式与 Unicode 长度限制。两阶段各至多一次，只对最终结果通知。外部赋值按完整替换处理，删除只处理剩余整段，Clear 不调用格式化器。适合同时存在片段清洗和跨格规则的场景，代价是需要说明执行顺序且完整值规则应可重复应用。原型结合片段预处理和 [Ant Design Input.OTP](https://ant.design/components/input/) 的整段处理思路。

```csharp
otp.InputFormatter = input => input.Replace("-", "");
otp.TextFormatter = text => text.TrimStart('0');
```

**C · 通过 OtpInputContext 提供编辑上下文。** 单个 InputFormatter 获取 CurrentText、Input、StartIndex 等信息，只返回替换片段。外部整体替换从 0 开始。能针对位置处理输入，保留其他格，但一次回调无法改写输入范围以外的字符。参考 [Android InputFilter](https://developer.android.com/reference/android/text/InputFilter) 的源片段和目标位置模型。

```csharp
otp.InputFormatter = context =>
{
    var input = context.Input.Replace("-", "");
    return context.StartIndex == 0 ? input.TrimStart('0') : input;
};
```

**已确认 B，已实施、已验证，已提交。** Avalonia 12.2.1 Headless 验证中，旧版从第二格粘贴 9-8，回调收到 19-856，得到 19856。当前版收到 9-8，保留 198456。仅粘贴短横线时旧版丢失一格，当前版不变。仅执行 TrimStart('0') 时，当前版逐位输入 102 得到 12，整体赋值为 102。临时组合原型中，B、C 均可保留中间零；逐位输入 A、B 后要求整段 AB 替换为 XY 时，只有 B 能直接改写已接收的首格。两案公开 API 未实施。与第 175 项一起验证初始值、绑定回写、删除与清空、输入法提交和通知次数，避免 StyledProperty 再次执行同一轮格式化。

### 177 OtpLineEdit 单元格定制与索引扩展

场景为突出第二位，在 RTL 下仍跟随同一字符，掩码时只呈现掩码。旧版 OtpLineEditCellInfo 是公开的只读消费模型，CellItems 两版均为 internal。当前 [OtpLineEditCellInfo](../../../src/AtomUI.Desktop.Controls/OtpLineEdit/OtpLineEditCellInfo.cs) 也已内部化。AbstractOtpInput 移除了受保护的 GetVisualCellIndex 和可重写的 NormalizeLength，保留 ActiveIndex。外部程序集在 v6.3.5 可编译这三种用法，当前分别报 CS0122、CS0103 和 CS0115。

三案均建议恢复 `protected int GetVisualCellIndex(int logicalIndex)` 和 `protected virtual int NormalizeLength(int length)`。默认 Length 为 6，最终至少为 1。CellIndex 从文本起点按 Unicode 文本元素计数，VisualIndex 从屏幕左侧计数，均从 0 开始。切换方向不反转 Text。沿用分隔符上下文的 CellIndex 和从 1 开始的 SeparatorIndex。Typed 模板只提供实际显示的字符，不新增原始字符访问入口。

**A · 只扩展专用样式。** 为 [OtpLineEditCellStyle](../../../src/AtomUI.Desktop.Controls/OtpLineEdit/OtpLineEdit.SemanticParts.cs) 增加可选的 CellIndex 筛选条件。适合单格边框、颜色和透明度，调用简单。需支持生成的样式按逻辑索引匹配，不能用普通 :nth-child 代替。仍没有公开的字符模板上下文。

```xml
<Style Selector="atom|OtpLineEdit">
    <atom:OtpLineEditCellStyle CellIndex="1" x:SetterTargetType="ContentControl">
        <Setter Property="Opacity" Value="0.55" />
    </atom:OtpLineEditCellStyle>
</Style>
```

**B · 样式按位定制，CellTemplate 只替换字符内容。** 包含 A 的按位样式能力，新增可绑定的 `IDataTemplate? CellTemplate`，默认 null 沿用内置呈现。提供只读、可观察的 OtpLineEditCellContext，含 CellIndex、VisualIndex、DisplayText、PlaceholderText、IsActive、IsInputTarget。框架保留外框、定位、光标、输入法、掩码和分隔符。自定义样式仍使用专用 Style。适合保留标准编辑体验并调整内容。代价是需要随值、方向、长度和焦点变化同步上下文。参考 [input-otp 的槽位数据](https://github.com/guilhermerodz/input-otp) 与 [DateViewerCellContext](../../../src/AtomUI.Desktop.Controls/DateViewer/DateViewerCellContext.cs)。

```xml
<atom:OtpLineEdit Length="6">
    <atom:OtpLineEdit.CellTemplate>
        <DataTemplate x:DataType="atom:OtpLineEditCellContext">
            <TextBlock Text="{Binding DisplayText}" />
        </DataTemplate>
    </atom:OtpLineEdit.CellTemplate>
</atom:OtpLineEdit>
```

**C · 开放 FullCellTemplate。** 沿用只读上下文和按位样式，允许完全替换格内布局以及光标等视觉。宿主仍统一接收输入、维护文本和定位。适合完全自绘的输入表面，但自定义模板必须正确呈现焦点、空格和光标，控件需要保障重套模板后的命中和输入法锚点。参考 [PrimeNG InputOtp](https://primeng.dev/inputotp) 和 [DateViewer.FullCellTemplate](../../../src/AtomUI.Desktop.Controls/DateViewer/DateViewer.cs)。

```xml
<atom:OtpLineEdit Length="6">
    <atom:OtpLineEdit.FullCellTemplate>
        <DataTemplate x:DataType="atom:OtpLineEditCellContext">
            <StackPanel Orientation="Horizontal">
                <TextBlock Text="{Binding DisplayText}" />
                <TextBlock Text="│" IsVisible="{Binding IsActive}" />
            </StackPanel>
        </DataTemplate>
    </atom:OtpLineEdit.FullCellTemplate>
</atom:OtpLineEdit>
```

**已确认 B，已实施、已验证，已提交。** 当前正式模板上实测六位值，点击从左数第二格在 LTR 和 RTL 下分别对应逻辑索引 1 和 4。专用样式统一命中六格，嵌套 :nth-child(2) 没有选中第二格，每个格子位于各自的分组中。外部临时原型用只读上下文和专用 Style 的索引转换绑定命中第二格，RTL 后随字符移动；掩码时 CellTemplate 仅显示星号。使用属性元数据验证派生类可将长度限制在 1 至 8。未实施正式 API，原型未验证生成样式的 CellIndex 参数、完整编辑链和输入法。

### 178 NumericUpDown 附件模板和前后缀的样式选择器

场景为金额框内显示 € 和 EUR，仅将 EUR 的透明度调到 0.55，清除按钮保持原样。四个内容属性 LeftAddOn、RightAddOn、InnerLeftContent、InnerRightContent 继续接收 object?。对应的四个模板在 v6.3.5 的注册类型已经是 IDataTemplate?，当前 [NumericUpDown](../../../src/AtomUI.Desktop.Controls/NumericUpDown/NumericUpDown.cs) 的 CLR 属性从 object? 修正为 IDataTemplate?。三案均保留强类型和属性名。按数据选模板使用 [Avalonia IDataTemplate](https://docs.avaloniaui.net/docs/migration/wpf/data-templates) 的 Match 和 Build 或作用域内的数据模板，不为四个位置另加选择器属性。

[新版模板](../../../src/AtomUI.Desktop.Controls/NumericUpDown/Themes/NumericUpDownTheme.axaml) 将前缀直接放在数字框模板内。NumericUpDownPrefixStyle 的选择路径从 `/template/ .semantic-scope-spinner >> .semantic-prefix` 改为 `/template/ .semantic-prefix`，实际目标仍是 ContentPresenter。后缀容器为 StackPanel，包含清除按钮和单位内容。下面的片段均放在 `<Style Selector="atom|NumericUpDown">` 内。

**A · 维持现有样式。** 无需新增入口，可通过嵌套选择器命中后缀内容。调用方必须了解呈现器恰好是容器的直接子节点，模板结构变化可能导致失效。

```xml
<atom:NumericUpDownSuffixStyle x:SetterTargetType="StackPanel">
    <Style Selector="^ > :is(ContentPresenter)" x:SetterTargetType="ContentPresenter">
        <Setter Property="Opacity" Value="0.55" />
    </Style>
</atom:NumericUpDownSuffixStyle>
```

**B · 保留 Suffix 区域，新增 SuffixContent。** NumericUpDownSuffixContentStyle 专门定制用户后缀呈现器。NumericUpDownSuffixStyle 继续管理整组间距，NumericUpDownClearStyle 负责清除按钮。与 [LineEdit](../../../src/AtomUI.Desktop.Controls/Input/LineEdit.SemanticParts.cs)、SearchEdit 和 Select 的后缀容器含义一致。不需要知道内部层级，但前后内容样式的名字不完全对称。

```xml
<atom:NumericUpDownSuffixContentStyle x:SetterTargetType="ContentPresenter">
    <Setter Property="Opacity" Value="0.55" />
</atom:NumericUpDownSuffixContentStyle>
```

**C · 前后缀样式都指向内容，容器另命名。** NumericUpDownSuffixStyle 改为定制后缀呈现器，新增 NumericUpDownSuffixGroupStyle 承接原 StackPanel 的间距等配置。前后缀的类型与名称对称，但与同族控件的 Suffix 含义不同。[Flutter InputDecoration](https://api.flutter.dev/flutter/material/InputDecoration/suffix.html) 也区分后缀内容与尾部图标。

```xml
<atom:NumericUpDownSuffixStyle x:SetterTargetType="ContentPresenter">
    <Setter Property="Opacity" Value="0.55" />
</atom:NumericUpDownSuffixStyle>
```

**初评依据。** v6.3.5 和当前程序集的外部 AXAML、Headless 对照中，四个模板在 Input 与 Spinner 模式、切换内容与 RTL 后都能呈现。以字符串误赋模板时，旧版运行时报 ArgumentException，当前版 C# 编译报 CS0029。当前前缀专用样式命中，A 的嵌套选择器使后缀内容透明度为 0.55，后缀组和清除按钮均为 1，清空内容与模板后其期望宽度为 0。IDataTemplate 根据两种输入类型分别构建内容。

#### 178 复核 B 与 C

**已确认 C，已实施、已验证，已提交。** 首次倾向 B 的依据是 11 个输入类控件都把 suffix 声明为 StackPanel。对照实际使用后，决定性差异是同一条样式在用户没有提供后缀时是否仍会改变清除按钮。前缀和后缀应分别指向调用方提供的内容，管理整组的间距、透明度和布局时明确使用 SuffixGroup。两案的专用样式数量相同，均保留独立的 ClearStyle。

在临时 NumericUpDown 派生控件上用项目生成器生成 B、C 两套专用样式，以外部 AXAML 和 Avalonia 12.2.1 Headless 验证。正确使用时两案均可令单位透明度为 0.55、清除按钮为 1、组间距为 11。对同样的 SuffixStyle 设置 Opacity=0.55，B 命中父容器，单位和清除按钮的合成透明度都为 0.55，移除单位后清除按钮仍受影响。C 只命中单位，清除按钮保持 1。切换 RTL 后作用范围不变。当前正式控件也复现了 B 的容器行为，Input 和 Spinner 模式一致。x:SetterTargetType 是 Setter 的编译期类型上下文，不会过滤实际目标。

保留 prefix 与 clear 的职责。suffix 标记移至用户后缀呈现器，原容器使用 suffixGroup，Spacing 示例改用 NumericUpDownSuffixGroupStyle。后续跨控件核查以 Prefix、Suffix 表达用户内容，Group 表达组合区域。按实际职责核对其他输入控件，不机械增加部件或将未评审的变更计为已确认。原型仅验证作用范围，正式主题和生成声明尚未修改。

### 179 NumericUpDown 字符串模式与属性归属

同一任务为金额输入框保留原文 002.3450，Digits=2，按 Enter 后业务数值及 Form 读取 2.35。v6.3.5 的 [AbstractNumericUpDown](../../../src/AtomUI.Controls/Input/AbstractNumericUpDown.cs) 已声明 IsStringMode、StringValue、Status，桌面 NumericUpDown 用 new 和 AddOwner 重复公开。当前桌面控件直接继承，三个注册字段仍可经 NumericUpDown 访问。Value 与 Text 继续继承 Avalonia 控件的定义。IsCustomFontSize 的 CLR 属性原已公开，当前 [桌面注册字段](../../../src/AtomUI.Desktop.Controls/NumericUpDown/NumericUpDown.cs) 也公开并复用 AbstractTextInput 的属性。三案均建议保留此项修正。Status 和 IsStringMode 为配置输入，默认单向。

**A · 保持当前基类声明及默认绑定。** 应用显式要求 StringValue 双向绑定，省略 Mode 时只从 ViewModel 读取。能明确限制写回，但容易出现控件已更新、绑定源仍是旧值。当前 Gallery 也显式指定 TwoWay。

```xml
<atom:NumericUpDown IsStringMode="True" Digits="2"
                    StringValue="{Binding AmountText, Mode=TwoWay}"
                    Status="{Binding AmountStatus}" />
```

**B · 基类统一声明并补齐编辑值契约。** 只在 AbstractNumericUpDown 注册 StringValue 时设定默认 TwoWay 和 enableDataValidation=true，桌面类直接继承。与 [Avalonia 可编辑属性的默认绑定](https://docs.avaloniaui.net/docs/data-binding/data-binding-syntax) 一致。只需输入原文即可保留前后零和未完成文本，不要求 ViewModel 同时绑定两份值。所有派生类共享默认行为，单向使用需显式指定 OneWay。仅枚举本类型声明的工具需要读取基类。

```xml
<atom:NumericUpDown IsStringMode="True" Digits="2"
                    StringValue="{Binding AmountText}"
                    Status="{Binding AmountStatus}" />
```

**C · 桌面类显式声明三项属性并定制元数据。** 桌面用 new 和 AddOwner 复用基类注册，StringValue 仅在桌面类默认双向并启用校验。应用调用与 B 相同。仅扫描本类型声明的工具仍能找到三项属性，其他派生类可维持单向。代价是重复包装及不同派生类型的默认绑定行为不同。参见 [Avalonia 属性复用与元数据](https://docs.avaloniaui.net/docs/custom-controls/defining-properties)。

```csharp
public new static readonly StyledProperty<string?> StringValueProperty =
    AbstractNumericUpDown.StringValueProperty.AddOwner<NumericUpDown>(
        new StyledPropertyMetadata<string?>(
            defaultBindingMode: BindingMode.TwoWay, enableDataValidation: true));
```

**B 的行为目标。** StringValue 表达原始输入，Value 表达可计算数值，Form 继续使用 decimal?。关闭字符串模式再开启时，若值未重新编辑则保留原始输入。关闭期间外部明确写入的新原文应在开启时生效；若之后又更新了数值或重置，则使用最近的有效操作。切换模式本身不能用旧数值覆盖新原文或向绑定源发送临时值。

**实测。** 在 v6.3.5 与当前版的外部程序集和 Avalonia 12.2.1 Headless 中，三个桌面注册字段与基类字段均为同一对象，旧版三项 CLR 声明在桌面，当前声明在基类。两版 StringValue 均默认 OneWay。当前版输入 002.3450 并提交，控件保留原文，Value 和表单为 2.35，未显式双向时绑定源仍为初始值 001.2350。临时继承和桌面重新声明两种元数据原型都能正确双向回填、清空、接收和清除外部校验错误。只改元数据时，关闭模式期间写入的 005.600 会在开启时被旧数值 3.4000 覆盖并写回源。因此 B、C 都必须补齐切换规则。正式实现及切换修正尚未验证。

#### 179 B+ 统一编辑与回填

**已确认 B+，已实施、已验证，已提交。** 保留 B 的用法、属性类型和默认绑定策略，不增加公开模式、同步开关或额外的值属性。普通数值绑定 Value，需要保留输入原文时启用 IsStringMode 并绑定 StringValue。应用通常只需绑定一个业务值。

```xml
<atom:NumericUpDown IsStringMode="True" Digits="2" StringValue="{Binding AmountText}" />
```

- AbstractNumericUpDown 统一处理编辑、外部赋值、步进、提交、表单回填和清除。复用现有转换器、范围与精度规则，区分操作来源和内部显示刷新。桌面控件负责模板与交互接入，不重复声明属性或维护第二份状态。
- Value 是可计算数值及 Form 的 decimal? 值。StringValue 保存原始写法，不能从舍入后的数值反推。Text 继续支持 Avalonia 原生编辑和绑定，内部显示刷新不得当成新的输入。Status 仍是独立的外部状态，保留表单和外部校验错误。
- 初始化按最终模式处理。字符串模式下同时给定两个值时优先采用已提供的 StringValue，未提供时从 Value 初始化。区分绑定尚未给值与显式清空。只切换显示模式时，不重新提交已同步的原文，不改变数值或重复通知 Form。
- 复用现有 EditSource 防止同步回调重入，另记录原文与数值的关系，区分两者已同步、原文待应用和数值已更新。这个标记不存第三份文本。字符串模式关闭期间收到新原文，在开启时只解析一次。后续数值编辑、步进或明确的表单回填优先，清空和重置应撤销待应用原文。表单即使回填相同数值也要处理，不能仅依赖 ValueChanged。
- 用户键入未完成的数字保留原文和上次有效数值；显式替换为无法解析的 StringValue 按现有规则将 Value 置空。双向回写只发布对应操作最终确定的值，不覆盖原有绑定。不改变 Enter 或失焦提交精度的职责。

**临时验证。** 基于共享基类编辑逻辑与精简模板的 Avalonia 12.2.1 Headless 原型中，输入 002.3450、Digits=2、Enter 后，Value 和表单为 2.35，关闭和重开字符串模式保留原文及绑定源，表单变更次数未增加。关闭期间写入 005.600，重新开启后 Value 为 5.6。若此后由表单先回填当前已有的 7.25，再开启时仍为 7.25，未复活待处理原文。显式空值、重置、原生校验错误的添加与清除均已检查。两种双向绑定声明顺序都保留 001.2350，数值端各回写一次 1.2350。原型未覆盖正式主题、全部转换器、跨文化输入和重入组合，未修改产品代码。

### 180 NumericUpDown 默认清除图标

原清单把清除图标与轮廓样式合在一项。[NumericUpDownToken](../../../src/AtomUI.Desktop.Controls/NumericUpDown/NumericUpDownToken.cs) 新增的两个轮廓开关由 [InputControlFrame](../../../src/AtomUI.Desktop.Controls/Primitives/InputControlFrame.cs) 消费，与清除图标可独立决定。轮廓样式单列为 180-T，后续编号不变。

**场景与现状。** 页面希望所有数值框默认用方叉 CloseSquareFilled，某个金额框临时绑定自定义图标，绑定回到 null 时应恢复页面默认。三案都保留 [ClearIcon](../../../src/AtomUI.Desktop.Controls/NumericUpDown/NumericUpDown.cs) 的 PathIcon? 类型、单实例直接赋值、数据绑定及 IsAllowClear。图标配置与按钮可见性分开。输入可编辑、允许清除且文本非空时显示按钮。示例的 icons 指向 https://atomui.net/icons/antdesign。

v6.3.5 在 OnInitialized 通过 SetCurrentValue 给空的 ClearIcon 写入 CloseCircleFilled。当前 [默认主题](../../../src/AtomUI.Desktop.Controls/NumericUpDown/Themes/NumericUpDownTheme.axaml) 通过 TargetNullValue 提供圆叉，未设置时宿主属性读为 null。用外部 AXAML、两个控件及 Avalonia 12.2.1 Headless 实测两版。无样式时，未赋值和初始显式 null 均显示独立的圆叉。先给方叉再设 null 或清除本地值，旧版按钮仍可见且宽 14，图标消失，切换 Spinner 模式后重新出现。当前版两次都恢复圆叉。只读、关闭清除或清空值后按钮隐藏。

三案中金额框均可使用下列绑定。只给单个控件固定图标也可直接写 ClearIcon="{icons:AntDesignIconProvider CloseSquareFilled}"。使用页面样式时，A、B 的 Style 放在 UserControl.Styles，C 的模板放在 UserControl.Resources。

```xml
<atom:NumericUpDown Value="19.95" IsAllowClear="True" ClearIcon="{Binding AmountClearIcon}" />
```

**A · 保留单一 ClearIcon。** 与 [LineEdit](../../../src/AtomUI.Desktop.Controls/Input/Themes/LineEditTheme.axaml) 一样由模板兜底。页面对 ClearIcon 设置样式，每个实例用 Avalonia Template 独立构建图标。优点是公开入口少，适合统一样式或单独配置。按 [Avalonia 属性优先级](https://docs.avaloniaui.net/docs/properties/value-precedence)，本地绑定发出的 null 会压住同一属性的样式，内部 [TargetNullValue](https://docs.avaloniaui.net/docs/data-binding/data-binding-syntax) 此时显示内置圆叉。要恢复方叉需移除本地来源，或由应用在绑定中提供自己的回退值。

```xml
<Style Selector="atom|NumericUpDown">
    <Setter Property="ClearIcon">
        <Template><icons:CloseSquareFilled /></Template>
    </Setter>
</Style>
```

**B · 保留 ClearIcon，新增可设置样式的 IIconTemplate? ClearIconTemplate。** 采用 [Form 删除按钮](../../../src/AtomUI.Desktop.Controls/Form/ItemDeleteButton.cs) 使用的 [IIconTemplate](../../../src/AtomUI.Controls/Icon/IconFuncTemplate.cs) 创建独立实例。非空 ClearIcon 优先，其次为 ClearIconTemplate.Build()，未提供模板或构建返回 null 时使用内置圆叉。ClearIcon 为 null 时仍保留原绑定。支持 AXAML IconTemplate、C# IconFuncTemplate 和自定义实现。样式可用类型、类名和状态选择器。代价是新增一个属性，必须明确两个入口的优先级。共享默认值设在模板属性，若把页面样式和绑定同时写到 ClearIcon 上仍遵循 A 的优先级。

```xml
<Style Selector="atom|NumericUpDown">
    <Setter Property="ClearIconTemplate">
        <atom:IconTemplate><icons:CloseSquareFilled /></atom:IconTemplate>
    </Setter>
</Style>
```

**C · 为默认主题约定动态资源键。** 主题内部用 [DynamicResource](https://docs.avaloniaui.net/docs/app-development/resources) 查找 IIconTemplate。实例图标优先，资源不可用或模板返回 null 时恢复内置圆叉。适合按页面或应用换肤，替换资源可同步更新多个未覆盖的控件。公开属性不增加，代价是资源键成为新的公开约定，键名输错容易静默回退，按控件类别定制也不如 Style 选择器直接。

```xml
<atom:IconTemplate x:Key="AtomUI.NumericUpDown.ClearIconTemplate">
    <icons:CloseSquareFilled />
</atom:IconTemplate>
```

**验证与推荐。** 本地 /Users/chinboy/Projects/ReferenceProjects/Avalonia 使用项目依赖对应的 12.2.1 标签 f82550b9c，核对 BindingExpression、Setter、PropertySetterTemplateInstance 和 DynamicResourceExpression。A 使用正式主题，B、C 在临时 NumericUpDown 派生类及简化模板中用同一套图标选择逻辑验证，C 以 DynamicResource 给原型内部使用的模板属性赋值。每案两个框获得不同图标实例。绑定由 null 变为 CloseOutlined 再回到 null，A 显示圆叉、线叉、圆叉，B 和 C 显示方叉、线叉、方叉。A 清除本地值后恢复样式方叉。B 在已有实例覆盖时更换模板，构建次数为 0，释放覆盖后按最新模板构建一次，空模板回退圆叉。C 更换资源时保留实例覆盖，其他框立即更新，移除资源后恢复圆叉。临时工程已清理，B、C 尚未接入正式主题，未验证正式模板重建、图标释放和焦点回归。

**初评建议 B。** 页面默认和实例覆盖能分别独立配置，常见单例用法不变，绑定返回 null 可以自然恢复页面默认。若只需简单静态样式，A 已够用。若主题包必须通过局部资源字典统一替换图标，C 的作用域更合适。本项不改其他输入控件，不影响 178 的 ClearStyle 和 179 的清空逻辑。

#### 180 组合方案

**已确认 B+，已实施、已验证，已提交。由默认 ControlTheme 给 ClearIconTemplate 提供动态资源。** 保留 B 的两个属性、C 的页面与应用资源覆盖能力。资源提供 ClearIconTemplate 的主题值，控件只消费 ClearIcon 和 ClearIconTemplate，不另设资源属性、事件监听或手工查找逻辑。[MenuTheme](../../../src/AtomUI.Desktop.Controls/Menu/Themes/MenuTheme.axaml) 已用同样的 Setter 为 ItemContainerTheme 提供动态资源。

```xml
<!-- NumericUpDown 默认 ControlTheme 内 -->
<Setter Property="ClearIconTemplate"
        Value="{DynamicResource AtomUI.NumericUpDown.ClearIconTemplate}" />
```

```xml
<UserControl.Resources>
    <atom:IconTemplate x:Key="AtomUI.NumericUpDown.ClearIconTemplate">
        <icons:CloseSquareFilled />
    </atom:IconTemplate>
</UserControl.Resources>
<atom:NumericUpDown Value="19.95" IsAllowClear="True"
                    ClearIcon="{Binding AmountClearIcon}" />
```

- 非空 ClearIcon 直接使用。为 null 时从当前有效的 ClearIconTemplate 构建独立的图标。模板缺失或 Build 返回 null 时显示内置圆叉。IsAllowClear、只读和文本状态控制可见性，不用空图标隐藏按钮。图标生效期间不构建被覆盖的模板，解除覆盖时按最新有效模板创建。
- [Avalonia 属性优先级](https://docs.avaloniaui.net/docs/properties/value-precedence) 负责解析模板属性。局部赋值或样式可以替换主题 Setter。仅在该 Setter 生效时，才由 [DynamicResource](https://docs.avaloniaui.net/docs/app-development/resources) 选择当前作用域的模板。ClearIcon 绑定返回 null 继续使用有效模板，ClearIconTemplate 本身的本地 null 则覆盖主题 Setter 并显示内置圆叉。移除本地模板值使用 ClearValue(NumericUpDown.ClearIconTemplateProperty)，保留原来的 ClearIcon 绑定。普通实例只配置 ClearIcon。
- 与只使用 B 相比，B+ 让页面只声明资源就能换肤，代价是框架要维护稳定资源键。应用也可自行通过 `<Setter Property="ClearIconTemplate" Value="{DynamicResource BrandClearIcon}" />` 接入自己的资源，无需约定公共键，但每个应用需提供连接样式。第三种做法用 `x:Key="{x:Static atom:NumericUpDown.ClearIconTemplateProperty}"` 和对应的 DynamicResource，键名可编译检查，但把注册字段身份也变为资源契约。[注册生成器](../../../src/AtomUI.Generator/Registration/RegistrationModelBuilder.cs) 的 CollectDictionaryKeys 对顶层 x:Static 资源键无法生成完整静态索引，此限制只涉及进入该流程的资源字典。建议沿用 C 的字符串键，提供可直接复制的文档用例。

**原型验证。** 在 Avalonia 12.2.1 Headless 的外部派生控件、简化 ControlTheme 和两个实例上验证三种接入方式。B+ 使用开启编译绑定的 AXAML 验证普通样式及类选择器覆盖、移除、页面与应用资源替换。页面资源在实例覆盖期间更新时，仅未覆盖的第二个控件构建一次，首个控件绑定回到 null 后再构建一次，两者图标不同实例。移除页面资源回到应用模板，移除应用资源回到圆叉，恢复资源后原有绑定仍能正常切换。模板本地 null 和 ClearValue 行为与上述约定一致。临时工程已清理，正式模板、卸载和重建仍待实施时验证。选择 B+ 使样式、实例和资源分工明确，仅增加一个模板属性，沿用原生优先级和动态资源更新机制。

### 180-T NumericUpDown 轮廓样式

**场景和现状。** v6.3.5 之后 [NumericUpDownToken](../../../src/AtomUI.Desktop.Controls/NumericUpDown/NumericUpDownToken.cs) 新增两个 bool。金额框用 `StyleVariant="Outlined"`，期望常态透明、聚焦或校验失败时只画 2 个逻辑像素的底线，并保留 Outlined 四边各 2 的布局占位、圆角、背景和焦点阴影规则。两项是主题配置，不增加 NumericUpDown 实例开关。[Shadcn](../../../src/DesignLanguages/Shadcn/AtomUI.DesignLanguages.Shadcn/ShadcnComponentRecipes.cs) 的 Luma、Rhea 使用透明边框，Sera 使用仅底边。Ant Design 与 PrimeNG 两项默认关闭。两项可以独立组合，自定义主题能使用预设没有启用的第四种组合。

[InputControlFrame](../../../src/AtomUI.Desktop.Controls/Primitives/InputControlFrame.cs) 读取这两个值。[主题](../../../src/AtomUI.Desktop.Controls/Primitives/AddOnDecoratedBox/Themes/InputControlFrameTheme.axaml) 仅在 Outlined 下应用对应效果。正常状态及悬停可透明，聚焦、按下、警告和错误使用相应画刷，禁用按禁用规则。显式 ColorBorder、ColorPrimaryHover 分别覆盖默认与悬停透明效果，显式宿主 BorderBrush 优先。仅底边由 [Spinner 轮廓](../../../src/AtomUI.Desktop.Controls/ButtonSpinner/Themes/ButtonSpinnerDecoratedBoxTheme.axaml) 和 [DashedBorder](../../../src/AtomUI.Controls/Primitives/DashedBorder.cs) 限制描边绘制区域，仍保留背景与子内容布局。显式 BorderThickness 当前会关闭只画底边的规则，即使两个值都是应用明确指定的。

[Underlined](../../../src/AtomUI.Desktop.Controls/Primitives/AddOnDecoratedBox/AddOnDecoratedBox.cs) 会改变布局、圆角和背景。不能代替上述配置。[Ant Design InputNumber](https://ant.design/components/input-number/) 也区分这两个外观。[Flutter 轮廓](https://api.flutter.dev/flutter/material/OutlineInputBorder/dimensions.html) 与 [下划线](https://api.flutter.dev/flutter/material/UnderlineInputBorder/dimensions.html) 的占位不同。下列片段使用 ControlThemeConfigBuilder，生成的配置交给 ThemeConfigBuilder.WithControl(NumericUpDownTokens.Identity, config)。

**A · 保留显式厚度优先。** 如果主题只规定底边，应用设置 BorderThickness 可以直接接管四边。下面能画出 2 的底线，但顶部和两侧失去占位。改为 "2" 能保留四边占位，聚焦时又会画出四边。适合期望 Thickness 同时控制占位和绘制范围的场景。与 [Avalonia Border](https://docs.avaloniaui.net/controls/layout/containers/border) 用厚度参与布局的模型一致。

```csharp
var config = new ControlThemeConfigBuilder()
    .WithToken("IsOutlineBorderTransparent", "true")
    .WithToken("IsOutlineBottomOnly", "true")
    .WithToken("BorderThickness", "0,0,0,2")
    .Build();
```

**B · 显式指定的绘制范围与布局厚度分别生效。** 保留两个 bool。显式 IsOutlineBottomOnly 为 true 时只绘制已有的底边，false 时按各边厚度绘制。显式 BorderThickness 控制布局和各边宽度，底边厚度为 0 则不画线。仅当 IsOutlineBottomOnly 来自设计语言默认值时，继续允许显式厚度接管绘制范围。保留颜色和状态优先级。优点是无需重复输入其他作用域的透明设置，可独立改变线宽与绘制范围。代价是要区分主题默认与显式设置。[资源提供器](../../../src/AtomUI.Core/Theme/Resources/ThemeTokenResourceProvider.cs) 已能识别显式 Own Token，不增加控件属性或额外状态源。本项限 NumericUpDown，LineEdit、TextArea、Select 的同类 Token 不随本项改名或改行为。

```csharp
var config = new ControlThemeConfigBuilder()
    .WithToken("IsOutlineBorderTransparent", "true")
    .WithToken("IsOutlineBottomOnly", "true")
    .WithToken("BorderThickness", "2")
    .Build();
```

**C · 一个可组合的 OutlineOptions。** 拟议 [Flags 枚举](https://learn.microsoft.com/en-us/dotnet/api/system.flagsattribute) 包含 None、TransparentBorder、BottomBorderOnly。保留 B 的显式绘制范围规则和四种组合，不暴露内部 InputFrameAppearance 中 Select 独有的 MutedSelectIndicator。适合整套替换主题预设。代价是 [ThemeConfigMerger](../../../src/AtomUI.Core/Theme/Configuration/ThemeConfigMerger.cs) 按 Token 覆盖，子作用域只写 BottomBorderOnly 会失去上层的 TransparentBorder。需新增 [运行时解析](../../../src/AtomUI.Core/Theme/Schema/ThemeTokenValueParser.cs) 和 [编译主题支持](../../../src/AtomUI.Core/Theme/Definitions/Compiled/BuiltInThemeLiteralCodec.cs)，不能仅添加枚举声明。

```csharp
var config = new ControlThemeConfigBuilder()
    .WithToken("OutlineOptions", "TransparentBorder, BottomBorderOnly")
    .WithToken("BorderThickness", "2")
    .Build();
```

**证据。** 本地 /Users/chinboy/Projects/ReferenceProjects 下 Avalonia 12.2.1 的 Border.cs、ant-design dfe2d557a8 的 components/input/style/variants.ts、flutter abaf9c52378 的 packages/flutter/lib/src/material/input_border.dart。用外部 AXAML、Avalonia 12.2.1 Headless 和 Skia 采样当前正式 Ant Design 主题。默认厚度下底边模式和普通轮廓的编辑区原点均为 (12,5)，四边占位 1，圆角 6。Underlined 原点 (11,4)，占位 (0,0,0,1)，圆角 0，背景透明。两个开关均为 true 时四边中点常态均为白色背景，聚焦只有底边为 #126BEE，错误时只有底边为 #D3363D。显式厚度 "2" 时聚焦四边均为蓝色，高 34。显式 "0,0,0,2" 时只有底部两行蓝色，高 32。另核对了悬停和显式颜色、禁用、警告与 Spinner 模式的部件值。

在同一真实作用域中只读探测显式 Own Token 来源，显式 true、显式 false 和仅设置厚度三种情况可以区分。B 的优先级计算可行，正式绘制尚未改动。C 的临时枚举可由 CLR 解析，直接调用当前 ThemeTokenValueParser 则报告未注册转换器。临时工程均已清理。

**原建议 B，已复议。** 两个独立开关可以单独覆盖，保留组合能力，并使显式指定的底边规则与宽度同时生效。实施时验证两个属性的四种组合、显式与默认来源、底边厚度为零、状态画刷与布局，核对 Underlined 和其他宿主不受影响。

#### 180-T 轮廓配置复议

**上一版 B 的问题。** 初评只处理了显式设置厚度时绘制哪几条边。使用者仍要推断两个布尔值在聚焦、警告和错误时的组合，并理解主题默认值和应用设置值的来源。此前推荐撤回，A、B、C 保留原义。下列 D、E、F 为复议方案，已确认 E，待实施。场景为金额框在常态和普通悬停时不显示边线，聚焦、按下、警告或错误时仅显示底线。沿用 Outlined 四边各 2 的布局占位、圆角、填充与焦点阴影规则。

**三个方案的共同约束。** 只讨论 NumericUpDownToken。应用仍可直接写 `<atom:NumericUpDown StyleVariant="Outlined" />`。主题决定描边，现有 BorderThickness 决定布局占位和各边实际宽度，宽度为 0 的边不画。只要最终配置相同，改变厚度的来源不应改变绘制范围。宽度和颜色不决定边线是否显示。沿用现有状态画刷、宿主 BorderBrush 及错误与警告配色，颜色仅作用于允许绘制的边。禁用时遵守禁用样式，保留隐藏常态边线的效果。阴影按现有 Focus Token 单独处理。以往使用显式颜色绕过透明规则的调用，改为直接指定对应状态的可见性和颜色。其他输入控件不随本项改名。

下面为设计语言规则的拟议 C# 写法，token 指 target.Own。三案均使用 `target.Global.BorderThickness = new Thickness(2)` 表达此控件的厚度，改变显示状态不触发布局重算。公开 Token 需要同时支持注册、资源读取、主题作用域、字符串配置和编译主题，不能仅修改 CLR 类型。

**D · 一个外观预设。** 通过 OutlineStyle 选择 Full、Bottom、FullWhenActive、BottomWhenActive。对照 [Ant Design 的预设变体](https://ant.design/components/input-number/)，一次选完整外观适合发布品牌主题。保留当前 StyleVariant，四个值只描述 Outlined 内部的描边。代价是页面改成底边时必须知道父级选用的时机，子级的 Bottom 会把 FullWhenActive 改为常显。增加状态时还要增加组合成员。

```csharp
token.OutlineStyle = InputOutlineStyle.BottomWhenActive;
```

**E · 独立指定边和显示时机。** OutlineEdges 取 All 或 Bottom。OutlineVisibility 取 Always 或 WhenActive，后者对启用的控件在输入区聚焦、按下或有效状态为 Warning、Error 时显示，普通悬停不触发。若需要只在悬停和激活时显示，使用 WhenHoveredOrActive，承接原透明边框单独设置悬停颜色的情况。正常透明效果仍使背景填满原边框区域。默认按设计语言选择两个值，Ant Design、PrimeNG 为 All 和 Always，Shadcn 的 Luma 与 Rhea 为 All 和 WhenActive，Sera 为 Bottom 和 Always。保留 Shadcn 自身的填充与焦点阴影规则。沿用 [Avalonia 状态选择器](https://docs.avaloniaui.net/docs/styling/pseudoclasses) 和当前 InputControlFrame 的输入焦点、按下及 EffectiveStatus，主题作者无需重复组合这些条件。两项单独继承、覆盖和恢复，适合分层主题。代价是需要定义激活状态的边界，聚焦与错误共用同一种描边形状。

```csharp
token.OutlineEdges = OutlineEdges.Bottom;
token.OutlineVisibility = OutlineVisibility.WhenActive;
```

```csharp
var config = new ControlThemeConfigBuilder()
    .WithToken("OutlineEdges", "Bottom")
    .WithToken("OutlineVisibility", "WhenActive")
    .WithToken("BorderThickness", "2")
    .Build();
```

旧的 (IsOutlineBorderTransparent, IsOutlineBottomOnly) 从 (false,false)、(false,true)、(true,false)、(true,true) 依次映射为 (All,Always)、(Bottom,Always)、(All,WhenActive)、(Bottom,WhenActive)。常态使用显式颜色时选择 Always 配合 ColorBorder，独立悬停颜色仍用 ColorPrimaryHover。更改 BorderThickness 不会撤销 Bottom，需要全框直接选 All。仅换显示时机时只写 OutlineVisibility。拟议两个新键完整承接原两个配置维度，无需保留另一套布尔别名。正式替换前验证原明暗主题、显式透明与状态颜色、宿主颜色和局部覆盖，重点检查颜色不再隐式打开描边的场景。

**F · 按状态选择形状。** 参考 [Flutter InputDecoration](https://api.flutter.dev/flutter/material/InputDecoration/border.html) 的状态边框。默认和普通悬停使用 DefaultOutline，聚焦和按下使用 ActiveOutline，警告或错误使用 ValidationOutline，校验状态优先于激活。可独立表达聚焦底线、错误整框，适用于明确需要两种形状的产品。常用效果重复声明，局部主题统一改变形状时要同时处理多个状态。若需单独覆盖悬停，另设 HoverOutline 并回退到 DefaultOutline。

```csharp
token.DefaultOutline = InputOutline.None;
token.ActiveOutline = InputOutline.Bottom;
token.ValidationOutline = InputOutline.Bottom;
```

**验证。** 正式控件使用同一 Ant Design 主题，两个原开关均为 true。LineWidth=2 派生的 BorderThickness 和直接赋值的 BorderThickness=2 最终均为四边各 2。前者聚焦只有底边，高 32，后者聚焦整框，高 34。[LineWidth](../../../src/AtomUI.Core/Theme/Derivation/CalculatorUtils.cs) 还影响内距和阴影等其他派生值，不能作为替换 BorderThickness 的用户调用方案。新设计仅统一画哪些边，保留其他派生职责。

临时原型将候选的形状、时机投影到现有 NumericUpDown 主题，使用两级 ThemeConfigProvider、Avalonia 12.2.1 Headless 和 Skia 在派生厚度 2 时采样。四个预设和两维配置逐一匹配。目标组合在常态无描边，聚焦与校验失败时分别显示两行蓝色和红色底边，高 32，编辑区起点 (12,5)。父级仅激活时画四边，子级替换完整预设为 Bottom 后常态立即画底边。只覆盖边时常态仍无边线，聚焦仅画底边，移除局部覆盖恢复全框。F 分别投影聚焦与错误的两种形状，确认能画底边和整框，未接入自动形状切换。外部参考沿用本项相同本地版本，另核对 Avalonia Fluent TextBox.xaml 的状态 Setter 和 Flutter input_decorator.dart 的状态选择。临时工程已删除。新枚举、显式厚度解耦、控件颜色优先级、仅悬停与激活时显示的选项和正式编译主题均未实施，不能将投影验证视为成品通过。

**已确认 E，已实施、已验证，已提交。** 原四种组合都能直接表达，局部主题只覆盖一个维度也可得到稳定结果。按 E 和共同约束执行，聚焦和校验共用轮廓形状。只改 NumericUpDown 的两项 Token 和必要的内部协作，不新增控件实例属性。

### 181 SearchEdit 和 AutoCompleteSearchEdit 搜索按钮文案

**同一场景。** 搜索按钮显示可本地化的“搜索”，旁边加一个颜色较浅的回车提示。比较单个按钮和统一样式两种用法，并核对如何进一步显示由文字与数量组成的数据。按钮图标、加载和搜索事件仍由控件管理。下例的 SearchCaption 是仅在启用 Enter 搜索的页面使用的字符串模板。

```xml
<DataTemplate x:Key="SearchCaption" x:DataType="x:String">
    <StackPanel Orientation="Horizontal" Spacing="4">
        <TextBlock Text="{Binding}" />
        <TextBlock Text="↵" Opacity="0.55" />
    </StackPanel>
</DataTemplate>
```

**版本差异。** v6.3.5 的 [SearchEdit](../../../src/AtomUI.Desktop.Controls/Input/SearchEdit.cs) 与 [AutoCompleteSearchEdit](../../../src/AtomUI.Desktop.Controls/AutoComplete/AutoCompleteSearchEdit.cs) 声明 object? SearchButtonText，但注册字段为 StyledProperty<string>。后者通过 AddOwner 共用前者的注册属性。当前 CLR 包装器和注册属性已统一为 string?。两版均经 [内层搜索框](../../../src/AtomUI.Desktop.Controls/AutoComplete/Themes/AutoCompleteSearchEditTheme.axaml) 和 [装饰框](../../../src/AtomUI.Desktop.Controls/Input/Themes/SearchEditDecoratedBoxTheme.axaml) 传给按钮的 Content。搜索图标由独立的 Icon 提供。[Button 模板](../../../src/AtomUI.Desktop.Controls/Buttons/Themes/AntButtonTemplateResources.axaml) 支持 ContentTemplate，内容为 null 时隐藏呈现器。

**A · 只公开 string? SearchButtonText。** 保留当前契约。将以下 Style 放在页面或目标区域的 Styles 内，使用 [SearchEditButtonStyle](../../../src/AtomUI.Desktop.Controls/Input/SearchEdit.SemanticParts.cs) 定制内容模板。与 [UWP 主按钮文案](https://learn.microsoft.com/en-us/uwp/api/windows.ui.xaml.controls.contentdialog.primarybuttontext) 和 AtomUI MessageBox 一样，调用者可以从类型确认这是字符串。适合统一文案和主题的应用。单独定制要知道语义部件入口，AutoCompleteSearchEdit 需要命中内层 SearchEdit，不能直接绑定结构化数据作为按钮内容。

```xml
<Style Selector="atom|SearchEdit">
    <atom:SearchEditButtonStyle x:SetterTargetType="atom:Button">
        <Setter Property="ContentTemplate" Value="{StaticResource SearchCaption}" />
    </atom:SearchEditButtonStyle>
</Style>
```

```xml
<atom:SearchEdit SearchButtonText="搜索" />
<atom:AutoCompleteSearchEdit SearchButtonText="搜索" />
```

**B · 统一为 object? SearchButtonContent 和 IDataTemplate? SearchButtonContentTemplate。** 两个控件都沿用 [Avalonia ContentControl](https://docs.avaloniaui.net/controls/data-display/contentcontrol) 的内容与模板关系。默认字符串、本地化和绑定改用 SearchButtonContent，单个非交互视觉可直接声明，任意数据由模板接收原对象。使用 [Ant Design Input.Search](https://ant.design/components/input/) 的内容定制思路，保留 AtomUI 自有的按钮、搜索图标、触发和加载职责，不开放替换整个按钮。只需一个内容来源，不保留 SearchButtonText 别名。额外代价是属性更长，复杂对象的可访问名称需要有意义的文本，不能依赖任意对象的 ToString。共享内容应使用模板为各按钮生成独立视觉。

```xml
<atom:SearchEdit SearchButtonContent="搜索"
                 SearchButtonContentTemplate="{StaticResource SearchCaption}" />
<atom:AutoCompleteSearchEdit SearchButtonContent="搜索"
                             SearchButtonContentTemplate="{StaticResource SearchCaption}" />
```

当页面需要数字徽标，直接给模板传入包含 Label 和 Count 的 SearchAction，并在模板根声明可访问名称。保留字符串用法，不必额外设置模板。

```xml
<DataTemplate x:Key="SearchActionTemplate" x:DataType="vm:SearchAction">
    <StackPanel Orientation="Horizontal" Spacing="4" AutomationProperties.Name="{Binding Label}">
        <TextBlock Text="{Binding Label}" />
        <TextBlock Text="{Binding Count}" />
    </StackPanel>
</DataTemplate>
```

```xml
<atom:SearchEdit SearchButtonContent="{Binding Action}"
                 SearchButtonContentTemplate="{StaticResource SearchActionTemplate}" />
```

**C · 保留 string? SearchButtonText，增加 IDataTemplate? SearchButtonTextTemplate。** 只给模板传入字符串，沿用现有按钮对字符串的呈现和自动化名称回退。适合需要逐个设置文字排版且希望静态限制非文字输入的业务。与 A 相比，无需定制样式。与 B 相比，模板无法直接读取完整业务对象，独立显示数量还得在模板中查找外层数据或先格式化成字符串。

```xml
<atom:SearchEdit SearchButtonText="搜索"
                 SearchButtonTextTemplate="{StaticResource SearchCaption}" />
<atom:AutoCompleteSearchEdit SearchButtonText="搜索"
                             SearchButtonTextTemplate="{StaticResource SearchCaption}" />
```

**验证。** 参考本地 /Users/chinboy/Projects/ReferenceProjects/Avalonia 的 12.2.1（f82550b9c）ContentControl、ContentPresenter 和 ContentControlAutomationPeer，以及 /Users/chinboy/Projects/ReferenceProjects/ant-design dfe2d557a8 的 components/input/Search.tsx。v6.3.5 外部程序调用原 object? 包装器给两个控件设置整数和 TextBlock 均抛 ArgumentException。当前版直接将 TextBlock 赋给 SearchButtonText 编译报 CS0029。两版都能接收绑定由“搜索”更新为 Search、清空再改成 Find。默认 Headless 环境下 null 和空串分别占宽 32、48，空串仍显示内容槽。纯图标按钮的自动化名称为空。

A 在正式主题中通过生成的专用样式命中两个按钮。B、C 在临时派生类注册拟议属性，用编译 AXAML 和 SearchEditButtonStyle 将值送入真实按钮验证。两案均能渲染独立的回车提示，语言变更、清空、加载及点击有效。B 还支持直接传入 TextBlock，数据模板分别显示“搜索”和 12，切换数据后显示 Search 和 24。无名称时自动化对等对象返回记录的 ToString，给模板根绑定 AutomationProperties.Name 后正确返回“搜索”和 Search。无候选列表时两个按钮点击、Enter 各触发一次请求，加载期间均不追加请求。临时工程已清理。尚未在正式模板中接通拟议属性，未验证候选列表选中、正式语言包动态切换及模板重建。

**已确认 B，已实施、已验证，已提交。** 单一内容入口覆盖普通文字和结构化内容，直接使用按钮已有的呈现机制。正式接线须保留专用 Style 的 ContentTemplate 定制能力，未指定宿主模板时不能用空绑定压住部件样式。null、空串及纯空白文案在默认主题中只显示图标，不改写绑定源。纯图标补本地化的“搜索”自动化名称，尊重显式设置。保留 SearchButtonStyle、SearchEdit.SearchButtonTheme、IsOperating、IsSearchOnEnterEnabled、SearchRequested 以及候选列表对 Enter 的优先处理，不另开搜索事件。

### 182 TextArea 行数和自动高度

**场景与现状。** 评论框在 3～6 行之间随内容增减，允许用户切回自己选择的行数。切换时保留数据绑定，超过上限的正文仍可滚动。v6.3.5 的 [TextArea](../../../src/AtomUI.Desktop.Controls/Input/TextArea.cs) 在 Lines 的 CLR setter 验证当前上下限，属性赋值顺序会影响结果。当前由注册属性校验非负，测量时限制正数，不将实际行数写回 Lines。默认 Lines=2、IsAutoSize=false，[主题](../../../src/AtomUI.Desktop.Controls/Input/Themes/TextAreaTheme.axaml) 设 MinLines=1。MinLines、MaxLines 继承 [Avalonia TextBox](https://docs.avaloniaui.net/api/avalonia/controls/textbox)。

[Gallery 自动高度示例](../../../controlgallery/AtomUIGallery/ShowCases/DataEntry/LineEdit/Views/LineEditTextAreaShowCase.axaml) 的第二个框只有 MinLines=3、MaxLines=6。[内联示例](../../../controlgallery/AtomUIGallery/ShowCases/DataEntry/LineEdit/Views/LineEditShowCase.axaml) 相同。直接加载正式 Gallery 视图，向该框依次填入 1、4、8、1 行，外框始终高 76，视口始终 66，即 3 行，长文本在内部滚动。单独设置 IsAutoSize=true 后，外框高度依次为 76、98、142、76，视口为 66、88、132、66，分别显示 3、4、6、3 行。该示例需要和最终契约一起修正。

**三案共用的布局规则。** 显式 Height（包括拖动写入的高度）优先，清除后重新采用当前模式。未指定 Height 时由模式选择按内容排版后的可见行数或首选行数，应用正的 MaxLines 上限，再满足 MinLines 下限。MaxLines=0 不限上界，正的上限暂时低于下限时下限优先，不抛出跨属性异常，也不回写绑定。保留 IsResizable 的拖动范围与拉伸布局。行数只影响自然高度，父容器分配更多空间时允许视口随之拉伸。各案均使用 Avalonia 原有上下限，不增加重复的上下限属性。

**A · 保留当前 int Lines 与 IsAutoSize。** Lines 默认 2，0 表示自动，负值无效。IsAutoSize=true 时忽略正数请求。数值绑定单独在 0 和正数之间切换很直接，也可独立切换自动模式。代价是 IsAutoSize=false、Lines=0 仍随内容变化。只给上下限也不会自动增高。

```xml
<atom:TextArea Lines="0" MinLines="3" MaxLines="6" />
<atom:TextArea Lines="4" IsAutoSize="{Binding GrowWithText}" MinLines="3" MaxLines="6" />
```

**B · int PreferredLines 表达期望行数，IsAutoSize 单独决定模式。** 将 Lines 更名为 PreferredLines，默认 2，只接受正整数。IsAutoSize 默认 false。无显式 Height 时，开启后按内容和边界布局，关闭即按最新 PreferredLines 和边界布局。两者可分别绑定。若现有使用者以 0 表示自动，静态 AXAML 改为 IsAutoSize="True"。动态使用一个数字表达两种意图时，须由绑定源分别发布自动模式和有效行数，额外承担转换，例如 0 只开启自动模式，收到正数时更新首选行数并关闭自动模式。直接给边界仍需显式选择自动增高。与 [Ant Design TextArea](https://ant.design/components/input/) 用 rows 保存行数、autoSize 单独切换一致。该项不改变 MinLines 或 MaxLines 的注册行为。

```xml
<atom:TextArea IsAutoSize="True" MinLines="3" MaxLines="6" />
<atom:TextArea PreferredLines="4" IsAutoSize="{Binding GrowWithText}"
               MinLines="3" MaxLines="6" />
```

**C · 只用 int? Lines，默认 null 按内容增高。** 正整数请求指定行数，null 按内容，省略时只写上下限即可，对照 [Flutter TextField 的行数范围](https://api.flutter.dev/flutter/material/TextField/maxLines.html)。没有上限时内容能持续增长，默认空框也从两行变成一行。若移除独立 IsAutoSize，应用需要自行保留首选值并发布新的可空值，例如 `public int? DisplayLines => GrowWithText ? null : PreferredLines`，两个依赖变化时都通知 DisplayLines。未证明独立开关冗余，这项能力损失是 C 的主要代价。

```xml
<atom:TextArea MinLines="3" MaxLines="6" />
<atom:TextArea Lines="{Binding DisplayLines}" MinLines="3" MaxLines="6" />
```

**行为证据。** 本地 /Users/chinboy/Projects/ReferenceProjects 下 Avalonia 12.2.1（f82550b9c）的 TextBox.MeasureOverride 仅在 Height 为自动时处理视口上下限。ant-design dfe2d557a8 的 components/input/demo/textarea-resize.tsx 同时提供 rows=4 和可切换的 autoSize。flutter abaf9c52378 的 packages/flutter/lib/src/material/text_field.dart 支持按范围增高，其调试断言要求上下限有序，不直接复制该断言。

外部编译 AXAML 与 Avalonia 12.2.1 Headless 实测，v6.3.5 先给 3～6 边界再写 Lines=8 会抛 ArgumentOutOfRangeException，顺序相反或使用样式时外框高 186，实际文本视口仅 132。当前版两种顺序、样式和绑定均保留 Lines=8，外框高 142，视口 132。上限放宽至 10 后外框恢复 186，视口 176。MinLines=5、MaxLines=3 暂时交叉时两种模式均按 5 行，后续更改仍能恢复。当前版清除 Lines 恢复默认 2，最终受最小行数限制。

B、C 在临时派生类中用注册属性配合正式 TextArea 布局验证，B 使用正整数 PreferredLines，C 以不同名的可空属性投影到现有 Lines，避免在原型中遮蔽已有注册字段。两案 3～6 行自动增高、8 行请求恢复、显式 Height=92 和清除均有效。自动模式中修改请求为 5 后，B 只切换开关即可恢复 5 行，C 必须由外部再发布 5。C 无边界时短内容高 32，8 行高 186。另测上下限同为 4 时内容改变不增高，Grid 拉伸到 216 时视口高 206。临时工程已清理。未实施产品改造，尚未验证正式改名后的绑定、拖拽、候选控件转发及完整换行场景。

**已确认 B，已实施、已验证，已提交。** 保留独立绑定所需的模式与首选值，避免让 0 隐式表示自动。[Mentions](../../../src/AtomUI.Desktop.Controls/Mentions/Mentions.cs) 和 [AutoCompleteTextArea](../../../src/AtomUI.Desktop.Controls/AutoComplete/AutoCompleteTextArea.cs) 共用 Lines 注册属性，同步已有属性和模板转发，保留各自默认 1 和 2 行。AutoCompleteTextArea 当前没有公开 MinLines、MaxLines，本项不扩充宿主 API。

### 183 Descriptions 数据源与本地条目

**场景。** 页面展示 CPU 和 RAM，服务返回的记录原本有 Name、Value 两个字段。希望更新单项、移动条目和切换数据源时视图同步，且能在撤销外部源后恢复本地声明。当前 [Gallery](../../../controlgallery/AtomUIGallery/ShowCases/DataDisplay/Descriptions/ViewModels/DescriptionsViewModel.cs) 使用 ObservableCollection<DescriptionItem>。每个 [DescriptionItem](../../../src/AtomUI.Desktop.Controls/Descriptions/DescriptionItem.cs) 是非视觉 AvaloniaObject，有 Label、Content、Span、IsFilled 和资源宿主能力。[Descriptions](../../../src/AtomUI.Desktop.Controls/Descriptions/Descriptions.cs) 是 TemplatedControl，自行创建单元格。

**版本差异与共同规则。** v6.3.5 的 IEnumerable? 接受混合集合，设置外部源时清空 Items 并拷入其中的 DescriptionItem，忽略其他对象。它不监听外部集合增删，设回 null 会留下上次拷入的内容。当前版使用 IEnumerable<DescriptionItem>? 并分别保存两份数据。建议三案都保留当前的 `ItemsSource ?? Items`。未设置或有效值为 null 显示本地条目，空集合显示空列表，切换或清空外部集合不改写本地集合。解除外部源恢复最新本地条目。只监听当前生效集合和条目；无集合通知的序列在建立视图时枚举，替换源才刷新成员。对照 [Ant Design Descriptions](https://ant.design/components/descriptions/) 的 items 优先规则。Avalonia ItemsControl 要求启用外部源前清空本地条目，期间 Items 只读，本项保留可以独立编辑本地条目的能力。

```xml
<atom:Descriptions ItemsSource="{Binding Fields}">
    <atom:DescriptionItem Label="CPU" Content="待加载" />
</atom:Descriptions>
```

**A · 保留 IEnumerable<DescriptionItem>?。** 内置条目同时承载布局与通知，直接修改 Content 即可更新。强类型容易发现 C# 误用，适合由视图层组织条目。现成业务集合需要转换，并自行同步集合变化。一次性 Select 或 OfType 不转发 ObservableCollection 的集合通知。

```csharp
public ObservableCollection<DescriptionItem> Fields { get; } =
[
    new() { Label = "CPU", Content = "8 核" },
    new() { Label = "RAM", Content = "32 GB" }
];
```

**B · 放宽为 IEnumerable<IDescriptionItem>?。** 由内置 DescriptionItem 实现该接口，Label 为 string，Content 为 object?，Span 默认 1，IsFilled 默认 false。普通对象可通过 [INotifyPropertyChanged](https://learn.microsoft.com/en-us/dotnet/api/system.componentmodel.inotifypropertychanged) 通知变化。与 [IMentionOption](../../../src/AtomUI.Desktop.Controls/Mentions/MentionOption.cs) 一样允许应用自定义实现，适合拥有统一 UI 展示模型的项目。代价是模型依赖 AtomUI，已有 Name 和 Value 需补映射。即使已有 string Content，也需显式实现 object? Content 或进行适配。

```csharp
public sealed record Field(string Label, object? Content) : IDescriptionItem;

public ObservableCollection<Field> Fields { get; } =
[
    new("CPU", "8 核"),
    new("RAM", "32 GB")
];
```

**C · IEnumerable? 配合 LabelBinding 和 ContentBinding。** 原生条目及其派生类仍直接使用，不经过额外转换，保留 Span、IsFilled、属性通知和资源宿主。普通对象使用两个 BindingBase? 成员映射，参照 [Avalonia DisplayMemberBinding](https://docs.avaloniaui.net/api/avalonia/controls/itemscontrol) 以 AssignBinding 和 InheritDataTypeFromItems(nameof(ItemsSource)) 接收条目级编译绑定。LabelBinding 产生字符串，ContentBinding 产生内容，普通条目默认占一列，沿用末项填满规则。能直接使用原始可观察集合，业务模型无需引用 AtomUI。代价是失去 C# 集合元素的静态约束。遇到普通对象但缺少映射时应指出缺少的绑定及条目位置，不能静默过滤或显示本地占位。已有 DescriptionItem 数据源仍只需绑定 ItemsSource。

```csharp
public sealed record Field(string Name, string Value);

public ObservableCollection<Field> Fields { get; } =
[
    new("CPU", "8 核"),
    new("RAM", "32 GB")
];
```

```xml
<atom:Descriptions ItemsSource="{Binding Fields}"
                   LabelBinding="{Binding Name}"
                   ContentBinding="{Binding Value}">
    <atom:DescriptionItem Label="CPU" Content="待加载" />
</atom:Descriptions>
```

**验证。** 对照本地 /Users/chinboy/Projects/ReferenceProjects/ant-design dfe2d557a8 的 components/descriptions/hooks/useItems.ts 和 /Users/chinboy/Projects/ReferenceProjects/Avalonia 12.2.1（f82550b9c）的 ItemsControl.cs、ItemCollection.cs 与绑定元数据。v6.3.5 和当前外部 AXAML、Headless 对照确认上述回退差异。当前版移动、替换、单项更新、带边框和纵向切换均正确；外部源生效期间新增的本地项仅在撤销外部源后出现。普通 List 原地添加未更新，替换源后显示。将普通业务集合用编译绑定直接传给当前 A，AXAML 可编译，运行时 ItemsSource 仍为 null，继续显示本地占位。

B、C 临时宿主把业务对象投影到正式 Descriptions，使用外部编译 AXAML 和 Avalonia 12.2.1 Headless。两案都显示 CPU 和 RAM，属性更新、集合增删和移动、切换边框、换源、空集合和本地回退正常。条目移除、换源和卸载后原对象的 PropertyChanged 订阅数归零。B 的 string Content 隐式实现报 CS0738，显式接口实现成功。C 两种属性声明顺序都能推断字段类型，Name 写成 MissingName 编译报 AVLN2000。原生条目直接路径仍可用。临时宿主为验证数据契约在集合变化时重建投影，正式实现仍须保留增量更新。未验证正式 API、混合来源的完整诊断、重复引用、复杂资源绑定与 NativeAOT。临时工程已清理。

**已确认 C，已实施、已验证，已提交。** 业务对象不必改造成 UI 条目，直接声明与外部源也能保留当前能力。按 C 和共同规则实施，原生描述项直接处理，普通对象的标签和内容绑定均以原始对象为源，保留增量更新和资源释放。

### 184 CompactSpace 子项长度类型

**任务。** 区号与电话号码按 2∶3 使用剩余空间，查询按钮占 80 个逻辑像素。横排使用宽度，竖排使用高度。未设置的项按内容决定长度，隐藏项释放空间，重新显示时使用最新的绑定值。ItemSize 表达直接子项沿排列方向获得的空间，宿主 SizeType 另行控制控件尺寸档。

**两版契约。** v6.3.5 的 CompactSpaceSize、CompactSpaceUnitType 定义 Auto、Pixel、Star。旧版 SetDefinition 先把该值转换为 GridLength 再设置列宽或行高。当前 [CompactSpace.cs](../../../src/AtomUI.Desktop.Controls/Space/CompactSpace.cs) 中两条 using 是源码文件内的别名，外部程序集看到的 ItemSizeProperty、GetItemSize 返回值和 SetItemSize 参数已是 Avalonia.Controls.GridLength。[默认主题](../../../src/AtomUI.Desktop.Controls/Space/Themes/CompactSpaceTheme.axaml) 使用 Grid，布局直接写入列定义或行定义。

**A · 直接使用 GridLength。** 公开 AttachedProperty<GridLength> ItemSizeProperty，默认 GridLength.Auto，保留 GetItemSize 和 SetItemSize。AXAML 和 [Avalonia Grid](https://docs.avaloniaui.net/controls/layout/panels/grid) 使用相同的长度语法。可以直接复用列宽和行高绑定，不需要额外的单位枚举。缺点是用 C# 构造带权重的值需要写明单位。ViewModel 只有 double 权重时要转换成星号值。

```xml
<atom:CompactSpace Width="480">
    <atom:LineEdit Text="0571" atom:CompactSpace.ItemSize="2*" />
    <atom:LineEdit Text="26888888" atom:CompactSpace.ItemSize="3*" />
    <atom:Button Content="查询" atom:CompactSpace.ItemSize="80" />
</atom:CompactSpace>
```

```csharp
CompactSpace.SetItemSize(area, new(2, GridUnitType.Star));
CompactSpace.SetItemSize(phone, new(3, GridUnitType.Star));
CompactSpace.SetItemSize(go, new(80));
```

**B · 专用值类型提供具名构造。** 拟议只用一个 CompactSpaceSize 包装 GridLength，提供 Auto、Fixed(double)、Star(double weight = 1)，Parse 复用 GridLength，AXAML 与 A 相同。C# 在调用位置明确写出类型和单位，适合希望屏蔽底层布局类型的控件库。代价是需要维护一套与 GridLength 重复的公开值和转换，现有 GridLength 绑定不能直接按同一类型共享。v6.3.5 的 Star 是属性，下面的工厂方法为设计示例。

```csharp
CompactSpace.SetItemSize(area, CompactSpaceSize.Star(2));
CompactSpace.SetItemSize(phone, CompactSpaceSize.Star(3));
CompactSpace.SetItemSize(go, CompactSpaceSize.Fixed(80));
```

**C · 将固定长度和权重拆成两个数值附加属性。** ItemLength 和 ItemWeight 为 double?，都未设置时按内容布局，两者都有值时固定长度优先，清除后恢复当前权重。可直接绑定纯数字。参照 [Flutter Expanded](https://api.flutter.dev/flutter/widgets/Expanded-class.html) 的比例配置和 Avalonia Flex 的独立数值输入。仍按 Grid 的剩余空间计算，不引入 Flex 的基准和收缩行为。缺点是需要两项协作，切换时容易留下旧值，原本一个绑定即可在 Auto、固定和比例三者间切换的能力会分散到两个属性。

```xml
<atom:CompactSpace Width="480">
    <atom:LineEdit Text="0571" atom:CompactSpace.ItemWeight="2" />
    <atom:LineEdit Text="26888888" atom:CompactSpace.ItemWeight="3" />
    <atom:Button Content="查询" atom:CompactSpace.ItemLength="80" />
</atom:CompactSpace>
```

**旧类型的职责核对。** [GridLength](https://docs.avaloniaui.net/api/avalonia/controls/gridlength) 承接两个构造函数、Auto、Star、Value、IsAbsolute、IsAuto、IsStar、格式化、Parse 和 ParseLengths。旧值的 CompactSpaceUnitType 属性对应 GridUnitType，三种单位相同。对照本地 /Users/chinboy/Projects/ReferenceProjects/Avalonia 12.2.1（f82550b9c）的 GridLength.cs、ColumnDefinitions.cs、FlexPanel/Flex.cs 及 /Users/chinboy/Projects/ReferenceProjects/flutter abaf9c52378 的 widgets/basic.dart。旧值的数值相等使用 MathUtils.AreClose，GridLength 对固定与星号数值使用精确比较。建议沿用框架行为，旧类型的误差判断不再作为布局属性承诺。

**实测。** v6.3.5 与当前版分别用外部 AXAML 和 Avalonia 12.2.1 Headless 加载真实控件。两版横纵方向 480 均得到 160、240、80。清除按钮的 ItemSize 后恢复 Auto。动态绑定在比例、固定和 Auto 之间可切换。近邻浮点数 80 与 80.00000000000001 在旧版相等，未通知，当前版不相等，通知一次。两版均解析了逗号和空格分隔的 Auto、*、1.5*、80、0、0*，均拒绝负数、NaN、Infinity 和百分数字符串。隐藏第一项后旧版仍占空间，当前版分配为 0、400、80，隐藏期间将权重更新成 2 再显示得到 160、240、80。这是可见性处理的独立改进，三案都保留。

A 在正式控件上直接绑定 ColumnDefinition.Width，3*、120、Auto 和恢复 2* 均实时更新。末尾增加权重为 1 的 CompactSpaceFiller 后得到 133、200、80、67，移除后恢复。B、C 在临时外部程序集内注册候选附加属性并转交当前控件布局。两案在编译 AXAML 中均能复现示例。C 固定 120 时改变权重仍为 120，清空固定值后恢复权重 3。普通 double 权重直接绑定 A 时实测保持 Auto，使用 FuncValueConverter<double, GridLength> 显式转换为 GridUnitType.Star 后正确分配。原型已清理，不等同于正式接入。

**已确认 A，已实施、已验证，已提交。** 继续使用 ItemSize 和原生 GridLength，清理实现中沿用旧类型名称的两个文件别名，令源码、文档与真实 API 一致。保留一个可绑定的长度来源，不恢复专用类型或增加并行附加属性。接受 GridLength 的精确比较语义。

### 185 CardGridItem 行列位置和跨度

**场景。** 卡片正文有三行三列，每格宽 120、高 80。摘要在第 2 行、第 2 列开始，跨两列。比较直接声明、C# 初始化、通过 ItemsSource 生成容器的入口。位置从 0 开始，默认为 (0,0)，跨度默认均为 1。没有配置坐标的条目会重叠，不由卡片自动寻找空位。三案都保留原生附加属性、显式容器内容、数据模板和 CardGridContent.PrepareCardGridItem 扩展点。

**版本差异。** v6.3.5 独立注册 Row、Column、RowSpan、ColumnSpan，在 OnPropertyChanged 中单向写入 Grid 同名附加属性。外部程序集实测，未指定跨度时旧 CLR 属性读为 0，实际 Grid 跨度为 1。先写 Column=1，再用 Grid.SetColumn(item, 0)，旧属性仍为 1。重新写 Column=1 不产生变化，布局仍在第 1 列。当前 [CardGridItem](../../../src/AtomUI.Desktop.Controls/Card/CardGridItem.cs) 已移除四个实例属性和四个注册字段。[CardGridPanel](../../../src/AtomUI.Desktop.Controls/Card/CardGridPanel.cs) 继承 Avalonia Grid，分隔线取自实际排列后的容器边界。

**A · 保持当前 Grid 附加属性。** 和 [Avalonia Grid](https://docs.avaloniaui.net/controls/layout/panels/grid) 一致。原四个 CLR 属性的读写分别通过 Grid.GetRow、SetRow、GetColumn、SetColumn、GetRowSpan、SetRowSpan、GetColumnSpan、SetColumnSpan 承接。四个原注册字段改用 Grid.RowProperty、Grid.ColumnProperty、Grid.RowSpanProperty、Grid.ColumnSpanProperty，可继续绑定和清除。C# 可使用索引初始化。优点是只有一套名称，原生布局规则一目了然。代价是对象初始化时写法较长，不能通过实例成员补全找到坐标。

```xml
<atom:CardGridItem Grid.Row="1" Grid.Column="1" Grid.ColumnSpan="2" Content="摘要" />
```

```csharp
var cell = new CardGridItem
{
    [Grid.RowProperty] = 1,
    [Grid.ColumnProperty] = 1,
    [Grid.ColumnSpanProperty] = 2,
    Content = "摘要"
};
```

**B · 实例属性直接复用 Grid 的注册属性。** 用 [Avalonia AddOwner](https://docs.avaloniaui.net/docs/custom-controls/defining-properties) 为 CardGridItem 提供四个强类型属性及对应的注册字段。四个字段分别与 Grid 的字段引用同一属性，不独立注册，不修改元数据，不转发或同步。Row 的拟议实现为 `public static readonly StyledProperty<int> RowProperty = Grid.RowProperty.AddOwner<CardGridItem>()`，其 CLR 包装直接调用 GetValue 和 SetValue。可在 AXAML、C# 初始化和派生类中直接使用属性，已有 Grid 样式与绑定作用于同一份值。代价是同一值有两种写法，约定同一项的同一属性只写一种，示例优先使用实例属性。数据项自动生成的容器可用作用域 Style 设置相同属性。

```xml
<atom:CardGridItem Row="1" Column="1" ColumnSpan="2" Content="摘要" />
```

```csharp
var cell = new CardGridItem { Row = 1, Column = 1, ColumnSpan = 2, Content = "摘要" };
```

**C · 原生坐标加宿主的条目绑定。** 直接声明同 A，另在 [CardGridContent](../../../src/AtomUI.Desktop.Controls/Card/CardGridContent.cs) 提供四个可选的 BindingBase? 属性 RowBinding、ColumnBinding、RowSpanBinding、ColumnSpanBinding。利用 Avalonia 的 AssignBinding 与 InheritDataTypeFromItems，仅为数据项生成的容器绑定相应 Grid 属性。沿用现有准备和回收路径管理订阅。适合大量位置由业务数据决定的卡片，减少重复容器样式。代价是要新增四个属性和相应生命周期处理，还要规定它们与容器样式的优先级。直接声明项不享受实例属性简写。

```xml
<atom:CardGridContent ColumnDefinitions="120,120,120" RowDefinitions="80,80,80"
                      ItemsSource="{Binding Tiles}" RowBinding="{Binding Row}"
                      ColumnBinding="{Binding Column}" ColumnSpanBinding="{Binding ColumnSpan}" />
```

**数据项验证。** 同一模型首项坐标为 (1,1)，跨两列。Avalonia [ItemsControl](https://docs.avaloniaui.net/api/avalonia/controls/itemscontrol) 生成容器后，网格读取 CardGridItem 上的值。仅在 ItemTemplate 内的 TextBlock 设置附加属性时，两个容器均排到 (0,0)。A 和 B 可以用下列作用域样式实现 C 的数据绑定。B 还可在 Setter 中直接写 Row、Column 等名称。

```xml
<atom:CardGridContent.Styles>
    <Style Selector="atom|CardGridItem" x:DataType="vm:Tile">
        <Setter Property="Grid.Row" Value="{Binding Row}" />
        <Setter Property="Grid.Column" Value="{Binding Column}" />
        <Setter Property="Grid.ColumnSpan" Value="{Binding ColumnSpan}" />
    </Style>
</atom:CardGridContent.Styles>
```

**证据。** 本地 /Users/chinboy/Projects/ReferenceProjects/Avalonia 12.2.1（f82550b9c）的 Grid.cs、AttachedProperty.cs、ItemsControl.cs。外部编译 AXAML、C# 及 Headless 中，正式 A 与派生类 B 均在 (120,80) 布局为 240 × 80。B 四组字段逐一 ReferenceEquals 均为 true。原生设置列为 2，再从实例写 2，总计一次通知。清除实例注册属性后两种读法均为 0。B 通过两种入口各指定同一个值没有编译期互斥保障。A、B 的容器 Style 和 C 的临时派生宿主均能将首项从跨两列改为跨两行，移动、移除和重新加入后位置正确，移除后旧模型的订阅数回到 0。C 的错误字段名在编译时报 AVLN2000。另测 ItemContainerTheme 能定位，但移除后立即读取仍有一个订阅，尚未确认持续时间或是否被保留，不据此认定泄漏。示例优先采用已验证释放的作用域 Style。原型均已清理。

**独立布局问题。** 在 480 × 180 的可用范围中，第 2 列开始请求跨 3 列，第 2 行开始请求跨 2 行。初始仅 3 列 2 行，位置和跨度因剩余空间不足被 Grid 截断。补齐到 4 列 3 行后，CardGridPanel 与原生 Grid 的定义数均已更新，实际尺寸仍为 240 × 60，单独 InvalidateMeasure 无效。改变跨度再恢复才得到 360 × 120。源码中 Grid.ValidateCells 依赖 CellsStructureDirty，行列定义改变和单元格缓存失效是不同路径。实施时保留原请求和绑定，验证行列增减后自动重新计算实际范围、分隔线和悬停裁剪，禁止通过改写用户坐标强制刷新。该问题三案共用，尚未修复。

**已确认 B，已实施、已验证，已提交。** Grid 继续拥有布局语义，实例包装提供强类型初始化与成员发现。共用原生属性，不增加双向同步或宿主行列映射。数据驱动场景使用容器样式，保留已有准备和回收路径。

### 186 ImagePreviewer 封面索引的归属与打开行为

**场景与归属。** 三张图 A、B、C 共用一个入口。第一次希望看到并打开 B，浏览到 C 关闭后，再次打开时可选择继续浏览或从固定封面开始。两个控件都能预览多张图，差异在关闭时展示一个封面或一组封面。v6.3.5 的 CoverIndex 及注册字段在 AbstractImagePreviewer，但只有 ImagePreviewer 读取。给旧版 ImageGroupPreviewer 设置 CoverIndex=2，仍显示 ABC，当前项仍是 A，点击 B 打开 B。当前版已把两项移至 [ImagePreviewer](../../../src/AtomUI.Desktop.Controls/ImagePreviewer/ImagePreviewer.cs)。[ImageGroupPreviewer](../../../src/AtomUI.Desktop.Controls/ImagePreviewer/ImageGroupPreviewer.cs) 展示所有有效项，点击哪张便将 CurrentIndex 设为那张再打开。可用 CurrentIndex 指定程序打开的位置。多封面没有选择唯一封面的职责，不给它加无效配置。

三案都建议由 ImagePreviewer 独占 CoverIndex 和 CoverIndexProperty，[AbstractImagePreviewer](../../../src/AtomUI.Desktop.Controls/ImagePreviewer/AbstractImagePreviewer.cs) 保留 CurrentIndex（默认 0，默认双向）、只读 CurrentItem、IsOpen 和 OpenDialog()。只持有基类引用的代码需要先匹配单封面类型，例如 `if (previewer is ImagePreviewer single) { single.CoverIndex = 1; }`。直接继承基类的自定义控件没有内置单封面实现，可从 ImagePreviewer 派生以复用该能力。下文只讨论单封面，组图的点击语义保持原状。不涉及下一项遮罩及公开类型位置。

**A · 保持独立索引。** int CoverIndex 默认 0。封面与当前项互不改写。点击封面、Enter、空格、IsOpen 与 OpenDialog() 都从 CurrentIndex 打开。参照 [Ant Design Image.PreviewGroup](https://ant.design/components/image/) 的独立入口和 current 配置。适合始终展示同一张海报但保留上次进度。若只写 CoverIndex="1"，封面是 B，首次却打开 A。要让封面跟随浏览位置需要额外绑定，见 [Gallery](../../../controlgallery/AtomUIGallery/ShowCases/DataDisplay/ImagePreviewer/Views/ImagePreviewerShowCase.axaml) 的 RapidCurrentIndex。

```xml
<atom:ImagePreviewer ItemsSource="{Binding Photos}" CoverIndex="1" CurrentIndex="1" />
```

**B · 默认跟随当前项，允许固定封面。** 单封面改用 int? CoverIndex，默认 null 代表显示 CurrentIndex 对应的缩略图，显式索引固定封面。打开行为同 A。与 [Avalonia Carousel](https://docs.avaloniaui.net/controls/data-display/collections/carousel) 用当前索引决定展示项的思路一致，固定封面是此方案额外提供的能力。普通浏览只需一个绑定。显式固定封面后，点击仍可能打开另一张。翻页时需要注意缩略图加载成本。

```xml
<atom:ImagePreviewer ItemsSource="{Binding Photos}" CurrentIndex="1" />
```

**C · 默认跟随，激活封面时打开所见条目。** 保留 B 的可空 CoverIndex，仅在 ImagePreviewer 提供 CoverAction，枚举 ImagePreviewCoverAction 取 OpenCover（默认）、OpenCurrent。点击、轻触、聚焦后 Enter 或空格均按此策略打开。OpenCover 按有效的封面条目定位，确需切换才通过 SetCurrentValue 更新 CurrentIndex，保留双向绑定。OpenCurrent 保持预览进度独立。程序调用 OpenDialog() 或设置 IsOpen=true 始终按当前预览位置打开。参考组图的命中行为与 [PhotoSwipe 按索引打开](https://photoswipe.com/methods/) 的做法。固定封面只需一个属性即可从所见图开始，应用仍能固定海报并继续浏览。代价是新增激活策略，并需明确用户激活与程序打开的区别。

```xml
<atom:ImagePreviewer ItemsSource="{Binding Photos}" CoverIndex="1" />
<atom:ImagePreviewer ItemsSource="{Binding Photos}" CoverIndex="1"
                     CoverAction="OpenCurrent" CurrentIndex="{Binding LastIndex}" />
```

B、C 都应从已有的有效条目解析展示对象，不将 CurrentIndex 写回 CoverIndex。显式的负封面索引按 0 处理，越界保留请求值，实际取最后一个非空项，清除固定值后恢复跟随。C 的 OpenCover 在 WaitForLoaded 仍展示旧图时，应优先按仍在集合中的实际显示条目定位，保留同一对象重复出现时的条目身份。仅有占位或保留项已被移除时以当前有效封面目标为准。无有效图时不打开。更换封面、加载和失败本身不应改写当前预览项。当前项变化、集合变动、旧条目释放与延迟请求须统一处理，不能重复枚举业务源或按位图反查。

**验证。** 参考本地 /Users/chinboy/Projects/ReferenceProjects/ant-design dfe2d557a8 的 components/image/demo/preview-group-visible.tsx 及 PreviewGroup.tsx，/Users/chinboy/Projects/ReferenceProjects/Avalonia 12.2.1 的 Carousel 与 SelectingItemsControl。两版分别用外部 AXAML、Headless、Skia 和可区分的内存图片观察封面、CurrentItem、DialogOpened 和键盘导航。仅设置 CoverIndex=1 时，单封面 B 点开 A，方向键导航至 C 后封面仍是 B，程序再开 C。组图点击 B 打开 B，程序指定 C 可打开 C。CoverIndex=8 时集合缩短和追加分别显示 B、D，属性值保持 8。含 null 的新源忽略空项。清空数据源后不打开。

B、C 用临时派生类模拟可空覆盖和激活策略。CurrentIndex 从 1 导航至 2，绑定源记录一次变化，封面从 B 跟随至 C。固定 B 后 OpenCurrent 能打开 C，OpenCover 经点击、Enter 或空格按封面打开，OpenDialog 和 IsOpen 仍按程序设置的当前项打开。换源、解除固定和空集合已核对。延迟新封面 D 时，单纯读取请求索引会在仍显示 B 时打开 D。用已记录的展示条目做对照，点击打开 B，B 从第 2 位移到第 1 位后回车打开索引 0 的 B。原型验证了选择规则，未将保留条目跟踪、重复引用、取消与并发加载接入正式控件。一次打开中观察到两次加载完成通知，状态确实经历两次 Loading 到 Loaded，不能据此推断打开两次。按 DialogOpened 记录打开位置。临时工程已清理，未验证浏览器浮层。

**已确认 C，已实施、已验证，已提交。** 常规浏览只需 CurrentIndex，固定起始封面只需 CoverIndex，固定海报并继续上次浏览才需要 OpenCurrent。按 C 与 B、C 的共用约束执行。

### 187 ImagePreviewer 封面遮罩

原 187 同时包含控件遮罩和桌面程序集转发两个独立决定。ImagePreviewItem 与 ImageSwitchMode 的程序集、命名空间和类型转发单列为 187-T，后续编号不变。

**场景与现状。** 同一页有单封面和组图。用户希望隐藏缩略图上方的半透明层，保留整个封面的操作区域和键盘预览。v6.3.5 的 IsShowCoverMask 已在 [ImagePreviewer](../../../src/AtomUI.Desktop.Controls/ImagePreviewer/ImagePreviewer.cs) 更名为 IsCoverMaskVisible，默认 true。[单封面主题](../../../src/AtomUI.Desktop.Controls/ImagePreviewer/Themes/ImagePreviewerTheme.axaml) 将开关传给封面。[组图主题](../../../src/AtomUI.Desktop.Controls/ImagePreviewer/Themes/ImageGroupPreviewerTheme.axaml) 复用相同封面，每一项默认启用遮罩，宿主没有相应开关。[封面主题](../../../src/AtomUI.Desktop.Controls/ImagePreviewer/Themes/ImagePreviewerCoverTheme.axaml) 将 IsVisible 绑定开关，实际显示还取决于 :pointerover 与 MaskOpacity。默认静止时 IsVisible=true、Opacity=0。单封面有眼睛和“预览”提示，默认组图遮罩只有背景。此处只控制封面层，不控制打开后的 popup.mask。可对照 [Ant Design Image](https://ant.design/components/image/) 中 cover 和 mask 两种语义。

**三案的共同要求。** 视觉配置不得关闭预览或缩小可点击范围。按 [Avalonia 命中测试](https://docs.avaloniaui.net/docs/graphics-animation/hit-testing) 保留每个封面自己的透明命中区域，并保留可操作时的手形指针。隐藏的提示内容不能成为额外操作目标，组图项间留白仍不能打开预览。加载、失败、悬停及键盘状态分别处理。保持 186 的封面打开规则，保留 CoverIndicatorContent、CoverIndicatorContentTemplate、两种专用语义样式和预览浮层遮罩的独立性。优先在 ControlTheme 声明，保留裁剪、现有尺寸与可见动效，确保宿主动效开关传到封面。

**A · 保留单封面 IsCoverMaskVisible，组图用已有样式。** 单封面在 AXAML 中直接关闭，组图在所需范围的 Styles 内使用生成的 ImageGroupPreviewerCoverStyle。好处是直接复用现有契约及 [组图遮罩样式](../../../src/AtomUI.Desktop.Controls/ImagePreviewer/ImageGroupPreviewer.SemanticParts.cs)，适合固定主题。代价是两个控件的使用方式不一致，Visible 为 true 不表示此刻已显现。下例组图的 Opacity=0 只是视觉隐藏，仍会参与命中。

```xml
<atom:ImagePreviewer ItemsSource="{Binding Photos}" IsCoverMaskVisible="False" />
<atom:ImageGroupPreviewer ItemsSource="{Binding Photos}">
    <atom:ImageGroupPreviewer.Styles>
        <Style Selector="atom|ImageGroupPreviewer">
            <atom:ImageGroupPreviewerCoverStyle x:SetterTargetType="Border">
                <Setter Property="Opacity" Value="0" />
            </atom:ImageGroupPreviewerCoverStyle>
        </Style>
    </atom:ImageGroupPreviewer>
```

**B · 共享 bool IsCoverMaskEnabled。** 在 AbstractImagePreviewer 注册，默认 true，替代单封面的 IsCoverMaskVisible 和对应注册字段。false 关闭视觉反馈，true 时由 [Avalonia 伪类](https://docs.avaloniaui.net/docs/styling/pseudoclasses) 和现有有效索引决定显示时机。单封面在悬停或键盘焦点可见时显示。组图优先显示命中封面的遮罩，指针不在组内且有键盘焦点时仅提示 Enter 将打开的有效当前项。始终按有效范围定位，不改写 CurrentIndex。两控件可直接共享布尔绑定，组图新增项自动继承。代价是没有直接声明常显的模式。保留原开关能力，原来对 true、false 的绑定值可直接沿用。

```xml
<atom:ImagePreviewer ItemsSource="{Binding Photos}" IsCoverMaskEnabled="False" />
<atom:ImageGroupPreviewer ItemsSource="{Binding Photos}" IsCoverMaskEnabled="False" />
```

**C · 共享 CoverMaskVisibility 枚举。** 在基类公开 ImageCoverMaskVisibility 类型的 CoverMaskVisibility。Auto 默认，策略同 B 的 true。Never 同 false。Always 在每个封面上持续显示遮罩。参照 [WindowTitleBarLogoVisibility](../../../src/AtomUI.Desktop.Controls/WindowTitleBar/WindowTitleBarLogoVisibility.cs) 的 Auto、Always、Never 设计，适合需要在无悬停的触控设备常显预览提示的页面。多一个公开类型，布尔数据源需要转换，且组图没有默认文字，Always 会同时压暗全部缩略图。

```xml
<atom:ImagePreviewer ItemsSource="{Binding Photos}" CoverMaskVisibility="Never" />
<atom:ImageGroupPreviewer ItemsSource="{Binding Photos}" CoverMaskVisibility="Never" />
```

**实测。** 本地 /Users/chinboy/Projects/ReferenceProjects/ant-design dfe2d557a8 的 components/image/style/index.ts 在 hover 和 focus-visible 显示 cover，/Users/chinboy/Projects/ReferenceProjects/Avalonia 12.2.1（f82550b9c）的 ScrollBarVisibility 区分策略和运行状态。两个版本的外部 AXAML、Avalonia Headless 和 Skia 实测，90 × 70 的封面使用 32 × 30 图片，Uniform 的图像矩形从 x=8 开始，宽约 74.67。遮罩覆盖整个封面，原有祖先均无可命中背景，没有额外布局裁剪或变换。当前单封面隐藏遮罩后 x=1.8、45、88.2 中只有中心命中并打开，重新启用后边缘可点击。组图用专用样式设置 IsVisible=false 时也复现。单封面只增加透明背景后，三个点均能打开。组图只改用专用样式下的 Opacity=0 后三个点均能打开正确图片。验证了几何原因，正式实现应独立保留命中层，不能依赖隐形的交互内容。另观察到仅设宿主 IsMotionEnabled=false 时内部封面仍可为 true，关闭主题动效后再次验证了各静止状态。

B、C 在临时派生类和编译型 AXAML 上使用生成的 ImagePreviewerCoverStyle、ImageGroupPreviewerCoverStyle 验证。默认悬停第 2 项时三项遮罩透明度为 0/1/0，关闭后为 0/0/0，追加项仍为 0。C 切到 Always 后四项均为 1。两案恢复后，组图换源及键盘焦点下当前项变化均能单独切换目标，越界时提示最后一项，Enter 打开同一项。关闭时单封面可通过 Enter 打开。原型以透明度验证显示和命中，尚未将公开属性移至正式基类，未验证独立命中层、隐藏自定义内容、触控、动效全程及加载和失败组合。临时工程已清理。

**已确认 B，已实施、已验证，已提交。** 用一个可绑定的布尔值表达是否启用交互提示。按 B 和三案共同要求执行，不新增常显枚举。

### 187-T ImagePreviewItem 和 ImageSwitchMode 的归属

**实际差异。** v6.3.5 到 782406455 的改动是删除桌面程序集里的 ImagePreviewTypeForwards.cs。两版的 [ImagePreviewItem](../../../src/AtomUI.Controls/ImagePreview/ImagePreviewItem.cs) 和 [ImageSwitchMode](../../../src/AtomUI.Controls/ImagePreview/ImageSwitchMode.cs) 都定义在 AtomUI.Controls.dll，CLR 命名空间均为 AtomUI.Desktop.Controls。旧桌面程序集有两条 TypeForwardedTo，当前没有。[.NET 类型转发](https://learn.microsoft.com/en-us/dotnet/standard/assembly/type-forwarding) 只解决原程序集对既有完整类型名的解析。本轮不为历史二进制恢复转发，也不引入两套等价公开类型。

**调用方。** 桌面预览器、预览事件、标题解析、Upload 与 Gallery 使用两个类型中的一个或两个。移动端仓库 /Users/chinboy/Projects/dotnet/AtomUI.Mobile（45cc82d）的 ImageViewer 和 ImageUploader 引用 AtomUI.Controls，使用 Desktop 命名空间或别名。ImageViewerSurface 复用公共控件程序集里的内部预览条目、显示跟踪和变换。AtomUI.Controls.Shared 中的 [ImageSource](../../../src/AtomUI.Controls.Shared/ImageLoading/ImageSource.cs)、[ImageRequestOptions](../../../src/AtomUI.Controls.Shared/ImageLoading/ImageRequestOptions.cs) 已位于 AtomUI.Controls 命名空间。当前[依赖图](../../architecture/foundations/dependency-graph.md)把 Previewer item/entry 列入桌面层，与实际程序集归属不符，实施时按最终决定校正。

**场景。** 桌面和移动共用同一份照片列表与切换策略。模型项目需要从 ImageSource 创建条目，视图通过普通 ImageSwitchMode 属性值和显式类型标记两种方式使用。三案均保留类型名、构造函数、记录属性、枚举值 Immediate=0 与 WaitForLoaded=1。桌面 ImagePreviewer、ImageGroupPreviewer 和事件等宿主契约保留在桌面层。

**A · 保留现有命名空间，补充 AXAML 映射。** 类型仍在 AtomUI.Controls.dll 的 AtomUI.Desktop.Controls。由该程序集追加 XmlnsDefinition 将这个 CLR 命名空间映射到 https://atomui.net。与现有 ButtonColor 等类型的名称组织一致。好处是桌面使用方只引用预览项与控件时可用同一命名空间。缺点是移动端和共享模型仍需导入 Desktop 名称。该映射覆盖此程序集在该命名空间下的其他公开类型，需核对它们与桌面包保留的转发记录。

```csharp
using AtomUI.Controls;
using AtomUI.Desktop.Controls;

var item = new ImagePreviewItem(ImageSource.Parse("avares://Sample/cover.png"));
var mode = ImageSwitchMode.WaitForLoaded;
```

**B · 保留 AtomUI.Controls.dll，两个公开类型的命名空间改为 AtomUI.Controls。** 同一预览功能的公开模型及显示逻辑由同一程序集提供。[AtomUI.Controls 的 AXAML 映射](../../../src/AtomUI.Controls/Properties/AssemblyInfo.cs) 已包含目标命名空间。调用者只需下面一个 using 即可引用图源与预览类型。若共享模型只依赖 AtomUI.Controls.Shared，仍需引入 AtomUI.Controls 及其图标和 SVG 等依赖。适合希望预览契约与运行时放在同一包的工程。

```csharp
using AtomUI.Controls;

var item = new ImagePreviewItem(ImageSource.Parse("avares://Sample/cover.png"));
var mode = ImageSwitchMode.WaitForLoaded;
```

**C · 共享契约放在 AtomUI.Controls.Shared.dll，命名空间为 AtomUI.Controls。** 仅下移两个公开类型，放在独立的 ImagePreview 目录。共享模型不再需要依赖上层控件包。参考 [InputControlStyleVariant](../../../src/AtomUI.Controls.Shared/InputControlStyleVariant.cs) 的组织方式和 [Shared 的 AXAML 映射](../../../src/AtomUI.Controls.Shared/Properties/AssemblyInfo.cs)。已有的 [ImagePreviewEntry](../../../src/AtomUI.Controls/ImagePreview/ImagePreviewEntry.cs)、[ImagePreviewDisplayTracker](../../../src/AtomUI.Controls/ImagePreview/ImagePreviewDisplayTracker.cs)、变换、缓存租约和交互逻辑不因此下移。代价是同一功能的类型分布于两个包，需要约束契约不得反向依赖控件。Shared 仍依赖 Avalonia 与 AtomUI.Core。桌面与移动应用本身仍需其各自的控件包。

```csharp
using AtomUI.Controls;

var item = new ImagePreviewItem(ImageSource.Parse("avares://Sample/cover.png"));
var mode = ImageSwitchMode.WaitForLoaded;
```

**验证。** 以 6.3.5 本地 NuGet 程序集（包元数据提交 3d1a78e4d）和当前 .NET 10 程序集加载外部消费者。两版消费者编译出的 AtomUI 引用均为 Controls 与 Controls.Shared。通过 AtomUI.Desktop.Controls.dll 查找两个类型，旧版返回实际类型，当前均为 null。Avalonia 12.2.1 的外部 AXAML 用 `xmlns:atom="https://atomui.net"` 时，旧版可编译，当前 `{x:Type atom:ImagePreviewItem}` 和 `{x:Static atom:ImageSwitchMode.WaitForLoaded}` 单独编译均报 AVLN2000。显式 using:AtomUI.Desktop.Controls 或指定 CLR 命名空间与实际程序集可以编译。普通 `ImageSwitchMode="WaitForLoaded"` 和 ItemsSource 编译绑定仍通过。

[.NET 命名规范](https://learn.microsoft.com/en-us/dotnet/standard/design-guidelines/names-of-assemblies-and-dlls) 允许命名空间跨程序集。[Avalonia XAML 命名空间](https://docs.avaloniaui.net/docs/xaml/namespaces) 可以将多个 CLR 命名空间汇入相同 XML URI。本地 /Users/chinboy/Projects/ReferenceProjects/Avalonia 12.2.1（f82550b9c）的 Avalonia.Base 和 Avalonia.Controls 分别为 Avalonia.Controls 声明同一 URI 的映射。

在临时目录用真实预览类型与内部逻辑源码、相应程序集 AXAML 映射构建三个精简原型。C 以 Shared 源码和已有生成文件编译，B、A 复用现有 Shared。三者的外部模型均可创建预览项并读取 WaitForLoaded。只给消费者提供 Shared 及其基础依赖时，只有 C 通过。三案的 x:Type、x:Static 与以 ImagePreviewItem 为 x:DataType 的 Title 编译绑定均通过。下例展示数据模板用法。临时工程已清理。未构建完整候选 NuGet、桌面发布、移动应用或 NativeAOT，也未改动其他仓库。

```xml
<DataTemplate x:DataType="atom:ImagePreviewItem">
    <TextBlock Text="{Binding Title}" />
</DataTemplate>
```

**已确认 C，已实施、已验证，已提交。** 共享模型与图源可依赖同一层，上层保留控件和预览行为。只下移 ImagePreviewItem 与 ImageSwitchMode，不增加转发或同义类型。实施时同步核对桌面引用、显式 AXAML 类型、Gallery、性能工具和移动消费者，内部类型与程序集限定名按实际变动核对，不扩展为全库命名空间迁移。

### 188 Statistic 数字格式与显示内容

**场景。** 余额绑定到 Value，保留两位小数，校验期间显示“核对中”。后台仍在更新数字。清除临时内容后应立即显示最新数值，不能修改业务绑定。定制模板时应能复用内置格式，避免应用自行重复处理文化、分隔符和舍入。本项只决定数字选项的归属和内容的输入输出，Formatter 的样式能力留到 189。

**两版差异与三案共同建议。** v6.3.5 把 Precision、GroupSeparator、DecimalSeparator 注册在 AbstractStatistic，TimerStatistic 也继承了这三个未参与时长格式化的属性。StatisticCountUp 另有三个独立注册。当前 [Statistic](../../../src/AtomUI.Desktop.Controls/Statistic/Statistic.cs) 注册，[StatisticCountUp](../../../src/AtomUI.Desktop.Controls/Statistic/StatisticCountUp.cs) 经 AddOwner 复用同一组属性，保留此设计。[TimerStatistic](../../../src/AtomUI.Desktop.Controls/Statistic/TimerStatistic.cs) 的时长使用 Format，原数字属性不承担时长格式化职责，不恢复。原来以基类为目标的数字样式改用具体控件，计数器仍独立设置。注册属性相同不代表嵌套时继承父级配置。

沿用 [StatisticUtils](../../../src/AtomUI.Desktop.Controls/Statistic/StatisticUtils.cs) 的数字处理。Precision 默认 0，范围 0～99。GroupSeparator 默认逗号，空串关闭分组。DecimalSeparator 默认句点且不能为空。按原数字类型的 [.NET 数字格式](https://learn.microsoft.com/en-us/dotnet/standard/base-types/standard-numeric-format-strings) 处理。数字字符串按固定文化十进制解析，普通文本保留。对照 [Ant Design Statistic](https://ant.design/components/statistic/) 的三个选项，保留 AtomUI 自身的舍入规则。

三个方案均保留 object? Value 作为业务输入、继承的 Content 作为外部覆盖。Content 只要不为 null 就优先显示，空字符串是有意留空。Content 为 null 时，有 Formatter 则使用其返回值，包括 null，否则内置格式化 Value。生成值不写回 Content 或绑定源。嵌套计数器继承页面数据上下文。以下为共同调用方式。

```xml
<atom:Statistic Header="余额" Value="{Binding Balance}" Precision="2"
                Content="{Binding OverrideContent}" />
```

**A · 保持内部计算结果。** 默认主题把有效内容交给 [ContentTemplate](https://docs.avaloniaui.net/controls/data-display/contentcontrol)，可以为数字字符串和状态文本定制显示。无需新增属性。若仅改局部外观也可使用 StatisticValueStyle。代价是外部 ControlTemplate 无法通过公开契约直接读取最终内容。直接读取 Content 在默认数值模式下得到 null，读取 Value 则取到原始值。

```xml
<atom:Statistic Value="{Binding Balance}" Precision="2" Content="{Binding OverrideContent}">
    <atom:Statistic.ContentTemplate>
        <DataTemplate x:DataType="x:String">
            <TextBlock Text="{Binding}" FontWeight="Bold" />
        </DataTemplate>
    </atom:Statistic.ContentTemplate>
</atom:Statistic>
```

**B · 公开只读 object? EffectiveContent。** 直接公开现有的注册字段及 getter，保持 [Avalonia 只读 DirectProperty](https://docs.avaloniaui.net/docs/custom-controls/defining-properties) 和变更通知，不创建第二份状态。外部模板消费与 [默认主题](../../../src/AtomUI.Desktop.Controls/Statistic/Themes/StatisticTheme.axaml) 相同的内容。覆盖期间不额外计算文字，解除覆盖时按最新值与选项计算一次。输出是交给内容呈现器的对象，可以是控件，不承诺为文本或最终像素。不得把同一控件实例同时挂到两个视觉父级。用户只替换中央内容区域时可沿用 A 的 ContentTemplate。以下代码是完整模板内的数值区域片段。

```xml
<ContentPresenter Content="{TemplateBinding EffectiveContent}"
                  ContentTemplate="{TemplateBinding ContentTemplate}" />
```

**C · 公开只读 string? FormattedValue。** 提供 Value 格式化后的独立文本，类似已有的 StatisticCountUp.FormattedValue 内部状态。Content 覆盖数值时仍持续更新 FormattedValue。适合需要同时显示状态和最新格式化金额的界面。代价是即使被覆盖也要维护格式化结果，包括执行自定义委托；从头写模板时还需根据 Content 是否为 null 选择呈现分支。

```xml
<StackPanel>
    <atom:Statistic x:Name="BalanceView" Value="{Binding Balance}"
                    Precision="2" Content="{Binding OverrideContent}" />
    <TextBlock Text="{Binding #BalanceView.FormattedValue}" />
</StackPanel>
```

**正式版本验证。** 在 v6.3.5 NuGet 和当前 .NET 10 程序集的外部 AXAML 中用 Avalonia 12.2.1 Headless、de-DE、双向 Content 绑定验证。初始 12345.67m 在旧版向绑定源回写一次，当前零次。123456789.12m 在旧版显示 123,456,792.00，当前显示 123,456,789.12。字面量 "12345.67" 从旧版的 1,234,567.00 修正为 12,345.67。覆盖后把业务值换成 98765.43m，精度改为 1、分组为空格、小数点为逗号。清空覆盖后旧版留空，当前立即显示 98 765,4。嵌套计数器绑定的目标值在旧版因上下文被替换为 Statistic 而变成 0，当前为页面模型的 78.9。当前三项注册属性在两种数字控件间均为同一对象。禁用主题动画后，样式、局部精度覆盖与清值时两者都依次显示 12 345,67、12 345,7、12 345,67。

外部模板对当前内部 EffectiveContent 使用 TemplateBinding，编译通过，实例化时抛 FieldAccessException。直接绑定 Value 时忽略自定义覆盖且没有内置数字格式。A 使用字符串数据模板时可接收生成文字与状态文字，传入 TextBlock 时不匹配的模板会使内容显示为类型名，移除该模板后显示原控件。不能把字符串模板视为通用视觉模板。

**原型验证。** 本地 /Users/chinboy/Projects/ReferenceProjects/Avalonia 12.2.1（f82550b9c）的 ProgressBar.Percentage 与 ContentPresenter.CreateChild 分别提供计算属性和模板选择依据。[.NET 数字格式](https://learn.microsoft.com/en-us/dotnet/standard/base-types/standard-numeric-format-strings) 与本地 /Users/chinboy/Projects/ReferenceProjects/ant-design dfe2d557a8 的 components/statistic/Number.tsx 不采用完全相同的精度算法。临时库使用实际 Statistic 与 StatisticUtils 源码构建 B、C，另一个程序集编译 AXAML 并运行。两案的只读注册、模板读取、绑定通知与不回写均通过。覆盖期间连续更新 10 次，B 委托新增调用 0 次，恢复时 1 次；C 期间调用 10 次，恢复时 0 次。用同一个 TextBlock 作为两控件的内容会触发视觉父级冲突，使用各自实例后能正常呈现和释放。临时文件已清理。正式主题重套、完整 RTL、其他设计语言与 NativeAOT 尚未验证。

**已确认 B，已实施、已验证，已提交。** 公开现有 EffectiveContent 和注册字段，恢复外部读取呈现内容的能力，保持业务输入与自定义内容隔离。按三案共同约束执行，不另增 FormattedValue。

### 189 Statistic 和 TimerStatistic 的格式化委托

**场景。** 页面要复用一套样式。金额未提供时显示“—”，其他数值按各实例的精度和分隔符显示。倒计时归零时显示“已结束”，其他时间沿用各实例 Format 和未设置 Format 时的内置规则。以下计时委托只应用到倒计时样式，不把经过时长为零一概解释为倒计时完成。

**变化与三案共识。** v6.3.5 的 Statistic.Formatter 是普通 CLR 属性，TimerStatistic.Formatter 是公开字段。当前 [Statistic](../../../src/AtomUI.Desktop.Controls/Statistic/Statistic.cs) 和 [TimerStatistic](../../../src/AtomUI.Desktop.Controls/Statistic/TimerStatistic.cs) 都已注册为 StyledProperty。按 [Avalonia 属性优先级](https://docs.avaloniaui.net/docs/properties/value-precedence) 支持实例、绑定和样式，保持 Formatter 名称。所有方案都保留该能力和 188 的显示优先级。Formatter 为空时恢复内置格式，委托返回 null 时明确留空。Content 覆盖期间跳过 Statistic 格式化，解除后只计算最新值。计时格式化输入是剩余或经过时长，不是目标 DateTime。无目标不调用，隐藏期间可推迟到可见时，已结束时仍能重算零值。替换委托不重设目标、方向和完成状态。不在本项改变自动刷新频率。

三案都能在样式中引用静态委托属性或字段，也可将 Formatter 绑定到 ViewModel 对应类型的委托属性。以下样式配合各案的 Formats.Countdown 使用。

```xml
<Style Selector="atom|TimerStatistic.countdown">
    <Setter Property="Formatter" Value="{x:Static local:Formats.Countdown}" />
</Style>
```

**A · 保留当前委托。** 数值使用 Func<Statistic, object?, string?>，计时使用 Func<TimeSpan, string?>。只需时长时最简，适合完全接管文本的场景。[Ant Design Statistic](https://ant.design/components/statistic/) 也由 formatter 替换内置呈现。下例适用于固定的分钟和秒格式。按不同实例的 Format 显示时需分别提供回调或捕获控件实例。金额格式化也需要应用自己处理数字字符串、精度与分隔符，直接 ToString 不复用内置规则。

```csharp
public static Func<TimeSpan, string?> Countdown { get; } =
    t => t == TimeSpan.Zero ? "已结束" : t.ToString(@"mm\:ss");
```

**B · 统一传入宿主与值，宿主提供内置格式化方法。** 保留 Statistic 委托，TimerStatistic 改为 Func<TimerStatistic, TimeSpan, string?>。分别提供公开 FormatDefault(object? value) 和 FormatDefault(TimeSpan duration)，直接调用内置逻辑，不调用 Formatter。样式可在多个实例之间共享同一委托，不需要捕获实例，外部 C# 也能主动格式化给定值。代价是每次都要传递值，允许误传与当前项无关的数据，简单的时长回调也要写两个参数。

```csharp
public static Func<Statistic, object?, string?> Amount { get; } =
    (owner, value) => owner.FormatDefault(value) ?? "—";

public static Func<TimerStatistic, TimeSpan, string?> Countdown { get; } =
    (owner, duration) => duration == TimeSpan.Zero ? "已结束" : owner.FormatDefault(duration);
```

**C · 单参数只读格式化上下文。** Formatter 分别使用 Func<StatisticFormatContext, string?> 和 Func<TimerStatisticFormatContext, string?>。两个 readonly struct 仅供本次格式化使用，前者提供 Owner、Value、FormatDefault()，后者提供 Owner、Duration、FormatDefault()。沿用 [ImagePreviewTitleResolveContext](../../../src/AtomUI.Desktop.Controls/ImagePreviewer/ImagePreviewTitleResolver.cs) 这种按回调职责组织输入的方式。FormatDefault() 按需使用当前控件内置格式，不递归、不回写、不触发额外通知。原回调可以用 ctx => previous(ctx.Owner, ctx.Value) 或 ctx => previous(ctx.Duration) 完整承接。返回 null 与请求默认格式始终可区分。代价是引入两个公开值类型，已有的纯时长方法要通过 lambda 适配；不能在回调外拿一个任意值直接调用宿主的格式化方法。

```csharp
public static Func<StatisticFormatContext, string?> Amount { get; } =
    ctx => ctx.FormatDefault() ?? "—";

public static Func<TimerStatisticFormatContext, string?> Countdown { get; } =
    ctx => ctx.Duration == TimeSpan.Zero ? "已结束" : ctx.FormatDefault();
```

**证据。** 本地 /Users/chinboy/Projects/ReferenceProjects/Avalonia 12.2.1（f82550b9c）的 AutoCompleteBox.AsyncPopulator、FuncControlTemplate、ValueStore.ClearValue，以及 /Users/chinboy/Projects/ReferenceProjects/ant-design dfe2d557a8 的 components/statistic/Number.tsx 和 Timer.tsx。用外部 AXAML 与 Avalonia Headless 分别加载 v6.3.5 与当前 .NET 10 程序集。旧版两种 Formatter 用 Setter 分别报 AVLN3000、AVLN2000，设置或替换委托后未随即重算。当前版两个 Setter 均可用，x:Static 直接指向方法名报 AVLN2000，指向静态委托属性成功。显式赋 null 或局部绑定发出 null 时使用内置格式，清除普通局部值后恢复样式。已有本地绑定时，ClearValue 只使样式暂时生效，后续绑定发值仍会覆盖。释放绑定后样式持续生效。固定格式的 A 委托在 Format 从分钟秒改为时分秒后仍只显示分钟秒。直接使用 TimeSpan.ToString(null) 对 25 小时时长产生带天数的文本，也不等于内置总小时规则。

B、C 在临时项目中使用 Statistic、StatisticUtils、TimerStatistic、可见性跟踪的实际源码，按候选改写签名和默认格式入口，编译样式并核对输出属性与 AXAML 绑定。两者均能让一个计时委托分别采用 mm:ss 和 hh:mm:ss，清空 Format 后恢复总小时 25:10:00。金额 12345.67m 在自定义分隔符下为“12 345,67”，空值为“—”，字面量 "1234.50" 显示“1 234,50”。Content 覆盖时更改输入不调用 C 的委托，解除后显示“3 546,7”。倒计时归零后重新应用样式都显示“已结束”，CountdownFinished 仍只有一次。临时项目已清理，未改动产品。原型没有验证正式主题全部组合、AOT 和高频分配成本。正式默认格式入口应提取和复用既有逻辑及格式缓存，不复制算法。

**已确认 C，已实施、已验证，已提交。** 同一静态委托能跨控件实例复用，调用者只写需要修改的分支，默认格式不需要增加宿主公开操作。按 C 与三案共识实施，保留 188 的内容优先级和只读输出。

### 190 TimerStatistic 刷新间隔

**场景。** 倒计时默认按显示需求刷新。页面可为同一批计时器设置 250 毫秒的样式，个别实例可显式回到自动模式。切换间隔不改变目标或重新触发完成事件。Value 为目标时刻，RefreshInterval 表示两次刷新之间的等待时间。189 已确认的 TimerStatisticFormatContext 继续适用。

**实际变化。** v6.3.5 的 RefreshDuration 默认 10 毫秒，无注册级校验，修改间隔时重建计时器。当前 [TimerStatistic](../../../src/AtomUI.Desktop.Controls/Statistic/TimerStatistic.cs) 默认 TimeSpan.Zero（自动），固定值为 1～2,147,483,647 毫秒，调度时向上取整。常规显示按秒变化，带分秒、标准格式或 Formatter 使用 10 毫秒。显式间隔优先，倒计时最后一次等待受剩余时间限制。当前代码对 UTC 和本地目标使用对应时钟。以下各案共用现有可见性和倒计时完成契约。

**A · 保留 TimeSpan RefreshDuration，零表示自动。** 不设置时自动。下例使用完整时长，显式切回自动可写 RefreshDuration="00:00:00" 或赋 TimeSpan.Zero。优点是现有 TimeSpan 绑定直接可用，适合始终用完整时长表达式的项目。代价是 Duration 容易理解成整个计时过程，零的含义要查文档，AXAML 纯数字存在单位歧义。原生 [DispatcherTimer.Interval](https://docs.avaloniaui.net/api/avalonia/threading/dispatchertimer) 的零值与此处的自动刷新语义不同。

```xml
<atom:TimerStatistic Value="{Binding Deadline}" RefreshDuration="00:00:00.250" />
```

**B · TimeSpan? RefreshInterval，null 表示自动。** 正的固定时长沿用当前范围和取整规则，零无效。可绑定可空时长。C# 的 TimeSpan.FromMilliseconds(250) 明确表示单位，符合 [DispatcherTimer](https://docs.avaloniaui.net/api/avalonia/threading/dispatchertimer) 的间隔概念，也与 [Upload.SuccessAutoRemoveDelay](../../../src/AtomUI.Desktop.Controls/Upload/Upload.cs) 的可空时长形态一致。代价是完整 AXAML 写法较长，纯数字解析仍有歧义。

```xml
<atom:TimerStatistic Value="{Binding Deadline}" RefreshInterval="00:00:00.250" />
<atom:TimerStatistic Value="{Binding Deadline}" RefreshInterval="{x:Null}" />
```

**C · int? RefreshInterval，单位毫秒，null 表示自动。** 1～int.MaxValue 表示固定毫秒数，0 与负数无效。参照 [Avalonia RepeatButton.Interval](https://docs.avaloniaui.net/api/avalonia/controls/repeatbutton) 和 155 的整数毫秒约定。AXAML、C#、样式与数值绑定使用同一单位。优点是 250 的含义唯一，且可直接绑定设置面板的整数。代价是属性本身没有单位后缀，须在 API 提示和示例中注明毫秒。现有 TimeSpan 数据源要转换，原先的有效分数毫秒可在通过范围检查后用 (int)Math.Ceiling(interval.TotalMilliseconds) 保持调度效果。

```xml
<atom:TimerStatistic Value="{Binding Deadline}" RefreshInterval="250" />
<atom:TimerStatistic Value="{Binding Deadline}" RefreshInterval="{x:Null}" />
```

**D · 专用 TimerRefreshInterval 值类型。** 默认 Auto，接受带单位的 250ms、0.25s，拒绝无单位数字。C# 可从 TimeSpan 隐式构造，固定时长应用现有范围和取整规则。参考 [WPF Duration.Automatic](https://learn.microsoft.com/en-us/dotnet/api/system.windows.duration.automatic) 显式表达自动值，以及 Avalonia IterationCount 的解析方式。AXAML 最能说明意图。代价是新增类型及解析、校验、转换和测试职责。原型中的 C# 隐式转换不自动适用于 TimeSpan 来源的编译绑定，需要转换器或直接绑定专用类型。

```xml
<atom:TimerStatistic Value="{Binding Deadline}" RefreshInterval="250ms" />
<atom:TimerStatistic Value="{Binding Deadline}" RefreshInterval="Auto" />
```

**共同调度建议。** 未设置时遵守样式，样式也未提供时才采用自动。显式自动值可覆盖样式，清除局部字面值后重新采用样式。保留从绝对时间重算、隐藏暂停、恢复时补算、卸载释放和完成只通知一次。修改间隔、Format 或 Formatter 不重设方向或目标。倒计时的最后一次调度不超过剩余时长向上取整到毫秒，实际派发可能受 UI 线程阻塞影响。禁止把 0 当作暂停。无论哪一案，自动模式都应识别 [.NET TimeSpan 真正的小数秒格式](https://learn.microsoft.com/en-us/dotnet/standard/base-types/custom-timespan-format-strings)，跳过引号内与转义的 f、F。默认与整秒显示对齐秒边界，一位小数对齐 100 毫秒边界，两位及以上、包含小数的标准时长格式和任意格式化回调按约 10 毫秒粒度。不能推断任意回调的精度，固定间隔可控制调用频率。原有计时数字不在本项改变舍入或截断规则。

**验证。** 本地 /Users/chinboy/Projects/ReferenceProjects/Avalonia 12.2.1（f82550b9c）的 AvaloniaXamlIlLanguageParseIntrinsics 先按不变文化 TimeSpan.TryParse 解析，失败后才尝试纯数字秒数；DispatcherTimer 以整数毫秒设置到期点。外部编译 AXAML 实测当前 RefreshDuration="1" 为 86,400,000 毫秒，"0.25" 为 250 毫秒，"250" 被解析为 250 天并在控件赋值时超出上限。B 的 "1" 仍为一天。对照本地 /Users/chinboy/Projects/ReferenceProjects/ant-design dfe2d557a8 的 statistic/Timer.tsx，其周期固定为 1000/60 毫秒，和 AtomUI 一样从当前时间与目标计算差值。

两版 .NET 10 Headless 实测，剩余约 85 毫秒、固定 250 毫秒时，旧版首个间隔为 250 毫秒，约 255 毫秒时通知，当前版首个间隔约 85 毫秒，约 89 毫秒时通知。仅为当次观测，不是精度保证。旧版结束后改间隔会重启计时器，当前保持结束。当前显式 100.2 毫秒调度为 101 毫秒。当前 ss' left' 及 ss\F 含字面量，仍被错误识别为小数格式。当前有自定义回调时约 145 毫秒观测到 14 次调用，隐藏期间 0 次。

B、C、D 使用 TimerStatistic 源码及 189 的上下文原型，验证 AXAML、样式覆盖和清除、绑定从 250 到 105 再到自动、零值拒绝、短倒计时与完成后重设。三者各触发一次完成。D 的 250ms 和 0.25s 均为 250 毫秒；裸数字在加载视图时报 FormatException。C 的调度原型将引号内和转义的 f/F 识别为字面量。约 4.345 秒时，单个 f 的正计时和倒计时下一次分别等待约 55、45 毫秒。另测隐藏超时后恢复、切换 50 至 600 毫秒且剩余约 194 毫秒，均未更改目标或重复完成。临时工程已清除，正式控件、完整格式语法、长时间调度和 NativeAOT 未实施或验证。

**已确认 C，已实施、已验证，已提交。** 计时控件在 AXAML 中直接配置整数毫秒，保持一个可设置样式的属性，无需特殊的零值或自定义类型。执行 C 和共同调度规则，零与负数无效，清除局部值恢复样式，显式 null 覆盖样式并进入自动模式。

### 191 ProgressBar 底轨画刷与厚度

**场景。** 直线、分步、圆环和仪表盘使用同一套画刷与厚度。底轨从页面的 Color? Accent 取得，进度为蓝色，厚度 12 个逻辑像素。分步条每段长 20，切换横纵方向时保持该长度。可临时使用渐变，取消后恢复最新颜色或主题。192 单独讨论逐步画刷集合，193 单独讨论只读计算值和扩展点。

**现状。** v6.3.5 已有 GrooveBrush、StrokeBrush、IndicatorThickness。TrailColor 非空时写入 GrooveBrush，清空 TrailColor 还会清除其他来源的局部 GrooveBrush。ChunkHeight 与 IndicatorThickness 互相赋值。当前 [AbstractProgressBar](../../../src/AtomUI.Controls/ProgressBar/AbstractProgressBar.cs) 已移除 TrailColor，[分步基类](../../../src/AtomUI.Controls/ProgressBar/AbstractGeneralStepsProgressBar.cs) 已移除 ChunkHeight。旧的高度入口与公共厚度职责重合。旧颜色入口还能直接接受 Color? 绑定，不能只凭 AXAML 颜色字面量可用就断定等价。

[语义部件](../../../src/AtomUI.Desktop.Controls/ProgressBar/ProgressBar.SemanticParts.cs) 中 rail 是底轨，track 是完成段，indicator 是百分比或状态图标。分步条对每段使用 track。当前 IndicatorThickness 控制底轨、填充和成功段的共同厚度，未控制百分比容器。ChunkWidth 表达沿进度方向的长度，竖排时实际为高度。主题的 RemainingColor 和禁用配色控制默认底轨。保留 StrokeBrush 和 SuccessStrokeBrush 的职责、不改语义部件名、不将 Foreground 改为进度画刷，后者已有标签配色职责。

**A · 保持 GrooveBrush、IndicatorThickness、ChunkWidth。** [Qt QStyle](https://doc.qt.io/qt-6/qstyle.html) 区分 ProgressBarGroove、Contents 与 Label，槽的概念有明确先例。现有单画刷直接接受纯色字面量、渐变和 IBrush 绑定。若来源是 Color?，在资源中声明 Avalonia 的 ColorToBrushConverter，以下各例中 ToBrush 指该资源。缺点是三个名称与项目语义部件或纵向含义不一致。转换器遇到 null 会令当前版底轨不着色，清除局部值后才恢复主题。

```xml
<atom:StepsProgressBar Value="50" Steps="4" ChunkWidth="20" IndicatorThickness="12"
                       GrooveBrush="{Binding Accent, Converter={StaticResource ToBrush}}"
                       StrokeBrush="#005BCC" />
```

**B · 只提供 RailBrush，配合 StrokeThickness、StepLength。** 将 GrooveBrush 改为 IBrush? RailBrush，IndicatorThickness 改为 double StrokeThickness，分步条的 ChunkWidth 改为 double StepLength。对应注册字段同步改名。默认 RailBrush 为 null 时从主题取得实际底轨画刷，显式透明画刷表示不着色。与 [Ant Design Progress 的 railColor 和 strokeColor](https://ant.design/components/progress/)、171 的 RailBrush、[Avalonia Shape.StrokeThickness](https://docs.avaloniaui.net/api/avalonia/controls/shapes/shape) 和已有 EffectiveStrokeThickness 对齐。AtomUI 仍使用逻辑像素。单项配置没有优先级冲突，使用画刷类型的模型最直接。Color? 绑定须转换为画刷，要临时切换渐变并恢复原色时由调用方切换来源。

```xml
<atom:StepsProgressBar Value="50" Steps="4" StepLength="20" StrokeThickness="12"
                       RailBrush="{Binding Accent, Converter={StaticResource ToBrush}}"
                       StrokeBrush="#005BCC" />
```

**C · 保留独立颜色绑定，统一底轨输出。** 沿用 B 的命名和厚度设计，另提供 Color? RailColor，承接旧 TrailColor 的有效职责。RailBrush 和 RailColor 均为可绑定的 StyledProperty，默认 null。非空 RailBrush 优先，其次是非空 RailColor 生成的纯色画刷，最后使用主题。两者独立保留，不能在属性变化时互相 SetValue 或 ClearValue。显式透明颜色和透明画刷都是有效配置。业务端可直接绑定颜色、样式或页面可临时提供渐变。代价是多一个入口，若样式给 RailBrush 提供非空值，单独给 RailColor 赋值不能覆盖它。

```xml
<atom:StepsProgressBar Value="50" Steps="4" StepLength="20" StrokeThickness="12"
                       RailColor="{Binding Accent}" RailBrush="{Binding RailOverride}"
                       StrokeBrush="#005BCC" />
```

**实现边界。** B、C 保留单一有效画刷供 [直线](../../../src/AtomUI.Controls/ProgressBar/AbstractGeneralProgressBar.cs)、[分步面板](../../../src/AtomUI.Controls/ProgressBar/StepsProgressPanel.cs)、[圆弧](../../../src/AtomUI.Controls/ProgressBar/AbstractCircleProgress.cs)、内嵌文字对比度计算和模板消费。主题默认值单独提供，不可压住 RailColor。保留主题状态、样式、动画和可变画刷跟踪。优先使用 ControlTheme 声明可等价表达的绑定。保持 NaN 自动尺寸、非负有限值校验和现有形状最小值，分步长度仍遵循尺寸档及最小长度。清理共享基类、各派生类、注册字段、主题、Upload、文档、Gallery 等引用。移动仓库 /Users/chinboy/Projects/dotnet/AtomUI.Mobile（45cc82d）中 ProgressBar 和 ProgressCircle 使用相同基类，ProgressCircle 还存在内部 RailBrush => GrooveBrush，需核对同名遮蔽和主题消费。此项不变更逐步画刷集合的可写性或公开计算属性的访问级别。

**验证。** 本地 /Users/chinboy/Projects/ReferenceProjects 下核对 ant-design dfe2d557a8 的 components/progress/Line.tsx、qtbase 4adcacbd033 的 qcommonstyle.cpp、Avalonia 12.2.1（f82550b9c）的 ProgressBar.xaml、DefaultValueConverter 与 [ColorToBrushConverter](https://docs.avaloniaui.net/api/avalonia/markup/xaml/converters/colortobrushconverter)。Avalonia Fluent 用 Background 和 Foreground 呈现底轨和进度，AtomUI 的外置百分比标签已使用 Foreground，直接照搬会混淆颜色职责。

两版外部编译 AXAML、Headless 与 Skia 中，旧版 TrailColor 的纯色和当前 GrooveBrush 的同色字面量显示一致。旧版先设橙色 TrailColor，再设紫色 GrooveBrush，清空 TrailColor 后局部紫色消失。旧版 ChunkHeight 和 IndicatorThickness 在 12、15、5 之间互相写值。当前四类控件均可显示渐变底轨。横向步骤 20 × 12，纵向 12 × 20。请求厚度为 0 时直线、分步、圆环、仪表盘实际为 0、1、3、3。普通直线请求 4 时内嵌百分比使实际厚度升至 18，隐藏后恢复 4。负值和无穷大被拒绝。当前将 Color 或 Color? 直接绑定至 GrooveBrush 均未得到有效画刷，设置转换器后可用，源为 null 时采样底轨透明。旧的 TrailColor 绑定为 null 时回退主题。

B、C 临时派生控件以编译绑定接入正式分步条和 Skia，验证了布局、动态值及合成后的画刷。B 使用转换器，C 直接绑定 Color?。渐变生效时 C 的颜色由紫转红，进度条仍显示渐变；清除画刷后显示最新的红色，再清空颜色恢复主题并随禁用状态变化。显式透明使底轨不着色。将竖向 StepLength 改为 24 后每段为 12 × 24，厚度设回 NaN 后为 8 × 24。临时工程已清理。B、C 尚未正式迁移共享基类，未验证移动端、全部主题及动画切换。

**初评建议 C。** 旧高度入口的功能由 StrokeThickness 完整承接。旧颜色入口直接绑定和空值回退的能力仍有价值，应保留并修复覆盖关系。若应用统一使用 IBrush 且希望只维护一个画刷入口，选 B。

#### 191 对称的颜色与画刷配置

**C+，复议后未选用。** 此前沿 C 的方向，每个可定制的绘制区域同时提供 Color 和 Brush。沿用 191 的 StrokeThickness、StepLength 和语义部件约定。以下为建议的完整形态，未实施。

| 范围 | 作用 | Color? | IBrush? |
|---|---|---|---|
| AbstractProgressBar | 未完成区域的底轨 | RailColor | RailBrush |
| AbstractProgressBar | 一般进度填充 | StrokeColor | StrokeBrush |
| AbstractProgressBar | SuccessThreshold 指定的成功段 | SuccessStrokeColor | SuccessStrokeBrush |
| AbstractLineProgress | 直线与分步条的百分比文本 | PercentageLabelColor | PercentageLabelBrush |

前三对由直线、分步、圆环、仪表盘共用。最后一对只整理 [AbstractLineProgress](../../../src/AtomUI.Controls/ProgressBar/AbstractLineProgress.cs) 已有的标签定制入口。当前 PercentageLabelColor 实际为 IBrush?，将其画刷职责和注册字段迁至 PercentageLabelBrush，原名改为 Color?。保留内嵌标签自动对比度和外置标签的 Foreground 回退。圆环与仪表盘不据此改动其 Foreground。分步条共用以上三段配色。逐步集合的类型、命名和可写性在 192 单独决定，沿用成功段优先于逐步配置、逐步配置优先于普通进度的规则。

```xml
<atom:ProgressBar Minimum="0" Maximum="100" Value="70" SuccessThreshold="30"
                  RailColor="#DDE4F1" StrokeColor="#1677FF" SuccessStrokeColor="#52C41A"
                  StrokeThickness="12" />
```

```xml
<atom:StepsProgressBar Value="70" SuccessThreshold="30" Steps="10"
                       StepLength="18" StrokeThickness="12"
                       RailColor="{Binding RailColor}"
                       StrokeColor="{Binding ProgressColor}"
                       StrokeBrush="{Binding ProgressGradient}"
                       SuccessStrokeColor="{Binding CompletedColor}" />
```

- 每个成员都是独立可设置样式的 StyledProperty，默认 null。先按 [Avalonia 原生优先级](https://docs.avaloniaui.net/docs/properties/value-precedence) 分别求每个属性的值，然后在每一对内部选择非空 Brush、非空 Color 生成的纯色画刷、现有主题或自动配色。两项都为空才回退。显式透明是一种有效选择，不触发回退，也不保证擦除下层已有颜色。只在需要时把颜色转换为纯色画刷并复用结果，不按帧创建。
- 不互写、不清除对方、不按属性声明顺序或最后一次写入选择。样式设置了非空 StrokeBrush 时，本地 StrokeColor 不会自动撤销它。局部 StrokeBrush="{x:Null}" 可以遮住样式画刷让颜色生效，ClearValue(StrokeBrushProperty) 会重新使用有效样式值。若样式希望允许实例用 Color 调整，优先在样式中设置 Color。跨属性比较来源存在相同值优先级变化不触发普通属性通知的问题，正式实现不通过诊断 API 猜测优先级。
- 主题状态画刷、动画和自动对比度要在内部合成后的结果上处理，不把主题默认值写成优先于用户 Color 的非空 Brush 输入。共用同一套取值规则供 AXAML 与直接绘制路径使用。颜色或画刷变化只刷新相关视觉和依赖的对比度。保留可变画刷原有的变化跟踪与替换释放。
- SuccessStrokeColor 和 SuccessStrokeBrush 只影响已定义的成功段。Value=70、SuccessThreshold=30、范围为 0～100 时，0～30 为成功段，30～70 为普通进度，70～100 为底轨。未指定阈值不因颜色设置而创建成功段。Status=Success、Exception 与自动完成按现有主题选择主进度的默认画刷，显式主进度配置仍优先。与 [Ant Design Progress](https://ant.design/components/progress/) 的 railColor、strokeColor 和 success.strokeColor 角色相对应。
- 外部编译 AXAML 和 Skia 临时原型将三对独立输入投影到实际四种进度控件。直线、分步条采样像素，圆环和仪表盘核对三条 Path 的画刷。三对均能绑定纯色并分别由渐变覆盖。保持渐变时换色没有改变画面，仅撤销主进度画刷只恢复主段最新颜色，其余两段保持渐变。清空所有配置恢复普通、异常、成功与禁用主题值。分步条使用独立逐项画刷时，成功段仍优先。透明成功段在线形上透出下面已绘的进度色，在分步上是透明格，不将两种合成结果混同。
- 另测两个线形控件的标签，颜色、渐变、更新被覆盖的颜色、撤销渐变和恢复主题均生效，内嵌标签恢复自动配色。测试还确认样式画刷搭配局部颜色时画刷优先。将颜色从样式切换成同色的局部值，再清除该值，优先级变化而普通颜色变更通知为 0。临时工程已清理，未修改产品程序集。正式共享基类、可变画刷生命周期、主题动画、移动端、设计语言切换与 NativeAOT 尚未验证。

#### 191 单画刷入口复议

**已确认 B+，已实施、已验证，已提交。** 用户提出每个区域保留一个入口，重新比较 B 与 C+。C+ 的初衷是保留 Color? 直绑和临时画刷覆盖。实测单个画刷属性也能通过样式和局部值完成覆盖与恢复，颜色资源可直接使用，普通 Color? 数据绑定仍需显式转换。C+ 需要维护四对输入，且样式画刷可能遮住局部颜色。采用统一的 IBrush? 契约表达对称性，保留初评 B 的命名和实现约束，不实施 C 或 C+。

- 沿用 B 的 RailBrush、StrokeBrush、SuccessStrokeBrush，分别控制底轨、普通进度和 SuccessThreshold 成功段。Status=Success 的主进度状态配色独立于成功段。线形和分步的 PercentageLabelColor 实际为 IBrush?，改名 PercentageLabelBrush。均为独立的 StyledProperty<IBrush?>，不增加同角色 Color 属性，也不放宽成 object。保留 StrokeThickness、StepLength 及原有几何、覆盖范围和语义部件约定。逐步集合另见 192。
- 每个画刷只由 Avalonia 决定样式和局部值优先级。没有覆盖或最终输入为 null 时，内部使用当前主题状态或标签自动对比度，保持绑定。Transparent 是显式透明，不能视为 null。清除局部字面值恢复下层样式，局部绑定仍需解除才能永久回到样式。若原色放在样式中，临时局部渐变撤销后显示样式最新值。若同一位置有两个独立业务源，则由调用方合成一个画刷，控件不保存第二份备用颜色。
- 只保留 Color 会损失渐变与其他画刷；若只用 Brush，颜色字面量、StaticResource 和 DynamicResource 的颜色资源可以直接给出。C# 的 Color 使用 new SolidColorBrush(color)。普通 Color? 属性和 IBrush? 类型不同，保留这一能力的途径为 [Avalonia ColorToBrushConverter](https://docs.avaloniaui.net/api/avalonia/markup/xaml/converters/colortobrushconverter) 或由 ViewModel 提供 IBrush?。接受 Color? 数据绑定需要转换器的取舍，逐步画刷集合也不另增颜色集合。

```xml
<atom:ProgressBar Value="70" SuccessThreshold="30" StrokeThickness="12"
                  RailBrush="#DDE4F1" StrokeBrush="{Binding ProgressBrush}"
                  SuccessStrokeBrush="#52C41A" />
```

在已有 xmlns:conv="using:Avalonia.Markup.Xaml.Converters" 的视图中注册一次转换器，原来绑定 TrailColor 的数据源可以继续提供 Color?。

```xml
<UserControl.Resources>
    <conv:ColorToBrushConverter x:Key="ToBrush" />
</UserControl.Resources>
```

```xml
<atom:ProgressBar RailBrush="{Binding Accent, Converter={StaticResource ToBrush}}" />
```

**验证。** 复用上述 Avalonia 12.2.1 和 Skia 环境。正式控件可读取颜色字面量、静态和动态 Color 资源，动态资源切换为渐变后实时生效。转换器把颜色转为纯色画刷，样式中的绑定在局部渐变覆盖期间从橙色变为红色，ClearValue 后恢复红色。[Avalonia 属性优先级](https://docs.avaloniaui.net/docs/properties/value-precedence) 可处理这一场景。当前正式控件收到空绑定时仍会失去主题色，因此 B+ 必须补上空值回退。单画刷临时宿主用四个独立 Brush 输入驱动现有控件，并在内部模拟主题回退。直线、分步的像素和圆环、仪表盘的三段画刷均能在清除渐变后恢复最新值；空值恢复普通及异常主题配色，后续绑定再次生效，显式透明未触发回退。百分比文字恢复外置标签 Foreground，局部画刷绑定释放后重新显示最新样式值。临时工程已清理，产品代码未改，正式主题、动效、内嵌对比度和移动端仍待实施时验证。

### 192 ProgressBar 分步画刷集合

**场景。** StepsProgressBar 共有五步，已完成四步，初始只指定前两步为红、金，运行时把第二步替换为紫色。其余已完成步采用 StrokeBrush，未完成步使用 191 确认的 RailBrush。只讨论 StepsProgressBar 的逐步画刷，不另增颜色集合，也不扩展圆形或仪表盘的分段 API。三案均建议将 StepsStrokeBrush 改为 StepBrushes，与 StepLength 的单数定语一致，集合名使用复数。

**版本差异。** v6.3.5 的 List<IBrush>? StepsStrokeBrush 可以直接赋值和调用 Add，但原地更新不触发界面刷新。当前 [AbstractGeneralStepsProgressBar](../../../src/AtomUI.Controls/ProgressBar/AbstractGeneralStepsProgressBar.cs) 将 CLR 包装器和注册字段改为 IReadOnlyList<IBrush>?，仍可整体赋值、样式设置及绑定。挂载时订阅 INotifyCollectionChanged，换源或脱离时释放。[StepsProgressPanel](../../../src/AtomUI.Controls/ProgressBar/StepsProgressPanel.cs) 直接更新已生成的步骤画刷。[Gallery](../../../controlgallery/AtomUIGallery/ShowCases/Feedback/ProgressBar/ViewModels/ProgressBarViewModel.cs) 目前提供 List<IBrush>。

**A · 单一可替换输入，修改交给数据源。** 公开 `IReadOnlyList<IBrush?>? StepBrushes { get; set; }`，默认 null，保留 StyledProperty。短列表可用集合表达式，动态场景持有 [ObservableCollection](https://learn.microsoft.com/en-us/dotnet/api/system.collections.objectmodel.observablecollection-1) 或 AvaloniaList。与 Avalonia TopLevel.TransparencyLevelHint 一样按有序列表接收。利用 [IReadOnlyList 的协变](https://learn.microsoft.com/en-us/dotnet/standard/generics/covariance-and-contravariance)，也能接收 ObservableCollection<SolidColorBrush>。代价是不能直接通过控件属性调用 Add，原先在控件上做增删的代码需要持有集合变量。内联 AXAML 需要具体集合，不能把画刷直接放在属性元素下。

```csharp
var brushes = new ObservableCollection<IBrush?> { Brushes.Red, Brushes.Gold };
bar.StepBrushes = brushes;
brushes[1] = Brushes.Purple;
```

```xml
<atom:StepsProgressBar Steps="5" Value="80" StrokeBrush="Blue"
                       StepBrushes="{Binding StageBrushes}" />
```

静态 AXAML 可用 `xmlns:col="using:Avalonia.Collections"` 和显式集合。

```xml
<atom:StepsProgressBar Steps="5" Value="80" StrokeBrush="Blue">
    <atom:StepsProgressBar.StepBrushes>
        <col:AvaloniaList x:TypeArguments="IBrush">
            <SolidColorBrush Color="Red" />
            <SolidColorBrush Color="Gold" />
        </col:AvaloniaList>
    </atom:StepsProgressBar.StepBrushes>
</atom:StepsProgressBar>
```

**B · 可写 IList，默认提供独立可观察集合。** 公开 `IList<IBrush?> StepBrushes { get; set; }`。参考 [Avalonia CommandBar](https://docs.avaloniaui.net/api/avalonia/controls/commandbar) 为每个控件提供独立集合，空值时恢复可操作的集合。直接 AXAML 子元素与 C# 增删都简洁。外部赋值后是否支持增删和通知由实际集合决定。数组 Add 抛 NotSupportedException，普通 List 修改不会自动刷新。从控件修改绑定集合也会影响 ViewModel 及其他使用方。IList 不具备协变性。

```csharp
bar.StepBrushes.Add(Brushes.Red);
bar.StepBrushes.Add(Brushes.Gold);
bar.StepBrushes[1] = Brushes.Purple;
```

**C · 分开本地画刷和外部来源。** 公开只读属性 `AvaloniaList<IBrush?> StepBrushes { get; }` 供原地修改，以及 `IReadOnlyList<IBrush?>? StepBrushesSource { get; set; }` 供外部绑定和样式。与 183 确认的本地集合回退机制一致。有效源为 StepBrushesSource ?? StepBrushes，仅监听当前来源。外部非空引用即使为空集合也优先，为 null 时恢复最新本地集合。避免直接修改 ViewModel，同时能简写内联条目，支持具体画刷的可观察集合。代价是两项公开入口，外部源生效时对本地集合的操作不会立即改变画面。区别于 Avalonia ItemsControl 原生的互斥规则。

```xml
<atom:StepsProgressBar Steps="5" Value="80" StrokeBrush="Blue"
                       StepBrushesSource="{Binding StageBrushes}">
    <atom:StepsProgressBar.StepBrushes>
        <SolidColorBrush Color="Red" />
        <SolidColorBrush Color="Gold" />
    </atom:StepsProgressBar.StepBrushes>
</atom:StepsProgressBar>
```

```csharp
// 未指定外部源时
bar.StepBrushes[1] = Brushes.Purple;
```

**共同建议。** [Ant Design Progress](https://ant.design/components/progress/) 分步条按索引取色。保留 AtomUI 画刷能力和逻辑步骤序号。未完成步显示 RailBrush；已完成步按有效成功段、对应索引画刷、StrokeBrush 依次解析。索引不因成功段或方向变化而偏移。超出步骤数的配置保留，增加步数时可重新使用。空集合或缺少条目使用通用画刷。建议元素允许 null，表示跳过这一步的覆盖，显式 Transparent 保持透明。当前版传入 null 元素会直接显示透明，需一并修正模板和直接绘制路径。沿用原有不确定进度规则。普通无通知集合需更换引用，不把集合类型等同于更新保证。

**验证。** 本地 /Users/chinboy/Projects/ReferenceProjects/Avalonia 12.2.1（f82550b9c）的 TopLevel、CommandBar、Polyline、IAvaloniaList 和 ItemCollection，以及 /Users/chinboy/Projects/ReferenceProjects/ant-design dfe2d557a8 的 components/progress/Steps.tsx。使用外部编译 AXAML、Avalonia Headless 与 Skia 对照 v6.3.5 和当前版。普通 List 将第 2 项由金改紫、追加和重赋同一引用都没有刷新，换新列表才显示。直接内联两个画刷时旧版加载抛 NullReferenceException，当前版编译报 AVLN3000，显式 AvaloniaList<IBrush> 成功。当前版用 ObservableCollection 时第 2 步采样由 FFFFD700 变为 FF800080，替换、增删、移动、清空及可变画刷颜色均更新。成功段覆盖与还原、横纵切换、增加步数后使用已有多余配置均已检查。换源时旧集合订阅为 0，新集合 1；卸载 0，重挂 1，清除 0。等长更新期间矩形实例未重建。

B、C 用临时派生类将候选集合接入正式分步布局。B 的默认集合相互独立，内联和直接 Add 有效。绑定集合经 B 修改时三个控件同步变化；给 B 赋集合表达式后实际得到 List，继续 Add 不刷新。可观察的 SolidColorBrush 集合在 A 和 C 正常更新，绑定到 B 未生效。C 的外部空集合显示通用画刷，解除后恢复期间新增的本地项，样式覆盖与清除按预期工作。临时工程已清理。新命名、元素 null 回退和正式主题迁移均未实施。

**已确认 A，已实施、已验证，已提交。** 逐步画刷由数据源按需更新。按 A 和共同建议执行，保留一个可整体赋值和绑定的属性，不承诺任意外部列表均可增删。原地修改通过持有的可观察集合完成，不另加颜色集合或第二个来源属性。

### 193 ProgressBar 只读结果与信息区扩展

**场景。** 外部模板需要读取进度、线宽和圆弧端帽，派生进度条需要按自己的属性给信息区留出最小宽度，调整时不应要求调用方修改 Value、格式或模板。测试用总宽 400、外置信息区宽 64 变为 136 的直线进度条，默认间距 8。轨道预期从 328 缩至 256。继承能力和应用端写入权限分别核对。

**计算值的共同约定。** v6.3.5 已将 Percentage、EffectiveStrokeThickness 和 ShapeStrokeLineCap 的 CLR setter 限制为 private 或 protected，但三项 DirectProperty 的注册仍有写入委托。当前 [AbstractProgressBar](../../../src/AtomUI.Controls/ProgressBar/AbstractProgressBar.cs) 和 [AbstractCircleProgress](../../../src/AtomUI.Controls/ProgressBar/AbstractCircleProgress.cs) 去掉了注册写入委托。三个结果均保持对外只读、可绑定、可通知。EffectiveStrokeThickness 继续允许派生控件通过 protected setter 发布计算结果，普通外部写入改用 191 已确认的 StrokeThickness。Percentage 由区间和 Value 推导，ShapeStrokeLineCap 由 StrokeLineCap、StepCount 与 StepGap 推导。保留既有只读 IsProgressInfoPresented，区分用户设置的 IsProgressInfoVisible 与实际是否分配空间。参照 [Avalonia 只读直接属性](https://docs.avaloniaui.net/docs/custom-controls/defining-properties) 与 [ProgressBar.Percentage](https://docs.avaloniaui.net/api/avalonia/controls/progressbar)。

**原扩展点。** NotifyHandleExtraInfoVisibility 允许按可用空间干预默认信息层的显隐。当前 NotifyUpdateProgress 同时重算信息层和格式化文字，直线控件仅改变宽度时未调用，不能等价替代。当前 CanPresentInfo(ProgressInfoKind) 为 private protected，外部派生类无法参与判断。旧的 InvalidateExtraInfoSize 在 AbstractGeneralProgressBar 里重新计算信息区缓存和最小厚度，但没有可靠地使内部进度面板重新排列。当前已移除该入口，而 [AbstractLineProgress.CalculateExtraInfoSize](../../../src/AtomUI.Controls/ProgressBar/AbstractLineProgress.cs) 仍允许派生类自定义计算。ProgressInfoContent 及模板可表达自定义内容，无法替代对默认百分比的尺寸策略。

**三案共同的回调建议。** 按职责将 NotifyUpdateProgress 拆为受保护的非虚 UpdateProgressInfo() 和默认空实现的 protected virtual OnProgressInfoUpdated()。前者统一执行状态计算，后者只在本次信息更新完成后回调，不承诺此时布局已经完成。NotifyProgressInfoContentChanged 改为 OnProgressInfoContentChanged。将原本内部的默认信息可用性判断开放为 protected virtual bool CanPresentProgressInfo(ProgressInfoKind kind)，使参数类型可以从外部访问。用于默认百分比、成功、异常图标，保留基类的开关、圆弧空间限制与自定义内容优先规则。实际可用尺寸变化时重新判断，不能将计算结果写回用户的显示开关。保留 CalculateExtraInfoSize(double fontSize)。三案只在派生类如何通知尺寸依赖发生变化上不同，不恢复冗余的 NotifyHandleExtraInfoVisibility 转发。

**A · 手动标记信息区尺寸失效。** 在 AbstractLineProgress 提供 protected void InvalidateProgressInfoSize()，使派生的直线和分步条都能使用。复用 [Avalonia TextBlock](https://docs.avaloniaui.net/api/avalonia/controls/textblock) 对专用测量缓存的失效思路。可在任意条件或非属性数据变化时调用，代价是派生类得逐一处理新属性，遗漏时旧尺寸会一直保留。按下一轮布局合并计算。

```csharp
protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
{
    base.OnPropertyChanged(change);
    if (change.Property == InfoTextWidthProperty)
    {
        InvalidateProgressInfoSize();
    }
}
```

**B · 只使用标准布局机制。** 派生类使用 [AffectsMeasure](https://docs.avaloniaui.net/docs/custom-controls/custom-panel) 或 InvalidateMeasure()。基类在常规测量时也复核信息区尺寸，仅在结果变化时更新依赖的最小尺寸、实际厚度和内部面板排列。调用方沿用 Avalonia 用法，公开或受保护的尺寸刷新 API 最少。代价是只有外框宽度改变时也会进入派生类测量逻辑，可能重新排版文本。当前版直接使用 AffectsMeasure 还达不到该效果，B 需要修改基类。

```csharp
static MetricProgressBar()
{
    AffectsMeasure<MetricProgressBar>(InfoTextWidthProperty);
}
```

**C · 声明影响信息区尺寸的属性，提供手动入口。** 在 A 的基础上提供 protected static void AffectsProgressInfoSize<T>(params AvaloniaProperty[] properties) where T : AbstractLineProgress。参照 Avalonia Shape.AffectsGeometry 与 InvalidateGeometry，注册的属性变化时只标记失效并请求布局，非属性输入也能调用 InvalidateProgressInfoSize()。允许一次登记多个输入。两种方式共用一条刷新路径，按一轮布局合并变化，不要求再注册 AffectsMeasure。优点是调用点少且能跳过无关重算。代价是增加一对受保护方法，派生类要区分一般测量与信息区尺寸依赖。生产实现直接调用基类内部逻辑，保留最小尺寸、实际厚度、面板排列和缓存的一致性。

```csharp
static MetricProgressBar()
{
    AffectsProgressInfoSize<MetricProgressBar>(InfoTextWidthProperty);
}
```

**源码与验收依据。** 本地 /Users/chinboy/Projects/ReferenceProjects/Avalonia 12.2.1（f82550b9c）ProgressBar.cs、Layoutable.cs、TextBlock.cs 和 Shapes/Shape.cs。外部 AXAML、.NET 10 Headless 实测，区间 20～120 的 45 对应 25%，改到 65 后绑定更新为 45%。v6.3.5 可由外部 SetValue 将三个输出分别改为 77、29、Square，当前三项均拒绝写入，派生类仍能设置有效厚度。分段且 StepGap 为正时端帽从 Round 切至 Flat，清零后恢复 Round。圆环从 120 缩到 18 再增至 140 时，实际信息区显示、隐藏、显示，两个用户开关都保持 true。

旧版直接调用 InvalidateExtraInfoSize 将缓存从 64 改成 136，但实际信息区仍为 64，父控件改变宽度才更新。当前重写旧可见性方法编译报 CS0115，调用旧失效方法报 CS0103。当前只用 AffectsMeasure 或手动调用 NotifyUpdateProgress 再使布局失效仍停在 64。A、B、C 在临时派生类中复用正式测量和排列路径，均将信息区更新为 136，轨道缩至 256。三次连续改动在延后执行的 A、C 中合并为一次尺寸刷新。仅改变控件宽度触发 11 次测量，A、C 额外调用 CalculateExtraInfoSize 0 次，B 为 11 次。模板自定义内容从 120 改到 174 后三案均为 174。分步条也验证了重排、显示开关和重新挂载。测试适配层通过反射调用现有内部测量路径验证设计，未将其作为正式实现方式。新的显隐回调、正式基类接入、动效和 NativeAOT 尚未实施或验证。临时工程已清理。

**实际下游。** /Users/chinboy/Projects/dotnet/AtomUI.Mobile（45cc82d）的 src/AtomUI.Mobile.Controls/Progress/ProgressBar.cs 重写 CalculateExtraInfoSize，在 InfoTextWidth 或 Status 变化时调用旧入口。单文件分别对其当前依赖 6.3.2 和 v6.3.5 编译通过，换用目标程序集后 InvalidateExtraInfoSize、IndicatorRatioProperty、IndicatorRatio 均报 CS0103。后两者来自原有内部动效路径，需独立核对移动端进度动画，不能仅替换尺寸调用就宣称移动端已通过。未修改移动仓库。

**已确认 C，已实施、已验证，已提交。** 保留对外只读约束与派生类的实际厚度设置权限。按三案共同回调约定与 C 的尺寸依赖设计执行，显隐判断、信息状态更新、计算完成回调与布局失效各自独立。

### 194 QRCode 码点与图标背景画刷

**场景与差异。** 二维码图案深蓝、底面白色、中心图标底色浅黄、状态文字深灰。切换画刷、清空覆盖或者替换图标时不能让这些区域互相改色。旧版 [AbstractQRCode](../../../src/AtomUI.Controls/QRCode/AbstractQRCode.cs) 的 Color、IconBgColor 都已是 IBrush?。当前连同注册字段改为 ModuleBrush、IconBackground。[桌面模板](../../../src/AtomUI.Desktop.Controls/QRCode/Themes/QRCodeTheme.axaml) 以 Path.Fill 绘制码点，Background 绘制底面，IconBackground 绘制图标背板，Foreground 为默认状态文字提供画刷。

三案均保留单一 IBrush? 入口、编译绑定、样式、资源、渐变与可变画刷，保留 Background、Icon 和 IconBackground。图标底色只在实际存在图标开孔时绘制，透明或 null 让底面透出。Background 已经是 [Avalonia 画刷属性](https://docs.avaloniaui.net/docs/graphics-animation/brushes) 的惯用名称，与项目 AvatarGroup.OverflowBackground 等一致，不为 IconBackground 再增加 Brush 或 Color 同义入口。示例假设 Logo 提供 IImage。空内容和尺寸属于 195。

**A · 保留 ModuleBrush、IconBackground。** [DENSO WAVE](https://www.qrcode.com/en/howto/code.html) 使用 module 指二维码单元。名称准确限定为深色模块，不涉及底面、图标与文字；技术术语需要普通应用开发者了解其含义。保留当前回退，显式 null 使用当前作用域全局 ColorText，清除本地值后恢复样式或 QRCodeTextColor。两者默认相同，但在自定义主题下可能不同。

```xml
<atom:QRCode Value="https://atomui.net" Icon="{Binding Logo}"
             ModuleBrush="#003A8C" Background="White"
             IconBackground="#FFE2AA" Foreground="#333333" />
```

**B · CodeBrush 与 IconBackground，码点默认值统一使用二维码 Token。** 仅将 ModuleBrush 及注册字段命名为 CodeBrush、CodeBrushProperty。与 [Ant Design QRCode](https://ant.design/components/qr-code/) 区分二维码图案和底色的方式一致。这里 CodeBrush 表示编码生成的图案，保留 Foreground 单独控制默认状态文字。有效值为 null 时用当前控件的 QRCodeTextColor，ClearValue 仍恢复正常样式优先级。不再要求调用方知道隐藏的第二个主题色。需要通用文字色时显式使用 `CodeBrush="{atom:QRCodeTokenResource ColorText}"`。代价是名称不如 ModuleBrush 精确到单元，原来依赖显式空值切换到全局文字色的场景需要明确指定资源。

```xml
<atom:QRCode Value="https://atomui.net" Icon="{Binding Logo}"
             CodeBrush="#003A8C" Background="White"
             IconBackground="#FFE2AA" Foreground="#333333" />
```

**C · Foreground 与 Background 控制码图，状态文字另用 StatusForeground。** 参考 [Avalonia PathIcon](https://docs.avaloniaui.net/controls/media/pathicon) 用 Foreground 填充矢量图形。直接复用继承的 Foreground 和注册字段，以 StatusForeground 单独管理默认状态文字。只改码图前景和背景时可沿用框架属性。代价是通用前景样式可能意外影响码图，状态文本需要在遮罩层显式隔离，外部模板也要理解这一约定。

```xml
<atom:QRCode Value="https://atomui.net" Icon="{Binding Logo}"
             Foreground="#003A8C" Background="White"
             IconBackground="#FFE2AA" StatusForeground="#333333" />
```

**验证。** 本地 /Users/chinboy/Projects/ReferenceProjects/ant-design dfe2d557a8 的 components/qr-code/index.tsx 将 color 用作 fgColor，bgColor 单独控制底面。/Users/chinboy/Projects/ReferenceProjects/Avalonia 12.2.1（f82550b9c）的 Shape、TemplatedControl 和 Fluent PathIcon.xaml 分别提供几何填充、背景与前景的参考。外部编译 AXAML、Headless 和 Skia 采样两版 210 × 210 二维码。旧版对 Color 中的渐变抛 InvalidCastException，同一纯色画刷从绿改为藏青后像素仍为绿色。当前版渐变正常，原位换色后像素更新，几何对象不变。添加透明图标后中心显示背板色，清空背板透出底色。更改状态文字 Foreground 不影响码点。

将 QRCodeTextColor 设为 #004F30、ColorText 设为 #B04010、应用样式设为 #203060，当前版本地绑定返回 null 时显示 #B04010，清除本地值显示 #203060，再移除样式显示 #004F30。直接绑定 Color? 未获得有效画刷，使用 Avalonia ColorToBrushConverter 后图标背景能随颜色和空值更新。显式 QRCodeTokenResource ColorText 已实测可用。B、C 以临时派生控件接入正式模板，B 将空输入映射回专属主题默认，C 通过 QRCodeCoverStyle 隔离状态文字。两案均验证码点、文字、图标底色分离及渐变切换。临时工程已清理。只核对显示与绑定，未验证扫码识别率或正式属性迁移。

**已确认 B，已实施、已验证，已提交。** 应用层独立设置图案、状态文字、底面和图标底色，空绑定保留二维码专属主题色。按 B 执行，不保留旧别名。

### 195 QRCode 空内容与尺寸边界

**场景。** 页面绑定二维码内容、外框边长和 Logo。清空内容不能留下还能扫描的旧码。图标默认随二维码缩放，也可指定固定请求值。控件临时缩小时应限制图标，放大时恢复原请求，不能改写 ViewModel。以下为候选契约，尚未实施。

**两版差异。** v6.3.5 的 Value 声明为 string，清空时 SetupQRCode 提前返回，旧位图和图标仍在。Size、IconSize 为 int，默认 160、40，无下限或相对上限。[当前 AbstractQRCode](../../../src/AtomUI.Controls/QRCode/AbstractQRCode.cs) 的 Value 和注册字段改成可空字符串。UpdateModules 和 Encode 对 null、空串和超容量输入清空几何图形，保留空白字符。Size 最小 1，IconSize 限制到 0 至 Size / 3 向下取整，Size 变化时重新 CoerceValue。[桌面模板](../../../src/AtomUI.Desktop.Controls/QRCode/Themes/QRCodeTheme.axaml) 用同一 Viewbox 缩放图案、开孔和图标，状态遮罩独立。

**共同约定。** 保留当前空值、容量、状态和最小外框行为。有效输入恢复编码，不吞掉其他异常。保留 int Size，默认 160。IconSize 及其 StyledProperty 只表达请求，缩放不改写请求值。新增只读 int EffectiveIconSize 和同名 DirectProperty 注册字段，表示按当前 Size 算出的图标布局边长，供模板与外部绑定观测。先向下取整再限制到 0 至 Size / 3，按外框坐标计算，早于 Viewbox 的统一缩放。它不表示最终物理像素或可见性。尺寸为零、没有图标或没有码图时不显示图标、不挖孔。图标与开孔共用这一个计算结果。显式 0 关闭，ClearValue 恢复样式或默认值。参考 [Avalonia 属性声明](https://docs.avaloniaui.net/docs/custom-controls/defining-properties)。[RangeBase](https://github.com/AvaloniaUI/Avalonia/blob/12.2.1/src/Avalonia.Controls/Primitives/RangeBase.cs) 的约束机制适合希望改变当前值的场景，此处只需限制显示。

**A · 固定请求 int IconSize，默认 40。** 与 [Ant Design QRCode](https://ant.design/components/qr-code/) 的默认边长一致。适合不同码框共用同一尺寸的品牌图标。若希望图标为四分之一，调用方需要像 [Gallery](../../../controlgallery/AtomUIGallery/ShowCases/DataDisplay/QRCode/ViewModels/QRCodeViewModel.cs) 一样计算并在 Size 变化时同步通知。省略设置时 Size 取 48、160、300，结果分别为 16、40、40。

```xml
<atom:QRCode Value="{Binding Value}" Size="{Binding Size}" Icon="{Binding Logo}"
             IconSize="{Binding LogoSize}" />
```

```csharp
public int LogoSize => Size / 4;
// 在 Size 变更并通知后，另行通知 LogoSize。
```

**B · 可自动计算的 int? IconSize，默认 null。** 未设置且无样式覆盖，或有效值为 null 时，取 Size / 4 向下取整，即 12、40、75。显式整数请求固定尺寸，如 IconSize="90"。把 [Ant Design 自定义大小示例](https://github.com/ant-design/ant-design/blob/dfe2d557a8ef41699d10ccd12316f4dead7e1fc0/components/qr-code/demo/customSize.tsx) 和 AtomUI Gallery 共同使用的四分之一算法放进控件，保留整数绑定。调用方可以省掉派生属性和变更通知。其他比例仍需外部计算。null 与 0 的区别需要写入属性文档。

```xml
<atom:QRCode Value="{Binding Value}" Size="{Binding Size}" Icon="{Binding Logo}" />
```

**C · RelativeScalar IconSize，默认 25%。** 用 [Avalonia 12.2.1 RelativeScalar](https://github.com/AvaloniaUI/Avalonia/blob/12.2.1/src/Avalonia.Base/RelativeScalar.cs) 的 Parse 与 ToValue(Size)，拒绝非有限标量。固定值写 90，比例写 25% 或 20%。适合经常自定义图标占比的主题，无需新增比例属性。代价是 C# 固定值也要表示单位，整数 ViewModel 需要类型适配。使用 `new RelativeScalar(90, RelativeUnit.Absolute)` 或 `new RelativeScalar(0.25, RelativeUnit.Relative)`。

```xml
<atom:QRCode Value="{Binding Value}" Size="{Binding Size}" Icon="{Binding Logo}"
             IconSize="25%" />
```

**实测。** 外部编译 AXAML、Avalonia 12.2.1 Headless 和 Skia 加载两版控件，使用 macOS Core Image 读取最终渲染帧。v6.3.5 将 AtomUI 改为空串后仍能解出 AtomUI，设 null 仍保留位图，6000 个小写 x 在 H 下抛 InvalidOperationException。当前版清空及超容量均无残留，单个空格可原样解出，恢复后能再次读回 AtomUI。空内容时 Expired 遮罩仍在。初始 Size=0、IconSize=-2 从旧版 0、-2 变为新版 1、0。当前版外框为 1 或 2 时无图标、无开孔。

当前版绑定可写并通知变更的整数源，IconSize 请求 90，Size 从 300 到 48 再到 300。直接赋值与 OneWay 均显示 90、16、90。TwoWay 在缩小时写回一次 16，放大仍为 16。三个临时属性原型用编译绑定将有效尺寸接入真实控件与模板，匹配类型的 TwoWay 源均未被缩放写回，实际模板图标宽度依次为 90、16、90。设为 0 后开孔消失，清除设置后恢复各自默认。B 的普通 int 源更新 90 至 30 可用。C 的 90 和 20% 字面量、RelativeScalar 类型源可用，直接绑定普通 int 源时 OneWay、TwoWay 都仍为默认 25%，即使编译成功也未应用 90 或 30。

**读码边界。** 用 [Gallery 的网址与 Logo](../../../controlgallery/AtomUIGallery/ShowCases/DataDisplay/QRCode/Views/QRCodeShowCase.axaml) 和默认边框、内距，白底、1 倍渲染，外框 80、M 时五分之一可读、四分之一和三分之一未读出。160、300 下 M 的四分之一可读，三分之一未读出。H 下 80、160、300 的三个占比均可读。48 时即使无图标，M、H 也未读出。另测黑白无边框码，AtomUI 在 M 下 48、160、300 的四分之一均可读，三分之一均未读出。1 只保护布局，三分之一只是显式请求的几何上限。[纠错率按码字计算](https://www.qrcode.com/en/about/error_correction.html)，不能据此承诺可遮挡面积。[模块大小和外侧留白](https://www.qrcode.com/en/howto/code.html) 同样影响读码。单一软件解码器结果不能推断真机识别率。临时工程及图片已清理，正式控件尚未改造。

**已确认 B，已实施、已验证，已提交。** 采用共同约定和 B 的签名。省去 Gallery 四分之一尺寸的派生属性和同步通知，保留简单的整数绑定与显式尺寸。外框最小 1，尺寸除法向下取整，三分之一仅为布局上限。

### 196 Separator 标题边距与竖线内缩

**场景。** 横线左侧标题框距控件物理左边 24 DIP，隐藏靠左的短线，切换字号时保持位置。竖线顶部留 4、底部留 8，也可只覆盖顶部。区分自动、显式零和清除本地设置。线宽与完整模板的布局职责另见 197。

**实际变动。** v6.3.5 的 OrientationMargin 改为 [AbstractSeparator.TitleEdgeDistance](../../../src/AtomUI.Controls/Separator/AbstractSeparator.cs)，注册字段同步改名，仍为 double，NaN 表示自动，新增有限非负数校验。[SeparatorPanel](../../../src/AtomUI.Controls/Separator/SeparatorPanel.cs) 会在该距离之外再加标题留白，显式设置时同时隐藏靠边短线，过大时限制到居中位置。VerticalMarginBlock 及注册字段从 Thickness 改为 Thickness?，null 自动，显式零铺满。VerticalSeparator 通过 StyleKeyOverride 使用 Separator 样式。

**共同约定。** 标题左右仍指物理边，居中忽略边距与近侧线可见性，无标题保持通线。保留默认主题位置、标题省略和居中上限。竖线只内缩线段，不改变控件外距或占位。保留 [主题](../../../src/AtomUI.Desktop.Controls/Separator/Themes/SeparatorTheme.axaml) 的 VerticalMarginBlock Token 作为自动值来源。主题上下内缩全为 0 且 Height 自动、VerticalAlignment 非 Stretch 时上下各取高度的五分之一并取整，否则采用主题上下值。显式上下零始终铺满。自动输入覆盖普通样式，ClearValue 恢复属性优先级。所有新增公开属性及注册字段在 AbstractSeparator 上声明，两个方向入口共用。阻止非有限内缩进入排列。同步 Gallery、注册字段、说明和内部布局，避免旧 API 别名。以下是三案的同场景示例。

**A · 保留当前属性形态和联动，修复非法值。** double TitleEdgeDistance 用 NaN 恢复自动，Thickness? VerticalMarginBlock 用 null 恢复自动。竖线只读 Top 和 Bottom，负数按零，拒绝非有限上下值。接近 Ant Design 的旧 orientationMargin 行为。已有框架类型可以直接设置，固定距离时自动隐藏近侧线段。标题边距需扣除主题的 1em 留白，字号改变后需重算。上下不等需要四个值，不能只覆盖其中一端。[Avalonia Thickness](https://api-docs.avaloniaui.net/docs/T_Avalonia_Thickness) 的两项简写是水平、垂直。

```xml
<atom:Separator Title="Section" TitlePosition="Left" FontSize="14" TitleEdgeDistance="10" />
<atom:VerticalSeparator VerticalMarginBlock="0,4,0,8" />
```

**B、C 的标题约定。** double? TitleEdgeDistance 为 null 时按当前主题比例和留白自动定位。显式值从控件物理边量到标题布局框近端，不再叠加文字留白，0 允许贴边。留白在短线与标题之间预留，空间不足时短线宽度最低为零。bool IsTitleEdgeLineVisible 默认 true，控制靠标题指定边的短线，false 隐藏短线但保留位置。仅影响有标题的左、右布局。保持两段线或切换显隐时无需重算距离，代价是主动隐藏需多写一个属性。显式距离及内缩要求有限、非负。配置在空间受限时不改写。以上为 AtomUI 的候选设计。

**B · 分开设置上下内缩。** double? TopInset 和 double? BottomInset 独立绑定，null 各自取自动值，显式 0 只将对应端延伸到边缘。参考 [Flutter VerticalDivider.indent](https://api.flutter.dev/flutter/material/VerticalDivider/indent.html) 和 [endIndent](https://api.flutter.dev/flutter/material/VerticalDivider/endIndent.html) 的逐端回退。标题与竖线全部用同一种可空数字，不需要新值类型。只改一端时另一端保留样式。对称设置需要写两次。

```xml
<atom:Separator Title="Section" TitlePosition="Left"
                TitleEdgeDistance="24" IsTitleEdgeLineVisible="False" />
<atom:VerticalSeparator TopInset="4" BottomInset="8" />
```

**C · 一项表达两端。** 新增只读值类型 VerticalInsets，Top 和 Bottom 为 double?。用一个 VerticalInsets 类型的同名属性，默认值两端均自动。支持单值 6、成对值 4,8、4,Auto 以及 Auto。分别参考 Avalonia [CornerRadius](https://api-docs.avaloniaui.net/docs/T_Avalonia_CornerRadius) 的上下简写和 [GridLength](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_GridLength) 的 Auto 解析。适合成对配置和整体替换。需要维护专用类型及解析器，ViewModel 独立提供两个数值时需自行组合。单端 Auto 回到控件自动计算，不能保留样式内的另一端。

```xml
<atom:Separator Title="Section" TitlePosition="Left"
                TitleEdgeDistance="24" IsTitleEdgeLineVisible="False" />
<atom:VerticalSeparator VerticalInsets="4,8" />
```

**依据和实验。** 本地 /Users/chinboy/Projects/ReferenceProjects/ant-design dfe2d557a8 的 components/divider/index.tsx 与 style/index.ts 在设置标题边距后将近侧线宽设为零，[当前文档](https://ant.design/components/divider/) 已标记该参数废弃。/Users/chinboy/Projects/ReferenceProjects/Avalonia 12.2.1（f82550b9c）的 Layoutable 使用 NaN 表示自动尺寸，Thickness.Parse 取水平与垂直，CornerRadius.Parse 支持上下，GridLength.Parse 识别 Auto。/Users/chinboy/Projects/ReferenceProjects/flutter abaf9c52378 的 packages/flutter/lib/src/material/divider.dart 分别处理上下端回退。三种桌面主题的规则均设 5% 边线、1em 留白、零竖向默认内缩。

使用外部编译 AXAML、Avalonia 12.2.1 Headless 与 Skia 加载两版真实控件。宽 400、字号 14，自动位置为 34、短线宽 20；显式 20 位置仍为 34，短线归零。当前设 24 实际位置 38，设 0 仍留 14。显式距离 900 时旧版标题左端 184，当前 171 与居中一致。40 高容器中不指定竖线高度、居中时自动上下各 8。动态设置全零，旧版仍内缩，当前铺满，清除后恢复 8。4,8 实际上下各 8，0,4,0,8 才得到 4、8。两版顶部传 NaN 均能使后续排列抛出 InvalidOperationException。

B、C 使用从当前面板派生计算逻辑的临时布局原型、真实 SeparatorRail 与文字控件，固定上述主题参数，测试字面量、编译绑定、样式、清除、物理左右、居中、窄宽切换和竖线高度。字号 14 → 18 时，A 设 10 的标题位置从 24 变 28，B、C 设 24 均保持 24。短线显隐切换不改变位置，RTL 的 Left 实测距物理左边 24。两案均能恢复自动，0 铺满，非有限内缩在赋值时被拒绝。样式给上下 2、7，B 局部仅设 TopInset=4 得到 4、7；C 设 4,Auto 得到 4、8。清除后均恢复 2、7，符合 [Avalonia 属性优先级](https://docs.avaloniaui.net/docs/properties/value-precedence)。临时工程已清理，未正式迁移共享基类或验证所有主题。A 的非有限值拦截为待修正内容。

**已确认 B，已实施、已验证，已提交。** 采用共同约定、B 与 C 共有的标题约定以及 B 的逐端内缩。距离和线段显隐独立，改变字号不会额外叠加留白。上下可分别绑定、设置和清除，未覆盖的一端保留自己的样式或自动值。控件不保留 VerticalMarginBlock 别名，主题 Token 仍作为自动内缩的来源。

### 197 Separator 线宽与自定义模板布局

**场景。** 替换 Separator 的 ControlTemplate，外层加 Padding 为 8 的 Border，仍要保留默认标题与线段布局、196 的定位约定、线宽变化和专用语义样式。进一步需要替换单段的绘制实现时，应能继续使用布局算法。下列示例展示 ControlTemplate 内部，atomc 指向 https://atomui.net/common-controls，atom 指向 https://atomui.net。默认样式定制仍使用 SeparatorRailStyle 和 SeparatorContentStyle。

**两版变化。** [AbstractSeparator](../../../src/AtomUI.Controls/Separator/AbstractSeparator.cs) 和 [SeparatorRail](../../../src/AtomUI.Controls/Separator/SeparatorRail.cs) 对外仍提供 double LineWidth，注册默认 1，主题可供值。v6.3.5 两端独立注册，新版将 LineWidth、LineColor、Orientation 和 Variant 的注册通过 AddOwner 共享。属性值仍靠模板传递。当前线宽增加有限非负校验，零值或空画刷跳过绘制。旧版 AbstractSeparator 在 OnApplyTemplate 获取三个命名部件并负责测量和排列。当前不再声明这几个重写，基类的 OnApplyTemplate、MeasureOverride、ArrangeOverride、OnAttachedToVisualTree、OnDetachedFromVisualTree 仍可重写，但调用 base 不再代排这三个部件。旧版 private protected 的 Token 工厂并非外部派生入口。当前 [SeparatorPanel](../../../src/AtomUI.Controls/Separator/SeparatorPanel.cs) 是 internal sealed，按固定顺序匹配三个子元素。宿主只直接通知作为模板根的该面板，外套 Border 后单纯开放类型也不足以保证刷新。

**共同建议。** 保留当前线宽、颜色、方向和线型的共享注册、模板传值和语义样式能力。宿主与独立线段均拒绝负数、NaN 和正负无穷，接受零和正小数。线段实际生效的 LineWidth 为零时跳过绘制，不清除标题、外距或其他线段的独立配置。保留原有尺寸规则，改用参与布局的线段有效宽度，无标题水平线取起始段宽度三倍，竖线至少为 1 DIP 再加横向留白，带标题横线同时容纳标题和参与的线段。显式覆盖线宽的样式生效或移除时同步重新测量，不能回写宿主。保留 196 各项决定。任意自定义布局仍可由模板自行接管。

**A · 恢复按命名部件自动排列。** 参考 [Avalonia 模板部件](https://docs.avaloniaui.net/docs/custom-controls/templated-controls) 与 ProgressBar.OnApplyTemplate。通过 NameScope 解析两个 SeparatorRail 和标题 TextBlock，同属一个普通 Panel 时，按该 Panel 的内容区排列。自定义布局容器继续自行负责。无需新增公开类型，允许换用派生部件。代价是名称、类型、共同父节点和重套生命周期形成隐含约束。宿主在子容器默认排列后再接管，需额外防止坐标错位、重复排列及旧引用残留。

```xml
<Border Padding="8">
    <Panel>
        <atomc:SeparatorRail Name="PART_RailStart" Classes.semantic-rail="True"
            LineWidth="{TemplateBinding LineWidth}" LineColor="{TemplateBinding LineColor}"
            Orientation="{TemplateBinding Orientation}" Variant="{TemplateBinding Variant}" />
        <atom:TextBlock Name="PART_Title" Classes.semantic-content="True"
            Text="{TemplateBinding Title}" Foreground="{TemplateBinding TitleColor}"
            TextTrimming="CharacterEllipsis" VerticalAlignment="Center" />
        <atomc:SeparatorRail Name="PART_RailEnd" Classes.semantic-rail="True"
            LineWidth="{TemplateBinding LineWidth}" LineColor="{TemplateBinding LineColor}"
            Orientation="{TemplateBinding Orientation}" Variant="{TemplateBinding Variant}" />
    </Panel>
</Border>
```

**B · 公开一体式 SeparatorPresenter。** 新增桌面模板组件，自动提供两段线和标题。参考 [Avalonia 自定义面板](https://docs.avaloniaui.net/docs/custom-controls/custom-panel) 与 ItemsPresenter 从模板宿主获取输入的做法。面板按自己的可用区域布局，随 TemplatedParent 的挂接、替换和清除更新关联，外层可包容器。保留原语义样式。外观调整无需了解部件名和顺序。若想换成自定义绘制的单个线段类型，B 没有单独的替换入口，完整自定义模板需自管排列。

```xml
<Border Padding="8">
    <atom:SeparatorPresenter />
</Border>
```

**C · SeparatorPresenter 提供可选的强类型部件。** 默认用法同 B。在 Presenter 上提供 StartRail、TitleBlock、EndRail，分别接收 SeparatorRail、与现有文字语义契约匹配的 AtomUI.Desktop.Controls.TextBlock、SeparatorRail。实例归所在模板所有，未指定的部件由组件提供，布局不依赖名称或声明顺序。常规使用者无需看到这些属性。仅替换所需部件，其他部件保留默认值。模板作者为自定义节点声明对应的语义标记和模板绑定。参考 [Avalonia Track](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_Track) 的分部件属性与子节点管理。代价是多三个模板属性，需要管理默认创建、所属关系、样式、模板替换与释放。示例 SpecialRail 继承 SeparatorRail。

```xml
<Border Padding="8">
    <atom:SeparatorPresenter>
        <atom:SeparatorPresenter.StartRail>
            <local:SpecialRail Classes.semantic-rail="True"
                LineWidth="{TemplateBinding LineWidth}" LineColor="{TemplateBinding LineColor}"
                Orientation="{TemplateBinding Orientation}" Variant="{TemplateBinding Variant}" />
        </atom:SeparatorPresenter.StartRail>
    </atom:SeparatorPresenter>
</Border>
```

**实测。** 使用本地 /Users/chinboy/Projects/ReferenceProjects/Avalonia 12.2.1（f82550b9c），核对 src/Avalonia.Controls 中的 ProgressBar、Presenters/ItemsPresenter、Primitives/Track 和 Primitives/TemplatedControl.ApplyTemplatedParent。前者演示按名称获取元素，ItemsPresenter 追踪模板父级，Track 管理各部件的逻辑和视觉树，TemplatedControl 递归向尚未归属其他模板的逻辑节点传递模板父级。Presenter 的具体设计为 AtomUI 候选方案。

外部编译 AXAML、Headless 与 Skia。宽 400 的普通 Panel 模板有左标题 Section，同一份模板在 v6.3.5 的两段线宽为 20、292，标题在 34；当前版标题与两段线均从 0 开始、宽 400。加 8 内距后旧版末段到达 408，超出实际内容区右端 392；当前版三个节点各宽 384。外部 AXAML 直接使用 internal SeparatorPanel 编译通过，加载抛 MethodAccessException。负数、NaN、正负无穷在旧版两个入口均可写入，当前均抛 ArgumentException，0 和 0.5 均接受。当前默认模板无标题时宿主为 1，SeparatorRailStyle 指定 7，实际线段读到 7，布局高度仍为 3，1 倍 Skia 帧只有 3 行目标色。直接将宿主设为 7 可见 7 行。

三个临时原型接入真实 SeparatorRail、文字控件、两种生成样式和 #196 的关键计算。A 改按同一直接父容器的 Bounds，B 使用预置节点，C 以具名属性持有节点。宽 400、内距 8 时三者末端均为 392，标题距内边 24 时左坐标均为 32，关闭短线保持位置。样式将线宽从 1 改为 7 后，含外层内距的高度为 37，实际显示 7 行目标色；移除样式恢复 19。竖向 76 高，外层内距 8，上下内缩 4、8 时起点 12、高 48。重套时旧线段的 TemplatedParent 变成 null。C 单独提供无 Name 的派生起始线段，实测仍有两段线，原有专用样式命中两段和斜体标题。B、C 用 AXAML TemplateBinding 保持语义覆盖优先级，试用本地优先级的 CompiledBinding 时线宽和颜色样式未能覆盖。

临时工程已清理。原型固定了部分主题度量，#196 的距离和上下值借用当前字段传入。未验证全部主题、NativeAOT、生成器整合与旧模板回收。正式实施须保留 [默认模板](../../../src/AtomUI.Desktop.Controls/Separator/Themes/SeparatorTheme.axaml) 的静态标记及 [生成器检查](../../../src/AtomUI.Generator/SemanticParts/SemanticPartTemplateValidator.cs)，保证默认与复用入口共用布局实现并跟踪生效值。验证替换、缺省和释放、横竖方向、样式进出、0 与小数线宽、196 的自动及显式边距、RTL 和窄宽恢复。单纯改变当前面板访问级别不满足验收。

**补充评审 · 只使用 Separator。** SeparatorPresenter 是 B、C 为完整替换 ControlTemplate 后继续复用默认布局提出的候选类型，v6.3.5 和当前主分隔线均未公开该类型。业务页面已有水平和竖直入口。前述 8 DIP 留白场景直接用 Margin 即可。需要画外框或背景时也可以把原控件放在 Border 里。两种写法都让原控件继续使用内置布局，不需要替换模板。

```xml
<atom:Separator Title="Section" TitlePosition="Left" Margin="8" LineWidth="2" />
<atom:Separator Orientation="Vertical" Height="40" />
```

**验证。** 临时外部编译 AXAML 加载正式控件。400 DIP 宽容器、字号 14、左标题 Section、线宽 2，Margin="8" 的线段端点为 8 和 392，标题起点 41，期望高度含外距 32。Border Padding="8" 包裹 Margin="0" 的原控件时对应三项位置相同，外框高度 32。Margin 是外距，无法代替边框自身的内距和绘制。控件单独设置 Padding="8" 且 Margin="0" 得到端点 0 和 400，当前主题没有把 Padding 传给内部面板。临时模板验证了传递 Padding 的可行性，该行为未列入决定。Orientation="Vertical" 与 VerticalSeparator 在 Height="40" 时均为 9 × 40，线段均高 40。临时工程已清理。

**已确认 A，已实施、已验证，已提交。** 常规留白通过 Margin 或外层容器即可表达，专用语义样式可定制外观，无需新增 SeparatorPresenter 和三个模板属性。默认仍由内部面板负责，完整换模板时按 A 识别同一普通 Panel 下的三个命名部件，两个路径共用布局计算。保留线宽校验、有效宽度测量和布局修复。保留现有 VerticalSeparator、SeparatorRail 与语义样式，未批准新增 Padding 行为。

### 198 Skeleton 段落行宽集合与尺寸校验

**场景。** 独立段落和组合骨架都要显示三行，首行 80%，第二行 160 DIP，末行 60%。打开头像后仍要三行。列表缩短到只有一个宽度时，用户可能希望明确指定一行，也可能只想覆盖第一行。评审重点是未显式指定行数时采用哪条规则。动画与模板分别留给 199 和 200。

**版本差异与三案共识。** [AbstractSkeletonParagraph.LineWidths](../../../src/AtomUI.Controls/Skeleton/AbstractSkeletonParagraph.cs) 与 [AbstractCompositeSkeleton.ParagraphLineWidths](../../../src/AtomUI.Controls/Skeleton/AbstractCompositeSkeleton.cs) 的 CLR 属性和注册字段从 List<Dimension>? 改为 IReadOnlyList<Dimension>?，仍可赋值和绑定。保留该改动，沿用 [Dimension](../../../src/AtomUI.Core/Dimension.cs) 和现有属性，无需另建公开集合、字符串入口或转换器。v6.3.5 可调用 paragraph.LineWidths.Add，但普通列表变动没有通知，运行时不能依赖其刷新。现可整体替换数组或列表，也可持有 [ObservableCollection](https://learn.microsoft.com/en-us/dotnet/api/system.collections.objectmodel.observablecollection-1) 做增删改移，代价是写入方需持有具体集合引用。旧版改变行数时重建所有行，当前只调整尾部并重算新旧末行。保留 CreateLine、ApplyLineWidth、ApplyLineState 以及挂载、换源、卸载和重新挂载时的订阅管理。

```csharp
var widths = new ObservableCollection<Dimension> { Dimension.Parse("80%"), new Dimension(160) };
var paragraph = new SkeletonParagraph { Rows = 3, LineWidths = widths };
widths.Add(Dimension.Parse("60%"));
widths[1] = new Dimension(120);
```

**尺寸及优先级。** 现有 int Rows、ParagraphRows 和注册字段保持不变，行数至少 1。三案均让明确的实例值、绑定或应用样式按 Avalonia 优先级决定行数，允许部分覆盖。多余条目保留，行数增大时重新使用。合法的逐行条目优先，已构造的集合中缺失或无效的条目不改变索引，末行回退 LastLineWidth 或 ParagraphLastLineWidth，其余行恢复默认宽度。独立段落默认 2 行、末行 100%。组合的 [默认主题](../../../src/AtomUI.Desktop.Controls/Skeleton/Themes/SkeletonTheme.axaml) 有标题且无头像时 3 行，其余组合 2 行，末行 61%。列表为 null 或空时走主题默认，显式行数仍优先。

保留 [LineWidth](../../../src/AtomUI.Controls/Skeleton/AbstractSkeletonLine.cs)、LastLineWidth、TitleWidth 和 ParagraphLastLineWidth 的校验。百分比范围 0 至 100，固定宽度为有限非负 DIP，按可用宽度限制实际绘制，不改写配置。0 表示零宽，不代表缺失。格式错误或超出范围的百分比在解析或构造阶段就会失败。保留 [SkeletonAvatar.Size](../../../src/AtomUI.Desktop.Controls/Skeleton/SkeletonAvatar.cs) 与 Skeleton.AvatarSize 的统一校验，NaN 恢复当前尺寸档，0 和有限正数为显式尺寸。独立头像的显式值优先于主题预设。清除本地设置恢复样式优先级。

**A · 行数独立，列表只覆盖宽度，当前行为。** 参考 [Ant Design Skeleton](https://ant.design/components/skeleton/) 的 rows 和 width。适合固定布局下覆盖前几行，集合变动不改变段落高度。需要重复声明行数才能保证完整使用列表，切换头像可能让末尾宽度消失。

```xml
<atom:SkeletonParagraph Rows="3" LineWidths="80%,160,60%" />
<atom:Skeleton IsLoading="True" ParagraphRows="3" ParagraphLineWidths="80%,160,60%" />
```

**B · 未指定行数时，非空列表决定行数。** 借鉴 [Avalonia UniformGrid](https://github.com/AvaloniaUI/Avalonia/blob/12.2.1/src/Avalonia.Controls/Primitives/UniformGrid.cs#L183-L222) 根据内容数量推导未指定维度的机制，保留 Skeleton 的正整数校验。非空时使用列表 Count，空时回到原有主题默认。给几个宽度就能看到几行，切换头像不丢行。代价是单项列表自动变为一行，只想改第一行时需明确行数。只想改最后一行时直接用 LastLineWidth 或 ParagraphLastLineWidth。

```xml
<atom:SkeletonParagraph LineWidths="80%,160,60%" />
<atom:Skeleton IsLoading="True" ParagraphLineWidths="80%,160,60%" />
<atom:SkeletonParagraph Rows="3" LineWidths="80%" />
```

**C · 未指定行数时，默认行数保底。** 取主题默认行数与列表长度的较大值。类似 [CSS Grid 隐式轨道](https://www.w3.org/TR/css-grid-1/#implicit-grids) 为超出原网格的内容补足空间，仅借鉴扩展原则。短列表可以只覆盖第一行，长列表也不截断。代价是同一个短列表在不同组合下可能显示两行或三行，想只显示一行时必须明确指定。应用显式指定的行数仍可小于主题值和列表长度。

```xml
<atom:SkeletonParagraph LineWidths="80%,160,60%" />
<atom:Skeleton IsLoading="True" ParagraphLineWidths="80%,160,60%" />
<atom:SkeletonParagraph Rows="1" LineWidths="80%" />
```

**依据与实测。** 本地 /Users/chinboy/Projects/ReferenceProjects/ant-design dfe2d557a8 的 components/skeleton/Paragraph.tsx 用 rows 生成行并逐项取数组，Skeleton.tsx 提供组合默认。/Users/chinboy/Projects/ReferenceProjects/Avalonia 12.2.1（f82550b9cd）的 AvaloniaXamlIlLanguageParseIntrinsics.cs 对 IReadOnlyList<T> 的字面量按元素解析并生成数组。Primitives/UniformGrid.cs 的 UpdateRowsAndColumns 在未指定时根据子项推导数量。B、C 的具体优先级为候选设计。

外部编译 AXAML、Avalonia 12.2.1 Headless 与 Skia 检查实际 PART_ContentLayer。在 v6.3.5 中逗号串加载时抛 FormatException，当前两属性均可直接接收 80%,160,60% 和逗号后加空格的写法，纯空格分隔失败。400 DIP 宽且显式三行时，实际 320、160、240。当前省略行数，独立段落只显示 320、160。组合骨架初始三行，打开头像后变两行。旧版独立头像 Size=24 仍显示 32，当前为 24，设 0 为 0，NaN 恢复 32。单值负数和无穷在当前拒绝，600 以上的固定行宽在 400 的容器中只绘制 400。列表内测试负数和 NaN 时分别恢复 100% 与显式末行 60%。

B、C 在临时派生控件上用内部计算值的等效属性和 AXAML 样式绑定驱动现有行数入口，测了两种控件、字面量、可通知集合和外部编译绑定。三项列表有无头像都保持三行，独立段落单项列表 B 为一行、C 为两行，有标题且无头像的组合分别为一行和三行。空列表恢复两行和三行。显式行数 2 时将列表增至五项仍显示两行，清除后两案均为五行，样式覆盖为四行，移除后恢复五行。原地更新、换源、重新加载、重新挂载均取得最新值，双向绑定的固定行数 2 在列表变化时没有回写。临时工程已清除，尚未迁移产品主题。正式实施 B 或 C 时用主题默认值实现推导，不把推导值写成实例本地值，不新增公开模式或结果属性，验证应用样式优先级、订阅释放和行复用。

**已确认 B，已实施、已验证，已提交。** 执行共同约定和 B。保持 int Rows、ParagraphRows 和原有注册字段，通过主题默认值实现自动推导。显式行数、绑定、应用样式按优先级生效。集合非空时完整使用列表，单项表示一行，空集合和 null 恢复原主题默认。不新增公开模式或类型，不向绑定源回写推导值。

### 199 Skeleton 微光开关与渐变资源

**场景。** 页面用 IsLoading 在实际内容和占位之间切换。组合骨架和独立占位都能选择静态或微光。宿主在不可见、退到后台或周期非正时应停播，不改调用方的配置。派生类有时只希望重新判断播放条件。自定义模板可以取用渐变背景。

**两版变化。** [AbstractSkeleton](../../../src/AtomUI.Controls/Skeleton/AbstractSkeleton.cs) 保留 IsActive、MotionDuration、MotionEasingCurve 以及 IsShimmerBlock 附加属性，移除了 protected void StartActiveAnimation()、StopActiveAnimation()。v6.3.5 两个非虚方法都只调用 RequestShimmerUpdate，重新判断自己或最近所属的最外层微光宿主是否该播放，不修改开关。当前 UpdateShimmer 为 private。组合骨架的 IsLoading 仍由 [AbstractCompositeSkeleton](../../../src/AtomUI.Controls/Skeleton/AbstractCompositeSkeleton.cs) 控制。连续微光属于加载反馈，[MotionGate](../../../src/AtomUI.Controls/Motion/MotionGate.cs) 负责实际可见性与前后台，当前行为独立于过渡动效的 EnableMotion。

**共同建议。** 只有最外层有效宿主播放一条共享光带。独立元素不要求 IsLoading，组合控件还必须处在加载状态并有占位层。嵌套占位不单独启动或打断宿主。正周期、可见性、前台、挂载和合成层等条件仍由框架维护。以一个 protected void UpdateShimmerState() 保留两个旧方法的实际能力，重评当前宿主，不改配置、不重置正在播放的进度，离树时无操作。当前已有私有判断逻辑，需补齐从子级转发的路径。切勿把 SetCurrentValue 当作等价的临时停播办法。

```csharp
// v6.3.5 派生类中两种写法执行相同的重评。
StartActiveAnimation();
StopActiveAnimation();

// 三案统一的派生类重评入口，拟议。
UpdateShimmerState();
```

**渐变资源。** v6.3.5 的 [SkeletonToken](../../../src/AtomUI.Desktop.Controls/Skeleton/SkeletonToken.cs) 声明三个标有 ReservedToken 的 IBrush? 属性 LoadingBackgroundStart、LoadingBackgroundMiddle、LoadingBackgroundEnd。当前三个属性及 SkeletonTokenKind、SkeletonTokenKey 两个枚举中的同名成员均消失。旧版真实外部 AXAML 能取得三支独立渐变画刷，局部替换中间画刷可以改变引用者。当前同样的调用在外部 AXAML 编译时报 AVLN3000。底色、高光色和时长无法直接替代三支独立可覆盖的画刷。三案均建议恢复已有的模板资源和对应键，明确只服务显式引用者。保留原来三个设计语言的画刷生成能力，验证局部覆盖和恢复，不把保留资源宣传为内置动画参数。

```xml
<Border Background="{atom:SkeletonTokenResource LoadingBackgroundMiddle}" />
```

内置微光两版都读取 [GradientFromColor、GradientToColor 和 LoadingMotionDuration](../../../src/AtomUI.Controls/Skeleton/AbstractSkeletonToken.cs)。[绘制器](../../../src/AtomUI.Controls/Skeleton/SkeletonShimmerVisualHandler.cs) 通过底色、高光、底色形成移动光带。按 [248 的统一键契约](#248-主题枚举统一公开资源键)，外部应用调整当前作用域的颜色和周期使用以下入口。

```csharp
scope.Resources[SkeletonTokenKey.GradientFromColor] = Color.Parse("#143C74");
scope.Resources[SkeletonTokenKey.GradientToColor] = Color.Parse("#5ABCFF");
scope.Resources[SkeletonTokenKey.LoadingMotionDuration] = TimeSpan.FromMilliseconds(760);
```

**A · 保留 IsActive，修正派生类的启停操作。** 保留现有 bool 开关，默认 false，与 [Ant Design Skeleton](https://ant.design/components/skeleton/) 的 active、loading 分工一致。保留两个旧保护方法名并改成真正设置当前控件动画请求的操作，使用 SetCurrentValue；只重评时使用共同方法。适合需要命令式调用的派生类。代价是同一意图有属性与两个方法，IsActive 容易误读为加载状态或实际播放状态，调用改变了旧行为，双向绑定可能回写。

```xml
<atom:Skeleton IsLoading="{Binding Busy}" IsActive="{Binding Animate}" />
<atom:SkeletonLine IsActive="{Binding Animate}" />
```

**B · IsShimmerEnabled 表达微光意愿。** 在 AbstractSkeleton 将 IsActive 与注册字段改为 IsShimmerEnabled、IsShimmerEnabledProperty。保留默认 false 和加载反馈独立于 EnableMotion 的行为，不保留同义开关或两个启停包装。参考 [Flutter shimmer 的 enabled](https://pub.dev/documentation/shimmer/latest/shimmer/Shimmer-class.html) 将开关限定到具体效果。AtomUI 在组合骨架上同时有内容切换，属性名显式说明作用对象。外部通过属性或绑定表达意愿，派生类只重评时使用共同方法。代价是关闭应用的过渡动效不会自动关闭微光，需要统一静态占位时可用应用样式或共享绑定。

```xml
<atom:Skeleton IsLoading="{Binding Busy}" IsShimmerEnabled="{Binding Animate}" />
<atom:SkeletonLine IsShimmerEnabled="{Binding Animate}" />
```

**C · 复用 IsMotionEnabled，默认跟随主题。** 让 AbstractSkeleton 实现现有 [IMotionAwareControl](../../../src/AtomUI.Core/Controls/IMotionAwareControl.cs)，通过 AddOwner 复用 IsMotionEnabledProperty。默认主题绑定 SkeletonTokenResource EnableMotion，显式值或绑定按正常优先级覆盖。无独立 IsActive 和启停包装。适合希望用统一主题配置控制默认动画的应用，[Material UI Skeleton](https://mui.com/material-ui/react-skeleton/) 也提供默认动画和显式关闭。代价是主题启用动效时，未指定开关的骨架从静态变为动画，和 [Spin](../../../src/AtomUI.Controls/Spin/AbstractSpin.cs) 将加载反馈与过渡开关分离的做法有差异。主题值仅是默认值，不能充当强制禁用。

```xml
<atom:Skeleton IsLoading="{Binding Busy}" IsMotionEnabled="{Binding Animate}" />
<atom:SkeletonLine IsMotionEnabled="{Binding Animate}" />
```

**依据与实验。** 本地 /Users/chinboy/Projects/ReferenceProjects/ant-design dfe2d557a8 的 components/skeleton/Skeleton.tsx 用 loading 选择内容、active 加动画类，style/index.ts 由两色生成背景并移动。/Users/chinboy/Projects/ReferenceProjects/Avalonia 12.2.1 的 AvaloniaObject.SetCurrentValue 保留值来源，双向回写仍需实测。AtomUI 的 Dialog、Statistic、TimerStatistic 模板显式设置 IsActive，独立元素、段落行、合成骨架及 Gallery 都需要同步核对。

外部编译 AXAML 和 Avalonia 12.2.1 Headless、Skia 检查两版真实控件。v6.3.5 在关闭开关时调用 StartActiveAnimation 仍为静态，在打开时调用 StopActiveAnimation 仍播放。每阶段采样 23 帧，关闭时只有 1 种扫描行结果，调用旧停止方法后仍有 10 种，当前版开启时 11 种，关闭均恢复 1 种。旧版三个资源返回 ImmutableLinearGradientBrush，各含三个色标，水平起止位置分别为 -300% 到 100%、-150% 到 250%、0% 到 400%。单独覆盖三支画刷不改变内置微光场景。两版替换底色、高光色和周期后场景均更新到 #143C74、#5ABCFF 和 760ms，移除后恢复主题配色与 1.4s。

A 用现有开关及 SetCurrentValue 操作原型，B、C 以临时派生属性驱动正式播放逻辑。C 额外验证同一 EnableMotion 资源绑定。A、B 默认不播放，C 在启用动效的主题下默认播放。切换局部 EnableMotion 时，C 的默认实例随之停止、恢复，显式 true 仍播放。三案在隐藏、退到后台、周期为零和组合加载结束时均停止。测试组合含 4 个色块，只有宿主运行。前后台变化没有修改 ViewModel；显式 SetCurrentValue(false) 在 TwoWay 下回写一次，之后绑定仍生效。临时工程已清理。宿主重评的新保护入口、全量属性迁移和三个设计语言的资源恢复尚未实施。

**已确认 B，已实施、已验证，已提交。** 按共同约定、渐变资源和 B 执行。IsLoading 控制内容，IsShimmerEnabled 表达独立于全局过渡开关的微光意愿，宿主统一判断实际运行条件。无 IsActive 别名或启停包装。UpdateShimmerState() 只重评宿主，不写回配置。按 248 同步修订，恢复三支独立画刷及唯一公开资源键 `SkeletonTokenKey.LoadingBackgroundStart`、`SkeletonTokenKey.LoadingBackgroundMiddle`、`SkeletonTokenKey.LoadingBackgroundEnd`，保留 `{atom:SkeletonTokenResource LoadingBackgroundMiddle}` 等外部模板读法及局部覆盖、动态更新和移除回退。取消双枚举验收，不生成 SkeletonTokenKind 或兼容别名。内置绘制仍使用 GradientFromColor、GradientToColor、LoadingMotionDuration。

### 200 Skeleton 自定义模板根节点与语义样式

**场景。** 400 DIP 宽的自定义占位模板有两个 190 DIP 宽的背景块，中间留 20 DIP，前景图标始终可见。应用用现有的专用样式统一修改两块的背景、圆角和描边。微光开启时两块共享同一条光带，停止时应还原样式。这里评审模板如何决定绘制范围，沿用 199 的开关与资源决定。

**两版差异与共同建议。** 保留当前简化的 [元素模板](../../../src/AtomUI.Desktop.Controls/Skeleton/Themes/AbstractSkeletonTheme.axaml)。头像、按钮、输入框以及文本行不再套 PART_RootLayout，独立图片和自定义节点保留 PART_ContentLayout 容纳底面和居中前景。[组合 Skeleton](../../../src/AtomUI.Desktop.Controls/Skeleton/Themes/SkeletonTheme.axaml) 仍有根 Border 和 PART_PlaceholderHost。内容显隐改由 IsLoading 反向绑定。[段落](../../../src/AtomUI.Controls/Skeleton/AbstractSkeletonParagraph.cs) 仍通过 PART_LineLayout 承载行。组合占位只在加载时创建，退出时释放模板父级。不得把去掉独立元素的包装层推广成取消其他模板中的功能部件。

[AbstractSkeletonLine](../../../src/AtomUI.Controls/Skeleton/AbstractSkeletonLine.cs) 原先通过 OnApplyTemplate 查找 PART_RootLayout 二次排列，当前按 LineWidth 排列模板根，行控件本身仍占满可用宽度。旧版与当前的 OnApplyTemplate 都可重写，SkeletonAvatar 不再在套用模板时重新设置尺寸，SkeletonElement 将尺寸逻辑移入测量；外部不能重写 private protected 的 NaturalWidth。没有新增或移除 Skeleton 的公开语义 Style 类型。原来针对包装层的定制应按职责落到控件自身或现有专用样式。若需要整行底板，外层用 Border 组合，缩短的部分用 SkeletonLine。旧模板把 PART_RootLayout 置于任意内层的特殊布局不再自动成立，内层宽度与外层背景应显式分离。

```xml
<Border Background="White">
    <atom:SkeletonLine LineWidth="60%" />
</Border>
```

**两种标记相互独立。** 模板作者静态声明 Classes.semantic-content="True" 供专用样式命中，atom:AbstractSkeleton.IsShimmerBlock="True" 负责登记参与微光的 Border。保留仅需样式和仅需微光两种能力，不通过名称或可见性反推标记。应用使用 [专用语义样式](../../controls/desktop/feedback/skeleton/semantic-part.md)。下例与三案共用，例中的两个 Border 在模板内声明这两个标记。微光开启时统一按 199 的渐变资源绘制块的内部区域，描边和圆角仍然生效，关闭时恢复静态背景。

```xml
<Style Selector="atom|SkeletonInput.sample">
    <atom:SkeletonInputContentStyle x:SetterTargetType="Border">
        <Setter Property="Background" Value="#12689A" />
        <Setter Property="CornerRadius" Value="7" />
        <Setter Property="BorderBrush" Value="#A4062B" />
        <Setter Property="BorderThickness" Value="2" />
    </atom:SkeletonInputContentStyle>
</Style>
```

**两版共有缺陷。** [AbstractSkeleton](../../../src/AtomUI.Controls/Skeleton/AbstractSkeleton.cs) 的 OnApplyTemplate 优先使用 PART_ShimmerLayer，再取 PART_ContentLayer，否则回落到控件。两块都已登记时，如果第一块叫 PART_ContentLayer、未显式设置共享层，光带宽度只有 190，两块原背景却都被压制，右块在白底上消失。简单删除名称并画在控件上可能遮住前景。[Avalonia 的 SetElementChildVisual](https://api-docs.avaloniaui.net/docs/M_Avalonia_Rendering_Composition_ElementComposition_SetElementChildVisual) 将自定义合成视觉放在目标的最后一层。三案均要求不能把未覆盖的块抹掉，保留单宿主、专用样式、组合和独立控件的生命周期。

**A · 模板作者显式指定共用绘制层。** 沿用 [Avalonia 模板部件约定](https://docs.avaloniaui.net/docs/custom-controls/templated-controls)，多块模板为容器命名 PART_ShimmerLayer，前景放到上层。实现简单，层级确定。遗漏时仍需保护绘制范围之外的静态背景，完整动效需要模板作者了解命名约定。

```xml
<Panel>
    <Grid Name="PART_ShimmerLayer" ColumnDefinitions="*,20,*">
        <Border Classes.semantic-content="True" atom:AbstractSkeleton.IsShimmerBlock="True" />
        <Border Grid.Column="2" Classes.semantic-content="True" atom:AbstractSkeleton.IsShimmerBlock="True" />
    </Grid>
    <TextBlock Text="A" Margin="20,0" />
</Panel>
```

**B · 默认选择最近的共同容器，保留显式绘制层。** 已有明确且可用的 PART_ShimmerLayer 优先。没有时，保留单块的内容层行为；多个块通过 Avalonia 的 FindCommonVisualAncestor 选择宿主范围内最近的共同容器。不能让第一块的名称截断其他块。基于已注册块，在集合或模板结构变化时刷新，正常帧不扫描视觉树。组合控件只处理占位子树。保持一个绘制层，无新增公开类型或属性。需要管理重套和增删块后的关联。前景若与背景同属一个容器，应把前景移到外层，或在背景和前景之间显式放置覆盖所有列的 PART_ShimmerLayer。

```xml
<Panel>
    <Grid ColumnDefinitions="*,20,*">
        <Border Classes.semantic-content="True" atom:AbstractSkeleton.IsShimmerBlock="True" />
        <Border Grid.Column="2" Classes.semantic-content="True" atom:AbstractSkeleton.IsShimmerBlock="True" />
    </Grid>
    <TextBlock Text="A" Margin="20,0" />
</Panel>
```

**C · 每个背景块单独绘制，宿主共用时间和坐标。** 参考 [Flutter 官方微光示例](https://docs.flutter.dev/cookbook/effects/shimmer-loading) 用祖先统一渐变范围、每个后代按相对偏移绘制。无需让前景和背景处于不同容器，适合交错的图标和占位块。每块都需独立绘制目标、位移和释放管理，块数增加时对象数量随之增加。必须保持同一宿主与相位。

```xml
<Grid ColumnDefinitions="*,20,*">
    <Border Classes.semantic-content="True" atom:AbstractSkeleton.IsShimmerBlock="True" />
    <Border Grid.Column="2" Classes.semantic-content="True" atom:AbstractSkeleton.IsShimmerBlock="True" />
    <TextBlock Text="A" Margin="20,0" />
</Grid>
```

**源码与实验。** 本地 /Users/chinboy/Projects/ReferenceProjects/Avalonia 12.2.1 的 TemplatedControl.ApplyTemplate、VisualTree/VisualExtensions.FindCommonVisualAncestor 和 Visual.Composition.cs 分别核对模板关联、共同祖先和合成顺序。/Users/chinboy/Projects/ReferenceProjects/ant-design dfe2d557a8 的 components/skeleton/Element.tsx 同样区分 root 与 content。Flutter 示例用于比较坐标策略，未将其运行机制视为 Avalonia 的实现保证。

外部编译 AXAML、Headless 和 Skia 实测。两版五个独立元素的专用样式均命中，圆角 7、描边 2，停播恢复 #12689A。144 × 48 的 SkeletonImage 和 SkeletonNode 从旧版 48 宽的内容块、前景中心 x=24，变为 144 宽、中心 x=72。无名行模板在 400 宽、60% 时旧版铺满 400，当前为 240；有名根两版都为 240。旧版命名内层时外层 400、内层 240，当前两层都为 240。外包 Border 组合实测在 400、300 宽时占位条为 240、180，固定 144 在 90 宽时收缩至 90。当前组合占位五个专用样式逐一命中，加载开关切换时目标数量 5 → 0 → 5，旧段落离树且模板父级清空。

双块模板在 v6.3.5 和当前版均复现右侧空白，两个专用样式目标仍均为圆角 7。实测仅有语义标记时样式生效而不扫光，仅有附加属性时参与扫光但未套用专用样式。重新套用模板后登记数量 2 → 1 → 2，旧节点脱离。原始场景加入左块上的绿色前景标识进行 30 帧对照。A 显式共同层、B 自动共同容器且前景在外，左右采样均随时间变化，前景 30 帧全部可见。B 将前景混放在共同容器时为 0/30，在前景前加入跨列 Panel 作为 PART_ShimmerLayer 后恢复 30/30。C 逐块原型在混放时也是 30/30，用两个合成视觉，A、B 各一个。

A 验证了显式方案，未实施缺少标记时的静态保护。B 的临时派生控件在模板应用时用实际共同祖先指定绘制目标。C 临时复用实际微光处理器并按横向位置偏移，使用不透明颜色。未验证动态增删块时的自动重选、复杂变换、透明合成和多主题回归。临时文件已清理。正式验收需复现原始双块、验证换模板和退场资源释放、静态及活动状态、前景层级与已有专用样式。

**补充评审 · 模板中的附加属性入口。** 上述 A、B、C 使用当前能编译的基类写法。建议将 B 优化为 B+，保留绘制层选择规则，桌面模板作者统一写 `atom:Skeleton.IsShimmerBlock`。只有自定义模板中自行绘制占位块的 Border 需要这个声明。普通应用配置沿用 199 的 IsShimmerEnabled。静态语义标记独立控制专用样式命中，不能代替微光登记，也不能通过启停微光隐式改变样式。

```xml
<Grid ColumnDefinitions="*,20,*">
    <Border Classes.semantic-content="True" atom:Skeleton.IsShimmerBlock="True"
            Background="{TemplateBinding Background}" />
    <Border Grid.Column="2" Classes.semantic-content="True" atom:Skeleton.IsShimmerBlock="True"
            Background="{TemplateBinding Background}" />
</Grid>
```

**验证与边界。** 上例为拟议的 SkeletonInput 控件模板片段。[共享基类](../../../src/AtomUI.Controls/Skeleton/AbstractSkeleton.cs) 当前在 AbstractSkeleton 上注册附加属性，公开字段和访问器均标注 EditorBrowsable(Never)。直接把前缀改成 [Skeleton](../../../src/AtomUI.Desktop.Controls/Skeleton/Skeleton.cs) 或 SkeletonInput，Avalonia 12.2.1 外部 AXAML 均报 AVLN2000。临时独立控件程序集验证，只有同名字段仍然失败，具体类声明 GetIsShimmerBlock(Border) 与 SetIsShimmerBlock(Border, bool) 后可编译。B+ 由现有桌面 Skeleton 对模板暴露访问器，IsShimmerBlockProperty 复用原有同一注册对象，状态、订阅及宿主判断均只保留一份。不新增公开类型，不在每个子控件重复声明。保留共享模板的跨程序集能力，桌面默认模板与文档统一采用具体类入口。

外部消费者编译后，400 DIP 宽的双块模板命中 SkeletonInputContentStyle 两次，圆角均为 7。30 帧内两侧采样颜色均有变化，停止后均恢复静态色。通过具体类访问器切换单块，登记数为 2 → 1 → 2。重新套用模板后旧块退出，新模板恢复两个样式目标。另测组合控件的 PlaceholderTemplate 仍是 internal，直接从外部赋值会在加载时抛 MethodAccessException，不作为此场景的公开替代入口。临时工程已清理，正式控件未修改。

**已确认 B+，已实施、已验证，已提交。** 保留 B 的自动图层选择与显式覆盖。桌面入口统一为 Skeleton.IsShimmerBlock，声明具体类访问器，复用同一附加属性，不新增公开类型。模板作者无需知道抽象基类，语义样式与微光登记仍可独立使用。保留普通调用者的 IsShimmerEnabled 和跨程序集模板能力。

### 201 Segmented 选中指示器的背景与阴影

**场景。** 日、周两项共用一个随选择移动的指示器。需要设置蓝色背景、关闭阴影、独立恢复两项默认值，允许应用样式、局部资源、绑定与外部模板。重点是入口名称与空值行为。普通应用不应查找模板节点。

**版本差异。** v6.3.5 的 [AbstractSegmented](../../../src/AtomUI.Controls/Segmented/AbstractSegmented.cs) 公开只读 DirectProperty 及 CLR 属性 EffectiveSelectedThumbBg、EffectiveSelectedThumbBoxShadows，实际写入属性为 internal。当前换成可读写的 IBrush? SelectedThumbBackground、BoxShadows SelectedThumbBoxShadows 和对应的 StyledProperty 字段。[桌面主题](../../../src/AtomUI.Desktop.Controls/Segmented/Themes/SegmentedTheme.axaml) 直接通过 Setter 提供 ItemSelectedBg 与 BoxShadowsTertiary，再绑定给一个 PART_SelectedThumb。[SegmentedThumb](../../../src/AtomUI.Controls/Segmented/SegmentedThumb.cs) 负责绘制，[选项主题](../../../src/AtomUI.Desktop.Controls/Segmented/Themes/SegmentedItemTheme.axaml) 负责选中文字和图标前景。轨道 Background、指示器填充与选项的悬停底色彼此独立。

旧版桌面子类通过 OnAttachedToVisualTree、OnDetachedFromVisualTree、OnPropertyChanged 维护单独的资源订阅，当前已取消这层订阅。容器语义标记由准备容器时转到已有的 PrepareSegmentedItem 扩展点，框架生命周期方法仍可重写。当前还在基类重写 ContainerForItemPreparedOverride、OnCreateAutomationPeer，选项重写 OnKeyDown、OnCreateAutomationPeer。这些声明变化没有新增同名的外部配置入口。各案均保留语义样式与单一指示器。以下示例是相同的 Segmented 属性片段，省略相同子项。

**共同约定。** 通过现有 Segmented 设置，保留可变画刷、样式、动态资源、编译绑定和模板读取能力。不引入新类型或附加属性。清除本地值后按 [Avalonia 属性优先级](https://docs.avaloniaui.net/docs/properties/value-precedence) 重新取值，应用样式仍可优先于主题。显式 Transparent 为透明填充，BoxShadows 的 none 表示无阴影。不同于颜色和阴影，运行时圆角还受项目、形状与几何限制，保留独立只读的有效圆角结果。控件无选择时隐藏指示器，不清除配置值。

**A · 保留 SelectedThumb 命名及当前行为。** 与当前 SelectedThumbCornerRadius、SelectedThumbBorderBrush、SelectedThumbBorderThickness 同一系列，模板作者容易对应 SegmentedThumb。显式 null 取消填充，默认值 BoxShadows 取消阴影。代价是应用开发者要认识 Thumb 术语，该部件实际承担移动的选中指示作用，与 IndicatorMotionMode 的命名分开。Flutter 的 [CupertinoSlidingSegmentedControl](https://api.flutter.dev/flutter/cupertino/CupertinoSlidingSegmentedControl-class.html) 也采用 thumbColor。

```xml
<atom:Segmented SelectedThumbBackground="#2356AF" SelectedThumbBoxShadows="none"
                IndicatorMotionMode="Slide" />
```

**B · 统一用 Indicator，直接读取生效值。** 把 SelectedThumbBackground、SelectedThumbBoxShadows、SelectedThumbBorderBrush、SelectedThumbBorderThickness、SelectedThumbCornerRadius、EffectiveSelectedThumbCornerRadius 与注册字段依次改成 IndicatorBackground、IndicatorBoxShadows、IndicatorBorderBrush、IndicatorBorderThickness、IndicatorCornerRadius、EffectiveIndicatorCornerRadius。沿用现有 IndicatorMotionMode。外部属性仍为 IBrush? 与非可空 BoxShadows。有效值直接用于模板，空画刷取消填充，阴影可单独保留。不引入两份有效值。参考 [Flutter NavigationBar 的 indicatorColor](https://api.flutter.dev/flutter/material/NavigationBar/indicatorColor.html) 描述选中指示区域的方式。代价是单向绑定返回 null 时不会自动重取主题色，需清除覆盖或有条件地应用样式。模板作者仍可使用原有 SegmentedThumb 和 PART_SelectedThumb，未新增名称别名。

```xml
<atom:Segmented IndicatorBackground="#2356AF" IndicatorBoxShadows="none"
                IndicatorMotionMode="Slide" />
```

```csharp
segmented.ClearValue(Segmented.IndicatorBackgroundProperty);
segmented.ClearValue(Segmented.IndicatorBoxShadowsProperty);
```

**C · 同样使用 Indicator，区分请求与主题计算结果。** 背景和阴影输入为 IBrush?、BoxShadows?，有效输入为 null 时回退对应主题 Token。非空 Transparent、none 分别关闭填充和阴影。参照 Flutter 指示器颜色的空值主题回退，以及 AtomUI 的有效圆角计算。适合 ViewModel 经常在显式值和自动之间切换的场景。为保留外部模板和实际值观察能力，需要增加只读 EffectiveIndicatorBackground 与 EffectiveIndicatorBoxShadows。绑定返回 null 会覆盖普通样式的请求，直接取主题，和清除该绑定的局部值不同。其余指示器属性采用 B 的命名。

```xml
<atom:Segmented IndicatorBackground="{Binding Fill}" IndicatorBoxShadows="{Binding Shadow}"
                IndicatorMotionMode="Slide" />
```

```csharp
// 直接赋值时，非空的空阴影集合关闭阴影。
segmented.IndicatorBackground = new SolidColorBrush(Color.Parse("#2356AF"));
segmented.IndicatorBoxShadows = default(BoxShadows);
// 显式 null 让两项回到主题。
segmented.IndicatorBackground = null;
segmented.IndicatorBoxShadows = null;
```

**旧模板承接。** v6.3.5 的 `Background="{TemplateBinding EffectiveSelectedThumbBg}"` 和 `BoxShadows="{TemplateBinding EffectiveSelectedThumbBoxShadows}"` 读取的是用于绘制的值。A 改绑 SelectedThumbBackground 和 SelectedThumbBoxShadows，B 直接绑定 IndicatorBackground 和 IndicatorBoxShadows，C 绑定 EffectiveIndicatorBackground 和 EffectiveIndicatorBoxShadows。A、B 的设置入口本身已能读回并订阅生效值，额外同值只读入口没有独立职责。失去的是对调用方只读的限制，当前可通过控件设置与清除覆盖。C 的请求和效果可能不同，才需要两套入口。

**边界缺陷。** 旧版从资源字典读取 IBrush、Color、可解析的颜色字符串以及 BoxShadows 或可解析的阴影字符串。当前直接写入局部资源字典的字符串会分别在 IBrush 和 BoxShadows 上抛 InvalidCastException。以下为分别复现的输入，常规 AXAML 属性字面量正常。三案均要求在资源进入强类型属性前恢复合法文本的转换，保留无效文本的安全处理，避免在控件公开属性上增加 string 重载。保留主题动态更新与清除回退。

```csharp
scope.Resources[SegmentedTokenKind.ItemSelectedBg] = "#1274BC";
var key = ControlTokenResourceKey.Global(SegmentedTokens.Identity, SharedTokenKind.BoxShadowsTertiary);
scope.Resources[key] = "0 4 0 0 #FFFB5801";
```

**证据。** 本地 /Users/chinboy/Projects/ReferenceProjects/ant-design dfe2d557a8 的 components/segmented/style/index.ts 以 itemSelectedBg 和 boxShadowTertiary 构成选中区域。/Users/chinboy/Projects/ReferenceProjects/flutter abaf9c52378 的 cupertino/sliding_segmented_control.dart 在滑动分段上使用 thumbColor，material/navigation_bar.dart 将 indicatorColor、indicatorShape 与选中项关联并实现颜色回退。/Users/chinboy/Projects/ReferenceProjects/Avalonia 12.2.1（f82550b9cd）的 Media/BoxShadows.cs 将 none 解析为空值结构体。

两版外部编译 AXAML、Headless 和 Skia 在宽 400、内距 8、关闭过渡下切换选项，指示器横坐标从 8 移至 200。默认白色与三层阴影，强类型局部资源改为绿色与一层阴影，控件读值、模板和像素同步。旧版资源字符串成功绘制 #1274BC 与 #FB5801，新版分别抛异常。当前设置 null 后露出轨道底色 #EEEEEE，仍可见单独设置的阴影，none 移除阴影。

B、C 临时派生控件使用编译 AXAML、真实 SegmentedThumb 和模板绑定。显式 #2356AF 与 none、清除本地值显示样式 #3366CC、移除样式后显示当前局部 Token #1D8A67，三步均符合预期。B 的空背景绑定露出轨道，C 的空背景绑定取 #1D8A67 而非应用样式蓝色。两案均支持原位改变画刷颜色，保留绑定时 ClearValue 后再次通知仍会应用绑定值。C 的 Transparent 和 none 可以显式关闭两项效果。临时工程已清理，未实施正式更名、资源文字转换及多主题验收。

**已确认 B，已实施、已验证，已提交。** 采用共同约定和 B，使用 IndicatorMotionMode 的术语统一应用入口。模板直接绑定 IndicatorBackground 与 IndicatorBoxShadows，不重复提供同值只读属性。null 取消填充、none 关闭阴影，清除本地值按样式优先级回退。保留实际圆角、选项前景、内部 SegmentedThumb 与 PART_SelectedThumb 契约。恢复颜色和阴影资源字符串的转换。

### 202 Rate 初始评分与绑定优先级

**场景。** 独立评分可用 3 星作为初值，用户仍可编辑。编辑已有数据时，绑定可能提供 0、空值或者稍后才就绪。初始化不能把控件的预设分数当成用户评分写回。清空、重新挂载和数据源切换必须区分。预览、提交事件和 NewValue 的可写性留给 203。

**两版差异。** [AbstractRate](../../../src/AtomUI.Controls/Rate/AbstractRate.cs) 的 Value、DefaultValue 及注册字段均为 double。Value 仍默认双向绑定并启用数据校验。v6.3.5 的 Value 注册默认 NaN，OnInitialized 把 NaN 替换成 DefaultValue，显式 0 一直优先。当前注册默认 0，仅在 !IsSet(ValueProperty) 且 DefaultValue != 0 时应用预设。显式 NaN 归零，Count 最小 0，评分限制到 0 至 Count，按整星或半星就近取值，中点向上，调整星数与步长时重新计算。当前表单写 null 由原先可能抛异常改为清零。保留数值限制和步长约定。变更时区分预设赋值和已有评分的规范化。

**实际缺陷。** 外部编译 AXAML 在两版都复现了以下情况。Rating 为 double? 且初始 null，控件显示 3 星，并向源写入一次 3。当前版在 OnInitialized 前 IsSet 为 false，但 BindingOperations.GetBindingExpressionBase 已能取到有效表达式。DataContext 尚未提供时也会暂时显示 3 星，随后才换成绑定值。单凭 IsSet 无法证明调用方没有配置 Value。

```xml
<atom:Rate DefaultValue="3" Value="{Binding Rating}" />
```

**A · 保留一次性 DefaultValue，补齐绑定优先级。** 沿用 double Value、double DefaultValue 和注册字段，与 085 确认的初值原则一致。只在首次初始化且没有 Value 有效设置、没有绑定表达式时使用预设。显式零分、样式值、绑定和表单已提供的值优先，未就绪的绑定也不得写入预设。初始化后改 DefaultValue、清空评分、清除本地值、重挂或重套模板均不再执行预设。ClearValue 仍允许现有样式重新生效。参考 [Ant Design Rate](https://ant.design/components/rate/) 将初值和当前值分开，绑定细节按 Avalonia 设计。优点是预设可通过样式或绑定独立提供，用户编辑后不会因预设变化而覆盖。代价是需要区分两个属性，非可空数字无法原生区分未评与零分。绑定 double? 时用 [TargetNullValue](https://docs.avaloniaui.net/docs/data-binding/data-binding-syntax) 将空值显示为 0，避免类型转换校验错误。

```xml
<atom:Rate DefaultValue="3" />
<atom:Rate Value="{Binding Rating, TargetNullValue=0}" />
```

**B · 统一使用 double Value。** 删除 DefaultValue 和注册字段。固定初值写入 Value，动态初值放在 ViewModel，需要只读一次源时可设 OneTime，表单初始值归已有 Form.InitialValues 或 FormItem.InitialValue 管理。参照 [Avalonia RangeBase.Value](https://api-docs.avaloniaui.net/docs/P_Avalonia_Controls_Primitives_RangeBase_Value)。简单页面只有一个值入口，默认 0。代价是属性来源只剩一个，不能等价承接独立的一次性初值；OneTime 在 DataContext 替换后会重新求值。需要跨数据源保留本地编辑时必须由调用者另行保存。未证明原职责完全冗余，不建议删除。

```xml
<atom:Rate Value="3" />
<atom:Rate Value="{Binding Rating, TargetNullValue=0}" />
<atom:Rate Value="{Binding InitialRating, Mode=OneTime}" />
```

**C · 可空评分，分开表示未评与零分。** 将 Value 与 DefaultValue 及注册字段改成 double?，默认 null，保留 A 的一次性优先级。未评分、清除和表单空值对应 null，显式 0 仍是数值。两者显示均为空星，键盘从空值按零起步。参考 [Material UI Rating](https://mui.com/material-ui/api/rating/) 的可空评分与初值，以及 [Avalonia NumericUpDown.Value](https://api-docs.avaloniaui.net/docs/P_Avalonia_Controls_NumericUpDown_Value)。适合问卷和必填校验，空源可以直接绑定。代价是需要同步表单和 203 的事件值语义。非可空双向源无法接受清除产生的 null，需使用可空属性或显式映射。

```xml
<atom:Rate DefaultValue="3" />
<atom:Rate Value="{Binding Rating}" />
<atom:Rate Value="0" />
```

**证据与限制。** 使用本地 /Users/chinboy/Projects/ReferenceProjects/ant-design 的 components/rate/index.tsx 与说明，/Users/chinboy/Projects/ReferenceProjects/Avalonia 12.2.1 的 Primitives/RangeBase.cs、PropertyStore/ValueStore.cs、Data/BindingOperations.cs 和 StyledElement.cs。IsSet 检查有效值记录，绑定表达式单独查询。[Gallery](../../../controlgallery/AtomUIGallery/ShowCases/DataEntry/Rate/Views/RateShowCase.axaml) 既使用 DefaultValue 也使用 Value 绑定。[表单](../../../src/AtomUI.Controls/Form/AbstractFormItem.cs) 自己管理初始化和重置。

以 Avalonia 12.2.1 外部编译 AXAML 和 Headless 检查实际星项、绑定源写入次数与表单读写。显式 0、样式 0、绑定 0 均保留。DefaultValue=3 且 Value=NaN 时旧版为 3、当前为 0。Count=3 且 Value=6 时两版均显示三颗星，旧版仍读到 6，当前读到 3。2.5 在整星下当前为 3，开启半星后无绑定时恢复 2.5。源为 6.5 且 Count=8、半星开启，两种 AXAML 属性顺序都显示 6.5，无回写。源为 6.5 且上限为 5 时当前会回写 5 一次，降低上限还会继续回写，恢复上限不能找回原始输入。此行为独立于 DefaultValue，不把初值保护当成对所有规范化回写的保证。

A 的临时派生控件在检测到已有绑定时跳过预设，延迟源显示 0、可空源仍为 null，预设回写次数为 0。只跳过预设时非可空属性对空源仍有校验错误，加 TargetNullValue=0 后消失。实际键盘右键可把 0 改为 1 并回写，清空后为 0，重挂不回填。B 用现有 Value 路径直接验证，初值绑定 3，键盘修改为 4 后切换到初值为 2 的另一个 DataContext，DefaultValue 方案仍为 4，OneTime 方案变为 2。C 临时可空属性原型接入真实 Rate 进行显示和键盘输入验证。null 和 0 分均显示空星但读值不同，清空可空源写 null 一次，半星模式右键写 0.5。对非可空 double 源执行同样清空时源仍为 3.5，控件为空且产生校验错误。临时工程已清理，未正式修改 Rate 或事件契约。

**已确认 C，已实施、已验证，已提交。** Value、DefaultValue 和注册字段采用 double?，默认 null。只有首次初始化且既无 Value 设置也无绑定时应用初值。显式 null、0、样式和未就绪的绑定均优先，不回写初值。清除、表单空值与未评分用 null，0 保留数值语义，键盘从空值按零起步。有效数字沿用范围和步长规则，默认双向绑定与校验保留。非可空绑定源清空时需显式映射，事件的可空语义由 203 决定。

### 203 Rate 悬停预览与评分变更通知

**场景。** 已评 3 星，旁边的标签跟随实际亮星变化。移到第二颗星的左半和右半应分别显示 1.5 与 2，离开恢复 3，悬停不写入 ViewModel 或表单。点击确认后才改变已提交值。沿用 202 C，显式 0 与未评分 null 分开，允许清除时重复选择同一分数清为 null。

**实际差异。** 两版 [AbstractRate](../../../src/AtomUI.Controls/Rate/AbstractRate.cs) 均公开 ValueChanged、HoverValueChanged 和 [RateValueChangedEventArgs](../../../src/AtomUI.Controls/Rate/RateValueChangedEventArgs.cs)。v6.3.5 对显示值变化发送 HoverValueChanged，参数使用最后一颗亮星的零基索引，未选为 -1；普通程序赋值也会触发。当前版用星数，单纯改值只发 ValueChanged，但只在预览改变显示分数时报告悬停。移到已选分数再离开不会通知，点选当前预览分数也缺少预览结束通知。当前 NewValue 由可写改为只读。受保护的 HandlesPointerRating、GetPointerValue 和 CommitPointerValue 仍在，当前通过路由输入覆盖和实际命中判断按下、移动、释放与取消，派生类仍需调用相应基类实现。

**三案共同建议。** ValueChanged 表达已提交的 Value 发生变化，包括指针、键盘、表单和程序设置。它不保证一定来自用户。悬停不提交，预览取消不更改评分。两个事件都用现有 RateValueChangedEventArgs，构造函数和只读 OldValue、NewValue 统一用 double?，非空时单位为星，保留半星。需要下标的调用者可用 `int index = e.NewValue is double stars && stars > 0 ? (int)Math.Ceiling(stars) - 1 : -1;`。移入相同半星区域不重复通知。结束交互、预览关闭、变只读、离树、清空和改值时清除过期预览。同步更新 [性能示例](../../../tools/performances/AtomUI.Performance/Suites/Rate/RateScenarios.cs) 的可空判断和索引转换。初始化规则仍按 202。

**写入与顺序。** 旧版 `e.NewValue = 4.5;` 只能改变同一事件后续处理器收到的参数，不能更正控件、表单或绑定源。建议保持只读。更正业务评分应更新绑定源，或在需要保留现有绑定时使用 `rate.SetCurrentValue(Rate.ValueProperty, (double?)4.5);`，这会产生新的真实变更而非改写历史。只想加工文案时在处理器内转换。后续订阅者不再能被前一个处理器改写参数。参考 Avalonia 12.2.1 的 RangeBaseValueChangedEventArgs。当前在 ValueChanged 中同步更正时，后续订阅者可能先收到更正结果再收到旧分数，表单重复报告最终值。三案都要保证按发生顺序通知，清理过期的预览恢复通知，同一轮嵌套更正后表单读取最终值一次。无新增可取消事件或事件参数类型。

**A · 延续预览引起的显示值通知。** HoverValueChanged 按显示分数变化通知，进入 1.5 星报 3 → 1.5，离开报 1.5 → 3。应用可以用同一个处理器更新文案，必须同时监听两类事件。优点是无需增加属性，相同显示分数不重复刷新。缺点是只靠事件无法知道用户是否仍在预览，订阅中途也不能立即读取当前预览。[Ant Design Rate](https://ant.design/components/rate/) 区分悬停和改值，回退到已提交值的细节沿用当前 AtomUI 逻辑。

```csharp
void ShowScore(object? sender, RateValueChangedEventArgs e)
{
    label.Text = e.NewValue?.ToString("0.#") ?? "未评分";
}
label.Text = rate.Value?.ToString("0.#") ?? "未评分";
rate.HoverValueChanged += ShowScore;
rate.ValueChanged += ShowScore;
// 视图卸载时
rate.HoverValueChanged -= ShowScore;
rate.ValueChanged -= ShowScore;
```

**B · 公开只读 HoverValue，事件只报告预览状态。** 通过同名只读 DirectProperty 暴露 double? HoverValue。无预览为 null。进入 1.5 星报 null → 1.5，离开报 1.5 → null，包括预览分数等于已提交值的情况。参考 [Material UI Rating 的悬停反馈](https://mui.com/material-ui/react-rating/#hover-feedback)，将示例中应用需要保存的悬停状态放到控件。可以直接把提示绑定到预览值，随时读取预览是否存在。需要让常驻文案显示当前亮星时，调用者仍要合并两个值并跟踪两类通知。

```csharp
void ShowScore(object? sender, RateValueChangedEventArgs e)
{
    label.Text = (rate.HoverValue ?? rate.Value)?.ToString("0.#") ?? "未评分";
}
label.Text = (rate.HoverValue ?? rate.Value)?.ToString("0.#") ?? "未评分";
rate.HoverValueChanged += ShowScore;
rate.ValueChanged += ShowScore;
// 视图卸载时
rate.HoverValueChanged -= ShowScore;
rate.ValueChanged -= ShowScore;
```

**C · 公开只读 DisplayValue，事件分开报告预览和提交。** 采用 B 的纯预览事件，改为公开只读 double? DisplayValue 和对应只读 DirectProperty，内部根据预览值或已提交值统一计算，不再额外公开 HoverValue 或 DisplayValueChanged。悬停到已选分数再离开仍两次通知预览状态，显示值未变时不重复发布属性通知。提交同一预览分数时先报告 ValueChanged，再报告预览结束，不短暂恢复旧值。参考 [Qt QAbstractSlider](https://doc.qt.io/qt-6/qabstractslider.html#sliderPosition-prop) 区分显示位置和已提交值，以及 [Avalonia 只读属性](https://docs.avaloniaui.net/docs/custom-controls/defining-properties)。标签可直接绑定。代价是要单独知道是否处于同分预览时，需跟踪 HoverValueChanged，单看 DisplayValue 无法区分。只显示已提交评分时继续绑定 Value。

```xml
<StackPanel>
    <atom:Rate x:Name="Score" IsAllowHalf="True" Value="{Binding Rating}" />
    <TextBlock Text="{Binding #Score.DisplayValue, TargetNullValue='未评分'}" />
</StackPanel>
```

**依据与验证。** 本地 /Users/chinboy/Projects/ReferenceProjects/ant-design 的 components/rate/index.tsx 接入 @rc-component/rate，底层 [Rate.tsx](https://github.com/react-component/rate/blob/master/src/Rate.tsx) 维护独立的 hoverValue，退出时清空。本地 /Users/chinboy/Projects/ReferenceProjects/Avalonia 12.2.1 的 Primitives/RangeBase.cs 与 RangeBaseValueChangedEventArgs.cs 提供变更后通知和构造阶段确定的新旧值。/Users/chinboy/Projects/ReferenceProjects/qtbase 4adcacbd03 的 src/widgets/widgets/qabstractslider.cpp 分别提供 sliderPosition 与 value，关闭跟踪后可先移动、后提交。

外部编译 AXAML、Avalonia Headless 在两版真实星项上从 3 星移到第二颗星左 25%、右 75%、空隙。旧版悬停参数为 2 → 1、1 → 1、1 → 2，当前版为 3 → 1.5、1.5 → 2、2 → 3。程序更新 0 → 3 时旧版还发 -1 → 2 的悬停事件，当前仅发 ValueChanged 和表单通知。旧版在处理器把 3 改为 4.5，后续处理器读到 4.5，控件、表单和 ViewModel 仍为 3。当前外部编译赋值报 CS0200。另测预览 1.5 时把评分从 3 改为 3.5，处理器再改为 4。当前后续订阅者先读到 4，再读到 3.5，表单两次报 4，预览结束还报 3.5。

临时派生原型把 202 的可空状态接入真实 Rate 的命中、键盘及星项，分别验证 A 的事件语义与 B、C 的两种绑定输出。3 星进入同分及离开，A 无通知，B、C 收到 null → 3 → null，显示文字保持 3。预览 1.5 时源保持 3；点击后只写回 1.5 一次，显示值未重复通知。再点同分清为 null，向右方向键可从未评分写入 0.5。显示文字区分 0 与未评分，空隙、关闭预览、只读切换、跨星取消均恢复已提交值。直接写入候选只读属性被拒绝。排队发送变更快照的原型按 3.5、4 顺序通知，最终显示 4 且只报告一次预览结束。原型仍基于现有正式控件，未完成共享基类、正式表单的嵌套更正通知与绑定重挂全链路验证。临时工程已清理。

**已确认 C，已实施、已验证，已提交。** 按共同约定、写入与顺序及 C 执行。DisplayValue 由内部预览与已提交值统一计算，通过只读 DirectProperty 发布，不另增 HoverValue 或 DisplayValueChanged。悬停进入和退出同分值也通知预览变化，已提交值只在实际变化时通知。保持参数快照只读，修复嵌套更正导致的乱序和重复表单通知。

### 204 Badge 可见性输入与实际显示条件

**场景。** 未读消息徽标绑定显示偏好。关闭徽标仍保留入口，未读数改变不改偏好；为零时默认隐藏计数，可允许显示 0。旁边的状态提示需要知道当前是否显示徽标。独立徽标、挂在目标上的徽标都要支持。基类和圆点描边另见 205。

**两版差异。** v6.3.5 的 CountBadge、DotBadge、RibbonBadge 通过 BadgeIsVisible 和 BadgeIsVisibleProperty 控制指示器，默认 true。当前均更名为 IsBadgeVisible 与 IsBadgeVisibleProperty，保留 StyledProperty<bool>。旧版 AbstractCountBadge.SetupShowZero 在挂载和内容变化时改写开关，独立模式下还会修改控件自己的 IsVisible。当前 [AbstractOverlayBadge](../../../src/AtomUI.Controls/Badge/AbstractOverlayBadge.cs) 与 [AbstractRibbonBadge](../../../src/AtomUI.Controls/Badge/AbstractRibbonBadge.cs) 分开处理外部意图和内部呈现。保留此修复，不能将显示条件再写回输入或绑定源。

**共同约定。** IsVisible 控制整个控件，徽标开关只控制指示器，隐藏它不改变目标的布局和交互。沿用 [CountBadge](../../../src/AtomUI.Controls/Badge/AbstractCountBadge.cs) 的规则。Content 为 null 时看 Count > 0 或 IsZeroVisible；负数按 0 处理，OverflowCount 只改变文案。空字符串隐藏，其余非空自定义对象替代计数，仍受开关控制。DotBadge 的圆点不依赖文字，RibbonBadge 沿用原有文本与缎带呈现规则。控件未提供 DecoratedTarget 时仍可独立显示。若已设置目标后单独隐藏它，三案均建议同步隐藏指示器，不残留失去锚点的徽标。重新显示或换目标时按最新条件恢复，旧目标必须解除关联。显示偏好、整体显隐、内容和实际节点存在是不同状态。

**A · 只提供 IsBadgeVisible 输入。** 保留当前接口。[Flutter Badge.isLabelVisible](https://api.flutter.dev/flutter/material/Badge/isLabelVisible.html) 也将子内容与标签开关分离，[Ant Design](https://ant.design/components/badge/) 和 [Material UI Badge](https://mui.com/material-ui/react-badge/) 将零值显示作为独立条件。适合只需要切换徽标，不要求其他 UI 跟踪其状态的场景。外部如需同步提示，要重复计算内容规则，且只看这些输入仍无法判断宿主和显示层状态。

```xml
<atom:CountBadge x:Name="Unread" Count="{Binding UnreadCount}" IsBadgeVisible="{Binding ShowBadge}">
    <Button Content="消息" />
</atom:CountBadge>
```

```csharp
bool requested = Unread.IsBadgeVisible && (Unread.Content switch
{
    null => Unread.Count > 0 || Unread.IsZeroVisible,
    string text => text.Length > 0,
    _ => true
});
```

**B · 保留 IsBadgeVisible，新增只读 IsEffectiveBadgeVisible。** 在三个现有控件上提供同名只读 bool DirectProperty，复用内部显示判断。调用方不用追踪内部类型。[Button.IsEffectiveIconVisible](../../../src/AtomUI.Desktop.Controls/Buttons/Button.cs) 已分离配置与结果，参照 158。徽标还需考虑挂载、宿主及祖先显隐、目标显隐和所需显示层是否可用。全部满足并有可显示内容时为 true，开始隐藏即为 false，快速反转立即恢复。它表示当前是否应显示，不承诺某一帧像素已经出现或消失。结果未变不发通知，转为独立模式时避免因内部重建产生假切换。代价是增加一个较长的只读属性，需要同步目标与显示环境变化。

```xml
<StackPanel>
    <atom:CountBadge x:Name="Unread" Count="{Binding UnreadCount}" IsBadgeVisible="{Binding ShowBadge}">
        <Button Content="消息" />
    </atom:CountBadge>
    <TextBlock Text="徽标已开启" IsVisible="{Binding #Unread.IsEffectiveBadgeVisible}" />
</StackPanel>
```

**C · IsBadgeEnabled 控制开关，IsBadgeVisible 只读跟踪指示器的呈现生命周期。** 用 bool IsBadgeEnabled 作为输入，默认 true。命名参照 [FloatButton](../../../src/AtomUI.Controls/FloatButton/AbstractFloatButton.cs) 的徽标开关。IsBadgeVisible 为只读 bool DirectProperty，在可见环境中实际挂载指示器后为 true，退出动画完成并移除时为 false。参考 [WPF UIElement.IsVisible](https://learn.microsoft.com/en-us/dotnet/api/system.windows.uielement.isvisible) 区分配置与计算结果的机制，退出动效时机为本案设计。适合伴随界面需要等退场结束再隐藏的场景。代价是输入容易与 IsEnabled 混淆，结果受动画和节点重建影响。需对同一轮换目标过程的拆卸和重建合并通知，且挂载不等同于像素可见。

```xml
<StackPanel>
    <atom:CountBadge x:Name="Unread" Count="{Binding UnreadCount}" IsBadgeEnabled="{Binding ShowBadge}">
        <Button Content="消息" />
    </atom:CountBadge>
    <TextBlock Text="徽标显示中" IsVisible="{Binding #Unread.IsBadgeVisible}" />
</StackPanel>
```

**依据与验证。** 本地 /Users/chinboy/Projects/ReferenceProjects/ant-design dfe2d557a8 的 components/badge/Badge.tsx 分开处理 showZero、dot、内容及退出时的展示缓存。/Users/chinboy/Projects/ReferenceProjects/flutter abaf9c52378 的 packages/flutter/lib/src/material/badge.dart 在关闭标签时保留 child。/Users/chinboy/Projects/ReferenceProjects/Avalonia 12.2.1 的 Visual.IsEffectivelyVisible 包含祖先状态，变更事件为 internal。AtomUI 已有 [AncestorVisibilityTracker](../../../src/AtomUI.Controls/Badge/AncestorVisibilityTracker.cs) 与 [TrackEffectiveVisibility](../../../src/AtomUI.Core/Controls/VisualExtensions.cs)。[BadgeMotionSession](../../../src/AtomUI.Controls/Badge/BadgeMotionSession.cs) 在开始隐藏时改变目标，显示节点可延后移除。

外部编译 AXAML、Headless、Skia 真实控件。初始开关为 true、Count 为 0 时旧版向双向源写入 false 一次；设为 5、手动关闭、再设为 6，旧版重新打开并回写 true，当前仍关闭。整段操作涵盖内容、零值、重新挂载，两版分别回写 11 和 0 次。单向绑定在旧版也可能被覆盖。独立徽标设 IsVisible=false 后改变计数，旧版会重新显示，当前保持隐藏。仅关徽标时数字、圆点和缎带的被装饰目标分别保持 72 × 40、60 × 32、166 × 50。当前空字符串隐藏，单个空格及作为 Content 的整数 0 显示。隐藏祖先后目标与指示器均不可见。

目标单独设 IsVisible=false 时，两版数字徽标的宿主宽度均从 72 变为 0，目标消失，徽标红色区域却从 x=152…171 移至 x=80…99。当前三个控件的目标尺寸均归零后仍有红色像素。只关显示开关且禁用动效时则没有残留。该缺陷属于目标状态同步，不能以取消独立徽标能力规避。

B、C 使用临时外层原型将请求、目标显隐和真实 CountBadge 的显示生命周期联动，验证只读属性与编译绑定。零值、空内容、显示 0、父级显隐、目标切换、重挂都得到预期结果，旧目标不再影响当前结果，绑定源写入次数为 0，直接写结果属性被拒绝。退出期间 B 立即为 false，C 等节点移除后变为 false。快速撤销隐藏时 B 报告 false → true，C 保持 true。从装饰模式转为独立模式且仍有内容时 B 无重复通知，C 原型因重建节点额外通知两次。临时工程已清理。正式控件未更改。实施需验证三种控件、无可用装饰层、退出中隐藏或更换目标、跨层可见性与订阅释放。

**已确认 B1，已实施、已验证，已提交。** 按 B 和 B1 执行。三个控件的 IsBadgeVisible 默认 true，只有 CountBadge 提供 IsZeroVisible，默认 false。只读结果 IsEffectiveBadgeVisible 综合内容、零值、显示开关、挂载、有效可见性、目标和所需显示层，退出开始即为 false。统一内部判断，不回写输入。临时关闭徽标保留零值偏好。未设置目标时正常独立显示，已设置目标被单独隐藏时同步隐藏徽标。

**B1 · 两个输入，一个结果。** 保留 bool IsBadgeVisible（默认 true）和 CountBadge 独有的 bool IsZeroVisible（默认 false）。应用可独立绑定或在样式里指定零值偏好，临时关闭后重新开启，无需保存和恢复策略。读取和联动只用 IsEffectiveBadgeVisible。代价是定制两项时需要声明两个属性。[Gallery](../../../controlgallery/AtomUIGallery/ShowCases/DataDisplay/Badge/Views/BadgeShowCase.axaml) 使用同一开关令各独立徽标的计数在正数与零间切换，其中一项保留零，其他项隐藏零。[Material UI Badge](https://mui.com/material-ui/react-badge/) 同样分开处理 invisible 和 showZero。

```xml
<atom:CountBadge x:Name="Unread" Count="{Binding UnreadCount}"
                 IsBadgeVisible="{Binding ShowBadge}" IsZeroVisible="{Binding ShowZero}" />
<TextBlock IsVisible="{Binding #Unread.IsEffectiveBadgeVisible}" Text="徽标显示中" />
```

**B2 · 用可空布尔值合并。** CountBadge 的 bool? IsBadgeVisible 默认 null，自动隐藏 0，true 包含零分支，false 隐藏。用 `IsBadgeVisible="True"` 承接显示零的静态场景，清除本地值回到样式或自动。参考 [TourStep](../../../src/AtomUI.Desktop.Controls/Tour/TourStep.cs) 的可空覆盖模式。属性少，但普通布尔绑定 true 会把零值一起打开。要维持独立偏好就需要调用方合成状态并转发变化通知。与 DotBadge 共用的原布尔注册也需要调整，其他两种徽标没有独立的零值语义。

```xml
<atom:CountBadge Count="{Binding UnreadCount}" IsBadgeVisible="{Binding BadgePolicy}" />
```

```csharp
public bool? BadgePolicy => !ShowBadge ? false : ShowZero ? true : null;
```

**B3 · 显式三态模式。** 用 BadgeVisibility 代替两个输入，Auto 按计数判断，Always 允许零，Never 隐藏。静态写法直观。参考 [WindowTitleBarLogoVisibility](../../../src/AtomUI.Desktop.Controls/WindowTitleBar/WindowTitleBarLogoVisibility.cs) 的三种取值。仍需合成两个独立绑定，额外引入枚举类型，无法将原 bool 直接绑定为同义模式。同一属性的实例绑定也会盖住样式提供的零值偏好。

```xml
<atom:CountBadge Count="{Binding UnreadCount}" BadgeVisibility="{Binding Mode}" />
```

```csharp
public BadgeVisibility Mode => !ShowBadge ? BadgeVisibility.Never
    : ShowZero ? BadgeVisibility.Always : BadgeVisibility.Auto;
```

**补充验证。** 临时外部编译 AXAML、Avalonia 12.2.1 Headless 与实际 CountBadge。B1 使用现有两个输入，B2、B3 用临时属性把候选值映射到现有显示逻辑。计数为 0，允许显示且不显示零时，B1 隐藏；B2 直接绑定非空 bool 则显示 0。关闭再开启仍有同样差异。ViewModel 按上面公式合成策略并在两项偏好变化时发通知后，B2、B3 与 B1 在正数、零、负数按零处理、显示零、隐藏恢复、非空内容和空字符串下结果一致。两者清除显式显示零的设置后均恢复自动隐藏。临时工程已清理，未变更产品 API。当前没有证据表明两个输入的职责重复。

### 205 Badge 共享基类与圆点默认描边

**场景。** 数字和圆点需要在同一处关闭外环，也要能在单个控件上覆盖样式、清除后跟随最新主题。缎带沿用 204 B1 的目标与可见性契约，但不支持圆点外环和这套进出动画。常规示例使用 CountBadge、DotBadge、RibbonBadge 三个具体类型。

**两版差异。** v6.3.5 的 AbstractCountBadge、AbstractDotBadge 分别直接继承 Control、实现 IMotionAwareControl。当前二者从新增的 public abstract [AbstractOverlayBadge](../../../src/AtomUI.Controls/Badge/AbstractOverlayBadge.cs) 继承这两项能力。DecoratedTarget、Offset、IsBordered、IsBadgeVisible（原 BadgeIsVisible）、IsMotionEnabled、ShowMotion、HideMotion 及注册字段都在新基类上，DecoratedTarget 仍是 AXAML 内容属性。旧版 IsMotionEnabled 已共享注册，其余相应字段从分开声明变为继承同一字段。现有代码仍可用具体类型读写和绑定这些属性，按 DeclaredOnly 枚举成员或匹配 DeclaringType 的工具必须处理继承。[AbstractRibbonBadge](../../../src/AtomUI.Controls/Badge/AbstractRibbonBadge.cs) 仍独立。

新基类的构造函数与内部装饰器工厂为 private protected，外部应用不能直接派生新的可实例化装饰器。旧版两种抽象控件也有外部不能实现的工厂。外部仍可派生三个桌面具体控件，并覆盖继承的挂载、卸载及属性变更回调，调用 base 保持生命周期。桌面构造函数改为隐式生成后仍公开无参构造。旧版 CreateBadgeAdorner、CreateDotBadgeAdorner、SetupTokenBindings、NotifyDecoratedTargetChanged 及目标所有权协作成员的变化涉及程序集内部和友元，不能当成普通应用可用的保护扩展点。

**三案共同约定。** 保留桌面 CountBadge 与 DotBadge 的 bool IsBordered，默认 true。v6.3.5 的圆点属性默认 false，但绘制器未读取该开关，仍绘制外环。当前 [两个圆点模板](../../../src/AtomUI.Desktop.Controls/Badge/Themes/DotBadgeAdornerTheme.axaml) 均用 TemplateBinding 传递 IsBordered，[DotBadgeIndicator](../../../src/AtomUI.Controls/Badge/DotBadgeIndicator.cs) 在关闭时清除外环并停止观察对应 Token，重开时读取当前作用域。保留独立和装饰模式一致的默认值，样式可为独立状态点去除外环。清除局部设置恢复样式或主题。RibbonBadge 不增加无意义的描边、ShowMotion 或 HideMotion 属性。共同保持 204 B1 的配置与计算分离。

```xml
<atom:DotBadge Status="Success" Text="在线" IsBordered="False" />
<atom:CountBadge Count="5" IsBordered="False" />
```

**A · 保留数字和圆点的共同基类，推荐。** 运行时协作由当前基类管理。普通应用只需具体类型。需要统一配置两种徽标的样式可直接列出具体控件，或通过 `:is(atomc|AbstractOverlayBadge)` 包含派生类；C# 也可以一个强类型参数处理两者。代价是多一个公开的抽象层，外部不能直接继承该层，缎带的可见性仍需独立实现或复用内部逻辑。参考 [Avalonia 包含派生类型的选择器](https://docs.avaloniaui.net/docs/styling/style-selector-syntax) 和 RangeBase 的共享属性。

```xml
<Style Selector=":is(atom|DotBadge).flat, :is(atom|CountBadge).flat">
    <Setter Property="IsBordered" Value="False" />
</Style>
```

```csharp
static void RemoveRing(AbstractOverlayBadge badge)
{
    badge.IsBordered = false;
}
```

**B · 共享实现内部化。** 回到两种公开基类各自继承 Control，保留原有具体类型入口。用 [Avalonia AddOwner](https://docs.avaloniaui.net/docs/custom-controls/defining-properties) 共享同义属性的注册，内部组合复用挂载与动效，不复制两套算法。公开层次较浅。代价是属性包装和生命周期转发仍需分别声明。AddOwner 无法提供统一的 C# 参数类型；合并选择器需限定 Setter 归属、指定 x:SetterTargetType 或拆成两条样式，不能简单将 public 基类改为 internal 后继续作为 public 类的父类。

```xml
<Style Selector=":is(atom|DotBadge).flat, :is(atom|CountBadge).flat">
    <Setter Property="atom:CountBadge.IsBordered" Value="False" />
</Style>
```

**C · 用三个控件共同的 AbstractBadge 替代 AbstractOverlayBadge。** 只在这个公开基类集中 DecoratedTarget、Offset、IsBadgeVisible 和 204 确认的 IsEffectiveBadgeVisible。数量、圆点通过 AddOwner 与内部组合复用外环、动效和装饰层处理。三类的目标与可见性可以统一操作，缎带保留自己的排列。代价是只有两类适用的外环与动效无法通过共同基类直接读写，合并外环样式与 B 有相同限制。只有确实需要统一处理三种徽标时，这个共同类型才有额外价值。

```xml
<Style Selector=":is(atom|DotBadge).flat, :is(atom|CountBadge).flat">
    <Setter Property="atom:CountBadge.IsBordered" Value="False" />
</Style>
<Style Selector=":is(atomc|AbstractBadge).muted">
    <Setter Property="IsBadgeVisible" Value="False" />
</Style>
```

**证据。** 本地 /Users/chinboy/Projects/ReferenceProjects/Avalonia 12.2.1 的 StyledProperty.AddOwner 注册后返回原属性，ContentPresenter 与 Border 复用边框属性，RangeBase 通过基类提供共同操作。/Users/chinboy/Projects/ReferenceProjects/ant-design dfe2d557a8 的 components/badge/style/index.ts 为 count 和 dot 用同一阴影色与扩展量构成外环，独立 status-dot 有自己的规则。AtomUI 有单一 DotBadge 类型，不照搬独立元素的分支。

外部编译 AXAML、Avalonia 12.2.1 Headless、Skia 对照 v6.3.5 与当前。默认两版圆点都画白环，旧版读回 false，当前读回 true。局部使用 3 DIP 品红色外环，1 倍渲染，旧版独立圆点在显式 false 后仍有 52 个品红像素，叠放圆点也仍画白环。当前独立圆点、叠放圆点和数量分别为 52、52、160，设为 false 后均为 0，宽度仍为 6、6、20。关闭期间将主题环色改为黄色，重开三个实例均读到黄色。通过具体类型合并选择器和共同基类选择器均验证覆盖、ClearValue 恢复样式和移除样式恢复主题。外部派生 DotBadge 实测挂载两次、卸载一次，直接派生 AbstractOverlayBadge 编译报 CS0122。

B、C 以临时属性宿主接入真实控件测试 AddOwner、样式和局部覆盖，验证同一属性引用、不同实例值独立。非共同基类上的同名属性使用合并选择器加未限定的 Setter 时编译报 AVLN2000，限定属性所属类型或指定 x:SetterTargetType 后两种实例一起生效。C 的公共基类样式可同时控制三种徽标，缎带未暴露 IsBordered。临时工程已清理，未实际重构产品继承关系。

**下游边界。** 本地 /Users/chinboy/Projects/dotnet/AtomUI.Mobile（45cc82d）仍在 Badge.cs 和 BadgeDot.cs 使用此前的友元工厂、目标转移、可见性与描边元数据。需在升级依赖时核对数字与圆点切换、同一目标的单一父级、204 的外部请求保持和移动端默认无描边。仅做源码核对，未更改或构建 Mobile。

**已确认 A，已实施、已验证，已提交。** 保留当前共享基类、具体类型入口与桌面外环行为。跨类型样式和统一的强类型操作有独立使用价值。RibbonBadge 仅遵循 204 的共同可见性契约，不新增外环与进出动效。保留 Mobile 的独立默认值及目标转移职责，升级时适配其友元协作入口。

### 206 Steps 共享属性与方向样式

**场景。** 业务页面绑定竖向流程，临时改成 Panel 时按横向面板显示。标题样式应跟随画面，切回普通模式后恢复最新请求的方向。步骤仍可单独指定状态和副标题，样式和绑定使用 Steps、StepsItem 这两个具体类型。方向与样式属于整条流程，不为单个项目开放第二份方向设置。

**版本差异与共同建议。** v6.3.5 的 [Steps](../../../src/AtomUI.Desktop.Controls/Steps/Steps.cs) 通过 new 和 AddOwner 重复声明 Current、Initial、Status、Orientation，[StepsItem](../../../src/AtomUI.Desktop.Controls/Steps/StepsItem.cs) 同样重声明 SubHeader、SubHeaderTemplate、Icon、Status。当前直接继承 [AbstractSteps](../../../src/AtomUI.Controls/Steps/AbstractSteps.cs) 和 [AbstractStepsItem](../../../src/AtomUI.Controls/Steps/AbstractStepsItem.cs) 的 CLR 属性与注册字段。保留简化，不恢复同义声明。根 Status 处理当前步骤的默认状态，项目 Status 是可空覆盖，清除后 EffectiveStatus 由组内位置与当前状态决定。它们同名但不是同一注册。属性由 C# 基类提供，不意味着父值向任意子树自动继承。桌面组在准备和变更时向已实现项同步 11 项配置，移除时释放组提供的值。

Steps 不再重复声明方向伪类元数据，基类仍声明并切换 :horizontal 和 :vertical。Avalonia 的 PseudoClassesAttribute 是元数据，运行时匹配取决于伪类集合。按 DeclaredOnly 查找会漏掉继承成员，使用常规属性解析及包含继承静态成员的字段查询。Steps 现在实现 protected override AbstractStepsItem CreateStepsItem()，通过基类容器工厂调用；原有 CreateContainerForItemOverride 等仍可重写。共享层在 ContainerForItemPreparedOverride 刷新前一项。原先桌面 StepsItem 自己声明的指针进入、离开和捕获丢失重写已由主题悬停规则等取代，框架虚方法仍可用。保留显式步骤、自定义容器和生成项复用能力。

**冲突。** 两版的 [StepsPanel](../../../src/AtomUI.Desktop.Controls/Steps/StepsPanel.cs) 与 [StepsItemLayoutPanel](../../../src/AtomUI.Desktop.Controls/Steps/StepsItemLayoutPanel.cs) 均对 Panel 强制横排，但当前方向伪类取原始 Orientation。请求 Vertical 时会出现实际横排却命中竖排样式。下列标题透明度仅为辨别样式命中的测试值。三案均不修改调用方的方向请求，不改变编号、状态或 TitlePlacement 的独立含义。

**A · 保持伪类表示请求方向。** [Avalonia ScrollBar](https://github.com/AvaloniaUI/Avalonia/blob/12.2.1/src/Avalonia.Controls/Primitives/ScrollBar.cs) 按 Orientation 设置伪类。保留当前同样规则，属性选择器与伪类一致。依赖实际排列时，调用方需要了解并重复处理 Panel 特例，横向样式也要单独覆盖 Panel。以下复合选择器已验证。

```xml
<Style Selector="atom|Steps:vertical:not(atom|Steps[Type=Panel])">
    <atom:StepsItemTitleStyle x:SetterTargetType="ContentPresenter">
        <Setter Property="Opacity" Value="0.65" />
    </atom:StepsItemTitleStyle>
</Style>
<Style Selector="atom|Steps:horizontal, atom|Steps[Type=Panel]">
    <atom:StepsItemTitleStyle x:SetterTargetType="ContentPresenter">
        <Setter Property="Opacity" Value="0.94" />
    </atom:StepsItemTitleStyle>
</Style>
```

**B · 方向伪类跟随实际布局。** Orientation 保留请求值，属性选择器 [Orientation=Vertical] 仍依据该值。由桌面 Steps 统一计算实际排列方向，Panel 固定横排，其他类型遵循请求。方向伪类、内部面板、现有及新生成步骤的方向样式统一消费同一结果。保留共享基类在普通流程的默认行为。参考 [Ant Design Steps](https://ant.design/components/steps/) 的实际方向解析及 [Avalonia 伪类](https://docs.avaloniaui.net/docs/styling/pseudoclasses)。无需新增公开属性，样式不需要再列出特殊类型。代价是其他控件若要直接绑定实际方向，仍缺少普通属性入口。

```xml
<Style Selector="atom|Steps:vertical">
    <atom:StepsItemTitleStyle x:SetterTargetType="ContentPresenter">
        <Setter Property="Opacity" Value="0.65" />
    </atom:StepsItemTitleStyle>
</Style>
<Style Selector="atom|Steps:horizontal">
    <atom:StepsItemTitleStyle x:SetterTargetType="ContentPresenter">
        <Setter Property="Opacity" Value="0.94" />
    </atom:StepsItemTitleStyle>
</Style>
```

**C · 在 B 上增加只读 EffectiveOrientation。** 复用 B 的样式规则。通过 Steps.EffectiveOrientation 和只读 DirectProperty 对外发布实际方向，只有结果变化才通知。参照 Avalonia ThemeVariantScope 将请求与结果分开，以及 StepsItem 自己的 EffectiveStatus。应用中关联的外部布局可以直接绑定，无需复制规则。代价是公开两个方向属性，需区分何时读取请求和何时读取结果。

```xml
<StackPanel>
    <atom:Steps x:Name="Flow" Orientation="{Binding Axis}" Type="Panel">
        <atom:StepsItem Header="提交" />
        <atom:StepsItem Header="审核" />
    </atom:Steps>
    <StackPanel Orientation="{Binding #Flow.EffectiveOrientation}">
        <Button Content="上一步" />
        <Button Content="下一步" />
    </StackPanel>
</StackPanel>
```

**来源与实测。** 本地 /Users/chinboy/Projects/ReferenceProjects/ant-design dfe2d557a8 的 components/steps/index.tsx 在 Panel 下将 mergedOrientation 解析为 horizontal，再交给样式和步骤渲染。/Users/chinboy/Projects/ReferenceProjects/Avalonia 12.2.1（f82550b9cd）的 PseudoClassesAttribute、Primitives/ScrollBar.cs 与 ThemeVariantScope.cs 分别核对声明元数据、伪类更新和请求/有效值的职责。仓库内的 [Steps.SemanticParts.cs](../../../src/AtomUI.Desktop.Controls/Steps/Steps.SemanticParts.cs) 提供 StepsItemTitleStyle 等专用样式。

外部编译 AXAML、Avalonia 12.2.1 Headless。两版 8 个同名字段分别与对应基类字段引用相等，具体类型上的 C# 访问、Current 绑定、Orientation 双向绑定、SubHeaderTemplate、Icon 和项目 Status 均生效。额外核对 x:Static Steps.CurrentProperty、StepsItem.StatusProperty 两版均能解析。Initial 为 1、Current 为 2 时，第二项显式 Error，清除后为 Process，前进到 3 后为 Finish。两个字符串数据项在旧版不调用派生类的 CreateStepsItem，当前调用 2 次，两项均使用自定义 StepsItem。移除末项时前一项成为末项。重新放入 Initial=12 的新组后，当前项编号为 12，不受旧组方向变化影响。

宽 528 的三步流程，普通竖排第二项位于 (0,44)，切到 Panel 后为 (176,0)，两版仍命中 :vertical 的 0.65。A 的排除选择器使 Panel 命中横向的 0.94。B、C 临时原型验证实际方向和标题样式同步，Panel 内插入项也为横向；切换普通、Panel、普通时，C 的绑定布局随之竖、横、竖变化。Panel 下切换方向请求没有额外有效值通知，直接写入只读属性被拒绝，双向绑定未回写。单纯在基类更新请求伪类后再覆盖会产生瞬时伪类切换，原型将输入与实际方向分离后避免此问题。正式实施应在首次计算时得到正确方向，避免重复设置及互斥伪类同时成立。另测用 CoerceValue 强改原始 Orientation，进入 Panel 后双向绑定源被改写为 Horizontal 一次，退出仍为横向，故不采用。临时工程已清理，尚未实施产品内部同步与全主题验证。

**已确认 C，已实施、已验证，已提交。** 执行共同约定及 B、C 的有效方向设计。Steps.Orientation 保留请求，Steps.EffectiveOrientation 为只读 DirectProperty，Panel 时为 Horizontal，其余跟随请求。方向伪类与内部布局统一消费实际方向，结果不变不重复通知。Steps 与 StepsItem 不使用 new 隐藏任何继承成员，八组 CLR 属性与字段直接继承。当前 StepsItem 仍有 internal new Steps? Owner，实施时删除该隐藏声明，使用基类 Owner，在需要桌面操作的调用点做类型匹配，保留当前项判断、激活和移除清理。

### 207 Carousel 页面选择与自定义过渡

**场景。** 轮播默认淡入淡出，临时使用自定义过渡后恢复默认。业务页由 SelectedItem 与零基 SelectedIndex 表达。Next()、Previous()、自动播放、箭头、手势和分页不得各自维护页码。以下只评审导航、选择和过渡的关系。模板宿主和专用样式见 208。

**版本差异和共同建议。** [Carousel](../../../src/AtomUI.Desktop.Controls/Carousel/Carousel.cs) 直接继承 [AbstractCarousel](../../../src/AtomUI.Controls/Carousel/AbstractCarousel.cs) 的 IsAutoPlay、AutoPlaySpeed、IsInfinite、IsMotionEnabled、IsSwipeEnabled 及注册字段和 Next()、Previous()。保留现状，不通过 new 隐藏成员。沿用 SelectedIndex、SelectedItem、SelectionChanged，不增加 CurrentPage 或重复的页码来源。空集合索引 -1，前后操作无效。非循环时停在边界，自动播放到达末页停止计时，回到前页或追加下一页后可恢复。关闭动效不关闭自动播放。

当前 [页面面板](../../../src/AtomUI.Desktop.Controls/Carousel/VirtualizingCarouselPanel.cs) 直接响应选择，移动当前项时选择随之移动。Carousel 新重写 NeedsContainerOverride，给应用提供的页也创建单独呈现容器。旧版直接声明 CarouselPage 时可得到同一对象，当前 ContainerFromIndex 可能返回 ContentPresenter，过渡参数也是呈现容器。应用读业务页用 SelectedItem，过渡只修改它收到的 Visual，不应强转为 CarouselPage。保留派生类 RequestPageChange、OnPageChanged、OnAutoPlayTick、OnAutoPlayRunningChanged 等扩展点。OnPageChanged 在索引变化时运行，并不承诺过渡已结束。无索引变化的内容替换仍需观察选择和集合。

```xml
<atom:Carousel x:Name="Gallery" ItemsSource="{Binding Pages}"
               SelectedIndex="{Binding Position, Mode=TwoWay}" />
```

```csharp
Gallery.Next();
Gallery.Previous();
var page = Gallery.SelectedItem;
```

**过渡约定。** 两版均已有公开 IPageTransition? PageTransition。当前将 PageTransitionProperty 从 internal 改为 public。保留此修复和外部绑定。内置效果与应用传入的实例分开，切换默认效果时不覆盖、不修改自定义过渡对象及其时长、方向和缓动。IsMotionEnabled=false 跳过所有过渡，保持当前选中页。中断、新选择、切换过渡、离树或清空集合应取消旧过渡，过期回调不能释放新页面。外部过渡必须响应 CancellationToken。参考 [Avalonia 自定义页面过渡](https://docs.avaloniaui.net/docs/graphics-animation/page-transitions)。

**方向缺陷。** 两版均在两个页面循环时对连续 Next() 传入 forward=true、false，连续 Previous() 也得到 true、false。四页时直接从 0 绑定到 3 被解释为反向跨边界。建议三案均保留相对导航的方向意图，Next 和向前自动播放始终向前，Previous 始终向后。直接指定索引按索引变化方向处理。过渡方向只跟随当前有效请求，取消、无效请求、同页和集合重排不遗留方向状态。共用导航逻辑还需核对 Mobile Swiper 自身方向策略。

**A · 维持当前的内置效果与可选覆盖。** TransitionEffect 选择 Scroll 或 Fade，使用 PageTransitionDuration、PageInEasing 与 PageOutEasing。PageTransition 非空时由自定义对象接管，null 立即解除覆盖，下次使用最新内置设置。应用自定义效果与清除：

```xml
<atom:Carousel TransitionEffect="Fade" PageTransition="{Binding Effect}"
               ItemsSource="{Binding Pages}" />
```

```csharp
carousel.PageTransition = custom;
carousel.PageTransition = null;
```

[Ant Design Carousel](https://ant.design/components/carousel/) 有内置滚动与淡入选项，AtomUI 还支持 Avalonia 过渡对象。常用效果只写一项，绑定返回 null 可直接恢复预设，按需创建内置对象。代价是 PageTransition 读到 null 时仍可能在播放，必须明确其含义为可选覆盖。关闭动效用 IsMotionEnabled。

**B · 只用 PageTransition 表达页面过渡。** 按 [Avalonia Carousel](https://docs.avaloniaui.net/controls/data-display/collections/carousel) 的单一过渡入口设计。未设时由 AtomUI 主题提供随方向更新的滚动，显式 null 无过渡。取消 TransitionEffect 快捷入口，时长、缓动和方向由 PageSlide、CrossFade 等实例承担。静态场景可直接声明对象，临时覆盖后需要恢复原资源或绑定。

```xml
<atom:Carousel ItemsSource="{Binding Pages}">
    <atom:Carousel.PageTransition>
        <CrossFade Duration="0:0:0.3" />
    </atom:Carousel.PageTransition>
</atom:Carousel>
```

```csharp
var preset = carousel.PageTransition;
carousel.PageTransition = custom;
carousel.PageTransition = preset;
```

只需理解一个对象，自定义过渡规则清晰。代价是省略的内置 Fade 入口和主题时长、缓动的动态联动不能由上述固定对象等价承接，手工恢复也要处理配置期间的主题变化。还原动态来源应恢复原样式或绑定。此能力缺口使 B 不宜作为默认选择。

**C · 主题将预设作为 PageTransition 的默认值。** 保留 A 的内置选项，PageTransition 的读值表示当前选用的过渡对象。实例优先，显式 null 不播放，ClearValue 移除本地值后按 [Avalonia 属性优先级](https://docs.avaloniaui.net/docs/properties/value-precedence) 恢复样式或最新预设。参考 Avalonia TransitioningContentControl 默认提供过渡对象的模式。

```xml
<atom:Carousel TransitionEffect="Fade" ItemsSource="{Binding Pages}" />
```

```csharp
carousel.PageTransition = custom;
carousel.ClearValue(Carousel.PageTransitionProperty);
```

可以直接读取当前配置的对象，允许单独关闭页面过渡。代价是空绑定会屏蔽内置效果；重新读取预设需要移除覆盖，持续绑定仍可再次提供值。必须避免重配置或共享可变实例造成串扰，避免不必要的预创建。

**依据与实验。** 本地 /Users/chinboy/Projects/ReferenceProjects/Avalonia 12.2.1 的 Carousel.cs、VirtualizingCarouselPanel.cs、TransitioningContentControl.cs、IPageTransition.cs、PageSlide.cs 和 CrossFade.cs 核对选择入口、默认过渡、方向、可变参数与取消。/Users/chinboy/Projects/ReferenceProjects/ant-design dfe2d557a8 的 components/carousel/index.tsx 通过 effect、next、prev、goTo 提供预设与定位。AtomUI 已有可绑定选择模型，无需复制一套定位 API。[Gallery](../../../controlgallery/AtomUIGallery/ShowCases/DataDisplay/Carousel/Views/CarouselShowCase.axaml) 同时使用 TransitionEffect="Fade" 和 650ms 的 CrossFade。

两版外部编译 AXAML、Avalonia 12.2.1 Headless 和 Skia 验证导航。选中 B 后将 ABC 移为 ACB，旧版回到 A，当前索引、双向源、选中项及呈现内容同步为 2 和 B。另移未选项后当前 B 的索引跟随改变。空集合为 -1，非循环边界不越界。旧版末页计时器仍运行，当前停止，追加下一页及返回前页时恢复。旧版绑定 PageTransition 能编译但加载时抛 FieldAccessException，属性元素方式声明的 650ms CrossFade 被改为 300ms。当前绑定可用，保留 650ms。旧版修改 TransitionEffect 覆盖自定义实例，当前保留对象和参数。新选择、禁用动效和清空集合分别触发取消，禁用后只保留当前页，原始 CarouselPage.Opacity 保持 0.69。

A 使用正式控件。B、C 以临时派生控件、真实 PageTransition、AXAML 样式和配置驱动的预设模拟，内置时长置零以隔离现有 null 回退路径。三案初始都能淡入淡出。绑定返回 null 后 A 恢复 121ms 淡入，B、C 只保留一页，重新提供实例后均能播放。清除局部值后 B 回到默认滚动，C 恢复淡入；覆盖期间改为竖向滚动和 230ms，A、C 在各自恢复操作后按新配置播放。B、C 的优先级原型提前生成了预设，未验证优化后的分配成本。临时工程已清理。方向修复和正式迁移尚未实施。

**补充评审 · 让过渡优先级在调用处可见。** 直接把 TransitionEffect 和 PageTransition 并列时，开发者需要查阅文档才能判断哪个生效。以下沿用共同的导航、方向和取消约定，单独比较应用在默认淡入与可空自定义过渡之间切换时的写法。前两案只更名一个属性和对应的注册字段，不增加别名或新类型，也不通过 new 隐藏成员。

**A1 · TransitionEffect 与 PageTransitionOverride。** 内置效果继续用 CarouselTransitionEffect TransitionEffect，默认 Scroll。把原 PageTransition 更名为 IPageTransition? PageTransitionOverride，注册字段为 public static readonly StyledProperty<IPageTransition?> PageTransitionOverrideProperty。普通场景保留 TransitionEffect="Fade" 的短写。属性名明确告诉调用者非空对象覆盖内置配置。参考 [Motion.DurationOverride](../../../src/AtomUI.Core/Animations/Motion/Motion.cs) 对原有时长的覆盖与清空语义。代价是自定义过渡的属性名变长，和 Avalonia Carousel 的 PageTransition 拼写有别。

```xml
<atom:Carousel TransitionEffect="Fade"
               PageTransitionOverride="{Binding CustomTransition}" />
```

**A2 · DefaultTransitionEffect 与 PageTransition。** 把 TransitionEffect 更名为 DefaultTransitionEffect，保留 [Avalonia Carousel](https://docs.avaloniaui.net/controls/data-display/collections/carousel) 的 PageTransition 用法。参考 [DateViewerCell](../../../src/AtomUI.Desktop.Controls/DateViewer/Internal/DateViewerCell.cs) 中自定义模板优先、空值使用默认模板的关系。代价是最常用的内置效果写法更长，Default 还容易被理解为只在初始化时读取。

```xml
<atom:Carousel DefaultTransitionEffect="Fade"
               PageTransition="{Binding CustomTransition}" />
```

**A1、A2 共同契约。** IsMotionEnabled=false 时跳过所有过渡，仍正常切页。开启动效时，自定义属性的有效值非空就只使用该实例；为 null 时下次翻页按最新内置效果、时长、缓动和轴向生成过渡。更新内置选项不修改、替换或打断正在使用的自定义过渡。移除或更换当前自定义对象时取消旧过渡，不为同一次翻页补播内置动画。显式 null 与 ClearValue 有不同用途，后者依照 Avalonia 优先级重新查找样式值。自定义过渡自身没有动画或执行失败时，不自动叠加内置效果。

**A3 · 在绑定中明确回退。** 沿用现有 PageTransition 和 [Avalonia TargetNullValue](https://docs.avaloniaui.net/docs/data-binding/data-binding-syntax)。同一处只写一个过渡属性。适合自定义源为空时固定使用同一份视觉资源，不需要修改框架。代价是资源自行管理时长、缓动和方向，不能代替内置预设与主题的动态同步。TargetNullValue 只处理成功读取的空值，取值失败属于 FallbackValue 的职责。

```xml
<UserControl.Resources>
    <CrossFade x:Key="Fade" Duration="0:0:0.121" />
</UserControl.Resources>
<atom:Carousel PageTransition="{Binding CustomTransition, TargetNullValue={StaticResource Fade}}" />
```

**复核。** Avalonia 12.2.1 外部编译 AXAML 和 Headless，A1、A2 通过临时派生控件把候选属性接入正式过渡路径，A3 使用当前正式属性。初次空绑定均为 121ms 淡入。换成自定义对象后更改内置参数不重启自定义过渡。绑定再变空时，A1、A2 在下次切页采用最新的竖向 290ms 滚动，A3 继续使用同一支 121ms 淡入。两种候选更名均验证了反向书写属性、初始非空绑定、650ms 的属性元素写法、清除恢复 300ms 内置配置，以及禁用动效。临时工程已清除，产品代码未迁移。实施时同步属性、注册字段、Gallery、性能验证、模板与文档。

**已确认 A1，已实施、已验证，已提交。** 按共同导航、选择、方向修复和 A1 约定执行。PageTransitionOverride 明确表达覆盖，保留 public 注册字段，不增设旧名别名或 new 隐藏。应用实例独立控制时长、方向和缓动，清空后下次翻页按最新预设。IsMotionEnabled=false 跳过两类过渡，不改变自动播放。

### 208 Carousel 模板宿主和导航部件的专用样式

**场景。** 轮播视口圆角 16，上一页、下一页图标分别 20 和 24，分页区透明度 0.64。更换完整模板时仍希望复用内置的边界显隐、翻页、分页点和键盘导航。普通样式定制与完整替换模板的成本分别核对。

**两版差异与共同约定。** v6.3.5 使用 PART_ScrollViewer 同步滚动与页码。当前 [默认模板](../../../src/AtomUI.Desktop.Controls/Carousel/Themes/CarouselTheme.axaml) 用 ClipToBounds 的 Border 包住 PART_ItemsPresenter，页面由 207 确认的选择模型驱动。继续使用这一结构，模板保留 ItemsPanel 绑定、内距和视口裁剪，不恢复第二个页码来源。新 [Semantic Part 声明](../../../src/AtomUI.Desktop.Controls/Carousel/Carousel.SemanticParts.cs) 生成 CarouselViewportStyle、CarouselPreviousStyle、CarouselNextStyle、CarouselPaginationStyle，分别指向视口、两个按钮和整条分页区。CarouselNavButton 原本就是公开的 IconButton 子类。CarouselPagination 由内部 SelectingItemsControl 改为内部 StackPanel，CarouselPageIndicator 由内部 ContentControl 改为内部 Button，不能把它们的内部 API 变化算作外部新增控件。单个分页点的尺寸和间距沿用 Token。

**现有边界。** 在应用侧使用上述专用样式即可定制四个区域。若整体替换 ControlTemplate，普通 ItemsPresenter 可展示页面，两个命名按钮可触发 [Carousel](../../../src/AtomUI.Desktop.Controls/Carousel/Carousel.cs) 已有的类级点击处理。但用于按钮显隐和位置的属性为 internal，内置分页节点也无法直接从外部创建。只复制部件名称时，非循环末页仍显示下一页按钮，关闭导航开关也不会隐藏按钮。

**A · 保留现有样式和模板边界。** 常规视觉调整采用 [Gallery](../../../controlgallery/AtomUIGallery/ShowCases/DataDisplay/Carousel/Views/CarouselShowCase.axaml) 的四个专用样式。完整换模板时自行管理按钮显隐与分页 UI。参考 [Ant Design Carousel](https://ant.design/components/carousel/) 将箭头与分页区分开。优点是默认模板使用成本低，已有生成入口可直接使用；缺点是 previous、next 没有说明作用于按钮，完全换模板时容易重复实现导航规则。

```xml
<Style Selector="atom|Carousel.featured">
    <atom:CarouselViewportStyle x:SetterTargetType="Border">
        <Setter Property="CornerRadius" Value="16" />
    </atom:CarouselViewportStyle>
    <atom:CarouselPreviousStyle x:SetterTargetType="atom:CarouselNavButton">
        <Setter Property="IconWidth" Value="20" />
        <Setter Property="IconHeight" Value="20" />
    </atom:CarouselPreviousStyle>
    <atom:CarouselNextStyle x:SetterTargetType="atom:CarouselNavButton">
        <Setter Property="IconWidth" Value="24" />
        <Setter Property="IconHeight" Value="24" />
    </atom:CarouselNextStyle>
    <atom:CarouselPaginationStyle x:SetterTargetType="LayoutTransformControl">
        <Setter Property="Opacity" Value="0.64" />
    </atom:CarouselPaginationStyle>
</Style>
```

**B · 明确按钮名称，框架自动管理标准部件。** previous、next 改为 previousButton、nextButton，静态标记和生成类型同步更名，不保留别名。viewport、pagination 保持原名。保留现有实际节点及定制能力。常用 Setter 可以直接使用公开的 IconButton、Control，仍显式声明 x:SetterTargetType。普通应用无需知道分页区靠哪种容器旋转。完整模板保留 PART_PreviousButton、PART_NextButton；通过宿主和默认 ControlTheme 自动同步显隐、位置、图标、动效及本地化名称，允许模板自行给定图标。为内置分页提供可选的空 LayoutTransformControl 宿主 PART_PaginationHost，由框架填充现有的内部分页实现，已提供自定义内容时不覆盖。没有该宿主则不生成分页条。默认模板仍优先使用静态 AXAML，保持单一分页实例，重套时释放旧关联。不公开内部节点和边距。参考 [Avalonia 模板部件](https://docs.avaloniaui.net/docs/custom-controls/templated-controls)、ItemsPresenter 对其面板的管理以及 [Swiper 导航与分页容器](https://swiperjs.com/swiper-api)。优点是模板作者免去首尾判断、分页点生成和键盘处理。代价是框架要维护标准部件约定，自定义模板仍需正确声明名称和语义标记。

```xml
<Style Selector="atom|Carousel.featured">
    <atom:CarouselViewportStyle x:SetterTargetType="Border">
        <Setter Property="CornerRadius" Value="16" />
    </atom:CarouselViewportStyle>
    <atom:CarouselPreviousButtonStyle x:SetterTargetType="atom:IconButton">
        <Setter Property="IconWidth" Value="20" />
        <Setter Property="IconHeight" Value="20" />
    </atom:CarouselPreviousButtonStyle>
    <atom:CarouselNextButtonStyle x:SetterTargetType="atom:IconButton">
        <Setter Property="IconWidth" Value="24" />
        <Setter Property="IconHeight" Value="24" />
    </atom:CarouselNextButtonStyle>
    <atom:CarouselPaginationStyle x:SetterTargetType="Control">
        <Setter Property="Opacity" Value="0.64" />
    </atom:CarouselPaginationStyle>
</Style>
```

以下为 B 的模板导航片段，放在裁剪视口之后。

```xml
<atom:CarouselNavButton Name="PART_PreviousButton" Classes.semantic-previous-button="True" />
<atom:CarouselNavButton Name="PART_NextButton" Classes.semantic-next-button="True" />
<LayoutTransformControl Name="PART_PaginationHost" Classes.semantic-pagination="True" />
```

**C · 在 B 的命名和分页宿主上公开按钮可见性。** 额外公开已有的只读 IsPreviousButtonVisible、IsNextButtonVisible 与 DirectProperty 字段，模板可显式绑定或供外部 UI 联动。沿用 B 的样式写法。比照 [Avalonia 只读属性](https://docs.avaloniaui.net/docs/custom-controls/defining-properties) 和 [Bootstrap Carousel](https://getbootstrap.com/docs/5.3/components/carousel/) 分开声明方向按钮的做法。优点是模板和外部提示可按两个方向独立绑定。代价是扩大公开表面，且这两个值包含导航开关，不能当作是否允许程序翻页的判断。

```xml
<atom:CarouselNavButton Name="PART_PreviousButton" Classes.semantic-previous-button="True"
                        IsVisible="{TemplateBinding IsPreviousButtonVisible}" />
<atom:CarouselNavButton Name="PART_NextButton" Classes.semantic-next-button="True"
                        IsVisible="{TemplateBinding IsNextButtonVisible}" />
<LayoutTransformControl Name="PART_PaginationHost" Classes.semantic-pagination="True" />
```

**证据与边界。** 本地 /Users/chinboy/Projects/ReferenceProjects/Avalonia 12.2.1 的 Carousel、TemplatedControl、ItemsPresenter 和 LayoutTransformControl 分别核对滚动模板、名称作用域、面板创建和布局变换。/Users/chinboy/Projects/ReferenceProjects/ant-design dfe2d557a8 的 components/carousel/index.tsx 分开传递 arrows、prevArrow、nextArrow 和 dots。[生成器](../../../src/AtomUI.Generator/SemanticParts/SemanticPartStyleContract.cs) 由控件与 Part 路径决定样式名称。只修改 Gallery 中的标签不足以完成更名。

外部编译 AXAML、Avalonia 12.2.1 Headless 和 Skia，四个生成样式分别命中一个目标，圆角 16、按钮 20 与 24、分页透明度 0.64 实际生效。换用 IconButton 与 Control 的 Setter 类型仍命中，未套样式的第二个轮播未受影响。视口圆角外像素透出白色。上下布局的分页区尺寸 72 × 3，左右布局为 3 × 72，隐藏再显示时分页点数 3 → 0 → 3。当前版外部完整模板直接使用内部分页控件、内部按钮可见性属性，均能编译，加载时分别抛 MethodAccessException、FieldAccessException。去掉这两项后能够切页，但末页和导航关闭时仍显示按钮。

B、C 临时原型用外部派生控件、现有四个生成样式和真实分页节点验证。B 验证宿主计算和声明式显隐，C 验证只读状态的显式模板与外部编译绑定。非循环中间页、末页、关闭、首页的可见值依次为 true/true、true/false、false/false、false/true，写入只读结果被拒绝。纵向点击第一点到索引 0，按方向键下到 1，重套后原按钮已离树并解除模板父级。试验从默认模板提取分页实例接入空宿主，以现有包装名验证复用，图标与辅助名称在测试模板中显式给定。未验证正式更名后的生成器输出、内部创建路径、默认图标与间距自动接入、NativeAOT 和多主题。临时工程已清理。

**已确认 C，已实施、已验证，已提交。** 包含 B 的全部约定。previousButton、nextButton 对应 CarouselPreviousButtonStyle、CarouselNextButtonStyle，视口与分页区保留原入口。标准部件由框架管理，自定义模板可使用空的 PART_PaginationHost 复用内部分页。直接在 Carousel 公开只读 IsPreviousButtonVisible、IsNextButtonVisible 和对应 DirectProperty，模板和外部可独立绑定，状态包含按钮开关，不用于判定程序能否翻页。

### 209 BorderBeam 边框与圆角的继承方式

**场景。** 内容边框厚度为 2 DIP、圆角 12。希望流光默认贴边，也能单独把流光加粗至 6，仍跟随内容的实际圆角。清除外部设置后恢复当前默认，不改内容本身。色标集合另见 210。

**两版差异与共同约定。** v6.3.5 的 [BorderBeam](../../../src/AtomUI.Desktop.Controls/BorderBeam/BorderBeam.cs) 通过 new 重声明 BorderThickness、CornerRadius 两个 CLR 属性和同名注册字段，调用 Border 上的 AddOwner。当前直接从 Avalonia TemplatedControl 继承，两版字段指向相同的 Avalonia 注册。保留当前写法，不通过 new 隐藏继承成员，也不增加第二套公开线宽与圆角属性。实际声明类型改变，只查 DeclaredOnly 的工具需包含继承成员，引用旧字段的已编译程序需要重新编译。显式构造函数移除后仍有公开的隐式无参构造。

两版直接内容实现 [IBorderBeamAwareControl](../../../src/AtomUI.Desktop.Controls/BorderBeam/IBorderBeamAwareControl.cs) 时均整组使用其返回值。常规 Border 不实现此接口。当前版只在挂树期间订阅，离树与换内容时解除，重挂重新取值。保留这一生命周期及接口的动态更新能力。[Card](../../../src/AtomUI.Desktop.Controls/Card/Card.cs) 返回有效形状，网格卡片底部两个角为直角，直接读取 Card.CornerRadius 不足以代表实际形状。Outset 仍只影响绘制范围，宿主不得改变内容的布局与交互。

**A · 保留现有规则。** 感知内容决定整个流光边界，其他内容由外层设置。优点是自动贴合 Card 真实边界，普通容器不需要额外订阅。代价是外层显式设置可能无效。[Gallery 的普通容器示例](../../../controlgallery/AtomUIGallery/ShowCases/Other/BorderBeam/Views/BorderBeamShowCase.axaml) 重复声明两套参数。普通 Border 可用绑定避免重复值。想独立加粗 Card 的流光，需要额外容器避免感知内容接管，绑定其公开圆角又无法跟随网格状态。

```xml
<atom:BorderBeam BorderThickness="6" CornerRadius="{Binding #Frame.CornerRadius}">
    <Panel>
        <atom:Card x:Name="Frame" BorderThickness="2" CornerRadius="12" />
    </Panel>
</atom:BorderBeam>
```

**B · 两个属性分别跟随内容，显式设置优先。** 不增加公开 API。外层本地值、绑定、应用样式按 [Avalonia 属性优先级](https://docs.avaloniaui.net/docs/properties/value-precedence) 覆盖自动默认值。未覆盖时优先使用感知接口报告的对应分量，包括明确返回的 0。对于直接作为内容的 [Avalonia Border](https://docs.avaloniaui.net/controls/layout/containers/border)、AtomUI DashedBorder 及其子类 PixelAlignedBorder，跟踪公开的 CornerRadius 和 BorderThickness。普通边框四边全为 0 时保留主题流光线宽，以免无实体边框的容器默认失去流光；非均匀线宽原样保留。普通内容无可用几何时使用当前主题 Token。外层显式 0 始终生效，厚度全零不绘制，圆角全零为直角。只处理直接内容，不扫描模板或后代。用默认 ControlTheme 向继承属性提供计算后的默认值，避免把普通主题 Setter 误认为外部覆盖或写成本地值。使用者可以仅覆盖其中一项。代价是框架要同步两项来源并释放内容订阅，刻意覆盖圆角时可能不再贴合内容。

```xml
<atom:BorderBeam BorderThickness="6">
    <atom:Card BorderThickness="2" CornerRadius="12" />
</atom:BorderBeam>
```

**C · 只跟随形状，流光厚度独立。** 沿用 B 的圆角规则，线宽始终由外层或主题提供。[Magic UI Border Beam](https://magicui.design/docs/components/border-beam) 的[实现](https://github.com/magicuidesign/magicui/blob/main/apps/www/registry/magicui/border-beam.tsx) 继承容器圆角且单独设置 borderWidth。适合强调线宽在不同内容间一致的设计。显式 6 的用法与 B 相同，但清除后恢复主题宽度。若想重新贴合实际线宽，普通内容需手动绑定。第三方接口只提供计算后的几何和通知时，公开属性绑定不一定能替代原有自动跟随线宽的能力。

```xml
<atom:BorderBeam BorderThickness="6">
    <atom:Card BorderThickness="2" CornerRadius="12" />
</atom:BorderBeam>
<atom:BorderBeam BorderThickness="{Binding #Frame.BorderThickness}">
    <Border x:Name="Frame" BorderThickness="2" CornerRadius="12" />
</atom:BorderBeam>
```

**依据与实验。** 本地 /Users/chinboy/Projects/ReferenceProjects/Avalonia 12.2.1 的 Primitives/TemplatedControl.cs 已对 Border 两个注册执行 AddOwner。外部 C#、编译 AXAML 和 x:Static 在两版均可通过 BorderBeam 访问相同字段。临时感知控件在挂树前，旧版已有一个订阅，当前为零；当前挂树为一，离树为零，重挂后取到离树期间更新的宽度 7，换内容后旧源为零。两版使用同一主题，未设置外层属性时 Border 为 1/8、Card 为 2/12。外层 6/24 时 Border 为 6/24、Card 仍为 2/12。当前外层全零对 Card 仍有流光；切换网格内容时当前版能跟随底角变化。

A 通过外层 Panel 和编译绑定验证。B、C 在临时宿主用主题 Setter 和内容通知驱动正式 BorderBeam 绘制。240 × 92、8 段红色静止流光，在 Headless 和 Skia 检查实际几何与像素。内层 2/12，B 默认 2/12，C 默认 1/12。仅把外层线宽设 6，三种内容在 B、C 下均为 6/12。将 Card 改成 3/16 后外层保持 6/16，切换网格后底角为 0，A 的外包绑定仍为 16。无应用样式时清除线宽，B 回到 3，C 回到 1。应用样式 4/18 可被本地零覆盖，红色像素归零，清除后重新得到 4/18。更换内容后旧源变化不影响当前内容。

单向和双向绑定在内容变更时均无回写。主动 ClearValue 清除本地覆盖时，双向测试源收到一次回退值 4，单向源保持 6，后续通知仍有效。沿用默认单向绑定，框架同步不得主动清除调用方绑定或改写业务数据。临时工程已清理。尚未落入正式主题，也未验证多主题、缩放与运动中切换。

**已确认 B，已实施、已验证，已提交。** 直接复用继承的 `BorderThickness`、`CornerRadius`，不遮蔽或新增公开入口。默认 ControlTheme 分别提供来自感知接口、直接边框或当前主题的值，显式值含 0 优先。清除覆盖后恢复当前有效样式和内容值，不改写内容、绑定源或独立的 `Outset`。

### 210 BorderBeamColorStop 色标资源与集合通知

**场景。** 左侧流光在浅色主题下把 Accent 定义为红色，深色为绿色。右侧将同名资源定义为蓝色。把左侧声明的动态色标临时加入右侧，再分别移除一方。开发者应能预判两边的画面、移走后的取值，以及换集合、增删、编辑时会收到哪些通知。两个实例独立取色与同一可变实例只有一个 Color 要分别考虑。

**版本差异。** [BorderBeamColorStop](../../../src/AtomUI.Desktop.Controls/BorderBeam/BorderBeamColorStop.cs) 仍有 Color 和 Percent 两个 StyledProperty。当前 [生成器](../../../src/AtomUI.Generator/ResourceHost/ScopedResourceHostSourceWriter.cs) 为该类补充 IResourceHost、IResourceNode、IThemeVariantHost 及五个直接可见成员 HasResources、ActualThemeVariant、TryGetResource、ResourcesChanged、ActualThemeVariantChanged。NotifyHostedResourcesChanged 已是显式接口实现，AttachResourceHost 为内部方法。[BorderBeam.ColorStops](../../../src/AtomUI.Desktop.Controls/BorderBeam/BorderBeam.cs) 两版都是可替换的 DirectProperty，类型为 AvaloniaList<BorderBeamColorStop>，各实例独享初始集合，设置 null 归为空集合。[Gallery](../../../controlgallery/AtomUIGallery/ShowCases/Other/BorderBeam/ViewModels/BorderBeamViewModel.cs) 切换预设时创建新集合。

**已复核的行为。** 外部编译 AXAML、Avalonia 12.2.1 Headless 与 Skia 对照 v6.3.5 和当前版。均以 240 × 92、Duration 为零、Count 为 8、BeamSize 为 130 的实控件取帧。添加一次条目，旧版发 1 次 ColorStops 属性通知和 1 次集合通知，当前为 0 和 1。换集合两版各发 1 次属性通知，改 Color 或 Percent 两版均会重绘。当前版修改旧集合不影响新画面，置空回退到单色。独立实例能同时显示红、蓝各 685 个主色像素，切换深色改为绿、蓝。重复加入同一实例再移除一次，剩余引用仍响应主题。卸载后重挂恢复当前主题。

- v6.3.5 的动态色标从左侧完全移到右侧后仍按左侧解析。当前版顺序移交已跟随右侧。但同时引用时，两侧从红色变成蓝色，右侧移除后左侧的色标变为透明，红绿蓝主色像素均为 0，切主题也未恢复。两侧并用不同作用域已超出[现有文档](../../controls/desktop/other/border-beam/overview.md)约定，仍有必要防止后来使用者破坏原画面。
- [Presenter](../../../src/AtomUI.Desktop.Controls/BorderBeam/BorderBeamPresenter.cs) 按实例计数，最后一次移除才释放。生成器只维护当前宿主，切换后旧令牌失效，无活动宿主回退记录。同一宿主换集合且保留原色标时，先整体释放再挂载导致 2 次 Color 变化，尽管最终仍为红色。重复设置相同集合则无通知。
- 三案均按 [Avalonia 12.2.1 GradientBrush](https://raw.githubusercontent.com/AvaloniaUI/Avalonia/12.2.1/src/Avalonia.Base/Media/GradientBrush.cs) 的职责划分监听引用、集合和条目。保留整表绑定、AXAML 内联、原地增删改、重复项、换源、空值回退和自动重绘。引用替换才通知 ColorStops，结构变动走 CollectionChanged，条目自己的有效值变化走条目属性通知。无需重复发送同值属性通知或另增聚合事件。按对象身份对比新旧集合，复用仍有效的订阅。非空色标优先，空集合回退 Color，再回退主题。

**A · 最近加入的控件决定共享颜色，退出时恢复。** 保留当前色标类型、公开宿主成员与后加入优先的语义，补全退出后的恢复。以下三例均从左侧已有的动态色标出发。

```xml
<atom:BorderBeam.ColorStops>
    <atom:BorderBeamColorStop Color="{DynamicResource Accent}" Percent="0" />
</atom:BorderBeam.ColorStops>
```

```csharp
var stop = left.ColorStops[0];
right.ColorStops.Add(stop);    // 两边蓝色
right.ColorStops.Remove(stop); // 左侧恢复红色
```

优点是需要临时接管颜色的预览区可直接复用实例，工具可用 stop.ActualThemeVariant 查询。缺点是打开预览会改变原画面，普通色标也直接列出五个资源管理成员。现有生成器可解释接管机制，退出恢复为拟议修正。临时原型以最后仍在使用的宿主解析，实测共享时两侧蓝色，右侧移除后左侧恢复红色。

**B · 首个仍在使用的控件决定共享颜色，宿主成员显式实现。** 色标直接展示 Color、Percent 及对应注册字段。资源能力通过 [C# 显式接口实现](https://learn.microsoft.com/en-us/dotnet/csharp/programming-guide/interfaces/explicit-interface-implementation) 保留，工具可用 ((IThemeVariantHost)stop).ActualThemeVariant，常规调用无需操作宿主。相同实例表示共享一个实时颜色。先使用的控件不因另一个控件加入而改变，原控件完全释放后由下一位仍在使用的控件接管。需要同名资源在不同作用域独立取值时，各自内联声明一个色标。

```xml
<atom:BorderBeam.ColorStops>
    <atom:BorderBeamColorStop Color="{DynamicResource Accent}" Percent="0" />
</atom:BorderBeam.ColorStops>
```

```csharp
var stop = left.ColorStops[0];
right.ColorStops.Add(stop);   // 两边红色
left.ColorStops.Remove(stop); // 右侧变蓝
```

[Avalonia 12.2.1 DynamicResourceExpression](https://raw.githubusercontent.com/AvaloniaUI/Avalonia/12.2.1/src/Markup/Avalonia.Markup.Xaml/Data/DynamicResourceExpression.cs) 通过接口寻找目标宿主和监听主题。临时显式实现原型只直接暴露 Color 与 Percent 两个业务属性，浅色红、深色绿，共享后两侧红，移除右侧不改变左侧，先移除左侧则右侧蓝。左侧换集合保留同一实例时，条目通知降为 0，清空旧集合无影响。优点是加一处引用不影响原处，单独移交也跟随新控件。代价是共享对象不能同时表示两个颜色，框架须跟踪有效使用者，最先挂载者可能受视图挂载顺序影响。需按逻辑控件维护顺序，不能因 Move、保留相同对象的换源或重套模板意外转移归属。仅对本类型选择生成策略，不批量改变其他生成类型。项目本身已启用 [AvaloniaAccessUnstablePrivateApis](../../../build/ProjectDefaults.props)，原型实现 IResourceHost 同样需要该设置，普通消费者无需自行实现。

**C · 直接复用原生 GradientStops，资源跟随声明位置。** 将 ColorStops 的注册和 CLR 类型改为 Avalonia.Media.GradientStops，直接使用 [GradientStop](https://raw.githubusercontent.com/AvaloniaUI/Avalonia/12.2.1/src/Avalonia.Base/Media/GradientStop.cs) 的 Offset，0 到 1 映射至流光可见段，保留透明尾迹。

```xml
<atom:BorderBeam.ColorStops>
    <GradientStop Color="{DynamicResource Accent}" Offset="0" />
</atom:BorderBeam.ColorStops>
```

```csharp
var stop = left.ColorStops[0];
right.ColorStops.Add(stop);   // 两边红色
left.ColorStops.Remove(stop); // 右侧仍取左侧红色
```

优点是可与原生渐变画刷共享色标，无专属公开类型和宿主成员，适合固定在声明位置的配色。原生类型为 sealed，动态资源使用声明时的查找起点。原型实测左侧深色时完全移到右侧仍为绿色。失去随控件迁移的资源作用域、百分数输入和依赖原类型的派生能力，现有需求下不能视作等价替换。

**验证边界。** 三种归属规则以临时编译 AXAML 和色标适配原型验证，输出接真实 BorderBeam 绘制。原型只验证宿主选择、接口访问、颜色和条目通知，未修改产品或共享生成器。实施时还需检查多次挂载、模板重套、集合重置、绑定换源、订阅释放、生成结果和 NativeAOT。临时文件已清理。

**已确认 B，已实施、已验证，已提交。** 保留 `Color`、`Percent`、现有注册字段及可替换的 `AvaloniaList<BorderBeamColorStop>`，仅本类型显式实现资源宿主成员。共享实例沿用首个仍在使用的逻辑控件的资源，最后一处引用释放后按使用顺序移交，不同作用域要独立取色时各自创建实例。保留引用、集合、条目分层通知和自动重绘，按对象身份保留有效订阅，避免换源时产生虚假的颜色变化。

### 211 AdornerLayer 被装饰目标的类型

**场景。** 图表的高亮框是一个 Border。选中目标可能是普通控件、参与布局的刻度节点或由图表自行维护 Bounds 的绘图节点。希望在同一图层内切换目标，保留编译绑定、原位更新和自动挂载能力。以下示例用 highlight 表示图层中已有的装饰，用 selected 表示类型为 Visual 的候选目标，未命中时清空跟踪。

**版本差异。** 变化发生在 AtomUI 的 [ScopeAwareAdornerLayer](../../../src/AtomUI.Controls/Primitives/VisualLayers/ScopeAwareAdornerLayer.cs)，原生焦点层不在本项范围内。v6.3.5 的 GetAdornedElement 和 SetAdornedElement 已使用 Visual?，但注册字段为 AttachedProperty<Control?>。当前版将字段及内部跟踪目标统一成 Visual?，增加 ChildrenChanged 受保护重写以跟踪手动增删替换。派生类覆写时仍应调用基类。两版的 AdornerProperty 和 SetAdorner 的装饰值都是 Control?，因为真实图层的 [Panel.Children](https://docs.avaloniaui.net/api/avalonia/controls/panel) 承载 Control。此处只决定目标的类型。

```xml
<atom:ScopeAwareAdornerLayer>
    <Border Background="Red" IsHitTestVisible="False"
            atom:ScopeAwareAdornerLayer.AdornedElement="{Binding Target}" />
</atom:ScopeAwareAdornerLayer>
```

**A · 限定目标为 Control。** 拟将字段与目标读写签名统一为 Control?，自动挂载也限定相同范围。适用于需要直接访问控件专有成员的装饰。比如 [Drawer.OpenOn](../../../src/AtomUI.Desktop.Controls/Drawer/Drawer.cs) 本身限定为 Control。外部应用读取目标后可以直接操作控件属性。缺点是把该限制推广到整层会排除更宽的 Watermark.Target 和自绘节点。

```csharp
ScopeAwareAdornerLayer.SetAdornedElement(highlight, selected as Control);
```

**B · 目标用 Visual，装饰用 Control，维持当前版。** [Avalonia 官方 AdornerLayer](https://docs.avaloniaui.net/api/avalonia/controls/primitives/adornerlayer) 使用相同分工。按本地 /Users/chinboy/Projects/ReferenceProjects/Avalonia 的 12.2.1 标签（f82550b9cd）核对 src/Avalonia.Controls/Primitives/AdornerLayer.cs 和 src/Avalonia.Base/Visual.cs。附加属性值、访问器和 SetAdorner 的第一个参数一致。通用定位只依赖可映射的 [Visual.Bounds](https://docs.avaloniaui.net/api/avalonia/visual) 和视觉树变换，Layoutable 未排列时额外使用测量值。自绘节点无须创建包装控件。需要控件专有能力的调用者须检查类型，纯 Visual 的边界由创建者提供，空边界没有可覆盖区域。

```csharp
ScopeAwareAdornerLayer.SetAdornedElement(highlight, selected);
```

**C · 限定目标为 Layoutable。** 拟将字段、访问器及自动挂载的目标统一到布局对象。可直接读取 DesiredSize、Margin 和排列状态，与 [Watermark](../../../src/AtomUI.Controls/Watermark/Watermark.cs) 对目标的要求一致，适合确实依赖 [Measure 和 Arrange](https://docs.avaloniaui.net/api/avalonia/layout/layoutable) 的装饰。缺点是排除已有有效几何的纯 Visual。项目中的 [MarqueeTextVisual](../../../src/AtomUI.Controls/MarqueeLabel/AbstractMarqueeLabel.cs) 说明直接派生 Visual 的节点确实存在，它是内部实现，未据此假定它具备独立可装饰边界。

```csharp
ScopeAwareAdornerLayer.SetAdornedElement(highlight, selected as Layoutable);
```

**实验。** 外部程序集编译上述 AXAML，在 Avalonia 12.2.1 Headless、Skia 中使用同一个 Visual 类型的绑定源，依次选择 80 × 24 的 Border、60 × 26 的非控件 Layoutable、36 × 20 的 Visual 派生节点。两版直接调用真实控件。A、C 另用相应类型的临时附加属性和访问器转接到当前图层，以隔离目标类型的影响，未改动产品。下表为红色高亮像素数。

| 契约 | Border | Layoutable | 纯 Visual |
| --- | ---: | ---: | ---: |
| v6.3.5 | 1920 | 1920，停在原位置 | 1920，停在原位置 |
| A 原型 | 1920 | 0 | 0 |
| B 当前版 | 1920 | 1560 | 720 |
| C 原型 | 1920 | 1560 | 0 |

旧版 C# 直接写入或自动挂载后两类目标均抛 ArgumentException。当前版手动和自动路径的装饰均精确覆盖三类目标。纯 Visual 改尺寸和祖先平移后同步，祖先放大两倍时从 36 × 20 变为 72 × 40，目标尺寸清零后红色像素为 0。换目标后旧目标变化不影响新位置，自动挂载时离树、重挂、移除分别为 0、720、0。手动路径清空 AdornedElement 只停止跟踪，仍在 Children 内的装饰回到 Canvas 布局，实测指定位置的 5 × 4 装饰仍显示。自动管理要移除装饰用 SetAdorner(target, null)。临时原型已清理。

**已确认 B，保留现状。** `ScopeAwareAdornerLayer.AdornedElementProperty` 保持 `AttachedProperty<Visual?>`，目标读写使用 `Visual?`，装饰值保持 `Control?`。保留手动跟踪和自动挂载两种方式，当前版已消除旧版注册类型与访问器不一致的问题，无需新增入口。

### 212 输入框附件的统一访问能力

**场景。** 同一个表单在文本输入、数值输入、下拉选择和自动完成框内显示单位。AXAML 直接绑定 Unit，表单工具还要能批量更换单位和模板。框外附加块与框内前后缀可以同时存在，不能改掉清除按钮、搜索按钮或校验反馈。

**版本差异。** v6.3.5 的 src/AtomUI.Desktop.Controls/Primitives/AddOnDecoratedBox/IAddOnDecoratedBox.cs 包含 13 个属性。源码检索与旧程序集公开类型检查均未发现内置实现。当前版删除该接口，[内部装饰框](../../../src/AtomUI.Desktop.Controls/Primitives/AddOnDecoratedBox/AddOnDecoratedBox.cs) 仍为 internal。两版输入控件均可通过具体属性配置。第三方确实能实现旧接口，不能将删除解释为完全没有可观察影响。

| 旧契约 | 现有职责与差异 |
| --- | --- |
| LeftAddOn、RightAddOn 及各自的 Template | 框外附加块。支持的输入控件已通过 AddOwner 复用相同注册。并非所有控件都能显示两侧。[SearchEdit](../../../src/AtomUI.Desktop.Controls/Input/Themes/SearchEditDecoratedBoxTheme.axaml) 继承 RightAddOn，默认模板将右侧外部位置固定给搜索按钮。 |
| ContentLeftAddOn、ContentRightAddOn 及各自的 Template | 框内附件。[Select](../../../src/AtomUI.Desktop.Controls/Select/AbstractSelect.cs)、ComboBox、日期时间选择器、AutoComplete、Mentions 等沿用此组名称。[LineEdit](../../../src/AtomUI.Desktop.Controls/Input/LineEdit.cs)、NumericUpDown、TextArea、ButtonSpinner 等使用 InnerLeftContent、InnerRightContent 及其模板。TextBox 只有内容，没有对应模板属性。 |
| SizeType、StyleVariant、Status | 已有 [ICustomizableSizeTypeAware](../../../src/AtomUI.Controls.Shared/ISizeTypeAware.cs)、[IInputControlStyleVariantAware](../../../src/AtomUI.Controls.Shared/IInputControlStyleVariantAware.cs)、[IInputControlStatusAware](../../../src/AtomUI.Controls.Shared/IInputControlStatusAware.cs)。[FormContentBinding](../../../src/AtomUI.Desktop.Controls/Form/FormContentBinding.cs) 按实际能力传递尺寸与样式。 |
| Extra、ExtraTemplate | 上述输入控件没有统一额外区域。第三方能自行定义和呈现。A、B、C 都不能承接旧接口中这两个成员的跨库约定，存在完整外部契约要求时考虑 D。 |

**A · 保留现有具体属性。** 不恢复旧接口，不调整属性。对已知控件，同一 ViewModel 可绑定两种名称。对运行时才确定的控件需要按实际类型或属性注册分别处理。

```xml
<atom:LineEdit InnerRightContent="{Binding Unit}" />
<atom:Select ContentRightAddOn="{Binding Unit}" />
```

优点是具体控件可以独立表达自身能力。缺点是更换控件时名称可能变化，同名属性的注册也不一定相同。适用于只使用固定表单和直接绑定的场景。两版均实测两种写法可正常更新。

**B · 统一具体属性名和 Avalonia 属性注册，不增加接口。** 向开发者统一提供下列入口。框内两侧的内容为 object?，模板为 IDataTemplate?，同步调整 CLR 包装器、注册字段和模板消费者，无双写或兼容别名。支持的框外属性继续用 LeftAddOn、RightAddOn 及模板。只为真实提供对应能力的控件共享属性，TextBox 不强加模板，新命名不适用于窗口标题栏。内部装饰框仍为内部实现。

```xml
<atom:LineEdit InnerRightContent="{Binding Unit}" />
<atom:Select InnerRightContent="{Binding Unit}" />
```

```csharp
// 已知是支持内侧附件的控件时，可直接使用共享属性。
editor.SetCurrentValue(LineEdit.InnerRightContentProperty, "kg");
```

[Avalonia TextBox](https://docs.avaloniaui.net/api/avalonia/controls/textbox) 和 [NumericUpDown](https://docs.avaloniaui.net/api/avalonia/controls/numericupdown) 有相同的框内属性。按本地 /Users/chinboy/Projects/ReferenceProjects/Avalonia 的 12.2.1 标签（f82550b9cd）核对 src/Avalonia.Controls/NumericUpDown/NumericUpDown.cs 与 src/Avalonia.Base/StyledProperty.cs，NumericUpDown 对 TextBox 的属性调用 [AddOwner](https://docs.avaloniaui.net/docs/custom-controls/defining-properties)，返回同一属性对象。B 沿用这对原生属性，左右模板也各共享一项注册，复用已继承的属性，禁止 new 遮蔽。优点是 AXAML、取值、观察和 [SetCurrentValue](https://docs.avaloniaui.net/docs/properties/value-precedence) 均可复用。代价是对任意 Control 编写工具时没有编译期约束，要分别用 AvaloniaPropertyRegistry.Instance.IsRegistered 检查是否注册了对应内容或模板。属性存在也无法保证自定义主题呈现它。

**C · 在 B 上增加仅表示框内内容及模板的接口。** 拟议名 IInputAffixes。仅支持左右框内内容和两个模板的控件参与，直接用 B 的现有属性实现。尺寸、状态、外接块和额外内容分别处理。只支持内容的普通 TextBox 不实现此接口。

```csharp
public interface IInputAffixes
{
    object? InnerLeftContent { get; set; }
    IDataTemplate? InnerLeftContentTemplate { get; set; }
    object? InnerRightContent { get; set; }
    IDataTemplate? InnerRightContentTemplate { get; set; }
}

static void SetUnit(IInputAffixes input, string unit)
{
    input.InnerRightContent = unit;
}
```

优点是表单助手可以声明类型约束，第三方也能实现，不必了解注册字段所属类型。缺点是新增一份公开契约，部分能显示单位的控件仍然无法传入。接口本身也不保证属性通知或主题呈现。[.NET 接口设计指南](https://learn.microsoft.com/en-us/dotnet/standard/design-guidelines/interface) 建议同时验证真实实现者和消费入口。原型验证了跨继承体系的外部调用，尚未找到必须依赖这个新接口的库内消费者。

**D · 恢复原有完整外部契约。** 原样提供 IAddOnDecoratedBox，不把没有相应区域的内置控件标记为实现者。适合第三方库确实以完整的 13 个成员协作且自行呈现 Extra 的场景。

```csharp
static void SetUnit(IAddOnDecoratedBox input, string unit)
{
    input.ContentRightAddOn = unit;
}
```

优点是完整保留外部实现者和通用代码的协作能力。缺点是不能直接传入内置 LineEdit 或 Select。仅需显示一个单位的第三方还要承担框外附件、尺寸、状态和额外区域的契约。v6.3.5 的临时外部 LineEdit 派生类通过显式映射四个框内成员并自行提供 Extra、ExtraTemplate 完成编译。接口赋值后可见 OUT 和 g，Extra 可读回 EUR，默认模板没有自动显示 EUR。

**行为验证。** 在外部编译 AXAML，使用 Avalonia 12.2.1 Headless 和 Skia 加载 v6.3.5 及当前版，检查实际可见且尺寸非零的文本节点。LineEdit、NumericUpDown、Select、ComboBox、DatePicker、AutoComplete、Mentions、TextArea、SearchEdit、ButtonSpinner 均可按当前各自属性绑定，单位从 kg 变为 lb。共用 LineEdit.InnerRightContentProperty 写入 g 后，仅 LineEdit、NumericUpDown、TextArea、SearchEdit 四项显示 g。ButtonSpinner 同名但注册独立。SearchEdit 的 RightAddOn 读回 OUT，画面是搜索按钮 GO 和框内单位，没有 OUT。后续绑定更新十项都能收到。

B、C 的临时外部派生原型保留原模板，Select 和 AutoComplete 将新属性转给现有模板入口。LineEdit、NumericUpDown、Select、AutoComplete 四个实例共用一个内容属性，写入 g 共收到 4 次通知，单向绑定源仍为 kg，后续改为 lb 四项都显示新值。共用模板字段时 LineEdit、Select 和 AutoComplete 显示 T，NumericUpDown 因现有模板字段独立仍显示 lb，说明实施 B 必须统一模板注册。C 通过四个 CLR 成员读写时，四项都显示模板内容，移除模板、重新赋值、更新绑定和清空后缀均符合预期。临时原型均已清理，未实施产品改动。正式实施需验证左右两侧、模板共享、绑定与样式、外接块与搜索按钮共存边界，并同步主题、Gallery 与文档。保留第 178 项专用语义样式和第 181 项搜索按钮约定，不预判第 233 项图标策略。

**已确认 C，已实施、已验证，已提交。** 包含 B。框内统一为 `InnerLeftContent`、`InnerRightContent` 及各自的 `Template`，内容和模板分别共享对应的 Avalonia 属性注册，不遮蔽继承成员，不保留双写入口。完整支持四个成员的控件通过现有属性实现 `IInputAffixes`，使表单助手和第三方控件具备编译期约束。仅提供内容的 TextBox 不强制实现。保留实际支持的 `LeftAddOn`、`RightAddOn` 及其模板，搜索按钮仍占 SearchEdit 的外部右侧。尺寸、样式和状态沿用独立接口，不恢复旧 13 项接口或添加通用 Extra。

### 213 ListBox 容器准备回调和默认行模板

**使用场景。** 自定义列表需要在行就绪时读取预选状态、订阅后续变化，回收前解除订阅。应用自定义 ItemTemplate 或为直接声明的行提供 ContentTemplate 时，筛选不能改变内容展示。这里比较行扩展时机，筛选刷新和隐藏策略留给 214，样式属性沿用 127。

**版本差异。** v6.3.5 的 protected virtual void PrepareListBoxItem(ListBoxItem listBoxItem, object? item, int index) 在默认启用状态写入后、首次应用当前行筛选结果前触发。当前 [ListBox](../../../src/AtomUI.Desktop.Controls/ListBox/ListBox.cs) 删除这个回调并重写 ContainerIndexChangedOverride，在索引变化时同步分割线和筛选状态。[CandidateList](../../../src/AtomUI.Desktop.Controls/Primitives/CandidateList/CandidateList.cs) 在 PrepareContainerForItemOverride 调用基类后设置候选的启用和高亮。它依赖此较早阶段，不能机械迁移到晚期回调。

**三案共同保留当前默认行行为。** [列表主题](../../../src/AtomUI.Desktop.Controls/ListBox/Themes/ListBoxTheme.axaml) 不再注入默认 ItemTemplate。[行模板](../../../src/AtomUI.Desktop.Controls/ListBox/Themes/ListBoxItemTheme.axaml) 对没有显式模板的字符串和 IListItemData 使用内置高亮文本。其他内容交给 ContentPresenter。筛选只决定匹配和默认文本高亮，继续尊重显式 [ItemTemplate](https://docs.avaloniaui.net/controls/data-display/collections/listbox)、行 ContentTemplate 和 DisplayMemberBinding，不改写用户模板。ItemTemplate 与 DisplayMemberBinding 不能同时显式设置。无需派生控件即可改外观。

```xml
<atom:ListBox ItemsSource="{Binding Cities}">
    <atom:ListBox.ItemTemplate>
        <DataTemplate x:DataType="local:City">
            <TextBlock Text="{Binding Name}" FontWeight="Bold" />
        </DataTemplate>
    </atom:ListBox.ItemTemplate>
</atom:ListBox>
```

**时机核对。** 以本地 /Users/chinboy/Projects/ReferenceProjects/Avalonia 的 12.2.1 标签 f82550b9cd 为准，核对 src/Avalonia.Controls 下的 ItemsControl.cs、Primitives/SelectingItemsControl.cs、VirtualizingStackPanel.cs、VirtualizingPanel.cs 和 Presenters/ItemsPresenter.cs。外部派生列表设置蓝色行禁用、红色行预选，查询 red。实测 Avalonia 的 PreparingContainer 事件发生时新建行尚无内容。旧回调看到蓝色行禁用但仍可见。PrepareContainerForItemOverride 调用基类后，蓝色行已隐藏，但红色行的 IsSelected 仍为 false。ContainerForItemPreparedOverride 调用基类后红色行才为 true，随后是公开 ContainerPrepared 事件。普通回收时，ClearContainerForItemOverride 进入时仍能读到数据，公开 ContainerClearing 事件触发时生成行的 Content 已清空。准备完成不保证布局已完成，也不代表行以后不会变化。

**A · 维持当前版，仅使用 Avalonia 扩展点。** 在 [ItemsControl](https://docs.avaloniaui.net/api/avalonia/controls/itemscontrol) 标准阶段完成工作。以下例子以 Watch 和 Unwatch 表示派生类对同一行的订阅和释放。

```csharp
protected override void ContainerForItemPreparedOverride(Control container, object? item, int index)
{
    base.ContainerForItemPreparedOverride(container, item, index);
    if (container is ListBoxItem row)
    {
        Watch(row, row.IsSelected);
    }
}

protected override void ClearContainerForItemOverride(Control container)
{
    try
    {
        if (container is ListBoxItem row)
        {
            Unwatch(row);
        }
    }
    finally
    {
        base.ClearContainerForItemOverride(container);
    }
}
```

优点是沿用框架入口，能精确选择基类调用前后，适合需要处理非标准容器的派生列表。缺点是每个派生类都要了解两个相似的准备方法、转型和基类调用顺序。上例覆盖正常回收，整体模板退役时还需自行跟踪容器离开旧面板。实测先撤下再重套列表模板，单靠标准清理路径仍有两个旧行没有收到配对清理。普通列表的公开事件继续可用。

**B · 与 122 的 ListView 对齐，提供一对强类型回调，框架保证清理。** 拟议的两个 protected virtual 回调默认为空。框架在 ContainerForItemPreparedOverride 调用基类并同步选中状态后、ContainerPrepared 事件前调用 OnItemPrepared。OnItemClearing 在对应容器结束本次使用、旧内容被重置前调用。重写这两个回调无需调用 base，框架仍完成默认准备和释放，标准 Avalonia 重写入口保留。

```csharp
protected override void OnItemPrepared(ListBoxItem container, object? item, int index)
{
    Watch(container, container.IsSelected);
}

protected override void OnItemClearing(ListBoxItem container)
{
    Unwatch(container);
}
```

index 是当前 Items 索引，包含被筛选隐藏的条目。仅索引变化时继续用 ContainerIndexChangedOverride 或 ContainerIndexChanged，避免因插入前项重复订阅。新建、复用、直接提供的行都按每次使用配对。清理不销毁应用提供的内容、模板和绑定，重套模板或换面板要补齐遗漏清理，避免正常回收与面板退出各通知一次。列表整体临时离树但容器仍归原面板时不结束使用。普通高亮和筛选更新不启动新一轮准备。

优点是行类型、选择时机和释放责任明确。可参考 WinUI ItemsRepeater 的 [ElementPrepared](https://learn.microsoft.com/en-us/windows/windows-app-sdk/api/winrt/microsoft.ui.xaml.controls.itemsrepeater.elementprepared) 和 [ElementClearing](https://learn.microsoft.com/en-us/windows/windows-app-sdk/api/winrt/microsoft.ui.xaml.controls.itemsrepeater.elementclearing) 配对思路，具体调用顺序按 Avalonia 实现。代价是增加两个受保护入口并承担生命周期跟踪。不能在 OnItemPrepared 中干预首次筛选之前的状态。需要捕获第一次可见性变化时，可在标准 PrepareContainerForItemOverride 调用 base 之前开始观察，实测能捕获蓝色行首次隐藏和随后恢复，但订阅时默认内容及启用状态尚未写入。

**C · 在 B 上保留旧回调独有的时机。** 增加 protected virtual void OnItemPreparing(ListBoxItem container, object? item, int index)，默认内容和启用状态已设置、当前筛选结果尚未应用时调用。此时用于观察初始投影，不能用来读取同步后的选择。它只针对本次容器准备，不在每次筛选时重发。保留 B 的两个回调及清理保障。

```csharp
protected override void OnItemPreparing(ListBoxItem container, object? item, int index)
{
    WatchVisibility(container, container.IsEnabled);
}

protected override void OnItemPrepared(ListBoxItem container, object? item, int index)
{
    Watch(container, container.IsSelected);
}

protected override void OnItemClearing(ListBoxItem container)
{
    UnwatchVisibility(container);
    Unwatch(container);
}
```

在 v6.3.5 的原回调中订阅可见性变化，实测既能读取 blue 的默认禁用状态，又能观察到首次隐藏。当前版的标准准备方法没有完全相同的插入位置。若派生类确实需要同时满足这两点，C 优于 B。代价是需要区分 Preparing 与 Prepared，形成三个受保护回调，若早期回调曾开始而流程中断也必须能撤销其临时状态。C 的精确时机用旧入口验证，三回调组合尚未写入产品。

**行为证据与边界。** 外部 AXAML、.NET 10 与 Avalonia 12.2.1 Headless、Skia 对照两版可见内容。筛选 red 时，旧版将显式列表模板的 CUSTOM 和直接行模板的 INLINE 都换成 red，当前版两者保持原样。未设置模板时当前版的 ItemTemplate 为 null，字符串和 ListItemData 均能显示。使用 DisplayMemberBinding 并在 CompiledBinding 显式指定 City 数据类型，旧版单独设它即因主题 ItemTemplate 冲突抛出 InvalidOperationException，当前版得到 red、blue 两行，过滤后只剩 red，清空后恢复。当前版同时显式设置两者仍按 Avalonia 规则报错。

普通滚动、插入、直接行增删和重置共 39 次准备、39 次清理。切换整个控件模板时，ItemsPresenter.ResetState 经 VirtualizingPanel.Detach 清空 Children，未逐行进入 ClearItemContainer。临时 B 原型对仍在使用的行额外观察离开面板，按容器身份只清理一次。包含变更 ItemTemplate、撤下与恢复列表模板、列表离树重挂、虚拟与普通面板切换、换源、直接行和 120 项滚动的检查为 51 次准备、51 次清理，38 次复用，未观察到重复通知、内容错配或遗漏，最终活动行计数为 0。这是临时原型的计数，不代表产品已实现，也不是 GC 回收证明。临时产物已清理。实施还应验证异常与重入、旧对象释放和 CandidateList 的候选行为。

**已确认 B，已实施、已验证，已提交。** 与 122 对齐，新增可选重写的 `OnItemPrepared(ListBoxItem container, object? item, int index)` 和 `OnItemClearing(ListBoxItem container)`。前者在默认行状态、筛选和选择同步后调用，后者在本次使用结束、旧内容清理前调用。框架独立完成准备和清理，不要求派生类调用基类回调。保留标准 Avalonia 入口，不新增早期 `OnItemPreparing`。维持当前行模板，无主题默认 `ItemTemplate`，筛选尊重自定义模板和 `DisplayMemberBinding`。

### 214 ListBox 隐藏未匹配项与主动刷新筛选

**场景。** 列表按 red 筛选，显示红色条目并绑定 FilterResultCount。把已命中的条目从 red 改成 green，再把未命中的 blue 改成 red，行、命中数和空状态应同步。也要支持不发通知的数据和一批修改后统一刷新。

**版本差异和既定边界。** v6.3.5 由 FilterHighlightStrategy 中的 HideUnMatched 位控制隐藏，没有 RefreshFilter()。当前 [ListBox](../../../src/AtomUI.Desktop.Controls/ListBox/ListBox.cs) 增加可绑定的 IsUnmatchedItemHidden（默认 true）和 public void RefreshFilter()。第 127 项已决定隐藏与高亮独立，第 213 项已决定保留显式模板。三案都保留这两个新入口和上述决定，不合并开关，不要求为重新筛选清空再设置 FilterValue。

- Filter 或 FilterValue 为 null 时停用筛选，FilterResultCount 为 0。空字符串仍是有效查询，内置 Contains 对非空引用的字符串可以匹配空串。FilterResultCount 是命中位置数，与实现的容器数、业务可见行数分开。仅切换 IsUnmatchedItemHidden 不重新求值。非空数据零命中时，开启隐藏按现有空状态设置处理，关闭隐藏后展示业务可见的行。不能把业务隐藏的行强制显示。
- [筛选逻辑](../../../src/AtomUI.Desktop.Controls/ListBox/ListBox.Filter.cs) 已响应集合变化、筛选值、规则与取值委托替换。[直接提供的 ListBoxItem](../../../src/AtomUI.Desktop.Controls/ListBox/ListBoxItem.cs) 在列表内修改 Content 时已有主动刷新路径。数据对象的绑定可单独更新文字，当前并不会因此自动更新匹配结果。所有方案保留 RefreshFilter()，供非通知对象、未向上通知的深层修改、闭包变量及规则内部变化使用。

**A · 维持当前版，由调用者刷新数据项的原地修改。** 示例中的 item 是实现 IListItemData 和 INotifyPropertyChanged 的数据对象。list.FilterValue 已为 red。

```csharp
item.Content = "green";
list.RefreshFilter();
```

[Avalonia 集合绑定说明](https://docs.avaloniaui.net/docs/data-binding/how-to-bind-to-a-collection) 区分集合结构变更和项目属性变更。当前方案免去逐项筛选订阅，便于批量改完只刷新一次。代价是业务代码必须能访问控件或安排额外通知，漏掉一次调用就可能出现文字与计数不一致。每次 RefreshFilter() 重算整表。

**B · 筛选期间自动跟踪数据项通知，无额外开关。** [DynamicData AutoRefresh](https://www.reactiveui.net/api/DynamicData/DynamicData/ObservableListEx/AutoRefresh/) 配合 Filter 能按发生属性变化的数据项重新判断。这里借鉴其行为，无需引入依赖。

```csharp
item.Content = "green";
```

默认使用 IListItemData.Content 时只处理 Content 或全部属性变更通知。若指定 FilterValueSelector，委托的依赖无法静态确定，收到条目任一属性通知时重新判断该对象的所有位置。其他依赖对象自身 ToString() 的默认取值同样不能猜测依赖。优点是常规绑定无需操作列表，虚拟化屏幕外的数据同样参与计数。代价是筛选期间要跟踪所有相关通知型数据对象，无法暂停高频属性更新产生的重算。直接 ListBoxItem 只走内容变化路径，不能因布局、可见性或高亮的属性变化递归筛选。

**C · 采用 B 的默认行为，提供可关闭的实时筛选。** 拟增加可绑定、可用样式设置的 StyledProperty<bool> IsLiveFilteringEnabled，默认 true。借鉴 [WPF 的实时筛选开关](https://learn.microsoft.com/en-us/dotnet/api/system.windows.data.collectionviewsource.islivefilteringrequested?view=windowsdesktop-10.0)，默认值和具体订阅范围为 AtomUI 方案。普通场景与 B 完全相同。需要按批次控制更新时可选择关闭。

```xml
<atom:ListBox x:Name="Results" ItemsSource="{Binding Rows}"
              FilterValue="red" IsLiveFilteringEnabled="False" />
```

```csharp
item.Content = "green";
otherItem.Content = "red";
Results.RefreshFilter();
```

关闭仅停止数据对象属性引起的自动重筛，集合结构、直接行 Content、查询和规则变化仍按现有契约处理，正常文本绑定也继续更新。筛选期间重新打开立即全量校准一次，此后增量处理。用开关临时暂停并恢复时，无需再额外调用 RefreshFilter()。优点是默认不要求额外配置，同时可控制批量数据及高频自定义选择器的成本。代价是增加一个公开布尔属性，关闭期间允许文字先于匹配结果更新。它不暂停整个列表或所有数据通知。

**实测。** 外部编译 AXAML，.NET 10、Avalonia 12.2.1 Headless 与 Skia。v6.3.5 在原地修改后仍显示 red。当前版 red 改 green 后已显示 green，但属性与绑定到计数的文本仍是 1。显式刷新后为 0 并显示 EMPTY。blue 改 red 后未主动退出空状态，显式刷新后显示 red，计数为 1。关闭隐藏时零命中仍显示两行，开启后显示空状态，切换开关没有额外调用选择器。直接行修改会刷新，业务隐藏的匹配行仍参与计数但不被强制显示。

临时派生原型通过测试专用反射接入当前匹配表和发布逻辑，验证 B、C 的通知与显示，产品实现应直接复用内部逻辑，不需要反射。相同场景在自动模式下计数依次 1、0、1，空状态同步。重复引用的同一对象只监听一次，两处命中同时失效只发一次计数变化。1,000 个不同通知型对象中，最后一个容器未实现，将该条改为不命中时，全量刷新调用选择器 1,000 次，自动原型调用 1 次，计数均为 999。自动原型需跟踪 1,000 个对象。100 次无关属性通知在默认 Content 路径不触发求值，自定义选择器路径调用 100 次。这里只比较选择器调用次数，不代表总体耗时。换源后修改旧对象无影响，离树时跟踪数为 0，重挂后按当前数据恢复。C 的 AXAML 绑定关闭后跟踪数归零，批量修改再调用一次 RefreshFilter() 后两项命中，集合追加仍正常，恢复开启立即重算。没有改动产品代码，临时文件已清理。

**实施边界。** 本地 /Users/chinboy/Projects/ReferenceProjects/Avalonia 的 12.2.1 标签下，ItemsSourceView 处理集合变化，WeakEvents.ThreadSafePropertyChanged 支持将属性通知派发到 UI 线程。AvaloniaListExtensions.TrackItemPropertyChanged 不支持集合 Reset，不能直接作为完整方案。实施 B 或 C 时按引用身份跟踪对象及全部位置，保留现有集合增量更新，不在每次集合修改时重建全部订阅。覆盖重排、重置、删除最后一个引用、换源、停用筛选、离树重挂、过期通知、重入与选择器异常。还需核对 CandidateList 的高亮和可用性、订阅释放、批量性能及 AOT。以上未作为原型通过项。

**已确认 C，已实施、已验证，已提交。** `IsLiveFilteringEnabled` 为可绑定、可设样式的布尔属性，默认 `true`。按 B 跟踪通知型数据项及其重复位置，增量更新可见性、命中数和空状态。关闭时只停止数据项属性引起的重筛，集合变化、直接行内容、查询与规则变化继续生效。重新开启且筛选有效时全量校准一次。保留 `RefreshFilter()` 供手动批量刷新、无通知数据和外部规则变化使用，`IsUnmatchedItemHidden` 独立控制隐藏，默认 `true`。

### 215 ScrollBar 自动隐藏、延迟与展开状态扩展点

**场景。** 列表在 Lite 模式下使用覆盖式滚动条，关闭自动隐藏时希望离开视口仍能看见滚动条。派生滚动条需要在真正展开和收起后记录状态。运行时切换自动隐藏策略、快速移出、跨边界拖动和释放均应有可预测的结果。这里只讨论滚动条的状态和扩展点，轨道、滑块及局部主题定制交给 216。

**版本差异。** v6.3.5 在 [AbstractScrollBar](../../../src/AtomUI.Controls/ScrollViewer/AbstractScrollBar.cs) 提供 protected virtual void UpdateIsExpandedState()，[ScrollBar](../../../src/AtomUI.Desktop.Controls/ScrollViewer/ScrollBar.cs) 重写它。只在 AllowAutoHide 变化时调用，绕开 Avalonia 对该属性的默认处理。旧代码还借助反射停止私有计时器、写入原生展开状态。当前版移除该方法、内部 IsEffectiveExpanded 和反射适配，调用原生状态机。第三方派生类原本可以替换自动隐藏配置变化的处理，三案均可观察配置和状态，但不会交出原生计时器控制权。保留已有拖动能力，不把原回调误当成拖动或展开完成事件。

**原生行为。** 在本地 /Users/chinboy/Projects/ReferenceProjects/Avalonia 的 12.2.1 标签 f82550b9cd 核对 src/Avalonia.Controls/Primitives/ScrollBar.cs、ScrollViewer.cs 以及 src/Avalonia.Themes.Fluent/Controls 下的两个模板。

- [ScrollBar](https://docs.avaloniaui.net/api/avalonia/controls/primitives/scrollbar) 继承的 AllowAutoHide 默认 true，ShowDelay、HideDelay 是 TimeSpan，默认分别 500、2000 毫秒。进入滚动条触发展开等待，离开或在外释放后触发收起等待。切到 false 会取消等待并使 IsExpanded 为 true，切回 true 则按当前指针状态同步。IsExpanded 的注册为只读 DirectProperty。官网概览显示 set，匹配版本源码是 private set，外部程序集也未找到公开 setter。可直接绑定读取，不遮蔽框架成员。
- [ScrollViewer](https://docs.avaloniaui.net/api/avalonia/controls/scrollviewer) 的 IsExpanded 汇总两根滚动条的展开状态，任一展开即为 true。它不等同于存在可滚动范围、滚动条是否占位、当前透明度或滑块宽度。普通模式关闭自动隐藏时预留空间，允许自动隐藏时覆盖内容，现有普通模式仍显示滚动条。Lite 始终覆盖内容。各方向的 ScrollBarVisibility 仍决定是否需要滚动条。
- 内置两根滚动条的时间可直接用局部样式设置。外部 AXAML 实测两根均收到 150 和 250 毫秒。三个方案都沿用该方式，不新增 Viewer 延迟属性、切换命令或第二套状态。

```xml
<atom:ScrollViewer IsLiteMode="True" AllowAutoHide="{Binding AutoHide}">
    <atom:ScrollViewer.Styles>
        <Style Selector="atom|ScrollBar">
            <Setter Property="ShowDelay" Value="0:0:0.150" />
            <Setter Property="HideDelay" Value="0:0:0.250" />
        </Style>
    </atom:ScrollViewer.Styles>
    <Border Width="640" Height="900" />
</atom:ScrollViewer>
```

**共同建议，尚待确认。** 修正 [ScrollViewerTheme](../../../src/AtomUI.Desktop.Controls/ScrollViewer/Themes/ScrollViewerTheme.axaml) 的 Lite 透明度条件。AllowAutoHide 为 false 时有滚动范围的滚动条常显，保留覆盖布局、细滑块和悬停或按下时的即时加粗。为 true 时，进入视口即时显示细条，进入滚动条才开始 ShowDelay。已展开后移出视口，直到 HideDelay 到期、两轴均收起且指针在外、没有拖动时才淡出。短暂停留未展开就离开时可以立即隐藏。延迟用于原生展开和收起，不能让 ShowDelay 阻挡指针进入内容区的首次反馈。拖动中保持可见。只改默认 ControlTheme 条件，保留默认动效与拖动释放机制，不通过代码回写透明度。与 [Flutter thumbVisibility](https://api.flutter.dev/flutter/material/Scrollbar/thumbVisibility.html) 显式常显时不再淡出的语义一致，触发方式按 AtomUI 的桌面交互。代价是展开后离开时默认会比当前版多保留约 2 秒。

**A · 沿用原生属性变化入口。** 当前版可在派生类重写 OnPropertyChanged，在基类处理完后按字段判断。普通使用者通过 IsExpanded 绑定或 GetObservable 观察。

```csharp
protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
{
    base.OnPropertyChanged(change);
    if (change.Property == IsExpandedProperty)
    {
        RecordExpansion(IsExpanded);
    }
}
```

优点是没有新增方法，同时能通过 AllowAutoHideProperty 单独观察策略。缺点是扩展作者需了解基类调用顺序及两个字段的含义，漏调 base 会影响滚动条自身的状态处理。适合大部分定制只使用 AXAML 的情况。

**B · 增加实际展开状态变化回调。** 在 AbstractScrollBar 提供默认空实现的 protected virtual void OnIsExpandedChanged(bool oldValue, bool newValue)。在原生实际状态变化后调用一次，保持 IsExpanded 为唯一状态源，无需重写者调用 base 来维持计时器或拖动行为。按项目规范，回调按实际时机使用 On。命名与 Avalonia 12.2.1 NumericUpDown.OnIsReadOnlyChanged 及项目 [ButtonSpinner.OnIsSpinEnabledChanged](../../../src/AtomUI.Desktop.Controls/ButtonSpinner/ButtonSpinner.cs) 一致。

```csharp
protected override void OnIsExpandedChanged(bool oldValue, bool newValue)
{
    RecordExpansion(newValue);
}
```

优点是直接获得真正的展开变化，进入、离开和配置切换走同一路径。代价是增加一个受保护成员。若希望对每次配置切换作出响应，即使展开结果未变，也需另通过 AllowAutoHideProperty 观察。该回调不表示动画完成，不允许取消或改写结果。

**C · 在 B 上再提供自动隐藏配置变化回调。** 增加默认空实现的 protected virtual void OnAllowAutoHideChanged(bool oldValue, bool newValue)。旧 UpdateIsExpandedState 中只依赖策略变化的扩展可放在这里。仍由 Avalonia 先更新原生状态，无需调用基类回调。

```csharp
protected override void OnAllowAutoHideChanged(bool oldValue, bool newValue)
{
    RecordAutoHide(newValue);
}

protected override void OnIsExpandedChanged(bool oldValue, bool newValue)
{
    RecordExpansion(newValue);
}
```

优点是配置和状态分别具备强类型入口。试验中保持悬停并关闭再开启自动隐藏时，只有两次策略通知。代价是增加第二个回调。策略改变可能在基类处理中同步引发状态变化，此时状态回调可能先于策略回调，二者没有固定一一配对关系。仅在派生控件需要独立处理两类变化时有优势。

**实测与边界。** 外部编译 AXAML、Avalonia 12.2.1 Headless 和 Skia 对照 v6.3.5 与当前版。沿用 260 × 120 视口、640 × 900 内容、双轴 Auto、关闭动效的场景，检查指针命中滑块内部 Border、Track、裁剪、坐标、逻辑与视觉祖先、滚动范围和实际像素。独立滚动条进入并离开后，旧回调触发 0 次，随后关闭再开启策略共触发 2 次。当前独立滚动条在 150 毫秒进入等待及 250 毫秒收起等待后产生两次状态变化，外部绑定同步更新。零延迟在事件循环后生效。短停 40 毫秒移出未展开。在收起等待中关闭自动隐藏，旧计时结束后仍保持展开。

- 当前 Lite 关闭自动隐藏且指针在外时，纵横两条 IsExpanded 均为 true，但 Opacity 为 0，滑块采样中非白像素为 0。AXAML 透明度条件原型变为 1 和 28，视口仍为 260 × 120。普通模式关闭自动隐藏时视口为 252 × 112。悬停滑块宽度从 2 变为 8 DIP，无需等 ShowDelay。
- 实际按下纵向滑块并拖出视口，滚动偏移达到 780。原版主题松开时条已透明、分隔角仍可见。原型松开时仍显示细条，等待超过 250 毫秒后滚动条和分隔角共同隐藏。原型仅用于检验主题条件，未改动产品代码。
- 外部派生原型在 OnPropertyChanged 中转交 B、C 回调。未调用基类回调时仍能正常计时。未改共享基类和主题。实施需验证两个方向、动态配置、拖动失捕、模板替换、嵌套滚动、动效开启及本地绑定。临时文件已清理。

**已确认 B，已实施、已验证，已提交。** 按共同建议修正 Lite 透明度，在 `AbstractScrollBar` 提供默认空实现的 `protected virtual void OnIsExpandedChanged(bool oldValue, bool newValue)`。只在原生实际状态变化后通知一次，无需派生类调用基类回调。策略变化通过 `AllowAutoHideProperty` 观察，不恢复旧回调和私有反射，不加第二套计时器或 Viewer 延时属性。保留原生 TimeSpan 延迟及只读 IsExpanded。关闭自动隐藏时 Lite 滚动条常显且保持覆盖布局。开启时进入视口立即显示，悬停或按下立即加粗，已展开后移出视口按 HideDelay 延迟收起，两轴都收起且无悬停、拖动时才淡出。

### 216 ScrollViewer 滚动条轨道、滑块与局部主题的定制方式

**场景。** 给带 orders 类的一个 ScrollViewer 的两轴轨道设置浅蓝底，滑块圆角改为 3。局部主题的静止、悬停和按下颜色默认保留，内容里嵌套的另一个 ScrollViewer、兄弟实例和独立 ScrollBar 不受影响。另比较只改纵向以及独立滚动条的便利性。自动隐藏、延迟和拖动可见性按 215 执行。

**版本差异。** 这项主要涉及模板和样式选择器。v6.3.5 的横纵滚动条分别声明模板，层级为 Border#Frame、Grid#RootLayout、Track#PART_Track，Thumb 为 atom:ScrollBarThumb#PART_Thumb。当前 [ScrollBar 主题](../../../src/AtomUI.Desktop.Controls/ScrollViewer/Themes/ScrollBarTheme.axaml) 和[配套原生主题](../../../src/AtomUI.Desktop.Controls/ScrollViewer/Themes/AvaScrollBarTheme.axaml) 复用各自的方向模板，去掉 Grid。PART_Track、PART_Thumb、两个翻页按钮和[宿主](../../../src/AtomUI.Desktop.Controls/ScrollViewer/Themes/ScrollViewerTheme.axaml)的两轴滚动条名称保留。旧 Grid 路径失效，Frame 仍在。[滑块主题](../../../src/AtomUI.Desktop.Controls/ScrollViewer/Themes/ScrollBarThumbTheme.axaml) 继续消费颜色和圆角 Token，Lite 粗细由悬停与按下驱动。内部 Indicator 改用[局部 ControlTheme](../../../src/AtomUI.Desktop.Controls/Primitives/IndicatorScrollViewer/Themes/IndicatorScrollViewerTheme.axaml)，不把内部资源键、重复按钮或已移除的 Grid 作为新公共入口。

**职责。** [Avalonia Track](https://docs.avaloniaui.net/api/avalonia/controls/primitives/track) 继承 Control，没有 Background。PART_Track 负责范围和拖动布局。当前能画整段轨道底色的是承载它的 Border，实测单设 ScrollBar.Background 也不会传到该 Border。本地 /Users/chinboy/Projects/ReferenceProjects/Avalonia 的 12.2.1 标签 f82550b9cd 中，src/Avalonia.Themes.Fluent/Controls/ScrollBar.xaml 也用单独的 TrackRect 绘制轨道。[Flutter ScrollbarThemeData](https://api.flutter.dev/flutter/material/ScrollbarThemeData-class.html) 区分 trackColor 和 thumbColor，本地 /Users/chinboy/Projects/ReferenceProjects/flutter 的 abaf9c52378 也可核对这两个职责。AtomUI 无需新建轨道控件或改动命中层。

**A · 维持现有模板选择器。** 以下为当前未声明语义部件时的既有用法。两版实测可通过 [Avalonia 模板选择器](https://docs.avaloniaui.net/docs/styling/style-selector-syntax) 跨两层模板命中目标。

```xml
<Style Selector="atom|ScrollViewer.orders /template/ atom|ScrollBar /template/ Border#Frame">
    <Setter Property="Background" Value="#DBEAFE" />
</Style>
<Style Selector="atom|ScrollViewer.orders /template/ atom|ScrollBar /template/ atom|ScrollBarThumb#PART_Thumb">
    <Setter Property="CornerRadius" Value="3" />
</Style>
```

优点是没有新增公开类型，熟悉 Avalonia 的模板作者可精确限制方向与层级。缺点是应用必须知道背景实际画在 Frame，并依赖两个模板层级及节点名称。RootLayout 的移除已说明这类路径的维护成本。

**B · 从 ScrollViewer 定制自己的两根滚动条。** 拟通过[语义部件生成器](../../architecture/systems/theming/semantic-parts.md)提供 ScrollViewerTrackStyle 和 ScrollViewerThumbStyle。两者是生成的样式入口，不新增视觉节点。前者面向轨道背景 Border，后者面向现有 ScrollBarThumb。

```xml
<Style Selector="atom|ScrollViewer.orders">
    <atom:ScrollViewerTrackStyle x:SetterTargetType="Border">
        <Setter Property="Background" Value="#DBEAFE" />
    </atom:ScrollViewerTrackStyle>
    <atom:ScrollViewerThumbStyle x:SetterTargetType="atom:ScrollBarThumb">
        <Setter Property="CornerRadius" Value="3" />
    </atom:ScrollViewerThumbStyle>
</Style>
```

在宿主的横纵滚动条各加静态 semantic-scope-scroll-bar 锚点，两个语义部件使用 Multiple 和 CrossNestedOwners，路径为 /template/ .semantic-scope-scroll-bar /template/ .semantic-track 及 /template/ .semantic-scope-scroll-bar /template/ .semantic-thumb。静态标记分别在现有 Frame 和 PART_Thumb 上。优点是调用方从常用的 ScrollViewer 出发，默认限定该实例自身的两条滚动条，避免依赖模板部件名。缺点是两个专用样式不能直接用于独立 ScrollBar，轨道背景 Border 自身也没有 Orientation。仅定制单方向时 C 更方便。

**C · 从 ScrollBar 提供相同两种样式。** 拟生成 ScrollBarTrackStyle 和 ScrollBarThumbStyle，分别在 ScrollBar 内以 /template/ .semantic-track 和 /template/ .semantic-thumb 对应单个目标。只生成这一对，不与 B 叠加。

```xml
<Style Selector="atom|ScrollViewer.orders /template/ atom|ScrollBar">
    <atom:ScrollBarTrackStyle x:SetterTargetType="Border">
        <Setter Property="Background" Value="#DBEAFE" />
    </atom:ScrollBarTrackStyle>
    <atom:ScrollBarThumbStyle x:SetterTargetType="atom:ScrollBarThumb">
        <Setter Property="CornerRadius" Value="3" />
    </atom:ScrollBarThumbStyle>
</Style>
```

优点是独立 ScrollBar 或已有定制宿主都能使用同一对样式。选择器末尾加 :vertical 即可只改纵向，另一个方向保留原样。缺点是为单个 ScrollViewer 限定作用域时仍需知道它的模板包含 ScrollBar。宽泛的类型选择器缺少这层归属约束。

**局部主题和优先级。** 三案都保留现有 [ScrollViewerToken](../../../src/AtomUI.Desktop.Controls/ScrollViewer/ScrollViewerToken.cs)。需要统一一片区域的滑块色、圆角、粗细及轨道内距时使用 ThemeConfigProvider。它按主题作用域影响同一身份的控件，包括嵌套实例，不能保证只改外层。两版没有供轨道背景使用的独立 Token。三案均不再增加 轨道或滑块属性、额外资源键或重复的主题对象。若只改静止色且要保留主题交互色，在专用滑块 Style 内使用下列限定，直接无条件设置 Background 实测可能同时盖住悬停与按下颜色。

```xml
<Style Selector="^:not(:pointerover):not(:pressed)">
    <Setter Property="Background" Value="#2563EB" />
</Style>
```

**验证。** 外部编译 AXAML、Avalonia 12.2.1 Headless 和 Skia，在 260 × 120 双轴滚动区展示 640 × 900 的内容，内嵌第二个双轴滚动区，旁置兄弟和独立滚动条。A 在两版正式模板上验证。B、C 用项目生成器对临时派生声明与静态模板生成专用 Style，AXAML 声明样式并按实际帧采样。临时模板保留两层模板归属、真实 ScrollViewer、ScrollBar、Track 和 ScrollBarThumb，内容呈现器与翻页按钮用公开 Avalonia 对应件代替内部类型，未改产品。各方案均命中外层两轴，轨道 #DBEAFE、圆角 3。加入静止色限定后，外层滑块静止 #2563EB、悬停 #BE123C、按下 #9F1239，内层保持局部主题 #E11D48、圆角 2，兄弟保持 #D9D9D9、圆角 4。移除 orders 恢复局部主题，重新应用及重套模板后再次命中。B、C 原型拖动 34 DIP 后纵向偏移约 294.23，轨道翻页纵向 112、横向 252，视口 252 × 112。C 单独追加纵向条件与独立滚动条测试也通过。临时文件已清理。

实施仍需在正式主题上验证生成契约、两轴和嵌套隔离、局部主题动态切换、移除与重套、翻页与拖动、Lite 及 215 的自动隐藏规则、原生和 Indicator 专用主题边界。不得以代码查找节点并赋值代替专用 Style。

**已确认 C，已实施、已验证，已提交。** 仅在 `ScrollBar` 上声明 `track` 和 `thumb` 两个语义部件，生成 `ScrollBarTrackStyle` 与 `ScrollBarThumbStyle`，分别命中现有的轨道背景 Border 和 ScrollBarThumb。独立滚动条和宿主内的两轴共用同一对样式，允许按方向筛选。保持原有模板交互及 ScrollViewerToken 局部主题能力。不增加 Viewer 同义样式、新视觉节点或重复主题入口。

### 217 GroupBox 标题缺口、边框和内容间距的模板约定

**场景。** 网络设置分组的标题后需要一个有独立底色的 VPN 标记。希望边框缺口包含图标、标题和标记，变更标题或调整位置后能跟随实际尺寸。正文 Padding 只计算一次。只改颜色、字体、内边距时继续使用控件属性和四个现有专用 Style。

**版本差异。** 七个标题属性与五个控件 Token 名称和类型未变。v6.3.5 由 GroupBox 自行测量和排列 Border#PART_Frame，依赖 Decorator#PART_HeaderContent 计算缺口，主题在布局根重复使用外部 Margin，并把控件 Padding 传给正文 Margin。当前 [GroupBox](../../../src/AtomUI.Desktop.Controls/GroupBox/GroupBox.cs) 声明 Border 类型的 PART_HeaderContent，去掉 MeasureOverride 和 ArrangeOverride 的自有实现，新增 OnCreateAutomationPeer 和 OnPropertyChanged 重写，继承的标准布局扩展点仍可用。[内置主题](../../../src/AtomUI.Desktop.Controls/GroupBox/Themes/GroupBoxTheme.axaml) 根为 DockPanel#PART_Frame，移除 PART_HeaderContainer，用根 Margin 预留 BorderThickness，正文 ContentPresenter.Padding 直接接收宿主 Padding。新 :has-title 与 :has-icon 控制空白标题、单图标与组合显示。背景遵守 BackgroundSizing，边框按实际标题范围剪去缺口。无障碍角色为 Group，默认名称来自完整 HeaderTitle，显式名称及关联标签优先。

**三案共同约定。** 保留新版的布局、绘制、无障碍和[专用样式](../../../src/AtomUI.Desktop.Controls/GroupBox/GroupBox.SemanticParts.cs)。内置标题用 GroupBoxHeaderStyle 调整整体背景、Padding 和对齐，GroupBoxIconStyle、GroupBoxTitleStyle 负责图标和默认文字。GroupBoxContentStyle.Padding 表示正文总内边距，覆盖模板传入值，移除覆盖后重新跟随宿主 Padding。正文外仍有边框预留，Margin 只在控件外生效。完整自定义模板可省略 PART_HeaderContent，此时模板自行绘制背景和外框。保留部件但隐藏它时，框从顶部闭合。无需恢复旧包装层，不将 PART_Frame 的具体类型作为外部绘制前提。

```xml
<Style Selector="atom|GroupBox.network">
    <atom:GroupBoxHeaderStyle x:SetterTargetType="Border">
        <Setter Property="Padding" Value="10,2" />
    </atom:GroupBoxHeaderStyle>
    <atom:GroupBoxContentStyle x:SetterTargetType="ContentPresenter">
        <Setter Property="Padding" Value="16,12" />
    </atom:GroupBoxContentStyle>
</Style>
```

**A · 保留 Border 类型要求。** 标题和 VPN 标记放在具名 Border 中。以下为替换 ControlTemplate 时使用的内容片段。框架读取标题块的实际边界，模板自己安排位置、图标、空标题行为及正文。遵循 [Avalonia 命名模板部件约定](https://docs.avaloniaui.net/docs/custom-controls/templated-controls)。

```xml
<DockPanel Margin="{TemplateBinding BorderThickness}">
    <Border Name="PART_HeaderContent" DockPanel.Dock="Top"
            HorizontalAlignment="Center" Margin="16,8,16,0">
        <Grid ColumnDefinitions="*,Auto" ColumnSpacing="6">
            <TextBlock Text="{TemplateBinding HeaderTitle}" TextTrimming="CharacterEllipsis" />
            <Border Grid.Column="1" Background="#DBEAFE" Padding="4,0" CornerRadius="3">
                <TextBlock Text="VPN" Foreground="#1D4ED8" />
            </Border>
        </Grid>
    </Border>
    <ContentPresenter Name="PART_ContentPresenter" Content="{TemplateBinding Content}"
                      ContentTemplate="{TemplateBinding ContentTemplate}" Padding="{TemplateBinding Padding}" />
</DockPanel>
```

优点是可用同一 Border 表达标题背景、内边距和缺口，符合现有 GroupBoxHeaderStyle 的 Setter 类型。缺点是只需要几何范围的模板也必须包一层 Border。旧版有效的 Decorator 在当前版编译时报 AVLN2207。

**B · 将缺口定位部件放宽至 Control。** 将 TemplatePart 声明、名称查找和持有的引用统一成 Control。命名部件负责提供可见性、实际 Bounds 及到宿主的变换。内置标题仍用 Border，GroupBoxHeaderStyle 的公开 Setter 类型仍为 Border。完整自定义模板省略 Border 时可继续使用缺口绘制，不能把普通 Grid 标成承诺了 Border 属性的 semantic-header。如需支持这一专用样式，应保留对应的带标记 Border。下例替换 A 的标题块，外层布局与正文相同。

```xml
<Grid Name="PART_HeaderContent" DockPanel.Dock="Top"
      HorizontalAlignment="Center" Margin="16,8,16,0"
      ColumnDefinitions="*,Auto" ColumnSpacing="6">
    <TextBlock Text="{TemplateBinding HeaderTitle}" TextTrimming="CharacterEllipsis" />
    <Border Grid.Column="1" Background="#DBEAFE" Padding="4,0" CornerRadius="3">
        <TextBlock Text="VPN" Foreground="#1D4ED8" />
    </Border>
</Grid>
```

[Qt QGroupBox](https://doc.qt.io/qt-6/qgroupbox.html) 也根据标题几何安排边框。本地 /Users/chinboy/Projects/ReferenceProjects/qtbase 的 4adcacbd033，src/widgets/styles/qcommonstyle.cpp 中 CC_GroupBox 从绘制区减去标题与可选复选框的范围。B 复用已有绘制，无新增公开属性或类型，支持 Decorator、Grid、StackPanel 等不同布局。缺点是只想增加一个标记仍要重写整个模板，同时区分几何部件和语义样式的要求。

**C · 包含 B，并允许单独替换标题文字的呈现。** 拟增加可绑定、可设样式的 IDataTemplate? HeaderTitleTemplate 及对应注册字段，默认 null。模板数据就是 HeaderTitle 字符串，保留原 HeaderIcon 的位置和显示规则。仅有图标或 HeaderTitle 为空白时不显示自定义标题内容。清空模板回到当前默认文字。GroupBoxHeaderStyle 作用于含图标的整个标题块，GroupBoxTitleStyle 和现有标题字体、画刷设置仍作用于内置文字，应用负责自定义模板内的排版、样式和截断。自定义内容不额外改变默认无障碍名称。

```xml
<atom:GroupBox HeaderTitle="网络设置" Padding="16,12">
    <atom:GroupBox.HeaderTitleTemplate>
        <DataTemplate x:DataType="x:String">
            <Grid ColumnDefinitions="*,Auto" ColumnSpacing="6">
                <TextBlock Text="{Binding}" TextTrimming="CharacterEllipsis" />
                <Border Grid.Column="1" Background="#DBEAFE" Padding="4,0" CornerRadius="3">
                    <TextBlock Text="VPN" Foreground="#1D4ED8" />
                </Border>
            </Grid>
        </DataTemplate>
    </atom:GroupBox.HeaderTitleTemplate>
    <TextBlock Text="代理服务器" />
</atom:GroupBox>
```

[Avalonia GroupBox](https://docs.avaloniaui.net/api/avalonia/controls/groupbox) 继承 [HeaderedContentControl](https://docs.avaloniaui.net/api/avalonia/controls/primitives/headeredcontentcontrol)，通过 HeaderTemplate 提供局部替换。本地 /Users/chinboy/Projects/ReferenceProjects/Avalonia 的 12.2.1 标签 f82550b9cd 中，src/Avalonia.Themes.Fluent/Controls/GroupBox.xaml 使用独立的标题呈现器和 BorderGapMaskConverter。C 只借鉴局部内容模板，保持 AtomUI 的独立图标、字符串标题和缺口几何，不另加 Header 数据源。优点是应用不用重建整框即可增加结构化标题内容。代价是多一个模板属性，模板数据只能直接取得标题字符串，外部业务状态需显式绑定。

**行为验证。** .NET 10 外部编译 AXAML、Avalonia 12.2.1 Headless 与 Skia。400 × 112、边框 2、Padding 为 8、GroupBoxContentStyle.Padding 为 16,12 时，旧版正文左起点为 26，新版为 18。移除覆盖后恢复为 10。旧版固定宽度标题由左移到右时，缺口内检出 57 个红色边框像素。当前版左、中、右三种位置均为 0。无标题无图标时顶部恢复完整 400 像素边框，省略具名部件的自定义模板未观察到宿主绘制的红框。

- A 在当前正式控件的外部模板中通过，旧版也实测 Decorator 作为标题块可用。B 在临时消费程序中用当前 GroupBox 源码和同一绘制辅助逻辑，仅放宽模板部件及查找、字段的类型，实测 Decorator、Grid、StackPanel 均能提供缺口。Grid 标题宽度从 84 变为 151，缺口跟随。两案在动态修改内边距和非均匀边框、重套模板后都未观察到穿线。
- C 在临时派生类和外部模板上使用真实 GroupBox 绘制与现有专用 Style，验证标题字符串、VPN 标记、图标、位置、RTL、模板移除和恢复、空白标题与仅图标。宽度 164、65 个 M 的标题加图标和标记时，标题文字分得 42 DIP，标记文字 25 DIP，缺口内边框像素为 0。B 与 C 的新增能力分别验证，未集成到产品。实施还需核对默认主题和生成语义契约、图标和模板资源释放、无障碍、缩放、动态重套及三个设计语言。临时工程已清理。

**已确认 C，已实施、已验证，已提交。** 包含 B，`PART_HeaderContent` 的声明、查找和持有引用统一放宽为 `Control`。内置 `GroupBoxHeaderStyle` 仍以 Border 为目标。保留 `string? HeaderTitle` 及独立的 `HeaderIcon`、`HeaderTitlePosition`，新增 `IDataTemplate? HeaderTitleTemplate` 和注册字段，默认 null，模板直接接收标题字符串，不增加第二个 Header 数据源。空白标题不呈现自定义内容，图标独立保留。默认标题样式、无障碍名称、缺口绘制、正文间距和模板替换按共同约定执行。

### 218 Alert 默认关闭图标和空正文的显示语义

**场景。** 为订单页多条 Alert 统一提供方形关闭图标，一条提示通过 CloseIcon 绑定临时更换图标，绑定恢复 null 时希望重新使用页面默认值。Message 和 Description 可分别缺省，动态切换时不能遗留空行、跑马灯或行间距。标题和说明的专用样式目标另见 219。

**版本差异。** v6.3.5 在套用模板或切换 IsClosable 时通过 SetupCloseButton 给空的 CloseIcon 写入模板优先级的 CloseOutlined，隐藏按钮时也可能创建。当前 [Alert](../../../src/AtomUI.Desktop.Controls/Alert/Alert.cs) 的 CloseIcon 仍为 PathIcon?，保持调用方的输入，新增 AlertPseudoClass.HasCloseIcon（:has-close-icon），[默认主题](../../../src/AtomUI.Desktop.Controls/Alert/Themes/AlertTheme.axaml) 仅在可关闭且没有输入图标时提供默认叉号。Message 和对应注册字段的字符串可空标注改为 string?，默认本来就是 null，保留 AXAML 内容属性。新增 PART_CloseBtn 的 IconButton 部件声明。只有当前模板中已挂载、可见、可用的关闭按钮且 IsClosable 为 true 才可发出 CloseRequest，由调用方决定是否关闭。ExtraAction 不代替关闭按钮。

**三案共同建议。** 保留新版 CloseIcon 输入与显示结果分离的设计，默认图标不写回属性或绑定源。IsClosable 是关闭按钮的唯一开关，默认 false。:has-close-icon 只反映 CloseIcon 具有非空有效输入。保留 CloseRequest 的单次请求语义和本地化名称。Message、Description 均把 null、空串和纯空白作为无显示内容，保留原始属性值，不改写绑定。只显示 Description 时仍保留说明字号、带说明的内边距与说明角色，去掉空标题和上方间距。两行都有文字才使用行间距。只有 Message 时用单行内容的布局规则，仍可换行或启用跑马灯。两者都空时不保留文字高度，图标、操作、关闭按钮、边框与容器内距仍按配置生效，不自动隐藏整个 Alert。使用 ControlTheme 按状态处理，保留现有语义节点，避免在代码中直接改部件。

[Ant Design Alert](https://ant.design/components/alert/) 分开提供标题、说明和关闭配置。本地 /Users/chinboy/Projects/ReferenceProjects/ant-design 的 dfe2d557a8，components/alert/Alert.tsx 对标题和说明分别判断呈现，关闭图标支持单实例、配置上下文及内置回退。AtomUI 保留显式 IsClosable，空白字符串规则为本项建议。

三案均允许如下实例绑定，icons 前缀对应 https://atomui.net/icons/antdesign。

```xml
<atom:Alert Classes="orders" Message="订单已保存"
            IsClosable="True" CloseIcon="{Binding Symbol}" />
```

**A · 沿用 CloseIcon 的普通样式。** 使用 Avalonia Template 按实例创建图标。

```xml
<Style Selector="atom|Alert.orders">
    <Setter Property="CloseIcon">
        <Template><icons:CloseSquareFilled /></Template>
    </Setter>
</Style>
```

优点是只有一个属性，固定样式最直接。受 [Avalonia 属性优先级](https://docs.avaloniaui.net/docs/properties/value-precedence) 影响，本地绑定发出 null 仍压住同一属性的样式，显示内置线叉。移除本地来源后才显示样式方叉。未绑定且关闭按钮隐藏的实例也会取得样式图标。适合不需要绑定与页面默认值叠加的场景。

**B · 利用已有 AlertCloseStyle 对关闭按钮提供有条件的默认图标。** 使用现有伪类和[专用样式](../../../src/AtomUI.Desktop.Controls/Alert/Alert.SemanticParts.cs)，不新增图标属性或资源键。

```xml
<Style Selector="atom|Alert.orders[IsClosable=True]:not(:has-close-icon)">
    <atom:AlertCloseStyle x:SetterTargetType="atom:IconButton">
        <Setter Property="Icon">
            <Template><icons:CloseSquareFilled /></Template>
        </Setter>
    </atom:AlertCloseStyle>
</Style>
```

优点是现有版本即能实现绑定回空后恢复页面图标，可为不同选择器提供默认值。缺点是每个主题作者都要理解两个条件。去掉条件后，实测 CloseIcon 仍读到实例图标但按钮继续显示方叉，隐藏按钮也得到了图标。适合已有统一主题维护且希望收窄公开属性的项目。

**C · 与 180 的 B+ 对齐，增加默认图标模板。** 拟增加可绑定和通过 Style 设置的 IIconTemplate? CloseIconTemplate 及注册字段。默认 ControlTheme 通过 DynamicResource 读取 AtomUI.Alert.CloseIconTemplate。应用可以直接在页面资源里配置，也可以在 Alert 样式中设置模板。

```xml
<atom:IconTemplate x:Key="AtomUI.Alert.CloseIconTemplate">
    <icons:CloseSquareFilled />
</atom:IconTemplate>
```

当 IsClosable 为 true 时，优先使用非空 CloseIcon，其次使用有效 CloseIconTemplate.Build()，模板缺失、显式 null 或构建返回 null 时使用内置 CloseOutlined。实例覆盖期间不构建备用图标，返回 null 后按最新有效模板创建。显式把模板设为 null 会压住主题 Setter，清除本地模板值后恢复样式和资源。关闭按钮隐藏时不构建备用图标，同一模板给不同实例提供独立图标。不新增公开计算结果属性。AlertCloseStyle 仍可定制按钮外观，显式强制改写按钮上的 Icon 可能覆盖宿主呈现，此类覆盖不作为日常默认图标配置入口。

优点是普通调用只配置实例，主题只提供默认模板，双方无需共同维护选择器条件。复用 [IIconTemplate](../../../src/AtomUI.Controls/Icon/IconFuncTemplate.cs)、[IconTemplate](../../../src/AtomUI.Controls/Icon/IconTemplate.cs) 和 [DynamicResource](https://docs.avaloniaui.net/docs/app-development/resources)。代价是增加一个公开属性及稳定资源键，框架要管理模板构建、作用域变化和释放。

**行为证据。** 本地 /Users/chinboy/Projects/ReferenceProjects/Avalonia 的 12.2.1 标签 f82550b9cd，src/Avalonia.Base/Styling/Setter.cs 对非模板属性上的 ITemplate 创建实例。外部编译 AXAML、.NET 10、Avalonia 12.2.1 Headless 与 Skia 对照两版，读取实际按钮图标、文本测量值和点击次数。

- 旧版在没有显式图标时 CloseIcon 读回内置叉号，绑定从自定义图标回到 null 后按钮可见但图标为空。当前版初始 CloseIcon 为空，显示内置叉号，绑定回空后恢复叉号。两版均保留裸文本作为 Message。当前版鼠标点击发出一次请求，Alert 保持可见。
- A 和 B 用正式控件与主题验证，实例绑定依次为 null、GithubOutlined、null。A 显示线叉、实例、线叉，B 显示方叉、实例、方叉。B 移除样式返回线叉，恢复和重套后再次显示方叉。C 用临时派生类、动态资源 Setter 和现有专用样式验证同一路径。两个按钮获得独立方叉，实例覆盖时将页面模板改为圆叉只构建 1 次，解除实例覆盖后再构建 1 次。模板 Build 返回 null、显式空模板和移除资源均回退线叉。类样式可覆盖页面值，移除后恢复。重套后点击仍发出一次请求。
- Ant Design 浅色默认参数下，正文为 null、空串、纯空白的当前控件均高 40 DIP。只有说明仍高 94，包含 22 DIP 空标题和 8 DIP 额外间距。临时原型仅说明高 64，两行完整时仍高 94，仅标题和空白说明高 40，两行都空时保留 18 DIP 边框与内距。仅关闭按钮高 30，加高 22 的操作内容后高 40。跑马灯开关不再使空白标题占位。
- 原型未修改产品，临时文件已清理。正式实施需验证真实 ControlTheme 下的模板和样式优先级、图标延迟创建和释放、CloseRequest 的禁用与嵌套来源、键盘焦点与本地化、主题切换及 219 的语义目标。

**已确认 C，已实施、已验证，已提交。** `IsClosable` 为唯一开关，非空 `CloseIcon` 优先于 `IIconTemplate? CloseIconTemplate`，默认主题用 DynamicResource 读取 `AtomUI.Alert.CloseIconTemplate`。模板为空或构建返回 null 时显示内置 CloseOutlined，不回写属性或绑定。保留 `:has-close-icon` 与 `CloseRequest` 的现有职责。`Message` 和 `Description` 的 null、空串和纯空白均不占行，不改原值。仅说明保留说明字号与内边距，两行同时存在才留间距。均为空时保留其他有效内容和容器，不主动隐藏 Alert。

### 219 Alert 标题与说明的语义样式目标

**场景。** 一条 Alert 标题加粗、说明字号 13。需要切换换行与跑马灯，定制滚动速度，并评估能否像旧版一样为说明加带格式的前缀。专用样式应能应用、移除和重套，不能影响相邻实例。保留 218 的空行和关闭约定，不改变 Message、Description 的字符串类型或在本项决定 240 的速度单位。

**变动。** v6.3.5 的 AlertTitleStyle 以 Control 为契约，匹配一个 Label 和一个 MarqueeLabel，切换模式时换可见节点。AlertDescriptionStyle 的目标是 Label，可以设置 ContentTemplate。当前[语义声明](../../../src/AtomUI.Desktop.Controls/Alert/Alert.SemanticParts.cs)改为单个 MarqueeLabel 和单个 Avalonia.Controls.TextBlock。[主题](../../../src/AtomUI.Desktop.Controls/Alert/Themes/AlertTheme.axaml) 在同一标题上切换 Wrap 与 NoWrap。[MarqueeLabel](../../../src/AtomUI.Controls/MarqueeLabel/AbstractMarqueeLabel.cs) 继承 Avalonia TextBlock，满足单行、溢出和播放条件才滚动。两种专用样式的名称和 selector 路径保持不变。

**共同约定。** 宿主的 IsMessageMarqueeEnabled 控制标题的换行和单行滚动模式。沿用两个单一、常驻的语义目标，空文本通过第 218 项的可见性规则处理。x:SetterTargetType 是编译器解析 Setter 的类型上下文，ContractType 还规定生成器应验证的最低类型及工具展示的能力。两者都不会替换模板内的实际节点，见[语义部件规范](../../architecture/systems/theming/semantic-parts.md)。以下样式均放在同一条 Alert 的外层 Style 中，示例 MoveSpeed 数字仅用于测试 Setter 命中，不约定最终单位。

**A · 保持当前 MarqueeLabel 和 TextBlock。** 标题直接保证跑马灯能力，说明直接提供文本排版属性。以 [Avalonia TextBlock](https://docs.avaloniaui.net/api/avalonia/controls/textblock) 显示纯文本，说明区域无需额外呈现器。代价是不同角色的类型有差异，旧版可以写在说明部件上的 ContentTemplate 在当前版编译失败。仅需要字重时，标题使用 TextBlock 作为 Setter 上下文也可以工作，仍以 MarqueeLabel 作为底层承诺。

```xml
<Style Selector="atom|Alert.demo">
    <atom:AlertTitleStyle x:SetterTargetType="atom:MarqueeLabel">
        <Setter Property="FontWeight" Value="SemiBold" />
        <Setter Property="MoveSpeed" Value="228" />
    </atom:AlertTitleStyle>
    <atom:AlertDescriptionStyle x:SetterTargetType="TextBlock">
        <Setter Property="FontSize" Value="13" />
    </atom:AlertDescriptionStyle>
</Style>
```

**B · 两个部件的最低契约统一为 Avalonia TextBlock。** 默认仍用单个 MarqueeLabel。与 [GroupBoxTitleStyle](../../../src/AtomUI.Desktop.Controls/GroupBox/GroupBox.SemanticParts.cs) 的基类契约类似，普通排版不依赖具体子类，替换主题可以使用普通 TextBlock。代价是最低契约不再保证滚动能力，说明仍缺少 ContentTemplate。默认模板中限定声明类型的 atom:MarqueeLabel.MoveSpeed 可以生效，但标题换成纯 TextBlock 后不提供播放能力。若要在标准主题下用专用属性，应直接写具体 Setter 类型。

```xml
<Style Selector="atom|Alert.demo">
    <atom:AlertTitleStyle x:SetterTargetType="TextBlock">
        <Setter Property="FontWeight" Value="SemiBold" />
        <Setter Property="atom:MarqueeLabel.MoveSpeed" Value="228" />
    </atom:AlertTitleStyle>
    <atom:AlertDescriptionStyle x:SetterTargetType="TextBlock">
        <Setter Property="FontSize" Value="13" />
    </atom:AlertDescriptionStyle>
</Style>
```

**C · 标题保证 MarqueeLabel，说明使用 ContentPresenter。** 拟让 AlertDescriptionStyle 直接面向现有的 [Avalonia ContentPresenter](https://docs.avaloniaui.net/api/avalonia/controls/presenters/contentpresenter)，以 Description 作为 Content。默认 ControlTheme 明确提供只显示当前字符串的 DataTemplate，避免命中页面的隐式字符串模板。通过已有专用样式覆盖 ContentTemplate，不新增 Alert 属性或公开类型。标题仍可直接调整滚动能力，说明可直接设置字号、字重、前景、换行、行高、内距和内容对齐，也可自定义呈现。代价是默认有说明时多一个视觉节点。TextDecorations 等 TextBlock 专有属性需写入自定义内容模板。需要 [Label 的 Target 等标签行为](https://docs.avaloniaui.net/api/avalonia/controls/label) 时也需在模板内显式放置 Label，不能把 Presenter 当成 Label。

```xml
<Style Selector="atom|Alert.demo">
    <atom:AlertTitleStyle x:SetterTargetType="atom:MarqueeLabel">
        <Setter Property="FontWeight" Value="SemiBold" />
        <Setter Property="MoveSpeed" Value="228" />
    </atom:AlertTitleStyle>
    <atom:AlertDescriptionStyle x:SetterTargetType="ContentPresenter">
        <Setter Property="FontSize" Value="13" />
        <Setter Property="ContentTemplate">
            <DataTemplate x:DataType="x:String">
                <StackPanel Orientation="Horizontal">
                    <TextBlock Text="详情 · " />
                    <TextBlock Text="{Binding}" TextDecorations="Underline" />
                </StackPanel>
            </DataTemplate>
        </Setter>
    </atom:AlertDescriptionStyle>
</Style>
```

**依据和验证。** 对照本地 /Users/chinboy/Projects/ReferenceProjects/Avalonia 的 12.2.1 标签 f82550b9cd，核对 TextBlock、Label、ContentPresenter.CreateChild 和 AvaloniaXamlIlSetterTargetTypeMetadataTransformer。ContentPresenter 通过 AddOwner 共享多种排版属性，缺省时会查找数据模板。本地 /Users/chinboy/Projects/ReferenceProjects/ant-design 的 dfe2d557a8 中 components/alert/Alert.tsx 将 title 和 description 分区呈现，允许独立定制。这里保留 AtomUI 的字符串数据和现有样式入口。

- 外部编译 AXAML、.NET 10、Avalonia 12.2.1 Headless 和 Skia。v6.3.5 可通过 AlertDescriptionStyle 对 Label 的 ContentTemplate 加前缀并随 Description 变更。当前 TextBlock 直接设置该属性报 AVLN2000。A 和 B 的默认主题中，切换前后同一标题实例的半粗体、前景及 Padding 保留。换行模式采样 4 帧只有 1 种结果，单行溢出时 10 帧有 10 种，恢复后再次静止。
- B 省略属性所属类型直接写 MoveSpeed 编译报 AVLN2000。限定属性名时默认主题中速度有效值 150 → 228，移除样式回到 150。额外试验使用嵌套 :is(atom|MarqueeLabel) 时，移除外层类后速度仍留在 228，不能将其作为已验证的替代写法。临时自定义模板将标题换成普通 TextBlock 后通用样式仍生效，NoWrap 生效但 10 帧只有 1 种结果。B 的元数据放宽未在产品生成器上落地。
- C 使用当前主题的临时 AXAML 变体及原有专用样式验证。初版无显式说明模板时，通用字符串 DataTemplate 将说明替换为 GENERAL。增加主题默认文本模板后，说明内容正确，短、长文案与 A 均为一行、三行，整体高度分别为 142、186 DIP，当前场景视觉后代由 12 增至 13。自定义前缀、下划线、数据替换、移除样式恢复普通文字、重套模板和相邻实例隔离均有效。与 218 空行原型组合，只有说明时上边距为 0，两行同时出现后恢复 8 DIP。原型未修改产品，临时文件已清理。
- 实施时核对语义 descriptor、模板标记、默认和外部模板的类型验证、样式恢复、说明空白和动态变更、主题切换、资源释放、Gallery 以及文档。不要将 B 的普通 TextBlock 替换实验当成标准主题满足跑马灯行为的证据。

**已确认 C，已实施、已验证，已提交。** 标题保留单个 `MarqueeLabel`，换行和跑马灯切换时复用。说明的单个语义目标改为 `ContentPresenter`，`Content` 直接接收 `Description` 字符串。默认 ControlTheme 显式提供文本 DataTemplate，避免页面通用字符串模板意外接管。通过 `AlertDescriptionStyle` 的 `ContentTemplate` 支持自定义呈现，不新增宿主属性或公开类型。保持 218 的空白与行间距规则。

### 220 Breadcrumb 直接条目与全局 ItemTemplate 的优先级

**场景。** 同一条路径有直接声明的首页、普通文字、带可空模板绑定的项目名、已创建的控件和纯图标项。列表使用统一模板，首页使用独立模板。需要决定哪些直接条目参加统一呈现，以及单项模板绑定返回 null 后应该显示什么。文中的全局模板指当前 Breadcrumb 的 ItemTemplate，应用级 DataTemplates 仍遵循 Avalonia 的查找规则。

**版本差异。** v6.3.5 将父级 ItemTemplate 直接绑定给容器的 ContentTemplate，覆盖单项设置或原绑定。[当前 Breadcrumb](../../../src/AtomUI.Desktop.Controls/Breadcrumb/Breadcrumb.cs) 对数据生成容器时调用 Avalonia 的标准准备流程，[BreadcrumbItem.PrepareForOwner](../../../src/AtomUI.Desktop.Controls/Breadcrumb/BreadcrumbItem.cs) 对直接条目用 Style 优先级提供父级模板并在离开父级时释放。公开属性签名未变，主要变化是优先级和模板接收的数据。直接条目按对象类型识别，即使放在 ItemsSource 中，BreadcrumbItem 也仍是自己的容器。

**共同建议。** 保留当前数据路径。ItemTemplate 或 DisplayMemberBinding 接收原始数据项，二者仍互斥。两个都未设置时，[IBreadcrumbItemData.Content](../../../src/AtomUI.Desktop.Controls/Breadcrumb/IBreadcrumbItemData.cs) 提供显示值，其余图标、导航和分隔符按原约定独立处理。直接条目的非空 ContentTemplate 优先，接收该条目的 Content。不要把父级模板作为本地值回写到条目。只有直接条目的普通非空数据才参与以下 B、C 的父级模板回退，且要求 IDataTemplate.Match(content) 成立。现成 Control 与 null 内容（包括纯图标项）默认不套用父级模板，条目作者仍可有意指定自己的模板。内容、有效模板及父级发生变化时重新判断。直接条目无明确模板时保留原生默认呈现和资源模板查找。三个方案都不新增公开 API。

示例里的 PathTemplate 和 HomeTemplate 是两个可以渲染字符串的 DataTemplate 资源。ProjectTemplate 为可空的 IDataTemplate 绑定。下面固定相同的内容，展示三种方案下如何让“项目”使用路径模板。

**A · ItemTemplate 只用于生成的容器。** 直接条目独立配置，需要共享时显式引用模板。

```xml
<atom:Breadcrumb ItemTemplate="{StaticResource PathTemplate}">
    <atom:BreadcrumbItem Content="首页" ContentTemplate="{StaticResource HomeTemplate}" />
    <atom:BreadcrumbItem Content="项目" ContentTemplate="{StaticResource PathTemplate}" />
    <atom:BreadcrumbItem Content="配置" ContentTemplate="{Binding ProjectTemplate}" />
</atom:Breadcrumb>
```

[Avalonia ItemsControl](https://docs.avaloniaui.net/api/avalonia/controls/itemscontrol) 的 PrepareContainerForItemOverride 对 container == item 直接返回。[Ant Design Breadcrumb](https://ant.design/components/breadcrumb/) 的数据渲染也与直接子项有各自的路径。优点是直接声明的视觉和数据模板完全独立。代价是全部手写时设置 ItemTemplate 没有效果，需要逐项引用同一模板或另设条目样式。重复引用固定资源也不会自动跟随父级更换 ItemTemplate。

**B · 仅未设置模板的直接条目跟随父级。** 沿用 [Avalonia 属性优先级](https://docs.avaloniaui.net/docs/properties/value-precedence)，保留当前对显式 null 和未赋值的区分。补上直接控件、空内容和模板匹配保护。

```xml
<atom:Breadcrumb ItemTemplate="{StaticResource PathTemplate}">
    <atom:BreadcrumbItem Content="首页" ContentTemplate="{StaticResource HomeTemplate}" />
    <atom:BreadcrumbItem Content="项目" />
    <atom:BreadcrumbItem Content="配置" ContentTemplate="{Binding ProjectTemplate}" />
</atom:Breadcrumb>
```

```csharp
item.ContentTemplate = null;
item.ClearValue(BreadcrumbItem.ContentTemplateProperty);
```

上面第一行停用这项的父级模板，第二行清除本地值后恢复较低优先级的来源。可在 AXAML 写 ContentTemplate="{x:Null}" 独立退出。优点是与直接条目显式清除分隔符的约定一致。缺点是绑定返回 null 同样会阻止父级模板，常见的可选覆盖无法自动回退。

**C · 可选的单项模板为空就跟随父级。** AXAML 与 B 相同，差异在空值。先由 Avalonia 解析条目自身的属性、绑定和样式，再在呈现阶段从有效的非空单项模板、适用的当前父级模板、原生默认呈现中选择。保留输入与原绑定，不把结果写回 ContentTemplate。两种 [BreadcrumbItem 模板](../../../src/AtomUI.Desktop.Controls/Breadcrumb/Themes/BreadcrumbItemTheme.axaml) 都要使用相同的选择规则。

```xml
<atom:Breadcrumb ItemTemplate="{StaticResource PathTemplate}">
    <atom:BreadcrumbItem Content="首页" ContentTemplate="{StaticResource HomeTemplate}" />
    <atom:BreadcrumbItem Content="项目" />
    <atom:BreadcrumbItem Content="配置" ContentTemplate="{Binding ProjectTemplate}" />
</atom:Breadcrumb>
```

```csharp
viewModel.ProjectTemplate = specialTemplate;
viewModel.ProjectTemplate = null;
```

第二行恢复当前路径的模板。与 [NavEntryBinding](../../../src/AtomUI.Desktop.Controls/Nav/NavEntryBinding.cs) 和 Avalonia TabControl 按实际值选择容器与宿主模板的思路一致。优点是可选覆盖只需一条绑定，移动条目后继续跟随新父级。代价是显式 null 不能用来单独禁用父级模板。需要原样展示时可直接向 `BreadcrumbItem` 传入控件，如下所示，或指定一个普通文字模板。和 B 一样，非空单项模板决定是否使用它，匹配失败按 ContentPresenter 原生行为处理，不再重试父级。

```xml
<atom:BreadcrumbItem>
    <TextBlock Text="配置" />
</atom:BreadcrumbItem>
```

**核对与验证。** 本地 /Users/chinboy/Projects/ReferenceProjects/Avalonia 的 12.2.1 标签 f82550b9cd，核对 ItemsControl、PanelContainerGenerator、DataTemplateExtensions、ContentPresenter.CreateChild、TabControl.SelectContentTemplate。另核对 /Users/chinboy/Projects/ReferenceProjects/ant-design 的 dfe2d557a8，components/breadcrumb/Breadcrumb.tsx 的 items 与 children 路径。

- 使用 .NET 10、外部编译 AXAML、Avalonia Headless 与 Skia 检查两版实际展示。旧版首页和绑定条目均被父级模板覆盖，改变绑定源未显示单项模板，移除条目后仍能读到原路径的模板。当前版保留本地模板和可空绑定，移除后清除父级默认值。当前版直接项的显式 null 与绑定 null 均显示内容本身，ClearValue 后恢复父级模板。使用 DisplayMemberBinding 读取 NavigateContext 时，旧版两个生成容器的 Content 已变成字符串，显示为空。当前版保留原对象，正确显示 ROOT、LEAF。
- 当前版未限制类型的父级模板会取代直接传入的 TextBlock，还会为纯图标条目补出模板内容。改用只匹配 BreadcrumbItemData 的父级模板时，直接传入的 TextBlock 反而被呈现为 Avalonia.Controls.TextBlock 字符串。根因是 ContentPresenter 在收到非空模板时进入模板查找路径，即使最终不匹配也可能调用默认文本呈现。需要在进入该路径之前保护现成控件。
- 三案以临时派生条目在真实 Breadcrumb 下验证，直接条目的候选父级值用测试输入隔离，生成项另走正式 ItemTemplate。A 保持独立。B 和 C 均验证显式模板、动态父级替换与清空、类型匹配、控件与数据切换、纯图标、移动条目和绑定更新。C 第一版用属性强制转换回退，移除条目样式并更换内容后曾重新出现旧模板。改为独立选择呈现器模板后重放同一操作，控件、空内容和字符串依次正确显示原控件、空内容、父级模板。绑定移到第二条路径并返回 null 时，B 显示原文，C 显示新路径模板，之后都能再次应用单项模板。三案点击首页均只发一次 NavigateRequest，不打开外部地址。
- 原型未修改产品代码，临时工程已清理。正式实施需在真实父级属性通知、图标和无图标两套模板、移除重挂、样式恢复、混合集合、分隔符和导航上下文上复核，验证旧对象释放。原型不构成完整回收验证。

**已确认 C，已实施、已验证，已提交。** 在呈现阶段按有效的非空 `ContentTemplate`、适用于当前内容的父级 `ItemTemplate`、原生默认呈现依次选择。显式 null 与绑定返回 null 均恢复适用的父级模板，直接条目的现成控件、空内容和纯图标不自动套用。保持输入和绑定，不把结果回写至条目。保留数据项模板及 `DisplayMemberBinding` 接收原对象的行为，未设置两者时沿用 `IBreadcrumbItemData.Content`。

### 221 ComboBox 展示值、表单值和键盘提交事件的职责

**场景。** 两个区域显示同一名称 North，ID 分别为 A、B。用户从 A 移动到 B，可能取消、按 Enter 确认、点击选项或重复确认同一项。表单需要可靠读取、回填和重置，还要能区分程序改值与用户确认。选项模板和弹层定制留给 222。保留 063 的弹层模式及 212 的附件决定。

**两版差异。** [ComboBox](../../../src/AtomUI.Desktop.Controls/ComboBox/ComboBox.cs) 继承 [Avalonia ComboBox](https://docs.avaloniaui.net/controls/input/selectors/combobox) 的 SelectionBoxItem、Text、SelectedItem、SelectedValueBinding、SelectedValue 和 SelectionChanged。SelectionBoxItem 是折叠时呈现的对象，可能是内容字符串、数据对象或可视替身，不适合用作表单值。Text 是编辑文字。v6.3.5 表单读写 SelectedItem，却依靠 SelectionBoxItemProperty 变化调用 NotifyFormValueChanged。当前版改在 SelectedItem 改变后传入真实选中项，回填与清空使用 SetCurrentValue 保留绑定。两版的 [IFormItemAware](../../../src/AtomUI.Controls/Form/IFormItemAware.cs) 目前都交付 SelectedItem。SelectedValueBinding 单独决定原生 SelectedValue 的投影。

旧版 Enter 在有容器时调用 UpdateSelectionFromEvent(container, new RoutedEventArgs())，失败后按索引提交。当前[候选逻辑](../../../src/AtomUI.Desktop.Controls/ComboBox/ComboBox.Candidates.cs)直接更新 SelectedIndex，指针继续使用 [ComboBoxItem](../../../src/AtomUI.Desktop.Controls/ComboBox/ComboBoxItem.cs) 的真实输入事件。外部派生类实测旧版收到一次普通 RoutedEventArgs，基类返回 false，当前版 Enter 不再经过该重写点。它从未保证是成功提交通知。保留真实输入处理，不恢复合成事件。旧派生类若在此替换键盘决策，仍可在 OnKeyDown 进入基类前处理，提交后的观察不具有取消能力。

**共同边界。** 展示模板切换不影响选中对象或字段。弹层打开时上下键仅移动候选，Escape 取消，无有效候选不提交。保留原生 SelectionChanged 报告真正的选择变化。编辑文字本身不直接作为字段，编辑导致 Avalonia 确认或清空实际选择时按新选择更新表单。表单读写、重置和通知使用同一值契约，不依赖弹层关闭，不写断绑定。

**A · 保持当前对象表单，沿用原生 SelectionChanged。** 适合关注所有选择变化的业务。示例使用直接声明的 ComboBoxItem，若用 ItemsSource 则 SelectedItem 为原始数据对象。

```xml
<atom:ComboBox SelectionChanged="HandleSelectionChanged">
    <atom:ComboBoxItem Tag="A" Content="North" />
    <atom:ComboBoxItem Tag="B" Content="North" />
</atom:ComboBox>
```

```csharp
field.SetItemValue(box.Items[1]);
var region = field.GetItemValue();
```

优点是 API 最少，与当前 [Select 的单选表单](../../../src/AtomUI.Desktop.Controls/Select/Select.cs) 都返回所选对象。缺点是程序回填和用户选择都可能触发 SelectionChanged，重复确认同一项不会触发。无法仅靠此事件识别用户确认，使用对象回填需要拿到对应条目。

**B · 保持 SelectedItem 表单，增加明确的用户确认事件。** 拟增加 public event EventHandler? SelectionCommitted。配置 SelectedValueBinding 仍可让业务监听者读取 ID，表单继续传递对象。

```xml
<atom:ComboBox SelectedValueBinding="{CompiledBinding Tag, DataType={x:Type atom:ComboBoxItem}}"
               SelectionCommitted="HandleSelectionCommitted">
    <atom:ComboBoxItem Tag="A" Content="North" />
    <atom:ComboBoxItem Tag="B" Content="North" />
</atom:ComboBox>
```

```csharp
field.SetItemValue(box.Items[1]);
var selected = field.GetItemValue(); // 第二个 ComboBoxItem
```

确认在有效候选通过 Enter、点击或等价轻触被接受，且该次选择处理完成后发出。再次确认同一项仍发一次，不伪造 SelectionChanged 或表单变化。程序赋值、回填、重置、清除、候选移动、Escape、无候选 Enter、仅键入文本及仅切换展示模板均不发。确认时能直接读取最终 SelectedItem、SelectedValue 和字段值。处理器同步改变选中项、移除候选或更换数据源后，不发布已失效的确认。即使弹层被钉住也能确认。正式实现由控件内键盘与指针的成功路径统一触发，不能通过观察 IsDropDownOpen 或 SelectionChanged 反推。

[WinForms SelectionChangeCommitted](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.combobox.selectionchangecommitted?view=windowsdesktop-10.0) 区分用户操作与程序赋值，AtomUI 已有 [CandidateList.Commit](../../../src/AtomUI.Desktop.Controls/Primitives/CandidateList/CandidateList.cs)。本方案明确支持重复确认。优点是对象契约稳定，业务可独立处理确认。代价是增加一个事件，表单若只保存 ID，仍需自己完成对象与 ID 的转换。

**C · 保留 B 的确认事件，表单跟随原生值映射。** 无 SelectedValueBinding 时沿用 SelectedItem。指定后，对已选中项使用 SelectedValue，按该值回填。无需新的模式枚举或表单专属映射属性。业务仍可读出完整 SelectedItem。

```xml
<atom:ComboBox ItemsSource="{Binding Regions}"
               DisplayMemberBinding="{CompiledBinding Name, DataType={x:Type local:Region}}"
               SelectedValueBinding="{CompiledBinding Id, DataType={x:Type local:Region}}"
               SelectedValue="{Binding Code, Mode=TwoWay}"
               SelectionCommitted="HandleSelectionCommitted" />
```

```csharp
field.SetItemValue("B");
var id = field.GetItemValue(); // "B"
var region = box.SelectedItem; // 完整区域对象
```

[Avalonia 的选择值映射](https://docs.avaloniaui.net/api/avalonia/controls/combobox) 提供键与对象之间的转换。C 将其复用到 AtomUI Form。映射模式下只在字段值变化时发一次 ValueChanged，不能在 SelectedItem 通知里直接读取尚未更新的旧 ID。回填重复键按原生顺序命中第一项。两个不同项映射出同一个键时，切换选项有 SelectionChanged，用户确认有 SelectionCommitted，字段不重复通知。选中空键时字段值为 null。无匹配时实际未选中，表单返回 null，原生 SelectedValue 仍可能保存未匹配请求，不能把它当作有效选择。显式清空和重置须清除选择以及残留映射值，即使映射值本来就是 null。更换映射需重新同步字段，避免修改业务绑定源类型。

优点是普通对象默认按对象处理，指定键的业务表单能直接提交和回填 ID。代价是配置或移除映射会改变表单值的类型，非唯一键不能精确还原原选项。若必须同时绑定 ID 且让 Form 保留完整对象，B 更适用。

**验证。** 对照本地 /Users/chinboy/Projects/ReferenceProjects/Avalonia 的 12.2.1 标签 f82550b9cd，核对 ComboBox.UpdateSelectionBoxItem、SelectingItemsControl 的选择通知、UpdateSelectionFromEvent、FindItemWithValue 和 UpdateSelectedValueFromItem。外部编译 AXAML、.NET 10、Headless 与 Skia，在真实 Form、FormItem 和 ComboBox 上检查属性读值、字段快照、双向绑定、回调次数、按键和指针。用临时派生类记录原生调用并验证拟议 B、C，不改产品。

- 两个 Content 均为 North 的直接条目，A → B 按 Enter。v6.3.5 发出一次 SelectionChanged，表单通知为 0，GetFormValue 已是 B 条目但 Form.Values 仍为 A 条目。当前版选择和表单各变更一次，快照为 B 条目。当前版此时在 ValueChanged 内读取 SelectedValue 仍为 A，稍后才同步为 B。只更换选中控件内容的展示模板使 SelectionBoxItem 从 Rectangle 变为 TextBlock，旧版多发一次表单通知，当前版为 0。
- B、C 原型中，方向键预览和 Escape 均无提交。按 Enter 或点击新项各确认一次。再次确认同一项时选择变化、表单变化、确认分别为 0、0、1。无候选 Enter、程序赋值和重置没有确认。禁用项跳过，钉住时成功确认且保持展开，SelectionChanged 处理器同步改选另一项时没有发出旧候选的确认。
- C 的直接项和数据对象均验证了 ID 回填、重复 ID、未知值、动态映射和重置。空键行只清 SelectedValue 的初版会保留选中行，改为同步清除实际选择后 SelectedIndex 为 -1，后续 ViewModel 仍能回填。程序回填和重置不会引发确认，重置后表单项未标为用户操作。原型通过已实现容器的候选状态验证事件，正式实现必须直接利用内部候选索引及实际输入，不能依靠扫描容器。未验证触控、IME、未物化候选、异步换源与完整重入组合。临时工程已清理。

**已确认 C，已实施、已验证，已提交。** 含 B 的 `public event EventHandler? SelectionCommitted`，在用户通过 Enter 或指针等明确确认有效候选并完成选择处理后触发，重复确认同项也只发一次。回填、程序改值、预览和取消不发。保留原生 `SelectionChanged`。Form 默认读写 `SelectedItem`，有 `SelectedValueBinding` 时读写有效选择的 `SelectedValue`，未选中交付 null。按实际字段变化通知并同步读取，不从展示对象取值，不用旧键发通知。空值重置同时清理实际选择与残留映射值。

### 222 ComboBox 弹层及选项行的模板定制入口

**场景。** 城市选择器收起时显示 Oslo，展开时显示 OSL 和 Oslo，编辑模式文本仍为城市名。希望只调整该组合框的弹层边框、行内边距和内容，移除定制后恢复有效默认值。邻近实例和空状态内嵌套的组合框必须独立。保留 063 的宿主选择、212 的输入附件和 221 的字段与用户提交约定。

**两版差异。** [ComboBox 的语义声明](../../../src/AtomUI.Desktop.Controls/ComboBox/ComboBox.SemanticParts.cs) 保留 ComboBoxPopupRootStyle、ComboBoxPopupListStyle、ComboBoxPopupListItemStyle、ComboBoxPopupEmptyStyle 及原目标类型。popup.listItem 的路径由 /template/ .semantic-popup-root >> .semantic-popup-list-item 改为 > .semantic-popup-list-item。选项行的直接逻辑父级是组合框。当前 [ComboBoxItem](../../../src/AtomUI.Desktop.Controls/ComboBox/ComboBoxItem.cs) 对显式行用 Style 优先级提供 ItemTemplate，基类负责生成行的模板。框架还让显式最大下拉高度和字号优先于主题。IsOverlayPopupEnabled 的命名归 063。

**共同修正。** 保留当前行路径与四个专用 Style。其他两个静态节点也有明确的 TemplatedParent，把 popup.list 和 popup.empty 的路径分别收紧至 /template/ .semantic-popup-list 与 /template/ .semantic-popup-empty，避免通过宽泛后代选择器跨到内容中的嵌套组合框。popup.root 沿用原路径。维持独立空态、行选择、虚拟化、键盘焦点和跨视觉根行为。完整替换行的 ControlTheme 用继承的 [ItemContainerTheme](https://docs.avaloniaui.net/api/avalonia/controls/itemscontrol)，不要为同一职责再引入行主题属性。弹层外观用生成的专用 Style，不增加 PopupTemplate 或要求应用操作内部 PopupFrame。

[行主题](../../../src/AtomUI.Desktop.Controls/ComboBox/Themes/ComboBoxItemTheme.axaml) 先用 StringToTextBlockConverter 把字符串变成了 TextBlock，导致声明为字符串的模板无法匹配。在呈现之前按原始数据匹配并传递给模板。生成项使用原数据对象，直接声明的 ComboBoxItem 使用 Content，保留其非空单项模板。直接传入的控件不被父级数据模板替换，不匹配的模板不能把现成控件转成类型名。没有适用模板的字符串保持当前默认文本排版。仅移除字符串转换器不能解决直接 Control 的错误回退。选择框展示与数据、表单分离。所有方案保留已有 ItemTemplate 与 DisplayMemberBinding 互斥规则。

**A · 使用原生共享模板和选中项模板。** 通过 ItemTemplate 定义默认内容，用 [SelectionBoxItemTemplate](https://docs.avaloniaui.net/api/avalonia/controls/combobox) 独立指定收起后的内容。需要可编辑文本时通过 TextSearch.TextBinding 指定文字。以下示例中的 CityRow 是绑定 Code、Name 的数据模板，CityName 只绑定 Name。

```xml
<atom:ComboBox ItemsSource="{Binding Cities}"
               ItemTemplate="{StaticResource CityRow}"
               SelectionBoxItemTemplate="{StaticResource CityName}"
               TextSearch.TextBinding="{CompiledBinding Name, DataType={x:Type local:City}}" />
```

优点是熟悉 Avalonia 的开发者可以沿用原生入口。清空 SelectionBoxItemTemplate 后回到 ItemTemplate，适合两处共用或显式提供两份模板。缺点是已有 DisplayMemberBinding 的页面不能直接再加 ItemTemplate，需拆成选中模板和文本配置。A 不引入新的模板选择层，行专用样式主要用于外观。[Flutter selectedItemBuilder](https://api.flutter.dev/flutter/material/DropdownButton/selectedItemBuilder.html) 也允许为选中结果另设呈现。

**B · 在 A 基础上把专用行样式的 ContentTemplate 作为仅覆盖下拉行的稳定入口。** 直接复用现有 ComboBoxPopupListItemStyle，不新增公开成员。样式仅表达选项行的差异，框架负责在样式移除、内容变化、重新准备时恢复有效默认模板。

```xml
<Style Selector="atom|ComboBox.cities">
    <atom:ComboBoxPopupRootStyle x:SetterTargetType="Border">
        <Setter Property="BorderThickness" Value="3" />
    </atom:ComboBoxPopupRootStyle>
    <atom:ComboBoxPopupListItemStyle x:SetterTargetType="atom:ComboBoxItem">
        <Setter Property="Padding" Value="17,2" />
        <Setter Property="ContentTemplate" Value="{StaticResource CityRow}" />
    </atom:ComboBoxPopupListItemStyle>
</Style>
```

```xml
<atom:ComboBox Classes="cities" ItemsSource="{Binding Cities}"
               DisplayMemberBinding="{CompiledBinding Name, DataType={x:Type local:City}}" />
```

非空条目局部模板优先，其次为适用的行样式模板，再回到共享 ItemTemplate 或 DisplayMemberBinding 的原生文本模板、默认内容。回退值不改写用户输入。移除行样式后不能遗留已失效模板，不能误用 SelectionBoxItemTemplate 作为选项行的默认值。优点是原来的 Name 绑定可直接保留，多处共用样式时可同时配置行外观和内容。代价是仅配置单个实例的行内容也要了解专用样式，模板随 ViewModel 切换时比普通属性绕一层。控制模板、行模板和样式各自承担独立职责。

**C · 在 B 上提供仅作用于下拉行的 DropDownItemTemplate。** 拟新增可绑定、可用于样式、默认 null 的 IDataTemplate? DropDownItemTemplate，支持根据 ItemsSource 推导数据类型。命名指明只作用于下拉区域，避免把 OptionTemplate 误作已有 ItemTemplate 的同义入口。可与 DisplayMemberBinding 配合。

```xml
<atom:ComboBox ItemsSource="{Binding Cities}"
               DisplayMemberBinding="{CompiledBinding Name, DataType={x:Type local:City}}"
               DropDownItemTemplate="{StaticResource CityRow}" />
```

非空单项模板和适用的行样式模板优先，再取匹配的 DropDownItemTemplate，最后沿用原有共享模板或显示成员绑定。清空下拉模板后恢复当前默认值，不修改选中区模板、编辑文字或表单值。优点是单实例和动态绑定直接，符合 [Ant Design Select](https://ant.design/components/select/) 分开定制选项与已选标签的使用场景。代价是需同时理解 ItemTemplate、SelectionBoxItemTemplate 和 DropDownItemTemplate，且还有条目本地和样式优先级。多一个公开属性和注册字段，无需新公开类型。

**来源和验证。** 本地 /Users/chinboy/Projects/ReferenceProjects/Avalonia 的 12.2.1（f82550b9cd），核对 ItemsControl.PrepareContainerForItemOverride、GetEffectiveItemTemplate、ComboBox.CoerceSelectionBoxItemTemplate 和 ContentPresenter.CreateChild。另核对 /Users/chinboy/Projects/ReferenceProjects/flutter 的 abaf9c52378 中 material/dropdown.dart 和 /Users/chinboy/Projects/ReferenceProjects/ant-design 的 dfe2d557a8 中 components/select/index.tsx。外部编译 AXAML、.NET 10、Avalonia Headless 与 Skia 实际打开弹层，读取可见文本、部件值和逻辑父级。

- v6.3.5 与当前版均有 1 个行标记，旧版的行专用样式没有命中，内距和圆角仍为 12、4。当前版为 17、9，显式和生成行均生效，滚到第 53 项、重开、移除和重新应用样式后均能正确变化。兄弟组合框保持默认。空态中内嵌组合框的列表透明度与空态内边距被外层污染为 0.93 和 19。用项目生成器生成收紧路径的专用样式，在实际组合框上复验，内层恢复 1 和 16，外层仍为 0.93 和 19。Headless 请求非覆盖宿主后两层仍在同一 TopLevel，未据此认定独立原生窗口已验证。
- 两版字符串选项套用强类型模板后弹层显示 Avalonia.Controls.TextBlock，选中区却能正常显示。用 BasedOn 继承内置主题的临时 ItemContainerTheme 改为原始内容输入，字符串显示 ROW 和 Oslo，直接条目独立模板显示 LOCAL。额外保护直接 Control 后恢复 Inline。A 的城市模板在正式控件中显示 OSL 和 Oslo，收起以及编辑时显示 Oslo，Enter 选择后为 Paris，移除选中模板恢复 PAR 和 Paris。
- B 的初始样式在当前产品能实现，但移除样式后弹层显示 City 对象的 ToString()。临时行呈现器按当前模板和 DisplayMemberBinding 补齐回退，实际在 OSL 和 Oslo、仅 Oslo、再到 OSL 和 Oslo 之间切换，收起区和编辑文本不变。C 用临时派生控件、属性、行主题和多绑定验证，清空后恢复默认、共享模板和单项模板优先级、虚拟滚动、字符串、现成控件及键盘选择均通过。正式实现应复用已知的容器来源及现有绑定生命周期，不在行呈现时扫描集合。原型临时产物已清理，产品未改动。
- 实施时以两类真实弹层宿主复核开关、嵌套隔离、行回收和动态模板来源。关注样式优先级、空态、默认文本布局、绑定与旧对象释放，和 221 的键盘提交、表单值一起验证。同步语义清单、Gallery、文档及 AOT 路径。

**补充比较。** 用户倾向 C。初评推荐 B 时主要考虑减少模板属性。进一步以同一页面 ViewModel 的 RowTemplate 在弹层打开时切换为例，B 的行数据上下文是 City，需从条目找到 ComboBox 再取页面的 DataContext。C 直接在宿主绑定，模板内部仍接收 City。无需让每一行重复查找外部的模板来源。

```xml
<Style Selector="atom|ComboBox.cities">
    <atom:ComboBoxPopupListItemStyle x:SetterTargetType="atom:ComboBoxItem">
        <Setter Property="ContentTemplate"
                Value="{Binding $parent[atom:ComboBox].((local:Model)DataContext).RowTemplate}" />
    </atom:ComboBoxPopupListItemStyle>
</Style>
```

```xml
<atom:ComboBox ItemsSource="{Binding Cities}"
               DisplayMemberBinding="{CompiledBinding Name, DataType={x:Type local:City}}"
               DropDownItemTemplate="{Binding RowTemplate}" />
```

两项临时原型均以编译绑定验证，73 条数据、首次实现 10 行，切换模板时 B 读取页面 RowTemplate 10 次，C 读取 1 次。虚拟滚动至第 53 项后清空模板，B 读取 11 次，C 读取 1 次。次数只反映这两种绑定写法访问该属性的次数，不推断总耗时或所有配置下的性能。清空后恢复城市名，重新打开恢复默认行，编辑文字仍为 Oslo，模板切换未产生 SelectionChanged，按下方向键再按 Enter 选中 Paris。临时文件已清理。

**已确认 C，已实施、已验证，已提交。** 包含 B 与共同修正。新增可绑定、可设样式并从 `ItemsSource` 推导类型的 `IDataTemplate? DropDownItemTemplate`，默认 null，直接从宿主配置。下拉行按非空单项模板、适用的行样式模板、匹配的下拉专用模板、共享 `ItemTemplate` 或 `DisplayMemberBinding`、默认呈现依次选取，保留原生互斥规则。收起区和编辑文字独立。原始字符串直接交给模板，保护现成控件。保留四个弹层专用样式及选项行直接逻辑子级路径，收紧列表与空状态的模板作用域。无需同义 `OptionTemplate` 或额外弹层类型。

### 223 MenuItemData 子集合更新与重新挂载的规则

**场景。** 文件菜单正在展开。追加“导出”，调整同级顺序，再把带有子项的“导出”移到工具菜单。目标索引越界或目标是自己的后代时，原菜单必须保留该分支。还需区分初始化时提供内容和运行时持续跟随外部数据源。

**版本差异。** v6.3.5 的 [MenuItemData](../../../src/AtomUI.Desktop.Controls/Menu/MenuItemData.cs) 直接保存初始化传入的列表，仅当时为内置子项写入 ParentNode。当前的公开 Children 签名仍为 IList<IMenuItemData>，具有 getter 和 init，初始化时改为逐项复制到按需创建的自有可观察集合。后续修改原列表不再传递。ParentNode 的 setter 从 internal 改成 private，外部一直只读。内置集合现在同步增删、替换、清空和移动，拒绝重复挂载和祖先循环。初始化失败撤销已建立的父引用。[MenuContainer](../../../src/AtomUI.Desktop.Controls/Menu/MenuContainer.cs) 在无树模板时可直接使用子集合，有 TreeDataTemplate 时以其声明的子项来源为准。

**共同边界。** 对内置 MenuItemData 及其派生数据项，保持一个节点至多一个数据父级。先校验目标、索引、重复与循环关系，校验失败不能改变集合、父引用或发出部分通知。移除或替换应解除旧关系，清空后可重新挂载。同级移动不改变父级，子树跟随被移动节点。跨集合的移除和加入是两次集合通知，不能宣称为跨观察者的原子事务。观察者异常和重入应另验。[IMenuItemData](../../../src/AtomUI.Desktop.Controls/Menu/MenuItemData.cs) 继承的 [ITreeNode](../../../src/AtomUI.Controls.Shared/ITreeNode.cs) 只承诺可枚举子项和只读父级。第三方实现自行维护其数据关系，[MenuItem](../../../src/AtomUI.Desktop.Controls/Menu/MenuItem.cs) 控件从逻辑父级获取 ParentNode。不要把数据移动 API 强制加到所有实现或控件上。

**A · 维持当前初始化复制与手动移动。** 保留集合表达式和原地修改能力。先修复同级越界移动的底层实现。跨父级移动前，调用方仍需自行检查目标及其祖先，或处理第二步失败。

```csharp
var export = new MenuItemData { Header = "导出" };
var file = new MenuItemData { Header = "文件", Children = [export] };
if (file.Children.Remove(export))
{
    tools.Children.Add(export);
}
```

[Avalonia NativeMenu](https://docs.avaloniaui.net/api/avalonia/controls/nativemenu) 在插入前也会拒绝已有父级的节点。优点是操作来自熟悉的列表接口，能直接用现成数据初始化。缺点是赋值看似保留列表，实际为复制，跨菜单的移除与添加之间存在失败窗口。IList 也不直接提供 Move 或 CollectionChanged。

**B · 固定自有集合，显式移动已有节点。** 拟将 Children 声明为只有 getter 的 ObservableCollection<IMenuItemData>，内部继续用带校验的私有集合，不公开新的集合类型。新增 void MoveTo(MenuItemData newParent, int? index = null) 供已有数据父级的 MenuItemData 使用。省略索引时追加，指定索引表示最终位置。同级重排可直接用 Children.Move。普通 Add、Insert 不会从别处夺取节点。新建节点仍通过 Add 挂入，外部根集合由其所有者管理。移动前检查旧关系与目标合法性，再执行集合变更。

```csharp
var file = new MenuItemData { Header = "文件" };
var export = new MenuItemData { Header = "导出" };
file.Children.Add(export);
export.MoveTo(tools);
```

[C# 只读集合初始化](https://learn.microsoft.com/en-us/dotnet/csharp/programming-guide/classes-and-structs/object-and-collection-initializers) 支持 Children = { export }。同级采用 [ObservableCollection.Move](https://learn.microsoft.com/en-us/dotnet/api/system.collections.objectmodel.observablecollection-1.move?view=net-10.0)，跨父级参考 [Qt QObject.setParent](https://doc.qt.io/qt-6/qobject.html) 显式表达关系变化的做法。优点是操作位置、变更通知和所有权都能直接发现，框架可以在修改前统一验证。代价是新增一个方法，现有列表需要逐项导入，不能继续写 Children = source 或 Children = [ ... ]。

**C · 加入新集合时自动迁移。** 集合形态与 B 一致，跨父级 Add 或 Insert 自动从旧集合移走，不新增 MoveTo。向原集合重复 Add 仍拒绝，同级调序用 Move。

```csharp
var file = new MenuItemData { Header = "文件" };
var export = new MenuItemData { Header = "导出" };
file.Children.Add(export);
tools.Children.Add(export);
```

[DOM appendChild](https://developer.mozilla.org/en-US/docs/Web/API/Node/appendChild) 对已有节点采用类似移动语义。优点是一个操作即可挂入或移动。缺点是普通 Add 会改变另一个菜单，复用同一对象时可能悄悄丢掉之前的入口，批量初始化中途失败也更难恢复。

**外部数据源。** 三案均保留 [TreeDataTemplate.ItemsSource](https://docs.avaloniaui.net/api/avalonia/markup/xaml/templates/treedatatemplate) 用于外部 ViewModel 的实时子集合。实测所有层使用相同的外部节点类型时，绑定 Entries 可以将展开中的 A、B 更新为 A、B、C。该路径只负责显示外部关系，不会自动把外部条目挂入内置 Children 或代管其 ParentNode。

**验证边界。** 本地 /Users/chinboy/Projects/ReferenceProjects/Avalonia 12.2.1（f82550b9cd），核对 NativeMenu 和 HeaderedSelectingItemsControl 的树模板绑定。本地 /Users/chinboy/Projects/ReferenceProjects/qtbase 4adcacbd033 核对 QObject.setParent。外部编译 AXAML、.NET 10、Avalonia Headless 与 Skia，用真实菜单展开并读取实际可见菜单文字和父引用。

- v6.3.5 修改传入的 ObservableCollection 后显示新增项，但新增项 ParentNode 为空，被替换项仍指向旧父级。当前版修改原集合不改变展开菜单，改写 node.Children 后立即更新，移除、替换、清空的父引用正确。手动移除分支再尝试把它加到自身后代，第二步抛出 InvalidOperationException，分支已经脱离原菜单。
- 当前版将实际 Children 按其运行时类型转换为 ObservableCollection 后调用 Move(0, 7)，只有一个子项时抛出 ArgumentOutOfRangeException，集合已空，子项仍指向原父级。B、C 的临时数据原型在移动前验证边界，非法同级和跨级索引、祖先循环均保留原位置。两案均实测同级移动一次 Move，跨级先 Remove 再 Add，目标展开后显示 X、A，子树仍在 A 下。普通跨父级 Add 在 B 中被拒，在 C 中自动迁移。
- 原型为临时数据实现，通过实际菜单容器验证，未修改产品。正式实施还需覆盖所有者通知中的重入、移除后目标变化、分组和分隔项、重新打开与订阅释放。滚动参数另见 224。

**已确认 B，已实施、已验证，已提交。** 固定自有的 `ObservableCollection<IMenuItemData> Children { get; }`，通过集合初始化器或原地编辑更新。新增 `void MoveTo(MenuItemData newParent, int? index = null)`，用于已有内置数据父级的节点，默认追加，指定位置按最终索引处理。普通 Add 和 Insert 不隐式迁移。移动前核对原归属、索引及祖先循环，失败时原分支不变。保留 `TreeDataTemplate` 指定外部子集合的能力，不将方法强加到所有 `IMenuItemData` 实现。

### 224 Menu 显示行数与禁用滚动

**场景。** 文件菜单和浮出菜单有 12 个命令，希望按 4 个标准菜单行的高度显示，更多内容滚动查看。编辑菜单单独用 2 行。运行时暂时关闭滚动，行数改为 5，再开启时应使用新值。关闭事件时序另见 225。

**版本差异。** v6.3.5 的 DisplayPageSize 注册默认 10，允许 0 和负数。父级通过容器绑定传递，可能覆盖局部值或不能传递到下一层。当前 [Menu](../../../src/AtomUI.Desktop.Controls/Menu/Menu.cs) 注册为可继承、仅接受正整数的 StyledProperty，MenuItem、ContextMenu 和 MenuFlyoutPresenter 共享。默认仍为 10，[ContextMenu 主题](../../../src/AtomUI.Desktop.Controls/Menu/Themes/ContextMenuTheme.axaml) 设置为 8。两版的 [MenuFlyout](../../../src/AtomUI.Desktop.Controls/Flyouts/MenuFlyout.cs) 都能直接设置 IsScrollEnabled，但没有直接设置行数的属性，需经呈现器配置。

**共同约定。** 保留继承的 [IsScrollEnabled](../../../src/AtomUI.Controls.Shared/IScrollAware.cs)，默认 true。开关回答是否使用滚动容器，行数回答按多少个标准行高限制弹层。关闭时撤除菜单自带的滚动容器和限高，但保留行数配置，重新打开取最新值。不能用 0、负数或清空行数兼作关闭，也不把禁用滚动解释为突破系统工作区限制。保持原有不传递滚动链的行为。子菜单继承最近的配置，局部值只改该分支，清除覆盖后恢复当前上级值。各方案均不做真正的分页。现有[高度算法](../../../src/AtomUI.Desktop.Controls/Menu/MenuPopupScrollHost.cs) 为标准行高乘行数，再加弹层上下内距。混合高度、分隔线和分组时不承诺恰好露出指定数量的完整菜单项。

**A · 保持 DisplayPageSize 与 IsScrollEnabled。** 沿用现有入口。浮出菜单通过 FlyoutPresenterTheme 给 [MenuFlyoutPresenter](../../../src/AtomUI.Desktop.Controls/Flyouts/MenuFlyoutPresenter.cs) 指定行数。

```xml
<atom:Menu DisplayPageSize="4" IsScrollEnabled="{Binding CanScroll}">
    <atom:MenuItem Header="文件" ItemsSource="{Binding Commands}" />
    <atom:MenuItem Header="编辑" DisplayPageSize="2" ItemsSource="{Binding EditCommands}" />
</atom:Menu>
<atom:MenuFlyout ItemsSource="{Binding Commands}" IsScrollEnabled="{Binding CanScroll}">
    <atom:MenuFlyout.FlyoutPresenterTheme>
        <ControlTheme TargetType="atom:MenuFlyoutPresenter"
                      BasedOn="{StaticResource {x:Type atom:MenuFlyoutPresenter}}">
            <Setter Property="DisplayPageSize" Value="4" />
        </ControlTheme>
    </atom:MenuFlyout.FlyoutPresenterTheme>
</atom:MenuFlyout>
```

优点是复用主题机制，适合维护一套统一弹层主题。实测在当前版可实现。代价是名称容易让人联想到分页，单个 MenuFlyout 调整行数需要了解呈现器、主题继承和 Setter。

**B · 改为 MaxVisibleRows，直接从各菜单宿主设置。** 同步更名 Menu、MenuItem、ContextMenu、MenuFlyoutPresenter 的 CLR 属性和注册字段，在 MenuFlyout 新增同名正整数属性并转发给实际呈现器。保留 IsScrollEnabled 和现有默认值。没有显式宿主覆盖时仍支持呈现器主题，切换开关不重写用户配置。沿用框架的继承与绑定机制，不添加第二份菜单项计数。

```xml
<atom:Menu MaxVisibleRows="4" IsScrollEnabled="{Binding CanScroll}">
    <atom:MenuItem Header="文件" ItemsSource="{Binding Commands}" />
    <atom:MenuItem Header="编辑" MaxVisibleRows="2" ItemsSource="{Binding EditCommands}" />
</atom:Menu>
<atom:MenuFlyout ItemsSource="{Binding Commands}" MaxVisibleRows="4"
                 IsScrollEnabled="{Binding CanScroll}" />
```

[Qt maxVisibleItems](https://doc.qt.io/qt-6/qcombobox.html#maxVisibleItems-prop) 和 [Swing setMaximumRowCount](https://docs.oracle.com/en/java/javase/21/docs/api/java.desktop/javax/swing/JComboBox.html) 均以可见项或行数表示弹层限制。名称采用 Rows 表达用于计算高度的单位。优点是单实例直接配置、可绑定且能随主题行高调整。代价是 MenuFlyout 需处理呈现器创建、换主题、动态值同步与释放，无法保证某个固定 DIP 上限。

**C · 在 B 上再提供 MaxPopupHeight。** 拟增加 double? MaxPopupHeight，单位 DIP，默认 null，非空须为正有限数。开启滚动时取按标准行数计算的总高度和显式高度中较小者，关闭时暂停两个上限。现有同名内部计算值须分离为内部有效值，不能回写公开请求或形成同名遮蔽。

```xml
<atom:MenuFlyout ItemsSource="{Binding Commands}" MaxVisibleRows="4"
                 MaxPopupHeight="136" IsScrollEnabled="{Binding CanScroll}" />
```

[Avalonia MaxDropDownHeight](https://docs.avaloniaui.net/api/avalonia/controls/combobox) 与 [Flutter menuMaxHeight](https://api.flutter.dev/flutter/material/DropdownButton/menuMaxHeight.html) 是直接按高度约束弹层的先例，取两个上限中较小者为本方案提出的规则。适合有固定空间预算的工具面板。多一个限制意味着调用者需要理解取小规则，任意高度可能截断最后一项。现有 MenuPopupRootStyle 也能单独定制菜单栏分支的框高，适合偶发的主题需求。

**验证。** 对照本地 /Users/chinboy/Projects/ReferenceProjects/Avalonia 12.2.1（f82550b9cd）中 MenuScrollViewer 和 PopupPositioning，/Users/chinboy/Projects/ReferenceProjects/qtbase 4adcacbd033 中 qcombobox.cpp 及 /Users/chinboy/Projects/ReferenceProjects/flutter abaf9c52378 中 material/dropdown.dart。外部编译 AXAML、.NET 10、Avalonia Headless 与 Skia。12 行、标准行高 32、上下内距合计 8，分别打开菜单、下级菜单、上下文和浮出菜单。

- 旧版设置 0 时仍创建滚动容器，弹层高 8，滚动视口高 0。当前版 0 和负数均在赋值时被拒绝。父级设 4，旧版两层读到 4、10，局部指定 2 的兄弟项读到 4。当前版为 4、4、2。改为 6 后两层均为 6，分支设为 3 后两层为 3，清除分支值后恢复 6。当前上下文菜单显示 8 行，高 264。
- A 的浮出菜单呈现器主题实测 4 行高 136，禁用滚动后高 392 且没有 ScrollViewer。B 的临时派生 MenuFlyout 用属性绑定转发给真实呈现器，关闭期间改为 5，恢复后高 168。打开期间改为 3 后高 104，子项继承 3。关闭后改 6 重开为 200。把一条菜单项设为 64 DIP 后，4 行模式仍保持总高 136，内容高度从 384 增至 416。
- C 临时原型在真实呈现器上叠加可撤销的高度上限。6 行加上限 136 时高 136，改 3 行为 104，关闭滚动为 392。6 行改上限 150 时滚动视口为 142，清除后恢复 200。另用生成的 MenuPopupRootStyle 在菜单栏固定高度 136，滚轮偏移从 0 到 50，移除样式后恢复 200。临时文件已清理，未改产品。B、C 的新字段尚未接入全部正式宿主，实施时需复核嵌套、动态主题及本地覆盖、菜单工作区限制、滚动链、绑定和释放。

**已确认 C，已实施、已验证，已提交。** 包含 B。Menu、MenuItem、ContextMenu、MenuFlyoutPresenter 的 `DisplayPageSize` 和注册字段统一更名为 `MaxVisibleRows`，MenuFlyout 增加直接入口。正整数默认 10，内置 ContextMenu 主题为 8。各菜单宿主提供 `double? MaxPopupHeight`，以 DIP 为单位，默认 null，非空须正且有限。启用滚动时取标准行数计算的总高度与显式高度的较小者。`IsScrollEnabled` 默认 true，关闭时移除滚动容器并暂停两个限高，保留配置，恢复后读取最新值。分支继承与局部覆盖按共同约定，内部有效高度独立计算，不遮蔽或回写请求。

### 225 Menu 关闭回调与弹层离场的时序

**场景。** 关闭带两层子菜单的菜单栏，业务先恢复菜单外的交互状态，再在旧弹层确实退出后打开下一个浮层。需要考虑直接调用、Esc、重复关闭、回调里立即重开、无动效及钉住状态。只评审普通 Menu 的顶层关闭契约，不把行为扩展至 ContextMenu 或 Flyout。

**两版差异。** v6.3.5 在启用动效时通过 Dispatcher 调度各分支的 CloseItemAsync，再设置 IsOpen=false、清除选择并触发 Closed。该任务并未等到各 Popup 的视觉离场。关闭后立即 Open() 时旧请求可能稍后关掉重新打开的菜单。当前 [Menu.Close](../../../src/AtomUI.Desktop.Controls/Menu/Menu.cs) 同步取消悬停意图、递归处理打开的分支，将 IsOpen 置为 false、SelectedIndex 置为 -1，然后发出继承的 Closed 路由事件。重开不会被旧请求覆盖。对应的 [MenuItem.CloseItemAsync](../../../src/AtomUI.Desktop.Controls/Menu/MenuItem.cs) 仅表示单个分支逻辑关闭，当前还支持预取消。它不触发整个菜单的关闭，也不能证明弹层已移除。此项不改它的签名和范围。

**共同规则。** 保留 [Avalonia Menu.Close](https://docs.avaloniaui.net/api/avalonia/controls/menu) 与 [MenuBase.Closed](https://docs.avaloniaui.net/api/avalonia/controls/menubase) 的同步逻辑语义，不延后状态变更，不隐藏框架事件。重复关闭同一轮只通知一次，已关闭时直接返回。钉住期间普通关闭被拒绝，生命周期退出仍须清理。无动效时实际弹层可能先于 Closed 移除，有动效时可能仍在离场。不得把 Popup.IsOpen=false 当作已卸载，不能用固定延迟估算。应用只需同步逻辑状态时继续使用 Closed。

**A · 保持当前入口。** 仅依赖标准事件。能直接在逻辑关闭后恢复交互。若必须等待弹层退出，定制模板作者可观察其持有的具体 Popup.Closed。以下仅适用于已知单个弹层、不会被重开打断的情况，须先订阅以覆盖无动效路径。

```csharp
// 已知一个正在显示的弹层，调用前排除钉住，取消令牌覆盖重开和卸载。
var exit = new TaskCompletionSource<bool>(
    TaskCreationOptions.RunContinuationsAsynchronously);
void HandlePopupClosed(object? sender, EventArgs e) => exit.TrySetResult(true);

popup.Closed += HandlePopupClosed;
try
{
    menu.Close();
    await exit.Task.WaitAsync(cancellationToken);
}
finally
{
    popup.Closed -= HandlePopupClosed;
}
nextFlyout.ShowAt(anchor);
```

优点是原生状态与事件足够处理焦点、选中和悬停。代价是普通调用者缺少菜单级完成信号，必须自行跟踪全部旧分支、撤销和模板生命周期，且有动效与无动效的事件顺序相反。

**B · 增加可等待的 Menu.CloseAsync。** 拟提供 Task<bool> CloseAsync(CancellationToken cancellationToken = default)。与 Close() 走同一条逻辑关闭路径。仅需要逻辑关闭仍可调用原方法。

```csharp
if (await menu.CloseAsync(cancellationToken))
{
    nextFlyout.ShowAt(anchor);
}
```

- 返回 true 表示本次逻辑关闭已结束，所属旧弹层全部离场，或原本就已完全关闭。无弹层或没有动效时可同步完成。
- 返回 false 表示钉住拒绝或本轮离场完成前重新打开。包括 Closed 处理器内重开和改开另一个分支。旧弹层之后的关闭通知不能影响新一轮。
- 已在退出时，后续调用加入同一次等待，包含先调用 Close() 后再调用 CloseAsync() 的情况。纳入本轮开始前已在退出但仍然挂载的分支。不能只检查 IsOpen 或 IsSubMenuOpen。
- 调用前已取消则返回已取消任务且不关闭。开始后取消只取消本次调用的等待，不撤销关闭或影响其他调用者。取消按 .NET 任务约定传播，和 false 有区别。框架必须在正常完成、中断、换模板或卸载时解除旧监听。

[Flutter TransitionRoute.completed](https://api.flutter.dev/flutter/widgets/TransitionRoute/completed.html) 在过渡结束且覆盖元素移除后完成。B 适合程序主动发起关闭并串联下一步，避免让开发者管理弹层和猜测时长。代价是多一个方法以及完成、中断和取消语义。如果只观察由用户触发的关闭，B 缺少独立的被动通知。

**C · 在 B 上增加 Menu.CloseCompleted 事件。** 拟提供 public event EventHandler? CloseCompleted，供需要统一响应程序、Esc、菜单项操作等关闭来源的调用者使用。以下处理器随视图的订阅周期挂载和解除。

```csharp
void HandleCloseCompleted(object? sender, EventArgs e)
{
    nextFlyout.ShowAt(anchor);
}

void Attach() => menu.CloseCompleted += HandleCloseCompleted;
void Detach() => menu.CloseCompleted -= HandleCloseCompleted;
```

成功结束一轮真实打开的菜单后触发一次。保证所有同步 Closed 处理器已返回，本轮全部弹层已经离场，没有被重新打开打断。没有动效和仅打开菜单未展开分支时也按此顺序通知。已彻底关闭后的空操作、钉住拒绝、重开中断、单个分支切换均不发。调用方取消等待不抑制菜单本身的成功完成通知。卸载时可以结束旧会话，业务在离场后操作另一个控件仍应验证锚点可用。参考 [Ant Design Modal 的 afterClose](https://ant.design/components/modal/) 将完全关闭与逻辑状态分开。优点是被动关闭也无需查找子弹层。代价是同时存在 Closed 和 CloseCompleted，调用方需区分时机，同一后续动作不应同时注册事件和等待任务。

**验证。** 使用本地 /Users/chinboy/Projects/ReferenceProjects/Avalonia 12.2.1（f82550b9cd）的 Menu、MenuBase 和 Popup.CloseCore 对照 [Popup 退出实现](../../../src/AtomUI.Desktop.Controls/Popup/Popup.Motion.cs)。另核对本地 /Users/chinboy/Projects/ReferenceProjects/flutter abaf9c52378 的 widgets/routes.dart 与 /Users/chinboy/Projects/ReferenceProjects/ant-design dfe2d557a8 的 Modal。外部编译 AXAML、Avalonia Headless、Skia、真实菜单和两级弹层。时间只记录当次事件顺序，不能承诺固定毫秒数。

- 开启动效时 v6.3.5 的 Close 返回后菜单仍开，Closed 约 2 毫秒、Popup.Closed 约 208 毫秒触发。立即重开后最终为关闭。当前版 Closed 在 Close 返回前触发，SelectedIndex 为 -1，Popup.IsOpen 已为 false 而内容仍挂载，约 220 毫秒后 Popup.Closed。立即重开和在 Closed 回调里重开均保持打开。关闭动效时 Popup.Closed 先于 Menu.Closed。预取消的 CloseItemAsync 旧版仍关闭、当前版取消且保持打开。普通分支任务已完成时内容仍挂载。
- 外部派生原型以同一关闭流程检验 B 与 C。两层离场顺序为 Closed、内层 Popup.Closed、外层 Popup.Closed、CloseCompleted。重复调用两任务均为 true，只有一次完成通知。立即重开、回调内重开和切换到另一分支返回 false，不发旧完成事件。一个等待者取消、另一个成功，菜单完成事件仍发一次。真实 Esc、无动效、离场中卸载、无分支关闭、已退出中的单项、先同步后异步加入等待均通过。钉住返回 false。
- 临时原型按测试模板获取已实现子菜单的弹层。正式实现应在内部跟踪本轮实际打开或仍在退出的弹层，覆盖分组、换模板、动态移除、离场失败和回调重入。禁止要求应用扫描模板或自行合并事件。原型没有验证所有宿主与异常组合。临时工程已清理，未修改产品代码。

**已确认 C，已实施、已验证，已提交。** 保留 `Menu.Close()` 与 `Closed` 的同步逻辑时序。新增 `Task<bool> CloseAsync(CancellationToken cancellationToken = default)` 和 `event EventHandler? CloseCompleted`。所有本轮弹层退出且 Closed 处理器返回后完成。重复请求加入同一轮，已彻底关闭返回 true 且不重复发事件。钉住拒绝或离场中重开返回 false，不发布失效事件。预取消不发起关闭，开始后取消只影响该等待者。各类真实关闭来源均触发一次完成通知，单个分支切换除外。

### 226 MenuItemGroup 组内导航与两种 Flyout 的容器主题

**场景。** 文件菜单内有“工具”分组，包含普通项、禁用项、分隔线和复选项。悬停和键盘在组内、组外之间移动时应能知道导航位置，关闭后不残留高亮。浮出菜单还包含普通子菜单，树形浮层包含父子节点。设定同一种行主题时，需要确定它是否作用到直接声明、数据生成和分组内部的项，以及更换与清空主题后哪些行跟随。

**版本差异。** [MenuItemGroup](../../../src/AtomUI.Desktop.Controls/Menu/MenuItemGroup.cs) 从 ItemsControl 改为 SelectingItemsControl，继承 SelectedIndex、SelectedItem、SelectedValue、SelectedValueBinding、SelectionChanged 等能力。默认 AutoScrollToSelectedItem 为 false。Header 和 HeaderTemplate 保留。v6.3.5 的 MenuFlyout 和 TreeViewFlyout 只有 ItemContainerThemeProperty 注册字段。当前 [MenuFlyout](../../../src/AtomUI.Desktop.Controls/Flyouts/MenuFlyout.cs) 和 [TreeViewFlyout](../../../src/AtomUI.Desktop.Controls/Flyouts/TreeViewFlyout.cs) 增加可供 C# 和 AXAML 使用的 ControlTheme? ItemContainerTheme 包装器，两个字段均与 ItemsControl.ItemContainerThemeProperty 是同一注册。[Flyout](../../../src/AtomUI.Desktop.Controls/Flyouts/Flyout.cs) 在呈现器生命周期内转发主题、条目来源和模板。FlyoutPresenterTheme 仍用于整个面板，ItemTemplate 用于条目内容，ItemContainerTheme 用于实际的条目容器。

**三个方案共同保留及修正。** 沿用 [Avalonia 菜单项的选择机制](https://docs.avaloniaui.net/api/avalonia/controls/menuitem) 和两个 Flyout 的 CLR 包装器。分组标题只标识区域，不是命令。SelectedItem / SelectedIndex 表示当前导航位置，悬停也会改变它们。SelectionChanged 用于观察导航，实际激活用 Click、Command 或 MenuFlyout.MenuItemClicked，勾选状态用 IsChecked。不要额外公开一对同义的 ActiveItem 与 ActiveIndex。上下键应跳过标题、分隔线、隐藏项及禁用项，在同一菜单内可跨组移动。真正离开分组或关闭所属菜单分支时清除旧导航选择，确保第 225 项 Closed 处理器看到已清理的状态。指针进入当前项自己的子菜单时仍保留祖先路径，钉住拒绝关闭不应提前清理。不清除业务勾选和绑定。

```xml
<atom:MenuItemGroup x:Name="Tools" Header="工具">
    <atom:MenuItem Header="保存" Command="{Binding SaveCommand}" />
    <atom:MenuItem Header="显示网格" ToggleType="CheckBox"
                   IsChecked="{Binding ShowGrid, Mode=TwoWay}" />
</atom:MenuItemGroup>
```

**主题边界。** 以下示例中的 MenuRows 和 TreeRows 是分别以 atom:MenuItem、atom:TreeViewItem 为目标的 ControlTheme，放在相应宿主的 ContextFlyout 中使用。共同保留明确设置的单项 Theme，父级主题只有在目标类型兼容时才应用，不给标题或分隔线强行套普通菜单项主题。单项 Theme 只管自身，分支上的 ItemContainerTheme 管其子项。保留 [MenuContainer](../../../src/AtomUI.Desktop.Controls/Menu/MenuContainer.cs) 对普通 Menu 顶层横向主题的隔离，不能把它传进纵向弹层。

**A · 沿用当前框架分发，直接声明的层级需要时自行设置。** [Avalonia ItemsControl](https://docs.avaloniaui.net/api/avalonia/controls/itemscontrol) 在准备容器时考虑目标类型和局部 Theme，对自带容器和生成的 ItemsControl 子级有不同处理。直接分组和子菜单显式指定所需资源。

```xml
<atom:MenuFlyout ItemContainerTheme="{StaticResource MenuRows}">
    <atom:MenuItemGroup Header="工具" ItemContainerTheme="{StaticResource MenuRows}">
        <atom:MenuItem Header="保存" />
    </atom:MenuItemGroup>
    <atom:MenuItem Header="导出" ItemContainerTheme="{StaticResource MenuRows}">
        <atom:MenuItem Header="PDF" />
    </atom:MenuItem>
</atom:MenuFlyout>
```

优点是每个分支可以单独选择主题，直接用现有控件即可实现。缺点是初始化时相同不代表动态同步，切换宿主后固定引用仍指向旧主题，直接条目和生成条目的默认行为也不同。TreeViewFlyout 内直接提供的父节点还可能让子行继续使用最初的主题。

**B · 同一弹层内统一，分组不截断，子菜单另配。** 分组沿用同一弹层的有效行主题。开启新子菜单时停止默认传递，统一处理生成与直接声明的分支。树的展开节点仍在同一弹层内，跟随 TreeViewFlyout 的主题。

```xml
<atom:MenuFlyout ItemContainerTheme="{StaticResource MenuRows}">
    <atom:MenuItemGroup Header="工具">
        <atom:MenuItem Header="保存" />
    </atom:MenuItemGroup>
    <atom:MenuItem Header="导出" ItemContainerTheme="{StaticResource MenuRows}">
        <atom:MenuItem Header="PDF" />
    </atom:MenuItem>
</atom:MenuFlyout>
```

优点是分组只负责组织同级命令，子菜单可以有不同密度和布局。代价是要统一整条路径时每个新弹层仍需明确配置，数据生成的分支也要有相应的容器主题设置。分组与嵌套菜单的交互职责可对照 [WAI-ARIA 菜单模式](https://www.w3.org/WAI/ARIA/apg/patterns/menubar/)，主题范围是 AtomUI 的设计选择。

**C · 沿本次 Flyout 的逻辑条目树传递，最近覆盖优先。** 同一个 MenuFlyout 的直接项、生成项、分组内行和子菜单行共享默认主题。TreeViewFlyout 对展开节点采用相同规则。分支有自己的 ItemContainerTheme 时，子级改用最近的有效配置，清除覆盖后恢复当前上级主题。新建的独立 Flyout 和用户内容中的其他控件不属于这棵条目树。宿主换主题、清除、容器迁移或重挂时更新，不能把旧默认值写死在子项。

```xml
<atom:MenuFlyout ItemContainerTheme="{StaticResource MenuRows}">
    <atom:MenuItemGroup Header="工具">
        <atom:MenuItem Header="保存" />
    </atom:MenuItemGroup>
    <atom:MenuItem Header="导出">
        <atom:MenuItem Header="PDF" />
    </atom:MenuItem>
</atom:MenuFlyout>
```

```xml
<atom:TreeViewFlyout ItemsSource="{Binding Nodes}"
                     ItemContainerTheme="{StaticResource TreeRows}" />
```

优点是从 [MenuFlyout 的公开入口](https://docs.avaloniaui.net/api/avalonia/controls/menuflyout) 配置一次，不用了解容器来源或重复绑定。代价是影响所有符合类型的后代，局部不同的分支需显式覆盖。框架承担实时传播、解除旧绑定和维护局部值优先级的责任。

**依据与实测。** 本地 /Users/chinboy/Projects/ReferenceProjects/Avalonia 的 12.2.1 标签 f82550b9cd，核对 ItemsControl.PrepareItemContainer、PrepareContainerForItemOverride、Flyouts/MenuFlyout、TreeViewItem.OnAttachedToLogicalTree 和 Platform/DefaultMenuInteractionHandler。Avalonia 菜单的方向键分派依赖内部 IMenuElement，MenuItemGroup 继承选择控件并不自动补齐跨组导航。用外部编译 AXAML、.NET 10、Avalonia Headless 和 Skia 在两版上实际打开菜单与两种 Flyout。

- v6.3.5 两个 Flyout 的 ItemContainerTheme 直接写进 AXAML 均报 AVLN2000，C# 用已有注册字段 SetValue 可生效。当前版两者都能编译，动态换主题与清除作用于首层的直接和生成项。普通行主题下，显式分组内行及直接子菜单内行没有获得默认值，数据生成分组和子菜单内行却获得了它。TreeViewFlyout 根行由 0.82 切至 0.75，直接父项下的子行仍为 0.82。
- 正式控件中悬停保存项命中 Border，旧版未建立组内选择，当前版组内索引为 0，方向键跳过禁用与分隔后为 3。再次向下仍停在 3，关闭并重开曾保留旧选择。导航原型在组边界转交相邻可交互项，真实按键可以移出再移回，Enter 触发一次点击。复选项关闭后仍为勾选，组内索引和 AXAML 显示均回到 -1，Closed 处理器内也已清空。
- A 用显式静态资源，B、C 用临时的编译绑定模拟相应传播范围。分组行在 B 和 C 中随宿主透明度从 0.84 变为 0.78，清除后回到 1。子菜单在 B 的独立边界下保持默认，C 中跟随两次变化。显式单项主题始终保持 0.74。树子项同步 0.82 → 0.75 → 1。原型未把主题传播逻辑集成到产品，也未覆盖所有生成与直接条目混合、分支重新挂载、深层局部覆盖和释放场景，正式实施需合并验证。临时文件已清理。

**已确认 C，已实施、已验证，已提交。** 保留 `SelectingItemsControl` 和两种 Flyout 的 `ItemContainerTheme` 包装器。选择仅表达组内导航，支持跨组移动，关闭所属分支或真正离组时清空旧选择，不清除勾选和绑定。两种 Flyout 的主题在同一逻辑条目树内覆盖直接、生成、分组和嵌套条目。自身 `Theme` 优先，子项跟随最近有效 `ItemContainerTheme`，清除覆盖后恢复当前上级配置。不影响独立浮层、用户内容或普通菜单顶栏的主题边界。

### 227 DateViewer 表头导航和周号列

**已确认 B，已实施、已验证，已提交。** 自定义范围表头应能直接绑定每个单步按钮，避免在双面板内侧重复显示箭头。保留分组布局、任意整数步长和可独立配置的周号列。沿用 020 的 `DateTimeRange` 决定。Calendar 自身的公开开关留给 243。

**版本差异。** v6.3.5 的 [DateViewer](../../../src/AtomUI.Desktop.Controls/DateViewer/DateViewer.cs) 和 [RangeDateViewer](../../../src/AtomUI.Desktop.Controls/DateViewer/RangeDateViewer.cs) 使用 ShowHeader、ShowWeek，782406455 改为 IsShowHeader、IsShowWeek，均为 StyledProperty<bool>，分别默认 true、false。两版在周选择时都强制显示周号。[表头上下文](../../../src/AtomUI.Desktop.Controls/DateViewer/DateViewerHeaderContext.cs) 的 ShowPeriodNavigation、ShowPreviousNavigation、ShowNextNavigation 和同名构造参数改成 IsShow 前缀。旧版 NavigateCommand 接受任何 int，当前版根据目标周期和日期边界判断可执行性，保留这一改进。

**宿主契约。** DateViewer 注册下列公开字段及可读写包装器，RangeDateViewer 以 AddOwner 共享对应注册并公开同名字段及包装器。保留现有 HeaderTemplate。默认单向绑定，遵循 Avalonia 样式和局部值优先级，清除局部值回到当前样式或注册默认值。不得用计算结果回写配置、覆盖绑定或增加旧名别名。

```csharp
public static readonly StyledProperty<bool> IsHeaderVisibleProperty;
public static readonly StyledProperty<bool?> IsWeekNumberColumnVisibleProperty;
public static readonly StyledProperty<IDataTemplate?> HeaderTemplateProperty;

public bool IsHeaderVisible { get; set; }
public bool? IsWeekNumberColumnVisible { get; set; }
public IDataTemplate? HeaderTemplate { get; set; }
```

- IsHeaderVisible 默认 true。false 同时隐藏所有面板的内置或自定义表头，保留模板及绑定。重新显示时使用当前上下文和模板。HeaderTemplate 默认 null 使用内置表头，非空时替换每个表头的内容，各面板获得自己的上下文。
- IsWeekNumberColumnVisible 默认 null，日期面板按 SelectionUnit 自动决定，仅 Week 显示。显式 true 显示，显式 false 隐藏，包括周选择。月、季度、年面板始终不显示周号，切回日期面板按当前配置重算。切换显示不改变选择单位、已选值、日期边界、周首或周号算法。宿主嵌入时保持其日期输入职责，不更改 Calendar 和日期选择器的外部语义。

**最终表头契约。** 保留公开 sealed 位置 record、14 个必填参数的顺序与类型、同名属性及解构能力。以下拼写同时适用于 C# 命名参数、with 和 AXAML 绑定。两个新属性仅从已有状态计算，不作为额外构造参数或可写配置。

```csharp
public sealed record DateViewerHeaderContext(
    DateTime DisplayDate,
    DateViewerPanelKind PanelKind,
    DateViewerSelectionUnit SelectionUnit,
    string DisplayText,
    DateViewerPanelKind ParentPanelKind,
    int PreviousPage,
    int PreviousPeriod,
    int NextPeriod,
    int NextPage,
    bool IsPeriodNavigationVisible,
    bool IsPreviousNavigationVisible,
    bool IsNextNavigationVisible,
    ICommand NavigateCommand,
    ICommand ChangePanelCommand)
{
    public bool IsPreviousPeriodButtonVisible =>
        IsPreviousNavigationVisible && IsPeriodNavigationVisible;

    public bool IsNextPeriodButtonVisible =>
        IsNextNavigationVisible && IsPeriodNavigationVisible;
}
```

- 日期面板 IsPeriodNavigationVisible 为 true，单步为 −1、+1 个月，翻页为 −12、+12 个月。其他面板隐藏单步按钮，翻页为 −1、+1 个面板周期。单面板前后组均可见，双面板首个仅后退、末个仅前进。翻页按钮直接用对应方向组状态，不添加同义属性。整体表头隐藏不改写这些条件。
- NavigateCommand 继续接受任意 int 周期步长，保留 [TryNavigate](../../../src/AtomUI.Controls.Shared/Dates/DatePanelAlgorithms.cs) 的前进边界、双面板末端及从越界锚点向有效区间返回的判断。非整数、零步长、无法移动或越界时 CanExecute 为 false，执行无效，保留按钮位置并禁用。保留 ChangePanelCommand、ParentPanelKind 和各面板的锚点语义。由框架随日期、面板、选择单位、面板数量、语言和边界等相关输入变化更新上下文、绑定和可执行性。

**候选与证据。** 同一双面板的“下个月”按钮，A 用外层 IsNextNavigationVisible 与内层 IsPeriodNavigationVisible 或 MultiBinding 组合，分组自然但扁平布局容易遗漏条件。B 直接绑定下例两个条件的计算结果，保留分组且不引入独立命令，代价是多两个只读属性。C 额外提供 PreviousPageCommand、PreviousPeriodCommand、NextPeriodCommand、NextPageCommand，用 null 表示无动作，绑定 NextPeriodCommand 并用 ObjectConverters.IsNotNull 判断可见性，省去步长参数但增加命令包装及生命周期维护。只采纳 B。

```xml
<Button Content="下个月" IsVisible="{Binding IsNextPeriodButtonVisible}"
        Command="{Binding NavigateCommand}" CommandParameter="{Binding NextPeriod}" />
```

本地 /Users/chinboy/Projects/ReferenceProjects/Avalonia 的 12.2.1 标签 f82550b9cd，核对 CalendarItem、PipsPager、CommandBar 和 Button 的可见性及可执行性。外部 net10.0 编译 AXAML、Headless、Ant Design 主题核实两个提交。显示 2026 年 5、6 月，范围 5 月 9 日至 7 月 22 日，旧版四个导航均可执行，当前版仅 +1 可执行。单独绑定单步组条件两版均出现四个单步按钮。普通日期关、开周号分别为 84、96 格，周选择显式关闭仍为 96 格。三种候选的临时表头投影均通过左右面板、上限禁用、切月面板和恢复检查。可空布尔原型验证了绑定、AddOwner、局部覆盖与清除回落。临时工程已清理。正式七列周选择及整合验证未执行，未实施、未提交。

### 228 Tag 关闭按钮和默认图标模板

**已确认 C，已实施、已验证，已提交。用户补充「设计语言需要提供默认的关闭按钮的 template」。** Ant Design、PrimeNG、Shadcn 均须为 Tag 提供可直接使用的默认关闭按钮模板。按钮可复用 [IconButton 的 ControlTemplate](../../../src/AtomUI.Desktop.Controls/Buttons/Themes/IconButtonTheme.axaml)，各设计语言须通过统一资源键 `AtomUI.Tag.CloseIconTemplate` 提供有效的默认图标模板（`IIconTemplate`）。默认显示不能依赖应用自行声明资源或触发代码兜底。分别验证每套设计语言的资源命中和按钮呈现。此键提供按钮中的图标，不能用整个按钮的 ControlTemplate 代替。未新增 Tag.CloseButtonTemplate 公开属性，未指定各设计语言的具体图形。

**版本与理由。** v6.3.5 和 782406455 的 [AbstractTag](../../../src/AtomUI.Controls/Tag/AbstractTag.cs) 公开签名不变。旧版启用关闭时 ClearValue、SetValue 将 CloseOutlined 写入 CloseIcon，当前版本保留 null，供[默认 TagTheme](../../../src/AtomUI.Desktop.Controls/Tag/Themes/TagTheme.axaml) 使用的内部 EffectiveCloseIcon 承担回退。外部模板若绑定 CloseIcon，会丢失默认图标。直接复制当前内置模板的 TemplateBinding EffectiveCloseIcon 可以编译，但加载时访问内部注册字段抛 FieldAccessException。因此保留输入与显示分离，并向外部模板公开只读结果。图标配置对齐 180 和 218，不改变 218 的 Alert 决定。

**最终签名。** 在 AbstractTag 统一注册，Tag 及派生类继承，普通 AXAML 直接使用 Tag。保持现有冒泡事件、受保护按钮和工厂扩展点。

```csharp
public static readonly StyledProperty<bool> IsClosableProperty;
public static readonly StyledProperty<PathIcon?> CloseIconProperty;
public static readonly StyledProperty<IIconTemplate?> CloseIconTemplateProperty;
public static readonly DirectProperty<AbstractTag, PathIcon?> EffectiveCloseIconProperty;
public static readonly RoutedEvent<RoutedEventArgs> ClosedEvent;

public bool IsClosable { get; set; }
public PathIcon? CloseIcon { get; set; }
public IIconTemplate? CloseIconTemplate { get; set; }
public PathIcon? EffectiveCloseIcon { get; }
public event EventHandler<RoutedEventArgs>? Closed;
protected AbstractIconButton? CloseButton;
protected virtual AbstractIconButton? CreateCloseButton();
```

- IsClosable 默认 false，是唯一关闭开关。赋图标、模板或更换设计语言不启用关闭。CloseIcon 和 CloseIconTemplate 的注册默认值均为 null，默认 ControlTheme 使用下列 Setter 取得设计语言的默认模板。输入允许样式、局部值和绑定，默认单向。EffectiveCloseIcon 默认 null，公开 getter 和只读注册字段，不注册外部 setter，结果变更通知绑定，不回写输入或 ViewModel。

```xml
<Setter Property="CloseIconTemplate" Value="{DynamicResource AtomUI.Tag.CloseIconTemplate}" />
```

- 无有效关闭按钮或 IsClosable=false 时，EffectiveCloseIcon 为 null，保留输入与绑定，不构建备用图标。启用并建好按钮后，依次使用非空 CloseIcon、当前 CloseIconTemplate.Build()、内置 CloseOutlined。模板缺失、显式 null 或构建返回 null 才使用内置兜底。每个按钮获得独立图标，复用模板，不共享同一视觉实例。
- 页面和应用可覆盖设计语言资源，实例样式和局部值按 Avalonia 优先级生效。显式空模板压住主题 Setter，清除局部值后恢复有效样式和资源。实例图标覆盖期间不构建备用图标，回空、恢复可关闭状态或重新套用模板时按最新有效输入解析。动态资源、设计语言或模板变化时只刷新需要的实例，释放旧图标、绑定和事件订阅。
- 静态 PART_CloseButton 优先，模板直接绑定 IsClosable 和 EffectiveCloseIcon。无静态部件时保留 PART_CloseButtonHost、CreateCloseButton() 按需创建及移除的路径，工厂返回 null 时不保留有效图标。TagCloseStyle 继续定制尺寸、画刷等外观。EffectiveCloseIcon 表示控件为模板提供的图标，不能将同一实例再挂到另一个视觉父级。
- 关闭处理核对 IsClosable、当前有效按钮、启用状态和事件来源，避免隐藏、禁用、旧模板按钮或无关嵌套点击误发。一次有效点击触发一次不可取消的 Closed 冒泡通知，Tag 不自行隐藏或移除，由宿主决定后续处理。保留 Select、TreeSelect、Cascader 对 SelectTag.ClosedEvent 的消费和禁用行为。

**候选与验证。** 订单标签默认方叉、临时覆盖、回空恢复。A 用 `CloseIcon="{Binding Symbol, TargetNullValue={icons:AntDesignIconProvider Kind=CloseSquareFilled}}"`，单项简单，但回退进入输入且逐处重复。B 为 Tag 增加 :has-close-icon，在 `atom|Tag.order[IsClosable=True]:not(:has-close-icon)` 下用 TagCloseStyle 的 Icon Setter 配合 Template，能按选择器共享但模板作者需维护条件和标记。C 以 `<atom:IconTemplate x:Key="AtomUI.Tag.CloseIconTemplate"><icons:CloseSquareFilled /></atom:IconTemplate>` 提供默认值，业务只写 `<atom:Tag IsClosable="{Binding CanRemove}" CloseIcon="{Binding Symbol}" />`。外部按钮直接使用 `Icon="{TemplateBinding EffectiveCloseIcon}"`。框架负责解析和释放，代价是增加可配置模板和公开只读结果。

本地 /Users/chinboy/Projects/ReferenceProjects 下的 Avalonia 12.2.1（f82550b9cd）核对 Setter、DirectProperty 和模板优先级，ant-design（dfe2d557a8）的 useClosable 与 flutter（abaf9c52378）的 Chip 对照关闭动作和图标。外部 net10.0 编译 AXAML、Headless、Ant Design 验证默认图标、模板及点击。普通 Style 的 CloseIcon 方叉被局部 null 绑定遮住。A 用正式控件，B、C 用临时派生原型，均能方叉 → 实例 → 方叉。C 两个标签未共享图标，覆盖期间替换资源只为另一实例构建一次，解除覆盖后再构建一次。显式空、清除、Build 返回 null、重套和旧按钮解绑均核实。当前版自定义模板漏绑可见性时 IsClosable=false 仍可点击发出一次 Closed，实施需修正。静态与工厂路径均已核查。验证期间本地构建版本更新到 6.4.0-preview.1+782406455，Tag 产品源码与目标一致。临时工程已清理，正式改造和三套设计语言的默认模板仍待实施、验证，未提交。

### 229 CheckableTagGroup 选择快照和集合宿主

**已确认 B+C，已实施、已验证，已提交。** 事件记录本次操作，组属性反映此刻的有效选择。两者共用组已经提交的有序选择数据。A 仅沿用增量，调用方须保存上次模式与选中值，重入时也无法靠读控件还原原事件。B 增加事件快照，支持历史记录和异步处理。C 增加可绑定的当前有效集合，支持随选项变化更新摘要。组合方案的模式变化标识只保留一份。

**版本与证据。** [AbstractCheckableTagGroup](../../../src/AtomUI.Controls/Tag/AbstractCheckableTagGroup.cs) 和[事件参数](../../../src/AtomUI.Controls/Tag/CheckableTagGroupCheckedChangedEventArgs.cs) 的公开选择属性与事件签名在两个基线间不变。v6.3.5 只比较多选首项和转换后的单值，782406455 计算完整集合差异，内部宿主及 PART 声明从 SelectingItemsControl 改为 ItemsControl，选择归组所有。两版 OnApplyTemplate 均查找内部 AbstractCheckableTagItemsControl，外部模板按声明分别使用 ListBox 和 ItemsControl 时能够编译，实际加载均抛 InvalidOperationException。

**最终事件契约。** 保留 `public event EventHandler<CheckableTagGroupCheckedChangedEventArgs>? CheckedChanged` 和对应冒泡路由事件。下列为事件参数的完整选择属性，其中 IsSelectionModeChanged、OldCheckedItems、NewCheckedItems 新增。

```csharp
public class CheckableTagGroupCheckedChangedEventArgs : RoutedEventArgs
{
    public bool IsMultiple { get; }
    public bool IsSelectionModeChanged { get; }
    public object? OldCheckedItem { get; }
    public object? NewCheckedItem { get; }
    public IReadOnlyList<object> OldCheckedItems { get; }
    public IReadOnlyList<object> NewCheckedItems { get; }
    public IList AddedItems { get; }
    public IList RemovedItems { get; }
}
```

- IsMultiple 表示变化后的模式。IsSelectionModeChanged 仅在单、多选转换时为 true。沿用单值属性语义，目标为多选时两个单值均为 null，目标为单选时分别取前后有效选择首项，无值取 null。OldCheckedItems 和 NewCheckedItems 始终是该次变化前、后的有序只读快照，单选为零或一项，空选择返回空集合。只包含匹配的选项业务值，按选择顺序保留首次出现的值，排除 null、重复和未匹配值。不暴露内部包装、容器或可变列表，后续修改、重入和控件复用不得改变已发布快照。
- AddedItems 按新选择顺序、RemovedItems 按旧选择顺序给出完整差集。选项按 A、B、C 排列，选择 [C,A,B] 转单选保留 C，旧、新单值均为 C，旧、新快照分别为 [C,A,B]、[C]，新增为空，移除 [A,B]。反向转换由当前单值生成零项或一项的新集合，不恢复之前多选的其他值。
- 有效选择或模式变化时通知一次。纯顺序变化的两个差集均为空，快照反映顺序差异，IsSelectionModeChanged 为 false。仅模式变化即使没有增减也通知一次。默认初始化、等价赋值、模板同步和 Options 变动造成的单纯显示同步均不触发 CheckedChanged。先提交状态、更新双向绑定源和标签，再发布 CheckedChanged，之后通知 IFormItemAware.ValueChanged。重入操作有各自的快照，不回放过期状态。

**控件实时状态。** 在 AbstractCheckableTagGroup 注册并由 CheckableTagGroup 直接继承，只提供 getter 和无写入委托的公开只读注册字段。

```csharp
public static readonly DirectProperty<AbstractCheckableTagGroup, IReadOnlyList<object>> EffectiveCheckedItemsProperty;
public IReadOnlyList<object> EffectiveCheckedItems { get; }
```

- 默认非 null 空集合。无论单多选，均按当前有效值顺序提供只读结果。随初始化、点击、绑定、集合增删与重排、模式切换、选项移除与恢复和重新挂载同步。内容或顺序改变时通知属性绑定。Options 暂缺业务值时从有效结果中排除，原始输入不被清空。选项恢复后重新匹配。重入后该属性允许与外层事件的 NewCheckedItems 不同。
- 保留 `IEnumerable? Options`、`bool IsMultiple`（默认 false）、`object? CheckedItem`、`IList? CheckedItems`、`object? DefaultCheckedItem` 和 `IEnumerable? DefaultCheckedItems`，引用输入默认 null。单选可取消。两种当前值继续默认双向绑定并启用数据验证。首次有可用选项时，当前模式的显式输入（含 null 或空集合）优先于相应默认值，默认值仅初始化一次。点击只写活动属性，多选产生新集合，不原地修改调用方集合。切换模式写入目标属性，非活动属性不参与有效选择。Form 仍按当前模式读写 CheckedItem 或 CheckedItems，不改为读写有效集合。

```xml
<atom:CheckableTagGroup x:Name="Categories" Options="{Binding Categories}"
                        IsMultiple="{Binding AllowMultiple}"
                        CheckedItem="{Binding SelectedCategory}"
                        CheckedItems="{Binding SelectedCategories}" />
<TextBlock Text="{Binding #Categories.EffectiveCheckedItems.Count}" />
```

**模板契约。** 保留 `[TemplatePart("PART_CheckableTagItems", typeof(ItemsControl))]` 并实际支持外部普通 ItemsControl。保留[默认主题](../../../src/AtomUI.Desktop.Controls/Tag/Themes/CheckableTagGroupTheme.axaml)的专用宿主优化。框架负责生成和回收 CheckableTag、选择同步、选项增量、ItemTemplate 原始数据上下文、方向与间距、动效、重套和解绑。保留 CheckableTagGroupItemStyle 命中。应用无需引用内部抽象类型，也不增加第二套 SelectedItem、SelectedItems 或 SelectionMode。

**验证依据。** 本地 /Users/chinboy/Projects/ReferenceProjects 下 Avalonia 12.2.1（f82550b9cd）的 SelectionModel、SelectionChangedEventArgs、ItemsControl，ant-design（dfe2d557a8）的 CheckableTagGroup 和 flutter（abaf9c52378）的 SegmentedButton。对照 [.NET MAUI 前后选择集合](https://learn.microsoft.com/en-us/dotnet/maui/user-interface/controls/collectionview/selection?view=net-maui-10.0)。外部编译 AXAML、net10.0、Headless、Ant Design 复核两版，[A,B,C] 切单选的移除值从 [] 变为 [B,C]，点击 C → B 时事件内 ViewModel 从旧版 C 改为 B。当前版多选 [C,A,B] 切单选 C 后首个处理器再改 B，后续处理器仍收到原事件 C，控件与 Form 已变为 B。临时快照和普通 ItemsControl 适配原型的计数随选项移除、恢复从 3 → 2 → 3，原始集合未变，三个标签均命中专用样式。原型使用独立部件名验证机制，产品原 PART 加载问题尚未修复。临时工程已清理，未实施、未作正式验收、未提交。

### 230 RadioButtonGroup 初始选择和有效选中项

**已确认 B，已实施、已验证，已提交。** 保留原生双向选择值与 Form 读写路径，按实际位置公开当前集合中匹配到的对象。A 只保留 CheckedItem，调用方无法从组属性分辨待匹配与已选中。C 只增加只读 CheckedIndex，能区分同一实例的多个位置，但在相同位置换对象时索引不变，绑定无法直接取得最新对象。用户要求验证仅保留 CheckedItem 且内部暂存选择的方案后，最终选择 B。不增加 CheckedIndex、DefaultCheckedItem 或第二个可写选择入口。CheckedChanged 的触发时机与前值留给 231。

**最终签名。** 由 [AbstractRadioButtonGroup](../../../src/AtomUI.Controls/RadioButton/AbstractRadioButtonGroup.cs) 注册，[RadioButtonGroup](../../../src/AtomUI.Desktop.Controls/RadioButton/RadioButtonGroup.cs) 直接继承。

```csharp
public static readonly StyledProperty<object?> CheckedItemProperty;
public object? CheckedItem { get; set; }
public static readonly DirectProperty<AbstractRadioButtonGroup, object?> EffectiveCheckedItemProperty;
public object? EffectiveCheckedItem { get; }
```

- CheckedItem 默认 null，保持默认 TwoWay 和数据验证，是可写选择值和 Form 值。保留 Avalonia 的样式优先级和标准绑定机制，框架更新使用 SetCurrentValue 保留绑定。EffectiveCheckedItem 默认 null，公开 getter 和只读注册字段，不注册外部 setter，不回写 CheckedItem、ViewModel 或 Form。直接声明按钮时返回按钮本身，数据项返回当前集合中实际匹配的对象，不返回容器、Content 或 DataContext。可用 `Text="{Binding #Cities.EffectiveCheckedItem}"` 展示，或以 ObjectConverters.IsNotNull 绑定确认按钮。
- 未设置组值时，首个准备完成且请求初始选中的有效选项或按钮提供初值。没有预选时保持空选，空数据项不能选中。显式组值、绑定值优先，包括显式 null，后者清空并压住预选。[RadioButtonOption.IsChecked](../../../src/AtomUI.Controls/RadioButton/RadioButtonOption.cs) 只用于初始化，后续业务选择通过组值控制。用户操作、程序或 Form 清空后不恢复旧预选。ClearValue 允许按优先级回落到样式，但不能借重套模板、重建容器或重新挂载重复执行已完成的初始化。
- 尚未匹配的非空请求保留在 CheckedItem 及绑定源，EffectiveCheckedItem 为 null，对应数据到达后自动匹配。等待期间改选、清空或换绑定源，旧请求不得覆盖新状态。移动或增删其他项时跟随选中位置。多个相等值保留用户实际操作的位置。删除实际选中项或将其替换为不同值时清空并回写，不转选其他等值项或相邻项，重新加入不自动恢复。换源或 Reset 按集合相等规则重新匹配，已匹配项在新集合中找不到时清空，未匹配请求仍可等待数据。
- EffectiveCheckedItem 按当前 ItemsView 与有效位置解析，不依赖按钮是否物化。等值但不同引用的新对象替换、用户切换到同值的不同对象时必须更新实际引用并通知绑定，不能只靠按 Equals 去重的 SetAndRaise。相同对象移动时保持结果。继续支持 PrepareRadioButton、原始 ItemTemplate 数据、容器回收和重套，避免保留旧集合、旧容器或替换前的有效对象。

**版本与验证。** v6.3.5 与 782406455 的 CheckedItem、IRadioButtonOption 签名不变。旧版预选 B 可能仅界面勾选而组值与 Form 为空，移除选中项会残留值。当前版同步组值，显式或绑定 null 抑制预选，移除已选项后清空。外部编译 AXAML、net10.0、Avalonia 12.2.1 Headless 和 Ant Design 验证了上述差异。当前版调用 ClearValue 后重套曾重新预选。等值换源时界面由 Shanghai 变为上海，CheckedItem 保留旧对象。只读原型以引用变化通知后，绑定正确显示上海及同编号的上海备用，单靠 SetAndRaise 会漏报。

**单属性原型与取舍。** 在真实控件上试验内部暂存和强制转换。首次等待 B 可行，已选 A 再请求未加载的 B 时，普通双向绑定把目标 null 回写，ViewModel setter 依次收到 B、null，B 到达后没有选中。见本地 /Users/chinboy/Projects/ReferenceProjects/Avalonia 的 12.2.1 标签 f82550b9cd，BindingExpression.OnTargetPropertyChanged、CompiledBinding.ResolveDefaultsFromMetadata 及 TwoWay_Binding_Should_Write_Coerced_Value_Back_To_Source。显式控制 UpdateSource 可保护待匹配值。AssignBinding 临时原型在直接 AXAML 绑定下可接管默认回写，但标准 C# Bind 和 Style Setter 绕过该入口，仍会误清空。已匹配后换等值对象仍可能保留旧引用。不采用显式回写或拦截绑定作为正式契约。相关临时工程已清理，正式实现、验收和提交均未执行。

### 231 RadioButtonGroup 勾选变化的时机与前值

**已确认 B，已实施、已验证，已提交。** [RadioButtonGroup](../../../src/AtomUI.Controls/RadioButton/AbstractRadioButtonGroup.cs) 的 CheckedChanged 表达 [230 的 EffectiveCheckedItem](#230-radiobuttongroup-初始选择和有效选中项) 的实际变化。保留现有 CLR 事件和[事件参数](../../../src/AtomUI.Controls/RadioButton/RadioButtonGroupCheckedChangedEventArgs.cs)，不新增事件或参数类型。

```csharp
public event EventHandler<RadioButtonGroupCheckedChangedEventArgs>? CheckedChanged;

public class RadioButtonGroupCheckedChangedEventArgs : EventArgs
{
    public object? OldCheckedItem { get; }
    public object? NewCheckedItem { get; }
    public RadioButtonGroupCheckedChangedEventArgs(object? oldCheckedItem, object? newCheckedItem);
}
```

- OldCheckedItem 和 NewCheckedItem 分别保存本次提交前、后的实际对象引用。首次有效选中（含预选）为 null → 对象，清空或移除实际选中项为对象 → null。通过组值、绑定、Form、选项变化和用户操作产生的相同实际变化走同一通知规则。直接声明的按钮仍以按钮为值。
- 从已选成都请求尚未到达的 X，先通知成都 → null，X 到达并匹配后通知 null → X。等待期间只改变请求或取消请求、实际选择一直为空时不通知。等值但引用不同的对象 X2 替换 X 时通知 X → X2，用户选择另一个等值实例 X3 时通知 X2 → X3；随后移除该项的前值是 X3。同一对象移动、重复点击、重套模板及等价同步不重复通知。换源能直接匹配时，不把内部清理的瞬态空选发给外部。
- 先完成实际选择计算、已生成容器勾选同步、当前输入涉及的 Avalonia 单选互斥及默认同步双向绑定回写，再发布事件。不要强制提前提交调用方配置的 Explicit、延迟等特殊绑定。未物化项的有效选择按 230 处理，不把绘制或动画完成设为前提，不依赖无条件 Dispatcher.Post。
- 处理器可以立即改选。每次提交独立保存前后值，按提交顺序分发，同一轮的其余订阅者先收到原事件，随后再收到重入操作产生的新事件。实时属性允许已是更新的值，外层流程不得回写过期结果。杭州 → 上海的处理器改选成都时，应按杭州 → 上海、上海 → 成都通知，最终控件、勾选按钮、默认双向源和 Form 均为成都。
- Form 继续按 CheckedItem 读写和通知，两个变化同时发生时先发布 CheckedChanged，再按 Form 值的实际变化通知 IFormItemAware.ValueChanged。仅有效对象刷新不重复提交或校验。只改变待匹配请求时仍保留 CheckedItem 的绑定、属性通知及 Form 语义。

**候选与理由。** A 让 CheckedChanged 跟随 CheckedItem，适于保存原始请求，加载区县还要另听有效属性。B 直接用 `UpdateDistricts(e.NewCheckedItem as City)` 响应实际选择，请求仍可从 CheckedItem 绑定或属性通知观察。C 分别使用 CheckedChanged 和 EffectiveCheckedItemChanged，便于两个独立消费者但大部分操作有两次事件。只采用 B。

**版本与验证。** v6.3.5 在同步按钮之前通知，782406455 在更新已生成按钮后通知，两版签名相同。外部 net10.0 编译 AXAML、Avalonia 12.2.1 Headless、Ant Design 实测杭州点上海时，旧版事件内两项都勾选，当前版仅上海勾选，但两版 ViewModel 仍为杭州。当前版异步 X 到达没有再次通知，等值换源和同值改选也不通知。核对本地 /Users/chinboy/Projects/ReferenceProjects/Avalonia 的 12.2.1 标签 f82550b9cd 中 AvaloniaObject、ToggleButton、RadioButton、RadioButtonGroupManager 及 SelectingItemsControl。鼠标和空格均复现事件内改选成都后被原按钮互斥流程清空，调用栈命中 RadioButtonGroupManager.OnCheckedChanged。只等组的 INotifyPropertyChanged 回写仍失败，原按钮完成互斥后改选两者均保留成都。临时事件队列与实际状态投影验证了前后值和重入顺序，集合变化按操作后结果采样，未集成到正式控件。临时工程已清理，未实施、未正式验收、未提交。

### 232 CandidateList 活动候选与确认选择

**已确认 B，已实施、已验证，已提交。** 高亮与选择独立，单选提交后保留结果，取消导航保留原选择。A 把列表当作临时适配器，宿主收到确认后自行保存，列表清空单选会使双向源再收到 null。B 允许直接绑定 SelectedItem，提交事件另行携带稳定结果。C 在 B 基础上提供可否决的 Committing，能在写选择前检查业务条件，但增加事件和参数类型。本项不增加该前置事件，保留 112 的 Mentions 插入前取消能力。

**版本。** v6.3.5 和 782406455 的 [CandidateList](../../../src/AtomUI.Desktop.Controls/Primitives/CandidateList/CandidateList.cs) 和 [ICandidateList](../../../src/AtomUI.Desktop.Controls/Primitives/CandidateList/ICandidateList.cs) 核心签名相同。旧版无活动项 Enter 会提交旧选择，禁用导航后仍消费方向键，多选 Escape 清空已选项。当前版已修复这些路径，按源位置跟踪高亮，保护回调里更换的数据源、选择和活动项。但当前版单选 Enter、点击或 Escape 后通常仍会清空 SelectedItem，旧版点击则保留。原 Commit、Cancel 的 RoutedEventArgs 无法保存当次候选。

**最终签名。** 保留 ListBox 的 SelectedItem、SelectedIndex、SelectedItems、SelectionChanged。下列成员同时更新注册字段、主题、绑定与调用点，不保留旧名别名。

```csharp
public class CandidateList : ListBox, ICandidateList
{
    public object? ActiveItem { get; set; }
    public int ActiveIndex { get; set; }
    public bool IsArrowKeyNavigationEnabled { get; set; }
    public int MaxCount { get; set; }
    public bool TrySetActiveItem(object item);
    public bool TrySetActiveIndex(int index);
    public void ProcessKeyDown(KeyEventArgs e);
    public event EventHandler<CandidateEventArgs>? Committed;
    public event EventHandler<CandidateEventArgs>? Canceled;
    protected virtual void MoveToPreviousCandidate();
    protected virtual void MoveToNextCandidate();
    protected virtual void OnCommitted(CandidateEventArgs e);
    protected virtual void OnCanceled(CandidateEventArgs e);
}

public class CandidateEventArgs : RoutedEventArgs
{
    public object? Item { get; }
    public int SourceIndex { get; }
}
```

- CandidateSelectedItem、CandidateSelectedIndex 改为 ActiveItem、ActiveIndex，对应可写 DirectProperty 及 CLR 包装器，默认 null、-1，保留双向绑定及数据验证。IsCandidateItemNavigationEnabled 改为 IsArrowKeyNavigationEnabled，StyledProperty<bool> 默认 true。MaxCount 继续为 StyledProperty<int>，默认 int.MaxValue。CandidateListItem.IsCandidateSelected 改为 IsActiveCandidate，保留 StyledProperty<bool>，默认 false，容器投影列表状态。注册字段均为新名称加 Property。
- ICandidateList 保留 ItemsSource、SelectedItem、SelectedItems 和 SelectionChanged。同步更名 ActiveItem、ProcessKeyDown、Committed、Canceled，补齐可读写的 int ActiveIndex、TrySetActiveItem(object item)、TrySetActiveIndex(int index)。更新公共 CandidateList、内部 SelectCandidateList 以及宿主和外部实现示例。原 HandleKeyDown 为宿主主动调用的按键入口。原 SelectPreviousCandidateItem、SelectNextCandidateItem、NotifyCommit、NotifyCancel 的派生扩展职责由上述移动方法及 On 回调承接。CommittedEvent、CanceledEvent 使用 RoutedEvent<CandidateEventArgs>，继续冒泡。
- 对象和索引是同一活动位置的两种入口，写入任一入口都同步另一入口及高亮，通知前状态须一致。对象查找优先引用，再按相等性匹配。当前有效位置已经对应同一引用时，绑定回传不得跳回第一处；明确指定重复项位置用源索引。按对象和按索引的 Try 方法分别替代原 TrySetCandidateItemSelected 两个重载，消除整数对象歧义。属性赋值无效则清空活动状态，Try 失败返回 false 并保留原活动状态。源索引不使用过滤后的视图位置。
- 鼠标和键盘共享活动候选。Up、Down 循环导航，跳过不可选、隐藏、禁用、分组标题和限选阻止的行。达到上限时仍可取消已有选择。关闭方向键导航只将 Up、Down 留给宿主，不影响鼠标、Enter、Escape。处理 Enter、Escape 后标记 Handled，无有效候选的 Enter 仍消费按键，但不提交、不退回旧选择。其他按键交给宿主。
- 单选 Enter 或有效点击只确认当前可用对象，更新选择后发出一次 Committed，再清除本次活动状态，保留已确认选择及双向绑定。同一项再次确认也可触发 Committed，不伪造 SelectionChanged。多选 Enter 切换当前项，由 SelectionChanged 通知，保留仍可用的活动候选。Escape 发出 Canceled，取消本轮导航，不清空单选或多选，也不提交。宿主自行管理关窗、文本恢复和业务值，不因宿主已处理 Escape 再取消一次。
- 事件快照在路由前固定本次对象和原始源索引。Committed 必须有有效对象；Canceled 无活动项时为 null 和 -1。处理器改选或换源后，后续处理器仍读取原参数。提交前如果选择通知已换源或使目标失效，放弃过期确认。回调建立的新候选、选择或数据源不得被旧操作清理。增删移动按源位置跟踪，换源、过滤、禁用、限选、回收和离树时清除失效高亮并恢复正确投影。

**宿主边界。** [AutoComplete](../../../src/AtomUI.Desktop.Controls/AutoComplete/AbstractAutoComplete.Completion.cs)、[Mentions](../../../src/AtomUI.Desktop.Controls/Mentions/Mentions.cs)、[Select](../../../src/AtomUI.Desktop.Controls/Select/Select.cs) 消费事件快照。原先仅用于导航的初始化不应写入业务选择。保留 112 的点击与插入契约、114 的 Value 与 SelectedOption 分工、117 的只读候选接口入口、127 的高亮、147 的初始定位及 213、214 的容器与过滤规则。保留输入框焦点、列表虚拟化和 Select 的源／视图位置映射。

**评审验证。** 核对本地 /Users/chinboy/Projects/ReferenceProjects 下 Avalonia 12.2.1（f82550b9cd）的 SelectingItemsControlSelectionAdapter、qtbase（4adcacbd033）的 QCompleter 和 flutter（abaf9c52378）的 RawAutocomplete。外部编译 AXAML、net10.0、Headless、真实按键转发和鼠标输入对照两版。当前版单选 Enter 或点击 B 后绑定依次收到 B 和 null，Escape 清空 A，多选 Escape 保留 A、C。第一个提交处理器换源改选 X 后，第二个处理器从列表读到 X。B 临时原型确认后保留 B，Escape 后保留 A，换源后第二个处理器仍收到 B 和索引 1，新选择 X 保留。同一对象在索引 0、2 时，原版双向对象回传使索引 2 跳到 0，保留有效位置的原型修正了此现象。临时工程已清理，正式控件及宿主整合待实施、待验证，未提交。

### 233 ButtonSpinner 原始附件与图标模板

**已确认 B，已实施、已验证，已提交。用户补充「但是设计语言要提供默认兜底」。** Ant Design、PrimeNG、Shadcn 均须为四个附件位置提供可用的默认图标呈现、尺寸和状态画刷。应用没有配置专用数据模板或覆盖资源时，直接传入 PathIcon 或 IIconTemplate 也应正常呈现；清除覆盖、切换设计语言或密度后按当前有效主题重新取值。允许共用模板实现，各设计语言负责提供完整的默认值。默认兜底针对附件呈现，未提供附件时不凭空增加业务图标，沿用 B 的空结果折叠规则。增减按钮另见 234。

**签名和归属。** 保留 [ButtonSpinner](../../../src/AtomUI.Desktop.Controls/ButtonSpinner/ButtonSpinner.cs) 的四组公开可读写属性，内容对应 `StyledProperty<object?>`，模板对应 `StyledProperty<IDataTemplate?>`，注册字段均为属性名加 Property，注册默认值均为 null。沿用 Avalonia 默认单向绑定，支持显式双向绑定与 Style Setter。按 [212](#212-输入框附件的统一访问能力) 共享框内注册并实现 IInputAffixes，外侧继续 AddOwner。复用现有 [IIconTemplate 和 IconFuncTemplate](../../../src/AtomUI.Controls/Icon/IconFuncTemplate.cs)、[IconTemplate](../../../src/AtomUI.Controls/Icon/IconTemplate.cs)，不新增四套图标属性、公开类型或通用额外入口。

```csharp
public object? LeftAddOn { get; set; }
public IDataTemplate? LeftAddOnTemplate { get; set; }
public object? RightAddOn { get; set; }
public IDataTemplate? RightAddOnTemplate { get; set; }
public object? InnerLeftContent { get; set; }
public IDataTemplate? InnerLeftContentTemplate { get; set; }
public object? InnerRightContent { get; set; }
public IDataTemplate? InnerRightContentTemplate { get; set; }
```

- 内容属性保留传入的原始有效对象，不将内部呈现器或构建结果写回属性、绑定源或 ViewModel。直接传入 PathIcon 就呈现该实例；同一视觉实例不能同时挂到多个父级。复用图标定义时可在多个位置使用同一个 IIconTemplate，每处独立 Build，直接赋值或绑定时读回模板本身。Avalonia 的 Setter 若已把 ITemplate 实例化为图标，则按直接图标处理，不重复构建。
- 调用方显式提供匹配的 IDataTemplate 时优先交给它处理，模板取得原始内容（含 PathIcon 或 IIconTemplate），不提前构建备用图标。撤销模板后恢复当前内容的默认呈现。无显式模板时 IIconTemplate.Build() 返回 null 则折叠，不产生空白占位。一般字符串、控件、数据对象与仅提供数据模板的原有语义不变。默认图标解析限于四个附件位置，不影响主内容、其他输入控件和用户的数据模板匹配。
- [宿主主题](../../../src/AtomUI.Desktop.Controls/ButtonSpinner/Themes/ButtonSpinnerTheme.axaml) 按 SizeType 和当前资源作用域提供默认图标尺寸，Small、Middle、Large 分别取 IconSizeSM、IconSize、IconSizeLG，Custom 未覆盖时用基础值。直接图标及默认工厂创建的图标按轴尊重显式宽高。自定义数据模板和嵌套内容自行决定尺寸。沿用 [ButtonSpinnerDecoratedBoxTheme](../../../src/AtomUI.Desktop.Controls/ButtonSpinner/Themes/ButtonSpinnerDecoratedBoxTheme.axaml)、[AddOnContentPresenter](../../../src/AtomUI.Desktop.Controls/Primitives/AddOnDecoratedBox/AddOnDecoratedBox.cs) 对可见性和状态颜色的处理，保留局部画刷、专用 Semantic Part Style、NumericUpDown 原有消费方式及 178 的契约。
- 四个位置独立响应设置、动态替换、清空、模板切换和重挂。释放旧子元素的父子关系及本轮绑定与订阅，避免复用时出现已有视觉父级异常或重复通知。不恢复 SizeTypeAwareIconPresenter，不要求普通开发者显式声明图标呈现器。

**候选与依据。** A 使用 `<Setter Property="InnerLeftContent"><Template><icons:UserOutlined /></Template></Setter>`，无需新机制，但直接传模板资源与通过 Setter 设置的行为不同。B 允许 `<atom:ButtonSpinner InnerLeftContent="{StaticResource AccountIcon}" />` 直接使用共享 IconTemplate，C# 可赋 `new IconFuncTemplate(() => new UserOutlined())`。C 要求每处显式使用 `<atom:IconTemplatePresenter IconTemplate="{StaticResource AccountIcon}" />` 并补默认尺寸，增加层级。B 由框架处理共享实例和生命周期。核对本地 /Users/chinboy/Projects/ReferenceProjects/Avalonia 的 12.2.1 标签 f82550b9cd 中 ContentPresenter、Setter 和 PropertySetterTemplateInstance。

**版本和实测。** 两版四组签名相同。v6.3.5 的 ConfigureAddOns 将内部呈现器写回属性。782406455 保留原始图标，直接传入图标模板的默认呈现仍需补齐。外部 net10.0 编译 AXAML、Headless 和 Ant Design 下，四处初次通知从两次变一次，旧版 object 双向源和数据模板收到包装对象，当前版均保留原引用，23 × 19 DIP 局部尺寸生效，清空后解除旧父级。B 的局部数据模板原型以同一工厂生成四个独立图标，空结果四处均折叠。自定义模板得到原工厂并显示 27 × 17，移除后恢复当前图标。临时工程已清理，正式四槽限定、设计语言兜底和整合验收尚未执行，未提交。

### 234 ButtonSpinner 手柄布局和辅助功能名称

**已确认「命名选 A，整体方案选 C」，已实施、已验证，已提交。** C 包含整体方案 B 的宿主名称属性、本地化兜底和布局修正，另支持自动测量。命名 A 省去重复的 Button，保留 AutomationName 对应 Avalonia 的 AutomationProperties.Name。下列名称为最终拼写。增减按钮继续显示图标，不增加可见文字属性，不改动 [233 的附件契约](#233-buttonspinner-原始附件与图标模板)。

**最终签名。** [ButtonSpinner](../../../src/AtomUI.Desktop.Controls/ButtonSpinner/ButtonSpinner.cs) 使用下列可绑定、可通过样式配置的注册字段和读写属性。保留继承的 `Thickness Padding` 和相应注册字段，不增加同义 ContentPadding。新增配置默认单向绑定。

```csharp
public static readonly StyledProperty<double?> SpinnerHandleWidthProperty;
public static readonly StyledProperty<string?> IncreaseAutomationNameProperty;
public static readonly StyledProperty<string?> DecreaseAutomationNameProperty;

public double? SpinnerHandleWidth { get; set; }
public string? IncreaseAutomationName { get; set; }
public string? DecreaseAutomationName { get; set; }
```

- SpinnerHandleWidth 注册默认 null。未设置时采用有效样式，默认自动测量。显式 null（含绑定返回 null）请求自动宽度，取当前设计语言和宿主作用域的 HandleWidth Token 与手柄实际内容所需宽度的较大值。不能再把 Token 直接写成阻断自动测量的固定请求值。有限非负数表示指定 DIP 宽度，允许 0，不接受负数、NaN 或正负无穷。ClearValue 移除局部覆盖，回到当前样式或主题默认。测量结果不覆写请求或绑定源。
- Padding 独立表示内容留白，小、中、大分别跟随 InputPaddingSM、InputPadding、InputPaddingLG，Custom 未覆盖时采用基础值。固定显示在手柄所在侧额外预留实际占位，不能要求使用者自行补宽度。模板及专用样式的宽度约束、位置、尺寸、设计语言、密度或内容变化后重新核算；布局、裁剪、浮动位移及命中使用一致的有效几何。保留浮动悬停、禁用行为及过渡。隐藏时释放占位并退出命中，键盘和滚轮仍按原步进规则判断。
- 两个 AutomationName 默认 null，各自独立接受实例、样式和绑定。未设置、null、空串及纯空白回到当前语言的默认名称，不改写输入。按钮上的专用 ButtonSpinnerIncreaseButtonStyle、ButtonSpinnerDecreaseButtonStyle 显式名称优先于宿主有效非空白名称，再回落到 [ButtonSpinnerLangResourceKind](../../../src/AtomUI.Desktop.Controls/ButtonSpinner/Localization/ButtonSpinnerLangResourceKind.cs) 的 Increase、Decrease。保留生成的 ButtonSpinnerLangResourceExtension 和动态语言切换。撤销覆盖恢复最新有效值，默认名称由 ControlTheme 的 Style Setter 提供，避免局部值压住专用样式。
- 保留 ButtonSpinnerActionsStyle 及两种按钮专用样式。协调 [ButtonSpinnerDecoratedBox](../../../src/AtomUI.Desktop.Controls/ButtonSpinner/ButtonSpinnerDecoratedBox.cs)、[手柄模板](../../../src/AtomUI.Desktop.Controls/ButtonSpinner/Themes/ButtonSpinnerHandleTheme.axaml)、NumericUpDown 共享注册、两种布局和 ColorPicker 数字输入的宽度传递，保留各宿主 Token 及业务行为。

**候选与依据。** 整体 A 沿用有限非负 double 宽度和专用样式名称，适合统一定制。B 保留宽度类型，增加宿主辅助功能名称，便于逐实例绑定。C 进一步支持 ViewModel 以 null 恢复自动测量，代价是要协调布局与共享注册。参照本地 /Users/chinboy/Projects/ReferenceProjects/Avalonia 的 12.2.1 标签 f82550b9cd 中 Layoutable、ButtonSpinner 和 ControlAutomationPeer，以及 [React Aria NumberField](https://react-aria.adobe.com/NumberField) 的增减按钮本地化名称。命名备选 B 的 AccessibleName 与 C 的 Label 未采用。

**版本与验证。** v6.3.5 允许无效宽度，Padding 未传入内容框。782406455 校验有限非负值，Padding 生效，新增本地化资源。外部 net10.0 编译 AXAML、Headless、Ant Design 实测，280 × 36 DIP、固定手柄 28、Padding 为 5,2,7,3 时，内容宽度由 228 变为 238，隐藏后为 266。当前版手柄设 MinWidth=44 时实际宽 44，仅预留 24，右侧重叠 12 DIP。专用样式透明度生效，名称因 LocalValue 被压住。临时主题原型按实际宽度让位，名称放到主题 Setter 后支持专用覆盖、撤销及中英文切换。可空宽度原型从 28 改为 null 后按内容需求取 36，继续绑定 32 和 28 均生效。临时工程已清理。正式浮动、裁剪、设计语言下限和共享宿主整合仍待实施和验收，未提交。

### 235 ArrowDecoratedBox 遮罩边界与锚点间距

**已确认 B+C，已实施、已验证，已提交。** 在 [AbstractArrowDecoratedBox](../../../src/AtomUI.Controls/Primitives/ArrowDecoratedBox/AbstractArrowDecoratedBox.cs) 实现以下契约，桌面 [ArrowDecoratedBox](../../../src/AtomUI.Desktop.Controls/Primitives/ArrowDecoratedBox/ArrowDecoratedBox.cs) 直接继承。A 仅保留方法，持续观察需要自行管理 LayoutUpdated 订阅和去重。B 提供最近一次排列结果，C 提供可判断有效性的跨坐标系查询。三条读取路径共享内部几何计算，不新增公开类型。

```csharp
public static readonly DirectProperty<AbstractArrowDecoratedBox, Rect> ArrangedMaskBoundsProperty;
public Rect ArrangedMaskBounds { get; }
public Rect GetMaskBounds();
public bool TryGetMaskBounds(Visual relativeTo, out Rect bounds);
public CornerRadius GetMaskCornerRadius();
public IBrush? GetMaskBackground();
```

- 遮罩边界是主体装饰器的轴对齐外接矩形，以 DIP 计，不包括箭头和外部阴影。整体 Bounds 包含箭头，使用父级坐标。三个入口都不预测翻转后的未来位置，不为读取几何强制执行布局。
- ArrangedMaskBounds 为只读、可绑定的 DirectProperty，公开 getter 和无写入委托的注册字段。首次排列前及清除模板后为 default(Rect)。主体与箭头完成排列后更新框体局部坐标中的结果。等待重新布局时保留最近一次有效值；矩形相同不重复通知。重套模板按新主体重新计算，释放旧部件和监听。单纯渲染变换不强制重排或改写历史快照。AXAML 可用 `Text="{Binding #ArrowBox.ArrangedMaskBounds}"`。
- 保留 GetMaskBounds() 的即时查询能力。基于当前部件的已排列尺寸和调用时的视觉变换返回框体局部矩形，无可用部件或变换时返回空矩形。布局尚未完成时不预移。仅渲染变换改变时，结果可以和最近的排列快照不同。保留 GetMaskCornerRadius()、GetMaskBackground()。
- TryGetMaskBounds(Visual relativeTo, out Rect bounds) 直接从实际主体转换到指定视觉对象的坐标系，对整个矩形应用变换，不能只平移原点。首次布局未完成、布局已失效或仍在排列、主体不可用、视觉根无共同祖先或变换不可建立时返回 false，输出 default(Rect)。已完成布局的合法零尺寸矩形可成功返回。用 `if (box.TryGetMaskBounds(maskLayer, out var bounds)) { UpdateMask(bounds); }` 消费。核对菜单、树形菜单呈现器和阴影容器，复用计算并保留各自缺少部件时的回退。
- 保留 ArrowPosition、IsArrowVisible、ArrowAnchorOffset 和 AdjustArrowOffset。沿边偏移与锚点间距职责独立。MarginToAnchor 及 Token 仍归弹层宿主，ArrowDecoratedBox 不添加重复入口。保留 PrimeNG FlyoutHost 的 UniformlyMarginXXS（默认 4 DIP，含隐藏箭头）及 ToolTip 独立的 0.5 DIP。实例覆盖优先，清除后按当前样式和主题重新取值。保留箭头深度、阴影和翻转补偿。遵循 059、063、149 的已确认契约。

**版本与证据。** v6.3.5 的 GetMaskBounds() 在翻转时按箭头尺寸预测位置，782406455 通过主体 TransformToVisual 和 TransformToAABB 计算。两个基线公开查询签名相同。外部 net10.0、Avalonia 12.2.1 Headless、编译 AXAML 对照，首次模板前旧版抛 NullReferenceException，当前版返回空矩形。同帧 Bottom → Top → Bottom 旧版曾返回 Y=-6，当前版与实际主体均为 0。160 × 84 DIP 外框换边，主体从 (0,0,160,78) 到 (0,6,160,78)，外框 Bounds 和 SizeChanged 未再次通知。B 原型绑定正确更新且同帧往返不重复通知。模板内部水平渲染变换加 11 后，即时查询 X 从 4 变为 15，排列属性保持 4 至重排。C 原型等待布局和无共同祖先时返回 false，转到宿主坐标后主体为 (34,45,160,78)。PrimeNG Overlay 实测默认 MarginToAnchor 从 0.5 变为 4，覆盖为 8、清除后回到 4。参照本地 /Users/chinboy/Projects/ReferenceProjects/Avalonia 的 12.2.1 标签 f82550b9cd 中 Visual、VisualExtensions、Layoutable。临时工程已清理，正式实现、验收和提交均未执行。

### 236 Spin 自定义图标尺寸和指示区域

**已确认 B，已实施、已验证，已提交。** A 按两个轴独立回退到预设，单边配置可能拉伸图形，大图标可能侵入提示区。B 补齐缺省维度并允许指示区域扩展，保留调用者的明确尺寸。C 固定区域、等比缩小，布局稳定但显示尺寸可能小于显式值。旋转加载图标采用 B 的单边补齐规则，233 的 ButtonSpinner 附件仍按轴独立回退。

**最终契约。** 不增加公开类型或属性。[Spin](../../../src/AtomUI.Controls/Spin/AbstractSpin.cs) 和 [SpinIndicator](../../../src/AtomUI.Controls/Spin/AbstractSpinIndicator.cs) 均保留以下三个可读写 StyledProperty 及同名属性，注册字段名为属性名加 Property。

```csharp
public CustomizableSizeType SizeType { get; set; }
public object? CustomIndicator { get; set; }
public IDataTemplate? CustomIndicatorTemplate { get; set; }
```

- SpinIndicator 继续提供可读写的 `double IndicatorSize`、`double DotSize`、`IBrush? DotBgBrush` 和 `IndicatorAnimationMode AnimationMode`。两个尺寸注册默认值均为 double.NaN，默认主题提供有效尺寸，AnimationMode 默认 Rotate。Spin 通过[主题](../../../src/AtomUI.Desktop.Controls/Spin/Themes/SpinTheme.axaml)传递档位、内容及模板，局部定制内部指示器继续使用 SpinIndicatorStyle。
- SizeType 默认 Middle。Small、Middle、Large 使用当前设计语言的对应 Token，Custom 未指定尺寸时使用中号基础值，允许普通样式、专用样式及实例覆盖。IndicatorSize 与 DotSize 独立，清除局部值恢复当前有效样式及主题值。CustomIndicator 和 CustomIndicatorTemplate 默认 null，内容为空时显示内置四点，单独提供模板不启用自定义内容。内置四点继续按 IndicatorSize 和 DotSize 布局，DotSize 不参与自定义图标尺寸解析。
- [指示器模板](../../../src/AtomUI.Desktop.Controls/Spin/Themes/SpinIndicatorTheme.axaml)对直接提供的 PathIcon 及数据模板根部的 PathIcon 使用相同规则。两边均未指定时按有效 IndicatorSize 取正方形。仅宽度或高度有显式值或绑定时，另一边跟随该值；两边都指定时分别保留，可为非正方形。显式 0 有效，图标单轴的 NaN 视为自动。清除一边后按另一边补齐，清除两边后恢复预设。嵌套图标和一般自定义内容自行布局。
- 在可用空间允许时，自定义图标的指示区域以有效 IndicatorSize 为最小边长，按 `max(IndicatorSize, 解析后的宽度, 解析后的高度)` 扩展并居中。旋转中心跟随实际排列结果，保持提示文字间距。尺寸解析不覆盖原始宽高和绑定，不把预设或补齐值写回图标、ViewModel 或 IndicatorSize。观察当前图标两个维度和有效预设的变化并重新测量，替换、清空、重套、离树时正确解绑，复用不带旧值。保留现有派生动画扩展和启停、重入、回收契约。

**版本与实测。** v6.3.5 用 SetValue 改写图标宽高，782406455 改在自定义呈现器内用样式分别提供默认尺寸，Middle 和 Custom 使用基础 Setter。外部 net10.0 编译 AXAML、Avalonia 12.2.1（本地 /Users/chinboy/Projects/ReferenceProjects/Avalonia 标签 f82550b9cd）、Headless、Ant Design 对照两版，Large 下显式 17 × 19 从 36 × 36 恢复为 17 × 19，单独宽度 17 则得到 17 × 36。Custom 普通样式 37/13 从中号 22/6.75 恢复为 37/13。临时原型在 Small 15 DIP 下，27 × 51 图标布局框与提示区的间距由 A 的 −14 变为 B、C 的 4 DIP，B 预留 51 并保留图标尺寸，C 缩小为约 7.94 × 15。补齐图标尺寸监听后 B 的宽度绑定 17 → 25 正确更新为 25 × 25，模板根、单边清除、双边清除和移出复用均验证。原型暂停旋转测量布局，未验证完整旋转绘制边界。临时工程已清理，未实施、未正式验收、未提交。

### 237 Result 操作区与状态图片模板

**已确认 B+C，已实施、已验证，已提交。** B 在 Result 上增加统一的状态图片模板，C 由各设计语言为八种状态提供可动态覆盖的默认模板。A 让 Icon 覆盖所有状态，普通状态的实例图标可能遮住错误插图，未采用。保留原始业务状态和 Icon 绑定，模板作者无需接触内部 SVG 字符串。

**最终契约。** [Result](../../../src/AtomUI.Desktop.Controls/Result/Result.cs) 保留 [AbstractResult](../../../src/AtomUI.Controls/Result/AbstractResult.cs) 的选择和内容属性及对应注册字段。Status 默认 ResultStatus.Info。新增模板注册默认 null，支持实例赋值、样式、AXAML、动态资源及默认单向绑定，模板直接接收当前 ResultStatus，不新增公开上下文类型。

```csharp
public static readonly StyledProperty<IDataTemplate?> StatusImageTemplateProperty;
public IDataTemplate? StatusImageTemplate { get; set; }
public ResultStatus Status { get; set; }
public object? Icon { get; set; }
public object? Extra { get; set; }
public IDataTemplate? ExtraTemplate { get; set; }
```

- 普通状态按非空 Icon → 实例或样式的有效 StatusImageTemplate → 当前作用域对应状态的设计语言模板 → 框架内置状态图标解析。ErrorCode403、ErrorCode404 和 ErrorCode500 跳过 Icon，依次尝试上述两层模板及内置 SVG。保留 Icon 的配置和绑定，回到普通状态时使用最新值。Info、Success、Warning、Error、Waiting 依次以 ExclamationCircleFilled、CheckCircleFilled、WarningFilled、CloseCircleFilled、ClockCircleFilled 兜底。
- Ant Design、PrimeNG、Shadcn 均须提供默认模板。统一采用 `AtomUI.Result.{状态名}.ImageTemplate` 动态资源，状态名逐一为 Info、Success、Warning、Error、Waiting、ErrorCode403、ErrorCode404、ErrorCode500。应用、页面和局部资源可按作用域覆盖。模板缺失、为 null、不匹配或构建返回 null 时继续下一层。显式本地 null 可压住属性的样式值，仍使用设计语言模板及内置兜底；清除本地值后恢复当前有效样式。高优先级生效时不提前构建低优先级图形，撤销覆盖时采用最新资源。
- 模板生成的内容自行决定布局和尺寸，不强制套用普通图标的尺寸或色彩。不同实例独立生成视觉对象。切换 Status、Icon、模板、资源或设计语言，离树修改再重挂或换模板后，均按最新状态呈现；保留两个默认语义节点的身份，释放非活动图形、旧图源及相关订阅，不回写业务输入。
- 在[默认主题](../../../src/AtomUI.Desktop.Controls/Result/Themes/ResultTheme.axaml)中通过部件 Style Setter 传递图片数据源和可见性。沿用默认主题、只重写 ControlTemplate 的外部模板保留 ContentPresenter#PART_StatusIconPresenter 与 Svg#PART_ErrorCodeImage 即可获取默认图像，不要求访问内部 StatusIconProperty 或 ErrorCodeImageSourceProperty。完全替换 ControlTheme 的调用方自行负责呈现。保留 ResultIconStyle 对两处的定制能力。
- Extra 和 ExtraTemplate 均为空时折叠。无模板的空串或纯空白、隐藏按钮、无有效布局高度的空面板和模板返回 null 都不留操作区外距。显式模板可在 Extra 为 null 时生成有效内容。以有效呈现结果决定占位，动态隐藏、显示或增删内容后自动更新，不能只凭 Opacity=0 判断为空。保留原值、绑定、焦点及按钮交互。
- 保留三套设计语言的间距 Token。FramePadding 为左右 UniformlyPaddingXL、上下 UniformlyPaddingLG 的两倍，StatusImageMargin 下距和 ExtraMargin 上距取 UniformlyPaddingLG。外框可通过 Padding 调整，使用 ResultIconStyle 和 ResultExtraStyle 覆盖对应间距，不增加同义控件属性。其余标题、副标题和正文模板继续独立。

**版本与证据。** 两版原有属性签名基本一致。v6.3.5 由代码给命名 SVG 部件写图源，782406455 的两个内部模板绑定修正了离树换图和旧内容释放，但外部直接复制绑定均抛 FieldAccessException。外部 net10.0 编译 AXAML、Avalonia 12.2.1 Headless 和 Ant Design 默认主题实测，左右／上下留白从 48／32 改为 32／48 DIP，图下及操作区上间距从 16 改为 24。Extra=null 占位 16 → 0，仅提供可生成按钮的模板 48 → 0。当前版隐藏按钮和空面板仍占 24，空白文本占 40。临时呈现器使空操作区占位归零，有效模板单独显示时占 56。B 的页面图片宽度 86，实例覆盖为 61，页面改为 90 后清除实例值恢复 90。C 的按状态动态资源随替换生效，双部件默认主题原型可通过外部模板恢复 404 插图。参照本地 /Users/chinboy/Projects/ReferenceProjects 下 Avalonia 12.2.1（f82550b9cd）的 ContentPresenter、DataTemplateExtensions 及 ant-design（dfe2d557a8）的 components/result。原型分别验证机制，未实施 B+C 整合、正式验收或提交，临时工程已清理。

### 238 Empty 默认插图与图源优先级

**已确认 B，已实施、已验证，已提交。** A 严格互斥要求应用协调样式与实例、多个绑定的赋值顺序。B 用固定优先级自动回退，独立开关控制整个图片区域。C 可强制选择任意来源，但会增加六值枚举和模式配置。采用 B，不增加 ImageMode。说明文字留白和两个图像部件的样式入口留给 239。

**最终签名。** 在 [AbstractEmpty](../../../src/AtomUI.Controls/Empty/AbstractEmpty.cs) 上保留各图源及数据模板职责，ImagePath 更名为 SvgPath，ImageSource 更名为 SvgMarkup，新增 IsImageVisible。均为可读写 StyledProperty，公开静态只读注册字段分别为下列类型对应的 `StyledProperty<T>`，字段名为属性名加 Property，注册名与 CLR 包装器一致。默认单向绑定，支持样式和数据绑定。所有使用处同步更名，不保留旧名别名。

```csharp
public PresetEmptyImage? PresetImage { get; set; }
public string? SvgPath { get; set; }
public string? SvgMarkup { get; set; }
public object? Image { get; set; }
public IDataTemplate? ImageTemplate { get; set; }
public bool IsImageVisible { get; set; }
```

- [桌面 Empty](../../../src/AtomUI.Desktop.Controls/Empty/Empty.cs) 继续以元数据提供 PresetEmptyImage.Default，保留 Simple 和 Default 两种预设。共享基类不强加桌面默认插图。SizeType 默认 Middle，已有列表等宿主的小号 Simple 与 DataGrid 的中号 Simple 保留。SvgPath、SvgMarkup、Image、ImageTemplate 默认 null，IsImageVisible 默认 true。保留 Title、TitleTemplate 及其注册和派生模板能力。
- IsImageVisible=false 时隐藏整个图片区域，保留所有原始输入及绑定，期间的数据变化不丢失，恢复时解析最新配置。true 时，依次选择非空 Image、非空白 SvgMarkup（内联 SVG）、非空白 SvgPath（SVG 文件或资源 URI）、非空 PresetImage，无来源时收起。Image 接受控件或数据，ImageTemplate 只负责呈现非空 Image，单独配置模板不构成图源。
- 每个属性先按 Avalonia 优先级获取有效值，再按上述跨属性顺序确定唯一图源。多个来源共存不抛互斥异常，不按赋值先后决胜，不清除其他属性，不把有效结果写回配置或 ViewModel。高优先级输入清空时自动回退。显式赋值或绑定 PresetImage=null 仅取消预设，仍可显示自定义来源。ClearValue 移除局部覆盖后恢复有效样式或类型默认值。两种 SVG 字符串的空串和纯空白按无输入解析，保留原始值。非空的无效路径或标记保留明确错误诊断，低优先级未命中来源不得提前加载。
- 继续复用 [默认模板](../../../src/AtomUI.Desktop.Controls/Empty/Themes/EmptyTheme.axaml) 的 PART_SvgImage 与 ImageContent，每次只呈现一个有效来源。按渲染器要求有序切换 Path、Source，清理非活动输出和旧订阅。保留预设色板、主题作用域、颜色未齐时保留上一有效帧及有界缓存的能力，显式无图时及时清空。离树更新、同模板重挂或重套后按当前输入恢复，不保留过期部件。

**版本与证据。** v6.3.5 桌面默认无图，冲突抛 ApplicationException。782406455 默认 Default，显式冲突改抛 InvalidOperationException。外部编译 AXAML、net10.0、Avalonia 12.2.1 Headless 实测，样式给 Simple 再传自定义图、文件与内联 SVG 短暂并存均触发冲突。已有 Image 时显式再写同值 Default，当前版可能重套模板时才抛异常。空白标记、空路径分别触发 XmlException、FileNotFoundException。临时解析层驱动真实 Empty 验证 B、C 的保留输入、反向赋值、隐藏时更新、恢复样式及重挂。B 在四种来源并存时选中自定义内容，逐层清空恢复最新备用来源，未触碰低优先级的不存在文件。参考本地 /Users/chinboy/Projects/ReferenceProjects 下 Avalonia 12.2.1（f82550b9cd）的 ValueStore、ContentPresenter 和 ant-design（dfe2d557a8）的 components/empty。临时工程已清理，尚未实施、正式验收或提交。

### 239 Empty 说明文字留白与两种图像的样式入口

**已确认 B，已实施、已验证，已提交。** A 依赖空字符串表达保留空行，C 要求调用方提供文本控件。B 在 [AbstractEmpty](../../../src/AtomUI.Controls/Empty/AbstractEmpty.cs) 增加独立占位配置，保留对象内容能力和统一的图片语义入口。与 218、237 的默认空白规则及 238 的图片显隐规则协调。

**最终签名。** 三项均为支持样式和数据绑定的可读写 StyledProperty，注册名与 CLR 包装器一致，默认单向绑定。新增 IsDescriptionSpaceReserved 及注册字段，保留其余签名。不新增公开 EffectiveDescription。

```csharp
public static readonly StyledProperty<object?> DescriptionProperty;
public static readonly StyledProperty<bool> IsDescriptionVisibleProperty;
public static readonly StyledProperty<bool> IsDescriptionSpaceReservedProperty;

public object? Description { get; set; }
public bool IsDescriptionVisible { get; set; }
public bool IsDescriptionSpaceReserved { get; set; }
```

- Description 基类默认 null，桌面未设置时由主题提供本地化 NoData。显式 null（含绑定结果）视为空，ClearValue 恢复当前生效的样式或本地化默认值。IsDescriptionVisible 默认 true，false 优先级最高，收起说明及其间距，保留内容和绑定，恢复时使用最新值。
- 允许显示时，null、空字符串及纯空白（含换行）默认不占位。IsDescriptionSpaceReserved 默认 false，true 时仅将上述输入呈现为一个标准空文本行，不按空白字符数或换行数增加高度。有效字符串保留原文、允许正常换行，控件或其他数据照常呈现。保留行不固定有效内容高度。所有显示处理均由框架承担，不写回 Description、绑定源或其他配置。
- [默认主题](../../../src/AtomUI.Desktop.Controls/Empty/Themes/EmptyTheme.axaml) 依据 238 的有效图像状态提供间距，隐藏或无图时说明默认上边距为零。各设计语言用相应排版 Token 提供一致的默认说明行高，使占位行与单行文案对齐，允许 EmptyDescriptionStyle 覆盖。实验值 24 DIP 不作为硬编码常量。
- 保留 [EmptyImageStyle](../../../src/AtomUI.Desktop.Controls/Empty/Empty.SemanticParts.cs)（Control、Multiple），同时命中 SVG 与自定义内容呈现器，最多显示一个。不新增 EmptySvgImageStyle 或 EmptyImageContentStyle。保留 EmptyDescriptionStyle 和 EmptyFooterStyle（均为 ContentPresenter、Single）。通用设置在专用样式中声明，差异设置可在该样式内分别用 `^:is(Svg)` 和 `^:is(ContentPresenter)`，避免公共层和分类层重复设置同一属性。不依赖内部节点名，不通过代码补设部件样式。

**证据及边界。** v6.3.5 的 null 保留空行且图片样式仅命中 SVG。782406455 通过 ContentPresenter 的 :empty 收起 null，空串和纯空白仍参与排版，图片样式已覆盖两个节点。参考 Avalonia 12.2.1 的 ContentPresenter、[WPF Visibility](https://learn.microsoft.com/en-us/dotnet/api/system.windows.visibility?view=windowsdesktop-10.0) 和 [Ant Design Empty](https://ant.design/components/empty/)。外部编译 AXAML、Headless + Skia、Ant Design、中号、字号 16 实测，当前版 null、空串及仅含空格和换行的说明高度分别为 0、28、47 DIP。B 临时派生原型保留原始绑定值，占位开启后三者均为 28 DIP。自然行高下中文说明为 31 DIP，专用样式设置 LineHeight 为 24 后空行、中英文单行均为 32 DIP（含 8 DIP 间距），有效两行为 56 DIP。关闭显示为 0，恢复显示、清除覆盖及切换语言正常。统一图片高度 48，分类透明度分别为 0.68、0.93，切换来源仍命中。公共层也设置透明度时观察到公共值生效。临时工程已清理，产品尚未实施、验收或提交。

### 240 MarqueeLabel 速度、间距及播放更新的派生类约定

**已确认 C，已实施、已验证，已提交。** A 固定间距，B 采用 RelativeScalar 支持任意比例，C 选用 double 自动间距并允许显式覆盖。C 兼顾窄栏、宽栏和普通数值绑定。219 已确认的 Alert 单个跑马灯标题和专用样式契约不变，旧示例中的速度数值仅用于验证样式命中。

**最终签名。** [AbstractMarqueeLabel](../../../src/AtomUI.Controls/MarqueeLabel/AbstractMarqueeLabel.cs) 继续提供五项可读写 StyledProperty，默认单向绑定，注册名与 CLR 属性一致，公开静态只读注册字段为对应的 `StyledProperty<T>`，名称为属性名加 Property。[MarqueeLabel](../../../src/AtomUI.Desktop.Controls/MarqueeLabel/MarqueeLabel.cs) 直接继承。MoveSpeed 改为 ScrollSpeed，CycleSpace 改为 RepeatSpacing，两者不保留旧名别名。

```csharp
public double ScrollSpeed { get; set; }
public double RepeatSpacing { get; set; }
public TimeSpan StartDelay { get; set; }
public bool IsPausedOnPointerOver { get; set; }
public bool IsMotionEnabled { get; set; }
```

- ScrollSpeed 默认 37.5，单位 DIP/s，直接表示实际滚动速度。取消旧值除以 4 的换算。非正或非有限值暂停，恢复有效值后按播放条件继续。周期距离为实际排版宽度加有效间距，时长按距离除以速度计算，保留最短周期 4 ms 和无法表示周期时停播的保护。
- RepeatSpacing 表示一份文字末尾与下一份开头之间的距离。默认 double.NaN 为自动，按 `Math.Min(maxAutoRepeatSpacing, contentWidth * 0.25)` 计算。contentWidth 取最终排列后扣除有效 Padding 的可用宽度，随布局和主题更新。显式有限非负值为固定 DIP 距离，零表示无间距，不受自动上限限制，允许超宽间距。负数及正负无穷按零处理。保留原始属性和绑定，不回写计算结果。ClearValue 按 Avalonia 优先级恢复样式或默认配置。
- [设计 Token](../../../src/AtomUI.Desktop.Controls/MarqueeLabel/MarqueeLabelToken.cs) 的 DefaultSpeed 改为 ScrollSpeed，CycleSpace 的默认距离职责改为 MaxAutoRepeatSpacing。Ant Design、PrimeNG、Shadcn 初始速度 37.5，自动间距上限 32 DIP。由 [ControlTheme](../../../src/AtomUI.Desktop.Controls/MarqueeLabel/Themes/MarqueeLabelTheme.axaml) 提供默认速度和内部上限，保持外部样式、局部值及绑定优先。固定间距用 RepeatSpacing 显式指定。同步生成注册、资源键及各使用处。
- StartDelay 默认 TimeSpan.Zero，用于每次开始或恢复，非正值立即开始。等待时改变延时按新值重计，播放中改变不打断当前播放。IsPausedOnPointerOver 默认 true，悬停时暂停。IsMotionEnabled 默认 true，保持独立于全局过渡动效配置。隐藏、离屏、宿主失活或实例禁用动效均停止推进并取消等待，桌面恢复后从原位置继续，暂停时间不算入位移。
- 只播放最终排列后可见且溢出的单行文字。换行、多行、折叠、含行内控件或无可用空间时正常排版。桌面变速不跳动，调整间距按新周期折回偏移。替换 Text、解除溢出或卸载归零。只允许一个等待计时器或一个活动播放任务，停止后旧帧不能推进新播放，卸载释放计时器、监听和引用。内部合成器使用相同速度与有效间距，保持既有内部后端适用边界。
- ApplyTemplate 继续允许重写。MeasureOverride 保留正常测量，ArrangeOverride 以最终文本排版更新播放，OnPropertyChanged 处理配置及文字，RenderTextLayout 负责绘制，挂载重新确认布局，卸载清理。派生重写相应成员时必须调用基类。复用桌面主题的派生类可令 StyleKeyOverride 返回 typeof(MarqueeLabel)。不公开或提升 UpdatePlayback、StartPlayback、StopPlayback 等内部操作。

**版本与证据。** v6.3.5 在测量时更新动画、密封 ApplyTemplate，挂载时以模板优先级绑定 Token。782406455 改为排列后更新和桌面帧回调、主题 Setter，保留旧速度换算与桌面 200 DIP 间距。外部编译 AXAML、Avalonia 12.2.1 Headless + Skia 实测，普通样式 380 / 53 在两版分别得到 150 / 200 和 380 / 53。180 DIP 宽度下当前版 314 个采样帧中 30 帧全空白，C 原型 328 帧中 0 帧全空白。内容宽度 80、96、180、360 时 C 间距为 20、24、32、32 DIP。验证了 double 绑定、自动与显式切换、暂停、变速、等待重设、卸载及 AlertTitleStyle 撤销和标题复用。原型通过现有播放后端验证，未改正式注册及 Token。参考 Avalonia 12.2.1 的 TextBlock、[Compose MarqueeSpacing](https://developer.android.com/reference/kotlin/androidx/compose/foundation/MarqueeSpacing) 和 [Flutter marquee](https://pub.dev/documentation/marquee/latest/marquee/Marquee/velocity.html)。临时工程已清理，产品未实施、验收或提交。

### 241 Masonry 合并通知与最终布局快照

**已确认 B，已实施、已验证，已提交。** A 只增强事件，需要应用在布局前订阅并维护缓存。B 保留合并通知，允许随时按需查询已完成且仍然有效的排列。C 的可绑定 ItemLayouts 属性需要维护最近发布的状态，可能滞后于已完成的排列。本项采用 B，不增加只读布局属性、业务 Key、独立快照类型或布局管理器。

**最终签名。** [Masonry](../../../src/AtomUI.Desktop.Controls/Masonry/Masonry.cs) 保留 CLR 事件，增加主动查询方法。[MasonryLayoutChangedEventArgs](../../../src/AtomUI.Desktop.Controls/Masonry/MasonryLayoutChangedEventArgs.cs) 保留 `public IReadOnlyList<MasonryItemLayout> Items { get; }` 及现有构造入口。MasonryItemLayout 保留 readonly record struct、原有成员及构造能力，增加 Item。下列前两项声明在 Masonry 上。

```csharp
public event EventHandler<MasonryLayoutChangedEventArgs>? LayoutChanged;
public IReadOnlyList<MasonryItemLayout>? GetLayoutSnapshot();

public readonly record struct MasonryItemLayout
{
    public object? Item { get; init; }
    public Control Element { get; init; }
    public int Index { get; init; }
    public int Column { get; init; }
    public bool IsFullSpan { get; init; }
}
```

- 事件及查询均按子项顺序提供完整只读快照。Item 捕获本次布局对应的原始数据项（允许 null），直接放置控件时为控件自身。Element 为实际容器。Index 是本次布局中的零基索引。Column 是零基有效列号，隐藏项为 -1，可见整行项为 0 且 IsFullSpan 为 true。快照固定记录值和引用，不深复制业务对象。集合换序、清空、容器重用或后续布局不得改写旧记录。不能事后借助可变 DataContext 或当前索引还原过去的 Item。
- GetLayoutSnapshot() 在布局尚未完成、已失效或卸载时返回 null，已完成有效空布局时返回空集合。可读取已完成但尚未派发的最新排列，不强制测量、排列或生成容器。查询不触发或消费通知，不改变事件去重基准。不要求提前订阅。通过 [MasonryPanel](../../../src/AtomUI.Desktop.Controls/Masonry/MasonryPanel.cs) 的内部协作读取已提交的排列，不使用反射，不暴露面板，不将测量临时结果当成有效排列。无订阅、无查询时保持免构建公开快照的路径。
- LayoutChanged 在布局完成后合并派发。容器或数据项身份、顺序、有效列或整行状态改变时通知，仅尺寸、坐标、间距、列数变化而最终分配不变时静默。派发前重新核对排列有效性和最新结果，往返至上次已发布状态时不通知。初始空布局不通知，非空清空后发布空快照。订阅本身不重放。进入回调前捕获本轮数据，所有处理器接收同一结果。回调引起的新布局进入下一轮，卸载或更换模板取消旧面板待处理通知并清理引用。

**版本与证据。** v6.3.5 同列替换和换序漏报，连续追加、整行状态往返分别发两次，卸载后仍可能派发。782406455 两种同列变化各一次，连续追加一次，往返与卸载均零次。参考 Avalonia 12.2.1 的 ItemsControl、PanelContainerGenerator、[Ant Design Masonry](https://ant.design/components/masonry/) 和 [WinUI 按需查询](https://learn.microsoft.com/windows/windows-app-sdk/api/winrt/microsoft.ui.xaml.controls.itemsrepeater.trygetelement)。双版本编译 AXAML、Headless + Skia 实测，首个处理器把 X 换成 Y 后，下一处理器按当前索引读到 Y，临时快照仍保留 X，下一轮收到 Y。B 原型只读检查真实面板排列，追加进入排列前查询为 null，依次完成两次排列时可读 4、5 项，事件只派发最终 5 项。C 绑定在派发前仍为 3 项。按 Gallery 的四列和 15 项高度验证追加两项、写回两项后没有重复通知。临时工程已清理，产品未实施、验收或提交。

### 242 Calendar 时间保留与农历选择事件

**已确认 C，已实施、已验证，已提交。** A 将 DateTime 归一到零点，直接双向绑定日程会丢失时间。B 用 DateOnly 表达日期，完整时间绑定需额外转换。C 保留 DateTime 并由框架组合日期与原时间。无新增模式开关，无重复的日期属性。布局、周号及节日显示另见 243。

**最终签名。** [Calendar](../../../src/AtomUI.Desktop.Controls/Calendar/Calendar.cs) 保留以下成员，[LunarCalendar](../../../src/AtomUI.Desktop.Controls/Calendar/LunarCalendar.cs) 继承同一 Value 注册和事件，保留只读的 `LunarCalendarDateInfo SelectedLunarDateInfo` 及其 DirectProperty 和 `public static CalendarDateRange SupportedRange { get; }`。[事件参数](../../../src/AtomUI.Desktop.Controls/Calendar/CalendarEventArgs.cs) 的 OldValue、NewValue、Value 和 [CalendarHeaderContext](../../../src/AtomUI.Desktop.Controls/Calendar/CalendarHeaderContext.cs) 的 Value 继续使用 DateTime，保留 Mode 和 Source。

```csharp
public static readonly StyledProperty<DateTime> ValueProperty;
public DateTime Value { get; set; }
public event EventHandler<CalendarPanelChangedEventArgs>? PanelChanged;
public event EventHandler<CalendarValueChangedEventArgs>? ValueChanged;
public event EventHandler<CalendarSelectedEventArgs>? Selected;
```

- Value 默认 TwoWay。创建实例时取 DateTime.Today，未设置时首次挂载保持该实例默认值。ClearValue 后恢复当前有效样式或实例默认日期。卸载重挂保持有效选择，不用静态初始化的日期作所有实例的默认值。尊重样式、局部值和数据绑定优先级。
- 外部赋值或绑定接受完整 DateTime。用户在日期格、月格、默认年月选择器、导航及自定义表头 ChangeValueCommand 选择时，只提交目标年月日，保留原 Value 的 TimeOfDay（含全部 ticks）与 Kind，不做时区换算。月、年切换保留原日并按目标月末收窄。自定义表头的 DateTime 参数仅提供日期，不用其中的时间覆盖原时间。提交用 SetCurrentValue 保留绑定。仅外部时间变化时更新完整 Value 和表头上下文，不派发用户选择事件。沿用 .NET DateTime 相等语义，不保证只改变 Kind 产生属性通知。
- 日历排版、日期格、禁用判断、ValidRange、范围条及农历投影使用日期部分。保留现有选择约束职责，区分普通面板和自定义表头命令。LunarCalendar.SupportedRange 仍为 1900-01-01 至 2100-12-31（含两个完整日）。外部输入越界只限制其日期，保留该输入的时间和 Kind。用户越界选择则沿用原 Value 的时间和 Kind。SelectedLunarDateInfo.SolarDate 仍为公历日期，按最终 Value.Date 更新。仅对控件有效值做范围约束，不依赖绑定将外部越界输入强制改写为边界值。
- 用户提交后读取最终 Value，同步农历信息，再依次按条件派发 PanelChanged、ValueChanged、Selected。各事件参数报告同一轮最终提交值，ValueChanged 提供提交前后的完整值，Selected 保留 CalendarSelectSource。月视图跨月或跨年、年视图跨年时先报 PanelChanged。实际值改变才报 ValueChanged。每次有效用户选择均报 Selected，重选同日或越界后仍落回原日仅报 Selected。用户单独切换 Mode 只报 PanelChanged，重复相同模式无事件。程序、绑定、样式、默认值恢复和内部表头同步均不得冒充用户操作。
- 同步修复两处实现缺陷。避免属性重算将未绑定农历值还原至 1900 年或 ClearValue 令普通日历退至 0001 年。隔离 [CalendarHeader](../../../src/AtomUI.Desktop.Controls/Calendar/Internal/CalendarHeader.cs) 的列表重建、选中项、模式及延迟同步与真实用户输入，避免回调重入、旧年月组合和重复事件。同步默认和自定义表头、两种呈现适配器与 [日期面板宿主](../../../src/AtomUI.Desktop.Controls/Calendar/Calendar.DatePanelHost.cs) 的完整值和日期投影边界。

**版本与证据。** v6.3.5 与 782406455 原本都丢弃时间，旧版先通知零点再通知原时间，当前版在 Coerce 阶段统一处理。旧版农历越界事件报告请求值，当前版改为提交后回读。外部编译 AXAML、Avalonia 12.2.1 Headless + Skia 实测，当前版重选当天未改 VM，改选次日将 15:30:42 UTC 写成零点 Unspecified。已在上限请求 2110 年仅报 Selected(2100-12-31)，请求 1800 年三个事件均报告 1900-01-01。两版无绑定农历挂载和重挂都曾回到 1900 年，ClearValue 后普通日历退至 0001 年。当前默认表头一次跨年 VM 更新误报两次 Selected，自定义表头零次。临时回退值试验改善初始值及重挂，默认表头撤销样式仍需修正。C 临时适配层通过实际日期格点击、表头命令和双向绑定验证 UTC、Local、Unspecified、时间单独更新、越界、重选及闰日，保留至 23:59:59.9999999。B 同类型绑定与字面量成功，直接绑定 DateTime 未正确同步。参考本地 Avalonia 12.2.1、Qt QDateTimeEdit::setDate、[DateOnly.ToDateTime](https://learn.microsoft.com/en-us/dotnet/api/system.dateonly.todatetime?view=net-10.0) 及 [DateTime.Equals](https://learn.microsoft.com/en-us/dotnet/api/system.datetime.equals?view=net-10.0)。临时工程已清理，正式控件未实施、验收或提交。

### 243 Calendar 布局、周号和农历显示

**复议后最终确认 C，已实施、已验证，已提交。** A 由 Provider 提供无名称数据，B 单独绑定数据启用与名称可见，C 以一个枚举表达完整策略。用户复议 B、C 后选择 C。单个模式可以直接发现全部选项，也避免两个属性依次更新时观察到中间组合。只提供 Disabled、MarkerOnly、NameAndMarker，不增加讨论过的 NameOnly 或 B 的 IsHolidayDataEnabled、IsHolidayNameVisible。

**最终签名。** 下列可写属性均为 StyledProperty，公开静态只读注册字段为对应的 `StyledProperty<T>`，字段名为属性名加 Property，注册名和 CLR 名一致，默认单向绑定。同步更名引用，不保留旧名别名。

```csharp
// Calendar
public DateViewerPresentation Presentation { get; set; }
public bool IsWeekNumberColumnVisible { get; set; }

// LunarCalendar
public bool IsSolarTermVisible { get; set; }
public bool IsTraditionalFestivalVisible { get; set; }
public bool IsWeekendHighlightEnabled { get; set; }
public LunarCalendarHolidayDisplayMode HolidayDisplayMode { get; set; }
public ILunarCalendarHolidayProvider? HolidayProvider { get; set; }
public void RefreshHolidayData();

public enum LunarCalendarHolidayDisplayMode
{
    Disabled,
    MarkerOnly,
    NameAndMarker
}
```

- [Calendar](../../../src/AtomUI.Desktop.Controls/Calendar/Calendar.cs) 的 IsFullScreen 改为 Presentation，复用 [DateViewerPresentation](../../../src/AtomUI.Desktop.Controls/DateViewer/DateViewerEnums.cs) 与 DateViewer.PresentationProperty 的 AddOwner。Calendar 及派生 LunarCalendar 显式默认 Content，DateViewer 仍为 Compact。Mode 决定月或年，Presentation 独立控制表头尺寸、单元格、内容高度及布局。仅 Content 月视图且有数据时显示 RangeBars，其他模式隐藏并保留数据。撤销局部值恢复有效样式或默认配置。
- IsShowWeek 更名为 IsWeekNumberColumnVisible，默认 false。与 227 名称一致，Calendar 没有整周选择模式，使用独立的 bool，不引入三态。仅月视图日期网格按配置显示周号列。年视图不显示也不覆盖原配置，切回月视图按最新值恢复。样式状态跟随实际显示。沿用当前文化的周首及周号规则，周号激活提交可用行首日期，来源为 Date，禁用行首不能提交，键盘日期焦点跳过周号。显示切换本身不改变选择。
- [LunarCalendar](../../../src/AtomUI.Desktop.Controls/Calendar/LunarCalendar.cs) 的 IsShowSolarTerms、IsShowTraditionalFestivals、IsHighlightWeekends 分别改为 IsSolarTermVisible、IsTraditionalFestivalVisible、IsWeekendHighlightEnabled，均默认 true。IsShowHolidays 改为 HolidayDisplayMode，显式默认 NameAndMarker。保留 HolidayProvider（默认 null）及 RefreshHolidayData()。
- Disabled 停止查询并清除有效假期、标记和调休判定，不清除已配置的 Provider 或绑定。MarkerOnly 保留假期与调休数据、标记及补班规则，仅跳过假期或调休名称。NameAndMarker 同时启用有效名称和标记。Provider 为 null 时无外部假期数据，仍可显示传统节日、节气和农历日期。临时绑定 null 后恢复 Provider 可以保留显示模式。直接赋 Disabled 则替换原模式，不另记历史模式。实例绑定按 Avalonia 优先级覆盖同属性的样式，条件样式可统一控制模式。
- 日期格第二行按启用且非空白的假期或调休名称、首个已启用的传统节日、已启用的节气、农历日名回退。名称纯空白时仍保留标记。MarkerOnly 不抹除 [LunarCalendarCellContext.Holiday](../../../src/AtomUI.Desktop.Controls/Calendar/LunarCalendarCellContext.cs) 及原始名称，SecondaryText、SecondaryContentKind 和默认无障碍名称按实际呈现同步。调休工作日排除周末高亮，关闭高亮不改变 IsWeekend。年视图保留农历月范围，支持范围外无农历附文。
- 分离 [数据缓存与文字呈现](../../../src/AtomUI.Desktop.Controls/Calendar/Internal/LunarCalendarPresentationAdapter.cs)。仅在月视图有受支持日期、模式启用且 Provider 非空时查询。保留可见日期区间与 SupportedRange 的交集、忽略范围外条目、同日最后一项生效及现有错误诊断。仅切换名称、节气、传统节日和周末高亮不重新查询。有效区间、语言、Provider 变化或主动刷新时按需重取，停用期间不查，恢复按当前配置取数。卸载释放缓存，重挂重建。遵守 242，显示配置变化不得改写完整 Value、绑定或产生用户选择事件。

**证据及边界。** v6.3.5 的 Fullscreen、ShowWeek、ShowSolarTerms、ShowTraditionalFestivals、ShowHolidays、HighlightWeekends 在 782406455 加 Is 前缀并调整拼写，两版均有纯显示切换重复查询、纯空白遮挡低优先级文案的行为。外部编译 AXAML、Avalonia 12.2.1 Headless + Skia、2024 年 2 月 Gallery 数据实测，两版月视图 42 个日期格、可选 6 个周号，年视图 12 个月份格。临时派生及上下文适配原型验证 Compact、范围条恢复、周号启用与禁用、共享属性元数据、样式优先级、绑定 null 恢复及数据缓存。MarkerOnly 下模板同时读到原名“春节假期”和回退文字“春节”，补班周日仍按工作日处理。两组各 12 次下拉框切换最终状态与查询次数一致，C 每次仅一次模式属性通知，B 观察到中间组合，未据此判定画面闪烁。参考 [Avalonia 属性优先级](https://docs.avaloniaui.net/docs/properties/value-precedence)、[Ant Design Calendar](https://ant.design/components/calendar/) 及 [.NET 枚举设计](https://learn.microsoft.com/en-us/dotnet/standard/design-guidelines/enum)。临时工程已清理，正式产品未实施、验收或提交。

### 244 Drawer 嵌套推移、遮罩关闭与宿主切换

**已确认 B，已实施、已验证，已提交。** A 由实际命中遮罩的所属层关闭整个分支，C 引入共享遮罩及跨层转发。B 由框架跟踪活动层，只允许当前活动层响应自己的遮罩。应用无需手动协调父子遮罩开关，不增加 DrawerMaskMode、共享遮罩、IsPushEnabled 或管理器。

**最终签名。** [Drawer](../../../src/AtomUI.Desktop.Controls/Drawer/Drawer.cs) 的 PushOffsetPercent 改为 Dimension 类型的 PushDistance，IsShowMask、IsShowCloseButton、IsCloseOnMaskClick 分别改为 IsMaskVisible、IsCloseButtonVisible、IsMaskDismissEnabled。同步更名引用，不保留旧名别名。下列可读写属性均有公开静态只读注册字段 `StyledProperty<T>`，字段名为属性名加 Property，注册名与 CLR 名一致。IsOpen 默认 TwoWay，其余配置默认单向绑定。保留 Opened、Closed、CrossRootsChanged 及 GetCrossRoots() 的职责。

```csharp
public bool IsOpen { get; set; }
public Control? OpenOn { get; set; }
public DrawerPlacement Placement { get; set; }
public Dimension DialogSize { get; set; }
public Dimension PushDistance { get; set; }
public bool IsMaskVisible { get; set; }
public bool IsCloseButtonVisible { get; set; }
public bool IsMaskDismissEnabled { get; set; }
public bool IsPinnedOpen { get; set; }
public bool IsDragToCloseEnabled { get; set; }
```

- IsOpen 默认 false，Placement 默认 Right，DialogSize 继续支持主题预设、固定尺寸和按宿主可见区域计算的百分比。被推移的父 Drawer 配置 PushDistance，[DrawerToken](../../../src/AtomUI.Desktop.Controls/Drawer/DrawerToken.cs) 与三套设计语言同步改为 Dimension，默认 40%。绝对值为非负有限 DIP，百分比为 0%～100%，显式零取消推移。百分比以父面板实际排列后的宽度或高度为基准。Left 向右、Right 向左、Top 向下、Bottom 向上，按物理边计算。方向不同不推移。最后打开且仍有效的直接子级决定推移，关闭后回到前一个子级。逐层计算，孙级不重复推移祖父级。尺寸、方向、距离或宿主改变后按最新状态重算。保留子级局部 DataContext 和绑定，未覆盖时随父级继承。
- IsMaskVisible、IsCloseButtonVisible、IsMaskDismissEnabled 均默认 true。关闭遮罩显示时自身不拦截面板外输入，可操作实际命中的下层内容。关闭遮罩响应时仍保留可见遮罩的输入阻挡。子级有遮罩时点击只关闭该活动子级。子级没有独立遮罩时，祖先遮罩仍阻挡背景但不关闭任何一层，不向子级转发。子级关闭后按当前配置恢复前一活动层。需要透明但仍拦截输入时，可在 AXAML 中通过专用 DrawerMaskStyle 设置 Transparent，区别于隐藏遮罩。
- [遮罩手势](../../../src/AtomUI.Desktop.Controls/Drawer/DrawerContainer.cs) 要求同一指针左键在同一有效遮罩按下和松开。核对窗口级真实命中、活动层、宿主及当前关闭条件，不能仅靠事件来源、指针捕获或父容器局部命中。捕获丢失、模板或宿主切换、层级或遮罩状态失效时撤销旧手势。IsPinnedOpen、IsDragToCloseEnabled 默认 false，后者仍只对底部手柄生效。禁用或钉住时遮罩、按钮及拖动均不得提交用户关闭。用户关闭不得越过钉住的子级。应用主动将父 IsOpen 设为 false 时，递归关闭全部子级，包括钉住项，保留绑定，避免过期回调和重复通知。
- OpenOn 默认 null 自动解析，嵌套跟随父级，否则采用所在 TopLevel，显式非空目标优先。显式或绑定 null 都恢复自动解析，不沿用上一个宿主尺寸。ClearValue 恢复有效样式或自动解析。有效目标间切换复用容器和内容，保持绑定及开关状态，不重复触发 Opened、Closed。迁移时更新主题资源、装饰层、尺寸订阅和窗口装饰租约，取消旧指针、[拖动](../../../src/AtomUI.Desktop.Controls/Drawer/DrawerContainer.Drag.cs)与旧焦点恢复。目标未挂载时保留打开请求，撤销旧宿主上的面板和输入拦截，仅等待当前目标。关闭、改换目标或卸载要取消旧等待及订阅。目标就绪后只兑现仍然有效的请求。

**版本与证据。** v6.3.5 在嵌套时可能覆盖局部数据、依赖旧尺寸并仅跟踪一个活动子级。782406455 改为按实际尺寸和直接子级顺序更新，增加同指针和落点检查。双版本外部编译 AXAML、Avalonia 12.2.1 Headless + Skia 实测，父宽 260 → 350 时旧版仍推移 104 DIP，当前版为 140 DIP，关闭反向同级后恢复 140 DIP。局部 600 与窗口 940 间切换，50% 尺寸 300 → 470，父子容器复用。当前版仍可从父遮罩按下、在无罩子级松开而误关两层，局部命中父遮罩，窗口命中子面板。钉住无罩子级也可能被父遮罩关闭。切换未挂载宿主后旧面板宽 0、遮罩仍宽 600 且可关闭；显式 null 仍沿用旧宽度。B 临时策略验证阻挡祖先关闭及程序级联。未注册派生类型触发主题注册检查，改用临时附加属性驱动实际 Drawer，96 DIP 跨宿主保持不变，恢复 40% 后为 188 DIP。参考 [Ant Design Drawer](https://ant.design/components/drawer/)、[Avalonia Popup](https://docs.avaloniaui.net/api/avalonia/controls/primitives/popup) 及 [React Aria useOverlay](https://reactspectrum.blob.core.windows.net/reactspectrum/1be42201139c3c6c5c4fc1f9ea955e4700369452/docs/react-aria/useOverlay.html)。临时工程已清理，正式输入路由和宿主管理尚未实施、验收或提交。

### 245 SplitView 方向切换、焦点与轻触关闭

**已确认 C，已实施、已验证，已提交。** A 由应用通过 PaneClosing 取消关闭，不能直接区分关闭来源。B 统一开关无法分别配置外部指针、Escape 与返回。C 在 [SplitView](../../../src/AtomUI.Desktop.Controls/SplitView/SplitView.cs) 上增加一个可组合的关闭策略，保留 Avalonia 原生布局、取消及事件能力，不再增加 B 的 IsLightDismissEnabled。

```csharp
[Flags]
public enum SplitViewPaneDismissTriggers
{
    None = 0,
    PointerOutside = 1,
    Escape = 2,
    Back = 4,
    All = PointerOutside | Escape | Back
}

// SplitView
public static readonly StyledProperty<SplitViewPaneDismissTriggers> PaneDismissTriggersProperty;
public SplitViewPaneDismissTriggers PaneDismissTriggers { get; set; }
```

- PaneDismissTriggers 默认 All，默认单向绑定，可通过样式、局部值和绑定动态配置，清除局部值回退到有效样式或默认值。None 禁止全部自动关闭，`Escape, Back` 保留键盘及系统返回，禁止外部指针关闭。仅 Overlay 和 CompactOverlay 展开时生效，Inline 和 CompactInline 不自动关闭。程序主动开合不受此配置限制。关闭来源被禁用时不进入 PaneClosing。UseLightDismissOverlayMode 继续只控制背景变暗，透明层仍阻挡底层内容输入，不因禁用关闭而穿透。
- 保留继承的 IsPaneOpen、PanePlacement、DisplayMode、OpenPaneLength、CompactPaneLength、UseLightDismissOverlayMode 及四个自有动效属性。在 AtomUI SplitView 上覆盖 IsPaneOpenProperty 元数据，默认 TwoWay、初始 false，不用 new 隐藏成员，不改变原生控件或显式绑定模式。状态提交保留绑定。相同有效值回写不重复触发开合。保留可取消的 PaneOpening、PaneClosing 及成功提交后的 PaneOpened、PaneClosed 路由事件，后两者表示逻辑状态已提交，不等待动画结束。
- 用户关闭被取消时保持有效打开状态和原有绑定源，不发 PaneClosed。应用先写 VM 再被事件否决时，保留对控件状态的否决权，不承诺回滚已完成的业务写入。需要源端一致的主动操作应在 VM 提交前校验。不得伪造属性变化、临时开关面板或破坏绑定来强制同步。
- 仅同一主指针在面板外有效按下和松开才可触发 PointerOutside，右键、跨区松开、捕获丢失均不关闭。核对真实落点，保留面板内交互和弹出内容的边界。方向切换复用原面板、内容呈现器和有效焦点，跨轴时清理旧尺寸过渡。保留 [单一模板](../../../src/AtomUI.Desktop.Controls/SplitView/Themes/SplitViewTheme.axaml) 的物理边和内容文字方向、开合独立时长及非正时长立即完成的行为。
- 真正关闭时，焦点仍位于将隐藏区域则优先回到打开前同一宿主中仍有效的目标。目标失效时选择合理可用的焦点，用户已转移焦点则不能抢回。完全折叠区域退出 Tab 导航且不能继续接收文字，紧凑模式保留实际可操作的入口。卸载释放监听，保留模板并展开重挂时恢复一次，避免重复订阅、重放开合事件或残留旧宿主引用。复核 [SplitViewReflectionExtensions](../../../src/AtomUI.Desktop.Controls/SplitView/SplitViewReflectionExtensions.cs) 对匹配版基类的访问，保持单一关闭处理路径。

**证据及边界。** v6.3.5 四套模板切向时更换呈现器并丢失焦点，782406455 单模板换边保持实例和焦点，修复重挂后无法轻触关闭。基线实际通过固定成员反射调用 InvalidateLightDismissSubscription。两版外部编译 AXAML、Avalonia 12.2.1 Headless + Skia 实测，点击透明层默认 OneWay 造成控件关而 VM 开，显式双向可能出现 Closing → Closed → Closing。关闭后向零宽输入框输入仍改变文字，Tab 也能进入。临时派生及输入策略原型验证默认双向、相同值去重、焦点恢复、折叠 Tab 跳过、组合策略及取消。VM 已先写 false 时取消导致控件 true、VM false，TypedBindingExpression 路径调用 UpdateSource 未能回滚。返回键使用路由请求验证。参考 [Avalonia SplitView](https://docs.avaloniaui.net/api/avalonia/controls/splitview)、[Qt Popup](https://doc.qt.io/qt-6/qml-qtquick-controls-popup.html) 及 [焦点恢复指引](https://www.w3.org/WAI/ARIA/apg/patterns/dialog-modal/)。临时工程已清理，产品未实施、验收或提交。

### 246 消息与通知悬停暂停策略与到期时间

**已确认 B，已实施、已验证，已提交。** A 保留一个布尔开关，不能独立选择暂停范围。C 分开配置暂停开关与范围，允许不同来源独立控制，但增加属性及中间组合。B 使用一个枚举完整切换计时策略。沿用 001 至 015 的模型、构造与接口默认实现、关闭请求、引用匹配、进度条和回调决定。

**最终签名。** [WindowMessageManager](../../../src/AtomUI.Desktop.Controls/Message/WindowMessageManager.cs) 和 [WindowNotificationManager](../../../src/AtomUI.Desktop.Controls/Notifications/WindowNotificationManager.cs) 共用以下公开枚举，各自提供同名的公开注册字段及可读写属性。默认 Auto，默认单向绑定，支持样式、局部值、动态绑定与清除覆盖。移除 IsPauseOnHover 及其注册字段，不保留旧名别名，不增加单独的暂停开关或范围属性。

```csharp
public enum FeedbackHoverPauseMode
{
    Auto,
    None,
    HoveredCard,
    AllCards
}

// WindowMessageManager、WindowNotificationManager
public static readonly StyledProperty<FeedbackHoverPauseMode> HoverPauseModeProperty;
public FeedbackHoverPauseMode HoverPauseMode { get; set; }
```

- Auto 保留现有策略。IsStackEnabled 为 true 时按 AllCards，未超过折叠阈值也一样。false 时按 HoveredCard。None 表示悬停不暂停计时，堆叠仍可展开。HoveredCard 仅暂停实际悬停的卡片，卡片间隙不暂停。AllCards 在指针位于列表有效命中区（包括间隙）时暂停该管理器内所有活动卡片，包括暂停期间新加入的有限时长项，不跨管理器或窗口。后两种显式范围独立于堆叠配置。
- 指针静止时，切换模式、堆叠开关、布局或卡片集合均需按当前实际命中重新计算暂停范围，清理已失效的单卡和整组状态。StackThreshold 继续只控制折叠，堆叠展开与计时暂停分别管理。首次挂载前和离树时的生命周期暂停独立生效。短暂重挂沿用剩余时间，持续离树按既有生命周期释放。
- 保留 IMessage、INotification 的 `TimeSpan Expiration { get; }`，Message、Notification 的 `public TimeSpan Expiration { get; init; }`。按 009、010 分别沿用通知 4.5 秒、消息 3 秒的默认值。Show 读取一次请求模型，后续不跟踪模型变化。正数表示有效展示总时长，零及负数禁止自动关闭。暂停不消耗时长，恢复只使用剩余量。首次挂载前提交的项从挂载后计时。不把倒计时写回 Expiration，不额外公开倒计时属性。
- 保留 [NotificationCard](../../../src/AtomUI.Desktop.Controls/Notifications/NotificationCard.cs) 的 `public static readonly StyledProperty<TimeSpan?> ExpirationProperty` 和 `public TimeSpan? Expiration { get; set; }`，默认 null。Show 将非正时长映射为无倒计时。托管卡片有效时长改为另一正数时，从新的完整时长重新计时，原来永久的项也应建立计时登记。改为 null、零或负数则取消登记、移除进度条。暂停期间改时长保留暂停，重复同值不重启，已关闭或正在关闭的卡片不重新激活。变更不回写请求对象。独立卡片不自行建立到期计时器。按 014 使用 IsProgressBarEnabled，显隐、重套及进度恢复读取同一调度器的剩余量，不重置到期时间。
- 手动关闭、IsCloseRequested、Close、DestroyAll、MaxItems 淘汰均不受悬停暂停限制。按 005 和 012 的引用匹配规则对接单条关闭。到期只请求一次关闭，关闭完成后只执行一次回调。Dispose 保持直接释放、不执行关闭回调的语义。修正超长 TimeSpan 的截止时间加法溢出，避免 Show 失败后留下已入队的孤立卡片。沿用[共享队列](../../../src/AtomUI.Desktop.Controls/Primitives/FeedbackStack/FeedbackStack.cs)和[单调计时调度器](../../../src/AtomUI.Controls/Feedback/FeedbackLifetimeScheduler.cs)，按需刷新可见进度。

**证据及边界。** v6.3.5 的进度更新会改写卡片 Expiration，指针静止时关闭再开启暂停可能继续到期。782406455 保留总时长并修复静止指针重算，但托管卡片更改时长只更新进度呈现。外部编译 AXAML、Avalonia 12.2.1 Headless + Skia 双版本实测，1500 ms 通知在约 500 ms 后旧版读到 1005 ms，当前仍为 1500 ms。当前改卡片为 100 ms 仍在原定约 1500 ms 关闭；改 null 仍到期，永久项改正数仍不关闭。两个管理器传入 TimeSpan.MaxValue 均溢出并残留卡片。临时策略适配使用实际调度器验证两类管理器的四种范围和间隙命中。悬停期间改为 260 ms，等待 410 ms 后仍剩 260 ms，离开后约 262 ms 关闭。整组暂停中新项保持完整时长。更改时长和进度恢复经适配层验证，超长时长仅验证了按消耗量计算的可行性。参考 [Avalonia INotification](https://docs.avaloniaui.net/api/avalonia/controls/notifications/inotification)、[Ant Design Notification](https://ant.design/components/notification/) 和 [React Hot Toast](https://react-hot-toast.com/docs/use-toaster)。临时工程已清理，正式产品未实施、验收或提交。

### 247 ListView 自定义集合的项类型推断与注册要求

**已确认 C，已实施、已验证，已提交。** A 为集合类型全局注册项类型，无法自然隔离同一种集合在不同业务中的含义。B 在 ListView 上公开 ItemType，不能单独解决业务构造参数和视图独立持有问题。C 在 AtomUI.Controls.Shared 程序集、AtomUI.Controls.Data 命名空间提供两个扩展重载，复用现有 IListCollectionView。普通 ItemsSource 绑定不需要显式创建视图。不增加全局集合映射或 ListView.ItemType 属性，不公开内部实现类。

```csharp
public static class ListCollectionViewExtensions
{
    public static IListCollectionView CreateListCollectionView<TItem>(
        this IEnumerable source,
        Func<TItem>? newItemFactory = null);

    public static IListCollectionView CreateListCollectionView(
        this IEnumerable source,
        IDataMemberAccessorDescriptor descriptor);
}
```

- source 为 System.Collections.IEnumerable。支持 `rows.CreateListCollectionView<Ticket>()`、`rows.CreateListCollectionView(() => new TenantTicket(CurrentTenantId))` 及传入局部描述器。显式项类型或描述器的 DataType 优先，局部工厂和描述器只作用于本视图，不污染全局注册。不同视图可为同一集合类型选择不同项类型与工厂。保留原数据源身份及编辑、排序、分组、分页和选择映射。
- [类型推断](../../../src/AtomUI.Controls.Shared/Data/ListCollectionViews/ListCollectionView.Editing.cs) 保留自动路径。声明的集合元素类型优先于首个实例，首行是派生类时仍按声明的基类处理。多候选歧义不得依赖接口声明顺序。类型不明确时不能盲用首行类型处理整个混合集合，不二次枚举延迟数据源，不恢复 GetInterfaces 扫描。普通展示不要求注册动态成员访问器，[ListView](../../../src/AtomUI.Desktop.Controls/ListView/ListView.cs) 的 IListItemData 契约保持不变。
- 新增记录优先使用显式工厂，再使用适用的生成或注册工厂。动态代码环境保留已有的公开无参构造回退；NativeAOT 通过生成或显式工厂新增，不依赖动态反射。CanAddNew 还必须满足底层集合可写、可调整大小的要求，数组、只读或固定大小集合不能新增。沿用 AddNew、CommitNew、CancelNew 的事务语义。
- [按路径排序](../../../src/AtomUI.Controls.Shared/Data/ListCollectionViews/ListSortDescription.cs) 优先使用局部描述器，再尝试兼容的已注册描述器。新增工厂不替代成员访问器。NativeAOT 缺少访问能力时保留清晰的诊断及显式比较器路径。可控行模型可用 GenerateDataMemberAccessors，不能改动的模型可显式传入描述器。x:DataType 只描述绑定的编译类型。
- 调用者负责主动创建的视图及其 Dispose。ListView 直接复用外部视图，未显式配置时保留其原有视图设置。换源、离树或释放时不得擅自销毁外部视图。普通数据源产生的内部视图仍由框架管理。分组展示时由 ViewModel 持有实际视图进行编辑，不能依赖把展示投影强转回原视图。保留 118 至 123 的既定选择、索引与容器契约。

**版本与证据。** v6.3.5 用 GetInterfaces 扫描 IEnumerable<T>；782406455 改用数组、封闭集合及其基类、枚举器签名和注册描述器匹配，无法判定时仍可能取首个非空记录。两版外部 AXAML、Avalonia 12.2.1 Headless 实测，空非泛型列表无法新增，声明基类的列表可新增基类，未声明类型且首行为派生类的混合集合按 Rank 排序均发生 InvalidCastException。自定义值类型空集合在当前版本注册后可新增。macOS arm64、net10.0 共享数据层 NativeAOT 还复现了调换两个泛型接口声明顺序会改变创建类型。三案通过临时测试桥接既有内部构造能力，实际 ListView 和 NativeAOT 共享层均排序为 9、17、23，验证首行、取消和提交。C 支持不同租户工厂、局部描述器、单次枚举及分组后继续编辑。仅有工厂时未注册的 Rank 路径在 NativeAOT 报错，局部描述器或比较器均排序为 12、21。参见[既有裁剪验证](2026-12-12-list-view-item-type-trimming.md)、[Avalonia ItemsSourceView](https://docs.avaloniaui.net/api/avalonia/controls/itemssourceview) 和 [WPF ListCollectionView](https://learn.microsoft.com/en-us/dotnet/api/system.windows.data.listcollectionview.-ctor?view=windowsdesktop-10.0)。未重新发布 Browser 或完整 Gallery，临时项目及发布产物已清理。产品未实施、验收或提交。

### 248 主题枚举统一公开资源键

**重新设计后确认 B，已实施、已验证，已提交。** 用户明确选择「B，只保留 TokenKey，同步调整 #199」。原先维护稳定编号清单的 B 已撤回。最终 B 将同一控件的自有资源键和 AXAML 参数合并为一种公开枚举，保留统一读写语法。A 的双枚举与额外入口、C 的 Global 命名参数均未采用。同步修订 [199](#199-skeleton-微光开关与渐变资源) 的资源入口及验收，保留全部三支画刷和原微光行为。

- [生成器](../../../src/AtomUI.Generator/DesignToken/ResourceKeyClassWriter.cs) 将全局资源枚举改为 `public enum SharedTokenKey`，每个控件只提供一个 `public enum XxxTokenKey`，取消 SharedTokenKind、各控件 XxxTokenKind 及其兼容别名。保持强类型枚举。DesignTokenKind 继续表达 Seed、Map、Alias 分类，不属于本次资源键合并。保留 XxxTokens.Identity、XxxTokenResourceExtension、SharedTokenResourceExtension、OwnerTokenResourceExtension、ControlTokenAccessor 和 ControlTokenResourceKey 的独立职责，所有涉及旧资源键类型的签名及生成代码同步改用统一键。
- SharedTokenKey 表示真正的全局资源。XxxTokenKey 同时包含该控件自有成员和全部可用全局成员，后者读取、覆盖该控件作用域内的有效全局值，不能泄漏到全局或其他控件。相同名称在不同控件下拥有独立资源身份。自有和全局名称冲突在生成期报错。控件键直接用于 Resources、动态资源及 MarkupExtension，所有访问路径必须归一到同一实际资源键。保留对错误 owner、无效成员和误将全局成员作为自有成员读取的校验。
- 保持统一的编译型 AXAML 位置参数和名称补全，不要求调用者区分 Global 和 Own。错误成员名在编译期失败。保留模板内优先级、局部覆盖、动态更新、移除后恢复当前主题、控件作用域继承、OwnerTokenResource 的宿主解析和 SharedTokenResource 的全局语义。资源查询热路径不引入运行时字符串解析或反射扫描。

```csharp
scope.Resources[SharedTokenKey.ControlHeight] = 40d;
scope.Resources[AvatarTokenKey.ControlHeight] = 36d;
scope.Resources[AvatarTokenKey.ContainerSize] = 48d;
```

```xml
<Border Width="{atom:AvatarTokenResource ContainerSize}"
        Height="{atom:AvatarTokenResource ControlHeight}" />
<x:Double x:Key="{x:Static tokens:AvatarTokenKey.ContainerSize}">48</x:Double>
```

- 编号只在当前生成的 Schema 内有效。允许按当前结构分配，正负编码及存储槽位均属内部实现，不作为跨版本协议，不维护稳定编号、历史保留清单或哈希分配机制。裸整数不是公开资源键。持久化使用控件身份和 Token 名称。历史评审中的旧名复现代码只记录当时行为，实施以本项统一键为准。
- 同步 [Schema 生成](../../../src/AtomUI.Generator/ThemeSchema/GeneratedThemeSchemaWriter.cs)、资源提供器、控件身份与高级作用域构造、启动索引、配置及增量更新、资源指纹、编译分析器、[TypeMap 注册](../../../src/AtomUI.Generator/Registration/RegistrationModelBuilder.cs) 和裁剪触发条件。保持仅引用 Token 或扩展时的正确注册，不要求先创建控件。不得只删除旧枚举而留下不同的装箱键或错误槽位判断。

**证据及边界。** v6.3.5 至 782406455 公开同名自有 Token 有 118 项改号，当前版直接将 AvatarTokenKey.ContainerSize 放入资源字典不能覆盖同名 AXAML 读取。复议排除旧组件兼容性成本。Avalonia 12.2.1 外部 C# 与编译 AXAML 原型中，B 经临时资源提供器桥接验证了直接字典键、模板扩展、错误输入和作用域。主题中的自有值、控件有效全局值和真正全局值分别为 73、54、39，动态修改后为 85、67、39；局部覆盖为 66、44，清除后恢复 85、67。双枚举同名构造重载无法自动分辨候选，实测 AVLN3000。临时工程已清理，正式生成器、完整资源索引、TypeMap、裁剪与 NativeAOT 性能尚未实施或验收。

### 249 抽象基类的构造函数可见性

**已确认 B，已实施、已验证，已提交。** 按第三方能否完整实现该基类划分构造权限。外部组件库应当能从开放的基类实现具体类型，普通应用仍可直接在 C# 和 AXAML 中创建具体控件。A 保留了六个外部只能声明抽象中间类、无法完成具体实现的入口。C 还会将圆弧几何和动画策略纳入受保护契约。两者均未采用。

**保留两版间已发生的调整。** v6.3.5 到 782406455，以下六个无参构造函数从 `public` 变为 `protected`。保留 `AbstractOptionButton()` 和 `AbstractAutoComplete()` 的显式初始化，`AbstractTimeline()`、`InfoPickerInput()`、`AbstractStatistic()`、`BaseTabStrip()` 继续使用编译器生成的受保护构造函数。无需补空构造函数或恢复旧事件订阅。外部具体派生类仍可提供公开无参构造函数。按 024 落实 `protected abstract bool HasValueToClear()`，保留选择器呈现器的创建契约。

**开放派生。** 下列九个类型的十二个 `public` 构造函数及 [DataGridColumn](../../../src/AtomUI.Desktop.Controls.DataGrid/Column/DataGridColumn.cs) 的一个 `protected internal` 构造函数统一为 `protected`。仅调整可见性，保留重载、泛型约束、参数名、默认值、基类调用和初始化顺序。

| 所属类型 | 确认的构造签名 |
| --- | --- |
| AbstractProgressBar、AbstractSegmented | `protected AbstractProgressBar()`、`protected AbstractSegmented()` |
| AbstractColorPicker、AbstractColorPickerView | `protected AbstractColorPicker()`、`protected AbstractColorPickerView()` |
| AbstractListGroupDescription、StringAbstractContainsFilter | `protected AbstractListGroupDescription()`、`protected StringAbstractContainsFilter(ValueFilterMode mode)` |
| BaseControlTheme | `protected BaseControlTheme()`、`protected BaseControlTheme(Type targetType)` |
| IconProvider&lt;TIconKind&gt; | `protected IconProvider()`、`protected IconProvider(TIconKind kind)` |
| TokenResourceExtension&lt;TTokenKind&gt; | `protected TokenResourceExtension()`、`protected TokenResourceExtension(TTokenKind kind)`。泛型参数沿用基线记法，具体资源键遵循 248。 |
| DataGridColumn | `protected DataGridColumn()` |

**限定派生。** 下列六个类型保留 `public abstract` 声明、公共属性、多态使用和样式匹配能力，显式声明 `private protected` 无参构造函数。只有本程序集及已有授权友元程序集中的派生类可以调用，不新增友元授权。其他外部程序集也不能再直接声明这些类型的抽象中间类。

| 确认的构造签名 | 保持内部的实现职责 | 外部可用的派生入口 |
| --- | --- | --- |
| `private protected AbstractCountBadge()`、`private protected AbstractDotBadge()` | [AbstractOverlayBadge](../../../src/AtomUI.Controls/Badge/AbstractOverlayBadge.cs) 的 CreateAdorner 及装饰层协作，保持 205 的共享基类边界 | CountBadge、DotBadge |
| `private protected AbstractRibbonBadge()` | CreateBadgeAdorner 及独立的缎带装饰层 | RibbonBadge |
| `private protected AbstractFloatButton()`、`private protected AbstractBackTopFloatButton()` | [AbstractFloatButton](../../../src/AtomUI.Controls/FloatButton/AbstractFloatButton.cs) 的 CreateBadge 与徽标协作 | FloatButton、BackTopFloatButton |
| `private protected AbstractCircleProgress()` | [AbstractCircleProgress](../../../src/AtomUI.Controls/ProgressBar/AbstractCircleProgress.cs) 的 ArcStart、ArcSpan、WrapsIndeterminateTrack、DefaultIndeterminateArcRatio 维持原有访问权限 | AbstractGeneralCircleProgress、AbstractGeneralDashboardProgress 保留受保护构造函数，也可继承 CircleProgress、DashboardProgress |

**调用和状态。** 保留具体控件、具体图标提供器及生成的 MarkupExtension 供 C# 和编译型 AXAML 使用的公开构造函数。其余已限制的基类维持现状，不按类型名称批量处理。属性默认值、样式优先级、绑定同步、事件通知、挂载与释放规则均不变。派生控件按既有主题契约注册实际类型，复用样式键不能替代注册。

```csharp
// 已注册控件包中的派生示例。140° 是该派生类的默认缺口角度。
public sealed class BrandGauge : DashboardProgress
{
    static BrandGauge()
    {
        GapDegreeProperty.OverrideDefaultValue<BrandGauge>(140d);
    }

    protected override Type StyleKeyOverride => typeof(DashboardProgress);
}
```

**评审验证。** 两版实际程序集与 Avalonia 12.2.1 外部消费原型均能创建前述六个开放基类的具体子类。编译型 AXAML 中自定义统计控件的绑定显示从 42 更新到 1024。当前版外部直接实现六个限定基类会报 CS0534，尝试重写隐藏成员会报 CS0115。临时元数据模拟 B 后，直接声明这些抽象中间类即报 CS0122，开放基类和替代派生入口仍能编译。当前版仅复用样式键的 MyCountBadge 缺少主题注册，控件包通过资源字典导出 ControlTheme 并注册后，六个具体派生控件均可挂载并建立视觉子树，无需占位 Token。BrandGauge 的 GapDegree 默认 140，局部赋值 100 后清除恢复 140。临时工程已清理，正式修改仍需实施和验收。

## 实施与验收

### 2026-12-18 本轮结论

**API 实施｜本轮共 216 项｜已完成并验证 216 项｜实施中 0 项｜待实施 0 项｜已本地提交**

- 逐个展开下方八组编号得到 216 个不同决定，与启动时待实施集合完全一致。另有此前完成的 #001、#002、#004，以及 32 项保留现状。合计 251 项，设计确认和实施状态分别核对。#056 采用用户确认的独立单端方法，#229 事件构造接收模式变化标识与前后有序快照，避免只用增删量推断历史顺序。
- 交付覆盖 AtomUI 与 AtomUI.GalleryKit。最终模块选测 950 项、GalleryKit 12 项、Gallery 启动查询 3 项、macOS 原生裁剪程序 28 项检查通过。测试口径和复现证据见各批次。真实项目通过本地 NuGet 包联验，两个仓库仍使用原正式版本配置。旧版 GalleryKit 二进制依赖已删除的键类型，正式发布需配套更新两仓包及版本引用。独立 Mobile 仓库只读核对，相关消费端迁移见 #187、#240 等记录。
- 依约执行定向验证，未运行全量回归。原生启动证据限于 macOS arm64。未验证浏览器实机、移动端、系统输入法和实体扫码设备。宿主仍存活时的旧虚拟面板、单帧内移除菜单行后立即关窗时的渲染树保留情况见 #213、#222、#223–226。
- 具体控件临时用例、诊断程序、本地临时包源、专用发布目录和构建锁已清理，保留常规构建缓存及内核契约测试。清理后 `python3 scripts/verification/test.py audit` 覆盖 14 个测试项目，无阻断，`python3 scripts/verification/comments.py list --path src` 为 0 违规，两仓 `git diff --check` 通过。经用户授权在两个仓库的 `release/6.0` 分支分组提交。未推送或发布。

### 2026-12-18 本地提交索引

以下记录本轮拆分前的两个起点和按提交顺序排列的变更。AtomUI 从 `baa1e6e5c` 之后开始，AtomUI.GalleryKit 从 `8743a8c22` 之后开始。表中列出本台账更新前的 53 笔主仓提交和 4 笔 GalleryKit 提交。本台账另作最后一笔文档提交。交接文档保留启动时的约束和进度，当前状态以本节为准。

提交前检查发现 12 处测试声明和 44 处 Gallery 声明需补充英文 XML 注释。修正后对 `DesignLanguageCompilationTests` 和 `ThemeResourceLookupPerformanceTests` 选测 19/19，对 `LocalValueVisualWriteAnalyzerTests`、`ScopedTokenReadAnalyzerTests` 和 `VisualLiteralAnalyzerTests` 选测 59/59，Gallery 使用配套本地包重新构建，零警告错误，`GeneratedStartupQueryTests` 3/3。复验使用上文相同的 net10.0 模块过滤方式，仅重建涉及的项目。以上测试覆盖整合后的源码，未对每笔中间提交单独执行构建。

<details>
<summary>按仓库查看提交标题与短 SHA</summary>

#### AtomUI

| 短 SHA | 提交标题 |
| --- | --- |
| `65c3e835b7` | `docs(readme): show the photo workspace in both languages` |
| `1e28e3bd7f` | `refactor(Controls)!: define abstract control extension points` |
| `15eea8310a` | `feat(Theme)!: unify generated and runtime token keys` |
| `4832e035f1` | `feat(Controls)!: clarify visual feedback and clipping options` |
| `3809e304d6` | `feat(OptionButtonGroup)!: report checked options and positions` |
| `633137386c` | `feat(BorderBeam)!: scope resource access to color stops` |
| `a50f8fbe5d` | `feat(Empty)!: scope custom image styles to the active presenter` |
| `71d0cf63f9` | `feat(Feedback)!: coordinate message and notification lifetimes` |
| `0946e64865` | `feat(Skeleton)!: separate shimmer from loading state` |
| `8824c95041` | `feat(ScrollViewer): expose scroll bar expansion and part styles` |
| `53592b4577` | `feat(Popup)!: coordinate popup hosts, placement and menu layers` |
| `1c31ec2367` | `feat(PopupConfirm)!: support templated titles and fallback actions` |
| `582d09b96d` | `feat(Buttons)!: separate primary actions from flyout behavior` |
| `4b9543b928` | `feat(Drawer)!: track nested layers across host changes` |
| `f01b152ebb` | `feat(Dialog)!: separate dialog outcomes from button options` |
| `85d952c858` | `feat(Tour)!: synchronize step navigation and completion` |
| `d6e37ed36f` | `feat(ColorPicker)!: synchronize gradient and spectrum edits` |
| `c54a3670ea` | `feat(Form)!: control validation scope and item participation` |
| `020fc85c60` | `feat(Collapse)!: share item data and frame styles with expanders` |
| `338aefd903` | `feat(TabControl)!: align tabs independently of side content` |
| `cc14f34998` | `feat(Slider)!: distinguish drag previews from committed values` |
| `99718b7b2d` | `feat(ProgressBar)!: resolve brushes and step state consistently` |
| `61c8eb1db6` | `feat(Navigation)!: clarify node ownership and item styling` |
| `83a56d8239` | `feat(Images)!: share preview models and expose loading states` |
| `4dff38e997` | `feat(Input)!: unify affixes and text editing contracts` |
| `aa623d9fc8` | `feat(NumericUpDown)!: separate editing from numeric values` |
| `6e6943711e` | `feat(Pickers)!: synchronize range values and endpoint editing` |
| `5444f10406` | `feat(ListView)!: separate selection access from index mapping` |
| `0acf006c24` | `feat(ComboBox): report commits and customize dropdown rows` |
| `01ad16427d` | `feat(TextBlock)!: support explicit highlights and rich links` |
| `fd57b960f4` | `feat(DataGrid)!: synchronize column filters and frozen positions` |
| `f795a7f7c9` | `feat(Select)!: coordinate candidate navigation and async queries` |
| `2ff996d852` | `feat(Upload)!: make automatic upload configurable` |
| `e83cae950e` | `feat(Pagination)!: support unpaged lists and total formats` |
| `6b408df9ae` | `feat(Carousel)!: coordinate navigation with page transitions` |
| `462971d908` | `feat(RadioButton): expose resolved group selection` |
| `6644f49842` | `feat(ToggleSwitch)!: expose loading and live content offsets` |
| `5589692b4b` | `feat(Tag)!: expose selection snapshots and close icon templates` |
| `1316d5af3b` | `feat(Badge): expose effective visibility` |
| `a2c1802c4c` | `feat(FloatButton): support navigation and resolved scroll targets` |
| `0bc733cdc0` | `feat(Segmented)!: expose effective indicator styling` |
| `1cf1250ae9` | `feat(Rate)!: distinguish unrated values from zero` |
| `0ccbd7a5bd` | `feat(Layout): use native grid contracts for compact items` |
| `d73ee610cf` | `feat(Descriptions)!: project labels and content from data` |
| `be88498798` | `feat(Layout)!: support templated headers and separator insets` |
| `b23755b38c` | `feat(SplitView): configure pane dismissal and restore focus` |
| `ef1403dcfa` | `feat(Statistic)!: expose formatted content and timer precision` |
| `ffcd4f3a36` | `feat(QRCode)!: resolve icon size from code dimensions` |
| `d6bbe89f56` | `feat(MarqueeLabel)!: express speed in pixels per second` |
| `6dd605134a` | `feat(Timeline)!: separate pending content from timeline entries` |
| `37e72d5940` | `feat(Feedback): resolve loading and result visuals from templates` |
| `b0b2ecc39e` | `test(verification): adapt historical controls to current APIs` |
| `e2cd516676` | `docs(review): preserve the API implementation handoff` |

#### AtomUI.GalleryKit

| 短 SHA | 提交标题 |
| --- | --- |
| `1832dd2547` | `feat(desktop)!: clarify code viewer line number visibility` |
| `23170c889a` | `refactor(desktop): use unified theme keys in the shell` |
| `3cb13d880d` | `refactor(desktop): use the skeleton shimmer setting` |
| `e49e3e0560` | `fix(desktop): preserve the first source drawer request` |

</details>

### 2026-12-18 实施范围与依赖

本轮以启动时 216 项待实施决定为分母。001、002、004 已在此前完成验证，32 项保留现状。下表为编号分工，实际状态按决策清单及下文的分批证据核对。先收敛已开始的消息与通知、选择器和 DataGrid 筛选，再切换统一资源键和跨仓依赖。选择器整段值先于 Form 集成，通用候选交互先于宿主，统一资源键先于 Skeleton 画刷验收。每组按可独立验证的契约继续拆分。

| 范围 | 项数 | 编号 |
| --- | ---: | --- |
| 消息与通知 | 9 | 005–007、009–012、014、246 |
| 日期、时间、日历和表单值 | 25 | 017–029、050、052–059、227、242–243 |
| DataGrid、ListView 与共享数据 | 24 | 030–043、046、048–049、118–123、247 |
| 基础设施与跨仓契约 | 4 | 060–061、248–249 |
| 上传、弹层、对话框和引导 | 26 | 062–067、069–071、073–075、077–082、149、152–153、155–156、235、244–245 |
| 展示、布局和反馈 | 60 | 083–086、094–097、099、124–126、128–132、138–141、183–187、187-T、188–210、217–219、228、236–241 |
| 表单、输入和候选列表 | 34 | 089、105–113、115–117、127、145–148、175–180、180-T、181–182、212、221–222、229–232 |
| 按钮、导航和交互 | 34 | 093、102–104、135、137、142、144、158、161–174、213–216、220、223–226、233–234 |

### 2026-12-18 第一批公共入口（060、061、249）

- 060 已同步 `DashedBorder.IsCornerClippingEnabled`、`TextReveal.IsViewportReplayEnabled` 和注册字段，均默认关闭。同步 Card 内部状态、各模板、Gallery、文档以及 ListView 历史性能输入映射。`IsInjecting` 保持只读。独立程序改前两个新名称均报 CS1061。改后编译 AXAML + Headless 10 项断言通过，覆盖圆角命中、清除回退、Card 内框切换、文字局部离开、完全离开后重新进入及停用重播。
- 061 在 GalleryKit 将属性和注册字段改为 `GalleryCodeViewer.IsLineNumberColumnVisible`，默认 true，更新源码抽屉与语义预览。AvaloniaEdit 仍使用 `ShowLineNumbers`。改前新名称报 CS1061。外部 AXAML 开关、清除及重挂 8 项断言通过，编辑器行号栏宽度和水平滚动条左边距同步为 16、0、16、16。此项先用 GalleryKit 本地构建产物验证，统一键切换后的打包与主仓消费归 248。
- 249 逐个核对上述 16 个类型的 19 个实例构造函数。13 个为 protected，6 个为 private protected。改前外部抽象中间层可编译，改后 6 个入口均报 CS0122。独立控件包注册派生主题后，六个替代入口均产生视觉子树，开放基类派生和编译 AXAML 正常，金额从 42 更新为 1024，仪表盘缺口角度 140 → 100 → 140，离树与重挂通过。未新增友元。外部工程使用当前 .NET 10 与 Avalonia 12.2.2，独立测试工程及其产物已清理。
- `dotnet build controlgallery/AtomUIGallery/AtomUIGallery.csproj -f net10.0 --no-restore` 成功，0 警告、0 错误。清理后 `dotnet test tests/<项目> -f net10.0 --no-restore --filter 'FullyQualifiedName~<测试类>'` 对 AtomUI.Controls.Tests 的 MotionGateTests 通过 13 项，AtomUI.Controls.Shared.Tests 的 BorderRenderHelperGeometryTests 与 ListCollectionViewEntryProjectionTests 合计通过 19 项，AtomUI.Core.Tests 的 TokenResourceExtensionTests 通过 5 项，GalleryKit 仓库 AtomUI.GalleryKit.Desktop.Tests 的 SemanticPartTargetResolverTests 与 GalleryShowCaseRuntimeOptionsTests 合计通过 10 项。多类过滤使用 OR。`python3 -m unittest discover -s scripts/verification/tests -p test_listview_performance.py` 通过 5 项。两仓 `git diff --check` 通过。未跑全量回归。

### 056 单端操作复议（2026-12-18）

用户确认保留两个范围选择器的 `Clear()` 和 `Reset()`，用 `public void ClearEndpoint(RangeEndpoint? endpoint)` 与 `public void ResetEndpoint(RangeEndpoint? endpoint)` 替代原 B 的同名非空重载。只有无参方法操作两端。Start 和 End 只清除或重置对应端，保留另一端、现有绑定和 017–022 的范围发布规则。缺少默认值时重置清空该端。未提供命令参数、动态绑定尚未就绪或参数为 null、None 时，不改变选择、草稿、显示及通知。未定义枚举值抛出 `ArgumentOutOfRangeException`。

Avalonia 12.2.2 编译命令绑定优先选择单参方法，同名非空重载在原有无参命令执行时抛出 NullReferenceException。同名可空重载会把临时空参数解释为整段操作。独立命名避免作用范围扩大。调用可写 `picker.ClearEndpoint(RangeEndpoint.Start)`，或 `Command="{Binding #Times.ClearEndpoint}" CommandParameter="{x:Static atom:RangeEndpoint.Start}"`，整段保持 `Command="{Binding #Times.Clear}"`。临时命令原型的空参数、动态路径、有效端点和非法值检查通过。正式验收与范围选择器合并。

### 2026-12-18 消息与通知 #005–007、#009–012、#014、#246

- 已实施、已验证，已提交。接口默认实现、Notification 构造与派生、按引用关闭同一对象最早活动项、NotificationCard.IsCloseRequested、IsProgressBarEnabled 和 HoverPauseMode 四态已贯通卡片、管理器、模板、Gallery、文档与性能程序。托管 Expiration 动态变更重算截止时间，超长等待分段调度。到期队列重新检查重入修改，伪造关闭事件不会提前回调。
- 修改前 2 秒改 55 毫秒后 150 毫秒仍未关闭，TimeSpan.MaxValue 使两个管理器溢出并遗留卡片。修改后真实 Dispatcher 主循环、独立消费程序集编译 AXAML 与 Headless 三语言各 131 项通过，可控时钟 21 项通过，包含多轮超长调度、暂停、重入、释放。
- dotnet build tools/performances/AtomUI.Performance/AtomUI.Performance.csproj -f net10.0 --no-restore 通过，0 警告错误。AtomUI.Performance.dll --verify-message-states --verify-notification-states 通过。修复历史初始化器转换，两个基线输入生成及 2 项 Python 检查通过。未执行配对性能测量。
- 已清理临时用例。iterate 构建和选测通过，但并行改动使最终输入快照失效。随后对 PrimeNG、Shadcn 及 Generator 测试项目执行 dotnet test -f net10.0 --no-restore --no-build --filter，选定 PrimeNGContractTests、PrimeNGControlGlobalTests、ShadcnContractTests、OwnTokenReferenceAnalysisTests、LanguageFileInputParserTests、Xliff21ParserTests、TypeMapRegistrationGeneratorTests、MigratedFamilyAnalyzerGateTests 共 5 + 1 + 456 项通过。

### 2026-12-18 日历和日期视图 #227、#242–243

- 已实施、已验证，已提交。DateViewer 统一 IsHeaderVisible、可空 IsWeekNumberColumnVisible 和单步导航状态，Calendar 使用 DateViewerPresentation、两态周号列和三种 HolidayDisplayMode。DateTime Value 保留时间与 Kind，选择只改变日期，按最终值刷新农历和事件。同步共享日期算法、日期选择器、模板、四语言资源、Gallery、文档和历史性能输入。
- 修改前清值分别跳到 1900 年和 0001 年，连续两次外部跨年误报四次 Year，节气显示切换重复查询，关闭周号仍显示八列。修复后独立编译 AXAML 与 Headless 共 421 项断言通过，覆盖 7/8 列、首尾悬停、单焦点、双面板、实点、回填、多次挂载、闰日、完整 ticks、延迟表头、事件顺序、农历边界、补班及请求次数。
- prepare_inputs 原有两条旧映射失败，调整后通过。性能程序构建 0 警告错误。清理临时探针后执行 dotnet test tests/AtomUI.Generator.Tests -f net10.0 --no-build --no-restore --filter 'FullyQualifiedName~AtomUI.Generator.Tests.ThemeAssets.MigratedFamilyAnalyzerGateTests.'，378 项通过。AtomUI.Performance.dll --verify-calendar-states、注释检查、git diff --check 通过。Gallery 统一复编另记。

### 2026-12-18 DataGrid #030–043、#046、#048–049

- 已实施、已验证，已提交。落地 SetFilter、ClearFilter、字符串字段入口、DataGridFilterEvaluator、可赋值 FilterValues 与两轮快照、可继承事件参数、OnFiltering 和 OnSorting。同字段共享筛选状态和委托，冲突回滚。FrozenPosition 与两侧最低数量按可见列协作，显式冻结优先，保持集合次序。IsUser…Enabled 仅限制交互，IsColumnAutoGenerationEnabled 默认 false，IsColumnBeingReordered 对外只读。HeaderIconActiveColor 统一排序、筛选。保留 #044、#045、#047。
- 原实现 null 筛选抛异常、禁用用户排序后程序排序结果为空、极大冻结数溢出。交互验收另复现换源断言、拖动离树后旧格仍高亮和跨组表头偏移 315 DIP。修复后按实际显示顺序布局，跨组保留原分组，组标题显示在最宽连续可见段。
- 独立消费 C# 39 项、编译 AXAML 三语言各 28 项、冻结与实际交互 194 项通过。覆盖 RTL、真实拖动重排与调宽、滚动、隐藏和解冻、重入、换源与主题颜色动态覆盖。AtomUI.Performance.dll --verify-datagrid-states 通过，万次滚动实现数峰值 6，缓存 16，固定项 4，过期提交 0。
- 已清理全部临时探针。三语言 DataGrid 主题包 dotnet build -f net10.0 --no-restore --no-dependencies 均零警告错误。dotnet test tests/AtomUI.Desktop.Controls.DataGrid.Tests -f net10.0 --no-restore -p:BuildProjectReferences=false --filter 按 Data.Query、Data.Source、Virtualization、Selection、Lifecycle 命名空间运行，116 项通过。git diff --check 通过。Gallery 和文档已同步，统一 Gallery 复编另记。

### 2026-12-18 日期与时间选择器 #017–029、#050、#052–059，表单 #105–109

- 已实施、已验证，已提交。TimeRange 与 DateTimeRange 在整段、端点、默认值和 Form 之间同步，选值默认双向并接入绑定校验，默认值单向。CancelEdit、HasValueToClear、RangeEndpoint、只读 PickerPresenter、工厂和释放、输入框与弹层扩展点、PopupMarginToAnchor 按各项契约落地。覆盖草稿、步进、跨夜限制和滚动确认组合。
- #056 按本轮复议执行。Avalonia 12.2.2 编译无参命令时同名单参重载会接收 null 并抛出异常。保留整段 Clear()、Reset()，改用 ClearEndpoint(RangeEndpoint? endpoint)、ResetEndpoint(RangeEndpoint? endpoint)。null 和 None 不动草稿、值与通知，Start 和 End 只操作一端，未定义枚举抛出异常。外部实际编译无参、静态和动态参数命令均已验证。
- 表单断言 Result 默认 Error，ValidateScope 默认 VisibleOnly。纯展示行跳过值和验证路径，隐藏项、异步取消和重新提交遵循确认规则。ItemSpacing 默认按布局选择普通 24 或行内 16，IsLabelVisible 默认 true。修复展示行 TextBlock 触发异常、重置误清内容和显式校验仍写错误的现象。
- 独立消费项目 dotnet build -f net10.0 后逐主题运行编译 AXAML + Headless 12.2.2，三语言选择器各 345 项、表单各 198 项通过。覆盖混合初值、单端值、绑定回写、清值重置、数据错误独立恢复、重模板及释放、定位焦点、拒绝取消的旧验证、表单收集与单次通知、帮助行布局及本地样式。pt-BR 资源包 netstandard2.0 构建通过。
- 两个工程、用例和专用产物已清理。清理后 AtomUI.Performance.dll 分别执行 --verify-datepicker-states、--verify-timepicker-states、--verify-form-states 通过。dotnet test -f net10.0 --no-restore --filter 定向 ShadcnControlTests.Input_ 10 项、MigratedFamilyAnalyzerGateTests.Family_Theme_Assets_Have_No_Theme_Consumption_Diagnostics 336 项全部通过。注释及 diff 检查通过，Gallery 统一复编另记。

### 2026-12-18 上传及弹层宿主 #062–063

- 已实施、已验证，已提交。Upload.IsAutoUploadEnabled 默认 true，新文件通过准入且已配置传输服务时自动入队，开关和传输服务变更不补传。PopupHostMode 默认为 Overlay，Native 在平台不支持时回退。保留 AddOwner、模板和运行时 ShouldUseOverlayLayer 转发。Gallery、文档、历史性能输入同步。
- 独立编译 AXAML、Headless 在 OverlayPopups 为 false、true 时各 75 项通过，覆盖未配置传输、拒绝、开关、手动 UploadAsync、十种模板、嵌套菜单、DropdownButton、Flyout、ContextMenu 及原生请求回退。性能项目构建 0 警告错误。Button、DropdownButton、Menu 和 ControlProperties 历史输入生成校验通过。
- 验证工程已清理。AtomUI.Performance.dll 执行 --verify-combobox-states --verify-flyout-states --verify-infoflyout-states --verify-menu-states --verify-popupconfirm-states 均通过。dotnet test tests/AtomUI.Generator.Tests -f net10.0 --no-restore --filter FullyQualifiedName~MigratedFamilyAnalyzerGateTests 378 项通过。注释及 diff 检查通过，Gallery 统一复编另记。

### 2026-12-18 统一资源键 #248，Skeleton #198–200，布局 #184–185

- 已实施、已验证，已提交。资源键统一为 SharedTokenKey 及每个控件的 XxxTokenKey。生成器、注册条件、Schema、资源解析、增量更新、分析器、模板、文档、性能验证、Gallery 与 GalleryKit 一并切换。DesignTokenKind 保留分类含义。控件枚举包含自有和有效全局成员，模板扩展直接返回同一枚举键。按类型建立的绑定在查询局部资源前按当前 Schema 解析。
- #248 原按同名枚举覆盖不能命中。独立 C# 和编译 AXAML 验证 85 项通过，Avatar 自有值、控件全局值和真实全局值 73/54/39，更新至 85/67/39，局部 66/44/41 期间再改主题，移除恢复 89/71/39。动态资源、重挂、错误 owner、错误类别和越界均验证，错误名称编译报 AVLN3000。修复枚举转换导致每万次控件全局查询额外分配 240000 字节，三类命中均通过零分配检查。
- dotnet run 与 dotnet publish tests/AtomUI.Registration.Fixtures/Complex/Complex.csproj -c Release -r osx-arm64 --self-contained true -p:PublishAot=true。正式夹具在普通与 NativeAOT 模式均完成 26 项检查，分别输出 PRODUCT_PASS full 和 PRODUCT_PASS selected，涵盖仅引用键、仅扩展、Typed Identity、宿主绑定、主题与覆盖。第三方测试包中为外部引用而声明的五个 FixtureValue 产生 ATOMUIGEN042，未屏蔽。无 IL 裁剪及 AOT 警告。
- 两仓经本地 AtomUI 6.4.0-preview.2.apireview.1218 和 GalleryKit 6.4.0-preview.5.apireview.1218 预览包交叉编译，GalleryKit 选测 12 通过，首次 Gallery 编译 0 警告错误。仅在命令行指定版本和本地源，未改变发布版本或跨仓项目引用。后续模块完成后统一复编。旧已发布包没有本轮新键，正式使用需要相匹配的两个新包。
- #198–200 两种段落均以主题单向绑定实现行数推导，保留显式值、样式和集合通知。IsShimmerEnabled 默认 false，受保护 UpdateShimmerState() 只重评。恢复三个独立 LoadingBackground 画刷，保留独立的内置配色和周期。Skeleton.IsShimmerBlock 复用共享注册。显式层优先，多个块选择共同视觉容器。同步 Card、Dialog、Statistic、TimerStatistic、ImagePreviewer、Gallery 和文档。
- 原双块只画左侧 190 DIP，三项行宽只显示两行。外部编译 AXAML + Headless/Skia 三语言各 89 项通过，绘制层 400 DIP，独立及组合段落均为三行。32 帧左右两块采样分别出现 9/12、12/12、8/11 种颜色，空隙始终一种。涵盖五类语义样式、三画刷独立替换和恢复、重选层、重模板、绑定不回写、前后台、周期、单宿主与释放。
- #184 移除文件别名，ItemSize 直接使用 GridLength。#185 CardGridItem 四个坐标和跨度成员通过 AddOwner 共享 Grid 标识，定义变化走 Grid 的受保护子项布局失效路径，不动用户请求与集合。原增加行列后停在 240 × 60，修正为 360 × 120。外部编译 AXAML 实测 39 项通过，含分隔线、悬停裁剪、容器样式与移动、回收、横纵布局、绑定、隐藏恢复与尾部填充。
- 已清理本批临时用例、旧失败记录、专用发布产物。三语言桌面主题包与性能宿主编译 0 警告错误。清理后 dotnet test -f net10.0 --no-restore -p:BuildProjectReferences=false --filter 精确选择 Generator 的资源键、TypeMap、Schema 和分析器 205 项，Core 的主题资源、身份、发布及编译契约 114 项，ThemeResourceLookupPerformanceTests 3 项，MotionGateTests 13 项，MigratedFamilyAnalyzerGateTests 的主题消费 336 项，全部通过。AtomUI.Performance.dll --verify-skeleton-states --verify-card-states --verify-space-states 均通过。git diff --check 通过。

### 2026-12-18 ListView 和共享数据层 #118–123、#247

- 已实施、已验证，已提交。新增 Toggle(int sourceIndex)、SelectionAccess、ListViewItem 选中变更入口、三个索引转换方法、准备和回收回调、IsInitialScrollEnabled。外部视图保持独立所有权，CreateListCollectionView 增加强类型工厂和局部描述器。非泛型集合无法证明唯一声明类型时使用显式工厂新增，按路径排序依存储项公共基类。
- 原外部列表容器被误接受，准备回调收到的选中身份未就绪。修复后独立编译 AXAML 和 Headless 87 项通过，覆盖排序、过滤、分页、分组折叠、初次滚动、键盘、搜索、重挂、回收和双向绑定，Gallery 和四语示例同步。
- 共享层独立消费程序集 dotnet publish -c Release -r osx-arm64 --self-contained true，分别以 -p:PublishAot=true 和 -p:PublishTrimmed=true -p:TrimMode=full 验证 28 项和 27 项。修复首次 IL2065 后零 IL 警告，动态负例触发预期的 ATOMUIAOT003。包含手写和生成工厂、混合多接口、值类型、单次枚举、比较器、只读固定长度、排序分组和缺访问器异常。
- 清理后 dotnet test -f net10.0 --no-restore -p:BuildProjectReferences=false --filter 针对 Shared 的 ListCollectionViewEntryProjectionTests、ListCollectionEntryStoreTests、GenerateDataMemberAccessorsTests 共 29 项和 Generator 的 MigratedFamilyAnalyzerGateTests.Family_Theme_Assets_Have_No_Theme_Consumption_Diagnostics 336 项通过。python3 -m unittest discover -s scripts/verification/tests -p test_listview_performance.py 通过 5 项，git diff --check 通过。

### 2026-12-18 验证码 #175–177

- 已实施、已验证，已提交。Text 默认双向，启用数据校验，初始化按最终 Length 提交，运行中缩短永久裁剪。InputFormatter 处理输入片段，TextFormatter 处理候选完整值。相同归一化结果回传不再重复启动格式化。CellTemplate 接收只读 OtpLineEditCellContext，OtpLineEditCellStyle.CellIndex 按逻辑格限定作用域。恢复 GetVisualCellIndex、NormalizeLength。
- 语义样式生成器允许限定形态的部分类提供附加成员，保留普通类型冲突诊断。新增内核用例改前 3/4，修改后 4/4。三语言外部编译 AXAML + Headless 各 273 项通过，验证两种顺序、事件、原生校验、绑定、样式、实际粘贴和输入法、Unicode、删除、覆盖、跨程序集派生、全部与单格命中、RTL、掩码、指针、输入法矩形及重模板。
- 已清理临时用例。dotnet build src/AtomUI.Desktop.Controls -f net10.0 --no-restore 零警告错误。dotnet test tests/AtomUI.Generator.Tests -f net10.0 --no-restore -p:BuildProjectReferences=false --filter 'FullyQualifiedName~SemanticPartGeneratorTests|FullyQualifiedName~MigratedFamilyAnalyzerGateTests.Family_Theme_Assets_Have_No_Theme_Consumption_Diagnostics' 422 项通过。

### 2026-12-18 Statistic、TimerStatistic 与 QRCode（188–190、194–195）

- 188–190 已实施、已验证，已提交。公开只读 Statistic.EffectiveContent 和注册字段，覆盖时跳过格式化，解除后按最新输入刷新。两项 Formatter 引入 readonly struct 上下文与按需 FormatDefault()。TimerStatistic.RefreshInterval 为 int? 毫秒，自动调度识别转义、引号与小数位，倒计时按剩余时间封顶。更新桌面控件、主题、Gallery、性能场景和文档。
- 修改前，独立 AXAML 的 TemplateBinding 访问注册字段触发 FieldAccessException，引号、转义中的 f/F 和单位小数均误调度到 10 ms。独立编译 AXAML + Headless 的 dotnet run 通过 48 项，覆盖样式、绑定、重入、覆盖与恢复、计数器上下文、精度和文化、隐藏恢复与截止完成。常量回调 10000 次分配 0 字节。按注册夹具构建外部应用，dotnet publish -c Release -r osx-arm64 -p:PublishAot=true 后本机执行通过 17 项。
- 194–195 已实施、已验证，已提交。共享 QRCode 的 CodeBrush 及注册字段、桌面主题与文档、Gallery、性能验证同步。IconSize 为 int?，只读 EffectiveIconSize 按请求和 Size 裁定开孔与图标。原来 Size 缩到 48 时请求 90 被改成 16。修复后 300 → 48 → 300 得到 90 → 16 → 90，双向源保持 90。独立编译 AXAML + Headless 通过 32 项。Swift Core Image 读取 7 个实际渲染结果，自动、渐变与恢复均解出 AtomUI，空白保留，空值、空串、超容量无残留。
- 已清理临时外部项目、发布程序、专用图像和仓库内 StatisticAcceptance。首次复验受并行修改的 NumericUpDown 主题编译影响，修正后 dotnet build tools/performances/AtomUI.Performance -f net10.0 --no-restore 零警告零错误，分别执行 --verify-statistic-states 和 --verify-qrcode-states 通过。dotnet test tests/AtomUI.Generator.Tests -f net10.0 --no-restore 按 MigratedFamilyAnalyzerGateTests.Family_Theme_Assets_Have_No_Theme_Consumption_Diagnostics 过滤，336/336 通过，git diff --check 通过。真机读码器和不同操作系统未覆盖。

### 2026-12-18 Dialog 与 MessageBox（064–067、069–071、073）

- 已实施、已验证，已提交。Dialog.OpenAsync 和 OpenAsync<T> 分别返回 DialogResult 和 DialogResult<T> 快照的任务，保留可选 CancellationToken。AcceptWithResult<T>、RejectWithResult<T> 提交业务值，Done(object?) 走同一类型校验，错误在 Closing 前抛出。保留无参命令。DialogStandardButton 增加 None 和五项组合预设。DefaultStandardButton 和 EscapeStandardButton 指定标准动作，自定义按钮使用 IsDefault 和 IsCancel。非模态 Overlay 焦点落在背景输入框时，根快捷键原误触 2 次，限定到对话框焦点作用域后为 0 次。
- 两个 ShowDialog 工厂重载在 UI 线程创建一次，预取消跳过。MessageBox.Type 使用 MessageBoxKind，与 StandardButtons 独立。OkButtonType 为 ButtonType?，置空恢复，PathIcon? Icon 支持显式或绑定 null，IsIconVisible 默认 true，隐藏保留绑定。同步 Gallery 四语、文档和性能夹具。
- dotnet build tools/performances/AtomUI.Performance -f net10.0 --no-restore 零警告零错误。独立 AXAML + Headless 的 dotnet run --no-restore 通过 267 项，含四种命令、可空值与结果冲突、关闭与取消、两个宿主六对默认动作、嵌套焦点、显式禁用、后台工厂、动态按钮及图标绑定。performance-dialog 的 baseline_imports 生成通过。临时项目清理后，dotnet test tests/AtomUI.Generator.Tests -f net10.0 --no-restore --no-build 按 MigratedFamilyAnalyzerGateTests 过滤通过 378/378，--verify-dialog-states 与 --verify-messagebox-states 通过，git diff --check 通过。运行库与性能代码注释检查为 0，未修改的 Gallery 文件仍有既有 R6 诊断。未覆盖不同操作系统的原生窗口管理器。

### 2026-12-18 树节点、候选列表和高亮文本（089、232、124–127）

- 已实施、已验证，已提交。ICascaderOption / INavNode 的 SetParentNode 支持传入 null，内置节点显式实现，移除时按原父节点释放。改前外部消费 CS1061，组移除后父引用残留，修复后外部 dotnet run 通过 28 项。CandidateList 的 ActiveItem / ActiveIndex 独立管理导航，Committed、Canceled 使用对象和源索引快照。改前重复引用回到 0，提交或取消清空选择。独立编译 AXAML + Headless 通过 113 项，含绑定、重入、键鼠、触摸、限选与回收。另通过外部 ICandidateList 消费 2 项、五宿主焦点及关闭 18 项。
- HighlightText 按 IsCaseSensitive 选用序数匹配，HighlightFontWeight 可空，HighlightRanges 非 null 时覆盖自动匹配，校验字素边界并合并重叠区间。ListBox、Cascader、CascaderView 经模板传递四项高亮属性，筛选独立。改前新入口 CS0117。三种设计语言分别通过 70 项，含字重覆盖、越界、空与 null 切换、样式和弹层。已同步 Gallery 四语、性能工具和文档。
- dotnet build src/AtomUI.Desktop.Controls 和 dotnet build controlgallery/AtomUIGallery/AtomUIGallery.csproj --no-dependencies 均以 -f net10.0 --no-restore 构建，零警告零错误。临时外部项目已清理。dotnet test tests/AtomUI.Generator.Tests -f net10.0 --no-restore -p:BuildProjectReferences=false 按 MigratedFamilyAnalyzerGateTests.Family_Theme_Assets_Have_No_Theme_Consumption_Diagnostics 过滤通过 336/336。AtomUI.Performance 的 listbox、listview、select、autocomplete、mentions、sidenav、textblock 状态检查通过，git diff --check 通过。追加的 --verify-cascader-states 有 24 条旧断言仍要求懒创建，既有模板已常驻，留在 145、148 的模板验收中逐项核对可见性、复用和释放。

### 2026-12-18 Tour 引导和进度条（074–075、077–082、191–193）

- Tour 已实施、已验证，已提交。IsInteractive、IsAutoScrollEnabled、IsMaskVisible 支持逐步继承。DescriptionTemplate、CloseIconTemplate 独立，ITourStepOption 仅需 Title、Description，ITourAction 仅需挂载和脱离，状态变化调用 NotifyStateChanged。旧接口分别需 16、8 个访问器。StepChanged 报告前后索引，Closed 保留复位前索引和完成原因。Gap 为 Thickness，CornerRadius 支持独立四角。主题将 Gap 传到内部 PlacementTargetGap，按实际方向取值，其他弹层默认 0。
- dotnet build src/AtomUI.Desktop.Controls -f net10.0 --no-restore --no-dependencies 零警告零错误。外部编译 AXAML + Headless 通过 101 项，含目标真实点击、自动滚入、模板与步骤订阅解绑、关闭重开、32 个非法分量、独立圆角、缩放和四向边界翻转，实测偏移 −4、−8、+12、+16。已同步 Gallery 和文档。清理临时项目后 dotnet test tests/AtomUI.Generator.Tests -f net10.0 --no-restore --no-build 按 MigratedFamilyAnalyzerGateTests 过滤通过 378/378，--verify-menu-states、--verify-infoflyout-states、--verify-popupconfirm-states 通过。149 变更后须再次核对定位。
- 进度条已实施、已验证，已提交。四种形态使用 RailBrush、StrokeBrush、SuccessStrokeBrush，线形标签使用 PercentageLabelBrush，null 跟随当前主题或自动对比色。统一 StrokeThickness、StepLength。StepBrushes 接受 IReadOnlyList<IBrush?>?，成功段、有效索引、通用画刷依次解析。原直接绘制在显式透明步下仍填充底轨，5 格均着色。修改后实测 4 格各 350 像素，第 5 个颜色区域不再残留。同步 Upload、性能场景、主题、Gallery 和文档。
- 公开 ProgressInfoKind，拆分 UpdateProgressInfo、OnProgressInfoUpdated、OnProgressInfoContentChanged、CanPresentProgressInfo。AffectsProgressInfoSize<T> 和 InvalidateProgressInfoSize 合并刷新。改前信息区从 64 增至 136 后仍显示 64，轨道停在 328。修改后一次重算轨道从 328 到 256。外部 AXAML + Headless 的 dotnet run --no-restore 在 AntDesign、PrimeNG、Shadcn 下各通过 79 项，覆盖绑定与只读拒写、尺寸重算、模板重套、自动对比度、资源与状态、透明、集合操作、换源及重挂、直接绘制的 Skia 像素。清理后 dotnet build tools/performances/AtomUI.Performance -f net10.0 --no-restore --no-dependencies 零警告零错误，--verify-progressbar-states 通过，按 MigratedFamilyAnalyzerGateTests.Family_Theme_Assets_Have_No_Theme_Consumption_Diagnostics 过滤通过 336/336，git diff --check 通过。
- 只读核对 AtomUI.Mobile 的 ProgressBar、ProgressCircle。IndicatorRatio 动画和 CalculateExtraInfoSize 保持可用。后续升级需迁移两个主题的 GrooveBrush、IndicatorThickness 及 ProgressCircle 内部同名 RailBrush 转发。本轮未修改或构建 Mobile。

### 2026-12-18 Separator（196–197）

- 已实施、已验证，已提交。AbstractSeparator.TitleEdgeDistance、TopInset、BottomInset 均为 double?，null 独立使用自动值，0 贴边，非有限值和负数拒绝。IsTitleEdgeLineVisible 默认 true。默认 SeparatorPanel 和完整模板中同一普通 Panel 内的 PART_RailStart、PART_Title、PART_RailEnd 共用 SeparatorLayout。按线段实际 LineWidth 测量，外层容器保留自身内距，其他布局容器自行排列。未增加 Presenter 或改变 Padding。同步 Gallery 及控件文档。
- 独立编译 AXAML + Headless，改前 24 DIP 实得 36，宿主线宽 1、语义样式 7 时仅有 3 高，嵌套模板三个部件均占满 384。修复后 dotnet run --no-restore 通过 73 项。字号变化保持 24，RTL、开关、窄宽及恢复正确。7 DIP 线宽的布局高度为 21，嵌套 8 DIP 内距后为 37，移除样式恢复 19，Skia 两处均有 7 行目标色。双端内缩、样式清除、零和小数、非法值、模板释放及自管 Grid 已覆盖。
- dotnet build src/AtomUI.Controls -f net10.0 --no-restore --no-dependencies 零警告零错误。清理临时工程后 dotnet test tests/AtomUI.Generator.Tests -f net10.0 --no-restore --no-build 按 MigratedFamilyAnalyzerGateTests.Family_Theme_Assets_Have_No_Theme_Consumption_Diagnostics 过滤通过 336/336，git diff --check 通过。像素检查为 1 倍缩放。

### 2026-12-18 Segmented 与 Rate（201–203）

- 已实施、已验证，已提交。Segmented 将背景、阴影、边框、厚度和圆角统一为 Indicator 前缀，保留只读 EffectiveIndicatorCornerRadius。局部字典的颜色与阴影字符串原分别触发 IBrush 和 BoxShadows 的 InvalidCastException。主题在写入强类型属性前转换资源值，非法文本安全处理，保留可变画刷和动态回退。三种设计语言的外部 AXAML + Headless 分别通过 21 项，含选择切换、清除、应用样式、本地值、绑定、强类型资源、模板读取及有效圆角。
- Rate.Value、DefaultValue、DisplayValue 与 RateValueChangedEventArgs 的前后值使用 double?。只读显示值合并预览和提交，事件分别报告。仅首次初始化且无值无绑定时应用预设。旧版重入观察顺序为评分 4、表单 4、评分 3.5、表单 4，清空得到 0。修复后依次报告评分 3.5、4 和一次表单 4，清空为 null。外部编译 AXAML + Headless 通过 40 项，含真实半星点击、更正后一次回写、同值预览、空隙退出、跨星取消、方向键、只读、样式与延迟绑定、重挂和重套。输入 5.9 后有效值和双向源均为 5，源写入包括原始输入和一次规范化。同步 Gallery、性能工具和文档。
- dotnet build src/AtomUI.Controls 与 src/AtomUI.Desktop.Controls -f net10.0 --no-restore --no-dependencies 零警告零错误。临时项目清理后，首次单独构建性能工程时遇到并行迁移中的 Mentions 新旧二进制不一致。使用已包含本批修改的性能产物分别运行 --verify-rate-states、--verify-segmented-states 通过。dotnet test tests/AtomUI.Generator.Tests -f net10.0 --no-restore --no-build 按 MigratedFamilyAnalyzerGateTests.Family_Theme_Assets_Have_No_Theme_Consumption_Diagnostics 过滤通过 336/336，git diff --check 通过。后续合并构建再次核对性能工程。

### 2026-12-18 Badge 与 Steps（204–206）

- 已实施、已验证，已提交。CountBadge、DotBadge 经 AbstractOverlayBadge 继承七组输入，保留桌面 IsBordered 默认 true，RibbonBadge 单独实现。三者的只读 IsEffectiveBadgeVisible 跟随挂载、目标、祖先、显示请求、内容与装饰层，退出开始即为 false。改前只隐藏目标后仍有一个可见装饰器，改后为 0。独立编译 AXAML + Headless 的 dotnet run --no-restore 通过 93 项，含双向源零回写、零值与自定义内容、外环样式、快速反转、模式切换无假通知、无装饰层、换目标、重挂和旧目标弱引用释放。GC 验收在提交渲染帧后进行。外部派生输入验证通过，挂载派生控件需注册主题，沿用 249 的正式注册验证。Mobile 保留自身默认无描边和目标转移的后续适配，本轮只核对源码。
- Steps 新增只读 EffectiveOrientation，步骤项、方向伪类和两级面板共用实际值，保留八组继承属性，去掉 StepsItem.Owner 隐藏声明。改前 Panel 请求竖向时实际已横排，伪类却为 :vertical。独立编译 AXAML + Headless 通过 92 项，含 Panel 切换、双向请求零回写、外部绑定、x:Static、逐项布局、状态回退、键鼠请求和移除再用。已更新文档。
- dotnet build src/AtomUI.Controls、src/AtomUI.Desktop.Controls、tools/performances/AtomUI.Performance 均为 -f net10.0 --no-restore --no-dependencies，合并构建零警告零错误，201–203 提到的 Mentions 构建时序问题已解除。临时项目清理后分别复验 --verify-badge-states、--verify-steps-states、--verify-rate-states、--verify-segmented-states 通过。dotnet test tests/AtomUI.Generator.Tests -f net10.0 --no-restore --no-build 按 MigratedFamilyAnalyzerGateTests.Family_Theme_Assets_Have_No_Theme_Consumption_Diagnostics 过滤通过 336/336，git diff --check 通过。

### 2026-12-18 弹层、选择与输入联验（#145、#148–149、#152–153、#155–156、#178–182、#180-T、#212、#233–235）

- #149 Popup.Placement 为唯一请求位置，PopupPlacementStrategy 默认 Enhanced，另可选 Native。保留独立 Flyout.RequestedPlacement 转发语义。显式 Custom 调用由 2 次降到 1 次，Top 箭头深度补偿后偏移 9，10 DIP 阴影下原生 5、覆盖层 9。双向绑定、运行时改策略、Pointer、翻转通知及 Tour 联动已验。#152–153 两处原始对象与模板、标题收距、字重、专用 ContentPresenter 样式命中、双语空值回落和拒绝点击。#155–156 修复零窗口直接开启与接受负值的问题，覆盖三项负值、零及正值、SideNav、禁用继承与关闭服务。原生与强制覆盖层编译 AXAML 与 Headless 测试各 87 项。
- #235 保留 GetMaskBounds，新增只读 ArrangedMaskBounds 及 TryGetMaskBounds。清除模板前原错误留存 160×78。AntDesign 36 项、PrimeNG 38 项通过，覆盖只读绑定、同帧与同尺寸换边、重套、失效及零尺寸、变换、菜单与树形菜单，PrimeNG 间距 4→8→4、ToolTip 0.5→7→0.5。8 组历史输入已检查。Desktop net10.0 重建零警告错误，清理后 `dotnet .artifacts/bin/Debug/net10.0/AtomUI.Performance.dll --verify-combobox-states --verify-flyout-states --verify-infoflyout-states --verify-menu-states --verify-popupconfirm-states` 通过，`dotnet test tests/AtomUI.Generator.Tests -f net10.0 --no-build --no-restore --filter 'FullyQualifiedName~AtomUI.Generator.Tests.ThemeAssets.MigratedFamilyAnalyzerGateTests.'` 378 通过。
- #145 展开状态默认双向，保留延迟加载，支持取消及加载失败时纠正源值。原 46 项中 17 项失败，修复后按键、点击、点外关闭、初始、VM、样式隔离 46 项及异步、上下文、Escape 等 10 项通过。#148 共用 FilledMultipleItemBg，三语言各 16 项。修复 TreeSelect、Cascader 常规 MaxTagCount 汇总标签缺失，专用输入样式命中单选、多选、Tags，Gallery 实验核对 Setter 及无代码回退。三套 Desktop 主题和 Gallery net10.0 各自定向构建通过。#089 同步将 24 处旧懒创建断言改验弹层视图复用、离树、焦点、筛选、空状态及图标显隐。移除临时工程后同一 Performance 程序 `--verify-select-states --verify-cascader-states` 通过。
- #178–182、#180-T 完成输入槽、RTL、独立清除样式、原文与数值、绑定与 Form 回填、解析及语言、实例与资源模板优先级、OutlineEdges/OutlineVisibility、搜索模板和自动化、候选优先与行数上下限（默认 2/2/1）。#212 实测 17 种宿主、第三方、绑定与模板共享。#233 四槽对象、图标和模板。#234 可空自动宽度，固定与浮动占位及语言回落。三种设计语言各 290 项主断言、277 项附件与交互断言，含 2 模式 × 6 组合像素验证及按下、焦点、延迟样式。清理后同一 Performance 程序分别执行 `--verify-numericupdown-states`、`--verify-buttonspinner-states`、`--verify-input-states` 通过。
- 两组选择与输入批次清理后 `dotnet test tests/AtomUI.Generator.Tests -f net10.0 --no-restore --no-build --filter 'FullyQualifiedName~MigratedFamilyAnalyzerGateTests.Family_Theme_Assets_Have_No_Theme_Consumption_Diagnostics'` 各 336 项通过，Core.Tests 同参数筛选 ThemeTokenValueParserTests 11 项通过。以上均已清理专用验证。

### 2026-12-18 颜色与候选查询（#083–086、#110–113、#115–117）

- #083–086 ColorPicker 的 TextFormatter 支持纯色和整个渐变，独立文案取消分隔及高亮，清空与重置可恢复。四个宿主默认双向，显式或绑定 null 初始化零回写并支持重挂。六轴滑杆与确认模式的草稿行为已核对。三套设计语言各 62 项通过。
- #110–113、#115–117 AutoComplete、Mentions 等的事件、任务和加载器按请求顺序接收有效结果，验证本地、乱序、关停、退出、失败、取消、超时、空结果及 UI 线程事件次序。修复 Mentions 替换输入时原光标与新光标重复提交同词查询。实测鼠标和 Enter、预选、悬停、禁用、Escape、取消与改写、完整双字符前缀、远程和本地连续输入、防抖、实际计时、上限、过滤开关与空 Filter。三个宿主用编译 AXAML 验证弹层宽度、派生覆盖及旧模板释放。三套设计语言各 239 项通过。
- 已重建相关 Desktop、ColorPicker、主题和性能程序并删除两套临时工程。清理后 `dotnet test tests/AtomUI.Generator.Tests -f net10.0 --no-build --no-restore --filter 'FullyQualifiedName~MigratedFamilyAnalyzerGateTests.Family_Theme_Assets_Have_No_Theme_Consumption_Diagnostics'` 336 项通过，`dotnet .artifacts/bin/Debug/net10.0/AtomUI.Performance.dll` 分别带 `--verify-colorpicker-states`、`--verify-autocomplete-states`、`--verify-mentions-states` 通过。`git diff --check` 通过。

### 2026-12-18 选择查询与定位（#146–147）

- Select 优先调用 OptionsProvider，其次接收 Populating.SetOptions 的同步或任务结果，未处理走本地筛选。FilterValue 双向，OptionsLoader 保留上下文首次整源加载。迁移 IsSearchEnabled、QueryDelay、QueryTimeout、IsLoading、OptionsLoaded 与只读 Populated.Options。IsSearchClearedOnSelect 仅多选和 Tags 用户新增后清空，IsAutoScrollToSelectedOptions 通过 ListView 使用初始选中锚点。
- 外部消费程序集由 CS0117/CS1061 到编译 AXAML 和 Headless 50/50，实测键入、键盘、空值、重查、超时取消、无同步上下文、上下文切换、关闭离树、稳定键、隐藏与限选、标签和 600 项中的第 581 项滚动。未做真实系统 IME 测试。
- Controls、Desktop、AntDesign、Performance、Gallery 分别 `dotnet build <项目> -f net10.0 --no-restore --no-dependencies -v:q` 零警告错误。临时工程清理后 `dotnet test tests/AtomUI.Generator.Tests -f net10.0 --no-restore --no-build --filter FullyQualifiedName~MigratedFamilyAnalyzerGateTests.Family_Theme_Assets_Have_No_Theme_Consumption_Diagnostics` 336 项、`dotnet .artifacts/bin/Debug/net10.0/AtomUI.Performance.dll --verify-select-states --verify-cascader-states` 和 `git diff --check` 通过。

### 2026-12-18 ListBox 生命周期与实时筛选（#213–214）

- 在 Avalonia 准备与选择完成后分派 OnItemPrepared，行回收和面板更换使用配对释放，保留直接行绑定及模板。IsLiveFilteringEnabled 默认 true，按引用弱订阅并区分重复位置，增量维护结构，处理重入与 CandidateList 活动项失效。同步 Gallery 可编辑示例、四种语言与文档。
- 原来 red→green 后计数仍为 1，修复后独立 `dotnet run --no-restore` 编译 AXAML 与 Headless 596 项通过，含 260 轮随机列表与订阅核对、虚拟及普通面板切换 55 次准备、55 次清理、38 次复用、0 遗漏。脱挂、异常、重入、旧数据与旧行弱引用、显式模板和 DisplayMemberBinding 已验。1000 项离屏单项变化重评 1 次，全量为 1000 次。独立 `dotnet publish -c Release -r osx-arm64 -p:PublishAot=true -m:1` 可执行程序 8 项通过，无警告。
- Desktop 和 Gallery 构建通过，删除两个临时工程与产物后 `dotnet test tests/AtomUI.Generator.Tests -f net10.0 --no-restore --no-build --filter FullyQualifiedName~MigratedFamilyAnalyzerGateTests.Family_Theme_Assets_Have_No_Theme_Consumption_Diagnostics` 336 项、`dotnet .artifacts/bin/Debug/net10.0/AtomUI.Performance.dll --verify-listbox-states` 和 `git diff --check` 通过。

### 2026-12-18 分页与开关（#102–104、#169–170）

- #102–104 PageSize=0 停用分页，恢复正数重算。核对 ListView 联动、越界、溢出及双向绑定。TotalInfoFormat、IsTotalInfoVisible 与从 1 起的闭区间占位已验。OnPageStateChanged 为默认空的受保护虚方法，重写未调用 base 也能刷新，重套模板无伪通知。
- #169–170 ToggleSwitch.StartLoading()、StopLoading() 保留绑定，覆盖实际按压与启停、SwitchKnob.IsLoading 的独立视觉、派生模板和专用样式。两侧 Offset 直接只读，验证外部写入拒绝、动画逐帧、重套和关闭动效。
- 三套主题独立编译 AXAML 与 Headless Skia 各 199 项通过。删除专用工程与产物后 `dotnet test tests/AtomUI.Generator.Tests -f net10.0 --no-build --no-restore --filter 'FullyQualifiedName~MigratedFamilyAnalyzerGateTests.Family_Theme_Assets_Have_No_Theme_Consumption_Diagnostics'` 336 项、`dotnet .artifacts/bin/Debug/net10.0/AtomUI.Performance.dll` 分别带 `--verify-pagination-states`、`--verify-switch-states`、`--verify-listview-states` 以及 `git diff --check` 通过。

### 2026-12-18 描述列表、轮播、流光边框与侧栏（#183、#207–210、#245）

- #183 Descriptions.ItemsSource 及注册字段改为 IEnumerable?。LabelBinding、ContentBinding 使用 BindingBase?、AssignBinding 和 InheritDataTypeFromItems。原生项直通，普通对象按引用复用两个求值器，增删移替保留未受影响单元格，最后一处引用移除、重套、换源及离树释放。Gallery 直接展示业务对象。改前两个映射均 AVLN2000，改后两种属性顺序和混合序列、重复项、多项移动、属性更新、空值及本地回退 38 项通过。缺项报索引和绑定名，刻意写错 MissingName 时两种顺序均 AVLN2000 指向 Row。
- #207 PageTransitionOverride 及公开注册字段替代旧名，预设和外部实例隔离。两次 Next、两次 Previous、四页首尾往返由 正反正反反正 修正为 正正反反正反。方向仅随本次相对请求送入桌面面板，Mobile Swiper 自有 MoveTo 与自动播放方向经只读核对。#208 CarouselPreviousButtonStyle、CarouselNextButtonStyle 同步静态标记，主题提供导航默认状态与逐实例图标，PART_PaginationHost 接受预置内容或填入内部面板。IsPreviousButtonVisible、IsNextButtonVisible 及字段公开只读。外部编译 AXAML 53 项通过，含四种专用样式与相邻隔离、四向、键盘焦点和进度、双向与空值、切换中取消、移除和重挂、有限自动播放到末页停止及追加后恢复。
- #209 去除内容与外层重复配置。ControlTheme 按分量绑定继承属性，直接边框初值由错误的 1/8 恢复 2/12。已验 Card 网格和零值、Border、DashedBorder、PixelAlignedBorder、普通 Grid、样式、单向绑定、覆盖与清除。#210 显式资源接口仅对 BorderBeamColorStop 启用，生成器新增内核契约测试由 1 败 5 过变为 6 项通过。色标按逻辑控件及对象身份持有，换源保留同一色标的虚假通知 2→0。旧版第二宿主加入红变蓝、退出变透明，现双顺序、重套、重复引用、增删改移、绑定、资源变化、卸载和回退通过。独立编译 AXAML + Skia 46 项，1 倍红/蓝主色 1345/693 像素，2 倍验证面积增长。
- #245 SplitView 修复关闭后 VM 仍 true 和隐藏输入框继续接收文本，Avalonia 12.2.2 的基类轻触关闭订阅通过 FixedMemberReflection 集中释放。84 项 Headless 检查含四模式四方向、Escape 与返回路由、指针跨区和捕获丢失、Popup、显式绑定、取消与重套。关联 #244 Drawer 61 项已过，含四向、三级推移、窗口和局部宿主、空值、重挂、手柄、焦点和旧回调，跨仓消费另验。Controls、Desktop、三主题与性能程序各 `dotnet build <项目> -f net10.0 --no-restore --no-dependencies -m:1` 通过，清理后 ReflectionBoundaryTests 与 MigratedFamilyAnalyzerGateTests 381 项通过。
- 独立 `dotnet run --no-restore` 后以仓库产品构建链执行 `dotnet publish tests/AtomUI.Registration.Fixtures/DisplayAcceptance/DisplayAcceptance.csproj -c Release -r osx-arm64 --self-contained true -p:PublishAot=true -m:1`。运行产物 DISPLAY_AOT_PASS 98，含流光 5、轮播 53、描述 38、SplitView 2。后者通过 Inline→Overlay 后关闭策略 None 与 Back 的真实路由验证。已删除该夹具及所有专用临时工程与产物。清理后 `dotnet test tests/AtomUI.Generator.Tests -f net10.0 --no-restore --no-build --filter 'FullyQualifiedName~ScopedResourceHostGeneratorTests|FullyQualifiedName~ReflectionBoundaryTests|FullyQualifiedName~MigratedFamilyAnalyzerGateTests.Family_Theme_Assets_Have_No_Theme_Consumption_Diagnostics'` 345 项通过，`dotnet .artifacts/bin/Debug/net10.0/AtomUI.Performance.dll --verify-carousel-states --verify-descriptions-states --verify-drawer-states --verify-splitview-states` 全过，`git diff --check` 通过。

### 2026-12-18 单封面、组图和共享预览类型（#186、#187、#187-T）

- ImagePreviewer.CoverIndex 改为 int?，null 跟随 CurrentIndex，显式索引固定。CoverAction 默认为 ImagePreviewCoverAction.OpenCover，按展示条目而非位图定位，保留 WaitForLoaded 期间旧条目的出现位置，已移除时退到当前目标。OpenCurrent、OpenDialog 和设置 IsOpen 仍按当前项。两种预览器继承 IsCoverMaskEnabled，控制指针或键盘提示。独立透明命中区保留手形指针，遮罩不截获输入。单封面和组图的背景默认绑定改用 ControlTheme 样式，使两种专用 Style 真实覆盖。
- ImagePreviewItem、ImageSwitchMode 移到 AtomUI.Controls.Shared/ImagePreview，命名空间 AtomUI.Controls，不保留旧类型。预览行为、内部条目和桌面宿主未下移。仅引用 Shared 的独立模型成功构造条目；外部编译 AXAML 实测 x:Type、x:Static、x:DataType、属性及双向绑定。同步工具、Gallery、架构与控件文档。已只读核对 Mobile 的 ImageViewer、ImageViewerSurface、ImageUploader 和 ImageUploaderLayout，后两者仍有原命名空间别名，消费新版包时需一并迁移，未修改或发布移动仓库。
- 变更前 90×70 封面、32×30 图片在遮罩关闭后左留白点击打开 0 次，固定第 1 张却打开第 2 张。改后独立 `dotnet run --no-restore` 原生窗口 56 项、Headless 中切换到覆盖层能力并提供 VisualLayerManager 的独立进程 57 项通过，按 DialogOpened 计数。覆盖左右留白、中心、间隙、手形、触控、键盘、焦点与指针目标、显隐、红蓝专用样式、动效开关与完整过渡、重复引用、换序、移除、失败、等待、换源及空集合。覆盖层使用真实控件和模拟平台能力，未在浏览器执行。
- Shared、Controls、Desktop、Performance 及 Gallery 各 `dotnet build <项目> -m:1 -f net10.0 --no-dependencies --no-restore -v:q` 通过。删除模型和控件临时工程及产物后 `dotnet .artifacts/bin/Debug/net10.0/AtomUI.Performance.dll --verify-imagepreviewer-states` 与 `dotnet test tests/AtomUI.Generator.Tests -f net10.0 --no-build --no-restore --filter FullyQualifiedName~MigratedFamilyAnalyzerGateTests.Family_Theme_Assets_Have_No_Theme_Consumption_Diagnostics` 336 项通过。Performance 无独立 --verify-upload-states 参数，误启动的该命令已停止，未计作 Upload 验收。Upload 同步依赖通过桌面包编译。`git diff --check` 通过。

### 2026-12-18 追加回收验收（#213、#222）

- 新增只替换虚拟面板且保留外层模板的场景，发现滚动锚点持有旧行。#213 当时暂转回待验证，注销与回收复验见后续记录。

### 2026-12-18 · 选项、折叠、滑动交互与按钮族（18 项已实施、已验证，已提交）

- #094–097、099 三主题各 55 项。仅引用 AtomUI.Controls 的选项模型编译并运行，默认及派生工厂通过，无关返回类型按预期报 CS0508。入集合初态、选择判断、重套保留及准备回调、外框三态和共享枚举、默认模板箭头无回写、隐藏时绑定更新及标题和附加内容布局均通过。
- #171–174 三主题各 614 项。覆盖三层画刷和专用样式、独立及内嵌轨道，单值、手柄、空轨和整段在三种模式下松手和捕获丢失，预览恢复、边界吸附、绑定和表单，阶段虚方法及事件去重、嵌套和原始 Thumb 事件、重套和失效只结束一次。独立轨道 AddOwner 漏掉强制转换时可读到外部改写的数组，已统一快照，并验证排序、裁剪、去重、非有限值、边界变化、反转、键盘和自动化。共享开关统一为 IsVisualFeedbackEnabled，保留 Token 与 InteractionEffect 名称，覆盖四种开关组合、继承、None、清除、取消、卸载、禁用及焦点和值。
- #158、161–168 公开 IsIconVisible，验证两个图标按钮只读状态、可覆盖命中与移出排除区释放。LoadingIcon、模板、显式空、Style 和 Semantic 编译断言等共 92 项。两段最终颜色变体、副段独立命令、DropdownButtonPopupWidth 四值、共享换主等 98 项。宿主转发、Launcher 键盘和指针启动、取消、改回、卸载与异常，回顶目标单双向、重挂和真实回顶共 71 项。
- 临时验证工程已移除。Controls、Desktop、ColorPicker、Performance 按需执行 `dotnet build <项目> -f net10.0 --no-restore --no-dependencies -m:1`。执行 `dotnet .artifacts/bin/Debug/net10.0/AtomUI.Performance.dll --verify-<控件>-states`，slider、switch、button、checkbox、radiobutton、optionbuttongroup、collapse、expander、colorpicker、dropdownbutton、splitbutton、floatbutton 通过。清理后执行 `dotnet test tests/AtomUI.Generator.Tests -f net10.0 --no-build --no-restore --filter 'FullyQualifiedName~MigratedFamilyAnalyzerGateTests.Family_Theme_Assets_Have_No_Theme_Consumption_Diagnostics'` 336 通过，按钮族同命令筛选 `FullyQualifiedName~ReflectionBoundaryTests|FullyQualifiedName~AtomUI.Generator.Tests.ThemeAssets.MigratedFamilyAnalyzerGateTests.` 381 通过。git diff --check 通过。

### 2026-12-18 · 头像、图片状态与瀑布流（5 项已实施、已验证，已提交）

- #138–141 统一 IImageLoadControl、AsyncImage、Avatar 三个图片状态，解除对 Avalonia 生命周期的遮蔽。旧版同一已挂载实例控件读取 IsLoaded 为假，转为 Control 为真。新 IconSize 支持显式、Size 一半和主题档位。MaxVisibleCount、OverflowTrigger 和组成员专用样式覆盖主行与弹层，计数头像保持独立。实际焦点输入复现标准弹层抢焦点后立即关闭，仅 Focus 模式改用 Transient。独立编译 AXAML + Headless 的 80 项通过，包括加载、回退和清空、控件生命周期、主题与尺寸恢复、折叠迁移、相邻组、键盘和三种触发。
- #241 Masonry 在完成排列时保存原始 Item，用 GetLayoutSnapshot() 查询有效只读记录，按数据和容器身份、顺序、有效列及跨度合并事件。Gallery 按 Item 比较后写回。旧程序集缺少查询时报 CS1061，独立消费工程 Headless 23 项通过，包括同值不同引用替换、空数据项、只读和旧记录、隐藏与整行、晚订阅、回调重入、重套和卸载。
- 构建 Controls、Desktop、ColorPicker、Performance 和 Gallery，逐项 `dotnet build <项目> -m:1 -f net10.0 --no-dependencies --no-restore` 均 0 警告 0 错误。临时工程已移除。清理后 `dotnet .artifacts/bin/Debug/net10.0/AtomUI.Performance.dll --verify-avatar-states` 通过，`dotnet test tests/AtomUI.Generator.Tests -f net10.0 --no-restore --no-build --filter 'FullyQualifiedName~MigratedFamilyAnalyzerGateTests.Family_Theme_Assets_Have_No_Theme_Consumption_Diagnostics'` 336 通过，git diff --check 通过。

### 2026-12-18 · ComboBox 与 ListBox 锚点复验（新增 2 项并恢复 #213 已验证）

- #221 SelectionCommitted 只报告实际确认，覆盖键盘、鼠标、触摸、预编辑、重入、重复值、SelectedValueBinding 表单写回与清空。#222 DropDownItemTemplate 支持样式、动态和局部值、回退与选中区隔离，同时修复自带容器重挂和弹层列表及空态的专用样式。旧版本确认字段返回 City，字符串显示类型名，换面板后旧行存活。外部编译 AXAML net10.0 Headless Ant Design 87/87，覆盖双根与覆盖层，IME 通过 PreeditText 模拟。osx-arm64 NativeAOT 发布无告警，6/6。
- #213 与 #222 在虚拟面板切换到普通面板且宿主存活时复验，旧模板、旧源和旧行全部可回收。Avalonia 旧面板本身在活动宿主存活期间仍可达。已同步 Gallery、多语言、文档及语义路径。移除临时外部工程和产物后，`dotnet test tests/AtomUI.Generator.Tests -f net10.0 --no-restore --no-build --filter FullyQualifiedName~MigratedFamilyAnalyzerGateTests.Family_Theme_Assets_Have_No_Theme_Consumption_Diagnostics` 336/336，`dotnet .artifacts/bin/Debug/net10.0/AtomUI.Performance.dll --verify-combobox-states --verify-listbox-states` 双通过，git diff --check 通过。

### 2026-12-18 · 可选文本、链接与时间轴（5 项已实施、已验证，已提交）

- 外部编译 AXAML 与真实输入三主题各 49 项。#128 区间、内联、绑定、复制成功、无剪贴板、无选区、拦截、写入异常与链接 GalleryKit 的 GallerySelectableTextBlock.cs 菜单。#129 内联字符串、Content 绑定、模板原始数据与自定义控件、语义样式、自动化、按键、鼠标、已处理 Click 与命令。#130 显式项和 ItemsSource 独立节点、反向、清空、复用及释放。#131 AXAML、Func、自定义 IIconTemplate 分实例及清除、默认旋转和空圆点。#132 三模板独立数据、业务模板隔离、TimelineItemLabelStyle 仅命中标签和空白收起。
- 临时工程已清理。执行 `dotnet test tests/AtomUI.Generator.Tests -f net10.0 --no-build --no-restore --filter 'FullyQualifiedName~MigratedFamilyAnalyzerGateTests.Family_Theme_Assets_Have_No_Theme_Consumption_Diagnostics'` 336 通过，`dotnet .artifacts/bin/Debug/net10.0/AtomUI.Performance.dll --verify-textblock-states --verify-space-states --verify-timeline-states --verify-datagrid-states` 四项全部通过，DataGrid 10000 轮 staleCommits=0。git diff --check 通过。GalleryKit 整包重编归入最后的本地包联调。

### 2026-12-18 · CheckableTagGroup（1 项已实施、已验证，已提交）

- #229 普通 ItemsControl 模板原先实例化抛错，改为与专用宿主共用选择引擎与语义样式。事件参数接收模式切换标识与完整快照，确保可以还原顺序。首轮 150 项发现普通宿主动效未同步，迁移到 CheckableTag 的 ControlTheme，删除专用宿主代码绑定。外部编译 AXAML Ant Design 178/178，覆盖两类宿主、动态模板原数据、四类初始化、重挂与弱引用释放、双向与重入、快照、差集、纯重排、样式和动效。同步 Gallery 四语种和文档。
- 清理临时工程后 `dotnet test tests/AtomUI.Generator.Tests -f net10.0 --no-restore --no-build --filter FullyQualifiedName~MigratedFamilyAnalyzerGateTests.Family_Theme_Assets_Have_No_Theme_Consumption_Diagnostics` 337/337，`dotnet build controlgallery/AtomUIGallery -f net10.0 --no-restore --no-dependencies -v:q -m:1` 零警告错误，相关 git diff --check 通过。

### 2026-12-18 · 消息、标签、滚动文本和单选组（6 项已实施、已验证，已提交）

- #218–219、228 Alert 原空白正文占 94 DIP，旧状态检查查找双标题出现 5 个失败。保留单 MarqueeLabel，说明使用 ContentPresenter 和显式默认文本模板，空白不占行，仅双行留间距。三套语言的共用主题字典分别提供 AtomUI.Alert.CloseIconTemplate、AtomUI.Tag.CloseIconTemplate，启用且按钮可用时按实例、模板、内置图标解析。Tag 对外提供只读 EffectiveCloseIcon，Tag 和 SelectTag 使用同一个 TagBaseTheme。独立 AXAML + Headless 验证动态作用域、模板优先级、显式空、独立实例、计数、GC、键盘和指针、禁用与嵌套、旧按钮、工厂空返回、重套、语义样式与撤销及通用字符串模板隔离。Ant Design 实测两行、仅说明、仅关闭按钮、仅标题为 94、64、30、40 DIP。
- #240 ScrollSpeed 为 37.5 DIP/s，RepeatSpacing 默认 NaN，三套 Token 的 MaxAutoRepeatSpacing 为 32。验证扣除 Padding 后 80、96、180、360 对应 20、24、32、32，显式距离、绑定、变速前后位置和按帧 65 DIP/s 位移、短周期、等待、旧回调、悬停、隐藏和卸载。以上四项合并三套主题各 75 项。Mobile 的 NoticeBarTheme.axaml 仍引用 MoveSpeed、CycleSpace，后续迁移需保持原速度换算，本轮未改独立仓。
- #230–231 原单选鼠标重入后组与源清空。只读 EffectiveCheckedItem 按实际位置引用通知，默认源写回且互斥完成后按序派发。扩测修复换源 Remove/Add 重算及空数据点击清空。外部编译 AXAML Ant Design 107/107，包含 C# Bind、Style、Explicit、空值与预选、等值替换、待匹配、移动删除、键盘、双订阅者顺序、Form 次数、未物化与弱释放。
- 已同步 Gallery 与文档。Controls、Desktop、三主题、ColorPicker、Performance、Gallery 按需逐个 `dotnet build <项目> -m:1 -f net10.0 --no-restore --no-dependencies` 均 0 警告 0 错误。外部工程移除后 `dotnet .artifacts/bin/Debug/net10.0/AtomUI.Performance.dll --verify-<控件>-states` 的 marqueelabel、select、cascader、radiobutton 均通过，`dotnet test tests/AtomUI.Generator.Tests -f net10.0 --no-build --no-restore --filter FullyQualifiedName~MigratedFamilyAnalyzerGateTests.Family_Theme_Assets_Have_No_Theme_Consumption_Diagnostics` 337/337，git diff --check 通过。

### 2026-12-18 · 分组、加载提示及结果页（3 项已实施、已验证，已提交）

- 外部正式 AXAML 与 Skia 三主题各 207 项，共 621 项。#217 HeaderTitleTemplate 可选，保留字符串及 Group 自动化名称，PART_HeaderContent 接受 Control，覆盖不同容器、缺失或隐藏、对齐、RTL、窄宽截断、厚度与边距、四种专用样式、重套及回收。1×/2× 标题缺口边框像素均为 0，缺口外仍可见。
- #236 修正无尺寸 14×14、单边 17×36、移除模板仍持旧图标。直传、模板及绑定按 20、17→25 正方形，显式 27×51 保留，预留 51 方位。动画由 45 变为 68 后中心跟随到 34，验证停止重启、复用、回收和样式。#237 八状态默认资源来自共享 ResultTheme，各语言使用本地 Token，应用、页面与实例资源动态回退，显式空、空模板和错误模板、Icon 优先、外部槽重套、按钮交互、宽高归零与弱引用均通过。
- 临时工程已删除。清理后 `dotnet test tests/AtomUI.Generator.Tests -f net10.0 --no-build --no-restore --filter FullyQualifiedName~MigratedFamilyAnalyzerGateTests.Family_Theme_Assets_Have_No_Theme_Consumption_Diagnostics` 337 通过，`dotnet .artifacts/bin/Debug/net10.0/AtomUI.Performance.dll --verify-groupbox-states --verify-spin-states --verify-result-states --verify-listview-states --verify-datagrid-states` 均通过，10000 轮 staleCommits=0，git diff --check 通过。

### 2026-12-18 · 选项按钮组（2 项已实施、已验证，已提交）

- #135、137 原外部代码 CS1061、CS0246、CS0103，更新为 OptionChecked 冒泡、OptionCheckedEventArgs.Option/Index 和只读 GroupPosition（Single、First、Middle、Last）。同步 Gallery 订阅、主题和文档。外部编译 AXAML 85/85，含初选延迟、直接按钮与数据项、重复、清空、重套、实际鼠标与空格、选择器四种位置、增删移动、双方向、脱组、非对称原值与有效圆角。
- Controls、Desktop、Performance、Gallery 分别 `dotnet build <项目> -f net10.0 --no-restore --no-dependencies` 0 警告错误，删除外部项目及产物后 `dotnet test tests/AtomUI.Generator.Tests -f net10.0 --no-build --no-restore --filter FullyQualifiedName~MigratedFamilyAnalyzerGateTests.Family_Theme_Assets_Have_No_Theme_Consumption_Diagnostics` 337/337、`dotnet .artifacts/bin/Debug/net10.0/AtomUI.Performance.dll --verify-radiobutton-states`、相关 git diff --check 均通过。

### 2026-12-18 · 菜单体系（4 项已实施、已验证，已提交）

- #223–226 旧版 Move 越界丢失子项、分组键盘停留与残选、深层菜单和树未接收更新均已复现和修复。完成只读 Children、MoveTo 预校验及双端重入、MaxVisibleRows/MaxPopupHeight 继承与实际模板高度、逻辑 Closed 与物理 CloseCompleted、共享 CloseAsync、跨组键盘及动态容器主题。实测编译 AXAML + Headless 四组 99、80、54、9 项，含重挂后六个旧宿主、主题和呈现器弱引用释放。单帧内移除即关窗并保留孤立行时，Avalonia 的 CompositionDrawListVisual 可能暂留旧渲染树。未改上游框架。
- 临时工程及转储已清除。`dotnet .artifacts/bin/Debug/net10.0/AtomUI.Performance.dll --verify-menu-states` 通过，menu、dropdownbutton 的 paired.baseline_imports 通过，未进行完整跑分。`dotnet test tests/AtomUI.Generator.Tests -f net10.0 --filter 'FullyQualifiedName~ReflectionBoundaryTests|FullyQualifiedName~AtomUI.Generator.Tests.ThemeAssets.MigratedFamilyAnalyzerGateTests.' --no-build --no-restore` 382/382，相关运行库及 Views 注释检查和 git diff --check 通过。

### 2026-12-18 · 空态（2 项已实施、已验证，已提交）

- #238 原同时指定预设与内容抛 InvalidOperationException。Image、SvgMarkup、SvgPath、PresetImage 可并存，按序解析，IsImageVisible 隐藏时释放呈现输出，输入与绑定保持。同步 EmptyStateVerification、Gallery、模板和文档。#239 新增 IsDescriptionSpaceReserved，说明默认收起空白，预留使用真实行高。原空白仍占高度，嵌套分类样式还把说明和页脚固定成 55 DIP。Avalonia 12.2.2 的终端类型选择器会丢失嵌套条件。EmptyImageStyle 在 AXAML 初始化时为两个直接分类选择器补齐既有图片标记，保留激活与撤销。独立编译 AXAML + Headless/Skia，三种语言各 43 项，说明与保留行均 22 DIP，样式覆盖为 37，图片分类 42/55，移除类后恢复。含动态回退、无效 SVG 诊断与恢复、未选来源、语言默认值、绑定、离树、重套、旧部件和内容弱引用。
- 独立最小消费程序 `dotnet publish -c Release -r osx-arm64 --self-contained true -p:PublishAot=true` 后运行输出 DISPLAY_AOT_PASS 16，覆盖 Empty 激活及撤销、Tag 和 Alert 模板图标、MarqueeLabel 及 Result 八个资源键，零警告错误。临时程序、发布目录与专用产物已删除。
- Controls、Desktop、ColorPicker、Performance、Gallery 各执行 `dotnet build <项目> -m:1 -f net10.0 --no-dependencies --no-restore` 通过。修复准入检查指出的内部布尔命名和 XML 注释后，清理复验 `dotnet .artifacts/bin/Debug/net10.0/AtomUI.Performance.dll --verify-<控件>-states`，empty、steps、progressbar、imagepreviewer、carousel、combobox、listbox、dropdownbutton、flyout、popupconfirm、textblock、select、drawer、splitview 均通过。`dotnet test tests/AtomUI.Generator.Tests -f net10.0 --no-build --no-restore --filter FullyQualifiedName~MigratedFamilyAnalyzerGateTests.Family_Theme_Assets_Have_No_Theme_Consumption_Diagnostics` 337 通过，git diff --check 通过。

### 2026-12-18 · 顶部导航与面包屑（2 项已实施、已验证，已提交）

- #093 三套主题编译 AXAML，重构前后悬停、选中、禁用、行高、圆角、间距、指示条输出逐项一致。九个自定义资源键动态覆盖每种语言 14 项通过。#220 旧版错误已复现，54 + 12 项动态模板、移动与弱引用检查通过。另有 12 项验证 Gallery 的 TopNavItemStyle、键还原和三类面包屑条目。已同步四处翻译与文档。历史输入 control-properties 直链旧 TopNavItemTheme，已在 paired.py 限定该文件映射，control-properties 和 breadcrumb 的 baseline_imports 均通过。
- Desktop、三套语言及 Performance 构建零警告错误。清除临时工程、历史输入与专用产物后，`dotnet test tests/AtomUI.Generator.Tests --framework net10.0 --filter 'FullyQualifiedName~ReflectionBoundaryTests|FullyQualifiedName~AtomUI.Generator.Tests.ThemeAssets.MigratedFamilyAnalyzerGateTests.' --no-build --no-restore` 382/382，`dotnet .artifacts/bin/Debug/net10.0/AtomUI.Performance.dll --verify-breadcrumb-states` 通过，注释及 git diff --check 通过。

### 2026-12-18 · 页签宿主与对齐（2 项已实施、已验证，已提交）

- #142 原线型居中时两侧附加内容从 x=0/587 移到 162/424。TabStripAlignment 的 Start、Center、End 仅对齐两侧之间的 PART_TabsContainer，滚动居中独立。#144 尺寸由宿主配置，项使用内部 EffectiveSizeType。线型 TabStrip 内边距统一通过主题 Setter 与 TemplateBinding 投射。同步四种主题、两组 Gallery 四语种及文档。
- 外部编译工程 Ant Design、Shadcn、PrimeNG 各 497/497，共 1491 项。四型、四向、RTL/LTR、不等宽附加内容、溢出、添加按钮、宿主切换与弱释放、独立项及三档图标、标题、内边距均通过。标题字号资源缺失时四型均恢复 Avalonia 默认 12，两种项的 SizeType 均按预期报 AVLN2000。
- Desktop、Performance、Gallery 分别执行 `dotnet build <项目> -f net10.0 --no-restore --no-dependencies -m:1` 零警告错误。清理临时工程和产物后，`dotnet test tests/AtomUI.Generator.Tests -f net10.0 --no-build --no-restore --filter FullyQualifiedName~MigratedFamilyAnalyzerGateTests.Family_Theme_Assets_Have_No_Theme_Consumption_Diagnostics` 337/337，`dotnet .artifacts/bin/Debug/net10.0/AtomUI.Performance.dll --verify-tabcontrol-states --verify-radiobutton-states --verify-listbox-states --verify-combobox-states --verify-cascader-states` 五项通过，src 注释及 git diff --check 通过。

### 2026-12-18 · 滚动条与滚动宿主（2 项已实施、已验证，已提交）

- #215 复现 Lite 关闭自动隐藏或延迟收起时原生 IsExpanded 仍为 true、透明度却为 0，以及拖动中重套模板后持续展开。修正主题条件，在旧模板仍连接时释放拖动捕获。保留原生计时和唯一只读状态源，`AbstractScrollBar.OnIsExpandedChanged(bool oldValue, bool newValue)` 只在实际改变后通知一次。覆盖 500/2000、150/250、零延迟、40 ms 短停、不调用 base 的 10 次回调、绑定、拖出、失捕与重挂。整页移出时局部样式如先解除，当次收起等待回到原生默认 2 秒，本地设置的 250 ms 仍生效。两种情况均已实测并文档化。
- #216 由 ScrollBar 导出 `ScrollBarTrackStyle` 和 `ScrollBarThumbStyle`。公共模板各命中一个，Indicator 私有模板零个，标记 Optional。独立、分轴、指定宿主、嵌套、兄弟隔离、三态像素、动态资源与撤销通过，34 DIP 拖动得到垂直/水平偏移 294.23/89.18，翻页 112/252。同步 ScrollViewer 五篇文档及导航。
- Ant Design、PrimeNG、Shadcn 各 430 项临时验收、9 项独立编译文档示例、40 项快拖重挂、20 项样式解除，共 1497 项通过。清理临时工程及产物后，`dotnet test tests/AtomUI.Generator.Tests -f net10.0 --no-build --no-restore --filter 'FullyQualifiedName~MigratedFamilyAnalyzerGateTests.Family_Theme_Assets_Have_No_Theme_Consumption_Diagnostics|FullyQualifiedName~SemanticPartGeneratorTests.Generates_Public_Semantic_Style_Types_With_Owner_And_Fluent_Route|FullyQualifiedName~SemanticPartGeneratorTests.Generates_Implicit_Root_Declared_Parts_Constants_And_Package_Registration'` 339/339，Performance 重建零警告错误，`dotnet .artifacts/bin/Debug/net10.0/AtomUI.Performance.dll --verify-scrollviewer-states` 通过。源码注释、文档链接和 git diff --check 通过。

### 2026-12-18 · 跨仓构建、译文审校与首次打开复现

- Release 验证执行 `dotnet build src/DesignLanguages/AntDesign/AtomUI.Desktop.Controls.Themes.AntDesign -c Release -m:1` 和 `dotnet build src/AtomUI.Desktop.Controls.DataGrid -c Release -m:1`，两者均生成 net8.0、net10.0、net11.0，零警告、零错误。
- 早期联调中 GalleryKit 的两处 Skeleton 旧属性导致 AVLN2000，已迁移到 IsShimmerEnabled。Gallery 测试触发 ATOMUILOC007，用户人工确认巴西葡萄牙语 Search 为 “Pesquisar”，InvalidDate 为 “Insira uma data no formato esperado e dentro dos limites permitidos.”，两处 XLIFF 均为 final。语言包检查通过，未改审校门槛。
- 仅使用本地 NuGet 源。早期 Debug 打包沿用了 Release 的多目标还原结果，出现 NU5128。重新执行 `dotnet build src/DesignLanguages/AntDesign/AtomUI.Desktop.Controls.Themes.AntDesign -c Debug -f net10.0 -m:1`，对生成器、语言、原生、Core、图标、共享、基础、桌面及 Ant Design 设计语言和两套主题共 11 个项目执行 `dotnet pack <项目> -c Debug --no-build --no-restore -p:AtomUIVersion=6.4.0-preview.2.apireview.1218.3 -o "$feed"`，无打包警告。这里的 `$feed` 表示临时本地包源。
- GalleryKit 使用 `-p:AtomUIBuildVersion=6.4.0-preview.2.apireview.1218.3 -p:GalleryKitVersion=6.4.0-preview.5.apireview.1218.4 -p:AvaloniaBuildVersion=12.2.2 -p:RestoreAdditionalProjectSources="$feed"`。执行 `dotnet test tests/AtomUI.GalleryKit.Desktop.Tests -f net10.0 --filter 'FullyQualifiedName~GalleryWorkspaceViewModelAppearanceTests|FullyQualifiedName~GalleryShowCaseRuntimeOptionsTests|FullyQualifiedName~SemanticPartTargetResolverTests'` 12/12，分别执行 `dotnet pack <项目> -c Debug -o "$feed"` 生成 Desktop 与 Generator 两个包。正式版本、源配置和跨仓依赖方式未改。
- #061、#244 旧试包 .3 能读取生成的 Alert 源码片段，行号开关正常，但在无预置装饰层的 Avalonia.Controls.Window 首次打开时，事件已处理而 IsOpen 回到 false。实际跟踪到首次安装作用域图层会同步卸载、重挂宿主，卸载处理会清掉刚创建的内容。AtomUI.Window 已有图层，无此问题。GalleryKit .4 在记录焦点和填入内容前完成图层解析。临时诊断程序在两类窗口均验证首次打开、关闭、再次打开和打开时卸载。直接调用 csc 做诊断时出现两条 CS1701（AvaloniaEdit 与 xUnit 的引用版本统一），正式 NuGet 消费另行核验。

### 2026-12-18 · 最终模块定向复验

- `dotnet test tests/AtomUI.Generator.Tests -m:1 --framework net10.0 --no-restore --filter 'FullyQualifiedName~ReflectionBoundaryTests|FullyQualifiedName~MigratedFamilyAnalyzerGateTests.Family_Theme_Assets_Have_No_Theme_Consumption_Diagnostics|FullyQualifiedName~OwnTokenReferenceAnalysisTests|FullyQualifiedName~ThemeAssetRegistrationTests|FullyQualifiedName~TypeMapIntegrationTests|FullyQualifiedName~TypeMapRegistrationGeneratorTests|FullyQualifiedName~ScopedResourceHostGeneratorTests|FullyQualifiedName~SemanticPartGeneratorTests|FullyQualifiedName~ThemeAssetConsumptionAnalyzerTests|FullyQualifiedName~LocalValueVisualWriteAnalyzerTests|FullyQualifiedName~ScopedTokenReadAnalyzerTests|FullyQualifiedName~VisualLiteralAnalyzerTests|FullyQualifiedName~CompiledThemePackageWriterTests|FullyQualifiedName~ThemeSchemaGeneratorTests|FullyQualifiedName~TokenResourceKeyGeneratorTests' -v:minimal`，756/756 通过。
- `dotnet test tests/AtomUI.Core.Tests -m:1 --framework net10.0 --no-restore --filter 'FullyQualifiedName~ThemeSchemaRegistryTests|FullyQualifiedName~ControlTokenIdentityOwnershipTests|FullyQualifiedName~MotionGateTests|FullyQualifiedName~MotionSettleTests|FullyQualifiedName~CompiledThemeManifestTests|FullyQualifiedName~DenseThemeCompilerTests|FullyQualifiedName~DesignLanguageCompilationTests|FullyQualifiedName~OwnerTokenResourceTests|FullyQualifiedName~OwnerTokenSetTests|FullyQualifiedName~ThemeResourceLookupPerformanceTests|FullyQualifiedName~ThemeContextResourceBridgeTests|FullyQualifiedName~ThemePublishDeltaTests|FullyQualifiedName~ThemeTokenResolverTests|FullyQualifiedName~ThemeTokenResourceProviderTests|FullyQualifiedName~ThemeTokenValueParserTests|FullyQualifiedName~TokenResourceBinderPublishTests|FullyQualifiedName~TokenResourceExtensionTests|FullyQualifiedName~TransitionDurationTests' -v:minimal`，162/162 通过。
- `dotnet test tests/AtomUI.Controls.Shared.Tests -m:1 --framework net10.0 --no-restore --filter 'FullyQualifiedName~ListCollectionViewEntryProjectionTests|FullyQualifiedName~ListCollectionEntryStoreTests|FullyQualifiedName~GenerateDataMemberAccessorsTests' -v:minimal`，29/29 通过。
- `dotnet test tests/AtomUI.DesignLanguages.Parity.Tests -m:1 --framework net10.0 --no-restore --filter 'FullyQualifiedName~SampleParityTests' -v:minimal`，3/3 通过。
- 以上四组共 950 项，零失败、零跳过。另执行 `PYTHONDONTWRITEBYTECODE=1 PYTHONPATH=scripts/verification:scripts/verification/tests python3 -m unittest test_listview_performance`，5/5。历史基线缺失的负例输出 Git 的 “Needed a single revision”，用例按预期通过。
- `dotnet .artifacts/bin/Debug/net10.0/AtomUI.Performance.dll --verify-drawer-states --verify-splitview-states --verify-scrollviewer-states --verify-empty-states --verify-skeleton-states` 五组状态检查均通过。此处测试数只计本次选测，不与前述有重叠的批次累加。

### 2026-12-18 · #248 原生桌面注册与裁剪复验

- 前述注册夹具的 26 项运行使用 Headless 后端。按注册夹具要求补验真实 macOS 窗口。设置 Homebrew 和 OpenSSL 的库搜索路径后，运行 `dotnet publish -m:1 -p:FixtureRealDesktop=true tests/AtomUI.Registration.Fixtures/Complex/Complex.csproj -c Release -r osx-arm64 --self-contained true -p:PublishAot=true -o "$out"`，直接启动 `"$out/AtomUI.Registration.Fixtures"`。原生窗口及标题栏模板执行，程序完成 28 项 PRODUCT_CHECK，输出 PRODUCT_PASS selected，正常关闭，进程退出码 0。
- 验证自有键与控件作用域全局键的独立引用、仅扩展触发、仅引用有效全局键时的描述符保留、装箱键覆盖/动态替换/移除、绑定回退、跨包 ResourceInclude、语义元数据、私有适配、模板和暗色主题更新。第三方夹具的五个外部引用专用 FixtureValue 仍各产生一条 ATOMUIGEN042，未屏蔽。未产生 IL 裁剪或 NativeAOT 警告。

### 2026-12-18 · Drawer、GalleryKit 源码宿主与两仓联验（#244 已实施、已验证，已提交）

- #244 复现跨遮罩指针误关父子两层，以及改到未挂载宿主后旧面板仍可交互。推移改为 `Dimension PushDistance`，默认父面板实际宽/高的 40%。`IsMaskVisible`、`IsCloseButtonVisible`、`IsMaskDismissEnabled` 均默认 true。跟踪活动分支、同指针按下和松开的实际命中及钉住状态，切换宿主取消旧输入和等待，保留有效打开请求。同步三套设计语言、Gallery、GalleryKit 与文档。
- 独立编译 AXAML + Headless 61 项通过。父面板 260 → 350 DIP 时推移 104 → 140，覆盖四向、同级、三级、无罩、钉住、窗口/局部切换、显式 null、等待、重挂、拖动、焦点和旧回调。Controls、Desktop、三套主题和 Performance 执行 `dotnet build <项目> -f net10.0 --no-restore --no-dependencies -m:1`，零警告错误。清理后 `dotnet test tests/AtomUI.Generator.Tests --framework net10.0 --filter 'FullyQualifiedName~ReflectionBoundaryTests|FullyQualifiedName~AtomUI.Generator.Tests.ThemeAssets.MigratedFamilyAnalyzerGateTests.' --no-build --no-restore` 381/381。Drawer、SplitView 的状态检查通过。
- 主仓使用 `-p:AtomUIVersion=6.4.0-preview.2.apireview.1218.3 -p:GalleryKitVersion=6.4.0-preview.5.apireview.1218.4 -p:RestoreAdditionalProjectSources="$feed"`，依次运行 `dotnet restore tests/AtomUIGallery.Tests -m:1`、`dotnet build controlgallery/AtomUIGallery -m:1 -f net10.0 --no-restore --no-dependencies`，零警告错误。已检查 13 个本地包及两份 Gallery 依赖清单，GalleryKit.Desktop 精确引用本轮 AtomUI.Desktop.Controls，两份清单都引用 .4。
- `dotnet test tests/AtomUIGallery.Tests -m:1 -f net10.0 --no-restore -p:BuildProjectReferences=false --filter FullyQualifiedName~AtomUIGallery.Tests.GalleryKitConsumer` 1/1。分别用 Avalonia 和 AtomUI 的 Window 实测行号列默认值、关闭与清值恢复，生成的 Alert 片段、抽屉标题、内容、关闭、冒泡重开、打开时卸载及宿主清除。清理该临时测试后，同命令以 `FullyQualifiedName~AtomUIGallery.Tests.Theme.GeneratedStartupQueryTests` 复测，生成的身份资源查询、身份校验、类型查询零分配，3/3。复编后确认程序集不含临时测试类型。

### 历史验收及分项要求

- 001–004 已在 [Message](../../../src/AtomUI.Desktop.Controls/Message/Message.cs) 和 [MessageCard](../../../src/AtomUI.Desktop.Controls/Message/MessageCard.cs) 核对。改造前旧参数调用、继承和关闭请求均无法编译。改造后 21 项临时断言和 Message 状态验证通过。临时工程已删除，清理后模块验证通过 439 项，成员布局和注释检查通过。
- 005、012 实施时核对同一消息或通知实例多次展示时的关闭范围。
- 006 保留只传标题、传标题与正文以及同时指定类型的用法。旧十参数构造中的图标、时长、进度开关、点击与关闭回调、操作区及模板改用初始化器。依赖旧签名的调用方需重新编译。
- 007 用独立消费程序集声明 Notification 的业务派生类，验证可以调用第 006 项确认的构造函数并正常创建实例。
- 009 `Type` 默认为 `NotificationType.Default`，`Expiration` 默认为 4.5 秒，`IsProgressBarEnabled` 默认为 `false`。`Icon`、`Actions`、`ActionsTemplate`、`OnClick`、`OnClose` 均默认为 `null`。接口与具体类保持相同默认值。
- 010 `Type` 默认为 `MessageType.Information`，`Expiration` 默认为 3 秒，`Icon` 和 `OnClose` 均默认为 `null`。接口与具体类保持相同默认值。
- 011 对照第 004 项验证 NotificationCard 的 AXAML 关闭请求，绑定变为 true 触发 Close，复位不重开。核对 IsClosing、IsClosed 只读及其状态变化。
- 014 将 v6.3.5 接口和模型的 `ShowProgress`、卡片及当前版本的 `IsShowProgress` 统一迁移到 `IsProgressBarEnabled`。同步更新管理器、绑定、示例、文档和验证代码。结合第 009 条核对自定义实现，避免旧属性仍能编译但管理器读到默认值。
- 016 ViewModel 和 Form 同步改用 `TimeOnly?`。旧表单若直接传入 `TimeSpan`，当前控件会将其当作空值。有效的日内时刻可用 `TimeOnly.FromTimeSpan` 转换。
- 020 同步更新共享类型、桌面程序集类型转发、`RangeDateViewer.Value` 及注册字段、范围事件参数、日期选择器和 Form 的读写路径。旧名称在 v6.3.5 已公开，类型转发无法兼容改名。使用方需迁移类型引用并重新编译，包括编译型 AXAML。
- 023 覆盖日期、时间及各自的范围选择器。验证开启和关闭确认模式时，`CancelEdit()` 均不提交草稿、不清空已确认端点，正常关闭仍遵循各控件的确认策略。
- 017、024 同步更新日期和时间选择器的四个重写方法。范围选择器任一端已有提交值时即可清除。仅有草稿或预览时不显示清除按钮。
- 025 验证外部派生类可以省略重写，也可以直接通过参数区分开始端、结束端和无活动端。日期与时间选择器分别保留箭头定位、弹层锚点及编辑端切换行为。
- 026 将 `NotifyPickerOpened()` 和 `NotifyPickerClosing()` 分别改为 `OnPickerOpening()`、`OnPickerClosing()`，移除 `NotifyPickerClosed()` 扩展点。验证打开回调在内容面板就绪后、弹层显示前执行，关闭回调能读取当前活动端点，随后由基类重置预览状态。范围仅限日期与时间选择器。
- 027–028 验证 `PickerPresenter` 的 CLR 属性和 Avalonia 注册属性对外均只读，模板仍可绑定并显示当前实例。普通关闭后可复用面板。控件释放面板时只触发一次释放回调，传入即将释放的实例。保留两个时间选择器的缓存清理，验证离树后重新挂载时可再次创建和编辑。
- 029 验证四个内置选择器的派生类仍可重写其他开放的交互回调，但不能替换内置面板工厂。直接继承 `InfoPickerInput` 或 `RangeInfoPickerInput` 的自定义选择器仍可创建自己的面板。
- 030 同步更新调用点、Gallery 示例和文档。验证三种入口对字符串单值、多值和集合的处理一致，保留列在数据源就绪前设置初始筛选的能力。
- 031 字符串入口复用 `DataGridFieldId` 的字段名校验与查询路径，保留大小写敏感规则。验证单值、多值、集合和清除筛选与强类型入口行为一致。
- 032 验证列对象、列索引、字段标识和字段名四种入口。直接传 `null` 与传入仅含一个 `null` 的集合效果一致，不能被当作空参数数组。验证空字符串、普通值与 `null` 混选及显式清除，保留数据源运算符的值类型校验。
- 033 同步更新本地筛选执行路径和 Gallery 的静态委托示例。验证行对象在前、单个可空筛选值在后，同一列多值任一匹配即可。本地筛选仍在分页前执行，远程查询仍使用数据源声明的运算符。
- 034 验证后续处理器可读取替换后的快照，外部集合修改不影响该快照。未接管时只提交一次，`Handled = true` 时跳过默认提交。空列表表示清除，含单个 `null` 的列表按第 032 条筛选空值。Gallery 的年龄筛选示例改用整体赋值。
- 035 核对表头筛选和排序的直接调用点、派生类重写及公开事件。保留现有事件参数和触发顺序，验证 `Handled` 仍阻止默认操作，程序设置筛选不重复触发 `Filtering`。
- 036 表头、单元格与列状态共用同一套冻结边界。核对列的增删、隐藏与恢复、拖动重排、横向虚拟化和 RTL 下的物理左右方向。两种配置的组合规则见第 037 条。
- 037 可用列充足时，每侧实际冻结列数取该侧配置数量与显式冻结列数的较大值。验证显式列数为零、少于、等于或多于配置数量的情形，确保左右冻结区互不重叠。
- 038 验证冻结与解冻不改变 `Columns` 的索引。冻结期间增删、拖动其他列后，解除显式冻结应保留这些调整，并重新应用第 037 条的数量规则。解除显式冻结的列仍可能按位置冻结。
- 039 与第 036–038 项合并验证。隐藏冻结列时保留 FrozenPosition，按可见列重新补足左右名额。恢复显示后按原规则重算，可见列不足时不超出可用数量。
- 040 同步更新列级 `CanUserFilter`、`CanUserSort`、`CanUserResize`、`CanUserReorder` 的引用、AXAML 和示例。命名调整保留现有属性类型及列级覆盖规则，用户操作与程序调用的边界见第 042 条。
- 041 同步更新注册字段 `IsColumnAutoGenerationEnabledProperty`、CLR 属性、AXAML 和示例。验证默认不生成列，显式开启后按数据源架构生成列，关闭时只移除自动生成的列。
- 042 分别验证表格级和列级用户操作开关。禁用相应交互后，表头手势和行拖动受限，程序仍可按列或字段设置和清除排序、筛选，修改列宽及合法的显示位置。重点排查 `Sort()`、`ClearSort()` 对表头实例和用户排序权限的依赖。
- 043 同步更新注册字段、属性名、单元格主题选择器和文档。验证仅拖动重排时高亮所属列，调整列宽时不高亮，结束或取消拖动后清除状态。
- 046 验证列声明顺序不影响筛选结果。同一字段仅有一列提供委托时，其他允许筛选的同字段列也能使用它。核对动态换列、更换字段或委托时的冲突诊断，避免静默选用第一列。
- 048 用外部派生类验证 DataGridColumnFilterEventArgs 可继承，保留 DataGridColumnEventArgs 基类及 Column、Handled 契约。按第 034 项验证整体替换 FilterValues 和只读快照语义。
- 049 同步更新 DataGrid Token 声明、三套设计语言的取值规则、排序和筛选指示器主题及文档。核对激活图标共用新键，选中行链接的颜色规则保持不变。
- 050 取消 `DatePicker.DefaultDateTime` 的绑定数据验证。核对四个选择器及第 017–021 条新增的整体和端点属性。验证默认值的绑定错误不影响有效选择，选择值的绑定错误和用户输入错误仍可正常呈现。
- 052 以 15 分钟步长手动输入 `10:18`，验证严格模式提示错误并阻止提交，宽松模式原样提交。覆盖单值、范围、显式确认与自动提交，确认面板选项仍按步长排列，打开或关闭面板不改写已有值。
- 053 以 `22:00` 至 `06:00` 验证跨午夜开关。开启后允许两个边界、午夜及夜间时刻，拒绝中午。关闭后禁止确认倒置范围。验证单侧未设置、上下限相等和动态绑定先后更新时的行为。
- 054 在允许时段 `22:00` 至次日 `06:00` 内，接受 `23:00 → 02:00` 和 `01:00 → 05:00`，拒绝端点均合法但经过白天的 `01:00 → 23:00`。按第 017 条保留单端值，补齐两端后校验完整区间。
- 055 滚动选择关闭时仅浏览。启用后，要求确认时须显式确认才提交，无需确认时正常关闭可提交有效编辑。验证滚动中不连续回写，Escape 和 `CancelEdit()` 均可撤销未提交的编辑。同步更新注册字段、内部面板、主题绑定、示例和文档。
- 056 分别验证 `Start` 和 `End`。清空只移除指定端的选择，重置只恢复该端的当前默认值，未配置默认值时清空该端。保留另一端和现有绑定，核对编辑草稿、显示与 Form 通知。验证原有无参调用和 AXAML 命令绑定仍能正确解析。
- 057 将 `InfoInputBox`、`SecondaryInfoInputBox`、`ActivatedInputBox` 分别调整为上述三个属性，保留原模板部件名。验证外部派生类能读取当前模板的输入框，切换端点后活动输入框同步更新，无活动端点时返回 `null`，重套模板时解除旧订阅。
- 058 基类完成弹层必要配置后、应用打开请求前调用 `OnPickerPopupReady()`。验证外部派生类能读取当前弹层，重套模板后不再引用旧实例，保留单值和范围输入框的交互及锚点定位。
- 059 核对 `InfoPickerInput.PopupMarginToAnchorProperty` 的注册名、CLR 包装和主题 Setter。模板将选择器的 `PopupMarginToAnchor` 传给 `Popup.MarginToAnchor`。验证实例覆盖、清除后恢复本控件的主题值，以及单值和范围模板的间距。
- 060 同步更新注册字段与主题引用，核对 Card 等使用方的圆角裁剪。保留两个开关默认关闭的行为，验证视口触发模式下文字完全离开后再次进入时才重播。
- 061 同步更新注册字段、源码抽屉和语义部件预览的调用点。验证行号栏显隐时，水平滚动条起点随之调整。
- 062 同步更新注册字段、Gallery 示例、文案和文档。验证开关与传输服务就绪时机对新旧文件的影响，已有 `Ready` 文件仍可通过 `UploadAsync()` 手动上传。
- 063 跨控件复用同一枚举。核对原开关的注册所有者、模板绑定、嵌套菜单与弹层转发。内部映射到 Avalonia 的 `ShouldUseOverlayLayer`，保留平台回退行为并在文档中说明。
- 064 校验普通和泛型入口均返回本次会话提交的结果。区分确认、拒绝、主动提交空值和宿主关闭，保留令牌取消时任务进入取消状态的语义。验证带业务值确认时可同时读取 `IsAccepted` 和强类型 `Value`，不依赖关闭后可被改写的 `Dialog.Result`。
- 065 核对 C# 位组合和 AXAML 预设名称产生相同的按钮集合。预设只组合已有标志，不生成额外按钮。验证 `None`、预设与单个按钮混用时的显示、顺序和点击行为。
- 066 核对窗口和覆盖层两种宿主中的快捷键作用域、焦点和冲突处理。自定义按钮无需指定 `StandardButtonType` 即可响应快捷键。验证同一按键最多触发一次，避免背景窗口、下层对话框或重复注册的按钮同时响应。
- 067 默认动作按 Enter / Escape 排列。`Ok` → `Ok / None`，`OkCancel` → `Ok / Cancel`，`YesNo` → `Yes / No`，`YesNoCancel` → `Yes / Cancel`，`SaveCancel` → `Save / Cancel`，`RetryCancel` → `Retry / Cancel`。验证实例、AXAML 和静态选项都能区分未设置与显式 `None`，焦点控件已处理的按键不再触发默认动作。
- 069 复用 `ShowDialogCoreAsync` 的工厂路径。验证带构造依赖的视图在 UI 线程按需创建一次，传入的 ViewModel 正确生效，调用前已取消时不执行工厂。
- 070 对齐 `MessageBox` 与 `MessageBoxOptions`。验证 `Warning` 可搭配 `OkCancel`，切换消息类型不改写按钮组合和快捷键，切换按钮组合不改写消息性质。
- 071 验证 `OkCancel` 以 Cancel 为默认按钮时，未设置 `OkButtonType` 不会使 Ok 同时成为主按钮。显式覆盖后改回 `null` 应恢复当前标准按钮外观，Enter 的目标不受影响。
- 073 移除选项对 `Optional<PathIcon?>` 的依赖。验证预设图标随消息类型切换，自定义图标优先，清空后恢复预设。隐藏期间更新图标绑定，重新显示后应呈现最新值。
- 074 同步更新 `Tour`、`TourStep`、`ITourStepOption` 和 `TourStepOption`。验证遮罩可见时开关只控制指针能否通过开孔操作目标，步骤可覆盖或恢复继承。无遮罩时底层页面仍可交互。
- 075 同步更新控件、步骤、步骤接口和数据模型的注册字段、属性及引用。验证打开引导、切换步骤或更换目标时按有效配置将目标滚入视口，关闭自动滚动不影响遮罩显隐。
- 077 同步更新 `Tour.DescriptionTemplateProperty`、数据步骤呈现逻辑、Gallery 和文档。验证未提供 Tour 级模板时回退到数据项的 `Description` 与 `DescriptionTemplate`，标题、封面和导航按钮独立呈现。
- 078 验证普通控件仍可加入操作区。实现 `ITourAction` 的控件在挂载后收到初始状态，索引、步骤数或样式变化时收到最新状态，脱离后不再接收。Gallery 的跳过按钮只需实现挂载和脱离回调。
- 079 验证仅实现标题和说明的步骤可直接使用，无目标时居中展示，未指定的行为选项继承 Tour。验证当前步骤可动态更新，切换步骤后不再响应旧数据项的通知。
- 080 同步更新 `Tour`、`TourStep`、`ITourStepOption`、`TourStepOption` 及主题中关闭图标模板的引用。验证步骤覆盖、清除后回退和共享模板分别创建图标实例。封面仍可直接提供内容或使用数据模板。
- 081 验证打开和关闭复位不触发 `StepChanged`，正常导航及程序改索引报告前后值。完成时先触发 `Finished`，再复位并触发 `Closed`。在最后一步直接关闭仍应报告 `IsFinished = false`。验证再次打开不沿用上次的完成状态。
- 082 默认各边间距保持 6 DIP，各角半径保持 2 DIP。验证统一值和非对称值下的遮罩开孔、圆角命中区域和弹层定位一致，按实际弹出方向取对应边距。
- 083 同步更名注册字段为 `TextFormatterProperty`，更新相关绑定、Gallery 示例和文档。验证两种选择器更换委托后刷新文本，设为 `null` 时恢复内置格式。
- 084 自定义文本按整个渐变生成一次，不追加分隔符，也不应用单个色标的高亮。验证移除委托后恢复默认的逐色标显示和高亮，空值仍显示 `EmptyColorText`。
- 085 验证未设置 `Value` 时应用默认值，显式空值、绑定空值和已有选择均保留，初始化不将默认值回写到绑定源。清空后重新挂载、重新应用模板或更新 `DefaultValue` 均不回填，双向绑定仍有效。
- 086 同步更新 `SpectrumAxesProperty`、面板模板及选择器到弹出面板的绑定。验证六种轴排列下横轴、纵轴和滑杆通道一致，运行时切换不改写已选颜色或编辑中的草稿。
- 089 同步更新 `CascaderOption`、`BindableCascaderOption`、`NavNode` 及分组和异步加载调用点。验证添加、替换、移除、清空和分组变更时的父引用，解绑时只清除仍指向原父节点的引用。
- 093 同步更新 `TopNavToken`、三套设计语言的取值规则、主题资源引用、Gallery 和文档。核对新键的默认值和自定义覆盖，保持各主题的悬停、选中、禁用外观及布局不变。
- 094 同步更新 `CollapseItemData` 的引用、Gallery 示例和文档。验证仅引用 `AtomUI.Controls` 即可创建数据模型，桌面 `Collapse` 仍能读取标题、初始展开状态、可用性和展开图标设置。
- 095 验证继承桌面 `Collapse` 时可复用默认容器或重写工厂返回 `CollapseItem` 子类，返回无关的 `AbstractCollapseItem` 子类时编译失败。核对自定义容器的准备和布局流程。
- 096 同步更新选择模型与 `ColorPickerCollapse` 的初始展开判断。验证数据项加入时应用初始展开，重建容器保留用户操作后的状态。每次准备完成后回调一次，核对容器、数据项、索引及默认配置。
- 097 用 `FrameStyleVariant` 替换 `CollapseStyleVariant` 和 `ExpanderStyleVariant`，同步属性注册、`CollapseItem`、相关引用、Gallery 和文档。验证 C# 可共用同一值，AXAML 写法不变，三种外观的背景、边框及分隔线保持各控件原有行为。
- 099 同步更新 `AbstractCollapseItem`、`Expander` 的属性及注册字段、`ICollapseItemData`、`CollapseItemData`、容器准备逻辑、主题绑定、Gallery 和文档。验证默认箭头不回写属性，隐藏期间更新绑定后再次显示最新图标，切换位置时标题和附加内容布局正常。
- 102 移除将零按 10 计算的回退逻辑。验证禁用时不执行除零计算或显示无效范围，恢复正数后按总数重算页数。核对首页、非整页末页和空数据，以及 `ListView` 上下分页器与集合视图的同步，通知遵循第 101 条。
- 103 同步注册字段、主题绑定、Gallery 和文档。保留本地化默认格式与 `${Total}`、`${RangeStart}`、`${RangeEnd}` 占位符。验证隐藏统计信息、禁用分页、无数据或格式为 `null` 时清空结果，恢复显示后按当前页重新计算。
- 104 验证直接派生类可省略重写，重写时可读取校正后的页码、页数、每页条数和总数。`SimplePagination` 重套模板时刷新指示文本和导航按钮，不额外调用状态回调或触发 `CurrentPageChanged`。事件规则遵循第 101 条。
- 105 同步更新 Gallery、文档及校验器引用。验证固定结果的三种取值、`Message`、`Delay` 和取消行为，普通校验器仍可将失败转为警告。核对仅有警告时允许提交，存在错误时阻止提交。
- 106 用两级配置替换 `IsHiddenItemValidationEnabled`。验证隐藏字段可在 `VisibleOnly` 下单独纳入、在 `All` 下单独排除，设回 `null` 恢复表单策略。核对策略动态切换时校验、提交与 `IsFormValid` 汇总一致，过期的异步结果不再生效。
- 107 验证纯展示行只设 `IsValueItem="False"` 即可承载普通 `TextBlock`，即使配置 `FieldName` 或使用 `ValidateScope="All"` 也不参与表单读写和校验。核对切换角色、改名、替换内容时的值登记和校验状态，保留 `FormActionsItem` 默认行为。
- 108 验证普通布局和行内布局下 `ItemSpacing` 的主题回退、零值、正值和动态切换。核对有无帮助及校验消息时的实际间距，消息完整显示，`FormItemDecorator.ItemSpacing` 仍独立控制输入控件与附加内容之间的间距。
- 109 同步注册字段、主题、绑定、Gallery 和文档，迁移标签开关时反转布尔语义。区分冒号配置和实际显示状态。验证样式与单项覆盖、隐藏标签时内容占满整行，删除按钮只在值项数超过 `MinItemCount` 时对值项显示，达到下限时保留操作列。
- 110 验证 `SetOptions` 同步与异步用法均只接纳当前请求的首次提交，忽略重复提交、乱序返回及关闭或卸载后到达的结果。验证异常、取消和超时能结束相应的加载状态，不影响更新的请求。未接管查询时保留本地筛选，配置异步加载器时沿用独立加载流程。
- 111 验证输入 `@zs` 时，手动提交和加载器返回的“张三”均保留，候选顺序与来源一致。核对本地筛选、数据源绑定、空结果及异步成功、失败、超时的事件顺序，过期请求不发布结果。
- 112 验证点击可用候选时依次触发 `OptionClicked`、`MentionInserting`、`MentionInserted`，Enter 确认只触发后两者。取消或插入失败时不触发 `MentionInserted`，修改插入文本后核对实际写入内容。预选、悬停、禁用项和按 Escape 关闭均不触发这三项事件。
- 113 同步两个控件的属性注册、引用、Gallery 和文档。验证 `MaxVisibleOptions` 默认 10 且必须为正，仅限制弹层可见行数。`QueryDelay` 默认零，作用于本地和远程查询，连续输入时重新计时。`QueryTimeout` 默认 10 秒，零或 `Timeout.InfiniteTimeSpan` 关闭超时。核对计时范围校验。
- 115 复用第 110、111 条的请求与结果验收场景，核对本地筛选、手动填充和异步加载。验证 `SetOptions(...)` 无需设置 `Cancel`，外部结果保留原顺序和本地源绑定，成功但无匹配时 `Populated.Options` 为空集合。同步更新 Gallery 和文档。
- 116 同步注册字段、查询触发条件、Gallery 和文档。验证长度阈值对本地和远程查询生效。关闭查询时停止等待中的防抖和异步请求，忽略晚到结果，保留文本编辑和 `Value` 双向绑定。核对重新启用后的查询及筛选行为。
- 117 验证单行、多行和搜索框三种模板均支持在 AXAML 设置或绑定 `PopupWidth`，运行时切换匹配输入宽度、按内容计算和固定宽度时不残留旧值。验证控件尺寸变化、派生类重写和重套模板后 `InputBox`、`CandidateList` 的引用更新与旧订阅释放。
- 118 验证单选、多选及组合 `Toggle` 模式下重复选中保持幂等，`Toggle(i)` 按源索引切换，取消最后一项时遵守 `AlwaysSelected`。选中集合未改变时不重复触发 `SelectionChanged`，无效索引和禁用行不产生意外选择。
- 119 验证切换到 `ProgrammaticOnly` 时选区保持，指针、键盘、增量搜索和全选快捷键不能改变选区，`SelectedIndex` 绑定与选择命令仍生效。`None` 下阻止重新选中并暂停 `AlwaysSelected`，恢复选择后按当前模式生效。核对第 118 条的 `Toggle` 与容器同步。
- 120 验证行事件可在 C# 和 AXAML 中直接订阅，复用同一路由事件且不重复派发。核对行与选择模型的双向同步、嵌套列表的事件来源及虚拟化容器回收。批量选择只在实际选区变化后发布一次列表级通知。
- 121 同步更新内部调用、派生控件及文档。验证排序、筛选、分页和分组后的双向转换。分组标题、无效索引、其他列表的容器和已回收的容器不能映射到源索引。被过滤、折叠或不在当前页的条目不能映射到当前视图索引。
- 122 整合 `PrepareListViewItem`、`NotifyRestoreDefaultContext` 和 `NotifyClearContainerForVirtualizingContext`，同步迁移 `SelectCandidateList` 与 `TransferListView`。验证新建和复用容器在准备回调中已具备正确的行身份、启用及选中状态，清理回调可解除旧订阅。核对键盘导航、范围选择和增量搜索。
- 123 同步注册字段、调用点、Gallery 和文档。验证每次应用模板后最多自动定位一次，执行时使用最新锚点和当前视图，常规选区变化不重复定位。核对方向键在首尾停止和循环两种行为，多选时普通方向键仅移动焦点。
- 124 同步注册字段、ListBox 与 Cascader 模板、Gallery 和文档。将现有的私有画刷方法 `HighlightText()` 改名，避免与新属性重名。验证大小写切换、空查询清除和跨 Run 匹配，保留原始文本及 Inline 对象。
- 125 更新高亮渲染中的字重比较逻辑，验证 `SemiBold` 能覆盖更粗或更细的原始字重，`null` 恢复各段原值。核对三种模式下高亮范围和实际匹配数，保留源 Inline 样式。ListBox、Cascader 的宿主配置归第 127 条评审。
- 126 验证显式区间可独立于查询文本使用，绑定在指定区间、空集合和 `null` 间切换时同步恢复对应行为。覆盖跨 Run、越界、重叠、组合字符和 Emoji 边界，核对原始内容不变，匹配状态和数量不受高亮模式影响。
- 127 将 `FilterHighlightMode`、`IsFilterHighlightBoldEnabled`、`FilterHighlightForeground` 迁移到新属性并接入高亮背景。核对列表行、级联选择器弹层及独立面板的模板传递、主题默认值和样式覆盖。验证只调整高亮外观时不重新筛选或改变匹配数量，未匹配行的显隐策略保持独立。
- 128 验证 `Select(0..5)`、`Select(^5..)` 和空区间，核对选区索引、长度、选中文本和绑定。验证复制成功、空选区、无剪贴板、`CopyingToClipboard` 被处理及写入出错时的返回值或异常，核对 GalleryBase 复制菜单。
- 129 迁移 `Text` 引用及无障碍名称回退，验证 AXAML 内联文本、`Content` 绑定、模板接收原始数据和自定义控件。核对默认文本的 `HyperLinkTextBlockTextStyle` 命中、鼠标和键盘激活、命令可用性及已处理的 `Click` 不重复执行命令。
- 130 同步更新 `PendingContentProperty`、绑定、Gallery 和文档。验证显式节点和 `ItemsSource` 两种用法，更新非空内容时复用节点。清空业务集合后保留待处理节点，反转仅改变显示顺序，设为 `null` 后释放该节点。
- 131 同步更新图标模板属性注册、`TimelineIndicator` 和 `IconTemplatePresenter` 的模板构建逻辑。验证同一模板在多个节点上分别创建图标，替换或清除模板时释放旧图标，保留待处理节点的默认旋转图标及显式 `null` 的圆点效果。
- 132 同步更新 `PendingContentTemplateProperty`、语义部件声明、`semantic-item-label` 类名与选择器路径、AXAML 模板、Gallery 和文档。验证生成的 `TimelineItemLabelStyle` 命中标签且不影响正文，空白标签不占位，三种模板分别收到原始数据，待处理节点不沿用业务项的 `ItemTemplate`。
- 135 同步更名路由事件字段为 `OptionCheckedEvent`，将参数的 `CheckedOption` 改为 `Option`，更新 Gallery 订阅和文档。验证直接声明及数据绑定两种用法下事件的容器和索引正确，重复激活同一项、重套模板及清空均不触发 `OptionChecked`，选区清空时仍触发 `SelectionChanged`。
- 137 将内部 `GroupPositionTrait` 与 `OptionButtonPositionTrait` 迁移至新命名，`OnlyOne` 改为 `Single`。同步属性注册、主题绑定及圆角计算。验证增删、移动、方向切换和脱离组时位置与有效圆角同步，样式选择器可按位置命中，原始 `CornerRadius` 不变。
- 138 同步接口、两个控件的注册字段、绑定、Gallery 和文档。验证控件与接口读取的图片状态一致，加载中、主图成功、回退图成功、最终失败和清空时的布尔值与 `LoadState` 一致。重新加载期间保留旧图不代表新请求已成功，图片状态变化不影响控件的 `IsLoaded`。
- 139 同步注册 `IconSizeProperty`，通过主题将最终图标尺寸传给图标呈现器。验证显式 `IconSize` 在切换尺寸档位时保持，清除后按最新的 `Size` 或 `SizeType` 恢复自动计算。核对组内头像、单个头像和文字头像的独立表现。
- 140 同步注册字段、弹层宿主绑定、Gallery 和文档。验证 `MaxVisibleCount` 为 `null` 时显示全部成员，调整上限后成员顺序及 `+N` 计数正确。核对三种触发方式、点击模式的键盘操作和计数头像的颜色覆盖。
- 141 新增 `AvatarGroup` 的 `item` 语义部件，目标为 `Avatar`。使用生成的 `AvatarGroupItemStyle` 编写 AXAML 示例并验证 Setter 实际命中。调整折叠上限和重开弹层时，成员样式保持一致，不影响计数头像、相邻组或已移出组的头像。
- 142 同步更新线型和卡片型的 TabControl、TabStrip 属性注册、四套主题、Gallery 和文档。验证横向、纵向及 RTL 下两侧附加内容宽度不同时的对齐，核对溢出、添加按钮及选中项在可滚动范围内的居中行为。
- 144 收回 `TabStripItem.SizeType` 的公开设置入口，与 `TabItem` 一致。验证页签独立使用、加入宿主、切换不同尺寸宿主及移出后的尺寸和资源更新。切换宿主时清理旧订阅，独立项的字号不得回退为零。
- 145 在 `AbstractSelect` 统一设置默认绑定方向。验证三个控件在模板就绪前请求展开、指针和键盘开关、外部点击关闭、取消开关及 ViewModel 改值时双向同步。核对 `Select` 异步加载期间的延迟展开和取消，不丢失绑定或重复触发事件。
- 146 采用 `SelectOptionsProvider(object? filterValue, CancellationToken cancellationToken)` 委托，返回 `Task<IReadOnlyList<ISelectOption>>`。整合现有 `OptionsLoader`，无须指定本地或远端模式。用 `QueryDelay`、`QueryTimeout` 和 `IsLoading` 管理请求，事件参数提供 `FilterValue` 与 `CancellationToken`。核对 `OptionsLoaded` 的异步结果及 `Populated.Options` 的只读候选列表。详见下方补充评审。
- 147 验证多选与 Tags 模式下仅用户新增选项时按开关清空搜索，取消选中或程序回填不清空。对接第 123 条的 ListView 初始滚动设置，验证开启时按当前视图的选择锚点定位，关闭时不主动定位。
- 148 同步三个控件的主题、Token 取值规则、语义部件路径、Gallery 和文档。验证普通及折叠计数标签的背景，显式设置 `MultipleItemBg` 时 Filled 沿用该值，单独指定 `FilledMultipleItemBg` 时优先。通过 AXAML 专用样式验证 Setter 实际命中单选和运行时生成的多选搜索框，切换模式后不影响其他实例。
- 149 核对现有 `RequestedPlacement` 调用、主题及 Flyout、ContextMenu 的定位转发。验证增强定位下的锚点间距、阴影补偿、箭头和翻转通知，以及原生定位与显式自定义回调。打开期间切换策略或更新绑定后，`Placement` 仍反映调用方指定的方向。第 063 条的弹层宿主选择与定位策略独立。
- 152 同步更新属性注册、标题呈现器、语义部件声明、Gallery 和文档。验证标题与描述的模板分别接收原始数据，空标题收回间距，仅有标题时保持常规字重。核对 `PopupConfirmPopupTitleStyle` 的 Setter 命中新目标，弹层打开时替换内容或模板不影响触发控件。
- 153 验证两个按钮在未设置、显式空值和绑定返回空白时均显示本地化文案，切换语言后默认文案随之更新，自定义文案保持不变。隐藏取消按钮期间更新绑定，重新显示后使用最新文案，隐藏时不能触发取消操作。
- 155 同步 `BetweenShowDelay` 校验与提示服务的计时判断，核对 SideNav 的转发。验证负数被拒绝，零窗口下直接切换宿主和关闭后快速进入均按目标延时执行，`ShowDelay=0` 始终立即显示。正窗口内跳过等待，超出窗口恢复正常延时。
- 156 同步更新 `IsShownWhenDisabledProperty` 的注册名、提示服务、AXAML 示例及工程规范中的访问器示例。验证容器继承与子项覆盖，禁用控件仅在允许时响应悬停，关闭服务后不再自动显示提示。
- 158 验证 AXAML、样式和绑定均能控制图标显隐，普通 `PathIcon` 可正常显示。隐藏和加载期间保留图标及绑定，结束加载后按最新配置显示。核对图标间距、纯图标按钮布局及加载指示器不受普通图标开关影响。
- 161 以只读 `DirectProperty` 暴露状态，通过公开 API 同步，无需反射。验证共享弹层切换锚点、替换弹层、关闭后重开及重入时的属性通知和旧订阅清理。将 `NotifyHistTest` 更正为 `OnHitTest`，默认按 `new Rect(Bounds.Size).Contains(point)` 判断。用实际指针输入核对默认边界、派生类排除区域、图标子元素和按下后移出再释放的行为。
- 162 在 HyperLinkButton 注册可绑定的 `LoadingIcon`，通过 IconPresenter 同步尺寸和画刷。验证加载中替换、清空图标时恢复自定义或默认模板，显式空模板保留空槽，退出后恢复普通图标并移除加载视觉。核对模板按需创建、共享样式与绑定保留。
- 163 复用 Button 的 Color 与 Variant 属性和外观计算规则。验证两个部件对预设、显式覆盖、清除和危险色的同步。按最终变体和颜色处理布局接缝、分隔线、悬停及弹层展开反馈，覆盖实心与虚线互切和 Success + Filled。保留显式分隔线画刷与绑定。
- 164 取消主命令对整个 SplitButton 的禁用。验证 CanExecuteChanged、命令与参数替换、重套模板和重新挂载后主段状态与 HotKey 同步。主命令不可执行时不触发主 Click 或命令，副段可聚焦、打开菜单并执行独立菜单项。整体禁用阻止两段操作。保留整体宽度与主操作单次执行、可取消的契约。
- 165 同步注册字段、菜单测量、绑定、主题、示例和文档。验证四种宽度配置的 C#、AXAML 和运行时切换，覆盖长短内容、按钮改宽、共享菜单换主、菜单自身尺寸约束和可用空间。隐藏尾端图标收回空间并保留图标及绑定，弹层尖角不受影响。
- 166 与第 162 项一起实施。核对 Button 及各派生主题和 HyperLinkButton 的加载槽，直接图标用 IconPresenter 同步尺寸与画刷，原有模板仍支持任意内容。验证加载中切换和清空、显式空模板留空、清除本地值回退主题、再次加载、共享模板、普通图标恢复、尾端展开指示器独立和既有语义样式命中。
- 167 验证普通按钮、宿主、分组子项和自定义宿主的地址转发，回顶按钮及其宿主不注册导航属性。覆盖点击与键盘激活、Click 已处理、命令接管及恢复、禁用或失败不回退、参数独立、卸载与换址失效、重新挂载和启动器失败。每次激活至多执行一个默认动作。
- 168 验证嵌套滚动区内的显式目标、自动回退、切换、离树和重挂。只读 EffectiveTarget 随真实目标同步通知，离树释放引用且不改写显式配置。核对单向与双向绑定、旧目标解绑和实际回顶行为。
- 169 按 B+ 核对方法所属类型及滑块公开属性。用外部程序集编译并实际加载模板，确认无 FieldAccessException。交替使用方法和绑定，验证交互禁用与恢复、保留显式禁用及绑定、重复调用、重套模板、独立滑块绘制、三态样式与旧动画清理。复测条件样式未命中的原场景，未解决前单列结果。
- 170 分开注册宿主的只读输出与面板的可写输入。验证 SetValue 无法写宿主、动画中读取值与实际平移一致、主题自动绑定、派生面板与完整主题自定义。覆盖改宽、空值、长短内容替换、按压、裁剪、动效关闭和重套模板。
- 171 核对三层画刷与现有语义样式的作用范围，补齐独立轨道视觉与拖动。验证单值、多手柄及整段平移的实时更新、松手提交一次和手动模式不写值。核对捕获丢失、取消、重套模板、预览清理、边界吸附与绑定保留，避免宿主和轨道重复提交。与第 172 项一起核对交互信号。
- 172 与第 171 项合并验证手柄、整段及空白轨道起拖。SliderDragEventArgs 传递单值或范围候选快照，整段拖动 HandleIndex 为 null。SliderDragCompletedEventArgs 报告 IsCanceled。核对 OnDragStarted、OnDragPreviewChanged、OnDragCompleted 的重写时机，预览只在候选值变化时通知。正常松手和捕获丢失等中断均只发一次结束，内嵌轨道不重复报告。
- 173 验证数值排序、裁剪、重复和非有限输入，禁用索引去重、空值、临时越界、方向反转和手柄数变化。宿主及独立轨道均以集合替换更新，原集合后续修改不改变快照。等效赋值不重复通知或中断拖动，确实使拖动失效的禁用变更只取消一次。同步模板、键盘、自动化、表单、Gallery 和文档。
- 174 按 B3 核对所有共享该属性的控件、接口、注册字段、模板、样式、绑定、示例与文档。验证 Slider 两开关组合、继承与显式 None、清除本地配置、拖动只触发一次、取消和卸载清理。关闭动效或额外效果不得改变基础状态提示、数值提交与拖动行为。
- 175 验证外部 AXAML、C# 和初始绑定两种顺序，均只提交一次最终有效文本，禁止中间六位写回。覆盖原生校验、条件样式切换、长度缩短再增长、Clear 及重新回填，核对 Completed、表单和 TextChanged 通知次序。与第 176 项合并核对格式化调用次数。
- 176 与第 175 项合批。验证输入、粘贴和输入法提交时先处理有效片段，全部被过滤时不覆盖旧格。外部赋值按完整替换处理，删除只处理剩余整段，Clear 不调用格式化器。每阶段每轮最多一次，按 Unicode 文本元素校验，只有最终值触发相应通知。
- 177 验证专用样式未指定索引时作用于全部格子、指定后只命中对应逻辑格。核对 CellIndex、VisualIndex 在 RTL、动态改长和 Unicode 文本元素下的映射。外部程序集编译派生方法及强类型模板，验证掩码、占位符、活动格、点击、输入法、光标、分隔符及重套模板，实际长度至少为 1。
- 178 更新语义声明、模板标记、生成样式、Gallery 和文档。用专用样式在 Input、Spinner、RTL 下验证前后缀均命中 ContentPresenter，SuffixGroup 命中 StackPanel。仅定制单位不能影响清除按钮。验证四个模板换值与清空、间距控制、仅有清除按钮和仅有后缀的布局。
- 179 以 B+ 为准。核对继承的注册属性、原生校验、初始绑定顺序、输入中间态、精度提交、转换器和文化设置。验证原文与数值在切换模式、步进、同值表单回填、清空及重置时的同步，Form 仍读取 decimal?，无多余通知。
- 180 按 B+ 在 NumericUpDown 注册 ClearIconTemplate，默认主题通过 DynamicResource 读取 AtomUI.NumericUpDown.ClearIconTemplate。核对实例覆盖期间不创建备用图标，解除后使用最新模板且保留绑定。验证页面、应用与样式的覆盖和移除、两种属性的 null 与 ClearValue、空模板、独立实例、切换模式、重套模板与释放、清除焦点和 178 的 ClearStyle。保留 IsAllowClear 和 179 的编辑契约，不扩大到其他控件。
- 180-T 按复议 E 同步两个枚举及其 Token 声明、生成键、设计语言取值、运行时解析、编译主题和文档。验证两个范围与三种时机、单维局部覆盖和撤销、聚焦与按下、普通悬停、禁用、警告及错误。核对边线像素、厚度零值、画刷优先级、布局和焦点阴影，确认 Input 与 Spinner 一致，Underlined 和共享宿主无行为回归。
- 181 按 B 在 SearchEdit 注册内容与模板，AutoCompleteSearchEdit 和装饰框通过 AddOwner 共用注册属性，AXAML 逐层传给按钮，移除原文字属性及注册字段。同步 Gallery、文档和引用。验证本地化绑定、空白和纯图标尺寸与名称、独立视觉、数据模板替换及无障碍名称、部件样式、重套模板、按钮点击与回车、候选列表优先、加载抑制及事件次数。
- 182 同步 TextArea、Mentions 和 AutoCompleteTextArea 的 PreferredLines 注册、默认值、转发、Gallery 和文档，修正两处自动高度示例。验证正数校验、设置顺序、样式与绑定、边界交叉和放宽、自动模式保留最新请求、Height 清除与拖动、换行和滚动、父布局拉伸，确认各宿主默认行数和候选交互。
- 183 恢复 Descriptions.ItemsSource 的 IEnumerable? 注册与 CLR 类型，按 C 增加两项 BindingBase? 成员映射和编译绑定元数据。验证原生条目、普通对象与混合集合、字段错误和缺少映射的诊断、INotifyPropertyChanged、集合增删替换移动重置、空集合与 null 回退、重复引用、跨度和布局切换。换源、卸载或重套模板时释放旧订阅和资源宿主。同步 Gallery 与文档，按实际绑定路径核对 NativeAOT。
- 184 保留当前原生 GridLength 公开 API，移除 CompactSpace.cs 中 CompactSpaceSize、CompactSpaceUnitType 两个文件别名及相关旧名引用。验证 Auto、固定与星号、横纵切换、绑定与清值、隐藏释放和恢复、尾部填充项，并核对外部程序集可见签名。
- 185 用 Grid 对应属性的 AddOwner 恢复四个实例成员及注册字段。验证注册标识、默认值、校验、两种入口交叉读写与通知、清值、容器样式绑定及回收。单独复验上述动态增减行列后跨度未刷新的问题，确保原请求和绑定不被改写，核对分隔线和悬停裁剪。同步示例与文档。
- 186 单封面实现可空 CoverIndex 及 ImagePreviewCoverAction 的 CoverAction。验证跟随、固定及解除、OpenCover 与 OpenCurrent、双向绑定、点击与触控、Enter 和空格、程序打开、空源和越界、集合换序及移除、WaitForLoaded 的保留条目身份、重复引用和旧订阅释放。核对单封面与多封面、窗口与浮层的打开位置，按 DialogOpened 判断打开次数。同步示例和文档。
- 187 在 AbstractImagePreviewer 注册 IsCoverMaskEnabled，替换单封面旧开关，单封面和组图主题均传到各封面，保留专用样式、手形指针、独立点击区域和动效开关。复验 90 × 70 封面与 32 × 30 图片左右留白、中心及组图间隙，核对触控、键盘焦点与实际激活项、隐藏提示、动态增删换源、加载和失败、遮罩动效、186 打开行为与预览浮层遮罩隔离。同步示例与文档。
- 187-T 按 C 迁移两个公开类型至 AtomUI.Controls.Shared/ImagePreview，使用 AtomUI.Controls 命名空间。核对引用方向、模型仅依赖 Shared 时的 C# 消费、AXAML 的 x:Type、x:Static、x:DataType 和属性绑定，更新桌面预览、Upload、Gallery、性能工具及架构文档，核对移动端消费者及发布验证。内部预览实现不下移。
- 188 公开 Statistic.EffectiveContent 及只读 DirectProperty 注册字段。验证外部编译 AXAML 的 TemplateBinding、只读与通知、双向 Content 不回写、空串和 null、覆盖期间跳过格式化及解除后恢复、嵌套计数器上下文与控件释放。核对数字精度、文化与分隔符、AddOwner、样式及局部值、RTL 和重套模板，更新 Gallery 与文档。
- 189 按 C 实现两个 readonly struct 及 Formatter 的 StyledProperty、CLR 属性和调用路径。FormatDefault() 按需复用内置算法和缓存，不递归、不回写。验证共享样式与绑定、委托替换、返回 null、置空及清除局部值、数字覆盖和恢复、可见性、计时方向与完成事件，核对高频分配和 AOT，更新 Gallery 和文档。
- 190 改为 int? RefreshInterval 及对应 StyledProperty。验证整数毫秒及范围、样式与绑定、null 和清值、格式字面量及小数边界、189 的自定义回调、正倒计时、临近截止更改间隔、隐藏恢复、卸载及完成事件唯一性。同步性能验证、示例与文档。
- 191 按 B+ 同步公共注册字段和 CLR 命名、内部计算、模板和直接绘制、Upload、Gallery、文档与移动端引用核对，留意移动端已有内部 RailBrush。验证四种进度控件的纯色、渐变、局部覆盖和恢复、Color? 转换、null 与透明、可变画刷、成功段、状态和动效、自动对比度、横纵尺寸与 NaN。按 192 另行决定逐步画刷集合。
- 192 同步 StepBrushes 与注册字段、分步面板、直接绘制、Gallery、性能工具和文档。验证集合表达式、AXAML 显式集合、编译绑定、增删改移和重置、普通集合替换、null 占位与透明、成功段优先、步数变化、换源及重挂释放。
- 193 保留只读 DirectProperty 和派生计算能力。按 C 实现 UpdateProgressInfo、OnProgressInfoUpdated、OnProgressInfoContentChanged、CanPresentProgressInfo 及两项尺寸失效入口。核对外部绑定与写入限制、缓存合并、尺寸及可见性变化、模板重建和派生布局。复验信息区 64→136、轨道 328→256，另核对移动端的尺寸调用和 IndicatorRatio 动画依赖。
- 194 将 ModuleBrush 和注册字段改为 CodeBrush、CodeBrushProperty。默认及 null 画刷使用 QRCodeTextColor，ClearValue 恢复正常样式优先级。验证文字与图案独立、渐变、原位改色、图标背景透出、主题更新、几何复用和最终读码，更新 Gallery、性能验证及文档。
- 195 按 B 同步共享基类、注册字段、只读 EffectiveIconSize、模板与开孔、Gallery 和文档。验证空内容与超容量清除和恢复、空白原样编码、遮罩、纠错等级变化、零及边界尺寸、样式重置、图标替换与最终渲染读码。双向绑定请求 90 时，Size 300 → 48 → 300 应呈现 90 → 16 → 90，缩放不得回写。
- 196 按 B 同步 AbstractSeparator 注册字段、模板布局、内部刷新、直接调用者、Gallery 和文档。验证字号变化时 24 DIP 保持不变，显隐切换、物理左右与 RTL、居中、单端样式覆盖/清除、零内缩与自动恢复、显式高度与拉伸、非法值拦截、窄宽恢复。与 197 合批核对默认及自定义模板。
- 197 按 A 与 196 合批验证。默认面板、同一普通 Panel 三个命名部件、自管布局容器分别核对。检查嵌套内距、横竖与 RTL、重套和释放、专用样式覆盖与移除、线宽 0 与正小数、非法值拒绝。复现宿主 1、线段样式 7，验证有效线宽完整显示。
- 198 按 B 同步组合与独立段落的行数推导、主题、校验、Gallery 和文档。验收逗号 AXAML、单项与空列表、默认值、头像切换、显式行数覆盖与清除、末行回退、样式优先级、数组与可通知集合更新、换源重挂、行复用和头像尺寸恢复。
- 199 按 B 同步共享基类、段落、各元素、复合模板、Dialog、Statistic、TimerStatistic、Gallery、性能验证与文档。检查派生类重评、绑定不回写、可见性与前后台、周期、重挂释放和嵌套单宿主。按 248 仅使用 SkeletonTokenKey 验证三种设计语言下三支独立画刷的外部 C#、编译 AXAML 读写、逐项局部覆盖及移除回退，核对内置微光配色和周期独立。
- 200 按 B+ 同步 Skeleton 访问器、默认模板与文档。验证外部 AXAML、单块与多块的绘制范围、动态重选共同容器、显式绘制层、前景可见性、五种专用样式、组合占位、矩形内容居中、无名模板根和重套释放。复测左块命名后右块空白场景及修复。
- 201 按 B 同步 IndicatorBackground、IndicatorBoxShadows、IndicatorBorderBrush、IndicatorBorderThickness、IndicatorCornerRadius、EffectiveIndicatorCornerRadius 及注册字段、控件与子项主题、Gallery 和文档。验证强类型与字符串资源、样式与绑定回退、实际圆角、选择切换、清空选择、外部模板和三种设计语言。
- 202 按 C 同步可空 Value、DefaultValue、注册字段、表单、可空绑定源、Gallery 和文档。验证初值与绑定优先级、延迟源、零分与未评、半星、清空、键盘、重挂和重套不回填，核对绑定源规范化回写。与 203 合批验证事件。
- 203 与 202 合批。核对可空事件参数及构造函数、DisplayValue 与注册字段只读、同分进出、半星、空隙、预览结束、点击清空、键盘、表单、绑定重挂、跨星取消、重入更正与通知顺序。同步外部调用示例、性能验证及文档。
- 204 按 B1 在三个控件上提供同名只读 DirectProperty，保留独立开关和零值策略。验证双向绑定零回写、零值与自定义内容优先级、重复开关、祖先与目标显隐、独立模式、换目标和重挂、无装饰层、退出时机与快速反转、订阅释放，复测隐藏目标无残留。
- 205 按 A 联合 204 核对继承的属性与注册字段、AXAML 内容属性、具体类型派生与样式、关闭和恢复外环、最新主题取值、尺寸不变和订阅释放。核对 Mobile 的工厂、目标所有权、模式切换及默认无描边。
- 206 按 C 核验 Steps、StepsItem 无 new 成员隐藏，具体类型 C# 与 AXAML、x:Static、状态覆盖与清除、容器工厂和复用不受影响。验证 EffectiveOrientation 只读、伪类、步骤项、布局与外部绑定一致，Panel 模式保留最新请求，无回写与错误的中间状态。核对桌面 Owner 类型匹配及导航请求。
- 207 同步 PageTransitionOverride、注册字段、模板、Gallery、性能验证及文档。核对外部 AXAML、空绑定与清除、默认效果切换、取消与重挂、页容器隔离、选中项随重排、有限播放和双向绑定。验证两页循环及首尾跳转的方向，核对 Mobile Swiper。
- 208 按 C 更新语义声明、静态标记、生成样式、默认主题、可选分页宿主、两个公开只读状态及注册字段、Gallery 和文档。验证外部 AXAML、四个样式及宿主隔离、四向布局、首末页与导航开关、分页键盘和进度、重套与释放、图标、间距、本地化名称和 NativeAOT。
- 209 按 B 验证 Card 含网格底部直角、普通 Border、DashedBorder、PixelAlignedBorder、普通 Grid、非均匀与全零线宽、单独覆盖和清除、单向绑定和样式优先级、主题变化、换内容与旧订阅释放、实际像素及缩放。
- 210 按 B 验证生成结果及接口访问、内联 AXAML、绑定换源、原地增删改与移动重置、重复引用、空值回退、共享双宿主按两种顺序退出、独立取色、主题切换、重套模板、订阅释放、实际渲染及 NativeAOT。保留同一色标换源时只通知一次集合引用变化，不产生额外颜色通知。同步文档与 Gallery。
- 211 按 B 保留现状。已核对控件、布局节点和自绘视觉节点的编译绑定、实际位置与尺寸、变换、切换目标、自动离树重挂和手动清空跟踪，见评审详情。
- 212 按 C 核对完整支持者的接口实现和外部第三方接入、各具体控件的 AXAML 与 CLR 属性、共享字段身份及模板生效、左右内容和模板独立更换与清空、样式与绑定持续更新。核对外接块、搜索按钮、清除按钮与校验反馈，保留 178、181 的决定，不预判 233。同步主题、Gallery 和文档。
- 213 按 B 验证新建、直接行、复用、索引变更、换源、模板和面板替换、临时离树重挂、回调异常与重入、旧对象释放。保证选中与启用状态正确，清理与准备配对且不破坏应用绑定。复核 CandidateList、筛选下的显式模板与 DisplayMemberBinding，保留 127 的高亮约定，同步文档。
- 214 按 C 验证默认和自定义取值、无通知数据与批量刷新、开关绑定、重复对象、虚拟化屏幕外条目、增删重排重置、计数与空状态、业务隐藏、直接行和 CandidateList。核对换源、离树、过期通知、异常重入、订阅释放、性能及 AOT。同步 Gallery 与文档，保留 127 和 213 的决定。
- 215 按 B 验证独立及双轴滚动条的实际状态、配置切换与通知次数、ShowDelay 和 HideDelay、零延迟及短暂停留。复核 Lite 常显与延迟收起的可见像素、分隔角、普通模式占位和覆盖模式视口、拖出释放、失捕、模板替换、滚动链、动效与绑定。同步文档，保留 Avalonia 计时机制。
- 216 按 C 验证生成器、两种专用样式和静态标记，覆盖独立滚动条、宿主范围、单轴定制、嵌套与兄弟隔离、局部主题切换、悬停按下、移除和重套、拖动翻页、Lite 及 215 的自动隐藏规则。核对原生与 Indicator 局部主题边界，同步示例与文档。
- 217 按 C 验证自定义 Decorator、Grid、StackPanel 与省略标题部件的模板，标题模板设置和清空、图标与文字组合、物理位置和 RTL、窄宽度、动态边框及 Padding 覆盖与恢复。核对四个专用样式、无障碍、主题与缩放、重套和资源释放，同步文档与 Gallery。
- 218 按 C 验证实例、样式、动态资源、空模板和构建回空的优先级，独立实例、延迟创建、换肤、清空与释放。核对文字为空或仅说明时的高度、跑马灯切换、操作和关闭按钮，检查嵌套、禁用、焦点、本地化、重套及事件次数。同步 219 的专用样式契约、文档和 Gallery。
- 219 按 C 验证语义声明及专用样式，覆盖跑马灯切换与移除样式、说明的普通文字与自定义模板、通用字符串模板隔离、换行、动态替换清空、重套、相邻实例、主题与释放。与 218 合并核对空白和行间距，同步 Gallery 及文档。
- 220 按 C 同步有图标、无图标两套模板，验证单项优先、显式空值、绑定回空、模板类型匹配、控件与纯图标、混合集合、移动条目与旧父级释放。复核动态样式、父级模板和数据切换、分隔符及导航，更新 Gallery 和文档。
- 221 按 C 验证同名不同键、重复键、空键、未知键、动态映射与双向绑定、表单快照/重置及校验。覆盖键盘、鼠标、触控、IME、相同候选重复确认、禁用与未物化项、取消、钉住、换源和回调重入。保留真实输入路由，不合成伪事件。同步文档和 Gallery，协调 063、212 与 222。
- 222 按 C 验证宿主动态绑定与清空、单项和行样式优先级、共享模板与显示成员的恢复、字符串、现成控件、数据生成与直接行、虚拟化及旧来源释放。核对两个弹层宿主下的空状态与嵌套隔离、键盘提交、编辑与表单，协调 063、212、221，更新语义清单、Gallery、文档并核对 AOT。
- 223 按 B 验证集合初始化、替换、清空、越界与循环拒绝、同级移动、跨父级迁移和父引用通知。覆盖菜单展开中更新、分组与分隔项、重新挂载、外部数据模板、重入、异常与释放。同步现有初始化用法、Gallery 及文档。
- 224 按 C 验证所有菜单宿主、呈现器转发、行数和 DIP 上限独立及组合、零值和非法输入、禁用及恢复、动态主题与本地覆盖、嵌套菜单、混合行高、工作区边界、滚动链、绑定和释放。同步字段、主题、Gallery、文档和迁移说明。
- 225 按 C 验证两级子菜单、分组、Esc、点击和代码关闭、无动效、未展开分支、重复及并发等待、取消、钉住、卸载、换模板、离场失败、回调重开与换分支。按实际弹层生命周期完成，解除旧监听，不改变单分支 CloseItemAsync 的逻辑语义。同步文档及 Gallery。
- 226 按 C 核对指针、键盘跨组、禁用项和分隔线、点击与勾选、导航选择在 225 的 Closed 回调前清理。验证两种 Flyout 的显式和生成条目、动态主题更换和清空、深层覆盖、重挂复用、宿主与顶层隔离、旧引用释放及真实交互。同步 Gallery 与文档。
- 227 按[已确认契约](#227-dateviewer-表头导航和周号列)同步两种视图、默认表头、DatePicker 和 RangeDatePicker 模板、Calendar 内嵌模板、Gallery 与文档。核对命名参数、with、编译绑定、模板隐藏恢复、单／双面板导航与边界。周选择按实际七／八列计算高亮首尾、圆角和预览，消除固定末列 7 的假设，验证周号显隐、整周选择、范围、无障碍和单日期键盘焦点。
- 228 按[已确认契约](#228-tag-关闭按钮和默认图标模板)验证三套设计语言均实际提供默认关闭按钮模板及图标资源，覆盖作用域与切换、实例回空、独立构建、外部编译模板加载、静态与按需按钮、禁用及误触发、旧实例释放、Select 系列移除路径。同步 Gallery 与文档。
- 229 按[已确认契约](#229-checkabletaggroup-选择快照和集合宿主)验证单多选转换、纯重排、完整增量、重入快照与实时绑定、初始化和 Options 恢复、Form 时序。外部 AXAML 使用原 PART 名和普通 ItemsControl，验证默认及自定义模板、专用样式、增量回收及解绑。同步 Gallery 与文档。
- 230 按[已确认契约](#230-radiobuttongroup-初始选择和有效选中项)验证初始勾选与显式空、清空后重套、首次和已有选择时的数据晚到、取消和改选、等值替换、重复项移动与移除、Form、C# Bind、Style Setter 和编译 AXAML 的实际读值及持续通知。同步 Gallery 和文档，事件契约另见 231。
- 231 按[已确认契约](#231-radiobuttongroup-勾选变化的时机与前值)复现鼠标与空格改选重入，核对多订阅者的通知顺序和最终状态。验证预选、异步请求及取消、等值换源、未物化项、移除和清空、模板重建、默认与特殊绑定、Form 通知次数。同步 Gallery 与文档。
- 232 按[已确认契约](#232-candidatelist-活动候选与确认选择)验证外部接口和派生、双向绑定及重复引用、提交取消快照与重入、单多选、导航开关、过滤和限选、虚拟化、鼠标与触摸、宿主焦点及弹层关闭。核对三个 AutoComplete 宿主、Mentions、Select，更新主题、Gallery 与文档。
- 233 按[已确认契约](#233-buttonspinner-原始附件与图标模板)核对三套设计语言的默认兜底、四处原始引用与双向绑定、共享模板独立构建、显式模板和尺寸优先、空结果、替换及回收。验证主内容不受影响、状态色、专用样式和 NumericUpDown。同步 Gallery 与文档。
- 234 按[已确认契约](#234-buttonspinner-手柄布局和辅助功能名称)核对可空宽度、Token 下限、动态测量与恢复、左右固定及浮动布局、手柄约束与内容重叠、隐藏及步进。以最终名称编译绑定，验证专用样式覆盖、空白回落和自动化名称随语言切换。同步 NumericUpDown、ColorPicker、Gallery 与文档。
- 235 按[已确认契约](#235-arrowdecoratedbox-遮罩边界与锚点间距)验证布局前后、同帧翻转、同尺寸换边、模板清除重套、零尺寸、渲染变换和跨坐标系查询。复核菜单、树形菜单、阴影及宿主间距覆盖和回落，保留 ToolTip 独立规则，同步示例与文档。
- 236 按[已确认契约](#236-spin-自定义图标尺寸和指示区域)核对直接与模板根图标、单边补齐、双边优先、动态绑定、预设与样式恢复、复用和解绑。检查提示区域、旋转中心、动画启停与重挂，更新 SpinStateVerification 的旧单边断言，复核 SpinIndicatorStyle、ListView 和 DataGrid 消费路径，同步 Gallery 与文档。
- 237 按[已确认契约](#237-result-操作区与状态图片模板)验证八种状态、三套设计语言资源、实例和页面覆盖及清除、模板空结果、外部模板加载与图形回收。核对空操作区和动态显示、专用样式间距、按钮交互及重挂，同步 Gallery 与文档。
- 238 按[已确认契约](#238-empty-默认插图与图源优先级)更新 EmptyStateVerification 的旧互斥断言。核对默认、显式空值、图源共存及逐层回退、开关绑定、SVG 输入切换与错误诊断、预设配色和回收。同步 Gallery、文档及内置宿主，保留 239 的独立评审范围。
- 239 按[已确认契约](#239-empty-说明文字留白与两种图像的样式入口)核对空白、占位、显隐优先级、动态绑定、语言和默认行高、无图间距及有效多行。用编译 AXAML 验证统一及分类样式命中、切换图片、撤销 owner 类和重套模板，关注 219 记录过的嵌套样式撤销风险。同步各设计语言、Gallery、部件文档及针对性验证。
- 240 按[已确认契约](#240-marqueelabel-速度间距及播放更新的派生类约定)同步属性、Token、主题、Gallery、文档和派生用法。核对实际速度、自动间距和显式距离、动态绑定、窄宽切换、等待及续播、重排与卸载释放。按 219 修正 [MarqueeLabelStateVerification](../../../tools/performances/AtomUI.Performance/Suites/MarqueeLabel/MarqueeLabelStateVerification.cs) 仍假定双标题的断言，用 AlertTitleStyle 验证单标题滚动、换行、样式及撤销。
- 241 按[已确认契约](#241-masonry-合并通知与最终布局快照)同步 Masonry、面板、布局记录、Gallery 动态示例和文档。验证直接控件、数据项、换序替换、隐藏整行、初始及清空、查询与合并派发互不干扰、处理器重入、旧快照稳定性、晚订阅、重套和卸载。用 Item 简化列号写回，避免多余写入和反馈循环。
- 242 按[已确认契约](#242-calendar-时间保留与农历选择事件)验证完整时间、Kind、双向绑定、仅更新时间、年月及闰日、所有选择来源、农历两端整日、事件条件与顺序。复现并修复无绑定初始值、ClearValue、重挂及默认表头跨年重入，验证样式覆盖和撤销、默认与自定义表头及 Gallery。同步文档和针对性验证。
- 243 按[已确认契约](#243-calendar-布局周号和农历显示)同步两个日历、表头、日期宿主、范围条、主题、农历适配器、缓存、Gallery、文档及验证代码。核对 227 和 242、布局与周号恢复、三种假期模式、原始上下文与回退文案、无障碍、周末和调休、Provider 查询次数、绑定与样式撤销。
- 244 按[已确认契约](#244-drawer-嵌套推移遮罩关闭与宿主切换)同步属性与 Token、主题、Gallery 和源码抽屉、文档及 DrawerStateVerification。验证实际命中、遮罩与钉住、父子和同级回退、三级关闭、推移及尺寸、局部与窗口迁移、未挂载等待和取消、显式 null、重挂与释放。覆盖绑定回写、焦点、拖动、模板切换和过期动效通知。
- 245 按[已确认契约](#245-splitview-方向切换焦点与轻触关闭)核对四方向和四种模式、开合时机、取消和重复通知、默认及显式绑定、跨区手势、Escape 和返回策略、焦点恢复及 Tab、动效与重挂。同步主题、文档和 SplitViewStateVerification，核对基类监听、裁剪和 AOT 边界。
- 246 按[已确认契约](#246-消息与通知悬停暂停策略与到期时间)和 001 至 015 同步两个管理器、共享队列、调度器、托管通知卡、主题、Gallery、文档与定向验证。核对四模式、静止指针及间隙、新增项与重挂、动态时长、进度恢复、手动关闭与淘汰、回调次数和超长时长异常安全。
- 247 按[已确认契约](#247-listview-自定义集合的项类型推断与注册要求)更新共享数据层、ListView 用例、Gallery 和 AOT 文档。以外部程序集验证两个重载、生成及手写访问器、混合与多接口集合、值类型、空集合首行、单次枚举、只读及固定大小、排序和分组下的编辑、外部视图复用与释放，核对 118 至 123 及裁剪、NativeAOT。
- 248 按[已确认契约](#248-主题枚举统一公开资源键)与 199 同步生成器、运行时、所有控件及主题、设计语言、工具链、Gallery、文档和测试。核对三种资源语义、统一键身份、模板优先级、动态覆盖与回退、错误名称和归属诊断、注册指纹、仅引用 Token 的裁剪与 NativeAOT，确保不依赖历史编号且无双枚举残留。
- 249 按[已确认契约](#249-抽象基类的构造函数可见性)核对程序集构造签名、既有框架及友元派生链。用外部程序集验证开放类型和替代入口可派生、六个限定入口拒绝直接派生。核对具体类型的 C# 创建、编译型 AXAML、主题注册、绑定更新、局部值清除回退及挂载释放，联查 024、205、248，更新扩展开发文档。

### 146 统一候选查询补充评审

以下为源码与调用方式检查所得的优化建议，尚未实施。

- 只执行一个查询入口。建议配置 `OptionsProvider` 时直接调用委托，否则触发 `Populating`。未调用 `SetOptions` 时使用 `OptionsSource` 或内联 `Options`，显式空结果不回退。保留 `Filter = null` 关闭集合过滤的能力，建议 `FilterValue` 默认双向绑定。
- 首次打开时即使没有候选也要允许输入。原有加载器在结果为空时保持关闭且缓存成功，按词查询不能照搬此策略。分清空结果、请求失败和取消，支持重试。切换上下文、关闭或卸载后不接受旧结果，输入法组合期间避免发送中间文本。保留原有按上下文首次加载完整集合的用法，避免重复请求。
- 查询结果更新只改变当前候选列表。验证先选张三再搜李四，张三仍在已选集合中。重新查询时优先按稳定的 `ItemKey` 关联新实例，核对同名不同键、隐藏已选项、`MaxCount` 和表单值。真实数据源替换仍按换源规则处理。`Tags` 应在当前查询成功且无匹配时再提供新标签。
- C# 临时编译验证发现，返回 `Task<List<SelectOption>>` 的方法无法直接赋给提案中的委托，且仅接收 `string?` 的方法无法直接匹配 `object?` 参数。可用异步 Lambda 适配。事件入口建议用 `SetOptions<TOptions>(Task<TOptions> options) where TOptions : IEnumerable<ISelectOption>`，已验证列表、数组及只读列表的异步调用形式可编译。临时文件已清理，尚未验证实际控件交互。

### 017–018 同步与验收方案

- 整段赋值一次更新两个端点。单端赋值或清空只改变该端，保留另一端。缺少一端时 `SelectedRange` 为 `null`，补齐后按范围规则合成，不能因内部回写 `null` 丢掉已有端点。
- 将编辑草稿与已提交值分开。预览和取消不回写。一次完整提交只发布最终范围，Form 不收到新旧端点拼接的中间值。保留现有确认、步进、时间上下限和跨午夜规则。
- 控件内部更新保留原有绑定，抑制自身回写产生的递归和重复通知。混合绑定拟以初始化时显式提供的整段值优先，运行时按最新外部更新同步。验证初始化顺序、外部回填和通知期间的重入。
- 初始化时仅对未提供选择值的端点应用默认值，保留显式空值和绑定提供的空值。验证整段、仅开始、仅结束和两端分别配置的默认值。初始化后修改默认值不覆盖当前选择。
- `Clear()` 在仅有一端时也能清空两端，清空后重新挂载不恢复默认值。`Reset()` 恢复最新默认值，未配置默认值的一端保持为空。两种操作均保留双向绑定。

### 019、021–022 同步与验收方案

- `SelectedRange` 与 Form 共用现有的日期范围语义。仅一端有值时保留该端，另一端为 `null`。两端都为空时整体值为 `null`。保留端点的时间分量。
- 验证完整范围、仅起点、仅终点及空值经过 Form 读取再回填后保持一致，变更通知使用相同的值类型。与第 019、020 条一起实施。
- 复用现有端点更新与通知流程。整段写入时只向 Form 发布一次最终值，单端修改保留另一端。验证双向绑定、外部回填、清空、重置和编辑期间的更新，避免递归回写和中间状态通知。
- 初次加载时按端点应用默认值，保留显式选择和绑定提供的空值。更新默认值不覆盖当前选择。`Clear()` 清空而不回填，`Reset()` 恢复最新默认值，未配置的端点留空。验证整段默认值、单端默认值和两种配置同时出现的情况。
