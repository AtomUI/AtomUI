# AtomUI OSS 控件资源生命周期逐项记录

2026-12-19，macOS arm64，Release。见[复测报告](2026-12-19-oss-resource-lifecycle-review.md)和[独立 Demo 的运行说明](../../../tests/AtomUI.ResourceLifecycle.Tests/README.md)。本表只统计同步前的主批次。`10a0771ae` 工作区的补充结果见[同步后专项复测](2026-12-19-oss-resource-lifecycle-followup.md)。早期失败、复现与补测另列在报告中。

## 计数方式

每个公开非图标类型在下表有一行。基础列的 192 代表两条基础路径、一次换实例关窗、一次同实例切换主题再恢复，各执行 48 个组合。标为 0 的类型通过实际宿主、原生窗口、泛型闭合或启动流程验证。专属列列出以该类型登记的路径和执行次数，不重复累计同一场景中的参与部件。专属列为主批通过数 / 实测数，存在行为失败的行保留差额。四轮回收后预期释放对象的存活数为 0。

基础路径为 `construct`、`mount-hide-remount-replace`、`replace-close-window` 和 `live-theme-roundtrip`。路径名相同且类型不同的项使用参数化代码。复现时用完整类型名选择，或运行 `python3 scripts/verification/lifecycle.py inventory` 查看类型、保活时实际检查的对象和参与类型。各组的退出操作和反向验证可从 [Demo 分组索引](../../../tests/AtomUI.ResourceLifecycle.Tests/README.md#新增独立路径) 进入。

## 最终主批未通过的产品行为断言

| 主题 | 类型 | 路径 | 现象 | 第四轮存活 |
| --- | --- | --- | --- | ---: |
| PrimeNG.Aura.Dark.Compact | `Carousel` | `autoplay-detach-restart` | 重挂后等待翻页超时 | 0 |
| PrimeNG.Lara.Light.Compact | `DataGrid` | `editable-cancel-commit` | 写回值与预期不符 | 0 |
| Shadcn.Sera.Light.Compact | `PopupConfirm` | `confirm-show-dismiss` | 窗口失活，确认框提前关闭 | 0 |

## 公开非图标控件（242）

### AtomUI.Controls（34）

| 类型 | 基础通过 | 专属或启动通过 | 路径 ID |
| --- | ---: | ---: | --- |
| `AdaptiveLayout` | 192 | 48 / 48 | `pane-collapse-restore` |
| `AdaptivePane` | 192 | 288 / 288 | `content-replace-reparent`、`keep-content-same-turn`、`keep-content-after-frame`、`remove-owner-clear-content`、`remount-content-replace`、`release-presented-content` |
| `ArrowIndicator` | 192 | 48 / 48 | `arrow-resize-reparent` |
| `AsyncImage` | 192 | 96 / 96 | `decode-reload-replace-fallback`、`replace-stream-while-opening` |
| `Avatar` | 192 | 48 / 48 | `initials-image-fallback` |
| `Col` | 192 | 96 / 96 | `content-replace-reparent`、`release-presented-content` |
| `SegmentedThumb` | 192 | 48 / 48 | `thumb-bounds-transfer` |
| `SeparatorRail` | 192 | 48 / 48 | `rail-orientation-transfer` |
| `SimpleButton` | 192 | 96 / 96 | `command-replace-detach-reuse`、`release-presented-content` |
| `FlexPanel` | 192 | 48 / 48 | `children-replace-reparent` |
| `FormValidateFeedback` | 192 | 48 / 48 | `feedback-revalidate` |
| `IconPresenter` | 192 | 48 / 48 | `icon-exchange-reparent` |
| `IconTemplatePresenter` | 192 | 48 / 48 | `template-exchange-reparent` |
| `MediaBreakPointIndicator` | 192 | 48 / 48 | `breakpoint-owner-resize-close` |
| `OptionButtonGroupChrome` | 192 | 48 / 48 | `option-chrome-rebuild` |
| `AdaptiveSpacingDockPanel` | 192 | 48 / 48 | `children-replace-reparent` |
| `ContentViewport` | 192 | 96 / 96 | `content-replace-reparent`、`release-presented-content` |
| `DashedBorder` | 192 | 48 / 48 | `decorated-child-transfer` |
| `PixelAlignedBorder` | 192 | 48 / 48 | `decorated-child-transfer` |
| `ScopeAwareAdornerLayer` | 192 | 48 / 48 | `adorner-host-retarget` |
| `ScopeAwareOverlayLayer` | 192 | 48 / 48 | `layer-host-release` |
| `ScopeAwareOverlayLayerPanel` | 192 | 48 / 48 | `children-replace-reparent` |
| `Thumb` | 192 | 48 / 48 | `capture-move-lose` |
| `Row` | 192 | 48 / 48 | `span-reorder-reparent` |
| `Splash` | 192 | 48 / 48 | `indeterminate-to-determinate` |
| `SplashProgressBar` | 192 | 48 / 48 | `progress-mode-transfer` |
| `SplashWindow` | 0 | 1 / 1 | `startup-close` |
| `SwitchKnob` | 192 | 48 / 48 | `loading-knob-transfer` |
| `SwitchTrack` | 192 | 48 / 48 | `switch-track-reparent` |
| `TextMorph` | 192 | 96 / 96 | `morph-interrupt-reparent`、`motion-source-swap-detach` |
| `TextReveal` | 192 | 96 / 96 | `animated-text-replay-interrupt`、`motion-source-swap-detach` |
| `TextShimmer` | 192 | 96 / 96 | `shimmer-active-reparent`、`motion-source-swap-detach` |
| `ToggleSwitchContentPanel` | 192 | 48 / 48 | `children-replace-reparent` |
| `Watermark` | 0 | 48 / 48 | `shared-glyph-replace-clear` |

### AtomUI.Core（1）

| 类型 | 基础通过 | 专属或启动通过 | 路径 ID |
| --- | ---: | ---: | --- |
| `ThemeConfigProvider` | 192 | 48 / 48 | `scoped-appearance-replace` |

### AtomUI.Desktop.Controls（192）

| 类型 | 基础通过 | 专属或启动通过 | 路径 ID |
| --- | ---: | ---: | --- |
| `Alert` | 192 | 48 / 48 | `close-icon-dispatch` |
| `ArrowDecoratedBox` | 192 | 96 / 96 | `content-replace-reparent`、`release-presented-content` |
| `AutoComplete` | 192 | 144 / 144 | `open-close-reopen-close`、`open-detach`、`late-query-after-detach` |
| `AutoCompleteSearchEdit` | 192 | 96 / 96 | `open-close-reopen-close`、`open-detach` |
| `AutoCompleteTextArea` | 192 | 96 / 96 | `open-close-reopen-close`、`open-detach` |
| `AvatarGroup` | 192 | 48 / 48 | `overflow-regroup` |
| `BackTopFloatButton` | 192 | 192 / 192 | `scroll-retarget`、`scroll-retarget-remove-together`、`scroll-reuse-same-viewer`、`scroll-button-reattach` |
| `BackTopFloatButtonHost` | 192 | 48 / 48 | `floating-retarget-scroll` |
| `BaseTabControl` | 192 | 48 / 48 | `tab-owner-selection-replace` |
| `BorderBeam` | 192 | 96 / 96 | `motion-stop-restart`、`release-presented-content` |
| `Breadcrumb` | 192 | 48 / 48 | `separator-replace-clear` |
| `BreadcrumbItem` | 192 | 96 / 96 | `command-replace-detach-reuse`、`release-presented-content` |
| `Button` | 192 | 384 / 384 | `loading-interrupt-detach`、`command-replace-detach-reuse`、`keep-content-same-turn`、`keep-content-after-frame`、`remove-owner-clear-content`、`remount-content-replace`、`activate-wave-reuse`、`release-presented-content` |
| `ButtonSpinner` | 192 | 96 / 96 | `addon-spin-toggle`、`release-presented-content` |
| `Calendar` | 192 | 48 / 48 | `month-year-switch` |
| `Card` | 192 | 96 / 96 | `actions-grid-loading`、`release-presented-content` |
| `CardActionButton` | 192 | 48 / 48 | `command-replace-detach-reuse` |
| `CardGridContent` | 192 | 48 / 48 | `card-tiles-replace` |
| `CardGridItem` | 192 | 288 / 288 | `content-replace-reparent`、`keep-content-same-turn`、`keep-content-after-frame`、`remove-owner-clear-content`、`remount-content-replace`、`release-presented-content` |
| `CardMetaContent` | 192 | 96 / 96 | `content-replace-reparent`、`release-presented-content` |
| `CardTabControl` | 192 | 48 / 48 | `source-mutate-reset-replace` |
| `CardTabStrip` | 192 | 48 / 48 | `card-strip-selection` |
| `CardTabsContent` | 192 | 48 / 48 | `tab-strip-reselect` |
| `Carousel` | 192 | 191 / 192 | `source-mutate-reset-replace`、`autoplay-detach-restart`、`autoplay-pause-source-restart`、`motion-source-swap-detach` |
| `CarouselNavButton` | 192 | 48 / 48 | `command-replace-detach-reuse` |
| `CarouselPage` | 192 | 288 / 288 | `content-replace-reparent`、`keep-content-same-turn`、`keep-content-after-frame`、`remove-owner-clear-content`、`remount-content-replace`、`release-presented-content` |
| `Cascader` | 192 | 144 / 144 | `open-close-reopen-close`、`open-detach`、`filter-multiple-clear` |
| `CascaderView` | 192 | 48 / 48 | `picker-part-open-retire` |
| `CascaderViewItem` | 192 | 48 / 48 | `cascade-toggle-reparent` |
| `CheckBox` | 192 | 96 / 96 | `command-replace-detach-reuse`、`release-presented-content` |
| `CheckBoxGroup` | 192 | 48 / 48 | `checked-collection-switch` |
| `CheckableTag` | 192 | 96 / 96 | `command-replace-detach-reuse`、`release-presented-content` |
| `CheckableTagGroup` | 192 | 48 / 48 | `multiple-to-single` |
| `CircleProgress` | 192 | 96 / 96 | `circle-pulse-stop`、`motion-source-swap-detach` |
| `Collapse` | 192 | 48 / 48 | `source-mutate-reset-replace` |
| `CollapseItem` | 192 | 96 / 96 | `item-toggle-remove`、`release-presented-content` |
| `ComboBox` | 192 | 144 / 144 | `open-close-reopen-close`、`open-detach`、`source-mutate-reset-replace` |
| `ComboBoxItem` | 192 | 96 / 96 | `content-replace-reparent`、`release-presented-content` |
| `CompactSpace` | 192 | 48 / 48 | `compact-axis-transfer` |
| `CompactSpaceAddOn` | 192 | 48 / 48 | `compact-addon-reparent` |
| `CompactSpaceAwareAutoComplete` | 192 | 48 / 48 | `compact-slot-swap` |
| `CompactSpaceFiller` | 192 | 48 / 48 | `compact-insert-remove` |
| `ContextMenu` | 192 | 48 / 48 | `context-menu-reopen-detach` |
| `CountBadge` | 192 | 240 / 240 | `count-overflow-retarget`、`keep-content-same-turn`、`keep-content-after-frame`、`remove-owner-clear-content`、`remount-content-replace` |
| `DashboardProgress` | 192 | 96 / 96 | `dashboard-pulse-stop`、`motion-source-swap-detach` |
| `DatePicker` | 192 | 96 / 96 | `open-close-reopen-close`、`open-detach` |
| `DateViewer` | 192 | 48 / 48 | `picker-part-open-retire` |
| `DefaultTourIndicator` | 192 | 48 / 48 | `tour-index-reparent` |
| `Descriptions` | 192 | 96 / 96 | `item-subscription-replace`、`bordered-replace` |
| `Dialog` | 192 | 240 / 240 | `open-close-reopen-close`、`open-detach`、`native-dialog-close`、`close-detach`、`placement-target-detach` |
| `DialogButton` | 192 | 96 / 96 | `command-replace-detach-reuse`、`release-presented-content` |
| `DialogButtonBox` | 192 | 48 / 48 | `standard-buttons-regenerate` |
| `DotBadge` | 192 | 240 / 240 | `badge-retarget`、`keep-content-same-turn`、`keep-content-after-frame`、`remove-owner-clear-content`、`remount-content-replace` |
| `Drawer` | 192 | 96 / 96 | `open-close-reopen-close`、`open-detach` |
| `DropdownButton` | 192 | 96 / 96 | `menu-flyout-reopen`、`release-presented-content` |
| `Empty` | 192 | 48 / 48 | `empty-footer-transfer` |
| `Expander` | 192 | 96 / 96 | `expand-reverse-remove`、`release-presented-content` |
| `FloatButton` | 192 | 48 / 48 | `command-replace-detach-reuse` |
| `FloatButtonGroup` | 192 | 48 / 48 | `floating-group-reopen` |
| `FloatButtonGroupHost` | 192 | 48 / 48 | `float-host-retarget` |
| `FloatButtonHost` | 192 | 48 / 48 | `floating-icon-replace` |
| `FloatableTreeView` | 192 | 48 / 48 | `float-tree-reset` |
| `FlyoutHost` | 192 | 96 / 96 | `content-replace-reparent`、`release-presented-content` |
| `FlyoutPresenter` | 192 | 96 / 96 | `content-replace-reparent`、`release-presented-content` |
| `Form` | 192 | 144 / 144 | `field-errors-submit-reset`、`cancel-validation`、`field-delete-button` |
| `FormActionsItem` | 192 | 48 / 48 | `move-actions-between-forms` |
| `FormItem` | 192 | 48 / 48 | `field-identity-reuse` |
| `FormItemDecorator` | 192 | 48 / 48 | `validation-feedback-replace` |
| `GroupBox` | 192 | 288 / 288 | `content-replace-reparent`、`keep-content-same-turn`、`keep-content-after-frame`、`remove-owner-clear-content`、`remount-content-replace`、`release-presented-content` |
| `HighlightableTextBlock` | 192 | 48 / 48 | `pattern-ranges-replace` |
| `HyperLinkButton` | 192 | 96 / 96 | `command-replace-detach-reuse`、`release-presented-content` |
| `HyperLinkTextBlock` | 192 | 96 / 96 | `text-action-remount`、`release-presented-content` |
| `IconButton` | 192 | 48 / 48 | `command-replace-detach-reuse` |
| `ImageGroupPreviewer` | 192 | 48 / 48 | `group-preview-reopen` |
| `ImagePreviewer` | 192 | 96 / 96 | `open-close-reopen-close`、`open-detach` |
| `LineEdit` | 192 | 48 / 48 | `password-reveal-detach` |
| `ListBox` | 192 | 96 / 96 | `source-mutate-reset-replace`、`recycle-scroll-reset` |
| `ListBoxItem` | 192 | 96 / 96 | `content-replace-reparent`、`release-presented-content` |
| `ListTransfer` | 192 | 48 / 48 | `transfer-keys-replace` |
| `ListView` | 192 | 96 / 96 | `source-mutate-reset-replace`、`group-reset` |
| `ListViewItem` | 192 | 96 / 96 | `content-replace-reparent`、`release-presented-content` |
| `LunarCalendar` | 192 | 48 / 48 | `lunar-year-switch` |
| `MarqueeLabel` | 192 | 96 / 96 | `overflow-stop-restart`、`motion-source-swap-detach` |
| `Masonry` | 192 | 48 / 48 | `column-reflow-remove` |
| `Mentions` | 192 | 48 / 48 | `options-switch-reopen` |
| `Menu` | 192 | 48 / 48 | `source-mutate-reset-replace` |
| `MenuFlyoutPresenter` | 192 | 48 / 48 | `menu-retarget-while-closed` |
| `MenuItem` | 192 | 48 / 48 | `menu-item-header-transfer` |
| `MenuItemGroup` | 192 | 48 / 48 | `menu-group-remove` |
| `MenuSeparator` | 192 | 48 / 48 | `divider-axis-transfer` |
| `MessageBox` | 192 | 48 / 48 | `confirm-dismiss` |
| `MessageCard` | 192 | 48 / 48 | `message-close-twice` |
| `NavFlyoutPresenter` | 0 | 96 / 96 | `topnav-keyboard-flyout`、`grouped-flyout-remove` |
| `NotificationCard` | 192 | 96 / 96 | `notification-close-twice`、`release-presented-content` |
| `NumericUpDown` | 192 | 48 / 48 | `number-range-precision` |
| `OptionButton` | 192 | 96 / 96 | `command-replace-detach-reuse`、`release-presented-content` |
| `OptionButtonGroup` | 192 | 48 / 48 | `selection-orientation-remove` |
| `OtpLineEdit` | 192 | 48 / 48 | `mask-shorten-clear` |
| `Pagination` | 192 | 48 / 48 | `resize-pages` |
| `Popup` | 0 | 96 / 96 | `open-close-reopen-close`、`open-detach` |
| `PopupConfirm` | 192 | 95 / 96 | `confirm-show-dismiss`、`release-presented-content` |
| `CandidateList` | 192 | 48 / 48 | `candidate-selection-reparent` |
| `CandidateListItem` | 192 | 96 / 96 | `content-replace-reparent`、`release-presented-content` |
| `ProgressBar` | 192 | 96 / 96 | `line-pulse-stop`、`motion-source-swap-detach` |
| `QRCode` | 192 | 48 / 48 | `expire-reload-scan` |
| `RadioButton` | 192 | 96 / 96 | `command-replace-detach-reuse`、`release-presented-content` |
| `RadioButtonGroup` | 192 | 48 / 48 | `exclusive-reselect` |
| `RangeDatePicker` | 192 | 96 / 96 | `open-close-reopen-close`、`open-detach` |
| `RangeDateViewer` | 192 | 48 / 48 | `picker-part-open-retire` |
| `RangeTimePicker` | 192 | 96 / 96 | `open-close-reopen-close`、`open-detach` |
| `Rate` | 192 | 96 / 96 | `half-star-count-reset`、`character-brush-replace` |
| `ReactiveWindow<TViewModel>` | 0 | 144 / 144 | `viewmodel-replace`、`context-clear`、`deactivate-reentrant` |
| `ResetButton` | 192 | 96 / 96 | `command-replace-detach-reuse`、`release-presented-content` |
| `Result` | 192 | 96 / 96 | `warning-success-extra-replace`、`release-presented-content` |
| `RibbonBadge` | 192 | 336 / 336 | `ribbon-swap-decorated-target`、`keep-content-same-turn`、`keep-content-after-frame`、`remove-owner-clear-content`、`remount-content-replace`、`keep-distinct-content`、`remount-distinct-content` |
| `ScrollBar` | 192 | 48 / 48 | `scroll-extent-transfer` |
| `ScrollBarThumb` | 192 | 48 / 48 | `scroll-thumb-mode-transfer` |
| `ScrollViewer` | 192 | 288 / 288 | `scroll-content-replace`、`keep-content-same-turn`、`keep-content-after-frame`、`remove-owner-clear-content`、`remount-content-replace`、`release-presented-content` |
| `SearchEdit` | 192 | 48 / 48 | `enter-submit-remount` |
| `Segmented` | 192 | 48 / 48 | `source-mutate-reset-replace` |
| `SegmentedItem` | 192 | 96 / 96 | `option-switch-reparent`、`release-presented-content` |
| `Select` | 192 | 144 / 144 | `open-close-reopen-close`、`open-detach`、`multiple-to-tags` |
| `SelectableTextBlock` | 192 | 48 / 48 | `selection-clear-remount` |
| `Separator` | 192 | 48 / 48 | `separator-retitle` |
| `SideNav` | 192 | 96 / 96 | `source-mutate-reset-replace`、`group-divider-switch` |
| `SimplePagination` | 192 | 48 / 48 | `resize-simple-pages` |
| `Skeleton` | 192 | 96 / 96 | `placeholder-replace`、`motion-source-swap-detach` |
| `SkeletonAvatar` | 192 | 48 / 48 | `shimmer-detach-restart` |
| `SkeletonButton` | 192 | 48 / 48 | `shimmer-detach-restart` |
| `SkeletonImage` | 192 | 48 / 48 | `shimmer-detach-restart` |
| `SkeletonInput` | 192 | 48 / 48 | `shimmer-detach-restart` |
| `SkeletonLine` | 192 | 48 / 48 | `shimmer-detach-restart` |
| `SkeletonNode` | 192 | 48 / 48 | `shimmer-detach-restart` |
| `SkeletonParagraph` | 192 | 48 / 48 | `shimmer-detach-restart` |
| `SkeletonTitle` | 192 | 48 / 48 | `shimmer-detach-restart` |
| `Slider` | 192 | 240 / 240 | `range-handles-marks-replace`、`range-drag-release`、`range-drag-disable`、`range-drag-detach`、`range-drag-capture-loss` |
| `SliderThumb` | 192 | 48 / 48 | `range-handles-retire` |
| `SliderTrack` | 192 | 48 / 48 | `track-range-reparent` |
| `Space` | 192 | 48 / 48 | `wrap-reparent-compact` |
| `Spin` | 192 | 96 / 96 | `start-stop-detach`、`release-presented-content` |
| `SpinIndicator` | 192 | 96 / 96 | `loading-indicator-transfer`、`motion-source-swap-detach` |
| `SplitButton` | 192 | 96 / 96 | `flyout-content-swap`、`release-presented-content` |
| `SplitView` | 192 | 96 / 96 | `reverse-pane-remove`、`release-presented-content` |
| `Splitter` | 192 | 48 / 48 | `collapse-reorient-replace` |
| `Statistic` | 192 | 96 / 96 | `precision-loading-restore`、`release-presented-content` |
| `StatisticCountUp` | 192 | 48 / 48 | `count-interrupt-restart` |
| `Steps` | 192 | 96 / 96 | `source-mutate-reset-replace`、`steps-reorder-current` |
| `StepsItem` | 192 | 96 / 96 | `content-replace-reparent`、`release-presented-content` |
| `StepsProgressBar` | 192 | 96 / 96 | `steps-pulse-stop`、`motion-source-swap-detach` |
| `SubmitButton` | 192 | 96 / 96 | `command-replace-detach-reuse`、`release-presented-content` |
| `TabControl` | 192 | 192 / 192 | `source-mutate-reset-replace`、`reject-then-close-active`、`overflow-mutate-reopen`、`motion-source-swap-detach` |
| `TabItem` | 192 | 96 / 96 | `tab-move-selection`、`release-presented-content` |
| `TabStrip` | 192 | 48 / 48 | `tab-strip-selection` |
| `TabStripItem` | 192 | 96 / 96 | `content-replace-reparent`、`release-presented-content` |
| `Tag` | 192 | 48 / 48 | `close-button-recreate` |
| `TextArea` | 192 | 48 / 48 | `replace-selection-multiline` |
| `TextBlock` | 192 | 48 / 48 | `text-trim-reparent` |
| `TextBox` | 192 | 48 / 48 | `replace-selection-single` |
| `TextTourIndicator` | 192 | 48 / 48 | `tour-step-text-reparent` |
| `TimePicker` | 192 | 96 / 96 | `open-close-reopen-close`、`open-detach` |
| `TimeViewCell` | 192 | 96 / 96 | `time-cell-selection-reparent`、`release-presented-content` |
| `Timeline` | 192 | 48 / 48 | `timeline-reverse-reset` |
| `TimelineItem` | 192 | 96 / 96 | `content-replace-reparent`、`release-presented-content` |
| `TimerStatistic` | 192 | 48 / 48 | `timer-detach-reattach` |
| `ToggleIconButton` | 192 | 48 / 48 | `toggle-content-remove` |
| `ToggleSwitch` | 192 | 96 / 96 | `toggle-loading-detach`、`motion-source-swap-detach` |
| `ToolTip` | 192 | 96 / 96 | `tip-replace-dismiss`、`release-presented-content` |
| `TopNav` | 192 | 144 / 144 | `source-mutate-reset-replace`、`markup-navnode-switch-owner`、`group-divider-switch` |
| `Tour` | 192 | 144 / 144 | `open-close-reopen-close`、`open-detach`、`indicator-target-switch` |
| `TourStep` | 192 | 48 / 48 | `tour-retarget-step` |
| `TransferListItem` | 192 | 96 / 96 | `content-replace-reparent`、`release-presented-content` |
| `TransferListView` | 192 | 48 / 48 | `transfer-items-reset` |
| `TransferRemoveItemButton` | 192 | 48 / 48 | `command-replace-detach-reuse` |
| `TransferTreeView` | 192 | 48 / 48 | `transfer-items-reset` |
| `TransferTreeViewItem` | 192 | 48 / 48 | `transfer-target-keys-replace` |
| `TreeSelect` | 192 | 96 / 96 | `open-close-reopen-close`、`open-detach` |
| `TreeTransfer` | 192 | 48 / 48 | `tree-transfer-keys-replace` |
| `TreeView` | 192 | 192 / 192 | `source-mutate-reset-replace`、`tree-drag-release`、`tree-drag-window-close`、`drag-retire-twenty` |
| `TreeViewFlyoutPresenter` | 192 | 48 / 48 | `tree-flyout-close` |
| `TreeViewItem` | 192 | 48 / 48 | `tree-collapse-clear` |
| `TreeViewItemDecoration` | 192 | 48 / 48 | `change-lines-collapse-remove` |
| `Upload` | 192 | 336 / 336 | `complete`、`fail-retry`、`cancel`、`remove`、`detach`、`pending-input-detach`、`picture-list-retire` |
| `UploadDefaultDropArea` | 192 | 48 / 48 | `upload-icon-replace` |
| `UploadDropZone` | 192 | 96 / 96 | `drop-trigger-replace`、`release-presented-content` |
| `UploadTrigger` | 192 | 96 / 96 | `content-replace-reparent`、`release-presented-content` |
| `VerticalSeparator` | 192 | 48 / 48 | `vertical-separator-resize` |
| `Window` | 0 | 96 / 96 | `show-hide-reopen-close`、`cancel-close-reenter` |
| `WindowMessageManager` | 192 | 48 / 48 | `message-close-dispose` |
| `WindowNotificationManager` | 192 | 48 / 48 | `notification-expire-dispose` |
| `WindowTitleBar` | 192 | 48 / 48 | `chrome-resize-reopen` |
| `WindowTitleBarButton` | 192 | 48 / 48 | `title-action-remove-close` |
| `WindowTitleBarToggleButton` | 192 | 48 / 48 | `title-toggle-remove` |

### AtomUI.Desktop.Controls.ColorPicker（4）

| 类型 | 基础通过 | 专属或启动通过 | 路径 ID |
| --- | ---: | ---: | --- |
| `ColorPicker` | 192 | 96 / 96 | `open-close-reopen-close`、`open-detach` |
| `ColorPickerView` | 192 | 48 / 48 | `color-value-transfer` |
| `GradientColorPicker` | 192 | 96 / 96 | `open-close-reopen-close`、`open-detach` |
| `GradientColorPickerView` | 192 | 48 / 48 | `gradient-stops-transfer` |

### AtomUI.Desktop.Controls.DataGrid（11）

| 类型 | 基础通过 | 专属或启动通过 | 路径 ID |
| --- | ---: | ---: | --- |
| `DataGrid` | 192 | 623 / 624 | `data-source-sort-scroll-column-clear`、`selection-change-mode`、`column-group-teardown`、`row-details-reorder-columns`、`reject-readonly-edit`、`editable-cancel-commit`、`menu-filter-remove-column`、`tree-filter-remove-column`、`operation-column-remove`、`retire-text-columns`、`retire-operation-columns`、`retire-detail-columns`、`retire-reorder-columns` |
| `DataGridCell` | 192 | 96 / 96 | `cell-remove`、`release-presented-content` |
| `DataGridCellsPresenter` | 192 | 48 / 48 | `reorder-cells` |
| `DataGridColumnHeadersPresenter` | 192 | 48 / 48 | `resize-column-headers` |
| `DataGridDetailsPresenter` | 192 | 48 / 48 | `details-collapse` |
| `DataGridGroupColumnHeadersPresenter` | 192 | 48 / 48 | `group-rebuild` |
| `DataGridRow` | 192 | 48 / 48 | `row-height-change` |
| `DataGridRowGroupHeader` | 192 | 48 / 48 | `group-ungroup` |
| `DataGridRowHeader` | 192 | 96 / 96 | `resize-row-headers`、`release-presented-content` |
| `DataGridRowsPresenter` | 192 | 48 / 48 | `grid-viewport-replace` |
| `DataGridFrozenGrid` | 192 | 48 / 48 | `children-replace-reparent` |

## 有独立入口的内部类型（20）

### AtomUI.Controls（6）

| 类型 | 基础通过 | 专属或启动通过 | 路径 ID |
| --- | ---: | ---: | --- |
| `AbstractForm+DefaultFormItem` | 0 | 48 / 48 | `default-container-factory` |
| `AbstractSteps+DefaultStepsItem` | 0 | 48 / 48 | `default-container-factory` |
| `AbstractTabControl+DefaultTabItem` | 0 | 48 / 48 | `default-container-factory` |
| `ContentPresentationLayer` | 0 | 48 / 48 | `drawer-content-layer` |
| `MotionBitmapGhostControl` | 0 | 48 / 48 | `borrowed-bitmap-remount` |
| `TopLevelPresentationLayer` | 0 | 48 / 48 | `drawer-window-layer` |

### AtomUI.Core（1）

| 类型 | 基础通过 | 专属或启动通过 | 路径 ID |
| --- | ---: | ---: | --- |
| `InkRippleInteractionEffect+RippleVisual` | 0 | 48 / 48 | `ripple-clear-mid-flight` |

### AtomUI.Desktop.Controls（13）

| 类型 | 基础通过 | 专属或启动通过 | 路径 ID |
| --- | ---: | ---: | --- |
| `CascaderViewFilterListItem` | 0 | 48 / 48 | `filter-edit-clear` |
| `DialogOverlayLayer` | 0 | 48 / 48 | `overlay-layer-owner-close` |
| `DragPreview` | 0 | 48 / 48 | `tree-drag-capture-loss` |
| `DragPreviewAdorner` | 0 | 48 / 48 | `tree-drag-detach` |
| `FloatButtonMenuPanel` | 0 | 48 / 48 | `floating-menu-click-reopen` |
| `FocusOutlineAdorner` | 0 | 48 / 48 | `focus-transfer-detach` |
| `Masonry+LeaveHost` | 0 | 48 / 48 | `masonry-retire-interrupt` |
| `PageSizeComboBoxItem` | 0 | 48 / 48 | `page-size-dropdown` |
| `PopupConfirmContainer` | 0 | 48 / 48 | `confirm-popup-content` |
| `PopupSurface` | 0 | 48 / 48 | `confirm-popup-surface` |
| `IndicatorScrollViewer` | 0 | 48 / 48 | `indicator-scroll-replace` |
| `TourLayer` | 0 | 48 / 48 | `tour-shared-layer-close` |
| `WindowFeedbackLayer` | 0 | 48 / 48 | `feedback-owner-close` |

## 生成图标（844）

全部来自 `AtomUI.Icons.AntDesign`，逐类型核对四个基础场景。图标共用驱动，测试 Spin、Pulse、重挂、换实例关窗与切换主题。下表按类名首字符归组。每类 192 项，总计 162,048 项。

| 首字符 | 实测类型 | 通过项 |
| --- | ---: | ---: |
| A | 47 | 9,024 |
| B | 47 | 9,024 |
| C | 102 | 19,584 |
| D | 54 | 10,368 |
| E | 30 | 5,760 |
| F | 96 | 18,432 |
| G | 23 | 4,416 |
| H | 22 | 4,224 |
| I | 27 | 5,184 |
| J | 2 | 384 |
| K | 2 | 384 |
| L | 28 | 5,376 |
| M | 44 | 8,448 |
| N | 7 | 1,344 |
| O | 4 | 768 |
| P | 60 | 11,520 |
| Q | 8 | 1,536 |
| R | 40 | 7,680 |
| S | 88 | 16,896 |
| T | 40 | 7,680 |
| U | 24 | 4,608 |
| V | 10 | 1,920 |
| W | 26 | 4,992 |
| X | 2 | 384 |
| Y | 6 | 1,152 |
| Z | 5 | 960 |

## 其他内部对象

以下类型通过真实宿主及树检查点观察，未给每个内部类型单独建立公开操作。出现过的部件不等于独立验证过该类型的全部使用路径。

- **AtomUI.Controls**（25）　`CheckBoxIndicator`、`BackTopProgressRing`、`CircleProgressPanel`、`DotBadgeIndicator`、`FloatButtonSeparatorLayer`、`LineProgressPanel`、`ProgressInfoPresenter`、`ProgressStepRectangle`、`RadioIndicator`、`RateCharacter`、`RateItem`、`RateItemsControl`、`ScrollBarRepeatButton`、`SegmentedStackPanel`、`SeparatorPanel`、`SpinIndicatorDotPanel`、`SpinIndicatorPresenter`、`StepsProgressPanel`、`TimelineIndicator`、`TimelineIndicatorPanel`、`TimelineSectionPanel`、`TimelineStackPanel`、`InputAccessoryDockPanel`、`InputAccessoryPanel`、`VirtualizingStackPanel`
- **AtomUI.Core**（1）　`InteractionEffectAdorner`
- **AtomUI.Desktop.Controls**（163）　`AddOnContentPresenter`、`AddOnDecoratedBox`、`AddOnDecoratedBoxContentFrame`、`ArrowPositionDecorator`、`AutoCompleteLineEditBox`、`AutoCompleteSearchEditBox`、`AutoCompleteTextAreaBox`、`BorderBeamPresenter`、`BreadcrumbItemsPanel`、`ButtonSpinnerContentViewport`、`ButtonSpinnerDecoratedBox`、`ButtonSpinnerHandle`、`CaptionButton`、`CaptionButtonFrame`、`CaptionButtonGroup`、`CardActionPanel`、`CardGridPanel`、`CarouselPageIndicator`、`CarouselPagination`、`CascaderViewFilterList`、`CascaderViewFrame`、`CascaderViewLevelList`、`CheckableTagItemsControl`、`ComboBoxHandle`、`ComboBoxTextBox`、`ComboBoxVirtualizingStackPanel`、`CompactSpaceItem`、`CountBadgeAdorner`、`DatePickerPresenter`、`DateTimePairPanel`、`DescriptionBorderedItemContent`、`DescriptionBorderedItemLabel`、`DescriptionDefaultItem`、`DialogCaptionButton`、`DialogSurface`、`DialogWindow`、`DotBadgeAdorner`、`DrawerContainer`、`DrawerInfoContainer`、`DualMonthArrowDecoratedBox`、`EmbeddedTextBox`、`ExpandableContentPanel`、`FeedbackStackPanel`、`FeedbackStackPresenter`、`FeedbackStackTransitionSnapshotHost`、`FloatButtonItemsControl`、`FullScreenTitleBarHost`、`GroupBoxHeaderPanel`、`GroupHeaderItem`、`HierarchicalSelectDecoratedBox`、`ImagePreviewFloatToolbar`、`ImagePreviewNavButton`、`ImagePreviewRenderer`、`ImagePreviewToolbar`、`ImagePreviewerCover`、`ImagePreviewerDialog`、`ImagePreviewerTitleBar`、`ImageViewer`、`InfoPickerTextBox`、`InputClearIconButton`、`InputControlFrame`、`CalendarCellFrame`、`CalendarHeader`、`CalendarRangeBarPanel`、`LunarCalendarCellContent`、`DatePanel`、`DateViewerCell`、`DateViewerHeader`、`ItemDeleteButton`、`ListViewItemPanel`、`MasonryPanel`、`MentionTextArea`、`MenuPopupScrollHost`、`MessageBoxContent`、`NavFlyoutItem`、`NavFlyoutItemGroup`、`NavFlyoutItemHeader`、`NavFlyoutSeparator`、`NodeSwitcherButton`、`NotificationProgressBar`、`NumericUpDownInputPanel`、`NumericUpDownSpinner`、`OtpLineEditCell`、`OtpSeparatorPresenter`、`OverlayDialogHeader`、`OverlayDialogMask`、`OverlayDialogPresenter`、`OverlayDialogResizer`、`PaginationNav`、`PaginationNavItem`、`PickerClearUpButton`、`QuickJumpEdit`、`RangeDatePickerInputPanel`、`RangeDatePickerPresenter`、`ResizeHandle`、`ResultExtraPresenter`、`RevealButton`、`RibbonBadgeAdorner`、`ScrollViewportPresenter`、`SearchEditDecoratedBox`、`SearchEditPanel`、`SegmentedFrame`、`SelectAddOnDecoratedBox`、`SelectCandidateList`、`SelectCandidateListItem`、`SelectFilterTextBox`、`SelectHandle`、`SelectMaxCountIndicator`、`SelectMaxTagAwarePanel`、`SelectRemainInfoTag`、`SelectResultOptionsBox`、`SelectTag`、`SelectTagAwareTextBox`、`SelectWrapPanel`、`ShadowsAwareContainer`、`ShadowsAwareContainer+PopupFrameRenderer`、`SideNavCollapseFrame`、`SideNavDividerItem`、`SideNavGroupItem`、`SideNavItem`、`SideNavItemHeader`、`SliderMarksElement`、`SplitButtonPanel`、`SplitterDragBar`、`SplitterHandle`、`SplitterPanel`、`StepsItemIndicator`、`StepsItemLayoutPanel`、`StepsItemSectionPanel`、`StepsNavigationArrow`、`StepsPanel`、`StepsPanelArrow`、`StepsPanelItemFrame`、`TabOverflowEdgeIndicator`、`TabOverflowMenu`、`TabOverflowMenuItem`、`TabScrollContentPresenter`、`TabScrollViewer`、`TabsContainerPanel`、`TextAreaDecoratedBox`、`TimePickerColumn`、`TimePickerPresenter`、`TimeView`、`ToggleSwitchLayoutPanel`、`TopNavDividerItem`、`TopNavGroupItem`、`TopNavItem`、`TourStepsView`、`TransferItemDecorator`、`TransferSelectDropdown`、`TransferTreeViewItemHeader`、`TreeSelectTreeView`、`TreeViewItemHeader`、`TreeViewSelectTreeViewItem`、`UploadList`、`UploadListItem`、`UploadPictureStackPanel`、`UploadPictureWrapPanel`、`UploadStatusTextBlock`、`UploadThumbnail`、`VirtualizingCarouselPanel`、`WindowChromeLayer`、`WindowTitleBarLayoutPanel`
- **AtomUI.Desktop.Controls.ColorPicker**（14）　`ColorBlock`、`ColorPickerCollapse`、`ColorPickerInput`、`ColorPickerPaletteGroup`、`ColorPickerPopupRootFrame`、`ColorPickerSliderTrack`、`ColorSlider`、`ColorSliderThumb`、`ColorSliderTrackButton`、`ColorSpectrum`、`GradientColorPickerTrack`、`GradientColorSlider`、`GradientColorSliderThumb`、`PaletteColorItem`
- **AtomUI.Desktop.Controls.DataGrid**（21）　`DataGridColumnDraggingOverIndicator`、`DataGridColumnGroupHeader`、`DataGridColumnHeader`、`DataGridFilterIndicator`、`DataGridFilterMenuItem`、`DataGridFilterTreeViewItem`、`DataGridFrozenColumnShadow`、`DataGridHeaderViewItem`、`DataGridMenuFilterFlyoutPresenter`、`DataGridOperationButtons`、`DataGridRowExpander`、`DataGridRowReorderHandle`、`DataGridRowSeparator`、`DataGridRowSeparators`、`DataGridSortIndicator`、`DataGridTopLeftColumnHeader`、`DataGridTreeFilterFlyoutPresenter`、`RowReorderButton`、`SelectionCheckBox`、`SelectionHeaderCheckBox`、`SelectionRadioButton`

池租用单列　`AntDesignWaveEffect+WaveOutline`。

同步前未直接观察　`LayeredScrollContentPresenter`、`ImagePreviewBaseToolbar`、`ImagePreviewerOverlayHost`、`WindowContentBackdrop`、`WindowResizer`、`WindowTitleBarShadowBackground`、`WindowVisualLayerClip`、`WindowsCaptionButton`。同步后在 `direct-parts` 中分别直接构造并验证。

## 专属场景分组

| 分组 | 产品路径 | 产品通过 | 纯框架路径 | 纯框架失败 |
| --- | ---: | ---: | ---: | ---: |
| `activity` | 13 | 624 / 624 | 0 | 0 |
| `boundaries` | 18 | 864 / 864 | 2 | 48 |
| `changes` | 19 | 911 / 912 | 0 | 0 |
| `columns` | 4 | 192 / 192 | 0 | 0 |
| `commands` | 15 | 720 / 720 | 0 | 0 |
| `composite` | 15 | 720 / 720 | 0 | 0 |
| `containers` | 11 | 528 / 528 | 0 | 0 |
| `content` | 8 | 384 / 384 | 0 | 0 |
| `drag-stress` | 1 | 48 / 48 | 0 | 0 |
| `hosted` | 30 | 1,440 / 1,440 | 0 | 0 |
| `interactions` | 23 | 1,103 / 1,104 | 0 | 0 |
| `internals` | 13 | 624 / 624 | 0 | 0 |
| `layout` | 13 | 624 / 624 | 0 | 0 |
| `owner-first` | 18 | 864 / 864 | 2 | 48 |
| `owners` | 50 | 2,400 / 2,400 | 0 | 0 |
| `parts` | 13 | 624 / 624 | 0 | 0 |
| `presented` | 52 | 2,496 / 2,496 | 0 | 0 |
| `primitives` | 2 | 96 / 96 | 0 | 0 |
| `reactive` | 3 | 144 / 144 | 0 | 0 |
| `reparent` | 61 | 2,928 / 2,928 | 0 | 0 |
| `resources` | 8 | 384 / 384 | 0 | 0 |
| `retained-content` | 2 | 96 / 96 | 2 | 48 |
| `state` | 21 | 1,008 / 1,008 | 0 | 0 |
| `teardown` | 4 | 192 / 192 | 0 | 0 |
| `transient` | 4 | 192 / 192 | 0 | 0 |
| `tree-drag` | 4 | 192 / 192 | 0 | 0 |
| `workflows` | 14 | 671 / 672 | 2 | 48 |

## 分主题核对

产品专项列不含纯框架对照。启动页在主题循环外单测一次。压力列计操作完成数。Gallery 两种导航方式各 81 页。

| 预设、明暗及密度 | 基础通过 | 产品专项通过 | 纯框架通过 / 实测 | 自然压力 | Gallery 退出后残留页 / 访问 |
| --- | ---: | ---: | ---: | ---: | ---: |
| AntDesign.Light.Normal | 4,320 | 439 / 439 | 4 / 8 | 2,160 | 0 / 162 |
| AntDesign.Light.Compact | 4,320 | 439 / 439 | 4 / 8 | 2,160 | 0 / 162 |
| AntDesign.Dark.Normal | 4,320 | 439 / 439 | 4 / 8 | 2,160 | 0 / 162 |
| AntDesign.Dark.Compact | 4,320 | 439 / 439 | 4 / 8 | 2,160 | 0 / 162 |
| PrimeNG.Aura.Light.Normal | 4,320 | 439 / 439 | 4 / 8 | 2,160 | 0 / 162 |
| PrimeNG.Aura.Light.Compact | 4,320 | 439 / 439 | 4 / 8 | 2,160 | 0 / 162 |
| PrimeNG.Aura.Dark.Normal | 4,320 | 439 / 439 | 4 / 8 | 2,160 | 0 / 162 |
| PrimeNG.Aura.Dark.Compact | 4,320 | 438 / 439 | 4 / 8 | 2,160 | 0 / 162 |
| PrimeNG.Lara.Light.Normal | 4,320 | 439 / 439 | 4 / 8 | 2,160 | 0 / 162 |
| PrimeNG.Lara.Light.Compact | 4,320 | 438 / 439 | 4 / 8 | 2,160 | 0 / 162 |
| PrimeNG.Lara.Dark.Normal | 4,320 | 439 / 439 | 4 / 8 | 2,160 | 0 / 162 |
| PrimeNG.Lara.Dark.Compact | 4,320 | 439 / 439 | 4 / 8 | 2,160 | 0 / 162 |
| PrimeNG.Nora.Light.Normal | 4,320 | 439 / 439 | 4 / 8 | 2,160 | 0 / 162 |
| PrimeNG.Nora.Light.Compact | 4,320 | 439 / 439 | 4 / 8 | 2,160 | 0 / 162 |
| PrimeNG.Nora.Dark.Normal | 4,320 | 439 / 439 | 4 / 8 | 2,160 | 0 / 162 |
| PrimeNG.Nora.Dark.Compact | 4,320 | 439 / 439 | 4 / 8 | 2,160 | 0 / 162 |
| Shadcn.Vega.Light.Normal | 4,320 | 439 / 439 | 4 / 8 | 2,160 | 0 / 162 |
| Shadcn.Vega.Light.Compact | 4,320 | 439 / 439 | 4 / 8 | 2,160 | 0 / 162 |
| Shadcn.Vega.Dark.Normal | 4,320 | 439 / 439 | 4 / 8 | 2,160 | 0 / 162 |
| Shadcn.Vega.Dark.Compact | 4,320 | 439 / 439 | 4 / 8 | 2,160 | 0 / 162 |
| Shadcn.Nova.Light.Normal | 4,320 | 439 / 439 | 4 / 8 | 2,160 | 0 / 162 |
| Shadcn.Nova.Light.Compact | 4,320 | 439 / 439 | 4 / 8 | 2,160 | 0 / 162 |
| Shadcn.Nova.Dark.Normal | 4,320 | 439 / 439 | 4 / 8 | 2,160 | 0 / 162 |
| Shadcn.Nova.Dark.Compact | 4,320 | 439 / 439 | 4 / 8 | 2,160 | 0 / 162 |
| Shadcn.Maia.Light.Normal | 4,320 | 439 / 439 | 4 / 8 | 2,160 | 0 / 162 |
| Shadcn.Maia.Light.Compact | 4,320 | 439 / 439 | 4 / 8 | 2,160 | 0 / 162 |
| Shadcn.Maia.Dark.Normal | 4,320 | 439 / 439 | 4 / 8 | 2,160 | 0 / 162 |
| Shadcn.Maia.Dark.Compact | 4,320 | 439 / 439 | 4 / 8 | 2,160 | 0 / 162 |
| Shadcn.Lyra.Light.Normal | 4,320 | 439 / 439 | 4 / 8 | 2,160 | 0 / 162 |
| Shadcn.Lyra.Light.Compact | 4,320 | 439 / 439 | 4 / 8 | 2,160 | 0 / 162 |
| Shadcn.Lyra.Dark.Normal | 4,320 | 439 / 439 | 4 / 8 | 2,160 | 0 / 162 |
| Shadcn.Lyra.Dark.Compact | 4,320 | 439 / 439 | 4 / 8 | 2,160 | 0 / 162 |
| Shadcn.Mira.Light.Normal | 4,320 | 439 / 439 | 4 / 8 | 2,160 | 0 / 162 |
| Shadcn.Mira.Light.Compact | 4,320 | 439 / 439 | 4 / 8 | 2,160 | 0 / 162 |
| Shadcn.Mira.Dark.Normal | 4,320 | 439 / 439 | 4 / 8 | 2,160 | 0 / 162 |
| Shadcn.Mira.Dark.Compact | 4,320 | 439 / 439 | 4 / 8 | 2,160 | 0 / 162 |
| Shadcn.Luma.Light.Normal | 4,320 | 439 / 439 | 4 / 8 | 2,160 | 0 / 162 |
| Shadcn.Luma.Light.Compact | 4,320 | 439 / 439 | 4 / 8 | 2,160 | 0 / 162 |
| Shadcn.Luma.Dark.Normal | 4,320 | 439 / 439 | 4 / 8 | 2,160 | 0 / 162 |
| Shadcn.Luma.Dark.Compact | 4,320 | 439 / 439 | 4 / 8 | 2,160 | 0 / 162 |
| Shadcn.Sera.Light.Normal | 4,320 | 439 / 439 | 4 / 8 | 2,160 | 0 / 162 |
| Shadcn.Sera.Light.Compact | 4,320 | 438 / 439 | 4 / 8 | 2,160 | 0 / 162 |
| Shadcn.Sera.Dark.Normal | 4,320 | 439 / 439 | 4 / 8 | 2,160 | 0 / 162 |
| Shadcn.Sera.Dark.Compact | 4,320 | 439 / 439 | 4 / 8 | 2,160 | 0 / 162 |
| Shadcn.Rhea.Light.Normal | 4,320 | 439 / 439 | 4 / 8 | 2,160 | 0 / 162 |
| Shadcn.Rhea.Light.Compact | 4,320 | 439 / 439 | 4 / 8 | 2,160 | 0 / 162 |
| Shadcn.Rhea.Dark.Normal | 4,320 | 439 / 439 | 4 / 8 | 2,160 | 0 / 162 |
| Shadcn.Rhea.Dark.Compact | 4,320 | 439 / 439 | 4 / 8 | 2,160 | 0 / 162 |

## Gallery 路由

每条路由 48 个主题，每个主题分别按默认方式与关闭延迟加载方式访问。表中展示块和观察点为 96 次访问之和。一次访问中会同时跟踪页面、真实载入的部件、ShowCaseItem 和列，重复挂入的对象不据此推算实例总数。无展示块的页面仍须加载页面内容并验证退出。

| 路由 | 访问 | 已载入展示块 / 实有 | 部件观察点 | 残留页及部件 |
| --- | ---: | ---: | ---: | ---: |
| `adaptivelayout` | 96 | 192 / 192 | 10,752 | 0 |
| `alert` | 96 | 768 / 768 | 42,432 | 0 |
| `autocomplete` | 96 | 960 / 960 | 56,688 | 0 |
| `avatar` | 96 | 672 / 672 | 34,272 | 0 |
| `badge` | 96 | 1,056 / 1,056 | 43,464 | 0 |
| `borderbeam` | 96 | 864 / 864 | 31,920 | 0 |
| `breadcrumb` | 96 | 672 / 672 | 21,114 | 0 |
| `button` | 96 | 1,248 / 1,248 | 64,734 | 0 |
| `buttonspinner` | 96 | 864 / 864 | 80,760 | 0 |
| `calendar` | 96 | 960 / 960 | 204,288 | 0 |
| `card` | 96 | 1,056 / 1,056 | 39,888 | 0 |
| `carousel` | 96 | 768 / 768 | 29,406 | 0 |
| `cascader` | 96 | 2,208 / 2,208 | 96,984 | 0 |
| `checkbox` | 96 | 768 / 768 | 32,096 | 0 |
| `collapse` | 96 | 1,248 / 1,248 | 61,494 | 0 |
| `colorpicker` | 96 | 1,440 / 1,440 | 71,252 | 0 |
| `combobox` | 96 | 1,248 / 1,248 | 82,386 | 0 |
| `community` | 96 | 0 / 0 | 3,072 | 0 |
| `customizetheme` | 96 | 480 / 480 | 30,480 | 0 |
| `datagrid` | 96 | 2,496 / 2,496 | 334,146 | 0 |
| `datepicker` | 96 | 1,440 / 1,440 | 157,866 | 0 |
| `dateviewer` | 96 | 768 / 768 | 135,988 | 0 |
| `descriptions` | 96 | 864 / 864 | 40,512 | 0 |
| `drawer` | 96 | 864 / 864 | 29,712 | 0 |
| `dropdownbutton` | 96 | 576 / 576 | 26,208 | 0 |
| `empty` | 96 | 576 / 576 | 18,432 | 0 |
| `expander` | 96 | 1,056 / 1,056 | 40,080 | 0 |
| `flexpanel` | 96 | 1,056 / 1,056 | 58,656 | 0 |
| `floatbutton` | 96 | 1,344 / 1,344 | 51,936 | 0 |
| `form` | 96 | 2,016 / 2,016 | 209,088 | 0 |
| `grid` | 96 | 864 / 864 | 27,552 | 0 |
| `groupbox` | 96 | 576 / 576 | 23,568 | 0 |
| `icon` | 96 | 0 / 0 | 43,488 | 0 |
| `imagepreviewer` | 96 | 960 / 960 | 30,216 | 0 |
| `infoflyout` | 96 | 480 / 480 | 25,856 | 0 |
| `lineedit` | 96 | 2,112 / 2,112 | 186,468 | 0 |
| `list` | 96 | 1,632 / 1,632 | 59,746 | 0 |
| `masonry` | 96 | 672 / 672 | 66,096 | 0 |
| `mentions` | 96 | 1,152 / 1,152 | 62,460 | 0 |
| `menu` | 96 | 864 / 864 | 27,792 | 0 |
| `message` | 96 | 576 / 576 | 22,944 | 0 |
| `modal` | 96 | 960 / 960 | 32,782 | 0 |
| `nav` | 96 | 1,536 / 1,536 | 71,834 | 0 |
| `notification` | 96 | 864 / 864 | 32,424 | 0 |
| `numberupdown` | 96 | 1,536 / 1,536 | 125,480 | 0 |
| `pagination` | 96 | 960 / 960 | 79,668 | 0 |
| `palette` | 96 | 0 / 0 | 41,472 | 0 |
| `popupconfirm` | 96 | 480 / 480 | 19,632 | 0 |
| `progressbar` | 96 | 2,016 / 2,016 | 94,608 | 0 |
| `qrcode` | 96 | 864 / 864 | 32,976 | 0 |
| `radiobutton` | 96 | 1,248 / 1,248 | 53,862 | 0 |
| `rate` | 96 | 672 / 672 | 24,816 | 0 |
| `result` | 96 | 960 / 960 | 27,792 | 0 |
| `segmented` | 96 | 960 / 960 | 45,216 | 0 |
| `select` | 96 | 1,632 / 1,632 | 123,674 | 0 |
| `separator` | 96 | 672 / 672 | 27,902 | 0 |
| `skeleton` | 96 | 576 / 576 | 24,720 | 0 |
| `slider` | 96 | 768 / 768 | 28,720 | 0 |
| `space` | 96 | 960 / 960 | 89,172 | 0 |
| `spin` | 96 | 576 / 576 | 23,904 | 0 |
| `splash` | 96 | 288 / 288 | 9,180 | 0 |
| `splitbutton` | 96 | 672 / 672 | 37,080 | 0 |
| `splitter` | 96 | 960 / 960 | 30,672 | 0 |
| `statistic` | 96 | 576 / 576 | 20,748 | 0 |
| `steps` | 96 | 1,632 / 1,632 | 129,936 | 0 |
| `tabcontrol` | 96 | 1,632 / 1,632 | 86,698 | 0 |
| `tabstrip` | 96 | 1,536 / 1,536 | 74,394 | 0 |
| `tag` | 96 | 672 / 672 | 71,276 | 0 |
| `textblock` | 96 | 1,152 / 1,152 | 30,288 | 0 |
| `texteffects` | 96 | 384 / 384 | 11,328 | 0 |
| `timeline` | 96 | 1,152 / 1,152 | 51,312 | 0 |
| `timepicker` | 96 | 1,536 / 1,536 | 104,592 | 0 |
| `toggleswitch` | 96 | 576 / 576 | 23,328 | 0 |
| `tooltip` | 96 | 480 / 480 | 27,384 | 0 |
| `tour` | 96 | 1,152 / 1,152 | 40,900 | 0 |
| `transfer` | 96 | 864 / 864 | 71,728 | 0 |
| `treeselect` | 96 | 1,344 / 1,344 | 86,412 | 0 |
| `treeview` | 96 | 1,440 / 1,440 | 87,290 | 0 |
| `upload` | 96 | 1,440 / 1,440 | 57,364 | 0 |
| `watermark` | 96 | 384 / 384 | 10,368 | 0 |
| `window` | 96 | 960 / 960 | 23,904 | 0 |
