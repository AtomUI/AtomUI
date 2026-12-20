# `AtomUI.Toolkits.GalleryBase.dll` · API · ShowCaseZoomContentLayout – ThemeManagerBuilderExtensions

[API index · 变更索引](overview.md)

`-` 6.3.5 · `+` 6.4.0-preview.1 · `net8.0` · `net10.0` · `net11.0`

## `AtomUI.Toolkits.GalleryBase.Controls.ShowCaseZoomContentLayout`

```diff
- public enum AtomUI.Toolkits.GalleryBase.Controls.ShowCaseZoomContentLayout : int
- Natural = 0
- Stretch = 1
- public ShowCaseZoomContentLayout()
```

## `AtomUI.Toolkits.GalleryBase.Controls.ShowCaseZoomOverlay`

```diff
- public class AtomUI.Toolkits.GalleryBase.Controls.ShowCaseZoomOverlay : Avalonia.Controls.Primitives.TemplatedControl
- public static readonly Avalonia.StyledProperty<string?> DescriptionProperty
- public static readonly Avalonia.StyledProperty<bool> IsMotionEnabledProperty
- public static readonly Avalonia.StyledProperty<bool> IsOpenProperty
- public static readonly Avalonia.StyledProperty<object?> StageContentProperty
- public static readonly Avalonia.StyledProperty<string?> TitleProperty
- public string? Description { get; set; }
- public bool IsMotionEnabled { get; set; }
- public bool IsOpen { get; set; }
- public object? StageContent { get; set; }
- public string? Title { get; set; }
- public event System.EventHandler? CloseRequested
- public ShowCaseZoomOverlay()
- protected override void OnApplyTemplate(Avalonia.Controls.Primitives.TemplateAppliedEventArgs e)
- protected override void OnPropertyChanged(Avalonia.AvaloniaPropertyChangedEventArgs change)
```

## `AtomUI.Toolkits.GalleryBase.Controls.ShowCaseZoomOverlayHost`

```diff
- public sealed class AtomUI.Toolkits.GalleryBase.Controls.ShowCaseZoomOverlayHost : Avalonia.Controls.UserControl
- public static readonly Avalonia.StyledProperty<object?> PageContentProperty
- public object? PageContent { get; set; }
- public ShowCaseZoomOverlayHost()
- protected override void OnDetachedFromVisualTree(Avalonia.VisualTreeAttachmentEventArgs e)
- protected override void OnPropertyChanged(Avalonia.AvaloniaPropertyChangedEventArgs change)
```

## `AtomUI.Toolkits.GalleryBase.Controls.ShowCaseZoomOverlayToken`

```diff
- [AtomUI.Theme.DesignTokens.ControlDesignTokenAttribute] public sealed class AtomUI.Toolkits.GalleryBase.Controls.ShowCaseZoomOverlayToken : AtomUI.Theme.DesignTokens.AbstractControlDesignToken, AtomUI.Theme.DesignTokens.IControlToken
- private static AtomUI.Theme.Schema.ControlTokenIdentity AtomUI.Theme.DesignTokens.IControlToken.ControlIdentity { get; }
- private static string AtomUI.Theme.DesignTokens.IControlToken.TokenSchemaDigest { get; }
- public Avalonia.Thickness CardPadding { get; set; }
- public Avalonia.Thickness DescriptionMargin { get; set; }
- public Avalonia.Thickness HeaderMargin { get; set; }
- public Avalonia.Media.FontWeight TitleFontWeight { get; set; }
- public ShowCaseZoomOverlayToken()
```

## `AtomUI.Toolkits.GalleryBase.Controls.ShowCaseZoomRequestedEventArgs`

```diff
- public class AtomUI.Toolkits.GalleryBase.Controls.ShowCaseZoomRequestedEventArgs : Avalonia.Interactivity.RoutedEventArgs
- public string? Description { get; }
- public AtomUI.Toolkits.GalleryBase.Controls.ShowCaseItem Item { get; }
- public string? Title { get; }
- public ShowCaseZoomRequestedEventArgs(Avalonia.Interactivity.RoutedEvent routedEvent, AtomUI.Toolkits.GalleryBase.Controls.ShowCaseItem item, string? title, string? description)
```

## `AtomUI.Toolkits.GalleryBase.Controls.ShowCaseZoomStagePanel`

```diff
- public class AtomUI.Toolkits.GalleryBase.Controls.ShowCaseZoomStagePanel : Avalonia.Controls.Panel
- public static readonly Avalonia.StyledProperty<AtomUI.Toolkits.GalleryBase.Controls.ShowCaseZoomContentLayout> ZoomContentLayoutProperty
- public AtomUI.Toolkits.GalleryBase.Controls.ShowCaseZoomContentLayout ZoomContentLayout { get; set; }
- public ShowCaseZoomStagePanel()
- protected override Avalonia.Size ArrangeOverride(Avalonia.Size finalSize)
- protected override Avalonia.Size MeasureOverride(Avalonia.Size availableSize)
```

## `AtomUI.Toolkits.GalleryBase.ThemeManagerBuilderExtensions`

```diff
- public static class AtomUI.Toolkits.GalleryBase.ThemeManagerBuilderExtensions
- public static AtomUI.IAtomUIBuilder UseGalleryBase(this AtomUI.IAtomUIBuilder builder, System.Action<AtomUI.Toolkits.GalleryBase.Configuration.GalleryBaseOptions>? configure = null)
```
