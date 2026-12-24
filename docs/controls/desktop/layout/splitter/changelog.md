# Splitter Changelog

本文档记录 Splitter 控件级设计、API、主题契约、Token 和实现结构的变化。它不替代仓库根目录 `CHANGELOG.md`，也不作为正式版本发布说明。

## 2026-12-23

- 派生自 `ContentControl` 且使用 `PART_ContentPresenter` 的面板也支持折叠释放。
- 支持 ContentControl 面板按需释放折叠视图，并加入常驻生命周期用例。

## 2026-12-01

- RTL 下横向拖动分隔线时，实时与延迟模式均沿屏幕指针方向移动。折叠与尺寸事件继续以逻辑面板顺序表达。

## 2026-11-21

- PrimeNG：Aura、Nora 官方 `handle.background` 透明，1px 分隔线上看不到也找不到拖动手柄。AtomUI 在三个预设中都绘制 Lara 的
  24px 手柄（surface 400 / 暗色 600）；Nora 的分隔线本身是 surface 400，手柄再深两级（600 / 暗色 300）以区分。

## 2026-11-08

- Changed
  - 主题改读 `SplitterTokenResource`（无 identity 的 handle、drag bar 读取宿主），`Controls[Splitter]` 覆盖生效。
  - `SplitterPanel` 的面板间距改为挂载期绑定 `SplitBarSize` 到内部属性并 `AffectsMeasure`，主题或控件级覆盖变化后立即
    重新测量；此前每次测量以资源查找读取一次，变化后不重测。

## 2026-09-14

- API
  - Add `DraggerDoubleClicked` and `SplitterDraggerDoubleClickedEventArgs`, exposing the zero-based handle index without applying an automatic reset policy.
- Runtime
  - Detect platform double-clicks from pointer click count, suppress the second drag start, dispatch after the matching left-button release, and cancel pending notification on pointer capture loss.
  - Keep dragger double-click available when resizing is disabled and isolate nested Splitter notifications to their direct owner.
  - Pair double-click subscriptions with drag bar template replacement and generated handle rebuild cleanup.
- Gallery
  - Add the stable `splitter-double-click-reset` ShowCase item, restoring three panels to their 30% / 40% / 30% default sizes.
- Docs
  - Document double-click event timing, ownership, reset responsibility, lifecycle and validation boundaries.

## 2026-08-21

- Runtime
  - Publish `root` / `panel` / `dragger` Semantic Parts for `Splitter` (`Splitter.SemanticParts.cs`), generated Semantic Style types `SplitterPanelStyle` / `SplitterDraggerStyle`.
  - Add runtime `semantic-panel` markers on tracked user panels in `SplitterPanel`, with ownership tracking so user-declared classes survive panel removal.
  - Add runtime `semantic-scope-handle` markers on generated `SplitterHandle` instances.
  - Add `BorderDashArray` / `BorderDashOffset` public root frame dash APIs on `Splitter` for dashed root borders.
- Theme
  - Declare static `semantic-scope-panel` on `PART_SplitterPanel` (`SplitterTheme.axaml`) and `semantic-dragger` on `PART_DragBar` (`SplitterHandleTheme.axaml`).
  - Bind `StrokeDashArray` / `StrokeDaskOffset` on the root `Frame` to `BorderDashArray` / `BorderDashOffset` (`SplitterTheme.axaml`).
- Gallery
  - Switch Splitter ShowCase to `GalleryShowCaseHost` with a Semantic Parts tab previewing `root` / `panel` / `dragger`.
  - Add Splitter semantic part descriptions to all Gallery language catalogs.
  - Add a trailing Semantic Part styling ShowCase item (`splitter-semantic-part`) aligned with the Ant Design style-class demo: root background + dragger styling, then a dashed root border with secondary text.
- Tests
  - Add `SplitterSemanticPartTests` covering descriptor fields, static theme markers, runtime marker counts, children sync, user-owned class preservation and generated Semantic Style application.
  - Add `SplitterBorderDashTests` covering root frame dash propagation through the theme template.
  - Extend `SplitterShowCasePageTests` with Semantic Parts tab materialization, semantic demo declaration, official style value application and localization copy checks.
- Docs
  - Add [Splitter Semantic Part 契约](semantic-part.md).
  - Update `overview.md` and `implementation.md` with the Semantic Part model, marker ownership, root frame dash APIs and verification boundaries.

## 2026-07-02

- Runtime
  - Add `LineThickness` and `LineCornerRadius` public style APIs on `Splitter`, propagate them through `SplitterPanel`, `SplitterHandle` and `SplitterDragBar`, and bind them to `PART_HandleLine` / `PART_Grip`.
  - Bind Splitter root frame appearance to `Background`, `BorderBrush`, `BorderThickness` and `CornerRadius`.
- Gallery
  - Add Splitter API rows and a line style ShowCase item for root frame and visible divider customization.
- Docs
  - Clarify Splitter public contract, internal collaboration types and resize event model.
  - Document the style boundary for root frame appearance, visible split line thickness, split line corner radius and user-owned panel content.
  - Define the maintenance rule that line style APIs must be exposed from `Splitter` and propagated to internal handle parts instead of exposing `SplitterHandle` or `SplitterDragBar`.
  - Clarify the semantic difference between `HandleSize`, `SplitBarHandleSize`, `SplitBarSize` and `HandleLineThickness`.

## 2026-06-26

- Docs
  - Add LLMS metadata, semantic parts and export source mapping for `Splitter`.
  - Align generated output paths with `controls/splitter/index-cn.md` and `controls/splitter/semantic-cn.md`.

## 2026-06-24

- Docs
  - Complete Splitter desktop architecture and implementation docs with source-derived API groups, template parts, state flow and verification boundaries.
  - Establish Splitter desktop architecture documentation under `docs/controls/desktop/layout/splitter/overview.md`.
  - Add Splitter implementation documentation covering source ownership, state flow, lifecycle, resources, AOT boundaries and maintenance invariants.
  - Add Splitter control-level changelog.
  - Add Splitter Token documentation covering SplitterToken.
