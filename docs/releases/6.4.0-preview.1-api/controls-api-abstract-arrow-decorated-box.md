# `AtomUI.Controls.dll` · API · AbstractArrowDecoratedBox – AbstractIconButton

[API index · 变更索引](overview.md)

`-` 6.3.5 · `+` 6.4.0-preview.1 · `net8.0` · `net10.0` · `net11.0`

## `AtomUI.Controls.AbstractArrowDecoratedBox`

```diff
- [Avalonia.Controls.Metadata.PseudoClassesAttribute({":bordered"})] [Avalonia.Controls.Metadata.TemplatePartAttribute("PART_ArrowIndicator", typeof(AtomUI.Controls.ArrowIndicator))] [Avalonia.Controls.Metadata.TemplatePartAttribute("PART_ArrowIndicatorLayout", typeof(Avalonia.Controls.Control))] [Avalonia.Controls.Metadata.TemplatePartAttribute("PART_ContentDecorator", typeof(Avalonia.Controls.Border))] public abstract class AtomUI.Controls.AbstractArrowDecoratedBox : Avalonia.Controls.ContentControl, AtomUI.Controls.IArrowAwareShadowMaskInfoProvider, AtomUI.Controls.IMotionAwareControl, AtomUI.Controls.IShadowMaskInfoProvider
+ [Avalonia.Controls.Metadata.PseudoClassesAttribute({":bordered"})] [Avalonia.Controls.Metadata.TemplatePartAttribute("PART_ArrowIndicator", typeof(AtomUI.Controls.ArrowIndicator))] [Avalonia.Controls.Metadata.TemplatePartAttribute("PART_ArrowIndicatorLayout", typeof(Avalonia.Controls.Control))] [Avalonia.Controls.Metadata.TemplatePartAttribute("PART_ContentDecorator", typeof(Avalonia.Controls.Border))] public abstract class AtomUI.Controls.AbstractArrowDecoratedBox : Avalonia.Controls.ContentControl, AtomUI.Controls.IArrowAwareShadowMaskInfoProvider, AtomUI.Controls.IMotionAwareControl
+ public static readonly Avalonia.DirectProperty<AtomUI.Controls.AbstractArrowDecoratedBox, Avalonia.Rect> ArrangedMaskBoundsProperty
- private protected AtomUI.Controls.ArrowIndicator? ArrowIndicator
- private protected Avalonia.Controls.Control? ArrowIndicatorLayout
- private protected bool ArrowPlacementFlipped
+ public Avalonia.Rect ArrangedMaskBounds { get; }
+ protected override void ArrangeCore(Avalonia.Rect finalRect)
+ protected override void OnTemplateChanged(Avalonia.AvaloniaPropertyChangedEventArgs change)
+ public bool TryGetMaskBounds(Avalonia.Visual relativeTo, out Avalonia.Rect bounds)
```

## `AtomUI.Controls.AbstractAvatar`

```diff
- [Avalonia.Controls.Metadata.PseudoClassesAttribute({":loading", ":loaded", ":failed", ":fallback"})] [Avalonia.Controls.Metadata.TemplatePartAttribute("PART_TextPresenter", typeof(Avalonia.Controls.TextBlock))] public abstract class AtomUI.Controls.AbstractAvatar : Avalonia.Controls.Primitives.TemplatedControl, AtomUI.Controls.IImageLoadControl, AtomUI.Controls.IImageLoadControllerHost, AtomUI.Controls.IMotionAwareControl
+ [Avalonia.Controls.Metadata.PseudoClassesAttribute({":loading", ":loaded", ":failed", ":fallback"})] [Avalonia.Controls.Metadata.TemplatePartAttribute("PART_TextPresenter", typeof(Avalonia.Controls.TextBlock))] public abstract class AtomUI.Controls.AbstractAvatar : Avalonia.Controls.Primitives.TemplatedControl, AtomUI.Controls.ICustomizableSizeTypeAware, AtomUI.Controls.IImageLoadControl, AtomUI.Controls.IImageLoadControllerHost, AtomUI.Controls.IMotionAwareControl
+ public static readonly Avalonia.StyledProperty<double> IconSizeProperty
- public static readonly Avalonia.DirectProperty<AtomUI.Controls.AbstractAvatar, bool> IsFailedProperty
+ public static readonly Avalonia.DirectProperty<AtomUI.Controls.AbstractAvatar, bool> IsImageLoadFailedProperty
+ public static readonly Avalonia.DirectProperty<AtomUI.Controls.AbstractAvatar, bool> IsImageLoadedProperty
+ public static readonly Avalonia.DirectProperty<AtomUI.Controls.AbstractAvatar, bool> IsImageLoadingProperty
- public static readonly Avalonia.DirectProperty<AtomUI.Controls.AbstractAvatar, bool> IsLoadedProperty
- public static readonly Avalonia.DirectProperty<AtomUI.Controls.AbstractAvatar, bool> IsLoadingProperty
+ public double IconSize { get; set; }
- public bool IsFailed { get; }
+ public bool IsImageLoadFailed { get; }
+ public bool IsImageLoaded { get; }
+ public bool IsImageLoading { get; }
- public bool IsLoaded { get; }
- public bool IsLoading { get; }
- protected override void OnApplyTemplate(Avalonia.Controls.Primitives.TemplateAppliedEventArgs e)
```

## `AtomUI.Controls.Commons.AbstractBackTopFloatButton`

```diff
- protected AbstractBackTopFloatButton()
+ private protected AbstractBackTopFloatButton()
- protected override void OnLoaded(Avalonia.Interactivity.RoutedEventArgs e)
```

## `AtomUI.Controls.Commons.AbstractBackTopFloatButtonHost`

```diff
+ public static readonly Avalonia.DirectProperty<AtomUI.Controls.Commons.AbstractBackTopFloatButtonHost, Avalonia.Controls.ScrollViewer?> EffectiveTargetProperty
+ public Avalonia.Controls.ScrollViewer? EffectiveTarget { get; }
+ protected override void OnDetachedFromVisualTree(Avalonia.VisualTreeAttachmentEventArgs e)
+ protected override void OnPropertyChanged(Avalonia.AvaloniaPropertyChangedEventArgs change)
```

## `AtomUI.Controls.Commons.AbstractCheckableTagGroup`

```diff
- [Avalonia.Controls.Metadata.TemplatePartAttribute("PART_CheckableTagItems", typeof(Avalonia.Controls.Primitives.SelectingItemsControl))] public abstract class AtomUI.Controls.Commons.AbstractCheckableTagGroup : Avalonia.Controls.Primitives.TemplatedControl, AtomUI.Controls.IFormItemAware, AtomUI.Controls.IMotionAwareControl
+ [Avalonia.Controls.Metadata.TemplatePartAttribute("PART_CheckableTagItems", typeof(Avalonia.Controls.ItemsControl))] public abstract class AtomUI.Controls.Commons.AbstractCheckableTagGroup : Avalonia.Controls.Primitives.TemplatedControl, AtomUI.Controls.IFormItemAware, AtomUI.Controls.IMotionAwareControl
+ public static readonly Avalonia.DirectProperty<AtomUI.Controls.Commons.AbstractCheckableTagGroup, System.Collections.Generic.IReadOnlyList<object>> EffectiveCheckedItemsProperty
+ public System.Collections.Generic.IReadOnlyList<object> EffectiveCheckedItems { get; }
```

## `AtomUI.Controls.Commons.AbstractCheckBox`

```diff
- public static readonly Avalonia.StyledProperty<bool> IsInteractionEffectEnabledProperty
+ public static readonly Avalonia.StyledProperty<bool> IsVisualFeedbackEnabledProperty
- public bool IsInteractionEffectEnabled { get; set; }
+ public bool IsVisualFeedbackEnabled { get; set; }
+ protected override void OnDetachedFromVisualTree(Avalonia.VisualTreeAttachmentEventArgs e)
+ protected override void OnPropertyChanged(Avalonia.AvaloniaPropertyChangedEventArgs change)
```

## `AtomUI.Controls.Commons.AbstractCheckBoxGroup`

```diff
- [Avalonia.Controls.Metadata.TemplatePartAttribute("PART_CheckBoxItems", typeof(Avalonia.Controls.Primitives.SelectingItemsControl))] public abstract class AtomUI.Controls.Commons.AbstractCheckBoxGroup : Avalonia.Controls.Primitives.TemplatedControl, AtomUI.Controls.IFormItemAware, AtomUI.Controls.IMotionAwareControl
+ public abstract class AtomUI.Controls.Commons.AbstractCheckBoxGroup : Avalonia.Controls.ItemsControl, AtomUI.Controls.IFormItemAware, AtomUI.Controls.IMotionAwareControl
- public static readonly Avalonia.StyledProperty<Avalonia.Controls.Templates.IDataTemplate?> ItemTemplateProperty
- public static readonly Avalonia.StyledProperty<System.Collections.IEnumerable?> ItemsSourceProperty
- [Avalonia.Metadata.InheritDataTypeFromItemsAttribute("ItemsSource")] public Avalonia.Controls.Templates.IDataTemplate? ItemTemplate { get; set; }
- [Avalonia.Metadata.ContentAttribute] public AtomUI.Collections.ItemCollection Items { get; }
- public System.Collections.IEnumerable? ItemsSource { get; set; }
+ protected override void ClearContainerForItemOverride(Avalonia.Controls.Control container)
+ protected override bool NeedsContainerOverride(object? item, int index, out object? recycleKey)
- protected override void OnApplyTemplate(Avalonia.Controls.Primitives.TemplateAppliedEventArgs e)
+ protected override void PrepareContainerForItemOverride(Avalonia.Controls.Control container, object? item, int index)
```

## `AtomUI.Controls.Commons.AbstractCircleProgress`

```diff
+ private protected abstract double ArcSpan { get; }
+ private protected abstract double ArcStart { get; }
- private protected virtual double DefaultIndeterminateArcRatio { get; }
+ private protected abstract double DefaultIndeterminateArcRatio { get; }
- private protected int FilledStepCount { get; }
- private protected virtual double IndeterminateArcSpan { get; }
- private protected virtual double IndeterminateArcStart { get; }
- private protected bool IsStepMode { get; }
- private protected virtual bool WrapsIndeterminateTrack { get; }
+ private protected abstract bool WrapsIndeterminateTrack { get; }
- protected AbstractCircleProgress()
+ private protected AbstractCircleProgress()
- private protected abstract Avalonia.Media.Geometry BuildRailGeometry(Avalonia.Rect grooveRect)
- private protected abstract Avalonia.Media.Geometry BuildSuccessGeometry(Avalonia.Rect grooveRect)
- private protected abstract Avalonia.Media.Geometry BuildTrackGeometry(Avalonia.Rect grooveRect)
+ protected override bool CanPresentProgressInfo(AtomUI.Controls.Commons.ProgressInfoKind kind)
- private protected void DrawIndeterminateArc(Avalonia.Media.DrawingContext context, Avalonia.Media.IPen? pen, Avalonia.Rect grooveRect)
- private protected Avalonia.Media.Geometry GetRailGeometry(Avalonia.Rect grooveRect)
- private protected Avalonia.Media.Geometry GetSuccessGeometry(Avalonia.Rect grooveRect)
- private protected Avalonia.Media.Geometry GetTrackGeometry(Avalonia.Rect grooveRect)
- private protected void InvalidateGeometryCache()
- protected override void NotifyHandleExtraInfoVisibility()
- protected override void NotifyProgressInfoContentChanged()
+ private protected override void ReleaseTemplateParts()
+ protected override void RenderGroove(Avalonia.Media.DrawingContext context)
+ protected override void RenderIndicatorBar(Avalonia.Media.DrawingContext context)
```

## `AtomUI.Controls.AbstractCollapse`

```diff
+ protected override void ClearContainerForItemOverride(Avalonia.Controls.Control container)
- protected virtual AtomUI.Controls.AbstractCollapseItem CreateCollapseItem()
+ protected abstract AtomUI.Controls.AbstractCollapseItem CreateCollapseItem()
+ protected virtual bool IsItemInitiallyExpanded(object? item)
- protected override void OnAttachedToVisualTree(Avalonia.VisualTreeAttachmentEventArgs e)
```

## `AtomUI.Controls.AbstractCollapseItem`

```diff
+ public static readonly Avalonia.StyledProperty<bool> IsExpandIconVisibleProperty
- public static readonly Avalonia.StyledProperty<bool> IsShowExpandIconProperty
+ public bool IsExpandIconVisible { get; set; }
- public bool IsShowExpandIcon { get; set; }
```

## `AtomUI.Controls.Commons.AbstractCompositeSkeleton`

```diff
- public static readonly Avalonia.StyledProperty<System.Collections.Generic.List<AtomUI.Dimension>?> ParagraphLineWidthsProperty
+ public static readonly Avalonia.StyledProperty<System.Collections.Generic.IReadOnlyList<AtomUI.Dimension>?> ParagraphLineWidthsProperty
- public System.Collections.Generic.List<AtomUI.Dimension>? ParagraphLineWidths { get; set; }
+ public System.Collections.Generic.IReadOnlyList<AtomUI.Dimension>? ParagraphLineWidths { get; set; }
```

## `AtomUI.Controls.Commons.AbstractCountBadge`

```diff
- public abstract class AtomUI.Controls.Commons.AbstractCountBadge : Avalonia.Controls.Control, AtomUI.Controls.IMotionAwareControl
+ public abstract class AtomUI.Controls.Commons.AbstractCountBadge : AtomUI.Controls.Commons.AbstractOverlayBadge
- public static readonly Avalonia.StyledProperty<bool> BadgeIsVisibleProperty
- public static readonly Avalonia.StyledProperty<Avalonia.Controls.Control?> DecoratedTargetProperty
- public static readonly Avalonia.StyledProperty<AtomUI.Animations.AbstractMotion?> HideMotionProperty
- public static readonly Avalonia.StyledProperty<bool> IsBorderedProperty
- public static readonly Avalonia.StyledProperty<bool> IsMotionEnabledProperty
- public static readonly Avalonia.StyledProperty<Avalonia.Point> OffsetProperty
- public static readonly Avalonia.StyledProperty<AtomUI.Animations.AbstractMotion?> ShowMotionProperty
- private protected Avalonia.Controls.Primitives.AdornerLayer? _adornerLayer
- private protected AtomUI.Controls.Commons.AbstractCountBadgeAdorner? _badgeAdorner
- public bool BadgeIsVisible { get; set; }
- [Avalonia.Metadata.ContentAttribute] public Avalonia.Controls.Control? DecoratedTarget { get; set; }
- public AtomUI.Animations.AbstractMotion? HideMotion { get; set; }
- public bool IsBordered { get; set; }
+ private protected override bool IsColorThemeDependent { get; }
+ private protected override bool IsContentVisible { get; }
- public bool IsMotionEnabled { get; set; }
- public Avalonia.Point Offset { get; set; }
- public AtomUI.Animations.AbstractMotion? ShowMotion { get; set; }
- protected AbstractCountBadge()
+ private protected AbstractCountBadge()
+ private protected override void ApplyColor(AtomUI.Controls.Commons.BadgeAdorner indicator)
- private protected virtual void ConfigureDotColor(string? colorStr)
- private protected abstract AtomUI.Controls.Commons.AbstractCountBadgeAdorner CreateBadgeAdorner()
- private protected virtual void NotifyDecoratedTargetChanged(Avalonia.Controls.Control? oldDecoratedTarget = null)
- protected override void OnAttachedToVisualTree(Avalonia.VisualTreeAttachmentEventArgs e)
- protected override void OnDetachedFromVisualTree(Avalonia.VisualTreeAttachmentEventArgs e)
- private protected virtual void SetupTokenBindings()
+ private protected override void UpdateContent(AtomUI.Controls.Commons.BadgeAdorner indicator)
```

## `AtomUI.Controls.Commons.AbstractDotBadge`

```diff
- public abstract class AtomUI.Controls.Commons.AbstractDotBadge : Avalonia.Controls.Control, AtomUI.Controls.IMotionAwareControl
+ public abstract class AtomUI.Controls.Commons.AbstractDotBadge : AtomUI.Controls.Commons.AbstractOverlayBadge
- public static readonly Avalonia.StyledProperty<bool> BadgeIsVisibleProperty
- public static readonly Avalonia.StyledProperty<Avalonia.Controls.Control?> DecoratedTargetProperty
- public static readonly Avalonia.StyledProperty<AtomUI.Animations.AbstractMotion?> HideMotionProperty
- public static readonly Avalonia.StyledProperty<bool> IsBorderedProperty
- public static readonly Avalonia.StyledProperty<bool> IsMotionEnabledProperty
- public static readonly Avalonia.StyledProperty<Avalonia.Point> OffsetProperty
- public static readonly Avalonia.StyledProperty<AtomUI.Animations.AbstractMotion?> ShowMotionProperty
- private protected Avalonia.Controls.Primitives.AdornerLayer? _adornerLayer
- private protected AtomUI.Controls.Commons.AbstractDotBadgeAdorner? _dotBadgeAdorner
- public bool BadgeIsVisible { get; set; }
- [Avalonia.Metadata.ContentAttribute] public Avalonia.Controls.Control? DecoratedTarget { get; set; }
- public AtomUI.Animations.AbstractMotion? HideMotion { get; set; }
- public bool IsBordered { get; set; }
+ private protected override bool IsColorThemeDependent { get; }
- public bool IsMotionEnabled { get; set; }
- public Avalonia.Point Offset { get; set; }
- public AtomUI.Animations.AbstractMotion? ShowMotion { get; set; }
- protected AbstractDotBadge()
+ private protected AbstractDotBadge()
+ private protected override void ApplyColor(AtomUI.Controls.Commons.BadgeAdorner indicator)
- private protected virtual void ConfigureDotColor(string? colorStr)
- private protected abstract AtomUI.Controls.Commons.AbstractDotBadgeAdorner CreateDotBadgeAdorner()
- private protected virtual void NotifyDecoratedTargetChanged(Avalonia.Controls.Control? oldDecoratedTarget = null)
- protected override void OnAttachedToVisualTree(Avalonia.VisualTreeAttachmentEventArgs e)
- protected override void OnDetachedFromVisualTree(Avalonia.VisualTreeAttachmentEventArgs e)
- private protected virtual void SetupTokenBindings()
+ private protected override void UpdateContent(AtomUI.Controls.Commons.BadgeAdorner indicator)
```

## `AtomUI.Controls.Commons.AbstractEmpty`

```diff
- public static readonly Avalonia.StyledProperty<string?> ImagePathProperty
- public static readonly Avalonia.StyledProperty<string?> ImageSourceProperty
+ public static readonly Avalonia.StyledProperty<bool> IsDescriptionSpaceReservedProperty
+ public static readonly Avalonia.StyledProperty<bool> IsImageVisibleProperty
+ public static readonly Avalonia.StyledProperty<string?> SvgMarkupProperty
+ public static readonly Avalonia.StyledProperty<string?> SvgPathProperty
- public string? ImagePath { get; set; }
- public string? ImageSource { get; set; }
+ public bool IsDescriptionSpaceReserved { get; set; }
+ public bool IsImageVisible { get; set; }
+ private protected bool IsUsingPresetImage { get; }
+ public string? SvgMarkup { get; set; }
+ public string? SvgPath { get; set; }
+ protected override void OnTemplateChanged(Avalonia.AvaloniaPropertyChangedEventArgs e)
```

## `AtomUI.Controls.Commons.AbstractFloatButton`

```diff
- [Avalonia.Controls.Metadata.PseudoClassesAttribute({":icononly", ":description", ":plain-description"})] [Avalonia.Controls.Metadata.TemplatePartAttribute("PART_BadgeLayout", typeof(Avalonia.Controls.Canvas))] public abstract class AtomUI.Controls.Commons.AbstractFloatButton : Avalonia.Controls.Button, AtomUI.Controls.IMotionAwareControl
+ [Avalonia.Controls.Metadata.PseudoClassesAttribute({":icononly", ":description", ":plain-description", ":tooltip-configured"})] [Avalonia.Controls.Metadata.TemplatePartAttribute("PART_BadgeLayout", typeof(Avalonia.Controls.Canvas))] public abstract class AtomUI.Controls.Commons.AbstractFloatButton : Avalonia.Controls.Button, AtomUI.Controls.IMotionAwareControl
- public static readonly Avalonia.StyledProperty<System.Uri?> HrefProperty
- private protected Avalonia.Controls.Control? _badge
- private protected Avalonia.Controls.Canvas? _badgeLayout
- private protected AtomUI.Controls.Primitives.ScopeAwareOverlayLayer? _overlayLayer
- public System.Uri? Href { get; set; }
- protected AbstractFloatButton()
+ private protected AbstractFloatButton()
- private protected virtual void CalculateBadgePosition()
- private protected abstract void ConfigureBadge()
+ private protected abstract Avalonia.Controls.Control CreateBadge()
- private protected System.IDisposable LinkInstanceBadgeFill(Avalonia.AvaloniaObject badge, Avalonia.StyledProperty<Avalonia.Media.IBrush?> property)
```

## `AtomUI.Controls.Commons.AbstractFloatButtonHost`

```diff
- public static readonly Avalonia.StyledProperty<System.Uri?> HrefProperty
- public System.Uri? Href { get; set; }
```

## `AtomUI.Controls.AbstractForm`

```diff
+ public static readonly Avalonia.StyledProperty<AtomUI.Controls.FormValidateScope> ValidateScopeProperty
- protected virtual bool ShouldValidateHiddenItems { get; }
+ public AtomUI.Controls.FormValidateScope ValidateScope { get; set; }
- protected override void OnApplyTemplate(Avalonia.Controls.Primitives.TemplateAppliedEventArgs e)
- protected override void OnLoaded(Avalonia.Interactivity.RoutedEventArgs e)
+ protected override void OnPropertyChanged(Avalonia.AvaloniaPropertyChangedEventArgs change)
- [System.Runtime.CompilerServices.AsyncStateMachineAttribute(typeof(AtomUI.Controls.AbstractForm.<ValidateAsync>d__74))] public System.Threading.Tasks.Task<AtomUI.Controls.FormValidateResult> ValidateAsync(System.Threading.CancellationToken cancellationToken)
+ [System.Runtime.CompilerServices.AsyncStateMachineAttribute(typeof(AtomUI.Controls.AbstractForm.<ValidateAsync>d__75))] public System.Threading.Tasks.Task<AtomUI.Controls.FormValidateResult> ValidateAsync(System.Threading.CancellationToken cancellationToken)
```

## `AtomUI.Controls.AbstractFormItem`

```diff
+ public static readonly Avalonia.StyledProperty<bool?> IsValidatedWhenHiddenProperty
+ public bool? IsValidatedWhenHidden { get; set; }
- [System.Runtime.CompilerServices.AsyncStateMachineAttribute(typeof(AtomUI.Controls.AbstractFormItem.<ValidateValueAsync>d__134))] public System.Threading.Tasks.Task ValidateValueAsync(System.Threading.CancellationToken cancellationToken)
+ [System.Runtime.CompilerServices.AsyncStateMachineAttribute(typeof(AtomUI.Controls.AbstractFormItem.<ValidateValueAsync>d__139))] public System.Threading.Tasks.Task ValidateValueAsync(System.Threading.CancellationToken cancellationToken)
```

## `AtomUI.Controls.AbstractFormValidator`

```diff
+ public bool IsWarningOnly { get; set; }
- public bool WarningOnly { get; set; }
```

## `AtomUI.Controls.Commons.AbstractGeneralCircleProgress`

```diff
+ private protected override double ArcSpan { get; }
+ private protected override double ArcStart { get; }
+ private protected override double DefaultIndeterminateArcRatio { get; }
+ private protected override bool WrapsIndeterminateTrack { get; }
- private protected override Avalonia.Media.Geometry BuildRailGeometry(Avalonia.Rect grooveRect)
- private protected override Avalonia.Media.Geometry BuildSuccessGeometry(Avalonia.Rect grooveRect)
- private protected override Avalonia.Media.Geometry BuildTrackGeometry(Avalonia.Rect grooveRect)
- protected override void NotifyUpdateProgress()
- protected override void RenderGroove(Avalonia.Media.DrawingContext context)
- protected override void RenderIndicatorBar(Avalonia.Media.DrawingContext context)
```

## `AtomUI.Controls.Commons.AbstractGeneralDashboardProgress`

```diff
+ private protected override double ArcSpan { get; }
+ private protected override double ArcStart { get; }
- private protected override double IndeterminateArcSpan { get; }
- private protected override double IndeterminateArcStart { get; }
- private protected override Avalonia.Media.Geometry BuildRailGeometry(Avalonia.Rect grooveRect)
- private protected override Avalonia.Media.Geometry BuildSuccessGeometry(Avalonia.Rect grooveRect)
- private protected override Avalonia.Media.Geometry BuildTrackGeometry(Avalonia.Rect grooveRect)
- protected override void NotifyUpdateProgress()
- protected override void OnApplyTemplate(Avalonia.Controls.Primitives.TemplateAppliedEventArgs e)
- protected override void RenderGroove(Avalonia.Media.DrawingContext context)
- protected override void RenderIndicatorBar(Avalonia.Media.DrawingContext context)
```

## `AtomUI.Controls.Commons.AbstractGeneralProgressBar`

```diff
+ private protected override Avalonia.Media.IBrush? AutomaticLabelBrush { get; }
+ private protected override bool UsesInlinePercentage { get; }
- protected override Avalonia.Size CalculateExtraInfoSize(double fontSize)
- protected void InvalidateExtraInfoSize()
+ private protected override void ReleaseTemplateParts()
```

## `AtomUI.Controls.Commons.AbstractGeneralStepsProgressBar`

```diff
- public static readonly Avalonia.StyledProperty<double> ChunkHeightProperty
- public static readonly Avalonia.StyledProperty<double> ChunkWidthProperty
+ public static readonly Avalonia.StyledProperty<System.Collections.Generic.IReadOnlyList<Avalonia.Media.IBrush?>?> StepBrushesProperty
+ public static readonly Avalonia.StyledProperty<double> StepLengthProperty
- public static readonly Avalonia.StyledProperty<System.Collections.Generic.List<Avalonia.Media.IBrush>?> StepsStrokeBrushProperty
- public double ChunkHeight { get; set; }
- public double ChunkWidth { get; set; }
+ public System.Collections.Generic.IReadOnlyList<Avalonia.Media.IBrush?>? StepBrushes { get; set; }
+ public double StepLength { get; set; }
- public System.Collections.Generic.List<Avalonia.Media.IBrush>? StepsStrokeBrush { get; set; }
- protected override void NotifyProgressInfoContentChanged()
+ protected override void OnAttachedToVisualTree(Avalonia.VisualTreeAttachmentEventArgs e)
+ protected override void OnDetachedFromVisualTree(Avalonia.VisualTreeAttachmentEventArgs e)
+ protected override void OnProgressInfoContentChanged()
+ private protected override void ReleaseTemplateParts()
```

## `AtomUI.Controls.Commons.AbstractHyperLinkButton`

```diff
+ protected override void OnDetachedFromVisualTree(Avalonia.VisualTreeAttachmentEventArgs e)
```

## `AtomUI.Controls.Commons.AbstractIconButton`

```diff
- public abstract class AtomUI.Controls.Commons.AbstractIconButton : Avalonia.Controls.Button, AtomUI.Controls.IMotionAwareControl
+ public abstract class AtomUI.Controls.Commons.AbstractIconButton : Avalonia.Controls.Button, AtomUI.Controls.IMotionAwareControl, Avalonia.Rendering.ICustomHitTest
+ public static readonly Avalonia.DirectProperty<AtomUI.Controls.Commons.AbstractIconButton, bool> IsFlyoutOpenProperty
+ public bool IsFlyoutOpen { get; }
+ public bool HitTest(Avalonia.Point point)
- protected bool IsFlyoutOpen()
+ protected override void OnAttachedToVisualTree(Avalonia.VisualTreeAttachmentEventArgs e)
+ protected override void OnClick()
+ protected virtual bool OnHitTest(Avalonia.Point point)
+ protected override void OnPropertyChanged(Avalonia.AvaloniaPropertyChangedEventArgs change)
```
