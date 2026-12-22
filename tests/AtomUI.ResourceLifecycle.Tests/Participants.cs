using C = AtomUI.Controls;
using D = AtomUI.Desktop.Controls;

namespace AtomUI.ResourceLifecycle.Tests;

internal static partial class Cases
{
    // Select each part through a scenario that owns it. Require a weak observation before accepting the row.
    private static readonly Dictionary<(Type Target, string Path), Type[]> Participants = new()
    {
        [(typeof(D.DataGridRowsPresenter), "grid-viewport-replace")] =
        [
            typeof(D.DataGridCell), typeof(D.DataGridCellsPresenter), typeof(D.DataGridColumnHeadersPresenter),
            typeof(D.DataGridDetailsPresenter), typeof(D.DataGridGroupColumnHeadersPresenter),
            typeof(D.DataGridRow), typeof(D.DataGridRowHeader)
        ],
        [(typeof(D.WindowTitleBar), "chrome-resize-reopen")] = [typeof(C.MediaBreakPointIndicator)],
        [(typeof(D.FormItem), "field-identity-reuse")] = [typeof(D.FormActionsItem)],
        [(typeof(D.TreeViewItem), "tree-collapse-clear")] = [typeof(D.TreeViewItemDecoration)],
        [(typeof(D.TransferTreeView), "transfer-items-reset")] = [typeof(D.TransferTreeViewItem)],
        [(typeof(C.AdaptiveLayout), "pane-collapse-restore")] =
            [typeof(C.AdaptivePane), typeof(C.Commons.SimpleButton), typeof(D.GroupBox)],
        [(typeof(D.Alert), "close-icon-dispatch")] =
            [typeof(D.IconButton)],
        [(typeof(D.AutoComplete), "open-close-reopen-close")] =
        [
            typeof(C.IconTemplatePresenter),
            typeof(D.Primitives.CandidateList),
            typeof(D.Primitives.CandidateListItem),
        ],
        [(typeof(D.Breadcrumb), "separator-replace-clear")] =
            [typeof(D.BreadcrumbItem)],
        [(typeof(D.Calendar), "month-year-switch")] =
            [typeof(D.DateViewer)],
        [(typeof(D.Card), "actions-grid-loading")] =
        [
            typeof(D.CardActionButton),
            typeof(D.CardGridContent),
            typeof(D.CardGridItem),
            typeof(D.CardMetaContent),
        ],
        [(typeof(D.Carousel), "autoplay-detach-restart")] =
            [typeof(D.CarouselNavButton), typeof(D.CarouselPage)],
        [(typeof(D.Cascader), "open-close-reopen-close")] =
            [typeof(D.CascaderView), typeof(D.CascaderViewItem)],
        [(typeof(D.CheckBoxGroup), "checked-collection-switch")] =
            [typeof(D.CheckBox)],
        [(typeof(D.CheckableTagGroup), "multiple-to-single")] =
            [typeof(D.CheckableTag)],
        [(typeof(D.Collapse), "source-mutate-reset-replace")] =
            [typeof(D.CollapseItem)],
        [(typeof(D.ColorPicker), "open-close-reopen-close")] =
            [typeof(C.Primitives.AdaptiveSpacingDockPanel), typeof(D.ColorPickerView)],
        [(typeof(D.ComboBox), "open-close-reopen-close")] =
            [typeof(D.ComboBoxItem)],
        [(typeof(D.ContextMenu), "context-menu-reopen-detach")] =
            [typeof(D.MenuSeparator)],
        [(typeof(D.DataGrid), "data-source-sort-scroll-column-clear")] =
        [
            typeof(D.DataGridCell),
            typeof(D.DataGridCellsPresenter),
            typeof(D.DataGridColumnHeadersPresenter),
            typeof(D.DataGridDetailsPresenter),
            typeof(D.DataGridGroupColumnHeadersPresenter),
            typeof(D.DataGridRow),
            typeof(D.DataGridRowHeader),
            typeof(D.DataGridRowsPresenter),
            typeof(D.Utils.DataGridFrozenGrid),
        ],
        [(typeof(D.DotBadge), "badge-retarget")] =
            [typeof(D.RibbonBadge)],
        [(typeof(D.Drawer), "open-close-reopen-close")] =
            [typeof(C.Primitives.DashedBorder), typeof(D.Separator)],
        [(typeof(D.DropdownButton), "menu-flyout-reopen")] =
            [typeof(D.MenuFlyoutPresenter)],
        [(typeof(D.Expander), "expand-reverse-remove")] =
            [typeof(C.Primitives.ContentViewport)],
        [(typeof(D.FloatButtonGroup), "floating-group-reopen")] =
            [typeof(D.FloatButton)],
        [(typeof(D.FloatButtonGroupHost), "float-host-retarget")] =
            [typeof(D.BackTopFloatButtonHost), typeof(D.FloatButtonHost)],
        [(typeof(D.Form), "field-errors-submit-reset")] =
        [
            typeof(D.FormActionsItem),
            typeof(D.FormItem),
            typeof(D.LineEdit),
            typeof(D.ResetButton),
            typeof(D.SubmitButton),
            typeof(D.TextBlock),
        ],
        [(typeof(D.FormItemDecorator), "validation-feedback-replace")] =
            [typeof(C.FormValidateFeedback)],
        [(typeof(D.GradientColorPicker), "open-close-reopen-close")] =
            [typeof(D.GradientColorPickerView)],
        [(typeof(D.ListBox), "recycle-scroll-reset")] =
            [typeof(D.ListBoxItem)],
        [(typeof(D.ListTransfer), "transfer-keys-replace")] =
            [typeof(D.TransferListItem), typeof(D.TransferListView), typeof(D.TransferRemoveItemButton)],
        [(typeof(D.ListView), "source-mutate-reset-replace")] =
            [typeof(D.ListViewItem)],
        [(typeof(D.Menu), "source-mutate-reset-replace")] =
            [typeof(D.MenuItem)],
        [(typeof(D.MessageBox), "confirm-dismiss")] =
            [typeof(D.DialogButton), typeof(D.DialogButtonBox)],
        [(typeof(D.NavFlyoutPresenter), "topnav-keyboard-flyout")] =
        [
            typeof(C.ArrowIndicator),
            typeof(C.Primitives.PixelAlignedBorder),
            typeof(C.Primitives.ScopeAwareOverlayLayerPanel),
            typeof(D.ArrowDecoratedBox),
            typeof(D.FlyoutHost),
        ],
        [(typeof(D.OptionButtonGroup), "selection-orientation-remove")] =
            [typeof(C.OptionButtonGroupChrome), typeof(D.OptionButton)],
        [(typeof(D.RadioButtonGroup), "exclusive-reselect")] =
            [typeof(D.RadioButton)],
        [(typeof(D.RangeDatePicker), "open-close-reopen-close")] =
            [typeof(D.RangeDateViewer)],
        [(typeof(D.Result), "warning-success-extra-replace")] =
            [typeof(D.HyperLinkButton)],
        [(typeof(C.Row), "span-reorder-reparent")] =
            [typeof(C.Col), typeof(C.Commons.SeparatorRail), typeof(C.FlexPanel), typeof(D.VerticalSeparator)],
        [(typeof(C.Primitives.ScopeAwareOverlayLayer), "layer-host-release")] =
            [typeof(C.Primitives.ScopeAwareAdornerLayer)],
        [(typeof(D.ScrollViewer), "scroll-content-replace")] =
            [typeof(D.ScrollBar), typeof(D.ScrollBarThumb)],
        [(typeof(D.Segmented), "source-mutate-reset-replace")] =
            [typeof(C.Commons.SegmentedThumb), typeof(D.SegmentedItem)],
        [(typeof(D.Skeleton), "placeholder-replace")] =
        [
            typeof(D.SkeletonAvatar),
            typeof(D.SkeletonButton),
            typeof(D.SkeletonImage),
            typeof(D.SkeletonInput),
            typeof(D.SkeletonLine),
            typeof(D.SkeletonNode),
            typeof(D.SkeletonParagraph),
            typeof(D.SkeletonTitle),
        ],
        [(typeof(D.Slider), "range-handles-marks-replace")] =
            [typeof(D.SliderThumb), typeof(D.SliderTrack)],
        [(typeof(D.Space), "wrap-reparent-compact")] =
            [typeof(D.CompactSpace), typeof(D.CompactSpaceAddOn), typeof(D.CompactSpaceFiller)],
        [(typeof(D.Spin), "start-stop-detach")] =
            [typeof(D.SpinIndicator)],
        [(typeof(C.Splash), "indeterminate-to-determinate")] =
            [typeof(C.SplashProgressBar)],
        [(typeof(D.SplitButton), "flyout-content-swap")] =
            [typeof(D.FlyoutPresenter)],
        [(typeof(D.Steps), "steps-reorder-current")] =
            [typeof(D.StepsItem)],
        [(typeof(D.TabControl), "source-mutate-reset-replace")] =
            [typeof(D.TabItem)],
        [(typeof(D.TabMenuItem), "tab-menu-replace-reopen-detach")] =
            [typeof(D.CardTabControl), typeof(D.ContextMenu), typeof(D.MenuItem)],
        [(typeof(D.TabStrip), "tab-strip-selection")] =
            [typeof(D.TabStripItem)],
        [(typeof(C.TextReveal), "animated-text-replay-interrupt")] =
            [typeof(C.TextMorph), typeof(C.TextShimmer)],
        [(typeof(D.TimePicker), "open-close-reopen-close")] =
            [typeof(D.TimeViewCell)],
        [(typeof(D.Timeline), "timeline-reverse-reset")] =
            [typeof(D.TimelineItem)],
        [(typeof(D.ToggleIconButton), "toggle-content-remove")] =
            [typeof(C.IconPresenter)],
        [(typeof(D.ToggleSwitch), "toggle-loading-detach")] =
            [typeof(C.SwitchKnob), typeof(C.SwitchTrack), typeof(C.ToggleSwitchContentPanel)],
        [(typeof(D.Tour), "indicator-target-switch")] =
            [typeof(D.DefaultTourIndicator), typeof(D.TextTourIndicator)],
        [(typeof(D.Tour), "open-close-reopen-close")] =
            [typeof(D.TourStep)],
        [(typeof(D.TreeSelect), "open-close-reopen-close")] =
            [typeof(D.Empty)],
        [(typeof(D.TreeTransfer), "tree-transfer-keys-replace")] =
            [typeof(D.TransferTreeView), typeof(D.TransferTreeViewItem)],
        [(typeof(D.TreeView), "source-mutate-reset-replace")] =
            [typeof(D.TreeViewItem), typeof(D.TreeViewItemDecoration)],
        [(typeof(D.UploadDropZone), "drop-trigger-replace")] =
            [typeof(D.UploadDefaultDropArea), typeof(D.UploadTrigger)],
        [(typeof(D.Window), "show-hide-reopen-close")] =
            [typeof(C.MediaBreakPointIndicator), typeof(D.WindowTitleBar)],
        [(typeof(D.WindowMessageManager), "message-close-dispose")] =
            [typeof(D.MessageCard)],
        [(typeof(D.WindowNotificationManager), "notification-expire-dispose")] =
            [typeof(D.NotificationCard)],
    };

    private static Type[] Parts(Scenario scenario) =>
        Participants.GetValueOrDefault((scenario.Target, scenario.Path)) ?? [];
}
