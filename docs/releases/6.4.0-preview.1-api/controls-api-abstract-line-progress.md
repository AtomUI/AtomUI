# `AtomUI.Controls.dll` · API · AbstractLineProgress – AbstractSpace

[API index · 变更索引](overview.md)

`-` 6.3.5 · `+` 6.4.0-preview.1 · `net8.0` · `net10.0` · `net11.0`

## `AtomUI.Controls.Commons.AbstractLineProgress`

```diff
+ public static readonly Avalonia.StyledProperty<Avalonia.Media.IBrush?> PercentageLabelBrushProperty
- public static readonly Avalonia.StyledProperty<Avalonia.Media.IBrush?> PercentageLabelColorProperty
+ private protected virtual Avalonia.Media.IBrush? AutomaticLabelBrush { get; }
+ public Avalonia.Media.IBrush? PercentageLabelBrush { get; set; }
- public Avalonia.Media.IBrush? PercentageLabelColor { get; set; }
+ protected static void AffectsProgressInfoSize<T>(params Avalonia.AvaloniaProperty[] properties) where T : AtomUI.Controls.Commons.AbstractLineProgress
+ private protected Avalonia.Rect GetOuterInfoBounds(Avalonia.Rect bounds, AtomUI.Controls.LinePercentAlignment alignment)
+ private protected Avalonia.Rect GetTrackBounds(Avalonia.Rect bounds, AtomUI.Controls.LinePercentAlignment alignment)
+ protected void InvalidateProgressInfoSize()
- protected override void NotifyHandleExtraInfoVisibility()
- protected override void NotifyProgressInfoContentChanged()
+ protected override void OnProgressInfoContentChanged()
+ private protected void UpdatePercentageLabelBrush()
```

## `AtomUI.Controls.Commons.AbstractMarqueeLabel`

```diff
- public static readonly Avalonia.StyledProperty<double> CycleSpaceProperty
- public static readonly Avalonia.StyledProperty<double> MoveSpeedProperty
+ public static readonly Avalonia.StyledProperty<double> RepeatSpacingProperty
+ public static readonly Avalonia.StyledProperty<double> ScrollSpeedProperty
- public double CycleSpace { get; set; }
- public double MoveSpeed { get; set; }
+ public double RepeatSpacing { get; set; }
+ public double ScrollSpeed { get; set; }
- public override sealed void ApplyTemplate()
+ protected override Avalonia.Size ArrangeOverride(Avalonia.Size finalSize)
- protected override Avalonia.Size MeasureOverride(Avalonia.Size availableSize)
```

## `AtomUI.Controls.AbstractNumericUpDown`

```diff
+ protected override void OnInitialized()
+ protected override void OnTextConverterChanged(Avalonia.Data.Converters.IValueConverter? oldValue, Avalonia.Data.Converters.IValueConverter? newValue)
```

## `AtomUI.Controls.Commons.AbstractOptionButton`

```diff
- [Avalonia.Controls.Metadata.TemplatePartAttribute("PART_Frame", typeof(Avalonia.Controls.Control))] public abstract class AtomUI.Controls.Commons.AbstractOptionButton : Avalonia.Controls.RadioButton
+ [Avalonia.Controls.Metadata.TemplatePartAttribute("PART_Frame", typeof(Avalonia.Controls.Control))] public abstract class AtomUI.Controls.Commons.AbstractOptionButton : Avalonia.Controls.Primitives.ToggleButton
+ public static readonly Avalonia.DirectProperty<AtomUI.Controls.Commons.AbstractOptionButton, AtomUI.Controls.OptionButtonPosition> GroupPositionProperty
+ public AtomUI.Controls.OptionButtonPosition GroupPosition { get; }
- public AbstractOptionButton()
+ protected AbstractOptionButton()
+ protected override Avalonia.Automation.Peers.AutomationPeer OnCreateAutomationPeer()
- protected override void OnPointerEntered(Avalonia.Input.PointerEventArgs e)
- protected override void OnPointerExited(Avalonia.Input.PointerEventArgs e)
- protected override void OnPointerPressed(Avalonia.Input.PointerPressedEventArgs e)
- protected override void OnPointerReleased(Avalonia.Input.PointerReleasedEventArgs e)
+ protected override void Toggle()
```

## `AtomUI.Controls.Commons.AbstractOptionButtonGroup`

```diff
- public static readonly Avalonia.StyledProperty<bool> IsInteractionEffectEnabledProperty
+ public static readonly Avalonia.StyledProperty<bool> IsVisualFeedbackEnabledProperty
- public static readonly Avalonia.Interactivity.RoutedEvent<AtomUI.Controls.OptionCheckedChangedEventArgs> OptionCheckedChangedEvent
+ public static readonly Avalonia.Interactivity.RoutedEvent<AtomUI.Controls.OptionCheckedEventArgs> OptionCheckedEvent
- public bool IsInteractionEffectEnabled { get; set; }
+ public bool IsVisualFeedbackEnabled { get; set; }
+ public event System.EventHandler<AtomUI.Controls.OptionCheckedEventArgs>? OptionChecked
- public event System.EventHandler<AtomUI.Controls.OptionCheckedChangedEventArgs>? OptionCheckedChanged
- protected override void OnAttachedToVisualTree(Avalonia.VisualTreeAttachmentEventArgs e)
+ protected override Avalonia.Automation.Peers.AutomationPeer OnCreateAutomationPeer()
- protected override void OnDetachedFromVisualTree(Avalonia.VisualTreeAttachmentEventArgs e)
+ protected override void OnKeyDown(Avalonia.Input.KeyEventArgs e)
+ protected override void OnTemplateChanged(Avalonia.AvaloniaPropertyChangedEventArgs e)
```

## `AtomUI.Controls.AbstractOtpInput`

```diff
- public static readonly Avalonia.StyledProperty<System.Func<string, string>?> FormatterProperty
+ public static readonly Avalonia.StyledProperty<System.Func<string, string>?> InputFormatterProperty
+ public static readonly Avalonia.StyledProperty<System.Func<string, string>?> TextFormatterProperty
- public System.Func<string, string>? Formatter { get; set; }
+ public System.Func<string, string>? InputFormatter { get; set; }
+ public System.Func<string, string>? TextFormatter { get; set; }
+ protected override Avalonia.Automation.Peers.AutomationPeer OnCreateAutomationPeer()
+ protected override void OnDetachedFromVisualTree(Avalonia.VisualTreeAttachmentEventArgs e)
- protected override void OnGotFocus(Avalonia.Input.FocusChangedEventArgs e)
+ protected override void OnInitialized()
```

## `AtomUI.Controls.Commons.AbstractOverlayBadge`

```diff
+ public abstract class AtomUI.Controls.Commons.AbstractOverlayBadge : Avalonia.Controls.Control, AtomUI.Controls.IMotionAwareControl
+ public static readonly Avalonia.StyledProperty<Avalonia.Controls.Control?> DecoratedTargetProperty
+ public static readonly Avalonia.StyledProperty<AtomUI.Animations.AbstractMotion?> HideMotionProperty
+ public static readonly Avalonia.StyledProperty<bool> IsBadgeVisibleProperty
+ public static readonly Avalonia.StyledProperty<bool> IsBorderedProperty
+ public static readonly Avalonia.DirectProperty<AtomUI.Controls.Commons.AbstractOverlayBadge, bool> IsEffectiveBadgeVisibleProperty
+ public static readonly Avalonia.StyledProperty<bool> IsMotionEnabledProperty
+ public static readonly Avalonia.StyledProperty<Avalonia.Point> OffsetProperty
+ public static readonly Avalonia.StyledProperty<AtomUI.Animations.AbstractMotion?> ShowMotionProperty
+ [Avalonia.Metadata.ContentAttribute] public Avalonia.Controls.Control? DecoratedTarget { get; set; }
+ public AtomUI.Animations.AbstractMotion? HideMotion { get; set; }
+ public bool IsBadgeVisible { get; set; }
+ public bool IsBordered { get; set; }
+ private protected abstract bool IsColorThemeDependent { get; }
+ private protected virtual bool IsContentVisible { get; }
+ public bool IsEffectiveBadgeVisible { get; private set; }
+ public bool IsMotionEnabled { get; set; }
+ public Avalonia.Point Offset { get; set; }
+ public AtomUI.Animations.AbstractMotion? ShowMotion { get; set; }
+ private protected AbstractOverlayBadge()
+ private protected abstract void ApplyColor(AtomUI.Controls.Commons.BadgeAdorner indicator)
+ private protected abstract AtomUI.Controls.Commons.BadgeAdorner CreateAdorner()
+ protected override void OnAttachedToVisualTree(Avalonia.VisualTreeAttachmentEventArgs e)
+ protected override void OnDetachedFromVisualTree(Avalonia.VisualTreeAttachmentEventArgs e)
+ protected override void OnLoaded(Avalonia.Interactivity.RoutedEventArgs e)
+ protected override void OnPropertyChanged(Avalonia.AvaloniaPropertyChangedEventArgs change)
+ private protected void UpdateColorTracking()
+ private protected abstract void UpdateContent(AtomUI.Controls.Commons.BadgeAdorner indicator)
+ private protected void UpdateIndicator()
```

## `AtomUI.Controls.Commons.AbstractProgressBar`

```diff
- [Avalonia.Controls.Metadata.PseudoClassesAttribute({":indeterminate", ":completed"})] public abstract class AtomUI.Controls.Commons.AbstractProgressBar : Avalonia.Controls.Primitives.RangeBase, AtomUI.Controls.IMotionAwareControl, AtomUI.Controls.ISizeTypeAware
+ [Avalonia.Controls.Metadata.PseudoClassesAttribute({":indeterminate", ":completed", ":value-zero"})] public abstract class AtomUI.Controls.Commons.AbstractProgressBar : Avalonia.Controls.Primitives.RangeBase, AtomUI.Controls.IMotionAwareControl, AtomUI.Controls.ISizeTypeAware
- public static readonly Avalonia.StyledProperty<Avalonia.Media.IBrush?> GrooveBrushProperty
- public static readonly Avalonia.StyledProperty<double> IndicatorThicknessProperty
- private protected Avalonia.Controls.Panel? ProgressIndicator
+ public static readonly Avalonia.StyledProperty<Avalonia.Media.IBrush?> RailBrushProperty
+ public static readonly Avalonia.StyledProperty<double> StrokeThicknessProperty
- public static readonly Avalonia.StyledProperty<Avalonia.Media.Color?> TrailColorProperty
- public Avalonia.Media.IBrush? GrooveBrush { get; set; }
- public double IndicatorThickness { get; set; }
+ public Avalonia.Media.IBrush? RailBrush { get; set; }
+ public double StrokeThickness { get; set; }
+ private protected double SuccessRatio { get; }
- public Avalonia.Media.Color? TrailColor { get; set; }
+ private protected virtual bool UsesInlinePercentage { get; }
- public AbstractProgressBar()
+ protected AbstractProgressBar()
- private protected void ArrangeProgressIndicator(Avalonia.Rect bounds)
+ protected virtual bool CanPresentProgressInfo(AtomUI.Controls.Commons.ProgressInfoKind kind)
- protected virtual void NotifyHandleExtraInfoVisibility()
- protected virtual void NotifyProgressInfoContentChanged()
- protected virtual void NotifyUpdateProgress()
+ protected virtual void OnProgressInfoContentChanged()
+ protected virtual void OnProgressInfoUpdated()
+ private protected virtual void ReleaseTemplateParts()
- private protected void SetupDefaultCompletedIcons(System.Func<Avalonia.Controls.PathIcon> createExceptionIcon, System.Func<Avalonia.Controls.PathIcon> createSuccessIcon)
+ protected void UpdateProgressInfo()
```

## `AtomUI.Controls.Commons.AbstractQRCode`

```diff
+ public static readonly Avalonia.StyledProperty<Avalonia.Media.IBrush?> CodeBrushProperty
- public static readonly Avalonia.StyledProperty<Avalonia.Media.IBrush?> ColorProperty
+ public static readonly Avalonia.DirectProperty<AtomUI.Controls.Commons.AbstractQRCode, int> EffectiveIconSizeProperty
+ public static readonly Avalonia.StyledProperty<Avalonia.Media.IBrush?> IconBackgroundProperty
- public static readonly Avalonia.StyledProperty<Avalonia.Media.IBrush?> IconBgColorProperty
- public static readonly Avalonia.StyledProperty<int> IconSizeProperty
+ public static readonly Avalonia.StyledProperty<int?> IconSizeProperty
- public static readonly Avalonia.StyledProperty<string> ValueProperty
+ public static readonly Avalonia.StyledProperty<string?> ValueProperty
+ public Avalonia.Media.IBrush? CodeBrush { get; set; }
- public Avalonia.Media.IBrush? Color { get; set; }
+ public int EffectiveIconSize { get; }
+ public Avalonia.Media.IBrush? IconBackground { get; set; }
- public Avalonia.Media.IBrush? IconBgColor { get; set; }
- public int IconSize { get; set; }
+ public int? IconSize { get; set; }
- public string Value { get; set; }
+ public string? Value { get; set; }
- protected override void OnApplyTemplate(Avalonia.Controls.Primitives.TemplateAppliedEventArgs e)
- protected override void OnAttachedToLogicalTree(Avalonia.LogicalTree.LogicalTreeAttachmentEventArgs e)
- protected override void OnDetachedFromLogicalTree(Avalonia.LogicalTree.LogicalTreeAttachmentEventArgs e)
```

## `AtomUI.Controls.Commons.AbstractRadioButton`

```diff
- public abstract class AtomUI.Controls.Commons.AbstractRadioButton : Avalonia.Controls.RadioButton, AtomUI.Controls.IFormItemAware, AtomUI.Controls.IInteractionEffectAwareControl, AtomUI.Controls.IMotionAwareControl
+ [Avalonia.Controls.Metadata.PseudoClassesAttribute({":grouped"})] public abstract class AtomUI.Controls.Commons.AbstractRadioButton : Avalonia.Controls.RadioButton, AtomUI.Controls.IFormItemAware, AtomUI.Controls.IInteractionEffectAwareControl, AtomUI.Controls.IMotionAwareControl
- public static readonly Avalonia.StyledProperty<bool> IsInteractionEffectEnabledProperty
+ public static readonly Avalonia.StyledProperty<bool> IsVisualFeedbackEnabledProperty
- public bool IsInteractionEffectEnabled { get; set; }
+ public bool IsVisualFeedbackEnabled { get; set; }
+ protected override void OnPropertyChanged(Avalonia.AvaloniaPropertyChangedEventArgs change)
```

## `AtomUI.Controls.Commons.AbstractRadioButtonGroup`

```diff
+ public static readonly Avalonia.DirectProperty<AtomUI.Controls.Commons.AbstractRadioButtonGroup, object?> EffectiveCheckedItemProperty
+ public object? EffectiveCheckedItem { get; }
+ protected override void ClearContainerForItemOverride(Avalonia.Controls.Control container)
+ protected override void OnPropertyChanged(Avalonia.AvaloniaPropertyChangedEventArgs change)
```

## `AtomUI.Controls.Commons.AbstractRate`

```diff
- public static readonly Avalonia.StyledProperty<double> DefaultValueProperty
+ public static readonly Avalonia.StyledProperty<double?> DefaultValueProperty
+ public static readonly Avalonia.DirectProperty<AtomUI.Controls.Commons.AbstractRate, double?> DisplayValueProperty
- public static readonly Avalonia.StyledProperty<double> ValueProperty
+ public static readonly Avalonia.StyledProperty<double?> ValueProperty
- public double DefaultValue { get; set; }
+ public double? DefaultValue { get; set; }
+ public double? DisplayValue { get; }
- private protected Avalonia.Controls.ItemsControl? RateItems { get; }
+ private protected Avalonia.Controls.ItemsControl? RateItems { get; private set; }
- public double Value { get; set; }
+ public double? Value { get; set; }
- protected override void OnAttachedToVisualTree(Avalonia.VisualTreeAttachmentEventArgs e)
+ protected override void OnGotFocus(Avalonia.Input.FocusChangedEventArgs e)
+ protected override void OnPointerCaptureLost(Avalonia.Input.PointerCaptureLostEventArgs e)
+ protected override void OnPointerExited(Avalonia.Input.PointerEventArgs e)
+ protected override void OnPointerReleased(Avalonia.Input.PointerReleasedEventArgs e)
+ protected override void UpdateDataValidation(Avalonia.AvaloniaProperty property, Avalonia.Data.BindingValueType state, System.Exception? error)
```

## `AtomUI.Controls.Commons.AbstractResult`

```diff
+ public static readonly Avalonia.StyledProperty<Avalonia.Controls.Templates.IDataTemplate?> StatusImageTemplateProperty
- private protected virtual double HeaderLineHeightRatio { get; }
+ public Avalonia.Controls.Templates.IDataTemplate? StatusImageTemplate { get; set; }
- private protected virtual double SubHeaderLineHeightRatio { get; }
- private protected void ConfigureHeaderLineHeight()
- private protected void ConfigureSubHeaderLineHeight()
+ protected override void OnAttachedToVisualTree(Avalonia.VisualTreeAttachmentEventArgs e)
+ protected override void OnDetachedFromVisualTree(Avalonia.VisualTreeAttachmentEventArgs e)
```

## `AtomUI.Controls.Commons.AbstractRibbonBadge`

```diff
- public static readonly Avalonia.StyledProperty<bool> BadgeIsVisibleProperty
+ public static readonly Avalonia.StyledProperty<bool> IsBadgeVisibleProperty
+ public static readonly Avalonia.DirectProperty<AtomUI.Controls.Commons.AbstractRibbonBadge, bool> IsEffectiveBadgeVisibleProperty
- private protected AtomUI.Controls.Commons.AbstractRibbonBadgeAdorner? _ribbonBadgeAdorner
- public bool BadgeIsVisible { get; set; }
+ public bool IsBadgeVisible { get; set; }
+ public bool IsEffectiveBadgeVisible { get; private set; }
- protected AbstractRibbonBadge()
+ private protected AbstractRibbonBadge()
- private protected void ConfigureRibbonColor()
- private protected void HandleDecoratedTargetChanged(Avalonia.Controls.Control? oldDecoratedTarget = null)
- private protected virtual void SetupTokenBindings()
```

## `AtomUI.Controls.Commons.AbstractScrollBar`

```diff
+ protected virtual void OnIsExpandedChanged(bool oldValue, bool newValue)
+ protected override void OnTemplateChanged(Avalonia.AvaloniaPropertyChangedEventArgs e)
- protected virtual void UpdateIsExpandedState()
```

## `AtomUI.Controls.Commons.AbstractSegmented`

```diff
+ public static readonly Avalonia.DirectProperty<AtomUI.Controls.Commons.AbstractSegmented, Avalonia.CornerRadius> EffectiveIndicatorCornerRadiusProperty
- public static readonly Avalonia.DirectProperty<AtomUI.Controls.Commons.AbstractSegmented, Avalonia.Media.IBrush?> EffectiveSelectedThumbBgProperty
- public static readonly Avalonia.DirectProperty<AtomUI.Controls.Commons.AbstractSegmented, Avalonia.Media.BoxShadows> EffectiveSelectedThumbBoxShadowsProperty
- public static readonly Avalonia.DirectProperty<AtomUI.Controls.Commons.AbstractSegmented, Avalonia.CornerRadius> EffectiveSelectedThumbCornerRadiusProperty
+ public static readonly Avalonia.StyledProperty<Avalonia.Media.IBrush?> IndicatorBackgroundProperty
+ public static readonly Avalonia.StyledProperty<Avalonia.Media.IBrush?> IndicatorBorderBrushProperty
+ public static readonly Avalonia.StyledProperty<Avalonia.Thickness> IndicatorBorderThicknessProperty
+ public static readonly Avalonia.StyledProperty<Avalonia.Media.BoxShadows> IndicatorBoxShadowsProperty
+ public static readonly Avalonia.StyledProperty<Avalonia.CornerRadius> IndicatorCornerRadiusProperty
- public static readonly Avalonia.StyledProperty<Avalonia.Media.IBrush?> SelectedThumbBorderBrushProperty
- public static readonly Avalonia.StyledProperty<Avalonia.Thickness> SelectedThumbBorderThicknessProperty
- public static readonly Avalonia.StyledProperty<Avalonia.CornerRadius> SelectedThumbCornerRadiusProperty
+ public Avalonia.CornerRadius EffectiveIndicatorCornerRadius { get; }
- public Avalonia.Media.IBrush? EffectiveSelectedThumbBg { get; }
- public Avalonia.Media.BoxShadows EffectiveSelectedThumbBoxShadows { get; }
- public Avalonia.CornerRadius EffectiveSelectedThumbCornerRadius { get; }
+ public Avalonia.Media.IBrush? IndicatorBackground { get; set; }
+ public Avalonia.Media.IBrush? IndicatorBorderBrush { get; set; }
+ public Avalonia.Thickness IndicatorBorderThickness { get; set; }
+ public Avalonia.Media.BoxShadows IndicatorBoxShadows { get; set; }
+ public Avalonia.CornerRadius IndicatorCornerRadius { get; set; }
- public Avalonia.Media.IBrush? SelectedThumbBorderBrush { get; set; }
- public Avalonia.Thickness SelectedThumbBorderThickness { get; set; }
- public Avalonia.CornerRadius SelectedThumbCornerRadius { get; set; }
- private protected virtual (Avalonia.Media.IBrush? Brush, Avalonia.Media.BoxShadows Shadows) ThumbPaint { get; }
- public AbstractSegmented()
+ protected AbstractSegmented()
+ protected override void ContainerForItemPreparedOverride(Avalonia.Controls.Control container, object? item, int index)
- private protected void NotifyThumbPaintChanged()
- protected override void OnAttachedToVisualTree(Avalonia.VisualTreeAttachmentEventArgs e)
+ protected override Avalonia.Automation.Peers.AutomationPeer OnCreateAutomationPeer()
```

## `AtomUI.Controls.Commons.AbstractSegmentedItem`

```diff
+ protected override Avalonia.Automation.Peers.AutomationPeer OnCreateAutomationPeer()
+ protected override void OnKeyDown(Avalonia.Input.KeyEventArgs e)
```

## `AtomUI.Controls.Commons.AbstractSeparator`

```diff
+ public static readonly Avalonia.StyledProperty<double?> BottomInsetProperty
+ public static readonly Avalonia.StyledProperty<bool> IsTitleEdgeLineVisibleProperty
- public static readonly Avalonia.StyledProperty<double> OrientationMarginProperty
+ public static readonly Avalonia.StyledProperty<double?> TitleEdgeDistanceProperty
+ public static readonly Avalonia.StyledProperty<double?> TopInsetProperty
- public static readonly Avalonia.StyledProperty<Avalonia.Thickness> VerticalMarginBlockProperty
+ public double? BottomInset { get; set; }
+ public bool IsTitleEdgeLineVisible { get; set; }
- public double OrientationMargin { get; set; }
+ public double? TitleEdgeDistance { get; set; }
+ public double? TopInset { get; set; }
- public Avalonia.Thickness VerticalMarginBlock { get; set; }
- private protected virtual AtomUI.Theme.Resources.OwnerTokenSet? CreateSeparatorLayoutTokenSet(System.Action changed)
- protected override void OnAttachedToVisualTree(Avalonia.VisualTreeAttachmentEventArgs e)
- protected override void OnDetachedFromVisualTree(Avalonia.VisualTreeAttachmentEventArgs e)
+ protected override void OnTemplateChanged(Avalonia.AvaloniaPropertyChangedEventArgs e)
```

## `AtomUI.Controls.AbstractSkeleton`

```diff
- public static readonly Avalonia.StyledProperty<bool> IsActiveProperty
+ public static readonly Avalonia.StyledProperty<bool> IsShimmerEnabledProperty
- public bool IsActive { get; set; }
+ public bool IsShimmerEnabled { get; set; }
+ protected override Avalonia.Size MeasureOverride(Avalonia.Size availableSize)
- protected void StartActiveAnimation()
- protected void StopActiveAnimation()
+ protected void UpdateShimmerState()
```

## `AtomUI.Controls.Commons.AbstractSkeletonLine`

```diff
- protected override void OnApplyTemplate(Avalonia.Controls.Primitives.TemplateAppliedEventArgs e)
```

## `AtomUI.Controls.Commons.AbstractSkeletonParagraph`

```diff
- public static readonly Avalonia.StyledProperty<System.Collections.Generic.List<AtomUI.Dimension>?> LineWidthsProperty
+ public static readonly Avalonia.StyledProperty<System.Collections.Generic.IReadOnlyList<AtomUI.Dimension>?> LineWidthsProperty
- public System.Collections.Generic.List<AtomUI.Dimension>? LineWidths { get; set; }
+ public System.Collections.Generic.IReadOnlyList<AtomUI.Dimension>? LineWidths { get; set; }
+ protected override void OnAttachedToVisualTree(Avalonia.VisualTreeAttachmentEventArgs e)
+ protected override void OnDetachedFromVisualTree(Avalonia.VisualTreeAttachmentEventArgs e)
```

## `AtomUI.Controls.AbstractSlider`

```diff
+ public static readonly Avalonia.StyledProperty<Avalonia.Media.IBrush?> SelectionBackgroundProperty
- public static readonly Avalonia.StyledProperty<Avalonia.Media.IBrush?> TracksBrushProperty
+ public Avalonia.Media.IBrush? SelectionBackground { get; set; }
- public Avalonia.Media.IBrush? TracksBrush { get; set; }
+ protected override void OnPropertyChanged(Avalonia.AvaloniaPropertyChangedEventArgs change)
```

## `AtomUI.Controls.Commons.AbstractSpace`

```diff
+ private protected virtual bool HasSeparators { get; }
```
