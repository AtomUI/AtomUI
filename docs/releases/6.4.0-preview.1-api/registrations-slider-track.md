# Registrations · 属性与事件注册 · SliderTrack – WindowNotificationManager

[API index · 变更索引](overview.md)

`-` 6.3.5 · `+` 6.4.0-preview.1

## `AtomUI.Desktop.Controls.SliderTrack`

```diff
- DeferThumbDragProperty = AvaloniaProperty.Register<SliderTrack, bool>(nameof(DeferThumbDrag))
+ DisabledHandleIndicesProperty = AvaloniaProperty.Register<SliderTrack, IReadOnlyList<int>?>(nameof(DisabledHandleIndices), coerce: CoerceDisabledHandleIndices)
- DisabledHandlesProperty = AvaloniaProperty.Register<SliderTrack, IReadOnlyList<bool>?>(nameof(DisabledHandles))
+ DragValueUpdateModeProperty = AvaloniaProperty.Register<SliderTrack, DragValueUpdateMode>(nameof(DragValueUpdateMode), validate: static mode => Enum.IsDefined(mode))
- IgnoreThumbDragProperty = AvaloniaProperty.Register<SliderTrack, bool>(nameof(IgnoreThumbDrag))
- IsDraggableTrackProperty = AvaloniaProperty.Register<SliderTrack, bool>(nameof(IsDraggableTrack))
+ IsRangeDragEnabledProperty = AvaloniaProperty.Register<SliderTrack, bool>(nameof(IsRangeDragEnabled))
- MaximumProperty = RangeBase.MaximumProperty.AddOwner<SliderTrack>()
+ MaximumProperty = RangeBase.MaximumProperty.AddOwner<SliderTrack>(new StyledPropertyMetadata<double>(coerce: RangeBase.MaximumProperty.GetMetadata(typeof(RangeBase)).CoerceValue))
- MinimumProperty = RangeBase.MinimumProperty.AddOwner<SliderTrack>()
+ MinimumProperty = RangeBase.MinimumProperty.AddOwner<SliderTrack>(new StyledPropertyMetadata<double>(coerce: RangeBase.MinimumProperty.GetMetadata(typeof(RangeBase)).CoerceValue))
+ PaddingProperty = Decorator.PaddingProperty.AddOwner<SliderTrack>()
+ RailBrushProperty = AvaloniaProperty.Register<SliderTrack, IBrush?>(nameof(RailBrush))
- RangeValuesProperty = AbstractSlider.RangeValuesProperty.AddOwner<SliderTrack>()
+ RangeValuesProperty = AbstractSlider.RangeValuesProperty.AddOwner<SliderTrack>(new StyledPropertyMetadata<IReadOnlyList<double>?>(coerce: AbstractSlider.RangeValuesProperty.GetMetadata(typeof(AbstractSlider)).CoerceValue))
+ SegmentBrushProperty = AvaloniaProperty.Register<SliderTrack, IBrush?>(nameof(SegmentBrush))
+ SelectionBackgroundProperty = AbstractSlider.SelectionBackgroundProperty.AddOwner<SliderTrack>()
- TrackBarBrushProperty = AvaloniaProperty.Register<SliderTrack, IBrush?>(nameof(TrackBarBrush))
- TrackGrooveBrushProperty = AvaloniaProperty.Register<SliderTrack, IBrush?>(nameof(TrackGrooveBrush))
- TracksBrushProperty = AbstractSlider.TracksBrushProperty.AddOwner<SliderTrack>()
- ValueProperty = RangeBase.ValueProperty.AddOwner<SliderTrack>()
+ ValueProperty = RangeBase.ValueProperty.AddOwner<SliderTrack>(new StyledPropertyMetadata<double>(coerce: RangeBase.ValueProperty.GetMetadata(typeof(RangeBase)).CoerceValue))
```

## `AtomUI.Desktop.Controls.SplitButton`

```diff
+ ButtonTypeProperty = Button.ButtonTypeProperty.AddOwner<SplitButton>()
+ ColorProperty = Button.ColorProperty.AddOwner<SplitButton>()
- EffectiveButtonTypeProperty = AvaloniaProperty.RegisterDirect<SplitButton, ButtonType>(nameof(EffectiveButtonType), o => o.EffectiveButtonType, (o, v) => o.EffectiveButtonType = v)
- HotKeyProperty = Avalonia.Controls.Button.HotKeyProperty.AddOwner<SplitButton>()
+ HotKeyProperty = AvaloniaProperty.Register<SplitButton, KeyGesture?>(nameof(HotKey))
- IsInteractionEffectEnabledProperty = InteractionEffectAwareControlProperty.IsInteractionEffectEnabledProperty.AddOwner<SplitButton>()
- IsPrimaryButtonTypeProperty = AvaloniaProperty.Register<SplitButton, bool>(nameof(IsPrimaryButtonType))
+ IsVisualFeedbackEnabledProperty = InteractionEffectAwareControlProperty.IsVisualFeedbackEnabledProperty.AddOwner<SplitButton>()
+ PopupHostModeProperty = Flyout.PopupHostModeProperty.AddOwner<SplitButton>()
- ShouldUseOverlayPopupProperty = Flyout.ShouldUseOverlayPopupProperty.AddOwner<SplitButton>()
+ VariantProperty = Button.VariantProperty.AddOwner<SplitButton>()
```

## `AtomUI.Desktop.Controls.SplitView`

```diff
+ IsPaneOpenProperty.OverrideMetadata<SplitView>(new StyledPropertyMetadata<bool>(false, BindingMode.TwoWay))
+ PaneDismissTriggersProperty = AvaloniaProperty.Register<SplitView, SplitViewPaneDismissTriggers>(nameof(PaneDismissTriggers), SplitViewPaneDismissTriggers.All)
```

## `AtomUI.Desktop.Controls.Statistic`

```diff
+ DecimalSeparatorProperty = AvaloniaProperty.Register<Statistic, string>(nameof(DecimalSeparator), ".", validate: static value => !string.IsNullOrEmpty(value))
+ EffectiveContentProperty = AvaloniaProperty.RegisterDirect<Statistic, object?>(nameof(EffectiveContent), o => o.EffectiveContent)
+ FormatterProperty = AvaloniaProperty.Register<Statistic, Func<StatisticFormatContext, string?>?>(nameof(Formatter))
+ GroupSeparatorProperty = AvaloniaProperty.Register<Statistic, string>(nameof(GroupSeparator), ",", validate: static value => value is not null)
+ PrecisionProperty = AvaloniaProperty.Register<Statistic, int>(nameof(Precision), validate: static value => value is >= 0 and <= 99)
```

## `AtomUI.Desktop.Controls.StatisticCountUp`

```diff
- AnimatingValueProperty = AvaloniaProperty.Register<StatisticCountUp, double>(nameof(AnimatingValue), 0)
+ AnimatingValueProperty = AvaloniaProperty.Register<StatisticCountUp, double>(nameof(AnimatingValue))
- DecimalSeparatorProperty = AvaloniaProperty.Register<StatisticCountUp, string>(nameof(DecimalSeparator), ".")
+ DecimalSeparatorProperty = Statistic.DecimalSeparatorProperty.AddOwner<StatisticCountUp>()
- EndValueProperty = AvaloniaProperty.Register<StatisticCountUp, double>(nameof(EndValue))
+ EndValueProperty = AvaloniaProperty.Register<StatisticCountUp, double>(nameof(EndValue), validate: double.IsFinite)
- GroupSeparatorProperty = AvaloniaProperty.Register<StatisticCountUp, string>(nameof(GroupSeparator), ",")
+ GroupSeparatorProperty = Statistic.GroupSeparatorProperty.AddOwner<StatisticCountUp>()
- PrecisionProperty = AvaloniaProperty.Register<StatisticCountUp, int>(nameof(Precision), 0)
+ PrecisionProperty = Statistic.PrecisionProperty.AddOwner<StatisticCountUp>()
```

## `AtomUI.Desktop.Controls.Steps`

```diff
- CurrentProperty = AbstractSteps.CurrentProperty.AddOwner<Steps>()
+ EffectiveOrientationProperty = AvaloniaProperty.RegisterDirect<Steps, Orientation>(nameof(EffectiveOrientation), owner => owner.EffectiveOrientation)
- InitialProperty = AbstractSteps.InitialProperty.AddOwner<Steps>()
- OrientationProperty = AbstractSteps.OrientationProperty.AddOwner<Steps>()
- StatusProperty = AbstractSteps.StatusProperty.AddOwner<Steps>()
```

## `AtomUI.Desktop.Controls.StepsItem`

```diff
- IconProperty = AbstractStepsItem.IconProperty.AddOwner<StepsItem>()
- StatusProperty = AbstractStepsItem.StatusProperty.AddOwner<StepsItem>()
- SubHeaderProperty = AbstractStepsItem.SubHeaderProperty.AddOwner<StepsItem>()
- SubHeaderTemplateProperty = AbstractStepsItem.SubHeaderTemplateProperty.AddOwner<StepsItem>()
```

## `AtomUI.Controls.SwitchKnob`

```diff
- IsCheckedStateProperty = AvaloniaProperty.Register<SwitchKnob, bool>(nameof(IsCheckedState))
+ IsLoadingProperty = AvaloniaProperty.Register<SwitchKnob, bool>(nameof(IsLoading))
```

## `AtomUI.Desktop.Controls.TextArea`

```diff
- InnerLeftContentTemplateProperty = AvaloniaProperty.Register<TextArea, IDataTemplate?>(nameof(InnerLeftContentTemplate))
+ InnerLeftContentTemplateProperty = AddOnDecoratedBox.InnerLeftContentTemplateProperty.AddOwner<TextArea>()
- InnerRightContentTemplateProperty = AvaloniaProperty.Register<TextArea, IDataTemplate?>(nameof(InnerRightContentTemplate))
+ InnerRightContentTemplateProperty = AddOnDecoratedBox.InnerRightContentTemplateProperty.AddOwner<TextArea>()
- LinesProperty = AvaloniaProperty.Register<TextArea, int>(nameof(Lines), 2)
+ PreferredLinesProperty = AvaloniaProperty.Register<TextArea, int>(nameof(PreferredLines), 2, validate: static lines => lines > 0)
```

## `AtomUI.Controls.TextReveal`

```diff
+ IsViewportReplayEnabledProperty = AvaloniaProperty.Register<TextReveal, bool>(nameof(IsViewportReplayEnabled), false)
- RepeatOnViewportEntryProperty = AvaloniaProperty.Register<TextReveal, bool>(nameof(RepeatOnViewportEntry), false)
```

## `AtomUI.Desktop.Controls.TimePicker`

```diff
- DefaultTimeProperty = AvaloniaProperty.Register<TimePicker, TimeSpan?>(nameof(DefaultTime), enableDataValidation: true)
+ DefaultTimeProperty = AvaloniaProperty.Register<TimePicker, TimeOnly?>(nameof(DefaultTime))
+ FormatProperty = AvaloniaProperty.Register<TimePicker, string?>(nameof(Format), validate: TimePickerFormattingHelper.IsSupported)
+ HourIncrementProperty = AvaloniaProperty.Register<TimePicker, int>(nameof(HourIncrement), 1, validate: static step => step is >= 1 and <= 23)
+ IsAllowOvernightProperty = AvaloniaProperty.Register<TimePicker, bool>(nameof(IsAllowOvernight))
- IsChangeOnScrollProperty = AvaloniaProperty.Register<TimePicker, bool>(nameof(IsChangeOnScroll))
+ IsConfirmationRequiredProperty = AvaloniaProperty.Register<TimePicker, bool>(nameof(IsConfirmationRequired), true)
- IsNeedConfirmProperty = AvaloniaProperty.Register<TimePicker, bool>(nameof(IsNeedConfirm), true)
+ IsScrollSelectionEnabledProperty = AvaloniaProperty.Register<TimePicker, bool>(nameof(IsScrollSelectionEnabled), false)
+ IsShowSecondsProperty = AvaloniaProperty.Register<TimePicker, bool>(nameof(IsShowSeconds), true)
+ IsStrictStepEnabledProperty = AvaloniaProperty.Register<TimePicker, bool>(nameof(IsStrictStepEnabled), true)
+ MaxTimeProperty = AvaloniaProperty.Register<TimePicker, TimeOnly?>(nameof(MaxTime))
+ MinTimeProperty = AvaloniaProperty.Register<TimePicker, TimeOnly?>(nameof(MinTime))
- MinuteIncrementProperty = AvaloniaProperty.Register<TimePicker, int>(nameof(MinuteIncrement), 1, coerce: CoerceMinuteIncrement)
+ MinuteIncrementProperty = AvaloniaProperty.Register<TimePicker, int>(nameof(MinuteIncrement), 1, validate: static step => step is >= 1 and <= 59)
- PickerDisplayTimeProperty = AvaloniaProperty.Register<TimePicker, TimeSpan?>(nameof(PickerDisplayTime))
+ PickerDisplayTimeProperty = AvaloniaProperty.Register<TimePicker, TimeOnly?>(nameof(PickerDisplayTime))
- SecondIncrementProperty = AvaloniaProperty.Register<TimePicker, int>(nameof(SecondIncrement), 1, coerce: CoerceSecondIncrement)
+ SecondIncrementProperty = AvaloniaProperty.Register<TimePicker, int>(nameof(SecondIncrement), 1, validate: static step => step is >= 1 and <= 59)
- SelectedTimeProperty = AvaloniaProperty.Register<TimePicker, TimeSpan?>(nameof(SelectedTime), defaultBindingMode: BindingMode.TwoWay, enableDataValidation: true)
+ SelectedTimeProperty = AvaloniaProperty.Register<TimePicker, TimeOnly?>(nameof(SelectedTime), defaultBindingMode: BindingMode.TwoWay, enableDataValidation: true)
```

## `AtomUI.Desktop.Controls.TimerStatistic`

```diff
+ FormatterProperty = AvaloniaProperty.Register<TimerStatistic, Func<TimerStatisticFormatContext, string?>?>(nameof(Formatter))
- RefreshDurationProperty = AvaloniaProperty.Register<TimerStatistic, TimeSpan>(nameof(RefreshDuration), TimeSpan.FromMilliseconds(10))
+ RefreshIntervalProperty = AvaloniaProperty.Register<TimerStatistic, int?>(nameof(RefreshInterval), validate: static value => value is null or > 0)
```

## `AtomUI.Controls.ToggleSwitchContentPanel`

```diff
- OffContentOffsetProperty = AbstractToggleSwitch.OffContentOffsetProperty.AddOwner<ToggleSwitchContentPanel>()
+ OffContentOffsetProperty = AvaloniaProperty.Register<ToggleSwitchContentPanel, Point>(nameof(OffContentOffset))
- OnContentOffsetProperty = AbstractToggleSwitch.OnContentOffsetProperty.AddOwner<ToggleSwitchContentPanel>()
+ OnContentOffsetProperty = AvaloniaProperty.Register<ToggleSwitchContentPanel, Point>(nameof(OnContentOffset))
```

## `AtomUI.Theme.Resources.TokenTransitions`

```diff
- DurationProperty = AvaloniaProperty.RegisterAttached<TokenTransitions, TransitionBase, SharedTokenKind?>("Duration")
+ DurationProperty = AvaloniaProperty.RegisterAttached<TokenTransitions, TransitionBase, SharedTokenKey?>("Duration")
- EasingProperty = AvaloniaProperty.RegisterAttached<TokenTransitions, TransitionBase, SharedTokenKind?>("Easing")
+ EasingProperty = AvaloniaProperty.RegisterAttached<TokenTransitions, TransitionBase, SharedTokenKey?>("Easing")
```

## `AtomUI.Desktop.Controls.ToolTip`

```diff
- BetweenShowDelayProperty = AvaloniaProperty.RegisterAttached<ToolTip, Control, int>("BetweenShowDelay", 100)
+ BetweenShowDelayProperty = AvaloniaProperty.RegisterAttached<ToolTip, Control, int>("BetweenShowDelay", 100, validate: static delay => delay >= 0)
+ IsServiceEnabledProperty = AvaloniaProperty.RegisterAttached<ToolTip, Control, bool>("IsServiceEnabled", defaultValue: true, inherits: true)
+ IsShownWhenDisabledProperty = AvaloniaProperty.RegisterAttached<ToolTip, Control, bool>("IsShownWhenDisabled", defaultValue: false, inherits: true)
- ServiceEnabledProperty = AvaloniaProperty.RegisterAttached<ToolTip, Control, bool>("ServiceEnabled", defaultValue: true, inherits: true)
- ShowDelayProperty = AvaloniaProperty.RegisterAttached<ToolTip, Control, int>("ShowDelay", 400)
+ ShowDelayProperty = AvaloniaProperty.RegisterAttached<ToolTip, Control, int>("ShowDelay", 400, validate: static delay => delay >= 0)
- ShowOnDisabledProperty = AvaloniaProperty.RegisterAttached<ToolTip, Control, bool>("ShowOnDisabled", defaultValue: false, inherits: true)
```

## `AtomUI.Desktop.Controls.Tour`

```diff
- CloseIconProperty = AvaloniaProperty.Register<Tour, IIconTemplate?>(nameof(CloseIcon))
+ CloseIconTemplateProperty = AvaloniaProperty.Register<Tour, IIconTemplate?>(nameof(CloseIconTemplate))
- CurrentIndexProperty = AvaloniaProperty.RegisterDirect<Tour, int>(nameof(CurrentIndex), o => o.CurrentIndex, (o, v) => o.CurrentIndex = v, unsetValue: -1, defaultBindingMode: BindingMode.TwoWay)
+ CurrentIndexProperty = AvaloniaProperty.Register<Tour, int>(nameof(CurrentIndex), 0, defaultBindingMode: BindingMode.TwoWay, coerce: static (sender, index) => ((Tour)sender).NormalizeIndex(index))
+ DescriptionTemplateProperty = AvaloniaProperty.Register<Tour, IDataTemplate?>(nameof(DescriptionTemplate))
- GapOffsetXProperty = AvaloniaProperty.Register<Tour, double>(nameof(GapOffsetX), 6)
- GapOffsetYProperty = AvaloniaProperty.Register<Tour, double>(nameof(GapOffsetY), 6)
+ GapProperty = AvaloniaProperty.Register<Tour, Thickness>(nameof(Gap), new Thickness(6), validate: static gap => IsValidGap(gap.Left) && IsValidGap(gap.Top) && IsValidGap(gap.Right) && IsValidGap(gap.Bottom))
- GapRadiusProperty = AvaloniaProperty.Register<Tour, double>(nameof(GapRadius), 2)
+ GapRadiusProperty = AvaloniaProperty.Register<Tour, CornerRadius>(nameof(GapRadius), new CornerRadius(2), validate: static radius => IsValidGap(radius.TopLeft) && IsValidGap(radius.TopRight) && IsValidGap(radius.BottomRight) && IsValidGap(radius.BottomLeft))
+ IsAutoScrollEnabledProperty = AvaloniaProperty.Register<Tour, bool>(nameof(IsAutoScrollEnabled), true)
- IsDisabledInteractionProperty = AvaloniaProperty.Register<Tour, bool>(nameof(IsDisabledInteraction))
+ IsInteractiveProperty = AvaloniaProperty.Register<Tour, bool>(nameof(IsInteractive), true)
+ IsMaskVisibleProperty = AvaloniaProperty.Register<Tour, bool>(nameof(IsMaskVisible), true)
- IsScrollIntoViewProperty = AvaloniaProperty.Register<Tour, bool>(nameof(IsScrollIntoView), true)
- IsShowMaskProperty = AvaloniaProperty.Register<Tour, bool>(nameof(IsShowMask), true)
- ItemTemplateProperty = AvaloniaProperty.Register<Tour, IDataTemplate?>(nameof(ItemTemplate))
- Steps = new()
```

## `AtomUI.Desktop.Controls.TourStep`

```diff
- CloseIconProperty = AvaloniaProperty.Register<TourStep, PathIcon?>(nameof(CloseIcon))
+ CloseIconTemplateProperty = AvaloniaProperty.Register<TourStep, IIconTemplate?>(nameof(CloseIconTemplate))
+ IsAutoScrollEnabledProperty = AvaloniaProperty.Register<TourStep, bool?>(nameof(IsAutoScrollEnabled))
+ IsInteractiveProperty = AvaloniaProperty.Register<TourStep, bool?>(nameof(IsInteractive))
+ IsMaskVisibleProperty = AvaloniaProperty.Register<TourStep, bool?>(nameof(IsMaskVisible))
- IsScrollIntoViewProperty = AvaloniaProperty.Register<TourStep, bool?>(nameof(IsScrollIntoView))
- IsShowMaskProperty = AvaloniaProperty.Register<TourStep, bool?>(nameof(IsShowMask))
```

## `AtomUI.Desktop.Controls.TransferListView`

```diff
- AutoScrollToSelectedItemProperty.OverrideDefaultValue<TransferListView>(false)
+ IsInitialScrollEnabledProperty.OverrideDefaultValue<TransferListView>(false)
```

## `AtomUI.Desktop.Controls.TreeSelect`

```diff
+ DefaultExpandedPathsProperty = AvaloniaProperty.RegisterDirect<TreeSelect, IList<TreeNodePath>?>(nameof(DefaultExpandedPaths), o => o.DefaultExpandedPaths, (o, v) => o.DefaultExpandedPaths = v)
+ IsFilterEnabledProperty = AvaloniaProperty.Register<TreeSelect, bool>(nameof(IsFilterEnabled))
- IsShowTreeLineProperty = AvaloniaProperty.Register<TreeSelect, bool>(nameof(IsShowTreeLine))
- TreeDefaultExpandedPathsProperty = AvaloniaProperty.RegisterDirect<TreeSelect, IList<TreeNodePath>?>(nameof(TreeDefaultExpandedPaths), o => o.TreeDefaultExpandedPaths, (o, v) => o.TreeDefaultExpandedPaths = v)
```

## `AtomUI.Desktop.Controls.TreeView`

```diff
+ CheckedItemsProperty = AvaloniaProperty.RegisterDirect<TreeView, IList>(nameof(CheckedItems), o => o.CheckedItems, (o, v) => o.CheckedItems = v, defaultBindingMode: BindingMode.TwoWay)
```

## `AtomUI.Desktop.Controls.TreeViewFlyout`

```diff
+ PopupHostModeProperty.OverrideDefaultValue<TreeViewFlyout>(PopupHostMode.Overlay)
- ShouldUseOverlayPopupProperty.OverrideDefaultValue<TreeViewFlyout>(true)
```

## `AtomUI.Desktop.Controls.Upload`

```diff
- AutoUploadProperty = AvaloniaProperty.Register<Upload, bool>(nameof(AutoUpload), true)
+ IsAutoUploadEnabledProperty = AvaloniaProperty.Register<Upload, bool>(nameof(IsAutoUploadEnabled), true)
```

## `AtomUI.Desktop.Controls.WindowMessageManager`

```diff
+ HoverPauseModeProperty = AvaloniaProperty.Register<WindowMessageManager, FeedbackHoverPauseMode>(nameof(HoverPauseMode), FeedbackHoverPauseMode.Auto)
- IsPauseOnHoverProperty = AvaloniaProperty.Register<WindowMessageManager, bool>(nameof(IsPauseOnHover), true)
```

## `AtomUI.Desktop.Controls.WindowNotificationManager`

```diff
+ HoverPauseModeProperty = AvaloniaProperty.Register<WindowNotificationManager, FeedbackHoverPauseMode>(nameof(HoverPauseMode), FeedbackHoverPauseMode.Auto)
- IsPauseOnHoverProperty = AvaloniaProperty.Register<WindowNotificationManager, bool>(nameof(IsPauseOnHover), true)
```
