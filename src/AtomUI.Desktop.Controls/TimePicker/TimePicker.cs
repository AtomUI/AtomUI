using AtomUI.Desktop.Controls.Primitives;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Data;
using Avalonia.Input;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// The hour notation a time picker uses for its popup, its displayed text and the text it parses.
/// </summary>
public enum ClockIdentifierType
{
    /// <summary>
    /// The 12-hour notation, with an AM/PM column in the popup and an AM or PM marker in the text.
    /// </summary>
    HourClock12,
    /// <summary>
    /// The 24-hour notation. It is the default of <see cref="TimePicker.ClockIdentifier" />.
    /// </summary>
    HourClock24
}

/// <summary>
/// Edits a local time of day by typing or choosing values in a popup.
/// </summary>
public partial class TimePicker : InfoPickerInput
{
    #region 公共属性定义

    /// <summary>
    /// Identifies the <see cref="IsConfirmationRequired" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsConfirmationRequiredProperty =
        AvaloniaProperty.Register<TimePicker, bool>(nameof(IsConfirmationRequired), true);

    /// <summary>
    /// Identifies the <see cref="IsScrollSelectionEnabled" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsScrollSelectionEnabledProperty =
        AvaloniaProperty.Register<TimePicker, bool>(nameof(IsScrollSelectionEnabled), false);

    /// <summary>
    /// Identifies the <see cref="IsShowNow" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsShowNowProperty =
        AvaloniaProperty.Register<TimePicker, bool>(nameof(IsShowNow), true);

    /// <summary>
    /// Identifies the <see cref="IsStrictStepEnabled" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsStrictStepEnabledProperty =
        AvaloniaProperty.Register<TimePicker, bool>(nameof(IsStrictStepEnabled), true);

    /// <summary>
    /// Identifies the <see cref="HourIncrement" /> property.
    /// </summary>
    public static readonly StyledProperty<int> HourIncrementProperty =
        AvaloniaProperty.Register<TimePicker, int>(nameof(HourIncrement), 1, validate: static step => step is >= 1 and <= 23);

    /// <summary>
    /// Identifies the <see cref="MinuteIncrement" /> property.
    /// </summary>
    public static readonly StyledProperty<int> MinuteIncrementProperty =
        AvaloniaProperty.Register<TimePicker, int>(nameof(MinuteIncrement), 1, validate: static step => step is >= 1 and <= 59);

    /// <summary>
    /// Identifies the <see cref="SecondIncrement" /> property.
    /// </summary>
    public static readonly StyledProperty<int> SecondIncrementProperty =
        AvaloniaProperty.Register<TimePicker, int>(nameof(SecondIncrement), 1, validate: static step => step is >= 1 and <= 59);

    /// <summary>
    /// Identifies the <see cref="ClockIdentifier" /> property.
    /// </summary>
    public static readonly StyledProperty<ClockIdentifierType> ClockIdentifierProperty =
        AvaloniaProperty.Register<TimePicker, ClockIdentifierType>(nameof(ClockIdentifier), ClockIdentifierType.HourClock24);

    /// <summary>
    /// Identifies the <see cref="IsShowSeconds" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsShowSecondsProperty =
        AvaloniaProperty.Register<TimePicker, bool>(nameof(IsShowSeconds), true);

    /// <summary>
    /// Identifies the <see cref="Format" /> property.
    /// </summary>
    public static readonly StyledProperty<string?> FormatProperty =
        AvaloniaProperty.Register<TimePicker, string?>(nameof(Format), validate: TimePickerFormattingHelper.IsSupported);

    /// <summary>
    /// Identifies the <see cref="IsAllowOvernight" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsAllowOvernightProperty =
        AvaloniaProperty.Register<TimePicker, bool>(nameof(IsAllowOvernight));

    /// <summary>
    /// Identifies the <see cref="MinTime" /> property.
    /// </summary>
    public static readonly StyledProperty<TimeOnly?> MinTimeProperty =
        AvaloniaProperty.Register<TimePicker, TimeOnly?>(nameof(MinTime));

    /// <summary>
    /// Identifies the <see cref="MaxTime" /> property.
    /// </summary>
    public static readonly StyledProperty<TimeOnly?> MaxTimeProperty =
        AvaloniaProperty.Register<TimePicker, TimeOnly?>(nameof(MaxTime));

    /// <summary>
    /// Identifies the <see cref="PickerDisplayTime" /> property.
    /// </summary>
    public static readonly StyledProperty<TimeOnly?> PickerDisplayTimeProperty =
        AvaloniaProperty.Register<TimePicker, TimeOnly?>(nameof(PickerDisplayTime));

    /// <summary>
    /// Identifies the <see cref="SelectedTime" /> property.
    /// </summary>
    public static readonly StyledProperty<TimeOnly?> SelectedTimeProperty =
        AvaloniaProperty.Register<TimePicker, TimeOnly?>(nameof(SelectedTime), defaultBindingMode: BindingMode.TwoWay,
            enableDataValidation: true);

    /// <summary>
    /// Identifies the <see cref="DefaultTime" /> property.
    /// </summary>
    public static readonly StyledProperty<TimeOnly?> DefaultTimeProperty =
        AvaloniaProperty.Register<TimePicker, TimeOnly?>(nameof(DefaultTime));

    /// <summary>
    /// Requires explicit confirmation before committing a draft. Defaults to true.
    /// When false, leaving the picker commits a valid edit. Escape and teardown always discard it.
    /// </summary>
    public bool IsConfirmationRequired
    {
        get => GetValue(IsConfirmationRequiredProperty);
        set => SetValue(IsConfirmationRequiredProperty, value);
    }

    /// <summary>
    /// Selects the nearest enabled row when the user scrolls. Defaults to false for browsing only.
    /// </summary>
    public bool IsScrollSelectionEnabled
    {
        get => GetValue(IsScrollSelectionEnabledProperty);
        set => SetValue(IsScrollSelectionEnabledProperty, value);
    }

    /// <summary>
    /// Shows the Now shortcut by default. It rounds each field down to its step before checking the limits.
    /// </summary>
    public bool IsShowNow
    {
        get => GetValue(IsShowNowProperty);
        set => SetValue(IsShowNowProperty, value);
    }

    /// <summary>
    /// Requires typed times to match the configured increments. Defaults to true.
    /// Turning this off leaves the popup grid, format and allowed time window unchanged.
    /// </summary>
    public bool IsStrictStepEnabled
    {
        get => GetValue(IsStrictStepEnabledProperty);
        set => SetValue(IsStrictStepEnabledProperty, value);
    }

    /// <summary>
    /// Hour step from midnight, between 1 and 23. Defaults to 1.
    /// </summary>
    public int HourIncrement
    {
        get => GetValue(HourIncrementProperty);
        set => SetValue(HourIncrementProperty, value);
    }

    /// <summary>
    /// Minute step within each hour, between 1 and 59. Defaults to 1.
    /// </summary>
    public int MinuteIncrement
    {
        get => GetValue(MinuteIncrementProperty);
        set => SetValue(MinuteIncrementProperty, value);
    }

    /// <summary>
    /// Second step within each minute, between 1 and 59. Defaults to 1 and is ignored at minute precision.
    /// </summary>
    public int SecondIncrement
    {
        get => GetValue(SecondIncrementProperty);
        set => SetValue(SecondIncrementProperty, value);
    }

    /// <summary>
    /// Hour notation when Format is unset. Defaults to the 24-hour clock.
    /// </summary>
    public ClockIdentifierType ClockIdentifier
    {
        get => GetValue(ClockIdentifierProperty);
        set => SetValue(ClockIdentifierProperty, value);
    }

    /// <summary>
    /// Includes seconds by default when Format is unset. At minute precision edits use zero seconds.
    /// </summary>
    public bool IsShowSeconds
    {
        get => GetValue(IsShowSecondsProperty);
        set => SetValue(IsShowSecondsProperty, value);
    }

    /// <summary>
    /// Display and input pattern. Use H or HH with minutes and optional seconds, or h or hh with a trailing tt.
    /// For example, HH:mm and hh:mm:ss tt. A non-null pattern overrides ClockIdentifier and IsShowSeconds.
    /// </summary>
    public string? Format
    {
        get => GetValue(FormatProperty);
        set => SetValue(FormatProperty, value);
    }

    /// <summary>
    /// Interprets a minimum later than the maximum as a window spanning midnight.
    /// Defaults to false, which leaves such a window empty.
    /// </summary>
    public bool IsAllowOvernight
    {
        get => GetValue(IsAllowOvernightProperty);
        set => SetValue(IsAllowOvernightProperty, value);
    }

    /// <summary>
    /// Inclusive lower bound for user choices. Null by default. See <see cref="IsAllowOvernight" /> for inverted bounds.
    /// </summary>
    public TimeOnly? MinTime
    {
        get => GetValue(MinTimeProperty);
        set => SetValue(MinTimeProperty, value);
    }

    /// <summary>
    /// Inclusive upper bound for user choices. Null by default. The same bounds apply to both range endpoints.
    /// </summary>
    public TimeOnly? MaxTime
    {
        get => GetValue(MaxTimeProperty);
        set => SetValue(MaxTimeProperty, value);
    }

    /// <summary>
    /// Initial cursor when the selection is empty. Null starts at midnight. Opening never commits the cursor.
    /// </summary>
    public TimeOnly? PickerDisplayTime
    {
        get => GetValue(PickerDisplayTimeProperty);
        set => SetValue(PickerDisplayTimeProperty, value);
    }

    /// <summary>
    /// The committed local time of day.
    /// Null means empty. Binds two-way by default and supplies the form value.
    /// </summary>
    public TimeOnly? SelectedTime
    {
        get => GetValue(SelectedTimeProperty);
        set => SetValue(SelectedTimeProperty, value);
    }

    /// <summary>
    /// The value used by Reset and during initialization if no selection was supplied.
    /// Null by default. Clearing and reattaching never restore this value.
    /// </summary>
    public TimeOnly? DefaultTime
    {
        get => GetValue(DefaultTimeProperty);
        set => SetValue(DefaultTimeProperty, value);
    }

    #endregion

    #region 内部属性定义

    internal static readonly StyledProperty<string?> AmTextProperty =
        AvaloniaProperty.Register<TimePicker, string?>(nameof(AmText));

    internal static readonly StyledProperty<string?> PmTextProperty =
        AvaloniaProperty.Register<TimePicker, string?>(nameof(PmText));

    internal string? AmText
    {
        get => GetValue(AmTextProperty);
        set => SetValue(AmTextProperty, value);
    }

    internal string? PmText
    {
        get => GetValue(PmTextProperty);
        set => SetValue(PmTextProperty, value);
    }

    #endregion

    private TimePickerFormattingHelper? _format;
    private TimePickerFormattingHelper Formatter => _format ??= new TimePickerFormattingHelper(this);
    private TimePickerPresenter? Presenter => PickerPresenter as TimePickerPresenter;

    static TimePicker()
    {
        SelectedTimeProperty.Changed.AddClassHandler<TimePicker>((picker, e) =>
            picker.NotifyFormValueChanged(e.NewValue));
    }

    /// <summary>
    /// Discards the current edit and clears the selection without removing its binding.
    /// </summary>
    public override void Clear() => ReplaceSelection(null);

    /// <summary>
    /// Discards the current edit and restores <see cref="DefaultTime" />.
    /// </summary>
    public void Reset() => ReplaceSelection(DefaultTime);

    /// <inheritdoc />
    protected sealed override Control CreatePickerPresenter() => new TimePickerPresenter();

    /// <inheritdoc />
    protected override void OnPickerPresenterReleasing(Control presenter)
    {
        // The old popup frame can retain the retired presenter through its composition children.
        PickerPopup?.ReleaseDetachedContentCompositionCaches();
        base.OnPickerPresenterReleasing(presenter);
    }

    /// <inheritdoc />
    protected override void OnInitialized()
    {
        base.OnInitialized();
        if (!IsSet(SelectedTimeProperty) && DefaultTime is { } initial)
        {
            SetCurrentValue(SelectedTimeProperty, initial);
        }
    }

    /// <inheritdoc />
    protected override void OnPickerOpening()
    {
        base.OnPickerOpening();
        if (Presenter is { } presenter)
        {
            presenter.DisplayChanged += HandleDisplayChanged;
            presenter.Confirmed += HandleConfirmed;
            presenter.Dismissed += HandleDismissed;
            presenter.FocusLeft += HandleFocusLeft;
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
            presenter.FocusLeft -= HandleFocusLeft;
            var draft = presenter.End(this);
            if (!IsConfirmationRequired && !IsCancelingEdit && !IsLifecycleClosing && !IsReadOnly &&
                IsEffectivelyEnabled && draft?.CanCommitOnClose == true)
            {
                SetCurrentValue(SelectedTimeProperty, draft.Start);
            }
        }
        ShowCommitted();
        base.OnPickerClosing();
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        var property = change.Property;
        if (property == SelectedTimeProperty)
        {
            if (Presenter is { Session: not null } presenter)
            {
                BeginEdit(presenter);
            }
            else
            {
                ShowCommitted();
            }
            return;
        }

        if (IsPickerOpen && (property == IsReadOnlyProperty || property == IsEffectivelyEnabledProperty))
        {
            if (!IsReadOnly && IsEffectivelyEnabled)
            {
                Presenter?.Configure(this);
            }
            return;
        }

        var formatChanged = TimePickerFormattingHelper.AffectsFormat(property);
        if (formatChanged)
        {
            _format = null;
            if (Presenter?.Session is null)
            {
                ShowCommitted();
            }
        }
        if (formatChanged || TimePickerFormattingHelper.AffectsWidth(property))
        {
            UpdateInputWidth();
        }
        if (Presenter is { Session: { } draft } editor &&
            (formatChanged || TimePickerRules.AffectsRules(property) || property == IsConfirmationRequiredProperty ||
             property == IsMotionEnabledProperty || property == IsScrollSelectionEnabledProperty || property == IsShowNowProperty))
        {
            editor.Configure(this);
            draft.Configure(Formatter, TimePickerRules.From(this, Formatter), PickerDisplayTime);
            editor.Refresh();
        }
    }

    /// <inheritdoc />
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        UpdateInputWidth();
    }

    /// <inheritdoc />
    protected override bool HasValueToClear() => SelectedTime.HasValue;

    /// <inheritdoc />
    private protected override bool HasPendingInputText => Presenter?.Session?.InputText is not null;

    /// <inheritdoc />
    private protected override bool NotifyNavigationKey(Key key, KeyModifiers modifiers) =>
        modifiers == KeyModifiers.None && Presenter?.NavigateByKey(key) == true;

    /// <inheritdoc />
    private protected override void NotifyInputSubmit()
    {
        if (Presenter?.Session?.InputText == string.Empty)
        {
            Clear();
        }
        else
        {
            Presenter?.ConfirmCandidate();
        }
    }

    /// <inheritdoc />
    private protected override void NotifyEditCanceled()
    {
        if (Presenter is { } presenter)
        {
            if (IsPopupPinnedOpen)
            {
                BeginEdit(presenter);
            }
            else
            {
                presenter.End(this);
            }
        }
    }

    #region 实现 IFormItemAware 接口

    /// <inheritdoc />
    protected override void NotifySetFormValue(object? value) => SetCurrentValue(SelectedTimeProperty, value as TimeOnly?);

    /// <inheritdoc />
    protected override object? NotifyGetFormValue() => SelectedTime;

    /// <inheritdoc />
    protected override void NotifyClearFormValue() => Clear();

    #endregion

    private void BeginEdit(TimePickerPresenter presenter)
    {
        presenter.Configure(this);
        presenter.Begin(new TimePickerEditSession(Formatter, TimePickerRules.From(this, Formatter),
            PickerDisplayTime, SelectedTime, null, RangeEndpoint.None));
    }

    private void ReplaceSelection(TimeOnly? value)
    {
        Presenter?.End(this);
        SetCurrentValue(SelectedTimeProperty, value);
        ShowCommitted();
        ClosePicker();
        if (IsPickerOpen && Presenter is { } presenter)
        {
            BeginEdit(presenter);
        }
    }

    private void HandleConfirmed(object? sender, EventArgs e)
    {
        if (!IsReadOnly && IsEffectivelyEnabled && Presenter?.Session is { } session)
        {
            ReplaceSelection(session.Start);
        }
    }

    private void HandleDismissed(object? sender, EventArgs e) => CancelEdit();

    private void HandleFocusLeft(object? sender, FocusChangedEventArgs e) =>
        CloseIfFocusLeftPicker(e.NewFocusedElement);

    private void HandleDisplayChanged(object? sender, EventArgs e)
    {
        if (Presenter is not { Session: { } draft } presenter)
        {
            return;
        }
        presenter.UpdateValidation(this);
        IsChoosing = draft.Preview.HasValue;
        SetPreviewing(IsChoosing);
        Text = draft.Display(RangeEndpoint.None);
    }

    private void ShowCommitted()
    {
        Text = Formatter.Display(SelectedTime);
    }

    private void UpdateInputWidth()
    {
        PreferredInputWidth = Formatter.Measure(this, "Select time");
    }

    /// <inheritdoc />
    private protected override void OnInputTextChanged(TextBox input, string text)
    {
        if (text == (Text ?? string.Empty))
        {
            return;
        }
        base.OnInputTextChanged(input, text);
        Presenter?.Input(text);
    }
}
