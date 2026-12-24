# DatePicker 桌面版架构设计

本文说明当前基于 DateViewer 的桌面版架构。关联 [实现](implementation.md)、
[共享日期面板设计](../date-viewer/shared-panel-design.md)、[Token](token.md)、[Semantic Part](semantic-part.md)和
[Changelog](changelog.md)。

## 1. 控件定位

DatePicker 提供单值日期时间输入，RangeDatePicker 提供范围日期时间输入，归属 AtomUI.Desktop.Controls。
二者组合公共 DateViewer/RangeDateViewer、TimeView 与 Footer，拥有输入、格式化、Form、原生校验和弹层。
独立内嵌选择直接使用 [DateViewer 家族](../date-viewer/overview.md)。Picker 不生成日期网格，不拥有第二套选择或导航算法。

## 2. 设计语言

| 维度 | 定义 |
| --- | --- |
| 产品语义 | 浏览、预览、编辑并按现有规则提交日期或日期时间。 |
| 状态 | 提交值、默认值、打开锚点、候选值、活动端点、Hover 文本与确认进度分离。 |
| 面板 | 五种选择单位，四种网格；双面板共享原子范围状态。 |
| 主题 | 输入壳、日期、时间、Footer 各自拥有模板，完整 Picker 配置保持原体验。 |

## 3. API 与契约模型

下表定义输入语义与等价基线。

| 契约组 | 入口与语义 |
| --- | --- |
| 单值 | SelectedDateTime：可空日期时间，TwoWay，原生数据验证。 |
| 范围 | `SelectedRange` 为 `DateTimeRange?`，`StartDateTime` 与 `EndDateTime` 为 `DateTime?`。三个属性默认双向绑定，分别启用数据验证。 |
| 默认/重置 | 单值使用 `DefaultDateTime`。范围使用 `DefaultRange` 或 `DefaultStartDateTime` 与 `DefaultEndDateTime`。默认值均为单向绑定，不启用绑定数据验证。首次初始化时各端独立取默认值，显式赋值和绑定优先。`Clear()` 清空后重新挂载或更换模板仍为空，`Reset()` 恢复当前默认值。 |
| 单位 | PickerMode：Date、Week、Month、Quarter、Year，独立于 PanelKind。 |
| 打开定位 | PickerDisplayDate：空选中时的锚点，不写入值或改变清除状态。 |
| 约束 | MinDate / MaxDate：包含边界，忽略时间并按单位解释；反向有效边界收敛到最小单位。 |
| 时间 | IsShowTime 与 ClockIdentifier：只有 Date 单位有效。 |
| 提交 | IsNeedConfirm、IsShowNow：保持按钮、自动与显式确认规则。 |
| 文本 | Format、Placeholder、Text/SecondaryText；保持格式化结果与预留宽度。 |
| 输入与弹层 | `PopupMarginToAnchor` 控制弹层和输入框的间距，清除局部值后恢复当前控件的主题默认值。 |

起止日期和默认值都可以在 AXAML 中直接填写。只选日期时可以省略时间。显示和编辑时间需要设置 `IsShowTime="True"`。

```xml
<atom:RangeDatePicker IsShowTime="True"
                      DefaultStartDateTime="2026-01-01 09:00:00"
                      DefaultEndDateTime="2026-01-31 18:00:00" />
```

起止值可以分别绑定到 ViewModel，默认值仍可使用日期时间字符串。

```xml
<atom:RangeDatePicker IsShowTime="True"
                      StartDateTime="{Binding StartDate}"
                      EndDateTime="{Binding EndDate}"
                      DefaultStartDateTime="2026-01-01 09:00:00"
                      DefaultEndDateTime="2026-01-31 18:00:00" />
```

绑定初值为 `null` 的端点保持为空，调用 `Reset()` 才会写入该端的默认值。如果只绑定起点，终点仍可在初始化时采用自己的默认值。修改默认值不会立即覆盖已选日期。

如果 ViewModel 已经持有整段值，可以一次绑定整个范围。初次加载时，显式提供的整段选择或整段默认值分别优先于对应的端点配置；加载后以最新的外部更新为准。端点包含时间分量。

```xml
<StackPanel>
    <atom:RangeDatePicker x:Name="Dates" SelectedRange="{Binding Stay}"
                          DefaultRange="{Binding SuggestedStay}" />
    <Button Command="{Binding #Dates.ClearEndpoint}" CommandParameter="{x:Static atom:RangeEndpoint.End}"
            Content="清空结束日期" />
    <Button Command="{Binding #Dates.ResetEndpoint}" CommandParameter="{x:Static atom:RangeEndpoint.End}"
            Content="恢复结束日期" />
</StackPanel>
```

`ClearEndpoint(RangeEndpoint? endpoint)` 和 `ResetEndpoint(RangeEndpoint? endpoint)` 只处理指定端，并撤销未提交的草稿。重置没有默认值的一端会清空该端。传入 `null` 或 `None` 时不改变值、草稿或打开状态。未定义的枚举值抛出 `ArgumentOutOfRangeException`。整段操作仍调用 `Clear()` 和 `Reset()`。

Form 与 `SelectedRange` 共同读写 `DateTimeRange?`。两端都为空时读取 `null`，只确认一端时另一端为 `null`。
控件执行一次确认、清空、重置或 Form 整体赋值时，在端点更新后通知一次实际变化。外部依次设置两个属性时，Form 可以分别收到两次变化。

Picker owner 发布绑定、Form、部分/最终确认，不把 DateViewer.Selected 机械转发成提交。

调用 `ClosePicker()` 或设置 `IsPickerOpen=false` 按当前确认规则关闭弹层。`IsPopupPinnedOpen=true` 时普通关闭请求无效，Escape 与 `CancelEdit()` 均撤销未提交的编辑，保留已确认端点。
弹层打开期间外框保持激活，鼠标进入面板不改变边框和光晕。关闭后外框按焦点与悬停位置显示。
`PickerPresenter` 只读。首次打开创建，普通关闭保留实例，离开视觉树后释放并清空引用。

### 打开与关闭动效配置

InfoPickerInput 声明 OpenMotion/CloseMotion；DatePicker 直接继承，RangeDatePicker 经 RangeInfoPickerInput 继承，不重复注册。

配置类型均为 `AbstractMotion?`，通过 AddOwner 复用 Popup 的现有属性注册，不启用逻辑树自动继承。未配置时采用本组件主题默认；显式 `null` 禁用对应方向，ClearValue 恢复主题默认，Style/绑定/本地值遵循正常优先级。

实例配置仅引用纯定义对象，例如：

```xml
<atom:DatePicker>
    <atom:DatePicker.OpenMotion>
        <atom:FadeInMotion />
    </atom:DatePicker.OpenMotion>
    <atom:DatePicker.CloseMotion>
        <atom:FadeOutMotion />
    </atom:DatePicker.CloseMotion>
</atom:DatePicker>
```

Motion 不持有 DatePicker/Popup 的反向引用；共享定义仍存活时，页面与旧弹层必须可回收。

配置归属、继承边界与内存门禁见[共享弹层契约](../../../../architecture/systems/motion/popup-motion.md)；设计与源码/Gallery 的符合程度由[验证状态](../../../../architecture/systems/motion/verification.md#弹层组件动效接入状态)单独维护。

## 4. 行为与状态模型

输入 owner 拥有受控提交值，编辑会话拥有打开期间候选日期时间与确认进度。
日期面板只消费有效投影并报告意图；浏览、焦点和 Hover 不修改提交值或 Form。
Hover 只预览活动输入文本，不污染端点。

| 场景 | 等价要求 |
| --- | --- |
| 打开 | 已选值优先于显示锚点；范围先确定活动端点再定位，另一端点不能拉回面板。 |
| 自动确认 | 保留原提交/关闭与范围分步流程。 |
| 显式确认 | 选择更新候选，Confirm 按原时机校验、提交与关闭。 |
| 时间范围 | 保留有效显式确认、活动端点时间和单日期面板布局。 |
| 外部越界 | 不改写输入值，面板不高亮无效值，不能确认提交该值。 |
| 部分范围 | 端点存在、端点确认和范围完成分别建模。 |
| 关闭 | 范围普通关闭按确认策略处理有效输入，Escape、CancelEdit 与生命周期关闭只保留已确认值。单值的 Escape 回退到提交值，生命周期关闭（脱离逻辑树/视觉树、更换模板）丢弃键入草稿、不回写提交值，其余关闭沿用原策略。 |

RangeDatePicker 的范围编辑使用端点轮转状态机。每次用户成功设置当前活动端点后，活动端必须自动转移到另一端；
输入焦点、下划线、Popup 箭头、日期面板 active part 和后续 Hover 预览必须同步到新的活动端。
空范围从 start 到 end 选择；已有完整范围重新打开时不先清空提交值，但本次编辑仍从当前活动端开始，
设置一端后继续要求用户设置另一端。Hover 预览由“固定端 + 当前 hover 端”推导，按日期顺序更新两侧输入文本和范围高亮，
但不写回提交值；最终确认同样只按日期顺序归一显示与提交，等日不同时间保持各端时间值。
需要确认的范围中，日期或时间选择只更新活动候选；每次 Confirm 只确认当前端并切换到另一端。关闭弹层时输入文本立即恢复为已确认值，重开时从尚未填写的端点继续，除非用户明确点选另一端。

### 键盘模型

键盘行为对齐 Ant Design（rc-picker），另加面板导航键转发：

- **停靠点**：输入框（范围为开始、结束两个输入），然后是清除按钮；外框、日历图标和范围箭头不是停靠点。焦点在控件内时显示清除按钮，清除后焦点回到输入框。范围的活动端与获得焦点的输入保持一致。
- **清除**：已有提交值且允许编辑时，悬停或键盘焦点进入可显示清除按钮。范围只确认一端也可以清除。仅预览或键入不会产生可清除的值。清除按钮与 `Clear()` 清空值和键入草稿并关闭弹层；清空输入框不视为输入文字，不会打开弹层或切换范围活动端。
- **打开**：获得焦点不打开弹层；输入文字或在关闭状态按 Enter 打开。
- **输入文字**：文本须完整匹配显示格式（`Format`，或按 `PickerMode` 的默认格式；周可省略本地化后缀）。有效且可选的值成为候选并在面板中定位，不写提交值；无效文本保持原候选。
- **Enter**：提交候选并关闭，不需要确认按钮；范围的开始端提交后转到结束端并保持打开，两端都确认后关闭。文本无效时不响应；单值文本为空时清空值。
- **Escape**：回退本次编辑并关闭；`IsPopupPinnedOpen` 时弹层保持打开，候选与输入框同样恢复为提交值。
- **Tab**：范围开始端（Shift+Tab 时为结束端）的有效输入弱提交后转到另一端；从结束端 Tab、从开始端 Shift+Tab 离开时，有效输入按下一条的焦点离开规则处理；无效输入被丢弃。
- **焦点离开控件与弹层**：不需确认时提交有效输入，需要确认时丢弃，然后关闭。窗口失活按同一规则处理（对应浏览器切换窗口时输入框的 blur）；生命周期关闭始终丢弃。范围提交单端后关闭时（含部分确认已写回的端点）按日期排序两端，与最终确认一致。
- **导航键转发**（AtomUI 增强）：弹层打开且输入框没有待提交文字时，方向键、PageUp/PageDown、Home/End 移动面板焦点格，键盘焦点留在输入框；越过当前页时面板翻页跟随，不越过 `MinDate` / `MaxDate`；目标格不可选时焦点格和页面都不变。焦点格显示悬停外观，范围同时显示预览，输入框预览该值；Enter 提交焦点格。`IsShowTime` 的时间列不参与转发。

非 Date 单位输出周首、月首、季度首或年首；周格式、跨年身份与整行反馈保持 Picker 基线。
“现在”使用点击时的本地日期和时间。单值自动确认时直接提交，显式确认时只更新候选和时间列。范围选择始终从当前端点读取时间，切换端点后单独改日期会保留该端点原有的时间。

## 5. 视觉与主题模型

| 场景 | 组合 |
| --- | --- |
| 单值 Date/Week | 单日期面板，Week 周列与整行反馈，Footer 按原条件。 |
| 单值 Month/Quarter/Year | 对应单面板：月份 4×3、季度 1×4、年份 4×3。 |
| 单值 Date + Time | 单日期面板、TimeView、Footer。 |
| 范围无有效时间 | 双月/双年/双十年，共享范围状态。 |
| 范围 Date + Time | 单日期面板、TimeView、活动端点切换与 Footer。 |

Picker 主题完整规定面板、Cell、Header/Footer、时间、双面板间距、连续范围形状与动效。
统一 Cell 不继承 Calendar Mini 尺寸；输入宽度、placeholder 截断、显式宽度与 Stretch 保持原体验。

### 弹层动效契约

DatePicker 与 RangeDatePicker 的完整弹层采用 Slide、MotionDurationMid：实际下方 SlideUp，上方 SlideDown。范围箭头、日期/时间面板和阴影随同一表面动画，活动端点与确认语义不变。

共享方向/原点、覆盖优先级与宿主规则见[弹层组件动效架构](../../../../architecture/systems/motion/popup-motion.md)，轨迹与时长由[组件规格矩阵](../../../../architecture/systems/motion/built-in-motion.md#弹层组件选择)统一定义。

## 6. 家族与集成

输入 owner → 编辑会话 → DateViewer/RangeDateViewer + TimeView + Footer。
Presenter 采用组合，不靠旧 Calendar 子类表达布局差异。原生 validation、Status、Form 由共享输入表面负责。
[pinned-open](../../other/popup/popup-pinned-open-design.md) 不阻止 detach、模板重建或无效锚点清理。

## 7. 重建与定制边界

旧 CalendarView/CalendarItem/Button 网格已经移除，不保留兼容 Cell 或回退引擎。
值、文本、焦点、视觉、事件/绑定/Form、确认及弹层结果必须逐步等价。共享基础设施的其他控件不在改动范围。
专用 Style 的实际输出纳入验收，不保留旧 Button 类型作为新 Cell 约束。

## 8. 日期编辑与配置变化

弹层打开时，新的外部选中值会替换当前草稿。改变选择单位、时间面板开关或显示锚点时从提交值重新定位。
改变输入格式、语言、约束或确认方式时，按当前配置重新检查键入文字，越界值不能提交。
`IsShowNow` 立即控制快捷操作的可见性。切换只读、禁用、关闭或更换模板时结束当前编辑，固定开的弹层可以撤销并留在原位。

## 9. 文档导航与验证策略

完整 [等价矩阵](../date-viewer/shared-panel-design.md#10-重建边界与等价验收)由共享设计拥有。
固定环境的视觉与操作轨迹用于逐步对照，不能只比较最后值或最后截图。
模块测试、真实 Gallery、资源释放与实际 AOT 消费分别记录验证证据。

## 用户清除

单值与范围控件都支持 `IsClearButtonEnabled`，默认 `True`。设为 `False` 时保留输入和程序赋值能力，隐藏清除按钮。按钮在可编辑、有值且指针停留或键盘焦点位于输入区域时可用。用户通过鼠标或键盘激活按钮并成功清空后触发一次 `Cleared`。事件处理器可读取空值，范围的两个端点均已清空。直接赋空、调用 `Clear()` 和表单重置均不触发该事件。

## 选择不连续的日期

将 `IsMultipleEnabled` 设为 `true`，使用 `PickerMode="Date"` 并关闭 `IsShowTime`。双向绑定 `SelectedDates`，值为 `IReadOnlyList<DateTime>`。按选择顺序保留每天的第一次出现，忽略时间。更新时替换集合。`DateTagTemplate` 的数据为单个 DateTime，默认按 Format 显示。

单击日期切换草稿中的选中状态，方向键定位后按 Enter 切换，再按 Enter 或单击确认保存。Esc 或外部关闭丢弃草稿。按 Tab 定位到要删除的日期按钮，按 Enter 或空格删除该日并回到输入框。在输入框按 Backspace 删除末项，关闭弹层时直接生效。清除会清空已确认值和草稿。启用时间或切换其他单位时使用原单值 `SelectedDateTime`。
