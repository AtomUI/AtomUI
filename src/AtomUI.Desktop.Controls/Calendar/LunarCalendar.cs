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
    /// <see cref="Calendar.Value" /> is constrained to these dates, keeping the time of day and kind. Date cells
    /// outside it show no lunar text.
    /// </summary>
    public static CalendarDateRange SupportedRange { get; } =
        new(new DateTime(1900, 1, 1), new DateTime(2100, 12, 31));

    /// <summary>
    /// Identifies the <see cref="IsSolarTermVisible" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsSolarTermVisibleProperty =
        AvaloniaProperty.Register<LunarCalendar, bool>(nameof(IsSolarTermVisible), true);

    /// <summary>
    /// Identifies the <see cref="IsTraditionalFestivalVisible" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsTraditionalFestivalVisibleProperty =
        AvaloniaProperty.Register<LunarCalendar, bool>(nameof(IsTraditionalFestivalVisible), true);

    /// <summary>
    /// Identifies the <see cref="HolidayDisplayMode" /> property.
    /// </summary>
    public static readonly StyledProperty<LunarCalendarHolidayDisplayMode> HolidayDisplayModeProperty =
        AvaloniaProperty.Register<LunarCalendar, LunarCalendarHolidayDisplayMode>(
            nameof(HolidayDisplayMode), LunarCalendarHolidayDisplayMode.NameAndMarker);

    /// <summary>
    /// Identifies the <see cref="IsWeekendHighlightEnabled" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsWeekendHighlightEnabledProperty =
        AvaloniaProperty.Register<LunarCalendar, bool>(nameof(IsWeekendHighlightEnabled), true);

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
    public bool IsSolarTermVisible
    {
        get => GetValue(IsSolarTermVisibleProperty);
        set => SetValue(IsSolarTermVisibleProperty, value);
    }

    /// <summary>
    /// Gets or sets whether the first traditional festival of a date is shown as the second line of its cell
    /// instead of the lunar day name. A holiday name still takes precedence. The default is
    /// <see langword="true" />.
    /// </summary>
    public bool IsTraditionalFestivalVisible
    {
        get => GetValue(IsTraditionalFestivalVisibleProperty);
        set => SetValue(IsTraditionalFestivalVisibleProperty, value);
    }

    /// <summary>
    /// Controls holiday and adjusted workday data, markers and names. The default is
    /// <see cref="LunarCalendarHolidayDisplayMode.NameAndMarker" />.
    /// </summary>
    public LunarCalendarHolidayDisplayMode HolidayDisplayMode
    {
        get => GetValue(HolidayDisplayModeProperty);
        set => SetValue(HolidayDisplayModeProperty, value);
    }

    /// <summary>
    /// Gets or sets whether date cells on a Saturday or Sunday get the <c>:weekend</c> state. A date that the
    /// holiday provider marks as an adjusted workday is excluded. The theme forwards the value to the cell content
    /// of every date cell. The default is <see langword="true" />.
    /// </summary>
    public bool IsWeekendHighlightEnabled
    {
        get => GetValue(IsWeekendHighlightEnabledProperty);
        set => SetValue(IsWeekendHighlightEnabledProperty, value);
    }

    /// <summary>
    /// Gets or sets the source of the holidays and adjusted workdays shown in the date cells, or
    /// <see langword="null" /> to show none. The month panel queries the provider unless
    /// <see cref="HolidayDisplayMode" /> is <see cref="LunarCalendarHolidayDisplayMode.Disabled" />. Call <see cref="RefreshHolidayData" /> when its data changes while the instance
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
    /// automatically. The month panel queries the provider only when holiday data is enabled.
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
    /// <see cref="IsSolarTermVisible" />, <see cref="IsTraditionalFestivalVisible" />, <see cref="HolidayDisplayMode" />,
    /// <see cref="IsWeekendHighlightEnabled" /> or <see cref="HolidayProvider" /> changed. An override must call the base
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

        if (change.Property == IsSolarTermVisibleProperty ||
            change.Property == IsTraditionalFestivalVisibleProperty ||
            change.Property == HolidayDisplayModeProperty ||
            change.Property == IsWeekendHighlightEnabledProperty ||
            change.Property == HolidayProviderProperty)
        {
            if (change.Property == HolidayProviderProperty ||
                change.Property == HolidayDisplayModeProperty && HolidayDisplayMode == LunarCalendarHolidayDisplayMode.Disabled)
            {
                _lunarPresentationAdapter.InvalidatePanelData();
            }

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
        var clamped = Math.Clamp(date.Ticks, SupportedRange.Start.Ticks, SupportedRange.End.Ticks);
        return value.AddTicks(clamped - date.Ticks);
    }
}
