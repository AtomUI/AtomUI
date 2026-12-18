using System.Globalization;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// A menu width based on content, the dropdown button, or a fixed number of device-independent pixels.
/// </summary>
public readonly record struct DropdownButtonPopupWidth
{
    private readonly WidthKind _kind;
    private readonly double _width;

    /// <summary>
    /// Sizes the menu to its content. This is the default.
    /// </summary>
    public static DropdownButtonPopupWidth Auto => default;

    /// <summary>
    /// Keeps the natural menu width when it exceeds the button width.
    /// </summary>
    public static DropdownButtonPopupWidth AtLeastButtonWidth { get; } = new(WidthKind.Minimum);

    /// <summary>
    /// Requests the current width of the button, even when the content is wider.
    /// </summary>
    public static DropdownButtonPopupWidth MatchButton { get; } = new(WidthKind.Match);

    private DropdownButtonPopupWidth(WidthKind kind)
    {
        _kind = kind;
    }

    /// <summary>
    /// Creates a fixed menu width.
    /// </summary>
    /// <param name="width">
    /// A finite nonnegative number of device-independent pixels.
    /// </param>
    public DropdownButtonPopupWidth(double width)
    {
        if (!double.IsFinite(width) || width < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(width));
        }
        _kind  = WidthKind.Fixed;
        _width = width;
    }

    /// <summary>
    /// Parses a width written in AXAML.
    /// </summary>
    /// <param name="value">
    /// Auto, AtLeastButtonWidth, MatchButton or an invariant-culture number.
    /// </param>
    /// <returns>
    /// The requested menu width.
    /// </returns>
    public static DropdownButtonPopupWidth Parse(string value)
    {
        ArgumentNullException.ThrowIfNull(value);
        value = value.Trim();
        if (value.Equals(nameof(Auto), StringComparison.OrdinalIgnoreCase))
        {
            return Auto;
        }
        if (value.Equals(nameof(AtLeastButtonWidth), StringComparison.OrdinalIgnoreCase))
        {
            return AtLeastButtonWidth;
        }
        if (value.Equals(nameof(MatchButton), StringComparison.OrdinalIgnoreCase))
        {
            return MatchButton;
        }
        return new DropdownButtonPopupWidth(double.Parse(value, NumberStyles.Float, CultureInfo.InvariantCulture));
    }

    /// <inheritdoc />
    public override string ToString() => _kind switch
    {
        WidthKind.Minimum => nameof(AtLeastButtonWidth),
        WidthKind.Match => nameof(MatchButton),
        WidthKind.Fixed => _width.ToString(CultureInfo.InvariantCulture),
        _ => nameof(Auto)
    };

    internal bool IsButtonWidthDependent => _kind is WidthKind.Minimum or WidthKind.Match;

    internal double Resolve(double buttonWidth) => IsButtonWidthDependent ? buttonWidth : _width;

    private enum WidthKind
    {
        Auto,
        Minimum,
        Match,
        Fixed
    }
}
