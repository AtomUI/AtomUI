# `AtomUI.Desktop.Controls.dll` · API · DragValueUpdateMode – IListViewSelection

[API index · 变更索引](overview.md)

`-` 6.3.5 · `+` 6.4.0-preview.1 · `net8.0` · `net10.0` · `net11.0`

## `AtomUI.Desktop.Controls.DragValueUpdateMode`

```diff
+ public enum AtomUI.Desktop.Controls.DragValueUpdateMode : int
+ Continuous = 0
+ Manual = 2
+ OnRelease = 1
+ public DragValueUpdateMode()
```

## `AtomUI.Desktop.Controls.Drawer`

```diff
+ public static readonly Avalonia.StyledProperty<bool> IsCloseButtonVisibleProperty
- public static readonly Avalonia.StyledProperty<bool> IsCloseOnMaskClickProperty
+ public static readonly Avalonia.StyledProperty<bool> IsMaskDismissEnabledProperty
+ public static readonly Avalonia.StyledProperty<bool> IsMaskVisibleProperty
- public static readonly Avalonia.StyledProperty<bool> IsShowCloseButtonProperty
- public static readonly Avalonia.StyledProperty<bool> IsShowMaskProperty
+ public static readonly Avalonia.StyledProperty<AtomUI.Dimension> PushDistanceProperty
- public static readonly Avalonia.StyledProperty<double> PushOffsetPercentProperty
+ public bool IsCloseButtonVisible { get; set; }
- public bool IsCloseOnMaskClick { get; set; }
+ public bool IsMaskDismissEnabled { get; set; }
+ public bool IsMaskVisible { get; set; }
- public bool IsShowCloseButton { get; set; }
- public bool IsShowMask { get; set; }
+ public AtomUI.Dimension PushDistance { get; set; }
- public double PushOffsetPercent { get; set; }
```

## `AtomUI.Desktop.Controls.DrawerToken`

```diff
+ public AtomUI.Dimension PushDistance { get; set; }
- public double PushOffsetPercent { get; set; }
```

## `AtomUI.Desktop.Controls.DropdownButton`

```diff
- [AtomUI.Theme.SemanticPartAttribute("item", SelectorClass = "semantic-item", SelectorRoute = ">> .semantic-item", CrossVisualRoot = true, RuntimeCreated = true, ContractType = typeof(AtomUI.Desktop.Controls.MenuItem), Cardinality = AtomUI.Theme.SemanticPartCardinality.Multiple, Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("itemContent", SelectorClass = "semantic-item-content", SelectorRoute = ">> .semantic-item /template/ .semantic-item-content", CrossVisualRoot = true, CrossNestedOwners = true, RuntimeCreated = true, ContractType = typeof(Avalonia.Controls.Presenters.ContentPresenter), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("itemIcon", SelectorClass = "semantic-item-icon", SelectorRoute = ">> .semantic-item /template/ .semantic-item-icon", CrossVisualRoot = true, CrossNestedOwners = true, RuntimeCreated = true, ContractType = typeof(AtomUI.Controls.IconPresenter), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("itemTitle", SelectorClass = "semantic-item-title", SelectorRoute = ">> .semantic-item-title-group /template/ .semantic-item-title", CrossVisualRoot = true, CrossNestedOwners = true, RuntimeCreated = true, ContractType = typeof(Avalonia.Controls.Presenters.ContentPresenter), Cardinality = AtomUI.Theme.SemanticPartCardinality.Multiple, Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("popup.root", SelectorClass = "semantic-popup-root", SelectorRoute = ">> .semantic-popup-root", CrossVisualRoot = true, RuntimeCreated = true, ContractType = typeof(AtomUI.Desktop.Controls.ArrowDecoratedBox), Since = "6.2.0")] public class AtomUI.Desktop.Controls.DropdownButton : AtomUI.Desktop.Controls.Button
+ [AtomUI.Theme.SemanticPartAttribute("item", SelectorClass = "semantic-item", SelectorRoute = ">> .semantic-item", CrossVisualRoot = true, RuntimeCreated = true, ContractType = typeof(AtomUI.Desktop.Controls.MenuItem), Cardinality = AtomUI.Theme.SemanticPartCardinality.Multiple, Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("itemContent", SelectorClass = "semantic-item-content", SelectorRoute = ">> .semantic-item /template/ .semantic-item-content", CrossVisualRoot = true, CrossNestedOwners = true, RuntimeCreated = true, ContractType = typeof(Avalonia.Controls.Presenters.ContentPresenter), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("itemIcon", SelectorClass = "semantic-item-icon", SelectorRoute = ">> .semantic-item /template/ .semantic-item-icon", CrossVisualRoot = true, CrossNestedOwners = true, RuntimeCreated = true, ContractType = typeof(AtomUI.Controls.IconPresenter), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("itemTitle", SelectorClass = "semantic-item-title", SelectorRoute = ">> .semantic-item-title-group /template/ .semantic-item-title", CrossVisualRoot = true, CrossNestedOwners = true, RuntimeCreated = true, ContractType = typeof(Avalonia.Controls.Presenters.ContentPresenter), Cardinality = AtomUI.Theme.SemanticPartCardinality.Multiple, Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("popup.root", SelectorClass = "semantic-popup-root", SelectorRoute = ">> .semantic-popup-root", CrossVisualRoot = true, RuntimeCreated = true, ContractType = typeof(AtomUI.Desktop.Controls.ArrowDecoratedBox), Since = "6.2.0")] public class AtomUI.Desktop.Controls.DropdownButton : AtomUI.Desktop.Controls.Button, AtomUI.Desktop.Controls.IFlyoutConfigurationOwner
+ public static readonly Avalonia.StyledProperty<bool> IsOpenIndicatorVisibleProperty
- public static readonly Avalonia.StyledProperty<bool> IsPopupMatchSelectWidthProperty
- public static readonly Avalonia.StyledProperty<bool> IsShowOpenIndicatorProperty
+ public static readonly Avalonia.StyledProperty<AtomUI.Desktop.Controls.PopupHostMode> PopupHostModeProperty
+ public static readonly Avalonia.StyledProperty<AtomUI.Desktop.Controls.DropdownButtonPopupWidth> PopupWidthProperty
- public static readonly Avalonia.StyledProperty<bool> ShouldUseOverlayPopupProperty
+ public bool IsOpenIndicatorVisible { get; set; }
- public bool IsPopupMatchSelectWidth { get; set; }
- public bool IsShowOpenIndicator { get; set; }
+ public AtomUI.Desktop.Controls.PopupHostMode PopupHostMode { get; set; }
+ public AtomUI.Desktop.Controls.DropdownButtonPopupWidth PopupWidth { get; set; }
- public bool ShouldUseOverlayPopup { get; set; }
- protected override void OnApplyTemplate(Avalonia.Controls.Primitives.TemplateAppliedEventArgs e)
- protected override void OnInitialized()
```

## `AtomUI.Desktop.Controls.DropdownButtonPopupWidth`

```diff
+ public readonly readonly struct AtomUI.Desktop.Controls.DropdownButtonPopupWidth : System.IEquatable<AtomUI.Desktop.Controls.DropdownButtonPopupWidth>
+ public static AtomUI.Desktop.Controls.DropdownButtonPopupWidth AtLeastButtonWidth { get; }
+ public static AtomUI.Desktop.Controls.DropdownButtonPopupWidth Auto { get; }
+ public static AtomUI.Desktop.Controls.DropdownButtonPopupWidth MatchButton { get; }
+ public DropdownButtonPopupWidth()
+ public DropdownButtonPopupWidth(double width)
+ public bool Equals(AtomUI.Desktop.Controls.DropdownButtonPopupWidth other)
+ public override bool Equals(object obj)
+ public override int GetHashCode()
+ public static AtomUI.Desktop.Controls.DropdownButtonPopupWidth Parse(string value)
+ public override string ToString()
+ public static bool operator ==(AtomUI.Desktop.Controls.DropdownButtonPopupWidth left, AtomUI.Desktop.Controls.DropdownButtonPopupWidth right)
+ public static bool operator !=(AtomUI.Desktop.Controls.DropdownButtonPopupWidth left, AtomUI.Desktop.Controls.DropdownButtonPopupWidth right)
```

## `AtomUI.Desktop.Controls.Empty`

```diff
- [AtomUI.Theme.SemanticPartAttribute("description", SelectorClass = "semantic-description", ContractType = typeof(Avalonia.Controls.Presenters.ContentPresenter), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("footer", SelectorClass = "semantic-footer", ContractType = typeof(Avalonia.Controls.Presenters.ContentPresenter), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("image", SelectorClass = "semantic-image", ContractType = typeof(Avalonia.Controls.Control), Since = "6.2.0")] public class AtomUI.Desktop.Controls.Empty : AtomUI.Controls.Commons.AbstractEmpty
+ [AtomUI.Theme.SemanticPartAttribute("description", SelectorClass = "semantic-description", ContractType = typeof(Avalonia.Controls.Presenters.ContentPresenter), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("footer", SelectorClass = "semantic-footer", ContractType = typeof(Avalonia.Controls.Presenters.ContentPresenter), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("image", SelectorClass = "semantic-image", ContractType = typeof(Avalonia.Controls.Control), Cardinality = AtomUI.Theme.SemanticPartCardinality.Multiple, Since = "6.2.0")] public class AtomUI.Desktop.Controls.Empty : AtomUI.Controls.Commons.AbstractEmpty
```

## `AtomUI.Theme.Styling.EmptyImageStyle`

```diff
- public sealed class AtomUI.Theme.Styling.EmptyImageStyle : Avalonia.Styling.Style
+ public sealed class AtomUI.Theme.Styling.EmptyImageStyle : Avalonia.Styling.Style, System.ComponentModel.ISupportInitialize
+ private void System.ComponentModel.ISupportInitialize.BeginInit()
+ private void System.ComponentModel.ISupportInitialize.EndInit()
```

## `AtomUI.Desktop.Controls.Expander`

```diff
- [AtomUI.Theme.SemanticPartAttribute("body", SelectorClass = "semantic-body", ContractType = typeof(Avalonia.Controls.Presenters.ContentPresenter), Cardinality = AtomUI.Theme.SemanticPartCardinality.Optional, Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("header", SelectorClass = "semantic-header", ContractType = typeof(AtomUI.Controls.Primitives.PixelAlignedBorder), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("icon", SelectorClass = "semantic-icon", ContractType = typeof(AtomUI.Desktop.Controls.IconButton), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("title", SelectorClass = "semantic-title", ContractType = typeof(Avalonia.Controls.Presenters.ContentPresenter), Since = "6.2.0")] [Avalonia.Controls.Metadata.PseudoClassesAttribute({":expanded", ":up", ":down", ":left", ":right"})] public class AtomUI.Desktop.Controls.Expander : Avalonia.Controls.Expander, AtomUI.Controls.IMotionAwareControl, AtomUI.Controls.Primitives.IFocusOutlineShapeProvider
+ [AtomUI.Theme.SemanticPartAttribute("body", SelectorClass = "semantic-body", ContractType = typeof(Avalonia.Controls.Presenters.ContentPresenter), Cardinality = AtomUI.Theme.SemanticPartCardinality.Optional, Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("header", SelectorClass = "semantic-header", ContractType = typeof(AtomUI.Controls.Primitives.PixelAlignedBorder), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("icon", SelectorClass = "semantic-icon", ContractType = typeof(AtomUI.Desktop.Controls.IconButton), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("title", SelectorClass = "semantic-title", ContractType = typeof(Avalonia.Controls.Presenters.ContentPresenter), Since = "6.2.0")] [Avalonia.Controls.Metadata.PseudoClassesAttribute({":custom-header-padding", ":custom-content-padding"})] [Avalonia.Controls.Metadata.TemplatePartAttribute("PART_ExpandButton", typeof(AtomUI.Desktop.Controls.IconButton))] [Avalonia.Controls.Metadata.TemplatePartAttribute("PART_Frame", typeof(AtomUI.Controls.Primitives.DashedBorder))] [Avalonia.Controls.Metadata.TemplatePartAttribute("PART_HeaderDecorator", typeof(Avalonia.Controls.Control))] public class AtomUI.Desktop.Controls.Expander : Avalonia.Controls.Expander, AtomUI.Controls.IMotionAwareControl, AtomUI.Controls.Primitives.IFocusOutlineShapeProvider
- public static readonly Avalonia.StyledProperty<bool> IsBorderlessProperty
+ public static readonly Avalonia.StyledProperty<bool> IsExpandIconVisibleProperty
- public static readonly Avalonia.StyledProperty<bool> IsGhostStyleProperty
- public static readonly Avalonia.StyledProperty<bool> IsShowExpandIconProperty
+ public static readonly Avalonia.StyledProperty<AtomUI.Desktop.Controls.FrameStyleVariant> StyleVariantProperty
- public bool IsBorderless { get; set; }
+ public bool IsExpandIconVisible { get; set; }
- public bool IsGhostStyle { get; set; }
- public bool IsShowExpandIcon { get; set; }
+ public AtomUI.Desktop.Controls.FrameStyleVariant StyleVariant { get; set; }
+ protected override Avalonia.Automation.Peers.AutomationPeer OnCreateAutomationPeer()
+ protected override void OnTapped(Avalonia.Input.TappedEventArgs e)
```

## `AtomUI.Desktop.Controls.FeedbackHoverPauseMode`

```diff
+ public enum AtomUI.Desktop.Controls.FeedbackHoverPauseMode : int
+ AllCards = 3
+ Auto = 0
+ HoveredCard = 2
+ None = 1
+ public FeedbackHoverPauseMode()
```

## `AtomUI.Desktop.Controls.FloatButton`

```diff
+ public static readonly Avalonia.StyledProperty<System.Uri?> NavigateUriProperty
+ public System.Uri? NavigateUri { get; set; }
- private protected override void ConfigureBadge()
+ private protected override Avalonia.Controls.Control CreateBadge()
+ protected override void OnClick()
+ protected override void OnDetachedFromVisualTree(Avalonia.VisualTreeAttachmentEventArgs e)
```

## `AtomUI.Desktop.Controls.FloatButtonGroup`

```diff
- protected override Avalonia.Size MeasureOverride(Avalonia.Size availableSize)
- protected override void OnLoaded(Avalonia.Interactivity.RoutedEventArgs e)
```

## `AtomUI.Desktop.Controls.FloatButtonHost`

```diff
+ public static readonly Avalonia.StyledProperty<System.Uri?> NavigateUriProperty
+ public System.Uri? NavigateUri { get; set; }
```

## `AtomUI.Desktop.Controls.Flyout`

```diff
+ public static readonly Avalonia.StyledProperty<AtomUI.Desktop.Controls.PopupHostMode> PopupHostModeProperty
- public static readonly Avalonia.StyledProperty<bool> ShouldUseOverlayPopupProperty
+ public AtomUI.Desktop.Controls.PopupHostMode PopupHostMode { get; set; }
- public bool ShouldUseOverlayPopup { get; set; }
+ private protected void ApplyPresenterTheme(Avalonia.Styling.ControlTheme? theme)
+ private protected void BindItemsPresenter(Avalonia.Controls.ItemsControl presenter, Avalonia.Controls.ItemCollection items, Avalonia.AvaloniaProperty itemTemplate, System.Reactive.Disposables.CompositeDisposable bindings)
```

## `AtomUI.Desktop.Controls.FlyoutHost`

```diff
- [AtomUI.Theme.SemanticPartAttribute("popup.arrow", SelectorClass = "semantic-popup-arrow", SelectorRoute = ">> .semantic-popup-root >> .semantic-popup-arrow", CrossVisualRoot = true, RuntimeCreated = true, ContractType = typeof(AtomUI.Controls.ArrowIndicator), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("popup.container", SelectorClass = "semantic-popup-container", SelectorRoute = ">> .semantic-popup-root >> .semantic-popup-container", CrossVisualRoot = true, RuntimeCreated = true, ContractType = typeof(Avalonia.Controls.Border), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("popup.content", SelectorClass = "semantic-popup-content", SelectorRoute = ">> .semantic-popup-root >> .semantic-popup-content", CrossVisualRoot = true, RuntimeCreated = true, ContractType = typeof(Avalonia.Controls.Presenters.ContentPresenter), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("popup.root", SelectorClass = "semantic-popup-root", SelectorRoute = ">> .semantic-popup-root", CrossVisualRoot = true, RuntimeCreated = true, ContractType = typeof(AtomUI.Desktop.Controls.FlyoutPresenter), Since = "6.2.0")] public class AtomUI.Desktop.Controls.FlyoutHost : Avalonia.Controls.ContentControl, AtomUI.Controls.IMotionAwareControl
+ [AtomUI.Theme.SemanticPartAttribute("popup.arrow", SelectorClass = "semantic-popup-arrow", SelectorRoute = ">> .semantic-popup-root >> .semantic-popup-arrow", CrossVisualRoot = true, RuntimeCreated = true, ContractType = typeof(AtomUI.Controls.ArrowIndicator), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("popup.container", SelectorClass = "semantic-popup-container", SelectorRoute = ">> .semantic-popup-root >> .semantic-popup-container", CrossVisualRoot = true, RuntimeCreated = true, ContractType = typeof(Avalonia.Controls.Border), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("popup.content", SelectorClass = "semantic-popup-content", SelectorRoute = ">> .semantic-popup-root >> .semantic-popup-content", CrossVisualRoot = true, RuntimeCreated = true, ContractType = typeof(Avalonia.Controls.Presenters.ContentPresenter), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("popup.root", SelectorClass = "semantic-popup-root", SelectorRoute = ">> .semantic-popup-root", CrossVisualRoot = true, RuntimeCreated = true, ContractType = typeof(AtomUI.Desktop.Controls.FlyoutPresenter), Since = "6.2.0")] public class AtomUI.Desktop.Controls.FlyoutHost : Avalonia.Controls.ContentControl, AtomUI.Controls.IMotionAwareControl, AtomUI.Desktop.Controls.IFlyoutConfigurationOwner
+ public static readonly Avalonia.StyledProperty<AtomUI.Desktop.Controls.PopupHostMode> PopupHostModeProperty
- public static readonly Avalonia.StyledProperty<bool> ShouldUseOverlayPopupProperty
- public static readonly Avalonia.StyledProperty<AtomUI.Desktop.Controls.FlyoutTriggerType> TriggerProperty
+ public static readonly Avalonia.StyledProperty<AtomUI.Desktop.Controls.FlyoutTriggerType> TriggerTypeProperty
+ public AtomUI.Desktop.Controls.PopupHostMode PopupHostMode { get; set; }
- public bool ShouldUseOverlayPopup { get; set; }
- public AtomUI.Desktop.Controls.FlyoutTriggerType Trigger { get; set; }
+ public AtomUI.Desktop.Controls.FlyoutTriggerType TriggerType { get; set; }
```

## `AtomUI.Desktop.Controls.Form`

```diff
+ public static readonly Avalonia.StyledProperty<bool> IsColonVisibleProperty
+ public static readonly Avalonia.StyledProperty<bool> IsDeleteButtonVisibleProperty
- public static readonly Avalonia.DirectProperty<AtomUI.Desktop.Controls.Form, bool> IsHideItemLabelProperty
+ public static readonly Avalonia.StyledProperty<bool> IsLabelVisibleProperty
- public static readonly Avalonia.StyledProperty<bool> IsShowColonProperty
- public static readonly Avalonia.DirectProperty<AtomUI.Desktop.Controls.Form, bool> IsShowItemDeleteButtonProperty
+ public static readonly Avalonia.StyledProperty<double?> ItemSpacingProperty
+ public bool IsColonVisible { get; set; }
+ public bool IsDeleteButtonVisible { get; set; }
- public bool IsHideItemLabel { get; set; }
+ public bool IsLabelVisible { get; set; }
- public bool IsShowColon { get; set; }
- public bool IsShowItemDeleteButton { get; set; }
+ public double? ItemSpacing { get; set; }
```

## `AtomUI.Desktop.Controls.FormItem`

```diff
- public static readonly Avalonia.StyledProperty<double> ChildrenSpacingProperty
- public static readonly Avalonia.DirectProperty<AtomUI.Desktop.Controls.FormItem, bool> IsHideItemLabelProperty
+ public static readonly Avalonia.StyledProperty<bool> IsLabelVisibleProperty
- public double ChildrenSpacing { get; set; }
- public bool IsHideItemLabel { get; set; }
+ public bool IsLabelVisible { get; set; }
```

## `AtomUI.Desktop.Controls.FormItemDecorator`

```diff
- [AtomUI.Theme.TokenOwnerTransparentAttribute] public class AtomUI.Desktop.Controls.FormItemDecorator : Avalonia.Controls.Primitives.TemplatedControl, AtomUI.Controls.ICustomizableSizeTypeAware, AtomUI.Controls.IFormItemAware, AtomUI.Controls.IFormItemFeedbackAware, AtomUI.Controls.IInputControlStatusAware, AtomUI.Controls.IInputControlStyleVariantAware, AtomUI.Controls.IMotionAwareControl
+ [AtomUI.Theme.TokenOwnerTransparentAttribute] public class AtomUI.Desktop.Controls.FormItemDecorator : Avalonia.Controls.Primitives.TemplatedControl, AtomUI.Controls.ICustomizableSizeTypeAware, AtomUI.Controls.IFormItemAware, AtomUI.Controls.IFormItemFeedbackAware, AtomUI.Controls.IFormItemWrapper, AtomUI.Controls.IInputControlStatusAware, AtomUI.Controls.IInputControlStyleVariantAware, AtomUI.Controls.IMotionAwareControl
```

## `AtomUI.Desktop.Controls.FrameStyleVariant`

```diff
+ public enum AtomUI.Desktop.Controls.FrameStyleVariant : int
+ Borderless = 1
+ Ghost = 2
+ Outlined = 0
+ public FrameStyleVariant()
```

## `AtomUI.Desktop.Controls.GroupBox`

```diff
- [AtomUI.Theme.SemanticPartAttribute("content", SelectorClass = "semantic-content", ContractType = typeof(Avalonia.Controls.Presenters.ContentPresenter), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("header", SelectorClass = "semantic-header", ContractType = typeof(Avalonia.Controls.Border), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("icon", SelectorClass = "semantic-icon", ContractType = typeof(AtomUI.Controls.IconPresenter), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("title", SelectorClass = "semantic-title", ContractType = typeof(Avalonia.Controls.TextBlock), Since = "6.2.0")] public class AtomUI.Desktop.Controls.GroupBox : Avalonia.Controls.ContentControl
+ [AtomUI.Theme.SemanticPartAttribute("content", SelectorClass = "semantic-content", ContractType = typeof(Avalonia.Controls.Presenters.ContentPresenter), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("header", SelectorClass = "semantic-header", ContractType = typeof(Avalonia.Controls.Border), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("icon", SelectorClass = "semantic-icon", ContractType = typeof(AtomUI.Controls.IconPresenter), Since = "6.2.0")] [AtomUI.Theme.SemanticPartAttribute("title", SelectorClass = "semantic-title", ContractType = typeof(Avalonia.Controls.TextBlock), Since = "6.2.0")] [Avalonia.Controls.Metadata.PseudoClassesAttribute({":has-title", ":has-icon", ":custom-title"})] [Avalonia.Controls.Metadata.TemplatePartAttribute("PART_HeaderContent", typeof(Avalonia.Controls.Control))] public class AtomUI.Desktop.Controls.GroupBox : Avalonia.Controls.ContentControl
+ public static readonly Avalonia.StyledProperty<Avalonia.Controls.Templates.IDataTemplate?> HeaderTitleTemplateProperty
+ public Avalonia.Controls.Templates.IDataTemplate? HeaderTitleTemplate { get; set; }
- protected override Avalonia.Size ArrangeOverride(Avalonia.Size finalSize)
- protected override Avalonia.Size MeasureOverride(Avalonia.Size availableSize)
+ protected override Avalonia.Automation.Peers.AutomationPeer OnCreateAutomationPeer()
+ protected override void OnPropertyChanged(Avalonia.AvaloniaPropertyChangedEventArgs change)
```

## `AtomUI.Desktop.Controls.HighlightableTextBlock`

```diff
+ public static readonly Avalonia.StyledProperty<Avalonia.Media.FontWeight?> HighlightFontWeightProperty
+ public static readonly Avalonia.StyledProperty<AtomUI.Desktop.Controls.TextHighlightMode> HighlightModeProperty
+ public static readonly Avalonia.StyledProperty<System.Collections.Generic.IReadOnlyList<System.Range>?> HighlightRangesProperty
- public static readonly Avalonia.StyledProperty<AtomUI.Desktop.Controls.TextBlockHighlightStrategy> HighlightStrategyProperty
+ public static readonly Avalonia.StyledProperty<string?> HighlightTextProperty
- public static readonly Avalonia.StyledProperty<string?> HighlightWordsProperty
+ public static readonly Avalonia.StyledProperty<bool> IsCaseSensitiveProperty
+ public static readonly Avalonia.DirectProperty<AtomUI.Desktop.Controls.HighlightableTextBlock, bool> IsMatchFoundProperty
+ public static readonly Avalonia.DirectProperty<AtomUI.Desktop.Controls.HighlightableTextBlock, int> MatchCountProperty
+ public Avalonia.Media.FontWeight? HighlightFontWeight { get; set; }
+ public AtomUI.Desktop.Controls.TextHighlightMode HighlightMode { get; set; }
+ public System.Collections.Generic.IReadOnlyList<System.Range>? HighlightRanges { get; set; }
- public AtomUI.Desktop.Controls.TextBlockHighlightStrategy HighlightStrategy { get; set; }
+ public string? HighlightText { get; set; }
- public string? HighlightWords { get; set; }
+ public bool IsCaseSensitive { get; set; }
+ public bool IsMatchFound { get; }
+ public int MatchCount { get; }
- protected System.Collections.Generic.List<(int, int)> CalculateHighlightRanges(string highlightWords, string text, int firstIndex = 0)
+ protected override Avalonia.Media.TextFormatting.TextLayout CreateTextLayout(string? text)
- protected bool IsNeedHighlight(int pos, in System.Collections.Generic.List<(int, int)> ranges)
- protected virtual void NotifyBuildFilterHighlightRuns()
```

## `AtomUI.Desktop.Controls.HyperLinkButton`

```diff
- public class AtomUI.Desktop.Controls.HyperLinkButton : AtomUI.Controls.Commons.AbstractHyperLinkButton
+ [Avalonia.Controls.Metadata.PseudoClassesAttribute({":custom-loading-icon"})] public class AtomUI.Desktop.Controls.HyperLinkButton : AtomUI.Controls.Commons.AbstractHyperLinkButton
+ public static readonly Avalonia.StyledProperty<Avalonia.Controls.PathIcon?> LoadingIconProperty
+ public static readonly Avalonia.StyledProperty<Avalonia.Controls.Templates.IDataTemplate?> LoadingIndicatorTemplateProperty
+ public Avalonia.Controls.PathIcon? LoadingIcon { get; set; }
+ public Avalonia.Controls.Templates.IDataTemplate? LoadingIndicatorTemplate { get; set; }
- protected override void OnApplyTemplate(Avalonia.Controls.Primitives.TemplateAppliedEventArgs e)
+ protected override void OnPropertyChanged(Avalonia.AvaloniaPropertyChangedEventArgs change)
```

## `AtomUI.Desktop.Controls.HyperLinkButtonToken`

```diff
+ public Avalonia.Thickness IconOnlyPadding { get; set; }
+ public Avalonia.Thickness IconOnlyPaddingLG { get; set; }
+ public Avalonia.Thickness IconOnlyPaddingSM { get; set; }
- public Avalonia.Thickness IconOnyPadding { get; set; }
- public Avalonia.Thickness IconOnyPaddingLG { get; set; }
- public Avalonia.Thickness IconOnyPaddingSM { get; set; }
```

## `AtomUI.Desktop.Controls.HyperLinkTextBlock`

```diff
- [Avalonia.Controls.Metadata.PseudoClassesAttribute({":pressed"})] public class AtomUI.Desktop.Controls.HyperLinkTextBlock : Avalonia.Controls.Primitives.TemplatedControl, AtomUI.Controls.IMotionAwareControl
+ [AtomUI.Theme.SemanticPartAttribute("text", SelectorClass = "semantic-text", SelectorRoute = "/template/ .semantic-text", ContractType = typeof(AtomUI.Desktop.Controls.TextBlock), Since = "6.4.0")] [Avalonia.Controls.Metadata.PseudoClassesAttribute({":text-content"})] [Avalonia.Controls.Metadata.TemplatePartAttribute("PART_Text", typeof(AtomUI.Desktop.Controls.TextBlock))] public class AtomUI.Desktop.Controls.HyperLinkTextBlock : Avalonia.Controls.Button, AtomUI.Controls.IMotionAwareControl
- public static readonly Avalonia.Interactivity.RoutedEvent<Avalonia.Interactivity.RoutedEventArgs> ClickEvent
- public static readonly Avalonia.StyledProperty<Avalonia.Controls.ClickMode> ClickModeProperty
- public static readonly Avalonia.StyledProperty<object?> CommandParameterProperty
- public static readonly Avalonia.StyledProperty<System.Windows.Input.ICommand?> CommandProperty
- public static readonly Avalonia.StyledProperty<string?> TextProperty
- public Avalonia.Controls.ClickMode ClickMode { get; set; }
- public System.Windows.Input.ICommand? Command { get; set; }
- public object? CommandParameter { get; set; }
- public bool IsPressed { get; private set; }
- [Avalonia.Metadata.ContentAttribute] public string? Text { get; set; }
- public event System.EventHandler<Avalonia.Interactivity.RoutedEventArgs>? Click
- protected override void OnApplyTemplate(Avalonia.Controls.Primitives.TemplateAppliedEventArgs e)
- protected virtual void OnClick()
+ protected override Avalonia.Automation.Peers.AutomationPeer OnCreateAutomationPeer()
- protected override void OnDetachedFromLogicalTree(Avalonia.LogicalTree.LogicalTreeAttachmentEventArgs e)
- protected override void OnKeyDown(Avalonia.Input.KeyEventArgs e)
- protected override void OnKeyUp(Avalonia.Input.KeyEventArgs e)
- protected override void OnLostFocus(Avalonia.Input.FocusChangedEventArgs e)
- protected override void OnPointerCaptureLost(Avalonia.Input.PointerCaptureLostEventArgs e)
- protected override void OnPointerPressed(Avalonia.Input.PointerPressedEventArgs e)
- protected override void OnPointerReleased(Avalonia.Input.PointerReleasedEventArgs e)
```

## `AtomUI.Theme.Styling.HyperLinkTextBlockTextStyle`

```diff
+ public sealed class AtomUI.Theme.Styling.HyperLinkTextBlockTextStyle : Avalonia.Styling.Style
+ public HyperLinkTextBlockTextStyle()
```

## `AtomUI.Desktop.Controls.IAddOnDecoratedBox`

```diff
- public interface AtomUI.Desktop.Controls.IAddOnDecoratedBox
- [Avalonia.Metadata.DependsOnAttribute("ContentLeftAddOnTemplate")] object? ContentLeftAddOn { get; set; }
- Avalonia.Controls.Templates.IDataTemplate? ContentLeftAddOnTemplate { get; set; }
- [Avalonia.Metadata.DependsOnAttribute("ContentRightAddOnTemplate")] object? ContentRightAddOn { get; set; }
- Avalonia.Controls.Templates.IDataTemplate? ContentRightAddOnTemplate { get; set; }
- [Avalonia.Metadata.DependsOnAttribute("ExtraTemplate")] object? Extra { get; set; }
- Avalonia.Controls.Templates.IDataTemplate? ExtraTemplate { get; set; }
- [Avalonia.Metadata.DependsOnAttribute("LeftAddOnTemplate")] object? LeftAddOn { get; set; }
- Avalonia.Controls.Templates.IDataTemplate? LeftAddOnTemplate { get; set; }
- [Avalonia.Metadata.DependsOnAttribute("RightAddOnTemplate")] object? RightAddOn { get; set; }
- Avalonia.Controls.Templates.IDataTemplate? RightAddOnTemplate { get; set; }
- AtomUI.CustomizableSizeType SizeType { get; set; }
- AtomUI.Controls.InputControlStatus Status { get; set; }
- AtomUI.Controls.InputControlStyleVariant StyleVariant { get; set; }
```

## `AtomUI.Desktop.Controls.Primitives.ICandidateList`

```diff
+ int ActiveIndex { get; set; }
+ object? ActiveItem { get; set; }
- object? CandidateSelectedItem { get; set; }
- event System.EventHandler<Avalonia.Interactivity.RoutedEventArgs>? Cancel
+ event System.EventHandler<AtomUI.Desktop.Controls.Primitives.CandidateEventArgs>? Canceled
- event System.EventHandler<Avalonia.Interactivity.RoutedEventArgs>? Commit
+ event System.EventHandler<AtomUI.Desktop.Controls.Primitives.CandidateEventArgs>? Committed
- void HandleKeyDown(Avalonia.Input.KeyEventArgs e)
+ void ProcessKeyDown(Avalonia.Input.KeyEventArgs e)
+ bool TrySetActiveIndex(int index)
+ bool TrySetActiveItem(object item)
```

## `AtomUI.Desktop.Controls.ICollapseItemData`

```diff
- AtomUI.Desktop.Controls.ICollapseItemData -> AtomUI.Controls
```

## `AtomUI.Desktop.Controls.IDialog`

```diff
+ void AcceptWithResult<T>(T value)
+ void RejectWithResult<T>(T value)
```

## `AtomUI.Desktop.Controls.IListViewSelection`

```diff
+ void Toggle(int sourceIndex)
```
