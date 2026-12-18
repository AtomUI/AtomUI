using System.Globalization;
using AtomUI.Desktop.Controls.Localization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;

namespace AtomUI.Desktop.Controls.Internal.Calendar;

/// <summary>
/// The default header of a <see cref="AtomUI.Desktop.Controls.Calendar" />. It shows the year Select, the month
/// Select and the switch between <see cref="CalendarMode.Month" /> and <see cref="CalendarMode.Year" /> mode;
/// the month Select exists only in Month mode.
/// It only reports user input through its events and owns no value, mode or selection state.
/// </summary>
[TemplatePart(YearSelectPart, typeof(ComboBox))]
[TemplatePart(MonthSelectPart, typeof(ComboBox))]
[TemplatePart(ModeSwitchPart, typeof(OptionButtonGroup))]
internal sealed partial class CalendarHeader : TemplatedControl
{
    #region 公共属性定义

    public static readonly StyledProperty<DateTime> ValueProperty =
        AvaloniaProperty.Register<CalendarHeader, DateTime>(nameof(Value));

    public static readonly StyledProperty<CalendarMode> ModeProperty =
        AvaloniaProperty.Register<CalendarHeader, CalendarMode>(nameof(Mode));

    public static readonly StyledProperty<CalendarDateRange?> ValidRangeProperty =
        AvaloniaProperty.Register<CalendarHeader, CalendarDateRange?>(nameof(ValidRange));

    public static readonly StyledProperty<CultureInfo?> CultureProperty =
        AvaloniaProperty.Register<CalendarHeader, CultureInfo?>(nameof(Culture));

    public static readonly StyledProperty<DateViewerPresentation> PresentationProperty =
        AtomUI.Desktop.Controls.Calendar.PresentationProperty.AddOwner<CalendarHeader>(
            new StyledPropertyMetadata<DateViewerPresentation>(DateViewerPresentation.Content));

    public DateTime Value
    {
        get => GetValue(ValueProperty);
        set => SetValue(ValueProperty, value);
    }

    public CalendarMode Mode
    {
        get => GetValue(ModeProperty);
        set => SetValue(ModeProperty, value);
    }

    public CalendarDateRange? ValidRange
    {
        get => GetValue(ValidRangeProperty);
        set => SetValue(ValidRangeProperty, value);
    }

    public CultureInfo? Culture
    {
        get => GetValue(CultureProperty);
        set => SetValue(CultureProperty, value);
    }

    public DateViewerPresentation Presentation
    {
        get => GetValue(PresentationProperty);
        set => SetValue(PresentationProperty, value);
    }

    #endregion

    #region 公共事件定义

    /// <summary>
    /// Raised when the user picks a year in the year Select. The argument is the complete target date: the current
    /// month and day are kept, the month is clamped to the months the valid range allows in the new year, and the
    /// day is reduced to the last day of the resulting month.
    /// </summary>
    public event EventHandler<DateTime>? YearSelected;

    /// <summary>
    /// Raised when the user picks a month in the month Select. The argument is the complete target date: the
    /// current year and day are kept, and the day is reduced to the last day of the target month.
    /// </summary>
    public event EventHandler<DateTime>? MonthSelected;

    /// <summary>
    /// Raised when the user switches the mode switch to the mode other than the current <see cref="Mode" />.
    /// The argument is the requested mode. The header does not change its own <see cref="Mode" />.
    /// </summary>
    public event EventHandler<CalendarMode>? ModeSwitched;

    #endregion

    #region 内部属性定义

    // Minimum widths of the year and month Selects. The hosting Calendar or LunarCalendar theme assigns its own
    // Token to these plain properties, so the values reach only the header instead of inheriting through the tree.
    internal static readonly StyledProperty<double> YearControlWidthProperty =
        AvaloniaProperty.Register<CalendarHeader, double>(nameof(YearControlWidth));

    internal static readonly StyledProperty<double> MonthControlWidthProperty =
        AvaloniaProperty.Register<CalendarHeader, double>(nameof(MonthControlWidth));

    internal double YearControlWidth
    {
        get => GetValue(YearControlWidthProperty);
        set => SetValue(YearControlWidthProperty, value);
    }

    internal double MonthControlWidth
    {
        get => GetValue(MonthControlWidthProperty);
        set => SetValue(MonthControlWidthProperty, value);
    }

    #endregion

    #region 内部协作 API

    internal const string YearSelectPart = "PART_YearSelect";
    internal const string MonthSelectPart = "PART_MonthSelect";
    internal const string ModeSwitchPart = "PART_ModeSwitch";

    internal ICalendarPresentationAdapter PresentationAdapter
    {
        get => _presentationAdapter;
        set
        {
            ArgumentNullException.ThrowIfNull(value);
            if (ReferenceEquals(_presentationAdapter, value))
            {
                return;
            }

            _presentationAdapter = value;
            SyncFromState();
        }
    }

    #endregion

    private AtomUI.Desktop.Controls.ComboBox? _yearSelect;
    private AtomUI.Desktop.Controls.ComboBox? _monthSelect;
    private OptionButtonGroup? _modeSwitch;
    private bool _isSynchronizing;
    private bool _yearDropDownActive;
    private bool _monthDropDownActive;
    private ICalendarPresentationAdapter _presentationAdapter = DefaultCalendarPresentationAdapter.Instance;

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);

        Detach();

        _yearSelect = e.NameScope.Find<AtomUI.Desktop.Controls.ComboBox>(YearSelectPart);
        _monthSelect = e.NameScope.Find<AtomUI.Desktop.Controls.ComboBox>(MonthSelectPart);
        _modeSwitch = e.NameScope.Find<OptionButtonGroup>(ModeSwitchPart);

        if (_yearSelect is not null)
        {
            _yearSelect.SelectionChanged += HandleYearChanged;
            _yearSelect.DropDownOpened += HandleSelectDropDownOpened;
            _yearSelect.DropDownClosed += HandleSelectDropDownClosed;
        }

        if (_monthSelect is not null)
        {
            _monthSelect.SelectionChanged += HandleMonthChanged;
            _monthSelect.DropDownOpened += HandleSelectDropDownOpened;
            _monthSelect.DropDownClosed += HandleSelectDropDownClosed;
        }

        if (_modeSwitch is not null)
        {
            _modeSwitch.SelectionChanged += HandleModeChanged;
        }

        SyncFromState();
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == ValueProperty)
        {
            var previous = change.GetOldValue<DateTime>();
            if (previous.Year == Value.Year)
            {
                // Days do not affect either list. Within a year only the selected month can change.
                if (previous.Month != Value.Month && Mode == CalendarMode.Month && _monthSelect is not null)
                {
                    SyncFromState(monthOnly: true);
                }

                return;
            }

            SyncFromState();
        }
        else if (change.Property == ModeProperty ||
                 change.Property == ValidRangeProperty ||
                 change.Property == CultureProperty)
        {
            SyncFromState();
        }
    }

    private void Detach()
    {
        if (_yearSelect is not null)
        {
            _yearSelect.SelectionChanged -= HandleYearChanged;
            _yearSelect.DropDownOpened -= HandleSelectDropDownOpened;
            _yearSelect.DropDownClosed -= HandleSelectDropDownClosed;
        }

        if (_monthSelect is not null)
        {
            _monthSelect.SelectionChanged -= HandleMonthChanged;
            _monthSelect.DropDownOpened -= HandleSelectDropDownOpened;
            _monthSelect.DropDownClosed -= HandleSelectDropDownClosed;
        }

        if (_modeSwitch is not null)
        {
            _modeSwitch.SelectionChanged -= HandleModeChanged;
        }

        _yearDropDownActive = false;
        _monthDropDownActive = false;
    }

    private bool IsDropDownActive =>
        _yearSelect?.IsDropDownOpen == true ||
        _monthSelect?.IsDropDownOpen == true ||
        _yearDropDownActive ||
        _monthDropDownActive;

    private void SyncFromState(bool monthOnly = false)
    {
        if (_isSynchronizing)
        {
            return;
        }

        // Replacing either list can synchronously select an item from the previous panel.
        _isSynchronizing = true;
        try
        {
            if (monthOnly && _monthSelect is not null)
            {
                SetSelectedItem(_monthSelect, Value.Month);
                return;
            }

            SyncHeaderControls();
        }
        finally
        {
            _isSynchronizing = false;
        }
    }

    private void SyncHeaderControls()
    {
        if (_yearSelect is null || _monthSelect is null)
        {
            return;
        }

        var culture = Culture ?? CultureInfo.CurrentCulture;
        var value = Value.Date;
        var effectiveRange = PresentationAdapter.GetEffectiveRange(ValidRange);

        var years = effectiveRange.IsEmpty
            ? Array.Empty<int>()
            : CalendarHeaderOptions.BuildYearOptions(
                value.Year, effectiveRange.Start?.Year, effectiveRange.End?.Year);
        var yearItems = years
            .Select(y => new CalendarHeaderItem(y, PresentationAdapter.FormatYearOption(y, culture)))
            .ToList();

        // The month Select is shown in Month mode only.
        var showMonth = Mode == CalendarMode.Month;
        var monthItems = showMonth
            ? (effectiveRange.IsEmpty
                ? Array.Empty<int>()
                : CalendarHeaderOptions.BuildMonthOptions(value.Year, effectiveRange.Start, effectiveRange.End))
                .Select(m => new CalendarHeaderItem(m, PresentationAdapter.FormatMonthOption(value.Year, m, culture)))
                .ToList()
            : null;

        var yearItemsChanged = !HasSameItems(_yearSelect.ItemsSource, yearItems);
        var monthItemsChanged = monthItems is not null && !HasSameItems(_monthSelect.ItemsSource, monthItems);

        // Replacing ItemsSource creates/removes popup item visuals. Keep the current
        // source intact until the popup has completed its close traversal.
        if (IsDropDownActive && (yearItemsChanged || monthItemsChanged))
        {
            return;
        }

        if (yearItemsChanged)
        {
            _yearSelect.ItemsSource = yearItems;
        }

        if (monthItemsChanged && monthItems is not null)
        {
            _monthSelect.ItemsSource = monthItems;
        }

        SetSelectedItem(_yearSelect, value.Year);
        if (showMonth)
        {
            SetSelectedItem(_monthSelect, value.Month);
        }

        if (_modeSwitch is not null)
        {
            if (_modeSwitch.Items.Count >= 2)
            {
                var localizer = Application.Current is { } application
                    ? global::AtomUI.ApplicationExtensions.GetLocalizer(application)
                    : null;
                var monthLabel = localizer?.Get(CalendarControlLangResourceKind.Month)
                                 ?? CalendarControlLangResourceKind.Month.ToString();
                var yearLabel = localizer?.Get(CalendarControlLangResourceKind.Year)
                                ?? CalendarControlLangResourceKind.Year.ToString();

                if (_modeSwitch.Items[0] is OptionButton monthItem && !Equals(monthItem.Content, monthLabel))
                {
                    monthItem.Content = monthLabel;
                }

                if (_modeSwitch.Items[1] is OptionButton yearItem && !Equals(yearItem.Content, yearLabel))
                {
                    yearItem.Content = yearLabel;
                }
            }

            var selectedIndex = Mode == CalendarMode.Year ? 1 : 0;
            if (_modeSwitch.SelectedIndex != selectedIndex)
            {
                _modeSwitch.SelectedIndex = selectedIndex;
            }
        }
    }

    private static bool HasSameItems(
        System.Collections.IEnumerable? source,
        IReadOnlyList<CalendarHeaderItem> expected)
    {
        return source is System.Collections.Generic.IEnumerable<CalendarHeaderItem> current &&
               current.SequenceEqual(expected);
    }

    private static void SetSelectedItem(AtomUI.Desktop.Controls.ComboBox select, int key)
    {
        if (select.SelectedItem is CalendarHeaderItem current && current.Key == key)
        {
            return;
        }

        if (select.ItemsSource is System.Collections.Generic.IEnumerable<CalendarHeaderItem> items)
        {
            select.SelectedItem = items.FirstOrDefault(item => item.Key == key);
        }
    }

    private void HandleSelectDropDownOpened(object? sender, EventArgs e)
    {
        if (ReferenceEquals(sender, _yearSelect))
        {
            _yearDropDownActive = true;
        }
        else if (ReferenceEquals(sender, _monthSelect))
        {
            _monthDropDownActive = true;
        }
    }

    private void HandleSelectDropDownClosed(object? sender, EventArgs e)
    {
        if (ReferenceEquals(sender, _yearSelect))
        {
            _yearDropDownActive = false;
        }
        else if (ReferenceEquals(sender, _monthSelect))
        {
            _monthDropDownActive = false;
        }

        SyncFromState();
    }

    private void HandleYearChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (_isSynchronizing || _yearSelect?.SelectedItem is not CalendarHeaderItem item || item.Key == Value.Year)
        {
            return;
        }

        var value = Value.Date;
        var year = item.Key;
        var effectiveRange = PresentationAdapter.GetEffectiveRange(ValidRange);
        var month = CalendarHeaderOptions.ClampMonthToYear(
            value.Month, year, effectiveRange.Start, effectiveRange.End);
        var day = Math.Min(value.Day, DateTime.DaysInMonth(year, month));
        YearSelected?.Invoke(this, new DateTime(year, month, day));
    }

    private void HandleMonthChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (_isSynchronizing || _monthSelect?.SelectedItem is not CalendarHeaderItem item || item.Key == Value.Month)
        {
            return;
        }

        var value = Value.Date;
        var month = item.Key;
        var day = Math.Min(value.Day, DateTime.DaysInMonth(value.Year, month));
        MonthSelected?.Invoke(this, new DateTime(value.Year, month, day));
    }

    private void HandleModeChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (_isSynchronizing || _modeSwitch is null)
        {
            return;
        }

        var mode = _modeSwitch.SelectedIndex == 1 ? CalendarMode.Year : CalendarMode.Month;
        if (mode != Mode)
        {
            ModeSwitched?.Invoke(this, mode);
        }
    }
}

/// <summary>
/// An item of a header Select: the key is the year or month that the header reports when the item is selected,
/// and the display text is what the Select shows.
/// </summary>
internal sealed record CalendarHeaderItem(int Key, string Display)
{
    public override string ToString() => Display;
}
