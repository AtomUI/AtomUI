# AutoComplete 桌面版实现原理

## 源码职责

[公共契约](overview.md) 由 [AbstractAutoComplete](../../../../../src/AtomUI.Desktop.Controls/AutoComplete/AbstractAutoComplete.cs)
声明。主文件集中处理属性、事件、模板接入、键盘与指针入口及表单接口。输入行为复用
[共享输入层](../input-control-architecture-design.md)，候选导航复用[候选列表](../select/candidate-interaction-design.md)。

| 实现文件 | 维护边界 |
| --- | --- |
| [Completion](../../../../../src/AtomUI.Desktop.Controls/AutoComplete/AbstractAutoComplete.Completion.cs) | 编辑器订阅、值和选项、候选投影、提交与补全 |
| [AsyncLoad](../../../../../src/AtomUI.Desktop.Controls/AutoComplete/AbstractAutoComplete.AsyncLoad.cs) | 查询来源、有效期、防抖、超时、本地和远程结果发布 |
| [Popup](../../../../../src/AtomUI.Desktop.Controls/AutoComplete/AbstractAutoComplete.Popup.cs) | 打开请求、实际开合、尺寸资源、失活和祖先可见性 |
| [CompactSpaceAwareAutoComplete](../../../../../src/AtomUI.Desktop.Controls/AutoComplete/CompactSpaceAwareAutoComplete.cs) | 单行和搜索框共用的排列方向、相邻边框宽度 |
| [AutoCompleteTextArea](../../../../../src/AtomUI.Desktop.Controls/AutoComplete/AutoCompleteTextArea.cs) | 将文本呈现器的光标位置转换到外层输入框坐标，跟随滚动和布局变化 |

## Composition Model

[内置主题](../../../../../src/AtomUI.Desktop.Controls/AutoComplete/Themes/) 以 AbstractAutoCompleteTheme
共享弹层和输入属性。各变体提供独立的 ControlTheme 及其 Token 映射。

```text
AutoComplete / AutoCompleteSearchEdit / AutoCompleteTextArea
└── Panel
    ├── PART_TextBox  (LineEdit / SearchEdit / TextArea 的专用子类)
    └── PART_Popup
        └── PopupFrame
            └── PART_CandidateList
                └── CandidateListItem × 已实现的候选行
```

三个 PART 是模板接入点。PopupFrame 是布局节点，行容器由列表生成和回收。
定制入口见 [Semantic Part](semantic-part.md)。`:candidateopen` 跟随 IsDropDownOpen。
输入框提供清除、字数限制、预编辑和表单反馈，搜索按钮另有独立的忙碌状态。

## 输入、查询与选择

- 编辑器的 TextChanged 在文本和选区更新后到达。仅实际差异回写 Value，预编辑期间停止查询。
  外部赋值使用 SetCurrentValue 保留绑定。编辑器按 MaxLength 截断后，外层接受其有效文本。
- 查询记录输入来源。普通编辑允许弹出，末尾追加可触发行内补全；外部填值只更新候选。
  FilterValue 保存补全前的查询文本。Escape 可恢复它，确认则保留选项的提交文本。
- 本地源在首次读取 Options 或查询时接入 ItemCollection。替换源时将一对删除与添加通知合为一次查询。
  遍历时按引用及位置与旧视图比较，首个差异前无需分配新列表。活动项仍在结果中时按对象身份恢复。
- 过滤使用展示文字或 FilterValueSelector，精确匹配与行内补全使用实际写入的文本。
  禁用行可展示，不能成为自动补全或键盘确认目标。
- CandidateList 独占活动项。Enter 和点击由它确认后再写入 SelectedOption。
  搜索输入框在候选展开时不登记松键搜索，避免一次 Enter 同时提交候选并发起搜索。

## 异步和重入

输入、加载器、查询条件和宿主生命周期界定一次查询。失效时先递增查询序号，再停止防抖和取消等待。
异步协调器按令牌限制等待时间，加载器忽略取消也不能发布晚到结果。查询序号还要在外部事件回调后核对，
因为回调可启动下一次查询、替换模板或卸载控件。

加载任务成功返回后检查 CompleteOptionsLoadResult.IsSuccess。仅当前请求的成功数据可成为只读候选快照。
`IsQueryEnabled` 单独控制查询。停用时保留编辑器与文本绑定，并立即终止等待。长度阈值适用于所有来源。
有加载器时跳过 `Populating`。无加载器时，从事件参数中取得首次提交的候选快照或异步任务。
无提交且未取消才筛选本地源。外部结果不覆盖 `OptionsSource`，也不由本地源通知刷新。
两种异步路径都在 UI 线程触发 `OptionsLoaded`，成功后才更新列表并触发 `Populated`。

## 模板、弹层与资源

- 模板拥有输入框、弹层和列表。模板退役时解除输入、提交、取消、开合事件，清除旧穿透目标并关闭旧弹层。
  同模板重新挂载时恢复输入和窗口失活订阅。首次展开前才观察行高和内边距，后续展开复用该订阅。
  卸载时取消尺寸观察、清空候选投影并终止查询。
- 普通开合请求允许取消。完成事件取自真实 Popup，退出动画中重开时取消退出。
  钉住时禁用普通轻触关闭，失效宿主走[生命周期关闭](../../other/popup/popup-pinned-open-design.md)。
- 基类在打开、调整大小和宽度变更时调用 `GetPopupWidth(inputWidth)`。派生类可返回固定宽度或
  `double.NaN`。仅按内容测量时使用主题上下限。受保护的 `InputBox` 和 `CandidateList` 始终指向当前模板。
  最大高度按[行高、内边距和实例上限](token.md)计算。多行输入始终在同一坐标系内
  计算光标上下沿与宿主边缘的距离，实际放置和翻转由 Popup 处理。
- 主题负责动效、校验状态、长度限制和输入部件的固定绑定。焦点通过 TopLevel 的公开 FocusManager 查询。
  维护模板时同时检查专用 Style、原生校验、关闭动效、重挂载和 NativeAOT 下的编译绑定。
