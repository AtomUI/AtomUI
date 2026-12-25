using AtomUI.Controls;
using AtomUI.Desktop.Controls.Internal.DateViewer;
using AtomUI.Desktop.Controls.Primitives;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Interactivity;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// Reports whether the user is choosing a value in the popup of the date pickers and time pickers.
/// </summary>
public sealed class ChoosingStatusEventArgs(bool isChoosing) : EventArgs
{
    /// <summary>
    /// <see langword="true" /> while the pointer is over the selection area of the popup, that is its calendar
    /// panels or time columns. It is <see langword="false" /> once the pointer leaves that area, and for date
    /// pickers once the value is committed. The picker then drops its hover preview.
    /// </summary>
    public bool IsChoosing { get; } = isChoosing;
}

/// <summary>
/// Reports the value the user is hovering in the popup of a date picker or a range date picker, before it is chosen.
/// </summary>
public sealed class DateSelectedEventArgs(DateTime? value) : EventArgs
{
    /// <summary>
    /// The value under the pointer before the user chooses it: a date cell or a time option of the popup, today
    /// over the Today button, the current time over the Now button, or the candidate itself over the confirm
    /// button. It is <see langword="null" /> when the preview ends.
    /// </summary>
    public DateTime? Date { get; } = value;
}

internal partial class DatePickerPresenter : PickerPresenterBase, IDatePanelHost
{
    #region 公共属性定义

    public static readonly StyledProperty<ClockIdentifierType> ClockIdentifierProperty =
        DatePicker.ClockIdentifierProperty.AddOwner<DatePickerPresenter>();

    public ClockIdentifierType ClockIdentifier => GetValue(ClockIdentifierProperty);

    #endregion

    #region 内部属性定义

    internal static readonly StyledProperty<bool> IsMotionEnabledProperty =
        MotionAwareControlProperty.IsMotionEnabledProperty.AddOwner<DatePickerPresenter>();

    internal static readonly DirectProperty<DatePickerPresenter, bool> IsTimeSelectionVisibleProperty =
        AvaloniaProperty.RegisterDirect<DatePickerPresenter, bool>(nameof(IsTimeSelectionVisible), o => o.IsTimeSelectionVisible);

    internal static readonly DirectProperty<DatePickerPresenter, bool> IsTodayVisibleProperty =
        AvaloniaProperty.RegisterDirect<DatePickerPresenter, bool>(nameof(IsTodayVisible), o => o.IsTodayVisible);

    internal static readonly DirectProperty<DatePickerPresenter, bool> IsNowVisibleProperty =
        AvaloniaProperty.RegisterDirect<DatePickerPresenter, bool>(nameof(IsNowVisible), o => o.IsNowVisible);

    internal static readonly DirectProperty<DatePickerPresenter, bool> IsConfirmVisibleProperty =
        AvaloniaProperty.RegisterDirect<DatePickerPresenter, bool>(nameof(IsConfirmVisible), o => o.IsConfirmVisible);

    internal static readonly DirectProperty<DatePickerPresenter, bool> IsButtonsPanelVisibleProperty =
        AvaloniaProperty.RegisterDirect<DatePickerPresenter, bool>(nameof(IsButtonsPanelVisible), o => o.IsButtonsPanelVisible);

    internal static readonly DirectProperty<DatePickerPresenter, bool> IsTodayEnabledProperty =
        AvaloniaProperty.RegisterDirect<DatePickerPresenter, bool>(nameof(IsTodayEnabled), o => o.IsTodayEnabled);

    internal static readonly DirectProperty<DatePickerPresenter, bool> IsConfirmEnabledProperty =
        AvaloniaProperty.RegisterDirect<DatePickerPresenter, bool>(nameof(IsConfirmEnabled), o => o.IsConfirmEnabled);

    internal static readonly DirectProperty<DatePickerPresenter, TimeSpan?> SelectedTimeProperty =
        AvaloniaProperty.RegisterDirect<DatePickerPresenter, TimeSpan?>(nameof(SelectedTime), o => o.SelectedTime);

    internal bool IsMotionEnabled => GetValue(IsMotionEnabledProperty);

    private bool _isTimeSelectionVisible;

    internal bool IsTimeSelectionVisible
    {
        get => _isTimeSelectionVisible;
        private set => SetAndRaise(IsTimeSelectionVisibleProperty, ref _isTimeSelectionVisible, value);
    }

    private bool _isTodayVisible;

    internal bool IsTodayVisible
    {
        get => _isTodayVisible;
        private set => SetAndRaise(IsTodayVisibleProperty, ref _isTodayVisible, value);
    }

    private bool _isNowVisible;

    internal bool IsNowVisible
    {
        get => _isNowVisible;
        private set => SetAndRaise(IsNowVisibleProperty, ref _isNowVisible, value);
    }

    private bool _isConfirmVisible;

    internal bool IsConfirmVisible
    {
        get => _isConfirmVisible;
        private set => SetAndRaise(IsConfirmVisibleProperty, ref _isConfirmVisible, value);
    }

    private bool _isButtonsPanelVisible;

    internal bool IsButtonsPanelVisible
    {
        get => _isButtonsPanelVisible;
        private set => SetAndRaise(IsButtonsPanelVisibleProperty, ref _isButtonsPanelVisible, value);
    }

    private bool _isTodayEnabled;

    internal bool IsTodayEnabled
    {
        get => _isTodayEnabled;
        private set => SetAndRaise(IsTodayEnabledProperty, ref _isTodayEnabled, value);
    }

    private bool _isConfirmEnabled;

    internal bool IsConfirmEnabled
    {
        get => _isConfirmEnabled;
        private set => SetAndRaise(IsConfirmEnabledProperty, ref _isConfirmEnabled, value);
    }

    private TimeSpan? _selectedTime;

    internal TimeSpan? SelectedTime
    {
        get => _selectedTime;
        private set => SetAndRaise(SelectedTimeProperty, ref _selectedTime, value);
    }

    internal DatePickerEditSession? Session { get; private set; }

    #endregion

    #region 内部事件定义

    internal event EventHandler? DisplayChanged;
    internal event EventHandler? PartConfirmed;

    #endregion

    #region 内部协作 API

    internal void Begin(InfoPickerInput owner, DateTimeRange committed)
    {
        Session = new DatePickerEditSession(owner, committed);
        Configure(owner);
        _isKeyboardNavigating = false;
        var anchor = Session.IsRange && !Session.IsTimed
            ? committed.Start ?? committed.End : Session.Candidate;
        var date = anchor ?? owner.GetValue(DatePicker.PickerDisplayDateProperty) ?? DateTime.Today;
        _panel = _panel with
        {
            DisplayDate = Session.Bounds.Clamp(date),
            PanelKind = DateViewer.TargetPanel(_panel.SelectionUnit)
        };
        UpdateSelection();
        PanelSession?.ResetInteraction();
    }

    internal DatePickerEditSession? End()
    {
        var session = Session;
        Session = null;
        return session;
    }

    internal void Configure(InfoPickerInput owner)
    {
        if (Session is not { } session)
        {
            return;
        }

        // The popup creates its presenter outside the input template. Read effective options only
        // during the edit, including when a pinned owner becomes read-only.
        SetCurrentValue(IsEnabledProperty, !owner.IsReadOnly && owner.IsEffectivelyEnabled);
        SetCurrentValue(IsMotionEnabledProperty, owner.IsMotionEnabled);
        SetCurrentValue(ClockIdentifierProperty, owner.GetValue(DatePicker.ClockIdentifierProperty));
        session.Configure(owner);
        var culture = DatePickerFormattingHelper.GetFormattingCulture();
        var unit = ToSelectionUnit(session.Bounds.PickerMode);
        IsTimeSelectionVisible = session.IsTimed;
        var shortcut = owner.GetValue(DatePicker.IsShowNowProperty) && unit == DateViewerSelectionUnit.Date;
        IsNowVisible = shortcut && session.IsTimed;
        IsTodayVisible = shortcut && !session.IsTimed;
        IsConfirmVisible = session.IsConfirmationRequired;
        IsButtonsPanelVisible = shortcut || IsConfirmVisible;
        IsTodayEnabled = session.Bounds.Contains(DateTime.Today);
        _panel = _panel with
        {
            SelectionUnit = unit,
            Today = DateTime.Today,
            Culture = culture,
            FirstDayOfWeek = DatePanelAlgorithms.GetWeekFirstDay(culture),
            IsWeekNumberColumnVisible = unit == DateViewerSelectionUnit.Week,
            PanelCount = session.IsRange && !session.IsTimed ? 2 : 1,
            IsRangeSelection = session.IsRange,
            ConstraintMode = DatePanelConstraintMode.Picker,
            MinDate = session.Bounds.Start,
            MaxDate = session.Bounds.End
        };
    }

    internal void Refresh()
    {
        UpdateSelection();
        PanelSession?.UpdateInput();
    }

    internal void Activate(DateRangeActivePart part)
    {
        if (Session is { } session && session.Part != part)
        {
            session.Activate(part);
            _isKeyboardNavigating = false;
            UpdateSelection();
            PanelSession?.ResetInteraction();
        }
    }

    internal void Input(string text, DateTime? parsed)
    {
        if (Session is not { } session)
        {
            return;
        }
        session.Type(text, parsed);
        _isKeyboardNavigating = false;
        UpdateSelection();
        if (parsed is { } date && session.IsInputValid)
        {
            RevealDate(date);
            PanelSession?.Apply(new DatePanelAction.Focus(date));
        }
    }

    internal bool Submit()
    {
        if (Session is not { IsConfirmable: true } session || !IsEnabled)
        {
            return false;
        }

        _isKeyboardNavigating = false;
        if (session.Confirm())
        {
            OnConfirmed();
        }
        else
        {
            UpdateSelection();
            PanelSession?.ResetInteraction();
            PartConfirmed?.Invoke(this, EventArgs.Empty);
        }
        return true;
    }

    /// <summary>
    /// Moves the panel focus for a navigation key pressed in the picker input; false for other keys.
    /// </summary>
    internal bool NavigateByKey(Key key)
    {
        if (Session is null || PanelSession is not { } session)
        {
            return false;
        }

        DateKeyboardMove? move = key switch
        {
            Key.Left     => DateKeyboardMove.Left,
            Key.Right    => DateKeyboardMove.Right,
            Key.Up       => DateKeyboardMove.Up,
            Key.Down     => DateKeyboardMove.Down,
            Key.PageUp   => DateKeyboardMove.PreviousPage,
            Key.PageDown => DateKeyboardMove.NextPage,
            Key.Home     => DateKeyboardMove.PageStart,
            Key.End      => DateKeyboardMove.PageEnd,
            _            => null
        };
        if (move is null)
        {
            return false;
        }

        if (session.MoveKeyboardFocus(move.Value))
        {
            _isKeyboardNavigating = true;
        }
        // The key is consumed even at a bound, so it does not fall through to the input caret.
        return true;
    }

    internal bool ActivateKeyboardFocus()
    {
        if (!_isKeyboardNavigating || PanelSession is not { } panel)
        {
            return false;
        }

        // Only Enter confirms a keyboard choice. A later pointer click still follows the
        // configured confirmation policy, even if the user previously moved the focus by key.
        _isKeyboardNavigating = false;
        var kind = _panel.PanelKind;
        panel.Apply(new DatePanelAction.ActivateFocused());
        if (kind == DateViewer.TargetPanel(_panel.SelectionUnit) &&
            Session is { IsConfirmationRequired: true, Days: null } session && panel.FocusedValue is { } focused &&
            session.Candidate?.Date == session.Bounds.Normalize(focused))
        {
            Submit();
        }
        return true;
    }

    internal static DateViewerSelectionUnit ToSelectionUnit(DatePickerMode mode) => mode switch
    {
        DatePickerMode.Date => DateViewerSelectionUnit.Date,
        DatePickerMode.Week => DateViewerSelectionUnit.Week,
        DatePickerMode.Month => DateViewerSelectionUnit.Month,
        DatePickerMode.Quarter => DateViewerSelectionUnit.Quarter,
        DatePickerMode.Year => DateViewerSelectionUnit.Year,
        _ => throw new ArgumentOutOfRangeException(nameof(mode))
    };

    #endregion

    private Button? _nowButton;
    private Button? _todayButton;
    private Button? _confirmButton;
    private TimeView? _timeView;
    private DateViewer? _singleViewer;
    private RangeDateViewer? _rangeViewer;
    private IDisposable? _viewerOwnerBinding;
    private DatePanelInput _panel = new();
    private bool _isKeyboardNavigating;
    private DatePanelSession? PanelSession => _rangeViewer?.PanelSession ?? _singleViewer?.PanelSession;

    public DatePickerPresenter()
    {
        // Both date pickers create this presenter outside the template. Scope calendar styles
        // to its viewer so that buttons in the header and footer keep their own content styles.
        Classes.Add("semantic-scope-date-presenter");
    }

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        DetachTemplate();
        base.OnApplyTemplate(e);
        _nowButton = e.NameScope.Find<Button>("PART_NowButton");
        _todayButton = e.NameScope.Find<Button>("PART_TodayButton");
        _confirmButton = e.NameScope.Find<Button>("PART_ConfirmButton");
        _timeView = e.NameScope.Find<TimeView>("PART_TimeView");
        _singleViewer = e.NameScope.Find<DateViewer>("PART_DateViewer");
        _rangeViewer = e.NameScope.Find<RangeDateViewer>("PART_RangeDateViewer");
        AttachTemplate();
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        ConnectViewer();
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        DisconnectViewer();
        base.OnDetachedFromVisualTree(e);
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        if (!e.Handled && e.Key == Key.Escape && e.KeyModifiers == KeyModifiers.None)
        {
            OnDismiss();
            e.Handled = true;
        }
        base.OnKeyDown(e);
    }

    #region 实现 IDatePanelHost 接口

    DatePanelInput IDatePanelHost.ReadInput() => _panel;

    void IDatePanelHost.NavigateTo(DateTime displayDate, DateViewerPanelKind panelKind)
    {
        _panel = _panel with { DisplayDate = displayDate, PanelKind = panelKind };
        RefreshViewer();
    }

    void IDatePanelHost.Activate(DateCellSelection selection)
    {
        if (Session is not { } session || !IsEnabled)
        {
            return;
        }
        var target = DateViewer.TargetPanel(_panel.SelectionUnit);
        var current = selection.Kind switch
        {
            DateViewerCellType.Month => DateViewerPanelKind.Month,
            DateViewerCellType.Quarter => DateViewerPanelKind.Quarter,
            DateViewerCellType.Year => DateViewerPanelKind.Year,
            _ => DateViewerPanelKind.Date
        };
        if (current != target)
        {
            var next = current == DateViewerPanelKind.Year && target == DateViewerPanelKind.Date
                ? DateViewerPanelKind.Month : target;
            ((IDatePanelHost)this).NavigateTo(selection.Value, next);
            return;
        }
        if (session.Bounds.Contains(selection.Value))
        {
            session.ChooseDate(session.Combine(selection.Value, session.Time), selection.IsExclusive);
            UpdateSelection();
            _isKeyboardNavigating = false;
            if (!session.IsConfirmationRequired)
            {
                Submit();
            }
        }
    }

    void IDatePanelHost.Preview(DateTime? value)
    {
        if (Session is { } session)
        {
            Preview(value is { } date ? session.Combine(date, session.Time) : null);
        }
    }

    #endregion

    private void RevealDate(DateTime value)
    {
        var target = DateViewer.TargetPanel(_panel.SelectionUnit);
        if (_panel.PanelKind == target && target == DateViewerPanelKind.Date)
        {
            var offset = (value.Year - _panel.DisplayDate.Year) * 12 + value.Month - _panel.DisplayDate.Month;
            if (offset >= 0 && offset < _panel.PanelCount)
            {
                return;
            }
            if (Session?.Part == DateRangeActivePart.End && _panel.PanelCount == 2 &&
                (value.Year > 1 || value.Month > 1))
            {
                value = value.AddMonths(-1);
            }
        }
        _panel = _panel with { DisplayDate = value, PanelKind = target };
        RefreshViewer();
    }

    private void UpdateSelection()
    {
        if (Session is not { } session)
        {
            return;
        }
        IsConfirmEnabled = session.IsConfirmable;
        SelectedTime = session.Time;
        _panel = _panel with
        {
            SelectedDate = session.IsRange || session.Days is not null ? null : session.Draft.Start,
            SelectedDays = session.Days?.ToHashSet(),
            Range = session.IsRange ? session.Draft : null,
            ActiveRangePart = session.Part
        };
        DisplayChanged?.Invoke(this, EventArgs.Empty);
    }

    private void Preview(DateTime? value)
    {
        if (Session is { } session && session.Preview != value)
        {
            session.Preview = value;
            DisplayChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    private void RefreshViewer()
    {
        _singleViewer?.RefreshHost();
        _rangeViewer?.RefreshHost();
    }

    private void ConnectViewer()
    {
        _singleViewer?.SetHost(this);
        _rangeViewer?.SetHost(this);
        // The token owner is selected at runtime for either hosted viewer, including after reattachment.
        if (_viewerOwnerBinding is null && ((Control?)_singleViewer ?? _rangeViewer) is { } viewer)
        {
            _viewerOwnerBinding = TokenOwnerForwarding.Forward(this, viewer);
        }
    }

    private void DisconnectViewer()
    {
        _viewerOwnerBinding?.Dispose();
        _viewerOwnerBinding = null;
        _singleViewer?.SetHost(null);
        _rangeViewer?.SetHost(null);
    }

    private void AttachTemplate()
    {
        ConnectViewer();
        if (_singleViewer is not null)
        {
            _singleViewer.PointerExited += OnViewerPointerExited;
        }
        if (_rangeViewer is not null)
        {
            _rangeViewer.PointerExited += OnViewerPointerExited;
        }
        if (_timeView is not null)
        {
            _timeView.HoverTimeChanged += OnTimeHover;
            _timeView.TimeSelected += OnTimeSelected;
            _timeView.TempTimeSelected += OnTempTimeSelected;
        }
        if (_todayButton is not null)
        {
            _todayButton.Click += OnTodayClick;
            _todayButton.PointerEntered += OnTodayEnter;
            _todayButton.PointerExited += OnActionExit;
        }
        if (_nowButton is not null)
        {
            _nowButton.Click += OnNowClick;
            _nowButton.PointerEntered += OnNowEnter;
            _nowButton.PointerExited += OnActionExit;
        }
        if (_confirmButton is not null)
        {
            _confirmButton.Click += OnConfirmClick;
            _confirmButton.PointerEntered += OnConfirmEnter;
            _confirmButton.PointerExited += OnActionExit;
        }
    }

    private void DetachTemplate()
    {
        DisconnectViewer();
        if (_singleViewer is not null)
        {
            _singleViewer.PointerExited -= OnViewerPointerExited;
        }
        if (_rangeViewer is not null)
        {
            _rangeViewer.PointerExited -= OnViewerPointerExited;
        }
        if (_timeView is not null)
        {
            _timeView.HoverTimeChanged -= OnTimeHover;
            _timeView.TimeSelected -= OnTimeSelected;
            _timeView.TempTimeSelected -= OnTempTimeSelected;
        }
        if (_todayButton is not null)
        {
            _todayButton.Click -= OnTodayClick;
            _todayButton.PointerEntered -= OnTodayEnter;
            _todayButton.PointerExited -= OnActionExit;
        }
        if (_nowButton is not null)
        {
            _nowButton.Click -= OnNowClick;
            _nowButton.PointerEntered -= OnNowEnter;
            _nowButton.PointerExited -= OnActionExit;
        }
        if (_confirmButton is not null)
        {
            _confirmButton.Click -= OnConfirmClick;
            _confirmButton.PointerEntered -= OnConfirmEnter;
            _confirmButton.PointerExited -= OnActionExit;
        }
    }

    private void OnViewerPointerExited(object? sender, PointerEventArgs e) => Preview(null);

    private void OnTimeHover(object? sender, TimeSelectedEventArgs e) =>
        Preview(Session?.Candidate is { } date && e.Time is { } time ? date.Date.Add(time) : null);

    private void OnTempTimeSelected(object? sender, TimeSelectedEventArgs e)
    {
        if (Session is { IsTimed: true } session && e.Time is { } time)
        {
            session.ChooseTime(time);
            UpdateSelection();
        }
    }

    private void OnTimeSelected(object? sender, TimeSelectedEventArgs e)
    {
        OnTempTimeSelected(sender, e);
        if (Session is { IsConfirmationRequired: false })
        {
            Submit();
        }
    }

    private void OnTodayClick(object? sender, RoutedEventArgs e) => ChooseShortcut(DateTime.Today);
    private void OnNowClick(object? sender, RoutedEventArgs e) => ChooseShortcut(DateTime.Now);

    private void ChooseShortcut(DateTime date)
    {
        if (Session is not { } session || !session.Bounds.Contains(date))
        {
            return;
        }
        session.ChooseDate(date);
        _panel = _panel with { DisplayDate = date, PanelKind = DateViewerPanelKind.Date };
        Refresh();
        if (!session.IsConfirmationRequired || session.IsRange && !session.IsTimed)
        {
            Submit();
        }
    }

    private void OnConfirmClick(object? sender, RoutedEventArgs e) => Submit();
    private void OnTodayEnter(object? sender, PointerEventArgs e) => Preview(DateTime.Today);
    private void OnNowEnter(object? sender, PointerEventArgs e) => Preview(DateTime.Now);
    private void OnConfirmEnter(object? sender, PointerEventArgs e) => Preview(Session?.Candidate);
    private void OnActionExit(object? sender, PointerEventArgs e) => Preview(null);
}
