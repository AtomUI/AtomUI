using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Input.Platform;
using Avalonia.Logging;

namespace AtomUI.Toolkits.GalleryBase.Controls;

/// <summary>
/// A swatch of one palette color: the color fills the background of the control, and it shows the name and
/// the hexadecimal value of the color. Activating the swatch copies the hexadecimal value.
/// </summary>
public class ColorItemControl : TemplatedControl
{
    /// <summary>
    /// Identifies the <see cref="ColorName" /> property.
    /// </summary>
    public static readonly StyledProperty<string?> ColorNameProperty =
        AvaloniaProperty.Register<ColorItemControl, string?>(nameof(ColorName));

    /// <summary>
    /// Identifies the <see cref="Hex" /> property.
    /// </summary>
    public static readonly StyledProperty<string?> HexProperty =
        AvaloniaProperty.Register<ColorItemControl, string?>(nameof(Hex));

    /// <summary>
    /// The display name of the color, shown on the swatch. The default is <see langword="null" />.
    /// </summary>
    public string? ColorName
    {
        get => GetValue(ColorNameProperty);
        set => SetValue(ColorNameProperty, value);
    }

    /// <summary>
    /// The hexadecimal value of the color, shown on the swatch. The default is <see langword="null" />.
    /// </summary>
    public string? Hex
    {
        get => GetValue(HexProperty);
        set => SetValue(HexProperty, value);
    }

    static ColorItemControl()
    {
        FocusableProperty.OverrideDefaultValue<ColorItemControl>(true);
        TappedEvent.AddClassHandler<ColorItemControl>(static (swatch, args) =>
        {
            args.Handled = true;
            _ = swatch.CopyHexAsync();
        });
    }

    /// <summary>
    /// Copies the color when the focused swatch is activated with Enter or Space.
    /// </summary>
    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        if (!e.Handled && e.Key is Key.Enter or Key.Space)
        {
            e.Handled = true;
            _ = CopyHexAsync();
        }
    }

    private async Task CopyHexAsync()
    {
        if (Hex is not { Length: > 0 } hex || TopLevel.GetTopLevel(this)?.Clipboard is not { } clipboard)
        {
            return;
        }

        try
        {
            await clipboard.SetTextAsync(hex);
        }
        catch (Exception error)
        {
            Logger.TryGet(LogEventLevel.Warning, AtomUILogArea.Control)?.Log(this,
                "Could not copy the palette color: {Error}", error);
        }
    }
}
