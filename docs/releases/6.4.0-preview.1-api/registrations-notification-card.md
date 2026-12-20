# Registrations · 属性与事件注册 · NotificationCard – SliderThumb

[API index · 变更索引](overview.md)

`-` 6.3.5 · `+` 6.4.0-preview.1

## `AtomUI.Desktop.Controls.NotificationCard`

```diff
+ IsCloseRequestedProperty = AvaloniaProperty.Register<NotificationCard, bool>(nameof(IsCloseRequested))
- IsClosedProperty = AvaloniaProperty.Register<NotificationCard, bool>(nameof(IsClosed))
+ IsClosedProperty = AvaloniaProperty.RegisterDirect<NotificationCard, bool>(nameof(IsClosed), o => o.IsClosed)
+ IsProgressBarEnabledProperty = AvaloniaProperty.Register<NotificationCard, bool>(nameof(IsProgressBarEnabled))
- IsShowProgressProperty = AvaloniaProperty.Register<NotificationCard, bool>(nameof(IsShowProgress))
```

## `AtomUI.Desktop.Controls.NumericUpDown`

```diff
+ ClearIconTemplateProperty = AvaloniaProperty.Register<NumericUpDown, IIconTemplate?>(nameof(ClearIconTemplate))
- InnerLeftContentTemplateProperty = AvaloniaProperty.Register<NumericUpDown, IDataTemplate?>(nameof(InnerLeftContentTemplate))
+ InnerLeftContentTemplateProperty = AddOnDecoratedBox.InnerLeftContentTemplateProperty.AddOwner<NumericUpDown>()
- InnerRightContentTemplateProperty = AvaloniaProperty.Register<NumericUpDown, IDataTemplate?>(nameof(InnerRightContentTemplate))
+ InnerRightContentTemplateProperty = AddOnDecoratedBox.InnerRightContentTemplateProperty.AddOwner<NumericUpDown>()
- IsAllowClearProperty = TextBox.IsAllowClearProperty.AddOwner<NumericUpDown>()
+ IsClearButtonEnabledProperty = TextBox.IsClearButtonEnabledProperty.AddOwner<NumericUpDown>()
+ IsCustomFontSizeProperty = AbstractTextInput.IsCustomFontSizeProperty.AddOwner<NumericUpDown>()
- IsStringModeProperty = AbstractNumericUpDown.IsStringModeProperty.AddOwner<NumericUpDown>()
- StatusProperty = AbstractNumericUpDown.StatusProperty.AddOwner<NumericUpDown>()
- StringValueProperty = AbstractNumericUpDown.StringValueProperty.AddOwner<NumericUpDown>()
```

## `AtomUI.Desktop.Controls.OtpLineEdit`

```diff
+ CellTemplateProperty = AvaloniaProperty.Register<OtpLineEdit, IDataTemplate?>(nameof(CellTemplate))
- FormatterProperty = AbstractOtpInput.FormatterProperty.AddOwner<OtpLineEdit>()
- InputModeProperty = AbstractOtpInput.InputModeProperty.AddOwner<OtpLineEdit>()
- IsAllowClearProperty = AvaloniaProperty.Register<OtpLineEdit, bool>(nameof(IsAllowClear))
+ IsClearButtonEnabledProperty = AvaloniaProperty.Register<OtpLineEdit, bool>(nameof(IsClearButtonEnabled))
- IsMaskedProperty = AbstractOtpInput.IsMaskedProperty.AddOwner<OtpLineEdit>()
- IsReadOnlyProperty = AbstractOtpInput.IsReadOnlyProperty.AddOwner<OtpLineEdit>()
- LengthProperty = AbstractOtpInput.LengthProperty.AddOwner<OtpLineEdit>()
- MaskCharProperty = AbstractOtpInput.MaskCharProperty.AddOwner<OtpLineEdit>()
- StatusProperty = AbstractOtpInput.StatusProperty.AddOwner<OtpLineEdit>()
- TextProperty = AbstractOtpInput.TextProperty.AddOwner<OtpLineEdit>()
```

## `AtomUI.Desktop.Controls.OverflowTip`

```diff
- ShowDelayProperty = AvaloniaProperty.RegisterAttached<OverflowTip, Control, int>("ShowDelay", 1200)
+ ShowDelayProperty = AvaloniaProperty.RegisterAttached<OverflowTip, Control, int>("ShowDelay", 1200, validate: static delay => delay >= 0)
```

## `AtomUI.Desktop.Controls.Pagination`

```diff
- IsShowTotalInfoProperty = AvaloniaProperty.Register<Pagination, bool>(nameof(IsShowTotalInfo))
+ IsTotalInfoVisibleProperty = AvaloniaProperty.Register<Pagination, bool>(nameof(IsTotalInfoVisible))
+ PageTextProperty = AvaloniaProperty.Register<Pagination, string?>(nameof(PageText))
+ TotalInfoFormatProperty = AvaloniaProperty.Register<Pagination, string?>(nameof(TotalInfoFormat))
- TotalInfoTemplateProperty = AvaloniaProperty.Register<Pagination, string?>(nameof(TotalInfoTemplate))
+ TotalInfoTextProperty = AvaloniaProperty.RegisterDirect<Pagination, string?>(nameof(TotalInfoText), pager => pager.TotalInfoText)
```

## `AtomUI.Desktop.Controls.Popup`

```diff
+ AvaloniaPopup.PlacementProperty.OverrideMetadata<Popup>(new StyledPropertyMetadata<PlacementMode>(coerce: static (owner, _) => ((Popup)owner).HostPlacement))
+ CustomPopupPlacementCallbackProperty.OverrideMetadata<Popup>(new StyledPropertyMetadata<CustomPopupPlacementCallback?>(coerce: static (owner, value) => owner switch { Popup { IsEnhancedPlacementEnabled: true } popup => popup.HandleCustomPlacement, Popup { IsNativeOverlayPlacementEnabled: true } popup => popup.HandleNativeOverlayPlacement, _ => value }))
- IsInteractionEffectEnabledProperty = InteractionEffectAwareControlProperty.IsInteractionEffectEnabledProperty.AddOwner<Popup>()
+ IsVisualFeedbackEnabledProperty = InteractionEffectAwareControlProperty.IsVisualFeedbackEnabledProperty.AddOwner<Popup>()
+ PlacementProperty = AvaloniaProperty.Register<Popup, PlacementMode>(nameof(Placement), PlacementMode.Bottom)
+ PlacementStrategyProperty = AvaloniaProperty.Register<Popup, PopupPlacementStrategy>(nameof(PlacementStrategy), PopupPlacementStrategy.Enhanced, validate: static strategy => Enum.IsDefined(strategy))
- RequestedPlacementProperty = AvaloniaProperty.Register<Popup, PlacementMode?>(nameof(RequestedPlacement))
```

## `AtomUI.Desktop.Controls.PopupConfirm`

```diff
- CancelTextProperty = AvaloniaProperty.Register<PopupConfirm, string>(nameof(CancelText))
+ CancelTextProperty = AvaloniaProperty.Register<PopupConfirm, string?>(nameof(CancelText), coerce: static (owner, value) => string.IsNullOrWhiteSpace(value) ? ((PopupConfirm)owner).DefaultCancelText : value)
- ConfirmContentProperty = AvaloniaProperty.Register<PopupConfirm, object?>(nameof(ConfirmContent))
- ConfirmContentTemplateProperty = AvaloniaProperty.Register<PopupConfirm, IDataTemplate?>(nameof(ConfirmContentTemplate))
+ DescriptionProperty = AvaloniaProperty.Register<PopupConfirm, object?>(nameof(Description))
+ DescriptionTemplateProperty = AvaloniaProperty.Register<PopupConfirm, IDataTemplate?>(nameof(DescriptionTemplate))
+ IsCancelButtonVisibleProperty = AvaloniaProperty.Register<PopupConfirm, bool>(nameof(IsCancelButtonVisible), true)
- IsShowCancelButtonProperty = AvaloniaProperty.Register<PopupConfirm, bool>(nameof(IsShowCancelButton), true)
- OkTextProperty = AvaloniaProperty.Register<PopupConfirm, string>(nameof(OkText))
+ OkTextProperty = AvaloniaProperty.Register<PopupConfirm, string?>(nameof(OkText), coerce: static (owner, value) => string.IsNullOrWhiteSpace(value) ? ((PopupConfirm)owner).DefaultOkText : value)
- TitleProperty = AvaloniaProperty.Register<PopupConfirm, string>(nameof(Title))
+ TitleProperty = AvaloniaProperty.Register<PopupConfirm, object?>(nameof(Title))
+ TitleTemplateProperty = AvaloniaProperty.Register<PopupConfirm, IDataTemplate?>(nameof(TitleTemplate))
```

## `AtomUI.Controls.RadioButtonOption`

```diff
- IsChecked = false
```

## `AtomUI.Desktop.Controls.RangeDatePicker`

```diff
+ DefaultEndDateTimeProperty = AvaloniaProperty.Register<RangeDatePicker, DateTime?>(nameof(DefaultEndDateTime))
+ DefaultRangeProperty = AvaloniaProperty.Register<RangeDatePicker, DateTimeRange?>(nameof(DefaultRange), coerce: static (_, value) => value is { Start: null, End: null } ? null : value)
+ DefaultStartDateTimeProperty = AvaloniaProperty.Register<RangeDatePicker, DateTime?>(nameof(DefaultStartDateTime))
+ EndDateTimeProperty = AvaloniaProperty.Register<RangeDatePicker, DateTime?>(nameof(EndDateTime), defaultBindingMode: BindingMode.TwoWay, enableDataValidation: true)
- IsNeedConfirmProperty = AvaloniaProperty.Register<RangeDatePicker, bool>(nameof(IsNeedConfirm))
+ IsNeedConfirmProperty = DatePicker.IsNeedConfirmProperty.AddOwner<RangeDatePicker>()
- RangeEndSelectedDateProperty = AvaloniaProperty.Register<RangeDatePicker, DateTime?>(nameof(RangeEndSelectedDate), defaultBindingMode: BindingMode.TwoWay, enableDataValidation: true)
- RangeStartSelectedDateProperty = AvaloniaProperty.Register<RangeDatePicker, DateTime?>(nameof(RangeStartSelectedDate), defaultBindingMode: BindingMode.TwoWay, enableDataValidation: true)
+ SelectedRangeProperty = AvaloniaProperty.Register<RangeDatePicker, DateTimeRange?>(nameof(SelectedRange), defaultBindingMode: BindingMode.TwoWay, enableDataValidation: true, coerce: static (_, value) => value is { Start: null, End: null } ? null : value)
+ StartDateTimeProperty = AvaloniaProperty.Register<RangeDatePicker, DateTime?>(nameof(StartDateTime), defaultBindingMode: BindingMode.TwoWay, enableDataValidation: true)
```

## `AtomUI.Desktop.Controls.RangeDateViewer`

```diff
+ IsHeaderVisibleProperty = DateViewer.IsHeaderVisibleProperty.AddOwner<RangeDateViewer>()
+ IsWeekNumberColumnVisibleProperty = DateViewer.IsWeekNumberColumnVisibleProperty.AddOwner<RangeDateViewer>()
- ShowHeaderProperty = DateViewer.ShowHeaderProperty.AddOwner<RangeDateViewer>()
- ShowWeekProperty = DateViewer.ShowWeekProperty.AddOwner<RangeDateViewer>()
- ValueProperty = AvaloniaProperty.Register<RangeDateViewer, DateViewerRange?>(nameof(Value), defaultBindingMode: BindingMode.TwoWay, enableDataValidation: true)
+ ValueProperty = AvaloniaProperty.Register<RangeDateViewer, DateTimeRange?>(nameof(Value), defaultBindingMode: BindingMode.TwoWay, enableDataValidation: true)
```

## `AtomUI.Desktop.Controls.RangeTimePicker`

```diff
- ClockIdentifierProperty = AvaloniaProperty.Register<RangeTimePicker, ClockIdentifierType>(nameof(ClockIdentifier), ClockIdentifierType.HourClock24)
+ ClockIdentifierProperty = TimePicker.ClockIdentifierProperty.AddOwner<RangeTimePicker>()
+ DefaultEndTimeProperty = AvaloniaProperty.Register<RangeTimePicker, TimeOnly?>(nameof(DefaultEndTime))
+ DefaultRangeProperty = AvaloniaProperty.Register<RangeTimePicker, TimeRange?>(nameof(DefaultRange))
+ DefaultStartTimeProperty = AvaloniaProperty.Register<RangeTimePicker, TimeOnly?>(nameof(DefaultStartTime))
+ EndTimeProperty = AvaloniaProperty.Register<RangeTimePicker, TimeOnly?>(nameof(EndTime), defaultBindingMode: BindingMode.TwoWay, enableDataValidation: true)
+ FormatProperty = TimePicker.FormatProperty.AddOwner<RangeTimePicker>()
+ HourIncrementProperty = TimePicker.HourIncrementProperty.AddOwner<RangeTimePicker>()
+ IsAllowOvernightProperty = TimePicker.IsAllowOvernightProperty.AddOwner<RangeTimePicker>()
- IsChangeOnScrollProperty = TimePicker.IsChangeOnScrollProperty.AddOwner<RangeTimePicker>()
+ IsConfirmationRequiredProperty = TimePicker.IsConfirmationRequiredProperty.AddOwner<RangeTimePicker>()
- IsNeedConfirmProperty = AvaloniaProperty.Register<RangeTimePicker, bool>(nameof(IsNeedConfirm), true)
+ IsScrollSelectionEnabledProperty = TimePicker.IsScrollSelectionEnabledProperty.AddOwner<RangeTimePicker>()
- IsShowNowProperty = AvaloniaProperty.Register<RangeTimePicker, bool>(nameof(IsShowNow), true)
+ IsShowNowProperty = TimePicker.IsShowNowProperty.AddOwner<RangeTimePicker>()
+ IsShowSecondsProperty = TimePicker.IsShowSecondsProperty.AddOwner<RangeTimePicker>()
+ IsStrictStepEnabledProperty = TimePicker.IsStrictStepEnabledProperty.AddOwner<RangeTimePicker>()
+ MaxTimeProperty = TimePicker.MaxTimeProperty.AddOwner<RangeTimePicker>()
+ MinTimeProperty = TimePicker.MinTimeProperty.AddOwner<RangeTimePicker>()
- MinuteIncrementProperty = AvaloniaProperty.Register<RangeTimePicker, int>(nameof(MinuteIncrement), 1, coerce: CoerceMinuteIncrement)
+ MinuteIncrementProperty = TimePicker.MinuteIncrementProperty.AddOwner<RangeTimePicker>()
+ PickerDisplayTimeProperty = TimePicker.PickerDisplayTimeProperty.AddOwner<RangeTimePicker>()
- RangeEndDefaultTimeProperty = AvaloniaProperty.Register<RangeTimePicker, TimeSpan?>(nameof(RangeEndDefaultTime), enableDataValidation: true)
- RangeEndSelectedTimeProperty = AvaloniaProperty.Register<RangeTimePicker, TimeSpan?>(nameof(RangeEndSelectedTime), defaultBindingMode: BindingMode.TwoWay, enableDataValidation: true)
- RangeStartDefaultTimeProperty = AvaloniaProperty.Register<RangeTimePicker, TimeSpan?>(nameof(RangeStartDefaultTime), enableDataValidation: true)
- RangeStartSelectedTimeProperty = AvaloniaProperty.Register<RangeTimePicker, TimeSpan?>(nameof(RangeStartSelectedTime), defaultBindingMode: BindingMode.TwoWay, enableDataValidation: true)
- SecondIncrementProperty = AvaloniaProperty.Register<RangeTimePicker, int>(nameof(SecondIncrement), 1, coerce: CoerceSecondIncrement)
+ SecondIncrementProperty = TimePicker.SecondIncrementProperty.AddOwner<RangeTimePicker>()
+ SelectedRangeProperty = AvaloniaProperty.Register<RangeTimePicker, TimeRange?>(nameof(SelectedRange), defaultBindingMode: BindingMode.TwoWay, enableDataValidation: true)
+ StartTimeProperty = AvaloniaProperty.Register<RangeTimePicker, TimeOnly?>(nameof(StartTime), defaultBindingMode: BindingMode.TwoWay, enableDataValidation: true)
```

## `AtomUI.Controls.Primitives.ScopeAwareAdornerLayer`

```diff
- AdornedElementProperty = AvaloniaProperty.RegisterAttached<ScopeAwareAdornerLayer, Visual, Control?>("AdornedElement")
+ AdornedElementProperty = AvaloniaProperty.RegisterAttached<ScopeAwareAdornerLayer, Visual, Visual?>("AdornedElement")
```

## `AtomUI.Desktop.Controls.SearchEdit`

```diff
+ SearchButtonContentProperty = AvaloniaProperty.Register<SearchEdit, object?>(nameof(SearchButtonContent))
+ SearchButtonContentTemplateProperty = AvaloniaProperty.Register<SearchEdit, IDataTemplate?>(nameof(SearchButtonContentTemplate))
- SearchButtonTextProperty = AvaloniaProperty.Register<SearchEdit, string>(nameof(SearchButtonText))
```

## `AtomUI.Desktop.Controls.Select`

```diff
- AsyncLoadTimeoutProperty = AvaloniaProperty.Register<Select, TimeSpan>(nameof(AsyncLoadTimeout), TimeSpan.FromSeconds(10))
- AutoScrollToSelectedOptionsProperty = AvaloniaProperty.Register<Select, bool>(nameof(AutoScrollToSelectedOptions), defaultValue: false)
- FilterProperty = AvaloniaProperty.Register<Select, IValueFilter?>(nameof(Filter))
+ FilterProperty = AvaloniaProperty.Register<Select, IValueFilter?>(nameof(Filter), ValueFilterFactory.BuildFilter(ValueFilterMode.Contains))
+ FilterValueProperty.OverrideMetadata<Select>(new StyledPropertyMetadata<object?>(defaultBindingMode: BindingMode.TwoWay))
+ IsAutoScrollToSelectedOptionsProperty = AvaloniaProperty.Register<Select, bool>(nameof(IsAutoScrollToSelectedOptions), defaultValue: false)
- IsDropDownOpenProperty.OverrideMetadata<Select>(new StyledPropertyMetadata<bool>(coerce: static (owner, requested) => ((Select)owner).CoerceOpenRequest(requested)))
+ IsDropDownOpenProperty.OverrideMetadata<Select>(new StyledPropertyMetadata<bool>(coerce: static (owner, requested) => ((Select)owner).CoerceOpenRequest(requested), enableDataValidation: true))
+ IsSearchClearedOnSelectProperty = AvaloniaProperty.Register<Select, bool>(nameof(IsSearchClearedOnSelect), true)
+ IsSearchEnabledProperty = AvaloniaProperty.Register<Select, bool>(nameof(IsSearchEnabled))
- OptionFontSizeProperty = AvaloniaProperty.Register<Select, double>(nameof(OptionFontSize))
+ OptionFontSizeProperty = AvaloniaProperty.Register<Select, double>(nameof(OptionFontSize), defaultValue: Avalonia.Controls.Documents.TextElement.FontSizeProperty.GetDefaultValue(typeof(Select)), validate: static value => double.IsFinite(value) && value > 0)
+ OptionsProviderProperty = AvaloniaProperty.Register<Select, SelectOptionsProvider?>(nameof(OptionsProvider))
+ QueryDelayProperty = AvaloniaProperty.Register<Select, TimeSpan>(nameof(QueryDelay), validate: static value => value >= TimeSpan.Zero)
+ QueryTimeoutProperty = AvaloniaProperty.Register<Select, TimeSpan>(nameof(QueryTimeout), TimeSpan.FromSeconds(10))
```

## `AtomUI.Desktop.Controls.SelectableTextBlock`

```diff
- CanCopyProperty = Avalonia.Controls.TextBox.CanCopyProperty.AddOwner<SelectableTextBlock>(o => o.CanCopy)
+ ClipToBoundsProperty.OverrideDefaultValue<SelectableTextBlock>(false)
- CopyingToClipboardEvent = RoutedEvent.Register<SelectableTextBlock, RoutedEventArgs>(nameof(CopyingToClipboard), RoutingStrategies.Bubble)
- FocusableProperty.OverrideDefaultValue(typeof(SelectableTextBlock), true)
+ FontStyleProperty.OverrideDefaultValue<SelectableTextBlock>(FontStyle.Normal)
+ IsTextSelectedProperty = AvaloniaProperty.RegisterDirect<SelectableTextBlock, bool>(nameof(IsTextSelected), block => block.IsTextSelected)
- SelectedTextProperty = AvaloniaProperty.RegisterDirect<SelectableTextBlock, string>(nameof(SelectedText), o => o.SelectedText)
- SelectionBrushProperty = Avalonia.Controls.TextBox.SelectionBrushProperty.AddOwner<SelectableTextBlock>()
- SelectionEndProperty = Avalonia.Controls.TextBox.SelectionEndProperty.AddOwner<SelectableTextBlock>()
- SelectionForegroundBrushProperty = Avalonia.Controls.TextBox.SelectionForegroundBrushProperty.AddOwner<SelectableTextBlock>()
+ SelectionLengthProperty = AvaloniaProperty.RegisterDirect<SelectableTextBlock, int>(nameof(SelectionLength), block => block.SelectionLength)
- SelectionStartProperty = Avalonia.Controls.TextBox.SelectionStartProperty.AddOwner<SelectableTextBlock>()
```

## `AtomUI.Toolkits.GalleryBase.Controls.SemanticPartDescription`

```diff
- Path = string.Empty
```

## `AtomUI.Toolkits.GalleryBase.Controls.SemanticPartPreview`

```diff
- AdditionalRoots = []
- PartDescriptions = []
- PreviewContentAlignmentProperty = AvaloniaProperty.Register<SemanticPartPreview, VerticalAlignment>(nameof(PreviewContentAlignment), VerticalAlignment.Center)
- PreviewContentProperty = AvaloniaProperty.Register<SemanticPartPreview, Control?>(nameof(PreviewContent))
- PreviewStageMinHeightProperty = AvaloniaProperty.Register<SemanticPartPreview, double>(nameof(PreviewStageMinHeight), 360d)
- SemanticOwnerProperty = AvaloniaProperty.Register<SemanticPartPreview, Control?>(nameof(SemanticOwner))
- SemanticOwnerTypeProperty = AvaloniaProperty.Register<SemanticPartPreview, Type?>(nameof(SemanticOwnerType))
- SemanticOwners = []
- TitleProperty = AvaloniaProperty.Register<SemanticPartPreview, string?>(nameof(Title))
```

## `AtomUI.Toolkits.GalleryBase.Controls.SemanticPartPreviewOwner`

```diff
- OwnerProperty = AvaloniaProperty.Register<SemanticPartPreviewOwner, Control?>(nameof(Owner))
- OwnerTypeProperty = AvaloniaProperty.Register<SemanticPartPreviewOwner, Type?>(nameof(OwnerType))
```

## `AtomUI.Controls.Commons.SeparatorRail`

```diff
- LineColorProperty = AvaloniaProperty.Register<SeparatorRail, IBrush?>(nameof(LineColor))
+ LineColorProperty = AbstractSeparator.LineColorProperty.AddOwner<SeparatorRail>()
- LineWidthProperty = AvaloniaProperty.Register<SeparatorRail, double>(nameof(LineWidth), 1)
+ LineWidthProperty = AbstractSeparator.LineWidthProperty.AddOwner<SeparatorRail>()
- OrientationProperty = AvaloniaProperty.Register<SeparatorRail, Orientation>(nameof(Orientation))
+ OrientationProperty = AbstractSeparator.OrientationProperty.AddOwner<SeparatorRail>()
- VariantProperty = AvaloniaProperty.Register<SeparatorRail, SeparatorVariant>(nameof(Variant), SeparatorVariant.Solid)
+ VariantProperty = AbstractSeparator.VariantProperty.AddOwner<SeparatorRail>()
```

## `AtomUI.Toolkits.GalleryBase.Controls.ShowCaseItem`

```diff
- BadgeColorProperty = AvaloniaProperty.Register<ShowCaseItem, string?>(nameof(BadgeColor))
- BadgeTextProperty = AvaloniaProperty.Register<ShowCaseItem, string?>(nameof(BadgeText))
- DeferredContentProperty = AvaloniaProperty.Register<ShowCaseItem, object?>(nameof(DeferredContent))
- DeferredContentTemplateProperty = AvaloniaProperty.Register<ShowCaseItem, IDataTemplate?>(nameof(DeferredContentTemplate))
- DeferredPlaceholderHeightProperty = AvaloniaProperty.Register<ShowCaseItem, double>(nameof(DeferredPlaceholderHeight), 160)
- DescriptionProperty = AvaloniaProperty.Register<ShowCaseItem, string>(nameof(Description))
- IsDeferredContentEnabledProperty = AvaloniaProperty.Register<ShowCaseItem, bool>(nameof(IsDeferredContentEnabled), false)
- IsDeferredContentMaterializedProperty = AvaloniaProperty.Register<ShowCaseItem, bool>(nameof(IsDeferredContentMaterialized), false)
- IsOccupyEntireRowProperty = AvaloniaProperty.Register<ShowCaseItem, bool>(nameof(IsOccupyEntireRow))
- IsZoomEnabledProperty = AvaloniaProperty.Register<ShowCaseItem, bool>(nameof(IsZoomEnabled), true)
- SourceCodeRequestedEvent = RoutedEvent.Register<ShowCaseItem, ShowCaseSourceCodeRequestedEventArgs>(nameof(SourceCodeRequested), RoutingStrategies.Bubble)
- SourceKeyProperty = AvaloniaProperty.Register<ShowCaseItem, string?>(nameof(SourceKey))
- SpanProperty = AvaloniaProperty.Register<ShowCaseItem, ShowCaseItemSpan>(nameof(Span))
- TitleProperty = AvaloniaProperty.Register<ShowCaseItem, string>(nameof(Title))
- ZoomContentLayoutProperty = AvaloniaProperty.Register<ShowCaseItem, ShowCaseZoomContentLayout>(nameof(ZoomContentLayout))
- ZoomRequestedEvent = RoutedEvent.Register<ShowCaseItem, ShowCaseZoomRequestedEventArgs>(nameof(ZoomRequested), RoutingStrategies.Bubble)
```

## `AtomUI.Toolkits.GalleryBase.Controls.ShowCaseMasonryPanel`

```diff
- ColumnGapProperty = AvaloniaProperty.Register<ShowCaseMasonryPanel, double>(nameof(ColumnGap), 16)
- MaxColumnsProperty = AvaloniaProperty.Register<ShowCaseMasonryPanel, int>(nameof(MaxColumns), 2)
- MinItemWidthProperty = AvaloniaProperty.Register<ShowCaseMasonryPanel, double>(nameof(MinItemWidth), 320)
- RowGapProperty = AvaloniaProperty.Register<ShowCaseMasonryPanel, double>(nameof(RowGap), 16)
```

## `AtomUI.Toolkits.GalleryBase.Controls.ShowCasePanel`

```diff
- Children = new()
- ColumnGapProperty = AvaloniaProperty.Register<ShowCasePanel, double>(nameof(ColumnGap), 16)
- ContentMarginProperty = AvaloniaProperty.Register<ShowCasePanel, Thickness>(nameof(ContentMargin))
- DeferredLoadBatchSizeProperty = AvaloniaProperty.Register<ShowCasePanel, int>(nameof(DeferredLoadBatchSize), 2)
- DeferredLoadViewportBufferProperty = AvaloniaProperty.Register<ShowCasePanel, double>(nameof(DeferredLoadViewportBuffer), 600)
- InitialDeferredLoadItemCountProperty = AvaloniaProperty.Register<ShowCasePanel, int>(nameof(InitialDeferredLoadItemCount), 4)
- IsDeferredLoadingEnabledProperty = AvaloniaProperty.Register<ShowCasePanel, bool>(nameof(IsDeferredLoadingEnabled), false)
- IsScrollEnabledProperty = AvaloniaProperty.Register<ShowCasePanel, bool>(nameof(IsScrollEnabled), true)
- MaxColumnsProperty = AvaloniaProperty.Register<ShowCasePanel, int>(nameof(MaxColumns), 2)
- MinItemWidthProperty = AvaloniaProperty.Register<ShowCasePanel, double>(nameof(MinItemWidth), 320)
- RowGapProperty = AvaloniaProperty.Register<ShowCasePanel, double>(nameof(RowGap), 16)
```

## `AtomUI.Toolkits.GalleryBase.Controls.ShowCaseZoomOverlay`

```diff
- DescriptionProperty = AvaloniaProperty.Register<ShowCaseZoomOverlay, string?>(nameof(Description))
- FocusableProperty.OverrideDefaultValue<ShowCaseZoomOverlay>(true)
- IsMotionEnabledProperty = MotionAwareControlProperty.IsMotionEnabledProperty.AddOwner<ShowCaseZoomOverlay>()
- IsOpenProperty = AvaloniaProperty.Register<ShowCaseZoomOverlay, bool>(nameof(IsOpen))
- StageContentProperty = AvaloniaProperty.Register<ShowCaseZoomOverlay, object?>(nameof(StageContent))
- TitleProperty = AvaloniaProperty.Register<ShowCaseZoomOverlay, string?>(nameof(Title))
```

## `AtomUI.Toolkits.GalleryBase.Controls.ShowCaseZoomOverlayHost`

```diff
- PageContentProperty = AvaloniaProperty.Register<ShowCaseZoomOverlayHost, object?>(nameof(PageContent))
```

## `AtomUI.Toolkits.GalleryBase.Controls.ShowCaseZoomStagePanel`

```diff
- ZoomContentLayoutProperty = ShowCaseItem.ZoomContentLayoutProperty.AddOwner<ShowCaseZoomStagePanel>()
```

## `AtomUI.Desktop.Controls.Skeleton`

```diff
+ IsShimmerBlockProperty = AbstractSkeleton.IsShimmerBlockProperty
```

## `AtomUI.Desktop.Controls.SkeletonAvatar`

```diff
- SizeProperty = AvaloniaProperty.Register<SkeletonAvatar, double>(nameof(Size), Double.NaN)
+ SizeProperty = AvaloniaProperty.Register<SkeletonAvatar, double>(nameof(Size), double.NaN, validate: AbstractCompositeSkeleton.IsValidAvatarSize)
```

## `AtomUI.Desktop.Controls.Slider`

```diff
+ DisabledHandleIndicesProperty = SliderTrack.DisabledHandleIndicesProperty.AddOwner<Slider>(new StyledPropertyMetadata<IReadOnlyList<int>?>(coerce: SliderTrack.CoerceDisabledHandleIndices))
- DisabledHandlesProperty = SliderTrack.DisabledHandlesProperty.AddOwner<Slider>()
+ DragValueUpdateModeProperty = SliderTrack.DragValueUpdateModeProperty.AddOwner<Slider>()
- IsDraggableTrackProperty = SliderTrack.IsDraggableTrackProperty.AddOwner<Slider>()
- IsIncludedProperty = AbstractSlider.IsIncludedProperty.AddOwner<Slider>()
- IsInteractionEffectEnabledProperty = InteractionEffectAwareControlProperty.IsInteractionEffectEnabledProperty.AddOwner<Slider>()
+ IsRangeDragEnabledProperty = SliderTrack.IsRangeDragEnabledProperty.AddOwner<Slider>()
- IsRangeModeProperty = AbstractSlider.IsRangeModeProperty.AddOwner<Slider>()
- IsSnapToTickEnabledProperty = AbstractSlider.IsSnapToTickEnabledProperty.AddOwner<Slider>()
+ IsVisualFeedbackEnabledProperty = InteractionEffectAwareControlProperty.IsVisualFeedbackEnabledProperty.AddOwner<Slider>()
- MarksProperty = AbstractSlider.MarksProperty.AddOwner<Slider>()
+ RailBrushProperty = SliderTrack.RailBrushProperty.AddOwner<Slider>()
- RangeValuesProperty = AbstractSlider.RangeValuesProperty.AddOwner<Slider>()
+ SegmentBrushProperty = SliderTrack.SegmentBrushProperty.AddOwner<Slider>()
- TickFrequencyProperty = AbstractSlider.TickFrequencyProperty.AddOwner<Slider>()
- TrackBarBrushProperty = SliderTrack.TrackBarBrushProperty.AddOwner<Slider>()
- TracksBrushProperty = AbstractSlider.TracksBrushProperty.AddOwner<Slider>()
```

## `AtomUI.Desktop.Controls.SliderThumb`

```diff
- DragCompletedEvent = RoutedEvent.Register<SliderThumb, VectorEventArgs>(nameof(DragCompleted), RoutingStrategies.Bubble)
- DragDeltaEvent = RoutedEvent.Register<SliderThumb, VectorEventArgs>(nameof(DragDelta), RoutingStrategies.Bubble)
- DragStartedEvent = RoutedEvent.Register<SliderThumb, VectorEventArgs>(nameof(DragStarted), RoutingStrategies.Bubble)
```
