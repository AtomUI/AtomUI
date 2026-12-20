# `AtomUI.Desktop.Controls.dll` · API · ImageGroupPreviewer – LunarCalendarHolidayDisplayMode

[API index · 变更索引](overview.md)

`-` 6.3.5 · `+` 6.4.0-preview.1 · `net8.0` · `net10.0` · `net11.0`

## `AtomUI.Desktop.Controls.ImageGroupPreviewer`

```diff
+ private protected override void OnEffectiveItemsChanged()
- protected override void OnPointerReleased(Avalonia.Input.PointerReleasedEventArgs e)
+ protected override void OnTapped(Avalonia.Input.TappedEventArgs e)
```

## `AtomUI.Desktop.Controls.ImagePreviewCoverAction`

```diff
+ public enum AtomUI.Desktop.Controls.ImagePreviewCoverAction : int
+ OpenCover = 0
+ OpenCurrent = 1
+ public ImagePreviewCoverAction()
```

## `AtomUI.Desktop.Controls.ImagePreviewer`

```diff
+ public static readonly Avalonia.StyledProperty<AtomUI.Desktop.Controls.ImagePreviewCoverAction> CoverActionProperty
+ public static readonly Avalonia.StyledProperty<int?> CoverIndexProperty
- public static readonly Avalonia.StyledProperty<bool> IsShowCoverMaskProperty
+ public AtomUI.Desktop.Controls.ImagePreviewCoverAction CoverAction { get; set; }
+ public int? CoverIndex { get; set; }
- public bool IsShowCoverMask { get; set; }
+ private protected override void ActivateCover()
```

## `AtomUI.Desktop.Controls.ImagePreviewFailedEventArgs`

```diff
- public AtomUI.Desktop.Controls.ImagePreviewItem Item { get; }
+ public AtomUI.Controls.ImagePreviewItem Item { get; }
```

## `AtomUI.Desktop.Controls.ImagePreviewItem`

```diff
- AtomUI.Desktop.Controls.ImagePreviewItem -> AtomUI.Controls
```

## `AtomUI.Desktop.Controls.ImagePreviewOpenedEventArgs`

```diff
- public AtomUI.Desktop.Controls.ImagePreviewItem Item { get; }
+ public AtomUI.Controls.ImagePreviewItem Item { get; }
```

## `AtomUI.Desktop.Controls.ImagePreviewTitleResolveContext`

```diff
- public AtomUI.Desktop.Controls.ImagePreviewItem Item { get; init; }
+ public AtomUI.Controls.ImagePreviewItem Item { get; init; }
+ public ImagePreviewTitleResolveContext(AtomUI.Controls.ImagePreviewItem Item, int CurrentIndex, int Count)
- public ImagePreviewTitleResolveContext(AtomUI.Desktop.Controls.ImagePreviewItem Item, int CurrentIndex, int Count)
+ public void Deconstruct(out AtomUI.Controls.ImagePreviewItem Item, out int CurrentIndex, out int Count)
- public void Deconstruct(out AtomUI.Desktop.Controls.ImagePreviewItem Item, out int CurrentIndex, out int Count)
```

## `AtomUI.Desktop.Controls.ImageSwitchMode`

```diff
- AtomUI.Desktop.Controls.ImageSwitchMode -> AtomUI.Controls
```

## `AtomUI.Desktop.Controls.IMessageManager`

```diff
+ void Close(AtomUI.Desktop.Controls.IMessage message)
```

## `AtomUI.Desktop.Controls.INavNode`

```diff
+ void SetParentNode(AtomUI.Desktop.Controls.INavNode? parentNode)
- void UpdateParentNode(AtomUI.Desktop.Controls.INavNode? parentNode)
```

## `AtomUI.Desktop.Controls.Primitives.InfoPickerInput`

```diff
- [Avalonia.Controls.Metadata.PseudoClassesAttribute({":choosing", ":flyout-open"})] public abstract class AtomUI.Desktop.Controls.Primitives.InfoPickerInput : Avalonia.Controls.Primitives.TemplatedControl, AtomUI.Controls.ICustomizableSizeTypeAware, AtomUI.Controls.IFormItemAware, AtomUI.Controls.IFormItemFeedbackAware, AtomUI.Controls.IInputControlStatusAware, AtomUI.Controls.IInputControlStyleVariantAware, AtomUI.Controls.IMotionAwareControl, AtomUI.Desktop.Controls.ICompactSpaceAware
+ [Avalonia.Controls.Metadata.PseudoClassesAttribute({":choosing", ":flyout-open", ":previewing"})] public abstract class AtomUI.Desktop.Controls.Primitives.InfoPickerInput : Avalonia.Controls.Primitives.TemplatedControl, AtomUI.Controls.ICustomizableSizeTypeAware, AtomUI.Controls.IFormItemAware, AtomUI.Controls.IFormItemFeedbackAware, AtomUI.Controls.IInputAffixes, AtomUI.Controls.IInputControlStatusAware, AtomUI.Controls.IInputControlStyleVariantAware, AtomUI.Controls.IMotionAwareControl, AtomUI.Desktop.Controls.ICompactSpaceAware
- public static readonly Avalonia.StyledProperty<object?> ContentLeftAddOnProperty
- public static readonly Avalonia.StyledProperty<Avalonia.Controls.Templates.IDataTemplate?> ContentLeftAddOnTemplateProperty
- public static readonly Avalonia.StyledProperty<object?> ContentRightAddOnProperty
- public static readonly Avalonia.StyledProperty<Avalonia.Controls.Templates.IDataTemplate?> ContentRightAddOnTemplateProperty
- protected bool CurrentValidSelected
- private protected AtomUI.Desktop.Controls.AddOnDecoratedBox? DecoratedBox
- protected AtomUI.Desktop.Controls.TextBox? InfoInputBox
+ public static readonly Avalonia.StyledProperty<object?> InnerLeftContentProperty
+ public static readonly Avalonia.StyledProperty<Avalonia.Controls.Templates.IDataTemplate?> InnerLeftContentTemplateProperty
+ public static readonly Avalonia.StyledProperty<object?> InnerRightContentProperty
+ public static readonly Avalonia.StyledProperty<Avalonia.Controls.Templates.IDataTemplate?> InnerRightContentTemplateProperty
- private protected bool IsChoosing
- public static readonly Avalonia.StyledProperty<double> MarginToAnchorProperty
- private protected AtomUI.Desktop.Controls.PickerClearUpButton? PickerClearUpButton
- protected Avalonia.Controls.Control? PickerInnerBox
- private protected AtomUI.Desktop.Controls.Popup? PickerPopup
- public static readonly Avalonia.StyledProperty<Avalonia.Controls.Control?> PickerPresenterProperty
+ public static readonly Avalonia.DirectProperty<AtomUI.Desktop.Controls.Primitives.InfoPickerInput, Avalonia.Controls.Control?> PickerPresenterProperty
+ public static readonly Avalonia.StyledProperty<double> PopupMarginToAnchorProperty
- public object? ContentLeftAddOn { get; set; }
- public Avalonia.Controls.Templates.IDataTemplate? ContentLeftAddOnTemplate { get; set; }
- public object? ContentRightAddOn { get; set; }
- public Avalonia.Controls.Templates.IDataTemplate? ContentRightAddOnTemplate { get; set; }
+ private protected AtomUI.Desktop.Controls.AddOnDecoratedBox? DecoratedBox { get; private set; }
+ public object? InnerLeftContent { get; set; }
+ public Avalonia.Controls.Templates.IDataTemplate? InnerLeftContentTemplate { get; set; }
+ public object? InnerRightContent { get; set; }
+ public Avalonia.Controls.Templates.IDataTemplate? InnerRightContentTemplate { get; set; }
+ protected AtomUI.Desktop.Controls.TextBox? InputBox { get; private set; }
+ private protected bool IsChoosing { get; set; }
- private protected bool IsClearButtonRevealed { get; }
- public double MarginToAnchor { get; set; }
+ protected AtomUI.Desktop.Controls.Popup? PickerPopup { get; private set; }
- public Avalonia.Controls.Control? PickerPresenter { get; set; }
+ public Avalonia.Controls.Control? PickerPresenter { get; }
+ public double PopupMarginToAnchor { get; set; }
- public InfoPickerInput()
+ protected InfoPickerInput()
+ private protected virtual void AttachTemplateHandlers()
+ public void CancelEdit()
- private protected void CancelPickerEdit()
- protected bool ClickInClearUpButtonWithClearMode(Avalonia.Input.PointerReleasedEventArgs args)
+ public void ClosePicker()
- public void ClosePickerFlyout()
- protected virtual void ConfigureIsClearButtonVisible()
+ protected void ConfigureIsClearButtonVisible()
+ private protected virtual void ConfigurePickerPopup()
- protected virtual AtomUI.Desktop.Controls.Flyout CreatePickerFlyout()
+ private protected virtual void DetachTemplateHandlers()
+ private protected void HandleInputTextChanged(object? sender, Avalonia.AvaloniaPropertyChangedEventArgs e)
+ protected abstract bool HasValueToClear()
- protected virtual void NotifyFlyoutAboutToClose(bool selectedIsValid)
- protected virtual void NotifyFlyoutAboutToShow()
- protected virtual void NotifyFlyoutClosed()
- protected virtual void NotifyFlyoutOpened()
- protected virtual void NotifyFlyoutPresenterCleared(Avalonia.Controls.Control flyoutPresenter)
- protected virtual void NotifyFlyoutPresenterCreated(Avalonia.Controls.Control flyoutPresenter)
- protected virtual void NotifyPickerClosed()
- protected virtual void NotifyPickerOpened()
- protected virtual void NotifyPickerPresenterCleared(Avalonia.Controls.Control pickerPresenter)
- protected virtual void NotifyPickerPresenterCreated(Avalonia.Controls.Control pickerPresenter)
+ private protected virtual void OnInputTextChanged(AtomUI.Desktop.Controls.TextBox input, string text)
+ protected virtual void OnPickerClosing()
+ protected virtual void OnPickerOpening()
+ protected virtual void OnPickerPopupReady()
+ protected virtual void OnPickerPresenterReleasing(Avalonia.Controls.Control presenter)
+ private protected virtual void OpenPickerFromPointer(Avalonia.Input.PointerReleasedEventArgs args)
- protected void SetClearButtonVisibleIfChanged(bool isVisible)
- protected virtual void SetupFlyoutProperties()
- protected virtual void SetupPopupProperties()
- protected virtual bool ShowClearButtonPredicate()
+ protected override void UpdateDataValidation(Avalonia.AvaloniaProperty property, Avalonia.Data.BindingValueType state, System.Exception? error)
```

## `AtomUI.Desktop.Controls.INotification`

```diff
+ bool IsProgressBarEnabled { get; }
- bool ShowProgress { get; }
```

## `AtomUI.Desktop.Controls.INotificationManager`

```diff
+ void Close(AtomUI.Desktop.Controls.INotification notification)
```

## `AtomUI.Desktop.Controls.IPagedTransferView`

```diff
+ public interface AtomUI.Desktop.Controls.IPagedTransferView : AtomUI.Desktop.Controls.ITransferView
+ void SetPagination(bool isEnabled, int pageSize)
```

## `AtomUI.Desktop.Controls.IRemovableTransferView`

```diff
+ public interface AtomUI.Desktop.Controls.IRemovableTransferView : AtomUI.Desktop.Controls.ITransferView
+ event System.EventHandler<AtomUI.Desktop.Controls.TransferItemsRemovedEventArgs>? ItemsRemoved
```

## `AtomUI.Desktop.Controls.ITourAction`

```diff
- int ActiveIndex { get; set; }
- int StepCount { get; set; }
- AtomUI.Desktop.Controls.TourStyleType StyleType { get; set; }
+ void NotifyDetached()
+ void NotifyStateChanged(int currentIndex, int stepCount, AtomUI.Desktop.Controls.TourStyleType styleType)
```

## `AtomUI.Desktop.Controls.ITourStepOption`

```diff
- Avalonia.Controls.PathIcon? CloseIcon { get; set; }
+ AtomUI.Controls.IIconTemplate? CloseIconTemplate { get; }
- object? Cover { get; set; }
+ object? Cover { get; }
+ Avalonia.Controls.Templates.IDataTemplate? CoverTemplate { get; }
- object? Description { get; set; }
+ object? Description { get; }
- Avalonia.Controls.Templates.IDataTemplate? DescriptionTemplate { get; set; }
+ Avalonia.Controls.Templates.IDataTemplate? DescriptionTemplate { get; }
- bool? IsArrowVisible { get; set; }
+ bool? IsArrowVisible { get; }
+ bool? IsAutoScrollEnabled { get; }
+ bool? IsInteractive { get; }
+ bool? IsMaskVisible { get; }
- bool? IsPointAtCenter { get; set; }
+ bool? IsPointAtCenter { get; }
- bool? IsScrollIntoView { get; set; }
- bool? IsShowMask { get; set; }
- Avalonia.Media.IBrush? MaskColor { get; set; }
+ Avalonia.Media.IBrush? MaskColor { get; }
- AtomUI.Desktop.Controls.TourPlacementMode? Placement { get; set; }
+ AtomUI.Desktop.Controls.TourPlacementMode? Placement { get; }
- AtomUI.Desktop.Controls.TourStyleType? StyleType { get; set; }
+ AtomUI.Desktop.Controls.TourStyleType? StyleType { get; }
- Avalonia.Controls.Control? Target { get; set; }
+ Avalonia.Controls.Control? Target { get; }
- object? Title { get; set; }
+ object? Title { get; }
- Avalonia.Controls.Templates.IDataTemplate? TitleTemplate { get; set; }
+ Avalonia.Controls.Templates.IDataTemplate? TitleTemplate { get; }
```

## `AtomUI.Desktop.Controls.ITransferView`

```diff
- bool IsSupportPagination { get; }
- event System.EventHandler<AtomUI.Desktop.Controls.TransferItemsRemovedEventArgs>? ItemsRemoved
- void SetPageSize(int pageSize)
- void SetPaginationEnabled(bool enabled)
```

## `AtomUI.Desktop.Controls.ITreeItemNode`

```diff
+ void SetParentNode(AtomUI.Desktop.Controls.ITreeItemNode? parentNode)
- void UpdateParentNode(AtomUI.Desktop.Controls.ITreeItemNode? parentNode)
```

## `AtomUI.Desktop.Controls.LineEdit`

```diff
- [AtomUI.Theme.SemanticPartAttribute("clear", SelectorClass = "semantic-clear", SelectorRoute = "/template/ .semantic-scope-input-frame /template/ .semantic-scope-suffix > .semantic-suffix > .semantic-clear", ContractType = typeof(Avalonia.Controls.Button), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("count", SelectorClass = "semantic-count", SelectorRoute = "/template/ .semantic-scope-input-frame /template/ .semantic-scope-suffix > .semantic-suffix > .semantic-count", ContractType = typeof(AtomUI.Desktop.Controls.TextBlock), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("input", SelectorClass = "semantic-input", ContractType = typeof(Avalonia.Controls.Presenters.TextPresenter), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("prefix", SelectorClass = "semantic-prefix", SelectorRoute = "/template/ .semantic-scope-input-frame /template/ .semantic-scope-prefix > .semantic-prefix", ContractType = typeof(Avalonia.Controls.Presenters.ContentPresenter), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("suffix", SelectorClass = "semantic-suffix", SelectorRoute = "/template/ .semantic-scope-input-frame /template/ .semantic-scope-suffix > .semantic-suffix", ContractType = typeof(Avalonia.Controls.StackPanel), Since = "6.2.0")] public class AtomUI.Desktop.Controls.LineEdit : AtomUI.Desktop.Controls.AbstractTextInput
+ [AtomUI.Theme.SemanticPartAttribute("clear", SelectorClass = "semantic-clear", SelectorRoute = "/template/ .semantic-scope-input-frame /template/ .semantic-scope-suffix > .semantic-suffix > .semantic-clear", ContractType = typeof(Avalonia.Controls.Button), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("count", SelectorClass = "semantic-count", SelectorRoute = "/template/ .semantic-scope-input-frame /template/ .semantic-scope-suffix > .semantic-suffix > .semantic-count", ContractType = typeof(AtomUI.Desktop.Controls.TextBlock), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("input", SelectorClass = "semantic-input", ContractType = typeof(Avalonia.Controls.Presenters.TextPresenter), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("prefix", SelectorClass = "semantic-prefix", SelectorRoute = "/template/ .semantic-scope-input-frame /template/ .semantic-scope-prefix > .semantic-prefix", ContractType = typeof(Avalonia.Controls.Presenters.ContentPresenter), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("suffix", SelectorClass = "semantic-suffix", SelectorRoute = "/template/ .semantic-scope-input-frame /template/ .semantic-scope-suffix > .semantic-suffix", ContractType = typeof(Avalonia.Controls.StackPanel), Since = "6.2.0")] public class AtomUI.Desktop.Controls.LineEdit : AtomUI.Desktop.Controls.AbstractTextInput, AtomUI.Controls.IInputAffixes
+ private object? AtomUI.Controls.IInputAffixes.get_InnerLeftContent()
+ private object? AtomUI.Controls.IInputAffixes.get_InnerRightContent()
+ private void AtomUI.Controls.IInputAffixes.set_InnerLeftContent(object? value)
+ private void AtomUI.Controls.IInputAffixes.set_InnerRightContent(object? value)
```

## `AtomUI.Desktop.Controls.ListBox`

```diff
- public static readonly Avalonia.StyledProperty<Avalonia.Media.IBrush?> FilterHighlightForegroundProperty
- public static readonly Avalonia.StyledProperty<AtomUI.Desktop.Controls.TextBlockHighlightStrategy> FilterHighlightStrategyProperty
+ public static readonly Avalonia.StyledProperty<Avalonia.Media.IBrush?> HighlightBackgroundProperty
+ public static readonly Avalonia.StyledProperty<Avalonia.Media.FontWeight?> HighlightFontWeightProperty
+ public static readonly Avalonia.StyledProperty<Avalonia.Media.IBrush?> HighlightForegroundProperty
+ public static readonly Avalonia.StyledProperty<AtomUI.Desktop.Controls.TextHighlightMode> HighlightModeProperty
+ public static readonly Avalonia.StyledProperty<bool> IsLiveFilteringEnabledProperty
+ public static readonly Avalonia.StyledProperty<bool> IsUnmatchedItemHiddenProperty
- public Avalonia.Media.IBrush? FilterHighlightForeground { get; set; }
- public AtomUI.Desktop.Controls.TextBlockHighlightStrategy FilterHighlightStrategy { get; set; }
+ public Avalonia.Media.IBrush? HighlightBackground { get; set; }
+ public Avalonia.Media.FontWeight? HighlightFontWeight { get; set; }
+ public Avalonia.Media.IBrush? HighlightForeground { get; set; }
+ public AtomUI.Desktop.Controls.TextHighlightMode HighlightMode { get; set; }
+ public bool IsLiveFilteringEnabled { get; set; }
+ public bool IsUnmatchedItemHidden { get; set; }
+ protected override void ContainerForItemPreparedOverride(Avalonia.Controls.Control container, object? item, int index)
+ protected override void ContainerIndexChangedOverride(Avalonia.Controls.Control container, int oldIndex, int newIndex)
+ protected override void OnDetachedFromVisualTree(Avalonia.VisualTreeAttachmentEventArgs e)
+ private protected virtual void OnFilterRefreshed()
+ protected virtual void OnItemClearing(AtomUI.Desktop.Controls.ListBoxItem container)
+ protected virtual void OnItemPrepared(AtomUI.Desktop.Controls.ListBoxItem container, object? item, int index)
- protected virtual void PrepareListBoxItem(AtomUI.Desktop.Controls.ListBoxItem listBoxItem, object? item, int index)
+ public void RefreshFilter()
```

## `AtomUI.Desktop.Controls.ListBoxItem`

```diff
- public AtomUI.Desktop.Controls.TextBlockHighlightStrategy FilterHighlightStrategy { get; set; }
```

## `AtomUI.Desktop.Controls.ListView`

```diff
- public static readonly Avalonia.StyledProperty<bool> AutoScrollToSelectedItemProperty
+ public static readonly Avalonia.StyledProperty<bool> IsFocusWrapEnabledProperty
+ public static readonly Avalonia.StyledProperty<bool> IsInitialScrollEnabledProperty
- public static readonly Avalonia.StyledProperty<bool> IsSelectableProperty
- public static readonly Avalonia.Interactivity.RoutedEvent<Avalonia.Interactivity.RoutedEventArgs> IsSelectedChangedEvent
+ public static readonly Avalonia.StyledProperty<AtomUI.Desktop.Controls.SelectionAccess> SelectionAccessProperty
- public static readonly Avalonia.StyledProperty<bool> WrapSelectionProperty
- protected bool AlwaysSelected { get; }
- public bool AutoScrollToSelectedItem { get; set; }
+ public bool IsFocusWrapEnabled { get; set; }
+ public bool IsInitialScrollEnabled { get; set; }
- public bool IsSelectable { get; set; }
+ public AtomUI.Desktop.Controls.SelectionAccess SelectionAccess { get; set; }
- public bool WrapSelection { get; set; }
- [System.Runtime.CompilerServices.IteratorStateMachineAttribute(typeof(AtomUI.Desktop.Controls.ListView.<EnumerateCurrentViewSourceIndexes>d__360))] protected System.Collections.Generic.IEnumerable<int> EnumerateCurrentViewSourceIndexes()
+ [System.Runtime.CompilerServices.IteratorStateMachineAttribute(typeof(AtomUI.Desktop.Controls.ListView.<EnumerateCurrentViewSourceIndexes>d__351))] protected System.Collections.Generic.IEnumerable<int> EnumerateCurrentViewSourceIndexes()
- [System.Runtime.CompilerServices.IteratorStateMachineAttribute(typeof(AtomUI.Desktop.Controls.ListView.<EnumerateSourceIndexes>d__361))] protected System.Collections.Generic.IEnumerable<int> EnumerateSourceIndexes()
+ [System.Runtime.CompilerServices.IteratorStateMachineAttribute(typeof(AtomUI.Desktop.Controls.ListView.<EnumerateSourceIndexes>d__352))] protected System.Collections.Generic.IEnumerable<int> EnumerateSourceIndexes()
- protected int GlobalIndex(int index)
- protected int GlobalIndexLocalIndex(int sourceIndex)
- protected int ItemIndexFromSelectionIndex(int sourceIndex)
- protected bool MoveSelection(Avalonia.Controls.Control? from, Avalonia.Input.NavigationDirection direction, bool wrap = false, bool rangeModifier = false)
- protected bool MoveSelection(Avalonia.Input.NavigationDirection direction, bool wrap = false, bool rangeModifier = false)
- protected virtual void NotifyClearContainerForVirtualizingContext(AtomUI.Desktop.Controls.ListViewItem item)
- protected virtual void NotifyContainerForItemCreated(Avalonia.Controls.Control container, object? item)
- protected virtual void NotifyRestoreDefaultContext(AtomUI.Desktop.Controls.ListViewItem item, AtomUI.Controls.Data.IListItemData itemData)
+ protected override void OnDetachedFromVisualTree(Avalonia.VisualTreeAttachmentEventArgs e)
+ protected virtual void OnItemClearing(AtomUI.Desktop.Controls.ListViewItem container)
+ protected virtual void OnItemPrepared(AtomUI.Desktop.Controls.ListViewItem container, object? item, int viewIndex)
+ protected override void OnTextInput(Avalonia.Input.TextInputEventArgs e)
- protected void OnTextInputForSelecting(Avalonia.Input.TextInputEventArgs e)
- protected virtual void PrepareListViewItem(AtomUI.Desktop.Controls.ListViewItem listItem, object? item, int index)
- protected int SelectionIndexFromContainer(Avalonia.Controls.Control container)
- protected int SelectionIndexFromItemIndex(int itemIndex)
+ public bool TryGetSourceIndex(Avalonia.Controls.Control container, out int sourceIndex)
+ public bool TryGetSourceIndex(int viewIndex, out int sourceIndex)
- protected bool TryGetSourceIndexFromContainer(Avalonia.Controls.Control container, out int sourceIndex)
- protected bool TryGetSourceIndexFromViewIndex(int viewIndex, out int sourceIndex)
+ public bool TryGetViewIndex(int sourceIndex, out int viewIndex)
- protected bool TryGetViewIndexFromSourceIndex(int sourceIndex, out int viewIndex)
```

## `AtomUI.Desktop.Controls.ListViewItem`

```diff
+ public static readonly Avalonia.Interactivity.RoutedEvent<Avalonia.Interactivity.RoutedEventArgs> IsSelectedChangedEvent
+ public event System.EventHandler<Avalonia.Interactivity.RoutedEventArgs>? IsSelectedChanged
```

## `AtomUI.Desktop.Controls.LunarCalendar`

```diff
- public static readonly Avalonia.StyledProperty<bool> HighlightWeekendsProperty
+ public static readonly Avalonia.StyledProperty<AtomUI.Desktop.Controls.LunarCalendarHolidayDisplayMode> HolidayDisplayModeProperty
+ public static readonly Avalonia.StyledProperty<bool> IsSolarTermVisibleProperty
+ public static readonly Avalonia.StyledProperty<bool> IsTraditionalFestivalVisibleProperty
+ public static readonly Avalonia.StyledProperty<bool> IsWeekendHighlightEnabledProperty
- public static readonly Avalonia.StyledProperty<bool> ShowHolidaysProperty
- public static readonly Avalonia.StyledProperty<bool> ShowSolarTermsProperty
- public static readonly Avalonia.StyledProperty<bool> ShowTraditionalFestivalsProperty
- public bool HighlightWeekends { get; set; }
+ public AtomUI.Desktop.Controls.LunarCalendarHolidayDisplayMode HolidayDisplayMode { get; set; }
+ public bool IsSolarTermVisible { get; set; }
+ public bool IsTraditionalFestivalVisible { get; set; }
+ public bool IsWeekendHighlightEnabled { get; set; }
- public bool ShowHolidays { get; set; }
- public bool ShowSolarTerms { get; set; }
- public bool ShowTraditionalFestivals { get; set; }
```

## `AtomUI.Desktop.Controls.LunarCalendarHolidayDisplayMode`

```diff
+ public enum AtomUI.Desktop.Controls.LunarCalendarHolidayDisplayMode : int
+ Disabled = 0
+ MarkerOnly = 1
+ NameAndMarker = 2
+ public LunarCalendarHolidayDisplayMode()
```
