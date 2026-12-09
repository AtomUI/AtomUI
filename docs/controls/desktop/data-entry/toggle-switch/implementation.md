# ToggleSwitch 桌面版实现原理

本文档描述 ToggleSwitch 桌面版的内部布局、状态流转、模板接入、加载动画、内容绑定、Form 和 Token 使用。公共设计与 API 契约见 [ToggleSwitch 桌面版架构设计](overview.md)，Semantic Part 契约见 [ToggleSwitch Semantic Part 契约](semantic-part.md)，Token 语义见 [ToggleSwitch Token 设计](token.md)，变化记录见 [ToggleSwitch Changelog](changelog.md)。

## 1. 实现定位

ToggleSwitch 的 public 桌面类型位于 `AtomUI.Desktop.Controls`，实际交互和布局实现位于 `AtomUI.Controls.AbstractToggleSwitch`。桌面层通过 `ToggleSwitchToken` 和主题文件提供 参考设计体系 风格视觉。本文档聚焦 AtomUI 增强层，不重新说明 Avalonia `ToggleButton` 的基础点击和键盘切换算法。

## 2. 源码文件结构

主要源码：

- `src/AtomUI.Desktop.Controls/Switch/ToggleSwitch.cs`：public 桌面控件，注册 `ToggleSwitchToken` resource scope。
- `src/AtomUI.Controls/Switch/AbstractToggleSwitch.cs`：公共 API、测量、布局、内容绑定、loading、hit test、Form 和渲染主逻辑。
- `src/AtomUI.Controls/Switch/ToggleSwitchContentPanel.cs`：跟踪内容期望尺寸的内部 Canvas，独立拥有两个内容 presenter 的排列。
- `src/AtomUI.Controls/Switch/SwitchKnob.cs`：把手绘制、加载指示绘制、把手宽度动画和加载动画生命周期。
- `src/AtomUI.Desktop.Controls/Switch/ToggleSwitchToken.cs`：ToggleSwitch 控件级 Token。
- `src/AtomUI.Desktop.Controls/Switch/Themes/ToggleSwitchTheme.axaml`：主模板、状态 selector、SizeType 分支和 Token 引用。
- `src/AtomUI.Desktop.Controls/Switch/Themes/SwitchKnobTheme.axaml`：把手主题、加载动画周期和动效。

## 3. 核心类职责

`ToggleSwitch` 是桌面包对外入口。它不新增 API，也不重写布局和交互，只把实例接入 `ToggleSwitchToken` scope。

`AbstractToggleSwitch` 是状态和布局核心。它负责读取 `IsChecked`、`IsLoading`、`SizeType`、`OnContent`、`OffContent` 等状态，计算轨道尺寸、把手位置、内容偏移和 Form value。

`SwitchKnob` 是内部把手，负责绘制圆形或胶囊轮廓以及 loading 状态的旋转弧线。

`SwitchTrack` 由默认模板按轨道几何绘制胶囊背景。交互反馈由有效激活触发，使用共享播放宿主，值状态仍由 `AbstractToggleSwitch` 提交。

## 4. 状态与数据流

基础状态流：

```text
IsChecked / IsPressed / SizeType / content / token
      ↓
MeasureOverride
      ↓
Track size + content desired size
      ↓
ArrangeOverride 的最终内容盒（已应用 Width/Height、Min/Max，不含 Margin）
      ↓
CalculateElementsOffset
      ↓
KnobRenderTransform + OnContentOffset + OffContentOffset
      ↓
ToggleSwitchContentPanel 平移内容 + Render 绘制最终轨道
```

切换或按压时，把手保留固定的布局槽，主题为目标平移和绘制宽度增量提供过渡。内容文字在固定槽中排列，偏移过渡直接更新渲染平移。尺寸和模板变化仍按正常布局流程计算最终内容盒。

loading 状态流：

```text
IsLoading changed
  → HandleLoadingState
  → set cursor local value / dispose cursor local value
  → SwitchKnob.NotifyStartLoading / NotifyStopLoading
```

Form 状态流：

```text
Form.SetValue(bool?) → IsChecked
IsChecked changed    → Form ValueChanged
Form.GetValue()      → IsChecked
Form.ClearValue()    → IsChecked = null
```

## 5. 生命周期与模板接入

`AbstractToggleSwitch` 构造时创建 `TransitionInitializationSession`，在挂载、分离及模板变更时复位。初次排列直接提交把手矩形与
内容偏移；owner 已加载且最终尺寸、把手排列有效后释放根控件的过渡覆盖。`SwitchKnob` 在模板构建时通过固定的
`TransitionInitialization.Mode="Owner"` 接入，与 owner 基线和自身 Loaded 汇合后恢复宽度过渡。主题只保留
`IsMotionEnabled` 条件，不订阅动态 Ready 属性；自定义过渡的绑定及最新集合也由属性系统保留并恢复。
程序赋值与初始化同步 checked 状态。指针或键盘的实际激活才提交反馈，分离及模板替换时释放租约。共享规则见
[状态动效初始化设计](../../../../architecture/systems/control-infrastructure/transition-initialization.md)，验证范围见
[状态动效初始化验证](../../../../architecture/systems/control-infrastructure/transition-initialization-verification.md)。

`OnApplyTemplate` 获取以下稳定 part：

- `PART_SwitchKnob`
- `PART_OnContentPresenter`
- `PART_OffContentPresenter`
- 可选 `PART_Track`
- `PART_MainContainer`

模板接入后，控件把当前 `KnobSize` 写入 `SwitchKnob`，再根据当前 `IsLoading` 同步把手 loading 状态。自定义模板省略把手的平移或宽度增量绑定时，控件使用 `TemplateBinding` 补齐。更换模板会清除旧把手的 `TemplatedParent`，使其释放对原 owner 的订阅。模板部件的其他生命周期管理主要涉及内容图标 relay binding 和 loading animation。

模板层级与 antd Switch 对齐：`PART_SwitchKnob` 位于外层 `Panel`（root 的直接子层），不在 `PART_MainContainer`（内容
`Canvas`，`ClipToBounds=True`）之内。内容 on/off presenter 的离屏裁剪依赖 `PART_MainContainer`，把手越出轨道边界的
自定义几何（负 `TrackPadding`、`KnobSize` 大于 `TrackHeight`）则不受该 Canvas 裁剪，例如 MUI 形态的 20px 把手
悬挂在 14px 轨道之外。此结构是内置模板的稳定保证，用户样式不得依赖 `PART_*` 或 `/template/` 重建。

Semantic Part marker 映射：`PART_SwitchKnob` 声明 `Classes.semantic-indicator="True"`，`PART_OnContentPresenter` 与
`PART_OffContentPresenter` 声明 `Classes.semantic-content="True"`，`root` 不声明 marker。三个 Part 与模板节点的映射是
静态 AXAML marker，不随 `IsChecked`、`IsLoading`、`SizeType` 或内容变化增删；轨道胶囊由 owner `Render` 直接绘制，没有
独立 track 节点，因此不对应任何 `.semantic-*` marker。完整契约见
[ToggleSwitch Semantic Part 契约](semantic-part.md)。

内容变化时，`SetupContent` 会释放旧 on/off 内容对应的 `CompositeDisposable`，再为新的 `PathIcon` / `Icon` 建立尺寸和前景色绑定。维护时必须保持内容替换和 disposable 释放成对出现。

`SwitchKnob` 在 `OnAttachedToVisualTree` 中根据 `_isLoading` 启动加载动画，在 `OnDetachedFromVisualTree` 中取消并释放 `CancellationTokenSource`。加载旋转使用共享无限动画 helper，并显式采用 `PlaybackBehavior.OnlyIfVisible`；ToggleSwitch 自身或 Visual 祖先不可见时 animation clock 暂停，重新可见后继续。

## 6. 交互与事件处理

Pointer press 流程：

```text
OnPointerPressed
  → if !IsLoading then base.OnPointerPressed
  → if knob not mid-animation
  → _isCheckedChanged=false
  → AdjustOffsetOnPressed
```

Pointer release 流程：

```text
OnPointerReleased
  → if !IsLoading then base.OnPointerReleased
  → AdjustOffsetOnReleased
  → InvalidateArrange
```

loading 状态下 pointer press/release 不进入基类逻辑，因此不会切换 `IsChecked`。键盘切换仍来自 `ToggleButton` 基类，维护 loading 行为时必须确认键盘路径也不产生业务不一致。

`HitTest(Point)` 只在控件 enabled 且非 loading 时返回 groove rect 命中结果。该接口用于自定义命中测试，不应把内容 presenter 或 wave 外扩区域作为可点击范围。

## 7. 内部算法与关键流程

### 7.1 测量与宽度计算

测量阶段分别测量 on/off content presenter，取二者最大宽度作为内容宽度；有内容时再叠加 `InnerMinMargin` 和
`InnerMaxMargin`，无内容时宽度收敛到 `TrackMinWidth`（与 antd 的 min-width 语义一致）。显式 `Width` 优先于内容
测量宽度（且不小于 `TrackMinWidth`）。期望高度使用 `TrackHeight`；把手、内容位置、绘制和命中区域统一使用最终排列内容盒。
内部内容画布汇报两个 presenter 的最大期望尺寸，使内容高度变化能够沿模板树触发 owner 重新测量。
owner 的偏移还依赖每个 presenter 的尺寸；画布测量完成时标记 owner 的排列失效，防止把手尺寸掩盖较小内容的尺寸变化。

`TrackHeight`、`TrackMinWidth`、`TrackPadding`、`KnobSize` 是 owner 级公开 StyledProperty（对应 antd Switch
`ComponentToken` 的 `trackHeight` / `trackMinWidth` / `trackPadding` / `handleSize`），默认值由 SizeType 主题分支从
`ToggleSwitchToken` 写入，Semantic Style 可以直接覆盖。`KnobSize` 变化时同步写入 `SwitchKnob.KnobSize`，四者均
`AffectsMeasure`。

### 7.2 把手位置

`HandleRect` 根据选中状态与目标把手宽度计算矩形。未选中时左侧与轨道相距 `TrackPadding`，选中时右侧保持相同间距。
根主题通过 `EnableHandlePressStretch` Token 控制按下时的几何反馈。开启时，把手目标宽度为常态宽度的 1.3 倍，
可见内容同步让位。关闭时，按住把手及内容保持原位，切换选中状态时仍使用同一平移过渡。
把手的位置与增加的绘制宽度采用同一时长过渡，部件在每帧绘制对应宽度的胶囊，端部半径保持为把手高度的一半。按下与切换期间沿用原有的布局尺寸。

### 7.3 内容偏移

`ExtraInfoRect` 根据当前状态和内部边距计算内容区域。默认字符串的垂直中心取自 `TextBlock.TextLayout` 中
各字体运行的真实字形轮廓、基线和 shaping offset，而不是含下伸预留空间的字体行盒。因此 On / Off、中文、
带下伸或组合字符的标签按其可见字形居中，不写死下移量。计算复用已完成的排版，仅在测量阶段提取轮廓边界并保存偏移数值，每帧排列不生成 Geometry；
空白、无可用字形度量及显式或隐式自定义模板 / 控件内容保持期望尺寸居中。
checked 时 on content 进入可见区域，off content 移到右侧不可见区域；unchecked 时反向处理。pressed 内容位移从当前
把手几何推导，不累计旧偏移。内容偏移使用 `PointTransition` 过渡，并通过 AXAML TemplateBinding 传给内部内容画布；
画布是 presenter 的唯一排列 owner，负责普通布局和每一帧偏移动画。既有自定义模板仍可使用标准 Canvas，owner 保留原有定位兼容路径；默认模板通过专用画布处理内容尺寸失效与动画排列。

### 7.4 轨道绘制

`AbstractToggleSwitch.Render` 使用 `DrawPilledRect` 绘制轨道。disabled / loading 的整体变暗不再由轨道单独绘制：主题的根样式 `^[IsLoading=True], ^:disabled` 把 `Opacity` 设为 Token `SwitchDisabledOpacity`（默认取全局 `OpacityLoading`），一次作用于整个开关（与 antd 一致，焦点轮廓一同变暗）；`SwitchKnob` 的 `LoadingBgOpacity` 读取同一 Token。轨道背景来自 `GrooveBackground`，通常由主题 selector 设置。

### 7.5 把手与 loading 绘制

`SwitchKnob.Render` 根据 `KnobSize`、`KnobWidthExtension` 和实际高度绘制圆形或胶囊把手，填充色来自标准的 `Background` 属性（主题通过 `HandleBg` Token 设置，`.semantic-indicator` 可直接覆盖）。loading 状态下，按当前 `Rotation` 在把手绘制区域中心绘制 90 度 arc，弧线沿用常态把手尺寸。`GetLoadIndicatorPen` 缓存 pen，并在 brush 引用变化时重建。

把手阴影由 `KnobBoxShadow`（主题从 `HandleShadow` Token 设置）派生：`SwitchKnob.OnPropertyChanged` 把
`BoxShadow` 转换为 `DropShadowEffect`，以 `BindingPriority.Style` 写入 `EffectProperty` 即时帧。同优先级下用户
样式帧后求值、后写入，因此 `.semantic-indicator` 的 `Effect` Setter 可以覆盖主题派生阴影；若 `KnobBoxShadow` 为
null 则清空派生效值。

## 8. 资源、性能与 AOT 边界

ToggleSwitch 不通过反射访问模板结构。模板结构由稳定 part 和 AXAML `TemplateBinding` 表达。

资源与生命周期边界：

- on/off 图标内容的 relay binding 必须在内容替换时释放。
- `IsLoading` 设置的 cursor local value 必须在退出 loading 时 dispose。
- `SwitchKnob` 的 loading `CancellationTokenSource` 必须在停止 loading 和 detach 时释放。
- 隐藏祖先下的 loading animation 不得继续推进 animation clock。
- Token 只表达尺寸、颜色、阴影、字体和加载动画周期，不承载 `IsChecked`、`IsLoading` 或内容实例状态。

当前图标内容绑定使用 C# relay binding，因为目标对象来自用户提供的 runtime content，不是稳定模板 part。模板内部固定关系应继续优先使用 AXAML binding 和 selector。

AOT 边界：

- Token 类型通过 generator 显式注册。
- API 与 Token 契约由控件文档、源码 public surface、Token 类型或生成数据维护。
- 文档中列出的 part 名称必须与 AXAML 和 C# 查找代码一致。

## 9. 维护不变量

内部重构必须保持以下不变量：

- `ToggleSwitch` public 类型保持轻量桌面入口，不把共享实现复制到 Desktop 包。
- `AbstractToggleSwitch` 继续作为 API 和状态核心。
- loading 不触发新切换，并释放 cursor local value 和 animation token。
- 内容图标 relay binding 在内容替换时释放。
- `MeasureOverride` 必须同时考虑 on/off content 的最大宽度。
- `SwitchKnob` loading animation detach 时必须取消。
- `SizeType=Custom` 默认与 Middle 视觉一致。
- `SwitchDisabledOpacity` 只表达 disabled/loading 的整体视觉透明度（根样式 `Opacity`），不改变 enabled 状态。
- WaveSpirit 只作为视觉反馈，不影响 `IsChecked`。

## 配色与对比度

开关轨道的底色与内容颜色由主题按状态发布在 `ThemeGrooveBackground`、`ThemeContentColor`，底色投射到 `GrooveBackground`。开/关内容的文字经 `ToggleSwitchThemeBindings.ContentForeground`（`OnInstanceFill`，`SolidLabel`）绑定：底色是主题画刷时原样使用主题颜色；应用设置 `GrooveBackground` 时求值，当前状态的内容 Token（选中为 `ColorTextLightSolid`，未选中为 `UncheckedContentColor`）显式设置时保留。各语言的取值规则以 `SolidLabelStates` 为选中轨道配对内容颜色；未选中的内容颜色有意保留语言的值（AntDesign 为白色，与 antd 一致），不配对，因此在浅灰轨道上对比度较低，只在应用设置 `GrooveBackground` 时求值。[实例配色与对比度](../../../../architecture/systems/theming/instance-surface-contrast.md)

## 10. 测试与验证

验证范围：

- checked、unchecked、null 绑定和 Form 读写清空。
- loading 状态下 pointer 和命中测试不触发切换。
- loading attach/detach 不泄漏动画 token。
- `OnContent` / `OffContent` 为文本和图标时的测量、偏移、前景色和尺寸同步。
- Large / Middle / Small / Custom 下的高度、最小宽度、内容边距和图标尺寸。
- disabled、pointerover、pressed、checked 和 unchecked 主题 selector。
- WaveSpirit 开关不改变值状态。
- Gallery ToggleSwitch 示例、源码片段。
- 文档改动运行 `git diff --check`，并检查相对链接存在。
