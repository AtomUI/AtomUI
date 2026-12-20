# `AtomUI.Desktop.Controls.dll` · API · !AvaloniaResources – BindableCascaderOption

[API index · 变更索引](overview.md)

`-` 6.3.5 · `+` 6.4.0-preview.1 · `net8.0` · `net10.0` · `net11.0`

## `CompiledAvaloniaXaml.!AvaloniaResources`

```diff
- public static Avalonia.Controls.ResourceDictionary Build:/AtomUI.Generated/GeneratedThemeAssetResource_8C57ABA42F1F30D1_Deferred.axaml(System.IServiceProvider value)
- public static Avalonia.Controls.ResourceDictionary Build:/ButtonSpinner/Themes/SizeTypeAwareIconPresenter.axaml(System.IServiceProvider value)
- public static Avalonia.Controls.ResourceDictionary Build:/Primitives/IndicatorScrollViewer/Themes/IndicatorScrollBarTheme.axaml(System.IServiceProvider value)
- public static Avalonia.Controls.ResourceDictionary Build:/Primitives/IndicatorScrollViewer/Themes/IndicatorScrollBarThumbTheme.axaml(System.IServiceProvider value)
- public static Avalonia.Controls.ResourceDictionary Build:/Primitives/IndicatorScrollViewer/Themes/IndicatorScrollViewerTheme.axaml(System.IServiceProvider value)
- public static void Populate:/AtomUI.Generated/GeneratedThemeAssetResource_8C57ABA42F1F30D1_Deferred.axaml(System.IServiceProvider value, Avalonia.Controls.ResourceDictionary value)
- public static void Populate:/ButtonSpinner/Themes/SizeTypeAwareIconPresenter.axaml(System.IServiceProvider value, Avalonia.Controls.ResourceDictionary value)
- public static void Populate:/Primitives/IndicatorScrollViewer/Themes/IndicatorScrollBarTheme.axaml(System.IServiceProvider value, Avalonia.Controls.ResourceDictionary value)
- public static void Populate:/Primitives/IndicatorScrollViewer/Themes/IndicatorScrollBarThumbTheme.axaml(System.IServiceProvider value, Avalonia.Controls.ResourceDictionary value)
- public static void Populate:/Primitives/IndicatorScrollViewer/Themes/IndicatorScrollViewerTheme.axaml(System.IServiceProvider value, Avalonia.Controls.ResourceDictionary value)
```

## `AtomUI.Desktop.Controls.AbstractAutoComplete`

```diff
- [Avalonia.Controls.Metadata.PseudoClassesAttribute({":candidateopen"})] public abstract class AtomUI.Desktop.Controls.AbstractAutoComplete : Avalonia.Controls.Primitives.TemplatedControl, AtomUI.Controls.ICustomizableSizeTypeAware, AtomUI.Controls.IFormItemAware, AtomUI.Controls.IFormItemFeedbackAware, AtomUI.Controls.IInputControlStatusAware, AtomUI.Controls.IInputControlStyleVariantAware, AtomUI.Controls.IMotionAwareControl
+ [Avalonia.Controls.Metadata.PseudoClassesAttribute({":candidateopen"})] public abstract class AtomUI.Desktop.Controls.AbstractAutoComplete : Avalonia.Controls.Primitives.TemplatedControl, AtomUI.Controls.ICustomizableSizeTypeAware, AtomUI.Controls.IFormItemAware, AtomUI.Controls.IFormItemFeedbackAware, AtomUI.Controls.IInputAffixes, AtomUI.Controls.IInputControlStatusAware, AtomUI.Controls.IInputControlStyleVariantAware, AtomUI.Controls.IMotionAwareControl
- public static readonly Avalonia.StyledProperty<System.TimeSpan> AsyncLoadDebounceProperty
- public static readonly Avalonia.StyledProperty<System.TimeSpan> AsyncLoadTimeoutProperty
- public static readonly Avalonia.StyledProperty<object?> ContentLeftAddOnProperty
- public static readonly Avalonia.StyledProperty<Avalonia.Controls.Templates.IDataTemplate?> ContentLeftAddOnTemplateProperty
- public static readonly Avalonia.StyledProperty<object?> ContentRightAddOnProperty
- public static readonly Avalonia.StyledProperty<Avalonia.Controls.Templates.IDataTemplate?> ContentRightAddOnTemplateProperty
- public static readonly Avalonia.StyledProperty<string?> DefaultValueProperty
- public static readonly Avalonia.StyledProperty<int> DisplayCandidateCountProperty
+ public static readonly Avalonia.StyledProperty<object?> InnerLeftContentProperty
+ public static readonly Avalonia.StyledProperty<Avalonia.Controls.Templates.IDataTemplate?> InnerLeftContentTemplateProperty
+ public static readonly Avalonia.StyledProperty<object?> InnerRightContentProperty
+ public static readonly Avalonia.StyledProperty<Avalonia.Controls.Templates.IDataTemplate?> InnerRightContentTemplateProperty
- public static readonly Avalonia.StyledProperty<bool> IsAllowClearProperty
+ public static readonly Avalonia.StyledProperty<bool> IsClearButtonEnabledProperty
- public static readonly Avalonia.StyledProperty<bool> IsPopupMatchSelectWidthProperty
+ public static readonly Avalonia.StyledProperty<bool> IsQueryEnabledProperty
+ public static readonly Avalonia.StyledProperty<int> MaxVisibleOptionsProperty
+ public static readonly Avalonia.StyledProperty<int> MinQueryLengthProperty
- public static readonly Avalonia.StyledProperty<int> MinimumPrefixLengthProperty
+ public static readonly Avalonia.StyledProperty<AtomUI.Desktop.Controls.PopupHostMode> PopupHostModeProperty
+ public static readonly Avalonia.StyledProperty<AtomUI.Desktop.Controls.AutoCompletePopupWidth> PopupWidthProperty
+ public static readonly Avalonia.StyledProperty<System.TimeSpan> QueryDelayProperty
+ public static readonly Avalonia.StyledProperty<System.TimeSpan> QueryTimeoutProperty
- public static readonly Avalonia.StyledProperty<bool> ShouldUseOverlayPopupProperty
- private protected AtomUI.Desktop.Controls.Primitives.ICandidateList? _candidateList
- private protected Avalonia.Threading.DispatcherTimer? _delayTimer
- private protected bool _ignorePopupClose
- private protected Avalonia.Controls.TextBox? _textInputBox
- private protected System.Collections.Generic.IList<AtomUI.Desktop.Controls.IAutoCompleteOption>? _view
- public System.TimeSpan AsyncLoadDebounce { get; set; }
- public System.TimeSpan AsyncLoadTimeout { get; set; }
- protected AtomUI.Desktop.Controls.Primitives.ICandidateList? CandidateList { get; set; }
+ protected AtomUI.Desktop.Controls.Primitives.ICandidateList? CandidateList { get; }
- public object? ContentLeftAddOn { get; set; }
- public Avalonia.Controls.Templates.IDataTemplate? ContentLeftAddOnTemplate { get; set; }
- public object? ContentRightAddOn { get; set; }
- public Avalonia.Controls.Templates.IDataTemplate? ContentRightAddOnTemplate { get; set; }
- public string? DefaultValue { get; set; }
- public int DisplayCandidateCount { get; set; }
+ public object? InnerLeftContent { get; set; }
+ public Avalonia.Controls.Templates.IDataTemplate? InnerLeftContentTemplate { get; set; }
+ public object? InnerRightContent { get; set; }
+ public Avalonia.Controls.Templates.IDataTemplate? InnerRightContentTemplate { get; set; }
+ protected Avalonia.Controls.TextBox? InputBox { get; private set; }
- public bool IsAllowClear { get; set; }
+ public bool IsClearButtonEnabled { get; set; }
- public bool IsPopupMatchSelectWidth { get; set; }
+ public bool IsQueryEnabled { get; set; }
+ public int MaxVisibleOptions { get; set; }
+ public int MinQueryLength { get; set; }
- public int MinimumPrefixLength { get; set; }
+ public AtomUI.Desktop.Controls.PopupHostMode PopupHostMode { get; set; }
+ public AtomUI.Desktop.Controls.AutoCompletePopupWidth PopupWidth { get; set; }
+ public System.TimeSpan QueryDelay { get; set; }
+ public System.TimeSpan QueryTimeout { get; set; }
- public bool ShouldUseOverlayPopup { get; set; }
- protected Avalonia.Controls.TextBox? TextInputBox { get; set; }
- public AbstractAutoComplete()
+ protected AbstractAutoComplete()
- protected void ClearView()
- protected virtual void ConfigurePopupMinWith(double selectWidth)
+ protected virtual double GetPopupWidth(double inputWidth)
- private protected virtual void HandleCandidateListComplete(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
- protected virtual void HandleTextInputBoxTextChanged()
- protected bool HasFocus()
- protected override void OnInitialized()
+ protected override void OnLoaded(Avalonia.Interactivity.RoutedEventArgs e)
+ private protected virtual void UpdatePopupAnchor()
```

## `AtomUI.Desktop.Controls.AbstractButtonGeometryToken`

```diff
+ public Avalonia.Thickness IconOnlyPadding { get; set; }
+ public Avalonia.Thickness IconOnlyPaddingLG { get; set; }
+ public Avalonia.Thickness IconOnlyPaddingSM { get; set; }
- public Avalonia.Thickness IconOnyPadding { get; set; }
- public Avalonia.Thickness IconOnyPaddingLG { get; set; }
- public Avalonia.Thickness IconOnyPaddingSM { get; set; }
```

## `AtomUI.Desktop.Controls.AbstractImagePreviewer`

```diff
- public static readonly Avalonia.StyledProperty<int> CoverIndexProperty
- public static readonly Avalonia.DirectProperty<AtomUI.Desktop.Controls.AbstractImagePreviewer, AtomUI.Desktop.Controls.ImagePreviewItem?> CurrentItemProperty
+ public static readonly Avalonia.DirectProperty<AtomUI.Desktop.Controls.AbstractImagePreviewer, AtomUI.Controls.ImagePreviewItem?> CurrentItemProperty
- public static readonly Avalonia.StyledProperty<AtomUI.Desktop.Controls.ImageSwitchMode> ImageSwitchModeProperty
+ public static readonly Avalonia.StyledProperty<AtomUI.Controls.ImageSwitchMode> ImageSwitchModeProperty
+ public static readonly Avalonia.StyledProperty<bool> IsCoverMaskEnabledProperty
- public static readonly Avalonia.StyledProperty<System.Collections.Generic.IEnumerable<AtomUI.Desktop.Controls.ImagePreviewItem>?> ItemsSourceProperty
+ public static readonly Avalonia.StyledProperty<System.Collections.Generic.IEnumerable<AtomUI.Controls.ImagePreviewItem>?> ItemsSourceProperty
- public int CoverIndex { get; set; }
- public AtomUI.Desktop.Controls.ImagePreviewItem? CurrentItem { get; }
+ public AtomUI.Controls.ImagePreviewItem? CurrentItem { get; }
- public AtomUI.Desktop.Controls.ImageSwitchMode ImageSwitchMode { get; set; }
+ public AtomUI.Controls.ImageSwitchMode ImageSwitchMode { get; set; }
+ public bool IsCoverMaskEnabled { get; set; }
- public System.Collections.Generic.IEnumerable<AtomUI.Desktop.Controls.ImagePreviewItem>? ItemsSource { get; set; }
+ public System.Collections.Generic.IEnumerable<AtomUI.Controls.ImagePreviewItem>? ItemsSource { get; set; }
+ private protected virtual void ActivateCover()
+ private protected static int CoerceNonNegativeValue(Avalonia.AvaloniaObject sender, int value)
+ protected override void OnKeyDown(Avalonia.Input.KeyEventArgs e)
- protected override void OnPointerReleased(Avalonia.Input.PointerReleasedEventArgs e)
+ protected override void OnTapped(Avalonia.Input.TappedEventArgs e)
- private protected virtual void PrepareDialogOpen()
+ private protected static int Quantize(double value)
- private protected virtual void RelayDialogHostBindings(System.Reactive.Disposables.CompositeDisposable disposables, AtomUI.Desktop.Controls.ImagePreviewerDialog dialogHost)
- private protected void RequestFullLoad(AtomUI.Desktop.Controls.ImagePreviewEntry entry, int width, int height, AtomUI.Controls.ImageRequestPriority priority, bool reload = false)
```

## `AtomUI.Desktop.Controls.AbstractPagination`

```diff
- protected bool TemplateConfigured
- public int PageCount { get; internal set; }
+ public int PageCount { get; }
- protected void EmitCurrentPageChanged(int currentPage, int pageCount, int pageSize)
- protected void HandlePageConditionChanged()
- protected virtual void NotifyPageConditionChanged(int currentPage, int pageCount, int pageSize, long total)
+ protected override void OnInitialized()
+ protected virtual void OnPageStateChanged()
```

## `AtomUI.Desktop.Controls.AbstractSelect`

```diff
- public abstract class AtomUI.Desktop.Controls.AbstractSelect : Avalonia.Controls.Primitives.TemplatedControl, AtomUI.Controls.ICustomizableSizeTypeAware, AtomUI.Controls.IFormItemAware, AtomUI.Controls.IFormItemFeedbackAware, AtomUI.Controls.IInputControlStatusAware, AtomUI.Controls.IInputControlStyleVariantAware, AtomUI.Controls.IMotionAwareControl, AtomUI.Desktop.Controls.ICompactSpaceAware
+ public abstract class AtomUI.Desktop.Controls.AbstractSelect : Avalonia.Controls.Primitives.TemplatedControl, AtomUI.Controls.ICustomizableSizeTypeAware, AtomUI.Controls.IFormItemAware, AtomUI.Controls.IFormItemFeedbackAware, AtomUI.Controls.IInputAffixes, AtomUI.Controls.IInputControlStatusAware, AtomUI.Controls.IInputControlStyleVariantAware, AtomUI.Controls.IMotionAwareControl, AtomUI.Desktop.Controls.ICompactSpaceAware
- public static readonly Avalonia.StyledProperty<object?> ContentLeftAddOnProperty
- public static readonly Avalonia.StyledProperty<Avalonia.Controls.Templates.IDataTemplate?> ContentLeftAddOnTemplateProperty
- public static readonly Avalonia.StyledProperty<object?> ContentRightAddOnProperty
- public static readonly Avalonia.StyledProperty<Avalonia.Controls.Templates.IDataTemplate?> ContentRightAddOnTemplateProperty
- private protected bool IgnorePropertyChange
+ public static readonly Avalonia.StyledProperty<object?> InnerLeftContentProperty
+ public static readonly Avalonia.StyledProperty<Avalonia.Controls.Templates.IDataTemplate?> InnerLeftContentTemplateProperty
+ public static readonly Avalonia.StyledProperty<object?> InnerRightContentProperty
+ public static readonly Avalonia.StyledProperty<Avalonia.Controls.Templates.IDataTemplate?> InnerRightContentTemplateProperty
- public static readonly Avalonia.StyledProperty<bool> IsAllowClearProperty
- public static readonly Avalonia.StyledProperty<bool> IsAutoClearSearchValueProperty
+ public static readonly Avalonia.StyledProperty<bool> IsClearButtonEnabledProperty
- public static readonly Avalonia.StyledProperty<bool> IsDefaultOpenProperty
- public static readonly Avalonia.StyledProperty<bool> IsFilterEnabledProperty
+ public static readonly Avalonia.StyledProperty<AtomUI.Desktop.Controls.PopupHostMode> PopupHostModeProperty
- public static readonly Avalonia.StyledProperty<bool> ShouldUseOverlayPopupProperty
- public object? ContentLeftAddOn { get; set; }
- public Avalonia.Controls.Templates.IDataTemplate? ContentLeftAddOnTemplate { get; set; }
- public object? ContentRightAddOn { get; set; }
- public Avalonia.Controls.Templates.IDataTemplate? ContentRightAddOnTemplate { get; set; }
+ public object? InnerLeftContent { get; set; }
+ public Avalonia.Controls.Templates.IDataTemplate? InnerLeftContentTemplate { get; set; }
+ public object? InnerRightContent { get; set; }
+ public Avalonia.Controls.Templates.IDataTemplate? InnerRightContentTemplate { get; set; }
- public bool IsAllowClear { get; set; }
- public bool IsAutoClearSearchValue { get; set; }
+ public bool IsClearButtonEnabled { get; set; }
- public bool IsDefaultOpen { get; set; }
- public bool IsFilterEnabled { get; set; }
+ public AtomUI.Desktop.Controls.PopupHostMode PopupHostMode { get; set; }
- public bool ShouldUseOverlayPopup { get; set; }
+ protected override void OnSizeChanged(Avalonia.Controls.SizeChangedEventArgs e)
+ private protected void RestoreDropDownState(bool value)
- private protected void SetDropDownOpenWithoutPropertyHandling(bool isOpen)
```

## `AtomUI.Desktop.Controls.AbstractSelectInputToken`

```diff
+ public Avalonia.Media.Color FilledMultipleItemBg { get; set; }
```

## `AtomUI.Desktop.Controls.AbstractStatistic`

```diff
- public static readonly Avalonia.StyledProperty<string> DecimalSeparatorProperty
- public static readonly Avalonia.StyledProperty<string> GroupSeparatorProperty
- public static readonly Avalonia.StyledProperty<int> PrecisionProperty
- public string DecimalSeparator { get; set; }
- public string GroupSeparator { get; set; }
- public int Precision { get; set; }
- public AbstractStatistic()
+ protected AbstractStatistic()
+ protected override void OnAttachedToVisualTree(Avalonia.VisualTreeAttachmentEventArgs e)
+ protected override void OnDetachedFromVisualTree(Avalonia.VisualTreeAttachmentEventArgs e)
+ protected override void OnPropertyChanged(Avalonia.AvaloniaPropertyChangedEventArgs change)
```

## `AtomUI.Desktop.Controls.AbstractTimeViewToken`

```diff
+ public double PopupMarginToAnchor { get; set; }
```

## `AtomUI.Desktop.Controls.Alert`

```diff
- [AtomUI.Theme.SemanticPartAttribute("actions", SelectorClass = "semantic-actions", ContractType = typeof(Avalonia.Controls.Presenters.ContentPresenter), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("close", SelectorClass = "semantic-close", ContractType = typeof(AtomUI.Desktop.Controls.IconButton), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("description", SelectorClass = "semantic-description", ContractType = typeof(Avalonia.Controls.Label), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("icon", SelectorClass = "semantic-icon", ContractType = typeof(AtomUI.Controls.Icon), Cardinality = AtomUI.Theme.SemanticPartCardinality.Multiple, Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("section", SelectorClass = "semantic-section", ContractType = typeof(Avalonia.Controls.StackPanel), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("title", SelectorClass = "semantic-title", ContractType = typeof(Avalonia.Controls.Control), Cardinality = AtomUI.Theme.SemanticPartCardinality.Multiple, Since = "6.2.0")] [Avalonia.Controls.Metadata.PseudoClassesAttribute({":has-description", ":has-extra-action"})] public class AtomUI.Desktop.Controls.Alert : Avalonia.Controls.Primitives.TemplatedControl
+ [AtomUI.Theme.SemanticPartAttribute("actions", SelectorClass = "semantic-actions", ContractType = typeof(Avalonia.Controls.Presenters.ContentPresenter), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("close", SelectorClass = "semantic-close", ContractType = typeof(AtomUI.Desktop.Controls.IconButton), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("description", SelectorClass = "semantic-description", ContractType = typeof(Avalonia.Controls.Presenters.ContentPresenter), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("icon", SelectorClass = "semantic-icon", ContractType = typeof(AtomUI.Controls.Icon), Cardinality = AtomUI.Theme.SemanticPartCardinality.Multiple, Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("section", SelectorClass = "semantic-section", ContractType = typeof(Avalonia.Controls.StackPanel), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("title", SelectorClass = "semantic-title", ContractType = typeof(AtomUI.Desktop.Controls.MarqueeLabel), Since = "6.2.0")] [Avalonia.Controls.Metadata.PseudoClassesAttribute({":has-message", ":has-description", ":has-extra-action", ":has-close-icon"})] [Avalonia.Controls.Metadata.TemplatePartAttribute("PART_CloseBtn", typeof(AtomUI.Desktop.Controls.IconButton))] public class AtomUI.Desktop.Controls.Alert : Avalonia.Controls.Primitives.TemplatedControl
+ public static readonly Avalonia.StyledProperty<AtomUI.Controls.IIconTemplate?> CloseIconTemplateProperty
- public static readonly Avalonia.StyledProperty<string> MessageProperty
+ public static readonly Avalonia.StyledProperty<string?> MessageProperty
+ public AtomUI.Controls.IIconTemplate? CloseIconTemplate { get; set; }
- [Avalonia.Metadata.ContentAttribute] public string Message { get; set; }
+ [Avalonia.Metadata.ContentAttribute] public string? Message { get; set; }
```

## `AtomUI.Desktop.Controls.AlertPseudoClass`

```diff
+ public const string HasCloseIcon = ":has-close-icon"
```

## `AtomUI.Desktop.Controls.AutoComplete`

```diff
- protected override double GetBorderThicknessForCompactSpace()
- protected override void OnApplyTemplate(Avalonia.Controls.Primitives.TemplateAppliedEventArgs e)
```

## `AtomUI.Desktop.Controls.AutoCompletePopupWidth`

```diff
+ public readonly readonly struct AtomUI.Desktop.Controls.AutoCompletePopupWidth : System.IEquatable<AtomUI.Desktop.Controls.AutoCompletePopupWidth>
+ public static AtomUI.Desktop.Controls.AutoCompletePopupWidth Auto { get; }
+ public static AtomUI.Desktop.Controls.AutoCompletePopupWidth MatchInput { get; }
+ public AutoCompletePopupWidth()
+ public AutoCompletePopupWidth(double width)
+ public bool Equals(AtomUI.Desktop.Controls.AutoCompletePopupWidth other)
+ public override bool Equals(object obj)
+ public override int GetHashCode()
+ public static AtomUI.Desktop.Controls.AutoCompletePopupWidth Parse(string value)
+ public override string ToString()
+ public static bool operator ==(AtomUI.Desktop.Controls.AutoCompletePopupWidth left, AtomUI.Desktop.Controls.AutoCompletePopupWidth right)
+ public static bool operator !=(AtomUI.Desktop.Controls.AutoCompletePopupWidth left, AtomUI.Desktop.Controls.AutoCompletePopupWidth right)
```

## `AtomUI.Desktop.Controls.AutoCompleteSearchEdit`

```diff
+ public static readonly Avalonia.StyledProperty<object?> SearchButtonContentProperty
+ public static readonly Avalonia.StyledProperty<Avalonia.Controls.Templates.IDataTemplate?> SearchButtonContentTemplateProperty
- public static readonly Avalonia.StyledProperty<string> SearchButtonTextProperty
+ public object? SearchButtonContent { get; set; }
+ public Avalonia.Controls.Templates.IDataTemplate? SearchButtonContentTemplate { get; set; }
- public object? SearchButtonText { get; set; }
- protected override double GetBorderThicknessForCompactSpace()
- protected override void OnApplyTemplate(Avalonia.Controls.Primitives.TemplateAppliedEventArgs e)
```

## `AtomUI.Desktop.Controls.AutoCompleteTextArea`

```diff
- [AtomUI.Theme.SemanticPartAttribute("clear", SelectorClass = "semantic-clear", CrossNestedOwners = true, SelectorRoute = "/template/ .semantic-scope-input >> .semantic-scope-input-frame /template/ .semantic-scope-suffix > .semantic-suffix > .semantic-clear", ContractType = typeof(Avalonia.Controls.Button), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("content", SelectorClass = "semantic-content", CrossNestedOwners = true, SelectorRoute = "/template/ .semantic-scope-input /template/ .semantic-content", ContractType = typeof(Avalonia.Controls.Panel), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("input", SelectorClass = "semantic-textarea", CrossNestedOwners = true, SelectorRoute = "/template/ .semantic-scope-input /template/ .semantic-textarea", ContractType = typeof(Avalonia.Controls.Presenters.TextPresenter), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("placeholder", SelectorClass = "semantic-placeholder", CrossNestedOwners = true, SelectorRoute = "/template/ .semantic-scope-input /template/ .semantic-content > .semantic-placeholder", ContractType = typeof(AtomUI.Desktop.Controls.TextBlock), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("popup.list", SelectorClass = "semantic-popup-list", CrossVisualRoot = true, SelectorRoute = "/template/ .semantic-popup-root > .semantic-popup-list", ContractType = typeof(AtomUI.Desktop.Controls.Primitives.CandidateList), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("popup.listItem", SelectorClass = "semantic-popup-list-item", CrossVisualRoot = true, SelectorRoute = "/template/ .semantic-popup-list >> .semantic-popup-list-item", ContractType = typeof(AtomUI.Desktop.Controls.Primitives.CandidateListItem), Cardinality = AtomUI.Theme.SemanticPartCardinality.Multiple, RuntimeCreated = true, Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("popup.root", SelectorClass = "semantic-popup-root", CrossVisualRoot = true, ContractType = typeof(Avalonia.Controls.Border), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("prefix", SelectorClass = "semantic-prefix", CrossNestedOwners = true, SelectorRoute = "/template/ .semantic-scope-input >> .semantic-scope-input-frame /template/ .semantic-prefix", ContractType = typeof(Avalonia.Controls.Presenters.ContentPresenter), Since = "6.2.0")] public class AtomUI.Desktop.Controls.AutoCompleteTextArea : AtomUI.Desktop.Controls.AbstractAutoComplete
+ [AtomUI.Theme.SemanticPartAttribute("clear", SelectorClass = "semantic-clear", CrossNestedOwners = true, SelectorRoute = "/template/ .semantic-scope-input >> .semantic-scope-input-frame /template/ .semantic-scope-suffix > .semantic-suffix > .semantic-clear", ContractType = typeof(Avalonia.Controls.Button), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("content", SelectorClass = "semantic-content", CrossNestedOwners = true, SelectorRoute = "/template/ .semantic-scope-input /template/ .semantic-content", ContractType = typeof(Avalonia.Controls.Panel), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("input", SelectorClass = "semantic-textarea", CrossNestedOwners = true, SelectorRoute = "/template/ .semantic-scope-input /template/ .semantic-textarea", ContractType = typeof(Avalonia.Controls.Presenters.TextPresenter), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("placeholder", SelectorClass = "semantic-placeholder", CrossNestedOwners = true, SelectorRoute = "/template/ .semantic-scope-input /template/ .semantic-content > .semantic-placeholder", ContractType = typeof(AtomUI.Desktop.Controls.TextBlock), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("popup.list", SelectorClass = "semantic-popup-list", CrossVisualRoot = true, SelectorRoute = "/template/ .semantic-popup-root > .semantic-popup-list", ContractType = typeof(AtomUI.Desktop.Controls.Primitives.CandidateList), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("popup.listItem", SelectorClass = "semantic-popup-list-item", CrossVisualRoot = true, SelectorRoute = "/template/ .semantic-popup-list >> .semantic-popup-list-item", ContractType = typeof(AtomUI.Desktop.Controls.Primitives.CandidateListItem), Cardinality = AtomUI.Theme.SemanticPartCardinality.Multiple, RuntimeCreated = true, Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("popup.root", SelectorClass = "semantic-popup-root", CrossVisualRoot = true, ContractType = typeof(Avalonia.Controls.Border), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("prefix", SelectorClass = "semantic-prefix", CrossNestedOwners = true, SelectorRoute = "/template/ .semantic-scope-input >> .semantic-scope-input-frame /template/ .semantic-scope-prefix > .semantic-prefix", ContractType = typeof(Avalonia.Controls.Presenters.ContentPresenter), Since = "6.2.0")] public class AtomUI.Desktop.Controls.AutoCompleteTextArea : AtomUI.Desktop.Controls.AbstractAutoComplete
- public static readonly Avalonia.StyledProperty<int> LinesProperty
+ public static readonly Avalonia.StyledProperty<int> PreferredLinesProperty
- public int Lines { get; set; }
+ public int PreferredLines { get; set; }
- private protected override void HandleCandidateListComplete(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
+ private protected override void UpdatePopupAnchor()
```

## `AtomUI.Desktop.Controls.AvatarGroup`

```diff
- public class AtomUI.Desktop.Controls.AvatarGroup : Avalonia.Controls.Primitives.TemplatedControl, AtomUI.Controls.IMotionAwareControl
+ [AtomUI.Theme.SemanticPartAttribute("item", SelectorClass = "semantic-avatar-group-item", SelectorRoute = ">> .semantic-avatar-group-item", ContractType = typeof(AtomUI.Controls.Avatar), Cardinality = AtomUI.Theme.SemanticPartCardinality.Multiple, CrossVisualRoot = true, RuntimeCreated = true, Since = "6.4.0")] [AtomUI.Theme.SemanticPartAttribute("overflow", SelectorClass = "semantic-overflow", SelectorRoute = ">> .semantic-overflow", ContractType = typeof(AtomUI.Controls.Avatar), Cardinality = AtomUI.Theme.SemanticPartCardinality.Optional, RuntimeCreated = true, Since = "6.3.5")] [AtomUI.Theme.SemanticPartAttribute("popup.list", SelectorClass = "semantic-popup-list", SelectorRoute = ">> .semantic-popup-root >> .semantic-popup-list", ContractType = typeof(Avalonia.Controls.StackPanel), Cardinality = AtomUI.Theme.SemanticPartCardinality.Optional, CrossVisualRoot = true, RuntimeCreated = true, Since = "6.3.5")] [AtomUI.Theme.SemanticPartAttribute("popup.root", SelectorClass = "semantic-popup-root", SelectorRoute = ">> .semantic-popup-root", ContractType = typeof(AtomUI.Desktop.Controls.FlyoutPresenter), Cardinality = AtomUI.Theme.SemanticPartCardinality.Optional, CrossVisualRoot = true, RuntimeCreated = true, Since = "6.3.5")] public class AtomUI.Desktop.Controls.AvatarGroup : Avalonia.Controls.Primitives.TemplatedControl, AtomUI.Controls.ICustomizableSizeTypeAware, AtomUI.Controls.IMotionAwareControl
- public static readonly Avalonia.StyledProperty<AtomUI.Desktop.Controls.FlyoutTriggerType> FoldAvatarFlyoutTriggerTypeProperty
- public static readonly Avalonia.StyledProperty<Avalonia.Media.IBrush?> FoldInfoAvatarBackgroundProperty
- public static readonly Avalonia.StyledProperty<Avalonia.Media.IBrush?> FoldInfoAvatarForegroundProperty
+ public static readonly Avalonia.StyledProperty<bool> IsPopupPinnedOpenProperty
- public static readonly Avalonia.StyledProperty<int?> MaxDisplayCountProperty
+ public static readonly Avalonia.StyledProperty<int?> MaxVisibleCountProperty
+ public static readonly Avalonia.StyledProperty<Avalonia.Media.IBrush?> OverflowBackgroundProperty
+ public static readonly Avalonia.StyledProperty<Avalonia.Media.IBrush?> OverflowForegroundProperty
+ public static readonly Avalonia.StyledProperty<AtomUI.Desktop.Controls.FlyoutTriggerType> OverflowTriggerProperty
- public AtomUI.Desktop.Controls.FlyoutTriggerType FoldAvatarFlyoutTriggerType { get; set; }
- public Avalonia.Media.IBrush? FoldInfoAvatarBackground { get; set; }
- public Avalonia.Media.IBrush? FoldInfoAvatarForeground { get; set; }
+ public bool IsPopupPinnedOpen { get; set; }
- public int? MaxDisplayCount { get; set; }
+ public int? MaxVisibleCount { get; set; }
+ public Avalonia.Media.IBrush? OverflowBackground { get; set; }
+ public Avalonia.Media.IBrush? OverflowForeground { get; set; }
+ public AtomUI.Desktop.Controls.FlyoutTriggerType OverflowTrigger { get; set; }
- private protected virtual void InvalidateMeasureOnChildrenChanged()
```

## `AtomUI.Theme.Styling.AvatarGroupItemStyle`

```diff
+ public sealed class AtomUI.Theme.Styling.AvatarGroupItemStyle : Avalonia.Styling.Style
+ public AvatarGroupItemStyle()
```

## `AtomUI.Theme.Styling.AvatarGroupOverflowStyle`

```diff
+ public sealed class AtomUI.Theme.Styling.AvatarGroupOverflowStyle : Avalonia.Styling.Style
+ public AvatarGroupOverflowStyle()
```

## `AtomUI.Theme.Styling.AvatarGroupPopupListStyle`

```diff
+ public sealed class AtomUI.Theme.Styling.AvatarGroupPopupListStyle : Avalonia.Styling.Style
+ public AvatarGroupPopupListStyle()
```

## `AtomUI.Theme.Styling.AvatarGroupPopupRootStyle`

```diff
+ public sealed class AtomUI.Theme.Styling.AvatarGroupPopupRootStyle : Avalonia.Styling.Style
+ public AvatarGroupPopupRootStyle()
```

## `AtomUI.Desktop.Controls.BackTopFloatButton`

```diff
- private protected override void ConfigureBadge()
+ private protected override Avalonia.Controls.Control CreateBadge()
- protected override void OnPropertyChanged(Avalonia.AvaloniaPropertyChangedEventArgs change)
```

## `AtomUI.Desktop.Controls.BaseTabControl`

```diff
- public static readonly Avalonia.StyledProperty<bool> TabAlignmentCenterProperty
+ public static readonly Avalonia.StyledProperty<AtomUI.Desktop.Controls.TabStripAlignment> TabStripAlignmentProperty
+ private protected AtomUI.Desktop.Controls.TabInteraction? ActiveInteraction { get; }
- private protected AtomUI.Desktop.Controls.TabScrollViewer? HeaderScrollViewer { get; }
- public bool TabAlignmentCenter { get; set; }
+ public AtomUI.Desktop.Controls.TabStripAlignment TabStripAlignment { get; set; }
- protected override void ContainerIndexChangedOverride(Avalonia.Controls.Control container, int oldIndex, int newIndex)
- protected override bool RegisterContentPresenter(Avalonia.Controls.Presenters.ContentPresenter presenter)
```

## `AtomUI.Desktop.Controls.BaseTabStrip`

```diff
- public static readonly Avalonia.StyledProperty<bool> TabAlignmentCenterProperty
+ public static readonly Avalonia.StyledProperty<AtomUI.Desktop.Controls.TabStripAlignment> TabStripAlignmentProperty
+ private protected AtomUI.Desktop.Controls.TabInteraction? ActiveInteraction { get; }
- private protected AtomUI.Desktop.Controls.TabScrollViewer? HeaderScrollViewer { get; }
- public bool TabAlignmentCenter { get; set; }
+ public AtomUI.Desktop.Controls.TabStripAlignment TabStripAlignment { get; set; }
- public BaseTabStrip()
+ protected BaseTabStrip()
```

## `AtomUI.Desktop.Controls.BindableCascaderOption`

```diff
+ private void AtomUI.Desktop.Controls.ICascaderOption.SetParentNode(AtomUI.Desktop.Controls.ICascaderOption? parentNode)
- public void UpdateParentNode(AtomUI.Desktop.Controls.ICascaderOption? parentNode)
```
