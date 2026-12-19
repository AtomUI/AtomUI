using System.Globalization;
using AtomUI.Utils;

namespace AtomUI;

/// <summary>
/// The unit of a <see cref="Dimension" /> value: a percentage of a reference size or a number of pixels.
/// </summary>
public enum DimensionUnitType
{
    /// <summary>
    /// The value is a percentage of the reference size given to <see cref="Dimension.Resolve(double)" />.
    /// </summary>
    Percentage = 0,
    /// <summary>
    /// The value is a length in pixels, which <see cref="Dimension.Resolve(double)" /> returns unchanged.
    /// </summary>
    Pixel = 1,
}

/// <summary>
/// A length that is either a number of pixels or a percentage of a reference size supplied when it is resolved.
/// </summary>
/// <remarks>
/// <para>
/// Addition, subtraction, ordering, remainder, ratios and range operations on two dimensions
/// require matching units. A percentage can scale either unit. The ratio of two like dimensions
/// is a number. A dimension divided by a number keeps its unit.
/// </para>
/// <para>
/// Percentages range from 0 through 100. Pixel lengths may be negative. All dimensions are finite.
/// The default value is zero percent, while the parameterless constructor creates zero pixels.
/// </para>
/// </remarks>
public struct Dimension : IEquatable<Dimension>
{
    /// <summary>
    /// The unit in which <see cref="Value" /> is expressed.
    /// </summary>
    public DimensionUnitType UnitType => _type;

    /// <summary>
    /// <see langword="true" /> when the value is a percentage of the size passed to <see cref="Resolve(double)" />.
    /// </summary>
    public bool IsPercentage => _type == DimensionUnitType.Percentage;

    /// <summary>
    /// <see langword="true" /> when the unit is <see cref="DimensionUnitType.Pixel" />.
    /// </summary>
    public bool IsAbsolute => _type == DimensionUnitType.Pixel;

    /// <summary>
    /// The numeric amount in the unit given by <see cref="UnitType" />. A percentage is always from 0 to 100.
    /// A pixel length can be any finite number, including a negative one.
    /// </summary>
    public double Value => _value;

    private readonly DimensionUnitType _type = DimensionUnitType.Pixel;
    private readonly double _value = 0;

    public Dimension()
    {
    }

    /// <summary>
    /// Initializes a length of <paramref name="value" /> pixels.
    /// </summary>
    public Dimension(double value)
        : this(value, DimensionUnitType.Pixel)
    {
    }

    /// <summary>
    /// Initializes a length of <paramref name="value" /> in the unit <paramref name="type" />.
    /// </summary>
    /// <param name="value">
    /// The finite numeric amount. A percentage must be from 0 to 100.
    /// </param>
    /// <param name="type">
    /// The unit of the length.
    /// </param>
    /// <exception cref="ArgumentOutOfRangeException">
    /// The unit is unknown, the amount is not finite, or a percentage falls outside 0 through 100.
    /// </exception>
    public Dimension(double value, DimensionUnitType type)
    {
        if (type is not (DimensionUnitType.Pixel or DimensionUnitType.Percentage))
        {
            throw new ArgumentOutOfRangeException(nameof(type), type, "Expected pixels or a percentage.");
        }
        if (!IsValidValue(value, type))
        {
            throw new ArgumentOutOfRangeException(nameof(value), value,
                "Lengths must be finite and percentages must be between 0 and 100.");
        }

        _type  = type;
        _value = value;
    }

    /// <summary>
    /// Converts the length to pixels: a percentage is scaled against <paramref name="referenceSize" />, a pixel
    /// length is returned unchanged.
    /// </summary>
    /// <param name="referenceSize">
    /// The full size, in pixels, that 100 percent stands for.
    /// </param>
    public double Resolve(double referenceSize)
    {
        return IsPercentage ? ScaleByPercentage(referenceSize, _value) : _value;
    }

    private static bool IsValidValue(double value, DimensionUnitType type)
    {
        return double.IsFinite(value) && (type != DimensionUnitType.Percentage || value is >= 0 and <= 100);
    }

    private static double ScaleByPercentage(double value, double percentage)
    {
        // Divide last for tiny percentages, but avoid overflow when the intermediate product is too large.
        var product = value * percentage;
        return double.IsInfinity(product) ? value * (percentage / 100) : product / 100;
    }

    private static void ValidateSameUnit(Dimension a, Dimension b)
    {
        if (a._type != b._type)
        {
            throw new InvalidOperationException("Cannot perform operation on dimensions with different units");
        }
    }

    #region 自定义四则运算符

    /// <summary>
    /// Adds the values of <paramref name="a" /> and <paramref name="b" />. Both must share one unit, which the
    /// result keeps.
    /// </summary>
    public static Dimension operator +(Dimension a, Dimension b)
    {
        ValidateSameUnit(a, b);
        return new Dimension(a._value + b._value, a._type);
    }

    /// <summary>
    /// Adds <paramref name="b" /> to the value and keeps the unit.
    /// </summary>
    public static Dimension operator +(Dimension a, double b)
    {
        return new Dimension(a._value + b, a._type);
    }

    /// <summary>
    /// Adds <paramref name="a" /> to the value and keeps the unit.
    /// </summary>
    public static Dimension operator +(double a, Dimension b)
    {
        return new Dimension(a + b._value, b._type);
    }

    /// <summary>
    /// Subtracts the value of <paramref name="b" /> from that of <paramref name="a" />. Both must share one unit,
    /// which the result keeps.
    /// </summary>
    public static Dimension operator -(Dimension a, Dimension b)
    {
        ValidateSameUnit(a, b);
        return new Dimension(a._value - b._value, a._type);
    }

    /// <summary>
    /// Subtracts <paramref name="b" /> from the value and keeps the unit.
    /// </summary>
    public static Dimension operator -(Dimension a, double b)
    {
        return new Dimension(a._value - b, a._type);
    }

    /// <summary>
    /// Subtracts the value from <paramref name="a" /> and keeps the unit.
    /// </summary>
    public static Dimension operator -(double a, Dimension b)
    {
        return new Dimension(a - b._value, b._type);
    }

    /// <summary>
    /// Scales a length by a percentage, or composes two percentages. For example, half of
    /// <c>80px</c> is <c>40px</c> and half of <c>80%</c> is <c>40%</c>.
    /// </summary>
    /// <exception cref="InvalidOperationException">
    /// Both operands are pixel lengths. Their product would be an area.
    /// </exception>
    public static Dimension operator *(Dimension a, Dimension b)
    {
        if (a.IsPercentage)
        {
            return new Dimension(ScaleByPercentage(b.Value, a.Value), b.UnitType);
        }
        if (b.IsPercentage)
        {
            return new Dimension(ScaleByPercentage(a.Value, b.Value), a.UnitType);
        }
        throw new InvalidOperationException("Multiplying two pixel lengths produces an area.");
    }

    /// <summary>
    /// Multiplies the value by <paramref name="b" /> and keeps the unit.
    /// </summary>
    public static Dimension operator *(Dimension a, double b)
    {
        return new Dimension(a._value * b, a._type);
    }

    /// <summary>
    /// Multiplies the value by <paramref name="a" /> and keeps the unit.
    /// </summary>
    public static Dimension operator *(double a, Dimension b)
    {
        return new Dimension(a * b._value, b._type);
    }

    /// <summary>
    /// Returns the unitless ratio of two lengths expressed in the same unit.
    /// </summary>
    /// <exception cref="InvalidOperationException">
    /// The operands have different units.
    /// </exception>
    /// <exception cref="DivideByZeroException">
    /// The divisor is zero.
    /// </exception>
    public static double operator /(Dimension a, Dimension b)
    {
        ValidateSameUnit(a, b);
        if (b._value == 0)
        {
            throw new DivideByZeroException();
        }
        return a._value / b._value;
    }

    /// <summary>
    /// Divides the value by <paramref name="b" />, which must not be zero, and keeps the unit.
    /// </summary>
    public static Dimension operator /(Dimension a, double b)
    {
        if (b == 0)
        {
            throw new DivideByZeroException("Division by zero");
        }

        return new Dimension(a._value / b, a._type);
    }

    /// <summary>
    /// Returns the remainder of <paramref name="a" /> divided by <paramref name="b" />, whose value must not be
    /// zero. Both must share one unit, which the result keeps.
    /// </summary>
    public static Dimension operator %(Dimension a, Dimension b)
    {
        ValidateSameUnit(a, b);
        if (b._value == 0)
        {
            throw new DivideByZeroException("Modulo by zero");
        }

        return new Dimension(a._value % b._value, a._type);
    }

    /// <summary>
    /// Returns the remainder of the value after division by <paramref name="b" />, which must not be zero.
    /// </summary>
    public static Dimension operator %(Dimension a, double b)
    {
        if (b == 0)
        {
            throw new DivideByZeroException("Modulo by zero");
        }

        return new Dimension(a._value % b, a._type);
    }

    /// <summary>
    /// Returns <paramref name="a" /> unchanged.
    /// </summary>
    public static Dimension operator +(Dimension a) => a;

    /// <summary>
    /// Negates the value and keeps the unit.
    /// </summary>
    public static Dimension operator -(Dimension a)
    {
        return new Dimension(-a._value, a._type);
    }

    #endregion

    /// <summary>
    /// Returns whether both operands have the same unit and the same numeric value.
    /// </summary>
    public static bool operator ==(Dimension a, Dimension b)
    {
        return a.Equals(b);
    }

    /// <summary>
    /// Returns whether the operands are not equal under the <c>==</c> operator.
    /// </summary>
    public static bool operator !=(Dimension gl1, Dimension gl2)
    {
        return !(gl1 == gl2);
    }

    /// <summary>
    /// Returns whether the value of <paramref name="a" /> is less than that of <paramref name="b" />. Both must
    /// share one unit.
    /// </summary>
    public static bool operator <(Dimension a, Dimension b)
    {
        ValidateSameUnit(a, b);
        return a._value < b._value;
    }

    /// <summary>
    /// Returns whether the value of <paramref name="a" /> is greater than that of
    /// <paramref name="b" />. Both must share one unit.
    /// </summary>
    public static bool operator >(Dimension a, Dimension b)
    {
        ValidateSameUnit(a, b);
        return a._value > b._value;
    }

    /// <summary>
    /// Returns whether the value of <paramref name="a" /> is less than or equal to that of
    /// <paramref name="b" />. Both must share one unit.
    /// </summary>
    public static bool operator <=(Dimension a, Dimension b)
    {
        ValidateSameUnit(a, b);
        return a._value <= b._value;
    }

    /// <summary>
    /// Returns whether the value of <paramref name="a" /> is greater than or equal to that of
    /// <paramref name="b" />. Both must share one unit.
    /// </summary>
    public static bool operator >=(Dimension a, Dimension b)
    {
        ValidateSameUnit(a, b);
        return a._value >= b._value;
    }

    /// <summary>
    /// Returns whether <paramref name="o" /> is a <see cref="Dimension" /> equal to this instance under the
    /// <c>==</c> operator.
    /// </summary>
    public override bool Equals(object? o)
    {
        return o is Dimension other && Equals(other);
    }

    /// <summary>
    /// Returns whether <paramref name="gridLength" /> and this instance are equal under the <c>==</c> operator.
    /// </summary>
    public bool Equals(Dimension gridLength)
    {
        return _type == gridLength._type && _value.Equals(gridLength._value);
    }

    /// <summary>
    /// Combines the numeric value and the unit used by equality.
    /// </summary>
    public override int GetHashCode()
    {
        return HashCode.Combine(_value, _type);
    }

    /// <summary>
    /// Formats the value with the invariant culture followed by its unit, <c>%</c> or <c>px</c>.
    /// </summary>
    public override string ToString()
    {
        var vstr = _value.ToString("R", CultureInfo.InvariantCulture);
        if (IsPercentage)
        {
            return $"{vstr}%";
        }

        return $"{vstr}px";
    }

    /// <summary>
    /// Parses an invariant number with an optional exponent. A trailing <c>%</c> denotes a percentage.
    /// A bare number or a number followed by <c>px</c> denotes pixels.
    /// </summary>
    /// <exception cref="FormatException">
    /// The text does not describe a finite length with a supported unit and range.
    /// </exception>
    public static Dimension Parse(string s)
    {
        return Parse(s.AsSpan());
    }

    /// <summary>
    /// Tries to parse a length such as <c>-12px</c>, <c>1.5e2</c> or <c>25%</c>.
    /// Surrounding white space and space before the suffix are ignored.
    /// </summary>
    /// <param name="s">
    /// The invariant text to parse.
    /// </param>
    /// <param name="dimension">
    /// The parsed length on success, or the default value on failure.
    /// </param>
    /// <returns>
    /// True when the text describes a finite pixel length or a percentage from 0 through 100.
    /// </returns>
    public static bool TryParse(string? s, out Dimension dimension)
    {
        return TryParse(s.AsSpan(), out dimension);
    }

    /// <summary>
    /// Parses lengths separated by white space or commas, each written in the format that
    /// <see cref="Parse(string)" /> accepts.
    /// </summary>
    public static IEnumerable<Dimension> ParseWidths(string s)
    {
        var result = new List<Dimension>(CountWidthTokens(s.AsSpan()));
        using (var tokenizer = new SpanStringTokenizer(s, CultureInfo.InvariantCulture))
        {
            while (tokenizer.TryReadSpan(out var item))
            {
                result.Add(Parse(item));
            }
        }

        return result;
    }

    private static int CountWidthTokens(ReadOnlySpan<char> s)
    {
        var count   = 0;
        var inToken = false;
        for (var i = 0; i < s.Length; ++i)
        {
            var c = s[i];
            if (char.IsWhiteSpace(c) || c == ',')
            {
                inToken = false;
            }
            else if (!inToken)
            {
                count++;
                inToken = true;
            }
        }

        return count;
    }

    private static Dimension Parse(ReadOnlySpan<char> s)
    {
        if (TryParse(s, out var dimension))
        {
            return dimension;
        }

        throw new FormatException($"Invalid dimension '{s.ToString()}'.");
    }

    private static bool TryParse(ReadOnlySpan<char> s, out Dimension dimension)
    {
        dimension = default;
        var number = s.Trim();
        var unit = DimensionUnitType.Pixel;
        if (number.EndsWith("%", StringComparison.Ordinal))
        {
            unit = DimensionUnitType.Percentage;
            number = number[..^1].TrimEnd();
        }
        else if (number.EndsWith("px", StringComparison.OrdinalIgnoreCase))
        {
            number = number[..^2].TrimEnd();
        }

        if (number.IsEmpty || !char.IsAsciiDigit(number[^1]) ||
            !double.TryParse(number, NumberStyles.Float, CultureInfo.InvariantCulture, out var value) ||
            !IsValidValue(value, unit))
        {
            return false;
        }

        dimension = new Dimension(value, unit);
        return true;
    }

    /// <summary>
    /// Returns the smaller of two lengths of the same unit, by value.
    /// </summary>
    public static Dimension Min(Dimension a, Dimension b)
    {
        ValidateSameUnit(a, b);
        return new Dimension(Math.Min(a._value, b._value), a._type);
    }

    /// <summary>
    /// Returns the larger of two lengths of the same unit, by value.
    /// </summary>
    public static Dimension Max(Dimension a, Dimension b)
    {
        ValidateSameUnit(a, b);
        return new Dimension(Math.Max(a._value, b._value), a._type);
    }

    /// <summary>
    /// Returns <paramref name="value" /> limited to the range from <paramref name="min" /> to
    /// <paramref name="max" />. All three must share one unit.
    /// </summary>
    public static Dimension Clamp(Dimension value, Dimension min, Dimension max)
    {
        ValidateSameUnit(value, min);
        ValidateSameUnit(value, max);
        return new Dimension(Math.Clamp(value._value, min._value, max._value), value._type);
    }
}
