using AtomUI.Desktop.Controls.Primitives;
using AtomUI.Desktop.Controls.Localization;
using AtomUI.Localization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Data;
using Avalonia.Input;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// The unit of the value that a date picker lets the user select.
/// </summary>
public enum DatePickerMode
{
    /// <summary>
    /// Selects a day. This is the only mode in which the time selection and the Now and Today buttons appear.
    /// </summary>
    Date,
    /// <summary>
    /// Selects a week.
    /// </summary>
    Week,
    /// <summary>
    /// Selects a month.
    /// </summary>
    Month,
    /// <summary>
    /// Selects a quarter of a year.
    /// </summary>
    Quarter,
    /// <summary>
    /// Selects a year.
    /// </summary>
    Year
}

/// <summary>
/// Picks a date and optional time in a calendar or by formatted input. In multiple mode the calendar
/// edits a collection of days until the user confirms.
/// </summary>
public partial class DatePicker : InfoPickerInput
{
    #region 公共属性定义

    /// <summary>
    /// Identifies the <see cref="SelectedDateTime" /> property.
    /// </summary>
    public static readonly StyledProperty<DateTime?> SelectedDateTimeProperty =
        AvaloniaProperty.Register<DatePicker, DateTime?>(nameof(SelectedDateTime),
            defaultBindingMode: BindingMode.TwoWay,
            enableDataValidation: true);

    /// <summary>
    /// Identifies the <see cref="DefaultDateTime" /> property.
    /// </summary>
    public static readonly StyledProperty<DateTime?> DefaultDateTimeProperty =
        AvaloniaProperty.Register<DatePicker, DateTime?>(nameof(DefaultDateTime));

    /// <summary>
    /// Identifies the <see cref="PickerDisplayDate" /> property.
    /// </summary>
    public static readonly StyledProperty<DateTime?> PickerDisplayDateProperty =
        AvaloniaProperty.Register<DatePicker, DateTime?>(nameof(PickerDisplayDate));

    /// <summary>
    /// Identifies the <see cref="MinDate" /> property.
    /// </summary>
    public static readonly StyledProperty<DateTime?> MinDateProperty =
        AvaloniaProperty.Register<DatePicker, DateTime?>(nameof(MinDate));

    /// <summary>
    /// Identifies the <see cref="MaxDate" /> property.
    /// </summary>
    public static readonly StyledProperty<DateTime?> MaxDateProperty =
        AvaloniaProperty.Register<DatePicker, DateTime?>(nameof(MaxDate));

    /// <summary>
    /// Identifies the <see cref="Format" /> property.
    /// </summary>
    public static readonly StyledProperty<string?> FormatProperty =
        AvaloniaProperty.Register<DatePicker, string?>(nameof(Format));

    /// <summary>
    /// Identifies the <see cref="PickerMode" /> property.
    /// </summary>
    public static readonly StyledProperty<DatePickerMode> PickerModeProperty =
        AvaloniaProperty.Register<DatePicker, DatePickerMode>(nameof(PickerMode));

    /// <summary>
    /// Identifies the <see cref="IsShowTime" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsShowTimeProperty =
        AvaloniaProperty.Register<DatePicker, bool>(nameof(IsShowTime), false);

    /// <summary>
    /// Identifies the <see cref="IsNeedConfirm" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsNeedConfirmProperty =
        AvaloniaProperty.Register<DatePicker, bool>(nameof(IsNeedConfirm));

    /// <summary>
    /// Identifies the <see cref="IsShowNow" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsShowNowProperty =
        AvaloniaProperty.Register<DatePicker, bool>(nameof(IsShowNow), true);

    /// <summary>
    /// Identifies the <see cref="ClockIdentifier" /> property.
    /// </summary>
    public static readonly StyledProperty<ClockIdentifierType> ClockIdentifierProperty =
        TimePicker.ClockIdentifierProperty.AddOwner<DatePicker>();

    /// <summary>
    /// Gets or sets the selected date and time, or <see langword="null" /> when no value is selected. The input
    /// shows the value in the format resolved from <see cref="Format" />. With <see langword="null" /> the input is
    /// empty and the clear button is hidden. Bindings to this property are two-way by default.
    /// </summary>
    public DateTime? SelectedDateTime
    {
        get => GetValue(SelectedDateTimeProperty);
        set => SetValue(SelectedDateTimeProperty, value);
    }

    /// <summary>
    /// Gets or sets the date and time that <see cref="Reset" /> restores. It is also assigned to
    /// <see cref="SelectedDateTime" /> once on initialization when no value or binding was supplied.
    /// <see cref="Clear" /> does not apply it.
    /// </summary>
    public DateTime? DefaultDateTime
    {
        get => GetValue(DefaultDateTimeProperty);
        set => SetValue(DefaultDateTimeProperty, value);
    }

    /// <summary>
    /// Gets or sets the date the calendar panel is positioned on when the popup opens.
    /// </summary>
    public DateTime? PickerDisplayDate
    {
        get => GetValue(PickerDisplayDateProperty);
        set => SetValue(PickerDisplayDateProperty, value);
    }

    /// <summary>
    /// Gets or sets the earliest selectable date; the boundary date itself can be selected. The bound is normalized
    /// to the unit of the <see cref="PickerMode" />. <see langword="null" /> leaves the range open on this side, and
    /// a value later than <see cref="MaxDate" /> narrows the range to this single date.
    /// </summary>
    public DateTime? MinDate
    {
        get => GetValue(MinDateProperty);
        set => SetValue(MinDateProperty, value);
    }

    /// <summary>
    /// Gets or sets the latest selectable date; the boundary date itself can be selected. The bound is normalized
    /// to the unit of the <see cref="PickerMode" />. <see langword="null" /> leaves the range open on this side, and
    /// an earlier <see cref="MinDate" /> narrows the range to that date.
    /// </summary>
    public DateTime? MaxDate
    {
        get => GetValue(MaxDateProperty);
        set => SetValue(MaxDateProperty, value);
    }

    /// <summary>
    /// Gets or sets the .NET date and time format string used to show the selected value in the input and to parse
    /// typed text, which must match the displayed format in full. <see langword="null" /> selects a built-in format
    /// for the <see cref="PickerMode" />. In <see cref="DatePickerMode.Date" /> mode it is <c>yyyy-MM-dd</c>, plus
    /// the time when <see cref="IsShowTime" /> is <see langword="true" />. A string that is not
    /// <see langword="null" /> is used as is.
    /// </summary>
    public string? Format
    {
        get => GetValue(FormatProperty);
        set => SetValue(FormatProperty, value);
    }

    /// <summary>
    /// Gets or sets the unit of the selectable value: a day, a week, a month, a quarter or a year. The mode selects
    /// the panel layout and, when <see cref="Format" /> is <see langword="null" />, the format of the input text.
    /// </summary>
    public DatePickerMode PickerMode
    {
        get => GetValue(PickerModeProperty);
        set => SetValue(PickerModeProperty, value);
    }

    /// <summary>
    /// Gets or sets whether the user also selects a time. The time selection is shown only in
    /// <see cref="DatePickerMode.Date" /> mode, and the default input format then includes the time.
    /// </summary>
    public bool IsShowTime
    {
        get => GetValue(IsShowTimeProperty);
        set => SetValue(IsShowTimeProperty, value);
    }

    /// <summary>
    /// Gets or sets whether a date picked in the panel becomes the value only after the user presses the confirm
    /// button, which the popup shows only in this case. With <see langword="false" />, a picked date is committed
    /// at once.
    /// </summary>
    public bool IsNeedConfirm
    {
        get => GetValue(IsNeedConfirmProperty);
        set => SetValue(IsNeedConfirmProperty, value);
    }

    /// <summary>
    /// Gets or sets whether the popup shows the Today button, or the Now button when the time selection is visible.
    /// The button appears only in <see cref="DatePickerMode.Date" /> mode.
    /// </summary>
    public bool IsShowNow
    {
        get => GetValue(IsShowNowProperty);
        set => SetValue(IsShowNowProperty, value);
    }

    /// <summary>
    /// Gets or sets whether the time uses a 12-hour or a 24-hour clock. It selects the default time format and the
    /// AM/PM designators, so it has an effect only when the input text shows a time.
    /// </summary>
    public ClockIdentifierType ClockIdentifier
    {
        get => GetValue(ClockIdentifierProperty);
        set => SetValue(ClockIdentifierProperty, value);
    }

    #endregion

    #region 内部属性定义

    internal static readonly DirectProperty<DatePicker, string?> AmTextProperty =
        AvaloniaProperty.RegisterDirect<DatePicker, string?>(nameof(AmText),
            o => o.AmText,
            (o, v) => o.AmText = v);

    internal static readonly DirectProperty<DatePicker, string?> PmTextProperty =
        AvaloniaProperty.RegisterDirect<DatePicker, string?>(nameof(PmText),
            o => o.PmText,
            (o, v) => o.PmText = v);

    private string? _amText;

    internal string? AmText
    {
        get => _amText;
        set => SetAndRaise(AmTextProperty, ref _amText, value);
    }

    private string? _pmText;

    internal string? PmText
    {
        get => _pmText;
        set => SetAndRaise(PmTextProperty, ref _pmText, value);
    }

    #endregion

    private DatePickerPresenter? Presenter => PickerPresenter as DatePickerPresenter;
    private ILanguageManager? _languageManager;

    static DatePicker()
    {
        SelectedDateTimeProperty.Changed.AddClassHandler<DatePicker>((picker, args) =>
        {
            if (!picker.IsSelectingDays)
            {
                picker.NotifyFormValueChanged(args.NewValue);
            }
        });
        SelectedDatesProperty.Changed.AddClassHandler<DatePicker>((picker, args) =>
        {
            if (picker.IsSelectingDays)
            {
                picker.NotifyFormValueChanged(args.NewValue);
            }
        });
        Avalonia.Controls.Button.ClickEvent.AddClassHandler<DatePicker>((picker, args) =>
            picker.HandleDayTagClick(args));
        KeyDownEvent.AddClassHandler<DatePicker>((picker, args) =>
            picker.HandleDayTagKeyDown(args), Avalonia.Interactivity.RoutingStrategies.Tunnel);
    }

    /// <summary>
    /// Clears the selection and the current edit without reapplying the default.
    /// </summary>
    public override void Clear()
    {
        if (IsSelectingDays)
        {
            ReplaceDays([]);
        }
        else
        {
            ReplaceSelection(null);
        }
        base.Clear();
    }

    /// <summary>
    /// Discards the current edit and restores <see cref="DefaultDateTime" />.
    /// </summary>
    public void Reset()
    {
        if (IsSelectingDays)
        {
            ReplaceDays(DefaultDateTime is { } value ? [value.Date] : []);
        }
        else
        {
            ReplaceSelection(DefaultDateTime);
        }
    }

    /// <summary>
    /// Formats a date and time with the format resolved from <see cref="Format" />.
    /// </summary>
    /// <param name="dateTime">
    /// The value to format.
    /// </param>
    /// <returns>
    /// The formatted text, or an empty string when <paramref name="dateTime" /> is <see langword="null" />.
    /// </returns>
    protected string FormatDateTime(DateTime? dateTime)
    {
        if (dateTime is null)
        {
            return string.Empty;
        }

        var formatInfo = DatePickerFormattingHelper.CreateFormatInfo(ClockIdentifier, AmText, PmText);
        return DatePickerFormattingHelper.FormatDateTime(dateTime.Value, Format, PickerMode, IsShowTime, ClockIdentifier, formatInfo);
    }

    /// <inheritdoc />
    protected override void OnInitialized()
    {
        base.OnInitialized();
        if (IsSelectingDays && !IsSet(SelectedDatesProperty) && DefaultDateTime is { } day)
        {
            SetCurrentValue(SelectedDatesProperty, new[] { day.Date });
        }
        else if (!IsSet(SelectedDateTimeProperty) && DefaultDateTime is { } initial)
        {
            SetCurrentValue(SelectedDateTimeProperty, initial);
        }
    }

    /// <inheritdoc />
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        _languageManager = Application.Current is { } app ? global::AtomUI.ApplicationExtensions.GetLanguageManager(app) : null;
        if (_languageManager is not null)
        {
            _languageManager.LanguageChanged += OnLanguageChanged;
        }
        _renderedDays = null;
        ShowSelection();
    }

    /// <inheritdoc />
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        if (_languageManager is not null)
        {
            _languageManager.LanguageChanged -= OnLanguageChanged;
            _languageManager = null;
        }
        base.OnDetachedFromVisualTree(e);
    }

    /// <inheritdoc />
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        ShowSelection();
        UpdateInputWidth();
    }

    /// <inheritdoc />
    protected sealed override Control CreatePickerPresenter() => new DatePickerPresenter();

    /// <inheritdoc />
    protected override void OnPickerOpening()
    {
        base.OnPickerOpening();
        if (Presenter is { } presenter)
        {
            presenter.DisplayChanged += HandleDisplayChanged;
            presenter.Confirmed += HandleConfirmed;
            presenter.Dismissed += HandleDismissed;
            BeginEdit(presenter);
        }
    }

    /// <inheritdoc />
    protected override void OnPickerClosing()
    {
        if (Presenter is { } presenter)
        {
            presenter.DisplayChanged -= HandleDisplayChanged;
            presenter.Confirmed -= HandleConfirmed;
            presenter.Dismissed -= HandleDismissed;
            var edit = presenter.End();
            if (edit is not null && !IsLifecycleClosing && !IsCancelingEdit && !IsReadOnly && IsEffectivelyEnabled)
            {
                if (edit.InputText is not null && edit.IsConfirmable && !edit.IsConfirmationRequired)
                {
                    SetCurrentValue(SelectedDateTimeProperty, edit.Candidate);
                }
            }
        }
        ShowSelection();
        base.OnPickerClosing();
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        var property = change.Property;
        if (property == IsMultipleEnabledProperty || property == PickerModeProperty || property == IsShowTimeProperty)
        {
            PseudoClasses.Set(":multiple", IsSelectingDays);
            if (!IsSelectingDays)
            {
                PseudoClasses.Set(":has-days", false);
                _renderedDays = null;
                DayTags = [];
            }
            if (IsInitialized && WasSelectingDays(change) != IsSelectingDays)
            {
                NotifyFormValueChanged(NotifyGetFormValue());
            }
        }
        if (property == (IsSelectingDays ? SelectedDatesProperty : (AvaloniaProperty)SelectedDateTimeProperty) ||
            property == IsMultipleEnabledProperty)
        {
            if (Presenter is { Session: not null } presenter)
            {
                BeginEdit(presenter);
            }
            else
            {
                ShowSelection();
            }
            return;
        }

        var formatChanged = DatePickerFormattingHelper.AffectsFormat(property) || property == DateTagTemplateProperty;
        if (formatChanged)
        {
            _renderedDays = null;
        }
        if (formatChanged || DatePickerFormattingHelper.AffectsWidth(property))
        {
            UpdateInputWidth();
        }
        if (Presenter is { Session: not null } editor &&
            (property == PickerModeProperty || property == IsShowTimeProperty || property == PickerDisplayDateProperty))
        {
            BeginEdit(editor);
        }
        else if (formatChanged || property == PickerModeProperty || property == IsShowTimeProperty ||
                 property == MinDateProperty || property == MaxDateProperty ||
                 property == IsNeedConfirmProperty || property == IsShowNowProperty || property == IsMotionEnabledProperty ||
                 property == IsReadOnlyProperty || property == IsEffectivelyEnabledProperty)
        {
            RefreshEdit();
        }
    }

    /// <inheritdoc />
    protected override bool HasValueToClear() =>
        IsSelectingDays ? SelectedDates.Count > 0 : SelectedDateTime.HasValue;

    /// <inheritdoc />
    private protected override bool HasPendingInputText => Presenter?.Session?.InputText is not null;

    /// <inheritdoc />
    private protected override void OnInputTextChanged(TextBox input, string text)
    {
        if (IsSelectingDays || string.Equals(text, Text ?? string.Empty, StringComparison.Ordinal))
        {
            return;
        }

        base.OnInputTextChanged(input, text);
        Presenter?.Input(text, Parse(text));
    }

    /// <inheritdoc />
    private protected override bool NotifyNavigationKey(Key key, KeyModifiers modifiers) =>
        modifiers == KeyModifiers.None && Presenter?.NavigateByKey(key) == true;

    /// <inheritdoc />
    private protected override void NotifyInputSubmit()
    {
        if (Presenter?.Session?.InputText is { } text && string.IsNullOrWhiteSpace(text))
        {
            Clear();
            return;
        }
        if (Presenter?.Session is { IsInputValid: false } || Presenter?.ActivateKeyboardFocus() == true)
        {
            return;
        }
        if (Presenter?.Submit() != true)
        {
            ClosePicker();
        }
    }

    /// <inheritdoc />
    private protected override void NotifyEditCanceled()
    {
        if (IsPopupPinnedOpen && Presenter is { } presenter)
        {
            BeginEdit(presenter);
        }
    }

    #region 实现 IFormItemAware 接口

    /// <inheritdoc />
    protected override void NotifySetFormValue(object? value)
    {
        if (IsSelectingDays)
        {
            SetCurrentValue(SelectedDatesProperty, (value as IEnumerable<DateTime>)?.ToArray() ?? []);
        }
        else
        {
            SetCurrentValue(SelectedDateTimeProperty, value as DateTime?);
        }
    }

    /// <inheritdoc />
    protected override object? NotifyGetFormValue() => IsSelectingDays ? SelectedDates : SelectedDateTime;

    /// <inheritdoc />
    protected override void NotifyClearFormValue() => Clear();

    #endregion

    private void BeginEdit(DatePickerPresenter presenter)
    {
        DateTime? anchor = IsSelectingDays ? null : SelectedDateTime;
        if (IsSelectingDays && SelectedDates.Count > 0)
        {
            anchor = SelectedDates[^1];
        }
        presenter.Begin(this, new DateTimeRange(anchor, null));
    }

    private void ReplaceSelection(DateTime? value)
    {
        Presenter?.End();
        SetCurrentValue(SelectedDateTimeProperty, value);
        ShowSelection();
        ClosePicker();
        if (IsPickerOpen && Presenter is { } presenter)
        {
            BeginEdit(presenter);
        }
    }

    private void HandleConfirmed(object? sender, EventArgs e)
    {
        if (Presenter?.Session is { } edit && !IsReadOnly && IsEffectivelyEnabled)
        {
            if (edit.Days is { } days)
            {
                ReplaceDays(days);
            }
            else
            {
                ReplaceSelection(edit.Committed.Start);
            }
        }
    }

    private void HandleDismissed(object? sender, EventArgs e)
    {
        var input = InputBox;
        CancelEdit();
        if (!IsPickerOpen)
        {
            input?.Focus(NavigationMethod.Tab);
        }
    }

    private void HandleDisplayChanged(object? sender, EventArgs e) => ShowSelection();

    private void ShowSelection()
    {
        var edit = Presenter?.Session;
        UpdateInputValidation(edit is { InputText.Length: > 0, IsInputValid: false },
            static () => Application.Current?.GetLocalizer()?.Get(DatePickerLangResourceKind.InvalidDate));
        IsChoosing = !IsSelectingDays && edit?.Preview is not null;
        SetPreviewing(!IsSelectingDays && edit?.IsPreviewing == true);
        UpdatePseudoClasses();
        if (IsSelectingDays)
        {
            ShowDayTags();
            Text = string.Empty;
            return;
        }
        Text = edit?.Preview is { } preview
            ? FormatDateTime(preview)
            : edit?.InputText ?? FormatDateTime(edit?.Candidate ?? SelectedDateTime);
    }

    private void OnLanguageChanged(object? sender, LanguageChangedEventArgs e)
    {
        _renderedDays = null;
        UpdateInputWidth();
        RefreshEdit();
    }

    private void RefreshEdit()
    {
        if (Presenter is { Session: { } edit } presenter)
        {
            presenter.Configure(this);
            if (edit.InputText is { } text)
            {
                presenter.Input(text, Parse(text));
            }
            presenter.Refresh();
        }
        else
        {
            ShowSelection();
        }
    }

    private DateTime? Parse(string text)
    {
        var formatInfo = DatePickerFormattingHelper.CreateFormatInfo(ClockIdentifier, AmText, PmText);
        return DatePickerFormattingHelper.TryParseDateTime(text, Format, PickerMode, IsShowTime, ClockIdentifier,
            formatInfo, out var value) ? value : null;
    }

    private void UpdateInputWidth()
    {
        var formatInfo = DatePickerFormattingHelper.CreateFormatInfo(ClockIdentifier, AmText, PmText);
        PreferredInputWidth = DatePickerFormattingHelper.Measure(this, formatInfo);
    }
}
