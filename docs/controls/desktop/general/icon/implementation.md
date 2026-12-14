# Icon 桌面版实现原理

本文档描述 Icon 桌面版的内部实现范围、源码职责、状态流、生命周期、资源边界和维护规则。公共设计与 API 契约见 [Icon 桌面版架构设计](overview.md)，变化记录见 [Icon Changelog](changelog.md)。涉及控件 Token 的实现应同时阅读 [Icon Token 设计](token.md)。

## 1. 实现定位

本文档覆盖 Icon 的控件实现、主题接入、状态同步和 Gallery 可见维护边界。具体属性注册、默认值、绘制细节和 AXAML selector 仍应直接阅读源码；本文只记录维护者必须理解的稳定结构和不变量。

## 2. 源码文件结构

主要源码文件：

- `src/AtomUI.Core/Controls/Icon/Icon.cs`（图标基类、画刷槽和绘制状态）

- `src/AtomUI.Controls/Icon/IconFuncTemplate.cs`
- `src/AtomUI.Controls/Icon/IconPresenter.cs`
- `src/AtomUI.Controls/Icon/IconTemplate.cs`
- `src/AtomUI.Controls/Icon/IconTemplatePresenter.cs`
- `src/AtomUI.Controls/Icon/IconToken.cs`
- `src/AtomUI.Controls/Icon/Themes/IconPresenterTheme.axaml`
- `src/AtomUI.Controls/Icon/Themes/IconTheme.axaml`
- `src/AtomUI.Controls/Icon/Themes/PathIconTheme.axaml`

职责边界：

- 控件主文件保留 public/protected API、Avalonia 属性注册、事件和主要生命周期入口。
- Theme 文件负责静态视觉结构、template part、selector 和资源绑定。
- Token 文件只提供组件视觉变量，不保存实例状态。
- Gallery 文件只展示用法和示例，不作为运行时逻辑 owner。

## 3. 核心类职责

- `IconFuncTemplate`：控件核心或内部协作类型，维护 public surface 与主题可观察行为。
- `IconPresenter`：模板协作类型，承载内容展示、宿主或视觉边界。
- `IconTemplate`：控件核心或内部协作类型，维护 public surface 与主题可观察行为。
- `IconTemplatePresenter`：模板协作类型，承载内容展示、宿主或视觉边界。
- `IconToken`：控件 Token scope，负责从全局 token 派生控件语义变量。

核心协作规则：

- 控件实例是 public API 和运行时状态 owner。
- Template part 是视觉协作对象，生命周期必须受 `OnApplyTemplate` 或模板加载流程管理。
- 数据对象、选项对象、任务对象或节点对象只保存业务数据，不应反向持有不可释放的视觉对象。
- 弹层、窗口、计时器、异步 loader 和全局管理器必须有明确关闭、解绑或释放路径。

## 4. 状态与数据流

Icon 的状态流遵循下面路径：

```text
Public API / ItemsSource / Command / Event
  -> 控件实例状态
  -> internal state / effective state / pseudo-class
  -> template part property / AXAML selector
  -> renderer / popup / adorner / Gallery observable behavior
```

源码中的状态入口按以下语义维护：

- 内容与数据：`Icon`、`IconBrush`、`IconTemplate`。
- `IconPresenter` 在接收图标时绑定宽高和画刷，首次进入视觉树时保留这些绑定，避免图标短暂回到自己的主题尺寸和颜色。离开视觉树时释放绑定，重新挂载时按当前图标和宿主状态恢复。
- `IconPresenter` 为同一图标的五个画刷属性共用一个 `IconBrush` 观察源。每个目标属性仍独立接受本地覆盖，清除覆盖后重新读取宿主画刷。
- 替换或清空图标时，`IconPresenter` 和 `IconTemplatePresenter` 释放旧实例的绑定，从逻辑树和视觉树移除旧图标。仅当旧图标的模板父级与呈现器相同时才解除该引用，避免调用方保留旧图标时连带保留整个宿主。
- 单色宿主投影：`IconPresenter` 和 `IconTemplatePresenter` 在承载 AtomUI `Icon` 时，将 `IconBrush` 以 Template 优先级同步到 `StrokeBrush`、`FillBrush`、`SecondaryStrokeBrush`、`SecondaryFillBrush` 和 `FallbackBrush`。承载普通 Avalonia `PathIcon` 时，同步到 `PathIcon.Foreground`。

维护要求：

- 外部设置的 Avalonia 属性必须在模板应用前后保持一致。
- `IconBrush` 的单色投影不得只覆盖主画刷槽位；IconPark 等多画刷图标在宿主控件中必须能随宿主 `Foreground` 的 hover、pressed、disabled 状态完整同步。调用方在图标实例上设置的本地画刷值仍按 Avalonia 优先级高于 Template 投影。
- 集合、选择、展开、过滤、分页、上传任务或异步 loader 必须能处理 reset、replace 和 clear。
- 伪类和 internal state 必须从单一 owner 推导，避免双向同步导致循环更新。
- overview.md 的 API 契约说明应与源码实际状态流一致。

## 5. 生命周期与模板接入

生命周期规则：

- 构造阶段只注册必要状态，不依赖 template part。
- 模板应用时获取 part、建立事件订阅和绑定，并先释放旧 part 订阅。
- 控件卸载、弹层关闭、窗口关闭、集合替换或 container recycle 时释放事件订阅和资源宿主。
- DynamicResource、TokenResourceBinder 或 C# binding 必须有明确 owner 和释放点。
- Browser 和 Desktop 宿主下的主题加载顺序不得影响 public API 语义。

稳定 template part 接入点：

- 当前没有显式 template part；维护时仍需检查 ControlTheme key、资源 key 和继承模板契约。
- `Icon` 的 ControlTheme 不设置 `Template`，`Icon` 自身没有视觉子节点。尺寸来自 `Width`/`Height`（默认由 Token 设置），
  背景由 `Icon.Render` 绘制，并保持去掉模板前的输出：先按 `Bounds` 填充一次，图形之后再按自身局部矩形覆盖一次（原模板 `Border` 的效果，
  非透明背景会盖住图形）。这一绘制顺序是既有视觉，性能改动不得改变；是否修正应作为独立的视觉变更评审。
  命中测试由 `ICustomHitTest` 覆盖整个 Icon，指针事件的 Source 是 Icon 本身。
  不要为 Icon 重新加入只复刻这些职责的模板节点：每个可见 Icon 都会为它支付模板实例化、TemplateBinding 和一次额外布局的成本。

## 6. 交互与事件处理

Icon 的交互事件应从输入源收敛到控件级语义事件：

- Pointer、keyboard、focus 和 command 事件不应绕过 Avalonia 基础控件语义。
- 没有弹层职责的路径不应引入额外 popup 或全局输入捕获。
- 非集合控件不应通过隐藏集合状态模拟业务数据。
- 值提交或命令触发必须保持继承控件的事件顺序。

当前没有抽取到控件专属 public 事件；交互语义主要通过继承事件、命令、属性变化和 Gallery 可观察行为体现。

## 7. 内部算法与关键流程

基类初始化和属性变更按相同的 `IconBrushType` 槽位投影画刷与 Pen；主描边与 fallback 是独立槽位。
派生类通过元数据提供的默认画刷也必须在首次初始化生效，不能依赖后续属性变更补齐。
`DrawPens` 是 protected 派生契约，修改其创建时机或集合形态须独立评审兼容性。

维护者需要重点关注以下流程：

- API 默认值到 effective state 的归一。
- Template part 重新应用时的状态回放。
- 主题资源、Token 和 SharedToken 计算后的视觉更新。
- 内容、命令和视觉状态在模板节点之间的同步。
- 状态变化时避免创建不必要的视觉对象、订阅或动画对象。

`LoadingAnimation=Spin/Pulse` 使用 Icon 对应 `CompositionVisual` 的无限旋转动画。Icon 只在已加载、动画已配置且有效可见时启动；自身或 Visual 祖先不可见时停止动画并把 rotation 复位，重新可见时按当前 duration 和 bounds 重建动画。可见性订阅与 Compositor target 必须在 unload 和 detach 时释放。

可见性跟踪只在 Icon 已加载、自身 `IsVisible` 为 true 且配置了加载动画时建立，并且只订阅 Visual 祖先；Icon 自身的 `IsVisible` 变化由 `OnPropertyChanged` 重新配置。
Avalonia 在 `OnPropertyChanged` 中先刷新子树的 `IsEffectivelyVisible`，再触发实例 `PropertyChanged`，因此这里读取到的有效可见性已经是新值。
这样，模板中默认隐藏的加载图标（例如 Button 的 `PART_LoadingIcon`）在显示之前不会向祖先链挂订阅。
从未启动过旋转的 Icon 不执行停止和复位，避免每个静态 Icon 在加载和 detach 时都触发一次 Composition 属性更新。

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
- 未配置 loading animation 的普通 Icon 不建立有效可见性跟踪；隐藏祖先下的 loading Icon 不保留 Compositor 无限动画。
- 大集合控件必须保证 container recycle 后不会泄漏旧 item 状态。

## 9. 维护不变量

维护 Icon 时不得破坏：

- Public API、默认值、事件顺序和 Gallery 可观察行为。
- Template part 名称、ControlTheme key、伪类和资源 key。
- 旧 template part、事件订阅、Popup/Flyout/Window host 和 collection view 的释放路径。
- Light/Dark、Browser/Desktop 和不同 SizeType 下的主题一致性。
- 控件文档、源码 public surface、Token 类型或生成数据与源码契约的一致性。

## 10. 测试与验证

推荐验证：

- 纯文档改动运行 `git diff --check` 并检查相对链接。
- 控件 API 或行为变更按[单元测试与验收规范](../../../../engineering/development/test-value-and-lifecycle.md)完成临时验收。
- DataGrid 数据内核变更运行 `tests/AtomUI.Desktop.Controls.DataGrid.Tests`。受影响的 DataGrid 控件行为按场景临时验收。
- Gallery 示例或源码片段变更临时验收对应页面。
- AOT、生成器或动态数据路径变更按 Gallery NativeAOT 发布流程验证。
