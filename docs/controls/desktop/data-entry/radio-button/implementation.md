# RadioButton 桌面版实现原理

本文档描述 RadioButton、RadioButtonGroup、OptionButton 和 OptionButtonGroup 桌面控件家族的内部实现范围、源码职责、状态流、生命周期、资源边界和维护规则。公共设计与 API 契约见 [RadioButton 桌面版架构设计](overview.md)，OptionButtonGroup 的方向与组合几何见 [OptionButtonGroup 方向布局设计](option-button-group-orientation-design.md)，变化记录见 [RadioButton Changelog](changelog.md)。涉及控件 Token 的实现应同时阅读 [RadioButton Token 设计](token.md)，Semantic Part 契约见 [RadioButton Semantic Part 契约](semantic-part.md)。

## 1. 实现定位

本文档覆盖 RadioButton 的控件实现、主题接入、状态同步和 Gallery 可见维护边界。具体属性注册、默认值、绘制细节和 AXAML selector 仍应直接阅读源码；本文只记录维护者必须理解的稳定结构和不变量。

## 2. 源码文件结构

主要源码文件：

- `src/AtomUI.Desktop.Controls/RadioButton/RadioButton.cs`
- `src/AtomUI.Desktop.Controls/RadioButton/RadioButtonGroup.cs`
- `src/AtomUI.Desktop.Controls/RadioButton/RadioButtonToken.cs`
- `src/AtomUI.Desktop.Controls/RadioButton/Themes/RadioButtonGroupTheme.axaml`
- `src/AtomUI.Desktop.Controls/RadioButton/Themes/RadioButtonTheme.axaml`
- `src/AtomUI.Desktop.Controls/RadioButton/Themes/RadioIndicatorTheme.axaml`
- `src/AtomUI.Controls/RadioButton/AbstractRadioButton.cs`
- `src/AtomUI.Controls/RadioButton/AbstractRadioButtonGroup.cs`
- `src/AtomUI.Controls/RadioButton/RadioButtonGroupCheckedChangedEventArgs.cs`
- `src/AtomUI.Controls/RadioButton/RadioButtonGroupManager.cs`
- `src/AtomUI.Controls/RadioButton/RadioButtonOption.cs`
- `src/AtomUI.Controls/RadioButton/RadioIndicator.cs`
- `src/AtomUI.Desktop.Controls/OptionButtonGroup/OptionButton.cs`
- `src/AtomUI.Desktop.Controls/OptionButtonGroup/OptionButtonGroup.cs`
- `src/AtomUI.Desktop.Controls/OptionButtonGroup/OptionButtonToken.cs`
- `src/AtomUI.Desktop.Controls/OptionButtonGroup/Themes/OptionButtonGroupTheme.axaml`
- `src/AtomUI.Desktop.Controls/OptionButtonGroup/Themes/OptionButtonTheme.axaml`
- `src/AtomUI.Controls/OptionButtonGroup/AbstractOptionButton.cs`
- `src/AtomUI.Controls/OptionButtonGroup/AbstractOptionButtonGroup.cs`
- `src/AtomUI.Controls/OptionButtonGroup/OptionButtonData.cs`
- `src/AtomUI.Controls/OptionButtonGroup/OptionButtonGroupChrome.cs`
- `src/AtomUI.Desktop.Controls/OptionButtonGroup/Themes/OptionButtonThemeBindings.cs`
- `src/AtomUI.Controls/OptionButtonGroup/OptionButtonGroupEnums.cs`
- `src/AtomUI.Controls/OptionButtonGroup/OptionCheckedEventArgs.cs`

职责边界：

- 控件主文件保留 public/protected API、Avalonia 属性注册、事件和主要生命周期入口。
- Theme 文件负责静态视觉结构、template part、selector 和资源绑定。
- Token 文件只提供组件视觉变量，不保存实例状态。
- Gallery 文件只展示用法和示例，不作为运行时逻辑 owner。

## 3. 核心类职责

- `AbstractRadioButton` 处理表单值通知、组内动效状态和反馈目标。桌面 `RadioButton` 提供主题与语义部件入口。
- `AbstractRadioButtonGroup` 在数据项与按钮之间同步选择。桌面 `RadioButtonGroup` 为普通数据创建 `RadioButton`。
- `IRadioButtonOption` 提供内容、启用状态和初选意图。`RadioButtonOption` 是默认实现。
- `RadioIndicator` 绘制边框、填充与圆点，并向焦点轮廓提供实际圆角。
- 同目录的 `RadioButtonGroupManager` 负责树节点的互斥，普通单选组直接管理自己的容器。
- `AbstractOptionButtonGroup`：持有按钮组选择、Orientation 和容器组合位置，绘制外边框、共享分隔线和选中边框。
- `OptionButtonGroup`：创建桌面 `OptionButton` 容器并接入桌面 ControlTheme。
- `AbstractOptionButton`：持有单项内容、图标、checked 状态、GroupOrientation、GroupPosition 和 EffectiveCornerRadius。
- `OptionButton`：桌面 public 按钮式选项容器。
- `OptionButtonToken`：为按钮式选项提供字体、Padding、前景、背景和 checked/disabled 状态颜色。

核心协作规则：

- 控件实例是 public API 和运行时状态 owner。
- Template part 是视觉协作对象，生命周期必须受 `OnApplyTemplate` 或模板加载流程管理。
- 数据对象、选项对象、任务对象或节点对象只保存业务数据，不应反向持有不可释放的视觉对象。
- 弹层、窗口、计时器、异步 loader 和全局管理器必须有明确关闭、解绑或释放路径。
- OptionButtonGroup 是组合方向和位置的 owner；ItemsPanel 和 Item 只消费投影状态，不能反向修改 Group Orientation。

## 4. 状态与数据流

`CheckedItem` 是组的双向绑定值和表单值。组跟踪当前选中位置及实际对象，按位置解析只读的 `EffectiveCheckedItem`，无需等待容器生成。
位置为 `-1` 时可能没有选择，也可能是绑定值已提供而数据尚未到达。

- 用户操作只接受逻辑父级为本组、且能在当前面板定位的按钮。通过容器索引读取 `ItemsView`，允许项模板和应用独立设置 `DataContext`。
- 外部赋值先检查当前位置，再通过集合查找匹配项。组只更新旧、新两个位置的已生成容器，未生成的容器在准备完成时读取当前索引。
- `IsCheckedChanged` 在 Avalonia 完成互斥之前冒泡。组先记录位置并同步现有按钮，等触发按钮的属性变更通知再提交组值。组值通过 `INotifyPropertyChanged` 在默认双向回写后发布选择变化。延迟和显式绑定保留各自策略。
- 实际选择按引用变化通知，值类型按值比较。重入时实时属性立即更新，通知按提交顺序排队。每次实际选择通知后，仅当组值变化时才触发 Form 通知。
- 首次准备容器时尊重显式空值、绑定及样式优先级，记录初始化已经完成。清空、换模板和重挂不会重新采用选项预选标记。
- 组监听自身 `ItemsView` 的集合变化。面板更新前，按增删或移动区间换算位置。移除当前项时，即使还有相等值也应清空。换源和重置按值重新匹配。
- 默认主题允许 `ItemsControl` 管理内容模板。没有 `ItemTemplate` 和 `DisplayMemberBinding` 时，选项使用 `Content`。自定义模板接收完整数据项。

`AbstractOptionButtonGroup` 通过 `SelectingItemsControl` 管理单选。选择模型区分未提供初值和显式空选，
按移动前的位置保留同值数据中的选中项。组接收直属按钮的勾选变化，按容器索引提交选择。
容器把框架的 `IsSelected` 投影到 `IsChecked`。两个状态一致时无需向组写回。
`AbstractOptionButton` 继承 `ToggleButton`，再次激活保持选中，互斥只由组管理。
自动化接口将组公开为单选容器，将按钮公开为单选项。

在选中容器生成之前提交的选择，等对应容器准备好再发出 `OptionChecked`。
表单值通知来自 `SelectedItem`，清空使用空索引，布尔值 `false` 可作为正常数据。
默认内容由 `ContentPresenter` 呈现。组只在没有模板和显示绑定时把 `OptionButtonData.Header` 用作内容。

方向状态按以下路径单向流动：

```text
OptionButtonGroup.Orientation
  -> default StackPanel.Orientation
  -> realized OptionButton.GroupOrientation
  -> measure / arrange
  -> EffectiveCornerRadius
  -> separator / selected outline / Wave
```

## 5. 生命周期与模板接入

生命周期规则：

- 构造阶段只注册必要状态，不依赖 template part。
- 模板应用时获取 part、建立事件订阅和绑定，并先释放旧 part 订阅。
- 控件卸载、弹层关闭、窗口关闭、集合替换或 container recycle 时释放事件订阅和资源宿主。
- DynamicResource、TokenResourceBinder 或 C# binding 必须有明确 owner 和释放点。
- Browser 和 Desktop 宿主下的主题加载顺序不得影响 public API 语义。
- `ButtonStyle` 在组和按钮之间继承。默认主题通过编译绑定读取组的尺寸、动效和交互反馈开关。
- 生成容器清理时由基类释放内容和模板，组清除勾选、图标、启用状态和数据上下文。
- 两种容器离开逻辑父级时都重置方向、位置和容器选择标记。直接声明的按钮保留自身内容和绑定。
- 组更换模板时放开旧绘制部件。旧模板卸载后断开呈现器与原面板的连接，普通卸载保留可重挂的模板。

普通组和按钮组均通过 `PART_ItemsPresenter` 展示选项。普通组使用 `WrapPanel`，按钮组使用绑定方向的
`StackPanel`。生成的普通组容器由基类清理内容和模板，组清除选中状态、启用状态和数据上下文。
调用方提供的按钮保留自己的内容和绑定。`:grouped` 跟随逻辑父级，默认主题的编译绑定随该状态建立和撤销。

单选按钮重套模板时取消旧目标上的交互反馈，通过名称查找新的 `Indicator`。缺少该部件时以按钮自身为目标。
`OptionButton` 的反馈目标为按钮自身。

`RadioButtonTheme` 的模板根节点是一个 `PixelAlignedBorder#Frame`，内含一个 `DockPanel`，左停靠
`RadioIndicator#Indicator`、剩余为 `ContentPresenter#ContentPresenter`。Semantic Part 节点映射如下：
`RadioIndicator#Indicator` 对应 `icon`（`.semantic-icon`），`ContentPresenter#ContentPresenter` 对应
`label`（`.semantic-label`），`root` 是 RadioButton owner 本身。两个 marker 使用静态
`Classes.semantic-*="True"` 标记，不使用 Binding 或运行时赋值。

`RadioIndicator` 的同一绘制节点承载选中和未选中状态，`icon` 基数恒为 `Single`。
`ContentPresenter` 的 `IsVisible`
绑定到 `Content` 非空，`Content` 为空时节点隐藏但仍存在，因此 `label` 基数也恒为 `Single`。`RadioButtonGroup`
创建/回收的每个 `RadioButton` 容器都套用同一 `RadioButtonTheme`，各自公开同一 `icon` / `label` marker 契约。

`RadioButtonGroup`、`RadioIndicator`、`OptionButton` 与 `OptionButtonGroup` 不持有 Semantic descriptor：上游
Radio.Group 不提供 Semantic API，`RadioIndicator` 是 internal 类型，上游 Radio.Button 也不公开自身
`classNames` / `styles`，因此集合布局、items presenter 与按钮式选项内容不属于 RadioButton 的 Semantic Part 契约。
模板重套用后由新模板重新提供同一 `icon` / `label` marker 契约；选中状态或 `Content` 变化不增删 marker。完整契约见
[RadioButton Semantic Part 契约](semantic-part.md)。

## 6. 交互与事件处理

普通单选按钮保留 Avalonia 的点击、键盘和分组逻辑。按下事件可继续冒泡给行选择等父级交互。单项表单通知来自按钮自身
`IsChecked` 的有效变化。组收到直属容器的选中事件后维护 `CheckedItem`，已处理的事件也能同步，内容中的嵌套按钮不会改写外组。
容器状态同步后，组依次发出 `CheckedChanged` 和表单值变化通知。表单写值和清空使用 `SetCurrentValue` 保留绑定。

`RadioButtonGroup.CheckedChanged` 和 `OptionButtonGroup.OptionChecked` 是两条独立的控件级通知路径。OptionButtonGroup 的方向切换不改变事件时序、SelectionMode 或当前选择；横向使用 Left/Right 导航，纵向使用 Up/Down 导航。

## 7. 内部算法与关键流程

维护者需要重点关注以下流程：

- API 默认值到 effective state 的归一。
- Template part 重新应用时的状态回放。
- 主题资源、Token 和 SharedToken 计算后的视觉更新。
- 内容、命令和视觉状态在模板节点之间的同步。
- `CheckedItem` 的 ViewModel 更新、用户选择、Form set/get/clear 和 `CheckedChanged` 事件通知。
- 动效启停、初始加载阶段 transition 抑制和卸载取消。
- OptionButtonGroup 在容器准备和索引改变时计算当前项的位置。集合长度变化时还要更新索引未变的尾项。
- OptionButton 根据 Orientation、位置和 nominal CornerRadius 计算 EffectiveCornerRadius，不修改 public CornerRadius 保存派生值。
- OptionButtonGroup renderer 使用 Group 本地容器矩形；Horizontal 使用 `DesiredSize` 保留既有自然内容外边框，Vertical 使用 `Bounds.Size` 覆盖 Stretch 或显式宽度；Horizontal 绘制纵向分隔线，Vertical 绘制横向分隔线。
- Solid 模式隐藏与选中项相邻的分隔线；Outline 模式沿主轴起始侧覆盖前一条共享边界。

方向、尺寸、位置、圆角和渲染的完整矩阵见 [OptionButtonGroup 方向布局设计](option-button-group-orientation-design.md)。

实现文档不逐行解释私有方法。若某个私有算法成为稳定维护入口，应在本节补充算法不变量，而不是把代码复述为说明书。

## 8. 资源、性能与 AOT 边界

资源和 AOT 约束：

- 不通过运行时反射扫描 public API、Token 或 Gallery 示例数据。
- 不把可静态声明的模板结构迁移到 C# 动态创建。
- 异步加载、上传、弹层和窗口生命周期必须能取消或释放。
- 缓存对象必须与控件、窗口、弹层或数据 owner 生命周期一致。
- Source generator 生成文件不手工编辑；需要修改时改输入源或 generator。

性能边界：

- 控件应优先复用 Avalonia 原生虚拟化、模板绑定和资源系统。
- 避免为每次状态变化创建不必要的视觉对象、订阅或动画对象。
- 大集合控件必须保证 container recycle 后不会泄漏旧 item 状态。
- OptionButtonGroup 切换方向时遍历已实现容器。单项准备时只计算该项的位置，避免逐项重复扫描全组。
- Group renderer 保持 O(item count)，不得在 Render 热路径创建容器列表、事件订阅或方向策略对象。
- 标准 StackPanel 负责横向自然宽度与纵向等宽排列，不为方向能力新增 VisualTree 层级。

## 9. 维护不变量

维护 RadioButton 时不得破坏：

- Public API、默认值、事件顺序和 Gallery 可观察行为。
- Template part 名称、ControlTheme key、伪类和资源 key。
- 旧 template part、事件订阅、Popup/Flyout/Window host 和 collection view 的释放路径。
- Light/Dark、Browser/Desktop 和不同 SizeType 下的主题一致性。
- 控件文档、源码 public surface、Token 类型或生成数据与源码契约的一致性。
- OptionButtonGroup Orientation 默认 Horizontal，横向可观察行为保持；纵向宽度遵循 Avalonia Alignment 和 Width。
- Custom 尺寸不使用专属 selector，实例值和 owner-scoped Style 可以接管对应尺寸维度。

## OptionButton 的配色与对比度

OptionButton 各样式各状态的底色与文字由主题发布在 `ThemeBackground`、`ThemeLabel`，底色投射到 `Background`；Outline 样式的选中底色另发布在 `ThemeOutlineCheckedFill` 并投射到 `OutlineCheckedFill`。文字经 `OptionButtonThemeBindings` 绑定：底色是主题画刷时原样使用主题文字；应用设置 `Background`（`SolidLabel`）或 `OutlineCheckedFill`（`LabelOnFill`）时求值，当前状态的文字 Token 显式设置时保留。禁用态的配色由主题直接给出。各语言的取值规则以 `SolidLabelStates` 配对 Solid 选中三态，以 `LabelOnFill` 配对 Outline 选中文字。[实例配色与对比度](../../../../architecture/systems/theming/instance-surface-contrast.md)

## 10. 测试与验证

推荐验证：

- 纯文档改动运行 `git diff --check` 并检查相对链接。
- 控件 API 或行为变更按[单元测试与验收规范](../../../../engineering/development/test-value-and-lifecycle.md)完成临时验收。
- DataGrid 数据内核变更运行 `tests/AtomUI.Desktop.Controls.DataGrid.Tests`。受影响的 DataGrid 控件行为按场景临时验收。
- Gallery 示例或源码片段变更临时验收对应页面。
- AOT、生成器或动态数据路径变更按 Gallery NativeAOT 发布流程验证。
- OptionButtonGroup 覆盖 Orientation x ButtonStyle x SizeType、Stretch/自然/显式宽度、集合变更、非对称圆角、SelectedIndex 数据项模式和多种 render scaling。

## 状态动效初始化

`RadioIndicator` 挂入视觉树后成组读取三个几何 Token，更换资源键或脱离视觉树时释放原订阅。初始尺寸计算完成且加载后，初始化会话才恢复过渡。
选中状态、有效启用状态和几何 Token 改变时更新直径。悬停由主题切换边框颜色，圆点大小不变。
初始选中不创建波纹任务，分离或重套模板时取消正在播放的反馈。
共享目标与生命周期契约见 [状态动效初始化架构](../../../../architecture/systems/control-infrastructure/transition-initialization.md)。

`AbstractOptionButton` 同样持有会话，覆盖 `OptionButtonGroup` 在容器挂载后赋予的初始 checked 外观；父组的选择模型、按压反馈和后续状态切换保持原有语义。
