# Registrations · 属性与事件注册 · AbstractArrowDecoratedBox – AbstractRate

[API index · 变更索引](overview.md)

`-` 6.3.5 · `+` 6.4.0-preview.1

## `AtomUI.Controls.AbstractArrowDecoratedBox`

```diff
+ ArrangedMaskBoundsProperty = AvaloniaProperty.RegisterDirect<AbstractArrowDecoratedBox, Rect>(nameof(ArrangedMaskBounds), static box => box.ArrangedMaskBounds)
```

## `AtomUI.Desktop.Controls.AbstractAutoComplete`

```diff
- AsyncLoadDebounceProperty = AvaloniaProperty.Register<AbstractAutoComplete, TimeSpan>(nameof(AsyncLoadDebounce), TimeSpan.Zero, validate: IsValidAsyncLoadDebounce)
- AsyncLoadTimeoutProperty = AvaloniaProperty.Register<AbstractAutoComplete, TimeSpan>(nameof(AsyncLoadTimeout), TimeSpan.FromSeconds(10))
- ContentLeftAddOnProperty = AddOnDecoratedBox.ContentLeftAddOnProperty.AddOwner<AbstractAutoComplete>()
- ContentLeftAddOnTemplateProperty = AddOnDecoratedBox.ContentLeftAddOnTemplateProperty.AddOwner<AbstractAutoComplete>()
- ContentRightAddOnProperty = AddOnDecoratedBox.ContentRightAddOnProperty.AddOwner<AbstractAutoComplete>()
- ContentRightAddOnTemplateProperty = AddOnDecoratedBox.ContentRightAddOnTemplateProperty.AddOwner<AbstractAutoComplete>()
- DefaultValueProperty = AvaloniaProperty.Register<AbstractAutoComplete, string?>(nameof(DefaultValue))
- DisplayCandidateCountProperty = AvaloniaProperty.Register<AbstractAutoComplete, int>(nameof(DisplayCandidateCount), 10)
- FilterProperty = AvaloniaProperty.Register<AbstractAutoComplete, IValueFilter?>(nameof(Filter))
+ FilterProperty = AvaloniaProperty.Register<AbstractAutoComplete, IValueFilter?>(nameof(Filter), ValueFilterFactory.BuildFilter(ValueFilterMode.StartsWith))
+ InnerLeftContentProperty = AddOnDecoratedBox.InnerLeftContentProperty.AddOwner<AbstractAutoComplete>()
+ InnerLeftContentTemplateProperty = AddOnDecoratedBox.InnerLeftContentTemplateProperty.AddOwner<AbstractAutoComplete>()
+ InnerRightContentProperty = AddOnDecoratedBox.InnerRightContentProperty.AddOwner<AbstractAutoComplete>()
+ InnerRightContentTemplateProperty = AddOnDecoratedBox.InnerRightContentTemplateProperty.AddOwner<AbstractAutoComplete>()
- IsAllowClearProperty = AvaloniaProperty.Register<AbstractAutoComplete, bool>(nameof(IsAllowClear))
+ IsClearButtonEnabledProperty = AvaloniaProperty.Register<AbstractAutoComplete, bool>(nameof(IsClearButtonEnabled))
- IsPopupMatchSelectWidthProperty = AvaloniaProperty.Register<AbstractAutoComplete, bool>(nameof(IsPopupMatchSelectWidth), true)
+ IsQueryEnabledProperty = AvaloniaProperty.Register<AbstractAutoComplete, bool>(nameof(IsQueryEnabled), true)
- MaxDropDownHeightProperty = AvaloniaProperty.Register<AbstractAutoComplete, double>(nameof(MaxDropDownHeight), double.PositiveInfinity, validate: IsValidMaxDropDownHeight)
+ MaxDropDownHeightProperty = AvaloniaProperty.Register<AbstractAutoComplete, double>(nameof(MaxDropDownHeight), double.PositiveInfinity, validate: static value => value >= 0)
+ MaxVisibleOptionsProperty = AvaloniaProperty.Register<AbstractAutoComplete, int>(nameof(MaxVisibleOptions), 10, validate: static count => count > 0)
+ MinQueryLengthProperty = AvaloniaProperty.Register<AbstractAutoComplete, int>(nameof(MinQueryLength), 1, validate: static value => value >= 0)
- MinimumPrefixLengthProperty = AvaloniaProperty.Register<AbstractAutoComplete, int>(nameof(MinimumPrefixLength), 1, validate: IsValidMinimumPrefixLength)
+ PopupHostModeProperty = AvaloniaProperty.Register<AbstractAutoComplete, PopupHostMode>(nameof(PopupHostMode), PopupHostMode.Overlay)
+ PopupWidthProperty = AvaloniaProperty.Register<AbstractAutoComplete, AutoCompletePopupWidth>(nameof(PopupWidth))
+ QueryDelayProperty = AvaloniaProperty.Register<AbstractAutoComplete, TimeSpan>(nameof(QueryDelay), TimeSpan.Zero, validate: IsValidDelay)
+ QueryTimeoutProperty = AvaloniaProperty.Register<AbstractAutoComplete, TimeSpan>(nameof(QueryTimeout), TimeSpan.FromSeconds(10), validate: static value => value == Timeout.InfiniteTimeSpan || IsValidDelay(value))
- ShouldUseOverlayPopupProperty = AvaloniaProperty.Register<AbstractAutoComplete, bool>(nameof(ShouldUseOverlayPopup), true)
- ValueProperty = AvaloniaProperty.Register<AbstractAutoComplete, string?>(nameof(Value))
+ ValueProperty = AvaloniaProperty.Register<AbstractAutoComplete, string?>(nameof(Value), defaultBindingMode: BindingMode.TwoWay, enableDataValidation: true)
```

## `AtomUI.Controls.AbstractAvatar`

```diff
- GapProperty = AvaloniaProperty.Register<AbstractAvatar, double>(nameof(Gap), 4.0)
+ GapProperty = AvaloniaProperty.Register<AbstractAvatar, double>(nameof(Gap), 4.0, validate: static gap => double.IsFinite(gap) && gap >= 0)
+ IconSizeProperty = AvaloniaProperty.Register<AbstractAvatar, double>(nameof(IconSize), double.NaN, validate: static size => double.IsNaN(size) || (double.IsFinite(size) && size >= 0))
- IsFailedProperty = AvaloniaProperty.RegisterDirect<AbstractAvatar, bool>(nameof(IsFailed), control => control.IsFailed)
+ IsImageLoadFailedProperty = AvaloniaProperty.RegisterDirect<AbstractAvatar, bool>(nameof(IsImageLoadFailed), control => control.IsImageLoadFailed)
+ IsImageLoadedProperty = AvaloniaProperty.RegisterDirect<AbstractAvatar, bool>(nameof(IsImageLoaded), control => control.IsImageLoaded)
+ IsImageLoadingProperty = AvaloniaProperty.RegisterDirect<AbstractAvatar, bool>(nameof(IsImageLoading), control => control.IsImageLoading)
- IsLoadedProperty = AvaloniaProperty.RegisterDirect<AbstractAvatar, bool>(nameof(IsLoaded), control => control.IsLoaded)
- IsLoadingProperty = AvaloniaProperty.RegisterDirect<AbstractAvatar, bool>(nameof(IsLoading), control => control.IsLoading)
- SizeProperty = AvaloniaProperty.Register<AbstractAvatar, double>(nameof(Size), double.NaN)
+ SizeProperty = AvaloniaProperty.Register<AbstractAvatar, double>(nameof(Size), double.NaN, validate: static size => double.IsNaN(size) || (double.IsFinite(size) && size >= 0))
- SizeTypeProperty = AvaloniaProperty.Register<AbstractAvatar, CustomizableSizeType>(nameof(SizeType), CustomizableSizeType.Middle)
+ SizeTypeProperty = CustomizableSizeTypeControlProperty.SizeTypeProperty.AddOwner<AbstractAvatar>()
```

## `AtomUI.Controls.Commons.AbstractBackTopFloatButtonHost`

```diff
+ EffectiveTargetProperty = AvaloniaProperty.RegisterDirect<AbstractBackTopFloatButtonHost, AvaScrollViewer?>(nameof(EffectiveTarget), host => host.EffectiveTarget)
```

## `AtomUI.Controls.Commons.AbstractCheckableTagGroup`

```diff
+ EffectiveCheckedItemsProperty = AvaloniaProperty.RegisterDirect<AbstractCheckableTagGroup, IReadOnlyList<object>>(nameof(EffectiveCheckedItems), static group => group.EffectiveCheckedItems)
```

## `AtomUI.Controls.Commons.AbstractCheckBox`

```diff
- IsInteractionEffectEnabledProperty = InteractionEffectAwareControlProperty.IsInteractionEffectEnabledProperty.AddOwner<AbstractCheckBox>()
+ IsVisualFeedbackEnabledProperty = InteractionEffectAwareControlProperty.IsVisualFeedbackEnabledProperty.AddOwner<AbstractCheckBox>()
```

## `AtomUI.Controls.Commons.AbstractCheckBoxGroup`

```diff
- ItemTemplateProperty = ItemsControl.ItemTemplateProperty.AddOwner<AbstractCheckBoxGroup>()
- ItemsSourceProperty = ItemsControl.ItemsSourceProperty.AddOwner<AbstractCheckBoxGroup>()
```

## `AtomUI.Controls.Commons.AbstractCircleProgress`

```diff
- ShapeStrokeLineCapProperty = AvaloniaProperty.RegisterDirect<AbstractCircleProgress, PenLineCap>(nameof(ShapeStrokeLineCap), owner => owner.ShapeStrokeLineCap, (owner, value) => owner.ShapeStrokeLineCap = value)
+ ShapeStrokeLineCapProperty = AvaloniaProperty.RegisterDirect<AbstractCircleProgress, PenLineCap>(nameof(ShapeStrokeLineCap), owner => owner.ShapeStrokeLineCap)
- StepGapProperty = AvaloniaProperty.Register<AbstractCircleProgress, double>(nameof(StepGap), 2, coerce: (o, v) => Math.Max(v, 0))
+ StepGapProperty = AvaloniaProperty.Register<AbstractCircleProgress, double>(nameof(StepGap), 2, validate: double.IsFinite, coerce: (o, v) => Math.Max(v, 0))
```

## `AtomUI.Controls.AbstractCollapseItem`

```diff
+ IsExpandIconVisibleProperty = AvaloniaProperty.Register<AbstractCollapseItem, bool>(nameof(IsExpandIconVisible), true)
- IsShowExpandIconProperty = AvaloniaProperty.Register<AbstractCollapseItem, bool>(nameof(IsShowExpandIcon), true)
```

## `AtomUI.Desktop.Controls.AbstractColorPicker`

```diff
+ IsClearButtonEnabledProperty = AbstractColorPickerView.IsClearButtonEnabledProperty.AddOwner<AbstractColorPicker>()
- IsClearEnabledProperty = AbstractColorPickerView.IsClearEnabledProperty.AddOwner<AbstractColorPicker>()
+ PopupHostModeProperty = AvaloniaProperty.Register<AbstractColorPicker, PopupHostMode>(nameof(PopupHostMode), PopupHostMode.Overlay)
- ShouldUseOverlayPopupProperty = AvaloniaProperty.Register<AbstractColorPicker, bool>(nameof(ShouldUseOverlayPopup), true)
+ SpectrumAxesProperty = AbstractColorPickerView.SpectrumAxesProperty.AddOwner<AbstractColorPicker>()
```

## `AtomUI.Desktop.Controls.AbstractColorPickerView`

```diff
- ColorSpectrumComponentsProperty = AvaloniaProperty.Register<AbstractColorPickerView, ColorSpectrumComponents>(nameof(ColorSpectrumComponents), ColorSpectrumComponents.HueSaturation)
+ IsClearButtonEnabledProperty = AvaloniaProperty.Register<AbstractColorPickerView, bool>(nameof(IsClearButtonEnabled))
- IsClearEnabledProperty = AvaloniaProperty.Register<AbstractColorPickerView, bool>(nameof(IsClearEnabled))
+ SpectrumAxesProperty = AvaloniaProperty.Register<AbstractColorPickerView, ColorSpectrumComponents>(nameof(SpectrumAxes), ColorSpectrumComponents.SaturationValue)
```

## `AtomUI.Controls.Commons.AbstractCompositeSkeleton`

```diff
- AvatarSizeProperty = AvaloniaProperty.Register<AbstractCompositeSkeleton, double>(nameof(AvatarSize), Double.NaN)
+ AvatarSizeProperty = AvaloniaProperty.Register<AbstractCompositeSkeleton, double>(nameof(AvatarSize), double.NaN, validate: IsValidAvatarSize)
- ParagraphLastLineWidthProperty = AvaloniaProperty.Register<AbstractCompositeSkeleton, Dimension>(nameof(ParagraphLastLineWidth), new Dimension(61.0, DimensionUnitType.Percentage))
+ ParagraphLastLineWidthProperty = AvaloniaProperty.Register<AbstractCompositeSkeleton, Dimension>(nameof(ParagraphLastLineWidth), new Dimension(61.0, DimensionUnitType.Percentage), validate: AbstractSkeletonLine.IsValidLineWidth)
- ParagraphLineWidthsProperty = AvaloniaProperty.Register<AbstractCompositeSkeleton, List<Dimension>?>(nameof(ParagraphLineWidths))
+ ParagraphLineWidthsProperty = AvaloniaProperty.Register<AbstractCompositeSkeleton, IReadOnlyList<Dimension>?>(nameof(ParagraphLineWidths))
- TitleWidthProperty = AvaloniaProperty.Register<AbstractCompositeSkeleton, Dimension>(nameof(TitleWidth), new Dimension(50, DimensionUnitType.Percentage))
+ TitleWidthProperty = AvaloniaProperty.Register<AbstractCompositeSkeleton, Dimension>(nameof(TitleWidth), new Dimension(50, DimensionUnitType.Percentage), validate: AbstractSkeletonLine.IsValidLineWidth)
```

## `AtomUI.Controls.Commons.AbstractCountBadge`

```diff
- BadgeIsVisibleProperty = AvaloniaProperty.Register<AbstractCountBadge, bool>(nameof(BadgeIsVisible), true)
- DecoratedTargetProperty = AvaloniaProperty.Register<AbstractCountBadge, Control?>(nameof(DecoratedTarget))
- HideMotionProperty = AvaloniaProperty.Register<AbstractCountBadge, AbstractMotion?>(nameof(HideMotion))
- HorizontalAlignmentProperty.OverrideDefaultValue<AbstractCountBadge>(Avalonia.Layout.HorizontalAlignment.Left)
- IsBorderedProperty = AvaloniaProperty.Register<AbstractCountBadge, bool>(nameof(IsBordered), true)
- IsMotionEnabledProperty = MotionAwareControlProperty.IsMotionEnabledProperty.AddOwner<AbstractCountBadge>()
- OffsetProperty = AvaloniaProperty.Register<AbstractCountBadge, Point>(nameof(Offset))
- ShowMotionProperty = AvaloniaProperty.Register<AbstractCountBadge, AbstractMotion?>(nameof(ShowMotion))
- VerticalAlignmentProperty.OverrideDefaultValue<AbstractCountBadge>(Avalonia.Layout.VerticalAlignment.Top)
```

## `AtomUI.Controls.Commons.AbstractDotBadge`

```diff
- BadgeIsVisibleProperty = AvaloniaProperty.Register<AbstractDotBadge, bool>(nameof(BadgeIsVisible), true)
- DecoratedTargetProperty = AvaloniaProperty.Register<AbstractDotBadge, Control?>(nameof(DecoratedTarget))
- HideMotionProperty = AbstractCountBadge.HideMotionProperty.AddOwner<AbstractDotBadge>()
- HorizontalAlignmentProperty.OverrideDefaultValue<AbstractDotBadge>(HorizontalAlignment.Left)
- IsBorderedProperty = AvaloniaProperty.Register<AbstractDotBadge, bool>(nameof(IsBordered))
- IsMotionEnabledProperty = MotionAwareControlProperty.IsMotionEnabledProperty.AddOwner<AbstractDotBadge>()
- OffsetProperty = AvaloniaProperty.Register<AbstractDotBadge, Point>(nameof(Offset))
- ShowMotionProperty = AbstractCountBadge.ShowMotionProperty.AddOwner<AbstractDotBadge>()
- VerticalAlignmentProperty.OverrideDefaultValue<AbstractDotBadge>(VerticalAlignment.Top)
```

## `AtomUI.Controls.Commons.AbstractEmpty`

```diff
- ImagePathProperty = AvaloniaProperty.Register<AbstractEmpty, string?>(nameof(ImagePath))
- ImageSourceProperty = AvaloniaProperty.Register<AbstractEmpty, string?>(nameof(ImageSource))
+ IsDescriptionSpaceReservedProperty = AvaloniaProperty.Register<AbstractEmpty, bool>(nameof(IsDescriptionSpaceReserved), false)
+ IsImageVisibleProperty = AvaloniaProperty.Register<AbstractEmpty, bool>(nameof(IsImageVisible), true)
+ SvgMarkupProperty = AvaloniaProperty.Register<AbstractEmpty, string?>(nameof(SvgMarkup))
+ SvgPathProperty = AvaloniaProperty.Register<AbstractEmpty, string?>(nameof(SvgPath))
```

## `AtomUI.Controls.Commons.AbstractFloatButton`

```diff
- HrefProperty = AvaloniaProperty.Register<AbstractFloatButton, Uri?>(nameof(Href))
- IsMotionEnabledProperty = MotionAwareControlProperty.IsMotionEnabledProperty.AddOwner<AbstractFloatButton>()
+ IsMotionEnabledProperty = MotionAwareControlProperty.IsMotionEnabledProperty.AddOwner<AbstractFloatButton>(new StyledPropertyMetadata<bool>(coerce: static (owner, value) => (owner as AbstractFloatButton)?._groupOptions?.IsMotionEnabled ?? value))
- ShapeProperty = AvaloniaProperty.Register<AbstractFloatButton, FloatButtonShape>(nameof(Shape), FloatButtonShape.Circle)
+ ShapeProperty = AvaloniaProperty.Register<AbstractFloatButton, FloatButtonShape>(nameof(Shape), FloatButtonShape.Circle, coerce: static (owner, value) => (owner as AbstractFloatButton)?._groupOptions?.Shape ?? value)
```

## `AtomUI.Controls.Commons.AbstractFloatButtonHost`

```diff
- HrefProperty = AbstractFloatButton.HrefProperty.AddOwner<AbstractFloatButtonHost>()
```

## `AtomUI.Controls.AbstractForm`

```diff
+ ValidateScopeProperty = AvaloniaProperty.Register<AbstractForm, FormValidateScope>(nameof(ValidateScope), FormValidateScope.VisibleOnly)
```

## `AtomUI.Controls.AbstractFormItem`

```diff
+ IsValidatedWhenHiddenProperty = AvaloniaProperty.Register<AbstractFormItem, bool?>(nameof(IsValidatedWhenHidden))
```

## `AtomUI.Controls.Commons.AbstractGeneralDashboardProgress`

```diff
- GapDegreeProperty = AvaloniaProperty.Register<AbstractGeneralDashboardProgress, double>(nameof(GapDegree), DEFAULT_GAP_DEGREE, coerce: (o, value) => Math.Clamp(value, MIN_GAP_DEGREE, MAX_GAP_DEGREE))
+ GapDegreeProperty = AvaloniaProperty.Register<AbstractGeneralDashboardProgress, double>(nameof(GapDegree), DEFAULT_GAP_DEGREE, validate: double.IsFinite, coerce: (o, value) => Math.Clamp(value, MIN_GAP_DEGREE, MAX_GAP_DEGREE))
```

## `AtomUI.Controls.Commons.AbstractGeneralStepsProgressBar`

```diff
- ChunkHeightProperty = AvaloniaProperty.Register<AbstractGeneralStepsProgressBar, double>(nameof(ChunkHeight), double.NaN, coerce: (o, v) => Math.Max(v, 1))
- ChunkWidthProperty = AvaloniaProperty.Register<AbstractGeneralStepsProgressBar, double>(nameof(ChunkWidth), double.NaN, coerce: (o, v) => Math.Max(v, 1))
+ StepBrushesProperty = AvaloniaProperty.Register<AbstractGeneralStepsProgressBar, IReadOnlyList<IBrush?>?>(nameof(StepBrushes))
+ StepLengthProperty = AvaloniaProperty.Register<AbstractGeneralStepsProgressBar, double>(nameof(StepLength), double.NaN, coerce: (o, v) => Math.Max(v, 1))
- StepsStrokeBrushProperty = AvaloniaProperty.Register<AbstractGeneralStepsProgressBar, List<IBrush>?>(nameof(StepsStrokeBrush))
```

## `AtomUI.Controls.Commons.AbstractIconButton`

```diff
+ IsFlyoutOpenProperty = AvaloniaProperty.RegisterDirect<AbstractIconButton, bool>(nameof(IsFlyoutOpen), static button => button.IsFlyoutOpen)
```

## `AtomUI.Desktop.Controls.AbstractImagePreviewer`

```diff
- CoverIndexProperty = AvaloniaProperty.Register<AbstractImagePreviewer, int>(nameof(CoverIndex), 0, coerce: CoerceNonNegativeValue)
+ IsCoverMaskEnabledProperty = AvaloniaProperty.Register<AbstractImagePreviewer, bool>(nameof(IsCoverMaskEnabled), true)
```

## `AtomUI.Controls.Commons.AbstractLineProgress`

```diff
+ PercentageLabelBrushProperty = AvaloniaProperty.Register<AbstractLineProgress, IBrush?>(nameof(PercentageLabelBrush))
- PercentageLabelColorProperty = AvaloniaProperty.Register<AbstractLineProgress, IBrush?>(nameof(PercentageLabelColor))
```

## `AtomUI.Controls.Commons.AbstractMarqueeLabel`

```diff
- CycleSpaceProperty = AvaloniaProperty.Register<AbstractMarqueeLabel, double>(nameof(CycleSpace))
- MoveSpeedProperty = AvaloniaProperty.Register<AbstractMarqueeLabel, double>(nameof(MoveSpeed), 150)
+ RepeatSpacingProperty = AvaloniaProperty.Register<AbstractMarqueeLabel, double>(nameof(RepeatSpacing), double.NaN)
+ ScrollSpeedProperty = AvaloniaProperty.Register<AbstractMarqueeLabel, double>(nameof(ScrollSpeed), 37.5)
```

## `AtomUI.Controls.AbstractNumericUpDown`

```diff
- StringValueProperty = AvaloniaProperty.Register<AbstractNumericUpDown, string?>(nameof(StringValue))
+ StringValueProperty = AvaloniaProperty.Register<AbstractNumericUpDown, string?>(nameof(StringValue), defaultBindingMode: BindingMode.TwoWay, enableDataValidation: true)
```

## `AtomUI.Controls.Commons.AbstractOptionButton`

```diff
- ButtonStyleProperty = AvaloniaProperty.Register<AbstractOptionButton, OptionButtonStyle>(nameof(ButtonStyle))
+ ButtonStyleProperty = AbstractOptionButtonGroup.ButtonStyleProperty.AddOwner<AbstractOptionButton>()
+ GroupPositionProperty = AvaloniaProperty.RegisterDirect<AbstractOptionButton, OptionButtonPosition>(nameof(GroupPosition), option => option.GroupPosition)
```

## `AtomUI.Controls.Commons.AbstractOptionButtonGroup`

```diff
- ButtonStyleProperty = AvaloniaProperty.Register<AbstractOptionButtonGroup, OptionButtonStyle>(nameof(ButtonStyle))
+ ButtonStyleProperty = AvaloniaProperty.Register<AbstractOptionButtonGroup, OptionButtonStyle>(nameof(ButtonStyle), inherits: true)
- IsInteractionEffectEnabledProperty = InteractionEffectAwareControlProperty.IsInteractionEffectEnabledProperty.AddOwner<AbstractOptionButtonGroup>()
+ IsVisualFeedbackEnabledProperty = InteractionEffectAwareControlProperty.IsVisualFeedbackEnabledProperty.AddOwner<AbstractOptionButtonGroup>()
- OptionCheckedChangedEvent = RoutedEvent.Register<AbstractOptionButtonGroup, OptionCheckedChangedEventArgs>(nameof(OptionCheckedChanged), RoutingStrategies.Bubble)
+ OptionCheckedEvent = RoutedEvent.Register<AbstractOptionButtonGroup, OptionCheckedEventArgs>(nameof(OptionChecked), RoutingStrategies.Bubble)
- SelectionModeProperty.OverrideDefaultValue<AbstractOptionButtonGroup>(SelectionMode.Single | SelectionMode.AlwaysSelected)
```

## `AtomUI.Controls.AbstractOtpInput`

```diff
- FormatterProperty = AvaloniaProperty.Register<AbstractOtpInput, Func<string, string>?>(nameof(Formatter))
+ InputFormatterProperty = AvaloniaProperty.Register<AbstractOtpInput, Func<string, string>?>(nameof(InputFormatter))
- LengthProperty = AvaloniaProperty.Register<AbstractOtpInput, int>(nameof(Length), 6, coerce: (owner, value) => ((AbstractOtpInput)owner).NormalizeLength(value))
+ LengthProperty = AvaloniaProperty.Register<AbstractOtpInput, int>(nameof(Length), 6, coerce: static (owner, value) => Math.Max(1, ((AbstractOtpInput)owner).NormalizeLength(value)))
+ TextFormatterProperty = AvaloniaProperty.Register<AbstractOtpInput, Func<string, string>?>(nameof(TextFormatter))
- TextProperty = AvaloniaProperty.Register<AbstractOtpInput, string?>(nameof(Text), defaultBindingMode: BindingMode.TwoWay, coerce: CoerceText)
+ TextProperty = AvaloniaProperty.Register<AbstractOtpInput, string?>(nameof(Text), defaultBindingMode: BindingMode.TwoWay, enableDataValidation: true, coerce: static (owner, value) => ((AbstractOtpInput)owner).CoerceText(value))
```

## `AtomUI.Controls.Commons.AbstractOverlayBadge`

```diff
+ DecoratedTargetProperty = AvaloniaProperty.Register<AbstractOverlayBadge, Control?>(nameof(DecoratedTarget))
+ HideMotionProperty = AvaloniaProperty.Register<AbstractOverlayBadge, AbstractMotion?>(nameof(HideMotion))
+ HorizontalAlignmentProperty.OverrideDefaultValue<AbstractOverlayBadge>(HorizontalAlignment.Left)
+ IsBadgeVisibleProperty = AvaloniaProperty.Register<AbstractOverlayBadge, bool>(nameof(IsBadgeVisible), true)
+ IsBorderedProperty = AvaloniaProperty.Register<AbstractOverlayBadge, bool>(nameof(IsBordered), true)
+ IsEffectiveBadgeVisibleProperty = AvaloniaProperty.RegisterDirect<AbstractOverlayBadge, bool>(nameof(IsEffectiveBadgeVisible), owner => owner.IsEffectiveBadgeVisible)
+ IsMotionEnabledProperty = MotionAwareControlProperty.IsMotionEnabledProperty.AddOwner<AbstractOverlayBadge>()
+ OffsetProperty = AvaloniaProperty.Register<AbstractOverlayBadge, Point>(nameof(Offset))
+ ShowMotionProperty = AvaloniaProperty.Register<AbstractOverlayBadge, AbstractMotion?>(nameof(ShowMotion))
+ VerticalAlignmentProperty.OverrideDefaultValue<AbstractOverlayBadge>(VerticalAlignment.Top)
```

## `AtomUI.Desktop.Controls.AbstractPagination`

```diff
- PageCountProperty = AvaloniaProperty.RegisterDirect<AbstractPagination, int>(nameof(PageCount), o => o.PageCount, (o, v) => o.PageCount = v)
+ PageCountProperty = AvaloniaProperty.RegisterDirect<AbstractPagination, int>(nameof(PageCount), o => o.PageCount)
- PageSizeProperty = AvaloniaProperty.Register<AbstractPagination, int>(nameof(PageSize), DefaultPageSize, defaultBindingMode: BindingMode.TwoWay, validate: PageSizeValidator)
+ PageSizeProperty = AvaloniaProperty.Register<AbstractPagination, int>(nameof(PageSize), DefaultPageSize, defaultBindingMode: BindingMode.TwoWay, validate: v => v >= 0)
```

## `AtomUI.Controls.Commons.AbstractProgressBar`

```diff
- EffectiveStrokeThicknessProperty = AvaloniaProperty.RegisterDirect<AbstractProgressBar, double>(nameof(EffectiveStrokeThickness), o => o.EffectiveStrokeThickness, (o, v) => o.EffectiveStrokeThickness = v)
+ EffectiveStrokeThicknessProperty = AvaloniaProperty.RegisterDirect<AbstractProgressBar, double>(nameof(EffectiveStrokeThickness), o => o.EffectiveStrokeThickness)
- GrooveBrushProperty = AvaloniaProperty.Register<AbstractProgressBar, IBrush?>(nameof(GrooveBrush))
- IndicatorThicknessProperty = AvaloniaProperty.Register<AbstractProgressBar, double>(nameof(IndicatorThickness), double.NaN)
- PercentageProperty = AvaloniaProperty.RegisterDirect<AbstractProgressBar, double>(nameof(Percentage), o => o.Percentage, (o, v) => o.Percentage = v)
+ PercentageProperty = AvaloniaProperty.RegisterDirect<AbstractProgressBar, double>(nameof(Percentage), o => o.Percentage)
+ RailBrushProperty = AvaloniaProperty.Register<AbstractProgressBar, IBrush?>(nameof(RailBrush))
+ StrokeThicknessProperty = AvaloniaProperty.Register<AbstractProgressBar, double>(nameof(StrokeThickness), double.NaN, validate: value => double.IsNaN(value) || double.IsFinite(value) && value >= 0)
- TrailColorProperty = AvaloniaProperty.Register<AbstractProgressBar, Color?>(nameof(TrailColor))
```

## `AtomUI.Controls.Commons.AbstractQRCode`

```diff
+ CodeBrushProperty = AvaloniaProperty.Register<AbstractQRCode, IBrush?>(nameof(CodeBrush))
- ColorProperty = AvaloniaProperty.Register<AbstractQRCode, IBrush?>(nameof(Color))
- EccLevelProperty = AvaloniaProperty.Register<AbstractQRCode, QRCodeEccLevel>(nameof(EccLevel), QRCodeEccLevel.M)
+ EccLevelProperty = AvaloniaProperty.Register<AbstractQRCode, QRCodeEccLevel>(nameof(EccLevel), QRCodeEccLevel.M, validate: static level => level is >= QRCodeEccLevel.L and <= QRCodeEccLevel.H)
+ EffectiveIconSizeProperty = AvaloniaProperty.RegisterDirect<AbstractQRCode, int>(nameof(EffectiveIconSize), owner => owner.EffectiveIconSize)
+ IconBackgroundProperty = AvaloniaProperty.Register<AbstractQRCode, IBrush?>(nameof(IconBackground))
- IconBgColorProperty = AvaloniaProperty.Register<AbstractQRCode, IBrush?>(nameof(IconBgColor))
- IconSizeProperty = AvaloniaProperty.Register<AbstractQRCode, int>(nameof(IconSize), 40)
+ IconSizeProperty = AvaloniaProperty.Register<AbstractQRCode, int?>(nameof(IconSize))
- SizeProperty = AvaloniaProperty.Register<AbstractQRCode, int>(nameof(Size), 160)
+ SizeProperty = AvaloniaProperty.Register<AbstractQRCode, int>(nameof(Size), 160, coerce: static (_, value) => Math.Max(1, value))
- StatusProperty = AvaloniaProperty.Register<AbstractQRCode, QRCodeStatus>(nameof(Status))
+ StatusProperty = AvaloniaProperty.Register<AbstractQRCode, QRCodeStatus>(nameof(Status), validate: static status => status is >= QRCodeStatus.Active and <= QRCodeStatus.Scanned)
- ValueProperty = AvaloniaProperty.Register<AbstractQRCode, string>(nameof(Value))
+ ValueProperty = AvaloniaProperty.Register<AbstractQRCode, string?>(nameof(Value))
```

## `AtomUI.Controls.Commons.AbstractRadioButton`

```diff
- IsInteractionEffectEnabledProperty = InteractionEffectAwareControlProperty.IsInteractionEffectEnabledProperty.AddOwner<AbstractRadioButton>()
+ IsVisualFeedbackEnabledProperty = InteractionEffectAwareControlProperty.IsVisualFeedbackEnabledProperty.AddOwner<AbstractRadioButton>()
```

## `AtomUI.Controls.Commons.AbstractRadioButtonGroup`

```diff
+ EffectiveCheckedItemProperty = AvaloniaProperty.RegisterDirect<AbstractRadioButtonGroup, object?>(nameof(EffectiveCheckedItem), group => group.EffectiveCheckedItem)
```

## `AtomUI.Controls.Commons.AbstractRate`

```diff
- CountProperty = AvaloniaProperty.Register<AbstractRate, int>(nameof(Count), 5)
+ CountProperty = AvaloniaProperty.Register<AbstractRate, int>(nameof(Count), 5, coerce: static (_, count) => Math.Max(0, count))
- DefaultValueProperty = AvaloniaProperty.Register<AbstractRate, double>(nameof(DefaultValue), 0)
+ DefaultValueProperty = AvaloniaProperty.Register<AbstractRate, double?>(nameof(DefaultValue))
+ DisplayValueProperty = AvaloniaProperty.RegisterDirect<AbstractRate, double?>(nameof(DisplayValue), owner => owner.DisplayValue)
- ValueProperty = AvaloniaProperty.Register<AbstractRate, double>(nameof(Value), double.NaN, defaultBindingMode: BindingMode.TwoWay, enableDataValidation: true)
+ ValueProperty = AvaloniaProperty.Register<AbstractRate, double?>(nameof(Value), coerce: static (owner, value) => value is { } stars ? ((AbstractRate)owner).NormalizeValue(stars) : null, defaultBindingMode: BindingMode.TwoWay, enableDataValidation: true)
```
