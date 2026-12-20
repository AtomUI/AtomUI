# `AtomUI.Toolkits.GalleryBase.dll` · API · GalleryShellConfiguration – IconInfoItem

[API index · 变更索引](overview.md)

`-` 6.3.5 · `+` 6.4.0-preview.1 · `net8.0` · `net10.0` · `net11.0`

## `AtomUI.Toolkits.GalleryBase.Configuration.GalleryShellConfiguration`

```diff
- public sealed class AtomUI.Toolkits.GalleryBase.Configuration.GalleryShellConfiguration
- public double? CollapsedSidebarHeaderSpacing { get; }
- public Avalonia.Size InitialDesktopWindowSize { get; }
- public bool IsFooterVisibleWhenEmpty { get; }
- public bool IsLanguageMenuEnabled { get; }
- public bool IsThemeMenuEnabled { get; }
- public bool IsWindowOptionsMenuEnabled { get; }
- public Avalonia.Size MinDesktopWindowSize { get; }
- public double SidebarWidth { get; }
```

## `AtomUI.Toolkits.GalleryBase.Configuration.GalleryShellOptions`

```diff
- public sealed class AtomUI.Toolkits.GalleryBase.Configuration.GalleryShellOptions
- public double? CollapsedSidebarHeaderSpacing { get; set; }
- public Avalonia.Size InitialDesktopWindowSize { get; set; }
- public bool IsFooterVisibleWhenEmpty { get; set; }
- public bool IsLanguageMenuEnabled { get; set; }
- public bool IsThemeMenuEnabled { get; set; }
- public bool IsWindowOptionsMenuEnabled { get; set; }
- public Avalonia.Size MinDesktopWindowSize { get; set; }
- public double SidebarWidth { get; set; }
- public GalleryShellOptions()
```

## `AtomUI.Toolkits.GalleryBase.Shell.GalleryShellView`

```diff
- public sealed class AtomUI.Toolkits.GalleryBase.Shell.GalleryShellView : Avalonia.Controls.UserControl, System.IDisposable
- public Avalonia.Controls.Border ContentHost { get; }
- public ReactiveUI.Avalonia.RoutedViewHost RoutedViewHost { get; }
- public GalleryShellView(AtomUI.Toolkits.GalleryBase.Configuration.GalleryBaseConfiguration configuration, Avalonia.Controls.Control navigationView, ReactiveUI.RoutingState router)
- public void Dispose()
- protected override void OnAttachedToVisualTree(Avalonia.VisualTreeAttachmentEventArgs e)
- protected override void OnDetachedFromVisualTree(Avalonia.VisualTreeAttachmentEventArgs e)
```

## `AtomUI.Toolkits.GalleryBase.Controls.GalleryShowCaseCodeDrawerHost`

```diff
- public sealed class AtomUI.Toolkits.GalleryBase.Controls.GalleryShowCaseCodeDrawerHost : Avalonia.Controls.UserControl
- public static readonly Avalonia.StyledProperty<object?> PageContentProperty
- public object? PageContent { get; set; }
- public GalleryShowCaseCodeDrawerHost(AtomUI.Toolkits.GalleryBase.Configuration.GalleryBaseConfiguration configuration)
- protected override void OnAttachedToVisualTree(Avalonia.VisualTreeAttachmentEventArgs e)
- protected override void OnDetachedFromVisualTree(Avalonia.VisualTreeAttachmentEventArgs e)
- protected override void OnPropertyChanged(Avalonia.AvaloniaPropertyChangedEventArgs change)
```

## `AtomUI.Toolkits.GalleryBase.Controls.GalleryShowCaseHeader`

```diff
- public class AtomUI.Toolkits.GalleryBase.Controls.GalleryShowCaseHeader : Avalonia.Controls.Primitives.TemplatedControl
- public static readonly Avalonia.StyledProperty<string?> BaseClassProperty
- public static readonly Avalonia.StyledProperty<string?> CategoryProperty
- public static readonly Avalonia.StyledProperty<string?> CategoryTagColorProperty
- public static readonly Avalonia.StyledProperty<string?> DescriptionProperty
- public static readonly Avalonia.StyledProperty<string?> IntroducedVersionProperty
- public static readonly Avalonia.StyledProperty<string?> IntroducedVersionTagColorProperty
- public const string LanguageId = "GalleryShowCaseHeader"
- public static readonly Avalonia.StyledProperty<double> MetadataLabelWidthProperty
- public static readonly Avalonia.StyledProperty<double> MetadataValueWidthProperty
- public static readonly Avalonia.StyledProperty<string?> NamespaceProperty
- public static readonly Avalonia.StyledProperty<string?> PackageProperty
- public static readonly Avalonia.StyledProperty<string?> StatusProperty
- public static readonly Avalonia.StyledProperty<string?> StatusTagColorProperty
- public static readonly Avalonia.StyledProperty<string?> SubtitleProperty
- public static readonly Avalonia.StyledProperty<string?> TitleProperty
- public string? BaseClass { get; set; }
- public string? Category { get; set; }
- public string? CategoryTagColor { get; set; }
- public string? Description { get; set; }
- public string? IntroducedVersion { get; set; }
- public string? IntroducedVersionTagColor { get; set; }
- public double MetadataLabelWidth { get; set; }
- public double MetadataValueWidth { get; set; }
- public string? Namespace { get; set; }
- public string? Package { get; set; }
- public string? Status { get; set; }
- public string? StatusTagColor { get; set; }
- public string? Subtitle { get; set; }
- public string? Title { get; set; }
- public GalleryShowCaseHeader()
- protected override void OnPropertyChanged(Avalonia.AvaloniaPropertyChangedEventArgs change)
```

## `AtomUI.Toolkits.GalleryBase.Localization.GalleryShowCaseHeaderLangResourceExtension`

```diff
- public sealed class AtomUI.Toolkits.GalleryBase.Localization.GalleryShowCaseHeaderLangResourceExtension : AtomUI.Localization.LanguageResourceExtension<AtomUI.Toolkits.GalleryBase.Localization.GalleryShowCaseHeaderLangResourceKind>
- public GalleryShowCaseHeaderLangResourceExtension()
- public GalleryShowCaseHeaderLangResourceExtension(AtomUI.Toolkits.GalleryBase.Localization.GalleryShowCaseHeaderLangResourceKind kind)
```

## `AtomUI.Toolkits.GalleryBase.Localization.GalleryShowCaseHeaderLangResourceKind`

```diff
- [AtomUI.Localization.LanguageCatalogAttribute] public enum AtomUI.Toolkits.GalleryBase.Localization.GalleryShowCaseHeaderLangResourceKind : int
- BaseClassLabel = 2
- NamespaceLabel = 0
- PackageLabel = 1
- public GalleryShowCaseHeaderLangResourceKind()
```

## `AtomUI.Toolkits.GalleryBase.Controls.GalleryShowCaseHeaderToken`

```diff
- [AtomUI.Theme.DesignTokens.ControlDesignTokenAttribute] public sealed class AtomUI.Toolkits.GalleryBase.Controls.GalleryShowCaseHeaderToken : AtomUI.Theme.DesignTokens.AbstractControlDesignToken, AtomUI.Theme.DesignTokens.IControlToken
- private static AtomUI.Theme.Schema.ControlTokenIdentity AtomUI.Theme.DesignTokens.IControlToken.ControlIdentity { get; }
- private static string AtomUI.Theme.DesignTokens.IControlToken.TokenSchemaDigest { get; }
- public Avalonia.Thickness HeaderMargin { get; set; }
- public double HeaderSpacing { get; set; }
- public Avalonia.CornerRadius MetadataCornerRadius { get; set; }
- [AtomUI.Theme.DesignTokens.ReservedTokenAttribute("Retained for compatibility with horizontal metadata layouts; the current vertical metadata layout has no consumer.")] public double MetadataItemSpacing { get; set; }
- public double MetadataLabelWidth { get; set; }
- public double MetadataLineHeight { get; set; }
- public double MetadataLineSpacing { get; set; }
- public double MetadataMinHeight { get; set; }
- public Avalonia.Thickness MetadataPadding { get; set; }
- public double MetadataPairSpacing { get; set; }
- public Avalonia.Media.FontFamily? MetadataValueFontFamily { get; set; }
- public double MetadataValueWidth { get; set; }
- public double SubtitleFontSize { get; set; }
- public double SummarySpacing { get; set; }
- public double TagItemSpacing { get; set; }
- public double TagLineSpacing { get; set; }
- public Avalonia.Thickness TagsMargin { get; set; }
- public double TitleFontSize { get; set; }
- public Avalonia.Media.FontWeight TitleFontWeight { get; set; }
- public GalleryShowCaseHeaderToken()
```

## `AtomUI.Toolkits.GalleryBase.Controls.GalleryShowCaseHost`

```diff
- public class AtomUI.Toolkits.GalleryBase.Controls.GalleryShowCaseHost : Avalonia.Controls.Primitives.TemplatedControl
- public static readonly Avalonia.StyledProperty<object?> ExamplesContentProperty
- public static readonly Avalonia.StyledProperty<object?> HeaderProperty
- public static readonly Avalonia.StyledProperty<AtomUI.Toolkits.GalleryBase.Controls.GalleryShowCaseTab> SelectedTabProperty
- public static readonly Avalonia.DirectProperty<AtomUI.Toolkits.GalleryBase.Controls.GalleryShowCaseHost, Avalonia.Controls.Control?> SemanticPartsContentProperty
- public static readonly Avalonia.StyledProperty<Avalonia.Controls.Templates.IDataTemplate?> SemanticPartsContentTemplateProperty
- public static readonly Avalonia.StyledProperty<Avalonia.Thickness> StickyContentPaddingProperty
- [Avalonia.Metadata.ContentAttribute] public object? ExamplesContent { get; set; }
- public object? Header { get; set; }
- public AtomUI.Toolkits.GalleryBase.Controls.GalleryShowCaseTab SelectedTab { get; set; }
- public Avalonia.Controls.Control? SemanticPartsContent { get; private set; }
- public Avalonia.Controls.Templates.IDataTemplate? SemanticPartsContentTemplate { get; set; }
- public Avalonia.Thickness StickyContentPadding { get; set; }
- public GalleryShowCaseHost()
- protected override void OnApplyTemplate(Avalonia.Controls.Primitives.TemplateAppliedEventArgs e)
- protected override void OnAttachedToVisualTree(Avalonia.VisualTreeAttachmentEventArgs e)
- protected override void OnDetachedFromVisualTree(Avalonia.VisualTreeAttachmentEventArgs e)
- protected override void OnPropertyChanged(Avalonia.AvaloniaPropertyChangedEventArgs change)
```

## `AtomUI.Toolkits.GalleryBase.Controls.GalleryShowCaseRuntimeOptions`

```diff
- public static class AtomUI.Toolkits.GalleryBase.Controls.GalleryShowCaseRuntimeOptions
- public const string DisableDeferredLoadingEnvironmentVariable = "ATOMUI_GALLERY_DISABLE_SHOWCASE_DEFERRED"
- public static bool IsDeferredLoadingDisabled { get; set; }
- public static event System.EventHandler? DeferredLoadingDisabledChanged
- public static void ResetDeferredLoadingDisabledOverride()
```

## `AtomUI.Toolkits.GalleryBase.Controls.GalleryShowCaseScenarioController`

```diff
- public sealed class AtomUI.Toolkits.GalleryBase.Controls.GalleryShowCaseScenarioController : System.IDisposable
- public GalleryShowCaseScenarioController(AtomUI.Desktop.Controls.TabStrip scenarioTabs, Avalonia.Controls.ContentControl contentHost, System.Func<string, Avalonia.Controls.Control> createScenarioContent, Avalonia.Controls.Control? examplesContent = null, string examplesScenario = "Examples", System.Action<Avalonia.Controls.Control, object?>? synchronizeScenarioContent = null)
- public void Attach(object? dataContext)
- public void Detach()
- public void Dispose()
- public void UpdateDataContext(object? dataContext)
```

## `AtomUI.Toolkits.GalleryBase.Controls.GalleryShowCaseTab`

```diff
- public enum AtomUI.Toolkits.GalleryBase.Controls.GalleryShowCaseTab : int
- Examples = 0
- SemanticParts = 1
- public GalleryShowCaseTab()
```

## `AtomUI.Toolkits.GalleryBase.Configuration.GalleryShowCaseZoomConfiguration`

```diff
- public sealed class AtomUI.Toolkits.GalleryBase.Configuration.GalleryShowCaseZoomConfiguration
- public bool IsEnabled { get; }
```

## `AtomUI.Toolkits.GalleryBase.Configuration.GalleryShowCaseZoomOptions`

```diff
- public sealed class AtomUI.Toolkits.GalleryBase.Configuration.GalleryShowCaseZoomOptions
- public bool IsEnabled { get; set; }
- public GalleryShowCaseZoomOptions()
```

## `AtomUI.Toolkits.GalleryBase.Configuration.GallerySourceCodeDisplayConfiguration`

```diff
- public sealed class AtomUI.Toolkits.GalleryBase.Configuration.GallerySourceCodeDisplayConfiguration
- public bool CanShowSourceCode { get; }
- public bool IsEnabled { get; }
- public AtomUI.Toolkits.GalleryBase.SourceCode.IShowCaseCodeSnippetProvider? SnippetProvider { get; }
```

## `AtomUI.Toolkits.GalleryBase.Configuration.GallerySourceCodeDisplayOptions`

```diff
- public sealed class AtomUI.Toolkits.GalleryBase.Configuration.GallerySourceCodeDisplayOptions
- public bool IsEnabled { get; set; }
- public AtomUI.Toolkits.GalleryBase.SourceCode.IShowCaseCodeSnippetProvider? SnippetProvider { get; set; }
- public GallerySourceCodeDisplayOptions()
```

## `AtomUI.Toolkits.GalleryBase.Controls.GalleryStickyTabsHost`

```diff
- [Avalonia.Controls.Metadata.TemplatePartAttribute("PART_ContentHost", typeof(Avalonia.Controls.Presenters.ContentPresenter))] [Avalonia.Controls.Metadata.TemplatePartAttribute("PART_HeaderHost", typeof(Avalonia.Controls.Presenters.ContentPresenter))] [Avalonia.Controls.Metadata.TemplatePartAttribute("PART_ScrollViewer", typeof(Avalonia.Controls.ScrollViewer))] [Avalonia.Controls.Metadata.TemplatePartAttribute("PART_StickyContentHost", typeof(Avalonia.Controls.Control))] [Avalonia.Controls.Metadata.TemplatePartAttribute("PART_StickyPanel", typeof(AtomUI.Toolkits.GalleryBase.Controls.GalleryStickyTabsPanel))] public class AtomUI.Toolkits.GalleryBase.Controls.GalleryStickyTabsHost : Avalonia.Controls.Primitives.TemplatedControl
- public static readonly Avalonia.StyledProperty<object?> ContentProperty
- public static readonly Avalonia.StyledProperty<object?> HeaderProperty
- public static readonly Avalonia.StyledProperty<bool> IsStickyMirrorEnabledProperty
- public static readonly Avalonia.StyledProperty<Avalonia.Media.IBrush?> StickyBackgroundProperty
- public static readonly Avalonia.StyledProperty<Avalonia.Media.IBrush?> StickyBorderBrushProperty
- public static readonly Avalonia.StyledProperty<Avalonia.Thickness> StickyContentPaddingProperty
- public static readonly Avalonia.StyledProperty<object?> StickyContentProperty
- [Avalonia.Metadata.ContentAttribute] public object? Content { get; set; }
- public object? Header { get; set; }
- public bool IsStickyMirrorEnabled { get; set; }
- public Avalonia.Media.IBrush? StickyBackground { get; set; }
- public Avalonia.Media.IBrush? StickyBorderBrush { get; set; }
- public object? StickyContent { get; set; }
- public Avalonia.Thickness StickyContentPadding { get; set; }
- public GalleryStickyTabsHost()
- protected override void OnApplyTemplate(Avalonia.Controls.Primitives.TemplateAppliedEventArgs e)
- protected override void OnDetachedFromVisualTree(Avalonia.VisualTreeAttachmentEventArgs e)
- protected override void OnPropertyChanged(Avalonia.AvaloniaPropertyChangedEventArgs change)
```

## `AtomUI.Toolkits.GalleryBase.Controls.GalleryStickyTabsHostToken`

```diff
- [AtomUI.Theme.DesignTokens.ControlDesignTokenAttribute] public sealed class AtomUI.Toolkits.GalleryBase.Controls.GalleryStickyTabsHostToken : AtomUI.Theme.DesignTokens.AbstractControlDesignToken, AtomUI.Theme.DesignTokens.IControlToken
- private static AtomUI.Theme.Schema.ControlTokenIdentity AtomUI.Theme.DesignTokens.IControlToken.ControlIdentity { get; }
- private static string AtomUI.Theme.DesignTokens.IControlToken.TokenSchemaDigest { get; }
- public Avalonia.Media.IBrush? StickyBackground { get; set; }
- public Avalonia.Media.IBrush? StickyBorderBrush { get; set; }
- public Avalonia.Thickness StickyContentPadding { get; set; }
- public GalleryStickyTabsHostToken()
```

## `AtomUI.Toolkits.GalleryBase.Controls.GalleryStickyTabsPanel`

```diff
- public class AtomUI.Toolkits.GalleryBase.Controls.GalleryStickyTabsPanel : Avalonia.Controls.Panel
- public static readonly Avalonia.DirectProperty<AtomUI.Toolkits.GalleryBase.Controls.GalleryStickyTabsPanel, bool> IsStickyPinnedProperty
- public static readonly Avalonia.StyledProperty<int> StickyIndexProperty
- public static readonly Avalonia.StyledProperty<double> StickyOffsetYProperty
- public bool IsStickyPinned { get; private set; }
- public int StickyIndex { get; set; }
- public double StickyOffsetY { get; set; }
- public GalleryStickyTabsPanel()
- protected override Avalonia.Size ArrangeOverride(Avalonia.Size finalSize)
- protected override Avalonia.Size MeasureOverride(Avalonia.Size availableSize)
- protected override void OnAttachedToVisualTree(Avalonia.VisualTreeAttachmentEventArgs e)
- protected override void OnDetachedFromVisualTree(Avalonia.VisualTreeAttachmentEventArgs e)
```

## `AtomUI.Toolkits.GalleryBase.Controls.GalleryWindowTitleBar`

```diff
- public class AtomUI.Toolkits.GalleryBase.Controls.GalleryWindowTitleBar : AtomUI.Desktop.Controls.WindowTitleBar
- public static readonly Avalonia.StyledProperty<Avalonia.Controls.Control?> MenuProperty
- public Avalonia.Controls.Control? Menu { get; set; }
- public GalleryWindowTitleBar()
```

## `AtomUI.Toolkits.GalleryBase.Controls.GalleryWindowTitleBarToken`

```diff
- [AtomUI.Theme.DesignTokens.ControlDesignTokenAttribute] public sealed class AtomUI.Toolkits.GalleryBase.Controls.GalleryWindowTitleBarToken : AtomUI.Theme.DesignTokens.AbstractControlDesignToken, AtomUI.Theme.DesignTokens.IControlToken
- private static AtomUI.Theme.Schema.ControlTokenIdentity AtomUI.Theme.DesignTokens.IControlToken.ControlIdentity { get; }
- private static string AtomUI.Theme.DesignTokens.IControlToken.TokenSchemaDigest { get; }
- public Avalonia.Media.FontWeight MenuFontWeight { get; set; }
- public Avalonia.Thickness MenuMargin { get; set; }
- public GalleryWindowTitleBarToken()
```

## `AtomUI.Toolkits.GalleryBase.Shell.GalleryWorkspaceViewModel`

```diff
- public class AtomUI.Toolkits.GalleryBase.Shell.GalleryWorkspaceViewModel : ReactiveUI.ReactiveObject, ReactiveUI.IScreen, System.IDisposable
- public const string NeutralSeedName = "BaseColor"
- public AtomUI.Theme.ThemePreference AppearanceMode { get; private set; }
- public System.Collections.Generic.IReadOnlyList<AtomUI.Theme.ThemeInfo> AvailableThemes { get; private set; }
- public Avalonia.Media.Color? BrandColor { get; }
- public bool CanChooseBrandColor { get; }
- public bool CanChooseNeutralColor { get; }
- public string? CurrentDesignLanguage { get; }
- public string CurrentThemeId { get; private set; }
- public System.Collections.Generic.IReadOnlyList<string> DesignLanguages { get; }
- public bool IsDarkAppearanceMode { get; }
- public bool IsEnUS { get; private set; }
- public bool IsLayoutDirectionFollowingLanguage { get; }
- public bool IsLayoutDirectionLeftToRight { get; }
- public bool IsLayoutDirectionRightToLeft { get; }
- public bool IsLightAppearanceMode { get; }
- public bool IsPtBR { get; private set; }
- public bool IsSystemAppearanceMode { get; }
- public bool IsZhCN { get; private set; }
- public bool IsZhTW { get; private set; }
- public AtomUI.FlowDirectionMode LayoutDirectionMode { get; set; }
- public AtomUI.Toolkits.GalleryBase.Navigation.GalleryNavigationViewModel Navigation { get; }
- public Avalonia.Media.Color? NeutralColor { get; }
- public ReactiveUI.RoutingState Router { get; }
- public ReactiveUI.ReactiveCommand<AtomUI.Theme.ThemePreference, System.Reactive.Unit> SetAppearanceModeCommand { get; }
- public ReactiveUI.ReactiveCommand<Avalonia.Media.Color?, System.Reactive.Unit> SetBrandColorCommand { get; }
- public ReactiveUI.ReactiveCommand<Avalonia.Media.Color?, System.Reactive.Unit> SetNeutralColorCommand { get; }
- public ReactiveUI.ReactiveCommand<string, System.Reactive.Unit> SwitchDesignLanguageCommand { get; }
- public ReactiveUI.ReactiveCommand<string, System.Reactive.Unit> SwitchThemeCommand { get; }
- public ReactiveUI.ReactiveCommand<System.Reactive.Unit, System.Reactive.Unit> SwitchToEnUSCommand { get; }
- public ReactiveUI.ReactiveCommand<System.Reactive.Unit, System.Reactive.Unit> SwitchToPtBRCommand { get; }
- public ReactiveUI.ReactiveCommand<System.Reactive.Unit, System.Reactive.Unit> SwitchToZhCNCommand { get; }
- public ReactiveUI.ReactiveCommand<System.Reactive.Unit, System.Reactive.Unit> SwitchToZhTWCommand { get; }
- public ReactiveUI.ReactiveCommand<bool, System.Reactive.Unit> ToggleCompactModeCommand { get; }
- public ReactiveUI.ReactiveCommand<bool, System.Reactive.Unit> ToggleDarkModeCommand { get; }
- public ReactiveUI.ReactiveCommand<bool, System.Reactive.Unit> ToggleMotionCommand { get; }
- public ReactiveUI.ReactiveCommand<bool, System.Reactive.Unit> ToggleWaveSpiritCommand { get; }
- public GalleryWorkspaceViewModel(AtomUI.Toolkits.GalleryBase.Configuration.GalleryBaseConfiguration configuration, System.Func<ReactiveUI.IScreen, AtomUI.Toolkits.GalleryBase.Navigation.GalleryNavigationViewModel>? navigationFactory = null)
- public virtual void Dispose()
```

## `AtomUI.Generated.AtomUIToolkitsGalleryBase.GeneratedControlTokenRuleRegistration`

```diff
- public static class AtomUI.Generated.AtomUIToolkitsGalleryBase.GeneratedControlTokenRuleRegistration
- public static void Register(AtomUI.Theme.IThemeManagerBuilder builder)
```

## `AtomUI.Toolkits.GalleryBase.Controls.IconGallery`

```diff
- public class AtomUI.Toolkits.GalleryBase.Controls.IconGallery : Avalonia.Controls.Primitives.TemplatedControl
- public static readonly Avalonia.StyledProperty<AtomUI.Controls.IconThemeType?> IconThemeTypeProperty
- public AtomUI.Controls.IconThemeType? IconThemeType { get; set; }
- public IconGallery()
- protected override void OnApplyTemplate(Avalonia.Controls.Primitives.TemplateAppliedEventArgs e)
- protected override void OnAttachedToVisualTree(Avalonia.VisualTreeAttachmentEventArgs e)
- protected override void OnDetachedFromVisualTree(Avalonia.VisualTreeAttachmentEventArgs e)
- protected override void OnPropertyChanged(Avalonia.AvaloniaPropertyChangedEventArgs change)
```

## `AtomUI.Toolkits.GalleryBase.Controls.IconInfoItem`

```diff
- public class AtomUI.Toolkits.GalleryBase.Controls.IconInfoItem : Avalonia.Controls.Button, AtomUI.Controls.IMotionAwareControl
- public static readonly Avalonia.StyledProperty<string> IconNameProperty
- public static readonly Avalonia.StyledProperty<AtomUI.Controls.Icon?> IconProperty
- public static readonly Avalonia.StyledProperty<bool> IsMotionEnabledProperty
- public AtomUI.Controls.Icon? Icon { get; set; }
- public string IconName { get; set; }
- public bool IsMotionEnabled { get; set; }
- public IconInfoItem()
```
