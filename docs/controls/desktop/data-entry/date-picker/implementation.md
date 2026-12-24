# DatePicker 桌面版实现原理

本文说明当前实现架构。关联 [架构](overview.md)、[共享模型](../date-viewer/shared-panel-design.md)、
[Token](token.md)、[Semantic Part](semantic-part.md)与 [Changelog](changelog.md)。

## 1. 实现定位

输入 owner、编辑会话、公共日期面板和 Popup 分层。旧 CalendarView/CalendarItem/按钮渲染链已删除。
Picker 不生成 CellModel 或复制范围、焦点与导航算法。

## 2. 源码职责结构

| 子域 | 职责 |
| --- | --- |
| 输入控件 | 提交属性、显示文本、Clear/Reset、Form、验证和打开状态。 |
| Presenter | 日期面板、时间与 Footer 的模板接线。 |
| 编辑会话 | 候选日期时间、活动端点、确认进度与操作转换。 |
| Formatting | 默认/显式格式、周/季度文本、12/24 小时制与输入宽度。 |
| Theme/Token/Localization | 产品视觉与专属资源。 |
| DateViewer 模块 | 日期单位、拓扑、范围、导航、Cell、面板主题。 |

这些职责已由 DatePicker、DatePickerPresenter、DatePickerEditSession 与 DateViewer 子域实现。日期算法不依赖 Picker FormattingHelper，格式化不迁入日期内核。

## 3. 核心角色

输入控件拥有外部提交值，编辑会话拥有打开期间候选值、活动端点和本次确认进度。Presenter 将会话结果投影为只读的日期面板输入，关闭期间保留最后一帧所需的显示信息。
托管面板只读取会话投影；TimeView 报告时间操作，由会话组合活动日期。
Footer 报告操作，确认策略不进入 DatePanel。范围已有两端点只代表提交值完整，不代表本次打开后的两个端点已经确认完成。

## 4. 状态与数据流

外部属性 → 会话初始化/输入更新 → 约束与候选投影 → 日期/时间呈现。
用户操作 → 会话转换 → 候选快照 → 预览/确认 → 输入写回 → 绑定/Form 通知。
范围编辑期间的输入文本可投影候选与 Hover；弹层关闭后只能从输入 owner 的已确认值格式化，不能保留 Presenter 的候选或旧 Hover 文本。

同一轮编辑分别保存已确认范围、日期草稿和活动端。键入文字单独保存，解析与边界检查通过后更新当前端的候选。预览只改变显示，移出时恢复原始文字或候选。日期和时间选择共用候选，先选时间再选日期时，临时时间只属于当前端。

首次确认把活动端写入已确认范围，保留另一端已提交的值。输入控件只对变化的端点调用 `SetCurrentValue`，保留另一端的绑定。端点切换后同步焦点、指示条和锚点。确认另一端时按日期排序并结束本次编辑。两端原来已有值时，新编辑仍需分别确认。半选范围重新打开时默认编辑缺少的一端。

`RangePickerValues` 同步 `SelectedRange`、`StartDateTime` 和 `EndDateTime`，编辑会话与 Form 读取同一份 `DateTimeRange` 快照。控件写入两个端点时，每个双向绑定独立接收变化。最外层写入结束后比较实际起止值，值有变化才更新编辑器并通知 Form。外部属性赋值直接生效，部分确认产生的同一快照保留本轮确认进度。

输入宽度只在模板、字体、尺寸、格式、语言或宽度约束变化时重算。范围输入面板先测量分隔箭头，测量时给两个输入框相同的预留宽度，排列时等分扣除箭头后的空间。长占位符在分配的输入区域内裁剪，不会挤占另一端。显式宽度与 Stretch 下外框由父布局决定，悬停、键入和选择不触发格式基线测量。

## 5. 组合结构模型

| 区域 | 组合与 owner |
| --- | --- |
| 输入 | InputControlFrame 与 InfoPicker 输入，输入控件拥有。 |
| Popup | Presenter 内容根，由 Popup/输入 owner 管理。 |
| 日期 | DateViewer 或 RangeDateViewer，面板管理 DatePanel/Cell。 |
| 时间 | TimeView，会话拥有候选时间。 |
| Footer | Today/Now/Confirm，会话决定可用性与提交。 |

这是当前职责树；真实 Name/route 来自现有 AXAML。布局、可见性与固定关系留在主题，各子控件维护自己的模板。
共享输入主题及范围覆写模板的右侧附加区位于 AddOnDecoratedBox 内容子树，内容、内容模板、图标、反馈及图标可见性使用
`CompiledBinding $parent[atom:InfoPickerInput]` 显式读取输入 owner，避免把内容节点的 TemplatedParent 当作输入 owner。
单/双面板与时间是配置，不再用 DualMonthCalendar 继承链表达。
日期面板的实际高度由 DateViewer 的布局与 Token 决定。DateTimePairPanel 先测量日期面板，再用它的高度约束时间列。Presenter 的 ControlTheme 绑定时间值、快捷操作与确认按钮的可见和启用状态。没有确认按钮时，快捷操作居中。

## 6. 生命周期与模板接入

输入基类在挂载时连接编辑器、外框、清除按钮和 Popup，离树或更换模板时断开连接。复用原模板重新挂载也要恢复订阅。
窗口失活监听只在挂载且弹层打开时存在。更换模板结束编辑并保留自建 Presenter，替换 Presenter 或控件离树时释放自建实例和 Token 转发。
单值和范围模板都把左侧附加内容和模板交给同一个呈现器。点击前后缀内容或清除按钮不触发选取。
派生类在 `OnPickerPopupReady()` 读取 `PickerPopup`，此时基类已配置交互穿透，待处理的打开请求尚未应用。主编辑器为 `InputBox`，范围编辑器还可访问 `SecondaryInputBox`、`ActiveInputBox`。三者都由当前模板提供，重套模板后重新读取。活动端变化时基类移动指示条和焦点，派生类可通过 `OnActiveEndpointChanged(RangeEndpoint endpoint)` 调整定位。清除按钮由 `HasValueToClear()` 判断已提交值，再由基类结合焦点、悬停和可编辑状态控制显隐。

四种内置选择器均封闭 `CreatePickerPresenter()` 重写。自定义面板需从 `InfoPickerInput` 或 `RangeInfoPickerInput` 派生。面板就绪后、弹层显示前调用 `OnPickerOpening()`；`OnPickerClosing()` 可读取活动端点，基类在回调后清除预览。离树时先调用 `OnPickerPresenterReleasing(Control presenter)`，再清空只读的 `PickerPresenter`。重写生命周期方法时调用基类实现，保留内置选择器的会话与缓存清理。

弹层首次打开时创建 Presenter。每次打开都建立新的编辑会话并接入显示、确认、取消和范围部分确认事件。关闭前解除事件并取回当次会话，依据关闭原因处理有效键入，最后显示已提交值。模板部件与 Presenter 同寿命，重套模板先解除旧部件的事件。离树解除 Viewer 的宿主和 Token 转发，挂回后恢复。语言订阅由输入控件随挂载管理。

## 7. 交互与通知

日历指针跟踪只消费当前日历所在活输入根的事件，并把原始位置转换到月份/年份面板使用的 TopLevel 坐标系。本窗口退出或日历卸载时统一结束月份悬停与范围预览，其他窗口的坐标不更新日历选择过程。

| 操作 | 责任 |
| --- | --- |
| 浏览/下钻 | DatePanel，不提交输入。 |
| Hover | 面板预览，会话按原时间来源生成活动端候选，输入 owner 使用固定端与 hover 端按日期顺序更新两侧预览文本。 |
| 选择/时间编辑 | 更新活动候选，决定立即或等待确认。 |
| 部分确认 | 按原时机写回刚确认端点、会话自动切换活动端并同步活动输入；该端越过另一端时在会话结束关闭时按日期排序。 |
| 最终确认 | 校验、按原规则排序、写回并关闭。 |
| 范围 Cancel/关闭 | 丢弃未确认候选与预览，保留已确认的单端或完整范围；只有显式 Clear 清空范围提交值。 |

共享基类 `InfoPickerInput` 在输入框处理光标前转发 Enter、Escape、Tab 和导航键。面板用 `DatePanelSession.MoveKeyboardFocus` 处理方向和翻页，键入草稿存在时光标仍由编辑器处理。Enter 激活焦点格或提交候选。范围内的 Tab 可以确认当前输入并把焦点交给另一端。弹层内的 Escape 走同一取消入口，固定打开时从已确认值重建会话。

Pointer、键盘、滚轮与 Automation 共用面板算法，事件消费由 Picker 策略决定。
确认不是 Selected 的直接转发，不能提前关闭或重复提交。

## 8. 算法与关键流程

范围指示条以最终排列的活动输入框为准，模板将它固定在底边。端点切换和重新排列时，把输入框内侧 10% 位置转换到宿主坐标，计算相对两边的偏移。双月弹层由 `DualMonthArrowDecoratedBox.AdjustArrowOffset`
结合水平翻转状态和弹层实际宽度选择候选位置。如果面板过宽，两种对齐方式都无法容纳，弹层会沿水平方向滑动。
此时箭头从候选位置扣除宿主提供的水平位移，保持指向活动输入框。最终排列、圆角避让和描边由共享箭头框统一完成。
切换活动端和显示时间面板时遵循同一规则。

单位归一、范围视觉与导航由共享内核提供；Formatting 保留输入格式和宽度。
仅有终点值时，打开按该端点与面板周期定位；起点不能通过同步改写浏览区域。
已有完整范围重新打开时，本次确认进度从当前活动端开始重建；选择当前端点后保持弹层打开并转移到另一端，
只有另一端也在本次编辑中确认后才执行最终确认和关闭。
需要确认的范围每次 Confirm 只写回当前端点。普通关闭、Escape、light-dismiss 或宿主消失时结束会话，输入文本恢复为已确认值；单端已确认值在重开后仍可见，默认编辑缺失端，显式点击某端则以点击端为活动端。
完整范围双面板打开时以 start 所在周期作为左面板锚点；active end 不能倒推一个周期来改变面板锚点。
Today/Now/Confirm 共用有效约束，但时间来源和确认行为按原规则。

Today 采用主色链接样式，使用当前按钮主题的常态、悬停、按下和禁用反馈。
视觉顺序与候选端点分离，范围预览不能改写真实值，反向 hover 只改变预览文本和预览高亮的显示顺序。
选择/确认一个端点时必须结束旧 Hover 预览，避免旧 hover 在活动端翻转后被解释成新活动端的预览并覆盖 viewer 已提交选中态。

## 9. 资源、性能与 AOT

面板资源由 DateViewer 拥有，Picker 保留真实静态依赖，不依靠全量 Gallery。
会话不持有 DynamicResource；主题消费资源，非 Visual 资源对象有 scoped lifecycle。
OpenMotion/CloseMotion 只是定义引用；播放任务、帧驱动和全局策略观察随本次请求释放。共享 Motion 长期存活、快速重开、离场中卸载和换模板后旧 Popup/Surface 的回收，服从[内存验收门禁](../../../../architecture/systems/motion/popup-motion.md#81-内存验收阻断条件)。
测量首开/重开、Hover、双面板、时间与真实 Gallery，保持相同功能与动效。

## 10. 维护不变量

唯一候选 owner、唯一日期引擎、统一激活防线，无旧 Calendar 回退、双向环或延迟刷新。
保持外部越界值、输入宽度、native validation、所有关闭路径及端点确认。
父主题不跨入子模板修补视觉，共享基础设施不进行无关改造。

### 弹层动效接入约束

InfoPickerInput 声明配置入口，DatePicker/RangeDatePicker 实例拥有有效值；主题提供 Slide 默认并以单向模板绑定传给实际 PART_Popup。编辑会话仍负责候选、活动端点、确认和关闭清理，动画不延迟提交意图，不重排日期网格或改变 Footer/双面板尺寸。

固定模板关系优先用声明式绑定；运行时可替换目标的绑定随会话退役，配置对象与静态默认工厂不捕获控件。
具体数据流、坐标转换、默认准备与释放边界遵守[共享弹层接入契约](../../../../architecture/systems/motion/popup-motion.md)；模板更换后旧 Popup/Surface 必须可回收，本文不另设方向算法或播放状态机。

## 11. 测试与验证

基线包含逐步值、文本、焦点、面板、活动端点、确认、通知与 Popup 状态；新旧同序列比较。
最终工作树分别验证模块、真实 Gallery、资源释放和 AOT；未执行项目不得写成已通过。
[共享验收](../date-viewer/shared-panel-design.md#103-验收矩阵)要求的证据不能由普通单测替代。

组件默认由主题按样式实例创建独立定义，并直接设置 OpenMotion/CloseMotion；实际 Popup 在播放前消费值类型几何，
不向配置 owner 回传默认定义，不以条件默认值压过应用普通 Style。定义及创建模板不反向持有控件，释放约束见共享弹层契约。

## 清除通知

共用的 `InfoPickerInput` 根据开关、有效启用状态、只读状态、焦点和当前值更新清除按钮。按钮请求经 `NotifyClearButtonClicked` 分派至各控件的清除实现，恢复键盘焦点并确认无剩余值后再发出通知。

## 多选日期的编辑会话

DatePickerEditSession 维护本次编辑的日列表。DatePanelInput 用日期集合标记单元格，自动化提供程序读取同一状态。`Select()` 只选目标日期，`AddToSelection()` 和 `RemoveFromSelection()` 分别追加和移除。三者共用日期禁用检查，普通点击仍切换选中状态。DatePicker 按日归一化及去重，表单读取确认后的只读列表。多选开关、日期单位或时间开关使表单在集合与单值间切换时，触发一次 `ValueChanged`。DayTags 投影到输入框内的 WrapPanel，默认文本和自定义日期模板共用移除动作。

多选日期使用替换式集合。日历预览未改变选集时复用标签，日期、模板、格式或语言改变后更新。
