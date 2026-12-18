using AtomUI.Desktop.Controls.Primitives;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// A draft lasts for one opening. A range only crosses the binding boundary when both
/// endpoints are valid. Preview and the initial cursor never mark the draft as edited.
/// </summary>
internal sealed class TimePickerEditSession
{
    private struct Endpoint
    {
        internal TimeOnly? Value;
        internal string? Text;
        internal bool Confirmed;
        internal bool Edited;
    }

    private Endpoint _start;
    private Endpoint _end;
    private TimePickerRules _rules;
    private TimeOnly? _anchor;
    private TimePickerFormattingHelper _format;
    private ref Endpoint Active => ref (Part == RangeEndpoint.End ? ref _end : ref _start);
    private Endpoint Other => Part == RangeEndpoint.End ? _start : _end;
    private bool IsRange => Part != RangeEndpoint.None;

    internal RangeEndpoint Part { get; private set; }
    internal TimeOnly? Preview { get; set; }
    internal string? InputText => Active.Text;
    internal TimeOnly? Start => _start.Value;
    internal TimeRange? Range => _start.Value is { } start && _end.Value is { } end ? new(start, end) : null;

    internal TimePickerRules Rules => IsRange && Other.Edited && Other.Value is { } other
        ? _rules.ForEndpoint(Part, other)
        : _rules;

    internal TimeViewState View
    {
        get
        {
            var rules = Rules;
            var seed = Active.Value ?? _anchor ?? TimeOnly.MinValue;
            var cursor = rules.Nearest(seed);
            return new TimeViewState(rules, cursor ?? rules.Floor(seed),
                cursor.HasValue && (Active.Value is null || Active.Value == cursor));
        }
    }

    private TimeOnly? Candidate => Active.Value ?? (InputText is null ? Rules.Nearest(_anchor ?? TimeOnly.MinValue) : null);
    internal bool CanConfirm => Candidate is { } value && Rules.CanCommit(value);
    internal bool HasInputError => InputText is { Length: > 0 } && !CanConfirm;

    internal TimeOnly? Now
    {
        get
        {
            var rules = Rules;
            var value = rules.Floor(TimeOnly.FromDateTime(DateTime.Now));
            return rules.Contains(value) ? value : null;
        }
    }

    internal bool CanCommitOnClose
    {
        get
        {
            if (!IsRange)
            {
                return _start.Edited && (_start.Text == string.Empty || Start is { } value && _rules.CanCommit(value));
            }
            return (_start.Edited || _end.Edited) && IsComplete;
        }
    }

    private bool IsComplete => Range is { } range && _rules.CanCommit(range);

    internal TimePickerEditSession(TimePickerFormattingHelper format, TimePickerRules rules,
        TimeOnly? anchor, TimeOnly? start, TimeOnly? end, RangeEndpoint part)
    {
        _start.Value = start;
        _end.Value = end;
        Part = part;
        _format = format;
        Configure(format, rules, anchor);
    }

    internal void Configure(TimePickerFormattingHelper format, TimePickerRules rules, TimeOnly? anchor)
    {
        _format = format;
        _rules = rules;
        _anchor = anchor;
        Preview = null;
        Reparse(ref _start);
        Reparse(ref _end);
    }

    internal void Activate(RangeEndpoint part)
    {
        Part = part;
        Preview = null;
    }

    internal string Display(RangeEndpoint part)
    {
        if (part == Part && Preview is { } preview)
        {
            return _format.Display(preview);
        }
        var field = part == RangeEndpoint.End ? _end : _start;
        return field.Text ?? _format.Display(field.Value);
    }

    internal void Type(string text)
    {
        Preview = null;
        Active.Text = text;
        Active.Edited = true;
        Active.Confirmed = false;
        Reparse(ref Active);
    }

    internal void Choose(TimeOnly value)
    {
        if (Rules.Contains(value))
        {
            Preview = null;
            Active = new Endpoint { Value = value, Edited = true };
        }
    }

    internal bool Confirm()
    {
        if (Candidate is not { } value || !Rules.CanCommit(value))
        {
            return false;
        }

        Active = new Endpoint { Value = value, Confirmed = true, Edited = true };
        Preview = null;
        if (!IsRange || (Other.Confirmed && IsComplete))
        {
            return true;
        }
        Activate(Part == RangeEndpoint.End ? RangeEndpoint.Start : RangeEndpoint.End);
        return false;
    }

    private void Reparse(ref Endpoint field)
    {
        if (field.Text is { } text)
        {
            field.Value = _format.TryParse(text, out var parsed) ? parsed : null;
        }
    }
}
