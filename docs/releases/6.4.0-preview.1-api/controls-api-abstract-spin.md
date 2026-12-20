# `AtomUI.Controls.dll` · API · AbstractSpin – FormUrlValidator

[API index · 变更索引](overview.md)

`-` 6.3.5 · `+` 6.4.0-preview.1 · `net8.0` · `net10.0` · `net11.0`

## `AtomUI.Controls.Commons.AbstractSpin`

```diff
- protected override void OnApplyTemplate(Avalonia.Controls.Primitives.TemplateAppliedEventArgs e)
- protected override void OnPropertyChanged(Avalonia.AvaloniaPropertyChangedEventArgs change)
```

## `AtomUI.Controls.AbstractSteps`

```diff
+ protected override void ContainerForItemPreparedOverride(Avalonia.Controls.Control container, object? item, int index)
+ private protected virtual void OnOrientationChanged()
+ private protected void UpdateOrientationPseudoClasses(Avalonia.Layout.Orientation orientation)
```

## `AtomUI.Controls.AbstractStepsItem`

```diff
- private protected void SetStepState(int number, bool isCurrent, AtomUI.Desktop.Controls.StepsStatus automaticStatus, bool isFirst, bool isLast)
```

## `AtomUI.Controls.AbstractTabItem`

```diff
+ protected override void OnPropertyChanged(Avalonia.AvaloniaPropertyChangedEventArgs change)
```

## `AtomUI.Controls.Commons.AbstractTag`

```diff
+ public static readonly Avalonia.StyledProperty<AtomUI.Controls.IIconTemplate?> CloseIconTemplateProperty
+ public static readonly Avalonia.DirectProperty<AtomUI.Controls.Commons.AbstractTag, Avalonia.Controls.PathIcon?> EffectiveCloseIconProperty
+ public AtomUI.Controls.IIconTemplate? CloseIconTemplate { get; set; }
+ public Avalonia.Controls.PathIcon? EffectiveCloseIcon { get; private set; }
```

## `AtomUI.Controls.AbstractTextInput`

```diff
- public static readonly Avalonia.StyledProperty<bool> IsAllowClearProperty
+ public static readonly Avalonia.StyledProperty<bool> IsClearButtonEnabledProperty
- public static readonly Avalonia.StyledProperty<bool> IsEnableRevealButtonProperty
+ public static readonly Avalonia.StyledProperty<bool> IsRevealButtonEnabledProperty
- public bool IsAllowClear { get; set; }
+ public bool IsClearButtonEnabled { get; set; }
- public bool IsEnableRevealButton { get; set; }
+ public bool IsRevealButtonEnabled { get; set; }
```

## `AtomUI.Controls.Commons.AbstractTimeline`

```diff
+ public static readonly Avalonia.StyledProperty<object?> PendingContentProperty
+ public static readonly Avalonia.StyledProperty<Avalonia.Controls.Templates.IDataTemplate?> PendingContentTemplateProperty
- public static readonly Avalonia.StyledProperty<Avalonia.Controls.PathIcon?> PendingIconProperty
+ public static readonly Avalonia.StyledProperty<AtomUI.Controls.IIconTemplate?> PendingIconTemplateProperty
- public static readonly Avalonia.StyledProperty<object?> PendingProperty
- public object? Pending { get; set; }
+ public object? PendingContent { get; set; }
+ public Avalonia.Controls.Templates.IDataTemplate? PendingContentTemplate { get; set; }
- public Avalonia.Controls.PathIcon? PendingIcon { get; set; }
+ public AtomUI.Controls.IIconTemplate? PendingIconTemplate { get; set; }
- public AbstractTimeline()
+ protected AbstractTimeline()
+ protected override void ClearContainerForItemOverride(Avalonia.Controls.Control container)
- protected override void ContainerForItemPreparedOverride(Avalonia.Controls.Control container, object? item, int index)
- protected override void ContainerIndexChangedOverride(Avalonia.Controls.Control container, int oldIndex, int newIndex)
- protected override void OnAttachedToLogicalTree(Avalonia.LogicalTree.LogicalTreeAttachmentEventArgs e)
- protected override void PrepareContainerForItemOverride(Avalonia.Controls.Control element, object? item, int index)
```

## `AtomUI.Controls.Commons.AbstractTimelineItem`

```diff
- public static readonly Avalonia.StyledProperty<Avalonia.Controls.PathIcon?> IndicatorIconProperty
+ public static readonly Avalonia.StyledProperty<AtomUI.Controls.IIconTemplate?> IndicatorIconTemplateProperty
- public static readonly Avalonia.StyledProperty<string?> LabelProperty
+ public static readonly Avalonia.StyledProperty<object?> LabelProperty
+ public static readonly Avalonia.StyledProperty<Avalonia.Controls.Templates.IDataTemplate?> LabelTemplateProperty
- public Avalonia.Controls.PathIcon? IndicatorIcon { get; set; }
+ public AtomUI.Controls.IIconTemplate? IndicatorIconTemplate { get; set; }
- public string? Label { get; set; }
+ public object? Label { get; set; }
+ public Avalonia.Controls.Templates.IDataTemplate? LabelTemplate { get; set; }
+ protected override void OnApplyTemplate(Avalonia.Controls.Primitives.TemplateAppliedEventArgs e)
- protected override void OnAttachedToLogicalTree(Avalonia.LogicalTree.LogicalTreeAttachmentEventArgs e)
```

## `AtomUI.Controls.Commons.AbstractToggleIconButton`

```diff
- public abstract class AtomUI.Controls.Commons.AbstractToggleIconButton : Avalonia.Controls.Primitives.ToggleButton, AtomUI.Controls.IMotionAwareControl
+ public abstract class AtomUI.Controls.Commons.AbstractToggleIconButton : Avalonia.Controls.Primitives.ToggleButton, AtomUI.Controls.IMotionAwareControl, Avalonia.Rendering.ICustomHitTest
- public static readonly Avalonia.StyledProperty<Avalonia.Media.IBrush?> ActiveIconBrushProperty
- public static readonly Avalonia.StyledProperty<Avalonia.Media.IBrush?> DisabledIconBrushProperty
+ public static readonly Avalonia.DirectProperty<AtomUI.Controls.Commons.AbstractToggleIconButton, bool> IsFlyoutOpenProperty
- public static readonly Avalonia.StyledProperty<Avalonia.Media.IBrush?> NormalIconBrushProperty
- public static readonly Avalonia.StyledProperty<Avalonia.Media.IBrush?> SelectedIconBrushProperty
- public static readonly Avalonia.StyledProperty<Avalonia.Controls.PathIcon?> UnCheckedIconProperty
+ public static readonly Avalonia.StyledProperty<Avalonia.Controls.PathIcon?> UncheckedIconProperty
- public Avalonia.Media.IBrush? ActiveIconBrush { get; set; }
- public Avalonia.Media.IBrush? DisabledIconBrush { get; set; }
+ public bool IsFlyoutOpen { get; }
- public Avalonia.Media.IBrush? NormalIconBrush { get; set; }
- public Avalonia.Media.IBrush? SelectedIconBrush { get; set; }
- public Avalonia.Controls.PathIcon? UnCheckedIcon { get; set; }
+ public Avalonia.Controls.PathIcon? UncheckedIcon { get; set; }
- protected virtual bool NotifyHistTest(Avalonia.Point point)
+ protected override void OnAttachedToVisualTree(Avalonia.VisualTreeAttachmentEventArgs e)
+ protected override void OnClick()
+ protected virtual bool OnHitTest(Avalonia.Point point)
+ protected override void OnPointerReleased(Avalonia.Input.PointerReleasedEventArgs e)
+ protected override void OnPropertyChanged(Avalonia.AvaloniaPropertyChangedEventArgs change)
```

## `AtomUI.Controls.AbstractToggleSwitch`

```diff
- [Avalonia.Controls.Metadata.TemplatePartAttribute("PART_SwitchKnob", typeof(AtomUI.Controls.SwitchKnob))] [Avalonia.Controls.Metadata.TemplatePartAttribute("PART_Track", typeof(Avalonia.Controls.Control))] public abstract class AtomUI.Controls.AbstractToggleSwitch : Avalonia.Controls.Primitives.ToggleButton, AtomUI.Animations.ITransitionInitializationOwner, AtomUI.Controls.ICustomizableSizeTypeAware, AtomUI.Controls.IFormItemAware, AtomUI.Controls.IInteractionEffectAwareControl, AtomUI.Controls.IMotionAwareControl, AtomUI.Controls.Primitives.IFocusOutlineShapeProvider, Avalonia.Rendering.ICustomHitTest
+ [Avalonia.Controls.Metadata.TemplatePartAttribute("PART_MainContainer", typeof(AtomUI.Controls.ToggleSwitchContentPanel))] [Avalonia.Controls.Metadata.TemplatePartAttribute("PART_SwitchKnob", typeof(AtomUI.Controls.SwitchKnob))] [Avalonia.Controls.Metadata.TemplatePartAttribute("PART_Track", typeof(Avalonia.Controls.Control))] public abstract class AtomUI.Controls.AbstractToggleSwitch : Avalonia.Controls.Primitives.ToggleButton, AtomUI.Animations.ITransitionInitializationOwner, AtomUI.Controls.ICustomizableSizeTypeAware, AtomUI.Controls.IFormItemAware, AtomUI.Controls.IInteractionEffectAwareControl, AtomUI.Controls.IMotionAwareControl, AtomUI.Controls.Primitives.IFocusOutlineShapeProvider, Avalonia.Rendering.ICustomHitTest
- public static readonly Avalonia.StyledProperty<bool> IsInteractionEffectEnabledProperty
+ public static readonly Avalonia.StyledProperty<bool> IsVisualFeedbackEnabledProperty
- public static readonly Avalonia.StyledProperty<Avalonia.Point> OffContentOffsetProperty
+ public static readonly Avalonia.DirectProperty<AtomUI.Controls.AbstractToggleSwitch, Avalonia.Point> OffContentOffsetProperty
- public static readonly Avalonia.StyledProperty<Avalonia.Point> OnContentOffsetProperty
+ public static readonly Avalonia.DirectProperty<AtomUI.Controls.AbstractToggleSwitch, Avalonia.Point> OnContentOffsetProperty
- private protected virtual (object NormalMin, object NormalMax, object SmallMin, object SmallMax)? ContentMarginKeys { get; }
+ protected override bool IsEnabledCore { get; }
- public bool IsInteractionEffectEnabled { get; set; }
+ public bool IsVisualFeedbackEnabled { get; set; }
- public Avalonia.Point OffContentOffset { get; set; }
+ public Avalonia.Point OffContentOffset { get; }
- public Avalonia.Point OnContentOffset { get; set; }
+ public Avalonia.Point OnContentOffset { get; }
- protected override void OnPointerPressed(Avalonia.Input.PointerPressedEventArgs e)
- protected override void OnPointerReleased(Avalonia.Input.PointerReleasedEventArgs e)
```

## `AtomUI.Controls.AdaptiveLayout`

```diff
+ public sealed class AtomUI.Controls.AdaptiveLayout : Avalonia.Controls.Panel
+ public AdaptiveLayout()
+ protected override Avalonia.Size ArrangeOverride(Avalonia.Size finalSize)
+ protected override void ChildrenChanged(object? sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
+ protected override Avalonia.Size MeasureOverride(Avalonia.Size availableSize)
+ protected override void OnDetachedFromVisualTree(Avalonia.VisualTreeAttachmentEventArgs e)
```

## `AtomUI.Controls.AdaptivePane`

```diff
+ [Avalonia.Controls.Metadata.PseudoClassesAttribute({":compact", ":expanded", ":collapsed"})] [Avalonia.Controls.Metadata.TemplatePartAttribute("PART_CompactContentPresenter", typeof(Avalonia.Controls.Presenters.ContentPresenter), IsRequired = false)] [Avalonia.Controls.Metadata.TemplatePartAttribute("PART_ContentPresenter", typeof(Avalonia.Controls.Presenters.ContentPresenter), IsRequired = true)] public sealed class AtomUI.Controls.AdaptivePane : Avalonia.Controls.ContentControl
+ public static readonly Avalonia.StyledProperty<object?> CompactContentProperty
+ public static readonly Avalonia.StyledProperty<Avalonia.Controls.Templates.IDataTemplate?> CompactContentTemplateProperty
+ public static readonly Avalonia.StyledProperty<double?> CompactRevealWidthProperty
+ public static readonly Avalonia.DirectProperty<AtomUI.Controls.AdaptivePane, AtomUI.Controls.AdaptivePaneState> ContentStateProperty
+ public static readonly Avalonia.StyledProperty<Avalonia.Controls.Control?> FocusFallbackProperty
+ public static readonly Avalonia.StyledProperty<AtomUI.Controls.PaneGrowthRange?> GrowthRangeProperty
+ public static readonly Avalonia.DirectProperty<AtomUI.Controls.AdaptivePane, bool> IsContentVisibleProperty
+ public static readonly Avalonia.StyledProperty<double> RestoreDeltaProperty
+ public static readonly Avalonia.StyledProperty<double> RevealWidthProperty
+ public object? CompactContent { get; set; }
+ public Avalonia.Controls.Templates.IDataTemplate? CompactContentTemplate { get; set; }
+ public double? CompactRevealWidth { get; set; }
+ public AtomUI.Controls.AdaptivePaneState ContentState { get; }
+ public Avalonia.Controls.Control? FocusFallback { get; set; }
+ public AtomUI.Controls.PaneGrowthRange? GrowthRange { get; set; }
+ public bool IsContentVisible { get; }
+ public double RestoreDelta { get; set; }
+ public double RevealWidth { get; set; }
+ public AdaptivePane()
+ protected override Avalonia.Size MeasureOverride(Avalonia.Size availableSize)
+ protected override void OnApplyTemplate(Avalonia.Controls.Primitives.TemplateAppliedEventArgs e)
+ protected override void OnDetachedFromVisualTree(Avalonia.VisualTreeAttachmentEventArgs e)
+ protected override void OnPointerCaptureLost(Avalonia.Input.PointerCaptureLostEventArgs e)
+ protected override void OnPropertyChanged(Avalonia.AvaloniaPropertyChangedEventArgs change)
```

## `AtomUI.Controls.AdaptivePaneState`

```diff
+ public enum AtomUI.Controls.AdaptivePaneState : int
+ Collapsed = 0
+ Compact = 1
+ Expanded = 2
+ public AdaptivePaneState()
```

## `AtomUI.Controls.AsyncImage`

```diff
- public static readonly Avalonia.DirectProperty<AtomUI.Controls.AsyncImage, bool> IsFailedProperty
+ public static readonly Avalonia.DirectProperty<AtomUI.Controls.AsyncImage, bool> IsImageLoadFailedProperty
+ public static readonly Avalonia.DirectProperty<AtomUI.Controls.AsyncImage, bool> IsImageLoadedProperty
+ public static readonly Avalonia.DirectProperty<AtomUI.Controls.AsyncImage, bool> IsImageLoadingProperty
- public static readonly Avalonia.DirectProperty<AtomUI.Controls.AsyncImage, bool> IsLoadedProperty
- public static readonly Avalonia.DirectProperty<AtomUI.Controls.AsyncImage, bool> IsLoadingProperty
- public bool IsFailed { get; }
+ public bool IsImageLoadFailed { get; }
+ public bool IsImageLoaded { get; }
+ public bool IsImageLoading { get; }
- public bool IsLoaded { get; }
- public bool IsLoading { get; }
```

## `AtomUI.Controls.Avatar`

```diff
- public class AtomUI.Controls.Avatar : AtomUI.Controls.AbstractAvatar
+ [AtomUI.Theme.SemanticPartAttribute("frame", SelectorClass = "semantic-frame", ContractType = typeof(AtomUI.Controls.Primitives.PixelAlignedBorder), Cardinality = AtomUI.Theme.SemanticPartCardinality.Single, Since = "6.3.5")] [AtomUI.Theme.SemanticPartAttribute("icon", SelectorClass = "semantic-icon", ContractType = typeof(AtomUI.Controls.IconPresenter), Cardinality = AtomUI.Theme.SemanticPartCardinality.Single, Since = "6.3.5")] [AtomUI.Theme.SemanticPartAttribute("image", SelectorClass = "semantic-image", ContractType = typeof(Avalonia.Controls.Image), Cardinality = AtomUI.Theme.SemanticPartCardinality.Single, Since = "6.3.5")] [AtomUI.Theme.SemanticPartAttribute("text", SelectorClass = "semantic-text", ContractType = typeof(Avalonia.Controls.TextBlock), Cardinality = AtomUI.Theme.SemanticPartCardinality.Single, Since = "6.3.5")] public class AtomUI.Controls.Avatar : AtomUI.Controls.AbstractAvatar
```

## `AtomUI.Theme.Styling.AvatarFrameStyle`

```diff
+ public sealed class AtomUI.Theme.Styling.AvatarFrameStyle : Avalonia.Styling.Style
+ public AvatarFrameStyle()
```

## `AtomUI.Theme.Styling.AvatarIconStyle`

```diff
+ public sealed class AtomUI.Theme.Styling.AvatarIconStyle : Avalonia.Styling.Style
+ public AvatarIconStyle()
```

## `AtomUI.Theme.Styling.AvatarImageStyle`

```diff
+ public sealed class AtomUI.Theme.Styling.AvatarImageStyle : Avalonia.Styling.Style
+ public AvatarImageStyle()
```

## `AtomUI.Controls.AvatarPseudoClass`

```diff
- public static class AtomUI.Controls.AvatarPseudoClass
- public const string Custom = ":custom-size"
- public const string Large = ":large"
- public const string Middle = ":middle"
- public const string Small = ":small"
```

## `AtomUI.Theme.Styling.AvatarTextStyle`

```diff
+ public sealed class AtomUI.Theme.Styling.AvatarTextStyle : Avalonia.Styling.Style
+ public AvatarTextStyle()
```

## `AtomUI.Controls.AvatarToken`

```diff
+ public double AvatarIconSize { get; set; }
+ public double AvatarIconSizeLG { get; set; }
+ public double AvatarIconSizeSM { get; set; }
- public double TextFontSize { get; set; }
- public double TextFontSizeLG { get; set; }
- public double TextFontSizeSM { get; set; }
```

## `AXAML`

```diff
+ [Avalonia.Metadata.XmlnsDefinitionAttribute("https://atomui.net", "AtomUI.Theme.Styling")]
```

## `AtomUI.Controls.Converters.ButtonIconVisibleConverter`

```diff
- public class AtomUI.Controls.Converters.ButtonIconVisibleConverter : Avalonia.Data.Converters.IMultiValueConverter
- public ButtonIconVisibleConverter()
- public object? Convert(System.Collections.Generic.IList<object?> values, System.Type targetType, object? parameter, System.Globalization.CultureInfo culture)
```

## `AtomUI.Desktop.Controls.CascaderOption`

```diff
+ private void AtomUI.Desktop.Controls.ICascaderOption.SetParentNode(AtomUI.Desktop.Controls.ICascaderOption? parentNode)
- public void UpdateParentNode(AtomUI.Desktop.Controls.ICascaderOption? parentNode)
```

## `AtomUI.Controls.CheckableTagGroupCheckedChangedEventArgs`

```diff
+ public bool IsSelectionModeChanged { get; }
+ public System.Collections.Generic.IReadOnlyList<object> NewCheckedItems { get; }
+ public System.Collections.Generic.IReadOnlyList<object> OldCheckedItems { get; }
+ public CheckableTagGroupCheckedChangedEventArgs(Avalonia.Interactivity.RoutedEvent routedEvent, bool isMultiple, bool isSelectionModeChanged, System.Collections.Generic.IReadOnlyList<object> oldCheckedItems, System.Collections.Generic.IReadOnlyList<object> newCheckedItems)
- public CheckableTagGroupCheckedChangedEventArgs(Avalonia.Interactivity.RoutedEvent routedEvent, bool isMultiple, object? oldCheckedItem, object? newCheckedItem, System.Collections.IList addedItems, System.Collections.IList removedItems)
```

## `AtomUI.Controls.CollapseItemData`

```diff
+ public record AtomUI.Controls.CollapseItemData : AtomUI.Controls.ICollapseItemData, System.IEquatable<AtomUI.Controls.CollapseItemData>
+ protected virtual System.Type EqualityContract { get; }
+ public object? Header { get; init; }
+ public bool IsEnabled { get; init; }
+ public bool IsExpandIconVisible { get; init; }
+ public bool IsSelected { get; init; }
+ public CollapseItemData()
+ protected CollapseItemData(AtomUI.Controls.CollapseItemData original)
+ public virtual bool Equals(AtomUI.Controls.CollapseItemData? other)
+ public override bool Equals(object? obj)
+ public override int GetHashCode()
+ protected virtual bool PrintMembers(System.Text.StringBuilder builder)
+ public override string ToString()
+ public static bool operator ==(AtomUI.Controls.CollapseItemData? left, AtomUI.Controls.CollapseItemData? right)
+ public static bool operator !=(AtomUI.Controls.CollapseItemData? left, AtomUI.Controls.CollapseItemData? right)
+ public virtual AtomUI.Controls.CollapseItemData <Clone>$()
```

## `AtomUI.Generated.AtomUIControls.ControlPackageGroup_26DEB4BA03852C48`

```diff
- [System.ComponentModel.EditorBrowsableAttribute(System.ComponentModel.EditorBrowsableState.Never)] public sealed class AtomUI.Generated.AtomUIControls.ControlPackageGroup_26DEB4BA03852C48
```

## `AtomUI.Generated.AtomUIControls.ControlPackageGroup_50147663B8F9D632`

```diff
+ [System.ComponentModel.EditorBrowsableAttribute(System.ComponentModel.EditorBrowsableState.Never)] public sealed class AtomUI.Generated.AtomUIControls.ControlPackageGroup_50147663B8F9D632
```

## `AtomUI.Controls.Primitives.DashedBorder`

```diff
- public static readonly Avalonia.StyledProperty<bool> ClipContentToCornerRadiusProperty
+ public static readonly Avalonia.StyledProperty<bool> IsCornerClippingEnabledProperty
- public bool ClipContentToCornerRadius { get; set; }
+ public bool IsCornerClippingEnabled { get; set; }
```

## `AtomUI.Controls.FormAssertValidator`

```diff
- public class AtomUI.Controls.FormAssertValidator : AtomUI.Controls.AbstractFormValidator
+ public class AtomUI.Controls.FormAssertValidator : AtomUI.Controls.IFormValidator
- public bool AssertResult { get; set; }
+ public string? Message { get; set; }
+ public AtomUI.Controls.FormValidateResult Result { get; set; }
+ [System.Runtime.CompilerServices.AsyncStateMachineAttribute(typeof(AtomUI.Controls.FormAssertValidator.<ValidateAsync>d__12))] public System.Threading.Tasks.Task<AtomUI.Controls.FormValidateResult> ValidateAsync(string fieldName, object? value, System.Threading.CancellationToken cancellationToken)
- [System.Runtime.CompilerServices.AsyncStateMachineAttribute(typeof(AtomUI.Controls.FormAssertValidator.<ValidateCoreAsync>d__8))] protected override System.Threading.Tasks.Task<bool> ValidateCoreAsync(string fieldName, object? value, System.Threading.CancellationToken cancellationToken)
```

## `AtomUI.Controls.FormNotNullValidator`

```diff
- [System.Runtime.CompilerServices.AsyncStateMachineAttribute(typeof(AtomUI.Controls.FormNotNullValidator.<ValidateCoreAsync>d__0))] protected override System.Threading.Tasks.Task<bool> ValidateCoreAsync(string fieldName, object? value, System.Threading.CancellationToken cancellationToken)
+ protected override System.Threading.Tasks.Task<bool> ValidateCoreAsync(string fieldName, object? value, System.Threading.CancellationToken cancellationToken)
```

## `AtomUI.Controls.FormStringLengthValidator`

```diff
- [System.Runtime.CompilerServices.AsyncStateMachineAttribute(typeof(AtomUI.Controls.FormStringLengthValidator.<ValidateCoreAsync>d__8))] protected override System.Threading.Tasks.Task<bool> ValidateCoreAsync(string fieldName, object? value, System.Threading.CancellationToken cancellationToken)
+ protected override System.Threading.Tasks.Task<bool> ValidateCoreAsync(string fieldName, object? value, System.Threading.CancellationToken cancellationToken)
```

## `AtomUI.Controls.FormStringNotEmptyValidator`

```diff
- [System.Runtime.CompilerServices.AsyncStateMachineAttribute(typeof(AtomUI.Controls.FormStringNotEmptyValidator.<ValidateCoreAsync>d__0))] protected override System.Threading.Tasks.Task<bool> ValidateCoreAsync(string fieldName, object? value, System.Threading.CancellationToken cancellationToken)
+ protected override System.Threading.Tasks.Task<bool> ValidateCoreAsync(string fieldName, object? value, System.Threading.CancellationToken cancellationToken)
```

## `AtomUI.Controls.FormUrlValidator`

```diff
- [System.Runtime.CompilerServices.AsyncStateMachineAttribute(typeof(AtomUI.Controls.FormUrlValidator.<ValidateCoreAsync>d__1))] protected override System.Threading.Tasks.Task<bool> ValidateCoreAsync(string fieldName, object? value, System.Threading.CancellationToken cancellationToken)
+ protected override System.Threading.Tasks.Task<bool> ValidateCoreAsync(string fieldName, object? value, System.Threading.CancellationToken cancellationToken)
```
