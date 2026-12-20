# `AtomUI.Desktop.Controls.dll` · API · MarqueeLabel – Notification

[API index · 变更索引](overview.md)

`-` 6.3.5 · `+` 6.4.0-preview.1 · `net8.0` · `net10.0` · `net11.0`

## `AtomUI.Desktop.Controls.MarqueeLabel`

```diff
- protected override void OnAttachedToVisualTree(Avalonia.VisualTreeAttachmentEventArgs e)
- protected override void OnDetachedFromVisualTree(Avalonia.VisualTreeAttachmentEventArgs e)
```

## `AtomUI.Desktop.Controls.MarqueeLabelToken`

```diff
- public double CycleSpace { get; set; }
- public double DefaultSpeed { get; set; }
+ public double MaxAutoRepeatSpacing { get; set; }
+ public double ScrollSpeed { get; set; }
```

## `AtomUI.Desktop.Controls.Masonry`

```diff
+ public System.Collections.Generic.IReadOnlyList<AtomUI.Desktop.Controls.MasonryItemLayout>? GetLayoutSnapshot()
+ protected override void OnPropertyChanged(Avalonia.AvaloniaPropertyChangedEventArgs change)
+ protected override void OnTemplateChanged(Avalonia.AvaloniaPropertyChangedEventArgs e)
```

## `AtomUI.Desktop.Controls.MasonryItemLayout`

```diff
+ public object? Item { get; init; }
```

## `AtomUI.Desktop.Controls.MentionInsertedEventArgs`

```diff
+ public sealed class AtomUI.Desktop.Controls.MentionInsertedEventArgs : System.EventArgs
+ public AtomUI.Desktop.Controls.IMentionOption Option { get; }
+ public string Text { get; }
+ public string TriggerPrefix { get; }
+ public MentionInsertedEventArgs(AtomUI.Desktop.Controls.IMentionOption option, string triggerPrefix, string text)
```

## `AtomUI.Desktop.Controls.MentionInsertingEventArgs`

```diff
+ public sealed class AtomUI.Desktop.Controls.MentionInsertingEventArgs : System.ComponentModel.CancelEventArgs
+ public AtomUI.Desktop.Controls.IMentionOption Option { get; }
+ public string Text { get; set; }
+ public string TriggerPrefix { get; }
+ public MentionInsertingEventArgs(AtomUI.Desktop.Controls.IMentionOption option, string triggerPrefix, string text)
```

## `AtomUI.Desktop.Controls.MentionOptionClickedEventArgs`

```diff
- public class AtomUI.Desktop.Controls.MentionOptionClickedEventArgs : Avalonia.Interactivity.RoutedEventArgs
+ public sealed class AtomUI.Desktop.Controls.MentionOptionClickedEventArgs : Avalonia.Interactivity.RoutedEventArgs
+ public string TriggerPrefix { get; }
- public MentionOptionClickedEventArgs(AtomUI.Desktop.Controls.IMentionOption option)
+ public MentionOptionClickedEventArgs(AtomUI.Desktop.Controls.IMentionOption option, string triggerPrefix)
```

## `AtomUI.Desktop.Controls.MentionOptionsLoadedEventArgs`

```diff
- public string? Predicate
+ public string? Predicate { get; }
```

## `AtomUI.Desktop.Controls.Mentions`

```diff
- [AtomUI.Theme.SemanticPartAttribute("clear", SelectorClass = "semantic-clear", CrossNestedOwners = true, SelectorRoute = "/template/ .semantic-scope-input >> .semantic-scope-input-frame /template/ .semantic-scope-suffix > .semantic-suffix > .semantic-clear", ContractType = typeof(Avalonia.Controls.Button), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("content", SelectorClass = "semantic-content", CrossNestedOwners = true, SelectorRoute = "/template/ .semantic-scope-input /template/ .semantic-content", ContractType = typeof(Avalonia.Controls.Panel), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("input", SelectorClass = "semantic-textarea", CrossNestedOwners = true, SelectorRoute = "/template/ .semantic-scope-input /template/ .semantic-textarea", ContractType = typeof(Avalonia.Controls.Presenters.TextPresenter), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("placeholder", SelectorClass = "semantic-placeholder", CrossNestedOwners = true, SelectorRoute = "/template/ .semantic-scope-input /template/ .semantic-content > .semantic-placeholder", ContractType = typeof(AtomUI.Desktop.Controls.TextBlock), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("popup.list", SelectorClass = "semantic-popup-list", CrossVisualRoot = true, SelectorRoute = "/template/ .semantic-popup-root >> .semantic-popup-list", ContractType = typeof(AtomUI.Desktop.Controls.Primitives.CandidateList), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("popup.listItem", SelectorClass = "semantic-popup-list-item", CrossVisualRoot = true, SelectorRoute = "/template/ .semantic-popup-list >> .semantic-popup-list-item", ContractType = typeof(AtomUI.Desktop.Controls.Primitives.CandidateListItem), Cardinality = AtomUI.Theme.SemanticPartCardinality.Multiple, RuntimeCreated = true, Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("popup.root", SelectorClass = "semantic-popup-root", CrossVisualRoot = true, ContractType = typeof(Avalonia.Controls.Border), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("prefix", SelectorClass = "semantic-prefix", CrossNestedOwners = true, SelectorRoute = "/template/ .semantic-scope-input >> .semantic-scope-input-frame /template/ .semantic-scope-prefix > .semantic-prefix", ContractType = typeof(Avalonia.Controls.Presenters.ContentPresenter), Since = "6.2.0")] [Avalonia.Controls.Metadata.PseudoClassesAttribute({":candidateopen"})] public class AtomUI.Desktop.Controls.Mentions : Avalonia.Controls.Primitives.TemplatedControl, AtomUI.Controls.ICustomizableSizeTypeAware, AtomUI.Controls.IFormItemAware, AtomUI.Controls.IFormItemFeedbackAware, AtomUI.Controls.IInputControlStatusAware, AtomUI.Controls.IInputControlStyleVariantAware, AtomUI.Controls.IMotionAwareControl
+ [AtomUI.Theme.SemanticPartAttribute("clear", SelectorClass = "semantic-clear", CrossNestedOwners = true, SelectorRoute = "/template/ .semantic-scope-input >> .semantic-scope-input-frame /template/ .semantic-scope-suffix > .semantic-suffix > .semantic-clear", ContractType = typeof(Avalonia.Controls.Button), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("content", SelectorClass = "semantic-content", CrossNestedOwners = true, SelectorRoute = "/template/ .semantic-scope-input /template/ .semantic-content", ContractType = typeof(Avalonia.Controls.Panel), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("input", SelectorClass = "semantic-textarea", CrossNestedOwners = true, SelectorRoute = "/template/ .semantic-scope-input /template/ .semantic-textarea", ContractType = typeof(Avalonia.Controls.Presenters.TextPresenter), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("placeholder", SelectorClass = "semantic-placeholder", CrossNestedOwners = true, SelectorRoute = "/template/ .semantic-scope-input /template/ .semantic-content > .semantic-placeholder", ContractType = typeof(AtomUI.Desktop.Controls.TextBlock), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("popup.list", SelectorClass = "semantic-popup-list", CrossVisualRoot = true, SelectorRoute = "/template/ .semantic-popup-root >> .semantic-popup-list", ContractType = typeof(AtomUI.Desktop.Controls.Primitives.CandidateList), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("popup.listItem", SelectorClass = "semantic-popup-list-item", CrossVisualRoot = true, SelectorRoute = "/template/ .semantic-popup-list >> .semantic-popup-list-item", ContractType = typeof(AtomUI.Desktop.Controls.Primitives.CandidateListItem), Cardinality = AtomUI.Theme.SemanticPartCardinality.Multiple, RuntimeCreated = true, Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("popup.root", SelectorClass = "semantic-popup-root", CrossVisualRoot = true, ContractType = typeof(Avalonia.Controls.Border), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("prefix", SelectorClass = "semantic-prefix", CrossNestedOwners = true, SelectorRoute = "/template/ .semantic-scope-input >> .semantic-scope-input-frame /template/ .semantic-scope-prefix > .semantic-prefix", ContractType = typeof(Avalonia.Controls.Presenters.ContentPresenter), Since = "6.2.0")] [Avalonia.Controls.Metadata.PseudoClassesAttribute({":candidateopen"})] public class AtomUI.Desktop.Controls.Mentions : Avalonia.Controls.Primitives.TemplatedControl, AtomUI.Controls.ICustomizableSizeTypeAware, AtomUI.Controls.IFormItemAware, AtomUI.Controls.IFormItemFeedbackAware, AtomUI.Controls.IInputAffixes, AtomUI.Controls.IInputControlStatusAware, AtomUI.Controls.IInputControlStyleVariantAware, AtomUI.Controls.IMotionAwareControl
- public static readonly Avalonia.StyledProperty<System.TimeSpan> AsyncLoadDebounceProperty
- public static readonly Avalonia.StyledProperty<System.TimeSpan> AsyncLoadTimeoutProperty
- public static readonly Avalonia.StyledProperty<object?> ContentLeftAddOnProperty
- public static readonly Avalonia.StyledProperty<Avalonia.Controls.Templates.IDataTemplate?> ContentLeftAddOnTemplateProperty
- public static readonly Avalonia.StyledProperty<object?> ContentRightAddOnProperty
- public static readonly Avalonia.StyledProperty<Avalonia.Controls.Templates.IDataTemplate?> ContentRightAddOnTemplateProperty
- public static readonly Avalonia.StyledProperty<int> DisplayCandidateCountProperty
+ public static readonly Avalonia.StyledProperty<object?> InnerLeftContentProperty
+ public static readonly Avalonia.StyledProperty<Avalonia.Controls.Templates.IDataTemplate?> InnerLeftContentTemplateProperty
+ public static readonly Avalonia.StyledProperty<object?> InnerRightContentProperty
+ public static readonly Avalonia.StyledProperty<Avalonia.Controls.Templates.IDataTemplate?> InnerRightContentTemplateProperty
- public static readonly Avalonia.StyledProperty<bool> IsAllowClearProperty
+ public static readonly Avalonia.StyledProperty<bool> IsClearButtonEnabledProperty
- public static readonly Avalonia.StyledProperty<int> LinesProperty
+ public static readonly Avalonia.StyledProperty<int> MaxVisibleOptionsProperty
+ public static readonly Avalonia.Interactivity.RoutedEvent<AtomUI.Desktop.Controls.MentionOptionClickedEventArgs> OptionClickedEvent
+ public static readonly Avalonia.StyledProperty<AtomUI.Desktop.Controls.PopupHostMode> PopupHostModeProperty
+ public static readonly Avalonia.StyledProperty<int> PreferredLinesProperty
+ public static readonly Avalonia.StyledProperty<System.TimeSpan> QueryDelayProperty
+ public static readonly Avalonia.StyledProperty<System.TimeSpan> QueryTimeoutProperty
- public static readonly Avalonia.StyledProperty<bool> ShouldUseOverlayPopupProperty
- public System.TimeSpan AsyncLoadDebounce { get; set; }
- public System.TimeSpan AsyncLoadTimeout { get; set; }
- public object? ContentLeftAddOn { get; set; }
- public Avalonia.Controls.Templates.IDataTemplate? ContentLeftAddOnTemplate { get; set; }
- public object? ContentRightAddOn { get; set; }
- public Avalonia.Controls.Templates.IDataTemplate? ContentRightAddOnTemplate { get; set; }
- public int DisplayCandidateCount { get; set; }
+ public object? InnerLeftContent { get; set; }
+ public Avalonia.Controls.Templates.IDataTemplate? InnerLeftContentTemplate { get; set; }
+ public object? InnerRightContent { get; set; }
+ public Avalonia.Controls.Templates.IDataTemplate? InnerRightContentTemplate { get; set; }
- public bool IsAllowClear { get; set; }
+ public bool IsClearButtonEnabled { get; set; }
- public int Lines { get; set; }
+ public int MaxVisibleOptions { get; set; }
+ public AtomUI.Desktop.Controls.PopupHostMode PopupHostMode { get; set; }
+ public int PreferredLines { get; set; }
+ public System.TimeSpan QueryDelay { get; set; }
+ public System.TimeSpan QueryTimeout { get; set; }
- public bool ShouldUseOverlayPopup { get; set; }
+ public event System.EventHandler<AtomUI.Desktop.Controls.MentionInsertedEventArgs>? MentionInserted
+ public event System.EventHandler<AtomUI.Desktop.Controls.MentionInsertingEventArgs>? MentionInserting
+ public event System.EventHandler<AtomUI.Desktop.Controls.MentionOptionClickedEventArgs> OptionClicked
- public void PopulateComplete()
```

## `AtomUI.Desktop.Controls.MentionsPopulatedEventArgs`

```diff
- public System.Collections.Generic.IList<AtomUI.Desktop.Controls.IMentionOption>? Options { get; init; }
+ public System.Collections.Generic.IReadOnlyList<AtomUI.Desktop.Controls.IMentionOption> Options { get; }
- public MentionsPopulatedEventArgs(System.Collections.Generic.IList<AtomUI.Desktop.Controls.IMentionOption>? options)
+ public MentionsPopulatedEventArgs(System.Collections.Generic.IReadOnlyList<AtomUI.Desktop.Controls.IMentionOption> options)
```

## `AtomUI.Desktop.Controls.MentionsPopulatingEventArgs`

```diff
+ public void SetOptions(System.Collections.Generic.IReadOnlyList<AtomUI.Desktop.Controls.IMentionOption> options)
+ public void SetOptions(System.Threading.Tasks.Task<System.Collections.Generic.IReadOnlyList<AtomUI.Desktop.Controls.IMentionOption>> options)
```

## `AtomUI.Desktop.Controls.Menu`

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
+ public event System.EventHandler? CloseCompleted
+ public System.Threading.Tasks.Task<bool> CloseAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken))
+ protected override void ContainerForItemPreparedOverride(Avalonia.Controls.Control container, object? item, int index)
+ protected override void ContainerIndexChangedOverride(Avalonia.Controls.Control container, int oldIndex, int newIndex)
```

## `AtomUI.Desktop.Controls.MenuFlyout`

```diff
+ public static readonly Avalonia.StyledProperty<double?> MaxPopupHeightProperty
+ public static readonly Avalonia.StyledProperty<int> MaxVisibleRowsProperty
+ public Avalonia.Styling.ControlTheme? ItemContainerTheme { get; set; }
+ public double? MaxPopupHeight { get; set; }
+ public int MaxVisibleRows { get; set; }
+ private protected void BindMenuPresenter(AtomUI.Desktop.Controls.MenuFlyoutPresenter presenter, System.Reactive.Disposables.CompositeDisposable bindings)
```

## `AtomUI.Desktop.Controls.MenuFlyoutPresenter`

```diff
- public class AtomUI.Desktop.Controls.MenuFlyoutPresenter : Avalonia.Controls.MenuBase, AtomUI.Controls.IArrowAwareShadowMaskInfoProvider, AtomUI.Controls.ICustomizableSizeTypeAware, AtomUI.Controls.IMotionAwareControl, AtomUI.Controls.IScrollAwareControl, AtomUI.Controls.IShadowMaskInfoProvider
+ public class AtomUI.Desktop.Controls.MenuFlyoutPresenter : Avalonia.Controls.MenuBase, AtomUI.Controls.IArrowAwareShadowMaskInfoProvider, AtomUI.Controls.ICustomizableSizeTypeAware, AtomUI.Controls.IMotionAwareControl, AtomUI.Controls.IScrollAwareControl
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
+ protected override Avalonia.Size MeasureOverride(Avalonia.Size availableSize)
```

## `AtomUI.Desktop.Controls.MenuItem`

```diff
- public static readonly Avalonia.StyledProperty<int> DisplayPageSizeProperty
+ public static readonly Avalonia.StyledProperty<double?> MaxPopupHeightProperty
+ public static readonly Avalonia.StyledProperty<int> MaxVisibleRowsProperty
- public int DisplayPageSize { get; set; }
+ public double? MaxPopupHeight { get; set; }
+ public int MaxVisibleRows { get; set; }
- [System.Runtime.CompilerServices.AsyncStateMachineAttribute(typeof(AtomUI.Desktop.Controls.MenuItem.<CloseItemAsync>d__87))] public System.Threading.Tasks.Task CloseItemAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken))
+ public System.Threading.Tasks.Task CloseItemAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken))
```

## `AtomUI.Desktop.Controls.MenuItemData`

```diff
- public System.Collections.Generic.IList<AtomUI.Desktop.Controls.IMenuItemData> Children { get; init; }
+ public System.Collections.ObjectModel.ObservableCollection<AtomUI.Desktop.Controls.IMenuItemData> Children { get; }
- public AtomUI.Controls.ITreeNode<AtomUI.Desktop.Controls.IMenuItemData>? ParentNode { get; internal set; }
+ public AtomUI.Controls.ITreeNode<AtomUI.Desktop.Controls.IMenuItemData>? ParentNode { get; private set; }
+ public void MoveTo(AtomUI.Desktop.Controls.MenuItemData newParent, int? index = null)
```

## `AtomUI.Desktop.Controls.MenuItemGroup`

```diff
- public class AtomUI.Desktop.Controls.MenuItemGroup : Avalonia.Controls.ItemsControl
+ public class AtomUI.Desktop.Controls.MenuItemGroup : Avalonia.Controls.Primitives.SelectingItemsControl
- protected override void OnApplyTemplate(Avalonia.Controls.Primitives.TemplateAppliedEventArgs e)
```

## `AtomUI.Desktop.Controls.Message`

```diff
- public class AtomUI.Desktop.Controls.Message : AtomUI.Desktop.Controls.IMessage, System.ComponentModel.INotifyPropertyChanged
+ public class AtomUI.Desktop.Controls.Message : AtomUI.Desktop.Controls.IMessage
- public string Content { get; set; }
+ public string Content { get; }
- public System.TimeSpan Expiration { get; set; }
+ public System.TimeSpan Expiration { get; init; }
- public Avalonia.Controls.PathIcon? Icon { get; set; }
+ public Avalonia.Controls.PathIcon? Icon { get; init; }
- public System.Action? OnClose { get; set; }
+ public System.Action? OnClose { get; init; }
- public AtomUI.Desktop.Controls.MessageType Type { get; set; }
+ public AtomUI.Desktop.Controls.MessageType Type { get; init; }
- public event System.ComponentModel.PropertyChangedEventHandler? PropertyChanged
+ public Message(string content)
- [propertyName: System.Runtime.CompilerServices.CallerMemberNameAttribute] protected virtual void OnPropertyChanged(string? propertyName = null)
```

## `AtomUI.Desktop.Controls.MessageBox`

```diff
+ public static readonly Avalonia.StyledProperty<bool> IsIconVisibleProperty
- public static readonly Avalonia.StyledProperty<AtomUI.Desktop.Controls.MessageBoxOkButtonStyle> OkButtonStyleProperty
+ public static readonly Avalonia.StyledProperty<AtomUI.Desktop.Controls.ButtonType?> OkButtonTypeProperty
- public static readonly Avalonia.StyledProperty<AtomUI.Desktop.Controls.MessageBoxStyle> StyleProperty
+ public static readonly Avalonia.StyledProperty<AtomUI.Desktop.Controls.MessageBoxKind> TypeProperty
+ public bool IsIconVisible { get; set; }
- public AtomUI.Desktop.Controls.MessageBoxOkButtonStyle OkButtonStyle { get; set; }
+ public AtomUI.Desktop.Controls.ButtonType? OkButtonType { get; set; }
- public AtomUI.Desktop.Controls.MessageBoxStyle Style { get; set; }
+ public AtomUI.Desktop.Controls.MessageBoxKind Type { get; set; }
- public event System.EventHandler? Cancelled
- public event System.EventHandler? Confirmed
- public void Cancel()
- public void Confirm()
- [System.Runtime.CompilerServices.AsyncStateMachineAttribute(typeof(AtomUI.Desktop.Controls.MessageBox.<ShowMessageBoxAsync>d__49<,>))] public static System.Threading.Tasks.Task<object?> ShowMessageBoxAsync<TView, TViewModel>(TViewModel? dataContext, AtomUI.Desktop.Controls.MessageBoxOptions? options = null, Avalonia.Controls.TopLevel? topLevel = null, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) where TView : Avalonia.Controls.Control, new()
+ public static System.Threading.Tasks.Task<object?> ShowMessageBoxAsync<TView, TViewModel>(TViewModel? dataContext, AtomUI.Desktop.Controls.MessageBoxOptions? options = null, Avalonia.Controls.TopLevel? topLevel = null, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) where TView : Avalonia.Controls.Control, new()
- [System.Runtime.CompilerServices.AsyncStateMachineAttribute(typeof(AtomUI.Desktop.Controls.MessageBox.<ShowMessageBoxModalAsync>d__50<,>))] public static System.Threading.Tasks.Task<object?> ShowMessageBoxModalAsync<TView, TViewModel>(TViewModel? dataContext, AtomUI.Desktop.Controls.MessageBoxOptions? options = null, Avalonia.Controls.TopLevel? topLevel = null, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) where TView : Avalonia.Controls.Control, new()
+ public static System.Threading.Tasks.Task<object?> ShowMessageBoxModalAsync<TView, TViewModel>(TViewModel? dataContext, AtomUI.Desktop.Controls.MessageBoxOptions? options = null, Avalonia.Controls.TopLevel? topLevel = null, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) where TView : Avalonia.Controls.Control, new()
```

## `AtomUI.Desktop.Controls.MessageBoxKind`

```diff
+ public enum AtomUI.Desktop.Controls.MessageBoxKind : int
+ Confirm = 1
+ Error = 5
+ Information = 2
+ Normal = 0
+ Success = 3
+ Warning = 4
+ public MessageBoxKind()
```

## `AtomUI.Desktop.Controls.MessageBoxOkButtonStyle`

```diff
- public enum AtomUI.Desktop.Controls.MessageBoxOkButtonStyle : int
- Default = 0
- Primary = 1
- public MessageBoxOkButtonStyle()
```

## `AtomUI.Desktop.Controls.MessageBoxOptions`

```diff
+ public AtomUI.Desktop.Controls.DialogStandardButton? DefaultStandardButton { get; init; }
+ public AtomUI.Desktop.Controls.DialogStandardButton? EscapeStandardButton { get; init; }
+ public bool IsIconVisible { get; init; }
- public bool IsMotionEnabled { get; init; }
+ public bool? IsMotionEnabled { get; init; }
- public AtomUI.Desktop.Controls.MessageBoxOkButtonStyle OkButtonStyle { get; init; }
+ public AtomUI.Desktop.Controls.ButtonType? OkButtonType { get; init; }
+ public AtomUI.Desktop.Controls.DialogStandardButton StandardButtons { get; init; }
- public AtomUI.Desktop.Controls.MessageBoxStyle Style { get; init; }
+ public AtomUI.Desktop.Controls.MessageBoxKind Type { get; init; }
```

## `AtomUI.Desktop.Controls.MessageBoxStyle`

```diff
- public enum AtomUI.Desktop.Controls.MessageBoxStyle : int
- Confirm = 1
- Error = 5
- Information = 2
- Normal = 0
- Success = 3
- Warning = 4
- public MessageBoxStyle()
```

## `AtomUI.Desktop.Controls.MessageCard`

```diff
+ public static readonly Avalonia.StyledProperty<bool> IsCloseRequestedProperty
- public static readonly Avalonia.StyledProperty<bool> IsClosedProperty
+ public static readonly Avalonia.DirectProperty<AtomUI.Desktop.Controls.MessageCard, bool> IsClosedProperty
+ public bool IsCloseRequested { get; set; }
- public bool IsClosed { get; set; }
+ public bool IsClosed { get; private set; }
```

## `AtomUI.Desktop.Controls.NavNode`

```diff
- public System.Collections.Generic.IList<AtomUI.Desktop.Controls.INavNode> Children { get; init; }
+ public System.Collections.Generic.IReadOnlyList<AtomUI.Desktop.Controls.INavNode> Children { get; }
+ private void AtomUI.Desktop.Controls.INavNode.SetParentNode(AtomUI.Desktop.Controls.INavNode? parentNode)
- public void UpdateParentNode(AtomUI.Desktop.Controls.INavNode? parentNode)
```

## `AtomUI.Desktop.Controls.NavNodeKey`

```diff
- public readonly readonly struct AtomUI.Desktop.Controls.NavNodeKey : System.IEquatable<AtomUI.Desktop.Controls.NavNodeKey>
- public string Value { get; }
- public NavNodeKey()
- public NavNodeKey(string value)
- public bool Equals(AtomUI.Desktop.Controls.NavNodeKey other)
- public override bool Equals(object? obj)
- public override int GetHashCode()
- public override string ToString()
- public static bool operator ==(AtomUI.Desktop.Controls.NavNodeKey left, AtomUI.Desktop.Controls.NavNodeKey right)
- public static bool operator ==(AtomUI.Desktop.Controls.NavNodeKey left, string right)
- public static bool operator !=(AtomUI.Desktop.Controls.NavNodeKey left, AtomUI.Desktop.Controls.NavNodeKey right)
- public static bool operator !=(AtomUI.Desktop.Controls.NavNodeKey left, string right)
```

## `AtomUI.Desktop.Controls.Notification`

```diff
- public class AtomUI.Desktop.Controls.Notification : AtomUI.Desktop.Controls.INotification, System.ComponentModel.INotifyPropertyChanged
+ public class AtomUI.Desktop.Controls.Notification : AtomUI.Desktop.Controls.INotification
- public object? Actions { get; set; }
+ public object? Actions { get; init; }
- public Avalonia.Controls.Templates.IDataTemplate? ActionsTemplate { get; set; }
+ public Avalonia.Controls.Templates.IDataTemplate? ActionsTemplate { get; init; }
- public object? Content { get; set; }
+ public object? Content { get; }
- public System.TimeSpan Expiration { get; set; }
+ public System.TimeSpan Expiration { get; init; }
- public Avalonia.Controls.PathIcon? Icon { get; set; }
+ public Avalonia.Controls.PathIcon? Icon { get; init; }
+ public bool IsProgressBarEnabled { get; init; }
- public System.Action? OnClick { get; set; }
+ public System.Action? OnClick { get; init; }
- public System.Action? OnClose { get; set; }
+ public System.Action? OnClose { get; init; }
- public bool ShowProgress { get; set; }
- public string Title { get; set; }
+ public string Title { get; }
- public AtomUI.Desktop.Controls.NotificationType Type { get; set; }
+ public AtomUI.Desktop.Controls.NotificationType Type { get; init; }
- public event System.ComponentModel.PropertyChangedEventHandler? PropertyChanged
+ public Notification(string title, object? content = null, AtomUI.Desktop.Controls.NotificationType type = Default)
- public Notification(string title, object? content, AtomUI.Desktop.Controls.NotificationType type = Default, Avalonia.Controls.PathIcon? icon = null, System.TimeSpan? expiration = null, bool showProgress = false, System.Action? onClick = null, System.Action? onClose = null, object? actions = null, Avalonia.Controls.Templates.IDataTemplate? actionsTemplate = null)
- [propertyName: System.Runtime.CompilerServices.CallerMemberNameAttribute] protected virtual void OnPropertyChanged(string? propertyName = null)
```
