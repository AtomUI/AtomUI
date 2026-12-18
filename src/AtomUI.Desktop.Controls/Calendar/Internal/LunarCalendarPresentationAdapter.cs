using System.Globalization;
using System.Windows.Input;
using AtomUI.Desktop.Controls.Internal.Calendar.Lunar;

namespace AtomUI.Desktop.Controls.Internal.Calendar;

internal sealed class LunarCalendarPresentationAdapter : ICalendarPresentationAdapter
{
    private readonly LunarCalendar _owner;
    private LunarCalendarPanelDataKey? _panelDataKey;
    private LunarCalendarPanelData? _panelData;
    private long _providerRevision;

    internal LunarCalendarPresentationAdapter(LunarCalendar owner)
    {
        _owner = owner;
    }

    public CalendarEffectiveRange GetEffectiveRange(CalendarDateRange? validRange)
    {
        var start = validRange?.Start > LunarCalendar.SupportedRange.Start
            ? validRange.Start
            : LunarCalendar.SupportedRange.Start;
        var end = validRange?.End < LunarCalendar.SupportedRange.End
            ? validRange.End
            : LunarCalendar.SupportedRange.End;
        return end < start
            ? new CalendarEffectiveRange(null, null, true)
            : new CalendarEffectiveRange(start, end, false);
    }

    public DateViewerCellContext? CreateCellContext(Internal.DateViewer.DatePanelSession session, Internal.DateViewer.DateViewerCellModel model)
    {
        if (model.Value is null || model.Kind == DateViewerCellType.Week)
        {
            return null;
        }

        var panelData = GetPanelData(session);
        return CreateLunarContext(panelData, session.Input.Today, model);
    }

    public string GetAutomationName(Internal.DateViewer.DatePanelSession session, Internal.DateViewer.DateViewerCellModel model)
    {
        var baseName = DefaultCalendarPresentationAdapter.Instance.GetAutomationName(session, model);
        if (model.Value is not { } date || model.Kind == DateViewerCellType.Week)
        {
            return baseName;
        }

        var data = GetPanelData(session);
        if (model.Kind == DateViewerCellType.Month)
        {
            var fullRange = string.Join(", ", data.Months[date.Month].Select(LunarCalendarFormatter.FormatLunarMonth));
            return string.IsNullOrEmpty(fullRange) ? baseName : $"{baseName}, {fullRange}";
        }

        data.Dates.TryGetValue(date, out var info);
        data.Holidays.TryGetValue(date, out var holiday);
        var (text, _) = ResolveSecondaryText(info, Array.Empty<LunarCalendarMonthInfo>(), holiday);
        return string.IsNullOrEmpty(text) ? baseName : $"{baseName}, {text}";
    }

    public string FormatYearOption(int year, CultureInfo culture)
    {
        var info = LunarCalendarDateProjector.Create(new DateTime(year, 7, 1));
        var stemBranch = LunarCalendarFormatter.FormatStemBranch(info.HeavenlyStem, info.EarthlyBranch);
        var zodiac = LunarCalendarFormatter.FormatZodiac(info.Zodiac);
        return $"{year} ({stemBranch}{zodiac}年)";
    }

    public string FormatMonthOption(int year, int month, CultureInfo culture)
    {
        var solarMonth = culture.DateTimeFormat.AbbreviatedMonthNames[month - 1];
        var lunarRange = LunarCalendarFormatter.FormatMonthRange(
            LunarCalendarMonthIntersectionResolver.Resolve(year, month));
        return $"{solarMonth} ({lunarRange})";
    }

    public CalendarHeaderContext CreateHeaderContext(
        AtomUI.Desktop.Controls.Calendar owner,
        ICommand changeValueCommand,
        ICommand changeModeCommand)
    {
        var culture = owner.CurrentCulture;
        var info = _owner.SelectedLunarDateInfo;
        var yearText = FormatYearOption(owner.Value.Year, culture);
        var monthText = LunarCalendarFormatter.FormatMonthRange(
            LunarCalendarMonthIntersectionResolver.Resolve(owner.Value.Year, owner.Value.Month));
        return new LunarCalendarHeaderContext(
            owner.Value,
            owner.Mode,
            changeValueCommand,
            changeModeCommand,
            info,
            LunarCalendar.SupportedRange,
            yearText,
            monthText);
    }

    internal void InvalidatePanelData()
    {
        _panelDataKey = null;
        _panelData = null;
    }

    internal void RefreshHolidayData()
    {
        _providerRevision++;
        InvalidatePanelData();
    }

    private LunarCalendarCellContext CreateLunarContext(LunarCalendarPanelData panelData,
        DateTime today, Internal.DateViewer.DateViewerCellModel model)
    {
        var date = model.Value!.Value.Date;
        panelData.Dates.TryGetValue(date, out var dateInfo);
        panelData.Holidays.TryGetValue(date, out var holiday);
        var months = model.Kind == DateViewerCellType.Month && panelData.Months.TryGetValue(date.Month, out var value)
            ? value : Array.Empty<LunarCalendarMonthInfo>();
        var (secondaryText, secondaryKind) = ResolveSecondaryText(dateInfo, months, holiday);
        var isAdjustedWorkday = holiday?.Kind == LunarCalendarHolidayKind.Workday;
        var isWeekend = model.Kind == DateViewerCellType.Date &&
                        date.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday && !isAdjustedWorkday;
        return new LunarCalendarCellContext(date, today, model.Kind, model.DisplayText, model.IsToday,
            model.IsInView, model.IsSelected, model.IsDisabled, dateInfo, months, holiday, secondaryText,
            secondaryKind, isWeekend, holiday?.Kind == LunarCalendarHolidayKind.Holiday, isAdjustedWorkday)
        { IsFocused = model.IsFocused };
    }

    private (string Text, LunarCalendarSecondaryContentKind Kind) ResolveSecondaryText(
        LunarCalendarDateInfo? dateInfo,
        IReadOnlyList<LunarCalendarMonthInfo> months,
        LunarCalendarHoliday? holiday)
    {
        if (months.Count > 0)
        {
            return (LunarCalendarFormatter.FormatMonthRange(months), LunarCalendarSecondaryContentKind.LunarDay);
        }

        if (dateInfo is null)
        {
            return (string.Empty, LunarCalendarSecondaryContentKind.LunarDay);
        }

        if (_owner.HolidayDisplayMode == LunarCalendarHolidayDisplayMode.NameAndMarker &&
            holiday is not null && !string.IsNullOrWhiteSpace(holiday.Name))
        {
            return (holiday.Name, holiday.Kind == LunarCalendarHolidayKind.Holiday
                ? LunarCalendarSecondaryContentKind.Holiday
                : LunarCalendarSecondaryContentKind.Workday);
        }

        if (_owner.IsTraditionalFestivalVisible && dateInfo.TraditionalFestivals.Count > 0)
        {
            return (LunarCalendarFormatter.FormatFestival(dateInfo.TraditionalFestivals[0]),
                LunarCalendarSecondaryContentKind.TraditionalFestival);
        }

        if (_owner.IsSolarTermVisible && dateInfo.SolarTerm is { } solarTerm)
        {
            return (LunarCalendarFormatter.FormatSolarTerm(solarTerm),
                LunarCalendarSecondaryContentKind.SolarTerm);
        }

        return (LunarCalendarFormatter.FormatLunarDay(dateInfo),
            LunarCalendarSecondaryContentKind.LunarDay);
    }

    private LunarCalendarPanelData GetPanelData(Internal.DateViewer.DatePanelSession session)
    {
        var input = session.Input;
        var displayDate = input.DisplayDate;
        var culture = input.Culture;
        var panelKind = input.PanelKind;
        var isDatePanel = panelKind == DateViewerPanelKind.Date;
        // Calendar hosts one panel in date order. A week number precedes the first date of each row.
        var cells = session.Models[0].Cells;
        var provider = isDatePanel && _owner.HolidayDisplayMode != LunarCalendarHolidayDisplayMode.Disabled
            ? _owner.HolidayProvider : null;
        var key = new LunarCalendarPanelDataKey(panelKind, displayDate.Year,
            isDatePanel ? displayDate.Month : 0,
            isDatePanel ? cells[input.IsWeekNumberColumnVisible ? 1 : 0].Value : null,
            isDatePanel ? cells[^1].Value : null,
            culture.Name, provider, _providerRevision);
        if (_panelData is not null && _panelDataKey?.Matches(key) == true)
        {
            return _panelData;
        }

        _panelData = isDatePanel ? BuildMonthPanelData(cells, culture, provider) : BuildYearPanelData(displayDate.Year);
        _panelDataKey = key;
        return _panelData;
    }

    private static LunarCalendarPanelData BuildMonthPanelData(
        IReadOnlyList<Internal.DateViewer.DateViewerCellModel> cells, CultureInfo culture,
        ILunarCalendarHolidayProvider? provider)
    {
        var dates = new Dictionary<DateTime, LunarCalendarDateInfo>(cells.Count);
        DateTime? first = null;
        var last = default(DateTime);
        foreach (var cell in cells)
        {
            if (cell.Kind != DateViewerCellType.Date || cell.Value is not { } date ||
                date < LunarCalendar.SupportedRange.Start || date > LunarCalendar.SupportedRange.End)
            {
                continue;
            }

            first ??= date;
            last = date;
            dates.Add(date, LunarCalendarDateProjector.Create(date));
        }

        var holidays = new Dictionary<DateTime, LunarCalendarHoliday>();
        if (provider is not null && first.HasValue)
        {
            var visibleRange = new CalendarDateRange(first.Value, last);
            if (provider.TryGetHolidays(visibleRange, culture, out var providerRows))
            {
                if (providerRows is null)
                {
                    throw new InvalidOperationException("A successful holiday provider query must return a non-null collection.");
                }

                foreach (var row in providerRows)
                {
                    if (row.Kind is not LunarCalendarHolidayKind.Holiday and not LunarCalendarHolidayKind.Workday)
                    {
                        throw new ArgumentOutOfRangeException(nameof(row.Kind));
                    }

                    var date = row.Date.Date;
                    if (date < visibleRange.Start || date > visibleRange.End ||
                        date < LunarCalendar.SupportedRange.Start || date > LunarCalendar.SupportedRange.End)
                    {
                        continue;
                    }

                    holidays[date] = new LunarCalendarHoliday(date, row.Name, row.Kind);
                }
            }
        }

        return new LunarCalendarPanelData(dates, new Dictionary<int, IReadOnlyList<LunarCalendarMonthInfo>>(), holidays);
    }

    private static LunarCalendarPanelData BuildYearPanelData(int year)
    {
        var months = new Dictionary<int, IReadOnlyList<LunarCalendarMonthInfo>>(12);
        for (var month = 1; month <= 12; month++)
        {
            months.Add(month, LunarCalendarMonthIntersectionResolver.Resolve(year, month));
        }

        return new LunarCalendarPanelData(
            new Dictionary<DateTime, LunarCalendarDateInfo>(),
            months,
            new Dictionary<DateTime, LunarCalendarHoliday>());
    }
}
