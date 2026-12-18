# Notification Changelog

本文档记录 Notification 控件级设计、API、主题契约、Token 和实现结构的变化。它不替代仓库根目录 `CHANGELOG.md`，也不作为正式版本发布说明。

## 2026-12-18

- `Notification(title, content = null, type = NotificationType.Default)` 支持继承，其他选项使用初始化器。
  自定义 `INotification` 只需实现标题与正文。
- `ShowProgress` 和 `IsShowProgress` 统一改为 `IsProgressBarEnabled`。自定义接口实现须同步更名，
  否则管理器会读取默认值 `false`。修改托管卡片的 `Expiration` 会同步自动关闭与进度。
- 新增 `INotificationManager.Close(INotification)`，按引用关闭最早的一张活动通知。
  卡片也支持绑定 `IsCloseRequested`。
- `IsPauseOnHover` 改为 `HoverPauseMode`。原来的真、假分别对应 `Auto`、`None`。
  可独立指定 `HoveredCard`、`AllCards`。超长时长分段唤醒，避免截止时间溢出。

## 2026-12-14

### 破坏性调整与迁移

- 使用 `new Notification(title, content) { Type = ..., Expiration = ..., IsShowProgress = ... }`。
  其余可选参数同样移到对象初始化器。`Notification` 为密封类型，移除 `INotifyPropertyChanged`。
  自定义描述实现 `INotification` 时需提供 `Actions` 和 `ActionsTemplate`，无操作区时返回空值。
- 独立卡片使用无参构造。窗口通知由管理器的 `Show` 创建。`NotificationCard` 保持 `IsShowProgress`。
  `INotification` 与 `Notification` 的 `ShowProgress` 改为 `IsShowProgress`，自定义实现与初始化器同步更新。
  `Expiration` 表示总时长。进度更新不再写入这个属性。非正时长关闭进度显示。
- 通过 `Close()` 请求关闭，`IsClosed` 改为只读。`Icon` 只返回用户输入，默认图标由模板呈现。
  `OnClick` 改在有效主指针点击完成时调用，右键、拖动和子按钮不会触发外层点击。
- 嵌套通知的关闭事件不再误关宿主。进度条在显隐和重挂后恢复剩余比例，主题接管画刷和高度。
- PrimeNG 状态背景与通知底色预先合成，防止叠卡透字。关闭堆叠时保留过渡中的背层裁剪，
  消除异高卡片先向上露出再向下移动的现象。

## 2026-12-01

- 通知在 RTL 下继续使用指定的物理角落。入场和退场与该角落使用同一方向。

## 2026-11-22

- Changed
  - Notification 所在的 `WindowFeedbackLayer` 仍是 T8（`int.MaxValue - 50`），位于全局层级阶梯最顶层，高于 TopLevel Drawer、Tour、Dialog 和全屏标题栏；相对顺序不变。
  - 每个 manager 的卡片宿主自带表面宿主：卡片内控件的键盘焦点描边与 Badge 画在卡片之上，不再落到共享 `AdornerLayer` 而被卡片盖住。
  - `WindowFeedbackLayer` 解析 `VisualLayerManager` 时跳过表面宿主，直达 TopLevel 宿主。
- API
  - Notification 的 public / protected API 不变。
- Docs
  - 层归属见 [视觉层规范](../../../../architecture/systems/rendering/visual-layers.md)。
- Known limits
  - Windows 未实测（本次 Windows 10 实机验证只覆盖全屏标题栏、Window Drawer 与 FloatButton）；macOS 与 Linux 未实测。当前 Notification 卡片表面宿主与层级证据为 Headless 测试。

## 2026-11-21

- Added
  - `NotificationCardToken` 新增卡片表面 Token：`NotificationBorderThickness`、`NotificationBorderColor`，以及每个类型（`Information` / `Success` / `Warning` / `Error`）的 `Bg`、`BorderColor`、`IconColor`、`TitleColor`、`DescriptionColor`、`CloseIconColor`、`CloseIconHoverColor`。`NotificationCardTheme` 按 `NotificationType` 改绑；类型图标改读 `*IconColor`。默认值等于原有外观（卡片背景、透明边框、`ColorTextHeading` / `ColorText` / `ColorIcon` / `ColorIconHover`、`ColorPrimary` 等状态色），Ant Design 与 Shadcn 渲染不变。
- PrimeNG（PrimeUIX 3.1.1 `toast`）
  - Aura / Lara：类型卡片浅色着底（`{color}.50` 95%，暗色 `{color}.500` 16%），标题、图标、关闭图标取 600（暗色 500），描述取 surface 700（暗色 surface 0）。
  - Lara / Nora：左侧 6px 色条（`border.width: 0 0 0 6px`），Lara 取 `{color}.500`（暗色 `{color}.700` 36%），无类型卡片取 `content.border.color`。色条以前沿 6px 的内阴影绘制（内容内边距相应加 6px），不用 `6,0,0,0` 的框体边框：Avalonia 的 Border 在边框粗细不一致时不绘制 BoxShadow，卡片会丢掉描边和阴影，与白色背景融为一体。
  - 无类型卡片在三个预设中都加 1px `content.border.color` 描边（Aura 官方即有；Lara、Nora 为 AtomUI 的辨识度补充），Message 的 Loading 卡片同样处理。
  - Nora：类型卡片实底（800，警告 600；暗色 200），文字、图标、关闭图标取 50（暗色 950）。
  - Aura：卡片 1px 边框（无类型取 `content.border.color`，各类型取 `{color}.200`，暗色 `{color}.700` 36%），以阴影前的描边环绘制。Lara / Nora 的类型卡片只保留 `overlay.popover.shadow`。

## 2026-11-17

- Changed
  - 卡片阴影按 severity 拆分为 `NotificationCardToken` 自有槽位（`RestingShadows` + `Information` / `Success` / `Warning` /
    `Error`Shadows），`NotificationCardTheme` 改绑；`NotificationType.Default` 用 `RestingShadows` 兜底。
  - `AtomUI.Themes.PrimeNG` 新增 `PrimeNGNotificationCardTokens`（六个算法）：`RestingShadows` 取官方 `overlay.popover.shadow`，
    severity 取 `0 4 8 0` 彩色 4%（官方 `secondary` / `contrast` 无对应 `NotificationType`，不映射）。
    Ant Design 基线下五个槽位同为全局 `BoxShadows`，渲染不变。

## 2026-11-08

- Theme / Token
  - NotificationCard reads its globals (including the close button colours, radius and icon size) through `NotificationCardTokenResource`; `WindowNotificationManager` reads its own `EnableMotion`; the safe-area margin is applied with `SetCurrentValue`.
  - The description now applies the `FontHeight` line height (the string-to-text converter no longer writes a local NaN `LineHeight`).
  - `NotificationCloseButtonPadding` is removed: the fixed-size close button with a fixed, centred icon cannot show it.

## 2026-10-27

- Motion
  - 阴影 Frame 直接作为动效目标，移除内部 Actor 与额外 ContentPresenter。
  - 进入/退出改用共享 Motion 轨迹和框架时钟，关闭从当前透明度与矩阵连续替代入场。
  - 协调层保留业务版本与单次关闭提交，移除旧过渡订阅、两套取消源、额外帧屏障与等待旧执行清理的路径。
  - 保持阴影、64 DIP 方向、堆叠与内容快照、进度条及 Semantic Part route。

## 2026-09-22

- Design / layering
  - Define and implement `WindowFeedbackLayer` as the single owner of cross-manager activation order: the manager that most recently
    commits a successful `Show` is the topmost atomic feedback group, while each manager retains its own card ordering,
    Stack, MaxItems, styling and DestroyAll boundaries.
  - Require direct child collection `Move` with an O(1) already-topmost fast path; prohibit remove/add reparenting,
    incrementing ZIndex counters, global registries, timers and Dispatcher-delayed ordering.
- Lifecycle / performance
  - Keep manager activation free of subscriptions, disposables, timers, caches and retained manager references,
    and to leave visual/logical attachment, scheduler pause state and card lifetime unchanged.
  - Add regression coverage for alternating Notification/Message manager activation, reentrant Show ordering,
    single Move publication, zero attach/detach and WeakReference collection after disposal.

## 2026-09-14

- Theme / Semantic Part
  - Preserve WindowNotificationManager `Padding` customization with the shared feedback stack while keeping the default placement and queue hover bounds.
  - Align `listContent` with the public `ItemsControl` contract and update examples to use supported size and alignment setters; item spacing remains owned by the internal feedback stack.
- Lifecycle
  - Close cards after a persistent host detach while preserving cards shown before the first attachment and queues moved back into the visual tree during the same dispatch cycle.
- Correctness
  - Initialize standalone notification motion state and align the card template, progress layout and render-only actor with feedback stack execution.
- Token
  - Retain `NotificationTopMargin` and `NotificationBottomMargin` as placement-dependent manager padding defaults.

## 2026-09-13

- Lifecycle / correctness
  - Serialize entry and exit actor writes through the completion of the previous motion's asynchronous cleanup, with cancellation-aware handoff and six-placement regression coverage.
  - Release expired and already-closing cards from scheduler scratch lists at the end of each wakeup, and reschedule from the time after synchronous close callbacks.
  - Select stable close batches for MaxItems and DestroyAll so immediate removal and reentrant callbacks preserve ordering, new messages and disposal boundaries.
- Cleanup
  - Remove redundant motion guards, unused motion configuration, duplicated projection checks and empty Gallery overrides while preserving animation and template contracts.
- Design / correctness
  - Define measured variable-height stack projection, `Min(3, StackThreshold)` visible layers, placement-aware back-layer clipping and immediate sibling reflow while a closing card retains its last projection.
  - Make list hover an independent state so count and threshold changes cannot desynchronize expansion or whole-stack lifetime pause.
  - Revalidate the last real pointer screen position after window resize or placement layout movement, so a moved stack cannot retain stale hover expansion or lifetime pause state.
- Motion / performance
  - Require Notification enter/exit to use a render-only actor so translate/fade does not invalidate layout on every animation frame.
  - Separate the transparent translated prepare state from the active transition with one real TopLevel animation frame, including the first card, and reuse immutable directional transforms.
  - Project threshold-hidden cards to the capped deepest scale and placement-aware half clip in the same collapse commit as opacity, preventing their full content and shadow from flashing during hover reset without adding timers or per-frame callbacks.
  - Freeze at most three visible card-content surfaces into one-shot `RenderTargetBitmap` snapshots during expanded-to-collapsed transitions; restore live content and deterministically dispose snapshots on completion, interruption, close, retemplate, detach, motion disable and manager disposal.
- API behavior
  - Disable Notification Stack by default; explicit `IsStackEnabled=true` retains threshold collapse and whole-stack hover behavior.
- Gallery
  - Add a dedicated `v6.1.9` Notification Stack showcase with isolated configuration, variable-height permanent notices and scoped destroy/dispose behavior.
- Internal architecture
  - Name the per-card motion execution owner `FeedbackCardMotionCoordinator` to reflect its coordination of actor state, cancellation and close completion.

## 2026-09-12

- Design
  - Adopt the shared Feedback stack infrastructure with the Notification stack enabled by default, threshold `3`, whole-stack hover expansion and three visible collapsed cards.
  - Define scale `1` / `0.94` / `0.88`, 8 DIP collapsed offsets, position-aware expansion and unlimited `MaxItems` as the Notification contract.
  - Add the shared `IsStackEnabled`, `StackThreshold` and `DestroyAll()` manager contract.
- Performance / lifecycle
  - Replace fixed expiration and cleanup polling with one lazy nearest-deadline scheduler that refreshes progress only for visible active cards.
  - Require stable ItemsSource-backed cards and deterministic cleanup for retemplate, detach, rehost, destroy, callback failure and dispose.
- Motion
  - Replace placement-specific oversized and scale-distorting entry motions with the shared Feedback 64 DIP translate/fade motion and full-duration Ant ease-in-out curve.
  - Animate existing cards to their new queue positions during add, remove, collapse and expand instead of jumping their layout bounds.

## 2026-09-11

- Semantic Part
  - Publish two owner descriptors aligned with the upstream Notification semantic keys: `NotificationCard` exposes
    `wrapper` / `icon` / `section` / `title` / `description` / `actions` / `close` / `progress` (plus implicit `root`),
    and `WindowNotificationManager` exposes `listContent` (plus implicit `root`, which maps the upstream list).
    `Since` is `6.2.0` for both.
  - Restructure `NotificationCardTheme.axaml` to the upstream notice DOM
    (`root > [wrapper > (icon, section > (title, description)), actions, close, progress]`): add a real `section`
    (`StackPanel`) that owns the title/description gap, add an `actions` region, and express `close` / `progress` as
    overlays on `Panel#PART_Layout` (`Panel` replaced `Grid#PART_Layout`) instead of in-flow children. This is an
    authorized rendered-result and theme-contract change; the structural diff is documented in `semantic-part.md` §7.1.
  - Add static `Classes.semantic-*` markers in `NotificationCardTheme.axaml` and `WindowNotificationManagerTheme.axaml`;
    `progress` is RuntimeCreated and gets its marker injected by `ConfigureProgressBar` /
    `NotificationCardSemanticParts.ProgressClass`. The built-in themes do not consume `.semantic-*` for default visuals.
  - Add generated semantic style types `NotificationCardWrapperStyle`, `NotificationCardIconStyle`,
    `NotificationCardSectionStyle`, `NotificationCardTitleStyle`, `NotificationCardDescriptionStyle`,
    `NotificationCardActionsStyle`, `NotificationCardCloseStyle`, `NotificationCardProgressStyle` and
    `WindowNotificationManagerListContentStyle`.
  - Add `docs/controls/desktop/feedback/notification/semantic-part.md` as the authoritative Part contract, and document
    the descriptor/marker mapping in `implementation.md` and `overview.md`.
  - Add `tests/AtomUI.Desktop.Controls.Tests/Notifications/NotificationSemanticPartTests.cs` covering descriptor fields,
    static markers, notice structure parenting, generated style hits, actions visibility, runtime progress marker
    lifecycle, queue/close removal and host detach cleanup.
- API
  - Add `NotificationCard.Actions` / `NotificationCard.ActionsTemplate` (upstream notice `actions`), plus the matching
    `INotification.Actions` / `INotification.ActionsTemplate` default interface members, `Notification.Actions` /
    `Notification.ActionsTemplate` and the manager's `Show` projection. `INotification` default members keep existing implementers source-compatible.
  - Add `NotificationCard.BoxShadowProperty` (`Border.BoxShadowProperty.AddOwner<NotificationCard>()`), so the `root`
    surface shadow can be customized from owner-scoped Semantic Styles.
  - Add a public parameterless `NotificationCard()` constructor alongside `NotificationCard(WindowNotificationManager)`,
    mirroring `MessageCard`; a standalone card has no host manager, so hover-pause feedback does not apply.
  - Add `WindowNotificationManager.OnDetachedFromVisualTree` to clear `PART_Items`, matching the `WindowMessageManager`
    memory-leak fix for the sibling host layer.
- Token
  - Remove the control-local `× 2/3` scaling that was applied to every notice spacing token
    (`NotificationPadding`, `NotificationSectionSpacing`, `NotificationActionsMargin`, `NotificationCloseButtonMargin`,
    `NotificationIconMargin`). Upstream derives these directly from the global tokens
    (`notificationPaddingVertical = paddingMD`, `notificationPaddingHorizontal = paddingLG`, `gap: marginSM` /
    `marginXS`, `margin-top: marginSM`), so the card rendered shorter than antd. Measured before/after against the
    antd reference: card height went from ~83 to ~90 logical units at width 384, matching antd's measured 89.
  - `NotificationPadding` is now symmetric (upstream `padding: paddingMD paddingLG`).
  - Add `NotificationSectionSpacing` (upstream `section` `gap: marginXS`), `NotificationTitlePadding` (upstream
    `.notice-closable` `padding-inline-end`), `NotificationActionsMargin` (upstream `margin-top: marginSM`),
    `NotificationCloseButtonMargin` and a `BorderRadiusLG`-inset `NotificationProgressMargin`.
  - Remove `NotificationContentMargin` / `HeaderMargin` (replaced by `NotificationSectionSpacing`) and the card edge
    margins `NotificationMarginBottom` / `NotificationTopMargin` / `NotificationBottomMargin`: list padding is now the
    manager's `Padding` (`MarginLG`) and item spacing is `listContent`'s `Spacing` (`UniformlyMargin`), so the `root`
    highlight box equals the visible card.
  - Render the progress track: upstream's notice progress paints the full-width track (`rgba(0, 0, 0, 0.04)`) and then
    the coloured value on top; `NotificationProgressBar.Render` drew only the coloured fill, so the remaining time was
    invisible against the card background. Added `NotificationProgressTrackBg` (`ColorFillQuaternary`) and
    `NotificationProgressBar.ProgressTrackBrush`, wired in `NotificationProgressBarTheme.axaml`.
  - Align the notice icon vertically: upstream's notice wrapper is `display: flex; align-items: flex-start`, so the icon
    top-aligns with the title line. Avalonia's `DockPanel` stretches children, and with an explicit `Height` the
    `IconPresenter` was vertically centred (measured icon centre 37.0 vs antd 34.8 logical), so the theme now sets
    `VerticalAlignment="Top"`. Covered by the icon/title top-offset assertion in `NotificationSemanticPartTests`.
- Gallery
  - Add the Semantic Parts tab (two-owner preview listing all 11 parts) via `GalleryShowCaseHost`, an `Actions` example
    mirroring `notification/demo/with-btn.tsx`, and a `Custom Semantic Part styling` example mirroring
    `notification/demo/style-class.tsx` (default green card and error-branch red card).
  - Add localization units for the new titles, descriptions and example content (en-US / zh-CN / zh-TW / pt-BR) and
    update the catalog member-order baseline and pt-BR unit total.
- Fix
  - `Custom Semantic Part styling` silently did nothing: `ApplySemanticStyleStyles` looked the `Styles` up through
    `Application.Current.TryGetResource`, but the resource is declared in the page's `UserControl.Resources`, so the
    lookup returned false, the attach was skipped, and the cards fell back to the default look. It now uses the page's
    own `Resources.TryGetResource`, matching the working Message page. Covered by
    `Notification_Semantic_Style_Buttons_Produce_Styled_Cards`, which clicks the real buttons and asserts the produced
    cards' frame background / border / radius / shadow and the icon / title / description brushes in both branches
    (it failed with `White` vs `#F6FFED` before the fix). The lookup-scope contract is documented in `semantic-part.md` §5.3.
  - Align the demo's `Default Notification` branch with upstream `notification/demo/style-class.tsx`, which opens
    `api.info`, so it now passes `NotificationType.Information` instead of `Success`.
  - Fix the card's right/bottom `box-shadow` band being clipped to a 1-logical-pixel sliver. The template previously
    nested `Panel#PART_Layout` between `LayoutAwareMotionActor` and `Border#Frame`, so the shadow — which `Frame`
    paints — was clipped by the intermediate panel's bounds (measured 2 device pixels on the right/bottom vs antd's 8).
    `Border#Frame` is now the motion actor's direct content (only `ContentControl`'s own `PART_ContentPresenter`
    remains between them), exactly like `Message`'s working `Border#PART_Frame`. `Frame` keeps `Padding=0` and a new
    inner `Border#ContentBox` consumes `NotificationPadding`, so `Panel#PART_Layout` stays identical to the CSS
    padding box and the absolutely-positioned `close`/`progress` overlays line up with upstream. Covered by
    `Frame_Sits_Directly_In_The_Motion_Actor_So_BoxShadow_Is_Not_Clipped`.

## 2026-08-24

- Motion
  - Reuse the shared internal `AtomUI.MotionScene.MotionExecutionState` for NotificationCard exit motion scheduling, playback and final `IsClosed` submission while preserving the public `IsClosing` / `IsClosed` contract.
  - Coalesce property-change and template-reapply close scheduling into one execution flow.

## 2026-07-20

- Fix
  - Add `NotificationType.Default` for plain notifications so the default notification path renders without a type icon.
  - Align the close button size, hover background and pressed background with shared text/icon state tokens.
  - Derive `NotificationProgressBg` from primary border hover color to primary color.
  - Align the default auto-close expiration with the documented 4.5 second duration.
  - Reduce the default internal card spacing tokens by one third while preserving the external stack spacing.

## 2026-06-26

- Docs
  - Add LLMS metadata, semantic parts and export source mapping for `Notification`.
  - Align generated output paths with `controls/notification/index-cn.md` and `controls/notification/semantic-cn.md`.

## 2026-06-24

- Docs
  - Complete Notification desktop architecture and implementation docs with source-derived API groups, template parts, state flow and verification boundaries.
  - Establish Notification desktop architecture documentation under `docs/controls/desktop/feedback/notification/overview.md`.
  - Add Notification implementation documentation covering source ownership, state flow, lifecycle, resources, AOT boundaries and maintenance invariants.
  - Add Notification control-level changelog.
  - Add Notification Token documentation covering NotificationToken.
