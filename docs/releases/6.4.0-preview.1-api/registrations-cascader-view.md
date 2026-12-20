# Registrations · 属性与事件注册 · CascaderView – GalleryReactiveUserControl

[API index · 变更索引](overview.md)

`-` 6.3.5 · `+` 6.4.0-preview.1

## `AtomUI.Desktop.Controls.CascaderView`

```diff
- FilterHighlightForegroundProperty = AvaloniaProperty.Register<CascaderView, IBrush?>(nameof(FilterHighlightForeground))
- FilterHighlightStrategyProperty = AvaloniaProperty.Register<CascaderView, TextBlockHighlightStrategy>(nameof(FilterHighlightStrategy), TextBlockHighlightStrategy.All)
+ HighlightBackgroundProperty = AvaloniaProperty.Register<CascaderView, IBrush?>(nameof(HighlightBackground))
+ HighlightFontWeightProperty = AvaloniaProperty.Register<CascaderView, FontWeight?>(nameof(HighlightFontWeight), FontWeight.Bold)
+ HighlightForegroundProperty = AvaloniaProperty.Register<CascaderView, IBrush?>(nameof(HighlightForeground))
+ HighlightModeProperty = AvaloniaProperty.Register<CascaderView, TextHighlightMode>(nameof(HighlightMode), TextHighlightMode.Match)
```

## `AtomUI.Desktop.Controls.Collapse`

```diff
- IsAccordionProperty = AbstractCollapse.IsAccordionProperty.AddOwner<Collapse>()
- IsBorderlessProperty = AvaloniaProperty.Register<Collapse, bool>(nameof(IsBorderless))
- IsGhostStyleProperty = AvaloniaProperty.Register<Collapse, bool>(nameof(IsGhostStyle))
- ItemContentPaddingProperty = AvaloniaProperty.Register<Collapse, Thickness>(nameof(ItemContentPadding))
+ ItemContentPaddingProperty = AvaloniaProperty.Register<Collapse, Thickness?>(nameof(ItemContentPadding))
- ItemHeaderPaddingProperty = AvaloniaProperty.Register<Collapse, Thickness>(nameof(ItemHeaderPadding))
+ ItemHeaderPaddingProperty = AvaloniaProperty.Register<Collapse, Thickness?>(nameof(ItemHeaderPadding))
+ StyleVariantProperty = AvaloniaProperty.Register<Collapse, FrameStyleVariant>(nameof(StyleVariant))
```

## `AtomUI.Desktop.Controls.CollapseItem`

```diff
- AddOnContentProperty = AbstractCollapseItem.AddOnContentProperty.AddOwner<CollapseItem>()
- AddOnContentTemplateProperty = AbstractCollapseItem.AddOnContentTemplateProperty.AddOwner<CollapseItem>()
- ContentPaddingProperty = AvaloniaProperty.Register<CollapseItem, Thickness>(nameof(ContentPadding))
+ ContentPaddingProperty = AvaloniaProperty.Register<CollapseItem, Thickness?>(nameof(ContentPadding))
- ExpandIconProperty = AbstractCollapseItem.ExpandIconProperty.AddOwner<CollapseItem>()
- HeaderPaddingProperty = AvaloniaProperty.Register<CollapseItem, Thickness>(nameof(HeaderPadding))
+ HeaderPaddingProperty = AvaloniaProperty.Register<CollapseItem, Thickness?>(nameof(HeaderPadding))
- IsSelectedProperty = AbstractCollapseItem.IsSelectedProperty.AddOwner<CollapseItem>()
- IsShowExpandIconProperty = AbstractCollapseItem.IsShowExpandIconProperty.AddOwner<CollapseItem>()
```

## `AtomUI.Controls.CollapseItemData`

```diff
+ IsEnabled = true
+ IsExpandIconVisible = true
```

## `AtomUI.Desktop.Controls.CollapseItemData`

```diff
- IsEnabled = true
- IsSelected = false
- IsShowExpandIcon = true
```

## `AtomUI.Toolkits.GalleryBase.Controls.ColorItemControl`

```diff
- ColorNameProperty = AvaloniaProperty.Register<ColorItemControl, string?>(nameof(ColorName))
- FocusableProperty.OverrideDefaultValue<ColorItemControl>(true)
- HexProperty = AvaloniaProperty.Register<ColorItemControl, string?>(nameof(Hex))
```

## `AtomUI.Toolkits.GalleryBase.Controls.ColorListControl`

```diff
- IsDarkProperty = AvaloniaProperty.Register<ColorListControl, bool>(nameof(IsDark), false)
- PaletteMetaInfoProperty = AvaloniaProperty.Register<ColorListControl, PaletteMetaItem?>(nameof(PaletteMetaInfo))
```

## `AtomUI.Desktop.Controls.ColorPicker`

```diff
- ColorTextFormatterProperty = AvaloniaProperty.RegisterAttached<ColorPicker, Control, Func<Color, ColorFormat, string>?>("ColorTextFormatter")
+ TextFormatterProperty = AvaloniaProperty.Register<ColorPicker, Func<Color, ColorFormat, string>?>(nameof(TextFormatter))
```

## `AtomUI.Desktop.Controls.ComboBox`

```diff
- ContentLeftAddOnProperty = AddOnDecoratedBox.ContentLeftAddOnProperty.AddOwner<ComboBox>()
- ContentLeftAddOnTemplateProperty = AddOnDecoratedBox.ContentLeftAddOnTemplateProperty.AddOwner<ComboBox>()
- ContentRightAddOnProperty = AddOnDecoratedBox.ContentRightAddOnProperty.AddOwner<ComboBox>()
- ContentRightAddOnTemplateProperty = AddOnDecoratedBox.ContentRightAddOnTemplateProperty.AddOwner<ComboBox>()
+ DropDownItemTemplateProperty = AvaloniaProperty.Register<ComboBox, IDataTemplate?>(nameof(DropDownItemTemplate))
+ InnerLeftContentProperty = AddOnDecoratedBox.InnerLeftContentProperty.AddOwner<ComboBox>()
+ InnerLeftContentTemplateProperty = AddOnDecoratedBox.InnerLeftContentTemplateProperty.AddOwner<ComboBox>()
+ InnerRightContentProperty = AddOnDecoratedBox.InnerRightContentProperty.AddOwner<ComboBox>()
+ InnerRightContentTemplateProperty = AddOnDecoratedBox.InnerRightContentTemplateProperty.AddOwner<ComboBox>()
- IsAllowClearProperty = TextBox.IsAllowClearProperty.AddOwner<ComboBox>()
+ IsClearButtonEnabledProperty = TextBox.IsClearButtonEnabledProperty.AddOwner<ComboBox>()
+ PopupHostModeProperty = AvaloniaProperty.Register<ComboBox, PopupHostMode>(nameof(PopupHostMode), PopupHostMode.Overlay)
- ShouldUseOverlayPopupProperty = AvaloniaProperty.Register<ComboBox, bool>(nameof(ShouldUseOverlayPopup), true)
```

## `AtomUI.Desktop.Controls.ComboBoxItem`

```diff
+ IsVisibleProperty.OverrideMetadata<ComboBoxItem>(new StyledPropertyMetadata<bool>(coerce: static (item, visible) => visible && !((ComboBoxItem)item)._isHiddenByFilter))
```

## `AtomUI.Desktop.Controls.CompactSpace`

```diff
- ItemSizeProperty = AvaloniaProperty.RegisterAttached<CompactSpace, Control, CompactSpaceSize>("ItemSize", defaultValue: CompactSpaceSize.Auto)
+ ItemSizeProperty = AvaloniaProperty.RegisterAttached<CompactSpace, Control, GridLength>("ItemSize", defaultValue: GridLength.Auto)
```

## `AtomUI.Desktop.Controls.ContextMenu`

```diff
- DisplayPageSizeProperty = Menu.DisplayPageSizeProperty.AddOwner<ContextMenu>()
+ MaxPopupHeightProperty = Menu.MaxPopupHeightProperty.AddOwner<ContextMenu>()
+ MaxVisibleRowsProperty = Menu.MaxVisibleRowsProperty.AddOwner<ContextMenu>()
+ PopupHostModeProperty = Menu.PopupHostModeProperty.AddOwner<ContextMenu>()
- ShouldUseOverlayPopupProperty = Menu.ShouldUseOverlayPopupProperty.AddOwner<ContextMenu>()
```

## `AtomUI.Controls.Primitives.DashedBorder`

```diff
- ClipContentToCornerRadiusProperty = AvaloniaProperty.Register<DashedBorder, bool>(nameof(ClipContentToCornerRadius))
+ IsCornerClippingEnabledProperty = AvaloniaProperty.Register<DashedBorder, bool>(nameof(IsCornerClippingEnabled))
```

## `AtomUI.Desktop.Controls.DataGrid`

```diff
- AutoGenerateColumnsProperty = AvaloniaProperty.Register<DataGrid, bool>(nameof(AutoGenerateColumns))
- CanUserFilterColumnsProperty = AvaloniaProperty.Register<DataGrid, bool>(nameof(CanUserFilterColumns), false)
- CanUserReorderColumnsProperty = AvaloniaProperty.Register<DataGrid, bool>(nameof(CanUserReorderColumns))
- CanUserReorderRowsProperty = AvaloniaProperty.Register<DataGrid, bool>(nameof(CanUserReorderRows), false)
- CanUserResizeColumnsProperty = AvaloniaProperty.Register<DataGrid, bool>(nameof(CanUserResizeColumns))
- CanUserSortColumnsProperty = AvaloniaProperty.Register<DataGrid, bool>(nameof(CanUserSortColumns), false)
+ IsColumnAutoGenerationEnabledProperty = AvaloniaProperty.Register<DataGrid, bool>(nameof(IsColumnAutoGenerationEnabled))
+ IsUserColumnFilteringEnabledProperty = AvaloniaProperty.Register<DataGrid, bool>(nameof(IsUserColumnFilteringEnabled), false)
+ IsUserColumnReorderingEnabledProperty = AvaloniaProperty.Register<DataGrid, bool>(nameof(IsUserColumnReorderingEnabled))
+ IsUserColumnResizingEnabledProperty = AvaloniaProperty.Register<DataGrid, bool>(nameof(IsUserColumnResizingEnabled))
+ IsUserColumnSortingEnabledProperty = AvaloniaProperty.Register<DataGrid, bool>(nameof(IsUserColumnSortingEnabled), false)
+ IsUserRowReorderingEnabledProperty = AvaloniaProperty.Register<DataGrid, bool>(nameof(IsUserRowReorderingEnabled), false)
```

## `AtomUI.Desktop.Controls.DataGridColumn`

```diff
- FieldIdProperty = AvaloniaProperty.Register<DataGridColumn, DataGridFieldId?>(nameof(FieldId), validate: static value => !value.HasValue || value.Value.IsValid)
+ FieldIdProperty = AvaloniaProperty.Register<DataGridColumn, DataGridFieldId?>(nameof(FieldId), validate: static value => !value.HasValue || value.Value.IsValid, coerce: static (owner, field) => { var column = (DataGridColumn)owner; column.OwningGrid?.ValidateFilterEvaluator(field, column.FilterEvaluator, column); return field; })
+ FilterEvaluatorProperty = AvaloniaProperty.Register<DataGridColumn, DataGridFilterEvaluator?>(nameof(FilterEvaluator), coerce: static (owner, evaluator) => { var column = (DataGridColumn)owner; column.OwningGrid?.ValidateFilterEvaluator(column.FieldId, evaluator, column); return evaluator; })
+ FrozenPositionProperty = AvaloniaProperty.Register<DataGridColumn, DataGridFrozenPosition>(nameof(FrozenPosition), validate: static value => value is DataGridFrozenPosition.None or DataGridFrozenPosition.Left or DataGridFrozenPosition.Right)
```

## `AtomUI.Desktop.Controls.DatePicker`

```diff
- DefaultDateTimeProperty = AvaloniaProperty.Register<DatePicker, DateTime?>(nameof(DefaultDateTime), enableDataValidation: true)
+ DefaultDateTimeProperty = AvaloniaProperty.Register<DatePicker, DateTime?>(nameof(DefaultDateTime))
```

## `AtomUI.Desktop.Controls.DateViewer`

```diff
+ IsHeaderVisibleProperty = AvaloniaProperty.Register<DateViewer, bool>(nameof(IsHeaderVisible), true)
+ IsWeekNumberColumnVisibleProperty = AvaloniaProperty.Register<DateViewer, bool?>(nameof(IsWeekNumberColumnVisible))
- ShowHeaderProperty = AvaloniaProperty.Register<DateViewer, bool>(nameof(ShowHeader), true)
- ShowWeekProperty = AvaloniaProperty.Register<DateViewer, bool>(nameof(ShowWeek))
```

## `AtomUI.Desktop.Controls.Descriptions`

```diff
+ ContentBindingProperty = AvaloniaProperty.Register<Descriptions, BindingBase?>(nameof(ContentBinding))
+ LabelBindingProperty = AvaloniaProperty.Register<Descriptions, BindingBase?>(nameof(LabelBinding))
```

## `AtomUI.Desktop.Controls.DialogButton`

```diff
+ IsCancelProperty.OverrideMetadata<DialogButton>(new StyledPropertyMetadata<bool>(coerce: CoerceShortcut))
+ IsDefaultProperty.OverrideMetadata<DialogButton>(new StyledPropertyMetadata<bool>(coerce: CoerceShortcut))
- Role = DialogButtonRole.CustomRole
+ RoleProperty = AvaloniaProperty.Register<DialogButton, DialogButtonRole>(nameof(Role), DialogButtonRole.CustomRole)
+ StandardButtonTypeProperty = AvaloniaProperty.Register<DialogButton, DialogStandardButton?>(nameof(StandardButtonType))
```

## `AtomUI.Desktop.Controls.DialogButtonBox`

```diff
- CustomButtons = new()
- DefaultStandardButtonProperty = AvaloniaProperty.Register<DialogButtonBox, DialogStandardButton>(nameof(DefaultStandardButton))
+ DefaultStandardButtonProperty = AvaloniaProperty.Register<DialogButtonBox, DialogStandardButton?>(nameof(DefaultStandardButton))
- EscapeStandardButtonProperty = AvaloniaProperty.Register<DialogButtonBox, DialogStandardButton>(nameof(EscapeStandardButton))
+ EscapeStandardButtonProperty = AvaloniaProperty.Register<DialogButtonBox, DialogStandardButton?>(nameof(EscapeStandardButton))
- StandardButtonsProperty = AvaloniaProperty.Register<DialogButtonBox, DialogStandardButtons>(nameof(StandardButtons), DialogStandardButton.NoButton)
+ StandardButtonsProperty = AvaloniaProperty.Register<DialogButtonBox, DialogStandardButton>(nameof(StandardButtons), DialogStandardButton.None)
```

## `AtomUI.Desktop.Controls.DialogOptions`

```diff
- DefaultStandardButton = DialogStandardButton.Ok
- IsMotionEnabled = true
- StandardButtons = DialogStandardButton.NoButton
+ StandardButtons = DialogStandardButton.None
```

## `AtomUI.Desktop.Controls.Drawer`

```diff
+ IsCloseButtonVisibleProperty = AvaloniaProperty.Register<Drawer, bool>(nameof(IsCloseButtonVisible), true)
- IsCloseOnMaskClickProperty = AvaloniaProperty.Register<Drawer, bool>(nameof(IsCloseOnMaskClick), true)
+ IsMaskDismissEnabledProperty = AvaloniaProperty.Register<Drawer, bool>(nameof(IsMaskDismissEnabled), true)
+ IsMaskVisibleProperty = AvaloniaProperty.Register<Drawer, bool>(nameof(IsMaskVisible), true)
- IsShowCloseButtonProperty = AvaloniaProperty.Register<Drawer, bool>(nameof(IsShowCloseButton), true)
- IsShowMaskProperty = AvaloniaProperty.Register<Drawer, bool>(nameof(IsShowMask), true)
+ PushDistanceProperty = AvaloniaProperty.Register<Drawer, Dimension>(nameof(PushDistance), new Dimension(40, DimensionUnitType.Percentage), validate: static value => double.IsFinite(value.Value) && value.Value >= 0 && (value.IsAbsolute || (value.IsPercentage && value.Value <= 100)))
- PushOffsetPercentProperty = AvaloniaProperty.Register<Drawer, double>(nameof(PushOffsetPercent))
```

## `AtomUI.Desktop.Controls.DropdownButton`

```diff
+ IsOpenIndicatorVisibleProperty = AvaloniaProperty.Register<DropdownButton, bool>(nameof(IsOpenIndicatorVisible), true)
- IsPopupMatchSelectWidthProperty = AvaloniaProperty.Register<DropdownButton, bool>(nameof(IsPopupMatchSelectWidth))
- IsShowOpenIndicatorProperty = AvaloniaProperty.Register<DropdownButton, bool>(nameof(IsShowOpenIndicator), true)
+ PopupHostModeProperty = AvaloniaProperty.Register<DropdownButton, PopupHostMode>(nameof(PopupHostMode), PopupHostMode.Overlay)
+ PopupWidthProperty = AvaloniaProperty.Register<DropdownButton, DropdownButtonPopupWidth>(nameof(PopupWidth))
- ShouldUseOverlayPopupProperty = AvaloniaProperty.Register<DropdownButton, bool>(nameof(ShouldUseOverlayPopup), true)
```

## `AtomUI.Desktop.Controls.DropdownButtonPopupWidth`

```diff
+ AtLeastButtonWidth = new(WidthKind.Minimum)
+ MatchButton = new(WidthKind.Match)
```

## `AtomUI.Desktop.Controls.Empty`

```diff
+ PresetImageProperty.OverrideDefaultValue<Empty>(PresetEmptyImage.Default)
```

## `AtomUI.Desktop.Controls.Expander`

```diff
- IsBorderlessProperty = AvaloniaProperty.Register<Expander, bool>(nameof(IsBorderless))
+ IsExpandIconVisibleProperty = AvaloniaProperty.Register<Expander, bool>(nameof(IsExpandIconVisible), true)
- IsGhostStyleProperty = AvaloniaProperty.Register<Expander, bool>(nameof(IsGhostStyle))
- IsShowExpandIconProperty = AvaloniaProperty.Register<Expander, bool>(nameof(IsShowExpandIcon), true)
+ StyleVariantProperty = AvaloniaProperty.Register<Expander, FrameStyleVariant>(nameof(StyleVariant))
```

## `AtomUI.Desktop.Controls.FloatButton`

```diff
+ NavigateUriProperty = AbstractHyperLinkButton.NavigateUriProperty.AddOwner<FloatButton>()
```

## `AtomUI.Desktop.Controls.FloatButtonHost`

```diff
+ NavigateUriProperty = AbstractHyperLinkButton.NavigateUriProperty.AddOwner<FloatButtonHost>()
```

## `AtomUI.Desktop.Controls.Flyout`

```diff
- PlacementProperty.OverrideMetadata<Flyout>(new StyledPropertyMetadata<PlacementMode>(coerce: static (sender, value) => ((Flyout)sender).RequestedPlacement.HasValue ? PlacementMode.Custom : value))
+ PopupHostModeProperty = AvaloniaProperty.Register<Flyout, PopupHostMode>(nameof(PopupHostMode), PopupHostMode.Overlay)
- RequestedPlacementProperty = PopupControl.RequestedPlacementProperty.AddOwner<Flyout>()
+ RequestedPlacementProperty = AvaloniaProperty.Register<Flyout, PlacementMode?>(nameof(RequestedPlacement))
- ShouldUseOverlayPopupProperty = AvaloniaProperty.Register<Flyout, bool>(nameof(ShouldUseOverlayPopup), true)
```

## `AtomUI.Desktop.Controls.FlyoutHost`

```diff
+ PopupHostModeProperty = Flyout.PopupHostModeProperty.AddOwner<FlyoutHost>()
- ShouldUseOverlayPopupProperty = Flyout.ShouldUseOverlayPopupProperty.AddOwner<FlyoutHost>()
- TriggerProperty = FlyoutStateHelper.TriggerTypeProperty.AddOwner<FlyoutHost>()
+ TriggerTypeProperty = FlyoutStateHelper.TriggerTypeProperty.AddOwner<FlyoutHost>()
```

## `AtomUI.Desktop.Controls.Form`

```diff
+ IsColonVisibleProperty = AvaloniaProperty.Register<Form, bool>(nameof(IsColonVisible), true)
+ IsDeleteButtonVisibleProperty = AvaloniaProperty.Register<Form, bool>(nameof(IsDeleteButtonVisible))
- IsHideItemLabelProperty = AvaloniaProperty.RegisterDirect<Form, bool>(nameof(IsHideItemLabel), o => o.IsHideItemLabel, (o, v) => o.IsHideItemLabel = v)
+ IsLabelVisibleProperty = AvaloniaProperty.Register<Form, bool>(nameof(IsLabelVisible), true)
- IsShowColonProperty = AvaloniaProperty.Register<Form, bool>(nameof(IsShowColon), true)
- IsShowItemDeleteButtonProperty = AvaloniaProperty.RegisterDirect<Form, bool>(nameof(IsShowItemDeleteButton), o => o.IsShowItemDeleteButton, (o, v) => o.IsShowItemDeleteButton = v)
+ ItemSpacingProperty = AvaloniaProperty.Register<Form, double?>(nameof(ItemSpacing), validate: value => value is null || value >= 0 && double.IsFinite(value.Value))
```

## `AtomUI.Controls.FormAssertValidator`

```diff
- Delay = TimeSpan.Zero
+ Result = FormValidateResult.Error
```

## `AtomUI.Desktop.Controls.FormItem`

```diff
- ChildrenSpacingProperty = AvaloniaProperty.Register<FormItem, double>(nameof(ChildrenSpacing))
- IsHideItemLabelProperty = AvaloniaProperty.RegisterDirect<FormItem, bool>(nameof(IsHideItemLabel), o => o.IsHideItemLabel, (o, v) => o.IsHideItemLabel = v)
+ IsLabelVisibleProperty = Form.IsLabelVisibleProperty.AddOwner<FormItem>()
```

## `AtomUI.Toolkits.GalleryBase.Configuration.GalleryBaseOptions`

```diff
- Branding = new()
- Navigation = new()
- Platform = new()
- Routes = new()
- Shell = new()
- ShowCaseZoom = new()
- SourceCodeDisplay = new()
```

## `AtomUI.Toolkits.GalleryBase.Configuration.GalleryBrandingOptions`

```diff
- AppName = "Gallery"
- Links = new List<GalleryLink>()
```

## `AtomUI.Toolkits.GalleryBase.Controls.GalleryCodeViewer`

```diff
- CodeTextProperty = AvaloniaProperty.Register<GalleryCodeViewer, string?>(nameof(CodeText))
- DarkSyntaxThemeProperty = AvaloniaProperty.Register<GalleryCodeViewer, ThemeName>(nameof(DarkSyntaxTheme), ThemeName.DarkPlus)
- LanguageProperty = AvaloniaProperty.Register<GalleryCodeViewer, string>(nameof(Language), "text")
- LightSyntaxThemeProperty = AvaloniaProperty.Register<GalleryCodeViewer, ThemeName>(nameof(LightSyntaxTheme), ThemeName.LightPlus)
- ShowLineNumbersProperty = AvaloniaProperty.Register<GalleryCodeViewer, bool>(nameof(ShowLineNumbers), true)
```

## `AtomUI.Toolkits.GalleryBase.Navigation.GalleryNavigationBuilder`

```diff
- DefaultOpenKeys = new List<EntityKey>()
```

## `AtomUI.Toolkits.GalleryBase.Navigation.GalleryNavigationViewModel`

```diff
- Activator = new()
```

## `AtomUI.Toolkits.GalleryBase.Configuration.GalleryPlatformOptions`

```diff
- ConfigureBrowserOverlayLayers = true
- CrashLogDirectoryName = "Gallery"
- EnableBrowserMediaBreakpoints = true
- EnableDesktopCrashLog = true
```

## `AtomUI.Toolkits.GalleryBase.Controls.GalleryReactiveUserControl<TViewModel>`

```diff
- ViewModelProperty = AvaloniaProperty.Register<GalleryReactiveUserControl<TViewModel>, TViewModel?>(nameof(ViewModel))
```
