using AtomUI.Desktop.Controls.Internal.DateViewer;
using AtomUI.Desktop.Controls.Primitives;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// One popup edit. Only a confirmed endpoint enters the committed range. Hover and raw text
/// may change the display without changing either endpoint.
/// </summary>
internal sealed class DatePickerEditSession
{
    internal DateViewerRange Committed { get; private set; }
    internal DateViewerRange OrderedSelection => Ordered(Committed);
    internal DateViewerRange Draft { get; private set; }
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
    internal bool IsConfirmable => IsInputValid && Bounds.Contains(Candidate);
    internal bool IsPreviewing => Preview.HasValue && Preview != Candidate;

    private DateTime? _parsedDate;
    private TimeSpan _pendingTime;
    private DateRangeActivePart? _confirmedPart;

    internal DatePickerEditSession(InfoPickerInput owner, DateViewerRange committed)
    {
        Committed = Draft = committed;
        IsRange = owner is RangeDatePicker;
        Part = owner is RangeDatePicker { RangeActivatedPart: RangeActivatedPart.End }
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
        IsConfirmationRequired = owner.GetValue(DatePicker.IsNeedConfirmProperty) || IsRange && IsTimed;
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

    internal void ChooseDate(DateTime value)
    {
        ClearInput();
        Draft = WithActiveValue(Draft, value);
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

    internal DateViewerRange DisplayRange()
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

    internal DateViewerRange Finish()
    {
        var range = InputText is not null && IsConfirmable && !IsConfirmationRequired
            ? WithActiveValue(Committed, Candidate) : Committed;
        return Ordered(range);
    }

    private DateViewerRange WithActiveValue(DateViewerRange range, DateTime? value) =>
        Part == DateRangeActivePart.Start ? range with { Start = value } : range with { End = value };

    // Equal dates retain the clock assigned to each endpoint.
    private static DateViewerRange Ordered(DateViewerRange range) =>
        range.End?.Date < range.Start?.Date ? new DateViewerRange(range.End, range.Start) : range;
}
