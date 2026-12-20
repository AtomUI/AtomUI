# `AtomUI.Desktop.Controls.dll` · API · NotificationCard – RangeInfoPickerInput

[API index · 变更索引](overview.md)

`-` 6.3.5 · `+` 6.4.0-preview.1 · `net8.0` · `net10.0` · `net11.0`

## `AtomUI.Desktop.Controls.NotificationCard`

```diff
+ public static readonly Avalonia.StyledProperty<bool> IsCloseRequestedProperty
- public static readonly Avalonia.StyledProperty<bool> IsClosedProperty
+ public static readonly Avalonia.DirectProperty<AtomUI.Desktop.Controls.NotificationCard, bool> IsClosedProperty
+ public static readonly Avalonia.StyledProperty<bool> IsProgressBarEnabledProperty
- public static readonly Avalonia.StyledProperty<bool> IsShowProgressProperty
+ public bool IsCloseRequested { get; set; }
- public bool IsClosed { get; set; }
+ public bool IsClosed { get; private set; }
+ public bool IsProgressBarEnabled { get; set; }
- public bool IsShowProgress { get; set; }
- public NotificationCard(AtomUI.Desktop.Controls.WindowNotificationManager manager)
+ protected override void OnPointerCaptureLost(Avalonia.Input.PointerCaptureLostEventArgs e)
+ protected override void OnPointerMoved(Avalonia.Input.PointerEventArgs e)
+ protected override void OnPointerPressed(Avalonia.Input.PointerPressedEventArgs e)
+ protected override void OnPointerReleased(Avalonia.Input.PointerReleasedEventArgs e)
```

## `AtomUI.Desktop.Controls.NumericUpDown`

```diff
- [AtomUI.Theme.SemanticPartAttribute("clear", SelectorClass = "semantic-clear", SelectorRoute = "/template/ .semantic-clear", ContractType = typeof(Avalonia.Controls.Button), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("input", SelectorClass = "semantic-input", ContractType = typeof(AtomUI.Desktop.Controls.TextBox), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("prefix", SelectorClass = "semantic-prefix", SelectorRoute = "/template/ .semantic-scope-spinner >> .semantic-prefix", ContractType = typeof(Avalonia.Controls.Presenters.ContentPresenter), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("suffix", SelectorClass = "semantic-suffix", SelectorRoute = "/template/ .semantic-suffix", ContractType = typeof(Avalonia.Controls.StackPanel), Since = "6.2.0")] public class AtomUI.Desktop.Controls.NumericUpDown : AtomUI.Controls.AbstractNumericUpDown, AtomUI.Controls.ICustomizableSizeTypeAware, AtomUI.Controls.IInputControlStyleVariantAware, AtomUI.Controls.IMotionAwareControl, AtomUI.Desktop.Controls.ICompactSpaceAware
+ [AtomUI.Theme.SemanticPartAttribute("clear", SelectorClass = "semantic-clear", SelectorRoute = "/template/ .semantic-clear", ContractType = typeof(Avalonia.Controls.Button), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("input", SelectorClass = "semantic-input", ContractType = typeof(AtomUI.Desktop.Controls.TextBox), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("prefix", SelectorClass = "semantic-prefix", ContractType = typeof(Avalonia.Controls.Presenters.ContentPresenter), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("suffix", SelectorClass = "semantic-suffix", ContractType = typeof(Avalonia.Controls.Presenters.ContentPresenter), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("suffixGroup", SelectorClass = "semantic-suffix-group", ContractType = typeof(Avalonia.Controls.StackPanel), Since = "6.4.0")] public class AtomUI.Desktop.Controls.NumericUpDown : AtomUI.Controls.AbstractNumericUpDown, AtomUI.Controls.ICustomizableSizeTypeAware, AtomUI.Controls.IInputAffixes, AtomUI.Controls.IInputControlStyleVariantAware, AtomUI.Controls.IMotionAwareControl, AtomUI.Desktop.Controls.ICompactSpaceAware
+ public static readonly Avalonia.StyledProperty<AtomUI.Controls.IIconTemplate?> ClearIconTemplateProperty
- public static readonly Avalonia.StyledProperty<bool> IsAllowClearProperty
+ public static readonly Avalonia.StyledProperty<bool> IsClearButtonEnabledProperty
+ public static readonly Avalonia.StyledProperty<bool> IsCustomFontSizeProperty
- public static readonly Avalonia.StyledProperty<bool> IsStringModeProperty
- public static readonly Avalonia.StyledProperty<AtomUI.Controls.InputControlStatus> StatusProperty
- public static readonly Avalonia.StyledProperty<string?> StringValueProperty
+ public AtomUI.Controls.IIconTemplate? ClearIconTemplate { get; set; }
- public object? InnerLeftContentTemplate { get; set; }
+ public Avalonia.Controls.Templates.IDataTemplate? InnerLeftContentTemplate { get; set; }
- public object? InnerRightContentTemplate { get; set; }
+ public Avalonia.Controls.Templates.IDataTemplate? InnerRightContentTemplate { get; set; }
- public bool IsAllowClear { get; set; }
+ public bool IsClearButtonEnabled { get; set; }
- public bool IsStringMode { get; set; }
- public object? LeftAddOnTemplate { get; set; }
+ public Avalonia.Controls.Templates.IDataTemplate? LeftAddOnTemplate { get; set; }
- public object? RightAddOnTemplate { get; set; }
+ public Avalonia.Controls.Templates.IDataTemplate? RightAddOnTemplate { get; set; }
- public AtomUI.Controls.InputControlStatus Status { get; set; }
- public string? StringValue { get; set; }
+ private object? AtomUI.Controls.IInputAffixes.get_InnerLeftContent()
+ private object? AtomUI.Controls.IInputAffixes.get_InnerRightContent()
+ private void AtomUI.Controls.IInputAffixes.set_InnerLeftContent(object? value)
+ private void AtomUI.Controls.IInputAffixes.set_InnerRightContent(object? value)
- protected override void NotifyClearFormValue()
- protected override decimal? NotifyGetFormValue()
- protected override void NotifySetFormValue(decimal? value)
- protected override void NotifyValidateStatus(AtomUI.Controls.FormValidateStatus status)
- protected override void OnInitialized()
- protected override void OnKeyDown(Avalonia.Input.KeyEventArgs e)
- protected override void OnTextChanged(string? oldValue, string? newValue)
- protected override void OnValueChanged(decimal? oldValue, decimal? newValue)
```

## `AtomUI.Theme.Styling.NumericUpDownSuffixGroupStyle`

```diff
+ public sealed class AtomUI.Theme.Styling.NumericUpDownSuffixGroupStyle : Avalonia.Styling.Style
+ public NumericUpDownSuffixGroupStyle()
```

## `AtomUI.Desktop.Controls.NumericUpDownToken`

```diff
+ public AtomUI.OutlineEdges OutlineEdges { get; set; }
+ public AtomUI.OutlineVisibility OutlineVisibility { get; set; }
```

## `AtomUI.Desktop.Controls.OtpLineEdit`

```diff
- [AtomUI.Theme.SemanticPartAttribute("cell", SelectorClass = "semantic-cell", SelectorRoute = "/template/ .semantic-cell-list > .semantic-scope-cell > .semantic-cell", ContractType = typeof(Avalonia.Controls.ContentControl), Cardinality = AtomUI.Theme.SemanticPartCardinality.Multiple, Since = "6.2.0", RuntimeCreated = true)] [AtomUI.Theme.SemanticPartAttribute("cellList", SelectorClass = "semantic-cell-list", SelectorRoute = "/template/ .semantic-cell-list", ContractType = typeof(Avalonia.Controls.ItemsControl), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("separator", SelectorClass = "semantic-separator", SelectorRoute = "/template/ .semantic-cell-list > .semantic-scope-cell > .semantic-separator", ContractType = typeof(Avalonia.Controls.Border), Cardinality = AtomUI.Theme.SemanticPartCardinality.Multiple, Since = "6.2.0", RuntimeCreated = true)] public class AtomUI.Desktop.Controls.OtpLineEdit : AtomUI.Controls.AbstractOtpInput, AtomUI.Controls.ICustomizableSizeTypeAware, AtomUI.Controls.IFormItemFeedbackAware, AtomUI.Controls.IInputControlStyleVariantAware, AtomUI.Controls.IMotionAwareControl
+ [AtomUI.Theme.SemanticPartAttribute("cell", SelectorClass = "semantic-cell", SelectorRoute = "/template/ .semantic-cell-list >> .semantic-scope-cell > .semantic-cell", ContractType = typeof(Avalonia.Controls.ContentControl), Cardinality = AtomUI.Theme.SemanticPartCardinality.Multiple, Since = "6.2.0", RuntimeCreated = true)] [AtomUI.Theme.SemanticPartAttribute("cellList", SelectorClass = "semantic-cell-list", SelectorRoute = "/template/ .semantic-cell-list", ContractType = typeof(Avalonia.Controls.ItemsControl), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("separator", SelectorClass = "semantic-separator", SelectorRoute = "/template/ .semantic-cell-list >> .semantic-scope-cell > .semantic-separator", ContractType = typeof(Avalonia.Controls.Border), Cardinality = AtomUI.Theme.SemanticPartCardinality.Multiple, Since = "6.2.0", RuntimeCreated = true)] public class AtomUI.Desktop.Controls.OtpLineEdit : AtomUI.Controls.AbstractOtpInput, AtomUI.Controls.ICustomizableSizeTypeAware, AtomUI.Controls.IFormItemFeedbackAware, AtomUI.Controls.IInputControlStyleVariantAware, AtomUI.Controls.IMotionAwareControl
+ public static readonly Avalonia.StyledProperty<Avalonia.Controls.Templates.IDataTemplate?> CellTemplateProperty
- public static readonly Avalonia.StyledProperty<System.Func<string, string>?> FormatterProperty
- public static readonly Avalonia.StyledProperty<AtomUI.Desktop.Controls.OtpLineEditInputMode> InputModeProperty
- public static readonly Avalonia.StyledProperty<bool> IsAllowClearProperty
+ public static readonly Avalonia.StyledProperty<bool> IsClearButtonEnabledProperty
- public static readonly Avalonia.StyledProperty<bool> IsMaskedProperty
- public static readonly Avalonia.StyledProperty<bool> IsReadOnlyProperty
- public static readonly Avalonia.StyledProperty<int> LengthProperty
- public static readonly Avalonia.StyledProperty<char> MaskCharProperty
- public static readonly Avalonia.StyledProperty<AtomUI.Controls.InputControlStatus> StatusProperty
- public static readonly Avalonia.StyledProperty<string?> TextProperty
+ public Avalonia.Controls.Templates.IDataTemplate? CellTemplate { get; set; }
- public System.Func<string, string>? Formatter { get; set; }
- public AtomUI.Desktop.Controls.OtpLineEditInputMode InputMode { get; set; }
- public bool IsAllowClear { get; set; }
+ public bool IsClearButtonEnabled { get; set; }
- public bool IsMasked { get; set; }
- public bool IsReadOnly { get; set; }
- public int Length { get; set; }
- public char MaskChar { get; set; }
- public AtomUI.Controls.InputControlStatus Status { get; set; }
- public string? Text { get; set; }
- public event System.EventHandler<AtomUI.Desktop.Controls.OtpLineEditCompletedEventArgs>? Completed
- public void Clear()
- protected override int NormalizeLength(int length)
- protected override void OnGotFocus(Avalonia.Input.FocusChangedEventArgs e)
- protected override void OnInitialized()
- protected override void OnKeyDown(Avalonia.Input.KeyEventArgs e)
+ protected override void OnPointerPressed(Avalonia.Input.PointerPressedEventArgs e)
+ protected override void OnTemplateChanged(Avalonia.AvaloniaPropertyChangedEventArgs e)
- protected override void OnTextInput(Avalonia.Input.TextInputEventArgs e)
```

## `AtomUI.Desktop.Controls.OtpLineEditCellContext`

```diff
+ public sealed class AtomUI.Desktop.Controls.OtpLineEditCellContext : System.ComponentModel.INotifyPropertyChanged
+ public int CellIndex { get; }
+ public string? DisplayText { get; internal set; }
+ public bool IsActive { get; internal set; }
+ public bool IsInputTarget { get; internal set; }
+ public string? PlaceholderText { get; internal set; }
+ public int VisualIndex { get; internal set; }
+ public event System.ComponentModel.PropertyChangedEventHandler? PropertyChanged
```

## `AtomUI.Desktop.Controls.OtpLineEditCellInfo`

```diff
- public sealed class AtomUI.Desktop.Controls.OtpLineEditCellInfo : System.ComponentModel.INotifyPropertyChanged
- public string? DisplayText { get; internal set; }
- public AtomUI.Controls.InputControlStatus EffectiveStatus { get; internal set; }
- public bool IsActive { get; internal set; }
- public bool IsInputTarget { get; internal set; }
- public bool IsMotionEnabled { get; internal set; }
- public bool IsSeparatorVisible { get; internal set; }
- public string? PlaceholderText { get; internal set; }
- public object? Separator { get; internal set; }
- public Avalonia.Controls.Templates.IDataTemplate? SeparatorTemplate { get; internal set; }
- public AtomUI.CustomizableSizeType SizeType { get; internal set; }
- public AtomUI.Controls.InputControlStyleVariant StyleVariant { get; internal set; }
- public event System.ComponentModel.PropertyChangedEventHandler? PropertyChanged
- public OtpLineEditCellInfo()
```

## `AtomUI.Theme.Styling.OtpLineEditCellStyle`

```diff
+ public int? CellIndex { get; set; }
```

## `AtomUI.Desktop.Controls.Pagination`

```diff
- public static readonly Avalonia.StyledProperty<bool> IsShowTotalInfoProperty
+ public static readonly Avalonia.StyledProperty<bool> IsTotalInfoVisibleProperty
+ public static readonly Avalonia.StyledProperty<string?> PageTextProperty
+ public static readonly Avalonia.StyledProperty<string?> TotalInfoFormatProperty
- public static readonly Avalonia.StyledProperty<string?> TotalInfoTemplateProperty
+ public static readonly Avalonia.DirectProperty<AtomUI.Desktop.Controls.Pagination, string?> TotalInfoTextProperty
- public bool IsShowTotalInfo { get; set; }
+ public bool IsTotalInfoVisible { get; set; }
+ public string? TotalInfoFormat { get; set; }
- public string? TotalInfoTemplate { get; set; }
- public string? TotalInfoText { get; set; }
+ public string? TotalInfoText { get; }
- protected override void NotifyPageConditionChanged(int currentPage, int pageCount, int pageSize, long total)
+ protected override void OnPageStateChanged()
```

## `AtomUI.Desktop.Controls.Popup`

```diff
- public static readonly Avalonia.StyledProperty<bool> IsInteractionEffectEnabledProperty
+ public static readonly Avalonia.StyledProperty<bool> IsVisualFeedbackEnabledProperty
+ public static readonly Avalonia.StyledProperty<Avalonia.Controls.PlacementMode> PlacementProperty
+ public static readonly Avalonia.StyledProperty<AtomUI.Desktop.Controls.PopupPlacementStrategy> PlacementStrategyProperty
- public static readonly Avalonia.StyledProperty<Avalonia.Controls.PlacementMode?> RequestedPlacementProperty
- public bool IsInteractionEffectEnabled { get; set; }
+ public bool IsVisualFeedbackEnabled { get; set; }
+ public Avalonia.Controls.PlacementMode Placement { get; set; }
+ public AtomUI.Desktop.Controls.PopupPlacementStrategy PlacementStrategy { get; set; }
- public Avalonia.Controls.PlacementMode? RequestedPlacement { get; set; }
```

## `AtomUI.Desktop.Controls.PopupConfirm`

```diff
- [AtomUI.Theme.SemanticPartAttribute("popup.actions", SelectorClass = "semantic-popup-actions", SelectorRoute = ">> .semantic-popup-root >> .semantic-popup-actions", CrossVisualRoot = true, RuntimeCreated = true, ContractType = typeof(Avalonia.Controls.StackPanel), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("popup.arrow", SelectorClass = "semantic-popup-arrow", SelectorRoute = ">> .semantic-popup-root >> .semantic-popup-arrow", CrossVisualRoot = true, RuntimeCreated = true, ContractType = typeof(AtomUI.Controls.ArrowIndicator), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("popup.container", SelectorClass = "semantic-popup-container", SelectorRoute = ">> .semantic-popup-root >> .semantic-popup-container", CrossVisualRoot = true, RuntimeCreated = true, ContractType = typeof(Avalonia.Controls.Border), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("popup.content", SelectorClass = "semantic-popup-content", SelectorRoute = ">> .semantic-popup-root >> .semantic-popup-content", CrossVisualRoot = true, RuntimeCreated = true, ContractType = typeof(Avalonia.Controls.Presenters.ContentPresenter), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("popup.description", SelectorClass = "semantic-popup-description", SelectorRoute = ">> .semantic-popup-root >> .semantic-popup-description", CrossVisualRoot = true, RuntimeCreated = true, ContractType = typeof(Avalonia.Controls.Presenters.ContentPresenter), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("popup.icon", SelectorClass = "semantic-popup-icon", SelectorRoute = ">> .semantic-popup-root >> .semantic-popup-icon", CrossVisualRoot = true, RuntimeCreated = true, ContractType = typeof(AtomUI.Controls.IconPresenter), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("popup.root", SelectorClass = "semantic-popup-root", SelectorRoute = ">> .semantic-popup-root", CrossVisualRoot = true, RuntimeCreated = true, ContractType = typeof(AtomUI.Desktop.Controls.FlyoutPresenter), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("popup.title", SelectorClass = "semantic-popup-title", SelectorRoute = ">> .semantic-popup-root >> .semantic-popup-title", CrossVisualRoot = true, RuntimeCreated = true, ContractType = typeof(Avalonia.Controls.TextBlock), Since = "6.2.0")] public class AtomUI.Desktop.Controls.PopupConfirm : AtomUI.Desktop.Controls.FlyoutHost
+ [AtomUI.Theme.SemanticPartAttribute("popup.actions", SelectorClass = "semantic-popup-actions", SelectorRoute = ">> .semantic-popup-root >> .semantic-popup-actions", CrossVisualRoot = true, RuntimeCreated = true, ContractType = typeof(Avalonia.Controls.StackPanel), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("popup.arrow", SelectorClass = "semantic-popup-arrow", SelectorRoute = ">> .semantic-popup-root >> .semantic-popup-arrow", CrossVisualRoot = true, RuntimeCreated = true, ContractType = typeof(AtomUI.Controls.ArrowIndicator), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("popup.container", SelectorClass = "semantic-popup-container", SelectorRoute = ">> .semantic-popup-root >> .semantic-popup-container", CrossVisualRoot = true, RuntimeCreated = true, ContractType = typeof(Avalonia.Controls.Border), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("popup.content", SelectorClass = "semantic-popup-content", SelectorRoute = ">> .semantic-popup-root >> .semantic-popup-content", CrossVisualRoot = true, RuntimeCreated = true, ContractType = typeof(Avalonia.Controls.Presenters.ContentPresenter), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("popup.description", SelectorClass = "semantic-popup-description", SelectorRoute = ">> .semantic-popup-root >> .semantic-popup-description", CrossVisualRoot = true, RuntimeCreated = true, ContractType = typeof(Avalonia.Controls.Presenters.ContentPresenter), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("popup.icon", SelectorClass = "semantic-popup-icon", SelectorRoute = ">> .semantic-popup-root >> .semantic-popup-icon", CrossVisualRoot = true, RuntimeCreated = true, ContractType = typeof(AtomUI.Controls.IconPresenter), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("popup.root", SelectorClass = "semantic-popup-root", SelectorRoute = ">> .semantic-popup-root", CrossVisualRoot = true, RuntimeCreated = true, ContractType = typeof(AtomUI.Desktop.Controls.FlyoutPresenter), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("popup.title", SelectorClass = "semantic-popup-title", SelectorRoute = ">> .semantic-popup-root >> .semantic-popup-title", CrossVisualRoot = true, RuntimeCreated = true, ContractType = typeof(Avalonia.Controls.Presenters.ContentPresenter), Since = "6.2.0")] public class AtomUI.Desktop.Controls.PopupConfirm : AtomUI.Desktop.Controls.FlyoutHost
- public static readonly Avalonia.StyledProperty<string> CancelTextProperty
+ public static readonly Avalonia.StyledProperty<string?> CancelTextProperty
- public static readonly Avalonia.StyledProperty<object?> ConfirmContentProperty
- public static readonly Avalonia.StyledProperty<Avalonia.Controls.Templates.IDataTemplate?> ConfirmContentTemplateProperty
+ public static readonly Avalonia.StyledProperty<object?> DescriptionProperty
+ public static readonly Avalonia.StyledProperty<Avalonia.Controls.Templates.IDataTemplate?> DescriptionTemplateProperty
+ public static readonly Avalonia.StyledProperty<bool> IsCancelButtonVisibleProperty
- public static readonly Avalonia.StyledProperty<bool> IsShowCancelButtonProperty
- public static readonly Avalonia.StyledProperty<string> OkTextProperty
+ public static readonly Avalonia.StyledProperty<string?> OkTextProperty
- public static readonly Avalonia.StyledProperty<string> TitleProperty
+ public static readonly Avalonia.StyledProperty<object?> TitleProperty
+ public static readonly Avalonia.StyledProperty<Avalonia.Controls.Templates.IDataTemplate?> TitleTemplateProperty
- public string CancelText { get; set; }
+ public string? CancelText { get; set; }
- [Avalonia.Metadata.DependsOnAttribute("ConfirmContentTemplate")] public object? ConfirmContent { get; set; }
- public Avalonia.Controls.Templates.IDataTemplate? ConfirmContentTemplate { get; set; }
+ [Avalonia.Metadata.DependsOnAttribute("DescriptionTemplate")] public object? Description { get; set; }
+ public Avalonia.Controls.Templates.IDataTemplate? DescriptionTemplate { get; set; }
+ public bool IsCancelButtonVisible { get; set; }
- public bool IsShowCancelButton { get; set; }
- public string OkText { get; set; }
+ public string? OkText { get; set; }
- public string Title { get; set; }
+ [Avalonia.Metadata.DependsOnAttribute("TitleTemplate")] public object? Title { get; set; }
+ public Avalonia.Controls.Templates.IDataTemplate? TitleTemplate { get; set; }
+ protected override void OnPropertyChanged(Avalonia.AvaloniaPropertyChangedEventArgs change)
```

## `AtomUI.Desktop.Controls.PopupHostMode`

```diff
+ public enum AtomUI.Desktop.Controls.PopupHostMode : int
+ Native = 1
+ Overlay = 0
+ public PopupHostMode()
```

## `AtomUI.Desktop.Controls.PopupPlacementStrategy`

```diff
+ public enum AtomUI.Desktop.Controls.PopupPlacementStrategy : int
+ Enhanced = 0
+ Native = 1
+ public PopupPlacementStrategy()
```

## `AtomUI.Desktop.Controls.RangeDatePicker`

```diff
+ public static readonly Avalonia.StyledProperty<System.DateTime?> DefaultEndDateTimeProperty
+ public static readonly Avalonia.StyledProperty<AtomUI.Desktop.Controls.DateTimeRange?> DefaultRangeProperty
+ public static readonly Avalonia.StyledProperty<System.DateTime?> DefaultStartDateTimeProperty
+ public static readonly Avalonia.StyledProperty<System.DateTime?> EndDateTimeProperty
- public static readonly Avalonia.StyledProperty<System.DateTime?> RangeEndSelectedDateProperty
- public static readonly Avalonia.StyledProperty<System.DateTime?> RangeStartSelectedDateProperty
+ public static readonly Avalonia.StyledProperty<AtomUI.Desktop.Controls.DateTimeRange?> SelectedRangeProperty
+ public static readonly Avalonia.StyledProperty<System.DateTime?> StartDateTimeProperty
+ public System.DateTime? DefaultEndDateTime { get; set; }
+ public AtomUI.Desktop.Controls.DateTimeRange? DefaultRange { get; set; }
+ public System.DateTime? DefaultStartDateTime { get; set; }
+ public System.DateTime? EndDateTime { get; set; }
- public System.DateTime? RangeEndDefaultDate { get; set; }
- public System.DateTime? RangeEndSelectedDate { get; set; }
- public System.DateTime? RangeStartDefaultDate { get; set; }
- public System.DateTime? RangeStartSelectedDate { get; set; }
+ public AtomUI.Desktop.Controls.DateTimeRange? SelectedRange { get; set; }
+ public System.DateTime? StartDateTime { get; set; }
+ public void ClearEndpoint(AtomUI.Desktop.Controls.RangeEndpoint? endpoint)
- protected override Avalonia.Controls.Control CreatePickerPresenter()
+ protected override sealed Avalonia.Controls.Control CreatePickerPresenter()
+ protected override bool HasValueToClear()
- protected override Avalonia.Size MeasureOverride(Avalonia.Size availableSize)
- protected override void NotifyFlyoutAboutToClose(bool selectedIsValid)
- protected override void NotifyPickerClosed()
- protected override void NotifyPickerOpened()
- protected override void NotifyPickerPresenterCleared(Avalonia.Controls.Control pickerPresenter)
- protected override void NotifyPickerPresenterCreated(Avalonia.Controls.Control pickerPresenter)
- protected override void NotifyRangeActivatedPartChanged()
+ protected override void OnActiveEndpointChanged(AtomUI.Desktop.Controls.RangeEndpoint endpoint)
- protected override void OnAttachedToLogicalTree(Avalonia.LogicalTree.LogicalTreeAttachmentEventArgs e)
+ protected override void OnInitialized()
+ private protected override void OnInputTextChanged(AtomUI.Desktop.Controls.TextBox input, string text)
+ protected override void OnPickerClosing()
+ protected override void OnPickerOpening()
+ public void ResetEndpoint(AtomUI.Desktop.Controls.RangeEndpoint? endpoint)
- protected override bool ShowClearButtonPredicate()
```

## `AtomUI.Desktop.Controls.RangeDateViewer`

```diff
+ public static readonly Avalonia.StyledProperty<bool> IsHeaderVisibleProperty
+ public static readonly Avalonia.StyledProperty<bool?> IsWeekNumberColumnVisibleProperty
- public static readonly Avalonia.StyledProperty<bool> ShowHeaderProperty
- public static readonly Avalonia.StyledProperty<bool> ShowWeekProperty
- public static readonly Avalonia.StyledProperty<AtomUI.Desktop.Controls.DateViewerRange?> ValueProperty
+ public static readonly Avalonia.StyledProperty<AtomUI.Desktop.Controls.DateTimeRange?> ValueProperty
+ public bool IsHeaderVisible { get; set; }
+ public bool? IsWeekNumberColumnVisible { get; set; }
- public bool ShowHeader { get; set; }
- public bool ShowWeek { get; set; }
- public AtomUI.Desktop.Controls.DateViewerRange? Value { get; set; }
+ public AtomUI.Desktop.Controls.DateTimeRange? Value { get; set; }
```

## `AtomUI.Desktop.Controls.RangeDateViewerSelectedEventArgs`

```diff
- public AtomUI.Desktop.Controls.DateViewerRange Value { get; }
+ public AtomUI.Desktop.Controls.DateTimeRange Value { get; }
+ public RangeDateViewerSelectedEventArgs(AtomUI.Desktop.Controls.DateTimeRange value, System.DateTime selectedValue, AtomUI.Desktop.Controls.DateViewerSelectionUnit unit)
- public RangeDateViewerSelectedEventArgs(AtomUI.Desktop.Controls.DateViewerRange value, System.DateTime selectedValue, AtomUI.Desktop.Controls.DateViewerSelectionUnit unit)
```

## `AtomUI.Desktop.Controls.RangeDateViewerValueChangedEventArgs`

```diff
- public AtomUI.Desktop.Controls.DateViewerRange? OldValue { get; }
+ public AtomUI.Desktop.Controls.DateTimeRange? OldValue { get; }
- public AtomUI.Desktop.Controls.DateViewerRange? Value { get; }
+ public AtomUI.Desktop.Controls.DateTimeRange? Value { get; }
+ public RangeDateViewerValueChangedEventArgs(AtomUI.Desktop.Controls.DateTimeRange? oldValue, AtomUI.Desktop.Controls.DateTimeRange? value)
- public RangeDateViewerValueChangedEventArgs(AtomUI.Desktop.Controls.DateViewerRange? oldValue, AtomUI.Desktop.Controls.DateViewerRange? value)
```

## `AtomUI.Desktop.Controls.RangeEndpoint`

```diff
+ public enum AtomUI.Desktop.Controls.RangeEndpoint : int
+ End = 2
+ None = 0
+ Start = 1
+ public RangeEndpoint()
```

## `AtomUI.Desktop.Controls.Primitives.RangeInfoPickerInput`

```diff
- private protected Avalonia.Controls.PathIcon? RangePickerArrow
- private protected Avalonia.Controls.Shapes.Rectangle? RangePickerIndicator
- private protected AtomUI.Desktop.Controls.TextBox? SecondaryInfoInputBox
- private protected AtomUI.Desktop.Controls.TextBox? ActivatedInputBox { get; }
+ protected AtomUI.Desktop.Controls.TextBox? ActiveInputBox { get; }
+ protected AtomUI.Desktop.Controls.TextBox? SecondaryInputBox { get; private set; }
+ private protected override void AttachTemplateHandlers()
- protected override void ConfigureIsClearButtonVisible()
+ private protected override void ConfigurePickerPopup()
+ private protected override void DetachTemplateHandlers()
- protected override Avalonia.Size MeasureOverride(Avalonia.Size availableSize)
- protected override void NotifyFlyoutAboutToClose(bool selectedIsValid)
- protected virtual void NotifyRangeActivatedPartChanged()
+ protected virtual void OnActiveEndpointChanged(AtomUI.Desktop.Controls.RangeEndpoint endpoint)
+ private protected override void OnInputTextChanged(AtomUI.Desktop.Controls.TextBox input, string text)
+ protected override void OnPickerClosing()
- protected override void OnPointerReleased(Avalonia.Input.PointerReleasedEventArgs args)
+ private protected override void OpenPickerFromPointer(Avalonia.Input.PointerReleasedEventArgs args)
```
