# ButtonSpinner 桌面版架构设计

## 1. 控件定位

`AtomUI.Desktop.Controls.ButtonSpinner` 为任意内容提供增加和减少操作。它继承 Avalonia 的 `Spinner`。
应用监听冒泡的 `Spin` 事件并决定如何更新内容。需要数值解析、格式化和上下限时，使用
[NumericUpDown](../../data-entry/numeric-up-down/overview.md)。

## 2. 设计语言

Ant Design、PrimeNG 和 Shadcn 使用同一套步进操作、内容槽和语义部件。设计语言决定按钮尺寸、图标、背景和分隔线。
例如 PrimeNG 的分隔线是透明的，悬停和按下时用底色区分状态。换肤时保留当前内容、方向限制和应用覆盖值。

## 3. API 与契约模型

主内容通过 `Content` 和 `ContentTemplate` 提供。外框两侧使用 `LeftAddOn`、`RightAddOn`，
输入框内使用 `InnerLeftContent`、`InnerRightContent`。每个槽位都接受自己的内容模板。
四个槽位都保留原始值和绑定。显式提供且匹配的 `IDataTemplate` 优先，尺寸也由它决定。直接传入 `PathIcon` 时使用该实例，不能把一个视觉实例同时放在多个位置。可在多处复用同一个 `IIconTemplate`，每个槽位独立构建，空结果不占空间。图标的显式宽高逐轴优先，其他维度跟随宿主尺寸。

`IncreaseAutomationName` 和 `DecreaseAutomationName` 可独立绑定。null、空串或纯空白回到当前语言的默认名称。通过 `ButtonSpinnerIncreaseButtonStyle` 或 `ButtonSpinnerDecreaseButtonStyle` 设置的 `AutomationProperties.Name` 优先。

```xml
<atom:ButtonSpinner SpinnerHandleWidth="{Binding HandleWidth}"
                    IncreaseAutomationName="{Binding IncreaseName}"
                    DecreaseAutomationName="{Binding DecreaseName}">
    <atom:ButtonSpinner.InnerLeftContent>
        <atom:IconTemplate><icons:UserOutlined /></atom:IconTemplate>
    </atom:ButtonSpinner.InnerLeftContent>
    <TextBlock Text="{Binding Count}" />
</atom:ButtonSpinner>
```

`ButtonSpinnerLocation` 默认是 `Right`，位置由互斥的 `:left` 和 `:right` 表示。
`IsButtonSpinnerVisible` 默认开启，`IsButtonSpinnerFloatable` 默认关闭。
应用通过 `IsSpinEnabled` 控制全部步进入口，通过 `ValidSpinDirection` 分别允许增加和减少。默认允许双向步进。

## 4. 行为与状态模型

| 操作或状态 | 可观察结果 |
| --- | --- |
| 点击上方或下方按钮 | 对应方向可用时，发出一次增加或减少事件。内容中的其他按钮保持各自行为。 |
| 方向键 | 焦点在控件或内容内时，上下键请求对应方向。按钮不加入 Tab 顺序。 |
| 滚轮 | 焦点在内部且垂直方向可用时步进，`UsingMouseWheel` 为真。其余情况允许外层接收滚轮。 |
| 关闭按钮显示 | 手柄不占内容空间，也不拦截指针。方向键和滚轮仍遵守步进开关。 |
| 允许浮动 | 指针进入时显示手柄，主内容和内侧附件共同让位。指针离开时移回。 |
| 整体禁用 | 已开启显示的手柄保持可见并显示禁用色。单独关闭步进仍允许使用其他内容。 |

## 5. 视觉与主题模型

默认尺寸 `Middle`、外观 `Outlined`、状态 `Default`。另有 `Filled`、`Borderless` 和 `Underlined`。
外框管理焦点、禁用、警告和错误反馈。原生校验错误优先于手动状态。`IsMotionEnabled` 控制外框、按钮及浮动位移的过渡。

## 6. 控件家族或集成关系

`NumericUpDown` 使用同一套步进判定。Input 模式使用浮动手柄，Spinner 模式开启按钮后改用左右减加按钮。
编辑器、选区、清除和数值提交由数值输入框负责。紧凑排列通过 `ICompactSpaceAware` 协调相邻边框。

## 7. 兼容性不变量

公开的样式入口是根控件和[六个语义部件](semantic-part.md)。显隐切换保持各部件实例。
应用自定义模板可以提供 `PART_IncreaseButton`、`PART_DecreaseButton` 两个 `IconButton`。
缺少任一按钮时，另一按钮与键盘、滚轮仍独立工作。

## 8. 专项模型

`SpinnerHandleWidth` 为 `double?`，接受有限的非负 DIP 值。默认 null 按按钮内容和当前宿主的 `HandleWidth` 取较大值。显式 null 也请求自动测量。`ClearValue` 恢复样式值。
固定手柄在对应侧的 `Padding` 上追加应用样式约束后的实际宽度。浮动手柄保留自然宽度。
`SizeType="Custom"` 时可以设置 `Height`、`Padding` 和手柄宽度，清除显式值后恢复主题基线。

## 9. 文档导航与验证策略

[实现路径](implementation.md) · [Token 映射](token.md) · [语义部件](semantic-part.md) · [变更记录](changelog.md)

[Gallery 示例](../../../../../controlgallery/AtomUIGallery/ShowCases/Navigation/ButtonSpinner/Views/ButtonSpinnerShowCase.axaml)
可切换手柄显示、浮动与步进。验收时同时检查初次套模板、动态切换、方向边界、滚动传递和派生模板。
