# ToggleSwitch Changelog

本文档记录 ToggleSwitch 控件级设计、API、主题契约、Token 和实现结构的变化。它不替代仓库根目录 `CHANGELOG.md`，也不作为正式版本发布说明。

## 2026-12-18

- `ToggleSwitch.StartLoading()` 和 `StopLoading()` 保留绑定。`SwitchKnob.IsLoading` 可在独立实例和外部模板使用。
- 宿主的 `OnContentOffset`、`OffContentOffset` 只读并跟随动画。默认主题自动连接 `ToggleSwitchContentPanel` 和它的派生面板。

## 2026-12-13

- API
  - `OnContentOffset` 和 `OffContentOffset` 改为只读 CLR 属性。模板读取控件计算的位移，应用通过尺寸、内容和主题边距控制布局。
  - 删除 `SwitchKnob.IsCheckedState`、`NotifyStartLoading()` 和 `NotifyStopLoading()`。使用开关的 `IsChecked`、`IsLoading` 和 `:checked`。
  - `ToggleSwitchContentPanel` 的基类由 `Canvas` 改为 `Panel`。旧模板需改用内容面板并声明绑定，控件不再为普通画布排列内容或自动补上把手绑定。
- Fixed
  - 表单空值保留 `null` 并显示关闭状态。加载期间阻止指针、键盘和辅助功能激活，取消已经开始的按压。
  - 图标保留本地尺寸与颜色。替换内容、阴影或模板时释放旧资源。
  - 短标签变宽时重新测量轨道，窄轨道完整裁剪非当前标签。把手按实际高度居中，允许大尺寸把手外露。
- Theme
  - 默认布局分开处理轨道、内容和把手。主题提供尺寸、加载描边与默认阴影，加载状态只降低一次整体透明度。
  - PrimeNG Lara 的小号把手垂直居中。Shadcn 的小号轨道高度上限为普通高度减 2 DIP。
- Gallery
  - 展示自定义宽度和 `ToggleSwitchContentStyle`、`ToggleSwitchIndicatorStyle`，同步更新四种语言的说明。

## 2026-11-29

- Token
  - 公开 `TrackCheckedBg`，各设计语言可独立设置开启状态的轨道底色。

## 2026-11-20

- Token
  - `ToggleSwitchToken.UncheckedContentColor`（默认 `ColorTextLightSolid`）：未选中轨道内文字与图标颜色；选中时仍为 `ColorTextLightSolid`。PrimeNG 设为 `ColorText`（未选中轨道为浅色 / 深色表面）。
- Fixed
  - Ant Design 按住时把手沿轨道内侧增宽，保持两端半圆与中间直边。松开后把手滑至另一侧并恢复常态宽度。
  - Shadcn 中性暗色主题降低开启轨道的亮度，并提高轨道与滑块的对比度。
  - Shadcn 关闭轨道提供独立的悬停颜色，并加强浅色下普通与禁用关闭态的滑块对比度。

## 2026-11-19

- Token 与主题
  - 新增 `EnableHandlePressStretch`，默认保留 Ant Design 的按下拉伸及内容位移。Shadcn 关闭该反馈，按住时把手保持原始尺寸，松开切换时仍会滑动。

## 2026-11-15

- Token
  - 新增 Own Token `HandleCheckedBg`：选中状态的把手背景，默认等于 `HandleBg`（Ant Design 渲染不变）。主色接近白色的
    主题据此让选中把手保持可见（PrimeUIX `toggleswitch.handle.checked.background`，shadcn/ui switch thumb）。

## 2026-11-11

- Theme
  - 键盘焦点改用共享的 `FocusOutlineAdorner`（Ant Design `genFocusOutline`）。`AbstractToggleSwitch` 实现 `IFocusOutlineShapeProvider`，按胶囊轨道给出半高圆角，描边是包围开关的胶囊形，不再是方角框。

## 2026-10-20

- Fixed
  - 根控件使用初始化会话，把手通过固定模板声明接入；完整基线及加载后恢复最新过渡集合，首次 checked、重挂载和重模板直接定位。
  - 初始状态不排队波纹，待执行反馈在 detach / 模板替换时取消。
  - 默认文本按实际字形轮廓垂直居中，处理字体回退和 shaping offset；保留显式及隐式自定义模板的布局。
- Docs
  - 更新 [共享状态动效初始化设计](../../../../architecture/systems/control-infrastructure/transition-initialization.md)
    与实际实现、原生验证和测试处置说明。

## 2026-10-03

- Fixed
  - ToggleSwitch 的轨道、命中和把手使用最终内容盒；内容画布拥有尺寸传播与偏移动画排列，各内容按自身高度居中。

## 2026-08-25

- Fixed
  - Pause SwitchKnob's loading animation when ToggleSwitch is effectively invisible.
- Docs
  - Document hidden-ancestor animation behavior and cancellation ownership.

## 2026-08-17

- Semantic Part
  - Add Semantic Part descriptors for `ToggleSwitch`：`root`（owner）、`content`（`ContentPresenter`，`.semantic-content`，`Multiple`，对应 on/off 两个内容节点）与 `indicator`（`.semantic-indicator`，`Single`，`ContractType` 为 `TemplatedControl`，映射到内部 `SwitchKnob` 手柄）。
  - Add static `Classes.semantic-content="True"` / `Classes.semantic-indicator="True"` markers to the ToggleSwitch template; the on/off content presenters are statically present in the template, so marker identity and count do not change with check or loading state.
  - Drive the `SwitchKnob` handle fill from the standard `Background` property (theme sets it from `HandleBg`), so `.semantic-indicator` can recolor the handle directly instead of only adjusting `Opacity`.
  - Expose owner-level geometry properties `TrackHeight` / `TrackMinWidth` / `TrackPadding` / `KnobSize` on `AbstractToggleSwitch` (mapping antd Switch `ComponentToken` `trackHeight` / `trackMinWidth` / `trackPadding` / `handleSize`); explicit `Width` now drives internal knob/content geometry, and empty-content switches collapse to `TrackMinWidth`.
  - Move `PART_SwitchKnob` out of the clipped content `Canvas` into the outer template `Panel` (antd-aligned structure), so custom geometry with negative `TrackPadding` or `KnobSize` larger than `TrackHeight` overhangs the track instead of being clipped.
  - Derive the handle shadow `Effect` from `KnobBoxShadow` at `BindingPriority.Style`, letting `.semantic-indicator` override the theme-derived shadow via an `Effect` setter.
  - Keep `AbstractToggleSwitch` and `SwitchKnob` free of independent descriptors.
- Gallery
  - Migrate the ToggleSwitch ShowCase to `GalleryShowCaseHost` with a lazy Semantic Parts Preview and add a custom Semantic Part styling example aligned with the antd Switch `style-class` demo (object/fixed root background, function/medium root background, and a MUI-style checked root + blue handle).

## 2026-06-26

- Docs
  - Add LLMS metadata, semantic parts and export source mapping for `ToggleSwitch`.
  - Align generated output paths with `controls/toggle-switch/index-cn.md` and `controls/toggle-switch/semantic-cn.md`.

## 2026-06-21

- Docs
  - Add ToggleSwitch control documentation set with architecture overview, implementation notes, Token design and changelog.
  - Document the split between desktop `ToggleSwitch` and shared `AbstractToggleSwitch` implementation.
  - Document checked, loading, content, SizeType, Form, WaveSpirit, SwitchKnob and Token compatibility boundaries.
  - Add ToggleSwitch to the Data Entry control documentation index.
