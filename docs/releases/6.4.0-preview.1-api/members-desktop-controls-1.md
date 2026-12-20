# AtomUI.Desktop.Controls · CP0002

[Binary compatibility · 二进制兼容性](compatibility.md#cp0002) · [API index · 变更索引](overview.md)

6.3.5 signatures to migrate · 需要迁移的旧签名

```text
bool AtomUI.Desktop.Controls.TreeItemNode.operator !=(AtomUI.Desktop.Controls.TreeItemNode?, AtomUI.Desktop.Controls.TreeItemNode?)
bool AtomUI.Desktop.Controls.TreeItemNode.operator ==(AtomUI.Desktop.Controls.TreeItemNode?, AtomUI.Desktop.Controls.TreeItemNode?)
System.TimeSpan AtomUI.Desktop.Controls.AbstractAutoComplete.AsyncLoadDebounce.get
void AtomUI.Desktop.Controls.AbstractAutoComplete.AsyncLoadDebounce.set
Avalonia.StyledProperty<System.TimeSpan> AtomUI.Desktop.Controls.AbstractAutoComplete.AsyncLoadDebounceProperty
System.TimeSpan AtomUI.Desktop.Controls.AbstractAutoComplete.AsyncLoadTimeout.get
void AtomUI.Desktop.Controls.AbstractAutoComplete.AsyncLoadTimeout.set
Avalonia.StyledProperty<System.TimeSpan> AtomUI.Desktop.Controls.AbstractAutoComplete.AsyncLoadTimeoutProperty
void AtomUI.Desktop.Controls.AbstractAutoComplete.CandidateList.set
void AtomUI.Desktop.Controls.AbstractAutoComplete.ClearView()
void AtomUI.Desktop.Controls.AbstractAutoComplete.ConfigurePopupMinWith(double)
object? AtomUI.Desktop.Controls.AbstractAutoComplete.ContentLeftAddOn.get
void AtomUI.Desktop.Controls.AbstractAutoComplete.ContentLeftAddOn.set
Avalonia.StyledProperty<object?> AtomUI.Desktop.Controls.AbstractAutoComplete.ContentLeftAddOnProperty
Avalonia.Controls.Templates.IDataTemplate? AtomUI.Desktop.Controls.AbstractAutoComplete.ContentLeftAddOnTemplate.get
void AtomUI.Desktop.Controls.AbstractAutoComplete.ContentLeftAddOnTemplate.set
Avalonia.StyledProperty<Avalonia.Controls.Templates.IDataTemplate?> AtomUI.Desktop.Controls.AbstractAutoComplete.ContentLeftAddOnTemplateProperty
object? AtomUI.Desktop.Controls.AbstractAutoComplete.ContentRightAddOn.get
void AtomUI.Desktop.Controls.AbstractAutoComplete.ContentRightAddOn.set
Avalonia.StyledProperty<object?> AtomUI.Desktop.Controls.AbstractAutoComplete.ContentRightAddOnProperty
Avalonia.Controls.Templates.IDataTemplate? AtomUI.Desktop.Controls.AbstractAutoComplete.ContentRightAddOnTemplate.get
void AtomUI.Desktop.Controls.AbstractAutoComplete.ContentRightAddOnTemplate.set
Avalonia.StyledProperty<Avalonia.Controls.Templates.IDataTemplate?> AtomUI.Desktop.Controls.AbstractAutoComplete.ContentRightAddOnTemplateProperty
string? AtomUI.Desktop.Controls.AbstractAutoComplete.DefaultValue.get
void AtomUI.Desktop.Controls.AbstractAutoComplete.DefaultValue.set
Avalonia.StyledProperty<string?> AtomUI.Desktop.Controls.AbstractAutoComplete.DefaultValueProperty
int AtomUI.Desktop.Controls.AbstractAutoComplete.DisplayCandidateCount.get
void AtomUI.Desktop.Controls.AbstractAutoComplete.DisplayCandidateCount.set
Avalonia.StyledProperty<int> AtomUI.Desktop.Controls.AbstractAutoComplete.DisplayCandidateCountProperty
void AtomUI.Desktop.Controls.AbstractAutoComplete.HandleTextInputBoxTextChanged()
bool AtomUI.Desktop.Controls.AbstractAutoComplete.HasFocus()
bool AtomUI.Desktop.Controls.AbstractAutoComplete.IsAllowClear.get
void AtomUI.Desktop.Controls.AbstractAutoComplete.IsAllowClear.set
Avalonia.StyledProperty<bool> AtomUI.Desktop.Controls.AbstractAutoComplete.IsAllowClearProperty
bool AtomUI.Desktop.Controls.AbstractAutoComplete.IsPopupMatchSelectWidth.get
void AtomUI.Desktop.Controls.AbstractAutoComplete.IsPopupMatchSelectWidth.set
Avalonia.StyledProperty<bool> AtomUI.Desktop.Controls.AbstractAutoComplete.IsPopupMatchSelectWidthProperty
int AtomUI.Desktop.Controls.AbstractAutoComplete.MinimumPrefixLength.get
void AtomUI.Desktop.Controls.AbstractAutoComplete.MinimumPrefixLength.set
Avalonia.StyledProperty<int> AtomUI.Desktop.Controls.AbstractAutoComplete.MinimumPrefixLengthProperty
bool AtomUI.Desktop.Controls.AbstractAutoComplete.ShouldUseOverlayPopup.get
void AtomUI.Desktop.Controls.AbstractAutoComplete.ShouldUseOverlayPopup.set
Avalonia.StyledProperty<bool> AtomUI.Desktop.Controls.AbstractAutoComplete.ShouldUseOverlayPopupProperty
Avalonia.Controls.TextBox? AtomUI.Desktop.Controls.AbstractAutoComplete.TextInputBox.get
void AtomUI.Desktop.Controls.AbstractAutoComplete.TextInputBox.set
Avalonia.Thickness AtomUI.Desktop.Controls.AbstractButtonGeometryToken.IconOnyPadding.get
void AtomUI.Desktop.Controls.AbstractButtonGeometryToken.IconOnyPadding.set
Avalonia.Thickness AtomUI.Desktop.Controls.AbstractButtonGeometryToken.IconOnyPaddingLG.get
void AtomUI.Desktop.Controls.AbstractButtonGeometryToken.IconOnyPaddingLG.set
Avalonia.Thickness AtomUI.Desktop.Controls.AbstractButtonGeometryToken.IconOnyPaddingSM.get
void AtomUI.Desktop.Controls.AbstractButtonGeometryToken.IconOnyPaddingSM.set
int AtomUI.Desktop.Controls.AbstractImagePreviewer.CoverIndex.get
void AtomUI.Desktop.Controls.AbstractImagePreviewer.CoverIndex.set
Avalonia.StyledProperty<int> AtomUI.Desktop.Controls.AbstractImagePreviewer.CoverIndexProperty
AtomUI.Desktop.Controls.ImagePreviewItem? AtomUI.Desktop.Controls.AbstractImagePreviewer.CurrentItem.get
Avalonia.DirectProperty<AtomUI.Desktop.Controls.AbstractImagePreviewer, AtomUI.Desktop.Controls.ImagePreviewItem?> AtomUI.Desktop.Controls.AbstractImagePreviewer.CurrentItemProperty
AtomUI.Desktop.Controls.ImageSwitchMode? AtomUI.Desktop.Controls.AbstractImagePreviewer.ImageSwitchMode.get
Avalonia.StyledProperty<AtomUI.Desktop.Controls.ImageSwitchMode> AtomUI.Desktop.Controls.AbstractImagePreviewer.ImageSwitchModeProperty
System.Collections.Generic.IEnumerable<AtomUI.Desktop.Controls.ImagePreviewItem>? AtomUI.Desktop.Controls.AbstractImagePreviewer.ItemsSource.get
Avalonia.StyledProperty<System.Collections.Generic.IEnumerable<AtomUI.Desktop.Controls.ImagePreviewItem>?> AtomUI.Desktop.Controls.AbstractImagePreviewer.ItemsSourceProperty
void AtomUI.Desktop.Controls.AbstractPagination.EmitCurrentPageChanged(int, int, int)
void AtomUI.Desktop.Controls.AbstractPagination.HandlePageConditionChanged()
void AtomUI.Desktop.Controls.AbstractPagination.NotifyPageConditionChanged(int, int, int, long)
bool AtomUI.Desktop.Controls.AbstractPagination.TemplateConfigured
object? AtomUI.Desktop.Controls.AbstractSelect.ContentLeftAddOn.get
void AtomUI.Desktop.Controls.AbstractSelect.ContentLeftAddOn.set
Avalonia.StyledProperty<object?> AtomUI.Desktop.Controls.AbstractSelect.ContentLeftAddOnProperty
Avalonia.Controls.Templates.IDataTemplate? AtomUI.Desktop.Controls.AbstractSelect.ContentLeftAddOnTemplate.get
void AtomUI.Desktop.Controls.AbstractSelect.ContentLeftAddOnTemplate.set
Avalonia.StyledProperty<Avalonia.Controls.Templates.IDataTemplate?> AtomUI.Desktop.Controls.AbstractSelect.ContentLeftAddOnTemplateProperty
object? AtomUI.Desktop.Controls.AbstractSelect.ContentRightAddOn.get
void AtomUI.Desktop.Controls.AbstractSelect.ContentRightAddOn.set
Avalonia.StyledProperty<object?> AtomUI.Desktop.Controls.AbstractSelect.ContentRightAddOnProperty
Avalonia.Controls.Templates.IDataTemplate? AtomUI.Desktop.Controls.AbstractSelect.ContentRightAddOnTemplate.get
void AtomUI.Desktop.Controls.AbstractSelect.ContentRightAddOnTemplate.set
Avalonia.StyledProperty<Avalonia.Controls.Templates.IDataTemplate?> AtomUI.Desktop.Controls.AbstractSelect.ContentRightAddOnTemplateProperty
bool AtomUI.Desktop.Controls.AbstractSelect.IsAllowClear.get
void AtomUI.Desktop.Controls.AbstractSelect.IsAllowClear.set
Avalonia.StyledProperty<bool> AtomUI.Desktop.Controls.AbstractSelect.IsAllowClearProperty
bool AtomUI.Desktop.Controls.AbstractSelect.IsAutoClearSearchValue.get
void AtomUI.Desktop.Controls.AbstractSelect.IsAutoClearSearchValue.set
Avalonia.StyledProperty<bool> AtomUI.Desktop.Controls.AbstractSelect.IsAutoClearSearchValueProperty
bool AtomUI.Desktop.Controls.AbstractSelect.IsDefaultOpen.get
void AtomUI.Desktop.Controls.AbstractSelect.IsDefaultOpen.set
Avalonia.StyledProperty<bool> AtomUI.Desktop.Controls.AbstractSelect.IsDefaultOpenProperty
bool AtomUI.Desktop.Controls.AbstractSelect.IsFilterEnabled.get
void AtomUI.Desktop.Controls.AbstractSelect.IsFilterEnabled.set
Avalonia.StyledProperty<bool> AtomUI.Desktop.Controls.AbstractSelect.IsFilterEnabledProperty
bool AtomUI.Desktop.Controls.AbstractSelect.ShouldUseOverlayPopup.get
void AtomUI.Desktop.Controls.AbstractSelect.ShouldUseOverlayPopup.set
Avalonia.StyledProperty<bool> AtomUI.Desktop.Controls.AbstractSelect.ShouldUseOverlayPopupProperty
string AtomUI.Desktop.Controls.AbstractStatistic.DecimalSeparator.get
void AtomUI.Desktop.Controls.AbstractStatistic.DecimalSeparator.set
Avalonia.StyledProperty<string> AtomUI.Desktop.Controls.AbstractStatistic.DecimalSeparatorProperty
string AtomUI.Desktop.Controls.AbstractStatistic.GroupSeparator.get
void AtomUI.Desktop.Controls.AbstractStatistic.GroupSeparator.set
Avalonia.StyledProperty<string> AtomUI.Desktop.Controls.AbstractStatistic.GroupSeparatorProperty
int AtomUI.Desktop.Controls.AbstractStatistic.Precision.get
void AtomUI.Desktop.Controls.AbstractStatistic.Precision.set
Avalonia.StyledProperty<int> AtomUI.Desktop.Controls.AbstractStatistic.PrecisionProperty
object? AtomUI.Desktop.Controls.AutoCompleteSearchEdit.SearchButtonText.get
void AtomUI.Desktop.Controls.AutoCompleteSearchEdit.SearchButtonText.set
Avalonia.StyledProperty<string> AtomUI.Desktop.Controls.AutoCompleteSearchEdit.SearchButtonTextProperty
int AtomUI.Desktop.Controls.AutoCompleteTextArea.Lines.get
void AtomUI.Desktop.Controls.AutoCompleteTextArea.Lines.set
Avalonia.StyledProperty<int> AtomUI.Desktop.Controls.AutoCompleteTextArea.LinesProperty
AtomUI.Desktop.Controls.FlyoutTriggerType AtomUI.Desktop.Controls.AvatarGroup.FoldAvatarFlyoutTriggerType.get
void AtomUI.Desktop.Controls.AvatarGroup.FoldAvatarFlyoutTriggerType.set
Avalonia.StyledProperty<AtomUI.Desktop.Controls.FlyoutTriggerType> AtomUI.Desktop.Controls.AvatarGroup.FoldAvatarFlyoutTriggerTypeProperty
Avalonia.Media.IBrush? AtomUI.Desktop.Controls.AvatarGroup.FoldInfoAvatarBackground.get
void AtomUI.Desktop.Controls.AvatarGroup.FoldInfoAvatarBackground.set
Avalonia.StyledProperty<Avalonia.Media.IBrush?> AtomUI.Desktop.Controls.AvatarGroup.FoldInfoAvatarBackgroundProperty
Avalonia.Media.IBrush? AtomUI.Desktop.Controls.AvatarGroup.FoldInfoAvatarForeground.get
void AtomUI.Desktop.Controls.AvatarGroup.FoldInfoAvatarForeground.set
Avalonia.StyledProperty<Avalonia.Media.IBrush?> AtomUI.Desktop.Controls.AvatarGroup.FoldInfoAvatarForegroundProperty
int? AtomUI.Desktop.Controls.AvatarGroup.MaxDisplayCount.get
void AtomUI.Desktop.Controls.AvatarGroup.MaxDisplayCount.set
Avalonia.StyledProperty<int?> AtomUI.Desktop.Controls.AvatarGroup.MaxDisplayCountProperty
bool AtomUI.Desktop.Controls.BaseTabControl.TabAlignmentCenter.get
void AtomUI.Desktop.Controls.BaseTabControl.TabAlignmentCenter.set
Avalonia.StyledProperty<bool> AtomUI.Desktop.Controls.BaseTabControl.TabAlignmentCenterProperty
bool AtomUI.Desktop.Controls.BaseTabStrip.TabAlignmentCenter.get
void AtomUI.Desktop.Controls.BaseTabStrip.TabAlignmentCenter.set
Avalonia.StyledProperty<bool> AtomUI.Desktop.Controls.BaseTabStrip.TabAlignmentCenterProperty
void AtomUI.Desktop.Controls.BindableCascaderOption.UpdateParentNode(AtomUI.Desktop.Controls.ICascaderOption?)
void AtomUI.Desktop.Controls.BindableTreeItemNode.UpdateParentNode(AtomUI.Desktop.Controls.ITreeItemNode?)
Avalonia.StyledProperty<Avalonia.Thickness> AtomUI.Desktop.Controls.BorderBeam.BorderThicknessProperty
Avalonia.StyledProperty<Avalonia.CornerRadius> AtomUI.Desktop.Controls.BorderBeam.CornerRadiusProperty
bool AtomUI.Desktop.Controls.Button.EffectiveIconVisible.get
Avalonia.DirectProperty<AtomUI.Desktop.Controls.Button, bool> AtomUI.Desktop.Controls.Button.EffectiveIconVisibleProperty
bool AtomUI.Desktop.Controls.Button.IsInteractionEffectEnabled.get
void AtomUI.Desktop.Controls.Button.IsInteractionEffectEnabled.set
Avalonia.StyledProperty<bool> AtomUI.Desktop.Controls.Button.IsInteractionEffectEnabledProperty
double AtomUI.Desktop.Controls.ButtonSpinner.SpinnerHandleWidth.get
Avalonia.StyledProperty<double> AtomUI.Desktop.Controls.ButtonSpinner.SpinnerHandleWidthProperty
bool AtomUI.Desktop.Controls.Calendar.Fullscreen.get
void AtomUI.Desktop.Controls.Calendar.Fullscreen.set
Avalonia.StyledProperty<bool> AtomUI.Desktop.Controls.Calendar.FullscreenProperty
bool AtomUI.Desktop.Controls.Calendar.ShowWeek.get
void AtomUI.Desktop.Controls.Calendar.ShowWeek.set
Avalonia.StyledProperty<bool> AtomUI.Desktop.Controls.Calendar.ShowWeekProperty
Avalonia.StyledProperty<System.TimeSpan> AtomUI.Desktop.Controls.Carousel.AutoPlaySpeedProperty
Avalonia.StyledProperty<bool> AtomUI.Desktop.Controls.Carousel.IsAutoPlayProperty
Avalonia.StyledProperty<bool> AtomUI.Desktop.Controls.Carousel.IsInfiniteProperty
Avalonia.StyledProperty<bool> AtomUI.Desktop.Controls.Carousel.IsMotionEnabledProperty
Avalonia.StyledProperty<bool> AtomUI.Desktop.Controls.Carousel.IsSwipeEnabledProperty
Avalonia.Animation.IPageTransition? AtomUI.Desktop.Controls.Carousel.PageTransition.get
void AtomUI.Desktop.Controls.Carousel.PageTransition.set
Avalonia.Media.IBrush? AtomUI.Desktop.Controls.Cascader.FilterHighlightForeground.get
void AtomUI.Desktop.Controls.Cascader.FilterHighlightForeground.set
Avalonia.StyledProperty<Avalonia.Media.IBrush?> AtomUI.Desktop.Controls.Cascader.FilterHighlightForegroundProperty
AtomUI.Desktop.Controls.TextBlockHighlightStrategy AtomUI.Desktop.Controls.Cascader.FilterHighlightStrategy.get
void AtomUI.Desktop.Controls.Cascader.FilterHighlightStrategy.set
Avalonia.StyledProperty<AtomUI.Desktop.Controls.TextBlockHighlightStrategy> AtomUI.Desktop.Controls.Cascader.FilterHighlightStrategyProperty
System.Collections.IEnumerable? AtomUI.Desktop.Controls.Cascader.OptionsSource.get
Avalonia.Media.IBrush? AtomUI.Desktop.Controls.CascaderView.FilterHighlightForeground.get
void AtomUI.Desktop.Controls.CascaderView.FilterHighlightForeground.set
Avalonia.StyledProperty<Avalonia.Media.IBrush?> AtomUI.Desktop.Controls.CascaderView.FilterHighlightForegroundProperty
AtomUI.Desktop.Controls.TextBlockHighlightStrategy AtomUI.Desktop.Controls.CascaderView.FilterHighlightStrategy.get
void AtomUI.Desktop.Controls.CascaderView.FilterHighlightStrategy.set
Avalonia.StyledProperty<AtomUI.Desktop.Controls.TextBlockHighlightStrategy> AtomUI.Desktop.Controls.CascaderView.FilterHighlightStrategyProperty
Avalonia.StyledProperty<bool> AtomUI.Desktop.Controls.Collapse.IsAccordionProperty
bool AtomUI.Desktop.Controls.Collapse.IsBorderless.get
void AtomUI.Desktop.Controls.Collapse.IsBorderless.set
Avalonia.StyledProperty<bool> AtomUI.Desktop.Controls.Collapse.IsBorderlessProperty
bool AtomUI.Desktop.Controls.Collapse.IsGhostStyle.get
void AtomUI.Desktop.Controls.Collapse.IsGhostStyle.set
Avalonia.StyledProperty<bool> AtomUI.Desktop.Controls.Collapse.IsGhostStyleProperty
Avalonia.Thickness AtomUI.Desktop.Controls.Collapse.ItemContentPadding.get
Avalonia.StyledProperty<Avalonia.Thickness> AtomUI.Desktop.Controls.Collapse.ItemContentPaddingProperty
Avalonia.Thickness AtomUI.Desktop.Controls.Collapse.ItemHeaderPadding.get
Avalonia.StyledProperty<Avalonia.Thickness> AtomUI.Desktop.Controls.Collapse.ItemHeaderPaddingProperty
void AtomUI.Desktop.Controls.Collapse.PrepareCollapseItem(AtomUI.Desktop.Controls.CollapseItem, object?, int)
Avalonia.StyledProperty<object?> AtomUI.Desktop.Controls.CollapseItem.AddOnContentProperty
Avalonia.StyledProperty<Avalonia.Controls.Templates.IDataTemplate?> AtomUI.Desktop.Controls.CollapseItem.AddOnContentTemplateProperty
Avalonia.Thickness AtomUI.Desktop.Controls.CollapseItem.ContentPadding.get
Avalonia.StyledProperty<Avalonia.Thickness> AtomUI.Desktop.Controls.CollapseItem.ContentPaddingProperty
Avalonia.StyledProperty<Avalonia.Controls.PathIcon?> AtomUI.Desktop.Controls.CollapseItem.ExpandIconProperty
Avalonia.Thickness AtomUI.Desktop.Controls.CollapseItem.HeaderPadding.get
Avalonia.StyledProperty<Avalonia.Thickness> AtomUI.Desktop.Controls.CollapseItem.HeaderPaddingProperty
Avalonia.StyledProperty<bool> AtomUI.Desktop.Controls.CollapseItem.IsSelectedProperty
bool AtomUI.Desktop.Controls.CollapseItem.IsShowExpandIcon.get
void AtomUI.Desktop.Controls.CollapseItem.IsShowExpandIcon.set
Avalonia.StyledProperty<bool> AtomUI.Desktop.Controls.CollapseItem.IsShowExpandIconProperty
object? AtomUI.Desktop.Controls.ComboBox.ContentLeftAddOn.get
void AtomUI.Desktop.Controls.ComboBox.ContentLeftAddOn.set
Avalonia.StyledProperty<object?> AtomUI.Desktop.Controls.ComboBox.ContentLeftAddOnProperty
Avalonia.Controls.Templates.IDataTemplate? AtomUI.Desktop.Controls.ComboBox.ContentLeftAddOnTemplate.get
void AtomUI.Desktop.Controls.ComboBox.ContentLeftAddOnTemplate.set
Avalonia.StyledProperty<Avalonia.Controls.Templates.IDataTemplate?> AtomUI.Desktop.Controls.ComboBox.ContentLeftAddOnTemplateProperty
object? AtomUI.Desktop.Controls.ComboBox.ContentRightAddOn.get
void AtomUI.Desktop.Controls.ComboBox.ContentRightAddOn.set
Avalonia.StyledProperty<object?> AtomUI.Desktop.Controls.ComboBox.ContentRightAddOnProperty
Avalonia.Controls.Templates.IDataTemplate? AtomUI.Desktop.Controls.ComboBox.ContentRightAddOnTemplate.get
void AtomUI.Desktop.Controls.ComboBox.ContentRightAddOnTemplate.set
Avalonia.StyledProperty<Avalonia.Controls.Templates.IDataTemplate?> AtomUI.Desktop.Controls.ComboBox.ContentRightAddOnTemplateProperty
bool AtomUI.Desktop.Controls.ComboBox.IsAllowClear.get
void AtomUI.Desktop.Controls.ComboBox.IsAllowClear.set
Avalonia.StyledProperty<bool> AtomUI.Desktop.Controls.ComboBox.IsAllowClearProperty
bool AtomUI.Desktop.Controls.ComboBox.ShouldUseOverlayPopup.get
void AtomUI.Desktop.Controls.ComboBox.ShouldUseOverlayPopup.set
Avalonia.StyledProperty<bool> AtomUI.Desktop.Controls.ComboBox.ShouldUseOverlayPopupProperty
AtomUI.Desktop.Controls.CompactSpaceSize AtomUI.Desktop.Controls.CompactSpace.GetItemSize(Avalonia.Controls.Control)
Avalonia.AttachedProperty<AtomUI.Desktop.Controls.CompactSpaceSize> AtomUI.Desktop.Controls.CompactSpace.ItemSizeProperty
void AtomUI.Desktop.Controls.CompactSpace.SetItemSize(Avalonia.Controls.Control, AtomUI.Desktop.Controls.CompactSpaceSize)
AtomUI.Desktop.Controls.CompletePopulatedEventArgs.CompletePopulatedEventArgs(System.Collections.Generic.IList<AtomUI.Desktop.Controls.IAutoCompleteOption>?)
System.Collections.Generic.IList<AtomUI.Desktop.Controls.IAutoCompleteOption>? AtomUI.Desktop.Controls.CompletePopulatedEventArgs.Data.get
void AtomUI.Desktop.Controls.CompletePopulatedEventArgs.Data.init
int AtomUI.Desktop.Controls.ContextMenu.DisplayPageSize.get
void AtomUI.Desktop.Controls.ContextMenu.DisplayPageSize.set
Avalonia.StyledProperty<int> AtomUI.Desktop.Controls.ContextMenu.DisplayPageSizeProperty
bool AtomUI.Desktop.Controls.ContextMenu.ShouldUseOverlayPopup.get
void AtomUI.Desktop.Controls.ContextMenu.ShouldUseOverlayPopup.set
Avalonia.StyledProperty<bool> AtomUI.Desktop.Controls.ContextMenu.ShouldUseOverlayPopupProperty
bool AtomUI.Desktop.Controls.DateViewer.ShowHeader.get
void AtomUI.Desktop.Controls.DateViewer.ShowHeader.set
Avalonia.StyledProperty<bool> AtomUI.Desktop.Controls.DateViewer.ShowHeaderProperty
bool AtomUI.Desktop.Controls.DateViewer.ShowWeek.get
void AtomUI.Desktop.Controls.DateViewer.ShowWeek.set
Avalonia.StyledProperty<bool> AtomUI.Desktop.Controls.DateViewer.ShowWeekProperty
bool AtomUI.Desktop.Controls.DateViewerHeaderContext.ShowNextNavigation.get
void AtomUI.Desktop.Controls.DateViewerHeaderContext.ShowNextNavigation.init
bool AtomUI.Desktop.Controls.DateViewerHeaderContext.ShowPeriodNavigation.get
void AtomUI.Desktop.Controls.DateViewerHeaderContext.ShowPeriodNavigation.init
bool AtomUI.Desktop.Controls.DateViewerHeaderContext.ShowPreviousNavigation.get
void AtomUI.Desktop.Controls.DateViewerHeaderContext.ShowPreviousNavigation.init
AtomUI.Desktop.Controls.DesignTokens.ButtonTokenKey.IconOnyPadding
AtomUI.Desktop.Controls.DesignTokens.ButtonTokenKey.IconOnyPaddingLG
AtomUI.Desktop.Controls.DesignTokens.ButtonTokenKey.IconOnyPaddingSM
AtomUI.Desktop.Controls.DesignTokens.DrawerTokenKey.PushOffsetPercent
AtomUI.Desktop.Controls.DesignTokens.DropdownButtonTokenKey.IconOnyPadding
AtomUI.Desktop.Controls.DesignTokens.DropdownButtonTokenKey.IconOnyPaddingLG
AtomUI.Desktop.Controls.DesignTokens.DropdownButtonTokenKey.IconOnyPaddingSM
AtomUI.Desktop.Controls.DesignTokens.HyperLinkButtonTokenKey.IconOnyPadding
AtomUI.Desktop.Controls.DesignTokens.HyperLinkButtonTokenKey.IconOnyPaddingLG
AtomUI.Desktop.Controls.DesignTokens.HyperLinkButtonTokenKey.IconOnyPaddingSM
AtomUI.Desktop.Controls.DesignTokens.MarqueeLabelTokenKey.CycleSpace
AtomUI.Desktop.Controls.DesignTokens.MarqueeLabelTokenKey.DefaultSpeed
AtomUI.Desktop.Controls.DesignTokens.RangeTimePickerTokenKey.RangeMarginToAnchor
AtomUI.Desktop.Controls.DesignTokens.ResetButtonTokenKey.IconOnyPadding
AtomUI.Desktop.Controls.DesignTokens.ResetButtonTokenKey.IconOnyPaddingLG
AtomUI.Desktop.Controls.DesignTokens.ResetButtonTokenKey.IconOnyPaddingSM
AtomUI.Desktop.Controls.DesignTokens.SubmitButtonTokenKey.IconOnyPadding
AtomUI.Desktop.Controls.DesignTokens.SubmitButtonTokenKey.IconOnyPaddingLG
AtomUI.Desktop.Controls.DesignTokens.SubmitButtonTokenKey.IconOnyPaddingSM
AtomUI.Desktop.Controls.DesignTokens.TopNavTokenKey.HorizontalActiveBarColor
AtomUI.Desktop.Controls.DesignTokens.TopNavTokenKey.HorizontalItemBorderRadius
AtomUI.Desktop.Controls.DesignTokens.TopNavTokenKey.HorizontalItemHoverBg
AtomUI.Desktop.Controls.DesignTokens.TopNavTokenKey.HorizontalItemHoverColor
AtomUI.Desktop.Controls.DesignTokens.TopNavTokenKey.HorizontalItemMargin
AtomUI.Desktop.Controls.DesignTokens.TopNavTokenKey.HorizontalItemSelectedBg
AtomUI.Desktop.Controls.DesignTokens.TopNavTokenKey.HorizontalItemSelectedColor
AtomUI.Desktop.Controls.DesignTokens.TopNavTokenKey.HorizontalLineHeight
AtomUI.Desktop.Controls.DesignTokens.TopNavTokenKey.MenuHorizontalHeight
AtomUI.Desktop.Controls.DialogStandardButton AtomUI.Desktop.Controls.Dialog.DefaultStandardButton.get
Avalonia.StyledProperty<AtomUI.Desktop.Controls.DialogStandardButton> AtomUI.Desktop.Controls.Dialog.DefaultStandardButtonProperty
Avalonia.IAvaloniaDependencyResolver? AtomUI.Desktop.Controls.Dialog.DependencyResolver.get
void AtomUI.Desktop.Controls.Dialog.DependencyResolver.set
AtomUI.Desktop.Controls.DialogStandardButton AtomUI.Desktop.Controls.Dialog.EscapeStandardButton.get
Avalonia.StyledProperty<AtomUI.Desktop.Controls.DialogStandardButton> AtomUI.Desktop.Controls.Dialog.EscapeStandardButtonProperty
System.Threading.Tasks.Task AtomUI.Desktop.Controls.Dialog.OpenAsync(System.Threading.CancellationToken)
AtomUI.Desktop.Controls.DialogStandardButtons AtomUI.Desktop.Controls.Dialog.StandardButtons.get
Avalonia.StyledProperty<AtomUI.Desktop.Controls.DialogStandardButtons> AtomUI.Desktop.Controls.Dialog.StandardButtonsProperty
bool AtomUI.Desktop.Controls.DialogButton.IsDefaultConfirmButton.get
void AtomUI.Desktop.Controls.DialogButton.IsDefaultConfirmButton.set
bool AtomUI.Desktop.Controls.DialogButton.IsDefaultEscapeButton.get
void AtomUI.Desktop.Controls.DialogButton.IsDefaultEscapeButton.set
AtomUI.Desktop.Controls.DialogStandardButton AtomUI.Desktop.Controls.DialogButtonBox.DefaultStandardButton.get
Avalonia.StyledProperty<AtomUI.Desktop.Controls.DialogStandardButton> AtomUI.Desktop.Controls.DialogButtonBox.DefaultStandardButtonProperty
AtomUI.Desktop.Controls.DialogStandardButton AtomUI.Desktop.Controls.DialogButtonBox.EscapeStandardButton.get
Avalonia.StyledProperty<AtomUI.Desktop.Controls.DialogStandardButton> AtomUI.Desktop.Controls.DialogButtonBox.EscapeStandardButtonProperty
AtomUI.Desktop.Controls.DialogStandardButtons AtomUI.Desktop.Controls.DialogButtonBox.StandardButtons.get
Avalonia.StyledProperty<AtomUI.Desktop.Controls.DialogStandardButtons> AtomUI.Desktop.Controls.DialogButtonBox.StandardButtonsProperty
AtomUI.Desktop.Controls.DialogStandardButton AtomUI.Desktop.Controls.DialogOptions.DefaultStandardButton.get
bool AtomUI.Desktop.Controls.DialogOptions.IsMotionEnabled.get
AtomUI.Desktop.Controls.DialogStandardButtons AtomUI.Desktop.Controls.DialogOptions.StandardButtons.get
AtomUI.Desktop.Controls.DialogStandardButton.NoButton
bool AtomUI.Desktop.Controls.Drawer.IsCloseOnMaskClick.get
void AtomUI.Desktop.Controls.Drawer.IsCloseOnMaskClick.set
Avalonia.StyledProperty<bool> AtomUI.Desktop.Controls.Drawer.IsCloseOnMaskClickProperty
bool AtomUI.Desktop.Controls.Drawer.IsShowCloseButton.get
void AtomUI.Desktop.Controls.Drawer.IsShowCloseButton.set
Avalonia.StyledProperty<bool> AtomUI.Desktop.Controls.Drawer.IsShowCloseButtonProperty
bool AtomUI.Desktop.Controls.Drawer.IsShowMask.get
void AtomUI.Desktop.Controls.Drawer.IsShowMask.set
Avalonia.StyledProperty<bool> AtomUI.Desktop.Controls.Drawer.IsShowMaskProperty
double AtomUI.Desktop.Controls.Drawer.PushOffsetPercent.get
void AtomUI.Desktop.Controls.Drawer.PushOffsetPercent.set
Avalonia.StyledProperty<double> AtomUI.Desktop.Controls.Drawer.PushOffsetPercentProperty
double AtomUI.Desktop.Controls.DrawerToken.PushOffsetPercent.get
void AtomUI.Desktop.Controls.DrawerToken.PushOffsetPercent.set
bool AtomUI.Desktop.Controls.DropdownButton.IsPopupMatchSelectWidth.get
void AtomUI.Desktop.Controls.DropdownButton.IsPopupMatchSelectWidth.set
Avalonia.StyledProperty<bool> AtomUI.Desktop.Controls.DropdownButton.IsPopupMatchSelectWidthProperty
bool AtomUI.Desktop.Controls.DropdownButton.IsShowOpenIndicator.get
void AtomUI.Desktop.Controls.DropdownButton.IsShowOpenIndicator.set
Avalonia.StyledProperty<bool> AtomUI.Desktop.Controls.DropdownButton.IsShowOpenIndicatorProperty
bool AtomUI.Desktop.Controls.DropdownButton.ShouldUseOverlayPopup.get
void AtomUI.Desktop.Controls.DropdownButton.ShouldUseOverlayPopup.set
Avalonia.StyledProperty<bool> AtomUI.Desktop.Controls.DropdownButton.ShouldUseOverlayPopupProperty
bool AtomUI.Desktop.Controls.Expander.IsBorderless.get
void AtomUI.Desktop.Controls.Expander.IsBorderless.set
Avalonia.StyledProperty<bool> AtomUI.Desktop.Controls.Expander.IsBorderlessProperty
bool AtomUI.Desktop.Controls.Expander.IsGhostStyle.get
void AtomUI.Desktop.Controls.Expander.IsGhostStyle.set
Avalonia.StyledProperty<bool> AtomUI.Desktop.Controls.Expander.IsGhostStyleProperty
bool AtomUI.Desktop.Controls.Expander.IsShowExpandIcon.get
void AtomUI.Desktop.Controls.Expander.IsShowExpandIcon.set
Avalonia.StyledProperty<bool> AtomUI.Desktop.Controls.Expander.IsShowExpandIconProperty
bool AtomUI.Desktop.Controls.Flyout.ShouldUseOverlayPopup.get
void AtomUI.Desktop.Controls.Flyout.ShouldUseOverlayPopup.set
Avalonia.StyledProperty<bool> AtomUI.Desktop.Controls.Flyout.ShouldUseOverlayPopupProperty
bool AtomUI.Desktop.Controls.FlyoutHost.ShouldUseOverlayPopup.get
void AtomUI.Desktop.Controls.FlyoutHost.ShouldUseOverlayPopup.set
Avalonia.StyledProperty<bool> AtomUI.Desktop.Controls.FlyoutHost.ShouldUseOverlayPopupProperty
AtomUI.Desktop.Controls.FlyoutTriggerType AtomUI.Desktop.Controls.FlyoutHost.Trigger.get
void AtomUI.Desktop.Controls.FlyoutHost.Trigger.set
Avalonia.StyledProperty<AtomUI.Desktop.Controls.FlyoutTriggerType> AtomUI.Desktop.Controls.FlyoutHost.TriggerProperty
bool AtomUI.Desktop.Controls.Form.IsHideItemLabel.get
void AtomUI.Desktop.Controls.Form.IsHideItemLabel.set
Avalonia.DirectProperty<AtomUI.Desktop.Controls.Form, bool> AtomUI.Desktop.Controls.Form.IsHideItemLabelProperty
bool AtomUI.Desktop.Controls.Form.IsShowColon.get
void AtomUI.Desktop.Controls.Form.IsShowColon.set
Avalonia.StyledProperty<bool> AtomUI.Desktop.Controls.Form.IsShowColonProperty
bool AtomUI.Desktop.Controls.Form.IsShowItemDeleteButton.get
void AtomUI.Desktop.Controls.Form.IsShowItemDeleteButton.set
Avalonia.DirectProperty<AtomUI.Desktop.Controls.Form, bool> AtomUI.Desktop.Controls.Form.IsShowItemDeleteButtonProperty
double AtomUI.Desktop.Controls.FormItem.ChildrenSpacing.get
void AtomUI.Desktop.Controls.FormItem.ChildrenSpacing.set
Avalonia.StyledProperty<double> AtomUI.Desktop.Controls.FormItem.ChildrenSpacingProperty
bool AtomUI.Desktop.Controls.FormItem.IsHideItemLabel.get
void AtomUI.Desktop.Controls.FormItem.IsHideItemLabel.set
Avalonia.DirectProperty<AtomUI.Desktop.Controls.FormItem, bool> AtomUI.Desktop.Controls.FormItem.IsHideItemLabelProperty
AtomUI.Desktop.Controls.TextBlockHighlightStrategy AtomUI.Desktop.Controls.HighlightableTextBlock.HighlightStrategy.get
void AtomUI.Desktop.Controls.HighlightableTextBlock.HighlightStrategy.set
Avalonia.StyledProperty<AtomUI.Desktop.Controls.TextBlockHighlightStrategy> AtomUI.Desktop.Controls.HighlightableTextBlock.HighlightStrategyProperty
string? AtomUI.Desktop.Controls.HighlightableTextBlock.HighlightWords.get
void AtomUI.Desktop.Controls.HighlightableTextBlock.HighlightWords.set
Avalonia.StyledProperty<string?> AtomUI.Desktop.Controls.HighlightableTextBlock.HighlightWordsProperty
bool AtomUI.Desktop.Controls.HighlightableTextBlock.IsNeedHighlight(int, in System.Collections.Generic.List<(int, int)>)
void AtomUI.Desktop.Controls.HighlightableTextBlock.NotifyBuildFilterHighlightRuns()
Avalonia.Thickness AtomUI.Desktop.Controls.HyperLinkButtonToken.IconOnyPadding.get
void AtomUI.Desktop.Controls.HyperLinkButtonToken.IconOnyPadding.set
Avalonia.Thickness AtomUI.Desktop.Controls.HyperLinkButtonToken.IconOnyPaddingLG.get
void AtomUI.Desktop.Controls.HyperLinkButtonToken.IconOnyPaddingLG.set
Avalonia.Thickness AtomUI.Desktop.Controls.HyperLinkButtonToken.IconOnyPaddingSM.get
void AtomUI.Desktop.Controls.HyperLinkButtonToken.IconOnyPaddingSM.set
Avalonia.Interactivity.RoutedEvent<Avalonia.Interactivity.RoutedEventArgs> AtomUI.Desktop.Controls.HyperLinkTextBlock.ClickEvent
Avalonia.StyledProperty<Avalonia.Controls.ClickMode> AtomUI.Desktop.Controls.HyperLinkTextBlock.ClickModeProperty
Avalonia.StyledProperty<object?> AtomUI.Desktop.Controls.HyperLinkTextBlock.CommandParameterProperty
```
