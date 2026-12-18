# Breadcrumb Changelog

本文档记录 Breadcrumb 控件级设计、API、主题契约、Token 和实现结构的变化。它不替代仓库根目录 `CHANGELOG.md`，也不作为正式版本发布说明。

## 2026-12-18

- 直接声明的条目按当前 `ContentTemplate`、匹配内容的父级 `ItemTemplate`、原生内容呈现的顺序选取模板。显式空值与绑定返回空值都可恢复父级模板。直接传入的控件与空内容跳过父级模板。
- 图文条目和无图标条目共用相同规则。条目移动后保留自身的绑定和样式，父级模板不再写入条目的 `ContentTemplate`。

## 2026-12-15

- 修复直接移除末项后新末项未标记、旧项仍持有末项状态的问题。
- 条目离开时释放父级默认值。直接条目自己的内容模板优先，移到另一条路径时不再沿用旧父级的分隔符。
- 面板按实际相邻关系维护分隔符，取消延迟整表同步。无图标条目使用单个内容呈现器，保留图标模板和语义样式入口。
- 导航启动前核对条目归属和 URI。Gallery 为纯图标主页项提供本地化的可访问名称。
- 数据模板示例从所属页面的视图模型编译绑定四项路径，避免首次挂载时内容为空。
- Ant Design 按容器底色校正普通项与链接默认文字的对比度。图标和分隔符保留原色。

## 2026-11-08

- Changed
  - 主题改读控件有效 Token：Breadcrumb 以 `BreadcrumbTokenResource`、BreadcrumbItem 以 `BreadcrumbItemTokenResource` 读取全局 Token
    （图标尺寸、图标与文字间距、悬浮圆角随 `Controls[BreadcrumbItem]`）。

## 2026-10-20

- Fixed
  - `BreadcrumbItem` 使用构造阶段建立的共享初始化会话，完整初始外观及加载完成后恢复过渡；模板变更和分离时复位。

## 2026-09-18

- 修复 separator Margin 重复测量与偏移。
- 分隔符按差异更新，合并调度；视觉卸载时取消待更新操作并释放集合订阅、资源绑定及逻辑/视觉挂载。

## 2026-08-21

- Code
  - Add `Breadcrumb` semantic parts for `root` / `item` / `separator` and generate `BreadcrumbItemStyle` and `BreadcrumbSeparatorStyle` contract types through the semantic-part generator.
  - Apply the `item` runtime marker during container creation and the `separator` runtime marker in `BreadcrumbItem.OnApplyTemplate`, keeping built-in themes free of static `.semantic-*` markers.
  - Move the separator default foreground into a theme style (`^ /template/ ContentPresenter#Separator`) so Semantic Part styles can override it.
  - Move the link foreground onto the item content presenter (mirroring the Ant Design `.ant-breadcrumb-item a` rule) so item-level Semantic Part styles cannot recolor link items.
  - Stretch the Breadcrumb root by default so root frame styling fills the available width like the Ant Design block-level root.
  - Add root frame appearance properties (`Background`, `BorderBrush`, `BorderThickness`, `CornerRadius`, `Padding`) to `Breadcrumb`, rendered through `BorderRenderHelper`, so the Ant Design style-class root decoration (border, background and padding) can be expressed directly on the control.
  - Make `Padding + BorderThickness` participate in the measure/arrange frame inset so items stay inside the root border.
  - Restructure the separator out of the item: separators are now sibling `ContentPresenter` nodes interleaved between item containers by the internal `BreadcrumbItemsPanel` (N items produce N-1 separators, each trailing its preceding item), matching the Ant Design flat-list DOM where the separator is a sibling of the item.
  - Manage sibling separator lifecycle in `Breadcrumb` (logical children of the breadcrumb, visual children of the items panel), bind each separator to its preceding container's `Separator`/`SeparatorTemplate`, and move the default separator foreground/margin to `TokenResourceBinder` control-token bindings.
  - Extract the sibling separator lifecycle into the internal `BreadcrumbSeparatorManager` so `Breadcrumb` keeps only the item-state and template-apply entry points.
  - Inherit the root frame properties (`Background`, `BorderBrush`, `BorderThickness`, `CornerRadius`, `Padding`) from `TemplatedControl` instead of re-registering them on `Breadcrumb`, eliminating the CS0108 hide warnings.
- Gallery
  - Migrate `BreadcrumbShowCase` to `GalleryShowCaseHost` with a Semantic Parts preview for `root` / `item` / `separator` aligned with the Ant Design semantic demo.
  - Add a `Custom Semantic Part styling` example aligned with the Ant Design `style-class` demo: an object-style root border with blue item color and dimmed separator, plus a function-style root border with purple item color.
  - Add localization units for the semantic part descriptions, the style demo title/description and the demo item labels (en-US / zh-CN / zh-TW / pt-BR).
- Tests
  - Add `BreadcrumbRootFrameTests` covering layout inset, legacy default layout, the appearance API surface and the default stretch alignment.
  - Add `BreadcrumbSemanticPartTests` covering descriptors, runtime markers, generated style routing and link color isolation on the content presenter.
  - Update `BreadcrumbSemanticPartTests` for the sibling separator route and N-1 count semantics and add coverage for sibling interleaving and per-item separator overrides.
  - Extend `BreadcrumbShowCasePageTests` with document layout, semantic preview materialization, official style values and approved localization copy checks.
  - Update `BreadcrumbShowCasePageTests` separator count assertions for the sibling structure.
- Docs
  - Add the dedicated `Breadcrumb Semantic Part` contract document and update the Breadcrumb overview and implementation docs.

## 2026-06-26

- Docs
  - Add LLMS metadata, semantic parts and export source mapping for `Breadcrumb`.
  - Align generated output paths with `controls/breadcrumb/index-cn.md` and `controls/breadcrumb/semantic-cn.md`.

## 2026-06-24

- Docs
  - Complete Breadcrumb desktop architecture and implementation docs with source-derived API groups, template parts, state flow and verification boundaries.
  - Establish Breadcrumb desktop architecture documentation under `docs/controls/desktop/navigation/breadcrumb/overview.md`.
  - Add Breadcrumb implementation documentation covering source ownership, state flow, lifecycle, resources, AOT boundaries and maintenance invariants.
  - Add Breadcrumb control-level changelog.
  - Add Breadcrumb Token documentation covering BreadcrumbToken.
