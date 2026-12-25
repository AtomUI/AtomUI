# Window 桌面版实现原理

本文档描述 Window 桌面版的内部实现范围、源码职责、状态流、生命周期、资源边界和维护规则。公共设计与 API 契约见 [Window 桌面版架构设计](overview.md)，Window 与标题栏的对齐协作见 [WindowTitleBar 实现原理](../window-title-bar/implementation.md)，caption button 的能力与呈现模型见 [WindowTitleBar Caption Button 配置设计](../window-title-bar/caption-button-configuration-design.md)，全屏状态下的标题栏呈现见 [Window 全屏标题栏设计](full-screen-title-bar-design.md)，变化记录见 [Window Changelog](changelog.md)。涉及控件 Token 的实现应同时阅读 [Window Token 设计](token.md)。

## 1. 实现定位

本文档覆盖 Window 的控件实现、主题接入、状态同步和 Gallery 可见维护边界。具体属性注册、默认值、绘制细节和 AXAML selector 仍应直接阅读源码；本文只记录维护者必须理解的稳定结构和不变量。

## 2. 源码文件结构

主要源码文件：

- `src/AtomUI.Desktop.Controls/Window/Chrome/WindowChromeManager.cs`
- `src/AtomUI.Desktop.Controls/Window/Chrome/AbstractLinuxWindowChromeManager.cs`
- `src/AtomUI.Desktop.Controls/Window/Chrome/GenericLinuxWindowChromeManager.cs`
- `src/AtomUI.Desktop.Controls/Window/Chrome/X11WindowChromeManager.cs`
- `src/AtomUI.Desktop.Controls/Window/Chrome/WaylandWindowChromeManager.cs`
- `src/AtomUI.Desktop.Controls/Window/Chrome/WindowsWindowChromeManager.cs`
- `src/AtomUI.Desktop.Controls/Window/Chrome/MacOSWindowChromeManager.cs`
- `src/AtomUI.Desktop.Controls/Window/MacStandardWindowButtons.cs`
- `src/AtomUI.Controls/MediaQuery/MediaBreakPointIndicator.cs`
- `src/AtomUI.Desktop.Controls/Window/ReactiveWindow.cs`
- `src/AtomUI.Desktop.Controls/Window/FullScreenTitleBarMode.cs`
- `src/AtomUI.Desktop.Controls/Window/Themes/FullScreenTitleBarHostTheme.axaml`
- `src/AtomUI.Desktop.Controls/Window/Themes/WindowChromeLayerTheme.axaml`
- `src/AtomUI.Desktop.Controls/Window/Themes/WindowDrawnDecorationsTheme.axaml`
- `src/AtomUI.Desktop.Controls/Window/Themes/WindowResizerTheme.axaml`
- `src/AtomUI.Desktop.Controls/Window/Themes/WindowTheme.axaml`
- `src/AtomUI.Desktop.Controls/Window/Themes/WindowTheme.cs`
- `src/AtomUI.Desktop.Controls/Window/Utils/FullScreenTitleBarHost.cs`
- `src/AtomUI.Desktop.Controls/Window/Utils/FullScreenTitleBarRevealController.cs`
- `src/AtomUI.Desktop.Controls/Window/Utils/WindowChromeLayer.cs`
- `src/AtomUI.Desktop.Controls/Window/Utils/WindowDrawnDecorationsReflectionExtensions.cs`
- `src/AtomUI.Desktop.Controls/Window/Utils/WindowResizer.cs`
- `src/AtomUI.Desktop.Controls/Window/Utils/WindowDecorationLayoutHost.cs`
- `src/AtomUI.Desktop.Controls/Window/Utils/WindowTitleBarShadowBackground.cs`
- `src/AtomUI.Desktop.Controls/Window/Utils/WindowVisualLayerClip.cs`
- `src/AtomUI.Desktop.Controls/Window/Window.cs`
- `src/AtomUI.Desktop.Controls/Window/Window.ContentCache.cs`
- `src/AtomUI.Desktop.Controls/Window/Window.FullScreenTitleBar.cs`
- `src/AtomUI.Desktop.Controls/Window/WindowContentBackdrop.cs`
- `src/AtomUI.Desktop.Controls/Window/WindowToken.cs`
- `src/AtomUI.Native/WindowExtensions.cs`
- `src/AtomUI.Native/NativeFullScreenChrome.cs`
- `src/AtomUI.Native/MacOS/WindowUtils.FullScreenChrome.MacOS.cs`
- `src/AtomUI.Native/Linux/WaylandWindowReflectionExtensions.cs`
- `src/AtomUI.Native/Linux/WaylandWindowUtils.cs`
- `src/AtomUI.Native/Linux/WaylandInitialScaling.cs`
- `src/AtomUI.Native/Linux/WindowUtils.Linux.cs`

职责边界：

- 控件主文件保留 public/protected API、Avalonia 属性注册、事件和主要生命周期入口。
- `Window/Chrome` 只承载平台 chrome manager：选择后端、订阅 Window/PlatformImpl 事件、合并 frame geometry 更新，并把 X11、Wayland、Windows 的原生能力投影为 Window 内部状态。
- `Window/Utils` 承载 Window 模板内部视觉 helper 和 Desktop drawn decorations 反射边界，例如 visible frame clip、managed resize grip、全屏标题栏宿主及其显隐状态机与 `DynamicDependency` 标注；这些类型是 internal 协作对象，不是用户 API。
- `AtomUI.Native` 只执行已经确定后端之后的底层平台调用，例如 XCB input region、Xlib geometry、Wayland `wl_surface.set_input_region`。X11 shadow 输入区订阅策略和 resize band 仍属于 `X11WindowChromeManager`，不下沉到 Native。
- Theme 文件负责静态视觉结构、template part、selector 和资源绑定。
- 三套窗口模板都把 `MediaBreakPointIndicator` 放在全局查询面板的第一项。面板把同一可用宽度交给指示器，指示器在测量时按主题快照的 Screen 最小值与最大值计算断点。主题资源变化后即使宽度不变也重新测量。保留面板的 `Container.Name` 与 `Container.Sizing` 供应用查询，窗口主题本身不注入全树查询。
- Token 文件只提供组件视觉变量，不保存实例状态。
- Gallery 文件只展示用法和示例，不作为运行时逻辑 owner。

## 3. 核心类职责

- `Window`：public 窗口控件，持有 public API、主题上下文、平台状态投影、标题栏连接、template part 接入和显示生命周期；定义完整的 title-bar host projection，为每个标题栏连接创建可释放 lease，并发布 CSD 内容区使用的 effective frame margin。
- `ReactiveWindow<TViewModel>`：public ReactiveUI 窗口基类，维护 `ViewModel` / `DataContext` 同步和 AOT 友好的 view activation。
- `MacStandardWindowButtons`：public macOS 标准窗口按钮布局附加能力，封装 spacing、offset 和按钮布局入口。
- `WindowChromeManager` / `IWindowChromeManager`：按平台创建 chrome manager，并定义 Window 与平台能力之间的内部协作接口。
- `AbstractLinuxWindowChromeManager`：Linux 后端的抽象共享 manager，负责 X11/Wayland/Generic 后端识别、CSD 状态同步、frame geometry 更新合并、title-bar height hint 和 visible frame border 更新。
- `GenericLinuxWindowChromeManager`：Linux generic fallback manager，承接无法确定为 X11 或 Wayland 的后端并复用共享 Linux chrome 行为。
- `X11WindowChromeManager`：X11 专属 manager，负责 map 前初始 geometry、`_GTK_FRAME_EXTENTS`、shadow input region 订阅策略和 10 DIP resize band 保留。
- `WaylandWindowChromeManager`：Wayland 专属 manager，负责 shadow extents 归一、managed resize grip 接管和 input region 矩形计算。
- `WindowsWindowChromeManager`：Windows 专属 manager，负责 Windows CSD frame dark mode 与可见 frame border 策略；首次显示前挂载 `AtomUI.Native` 的 `WindowsBackgroundHook`，窗口关闭时释放。该 hook 在 live resize 期间不做 GDI 背景填充（见 [AtomUI.Native Windows 文档](../../../../modules/native/windows.md) 第 5 节）。
- `FullScreenTitleBarHost`：internal 模板协作层，是全屏标题栏的表面；承载 FullScreen slot 与自定义全屏内容，向状态机提供 keep zone 几何，执行进出动效并报告实测高度。它不持有 open state，不解析模式。
- `WindowChromeLayer`：internal，`AtomUI.Desktop.Controls`，全局层级阶梯的 T6（`int.MaxValue - 600`）；透明 Panel、自身不参与命中，由 Window 在模板应用时经 `LayerLadder` 注入 `PART_VisualLayerManager`；模板重套用和窗口关闭时被释放（表面宿主清空，标题栏宿主离开该层），由于 Avalonia 的 `VisualLayerManager` 没有移除层的 API，清空的层随旧模板的 `VisualLayerManager` 一起丢弃，不新增反射。`WindowChromeLayerTheme.axaml` 把父 `VisualLayerManager` 的 `Padding`（`OffScreenMargin`）投影为层的 `Margin`，使表面保持迁移前的窗口位置。层内是一个表面宿主（`LayerLadder.IsSurfaceHost` 的嵌套 `VisualLayerManager`，只启用 `AdornerLayer`），其 Child 是 `FullScreenTitleBarHost`，因此标题栏按钮的焦点描边与 Badge 画在 chrome 层自己的装饰层中。Window 取得 `PART_VisualLayerManager` 时也会确保共享 `AdornerLayer` 处于 T2 号码。层归属见 [视觉层规范](../../../../architecture/systems/rendering/visual-layers.md)。
- `FullScreenTitleBarRevealController`：internal 显隐状态机，只在 effective mode 为 `AutoHide` 时运行；输入为 pointer、focus、hold lease、显式请求、抑制条件和时钟，输出 open state 请求，不依赖 Visual 与平台 API。
- `WindowResizer`：internal 模板协作控件，使用 `GripThickness` 和 `BeginResizeDrag` 提供 managed resize grip。
- `WindowVisualLayerClip`：internal visible frame 裁剪 helper，是完整 layer surface 排除 `FrameShadowThickness` 后的共享计算入口。
- `WindowDecorationLayoutHost`：internal drawn decorations 层的布局根，把装饰层的测量限制在窗口客户区内，避免装饰层撑大窗口。
- `WindowTitleBarShadowBackground`：internal drawn decorations 标题栏背景绘制 helper，按 visible frame 和圆角裁剪 Linux 标题栏背景。
- `WindowDrawnDecorationsReflectionExtensions`：Desktop Window 内部反射边界，集中访问 Avalonia drawn decorations、drawn title-bar height、frame geometry 和 resize grip layer；不发现或返回 Dialog/Drawer 业务 host。
- `WindowTheme`：ControlTheme 类型入口，连接主题资源和控件类型。
- `WindowToken`：控件 Token scope，负责从全局 token 派生控件语义变量。

核心协作规则：

- 控件实例是 public API 和运行时状态 owner。
- Template part 是视觉协作对象，生命周期必须受 `OnApplyTemplate` 或模板加载流程管理。
- 数据对象、选项对象、任务对象或节点对象只保存业务数据，不应反向持有不可释放的视觉对象。
- 弹层、窗口、计时器、异步 loader 和全局管理器必须有明确关闭、解绑或释放路径。

## 4. 状态与数据流

Window 的状态流遵循下面路径：

```text
Public API / ItemsSource / Command / Event
  -> 控件实例状态
  -> internal state / effective state / pseudo-class
  -> template part property / AXAML selector
  -> renderer / popup / adorner / Gallery observable behavior
```

源码中的状态入口按以下语义维护：

- 内容与数据：`ContentFrameBackground`、`ContentFrameLayer`、`ContentFrameLayerOpacity`、`ContentFrameLayerTemplate`、`IsTitleBarVisible`、`LogoTemplate`、`LeftAddOn`、`LeftAddOnTemplate`、`RightAddOn`、`RightAddOnTemplate`、`TitleBarFrameBackground`、`TitleBarFrameLayer`、`TitleBarFrameLayerOpacity`、`TitleBarFrameLayerTemplate` 等。
- 选择与集合：`ViewModel`。
- 交互与状态：`IsMinimizeCaptionButtonVisible`、`IsMaximizeCaptionButtonVisible`、`IsCloseCaptionButtonVisible`、`IsFullScreenCaptionButtonVisible`、`IsPinCaptionButtonVisible`、`IsMoveEnabled`。
- 弹层与窗口：`WindowFrameLayer`、`WindowFrameLayerOpacity`。
- 全屏标题栏：`FullScreenTitleBarMode`、`IsFullScreenTitleBarOpen`、`FullScreenTitleBar`、`FullScreenTitleBarTemplate`、`FullScreenTitleBarMouseEnterDelay`、`FullScreenTitleBarMouseLeaveDelay`。
- 其他稳定入口：`Logo`、`LogoVisibility`、`IsTitleVisible`、`MediaBreakPoint`、`OsType`、`OsVersion`。

维护要求：

- 外部设置的 Avalonia 属性必须在模板应用前后保持一致。
- 集合、选择、展开、过滤、分页、上传任务或异步 loader 必须能处理 reset、replace 和 clear。
- 伪类和 internal state 必须从单一 owner 推导，避免双向同步导致循环更新。
- overview.md 的 API 契约说明应与源码实际状态流一致。
- `TitleBarFrameLayer` 的数据流终点是标题栏背景/装饰层；它不作为普通 Avalonia 交互控件入口。默认标题栏按钮、菜单、搜索框等由 `LeftAddOn` 或 `RightAddOn` 通过 `WindowTitleBar` 承载。
- Window 是 caption capability、WindowState、Topmost、全屏恢复状态和窗口操作的 owner。五个 caption visibility 属性只作为 requested presentation 单向投影给 `WindowTitleBar`，不写回能力属性；Window 创建强类型 host projection lease，但不持有任意内容区标题栏的生命周期；`CaptionButtonGroup` 不持有 Window 引用或第二套窗口状态。

## 5. 生命周期与模板接入

生命周期规则：

- 构造阶段只注册必要状态，不依赖 template part。
- 模板应用时获取 part、建立事件订阅和绑定，并先释放旧 part 订阅。
- 控件卸载、弹层关闭、窗口关闭、集合替换或 container recycle 时释放事件订阅和资源宿主。
- DynamicResource、TokenResourceBinder 或 C# binding 必须有明确 owner 和释放点。
- Browser 和 Desktop 宿主下的主题加载顺序不得影响 public API 语义。

### 5.1 TitleBar 宿主投影生命周期

Window 对标题栏的协作拆成两条独立路径：

1. 通用 host projection：Window 定义 caption requested visibility、窗口能力、WindowState、active state、Topmost、平台/CSD 输入、native chrome metrics、CaptionButtonCommand 和 effective Logo 通知的强类型集合，并把标题栏双击与拖动 pointer 订阅纳入同一个 `IDisposable` lease。
2. 默认内容配置：`NotifyConfigureTitleBar` 只投影 Title、IsTitleVisible、Logo、TitleAlignment、LeftAddOn、RightAddOn、`TitleBarFrameBackground` 及其模板，服务 Window 模板创建的默认或派生标题栏。`TitleBarFrameBackground` 使用 `BindingPriority.Template` 投影到默认标题栏的 `Background`，值为 `null` 时释放投影，让 ControlTheme 的主题默认背景重新生效。Linux CSD 例外：默认标题栏保持 `Transparent`，背景由 overlay 中的 `WindowTitleBarShadowBackground` 按 frame 裁剪绘制，避免不透明标题栏盖住该绘制层。

每个 `WindowTitleBar` 按自己的 logical attach/detach 生命周期持有 host projection lease。同一 Window 中多个标题栏分别持有独立 lease；标题栏从 Window A 移到 Window B 时，必须先释放 A 的 lease，再从 B 创建新 lease。默认标题栏在 `OnApplyTemplate` 中无条件提前连接宿主，随后进入逻辑树时命中幂等路径；派生类覆盖 `NotifyConfigureTitleBar` 不能跳过通用宿主连接。

所有连接到 Window 的标题栏都通过各自 lease 获得 pointer 拖动、双击最大化、caption 状态和命令。只有默认标题栏额外注册 `SizeChanged` 并参与标题栏高度提示、Windows CSD 最小高度和唯一 CSD geometry owner 生命周期。

Window 自身解析显式 Logo、`Icon` 与主窗口 Logo/Icon 的回退链。子 Window 打开前只解析主窗口当前值，不持有订阅；`OnOpened` 重新解析，且只有在窗口已打开并使用主窗口回退时才订阅主窗口 `Logo`、`LogoTemplate` 和 `Icon`。本地显式值或本地 `Icon` 接管时立即释放，`OnClosed` 也无条件释放。默认和自定义 `WindowTitleBar` 再以自身显式值优先、宿主 effective 值兜底的方式形成各自模板输入。

### 5.2 全屏标题栏接入

Window 是全屏标题栏模式、内容来源、open state 和内容区占位的唯一 owner，实现集中在 `Window.FullScreenTitleBar.cs`：

1. `WindowState`、`FullScreenTitleBarMode`、`FullScreenTitleBar`、`FullScreenTitleBarTemplate`、`IsTitleBarVisible` 或平台路径变化时，Window 重新解析 content source 与 effective mode。
2. Window 仲裁两个 title-bar slot。默认标题栏迁移始终先清空源 slot，待实例脱离源 presenter 后再写入目标 slot；同一实例不会同时出现在 Normal slot 与 FullScreen slot。
3. effective mode 为 `AutoHide` 时启动 `FullScreenTitleBarRevealController`，否则停止状态机并取消计时器。`IsFullScreenTitleBarOpen` 通过 coercion 强制为 effective mode 允许的取值。
4. 平台 chrome manager 在全屏期间发布 native chrome extent、native control inset 与 persistent native inset。Windows 与 Linux manager 发布零。macOS manager 通过 `AtomUI.Native` 跟踪承载原生标题条的系统窗口：该窗口经原生窗口按钮所属窗口这一公开关系定位，其移动通知给出连续变化的位置。`AtomUI.Native` 同时负责 title-strip fusion：按视图与图层的结构识别原生标题条的背景视图和下沿阴影图层，识别成立时隐藏它们并把原生窗口按钮按表面高度垂直居中，系统每次重新呈现后重新下发按钮布局，退出全屏时恢复。Window 把表面顶边定位在 extent 与 persistent inset 的较大值处，把 native control inset 投影为默认标题栏的 native chrome inset 或自定义内容的内边距，并在 extent 大于 persistent inset 期间向状态机提供 native chrome hold。
5. `Docked` 下 Window 把 persistent native inset 与宿主实测高度之和发布为 Dock inset，不使用实时 extent，内容区不随平台动效重排。Dock inset 的去向为：CSD 模板并入 `EffectiveContentFrameMargin` 的 Top 分量，非 CSD 模板的内容根消费同一投影。
6. 逻辑祖先链包含全屏标题栏宿主的 AtomUI `Popup` 在打开时向 Window 取得 hold lease，关闭时释放；Window 以计数管理并转交状态机。

`IWindowChromeManager.SupportsFullScreen` 决定 `IsFullScreenSupported`，在打开窗口和 `Owner` 变化时重新计算，并像置顶能力一样投影到标题栏与 caption button group。`OnPropertyChanged` 在处理任何其他状态之前拒绝平台不支持的全屏请求：把 `WindowState` 复位到旧值并直接返回，因此全屏标题栏、全屏前状态记录和 macOS 按钮布局都不会观察到被拒绝的值。

全屏行为只由 `WindowState` 属性变化驱动。X11 窗口管理器、Wayland 合成器和 AppKit 都可能异步确认、拒绝或主动发起全屏转换，Window 不在请求发出时预先切换 slot 或启动状态机。Wayland 的装饰模式在运行期变化会切换 CSD 状态和模板，全屏期间发生时按模板重套用处理，默认标题栏留在 FullScreen slot。

全屏期间 `NativeChromeInsets` 由全屏标题栏写入（默认内容下等于 native control inset），macOS 的普通状态按钮布局 `ConfigureMacOsWindow` 在全屏期间直接返回，退出全屏后重新计算并接管。`WindowTitleBarLayoutPanel` 不再按 WindowState 清零 native chrome inset，平台差异完全由 Window 发布的值表达。

模板重套用时 Window 先释放旧宿主的订阅，再向新宿主回放 effective mode、slot 内容、open state 与 Dock inset。默认标题栏位于 FullScreen slot 期间保持宿主投影 lease，但暂停标题栏高度提示和 CSD chrome 几何协作。完整模型见 [Window 全屏标题栏设计](full-screen-title-bar-design.md)。

稳定 template part 接入点：

- `PART_ContentPresenter`：展示用户内容、文本、图标或模板化数据。
- `PART_FullScreenTitleBarHost`：全屏标题栏表面，在三个模板中声明于 `PART_VisualLayerManager` 内容根内、窗口内容之上、`PART_ContentCacheHost` 之外；Window 在 `OnApplyTemplate` 中把它迁入 `WindowChromeLayer`（T6）内的表面宿主，模板解除与窗口关闭时释放。
- `PART_OverlayWrapper`：稳定模板协作入口，重命名前必须同步主题和实现。
- `PART_RootLayout`：承载根视觉、边框、背景或尺寸基线。
- `PART_Surface`：全屏标题栏宿主内的表面节点，承载覆盖模式阴影与进出动效。
- `PART_TitleBar`：稳定模板协作入口，重命名前必须同步主题和实现。
- `PART_TitleBarPresenter`：展示用户内容、文本、图标或模板化数据。
- `PART_TransparencyFallback`：稳定模板协作入口，重命名前必须同步主题和实现。
- `PART_UnderlayWrapper`：稳定模板协作入口，重命名前必须同步主题和实现。
- `PART_VisualLayerManager`：稳定模板协作入口，重命名前必须同步主题和实现。
- `PART_WindowFrame`：承载根视觉、边框、背景或尺寸基线。
- `PART_WindowResizer`：稳定模板协作入口，重命名前必须同步主题和实现。

### 5.3 macOS 普通窗口缩放

普通扩展标题栏以实际高度更新 `ExtendClientAreaTitleBarHeightHint`。Avalonia 12.2.2 的
[macOS 实现](https://github.com/AvaloniaUI/Avalonia/blob/12.2.2/native/Avalonia.Native/src/OSX/AutoFitContentView.mm#L71-L114)
用该值布局标题栏材质和下划线。AtomUI 在高度变化时按实际按钮高度计算垂直中心。标题栏高度从 40 变为 41 DIP 时，
中心须从 20 移至 20.5 DIP，在 2× 屏上相差一个像素。

AppKit 可以在客户区尺寸变化之后再次排列按钮，例如应用切换系统标题时。窗口观察三个按钮的原生变化并合并失效标记。
平台属性写入返回后、原生尺寸通知绘制前，`FlushMacOsWindowButtonLayout` 只处理已失效的布局。缺少原生缩放 Hook 时由
`HandleResized` 处理尺寸变化。独立发生的原生变化由合并的 Render 回调处理。窗口隐藏、全屏或关闭时停止观察。

`MacStandardWindowButtons.Spacing` 和 `OffsetX` 的有效值变化会触发同一轮配置。清除本地值后重新读取主题值。
普通窗口与显式调用 `SetStandardWindowButtonsLayout` 共用定位逻辑和重入保护。窗口逐颗核对目标位置，按实际按钮右边界更新
`NativeChromeInsets`。系统隐藏按钮时跳过定位。显式调用不改写附加属性，下次窗口重新配置时仍使用属性值。
全屏期间按钮间距由 AppKit 管理。只有系统标题条满足[融合条件](full-screen-title-bar-design.md)时才按 `OffsetX` 调整整组位置。
采用堆叠呈现时保持系统标题条原样，退出全屏后应用最新的间距和偏移。

`MacOSWindowChromeManager` 在窗口打开时挂接 [原生缩放 Hook](../../../../modules/native/macos.md#6-macoswindowresizehook)，
在缩放期间保持上一帧的像素比例，并在显示器缩放比例变化时更新绘制层。原生拖动由 AppKit 的开始和结束通知界定。
拖动期间，窗口管理器为已识别的 Metal 绘制层申请调度会话。所有方向共用 AppKit 的显示时机。
尺寸通知同步按钮，已有的图层失效由 AppKit 合并。鼠标按住不动时，合成器仍可请求更新。
松手或取消后恢复常规后台调度。
辅助功能和程序设置尺寸可能没有这对通知。此时仅在最后一次尺寸通知后保留绘制层设置 100 毫秒，等待已提交的画面显示。
窗口布局、按钮定位和重绘都立即执行。隐藏或进入全屏时取消临时设置，关闭时停止计时器并释放 Hook。

复测时同时记录原生按钮、标题字形和正文参照物相对窗口边缘的位置。仅检查 `Bounds` 或 AX 坐标不能发现旧画面在呈现时被拉伸。
居中标题应随可用宽度移动，字形比例应保持稳定。快速拖动左边或上边时，还要按屏幕坐标逐帧检查右边或底边。

## 6. 交互与事件处理

Window 的交互事件应从输入源收敛到控件级语义事件：

- Pointer、keyboard、focus 和 command 事件不应绕过 Avalonia 基础控件语义。
- 弹层、窗口或 overlay 类路径必须稳定处理打开、关闭、取消、重复打开和宿主失活。
- 非集合控件不应通过隐藏集合状态模拟业务数据。
- 值提交或命令触发必须保持继承控件的事件顺序。

当前没有抽取到控件专属 public 事件；交互语义主要通过继承事件、命令、属性变化和 Gallery 可观察行为体现。

标题栏双击与最大化按钮复用 Window 的 `ToggleMaximize` 操作入口；双击额外遵守 `CanResize`。最小化、最大化和恢复只修改 Avalonia `WindowState`，由当前平台窗口实现执行实际状态转换。Window 不为 caption 操作直接调用 Win32、AppKit、X11 或 Wayland API，也不使用 managed 缩放动画模拟系统窗口动画。

### 6.1 标题栏背景层、TitleBar 与 CSD 命中模型

Window 的标题栏存在两套输入模型，维护时必须同时成立：

- 非 CSD 自绘模板使用普通 Avalonia hit test。`TitleBarFrameLayer` 是默认 `TitleBar` 下方的背景/装饰层，不应承担用户输入。
- Avalonia `WindowDrawnDecorations` CSD 模板使用 `WindowDecorationProperties.ElementRole` 参与平台 chrome hit test。`ElementRole="TitleBar"` 表示拖拽区域；`TitleBarFrameLayer` 属于背景/装饰语义，可以随 `PART_TitleBar` 进入该 role。
- CSD 路径中承载默认 `WindowTitleBar` 的 `PART_TitleBarPresenter` 使用 `ElementRole="User"` 或等价 client input 语义；默认标题栏的按钮、菜单、输入框通过 `LeftAddOn` 或 `RightAddOn` 进入该路径。
- CSD 且 `IsTitleBarVisible=false` 时保持 `WindowDecorations.Full`；`WindowDrawnDecorationsTheme` 用 `HasTitleBar && IsTitleBarVisible` 隐藏 `PART_TitleBar`、shadow 和 `PART_TitleBarPresenter`，不能通过 `BorderOnly` 删除平台状态转换所需的完整窗口装饰能力。
- Avalonia 的 `WindowDecorationMargin.Top` 同时包含 drawn title-bar、frame 和 shadow。Window 因此发布 `EffectiveContentFrameMargin`：标题栏可见或非 CSD 时直接等于 `WindowDecorationMargin`；CSD 且标题栏隐藏时只从 Top 扣除实际 `WindowDrawnDecorations.TitleBarHeight`，并把结果下限限制为 `0`，Left、Right、Bottom 保持不变。drawn title-bar height 尚不可用、非有限或不大于 `0` 时保持原 margin，不能猜测 Token 高度或修改平台 title-bar hint。
- `EffectiveContentFrameMargin` 在 `WindowDecorationMargin`、`IsTitleBarVisible`、`IsCsdEnabled` 变化时重算，并在 `OnOpened` 后补算一次，确保 Avalonia drawn decorations host 已创建。CSD 内容模板只消费该投影；平台 chrome 几何仍由原始 `WindowDecorationMargin`、title-bar height hint 和 chrome manager 管理。
- CSD 全屏时 Avalonia 隐藏 drawn decorations 的 underlay 与 overlay；`WindowDrawnDecorationsTheme` 不提供全屏 popover 内容，全屏标题栏由 Window 模板声明、运行时位于 `WindowChromeLayer` 的 `PART_FullScreenTitleBarHost` 以普通 Avalonia hit test 承载，窗口操作只经过 Window 的 caption command。
- 默认 `WindowTitleBar`、caption buttons、全屏标题栏宿主和背景/装饰层职责不能混用：caption buttons 保持自身窗口操作 role，`LeftAddOn` 和 `RightAddOn` 表达默认标题栏用户交互，`TitleBarFrameLayer` 只表达背景、遮罩或装饰视觉。
- 不允许通过捕获异常、转发单个按钮 `Click`、延迟重新命中或给特定 Demo 写特殊判断来让 `TitleBarFrameLayer` 支持交互；这会模糊背景层和标题栏交互层的职责。

目标结构按以下模型维护：

| 路径 | 背景/装饰层 | 拖拽 / 默认标题栏层 | 用户交互层 |
| --- | --- | --- | --- |
| 非 CSD `WindowTheme.axaml` | `TitleBarFrameBackground` 由默认 `WindowTitleBar` 绘制；`TitleBarFrameLayer` 仍位于默认 `WindowTitleBar` 下方，表达装饰。 | `WindowTitleBar` 负责标题、Logo、caption buttons 和空白区域拖拽。 | `LeftAddOn` 和 `RightAddOn` 内部控件负责默认标题栏的按钮、菜单、搜索框等交互。 |
| CSD `WindowDrawnDecorationsTheme.axaml` | Linux：`WindowTitleBarShadowBackground` 在 overlay 中按 frame 裁剪绘制 `TitleBarFrameBackground`；非 Linux：由 overlay 中的默认 `WindowTitleBar` 绘制。`PART_TitleBar` 可承载 `TitleBarFrameLayer`，并使用 `ElementRole="TitleBar"` 表达标题栏拖拽区域。 | 默认 `WindowTitleBar` 的展示由 overlay presenter 承载，平台 chrome role 不应吞掉该 presenter 内部交互。 | `PART_TitleBarPresenter` 承载默认 `WindowTitleBar`，使用 `ElementRole="User"`；`LeftAddOn` 和 `RightAddOn` 在此获得 client input。 |

`TitleBarFrameBackground` 通过 `Window.NotifyConfigureTitleBar` 以 `BindingPriority.Template` 投影到默认 `WindowTitleBar.Background`；属性为 `null` 时释放该投影，回落到 `WindowTitleBar` ControlTheme 的 `ColorBgContainer` 动态资源。Linux CSD 是唯一例外：标题栏固定投影为 `Transparent`，由 `WindowTitleBarShadowBackground` 继续承担按 frame 裁剪的背景绘制。不能把这条绑定下放到 ControlTheme：默认标题栏实例由 Window 创建，且 `null` 必须回退到主题值。

在 `ActualTransparencyLevel=None` 的平台（例如 Windows），drawn decorations 的 Underlay 会由不透明的 `PART_TransparencyFallback` 覆盖；因此 `TitleBarFrameLayer` 等 Underlay 视觉目前只在透明表面平台上可见，后续如需跨平台一致性应迁移到 Overlay。

实现时必须避免以下错误结构：

- 把按钮、菜单、搜索框等交互控件放入 `TitleBarFrameLayer` 或 `TitleBarFrameLayerTemplate`。
- 为了让 `TitleBarFrameLayer` 内部按钮可点，把背景/装饰层提升到 `TitleBar` 上方或改成 `ElementRole="User"`。
- 给 `TitleBarFrameLayer` 的根节点设置可绘制透明背景后尝试承载整条标题栏交互；这会抢占拖拽区域并混淆职责。
- 为了让某个按钮可点，在 code-behind 中手动转发 pointer 或 click；这会绕过 Avalonia 原生输入、焦点和命令语义。

### 6.2 Windows 10 顶边 frame 补偿

Avalonia 12 在 `WindowDecorations.Full` + `ExtendClientAreaToDecorationsHint=true` 下把客户区顶到窗口最上沿：`WM_NCCALCSIZE` 只保留左右下三边的非客户区，顶部 0 像素。Windows 11 的 DWM 会在窗口内部绘制可见边框，因此顶边正常；Windows 10 没有对应的 `DWMWA_VISIBLE_FRAME_BORDER_THICKNESS` 绘制，顶边只剩一片与标题栏同色的空白。该问题属于 Avalonia 上游行为，AtomUI 不能通过 `WM_NCCALCSIZE` 或窗口样式修改解决：

- 清除 `WS_CAPTION` 可以让 DWM 重新绘制顶边，但会关闭 Win32 的最小化/还原动画；Avalonia 已在 #21498 中恢复 `WS_CAPTION` 以保留动画。
- 保留 `WS_CAPTION` 并为顶边预留 1px 非客户区时，Win10 会绘制完整标题栏，不能只露出边框线。
- AtomUI 不拥有非客户区计算，重新引入 `WM_NCCALCSIZE` hook 会与 Avalonia 的 resize/geometry 所有权冲突。

因此 Window 采用客户区自绘补偿，契约如下：

| 项 | 约束 |
| --- | --- |
| 触发条件 | `ShouldDrawLegacyWindowsFrameBorder`：`OsType=Windows`、`IsCsdEnabled=true`、`ExtendClientAreaToDecorationsHint=true`、`WindowDecorations=Full`、`WindowState=Normal`、`OsVersion.Major>=10` 且 `Build<22000`。Win11、Linux、macOS、最大化、全屏、`BorderOnly`/`None` 和非扩展客户区均不启用。 |
| 视觉位置 | `WindowDrawnDecorationsTheme.axaml` Overlay 中的激活态和非激活态 `Border` 位于标题栏 presenter 之后，横跨整个客户区宽度，`IsHitTestVisible=false`。 |
| 厚度 | 两个 `Border` 的高度绑定 `Window.VisibleFrameBorderThickness.Top`。窗口打开、缩放或状态变化时，`WindowsWindowChromeManager` 刷新边框尺寸。 |
| 原生测量 | Windows 10 扩展客户区覆盖顶边，DWM 可见窗口与客户区的高度差为底边厚度，宽度差为左右两边之和。高度差为正且宽度差为它的两倍时，将高度差除以 `RenderScaling` 转为 DIP。测量失败或两组尺寸不一致时，回退到系统边框指标。 |
| 颜色 | `WindowToken.FrameBorderActive` / `FrameBorderInactive`（带 alpha 的深灰）。值复现 DWM 阴影纹理在顶边的合成结果：白底激活态约 `#707070`、非激活态约 `#AAAAAA`；使用 alpha 而不是固定实色，保证深色标题栏下仍按同一方式合成。 |
| 状态 | 激活态读取 `Window.IsActive`；非激活态使用 `BoolConverters.Not`。 |
| 输入 | 只补画视觉，不改变 DWM 的左右下边框、resize hit-test、标题栏拖拽或 caption button 交互。 |

维护时不得把该补偿扩展到 Win11 或非 CSD 路径，也不得为了让颜色“更黑”改成固定实色；固定实色会在深色标题栏、非激活态或自定义标题栏背景下与 DWM 侧边框产生明显色差。若上游 Avalonia 在 Win10 恢复顶边绘制，优先删除该 overlay 层而不是继续叠加补偿。

## 7. 内部算法与关键流程

维护者需要重点关注以下流程：

- API 默认值到 effective state 的归一。
- Template part 重新应用时的状态回放。
- 主题资源、Token 和 SharedToken 计算后的视觉更新。
- 内容、命令和视觉状态在模板节点之间的同步。
- Caption requested visibility、capability、WindowState 和平台支持到 effective button visibility 的单向投影，以及 caption command 到 Window 操作入口的返回路径。
- Window 创建 host projection lease、WindowTitleBar 持有并释放 lease 的职责分离，以及默认内容配置与通用宿主上下文的独立生命周期。
- 标题栏背景/装饰层、自定义 `TitleBar` 与 Avalonia CSD chrome hit test 的职责划分。
- 全屏标题栏的 effective mode 解析、title-bar slot 迁移顺序、显隐状态机与 Dock inset 的单向数据流；算法定义见 [Window 全屏标题栏设计](full-screen-title-bar-design.md) 第 7 节。
- 原始 `WindowDecorationMargin` 到 `EffectiveContentFrameMargin` 的单向几何投影；隐藏 CSD 标题栏只释放内容区的 title-bar reservation，不改变平台装饰能力或 frame/shadow reservation。
- 完整 layer、visible frame 和 content bounds 的职责划分；`WindowVisualLayerClip.CalculateClipBounds` 是排除 client-drawn frame shadow 的共享计算入口。
- 状态变化时避免创建不必要的视觉对象、订阅或动画对象。

实现文档不逐行解释私有方法。若某个私有算法成为稳定维护入口，应在本节补充算法不变量，而不是把代码复述为说明书。

### 7.1 首次显示主题表面准备

`Window` 的所有 AtomUI `Show` / `ShowDialog` 入口共用一条平台无关的准备路径：

```text
Resolve owner ThemeContext
  -> attach ThemeContextLease and publish RequestedThemeVariant
  -> synchronously resolve WindowToken.DefaultBackground from that scoped Snapshot
  -> set temporary Background and TransparencyBackgroundFallback values at Template priority
  -> prepare platform chrome geometry
  -> call Avalonia base.Show / base.ShowDialog
  -> release temporary surface values
  -> keep ThemeContextLease until close; WindowTheme owns subsequent theme updates
```

实现必须满足以下约束：

- 资源读取发生在 `ThemeContextLease` 的资源桥挂载之后，确保 owner 局部主题和 Window control token override 优先于根主题。
- 显示调用是同步临界区，首帧背景只做一次 Snapshot-backed 资源读取和临时属性赋值，不创建 `DynamicResource`、resource observable 或短生命周期 Token 订阅。
- 临时属性值使用 `BindingPriority.Template` 或等价的低优先级可释放值帧，因此不得覆盖用户 local value；释放时也不得影响用户值。
- `base.ShowDialog` 返回窗口生命周期 `Task` 后即可释放首帧临时值，不得让临时值存活到 Dialog 关闭。
- `base.Show` / `base.ShowDialog` 抛出异常时，释放本次新建的临时值和 ThemeContext lease，不保留资源桥、事件订阅或错误 owner。
- 不通过提前应用整套 ControlTheme 改变 `WindowOpenedEvent` 前所有 Window Setter 的可观察时序；共享准备阶段只处理平台可见前不可缺少的 theme context、variant 和 surface background。
- Windows、macOS、X11 和 Wayland chrome manager 不参与 Token 解析。只有在实机证据证明 managed 首帧已经正确但特定后端仍显示原生空白 surface 时，才允许在统一接口后增加平台后备。

回归验证至少覆盖：根 Dark 主题在 `WindowOpenedEvent` 前的背景、owner 局部 ThemeContext、用户显式背景不被覆盖、关闭后 lease/资源桥释放，以及失败显示的回滚。Headless 测试只能证明 managed 状态顺序；Windows、macOS 和 Linux 的最终首帧必须通过各平台实机显示或录屏验证。

### 7.2 不透明表面的动态 fallback 背景

`WindowTheme` 负责通过 Token 资源更新 `Background` 和 `TransparencyBackgroundFallback`，用户 local value
继续优先。实际透明度为 `None` 时，`PART_TransparencyFallback` 必须同步当前有效的
`TransparencyBackgroundFallback`；透明表面仍由 Avalonia 清空该部件背景。

Avalonia `TopLevel` 在应用模板和透明度变化时以 local value 写入该 Border 的 `Background`，普通
ControlTheme Setter 和 `TemplateBinding` 无法覆盖这条赋值路径。`Window` 因此只补充 fallback 属性变化时
的同步，不新增资源订阅，不参与 Token 解析，也不接管透明度切换。部件引用在模板重套用时替换、关闭时释放；
没有该部件的自定义模板保持自身绘制行为。

## 8. 资源、性能与 AOT 边界

资源和 AOT 约束：

- 绘制装饰只保留所需的手柄字段和厚度访问器。Wayland 初始缩放仅依赖输出模式尺寸、逻辑尺寸、
  缩放与旋转方向等固定成员。平台能力不可用时保持原有的探测结果及接管条件。
- 不通过运行时反射扫描 public API、Token 或 Gallery 示例数据。
- 不把可静态声明的模板结构迁移到 C# 动态创建。
- 异步加载、上传、弹层和窗口生命周期必须能取消或释放。
- 缓存对象必须与控件、窗口、弹层或数据 owner 生命周期一致。
- Source generator 生成文件不手工编辑；需要修改时改输入源或 generator。

性能边界：

- 控件应优先复用 Avalonia 原生虚拟化、模板绑定和资源系统。
- 避免为每次状态变化创建不必要的视觉对象、订阅或动画对象。
- TitleBar 宿主发现只使用逻辑祖先和强类型 AvaloniaProperty binding，不使用全局 Window registry、反射或字符串 binding path；状态变化复用现有 lease，template reapply 不重复创建 lease。
- 全屏标题栏状态机只在 `AutoHide` 且处于 `Opening` 或 `Closing` 时持有活动计时器；非全屏状态不订阅 pointer 输入，pointer move 处理不分配对象、不遍历视觉树。
- 首次显示主题表面使用一次性 Snapshot 读取，不为同步 `Show` 临界区创建资源 observable 或订阅。
- 大集合控件必须保证 container recycle 后不会泄漏旧 item 状态。
- CSD 模板的内容根 `PART_ContentCacheHost` 与首个子元素 `PART_ContentBackdrop` 是覆盖层内容缓存的 template part；
  `AcquireContentCache(overlay)` 为引用计数租约，模板重新应用时复位。条件与验证见
  [覆盖层内容缓存](../../../../architecture/systems/control-infrastructure/overlay-content-cache.md)。
- Wayland 下构造末尾、首次布局前调用 Native 的 `WaylandInitialScaling.Apply(PlatformImpl)`，按输出预测初始缩放，
  避免先按缩放 1 布局再整窗重排；机制与边界见 [Native Linux](../../../../modules/native/linux.md)。

## 9. 维护不变量

维护 Window 时不得破坏：

- Public API、默认值、事件顺序和 Gallery 可观察行为。
- Caption visibility 与 capability 分离；隐藏 managed button 不修改 `CanMinimize`、`CanMaximize` 或其他窗口操作入口。
- Window 定义 title-bar host projection，WindowTitleBar 拥有每次连接的 lease；同一 Window 支持多个标题栏，detach、宿主切换和 Window close 必须释放旧 lease。
- 子 Window 的主窗口 Logo/Icon 回退订阅只在 Window 已打开且依赖回退时存在，本地来源接管或子 Window close 必须释放；从未显示的 Window 不得持有主窗口订阅。全屏状态下默认标题栏以同一实例迁入全屏标题栏宿主，不存在独立的全屏标题或 Logo 绑定。
- 默认标题栏内容投影与通用宿主投影保持分离；所有已连接标题栏获得拖动、双击最大化和 caption 操作，只有默认标题栏获得尺寸提示和 CSD chrome 几何协作。
- 全屏标题栏的模式、内容来源、open state 和 Dock inset 只由 Window 拥有；宿主与状态机互不引用，状态机不读取模板节点，宿主不写回模式或 open state。
- 默认标题栏任意时刻只位于一个 title-bar slot，迁移遵循“先清空源、再写入目标”的顺序，且不创建第二个标题栏实例。
- `WindowDrawnDecorationsTheme` 不提供 drawn decorations 的全屏 popover 内容，也不命名会被 Avalonia 按约定名称接线的全屏按钮 part；不得通过反射读取或修改 decorations 的全屏显隐状态。
- 全屏标题栏的平台差异只允许出现在平台 chrome manager 发布的 native chrome extent、native control inset 与 persistent native inset 中；effective mode 解析、宿主、状态机、slot 迁移和 Dock inset 不按 `OsType` 分支。
- 全屏标题栏宿主子树不得出现 `WindowDecorationProperties.ElementRole` 的 `TitleBar` 或 resize 取值。chrome role 命中测试覆盖整个视觉树，Win32 会把它解释为可拖动的标题区，X11 与 Wayland 会在按下时直接向窗口管理器或合成器发起移动，且都不检查全屏状态。
- 平台自行呈现顶部 chrome 时，全屏标题栏表面的顶边必须跟随 native chrome extent。macOS 上到达屏幕顶边前的 pointer 事件会送达客户区，表面若固定在屏幕顶边，会与系统菜单栏和原生标题栏同时出现并被完全遮挡。
- 平台 chrome 的观察只在全屏期间存在，由平台通知驱动，不使用计时器轮询；退出全屏、Window close 必须释放观察者。
- Title-strip fusion 只允许隐藏与恢复系统视图和图层，不替换、不移除、不重排；识别只依据父子关系、几何位置和公开类型，不按私有类名匹配；任一识别条件不满足时不做任何修改并发布堆叠呈现的输入。该逻辑只存在于 `AtomUI.Native` 的 macOS 平台层。
- 原生窗口按钮的点击语义由平台处理，不接入 AtomUI caption command；全屏下不得用 AtomUI 的 caption 配置推断原生窗口按钮的可见性。
- 退出全屏、模板重套用和 Window close 必须停止状态机并释放计时器、hold lease 与旧宿主引用。
- CSD 隐藏默认标题栏时保持 `WindowDecorations.Full`，由平台窗口管理器负责最小化/恢复和最大化/还原的原生转换及可用动画。
- CSD 隐藏默认标题栏时，内容区必须通过 `EffectiveContentFrameMargin` 消除实际 drawn title-bar 高度的占位，同时保留 frame/shadow margin；不得通过把 height hint 设为 `0`、硬编码 Token 高度或修改 `WindowDecorations` 来消除空白。
- Template part 名称、ControlTheme key、伪类和资源 key。
- `TitleBarFrameLayer` 的背景/装饰层语义，以及标题栏交互内容必须通过 `TitleBar` 承载的职责边界。
- 上层 Dialog/Drawer 不按 OS 或 CSD 状态复制 Window frame 几何，而是消费 Window 发布的 `FrameShadowThickness`、visible frame 和引用计数 chrome suppression lease。
- `WindowDrawnDecorations` overlay 只包含 chrome；Dialog/Drawer 仍在 owning Window `TopLevel` 内，多个 owner 的 suppression lease 必须在最后一次释放后才恢复 chrome。
- `WindowDrawnDecorationsTheme` 的 underlay 与 overlay 必须以 `WindowDecorationLayoutHost` 为根，按窗口客户区尺寸测量，且不向布局根贡献期望尺寸。Avalonia 以无限约束测量布局根，并按窗口与装饰层中的最大期望尺寸调整原生窗口；装饰层若上报自然宽度，每次缩放都会把窗口重新撑宽。仅 `SizeToContent` 指定的自动尺寸轴保留装饰层的自然尺寸。
- Windows 10 的顶边 frame 补偿只允许通过 `IsLegacyWindowsFrameBorderVisible` + overlay 自绘实现；不得清除 `WS_CAPTION`、重新引入 `WM_NCCALCSIZE` hook 或修改 Avalonia 的 resize 几何来换取边框。
- 所有桌面平台共用 Window 首次显示主题表面准备流程，`WindowTheme` 是显示完成后的唯一长期背景所有者。
- Windows live resize 不错帧依赖两项共同成立：`WithAtomUIDefaultOptions()` 的合成顺序以 `RedirectionSurface` 优先，以及 `WindowsBackgroundHook` 在 `WM_ENTERSIZEMOVE`～`WM_EXITSIZEMOVE` 期间不做 GDI 背景填充。调整任一项都必须按 [Windows Live Resize 与窗口装饰架构](../../../../architecture/systems/windowing/windows-live-resize.md) 重做拖动左/上边缘的视觉验证。
- 旧 template part、事件订阅、Popup/Flyout/Window host 和 collection view 的释放路径。
- Light/Dark、Browser/Desktop 和不同 SizeType 下的主题一致性。
- 控件文档、源码 public surface、Token 类型或生成数据与源码契约的一致性。

## 10. 测试与验证

推荐验证：

- 纯文档改动运行 `git diff --check` 并检查相对链接。
- 控件 API 或行为变更按[单元测试与验收规范](../../../../engineering/development/test-value-and-lifecycle.md)完成临时验收。
- CSD 标题栏可见性或 frame geometry 变更临时验收 effective content margin 计算、模板绑定和完整装饰契约。
- macOS 缩放路径变更按[固定对边回归检查](../../../../architecture/systems/windowing/macos-live-resize.md#固定对边回归检查)快速拖动左边、上边和左上角，逐帧确认右边、底边无缺口，移动侧菜单保持对齐。另按[窗口缩放排障案例](../../../../engineering/case-studies/2026-12-18-macos-window-live-resize.md)核对原生按钮位置与标题、正文的字形比例。
- 全屏标题栏变更按 [Window 全屏标题栏设计](full-screen-title-bar-design.md) 第 10 节执行：状态机与模式解析使用注入时钟的纯逻辑测试，slot 迁移与 Dock inset 使用 headless 控件测试，主题结构测试覆盖三个 Window 模板与 drawn decorations 模板，各平台实机证据独立记录。
- Dialog/Drawer 与 popup 分层变更运行 Dialog、Drawer、Window 回归、Popup 原语与控件家族矩阵，以及 DataGrid Popup 专项测试；真实桌面交互证据按平台独立记录。
- DataGrid 数据内核变更运行 `tests/AtomUI.Desktop.Controls.DataGrid.Tests`。受影响的 DataGrid 控件行为按场景临时验收。
- Gallery 示例或源码片段变更临时验收对应页面。
- AOT、生成器或动态数据路径变更按 Gallery NativeAOT 发布流程验证。

本专项当前实机证据为 Windows、macOS 和 Ubuntu GNOME Wayland 已测试；Wayland 证据仅覆盖 Dialog
内容 Popup 真实窗口人工回归，不包含 Drawer。Linux X11 仍未测试。Headless 结果只能证明 managed 层级与生命周期，
不能替代未执行平台或未执行控件的真实窗口、chrome、pointer 和 focus 验证。

## 配色与对比度

`TitleBarFrameBackground` 投射到默认标题栏时视为应用底色，标题文字按标题栏的 `SolidLabel` 规则求值（见 WindowTitleBar 实现文档）。`Window.Background` 是内容容器的底色，不在实例配色范围内，设置它时由应用负责内容的前景。[实例配色与对比度](../../../../architecture/systems/theming/instance-surface-contrast.md)
