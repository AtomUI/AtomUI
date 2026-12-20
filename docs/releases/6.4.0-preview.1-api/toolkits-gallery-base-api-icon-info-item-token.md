# `AtomUI.Toolkits.GalleryBase.dll` · API · IconInfoItemToken – ShowCaseSourceCodeRequestedEventArgs

[API index · 变更索引](overview.md)

`-` 6.3.5 · `+` 6.4.0-preview.1 · `net8.0` · `net10.0` · `net11.0`

## `AtomUI.Toolkits.GalleryBase.Controls.IconInfoItemToken`

```diff
- [AtomUI.Theme.DesignTokens.ControlDesignTokenAttribute] public sealed class AtomUI.Toolkits.GalleryBase.Controls.IconInfoItemToken : AtomUI.Theme.DesignTokens.AbstractControlDesignToken, AtomUI.Theme.DesignTokens.IControlToken
- private static AtomUI.Theme.Schema.ControlTokenIdentity AtomUI.Theme.DesignTokens.IControlToken.ControlIdentity { get; }
- private static string AtomUI.Theme.DesignTokens.IControlToken.TokenSchemaDigest { get; }
- public double IconNameFontSize { get; set; }
- public IconInfoItemToken()
```

## `AtomUI.Toolkits.GalleryBase.Localization.IGalleryLocalizedText`

```diff
- public interface AtomUI.Toolkits.GalleryBase.Localization.IGalleryLocalizedText
- object Resolve()
```

## `AtomUI.Toolkits.GalleryBase.Shell.IGallerySidebarNavHost`

```diff
- public interface AtomUI.Toolkits.GalleryBase.Shell.IGallerySidebarNavHost
- Avalonia.Controls.Control? SidebarHeaderAction { get; }
- AtomUI.Desktop.Controls.SideNav? SidebarNav { get; }
```

## `AtomUI.Toolkits.GalleryBase.SourceCode.IShowCaseCodeSnippetProvider`

```diff
- public interface AtomUI.Toolkits.GalleryBase.SourceCode.IShowCaseCodeSnippetProvider
- bool TryGetSnippetGroup(AtomUI.Toolkits.GalleryBase.SourceCode.ShowCaseCodeSnippetKey key, out AtomUI.Toolkits.GalleryBase.SourceCode.ShowCaseCodeSnippetGroup group)
```

## `AtomUI.Toolkits.GalleryBase.Models.PackageIconItem`

```diff
- public record AtomUI.Toolkits.GalleryBase.Models.PackageIconItem : System.IEquatable<AtomUI.Toolkits.GalleryBase.Models.PackageIconItem>
- public System.Func<AtomUI.Controls.Icon>? Creator { get; set; }
- protected virtual System.Type EqualityContract { get; }
- public AtomUI.Controls.Icon? Icon { get; set; }
- public string IconName { get; set; }
- public System.Type IconType { get; set; }
- protected PackageIconItem(AtomUI.Toolkits.GalleryBase.Models.PackageIconItem original)
- public PackageIconItem(string iconName, System.Type iconType, System.Func<AtomUI.Controls.Icon>? creator)
- public virtual bool Equals(AtomUI.Toolkits.GalleryBase.Models.PackageIconItem? other)
- public override bool Equals(object? obj)
- public override int GetHashCode()
- protected virtual bool PrintMembers(System.Text.StringBuilder builder)
- public override string ToString()
- public static bool operator ==(AtomUI.Toolkits.GalleryBase.Models.PackageIconItem? left, AtomUI.Toolkits.GalleryBase.Models.PackageIconItem? right)
- public static bool operator !=(AtomUI.Toolkits.GalleryBase.Models.PackageIconItem? left, AtomUI.Toolkits.GalleryBase.Models.PackageIconItem? right)
- public virtual AtomUI.Toolkits.GalleryBase.Models.PackageIconItem <Clone>$()
```

## `AtomUI.Toolkits.GalleryBase.Models.PaletteColorInfo`

```diff
- public record AtomUI.Toolkits.GalleryBase.Models.PaletteColorInfo : System.IEquatable<AtomUI.Toolkits.GalleryBase.Models.PaletteColorInfo>
- public Avalonia.Media.IBrush Brush { get; }
- public string DisplayName { get; }
- protected virtual System.Type EqualityContract { get; }
- public string Hex { get; }
- public Avalonia.Media.IBrush TextBrush { get; }
- protected PaletteColorInfo(AtomUI.Toolkits.GalleryBase.Models.PaletteColorInfo original)
- public PaletteColorInfo(string displayName, Avalonia.Media.IBrush brush, bool light, int index)
- public virtual bool Equals(AtomUI.Toolkits.GalleryBase.Models.PaletteColorInfo? other)
- public override bool Equals(object? obj)
- public override int GetHashCode()
- protected virtual bool PrintMembers(System.Text.StringBuilder builder)
- public override string ToString()
- public static bool operator ==(AtomUI.Toolkits.GalleryBase.Models.PaletteColorInfo? left, AtomUI.Toolkits.GalleryBase.Models.PaletteColorInfo? right)
- public static bool operator !=(AtomUI.Toolkits.GalleryBase.Models.PaletteColorInfo? left, AtomUI.Toolkits.GalleryBase.Models.PaletteColorInfo? right)
- public virtual AtomUI.Toolkits.GalleryBase.Models.PaletteColorInfo <Clone>$()
```

## `AtomUI.Toolkits.GalleryBase.Models.PaletteMetaItem`

```diff
- public class AtomUI.Toolkits.GalleryBase.Models.PaletteMetaItem
- public string Desc
- public AtomUI.Theme.Derivation.PresetPrimaryColor PresetPrimaryColor
- public string Title
- public PaletteMetaItem(string title, string desc, AtomUI.Theme.Derivation.PresetPrimaryColor presetPrimaryColor)
```

## `AtomUI.Generated.AtomUIToolkitsGalleryBase.GeneratedControlTokenRuleRegistration.RuleMap0`

```diff
- [net10.0, net11.0] [System.ComponentModel.EditorBrowsableAttribute(System.ComponentModel.EditorBrowsableState.Never)] public sealed class AtomUI.Generated.AtomUIToolkitsGalleryBase.GeneratedControlTokenRuleRegistration.RuleMap0
```

## `AtomUI.Toolkits.GalleryBase.Controls.SemanticPartDescription`

```diff
- public sealed class AtomUI.Toolkits.GalleryBase.Controls.SemanticPartDescription
- public string? CodeSnippet { get; set; }
- public string? Description { get; set; }
- public System.Type? OwnerType { get; set; }
- public string Path { get; set; }
- public SemanticPartDescription()
```

## `AtomUI.Toolkits.GalleryBase.Controls.SemanticPartPreview`

```diff
- [Avalonia.Controls.Metadata.PseudoClassesAttribute({":compact"})] public class AtomUI.Toolkits.GalleryBase.Controls.SemanticPartPreview : Avalonia.Controls.Primitives.TemplatedControl, System.IDisposable
- public static readonly Avalonia.Data.Converters.IValueConverter PaneMaxHeightConverter
- public static readonly Avalonia.StyledProperty<Avalonia.Layout.VerticalAlignment> PreviewContentAlignmentProperty
- public static readonly Avalonia.StyledProperty<Avalonia.Controls.Control?> PreviewContentProperty
- public static readonly Avalonia.StyledProperty<double> PreviewStageMinHeightProperty
- public static readonly Avalonia.StyledProperty<Avalonia.Controls.Control?> SemanticOwnerProperty
- public static readonly Avalonia.StyledProperty<System.Type?> SemanticOwnerTypeProperty
- public static readonly Avalonia.StyledProperty<string?> TitleProperty
- public Avalonia.Collections.AvaloniaList<Avalonia.Visual> AdditionalRoots { get; }
- public Avalonia.Collections.AvaloniaList<AtomUI.Toolkits.GalleryBase.Controls.SemanticPartDescription> PartDescriptions { get; }
- public Avalonia.Controls.Control? PreviewContent { get; set; }
- public Avalonia.Layout.VerticalAlignment PreviewContentAlignment { get; set; }
- public double PreviewStageMinHeight { get; set; }
- public Avalonia.Controls.Control? SemanticOwner { get; set; }
- public System.Type? SemanticOwnerType { get; set; }
- public Avalonia.Collections.AvaloniaList<AtomUI.Toolkits.GalleryBase.Controls.SemanticPartPreviewOwner> SemanticOwners { get; }
- public string? Title { get; set; }
- public SemanticPartPreview()
- protected override Avalonia.Size ArrangeOverride(Avalonia.Size finalSize)
- public void Dispose()
- protected override void OnDetachedFromVisualTree(Avalonia.VisualTreeAttachmentEventArgs e)
- protected override void OnPropertyChanged(Avalonia.AvaloniaPropertyChangedEventArgs change)
```

## `AtomUI.Toolkits.GalleryBase.Localization.SemanticPartPreviewLangResourceExtension`

```diff
- public sealed class AtomUI.Toolkits.GalleryBase.Localization.SemanticPartPreviewLangResourceExtension : AtomUI.Localization.LanguageResourceExtension<AtomUI.Toolkits.GalleryBase.Localization.SemanticPartPreviewLangResourceKind>
- public SemanticPartPreviewLangResourceExtension()
- public SemanticPartPreviewLangResourceExtension(AtomUI.Toolkits.GalleryBase.Localization.SemanticPartPreviewLangResourceKind kind)
```

## `AtomUI.Toolkits.GalleryBase.Localization.SemanticPartPreviewLangResourceKind`

```diff
- [AtomUI.Localization.LanguageCatalogAttribute] public enum AtomUI.Toolkits.GalleryBase.Localization.SemanticPartPreviewLangResourceKind : int
- CardinalityLabel = 6
- ContractTypeLabel = 5
- CrossRootTag = 9
- CustomizationLabel = 7
- ExamplesTabLabel = 0
- InfoAction = 3
- PartDetailsTitle = 13
- PartFallbackDescription = 12
- PinAction = 2
- RootFallbackDescription = 11
- RuntimeCreatedTag = 10
- SelectorLabel = 4
- SelectorRouteLabel = 14
- SemanticPartsTabLabel = 1
- StyleTypeLabel = 15
- StylingExampleTitle = 8
- public SemanticPartPreviewLangResourceKind()
```

## `AtomUI.Toolkits.GalleryBase.Controls.SemanticPartPreviewOwner`

```diff
- public class AtomUI.Toolkits.GalleryBase.Controls.SemanticPartPreviewOwner : Avalonia.AvaloniaObject
- public static readonly Avalonia.StyledProperty<Avalonia.Controls.Control?> OwnerProperty
- public static readonly Avalonia.StyledProperty<System.Type?> OwnerTypeProperty
- public Avalonia.Controls.Control? Owner { get; set; }
- public System.Type? OwnerType { get; set; }
- public SemanticPartPreviewOwner()
```

## `AtomUI.Toolkits.GalleryBase.SourceCode.ShowCaseCodeSnippet`

```diff
- public sealed record AtomUI.Toolkits.GalleryBase.SourceCode.ShowCaseCodeSnippet : System.IEquatable<AtomUI.Toolkits.GalleryBase.SourceCode.ShowCaseCodeSnippet>
- public int EndLine { get; init; }
- public string Language { get; init; }
- public string? SourceFilePath { get; init; }
- public int StartLine { get; init; }
- public string TabTitle { get; init; }
- public string Text { get; init; }
- public ShowCaseCodeSnippet(string TabTitle, string Language, string Text, string? SourceFilePath, int StartLine, int EndLine)
- public void Deconstruct(out string TabTitle, out string Language, out string Text, out string? SourceFilePath, out int StartLine, out int EndLine)
- public bool Equals(AtomUI.Toolkits.GalleryBase.SourceCode.ShowCaseCodeSnippet? other)
- public override bool Equals(object? obj)
- public override int GetHashCode()
- public override string ToString()
- public static bool operator ==(AtomUI.Toolkits.GalleryBase.SourceCode.ShowCaseCodeSnippet? left, AtomUI.Toolkits.GalleryBase.SourceCode.ShowCaseCodeSnippet? right)
- public static bool operator !=(AtomUI.Toolkits.GalleryBase.SourceCode.ShowCaseCodeSnippet? left, AtomUI.Toolkits.GalleryBase.SourceCode.ShowCaseCodeSnippet? right)
- public AtomUI.Toolkits.GalleryBase.SourceCode.ShowCaseCodeSnippet <Clone>$()
```

## `AtomUI.Toolkits.GalleryBase.SourceCode.ShowCaseCodeSnippetGroup`

```diff
- public sealed record AtomUI.Toolkits.GalleryBase.SourceCode.ShowCaseCodeSnippetGroup : System.IEquatable<AtomUI.Toolkits.GalleryBase.SourceCode.ShowCaseCodeSnippetGroup>
- public System.Collections.Generic.IReadOnlyList<AtomUI.Toolkits.GalleryBase.SourceCode.ShowCaseCodeSnippet> Snippets { get; init; }
- public string Title { get; init; }
- public ShowCaseCodeSnippetGroup(string Title, System.Collections.Generic.IReadOnlyList<AtomUI.Toolkits.GalleryBase.SourceCode.ShowCaseCodeSnippet> Snippets)
- public void Deconstruct(out string Title, out System.Collections.Generic.IReadOnlyList<AtomUI.Toolkits.GalleryBase.SourceCode.ShowCaseCodeSnippet> Snippets)
- public bool Equals(AtomUI.Toolkits.GalleryBase.SourceCode.ShowCaseCodeSnippetGroup? other)
- public override bool Equals(object? obj)
- public override int GetHashCode()
- public override string ToString()
- public static bool operator ==(AtomUI.Toolkits.GalleryBase.SourceCode.ShowCaseCodeSnippetGroup? left, AtomUI.Toolkits.GalleryBase.SourceCode.ShowCaseCodeSnippetGroup? right)
- public static bool operator !=(AtomUI.Toolkits.GalleryBase.SourceCode.ShowCaseCodeSnippetGroup? left, AtomUI.Toolkits.GalleryBase.SourceCode.ShowCaseCodeSnippetGroup? right)
- public AtomUI.Toolkits.GalleryBase.SourceCode.ShowCaseCodeSnippetGroup <Clone>$()
```

## `AtomUI.Toolkits.GalleryBase.SourceCode.ShowCaseCodeSnippetKey`

```diff
- public readonly readonly struct AtomUI.Toolkits.GalleryBase.SourceCode.ShowCaseCodeSnippetKey : System.IEquatable<AtomUI.Toolkits.GalleryBase.SourceCode.ShowCaseCodeSnippetKey>
- public int ItemIndex { get; init; }
- public string PanelKey { get; init; }
- public string? SourceKey { get; init; }
- public string ViewTypeName { get; init; }
- public ShowCaseCodeSnippetKey()
- public ShowCaseCodeSnippetKey(string ViewTypeName, string PanelKey, int ItemIndex, string? SourceKey = null)
- public void Deconstruct(out string ViewTypeName, out string PanelKey, out int ItemIndex, out string? SourceKey)
- public bool Equals(AtomUI.Toolkits.GalleryBase.SourceCode.ShowCaseCodeSnippetKey other)
- public override bool Equals(object obj)
- public override int GetHashCode()
- public override string ToString()
- public static bool operator ==(AtomUI.Toolkits.GalleryBase.SourceCode.ShowCaseCodeSnippetKey left, AtomUI.Toolkits.GalleryBase.SourceCode.ShowCaseCodeSnippetKey right)
- public static bool operator !=(AtomUI.Toolkits.GalleryBase.SourceCode.ShowCaseCodeSnippetKey left, AtomUI.Toolkits.GalleryBase.SourceCode.ShowCaseCodeSnippetKey right)
```

## `AtomUI.Toolkits.GalleryBase.Controls.ShowCaseItem`

```diff
- public class AtomUI.Toolkits.GalleryBase.Controls.ShowCaseItem : Avalonia.Controls.ContentControl
- public static readonly Avalonia.StyledProperty<string?> BadgeColorProperty
- public static readonly Avalonia.StyledProperty<string?> BadgeTextProperty
- public static readonly Avalonia.StyledProperty<object?> DeferredContentProperty
- public static readonly Avalonia.StyledProperty<Avalonia.Controls.Templates.IDataTemplate?> DeferredContentTemplateProperty
- public static readonly Avalonia.StyledProperty<double> DeferredPlaceholderHeightProperty
- public static readonly Avalonia.StyledProperty<string> DescriptionProperty
- public static readonly Avalonia.StyledProperty<bool> IsDeferredContentEnabledProperty
- public static readonly Avalonia.StyledProperty<bool> IsDeferredContentMaterializedProperty
- public static readonly Avalonia.StyledProperty<bool> IsOccupyEntireRowProperty
- public static readonly Avalonia.StyledProperty<bool> IsZoomEnabledProperty
- public static readonly Avalonia.Interactivity.RoutedEvent<AtomUI.Toolkits.GalleryBase.SourceCode.ShowCaseSourceCodeRequestedEventArgs> SourceCodeRequestedEvent
- public static readonly Avalonia.StyledProperty<string?> SourceKeyProperty
- public static readonly Avalonia.StyledProperty<AtomUI.Toolkits.GalleryBase.Controls.ShowCaseItemSpan> SpanProperty
- public static readonly Avalonia.StyledProperty<string> TitleProperty
- public static readonly Avalonia.StyledProperty<AtomUI.Toolkits.GalleryBase.Controls.ShowCaseZoomContentLayout> ZoomContentLayoutProperty
- public static readonly Avalonia.Interactivity.RoutedEvent<AtomUI.Toolkits.GalleryBase.Controls.ShowCaseZoomRequestedEventArgs> ZoomRequestedEvent
- public string? BadgeColor { get; set; }
- public string? BadgeText { get; set; }
- public object? DeferredContent { get; set; }
- public Avalonia.Controls.Templates.IDataTemplate? DeferredContentTemplate { get; set; }
- public double DeferredPlaceholderHeight { get; set; }
- public string Description { get; set; }
- public bool IsDeferredContentEnabled { get; set; }
- public bool IsDeferredContentMaterialized { get; private set; }
- public bool IsFake { get; set; }
- public bool IsOccupyEntireRow { get; set; }
- public bool IsZoomEnabled { get; set; }
- public string? SourceKey { get; set; }
- public AtomUI.Toolkits.GalleryBase.Controls.ShowCaseItemSpan Span { get; set; }
- public string Title { get; set; }
- public AtomUI.Toolkits.GalleryBase.Controls.ShowCaseZoomContentLayout ZoomContentLayout { get; set; }
- public event System.EventHandler<AtomUI.Toolkits.GalleryBase.SourceCode.ShowCaseSourceCodeRequestedEventArgs> SourceCodeRequested
- public event System.EventHandler<AtomUI.Toolkits.GalleryBase.Controls.ShowCaseZoomRequestedEventArgs> ZoomRequested
- public ShowCaseItem()
- public void MaterializeDeferredContent()
- protected override void OnAttachedToVisualTree(Avalonia.VisualTreeAttachmentEventArgs e)
- protected override void OnDataContextChanged(System.EventArgs e)
- protected override void OnPropertyChanged(Avalonia.AvaloniaPropertyChangedEventArgs change)
```

## `AtomUI.Toolkits.GalleryBase.Controls.ShowCaseItemSpan`

```diff
- public enum AtomUI.Toolkits.GalleryBase.Controls.ShowCaseItemSpan : int
- Auto = 0
- Full = 1
- public ShowCaseItemSpan()
```

## `AtomUI.Toolkits.GalleryBase.Controls.ShowCaseItemToken`

```diff
- [AtomUI.Theme.DesignTokens.ControlDesignTokenAttribute] public sealed class AtomUI.Toolkits.GalleryBase.Controls.ShowCaseItemToken : AtomUI.Theme.DesignTokens.AbstractControlDesignToken, AtomUI.Theme.DesignTokens.IControlToken
- private static AtomUI.Theme.Schema.ControlTokenIdentity AtomUI.Theme.DesignTokens.IControlToken.ControlIdentity { get; }
- private static string AtomUI.Theme.DesignTokens.IControlToken.TokenSchemaDigest { get; }
- public Avalonia.Thickness BadgePreviewMargin { get; set; }
- public Avalonia.CornerRadius CardCornerRadius { get; set; }
- public Avalonia.Thickness CardPadding { get; set; }
- public Avalonia.Media.BoxShadows CardShadow { get; set; }
- public Avalonia.CornerRadius DeferredPlaceholderCornerRadius { get; set; }
- public double DeferredPlaceholderHeight { get; set; }
- public Avalonia.Thickness DescriptionMargin { get; set; }
- public Avalonia.Thickness PreviewMargin { get; set; }
- public Avalonia.Media.FontWeight TitleFontWeight { get; set; }
- public ShowCaseItemToken()
```

## `AtomUI.Toolkits.GalleryBase.Controls.ShowCaseMasonryPanel`

```diff
- public class AtomUI.Toolkits.GalleryBase.Controls.ShowCaseMasonryPanel : Avalonia.Controls.Panel
- public static readonly Avalonia.StyledProperty<double> ColumnGapProperty
- public static readonly Avalonia.StyledProperty<int> MaxColumnsProperty
- public static readonly Avalonia.StyledProperty<double> MinItemWidthProperty
- public static readonly Avalonia.StyledProperty<double> RowGapProperty
- public double ColumnGap { get; set; }
- public int MaxColumns { get; set; }
- public double MinItemWidth { get; set; }
- public double RowGap { get; set; }
- public ShowCaseMasonryPanel()
- protected override Avalonia.Size ArrangeOverride(Avalonia.Size finalSize)
- protected override Avalonia.Size MeasureOverride(Avalonia.Size availableSize)
- protected override void OnDetachedFromVisualTree(Avalonia.VisualTreeAttachmentEventArgs e)
```

## `AtomUI.Toolkits.GalleryBase.Controls.ShowCasePanel`

```diff
- public class AtomUI.Toolkits.GalleryBase.Controls.ShowCasePanel : Avalonia.Controls.Primitives.TemplatedControl
- public static readonly Avalonia.StyledProperty<double> ColumnGapProperty
- public static readonly Avalonia.StyledProperty<Avalonia.Thickness> ContentMarginProperty
- public static readonly Avalonia.StyledProperty<int> DeferredLoadBatchSizeProperty
- public static readonly Avalonia.StyledProperty<double> DeferredLoadViewportBufferProperty
- public static readonly Avalonia.StyledProperty<int> InitialDeferredLoadItemCountProperty
- public static readonly Avalonia.StyledProperty<bool> IsDeferredLoadingEnabledProperty
- public static readonly Avalonia.StyledProperty<bool> IsScrollEnabledProperty
- public static readonly Avalonia.StyledProperty<int> MaxColumnsProperty
- public static readonly Avalonia.StyledProperty<double> MinItemWidthProperty
- public static readonly Avalonia.StyledProperty<double> RowGapProperty
- [Avalonia.Metadata.ContentAttribute] public Avalonia.Controls.Controls Children { get; }
- public double ColumnGap { get; set; }
- public Avalonia.Thickness ContentMargin { get; set; }
- public int DeferredLoadBatchSize { get; set; }
- public double DeferredLoadViewportBuffer { get; set; }
- public int InitialDeferredLoadItemCount { get; set; }
- public bool IsDeferredLoadingEnabled { get; set; }
- public bool IsScrollEnabled { get; set; }
- public int MaxColumns { get; set; }
- public double MinItemWidth { get; set; }
- public double RowGap { get; set; }
- public ShowCasePanel()
- protected override Avalonia.Size MeasureOverride(Avalonia.Size availableSize)
- protected override void OnApplyTemplate(Avalonia.Controls.Primitives.TemplateAppliedEventArgs e)
- protected override void OnAttachedToVisualTree(Avalonia.VisualTreeAttachmentEventArgs e)
- protected override void OnDetachedFromVisualTree(Avalonia.VisualTreeAttachmentEventArgs e)
- protected override void OnPropertyChanged(Avalonia.AvaloniaPropertyChangedEventArgs change)
```

## `AtomUI.Toolkits.GalleryBase.Controls.ShowCasePanelToken`

```diff
- [AtomUI.Theme.DesignTokens.ControlDesignTokenAttribute] public sealed class AtomUI.Toolkits.GalleryBase.Controls.ShowCasePanelToken : AtomUI.Theme.DesignTokens.AbstractControlDesignToken, AtomUI.Theme.DesignTokens.IControlToken
- private static AtomUI.Theme.Schema.ControlTokenIdentity AtomUI.Theme.DesignTokens.IControlToken.ControlIdentity { get; }
- private static string AtomUI.Theme.DesignTokens.IControlToken.TokenSchemaDigest { get; }
- public double ColumnGap { get; set; }
- public Avalonia.Thickness ContentMargin { get; set; }
- public int MaxColumns { get; set; }
- public double MinItemWidth { get; set; }
- public double RowGap { get; set; }
- public ShowCasePanelToken()
```

## `AtomUI.Toolkits.GalleryBase.SourceCode.ShowCaseSourceCodeRequestedEventArgs`

```diff
- public sealed class AtomUI.Toolkits.GalleryBase.SourceCode.ShowCaseSourceCodeRequestedEventArgs : Avalonia.Interactivity.RoutedEventArgs
- public AtomUI.Toolkits.GalleryBase.SourceCode.ShowCaseCodeSnippetKey Key { get; }
- public string? Title { get; }
- public ShowCaseSourceCodeRequestedEventArgs(Avalonia.Interactivity.RoutedEvent routedEvent, AtomUI.Toolkits.GalleryBase.SourceCode.ShowCaseCodeSnippetKey key, string? title)
```
