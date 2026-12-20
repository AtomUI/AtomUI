# Registrations · 属性与事件注册 · GalleryShellOptions – Notification

[API index · 变更索引](overview.md)

`-` 6.3.5 · `+` 6.4.0-preview.1

## `AtomUI.Toolkits.GalleryBase.Configuration.GalleryShellOptions`

```diff
- InitialDesktopWindowSize = new(1300, 900)
- IsLanguageMenuEnabled = true
- IsThemeMenuEnabled = true
- IsWindowOptionsMenuEnabled = true
- MinDesktopWindowSize = new(1040, 720)
- SidebarWidth = 280
```

## `AtomUI.Toolkits.GalleryBase.Controls.GalleryShowCaseCodeDrawerHost`

```diff
- PageContentProperty = AvaloniaProperty.Register<GalleryShowCaseCodeDrawerHost, object?>(nameof(PageContent))
```

## `AtomUI.Toolkits.GalleryBase.Controls.GalleryShowCaseHeader`

```diff
- BaseClassProperty = AvaloniaProperty.Register<GalleryShowCaseHeader, string?>(nameof(BaseClass))
- CategoryProperty = AvaloniaProperty.Register<GalleryShowCaseHeader, string?>(nameof(Category))
- CategoryTagColorProperty = AvaloniaProperty.Register<GalleryShowCaseHeader, string?>(nameof(CategoryTagColor), "blue")
- DescriptionProperty = AvaloniaProperty.Register<GalleryShowCaseHeader, string?>(nameof(Description))
- IntroducedVersionProperty = AvaloniaProperty.Register<GalleryShowCaseHeader, string?>(nameof(IntroducedVersion))
- IntroducedVersionTagColorProperty = AvaloniaProperty.Register<GalleryShowCaseHeader, string?>(nameof(IntroducedVersionTagColor), "blue")
- MetadataLabelWidthProperty = AvaloniaProperty.Register<GalleryShowCaseHeader, double>(nameof(MetadataLabelWidth), double.NaN)
- MetadataValueWidthProperty = AvaloniaProperty.Register<GalleryShowCaseHeader, double>(nameof(MetadataValueWidth), double.NaN)
- NamespaceProperty = AvaloniaProperty.Register<GalleryShowCaseHeader, string?>(nameof(Namespace))
- PackageProperty = AvaloniaProperty.Register<GalleryShowCaseHeader, string?>(nameof(Package))
- StatusProperty = AvaloniaProperty.Register<GalleryShowCaseHeader, string?>(nameof(Status))
- StatusTagColorProperty = AvaloniaProperty.Register<GalleryShowCaseHeader, string?>(nameof(StatusTagColor), "success")
- SubtitleProperty = AvaloniaProperty.Register<GalleryShowCaseHeader, string?>(nameof(Subtitle))
- TitleProperty = AvaloniaProperty.Register<GalleryShowCaseHeader, string?>(nameof(Title))
```

## `AtomUI.Toolkits.GalleryBase.Controls.GalleryShowCaseHost`

```diff
- ExamplesContentProperty = AvaloniaProperty.Register<GalleryShowCaseHost, object?>(nameof(ExamplesContent))
- HeaderProperty = AvaloniaProperty.Register<GalleryShowCaseHost, object?>(nameof(Header))
- SelectedTabProperty = AvaloniaProperty.Register<GalleryShowCaseHost, GalleryShowCaseTab>(nameof(SelectedTab), GalleryShowCaseTab.Examples)
- SemanticPartsContentProperty = AvaloniaProperty.RegisterDirect<GalleryShowCaseHost, Control?>(nameof(SemanticPartsContent), host => host.SemanticPartsContent)
- SemanticPartsContentTemplateProperty = AvaloniaProperty.Register<GalleryShowCaseHost, IDataTemplate?>(nameof(SemanticPartsContentTemplate))
- StickyContentPaddingProperty = GalleryStickyTabsHost.StickyContentPaddingProperty.AddOwner<GalleryShowCaseHost>()
```

## `AtomUI.Toolkits.GalleryBase.Configuration.GalleryShowCaseZoomOptions`

```diff
- IsEnabled = true
```

## `AtomUI.Toolkits.GalleryBase.Controls.GalleryStickyTabsHost`

```diff
- ContentProperty = ContentControl.ContentProperty.AddOwner<GalleryStickyTabsHost>()
- HeaderProperty = AvaloniaProperty.Register<GalleryStickyTabsHost, object?>(nameof(Header))
- IsStickyMirrorEnabledProperty = AvaloniaProperty.Register<GalleryStickyTabsHost, bool>(nameof(IsStickyMirrorEnabled), true)
- StickyBackgroundProperty = Border.BackgroundProperty.AddOwner<GalleryStickyTabsHost>()
- StickyBorderBrushProperty = Border.BorderBrushProperty.AddOwner<GalleryStickyTabsHost>()
- StickyContentPaddingProperty = AvaloniaProperty.Register<GalleryStickyTabsHost, Thickness>(nameof(StickyContentPadding))
- StickyContentProperty = AvaloniaProperty.Register<GalleryStickyTabsHost, object?>(nameof(StickyContent))
```

## `AtomUI.Toolkits.GalleryBase.Controls.GalleryStickyTabsPanel`

```diff
- IsStickyPinnedProperty = AvaloniaProperty.RegisterDirect<GalleryStickyTabsPanel, bool>(nameof(IsStickyPinned), o => o.IsStickyPinned)
- StickyIndexProperty = AvaloniaProperty.Register<GalleryStickyTabsPanel, int>(nameof(StickyIndex), 1)
- StickyOffsetYProperty = AvaloniaProperty.Register<GalleryStickyTabsPanel, double>(nameof(StickyOffsetY))
```

## `AtomUI.Toolkits.GalleryBase.Controls.GalleryWindowTitleBar`

```diff
- MenuProperty = AvaloniaProperty.Register<GalleryWindowTitleBar, Control?>(nameof(Menu))
```

## `AtomUI.Toolkits.GalleryBase.Shell.GalleryWorkspaceViewModel`

```diff
- Router = new()
```

## `AtomUI.Desktop.Controls.GradientColorPicker`

```diff
- ColorTextFormatterProperty = AvaloniaProperty.RegisterAttached<GradientColorPicker, Control, Action<LinearGradientBrush?, ColorFormat, Avalonia.Controls.Controls>?>("ColorTextFormatter")
+ TextFormatterProperty = AvaloniaProperty.Register<GradientColorPicker, Func<LinearGradientBrush, ColorFormat, string>?>(nameof(TextFormatter))
```

## `AtomUI.Desktop.Controls.GradientColorPickerView`

```diff
- ValueProperty = AvaloniaProperty.Register<GradientColorPickerView, LinearGradientBrush?>(nameof(Value))
+ ValueProperty = AvaloniaProperty.Register<GradientColorPickerView, LinearGradientBrush?>(nameof(Value), defaultBindingMode: BindingMode.TwoWay)
```

## `AtomUI.Desktop.Controls.GroupBox`

```diff
+ HeaderTitleTemplateProperty = AvaloniaProperty.Register<GroupBox, IDataTemplate?>(nameof(HeaderTitleTemplate))
```

## `AtomUI.Desktop.Controls.HighlightableTextBlock`

```diff
+ HighlightFontWeightProperty = AvaloniaProperty.Register<HighlightableTextBlock, FontWeight?>(nameof(HighlightFontWeight), FontWeight.Bold)
+ HighlightModeProperty = AvaloniaProperty.Register<HighlightableTextBlock, TextHighlightMode>(nameof(HighlightMode), TextHighlightMode.Match)
+ HighlightRangesProperty = AvaloniaProperty.Register<HighlightableTextBlock, IReadOnlyList<Range>?>(nameof(HighlightRanges))
- HighlightStrategyProperty = AvaloniaProperty.Register<HighlightableTextBlock, TextBlockHighlightStrategy>(nameof(HighlightStrategy), TextBlockHighlightStrategy.All)
+ HighlightTextProperty = AvaloniaProperty.Register<HighlightableTextBlock, string?>(nameof(HighlightText))
- HighlightWordsProperty = AvaloniaProperty.Register<HighlightableTextBlock, string?>(nameof(HighlightWords))
+ IsCaseSensitiveProperty = AvaloniaProperty.Register<HighlightableTextBlock, bool>(nameof(IsCaseSensitive))
+ IsMatchFoundProperty = AvaloniaProperty.RegisterDirect<HighlightableTextBlock, bool>(nameof(IsMatchFound), block => block.IsMatchFound)
+ MatchCountProperty = AvaloniaProperty.RegisterDirect<HighlightableTextBlock, int>(nameof(MatchCount), block => block.MatchCount)
```

## `AtomUI.Desktop.Controls.HyperLinkButton`

```diff
+ LoadingIconProperty = Button.LoadingIconProperty.AddOwner<HyperLinkButton>()
+ LoadingIndicatorTemplateProperty = Button.LoadingIndicatorTemplateProperty.AddOwner<HyperLinkButton>()
```

## `AtomUI.Desktop.Controls.HyperLinkTextBlock`

```diff
- ClickEvent = RoutedEvent.Register<HyperLinkTextBlock, RoutedEventArgs>(nameof(Click), RoutingStrategies.Bubble)
- ClickModeProperty = AvaloniaProperty.Register<HyperLinkTextBlock, ClickMode>(nameof(ClickMode))
- CommandParameterProperty = AvaloniaProperty.Register<HyperLinkTextBlock, object?>(nameof(CommandParameter))
- CommandProperty = AvaloniaProperty.Register<HyperLinkTextBlock, ICommand?>(nameof(Command), enableDataValidation: true)
- TextProperty = TextBlock.TextProperty.AddOwner<HyperLinkTextBlock>()
```

## `AtomUI.Toolkits.GalleryBase.Controls.IconGallery`

```diff
- IconThemeTypeProperty = AvaloniaProperty.Register<IconGallery, IconThemeType?>(nameof(IconThemeType))
```

## `AtomUI.Toolkits.GalleryBase.Controls.IconInfoItem`

```diff
- IconNameProperty = AvaloniaProperty.Register<IconInfoItem, string>(nameof(IconName))
- IconProperty = AvaloniaProperty.Register<IconInfoItem, Icon?>(nameof(Icon))
- IsMotionEnabledProperty = MotionAwareControlProperty.IsMotionEnabledProperty.AddOwner<IconInfoItem>()
```

## `AtomUI.Controls.IconTemplatePresenter`

```diff
- IconTemplateProperty = AvaloniaProperty.Register<IconTemplatePresenter, IconTemplate?>(nameof(IconTemplate))
+ IconTemplateProperty = AvaloniaProperty.Register<IconTemplatePresenter, IIconTemplate?>(nameof(IconTemplate))
```

## `AtomUI.Desktop.Controls.ImagePreviewer`

```diff
+ CoverActionProperty = AvaloniaProperty.Register<ImagePreviewer, ImagePreviewCoverAction>(nameof(CoverAction), ImagePreviewCoverAction.OpenCover)
+ CoverIndexProperty = AvaloniaProperty.Register<ImagePreviewer, int?>(nameof(CoverIndex), coerce: static (_, value) => value is < 0 ? 0 : value)
- IsShowCoverMaskProperty = AvaloniaProperty.Register<ImagePreviewer, bool>(nameof(IsShowCoverMask), true)
```

## `AtomUI.Desktop.Controls.Primitives.InfoPickerInput`

```diff
- ContentLeftAddOnProperty = AddOnDecoratedBox.ContentLeftAddOnProperty.AddOwner<InfoPickerInput>()
- ContentLeftAddOnTemplateProperty = AddOnDecoratedBox.ContentLeftAddOnTemplateProperty.AddOwner<InfoPickerInput>()
- ContentRightAddOnProperty = AddOnDecoratedBox.ContentRightAddOnProperty.AddOwner<InfoPickerInput>()
- ContentRightAddOnTemplateProperty = AddOnDecoratedBox.ContentRightAddOnTemplateProperty.AddOwner<InfoPickerInput>()
+ InnerLeftContentProperty = AddOnDecoratedBox.InnerLeftContentProperty.AddOwner<InfoPickerInput>()
+ InnerLeftContentTemplateProperty = AddOnDecoratedBox.InnerLeftContentTemplateProperty.AddOwner<InfoPickerInput>()
+ InnerRightContentProperty = AddOnDecoratedBox.InnerRightContentProperty.AddOwner<InfoPickerInput>()
+ InnerRightContentTemplateProperty = AddOnDecoratedBox.InnerRightContentTemplateProperty.AddOwner<InfoPickerInput>()
- MarginToAnchorProperty = Popup.MarginToAnchorProperty.AddOwner<InfoPickerInput>()
- PickerPresenterProperty = AvaloniaProperty.Register<InfoPickerInput, Control?>(nameof(PickerPresenter))
+ PickerPresenterProperty = AvaloniaProperty.RegisterDirect<InfoPickerInput, Control?>(nameof(PickerPresenter), o => o.PickerPresenter)
+ PopupMarginToAnchorProperty = AvaloniaProperty.Register<InfoPickerInput, double>(nameof(PopupMarginToAnchor))
```

## `AtomUI.Controls.InteractionEffectAwareControlProperty`

```diff
- IsInteractionEffectEnabledProperty = AvaloniaProperty.Register<StyledElement, bool>(IsInteractionEffectEnabledPropertyName)
+ IsVisualFeedbackEnabledProperty = AvaloniaProperty.Register<StyledElement, bool>(IsVisualFeedbackEnabledPropertyName)
```

## `AtomUI.Desktop.Controls.LineEdit`

```diff
- InnerLeftContentTemplateProperty = AvaloniaProperty.Register<LineEdit, IDataTemplate?>(nameof(InnerLeftContentTemplate))
+ InnerLeftContentTemplateProperty = AddOnDecoratedBox.InnerLeftContentTemplateProperty.AddOwner<LineEdit>()
- InnerRightContentTemplateProperty = AvaloniaProperty.Register<LineEdit, IDataTemplate?>(nameof(InnerRightContentTemplate))
+ InnerRightContentTemplateProperty = AddOnDecoratedBox.InnerRightContentTemplateProperty.AddOwner<LineEdit>()
```

## `AtomUI.Desktop.Controls.ListBox`

```diff
- FilterHighlightForegroundProperty = AvaloniaProperty.Register<ListBox, IBrush?>(nameof(FilterHighlightForeground))
- FilterHighlightStrategyProperty = AvaloniaProperty.Register<ListBox, TextBlockHighlightStrategy>(nameof(FilterHighlightStrategy), TextBlockHighlightStrategy.All)
+ HighlightBackgroundProperty = AvaloniaProperty.Register<ListBox, IBrush?>(nameof(HighlightBackground))
+ HighlightFontWeightProperty = AvaloniaProperty.Register<ListBox, FontWeight?>(nameof(HighlightFontWeight), FontWeight.Bold)
+ HighlightForegroundProperty = AvaloniaProperty.Register<ListBox, IBrush?>(nameof(HighlightForeground))
+ HighlightModeProperty = AvaloniaProperty.Register<ListBox, TextHighlightMode>(nameof(HighlightMode), TextHighlightMode.Match)
+ IsLiveFilteringEnabledProperty = AvaloniaProperty.Register<ListBox, bool>(nameof(IsLiveFilteringEnabled), true)
+ IsUnmatchedItemHiddenProperty = AvaloniaProperty.Register<ListBox, bool>(nameof(IsUnmatchedItemHidden), true)
```

## `AtomUI.Desktop.Controls.ListView`

```diff
- AutoScrollToSelectedItemProperty = AvaloniaProperty.Register<ListView, bool>(nameof(AutoScrollToSelectedItem), true)
+ IsFocusWrapEnabledProperty = AvaloniaProperty.Register<ListView, bool>(nameof(IsFocusWrapEnabled), false)
+ IsInitialScrollEnabledProperty = AvaloniaProperty.Register<ListView, bool>(nameof(IsInitialScrollEnabled), true)
- IsSelectableProperty = AvaloniaProperty.Register<ListView, bool>(nameof(IsSelectable), true)
- IsSelectedChangedEvent = RoutedEvent.Register<ListView, RoutedEventArgs>("IsSelectedChanged", RoutingStrategies.Bubble)
- PageSizeProperty = AvaloniaProperty.Register<ListView, int>(nameof(PageSize), 0)
+ PageSizeProperty = AvaloniaProperty.Register<ListView, int>(nameof(PageSize), 0, validate: static size => size >= 0)
+ SelectionAccessProperty = AvaloniaProperty.Register<ListView, SelectionAccess>(nameof(SelectionAccess), SelectionAccess.Full, validate: static access => access is SelectionAccess.Full or SelectionAccess.ProgrammaticOnly or SelectionAccess.None)
- WrapSelectionProperty = AvaloniaProperty.Register<ListView, bool>(nameof(WrapSelection), false)
```

## `AtomUI.Desktop.Controls.ListViewItem`

```diff
+ IsSelectedChangedEvent = SelectingItemsControl.IsSelectedChangedEvent
```

## `AtomUI.Desktop.Controls.LunarCalendar`

```diff
- HighlightWeekendsProperty = AvaloniaProperty.Register<LunarCalendar, bool>(nameof(HighlightWeekends), true)
+ HolidayDisplayModeProperty = AvaloniaProperty.Register<LunarCalendar, LunarCalendarHolidayDisplayMode>(nameof(HolidayDisplayMode), LunarCalendarHolidayDisplayMode.NameAndMarker)
+ IsSolarTermVisibleProperty = AvaloniaProperty.Register<LunarCalendar, bool>(nameof(IsSolarTermVisible), true)
+ IsTraditionalFestivalVisibleProperty = AvaloniaProperty.Register<LunarCalendar, bool>(nameof(IsTraditionalFestivalVisible), true)
+ IsWeekendHighlightEnabledProperty = AvaloniaProperty.Register<LunarCalendar, bool>(nameof(IsWeekendHighlightEnabled), true)
- ShowHolidaysProperty = AvaloniaProperty.Register<LunarCalendar, bool>(nameof(ShowHolidays), true)
- ShowSolarTermsProperty = AvaloniaProperty.Register<LunarCalendar, bool>(nameof(ShowSolarTerms), true)
- ShowTraditionalFestivalsProperty = AvaloniaProperty.Register<LunarCalendar, bool>(nameof(ShowTraditionalFestivals), true)
```

## `AtomUI.Desktop.Controls.Mentions`

```diff
- AsyncLoadDebounceProperty = AvaloniaProperty.Register<Mentions, TimeSpan>(nameof(AsyncLoadDebounce), TimeSpan.Zero, validate: IsValidAsyncLoadDebounce)
- AsyncLoadTimeoutProperty = AvaloniaProperty.Register<Mentions, TimeSpan>(nameof(AsyncLoadTimeout), TimeSpan.FromSeconds(10))
- ContentLeftAddOnProperty = AddOnDecoratedBox.ContentLeftAddOnProperty.AddOwner<Mentions>()
- ContentLeftAddOnTemplateProperty = AddOnDecoratedBox.ContentLeftAddOnTemplateProperty.AddOwner<Mentions>()
- ContentRightAddOnProperty = AddOnDecoratedBox.ContentRightAddOnProperty.AddOwner<Mentions>()
- ContentRightAddOnTemplateProperty = AddOnDecoratedBox.ContentRightAddOnTemplateProperty.AddOwner<Mentions>()
- DisplayCandidateCountProperty = AvaloniaProperty.Register<Mentions, int>(nameof(DisplayCandidateCount), 10)
+ InnerLeftContentProperty = AddOnDecoratedBox.InnerLeftContentProperty.AddOwner<Mentions>()
+ InnerLeftContentTemplateProperty = AddOnDecoratedBox.InnerLeftContentTemplateProperty.AddOwner<Mentions>()
+ InnerRightContentProperty = AddOnDecoratedBox.InnerRightContentProperty.AddOwner<Mentions>()
+ InnerRightContentTemplateProperty = AddOnDecoratedBox.InnerRightContentTemplateProperty.AddOwner<Mentions>()
- IsAllowClearProperty = AvaloniaProperty.Register<Mentions, bool>(nameof(IsAllowClear))
+ IsClearButtonEnabledProperty = AvaloniaProperty.Register<Mentions, bool>(nameof(IsClearButtonEnabled))
- LinesProperty.OverrideDefaultValue<Mentions>(1)
- LinesProperty = TextArea.LinesProperty.AddOwner<Mentions>()
+ MaxVisibleOptionsProperty = AvaloniaProperty.Register<Mentions, int>(nameof(MaxVisibleOptions), 10, validate: static count => count > 0)
+ OptionClickedEvent = RoutedEvent.Register<Mentions, MentionOptionClickedEventArgs>(nameof(OptionClicked), RoutingStrategies.Bubble)
+ PopupHostModeProperty = AvaloniaProperty.Register<Mentions, PopupHostMode>(nameof(PopupHostMode), PopupHostMode.Overlay)
+ PreferredLinesProperty.OverrideDefaultValue<Mentions>(1)
+ PreferredLinesProperty = TextArea.PreferredLinesProperty.AddOwner<Mentions>()
+ QueryDelayProperty = AvaloniaProperty.Register<Mentions, TimeSpan>(nameof(QueryDelay), TimeSpan.Zero, validate: IsValidQueryDelay)
+ QueryTimeoutProperty = AvaloniaProperty.Register<Mentions, TimeSpan>(nameof(QueryTimeout), TimeSpan.FromSeconds(10), validate: static value => value == Timeout.InfiniteTimeSpan || IsValidQueryDelay(value))
- ShouldUseOverlayPopupProperty = AvaloniaProperty.Register<Mentions, bool>(nameof(ShouldUseOverlayPopup), true)
```

## `AtomUI.Desktop.Controls.Menu`

```diff
- DisplayPageSizeProperty = AvaloniaProperty.Register<Menu, int>(nameof(DisplayPageSize), 10)
+ MaxPopupHeightProperty = AvaloniaProperty.Register<Menu, double?>(nameof(MaxPopupHeight), inherits: true, validate: static height => height is null || height > 0 && double.IsFinite(height.Value))
+ MaxVisibleRowsProperty = AvaloniaProperty.Register<Menu, int>(nameof(MaxVisibleRows), 10, inherits: true, validate: static rows => rows > 0)
+ PopupHostModeProperty = Flyout.PopupHostModeProperty.AddOwner<Menu>()
- ShouldUseOverlayPopupProperty = Flyout.ShouldUseOverlayPopupProperty.AddOwner<Menu>()
```

## `AtomUI.Desktop.Controls.MenuFlyout`

```diff
+ MaxPopupHeightProperty = Menu.MaxPopupHeightProperty.AddOwner<MenuFlyout>()
+ MaxVisibleRowsProperty = Menu.MaxVisibleRowsProperty.AddOwner<MenuFlyout>()
+ PopupHostModeProperty.OverrideDefaultValue<MenuFlyout>(PopupHostMode.Overlay)
- ShouldUseOverlayPopupProperty.OverrideDefaultValue<MenuFlyout>(true)
```

## `AtomUI.Desktop.Controls.MenuFlyoutPresenter`

```diff
- DisplayPageSizeProperty = Menu.DisplayPageSizeProperty.AddOwner<MenuFlyoutPresenter>()
+ MaxPopupHeightProperty = Menu.MaxPopupHeightProperty.AddOwner<MenuFlyoutPresenter>()
+ MaxVisibleRowsProperty = Menu.MaxVisibleRowsProperty.AddOwner<MenuFlyoutPresenter>()
+ PopupHostModeProperty = Menu.PopupHostModeProperty.AddOwner<MenuFlyoutPresenter>()
- ShouldUseOverlayPopupProperty = Menu.ShouldUseOverlayPopupProperty.AddOwner<MenuFlyoutPresenter>()
```

## `AtomUI.Desktop.Controls.MenuItem`

```diff
- DisplayPageSizeProperty = Menu.DisplayPageSizeProperty.AddOwner<MenuItem>()
+ MaxPopupHeightProperty = Menu.MaxPopupHeightProperty.AddOwner<MenuItem>()
+ MaxVisibleRowsProperty = Menu.MaxVisibleRowsProperty.AddOwner<MenuItem>()
```

## `AtomUI.Desktop.Controls.MenuItemGroup`

```diff
+ AutoScrollToSelectedItemProperty.OverrideDefaultValue<MenuItemGroup>(false)
```

## `AtomUI.Desktop.Controls.Message`

```diff
+ Content = content
+ Expiration = expiration ?? TimeSpan.FromSeconds(3)
+ Icon = icon
+ OnClose = onClose
+ Type = type
```

## `AtomUI.Desktop.Controls.MessageBox`

```diff
- IconProperty = AvaloniaProperty.Register<MessageBox, PathIcon?>(nameof(Icon))
+ IconProperty = AvaloniaProperty.Register<MessageBox, PathIcon?>(nameof(Icon), coerce: static (owner, icon) => icon ?? ((MessageBox)owner).GetPresetIcon())
+ IsIconVisibleProperty = AvaloniaProperty.Register<MessageBox, bool>(nameof(IsIconVisible), true)
- OkButtonStyleProperty = AvaloniaProperty.Register<MessageBox, MessageBoxOkButtonStyle>(nameof(OkButtonStyle), MessageBoxOkButtonStyle.Primary)
+ OkButtonTypeProperty = AvaloniaProperty.Register<MessageBox, ButtonType?>(nameof(OkButtonType))
+ StandardButtonsProperty.OverrideDefaultValue<MessageBox>(DialogStandardButton.Ok)
- StyleProperty = AvaloniaProperty.Register<MessageBox, MessageBoxStyle>(nameof(Style), MessageBoxStyle.Information)
+ TypeProperty = AvaloniaProperty.Register<MessageBox, MessageBoxKind>(nameof(Type), MessageBoxKind.Information, validate: static kind => Enum.IsDefined(kind))
```

## `AtomUI.Desktop.Controls.MessageBoxOptions`

```diff
+ IsIconVisible = true
- IsMotionEnabled = true
- OkButtonStyle = MessageBoxOkButtonStyle.Primary
+ StandardButtons = DialogStandardButton.Ok
- Style = MessageBoxStyle.Information
+ Type = MessageBoxKind.Information
```

## `AtomUI.Desktop.Controls.MessageCard`

```diff
+ IsCloseRequestedProperty = AvaloniaProperty.Register<MessageCard, bool>(nameof(IsCloseRequested))
- IsClosedProperty = AvaloniaProperty.Register<MessageCard, bool>(nameof(IsClosed))
+ IsClosedProperty = AvaloniaProperty.RegisterDirect<MessageCard, bool>(nameof(IsClosed), card => card.IsClosed)
```

## `AtomUI.Desktop.Controls.Notification`

```diff
+ Content = content
+ Expiration = TimeSpan.FromSeconds(4.5)
+ Title = title
+ Type = type
```
