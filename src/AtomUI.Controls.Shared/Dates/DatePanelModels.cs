using System.Globalization;
using AtomUI.Controls;

namespace AtomUI.Desktop.Controls.Internal.DateViewer;

/// <summary>
/// The end of a date range that is currently active: <c>Start</c> or <c>End</c>. Used by the date viewer and by
/// the date picker presenters and edit session of AtomUI.Desktop.Controls.
/// </summary>
internal enum DateRangeActivePart { Start, End }
internal enum DateWeekNumbering { Culture, Iso }
internal enum DatePanelConstraintMode { Unit, Picker, Calendar }

/// <summary>
/// Effective rendering inputs. This is a projection, not a writable selection owner.
/// </summary>
internal sealed record DatePanelInput
{
    public DateTime DisplayDate { get; init; } = DateTime.Today;
    public DateTime Today { get; init; } = DateTime.Today;
    public DateViewerPanelKind PanelKind { get; init; }
    public DateViewerSelectionUnit SelectionUnit { get; init; }
    public CultureInfo Culture { get; init; } = CultureInfo.CurrentCulture;
    public DayOfWeek? FirstDayOfWeek { get; init; }
    public bool IsWeekNumberColumnVisible { get; init; }
    public int DateColumnCount => IsWeekNumberColumnVisible ? 8 : 7;
    public bool AbbreviatedWeekdays { get; init; }
    public string? DateNumberFormat { get; init; }
    public int PanelCount { get; init; } = 1;
    public bool IsRangeSelection { get; init; }
    public bool IsSelectionRequired { get; init; }
    public bool AllowWeekActivation { get; init; }
    public IReadOnlySet<DateTime>? SelectedDays { get; init; }
    public DateTime? SelectedDate { get; init; }
    public DateTime? HoveredValue { get; init; }
    public DateTime? FocusedValue { get; init; }
    public DateTime? MinDate { get; init; }
    public DateTime? MaxDate { get; init; }
    public DateTimeRange? Range { get; init; }
    public DateRangeActivePart ActiveRangePart { get; init; }
    public DateWeekNumbering WeekNumbering { get; init; }
    public DatePanelConstraintMode ConstraintMode { get; init; }
    public Func<DateTime, bool>? DisabledDate { get; init; }
}

/// <summary>
/// The display state of one cell of a date panel grid: its value, cell kind and period, the text to show, its
/// row and column, and its view, today, selection, hover and range flags. It is a projection built by the date
/// panel algorithms for <c>DatePanelSession</c>, which hands it to its content factory and to the calendar
/// presentation adapters of AtomUI.Desktop.Controls; it does not own the selection.
/// </summary>
internal sealed record DateViewerCellModel(
    DateTime? Value,
    DateViewerCellType Kind,
    DateUnitRange? Period,
    string DisplayText,
    int Row,
    int Column,
    bool IsInView,
    DateCellState State,
    DateCellState Preview)
{
    public bool IsToday => (State & DateCellState.Today) != 0;
    public bool IsDisabled => (State & DateCellState.Disabled) != 0;
    public bool IsSelected => (State & DateCellState.Selected) != 0;
    public bool IsHovered => (State & DateCellState.Hovered) != 0;
    public bool IsFocusable => Value.HasValue && !IsDisabled && Kind != DateViewerCellType.Week;
    public bool IsFocused => (State & DateCellState.Focused) != 0;
    public bool IsVisualEndpoint => IsSelected || IsRangePreviewStart || IsRangePreviewEnd;
    public bool IsRangeStart => (State & DateCellState.RangeStart) != 0;
    public bool IsRangeEnd => (State & DateCellState.RangeEnd) != 0;
    public bool IsRangeMiddle => (State & DateCellState.RangeMiddle) != 0;
    public bool IsRangePreview => (Preview & DateCellState.Preview) != 0;
    public bool IsRangePreviewStart => (Preview & DateCellState.RangeStart) != 0;
    public bool IsRangePreviewEnd => (Preview & DateCellState.RangeEnd) != 0;
    public bool IsRangePreviewMiddle => (Preview & DateCellState.RangeMiddle) != 0;
    private bool IsRowStart => (State & DateCellState.RowStart) != 0;
    private bool IsRowEnd => (State & DateCellState.RowEnd) != 0;
    public bool IsWeekSelectionStart => (State & DateCellState.WeekSelection) != 0 && IsRowStart;
    public bool IsWeekSelectionMiddle => (State & DateCellState.WeekSelection) != 0 && !IsRowStart && !IsRowEnd;
    public bool IsWeekSelectionEnd => (State & DateCellState.WeekSelection) != 0 && IsRowEnd;
}

/// <summary>
/// One panel of a date viewer as built for rendering: the anchor date, the panel kind, the number of rows and
/// columns and the cell models, with optional column headers. <c>DatePanelSession</c> exposes the panels of
/// the current layout as these models for the date viewer and calendar code of AtomUI.Desktop.Controls.
/// </summary>
internal sealed record DatePanelModel(
    DateTime Anchor,
    DateViewerPanelKind Kind,
    int Rows,
    int Columns,
    IReadOnlyList<DateViewerCellModel> Cells)
{
    public IReadOnlyList<string> ColumnHeaders { get; init; } = Array.Empty<string>();
}
