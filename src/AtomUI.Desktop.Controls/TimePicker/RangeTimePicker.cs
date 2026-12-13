using AtomUI.Desktop.Controls.Primitives;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Data;
using Avalonia.Input;
using Avalonia.Layout;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// Edits a pair of local times and publishes a complete range in a single change.
/// </summary>
public partial class RangeTimePicker : RangeInfoPickerInput
{
    #region 公共属性定义

    /// <summary>
    /// Identifies the <see cref="IsNeedConfirm" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsNeedConfirmProperty =
        TimePicker.IsNeedConfirmProperty.AddOwner<RangeTimePicker>();

    /// <summary>
    /// Identifies the <see cref="IsChangeOnScroll" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsChangeOnScrollProperty =
        TimePicker.IsChangeOnScrollProperty.AddOwner<RangeTimePicker>();

    /// <summary>
    /// Identifies the <see cref="IsShowNow" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsShowNowProperty =
        TimePicker.IsShowNowProperty.AddOwner<RangeTimePicker>();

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
        AvaloniaProperty.Register<RangeTimePicker, bool>(nameof(IsAllowOvernight), false);

    /// <summary>
    /// Requires explicit confirmation before committing a draft. Defaults to true.
    /// When false, leaving the picker commits a valid edit. Escape and teardown always discard it.
    /// </summary>
    public bool IsNeedConfirm
    {
        get => GetValue(IsNeedConfirmProperty);
        set => SetValue(IsNeedConfirmProperty, value);
    }

    /// <summary>
    /// Selects the nearest enabled row when the user scrolls. Defaults to false for browsing only.
    /// </summary>
    public bool IsChangeOnScroll
    {
        get => GetValue(IsChangeOnScrollProperty);
        set => SetValue(IsChangeOnScrollProperty, value);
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
    /// Inclusive lower bound for user choices. Null by default. A bound above MaxTime leaves no valid choices.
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
    /// The complete local time range. Partial edits stay in the popup until both endpoints are committed.
    /// Null means empty. Binds two-way by default and supplies the form value.
    /// </summary>
    public TimeRange? SelectedRange
    {
        get => GetValue(SelectedRangeProperty);
        set => SetValue(SelectedRangeProperty, value);
    }

    /// <summary>
    /// The value used by Reset and during initialization if no selection was supplied.
    /// Null by default. Clearing and reattaching never restore this value.
    /// </summary>
    public TimeRange? DefaultRange
    {
        get => GetValue(DefaultRangeProperty);
        set => SetValue(DefaultRangeProperty, value);
    }

    /// <summary>
    /// Allows an end earlier than the start to mean the following day. Defaults to false.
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

    static RangeTimePicker()
    {
        SelectedRangeProperty.Changed.AddClassHandler<RangeTimePicker>((picker, e) =>
            picker.NotifyFormValueChanged(e.NewValue));
    }

    /// <summary>
    /// Discards the current edit and clears the selection without removing its binding.
    /// </summary>
    public override void Clear() => ReplaceSelection(null);

    /// <summary>
    /// Discards the current edit and restores <see cref="DefaultRange" />.
    /// </summary>
    public void Reset() => ReplaceSelection(DefaultRange);

    /// <inheritdoc />
    protected override Control CreatePickerPresenter() => new TimePickerPresenter();

    /// <inheritdoc />
    protected override void NotifyPickerPresenterCleared(Control pickerPresenter)
    {
        // The old popup frame can retain the retired presenter through its composition children.
        PickerPopup?.ReleaseDetachedContentCompositionCaches();
        base.NotifyPickerPresenterCleared(pickerPresenter);
    }

    /// <inheritdoc />
    protected override void OnInitialized()
    {
        base.OnInitialized();
        if (!IsSet(SelectedRangeProperty) && DefaultRange is { } initial)
        {
            SetCurrentValue(SelectedRangeProperty, initial);
        }
    }

    /// <inheritdoc />
    protected override void NotifyPickerOpened()
    {
        if (RangeActivatedPart == RangeActivatedPart.None)
        {
            RangeActivatedPart = RangeActivatedPart.Start;
        }
        base.NotifyPickerOpened();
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
    protected override void NotifyFlyoutAboutToClose(bool selectedIsValid)
    {
        if (Presenter is { } presenter)
        {
            presenter.DisplayChanged -= HandleDisplayChanged;
            presenter.Confirmed -= HandleConfirmed;
            presenter.Dismissed -= HandleDismissed;
            presenter.FocusLeft -= HandleFocusLeft;
            var draft = presenter.End(this);
            if (!IsNeedConfirm && !IsCancelingEdit && !IsLifecycleClosing && !IsReadOnly &&
                IsEffectivelyEnabled && draft?.CanCommitOnClose == true)
            {
                SetCurrentValue(SelectedRangeProperty, draft.Range);
            }
        }
        IsChoosing = false;
        ShowCommitted();
        base.NotifyFlyoutAboutToClose(selectedIsValid);
    }

    /// <inheritdoc />
    protected override void NotifyRangeActivatedPartChanged()
    {
        base.NotifyRangeActivatedPartChanged();
        if (IsPickerOpen && RangeActivatedPart != RangeActivatedPart.None)
        {
            Presenter?.Activate(RangeActivatedPart);
        }
    }

    /// <inheritdoc />
    protected override Size MeasureOverride(Size availableSize)
    {
        var size = base.MeasureOverride(availableSize);
        if (PreferredInputWidth > 0 && InfoInputBox is not null && SecondaryInfoInputBox is not null)
        {
            var content = InfoInputBox.DesiredSize.Width + SecondaryInfoInputBox.DesiredSize.Width;
            return size.WithWidth(Math.Max(size.Width, size.Width - content + PreferredInputWidth * 2));
        }
        return size;
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        var property = change.Property;
        if (property == SelectedRangeProperty)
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
            if (IsReadOnly || !IsEffectivelyEnabled)
            {
                CancelPickerEdit();
            }
            else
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
            (formatChanged || TimePickerRules.AffectsRules(property) || property == IsNeedConfirmProperty ||
             property == IsMotionEnabledProperty || property == IsChangeOnScrollProperty || property == IsShowNowProperty ||
             property == IsAllowOvernightProperty))
        {
            editor.Configure(this);
            draft.Configure(Formatter, TimePickerRules.From(this, Formatter), PickerDisplayTime, IsAllowOvernight);
            editor.Refresh();
        }
    }

    /// <inheritdoc />
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        ReleaseInputs();
        base.OnApplyTemplate(e);
        AttachInputs();
        UpdateInputWidth();
    }

    /// <inheritdoc />
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        AttachInputs();
    }

    /// <inheritdoc />
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        ReleaseInputs();
        base.OnDetachedFromVisualTree(e);
    }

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
    protected override void NotifySetFormValue(object? value) => SetCurrentValue(SelectedRangeProperty, value as TimeRange?);

    /// <inheritdoc />
    protected override object? NotifyGetFormValue() => SelectedRange;

    /// <inheritdoc />
    protected override void NotifyClearFormValue() => Clear();

    #endregion

    private void BeginEdit(TimePickerPresenter presenter)
    {
        presenter.Configure(this);
        presenter.Begin(new TimePickerEditSession(Formatter, TimePickerRules.From(this, Formatter),
            PickerDisplayTime, SelectedRange?.Start, SelectedRange?.End, RangeActivatedPart, IsAllowOvernight));
    }

    private void ReplaceSelection(TimeRange? value)
    {
        Presenter?.End(this);
        SetCurrentValue(SelectedRangeProperty, value);
        ShowCommitted();
        ClosePickerFlyout();
        if (IsPickerOpen && Presenter is { } presenter)
        {
            BeginEdit(presenter);
        }
    }

    private void HandleConfirmed(object? sender, EventArgs e)
    {
        if (!IsReadOnly && IsEffectivelyEnabled && Presenter?.Session is { } session)
        {
            ReplaceSelection(session.Range);
        }
    }

    private void HandleDismissed(object? sender, EventArgs e) => CancelPickerEdit();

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
        Text = draft.Display(RangeActivatedPart.Start);
        SecondaryText = draft.Display(RangeActivatedPart.End);
        RangeActivatedPart = draft.Part;
    }

    private void ShowCommitted()
    {
        Text = Formatter.Display(SelectedRange?.Start);
        SecondaryText = Formatter.Display(SelectedRange?.End);
    }

    private void UpdateInputWidth()
    {
        PreferredInputWidth = !double.IsNaN(Width) || HorizontalAlignment == HorizontalAlignment.Stretch
            ? double.NaN
            : Formatter.Measure(this, "Start time", "End time");
    }

    private void AttachInputs()
    {
        ReleaseInputs();
        if (InfoInputBox is not null)
        {
            InfoInputBox.PropertyChanged += HandleInputTextChanged;
        }
        if (SecondaryInfoInputBox is not null)
        {
            SecondaryInfoInputBox.PropertyChanged += HandleInputTextChanged;
        }
    }

    private void ReleaseInputs()
    {
        if (InfoInputBox is not null)
        {
            InfoInputBox.PropertyChanged -= HandleInputTextChanged;
        }
        if (SecondaryInfoInputBox is not null)
        {
            SecondaryInfoInputBox.PropertyChanged -= HandleInputTextChanged;
        }
    }

    private void HandleInputTextChanged(object? sender, AvaloniaPropertyChangedEventArgs e)
    {
        if (e.Property != TextBox.TextProperty || sender is not TextBox input || IsReadOnly || !IsEffectivelyEnabled)
        {
            return;
        }
        var text = input.Text ?? string.Empty;
        var end = input == SecondaryInfoInputBox;
        if (text == ((end ? SecondaryText : Text) ?? string.Empty))
        {
            return;
        }
        RangeActivatedPart = end ? RangeActivatedPart.End : RangeActivatedPart.Start;
        SetPickerOpenIfChanged(true);
        Presenter?.Input(text);
    }
}
