# Tooltip 桌面版实现原理

本文档描述 Tooltip 桌面版的内部实现范围、源码职责、状态流、生命周期、资源边界和维护规则。公共设计与 API 契约见 [Tooltip 桌面版架构设计](overview.md)，变化记录见 [Tooltip Changelog](changelog.md)。涉及控件 Token 的实现应同时阅读 [Tooltip Token 设计](token.md)。

## 1. 实现定位

宿主保存打开意图和内容。`ToolTip` 实例管理呈现和物理弹层，`ToolTipService` 处理悬停输入。
内部预览遵循[弹层钉住契约](../../other/popup/popup-pinned-open-design.md)。

## 2. 源码文件结构

主要源码文件：

- `src/AtomUI.Desktop.Controls/Tooltip/Themes/ToolTipTheme.axaml` 和 `ToolTipThemeBindings.cs`
- `src/AtomUI.Desktop.Controls/Tooltip/ToolTip.cs`
- `src/AtomUI.Desktop.Controls/Tooltip/ToolTip.SemanticParts.cs`
- `src/AtomUI.Desktop.Controls/Tooltip/ToolTipPseudoClass.cs`
- `src/AtomUI.Desktop.Controls/Tooltip/ToolTipToken.cs`
- `src/AtomUI.Desktop.Controls/Tooltip/OverflowTip.cs`
- `src/AtomUI.Desktop.Controls/Tooltip/ToolTipService.cs`
- `src/AtomUI.Desktop.Controls/Primitives/ArrowDecoratedBox/Themes/ArrowDecoratedBoxTheme.axaml`（共享 `container`/`arrow` marker 宿主）

## 3. 核心类职责

- `ToolTip`：tooltip 内容与视觉宿主，持有游离 `Popup` 作为物理弹层，是打开状态调和流程的唯一执行者。
- `ToolTipPseudoClass`：伪类常量定义，维护 `:open` 主题可观察契约。
- `ToolTipToken`：控件 Token scope，负责从全局 token 派生控件语义变量。
- `ToolTipService`：全局悬停服务，订阅 `InputManager` 原始指针事件识别 tooltip 宿主与出现时机，只写 `ToolTip.IsOpen` 附加属性，不直接持有或开关 popup。服务属于包入口的明确初始化逻辑，其存在由实际静态调用决定，不依赖目录裁剪归属；注册遵循 [TypeMap 架构](../../../../architecture/foundations/aot-and-trimming.md)。
- `OverflowTip`：附加到文本展示节点的共享溢出提示 behavior，只管理自己写入的 tooltip，并在文本实际超出可见宽度时启用提示。

## 4. 状态与数据流

宿主的 `IsOpen`、`Tip` 和挂载状态共同决定是否显示。只有三者就绪才派发 `ToolTipOpening`。
事件在宿主上同步执行，期间可以重新赋值。宿主记录正在分发的事件，返回后重新读取请求、内容和挂载状态，避免嵌套打开。
否决时回写关闭，撤回请求或清空内容时不创建弹层。

普通内容使用宿主缓存的包装实例，连续更新只替换其 `Content`。显式实例保留自己的内容所有权。切换两种形态、替换显式实例或清空内容时，
先解除旧缓存和物理宿主的关联。普通关闭允许播放离场动画，离场中同一宿主重新打开时由 `Popup.CancelCloseAnimation` 恢复原弹层。
跨宿主转移必须先退出旧宿主，旧宿主已钉住时拒绝转移。

## 5. 组合结构模型

```text
Control (ToolTip.Tip, ToolTip.IsOpen)
  └─ Popup (PlacementTarget)
      └─ ToolTip
          └─ ArrowDecoratedBox#PART_ArrowDecorator
              ├─ ArrowIndicator#PART_ArrowIndicator
              └─ Border#PART_ContentDecorator
                  └─ ContentPresenter#PART_ContentPresenter
```

图中表示角色关系，省略共享箭头框的布局层和中间呈现器。

| 节点 | 稳定性 | 职责 |
| --- | --- | --- |
| 宿主与 `ToolTip` | public | 提供配置、请求和内容 |
| 运行时 `Popup` | internal-observable | 跨视觉根定位、阴影和动效，应用通过宿主和提示配置 |
| `PART_ArrowDecorator` | template-stable | 提供箭头与阴影遮罩几何，缺失时按无箭头处理 |
| `PART_ContentPresenter` | template-stable | 通过模板绑定接收内容、内容模板、宽度、换行和裁剪 |
| 箭头框内部节点 | internal-observable | 实现公开语义部件，应用通过专用 Style 定制 |

### 5.1 Semantic Part marker 映射

Tooltip 公开 `root`/`container`/`arrow` 三个 Semantic Part，descriptor 位于 `ToolTip.SemanticParts.cs`。
marker 与真实模板节点的对应关系：

- `root`：owner 本身，无 marker。
- `container`：marker `.semantic-container` 位于共享 `ArrowDecoratedBoxTheme.axaml` 的
  `Border#PART_ContentDecorator`。
- `arrow`：marker `.semantic-arrow` 位于共享 `ArrowDecoratedBoxTheme.axaml` 的
  `ArrowIndicator#PART_ArrowIndicator`。

`container` 与 `arrow` 声明 `CrossNestedOwners=true`。`ToolTip` 的模板只把自己的内容交给
`ArrowDecoratedBox#PART_ArrowDecorator`（带 `.semantic-scope-arrow-decorated-box` scope 锚点），marker 节点位于
`ArrowDecoratedBox` 自身模板中，`/template/` 链不能直接跨越嵌套 owner 进入该模板；生成 Style 通过 scope 锚点
`/template/ .semantic-scope-arrow-decorated-box /template/ .semantic-*` 路由命中，解析器被允许跨越嵌套 owner 边界。

descriptor 与 marker 均属于编译期生成与静态主题输入，不引入运行时反射或 VisualTree 扫描（系统规则见
[AtomUI Semantic Part 系统设计](../../../../architecture/systems/theming/semantic-parts.md)）。

## 6. 生命周期与模板接入

| 获取时机 | 持有内容 | 释放或更新时机 |
| --- | --- | --- |
| 宿主请求打开 | 挂载与卸载事件 | 撤回请求时解除。卸载时同步结束物理显示，保留请求以便重新挂载 |
| 实例首次打开 | 跨根 `Popup`、动效和双宿主阴影绑定 | 与实例同寿命，重复打开复用 |
| 每次打开 | 宿主属性通知、逻辑父级、定位目标 | 关闭或打开失败时解除。释放已脱离的边框合成缓存，避免经旧 Overlay 的定位请求保留宿主 |
| 模板应用 | 箭头框引用和模板绑定 | 模板变化时释放引用，新模板读取当前有效值 |
| 挂载且指定颜色 | 主题快照跟踪 | 清除颜色或脱离视觉树时退订 |
| 跟踪悬停宿主 | 当前宿主通知和待显示计时器 | 切换、卸载或服务释放时停止计时并解绑 |

宿主卸载通知期间仍可读到原输入根，因而由卸载通知直接启动生命周期关闭。普通外部关闭才把打开请求回写为假。
`Popup.Opened` 和 `Closed` 维护 `:open`，离场期间仍保留显示所需的配置。

## 7. 交互与事件处理

原始输入到达时，路由处理器可能已关闭窗口。服务只比较输入根身份，丢弃已脱离或来自其他根的命中结果。
原生提示窗口与宿主的同时间戳跨根移动保留当前提示，Overlay 通过命中节点祖先链识别提示内部移动。
禁用服务或进入手动控制区域时终止旧悬停，服务不改写手动宿主的开关。鼠标按键按下后保留当前命中，避免同一区域内移动立即重开。

## 8. 内部算法与关键流程

### 8.1 悬停与呈现

服务用单调时钟判断连续显示窗口。计时器只读取当前宿主，到期时复查挂载、可见性、启用状态、内容和控制权。
服务不持有提示内容，也不订阅每个提示的关闭事件。

宿主和实例的有效属性变化共用取值规则。先查实例显式值，再读宿主，锚点间距还可回落到主题。
定位变化同时更新弹层和箭头可见性，箭头方向按实际水平、垂直翻转轴计算。`Center` 和 `Pointer` 隐藏箭头。
模板通过只读有效属性接收箭头和文字布局，重套模板无需等待下一次打开。

### 8.2 OverflowTip 宽度解析

`OverflowTipState` 只在挂载期间观察宿主属性。文字宽度超过可用宽度 0.5 DIP 时，按 `BindingPriority.Style` 提供提示内容、延迟、位置和偏移。
新值先安装再撤销旧值，连续编辑不会短暂发布空内容。应用接管、溢出消失、隐藏、卸载或禁用时统一撤销这些值，保留宿主本地赋值和绑定。

可用宽度按以下顺序确定。

1. AtomUI TextBox/TextArea 已发布内部 text viewport metric 时，使用该有效宽度并订阅后续变化。
2. metric 为 `NaN` 时表示 viewport 已接入但布局尚未完成，此时不显示 tip，等待度量更新，不使用瞬时 owner fallback。
3. 原生或第三方 Avalonia TextBox 没有发布 metric 时，使用 `Bounds.Width - horizontal Padding` 作为兼容降级路径。
4. TextBlock 使用自身 bounds 扣除 horizontal padding；其他受支持展示节点使用 owner bounds。

内部 metric 只输出宽度，不暴露输入模板对象。输入控件模板改变时，由输入控件在自己的所有权边界内更新计算方式，`OverflowTip` 算法不随模板结构修改。

### 8.3 预设色与自定义色

`PresetColor` 取主题快照中预设色阶的第 6 号色，`Color` 取指定颜色。两者都经[实例配色设施](../../../../architecture/systems/theming/instance-surface-contrast.md)（`InstanceSurface`）按当前设计语言的 `SolidLabel` 规则求出底色和文字色，分别写入 `ColorBackground` 与 `ColorForeground`；框架默认规则为白色系优先，Yellow、Lime、Gold 等色阶中找不到能让白字达到 4.5∶1 的颜色时使用深色文字。未指定颜色时两者回到 `ToolTipBackground` 与 `ToolTipColor` Token。FloatButton 的 `TooltipColor` 经 `ToolTip.Color` 走同一路径。ToolTip 自身或宿主上的 `PresetColor`、`Color` 变化时立即重新求值，ToolTip 自身的值优先。应用设置 `Background` 时文字按 `SolidLabel` 求值，计算文字正是显式设置的 `ToolTipColor` 时保留。

## 9. 资源、性能与 AOT 边界

模板使用强类型 `TemplateBinding`。游离弹层在运行时创建，使用固定属性标识绑定动效和阴影，按会话更新宿主相关配置。
边框缓存释放复用 `Popup` 已声明裁剪依赖的固定成员访问路径。颜色拟合沿用 `InstanceSurface` 的主题订阅，不为无配色的提示建立跟踪器。
动效原点和播放生命周期遵守[共享弹层接入契约](../../../../architecture/systems/motion/popup-motion.md)。

## 10. 维护不变量

- 宿主请求、提示实例和物理弹层各有独立寿命。内容缺失或宿主卸载时保留请求，替换提示时禁止改写用户提供的实例内容。
- `ToolTipClosing` 只通知已经显示的提示。普通内容更新不重复触发开关事件。
- Semantic Part 契约：descriptor 字段、selector class、route、`ContractType` 与 cardinality（见
  [Tooltip Semantic Part 契约](semantic-part.md)）；marker 位于共享 `ArrowDecoratedBoxTheme.axaml`，结构性变更必须
  同步评估 `ArrowDecoratedBox` 的家庭消费者。
- TextBox 内部按钮、校验反馈、内边距或模板变化引起可用宽度变化时，应由输入控件发布度量，不能依赖宿主外框同时变化。

## 11. 测试与验证

- 纯文档改动运行 `git diff --check` 并检查相对链接。
- 打开状态调和回归：XAML 声明式 `IsOpen=True` 打开、`Tip` 晚于 `IsOpen` 就绪、宿主 detach/reattach 重开、`ToolTipOpening` 否决、attach 订阅无残留。
- 悬停服务回归使用真实输入分发验证指针事件中同步关闭窗口后仍能处理该条原始输入，并覆盖 Overlay 同窗宿主切换、
  原生 Tooltip 同时间戳跨根移动，以及待显示宿主卸载后定时器和强引用释放。
- Semantic Part 回归：descriptor 三键、`ToolTipTheme.axaml` scope 锚点、共享 `ArrowDecoratedBoxTheme.axaml` 两个 marker、生成 Style 跨嵌套 owner 命中最低 `ContractType`。
- 控件 API 或行为变更按[单元测试与验收规范](../../../../engineering/development/test-value-and-lifecycle.md)完成临时验收。
- 保持提示实例存活，关闭后卸载原宿主，通过弱引用检查宿主可回收。
- Gallery 示例或源码片段变更临时验收对应页面。
- AOT、生成器或动态数据路径变更按 Gallery NativeAOT 发布流程验证。
- `OverflowTip` 回归测试覆盖 TextBox 精确 viewport、内部 viewport 独立变化、模板重套用、第三方 TextBox fallback 和禁止外部 `PART_TextPresenter` 查询。
- 文本布局回归覆盖长文本在 `ToolTipMaxWidth` 内换行且不裁剪、`TextWrapping`/`TextTrimming` 附加属性默认值、打开期间修改即时生效，以及主题 `PART_ContentPresenter` 的换行契约。
- Tip 实例定制回归覆盖实例直接使用、实例级 placement/preset color/文本换行覆盖宿主、实例未设置时回落宿主，以及实例 `Background` 局部值保持。

组件默认由主题按样式实例创建独立定义，并直接设置 OpenMotion/CloseMotion；实际 Popup 在播放前消费值类型几何，
不向配置 owner 回传默认定义，不以条件默认值压过应用普通 Style。定义及创建模板不反向持有控件，释放约束见共享弹层契约。
