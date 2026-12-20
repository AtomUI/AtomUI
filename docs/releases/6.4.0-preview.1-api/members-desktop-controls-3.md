# AtomUI.Desktop.Controls · CP0002

[Binary compatibility · 二进制兼容性](compatibility.md#cp0002) · [API index · 变更索引](overview.md)

6.3.5 signatures to migrate · 需要迁移的旧签名

```text
void AtomUI.Desktop.Controls.RangeTimePicker.RangeStartDefaultTime.set
Avalonia.StyledProperty<System.TimeSpan?> AtomUI.Desktop.Controls.RangeTimePicker.RangeStartDefaultTimeProperty
System.TimeSpan? AtomUI.Desktop.Controls.RangeTimePicker.RangeStartSelectedTime.get
void AtomUI.Desktop.Controls.RangeTimePicker.RangeStartSelectedTime.set
Avalonia.StyledProperty<System.TimeSpan?> AtomUI.Desktop.Controls.RangeTimePicker.RangeStartSelectedTimeProperty
void AtomUI.Desktop.Controls.RangeTimePicker.ResetRangeEndTimeValue()
void AtomUI.Desktop.Controls.RangeTimePicker.ResetRangeStartTimeValue()
double AtomUI.Desktop.Controls.RangeTimePickerToken.RangeMarginToAnchor.get
void AtomUI.Desktop.Controls.RangeTimePickerToken.RangeMarginToAnchor.set
object? AtomUI.Desktop.Controls.SearchEdit.SearchButtonText.get
void AtomUI.Desktop.Controls.SearchEdit.SearchButtonText.set
Avalonia.StyledProperty<string> AtomUI.Desktop.Controls.SearchEdit.SearchButtonTextProperty
System.TimeSpan AtomUI.Desktop.Controls.Select.AsyncLoadTimeout.get
void AtomUI.Desktop.Controls.Select.AsyncLoadTimeout.set
Avalonia.StyledProperty<System.TimeSpan> AtomUI.Desktop.Controls.Select.AsyncLoadTimeoutProperty
bool AtomUI.Desktop.Controls.Select.AutoScrollToSelectedOptions.get
void AtomUI.Desktop.Controls.Select.AutoScrollToSelectedOptions.set
Avalonia.StyledProperty<bool> AtomUI.Desktop.Controls.Select.AutoScrollToSelectedOptionsProperty
AtomUI.Desktop.Controls.SelectOptionsLoadedEventArgs.SelectOptionsLoadedEventArgs(object?, AtomUI.Desktop.Controls.SelectOptionsLoadResult?)
Avalonia.DirectProperty<AtomUI.Desktop.Controls.SelectableTextBlock, bool> AtomUI.Desktop.Controls.SelectableTextBlock.CanCopyProperty
System.Threading.Tasks.Task AtomUI.Desktop.Controls.SelectableTextBlock.CopyAsync()
Avalonia.Interactivity.RoutedEvent<Avalonia.Interactivity.RoutedEventArgs> AtomUI.Desktop.Controls.SelectableTextBlock.CopyingToClipboardEvent
Avalonia.DirectProperty<AtomUI.Desktop.Controls.SelectableTextBlock, string> AtomUI.Desktop.Controls.SelectableTextBlock.SelectedTextProperty
Avalonia.StyledProperty<Avalonia.Media.IBrush?> AtomUI.Desktop.Controls.SelectableTextBlock.SelectionBrushProperty
Avalonia.StyledProperty<int> AtomUI.Desktop.Controls.SelectableTextBlock.SelectionEndProperty
Avalonia.StyledProperty<Avalonia.Media.IBrush?> AtomUI.Desktop.Controls.SelectableTextBlock.SelectionForegroundBrushProperty
Avalonia.StyledProperty<int> AtomUI.Desktop.Controls.SelectableTextBlock.SelectionStartProperty
System.Collections.Generic.IReadOnlyList<bool>? AtomUI.Desktop.Controls.Slider.DisabledHandles.get
void AtomUI.Desktop.Controls.Slider.DisabledHandles.set
Avalonia.StyledProperty<System.Collections.Generic.IReadOnlyList<bool>?> AtomUI.Desktop.Controls.Slider.DisabledHandlesProperty
bool AtomUI.Desktop.Controls.Slider.IsDraggableTrack.get
void AtomUI.Desktop.Controls.Slider.IsDraggableTrack.set
Avalonia.StyledProperty<bool> AtomUI.Desktop.Controls.Slider.IsDraggableTrackProperty
Avalonia.StyledProperty<bool> AtomUI.Desktop.Controls.Slider.IsIncludedProperty
bool AtomUI.Desktop.Controls.Slider.IsInteractionEffectEnabled.get
void AtomUI.Desktop.Controls.Slider.IsInteractionEffectEnabled.set
Avalonia.StyledProperty<bool> AtomUI.Desktop.Controls.Slider.IsInteractionEffectEnabledProperty
Avalonia.StyledProperty<bool> AtomUI.Desktop.Controls.Slider.IsRangeModeProperty
Avalonia.StyledProperty<bool> AtomUI.Desktop.Controls.Slider.IsSnapToTickEnabledProperty
Avalonia.StyledProperty<System.Collections.Generic.List<AtomUI.Desktop.Controls.SliderMark>?> AtomUI.Desktop.Controls.Slider.MarksProperty
void AtomUI.Desktop.Controls.Slider.OnThumbDragCompleted(Avalonia.Input.VectorEventArgs)
void AtomUI.Desktop.Controls.Slider.OnThumbDragStarted(Avalonia.Input.VectorEventArgs)
Avalonia.StyledProperty<System.Collections.Generic.IReadOnlyList<double>?> AtomUI.Desktop.Controls.Slider.RangeValuesProperty
Avalonia.StyledProperty<double> AtomUI.Desktop.Controls.Slider.TickFrequencyProperty
Avalonia.Media.IBrush? AtomUI.Desktop.Controls.Slider.TrackBarBrush.get
void AtomUI.Desktop.Controls.Slider.TrackBarBrush.set
Avalonia.StyledProperty<Avalonia.Media.IBrush?> AtomUI.Desktop.Controls.Slider.TrackBarBrushProperty
Avalonia.Media.IBrush? AtomUI.Desktop.Controls.Slider.TracksBrush.get
void AtomUI.Desktop.Controls.Slider.TracksBrush.set
Avalonia.StyledProperty<Avalonia.Media.IBrush?> AtomUI.Desktop.Controls.Slider.TracksBrushProperty
Avalonia.Interactivity.RoutedEvent<Avalonia.Input.VectorEventArgs> AtomUI.Desktop.Controls.SliderThumb.DragCompletedEvent
Avalonia.Interactivity.RoutedEvent<Avalonia.Input.VectorEventArgs> AtomUI.Desktop.Controls.SliderThumb.DragDeltaEvent
Avalonia.Interactivity.RoutedEvent<Avalonia.Input.VectorEventArgs> AtomUI.Desktop.Controls.SliderThumb.DragStartedEvent
bool AtomUI.Desktop.Controls.SliderTrack.DeferThumbDrag.get
void AtomUI.Desktop.Controls.SliderTrack.DeferThumbDrag.set
Avalonia.StyledProperty<bool> AtomUI.Desktop.Controls.SliderTrack.DeferThumbDragProperty
System.Collections.Generic.IReadOnlyList<bool>? AtomUI.Desktop.Controls.SliderTrack.DisabledHandles.get
void AtomUI.Desktop.Controls.SliderTrack.DisabledHandles.set
Avalonia.StyledProperty<System.Collections.Generic.IReadOnlyList<bool>?> AtomUI.Desktop.Controls.SliderTrack.DisabledHandlesProperty
bool AtomUI.Desktop.Controls.SliderTrack.IgnoreThumbDrag.get
void AtomUI.Desktop.Controls.SliderTrack.IgnoreThumbDrag.set
Avalonia.StyledProperty<bool> AtomUI.Desktop.Controls.SliderTrack.IgnoreThumbDragProperty
bool AtomUI.Desktop.Controls.SliderTrack.IsDraggableTrack.get
void AtomUI.Desktop.Controls.SliderTrack.IsDraggableTrack.set
Avalonia.StyledProperty<bool> AtomUI.Desktop.Controls.SliderTrack.IsDraggableTrackProperty
Avalonia.Media.IBrush? AtomUI.Desktop.Controls.SliderTrack.TrackBarBrush.get
void AtomUI.Desktop.Controls.SliderTrack.TrackBarBrush.set
Avalonia.StyledProperty<Avalonia.Media.IBrush?> AtomUI.Desktop.Controls.SliderTrack.TrackBarBrushProperty
Avalonia.Media.IBrush? AtomUI.Desktop.Controls.SliderTrack.TrackGrooveBrush.get
void AtomUI.Desktop.Controls.SliderTrack.TrackGrooveBrush.set
Avalonia.StyledProperty<Avalonia.Media.IBrush?> AtomUI.Desktop.Controls.SliderTrack.TrackGrooveBrushProperty
Avalonia.Media.IBrush? AtomUI.Desktop.Controls.SliderTrack.TracksBrush.get
void AtomUI.Desktop.Controls.SliderTrack.TracksBrush.set
Avalonia.StyledProperty<Avalonia.Media.IBrush?> AtomUI.Desktop.Controls.SliderTrack.TracksBrushProperty
AtomUI.Desktop.Controls.ButtonType AtomUI.Desktop.Controls.SplitButton.EffectiveButtonType.get
Avalonia.DirectProperty<AtomUI.Desktop.Controls.SplitButton, AtomUI.Desktop.Controls.ButtonType> AtomUI.Desktop.Controls.SplitButton.EffectiveButtonTypeProperty
bool AtomUI.Desktop.Controls.SplitButton.IsInteractionEffectEnabled.get
void AtomUI.Desktop.Controls.SplitButton.IsInteractionEffectEnabled.set
Avalonia.StyledProperty<bool> AtomUI.Desktop.Controls.SplitButton.IsInteractionEffectEnabledProperty
bool AtomUI.Desktop.Controls.SplitButton.IsPrimaryButtonType.get
void AtomUI.Desktop.Controls.SplitButton.IsPrimaryButtonType.set
Avalonia.StyledProperty<bool> AtomUI.Desktop.Controls.SplitButton.IsPrimaryButtonTypeProperty
bool AtomUI.Desktop.Controls.SplitButton.ShouldUseOverlayPopup.get
void AtomUI.Desktop.Controls.SplitButton.ShouldUseOverlayPopup.set
Avalonia.StyledProperty<bool> AtomUI.Desktop.Controls.SplitButton.ShouldUseOverlayPopupProperty
System.Func<AtomUI.Desktop.Controls.Statistic, object?, string?>? AtomUI.Desktop.Controls.Statistic.Formatter.get
Avalonia.StyledProperty<int> AtomUI.Desktop.Controls.Steps.CurrentProperty
Avalonia.StyledProperty<int> AtomUI.Desktop.Controls.Steps.InitialProperty
Avalonia.StyledProperty<Avalonia.Layout.Orientation> AtomUI.Desktop.Controls.Steps.OrientationProperty
Avalonia.StyledProperty<AtomUI.Desktop.Controls.StepsStatus> AtomUI.Desktop.Controls.Steps.StatusProperty
Avalonia.StyledProperty<Avalonia.Controls.PathIcon?> AtomUI.Desktop.Controls.StepsItem.IconProperty
Avalonia.StyledProperty<AtomUI.Desktop.Controls.StepsStatus?> AtomUI.Desktop.Controls.StepsItem.StatusProperty
Avalonia.StyledProperty<object?> AtomUI.Desktop.Controls.StepsItem.SubHeaderProperty
Avalonia.StyledProperty<Avalonia.Controls.Templates.IDataTemplate?> AtomUI.Desktop.Controls.StepsItem.SubHeaderTemplateProperty
AtomUI.SizeType AtomUI.Desktop.Controls.TabStripItem.SizeType.get
void AtomUI.Desktop.Controls.TabStripItem.SizeType.set
int AtomUI.Desktop.Controls.TextArea.Lines.get
void AtomUI.Desktop.Controls.TextArea.Lines.set
Avalonia.StyledProperty<int> AtomUI.Desktop.Controls.TextArea.LinesProperty
AtomUI.Controls.Converters.ButtonIconVisibleConverter AtomUI.Desktop.Controls.Themes.ButtonTheme.IconVisibleConverter
System.TimeSpan? AtomUI.Desktop.Controls.TimePicker.DefaultTime.get
Avalonia.StyledProperty<System.TimeSpan?> AtomUI.Desktop.Controls.TimePicker.DefaultTimeProperty
bool AtomUI.Desktop.Controls.TimePicker.IsChangeOnScroll.get
void AtomUI.Desktop.Controls.TimePicker.IsChangeOnScroll.set
Avalonia.StyledProperty<bool> AtomUI.Desktop.Controls.TimePicker.IsChangeOnScrollProperty
bool AtomUI.Desktop.Controls.TimePicker.IsNeedConfirm.get
void AtomUI.Desktop.Controls.TimePicker.IsNeedConfirm.set
Avalonia.StyledProperty<bool> AtomUI.Desktop.Controls.TimePicker.IsNeedConfirmProperty
System.TimeSpan? AtomUI.Desktop.Controls.TimePicker.PickerDisplayTime.get
Avalonia.StyledProperty<System.TimeSpan?> AtomUI.Desktop.Controls.TimePicker.PickerDisplayTimeProperty
System.TimeSpan? AtomUI.Desktop.Controls.TimePicker.SelectedTime.get
Avalonia.StyledProperty<System.TimeSpan?> AtomUI.Desktop.Controls.TimePicker.SelectedTimeProperty
System.Func<System.TimeSpan, string>? AtomUI.Desktop.Controls.TimerStatistic.Formatter
System.TimeSpan AtomUI.Desktop.Controls.TimerStatistic.RefreshDuration.get
void AtomUI.Desktop.Controls.TimerStatistic.RefreshDuration.set
Avalonia.StyledProperty<System.TimeSpan> AtomUI.Desktop.Controls.TimerStatistic.RefreshDurationProperty
bool AtomUI.Desktop.Controls.ToolTip.GetServiceEnabled(Avalonia.Controls.Control)
bool AtomUI.Desktop.Controls.ToolTip.GetShowOnDisabled(Avalonia.Controls.Control)
Avalonia.AttachedProperty<bool> AtomUI.Desktop.Controls.ToolTip.ServiceEnabledProperty
void AtomUI.Desktop.Controls.ToolTip.SetPresetColor(Avalonia.Controls.Control, AtomUI.Theme.Derivation.PresetColorType)
void AtomUI.Desktop.Controls.ToolTip.SetServiceEnabled(Avalonia.Controls.Control, bool)
void AtomUI.Desktop.Controls.ToolTip.SetShowOnDisabled(Avalonia.Controls.Control, bool)
Avalonia.AttachedProperty<bool> AtomUI.Desktop.Controls.ToolTip.ShowOnDisabledProperty
Avalonia.Media.Color AtomUI.Desktop.Controls.TopNavToken.HorizontalActiveBarColor.get
void AtomUI.Desktop.Controls.TopNavToken.HorizontalActiveBarColor.set
Avalonia.CornerRadius AtomUI.Desktop.Controls.TopNavToken.HorizontalItemBorderRadius.get
void AtomUI.Desktop.Controls.TopNavToken.HorizontalItemBorderRadius.set
Avalonia.Media.Color AtomUI.Desktop.Controls.TopNavToken.HorizontalItemHoverBg.get
void AtomUI.Desktop.Controls.TopNavToken.HorizontalItemHoverBg.set
Avalonia.Media.Color AtomUI.Desktop.Controls.TopNavToken.HorizontalItemHoverColor.get
void AtomUI.Desktop.Controls.TopNavToken.HorizontalItemHoverColor.set
Avalonia.Thickness AtomUI.Desktop.Controls.TopNavToken.HorizontalItemMargin.get
void AtomUI.Desktop.Controls.TopNavToken.HorizontalItemMargin.set
Avalonia.Media.Color AtomUI.Desktop.Controls.TopNavToken.HorizontalItemSelectedBg.get
void AtomUI.Desktop.Controls.TopNavToken.HorizontalItemSelectedBg.set
Avalonia.Media.Color AtomUI.Desktop.Controls.TopNavToken.HorizontalItemSelectedColor.get
void AtomUI.Desktop.Controls.TopNavToken.HorizontalItemSelectedColor.set
double AtomUI.Desktop.Controls.TopNavToken.HorizontalLineHeight.get
void AtomUI.Desktop.Controls.TopNavToken.HorizontalLineHeight.set
double AtomUI.Desktop.Controls.TopNavToken.MenuHorizontalHeight.get
void AtomUI.Desktop.Controls.TopNavToken.MenuHorizontalHeight.set
AtomUI.Controls.IIconTemplate? AtomUI.Desktop.Controls.Tour.CloseIcon.get
void AtomUI.Desktop.Controls.Tour.CloseIcon.set
Avalonia.StyledProperty<AtomUI.Controls.IIconTemplate?> AtomUI.Desktop.Controls.Tour.CloseIconProperty
Avalonia.DirectProperty<AtomUI.Desktop.Controls.Tour, int> AtomUI.Desktop.Controls.Tour.CurrentIndexProperty
AtomUI.Collections.ItemCollection AtomUI.Desktop.Controls.Tour.CustomActions.get
double AtomUI.Desktop.Controls.Tour.GapOffsetX.get
void AtomUI.Desktop.Controls.Tour.GapOffsetX.set
Avalonia.StyledProperty<double> AtomUI.Desktop.Controls.Tour.GapOffsetXProperty
double AtomUI.Desktop.Controls.Tour.GapOffsetY.get
void AtomUI.Desktop.Controls.Tour.GapOffsetY.set
Avalonia.StyledProperty<double> AtomUI.Desktop.Controls.Tour.GapOffsetYProperty
double AtomUI.Desktop.Controls.Tour.GapRadius.get
Avalonia.StyledProperty<double> AtomUI.Desktop.Controls.Tour.GapRadiusProperty
bool AtomUI.Desktop.Controls.Tour.IsDisabledInteraction.get
void AtomUI.Desktop.Controls.Tour.IsDisabledInteraction.set
Avalonia.StyledProperty<bool> AtomUI.Desktop.Controls.Tour.IsDisabledInteractionProperty
bool AtomUI.Desktop.Controls.Tour.IsScrollIntoView.get
void AtomUI.Desktop.Controls.Tour.IsScrollIntoView.set
Avalonia.StyledProperty<bool> AtomUI.Desktop.Controls.Tour.IsScrollIntoViewProperty
bool AtomUI.Desktop.Controls.Tour.IsShowMask.get
void AtomUI.Desktop.Controls.Tour.IsShowMask.set
Avalonia.StyledProperty<bool> AtomUI.Desktop.Controls.Tour.IsShowMaskProperty
Avalonia.Controls.Templates.IDataTemplate? AtomUI.Desktop.Controls.Tour.ItemTemplate.get
void AtomUI.Desktop.Controls.Tour.ItemTemplate.set
Avalonia.StyledProperty<Avalonia.Controls.Templates.IDataTemplate?> AtomUI.Desktop.Controls.Tour.ItemTemplateProperty
AtomUI.Collections.ItemCollection AtomUI.Desktop.Controls.Tour.Steps.get
Avalonia.Controls.PathIcon? AtomUI.Desktop.Controls.TourStep.CloseIcon.get
void AtomUI.Desktop.Controls.TourStep.CloseIcon.set
Avalonia.StyledProperty<Avalonia.Controls.PathIcon?> AtomUI.Desktop.Controls.TourStep.CloseIconProperty
bool? AtomUI.Desktop.Controls.TourStep.IsScrollIntoView.get
void AtomUI.Desktop.Controls.TourStep.IsScrollIntoView.set
Avalonia.StyledProperty<bool?> AtomUI.Desktop.Controls.TourStep.IsScrollIntoViewProperty
bool? AtomUI.Desktop.Controls.TourStep.IsShowMask.get
void AtomUI.Desktop.Controls.TourStep.IsShowMask.set
Avalonia.StyledProperty<bool?> AtomUI.Desktop.Controls.TourStep.IsShowMaskProperty
Avalonia.Controls.PathIcon? AtomUI.Desktop.Controls.TourStepOption.CloseIcon.get
void AtomUI.Desktop.Controls.TourStepOption.CloseIcon.set
bool? AtomUI.Desktop.Controls.TourStepOption.IsScrollIntoView.get
void AtomUI.Desktop.Controls.TourStepOption.IsScrollIntoView.set
bool? AtomUI.Desktop.Controls.TourStepOption.IsShowMask.get
void AtomUI.Desktop.Controls.TourStepOption.IsShowMask.set
bool AtomUI.Desktop.Controls.TransferListView.IsSupportPagination.get
System.Collections.Generic.IList<AtomUI.Controls.EntityKey>? AtomUI.Desktop.Controls.TransferSelectionChangedEventArgs.SourceSelectedKeys.get
System.Collections.Generic.IList<AtomUI.Controls.EntityKey>? AtomUI.Desktop.Controls.TransferSelectionChangedEventArgs.TargetSelectedKeys.get
AtomUI.Desktop.Controls.TransferSelectionChangedEventArgs.TransferSelectionChangedEventArgs(System.Collections.Generic.IList<AtomUI.Controls.EntityKey>?, System.Collections.Generic.IList<AtomUI.Controls.EntityKey>?)
bool AtomUI.Desktop.Controls.TransferTreeView.IsSupportPagination.get
void AtomUI.Desktop.Controls.TransferTreeView.ItemsRemoved.add
void AtomUI.Desktop.Controls.TransferTreeView.ItemsRemoved.remove
AtomUI.Desktop.Controls.TreeItemNode AtomUI.Desktop.Controls.TreeItemNode.<Clone>$()
System.Type AtomUI.Desktop.Controls.TreeItemNode.EqualityContract.get
bool AtomUI.Desktop.Controls.TreeItemNode.PrintMembers(System.Text.StringBuilder)
AtomUI.Desktop.Controls.TreeItemNode.TreeItemNode(AtomUI.Desktop.Controls.TreeItemNode)
void AtomUI.Desktop.Controls.TreeItemNode.UpdateParentNode(AtomUI.Desktop.Controls.ITreeItemNode?)
bool AtomUI.Desktop.Controls.TreeSelect.IsShowTreeLine.get
void AtomUI.Desktop.Controls.TreeSelect.IsShowTreeLine.set
Avalonia.StyledProperty<bool> AtomUI.Desktop.Controls.TreeSelect.IsShowTreeLineProperty
System.Collections.Generic.IList<AtomUI.Controls.Primitives.TreeNodePath>? AtomUI.Desktop.Controls.TreeSelect.TreeDefaultExpandedPaths.get
void AtomUI.Desktop.Controls.TreeSelect.TreeDefaultExpandedPaths.set
Avalonia.DirectProperty<AtomUI.Desktop.Controls.TreeSelect, System.Collections.Generic.IList<AtomUI.Controls.Primitives.TreeNodePath>?> AtomUI.Desktop.Controls.TreeSelect.TreeDefaultExpandedPathsProperty
void AtomUI.Desktop.Controls.TreeView.CheckedSubTree(AtomUI.Desktop.Controls.TreeViewItem)
System.Collections.Generic.ISet<object> AtomUI.Desktop.Controls.TreeView.DoUnCheckedSubTree(AtomUI.Desktop.Controls.TreeViewItem)
void AtomUI.Desktop.Controls.TreeView.UnCheckedSubTree(AtomUI.Desktop.Controls.TreeViewItem)
System.Threading.Tasks.Task AtomUI.Desktop.Controls.Upload.AddFilesAsync(System.Collections.Generic.IEnumerable<AtomUI.Controls.UploadFileInfo>, System.Threading.CancellationToken)
bool AtomUI.Desktop.Controls.Upload.AutoUpload.get
void AtomUI.Desktop.Controls.Upload.AutoUpload.set
Avalonia.StyledProperty<bool> AtomUI.Desktop.Controls.Upload.AutoUploadProperty
void AtomUI.Desktop.Controls.Upload.BatchCompleted.add
void AtomUI.Desktop.Controls.Upload.BatchCompleted.remove
System.Threading.Tasks.Task AtomUI.Desktop.Controls.Upload.UploadAsync(AtomUI.Controls.UploadFile, System.Threading.CancellationToken)
System.Threading.Tasks.Task AtomUI.Desktop.Controls.Upload.UploadAsync(System.Threading.CancellationToken)
object? AtomUI.Desktop.Controls.Window.ContentFrameLayerTemplate.get
object? AtomUI.Desktop.Controls.Window.TitleBarFrameLayerTemplate.get
object? AtomUI.Desktop.Controls.Window.WindowFrameLayerTemplate.get
bool AtomUI.Desktop.Controls.WindowMessageManager.IsPauseOnHover.get
void AtomUI.Desktop.Controls.WindowMessageManager.IsPauseOnHover.set
Avalonia.StyledProperty<bool> AtomUI.Desktop.Controls.WindowMessageManager.IsPauseOnHoverProperty
bool AtomUI.Desktop.Controls.WindowNotificationManager.IsPauseOnHover.get
void AtomUI.Desktop.Controls.WindowNotificationManager.IsPauseOnHover.set
Avalonia.StyledProperty<bool> AtomUI.Desktop.Controls.WindowNotificationManager.IsPauseOnHoverProperty
Avalonia.Controls.ResourceDictionary CompiledAvaloniaXaml.!AvaloniaResources.Build:/AtomUI.Generated/GeneratedThemeAssetResource_8C57ABA42F1F30D1_Deferred.axaml(System.IServiceProvider)
Avalonia.Controls.ResourceDictionary CompiledAvaloniaXaml.!AvaloniaResources.Build:/ButtonSpinner/Themes/SizeTypeAwareIconPresenter.axaml(System.IServiceProvider)
Avalonia.Controls.ResourceDictionary CompiledAvaloniaXaml.!AvaloniaResources.Build:/Primitives/IndicatorScrollViewer/Themes/IndicatorScrollBarTheme.axaml(System.IServiceProvider)
Avalonia.Controls.ResourceDictionary CompiledAvaloniaXaml.!AvaloniaResources.Build:/Primitives/IndicatorScrollViewer/Themes/IndicatorScrollBarThumbTheme.axaml(System.IServiceProvider)
Avalonia.Controls.ResourceDictionary CompiledAvaloniaXaml.!AvaloniaResources.Build:/Primitives/IndicatorScrollViewer/Themes/IndicatorScrollViewerTheme.axaml(System.IServiceProvider)
void CompiledAvaloniaXaml.!AvaloniaResources.Populate:/AtomUI.Generated/GeneratedThemeAssetResource_8C57ABA42F1F30D1_Deferred.axaml(System.IServiceProvider, Avalonia.Controls.ResourceDictionary)
void CompiledAvaloniaXaml.!AvaloniaResources.Populate:/ButtonSpinner/Themes/SizeTypeAwareIconPresenter.axaml(System.IServiceProvider, Avalonia.Controls.ResourceDictionary)
void CompiledAvaloniaXaml.!AvaloniaResources.Populate:/Primitives/IndicatorScrollViewer/Themes/IndicatorScrollBarTheme.axaml(System.IServiceProvider, Avalonia.Controls.ResourceDictionary)
void CompiledAvaloniaXaml.!AvaloniaResources.Populate:/Primitives/IndicatorScrollViewer/Themes/IndicatorScrollBarThumbTheme.axaml(System.IServiceProvider, Avalonia.Controls.ResourceDictionary)
void CompiledAvaloniaXaml.!AvaloniaResources.Populate:/Primitives/IndicatorScrollViewer/Themes/IndicatorScrollViewerTheme.axaml(System.IServiceProvider, Avalonia.Controls.ResourceDictionary)
System.Collections.Generic.List<(int, int)> AtomUI.Desktop.Controls.HighlightableTextBlock.CalculateHighlightRanges(string, string, int)
```
