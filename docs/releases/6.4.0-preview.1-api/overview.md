# AtomUI 6.4.0-preview.1 · API changes · API 变更明细

[Migration guide](../6.4.0-preview.1-api-changes.md) · [中文迁移指南](../6.4.0-preview.1-api-changes.zh-CN.md) · [Binary compatibility · 二进制兼容性](compatibility.md) · [133 commits · 破坏性提交](commits.md) · [Packages and resources · 包与资源](packages.md)

## Reading the diff · 如何查阅

Start with the migration guide for replacements, behavior changes and examples. Choose an assembly below and use the alphabetical ranges to find a type. Check the base class as well when a member moves. Rebuild compiled AXAML, controls and apps together. This preview breaks binary compatibility with 6.3.5.

请先读迁移指南，确认替代写法、行为变化与示例，再按程序集和类型名首字母查找完整声明。成员上移时请同时查看基类。本预览版与 6.3.5 存在二进制不兼容，请同步重编译 AXAML、派生控件和应用。

Each `-` line occurs only in 6.3.5 and each `+` line only in 6.4.0-preview.1 for the indicated targets. A changed declaration contributes one line to each side. Renames and moves appear under both names or assemblies. Identical declarations on .NET 8, 10 and 11 share one line. Brackets such as `[net10.0, net11.0]` narrow the target set.

`-` 为旧版独有的声明，`+` 为本版独有的声明。签名修改两边各计一行，改名和移动分列在两个名称或程序集下。三个框架共用的相同声明只列一次，只有部分框架适用时单独标注。行数不能直接换算为破坏性变更数。

| Compared entries · 对照项 | - 6.3.5 | + 6.4.0-preview.1 |
|---|---:|---:|
| Declarations and type forwards · 声明与类型转发 | 8858 | 2740 |
| AXAML namespaces · 命名空间映射 | 14 | 1 |
| Theme owners and token mappings · 主题所有者和资源键映射 | 2294 | 2248 |

## Coverage · 覆盖范围

We compared the 34 previous packages with the 33 release packages, including the old GalleryBase surface. Runtime assemblies were inspected for every target. Identical copies of a build tool were compared once. See [package details](packages.md) for dependencies, tooling, MSBuild imports and XLIFF keys.

逐包对照上版 34 个包与本版 33 个包，保留旧 GalleryBase 的记录。运行库按目标框架分别检查，构建工具的相同副本只比较一次。[包明细](packages.md) 列出依赖、工具、MSBuild 导入与 XLIFF 键。

The declaration diff covers public and protected members, including `protected internal`, `private protected`, explicit implementations of visible interfaces, constructors, generic constraints, nullability, parameters, constants, enum values, accessors and attributes. Type headings identify the declaring type. Generated symbols, including `AtomUI.Generated` and `CompiledAvaloniaXaml`, are recorded for completeness. Avoid binding to generated registration names.

按声明类型列出公开和受保护成员，含两种组合保护级别、可见接口的显式实现、构造函数、泛型约束、可空性、参数、常量、枚举数值、访问器和特性。明细保留生成的公开符号，业务代码应避免依赖自动生成的注册名称。

The diff shows metadata signatures, excluding implementation bodies, private and internal details, build identifiers and serialized registration payloads. Theme entries pair the value type with its resource key, stage and contract version. A control-to-token-class mapping identifies the owner.

声明来自程序集元数据，范围不含实现体、私有和内部细节、构建标识及序列化注册数据。主题条目列出值类型、资源键、阶段及契约版本。控件到令牌类的映射标明归属。

## Registrations and defaults · 注册与默认值

For 120 entries, the owner and member name still match but the source expression differs. Review binding modes, validation, coercion, default values, property ownership and event routing. An expression change can also reflect a refactor with the same behavior.

有 120 项保留了原声明类型和成员名，注册或初始化表达式发生了变化。请核对绑定方向、数据校验、值约束、默认值、属性所有权和事件路由。表达式变化也可能来自行为等价的重构。

This source comparison covers visible property and event fields, explicit property initializers and static constructor metadata overrides. It includes added and removed declarations. The values shown precede application styles and bindings. See the migration guide for runtime behavior.

对照源码中的可见属性及事件字段、属性初始化式和静态构造函数中的元数据重写，含新增和删除项。应用样式与绑定会影响最终取值，运行时行为请同时参照迁移指南。

- [AbstractArrowDecoratedBox – AbstractRate](registrations-abstract-arrow-decorated-box.md)
- [AbstractResult – Cascader](registrations-abstract-result.md)
- [CascaderView – GalleryReactiveUserControl](registrations-cascader-view.md)
- [GalleryShellOptions – Notification](registrations-gallery-shell-options.md)
- [NotificationCard – SliderThumb](registrations-notification-card.md)
- [SliderTrack – WindowNotificationManager](registrations-slider-track.md)

## Assemblies · 程序集

| Assembly · 程序集 | - | + | Details · 明细 |
|---|---:|---:|---|
| `AtomUI.Build.Tasks.dll` | 2 | 11 | [Details · 查看(#atom-ui-build-tasks-dll) |
| `AtomUI.Controls.Shared.dll` | 26 | 77 | [Details · 查看(#atom-ui-controls-shared-dll) |
| `AtomUI.Controls.Themes.AntDesign.dll` | 0 | 0 | Unchanged · 无声明变化 |
| `AtomUI.Controls.Themes.PrimeNG.dll` | 0 | 0 | Unchanged · 无声明变化 |
| `AtomUI.Controls.Themes.Shadcn.dll` | 0 | 0 | Unchanged · 无声明变化 |
| `AtomUI.Controls.dll` | 419 | 763 | [Details · 查看(#atom-ui-controls-dll) |
| `AtomUI.Core.dll` | 579 | 590 | [Details · 查看(#atom-ui-core-dll) |
| `AtomUI.DesignLanguages.AntDesign.dll` | 0 | 0 | Unchanged · 无声明变化 |
| `AtomUI.DesignLanguages.PrimeNG.dll` | 0 | 0 | Unchanged · 无声明变化 |
| `AtomUI.DesignLanguages.Shadcn.dll` | 0 | 0 | Unchanged · 无声明变化 |
| `AtomUI.Desktop.Controls.ColorPicker.Themes.AntDesign.dll` | 0 | 0 | Unchanged · 无声明变化 |
| `AtomUI.Desktop.Controls.ColorPicker.Themes.PrimeNG.dll` | 0 | 0 | Unchanged · 无声明变化 |
| `AtomUI.Desktop.Controls.ColorPicker.Themes.Shadcn.dll` | 0 | 0 | Unchanged · 无声明变化 |
| `AtomUI.Desktop.Controls.ColorPicker.dll` | 141 | 86 | [Details · 查看(#atom-ui-desktop-controls-color-picker-dll) |
| `AtomUI.Desktop.Controls.DataGrid.Themes.AntDesign.dll` | 0 | 0 | Unchanged · 无声明变化 |
| `AtomUI.Desktop.Controls.DataGrid.Themes.PrimeNG.dll` | 0 | 0 | Unchanged · 无声明变化 |
| `AtomUI.Desktop.Controls.DataGrid.Themes.Shadcn.dll` | 0 | 0 | Unchanged · 无声明变化 |
| `AtomUI.Desktop.Controls.DataGrid.dll` | 252 | 193 | [Details · 查看(#atom-ui-desktop-controls-data-grid-dll) |
| `AtomUI.Desktop.Controls.Extras.dll` | 0 | 0 | Unchanged · 无声明变化 |
| `AtomUI.Desktop.Controls.Themes.AntDesign.dll` | 0 | 0 | Unchanged · 无声明变化 |
| `AtomUI.Desktop.Controls.Themes.PrimeNG.dll` | 0 | 0 | Unchanged · 无声明变化 |
| `AtomUI.Desktop.Controls.Themes.Shadcn.dll` | 1 | 1 | [Details · 查看(#atom-ui-desktop-controls-themes-shadcn-dll) |
| `AtomUI.Desktop.Controls.dll` | 5130 | 3268 | [Details · 查看(#atom-ui-desktop-controls-dll) |
| `AtomUI.Generator.dll` | 0 | 0 | Unchanged · 无声明变化 |
| `AtomUI.Icons.AntDesign.dll` | 0 | 0 | Unchanged · 无声明变化 |
| `AtomUI.Icons.Shared.dll` | 0 | 0 | Unchanged · 无声明变化 |
| `AtomUI.Localization.dll` | 0 | 0 | Unchanged · 无声明变化 |
| `AtomUI.Native.dll` | 0 | 0 | Unchanged · 无声明变化 |
| `AtomUI.Registration.ILLink8.dll` | 0 | 0 | Unchanged · 无声明变化 |
| `AtomUI.Toolkits.GalleryBase.dll` | 4616 | 0 | [Details · 查看(#atom-ui-toolkits-gallery-base-dll) |
| `AtomUI.TypeMap.Linker.dll` | 0 | 0 | Unchanged · 无声明变化 |

Packages without a runtime assembly · 不含运行库 DLL 的包

`AtomUI.Generator`, `AtomUI.LanguagePack.Template`, `AtomUI.Controls.I18n.PtBR`, `AtomUI.Desktop.Controls.I18n.PtBR`, `AtomUI.Desktop.Controls.DataGrid.I18n.PtBR`, `AtomUI.Desktop.Controls.ColorPicker.I18n.PtBR`, `AtomUI.I18n.PtBR`

<a id="atom-ui-build-tasks-dll"></a>

### `AtomUI.Build.Tasks.dll`

- [API](build-tasks-api.md)

<a id="atom-ui-controls-shared-dll"></a>

### `AtomUI.Controls.Shared.dll`

- [API](controls-shared-api.md)

<a id="atom-ui-controls-dll"></a>

### `AtomUI.Controls.dll`

- [API · AbstractArrowDecoratedBox – AbstractIconButton](controls-api-abstract-arrow-decorated-box.md)
- [API · AbstractLineProgress – AbstractSpace](controls-api-abstract-line-progress.md)
- [API · AbstractSpin – FormUrlValidator](controls-api-abstract-spin.md)
- [API · FormValidateScope – ToggleSwitchContentPanel](controls-api-form-validate-scope.md)
- [Token types · 类型](controls-keys.md)
- [Theme keys · 映射](controls-themes.md)

<a id="atom-ui-core-dll"></a>

### `AtomUI.Core.dll`

- [API](core-api.md)
- [Token types · 类型 · SharedTokenKey](core-keys-shared-token-key.md)
- [Token types · 类型 · SharedTokenKind – SharedTokenResourceExtension](core-keys-shared-token-kind.md)
- [Theme keys · 映射 · Theme · Global · BorderRadius](core-themes-theme-global-border-radius.md)
- [Theme keys · 映射 · Theme · Global · FontSize](core-themes-theme-global-font-size.md)

<a id="atom-ui-desktop-controls-color-picker-dll"></a>

### `AtomUI.Desktop.Controls.ColorPicker.dll`

- [API](desktop-controls-color-picker-api.md)
- [Token types · 类型](desktop-controls-color-picker-keys.md)
- [Theme keys · 映射](desktop-controls-color-picker-themes.md)

<a id="atom-ui-desktop-controls-data-grid-dll"></a>

### `AtomUI.Desktop.Controls.DataGrid.dll`

- [API](desktop-controls-data-grid-api.md)
- [Token types · 类型](desktop-controls-data-grid-keys.md)
- [Theme keys · 映射](desktop-controls-data-grid-themes.md)

<a id="atom-ui-desktop-controls-themes-shadcn-dll"></a>

### `AtomUI.Desktop.Controls.Themes.Shadcn.dll`

- [API](desktop-controls-themes-shadcn-api.md)

<a id="atom-ui-desktop-controls-dll"></a>

### `AtomUI.Desktop.Controls.dll`

- [API · !AvaloniaResources – BindableCascaderOption](desktop-controls-api-avalonia-resources.md)
- [API · BindableTreeItemNode – CollapseItem](desktop-controls-api-bindable-tree-item-node.md)
- [API · CollapseItemData – DotBadge](desktop-controls-api-collapse-item-data.md)
- [API · DragValueUpdateMode – IListViewSelection](desktop-controls-api-drag-value-update-mode.md)
- [API · ImageGroupPreviewer – LunarCalendarHolidayDisplayMode](desktop-controls-api-image-group-previewer.md)
- [API · MarqueeLabel – Notification](desktop-controls-api-marquee-label.md)
- [API · NotificationCard – RangeInfoPickerInput](desktop-controls-api-notification-card.md)
- [API · RangeTimePicker – SkeletonToken](desktop-controls-api-range-time-picker.md)
- [API · Slider – TimelineItemLabelStyle](desktop-controls-api-slider.md)
- [API · TimelineItemTitleStyle – TreeViewItem](desktop-controls-api-timeline-item-title-style.md)
- [API · Upload – WindowNotificationManager](desktop-controls-api-upload.md)
- [Token types · 类型 · AdornerLayerTokenKind – CarouselTokenKind](desktop-controls-keys-adorner-layer-token-kind.md)
- [Token types · 类型 · CascaderTokenKey – DrawerTokenKey](desktop-controls-keys-cascader-token-key.md)
- [Token types · 类型 · DrawerTokenKind – LunarCalendarTokenKind](desktop-controls-keys-drawer-token-kind.md)
- [Token types · 类型 · MarqueeLabelTokenKey – PaginationTokenKind](desktop-controls-keys-marquee-label-token-key.md)
- [Token types · 类型 · PopupConfirmTokenKind – SegmentedTokenKind](desktop-controls-keys-popup-confirm-token-kind.md)
- [Token types · 类型 · SelectTokenKey – StepsProgressBarTokenKind](desktop-controls-keys-select-token-key.md)
- [Token types · 类型 · StepsTokenKind – ToggleSwitchTokenKind](desktop-controls-keys-steps-token-kind.md)
- [Token types · 类型 · ToolTipTokenKind – WindowTitleBarToggleButtonTokenKind](desktop-controls-keys-tool-tip-token-kind.md)
- [Token types · 类型 · WindowTitleBarTokenKind – WindowTokenKind](desktop-controls-keys-window-title-bar-token-kind.md)
- [Theme keys · 映射 · AdornerLayer – Calendar](desktop-controls-themes-adorner-layer.md)
- [Theme keys · 映射 · Card – ComboBox](desktop-controls-themes-card.md)
- [Theme keys · 映射 · CompactSpaceAddOn – Drawer](desktop-controls-themes-compact-space-add-on.md)
- [Theme keys · 映射 · DropdownButton – ImagePreviewer](desktop-controls-themes-dropdown-button.md)
- [Theme keys · 映射 · LineEdit – MessageBox](desktop-controls-themes-line-edit.md)
- [Theme keys · 映射 · MessageCard – OtpLineEdit](desktop-controls-themes-message-card.md)
- [Theme keys · 映射 · Pagination – Rate](desktop-controls-themes-pagination.md)
- [Theme keys · 映射 · ResetButton – Separator](desktop-controls-themes-reset-button.md)
- [Theme keys · 映射 · SideNav – StatisticCountUp](desktop-controls-themes-side-nav.md)
- [Theme keys · 映射 · Steps – TabControl](desktop-controls-themes-steps.md)
- [Theme keys · 映射 · TabStrip – Tour](desktop-controls-themes-tab-strip.md)
- [Theme keys · 映射 · TransferListView – WindowTitleBarToggleButton](desktop-controls-themes-transfer-list-view.md)

<a id="atom-ui-toolkits-gallery-base-dll"></a>

### `AtomUI.Toolkits.GalleryBase.dll`

- [API · !AvaloniaResources – GallerySelectableTextBlock](toolkits-gallery-base-api-avalonia-resources.md)
- [API · GalleryShellConfiguration – IconInfoItem](toolkits-gallery-base-api-gallery-shell-configuration.md)
- [API · IconInfoItemToken – ShowCaseSourceCodeRequestedEventArgs](toolkits-gallery-base-api-icon-info-item-token.md)
- [API · ShowCaseZoomContentLayout – ThemeManagerBuilderExtensions](toolkits-gallery-base-api-show-case-zoom-content-layout.md)
- [Token types · 类型 · ColorItemControlTokenKey – ColorItemControlTokens](toolkits-gallery-base-keys-color-item-control-token-key.md)
- [Token types · 类型 · ColorListControlTokenKey – ColorListControlTokens](toolkits-gallery-base-keys-color-list-control-token-key.md)
- [Token types · 类型 · GallerySelectableTextBlockTokenKey – GallerySelectableTextBlockTokens](toolkits-gallery-base-keys-gallery-selectable-text-block-token-key.md)
- [Token types · 类型 · GalleryShowCaseHeaderTokenKey – GalleryShowCaseHeaderTokens](toolkits-gallery-base-keys-gallery-show-case-header-token-key.md)
- [Token types · 类型 · GalleryShowCaseHostTokenKey – GalleryShowCaseHostTokens](toolkits-gallery-base-keys-gallery-show-case-host-token-key.md)
- [Token types · 类型 · GalleryStickyTabsHostTokenKey – GalleryStickyTabsHostTokens](toolkits-gallery-base-keys-gallery-sticky-tabs-host-token-key.md)
- [Token types · 类型 · GalleryWindowTitleBarTokenKey – GalleryWindowTitleBarTokens](toolkits-gallery-base-keys-gallery-window-title-bar-token-key.md)
- [Token types · 类型 · IconGalleryTokenKey – IconGalleryTokens](toolkits-gallery-base-keys-icon-gallery-token-key.md)
- [Token types · 类型 · IconInfoItemTokenKey – IconInfoItemTokens](toolkits-gallery-base-keys-icon-info-item-token-key.md)
- [Token types · 类型 · SemanticPartPreviewTokenKey – SemanticPartPreviewTokens](toolkits-gallery-base-keys-semantic-part-preview-token-key.md)
- [Token types · 类型 · ShowCaseItemTokenKey – ShowCaseItemTokens](toolkits-gallery-base-keys-show-case-item-token-key.md)
- [Token types · 类型 · ShowCasePanelTokenKey – ShowCasePanelTokens](toolkits-gallery-base-keys-show-case-panel-token-key.md)
- [Token types · 类型 · ShowCaseZoomOverlayTokenKey – ShowCaseZoomOverlayTokens](toolkits-gallery-base-keys-show-case-zoom-overlay-token-key.md)
- [Theme keys · 映射](toolkits-gallery-base-themes.md)
