# ColorPicker 桌面版实现原理

本文档描述 ColorPicker 桌面版的内部实现范围、源码职责、状态流、生命周期、资源边界和维护规则。公共设计与 API 契约见 [ColorPicker 桌面版架构设计](overview.md)，变化记录见 [ColorPicker Changelog](changelog.md)。涉及 Control Own Token 的实现应同时阅读 [ColorPicker Token 设计](token.md)。

编辑与提交的职责划分见 [ColorPicker 确认与取消设计](confirmation-design.md)：宿主拥有提交值，面板拥有候选编辑状态，确认操作执行写回，关闭通知负责结束编辑及释放订阅。

Popup 接入边界：`AbstractColorPicker` 负责业务状态和内容准备，color panel Popup 负责实际显示。模板重建或宿主切换时必须释放旧 Popup 事件并接入新的模板绑定与 Popup；普通外点、Escape、失焦和业务关闭在 pinned 状态下被拦截，detach、窗口销毁、跨 TopLevel 和无效锚点必须走生命周期关闭并释放 Popup host。完整状态机见 [Popup 钉住打开设计](../../other/popup/popup-pinned-open-design.md)。

## 1. 实现定位

本文档覆盖 ColorPicker 的控件实现、主题接入、状态同步和 Gallery 可见维护边界。具体属性注册、默认值、绘制细节和 AXAML selector 仍应直接阅读源码；本文只记录维护者必须理解的稳定结构和不变量。

## 2. 源码文件结构

Token 声明由 `AbstractColorPickerToken`（trigger 公共字段）、`AbstractColorPickerViewToken`（面板字段）和四个终端 Token 组成。
终端只拥有真实可渲染字段，显式基值的默认守卫使用终端自己的 TokenKind。`ColorPickerAttachedProperties` 注册可继承的内部附加属性，
供共享模板取值。属性形态和命名见 [控件研发标准](../../../../engineering/development/control-development-guidelines.md#控件属性形态与命名)。

| 源码区域 | 维护入口 |
| --- | --- |
| 宿主 | `AbstractColorPicker.cs` 管理 Popup、触发、Form 与编辑的开始和结束。两个派生类负责各自的提交值、触发器投影和选择事件。 |
| `ColorView/` | 两种面板持有候选值。`ColorPickerInput` 读取活动格式，`ColorSpectrum` 管理指针、键盘与色谱图层。 |
| `ColorSlider/` | 普通滑杆编辑单个通道。渐变滑杆负责活动色标，轨道管理色标位置和排序。 |
| `Themes/` | 各终端模板负责静态结构、主题状态、配置传递与语义标记。 |
| `Localization/` | 确认、取消与空值文案由生成的语言资源提供。 |

## 3. 核心类职责

`AbstractColorPickerView` 负责透明度、默认色板、有效输入与预览。具体面板处理颜色与渐变的差异，必须调用基类属性处理。普通面板保留 HSV 游标的精度，只有有效 RGB 或 Alpha 改变才回写 `Value`。渐变面板在初始化、外部重置和确认时隔离画刷及色标，保留方向、透明度与平铺规则。

## 4. 状态与数据流

`Value` 是绑定、触发器和 Form 的提交值。弹层首次打开时创建面板，并在同一生命周期内传递配置。每次开始编辑均从最新提交值初始化候选。关闭提交模式只提交候选，空值显示所用的白色游标不参与提交。显式确认、取消、外部重置与钉住的顺序见[确认与取消设计](confirmation-design.md)。

`ColorPickerInput` 订阅当前模板的编辑器，重套模板与卸载时解除旧订阅。确认模式直接读取正在编辑的文本，阻止无效提交。普通模式读取有效的数值属性。输入百分比按最接近的 Alpha 字节转换，仅切换格式或修改 RGB 分量时保留原透明度精度。

## 5. 生命周期与模板接入

生命周期规则：

- 构造阶段只注册必要状态，不依赖 template part。
- 模板应用时获取 part、建立事件订阅和绑定，并先释放旧 part 订阅。
- `OnApplyTemplate` 在连接 `PART_Popup` 的 pinned 模板绑定、事件和 dismiss 行为后，才把已有的业务打开状态投射到物理 Popup；Popup 外部关闭再回写业务状态。pinned 锚点暂时隐藏时，业务状态保持不变，物理宿主关闭并由共享 Popup 在锚点恢复后重开。
- 开启动画由共享 Popup 管理；`PopupSurface` 无论在 `Opened` 前还是后就绪，都必须进入同一开启动画路径。`Closed` 负责取消动画并清理当前表面登记，ColorPicker 不保存或补偿 Popup 的播放状态。
- 首次打开竞态、Popup 直接 Child 转发契约、pinned light-dismiss 全局审计与回归测试范式统一记录在
  [Semantic Part Popup 首次打开生命周期竞态案例](../../../../engineering/case-studies/semantic-part-popup-first-open-lifecycle-case-study.md)，本控件文档只维护 ColorPicker 自身不变量。
- 控件卸载、弹层关闭、窗口关闭、集合替换或 container recycle 时释放事件订阅和资源宿主。
- 确认模式下，普通关闭、卸载和模板重建不提交草稿；先结束编辑状态，再释放旧面板输入与操作区订阅。钉住弹层中确认或取消后按最新提交值重置候选，保持业务打开状态。物理 Popup 因无效锚点或宿主失效关闭时同样丢弃旧草稿，恢复显示不复活已失效候选。
- DynamicResource、TokenResourceBinder 或 C# binding 必须有明确 owner 和释放点。
- Browser 和 Desktop 宿主下的主题加载顺序不得影响 public API 语义。

稳定 template part 接入点：

- `PART_AlphaInput`：承载文本输入、过滤、显示或编辑入口。
- `PART_BValueInput`：承载文本输入、过滤、显示或编辑入口。
- `PART_CheckedMark`：稳定模板协作入口，重命名前必须同步主题和实现。
- `PART_ClearColor`：稳定模板协作入口，重命名前必须同步主题和实现。
- `PART_ColorFormatComboBox`：稳定模板协作入口，重命名前必须同步主题和实现。
- `PART_ColorIndicator`：展示指示器、进度、分页或状态反馈。
- `PART_ColorPreview`：稳定模板协作入口，重命名前必须同步主题和实现。
- `PART_ColorPreviewFrame`：承载根视觉、边框、背景或尺寸基线。
- `PART_ColorText`：承载文本输入、过滤、显示或编辑入口。
- `PART_ColorTextPanel`：承载集合项、布局面板或虚拟化内容。
- `PART_DecreaseButton`：承载用户触发入口、导航或关闭动作。
- `PART_EmptyColorFrame`：承载根视觉、边框、背景或尺寸基线。
- `PART_Frame`：承载根视觉、边框、背景或尺寸基线。
- `PART_GValueInput`：承载文本输入、过滤、显示或编辑入口。
- `PART_GradientColorSlider`：稳定模板协作入口，重命名前必须同步主题和实现。
- `PART_HValueInput`：承载文本输入、过滤、显示或编辑入口。
- `PART_HexValueInput`：承载文本输入、过滤、显示或编辑入口。
- `PART_HsvValuePanel`：承载集合项、布局面板或虚拟化内容。
- `PART_IncreaseButton`：承载用户触发入口、导航或关闭动作。
- `PART_InnerEllipse`：稳定模板协作入口，重命名前必须同步主题和实现。
- `PART_InputTarget`：承载文本输入、过滤、显示或编辑入口。
- `PART_LayoutRoot`：承载根视觉、边框、背景或尺寸基线。
- `PART_PaletteGroup`：稳定模板协作入口，重命名前必须同步主题和实现。
- `PART_Popup`：承载弹层宿主、打开关闭或候选内容。
- 其他 10 个 part 按相同生命周期规则维护。

Semantic Part marker 的维护边界：`ColorPickerTheme.axaml` 与 `GradientColorPickerTheme.axaml` 各自承载 `semantic-body`（`PART_ColorIndicator`）、`semantic-description`（`PART_ColorText` / `PART_ColorTextPanel`）与 `semantic-popup-root`（`PART_Popup` 直接子节点 `ColorPickerPopupRootFrame`——`Border` 子类，向内容层 `ArrowDecoratedBox` 转发 `IArrowAwareShadowMaskInfoProvider`，共享 Popup 的箭头布局与阴影遮罩机制只识别直接 Child；语义边框贴合弹层外沿，对齐上游 popup root）三个静态 marker；共享 `ColorBlockTheme.axaml` 承载 `semantic-content` marker（`PART_ColorPreview`）。`content` 部件声明 `CrossNestedOwners=true`，route 以 `.semantic-body` 为锚点经第二个 `/template/` 跨入 ColorBlock 自身模板，弹层内的 ColorBlock 实例（清除示例、颜色预览）不带 `semantic-body`，不会被误命中。`popup.root` 不落在弹层 View 模板内的原因：View 由 `CreatePresenter()` 在打开时动态创建，其模板节点的 `TemplatedParent` 链断在 View 上，owner 的 `/template/` route 在 overlay 弹层下不可达；静态包裹 Border 经 TemplatedParent 传播保持可达且默认零视觉影响。

## 6. 交互与事件处理

ColorPicker 的交互事件应从输入源收敛到控件级语义事件：

- Pointer、keyboard、focus 和 command 事件不应绕过 Avalonia 基础控件语义。
- 弹层、窗口或 overlay 类路径必须稳定处理打开、关闭、取消、重复打开和宿主失活。
- 集合类路径必须稳定处理 container prepare、clear、过滤、分组和虚拟化回收。
- 输入类路径必须保持 Form、validation、clear、placeholder 和键盘行为一致。

清空操作先结束当前颜色的编辑投影，再通知宿主。活动色标按实际命中的滑块识别，按偏移稳定排序后用同一实例取得新的索引。替换渐变即使复用滑块，也要更新活动颜色。

确认模式的输入事件收敛为候选编辑、确认、取消三类操作。候选编辑不通知 Form；确认先同步有效输入，再写回宿主，随后对非空值发出一次 `ValueSelected`，最后请求关闭。关闭回调不能重复提交或再次发出选择事件。默认模式仍按原有 `ValueSyncStrategy` 与关闭事件处理，完整矩阵见 [确认与取消设计](confirmation-design.md)。

## 7. 内部算法与关键流程

- 色谱选色环的绘制中心受圆角与半径约束，取色仍使用完整栅格。标准饱和度与明度平面叠加水平色相渐变和透明黑至黑色的纵向渐变。透明黑确保中间明度不会混入白色。
- 其他轴组合或受限范围按实际像素生成图层。新的请求、替换模板和卸载取消旧请求，发布使用同一批尺寸、范围、颜色表与图层。每个图层独占一张位图，失效后释放。
- 通道滑杆复用线性画刷。色相在六个扇区内分别插值，其他通道由两个端点决定。触发器与编辑轨道分别持有水平画刷，沿同一方向显示 0% 到 100% 的色标。触发器从当前提交值读取色标集合和透明度，轨道按编辑中的滑块更新独立色标。原画刷坐标只用于业务值，后续拖动不会改写旧快照。
- 输入行从两侧分配格式与透明度框，中间区域由当前格式占用。RGB 三列平分，HSV 给包含百分号的饱和度与明度预留更多宽度。水平间隔和列间隔读取面板的 `EditorSpacing`。

## 8. 资源、性能与 AOT 边界

渐变 trigger 代码只按当前 stop index 维护文本子节点的 active-stop 样式类。ControlTheme 对该类编译绑定宿主当前 InactiveStopTextColor；取消激活后由面板 TextElement.Foreground 继承，局部主题发布及禁用往返不会保留一次性拷贝的画刷，用户本地前景仍优先。

四个公开终端通过各自的 TokenResource 读取 Own Token，并用 Setter 将共享部件需要的值传给内部附加属性。普通和渐变视图
分别用自己的 Token 设置公开 `SliderTrackHeight`。视图通过 `AddOwner` 复用原有附加属性注册，滑轨模板通过编译绑定读取同一个
继承值。Popup 中公开 View 的动效默认来自自身 EnableMotion；运行时宿主只绑定内部 HostIsMotionEnabled 输入，false 状态由 AXAML Setter 关闭 View 动效，用户显式 View.IsMotionEnabled 本地值仍优先。该 Content 节点不在 trigger 模板 selector 链内，宿主输入沿既有一致生命周期绑定传递。

Popup 中公开 View 与 NumericUpDown / LineEdit 等公开输入框保持独立身份，View 明确指定数值编辑器的紧凑字号及布局。

预设项位于公开 Collapse 之后：Collapse 保留自身身份，`PaletteColorItem` 在 attach 时复用 `TokenOwnerForwarding` 跟随 PaletteGroup，detach 时释放并清除转发值。ThemeScope 的 internal attached setter 无法从 AXAML 访问。WrapPanel 间距通过 PaletteGroup 的普通 PaletteSpacing 属性声明式传入。勾选 Icon 保持自身身份，前景由 PaletteColorItem.CheckedMarkForeground 明确投射；分隔线保留 BorderBrush，厚度经既有过滤转换器只取左边。

色谱按完整栅格坐标读取指针与 HSV。绘制选色环时，根据当前环半径内缩色谱边缘和圆角弧，令整圈留在色谱内。内外描边在接缝处重叠，避免两条独立抗锯齿边缘之间透出底色。此投影只决定绘制位置，释放指针或改变选色环尺寸时仍保留已选的 HSV 值。

ColorBlock 的 Size 由 ControlTheme 状态 Setter 投射至 Width/Height。色谱 bitmap、选中颜色和测量半径属于运行时数据，代码写入使用 SetCurrentValue。RGB/HSV 数据端点的诊断说明只围绕相应语句，不豁免主题 chrome。空色斜线使用每实例缓存 Pen，资源值变化更新画笔，无非 Visual 资源订阅。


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

## 9. 维护不变量

维护 ColorPicker 时不得破坏：

- Public API、默认值、事件顺序和 Gallery 可观察行为。
- Template part 名称、ControlTheme key、伪类和资源 key。
- 旧 template part、事件订阅、Popup/Flyout/Window host 和 collection view 的释放路径。
- Light/Dark、Browser/Desktop 和不同 SizeType 下的主题一致性。
- 控件文档、源码 public surface、Token 类型或生成数据与源码契约的一致性。

### 弹层动效接入约束

AbstractColorPicker 实例拥有公开配置，主题提供 Popover ZoomBig 默认，实际 PART_Popup 单向消费。共享几何计算不通过 SetupPopupProperties 本地赋值改写用户 Motion；纯色/渐变、确认与颜色事件保持原合同。

固定模板关系优先用声明式绑定；运行时可替换目标的绑定随会话退役，配置对象与静态默认工厂不捕获控件。
具体数据流、坐标转换、默认准备与释放边界遵守[共享弹层接入契约](../../../../architecture/systems/motion/popup-motion.md)；模板更换后旧 Popup/Surface 必须可回收，本文不另设方向算法或播放状态机。

## 配色与对比度

色板色块的颜色来自应用。勾标的首选颜色由主题按色块明暗给出（浅色色块为 `ColorTextSecondary`，深色为 `ColorWhite`），实际绘制的 `CheckedMarkForeground` 经 `PaletteColorItemThemeBindings.CheckedMark`（`OnApplicationFill`，`IndicatorOnFill`）在色块上求值，保证不低于 3∶1。[实例配色与对比度](../../../../architecture/systems/theming/instance-surface-contrast.md)

## 10. 测试与验证

推荐验证：

- 纯文档改动运行 `git diff --check` 并检查相对链接。
- 控件 API 或行为变更按[单元测试与验收规范](../../../../engineering/development/test-value-and-lifecycle.md)完成临时验收。
- DataGrid 数据内核变更运行 `tests/AtomUI.Desktop.Controls.DataGrid.Tests`。受影响的 DataGrid 控件行为按场景临时验收。
- Gallery 示例或源码片段变更临时验收对应页面。
- 确认与取消能力按 [专项验证矩阵](confirmation-design.md#10-验证要求) 验证默认兼容、候选隔离、清空确认、取消与所有关闭路径；临时验证代码的去留遵循项目测试生命周期规范。
- Semantic Part 契约与 marker 变更验收五部件 descriptor、模板静态 marker、默认主题 selector 边界、`IsPopupPinnedOpen` 公共 API，以及 overlay 弹层下生成 Style 命中触发区与 popup.root。
- AOT、生成器或动态数据路径变更按 Gallery NativeAOT 发布流程验证。

组件默认由主题按样式实例创建独立定义，并直接设置 OpenMotion/CloseMotion；实际 Popup 在播放前消费值类型几何，
不向配置 owner 回传默认定义，不以条件默认值压过应用普通 Style。定义及创建模板不反向持有控件，释放约束见共享弹层契约。
