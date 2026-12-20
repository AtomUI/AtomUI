# `AtomUI.Desktop.Controls.dll` · API · BindableTreeItemNode – CollapseItem

[API index · 变更索引](overview.md)

`-` 6.3.5 · `+` 6.4.0-preview.1 · `net8.0` · `net10.0` · `net11.0`

## `AtomUI.Desktop.Controls.BindableTreeItemNode`

```diff
+ private void AtomUI.Desktop.Controls.ITreeItemNode.SetParentNode(AtomUI.Desktop.Controls.ITreeItemNode? parentNode)
- public void UpdateParentNode(AtomUI.Desktop.Controls.ITreeItemNode? parentNode)
```

## `AtomUI.Desktop.Controls.BorderBeam`

```diff
- public static readonly Avalonia.StyledProperty<Avalonia.Thickness> BorderThicknessProperty
- public static readonly Avalonia.StyledProperty<Avalonia.CornerRadius> CornerRadiusProperty
- public Avalonia.Thickness BorderThickness { get; set; }
- public Avalonia.CornerRadius CornerRadius { get; set; }
+ protected override void OnAttachedToLogicalTree(Avalonia.LogicalTree.LogicalTreeAttachmentEventArgs e)
+ protected override void OnDetachedFromLogicalTree(Avalonia.LogicalTree.LogicalTreeAttachmentEventArgs e)
```

## `AtomUI.Desktop.Controls.BorderBeamColorStop`

```diff
- public class AtomUI.Desktop.Controls.BorderBeamColorStop : Avalonia.AvaloniaObject
+ [AtomUI.Controls.GenerateScopedResourceHostAttribute(UseExplicitInterfaceImplementation = true)] public class AtomUI.Desktop.Controls.BorderBeamColorStop : Avalonia.AvaloniaObject, Avalonia.Controls.IResourceHost, Avalonia.Controls.IResourceNode, Avalonia.Styling.IThemeVariantHost
+ private bool Avalonia.Controls.IResourceNode.HasResources { get; }
+ private Avalonia.Styling.ThemeVariant Avalonia.Styling.IThemeVariantHost.ActualThemeVariant { get; }
+ private event System.EventHandler<Avalonia.Controls.ResourcesChangedEventArgs>? Avalonia.Controls.IResourceHost.ResourcesChanged
+ private event System.EventHandler? Avalonia.Styling.IThemeVariantHost.ActualThemeVariantChanged
+ private void Avalonia.Controls.IResourceHost.NotifyHostedResourcesChanged(Avalonia.Controls.ResourcesChangedEventArgs e)
+ private bool Avalonia.Controls.IResourceNode.TryGetResource(object key, Avalonia.Styling.ThemeVariant? theme, out object? value)
```

## `AtomUI.Desktop.Controls.Breadcrumb`

```diff
- protected override void ContainerForItemPreparedOverride(Avalonia.Controls.Control container, object? item, int index)
- protected override void ContainerIndexChangedOverride(Avalonia.Controls.Control container, int oldIndex, int newIndex)
- protected override void OnApplyTemplate(Avalonia.Controls.Primitives.TemplateAppliedEventArgs e)
- protected override void OnAttachedToVisualTree(Avalonia.VisualTreeAttachmentEventArgs e)
- protected override void OnDetachedFromVisualTree(Avalonia.VisualTreeAttachmentEventArgs e)
```

## `AtomUI.Desktop.Controls.Button`

```diff
- [AtomUI.Theme.SemanticPartAttribute("content", SelectorClass = "semantic-content", ContractType = typeof(Avalonia.Controls.Presenters.ContentPresenter), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("icon", SelectorClass = "semantic-icon", ContractType = typeof(Avalonia.Controls.Control), Cardinality = AtomUI.Theme.SemanticPartCardinality.Multiple, Since = "6.2.0")] [Avalonia.Controls.Metadata.PseudoClassesAttribute({":default", ":dashed", ":primary", ":link", ":text"})] public class AtomUI.Desktop.Controls.Button : AtomUI.Controls.AbstractButton, AtomUI.Controls.ICustomizableSizeTypeAware, AtomUI.Controls.IFormItemAware, AtomUI.Controls.IInteractionEffectAwareControl, AtomUI.Controls.IMotionAwareControl, AtomUI.Controls.Primitives.IFocusOutlineShapeProvider, AtomUI.Desktop.Controls.ICompactSpaceAware
+ [AtomUI.Theme.SemanticPartAttribute("content", SelectorClass = "semantic-content", ContractType = typeof(Avalonia.Controls.Presenters.ContentPresenter), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("icon", SelectorClass = "semantic-icon", ContractType = typeof(Avalonia.Controls.Control), Cardinality = AtomUI.Theme.SemanticPartCardinality.Multiple, Since = "6.2.0")] [Avalonia.Controls.Metadata.PseudoClassesAttribute({":custom-loading-icon", ":default", ":dashed", ":primary", ":link", ":text"})] public class AtomUI.Desktop.Controls.Button : AtomUI.Controls.AbstractButton, AtomUI.Controls.ICustomizableSizeTypeAware, AtomUI.Controls.IFormItemAware, AtomUI.Controls.IInteractionEffectAwareControl, AtomUI.Controls.IMotionAwareControl, AtomUI.Controls.Primitives.IFocusOutlineShapeProvider, AtomUI.Desktop.Controls.ICompactSpaceAware
- public static readonly Avalonia.DirectProperty<AtomUI.Desktop.Controls.Button, bool> EffectiveIconVisibleProperty
+ public static readonly Avalonia.DirectProperty<AtomUI.Desktop.Controls.Button, bool> IsEffectiveIconVisibleProperty
+ public static readonly Avalonia.StyledProperty<bool> IsIconVisibleProperty
- public static readonly Avalonia.StyledProperty<bool> IsInteractionEffectEnabledProperty
+ public static readonly Avalonia.StyledProperty<bool> IsVisualFeedbackEnabledProperty
+ public static readonly Avalonia.StyledProperty<Avalonia.Controls.PathIcon?> LoadingIconProperty
- public bool EffectiveIconVisible { get; private set; }
+ public bool IsEffectiveIconVisible { get; private set; }
+ public bool IsIconVisible { get; set; }
- public bool IsInteractionEffectEnabled { get; set; }
+ public bool IsVisualFeedbackEnabled { get; set; }
+ public Avalonia.Controls.PathIcon? LoadingIcon { get; set; }
```

## `AtomUI.Desktop.Controls.ButtonSpinner`

```diff
- [AtomUI.Theme.SemanticPartAttribute("actions", SelectorClass = "semantic-actions", SelectorRoute = "/template/ .semantic-scope-frame >> .semantic-actions", ContractType = typeof(Avalonia.Controls.Primitives.TemplatedControl), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("content", SelectorClass = "semantic-content", SelectorRoute = "/template/ .semantic-scope-frame /template/ .semantic-content", ContractType = typeof(Avalonia.Controls.Presenters.ContentPresenter), CrossNestedOwners = true, Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("decreaseButton", SelectorClass = "semantic-decrease-button", SelectorRoute = ">> .semantic-actions /template/ .semantic-decrease-button", ContractType = typeof(AtomUI.Desktop.Controls.IconButton), CrossNestedOwners = true, Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("increaseButton", SelectorClass = "semantic-increase-button", SelectorRoute = ">> .semantic-actions /template/ .semantic-increase-button", ContractType = typeof(AtomUI.Desktop.Controls.IconButton), CrossNestedOwners = true, Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("innerLeftContent", SelectorClass = "semantic-inner-left-content", SelectorRoute = "/template/ .semantic-scope-frame /template/ .semantic-inner-left-content", ContractType = typeof(Avalonia.Controls.Presenters.ContentPresenter), CrossNestedOwners = true, Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("innerRightContent", SelectorClass = "semantic-inner-right-content", SelectorRoute = "/template/ .semantic-scope-frame /template/ .semantic-inner-right-content", ContractType = typeof(Avalonia.Controls.Presenters.ContentPresenter), CrossNestedOwners = true, Since = "6.2.0")] [Avalonia.Controls.Metadata.PseudoClassesAttribute({":left", ":right"})] public class AtomUI.Desktop.Controls.ButtonSpinner : Avalonia.Controls.Spinner, AtomUI.Controls.ICustomizableSizeTypeAware, AtomUI.Controls.IInputControlStatusAware, AtomUI.Controls.IInputControlStyleVariantAware, AtomUI.Controls.IMotionAwareControl, AtomUI.Desktop.Controls.ICompactSpaceAware
+ [AtomUI.Theme.SemanticPartAttribute("actions", SelectorClass = "semantic-actions", SelectorRoute = "/template/ .semantic-scope-frame >> .semantic-actions", ContractType = typeof(Avalonia.Controls.Primitives.TemplatedControl), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("content", SelectorClass = "semantic-content", SelectorRoute = "/template/ .semantic-scope-frame /template/ .semantic-content", ContractType = typeof(Avalonia.Controls.Presenters.ContentPresenter), CrossNestedOwners = true, Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("decreaseButton", SelectorClass = "semantic-decrease-button", SelectorRoute = ">> .semantic-actions /template/ .semantic-decrease-button", ContractType = typeof(AtomUI.Desktop.Controls.IconButton), CrossNestedOwners = true, Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("increaseButton", SelectorClass = "semantic-increase-button", SelectorRoute = ">> .semantic-actions /template/ .semantic-increase-button", ContractType = typeof(AtomUI.Desktop.Controls.IconButton), CrossNestedOwners = true, Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("innerLeftContent", SelectorClass = "semantic-inner-left-content", SelectorRoute = "/template/ .semantic-scope-frame /template/ .semantic-inner-left-content", ContractType = typeof(Avalonia.Controls.Presenters.ContentPresenter), CrossNestedOwners = true, Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("innerRightContent", SelectorClass = "semantic-inner-right-content", SelectorRoute = "/template/ .semantic-scope-frame /template/ .semantic-inner-right-content", ContractType = typeof(Avalonia.Controls.Presenters.ContentPresenter), CrossNestedOwners = true, Since = "6.2.0")] [Avalonia.Controls.Metadata.PseudoClassesAttribute({":left", ":right"})] public class AtomUI.Desktop.Controls.ButtonSpinner : Avalonia.Controls.Spinner, AtomUI.Controls.ICustomizableSizeTypeAware, AtomUI.Controls.IInputAffixes, AtomUI.Controls.IInputControlStatusAware, AtomUI.Controls.IInputControlStyleVariantAware, AtomUI.Controls.IMotionAwareControl, AtomUI.Desktop.Controls.ICompactSpaceAware
+ public static readonly Avalonia.StyledProperty<string?> DecreaseAutomationNameProperty
+ public static readonly Avalonia.StyledProperty<string?> IncreaseAutomationNameProperty
- public static readonly Avalonia.StyledProperty<double> SpinnerHandleWidthProperty
+ public static readonly Avalonia.StyledProperty<double?> SpinnerHandleWidthProperty
+ public string? DecreaseAutomationName { get; set; }
+ public string? IncreaseAutomationName { get; set; }
- public double SpinnerHandleWidth { get; set; }
+ public double? SpinnerHandleWidth { get; set; }
```

## `AtomUI.Desktop.Controls.Localization.ButtonSpinnerLangResourceExtension`

```diff
+ public sealed class AtomUI.Desktop.Controls.Localization.ButtonSpinnerLangResourceExtension : AtomUI.Localization.LanguageResourceExtension<AtomUI.Desktop.Controls.Localization.ButtonSpinnerLangResourceKind>
+ public ButtonSpinnerLangResourceExtension()
+ public ButtonSpinnerLangResourceExtension(AtomUI.Desktop.Controls.Localization.ButtonSpinnerLangResourceKind kind)
```

## `AtomUI.Desktop.Controls.Localization.ButtonSpinnerLangResourceKind`

```diff
+ [AtomUI.Localization.LanguageCatalogAttribute] public enum AtomUI.Desktop.Controls.Localization.ButtonSpinnerLangResourceKind : int
+ Decrease = 1
+ Increase = 0
+ public ButtonSpinnerLangResourceKind()
```

## `AtomUI.Desktop.Controls.Themes.ButtonTheme`

```diff
- public static readonly AtomUI.Controls.Converters.ButtonIconVisibleConverter IconVisibleConverter
```

## `AtomUI.Desktop.Controls.Calendar`

```diff
- public static readonly Avalonia.StyledProperty<bool> FullscreenProperty
+ public static readonly Avalonia.StyledProperty<bool> IsWeekNumberColumnVisibleProperty
+ public static readonly Avalonia.StyledProperty<AtomUI.Desktop.Controls.DateViewerPresentation> PresentationProperty
- public static readonly Avalonia.StyledProperty<bool> ShowWeekProperty
- public bool Fullscreen { get; set; }
+ public bool IsWeekNumberColumnVisible { get; set; }
+ public AtomUI.Desktop.Controls.DateViewerPresentation Presentation { get; set; }
+ private protected AtomUI.Desktop.Controls.Internal.Calendar.ICalendarPresentationAdapter PresentationAdapter { get; init; }
- public bool ShowWeek { get; set; }
+ private protected void RefreshPresentation()
```

## `AtomUI.Desktop.Controls.Primitives.CandidateEventArgs`

```diff
+ public class AtomUI.Desktop.Controls.Primitives.CandidateEventArgs : Avalonia.Interactivity.RoutedEventArgs
+ public object? Item { get; }
+ public int SourceIndex { get; }
+ public CandidateEventArgs(Avalonia.Interactivity.RoutedEvent<AtomUI.Desktop.Controls.Primitives.CandidateEventArgs> routedEvent, object? item, int sourceIndex)
```

## `AtomUI.Desktop.Controls.Primitives.CandidateList`

```diff
+ public static readonly Avalonia.DirectProperty<AtomUI.Desktop.Controls.Primitives.CandidateList, int> ActiveIndexProperty
+ public static readonly Avalonia.DirectProperty<AtomUI.Desktop.Controls.Primitives.CandidateList, object?> ActiveItemProperty
- public static readonly Avalonia.Interactivity.RoutedEvent<Avalonia.Interactivity.RoutedEventArgs> CancelEvent
+ public static readonly Avalonia.Interactivity.RoutedEvent<AtomUI.Desktop.Controls.Primitives.CandidateEventArgs> CanceledEvent
- public static readonly Avalonia.DirectProperty<AtomUI.Desktop.Controls.Primitives.CandidateList, int> CandidateSelectedIndexProperty
- public static readonly Avalonia.DirectProperty<AtomUI.Desktop.Controls.Primitives.CandidateList, object?> CandidateSelectedItemProperty
- public static readonly Avalonia.Interactivity.RoutedEvent<Avalonia.Interactivity.RoutedEventArgs> CommitEvent
+ public static readonly Avalonia.Interactivity.RoutedEvent<AtomUI.Desktop.Controls.Primitives.CandidateEventArgs> CommittedEvent
+ public static readonly Avalonia.StyledProperty<bool> IsArrowKeyNavigationEnabledProperty
- public static readonly Avalonia.StyledProperty<bool> IsCandidateItemNavigationEnabledProperty
+ public int ActiveIndex { get; set; }
+ public object? ActiveItem { get; set; }
- public int CandidateSelectedIndex { get; set; }
- public object? CandidateSelectedItem { get; set; }
+ public bool IsArrowKeyNavigationEnabled { get; set; }
- public bool IsCandidateItemNavigationEnabled { get; set; }
- public event System.EventHandler<Avalonia.Interactivity.RoutedEventArgs>? Cancel
+ public event System.EventHandler<AtomUI.Desktop.Controls.Primitives.CandidateEventArgs>? Canceled
- public event System.EventHandler<Avalonia.Interactivity.RoutedEventArgs>? Commit
+ public event System.EventHandler<AtomUI.Desktop.Controls.Primitives.CandidateEventArgs>? Committed
- public void HandleKeyDown(Avalonia.Input.KeyEventArgs e)
+ protected virtual void MoveToNextCandidate()
+ protected virtual void MoveToPreviousCandidate()
- protected virtual void NotifyCancel()
- protected virtual void NotifyCommit()
+ protected virtual void OnCanceled(AtomUI.Desktop.Controls.Primitives.CandidateEventArgs e)
+ protected virtual void OnCommitted(AtomUI.Desktop.Controls.Primitives.CandidateEventArgs e)
+ private protected override void OnFilterRefreshed()
+ public void ProcessKeyDown(Avalonia.Input.KeyEventArgs e)
- protected virtual void SelectNextCandidateItem()
- protected virtual void SelectPreviousCandidateItem()
+ public bool TrySetActiveIndex(int index)
+ public bool TrySetActiveItem(object item)
- public bool TrySetCandidateItemSelected(int index)
- public bool TrySetCandidateItemSelected(object item)
```

## `AtomUI.Desktop.Controls.Primitives.CandidateListItem`

```diff
+ public static readonly Avalonia.StyledProperty<bool> IsActiveCandidateProperty
- public static readonly Avalonia.StyledProperty<bool> IsCandidateSelectedProperty
+ public bool IsActiveCandidate { get; set; }
- public bool IsCandidateSelected { get; set; }
+ protected override void OnPropertyChanged(Avalonia.AvaloniaPropertyChangedEventArgs change)
```

## `AtomUI.Desktop.Controls.Card`

```diff
- protected override void OnActionsChanged(System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
- protected override void OnApplyTemplate(Avalonia.Controls.Primitives.TemplateAppliedEventArgs e)
- protected override void OnAttachedToVisualTree(Avalonia.VisualTreeAttachmentEventArgs e)
```

## `AtomUI.Desktop.Controls.CardTabsContent`

```diff
- protected override void OnApplyTemplate(Avalonia.Controls.Primitives.TemplateAppliedEventArgs e)
+ protected override void OnPropertyChanged(Avalonia.AvaloniaPropertyChangedEventArgs change)
```

## `AtomUI.Desktop.Controls.Carousel`

```diff
- public class AtomUI.Desktop.Controls.Carousel : AtomUI.Controls.Commons.AbstractCarousel
+ [AtomUI.Theme.SemanticPartAttribute("nextButton", SelectorClass = "semantic-next-button", ContractType = typeof(AtomUI.Desktop.Controls.CarouselNavButton), Since = "6.4.0")] [AtomUI.Theme.SemanticPartAttribute("pagination", SelectorClass = "semantic-pagination", ContractType = typeof(Avalonia.Controls.LayoutTransformControl), Since = "6.4.0")] [AtomUI.Theme.SemanticPartAttribute("previousButton", SelectorClass = "semantic-previous-button", ContractType = typeof(AtomUI.Desktop.Controls.CarouselNavButton), Since = "6.4.0")] [AtomUI.Theme.SemanticPartAttribute("viewport", SelectorClass = "semantic-viewport", ContractType = typeof(Avalonia.Controls.Border), Since = "6.4.0")] public class AtomUI.Desktop.Controls.Carousel : AtomUI.Controls.Commons.AbstractCarousel
- public static readonly Avalonia.StyledProperty<System.TimeSpan> AutoPlaySpeedProperty
- public static readonly Avalonia.StyledProperty<bool> IsAutoPlayProperty
- public static readonly Avalonia.StyledProperty<bool> IsInfiniteProperty
- public static readonly Avalonia.StyledProperty<bool> IsMotionEnabledProperty
+ public static readonly Avalonia.DirectProperty<AtomUI.Desktop.Controls.Carousel, bool> IsNextButtonVisibleProperty
+ public static readonly Avalonia.DirectProperty<AtomUI.Desktop.Controls.Carousel, bool> IsPreviousButtonVisibleProperty
- public static readonly Avalonia.StyledProperty<bool> IsSwipeEnabledProperty
+ public static readonly Avalonia.StyledProperty<Avalonia.Animation.IPageTransition?> PageTransitionOverrideProperty
- public System.TimeSpan AutoPlaySpeed { get; set; }
- public bool IsAutoPlay { get; set; }
- public bool IsInfinite { get; set; }
- public bool IsMotionEnabled { get; set; }
+ public bool IsNextButtonVisible { get; }
+ public bool IsPreviousButtonVisible { get; }
- public bool IsSwipeEnabled { get; set; }
- public Avalonia.Animation.IPageTransition? PageTransition { get; set; }
+ public Avalonia.Animation.IPageTransition? PageTransitionOverride { get; set; }
- protected override Avalonia.Size ArrangeOverride(Avalonia.Size finalSize)
+ protected override bool NeedsContainerOverride(object? item, int index, out object? recycleKey)
- public void Next()
+ protected override void OnKeyDown(Avalonia.Input.KeyEventArgs e)
- public void Previous()
```

## `AtomUI.Theme.Styling.CarouselNextButtonStyle`

```diff
+ public sealed class AtomUI.Theme.Styling.CarouselNextButtonStyle : Avalonia.Styling.Style
+ public CarouselNextButtonStyle()
```

## `AtomUI.Theme.Styling.CarouselPaginationStyle`

```diff
+ public sealed class AtomUI.Theme.Styling.CarouselPaginationStyle : Avalonia.Styling.Style
+ public CarouselPaginationStyle()
```

## `AtomUI.Theme.Styling.CarouselPreviousButtonStyle`

```diff
+ public sealed class AtomUI.Theme.Styling.CarouselPreviousButtonStyle : Avalonia.Styling.Style
+ public CarouselPreviousButtonStyle()
```

## `AtomUI.Theme.Styling.CarouselViewportStyle`

```diff
+ public sealed class AtomUI.Theme.Styling.CarouselViewportStyle : Avalonia.Styling.Style
+ public CarouselViewportStyle()
```

## `AtomUI.Desktop.Controls.Cascader`

```diff
- [AtomUI.Theme.SemanticPartAttribute("clear", SelectorClass = "semantic-clear", SelectorRoute = ">> .semantic-scope-handle /template/ .semantic-clear", CrossNestedOwners = true, ContractType = typeof(Avalonia.Controls.Button), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("content", SelectorClass = "semantic-content", ContractType = typeof(Avalonia.Controls.Panel), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("input", SelectorClass = "semantic-input", SelectorRoute = "/template/ .semantic-content > .semantic-input", ContractType = typeof(AtomUI.Desktop.Controls.TextBox), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("item", SelectorClass = "semantic-item", SelectorRoute = ">> .semantic-scope-tags >> .semantic-item", CrossNestedOwners = true, ContractType = typeof(AtomUI.Desktop.Controls.Tag), Cardinality = AtomUI.Theme.SemanticPartCardinality.Multiple, RuntimeCreated = true, Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("itemContent", SelectorClass = "semantic-item-content", SelectorRoute = ">> .semantic-scope-tags >> .semantic-item /template/ .semantic-item-content", CrossNestedOwners = true, ContractType = typeof(AtomUI.Desktop.Controls.TextBlock), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("itemRemove", SelectorClass = "semantic-item-remove", SelectorRoute = ">> .semantic-scope-tags >> .semantic-item /template/ .semantic-item-remove", CrossNestedOwners = true, ContractType = typeof(AtomUI.Desktop.Controls.IconButton), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("placeholder", SelectorClass = "semantic-placeholder", SelectorRoute = "/template/ .semantic-content > .semantic-placeholder", ContractType = typeof(AtomUI.Desktop.Controls.TextBlock), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("popup.list", SelectorClass = "semantic-popup-list", SelectorRoute = "/template/ .semantic-popup-root > .semantic-scope-view /template/ .semantic-scope-frame >> .semantic-popup-list", CrossVisualRoot = true, ContractType = typeof(Avalonia.Controls.Control), Cardinality = AtomUI.Theme.SemanticPartCardinality.Multiple, RuntimeCreated = true, Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("popup.listItem", SelectorClass = "semantic-popup-list-item", SelectorRoute = "/template/ .semantic-popup-root > .semantic-scope-view /template/ .semantic-scope-frame >> .semantic-popup-list-item", CrossVisualRoot = true, ContractType = typeof(Avalonia.Controls.Primitives.TemplatedControl), Cardinality = AtomUI.Theme.SemanticPartCardinality.Multiple, RuntimeCreated = true, Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("popup.root", SelectorClass = "semantic-popup-root", CrossVisualRoot = true, ContractType = typeof(Avalonia.Controls.Border), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("prefix", SelectorClass = "semantic-prefix", SelectorRoute = "/template/ .semantic-scope-input /template/ .semantic-scope-prefix > .semantic-prefix", ContractType = typeof(Avalonia.Controls.Presenters.ContentPresenter), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("suffix", SelectorClass = "semantic-suffix", SelectorRoute = "/template/ .semantic-scope-input /template/ .semantic-scope-suffix > .semantic-suffix", ContractType = typeof(Avalonia.Controls.StackPanel), Since = "6.2.0")] public class AtomUI.Desktop.Controls.Cascader : AtomUI.Desktop.Controls.AbstractSelect
+ [AtomUI.Theme.SemanticPartAttribute("clear", SelectorClass = "semantic-clear", SelectorRoute = ">> .semantic-scope-handle /template/ .semantic-clear", CrossNestedOwners = true, ContractType = typeof(Avalonia.Controls.Button), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("content", SelectorClass = "semantic-content", ContractType = typeof(Avalonia.Controls.Panel), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("input", SelectorClass = "semantic-input", SelectorRoute = "/template/ .semantic-content >> .semantic-input", ContractType = typeof(AtomUI.Desktop.Controls.TextBox), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("item", SelectorClass = "semantic-item", SelectorRoute = ">> .semantic-scope-tags >> .semantic-item", CrossNestedOwners = true, ContractType = typeof(AtomUI.Desktop.Controls.Tag), Cardinality = AtomUI.Theme.SemanticPartCardinality.Multiple, RuntimeCreated = true, Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("itemContent", SelectorClass = "semantic-item-content", SelectorRoute = ">> .semantic-scope-tags >> .semantic-item /template/ .semantic-item-content", CrossNestedOwners = true, ContractType = typeof(AtomUI.Desktop.Controls.TextBlock), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("itemRemove", SelectorClass = "semantic-item-remove", SelectorRoute = ">> .semantic-scope-tags >> .semantic-item /template/ .semantic-item-remove", CrossNestedOwners = true, ContractType = typeof(AtomUI.Desktop.Controls.IconButton), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("placeholder", SelectorClass = "semantic-placeholder", SelectorRoute = "/template/ .semantic-content > .semantic-placeholder", ContractType = typeof(AtomUI.Desktop.Controls.TextBlock), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("popup.list", SelectorClass = "semantic-popup-list", SelectorRoute = "/template/ .semantic-popup-root > .semantic-scope-view /template/ .semantic-scope-frame >> .semantic-popup-list", CrossVisualRoot = true, ContractType = typeof(Avalonia.Controls.Control), Cardinality = AtomUI.Theme.SemanticPartCardinality.Multiple, RuntimeCreated = true, Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("popup.listItem", SelectorClass = "semantic-popup-list-item", SelectorRoute = "/template/ .semantic-popup-root > .semantic-scope-view /template/ .semantic-scope-frame >> .semantic-popup-list-item", CrossVisualRoot = true, ContractType = typeof(Avalonia.Controls.Primitives.TemplatedControl), Cardinality = AtomUI.Theme.SemanticPartCardinality.Multiple, RuntimeCreated = true, Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("popup.root", SelectorClass = "semantic-popup-root", CrossVisualRoot = true, ContractType = typeof(Avalonia.Controls.Border), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("prefix", SelectorClass = "semantic-prefix", SelectorRoute = "/template/ .semantic-scope-input /template/ .semantic-scope-prefix > .semantic-prefix", ContractType = typeof(Avalonia.Controls.Presenters.ContentPresenter), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("suffix", SelectorClass = "semantic-suffix", SelectorRoute = "/template/ .semantic-scope-input /template/ .semantic-scope-suffix > .semantic-suffix", ContractType = typeof(Avalonia.Controls.StackPanel), Since = "6.2.0")] public class AtomUI.Desktop.Controls.Cascader : AtomUI.Desktop.Controls.AbstractSelect
- public static readonly Avalonia.StyledProperty<Avalonia.Media.IBrush?> FilterHighlightForegroundProperty
- public static readonly Avalonia.StyledProperty<AtomUI.Desktop.Controls.TextBlockHighlightStrategy> FilterHighlightStrategyProperty
+ public static readonly Avalonia.StyledProperty<Avalonia.Media.IBrush?> HighlightBackgroundProperty
+ public static readonly Avalonia.StyledProperty<Avalonia.Media.FontWeight?> HighlightFontWeightProperty
+ public static readonly Avalonia.StyledProperty<Avalonia.Media.IBrush?> HighlightForegroundProperty
+ public static readonly Avalonia.StyledProperty<AtomUI.Desktop.Controls.TextHighlightMode> HighlightModeProperty
+ public static readonly Avalonia.StyledProperty<bool> IsFilterEnabledProperty
- public Avalonia.Media.IBrush? FilterHighlightForeground { get; set; }
- public AtomUI.Desktop.Controls.TextBlockHighlightStrategy FilterHighlightStrategy { get; set; }
+ public Avalonia.Media.IBrush? HighlightBackground { get; set; }
+ public Avalonia.Media.FontWeight? HighlightFontWeight { get; set; }
+ public Avalonia.Media.IBrush? HighlightForeground { get; set; }
+ public AtomUI.Desktop.Controls.TextHighlightMode HighlightMode { get; set; }
+ public bool IsFilterEnabled { get; set; }
- public System.Collections.IEnumerable? OptionsSource { get; set; }
+ public System.Collections.Generic.IEnumerable<AtomUI.Desktop.Controls.ICascaderOption>? OptionsSource { get; set; }
```

## `AtomUI.Desktop.Controls.CascaderView`

```diff
- public static readonly Avalonia.StyledProperty<Avalonia.Media.IBrush?> FilterHighlightForegroundProperty
- public static readonly Avalonia.StyledProperty<AtomUI.Desktop.Controls.TextBlockHighlightStrategy> FilterHighlightStrategyProperty
+ public static readonly Avalonia.StyledProperty<Avalonia.Media.IBrush?> HighlightBackgroundProperty
+ public static readonly Avalonia.StyledProperty<Avalonia.Media.FontWeight?> HighlightFontWeightProperty
+ public static readonly Avalonia.StyledProperty<Avalonia.Media.IBrush?> HighlightForegroundProperty
+ public static readonly Avalonia.StyledProperty<AtomUI.Desktop.Controls.TextHighlightMode> HighlightModeProperty
- public Avalonia.Media.IBrush? FilterHighlightForeground { get; set; }
- public AtomUI.Desktop.Controls.TextBlockHighlightStrategy FilterHighlightStrategy { get; set; }
+ public Avalonia.Media.IBrush? HighlightBackground { get; set; }
+ public Avalonia.Media.FontWeight? HighlightFontWeight { get; set; }
+ public Avalonia.Media.IBrush? HighlightForeground { get; set; }
+ public AtomUI.Desktop.Controls.TextHighlightMode HighlightMode { get; set; }
```

## `AtomUI.Desktop.Controls.CascaderViewItem`

```diff
+ protected override void OnAttachedToVisualTree(Avalonia.VisualTreeAttachmentEventArgs e)
```

## `AtomUI.Desktop.Controls.CheckBoxGroup`

```diff
+ protected override Avalonia.Controls.Control CreateContainerForItemOverride(object? item, int index, object? recycleKey)
```

## `AtomUI.Desktop.Controls.Collapse`

```diff
- [AtomUI.Theme.SemanticPartAttribute("body", SelectorClass = "semantic-body", SelectorRoute = "> .semantic-scope-item /template/ .semantic-body", ContractType = typeof(AtomUI.Controls.Primitives.PixelAlignedBorder), Cardinality = AtomUI.Theme.SemanticPartCardinality.Multiple, Since = "6.2.0", RuntimeCreated = true)] [AtomUI.Theme.SemanticPartAttribute("header", SelectorClass = "semantic-header", SelectorRoute = "> .semantic-scope-item /template/ .semantic-header", ContractType = typeof(AtomUI.Controls.Primitives.PixelAlignedBorder), Cardinality = AtomUI.Theme.SemanticPartCardinality.Multiple, Since = "6.2.0", RuntimeCreated = true)] [AtomUI.Theme.SemanticPartAttribute("icon", SelectorClass = "semantic-icon", SelectorRoute = "> .semantic-scope-item /template/ .semantic-icon", ContractType = typeof(AtomUI.Desktop.Controls.IconButton), Cardinality = AtomUI.Theme.SemanticPartCardinality.Multiple, Since = "6.2.0", RuntimeCreated = true)] [AtomUI.Theme.SemanticPartAttribute("title", SelectorClass = "semantic-title", SelectorRoute = "> .semantic-scope-item /template/ .semantic-title", ContractType = typeof(Avalonia.Controls.Presenters.ContentPresenter), Cardinality = AtomUI.Theme.SemanticPartCardinality.Multiple, Since = "6.2.0", RuntimeCreated = true)] [Avalonia.Controls.Metadata.TemplatePartAttribute("PART_ItemsPresenter", typeof(Avalonia.Controls.Presenters.ItemsPresenter))] public class AtomUI.Desktop.Controls.Collapse : AtomUI.Controls.AbstractCollapse, AtomUI.Controls.IMotionAwareControl
+ [AtomUI.Theme.SemanticPartAttribute("body", SelectorClass = "semantic-body", SelectorRoute = "> .semantic-scope-item /template/ .semantic-body", ContractType = typeof(AtomUI.Controls.Primitives.PixelAlignedBorder), Cardinality = AtomUI.Theme.SemanticPartCardinality.Multiple, Since = "6.2.0", RuntimeCreated = true)] [AtomUI.Theme.SemanticPartAttribute("header", SelectorClass = "semantic-header", SelectorRoute = "> .semantic-scope-item /template/ .semantic-header", ContractType = typeof(AtomUI.Controls.Primitives.PixelAlignedBorder), Cardinality = AtomUI.Theme.SemanticPartCardinality.Multiple, Since = "6.2.0", RuntimeCreated = true)] [AtomUI.Theme.SemanticPartAttribute("icon", SelectorClass = "semantic-icon", SelectorRoute = "> .semantic-scope-item /template/ .semantic-icon", ContractType = typeof(AtomUI.Desktop.Controls.IconButton), Cardinality = AtomUI.Theme.SemanticPartCardinality.Multiple, Since = "6.2.0", RuntimeCreated = true)] [AtomUI.Theme.SemanticPartAttribute("title", SelectorClass = "semantic-title", SelectorRoute = "> .semantic-scope-item /template/ .semantic-title", ContractType = typeof(Avalonia.Controls.Presenters.ContentPresenter), Cardinality = AtomUI.Theme.SemanticPartCardinality.Multiple, Since = "6.2.0", RuntimeCreated = true)] [Avalonia.Controls.Metadata.TemplatePartAttribute("PART_Frame", typeof(AtomUI.Controls.Primitives.PixelAlignedBorder))] [Avalonia.Controls.Metadata.TemplatePartAttribute("PART_ItemsPresenter", typeof(Avalonia.Controls.Presenters.ItemsPresenter))] public class AtomUI.Desktop.Controls.Collapse : AtomUI.Controls.AbstractCollapse, AtomUI.Controls.ICustomizableSizeTypeAware, AtomUI.Controls.IMotionAwareControl
- public static readonly Avalonia.StyledProperty<bool> IsAccordionProperty
- public static readonly Avalonia.StyledProperty<bool> IsBorderlessProperty
- public static readonly Avalonia.StyledProperty<bool> IsGhostStyleProperty
- public static readonly Avalonia.StyledProperty<Avalonia.Thickness> ItemContentPaddingProperty
+ public static readonly Avalonia.StyledProperty<Avalonia.Thickness?> ItemContentPaddingProperty
- public static readonly Avalonia.StyledProperty<Avalonia.Thickness> ItemHeaderPaddingProperty
+ public static readonly Avalonia.StyledProperty<Avalonia.Thickness?> ItemHeaderPaddingProperty
+ public static readonly Avalonia.StyledProperty<AtomUI.Desktop.Controls.FrameStyleVariant> StyleVariantProperty
- public bool IsAccordion { get; set; }
- public bool IsBorderless { get; set; }
- public bool IsGhostStyle { get; set; }
- public Avalonia.Thickness ItemContentPadding { get; set; }
+ public Avalonia.Thickness? ItemContentPadding { get; set; }
- public Avalonia.Thickness ItemHeaderPadding { get; set; }
+ public Avalonia.Thickness? ItemHeaderPadding { get; set; }
+ public AtomUI.Desktop.Controls.FrameStyleVariant StyleVariant { get; set; }
- protected override void ContainerForItemPreparedOverride(Avalonia.Controls.Control container, object? item, int index)
+ [System.Runtime.CompilerServices.PreserveBaseOverridesAttribute] protected override AtomUI.Desktop.Controls.CollapseItem CreateCollapseItem()
- protected override Avalonia.Controls.Control CreateContainerForItemOverride(object? item, int index, object? recycleKey)
- protected override void OnAttachedToVisualTree(Avalonia.VisualTreeAttachmentEventArgs e)
+ protected virtual void OnCollapseItemPrepared(AtomUI.Desktop.Controls.CollapseItem container, object? item, int index)
- protected override void OnGotFocus(Avalonia.Input.FocusChangedEventArgs e)
- protected override void OnPointerPressed(Avalonia.Input.PointerPressedEventArgs e)
- protected override void OnPointerReleased(Avalonia.Input.PointerReleasedEventArgs e)
- protected virtual void PrepareCollapseItem(AtomUI.Desktop.Controls.CollapseItem collapseItem, object? item, int index)
- protected override sealed void PrepareContainerForItemOverride(Avalonia.Controls.Control container, object? item, int index)
+ protected override void PrepareContainerForItemOverride(Avalonia.Controls.Control container, object? item, int index)
- public override bool UpdateSelectionFromEvent(Avalonia.Controls.Control container, Avalonia.Interactivity.RoutedEventArgs eventArgs)
```

## `AtomUI.Desktop.Controls.CollapseItem`

```diff
- [AtomUI.Theme.TokenOwnerTransparentAttribute] [Avalonia.Controls.Metadata.PseudoClassesAttribute({":pressed", ":selected"})] public class AtomUI.Desktop.Controls.CollapseItem : AtomUI.Controls.AbstractCollapseItem, Avalonia.Controls.ISelectable
+ [AtomUI.Theme.TokenOwnerTransparentAttribute] [Avalonia.Controls.Metadata.PseudoClassesAttribute({":pressed", ":selected", ":custom-header-padding", ":custom-content-padding"})] [Avalonia.Controls.Metadata.TemplatePartAttribute("PART_ContentFrame", typeof(AtomUI.Controls.Primitives.PixelAlignedBorder))] [Avalonia.Controls.Metadata.TemplatePartAttribute("PART_ContentViewport", typeof(AtomUI.Controls.Primitives.ContentViewport))] [Avalonia.Controls.Metadata.TemplatePartAttribute("PART_ExpandButton", typeof(AtomUI.Desktop.Controls.IconButton))] [Avalonia.Controls.Metadata.TemplatePartAttribute("PART_HeaderDecorator", typeof(Avalonia.Controls.Control))] public class AtomUI.Desktop.Controls.CollapseItem : AtomUI.Controls.AbstractCollapseItem
- public static readonly Avalonia.StyledProperty<object?> AddOnContentProperty
- public static readonly Avalonia.StyledProperty<Avalonia.Controls.Templates.IDataTemplate?> AddOnContentTemplateProperty
- public static readonly Avalonia.StyledProperty<Avalonia.Thickness> ContentPaddingProperty
+ public static readonly Avalonia.StyledProperty<Avalonia.Thickness?> ContentPaddingProperty
- public static readonly Avalonia.StyledProperty<Avalonia.Controls.PathIcon?> ExpandIconProperty
- public static readonly Avalonia.StyledProperty<Avalonia.Thickness> HeaderPaddingProperty
+ public static readonly Avalonia.StyledProperty<Avalonia.Thickness?> HeaderPaddingProperty
- public static readonly Avalonia.StyledProperty<bool> IsSelectedProperty
- public static readonly Avalonia.StyledProperty<bool> IsShowExpandIconProperty
- public object? AddOnContent { get; set; }
- public Avalonia.Controls.Templates.IDataTemplate? AddOnContentTemplate { get; set; }
- public Avalonia.Thickness ContentPadding { get; set; }
+ public Avalonia.Thickness? ContentPadding { get; set; }
- public Avalonia.Controls.PathIcon? ExpandIcon { get; set; }
- public Avalonia.Thickness HeaderPadding { get; set; }
+ public Avalonia.Thickness? HeaderPadding { get; set; }
- public bool IsSelected { get; set; }
- public bool IsShowExpandIcon { get; set; }
- protected override void OnAttachedToVisualTree(Avalonia.VisualTreeAttachmentEventArgs e)
- protected override void OnDetachedFromVisualTree(Avalonia.VisualTreeAttachmentEventArgs e)
+ protected override void OnPointerPressed(Avalonia.Input.PointerPressedEventArgs e)
+ protected override void OnTapped(Avalonia.Input.TappedEventArgs e)
```
