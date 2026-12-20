# `AtomUI.Desktop.Controls.dll` · API · TimelineItemTitleStyle – TreeViewItem

[API index · 变更索引](overview.md)

`-` 6.3.5 · `+` 6.4.0-preview.1 · `net8.0` · `net10.0` · `net11.0`

## `AtomUI.Theme.Styling.TimelineItemTitleStyle`

```diff
- public sealed class AtomUI.Theme.Styling.TimelineItemTitleStyle : Avalonia.Styling.Style
- public TimelineItemTitleStyle()
```

## `AtomUI.Desktop.Controls.TimePicker`

```diff
- public static readonly Avalonia.StyledProperty<System.TimeSpan?> DefaultTimeProperty
+ public static readonly Avalonia.StyledProperty<System.TimeOnly?> DefaultTimeProperty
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
- public static readonly Avalonia.StyledProperty<System.TimeSpan?> PickerDisplayTimeProperty
+ public static readonly Avalonia.StyledProperty<System.TimeOnly?> PickerDisplayTimeProperty
- public static readonly Avalonia.StyledProperty<System.TimeSpan?> SelectedTimeProperty
+ public static readonly Avalonia.StyledProperty<System.TimeOnly?> SelectedTimeProperty
- public System.TimeSpan? DefaultTime { get; set; }
+ public System.TimeOnly? DefaultTime { get; set; }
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
- public System.TimeSpan? PickerDisplayTime { get; set; }
+ public System.TimeOnly? PickerDisplayTime { get; set; }
- public System.TimeSpan? SelectedTime { get; set; }
+ public System.TimeOnly? SelectedTime { get; set; }
- protected override Avalonia.Controls.Control CreatePickerPresenter()
+ protected override sealed Avalonia.Controls.Control CreatePickerPresenter()
+ protected override bool HasValueToClear()
- protected override void NotifyPickerClosed()
- protected override void NotifyPickerOpened()
- protected override void NotifyPickerPresenterCleared(Avalonia.Controls.Control pickerPresenter)
- protected override void NotifyPickerPresenterCreated(Avalonia.Controls.Control pickerPresenter)
- protected override void OnAttachedToLogicalTree(Avalonia.LogicalTree.LogicalTreeAttachmentEventArgs e)
- protected override void OnAttachedToVisualTree(Avalonia.VisualTreeAttachmentEventArgs e)
- protected override void OnDetachedFromVisualTree(Avalonia.VisualTreeAttachmentEventArgs e)
+ protected override void OnInitialized()
+ private protected override void OnInputTextChanged(AtomUI.Desktop.Controls.TextBox input, string text)
+ protected override void OnPickerClosing()
+ protected override void OnPickerOpening()
+ protected override void OnPickerPresenterReleasing(Avalonia.Controls.Control presenter)
- protected override bool ShowClearButtonPredicate()
```

## `AtomUI.Desktop.Controls.Localization.TimePickerLangResourceKind`

```diff
+ InvalidTime = 3
```

## `AtomUI.Desktop.Controls.TimeRange`

```diff
+ public readonly readonly struct AtomUI.Desktop.Controls.TimeRange : System.IEquatable<AtomUI.Desktop.Controls.TimeRange>
+ public System.TimeOnly End { get; init; }
+ public System.TimeOnly Start { get; init; }
+ public TimeRange()
+ public TimeRange(System.TimeOnly Start, System.TimeOnly End)
+ public void Deconstruct(out System.TimeOnly Start, out System.TimeOnly End)
+ public bool Equals(AtomUI.Desktop.Controls.TimeRange other)
+ public override bool Equals(object obj)
+ public override int GetHashCode()
+ public static AtomUI.Desktop.Controls.TimeRange Parse(string value)
+ public override string ToString()
+ public static bool operator ==(AtomUI.Desktop.Controls.TimeRange left, AtomUI.Desktop.Controls.TimeRange right)
+ public static bool operator !=(AtomUI.Desktop.Controls.TimeRange left, AtomUI.Desktop.Controls.TimeRange right)
```

## `AtomUI.Desktop.Controls.TimerStatistic`

```diff
- public System.Func<System.TimeSpan, string>? Formatter
+ public static readonly Avalonia.StyledProperty<System.Func<AtomUI.Desktop.Controls.TimerStatisticFormatContext, string?>?> FormatterProperty
- public static readonly Avalonia.StyledProperty<System.TimeSpan> RefreshDurationProperty
+ public static readonly Avalonia.StyledProperty<int?> RefreshIntervalProperty
+ public System.Func<AtomUI.Desktop.Controls.TimerStatisticFormatContext, string?>? Formatter { get; set; }
- public System.TimeSpan RefreshDuration { get; set; }
+ public int? RefreshInterval { get; set; }
```

## `AtomUI.Desktop.Controls.TimerStatisticFormatContext`

```diff
+ public readonly readonly struct AtomUI.Desktop.Controls.TimerStatisticFormatContext
+ public System.TimeSpan Duration { get; }
+ public AtomUI.Desktop.Controls.TimerStatistic Owner { get; }
+ public TimerStatisticFormatContext()
+ public string FormatDefault()
```

## `AtomUI.Desktop.Controls.TimeViewCell`

```diff
+ protected override void OnPropertyChanged(Avalonia.AvaloniaPropertyChangedEventArgs change)
```

## `AtomUI.Desktop.Controls.ToggleSwitch`

```diff
- private protected override (object NormalMin, object NormalMax, object SmallMin, object SmallMax)? ContentMarginKeys { get; }
+ public void StartLoading()
+ public void StopLoading()
```

## `AtomUI.Desktop.Controls.ToolTip`

```diff
- [AtomUI.Theme.SemanticPartAttribute("arrow", SelectorClass = "semantic-arrow", CrossNestedOwners = true, SelectorRoute = "/template/ .semantic-scope-arrow-decorated-box /template/ .semantic-arrow", ContractType = typeof(AtomUI.Controls.ArrowIndicator), Cardinality = AtomUI.Theme.SemanticPartCardinality.Optional, Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("container", SelectorClass = "semantic-container", CrossNestedOwners = true, SelectorRoute = "/template/ .semantic-scope-arrow-decorated-box /template/ .semantic-container", ContractType = typeof(Avalonia.Controls.Border), Since = "6.2.0")] [Avalonia.Controls.Metadata.PseudoClassesAttribute({":open"})] public class AtomUI.Desktop.Controls.ToolTip : Avalonia.Controls.ContentControl, AtomUI.Controls.IArrowAwareShadowMaskInfoProvider, AtomUI.Controls.IMotionAwareControl, AtomUI.Controls.IShadowMaskInfoProvider
+ [AtomUI.Theme.SemanticPartAttribute("arrow", SelectorClass = "semantic-arrow", CrossNestedOwners = true, SelectorRoute = "/template/ .semantic-scope-arrow-decorated-box /template/ .semantic-arrow", ContractType = typeof(AtomUI.Controls.ArrowIndicator), Cardinality = AtomUI.Theme.SemanticPartCardinality.Optional, Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("container", SelectorClass = "semantic-container", CrossNestedOwners = true, SelectorRoute = "/template/ .semantic-scope-arrow-decorated-box /template/ .semantic-container", ContractType = typeof(Avalonia.Controls.Border), Since = "6.2.0")] [Avalonia.Controls.Metadata.PseudoClassesAttribute({":open"})] public class AtomUI.Desktop.Controls.ToolTip : Avalonia.Controls.ContentControl, AtomUI.Controls.IArrowAwareShadowMaskInfoProvider, AtomUI.Controls.IMotionAwareControl
+ public static readonly Avalonia.AttachedProperty<bool> IsServiceEnabledProperty
+ public static readonly Avalonia.AttachedProperty<bool> IsShownWhenDisabledProperty
- public static readonly Avalonia.AttachedProperty<bool> ServiceEnabledProperty
- public static readonly Avalonia.AttachedProperty<bool> ShowOnDisabledProperty
+ public static bool GetIsServiceEnabled(Avalonia.Controls.Control element)
+ public static bool GetIsShownWhenDisabled(Avalonia.Controls.Control element)
- public static bool GetServiceEnabled(Avalonia.Controls.Control element)
- public static bool GetShowOnDisabled(Avalonia.Controls.Control element)
+ protected override void OnPropertyChanged(Avalonia.AvaloniaPropertyChangedEventArgs change)
+ public static void SetIsServiceEnabled(Avalonia.Controls.Control element, bool value)
+ public static void SetIsShownWhenDisabled(Avalonia.Controls.Control element, bool value)
- public static void SetPresetColor(Avalonia.Controls.Control element, AtomUI.Theme.Derivation.PresetColorType color)
+ public static void SetPresetColor(Avalonia.Controls.Control element, AtomUI.Theme.Derivation.PresetColorType? color)
- public static void SetServiceEnabled(Avalonia.Controls.Control element, bool value)
- public static void SetShowOnDisabled(Avalonia.Controls.Control element, bool value)
```

## `AtomUI.Desktop.Controls.TopNav`

```diff
+ protected override Avalonia.Automation.Peers.AutomationPeer OnCreateAutomationPeer()
```

## `AtomUI.Desktop.Controls.TopNavToken`

```diff
+ public Avalonia.Media.Color ActiveBarColor { get; set; }
+ public double Height { get; set; }
- public Avalonia.Media.Color HorizontalActiveBarColor { get; set; }
- public Avalonia.CornerRadius HorizontalItemBorderRadius { get; set; }
- public Avalonia.Media.Color HorizontalItemHoverBg { get; set; }
- [AtomUI.Theme.DesignTokens.ReservedTokenAttribute("antd Menu horizontalItemHoverColor. antd 6.7 declares it but its menu style never reads it: horizontal hover text uses itemHoverColor (ItemHoverColor here), so wiring it would diverge from antd's rendering.")] public Avalonia.Media.Color HorizontalItemHoverColor { get; set; }
- public Avalonia.Thickness HorizontalItemMargin { get; set; }
- public Avalonia.Media.Color HorizontalItemSelectedBg { get; set; }
- public Avalonia.Media.Color HorizontalItemSelectedColor { get; set; }
- public double HorizontalLineHeight { get; set; }
+ public Avalonia.CornerRadius ItemBorderRadius { get; set; }
+ public Avalonia.Media.Color ItemHoverBg { get; set; }
+ public Avalonia.Thickness ItemMargin { get; set; }
+ public Avalonia.Media.Color ItemSelectedBg { get; set; }
+ public Avalonia.Media.Color ItemSelectedColor { get; set; }
+ public double LineHeight { get; set; }
- public double MenuHorizontalHeight { get; set; }
```

## `AtomUI.Desktop.Controls.Tour`

```diff
- public static readonly Avalonia.StyledProperty<AtomUI.Controls.IIconTemplate?> CloseIconProperty
+ public static readonly Avalonia.StyledProperty<AtomUI.Controls.IIconTemplate?> CloseIconTemplateProperty
- public static readonly Avalonia.DirectProperty<AtomUI.Desktop.Controls.Tour, int> CurrentIndexProperty
+ public static readonly Avalonia.StyledProperty<int> CurrentIndexProperty
+ public static readonly Avalonia.StyledProperty<Avalonia.Controls.Templates.IDataTemplate?> DescriptionTemplateProperty
- public static readonly Avalonia.StyledProperty<double> GapOffsetXProperty
- public static readonly Avalonia.StyledProperty<double> GapOffsetYProperty
+ public static readonly Avalonia.StyledProperty<Avalonia.Thickness> GapProperty
- public static readonly Avalonia.StyledProperty<double> GapRadiusProperty
+ public static readonly Avalonia.StyledProperty<Avalonia.CornerRadius> GapRadiusProperty
+ public static readonly Avalonia.StyledProperty<bool> IsAutoScrollEnabledProperty
- public static readonly Avalonia.StyledProperty<bool> IsDisabledInteractionProperty
+ public static readonly Avalonia.StyledProperty<bool> IsInteractiveProperty
+ public static readonly Avalonia.StyledProperty<bool> IsMaskVisibleProperty
- public static readonly Avalonia.StyledProperty<bool> IsScrollIntoViewProperty
- public static readonly Avalonia.StyledProperty<bool> IsShowMaskProperty
- public static readonly Avalonia.StyledProperty<Avalonia.Controls.Templates.IDataTemplate?> ItemTemplateProperty
- public AtomUI.Controls.IIconTemplate? CloseIcon { get; set; }
+ public AtomUI.Controls.IIconTemplate? CloseIconTemplate { get; set; }
- public int CurrentIndex { get; private set; }
+ public int CurrentIndex { get; set; }
- public AtomUI.Collections.ItemCollection CustomActions { get; }
+ public Avalonia.Collections.AvaloniaList<Avalonia.Controls.Control> CustomActions { get; }
+ public Avalonia.Controls.Templates.IDataTemplate? DescriptionTemplate { get; set; }
+ public Avalonia.Thickness Gap { get; set; }
- public double GapOffsetX { get; set; }
- public double GapOffsetY { get; set; }
- public double GapRadius { get; set; }
+ public Avalonia.CornerRadius GapRadius { get; set; }
+ public bool IsAutoScrollEnabled { get; set; }
- public bool IsDisabledInteraction { get; set; }
+ public bool IsInteractive { get; set; }
+ public bool IsMaskVisible { get; set; }
- public bool IsScrollIntoView { get; set; }
- public bool IsShowMask { get; set; }
- [Avalonia.Metadata.InheritDataTypeFromItemsAttribute("StepsSource")] public Avalonia.Controls.Templates.IDataTemplate? ItemTemplate { get; set; }
- [Avalonia.Metadata.ContentAttribute] public AtomUI.Collections.ItemCollection Steps { get; }
+ [Avalonia.Metadata.ContentAttribute] public System.Collections.IList Steps { get; }
+ public event System.EventHandler<AtomUI.Desktop.Controls.TourClosedEventArgs>? Closed
+ public event System.EventHandler? Finished
+ public event System.EventHandler<AtomUI.Desktop.Controls.TourStepChangedEventArgs>? StepChanged
+ protected override void OnTemplateChanged(Avalonia.AvaloniaPropertyChangedEventArgs e)
```

## `AtomUI.Desktop.Controls.TourClosedEventArgs`

```diff
+ public sealed class AtomUI.Desktop.Controls.TourClosedEventArgs : System.EventArgs
+ public bool IsFinished { get; }
+ public int LastIndex { get; }
```

## `AtomUI.Desktop.Controls.TourStep`

```diff
- public static readonly Avalonia.StyledProperty<Avalonia.Controls.PathIcon?> CloseIconProperty
+ public static readonly Avalonia.StyledProperty<AtomUI.Controls.IIconTemplate?> CloseIconTemplateProperty
+ public static readonly Avalonia.StyledProperty<bool?> IsAutoScrollEnabledProperty
+ public static readonly Avalonia.StyledProperty<bool?> IsInteractiveProperty
+ public static readonly Avalonia.StyledProperty<bool?> IsMaskVisibleProperty
- public static readonly Avalonia.StyledProperty<bool?> IsScrollIntoViewProperty
- public static readonly Avalonia.StyledProperty<bool?> IsShowMaskProperty
- public Avalonia.Controls.PathIcon? CloseIcon { get; set; }
+ public AtomUI.Controls.IIconTemplate? CloseIconTemplate { get; set; }
+ public bool? IsAutoScrollEnabled { get; set; }
+ public bool? IsInteractive { get; set; }
+ public bool? IsMaskVisible { get; set; }
- public bool? IsScrollIntoView { get; set; }
- public bool? IsShowMask { get; set; }
- protected override void OnPropertyChanged(Avalonia.AvaloniaPropertyChangedEventArgs change)
```

## `AtomUI.Desktop.Controls.TourStepChangedEventArgs`

```diff
+ public sealed class AtomUI.Desktop.Controls.TourStepChangedEventArgs : System.EventArgs
+ public int NewIndex { get; }
+ public int OldIndex { get; }
```

## `AtomUI.Desktop.Controls.TourStepNavRequestEventArgs`

```diff
- public class AtomUI.Desktop.Controls.TourStepNavRequestEventArgs : System.EventArgs
- public int Index { get; }
- public TourStepNavRequestEventArgs(int index)
```

## `AtomUI.Desktop.Controls.TourStepOption`

```diff
- public class AtomUI.Desktop.Controls.TourStepOption : AtomUI.Desktop.Controls.ITourStepOption
+ public class AtomUI.Desktop.Controls.TourStepOption : AtomUI.Desktop.Controls.ITourStepOption, System.ComponentModel.INotifyPropertyChanged
- public Avalonia.Controls.PathIcon? CloseIcon { get; set; }
+ public AtomUI.Controls.IIconTemplate? CloseIconTemplate { get; set; }
+ public Avalonia.Controls.Templates.IDataTemplate? CoverTemplate { get; set; }
+ public bool? IsAutoScrollEnabled { get; set; }
+ public bool? IsInteractive { get; set; }
+ public bool? IsMaskVisible { get; set; }
- public bool? IsScrollIntoView { get; set; }
- public bool? IsShowMask { get; set; }
+ public event System.ComponentModel.PropertyChangedEventHandler? PropertyChanged
```

## `AtomUI.Desktop.Controls.TransferListView`

```diff
- public class AtomUI.Desktop.Controls.TransferListView : AtomUI.Desktop.Controls.ListView, AtomUI.Desktop.Controls.ITransferView
+ public class AtomUI.Desktop.Controls.TransferListView : AtomUI.Desktop.Controls.ListView, AtomUI.Desktop.Controls.IPagedTransferView, AtomUI.Desktop.Controls.IRemovableTransferView, AtomUI.Desktop.Controls.ITransferView
- public bool IsSupportPagination { get; }
+ private void AtomUI.Desktop.Controls.IPagedTransferView.SetPagination(bool isEnabled, int pageSize)
- private void AtomUI.Desktop.Controls.ITransferView.SetPageSize(int pageSize)
- private void AtomUI.Desktop.Controls.ITransferView.SetPaginationEnabled(bool enabled)
+ protected override void OnItemClearing(AtomUI.Desktop.Controls.ListViewItem container)
+ protected override void OnItemPrepared(AtomUI.Desktop.Controls.ListViewItem container, object? item, int viewIndex)
- protected override void PrepareListViewItem(AtomUI.Desktop.Controls.ListViewItem listItem, object? item, int index)
```

## `AtomUI.Desktop.Controls.TransferSelectionChangedEventArgs`

```diff
- public System.Collections.Generic.IList<AtomUI.Controls.EntityKey>? SourceSelectedKeys { get; }
+ public System.Collections.Generic.IReadOnlyList<AtomUI.Controls.EntityKey> SourceSelectedKeys { get; }
- public System.Collections.Generic.IList<AtomUI.Controls.EntityKey>? TargetSelectedKeys { get; }
+ public System.Collections.Generic.IReadOnlyList<AtomUI.Controls.EntityKey> TargetSelectedKeys { get; }
+ public TransferSelectionChangedEventArgs(System.Collections.Generic.IEnumerable<AtomUI.Controls.EntityKey>? sourceSelectedKeys, System.Collections.Generic.IEnumerable<AtomUI.Controls.EntityKey>? targetSelectedKeys)
- public TransferSelectionChangedEventArgs(System.Collections.Generic.IList<AtomUI.Controls.EntityKey>? sourceSelectedKeys, System.Collections.Generic.IList<AtomUI.Controls.EntityKey>? targetSelectedKeys)
```

## `AtomUI.Desktop.Controls.TransferTreeView`

```diff
- public bool IsSupportPagination { get; }
- public event System.EventHandler<AtomUI.Desktop.Controls.TransferItemsRemovedEventArgs>? ItemsRemoved
```

## `AtomUI.Desktop.Controls.TreeItemNode`

```diff
- public record AtomUI.Desktop.Controls.TreeItemNode : AtomUI.Controls.IItemKey, AtomUI.Controls.ISelectTagTextProvider, AtomUI.Controls.ITreeNode<AtomUI.Desktop.Controls.ITreeItemNode>, AtomUI.Desktop.Controls.ITreeItemNode, System.IEquatable<AtomUI.Desktop.Controls.TreeItemNode>
+ public class AtomUI.Desktop.Controls.TreeItemNode : AtomUI.Controls.IItemKey, AtomUI.Controls.ISelectTagTextProvider, AtomUI.Controls.ITreeNode<AtomUI.Desktop.Controls.ITreeItemNode>, AtomUI.Desktop.Controls.ITreeItemNode
- protected virtual System.Type EqualityContract { get; }
- protected TreeItemNode(AtomUI.Desktop.Controls.TreeItemNode original)
+ private void AtomUI.Desktop.Controls.ITreeItemNode.SetParentNode(AtomUI.Desktop.Controls.ITreeItemNode? parentNode)
- public virtual bool Equals(AtomUI.Desktop.Controls.TreeItemNode? other)
- public override bool Equals(object? obj)
- public override int GetHashCode()
- protected virtual bool PrintMembers(System.Text.StringBuilder builder)
- public override string ToString()
- public void UpdateParentNode(AtomUI.Desktop.Controls.ITreeItemNode? parentNode)
- public static bool operator ==(AtomUI.Desktop.Controls.TreeItemNode? left, AtomUI.Desktop.Controls.TreeItemNode? right)
- public static bool operator !=(AtomUI.Desktop.Controls.TreeItemNode? left, AtomUI.Desktop.Controls.TreeItemNode? right)
- public virtual AtomUI.Desktop.Controls.TreeItemNode <Clone>$()
```

## `AtomUI.Desktop.Controls.TreeSelect`

```diff
- [AtomUI.Theme.SemanticPartAttribute("clear", SelectorClass = "semantic-clear", SelectorRoute = ">> .semantic-scope-handle /template/ .semantic-clear", CrossNestedOwners = true, ContractType = typeof(Avalonia.Controls.Button), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("content", SelectorClass = "semantic-content", SelectorRoute = "/template/ .semantic-content", ContractType = typeof(Avalonia.Controls.Panel), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("input", SelectorClass = "semantic-input", SelectorRoute = "/template/ .semantic-content > .semantic-input", ContractType = typeof(AtomUI.Desktop.Controls.TextBox), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("item", SelectorClass = "semantic-item", SelectorRoute = ">> .semantic-scope-tags >> .semantic-item", CrossNestedOwners = true, ContractType = typeof(AtomUI.Desktop.Controls.Tag), Cardinality = AtomUI.Theme.SemanticPartCardinality.Multiple, RuntimeCreated = true, Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("itemContent", SelectorClass = "semantic-item-content", SelectorRoute = ">> .semantic-scope-tags >> .semantic-item /template/ .semantic-item-content", CrossNestedOwners = true, ContractType = typeof(AtomUI.Desktop.Controls.TextBlock), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("itemRemove", SelectorClass = "semantic-item-remove", SelectorRoute = ">> .semantic-scope-tags >> .semantic-item /template/ .semantic-item-remove", CrossNestedOwners = true, ContractType = typeof(AtomUI.Desktop.Controls.IconButton), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("placeholder", SelectorClass = "semantic-placeholder", SelectorRoute = "/template/ .semantic-content > .semantic-placeholder", ContractType = typeof(AtomUI.Desktop.Controls.TextBlock), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("popup.list", SelectorClass = "semantic-popup-list", SelectorRoute = "/template/ .semantic-popup-root >> .semantic-popup-list", CrossVisualRoot = true, ContractType = typeof(Avalonia.Controls.Control), RuntimeCreated = true, Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("popup.listItem", SelectorClass = "semantic-popup-list-item", SelectorRoute = "/template/ .semantic-popup-root >> .semantic-popup-list-item", CrossVisualRoot = true, ContractType = typeof(Avalonia.Controls.Primitives.TemplatedControl), Cardinality = AtomUI.Theme.SemanticPartCardinality.Multiple, RuntimeCreated = true, Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("popup.root", SelectorClass = "semantic-popup-root", SelectorRoute = "/template/ .semantic-popup-root", CrossVisualRoot = true, ContractType = typeof(Avalonia.Controls.Border), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("prefix", SelectorClass = "semantic-prefix", SelectorRoute = "/template/ .semantic-scope-input /template/ .semantic-scope-prefix > .semantic-prefix", ContractType = typeof(Avalonia.Controls.Presenters.ContentPresenter), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("suffix", SelectorClass = "semantic-suffix", SelectorRoute = "/template/ .semantic-scope-input /template/ .semantic-scope-suffix > .semantic-suffix", ContractType = typeof(Avalonia.Controls.StackPanel), Since = "6.2.0")] public class AtomUI.Desktop.Controls.TreeSelect : AtomUI.Desktop.Controls.AbstractSelect
+ [AtomUI.Theme.SemanticPartAttribute("clear", SelectorClass = "semantic-clear", SelectorRoute = ">> .semantic-scope-handle /template/ .semantic-clear", CrossNestedOwners = true, ContractType = typeof(Avalonia.Controls.Button), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("content", SelectorClass = "semantic-content", SelectorRoute = "/template/ .semantic-content", ContractType = typeof(Avalonia.Controls.Panel), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("input", SelectorClass = "semantic-input", SelectorRoute = "/template/ .semantic-content >> .semantic-input", ContractType = typeof(AtomUI.Desktop.Controls.TextBox), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("item", SelectorClass = "semantic-item", SelectorRoute = ">> .semantic-scope-tags >> .semantic-item", CrossNestedOwners = true, ContractType = typeof(AtomUI.Desktop.Controls.Tag), Cardinality = AtomUI.Theme.SemanticPartCardinality.Multiple, RuntimeCreated = true, Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("itemContent", SelectorClass = "semantic-item-content", SelectorRoute = ">> .semantic-scope-tags >> .semantic-item /template/ .semantic-item-content", CrossNestedOwners = true, ContractType = typeof(AtomUI.Desktop.Controls.TextBlock), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("itemRemove", SelectorClass = "semantic-item-remove", SelectorRoute = ">> .semantic-scope-tags >> .semantic-item /template/ .semantic-item-remove", CrossNestedOwners = true, ContractType = typeof(AtomUI.Desktop.Controls.IconButton), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("placeholder", SelectorClass = "semantic-placeholder", SelectorRoute = "/template/ .semantic-content > .semantic-placeholder", ContractType = typeof(AtomUI.Desktop.Controls.TextBlock), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("popup.list", SelectorClass = "semantic-popup-list", SelectorRoute = "/template/ .semantic-popup-root >> .semantic-popup-list", CrossVisualRoot = true, ContractType = typeof(Avalonia.Controls.Control), RuntimeCreated = true, Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("popup.listItem", SelectorClass = "semantic-popup-list-item", SelectorRoute = "/template/ .semantic-popup-root >> .semantic-popup-list-item", CrossVisualRoot = true, ContractType = typeof(Avalonia.Controls.Primitives.TemplatedControl), Cardinality = AtomUI.Theme.SemanticPartCardinality.Multiple, RuntimeCreated = true, Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("popup.root", SelectorClass = "semantic-popup-root", SelectorRoute = "/template/ .semantic-popup-root", CrossVisualRoot = true, ContractType = typeof(Avalonia.Controls.Border), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("prefix", SelectorClass = "semantic-prefix", SelectorRoute = "/template/ .semantic-scope-input /template/ .semantic-scope-prefix > .semantic-prefix", ContractType = typeof(Avalonia.Controls.Presenters.ContentPresenter), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("suffix", SelectorClass = "semantic-suffix", SelectorRoute = "/template/ .semantic-scope-input /template/ .semantic-scope-suffix > .semantic-suffix", ContractType = typeof(Avalonia.Controls.StackPanel), Since = "6.2.0")] public class AtomUI.Desktop.Controls.TreeSelect : AtomUI.Desktop.Controls.AbstractSelect
+ public static readonly Avalonia.DirectProperty<AtomUI.Desktop.Controls.TreeSelect, System.Collections.Generic.IList<AtomUI.Controls.Primitives.TreeNodePath>?> DefaultExpandedPathsProperty
+ public static readonly Avalonia.StyledProperty<bool> IsFilterEnabledProperty
- public static readonly Avalonia.StyledProperty<bool> IsShowTreeLineProperty
- public static readonly Avalonia.DirectProperty<AtomUI.Desktop.Controls.TreeSelect, System.Collections.Generic.IList<AtomUI.Controls.Primitives.TreeNodePath>?> TreeDefaultExpandedPathsProperty
+ public System.Collections.Generic.IList<AtomUI.Controls.Primitives.TreeNodePath>? DefaultExpandedPaths { get; set; }
+ public bool IsFilterEnabled { get; set; }
- public bool IsShowTreeLine { get; set; }
- public System.Collections.Generic.IList<AtomUI.Controls.Primitives.TreeNodePath>? TreeDefaultExpandedPaths { get; set; }
```

## `AtomUI.Desktop.Controls.TreeView`

```diff
+ public static readonly Avalonia.DirectProperty<AtomUI.Desktop.Controls.TreeView, System.Collections.IList> CheckedItemsProperty
- public void CheckedSubTree(AtomUI.Desktop.Controls.TreeViewItem viewItem)
- public System.Collections.Generic.ISet<object> DoUnCheckedSubTree(AtomUI.Desktop.Controls.TreeViewItem treeViewItem)
+ private protected bool MatchesDefaultExpansion(AtomUI.Desktop.Controls.TreeViewItem item)
+ private protected virtual void ReplayDefaultExpansion(bool onLoad)
+ public void SetSubtreeChecked(object item, bool isChecked)
- public void UnCheckedSubTree(AtomUI.Desktop.Controls.TreeViewItem viewItem)
+ public System.Collections.Generic.ISet<object> UncheckSubtreeWithoutUpdatingCheckedItems(object item)
```

## `AtomUI.Desktop.Controls.TreeViewFlyout`

```diff
+ public Avalonia.Styling.ControlTheme? ItemContainerTheme { get; set; }
```

## `AtomUI.Desktop.Controls.TreeViewFlyoutPresenter`

```diff
- public class AtomUI.Desktop.Controls.TreeViewFlyoutPresenter : AtomUI.Desktop.Controls.FloatableTreeView, AtomUI.Controls.IShadowMaskInfoProvider
+ public class AtomUI.Desktop.Controls.TreeViewFlyoutPresenter : AtomUI.Desktop.Controls.FloatableTreeView, AtomUI.Controls.IArrowAwareShadowMaskInfoProvider
- protected override void PrepareContainerForItemOverride(Avalonia.Controls.Control container, object? item, int index)
```

## `AtomUI.Desktop.Controls.TreeViewItem`

```diff
+ private void AtomUI.Desktop.Controls.ITreeItemNode.SetParentNode(AtomUI.Desktop.Controls.ITreeItemNode? parentNode)
```
