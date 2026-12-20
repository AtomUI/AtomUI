# `AtomUI.Desktop.Controls.dll` · API · Slider – TimelineItemLabelStyle

[API index · 变更索引](overview.md)

`-` 6.3.5 · `+` 6.4.0-preview.1 · `net8.0` · `net10.0` · `net11.0`

## `AtomUI.Desktop.Controls.Slider`

```diff
- [AtomUI.Theme.SemanticPartAttribute("handle", SelectorClass = "semantic-handle", SelectorRoute = "/template/ .semantic-handle", ContractType = typeof(AtomUI.Desktop.Controls.SliderThumb), Cardinality = AtomUI.Theme.SemanticPartCardinality.Multiple, Since = "6.2.0", RuntimeCreated = true)] [AtomUI.Theme.SemanticPartAttribute("rail", SelectorClass = "semantic-rail", SelectorRoute = "/template/ .semantic-rail", ContractType = typeof(Avalonia.Controls.Border), Cardinality = AtomUI.Theme.SemanticPartCardinality.Single, Since = "6.2.0", RuntimeCreated = true)] [AtomUI.Theme.SemanticPartAttribute("track", SelectorClass = "semantic-track", SelectorRoute = "/template/ .semantic-track", ContractType = typeof(Avalonia.Controls.Border), Cardinality = AtomUI.Theme.SemanticPartCardinality.Multiple, Since = "6.2.0", RuntimeCreated = true)] [AtomUI.Theme.SemanticPartAttribute("tracks", SelectorClass = "semantic-tracks", SelectorRoute = "/template/ .semantic-tracks", ContractType = typeof(Avalonia.Controls.Border), Cardinality = AtomUI.Theme.SemanticPartCardinality.Single, Since = "6.2.0", RuntimeCreated = true)] [Avalonia.Controls.Metadata.PseudoClassesAttribute({":vertical", ":horizontal", ":pressed"})] public class AtomUI.Desktop.Controls.Slider : AtomUI.Controls.AbstractSlider, AtomUI.Controls.IMotionAwareControl
+ [AtomUI.Theme.SemanticPartAttribute("handle", SelectorClass = "semantic-handle", SelectorRoute = "/template/ .semantic-handle", ContractType = typeof(AtomUI.Desktop.Controls.SliderThumb), Cardinality = AtomUI.Theme.SemanticPartCardinality.Multiple, Since = "6.2.0", RuntimeCreated = true)] [AtomUI.Theme.SemanticPartAttribute("rail", SelectorClass = "semantic-rail", SelectorRoute = "/template/ .semantic-rail", ContractType = typeof(Avalonia.Controls.Border), Cardinality = AtomUI.Theme.SemanticPartCardinality.Single, Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("track", SelectorClass = "semantic-track", SelectorRoute = "/template/ .semantic-track", ContractType = typeof(Avalonia.Controls.Border), Cardinality = AtomUI.Theme.SemanticPartCardinality.Multiple, Since = "6.2.0", RuntimeCreated = true)] [AtomUI.Theme.SemanticPartAttribute("tracks", SelectorClass = "semantic-tracks", SelectorRoute = "/template/ .semantic-tracks", ContractType = typeof(Avalonia.Controls.Border), Cardinality = AtomUI.Theme.SemanticPartCardinality.Single, Since = "6.2.0")] [Avalonia.Controls.Metadata.PseudoClassesAttribute({":vertical", ":horizontal", ":pressed"})] public class AtomUI.Desktop.Controls.Slider : AtomUI.Controls.AbstractSlider, AtomUI.Controls.IInteractionEffectAwareControl, AtomUI.Controls.IMotionAwareControl
+ public static readonly Avalonia.StyledProperty<System.Collections.Generic.IReadOnlyList<int>?> DisabledHandleIndicesProperty
- public static readonly Avalonia.StyledProperty<System.Collections.Generic.IReadOnlyList<bool>?> DisabledHandlesProperty
+ public static readonly Avalonia.StyledProperty<AtomUI.Desktop.Controls.DragValueUpdateMode> DragValueUpdateModeProperty
- public static readonly Avalonia.StyledProperty<bool> IsDraggableTrackProperty
- public static readonly Avalonia.StyledProperty<bool> IsIncludedProperty
- public static readonly Avalonia.StyledProperty<bool> IsInteractionEffectEnabledProperty
+ public static readonly Avalonia.StyledProperty<bool> IsRangeDragEnabledProperty
- public static readonly Avalonia.StyledProperty<bool> IsRangeModeProperty
- public static readonly Avalonia.StyledProperty<bool> IsSnapToTickEnabledProperty
+ public static readonly Avalonia.StyledProperty<bool> IsVisualFeedbackEnabledProperty
- public static readonly Avalonia.StyledProperty<System.Collections.Generic.List<AtomUI.Desktop.Controls.SliderMark>?> MarksProperty
+ public static readonly Avalonia.StyledProperty<Avalonia.Media.IBrush?> RailBrushProperty
- public static readonly Avalonia.StyledProperty<System.Collections.Generic.IReadOnlyList<double>?> RangeValuesProperty
+ public static readonly Avalonia.StyledProperty<Avalonia.Media.IBrush?> SegmentBrushProperty
- public static readonly Avalonia.StyledProperty<double> TickFrequencyProperty
- public static readonly Avalonia.StyledProperty<Avalonia.Media.IBrush?> TrackBarBrushProperty
- public static readonly Avalonia.StyledProperty<Avalonia.Media.IBrush?> TracksBrushProperty
+ public System.Collections.Generic.IReadOnlyList<int>? DisabledHandleIndices { get; set; }
- public System.Collections.Generic.IReadOnlyList<bool>? DisabledHandles { get; set; }
+ public AtomUI.Desktop.Controls.DragValueUpdateMode DragValueUpdateMode { get; set; }
- public bool IsDraggableTrack { get; set; }
- protected bool IsDragging { get; private set; }
+ protected bool IsDragging { get; }
- public bool IsIncluded { get; set; }
- public bool IsInteractionEffectEnabled { get; set; }
+ public bool IsRangeDragEnabled { get; set; }
- public bool IsRangeMode { get; set; }
- public bool IsSnapToTickEnabled { get; set; }
+ public bool IsVisualFeedbackEnabled { get; set; }
- public System.Collections.Generic.List<AtomUI.Desktop.Controls.SliderMark>? Marks { get; set; }
+ public Avalonia.Media.IBrush? RailBrush { get; set; }
- public System.Collections.Generic.IReadOnlyList<double>? RangeValues { get; set; }
+ public Avalonia.Media.IBrush? SegmentBrush { get; set; }
- public double TickFrequency { get; set; }
- public Avalonia.Media.IBrush? TrackBarBrush { get; set; }
- public Avalonia.Media.IBrush? TracksBrush { get; set; }
+ public event System.EventHandler<AtomUI.Desktop.Controls.SliderDragCompletedEventArgs>? DragCompleted
+ public event System.EventHandler<AtomUI.Desktop.Controls.SliderDragEventArgs>? DragPreviewChanged
+ public event System.EventHandler<AtomUI.Desktop.Controls.SliderDragEventArgs>? DragStarted
- protected override void NotifyClearFormValue()
- protected override void NotifyFormValueChanged(object? value)
- protected override object? NotifyGetFormValue()
- protected override void NotifySetFormValue(object? value)
- protected override void NotifyValidateStatus(AtomUI.Controls.FormValidateStatus status)
+ protected virtual void OnDragCompleted(AtomUI.Desktop.Controls.SliderDragCompletedEventArgs e)
+ protected virtual void OnDragPreviewChanged(AtomUI.Desktop.Controls.SliderDragEventArgs e)
+ protected virtual void OnDragStarted(AtomUI.Desktop.Controls.SliderDragEventArgs e)
+ protected override void OnPointerCaptureLost(Avalonia.Input.PointerCaptureLostEventArgs e)
+ protected override void OnPointerMoved(Avalonia.Input.PointerEventArgs e)
- protected virtual void OnThumbDragCompleted(Avalonia.Input.VectorEventArgs e)
- protected virtual void OnThumbDragStarted(Avalonia.Input.VectorEventArgs e)
- protected override void UpdateDataValidation(Avalonia.AvaloniaProperty property, Avalonia.Data.BindingValueType state, System.Exception? error)
```

## `AtomUI.Desktop.Controls.SliderAutomationPeer`

```diff
+ public override bool IsReadOnly { get; }
+ protected override object? GetProviderCore(System.Type providerType)
```

## `AtomUI.Desktop.Controls.SliderDragCompletedEventArgs`

```diff
+ public sealed class AtomUI.Desktop.Controls.SliderDragCompletedEventArgs : AtomUI.Desktop.Controls.SliderDragEventArgs
+ public bool IsCanceled { get; }
```

## `AtomUI.Desktop.Controls.SliderDragEventArgs`

```diff
+ public class AtomUI.Desktop.Controls.SliderDragEventArgs : System.EventArgs
+ public int? HandleIndex { get; }
+ public System.Collections.Generic.IReadOnlyList<double>? RangeValues { get; }
+ public double? Value { get; }
```

## `AtomUI.Desktop.Controls.SliderThumb`

```diff
- [AtomUI.Theme.TokenOwnerTransparentAttribute] [Avalonia.Controls.Metadata.PseudoClassesAttribute({":pressed"})] public class AtomUI.Desktop.Controls.SliderThumb : Avalonia.Controls.Primitives.TemplatedControl
+ [AtomUI.Theme.TokenOwnerTransparentAttribute] [Avalonia.Controls.Metadata.PseudoClassesAttribute({":pressed"})] public class AtomUI.Desktop.Controls.SliderThumb : AtomUI.Controls.Primitives.Thumb
- public static readonly Avalonia.Interactivity.RoutedEvent<Avalonia.Input.VectorEventArgs> DragCompletedEvent
- public static readonly Avalonia.Interactivity.RoutedEvent<Avalonia.Input.VectorEventArgs> DragDeltaEvent
- public static readonly Avalonia.Interactivity.RoutedEvent<Avalonia.Input.VectorEventArgs> DragStartedEvent
- public event System.EventHandler<Avalonia.Input.VectorEventArgs>? DragCompleted
- public event System.EventHandler<Avalonia.Input.VectorEventArgs>? DragDelta
- public event System.EventHandler<Avalonia.Input.VectorEventArgs>? DragStarted
- protected virtual void OnDragCompleted(Avalonia.Input.VectorEventArgs e)
- protected virtual void OnDragDelta(Avalonia.Input.VectorEventArgs e)
- protected virtual void OnDragStarted(Avalonia.Input.VectorEventArgs e)
- protected override void OnPointerCaptureLost(Avalonia.Input.PointerCaptureLostEventArgs e)
- protected override void OnPointerMoved(Avalonia.Input.PointerEventArgs e)
- protected override void OnPointerReleased(Avalonia.Input.PointerReleasedEventArgs e)
```

## `AtomUI.Desktop.Controls.SliderThumbAutomationPeer`

```diff
- public class AtomUI.Desktop.Controls.SliderThumbAutomationPeer : Avalonia.Automation.Peers.ControlAutomationPeer
+ public class AtomUI.Desktop.Controls.SliderThumbAutomationPeer : Avalonia.Automation.Peers.ControlAutomationPeer, Avalonia.Automation.Provider.IRangeValueProvider
+ private bool Avalonia.Automation.Provider.IRangeValueProvider.IsReadOnly { get; }
+ private double Avalonia.Automation.Provider.IRangeValueProvider.LargeChange { get; }
+ private double Avalonia.Automation.Provider.IRangeValueProvider.Maximum { get; }
+ private double Avalonia.Automation.Provider.IRangeValueProvider.Minimum { get; }
+ private double Avalonia.Automation.Provider.IRangeValueProvider.SmallChange { get; }
+ private double Avalonia.Automation.Provider.IRangeValueProvider.Value { get; }
+ private void Avalonia.Automation.Provider.IRangeValueProvider.SetValue(double value)
+ protected override object? GetProviderCore(System.Type providerType)
```

## `AtomUI.Desktop.Controls.SliderTrack`

```diff
- [AtomUI.Theme.TokenOwnerTransparentAttribute] [Avalonia.Controls.Metadata.PseudoClassesAttribute({":vertical", ":horizontal"})] public class AtomUI.Desktop.Controls.SliderTrack : Avalonia.Controls.Primitives.TemplatedControl, Avalonia.Rendering.ICustomHitTest
+ [AtomUI.Theme.TokenOwnerTransparentAttribute] [Avalonia.Controls.Metadata.PseudoClassesAttribute({":vertical", ":horizontal"})] public class AtomUI.Desktop.Controls.SliderTrack : Avalonia.Controls.Panel, Avalonia.Rendering.ICustomHitTest
- public static readonly Avalonia.StyledProperty<bool> DeferThumbDragProperty
+ public static readonly Avalonia.StyledProperty<System.Collections.Generic.IReadOnlyList<int>?> DisabledHandleIndicesProperty
- public static readonly Avalonia.StyledProperty<System.Collections.Generic.IReadOnlyList<bool>?> DisabledHandlesProperty
+ public static readonly Avalonia.StyledProperty<AtomUI.Desktop.Controls.DragValueUpdateMode> DragValueUpdateModeProperty
- public static readonly Avalonia.StyledProperty<bool> IgnoreThumbDragProperty
- public static readonly Avalonia.StyledProperty<bool> IsDraggableTrackProperty
+ public static readonly Avalonia.StyledProperty<bool> IsRangeDragEnabledProperty
+ public static readonly Avalonia.StyledProperty<Avalonia.Thickness> PaddingProperty
+ public static readonly Avalonia.StyledProperty<Avalonia.Media.IBrush?> RailBrushProperty
+ public static readonly Avalonia.StyledProperty<Avalonia.Media.IBrush?> SegmentBrushProperty
+ public static readonly Avalonia.StyledProperty<Avalonia.Media.IBrush?> SelectionBackgroundProperty
- public static readonly Avalonia.StyledProperty<Avalonia.Media.IBrush?> TrackBarBrushProperty
- public static readonly Avalonia.StyledProperty<Avalonia.Media.IBrush?> TrackGrooveBrushProperty
- public static readonly Avalonia.StyledProperty<Avalonia.Media.IBrush?> TracksBrushProperty
- public bool DeferThumbDrag { get; set; }
+ public System.Collections.Generic.IReadOnlyList<int>? DisabledHandleIndices { get; set; }
- public System.Collections.Generic.IReadOnlyList<bool>? DisabledHandles { get; set; }
+ public AtomUI.Desktop.Controls.DragValueUpdateMode DragValueUpdateMode { get; set; }
- public bool IgnoreThumbDrag { get; set; }
- public bool IsDraggableTrack { get; set; }
+ public bool IsRangeDragEnabled { get; set; }
+ public Avalonia.Thickness Padding { get; set; }
+ public Avalonia.Media.IBrush? RailBrush { get; set; }
+ public Avalonia.Media.IBrush? SegmentBrush { get; set; }
+ public Avalonia.Media.IBrush? SelectionBackground { get; set; }
- public Avalonia.Media.IBrush? TrackBarBrush { get; set; }
- public Avalonia.Media.IBrush? TrackGrooveBrush { get; set; }
- public Avalonia.Media.IBrush? TracksBrush { get; set; }
+ public event System.EventHandler<AtomUI.Desktop.Controls.SliderDragCompletedEventArgs>? DragCompleted
+ public event System.EventHandler<AtomUI.Desktop.Controls.SliderDragEventArgs>? DragPreviewChanged
+ public event System.EventHandler<AtomUI.Desktop.Controls.SliderDragEventArgs>? DragStarted
+ protected virtual void OnDragCompleted(AtomUI.Desktop.Controls.SliderDragCompletedEventArgs e)
+ protected virtual void OnDragPreviewChanged(AtomUI.Desktop.Controls.SliderDragEventArgs e)
+ protected virtual void OnDragStarted(AtomUI.Desktop.Controls.SliderDragEventArgs e)
+ protected override void OnGotFocus(Avalonia.Input.FocusChangedEventArgs e)
+ protected override void OnLostFocus(Avalonia.Input.FocusChangedEventArgs e)
+ protected override void OnPointerCaptureLost(Avalonia.Input.PointerCaptureLostEventArgs e)
+ protected override void OnPointerMoved(Avalonia.Input.PointerEventArgs e)
```

## `AtomUI.Desktop.Controls.Space`

```diff
+ private protected override bool HasSeparators { get; }
```

## `AtomUI.Desktop.Controls.SplitButton`

```diff
- [AtomUI.Theme.SemanticPartAttribute("item", SelectorClass = "semantic-item", SelectorRoute = ">> .semantic-item", CrossVisualRoot = true, RuntimeCreated = true, ContractType = typeof(AtomUI.Desktop.Controls.MenuItem), Cardinality = AtomUI.Theme.SemanticPartCardinality.Multiple, Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("itemContent", SelectorClass = "semantic-item-content", SelectorRoute = ">> .semantic-item /template/ .semantic-item-content", CrossVisualRoot = true, CrossNestedOwners = true, RuntimeCreated = true, ContractType = typeof(Avalonia.Controls.Presenters.ContentPresenter), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("itemIcon", SelectorClass = "semantic-item-icon", SelectorRoute = ">> .semantic-item /template/ .semantic-item-icon", CrossVisualRoot = true, CrossNestedOwners = true, RuntimeCreated = true, ContractType = typeof(AtomUI.Controls.IconPresenter), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("itemTitle", SelectorClass = "semantic-item-title", SelectorRoute = ">> .semantic-item-title-group /template/ .semantic-item-title", CrossVisualRoot = true, CrossNestedOwners = true, RuntimeCreated = true, ContractType = typeof(Avalonia.Controls.Presenters.ContentPresenter), Cardinality = AtomUI.Theme.SemanticPartCardinality.Multiple, Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("popup.root", SelectorClass = "semantic-popup-root", SelectorRoute = ">> .semantic-popup-root", CrossVisualRoot = true, RuntimeCreated = true, ContractType = typeof(AtomUI.Desktop.Controls.ArrowDecoratedBox), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("primary", SelectorClass = "semantic-primary", SelectorRoute = "/template/ .semantic-primary", ContractType = typeof(AtomUI.Desktop.Controls.Button), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("secondary", SelectorClass = "semantic-secondary", SelectorRoute = "/template/ .semantic-secondary", ContractType = typeof(AtomUI.Desktop.Controls.Button), Since = "6.2.0")] public class AtomUI.Desktop.Controls.SplitButton : Avalonia.Controls.ContentControl, AtomUI.Controls.ICustomizableSizeTypeAware, AtomUI.Controls.IInteractionEffectAwareControl, AtomUI.Controls.IMotionAwareControl, AtomUI.Desktop.Controls.ICompactSpaceAware, Avalonia.Input.ICommandSource
+ [AtomUI.Theme.SemanticPartAttribute("item", SelectorClass = "semantic-item", SelectorRoute = ">> .semantic-item", CrossVisualRoot = true, RuntimeCreated = true, ContractType = typeof(AtomUI.Desktop.Controls.MenuItem), Cardinality = AtomUI.Theme.SemanticPartCardinality.Multiple, Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("itemContent", SelectorClass = "semantic-item-content", SelectorRoute = ">> .semantic-item /template/ .semantic-item-content", CrossVisualRoot = true, CrossNestedOwners = true, RuntimeCreated = true, ContractType = typeof(Avalonia.Controls.Presenters.ContentPresenter), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("itemIcon", SelectorClass = "semantic-item-icon", SelectorRoute = ">> .semantic-item /template/ .semantic-item-icon", CrossVisualRoot = true, CrossNestedOwners = true, RuntimeCreated = true, ContractType = typeof(AtomUI.Controls.IconPresenter), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("itemTitle", SelectorClass = "semantic-item-title", SelectorRoute = ">> .semantic-item-title-group /template/ .semantic-item-title", CrossVisualRoot = true, CrossNestedOwners = true, RuntimeCreated = true, ContractType = typeof(Avalonia.Controls.Presenters.ContentPresenter), Cardinality = AtomUI.Theme.SemanticPartCardinality.Multiple, Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("popup.root", SelectorClass = "semantic-popup-root", SelectorRoute = ">> .semantic-popup-root", CrossVisualRoot = true, RuntimeCreated = true, ContractType = typeof(AtomUI.Desktop.Controls.ArrowDecoratedBox), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("primary", SelectorClass = "semantic-primary", SelectorRoute = "/template/ .semantic-primary", ContractType = typeof(AtomUI.Desktop.Controls.Button), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("secondary", SelectorClass = "semantic-secondary", SelectorRoute = "/template/ .semantic-secondary", ContractType = typeof(AtomUI.Desktop.Controls.Button), Since = "6.2.0")] [Avalonia.Controls.Metadata.PseudoClassesAttribute({":flyout-open", ":pressed", ":solid", ":danger", ":primary"})] [Avalonia.Controls.Metadata.TemplatePartAttribute("PART_PrimaryButton", typeof(AtomUI.Desktop.Controls.Button))] [Avalonia.Controls.Metadata.TemplatePartAttribute("PART_SecondaryButton", typeof(AtomUI.Desktop.Controls.Button))] public class AtomUI.Desktop.Controls.SplitButton : Avalonia.Controls.ContentControl, AtomUI.Controls.ICustomizableSizeTypeAware, AtomUI.Controls.IInteractionEffectAwareControl, AtomUI.Controls.IMotionAwareControl, AtomUI.Desktop.Controls.ICompactSpaceAware, AtomUI.Desktop.Controls.IFlyoutConfigurationOwner, Avalonia.Input.ICommandSource
+ public static readonly Avalonia.StyledProperty<AtomUI.Desktop.Controls.ButtonType> ButtonTypeProperty
+ public static readonly Avalonia.StyledProperty<AtomUI.Desktop.Controls.ButtonColor?> ColorProperty
- public static readonly Avalonia.DirectProperty<AtomUI.Desktop.Controls.SplitButton, AtomUI.Desktop.Controls.ButtonType> EffectiveButtonTypeProperty
- public static readonly Avalonia.StyledProperty<bool> IsInteractionEffectEnabledProperty
- public static readonly Avalonia.StyledProperty<bool> IsPrimaryButtonTypeProperty
+ public static readonly Avalonia.StyledProperty<bool> IsVisualFeedbackEnabledProperty
+ public static readonly Avalonia.StyledProperty<AtomUI.Desktop.Controls.PopupHostMode> PopupHostModeProperty
- public static readonly Avalonia.StyledProperty<bool> ShouldUseOverlayPopupProperty
+ public static readonly Avalonia.StyledProperty<AtomUI.Desktop.Controls.ButtonVariant?> VariantProperty
+ public AtomUI.Desktop.Controls.ButtonType ButtonType { get; set; }
+ public AtomUI.Desktop.Controls.ButtonColor? Color { get; set; }
- public AtomUI.Desktop.Controls.ButtonType EffectiveButtonType { get; internal set; }
- protected override bool IsEnabledCore { get; }
- public bool IsInteractionEffectEnabled { get; set; }
- public bool IsPrimaryButtonType { get; set; }
+ public bool IsVisualFeedbackEnabled { get; set; }
+ public AtomUI.Desktop.Controls.PopupHostMode PopupHostMode { get; set; }
- public bool ShouldUseOverlayPopup { get; set; }
+ public AtomUI.Desktop.Controls.ButtonVariant? Variant { get; set; }
+ protected override void OnLostFocus(Avalonia.Input.FocusChangedEventArgs e)
```

## `AtomUI.Desktop.Controls.SplitView`

```diff
+ public static readonly Avalonia.StyledProperty<AtomUI.Desktop.Controls.SplitViewPaneDismissTriggers> PaneDismissTriggersProperty
+ public AtomUI.Desktop.Controls.SplitViewPaneDismissTriggers PaneDismissTriggers { get; set; }
+ protected override void OnApplyTemplate(Avalonia.Controls.Primitives.TemplateAppliedEventArgs e)
+ protected override void OnAttachedToVisualTree(Avalonia.VisualTreeAttachmentEventArgs e)
+ protected override bool OnCoerceIsPaneOpen(bool value)
+ protected override void OnDetachedFromVisualTree(Avalonia.VisualTreeAttachmentEventArgs e)
+ protected override void OnKeyDown(Avalonia.Input.KeyEventArgs e)
+ protected override void OnPaneOpened(Avalonia.Interactivity.RoutedEventArgs args)
```

## `AtomUI.Desktop.Controls.SplitViewPaneDismissTriggers`

```diff
+ [System.FlagsAttribute] public enum AtomUI.Desktop.Controls.SplitViewPaneDismissTriggers : int
+ All = 7
+ Back = 4
+ Escape = 2
+ None = 0
+ PointerOutside = 1
+ public SplitViewPaneDismissTriggers()
```

## `AtomUI.Desktop.Controls.Statistic`

```diff
+ public static readonly Avalonia.StyledProperty<string> DecimalSeparatorProperty
+ public static readonly Avalonia.DirectProperty<AtomUI.Desktop.Controls.Statistic, object?> EffectiveContentProperty
+ public static readonly Avalonia.StyledProperty<System.Func<AtomUI.Desktop.Controls.StatisticFormatContext, string?>?> FormatterProperty
+ public static readonly Avalonia.StyledProperty<string> GroupSeparatorProperty
+ public static readonly Avalonia.StyledProperty<int> PrecisionProperty
+ public string DecimalSeparator { get; set; }
+ public object? EffectiveContent { get; }
- public System.Func<AtomUI.Desktop.Controls.Statistic, object?, string?>? Formatter { get; set; }
+ public System.Func<AtomUI.Desktop.Controls.StatisticFormatContext, string?>? Formatter { get; set; }
+ public string GroupSeparator { get; set; }
+ public int Precision { get; set; }
- protected override void OnAttachedToVisualTree(Avalonia.VisualTreeAttachmentEventArgs e)
- protected override void OnDetachedFromVisualTree(Avalonia.VisualTreeAttachmentEventArgs e)
- protected override void OnInitialized()
```

## `AtomUI.Desktop.Controls.StatisticCountUp`

```diff
- public class AtomUI.Desktop.Controls.StatisticCountUp : Avalonia.Controls.Primitives.TemplatedControl
+ [Avalonia.Controls.Metadata.PseudoClassesAttribute({":nested"})] public class AtomUI.Desktop.Controls.StatisticCountUp : Avalonia.Controls.Primitives.TemplatedControl
```

## `AtomUI.Desktop.Controls.StatisticFormatContext`

```diff
+ public readonly readonly struct AtomUI.Desktop.Controls.StatisticFormatContext
+ public AtomUI.Desktop.Controls.Statistic Owner { get; }
+ public object? Value { get; }
+ public StatisticFormatContext()
+ public string? FormatDefault()
```

## `AtomUI.Desktop.Controls.Steps`

```diff
- [AtomUI.Theme.SemanticPartAttribute("item", SelectorClass = "semantic-item", SelectorRoute = "> .semantic-item", ContractType = typeof(AtomUI.Desktop.Controls.StepsItem), Cardinality = AtomUI.Theme.SemanticPartCardinality.Multiple, Since = "6.2.0", RuntimeCreated = true)] [AtomUI.Theme.SemanticPartAttribute("itemContent", SelectorClass = "semantic-item-content", SelectorRoute = "> .semantic-item /template/ .semantic-item-content", ContractType = typeof(Avalonia.Controls.Presenters.ContentPresenter), Cardinality = AtomUI.Theme.SemanticPartCardinality.Multiple, Since = "6.2.0", RuntimeCreated = true)] [AtomUI.Theme.SemanticPartAttribute("itemIcon", SelectorClass = "semantic-item-icon", SelectorRoute = "> .semantic-item /template/ .semantic-item-icon", ContractType = typeof(Avalonia.Controls.Primitives.TemplatedControl), Cardinality = AtomUI.Theme.SemanticPartCardinality.Multiple, Since = "6.2.0", RuntimeCreated = true)] [AtomUI.Theme.SemanticPartAttribute("itemRail", SelectorClass = "semantic-item-rail", SelectorRoute = "> .semantic-item /template/ .semantic-item-rail", ContractType = typeof(AtomUI.Controls.Primitives.DashedBorder), Cardinality = AtomUI.Theme.SemanticPartCardinality.Multiple, Since = "6.2.0", RuntimeCreated = true)] [AtomUI.Theme.SemanticPartAttribute("itemSection", SelectorClass = "semantic-item-section", SelectorRoute = "> .semantic-item /template/ .semantic-item-section", ContractType = typeof(Avalonia.Controls.Panel), Cardinality = AtomUI.Theme.SemanticPartCardinality.Multiple, Since = "6.2.0", RuntimeCreated = true)] [AtomUI.Theme.SemanticPartAttribute("itemSubtitle", SelectorClass = "semantic-item-subtitle", SelectorRoute = "> .semantic-item /template/ .semantic-item-subtitle", ContractType = typeof(Avalonia.Controls.Presenters.ContentPresenter), Cardinality = AtomUI.Theme.SemanticPartCardinality.Multiple, Since = "6.2.0", RuntimeCreated = true)] [AtomUI.Theme.SemanticPartAttribute("itemTitle", SelectorClass = "semantic-item-title", SelectorRoute = "> .semantic-item /template/ .semantic-item-title", ContractType = typeof(Avalonia.Controls.Presenters.ContentPresenter), Cardinality = AtomUI.Theme.SemanticPartCardinality.Multiple, Since = "6.2.0", RuntimeCreated = true)] [AtomUI.Theme.SemanticPartAttribute("itemWrapper", SelectorClass = "semantic-item-wrapper", SelectorRoute = "> .semantic-item /template/ .semantic-item-wrapper", ContractType = typeof(Avalonia.Controls.Border), Cardinality = AtomUI.Theme.SemanticPartCardinality.Multiple, Since = "6.2.0", RuntimeCreated = true)] [Avalonia.Controls.Metadata.PseudoClassesAttribute({":vertical", ":horizontal"})] public class AtomUI.Desktop.Controls.Steps : AtomUI.Controls.AbstractSteps, AtomUI.Controls.IMotionAwareControl, AtomUI.Controls.ISizeTypeAware
+ [AtomUI.Theme.SemanticPartAttribute("item", SelectorClass = "semantic-item", SelectorRoute = "> .semantic-item", ContractType = typeof(AtomUI.Desktop.Controls.StepsItem), Cardinality = AtomUI.Theme.SemanticPartCardinality.Multiple, Since = "6.2.0", RuntimeCreated = true)] [AtomUI.Theme.SemanticPartAttribute("itemContent", SelectorClass = "semantic-item-content", SelectorRoute = "> .semantic-item /template/ .semantic-item-content", ContractType = typeof(Avalonia.Controls.Presenters.ContentPresenter), Cardinality = AtomUI.Theme.SemanticPartCardinality.Multiple, Since = "6.2.0", RuntimeCreated = true)] [AtomUI.Theme.SemanticPartAttribute("itemIcon", SelectorClass = "semantic-item-icon", SelectorRoute = "> .semantic-item /template/ .semantic-item-icon", ContractType = typeof(Avalonia.Controls.Primitives.TemplatedControl), Cardinality = AtomUI.Theme.SemanticPartCardinality.Multiple, Since = "6.2.0", RuntimeCreated = true)] [AtomUI.Theme.SemanticPartAttribute("itemRail", SelectorClass = "semantic-item-rail", SelectorRoute = "> .semantic-item /template/ .semantic-item-rail", ContractType = typeof(AtomUI.Controls.Primitives.DashedBorder), Cardinality = AtomUI.Theme.SemanticPartCardinality.Multiple, Since = "6.2.0", RuntimeCreated = true)] [AtomUI.Theme.SemanticPartAttribute("itemSection", SelectorClass = "semantic-item-section", SelectorRoute = "> .semantic-item /template/ .semantic-item-section", ContractType = typeof(Avalonia.Controls.Panel), Cardinality = AtomUI.Theme.SemanticPartCardinality.Multiple, Since = "6.2.0", RuntimeCreated = true)] [AtomUI.Theme.SemanticPartAttribute("itemSubtitle", SelectorClass = "semantic-item-subtitle", SelectorRoute = "> .semantic-item /template/ .semantic-item-subtitle", ContractType = typeof(Avalonia.Controls.Presenters.ContentPresenter), Cardinality = AtomUI.Theme.SemanticPartCardinality.Multiple, Since = "6.2.0", RuntimeCreated = true)] [AtomUI.Theme.SemanticPartAttribute("itemTitle", SelectorClass = "semantic-item-title", SelectorRoute = "> .semantic-item /template/ .semantic-item-title", ContractType = typeof(Avalonia.Controls.Presenters.ContentPresenter), Cardinality = AtomUI.Theme.SemanticPartCardinality.Multiple, Since = "6.2.0", RuntimeCreated = true)] [AtomUI.Theme.SemanticPartAttribute("itemWrapper", SelectorClass = "semantic-item-wrapper", SelectorRoute = "> .semantic-item /template/ .semantic-item-wrapper", ContractType = typeof(Avalonia.Controls.Border), Cardinality = AtomUI.Theme.SemanticPartCardinality.Multiple, Since = "6.2.0", RuntimeCreated = true)] public class AtomUI.Desktop.Controls.Steps : AtomUI.Controls.AbstractSteps, AtomUI.Controls.IMotionAwareControl, AtomUI.Controls.ISizeTypeAware
- public static readonly Avalonia.StyledProperty<int> CurrentProperty
+ public static readonly Avalonia.DirectProperty<AtomUI.Desktop.Controls.Steps, Avalonia.Layout.Orientation> EffectiveOrientationProperty
- public static readonly Avalonia.StyledProperty<int> InitialProperty
- public static readonly Avalonia.StyledProperty<Avalonia.Layout.Orientation> OrientationProperty
- public static readonly Avalonia.StyledProperty<AtomUI.Desktop.Controls.StepsStatus> StatusProperty
- public int Current { get; set; }
+ public Avalonia.Layout.Orientation EffectiveOrientation { get; }
- public int Initial { get; set; }
- public Avalonia.Layout.Orientation Orientation { get; set; }
- public AtomUI.Desktop.Controls.StepsStatus Status { get; set; }
- protected override void ClearContainerForItemOverride(Avalonia.Controls.Control container)
- protected override void ContainerIndexChangedOverride(Avalonia.Controls.Control container, int oldIndex, int newIndex)
- protected override Avalonia.Controls.Control CreateContainerForItemOverride(object? item, int index, object? recycleKey)
+ protected override AtomUI.Controls.AbstractStepsItem CreateStepsItem()
+ private protected override void OnOrientationChanged()
- protected override void PrepareContainerForItemOverride(Avalonia.Controls.Control container, object? item, int index)
```

## `AtomUI.Desktop.Controls.StepsItem`

```diff
- public static readonly Avalonia.StyledProperty<Avalonia.Controls.PathIcon?> IconProperty
- public static readonly Avalonia.StyledProperty<AtomUI.Desktop.Controls.StepsStatus?> StatusProperty
- public static readonly Avalonia.StyledProperty<object?> SubHeaderProperty
- public static readonly Avalonia.StyledProperty<Avalonia.Controls.Templates.IDataTemplate?> SubHeaderTemplateProperty
- public Avalonia.Controls.PathIcon? Icon { get; set; }
- public AtomUI.Desktop.Controls.StepsStatus? Status { get; set; }
- public object? SubHeader { get; set; }
- public Avalonia.Controls.Templates.IDataTemplate? SubHeaderTemplate { get; set; }
- protected override void OnPointerCaptureLost(Avalonia.Input.PointerCaptureLostEventArgs e)
- protected override void OnPointerEntered(Avalonia.Input.PointerEventArgs e)
- protected override void OnPointerExited(Avalonia.Input.PointerEventArgs e)
```

## `AtomUI.Desktop.Controls.TabItem`

```diff
- protected override void OnPointerMoved(Avalonia.Input.PointerEventArgs e)
```

## `AtomUI.Desktop.Controls.TabStripAlignment`

```diff
+ public enum AtomUI.Desktop.Controls.TabStripAlignment : int
+ Center = 1
+ End = 2
+ Start = 0
+ public TabStripAlignment()
```

## `AtomUI.Desktop.Controls.TabStripItem`

```diff
- public AtomUI.SizeType SizeType { get; set; }
- protected override void OnPointerMoved(Avalonia.Input.PointerEventArgs e)
```

## `AtomUI.Desktop.Controls.TextArea`

```diff
- [AtomUI.Theme.SemanticPartAttribute("clear", SelectorClass = "semantic-clear", SelectorRoute = "/template/ .semantic-scope-input-frame /template/ .semantic-scope-suffix > .semantic-suffix > .semantic-clear", ContractType = typeof(Avalonia.Controls.Button), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("count", SelectorClass = "semantic-count", ContractType = typeof(AtomUI.Desktop.Controls.TextBlock), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("textarea", SelectorClass = "semantic-textarea", ContractType = typeof(Avalonia.Controls.Presenters.TextPresenter), Since = "6.2.0")] public class AtomUI.Desktop.Controls.TextArea : AtomUI.Desktop.Controls.AbstractTextInput
+ [AtomUI.Theme.SemanticPartAttribute("clear", SelectorClass = "semantic-clear", SelectorRoute = "/template/ .semantic-scope-input-frame /template/ .semantic-scope-suffix > .semantic-suffix > .semantic-clear", ContractType = typeof(Avalonia.Controls.Button), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("count", SelectorClass = "semantic-count", ContractType = typeof(AtomUI.Desktop.Controls.TextBlock), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("textarea", SelectorClass = "semantic-textarea", ContractType = typeof(Avalonia.Controls.Presenters.TextPresenter), Since = "6.2.0")] public class AtomUI.Desktop.Controls.TextArea : AtomUI.Desktop.Controls.AbstractTextInput, AtomUI.Controls.IInputAffixes
- public static readonly Avalonia.StyledProperty<int> LinesProperty
+ public static readonly Avalonia.StyledProperty<int> PreferredLinesProperty
- public int Lines { get; set; }
+ public int PreferredLines { get; set; }
+ private object? AtomUI.Controls.IInputAffixes.get_InnerLeftContent()
+ private object? AtomUI.Controls.IInputAffixes.get_InnerRightContent()
+ private void AtomUI.Controls.IInputAffixes.set_InnerLeftContent(object? value)
+ private void AtomUI.Controls.IInputAffixes.set_InnerRightContent(object? value)
```

## `AtomUI.Desktop.Controls.TextBlock`

```diff
+ protected override void OnPropertyChanged(Avalonia.AvaloniaPropertyChangedEventArgs change)
```

## `AtomUI.Desktop.Controls.TextBlockHighlightStrategy`

```diff
- [System.FlagsAttribute] public enum AtomUI.Desktop.Controls.TextBlockHighlightStrategy : int
- All = 13
- BoldedMatch = 4
- HideUnMatched = 8
- HighlightedMatch = 1
- HighlightedWhole = 2
- public TextBlockHighlightStrategy()
```

## `AtomUI.Desktop.Controls.TextHighlightMode`

```diff
+ public enum AtomUI.Desktop.Controls.TextHighlightMode : int
+ Match = 1
+ None = 0
+ WholeText = 2
+ public TextHighlightMode()
```

## `AtomUI.Desktop.Controls.Timeline`

```diff
- [AtomUI.Theme.SemanticPartAttribute("item", SelectorClass = "semantic-item", SelectorRoute = "> .semantic-item", ContractType = typeof(AtomUI.Desktop.Controls.TimelineItem), Cardinality = AtomUI.Theme.SemanticPartCardinality.Multiple, Since = "6.2.0", RuntimeCreated = true)] [AtomUI.Theme.SemanticPartAttribute("itemContent", SelectorClass = "semantic-item-content", SelectorRoute = "> .semantic-item /template/ .semantic-item-content", ContractType = typeof(Avalonia.Controls.Presenters.ContentPresenter), Cardinality = AtomUI.Theme.SemanticPartCardinality.Multiple, Since = "6.2.0", RuntimeCreated = true)] [AtomUI.Theme.SemanticPartAttribute("itemHeader", SelectorClass = "semantic-item-header", SelectorRoute = "> .semantic-item /template/ .semantic-item-header", ContractType = typeof(Avalonia.Controls.StackPanel), Cardinality = AtomUI.Theme.SemanticPartCardinality.Multiple, Since = "6.2.0", RuntimeCreated = true)] [AtomUI.Theme.SemanticPartAttribute("itemIcon", SelectorClass = "semantic-item-icon", SelectorRoute = "> .semantic-item /template/ .semantic-indicator /template/ .semantic-item-icon", ContractType = typeof(Avalonia.Controls.Border), Cardinality = AtomUI.Theme.SemanticPartCardinality.Multiple, Since = "6.2.0", RuntimeCreated = true)] [AtomUI.Theme.SemanticPartAttribute("itemRail", SelectorClass = "semantic-item-rail", SelectorRoute = "> .semantic-item /template/ .semantic-indicator /template/ .semantic-item-rail", ContractType = typeof(Avalonia.Controls.Border), Cardinality = AtomUI.Theme.SemanticPartCardinality.Multiple, Since = "6.2.0", RuntimeCreated = true)] [AtomUI.Theme.SemanticPartAttribute("itemSection", SelectorClass = "semantic-item-section", SelectorRoute = "> .semantic-item /template/ .semantic-item-section", ContractType = typeof(Avalonia.Controls.Panel), Cardinality = AtomUI.Theme.SemanticPartCardinality.Multiple, Since = "6.2.0", RuntimeCreated = true)] [AtomUI.Theme.SemanticPartAttribute("itemTitle", SelectorClass = "semantic-item-title", SelectorRoute = "> .semantic-item /template/ .semantic-item-title", ContractType = typeof(AtomUI.Desktop.Controls.TextBlock), Cardinality = AtomUI.Theme.SemanticPartCardinality.Multiple, Since = "6.2.0", RuntimeCreated = true)] [AtomUI.Theme.SemanticPartAttribute("itemWrapper", SelectorClass = "semantic-item-wrapper", SelectorRoute = "> .semantic-item /template/ .semantic-item-wrapper", ContractType = typeof(Avalonia.Controls.Panel), Cardinality = AtomUI.Theme.SemanticPartCardinality.Multiple, Since = "6.2.0", RuntimeCreated = true)] public class AtomUI.Desktop.Controls.Timeline : AtomUI.Controls.Commons.AbstractTimeline
+ [AtomUI.Theme.SemanticPartAttribute("item", SelectorClass = "semantic-item", SelectorRoute = "> .semantic-item", ContractType = typeof(AtomUI.Desktop.Controls.TimelineItem), Cardinality = AtomUI.Theme.SemanticPartCardinality.Multiple, Since = "6.2.0", RuntimeCreated = true)] [AtomUI.Theme.SemanticPartAttribute("itemContent", SelectorClass = "semantic-item-content", SelectorRoute = "> .semantic-item /template/ .semantic-item-content", ContractType = typeof(Avalonia.Controls.Presenters.ContentPresenter), Cardinality = AtomUI.Theme.SemanticPartCardinality.Multiple, Since = "6.2.0", RuntimeCreated = true)] [AtomUI.Theme.SemanticPartAttribute("itemHeader", SelectorClass = "semantic-item-header", SelectorRoute = "> .semantic-item /template/ .semantic-item-header", ContractType = typeof(Avalonia.Controls.StackPanel), Cardinality = AtomUI.Theme.SemanticPartCardinality.Multiple, Since = "6.2.0", RuntimeCreated = true)] [AtomUI.Theme.SemanticPartAttribute("itemIcon", SelectorClass = "semantic-item-icon", SelectorRoute = "> .semantic-item /template/ .semantic-indicator /template/ .semantic-item-icon", ContractType = typeof(Avalonia.Controls.Border), Cardinality = AtomUI.Theme.SemanticPartCardinality.Multiple, Since = "6.2.0", RuntimeCreated = true)] [AtomUI.Theme.SemanticPartAttribute("itemLabel", SelectorClass = "semantic-item-label", SelectorRoute = "> .semantic-item /template/ .semantic-item-label", ContractType = typeof(Avalonia.Controls.Presenters.ContentPresenter), Cardinality = AtomUI.Theme.SemanticPartCardinality.Multiple, Since = "6.2.0", RuntimeCreated = true)] [AtomUI.Theme.SemanticPartAttribute("itemRail", SelectorClass = "semantic-item-rail", SelectorRoute = "> .semantic-item /template/ .semantic-indicator /template/ .semantic-item-rail", ContractType = typeof(Avalonia.Controls.Border), Cardinality = AtomUI.Theme.SemanticPartCardinality.Multiple, Since = "6.2.0", RuntimeCreated = true)] [AtomUI.Theme.SemanticPartAttribute("itemSection", SelectorClass = "semantic-item-section", SelectorRoute = "> .semantic-item /template/ .semantic-item-section", ContractType = typeof(Avalonia.Controls.Panel), Cardinality = AtomUI.Theme.SemanticPartCardinality.Multiple, Since = "6.2.0", RuntimeCreated = true)] [AtomUI.Theme.SemanticPartAttribute("itemWrapper", SelectorClass = "semantic-item-wrapper", SelectorRoute = "> .semantic-item /template/ .semantic-item-wrapper", ContractType = typeof(Avalonia.Controls.Panel), Cardinality = AtomUI.Theme.SemanticPartCardinality.Multiple, Since = "6.2.0", RuntimeCreated = true)] public class AtomUI.Desktop.Controls.Timeline : AtomUI.Controls.Commons.AbstractTimeline
```

## `AtomUI.Theme.Styling.TimelineItemLabelStyle`

```diff
+ public sealed class AtomUI.Theme.Styling.TimelineItemLabelStyle : Avalonia.Styling.Style
+ public TimelineItemLabelStyle()
```
