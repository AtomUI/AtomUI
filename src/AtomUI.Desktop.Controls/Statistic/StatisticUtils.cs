using System.Globalization;
using System.Numerics;

namespace AtomUI.Desktop.Controls;

internal static class StatisticUtils
{
    private static readonly NumberFormatInfo IntegerFormat = new() { NumberDecimalDigits = 0 };

    public static NumberFormatInfo GetFormat(int precision, string groupSeparator, string decimalSeparator)
    {
        if (groupSeparator == "," && decimalSeparator == ".")
        {
            if (precision == 0)
            {
                return IntegerFormat;
            }
            if (precision == 2)
            {
                return NumberFormatInfo.InvariantInfo;
            }
        }

        return new NumberFormatInfo
        {
            NumberDecimalDigits    = precision,
            NumberGroupSeparator   = groupSeparator,
            NumberDecimalSeparator = decimalSeparator
        };
    }

    public static string? FormatNumber(object value, NumberFormatInfo format, out bool isNumber)
    {
        isNumber = true;
        if (value is byte or sbyte or short or ushort or int or uint or long or ulong or
            Int128 or UInt128 or BigInteger or Half or float or double or decimal or nint or nuint)
        {
            return ((IFormattable)value).ToString("N", format);
        }

        // Object-valued AXAML literals arrive as strings. Their decimal point is independent
        // of both the UI culture and the separators chosen for display.
        if (value is string text && decimal.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out var number))
        {
            return number.ToString("N", format);
        }

        isNumber = false;
        return value.ToString();
    }
}
