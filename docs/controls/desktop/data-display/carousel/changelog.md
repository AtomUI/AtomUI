# Carousel Changelog

本文档记录 Carousel 控件级设计、API、主题契约、Token 和实现结构的变化。它不替代仓库根目录 `CHANGELOG.md`，也不作为正式版本发布说明。

## 2026-12-15

- 桌面选中项直接驱动页面呈现。移动当前项时跟随该项，空页和单页隐藏导航箭头。关闭循环时到达末页停止计时，
  返回前页或追加页面后可继续播放。指示点可通过键盘激活和导航。
- `Carousel` 直接继承 `AbstractCarousel` 的五个共享属性和 `Next()`、`Previous()`。
  原有 C# 和 AXAML 名称可继续使用。按声明类型查找成员时应改为从基类读取。
- `PageTransitionOverrideProperty` 公开。默认 `PageTransitionOverride` 为 null，内置动效按需创建。显式过渡优先，
  修改 `TransitionEffect` 不覆盖调用方实例。清除自定义过渡后按当前内置参数翻页。
- 默认模板移除用于同步索引的 `PART_ScrollViewer`，改用裁剪视口。外部模板用 `PART_ItemsPresenter`
  承载页面，勿再写入滚动偏移。默认生成的呈现容器负责过渡，获取业务页请使用 `SelectedItem`，
  不要将 `ContainerFromIndex` 返回值强转为 `CarouselPage`。
- 明暗主题下的指示点与箭头均使用浅色媒体前景。需要局部改色时请覆盖对应作用域的 ColorWhite。
- 定制视口、前后按钮和分页区请使用[专用语义样式](semantic-part.md)。分页改为按数量增减指示按钮，
  隐藏后释放按钮，再次显示时依照实际剩余周期显示进度。

## 2026-11-18

- 桌面轮播合并分页与导航箭头的偏移读取，分别更新模板使用的边距。

## 2026-11-14

- Carousel 采用共享的 `AbstractCarousel` 选择和自动播放模型。启用自动播放且有多页可用时才建立计时器。
- 窗口最小化、控件隐藏、应用失活和滑动交互期间暂停翻页及进度动画。恢复后从完整周期开始。
- 空 Carousel 的前进和后退操作保留空选中状态。

## 2026-11-11

- Theme
  - 指示点设置空 `FocusAdorner`（Ant Design 指示点 `outline: none`），键盘焦点改为复用悬停透明度：未选中的点在 `:focus-visible` 时与 `:pointerover` 一样显示 0.75 透明度。选中点保持不透明，与 Ant Design 选中点悬停时一致。

## 2026-11-08

- Token
  - `ArrowOffset` 接通切换箭头与边缘的距离（antd `arrowOffset`）；新增 `ArrowOpacity`（AtomUI 扩展，默认 0.2）取代箭头不透明度字面量。
  - 主题改读控件有效 Token；`CarouselPage` 标为 Token owner 透明页面容器。
- Fixed
  - `EffectivePreviousButtonMargin` / `EffectiveNextButtonMargin` 的 setter 误发 `EffectivePaginationMargin` 的变更通知，箭头边距变化不会
    刷新模板；现各自发出正确通知。
  - 可见变化：切换箭头与边缘的距离为 `ArrowOffset`（8px），此前为 `PaginationOffset`（12px）。

## 2026-10-20

- Fixed
  - `CarouselPageIndicator` 的选中宽度和透明度由共享初始化会话管理，首次选中页直接呈现。自动播放进度使用独立 Animation，其播放、可见性跟踪和取消流程保持独立。

## 2026-08-25

- Fixed
  - Pause Carousel autoplay and selected-page progress while effectively invisible, then restart both from a synchronized cycle.
- Docs
  - Document timer, progress animation and effective-visibility ownership.

## 2026-06-26

- Docs
  - Add LLMS metadata, semantic parts and export source mapping for `Carousel`.
  - Align generated output paths with `controls/carousel/index-cn.md` and `controls/carousel/semantic-cn.md`.

## 2026-06-24

- Docs
  - Complete Carousel desktop architecture and implementation docs with source-derived API groups, template parts, state flow and verification boundaries.
  - Establish Carousel desktop architecture documentation under `docs/controls/desktop/data-display/carousel/overview.md`.
  - Add Carousel implementation documentation covering source ownership, state flow, lifecycle, resources, AOT boundaries and maintenance invariants.
  - Add Carousel control-level changelog.
  - Add Carousel Token documentation covering CarouselToken.
