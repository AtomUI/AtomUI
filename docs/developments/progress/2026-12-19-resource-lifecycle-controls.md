# 逐控件资源生命周期记录

本表是修复前的首次执行记录。新增路径与修复后的结果单列在[修复记录](2026-12-19-resource-lifecycle-fixes.md)。

本页与[实测报告](2026-12-19-resource-lifecycle-report.md)配套。依据产品程序集和独立 Demo 实测生成。各行只对列出的路径负责，不能据此推断其余公开 API 或所有交互组合已验证。

## 如何复测

运行 `python3 scripts/verification/lifecycle.py owners --select <类名>`。复测单条路径可以把类名换成路径名。选择部件会运行登记的父场景并断言该部件已被观察。多个类型共享路径名时会同时执行。用 `python3 scripts/verification/lifecycle.py startup` 复测启动窗口。对于 `Dialog` 的异常使用 `owners --select isolated`。

直接表示场景以本控件为入口。填写另一控件名表示由该入口创建或持有被观察对象，验证包含其在内的宿主行为及离树回收。不把父场景的每个参与类型重复折算为独立执行次数。完整控件清单及所属程序集可运行 `inventory` 查询。

## 公开控件与参与部件

可独立构造的 236 个非图标控件均完成 48 组构造及重挂检查，在同样的 48 组主题完成换实例和关窗检查。Window、Popup、NavFlyoutPresenter、Watermark、SplashWindow 使用专用入口。表内只列独立宿主路径，主题列为有完整记录的组合数，启动单列。Dialog 的异常单独列在实测报告，主题数统计完成回收观测的常规路径。两条 removed-sibling 路径只操作 Avalonia 对照组，被测对象为 Border。

### AtomUI.Controls（34）

| 控件 | 触发入口 | 专属路径或父场景 | 主题数 | 结果 |
| --- | --- | --- | ---: | --- |
| `AdaptiveLayout` | 直接 | `pane-collapse-restore` | 48 | 通过 |
| `AdaptivePane` | `AdaptiveLayout` | `pane-collapse-restore` | 48 | 通过 |
| `AdaptiveSpacingDockPanel` | `ColorPicker` | `open-close-reopen-close` | 48 | 通过 |
| `ArrowIndicator` | `NavFlyoutPresenter` | `topnav-keyboard-flyout` | 48 | 通过 |
| `AsyncImage` | 直接 | `decode-reload-replace-fallback`、`replace-stream-while-opening` | 48 | 通过 |
| `Avatar` | 直接 | `initials-image-fallback` | 48 | 通过 |
| `Col` | `Row` | `span-reorder-reparent` | 48 | 通过 |
| `ContentViewport` | `Expander` | `expand-reverse-remove` | 48 | 通过 |
| `DashedBorder` | `Drawer` | `open-close-reopen-close` | 48 | 通过 |
| `FlexPanel` | `Row` | `span-reorder-reparent` | 48 | 通过 |
| `FormValidateFeedback` | `FormItemDecorator` | `validation-feedback-replace` | 48 | 通过 |
| `IconPresenter` | `ToggleIconButton` | `toggle-content-remove` | 48 | 通过 |
| `IconTemplatePresenter` | `AutoComplete` | `open-close-reopen-close` | 48 | 通过 |
| `MediaBreakPointIndicator` | `Window` | `show-hide-reopen-close` | 48 | 通过 |
| `OptionButtonGroupChrome` | `OptionButtonGroup` | `selection-orientation-remove` | 48 | 通过 |
| `PixelAlignedBorder` | `NavFlyoutPresenter` | `topnav-keyboard-flyout` | 48 | 通过 |
| `Row` | 直接 | `span-reorder-reparent` | 48 | 通过 |
| `ScopeAwareAdornerLayer` | `ScopeAwareOverlayLayer` | `layer-host-release` | 48 | 通过 |
| `ScopeAwareOverlayLayer` | 直接 | `layer-host-release` | 48 | 通过 |
| `ScopeAwareOverlayLayerPanel` | `NavFlyoutPresenter` | `topnav-keyboard-flyout` | 48 | 通过 |
| `SegmentedThumb` | `Segmented` | `source-mutate-reset-replace` | 48 | 通过 |
| `SeparatorRail` | `Row` | `span-reorder-reparent` | 48 | 通过 |
| `SimpleButton` | `AdaptiveLayout` | `pane-collapse-restore` | 48 | 通过 |
| `Splash` | 直接 | `indeterminate-to-determinate` | 48 | 通过 |
| `SplashProgressBar` | `Splash` | `indeterminate-to-determinate` | 48 | 通过 |
| `SplashWindow` | 启动窗口 | `startup-close` | 1 | 通过 |
| `SwitchKnob` | `ToggleSwitch` | `toggle-loading-detach` | 48 | 通过 |
| `SwitchTrack` | `ToggleSwitch` | `toggle-loading-detach` | 48 | 通过 |
| `TextMorph` | `TextReveal` | `animated-text-replay-interrupt` | 48 | 通过 |
| `TextReveal` | 直接 | `animated-text-replay-interrupt` | 48 | 通过 |
| `TextShimmer` | `TextReveal` | `animated-text-replay-interrupt` | 48 | 通过 |
| `Thumb` | 直接 | `capture-move-lose` | 48 | 通过 |
| `ToggleSwitchContentPanel` | `ToggleSwitch` | `toggle-loading-detach` | 48 | 通过 |
| `Watermark` | 直接 | `shared-glyph-replace-clear` | 48 | 通过 |

### AtomUI.Core（1）

| 控件 | 触发入口 | 专属路径或父场景 | 主题数 | 结果 |
| --- | --- | --- | ---: | --- |
| `ThemeConfigProvider` | 直接 | `scoped-appearance-replace` | 48 | 通过 |

### AtomUI.Desktop.Controls（191）

| 控件 | 触发入口 | 专属路径或父场景 | 主题数 | 结果 |
| --- | --- | --- | ---: | --- |
| `Alert` | 直接 | `close-icon-dispatch` | 48 | 通过 |
| `ArrowDecoratedBox` | `NavFlyoutPresenter` | `topnav-keyboard-flyout` | 48 | 通过 |
| `AutoComplete` | 直接 | `open-close-reopen-close`、`open-detach`、`late-query-after-detach` | 48 | 通过 |
| `AutoCompleteSearchEdit` | 直接 | `open-close-reopen-close`、`open-detach` | 48 | 通过 |
| `AutoCompleteTextArea` | 直接 | `open-close-reopen-close`、`open-detach` | 48 | 通过 |
| `AvatarGroup` | 直接 | `overflow-regroup` | 48 | 通过 |
| `BackTopFloatButton` | 直接 | `scroll-retarget`、`scroll-retarget-remove-together`、`scroll-reuse-same-viewer` | 48 | `scroll-retarget-remove-together` 外部保活期间有残留、`scroll-reuse-same-viewer` 外部保活期间有残留 |
| `BackTopFloatButtonHost` | `FloatButtonGroupHost` | `float-host-retarget` | 48 | 通过 |
| `BaseTabControl` | 直接 | `tab-owner-selection-replace` | 48 | 通过 |
| `BorderBeam` | 直接 | `motion-stop-restart` | 48 | 通过 |
| `Breadcrumb` | 直接 | `separator-replace-clear` | 48 | 通过 |
| `BreadcrumbItem` | `Breadcrumb` | `separator-replace-clear` | 48 | 通过 |
| `Button` | 直接 | `loading-interrupt-detach` | 48 | 通过 |
| `ButtonSpinner` | 直接 | `addon-spin-toggle` | 48 | 通过 |
| `Calendar` | 直接 | `month-year-switch` | 48 | 通过 |
| `CandidateList` | `AutoComplete` | `open-close-reopen-close` | 48 | 通过 |
| `CandidateListItem` | `AutoComplete` | `open-close-reopen-close` | 48 | 通过 |
| `Card` | 直接 | `actions-grid-loading` | 48 | 通过 |
| `CardActionButton` | `Card` | `actions-grid-loading` | 48 | 通过 |
| `CardGridContent` | `Card` | `actions-grid-loading` | 48 | 通过 |
| `CardGridItem` | `Card` | `actions-grid-loading` | 48 | 通过 |
| `CardMetaContent` | `Card` | `actions-grid-loading` | 48 | 通过 |
| `CardTabControl` | 直接 | `source-mutate-reset-replace` | 48 | 通过 |
| `CardTabStrip` | 直接 | `card-strip-selection` | 48 | 通过 |
| `CardTabsContent` | 直接 | `tab-strip-reselect` | 48 | 通过 |
| `Carousel` | 直接 | `source-mutate-reset-replace`、`autoplay-detach-restart` | 48 | 通过 |
| `CarouselNavButton` | `Carousel` | `autoplay-detach-restart` | 48 | 通过 |
| `CarouselPage` | `Carousel` | `autoplay-detach-restart` | 48 | 通过 |
| `Cascader` | 直接 | `open-close-reopen-close`、`open-detach`、`filter-multiple-clear` | 48 | 通过 |
| `CascaderView` | `Cascader` | `open-close-reopen-close` | 48 | 通过 |
| `CascaderViewItem` | `Cascader` | `open-close-reopen-close` | 48 | 通过 |
| `CheckBox` | `CheckBoxGroup` | `checked-collection-switch` | 48 | 通过 |
| `CheckBoxGroup` | 直接 | `checked-collection-switch` | 48 | 通过 |
| `CheckableTag` | `CheckableTagGroup` | `multiple-to-single` | 48 | 通过 |
| `CheckableTagGroup` | 直接 | `multiple-to-single` | 48 | 通过 |
| `CircleProgress` | 直接 | `circle-pulse-stop` | 48 | 通过 |
| `Collapse` | 直接 | `source-mutate-reset-replace` | 48 | 通过 |
| `CollapseItem` | `Collapse` | `source-mutate-reset-replace` | 48 | 通过 |
| `ComboBox` | 直接 | `open-close-reopen-close`、`open-detach`、`source-mutate-reset-replace` | 48 | 通过 |
| `ComboBoxItem` | `ComboBox` | `open-close-reopen-close` | 48 | 通过 |
| `CompactSpace` | `Space` | `wrap-reparent-compact` | 48 | 通过 |
| `CompactSpaceAddOn` | `Space` | `wrap-reparent-compact` | 48 | 通过 |
| `CompactSpaceAwareAutoComplete` | 直接 | `compact-slot-swap` | 48 | 通过 |
| `CompactSpaceFiller` | `Space` | `wrap-reparent-compact` | 48 | 通过 |
| `ContextMenu` | 直接 | `context-menu-reopen-detach` | 48 | 通过 |
| `CountBadge` | 直接 | `count-overflow-retarget` | 48 | 通过 |
| `DashboardProgress` | 直接 | `dashboard-pulse-stop` | 48 | 通过 |
| `DatePicker` | 直接 | `open-close-reopen-close`、`open-detach` | 48 | 通过 |
| `DateViewer` | `Calendar` | `month-year-switch` | 48 | 通过 |
| `DefaultTourIndicator` | `Tour` | `indicator-target-switch` | 48 | 通过 |
| `Descriptions` | 直接 | `item-subscription-replace`、`bordered-replace` | 48 | 通过 |
| `Dialog` | 直接 | `open-close-reopen-close`、`open-detach`、`native-dialog-close` | 48 | 浮层离树异常 |
| `DialogButton` | `MessageBox` | `confirm-dismiss` | 48 | 通过 |
| `DialogButtonBox` | `MessageBox` | `confirm-dismiss` | 48 | 通过 |
| `DotBadge` | 直接 | `badge-retarget` | 48 | 通过 |
| `Drawer` | 直接 | `open-close-reopen-close`、`open-detach` | 48 | 通过 |
| `DropdownButton` | 直接 | `menu-flyout-reopen` | 48 | 通过 |
| `Empty` | `TreeSelect` | `open-close-reopen-close` | 48 | 通过 |
| `Expander` | 直接 | `expand-reverse-remove` | 48 | 通过 |
| `FloatButton` | `FloatButtonGroup` | `floating-group-reopen` | 48 | 通过 |
| `FloatButtonGroup` | 直接 | `floating-group-reopen` | 48 | 通过 |
| `FloatButtonGroupHost` | 直接 | `float-host-retarget` | 48 | 通过 |
| `FloatButtonHost` | `FloatButtonGroupHost` | `float-host-retarget` | 48 | 通过 |
| `FloatableTreeView` | 直接 | `float-tree-reset` | 48 | 通过 |
| `FlyoutHost` | `NavFlyoutPresenter` | `topnav-keyboard-flyout` | 48 | 通过 |
| `FlyoutPresenter` | `SplitButton` | `flyout-content-swap` | 48 | 通过 |
| `Form` | 直接 | `field-errors-submit-reset`、`cancel-validation`、`field-delete-button` | 48 | 通过 |
| `FormActionsItem` | `Form` | `field-errors-submit-reset` | 48 | 通过 |
| `FormItem` | `Form` | `field-errors-submit-reset` | 48 | 通过 |
| `FormItemDecorator` | 直接 | `validation-feedback-replace` | 48 | 通过 |
| `GroupBox` | `AdaptiveLayout` | `pane-collapse-restore` | 48 | 通过 |
| `HighlightableTextBlock` | 直接 | `pattern-ranges-replace` | 48 | 通过 |
| `HyperLinkButton` | `Result` | `warning-success-extra-replace` | 48 | 通过 |
| `HyperLinkTextBlock` | 直接 | `text-action-remount` | 48 | 通过 |
| `IconButton` | `Alert` | `close-icon-dispatch` | 48 | 通过 |
| `ImageGroupPreviewer` | 直接 | `group-preview-reopen` | 48 | 通过 |
| `ImagePreviewer` | 直接 | `open-close-reopen-close`、`open-detach` | 48 | 通过 |
| `LineEdit` | `Form`、直接 | `field-errors-submit-reset`、`password-reveal-detach` | 48 | 通过 |
| `ListBox` | 直接 | `source-mutate-reset-replace`、`recycle-scroll-reset` | 48 | 通过 |
| `ListBoxItem` | `ListBox` | `recycle-scroll-reset` | 48 | 通过 |
| `ListTransfer` | 直接 | `transfer-keys-replace` | 48 | 通过 |
| `ListView` | 直接 | `source-mutate-reset-replace`、`group-reset` | 48 | 通过 |
| `ListViewItem` | `ListView` | `source-mutate-reset-replace` | 48 | 通过 |
| `LunarCalendar` | 直接 | `lunar-year-switch` | 48 | 通过 |
| `MarqueeLabel` | 直接 | `overflow-stop-restart` | 48 | 通过 |
| `Masonry` | 直接 | `column-reflow-remove` | 48 | 通过 |
| `Mentions` | 直接 | `options-switch-reopen` | 48 | 通过 |
| `Menu` | 直接 | `source-mutate-reset-replace` | 48 | 通过 |
| `MenuFlyoutPresenter` | `DropdownButton` | `menu-flyout-reopen` | 48 | 通过 |
| `MenuItem` | `Menu` | `source-mutate-reset-replace` | 48 | 通过 |
| `MenuItemGroup` | 直接 | `menu-group-remove` | 48 | 通过 |
| `MenuSeparator` | `ContextMenu` | `context-menu-reopen-detach` | 48 | 通过 |
| `MessageBox` | 直接 | `confirm-dismiss` | 48 | 通过 |
| `MessageCard` | `WindowMessageManager` | `message-close-dispose` | 48 | 通过 |
| `NavFlyoutPresenter` | 直接 | `topnav-keyboard-flyout`、`grouped-flyout-remove` | 48 | 通过 |
| `NotificationCard` | `WindowNotificationManager` | `notification-expire-dispose` | 48 | 通过 |
| `NumericUpDown` | 直接 | `number-range-precision` | 48 | 通过 |
| `OptionButton` | `OptionButtonGroup` | `selection-orientation-remove` | 48 | 通过 |
| `OptionButtonGroup` | 直接 | `selection-orientation-remove` | 48 | 通过 |
| `OtpLineEdit` | 直接 | `mask-shorten-clear` | 48 | 通过 |
| `Pagination` | 直接 | `resize-pages` | 48 | 通过 |
| `Popup` | 直接 | `open-close-reopen-close`、`open-detach` | 48 | 通过 |
| `PopupConfirm` | 直接 | `confirm-show-dismiss` | 48 | 通过 |
| `ProgressBar` | 直接 | `line-pulse-stop` | 48 | 通过 |
| `QRCode` | 直接 | `expire-reload-scan` | 48 | 通过 |
| `RadioButton` | `RadioButtonGroup` | `exclusive-reselect` | 48 | 通过 |
| `RadioButtonGroup` | 直接 | `exclusive-reselect` | 48 | 通过 |
| `RangeDatePicker` | 直接 | `open-close-reopen-close`、`open-detach` | 48 | 通过 |
| `RangeDateViewer` | `RangeDatePicker` | `open-close-reopen-close` | 48 | 通过 |
| `RangeTimePicker` | 直接 | `open-close-reopen-close`、`open-detach` | 48 | 通过 |
| `Rate` | 直接 | `half-star-count-reset`、`character-brush-replace` | 48 | 通过 |
| `ResetButton` | `Form` | `field-errors-submit-reset` | 48 | 通过 |
| `Result` | 直接 | `warning-success-extra-replace` | 48 | 通过 |
| `RibbonBadge` | `DotBadge` | `badge-retarget` | 48 | 通过 |
| `ScrollBar` | `ScrollViewer` | `scroll-content-replace` | 48 | 通过 |
| `ScrollBarThumb` | `ScrollViewer` | `scroll-content-replace` | 48 | 通过 |
| `ScrollViewer` | 直接 | `removed-sibling-control`、`removed-sibling-after-frame`、`scroll-content-replace` | 48 | `removed-sibling-control` 框架对照有残留 |
| `SearchEdit` | 直接 | `enter-submit-remount` | 48 | 通过 |
| `Segmented` | 直接 | `source-mutate-reset-replace` | 48 | 通过 |
| `SegmentedItem` | `Segmented` | `source-mutate-reset-replace` | 48 | 通过 |
| `Select` | 直接 | `open-close-reopen-close`、`open-detach`、`multiple-to-tags` | 48 | 通过 |
| `SelectableTextBlock` | 直接 | `selection-clear-remount` | 48 | 通过 |
| `Separator` | `Drawer` | `open-close-reopen-close` | 48 | 通过 |
| `SideNav` | 直接 | `source-mutate-reset-replace`、`group-divider-switch` | 48 | 通过 |
| `SimplePagination` | 直接 | `resize-simple-pages` | 48 | 通过 |
| `Skeleton` | 直接 | `placeholder-replace` | 48 | 通过 |
| `SkeletonAvatar` | `Skeleton` | `placeholder-replace` | 48 | 通过 |
| `SkeletonButton` | `Skeleton` | `placeholder-replace` | 48 | 通过 |
| `SkeletonImage` | `Skeleton` | `placeholder-replace` | 48 | 通过 |
| `SkeletonInput` | `Skeleton` | `placeholder-replace` | 48 | 通过 |
| `SkeletonLine` | `Skeleton` | `placeholder-replace` | 48 | 通过 |
| `SkeletonNode` | `Skeleton` | `placeholder-replace` | 48 | 通过 |
| `SkeletonParagraph` | `Skeleton` | `placeholder-replace` | 48 | 通过 |
| `SkeletonTitle` | `Skeleton` | `placeholder-replace` | 48 | 通过 |
| `Slider` | 直接 | `range-handles-marks-replace`、`range-drag-release`、`range-drag-disable`、`range-drag-detach`、`range-drag-capture-loss` | 48 | 通过 |
| `SliderThumb` | `Slider` | `range-handles-marks-replace` | 48 | 通过 |
| `SliderTrack` | `Slider` | `range-handles-marks-replace` | 48 | 通过 |
| `Space` | 直接 | `wrap-reparent-compact` | 48 | 通过 |
| `Spin` | 直接 | `start-stop-detach` | 48 | 通过 |
| `SpinIndicator` | `Spin` | `start-stop-detach` | 48 | 通过 |
| `SplitButton` | 直接 | `flyout-content-swap` | 48 | 通过 |
| `SplitView` | 直接 | `reverse-pane-remove` | 48 | 通过 |
| `Splitter` | 直接 | `collapse-reorient-replace` | 48 | 通过 |
| `Statistic` | 直接 | `precision-loading-restore` | 48 | 通过 |
| `StatisticCountUp` | 直接 | `count-interrupt-restart` | 48 | 通过 |
| `Steps` | 直接 | `source-mutate-reset-replace`、`steps-reorder-current` | 48 | 通过 |
| `StepsItem` | `Steps` | `steps-reorder-current` | 48 | 通过 |
| `StepsProgressBar` | 直接 | `steps-pulse-stop` | 48 | 通过 |
| `SubmitButton` | `Form` | `field-errors-submit-reset` | 48 | 通过 |
| `TabControl` | 直接 | `source-mutate-reset-replace`、`reject-then-close-active`、`overflow-mutate-reopen` | 48 | 通过 |
| `TabItem` | `TabControl` | `source-mutate-reset-replace` | 48 | 通过 |
| `TabStrip` | 直接 | `tab-strip-selection` | 48 | 通过 |
| `TabStripItem` | `TabStrip` | `tab-strip-selection` | 48 | 通过 |
| `Tag` | 直接 | `close-button-recreate` | 48 | 通过 |
| `TextArea` | 直接 | `replace-selection-multiline` | 48 | 通过 |
| `TextBlock` | `Form` | `field-errors-submit-reset` | 48 | 通过 |
| `TextBox` | 直接 | `replace-selection-single` | 48 | 通过 |
| `TextTourIndicator` | `Tour` | `indicator-target-switch` | 48 | 通过 |
| `TimePicker` | 直接 | `open-close-reopen-close`、`open-detach` | 48 | 通过 |
| `TimeViewCell` | `TimePicker` | `open-close-reopen-close` | 48 | 通过 |
| `Timeline` | 直接 | `timeline-reverse-reset` | 48 | 通过 |
| `TimelineItem` | `Timeline` | `timeline-reverse-reset` | 48 | 通过 |
| `TimerStatistic` | 直接 | `timer-detach-reattach` | 48 | 通过 |
| `ToggleIconButton` | 直接 | `toggle-content-remove` | 48 | 通过 |
| `ToggleSwitch` | 直接 | `toggle-loading-detach` | 48 | 通过 |
| `ToolTip` | 直接 | `tip-replace-dismiss` | 48 | 通过 |
| `TopNav` | 直接 | `source-mutate-reset-replace`、`markup-navnode-switch-owner`、`group-divider-switch` | 48 | 通过 |
| `Tour` | 直接 | `open-close-reopen-close`、`open-detach`、`indicator-target-switch` | 48 | 通过 |
| `TourStep` | `Tour` | `open-close-reopen-close` | 48 | 通过 |
| `TransferListItem` | `ListTransfer` | `transfer-keys-replace` | 48 | 通过 |
| `TransferListView` | `ListTransfer` | `transfer-keys-replace` | 48 | 通过 |
| `TransferRemoveItemButton` | `ListTransfer` | `transfer-keys-replace` | 48 | 通过 |
| `TransferTreeView` | `TreeTransfer` | `tree-transfer-keys-replace` | 48 | 通过 |
| `TransferTreeViewItem` | `TreeTransfer` | `tree-transfer-keys-replace` | 48 | 通过 |
| `TreeSelect` | 直接 | `open-close-reopen-close`、`open-detach` | 48 | 通过 |
| `TreeTransfer` | 直接 | `tree-transfer-keys-replace` | 48 | 通过 |
| `TreeView` | 直接 | `source-mutate-reset-replace` | 48 | 通过 |
| `TreeViewFlyoutPresenter` | 直接 | `tree-flyout-close` | 48 | 通过 |
| `TreeViewItem` | `TreeView` | `source-mutate-reset-replace` | 48 | 通过 |
| `TreeViewItemDecoration` | `TreeView` | `source-mutate-reset-replace` | 48 | 通过 |
| `Upload` | 直接 | `complete`、`fail-retry`、`cancel`、`remove`、`detach`、`pending-input-detach`、`picture-list-retire` | 48 | 通过 |
| `UploadDefaultDropArea` | `UploadDropZone` | `drop-trigger-replace` | 48 | 通过 |
| `UploadDropZone` | 直接 | `drop-trigger-replace` | 48 | 通过 |
| `UploadTrigger` | `UploadDropZone` | `drop-trigger-replace` | 48 | 通过 |
| `VerticalSeparator` | `Row` | `span-reorder-reparent` | 48 | 通过 |
| `Window` | 直接 | `show-hide-reopen-close`、`cancel-close-reenter` | 48 | 通过 |
| `WindowMessageManager` | 直接 | `message-close-dispose` | 48 | 通过 |
| `WindowNotificationManager` | 直接 | `notification-expire-dispose` | 48 | 通过 |
| `WindowTitleBar` | `Window` | `show-hide-reopen-close` | 48 | 通过 |
| `WindowTitleBarButton` | 直接 | `title-action-remove-close` | 48 | 通过 |
| `WindowTitleBarToggleButton` | 直接 | `title-toggle-remove` | 48 | 通过 |

### AtomUI.Desktop.Controls.ColorPicker（4）

| 控件 | 触发入口 | 专属路径或父场景 | 主题数 | 结果 |
| --- | --- | --- | ---: | --- |
| `ColorPicker` | 直接 | `open-close-reopen-close`、`open-detach` | 48 | 通过 |
| `ColorPickerView` | `ColorPicker` | `open-close-reopen-close` | 48 | 通过 |
| `GradientColorPicker` | 直接 | `open-close-reopen-close`、`open-detach` | 48 | 通过 |
| `GradientColorPickerView` | `GradientColorPicker` | `open-close-reopen-close` | 48 | 通过 |

### AtomUI.Desktop.Controls.DataGrid（11）

| 控件 | 触发入口 | 专属路径或父场景 | 主题数 | 结果 |
| --- | --- | --- | ---: | --- |
| `DataGrid` | 直接 | `data-source-sort-scroll-column-clear`、`selection-change-mode`、`column-group-teardown`、`row-details-reorder-columns`、`reject-readonly-edit`、`editable-cancel-commit`、`menu-filter-remove-column`、`tree-filter-remove-column`、`operation-column-remove`、`retire-text-columns`、`retire-operation-columns`、`retire-detail-columns`、`retire-reorder-columns` | 48 | `operation-column-remove` 失败，见报告、`retire-operation-columns` 失败，见报告、`retire-detail-columns` 失败，见报告、`retire-reorder-columns` 失败，见报告 |
| `DataGridCell` | `DataGrid` | `data-source-sort-scroll-column-clear` | 48 | 通过 |
| `DataGridCellsPresenter` | `DataGrid` | `data-source-sort-scroll-column-clear` | 48 | 通过 |
| `DataGridColumnHeadersPresenter` | `DataGrid` | `data-source-sort-scroll-column-clear` | 48 | 通过 |
| `DataGridDetailsPresenter` | `DataGrid` | `data-source-sort-scroll-column-clear` | 48 | 通过 |
| `DataGridFrozenGrid` | `DataGrid` | `data-source-sort-scroll-column-clear` | 48 | 通过 |
| `DataGridGroupColumnHeadersPresenter` | `DataGrid` | `data-source-sort-scroll-column-clear` | 48 | 通过 |
| `DataGridRow` | `DataGrid` | `data-source-sort-scroll-column-clear` | 48 | 通过 |
| `DataGridRowGroupHeader` | 直接 | `group-ungroup` | 48 | 通过 |
| `DataGridRowHeader` | `DataGrid` | `data-source-sort-scroll-column-clear` | 48 | 通过 |
| `DataGridRowsPresenter` | `DataGrid` | `data-source-sort-scroll-column-clear` | 48 | 通过 |

## 生成图标

共 844 个具体图标类型。逐类创建、挂载、隐藏、离树、重挂和移除，每类 48 组。全部 48 组，每窗 40 个另测 Spin、Pulse、CreateInstance 创建同型新实例、关窗及弱引用回收。每个图标均有独立结果。每窗 160 个的动画换窗复测出现渲染超时和退出异常，不能用其他批次结果冲销，详见实测报告。同一路径的运行方式一致，按程序集归并。使用 `windows --select <图标类名>` 可单独重放。

## 内部部件

清单含 253 个非公开的具体控件类型。共观察到 223 个，未观察到 30 个。已观察表示至少一个检查点留下弱引用记录。仅短暂出现、共享层、平台特有部件或未触发分支可能不在观察点内。未命中不计通过。

- **AtomUI.Controls**　`AbstractForm+DefaultFormItem`、`AbstractSteps+DefaultStepsItem`、`AbstractTabControl+DefaultTabItem`、`ContentPresentationLayer`、`LayeredScrollContentPresenter`、`MotionBitmapGhostControl`、`TopLevelPresentationLayer`
- **AtomUI.Controls.Shared**　`AntDesignWaveEffect+WaveOutline`
- **AtomUI.Core**　`InkRippleInteractionEffect+RippleVisual`、`InteractionEffectAdorner`
- **AtomUI.Desktop.Controls**　`CascaderViewFilterListItem`、`DialogOverlayLayer`、`DragPreview`、`DragPreviewAdorner`、`FloatButtonMenuPanel`、`FocusOutlineAdorner`、`ImagePreviewBaseToolbar`、`ImagePreviewerOverlayHost`、`IndicatorScrollViewer`、`Masonry+LeaveHost`、`PageSizeComboBoxItem`、`PopupConfirmContainer`、`PopupSurface`、`TourLayer`、`WindowContentBackdrop`、`WindowFeedbackLayer`、`WindowResizer`、`WindowTitleBarShadowBackground`、`WindowVisualLayerClip`、`WindowsCaptionButton`

## 如何理解遗漏

- Form 和 Steps 的桌面实现有自己的容器工厂。抽象层的默认容器及 DefaultTabItem 的回退路径未命中。
- 渲染时的波纹、涟漪、焦点轮廓、拖拽预览和离场动画对象可能只存在于操作中间。需要在对应动画或拖拽生效时追加观测点。
- 窗口反馈、遮罩和浮层可能跨视觉根，或由窗口共享。TourLayer 验证了关闭后的隐藏和解除归属，未要求一个仍在使用的窗口立即释放共享层。
- WindowsCaptionButton 需要相应平台。其余窗口部件、导航、分页、级联筛选与图片预览的具体路径仍需按上方清单核实。
  一个父控件通过不代表这些内部类型已经被测到。

判定方法及作用域见[长期规范](../../engineering/development/resource-lifecycle-testing.md)。
