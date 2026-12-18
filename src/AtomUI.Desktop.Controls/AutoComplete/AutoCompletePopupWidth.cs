using System.Globalization;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// Determines whether the suggestion popup follows its input, fits its content, or has a fixed width.
/// </summary>
public readonly record struct AutoCompletePopupWidth
{
    private readonly double? _width;

    /// <summary>
    /// Follows the arranged input width. This is the default.
    /// </summary>
    public static AutoCompletePopupWidth MatchInput => default;

    /// <summary>
    /// Measures the content within the theme's popup width limits.
    /// </summary>
    public static AutoCompletePopupWidth Auto { get; } = new((double?)double.NaN);

    private AutoCompletePopupWidth(double? width)
    {
        _width = width;
    }

    /// <summary>
    /// Creates a popup width that stays fixed when the input is resized.
    /// </summary>
    /// <param name="width">
    /// A finite nonnegative number of device-independent pixels.
    /// </param>
    public AutoCompletePopupWidth(double width)
    {
        if (!double.IsFinite(width) || width < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(width));
        }
        _width = width;
    }

    /// <summary>
    /// Parses a width written in AXAML.
    /// </summary>
    /// <param name="value">
    /// MatchInput, Auto or an invariant-culture number.
    /// </param>
    /// <returns>
    /// The requested width.
    /// </returns>
    public static AutoCompletePopupWidth Parse(string value)
    {
        ArgumentNullException.ThrowIfNull(value);
        value = value.Trim();
        if (value.Equals(nameof(MatchInput), StringComparison.OrdinalIgnoreCase))
        {
            return MatchInput;
        }
        if (value.Equals(nameof(Auto), StringComparison.OrdinalIgnoreCase))
        {
            return Auto;
        }
        return new AutoCompletePopupWidth(double.Parse(value, NumberStyles.Float, CultureInfo.InvariantCulture));
    }

    /// <inheritdoc />
    public override string ToString() => _width switch
    {
        null => nameof(MatchInput),
        double.NaN => nameof(Auto),
        var width => width.Value.ToString(CultureInfo.InvariantCulture)
    };

    internal double Resolve(double inputWidth) => _width ?? inputWidth;
}
