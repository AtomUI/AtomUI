# DropdownButton Changelog

本文档记录 DropdownButton 控件级设计、API、主题契约、Token 和实现结构的变化。它不替代仓库根目录 `CHANGELOG.md`，也不作为正式版本发布说明。

## 2026-12-18

- 用 `PopupWidth` 和 `PopupWidthProperty` 替换 `IsPopupMatchButtonWidth` 及其注册字段。原 `true` 迁移到 `AtLeastButtonWidth`，原 `false` 迁移到 `Auto`。布尔绑定源改用 `DropdownButtonPopupWidth` 或转换器。
- 保留 `PART_LoadingIcon` 内容宿主，优先显示继承自 Button 的 `LoadingIcon`。

## 2026-12-15

- API
  - `IsShowOpenIndicator` 改为 `IsOpenIndicatorVisible`，`IsPopupMatchSelectWidth` 改为 `IsPopupMatchButtonWidth`。同步替换对应的 `Property` 注册字段、样式选择器与绑定，不保留旧名。
- Theme
  - 所有变体共用一个模板。虚线外观保留下拉指示器，主图标跟随按钮前景色，清除自定义指示器后恢复主题图标。
  - `PART_LoadingIcon` 改用 `ContentPresenter` 承载 `LoadingIndicatorTemplate`。Custom 由基础默认值和调用方覆盖决定尺寸。
- 行为
  - 绑定命令的菜单项在执行后仍向按钮报告一次 `MenuItemClicked`，包括子菜单项。
  - 菜单测量采用当前按钮宽度，支持打开期间调整与共享菜单换主，保留菜单自身的最小宽度。
  - Focus 跟踪按钮与菜单内的焦点。钉住的按钮可在首次挂载时接管共享菜单，并在祖先恢复可见时重新打开。
- Gallery 与文档
  - 增加虚线示例和分组标题专用样式，补充控件 Token 文档。

## 2026-12-14

- DropdownButton 的菜单弹层开关统一采用 `Is` 前缀。`ShouldUseOverlayPopup` → `IsOverlayPopupEnabled`。

## 2026-12-01

- 默认下拉沿阅读起始边对齐，显式左右位置继续表示物理边，打开后可实时换向。

## 2026-11-20

- Shadcn 暗色的 Link 触发按钮使用可读的普通、悬停和按下文字色。

## 2026-11-14

- Performance
  - Use the Button `EffectiveIconVisible` property and a `TemplateBinding` shadow setter instead of a MultiBinding and a reflection binding; same values and priorities.

## 2026-11-08

- Changed
  - `DropdownButtonBaseTheme`、`DropdownButtonTheme` 的全局 Token 改读 `DropdownButtonTokenResource`；`IsMotionEnabled` 读取
    DropdownButton 的有效 Global `EnableMotion`，`Controls[DropdownButton]` 的动效开关生效，`Controls[Button]` 不再影响它。
  - 变体颜色的 Global Token 读取 DropdownButton 自己的有效值（Own 颜色 Token 仍为 Button 的），控件级覆盖不再串到 Button。
  - FocusVisual 模板节点去掉遮蔽 `:focus-visible` 的 `IsVisible="False"` 属性。

## 2026-11-04

- Changed
  - 默认 OpenMotion/CloseMotion 改为按样式实例创建的直接主题值，移除默认值回传与几何绑定链；播放准备保留原方向、原点和覆盖优先级。定义不持有控件或运行资源。

## 2026-11-03

- Changed
  - DropdownButton 自身通过 AddOwner 提供 OpenMotion/CloseMotion，作用于关联 DropdownFlyout 根弹层，不放到普通 Button 基类。
  - 明确 Motion 纯定义、单向配置和旧宿主释放边界；实际 AXAML 与共享定义的可回收性作为交付门禁。实现与验证状态见共享 Motion 验证页。

## 2026-11-02

- Changed
  - 明确 Dropdown 根层 Slide、嵌套菜单 ZoomBig 与实际 Flyout 的配置/释放责任。见[控件架构](overview.md)与共享动效契约；已完成对应默认规格接入。

## 2026-09-10

- API
  - `MatchAnchorWidth` 重命名为 `IsPopupMatchSelectWidth`，与全局同语义属性命名对齐
    （`AbstractSelect` / `Select` / `TreeSelect` / `Cascader` / `AbstractAutoComplete`，对应 antd
    `popupMatchSelectWidth`）；语义不变——开启后弹层 presenter 最小宽度锚定到按钮自身宽度。
    同步 Gallery 示例、页面契约测试、Examples 快照与语义文档。
- Fix
  - Gallery Semantic Parts 预览两个缺陷修复：
    - 触发按钮去掉硬编码 `Width="160"` 并改为 `ButtonType="Link"` + `TriggerType="Hover"`（antd
      `_semantic.tsx` 的触发器是链接式锚点，只给弹层 `styles.root` 设 `width:200`，触发器保持内容宽度），
      消除 "Hover me" 左右大片留白。
    - 弹层根（`MenuFlyoutPresenter`）与嵌套子菜单弹层根经 `DropdownButtonShowCase.axaml.cs` 在
      `Loaded` / `Opened` 时递归注册进 `SemanticPartPreview.AdditionalRoots`（同 InfoFlyout 的
      跨视觉根弹层注册模式；`SemanticPartHighlightSession` 只自动发现 owner 模板内 Popup，Flyout
      代码创建的弹层与子菜单弹层均不可达），修复弹层侧 `popup.root` / `itemTitle` / `item` /
      `itemContent` / `itemIcon` 悬停高亮全部无目标的问题。页面测试按 InfoFlyout 先例收窄
      `Loaded=` 禁令为「仅允许 SemanticPartPreview 的语义根注册处理器」。
  - 新增 `DropdownButtonSemanticPartHighlightTests`：悬停各 Part 卡片断言 adorner 数量
    （root=1、popup.root=1、item=6、itemTitle=2、itemContent=6、itemIcon=3，覆盖子菜单内条目），
    并断言触发器 `Width` 为 NaN 且布局宽度等于测量期望（无固定宽、无拉伸留白）。

## 2026-09-09

- Design
  - 补齐上游 antd Dropdown 的 `itemTitle` Semantic Part：新增 `MenuItemGroup` 控件承载分组标题
    （标题渲染为 `GroupTitlePresenter`，对应 antd 的 `ant-menu-item-group-title`），`itemTitle` 声明为
    `Multiple` + `CrossVisualRoot` + `CrossNestedOwners` + `RuntimeCreated`，route 为
    `>> .semantic-item-title-group /template/ .semantic-item-title`。
  - 将 `MenuItemGroup` 接入 `Menu` / `MenuFlyoutPresenter` / `MenuItem` 的容器创建与准备路径，分组内的子菜单项
    与普通菜单项一致携带 `semantic-item` marker。
- Fix
  - 移除 `MenuItemTheme.axaml` / `TopLevelMenuItemTheme.axaml` 中 `PART_Popup.IsOpen` 对 `IsSubMenuOpen`
    的 TwoWay TemplateBinding，改为 `MenuItem` 代码同步弹层开关：模板应用后的属性变更同步开/关，
    声明式 `IsSubMenuOpen="True"`（对应 antd `defaultOpenKeys`）延迟到下一调度帧再打开，
    `Opened` / `Closed` 事件回写 `IsSubMenuOpen`。修复声明式打开子菜单在父弹层强制布局期间同步
    Open 导致的 `Collection was modified` 崩溃（`PopupOverlayLayer.MeasureOverride`）。
- Docs
  - `semantic-part.md` 由 4 个 Part 更新为 5 个 Part（`popup.root` / `itemTitle` / `item` / `itemContent` /
    `itemIcon`），移除「省略 `itemTitle`」说明并同步 overview / implementation 的语义区域表与 marker 注入说明。
  - Gallery Semantic Parts 预览对齐 antd `_semantic.tsx`：`Group title`（SaveOutlined / EditOutlined）、
    `SubMenu`（`Item 1` → `Option 1` / `Option 2`）、分隔符、`Delete`（DeleteOutlined + `ColorError`），
    PartDescriptions 顺序与 antd 语义部件顺序一致。

## 2026-09-08

- Docs
  - Add the DropdownButton Semantic Part contract (`semantic-part.md`): 4 parts — `popup.root`
    （`ArrowDecoratedBox` 弹层根视觉面，对应上游 antd 的弹层根 `root`）、`item`（`MenuItem` 容器，Multiple）、
    `itemIcon`
    （`ItemIconPresenter`）、`itemContent`（`ItemTextPresenter`）；`root` 为隐式 owner Part。全部弹层部件声明
    `CrossVisualRoot` + `RuntimeCreated`，`itemIcon` / `itemContent` 另声明 `CrossNestedOwners`，全部
    `Since = "6.2.0"`。对齐上游 antd Dropdown Semantic DOM：不发布触发侧部件，省略 `itemTitle`（AtomUI Menu
    无分组标题）。
  - Rewrite the overview LLMS semantic-region table to the 4-part popup contract and record the runtime marker
    injection (`MenuFlyoutPresenter.OnApplyTemplate` for `popup.root` on the `ArrowDecoratedBox` surface;
    `MenuFlyoutPresenter` / `MenuItem` container paths for `item`) in the implementation doc.
- API
  - Promote `IsPopupPinnedOpen` from internal to public so the Gallery semantic-part preview can pin the
    flyout open, consistent with `AbstractSelect` / `FlyoutHost`.

## 2026-08-25

- Docs
  - Add the shared Popup pinned-open design link and record DropdownButton as the semantic owner, with DropdownFlyout/MenuFlyout used only as relay adapters.
  - Preserve ordinary close behavior after unpinning and allow lifecycle teardown to release the Popup host.

## 2026-08-03

- Design
  - Inherit Button `IconWidth` / `IconHeight` semantics for the user and loading icons across desktop and Browser templates.
  - Keep `OpenIndicator` sizing independent from the inherited user/loading icon sizing contract.

## 2026-06-26

- Docs
  - Add LLMS metadata, semantic parts and export source mapping for `DropdownButton`.
  - Align generated output paths with `controls/dropdown-button/index-cn.md` and `controls/dropdown-button/semantic-cn.md`.

## 2026-06-24

- Docs
  - Complete DropdownButton desktop architecture and implementation docs with source-derived API groups, template parts, state flow and verification boundaries.
  - Establish DropdownButton desktop architecture documentation under `docs/controls/desktop/navigation/dropdown-button/overview.md`.
  - Add DropdownButton implementation documentation covering source ownership, state flow, lifecycle, resources, AOT boundaries and maintenance invariants.
  - Add DropdownButton control-level changelog.
  - Document that DropdownButton does not require a dedicated Token document and records its theme dependencies in the overview.
