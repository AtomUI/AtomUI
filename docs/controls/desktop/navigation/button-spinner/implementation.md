# ButtonSpinner 桌面版实现原理

## 1. 实现定位

ButtonSpinner 将输入转换为方向请求，装饰框负责布局与浮动，手柄负责两个按钮的外观。状态与调用约定见[控件架构](overview.md)。

## 2. 源码文件结构

[控件目录](../../../../../src/AtomUI.Desktop.Controls/ButtonSpinner) 中，`ButtonSpinner.cs` 定义输入和模板契约，
`ButtonSpinner.SemanticParts.cs` 声明语义路由，`ButtonSpinnerPseudoClass.cs` 定义位置伪类。
`ButtonSpinnerDecoratedBox.cs` 和 `ButtonSpinnerHandle.cs` 各自配有同名主题。两个 Token 类型描述共享手柄参数和宿主身份。
`Localization` 提供增减按钮的读屏名称。

## 3. 核心类职责

`ButtonSpinner` 判定允许方向。`ButtonSpinnerDecoratedBox` 复用 `AddOnDecoratedBox` 的校验颜色、附加内容、
紧凑边框和圆角。`ButtonSpinnerHandle` 持有当前模板里的两个按钮，按位置分别裁定上下按钮的外角。

## 4. 状态与数据流

`ButtonSpinnerTheme` 将四个槽位的内容和对应模板分别传给 `ButtonSpinnerDecoratedBox`。每个
`AddOnContentPresenter` 负责自己子元素的挂入和移除。模板应用、换图和重新挂载都保留宿主属性及其绑定。
清空一个槽位后，原图标可以在另一个槽位使用。仅这四个呈现器的局部数据模板集合包含 `ButtonSpinnerIconTemplate`，显式匹配的模板优先。

直接传入的图标是内容呈现器的逻辑子元素。装饰框模板在根面板的局部样式中用直接子选择器匹配
`PathIcon` 及其派生类型。仅在对应内容模板为空时启用 `spinner-direct-content`，避免给模板生成的根节点或复合内容中的图标套用槽位尺寸。
宽高通过编译绑定读取最近的 `ButtonSpinner.AddOnIconSize`，取值规则见 [图标尺寸与主题作用域](token.md#图标尺寸与主题作用域)。

图标保留自身的画刷与局部值。装饰框通过已有的附加内容状态更新路径应用警告、错误和禁用色。
替换子元素时，内容呈现器解除旧子元素的可见性订阅并重新应用当前状态。

## 5. 组合结构模型

`ButtonSpinnerTheme` 创建 `PART_DecoratedBox`，将手柄交给其 `SpinnerContent`。
帧模板的 `PART_ContentFrame` 使用 `AdaptiveSpacingDockPanel` 排列前缀、后缀和剩余内容。
`SpinnerHandleClip` 只裁剪 `PART_SpinnerHandle` 上的手柄位移，独立描边层不参与命中，外部焦点阴影保持完整。

| Part | marker 所在资产 | 放置节点 | 校验方式 |
| --- | --- | --- | --- |
| `content` | `ButtonSpinnerDecoratedBoxTheme.axaml` | 帧模板主内容 presenter | `CrossNestedOwners`，锚点 `.semantic-scope-frame` 之后的第二个 `/template/` |
| `innerLeftContent` | `ButtonSpinnerDecoratedBoxTheme.axaml` | 帧模板内容左槽 presenter | 同上 |
| `innerRightContent` | `ButtonSpinnerDecoratedBoxTheme.axaml` | 帧模板内容右槽 presenter | 同上 |
| `actions` | `ButtonSpinnerTheme.axaml` | `SpinnerContent` 属性元素子树内的 `ButtonSpinnerHandle` | 宿主模板本地校验（`/template/ .semantic-scope-frame >> .semantic-actions`） |
| `increaseButton` | `ButtonSpinnerHandleTheme.axaml` | 手柄模板增加按钮 | `CrossNestedOwners`，以 `.semantic-actions` 为锚点解析到 `ButtonSpinnerHandle` 主题 |
| `decreaseButton` | `ButtonSpinnerHandleTheme.axaml` | 手柄模板减少按钮 | 同上 |

## 6. 生命周期与模板接入

控件先解除旧手柄的 `TemplateApplied` 订阅。若当前模板直接提供任一增减按钮，使用该模板的按钮集合。
否则读取嵌套手柄，并在其模板应用后重新计算按钮可用性。两层模板的应用次序不影响初始化结果。
点击通过冒泡路径到达控件类处理器，仅接受当前按钮实例，旧按钮和内容区按钮不会触发步进。

## 7. 交互与事件处理

每次使用当前的步进开关和方向位掩码判定。滚轮还要求焦点在内部和非零垂直增量。
方向不可用时不消费滚轮。禁用按钮按指针相对于按钮的坐标和实际 `Bounds.Size` 判断释放位置。
浮动状态直接读取帧的 `IsPointerOver`，由框架的实际命中链维护，省去全局输入订阅和缓存的悬停标志。

## 8. 内部算法与关键流程

令手柄按内容、请求宽度及样式约束测量后的宽度为 W，靠近手柄一侧的内边距为 P，单位均为 DIP。固定显示时为该侧额外预留 W。
浮动显示时内容视口向内收窄 `max(0, W − P / 2)`。隐藏手柄向外平移 W，显式关闭显示时裁剪层同时退出命中。
`ButtonSpinnerContentViewport` 排列主内容和附件，在数值输入框中同样为编辑器和清除按钮让位。
按钮外角按去除外框内缩和中间间隔后的半格尺寸限制，分隔线一侧保持直角。

## 9. 资源、性能与 AOT 边界

帧通过模板绑定读取位置、动效和尺寸。手柄作为内容投影，没有模板父级，通过祖先绑定读取同一宿主的值。状态过渡由样式 Setter 声明。图标和颜色读取当前宿主的
[Token](token.md)。语义样式和本地化键由编译期生成，运行时无需反射查找模板成员。

## 10. 维护不变量

四个内容槽互相独立。显隐不替换语义部件，隐藏按钮不改变键盘许可。数值控件的直接按钮和嵌套手柄不能同时提交同一次操作。

## 11. 测试与验证

用 `AtomUI.Performance --verify-buttonspinner-states` 核对手柄、附加内容和过渡。
在真实输入路径验证方向切换、祖先禁用、重套模板和滚动边界。换肤后等待渲染帧提交，再核对命中、图标和边框。
