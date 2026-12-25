# ComboBox 桌面版实现原理

本文档描述 ComboBox 桌面版的内部实现范围、源码职责、状态流、生命周期、资源边界和维护规则。公共设计与 API 契约见 [ComboBox 桌面版架构设计](overview.md)，输入表面共享状态见 [输入控件共享架构设计](../../data-entry/input-control-architecture-design.md)，候选列表状态契约见 [候选列表统一交互设计](../../data-entry/select/candidate-interaction-design.md)，变化记录见 [ComboBox Changelog](changelog.md)。涉及控件 Token 的实现应同时阅读 [ComboBox Token 设计](token.md)。

`ComboBox` 管理 `IsDropDownOpen`，模板中的 `Popup` 管理实际窗口、遮罩和动画。[钉住状态](../../other/popup/popup-pinned-open-design.md)通过 `TemplateBinding` 传入。首次打开必须发生在模板应用并完成钉住配置之后，因此 `IsOpen` 由控件按顺序设置。外点或 Escape 关闭后，`Popup.Closed` 负责回写。更换模板时关闭旧弹层并解除处理器，即使新模板为空也会释放旧部件。

## 1. 实现定位

本文档覆盖 ComboBox 的控件实现、主题接入、状态同步和 Gallery 可见维护边界。具体属性注册、默认值、绘制细节和 AXAML selector 仍应直接阅读源码；本文只记录维护者必须理解的稳定结构和不变量。

## 2. 源码文件结构

主要源码文件：

- `src/AtomUI.Desktop.Controls/ComboBox/ComboBox.cs`
- `src/AtomUI.Desktop.Controls/ComboBox/ComboBox.SemanticParts.cs`（Semantic Part 声明；owner 本体为 `partial`）
- `src/AtomUI.Desktop.Controls/ComboBox/ComboBoxHandle.cs`
- `src/AtomUI.Desktop.Controls/ComboBox/ComboBoxItem.cs`
- `src/AtomUI.Desktop.Controls/ComboBox/ComboBox.Candidates.cs` 负责候选导航、高亮和提交。
- `src/AtomUI.Desktop.Controls/ComboBox/ComboBox.Filter.cs` 负责查询、匹配结果和空态。
- `src/AtomUI.Desktop.Controls/ComboBox/ComboBoxVirtualizingStackPanel.cs` 在离场期间保持滚动位置。
- `src/AtomUI.Desktop.Controls/ComboBox/ComboBoxTextBox.cs`
- `src/AtomUI.Desktop.Controls/ComboBox/ComboBoxToken.cs`
- `src/AtomUI.Desktop.Controls/Primitives/AddOnDecoratedBox/Themes/AddOnDecoratedBoxTheme.axaml` 定义输入框主体和内外附加区域的边界。
- `src/AtomUI.Desktop.Controls/Tooltip/OverflowTip.cs`
- `src/AtomUI.Desktop.Controls/ComboBox/Themes/ComboBoxHandleTheme.axaml`
- `src/AtomUI.Desktop.Controls/ComboBox/Themes/ComboBoxItemTheme.axaml`
- `src/AtomUI.Desktop.Controls/ComboBox/Themes/ComboBoxTextBoxTheme.axaml`
- `src/AtomUI.Desktop.Controls/ComboBox/Themes/ComboBoxTheme.axaml`

职责边界：

- 控件主文件保留 public/protected API、Avalonia 属性注册、事件和主要生命周期入口。
- Theme 文件负责静态视觉结构、template part、selector 和资源绑定。
- Token 文件只提供组件视觉变量，不保存实例状态。
- Gallery 文件只展示用法和示例，不作为运行时逻辑 owner。

## 3. 核心类职责

- `ComboBox` 管理 `IsDropDownOpen`、输入焦点、候选和选择提交。模板中的 `Popup` 负责宿主、遮罩和动效。
- `ComboBoxHandle` 订阅箭头按钮的 `Click` 并转发 `HandleClick`，模板更换时解除旧按钮的订阅。
- `ComboBoxItem` 处理候选行上的指针输入，由所属 `ComboBox` 判断选择是否生效。
- `ComboBoxToken`：控件 Token scope，负责从全局 token 派生控件语义变量。

核心协作规则：

- 控件实例是 public API 和运行时状态 owner。
- Template part 是视觉协作对象，生命周期必须受 `OnApplyTemplate` 或模板加载流程管理。
- 数据对象、选项对象、任务对象或节点对象只保存业务数据，不应反向持有不可释放的视觉对象。
- 弹层、窗口、计时器、异步 loader 和全局管理器必须有明确关闭、解绑或释放路径。

## 4. 状态与数据流

主体点击、箭头点击和键盘操作都应通过 `IsDropDownOpen` 表达开合意图。属性变化驱动 `PART_Popup`，
外部点击导致的实际关闭通过 `Popup.Closed` 回写。离场动效期间，`IsDropDownOpen` 可能已经为 `false`，弹层宿主
仍然可见。此时再次点击应按 `IsDropDownOpen` 判断开合方向。

- 内容与数据：`InnerLeftContent`、`InnerLeftContentTemplate`、`InnerRightContent`、`InnerRightContentTemplate`、`FilterValue`、`FilterValueSelector`、`LeftAddOnTemplate`、`OptionFontSize`、`RightAddOnTemplate`。
- 选择与集合：`SelectedItem`、`SelectedIndex`、`DropDownDisplayPageSize`、`Filter`、`IsFilterEnabled`。
- 交互与状态：`IsDropDownOpen`、`IsPopupPinnedOpen`、`IsEditable`、`IsClearButtonEnabled`、`IsMotionEnabled`、`PopupHostMode`、`Status`、`FormStatus`、`IsShowOverflowTip`、`OverflowTipDelay`、`OverflowTipPlacement`。
- 视觉与布局：`SizeType`、`StyleVariant`。
- 其他稳定入口：`LeftAddOn`、`RightAddOn`。

维护要求：

- 外部设置的 Avalonia 属性必须在模板应用前后保持一致。
- 集合、选择、展开、过滤、分页、上传任务或异步 loader 必须能处理 reset、replace 和 clear。
- `IFormItemAware` 默认读写 `SelectedItem`，设置 `SelectedValueBinding` 后按键读写。没有对应行时返回 null，清空时同时重置索引和键。
- 非编辑态选中内容溢出提示由 `OverflowTip` 托管，只在 `SelectedContentPresenter` 视觉溢出时写入 `ToolTip.Tip`，延迟和位置分别映射到 `ToolTip.ShowDelay` 与 `ToolTip.Placement`；非编辑态显示节点以外层 `AddOnDecoratedBox` 作为 `PlacementTarget`，避免 tooltip 左边按内部文本 padding 对齐；编辑态输入文本仍由 `PART_EditableTextBox` 自己承载，不自动开启该提示。
- 伪类和 internal state 必须从单一 owner 推导，避免双向同步导致循环更新。
- popup 候选必须由单一 active candidate owner 驱动：鼠标命中可用 `ComboBoxItem` 时只迁移候选，不滚动、不提交；`Up` / `Down` 复用同一状态并允许滚动，`Enter` 从 active candidate 写入真实 `SelectedItem`。容器 recycle、ItemsSource / filter 变化和 popup close 必须清理旧投影。
- overview.md 的 API 契约说明应与源码实际状态流一致。

### 4.1 候选刷新与空态归属

公共语义与完整判定公式由[架构设计 §4.1](overview.md#41-候选与空态)维护。内部职责按以下方向收敛：

```text
Items / 过滤条件变化
  -> 应用过滤或撤销容器的过滤约束
  -> 汇总候选是否为空
  -> 根据空态开关计算 IsEffectiveEmptyVisible
  -> ControlTheme 切换列表、默认空态与自定义空态内容
```

候选刷新流程拥有候选是否为空的判定；过滤清理只撤销过滤约束，不直接写空态为 `false`。无过滤值、过滤器为空或退出有效过滤时，也必须经过最终空态计算，不能在恢复容器后提前跳过。

`IsEffectiveEmptyVisible` 是控件内部的只读派生状态，模板只消费它。默认视觉显隐再由有效空态状态、内容和模板是否为空推导。空态内容 presenter 使用 `EmptyIndicator` 与 `EmptyIndicatorTemplate`，不读取选择值，也不接管过滤或弹层开合。

一次有效查询按数据索引记录匹配结果，匹配数组只保存布尔值。候选导航、虚拟化容器准备和空态共同读取已发布结果。空态开关、内容和模板变化不调用过滤器。查询、选择器、显示绑定或集合变化会使结果失效。选择器同步改写查询时丢弃过期结果并重新计算。退出过滤或卸载时释放匹配数组。

`ComboBoxItem` 对 `IsVisible` 做条件强制，应用的可见性绑定和样式保留在原来的优先级。回收生成行和移除显式项都要清理过滤、候选和指针按下状态。选项准备时才以 Style 优先级跟随组合框的行高、字号和动效。生成行使用基类提供的原始内容。直接行继续使用原实例，回收键为 null，重用时重新准备。行的 `EffectiveContentTemplate` 只读输出独立于本地或样式提供的 `ContentTemplate`，可随下拉模板、显示成员绑定、单项内容及样式变化重新匹配。显式项在弹层关闭时也会获得主题，把这些绑定放进主题会提前订阅全部逻辑子项。行在回收或脱离所属组合框时释放订阅。

## 5. 组合结构模型

### 控件角色图

下图沿默认模板展开与指针命中有关的分支。`AddOnDecoratedBox` 将前后缀和内容分别投影到共享输入框内，
外侧附加内容位于 `PART_ContentFrame` 之外。`PART_Popup` 的内容由弹层宿主呈现。

```text
ComboBox
  Panel
    AddOnDecoratedBox#PART_AddOnDecoratedBox
      DockPanel#RootLayout
        PixelAlignedBorder#PART_LeftAddOn
          AddOnContentPresenter#PART_LeftAddOnPresenter
        PixelAlignedBorder#PART_RightAddOn
          AddOnContentPresenter#PART_RightAddOnPresenter
        AddOnDecoratedBoxContentFrame#PART_ContentFrame
          AdaptiveSpacingDockPanel#ContentLayout
            AddOnContentPresenter#PART_ContentLeftAddOn
              AddOnContentPresenter#PART_ContentLeftAddOnPresenter
            AddOnContentPresenter#PART_ContentRightAddOn
              StackPanel
                AddOnContentPresenter#PART_ContentRightAddOnPresenter
                ContentPresenter#PART_FormFeedBack
                StackPanel
                  Panel
                    InputClearIconButton#PART_ClearButton
                  ComboBoxHandle#PART_ComboBoxHandle
                    IconButton#PART_OpenIndicatorButton
            ContentPresenter#PART_ContentPresenter
              Panel
                TextBlock#PlaceholderText
                ContentPresenter#SelectedContentPresenter
                ComboBoxTextBox#PART_EditableTextBox
                  ScrollViewer#ScrollViewer
                    Panel
                      TextBlock#Placeholder
                      TextPresenter#PART_TextPresenter
    Popup#PART_Popup
      Border#PopupFrame
        Panel
          ScrollViewer
            ItemsPresenter#PART_ItemsPresenter
          Border#PART_EmptyIndicator
```

### 协作节点

可编辑模式下，`PART_EditableTextBox` 的内部 `PART_TextPresenter` 与
[LineEdit](../../data-entry/line-edit/implementation.md#76-文本-viewport-宽度) 共用 `InputLayoutValues.MinimumCaretWidth`（4 DIP）。
按内容定宽、无选中项和占位文字时，删空仍能显示插入光标。非编辑模式下编辑框隐藏，最小宽度不参与选中内容的测量。

| 节点 | 类型 | 来源 | 生命周期 owner | 影响的 public API | 稳定性 | 使用边界 |
| --- | --- | --- | --- | --- | --- | --- |
| `PART_ContentFrame` | `AddOnDecoratedBoxContentFrame` | 共享输入框模板 | `AddOnDecoratedBox` | `IsDropDownOpen` | template-stable | 判定主体范围时还要区分内部操作按钮和编辑框。 |
| `PART_OpenIndicatorButton` | `IconButton` | 箭头模板 | `ComboBoxHandle` | `IsDropDownOpen` | template-stable | 由按钮识别点击，外层组合框只处理一次请求。 |
| `PART_EditableTextBox` | `ComboBoxTextBox` | 组合框模板 | `ComboBox` | `IsEditable`、`Text` | template-stable | 文本呈现区和编辑态占位文字均归编辑框处理。 |
| `PART_ClearButton` | `InputClearIconButton` | 组合框模板 | `ComboBox` | `IsClearButtonEnabled` | template-stable | 只请求清除，保留弹层状态。 |
| `PART_Popup` | `Popup` | 组合框模板 | `ComboBox` | `IsDropDownOpen`、`IsPopupPinnedOpen` | template-stable | 管理弹层宿主及外部点击关闭，内部输入独立于主体。 |

### 5.1 Semantic Part 节点 ownership 与 marker 映射

公共契约见 [ComboBox Semantic Part 契约](semantic-part.md)。本节记录 marker 的物理归属、路由依据与生命周期不变量。

owner 与模板边界：

- `ComboBox` 是唯一 Semantic owner，直接派生 Avalonia `ComboBox`，不共享 `AbstractSelect` / `AbstractAutoComplete`
  基类。`ComboBoxHandle`、`ComboBoxTextBox`、`ComboBoxItem` 都不持有独立 descriptor。
- 三层模板边界决定了 route 形态：owner 模板（`ComboBoxTheme.axaml`）、嵌套控件模板（`ComboBoxHandleTheme.axaml`、
  `ComboBoxTextBoxTheme.axaml`）和模板内 Popup 的独立视觉根（`PopupFrame` 子树）。

marker 归属表：

| Part | marker 位置 | 注入方式 | 路由依据 |
| --- | --- | --- | --- |
| `prefix` | `ComboBoxTheme.axaml` 投影给 `InnerLeftContent` 的 `AddOnContentPresenter` | 静态 `Classes.semantic-prefix="True"` | 经 `.semantic-scope-input` / `.semantic-scope-prefix`（由共享 `AddOnDecoratedBoxTheme` 提供）跨模板边界 |
| `frame` | **共享** `AddOnDecoratedBoxTheme.axaml` 的 `PART_ContentFrame`（`AddOnDecoratedBoxContentFrame`） | 静态，`CrossNestedOwners=true` | 宿主模板 `AddOnDecoratedBox` 标 `.semantic-scope-input`，第二个 `/template/` 进入共享模板 |
| `content` | decorated box 内容 `Panel` | 静态 | `/template/ .semantic-content` |
| `placeholder` | `PlaceholderText`（`atom:TextBlock`） | 静态 | `/template/ .semantic-content > .semantic-placeholder` |
| `input` | `PART_EditableTextBox`（`ComboBoxTextBox`） | 静态 | `/template/ .semantic-content > .semantic-input` |
| `suffix` | `InnerRightContent` 的 `StackPanel` | 静态 | 经 `.semantic-scope-suffix` 跨模板边界 |
| `indicator` | `PART_OpenIndicatorButton`（`ComboBoxHandleTheme.axaml`） | 静态，`CrossNestedOwners=true` | 宿主模板 `PART_ComboBoxHandle` 标 `.semantic-scope-handle`，`>>` 起步跨入嵌套控件模板 |
| `popup.root` | `PART_Popup` 的直接子节点 `PopupFrame` | 静态，`CrossVisualRoot=true` | `/template/ .semantic-popup-root` |
| `popup.list` | `PopupFrame` 内 `atom:ScrollViewer` | 静态，`CrossVisualRoot=true` | `/template/ .semantic-popup-list` |
| `popup.empty` | `PART_EmptyIndicator` | 静态，`CrossVisualRoot=true` | `/template/ .semantic-popup-empty` |
| `popup.listItem` | `ComboBoxItem` 容器实例本身 | 运行时注入生成常量，`CrossVisualRoot` + `RuntimeCreated` + `Multiple` | 选项是组合框的直接逻辑子级，经 `>` 命中容器 |

关于两类 marker 的关键约束：

- **静态 marker 只允许 `Classes.semantic-*="True"`**。`Classes="semantic-*"` 字面量写法、`False` 或绑定值由
  `ATOMUIGEN029` 拒绝。本契约需要 ComboBox 在自身模板上新增**两个** scope 锚点（`semantic-scope-*` 是只用于路由、
  不发布为 Part 的中间标记）：
  - `.semantic-scope-input` 标在 `ComboBoxTheme.axaml` 的 `AddOnDecoratedBox` 节点上（Gate B 已添加）；
  - `.semantic-scope-handle` 标在 `ComboBoxTheme.axaml` 的 `PART_ComboBoxHandle` 节点上（Gate B 已添加）。
  其余两个锚点复用共享 `AddOnDecoratedBoxTheme` 的既有 `.semantic-scope-prefix` / `.semantic-scope-suffix`，无需新增。
- **`prefix` 需要一次模板投影改造**。改造前 `ComboBoxTheme.axaml` 把 `InnerLeftContent` 直接以属性
  `TemplateBinding` 交给 `AddOnDecoratedBox`，没有可挂 marker 的元素。Gate B 已改为元素形式
  `<atom:AddOnDecoratedBox.InnerLeftContent><atom:AddOnContentPresenter Classes.semantic-prefix="True" Content="{CompiledBinding $parent[atom:ComboBox].InnerLeftContent}" ContentTemplate="{CompiledBinding $parent[atom:ComboBox].InnerLeftContentTemplate}" .../></atom:AddOnDecoratedBox.InnerLeftContent>`，
  与 `Select` / `LineEdit` / `InfoPickerInput` 的既有写法一致（三处都如此）。该改造让 `InnerLeftContent` 多经过一层
  `AddOnContentPresenter`，**行为语义不变**（仍是同一 ContentControl 投影同一属性值），但属布局可达路径变更，必须由
  Gate B 测试与真机视觉验收确认无尺寸/对齐位移；`.semantic-scope-prefix` 锚点位于共享
  `AddOnDecoratedBoxTheme` 的 `PART_ContentLeftAddOn` 上，无需新增。
  注意 `suffix` 不需要同样改造：其 `InnerRightContent` 已经是元素形式（`StackPanel`），可直接挂 marker。
- **`frame` 的 marker 位于共享主题，但 owner 作用域由生成 Selector 保证**。marker 加在 `AddOnDecoratedBoxTheme` 的
  既有 `PART_ContentFrame` 节点上（不新增节点、不改共享结构），因此 `Select` / `LineEdit` / `InfoPickerInput` 等同样
  复用该主题的控件在此节点上也会带 `.semantic-frame`。这不构成串味：生成的 `ComboBoxFrameStyle` 以 `Nesting()`（owner）
  起手，只有挂在 `ComboBox` 上的语义 Style 才能命中。该形态与 `ToolTip` 的 `container` / `arrow`
  由共享 `ArrowDecoratedBoxTheme` 承载完全一致。
- **`frame` 需要新增 `.semantic-scope-input` 锚点**，但不需要新增 `.semantic-scope-frame` 之类的中转锚点：route 只有
  「锚点 → 第二个 `/template/`」两段。修改共享主题时必须确认该 marker 与 `.semantic-scope-prefix` /
  `.semantic-scope-suffix` 一并保留，`SharedAddOnThemePath` 上的模板 marker 断言会守住这一点。

- **`popup.listItem` 的 marker 必须打在容器实例上，不能写进 `ComboBoxItemTheme.axaml` 的模板内部节点**。原因是解析器
  要求「携带 marker 的元素本身是 `ContractType`」，标在模板内部节点（如 `ContentPresenter`）与容器 `ContractType`
  不符，Part 将永不命中（系统设计 §8.3 记录的首版失败原因）。同理 item 模板不因语义标记被复制，`BasedOn` 链保持原样。
- 生成项、复用项和显式提供的 `ComboBoxItem` 都经过 `PrepareContainerForItemOverride`。在该处统一注入 marker，回收时保留容器身份。

状态与数量不变量：

- `placeholder` / `input` / `popup.list` / `popup.empty` 的可见性由状态切换，节点与 marker 常驻，因此都是 `Single`；
  `IsEditable` 在 `placeholder` 与 `input` 之间切换可见性，统一候选空态模型在 `popup.list` 与 `popup.empty` 之间切换。
  默认或自定义空态内容的替换不改变 `popup.empty` 外层节点的身份、route 或数量语义。
- `popup.listItem` 为 `Multiple`，数量随 `ItemsSource` 与过滤结果变化，但单个容器的 marker 身份不随
  hover / active candidate / selected / disabled / 过滤隐藏 变化。
- 弹层四部件只在弹层打开后存在于真实视觉树；未打开时不命中属预期，不是契约缺失。
- 模板重应用（`OnApplyTemplate`）后所有静态 marker 由新模板重建，运行时 marker 由容器路径重新注入，两者都不得依赖
  旧实例。

### 5.2 根表面定制（root surface brush projection）

输入族约定：应用对输入控件根表面（`BorderBrush` / `Background`）的定制必须压过共享帧的状态机。可见外框由共享
`AddOnDecoratedBox` 帧绘制、其状态机（rest / hover / focus / status）拥有 `BorderBrush`，因此 owner 上的
`BorderBrush` 默认落不到帧上。

投射规则（与 TextBox / LineEdit / Select 家族相同）：

- ComboBox 模板把 `HostBorderBrush="{TemplateBinding BorderBrush}"`、`HostBackground="{TemplateBinding Background}"`
  绑定到 `AddOnDecoratedBox`。`InputControlFrame` 在值非空时置 `:host-border-brush` / `:host-background` 伪类，
  `InputControlFrameTheme` 在全部状态画刷之后用这两个伪类把根画刷投射到帧的 `BorderBrush` / `Background`。
- 未设置或置空时伪类撤销，帧回到状态机；不再有代码侧 LocalValue 中继和接管标记，模板应用前设置的值同样经模板绑定生效。
- 投射是主题样式值，应用样式（含 `frame` 专用 Style）优先于它。

与 `frame` 部件的分工：根表面投射是**输入族的标准根定制入口**（改输入框边框色，作用于 owner 根）；`frame` 部件是
**语义选择器入口**（可用 `.semantic-frame` 的专用 Style 精确命中帧节点，并覆盖状态无关的边框宽度、圆角、背景等）。
两者都作用于同一个帧节点。契约边界见 [ComboBox Semantic Part 契约](semantic-part.md) §5。

## 6. 生命周期与模板接入

- 构造阶段只注册必要状态，不依赖 template part。
- 模板属性变化时，`ComboBox` 立即取消主体按压，断开弹层开合通知、箭头和清除按钮的点击处理，清除输入穿透目标并关闭旧弹层。
  若布局前恢复同一模板，Avalonia 会复用模板根节点，跳过 `OnApplyTemplate`。此时通过仍有效的名称作用域重新连接部件。
  在基类关闭处理之前执行的焦点保护回调跟随模板根节点，以保持回调顺序。根节点移除时解除该回调和子节点监听，释放模板与名称作用域引用。
- 控件脱离视觉树时关闭弹层，即使当前没有焦点，也要取消基类在关闭回调中发起的聚焦请求。
  此时布局管理器已注销控件的视口监听，重新聚焦编辑框会让文本选择手柄再次注册监听，导致旧页面无法回收。
- 编辑框自行跟踪预编辑状态，主题根据文本和预编辑内容决定占位文字的显隐。
- 模板应用末尾必须在抑制遮罩之后补开弹层（`IsDropDownOpen` 已为 true 时），否则弹层不会出现——模板不再有 `IsOpen` 绑定。
- 控件卸载、弹层关闭、窗口关闭、集合替换或 container recycle 时释放事件订阅和资源宿主。
- `FormFeedback.ValidateStatus` 属于外部对象订阅，在 logical detach 时释放，并在 logical attach 时按当前 feedback 状态重新建立。
- DynamicResource、TokenResourceBinder 或 C# binding 必须有明确 owner 和释放点。
- Browser 和 Desktop 宿主下的主题加载顺序不得影响 public API 语义。

空态刷新与生命周期的关系：

| 入口 | 空态职责 |
| --- | --- |
| 初始化、模板应用 | 从当前数据和过滤条件计算有效状态；新模板不能依赖旧部件实例。 |
| 集合或过滤条件变化 | 刷新候选可见性后统一判空，并清理失效 active candidate。 |
| 弹层打开、`Popup.Opened` | 使用当前候选状态呈现，首次打开与重新打开保持一致。 |
| 空态开关变化 | 重算有效空态显隐，不修改候选过滤结果或提交选择。 |
| 内容、模板、内边距变化 | 更新默认或自定义内容与测量，保持候选及选择状态。 |
| 卸载与容器回收 | 撤销容器的过滤约束并清理旧引用；重新挂载及打开时根据当前数据恢复呈现。 |

## 7. 交互与事件处理

### 表单状态与值通知

- `FormStatus` 由 `IFormItemAware.NotifyValidateStatus` 写入并绑定到 `AddOnDecoratedBox`；它不能覆盖 `Status`，也不能绕过 `DataValidationErrors` 另建 native error。`AddOnDecoratedBox` 通过共享 `EffectiveStatus` 负责 warning/error 视觉投影。
- 有映射时，Avalonia 在 `SelectedItem` 变化之后更新 `SelectedValue`。表单等到映射完成再按有效值去重发布，原生选择事件补齐键未发生变化的路径。`SelectionBoxItem` 只负责展示。表单设置和清空使用 `SetCurrentValue`，保留调用方绑定。

### 主体按压与下拉开合

按[主体与箭头的开合规则](overview.md#42-主体与箭头的开合规则)，组合框上的 `:pressed` 只表示一次尚未结束的主体按压，
与 `IsDropDownOpen` 相互独立。箭头按钮维护自身的 `:pressed`，并通过 `Click` 通知组合框。

`PART_Popup.OverlayInputPassThroughElement` 指向 `PART_AddOnDecoratedBox`，使弹层展开后输入框仍能接收指针事件。
该穿透范围包括编辑框和按钮，比主体的可点击区域大。应保留这项配置，让组合框处理框内操作，让弹层处理外部点击。

1. **按下时识别主体**。仅接受控件启用时尚未处理的鼠标主键按压或触摸操作。按当前模板的 `PART_ContentFrame` 和命中节点的
   视觉祖先判定主体，排除弹层子树、编辑框、清除按钮、箭头按钮及独立交互的附加内容。主体在展开和收起时使用相同的
   判定，通过后才设置 `:pressed`。
2. **释放时复核命中**。指针捕获可能使事件源仍指向按下节点，应按释放坐标检查实际命中，不能只看 `Source`。
   同一指针在主体内完成有效点击时，先清除 `:pressed`，再请求切换。拖到按钮上释放时，主体和按钮都不执行操作。
3. **取消未完成的点击**。失去指针捕获、控件禁用或脱离、模板更换，以及按压期间 `IsDropDownOpen` 被其他操作改变时，均应清除
   未完成的主体按压。取消后的释放不再切换。例如按住主体时按 Escape 收起列表，松手后列表应保持关闭。

主体的有效释放与 `ComboBoxHandle.HandleClick` 应共用同一开合入口。箭头按钮已经处理的事件不能再触发主体开合。
钉住时跳过普通关闭请求。其余情况下通过 `SetCurrentValue` 更新 `IsDropDownOpen`，保留绑定，由属性变化路径
协调候选清理和弹层开合。仅在打开时按现有规则定位编辑焦点。开合动作不调用候选提交逻辑，`SelectionCommitted`
只由有效的用户选择确认触发。

### 清除状态与模板接线

`SelectedIndex`、`Text`、`IsEditable` 是可清除状态的输入；内部只投影 `IsClearAvailable`，不保存第二份选择。ControlTheme 根据 `IsClearButtonEnabled`、可清除值、有效禁用态及 hover / focus 设置内部样式属性 `IsEffectiveShowClearButton`，按钮通过编译绑定消费该值。后缀内容不带 ComboBox 的 TemplatedParent，普通 `/template/` 子选择器不能到达该节点；显隐仍由根主题负责，不在代码中建立绑定。此编译绑定显式使用 Template 优先级，使专用语义 Style 可以声明式覆盖预览可见性。后缀 StackPanel 对用户内容、Form 反馈和操作组保留 SpacingXS；清除按钮与箭头在独立操作组内使用 SpacingXXS，避免不同语义层级共用间距。按钮可聚焦并是键盘停靠点：外框 `PART_AddOnDecoratedBox` 是 `TabNavigation=Local` 的分组且本身不作停靠点，组内按视觉顺序排列 `TabIndex`：左附加（`AddOnDecoratedBoxTheme` 在外框为 `Local` 分组时把该 presenter 设为最小 `TabIndex` 的分组）、内左附加 presenter 分组 0、文本框 1、内右附加 presenter 分组 2、清除按钮 3、右附加（最大 `TabIndex` 的分组），使 Tab 顺序为输入、清除、离开，附加内容中的可聚焦控件按所在位置参与；可编辑模式下宿主不作停靠点，`OnGotFocus` 对清除按钮和四个附加 presenter 内的焦点不调用基类，避免 Avalonia 把焦点转回文本框；清除后按触发方式（键盘为 Tab，指针为 Pointer）把焦点还给宿主或文本框。下拉打开时若焦点仍在清除按钮或附加内容上，`MoveFocusToInputForDropDown` 把焦点移到输入，使 Up / Down / Enter / Escape 由下拉处理，而不是被按钮先处理。按钮位于操作组的清除入口槽，复用 `InputClearIconButton`；启用 `IsClearButtonEnabled` 时槽位预留 SharedToken.IconSize 的最小宽度，避免 Auto Width 在 hover / focus 时伸缩并移动箭头。关闭该属性时槽位退出布局，下拉 handle 保持原结构和交互。

Small 规格的选中内容与占位符使用相同的纵向 margin，清除切换内容时保持输入框高度，不以固定高度裁剪自定义内容。

按钮点击通过 `SetCurrentValue` 清空文本和选择，保留应用绑定。可编辑文本先设为 null，避免 Avalonia 将空字符串匹配为候选项；随后清空索引，保证 null 项与空字符串项均不留下选择。过滤和候选清理由已有属性变化路径完成，不另设清除标记、过滤缓存或延时刷新。点击处理不写入弹层开关。

模板属性变化时立即解除旧清除按钮的 Click 处理（包括模板设为 null 的路径），每次模板应用再接入新节点；不使用全局监听或运行时创建的视觉。`clear` 专用 Style 的 route 通过输入模板的后缀 scope 命中按钮。

### 选中提交与过滤投影

选中提交中的显示文本回填仍同步更新 `Text`、`FilterValue` 和绑定；候选行的过滤投影则在提交与离场期间保持当前视图，避免列表先收缩或切到空态再执行关闭动画。鼠标和键盘提交使用相同的可嵌套提交边界，外部选中值引起的回填也在该边界内协调。保留原生 `SelectionChanged`。键盘使用候选索引，指针沿用真实输入事件。完成提交后检查数据源版本和选中位置，仍是原候选才触发 `SelectionCommitted`。

提交结束后，若物理关闭仍在播放则继续保持投影；收到实际 Popup.Closed 后应用最新查询，即使业务 IsDropDownOpen 已为 false 也要收尾。无动效和零时长关闭由提交调用栈同步收敛。重新打开会在打开前按最新查询准备视图，取消的旧离场不再阻挡刷新。钉住弹层和独立输入/外部查询仍实时过滤。

已呈现的过滤条件和对应的索引匹配结果保留到离场结束；离场期间虚拟化新建/回收的容器仍按旧条件判断，不会闪现不匹配行。默认虚拟化面板复用 Avalonia VirtualizingStackPanel，只在提交/离场期间阻止基类为选中项发起的自动 ScrollIntoView；平时导航与滚动继续由基类处理，并保留原 StyleKey。用户指定 ItemsPanel 的优先级不变；这一保护挂在内置面板上，调用方显式换成标准 VirtualizingStackPanel 等其他面板时，离场期间不再阻止自动定位，选中未实现的远端项可能出现闪行。这是已知边界：Avalonia 的自动定位不提供与面板无关的挂接点，临时覆盖 `AutoScrollToSelectedItem` 又会经双向绑定写回调用方数据源。

这一边界不锁定固定高度、不复制视觉树，也不改变通用 Popup 的动画定义。限高、滚动条、viewport/extent/offset 与当前行可见性在正常选中离场过程中保持。

## 8. 内部算法与关键流程

默认最大高度为 `DropDownDisplayPageSize × ItemHeight + PopupContentPadding.Top + PopupContentPadding.Bottom`。控件计算候选值，主题 Setter 提供默认值。应用的绑定或本地上限不会被模板重建、密度切换或行数变化覆盖。

输入、候选与选择各自负责一种状态。编辑框保留插入点，方向键和指针更新候选，Enter 直接提交候选索引。指针走 Avalonia 选择入口。两者共享选中回填及离场边界，过滤期间由组合框接管编辑焦点，避免基类全选输入内容。

## 9. 资源、性能与 AOT 边界

资源和 AOT 约束：

- 基类通过模板取得弹层和编辑框。控件只使用公开或受保护的选择、焦点和模板入口，无需读写 Avalonia 私有字段。
- 不把可静态声明的模板结构迁移到 C# 动态创建。
- 弹层和窗口的事件订阅由各自的模板及挂载周期管理。
- 缓存对象必须与控件、窗口、弹层或数据 owner 生命周期一致。
- Source generator 生成文件不手工编辑；需要修改时改输入源或 generator。

性能边界：

- 控件应优先复用 Avalonia 原生虚拟化、模板绑定和资源系统。
- 避免为每次状态变化创建不必要的视觉对象、订阅或动画对象。
- 大集合控件必须保证 container recycle 后不会泄漏旧 item 状态。

空态使用静态属性注册和 ControlTheme 绑定；内容 presenter 复用 Avalonia 的模板呈现能力。该模型不增加计时器、远程任务、全局订阅、反射扫描或 C# 动态创建的模板视觉。内边距的 SharedToken 绑定归主题资源系统所有，模板替换时随旧模板释放。

## 10. 维护不变量

维护 ComboBox 时不得破坏：

- Public API、默认值、事件顺序和 Gallery 可观察行为。
- Template part 名称、ControlTheme key、伪类和资源 key。
- Semantic Part 的 selector class、route、`ContractType`、cardinality 与 marker 归属；静态 marker 与运行时 marker 的
  注入点必须与 [ComboBox Semantic Part 契约](semantic-part.md) 一致（含 `popup.listItem` 打在容器实例上、在共同的准备入口幂等注入的约束）。
- 旧 template part、事件订阅、Popup/Flyout/Window host 和 collection view 的释放路径。
- Light/Dark、Browser/Desktop 和不同 SizeType 下的主题一致性。
- 控件文档、源码 public surface、Token 类型或生成数据与源码契约的一致性。

### 弹层动效接入约束

ComboBox 实例拥有 OpenMotion/CloseMotion 的有效值，组件主题提供 Select Slide 默认；模板以单向 TemplateBinding/编译绑定传给实际 PART_Popup。打开意图与选择状态仍由 ComboBox 管理，Popup 不反向写入配置。

固定模板关系优先用声明式绑定；运行时可替换目标的绑定随会话退役，配置对象与静态默认工厂不捕获控件。
具体数据流、坐标转换、默认准备与释放边界遵守[共享弹层接入契约](../../../../architecture/systems/motion/popup-motion.md)；模板更换后旧 Popup/Surface 必须可回收，本文不另设方向算法或播放状态机。

### 状态动效初始化

`ComboBoxItem` 在构造阶段建立共享初始化会话，初始候选及选中背景直接建立；加载后恢复过渡，回收清理前复位。弹层打开、焦点和后续候选变化仍遵循各自的正常动效语义。
共享目标与生命周期契约见 [状态动效初始化架构](../../../../architecture/systems/control-infrastructure/transition-initialization.md)。

组件默认由主题按样式实例创建独立定义，并直接设置 OpenMotion/CloseMotion；实际 Popup 在播放前消费值类型几何，
不向配置 owner 回传默认定义，不以条件默认值压过应用普通 Style。定义及创建模板不反向持有控件，释放约束见共享弹层契约。

## 11. 测试与验证

推荐验证：

- 纯文档改动运行 `git diff --check` 并检查相对链接。
- 控件 API 或行为变更按[单元测试与验收规范](../../../../engineering/development/test-value-and-lifecycle.md)完成临时验收。
- 空态行为验证以空 `ItemsSource`、已打开的实际 Popup 和有效可见的 `PART_EmptyIndicator` 为基线，同时检查布局尺寸、列表互斥、默认与自定义内容互斥。数据变化、过滤清空、开关与内容变更以及模板重应用覆盖范围见[架构设计 §4.1](overview.md#41-候选与空态)。
- Semantic Part 变更临时验收 descriptor
  的 Part 数量/顺序/字段（含 `frame` 的自定义边框色压过主题状态色）、静态 marker 集合、运行时容器 marker 的 prepare/clear/recycle 稳定性、生成专用 Style 恰好命中
  一个节点，并断言不存在 code-behind 属性回退。
- 弹层部件变更需覆盖打开 / 关闭 / 重新打开与模板重应用后 marker 保持（用 public `IsPopupPinnedOpen` 钉住取证）。
- Gallery Semantic 预览变更时临时验收。预览按 AtomUI 标准方式钉住
  模板内 Popup，13 个部件的 marker 全部在场并被断言；钉住状态下还断言**不存在可见的 light-dismiss 遮罩层**，并覆盖
  卡片真实悬停高亮（触发侧 `root` / `frame` / `indicator` 与弹层侧 `popup.root` / `popup.list` / `popup.listItem`）。
  遮罩层若残留会吞掉卡片悬停，使预览高亮整体失效——抑制时机契约见 [语义契约 §6.1](semantic-part.md)。
- DataGrid 数据内核变更运行 `tests/AtomUI.Desktop.Controls.DataGrid.Tests`。受影响的 DataGrid 控件行为按场景临时验收。
- Gallery 示例或源码片段变更临时验收对应页面。
- AOT、生成器或动态数据路径变更按 Gallery NativeAOT 发布流程验证。

### 指针交互验收

使用实际模板和坐标输入，分别记录按下与释放时的命中节点、`:pressed`、`IsDropDownOpen` 的变化次数和动效结束后的
`Popup.IsOpen`。仅设置展开属性无法验证点击路径。

| 场景 | 验收条件 |
| --- | --- |
| 主体左、中、右侧空白，占位文字，已选内容，箭头 | 在同一位置连续点击两次，先展开再收起。每次只切换一次，选中值不变，无 `SelectionCommitted`。 |
| 右键、拖出主体释放、跨到箭头释放、失去捕获 | 不触发主体切换，按压状态清除。右键仍可请求上下文菜单。 |
| 按住期间按 Escape、绑定改变展开状态、禁用、重套模板或脱离 | 松手不撤销外部操作，旧按压不影响下一次点击。 |
| 清空模板后恢复原模板 | 分别在布局前和模板根节点移除后恢复。复用与新建的部件每次只响应一次，已移除的部件无法再改变组合框。 |
| 编辑和过滤、清除、附加按钮、候选行、滚动条和空态 | 按[区域约定](overview.md#42-主体与箭头的开合规则)分别检查焦点、文本、选择和展开状态，确认候选提交不重复。 |
| 普通外部点击和钉住 | 普通外部点击关闭弹层。钉住时点击主体、箭头或外部均保持展开。 |

用鼠标和触摸分别验证开合与取消，覆盖启用和禁用动效、快速重开、默认 Overlay 宿主及支持原生弹窗的平台。
请求 `PopupHostMode.Native` 时应核实实际宿主，回退到 Overlay 的结果只计入 Overlay 验证。
