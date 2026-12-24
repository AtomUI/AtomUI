# Form 桌面版实现原理

本文档描述 Form 桌面版的表单项容器、布局配置传播、值读写、验证编排、反馈控件、按钮路由、动态表单项和 Token 资源边界。输入控件共享分层见 [输入控件共享架构设计](../input-control-architecture-design.md)，公共设计与 API 契约见 [Form 桌面版架构设计](overview.md)，Token 语义见 [Form Token 设计](token.md)，变化记录见 [Form Changelog](changelog.md)。

## 1. 实现定位

Form 的实现以 `ItemsControl` 为容器基础，`FormItem` 作为字段级容器，`IFormItemAware` 作为输入控件接入边界。实现文档聚焦 Form 自身的状态编排、验证生命周期、模板接入和维护边界，不重新说明 Avalonia ItemsControl、Button 或通用输入控件的基础行为。

## 2. 源码文件结构

主要源码：

- `src/AtomUI.Controls/Form/FormEnums.cs`：布局、必填标记、验证触发、验证策略和验证状态枚举。
- `src/AtomUI.Controls/Form/IForm.cs`：Form 容器操作接口。
- `src/AtomUI.Controls/Form/IFormItem.cs`：FormItem 字段级值读写和验证接口。
- `src/AtomUI.Controls/Form/IFormItemAware.cs`：输入控件接入 Form 的值、清空、状态和事件接口。
- `src/AtomUI.Controls/Form/IFormValidateFeedback.cs`、`FormValidateFeedback.cs`：验证反馈控件契约和基础实现。
- `src/AtomUI.Controls/Form/IFormValidator.cs`、`Validators/*.cs`：验证器契约和内置验证器。
- `src/AtomUI.Controls/Form/FormValues.cs`、`FormValidateMessage.cs`、事件参数类型：表单值和验证事件数据结构。
- `src/AtomUI.Controls/Form/AbstractForm.cs` 与 `AbstractFormItem.cs`：字段注册、值快照、提交与重置、校验与错误归属。Desktop 类型提供布局、响应式列宽与反馈模板。
- `src/AtomUI.Desktop.Controls/Form/FormItem.cs`：字段级布局、模板接入、内容接入、Form 配置接收、反馈创建和响应式列宽。
- `src/AtomUI.Controls/Form/AbstractFormItem.Validation.cs`：按字段配置执行校验器，按声明顺序收集错误和警告。
- `src/AtomUI.Desktop.Controls/Form/FormItemDecorator.cs`：组合输入控件的表单能力转发。
- `src/AtomUI.Desktop.Controls/Form/FormItem.SemanticParts.cs`：FormItem Semantic Part 声明（`label`、`content`、`extra`、`help`、`helpItem`）。
- `src/AtomUI.Desktop.Controls/Form/FormContentBinding.cs` 统一转发输入尺寸、外观和动效配置。
- `src/AtomUI.Desktop.Controls/Form/SubmitButton.cs`、`ResetButton.cs`：表单操作按钮和路由事件。
- `src/AtomUI.Desktop.Controls/Form/FormToken.cs`：Form 控件 Token。
- `src/AtomUI.Desktop.Controls/Form/Themes/*.axaml`：Form、FormItem、Decorator、Feedback 和操作按钮主题。

## 3. 核心类职责

`AbstractForm` 持有已登记字段、有序值快照、外部错误和整表校验请求。`AbstractFormItem` 观察输入值，管理字段校验、触发方式和错误状态。`Form` 创建桌面字段容器，处理提交、重置和删除按钮的路由事件。`FormItem` 管理标签布局、响应式列宽、帮助消息和反馈控件。

`FormItemDecorator` 是组合控件适配器。它自身作为一个 `IFormItemAware` 暴露给 FormItem，并把表单值、清空、Form 扩展状态和 feedback 转发给内部 `Child`。字段沿 `IFormItemWrapper` 观察各层 `DataValidationErrors`。替换 `Child` 时解除旧输入的订阅，读取新输入已有的错误，即便两个输入的值相同也更新反馈。

`SubmitButton` 和 `ResetButton` 不直接调用父 Form 方法，而是通过冒泡路由事件交给 Form 类处理。`SubmitButton` 在 watch 模式下额外订阅 owner Form 的 `IsFormValid`。

## 4. 状态与数据流

声明项随 `ItemsView` 的增删与替换登记，移动只改变顺序，集合重置时重新核对成员。模板应用不会再次逐项发布值快照。
生成容器在准备时登记，在清理时移出。重新挂载时，字段恢复内容订阅并核对离线期间的值变化。
共享层以样式优先级绑定宿主的校验触发方式、反馈开关和布局，字段退出时解除绑定。桌面主题的展示属性绑定读取字段登记的 `OwnerForm`。字段移入另一个 Form 时，这些绑定切换到新宿主，字段上的局部值优先。

用户输入先更新字段状态和值快照，再通知 Form 和其他字段。`SetFormValues`、`Reset` 在批量写入结束时发布一次完整快照，随后按输入控件的回报顺序派发 `ItemValueChanged`。文本输入可能稍后才通知已经写入的值；这类回报使用已有快照。紧随其后的不同值按新编辑处理。

提交开始时记录参与字段和当时的值。校验成功后，`Validated`、`NotifySubmit`、`Submitted` 使用这份快照。参与字段变更值、改名、更换内容、被移出或表单卸载时，旧请求取消。在用户回调返回时再次检查取消状态。

初始值在字段具有名称和内容后按本次登记应用一次。之后修改 `InitialValues` 在下次重置时生效。

## 5. 生命周期与模板接入

字段只在 `RequiredMark=Customize` 且为取值项时订阅表单的自定义标记及模板。
可选、必填文案和自定义内容只在各自的显示条件成立时绑定，切换模式时按当前语言和字段状态重新取值。

直接声明项按当前集合成员登记，数据项由已生成的容器参加。字段移出时释放宿主引用和配置订阅，即使字段从未显示或没有内容也走同一条解除路径。展示行保留布局绑定，不订阅内容值，也不向内容写入状态。值项切为展示行时取消在途请求，解除内容订阅并清除该项写入的校验错误。
启用删除时，模板用 `Decorator` 保留列宽。满足删除条件的行才通过 AXAML 的 `Template` 创建按钮。
图标按对应表单的 `ItemDeleteButtonIcon` 创建，切换模板或主题时重新求值。

FormItem 进入视觉树时接入内容外观、反馈和媒体断点，退出时解除订阅并取消校验。替换内容会清掉旧输入上的 Form 错误、反馈及缓存值。替换模板会释放旧消息控件、模板部件及其对字段的样式订阅。FormItem 初始化完成后才为已有 Tooltip 补默认图标，此时声明的自定义图标已经可用。之后按 Tooltip 变化创建或释放默认问号，换成自定义图标时释放旧默认图标。

模板 part 维护要求：

- `PART_BodyLayout`、`PART_LabelLayout` 和 `PART_ContentLayout` 是 FormItem 布局算法的稳定入口。
- `FormTheme.axaml` 中的 `PART_ItemsPresenter` 是 Form ItemsPresenter 的稳定入口。
- 重新套用模板时必须允许布局重新计算，不能把旧 part 的尺寸缓存当作新模板尺寸。

Semantic Part marker 映射（契约定义见 [Form Semantic Part 契约](semantic-part.md)）：

| Part | marker 节点 | 声明方式 |
| --- | --- | --- |
| `label` | `FormItemTheme.axaml` 模板内 `TextBlock#PART_Label` | `Classes.semantic-label="True"` 静态 marker。 |
| `content` | `FormItemTheme.axaml` 模板内 `ContentPresenter#ContentPresenter` | `Classes.semantic-content="True"` 静态 marker。 |
| `extra` | `FormItemTheme.axaml` 模板内 `ContentPresenter#ExtraPresenter` | `Classes.semantic-extra="True"` 静态 marker。 |
| `help` | `FormItemTheme.axaml` 模板内 `StackPanel#ExtraInfoLayout` | `Classes.semantic-help="True"` 静态 marker。 |
| `helpItem` | `ExtraInfoLayout` 内逐条消息 `TextBlock` 与静态 `TextBlock#HelpText` | 消息节点在代码中用生成的 semantic class 常量添加 marker；`HelpText` 用 `Classes.semantic-help-item="True"` 静态 marker。 |

descriptor 由 `FormItem.SemanticParts.cs` 的 `[SemanticPart]` 声明经生成器产出；`root` 隐式加入。前四个 Part 均为
静态模板节点，`RuntimeCreated=false`；`helpItem` 是 `Multiple` Part，消息节点由验证结果应用的统一写入点在
`ExtraInfoLayout` 中逐条创建、重建和清空（`RuntimeCreated=true`，顺序为消息在前、`HelpText` 在后）。`Form`、
`FormItemDecorator`、`FormValidateFeedback`、`SubmitButton`、`ResetButton` 不声明 descriptor。

## 6. 交互与事件处理

提交路径：

```text
SubmitButton.OnClick()
  → SubmitButton.SubmitEvent
  → Form.HandleSubmitButtonClick()
  → Form.Submit()
```

重置路径：

```text
ResetButton.OnClick()
  → ResetButton.ResetEvent
  → Form.HandleResetButtonClick()
  → Form.Reset()
```

删除路径：

```text
ItemDeleteButton click
  → DeleteFormItem()
```

焦点验证路径：

```text
FormItem.OnLostFocus()
  → if trigger OnBlur and focus has left the field scope
  → validate immediately outside a programmatic write
```

`SubmitButton.IsWatchValidateResult` 的 owner 查找同时支持逻辑树和视觉树。控件 attach 时配置 owner，detach 时释放 `IsFormValid` 订阅；关闭 watch 模式会释放 owner 并停止自动禁用。

## 7. 内部算法与关键流程

### 7.1 响应式布局计算

`FormItem.ConfigureLayout()` 按布局方向和标签可见性配置 `PART_BodyLayout`。行列结构相同时只改列宽。
每次挂载都读取当前媒体宿主的断点。标签和输入各自在分配到的列内测量，布局完成后无需回写 `MaxWidth`。

水平布局：

```text
Column 0 = LabelColInfo at current MediaBreakPoint or 1*
Column 1 = WrapperColInfo at current MediaBreakPoint or 3*
Label and content stay in row 0
```

垂直布局：

```text
Single star column
Row 0 = label
Row 1 = content
```

隐藏标签时：

```text
Single star column
Content occupies row 0 / column 0
```

`IsLabelVisible` 控制标签列，`IsEffectiveColonVisible` 结合 `IsColonVisible`、标签文本和布局判断冒号的实际可见性。启用删除功能时保留操作列，只有值项数量超过 `MinItemCount` 才为值项生成按钮。

`EffectiveItemSpacing` 在 `ItemSpacing` 未设置时使用当前布局的主题值。普通布局把间距作为 `ExtraInfoLayout` 的最小高度，行内布局把间距交给根面板。帮助和校验消息自然撑高消息行。

### 7.2 验证运行与取消

普通和静默校验各自持有一份请求，新请求取代同通道的旧请求。`Submit` 和 `Validate` 在让出 UI 线程前登记请求，调度器恢复执行时先检查取消令牌。
替换验证器列表、修改可观察集合或变更策略会撤销原校验结果。普通列表原地修改不发通知，调用方应替换列表。
在等待其他字段期间，已完成字段的外部错误或原生错误发生变化同样会取消过期请求。
字段输入、内容或身份变化会使依赖该字段的在途请求失效。普通校验更新可见状态；静默校验只返回报告。串行等待单个校验器、并行等待所有校验器时都响应取消，即使第三方任务继续运行也能结束 Form 的等待。

### 7.3 验证策略执行

`ExecuteValidatorsAsync()` 根据 `ValidateStrategy` 选择并行或顺序执行。

- 并行策略先收集所有 validator task，再 `Task.WhenAll()`，最后按原 validator 顺序聚合结果。
- 顺序策略逐个 await，`StopWhenFirstFailed` 在 error 后停止。
- warning 和 error 分别收集消息；存在 error 时最终状态是 `Error`，否则存在 warning 时是 `Warning`，否则是 `Success`。

### 7.4 结果应用、DataValidationErrors 和消息构建

字段在确认当前请求有效后提交结果，更新以下状态：

- `ValidateErrorMessages`
- `ValidateWarningMessages`
- `ValidateStatus`
- `ValidateResult`
- 内容控件 `DataValidationErrors` 中由 Form 拥有的 error
- 内容控件 `NotifyValidateStatus(status)` 扩展状态
- 逐条消息 items（`helpItem` 运行时节点）
- `ValidateChangedEvent`

Form validator 产生的 error 必须写入内容控件的 `DataValidationErrors`，使 native binding validation、`DataValidationErrors.HasErrors`、`:error` 和由 `InputControlFrame` 投射的输入表面 error 视觉使用同一条通道。Form 清理时只能移除 Form-owned error，不能调用无差别清理导致 ViewModel 或 binding 写入的 native error 丢失。

错误和警告消息被逐条构建为带 `semantic-help-item` marker 的 `TextBlock`，插入 `ExtraInfoLayout` 并分别使用
`ErrorMessageForeground` 与 `WarningMessageForeground`；静态 `HelpText` 是 `Help` 文案的固定 `helpItem` 实例。
相同位置的消息复用 `TextBlock`，多出的节点随消息移除。消息按输入、外部、校验错误和警告排列，`Help` 保持在消息之后。警告没有 Avalonia native validation 等价语义，
因此只保留在 Form 消息、`ValidateStatus=Warning` 和控件扩展视觉状态中，不写入 `DataValidationErrors`。

### 7.5 Form 有效性聚合

`IsValidationParticipant` 统一决定校验和有效性汇总的范围。值项需要具备表单感知内容或至少一条规则。
无名值项也参与汇总。`ValueKey` 只为具名值项保存登记键，换宿主、改名、替换内容或切换 `IsValueItem` 时更新。隐藏字段先读取自身的 `IsValidatedWhenHidden`，未指定时跟随 `ValidateScope`。参与范围改变会取消受影响的普通、静默及自动校验。值快照仍读取所有具名值项。`Success` 和 `Warning` 满足有效性条件，`Default`、`Validating`、`Error` 会使表单无效。字段开始或结束校验以及字段移出时重新汇总。提交按钮开启监听后，把有效性叠加到实际启用状态，业务设置的 `IsEnabled` 仍然有效。

### 7.6 尺寸转发

`FormContentBinding.Bind()` 处理新旧尺寸接口：

```text
ICustomizableSizeTypeAware target
  → BindUtils.RelayBind same CustomizableSizeType property
ISizeTypeAware target
  → BindUtils.RelayBind with CustomizableSizeType to SizeType conversion
other target
  → Disposable.Empty
```

这类 binding 的目标是运行时内容控件，不是固定模板 part，因此由 FormItem 或 FormItemDecorator 的内容生命周期管理。

## 8. 资源、性能与 AOT 边界

Form 不依赖运行时反射扫描控件能力。控件协作通过显式接口、固定 template part、路由事件、Avalonia property 和 XAML 模板完成。

资源和生命周期边界：

- FormItem 内容变化时释放旧内容的 `ValueChanged` 订阅、feedback 引用和尺寸/style/motion relay binding。
- FormItem detach 时释放 media breakpoint 订阅并取消验证。
- FormItem feedback 变化或禁用 feedback 时释放旧 feedback 状态 relay binding。
- 整表请求和字段请求各自管理取消令牌，在完成路径中释放。
- SubmitButton watch 模式在 logical/visual detach 时释放 Form `IsFormValid` 订阅。

AOT 边界：

- `FormToken` 通过 token generator 显式注册，生成 token kind 和资源扩展。
- API 与 Token 契约由控件文档、源码 public surface、Token 类型或生成数据维护。
- Form 验证器通过显式接口调用。`FormUrlValidator` 使用生成式正则表达式并限制匹配时间为 250 毫秒。
- AXAML 模板、DataTemplate 和 Form validator provider 是显式 XAML 入口，不依赖运行时 API 扫描。

## 9. 维护不变量

内部重构必须保持以下不变量：

- Form 继续作为 FormItem 的 owner 和配置传播者，FormItem 继续作为字段级值和验证 owner。
- FormItem 的验证逻辑保持集中在验证职责域，不能重新散落到模板、布局或事件 handler 中。
- 新验证、reset、detach 和新 submit 必须取消旧验证运行。
- 批量写入和重置只发布一次完整快照，输入控件的程序写入回报保留通知顺序。
- 当前字段校验请求负责提交 Form-owned 错误、状态和消息。
- `Warning` 和 `Error` 的聚合语义不能混淆。
- FormItem 内容替换必须释放旧内容订阅和旧 feedback。
- FormItemDecorator 接受空的 `Child`；非空子控件必须实现 `IFormItemAware`，并继续转发 feedback 和 validation status。
- 尺寸转发必须继续兼容 `ICustomizableSizeTypeAware` 和旧 `ISizeTypeAware`。
- C# relay binding 只用于运行时内容或 AXAML 无法表达的关系，新增 binding 必须有明确释放路径。
- FormToken 不承载实例数据、验证结果、表单值、loading、提交状态或具体业务字段。

## 10. 测试与验证

现有验证入口：

- 临时验收覆盖默认 `OnChanged`、feedback 转发释放、验证取消、reset 取消、并行验证、stop when first failed 和 SubmitButton watch 行为。
- 临时验收覆盖 `CustomizableSizeType` 到新旧尺寸接口的转发。
- 临时验收覆盖 descriptor 字段、模板 marker、Selector 命中、状态与布局矩阵、逐条消息项重建和动态增删项的 marker 生命周期。
- Gallery 临时验收要点：覆盖 Gallery Form 页面结构、示例 snapshot、源码片段和本地化资源。

维护 Form 时建议按风险选择验证：

| 改动类型 | 验证要求 |
| --- | --- |
| 验证逻辑 | 运行 Form behavior tests，并覆盖取消、reset、warning/error 和提交路径。 |
| 尺寸转发 | 运行 Form customizable size tests，并在 Gallery 检查输入控件高度对齐。 |
| Semantic Part | 运行 Form semantic part tests 与 Generator Semantic 测试，覆盖 marker、Selector 作用域和动态项生命周期。 |
| AXAML / Theme | 运行 Gallery Form showcase tests，并手动检查布局、feedback、required mark 和删除按钮。 |
| Token | 检查 Form Token 语义、FormItem 标签和 spacing。 |
| 文档改动 | 运行 `git diff --check`，检查相对链接存在。 |

## 自动化关系的释放

内容处于模板外部，字段通过带优先级的临时值关联 PART_Label 与消息。校验、帮助或标签变化时刷新。内容替换、模板退役或卸载时释放旧值，避免旧字段继续引用表单。
