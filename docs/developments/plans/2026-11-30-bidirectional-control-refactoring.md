# AtomUI 全控件 LTR／RTL 重构任务与验收计划

2026-11-30 · 待评审。产品基线为 `release/6.0` 的 `f1fe32ec4769`，类型盘点包括当天工作区中已有的 DataGrid 行分隔实现。每个复选框对应一项可独立审阅的交付，任务编号供认领和回填证据使用。[横向布局方向设计](../specs/2026-11-30-bidirectional-layout-design.md)

## 交付边界与状态

- **交付目标。** 应用能够在跟随语言、固定 LTR、固定 RTL 间切换。每个控件按其公开契约处理布局、文字、输入与定位。对已经符合契约的控件，交付可复现的验收结果即可。改动控件前先证明具体差异，保留原交互、绑定、主题定制和可访问性语义。
- **清单来源。** 81 个桌面控件文档入口，与当前源码中的 Visual 派生类型、FlyoutBase 派生类型及 AXAML ControlTheme 目标交叉核对。清单含抽象基类、内部部件、公开变体、可选包和 Gallery 宿主。按类型声明归属，一个类型只有一个验收主责。非视觉模型、服务、附加行为归实际呈现它的控件，例如 DataGridColumn、OverflowTip 和 ISelectOption。共享机制只实施一次。
- **范围。** 本仓库桌面控件及公共层、ColorPicker、DataGrid、图标和 Gallery。Extras 当前没有控件类型。Mobile 独立仓库由其产品单独验收。Gallery Browser 根和 Overlay 有独立的消费检查，桌面原生窗口的检查使用桌面宿主。
- **状态。** 112 项任务以各自的复选框追踪完成状态。当前已完成 112 项，剩余 0 项。每完成一项，在同一次更新中按编号登记验收证据并勾选该项；待实施、进行中或待复验的任务保留空框。已有原型与已复现差异复用设计稿第 1.4 节和第 4 节；这些证据用于开工和比较。各项实际实现、修复后结果、真实桌面宿主及清理后模块验证按任务编号登记。
- **入口。** [桌面控件目录](../../controls/desktop/overview.md) · [模块边界](../../architecture/foundations/dependency-graph.md) · [视觉层职责](../../architecture/systems/rendering/visual-layers.md) · [控件测试生命周期](../../engineering/development/test-value-and-lifecycle.md) · [按模块验证](../../engineering/workflows/affected-verification.md)

## 执行顺序、归属与并行边界

| 阶段 | 交付物 | 放行条件 |
| --- | --- | --- |
| 基线与全局入口 | Core 维护者交付启动和运行时三态设置。Gallery 壳接入同一个设置对象。 | 设计稿中的同窗局部覆盖、两扇既有窗口与新窗口、语言切换、启动/释放都通过。独立控件可先用局部 FlowDirection 固定原场景。 |
| 共享坐标与呈现 | Controls 维护者交付基础布局、输入框、滚动和视觉层。Desktop Popup 维护者交付跨宿主方向和原地重定位。 | 使用原宽度、高度、裁剪和实际目标，证明同一坐标只变换一次。Overlay 和独立 PopupRoot 分开取证。 |
| 已复现缺陷 | 首先进入 Select、Slider、Pagination 三项的原场景。 | 修前能复现、修后达到各行目标；普通和简版分页、反向滑块、显式选边各有独立观察。 |
| 控件族与可选包 | 每项任务由实现入口所属控件族维护者负责。DataGrid、ColorPicker 由各自包负责人签收。 | 按前置列提供的契约开展；公共层稳定后，无共享写入的控件族可并行。每项记录通过的变体及不适用项目。 |
| 集成验收 | Gallery 维护者负责三态入口、正常控件页面与替换主题，控件主责负责行为结论。 | 全部任务均有验收结论。原生/CSD 等确有宿主差异的结果单列，已有失败和未运行项继续保留。 |

同一个共享文件指定一个编辑者。Popup 与 Flyout 消费者以 Popup 定位结果为界；TabControl/TabStrip 公用基类及滚动呈现器由标签族串行合入；Select 派生控件和输入框共用的修正在共享入口完成。DataGrid 主体、列头、Cell 与 Row 的 partial 和 AXAML 由可选包负责人统一整合。工作区已有的 DataGrid 改动由原任务维护，本计划记录其验收对象；执行时先固定当时源码快照。Gallery 壳、主题资源和真实桌面窗口验收分别合批，避免并发争用同一窗口或误用旧产物。

### 首批可领取的工作

| 可开始的工作 | 可独立执行的步骤 | 合入或验收时的依赖 |
| --- | --- | --- |
| Core 全局设置 | 用现有语言 Provider 和两扇窗口建立三态设置的常驻内核测试。 | 根样式与 PopupRoot 的归属只由 Core 编辑，和 Desktop 定位负责人对齐后验收打开中的宿主。 |
| Select、Slider、Pagination | 直接复用三组修前场景。Select 先验证模板实际收到的显式位置；Slider 单独验证焦点手柄与四组物理位移；分页同时记录业务页码、字形和累计变换。 | 可分别修改各自所有的模板、键盘入口及默认导航字形。完整的全局热切换、共享图标和 Popup 验收等对应前置条件稳定后合批。 |
| DataGrid | 在当前改动稳定的快照上确定行、列、冻结区域的几何基线；先记录字段键和屏幕矩形。 | 行分隔、列头和单元几何有共同写入位置，由 DataGrid 负责人协调。其他包的任务可独立前进。 |

## 通用验收方法

1. **基准与隔离。** 复用参数化临时宿主。固定文化、窗口宽度、样式和数据，分别执行普通 LTR、RTL、方向相反的局部子树。动态状态敏感的控件在打开、编辑、滚动或动画中做一次 LTR→RTL→LTR。对纯呈现部件使用其实际父控件的模板入口。
2. **坐标与语义。** 同一根和同一可用宽度下，逻辑起止随阅读方向换边。可用区域原点为 0 且无避让时，矩形左边满足 `xRTL = W − xLTR − width`。显式物理边、方向保真的图片、既有独立数轴按各自契约判定。使用转换后的窗口矩形，同时记录实际命中、键值、选择或命令结果。
3. **文字与输入。** 以混排阿拉伯文、ABC、12、括号为固定数据，检查适用的换行、选区、复制和光标。区分物理左右键、业务前进/后退和数据索引。验证与控件相关的焦点、读屏名称或自动化值。对有嵌套滚动的原场景保留标题、高度限制、可见滚动条和边界链。
4. **主题与兼容性。** 从实际包加载模板，方向变化只影响需要的几何或状态。局部 FlowDirection、显式 Left/Right、既有绑定、事件和枚举值按公开契约验收。涉及默认值或物理键行为变化时记入相应控件及迁移说明。涉及 Semantic PART 的样例使用生成的专用 Style。
5. **证据与清理。** 每项用同一编号记入当前计划的验收索引：源码提交/工作区快照、包/宿主、变体与输入、预期/实测、失败点、结论、评审。框架核心契约按规范保留单测；具体控件的临时用例、截图和专用产物验收后清理。源码稳定后合并定向验证，例如 `python3 scripts/verification/test.py run --scope iterate --path src/AtomUI.Desktop.Controls/Select`。复用同配置有效结果。仅改计划时核对覆盖、依赖与链接。

真实桌面验收按受影响的宿主选择环境。原生 Popup 与窗口内 Overlay 分别登记，采用自绘窗口装饰的分支另验可见边界。Windows 客户区按钮、macOS 原生按钮及 Linux 窗口定位的差异由相应平台样例说明；仅在改动触及该分支时追加其证据。Headless 可以验继承、几何和受控输入，真实窗口的命中、焦点和原生装饰须在相应宿主验收。

## 共享机制与宿主（12 项）

- [x] <a id="r-core"></a>**应用方向与语言** · `core` · [实现](../../../src/AtomUI.Core/ApplicationScope.cs) · 起点
  - **重构**　实现三态设置、资源覆盖、普通根注入及撤销。独立根排除 PopupRoot。复用既有语言提交链，启动失败时回滚订阅和资源。
  - **验收**　两扇已打开窗口、第三扇晚开窗口、一个固定 LTR 子树。固定 LTR 后切换阿拉伯语，再恢复跟随语言，窗口立即为 RTL，子树为 LTR。仅改模式时语言 revision 不变。重复设置同值无重复通知，释放后旧宿主无 owner。
- [x] <a id="r-popup"></a>**Popup、PopupRoot、OverlayPopupHost** · `popup` · [实现](../../../src/AtomUI.Desktop.Controls/Popup/Popup.cs) · [契约](../../controls/desktop/other/popup/overview.md) · 前置 [surface](#r-surface)
  - **重构**　在打开实例上合并方向变化引起的重定位，清理关闭、卸载、换锚点后的待执行回调。依据实际宿主处理阴影、碰撞和箭头。
  - **验收**　复用 80/120 锚点，LTR→RTL→LTR 后内容左边相对锚点为 0→−40→0，均在原宿主完成。再用靠边锚点验证避让、箭尖和命中，保留原有焦点、开合状态。
- [x] <a id="r-surface"></a>**视觉层、箭头表面与内容边框** · `surface` · [实现](../../../src/AtomUI.Controls/Primitives/ArrowDecoratedBox/OverlayPlacementSolver.cs) · 前置 [primitive](#r-primitive)
  - **重构**　划分镜像内容层与物理坐标覆盖层。对锚点、裁剪、箭尖、阴影分别记录坐标系，复用既有层级和求解器。
  - **验收**　局部 RTL 放入 LTR 窗口，将带箭头表面贴左右边界。锚点矩形仅变换一次，箭尖仍指目标，阴影外透明处和内容内点击遵循原契约。移动 owner 后旧层无残影。
- [x] <a id="r-scroll"></a>**ScrollViewer、ScrollBar、虚拟化与指示条** · `scroll` · [实现](../../../src/AtomUI.Desktop.Controls/ScrollViewer/ScrollViewer.cs) · 前置 [primitive](#r-primitive)
  - **重构**　核对物理横向拖动、Offset、首尾按钮、视口裁剪和项目回收。滚动链按轴处理。
  - **验收**　固定大小的双轴内层嵌入可滚动外层。从滚动条拖到两端，记录首末可见项；三点悬停命中同一行，内层滚动至边界后外层按既有链策略接手。竖向 Offset 与可见滚动条保留。
- [x] <a id="r-input-frame"></a>**输入装饰框、附加内容与候选列表** · `input-frame` · [实现](../../../src/AtomUI.Desktop.Controls/Primitives/AddOnDecoratedBox/AddOnDecoratedBox.cs) · 前置 [primitive](#r-primitive)
  - **重构**　区分显式物理左右槽与控件默认前后缀，校对清除、状态图标、焦点边框、候选项回收和可点击区。
  - **验收**　在两个附加槽放不同按钮，缩窄宽度并显示验证图标。两按钮、清除和输入各命中自身，文本区无重叠；滚动后选中目标候选键。左右契约以控件文档为准。
- [x] <a id="r-picker-input"></a>**单端与双端选择输入框** · `picker-input` · [实现](../../../src/AtomUI.Desktop.Controls/Primitives/InfoPickerInput/RangeInfoPickerInput.cs) · 前置 [input-frame](#r-input-frame)、[popup](#r-popup)
  - **重构**　复用焦点端点对应的锚点、整框上下边和清除按钮。公共 Start/End 绑定始终指向原始端点。
  - **验收**　依次聚焦两个不同值的端点并打开贴边下拉，在开着时换向。锚点随当前端点，值与清除的对象对应；焦点归回原输入。
- [x] <a id="r-feedback-stack"></a>**窗口反馈层与消息栈** · `feedback-stack` · [实现](../../../src/AtomUI.Desktop.Controls/Primitives/FeedbackStack/FeedbackStackPresenter.cs) · 前置 [surface](#r-surface)
  - **重构**　统一卡片的物理摆放、堆叠进退场位置和所有权。消费方分别验证消息及通知的业务行为。
  - **验收**　两扇窗口各显示两张不同卡片，切换方向并关闭中间一张。剩余卡片归原窗口，位置和命中同步移动，每张只关闭一次，空栈释放。
- [x] <a id="r-primitive"></a>**基础布局、边框、Thumb 与 ContentViewport** · `primitive` · [实现](../../../src/AtomUI.Controls/Primitives/ContentViewport.cs) · 前置 [core](#r-core)
  - **重构**　检查非对称内边距、虚线与像素对齐边框、拖柄本地坐标、裁剪及位图过渡代理。尺寸计算保留单一局部坐标系。
  - **验收**　用宽窄不同的两项及不对称边框，在嵌套方向切换和伸缩过程中记录布局、裁剪、拖柄位移；可见边与命中边一致，动画结束无额外代理。
- [x] <a id="r-theme-host"></a>**ThemeConfigProvider、嵌入宿主及基础主题** · `theme-host` · [实现](../../../src/AtomUI.Core/Theme/ThemeConfigProvider.cs) · 前置 [core](#r-core)
  - **重构**　核对局部主题与方向独立，嵌入根可继承应用设置。ItemsControl、HeaderedContentControl、TransitioningContentControl 走真实模板。
  - **验收**　嵌入根中显示带标头的两项并切换内容，分别只换方向和只换主题。项序、当前项和过渡完成后的内容正确，局部主题覆盖有效。
- [x] <a id="r-effects"></a>**交互波纹与焦点装饰** · `effects` · [实现](../../../src/AtomUI.Core/Animations/InteractionEffects/InkRippleInteractionEffect.cs) · 前置 [surface](#r-surface)
  - **重构**　将触发点、圆角和裁剪映射到真实 owner；检查切方向或复用宿主后效果的解除。
  - **验收**　在不等宽按钮靠近左右边缘处分别点击，波纹从实点出现，Tab 聚焦外框包围同一按钮，卸载后旧位置不再绘制。
- [x] <a id="r-breakpoint"></a>**断点与响应式布局** · `breakpoint` · [实现](../../../src/AtomUI.Controls/MediaQuery/MediaBreakPointIndicator.cs) · 前置 [core](#r-core)
  - **重构**　断点只读取可用宽度。检查窄宽两侧的嵌套方向，复用原断点通知及布局规则。
  - **验收**　同一宽度 LTR 与 RTL 命中同一断点；跨越断点后各更新一次。回到原宽度能够恢复原列数和可见内容。
- [x] <a id="r-design-themes"></a>**设计语言主题覆盖** · `design-themes` · [实现](../../../src/DesignLanguages/Shadcn/AtomUI.Desktop.Controls.Themes.Shadcn/Buttons/Themes/ShadcnButtonTemplateResources.axaml) · 前置 [core](#r-core)
  - **重构**　核对三个随库设计语言包中改写模板、图标、对齐或动效的资源。同一控件有模板替换时，使用真实包入口加载该替换。
  - **验收**　用同一按钮的图标/文字及一个覆盖定位资源的浮层切换方向。对有差异的模板各验证一次，选中值、命令、物理边契约一致；仅色值不同的资源复用几何证据。

## 通用与布局（14 项）

- [x] <a id="r-button"></a>**Button 系列** · `button` · [实现](../../../src/AtomUI.Desktop.Controls/Buttons/Button.cs) · [契约](../../controls/desktop/general/button/overview.md) · 前置 [effects](#r-effects)、[icon](#r-icon)
  - **重构**　清点普通、图标、链接、切换和加载状态的图标槽、文字与波纹。区分导航图标和内容图标。
  - **验收**　图标与文字在指定起止槽，点击标签及图标执行同一命令一次；加载态和禁用态遵守原规则，切换按钮的选中值跨方向保留。
- [x] <a id="r-icon"></a>**Icon、图标呈现器与图标集** · `icon` · [实现](../../../src/AtomUI.Core/Controls/Icon/Icon.cs) · [契约](../../controls/desktop/general/icon/overview.md) · 前置 [core](#r-core)
  - **重构**　在消费槽决定导航箭头是否随阅读方向，品牌等内容图形按其契约保真；核对 PathIcon 和自定义 IconTemplate。
  - **验收**　取不对称品牌、前进、后退和对称图形，在两种方向量实际朝向。导航箭头翻转一次，品牌保持字形；自定义模板及描边渲染正常。
- [x] <a id="r-text-block"></a>**TextBlock 家族与选择手柄** · `text-block` · [实现](../../../src/AtomUI.Desktop.Controls/TextBlock/SelectableTextBlock.cs) · [契约](../../controls/desktop/general/text-block/overview.md) · 前置 [theme-host](#r-theme-host)
  - **重构**　对齐段落方向、字形命中和选区坐标。高亮、超链接、可选文本和 TextSelectionHandle 分别检查。
  - **验收**　以阿拉伯文、ABC、12 和括号组成两行文本。高亮同一逻辑子串，能点击链接、双向拖选和复制，剪贴板字符及标点顺序与原始字符串一致。
- [x] <a id="r-separator"></a>**Separator 与 VerticalSeparator** · `separator` · [实现](../../../src/AtomUI.Desktop.Controls/Separator/Separator.cs) · [契约](../../controls/desktop/general/separator/overview.md) · 前置 [core](#r-core)
  - **重构**　对照标题位置公开枚举处理两段连接线，垂直分隔与边距使用各自的轴。
  - **验收**　用非居中标题和不等长两段线，检查每个已有标题位置的物理/逻辑契约；垂直样例的长度及方向保持，标题不被线覆盖。
- [x] <a id="r-split-button"></a>**SplitButton** · `split-button` · [实现](../../../src/AtomUI.Desktop.Controls/SplitButton/SplitButton.cs) · [契约](../../controls/desktop/general/split-button/overview.md) · 前置 [button](#r-button)、[info-flyout](#r-info-flyout)
  - **重构**　分离主操作区、下拉触发区及接缝圆角。沿用 Popup 的方向来源和显式 placement。
  - **验收**　依次点击两区。主操作仅执行主命令，箭头仅打开下拉；方向切换后重复，圆角、分隔线、焦点和点中区域一致。
- [x] <a id="r-float-button"></a>**FloatButton、组及回到顶部** · `float-button` · [实现](../../../src/AtomUI.Desktop.Controls/FloatButton/FloatButton.cs) · [契约](../../controls/desktop/general/float-button/overview.md) · 前置 [button](#r-button)、[feedback-stack](#r-feedback-stack)
  - **重构**　核对物理悬浮锚点、组的展收方向、徽标和回顶部进度。同一作用域复用现有视觉层。
  - **验收**　将组挂在可滚动子区域，展开后切换方向，点击每个动作。目标回到顶部且进度同步，另一滚动区不动，关闭组后触发器仍可点击。
- [x] <a id="r-flex-panel"></a>**FlexPanel** · `flex-panel` · [实现](../../../src/AtomUI.Controls/FlexPanel/FlexPanel.cs) · [契约](../../controls/desktop/layout/flex-panel/overview.md) · 前置 [primitive](#r-primitive)
  - **重构**　梳理行、列、反序和换行与继承镜像的组合，避免布局算法再次反序。
  - **验收**　三项宽 30、60、90，分别用可容纳及必须换行的宽度。核对每行第一个数据项、间距和换行分组；显式反序仅生效一次，列布局的上下顺序正确。
- [x] <a id="r-grid"></a>**Row、Col 响应式栅格** · `grid` · [实现](../../../src/AtomUI.Controls/Grid/Row.cs) · [契约](../../controls/desktop/layout/grid/overview.md) · 前置 [breakpoint](#r-breakpoint)、[primitive](#r-primitive)
  - **重构**　审查 gutter、offset、push/pull、order 及换行在阅读起点的解释。
  - **验收**　同一行设置不同 span、偏移和顺序，记录逻辑列与窗口矩形；方向往返后首列换边、总跨度守恒，缩窄后断点与换行对应原列。
- [x] <a id="r-space"></a>**Space 与 CompactSpace** · `space` · [实现](../../../src/AtomUI.Desktop.Controls/Space/Space.cs) · [契约](../../controls/desktop/layout/space/overview.md) · 前置 [primitive](#r-primitive)
  - **重构**　统一普通间距、分隔模板、紧凑首尾外圆角和共享边。覆盖横向、纵向及单项。
  - **验收**　用按钮、输入、附加项构成不等宽三项。从任一方向检查两处接缝只有一条边，外圆角在两端，焦点框完整；纵排和单项的四角符合契约。
- [x] <a id="r-masonry"></a>**Masonry** · `masonry` · [实现](../../../src/AtomUI.Desktop.Controls/Masonry/Masonry.cs) · [契约](../../controls/desktop/layout/masonry/overview.md) · 前置 [breakpoint](#r-breakpoint)、[primitive](#r-primitive)
  - **重构**　核对列索引、重排策略与子项命中；按布局策略只在一个坐标边界解释 RTL。
  - **验收**　用不同高度的卡片和固定列数，记录键、列及高度；换向后逻辑列对应相反屏幕列。改变宽度触发重排，所有卡片出现一次并能点中原键。
- [x] <a id="r-splitter"></a>**Splitter** · `splitter` · [实现](../../../src/AtomUI.Desktop.Controls/Splitter/Splitter.cs) · [契约](../../controls/desktop/layout/splitter/overview.md) · 前置 [primitive](#r-primitive)
  - **重构**　按分割线本身的 Orientation 解读拖动轴。核对折叠前后项、最小尺寸、立即和延迟拖动。
  - **验收**　竖分割线向屏幕右拖 20 DIP，观察两侧真实宽度、事件及最终手柄位置；双击折叠约定面板。水平分割线只改变高度，方向往返无累计误差。
- [x] <a id="r-split-view"></a>**SplitView** · `split-view` · [实现](../../../src/AtomUI.Desktop.Controls/SplitView/SplitView.cs) · 前置 [primitive](#r-primitive)
  - **重构**　保留 PanePlacement 的既有边语义，统一打开、关闭和反向打断的位移计算。
  - **验收**　左右位置分别开合，在动画中切换方向，最终面板贴约定边。展开、紧凑态的内容可用宽度和遮罩命中正确。
- [x] <a id="r-adorner-layer"></a>**AdornerLayer** · `adorner-layer` · [实现](../../../src/AtomUI.Desktop.Controls/AdornerLayer/FocusOutlineAdorner.cs) · [契约](../../controls/desktop/other/adorner-layer/overview.md) · 前置 [surface](#r-surface)
  - **重构**　让默认焦点装饰使用目标变换后的轮廓，与装饰层自身的镜像策略匹配。
  - **验收**　在 RTL 容器中的 LTR 小按钮及 RTL 按钮间 Tab 切换。外框包围当前焦点，移动和滚动后继续贴合，失焦时原位置无外框。
- [x] <a id="r-border-beam"></a>**BorderBeam** · `border-beam` · [实现](../../../src/AtomUI.Desktop.Controls/BorderBeam/BorderBeam.cs) · [契约](../../controls/desktop/other/border-beam/overview.md) · 前置 [surface](#r-surface)
  - **重构**　将装饰路径、圆角、边距及动画进度约束在目标轮廓上，保留公开运行参数。
  - **验收**　在非正方形边框上测试静止进度与运行态，换向后光带沿轮廓，点击穿透装饰到内容；停用后无残影。

## 导航（10 项）

- [x] <a id="r-breadcrumb"></a>**Breadcrumb** · `breadcrumb` · [实现](../../../src/AtomUI.Desktop.Controls/Breadcrumb/Breadcrumb.cs) · [契约](../../controls/desktop/navigation/breadcrumb/overview.md) · 前置 [info-flyout](#r-info-flyout)
  - **重构**　核对各级顺序、分隔符、链接点击与带菜单项的锚点。
  - **验收**　打开三级路径，RTL 下根位于阅读起点，点击中级返回同一导航目标；分隔符不抢焦点，带菜单项在本级打开。
- [x] <a id="r-button-spinner"></a>**ButtonSpinner** · `button-spinner` · [实现](../../../src/AtomUI.Desktop.Controls/ButtonSpinner/ButtonSpinner.cs) · [契约](../../controls/desktop/navigation/button-spinner/overview.md) · 前置 [input-frame](#r-input-frame)
  - **重构**　核对增减手柄、内容位移及显式附加槽。让增减语义与物理图标命中对应。
  - **验收**　分别点击增加、减少，记录 Spin 方向各一次；切换布局后重复，在上下边界只有允许的手柄生效，内容和附加项可独立点击。
- [x] <a id="r-combo-box"></a>**ComboBox** · `combo-box` · [实现](../../../src/AtomUI.Desktop.Controls/ComboBox/ComboBox.cs) · [契约](../../controls/desktop/navigation/combo-box/overview.md) · 前置 [input-frame](#r-input-frame)、[popup](#r-popup)、[scroll](#r-scroll)
  - **重构**　检查编辑区、清除、候选弹层、选中指示和虚拟列表在相反方向宿主中的协作。
  - **验收**　输入筛选后展开存在滚动的候选列表，滚动到底，用指针和键盘各提交一项。显示文本、SelectedItem 与点中的项一致，焦点返回输入框。
- [x] <a id="r-dropdown-button"></a>**DropdownButton** · `dropdown-button` · [实现](../../../src/AtomUI.Desktop.Controls/DropdownButton/DropdownButton.cs) · [契约](../../controls/desktop/navigation/dropdown-button/overview.md) · 前置 [button](#r-button)、[info-flyout](#r-info-flyout)
  - **重构**　菜单指示箭头区分开合与阅读方向，默认和显式对齐在宿主层解析。
  - **验收**　不等宽按钮和菜单，分别以默认和显式边打开；打开时换向，仍能点中第二项，命令仅执行一次，Esc 返回原按钮。
- [x] <a id="r-menu"></a>**Menu、ContextMenu** · `menu` · [实现](../../../src/AtomUI.Desktop.Controls/Menu/Menu.cs) · [契约](../../controls/desktop/navigation/menu/overview.md) · 前置 [popup](#r-popup)、[scroll](#r-scroll)
  - **重构**　按屏幕轴处理菜单栏，按阅读方向处理子级进入与返回；区分指针锚定和菜单项锚定。
  - **验收**　从三项菜单进入二层，再返回并按 Esc；RTL 用向左进入、向右返回。右键菜单起于实点，滚动子菜单可命中首末项，组与分隔项不能误触发。
- [x] <a id="r-nav-menu"></a>**NavMenu** · `nav-menu` · [实现](../../../src/AtomUI.Desktop.Controls/NavMenu/NavMenu.cs) · [契约](../../controls/desktop/navigation/nav-menu/overview.md) · 前置 [popup](#r-popup)、[scroll](#r-scroll)
  - **重构**　分别处理 Inline、折叠 Inline、Vertical 与 Horizontal 的缩进、开合键、箭头与溢出弹层。
  - **验收**　选中同一叶子，切方向、折叠后再次展开。ItemKey、选中和原已展开路径保留；箭头指向子级，两侧边界的弹层仍可回到父项。
- [x] <a id="r-pagination"></a>**Pagination 与 SimplePagination** · `pagination` · [实现](../../../src/AtomUI.Desktop.Controls/Pagination/Pagination.cs) · [契约](../../controls/desktop/navigation/pagination/overview.md) · 前置 [combo-box](#r-combo-box)、[icon](#r-icon)
  - **重构**　统一上一页、下一页、双跳字形的镜像责任。保留页码、快捷跳转、每页条数与无障碍名称。
  - **验收**　回放设计稿第 4 节第 5 页场景。两种分页 RTL 的上一页均朝右，点击到第 4 页、下一页返回第 5 页；跳页目标与提示一致，末页禁用正确。
- [x] <a id="r-steps"></a>**Steps** · `steps` · [实现](../../../src/AtomUI.Desktop.Controls/Steps/Steps.cs) · [契约](../../controls/desktop/navigation/steps/overview.md) · 前置 [icon](#r-icon)、[primitive](#r-primitive)
  - **重构**　区分连接线及 Navigation、Panel 箭头的物理朝向、当前逻辑步骤和竖排图标。
  - **验收**　横竖分别放三步，指定第二步为当前，再点击第三步。连接线连续，箭头沿阅读顺序，回调索引是第三步；禁用步不可操作。
- [x] <a id="r-tab-control"></a>**TabControl、CardTabControl** · `tab-control` · [实现](../../../src/AtomUI.Desktop.Controls/TabControl/TabControl.cs) · [契约](../../controls/desktop/navigation/tab-control/overview.md) · 前置 [popup](#r-popup)、[scroll](#r-scroll)
  - **重构**　核对标签排列、起止附加项、指示器、卡片关闭按钮以及水平溢出。
  - **验收**　窄容器选中末端标签，打开溢出后切方向并关闭其他标签。标签头和内容仍为同一键，指示器落在对应矩形，可滚回第一项。
- [x] <a id="r-tab-strip"></a>**TabStrip、CardTabStrip** · `tab-strip` · [实现](../../../src/AtomUI.Desktop.Controls/TabControl/TabStrip/TabStrip.cs) · [契约](../../controls/desktop/navigation/tab-strip/overview.md) · 前置 [popup](#r-popup)、[scroll](#r-scroll)
  - **重构**　沿用共享标签几何；独立条检查滚动按钮、起止边提示及选择键。
  - **验收**　仅放独立标签条，给中项焦点后物理左右键移向相邻可见标签；窄宽时选中项滚入视口，切方向后与指示器中心对齐。

## 数据输入（23 项）

- [x] <a id="r-auto-complete"></a>**AutoComplete 家族** · `auto-complete` · [实现](../../../src/AtomUI.Desktop.Controls/AutoComplete/AutoComplete.cs) · [契约](../../controls/desktop/data-entry/auto-complete/overview.md) · 前置 [input-frame](#r-input-frame)、[popup](#r-popup)、[scroll](#r-scroll)
  - **重构**　复用输入和候选层，检查普通、搜索、多行、紧凑组合四种输入表面的插入点和候选锚定。
  - **验收**　在混排词中间输入并选中第二条建议。各变体替换正确文本，光标停在约定位置；多行保留换行，紧凑组合接缝及下拉宽度正常。
- [x] <a id="r-cascader"></a>**Cascader 与 CascaderView** · `cascader` · [实现](../../../src/AtomUI.Desktop.Controls/Cascader/Cascader.cs) · [契约](../../controls/desktop/data-entry/cascader/overview.md) · 前置 [input-frame](#r-input-frame)、[popup](#r-popup)、[scroll](#r-scroll)
  - **重构**　核对多列层级、展开箭头、搜索命中、复选和横向可视范围。
  - **验收**　用三层路径，RTL 向左进入、向右返回。选择叶子后路径键顺序与源数据相同，搜索选同一叶子得到相同结果；内嵌视图和弹层分别验。
- [x] <a id="r-check-box"></a>**CheckBox 与 CheckBoxGroup** · `check-box` · [实现](../../../src/AtomUI.Desktop.Controls/CheckBox/CheckBox.cs) · [契约](../../controls/desktop/data-entry/check-box/overview.md) · 前置 [effects](#r-effects)、[primitive](#r-primitive)
  - **重构**　校正标记和文字槽、三态字形与组内间距，保留组选值及禁用逻辑。
  - **验收**　三项含禁用项和不确定态，分别点击文字与标记。方向切换前后 CheckedItems 成员正确，三态标记清晰，每次点击只切一次。
- [x] <a id="r-color-picker"></a>**纯色选择器与内嵌视图** · `color-picker` · [实现](../../../src/AtomUI.Desktop.Controls.ColorPicker/ColorPicker.cs) · [契约](../../controls/desktop/data-entry/color-picker/overview.md) · 前置 [input-frame](#r-input-frame)、[popup](#r-popup)
  - **重构**　区分颜色坐标、色相/透明度轨道与阅读顺序。让取样、滑块和文本输入共享同一颜色映射。
  - **验收**　在色谱两端及中心取色，核对滑块位置、颜色值和输入显示一致。按确认/取消验证原提交策略；内嵌视图与弹出视图选相同色。
- [x] <a id="r-gradient"></a>**渐变选择器与渐变编辑视图** · `gradient` · [实现](../../../src/AtomUI.Desktop.Controls.ColorPicker/GradientColorPicker.cs) · 前置 [color-picker](#r-color-picker)
  - **重构**　校准色标命中、停止点偏移、选中标记、插入和删除。固定渐变自身方向时，颜色数据按原坐标解释。
  - **验收**　放置红蓝两端和一个中间停止点。拖中点到指定比例，切向后核对每个颜色及 offset、预览与手柄一致；删除中点只删选中标记。
- [x] <a id="r-date-picker"></a>**DatePicker 与 RangeDatePicker** · `date-picker` · [实现](../../../src/AtomUI.Desktop.Controls/DatePicker/DatePicker.cs) · [契约](../../controls/desktop/data-entry/date-picker/overview.md) · 前置 [date-viewer](#r-date-viewer)、[picker-input](#r-picker-input)
  - **重构**　统一本地日期文本、日历翻页、双月顺序和活动端点锚定。
  - **验收**　选择跨月起止日期，分别从两个端点打开并切向。首尾值、禁选日期与格式化保持，翻页按钮改变正确月份；双月面板、箭头和实点命中一致。
- [x] <a id="r-date-viewer"></a>**DateViewer 与 RangeDateViewer** · `date-viewer` · [实现](../../../src/AtomUI.Desktop.Controls/DateViewer/Internal/DatePanel.cs) · [契约](../../controls/desktop/data-entry/date-viewer/overview.md) · 前置 [primitive](#r-primitive)、[text-block](#r-text-block)
  - **重构**　审查周号、首日设置、单元格横向键和多级日期视图。让阅读顺序与日期运算各自明确。
  - **验收**　固定一周起始日，在月边界使用物理左右键，焦点到屏幕相邻有效单元，选中日期与文字一致。范围跨行高亮连续，既有月份/年份模式回到正确日期。
- [x] <a id="r-form"></a>**Form、FormItem 与操作按钮** · `form` · [实现](../../../src/AtomUI.Desktop.Controls/Form/Form.cs) · [契约](../../controls/desktop/data-entry/form/overview.md) · 前置 [button](#r-button)、[input-frame](#r-input-frame)
  - **重构**　对齐标签、必填记号、冒号、反馈、帮助内容及操作区；业务字段归属和验证生命周期沿用原模型。
  - **验收**　横向与纵向各放一个必填项、一组动态项。触发错误，换向后消息仍属于原字段；提交、重置、删除目标正确，输入值和焦点无意外迁移。
- [x] <a id="r-line-edit"></a>**LineEdit、TextBox、TextArea** · `line-edit` · [实现](../../../src/AtomUI.Desktop.Controls/Input/LineEdit.cs) · [契约](../../controls/desktop/data-entry/line-edit/overview.md) · 前置 [input-frame](#r-input-frame)、[text-block](#r-text-block)
  - **重构**　区分真实物理槽、阅读前后缀和输入段落方向。核对密码显示、清空、多行改尺寸及混排光标。
  - **验收**　输入混合文字并选择含标点的片段，切换全局方向，检查复制和替换结果。显式 LTR 邮箱仍按 LTR 编辑，密码显隐不改文本；拖多行尺寸手柄遵循原边界。
- [x] <a id="r-mentions"></a>**Mentions** · `mentions` · [实现](../../../src/AtomUI.Desktop.Controls/Mentions/Mentions.cs) · [契约](../../controls/desktop/data-entry/mentions/overview.md) · 前置 [input-frame](#r-input-frame)、[popup](#r-popup)、[scroll](#r-scroll)
  - **重构**　候选根据当前光标定位，提及词的替换区间使用逻辑字符索引。
  - **验收**　在两行阿拉伯文和英文间键入触发符，选择第二候选。菜单跟随该行光标，替换只影响触发词，换向后再输入及退格正常。
- [x] <a id="r-numeric-up-down"></a>**NumericUpDown** · `numeric-up-down` · [实现](../../../src/AtomUI.Desktop.Controls/NumericUpDown/NumericUpDown.cs) · [契约](../../controls/desktop/data-entry/numeric-up-down/overview.md) · 前置 [button-spinner](#r-button-spinner)、[line-edit](#r-line-edit)
  - **重构**　保持数值符号、小数点和格式化文化，区分数字编辑与增减手柄方向。
  - **验收**　给定负值和上下限，输入小数、点击加减并到边界。屏幕按钮与实际步进一致，值只提交一次；只切布局时格式与精度相同。
- [x] <a id="r-otp-line-edit"></a>**OtpLineEdit** · `otp-line-edit` · [实现](../../../src/AtomUI.Desktop.Controls/OtpLineEdit/OtpLineEdit.cs) · [契约](../../controls/desktop/data-entry/otp-line-edit/overview.md) · 前置 [line-edit](#r-line-edit)
  - **重构**　让单一文本值、视觉槽索引、分隔符和焦点移动各自只映射一次。
  - **验收**　粘贴 123456，逐槽读取显示；按物理左右键移向屏幕相邻可编辑槽，跳过分隔符。选一位退格、补录后绑定值的字符顺序正确。
- [x] <a id="r-radio-button"></a>**RadioButton 与 RadioButtonGroup** · `radio-button` · [实现](../../../src/AtomUI.Desktop.Controls/RadioButton/RadioButtonGroup.cs) · [契约](../../controls/desktop/data-entry/radio-button/overview.md) · 前置 [effects](#r-effects)、[primitive](#r-primitive)
  - **重构**　逐项核对标记、标签、横竖组及已选项位置；按钮式组合复用首尾圆角规则。
  - **验收**　三项中一项禁用，选择中项再切向。始终只选同一业务项，焦点与标记同项，点击文字和按钮均可选，禁用项不响应。
- [x] <a id="r-rate"></a>**Rate** · `rate` · [实现](../../../src/AtomUI.Desktop.Controls/Rate/Rate.cs) · [契约](../../controls/desktop/data-entry/rate/overview.md) · 前置 [icon](#r-icon)、[primitive](#r-primitive)
  - **重构**　核对半星裁剪、指针在星内的本地坐标、键盘步长和用户提供的字符。
  - **验收**　开启半星，分别点击同一星的阅读起侧及末侧，显示与提交值相差 0.5；用键盘到相同值，再次点击验证清除策略。
- [x] <a id="r-search-edit"></a>**SearchEdit** · `search-edit` · [实现](../../../src/AtomUI.Desktop.Controls/Input/SearchEdit.cs) · [契约](../../controls/desktop/data-entry/search-edit/overview.md) · 前置 [line-edit](#r-line-edit)
  - **重构**　校准搜索按钮、清除按钮与文本槽；保持命令和 Enter 提交路径一致。
  - **验收**　输入混排查询，分别按 Enter 和点击搜索，每次回传完整原字符串一次。清除只清文本；窄宽和 RTL 下两个按钮互不遮挡。
- [x] <a id="r-select"></a>**Select** · `select` · [实现](../../../src/AtomUI.Desktop.Controls/Select/Themes/SelectTheme.axaml) · [契约](../../controls/desktop/data-entry/select/overview.md) · 前置 [input-frame](#r-input-frame)、[popup](#r-popup)、[scroll](#r-scroll)
  - **重构**　修复默认模板将已有 PopupPlacement 接到 PART_Popup。其余复核默认起始边、显式物理边、多选标签、折叠计数及清除。
  - **验收**　用第 4 节原例显式 TopEdgeAlignedRight，锚点上下有空间且内容比锚点宽。实测顶、右边对齐；打开时换向，点第二项仍选原键，删除指定标签不误删。
- [x] <a id="r-slider"></a>**Slider、SliderTrack、SliderThumb** · `slider` · [实现](../../../src/AtomUI.Desktop.Controls/Slider/Slider.cs) · [契约](../../controls/desktop/data-entry/slider/overview.md) · 前置 [primitive](#r-primitive)
  - **重构**　修正物理横向键步进，保留双手柄、轨道本地坐标、量化及方向反转职责。
  - **验收**　回放值 40、步长 5。LTR/RTL 分别搭配普通/反向，物理右键在四种情形均向屏幕右侧移动。比较鼠标点与手柄值；Home/End 为最小/最大，多手柄只动聚焦手柄。
- [x] <a id="r-time-picker"></a>**TimePicker 与 RangeTimePicker** · `time-picker` · [实现](../../../src/AtomUI.Desktop.Controls/TimePicker/TimePicker.cs) · [契约](../../controls/desktop/data-entry/time-picker/overview.md) · 前置 [picker-input](#r-picker-input)、[scroll](#r-scroll)
  - **重构**　核对时、分、秒列，范围端点切换，以及列间物理按键。数字与格式化文化继续由时间模型负责。
  - **验收**　输入 09:05 与 18:40，再用弹层跨列修改分钟。屏幕相邻列接收焦点，确认后只改选中端点；换向后值和显示列仍对应。
- [x] <a id="r-toggle-switch"></a>**ToggleSwitch** · `toggle-switch` · [实现](../../../src/AtomUI.Desktop.Controls/Switch/ToggleSwitch.cs) · [契约](../../controls/desktop/data-entry/toggle-switch/overview.md) · 前置 [effects](#r-effects)、[primitive](#r-primitive)
  - **重构**　统一开关拇指、滑轨及两端内容的所有权，按下、拖动或键盘沿用已支持的切换方式。
  - **验收**　关闭和开启各记录一次拇指中心。RTL 两状态位于相对的逻辑端，点击及空格切换一次；换向不产生额外 Checked 变化，禁用态保持。
- [x] <a id="r-transfer"></a>**ListTransfer 与 TreeTransfer** · `transfer` · [实现](../../../src/AtomUI.Desktop.Controls/Transfer/ListTransfer.cs) · [契约](../../controls/desktop/data-entry/transfer/overview.md) · 前置 [list-view](#r-list-view)、[tree-view](#r-tree-view)
  - **重构**　区分源/目标集合和面板物理位置，校对移动按钮、单向模式、过滤和树选中。
  - **验收**　选 A、C 转入目标，再过滤并移回 A。两个方向 TargetKeys 最终只含 C，箭头始终指实际目标；树模式保留节点键、展开状态和原选择规则。
- [x] <a id="r-tree-select"></a>**TreeSelect** · `tree-select` · [实现](../../../src/AtomUI.Desktop.Controls/TreeSelect/TreeSelect.cs) · [契约](../../controls/desktop/data-entry/tree-select/overview.md) · 前置 [input-frame](#r-input-frame)、[popup](#r-popup)、[tree-view](#r-tree-view)
  - **重构**　串联候选树和输入结果框，不重复解释树方向。覆盖单选、多选勾选、标签及显式 PopupPlacement。
  - **验收**　从局部 RTL 打开三层树并勾选叶子，父子联动与配置一致。切向后标签仍指同一节点，从标签删除只取消对应项。
- [x] <a id="r-upload"></a>**Upload 与上传列表** · `upload` · [实现](../../../src/AtomUI.Desktop.Controls/Upload/Upload.cs) · [契约](../../controls/desktop/data-entry/upload/overview.md) · 前置 [button](#r-button)、[image-previewer](#r-image-previewer)
  - **重构**　区分业务文件顺序、删除/预览按钮、拖放区域和进度。核对文本、图片、图片形状列表及添加槽。
  - **验收**　用受控上传源模拟进行中、完成、失败三项。换向后重试和删除各命中指定文件，预览打开同一图，进度属于原项，拖入区域只追加一次。
- [x] <a id="r-option-group"></a>**OptionButton 与 OptionButtonGroup** · `option-group` · [实现](../../../src/AtomUI.Desktop.Controls/OptionButtonGroup/OptionButton.cs) · 前置 [effects](#r-effects)、[primitive](#r-primitive)
  - **重构**　核对组内前后项、端部圆角、选中边框重叠及按钮间导航。
  - **验收**　放入短长短三个选项，在两个方向切换选中项，只有对应边框突出。点击首尾分别提交原索引，竖向排列保留上下关系。

## 数据展示（26 项）

- [x] <a id="r-avatar"></a>**Avatar 与 AvatarGroup** · `avatar` · [实现](../../../src/AtomUI.Controls/Avatar/Avatar.cs) · [契约](../../controls/desktop/data-display/avatar/overview.md) · 前置 [async-image](#r-async-image)、[popup](#r-popup)
  - **重构**　头像内容按源图朝向绘制，组内重叠、溢出数量和浮层沿阅读方向布局。
  - **验收**　用带文字的非对称头像，设置组溢出。切向后头像可正读，第一人及溢出人员对应原集合，浮层选择与命中正确。
- [x] <a id="r-badge"></a>**CountBadge、DotBadge、RibbonBadge** · `badge` · [实现](../../../src/AtomUI.Desktop.Controls/Badge/DotBadge.cs) · [契约](../../controls/desktop/data-display/badge/overview.md) · 前置 [surface](#r-surface)
  - **重构**　区分附着目标的角、数字内容和显式 Offset，审查 Start/End 彩带及其折角。
  - **验收**　在非正方形目标上测试角标和点，应用非零偏移。彩带 Start/End 各贴指定逻辑端，数字 12 正读，换向与移除目标不残留装饰。
- [x] <a id="r-calendar"></a>**Calendar 与 LunarCalendar** · `calendar` · [实现](../../../src/AtomUI.Desktop.Controls/Calendar/Calendar.cs) · [契约](../../controls/desktop/data-display/calendar/overview.md) · 前置 [date-viewer](#r-date-viewer)
  - **重构**　让节令文字、周号、范围条和月视图共用日期命中，首尾圆角按实际显示端解析。
  - **验收**　固定月份与首日，选跨周三天。RTL 首末单元、范围端帽和命中日期一致，节令和公历文字仍属于同一日，换向不触发新选择。
- [x] <a id="r-card"></a>**Card、网格、标签与动作区** · `card` · [实现](../../../src/AtomUI.Desktop.Controls/Card/Card.cs) · [契约](../../controls/desktop/data-display/card/overview.md) · 前置 [button](#r-button)、[tab-control](#r-tab-control)
  - **重构**　核对标题与 Extra、Meta 内容、操作分隔和内嵌标签条；图片保留方向。
  - **验收**　用不同宽度的两个操作和非对称封面，依次点击并切标签。动作命令对应原项，活动标签内容不变，边线、封面及标题不交叠。
- [x] <a id="r-carousel"></a>**Carousel** · `carousel` · [实现](../../../src/AtomUI.Desktop.Controls/Carousel/Carousel.cs) · [契约](../../controls/desktop/data-display/carousel/overview.md) · 前置 [icon](#r-icon)、[primitive](#r-primitive)
  - **重构**　统一次序、翻页箭头、滑动手势、指示器和过渡轨迹；循环与自动播放使用同一索引模型。
  - **验收**　显示 A/B/C，从 B 点击下一页得到 C，再回 B；用与可见翻页相同方向的手势重复。RTL 后图片不镜写，首末循环衔接，无跳两页。
- [x] <a id="r-collapse"></a>**Collapse 与 CollapseItem** · `collapse` · [实现](../../../src/AtomUI.Desktop.Controls/Collapse/Collapse.cs) · [契约](../../controls/desktop/data-display/collapse/overview.md) · 前置 [primitive](#r-primitive)
  - **重构**　定位展开图标、额外内容、点击范围和内容裁剪；手风琴模式保留已展开项身份。
  - **验收**　两项中展开第二项，换向后正文仍为第二项。点击图标、标题和额外按钮各走对应动作，禁用项与手风琴互斥规则有效。
- [x] <a id="r-data-grid"></a>**DataGrid 主表与虚拟化** · `data-grid` · [实现](../../../src/AtomUI.Desktop.Controls.DataGrid/DataGrid.Virtualization.cs) · [契约](../../controls/desktop/data-display/data-grid/overview.md) · 前置 [primitive](#r-primitive)、[scroll](#r-scroll)
  - **重构**　统一视口、滚动坐标、已实现列/行与可访问单元的身份；下列 DataGrid 分项按同一组数据交付。
  - **验收**　以字段键 A–F、稳定行键、窄视口和可回收行做基线。切向、滚动到末端再回来，格内值、当前单元、列头和命中均指向同一行键/字段键。
- [x] <a id="r-descriptions"></a>**Descriptions** · `descriptions` · [实现](../../../src/AtomUI.Desktop.Controls/Descriptions/Descriptions.cs) · [契约](../../controls/desktop/data-display/descriptions/overview.md) · 前置 [grid](#r-grid)
  - **重构**　校准标签、内容、冒号、跨度和带边框布局，非 Visual 的项目继续跟随所属容器。
  - **验收**　三列含跨两列项目，分别切向和切竖排。标签始终对应原值，边线无缺口，断点换列时没有落单标签。
- [x] <a id="r-empty"></a>**Empty** · `empty` · [实现](../../../src/AtomUI.Desktop.Controls/Empty/Empty.cs) · [契约](../../controls/desktop/data-display/empty/overview.md) · 前置 [async-image](#r-async-image)
  - **重构**　保留预设图及自定义图形方向，核对标题、描述、页脚及其文字流。
  - **验收**　空状态放入自定义带字图片和按钮。两方向图片均正读，按钮可点击；关闭描述后垂直间距及居中契约成立。
- [x] <a id="r-expander"></a>**Expander** · `expander` · [实现](../../../src/AtomUI.Desktop.Controls/Expander/Expander.cs) · [契约](../../controls/desktop/data-display/expander/overview.md) · 前置 [primitive](#r-primitive)
  - **重构**　区分 ExpandDirection、图标位置和真实展开轴，保留边框及触发方式。
  - **验收**　按支持的水平和垂直展开边各开合一次，内容从约定边出现。切向时 IsExpanded 不变，点击标题与图标遵循 TriggerType。
- [x] <a id="r-group-box"></a>**GroupBox** · `group-box` · [实现](../../../src/AtomUI.Desktop.Controls/GroupBox/GroupBox.cs) · [契约](../../controls/desktop/data-display/group-box/overview.md) · 前置 [primitive](#r-primitive)
  - **重构**　校对 HeaderTitlePosition 的物理左/中/右与边框开口，同步标题图形和文字。
  - **验收**　分别设三种位置，使用长标题及非对称图标。两方向开口均包住标题，明确 Left/Right 落在对应物理边，内容可聚焦。
- [x] <a id="r-image-previewer"></a>**单图与图组预览** · `image-previewer` · [实现](../../../src/AtomUI.Desktop.Controls/ImagePreviewer/ImagePreviewer.cs) · [契约](../../controls/desktop/data-display/image-previewer/overview.md) · 前置 [async-image](#r-async-image)、[modal](#r-modal)
  - **重构**　区分阅读导航与图片自身旋转、缩放、平移、翻转。核对覆盖层工具栏、图片序号和关闭焦点。
  - **验收**　带字原图初始方向正读，方向切换不改变缩放、旋转和图像身份。下一张及上一张保持原集合次序，显式翻转只生效一次，关闭返回原缩略图。
- [x] <a id="r-info-flyout"></a>**FlyoutHost、Flyout 与专用呈现器** · `info-flyout` · [实现](../../../src/AtomUI.Desktop.Controls/Flyouts/FlyoutHost.cs) · [契约](../../controls/desktop/data-display/info-flyout/overview.md) · 前置 [popup](#r-popup)、[scroll](#r-scroll)
  - **重构**　按 owner 传递上下文，分别检查内容、MenuFlyout、TreeViewFlyout 的箭头、阴影与嵌套菜单。
  - **验收**　同一局部 RTL 触发器依次打开三种浮层。各自内容继承局部方向，菜单与树点中原项；打开时换向、贴边避让、关闭和再次打开均对应当前 owner。
- [x] <a id="r-list-box"></a>**ListBox 与 ListBoxItem** · `list-box` · [实现](../../../src/AtomUI.Desktop.Controls/ListBox/ListBox.cs) · [契约](../../controls/desktop/data-display/list-box/overview.md) · 前置 [scroll](#r-scroll)
  - **重构**　校对选择指示、文本、空状态、行宽与单/多选。
  - **验收**　列表中长短行混排，左右/中间三处命中同一行；选中两项后切向、滚动离开再返回，选中键和标记仍一致。
- [x] <a id="r-list-view"></a>**ListView 与分组项** · `list-view` · [实现](../../../src/AtomUI.Desktop.Controls/ListView/ListView.cs) · [契约](../../controls/desktop/data-display/list-view/overview.md) · 前置 [scroll](#r-scroll)
  - **重构**　核对组头、普通项、分页入口和滚动定位。维持集合视图的排序、过滤、分组身份。
  - **验收**　分页列表中筛选后展开一组并切向；当前页、组头对应关系和点中的项正确，滚回后长行尾部仍可交互。
- [x] <a id="r-qr-code"></a>**QRCode** · `qr-code` · [实现](../../../src/AtomUI.Desktop.Controls/QRCode/QRCode.cs) · [契约](../../controls/desktop/data-display/qr-code/overview.md) · 前置 [text-block](#r-text-block)
  - **重构**　将编码图形视作固定方向的内容，分别处理状态覆盖层与其操作布局。
  - **验收**　同一内容比较两方向的模块矩阵与定位图案，并解码回原字符串。Loading/Expired 状态覆盖正确，刷新按钮点击只触发一次。
- [x] <a id="r-segmented"></a>**Segmented 与 SegmentedItem** · `segmented` · [实现](../../../src/AtomUI.Desktop.Controls/Segmented/Segmented.cs) · [契约](../../controls/desktop/data-display/segmented/overview.md) · 前置 [icon](#r-icon)、[primitive](#r-primitive)
  - **重构**　让选中滑块、焦点移动和选项布局消费同一最终矩形。
  - **验收**　三个不等宽项选择第二项，切向并点击两端。滑块始终覆盖选中项；横向键指向屏幕相邻项，竖排上下次序保留。
- [x] <a id="r-statistic"></a>**Statistic、计数动画与计时** · `statistic` · [实现](../../../src/AtomUI.Desktop.Controls/Statistic/Statistic.cs) · [契约](../../controls/desktop/data-display/statistic/overview.md) · 前置 [text-block](#r-text-block)
  - **重构**　排查数值前后修饰、分组和后缀的布局；数字字串和时间进度由原文化/计时源产生。
  - **验收**　用负数、千分位与单位，固定文化换向。数字顺序与值一致，前后饰位于其语义位置，运行中换向计数不跳回起点。
- [x] <a id="r-tag"></a>**Tag、CheckableTag 与组** · `tag` · [实现](../../../src/AtomUI.Desktop.Controls/Tag/Tag.cs) · [契约](../../controls/desktop/data-display/tag/overview.md) · 前置 [button](#r-button)
  - **重构**　核对图标、关闭区、可选项标记及组换行，业务身份不依赖视觉索引。
  - **验收**　三项中关闭一个并选中另一个，方向往返后关闭事件和组选值对应原键；窄宽换行后关闭图标与正文各自命中。
- [x] <a id="r-timeline"></a>**Timeline 与 TimelineItem** · `timeline` · [实现](../../../src/AtomUI.Desktop.Controls/Timeline/Timeline.cs) · [契约](../../controls/desktop/data-display/timeline/overview.md) · 前置 [primitive](#r-primitive)
  - **重构**　区分 IsReverse 的时间序、模式的逻辑侧和指示线连接；尾项、Pending 及自定义图标使用同一序列。
  - **验收**　A/B/C 加 Pending，在 LTR/RTL 分别切换 Reverse；只有显式 Reverse 改变事件次序，连接线与相邻项接续，标签和内容属于同一项。
- [x] <a id="r-tooltip"></a>**ToolTip、附着提示与溢出提示** · `tooltip` · [实现](../../../src/AtomUI.Desktop.Controls/Tooltip/OverflowTip.cs) · [契约](../../controls/desktop/data-display/tooltip/overview.md) · 前置 [popup](#r-popup)、[scroll](#r-scroll)
  - **重构**　跟随实际触发/定位目标的作用域，分别处理默认方向、显式位置与显示延迟。
  - **验收**　在异向子树中悬停被截断文字，固定鼠标位置。换向后内容和箭尖贴原目标，移开后按约定关闭，完整文字不过度弹出。
- [x] <a id="r-tour"></a>**Tour、步骤和遮罩** · `tour` · [实现](../../../src/AtomUI.Desktop.Controls/Tour/Tour.cs) · [契约](../../controls/desktop/data-display/tour/overview.md) · 前置 [popup](#r-popup)、[surface](#r-surface)
  - **重构**　让镂空区域、实际 target、内容卡与步骤导航在同一根坐标解释方向。
  - **验收**　混合局部方向的两个目标依次推进、返回；镂空及命中始终属于活动目标。打开中滚动、切向，步骤索引与目标身份不变。
- [x] <a id="r-tree-view"></a>**TreeView、TreeViewItem 与浮动树** · `tree-view` · [实现](../../../src/AtomUI.Desktop.Controls/TreeView/TreeView.cs) · [契约](../../controls/desktop/data-display/tree-view/overview.md) · 前置 [scroll](#r-scroll)、[surface](#r-surface)
  - **重构**　排查缩进线、展开键、图标、整行 hover、拖动预览与落点位置。
  - **验收**　三层树中 RTL 向左展开、向右返回父项；保留高度限制和嵌套滚动，行首中末悬停一致。拖同一节点到指定父项后结构和预览一致。
- [x] <a id="r-ellipsis"></a>**Ellipsis 共享抽象** · `ellipsis` · [实现](../../../src/AtomUI.Controls/Ellipsis/AbstractEllipsis.cs) · 前置 [text-block](#r-text-block)
  - **重构**　检查 Start/End/Middle 截断的逻辑字符范围、展开操作位置和自绘文本方向。
  - **验收**　固定两行宽度，用含组合字符的混排文本，三种截断保留约定文字端；点击展开命中真实操作区，收起后回到原文本与行数。
- [x] <a id="r-marquee"></a>**MarqueeLabel** · `marquee` · [实现](../../../src/AtomUI.Desktop.Controls/MarqueeLabel/MarqueeLabel.cs) · 前置 [text-block](#r-text-block)
  - **重构**　核对自绘文字流、运动方向、裁剪窗口和启动/停止状态，复用本地段落布局。
  - **验收**　短文本静止，长混排文本能够完整进入视口且可正读；换向后轨迹连续或按既定策略重启，卸载后停止绘制。
- [x] <a id="r-async-image"></a>**AsyncImage** · `async-image` · [实现](../../../src/AtomUI.Controls/ImageLoading/AsyncImage.cs) · 前置 [core](#r-core)
  - **重构**　保护源图方向，只让宿主对齐和内容范围随布局变化，核对获取/失败/替换时的显示归属。
  - **验收**　加载带字的非对称图，RTL 下原像素朝向保持；先请求 A 再请求 B，换向后完成 A 不覆盖 B，失败占位正确。

## 反馈与窗口（15 项）

- [x] <a id="r-alert"></a>**Alert** · `alert` · [实现](../../../src/AtomUI.Desktop.Controls/Alert/Alert.cs) · [契约](../../controls/desktop/feedback/alert/overview.md) · 前置 [button](#r-button)
  - **重构**　核对状态图、标题/说明、操作及关闭入口；长文在窄宽度下按段落方向换行。
  - **验收**　显示含链接的多行提示并换向。两个边缘均可命中对应操作，点关闭只关闭本条，键盘焦点回到原链路。
- [x] <a id="r-drawer"></a>**Drawer** · `drawer` · [实现](../../../src/AtomUI.Desktop.Controls/Drawer/Drawer.cs) · [契约](../../controls/desktop/feedback/drawer/overview.md) · 前置 [surface](#r-surface)
  - **重构**　保留公开物理边，分别核对局部与窗口宿主、遮罩、推移方向和进退场。
  - **验收**　以 Right、Left 分别从局部 RTL 及 LTR 根打开。面板贴指定物理边，宽度一致，点内容不误关，点遮罩按策略关闭；切向不重建内容。
- [x] <a id="r-message"></a>**Message 与 WindowMessageManager** · `message` · [实现](../../../src/AtomUI.Desktop.Controls/Message/MessageCard.cs) · [契约](../../controls/desktop/feedback/message/overview.md) · 前置 [feedback-stack](#r-feedback-stack)
  - **重构**　核对消息卡的图标、排版、动作和同窗的堆叠，复用共享反馈层。
  - **验收**　两个窗口分别显示带关闭操作的消息。换向后能关闭指定消息，剩余消息按原顺序移动，手工关闭与超时不会重复触发。
- [x] <a id="r-modal"></a>**Dialog 与按钮区** · `modal` · [实现](../../../src/AtomUI.Desktop.Controls/Dialog/Dialog.cs) · [契约](../../controls/desktop/feedback/modal/overview.md) · 前置 [surface](#r-surface)
  - **重构**　核对窗口/覆盖层两种宿主的标题、默认/取消按钮、拖动或调整大小及关闭后焦点。
  - **验收**　从相反方向的容器打开有两个结果按钮的对话框，切向时保留编辑值与模态焦点；Enter/Esc 返回约定结果，关闭后焦点回到原 owner。
- [x] <a id="r-message-box"></a>**MessageBox** · `message-box` · [实现](../../../src/AtomUI.Desktop.Controls/MessageBox/MessageBox.cs) · 前置 [modal](#r-modal)
  - **重构**　单独检查预设按钮组、状态图形、默认焦点和 DialogResult，复用 Dialog 的宿主。
  - **验收**　打开带确认与取消的消息框，分别用键盘及点击作答。两方向的按钮文案与返回值对应，回到调用窗口。
- [x] <a id="r-notification"></a>**Notification 与 WindowNotificationManager** · `notification` · [实现](../../../src/AtomUI.Desktop.Controls/Notifications/NotificationCard.cs) · [契约](../../controls/desktop/feedback/notification/overview.md) · 前置 [feedback-stack](#r-feedback-stack)
  - **重构**　保持物理屏幕角落契约，调整卡片正文、关闭/操作按钮及进度条方向。
  - **验收**　指定两个不同位置分别发送通知，切向后仍在指定角落。点某卡的操作只收到该卡参数，超时进度与关闭顺序正确。
- [x] <a id="r-popup-confirm"></a>**PopupConfirm** · `popup-confirm` · [实现](../../../src/AtomUI.Desktop.Controls/PopupConfirm/PopupConfirm.cs) · [契约](../../controls/desktop/feedback/popup-confirm/overview.md) · 前置 [button](#r-button)、[info-flyout](#r-info-flyout)
  - **重构**　保持确认/取消的语义，核对窄内容时按钮次序、默认焦点和箭尖。
  - **验收**　靠边锚点打开，切向后确认和取消各测试一次。仅相应结果回调，点击框内不误触外部，关闭回到发起控件。
- [x] <a id="r-progress-bar"></a>**线形、分段、圆形与仪表盘进度** · `progress-bar` · [实现](../../../src/AtomUI.Desktop.Controls/ProgressBar/ProgressBar.cs) · [契约](../../controls/desktop/feedback/progress-bar/overview.md) · 前置 [primitive](#r-primitive)
  - **重构**　分清横向填充起点、竖向轴和圆弧缺口/角度配置，协调百分比文字及成功段。
  - **验收**　设 0、25、100，验证线形和分段从约定端填充，竖向上下关系正确。圆形和仪表盘的缺口及百分比遵守显式配置，方向切换不改 Value。
- [x] <a id="r-result"></a>**Result** · `result` · [实现](../../../src/AtomUI.Desktop.Controls/Result/Result.cs) · [契约](../../controls/desktop/feedback/result/overview.md) · 前置 [async-image](#r-async-image)
  - **重构**　核对状态图、长标题、附加操作和自定义图片的方向边界。
  - **验收**　测试成功和错误两种结果，使用两个不同命令按钮。LTR/RTL 文本可读、图片朝向正确，每次点击仅触发对应命令。
- [x] <a id="r-skeleton"></a>**Skeleton 与占位变体** · `skeleton` · [实现](../../../src/AtomUI.Desktop.Controls/Skeleton/Skeleton.cs) · [契约](../../controls/desktop/feedback/skeleton/overview.md) · 前置 [primitive](#r-primitive)
  - **重构**　为头像、按钮、输入、标题、段落、图片和自定义节点核对占位起始边、扫描动效及真实内容替换。
  - **验收**　非对称三行文字、头像和末行短占位在 RTL 起始端对齐；切换加载状态后真实内容取得相同布局约束，关闭动效后仍可正确切换。
- [x] <a id="r-spin"></a>**Spin 与 SpinIndicator** · `spin` · [实现](../../../src/AtomUI.Desktop.Controls/Spin/Spin.cs) · [契约](../../controls/desktop/feedback/spin/overview.md) · 前置 [primitive](#r-primitive)
  - **重构**　分别处理指示器图形、提示文字、蒙层尺寸和嵌套内容原有交互策略。
  - **验收**　给子内容显式 LTR，在 RTL 外层启动并停止 Spin。蒙层覆盖真实区域，提示可读；停止后键盘和鼠标可操作同一内容，无残留遮挡。
- [x] <a id="r-watermark"></a>**Watermark** · `watermark` · [实现](../../../src/AtomUI.Controls/Watermark/Watermark.cs) · [契约](../../controls/desktop/feedback/watermark/overview.md) · 前置 [text-block](#r-text-block)
  - **重构**　区分平铺几何、显式 IsMirrorUsed 与文字或图像的固有朝向。
  - **验收**　用含 ABC 的文字和非对称图，切换宿主方向后检查字形、间距及旋转。显式镜像按配置只作用一次；底层控件仍能被点中。
- [x] <a id="r-window"></a>**Window、ReactiveWindow 与绘制装饰** · `window` · [实现](../../../src/AtomUI.Desktop.Controls/Window/Window.cs) · [契约](../../controls/desktop/window/window/overview.md) · 前置 [core](#r-core)、[surface](#r-surface)
  - **重构**　普通根接全局值。客户区阴影、拖动和调整大小使用物理边，平台装饰与内容方向分别处理。
  - **验收**　多窗口运行时切向，局部覆盖保留；真实窗口从四边拖改尺寸，指针处仍是同一条物理边。切全屏再退出，内容裁剪、焦点和标题栏恢复。
- [x] <a id="r-window-title-bar"></a>**WindowTitleBar 与标题栏按钮** · `window-title-bar` · [实现](../../../src/AtomUI.Desktop.Controls/WindowTitleBar/WindowTitleBar.cs) · [契约](../../controls/desktop/window/window-title-bar/overview.md) · 前置 [window](#r-window)
  - **重构**　核对标题对齐、左右附加槽、Logo、拖动空白和平台窗口按钮区域。
  - **验收**　放两个不同命令按钮与长标题，换向并缩窄。点击分别执行原命令，拖动空白可移动窗口，按钮不充当拖动区，原生窗口按钮遵守当前平台布局。
- [x] <a id="r-splash"></a>**Splash、SplashWindow 与进度条** · `splash` · [实现](../../../src/AtomUI.Controls/Splash/Splash.cs) · 前置 [core](#r-core)
  - **重构**　区分启动提交前第一帧和提交后窗口方向。核对启动偏好的交接时机并记录实际可保证的首帧。
  - **验收**　以已保存 RTL 启动并观察第一帧、进度及主窗口首帧。若当前版本的预提交首帧仍走独立策略，单独标为待验或待决；主窗口必须遵循启动设置，不用后续重排冒充首帧。

## DataGrid 分项（5 项）

- [x] <a id="r-dg-header"></a>**列头、分组列头与列宽拖柄** · `dg-header` · [实现](../../../src/AtomUI.Desktop.Controls.DataGrid/Column/DataGridColumnHeadersPresenter.cs) · 前置 [data-grid](#r-data-grid)
  - **重构**　统一表头、拖柄、排序指示、挪列插标和叶列的视觉坐标，按字段键保持列身份。
  - **验收**　A–F 中隐藏 C、给 D 长标题，拖 D 到 B 旁再拖宽。表头、分组跨度和单元边缘重合；点排序只改 D，拖柄按屏幕位移改变目标列宽。
- [x] <a id="r-dg-frozen"></a>**冻结列与边缘阴影** · `dg-frozen` · [实现](../../../src/AtomUI.Desktop.Controls.DataGrid/Column/DataGridFrozenColumnShadow.cs) · 前置 [dg-header](#r-dg-header)
  - **重构**　根据现有 LeftFrozenColumnCount、RightFrozenColumnCount 物理契约核对冻结区、裁剪、层级和边缘阴影。
  - **验收**　分别固定左 1 右 2，双向滚过中间列。冻结区不漂移、不遮住相邻可点击列；阴影在实际可滚动边出现，滚到底按内容边界消失。
- [x] <a id="r-dg-edit"></a>**单元格、键盘、编辑与剪贴板** · `dg-edit` · [实现](../../../src/AtomUI.Desktop.Controls.DataGrid/DataGrid.Keyboard.cs) · 前置 [data-grid](#r-data-grid)
  - **重构**　拆分网格导航与单元编辑器的光标，核对物理左右、隐藏列、选择扩展和复制列序。
  - **验收**　从中列按左右键移动到屏幕相邻可见列。编辑混排文本时箭头先移动光标；提交只改该字段，Esc 还原，复制选择区按已约定列序产出。
- [x] <a id="r-dg-row"></a>**行头、行分隔、选中、详情与重排** · `dg-row` · [实现](../../../src/AtomUI.Desktop.Controls.DataGrid/DataGrid.RowReorder.cs) · 前置 [data-grid](#r-data-grid)
  - **重构**　核对行头、展开器、选择控件、操作列与行拖柄的命中和分隔端点。
  - **验收**　勾选第 2 行、展开详情、拖至第 4 行附近。核对稳定行键、插入侧、详情 owner 和复选状态；滚动回收后不留旧分隔/指示。
- [x] <a id="r-dg-filter"></a>**列筛选浮层** · `dg-filter` · [实现](../../../src/AtomUI.Desktop.Controls.DataGrid/Column/DataGridColumnHeader.Filter.cs) · 前置 [dg-header](#r-dg-header)、[popup](#r-popup)
  - **重构**　维护列头 owner 与菜单式、树形式筛选的局部方向、键盘返回和弹层定位。
  - **验收**　给两个字段设置不同条件，分别从贴边列头打开筛选，切向后提交一个条件。只影响对应字段，图标与结果同步，焦点返回原列头。

## Gallery 底座与应用验收（7 项）

- [x] <a id="r-gal-shell"></a>**Gallery 根壳、窗口标题栏、工作区与导航** · `gal-shell` · [实现](../../../src/AtomUI.Toolkits.GalleryBase/Shell/GalleryWorkspaceViewModel.cs) · 前置 [core](#r-core)、[window-title-bar](#r-window-title-bar)
  - **重构**　全局三态选择器绑定同一设置对象。桌面壳、浏览器壳依各自实际宿主传递方向；独立路由与布局状态。
  - **验收**　在设置中保留中文并切 RTL，进入控件页、切换导航、打开新窗口。当前语言与路由保持；恢复跟随语言正确。Browser 壳单列其支持的默认根/Overlay 检查。
- [x] <a id="r-gal-show"></a>**ShowCase 容器、标题、固定标签与演示布局** · `gal-show` · [实现](../../../src/AtomUI.Toolkits.GalleryBase/Controls/GalleryShowCaseHost.cs) · 前置 [gal-shell](#r-gal-shell)
  - **重构**　检查预览卡、按钮、瀑布布局、固定标签、可读文字和滚动目标；保留本地 LTR 示例区。
  - **验收**　在窄宽页滚到中段并选择示例，换向后固定标签仍指当前项、按钮可点击；独立 LTR 示例与外围 RTL 同屏成立。
- [x] <a id="r-gal-code"></a>**代码查看器、搜索与源码抽屉** · `gal-code` · [实现](../../../src/AtomUI.Toolkits.GalleryBase/Controls/GalleryCodeViewer.cs) · 前置 [gal-shell](#r-gal-shell)
  - **重构**　让外框、搜索和关闭遵循 UI 方向，代码正文可显式 LTR。解除搜索/抽屉的旧宿主订阅。
  - **验收**　在 RTL 壳内查找含括号的代码，跳到第二个匹配并复制，结果与原文一致。切向时抽屉继续显示同一段代码，关闭后能回到打开按钮。
- [x] <a id="r-gal-zoom"></a>**ShowCase 缩放与覆盖层** · `gal-zoom` · [实现](../../../src/AtomUI.Toolkits.GalleryBase/Controls/ShowCaseZoomOverlay.cs) · 前置 [gal-shell](#r-gal-shell)
  - **重构**　核对缩放舞台、以实际目标定位的放大层及返还焦点。
  - **验收**　从 RTL 中的 LTR 示例放大，在左右两端点中同一目标，关闭后回原示例，缩放/换向没有重复翻转。
- [x] <a id="r-gal-sem"></a>**SemanticPartPreview 与高亮装饰** · `gal-sem` · [实现](../../../src/AtomUI.Toolkits.GalleryBase/Controls/SemanticParts/SemanticPartPreview.cs) · 前置 [gal-shell](#r-gal-shell)
  - **重构**　使专用 Style 命中目标不受方向影响，用真实目标到表面的变换绘制高亮。
  - **验收**　预览普通模板部件和跨根弹层部件，换向后矩形包住对应目标；切换部件/卸载旧页后原高亮消失，使用生成的专用 Style 验其 Setter。
- [x] <a id="r-gal-assets"></a>**图标与配色预览** · `gal-assets` · [实现](../../../src/AtomUI.Toolkits.GalleryBase/Controls/IconGallery.axaml.cs) · 前置 [gal-shell](#r-gal-shell)
  - **重构**　检查图标项、颜色列表和复制入口的布局与内容保真。
  - **验收**　在 RTL 壳内选择不对称图标和第二个色块，预览、复制的资源名和色值与源项一致。返回再进入，选择指示归正确项。
- [x] <a id="r-gal-pages"></a>**Gallery 产品示例与示例内专用控件** · `gal-pages` · [实现](../../../controlgallery/AtomUIGallery/ShowCases/ShowCaseRegister.cs) · 前置 [gal-show](#r-gal-show)
  - **重构**　把每个现有 ShowCase 作为同名控件任务的正常入口；表单专用编辑器、窗口样例、Tour 按钮及独立溢出 Popup 同样按场景取证。
  - **验收**　每个控件族记录其正常入口。无独立页面者使用本表的消费宿主或临时窗口。额外验证表单金额/区号、窗口装饰及可搜索标签溢出项在切向后仍提交原业务值。

## 类型与任务覆盖核对

共 1578 个源码类型，其中 Visual 派生 1572 个、非 Visual 的 FlyoutBase 派生 6 个。843 个生成图标使用同一绘制路径，由图标任务统一签收。宿主示例、抽象类、内部类型及生成字形均计入源码类型数。独立产品控件的入口数以文档目录另计。

| 源码项目 | 类型数 |
| --- | ---: |
| `AtomUI.Controls` | 132 |
| `AtomUI.Controls.Shared` | 1 |
| `AtomUI.Core` | 4 |
| `AtomUI.Desktop.Controls` | 394 |
| `AtomUI.Desktop.Controls.ColorPicker` | 22 |
| `AtomUI.Desktop.Controls.DataGrid` | 34 |
| `AtomUI.Icons.AntDesign` | 844 |
| `AtomUI.Toolkits.GalleryBase` | 30 |
| `AtomUIGallery` | 116 |
| `AtomUIGallery.Browser` | 1 |

按项目和类型声明去重，partial 分片归同一个类型。盘点读取运行时项目和 Gallery 的 C# 基类链，交叉核对现有构建产物，再检查 AXAML 中额外的模板目标。项目内译码器、模型和设计语言 Token 规则通过消费任务验收。独立控件包 Extras 的当前注册入口见 [Extras 注册](../../../src/AtomUI.Desktop.Controls.Extras/ThemeManagerBuilderExtensions.cs)。

<details>
<summary>展开类型归属索引（含内部部件和仅 AXAML 提供的目标）</summary>

| 任务 | 源码类型数 | 公共类型及抽象基类 | 内部部件与宿主主题 |
| --- | ---: | --- | --- |
| [core](#r-core) | 0 | — | ApplicationScope、语言资源与应用设置 |
| [popup](#r-popup) | 2 | `Popup` | `PopupSurface`、宿主主题：`OverlayPopupHost`、`PopupRoot` |
| [surface](#r-surface) | 10 | `AbstractArrowDecoratedBox`、`ArrowIndicator`、`ScopeAwareAdornerLayer`、`ScopeAwareOverlayLayer`、`ScopeAwareOverlayLayerPanel`、`ArrowDecoratedBox` | `ContentPresentationLayer`、`TopLevelPresentationLayer`、`ShadowsAwareContainer`、`PopupFrameRenderer` |
| [scroll](#r-scroll) | 11 | `AbstractScrollBar`、`AbstractScrollBarThumb`、`AbstractScrollViewer`、`ScrollBar`、`ScrollBarThumb`、`ScrollViewer` | `ScrollBarRepeatButton`、`VirtualizingStackPanel`、`IndicatorScrollBar`、`IndicatorScrollBarThumb`、`IndicatorScrollViewer` |
| [input-frame](#r-input-frame) | 9 | `CandidateList`、`CandidateListItem` | `InputAccessoryDockPanel`、`InputAccessoryPanel`、`AddOnContentPresenter`、`AddOnDecoratedBox`、`AddOnDecoratedBoxContentFrame`、`InputControlFrame`、`CandidateVirtualizingStackPanel` |
| [picker-input](#r-picker-input) | 4 | `InfoPickerInput`、`RangeInfoPickerInput` | `InfoPickerTextBox`、`PickerClearUpButton` |
| [feedback-stack](#r-feedback-stack) | 4 | — | `FeedbackStackPanel`、`FeedbackStackPresenter`、`FeedbackStackTransitionSnapshotHost`、`WindowFeedbackLayer` |
| [primitive](#r-primitive) | 6 | `AdaptiveSpacingDockPanel`、`ContentViewport`、`DashedBorder`、`PixelAlignedBorder`、`Thumb` | `MotionBitmapGhostControl` |
| [theme-host](#r-theme-host) | 1 | `ThemeConfigProvider` | 宿主主题：`EmbeddableControlRoot`、`HeaderedContentControl`、`ItemsControl`、`TransitioningContentControl` |
| [effects](#r-effects) | 3 | — | `WaveOutline`、`RippleVisual`、`InteractionEffectAdorner` |
| [breakpoint](#r-breakpoint) | 1 | `MediaBreakPointIndicator` | — |
| [design-themes](#r-design-themes) | 0 | — | 使用已注册的模板与主题资源 |
| [button](#r-button) | 9 | `AbstractButton`、`AbstractHyperLinkButton`、`AbstractIconButton`、`AbstractToggleIconButton`、`SimpleButton`、`Button`、`HyperLinkButton`、`IconButton`、`ToggleIconButton` | — |
| [icon](#r-icon) | 848 | `IconPresenter`、`IconTemplatePresenter`、`Icon`、`AntDesignIcon`、843 个生成字形（[类型目录](../../../src/AtomUI.Icons.AntDesign/AntDesignIconCatalog.g.cs)） | `SizeTypeAwareIconPresenter`、宿主主题：`PathIcon` |
| [text-block](#r-text-block) | 4 | `HighlightableTextBlock`、`HyperLinkTextBlock`、`SelectableTextBlock`、`TextBlock` | 宿主主题：`TextSelectionHandle` |
| [separator](#r-separator) | 4 | `AbstractSeparator`、`SeparatorRail`、`Separator`、`VerticalSeparator` | — |
| [split-button](#r-split-button) | 1 | `SplitButton` | — |
| [float-button](#r-float-button) | 13 | `AbstractBackTopFloatButton`、`AbstractBackTopFloatButtonHost`、`AbstractFloatButton`、`AbstractFloatButtonHost`、`BackTopFloatButton`、`BackTopFloatButtonHost`、`FloatButton`、`FloatButtonGroup`、`FloatButtonGroupHost`、`FloatButtonHost` | `BackTopProgressRing`、`FloatButtonSeparatorLayer`、`FloatButtonItemsControl` |
| [flex-panel](#r-flex-panel) | 1 | `FlexPanel` | — |
| [grid](#r-grid) | 2 | `Col`、`Row` | — |
| [space](#r-space) | 6 | `AbstractSpace`、`CompactSpace`、`CompactSpaceAddOn`、`CompactSpaceFiller`、`Space` | `CompactSpaceItem` |
| [masonry](#r-masonry) | 2 | `Masonry` | `MasonryPanel` |
| [splitter](#r-splitter) | 4 | `Splitter` | `SplitterDragBar`、`SplitterHandle`、`SplitterPanel` |
| [split-view](#r-split-view) | 1 | `SplitView` | — |
| [adorner-layer](#r-adorner-layer) | 1 | — | `FocusOutlineAdorner`、宿主主题：`AdornerLayer` |
| [border-beam](#r-border-beam) | 2 | `BorderBeam` | `BorderBeamPresenter` |
| [breadcrumb](#r-breadcrumb) | 3 | `Breadcrumb`、`BreadcrumbItem` | `BreadcrumbItemsPanel` |
| [button-spinner](#r-button-spinner) | 4 | `ButtonSpinner` | `ButtonSpinnerContentPanel`、`ButtonSpinnerDecoratedBox`、`ButtonSpinnerHandle` |
| [combo-box](#r-combo-box) | 5 | `ComboBox`、`ComboBoxItem` | `ComboBoxHandle`、`ComboBoxTextBox`、`ComboBoxVirtualizingStackPanel` |
| [dropdown-button](#r-dropdown-button) | 1 | `DropdownButton` | — |
| [menu](#r-menu) | 6 | `ContextMenu`、`Menu`、`MenuItem`、`MenuItemGroup`、`MenuSeparator` | `MenuPopupScrollHost` |
| [nav-menu](#r-nav-menu) | 9 | `BaseNavMenuItemHeader`、`HorizontalNavMenuItemHeader`、`InlineNavMenuItemHeader`、`NavMenu` | `NavMenuDividerItem`、`NavMenuGroupItem`、`NavMenuItem`、`NavMenuPopupFrame`、`VerticalNavMenuItemHeader` |
| [pagination](#r-pagination) | 8 | `AbstractPagination`、`Pagination`、`SimplePagination` | `PageSizeComboBoxItem`、`PaginationNav`、`PaginationNavItem`、`QuickJumpEdit`、`QuickJumperBar` |
| [steps](#r-steps) | 12 | `AbstractSteps`、`AbstractStepsItem`、`Steps`、`StepsItem` | `DefaultStepsItem`、`StepsItemIndicator`、`StepsItemLayoutPanel`、`StepsItemSectionPanel`、`StepsNavigationArrow`、`StepsPanel`、`StepsPanelArrow`、`StepsPanelItemFrame` |
| [tab-control](#r-tab-control) | 13 | `AbstractTabControl`、`AbstractTabItem`、`BaseTabControl`、`CardTabControl`、`TabControl`、`TabItem` | `DefaultTabItem`、`TabOverflowEdgeIndicator`、`TabOverflowMenu`、`TabOverflowMenuItem`、`TabsContainerPanel`、`TabScrollContentPresenter`、`TabScrollViewer` |
| [tab-strip](#r-tab-strip) | 5 | `AbstractTabStrip`、`BaseTabStrip`、`CardTabStrip`、`TabStrip`、`TabStripItem` | — |
| [auto-complete](#r-auto-complete) | 8 | `AbstractAutoComplete`、`AutoComplete`、`AutoCompleteSearchEdit`、`AutoCompleteTextArea`、`CompactSpaceAwareAutoComplete` | `AutoCompleteLineEditBox`、`AutoCompleteSearchEditBox`、`AutoCompleteTextAreaBox` |
| [cascader](#r-cascader) | 8 | `Cascader`、`CascaderView`、`CascaderViewItem` | `CascaderAddOnDecoratedBox`、`CascaderViewFilterList`、`CascaderViewFilterListItem`、`CascaderViewFrame`、`CascaderViewLevelList` |
| [check-box](#r-check-box) | 7 | `AbstractCheckBox`、`AbstractCheckBoxGroup`、`CheckBox`、`CheckBoxGroup` | `CheckBoxIndicator`、`AbstractCheckBoxItemsControl`、`CheckBoxItemsControl` |
| [color-picker](#r-color-picker) | 17 | `AbstractColorPicker`、`AbstractColorPickerView`、`ColorPicker`、`ColorPickerView` | `AbstractColorPickerSliderTrack`、`AbstractColorSlider`、`ColorBlock`、`ColorPickerCollapse`、`ColorPickerInput`、`ColorPickerPaletteGroup`、`ColorPickerPopupRootFrame`、`ColorPickerSliderTrack`、`ColorSlider`、`ColorSliderThumb`、`ColorSliderTrackButton`、`ColorSpectrum`、`PaletteColorItem` |
| [gradient](#r-gradient) | 5 | `GradientColorPicker`、`GradientColorPickerView` | `GradientColorPickerTrack`、`GradientColorSlider`、`GradientColorSliderThumb` |
| [date-picker](#r-date-picker) | 6 | `DatePicker`、`RangeDatePicker` | `DatePickerPresenter`、`DateTimePairPanel`、`DualMonthArrowDecoratedBox`、`RangeDatePickerPresenter` |
| [date-viewer](#r-date-viewer) | 5 | `DateViewer`、`RangeDateViewer` | `DatePanel`、`DateViewerCell`、`DateViewerHeader` |
| [form](#r-form) | 11 | `AbstractForm`、`AbstractFormItem`、`FormValidateFeedback`、`Form`、`FormActionsItem`、`FormItem`、`FormItemDecorator`、`ResetButton`、`SubmitButton` | `DefaultFormItem`、`ItemDeleteButton` |
| [line-edit](#r-line-edit) | 10 | `AtomUI.Controls.AbstractTextInput`、`AtomUI.Desktop.Controls.AbstractTextInput`、`LineEdit`、`TextArea`、`TextBox` | `EmbeddedTextBox`、`InputClearIconButton`、`ResizeHandle`、`RevealButton`、`TextAreaDecoratedBox` |
| [mentions](#r-mentions) | 2 | `Mentions` | `MentionTextArea` |
| [numeric-up-down](#r-numeric-up-down) | 4 | `AbstractNumericUpDown`、`NumericUpDown` | `NumericUpDownInputPanel`、`NumericUpDownSpinner` |
| [otp-line-edit](#r-otp-line-edit) | 5 | `AbstractOtpInput`、`OtpLineEdit` | `OtpLineEditCell`、`OtpSeparatorPresenter`、`OtpTextBox`、宿主主题：`ContentPresenter` |
| [radio-button](#r-radio-button) | 5 | `AbstractRadioButton`、`AbstractRadioButtonGroup`、`RadioButton`、`RadioButtonGroup` | `RadioIndicator` |
| [rate](#r-rate) | 5 | `AbstractRate`、`Rate` | `RateCharacter`、`RateItem`、`RateItemsControl` |
| [search-edit](#r-search-edit) | 3 | `SearchEdit` | `SearchEditDecoratedBox`、`SearchEditPanel` |
| [select](#r-select) | 14 | `AbstractSelect`、`Select` | `SelectAddOnDecoratedBox`、`SelectCandidateList`、`SelectCandidateListItem`、`SelectFilterTextBox`、`SelectHandle`、`SelectMaxCountIndicator`、`SelectMaxTagAwarePanel`、`SelectRemainInfoTag`、`SelectResultOptionsBox`、`SelectTag`、`SelectTagAwareTextBox`、`SelectWrapPanel` |
| [slider](#r-slider) | 5 | `AbstractSlider`、`Slider`、`SliderThumb`、`SliderTrack` | `SliderMarksElement` |
| [time-picker](#r-time-picker) | 6 | `RangeTimePicker`、`TimePicker`、`TimeViewCell` | `DateTimePickerPanel`、`TimePickerPresenter`、`TimeView` |
| [toggle-switch](#r-toggle-switch) | 5 | `AbstractToggleSwitch`、`SwitchKnob`、`SwitchTrack`、`ToggleSwitchContentPanel`、`ToggleSwitch` | — |
| [transfer](#r-transfer) | 11 | `AbstractTransfer`、`ListTransfer`、`TransferListItem`、`TransferListView`、`TransferRemoveItemButton`、`TransferTreeView`、`TransferTreeViewItem`、`TreeTransfer` | `TransferItemDecorator`、`TransferSelectDropdown`、`TransferTreeViewItemHeader` |
| [tree-select](#r-tree-select) | 4 | `TreeSelect` | `TreeSelectAddOnDecoratedBox`、`TreeSelectTreeView`、`TreeViewSelectTreeViewItem` |
| [upload](#r-upload) | 22 | `Upload`、`UploadDefaultDropArea`、`UploadDropZone`、`UploadTrigger` | `AbstractUploadListItem`、`AbstractUploadPictureContent`、`UploadAppendContentItem`、`UploadImagePreviewer`、`UploadList`、`UploadPictureDefaultContent`、`UploadPictureListItem`、`UploadPicturePendingContent`、`UploadPicturePreviewContent`、`UploadPictureShapeDefaultContent`、`UploadPictureShapeList`、`UploadPictureShapeListItem`、`UploadPictureShapePendingContent`、`UploadPictureShapePreviewContent`、`UploadPictureShapeUploadingContent`、`UploadPictureUploadingContent`、`UploadTextListItem`、`UploadTextListItemHeader` |
| [option-group](#r-option-group) | 5 | `AbstractOptionButton`、`AbstractOptionButtonGroup`、`OptionButtonGroupChrome`、`OptionButton`、`OptionButtonGroup` | — |
| [avatar](#r-avatar) | 3 | `AbstractAvatar`、`Avatar`、`AvatarGroup` | — |
| [badge](#r-badge) | 13 | `AbstractCountBadge`、`AbstractDotBadge`、`AbstractRibbonBadge`、`CountBadge`、`DotBadge`、`RibbonBadge` | `AbstractCountBadgeAdorner`、`AbstractDotBadgeAdorner`、`AbstractRibbonBadgeAdorner`、`DotBadgeIndicator`、`CountBadgeAdorner`、`DotBadgeAdorner`、`RibbonBadgeAdorner` |
| [calendar](#r-calendar) | 6 | `Calendar`、`LunarCalendar` | `CalendarCellFrame`、`CalendarHeader`、`CalendarRangeBarPanel`、`LunarCalendarCellContent` |
| [card](#r-card) | 9 | `AbstractCard`、`Card`、`CardActionButton`、`CardGridContent`、`CardGridItem`、`CardMetaContent`、`CardTabsContent` | `CardActionPanel`、`CardGridPanel` |
| [carousel](#r-carousel) | 7 | `AbstractCarousel`、`Carousel`、`CarouselNavButton`、`CarouselPage` | `CarouselPageIndicator`、`CarouselPagination`、`VirtualizingCarouselPanel` |
| [collapse](#r-collapse) | 5 | `AbstractCollapse`、`AbstractCollapseItem`、`Collapse`、`CollapseItem` | `DefaultCollapseItem` |
| [data-grid](#r-data-grid) | 1 | `DataGrid` | — |
| [descriptions](#r-descriptions) | 5 | `Descriptions` | `DescriptionBorderedCell`、`DescriptionBorderedItemContent`、`DescriptionBorderedItemLabel`、`DescriptionDefaultItem` |
| [empty](#r-empty) | 2 | `AbstractEmpty`、`Empty` | — |
| [expander](#r-expander) | 1 | `Expander` | — |
| [group-box](#r-group-box) | 1 | `GroupBox` | — |
| [image-previewer](#r-image-previewer) | 13 | `AbstractImagePreviewer`、`ImageGroupPreviewer`、`ImagePreviewer` | `ImagePreviewBaseToolbar`、`ImagePreviewerCover`、`ImagePreviewerDialog`、`ImagePreviewerOverlayHost`、`ImagePreviewerTitleBar`、`ImagePreviewFloatToolbar`、`ImagePreviewNavButton`、`ImagePreviewRenderer`、`ImagePreviewToolbar`、`ImageViewer` |
| [info-flyout](#r-info-flyout) | 7 | `Flyout`、`FlyoutHost`、`FlyoutPresenter`、`MenuFlyout`、`MenuFlyoutPresenter`、`TreeViewFlyout`、`TreeViewFlyoutPresenter` | — |
| [list-box](#r-list-box) | 2 | `ListBox`、`ListBoxItem` | — |
| [list-view](#r-list-view) | 4 | `AbstractListItem`、`ListView`、`ListViewItem` | `GroupHeaderItem` |
| [qr-code](#r-qr-code) | 2 | `AbstractQRCode`、`QRCode` | — |
| [segmented](#r-segmented) | 6 | `AbstractSegmented`、`AbstractSegmentedItem`、`SegmentedThumb`、`Segmented`、`SegmentedItem` | `SegmentedStackPanel` |
| [statistic](#r-statistic) | 4 | `AbstractStatistic`、`Statistic`、`StatisticCountUp`、`TimerStatistic` | — |
| [tag](#r-tag) | 8 | `AbstractCheckableTag`、`AbstractCheckableTagGroup`、`AbstractTag`、`CheckableTag`、`CheckableTagGroup`、`Tag` | `AbstractCheckableTagItemsControl`、`CheckableTagItemsControl` |
| [timeline](#r-timeline) | 8 | `AbstractTimeline`、`AbstractTimelineItem`、`Timeline`、`TimelineItem` | `TimelineIndicator`、`TimelineItemPanel`、`TimelineSectionPanel`、`TimelineStackPanel` |
| [tooltip](#r-tooltip) | 1 | `ToolTip` | 附加行为 OverflowTip |
| [tour](#r-tour) | 7 | `DefaultTourIndicator`、`TextTourIndicator`、`Tour`、`TourIndicator`、`TourStep` | `TourLayer`、`TourStepsView` |
| [tree-view](#r-tree-view) | 8 | `FloatableTreeView`、`TreeView`、`TreeViewItem`、`TreeViewItemDecoration` | `DragPreview`、`DragPreviewAdorner`、`NodeSwitcherButton`、`TreeViewItemHeader` |
| [ellipsis](#r-ellipsis) | 1 | `AbstractEllipsis` | — |
| [marquee](#r-marquee) | 3 | `AbstractMarqueeLabel`、`MarqueeLabel` | `MarqueeTextVisual` |
| [async-image](#r-async-image) | 1 | `AsyncImage` | — |
| [alert](#r-alert) | 1 | `Alert` | — |
| [drawer](#r-drawer) | 3 | `Drawer` | `DrawerContainer`、`DrawerInfoContainer` |
| [message](#r-message) | 2 | `MessageCard`、`WindowMessageManager` | — |
| [modal](#r-modal) | 11 | `Dialog`、`DialogButton`、`DialogButtonBox` | `DialogCaptionButton`、`DialogOverlayLayer`、`DialogSurface`、`DialogWindow`、`OverlayDialogHeader`、`OverlayDialogMask`、`OverlayDialogPresenter`、`OverlayDialogResizer` |
| [message-box](#r-message-box) | 2 | `MessageBox` | `MessageBoxContent` |
| [notification](#r-notification) | 3 | `NotificationCard`、`WindowNotificationManager` | `NotificationProgressBar` |
| [popup-confirm](#r-popup-confirm) | 3 | `PopupConfirm` | `PopupConfirmContainer`、`PopupConfirmFlyout` |
| [progress-bar](#r-progress-bar) | 16 | `AbstractCircleProgress`、`AbstractGeneralCircleProgress`、`AbstractGeneralDashboardProgress`、`AbstractGeneralProgressBar`、`AbstractGeneralStepsProgressBar`、`AbstractLineProgress`、`AbstractProgressBar`、`CircleProgress`、`DashboardProgress`、`ProgressBar`、`StepsProgressBar` | `CircleProgressPanel`、`LineProgressPanel`、`ProgressInfoPresenter`、`ProgressStepRectangle`、`StepsProgressPanel` |
| [result](#r-result) | 2 | `AbstractResult`、`Result` | — |
| [skeleton](#r-skeleton) | 14 | `AbstractSkeleton`、`AbstractCompositeSkeleton`、`AbstractSkeletonLine`、`AbstractSkeletonParagraph`、`Skeleton`、`SkeletonAvatar`、`SkeletonButton`、`SkeletonElement`、`SkeletonImage`、`SkeletonInput`、`SkeletonLine`、`SkeletonNode`、`SkeletonParagraph`、`SkeletonTitle` | — |
| [spin](#r-spin) | 5 | `AbstractSpin`、`AbstractSpinIndicator`、`Spin`、`SpinIndicator` | `SpinIndicatorDotPanel` |
| [watermark](#r-watermark) | 1 | `Watermark` | — |
| [window](#r-window) | 8 | `ReactiveWindow<TViewModel>`、`Window` | `FullScreenTitleBarHost`、`WindowChromeLayer`、`WindowContentBackdrop`、`WindowResizer`、`WindowTitleBarShadowBackground`、`WindowVisualLayerClip`、宿主主题：`WindowDrawnDecorations` |
| [window-title-bar](#r-window-title-bar) | 8 | `WindowTitleBar`、`WindowTitleBarButton`、`WindowTitleBarToggleButton` | `CaptionButton`、`CaptionButtonFrame`、`CaptionButtonGroup`、`WindowsCaptionButton`、`WindowTitleBarLayoutPanel` |
| [splash](#r-splash) | 3 | `Splash`、`SplashProgressBar`、`SplashWindow` | — |
| [dg-header](#r-dg-header) | 8 | `DataGridColumnHeadersPresenter`、`DataGridGroupColumnHeadersPresenter` | `DataGridColumnDraggingOverIndicator`、`DataGridColumnGroupHeader`、`DataGridColumnHeader`、`DataGridHeaderViewItem`、`DataGridSortIndicator`、`DataGridTopLeftColumnHeader`、列模型、列组和重排 |
| [dg-frozen](#r-dg-frozen) | 2 | `DataGridFrozenGrid` | `DataGridFrozenColumnShadow` |
| [dg-edit](#r-dg-edit) | 2 | `DataGridCell`、`DataGridCellsPresenter` | 绑定列、数值列、模板列及剪贴板路径 |
| [dg-row](#r-dg-row) | 14 | `DataGridDetailsPresenter`、`DataGridRow`、`DataGridRowGroupHeader`、`DataGridRowHeader`、`DataGridRowsPresenter` | `DataGridOperationButtons`、`DataGridRowExpander`、`DataGridRowReorderHandle`、`DataGridRowSeparator`、`DataGridRowSeparators`、`RowReorderButton`、`SelectionCheckBox`、`SelectionHeaderCheckBox`、`SelectionRadioButton`、选择列、操作列、详情列及重排服务 |
| [dg-filter](#r-dg-filter) | 7 | — | `DataGridFilterIndicator`、`DataGridFilterMenuItem`、`DataGridFilterTreeViewItem`、`DataGridMenuFilterFlyout`、`DataGridMenuFilterFlyoutPresenter`、`DataGridTreeFilterFlyout`、`DataGridTreeFilterFlyoutPresenter` |
| [gal-shell](#r-gal-shell) | 7 | `GalleryWindowTitleBar`、`GalleryBrowserShellView`、`GalleryShellView`、`CaseNavigation`、`WorkspaceWindow` | `GalleryContentMediaBreakHost`、`BrowserGalleryView` |
| [gal-show](#r-gal-show) | 9 | `GalleryReactiveUserControl<TViewModel>`、`GalleryShowCaseHeader`、`GalleryShowCaseHost`、`GalleryStickyTabsHost`、`GalleryStickyTabsPanel`、`ShowCaseItem`、`ShowCaseMasonryPanel`、`ShowCasePanel` | `GalleryShowCaseMetadataRowPanel` |
| [gal-code](#r-gal-code) | 4 | `GalleryCodeViewer`、`GallerySelectableTextBlock`、`GalleryShowCaseCodeDrawerHost` | `GalleryShowCaseCodeDrawerContent`、宿主主题：`SearchPanel` |
| [gal-zoom](#r-gal-zoom) | 3 | `ShowCaseZoomOverlay`、`ShowCaseZoomOverlayHost`、`ShowCaseZoomStagePanel` | — |
| [gal-sem](#r-gal-sem) | 6 | `SemanticPartPreview` | `SemanticPartAdorner`、`SemanticPartPreviewCodeExampleControl`、`SemanticPartPreviewInfoControl`、`SemanticPartPreviewItemControl`、`SemanticPartPreviewLayoutPanel` |
| [gal-assets](#r-gal-assets) | 4 | `ColorItemControl`、`ColorListControl`、`IconGallery`、`IconInfoItem` | — |
| [gal-pages](#r-gal-pages) | 114 | `AlertShowCase`、`AutoCompleteShowCase`、`AvatarShowCase`、`BadgeShowCase`、`BorderBeamShowCase`、`BreadcrumbShowCase`、`ButtonShowCase`、`ButtonSpinnerShowCase`、`CalendarShowCase`、`CardAdvancedShowCase`、`CardBasicShowCase`、`CardLayoutShowCase`、`CardShowCase`、`CarouselShowCase`、`CascaderShowCase`、`CheckBoxShowCase`、`CollapseAppearanceShowCase`、`CollapseBasicShowCase`、`CollapseBehaviorShowCase`、`CollapseShowCase`、`ColorPickerShowCase`、`ComboBoxShowCase`、`CommunityPage`、`CustomizeThemeShowCase`、`DataGridShowCase`、`DatePickerShowCase`、`DateViewerShowCase`、`DescriptionsShowCase`、`DrawerShowCase`、`DropdownButtonShowCase`、`EmptyShowCase`、`ExpanderAppearanceShowCase`、`ExpanderBasicShowCase`、`ExpanderBehaviorShowCase`、`ExpanderShowCase`、`FlexPanelShowCase`、`FloatButtonShowCase`、`Captcha`、`CustomizeGenderFormItem`、`Donation`、`FormShowCase`、`NoteFormItem`、`PhoneNumber`、`PriceInput`、`GridShowCase`、`GroupBoxShowCase`、`IconShowCase`、`ImagePreviewerShowCase`、`InfoFlyoutShowCase`、`LineEditBasicShowCase`、`LineEditSearchShowCase`、`LineEditShowCase`、`LineEditStateShowCase`、`LineEditTextAreaShowCase`、`ListAdvancedShowCase`、`ListBasicShowCase`、`ListShowCase`、`MasonryShowCase`、`MentionsShowCase`、`MenuShowCase`、`MessageShowCase`、`ModalShowCase`、`ModalUserControlView`、`NotificationShowCase`、`NumberUpDownShowCase`、`OverviewPage`、`PaginationShowCase`、`PaletteShowCase`、`PopupConfirmShowCase`、`ProgressBarShowCase`、`QRCodeShowCase`、`RadioButtonShowCase`、`RateShowCase`、`ResultShowCase`、`SearchableTabOverflowPopup`、`SegmentedShowCase`、`SelectShowCase`、`SeparatorShowCase`、`SkeletonShowCase`、`SliderShowCase`、`SpaceShowCase`、`SpinShowCase`、`SplashShowCase`、`SplitButtonShowCase`、`SplitterShowCase`、`StatisticShowCase`、`StepsShowCase`、`TabControlShowCase`、`TabStripShowCase`、`TagShowCase`、`TimelineShowCase`、`TimePickerShowCase`、`ToggleSwitchShowCase`、`TooltipShowCase`、`SkipTourActionButton`、`TourShowCase`、`TransferShowCase`、`TreeSelectShowCase`、`TreeViewShowCase`、`UploadShowCase`、`WatermarkShowCase`、`WindowShowCase` | `LocalizedPassengerFormItem`、`AddOnDemoWindow`、`AtomUiLogoIcon`、`BasicDemoWindow`、`CaptionButtonsDemoWindow`、`FrameLayerDemoWindow`、`FullScreenTitleBarDemoWindow`、`IsTitleVisibleDemoWindow`、`LogoVisibilityDemoWindow`、`TitleAlignmentDemoWindow`、`TitleBarlessDemoWindow`、`WindowPlayground`、另含 Gallery AXAML 模板中的局部节点 |

</details>

## 关闭任务

每项达到自身验收条件并完成必要审阅后，立即在下表登记证据，将该项复选框从 `[ ]` 改为 `[x]`。按已勾选数统计进度。后续若发现该项回归，将其改回 `[ ]` 并补记原因与待复验范围。若产品契约尚待决定，记录受影响的 API、可复现差异与决策者，其余独立任务继续。最终由各模块负责人核对类型归属表、实际产物和定向结果，所有适用目标通过并完成审阅后关闭对应任务。

| 任务编号 | 状态 | 快照 / 宿主 / 变体 | 实际操作与结果 | 临时用例处置、模块验证、评审 |
| --- | --- | --- | --- | --- |
| [core](#r-core) | 已完成工程验收，待提交审查 | 2026-11-30，`feature/LTR` 基线 `f1fe32ec4769`，Core 实现及测试工作副本摘要 `aeb17ff65ee23662`。macOS arm64，Debug/net10.0，Avalonia 12.2.0 Headless。 | 原有跟随语言用例 1/1 通过。新增契约在实现前缺少公开入口。实现后验证启动首窗、两扇既有窗和晚开窗、局部覆盖、固定时切语言、恢复跟随、语言 revision、通知、跨线程拒绝、包追加时配置拒绝、应用资源优先级及初始化失败回滚。独立 Headless PopupRoot 与内容在原宿主依次得到 RTL/LTR/RTL/LTR。 | 扩展原有 Core 用例，常驻用例数量无新增。独立宿主探针及专用产物已清理。最终精确测试 15/15 通过，源码注释检查 0 项违规。Popup 位置与真实桌面焦点归 [popup](#r-popup)。 |
| [primitive](#r-primitive) | 工程验收通过 | Avalonia 12.2.0，Desktop 模板和 Headless 窗口 | 非对称边框显示 inset 12。拖柄跨 RTL 切换连续报 +15/+25 并只完成一次；实际溢出区域不截获点击。Dock 间距 7 DIP，ContentViewport 布局过渡裁剪正确，结束无残留代理。 | 公共基础件保持现有实现。 |
| [scroll](#r-scroll) | 工程验收通过 | Avalonia 12.2.0，Desktop ScrollViewer 与虚拟化 ListBox | 两方向横向拖柄从 Offset 0 到最大 302，纵向 Offset 保留。左中右均点中首项；内层先滚，到边界外层接力。80 项列表首尾可回收，选中索引保持 3。 | 现有控件行为通过。 |
| [breakpoint](#r-breakpoint) | 工程验收通过 | Avalonia 12.2.0，Desktop Window 模板 | 视口宽 700→870→700，断点 Small→Medium→Small。每次跨界通知一次，固定宽度单独换向没有额外通知。 | 复用框架现有断点实现。 |
| [slider](#r-slider) | 工程验收通过 | macOS arm64，Avalonia 12.2.0，Debug/net10.0，Desktop 模板 | 修复前反向横轴右键位移 −10.55 DIP。修复后四组右键位移均 +10.55 DIP，值按配置变化 40→35 或 40→45。左键回到 40，Home/End 正确。双手柄仅改聚焦手柄 75→70，RTL 轨道点击得 21.56，竖向上键在普通与反向配置均向上。 | Gallery 编译与定向模块验证覆盖改动。 |
| [separator](#r-separator) | 工程验收通过 | macOS arm64，Avalonia 12.2.0，Debug/net10.0，Desktop 模板 | 修复前 RTL 的 Left 和 Right 在屏幕上互换。修复后按显式物理边布局，居中分隔与方向独立，纵向轨道的 120 DIP 样例往返保持几何。 | Avalonia 布局测试复用实际模板部件。 |
| [group-box](#r-group-box) | 工程验收通过 | macOS arm64，Avalonia 12.2.0，Debug/net10.0，Desktop 模板 | 修复前 RTL 的物理标题边反转。修复后相对中心偏移在两个方向均为 Left −29、Right +29 DIP。居中误差 ≤1 DIP，内容按钮可聚焦，边框开口继续读取已布置的标题几何。 | 默认主题 AXAML 编译通过。 |
| [popup](#r-popup) | 工程验收通过 | macOS arm64，Avalonia 12.2.0，真实桌面和 Headless | 80/120 DIP 场景修复前 0/0/0，修复后 Overlay 和独立 PopupRoot 实机均为 0/−40/0，保持原宿主和输入焦点。Headless 验证 +7 DIP 物理偏移、关闭前排队及重新打开，另以不对称装饰阴影 12/8/28/20 验证 CSD 可见区域。两侧箭头及命中见 surface。 | 测试进程已退出。CSD 约束使用 Headless。 |
| [select](#r-select) | 工程验收通过 | Avalonia 12.2.0，实际 Select 模板 | RTL 与 LTR 的显式右上均在锚点上方且实测右边差为 0。宽 238 DIP 弹层与 140 DIP 锚点可区分两端。RTL 保持默认阅读起点和显式左边，换向后候选第二项正确提交，标签关闭只移除指定项。 | 默认枚举值保持，方向在有效位置计算中处理。 |
| [pagination](#r-pagination) | 工程验收通过 | Avalonia 12.2.0，普通和简版实际模板 | 修复前普通版 RTL 字形与视觉变换各翻一次，最终箭头方向错误。修复后两版上一页朝右，点击 5→4，下一页返回 5。末页禁用 Next，普通版跳页至 15，双箭头随视觉树镜像，名称与操作对应。 | 简版前后翻页的名称使用现有本地化资源。 |
| [surface](#r-surface) | 工程验收通过 | Avalonia 12.2.0，实际 Flyout 主题和 Headless 窗口 | 两方向分别在左右边缘打开。右边缘水平避让实际向左，左右各侧的箭头宽 6、高 16 DIP，中心与锚点垂直中心一致，均在内容朝向锚点的一边。四次点击各命中内容按钮，关闭后旧挂载解除。 | 在默认模板与真实指针路由上验收。 |
| [flex-panel](#r-flex-panel) | 工程验收通过 | Avalonia 12.2.0，Desktop Headless | 30/60/90 三项在 212 DIP 宽度同排，在 150 DIP 换行。Row 和 RowReverse 在 RTL 只镜像一次，逐项窗口矩形符合镜像公式且行号相同。Column 仍按同一数据次序向下。 | 现有 FlexPanel 实现通过。 |
| [icon](#r-icon) | 工程验收通过 | Avalonia 12.2.0，Desktop Headless 和实际图标呈现器 | 两个方向性箭头的横轴比例在 RTL 为 −1，显式局部 LTR 的 GitHub 图标维持 +1。Plus 对称字形与四种尺寸一致，自定义 PathIcon 模板保留局部方向并正确收到主题前景。 | 默认逻辑保留，按图标槽语义使用现有 FlowDirection。 |
| [input-frame](#r-input-frame) | 工程验收通过 | Avalonia 12.2.0，实际 LineEdit、SearchEdit 与 ComboBox 模板 | 修复前 RTL 外部左槽转到 x=391、右槽转到 x=212。修复后两种方向一致保持左 x=212、右 x=383。两附加按钮、清除、错误状态显示和窄宽候选滚动通过。修复 SearchEdit 内部滚动内容越过输入范围截获搜索点击。 | 保留内前后缀的阅读方向语义。 |
| [grid](#r-grid) | 工程验收通过 | Avalonia 12.2.0，Headless Window 与 Row/Col 模板 | 三列含 7/6/5 span、2/1/0 offset、不同 Order 和 10/8 gutter。870 DIP 同排，RTL 保持跨度和逐项镜像。700 DIP 按同一逻辑顺序换行，恢复后矩形与原始一致。 | 现有布局无需改动。 |
| [rate](#r-rate) | 工程验收通过 | Avalonia 12.2.0，Rate 默认主题和真实输入路由 | RTL 第一颗星靠阅读起点点半星得 0.5，末侧点得 1，重复点击清为 0。修复前物理右键 1→1.5，修复后 1→0.5，左键回 1。 | 半星显示与提交值沿用原模板。 |
| [button-spinner](#r-button-spinner) | 工程验收通过 | Avalonia 12.2.0，真实 ButtonSpinner 模板 | 两方向 Increase 始终位于 Decrease 上方。物理左右附加槽各在对应边，点击增减各触发一次。设置仅可减后上按钮禁用、点击无事件。 | 继承公共装饰框主题，无额外代码改动。 |
| [combo-box](#r-combo-box) | 工程验收通过 | Avalonia 12.2.0，实际可编辑 ComboBox 模板 | 每页 3 项，过滤 Alpha 后滚到末端点击 Alpha 28；选择、弹层关闭及焦点归还通过。重新键入 Beta，Down/Enter 选中 Beta 01。LTR 和 RTL 结果相同。 | 保留 ComboBox 的候选和清除契约。 |
| [masonry](#r-masonry) | 工程验收通过 | Avalonia 12.2.0，默认模板的稳定列、重排和直接子项 | 同一项 x 原先在 LTR、RTL 都为 95。修复后第一列 95→401，中心列 248 保持，末列 401→95。两策略下高度不变，点击仍命中数据项 1。缩到两列仍有六项。直接子项离场在 RTL 原屏幕矩形中。数据模板子元素在容器清理时脱离，离场内容保留另需核对。 | 托管层使用原矩形到宿主的实际变换。 |
| [list-box](#r-list-box) | 工程验收通过 | Avalonia 12.2.0，80 项实际 ListBox | 多选第 0 和 2 项，切换 RTL 后滚到 79 再回开头。远端容器回收，原两键保持选中。第一行左、中、右三处真实指针均命中同一行为。 | 保持现有模板和选择实现。 |
| [space](#r-space) | 工程验收通过 | Avalonia 12.2.0，Space 与 CompactSpace 模板 | 普通组宽 141 时第二行换行，两方向首行间距为 7。紧凑按钮/输入框/按钮的顺序在 RTL 镜像，接缝误差 ≤2 DIP；切纵排时上下顺序正确，单项恢复四角。 | 保留原紧凑状态与焦点契约。 |
| [line-edit](#r-line-edit) | 工程验收通过 | Avalonia 12.2.0，LineEdit、TextArea 和 Headless 剪贴板 | 方向切换后仍选中 (ABC 12)，复制顺序一致，输入 Z 只替换该片段。局部 LTR 邮箱保持方向。显隐密码不改文本；RTL 下拖动 TextArea 高度改变且原换行保留。 | 共享附加槽证据见 input-frame。 |
| [search-edit](#r-search-edit) | 工程验收通过 | Avalonia 12.2.0，宽 245 DIP 的实际 SearchEdit 模板 | 原长混排文本侵入搜索和清除命中区。把裁剪置于实际输入呈现器后，LTR 和 RTL 各一次点击加一次 Enter，四次均提交原字符串。清除只清文本，提交总数保持 4。 | 错位前后均检查同一指针位置和实际命中链。 |
| [date-viewer](#r-date-viewer) | 工程验收通过 | Avalonia 12.2.0，DateViewer 和 RangeDateViewer 的实际模板 | 显示周号、周一为首日时，RTL 左键从 2026-11-30 前进到 12-01，修复前退到 11-29。LTR 的右键结果一致，Enter 提交实际日期。RTL 月视图也能选择下一月；跨周范围的起点、终点和中段状态连续。 | 更改共享日历面板输入换算，保留日期业务顺序。 |
| [picker-input](#r-picker-input) | 工程验收通过 | Avalonia 12.2.0，RangeTimePicker 的公共端点输入和实际弹层 | 分别聚焦起止输入，开着时实际弹层与锚点、焦点保持同一实例。LTR/RTL/LTR 起点左边/右边/左边对齐，终点相反。垂直位置使用整框，值 08:30 和 17:45 保持，Esc 后回原端点，清除按钮释放两端。 | 沿用公共选择输入框实现。 |
| [feedback-stack](#r-feedback-stack) | 工程验收通过 | Avalonia 12.2.0，两扇 Headless 窗口与真实窗口反馈层 | RTL 修复前右上卡片 x=24、左下卡片 x=332，修复后两方向各自固定为 x=632、x=24。两个堆栈独立，RTL 点中第一张关闭按钮只关闭该卡。变宽消息的边缘对齐，释放后经理移出视觉树。 | 已有动效和生命周期路径继续使用物理边，临时测试覆盖稳态与生命周期。 |
| [notification](#r-notification) | 工程验收通过 | Avalonia 12.2.0，实际通知卡主题、两扇窗口 | 右上和左下角落保持。RTL 下点击指定关闭按钮，只触发对应关闭回调。单独创建带进度条的 180 ms 通知，按调度器到期一次，其他卡片保持。 | 复用已验证的反馈层。 |
| [message](#r-message) | 工程验收通过 | Avalonia 12.2.0，两扇窗口的 WindowMessageManager | 不同宽度卡片在两个方向沿同一实际右边缘对齐，另一窗左下卡片归原窗。手工关闭重入时回调仍一次，单独超时项按期退出。 | 消息使用已验证的窗口反馈层。 |
| [time-picker](#r-time-picker) | 工程验收通过 | Avalonia 12.2.0，TimePicker 实际小时、分钟和秒列 | 修复前 RTL 连续物理左键仍停在小时列。修复后 LTR 右键和 RTL 左键都可从小时移到屏幕相邻的分钟列，向下再 Enter 得 09:06:12，仅分钟改变。双端开合与焦点见 picker-input。 | 共同的 TimeView 归属单端和双端。 |
| [effects](#r-effects) | 工程验收通过 | Avalonia 12.2.0，真实 Button 模板与视觉层 | 82 和 151 DIP 两个按钮，窗口与子树四种方向组合共八次点击，实际 RippleVisual 的起点与窗口输入点误差 ≤1 DIP。方向切换保留按 Tab 聚焦的真实目标，删除宿主后波纹与焦点装饰均从视觉树释放。 | 沿用原交互反馈和裁剪。 |
| [adorner-layer](#r-adorner-layer) | 工程验收通过 | Avalonia 12.2.0，按键聚焦不等宽按钮与局部方向边界 | 在 LTR、RTL 根分别遍历同向和异向子树，按 Tab 命中原第二按钮，焦点框中心与实际窗口矩形中心误差 ≤1 DIP。移除子树后装饰层不再持有旧焦点。 | 实际布置结果见 effects。 |
| [button](#r-button) | 工程验收通过 | Avalonia 12.2.0，实际 Button、IconButton、HyperLinkButton 与 ToggleIconButton | 图标在 LTR 和 RTL 都位于正确的 Start/End。点击标签和图标各触发一次，禁用按钮无回调且加载态隐藏普通图标。图标和链接按钮每方向触发一次，已选切换值跨方向保持。 | 复用已验证的图标镜像和反馈。 |
| [toggle-switch](#r-toggle-switch) | 工程验收通过 | Avalonia 12.2.0，实际开关和拇指部件 | 两种方向点击打开，拇指沿逻辑终点移动。空格关闭后回到原坐标，误差 ≤1 DIP。禁用时点击保持关闭。 | 共享开关布局沿用有效 FlowDirection。 |
| [date-picker](#r-date-picker) | 工程验收通过 | Avalonia 12.2.0，实际单端 DatePicker 和双月 RangeDatePicker | 分别由起止输入打开跨月范围。LTR/RTL/LTR 时箭尖都在活动输入水平范围内，原值及文字保持，点下一月真实标题从 Dec 2026 变为 Jan 2027。单端 RTL 点击禁选日无变化，点击有效日更新日期并关闭。 | 保留双月整框定位和各端点的浮动箭头。 |
| [check-box](#r-check-box) | 工程验收通过 | Avalonia 12.2.0，实际 CheckBoxGroup 和三态 CheckBox | 开关换向后原组选项仍选中，第二项点击各改变一次，禁用项不参与。实际标记命中可遍历选中、未选、中间态。 | 原有视觉树完成方向继承。 |
| [radio-button](#r-radio-button) | 工程验收通过 | Avalonia 12.2.0，实际 RadioButtonGroup | 选中数据第二项后切向，CheckedItem 和标记都保留原项。点击第一项只选第一项，点禁用项无变化，再点第二项恢复。 | 沿用原互斥及禁用逻辑。 |
| [collapse](#r-collapse) | 工程验收通过 | Avalonia 12.2.0，实际 Collapse 和 CollapseItem 模板 | 标题打开第二项。切换方向保持原展开正文，额外按钮每次只执行自己的动作。点击另一项展开图标互斥切换，禁用项保持关闭，标题可回到第二项。 | 沿用已有模板和手风琴状态。 |
| [expander](#r-expander) | 工程验收通过 | Avalonia 12.2.0，实际 Expander、Header 和 Icon 两种触发路径 | 修复前 RTL 的 Left 把正文放到标题右侧 100.5 DIP。修复后两个方向的 Left/Right 均为 −100.5/+100.5 DIP，Up/Down 均为 −73.5/+73.5 DIP。Icon 模式点击标题不展开，点击图标展开。 | 布局、内容分隔和动效均依据模板使用的局部方向。 |
| [data-grid](#r-data-grid) | 工程验收通过 | Avalonia 12.2.0，DataGrid 实际控件包，本地源 80 行、A–F 六列 | 窄视口实际点击 B 列，窗内 LTR/RTL/LTR 均保留 CurrentColumn。可见列按方向换序。滚到第 79 行 F 列并返回第 1 行，容器回收且文本元素仍绑定相应的原对象和字段。 | 本项为主表和虚拟化，冻结、编辑等各有独立任务。 |
| [badge](#r-badge) | 工程验收通过 | Avalonia 12.2.0，窗口内实际 Ribbon、Count 和 Dot Badge | RTL 原来把正 X 位移 +7 变为 −7 DIP。修复后两个方向实际均为 +7,+3 DIP，Start 和 End 仍随阅读顺序换边，计数 12 与点位可见，目标仍可点击。改为独立模式后释放原目标。 | 保持语义角落，转换显式物理偏移。 |
| [dg-edit](#r-dg-edit) | 工程验收通过 | Avalonia 12.2.0，DataGrid 实际模板、可编辑本地源和剪贴板 | 修复前 RTL 从 B 按物理右键走到 C，修复后到 A。向左回 B，跳过隐藏 C 到 D。编辑中同一键移动混排文本光标，列仍为 B；确认只提交 B，Esc 撤销。剪贴板得到 A、B、D、E、F 和原行混排文本。 | 按实际键位和行字段身份验证。 |
| [split-view](#r-split-view) | 工程验收通过 | Avalonia 12.2.0，SplitView 的 CompactInline 和 Overlay | 修复前 RTL Left 的窗格落在屏幕右边。修复后两个方向均保留指定物理边，展开与紧凑时内容分别有 310、390 DIP。打开动画中换向保留原 PaneRoot，收起正确归位，实际遮罩点击可关闭，内容方向仍独立继承。 | 仅水平停靠容器固定物理布局。 |
| [splitter](#r-splitter) | 工程验收通过 | Avalonia 12.2.0，实际竖分隔线和水平分隔线模板 | 向屏幕右拖 20 DIP 时，修复前 RTL 分隔线向左。修复后 LTR 第一项 210→230，RTL 第一项 210→190，实际分隔线均向右 20。延迟模式在松手前保留尺寸，动量和完成事件对齐。横分隔只改高度，双击配置的回调只折叠逻辑前项。 | 在公共拖拽入口换算局部方向。 |
| [timeline](#r-timeline) | 工程验收通过 | Avalonia 12.2.0，实际 Timeline 的三项和 Pending | LTR/RTL 各检查正序和 Reverse。横向符合理顺方向，竖向不受横向换向影响，Pending 紧随原事件序，实际相邻连接线的窗口坐标连续。标签仍属于原内容。 | 保持现有顺序模型。 |
| [tag](#r-tag) | 工程验收通过 | Avalonia 12.2.0，窄宽下的 Space 中标签和多选标签组 | 三标签受宽 155 约束换行，RTL 时点击第二项实际关闭按钮，只移除第二项且回调一次。另一个标签组中 beta 选项的业务键跨 RTL/LTR 保留。 | 保留普通标签与组选值的隔离。 |
| [steps](#r-steps) | 工程验收通过 | Avalonia 12.2.0，Steps 的 Navigation、Panel 和 Default | 三个普通步骤以及禁用步骤，点第三项只提交索引 2。Navigation 在 RTL 的下一步箭头原本正常；Panel 原箭头越过首项右边，修复后出现在真实左边 x=623–680。Default 和 Navigation 竖排保持活动项，Panel 按公开契约始终横排。 | 布局和楔形绘制统一依赖视觉树镜像。 |
| [option-group](#r-option-group) | 工程验收通过 | Avalonia 12.2.0，Skia Headless 与三项不等宽文字 | 可见组中点击首项和末项分别提交索引 0、2，LTR/RTL 均保持单选。组首尾局部外圆角，实际视觉顺序随方向翻转。竖排保持上下次序。 | 复用原选择和边界绘制。 |
| [descriptions](#r-descriptions) | 工程验收通过 | Avalonia 12.2.0，实际带边框的 Descriptions，三列含跨列项 | 原横竖切换时控件型内容仍挂在旧呈现器上。修复后同一实例横竖和边框模式往返、缩至两列均可正常布局。标签和值对应，删除或卸载释放内容，再加或重挂使用原对象。 | 重建和删除共用释放路径，无需强制布局。 |
| [theme-host](#r-theme-host) | 工程验收通过 | Avalonia 12.2.0，EmbeddableControlRoot 的正常模板，Headless 平台实现 | 嵌入根切 RTL 后带标头的两项布局镜像，局部 Dark 保持。切 Light 后保持 RTL，ItemsControl 原集合仍两项，过渡内容更新到新页。 | 嵌入根使用应用级方向设置，浏览器应用集成另计。 |
| [spin](#r-spin) | 工程验收通过 | Avalonia 12.2.0，真实 Spin、SpinIndicator、显式 LTR 的 330×130 子内容 | 外层 RTL→LTR→RTL。蒙层每次与子内容同矩形，混排提示可见且文本保留。加载中指针无法点穿，结束后遮挡移除，同一按钮的指针点击和空格分别触发一次。 | 覆盖显式局部方向与加载状态往返。 |
| [text-block](#r-text-block) | 工程验收通过 | Avalonia 12.2.0，Skia 绘字、两行阿拉伯文和 ABC/数字/括号 | 修复前 RTL 反向拖拽得到右侧阿拉伯文，修复后两种方向均得到 ABC 12，复制整段保持原标点和换行。高亮针对同一逻辑片段，实际链接点击各触发一次，真实触屏长按生成两个可见手柄。 | 文本命中使用排版行的位置，保留每行对齐。 |
| [tab-strip](#r-tab-strip) | 工程验收通过 | Avalonia 12.2.0，独立 TabStrip 与 CardTabStrip，各五项、342 DIP | RTL 原来按物理右键从中项走到左侧后继。修复后 LTR 从索引 1 到 2，RTL 从 1 到右侧索引 0，焦点与选择一致。两种独立标签条均可滚到索引 4，线型指示器中心与页签中心差不超过 1 DIP。 | 卡片使用已有的居中控制器。 |
| [tab-control](#r-tab-control) | 工程验收通过 | Avalonia 12.2.0，TabControl、CardTabControl 真模板和溢出菜单 | 335 DIP 视图下第六项居中后可见。实际打开溢出并切 RTL，浮层保持打开，当前头部与正文仍对应同一对象；关闭另一项后能滚回第一项，线型指示器仍对齐。 | 卡片使用已有的居中控制器。 |
| [alert](#r-alert) | 工程验收通过 | Avalonia 12.2.0，Skia、270 DIP 双 Alert，真实提示和链接控件 | 两种方向混排说明保持多行，状态图标与关闭入口换物理边，链接每次命中一次。宿主收到对应关闭事件后只关闭目标提示并让原按钮重新聚焦。 | 关闭沿用由应用处理 CloseRequest 的现有公开契约。 |
| [carousel](#r-carousel) | 工程验收通过 | Avalonia 12.2.0，真实 Carousel、三页、鼠标导航和拖动 | LTR→RTL→LTR，下一页按钮从屏幕右侧到左侧再回右侧。B→C→A、A→C→B 各步只触发一页。按同侧的翻页方向拖动正文，从 B 准确前进到 C。Skia 帧采样验证 C 页非对称图片的左右像素保持原朝向。 | 复用已有本地坐标与循环索引。 |
| [info-flyout](#r-info-flyout) | 工程验收通过 | Avalonia 12.2.0，Skia，近边界的 FlyoutHost 复用三种浮层 | 普通、菜单和树三种浮层均继承 RTL，打开时切 LTR 保持原浮层并在窗口内避让。内容按钮、菜单项与树节点实际点击可追溯至原对象。树浮层通知原先未接至节点点击，修复后基础与浮层通知各归同一节点。关闭、恢复 RTL、再开均通过。 | 使用现有 TreeView 节点激活入口。 |
| [drawer](#r-drawer) | 工程验收通过 | Avalonia 12.2.0，局部及整窗 Drawer，窗口内真实指针和动效 | 原局部 RTL 的遮罩偏离目标 530 DIP，Left 表面落右边。修复后局部遮罩覆盖 530×340 DIP 原目标，两宿主各两方向左右边误差 0，宽度均 132 DIP。实时换向保留内容，内容点击稳定，遮罩关闭。嵌套推移两方向均 Left +50、Right −50 DIP，父层复位，动画关后清理。 | 按物理轴布置表面，内部继续继承阅读方向。 |
| [otp-line-edit](#r-otp-line-edit) | 工程验收通过 | Avalonia 12.2.0，真实六槽 OtpLineEdit、五个分隔符和平台剪贴板 | 原 Ctrl+V 未写入值，修复后两方向均写入 123456，保持逻辑序，RTL 屏幕次序 654321。物理左右键越过分隔符移到相邻槽，退格和补录结果按 123456→12456→12956→129567，完成事件每次填满只触发一次。 | 剪贴板文本复用统一插入与过滤逻辑。与当前主线整合后，单元格焦点下单次粘贴曾得到 1212。统一按键路由处理后，两种方向的控件焦点与单元格焦点均各得到一次 12。临时探针已清理。 |
| [segmented](#r-segmented) | 工程验收通过 | Avalonia 12.2.0，80/121/94 DIP 的实际选项，横竖布局 | 修复前 RTL 物理右键选中了左侧的第三项。修复后 LTR 从 1 到 2，RTL 从 1 到右侧的 0。实际点击两端和竖向下键正确，滑块在换向和选择后始终与选中项中心相差不超过 1 DIP。 | 竖向方向键维持原逻辑顺序。 |
| [async-image](#r-async-image) | 工程验收通过 | Avalonia 12.2.0，Skia、真实 AsyncImage 和可控的两个图源 | 慢图 A 确实启动，先完成后发的 B。换向后释放 A，原 B 仍是显示源，ImageOpened 未重复，窗口帧中的两侧像素各保持原值。无效字节显示配置的错误占位。 | 沿用图源异步取消与呈现器。 |
| [numeric-up-down](#r-numeric-up-down) | 工程验收通过 | Avalonia 12.2.0，Skia、实际可悬停的增减按钮，固定小数格式 | 两方向均保持 −1.25 的负号、小数点和精度。实际键入 −2.25 后 Enter 提交，增减各一次得到 −2.00、−2.25。最小 −3、最大 2 禁用对应方向。 | 验收使用按钮悬停展开后的原始命中范围。 |
| [empty](#r-empty) | 工程验收通过 | Avalonia 12.2.0，Skia、真实 Empty 默认和自定义图象 | 两方向采样非对称图片原像素值，图与页脚各居中且按钮每次点击只调用一次。隐藏描述后释放原高度，恢复提供的预设图同样居中。 | 使用原模板和可见性契约。 |
| [result](#r-result) | 工程验收通过 | Avalonia 12.2.0，Skia、实际 Result 成功与错误及两个不同尺寸按钮 | 两方向各显示成功、错误图标和混排标题。两个按钮分别且只调用其原动作，四次各自命中。变更为自定义图片后，左右像素和原图相同。 | 沿用状态图和自定义图的现有替换。 |
| [split-button](#r-split-button) | 工程验收通过 | Avalonia 12.2.0，Skia、实际 SplitButton 和浮层 | LTR/RTL 两段在窗口坐标相接，过渡重合 1 DIP。主区各触发一次且不打开下拉，次区只打开浮层，弹层动作各命中一次，关闭后主按钮可聚焦。 | 保持原分割样式、附加菜单和主操作隔离。 |
| [tooltip](#r-tooltip) | 工程验收通过 | Avalonia 12.2.0，Skia、固定位置 118 DIP 的混排裁剪文字 | 实际悬停且经过 40 ms 延迟后显示完整提示。指针停在原地，RTL→LTR 保持同一浮层，提示左右边贴目标。目标 x=461–579，箭尖 x=555→485 均落在原目标。移出关闭，放宽至 650 DIP 后不再弹出。 | 现有 Tooltip 与 OverflowTip 消费弹层的实时位置。 |
| [dropdown-button](#r-dropdown-button) | 工程验收通过 | Avalonia 12.2.0，118 DIP 按钮与 220 DIP 菜单，Skia | 原显式右对齐在 RTL 跑到锚点左边。修复后默认在 LTR/RTL 各沿阅读起始边，显式右对齐在两方向都保持右边，已打开菜单原地更新。实际第二项只触发一次，Esc 后回到按钮。 | 保留原 Placement 属性默认值，并解析显式物理边。 |
| [qr-code](#r-qr-code) | 工程验收通过 | Avalonia 12.2.0，Skia 窗口帧逐像素比较与 macOS Vision 解码 | 两方向图面像素矩阵相同，定位图案未反向，分别外部解码均得到 AtomUI اتجاه ABC 123。Loading 展示指定遮罩，Expired 的真实按钮各只触发一次刷新，编码值保持。 | 使用实际渲染像素和独立解码器。 |
| [skeleton](#r-skeleton) | 工程验收通过 | Avalonia 12.2.0，Skia、实际复合 Skeleton 和独立占位变体 | 三行 180/224/103 DIP 在 LTR/RTL/LTR 均贴阅读起边，头像随顺序换边。按钮、输入、图片和自定义节点保持可见并切换扫描状态。移除复合占位后原内容在同一外框显示并可点击，关闭动效后仍可重新加载。 | 检查实际占位图形的内框和可见性。 |
| [progress-bar](#r-progress-bar) | 工程验收通过 | Avalonia 12.2.0，Skia、线形/竖向/分段/圆形/仪表盘真主题 | 0/25/100 分别验证。水平 25% 填充 48 DIP 并随阅读边换向，竖向高度按同一轴计算；分段位置随阅读方向。仪表盘指定左缺口最初在 RTL 跑到右侧，修复后两方向的左侧像素均为背景，右侧均为原红色圆弧。圆形和仪表盘百分比不变。 | 只固定圆弧绘图坐标，文本仍使用宿主方向。 |
| [watermark](#r-watermark) | 工程验收通过 | Avalonia 12.2.0，Skia、旋转 −19° 的文字与非对称图片平铺 | 修复前 RTL 图片在上部采样区改变 19678 像素。修复后切向的两种字形采样区均为 0 像素差；显式打开镜像仍改变图案。底层两次按钮点击均命中，移除 Glyph 释放原装饰。 | 保持平铺偏移、间距与显式镜像独立。 |
| [card](#r-card) | 工程验收通过 | Avalonia 12.2.0，Skia、真实 Card 的封面、操作、标签及 Meta/网格 | 不等宽的两个操作和 Extra 在两方向分别触发一次，标题、封面与操作区不重叠。封面两侧像素保持原向。点击切到第二页后换 RTL，同一标题和正文保留，点击首项返回。Meta 和双项网格均保持可见。 | 继续使用现有嵌入 TabControl。 |
| [menu](#r-menu) | 工程验收通过 | Avalonia 12.2.0，Skia、实际两级 Menu 和右键 ContextMenu | 原 RTL 左键退出了第一层，修复后从第二项进入其子级，物理右键退回一层，Esc 关闭。组头和分隔项不执行命令。12 项的右键菜单从点击实点打开，三项视口内滚到首尾，分别点中原项。 | 公共菜单交互先处理物理键，再复用原开合语义。 |
| [modal](#r-modal) | 工程验收通过 | Avalonia 12.2.0，实际 OverlayDialogPresenter 与独立 DialogWindow | 原独立窗打开在局部 RTL 中却显示 LTR。修复后两宿主打开均为 RTL，原地切 LTR 保留同一编辑内容、焦点和值。Overlay 手柄从实际标题向右下拖 (45,23) DIP，表面位移同值。两个宿主的 Esc/Enter 分别返回 Rejected/Accepted，均让发起按钮重新聚焦。 | 独立窗口绑定到与覆盖层相同的局部作用域。 |
| [design-themes](#r-design-themes) | 工程验收通过 | Avalonia 12.2.0，AntDesign、Shadcn、PrimeNG 分别通过正式包注册入口启动 | 三个运行时必要资源分别处于实际语言。普通、提交、重置按钮都测试图标起始边和两方向真实点击。Shadcn 的三份按钮主题覆盖模板通过。实际浮层保留 owner 方向及箭尖锚点。 | 颜色差异复用同一套几何验收，实际加载对应主题。 |
| [breadcrumb](#r-breadcrumb) | 工程验收通过 | Avalonia 12.2.0，Skia、三层实际 Breadcrumb 和第三层菜单 | 首尾两层中心在 LTR 为 293/454.5 DIP，在 RTL 为 747/585.5 DIP。中间层两次发出相同业务导航对象，分隔区域点击无事件。末层带菜单时锚定当前按钮并继承局部方向，菜单动作各命中一次。 | 沿用现有 Breadcrumb 项和菜单契约。 |
| [nav-menu](#r-nav-menu) | 工程验收通过 | Avalonia 12.2.0，实际 Inline、折叠 Inline、Vertical 和 Horizontal 模板 | RTL 原来物理左键无法展开。修复后左键展开并点中原业务叶子；换向保留原选择与路径，折叠后再展开恢复原路径。Vertical/Horizontal 两方向打开实际浮层并返回后 ItemKey 始终为 leaf。 | 保留原业务树状态。 |
| [message-box](#r-message-box) | 工程验收通过 | Avalonia 12.2.0，实际 Confirm 消息框和覆盖层宿主 | 两方向均呈现指定的 Proceed 和 Stay here。点击 Proceed 触发一次 Confirmed 并返回 Accepted，按 Esc 触发一次 Cancelled 并返回 Rejected，均将焦点归还发起按钮。 | 复用已验收的 Dialog 宿主。 |
| [color-picker](#r-color-picker) | 工程验收通过 | Avalonia 12.2.0，Skia、正式纯色选择器包、真实内嵌与弹出色谱 | 在 12%、50%、86% 三处实际点击，内嵌与弹层分别同色。LTR 得 #625D57/#624A31/#62380D，RTL 得 #62370B/#624A31/#625C55。可见色值输入和 Alpha 轨道，确认提交实际色值，取消保留上一次值。 | 色谱渲染与取色一起随坐标转换。 |
| [border-beam](#r-border-beam) | 工程验收通过 | Avalonia 12.2.0，Skia、294×122 DIP 非对称圆角与边框 | 两方向的冻结帧分别有 607/608 个光带像素，均处于外围轮廓。连续帧证明动效在移动，覆盖层下方按钮分别命中，禁用后扫描到 0 个光带像素。 | 使用固定采样区验证后继续使用原动效与命中路径。 |
| [gal-shell](#r-gal-shell) | 工程验收通过 | macOS、Avalonia 12.2.0，Desktop WorkspaceWindow 真模板与 Chromium 本地 Browser Gallery | 桌面中文版从标题栏设置选 RTL，语言及原路由不变，新窗口继承 RTL，强制 LTR 时两窗同步，再恢复跟随语言。浏览器菜单三态均能切换，Community 页保持选择，RTL 侧栏移至右侧。修复后品牌 SVG 字形仍正读。 | Browser Debug 的 hot-reload-settings.json 和 favicon.ico 返回 404，内容、菜单和 WASM 资源均正常载入。 |
| [gradient](#r-gradient) | 工程验收通过 | Avalonia 12.2.0，Skia、实际内嵌与弹出渐变编辑器 | 第一步拖动原本发布旧 offset 0.36；更换数据后旧活动位置会覆盖新端点。修复后两个方向拖中点都提交 0.6796，红蓝端点保持 0 和 1。移除中点只减少对应手柄，弹出视图方向正确，取消保留原渐变。 | 发布渐变前更新活动停止点，更换渐变时同步位置。 |
| [statistic](#r-statistic) | 工程验收通过 | Avalonia 12.2.0，Skia、实际 Statistic、StatisticCountUp 和 TimerStatistic | 原 RTL 时 − 的 x=617.3，首数字 x=512.6，负号倒到后面。修复后 RTL 的 x=509.7/521.0，−12,345.67 正序；前后修饰跟随阅读方向。计数到 25 无反跳，原计时截止一次，结果显示 00.000。 | 只固定位于生成数值段落内的方向。 |
| [popup-confirm](#r-popup-confirm) | 工程验收通过 | Avalonia 12.2.0，Skia、靠边实际 PopupConfirm | 打开中双向切换，箭尖始终落在原触发按钮。内部辅助操作不关闭浮层，两按钮实际命中，取消与确认分别且只发出一次对应结果，焦点回触发项。 | 沿用 FlyoutHost 的方向与定位。 |
| [avatar](#r-avatar) | 工程验收通过 | Avalonia 12.2.0，Skia、真实 Avatar 源图和四人 AvatarGroup | 两方向不对称源图分别采到相同的左右像素。首项始终在阅读起点，+2 浮层包含第三、第四人的原实例，实际点击命中第四人，完整业务集合保持原顺序。 | 使用现有折叠和图片加载路径。 |
| [float-button](#r-float-button) | 工程验收通过 | Avalonia 12.2.0，Skia、实际双 ScrollViewer、浮动组和 BackTop | 换向前后触发器离实际右边 31 DIP，原配置的左展开在 RTL 曾跑到触发器右侧，修复后固定朝左。两个实际动作各触发一次，关闭复开正常。滚动进度为 0.4898，回顶部只清零第一个视口，第二个保持 160 DIP。 | 物理画布负责展开位置，菜单内容继续继承方向。 |
| [calendar](#r-calendar) | 工程验收通过 | Avalonia 12.2.0，Skia、实际公历与农历 Calendar、跨周三天标记 | 2026-11-07 起至 11-09。带周号时两段范围标记随单元格，RTL 中本周日期换序，起点中心 794→246→794 DIP。实际点击起止日期得对应公历值及农历日，单独切向无选择事件。 | 商品状态使用 Calendar 单值，范围条只描述业务区间。 |
| [gal-zoom](#r-gal-zoom) | 工程验收通过 | Avalonia 12.2.0，实际 ShowCaseItem 与 ShowCaseZoomOverlayHost | RTL 中 382 DIP 的显式 LTR 示例被搬入放大舞台，视觉顺序和两个不同宽度控件的点击均保留。打开时可换向，关闭恢复原内容实例并让同一放大入口重获焦点。 | 关闭恢复发起焦点，卸载只释放引用与舞台。 |
| [mentions](#r-mentions) | 工程验收通过 | Avalonia 12.2.0，Skia、实际多行 Mentions 和两个候选 | 第二行输入 @Al，浮层 y=93 对应编辑器第二行，LTR/RTL 的 x=338/682。点击第二候选只替换触发范围，保留两行与尾部文本，光标停在提交位置，随后输入和退格回到原值。 | 继续使用原文本索引和光标锚定。 |
| [auto-complete](#r-auto-complete) | 工程验收通过 | Avalonia 12.2.0，Skia、四种实际输入表面和候选浮层 | 普通、搜索、多行和紧凑组合均在混排词中插入 X，再实际选择第二项。LTR/RTL 各四次保留正确完整文本及末尾光标，多行保留换行；紧凑缝误差 ≤2 DIP。 | 沿用现有补全选项的提交语义。 |
| [form](#r-form) | 工程验收通过 | Avalonia 12.2.0，Skia、实际 Form/required 校验和动态项 | 同一必填错误在换 RTL 后依然属于原字段，原编辑焦点保留。横向标签在 RTL 起始边，纵向在输入上方。提交混排值归原用户键，重置恢复原值。删除一个动态字段保留另一个及其文本。 | 现有验证生命周期与字段所有权。 |
| [dg-header](#r-dg-header) | 工程验收通过 | Avalonia 12.2.0，真实分组 DataGrid、六字段 A–F 含隐藏 C | 初次隐藏 C 时 D 表头比单元格多出 104 DIP。修复后压差 ≤1 DIP。两方向各从实际边拖 18 DIP，D 宽 104→122；挪至 B 邻接后 D 的显示索引 3→1，表头仍与正文重合。点击排序指示仍属于 D 字段。 | 共用活动表头的坐标并保持同一列的指针捕获。 |
| [cascader](#r-cascader) | 工程验收通过 | Avalonia 12.2.0，Skia、实际三层内嵌 CascaderView 与浮层 | 两种方向在屏幕相邻方向进层、反向回父级，键盘提交同一叶子。搜索只得原节点，浮层实际点三级后提交同一业务叶子，路径保留 Root/Folder/leaf。 | 沿用原节点键与方向键解析。 |
| [ellipsis](#r-ellipsis) | 工程验收通过 | Avalonia 12.2.0，Skia、共享抽象的最小消费宿主，163 DIP 两行 | 两方向的 Start 保留 END，End 保留 BEGIN，Middle 同时保留两端。é 同簇保留，实际点展开恢复原混排全文及完整行数，收回重现原两行文本。 | 临时子类仅提供可挂载的消费宿主。 |
| [marquee](#r-marquee) | 工程验收通过 | Avalonia 12.2.0，Skia、实际 227 DIP MarqueeLabel 与长短混排文 | 短文不启动动画，长文真实帧在两种方向分别变化 2179、2145 像素。实际绘制横轴比例均 +1，字形保持正读，光带在原裁剪区内。移除控件后动画视觉树释放。 | 桌面标签验收实际普通动画路径。 |
| [gal-code](#r-gal-code) | 工程验收通过 | Avalonia 12.2.0，真实 Gallery 源码抽屉与 AvaloniaEdit 代码编辑表面 | RTL 抽屉中代码正文采用 LTR，查找表面为 RTL。查到第二个 Build(12) 后实际复制得到原字串及括号。换向保持源码和选择位置，关闭后原入口重获焦点，编辑器从视觉树释放。 | 宿主方向与代码文档方向分别由现有模板表达。 |
| [dg-frozen](#r-dg-frozen) | 工程验收通过 | Avalonia 12.2.0，实际六列 DataGrid、412 DIP 视口 | 公用 Left/Right 分别固定一列和两列，两方向公开列归属与物理边一致。两区坐标在滚动后保持。实际拖柄到 0/212 与 212/212 时阴影分别为关/开和开/关，中区单元仍能命中。 | 局部布局继续按项顺序，公开冻结侧按屏幕定义。 |
| [tour](#r-tour) | 工程验收通过 | Avalonia 12.2.0，真实 Tour、两异向目标与嵌套滚动 | 第二个 RTL 目标的剪孔原先右移 147 DIP，滚动后还会留在原 Y。修复后实际按钮中心和孔中心误差 ≤1.5 DIP，滚动 40 DIP 并换向仍可点中同一目标；实际 Next/Previous 保留原两步身份。 | 图层和剪孔统一使用目标矩形的变换。 |
| [gal-show](#r-gal-show) | 工程验收通过 | Avalonia 12.2.0，窄 493 DIP 真 GalleryShowCaseHost 与吸顶条 | 滚动偏移为 150，LTR/RTL/LTR 的吸顶条顶边均 y=160，示例按钮在其下方且实际可点。声明 LTR 的示例保持原顺序，切到语义区后显示同一合法预览。 | 沿用原吸顶逻辑和页面导航状态。 |
| [image-previewer](#r-image-previewer) | 工程验收通过 | Avalonia 12.2.0，Skia、真实单图与三图窗口预览 | 两方向点击第二个封面打开 B，初始源图横轴保持正向。实际缩放到 1.5、旋转 π/2 后换向，变换及图片身份保留，翻转一次仅反转一个横轴。实际前后翻页按原集合顺序，关闭恢复焦点。单图按显式配置的封面与当前项打开。 | 图像画布按固定坐标呈现，窗口与工具栏用原 owner 方向。 |
| [splash](#r-splash) | 工程验收通过 | macOS arm64，真实启动进程及 AtomUI-Startup 首帧事件 | 指定启动 RTL。修复前 Splash 的窗口及内容首帧仍是 LTR，主窗首帧已是 RTL。修复后两个首帧均为 RTL，Splash 进度条可见，主窗两块按 RTL 布置，Ready 时 Splash 已隐藏。 | 固定方向在启动提交前应用。跟随语言的主窗方向由已提交语言提供。 |
| [tree-view](#r-tree-view) | 工程验收通过 | Avalonia 12.2.0，Skia、三层实际 TreeView 和 218 DIP 嵌套滚动视口 | RTL 用左键展开并进入下一级，右键返回。原首段空白未命中；修复后行首、中、尾均命中同一表头。拖拽两方向的预览中心均与实点同坐标，原叶子移入指定父项，结束释放预览。 | 保留缩进、滚动范围和业务节点身份。 |
| [tree-select](#r-tree-select) | 工程验收通过 | Avalonia 12.2.0，局部 RTL 三层真实 TreeSelect | 在 LTR 宿主内点击打开 RTL 候选树。实点 Alpha、Beta 后只产生对应两个键，父项为部分选中，第三个叶子未选。打开时换 LTR，原树实例和两个键保留。点击 Beta 标签关闭钮，只清除 Beta。 | 沿用候选树联动、标签关闭与局部方向传递。 |
| [dg-row](#r-dg-row) | 工程验收通过 | Avalonia 12.2.0，实际 DataGrid 选择列、详情列、重排列和虚拟视口 | 左右两方向实际勾选并展开第 2 行的详情，显示 Details for 1。拖柄 x=319/721 DIP，松手后源集合均为 0,2,3,1,4,5…，选中键与详情同属键 1。滚到底后回到该行，选择及详情正确恢复。 | 沿用实际列部件及稳定行键。 |
| [dg-filter](#r-dg-filter) | 工程验收通过 | Avalonia 12.2.0，实际 DataGrid 菜单、树过滤器和两个本地字段 | 从不同列头打开后分别切到 RTL 和 LTR。实点 Even、Blue，再用 Enter 提交。结果 12→6→3，两字段条件交集正确，对应图标变为活动。两次焦点均回到原 DataGridFilterIndicator。 | 焦点在浮层确认后归还触发器。 |
| [transfer](#r-transfer) | 工程验收通过 | Avalonia 12.2.0，实际 ListTransfer 与 TreeTransfer | LTR 源/目标中心 x=107.5/364.5，RTL 为 932.5/675.5，箭头方向分别 +1/−1。实点转入 Alpha、Charlie，筛选 Alpha 后移回，目标只留 Charlie。单向模式隐藏返回，树的原 Charlie 键被转入且父节点保持展开。 | 验证使用的列表选择及过滤路径已通过。 |
| [gal-sem](#r-gal-sem) | 工程验收通过 | Avalonia 12.2.0，真实 Button 与 InfoFlyout 页面，普通模板与独立浮层 | 两种方向的高亮均同心，比真实目标四边各多 2 DIP。移开、切 Tab、卸载后无旧装饰。实际跨根的 FlyoutHostPopupRootStyle 在 RTL 得到 #CC35477D、12 DIP 内边距和 4 DIP 圆角。 | 场景专用 Style 由编译后的 AXAML 声明命中。 |
| [gal-assets](#r-gal-assets) | 工程验收通过 | Avalonia 12.2.0，真实 IconShowCase 和 PaletteShowCase | RTL 的 GithubOutlined 预览横轴最初为 −1，修复后为 +1，点击复制原资源名。第二个色块悬停显示同一 LTR Hex，实点复制精确值；返回图标页面后原资源项可重新获得焦点。 | 固定预览图形与色值的固有方向，色块支持指针及键盘复制。 |
| [window](#r-window) | 工程验收通过 | macOS arm64 原生 NSWindow；Linux arm64，独立 X11/Xvfb 与 Openbox | macOS 中 Window 和 ReactiveWindow 同时切换，第二窗局部 LTR 生效。全屏 1728×1084，退出恢复 610×450、标题栏及焦点。自绘窗口原 RTL 西东缩放区对调；修复后原生指针在 LTR、RTL 四边分别移动 −28/+28/−25/+25 像素，对侧位移为 0。 | 实际 X11 窗口管理器完成缩放，macOS 原生窗口提供全屏与宿主证据。 |
| [window-title-bar](#r-window-title-bar) | 工程验收通过 | macOS arm64 原生 NSWindow；Linux arm64，独立 X11/Xvfb 与 Openbox | macOS 自定义附加区避开原生按钮，两方向左右栏中心保持 139.5/650 DIP。Linux 的 LTR、RTL 各实际点击两个不同命令；535 像素窄窗仍正确。由按钮拖出不移动窗口；由空白拖动，两方向窗口原点均右移 36、下移 20 像素，命令次数不变。 | 平台按钮与附加区使用物理布局，正文和文字保留原方向。 |
| [gal-pages](#r-gal-pages) | 工程验收通过 | Chromium Browser Gallery，真实 Gallery Form、TabStrip 与原生桌面窗口案例 | Overview、Community 路由随全局切换，命令、品牌与二维码保真。真实表单换向后提交 37.25 Dollar，电话保留 +87 与 13800138000。原溢出搜索曾对 Tab-29 无匹配，修复后查到唯一业务项，RTL 时浮层保持打开，实点提交原项。窗口实例的标题、四边拖动及全屏见对应验收。 | 正常入口由产品清单与 Gallery 目录定向测试校对。 |
| [upload](#r-upload) | 工程验收通过 | Avalonia 12.2.0，四种真实列表、受控传输与默认上传入口 | 进行中、完成、失败项换向后身份及顺序保留。RTL 四种列表实点重试均以原 ID、原内容源启动第二次尝试，旧错误清除，其他项进度不变。重复点击只发起一次，失败回调内再次重试成功，重置期间拒绝追加尝试。另已实测删除、预览、单文件拖入及触发器重挂载。 | 新旧探针分别得到缺少重试入口和通过结果。上传探针已删除，传输和文件源回归 20/20。四种语言的重试目录和 Gallery 启动复验通过。 |
| [list-view](#r-list-view) | 工程验收通过 | Avalonia 12.2.0，Skia、实际 ListView 与底部分页器 | 60 条数据筛选为 30 条，真实第 2 页显示两个组的 8 条数据。收起 Alpha 保留页码、焦点和原已选项。变更筛选及翻页后仍按原组键保留状态；切到 RTL 后箭头在阅读起点，键盘展开恢复原 8 条和选择。视口滚到底并返回后，RTL 行尾实点命中原键 22。相同标签的两组可独立开合。 | `IsGroupExpansionEnabled` 默认关闭。已验收运行时绑定换源和关闭展开功能。具体控件探针已清理，扩展了既有共享条目投影用例。 |

### 首批控件验收快照

`feature/LTR` 基线 `f1fe32ec4769`，当前源码和测试改动摘要 `d4293bbd530a59e2`。2026-11-30 在 macOS arm64 使用 Avalonia 12.2.0、Debug/net10.0 验证。真实桌面与 Headless 驱动退出后已清理临时源码和产物。清理后的定向测试为 Controls 18/18、Gallery 目录及本地化 2/2。控件成员布局比较 13 个改动文件、11 个控件，对当前基线无新增问题。源码注释检查零违规。

按路径调用的首轮验证构建通过，记录了 1,132 个通过的用例。Gallery 自动计数包含显式运行的性能用例，报告总数 3、实际执行 2，导致脚本返回未通过。对实际关联的 `GalleryCatalogCoverageTests` 使用精确过滤器复验，2/2 通过。性能用例保留其原运行条件。

### 2026-12-01 继续验收快照

验收清单已登记 80 项，剩余 32 项。源码及测试快照摘要 1a32ea51964082c2。本轮定向检查通过 53 项，其中 Core 14、Controls 18、DataGrid 16、Gallery 目录 2、GalleryBase 工作区 3。桌面 Gallery 与 Browser Debug 编译均为 0 错误，继续按源码变更范围执行最终检查。

macOS 原生窗口验证使用 NSWindow 截图，A/A 与复原后均为零像素差，1 DIP 扰动可检测。窗口及标题栏的尚未验收项见对应行。桌面和浏览器临时窗口已关闭，已删除独立原生取证工程。浏览器最终页面用清理后的本地构建产物验证。

### 2026-12-01 第二次验收快照

112 项中已有 110 项通过，待确认项为 Upload 的内置失败重试和 ListView 的分组展开。源码与测试改动摘要为 `1e02f9b18a29351a`。桌面 Gallery 和 Browser Debug 构建均无警告及错误。清理后定向测试 66/66，通过数分别为 Core 14、Controls 18、DataGrid 16、GalleryBase 16、Gallery 目录 2。改动中的控件成员布局和源码注释均无新增违规。

独立 X11 窗口由实际窗口管理器完成两方向的四边缩放及标题栏拖动。临时探针、截图及测试容器已清理。各项结论保存在本表对应证据行。

最后一批按路径运行的验证已完成构建，PrimeNG 7/7、Shadcn 47/47、Generator 775/775、GalleryBase 20/20。脚本为 Gallery 统计 43 项，其中一项性能测量标记为显式运行，实际通过 42 项并因计数不一致返回失败。过滤该显式用例后定向复验 42/42。

### 2026-12-01 完成验收

112/112 项工程验收已通过，源码及测试改动摘要为 `e8e8a03ad859a8a6`。Upload 和 ListView 均完成旧实现缺口核对、实际控件验收及临时取证清理。原有共享条目投影测试扩展到有重复引用的分组分页，覆盖分页标题计数和跨页 entry ID。清理后共享层 30/30、Gallery 42/42，Gallery 和 Browser Gallery Debug 构建均无警告和错误，`git diff --check` 通过。

控件布局核对覆盖 67 份源码、19 个控件，未发现新增成员结构问题。Upload、ListView 与共享集合视图的源码注释检查通过。
