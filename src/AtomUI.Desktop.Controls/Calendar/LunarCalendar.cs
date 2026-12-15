using AtomUI.Desktop.Controls.Internal.Calendar;
using AtomUI.Desktop.Controls.Internal.Calendar.Lunar;
using Avalonia;
using Avalonia.Data;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// A <see cref="Calendar" /> whose cells also show lunar information: the lunar day, solar terms, traditional
/// festivals and, through a <see cref="HolidayProvider" />, holidays and adjusted workdays.
/// </summary>
public partial class LunarCalendar : Calendar
{
    #region 公共属性定义

    /// <summary>
    /// The range from 1900-01-01 to 2100-12-31, the dates the lunar calendar has lunar information for.
    /// <see cref="Calendar.Value" /> is coerced into this range with its time of day dropped, and date cells
    /// outside it show no lunar text.
    /// </summary>
    public static CalendarDateRange SupportedRange { get; } =
        new(new DateTime(1900, 1, 1), new DateTime(2100, 12, 31));

    /// <summary>
    /// Identifies the <see cref="IsShowSolarTerms" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsShowSolarTermsProperty =
        AvaloniaProperty.Register<LunarCalendar, bool>(nameof(IsShowSolarTerms), true);

    /// <summary>
    /// Identifies the <see cref="IsShowTraditionalFestivals" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsShowTraditionalFestivalsProperty =
        AvaloniaProperty.Register<LunarCalendar, bool>(nameof(IsShowTraditionalFestivals), true);

    /// <summary>
    /// Identifies the <see cref="IsShowHolidays" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsShowHolidaysProperty =
        AvaloniaProperty.Register<LunarCalendar, bool>(nameof(IsShowHolidays), true);

    /// <summary>
    /// Identifies the <see cref="IsHighlightWeekends" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsHighlightWeekendsProperty =
        AvaloniaProperty.Register<LunarCalendar, bool>(nameof(IsHighlightWeekends), true);

    /// <summary>
    /// Identifies the <see cref="HolidayProvider" /> property.
    /// </summary>
    public static readonly StyledProperty<ILunarCalendarHolidayProvider?> HolidayProviderProperty =
        AvaloniaProperty.Register<LunarCalendar, ILunarCalendarHolidayProvider?>(nameof(HolidayProvider));

    /// <summary>
    /// Identifies the <see cref="SelectedLunarDateInfo" /> property.
    /// </summary>
    public static readonly DirectProperty<LunarCalendar, LunarCalendarDateInfo> SelectedLunarDateInfoProperty =
        AvaloniaProperty.RegisterDirect<LunarCalendar, LunarCalendarDateInfo>(
            nameof(SelectedLunarDateInfo),
            owner => owner.SelectedLunarDateInfo);

    /// <summary>
    /// Gets or sets whether the solar term of a date is shown as the second line of its cell instead of the lunar
    /// day name. A holiday name or a traditional festival still takes precedence. The default is
    /// <see langword="true" />.
    /// </summary>
    public bool IsShowSolarTerms
    {
        get => GetValue(IsShowSolarTermsProperty);
        set => SetValue(IsShowSolarTermsProperty, value);
    }

    /// <summary>
    /// Gets or sets whether the first traditional festival of a date is shown as the second line of its cell
    /// instead of the lunar day name. A holiday name still takes precedence. The default is
    /// <see langword="true" />.
    /// </summary>
    public bool IsShowTraditionalFestivals
    {
        get => GetValue(IsShowTraditionalFestivalsProperty);
        set => SetValue(IsShowTraditionalFestivalsProperty, value);
    }

    /// <summary>
    /// Gets or sets whether the date panel asks <see cref="HolidayProvider" /> for holidays and adjusted workdays.
    /// While it is <see langword="true" />, a holiday with a non-empty name is the second line of the date cell,
    /// ahead of a traditional festival, a solar term or the lunar day name. While it is <see langword="false" />,
    /// the provider is not asked and no cell is a holiday or an adjusted workday. The default is
    /// <see langword="true" />.
    /// </summary>
    public bool IsShowHolidays
    {
        get => GetValue(IsShowHolidaysProperty);
        set => SetValue(IsShowHolidaysProperty, value);
    }

    /// <summary>
    /// Gets or sets whether date cells on a Saturday or Sunday get the <c>:weekend</c> state. A date that the
    /// holiday provider marks as an adjusted workday is excluded. The theme forwards the value to the cell content
    /// of every date cell. The default is <see langword="true" />.
    /// </summary>
    public bool IsHighlightWeekends
    {
        get => GetValue(IsHighlightWeekendsProperty);
        set => SetValue(IsHighlightWeekendsProperty, value);
    }

    /// <summary>
    /// Gets or sets the source of the holidays and adjusted workdays shown in the date cells, or
    /// <see langword="null" /> to show none. It is asked only while <see cref="IsShowHolidays" /> is
    /// <see langword="true" />. Call <see cref="RefreshHolidayData" /> when its data changes while the instance
    /// stays the same. The default is <see langword="null" />.
    /// </summary>
    public ILunarCalendarHolidayProvider? HolidayProvider
    {
        get => GetValue(HolidayProviderProperty);
        set => SetValue(HolidayProviderProperty, value);
    }

    private LunarCalendarDateInfo _selectedLunarDateInfo =
        LunarCalendarDateProjector.Create(ClampToSupportedRange(DateTime.Today));

    /// <summary>
    /// Gets the lunar information of the date of <see cref="Calendar.Value" />. It is updated whenever
    /// <see cref="Calendar.Value" /> changes, before that change reaches the base class and the change listeners.
    /// </summary>
    public LunarCalendarDateInfo SelectedLunarDateInfo
    {
        get => _selectedLunarDateInfo;
        private set => SetAndRaise(SelectedLunarDateInfoProperty, ref _selectedLunarDateInfo, value);
    }

    #endregion

    private readonly LunarCalendarPresentationAdapter? _lunarPresentationAdapter;

    static LunarCalendar()
    {
        ValueProperty.OverrideMetadata<LunarCalendar>(
            new StyledPropertyMetadata<DateTime>(
                defaultBindingMode: BindingMode.TwoWay,
                coerce: static (_, value) => ClampToSupportedRange(value)));
    }

    public LunarCalendar()
    {
        _lunarPresentationAdapter = new LunarCalendarPresentationAdapter(this);
        PresentationAdapter = _lunarPresentationAdapter;
        UpdateSelectedLunarDateInfo();
    }

    /// <summary>
    /// Discards cached holiday data and refreshes the date cells and custom header. Call this method when
    /// the current <see cref="HolidayProvider" /> changes its data. Replacing the provider triggers a refresh
    /// automatically. Only a month view with <see cref="IsShowHolidays" /> enabled queries the provider.
    /// </summary>
    public void RefreshHolidayData()
    {
        _lunarPresentationAdapter?.RefreshHolidayData();
        RefreshPresentation();
    }

    /// <summary>
    /// Drops the cached lunar panel data when the control leaves the visual tree, so that the data is rebuilt with
    /// the current holiday provider when the control is attached again. The base implementation is called
    /// afterwards.
    /// </summary>
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        _lunarPresentationAdapter?.InvalidatePanelData();
        base.OnDetachedFromVisualTree(e);
    }

    /// <summary>
    /// Updates <see cref="SelectedLunarDateInfo" /> before the base class is told about a change of
    /// <see cref="Calendar.Value" />, and after that call rebuilds the presentation when
    /// <see cref="IsShowSolarTerms" />, <see cref="IsShowTraditionalFestivals" />, <see cref="IsShowHolidays" />,
    /// <see cref="IsHighlightWeekends" /> or <see cref="HolidayProvider" /> changed. An override must call the base
    /// implementation to keep both.
    /// </summary>
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        if (change.Property == ValueProperty && _lunarPresentationAdapter is not null)
        {
            UpdateSelectedLunarDateInfo();
        }

        base.OnPropertyChanged(change);

        if (_lunarPresentationAdapter is null)
        {
            return;
        }

        if (change.Property == IsShowSolarTermsProperty ||
            change.Property == IsShowTraditionalFestivalsProperty ||
            change.Property == IsShowHolidaysProperty ||
            change.Property == IsHighlightWeekendsProperty ||
            change.Property == HolidayProviderProperty)
        {
            _lunarPresentationAdapter.InvalidatePanelData();
            RefreshPresentation();
        }
    }

    private void UpdateSelectedLunarDateInfo()
    {
        SelectedLunarDateInfo = LunarCalendarDateProjector.Create(Value.Date);
    }

    private static DateTime ClampToSupportedRange(DateTime value)
    {
        var date = value.Date;
        if (date < SupportedRange.Start)
        {
            return SupportedRange.Start;
        }

        return date > SupportedRange.End ? SupportedRange.End : date;
    }
}
