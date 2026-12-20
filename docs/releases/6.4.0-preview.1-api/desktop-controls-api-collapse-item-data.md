# `AtomUI.Desktop.Controls.dll` · API · CollapseItemData – DotBadge

[API index · 变更索引](overview.md)

`-` 6.3.5 · `+` 6.4.0-preview.1 · `net8.0` · `net10.0` · `net11.0`

## `AtomUI.Desktop.Controls.CollapseItemData`

```diff
- public record AtomUI.Desktop.Controls.CollapseItemData : AtomUI.Desktop.Controls.ICollapseItemData, System.IEquatable<AtomUI.Desktop.Controls.CollapseItemData>
- protected virtual System.Type EqualityContract { get; }
- public object? Header { get; init; }
- public bool IsEnabled { get; init; }
- public bool IsSelected { get; init; }
- public bool IsShowExpandIcon { get; init; }
- public CollapseItemData()
- protected CollapseItemData(AtomUI.Desktop.Controls.CollapseItemData original)
- public virtual bool Equals(AtomUI.Desktop.Controls.CollapseItemData? other)
- public override bool Equals(object? obj)
- public override int GetHashCode()
- protected virtual bool PrintMembers(System.Text.StringBuilder builder)
- public override string ToString()
- public static bool operator ==(AtomUI.Desktop.Controls.CollapseItemData? left, AtomUI.Desktop.Controls.CollapseItemData? right)
- public static bool operator !=(AtomUI.Desktop.Controls.CollapseItemData? left, AtomUI.Desktop.Controls.CollapseItemData? right)
- public virtual AtomUI.Desktop.Controls.CollapseItemData <Clone>$()
```

## `AtomUI.Desktop.Controls.ComboBox`

```diff
- [AtomUI.Theme.SemanticPartAttribute("clear", SelectorClass = "semantic-clear", SelectorRoute = "/template/ .semantic-scope-input /template/ .semantic-scope-suffix > .semantic-suffix > .semantic-scope-actions > .semantic-scope-clear > .semantic-clear", ContractType = typeof(AtomUI.Desktop.Controls.IconButton), Since = "6.2.14")] [AtomUI.Theme.SemanticPartAttribute("content", SelectorClass = "semantic-content", SelectorRoute = "/template/ .semantic-content", ContractType = typeof(Avalonia.Controls.Panel), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("frame", SelectorClass = "semantic-frame", SelectorRoute = "/template/ .semantic-scope-input /template/ .semantic-frame", CrossNestedOwners = true, ContractType = typeof(AtomUI.Controls.Primitives.PixelAlignedBorder), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("indicator", SelectorClass = "semantic-indicator", SelectorRoute = ">> .semantic-scope-handle /template/ .semantic-indicator", CrossNestedOwners = true, ContractType = typeof(AtomUI.Desktop.Controls.IconButton), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("input", SelectorClass = "semantic-input", SelectorRoute = "/template/ .semantic-content > .semantic-input", ContractType = typeof(Avalonia.Controls.TextBox), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("placeholder", SelectorClass = "semantic-placeholder", SelectorRoute = "/template/ .semantic-content > .semantic-placeholder", ContractType = typeof(Avalonia.Controls.TextBlock), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("popup.empty", SelectorClass = "semantic-popup-empty", SelectorRoute = "/template/ .semantic-popup-root >> .semantic-popup-empty", CrossVisualRoot = true, ContractType = typeof(Avalonia.Controls.Border), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("popup.list", SelectorClass = "semantic-popup-list", SelectorRoute = "/template/ .semantic-popup-root >> .semantic-popup-list", CrossVisualRoot = true, ContractType = typeof(Avalonia.Controls.ScrollViewer), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("popup.listItem", SelectorClass = "semantic-popup-list-item", SelectorRoute = "/template/ .semantic-popup-root >> .semantic-popup-list-item", CrossVisualRoot = true, RuntimeCreated = true, Cardinality = AtomUI.Theme.SemanticPartCardinality.Multiple, ContractType = typeof(AtomUI.Desktop.Controls.ComboBoxItem), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("popup.root", SelectorClass = "semantic-popup-root", SelectorRoute = "/template/ .semantic-popup-root", CrossVisualRoot = true, ContractType = typeof(Avalonia.Controls.Border), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("prefix", SelectorClass = "semantic-prefix", SelectorRoute = "/template/ .semantic-scope-input /template/ .semantic-scope-prefix > .semantic-prefix", ContractType = typeof(Avalonia.Controls.Presenters.ContentPresenter), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("suffix", SelectorClass = "semantic-suffix", SelectorRoute = "/template/ .semantic-scope-input /template/ .semantic-scope-suffix > .semantic-suffix", ContractType = typeof(Avalonia.Controls.StackPanel), Since = "6.2.0")] public class AtomUI.Desktop.Controls.ComboBox : Avalonia.Controls.ComboBox, AtomUI.Controls.ICustomizableSizeTypeAware, AtomUI.Controls.IFormItemAware, AtomUI.Controls.IFormItemFeedbackAware, AtomUI.Controls.IInputControlStatusAware, AtomUI.Controls.IInputControlStyleVariantAware, AtomUI.Controls.IMotionAwareControl
+ [AtomUI.Theme.SemanticPartAttribute("clear", SelectorClass = "semantic-clear", SelectorRoute = "/template/ .semantic-scope-input /template/ .semantic-scope-suffix > .semantic-suffix > .semantic-scope-actions > .semantic-scope-clear > .semantic-clear", ContractType = typeof(AtomUI.Desktop.Controls.IconButton), Since = "6.2.14")] [AtomUI.Theme.SemanticPartAttribute("content", SelectorClass = "semantic-content", SelectorRoute = "/template/ .semantic-content", ContractType = typeof(Avalonia.Controls.Panel), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("frame", SelectorClass = "semantic-frame", SelectorRoute = "/template/ .semantic-scope-input /template/ .semantic-frame", CrossNestedOwners = true, ContractType = typeof(AtomUI.Controls.Primitives.PixelAlignedBorder), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("indicator", SelectorClass = "semantic-indicator", SelectorRoute = ">> .semantic-scope-handle /template/ .semantic-indicator", CrossNestedOwners = true, ContractType = typeof(AtomUI.Desktop.Controls.IconButton), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("input", SelectorClass = "semantic-input", SelectorRoute = "/template/ .semantic-content > .semantic-input", ContractType = typeof(Avalonia.Controls.TextBox), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("placeholder", SelectorClass = "semantic-placeholder", SelectorRoute = "/template/ .semantic-content > .semantic-placeholder", ContractType = typeof(Avalonia.Controls.TextBlock), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("popup.empty", SelectorClass = "semantic-popup-empty", SelectorRoute = "/template/ .semantic-popup-empty", CrossVisualRoot = true, ContractType = typeof(Avalonia.Controls.Border), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("popup.list", SelectorClass = "semantic-popup-list", SelectorRoute = "/template/ .semantic-popup-list", CrossVisualRoot = true, ContractType = typeof(Avalonia.Controls.ScrollViewer), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("popup.listItem", SelectorClass = "semantic-popup-list-item", SelectorRoute = "> .semantic-popup-list-item", CrossVisualRoot = true, RuntimeCreated = true, Cardinality = AtomUI.Theme.SemanticPartCardinality.Multiple, ContractType = typeof(AtomUI.Desktop.Controls.ComboBoxItem), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("popup.root", SelectorClass = "semantic-popup-root", SelectorRoute = "/template/ .semantic-popup-root", CrossVisualRoot = true, ContractType = typeof(Avalonia.Controls.Border), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("prefix", SelectorClass = "semantic-prefix", SelectorRoute = "/template/ .semantic-scope-input /template/ .semantic-scope-prefix > .semantic-prefix", ContractType = typeof(Avalonia.Controls.Presenters.ContentPresenter), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("suffix", SelectorClass = "semantic-suffix", SelectorRoute = "/template/ .semantic-scope-input /template/ .semantic-scope-suffix > .semantic-suffix", ContractType = typeof(Avalonia.Controls.StackPanel), Since = "6.2.0")] public class AtomUI.Desktop.Controls.ComboBox : Avalonia.Controls.ComboBox, AtomUI.Controls.ICustomizableSizeTypeAware, AtomUI.Controls.IFormItemAware, AtomUI.Controls.IFormItemFeedbackAware, AtomUI.Controls.IInputAffixes, AtomUI.Controls.IInputControlStatusAware, AtomUI.Controls.IInputControlStyleVariantAware, AtomUI.Controls.IMotionAwareControl
- public static readonly Avalonia.StyledProperty<object?> ContentLeftAddOnProperty
- public static readonly Avalonia.StyledProperty<Avalonia.Controls.Templates.IDataTemplate?> ContentLeftAddOnTemplateProperty
- public static readonly Avalonia.StyledProperty<object?> ContentRightAddOnProperty
- public static readonly Avalonia.StyledProperty<Avalonia.Controls.Templates.IDataTemplate?> ContentRightAddOnTemplateProperty
+ public static readonly Avalonia.StyledProperty<Avalonia.Controls.Templates.IDataTemplate?> DropDownItemTemplateProperty
+ public static readonly Avalonia.StyledProperty<object?> InnerLeftContentProperty
+ public static readonly Avalonia.StyledProperty<Avalonia.Controls.Templates.IDataTemplate?> InnerLeftContentTemplateProperty
+ public static readonly Avalonia.StyledProperty<object?> InnerRightContentProperty
+ public static readonly Avalonia.StyledProperty<Avalonia.Controls.Templates.IDataTemplate?> InnerRightContentTemplateProperty
- public static readonly Avalonia.StyledProperty<bool> IsAllowClearProperty
+ public static readonly Avalonia.StyledProperty<bool> IsClearButtonEnabledProperty
+ public static readonly Avalonia.StyledProperty<AtomUI.Desktop.Controls.PopupHostMode> PopupHostModeProperty
- public static readonly Avalonia.StyledProperty<bool> ShouldUseOverlayPopupProperty
- public object? ContentLeftAddOn { get; set; }
- public Avalonia.Controls.Templates.IDataTemplate? ContentLeftAddOnTemplate { get; set; }
- public object? ContentRightAddOn { get; set; }
- public Avalonia.Controls.Templates.IDataTemplate? ContentRightAddOnTemplate { get; set; }
+ [Avalonia.Metadata.InheritDataTypeFromItemsAttribute("ItemsSource")] public Avalonia.Controls.Templates.IDataTemplate? DropDownItemTemplate { get; set; }
+ public object? InnerLeftContent { get; set; }
+ public Avalonia.Controls.Templates.IDataTemplate? InnerLeftContentTemplate { get; set; }
+ public object? InnerRightContent { get; set; }
+ public Avalonia.Controls.Templates.IDataTemplate? InnerRightContentTemplate { get; set; }
- public bool IsAllowClear { get; set; }
+ public bool IsClearButtonEnabled { get; set; }
+ public AtomUI.Desktop.Controls.PopupHostMode PopupHostMode { get; set; }
- public bool ShouldUseOverlayPopup { get; set; }
+ public event System.EventHandler? SelectionCommitted
+ protected override void ContainerIndexChangedOverride(Avalonia.Controls.Control container, int oldIndex, int newIndex)
```

## `AtomUI.Desktop.Controls.ComboBoxItem`

```diff
+ protected override void OnPropertyChanged(Avalonia.AvaloniaPropertyChangedEventArgs change)
```

## `AtomUI.Desktop.Controls.CompactSpace`

```diff
- public static readonly Avalonia.AttachedProperty<AtomUI.Desktop.Controls.CompactSpaceSize> ItemSizeProperty
+ public static readonly Avalonia.AttachedProperty<Avalonia.Controls.GridLength> ItemSizeProperty
- public static AtomUI.Desktop.Controls.CompactSpaceSize GetItemSize(Avalonia.Controls.Control element)
+ public static Avalonia.Controls.GridLength GetItemSize(Avalonia.Controls.Control element)
- public static void SetItemSize(Avalonia.Controls.Control element, AtomUI.Desktop.Controls.CompactSpaceSize size)
+ public static void SetItemSize(Avalonia.Controls.Control element, Avalonia.Controls.GridLength size)
```

## `AtomUI.Desktop.Controls.CompactSpaceSize`

```diff
- public struct AtomUI.Desktop.Controls.CompactSpaceSize : System.IEquatable<AtomUI.Desktop.Controls.CompactSpaceSize>
- public static AtomUI.Desktop.Controls.CompactSpaceSize Auto { get; }
- public AtomUI.Desktop.Controls.CompactSpaceUnitType CompactSpaceUnitType { get; }
- public bool IsAbsolute { get; }
- public bool IsAuto { get; }
- public bool IsStar { get; }
- public static AtomUI.Desktop.Controls.CompactSpaceSize Star { get; }
- public double Value { get; }
- public CompactSpaceSize()
- public CompactSpaceSize(double value)
- public CompactSpaceSize(double value, AtomUI.Desktop.Controls.CompactSpaceUnitType type)
- public bool Equals(AtomUI.Desktop.Controls.CompactSpaceSize gridLength)
- public override bool Equals(object? o)
- public override int GetHashCode()
- public static AtomUI.Desktop.Controls.CompactSpaceSize Parse(string s)
- public static System.Collections.Generic.IEnumerable<AtomUI.Desktop.Controls.CompactSpaceSize> ParseLengths(string s)
- public override string ToString()
- public static bool operator ==(AtomUI.Desktop.Controls.CompactSpaceSize a, AtomUI.Desktop.Controls.CompactSpaceSize b)
- public static bool operator !=(AtomUI.Desktop.Controls.CompactSpaceSize gl1, AtomUI.Desktop.Controls.CompactSpaceSize gl2)
```

## `AtomUI.Desktop.Controls.CompactSpaceUnitType`

```diff
- public enum AtomUI.Desktop.Controls.CompactSpaceUnitType : int
- Auto = 0
- Pixel = 1
- Star = 2
- public CompactSpaceUnitType()
```

## `AtomUI.Desktop.Controls.CompletePopulatedEventArgs`

```diff
- public System.Collections.Generic.IList<AtomUI.Desktop.Controls.IAutoCompleteOption>? Data { get; init; }
+ public System.Collections.Generic.IReadOnlyList<AtomUI.Desktop.Controls.IAutoCompleteOption> Options { get; }
- public CompletePopulatedEventArgs(System.Collections.Generic.IList<AtomUI.Desktop.Controls.IAutoCompleteOption>? data)
+ public CompletePopulatedEventArgs(System.Collections.Generic.IReadOnlyList<AtomUI.Desktop.Controls.IAutoCompleteOption> options)
```

## `AtomUI.Desktop.Controls.CompletePopulatingEventArgs`

```diff
+ public void SetOptions(System.Collections.Generic.IReadOnlyList<AtomUI.Desktop.Controls.IAutoCompleteOption> options)
+ public void SetOptions(System.Threading.Tasks.Task<System.Collections.Generic.IReadOnlyList<AtomUI.Desktop.Controls.IAutoCompleteOption>> options)
```

## `AtomUI.Desktop.Controls.ContextMenu`

```diff
- public static readonly Avalonia.StyledProperty<int> DisplayPageSizeProperty
+ public static readonly Avalonia.StyledProperty<double?> MaxPopupHeightProperty
+ public static readonly Avalonia.StyledProperty<int> MaxVisibleRowsProperty
+ public static readonly Avalonia.StyledProperty<AtomUI.Desktop.Controls.PopupHostMode> PopupHostModeProperty
- public static readonly Avalonia.StyledProperty<bool> ShouldUseOverlayPopupProperty
- public int DisplayPageSize { get; set; }
+ public double? MaxPopupHeight { get; set; }
+ public int MaxVisibleRows { get; set; }
+ public AtomUI.Desktop.Controls.PopupHostMode PopupHostMode { get; set; }
- public bool ShouldUseOverlayPopup { get; set; }
+ protected override void ClearContainerForItemOverride(Avalonia.Controls.Control container)
- protected override void OnInitialized()
```

## `AtomUI.Generated.AtomUIDesktopControls.ControlPackageGroup_48680DBCB13E19E8`

```diff
+ [System.ComponentModel.EditorBrowsableAttribute(System.ComponentModel.EditorBrowsableState.Never)] public sealed class AtomUI.Generated.AtomUIDesktopControls.ControlPackageGroup_48680DBCB13E19E8
```

## `AtomUI.Generated.AtomUIDesktopControls.ControlPackageGroup_B8AB8A36D5138FAA`

```diff
- [System.ComponentModel.EditorBrowsableAttribute(System.ComponentModel.EditorBrowsableState.Never)] public sealed class AtomUI.Generated.AtomUIDesktopControls.ControlPackageGroup_B8AB8A36D5138FAA
```

## `AtomUI.Desktop.Controls.CountBadge`

```diff
+ private protected override AtomUI.Controls.Commons.BadgeAdorner CreateAdorner()
- private protected override AtomUI.Controls.Commons.AbstractCountBadgeAdorner CreateBadgeAdorner()
```

## `AtomUI.Desktop.Controls.DatePicker`

```diff
- protected override Avalonia.Controls.Control CreatePickerPresenter()
+ protected override sealed Avalonia.Controls.Control CreatePickerPresenter()
+ protected override bool HasValueToClear()
- protected override void NotifyPickerClosed()
- protected override void NotifyPickerOpened()
- protected override void NotifyPickerPresenterCleared(Avalonia.Controls.Control pickerPresenter)
- protected override void NotifyPickerPresenterCreated(Avalonia.Controls.Control pickerPresenter)
+ protected override void OnInitialized()
+ private protected override void OnInputTextChanged(AtomUI.Desktop.Controls.TextBox input, string text)
+ protected override void OnPickerClosing()
+ protected override void OnPickerOpening()
- protected override bool ShowClearButtonPredicate()
```

## `AtomUI.Desktop.Controls.Localization.DatePickerLangResourceKind`

```diff
+ InvalidDate = 2
```

## `AtomUI.Desktop.Controls.DateTimeRange`

```diff
+ AtomUI.Desktop.Controls.DateTimeRange -> AtomUI.Controls.Shared
```

## `AtomUI.Desktop.Controls.DateViewer`

```diff
+ public static readonly Avalonia.StyledProperty<bool> IsHeaderVisibleProperty
+ public static readonly Avalonia.StyledProperty<bool?> IsWeekNumberColumnVisibleProperty
- public static readonly Avalonia.StyledProperty<bool> ShowHeaderProperty
- public static readonly Avalonia.StyledProperty<bool> ShowWeekProperty
+ public bool IsHeaderVisible { get; set; }
+ public bool? IsWeekNumberColumnVisible { get; set; }
- public bool ShowHeader { get; set; }
- public bool ShowWeek { get; set; }
```

## `AtomUI.Desktop.Controls.DateViewerHeaderContext`

```diff
+ public bool IsNextNavigationVisible { get; init; }
+ public bool IsNextPeriodButtonVisible { get; }
+ public bool IsPeriodNavigationVisible { get; init; }
+ public bool IsPreviousNavigationVisible { get; init; }
+ public bool IsPreviousPeriodButtonVisible { get; }
- public bool ShowNextNavigation { get; init; }
- public bool ShowPeriodNavigation { get; init; }
- public bool ShowPreviousNavigation { get; init; }
- public DateViewerHeaderContext(System.DateTime DisplayDate, AtomUI.Desktop.Controls.DateViewerPanelKind PanelKind, AtomUI.Desktop.Controls.DateViewerSelectionUnit SelectionUnit, string DisplayText, AtomUI.Desktop.Controls.DateViewerPanelKind ParentPanelKind, int PreviousPage, int PreviousPeriod, int NextPeriod, int NextPage, bool ShowPeriodNavigation, bool ShowPreviousNavigation, bool ShowNextNavigation, System.Windows.Input.ICommand NavigateCommand, System.Windows.Input.ICommand ChangePanelCommand)
+ public DateViewerHeaderContext(System.DateTime DisplayDate, AtomUI.Desktop.Controls.DateViewerPanelKind PanelKind, AtomUI.Desktop.Controls.DateViewerSelectionUnit SelectionUnit, string DisplayText, AtomUI.Desktop.Controls.DateViewerPanelKind ParentPanelKind, int PreviousPage, int PreviousPeriod, int NextPeriod, int NextPage, bool IsPeriodNavigationVisible, bool IsPreviousNavigationVisible, bool IsNextNavigationVisible, System.Windows.Input.ICommand NavigateCommand, System.Windows.Input.ICommand ChangePanelCommand)
- public void Deconstruct(out System.DateTime DisplayDate, out AtomUI.Desktop.Controls.DateViewerPanelKind PanelKind, out AtomUI.Desktop.Controls.DateViewerSelectionUnit SelectionUnit, out string DisplayText, out AtomUI.Desktop.Controls.DateViewerPanelKind ParentPanelKind, out int PreviousPage, out int PreviousPeriod, out int NextPeriod, out int NextPage, out bool ShowPeriodNavigation, out bool ShowPreviousNavigation, out bool ShowNextNavigation, out System.Windows.Input.ICommand NavigateCommand, out System.Windows.Input.ICommand ChangePanelCommand)
+ public void Deconstruct(out System.DateTime DisplayDate, out AtomUI.Desktop.Controls.DateViewerPanelKind PanelKind, out AtomUI.Desktop.Controls.DateViewerSelectionUnit SelectionUnit, out string DisplayText, out AtomUI.Desktop.Controls.DateViewerPanelKind ParentPanelKind, out int PreviousPage, out int PreviousPeriod, out int NextPeriod, out int NextPage, out bool IsPeriodNavigationVisible, out bool IsPreviousNavigationVisible, out bool IsNextNavigationVisible, out System.Windows.Input.ICommand NavigateCommand, out System.Windows.Input.ICommand ChangePanelCommand)
```

## `AtomUI.Desktop.Controls.DateViewerRange`

```diff
- AtomUI.Desktop.Controls.DateViewerRange -> AtomUI.Controls.Shared
```

## `AtomUI.Desktop.Controls.Descriptions`

```diff
+ public static readonly Avalonia.StyledProperty<Avalonia.Data.BindingBase?> ContentBindingProperty
+ public static readonly Avalonia.StyledProperty<Avalonia.Data.BindingBase?> LabelBindingProperty
+ [Avalonia.Data.AssignBindingAttribute] [Avalonia.Metadata.InheritDataTypeFromItemsAttribute("ItemsSource")] public Avalonia.Data.BindingBase? ContentBinding { get; set; }
+ [Avalonia.Data.AssignBindingAttribute] [Avalonia.Metadata.InheritDataTypeFromItemsAttribute("ItemsSource")] public Avalonia.Data.BindingBase? LabelBinding { get; set; }
+ protected override Avalonia.Size MeasureOverride(Avalonia.Size availableSize)
+ protected override void OnTemplateChanged(Avalonia.AvaloniaPropertyChangedEventArgs change)
```

## `AtomUI.Desktop.Controls.Dialog`

```diff
- public static readonly Avalonia.StyledProperty<AtomUI.Desktop.Controls.DialogStandardButton> DefaultStandardButtonProperty
+ public static readonly Avalonia.StyledProperty<AtomUI.Desktop.Controls.DialogStandardButton?> DefaultStandardButtonProperty
- public static readonly Avalonia.StyledProperty<AtomUI.Desktop.Controls.DialogStandardButton> EscapeStandardButtonProperty
+ public static readonly Avalonia.StyledProperty<AtomUI.Desktop.Controls.DialogStandardButton?> EscapeStandardButtonProperty
- public static readonly Avalonia.StyledProperty<AtomUI.Desktop.Controls.DialogStandardButtons> StandardButtonsProperty
+ public static readonly Avalonia.StyledProperty<AtomUI.Desktop.Controls.DialogStandardButton> StandardButtonsProperty
- public AtomUI.Desktop.Controls.DialogStandardButton DefaultStandardButton { get; set; }
+ public AtomUI.Desktop.Controls.DialogStandardButton? DefaultStandardButton { get; set; }
- public Avalonia.IAvaloniaDependencyResolver? DependencyResolver { get; set; }
- public AtomUI.Desktop.Controls.DialogStandardButton EscapeStandardButton { get; set; }
+ public AtomUI.Desktop.Controls.DialogStandardButton? EscapeStandardButton { get; set; }
- public AtomUI.Desktop.Controls.DialogStandardButtons StandardButtons { get; set; }
+ public AtomUI.Desktop.Controls.DialogStandardButton StandardButtons { get; set; }
+ public void AcceptWithResult<T>(T value)
- [System.Runtime.CompilerServices.AsyncStateMachineAttribute(typeof(AtomUI.Desktop.Controls.Dialog.<OpenAsync>d__226))] public System.Threading.Tasks.Task OpenAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken))
+ public System.Threading.Tasks.Task<AtomUI.Desktop.Controls.DialogResult> OpenAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken))
+ [System.Runtime.CompilerServices.AsyncStateMachineAttribute(typeof(AtomUI.Desktop.Controls.Dialog.<OpenAsync>d__226<>))] public System.Threading.Tasks.Task<AtomUI.Desktop.Controls.DialogResult<T>> OpenAsync<T>(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken))
+ public void RejectWithResult<T>(T value)
+ public static System.Threading.Tasks.Task<object?> ShowDialogAsync(System.Func<Avalonia.Controls.Control> createContent, object? dataContext = null, AtomUI.Desktop.Controls.DialogOptions? options = null, Avalonia.Controls.TopLevel? topLevel = null, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken))
- [System.Runtime.CompilerServices.AsyncStateMachineAttribute(typeof(AtomUI.Desktop.Controls.Dialog.<ShowDialogAsync>d__255<,>))] public static System.Threading.Tasks.Task<object?> ShowDialogAsync<TView, TViewModel>(TViewModel? dataContext, AtomUI.Desktop.Controls.DialogOptions? options = null, Avalonia.Controls.TopLevel? topLevel = null, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) where TView : Avalonia.Controls.Control, new()
+ public static System.Threading.Tasks.Task<object?> ShowDialogAsync<TView, TViewModel>(TViewModel? dataContext, AtomUI.Desktop.Controls.DialogOptions? options = null, Avalonia.Controls.TopLevel? topLevel = null, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) where TView : Avalonia.Controls.Control, new()
+ public static System.Threading.Tasks.Task<object?> ShowDialogModalAsync(System.Func<Avalonia.Controls.Control> createContent, object? dataContext = null, AtomUI.Desktop.Controls.DialogOptions? options = null, Avalonia.Controls.TopLevel? topLevel = null, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken))
- [System.Runtime.CompilerServices.AsyncStateMachineAttribute(typeof(AtomUI.Desktop.Controls.Dialog.<ShowDialogModalAsync>d__256<,>))] public static System.Threading.Tasks.Task<object?> ShowDialogModalAsync<TView, TViewModel>(TViewModel? dataContext, AtomUI.Desktop.Controls.DialogOptions? options = null, Avalonia.Controls.TopLevel? topLevel = null, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) where TView : Avalonia.Controls.Control, new()
+ public static System.Threading.Tasks.Task<object?> ShowDialogModalAsync<TView, TViewModel>(TViewModel? dataContext, AtomUI.Desktop.Controls.DialogOptions? options = null, Avalonia.Controls.TopLevel? topLevel = null, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) where TView : Avalonia.Controls.Control, new()
+ [System.Runtime.CompilerServices.AsyncStateMachineAttribute(typeof(AtomUI.Desktop.Controls.Dialog.<ShowOnceAsync>d__255))] private protected System.Threading.Tasks.Task<object?> ShowOnceAsync(Avalonia.Controls.Panel layer, object? dataContext, System.Threading.CancellationToken cancellationToken)
```

## `AtomUI.Desktop.Controls.DialogButton`

```diff
+ public static readonly Avalonia.StyledProperty<AtomUI.Desktop.Controls.DialogButtonRole> RoleProperty
+ public static readonly Avalonia.StyledProperty<AtomUI.Desktop.Controls.DialogStandardButton?> StandardButtonTypeProperty
- public bool IsDefaultConfirmButton { get; set; }
- public bool IsDefaultEscapeButton { get; set; }
```

## `AtomUI.Desktop.Controls.DialogButtonBox`

```diff
- public static readonly Avalonia.StyledProperty<AtomUI.Desktop.Controls.DialogStandardButton> DefaultStandardButtonProperty
+ public static readonly Avalonia.StyledProperty<AtomUI.Desktop.Controls.DialogStandardButton?> DefaultStandardButtonProperty
- public static readonly Avalonia.StyledProperty<AtomUI.Desktop.Controls.DialogStandardButton> EscapeStandardButtonProperty
+ public static readonly Avalonia.StyledProperty<AtomUI.Desktop.Controls.DialogStandardButton?> EscapeStandardButtonProperty
- public static readonly Avalonia.StyledProperty<AtomUI.Desktop.Controls.DialogStandardButtons> StandardButtonsProperty
+ public static readonly Avalonia.StyledProperty<AtomUI.Desktop.Controls.DialogStandardButton> StandardButtonsProperty
- public AtomUI.Desktop.Controls.DialogStandardButton DefaultStandardButton { get; set; }
+ public AtomUI.Desktop.Controls.DialogStandardButton? DefaultStandardButton { get; set; }
- public AtomUI.Desktop.Controls.DialogStandardButton EscapeStandardButton { get; set; }
+ public AtomUI.Desktop.Controls.DialogStandardButton? EscapeStandardButton { get; set; }
- public AtomUI.Desktop.Controls.DialogStandardButtons StandardButtons { get; set; }
+ public AtomUI.Desktop.Controls.DialogStandardButton StandardButtons { get; set; }
+ protected override Avalonia.Size MeasureOverride(Avalonia.Size availableSize)
```

## `AtomUI.Desktop.Controls.DialogOptions`

```diff
- public AtomUI.Desktop.Controls.DialogStandardButton DefaultStandardButton { get; init; }
+ public AtomUI.Desktop.Controls.DialogStandardButton? DefaultStandardButton { get; init; }
+ public AtomUI.Desktop.Controls.DialogStandardButton? EscapeStandardButton { get; init; }
- public bool IsMotionEnabled { get; init; }
+ public bool? IsMotionEnabled { get; init; }
- public AtomUI.Desktop.Controls.DialogStandardButtons StandardButtons { get; init; }
+ public AtomUI.Desktop.Controls.DialogStandardButton StandardButtons { get; init; }
```

## `AtomUI.Desktop.Controls.DialogResult`

```diff
+ public sealed record AtomUI.Desktop.Controls.DialogResult : System.IEquatable<AtomUI.Desktop.Controls.DialogResult>
+ public bool IsAccepted { get; }
+ public bool IsRejected { get; }
+ public AtomUI.Desktop.Controls.DialogCloseReason Reason { get; init; }
+ public object? Value { get; init; }
+ public DialogResult(AtomUI.Desktop.Controls.DialogCloseReason Reason, object? Value)
+ public void Deconstruct(out AtomUI.Desktop.Controls.DialogCloseReason Reason, out object? Value)
+ public bool Equals(AtomUI.Desktop.Controls.DialogResult? other)
+ public override bool Equals(object? obj)
+ public override int GetHashCode()
+ public override string ToString()
+ public static bool operator ==(AtomUI.Desktop.Controls.DialogResult? left, AtomUI.Desktop.Controls.DialogResult? right)
+ public static bool operator !=(AtomUI.Desktop.Controls.DialogResult? left, AtomUI.Desktop.Controls.DialogResult? right)
+ public AtomUI.Desktop.Controls.DialogResult <Clone>$()
```

## `AtomUI.Desktop.Controls.DialogResult<T>`

```diff
+ public sealed record AtomUI.Desktop.Controls.DialogResult<T> : System.IEquatable<AtomUI.Desktop.Controls.DialogResult<T>>
+ public bool IsAccepted { get; }
+ public bool IsRejected { get; }
+ public AtomUI.Desktop.Controls.DialogCloseReason Reason { get; init; }
+ public T? Value { get; init; }
+ public DialogResult(AtomUI.Desktop.Controls.DialogCloseReason Reason, T? Value)
+ public void Deconstruct(out AtomUI.Desktop.Controls.DialogCloseReason Reason, out T? Value)
+ public bool Equals(AtomUI.Desktop.Controls.DialogResult<T>? other)
+ public override bool Equals(object? obj)
+ public override int GetHashCode()
+ public override string ToString()
+ public static bool operator ==(AtomUI.Desktop.Controls.DialogResult<T>? left, AtomUI.Desktop.Controls.DialogResult<T>? right)
+ public static bool operator !=(AtomUI.Desktop.Controls.DialogResult<T>? left, AtomUI.Desktop.Controls.DialogResult<T>? right)
+ public AtomUI.Desktop.Controls.DialogResult<T> <Clone>$()
```

## `AtomUI.Desktop.Controls.DialogStandardButton`

```diff
- NoButton = 0
+ None = 0
+ OkCancel = 9
+ RetryCancel = 131080
+ SaveCancel = 12
+ YesNo = 20480
+ YesNoCancel = 20488
```

## `AtomUI.Desktop.Controls.DialogStandardButtons`

```diff
- public readonly readonly struct AtomUI.Desktop.Controls.DialogStandardButtons : System.IEquatable<AtomUI.Desktop.Controls.DialogStandardButtons>
- public AtomUI.Desktop.Controls.DialogStandardButton ButtonFlags { get; }
- public int Count { get; }
- public DialogStandardButtons()
- public DialogStandardButtons(AtomUI.Desktop.Controls.DialogStandardButton buttonFlags)
- public bool Equals(AtomUI.Desktop.Controls.DialogStandardButtons other)
- public override bool Equals(object? obj)
- public override int GetHashCode()
- public bool HasFlag(AtomUI.Desktop.Controls.DialogStandardButton flag)
- public static AtomUI.Desktop.Controls.DialogStandardButtons Parse(string s)
- public override string ToString()
- public static bool operator ==(AtomUI.Desktop.Controls.DialogStandardButtons left, AtomUI.Desktop.Controls.DialogStandardButtons right)
- public static implicit operator AtomUI.Desktop.Controls.DialogStandardButtons(AtomUI.Desktop.Controls.DialogStandardButton flags)
- public static bool operator !=(AtomUI.Desktop.Controls.DialogStandardButtons left, AtomUI.Desktop.Controls.DialogStandardButtons right)
```

## `AtomUI.Desktop.Controls.DotBadge`

```diff
+ private protected override AtomUI.Controls.Commons.BadgeAdorner CreateAdorner()
- private protected override AtomUI.Controls.Commons.AbstractDotBadgeAdorner CreateDotBadgeAdorner()
```
