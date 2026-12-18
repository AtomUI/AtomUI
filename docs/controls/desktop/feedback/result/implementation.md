# Result 桌面版实现原理

## 1. 实现定位

Result 把调用方提供的状态和内容投影到静态模板。公开行为见[架构设计](overview.md)，
样式入口见 [Semantic Part 契约](semantic-part.md)。

## 2. 源码文件结构

- `src/AtomUI.Controls/Result` 包含 `AbstractResult`、`ResultStatus` 和三份插画源。
- `src/AtomUI.Desktop.Controls/Result` 包含桌面控件、`ResultToken`、语义描述和 `Themes/ResultTheme.axaml`。
- `src/DesignLanguages` 中三套桌面主题包分别提供 `ResultTokenRule`。

## 3. 核心类职责

`AbstractResult` 持有公开属性，计算两段行高及当前图像。`ResultIndicator` 提供内置 SVG 文本。
`Result` 管理普通图标呈现器及其子节点上的模板值。固定外框、排列、槽位可见性和排版由 `ControlTheme` 管理。

## 4. 状态与数据流

控件挂接且模板已存在时解析图像。普通状态的 `Icon`、`StatusImageTemplate`、当前状态的动态模板资源按顺序尝试。
HTTP 错误跳过 `Icon`。高优先级命中时不订阅低优先级资源，也不提前构建图形。
默认模板或最终兜底为普通状态创建独立图标，为错误状态提供 SVG 文本。
脱离视觉树或移除模板时释放订阅及图形，重新挂载时读取最新输入。

默认主题通过部件样式向两个图像节点提供内容、图源与可见性。只替换 `ControlTemplate` 时保留以下
两个图像节点的名称和类型即可。完全替换 `ControlTheme` 的模板自行负责显示图像。

## 5. 组合结构模型

`DashedBorder` 绑定根背景、边框、圆角、虚线和内边距。内部 `StackPanel` 沿纵向排列以下静态节点。

| 节点 | 输入 | 隐藏条件 |
| --- | --- | --- |
| `PART_StatusIconPresenter` | `StatusIcon` | 没有当前图标 |
| `PART_ErrorCodeImage` | `ErrorCodeImageSource` | 没有插画源 |
| `Header`、`SubHeader` | 对应的内容、模板、字号和行高 | 对应内容为 `null` |
| `ExtraContent` | `Extra` 和 `ExtraTemplate` | 无有效高度或无模板的空白文本，按零占位测量 |
| `Content` | `Content` 和 `ContentTemplate` | `Content=null` |

两个图像目标共用 `icon` 标记。其余四个内容呈现器分别标记独立区域。
用户内容子树不属于这些语义部件的选择器路径。

## 6. 生命周期与模板接入

- `OnApplyTemplate` 先解除旧呈现器订阅，再由基类初始化图像，最后接入新呈现器。
- `Child` 变化时向新子节点应用图标样式。旧呈现器失去模板父级时立即解除订阅，覆盖模板被设为 `null` 的情况。
- 仅当主题启用图标资源、控件在视觉树中且有实际子节点时，才持有图标 Token 订阅。
  切到插画、移除子节点、禁用图标资源、脱离视觉树或丢弃模板时释放订阅和已施加的模板值。
- 重新挂接时从当前作用域解析图标资源。原模板仍有效时复用其呈现器订阅。

## 7. 交互与事件处理

Result 不拦截内容的键盘或指针事件。操作区域由呈现器负责居中，按钮自行处理焦点和激活。
缺少图标呈现器的自定义模板不会建立子节点资源订阅。

## 8. 内部算法与关键流程

标题行高为 `HeaderFontSize × RelativeHeaderLineHeight`，副标题行高为
`SubHeaderFontSize × RelativeSubHeaderLineHeight`。字号或比例改变时只更新对应的只读行高。
主题提供的比例与显式值遵循 Avalonia 属性优先级。

普通图标的尺寸和颜色由同一个 `OwnerTokenSet` 读取。新子节点出现时先选定两项资源键，再应用实际值。
同一自定义图标跨普通状态复用时，`Child` 不变，由状态变更更新颜色键。更换颜色只替换前景、填充和描边，
不会重设宽高。详见 [Token 设计](token.md)。

## 9. 资源、性能与 AOT 边界

`ContentPresenter.Child` 可能来自用户控件或数据模板，默认主题的 `/template/` 路径无法直接选择它。
桌面控件以 `BindingPriority.Template` 设置宽高和前景，遇到 `AtomUI.Controls.Icon` 时再设置填充与描边。
每个值持有独立的撤销句柄，释放时保留用户的本地值和样式触发器。静态模板使用编译期资源键、
`TemplateBinding` 和生成的语义样式。默认图标通过显式类型构造，运行时不扫描类型。

## 10. 维护不变量

- 保持普通图标和插画互斥。图标工厂返回的控件实例仅用于一个父级。
- 状态变化保留静态节点和六个语义标记。重套模板时禁止旧呈现器继续影响当前图标。
- 局部主题覆盖只影响所在作用域。嵌套按钮的主题身份独立于 Result。

## 11. 测试与验证

验证先赋值后套模板、同模板脱离重挂、清空与替换模板、普通状态与插画往返、替换自定义图标及清空内容。
检查当前图标的类型、有效尺寸、颜色、标题行高、语义 Style 命中、操作区空值间距和弱引用回收。
主题验证覆盖三种设计语言的内置风格、明暗与密度组合。改变资源或生成入口时验证真实 NativeAOT 产物。
