using AtomUI.Desktop.Controls.Primitives;
using AtomUI.Desktop.Controls.Internal.DateViewer;
using AtomUI.Desktop.Controls.Localization;
using AtomUI.Localization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Data;
using Avalonia.Input;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// Two-part input for choosing a range of dates, or of dates with a time, in a calendar popup. Each endpoint is
/// shown in its own input box and can also be typed. The endpoints of a range committed from the popup are
/// ordered by date when the edit ends. Each confirmed endpoint updates its own binding.
/// </summary>
public partial class RangeDatePicker : RangeInfoPickerInput
{
    #region 公共属性定义

    /// <summary>
    /// Identifies the <see cref="SelectedRange" /> property.
    /// </summary>
    public static readonly StyledProperty<DateTimeRange?> SelectedRangeProperty =
        AvaloniaProperty.Register<RangeDatePicker, DateTimeRange?>(nameof(SelectedRange),
            defaultBindingMode: BindingMode.TwoWay, enableDataValidation: true,
            coerce: static (_, value) => value is { Start: null, End: null } ? null : value);

    /// <summary>
    /// Identifies the <see cref="DefaultRange" /> property.
    /// </summary>
    public static readonly StyledProperty<DateTimeRange?> DefaultRangeProperty =
        AvaloniaProperty.Register<RangeDatePicker, DateTimeRange?>(nameof(DefaultRange),
            coerce: static (_, value) => value is { Start: null, End: null } ? null : value);

    /// <summary>
    /// Identifies the <see cref="StartDateTime" /> property.
    /// </summary>
    public static readonly StyledProperty<DateTime?> StartDateTimeProperty =
        AvaloniaProperty.Register<RangeDatePicker, DateTime?>(nameof(StartDateTime),
            defaultBindingMode: BindingMode.TwoWay, enableDataValidation: true);

    /// <summary>
    /// Identifies the <see cref="EndDateTime" /> property.
    /// </summary>
    public static readonly StyledProperty<DateTime?> EndDateTimeProperty =
        AvaloniaProperty.Register<RangeDatePicker, DateTime?>(nameof(EndDateTime),
            defaultBindingMode: BindingMode.TwoWay, enableDataValidation: true);

    /// <summary>
    /// Identifies the <see cref="DefaultStartDateTime" /> property.
    /// </summary>
    public static readonly StyledProperty<DateTime?> DefaultStartDateTimeProperty =
        AvaloniaProperty.Register<RangeDatePicker, DateTime?>(nameof(DefaultStartDateTime));

    /// <summary>
    /// Identifies the <see cref="DefaultEndDateTime" /> property.
    /// </summary>
    public static readonly StyledProperty<DateTime?> DefaultEndDateTimeProperty =
        AvaloniaProperty.Register<RangeDatePicker, DateTime?>(nameof(DefaultEndDateTime));

    /// <summary>
    /// Identifies the <see cref="IsNeedConfirm" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsNeedConfirmProperty =
        DatePicker.IsNeedConfirmProperty.AddOwner<RangeDatePicker>();

    /// <summary>
    /// Identifies the <see cref="IsShowNow" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsShowNowProperty =
        DatePicker.IsShowNowProperty.AddOwner<RangeDatePicker>();

    /// <summary>
    /// Identifies the <see cref="IsShowTime" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsShowTimeProperty =
        DatePicker.IsShowTimeProperty.AddOwner<RangeDatePicker>();

    /// <summary>
    /// Identifies the <see cref="ClockIdentifier" /> property.
    /// </summary>
    public static readonly StyledProperty<ClockIdentifierType> ClockIdentifierProperty =
        DatePicker.ClockIdentifierProperty.AddOwner<RangeDatePicker>();

    /// <summary>
    /// Identifies the <see cref="Format" /> property.
    /// </summary>
    public static readonly StyledProperty<string?> FormatProperty =
        DatePicker.FormatProperty.AddOwner<RangeDatePicker>();

    /// <summary>
    /// Identifies the <see cref="PickerMode" /> property.
    /// </summary>
    public static readonly StyledProperty<DatePickerMode> PickerModeProperty =
        DatePicker.PickerModeProperty.AddOwner<RangeDatePicker>();

    /// <summary>
    /// Identifies the <see cref="PickerDisplayDate" /> property.
    /// </summary>
    public static readonly StyledProperty<DateTime?> PickerDisplayDateProperty =
        DatePicker.PickerDisplayDateProperty.AddOwner<RangeDatePicker>();

    /// <summary>
    /// Identifies the <see cref="MinDate" /> property.
    /// </summary>
    public static readonly StyledProperty<DateTime?> MinDateProperty =
        DatePicker.MinDateProperty.AddOwner<RangeDatePicker>();

    /// <summary>
    /// Identifies the <see cref="MaxDate" /> property.
    /// </summary>
    public static readonly StyledProperty<DateTime?> MaxDateProperty =
        DatePicker.MaxDateProperty.AddOwner<RangeDatePicker>();

    /// <summary>
    /// The two-way form value, preserving time components and partial ranges. Empty ranges map to null.
    /// An explicit range takes precedence over individual endpoints at initialization.
    /// </summary>
    public DateTimeRange? SelectedRange
    {
        get => GetValue(SelectedRangeProperty);
        set => SetValue(SelectedRangeProperty, value);
    }

    /// <summary>
    /// Initial and reset values for both endpoints. An explicit range wins over individual defaults at
    /// initialization. Later changes update the defaults without replacing the selection.
    /// </summary>
    public DateTimeRange? DefaultRange
    {
        get => GetValue(DefaultRangeProperty);
        set => SetValue(DefaultRangeProperty, value);
    }

    /// <summary>
    /// Gets or sets the confirmed start date and time. The default is <see langword="null" />.
    /// Bindings are two-way by default and independent of <see cref="EndDateTime" />.
    /// </summary>
    public DateTime? StartDateTime
    {
        get => GetValue(StartDateTimeProperty);
        set => SetValue(StartDateTimeProperty, value);
    }

    /// <summary>
    /// Gets or sets the confirmed end date and time. The default is <see langword="null" />.
    /// Bindings are two-way by default and independent of <see cref="StartDateTime" />.
    /// </summary>
    public DateTime? EndDateTime
    {
        get => GetValue(EndDateTimeProperty);
        set => SetValue(EndDateTimeProperty, value);
    }

    /// <summary>
    /// Gets or sets the start restored by <see cref="Reset()" /> and used on first initialization
    /// when <see cref="StartDateTime" /> is unset. Defaults to <see langword="null" />.
    /// </summary>
    public DateTime? DefaultStartDateTime
    {
        get => GetValue(DefaultStartDateTimeProperty);
        set => SetValue(DefaultStartDateTimeProperty, value);
    }

    /// <summary>
    /// Gets or sets the end restored by <see cref="Reset()" /> and used on first initialization
    /// when <see cref="EndDateTime" /> is unset. Defaults to <see langword="null" />.
    /// </summary>
    public DateTime? DefaultEndDateTime
    {
        get => GetValue(DefaultEndDateTimeProperty);
        set => SetValue(DefaultEndDateTimeProperty, value);
    }

    /// <summary>
    /// Gets or sets whether endpoints picked in the panel become the value only after the user presses the confirm
    /// button. The popup shows that button also when <see cref="IsShowTime" /> is <see langword="true" /> in
    /// <see cref="DatePickerMode.Date" /> mode, and the endpoints then need confirmation regardless of this property.
    /// Each endpoint is written as soon as it is confirmed, and a typed endpoint that is not confirmed is discarded
    /// when the popup closes. Without the confirm button, a picked endpoint is committed at once, and a typed endpoint
    /// that was accepted is kept when the popup closes unless the edit is canceled.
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
    /// Gets or sets whether the user also selects a time for each endpoint. The time selection is shown only in
    /// <see cref="DatePickerMode.Date" /> mode, and the default input format then includes the time.
    /// </summary>
    public bool IsShowTime
    {
        get => GetValue(IsShowTimeProperty);
        set => SetValue(IsShowTimeProperty, value);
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

    /// <summary>
    /// Gets or sets the .NET date and time format string used to show both endpoints in the input boxes and to
    /// parse typed text, which must match the displayed format in full. <see langword="null" /> selects a
    /// built-in format for the <see cref="PickerMode" />. In <see cref="DatePickerMode.Date" /> mode it is
    /// <c>yyyy-MM-dd</c>, plus the time when <see cref="IsShowTime" /> is <see langword="true" />. A string that
    /// is not <see langword="null" /> is used as is.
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
    /// Gets or sets the date the calendar panel is positioned on when the popup opens.
    /// </summary>
    public DateTime? PickerDisplayDate
    {
        get => GetValue(PickerDisplayDateProperty);
        set => SetValue(PickerDisplayDateProperty, value);
    }

    /// <summary>
    /// Gets or sets the earliest selectable date for both endpoints; the boundary date itself can be selected. The
    /// bound is normalized to the unit of the <see cref="PickerMode" />. <see langword="null" /> leaves the
    /// range open on this side, and a value later than <see cref="MaxDate" /> narrows the selectable range to
    /// this single date.
    /// </summary>
    public DateTime? MinDate
    {
        get => GetValue(MinDateProperty);
        set => SetValue(MinDateProperty, value);
    }

    /// <summary>
    /// Gets or sets the latest selectable date for both endpoints; the boundary date itself can be selected. The
    /// bound is normalized to the unit of the <see cref="PickerMode" />. <see langword="null" /> leaves the
    /// range open on this side, and an earlier <see cref="MinDate" /> narrows the selectable range to that date.
    /// </summary>
    public DateTime? MaxDate
    {
        get => GetValue(MaxDateProperty);
        set => SetValue(MaxDateProperty, value);
    }

    #endregion

    #region 内部属性定义

    internal static readonly DirectProperty<RangeDatePicker, string?> AmTextProperty =
        AvaloniaProperty.RegisterDirect<RangeDatePicker, string?>(nameof(AmText),
            o => o.AmText,
            (o, v) => o.AmText = v);

    internal static readonly DirectProperty<RangeDatePicker, string?> PmTextProperty =
        AvaloniaProperty.RegisterDirect<RangeDatePicker, string?>(nameof(PmText),
            o => o.PmText,
            (o, v) => o.PmText = v);

    internal static readonly DirectProperty<RangeDatePicker, double> RangePickerIndicatorOffsetStartProperty =
        AvaloniaProperty.RegisterDirect<RangeDatePicker, double>(nameof(RangePickerIndicatorOffsetStart),
            o => o.RangePickerIndicatorOffsetStart,
            (o, v) => o.RangePickerIndicatorOffsetStart = v);

    internal static readonly DirectProperty<RangeDatePicker, double> RangePickerIndicatorOffsetEndProperty =
        AvaloniaProperty.RegisterDirect<RangeDatePicker, double>(nameof(RangePickerIndicatorOffsetEnd),
            o => o.RangePickerIndicatorOffsetEnd,
            (o, v) => o.RangePickerIndicatorOffsetEnd = v);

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

    private double _rangePickerIndicatorStart;

    internal double RangePickerIndicatorOffsetStart
    {
        get => _rangePickerIndicatorStart;
        set => SetAndRaise(RangePickerIndicatorOffsetStartProperty, ref _rangePickerIndicatorStart, value);
    }

    private double _rangePickerIndicatorEnd;

    internal double RangePickerIndicatorOffsetEnd
    {
        get => _rangePickerIndicatorEnd;
        set => SetAndRaise(RangePickerIndicatorOffsetEndProperty, ref _rangePickerIndicatorEnd, value);
    }

    #endregion

    private RangeDatePickerPresenter? Presenter => PickerPresenter as RangeDatePickerPresenter;
    private ILanguageManager? _languageManager;
    private readonly RangePickerValues<DateTime, DateTimeRange?> _selection;
    private readonly RangePickerValues<DateTime, DateTimeRange?> _defaults;

    /// <summary>
    /// Creates a picker whose selection and reset values are initially empty.
    /// </summary>
    public RangeDatePicker()
    {
        _selection = new(this, StartDateTimeProperty, EndDateTimeProperty, SelectedRangeProperty,
            static range => (range?.Start, range?.End), CreateRange, PublishSelection);
        _defaults = new(this, DefaultStartDateTimeProperty, DefaultEndDateTimeProperty, DefaultRangeProperty,
            static range => (range?.Start, range?.End), CreateRange);
    }

    private static DateTimeRange? CreateRange(DateTime? start, DateTime? end) =>
        start.HasValue || end.HasValue ? new DateTimeRange(start, end) : null;

    /// <summary>
    /// Discards the draft and clears both endpoints without removing their bindings.
    /// </summary>
    public override void Clear() => ReplaceSelection(null, null);

    /// <summary>
    /// Clears only the specified endpoint and discards the draft. A missing parameter or
    /// <see cref="RangeEndpoint.None" /> leaves both the selection and the draft unchanged.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException">
    /// The endpoint is an undefined enumeration value.
    /// </exception>
    public void ClearEndpoint(RangeEndpoint? endpoint) => ReplaceEndpoint(endpoint, null);

    /// <summary>
    /// Discards the draft and restores the current defaults. An unset default clears its endpoint.
    /// </summary>
    public void Reset() => ReplaceSelection(DefaultStartDateTime, DefaultEndDateTime);

    /// <summary>
    /// Restores only the specified endpoint, clearing it if no default is set, and discards the draft.
    /// A missing parameter or <see cref="RangeEndpoint.None" /> leaves the selection and draft unchanged.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException">
    /// The endpoint is an undefined enumeration value.
    /// </exception>
    public void ResetEndpoint(RangeEndpoint? endpoint) =>
        ReplaceEndpoint(endpoint, endpoint == RangeEndpoint.Start ? DefaultStartDateTime : DefaultEndDateTime);

    private void ReplaceEndpoint(RangeEndpoint? endpoint, DateTime? value)
    {
        switch (endpoint)
        {
            case null:
            case RangeEndpoint.None:
                return;
            case RangeEndpoint.Start:
                ReplaceSelection(value, EndDateTime);
                break;
            case RangeEndpoint.End:
                ReplaceSelection(StartDateTime, value);
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(endpoint));
        }
    }

    /// <summary>
    /// Formats an endpoint for its input box with <see cref="Format" />, <see cref="PickerMode" />,
    /// <see cref="IsShowTime" /> and <see cref="ClockIdentifier" />, or returns an empty string when it is
    /// <see langword="null" />.
    /// </summary>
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
        _defaults.Initialize();
        _selection.Initialize(DefaultStartDateTime, DefaultEndDateTime);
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
    protected sealed override Control CreatePickerPresenter() => new RangeDatePickerPresenter();

    /// <inheritdoc />
    protected override void OnPickerOpening()
    {
        base.OnPickerOpening();
        if (ActiveEndpoint == RangeEndpoint.None)
        {
            ActiveEndpoint = StartDateTime.HasValue && !EndDateTime.HasValue
                ? RangeEndpoint.End : RangeEndpoint.Start;
        }
        if (Presenter is { } presenter)
        {
            presenter.DisplayChanged += HandleDisplayChanged;
            presenter.Confirmed += HandleConfirmed;
            presenter.Dismissed += HandleDismissed;
            presenter.PartConfirmed += HandlePartConfirmed;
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
            presenter.PartConfirmed -= HandlePartConfirmed;
            var edit = presenter.End();
            if (edit is not null && !IsCancelingEdit && !IsLifecycleClosing && !IsReadOnly && IsEffectivelyEnabled)
            {
                var range = edit.Finish();
                _selection.Replace(range.Start, range.End);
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
        if (property == SelectedRangeProperty || property == StartDateTimeProperty || property == EndDateTimeProperty)
        {
            _selection.OnPropertyChanged(property);
            return;
        }
        if (property == DefaultRangeProperty || property == DefaultStartDateTimeProperty || property == DefaultEndDateTimeProperty)
        {
            _defaults.OnPropertyChanged(property);
            return;
        }

        var formatChanged = DatePickerFormattingHelper.AffectsFormat(property);
        if (formatChanged || DatePickerFormattingHelper.AffectsWidth(property))
        {
            UpdateInputWidth();
        }
        if (Presenter is { Session: not null } editor &&
            (property == PickerModeProperty || property == IsShowTimeProperty || property == PickerDisplayDateProperty))
        {
            BeginEdit(editor);
        }
        else if (formatChanged || property == MinDateProperty || property == MaxDateProperty ||
                 property == IsNeedConfirmProperty || property == IsShowNowProperty || property == IsMotionEnabledProperty ||
                 property == IsReadOnlyProperty || property == IsEffectivelyEnabledProperty)
        {
            RefreshEdit();
        }
    }

    /// <inheritdoc />
    protected override void OnActiveEndpointChanged(RangeEndpoint endpoint)
    {
        UpdateArrowOffsets(Bounds.Width);
        if (IsPickerOpen && endpoint != RangeEndpoint.None)
        {
            Presenter?.Activate(endpoint == RangeEndpoint.Start
                ? DateRangeActivePart.Start : DateRangeActivePart.End);
        }
    }

    /// <summary>
    /// Keeps the popup arrow aligned with the active editor when the frame or its add-ons resize.
    /// </summary>
    protected override Size ArrangeOverride(Size finalSize)
    {
        var size = base.ArrangeOverride(finalSize);
        UpdateArrowOffsets(finalSize.Width);
        return size;
    }

    /// <inheritdoc />
    protected override bool HasValueToClear() => StartDateTime.HasValue || EndDateTime.HasValue;

    /// <inheritdoc />
    private protected override bool HasPendingInputText => Presenter?.Session?.InputText is not null;

    /// <inheritdoc />
    private protected override void OnInputTextChanged(TextBox input, string text)
    {
        var current = ReferenceEquals(input, SecondaryInputBox) ? SecondaryText : Text;
        if (string.Equals(text, current ?? string.Empty, StringComparison.Ordinal))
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
    private protected override bool NotifyInputTab(bool isBackward)
    {
        if (Presenter is not { Session: { InputText: not null } edit } presenter)
        {
            return false;
        }
        if (!edit.IsConfirmable)
        {
            edit.ClearInput();
            ShowSelection();
            return false;
        }

        var from = isBackward ? RangeEndpoint.End : RangeEndpoint.Start;
        if (ActiveEndpoint != from)
        {
            return false;
        }

        presenter.Submit();
        (isBackward ? InputBox : SecondaryInputBox)?.Focus(NavigationMethod.Tab);
        return true;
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
        var range = value as DateTimeRange;
        _selection.Replace(range?.Start, range?.End);
    }

    /// <inheritdoc />
    protected override object? NotifyGetFormValue() => SelectedRange;

    /// <inheritdoc />
    protected override void NotifyClearFormValue() => Clear();

    #endregion

    private void UpdateArrowOffsets(double width)
    {
        if (ActiveInputBox is { } input && input.TranslatePoint(default, this) is { } offset)
        {
            // The dual-month popup uses the same anchor measured from either edge when it flips.
            var anchor = offset.X + input.Bounds.Width * 0.1;
            RangePickerIndicatorOffsetStart = anchor;
            RangePickerIndicatorOffsetEnd   = width - anchor;
        }
    }

    private void BeginEdit(RangeDatePickerPresenter presenter) =>
        presenter.Begin(this, new DateTimeRange(StartDateTime, EndDateTime));

    private void PublishSelection()
    {
        var range = SelectedRange;
        if (Presenter is { Session: { } edit } presenter)
        {
            // A partial confirmation has already moved the edit to the opposite endpoint.
            if (edit.Committed != range)
            {
                BeginEdit(presenter);
            }
        }
        else
        {
            ShowSelection();
        }
        NotifyFormValueChanged(range);
    }

    private void ReplaceSelection(DateTime? start, DateTime? end)
    {
        Presenter?.End();
        _selection.Replace(start, end);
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
            ReplaceSelection(edit.Committed.Start, edit.Committed.End);
        }
    }

    private void HandlePartConfirmed(object? sender, EventArgs e)
    {
        if (Presenter?.Session is { } edit && !IsReadOnly && IsEffectivelyEnabled)
        {
            _selection.Replace(edit.Committed.Start, edit.Committed.End);
            ActiveEndpoint = edit.Part == DateRangeActivePart.Start
                ? RangeEndpoint.Start : RangeEndpoint.End;
        }
    }

    private void HandleDismissed(object? sender, EventArgs e)
    {
        var input = ActiveInputBox ?? InputBox;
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
        IsChoosing = edit?.Preview is not null;
        SetPreviewing(edit?.IsPreviewing == true);
        UpdatePseudoClasses();
        var range = edit?.DisplayRange();
        var typed = edit?.Preview is null ? edit?.InputText : null;
        Text = typed is not null && edit?.Part == DateRangeActivePart.Start
            ? typed : FormatDateTime(range is null ? StartDateTime : range.Start);
        SecondaryText = typed is not null && edit?.Part == DateRangeActivePart.End
            ? typed : FormatDateTime(range is null ? EndDateTime : range.End);
    }

    private void OnLanguageChanged(object? sender, LanguageChangedEventArgs e)
    {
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
