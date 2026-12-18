using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Media;
using Avalonia.Metadata;
using Avalonia.VisualTree;

namespace AtomUI.Controls.Commons;

internal enum EmptyImageKind
{
    None,
    Svg,
    Content
}

/// <summary>
/// Displays an illustration, a description and an optional footer.
/// </summary>
/// <remarks>
/// When images are visible, custom content takes precedence over inline SVG, an SVG path and finally
/// the preset. Blank SVG inputs are ignored. The template presents custom content itself and needs
/// <c>PART_SvgImage</c> for the other sources.
/// </remarks>
[TemplatePart("PART_SvgImage", typeof(Avalonia.Svg.Svg))]
public abstract class AbstractEmpty : TemplatedControl, ISizeTypeAware
{
    #region 公共属性定义

    /// <summary>
    /// Identifies the <see cref="PresetImage" /> property.
    /// </summary>
    public static readonly StyledProperty<PresetEmptyImage?> PresetImageProperty =
        AvaloniaProperty.Register<AbstractEmpty, PresetEmptyImage?>(nameof(PresetImage));

    /// <summary>
    /// Identifies the <see cref="SvgPath" /> property.
    /// </summary>
    public static readonly StyledProperty<string?> SvgPathProperty =
        AvaloniaProperty.Register<AbstractEmpty, string?>(nameof(SvgPath));

    /// <summary>
    /// Identifies the <see cref="SvgMarkup" /> property.
    /// </summary>
    public static readonly StyledProperty<string?> SvgMarkupProperty =
        AvaloniaProperty.Register<AbstractEmpty, string?>(nameof(SvgMarkup));

    /// <summary>
    /// Identifies the <see cref="IsImageVisible" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsImageVisibleProperty =
        AvaloniaProperty.Register<AbstractEmpty, bool>(nameof(IsImageVisible), true);

    /// <summary>
    /// Identifies the <see cref="Image" /> property.
    /// </summary>
    public static readonly StyledProperty<object?> ImageProperty =
        AvaloniaProperty.Register<AbstractEmpty, object?>(nameof(Image));

    /// <summary>
    /// Identifies the <see cref="ImageTemplate" /> property.
    /// </summary>
    public static readonly StyledProperty<IDataTemplate?> ImageTemplateProperty =
        AvaloniaProperty.Register<AbstractEmpty, IDataTemplate?>(nameof(ImageTemplate));

    /// <summary>
    /// Identifies the <see cref="Title" /> property.
    /// </summary>
    public static readonly StyledProperty<object?> TitleProperty =
        AvaloniaProperty.Register<AbstractEmpty, object?>(nameof(Title));

    /// <summary>
    /// Identifies the <see cref="TitleTemplate" /> property.
    /// </summary>
    public static readonly StyledProperty<IDataTemplate?> TitleTemplateProperty =
        AvaloniaProperty.Register<AbstractEmpty, IDataTemplate?>(nameof(TitleTemplate));

    /// <summary>
    /// Identifies the <see cref="Description" /> property.
    /// </summary>
    public static readonly StyledProperty<object?> DescriptionProperty =
        AvaloniaProperty.Register<AbstractEmpty, object?>(nameof(Description));

    /// <summary>
    /// Identifies the <see cref="SizeType" /> property.
    /// </summary>
    public static readonly StyledProperty<SizeType> SizeTypeProperty =
        SizeTypeControlProperty.SizeTypeProperty.AddOwner<AbstractEmpty>();

    /// <summary>
    /// Identifies the <see cref="IsDescriptionVisible" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsDescriptionVisibleProperty =
        AvaloniaProperty.Register<AbstractEmpty, bool>(nameof(IsDescriptionVisible), true);

    /// <summary>
    /// Identifies the <see cref="IsDescriptionSpaceReserved" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsDescriptionSpaceReservedProperty =
        AvaloniaProperty.Register<AbstractEmpty, bool>(nameof(IsDescriptionSpaceReserved), false);

    /// <summary>
    /// Identifies the <see cref="Footer" /> property.
    /// </summary>
    public static readonly StyledProperty<object?> FooterProperty =
        AvaloniaProperty.Register<AbstractEmpty, object?>(nameof(Footer));

    /// <summary>
    /// Identifies the <see cref="FooterTemplate" /> property.
    /// </summary>
    public static readonly StyledProperty<IDataTemplate?> FooterTemplateProperty =
        AvaloniaProperty.Register<AbstractEmpty, IDataTemplate?>(nameof(FooterTemplate));

    /// <summary>
    /// Identifies the <see cref="StrokeDashArray" /> property.
    /// </summary>
    public static readonly StyledProperty<IReadOnlyList<double>?> StrokeDashArrayProperty =
        AvaloniaProperty.Register<AbstractEmpty, IReadOnlyList<double>?>(nameof(StrokeDashArray));

    /// <summary>
    /// The built-in illustration, drawn in the colors of the theme palette. The desktop default
    /// <see cref="PresetEmptyImage.Default" /> yields to a custom image.
    /// Set this to <see langword="null" /> to omit the preset.
    /// </summary>
    /// <remarks>
    /// While one of its colors is unresolved, the illustration shown before is kept.
    /// </remarks>
    public PresetEmptyImage? PresetImage
    {
        get => GetValue(PresetImageProperty);
        set => SetValue(PresetImageProperty, value);
    }

    /// <summary>
    /// The location of an SVG file to display in <c>PART_SvgImage</c> instead of the default illustration.
    /// The default is <see langword="null" />.
    /// </summary>
    public string? SvgPath
    {
        get => GetValue(SvgPathProperty);
        set => SetValue(SvgPathProperty, value);
    }

    /// <summary>
    /// Inline SVG markup to display in <c>PART_SvgImage</c> instead of the default illustration.
    /// The default is <see langword="null" />.
    /// </summary>
    public string? SvgMarkup
    {
        get => GetValue(SvgMarkupProperty);
        set => SetValue(SvgMarkupProperty, value);
    }

    /// <summary>
    /// Shows the highest priority image. Hiding the region preserves the sources and their bindings.
    /// </summary>
    public bool IsImageVisible
    {
        get => GetValue(IsImageVisibleProperty);
        set => SetValue(IsImageVisibleProperty, value);
    }

    /// <summary>
    /// Custom content that replaces the illustration. The theme template presents it with
    /// <see cref="ImageTemplate" />. When this is <see langword="null" />, the default, the template
    /// can display a file, inline SVG or preset instead.
    /// </summary>
    [DependsOn(nameof(ImageTemplate))]
    public object? Image
    {
        get => GetValue(ImageProperty);
        set => SetValue(ImageProperty, value);
    }

    /// <summary>
    /// The template used to present <see cref="Image" />. <see langword="null" />, the default, leaves the choice
    /// to the image presenter of the theme template.
    /// </summary>
    public IDataTemplate? ImageTemplate
    {
        get => GetValue(ImageTemplateProperty);
        set => SetValue(ImageTemplateProperty, value);
    }

    /// <summary>
    /// The title of the empty state, for a theme template that shows a title region. The template of the desktop
    /// <c>Empty</c> control has no title region and does not show it.
    /// </summary>
    [DependsOn(nameof(TitleTemplate))]
    public object? Title
    {
        get => GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    /// <summary>
    /// The template used to present <see cref="Title" />. <see langword="null" />, the default, leaves the choice
    /// to the title presenter of the theme template. The template of the desktop <c>Empty</c> control has no title
    /// presenter, so this property has no effect there.
    /// </summary>
    public IDataTemplate? TitleTemplate
    {
        get => GetValue(TitleTemplateProperty);
        set => SetValue(TitleTemplateProperty, value);
    }

    /// <summary>
    /// The content of the description region under the illustration. In the desktop <c>Empty</c> control a string
    /// is shown as text, and any other object is presented in the same region.
    /// </summary>
    /// <remarks>
    /// The desktop theme supplies the localized "No data" text. Blank values collapse unless
    /// <see cref="IsDescriptionSpaceReserved" /> is set. Hiding the description always removes the region.
    /// </remarks>
    public object? Description
    {
        get => GetValue(DescriptionProperty);
        set => SetValue(DescriptionProperty, value);
    }

    /// <summary>
    /// The size preset. The desktop theme derives the height of the illustration and the margin around the
    /// description region from it. The default is <c>Middle</c>.
    /// </summary>
    public SizeType SizeType
    {
        get => GetValue(SizeTypeProperty);
        set => SetValue(SizeTypeProperty, value);
    }

    /// <summary>
    /// Whether the description region is enabled. <see langword="true" />, the default, shows the description;
    /// <see langword="false" /> removes the region from the layout.
    /// </summary>
    public bool IsDescriptionVisible
    {
        get => GetValue(IsDescriptionVisibleProperty);
        set => SetValue(IsDescriptionVisibleProperty, value);
    }

    /// <summary>
    /// Reserves one line for a blank description when the description region is enabled. Defaults to false.
    /// </summary>
    public bool IsDescriptionSpaceReserved
    {
        get => GetValue(IsDescriptionSpaceReservedProperty);
        set => SetValue(IsDescriptionSpaceReservedProperty, value);
    }

    /// <summary>
    /// The content of the optional action region under the description. The region is shown only while this is
    /// not <see langword="null" />, which is the default.
    /// </summary>
    [DependsOn(nameof(FooterTemplate))]
    public object? Footer
    {
        get => GetValue(FooterProperty);
        set => SetValue(FooterProperty, value);
    }

    /// <summary>
    /// The template used to present <see cref="Footer" />. <see langword="null" />, the default, leaves the choice
    /// to the footer presenter of the theme template.
    /// </summary>
    public IDataTemplate? FooterTemplate
    {
        get => GetValue(FooterTemplateProperty);
        set => SetValue(FooterTemplateProperty, value);
    }

    /// <summary>
    /// The dash pattern of the border around the content. <see langword="null" />, the default, and an empty list
    /// draw a solid border.
    /// </summary>
    public IReadOnlyList<double>? StrokeDashArray
    {
        get => GetValue(StrokeDashArrayProperty);
        set => SetValue(StrokeDashArrayProperty, value);
    }

    #endregion

    #region 内部属性定义

    internal static readonly StyledProperty<IBrush?> BorderColorProperty =
        AvaloniaProperty.Register<AbstractEmpty, IBrush?>(nameof(BorderColor));

    internal static readonly StyledProperty<IBrush?> BorderColorSecondaryProperty =
        AvaloniaProperty.Register<AbstractEmpty, IBrush?>(nameof(BorderColorSecondary));

    internal static readonly StyledProperty<IBrush?> ShadowColorProperty =
        AvaloniaProperty.Register<AbstractEmpty, IBrush?>(nameof(ShadowColor));

    internal static readonly StyledProperty<IBrush?> ContentColorProperty =
        AvaloniaProperty.Register<AbstractEmpty, IBrush?>(nameof(ContentColor));

    internal static readonly StyledProperty<IBrush?> BgColorProperty =
        AvaloniaProperty.Register<AbstractEmpty, IBrush?>(nameof(BgColor));

    internal static readonly DirectProperty<AbstractEmpty, EmptyImageKind> ImageKindProperty =
        AvaloniaProperty.RegisterDirect<AbstractEmpty, EmptyImageKind>(nameof(ImageKind), o => o.ImageKind);

    internal static readonly DirectProperty<AbstractEmpty, object?> PresentedDescriptionProperty =
        AvaloniaProperty.RegisterDirect<AbstractEmpty, object?>(nameof(PresentedDescription), o => o.PresentedDescription);

    private object? _presentedDescription;
    internal object? PresentedDescription
    {
        get => _presentedDescription;
        private set => SetAndRaise(PresentedDescriptionProperty, ref _presentedDescription, value);
    }

    internal static readonly DirectProperty<AbstractEmpty, object?> PresentedImageProperty =
        AvaloniaProperty.RegisterDirect<AbstractEmpty, object?>(nameof(PresentedImage), o => o.PresentedImage);

    private object? _presentedImage;
    internal object? PresentedImage
    {
        get => _presentedImage;
        private set => SetAndRaise(PresentedImageProperty, ref _presentedImage, value);
    }

    internal static readonly DirectProperty<AbstractEmpty, IDataTemplate?> PresentedImageTemplateProperty =
        AvaloniaProperty.RegisterDirect<AbstractEmpty, IDataTemplate?>(nameof(PresentedImageTemplate), o => o.PresentedImageTemplate);

    private IDataTemplate? _presentedImageTemplate;
    internal IDataTemplate? PresentedImageTemplate
    {
        get => _presentedImageTemplate;
        private set => SetAndRaise(PresentedImageTemplateProperty, ref _presentedImageTemplate, value);
    }

    internal IBrush? BorderColor
    {
        get => GetValue(BorderColorProperty);
        set => SetValue(BorderColorProperty, value);
    }

    internal IBrush? BorderColorSecondary
    {
        get => GetValue(BorderColorSecondaryProperty);
        set => SetValue(BorderColorSecondaryProperty, value);
    }

    internal IBrush? ShadowColor
    {
        get => GetValue(ShadowColorProperty);
        set => SetValue(ShadowColorProperty, value);
    }

    internal IBrush? ContentColor
    {
        get => GetValue(ContentColorProperty);
        set => SetValue(ContentColorProperty, value);
    }

    internal IBrush? BgColor
    {
        get => GetValue(BgColorProperty);
        set => SetValue(BgColorProperty, value);
    }

    private EmptyImageKind _imageKind;

    internal EmptyImageKind ImageKind
    {
        get => _imageKind;
        private set => SetAndRaise(ImageKindProperty, ref _imageKind, value);
    }

    #endregion

    private Avalonia.Svg.Svg? _svg;

    static AbstractEmpty()
    {
        AffectsMeasure<AbstractEmpty>(TitleProperty, TitleTemplateProperty);
    }

    /// <inheritdoc />
    protected override void OnTemplateChanged(AvaloniaPropertyChangedEventArgs e)
    {
        _svg = null;
        base.OnTemplateChanged(e);
    }

    /// <inheritdoc />
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        _svg = e.NameScope.Find<Avalonia.Svg.Svg>("PART_SvgImage");
        UpdateDescription();
        UpdateImage();
    }

    /// <inheritdoc />
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        // Reattaching can reuse the template even when the input or its resource scope changed off-tree.
        UpdateImage();
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == DescriptionProperty || change.Property == IsDescriptionSpaceReservedProperty ||
            change.Property == IsDescriptionVisibleProperty)
        {
            UpdateDescription();
        }
        else if (change.Property == ImageProperty || change.Property == PresetImageProperty ||
            change.Property == ImageTemplateProperty || change.Property == IsImageVisibleProperty ||
            change.Property == SvgPathProperty || change.Property == SvgMarkupProperty)
        {
            if (this.IsAttachedToVisualTree())
            {
                UpdateImage();
            }
        }
        else if (change.Property == BorderColorProperty || change.Property == BorderColorSecondaryProperty ||
                 change.Property == ShadowColorProperty || change.Property == ContentColorProperty ||
                 change.Property == BgColorProperty)
        {
            RefreshPresetImage();
        }
    }

    /// <summary>
    /// Resolves the complete preset palette. Derived controls may supply scoped theme colors.
    /// </summary>
    /// <param name="colors">
    /// The five resolved colors on success, or <see langword="default" /> on failure.
    /// </param>
    /// <returns>
    /// <see langword="true" /> when all colors are available. Otherwise the previous SVG is retained.
    /// </returns>
    private protected virtual bool TryResolvePresetColors(out PresetImageColors colors)
    {
        if (BorderColor is ISolidColorBrush border &&
            BorderColorSecondary is ISolidColorBrush borderSecondary &&
            ShadowColor is ISolidColorBrush shadow &&
            ContentColor is ISolidColorBrush content &&
            BgColor is ISolidColorBrush background)
        {
            colors = new PresetImageColors(border.Color, borderSecondary.Color, shadow.Color, content.Color, background.Color);
            return true;
        }

        colors = default;
        return false;
    }

    private void UpdateDescription()
    {
        var value = Description;
        if (value is null || value is string text && string.IsNullOrWhiteSpace(text))
        {
            // One non-breaking space uses the actual text line metrics, including semantic style overrides.
            value = IsDescriptionSpaceReserved ? "\u00A0" : null;
        }
        PresentedDescription = IsDescriptionVisible ? value : null;
    }

    private protected bool IsUsingPresetImage => IsImageVisible && Image is null &&
        string.IsNullOrWhiteSpace(SvgMarkup) && string.IsNullOrWhiteSpace(SvgPath) && PresetImage.HasValue;

    /// <summary>
    /// Applies updated palette colors when an attached control is showing a preset.
    /// </summary>
    private protected void RefreshPresetImage()
    {
        if (_svg is not null && this.IsAttachedToVisualTree() && IsUsingPresetImage && PresetImage is { } preset)
        {
            UpdatePresetImage(_svg, preset);
        }
    }

    private void UpdateImage()
    {
        var content = IsImageVisible ? Image : null;
        if (content is null)
        {
            // ContentPresenter can build a template even for null content. Release the template first.
            PresentedImageTemplate = null;
            PresentedImage = null;
        }
        else
        {
            PresentedImage = content;
            PresentedImageTemplate = ImageTemplate;
        }

        if (_svg is not { } svg)
        {
            ImageKind = content is null ? EmptyImageKind.None : EmptyImageKind.Content;
            return;
        }
        if (!IsImageVisible || content is not null)
        {
            SetSvgImage(svg, null, null);
            ImageKind = content is null ? EmptyImageKind.None : EmptyImageKind.Content;
        }
        else if (!string.IsNullOrWhiteSpace(SvgMarkup))
        {
            SetSvgImage(svg, null, SvgMarkup);
            ImageKind = EmptyImageKind.Svg;
        }
        else if (!string.IsNullOrWhiteSpace(SvgPath))
        {
            SetSvgImage(svg, SvgPath, null);
            ImageKind = EmptyImageKind.Svg;
        }
        else if (PresetImage is { } preset)
        {
            UpdatePresetImage(svg, preset);
        }
        else
        {
            SetSvgImage(svg, null, null);
            ImageKind = EmptyImageKind.None;
        }
    }

    private void UpdatePresetImage(Avalonia.Svg.Svg svg, PresetEmptyImage preset)
    {
        // A temporarily incomplete palette must leave the previous frame intact.
        if (TryResolvePresetColors(out var colors))
        {
            SetSvgImage(svg, null, BuiltInImageBuilder.GetPresetImage(preset, colors));
        }
        ImageKind = svg.Source is not null || svg.Path is not null ? EmptyImageKind.Svg : EmptyImageKind.None;
    }

    // Separate template bindings cannot order the two writes. Clearing the old input after setting
    // the new one would clear the SVG renderer, even if the new property still held its value.
    private static void SetSvgImage(Avalonia.Svg.Svg svg, string? path, string? source)
    {
        if (path is not null && svg.Source is not null)
        {
            svg.Source = null;
        }
        if (svg.Path != path)
        {
            svg.Path = path;
        }
        if (svg.Source != source)
        {
            svg.Source = source;
        }
    }
}
