# RadioButton Changelog

本文档记录 RadioButton 控件级设计、API、主题契约、Token 和实现结构的变化。它不替代仓库根目录 `CHANGELOG.md`，也不作为正式版本发布说明。

## 2026-12-22

- Fixed
  - 修复内容区域未使用控件有效内边距的问题。

## 2026-12-18

- 选项进入选中状态时，`OptionButtonGroup` 冒泡事件改名为 `OptionChecked`。处理器使用 `OptionCheckedEventArgs.Option` 和 `Index`，清空仍观察 `SelectionChanged`。
- `OptionButton.GroupPosition` 按集合位置提供只读枚举值。独立选项和组中唯一选项均为 `Single`。
- `RadioButtonGroup.EffectiveCheckedItem` 只读，返回选中位置的实际对象。`CheckedItem` 继续用于双向绑定和 Form，可保留待匹配请求。
- `CheckedChanged` 跟随实际对象，提供有序的前后引用。只修改待匹配请求时，请观察 `CheckedItem`。重入改选会在本轮所有处理器完成后通知。

## 2026-12-14

- `OptionButtonGroup` 初始选择按组值、预选按钮、首个可用项的顺序确定。显式空选和表单清空不再自动选回首项。监听清空请用 `SelectionChanged`。
- `AbstractOptionButton` 改为继承 `ToggleButton`。依赖 Avalonia `RadioButton` 的类型判断改用 `AbstractOptionButton`，以 `OptionButtonGroup` 划分互斥范围，移除 `GroupName` 设置。自动化仍提供单选语义。
- 移除 `OptionButtonPointerEventArgs`，指针交互使用标准路由事件。`OptionButtonPositionTrait` 改为内部枚举，外部定制可读取 `GroupOrientation` 和 `EffectiveCornerRadius`。
- 默认按钮模板支持数据标题、内容控件和 `ItemTemplate`。单项直接绘制底色与描边，依赖默认 `PART_Frame` 的选择器改为设置按钮本身。自定义模板仍可提供该部件接管绘制。
- 单项尺寸和样式允许局部覆盖。组按变化的容器更新位置，释放已替换模板的绘制部件。

- `OptionButtonGroup` 的 Solid 和 Outline 禁用项保留组外框和共享分隔线，背景不再覆盖描边。
- `RadioButtonGroup.CheckedChanged` 改为在已生成容器同步后触发。回调需要旧值时读取 `OldCheckedItem`。
- `CheckedItem` 采用实际数据项或直接声明的按钮。显式空值也会覆盖预选。删除当前项或换源后没有匹配项时清空选择。需要动态更改选择的应用应绑定 `CheckedItem`。
- 默认内容展示支持普通数据、选项内容和自定义模板。移除组对容器内容模板和动效开关的本地绑定，单项的本地动效设置优先。
- 单个按钮的选中值变化会通知表单。指示器使用有效禁用状态，移除空面板及多余绑定。

## 2026-11-29

- Token
  - 公开 `RadioCheckedColor`，各设计语言可独立设置已选中指示器的圆点色。

## 2026-11-21

- Token
  - `OptionButtonToken` 新增 `ButtonOutlineCheckedBackground`（默认透明）、`ButtonOutlineCheckedColor` / `HoverColor` /
    `ActiveColor`（默认 `ColorPrimary` / `ColorPrimaryHover` / `ColorPrimaryActive`）：描边样式选中项的填充与文字色。填充由
    OptionButtonGroup 与选中边框一起绘制在选中格内，不遮挡分隔线和边框。Ant Design、Shadcn 默认值等于原外观。
  - PrimeNG Nora：描边样式选中项按官方 `togglebutton` 用 `highlight.background` 填充、`highlight.color` 文字（noir 下黑底白字）；
    此前只有边框和文字变色，在 Nora 深色字段边框下几乎看不出选中。Aura、Lara 不变。

## 2026-11-20

- Token
  - `RadioButtonToken.IndicatorHoverBorderColor`（默认 `ColorPrimary`）：未选中指示器悬停边框；PrimeNG 采用 `form.field.hover.border.color`。

## 2026-11-11

- Theme
  - 键盘焦点改用共享的 `FocusOutlineAdorner`（Ant Design `genFocusOutline`）：3px `ColorPrimaryBorder` 描边，向外偏移 1px，跟随圆角，且不被宿主裁剪；原全局方角 `DefaultFocusAdorner` 已移除。
  - `RadioIndicator#Indicator` 标记 `TemplatedControl.IsTemplateFocusTarget`，并实现 `IFocusOutlineShapeProvider`（未显式设置 CornerRadius 时按自身尺寸给出正圆），描边为包围圆点的圆形。

## 2026-11-08

- Changed
  - `OptionButtonTheme`、`OptionButtonGroupTheme` 的全局 Token 改读 `OptionButtonTokenResource` / `OptionButtonGroupTokenResource`，
    控件级覆盖生效。
  - `ButtonPadding`（antd `buttonPaddingInline`）接入默认与大号 `ContentPadding*` 的左右分量；`ButtonBackground`、
    `ButtonCheckedBackground`（antd `buttonBg` / `buttonCheckedBg`）标为 Reserved，原因是分组在选项之下绘制分隔线与选中边框。
- Fixed
  - `OptionButtonToken` 的 `ContentPaddingLG` 改用大号高度、字号与行高计算，`ContentPaddingSM` 改用小号的同组值（此前分别借用
    小号值与无意义的运算）；字号、行高去掉无效的 `-1` 哨兵，基础字号变化后重新派生。

## 2026-10-20

- Fixed
  - 内部 `RadioIndicator` 构造时持有共享初始化会话，挂载后计算的圆点尺寸直接提交，加载后才恢复过渡。初始 checked 不创建波纹任务，待执行波纹在分离和模板变更时取消。

## 2026-08-16

- Semantic Part
  - Add Semantic Part descriptors for `RadioButton`：`root`（owner）、`icon`（`RadioIndicator`，`.semantic-icon`，`Single`，`ContractType` 为 `TemplatedControl`）与 `label`（`ContentPresenter`，`.semantic-label`，`Single`）。
  - Add static `Classes.semantic-icon="True"` / `Classes.semantic-label="True"` markers to the RadioButton template; checked/unchecked share one indicator node, so marker identity and count do not change with check state.
  - Keep `RadioButtonGroup`、`RadioIndicator`、`OptionButton` and `OptionButtonGroup` free of independent descriptors.
- Gallery
  - Migrate the RadioButton ShowCase to `GalleryShowCaseHost` with a lazy Semantic Parts Preview and add a custom Semantic Part styling example (fixed and checked-conditional icon/label styling).
- Docs
  - Add `semantic-part.md` and rewrite the stale `radio-root/radio-group/indicator/option-group/option-item` LLMS semantic table to `root/icon/label`.

## 2026-07-29

- Design
  - Define `OptionButtonGroup.Orientation` as the single source of truth for layout direction, connected corners, separators and directional navigation, with `Horizontal` as the default.
  - Define Avalonia-native vertical width semantics: Stretch fills available width, non-Stretch alignment uses natural width, and explicit Width remains authoritative.
  - Define OnlyOne/First/Middle/Last corner mapping and group-local rendering rules for Horizontal and Vertical.
- Theme
  - Define direction-scoped Group and Item sizing, vertical leading content alignment and `EffectiveCornerRadius` consumption without introducing orientation-specific Token.
  - Align `CustomizableSizeType.Custom` with the global customization contract by retaining base values without a Custom preset selector.
- Docs
  - Add the OptionButtonGroup orientation design and synchronize RadioButton family architecture, implementation and Token ownership.

## 2026-07-06

- Behavior
  - Make `RadioButtonGroup.CheckedItem` default to TwoWay binding and enable Avalonia data validation.
  - Keep user selection, Form value and ViewModel state on the same `CheckedItem` source of truth.
- Gallery
  - Add a `v6.0.8` RadioButtonGroup binding example showing user selection and ViewModel updates staying synchronized.

## 2026-06-26

- Docs
  - Add LLMS metadata, semantic parts and export source mapping for `RadioButton`.
  - Align generated output paths with `controls/radio-button/index-cn.md` and `controls/radio-button/semantic-cn.md`.

## 2026-06-24

- Docs
  - Complete RadioButton desktop architecture and implementation docs with source-derived API groups, template parts, state flow and verification boundaries.
  - Establish RadioButton desktop architecture documentation under `docs/controls/desktop/data-entry/radio-button/overview.md`.
  - Add RadioButton implementation documentation covering source ownership, state flow, lifecycle, resources, AOT boundaries and maintenance invariants.
  - Add RadioButton control-level changelog.
  - Add RadioButton Token documentation covering RadioButtonToken.
