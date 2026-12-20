# Registrations · 属性与事件注册 · AbstractResult – Cascader

[API index · 变更索引](overview.md)

`-` 6.3.5 · `+` 6.4.0-preview.1

## `AtomUI.Controls.Commons.AbstractResult`

```diff
+ StatusImageTemplateProperty = AvaloniaProperty.Register<AbstractResult, IDataTemplate?>(nameof(StatusImageTemplate))
```

## `AtomUI.Controls.Commons.AbstractRibbonBadge`

```diff
- BadgeIsVisibleProperty = AvaloniaProperty.Register<AbstractRibbonBadge, bool>(nameof(BadgeIsVisible), true)
+ IsBadgeVisibleProperty = AvaloniaProperty.Register<AbstractRibbonBadge, bool>(nameof(IsBadgeVisible), true)
+ IsEffectiveBadgeVisibleProperty = AvaloniaProperty.RegisterDirect<AbstractRibbonBadge, bool>(nameof(IsEffectiveBadgeVisible), owner => owner.IsEffectiveBadgeVisible)
```

## `AtomUI.Controls.Commons.AbstractSegmented`

```diff
+ EffectiveIndicatorCornerRadiusProperty = AvaloniaProperty.RegisterDirect<AbstractSegmented, CornerRadius>(nameof(EffectiveIndicatorCornerRadius), o => o.EffectiveIndicatorCornerRadius)
- EffectiveSelectedThumbBgProperty = AvaloniaProperty.RegisterDirect<AbstractSegmented, IBrush?>(nameof(EffectiveSelectedThumbBg), o => o.EffectiveSelectedThumbBg)
- EffectiveSelectedThumbBoxShadowsProperty = AvaloniaProperty.RegisterDirect<AbstractSegmented, BoxShadows>(nameof(EffectiveSelectedThumbBoxShadows), o => o.EffectiveSelectedThumbBoxShadows)
- EffectiveSelectedThumbCornerRadiusProperty = AvaloniaProperty.RegisterDirect<AbstractSegmented, CornerRadius>(nameof(EffectiveSelectedThumbCornerRadius), o => o.EffectiveSelectedThumbCornerRadius)
+ IndicatorBackgroundProperty = AvaloniaProperty.Register<AbstractSegmented, IBrush?>(nameof(IndicatorBackground))
+ IndicatorBorderBrushProperty = AvaloniaProperty.Register<AbstractSegmented, IBrush?>(nameof(IndicatorBorderBrush))
+ IndicatorBorderThicknessProperty = AvaloniaProperty.Register<AbstractSegmented, Thickness>(nameof(IndicatorBorderThickness))
+ IndicatorBoxShadowsProperty = AvaloniaProperty.Register<AbstractSegmented, BoxShadows>(nameof(IndicatorBoxShadows))
+ IndicatorCornerRadiusProperty = AvaloniaProperty.Register<AbstractSegmented, CornerRadius>(nameof(IndicatorCornerRadius))
- SelectedThumbBorderBrushProperty = AvaloniaProperty.Register<AbstractSegmented, IBrush?>(nameof(SelectedThumbBorderBrush))
- SelectedThumbBorderThicknessProperty = AvaloniaProperty.Register<AbstractSegmented, Thickness>(nameof(SelectedThumbBorderThickness))
- SelectedThumbCornerRadiusProperty = AvaloniaProperty.Register<AbstractSegmented, CornerRadius>(nameof(SelectedThumbCornerRadius))
```

## `AtomUI.Desktop.Controls.AbstractSelect`

```diff
- ContentLeftAddOnProperty = AddOnDecoratedBox.ContentLeftAddOnProperty.AddOwner<AbstractSelect>()
- ContentLeftAddOnTemplateProperty = AddOnDecoratedBox.ContentLeftAddOnTemplateProperty.AddOwner<AbstractSelect>()
- ContentRightAddOnProperty = AddOnDecoratedBox.ContentRightAddOnProperty.AddOwner<AbstractSelect>()
- ContentRightAddOnTemplateProperty = AddOnDecoratedBox.ContentRightAddOnTemplateProperty.AddOwner<AbstractSelect>()
+ InnerLeftContentProperty = AddOnDecoratedBox.InnerLeftContentProperty.AddOwner<AbstractSelect>()
+ InnerLeftContentTemplateProperty = AddOnDecoratedBox.InnerLeftContentTemplateProperty.AddOwner<AbstractSelect>()
+ InnerRightContentProperty = AddOnDecoratedBox.InnerRightContentProperty.AddOwner<AbstractSelect>()
+ InnerRightContentTemplateProperty = AddOnDecoratedBox.InnerRightContentTemplateProperty.AddOwner<AbstractSelect>()
- IsAllowClearProperty = AvaloniaProperty.Register<AbstractSelect, bool>(nameof(IsAllowClear))
- IsAutoClearSearchValueProperty = AvaloniaProperty.Register<AbstractSelect, bool>(nameof(IsAutoClearSearchValue))
+ IsClearButtonEnabledProperty = AvaloniaProperty.Register<AbstractSelect, bool>(nameof(IsClearButtonEnabled))
- IsDefaultOpenProperty = AvaloniaProperty.Register<AbstractSelect, bool>(nameof(IsDefaultOpen))
- IsDropDownOpenProperty = AvaloniaProperty.Register<AbstractSelect, bool>(nameof(IsDropDownOpen))
+ IsDropDownOpenProperty = AvaloniaProperty.Register<AbstractSelect, bool>(nameof(IsDropDownOpen), defaultBindingMode: BindingMode.TwoWay, enableDataValidation: true)
- IsFilterEnabledProperty = AvaloniaProperty.Register<AbstractSelect, bool>(nameof(IsFilterEnabled))
+ PopupHostModeProperty = AvaloniaProperty.Register<AbstractSelect, PopupHostMode>(nameof(PopupHostMode), PopupHostMode.Overlay)
- ShouldUseOverlayPopupProperty = AvaloniaProperty.Register<AbstractSelect, bool>(nameof(ShouldUseOverlayPopup), true)
```

## `AtomUI.Controls.Commons.AbstractSeparator`

```diff
+ BottomInsetProperty = AvaloniaProperty.Register<AbstractSeparator, double?>(nameof(BottomInset), validate: IsValidDistance)
+ IsTitleEdgeLineVisibleProperty = AvaloniaProperty.Register<AbstractSeparator, bool>(nameof(IsTitleEdgeLineVisible), true)
- LineWidthProperty = AvaloniaProperty.Register<AbstractSeparator, double>(nameof(LineWidth), 1)
+ LineWidthProperty = AvaloniaProperty.Register<AbstractSeparator, double>(nameof(LineWidth), 1, validate: static value => double.IsFinite(value) && value >= 0)
- OrientationMarginProperty = AvaloniaProperty.Register<AbstractSeparator, double>(nameof(OrientationMargin), double.NaN)
+ TitleEdgeDistanceProperty = AvaloniaProperty.Register<AbstractSeparator, double?>(nameof(TitleEdgeDistance), validate: IsValidDistance)
+ TopInsetProperty = AvaloniaProperty.Register<AbstractSeparator, double?>(nameof(TopInset), validate: IsValidDistance)
- VerticalMarginBlockProperty = AvaloniaProperty.Register<AbstractSeparator, Thickness>(nameof(VerticalMarginBlock))
```

## `AtomUI.Controls.AbstractSkeleton`

```diff
- IsActiveProperty = AvaloniaProperty.Register<AbstractSkeleton, bool>(nameof(IsActive))
+ IsShimmerEnabledProperty = AvaloniaProperty.Register<AbstractSkeleton, bool>(nameof(IsShimmerEnabled))
```

## `AtomUI.Controls.Commons.AbstractSkeletonLine`

```diff
- LineWidthProperty = AvaloniaProperty.Register<AbstractSkeletonLine, Dimension>(nameof(LineWidth), new Dimension(100.0, DimensionUnitType.Percentage))
+ LineWidthProperty = AvaloniaProperty.Register<AbstractSkeletonLine, Dimension>(nameof(LineWidth), new Dimension(100.0, DimensionUnitType.Percentage), validate: IsValidLineWidth)
```

## `AtomUI.Controls.Commons.AbstractSkeletonParagraph`

```diff
- LastLineWidthProperty = AvaloniaProperty.Register<AbstractSkeletonParagraph, Dimension>(nameof(LastLineWidth), new Dimension(100.0, DimensionUnitType.Percentage))
+ LastLineWidthProperty = AvaloniaProperty.Register<AbstractSkeletonParagraph, Dimension>(nameof(LastLineWidth), new Dimension(100.0, DimensionUnitType.Percentage), validate: AbstractSkeletonLine.IsValidLineWidth)
- LineWidthsProperty = AvaloniaProperty.Register<AbstractSkeletonParagraph, List<Dimension>?>(nameof(LineWidths))
+ LineWidthsProperty = AvaloniaProperty.Register<AbstractSkeletonParagraph, IReadOnlyList<Dimension>?>(nameof(LineWidths))
```

## `AtomUI.Controls.AbstractSlider`

```diff
+ SelectionBackgroundProperty = AvaloniaProperty.Register<AbstractSlider, IBrush?>(nameof(SelectionBackground))
- TracksBrushProperty = AvaloniaProperty.Register<AbstractSlider, IBrush?>(nameof(TracksBrush))
```

## `AtomUI.Desktop.Controls.AbstractStatistic`

```diff
- DecimalSeparatorProperty = AvaloniaProperty.Register<AbstractStatistic, string>(nameof(DecimalSeparator), ".")
- GroupSeparatorProperty = AvaloniaProperty.Register<AbstractStatistic, string>(nameof(GroupSeparator), ",")
- PrecisionProperty = AvaloniaProperty.Register<AbstractStatistic, int>(nameof(Precision), 0)
```

## `AtomUI.Controls.Commons.AbstractTag`

```diff
+ CloseIconTemplateProperty = AvaloniaProperty.Register<AbstractTag, IIconTemplate?>(nameof(CloseIconTemplate))
+ EffectiveCloseIconProperty = AvaloniaProperty.RegisterDirect<AbstractTag, PathIcon?>(nameof(EffectiveCloseIcon), tag => tag.EffectiveCloseIcon)
```

## `AtomUI.Controls.AbstractTextInput`

```diff
- IsAllowClearProperty = AvaloniaProperty.Register<AbstractTextInput, bool>(nameof(IsAllowClear))
+ IsClearButtonEnabledProperty = AvaloniaProperty.Register<AbstractTextInput, bool>(nameof(IsClearButtonEnabled))
- IsEnableRevealButtonProperty = AvaloniaProperty.Register<AbstractTextInput, bool>(nameof(IsEnableRevealButton))
+ IsRevealButtonEnabledProperty = AvaloniaProperty.Register<AbstractTextInput, bool>(nameof(IsRevealButtonEnabled))
```

## `AtomUI.Controls.Commons.AbstractTimeline`

```diff
- IsReverseProperty = AvaloniaProperty.Register<AbstractTimeline, bool>(nameof(IsReverse), false)
+ IsReverseProperty = AvaloniaProperty.Register<AbstractTimeline, bool>(nameof(IsReverse))
+ PendingContentProperty = AvaloniaProperty.Register<AbstractTimeline, object?>(nameof(PendingContent))
+ PendingContentTemplateProperty = AvaloniaProperty.Register<AbstractTimeline, IDataTemplate?>(nameof(PendingContentTemplate))
- PendingIconProperty = AvaloniaProperty.Register<AbstractTimeline, PathIcon?>(nameof(PendingIcon))
+ PendingIconTemplateProperty = AvaloniaProperty.Register<AbstractTimeline, IIconTemplate?>(nameof(PendingIconTemplate))
- PendingProperty = AvaloniaProperty.Register<AbstractTimeline, object?>(nameof(Pending))
```

## `AtomUI.Controls.Commons.AbstractTimelineItem`

```diff
- IndicatorIconProperty = AvaloniaProperty.Register<AbstractTimelineItem, PathIcon?>(nameof(IndicatorIcon))
+ IndicatorIconTemplateProperty = AvaloniaProperty.Register<AbstractTimelineItem, IIconTemplate?>(nameof(IndicatorIconTemplate))
- LabelProperty = AvaloniaProperty.Register<AbstractTimelineItem, string?>(nameof(Label))
+ LabelProperty = AvaloniaProperty.Register<AbstractTimelineItem, object?>(nameof(Label))
+ LabelTemplateProperty = AvaloniaProperty.Register<AbstractTimelineItem, IDataTemplate?>(nameof(LabelTemplate))
```

## `AtomUI.Controls.Commons.AbstractToggleIconButton`

```diff
- ActiveIconBrushProperty = AvaloniaProperty.Register<AbstractToggleIconButton, IBrush?>(nameof(ActiveIconBrush))
- DisabledIconBrushProperty = AvaloniaProperty.Register<AbstractToggleIconButton, IBrush?>(nameof(DisabledIconBrush))
+ IsFlyoutOpenProperty = AvaloniaProperty.RegisterDirect<AbstractToggleIconButton, bool>(nameof(IsFlyoutOpen), static button => button.IsFlyoutOpen)
- NormalIconBrushProperty = AvaloniaProperty.Register<AbstractToggleIconButton, IBrush?>(nameof(NormalIconBrush))
- SelectedIconBrushProperty = AvaloniaProperty.Register<AbstractToggleIconButton, IBrush?>(nameof(SelectedIconBrush))
- UnCheckedIconProperty = AvaloniaProperty.Register<AbstractToggleIconButton, PathIcon?>(nameof(UnCheckedIcon))
+ UncheckedIconProperty = AvaloniaProperty.Register<AbstractToggleIconButton, PathIcon?>(nameof(UncheckedIcon))
```

## `AtomUI.Controls.AbstractToggleSwitch`

```diff
- IsInteractionEffectEnabledProperty = InteractionEffectAwareControlProperty.IsInteractionEffectEnabledProperty.AddOwner<AbstractToggleSwitch>()
+ IsVisualFeedbackEnabledProperty = InteractionEffectAwareControlProperty.IsVisualFeedbackEnabledProperty.AddOwner<AbstractToggleSwitch>()
- OffContentOffsetProperty = AvaloniaProperty.Register<AbstractToggleSwitch, Point>(nameof(OffContentOffset))
+ OffContentOffsetProperty = AvaloniaProperty.RegisterDirect<AbstractToggleSwitch, Point>(nameof(OffContentOffset), control => control.OffContentOffset)
- OnContentOffsetProperty = AvaloniaProperty.Register<AbstractToggleSwitch, Point>(nameof(OnContentOffset))
+ OnContentOffsetProperty = AvaloniaProperty.RegisterDirect<AbstractToggleSwitch, Point>(nameof(OnContentOffset), control => control.OnContentOffset)
```

## `AtomUI.Controls.AdaptivePane`

```diff
+ CompactContentProperty = AvaloniaProperty.Register<AdaptivePane, object?>(nameof(CompactContent))
+ CompactContentTemplateProperty = AvaloniaProperty.Register<AdaptivePane, IDataTemplate?>(nameof(CompactContentTemplate))
+ CompactRevealWidthProperty = AvaloniaProperty.Register<AdaptivePane, double?>(nameof(CompactRevealWidth), validate: static value => value == null || IsValidWidth(value.Value))
+ ContentStateProperty = AvaloniaProperty.RegisterDirect<AdaptivePane, AdaptivePaneState>(nameof(ContentState), pane => pane.ContentState)
+ FocusFallbackProperty = AvaloniaProperty.Register<AdaptivePane, Control?>(nameof(FocusFallback))
+ FocusableProperty.OverrideDefaultValue<AdaptivePane>(false)
+ GrowthRangeProperty = AvaloniaProperty.Register<AdaptivePane, PaneGrowthRange?>(nameof(GrowthRange), validate: static range => range == null || range.Value.End > range.Value.Start)
+ HorizontalContentAlignmentProperty.OverrideDefaultValue<AdaptivePane>(HorizontalAlignment.Stretch)
+ IsContentVisibleProperty = AvaloniaProperty.RegisterDirect<AdaptivePane, bool>(nameof(IsContentVisible), pane => pane.IsContentVisible)
+ RestoreDeltaProperty = AvaloniaProperty.Register<AdaptivePane, double>(nameof(RestoreDelta), validate: IsValidWidth)
+ RevealWidthProperty = AvaloniaProperty.Register<AdaptivePane, double>(nameof(RevealWidth), validate: IsValidWidth)
+ VerticalContentAlignmentProperty.OverrideDefaultValue<AdaptivePane>(VerticalAlignment.Stretch)
```

## `AtomUI.Desktop.Controls.Alert`

```diff
+ CloseIconTemplateProperty = AvaloniaProperty.Register<Alert, IIconTemplate?>(nameof(CloseIconTemplate))
- MessageProperty = AvaloniaProperty.Register<Alert, string>(nameof(Message))
+ MessageProperty = AvaloniaProperty.Register<Alert, string?>(nameof(Message))
```

## `AtomUI.Controls.AsyncImage`

```diff
- IsFailedProperty = AvaloniaProperty.RegisterDirect<AsyncImage, bool>(nameof(IsFailed), control => control.IsFailed)
+ IsImageLoadFailedProperty = AvaloniaProperty.RegisterDirect<AsyncImage, bool>(nameof(IsImageLoadFailed), control => control.IsImageLoadFailed)
+ IsImageLoadedProperty = AvaloniaProperty.RegisterDirect<AsyncImage, bool>(nameof(IsImageLoaded), control => control.IsImageLoaded)
+ IsImageLoadingProperty = AvaloniaProperty.RegisterDirect<AsyncImage, bool>(nameof(IsImageLoading), control => control.IsImageLoading)
- IsLoadedProperty = AvaloniaProperty.RegisterDirect<AsyncImage, bool>(nameof(IsLoaded), control => control.IsLoaded)
- IsLoadingProperty = AvaloniaProperty.RegisterDirect<AsyncImage, bool>(nameof(IsLoading), control => control.IsLoading)
```

## `AtomUI.Desktop.Controls.AutoCompletePopupWidth`

```diff
+ Auto = new((double? )double.NaN)
```

## `AtomUI.Desktop.Controls.AutoCompleteSearchEdit`

```diff
+ SearchButtonContentProperty = SearchEdit.SearchButtonContentProperty.AddOwner<AutoCompleteSearchEdit>()
+ SearchButtonContentTemplateProperty = SearchEdit.SearchButtonContentTemplateProperty.AddOwner<AutoCompleteSearchEdit>()
- SearchButtonTextProperty = SearchEdit.SearchButtonTextProperty.AddOwner<AutoCompleteSearchEdit>()
```

## `AtomUI.Desktop.Controls.AutoCompleteTextArea`

```diff
- LinesProperty = TextArea.LinesProperty.AddOwner<AutoCompleteTextArea>()
+ PreferredLinesProperty = TextArea.PreferredLinesProperty.AddOwner<AutoCompleteTextArea>()
```

## `AtomUI.Desktop.Controls.AvatarGroup`

```diff
- FoldAvatarFlyoutTriggerTypeProperty = AvaloniaProperty.Register<AvatarGroup, FlyoutTriggerType>(nameof(FoldAvatarFlyoutTriggerType), FlyoutTriggerType.Hover)
- FoldInfoAvatarBackgroundProperty = AvaloniaProperty.Register<AvatarGroup, IBrush?>(nameof(FoldInfoAvatarBackground))
- FoldInfoAvatarForegroundProperty = AvaloniaProperty.Register<AvatarGroup, IBrush?>(nameof(FoldInfoAvatarForeground))
+ IsPopupPinnedOpenProperty = FlyoutHost.IsPopupPinnedOpenProperty.AddOwner<AvatarGroup>()
- MaxDisplayCountProperty = AvaloniaProperty.Register<AvatarGroup, int?>(nameof(MaxDisplayCount))
+ MaxVisibleCountProperty = AvaloniaProperty.Register<AvatarGroup, int?>(nameof(MaxVisibleCount))
+ OverflowBackgroundProperty = AvaloniaProperty.Register<AvatarGroup, IBrush?>(nameof(OverflowBackground))
+ OverflowForegroundProperty = AvaloniaProperty.Register<AvatarGroup, IBrush?>(nameof(OverflowForeground))
+ OverflowTriggerProperty = AvaloniaProperty.Register<AvatarGroup, FlyoutTriggerType>(nameof(OverflowTrigger), FlyoutTriggerType.Hover)
```

## `AtomUI.Desktop.Controls.BaseTabControl`

```diff
- TabAlignmentCenterProperty = AvaloniaProperty.Register<BaseTabControl, bool>(nameof(TabAlignmentCenter))
+ TabStripAlignmentProperty = AvaloniaProperty.Register<BaseTabControl, TabStripAlignment>(nameof(TabStripAlignment), TabStripAlignment.Start)
```

## `AtomUI.Desktop.Controls.BaseTabStrip`

```diff
- TabAlignmentCenterProperty = AvaloniaProperty.Register<BaseTabStrip, bool>(nameof(TabAlignmentCenter))
+ TabStripAlignmentProperty = BaseTabControl.TabStripAlignmentProperty.AddOwner<BaseTabStrip>()
```

## `AtomUI.Desktop.Controls.BorderBeam`

```diff
- BorderThicknessProperty = Border.BorderThicknessProperty.AddOwner<BorderBeam>()
- CornerRadiusProperty = Border.CornerRadiusProperty.AddOwner<BorderBeam>()
```

## `AtomUI.Desktop.Controls.Button`

```diff
- EffectiveIconVisibleProperty = AvaloniaProperty.RegisterDirect<Button, bool>(nameof(EffectiveIconVisible), o => o.EffectiveIconVisible)
+ IsEffectiveIconVisibleProperty = AvaloniaProperty.RegisterDirect<Button, bool>(nameof(IsEffectiveIconVisible), o => o.IsEffectiveIconVisible)
+ IsIconVisibleProperty = AvaloniaProperty.Register<Button, bool>(nameof(IsIconVisible), true)
- IsInteractionEffectEnabledProperty = InteractionEffectAwareControlProperty.IsInteractionEffectEnabledProperty.AddOwner<Button>()
+ IsVisualFeedbackEnabledProperty = InteractionEffectAwareControlProperty.IsVisualFeedbackEnabledProperty.AddOwner<Button>()
+ LoadingIconProperty = AvaloniaProperty.Register<Button, PathIcon?>(nameof(LoadingIcon))
```

## `AtomUI.Desktop.Controls.ButtonSpinner`

```diff
+ DecreaseAutomationNameProperty = AvaloniaProperty.Register<ButtonSpinner, string?>(nameof(DecreaseAutomationName))
+ IncreaseAutomationNameProperty = AvaloniaProperty.Register<ButtonSpinner, string?>(nameof(IncreaseAutomationName))
- InnerLeftContentProperty = AvaloniaProperty.Register<ButtonSpinner, object?>(nameof(InnerLeftContent))
+ InnerLeftContentProperty = AddOnDecoratedBox.InnerLeftContentProperty.AddOwner<ButtonSpinner>()
- InnerLeftContentTemplateProperty = AvaloniaProperty.Register<ButtonSpinner, IDataTemplate?>(nameof(InnerLeftContentTemplate))
+ InnerLeftContentTemplateProperty = AddOnDecoratedBox.InnerLeftContentTemplateProperty.AddOwner<ButtonSpinner>()
- InnerRightContentProperty = AvaloniaProperty.Register<ButtonSpinner, object?>(nameof(InnerRightContent))
+ InnerRightContentProperty = AddOnDecoratedBox.InnerRightContentProperty.AddOwner<ButtonSpinner>()
- InnerRightContentTemplateProperty = AvaloniaProperty.Register<ButtonSpinner, IDataTemplate?>(nameof(InnerRightContentTemplate))
+ InnerRightContentTemplateProperty = AddOnDecoratedBox.InnerRightContentTemplateProperty.AddOwner<ButtonSpinner>()
- IsButtonSpinnerFloatableProperty = AvaloniaProperty.Register<ButtonSpinner, bool>(nameof(IsButtonSpinnerFloatable), false)
+ IsButtonSpinnerFloatableProperty = AvaloniaProperty.Register<ButtonSpinner, bool>(nameof(IsButtonSpinnerFloatable))
- SpinnerHandleWidthProperty = AvaloniaProperty.Register<ButtonSpinner, double>(nameof(SpinnerHandleWidth))
+ SpinnerHandleWidthProperty = AvaloniaProperty.Register<ButtonSpinner, double?>(nameof(SpinnerHandleWidth), validate: static width => width is null || (double.IsFinite(width.Value) && width.Value >= 0))
```

## `AtomUI.Desktop.Controls.Calendar`

```diff
- FullscreenProperty = AvaloniaProperty.Register<Calendar, bool>(nameof(Fullscreen), true)
+ IsWeekNumberColumnVisibleProperty = AvaloniaProperty.Register<Calendar, bool>(nameof(IsWeekNumberColumnVisible))
+ PresentationAdapter = DefaultCalendarPresentationAdapter.Instance
+ PresentationProperty = DateViewer.PresentationProperty.AddOwner<Calendar>(new StyledPropertyMetadata<DateViewerPresentation>(DateViewerPresentation.Content))
- ShowWeekProperty = AvaloniaProperty.Register<Calendar, bool>(nameof(ShowWeek))
```

## `AtomUI.Desktop.Controls.Primitives.CandidateList`

```diff
+ ActiveIndexProperty = AvaloniaProperty.RegisterDirect<CandidateList, int>(nameof(ActiveIndex), o => o.ActiveIndex, (o, v) => o.ActiveIndex = v, unsetValue: -1, defaultBindingMode: BindingMode.TwoWay, enableDataValidation: true)
+ ActiveItemProperty = AvaloniaProperty.RegisterDirect<CandidateList, object?>(nameof(ActiveItem), o => o.ActiveItem, (o, v) => o.ActiveItem = v, defaultBindingMode: BindingMode.TwoWay, enableDataValidation: true)
- CancelEvent = RoutedEvent.Register<CandidateList, RoutedEventArgs>(nameof(Cancel), RoutingStrategies.Bubble)
+ CanceledEvent = RoutedEvent.Register<CandidateList, CandidateEventArgs>(nameof(Canceled), RoutingStrategies.Bubble)
- CandidateSelectedIndexProperty = AvaloniaProperty.RegisterDirect<CandidateList, int>(nameof(CandidateSelectedIndex), o => o.CandidateSelectedIndex, (o, v) => o.CandidateSelectedIndex = v, defaultBindingMode: BindingMode.TwoWay, enableDataValidation: true)
- CandidateSelectedItemProperty = AvaloniaProperty.RegisterDirect<CandidateList, object?>(nameof(CandidateSelectedItem), o => o.CandidateSelectedItem, (o, v) => o.CandidateSelectedItem = v, defaultBindingMode: BindingMode.TwoWay, enableDataValidation: true)
- CommitEvent = RoutedEvent.Register<CandidateList, RoutedEventArgs>(nameof(Commit), RoutingStrategies.Bubble)
+ CommittedEvent = RoutedEvent.Register<CandidateList, CandidateEventArgs>(nameof(Committed), RoutingStrategies.Bubble)
+ IsArrowKeyNavigationEnabledProperty = AvaloniaProperty.Register<CandidateList, bool>(nameof(IsArrowKeyNavigationEnabled), true)
- IsCandidateItemNavigationEnabledProperty = AvaloniaProperty.Register<CandidateList, bool>(nameof(IsCandidateItemNavigationEnabled), true)
- ItemsPanelProperty.OverrideDefaultValue<CandidateList>(DefaultPanel)
```

## `AtomUI.Desktop.Controls.Primitives.CandidateListItem`

```diff
+ IsActiveCandidateProperty = AvaloniaProperty.Register<CandidateListItem, bool>(nameof(IsActiveCandidate))
- IsCandidateSelectedProperty = AvaloniaProperty.Register<CandidateListItem, bool>(nameof(IsCandidateSelected))
```

## `AtomUI.Desktop.Controls.CardGridItem`

```diff
- ColumnProperty = AvaloniaProperty.Register<CardGridItem, int>(nameof(Column))
+ ColumnProperty = Grid.ColumnProperty.AddOwner<CardGridItem>()
- ColumnSpanProperty = AvaloniaProperty.Register<CardGridItem, int>(nameof(ColumnSpan))
+ ColumnSpanProperty = Grid.ColumnSpanProperty.AddOwner<CardGridItem>()
- RowProperty = AvaloniaProperty.Register<CardGridItem, int>(nameof(Row))
+ RowProperty = Grid.RowProperty.AddOwner<CardGridItem>()
- RowSpanProperty = AvaloniaProperty.Register<CardGridItem, int>(nameof(RowSpan))
+ RowSpanProperty = Grid.RowSpanProperty.AddOwner<CardGridItem>()
```

## `AtomUI.Desktop.Controls.CardTabsContent`

```diff
+ Items = new()
```

## `AtomUI.Desktop.Controls.Carousel`

```diff
- AutoPlaySpeedProperty = AbstractCarousel.AutoPlaySpeedProperty.AddOwner<Carousel>()
- IsAutoPlayProperty = AbstractCarousel.IsAutoPlayProperty.AddOwner<Carousel>()
- IsInfiniteProperty = AbstractCarousel.IsInfiniteProperty.AddOwner<Carousel>()
- IsMotionEnabledProperty = AbstractCarousel.IsMotionEnabledProperty.AddOwner<Carousel>()
+ IsNextButtonVisibleProperty = AvaloniaProperty.RegisterDirect<Carousel, bool>(nameof(IsNextButtonVisible), o => o.IsNextButtonVisible)
+ IsPreviousButtonVisibleProperty = AvaloniaProperty.RegisterDirect<Carousel, bool>(nameof(IsPreviousButtonVisible), o => o.IsPreviousButtonVisible)
- IsSwipeEnabledProperty = AbstractCarousel.IsSwipeEnabledProperty.AddOwner<Carousel>()
- ItemsPanelProperty.OverrideDefaultValue<Carousel>(DefaultPanel)
+ ItemsPanelProperty.OverrideDefaultValue<Carousel>(new FuncTemplate<Panel?>(() => new VirtualizingCarouselPanel()))
+ PageTransitionOverrideProperty = AvaloniaProperty.Register<Carousel, IPageTransition?>(nameof(PageTransitionOverride))
```

## `AtomUI.Desktop.Controls.Cascader`

```diff
- FilterHighlightForegroundProperty = CascaderView.FilterHighlightForegroundProperty.AddOwner<Cascader>()
- FilterHighlightStrategyProperty = CascaderView.FilterHighlightStrategyProperty.AddOwner<Cascader>()
+ HighlightBackgroundProperty = CascaderView.HighlightBackgroundProperty.AddOwner<Cascader>()
+ HighlightFontWeightProperty = CascaderView.HighlightFontWeightProperty.AddOwner<Cascader>()
+ HighlightForegroundProperty = CascaderView.HighlightForegroundProperty.AddOwner<Cascader>()
+ HighlightModeProperty = CascaderView.HighlightModeProperty.AddOwner<Cascader>()
+ IsFilterEnabledProperty = AvaloniaProperty.Register<Cascader, bool>(nameof(IsFilterEnabled))
```
