using AtomUI.Desktop.Controls.Primitives;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;
using Avalonia.Data;
using Avalonia.Input;
using Avalonia.Layout;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// Edits a pair of local times and publishes a complete range in a single change.
/// </summary>
[PseudoClasses(":end-anchored")]
public partial class RangeTimePicker : RangeInfoPickerInput
{
    #region 公共属性定义

    /// <summary>
    /// Identifies the <see cref="IsConfirmationRequired" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsConfirmationRequiredProperty =
        TimePicker.IsConfirmationRequiredProperty.AddOwner<RangeTimePicker>();

    /// <summary>
    /// Identifies the <see cref="IsScrollSelectionEnabled" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsScrollSelectionEnabledProperty =
        TimePicker.IsScrollSelectionEnabledProperty.AddOwner<RangeTimePicker>();

    /// <summary>
    /// Identifies the <see cref="IsShowNow" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsShowNowProperty =
        TimePicker.IsShowNowProperty.AddOwner<RangeTimePicker>();

    /// <summary>
    /// Identifies the <see cref="IsStrictStepEnabled" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsStrictStepEnabledProperty =
        TimePicker.IsStrictStepEnabledProperty.AddOwner<RangeTimePicker>();

    /// <summary>
    /// Identifies the <see cref="HourIncrement" /> property.
    /// </summary>
    public static readonly StyledProperty<int> HourIncrementProperty =
        TimePicker.HourIncrementProperty.AddOwner<RangeTimePicker>();

    /// <summary>
    /// Identifies the <see cref="MinuteIncrement" /> property.
    /// </summary>
    public static readonly StyledProperty<int> MinuteIncrementProperty =
        TimePicker.MinuteIncrementProperty.AddOwner<RangeTimePicker>();

    /// <summary>
    /// Identifies the <see cref="SecondIncrement" /> property.
    /// </summary>
    public static readonly StyledProperty<int> SecondIncrementProperty =
        TimePicker.SecondIncrementProperty.AddOwner<RangeTimePicker>();

    /// <summary>
    /// Identifies the <see cref="ClockIdentifier" /> property.
    /// </summary>
    public static readonly StyledProperty<ClockIdentifierType> ClockIdentifierProperty =
        TimePicker.ClockIdentifierProperty.AddOwner<RangeTimePicker>();

    /// <summary>
    /// Identifies the <see cref="IsShowSeconds" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsShowSecondsProperty =
        TimePicker.IsShowSecondsProperty.AddOwner<RangeTimePicker>();

    /// <summary>
    /// Identifies the <see cref="Format" /> property.
    /// </summary>
    public static readonly StyledProperty<string?> FormatProperty =
        TimePicker.FormatProperty.AddOwner<RangeTimePicker>();

    /// <summary>
    /// Identifies the <see cref="MinTime" /> property.
    /// </summary>
    public static readonly StyledProperty<TimeOnly?> MinTimeProperty =
        TimePicker.MinTimeProperty.AddOwner<RangeTimePicker>();

    /// <summary>
    /// Identifies the <see cref="MaxTime" /> property.
    /// </summary>
    public static readonly StyledProperty<TimeOnly?> MaxTimeProperty =
        TimePicker.MaxTimeProperty.AddOwner<RangeTimePicker>();

    /// <summary>
    /// Identifies the <see cref="PickerDisplayTime" /> property.
    /// </summary>
    public static readonly StyledProperty<TimeOnly?> PickerDisplayTimeProperty =
        TimePicker.PickerDisplayTimeProperty.AddOwner<RangeTimePicker>();

    /// <summary>
    /// Identifies the <see cref="StartTime" /> property.
    /// </summary>
    public static readonly StyledProperty<TimeOnly?> StartTimeProperty =
        AvaloniaProperty.Register<RangeTimePicker, TimeOnly?>(nameof(StartTime),
            defaultBindingMode: BindingMode.TwoWay, enableDataValidation: true);

    /// <summary>
    /// Identifies the <see cref="EndTime" /> property.
    /// </summary>
    public static readonly StyledProperty<TimeOnly?> EndTimeProperty =
        AvaloniaProperty.Register<RangeTimePicker, TimeOnly?>(nameof(EndTime),
            defaultBindingMode: BindingMode.TwoWay, enableDataValidation: true);

    /// <summary>
    /// Identifies the <see cref="DefaultStartTime" /> property.
    /// </summary>
    public static readonly StyledProperty<TimeOnly?> DefaultStartTimeProperty =
        AvaloniaProperty.Register<RangeTimePicker, TimeOnly?>(nameof(DefaultStartTime));

    /// <summary>
    /// Identifies the <see cref="DefaultEndTime" /> property.
    /// </summary>
    public static readonly StyledProperty<TimeOnly?> DefaultEndTimeProperty =
        AvaloniaProperty.Register<RangeTimePicker, TimeOnly?>(nameof(DefaultEndTime));

    /// <summary>
    /// Identifies the <see cref="SelectedRange" /> property.
    /// </summary>
    public static readonly StyledProperty<TimeRange?> SelectedRangeProperty =
        AvaloniaProperty.Register<RangeTimePicker, TimeRange?>(nameof(SelectedRange), defaultBindingMode: BindingMode.TwoWay,
            enableDataValidation: true);

    /// <summary>
    /// Identifies the <see cref="DefaultRange" /> property.
    /// </summary>
    public static readonly StyledProperty<TimeRange?> DefaultRangeProperty =
        AvaloniaProperty.Register<RangeTimePicker, TimeRange?>(nameof(DefaultRange));

    /// <summary>
    /// Identifies the <see cref="IsAllowOvernight" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsAllowOvernightProperty =
        TimePicker.IsAllowOvernightProperty.AddOwner<RangeTimePicker>();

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
    /// The committed start, bound two-way by default. A missing end leaves this value intact.
    /// </summary>
    public TimeOnly? StartTime
    {
        get => GetValue(StartTimeProperty);
        set => SetValue(StartTimeProperty, value);
    }

    /// <summary>
    /// The committed end, bound two-way by default. A missing start leaves this value intact.
    /// </summary>
    public TimeOnly? EndTime
    {
        get => GetValue(EndTimeProperty);
        set => SetValue(EndTimeProperty, value);
    }

    /// <summary>
    /// Initial and reset value for the start when supplied independently. Defaults to null.
    /// </summary>
    public TimeOnly? DefaultStartTime
    {
        get => GetValue(DefaultStartTimeProperty);
        set => SetValue(DefaultStartTimeProperty, value);
    }

    /// <summary>
    /// Initial and reset value for the end when supplied independently. Defaults to null.
    /// </summary>
    public TimeOnly? DefaultEndTime
    {
        get => GetValue(DefaultEndTimeProperty);
        set => SetValue(DefaultEndTimeProperty, value);
    }

    /// <summary>
    /// The two-way form value, null while either endpoint is missing. An explicit range wins over
    /// individual endpoints at initialization. The editor publishes a complete range after confirmation.
    /// </summary>
    public TimeRange? SelectedRange
    {
        get => GetValue(SelectedRangeProperty);
        set => SetValue(SelectedRangeProperty, value);
    }

    /// <summary>
    /// The initial and reset values when both defaults are present. An explicit range takes precedence
    /// over individual defaults at initialization. Later changes leave the selection intact.
    /// </summary>
    public TimeRange? DefaultRange
    {
        get => GetValue(DefaultRangeProperty);
        set => SetValue(DefaultRangeProperty, value);
    }

    /// <summary>
    /// Allows the next day as the end of a range and enables windows spanning midnight.
    /// The entire range must fit in one allowed window. Equal times have zero duration. Defaults to false.
    /// </summary>
    public bool IsAllowOvernight
    {
        get => GetValue(IsAllowOvernightProperty);
        set => SetValue(IsAllowOvernightProperty, value);
    }

    #endregion

    #region 内部属性定义

    internal static readonly StyledProperty<string?> AmTextProperty =
        TimePicker.AmTextProperty.AddOwner<RangeTimePicker>();

    internal static readonly StyledProperty<string?> PmTextProperty =
        TimePicker.PmTextProperty.AddOwner<RangeTimePicker>();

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

    private readonly RangePickerValues<TimeOnly, TimeRange?> _selection;
    private readonly RangePickerValues<TimeOnly, TimeRange?> _defaults;

    /// <summary>
    /// Creates a picker whose selection and reset values are initially empty.
    /// </summary>
    public RangeTimePicker()
    {
        _selection = new(this, StartTimeProperty, EndTimeProperty, SelectedRangeProperty,
            static range => (range?.Start, range?.End), CreateRange, PublishSelection);
        _defaults = new(this, DefaultStartTimeProperty, DefaultEndTimeProperty, DefaultRangeProperty,
            static range => (range?.Start, range?.End), CreateRange);
    }

    private static TimeRange? CreateRange(TimeOnly? start, TimeOnly? end) =>
        start is { } first && end is { } last ? new TimeRange(first, last) : null;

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
    public void Reset() => ReplaceSelection(DefaultStartTime, DefaultEndTime);

    /// <summary>
    /// Restores only the specified endpoint, clearing it if no default is set, and discards the draft.
    /// A missing parameter or <see cref="RangeEndpoint.None" /> leaves the selection and draft unchanged.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException">
    /// The endpoint is an undefined enumeration value.
    /// </exception>
    public void ResetEndpoint(RangeEndpoint? endpoint) =>
        ReplaceEndpoint(endpoint, endpoint == RangeEndpoint.Start ? DefaultStartTime : DefaultEndTime);

    private void ReplaceEndpoint(RangeEndpoint? endpoint, TimeOnly? value)
    {
        switch (endpoint)
        {
            case null:
            case RangeEndpoint.None:
                return;
            case RangeEndpoint.Start:
                ReplaceSelection(value, EndTime);
                break;
            case RangeEndpoint.End:
                ReplaceSelection(StartTime, value);
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(endpoint));
        }
    }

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
        _defaults.Initialize();
        _selection.Initialize(DefaultStartTime, DefaultEndTime);
    }

    /// <inheritdoc />
    protected override void OnPickerOpening()
    {
        if (ActiveEndpoint == RangeEndpoint.None)
        {
            ActiveEndpoint = SecondaryInputBox?.IsFocused == true
                ? RangeEndpoint.End
                : RangeEndpoint.Start;
        }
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
                _selection.Replace(draft.Range?.Start, draft.Range?.End);
            }
        }
        ShowCommitted();
        base.OnPickerClosing();
    }

    /// <inheritdoc />
    protected override void OnPickerPopupReady()
    {
        base.OnPickerPopupReady();
        UpdatePopupAnchor();
    }

    /// <inheritdoc />
    protected override void OnActiveEndpointChanged(RangeEndpoint endpoint)
    {
        UpdatePopupAnchor();
        if (IsPickerOpen && endpoint != RangeEndpoint.None)
        {
            Presenter?.Activate(endpoint);
        }
    }

    /// <inheritdoc />
    protected override Size MeasureOverride(Size availableSize)
    {
        var size = base.MeasureOverride(availableSize);
        if (PreferredInputWidth > 0 && InputBox is not null && SecondaryInputBox is not null)
        {
            var content = InputBox.DesiredSize.Width + SecondaryInputBox.DesiredSize.Width;
            return size.WithWidth(Math.Max(size.Width, size.Width - content + PreferredInputWidth * 2));
        }
        return size;
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        var property = change.Property;
        if (property == SelectedRangeProperty || property == StartTimeProperty || property == EndTimeProperty)
        {
            _selection.OnPropertyChanged(property);
            return;
        }
        if (property == DefaultRangeProperty || property == DefaultStartTimeProperty || property == DefaultEndTimeProperty)
        {
            _defaults.OnPropertyChanged(property);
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
    protected override bool HasValueToClear() => StartTime.HasValue || EndTime.HasValue;

    /// <inheritdoc />
    private protected override bool HasPendingInputText => Presenter?.Session?.InputText is not null;

    /// <inheritdoc />
    private protected override bool NotifyNavigationKey(Key key, KeyModifiers modifiers) =>
        modifiers == KeyModifiers.None && Presenter?.NavigateByKey(key) == true;

    /// <inheritdoc />
    private protected override void NotifyInputSubmit()
    {
        Presenter?.ConfirmCandidate();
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
    protected override void NotifySetFormValue(object? value)
    {
        var range = value as TimeRange?;
        _selection.Replace(range?.Start, range?.End);
    }

    /// <inheritdoc />
    protected override object? NotifyGetFormValue() => SelectedRange;

    /// <inheritdoc />
    protected override void NotifyClearFormValue() => Clear();

    #endregion

    private void BeginEdit(TimePickerPresenter presenter)
    {
        presenter.Configure(this);
        presenter.Begin(new TimePickerEditSession(Formatter, TimePickerRules.From(this, Formatter),
            PickerDisplayTime, StartTime, EndTime, ActiveEndpoint));
    }

    private void PublishSelection()
    {
        if (Presenter is { Session: not null } presenter)
        {
            BeginEdit(presenter);
        }
        else
        {
            ShowCommitted();
        }
        NotifyFormValueChanged(SelectedRange);
    }

    private void ReplaceSelection(TimeOnly? start, TimeOnly? end)
    {
        Presenter?.End(this);
        _selection.Replace(start, end);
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
            ReplaceSelection(session.Range?.Start, session.Range?.End);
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
        Text = draft.Display(RangeEndpoint.Start);
        SecondaryText = draft.Display(RangeEndpoint.End);
        ActiveEndpoint = draft.Part;
    }

    private void ShowCommitted()
    {
        Text = Formatter.Display(StartTime);
        SecondaryText = Formatter.Display(EndTime);
    }

    private void UpdatePopupAnchor()
    {
        if (PickerPopup is not { } popup)
        {
            return;
        }

        // The anchor is a runtime choice between sibling editors. Keep its alignment for the entire
        // lifetime of that target, including the exit motion after the edit has no active endpoint.
        if (ActiveInputBox is { } target && !ReferenceEquals(popup.PlacementTarget, target))
        {
            popup.PlacementTarget = target;
        }
        PseudoClasses.Set(":end-anchored", SecondaryInputBox is not null && popup.PlacementTarget == SecondaryInputBox);
    }

    private void UpdateInputWidth()
    {
        PreferredInputWidth = !double.IsNaN(Width) || HorizontalAlignment == HorizontalAlignment.Stretch
            ? double.NaN
            : Formatter.Measure(this, "Start time", "End time");
    }

    /// <inheritdoc />
    private protected override void OnInputTextChanged(TextBox input, string text)
    {
        var end = input == SecondaryInputBox;
        if (text == ((end ? SecondaryText : Text) ?? string.Empty))
        {
            return;
        }
        base.OnInputTextChanged(input, text);
        Presenter?.Input(text);
    }
}
