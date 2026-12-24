# TimePicker 桌面版实现原理

## 1. 实现定位

[公共契约](overview.md)由宿主维护。编辑会话只处理值和状态，时间视图负责展示与输入。历史变化见[变更记录](changelog.md)。

## 2. 源码文件结构

实现位于 `src/AtomUI.Desktop.Controls/TimePicker`。单值与范围主文件维护公开声明、Form 适配和生命周期入口。
`TimePickerEditSession` 维护草稿，格式化与约束由时间专用逻辑处理。`TimePickerPresenter` 与 `TimeView/` 负责弹层。
`Themes/` 保存模板，`Localization/` 提供内置语言，pt-BR 由语言包提供。主题变量见 [Token 设计](token.md)。

## 3. 核心类职责

宿主拥有已提交值，InfoPickerInput 管理弹层、焦点、关闭原因和悬停伪类。RangeInfoPickerInput 负责焦点交接和指示条。RangeTimePicker 将弹层锚定到活动输入框，模板根据实际锚点设置对齐方向，保留显式定位。
结束编辑会清空活动端点，退出动画仍使用原锚点及其对齐方向。焦点仍在结束框时，按 Enter 重开仍定位到结束端。
Presenter 连接编辑会话和模板。TimeView 处理列间导航、显示时间、预览和列选择。TimePickerColumn 只处理本列的物理滚动与行容器。
DatePicker 通过 TimeView 的边界传递日内时间，不使用独立时间选择器的范围提交规则。

## 4. 状态与数据流

打开时拍下提交值，分开保存两个端点的原始文本、候选和确认进度。初始定位不标记编辑。
原始输入与候选分离，预览只覆盖当前显示。每次输入、选项变化或重新配置都重新推导确认能力，即使时间数值未变。
显式确认、普通关闭、取消和生命周期关闭进入同一会话。范围在基类撤销活动端之前完成收口。
会话结束后才写回宿主，避免绑定同步回调重入旧草稿。外部更新在编辑中建立新的基准。

## 5. 组合结构模型

```text
TimePicker / RangeTimePicker
├─ AddOnDecoratedBox → InfoPickerTextBox × 1 或 2、清除按钮
└─ PickerPopup → ArrowDecoratedBox → TimePickerPresenter
   └─ DockPanel
      ├─ PixelAlignedBorder → Now、OK
      └─ TimeView → Grid → 列宿主 → ScrollViewer → TimePickerColumn → TimeViewCell
```

| 节点 | 稳定性 | 维护边界 |
| --- | --- | --- |
| `PART_InfoInputBox`、`PART_SecondaryInfoInputBox` | template-stable | 输入原文和焦点，第二输入仅在范围存在 |
| `PART_TimeView`、`PART_NowButton`、`PART_ConfirmButton` | template-stable | Presenter 接收操作，模板绑定按钮状态 |
| `PART_PickerContainer` 与四个 Selector | template-stable | 展示时、分、秒、时段并接受所属终端的 Token |
| 时间列与复用行 | internal-observable | 视口约束实例数，业务层通过值和[专用语义样式](semantic-part.md)操作 |

## 6. 生命周期与模板接入

首次打开时创建 Presenter，普通关闭后再次打开复用。窗口失活订阅只在宿主挂载且弹层打开时存在。
更换模板时结束编辑、解除旧部件订阅并保留只读的 `PickerPresenter`。离树时释放 Presenter 与 Token 转发。派生类访问输入框和弹层的时机见[共享选择器扩展点](../date-picker/implementation.md#6-生命周期与模板接入)。
重新挂载会恢复编辑器、外框、清除按钮和 Popup 订阅。范围模板先解析第二输入框，确保提前请求打开时可以定位。
Presenter 重新应用模板时解除旧时间视图和按钮事件。TimeView 重新套用模板时解除列事件及 Token 转发。
每列只在挂载期间观察当前 ScrollViewer。移除行时释放指针事件和行级绑定。
不可通过额外 Dispatcher 延迟修正顺序，也不可将卸载作为普通失焦提交。

## 7. 交互与事件处理

输入框保留光标操作。没有待编辑的原文时，左右键按屏幕方向切换可见列，RTL 下反转方向。
上下键、PageUp/PageDown、Home/End 只选择有效项。Enter 显式确认，Escape 从输入或弹层取消整次会话。
列内优先处理 BringIntoView，剩余请求在 TimeView 截止。悬停以实际行和裁剪后的视口为准，离开后恢复原始输入或候选。

## 8. 内部算法与关键流程

- 从显式格式或时钟制式与秒列开关得到唯一格式。解析、显示、测量和列组成使用同一结果。只在格式、字体、文化或尺寸约束变化时更新推荐宽度。
- 时间规则按小时、分钟、秒逐级判断可行性。切换上级列后保留可用的下级值，失效时定位到合法组合。12 小时制的时段转换与悬停、选择共用。
- 跨午夜时段拆成午夜前后两段生成选项。范围按相对最小值的日内距离校验，拒绝穿过禁用时段的选择。严格步长只控制提交时的步长约束，不改变选项列表。
- 物理视口高为 V，行高为 H。循环列按可见行数和上下缓冲配置容器，逻辑周期由允许值个数及步长决定。短序列重复值以覆盖视口。
  行坐标使用 DIP，中心定位留白为 `max(0, V - H) / 2`。滚动更新跨入视口的行，周期重定位保留小数偏移。
- 程序同步不派发选择事件。用户滚动仅在开启滚动选值时更新候选，普通浏览保留原值。重用行必须同步文字、可用性、选中、键盘高亮和辅助功能名称。

## 9. 资源、性能与 AOT 边界

模板内使用 TemplateBinding 和编译绑定，运行时生成的行由列负责。时间值和范围值使用静态可解析的转换入口。
按宿主转发 Token owner，避免时间单元继承 ScrollViewer 身份。固定视觉结构留在 ControlTheme，Transitions 放在样式 Setter。
分别测量首次打开、重复打开、按键、滚动和 Gallery 导航，记录实例数、分配量、耗时与旧对象回收。

## 10. 维护不变量

`RangePickerValues` 使用 `SetCurrentValue` 协调范围与两端绑定。缺少一端时不把合成的空范围重新解释为清空命令。预览、滚动定位、切换端点和卸载均不单独发布范围。
不改变独立八行视口、日期时间面板高度、循环列隐藏滚动条或整行命中。时段列非循环。输入状态沿用[共享输入架构](../input-control-architecture-design.md)。

## 11. 测试与验证

复用 `--verify-timepicker-states` 验证延迟创建、复用和卸载。通过原始 Gallery 步进示例验证非对齐值。
临时验收覆盖切换端点、同值恢复、绑定、Form、快速重开、模板替换、视口、鼠标、滚轮、RTL、主题和回收。
验证 DatePicker 与 RangeDatePicker 的日期和时间合成。清理后对改动模块定向验证。

## 清除通知

共用的 `InfoPickerInput` 根据开关、有效启用状态、只读状态、焦点和当前值更新清除按钮。按钮请求经 `NotifyClearButtonClicked` 分派至各控件的清除实现，恢复键盘焦点并确认无剩余值后再发出通知。
