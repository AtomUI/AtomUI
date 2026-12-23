using AtomUI.Desktop.Controls.Internal.DateViewer;
using AtomUI.Desktop.Controls.Primitives;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// One popup edit. Only a confirmed endpoint enters the committed range. Hover and raw text
/// may change the display without changing either endpoint.
/// </summary>
internal sealed class DatePickerEditSession
{
    internal DateTimeRange Committed { get; private set; }
    internal DateTimeRange OrderedSelection => Ordered(Committed);
    internal DateTimeRange Draft { get; private set; }
    internal DateRangeActivePart Part { get; private set; }
    internal DatePickerDateRangeConstraint Bounds { get; private set; }
    internal bool IsRange { get; }
    internal bool IsTimed { get; private set; }
    internal bool IsConfirmationRequired { get; private set; }
    internal string? InputText { get; private set; }
    internal DateTime? Preview { get; set; }
    internal DateTime? Candidate => Part == DateRangeActivePart.Start ? Draft.Start : Draft.End;
    internal TimeSpan Time => Candidate?.TimeOfDay ?? _pendingTime;
    internal bool IsInputValid => InputText is null || _parsedDate.HasValue && Bounds.Contains(_parsedDate);
    internal IReadOnlyList<DateTime>? Days { get; private set; }
    internal bool IsConfirmable => Days is { } days
        ? days.All(day => Bounds.Contains(day))
        : IsInputValid && Bounds.Contains(Candidate);
    internal bool IsPreviewing => Preview.HasValue && Preview != Candidate;

    private DateTime? _parsedDate;
    private TimeSpan _pendingTime;
    private DateRangeActivePart? _confirmedPart;

    internal DatePickerEditSession(InfoPickerInput owner, DateTimeRange committed)
    {
        Committed = Draft = committed;
        Days = owner is DatePicker { IsSelectingDays: true } picker ? picker.SelectedDates : null;
        IsRange = owner is RangeDatePicker;
        Part = owner is RangeDatePicker { ActiveEndpoint: RangeEndpoint.End }
            ? DateRangeActivePart.End : DateRangeActivePart.Start;
        // Only a half-filled range carries a confirmation into a new edit.
        if (IsRange && committed.Start.HasValue != committed.End.HasValue)
        {
            _confirmedPart = committed.Start.HasValue ? DateRangeActivePart.Start : DateRangeActivePart.End;
        }
    }

    internal void Configure(InfoPickerInput owner)
    {
        var mode = owner.GetValue(DatePicker.PickerModeProperty);
        Bounds = DatePickerDateRangeConstraint.Create(owner.GetValue(DatePicker.MinDateProperty),
            owner.GetValue(DatePicker.MaxDateProperty), mode);
        IsTimed = mode == DatePickerMode.Date && owner.GetValue(DatePicker.IsShowTimeProperty);
        IsConfirmationRequired = Days is not null || owner.GetValue(DatePicker.IsNeedConfirmProperty) || IsRange && IsTimed;
    }

    internal void Activate(DateRangeActivePart part)
    {
        Part = part;
        _pendingTime = default;
        ClearInput();
    }

    internal void ClearInput()
    {
        InputText = null;
        _parsedDate = null;
        Preview = null;
    }

    internal void Type(string text, DateTime? parsed)
    {
        Preview = null;
        InputText = text;
        _parsedDate = parsed;
        if (parsed is { } value && IsInputValid)
        {
            Draft = WithActiveValue(Draft, Combine(value, value.TimeOfDay));
        }
    }

    internal DateTime Combine(DateTime value, TimeSpan time)
    {
        var date = Bounds.Normalize(value);
        return IsTimed ? date.Date.Add(time) : date;
    }

    internal void ChooseDate(DateTime value, bool isExclusive = false)
    {
        ClearInput();
        if (Days is { } days)
        {
            if (isExclusive)
            {
                Days = [value.Date];
            }
            else
            {
                Days = days.Contains(value.Date)
                    ? days.Where(day => day != value.Date).ToArray()
                    : [.. days, value.Date];
            }
        }
        Draft = WithActiveValue(Draft, value);
    }

    internal void RemoveDay(DateTime value)
    {
        Days = Days?.Where(day => day != value).ToArray();
    }

    internal void ChooseTime(TimeSpan time)
    {
        ClearInput();
        if (Candidate is { } date)
        {
            Draft = WithActiveValue(Draft, date.Date.Add(time));
        }
        else
        {
            // A clock may be chosen before the first date. It belongs only to the active editor.
            _pendingTime = time;
        }
    }

    internal DateTimeRange DisplayRange()
    {
        return Preview is { } preview ? Ordered(WithActiveValue(Draft, preview)) : Draft;
    }

    /// <summary>
    /// Commits only the active candidate. A complete range requires both confirmations in this edit.
    /// </summary>
    internal bool Confirm()
    {
        ClearInput();
        Committed = WithActiveValue(Committed, Candidate);
        if (!IsRange || _confirmedPart.HasValue && _confirmedPart != Part &&
            Committed.Start.HasValue && Committed.End.HasValue)
        {
            Committed = OrderedSelection;
            return true;
        }

        _confirmedPart = Part;
        Activate(Part == DateRangeActivePart.Start ? DateRangeActivePart.End : DateRangeActivePart.Start);
        return false;
    }

    internal DateTimeRange Finish()
    {
        var range = InputText is not null && IsConfirmable && !IsConfirmationRequired
            ? WithActiveValue(Committed, Candidate) : Committed;
        return Ordered(range);
    }

    private DateTimeRange WithActiveValue(DateTimeRange range, DateTime? value) =>
        Part == DateRangeActivePart.Start ? range with { Start = value } : range with { End = value };

    // Equal dates retain the clock assigned to each endpoint.
    private static DateTimeRange Ordered(DateTimeRange range) =>
        range.End?.Date < range.Start?.Date ? new DateTimeRange(range.End, range.Start) : range;
}
