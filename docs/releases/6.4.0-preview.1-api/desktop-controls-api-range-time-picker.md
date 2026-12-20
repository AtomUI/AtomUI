# `AtomUI.Desktop.Controls.dll` · API · RangeTimePicker – SkeletonToken

[API index · 变更索引](overview.md)

`-` 6.3.5 · `+` 6.4.0-preview.1 · `net8.0` · `net10.0` · `net11.0`

## `AtomUI.Desktop.Controls.RangeTimePicker`

```diff
- [AtomUI.Theme.SemanticPartAttribute("clear", SelectorClass = "semantic-clear", SelectorRoute = ">> .semantic-scope-handle /template/ .semantic-clear", CrossNestedOwners = true, ContractType = typeof(AtomUI.Desktop.Controls.IconButton), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("input", SelectorClass = "semantic-input", SelectorRoute = "/template/ .semantic-input", ContractType = typeof(AtomUI.Desktop.Controls.TextBox), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("popup.column", SelectorClass = "semantic-time-column", SelectorRoute = "/template/ .semantic-popup-root >> .semantic-time-column", CrossVisualRoot = true, RuntimeCreated = true, Cardinality = AtomUI.Theme.SemanticPartCardinality.Multiple, ContractType = typeof(Avalonia.Controls.Panel), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("popup.container", SelectorClass = "semantic-popup-container", SelectorRoute = "/template/ .semantic-popup-root >> .semantic-popup-container", CrossVisualRoot = true, RuntimeCreated = true, ContractType = typeof(Avalonia.Controls.DockPanel), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("popup.content", SelectorClass = "semantic-time-content", SelectorRoute = "/template/ .semantic-popup-root >> .semantic-time-content", CrossVisualRoot = true, RuntimeCreated = true, ContractType = typeof(Avalonia.Controls.Grid), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("popup.footer", SelectorClass = "semantic-popup-footer", SelectorRoute = "/template/ .semantic-popup-root >> .semantic-popup-footer", CrossVisualRoot = true, RuntimeCreated = true, ContractType = typeof(AtomUI.Controls.Primitives.PixelAlignedBorder), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("popup.item", SelectorClass = "semantic-time-item", SelectorRoute = "/template/ .semantic-popup-root >> .semantic-time-item", CrossVisualRoot = true, RuntimeCreated = true, Cardinality = AtomUI.Theme.SemanticPartCardinality.Multiple, ContractType = typeof(Avalonia.Controls.ListBoxItem), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("popup.root", SelectorClass = "semantic-popup-root", SelectorRoute = "/template/ .semantic-popup-root", CrossVisualRoot = true, ContractType = typeof(AtomUI.Desktop.Controls.ArrowDecoratedBox), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("prefix", SelectorClass = "semantic-prefix", SelectorRoute = "/template/ .semantic-scope-input /template/ .semantic-scope-prefix > .semantic-prefix", ContractType = typeof(Avalonia.Controls.Presenters.ContentPresenter), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("secondaryInput", SelectorClass = "semantic-secondary-input", SelectorRoute = "/template/ .semantic-secondary-input", ContractType = typeof(AtomUI.Desktop.Controls.TextBox), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("suffix", SelectorClass = "semantic-suffix", SelectorRoute = "/template/ .semantic-scope-input /template/ .semantic-scope-suffix > .semantic-suffix", ContractType = typeof(Avalonia.Controls.StackPanel), Since = "6.2.0")] public class AtomUI.Desktop.Controls.RangeTimePicker : AtomUI.Desktop.Controls.Primitives.RangeInfoPickerInput
+ [AtomUI.Theme.SemanticPartAttribute("clear", SelectorClass = "semantic-clear", SelectorRoute = ">> .semantic-scope-handle /template/ .semantic-clear", CrossNestedOwners = true, ContractType = typeof(AtomUI.Desktop.Controls.IconButton), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("input", SelectorClass = "semantic-input", SelectorRoute = "/template/ .semantic-input", ContractType = typeof(AtomUI.Desktop.Controls.TextBox), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("popup.column", SelectorClass = "semantic-time-column", SelectorRoute = "/template/ .semantic-popup-root >> .semantic-time-column", CrossVisualRoot = true, RuntimeCreated = true, Cardinality = AtomUI.Theme.SemanticPartCardinality.Multiple, ContractType = typeof(Avalonia.Controls.Panel), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("popup.container", SelectorClass = "semantic-popup-container", SelectorRoute = "/template/ .semantic-popup-root >> .semantic-popup-container", CrossVisualRoot = true, RuntimeCreated = true, ContractType = typeof(Avalonia.Controls.DockPanel), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("popup.content", SelectorClass = "semantic-time-content", SelectorRoute = "/template/ .semantic-popup-root >> .semantic-time-content", CrossVisualRoot = true, RuntimeCreated = true, ContractType = typeof(Avalonia.Controls.Grid), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("popup.footer", SelectorClass = "semantic-popup-footer", SelectorRoute = "/template/ .semantic-popup-root >> .semantic-popup-footer", CrossVisualRoot = true, RuntimeCreated = true, ContractType = typeof(AtomUI.Controls.Primitives.PixelAlignedBorder), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("popup.item", SelectorClass = "semantic-time-item", SelectorRoute = "/template/ .semantic-popup-root >> .semantic-time-item", CrossVisualRoot = true, RuntimeCreated = true, Cardinality = AtomUI.Theme.SemanticPartCardinality.Multiple, ContractType = typeof(Avalonia.Controls.ListBoxItem), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("popup.root", SelectorClass = "semantic-popup-root", SelectorRoute = "/template/ .semantic-popup-root", CrossVisualRoot = true, ContractType = typeof(AtomUI.Desktop.Controls.ArrowDecoratedBox), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("prefix", SelectorClass = "semantic-prefix", SelectorRoute = "/template/ .semantic-scope-input /template/ .semantic-scope-prefix > .semantic-prefix", ContractType = typeof(Avalonia.Controls.Presenters.ContentPresenter), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("secondaryInput", SelectorClass = "semantic-secondary-input", SelectorRoute = "/template/ .semantic-secondary-input", ContractType = typeof(AtomUI.Desktop.Controls.TextBox), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("suffix", SelectorClass = "semantic-suffix", SelectorRoute = "/template/ .semantic-scope-input /template/ .semantic-scope-suffix > .semantic-suffix", ContractType = typeof(Avalonia.Controls.StackPanel), Since = "6.2.0")] [Avalonia.Controls.Metadata.PseudoClassesAttribute({":end-anchored"})] public class AtomUI.Desktop.Controls.RangeTimePicker : AtomUI.Desktop.Controls.Primitives.RangeInfoPickerInput
+ public static readonly Avalonia.StyledProperty<System.TimeOnly?> DefaultEndTimeProperty
+ public static readonly Avalonia.StyledProperty<AtomUI.Desktop.Controls.TimeRange?> DefaultRangeProperty
+ public static readonly Avalonia.StyledProperty<System.TimeOnly?> DefaultStartTimeProperty
+ public static readonly Avalonia.StyledProperty<System.TimeOnly?> EndTimeProperty
+ public static readonly Avalonia.StyledProperty<string?> FormatProperty
+ public static readonly Avalonia.StyledProperty<int> HourIncrementProperty
+ public static readonly Avalonia.StyledProperty<bool> IsAllowOvernightProperty
- public static readonly Avalonia.StyledProperty<bool> IsChangeOnScrollProperty
+ public static readonly Avalonia.StyledProperty<bool> IsConfirmationRequiredProperty
- public static readonly Avalonia.StyledProperty<bool> IsNeedConfirmProperty
+ public static readonly Avalonia.StyledProperty<bool> IsScrollSelectionEnabledProperty
+ public static readonly Avalonia.StyledProperty<bool> IsShowSecondsProperty
+ public static readonly Avalonia.StyledProperty<bool> IsStrictStepEnabledProperty
+ public static readonly Avalonia.StyledProperty<System.TimeOnly?> MaxTimeProperty
+ public static readonly Avalonia.StyledProperty<System.TimeOnly?> MinTimeProperty
+ public static readonly Avalonia.StyledProperty<System.TimeOnly?> PickerDisplayTimeProperty
- public static readonly Avalonia.StyledProperty<System.TimeSpan?> RangeEndDefaultTimeProperty
- public static readonly Avalonia.StyledProperty<System.TimeSpan?> RangeEndSelectedTimeProperty
- public static readonly Avalonia.StyledProperty<System.TimeSpan?> RangeStartDefaultTimeProperty
- public static readonly Avalonia.StyledProperty<System.TimeSpan?> RangeStartSelectedTimeProperty
+ public static readonly Avalonia.StyledProperty<AtomUI.Desktop.Controls.TimeRange?> SelectedRangeProperty
+ public static readonly Avalonia.StyledProperty<System.TimeOnly?> StartTimeProperty
+ public System.TimeOnly? DefaultEndTime { get; set; }
+ public AtomUI.Desktop.Controls.TimeRange? DefaultRange { get; set; }
+ public System.TimeOnly? DefaultStartTime { get; set; }
+ public System.TimeOnly? EndTime { get; set; }
+ public string? Format { get; set; }
+ public int HourIncrement { get; set; }
+ public bool IsAllowOvernight { get; set; }
- public bool IsChangeOnScroll { get; set; }
+ public bool IsConfirmationRequired { get; set; }
- public bool IsNeedConfirm { get; set; }
+ public bool IsScrollSelectionEnabled { get; set; }
+ public bool IsShowSeconds { get; set; }
+ public bool IsStrictStepEnabled { get; set; }
+ public System.TimeOnly? MaxTime { get; set; }
+ public System.TimeOnly? MinTime { get; set; }
+ public System.TimeOnly? PickerDisplayTime { get; set; }
- public System.TimeSpan? RangeEndDefaultTime { get; set; }
- public System.TimeSpan? RangeEndSelectedTime { get; set; }
- public System.TimeSpan? RangeStartDefaultTime { get; set; }
- public System.TimeSpan? RangeStartSelectedTime { get; set; }
+ public AtomUI.Desktop.Controls.TimeRange? SelectedRange { get; set; }
+ public System.TimeOnly? StartTime { get; set; }
+ public void ClearEndpoint(AtomUI.Desktop.Controls.RangeEndpoint? endpoint)
- protected override Avalonia.Controls.Control CreatePickerPresenter()
+ protected override sealed Avalonia.Controls.Control CreatePickerPresenter()
+ protected override bool HasValueToClear()
- protected override void NotifyFlyoutAboutToClose(bool selectedIsValid)
- protected override void NotifyPickerClosed()
- protected override void NotifyPickerOpened()
- protected override void NotifyPickerPresenterCleared(Avalonia.Controls.Control pickerPresenter)
- protected override void NotifyPickerPresenterCreated(Avalonia.Controls.Control pickerPresenter)
- protected override void NotifyRangeActivatedPartChanged()
+ protected override void OnActiveEndpointChanged(AtomUI.Desktop.Controls.RangeEndpoint endpoint)
- protected override void OnAttachedToLogicalTree(Avalonia.LogicalTree.LogicalTreeAttachmentEventArgs e)
- protected override void OnAttachedToVisualTree(Avalonia.VisualTreeAttachmentEventArgs e)
- protected override void OnDetachedFromVisualTree(Avalonia.VisualTreeAttachmentEventArgs e)
+ protected override void OnInitialized()
+ private protected override void OnInputTextChanged(AtomUI.Desktop.Controls.TextBox input, string text)
+ protected override void OnPickerClosing()
+ protected override void OnPickerOpening()
+ protected override void OnPickerPopupReady()
+ protected override void OnPickerPresenterReleasing(Avalonia.Controls.Control presenter)
+ public void ResetEndpoint(AtomUI.Desktop.Controls.RangeEndpoint? endpoint)
- protected void ResetRangeEndTimeValue()
- protected void ResetRangeStartTimeValue()
- protected override bool ShowClearButtonPredicate()
```

## `AtomUI.Desktop.Controls.RangeTimePickerToken`

```diff
- public double RangeMarginToAnchor { get; set; }
```

## `AtomUI.Desktop.Controls.Result`

```diff
- private protected override double HeaderLineHeightRatio { get; }
- private protected override double SubHeaderLineHeightRatio { get; }
```

## `AtomUI.Desktop.Controls.ScrollBar`

```diff
- [AtomUI.Theme.TokenOwnerTransparentAttribute] public class AtomUI.Desktop.Controls.ScrollBar : AtomUI.Controls.Commons.AbstractScrollBar
+ [AtomUI.Theme.SemanticPartAttribute("thumb", SelectorClass = "semantic-thumb", SelectorRoute = "/template/ .semantic-thumb", ContractType = typeof(AtomUI.Desktop.Controls.ScrollBarThumb), Cardinality = AtomUI.Theme.SemanticPartCardinality.Optional, Since = "6.4.0")] [AtomUI.Theme.SemanticPartAttribute("track", SelectorClass = "semantic-track", SelectorRoute = "/template/ .semantic-track", ContractType = typeof(Avalonia.Controls.Border), Cardinality = AtomUI.Theme.SemanticPartCardinality.Optional, Since = "6.4.0")] [AtomUI.Theme.TokenOwnerTransparentAttribute] public class AtomUI.Desktop.Controls.ScrollBar : AtomUI.Controls.Commons.AbstractScrollBar
- protected override void UpdateIsExpandedState()
```

## `AtomUI.Theme.Styling.ScrollBarThumbStyle`

```diff
+ public sealed class AtomUI.Theme.Styling.ScrollBarThumbStyle : Avalonia.Styling.Style
+ public ScrollBarThumbStyle()
```

## `AtomUI.Theme.Styling.ScrollBarTrackStyle`

```diff
+ public sealed class AtomUI.Theme.Styling.ScrollBarTrackStyle : Avalonia.Styling.Style
+ public ScrollBarTrackStyle()
```

## `AtomUI.Desktop.Controls.SearchEdit`

```diff
- [AtomUI.Theme.SemanticPartAttribute("button", SelectorClass = "semantic-button", SelectorRoute = "/template/ .semantic-scope-input-frame /template/ .semantic-button", ContractType = typeof(AtomUI.Desktop.Controls.Button), Since = "6.2.0", RuntimeCreated = true)] [AtomUI.Theme.SemanticPartAttribute("clear", SelectorClass = "semantic-clear", SelectorRoute = "/template/ .semantic-scope-input-frame /template/ .semantic-scope-suffix > .semantic-suffix > .semantic-clear", ContractType = typeof(Avalonia.Controls.Button), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("input", SelectorClass = "semantic-input", ContractType = typeof(Avalonia.Controls.Presenters.TextPresenter), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("prefix", SelectorClass = "semantic-prefix", SelectorRoute = "/template/ .semantic-scope-input-frame /template/ .semantic-scope-prefix > .semantic-prefix", ContractType = typeof(Avalonia.Controls.Presenters.ContentPresenter), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("suffix", SelectorClass = "semantic-suffix", SelectorRoute = "/template/ .semantic-scope-input-frame /template/ .semantic-scope-suffix > .semantic-suffix", ContractType = typeof(Avalonia.Controls.StackPanel), Since = "6.2.0")] public class AtomUI.Desktop.Controls.SearchEdit : AtomUI.Desktop.Controls.LineEdit
+ [AtomUI.Theme.SemanticPartAttribute("button", SelectorClass = "semantic-button", SelectorRoute = "/template/ .semantic-scope-input-frame /template/ .semantic-button", ContractType = typeof(AtomUI.Desktop.Controls.Button), Since = "6.2.0", CrossNestedOwners = true)] [AtomUI.Theme.SemanticPartAttribute("clear", SelectorClass = "semantic-clear", SelectorRoute = "/template/ .semantic-scope-input-frame /template/ .semantic-scope-suffix > .semantic-suffix > .semantic-clear", ContractType = typeof(Avalonia.Controls.Button), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("input", SelectorClass = "semantic-input", ContractType = typeof(Avalonia.Controls.Presenters.TextPresenter), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("prefix", SelectorClass = "semantic-prefix", SelectorRoute = "/template/ .semantic-scope-input-frame /template/ .semantic-scope-prefix > .semantic-prefix", ContractType = typeof(Avalonia.Controls.Presenters.ContentPresenter), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("suffix", SelectorClass = "semantic-suffix", SelectorRoute = "/template/ .semantic-scope-input-frame /template/ .semantic-scope-suffix > .semantic-suffix", ContractType = typeof(Avalonia.Controls.StackPanel), Since = "6.2.0")] public class AtomUI.Desktop.Controls.SearchEdit : AtomUI.Desktop.Controls.LineEdit
+ public static readonly Avalonia.StyledProperty<object?> SearchButtonContentProperty
+ public static readonly Avalonia.StyledProperty<Avalonia.Controls.Templates.IDataTemplate?> SearchButtonContentTemplateProperty
- public static readonly Avalonia.StyledProperty<string> SearchButtonTextProperty
+ public object? SearchButtonContent { get; set; }
+ public Avalonia.Controls.Templates.IDataTemplate? SearchButtonContentTemplate { get; set; }
- public object? SearchButtonText { get; set; }
```

## `AtomUI.Desktop.Controls.Localization.SearchEditLangResourceExtension`

```diff
+ public sealed class AtomUI.Desktop.Controls.Localization.SearchEditLangResourceExtension : AtomUI.Localization.LanguageResourceExtension<AtomUI.Desktop.Controls.Localization.SearchEditLangResourceKind>
+ public SearchEditLangResourceExtension()
+ public SearchEditLangResourceExtension(AtomUI.Desktop.Controls.Localization.SearchEditLangResourceKind kind)
```

## `AtomUI.Desktop.Controls.Localization.SearchEditLangResourceKind`

```diff
+ [AtomUI.Localization.LanguageCatalogAttribute] public enum AtomUI.Desktop.Controls.Localization.SearchEditLangResourceKind : int
+ Search = 0
+ public SearchEditLangResourceKind()
```

## `AtomUI.Desktop.Controls.Segmented`

```diff
- private protected override (Avalonia.Media.IBrush? Brush, Avalonia.Media.BoxShadows Shadows) ThumbPaint { get; }
- protected override void OnAttachedToVisualTree(Avalonia.VisualTreeAttachmentEventArgs e)
- protected override void OnDetachedFromVisualTree(Avalonia.VisualTreeAttachmentEventArgs e)
- protected override void OnPropertyChanged(Avalonia.AvaloniaPropertyChangedEventArgs change)
- protected override void PrepareContainerForItemOverride(Avalonia.Controls.Control container, object? item, int index)
+ protected override void PrepareSegmentedItem(AtomUI.Controls.Commons.AbstractSegmentedItem segmentedItem, object? item, int index)
```

## `AtomUI.Desktop.Controls.Select`

```diff
- [AtomUI.Theme.SemanticPartAttribute("clear", SelectorClass = "semantic-clear", SelectorRoute = ">> .semantic-scope-handle /template/ .semantic-clear", CrossNestedOwners = true, ContractType = typeof(Avalonia.Controls.Button), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("content", SelectorClass = "semantic-content", SelectorRoute = "/template/ .semantic-content", ContractType = typeof(Avalonia.Controls.Panel), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("input", SelectorClass = "semantic-input", SelectorRoute = "/template/ .semantic-content > .semantic-input", ContractType = typeof(AtomUI.Desktop.Controls.TextBox), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("item", SelectorClass = "semantic-item", SelectorRoute = ">> .semantic-scope-tags >> .semantic-item", CrossNestedOwners = true, ContractType = typeof(AtomUI.Desktop.Controls.Tag), Cardinality = AtomUI.Theme.SemanticPartCardinality.Multiple, RuntimeCreated = true, Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("itemContent", SelectorClass = "semantic-item-content", SelectorRoute = ">> .semantic-scope-tags >> .semantic-item /template/ .semantic-item-content", CrossNestedOwners = true, ContractType = typeof(AtomUI.Desktop.Controls.TextBlock), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("itemRemove", SelectorClass = "semantic-item-remove", SelectorRoute = ">> .semantic-scope-tags >> .semantic-item /template/ .semantic-item-remove", CrossNestedOwners = true, ContractType = typeof(AtomUI.Desktop.Controls.IconButton), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("placeholder", SelectorClass = "semantic-placeholder", SelectorRoute = "/template/ .semantic-content > .semantic-placeholder", ContractType = typeof(AtomUI.Desktop.Controls.TextBlock), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("popup.list", SelectorClass = "semantic-popup-list", SelectorRoute = "/template/ .semantic-popup-root >> .semantic-popup-list", CrossVisualRoot = true, ContractType = typeof(Avalonia.Controls.Control), RuntimeCreated = true, Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("popup.listItem", SelectorClass = "semantic-popup-list-item", SelectorRoute = "/template/ .semantic-popup-root >> .semantic-popup-list-item", CrossVisualRoot = true, ContractType = typeof(Avalonia.Controls.Primitives.TemplatedControl), Cardinality = AtomUI.Theme.SemanticPartCardinality.Multiple, RuntimeCreated = true, Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("popup.root", SelectorClass = "semantic-popup-root", SelectorRoute = "/template/ .semantic-popup-root", CrossVisualRoot = true, ContractType = typeof(Avalonia.Controls.Border), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("prefix", SelectorClass = "semantic-prefix", SelectorRoute = "/template/ .semantic-scope-input /template/ .semantic-scope-prefix > .semantic-prefix", ContractType = typeof(Avalonia.Controls.Presenters.ContentPresenter), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("suffix", SelectorClass = "semantic-suffix", SelectorRoute = "/template/ .semantic-scope-input /template/ .semantic-scope-suffix > .semantic-suffix", ContractType = typeof(Avalonia.Controls.StackPanel), Since = "6.2.0")] [Avalonia.Controls.Metadata.PseudoClassesAttribute({":dropdownopen"})] public class AtomUI.Desktop.Controls.Select : AtomUI.Desktop.Controls.AbstractSelect
+ [AtomUI.Theme.SemanticPartAttribute("clear", SelectorClass = "semantic-clear", SelectorRoute = ">> .semantic-scope-handle /template/ .semantic-clear", CrossNestedOwners = true, ContractType = typeof(Avalonia.Controls.Button), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("content", SelectorClass = "semantic-content", SelectorRoute = "/template/ .semantic-content", ContractType = typeof(Avalonia.Controls.Panel), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("input", SelectorClass = "semantic-input", SelectorRoute = "/template/ .semantic-content >> .semantic-input", ContractType = typeof(AtomUI.Desktop.Controls.TextBox), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("item", SelectorClass = "semantic-item", SelectorRoute = ">> .semantic-scope-tags >> .semantic-item", CrossNestedOwners = true, ContractType = typeof(AtomUI.Desktop.Controls.Tag), Cardinality = AtomUI.Theme.SemanticPartCardinality.Multiple, RuntimeCreated = true, Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("itemContent", SelectorClass = "semantic-item-content", SelectorRoute = ">> .semantic-scope-tags >> .semantic-item /template/ .semantic-item-content", CrossNestedOwners = true, ContractType = typeof(AtomUI.Desktop.Controls.TextBlock), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("itemRemove", SelectorClass = "semantic-item-remove", SelectorRoute = ">> .semantic-scope-tags >> .semantic-item /template/ .semantic-item-remove", CrossNestedOwners = true, ContractType = typeof(AtomUI.Desktop.Controls.IconButton), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("placeholder", SelectorClass = "semantic-placeholder", SelectorRoute = "/template/ .semantic-content > .semantic-placeholder", ContractType = typeof(AtomUI.Desktop.Controls.TextBlock), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("popup.list", SelectorClass = "semantic-popup-list", SelectorRoute = "/template/ .semantic-popup-root >> .semantic-popup-list", CrossVisualRoot = true, ContractType = typeof(Avalonia.Controls.Control), RuntimeCreated = true, Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("popup.listItem", SelectorClass = "semantic-popup-list-item", SelectorRoute = "/template/ .semantic-popup-root >> .semantic-popup-list-item", CrossVisualRoot = true, ContractType = typeof(Avalonia.Controls.Primitives.TemplatedControl), Cardinality = AtomUI.Theme.SemanticPartCardinality.Multiple, RuntimeCreated = true, Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("popup.root", SelectorClass = "semantic-popup-root", SelectorRoute = "/template/ .semantic-popup-root", CrossVisualRoot = true, ContractType = typeof(Avalonia.Controls.Border), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("prefix", SelectorClass = "semantic-prefix", SelectorRoute = "/template/ .semantic-scope-input /template/ .semantic-scope-prefix > .semantic-prefix", ContractType = typeof(Avalonia.Controls.Presenters.ContentPresenter), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("suffix", SelectorClass = "semantic-suffix", SelectorRoute = "/template/ .semantic-scope-input /template/ .semantic-scope-suffix > .semantic-suffix", ContractType = typeof(Avalonia.Controls.StackPanel), Since = "6.2.0")] [Avalonia.Controls.Metadata.PseudoClassesAttribute({":dropdownopen"})] public class AtomUI.Desktop.Controls.Select : AtomUI.Desktop.Controls.AbstractSelect
- public static readonly Avalonia.StyledProperty<System.TimeSpan> AsyncLoadTimeoutProperty
- public static readonly Avalonia.StyledProperty<bool> AutoScrollToSelectedOptionsProperty
+ public static readonly Avalonia.StyledProperty<bool> IsAutoScrollToSelectedOptionsProperty
+ public static readonly Avalonia.StyledProperty<bool> IsSearchClearedOnSelectProperty
+ public static readonly Avalonia.StyledProperty<bool> IsSearchEnabledProperty
+ public static readonly Avalonia.StyledProperty<AtomUI.Desktop.Controls.SelectOptionsProvider?> OptionsProviderProperty
+ public static readonly Avalonia.StyledProperty<System.TimeSpan> QueryDelayProperty
+ public static readonly Avalonia.StyledProperty<System.TimeSpan> QueryTimeoutProperty
- public System.TimeSpan AsyncLoadTimeout { get; set; }
- public bool AutoScrollToSelectedOptions { get; set; }
+ public bool IsAutoScrollToSelectedOptions { get; set; }
+ public bool IsSearchClearedOnSelect { get; set; }
+ public bool IsSearchEnabled { get; set; }
+ public AtomUI.Desktop.Controls.SelectOptionsProvider? OptionsProvider { get; set; }
+ public System.TimeSpan QueryDelay { get; set; }
+ public System.TimeSpan QueryTimeout { get; set; }
+ public event System.EventHandler<AtomUI.Desktop.Controls.SelectPopulatedEventArgs>? Populated
+ public event System.EventHandler<AtomUI.Desktop.Controls.SelectPopulatingEventArgs>? Populating
```

## `AtomUI.Desktop.Controls.SelectableTextBlock`

```diff
- public class AtomUI.Desktop.Controls.SelectableTextBlock : AtomUI.Desktop.Controls.TextBlock
+ public class AtomUI.Desktop.Controls.SelectableTextBlock : Avalonia.Controls.SelectableTextBlock, AtomUI.Controls.IFormItemAware
- public static readonly Avalonia.DirectProperty<AtomUI.Desktop.Controls.SelectableTextBlock, bool> CanCopyProperty
- public static readonly Avalonia.Interactivity.RoutedEvent<Avalonia.Interactivity.RoutedEventArgs> CopyingToClipboardEvent
+ public static readonly Avalonia.DirectProperty<AtomUI.Desktop.Controls.SelectableTextBlock, bool> IsTextSelectedProperty
- public static readonly Avalonia.DirectProperty<AtomUI.Desktop.Controls.SelectableTextBlock, string> SelectedTextProperty
- public static readonly Avalonia.StyledProperty<Avalonia.Media.IBrush?> SelectionBrushProperty
- public static readonly Avalonia.StyledProperty<int> SelectionEndProperty
- public static readonly Avalonia.StyledProperty<Avalonia.Media.IBrush?> SelectionForegroundBrushProperty
+ public static readonly Avalonia.DirectProperty<AtomUI.Desktop.Controls.SelectableTextBlock, int> SelectionLengthProperty
- public static readonly Avalonia.StyledProperty<int> SelectionStartProperty
- public bool CanCopy { get; private set; }
+ public bool IsTextSelected { get; }
- public string SelectedText { get; }
- public Avalonia.Media.IBrush? SelectionBrush { get; set; }
- public int SelectionEnd { get; set; }
- public Avalonia.Media.IBrush? SelectionForegroundBrush { get; set; }
+ public int SelectionLength { get; }
- public int SelectionStart { get; set; }
+ private event System.EventHandler? AtomUI.Controls.IFormItemAware.ValueChanged
- public event System.EventHandler<Avalonia.Interactivity.RoutedEventArgs>? CopyingToClipboard
+ private void AtomUI.Controls.IFormItemAware.ClearFormValue()
+ private object? AtomUI.Controls.IFormItemAware.GetFormValue()
+ private void AtomUI.Controls.IFormItemAware.NotifyValidateStatus(AtomUI.Controls.FormValidateStatus status)
+ private void AtomUI.Controls.IFormItemAware.SetFormValue(object? value)
- public void ClearSelection()
- [System.Runtime.CompilerServices.AsyncStateMachineAttribute(typeof(AtomUI.Desktop.Controls.SelectableTextBlock.<CopyAsync>d__30))] public System.Threading.Tasks.Task CopyAsync()
+ [System.Runtime.CompilerServices.AsyncStateMachineAttribute(typeof(AtomUI.Desktop.Controls.SelectableTextBlock.<CopyAsync>d__10))] public System.Threading.Tasks.Task<bool> CopyAsync()
- protected override void OnGotFocus(Avalonia.Input.FocusChangedEventArgs e)
- protected override void OnKeyDown(Avalonia.Input.KeyEventArgs e)
- protected override void OnLostFocus(Avalonia.Input.FocusChangedEventArgs e)
- protected override void OnPointerMoved(Avalonia.Input.PointerEventArgs e)
- protected override void OnPointerPressed(Avalonia.Input.PointerPressedEventArgs e)
- protected override void OnPointerReleased(Avalonia.Input.PointerReleasedEventArgs e)
- protected override void RenderTextLayout(Avalonia.Media.DrawingContext context, Avalonia.Point origin)
+ public void Select(int start, int length)
+ public void Select(System.Range range)
- public void SelectAll()
```

## `AtomUI.Desktop.Controls.SelectionAccess`

```diff
+ public enum AtomUI.Desktop.Controls.SelectionAccess : int
+ Full = 0
+ None = 2
+ ProgrammaticOnly = 1
+ public SelectionAccess()
```

## `AtomUI.Desktop.Controls.SelectOptionsLoadedEventArgs`

```diff
+ public object? FilterValue { get; }
- public SelectOptionsLoadedEventArgs(object? context, AtomUI.Desktop.Controls.SelectOptionsLoadResult? result)
+ public SelectOptionsLoadedEventArgs(object? context, AtomUI.Desktop.Controls.SelectOptionsLoadResult? result, object? filterValue = null)
```

## `AtomUI.Desktop.Controls.SelectOptionsProvider`

```diff
+ public delegate System.Threading.Tasks.Task<System.Collections.Generic.IReadOnlyList<AtomUI.Desktop.Controls.ISelectOption>> AtomUI.Desktop.Controls.SelectOptionsProvider(object? filterValue, System.Threading.CancellationToken cancellationToken)
+ public SelectOptionsProvider(object @object, nint method)
+ public virtual System.IAsyncResult BeginInvoke(object? filterValue, System.Threading.CancellationToken cancellationToken, System.AsyncCallback callback, object @object)
+ public virtual System.Threading.Tasks.Task<System.Collections.Generic.IReadOnlyList<AtomUI.Desktop.Controls.ISelectOption>> EndInvoke(System.IAsyncResult result)
+ public virtual System.Threading.Tasks.Task<System.Collections.Generic.IReadOnlyList<AtomUI.Desktop.Controls.ISelectOption>> Invoke(object? filterValue, System.Threading.CancellationToken cancellationToken)
```

## `AtomUI.Desktop.Controls.SelectPopulatedEventArgs`

```diff
+ public sealed class AtomUI.Desktop.Controls.SelectPopulatedEventArgs : System.EventArgs
+ public object? FilterValue { get; }
+ public System.Collections.Generic.IReadOnlyList<AtomUI.Desktop.Controls.ISelectOption> Options { get; }
```

## `AtomUI.Desktop.Controls.SelectPopulatingEventArgs`

```diff
+ public sealed class AtomUI.Desktop.Controls.SelectPopulatingEventArgs : System.EventArgs
+ public System.Threading.CancellationToken CancellationToken { get; }
+ public object? FilterValue { get; }
+ public void SetOptions(System.Collections.Generic.IEnumerable<AtomUI.Desktop.Controls.ISelectOption> options)
+ public void SetOptions<TOptions>(System.Threading.Tasks.Task<TOptions> options) where TOptions : System.Collections.Generic.IEnumerable<AtomUI.Desktop.Controls.ISelectOption>
```

## `AtomUI.Desktop.Controls.Separator`

```diff
- private protected override AtomUI.Theme.Resources.OwnerTokenSet CreateSeparatorLayoutTokenSet(System.Action changed)
```

## `AtomUI.Desktop.Controls.ShowMentionCandidateRequestEventArgs`

```diff
- public class AtomUI.Desktop.Controls.ShowMentionCandidateRequestEventArgs : System.EventArgs
- public string? Predicate { get; }
- public Avalonia.Rect TriggerBounds { get; }
- public string TriggerChar { get; }
- public ShowMentionCandidateRequestEventArgs(Avalonia.Rect triggerBounds, string? predicate, string triggerChar)
```

## `AtomUI.Desktop.Controls.SideNav`

```diff
+ protected override Avalonia.Automation.Peers.AutomationPeer OnCreateAutomationPeer()
```

## `AtomUI.Desktop.Controls.SimplePagination`

```diff
- protected override void NotifyPageConditionChanged(int currentPage, int pageCount, int pageSize, long total)
+ protected override void OnPageStateChanged()
```

## `AtomUI.Desktop.Controls.Skeleton`

```diff
+ public static readonly Avalonia.AttachedProperty<bool> IsShimmerBlockProperty
+ public static bool GetIsShimmerBlock(Avalonia.Controls.Border border)
+ public static void SetIsShimmerBlock(Avalonia.Controls.Border border, bool value)
```

## `AtomUI.Desktop.Controls.SkeletonAvatar`

```diff
- protected override void OnApplyTemplate(Avalonia.Controls.Primitives.TemplateAppliedEventArgs e)
```

## `AtomUI.Desktop.Controls.SkeletonButton`

```diff
+ private protected override double NaturalWidth { get; }
```

## `AtomUI.Desktop.Controls.SkeletonElement`

```diff
+ private protected virtual double NaturalWidth { get; }
+ protected override Avalonia.Size MeasureOverride(Avalonia.Size availableSize)
- protected override void OnPropertyChanged(Avalonia.AvaloniaPropertyChangedEventArgs change)
+ private protected void SetNaturalWidth(double width)
- private protected void SetTemplateMinWidth(double minWidth)
- private protected void SetTemplateWidth(double width)
```

## `AtomUI.Desktop.Controls.SkeletonInput`

```diff
+ private protected override double NaturalWidth { get; }
```

## `AtomUI.Desktop.Controls.SkeletonToken`

```diff
- [AtomUI.Theme.DesignTokens.ReservedTokenAttribute("antd 400% background-position shimmer keyframes. The Desktop theme draws the shimmer from GradientFromColor / GradientToColor (ShimmerFromColor / ShimmerToColor) and does not read these brushes.")] public Avalonia.Media.IBrush? LoadingBackgroundEnd { get; set; }
+ [AtomUI.Theme.DesignTokens.ReservedTokenAttribute("Gradient keyframe for custom skeleton templates.")] public Avalonia.Media.IBrush? LoadingBackgroundEnd { get; set; }
- [AtomUI.Theme.DesignTokens.ReservedTokenAttribute("antd 400% background-position shimmer keyframes. The Desktop theme draws the shimmer from GradientFromColor / GradientToColor (ShimmerFromColor / ShimmerToColor) and does not read these brushes.")] public Avalonia.Media.IBrush? LoadingBackgroundMiddle { get; set; }
+ [AtomUI.Theme.DesignTokens.ReservedTokenAttribute("Gradient keyframe for custom skeleton templates.")] public Avalonia.Media.IBrush? LoadingBackgroundMiddle { get; set; }
- [AtomUI.Theme.DesignTokens.ReservedTokenAttribute("antd 400% background-position shimmer keyframes. The Desktop theme draws the shimmer from GradientFromColor / GradientToColor (ShimmerFromColor / ShimmerToColor) and does not read these brushes.")] public Avalonia.Media.IBrush? LoadingBackgroundStart { get; set; }
+ [AtomUI.Theme.DesignTokens.ReservedTokenAttribute("Gradient keyframe for custom skeleton templates.")] public Avalonia.Media.IBrush? LoadingBackgroundStart { get; set; }
```
