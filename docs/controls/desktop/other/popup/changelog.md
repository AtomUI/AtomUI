# Popup Changelog

本文档记录 Popup 控件级 API、Theme、Token、实现结构和设计契约变化，不替代仓库根目录 `CHANGELOG.md`。

## 2026-12-20

- 修复自绘窗口顶部的弹层被标题栏遮挡，导致 `PopupConfirm` 标题、提示文字或下拉列表首项不完整的问题。上方空间足够时仍保留原方向。

## 2026-12-19

- 修复右键菜单退场时移除其锚点可能引发的索引越界，包括通过菜单关闭当前页签的场景。#569

## 2026-12-18

- ArrowDecoratedBox 提供只读 `ArrangedMaskBounds` 及跨坐标系的 `TryGetMaskBounds`。保留 `GetMaskBounds()` 实时查询，菜单及树形菜单支持带缩放和旋转的遮罩边界。
- 移除 `Popup.RequestedPlacement`。方向统一写入 `Placement`，默认使用增强定位。依赖原生定位的调用方需指定 `PlacementStrategy="Native"`。

- 弹层宿主选择统一为 `PopupHostMode`。默认 `Overlay`，请求 `Native` 且平台无法创建独立弹窗时使用覆盖层。

## 2026-12-15

- 将轻触关闭的底层层查询和注册租约解析收口，保持原宿主、穿透对象及关闭时序。

## 2026-12-14

- **定位行为变更**。需要 AtomUI 自动补偿阴影、处理箭头和通知翻转时，把 Popup 的 `Placement` 改为 `RequestedPlacement`。
  只设 `Placement` 走原生定位。清空 `RequestedPlacement` 会恢复调用方当前的原生定位与回调。
  Flyout 和 ContextMenu 的 `Placement` 保留调用方设置。检查有效模式时读取实际 Popup 的 `Placement`。
- 修复打开中替换或清空 `Child` 后旧内容仍然显示、命中和拦截滚轮的问题。空的 Overlay 也能在打开后接收内容。
- `AnchorAndGravity` 使用显式锚点和重力。打开期间修改箭头居中设置会重新定位。
- 钉住时普通关闭不再向绑定方发送短暂的关闭通知。锚点状态变化按布局周期合并，解除钉住或脱离时取消待执行操作。
- 定位与动效各自维护在独立的分部文件中。打开和关闭动效共用布局后的有效定义检查，外点关闭按需申请遮罩。

- 统一菜单、树形菜单、筛选弹层和颜色选择器的箭头几何来源。树形弹层阴影贴合内容框，模板重套时释放旧部件与样式订阅。
- `AbstractArrowDecoratedBox.GetMaskBounds()` 返回最近一次实际排版的内容矩形，首次布局前返回空矩形。读取顶点不再触发布局。

## 2026-12-03

- 指针定位弹层在一次打开期间使用首次定位时的指针坐标。窗口重新布局时，弹层保持原锚点。#556
- 按下绘制的窗口标题栏、标题栏按钮或缩放边时，所有启用轻量关闭的弹层随即关闭，不再只限于上下文菜单。按在 `OverlayInputPassThroughElement` 上的按下照常穿透。#556
- 原生窗口弹层按指针定位时，内容紧贴指针打开，不再偏出两倍阴影厚度。靠近屏幕或窗口边缘翻转时，内容与指针保持同样间距，不再覆盖指针。
- 修复 Windows 与 Linux 客户端绘制标题栏中的控件无法打开弹层：例如 `RightAddOn` 中的点击型 `FlyoutHost` 报告已打开，却不显示任何内容。标题栏锚点的宿主补偿从菜单项移入共享 Popup。标题栏中的 ToolTip 同样恢复显示。从右到左布局下，标题栏弹层与锚点水平对齐，不再偏出一个锚点宽度。

## 2026-11-30

- 已打开的弹层会随宿主方向变化原地重新定位。阴影补偿、翻转和可见框约束都使用最终物理坐标。

## 2026-11-15

- Rendering
  - `ShadowsAwareContainer` 跟踪箭头框体的 `BorderThickness`：框体自带边框时，frame 阴影中的描边环（无偏移、无模糊、正 spread 的外阴影，如 `0 0 0 1 <color>`）不再绘制，保证只有一条描边；阴影厚度与定位仍按完整 `BoxShadow` 计算，不改变 Child 位置。

## 2026-11-08

- Theme / Token
  - Popup motion (`MotionDurationMid`, `EnableMotion`) is read through `PopupTokenResource`; popup host text defaults (`OverlayPopupHost`, `PopupRoot`) use `OwnerTokenResource`, so they follow the control hosting the Popup.
- Fixed
  - Tooltip / popover zoom origins inset by the corner radius the frame actually draws (the ShadowsAwareContainer content shape) instead of the scope-root `BorderRadius` / `BorderRadiusLG`, so Control-level radius overrides move the origin; default radii keep the previous origin.

## 2026-11-05

- Fixed
  - native 与 overlay 宿主在动效表面父级启用整体透明度合成，修正菜单背景已淡出而项目背景仍显眼的问题，保留既有动效参数与阴影范围。

## 2026-11-04

- Changed
  - Flyout 配置 owner 退役时释放框架的上次定位目标及已脱离 presenter 的旧合成缓存，保留普通关闭/重开语义。
  - 主题静态默认值声明为真实 AbstractMotion 原型，由定义自身的 ITemplate 能力复制配置；修正 IDE 的静态成员类型错误，保留每实例隔离。
  - 移除 DefaultMotions、Motion 对容器和几何发布属性；主题独立创建默认定义，Popup 在请求准备边界消费实际几何。普通自定义 Motion 不进入默认准备路径。

## 2026-11-03

- Changed
  - Popup 提供 OpenMotionProperty/CloseMotionProperty 的共享注册；同包控件族基类通过 AddOwner 复用，保持已有属性身份。直接 Popup 的两项元数据默认均为 null。
  - 明确 Motion 纯定义、单向配置和旧宿主释放边界；实际 AXAML 与共享定义的可回收性作为交付门禁。实现与验证状态见共享 Motion 验证页。

## 2026-11-02

- Changed
  - 定义语义中立默认、唯一配置 owner、布局后取值、Surface 几何和完整阴影的共享动效契约。见[控件架构](overview.md)与共享动效契约；已完成对应默认规格接入。

## 2026-10-29

- Token
  - `PopupToken.PopupRootShadow` 与 `FlyoutHostToken.PopupRootShadow` 改为 `BoxShadowsSecondary`，窗口型与 Overlay Popup 阴影一致。
- Input（Windows）
  - 窗口型 Popup 阴影区域输入穿透：`WM_NCHITTEST` 在内容形状外返回 `HTTRANSPARENT`（同进程）；阴影超出主窗口时临时加
    `WS_EX_TRANSPARENT` 并按帧轮询光标恢复（跨进程）。打开/关闭动效期间整窗穿透。
- Input（Linux X11）
  - 窗口型 Popup 阴影区域输入穿透：SHAPE input region 收缩到内容形状（圆角矩形 + 箭头三角形，逐像素行光栅化为多矩形），
    同进程与跨进程一致生效；打开/关闭动效期间为空区域，且在窗口映射前即置空，避免映射瞬间下方控件丢失悬停。
- Input（Linux Wayland）
  - 窗口型 Popup 阴影区域输入穿透：`wl_surface.set_input_region` 收缩到同一内容形状（surface 逻辑坐标），经 Avalonia
    Wayland worker 的合成批次提交，跨客户端生效；打开/关闭动效期间为 surface 原点 1×1 占位区域（GNOME Mutter 上以空区域
    映射的 popup 不再接收后续输入区域）。首次提交先于首帧映射，Hover 浮层不再在映射瞬间反复开关。
- Input（macOS）
  - 窗口型 Popup 阴影区域输入穿透：原始指针移入阴影时整窗 `ignoresMouseEvents`，按帧读取
    `mouseLocationOutsideOfEventStream`，回到内容或离开窗口时恢复；同进程与跨进程一致生效。打开/关闭动效期间整窗穿透，
    且在窗口显示前即穿透。
- Fixed
  - `ShadowsAwareContainer.GetContentShape()` 的箭头位置把相对模板箭头定位面板的 `ArrowIndicatorLayoutBounds` 当作相对
    `ArrowDecoratedBox` 使用，底部/右侧箭头被算到主体内部，X11 输入形状缺失箭头；改为按箭头布局部件自身变换。
  - native 定位在 `MarginToAnchor` 非零时忽略朝向 anchor 一侧的残余阴影，阴影变大后内容离 anchor 过远；改为
    `MarginToAnchor - 残余阴影`，并移除箭头隐藏时的单独补偿（已被统一规则覆盖）。12 个方向 × 箭头显示/隐藏/居中与
    Overlay 路径逐像素对比一致。

## 2026-10-28

- Motion
  - Popup 及 Flyout/ContextMenu 接入的 `OpenMotion` / `CloseMotion` 值类型统一为 `AbstractMotion`；目标级操作继续使用 `Motion`，原有 AXAML 附加属性写法保持不变。

## 2026-10-27

- Motion
  - `OpenMotion` / `CloseMotion` 使用新的 `Motion` 定义，时长通过播放请求覆盖，不再修改定义对象。
  - 实际表面改为 `PopupSurface : Panel`，去除 Actor 包装；显示前准备使用可释放的属性覆盖。
  - 入场替代离场保持当前值，关闭 completion 与排队 Close 均核对请求版本和表面身份。
  - Direct Popup 同时支持 visual attach 就绪，不依赖 rooted logical owner。

## 2026-10-03

- Fixed
  - native Popup 使用统一阴影内槽测量/排列，尊重 Padding；上/左箭头 frame 保留 Child 原点偏移。

## 2026-09-28

- native/overlay 翻转预测和 CSD 可见区域约束统一使用扣除 Child Margin 后的有效定位尺寸。
- 补充非对称 Margin、零 Margin、水平/垂直边缘、CSD 和 native 屏幕坐标预测回归，保留原有 shadow/motion 宿主结构。
- 删除无调用的 open-state flag 和 closing 解绑反射封装，保留实际使用的生命周期桥接。

## 2026-09-18

- 将 pin 对 light-dismiss 的有效值计算收敛到共享 Popup，保留原始配置与绑定。
- 运行中同步当前 Popup 会话的遮罩 registration，不重建 host，不通过隐藏共享遮罩影响其他弹层。

## 2026-09-17

- Design
  - Document `IArrowAwareShadowMaskInfoProvider.GetArrowDecoratedBox()` as a nullable contract: providers may transiently or permanently lack the arrow part, and consumers must degrade to arrowless behavior instead of assuming a non-null result (issue #477).
- Implementation
  - `ShadowsAwareContainer` degrades to `IsArrowVisible=false` and default corner radius when the provider cannot supply the arrow part, subscribes the provider's `TemplateApplied` while degraded, and re-probes on the next template application so arrow relay bindings are established once the part becomes available.
  - `Popup.ApplyCustomPlacement` treats an unavailable arrow part like a hidden arrow, reusing the existing shadow-thickness compensation path instead of dereferencing the part.

## 2026-09-07

- Fix
  - `ShadowsAwareContainer` and `AbstractArrowDecoratedBox.GetMaskCornerRadius` now derive the shadow mask radius from the visible content decorator (`PART_ContentDecorator`) instead of the `ArrowDecoratedBox`'s own `CornerRadius`; a semantic-part style that only overrides the container `Border` radius (for example `ToolTipContainerStyle`) no longer leaves white corner gaps between the surface and the popup shadow.
- Tests
  - Add regressions for the mask-radius contract and for `ShadowsAwareContainer` corner-radius tracking of arrow-decorated children.
## 2026-09-04

- Motion
  - Reconcile both `Opened -> PopupMotionActor ready` and `actor ready -> Opened` orderings so a lazily materialized popup cannot remain physically open but transparent until its second open.
- Pinned open
  - Suppress light-dismiss before first pinned open in shared Flyout, ComboBox, Mentions and InfoPickerInput owners; Flyout restores its configured Click/Hover/Focus value through `configured && !pinned` rather than a fixed default.
- Tests
  - Add a late-actor visual-state regression and first-open light-dismiss regressions for each newly covered direct owner.
- Docs
  - Record the incident and repository-wide audit in the long-lived [Semantic Part Popup first-open lifecycle case study](../../../../engineering/case-studies/semantic-part-popup-first-open-lifecycle-case-study.md).

## 2026-08-25

- Design
  - Define the internal-only pinned-open contract across semantic owners, Flyout adapters, and the physical Popup.
- Implementation
  - Gate pinned opening on content, anchor, attachment, effective visibility/enabled state, TopLevel, and placement validity.
  - Reject ordinary close sources without starting close motion, while lifecycle teardown clears hosts, pending requests, bindings, subscriptions, trackers, and timers.
  - Keep an already open Popup open after unpinning, but cancel and clean a not-yet-open pending request without transient business-state close notifications.

## 2026-08-24

- Lifecycle
  - Separate ordinary animated close from placement-target and logical-owner teardown; invalid popup sessions now close synchronously instead of retaining an Avalonia host without a valid anchor.
  - Require an animated close to preserve every owner established for the current open session: an existing logical owner must remain attached, while the effective PlacementTarget must remain attached, transformable and owned by the captured TopLevel. Direct Popup sessions that started without a logical owner continue to animate against an explicit valid PlacementTarget.
- Motion
  - Replace independent close-motion flags with the shared internal `AtomUI.MotionScene.MotionExecutionState` flow (`Idle` / `Pending` / `Playing` / `Completing`), coalesce repeated close requests and clear motion/session state from the `Closed` boundary.
- Verification
  - Add lifecycle regressions for placement-target detach, Popup logical detach, cross-TopLevel target replacement and ordinary animated close behavior.

## 2026-08-21

- API
  - Add optional `Popup.SurfaceBackground` with a `null` default; a non-null brush explicitly selects a host-owned surface.
- Architecture
  - Extend the shared `ShadowsAwareContainer` frame renderer to draw an optional surface and the existing shadow for both native `PopupRoot` and `OverlayPopupHost`.
  - Keep `PopupRoot.Background=null` so native transparent window composition and shadow buffers remain unchanged.
- Compatibility
  - Keep Direct Popup, Flyout, ToolTip, ContextMenu, menu, selector, Picker, Tour and ColorPicker surfaces content-owned through the shared primitive default.
  - Remove redundant per-consumer `SurfaceBackground=null` declarations, keep the Direct Popup host transparent, and make its regression-demo Child own the visible surface.
- Verification
  - Add primitive, runtime-family and source-inventory contracts; record Windows/macOS as tested and Linux X11/Wayland as untested.
