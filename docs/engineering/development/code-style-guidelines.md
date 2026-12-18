# AtomUI 代码风格规范

本文定义 AtomUI 仓库中跨模块通用的代码风格约束。命名规则仍以仓库根目录的
[`.editorconfig`](../../../.editorconfig) 为机器可执行事实来源；本文补充必须由开发者和 AI agent 在编写、
修改与审查代码时主动遵守的结构性规则。

源码注释的覆盖范围、内容和排版见 [AtomUI 生态注释书写规范](code-comment-guidelines.md)。

## API 命名

**优先保证语义完整，在此基础上追求简洁，避免为了缩短名称而牺牲自解释性。**

评审时把候选名称放回实际的 C# 调用和 AXAML 声明中。结合所属类型，检查使用者能否看出作用对象、行为和必要的触发条件。
可以省略上下文已明确的词。若删去某个词会让不同操作难以区分，就保留它。例如，自动滚动到已选项的开关应让使用者看出滚动目标。

## 方法命名

本节适用于 AtomUI 生态各工程中自有 C# 方法的设计、实现和评审。**先看谁调用、谁响应、调用时发生了什么，再选动词。**
访问级别和 `virtual`、`abstract` 等修饰符只能辅助判断。一个方法可以由派生类重写，也可以承担查询或创建职责。

| 方法承担的职责 | 命名规则 | 示例 |
| --- | --- | --- |
| 基类在生命周期、状态变化或交互发生时回调派生类，或由本对象引发相应事件 | 使用 `On` 加事件或阶段名称 | `OnPickerOpening()`、`OnSelectionChanged(...)`、`OnClearButtonClicked()` |
| 一个对象主动告知另一个协作对象某件事已发生 | 使用 `Notify` 加通知内容 | `_dialog.NotifySessionOpened()`、`_owner?.NotifyProgressVisibilityChanged()` |
| 私有方法作为订阅者处理收到的事件 | 使用 `Handle` 加事件名称，需要区分来源时带上来源 | `HandlePointerPressed(...)`、`HandlePopupClosed(...)` |
| 调用方请求执行操作或创建对象 | 直接使用动作动词 | `OpenPicker()`、`ClosePicker()`、`CancelEdit()`、`CreatePickerPresenter()` |
| 查询状态、存在性或能力 | 按含义使用 `Is`、`Has`、`Can` | `IsValid(value)`、`HasValueToClear()`、`CanExecute(parameter)` |
| 根据当前输入重新计算或刷新结果 | 使用 `Update` 加结果名称 | `UpdatePopupPosition()` |
| 让两处已有状态保持一致 | 使用 `Sync`，方向不明显时写出来源或目标 | `SyncSelection()`、`SyncKeyboardFocusToActivatedPart()` |

### 区分回调、通知和事件处理

以弹层打开为例，控件通过 `OpenPicker()` 接受打开请求，在显示前调用 `OnPickerOpening()`。
若控件订阅了弹层的 `Opened` 事件，私有处理器命名为 `HandlePopupOpened(...)`。
若需要让派生类响应打开完成，再调用 `OnPickerOpened()`。若还需要告知独立的宿主对象，才调用
`host.NotifyPickerOpened()`。按实际职责选择入口，无需为同一动作补齐所有方法。

- `Opening`、`Closing` 表示过程，`Opened`、`Closed` 表示对应阶段已完成。命名须与实际调用顺序一致。
  区分编辑会话结束、弹层关闭和动画结束。前置回调是否允许取消由契约明确说明。
- 接口适配方法若把执行交给本对象的派生类，用 `On` 表达该回调。向另一个对象报告变化才用 `Notify`。
  重写框架的 `OnPointerPressed(...)` 与订阅事件的私有 `HandlePointerPressed(...)` 可以同时存在。
- 判断方法与布尔属性分别命名。即使是抽象方法也可以叫 `HasValueToClear()`。
  [控件自有布尔属性](control-development-guidelines.md#布尔属性必须以-is-开头)仍统一以 `Is` 开头。

### 评审范围

新增方法和获准重新设计的方法按本节执行。评审时同时查看声明、调用点和重写或订阅关系，核对接收对象及触发时机。
遵循框架、基类和接口已经规定的名称。对存量方法逐项判断职责，禁止按前缀批量替换。
修改既有公开或受保护契约须遵守[控件 API 变更约束](control-development-guidelines.md#api-兼容性)。

## C# 控制流块体

所有 C# 控制流语句只要语法允许使用块体，就必须显式写出 `{}`，即使主体只有一行也不得省略。

适用范围包括但不限于：

- `if`、`else if`、`else`
- `for`、`foreach`、`while`、`do`
- `using` 语句、`lock`、`fixed`
- `checked`、`unchecked`、`unsafe`

正确写法：

```csharp
if (isEnabled)
{
    UpdateState();
}
```

禁止写法：

```csharp
if (isEnabled)
    UpdateState();
```

## Agent 完成门禁

AI agent 在任何任务中新增或修改 C# 代码时，都必须满足本规范。即使本次只新增或修改一行代码，也不得省略控制流
块体的大括号。

如果 agent 触及的代码片段、相邻上下文或同一编辑区域中存在可见的省略大括号控制流语句，必须在本次改动中一并
修正。未完成修正、未说明更大范围存量问题，或在新增代码中继续省略 `{}`，均不算任务完成。

表达式主体成员、switch expression、lambda expression、`using` declaration 等语法上不是控制流语句块体的形式，不受
本条约束；不得以这些例外为理由省略普通控制流语句的大括号。


## 控件声明结构检查

控件成员必须遵守[控件成员排列规范](control-development-guidelines.md#控件成员排列建议)。新增属性时，先确认注册字段、CLR wrapper、DirectProperty backing field 的实际访问级别与所属分区，再编辑；不能只在语义相近的属性旁插入。

控件修改完成后，针对所有触及的控件文件运行结构审查，而不只查看新增行：

```bash
python3 .agents/skills/atomui-control-optimization/scripts/check-member-layout.py --path src/AtomUI.Desktop.Controls/ImagePreviewer
```

`--path` 必须替换为本次实际范围，可以重复指定。检查器使用 .NET 10 SDK 的 Roslyn，临时构建位于系统临时目录，结束后删除；不会修改源码或运行测试。具体覆盖与边界见[可执行成员布局门禁](../../../.agents/skills/atomui-control-optimization/references/api-layout-and-splitting.md#executable-member-layout-gate)。

功能测试、编译成功和视觉验收不能替代声明结构检查。完成记录必须分别给出结构检查与模块验证结果。
