using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;
using Avalonia.Interactivity;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// Animates a number to <see cref="EndValue" /> on load and whenever the target changes.
/// As the content of a <see cref="Statistic" /> it inherits the value presenter's typography.
/// </summary>
[PseudoClasses(":nested")]
public class StatisticCountUp : TemplatedControl
{
    #region 公共属性定义

    /// <summary>
    /// Identifies the <see cref="EndValue" /> property.
    /// </summary>
    public static readonly StyledProperty<double> EndValueProperty =
        AvaloniaProperty.Register<StatisticCountUp, double>(nameof(EndValue), validate: double.IsFinite);

    /// <summary>
    /// Identifies the <see cref="Precision" /> property.
    /// </summary>
    public static readonly StyledProperty<int> PrecisionProperty = Statistic.PrecisionProperty.AddOwner<StatisticCountUp>();

    /// <summary>
    /// Identifies the <see cref="GroupSeparator" /> property.
    /// </summary>
    public static readonly StyledProperty<string> GroupSeparatorProperty = Statistic.GroupSeparatorProperty.AddOwner<StatisticCountUp>();

    /// <summary>
    /// Identifies the <see cref="DecimalSeparator" /> property.
    /// </summary>
    public static readonly StyledProperty<string> DecimalSeparatorProperty = Statistic.DecimalSeparatorProperty.AddOwner<StatisticCountUp>();

    /// <summary>
    /// Identifies the <see cref="AnimatingValue" /> property.
    /// </summary>
    public static readonly StyledProperty<double> AnimatingValueProperty =
        AvaloniaProperty.Register<StatisticCountUp, double>(nameof(AnimatingValue));

    /// <summary>
    /// Finite target value. Changing the target during a transition starts from the current frame.
    /// </summary>
    public double EndValue
    {
        get => GetValue(EndValueProperty);
        set => SetValue(EndValueProperty, value);
    }

    /// <inheritdoc cref="Statistic.Precision" />
    public int Precision
    {
        get => GetValue(PrecisionProperty);
        set => SetValue(PrecisionProperty, value);
    }

    /// <inheritdoc cref="Statistic.GroupSeparator" />
    public string GroupSeparator
    {
        get => GetValue(GroupSeparatorProperty);
        set => SetValue(GroupSeparatorProperty, value);
    }

    /// <inheritdoc cref="Statistic.DecimalSeparator" />
    public string DecimalSeparator
    {
        get => GetValue(DecimalSeparatorProperty);
        set => SetValue(DecimalSeparatorProperty, value);
    }

    /// <summary>
    /// The value rendered in the current frame. The theme transitions it from zero to the first target.
    /// </summary>
    public double AnimatingValue
    {
        get => GetValue(AnimatingValueProperty);
        set => SetValue(AnimatingValueProperty, value);
    }

    #endregion

    #region 内部属性定义

    internal static readonly DirectProperty<StatisticCountUp, string> FormattedValueProperty =
        AvaloniaProperty.RegisterDirect<StatisticCountUp, string>(nameof(FormattedValue), o => o.FormattedValue);

    private string _formattedValue = "0";
    internal string FormattedValue => _formattedValue;

    #endregion

    private NumberFormatInfo? _numberFormat;

    /// <summary>
    /// Applies the latest target, including changes made while detached. Overrides must call the base implementation.
    /// </summary>
    protected override void OnLoaded(RoutedEventArgs e)
    {
        base.OnLoaded(e);
        AnimatingValue = EndValue;
    }

    /// <summary>
    /// Updates the transition target or formats the current frame. Overrides must call the base implementation.
    /// </summary>
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == ParentProperty)
        {
            PseudoClasses.Set(":nested", Parent is Statistic);
        }
        else if (change.Property == EndValueProperty && IsLoaded)
        {
            // Change the transition's base value even when an animated value currently has priority.
            AnimatingValue = EndValue;
        }
        else if (change.Property == PrecisionProperty ||
                 change.Property == GroupSeparatorProperty ||
                 change.Property == DecimalSeparatorProperty)
        {
            _numberFormat = null;
            UpdateText();
        }
        else if (change.Property == AnimatingValueProperty)
        {
            UpdateText();
        }
    }

    private void UpdateText()
    {
        _numberFormat ??= StatisticUtils.GetFormat(Precision, GroupSeparator, DecimalSeparator);
        SetAndRaise(FormattedValueProperty, ref _formattedValue, AnimatingValue.ToString("N", _numberFormat));
    }
}
