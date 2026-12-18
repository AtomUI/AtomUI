# Slider Changelog

本文档记录 Slider 控件级设计、API、主题契约、Token 和实现结构的变化。它用于维护控件设计历史，不替代仓库根目录 `CHANGELOG.md`，也不作为正式版本发布说明。

记录原则：

- 只记录会影响 Slider 设计理解、兼容边界、实现架构或维护方式的变化。
- 不记录临时讨论、纯格式化或没有长期价值的实现细节。
- 架构文档始终描述最新设计状态；历史变化记录在本文档。

## 2026-12-18

- `Slider` 与独立 `SliderTrack` 共用三层画刷、`IsRangeDragEnabled`、三种写值时机和拖动事件。
- `DisabledHandleIndices` 按数值升序的零基索引禁用手柄。范围和禁用索引均按赋值快照更新。
- `IsVisualFeedbackEnabled` 控制额外反馈，`IsMotionEnabled` 控制全部动效。

## 2026-12-13

- `Slider` 直接继承 `AbstractSlider` 的七组属性和表单钩子。移除无视觉效果的 `IsInteractionEffectEnabled`，
  动效仍由 `IsMotionEnabled` 控制。需要重新编译现有消费者。
- `SliderTrack` 改为布局面板，移除 `IgnoreThumbDrag`、`DeferThumbDrag` 和独立的拖动写值路径。
  将整体拖动和底层画刷设置移到 `Slider.IsDraggableTrack` 与 `Slider.TracksBrush`。
  直接修改轨道 `TrackGrooveBrush` 的代码改用 `SliderRailStyle`。
- 内置模板在 `PART_Track` 下声明 `PART_Rail`、`PART_Tracks` 和内部绘制层 `PART_Marks`。语义部件
  `rail`、`tracks` 由模板提供。四个专用样式的名称和路由保持不变。
- `SliderThumb` 复用通用 Thumb 的拖动事件和根坐标位移语义。原先重写 Slider 的
  `OnThumbDragStarted`、`OnThumbDragCompleted` 的派生类应订阅冒泡拖动事件。
- 范围值和禁用索引取赋值时的快照。修正重挂、拖动中断、重叠滑块、整段吸附、边界收缩和键盘方向。
  表单只通知活动值，范围模式的自动化数值由每个把手分别提供。
- 刻度排版归轨道实例，支持共享标记。提示框跟随字体、格式和两端值更新。示例覆盖整段平移、仅标记吸附及四种专用样式。

## 2026-11-30

- 键盘方向以手柄的屏幕位移为准。横向支持 RTL 和反向数轴的组合，纵向上下键也遵循反向设置。

## 2026-11-21

- Fix：PrimeNG 下聚焦或拖动中的滑块手柄变成圆角方形。PrimeNG 阶段的 `ThumbSize` 只含圆和边框，没有给焦点环留位置；焦点环
  超出手柄边界，只重绘手柄矩形时被切平。`ThumbSize` 现在与 Ant 公式一致，包含两侧焦点环宽度。

## 2026-11-20

- Token
  - `SliderToken.ThumbHoverOutlineThickness`（默认等于 `ThumbOutlineThickness`）：悬停时滑块外环厚度，聚焦外环仍用 `ThumbOutlineThickness`。PrimeNG 悬停为 0，聚焦外环取主题焦点环（Aura 1px、Lara 3.2px 光晕、Nora 2px）。
- Token
  - `SliderToken.ThumbBg`（默认 `ColorBgContainer`）：滑块圆形填充色；PrimeNG Nora 采用主色。

## 2026-11-11

- Theme
  - `SliderThumbTheme` 设置空 `FocusAdorner`：手柄 `:focus` 已按 Ant Design 放大并绘制外圈，不再叠加共享焦点描边。

## 2026-10-03

- Implementation
  - Scope global focus handling to the track input root and compare rail/thumb bounds in track-local coordinates, removing duplicate layout offsets and foreign-window focus clearing.

## 2026-08-20

- Design
  - 公开 Semantic Part：`Slider` 单一 owner 发布 `root` / `rail` / `tracks` / `track` / `handle` 五个 Part，对齐上游
    6.6.0 `SliderSemanticType`（`classNames` / `styles` 均为 `{ root?, tracks?, track?, rail?, handle? }`）。
  - rail / tracks / track 由 `SliderTrack` 自绘几何改为代码创建的 `Border` 元素（Semantic Part `rail` / `tracks` /
    `track`），几何与画刷不变；mark 点 / 标签移入 internal `SliderMarksElement`，元素化前后默认视觉不变。
  - 元素化后 `SliderTrack` 实现 `ICustomHitTest` 保持自身为 pointer 输入命中目标，轨道点击与 thumb 拖动路由与
    自绘时期一致。
  - `tracks` 单值模式跨度对齐上游：`Minimum → Value`（此前 `TracksBrush` 单值模式不绘制，仅影响显式设置
    `TracksBrush` 的场景）。
  - 上游 `tracks` 是仅被定制时才渲染的条件节点，AtomUI 恒渲染（默认透明）；上游 mark 位于 handle 之上的 DOM
    顺序差异与 handle 圆点 `::after` box-shadow 差异已记录为可接受的结构差异。
- Docs
  - 新增 [Slider Semantic Part 契约](semantic-part.md)，定义五个 Part 的 Selector、类型、数量语义、尺寸基线与
    验证契约；同步 overview、implementation 的 LLMS 语义区域与组合结构模型。

## 2026-07-30

- Design
  - Define Slider Range mode around an ordered `RangeValues` collection that supports any number of handles.
  - Define indexed `DisabledHandles`, disabled-handle boundaries, and whole-range `IsDraggableTrack` behavior.
  - Define separate `TrackBarBrush` and `TracksBrush` semantics for segment and overall active-track rendering.
- API
  - Replace the two-value `SliderRangeValue` model with `IReadOnlyList<double> RangeValues` for Range mode.
  - Remove fixed start/end thumb template parts and use dynamically managed `SliderThumb` instances.
- Docs
  - Add the Slider multi-handle design document and synchronize overview, implementation, and Token ownership.

## 2026-07-06

- API
  - Made the former range value property a default `TwoWay` Form value and routed its binding validation errors through Avalonia `DataValidationErrors`.
- Gallery
  - Added a `v6.0.8` range binding example, now migrated to the `RangeValues` API.

## 2026-06-26

- Docs
  - Add LLMS metadata, semantic parts and export source mapping for `Slider`.
  - Align generated output paths with `controls/slider/index-cn.md` and `controls/slider/semantic-cn.md`.

## 2026-06-21

- Docs
  - Establish Slider desktop architecture documentation under `docs/controls/desktop/data-entry/slider/overview.md`.
  - Add Slider implementation documentation for track rendering, thumb layout, mark handling, tooltip synchronization, Form integration and maintenance invariants.
  - Add Slider Token documentation for track, rail, mark, thumb, outline, color and orientation padding tokens.
  - Add Slider documentation links to the Data Entry category entry.
- Implementation
  - Reorder `Slider`, `SliderTrack` and `SliderThumb` members to keep public/protected control API and explicit interface regions before private helpers.
  - Move `SliderThumb` routed event wrappers into a dedicated public event region.
  - Centralize `Slider` pointer handler cleanup in a paired helper without changing pointer behavior.
