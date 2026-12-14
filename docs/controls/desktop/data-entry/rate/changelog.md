# Rate Changelog

本文档记录 Rate 控件级设计、API、主题契约、Token 和实现结构的变化。它不替代仓库根目录 `CHANGELOG.md`，也不作为正式版本发布说明。

## 2026-12-14

- API
  - `Value` 默认值改为零，限制在零至 `Count` 并按整星或半星就近取值，中点向上。负星数归零。
    需要初始评分时省略 `Value` 并设置 `DefaultValue`。显式 `NaN` 现在表示零分。
  - `HoverValueChanged` 只报告由预览引起的显示变化，参数由零基下标改为实际评分。
    需要监听提交请改用 `ValueChanged`。需要索引请取 `(int)Math.Ceiling(e.NewValue) - 1`。
    `NewValue` 改为只读，业务更正应写入评分源。表单写入空值会清零。
  - `Character` 保留调用方输入，空引用由主题显示为默认星形，字符串采用首个完整文本元素。
- 交互与资源
  - 使用路由输入与实际命中核对手势，焦点跟随当前评分。星数改变时复用已有星项，
    离树期间同步数量，模板清空时释放旧宿主。每行共享选中与未选中字形。
  - 修复提示列表缩短后残留的打开请求，切换界面语言时保留选中评分对应的说明。
- Gallery
  - 在同一个示例中分别展示只读与禁用状态，使用双向绑定维护已选评分说明。

## 2026-11-30

- RTL 的左右方向键沿屏幕中的星级顺序改变评分，半星和整星使用同一方向。

## 2026-11-14

- Performance
  - The star template paints and hit-tests its background on the existing Panel instead of an extra wrapping Border; one visual less per star, identical output.

## 2026-10-04

- Fixed
  - 指针在区域外释放、禁用、卸载及模板重建时清除按下状态，避免后续外部开始的手势误提交评分；输入同时遵循祖先禁用状态。

## 2026-10-03

- Fixed
  - Rate 输入按事件所属视觉根、最终 Bounds 和实际命中判断归属；修复 Margin、缩放、跨窗口与遮罩下的误判。RateCharacter 按实际排列盒绘制。

- Implementation
  - Scope rating pointer input to its live presentation source, convert positions before hit testing, and release temporary press/hover state on exit and detach; foreign-window clicks cannot write back Value.

## 2026-07-06

- Behavior
  - Make `Rate.Value` default to TwoWay binding and enable Avalonia data validation.
  - Keep user rating, Form value and ViewModel state on the same `Value` source of truth.
- Gallery
  - Add a `v6.0.8` Rate binding example showing user selection and ViewModel updates staying synchronized.

## 2026-06-26

- Docs
  - Add LLMS metadata, semantic parts and export source mapping for `Rate`.
  - Align generated output paths with `controls/rate/index-cn.md` and `controls/rate/semantic-cn.md`.

## 2026-06-24

- Docs
  - Complete Rate desktop architecture and implementation docs with source-derived API groups, template parts, state flow and verification boundaries.
  - Establish Rate desktop architecture documentation under `docs/controls/desktop/data-entry/rate/overview.md`.
  - Add Rate implementation documentation covering source ownership, state flow, lifecycle, resources, AOT boundaries and maintenance invariants.
  - Add Rate control-level changelog.
  - Add Rate Token documentation covering RateToken.
