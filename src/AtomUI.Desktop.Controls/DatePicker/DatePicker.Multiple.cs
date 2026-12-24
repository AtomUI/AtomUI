using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Avalonia.Data;
using Avalonia.Input;
using Avalonia.Interactivity;

namespace AtomUI.Desktop.Controls;

internal sealed record DayTag(DateTime Day, string Label, object Content);

public partial class DatePicker
{
    /// <summary>
    /// Identifies the <see cref="IsMultipleEnabled" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsMultipleEnabledProperty =
        AvaloniaProperty.Register<DatePicker, bool>(nameof(IsMultipleEnabled));

    /// <summary>
    /// Identifies the <see cref="DateTagTemplate" /> property.
    /// </summary>
    public static readonly StyledProperty<IDataTemplate?> DateTagTemplateProperty =
        AvaloniaProperty.Register<DatePicker, IDataTemplate?>(nameof(DateTagTemplate));

    /// <summary>
    /// Identifies the <see cref="SelectedDates" /> property.
    /// </summary>
    public static readonly StyledProperty<IReadOnlyList<DateTime>> SelectedDatesProperty =
        AvaloniaProperty.Register<DatePicker, IReadOnlyList<DateTime>>(nameof(SelectedDates),
            Array.Empty<DateTime>(), defaultBindingMode: BindingMode.TwoWay,
            coerce: static (_, days) => NormalizeDates(days), enableDataValidation: true);

    /// <summary>
    /// Gets or sets whether to select multiple days in date mode without a time picker.
    /// </summary>
    public bool IsMultipleEnabled
    {
        get => GetValue(IsMultipleEnabledProperty);
        set => SetValue(IsMultipleEnabledProperty, value);
    }

    /// <summary>
    /// Gets or sets the content template for each selected day. Its data context is a DateTime.
    /// </summary>
    public IDataTemplate? DateTagTemplate
    {
        get => GetValue(DateTagTemplateProperty);
        set => SetValue(DateTagTemplateProperty, value);
    }

    /// <summary>
    /// Gets or replaces the confirmed days in selection order. Times and duplicate days are discarded.
    /// Assign a new collection to replace the selection.
    /// </summary>
    public IReadOnlyList<DateTime> SelectedDates
    {
        get => GetValue(SelectedDatesProperty);
        set => SetValue(SelectedDatesProperty, value);
    }

    internal static readonly DirectProperty<DatePicker, IReadOnlyList<DayTag>> DayTagsProperty =
        AvaloniaProperty.RegisterDirect<DatePicker, IReadOnlyList<DayTag>>(nameof(DayTags), picker => picker.DayTags);

    private IReadOnlyList<DayTag> _dayTags = [];
    private IReadOnlyList<DateTime>? _renderedDays;

    internal IReadOnlyList<DayTag> DayTags
    {
        get => _dayTags;
        private set => SetAndRaise(DayTagsProperty, ref _dayTags, value);
    }

    internal bool IsSelectingDays => IsMultipleEnabled && PickerMode == DatePickerMode.Date && !IsShowTime;

    private bool WasSelectingDays(AvaloniaPropertyChangedEventArgs change)
    {
        var multiple = change.Property == IsMultipleEnabledProperty ? change.GetOldValue<bool>() : IsMultipleEnabled;
        var mode = change.Property == PickerModeProperty ? change.GetOldValue<DatePickerMode>() : PickerMode;
        var timed = change.Property == IsShowTimeProperty ? change.GetOldValue<bool>() : IsShowTime;
        return multiple && mode == DatePickerMode.Date && !timed;
    }

    private static IReadOnlyList<DateTime> NormalizeDates(IReadOnlyList<DateTime>? days)
    {
        if (days is null || days.Count == 0)
        {
            return Array.Empty<DateTime>();
        }
        return Array.AsReadOnly(days.Select(day => day.Date).Distinct().ToArray());
    }

    private void ShowDayTags()
    {
        var days = Presenter?.Session?.Days ?? SelectedDates;
        PseudoClasses.Set(":has-days", days.Count > 0);
        ConfigureIsClearButtonVisible();
        // Both normalized selections and edit sessions replace the list on mutation. Moving the
        // calendar preview changes neither the list nor its formatted labels.
        if (ReferenceEquals(days, _renderedDays))
        {
            return;
        }

        var tags = new DayTag[days.Count];
        for (var i = 0; i < days.Count; i++)
        {
            var label = FormatDateTime(days[i]);
            tags[i] = new DayTag(days[i], label, DateTagTemplate is null ? label : days[i]);
        }
        _renderedDays = days;
        if (!DayTags.SequenceEqual(tags))
        {
            DayTags = tags;
        }
    }

    private void ReplaceDays(IReadOnlyList<DateTime> days)
    {
        Presenter?.End();
        if (!SelectedDates.SequenceEqual(days))
        {
            SetCurrentValue(SelectedDatesProperty, days);
        }
        ShowSelection();
        ClosePicker();
        if (IsPickerOpen && Presenter is { } presenter)
        {
            BeginEdit(presenter);
        }
    }

    private void RemoveDay(DateTime day)
    {
        if (Presenter is { Session: { Days: not null } session } presenter)
        {
            session.RemoveDay(day);
            presenter.Refresh();
        }
        else
        {
            SetCurrentValue(SelectedDatesProperty, SelectedDates.Where(value => value != day).ToArray());
        }
    }

    private void HandleDayTagClick(RoutedEventArgs e)
    {
        if (IsSelectingDays && !IsReadOnly && IsEffectivelyEnabled &&
            e.Source is Avalonia.Controls.Button { Name: "PART_RemoveDate", DataContext: DayTag tag } button)
        {
            var restoreFocus = button.IsFocused;
            RemoveDay(tag.Day);
            if (restoreFocus)
            {
                InputBox?.Focus(NavigationMethod.Tab);
            }
            e.Handled = true;
        }
    }

    private void HandleDayTagKeyDown(KeyEventArgs e)
    {
        if (!e.Handled && e.Key == Key.Back && e.KeyModifiers == KeyModifiers.None &&
            IsSelectingDays && IsPickerInputElement(e.Source) && !IsReadOnly && IsEffectivelyEnabled &&
            DayTags.Count > 0)
        {
            RemoveDay(DayTags[^1].Day);
            e.Handled = true;
        }
    }
}
