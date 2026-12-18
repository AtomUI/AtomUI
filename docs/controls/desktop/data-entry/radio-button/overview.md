# RadioButton 桌面版架构设计

本文档定义 `RadioButton`、`RadioButtonGroup`、`OptionButton` 和 `OptionButtonGroup` 桌面控件家族的最新设计定位、公共契约、状态模型、视觉主题关系和兼容边界。通用控件研发约束见 [控件研发标准](../../../../engineering/development/control-development-guidelines.md)，内部实现原理见 [RadioButton 桌面版实现原理](implementation.md)，OptionButtonGroup 的方向布局见 [OptionButtonGroup 方向布局设计](option-button-group-orientation-design.md)，相关 Token 见 [RadioButton Token 设计](token.md)，设计和契约变化记录见 [RadioButton Changelog](changelog.md)。

## 1. 控件定位

| 项 | 值 |
| --- | --- |
| NuGet 包 | `AtomUI.Desktop.Controls` |
| .NET 命名空间 | `AtomUI.Desktop.Controls` |
| AXAML 命名空间 | `https://atomui.net` |
| Gallery 页面 | `controlgallery/AtomUIGallery/ShowCases/DataEntry/RadioButton` |
| 控件状态 | Stable |

RadioButton 控件家族用于在互斥选项集合中选择一个值。`RadioButton` 提供标准单选指示器，`RadioButtonGroup` 管理普通选项组，`OptionButton` 将选项呈现为按钮，`OptionButtonGroup` 管理共享边框的按钮组选项。

RadioButton 不负责多选集合、开关语义或复杂导航菜单。这些职责应由业务层、组合控件或更专用的 AtomUI 控件承担。

主要源码入口：

- `src/AtomUI.Desktop.Controls/RadioButton`
- `src/AtomUI.Controls/RadioButton`
- `src/AtomUI.Desktop.Controls/OptionButtonGroup`
- `src/AtomUI.Controls/OptionButtonGroup`

## 2. 设计语言

RadioButton 的设计语言围绕控件职责、可观察状态和主题契约组织，而不是围绕模板节点组织。

| 维度 | 含义 | RadioButton 中的表达 |
| --- | --- | --- |
| 产品语义 | 控件在界面中承担的稳定职责。 | 普通单选指示器与按钮式单选组共享互斥选择语义。 |
| 内容承载 | 用户数据、展示内容、集合项或操作入口如何进入控件。 | `CheckedItem`、`SelectedItem`、`Items`、`ItemsSource`、`ItemTemplate`。 |
| 状态反馈 | public API、内部状态和伪类如何形成用户可感知反馈。 | checked/selected、disabled、pointer、motion、ButtonStyle 和方向组合状态。 |
| 主题语义 | ControlTheme、SharedToken、控件 Token 和模板绑定如何表达视觉。 | RadioButtonToken、OptionButtonToken 与对应 ControlTheme。 |

## 3. API 与契约模型

RadioButton 的公共契约由 public/protected 类型成员、Avalonia 属性、事件、命令、template part、伪类、ControlTheme key 和资源 key 共同组成。维护时应先确认这些契约是否已经被源码、Gallery 示例或文档暴露。

核心 public surface 按语义分组维护：

| 契约组 | 代表成员 | 维护含义 |
| --- | --- | --- |
| 内容与数据 | `Content`、`Icon`、`Items`、`ItemsSource`、`ItemTemplate` | 定义选项内容、图标、数据和模板入口。 |
| 选择与集合 | `IsChecked`、`CheckedItem`、`SelectedIndex`、`SelectedItem` | 维护普通单选组和按钮式单选组的当前值。 |
| 交互与状态 | `IsEnabled`、`IsMotionEnabled`、`IsVisualFeedbackEnabled`、`ButtonStyle` | 表达可用性、动效和 Outline/Solid 状态视觉。 |
| 视觉与布局 | `Orientation`、`ItemSpacing`、`LineSpacing`、`SizeType`、`CornerRadius`、`BorderThickness` | 控制普通组排列、按钮组方向、尺寸和组合几何。 |

`RadioButtonGroup.CheckedChanged` 通知普通组当前项变化；`OptionButtonGroup.OptionChecked` 通知按钮组选项进入 checked 状态。两者不互相代理，继承的选择和输入事件继续遵循 Avalonia 事件语义。

主要公开类型与枚举：

- 类型：`AbstractRadioButton`、`AbstractRadioButtonGroup`、`RadioButton`、`RadioButtonGroup`、`RadioButtonGroupCheckedChangedEventArgs`、`IRadioButtonOption`、`RadioButtonOption`、`AbstractOptionButton`、`AbstractOptionButtonGroup`、`OptionButton`、`OptionButtonGroup`、`OptionButtonData`、`OptionCheckedEventArgs`。
- 按钮样式使用 `OptionButtonStyle`，可选 `Outline` 和 `Solid`。

稳定 template part：

| Template Part | 类型 | 职责 |
| --- | --- | --- |
| `PART_ItemsPresenter` | `ItemsPresenter` | 承载 RadioButtonGroup 或 OptionButtonGroup 的集合容器。 |
| `PART_GroupChrome` | `OptionButtonGroupChrome` | 绘制按钮组外框、分隔线和选中描边。自绘主题可省略。 |
| `PART_Frame` | `Control` | 可选。自定义按钮模板提供它时，由模板绘制单项背景和边框。 |

直接属于 `RadioButtonGroup` 的单选按钮带有 `:grouped` 伪类。默认主题据此读取组的动效设置。
键盘焦点和点击反馈以指示器为目标。应用可以通过 [Semantic Part](semantic-part.md) 定制指示器和标签。

## 4. 行为与状态模型

RadioButton 的状态流按以下路径收敛：

```text
Public API / inherited command / item source / user input
  -> 控件实例状态
  -> effective state / pseudo-class / template property
  -> ControlTheme selector / presenter / renderer
  -> Gallery 可观察行为
```

状态维护规则：

- Disabled 或不可交互状态优先屏蔽 pointer、keyboard、motion 和提交类反馈。
- selection/checked/active、input/value、motion、visual option 状态由控件实例或明确的数据 owner 推导，不能在 template part 之间双向竞争。
- `RadioButtonGroup.CheckedItem` 是单选组的外部值 owner，默认 `BindingMode.TwoWay` 并启用 Avalonia data validation；用户选择和 ViewModel 更新必须收敛到同一份当前项状态。
- `OptionButtonGroup` 以 SelectingItemsControl 的选择状态作为按钮组选中 source of truth，用户 checked、键盘导航和外部 `SelectedIndex` / `SelectedItem` 必须收敛到同一选择。
- `OptionButtonGroup.Orientation` 是排列方向、组合圆角、分隔线方向和方向键导航的唯一 owner，默认值为 `Horizontal`。
- 模板重套用时必须把 public API 对应状态回放到新的 part、伪类和主题变量。
- 集合、弹层、异步、动效或窗口相关状态必须能处理 reset、close、cancel、detach 和 owner 释放。

## 5. 视觉与主题模型

RadioButton 的视觉模型由控件模板、ControlTheme、SharedToken 和必要的控件 Token 共同构成。

| 主题文件 | 职责 |
| --- | --- |
| `RadioButtonGroupTheme.axaml` | 通过 `WrapPanel` 设置方向、项间距和行间距。 |
| `RadioButtonTheme.axaml` | 排列指示器与标签，按选中、悬停和禁用状态应用颜色。 |
| `RadioIndicatorTheme.axaml` | 设置边框厚度以及边框、背景与圆点直径的过渡。 |
| `OptionButtonGroupTheme.axaml` | 定义按钮组 ItemsPresenter、方向布局入口、尺寸和组级边框资源。 |
| `OptionButtonTheme.axaml` | 定义按钮内容、Outline/Solid、checked/disabled、方向对齐和 Wave 视觉。 |

普通单选控件使用 `RadioButtonToken`，按钮式选项使用 `OptionButtonToken`。Token 只表达组件视觉语义，不承载 checked/selected、Orientation、GroupPosition 或 EffectiveCornerRadius 运行时状态。

主题维护规则：

- 不删除或重命名已经稳定的 ControlTheme key、template part、伪类和资源 key。
- 不把可由 AXAML 表达的模板状态迁移为 C# 动态创建视觉。
- 不把 hover、pressed、selected、expanded、loading、filter、popup open 等运行时状态写入 Token。
- Browser 或平台特化主题必须保持同一 API 的语义一致。

## 6. 控件家族或集成关系

`RadioButton` 继承 Avalonia 的单选行为。独立按钮使用 `GroupName` 或同一逻辑父级实现互斥。
`RadioButtonGroup` 向表单提供选中的数据项或按钮。单独作为表单字段的 `RadioButton` 提供可空布尔值。
菜单、树节点、穿梭框树节点和 DataGrid 单选列也使用单选按钮，它们的选中值由各自的宿主管理。

`OptionButtonGroup` 通过 `SelectedIndex` 和 `SelectedItem` 管理按钮式选项。它与普通单选组分别处理选择通知和排列。

## 7. 兼容性不变量

维护 RadioButton 时必须保持以下不变量：

- 不擅自新增、删除、重命名或改变 public/protected API、Avalonia 属性、事件和默认值。
- 不破坏 template part、伪类、ControlTheme key、Token 名称和资源 key。
- 不改变 Gallery 已展示的 XAML 用法、默认外观、交互顺序和状态优先级。
- `OptionButtonGroup.Orientation` 默认保持 `Horizontal`；纵向能力不得改变横向尺寸、圆角、边框和选择语义。
- Template part 重新应用、集合替换、弹层关闭、窗口失活和控件 detach 时必须释放旧订阅和资源宿主。
- 不通过隐藏延迟、强制刷新或吞异常掩盖状态同步问题。
- 不引入运行时反射扫描作为 API、Token 或数据路径发现机制。
- 文档只描述当前稳定设计；历史变化记录在 `changelog.md`。

## 8. 专项模型

### 8.1 选择与当前项模型

`CheckedItem` 默认双向绑定，也是 Form 读写的值。使用 `null` 清空选择，空数据项不能被选中。
只读属性 `EffectiveCheckedItem` 返回当前集合中实际选中的对象，直接声明按钮时返回按钮本身。
请求的城市尚未加载时，`CheckedItem` 保留请求，`EffectiveCheckedItem` 为空。数据到达后，按钮即可启用。

```xml
<StackPanel>
    <atom:RadioButtonGroup x:Name="Cities" ItemsSource="{Binding Cities}" CheckedItem="{Binding RequestedCity}" />
    <Button Content="确认"
            IsEnabled="{Binding #Cities.EffectiveCheckedItem, Converter={x:Static ObjectConverters.IsNotNull}}" />
</StackPanel>
```

| 操作 | 结果 |
| --- | --- |
| 未设置 `CheckedItem` | 首个准备完成且声明 `IsChecked="True"` 的选项或按钮提供初始选择。 |
| 显式设置或绑定 `CheckedItem` | 组值优先，包括显式的 `null`。可以在数据到达前设置选中值。 |
| 点击或按空格选中 | 选中实际操作的按钮。重复点击已选项不会再次触发 `CheckedChanged`。 |
| 取消当前项、移除当前项或替换为不同的值 | 清空选择并回写绑定。 |
| 插入、移动或删除其他项 | 选择跟随原项。多个相等值可按点击位置区分。 |
| 替换数据源或重置集合 | 按集合的相等规则重新查找原值。原项已存在但新集合中没有匹配项时清空选择。 |
| 重套模板或重新生成容器 | 按当前组值恢复状态。已清空的选择不会被预选标记重新选中。 |

`CheckedChanged` 跟踪 `EffectiveCheckedItem`。从杭州请求尚未加载的成都时，先收到杭州到空的通知。
成都到达后，再收到空到成都的通知。等待时只更换请求不会额外通知。等值的新对象替换旧对象时，事件提供二者的实际引用。
容器勾选、单选互斥和默认双向源先完成同步。若第一个处理器立即改选，其他处理器仍先收到原事件，再收到新的事件。
读取某次事件的前后值请用 `OldCheckedItem`、`NewCheckedItem`，实时属性可能已更新。
需要从外部改变当前选择时，请更新 `CheckedItem`。`RadioButtonOption.IsChecked` 仅用于初始化。

### 8.2 动效模型

组的 `IsMotionEnabled` 为子项提供默认值，子项本地值优先。初始选中或程序设置选择不会触发点击反馈。
按钮脱离原组后停止跟随该组的动效开关。

### 8.3 视觉选项模型

RadioButton 的视觉选项通过 public API 归一为 theme variables、伪类或模板绑定。Token 保存组件语义值，不能保存实例运行时状态或业务色值。

### 8.4 OptionButtonGroup 选择与内容

一个 `OptionButtonGroup` 管理一组互斥按钮。`SelectedItem` 也是表单值。直接声明按钮时它返回按钮，
使用 `ItemsSource` 时返回数据项。只需要选中位置时使用 `SelectedIndex`，同值选项也能按位置区分。

| 操作 | 结果 |
| --- | --- |
| 首次显示或空组收到首批选项 | 组的选择值或绑定优先，显式 `-1` 和 `null` 表示空选。没有输入时，采用首个声明 `IsChecked="True"` 的按钮，再回退到首个可见且启用的选项。 |
| 切换选项 | 选中容器就绪后触发 `OptionChecked`，从 `Option` 和 `Index` 读取按钮及位置。再次点击同一项或重套模板不重复触发。 |
| 清空 | 将 `SelectedIndex` 设为 `-1` 或将 `SelectedItem` 设为 `null`。表单无初始值时重置也会清空。需要观察清空时使用 `SelectionChanged`。 |
| 移动、删除或替换 | 选择跟随移动的项。移除或替换当前项后清空。 |
| 键盘 | 横排按左右键、竖排按上下键，跳过不可选项并在端点循环。横排方向遵循实际显示顺序。空格和回车激活焦点项。 |

`OptionButtonData` 提供 `Header`、`Icon` 和 `IsEnabled`。默认内容取自 `Header`，
`ItemTemplate` 或 `DisplayMemberBinding` 的输入是完整数据项。直接声明的按钮可设置自己的内容、模板和图标。
单项可覆盖组的 `SizeType` 和 `ButtonStyle`，清除覆盖后重新跟随组。

### 8.5 OptionButtonGroup 方向模型

只读的 `OptionButton.GroupPosition` 按集合顺序返回 `OptionButtonPosition.Single`、`First`、`Middle` 或 `Last`。按钮离组后恢复为 `Single`。
位置和 `GroupOrientation` 共同决定 `EffectiveCornerRadius`，原始的 `CornerRadius` 保持不变。

```xml
<Style Selector="atom|OptionButton[GroupPosition=First]">
    <Setter Property="FontWeight" Value="Bold" />
</Style>
```

`OptionButtonGroup` 使用同一个选择和容器模型支持 Horizontal 与 Vertical。Group 将 Orientation 和 First/Middle/Last/Single 位置投影给 Item，标准 StackPanel 负责测量排列，Group renderer 负责外边框、共享分隔线和选中边框，Item 根据方向和位置计算 `EffectiveCornerRadius`。

纵向模式默认铺满可用宽度；非 Stretch Alignment 使用最宽 Item 的自然宽度；显式 Width 由调用方接管。完整尺寸矩阵、圆角映射、Custom 边界和验证要求见 [OptionButtonGroup 方向布局设计](option-button-group-orientation-design.md)。

## 9. 文档导航与验证策略

关联文档：

- [RadioButton 桌面版实现原理](implementation.md)
- [RadioButton Semantic Part 契约](semantic-part.md)
- [OptionButtonGroup 方向布局设计](option-button-group-orientation-design.md)
- [RadioButton Token 设计](token.md)
- [RadioButton Changelog](changelog.md)

`icon` 指示圆环语义与上游 Radio `icon` 语义对齐，由模板中的 `RadioIndicator` 节点承载并以 `Single` 基数公开；
`label` 对应上游 `label` 语义，由 `ContentPresenter` 节点承载。`RadioButtonGroup`、`RadioIndicator`、
`OptionButton` 与 `OptionButtonGroup` 不持有独立 Semantic descriptor。完整契约见
[RadioButton Semantic Part 契约](semantic-part.md)。

验证策略：

| 改动类型 | 验证要求 |
| --- | --- |
| 文档改动 | 运行 `git diff --check`，检查相对链接存在。 |
| Public API | 覆盖属性默认值、事件触发、命令和继承语义。 |
| 状态模型 | 覆盖 checked/selected、Orientation、ButtonStyle、SizeType、disabled、hover、pressed、focus 和 motion。 |
| AXAML/Theme | 检查 template part、伪类、资源 key、Light/Dark 主题和 Browser 主题。 |
| Token | 检查 TokenKey、AXAML token resource、Token 类型、生成数据和 token.md和文档同步。 |
| Gallery | 走查对应 ShowCase 示例和源码片段入口。 |
