using System.Globalization;
using Avalonia;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// Displays a formatted value or the explicit content supplied in its place.
/// </summary>
public partial class Statistic : AbstractStatistic
{
    #region 公共属性定义

    /// <summary>
    /// Identifies the <see cref="Value" /> property.
    /// </summary>
    public static readonly StyledProperty<object?> ValueProperty =
        AvaloniaProperty.Register<Statistic, object?>(nameof(Value));

    /// <summary>
    /// Identifies the <see cref="Formatter" /> property.
    /// </summary>
    public static readonly StyledProperty<Func<Statistic, object?, string?>?> FormatterProperty =
        AvaloniaProperty.Register<Statistic, Func<Statistic, object?, string?>?>(nameof(Formatter));

    /// <summary>
    /// Identifies the <see cref="Precision" /> property.
    /// </summary>
    public static readonly StyledProperty<int> PrecisionProperty =
        AvaloniaProperty.Register<Statistic, int>(nameof(Precision), validate: static value => value is >= 0 and <= 99);

    /// <summary>
    /// Identifies the <see cref="GroupSeparator" /> property.
    /// </summary>
    public static readonly StyledProperty<string> GroupSeparatorProperty =
        AvaloniaProperty.Register<Statistic, string>(nameof(GroupSeparator), ",", validate: static value => value is not null);

    /// <summary>
    /// Identifies the <see cref="DecimalSeparator" /> property.
    /// </summary>
    public static readonly StyledProperty<string> DecimalSeparatorProperty =
        AvaloniaProperty.Register<Statistic, string>(nameof(DecimalSeparator), ".", validate: static value => !string.IsNullOrEmpty(value));

    /// <summary>
    /// The number or text to display. Numeric strings use invariant decimal notation. Other text
    /// passes through unchanged. A non-null <c>Content</c> takes precedence until cleared.
    /// </summary>
    public object? Value
    {
        get => GetValue(ValueProperty);
        set => SetValue(ValueProperty, value);
    }

    /// <summary>
    /// Replaces built-in formatting. The callback receives the current value, including null,
    /// and can return null to leave the value area empty.
    /// </summary>
    public Func<Statistic, object?, string?>? Formatter
    {
        get => GetValue(FormatterProperty);
        set => SetValue(FormatterProperty, value);
    }

    /// <summary>
    /// Fractional digits shown by the built-in formatter, from 0 (the default) to 99.
    /// </summary>
    public int Precision
    {
        get => GetValue(PrecisionProperty);
        set => SetValue(PrecisionProperty, value);
    }

    /// <summary>
    /// Separates groups of three integer digits. Defaults to a comma. Use an empty string to omit grouping.
    /// </summary>
    public string GroupSeparator
    {
        get => GetValue(GroupSeparatorProperty);
        set => SetValue(GroupSeparatorProperty, value);
    }

    /// <summary>
    /// Non-empty separator before fractional digits. Defaults to a period.
    /// </summary>
    public string DecimalSeparator
    {
        get => GetValue(DecimalSeparatorProperty);
        set => SetValue(DecimalSeparatorProperty, value);
    }

    #endregion

    #region 内部属性定义

    internal static readonly DirectProperty<Statistic, object?> EffectiveContentProperty =
        AvaloniaProperty.RegisterDirect<Statistic, object?>(nameof(EffectiveContent), o => o.EffectiveContent);

    internal static readonly DirectProperty<Statistic, bool> IsGeneratedNumericValueProperty =
        AvaloniaProperty.RegisterDirect<Statistic, bool>(nameof(IsGeneratedNumericValue), o => o.IsGeneratedNumericValue);

    private object? _effectiveContent;
    internal object? EffectiveContent => _effectiveContent;

    private bool _isGeneratedNumericValue;
    internal bool IsGeneratedNumericValue => _isGeneratedNumericValue;

    #endregion

    private NumberFormatInfo? _numberFormat;

    /// <summary>
    /// Updates the displayed content without writing through a caller's content binding.
    /// Overrides must call the base implementation.
    /// </summary>
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == PrecisionProperty ||
            change.Property == GroupSeparatorProperty ||
            change.Property == DecimalSeparatorProperty)
        {
            _numberFormat = null;
        }
        else if (change.Property != ValueProperty &&
                 change.Property != FormatterProperty &&
                 change.Property != ContentProperty)
        {
            return;
        }

        if (change.Property == ContentProperty || Content is null)
        {
            UpdateContent();
        }
    }

    private void UpdateContent()
    {
        var content = Content;
        var isNumber = false;
        if (content is null)
        {
            if (Formatter is { } formatter)
            {
                content = formatter(this, Value);
            }
            else if (Value is { } value)
            {
                _numberFormat ??= StatisticUtils.GetFormat(Precision, GroupSeparator, DecimalSeparator);
                content = StatisticUtils.FormatNumber(value, _numberFormat, out isNumber);
            }
        }

        SetAndRaise(IsGeneratedNumericValueProperty, ref _isGeneratedNumericValue, isNumber);
        SetAndRaise(EffectiveContentProperty, ref _effectiveContent, content);
    }
}
