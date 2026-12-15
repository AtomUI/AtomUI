using AtomUI.Controls;
using AtomUI.Controls.Commons;
using AtomUI.Desktop.Controls.DesignTokens;
using AtomUI.Theme.Resources;
using Avalonia;
using Avalonia.LogicalTree;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// Shows a medium-sized default illustration and a localized description when no content is specified.
/// Set <see cref="AbstractEmpty.PresetImage" /> to <see langword="null" /> for a text-only empty state.
/// </summary>
public partial class Empty : AbstractEmpty
{
    #region 内部属性定义

    internal static readonly StyledProperty<bool> IsPresetPaletteEnabledProperty =
        AvaloniaProperty.Register<Empty, bool>(nameof(IsPresetPaletteEnabled));

    internal static readonly StyledProperty<double> ImageHeightProperty =
        AvaloniaProperty.Register<Empty, double>(nameof(ImageHeight), double.NaN);

    internal static readonly StyledProperty<Thickness> DescriptionMarginProperty =
        AvaloniaProperty.Register<Empty, Thickness>(nameof(DescriptionMargin));

    internal bool IsPresetPaletteEnabled
    {
        get => GetValue(IsPresetPaletteEnabledProperty);
        set => SetValue(IsPresetPaletteEnabledProperty, value);
    }

    internal double ImageHeight
    {
        get => GetValue(ImageHeightProperty);
        set => SetValue(ImageHeightProperty, value);
    }

    internal Thickness DescriptionMargin
    {
        get => GetValue(DescriptionMarginProperty);
        set => SetValue(DescriptionMarginProperty, value);
    }

    #endregion

    private static readonly object[] PresetPaletteKeys =
    [
        ControlTokenResourceKey.Global(EmptyTokens.Identity, SharedTokenKind.ColorFill),
        ControlTokenResourceKey.Global(EmptyTokens.Identity, SharedTokenKind.ColorBorderSecondary),
        ControlTokenResourceKey.Global(EmptyTokens.Identity, SharedTokenKind.ColorFillTertiary),
        ControlTokenResourceKey.Global(EmptyTokens.Identity, SharedTokenKind.ColorFillQuaternary),
        ControlTokenResourceKey.Global(EmptyTokens.Identity, SharedTokenKind.ColorBgElevated)
    ];

    private OwnerTokenSet? _presetPalette;

    static Empty()
    {
        PresetImageProperty.OverrideDefaultValue<Empty>(PresetEmptyImage.Default);
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == IsPresetPaletteEnabledProperty)
        {
            if (!IsPresetPaletteEnabled)
            {
                ReleasePresetPalette();
            }
            RefreshPresetImage();
        }
        else if (_presetPalette is not null &&
                 (change.Property == TemplateProperty ||
                  (change.Property == PresetImageProperty && PresetImage is null) ||
                  (change.Property == ImageProperty && Image is not null) ||
                  (change.Property == ImagePathProperty && ImagePath is not null) ||
                  (change.Property == ImageSourceProperty && ImageSource is not null)))
        {
            ReleasePresetPalette();
        }
    }

    /// <inheritdoc />
    protected override void OnDetachedFromLogicalTree(LogicalTreeAttachmentEventArgs e)
    {
        ReleasePresetPalette();
        base.OnDetachedFromLogicalTree(e);
    }

    /// <inheritdoc />
    private protected override bool TryResolvePresetColors(out PresetImageColors colors)
    {
        if (!IsPresetPaletteEnabled)
        {
            return base.TryResolvePresetColors(out colors);
        }

        // A single subscription publishes all five colors together. Separate template setters could
        // rebuild the SVG with a mixture of old and new colors during a theme change.
        _presetPalette ??= CreatePresetPalette();
        var border = ReadPaletteColor(0, BorderColorProperty);
        var secondary = ReadPaletteColor(1, BorderColorSecondaryProperty);
        var shadow = ReadPaletteColor(2, ShadowColorProperty);
        var content = ReadPaletteColor(3, ContentColorProperty);
        var background = ReadPaletteColor(4, BgColorProperty);
        if (border.HasValue && secondary.HasValue && shadow.HasValue && content.HasValue && background.HasValue)
        {
            colors = new PresetImageColors(border.Value, secondary.Value, shadow.Value, content.Value, background.Value);
            return true;
        }

        colors = default;
        return false;
    }

    private OwnerTokenSet CreatePresetPalette()
    {
        var palette = new OwnerTokenSet(this, PresetPaletteKeys.Length, RefreshPresetImage);
        for (var index = 0; index < PresetPaletteKeys.Length; ++index)
        {
            palette.SetResourceKey(index, PresetPaletteKeys[index]);
        }
        return palette;
    }

    private void ReleasePresetPalette()
    {
        _presetPalette?.Dispose();
        _presetPalette = null;
    }

    private Color? ReadPaletteColor(int index, StyledProperty<IBrush?> overrideProperty)
    {
        var value = IsSet(overrideProperty) ? GetValue(overrideProperty) : _presetPalette!.GetValue(index);
        return value switch
        {
            Color color => color,
            ISolidColorBrush brush => brush.Color,
            string text when Color.TryParse(text, out var color) => color,
            _ => null
        };
    }
}
