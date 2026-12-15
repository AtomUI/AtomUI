# CheckBox 桌面版架构设计

## 1. 控件定位

`AtomUI.Desktop.Controls` 包提供 `CheckBox` 和 `CheckBoxGroup`。前者表达单个选项的布尔值或半选状态，后者管理一组选项的多选值。两者都能作为 Form 字段使用。

## 2. 设计语言

Ant Design、PrimeNG 和 Shadcn 使用同一套选择和输入契约。指示框、标记、间距与配色遵循当前设计语言的[控件 Token](token.md)。切换预设、明暗或密度应保留已有选择与焦点。界面语言只影响 Gallery 的文案。

## 3. API 与契约模型

| 入口 | 语义 |
| --- | --- |
| `CheckBox.IsChecked` | `false` 未选，`true` 已选，`null` 半选。继承的 `IsThreeState` 控制用户能否循环到半选 |
| `Content`、`ContentTemplate` | 控制指示框旁的内容。空内容隐藏标签并释放其布局空间 |
| `IsMotionEnabled`、`IsInteractionEffectEnabled` | 分别控制状态动效和操作反馈。关闭状态动效也关闭反馈 |
| `CheckBoxGroup.Items`、`ItemsSource` | 直接声明子项或提供数据源，两种模式遵循 Avalonia ItemsControl 的互斥规则 |
| `ItemTemplate`、`DisplayMemberBinding` | 自定义项模板接收原始数据。两种显示方式互斥 |
| `CheckedItems` | 可空的 `IList`，默认双向绑定，支持数据验证。用户切换时发布新列表 |
| `CheckedChanged` | 冒泡事件，成员增减由 `CheckBoxGroupCheckedChangedEventArgs` 的 `AddedItems` 和 `RemovedItems` 表达 |
| `Orientation`、`ItemSpacing`、`LineSpacing` | 默认水平换行，分别控制方向、同行间隔和行间隔 |

## 4. 行为与状态模型

单体沿用 Avalonia 的点击、键盘、命令和自动化切换。Form 写入布尔值或半选值，清空单体得到未选。嵌套在内容里的另一个复选框独立报告自己的值。

组内选项按数据项相等性判断，等值项共享选择，业务上独立的选项应提供可区分的对象。只有 `true` 计入多选。禁用项可以保留已有选择，用户不能切换它。全选和半选汇总由业务层按可选范围计算。

## 5. 视觉与主题模型

`CheckBox` 的外框消费背景、边框、圆角和内边距。指示框与内容呈现器分别对应 [icon 和 label](semantic-part.md)。状态改变时保留这两个部件。组内的复选框继承组动效设置，局部值优先。组级 `ItemsPanel` 默认使用 WrapPanel。

## 6. 控件家族或集成关系

静态子项使用原控件。数据项由桌面组创建 `CheckBox`。`ICheckBoxOption` 提供默认内容、可用性和初始选择，`CheckBoxOption` 是其简单实现。需要持续更新标签时可提供绑定到可观察属性的自定义模板。

Form 读取组选择无需等待布局。TreeView、Transfer、Menu 和 DataGrid 等宿主各自管理业务状态，复用单体的三态和视觉反馈。

## 7. 兼容性不变量

重新挂载、切换主题和替换模板均不得重新导入已清空的初值。模板定制遵循 ItemsControl 的呈现器契约和 CheckBox 的语义部件契约。升级及重编译要求见[变更记录](changelog.md)。

## 8. 选择与集合

- 未指定选择时，已勾选子项和选项提供默认值。显式选择优先，可以先于数据源赋值。
- 指定空列表或 `null`、执行 Form 清空，均清除当前选择。清空后添加项目不会重新套用选项默认值。
- 附加期间跟踪 `INotifyCollectionChanged`。重新挂载时读取集合的最新内容。普通列表原地修改没有通知，应重新赋值。
- 用户切换时组向绑定源写回新列表。调用方应读取当前属性，避免持有并修改过期列表。
- 项目移动保持选择。移除、替换和重置时保留仍存在的等值项。选择集合只改变顺序时不产生增减事件。

## 9. 文档导航与验证策略

[实现原理](implementation.md)说明状态归属和容器生命周期。[Token 设计](token.md)和[语义部件](semantic-part.md)分别定义默认外观和定制边界。

验收从 [Gallery 示例](../../../../../controlgallery/AtomUIGallery/ShowCases/DataEntry/CheckBox/Views/CheckBoxShowCase.axaml)进入，检查静态组、数据组、受控值、全选联动和专用样式。换源和重套模板时同时核对界面、公开值、事件差集和 Form 值。
