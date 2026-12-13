using AtomUI.Controls;
using AtomUI.Desktop.Controls.Localization;
using AtomUI.Desktop.Controls.Primitives;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Interactivity;

namespace AtomUI.Desktop.Controls;

internal partial class TimePickerPresenter : PickerPresenterBase
{
    #region 公共属性定义

    public static readonly StyledProperty<bool> IsNeedConfirmProperty =
        TimePicker.IsNeedConfirmProperty.AddOwner<TimePickerPresenter>();

    public static readonly StyledProperty<bool> IsShowNowProperty =
        TimePicker.IsShowNowProperty.AddOwner<TimePickerPresenter>();

    public static readonly StyledProperty<bool> IsChangeOnScrollProperty =
        TimePicker.IsChangeOnScrollProperty.AddOwner<TimePickerPresenter>();

    public bool IsNeedConfirm => GetValue(IsNeedConfirmProperty);
    public bool IsShowNow => GetValue(IsShowNowProperty);
    public bool IsChangeOnScroll => GetValue(IsChangeOnScrollProperty);

    #endregion

    #region 内部属性定义

    internal static readonly StyledProperty<bool> IsMotionEnabledProperty =
        MotionAwareControlProperty.IsMotionEnabledProperty.AddOwner<TimePickerPresenter>();

    internal static readonly DirectProperty<TimePickerPresenter, TimeViewState?> ViewStateProperty =
        AvaloniaProperty.RegisterDirect<TimePickerPresenter, TimeViewState?>(nameof(ViewState), o => o.ViewState);

    internal static readonly DirectProperty<TimePickerPresenter, bool> CanConfirmProperty =
        AvaloniaProperty.RegisterDirect<TimePickerPresenter, bool>(nameof(CanConfirm), o => o.CanConfirm);

    internal static readonly DirectProperty<TimePickerPresenter, bool> CanChooseNowProperty =
        AvaloniaProperty.RegisterDirect<TimePickerPresenter, bool>(nameof(CanChooseNow), o => o.CanChooseNow);

    internal bool IsMotionEnabled => GetValue(IsMotionEnabledProperty);

    private TimeViewState? _viewState;

    internal TimeViewState? ViewState
    {
        get => _viewState;
        private set => SetAndRaise(ViewStateProperty, ref _viewState, value);
    }

    private bool _canConfirm;

    internal bool CanConfirm
    {
        get => _canConfirm;
        private set => SetAndRaise(CanConfirmProperty, ref _canConfirm, value);
    }

    private bool _canChooseNow;

    internal bool CanChooseNow
    {
        get => _canChooseNow;
        private set => SetAndRaise(CanChooseNowProperty, ref _canChooseNow, value);
    }

    internal TimePickerEditSession? Session { get; private set; }

    #endregion

    #region 内部事件定义

    internal event EventHandler? DisplayChanged;
    internal event EventHandler<FocusChangedEventArgs>? FocusLeft;

    #endregion

    #region 内部协作 API

    // The presenter is created lazily in an independent popup subtree. The host
    // supplies options at open and when its effective values change.
    internal void Configure(InfoPickerInput owner)
    {
        SetCurrentValue(IsEnabledProperty, !owner.IsReadOnly && owner.IsEffectivelyEnabled);
        SetCurrentValue(IsShowNowProperty, owner.GetValue(TimePicker.IsShowNowProperty));
        SetCurrentValue(IsNeedConfirmProperty, owner.GetValue(TimePicker.IsNeedConfirmProperty));
        SetCurrentValue(IsChangeOnScrollProperty, owner.GetValue(TimePicker.IsChangeOnScrollProperty));
        SetCurrentValue(IsMotionEnabledProperty, owner.IsMotionEnabled);
    }

    internal void Begin(TimePickerEditSession session)
    {
        _timeView?.ResetKeyboardNavigation();
        Session = session;
        Refresh();
    }

    internal TimePickerEditSession? End(InfoPickerInput owner)
    {
        var session = Session;
        Session = null;
        _timeView?.ResetKeyboardNavigation();
        UpdateValidation(owner);
        return session;
    }

    internal void Activate(RangeActivatedPart part)
    {
        if (Session is { } session && session.Part != part)
        {
            session.Activate(part);
            _timeView?.ResetKeyboardNavigation();
            Refresh();
        }
    }

    internal void Input(string text)
    {
        Session?.Type(text);
        Refresh();
    }

    internal bool NavigateByKey(Key key) => Session is not null && _timeView?.HandleForwardedKey(key) == true;

    internal void ConfirmCandidate()
    {
        if (Session is not { } session || !session.CanConfirm)
        {
            return;
        }
        if (session.Confirm())
        {
            OnConfirmed();
        }
        else
        {
            _timeView?.ResetKeyboardNavigation();
            Refresh();
        }
    }

    internal void Refresh()
    {
        if (Session is not { } session)
        {
            return;
        }
        ViewState = session.View;
        CanConfirm = session.CanConfirm;
        CanChooseNow = IsShowNow && session.Now is not null;
        DisplayChanged?.Invoke(this, EventArgs.Empty);
    }

    internal void UpdateValidation(InfoPickerInput owner)
    {
        var invalid = Session?.HasInputError == true;
        if (invalid == (_inputError is not null))
        {
            return;
        }

        // Avalonia materializes the errors again after applying the error converter.
        // Remove only this edit's exception, preserving binding and form errors.
        var errors = DataValidationErrors.GetErrors(owner)?.Where(error => !ReferenceEquals(error, _inputError)).ToList() ?? [];
        _inputError = null;
        if (invalid)
        {
            var message = Application.Current?.GetLocalizer()?.Get(TimePickerLangResourceKind.InvalidTime);
            _inputError = new FormatException(message);
            errors.Add(_inputError);
        }
        owner.SetCurrentValue(DataValidationErrors.ErrorsProperty, errors.Count == 0 ? null : errors);
    }

    #endregion

    // ButtonsMargin is declared in a separate partial. Resolve it after static initialization.
    private static PartTokenMapping[]? s_ownerInputs;
    private readonly IDisposable _ownerInputs;
    private FormatException? _inputError;
    private Button? _nowButton;
    private Button? _confirmButton;
    private TimeView? _timeView;

    public TimePickerPresenter()
    {
        _ownerInputs = PartTokenBinder.Bind(this, null, typeof(TimePicker),
            s_ownerInputs ??= [new(ButtonsMarginProperty, "ButtonsMargin")], typeof(RangeTimePicker));
    }

    protected override void OnLostFocus(FocusChangedEventArgs e)
    {
        base.OnLostFocus(e);
        FocusLeft?.Invoke(this, e);
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        if (!e.Handled && e.KeyModifiers == KeyModifiers.None)
        {
            if (e.Key == Key.Enter)
            {
                ConfirmCandidate();
                e.Handled = true;
            }
            else if (e.Key == Key.Escape)
            {
                OnDismiss();
                e.Handled = true;
            }
        }
        base.OnKeyDown(e);
    }

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        if (_timeView is not null)
        {
            _timeView.HoverTimeChanged -= HandleHover;
            _timeView.TempTimeSelected -= HandleChoice;
            _timeView.TimeSelected -= HandleSubmit;
            _nowButton!.Click -= HandleNow;
            _confirmButton!.Click -= HandleConfirm;
        }
        base.OnApplyTemplate(e);
        _nowButton = e.NameScope.Get<Button>("PART_NowButton");
        _confirmButton = e.NameScope.Get<Button>("PART_ConfirmButton");
        _timeView = e.NameScope.Get<TimeView>("PART_TimeView");
        _timeView.HoverTimeChanged += HandleHover;
        _timeView.TempTimeSelected += HandleChoice;
        _timeView.TimeSelected += HandleSubmit;
        _nowButton.Click += HandleNow;
        _confirmButton.Click += HandleConfirm;
    }

    private void HandleHover(object? sender, TimeSelectedEventArgs args)
    {
        if (Session is { } session)
        {
            session.Preview = args.Time is { } time ? TimeOnly.FromTimeSpan(time) : null;
            DisplayChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    private void HandleChoice(object? sender, TimeSelectedEventArgs args)
    {
        if (Session is { } session && args.Time is { } time)
        {
            session.Choose(TimeOnly.FromTimeSpan(time));
            Refresh();
        }
    }

    private void HandleSubmit(object? sender, TimeSelectedEventArgs args)
    {
        HandleChoice(sender, args);
        ConfirmCandidate();
    }

    private void HandleConfirm(object? sender, RoutedEventArgs args) => ConfirmCandidate();

    private void HandleNow(object? sender, RoutedEventArgs args)
    {
        // Time can cross a step or boundary while the popup remains open.
        if (Session is { Now: { } time } session)
        {
            session.Choose(time);
            ConfirmCandidate();
        }
        else
        {
            CanChooseNow = false;
        }
    }
}
