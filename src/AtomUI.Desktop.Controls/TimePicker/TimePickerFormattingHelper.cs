using System.Globalization;
using AtomUI.Controls.Utils;
using AtomUI.Desktop.Controls.Primitives;
using Avalonia;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// One immutable formatting context per picker. Editing, display and width measurement
/// must agree on the clock and precision even when Format overrides the defaults.
/// </summary>
internal sealed class TimePickerFormattingHelper
{
    private static readonly string[] Clock12 = ["h:mm:ss tt", "h:mm tt"];
    private static readonly string[] Clock24 = ["H:mm:ss", "H:mm"];
    private readonly DateTimeFormatInfo _provider;
    private readonly bool _acceptMinutes;

    internal string Pattern { get; }
    internal bool Is12Hour => Pattern[0] == 'h';
    internal bool HasSeconds => Pattern.Contains('s');

    internal TimePickerFormattingHelper(InfoPickerInput picker)
    {
        var format = picker.GetValue(TimePicker.FormatProperty);
        var twelve = picker.GetValue(TimePicker.ClockIdentifierProperty) == ClockIdentifierType.HourClock12;
        var seconds = picker.GetValue(TimePicker.IsShowSecondsProperty);
        Pattern = format ?? (twelve ? seconds ? "hh:mm:ss tt" : "hh:mm tt" : seconds ? "HH:mm:ss" : "HH:mm");
        _acceptMinutes = format is null && seconds;
        _provider = Is12Hour
            ? new DateTimeFormatInfo
            {
                AMDesignator = picker.GetValue(TimePicker.AmTextProperty) ?? "AM",
                PMDesignator = picker.GetValue(TimePicker.PmTextProperty) ?? "PM"
            }
            : DateTimeFormatInfo.InvariantInfo;
    }

    internal static bool IsSupported(string? pattern) => pattern is null or
        "H:mm" or "HH:mm" or "H:mm:ss" or "HH:mm:ss" or
        "h:mm tt" or "hh:mm tt" or "h:mm:ss tt" or "hh:mm:ss tt";

    internal static bool AffectsFormat(AvaloniaProperty property) =>
        property == TimePicker.FormatProperty || property == TimePicker.ClockIdentifierProperty ||
        property == TimePicker.IsShowSecondsProperty || property == TimePicker.AmTextProperty ||
        property == TimePicker.PmTextProperty;

    internal static bool AffectsWidth(AvaloniaProperty property) =>
        property == InfoPickerInput.FontSizeProperty || property == InfoPickerInput.FontFamilyProperty ||
        property == InfoPickerInput.FontStyleProperty || property == InfoPickerInput.FontWeightProperty ||
        property == InfoPickerInput.SizeTypeProperty || property == InfoPickerInput.MinWidthProperty ||
        property == InfoPickerInput.WidthProperty || property == InfoPickerInput.MaxWidthProperty ||
        property == InfoPickerInput.HorizontalAlignmentProperty;

    internal string Display(TimeOnly? value) => value?.ToString(Pattern, _provider) ?? string.Empty;

    internal bool TryParse(string text, out TimeOnly value)
    {
        var input = text.AsSpan().Trim();
        return _acceptMinutes
            ? TimeOnly.TryParseExact(input, Is12Hour ? Clock12 : Clock24, _provider, DateTimeStyles.None, out value)
            : TimeOnly.TryParseExact(input, Pattern, _provider, DateTimeStyles.None, out value);
    }

    internal double Measure(InfoPickerInput owner, params string[] placeholders)
    {
        // A two-digit hour occurs in both halves of the day, including the AM period.
        var pattern = Is12Hour ? HasSeconds ? "hh:mm:ss tt" : "hh:mm tt" : HasSeconds ? "HH:mm:ss" : "HH:mm";
        var width = DateTimeUtils.CalculateWidestFormattedDateTimeSize(pattern, owner.FontSize, owner.FontFamily,
            owner.FontStyle, owner.FontWeight, _provider).Width;
        var baseline = DatePickerFormattingHelper.CalculateAntDesignInputBaselineWidth(owner.FontSize,
            owner.FontFamily, owner.FontStyle, owner.FontWeight, placeholders);
        return Math.Min(owner.MaxWidth, Math.Max(owner.MinWidth, Math.Max(width, baseline)));
    }
}
