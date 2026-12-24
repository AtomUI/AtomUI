# TimePicker 桌面版架构设计

## 1. 控件定位

`AtomUI.Desktop.Controls` 中的 `TimePicker` 选择一天内的时刻，`RangeTimePicker` 选择完整的起止时间。
AXAML 命名空间为 `https://atomui.net`。需要日期时使用 DatePicker。范围只表达两个本地时刻的顺序，不负责时区、日期换算或排班。

## 2. 设计语言

输入框显示当前时刻或正在编辑的文本，悬停预览使用较浅的文字，移开后恢复编辑内容。时间列居中显示当前选项。
单值和范围共用时间面板。Ant Design、Shadcn 和 PrimeNG 通过各自的 Token 提供行高、背景内缩、列宽与箭头配置。
输入壳体遵循[共享输入设计](../input-control-architecture-design.md)。

## 3. API 与契约模型

| 属性 | 类型和默认值 | 契约 |
| --- | --- | --- |
| `SelectedTime`、`DefaultTime` | `TimeOnly?`，空 | 单值的已提交时间和重置值 |
| `SelectedRange`、`DefaultRange` | `TimeRange?`，空 | 范围的已提交值和重置值。不可变的 `TimeRange(Start, End)` 两端均为 `TimeOnly` |
| `StartTime`、`EndTime` | `TimeOnly?`，空 | 可独立绑定的已提交端点。缺少一端时 `SelectedRange` 为空，保留已有端点 |
| `DefaultStartTime`、`DefaultEndTime` | `TimeOnly?`，空 | 初始值和重置值，允许只配置一端 |
| `IsStrictStepEnabled` | `bool`，真 | 默认要求键入时间符合步长。关闭后允许输入步长以外的合法时刻，面板选项仍遵循步长 |
| `PopupMarginToAnchor` | `double`，主题值 | 弹层与输入框的间距，单位为 DIP。清除局部值后恢复主题值 |
| `PickerDisplayTime` | `TimeOnly?`，空 | 未选择时的面板定位，缺省从零点定位。打开本身不提交 |
| `MinTime`、`MaxTime` | `TimeOnly?`，空 | 含端点，空表示该侧无限制。上下限相等时只允许这个时刻 |
| `HourIncrement`、`MinuteIncrement`、`SecondIncrement` | `int`，1 | 小时 1 至 23，分秒 1 至 59。以零点、每小时、每分钟的零值为各列起点 |
| `Format` | `string?`，空 | 显式格式同时决定显示、解析、秒列及 AM/PM 列，优先于下两项 |
| `ClockIdentifier` | `ClockIdentifierType.HourClock24` | 可选 `HourClock12` |
| `IsShowSeconds` | `bool`，真 | 未指定格式时展示秒列 |
| `IsConfirmationRequired` | `bool`，真 | 要求显式确认 |
| `IsScrollSelectionEnabled` | `bool`，假 | 用户滚动选择最靠近中心的有效行，仍遵循确认规则 |
| `IsShowNow` | `bool`，真 | 显示当前时间快捷操作 |
| `IsAllowOvernight` | `bool`，假 | 单值和范围共用。开启后倒置的上下限构成跨午夜时段，结束早于开始表示次日结束 |

选择属性均为默认双向绑定的 StyledProperty，启用 Avalonia 数据验证。默认值单向绑定，不启用绑定数据验证。Form 读写 `TimeOnly?` 或 `TimeRange?`，单端有值时 Form 的范围值仍为空。
初始选择和默认值分别以显式提供的整段为先；运行时按最近一次外部更新同步，修改默认值不会覆盖当前选择。
输入一端时不会发布不完整的范围。使用 `Clear()` 清除整个值，`Reset()` 恢复默认值。首次挂载时仅对未提供选择值的端点应用默认值。
显式空值、绑定提供的空值和用户清除优先，重新挂载不恢复默认值。
清除按钮针对已提交的时间或已有任一端的范围，在允许编辑且悬停或聚焦时显示。只读、禁用、单纯预览和未提交的输入不会使空值可清除。
调用 `ClosePicker()` 与设置 `IsPickerOpen=false` 遵循相同的确认规则。固定打开时仍可按 Escape 或调用 `CancelEdit()` 撤销编辑。

单个时刻可直接使用 AXAML 时间字面量。范围字面量使用斜线连接两端，支持 `HH:mm` 与 `HH:mm:ss`。
范围的显示格式与这个配置语法相互独立。

```xml
<atom:TimePicker SelectedTime="{Binding StartTime}" Format="HH:mm"
                 MinTime="08:30" MaxTime="17:45" MinuteIncrement="15" />
<atom:RangeTimePicker DefaultRange="22:30/05:30" Format="HH:mm" IsAllowOvernight="True"
                      MinTime="22:00" MaxTime="06:00" />
<atom:RangeTimePicker StartTime="{Binding ShiftStart}" EndTime="{Binding ShiftEnd}"
                      DefaultStartTime="09:00" DefaultEndTime="18:00" />
```

调用 `ClearEndpoint(RangeEndpoint? endpoint)` 或 `ResetEndpoint(RangeEndpoint? endpoint)` 时，传入 `Start` 或 `End` 撤销草稿并只处理指定端。未配置默认值时重置该端会清空它。`null` 和 `None` 保持值、草稿与打开状态不变，未定义的枚举值抛出 `ArgumentOutOfRangeException`。命令绑定见[日期范围示例](../date-picker/overview.md#3-api-与契约模型)。

## 4. 行为与状态模型

| 操作 | 需要确认 | 无需确认 |
| --- | --- | --- |
| 点选、键盘步进、有效输入 | 编辑候选 | 编辑候选 |
| 悬停、普通滚动 | 临时预览或浏览 | 临时预览或浏览 |
| OK、Enter、双击有效项、Now | 显式确认 | 显式确认，隐藏 OK |
| 普通关闭、焦点移出整个组合控件 | 丢弃未提交草稿 | 仅提交实际编辑过且完整有效的候选 |
| Escape、卸载、模板失效 | 放弃编辑 | 放弃编辑 |
| 外部更新 | 以新提交值重新开始 | 以新提交值重新开始 |

范围确认先记住当前端，再把焦点交给另一端。两端确认后一次写回整个范围。无需确认时切换输入框保留草稿。
同一范围中起止相同合法。关闭时不会交换端点。清除按钮清空整个范围，单端空输入不发布半个范围。
输入框、页脚和时间列之间移动焦点保持编辑。钉住时取消或提交后恢复到最新提交值，生命周期关闭仍释放弹层。

## 5. 视觉与主题模型

独立面板高度为八行。小时、分钟、秒列独立循环并隐藏纵向滚动条，时段列只有两项，不参与循环。
输入表面使用共享 InputControlFrame，状态、Form 和 DataValidationErrors 沿模板投影。
弹层打开时外框保持激活，即使编辑器尚未获取焦点。关闭后外框恢复焦点和悬停对应的边框与光晕。
`OpenMotion` 和 `CloseMotion` 继承自 InfoPickerInput，显式空值关闭对应动画，清除本地值恢复主题配置。
[语义部件](semantic-part.md)包含单值 11 项、范围 12 项。范围多一个 `secondaryInput`，滚动行只通过专用样式定制。

## 6. 控件家族或集成关系

DatePicker 和 RangeDatePicker 复用 TimeView 的时钟显示、键盘和滚动。日期、日期约束、标题、面板高度和确认规则由日期控件管理。
范围弹层随活动输入框调整锚点。输入框占位、附加内容、CompactSpace、尺寸和验证沿用共享输入契约。

## 7. 兼容性不变量

提交不会替换应用绑定，无效输入不改变已提交值。程序定位和循环重定位不产生用户选择。
行容器身份只在视觉生命周期内有效，值以当前选项为准。既有语义路由、Token 归属和输入焦点顺序保持稳定。
公共值类型迁移见[变更记录](changelog.md)。

## 8. 专项模型

### 8.1 格式与精度

支持 `HH:mm:ss`、`HH:mm`、`H:mm`、`hh:mm:ss tt`、`h:mm tt` 等时分和时分秒格式。
小时可用一位或两位，12 小时制要求本地化时段。零点为 12 AM，正午为 12 PM。
按分钟提交时秒为零，按秒提交时舍去秒以下精度。格式未指定时允许省略秒。

### 8.2 时间约束

选项必须存在至少一个满足上下限、步进和范围顺序的组合。无效行不可点选，键盘跳过禁用行。
手动输入不满足约束时禁止确认，普通关闭恢复原值。Now 将时分秒分别向下对齐后校验。
应用写入非步进值时保留原值，面板可以定位到附近的有效选项，但不能以打开或关闭替代用户选择。
无可选行时禁用 Now。关闭严格步长校验后仍可确认满足格式和时段约束的手动输入。运行时调整上下限只刷新候选，不回写当前选择。
未开启跨午夜时，最小值晚于最大值会禁用所有时刻。开启后，整段选择必须连续落在同一允许时段内。例如 22:00 至次日 06:00 允许 23:00 → 02:00 和 01:00 → 05:00，拒绝经过白天的 01:00 → 23:00。没有上下限时允许任意跨午夜范围，端点相等表示零时长。

## 9. 文档导航与验证策略

- [内部实现](implementation.md)说明编辑会话、列布局和生命周期。
- [Token](token.md)与[Semantic Part](semantic-part.md)规定主题与样式入口。
- [弹层钉住契约](../../other/popup/popup-pinned-open-design.md)说明普通关闭与生命周期关闭的区别。
- 验证单值和范围的绑定、Form、输入、焦点、取消、重挂、滚动、RTL、主题切换和日期时间面板。编译型 AXAML 与 NativeAOT 消费覆盖时间和范围值。

## 用户清除

单值与范围控件都支持 `IsClearButtonEnabled`，默认 `True`。设为 `False` 时保留输入和程序赋值能力，隐藏清除按钮。按钮在可编辑、有值且指针停留或键盘焦点位于输入区域时可用。用户通过鼠标或键盘激活按钮并成功清空后触发一次 `Cleared`。事件处理器可读取空值，范围的两个端点均已清空。直接赋空、调用 `Clear()` 和表单重置均不触发该事件。
