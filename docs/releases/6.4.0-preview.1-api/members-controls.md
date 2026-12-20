# AtomUI.Controls · CP0002

[Binary compatibility · 二进制兼容性](compatibility.md#cp0002) · [API index · 变更索引](overview.md)

6.3.5 signatures to migrate · 需要迁移的旧签名

```text
bool AtomUI.Controls.AbstractAvatar.IsFailed.get
Avalonia.DirectProperty<AtomUI.Controls.AbstractAvatar, bool> AtomUI.Controls.AbstractAvatar.IsFailedProperty
Avalonia.DirectProperty<AtomUI.Controls.AbstractAvatar, bool> AtomUI.Controls.AbstractAvatar.IsLoadedProperty
bool AtomUI.Controls.AbstractAvatar.IsLoading.get
Avalonia.DirectProperty<AtomUI.Controls.AbstractAvatar, bool> AtomUI.Controls.AbstractAvatar.IsLoadingProperty
bool AtomUI.Controls.AbstractCollapseItem.IsShowExpandIcon.get
void AtomUI.Controls.AbstractCollapseItem.IsShowExpandIcon.set
Avalonia.StyledProperty<bool> AtomUI.Controls.AbstractCollapseItem.IsShowExpandIconProperty
bool AtomUI.Controls.AbstractForm.ShouldValidateHiddenItems.get
bool AtomUI.Controls.AbstractFormValidator.WarningOnly.get
void AtomUI.Controls.AbstractFormValidator.WarningOnly.set
System.Func<string, string>? AtomUI.Controls.AbstractOtpInput.Formatter.get
void AtomUI.Controls.AbstractOtpInput.Formatter.set
Avalonia.StyledProperty<System.Func<string, string>?> AtomUI.Controls.AbstractOtpInput.FormatterProperty
bool AtomUI.Controls.AbstractSkeleton.IsActive.get
void AtomUI.Controls.AbstractSkeleton.IsActive.set
Avalonia.StyledProperty<bool> AtomUI.Controls.AbstractSkeleton.IsActiveProperty
void AtomUI.Controls.AbstractSkeleton.StartActiveAnimation()
void AtomUI.Controls.AbstractSkeleton.StopActiveAnimation()
Avalonia.Media.IBrush? AtomUI.Controls.AbstractSlider.TracksBrush.get
void AtomUI.Controls.AbstractSlider.TracksBrush.set
Avalonia.StyledProperty<Avalonia.Media.IBrush?> AtomUI.Controls.AbstractSlider.TracksBrushProperty
bool AtomUI.Controls.AbstractTextInput.IsAllowClear.get
void AtomUI.Controls.AbstractTextInput.IsAllowClear.set
Avalonia.StyledProperty<bool> AtomUI.Controls.AbstractTextInput.IsAllowClearProperty
bool AtomUI.Controls.AbstractTextInput.IsEnableRevealButton.get
void AtomUI.Controls.AbstractTextInput.IsEnableRevealButton.set
Avalonia.StyledProperty<bool> AtomUI.Controls.AbstractTextInput.IsEnableRevealButtonProperty
bool AtomUI.Controls.AbstractToggleSwitch.IsInteractionEffectEnabled.get
void AtomUI.Controls.AbstractToggleSwitch.IsInteractionEffectEnabled.set
Avalonia.StyledProperty<bool> AtomUI.Controls.AbstractToggleSwitch.IsInteractionEffectEnabledProperty
void AtomUI.Controls.AbstractToggleSwitch.OffContentOffset.set
Avalonia.StyledProperty<Avalonia.Point> AtomUI.Controls.AbstractToggleSwitch.OffContentOffsetProperty
void AtomUI.Controls.AbstractToggleSwitch.OnContentOffset.set
Avalonia.StyledProperty<Avalonia.Point> AtomUI.Controls.AbstractToggleSwitch.OnContentOffsetProperty
bool AtomUI.Controls.AsyncImage.IsFailed.get
Avalonia.DirectProperty<AtomUI.Controls.AsyncImage, bool> AtomUI.Controls.AsyncImage.IsFailedProperty
Avalonia.DirectProperty<AtomUI.Controls.AsyncImage, bool> AtomUI.Controls.AsyncImage.IsLoadedProperty
bool AtomUI.Controls.AsyncImage.IsLoading.get
Avalonia.DirectProperty<AtomUI.Controls.AsyncImage, bool> AtomUI.Controls.AsyncImage.IsLoadingProperty
double AtomUI.Controls.AvatarToken.TextFontSize.get
void AtomUI.Controls.AvatarToken.TextFontSize.set
double AtomUI.Controls.AvatarToken.TextFontSizeLG.get
void AtomUI.Controls.AvatarToken.TextFontSizeLG.set
double AtomUI.Controls.AvatarToken.TextFontSizeSM.get
void AtomUI.Controls.AvatarToken.TextFontSizeSM.set
AtomUI.Controls.CheckableTagGroupCheckedChangedEventArgs.CheckableTagGroupCheckedChangedEventArgs(Avalonia.Interactivity.RoutedEvent, bool, object?, object?, System.Collections.IList, System.Collections.IList)
AtomUI.Controls.Commons.AbstractBackTopFloatButton.AbstractBackTopFloatButton()
bool AtomUI.Controls.Commons.AbstractCheckBox.IsInteractionEffectEnabled.get
void AtomUI.Controls.Commons.AbstractCheckBox.IsInteractionEffectEnabled.set
Avalonia.StyledProperty<bool> AtomUI.Controls.Commons.AbstractCheckBox.IsInteractionEffectEnabledProperty
Avalonia.StyledProperty<Avalonia.Controls.Templates.IDataTemplate?> AtomUI.Controls.Commons.AbstractCheckBoxGroup.ItemTemplateProperty
AtomUI.Collections.ItemCollection AtomUI.Controls.Commons.AbstractCheckBoxGroup.Items.get
Avalonia.StyledProperty<System.Collections.IEnumerable?> AtomUI.Controls.Commons.AbstractCheckBoxGroup.ItemsSourceProperty
AtomUI.Controls.Commons.AbstractCircleProgress.AbstractCircleProgress()
double AtomUI.Controls.Commons.AbstractCircleProgress.CIRCLE_MIN_STROKE_THICKNESS
double AtomUI.Controls.Commons.AbstractCircleProgress.LARGE_CIRCLE_SIZE
double AtomUI.Controls.Commons.AbstractCircleProgress.MIDDLE_CIRCLE_SIZE
double AtomUI.Controls.Commons.AbstractCircleProgress.SMALL_CIRCLE_SIZE
System.Collections.Generic.List<AtomUI.Dimension>? AtomUI.Controls.Commons.AbstractCompositeSkeleton.ParagraphLineWidths.get
Avalonia.StyledProperty<System.Collections.Generic.List<AtomUI.Dimension>?> AtomUI.Controls.Commons.AbstractCompositeSkeleton.ParagraphLineWidthsProperty
AtomUI.Controls.Commons.AbstractCountBadge.AbstractCountBadge()
bool AtomUI.Controls.Commons.AbstractCountBadge.BadgeIsVisible.get
void AtomUI.Controls.Commons.AbstractCountBadge.BadgeIsVisible.set
Avalonia.StyledProperty<bool> AtomUI.Controls.Commons.AbstractCountBadge.BadgeIsVisibleProperty
Avalonia.StyledProperty<Avalonia.Controls.Control?> AtomUI.Controls.Commons.AbstractCountBadge.DecoratedTargetProperty
Avalonia.StyledProperty<AtomUI.Animations.AbstractMotion?> AtomUI.Controls.Commons.AbstractCountBadge.HideMotionProperty
Avalonia.StyledProperty<bool> AtomUI.Controls.Commons.AbstractCountBadge.IsBorderedProperty
Avalonia.StyledProperty<bool> AtomUI.Controls.Commons.AbstractCountBadge.IsMotionEnabledProperty
Avalonia.StyledProperty<Avalonia.Point> AtomUI.Controls.Commons.AbstractCountBadge.OffsetProperty
Avalonia.StyledProperty<AtomUI.Animations.AbstractMotion?> AtomUI.Controls.Commons.AbstractCountBadge.ShowMotionProperty
AtomUI.Controls.Commons.AbstractDotBadge.AbstractDotBadge()
bool AtomUI.Controls.Commons.AbstractDotBadge.BadgeIsVisible.get
void AtomUI.Controls.Commons.AbstractDotBadge.BadgeIsVisible.set
Avalonia.StyledProperty<bool> AtomUI.Controls.Commons.AbstractDotBadge.BadgeIsVisibleProperty
Avalonia.StyledProperty<Avalonia.Controls.Control?> AtomUI.Controls.Commons.AbstractDotBadge.DecoratedTargetProperty
Avalonia.StyledProperty<AtomUI.Animations.AbstractMotion?> AtomUI.Controls.Commons.AbstractDotBadge.HideMotionProperty
Avalonia.StyledProperty<bool> AtomUI.Controls.Commons.AbstractDotBadge.IsBorderedProperty
Avalonia.StyledProperty<bool> AtomUI.Controls.Commons.AbstractDotBadge.IsMotionEnabledProperty
Avalonia.StyledProperty<Avalonia.Point> AtomUI.Controls.Commons.AbstractDotBadge.OffsetProperty
Avalonia.StyledProperty<AtomUI.Animations.AbstractMotion?> AtomUI.Controls.Commons.AbstractDotBadge.ShowMotionProperty
string? AtomUI.Controls.Commons.AbstractEmpty.ImagePath.get
void AtomUI.Controls.Commons.AbstractEmpty.ImagePath.set
Avalonia.StyledProperty<string?> AtomUI.Controls.Commons.AbstractEmpty.ImagePathProperty
string? AtomUI.Controls.Commons.AbstractEmpty.ImageSource.get
void AtomUI.Controls.Commons.AbstractEmpty.ImageSource.set
Avalonia.StyledProperty<string?> AtomUI.Controls.Commons.AbstractEmpty.ImageSourceProperty
AtomUI.Controls.Commons.AbstractFloatButton.AbstractFloatButton()
void AtomUI.Controls.Commons.AbstractFloatButton.ConfigureDefaultIcon()
System.Uri? AtomUI.Controls.Commons.AbstractFloatButton.Href.get
void AtomUI.Controls.Commons.AbstractFloatButton.Href.set
Avalonia.StyledProperty<System.Uri?> AtomUI.Controls.Commons.AbstractFloatButton.HrefProperty
void AtomUI.Controls.Commons.AbstractFloatButton.UpdatePseudoClasses()
System.Uri? AtomUI.Controls.Commons.AbstractFloatButtonHost.Href.get
void AtomUI.Controls.Commons.AbstractFloatButtonHost.Href.set
Avalonia.StyledProperty<System.Uri?> AtomUI.Controls.Commons.AbstractFloatButtonHost.HrefProperty
void AtomUI.Controls.Commons.AbstractGeneralProgressBar.InvalidateExtraInfoSize()
double AtomUI.Controls.Commons.AbstractGeneralStepsProgressBar.ChunkHeight.get
void AtomUI.Controls.Commons.AbstractGeneralStepsProgressBar.ChunkHeight.set
Avalonia.StyledProperty<double> AtomUI.Controls.Commons.AbstractGeneralStepsProgressBar.ChunkHeightProperty
double AtomUI.Controls.Commons.AbstractGeneralStepsProgressBar.ChunkWidth.get
void AtomUI.Controls.Commons.AbstractGeneralStepsProgressBar.ChunkWidth.set
Avalonia.StyledProperty<double> AtomUI.Controls.Commons.AbstractGeneralStepsProgressBar.ChunkWidthProperty
System.Collections.Generic.List<Avalonia.Media.IBrush>? AtomUI.Controls.Commons.AbstractGeneralStepsProgressBar.StepsStrokeBrush.get
void AtomUI.Controls.Commons.AbstractGeneralStepsProgressBar.StepsStrokeBrush.set
Avalonia.StyledProperty<System.Collections.Generic.List<Avalonia.Media.IBrush>?> AtomUI.Controls.Commons.AbstractGeneralStepsProgressBar.StepsStrokeBrushProperty
bool AtomUI.Controls.Commons.AbstractIconButton.IsFlyoutOpen()
Avalonia.Media.IBrush? AtomUI.Controls.Commons.AbstractLineProgress.PercentageLabelColor.get
void AtomUI.Controls.Commons.AbstractLineProgress.PercentageLabelColor.set
Avalonia.StyledProperty<Avalonia.Media.IBrush?> AtomUI.Controls.Commons.AbstractLineProgress.PercentageLabelColorProperty
double AtomUI.Controls.Commons.AbstractMarqueeLabel.CycleSpace.get
void AtomUI.Controls.Commons.AbstractMarqueeLabel.CycleSpace.set
Avalonia.StyledProperty<double> AtomUI.Controls.Commons.AbstractMarqueeLabel.CycleSpaceProperty
double AtomUI.Controls.Commons.AbstractMarqueeLabel.MoveSpeed.get
void AtomUI.Controls.Commons.AbstractMarqueeLabel.MoveSpeed.set
Avalonia.StyledProperty<double> AtomUI.Controls.Commons.AbstractMarqueeLabel.MoveSpeedProperty
bool AtomUI.Controls.Commons.AbstractOptionButtonGroup.IsInteractionEffectEnabled.get
void AtomUI.Controls.Commons.AbstractOptionButtonGroup.IsInteractionEffectEnabled.set
Avalonia.StyledProperty<bool> AtomUI.Controls.Commons.AbstractOptionButtonGroup.IsInteractionEffectEnabledProperty
void AtomUI.Controls.Commons.AbstractOptionButtonGroup.OptionCheckedChanged.add
void AtomUI.Controls.Commons.AbstractOptionButtonGroup.OptionCheckedChanged.remove
Avalonia.Interactivity.RoutedEvent<AtomUI.Controls.OptionCheckedChangedEventArgs> AtomUI.Controls.Commons.AbstractOptionButtonGroup.OptionCheckedChangedEvent
Avalonia.Media.IBrush? AtomUI.Controls.Commons.AbstractProgressBar.GrooveBrush.get
void AtomUI.Controls.Commons.AbstractProgressBar.GrooveBrush.set
Avalonia.StyledProperty<Avalonia.Media.IBrush?> AtomUI.Controls.Commons.AbstractProgressBar.GrooveBrushProperty
double AtomUI.Controls.Commons.AbstractProgressBar.IndicatorThickness.get
void AtomUI.Controls.Commons.AbstractProgressBar.IndicatorThickness.set
Avalonia.StyledProperty<double> AtomUI.Controls.Commons.AbstractProgressBar.IndicatorThicknessProperty
void AtomUI.Controls.Commons.AbstractProgressBar.NotifyHandleExtraInfoVisibility()
void AtomUI.Controls.Commons.AbstractProgressBar.NotifyProgressInfoContentChanged()
void AtomUI.Controls.Commons.AbstractProgressBar.NotifyUpdateProgress()
Avalonia.Media.Color? AtomUI.Controls.Commons.AbstractProgressBar.TrailColor.get
void AtomUI.Controls.Commons.AbstractProgressBar.TrailColor.set
Avalonia.StyledProperty<Avalonia.Media.Color?> AtomUI.Controls.Commons.AbstractProgressBar.TrailColorProperty
Avalonia.Media.IBrush? AtomUI.Controls.Commons.AbstractQRCode.Color.get
void AtomUI.Controls.Commons.AbstractQRCode.Color.set
Avalonia.StyledProperty<Avalonia.Media.IBrush?> AtomUI.Controls.Commons.AbstractQRCode.ColorProperty
Avalonia.Media.IBrush? AtomUI.Controls.Commons.AbstractQRCode.IconBgColor.get
void AtomUI.Controls.Commons.AbstractQRCode.IconBgColor.set
Avalonia.StyledProperty<Avalonia.Media.IBrush?> AtomUI.Controls.Commons.AbstractQRCode.IconBgColorProperty
int AtomUI.Controls.Commons.AbstractQRCode.IconSize.get
Avalonia.StyledProperty<int> AtomUI.Controls.Commons.AbstractQRCode.IconSizeProperty
bool AtomUI.Controls.Commons.AbstractRadioButton.IsInteractionEffectEnabled.get
void AtomUI.Controls.Commons.AbstractRadioButton.IsInteractionEffectEnabled.set
Avalonia.StyledProperty<bool> AtomUI.Controls.Commons.AbstractRadioButton.IsInteractionEffectEnabledProperty
double AtomUI.Controls.Commons.AbstractRate.DefaultValue.get
Avalonia.StyledProperty<double> AtomUI.Controls.Commons.AbstractRate.DefaultValueProperty
double AtomUI.Controls.Commons.AbstractRate.Value.get
Avalonia.StyledProperty<double> AtomUI.Controls.Commons.AbstractRate.ValueProperty
AtomUI.Controls.Commons.AbstractRibbonBadge.AbstractRibbonBadge()
bool AtomUI.Controls.Commons.AbstractRibbonBadge.BadgeIsVisible.get
void AtomUI.Controls.Commons.AbstractRibbonBadge.BadgeIsVisible.set
Avalonia.StyledProperty<bool> AtomUI.Controls.Commons.AbstractRibbonBadge.BadgeIsVisibleProperty
void AtomUI.Controls.Commons.AbstractScrollBar.UpdateIsExpandedState()
Avalonia.Media.IBrush? AtomUI.Controls.Commons.AbstractSegmented.EffectiveSelectedThumbBg.get
Avalonia.DirectProperty<AtomUI.Controls.Commons.AbstractSegmented, Avalonia.Media.IBrush?> AtomUI.Controls.Commons.AbstractSegmented.EffectiveSelectedThumbBgProperty
Avalonia.Media.BoxShadows AtomUI.Controls.Commons.AbstractSegmented.EffectiveSelectedThumbBoxShadows.get
Avalonia.DirectProperty<AtomUI.Controls.Commons.AbstractSegmented, Avalonia.Media.BoxShadows> AtomUI.Controls.Commons.AbstractSegmented.EffectiveSelectedThumbBoxShadowsProperty
Avalonia.CornerRadius AtomUI.Controls.Commons.AbstractSegmented.EffectiveSelectedThumbCornerRadius.get
Avalonia.DirectProperty<AtomUI.Controls.Commons.AbstractSegmented, Avalonia.CornerRadius> AtomUI.Controls.Commons.AbstractSegmented.EffectiveSelectedThumbCornerRadiusProperty
Avalonia.Media.IBrush? AtomUI.Controls.Commons.AbstractSegmented.SelectedThumbBorderBrush.get
void AtomUI.Controls.Commons.AbstractSegmented.SelectedThumbBorderBrush.set
Avalonia.StyledProperty<Avalonia.Media.IBrush?> AtomUI.Controls.Commons.AbstractSegmented.SelectedThumbBorderBrushProperty
Avalonia.Thickness AtomUI.Controls.Commons.AbstractSegmented.SelectedThumbBorderThickness.get
void AtomUI.Controls.Commons.AbstractSegmented.SelectedThumbBorderThickness.set
Avalonia.StyledProperty<Avalonia.Thickness> AtomUI.Controls.Commons.AbstractSegmented.SelectedThumbBorderThicknessProperty
Avalonia.CornerRadius AtomUI.Controls.Commons.AbstractSegmented.SelectedThumbCornerRadius.get
void AtomUI.Controls.Commons.AbstractSegmented.SelectedThumbCornerRadius.set
Avalonia.StyledProperty<Avalonia.CornerRadius> AtomUI.Controls.Commons.AbstractSegmented.SelectedThumbCornerRadiusProperty
double AtomUI.Controls.Commons.AbstractSeparator.OrientationMargin.get
void AtomUI.Controls.Commons.AbstractSeparator.OrientationMargin.set
Avalonia.StyledProperty<double> AtomUI.Controls.Commons.AbstractSeparator.OrientationMarginProperty
Avalonia.Thickness AtomUI.Controls.Commons.AbstractSeparator.VerticalMarginBlock.get
void AtomUI.Controls.Commons.AbstractSeparator.VerticalMarginBlock.set
Avalonia.StyledProperty<Avalonia.Thickness> AtomUI.Controls.Commons.AbstractSeparator.VerticalMarginBlockProperty
System.Collections.Generic.List<AtomUI.Dimension>? AtomUI.Controls.Commons.AbstractSkeletonParagraph.LineWidths.get
Avalonia.StyledProperty<System.Collections.Generic.List<AtomUI.Dimension>?> AtomUI.Controls.Commons.AbstractSkeletonParagraph.LineWidthsProperty
object? AtomUI.Controls.Commons.AbstractTimeline.Pending.get
void AtomUI.Controls.Commons.AbstractTimeline.Pending.set
Avalonia.Controls.PathIcon? AtomUI.Controls.Commons.AbstractTimeline.PendingIcon.get
void AtomUI.Controls.Commons.AbstractTimeline.PendingIcon.set
Avalonia.StyledProperty<Avalonia.Controls.PathIcon?> AtomUI.Controls.Commons.AbstractTimeline.PendingIconProperty
Avalonia.StyledProperty<object?> AtomUI.Controls.Commons.AbstractTimeline.PendingProperty
Avalonia.Controls.PathIcon? AtomUI.Controls.Commons.AbstractTimelineItem.IndicatorIcon.get
void AtomUI.Controls.Commons.AbstractTimelineItem.IndicatorIcon.set
Avalonia.StyledProperty<Avalonia.Controls.PathIcon?> AtomUI.Controls.Commons.AbstractTimelineItem.IndicatorIconProperty
string? AtomUI.Controls.Commons.AbstractTimelineItem.Label.get
Avalonia.StyledProperty<string?> AtomUI.Controls.Commons.AbstractTimelineItem.LabelProperty
Avalonia.Media.IBrush? AtomUI.Controls.Commons.AbstractToggleIconButton.ActiveIconBrush.get
void AtomUI.Controls.Commons.AbstractToggleIconButton.ActiveIconBrush.set
Avalonia.StyledProperty<Avalonia.Media.IBrush?> AtomUI.Controls.Commons.AbstractToggleIconButton.ActiveIconBrushProperty
Avalonia.Media.IBrush? AtomUI.Controls.Commons.AbstractToggleIconButton.DisabledIconBrush.get
void AtomUI.Controls.Commons.AbstractToggleIconButton.DisabledIconBrush.set
Avalonia.StyledProperty<Avalonia.Media.IBrush?> AtomUI.Controls.Commons.AbstractToggleIconButton.DisabledIconBrushProperty
Avalonia.Media.IBrush? AtomUI.Controls.Commons.AbstractToggleIconButton.NormalIconBrush.get
void AtomUI.Controls.Commons.AbstractToggleIconButton.NormalIconBrush.set
Avalonia.StyledProperty<Avalonia.Media.IBrush?> AtomUI.Controls.Commons.AbstractToggleIconButton.NormalIconBrushProperty
bool AtomUI.Controls.Commons.AbstractToggleIconButton.NotifyHistTest(Avalonia.Point)
Avalonia.Media.IBrush? AtomUI.Controls.Commons.AbstractToggleIconButton.SelectedIconBrush.get
void AtomUI.Controls.Commons.AbstractToggleIconButton.SelectedIconBrush.set
Avalonia.StyledProperty<Avalonia.Media.IBrush?> AtomUI.Controls.Commons.AbstractToggleIconButton.SelectedIconBrushProperty
Avalonia.Controls.PathIcon? AtomUI.Controls.Commons.AbstractToggleIconButton.UnCheckedIcon.get
void AtomUI.Controls.Commons.AbstractToggleIconButton.UnCheckedIcon.set
Avalonia.StyledProperty<Avalonia.Controls.PathIcon?> AtomUI.Controls.Commons.AbstractToggleIconButton.UnCheckedIconProperty
AtomUI.Controls.DesignTokens.AvatarTokenKey.TextFontSize
AtomUI.Controls.DesignTokens.AvatarTokenKey.TextFontSizeLG
AtomUI.Controls.DesignTokens.AvatarTokenKey.TextFontSizeSM
bool AtomUI.Controls.FormAssertValidator.AssertResult.get
void AtomUI.Controls.FormAssertValidator.AssertResult.set
bool AtomUI.Controls.IFormValidator.WarningOnly.get
bool AtomUI.Controls.IImageLoadControl.IsFailed.get
bool AtomUI.Controls.IImageLoadControl.IsLoaded.get
bool AtomUI.Controls.IImageLoadControl.IsLoading.get
AtomUI.Controls.IconTemplate? AtomUI.Controls.IconTemplatePresenter.IconTemplate.get
Avalonia.StyledProperty<AtomUI.Controls.IconTemplate?> AtomUI.Controls.IconTemplatePresenter.IconTemplateProperty
bool AtomUI.Controls.Primitives.DashedBorder.ClipContentToCornerRadius.get
void AtomUI.Controls.Primitives.DashedBorder.ClipContentToCornerRadius.set
Avalonia.StyledProperty<bool> AtomUI.Controls.Primitives.DashedBorder.ClipContentToCornerRadiusProperty
Avalonia.AttachedProperty<Avalonia.Controls.Control?> AtomUI.Controls.Primitives.ScopeAwareAdornerLayer.AdornedElementProperty
bool AtomUI.Controls.Primitives.ScopeAwareOverlayLayer.Injecting.get
double AtomUI.Controls.RateValueChangedEventArgs.NewValue.get
void AtomUI.Controls.RateValueChangedEventArgs.NewValue.set
double AtomUI.Controls.RateValueChangedEventArgs.OldValue.get
AtomUI.Controls.RateValueChangedEventArgs.RateValueChangedEventArgs(double, double)
bool AtomUI.Controls.SwitchKnob.IsCheckedState.get
void AtomUI.Controls.SwitchKnob.IsCheckedState.set
Avalonia.StyledProperty<bool> AtomUI.Controls.SwitchKnob.IsCheckedStateProperty
void AtomUI.Controls.SwitchKnob.NotifyStartLoading()
void AtomUI.Controls.SwitchKnob.NotifyStopLoading()
bool AtomUI.Controls.TextReveal.RepeatOnViewportEntry.get
void AtomUI.Controls.TextReveal.RepeatOnViewportEntry.set
Avalonia.StyledProperty<bool> AtomUI.Controls.TextReveal.RepeatOnViewportEntryProperty
void AtomUI.Desktop.Controls.CascaderOption.UpdateParentNode(AtomUI.Desktop.Controls.ICascaderOption?)
void AtomUI.Desktop.Controls.ICascaderOption.UpdateParentNode(AtomUI.Desktop.Controls.ICascaderOption?)
```
