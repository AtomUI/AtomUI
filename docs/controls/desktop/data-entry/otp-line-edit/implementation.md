# OtpLineEdit 桌面版实现原理

公共契约见 [OtpLineEdit 概览](overview.md)，样式入口见 [Semantic Part 契约](semantic-part.md)，尺寸与间距见 [Token 设计](token.md)。共享输入层见 [输入控件架构](../input-control-architecture-design.md)。

## 1. 实现定位

控件把一段验证码呈现为若干字符格。根控件持有键盘焦点，输入法和剪贴板均向同一编辑入口提交数据。每格只显示当前文本元素、掩码或占位符。

## 2. 源码文件结构

| 源码 | 职责 |
| --- | --- |
| [AbstractOtpInput.cs](../../../../../src/AtomUI.Controls/Input/AbstractOtpInput.cs) | 值、长度、活动位置、按键、剪贴板、表单与自动化 |
| [OtpLineEdit.cs](../../../../../src/AtomUI.Desktop.Controls/OtpLineEdit/OtpLineEdit.cs) | 根模板、格子更新、指针、输入法及表单反馈 |
| [OtpLineEditCellInfo.cs](../../../../../src/AtomUI.Desktop.Controls/OtpLineEdit/OtpLineEditCellInfo.cs) | 可复用的单格显示数据 |
| [OtpLineEditCell.cs](../../../../../src/AtomUI.Desktop.Controls/OtpLineEdit/OtpLineEditCell.cs) | 输入框状态、占位符及光标 |
| [OtpLineEdit.SemanticParts.cs](../../../../../src/AtomUI.Desktop.Controls/OtpLineEdit/OtpLineEdit.SemanticParts.cs) | 语义部件声明与选择器路径 |
| [OtpSeparatorPresenter.cs](../../../../../src/AtomUI.Desktop.Controls/OtpLineEdit/OtpSeparatorPresenter.cs) | 按字体度量定位分隔符 |
| [OtpLineEditSeparatorContext.cs](../../../../../src/AtomUI.Desktop.Controls/OtpLineEdit/OtpLineEditSeparatorContext.cs) | 模板的分隔符内容与索引 |
| [OtpLineEditToken.cs](../../../../../src/AtomUI.Desktop.Controls/OtpLineEdit/OtpLineEditToken.cs) | 格宽、间距、连排策略 |
| [OtpLineEditTheme.axaml](../../../../../src/AtomUI.Desktop.Controls/OtpLineEdit/Themes/OtpLineEditTheme.axaml) | 列表、容器模板、动作区 |
| [OtpLineEditCellTheme.axaml](../../../../../src/AtomUI.Desktop.Controls/OtpLineEdit/Themes/OtpLineEditCellTheme.axaml) | 字符、光标、接缝和表面差异 |

## 3. 核心类职责

`AbstractOtpInput.Text` 是默认双向、启用数据校验的 `StyledProperty`。初始化期间保留未强制转换的输入，初始化完成时按最终长度处理一次。后续缩短长度直接提交裁剪结果，不再对旧输入重新求值。`NormalizeLength` 允许派生控件约束长度，外层仍保留至少一格。

输入先经过 `InputFormatter` 和 `InputMode`。按有效片段覆盖后，`TextFormatter` 处理整段，最后按字符模式和 Unicode 文本元素数校验。外部赋值视为整段替换。删除只处理剩余整段，清空跳过两个格式化器。控件编辑使用 `SetCurrentValue` 保留原绑定，已处理的值和绑定回传的相同文本不会再次格式化。

`OtpLineEdit` 按 `Length` 管理 `OtpLineEditCellInfo` 列表。列表第一次被模板读取时创建，改变长度只增减尾部元素。`OtpLineEditCell` 复用 `InputControlFrame` 的表面状态和过渡，在自己的模板内呈现字符和光标。每个格子持有一个 `OtpLineEditCellContext`，字符模板只收到最终呈现文本，掩码状态下仅收到掩码。切换方向时更新 `VisualIndex`，保留 `CellIndex` 和原文。`GetVisualCellIndex` 按当前方向计算从左到右的视觉位置。

## 4. 状态与数据流

1. 输入或赋值经过格式化、模式过滤和长度限制。文本按 Unicode 文本元素计数。
2. 根控件一次提交整个值，约束活动索引并更新 `:filled` 和 `:empty`。仅从未填满进入填满时触发 `Completed`，随后通知表单及冒泡的 `TextChanged`。只改长度也可能进入填满状态，此时值未变就不发文本变更通知。
3. 视图读取当前值。普通 ASCII 编辑跳过前后不变的格子，复杂文本按文本元素边界遍历。展示数据按值去重，移动时仅更新新旧活动格。
4. 原生校验错误或表单错误优先，其次是表单警告，最后应用手动状态。表单的值与验证图标分别通过 `IFormItemAware` 和 `IFormItemFeedbackAware` 传递。

## 5. 组合结构模型

### 控件角色图

```text
OtpLineEdit
  Panel#PART_RootPanel
    StackPanel
      ItemsControl#PART_CellsHost (.semantic-cell-list)
        ContentPresenter
          StackPanel (.semantic-scope-cell)
            OtpLineEditCell (.semantic-cell)
              Panel
                PixelAlignedBorder#PART_Frame
                  Panel
                    TextBlock#PART_Character
                    Canvas
                      Rectangle#PART_Caret
                Canvas
                  PixelAlignedBorder#PART_LeadingSeam
            Border (.semantic-separator)
              OtpSeparatorPresenter#PART_SeparatorPresenter
      InputClearIconButton#PART_ClearButton
      ContentPresenter#PART_FormFeedBack
```

### 协作节点

| 节点 | 类型 | 来源 | 生命周期 owner | 影响的 public API | 稳定性 | 使用边界 |
| --- | --- | --- | --- | --- | --- | --- |
| 根 | OtpLineEdit | 应用 | 视图 | 全部 | public | 统一赋值、焦点和自动化入口 |
| PART_CellsHost | ItemsControl | 根模板 | 根 | Length | template-stable | 内置布局与输入法精确定位需要此部件 |
| 字符格 | OtpLineEditCell | 数据模板 | 列表容器 | SizeType、Status | internal-observable | 定制使用 cell 专用 Style |
| 分隔区 | Border | 数据模板 | 列表容器 | Separator | internal-observable | 每格都存在，末格和无内容时隐藏 |
| PART_ClearButton | IconButton | 根模板 | 根 | IsClearButtonEnabled、ClearIcon | template-stable | 可选，点击清空 |
| PART_FormFeedBack | ContentPresenter | 根模板 | 根 | 表单反馈 | template-stable | 可选，显示当前反馈对象 |

## 6. 生命周期与模板接入

模板替换时解除旧按钮订阅并释放列表引用。套用新模板后取得列表、连接清除按钮。相同模板重新挂载保留按钮连接。更换反馈对象或离开逻辑树时释放旧订阅，重新挂载时按当前状态恢复。

输入法仅在根控件可编辑且聚焦时取得客户端。布局完成和活动位置变化时重新定位光标，矩形变化才通知平台。失焦、关闭输入法或离开视觉树时解除布局监听。客户端不向平台公开周边文本，也不在格内显示预编辑串。

## 7. 交互与事件处理

- 按下字符格时沿命中节点找到对应的显示项。先让根获取焦点，再按逻辑索引定位，最多到第一个空格。清除按钮和分隔符不参与索引计算。
- 左右键按照视觉方向移动，RTL 下反转增量。`Home` 回首格，`End` 到第一空格或末格。
- 退格删除当前字符，当前位置为空时删除上一字符。Delete 删除当前字符，删除末字符后回到上一个已填位置。
- 平台复制快捷键读取完整值，包含只读状态。自动化值按显示掩码返回。平台粘贴在发起时记录编辑版本，期间再次粘贴、焦点或索引变化、编辑条件变化、清空和卸载均使旧结果失效。

## 8. 内部算法与关键流程

以 `123456` 的第二格为起点，格式化函数去掉短横线后，`9-8` 占两个位置。保留前缀 `1` 和后缀 `456`，一次写入 `198456`。没有有效输入时保留原值。输入位置使用格索引，字符串切片使用对应的 UTF-16 边界。

字符居中排列，光标锚点位于文字布局的末端，空格的光标居中。非活动空格显示占位符。分隔符模板接收从零开始的 `CellIndex` 和从一开始的 `SeparatorIndex`。普通输入和方向键不重建上下文。文本分隔符按字形墨迹范围居中，缺少度量或使用自定义内容时不平移。

## 9. 资源、性能与 AOT 边界

通过编译绑定连接显示项与模板。外观变化时更新各格共享的状态，格子无需自行订阅根的属性变化。格宽由主题处理，画刷按 `CellBorderBrush`、根 `BorderBrush`、帧状态的顺序取值。连排状态由设计语言提供的 Token 与显式分隔符共同决定。

## 10. 维护不变量

根控件是唯一可提交值和实际输入焦点的所有者。模板、主题、动效、掩码和校验状态变化保持文本与完成状态。只读阻止用户编辑，仍允许程序赋值。原生验证错误由其来源负责清除。

## 11. 测试与验证

核对绑定回写、事件顺序、覆盖与删除、异步粘贴、指针命中、RTL、输入法矩形和自动化值。重套模板及重挂后核对旧按钮失效、反馈恢复及旧对象可回收。设计语言切换后检查格宽、间距、语义样式、连排接缝及焦点轮廓。发布验证读取模板真实呈现的字符。

## 位序与校验提示

编辑器的自动化对等体在位置、长度、状态、说明或语言变化时比较并发布属性变化。位序按逻辑输入顺序从 1 开始。语言订阅与可视树挂载期一致，脱离后解除。
