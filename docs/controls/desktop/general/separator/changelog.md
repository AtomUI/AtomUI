# Separator Changelog

本文档记录 Separator 控件级设计、API、主题契约、Token 和实现结构的变化。它不替代仓库根目录 `CHANGELOG.md`，也不作为正式版本发布说明。

## 2026-12-13

- **破坏性变更**。将 AXAML 中的 `OrientationMargin="50"` 改为 `TitleEdgeDistance="50"`。
  C# 属性和注册字段同步改为 `TitleEdgeDistance` 与 `TitleEdgeDistanceProperty`，不提供旧别名。
  保留 `NaN` 自动模式。显式值必须为有限非负数，主题比例 Token 仍为 `OrientationMarginPercent`。
- **破坏性变更**。`VerticalMarginBlock` 和对应注册字段的值类型从 `Thickness` 改为 `Thickness?`。
  自动模式使用 null 或清除属性。需要铺满时在 AXAML 写 `VerticalMarginBlock="0"`，
  C# 写 `new Thickness(0)`。原先在 C# 赋 `default` 来表示零的调用方需要改写。
- `LineWidth` 只接受有限非负值。零不绘线。线段使用 `AddOwner` 共享线色、线宽、线型和方向注册。
- 模板面板统一测量和排列，左右标题对称，长标题空间不足时省略。替换完整模板时需由自定义布局容器排列子元素。
- 标题和竖线的布局参数改由主题分支提供。空标题隐藏，实例字重和显式零内缩能及时生效。
  Gallery 展示居中标题，并用专用线段样式区分靠左示例。

## 2026-11-30

- `TitlePosition.Left` 和 `Right` 在两个布局方向都指物理边，分隔线按标题实际位置布置。

## 2026-11-18

- 桌面主题合并标题间距、边缘比例与竖向间距的 Own Token 读取。带标题横线和竖线按实际使用的度量刷新布局。

## 2026-11-08

- Changed
  - 主题改读 `SeparatorTokenResource`，`Controls[Separator]` 覆盖生效。
  - 新增 Own Token `TitleFontWeight`（默认 `Medium` 500，取代主题中的字面量 `500`）；接通 `HorizontalWithTextGutterMargin`（大号带标题分割线，对应 antd 未设尺寸带文字；antd `md` / `sm` 尺寸外边距优先）。
  - 可见变化：大号带标题的水平分割线上下外边距由 24px（`HorizontalMarginBlockLG`）变为 16px（`HorizontalWithTextGutterMargin`）。
  - `AbstractSeparator` 的 `TextPaddingInline`、`OrientationMarginPercent` 标记 `AffectsArrange`，`VerticalMarginInline` 标记 `AffectsMeasure`，
    Token 变化后立即重新排布（此前要等下一次布局）。

## 2026-08-16

- Semantic Parts
  - Add Ant Design-aligned Semantic Part descriptors for `Separator`：`root`（owner）、`rail`（`SeparatorRail`，`.semantic-rail`，`Multiple`）与 `content`（`TextBlock#PART_Title`，`.semantic-content`）。
  - Introduce `SeparatorRail` line-render control and move connection-line drawing from `AbstractSeparator.Render` into two template rail nodes (`PART_RailStart` / `PART_RailEnd`) so `rail` is a resolvable template target aligned with Ant Design's `rail` semantic.
  - Add static template markers and generated owner-scoped `SeparatorRailStyle` / `SeparatorContentStyle` without runtime discovery.
- Gallery
  - Add the Semantic Parts Preview reproducing Ant Design's `_semantic.tsx` demo (lorem ipsum, plain/`Solid`/`Dotted`/`Dashed`, vertical dividers) and the custom Semantic Part styling example.

## 2026-07-29

- Breaking
  - Change `SizeType` from `SizeType` to `CustomizableSizeType` and implement `ICustomizableSizeTypeAware`, adding `Custom` as the explicit caller-owned spacing mode.
- Fix
  - Restore horizontal `Small`、`Middle`、`Large` block margins from SharedToken values and apply them consistently to titled and untitled Separator layouts.
- Theme
  - Keep a horizontal Middle margin baseline, omit a `Custom` preset selector, and let instance values or owner-scoped styles override spacing.
  - Keep Drawer structural separators compact through `SizeType=Custom` and a Drawer-owned template selector.

## 2026-06-26

- Docs
  - Add LLMS metadata, semantic parts and export source mapping for `Separator`.
  - Align generated output paths with `controls/separator/index-cn.md` and `controls/separator/semantic-cn.md`.

## 2026-06-24

- Fix
  - Reduce untitled horizontal Separator block margin tokens to `1px` so plain divider lines do not create large vertical gaps in compact surfaces such as Drawer headers.

- Docs
  - Complete Separator desktop architecture and implementation docs with source-derived API groups, template parts, state flow and verification boundaries.
  - Establish Separator desktop architecture documentation under `docs/controls/desktop/general/separator/overview.md`.
  - Add Separator implementation documentation covering source ownership, state flow, lifecycle, resources, AOT boundaries and maintenance invariants.
  - Add Separator control-level changelog.
  - Add Separator Token documentation covering SeparatorToken.
