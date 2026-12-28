using AtomUI.Controls;
using AtomUI.Controls.Utils;
using AtomUI.Desktop.Controls.DesignTokens;
using AtomUI.Desktop.Controls.Primitives;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.VisualTree;

namespace AtomUI.Desktop.Controls;

internal class TimeSelectedEventArgs : EventArgs
{
    public TimeSpan? Time { get; }

    public TimeSelectedEventArgs(TimeSpan? value)
    {
        Time = value;
    }
}

[TemplatePart("PART_HourSelector", typeof(TimePickerColumn), IsRequired = true)]
[TemplatePart("PART_MinuteSelector", typeof(TimePickerColumn), IsRequired = true)]
[TemplatePart("PART_SecondSelector", typeof(TimePickerColumn), IsRequired = true)]
[TemplatePart("PART_PeriodSelector", typeof(TimePickerColumn), IsRequired = true)]
internal class TimeView : TemplatedControl
{
    #region 公共属性定义

    public static readonly StyledProperty<ClockIdentifierType> ClockIdentifierProperty =
        TimePicker.ClockIdentifierProperty.AddOwner<TimeView>();

    public static readonly StyledProperty<TimeSpan?> SelectedTimeProperty =
        AvaloniaProperty.Register<TimeView, TimeSpan?>(nameof(SelectedTime));

    public static readonly StyledProperty<bool> IsShowHeaderProperty =
        AvaloniaProperty.Register<TimeView, bool>(nameof(IsShowHeader), true);

    public static readonly StyledProperty<int> SelectorRowCountProperty =
        AvaloniaProperty.Register<TimeView, int>(nameof(SelectorRowCount), 7);

    /// <summary>
    /// Hour notation of the time columns: <see cref="ClockIdentifierType.HourClock12" /> lists the hours from 1 to 12
    /// with the AM or PM column, <see cref="ClockIdentifierType.HourClock24" /> the hours from 0 to 23 without that
    /// column. The default is <see cref="ClockIdentifierType.HourClock24" />.
    /// </summary>
    public ClockIdentifierType ClockIdentifier
    {
        get => GetValue(ClockIdentifierProperty);
        set => SetValue(ClockIdentifierProperty, value);
    }

    public TimeSpan? SelectedTime
    {
        get => GetValue(SelectedTimeProperty);
        set => SetValue(SelectedTimeProperty, value);
    }

    public bool IsShowHeader
    {
        get => GetValue(IsShowHeaderProperty);
        set => SetValue(IsShowHeaderProperty, value);
    }

    public int SelectorRowCount
    {
        get => GetValue(SelectorRowCountProperty);
        set => SetValue(SelectorRowCountProperty, value);
    }

    #endregion

    #region 公共事件定义

    public event EventHandler<TimeSelectedEventArgs>? TimeSelected;
    public event EventHandler<TimeSelectedEventArgs>? TempTimeSelected;
    public event EventHandler<TimeSelectedEventArgs>? HoverTimeChanged;

    #endregion

    #region 内部属性定义

    internal static readonly DirectProperty<TimeView, double> SpacerWidthProperty =
        AvaloniaProperty.RegisterDirect<TimeView, double>(nameof(SpacerWidth),
            o => o.SpacerWidth,
            (o, v) => o.SpacerWidth = v);

    /// <summary>
    /// Line width of the column separators in device pixels, read from the owner by the theme.
    /// <see cref="SpacerWidth" /> is the same width in device-independent units, so the separators keep this width at
    /// any render scaling.
    /// </summary>
    internal static readonly StyledProperty<double> SpacerLineWidthProperty =
        AvaloniaProperty.Register<TimeView, double>(nameof(SpacerLineWidth));

    // Metrics of the hosting picker's Own Tokens. The time view resolves them from its Token owner itself, so they
    // reach only this view and its template parts instead of inheriting through the whole picker and popup tree.
    internal static readonly StyledProperty<double> ItemHeightProperty =
        AvaloniaProperty.Register<TimeView, double>(nameof(ItemHeight));

    internal static readonly StyledProperty<double> ItemWidthProperty =
        AvaloniaProperty.Register<TimeView, double>(nameof(ItemWidth));

    internal static readonly StyledProperty<double> PeriodHostWidthProperty =
        AvaloniaProperty.Register<TimeView, double>(nameof(PeriodHostWidth));

    internal static readonly StyledProperty<Thickness> ItemPaddingProperty =
        AvaloniaProperty.Register<TimeView, Thickness>(nameof(ItemPadding));

    internal static readonly StyledProperty<Thickness> ItemMarginProperty =
        AvaloniaProperty.Register<TimeView, Thickness>(nameof(ItemMargin));

    internal static readonly StyledProperty<Thickness> ItemBackgroundInsetProperty =
        AvaloniaProperty.Register<TimeView, Thickness>(nameof(ItemBackgroundInset));

    internal static readonly StyledProperty<bool> CenterItemContentProperty =
        AvaloniaProperty.Register<TimeView, bool>(nameof(CenterItemContent));

    internal static readonly StyledProperty<Thickness> HeaderMarginProperty =
        AvaloniaProperty.Register<TimeView, Thickness>(nameof(HeaderMargin));

    internal static readonly StyledProperty<bool> IsScrollSelectionEnabledProperty =
        TimePicker.IsScrollSelectionEnabledProperty.AddOwner<TimeView>();

    internal static readonly StyledProperty<bool> IsMotionEnabledProperty
        = MotionAwareControlProperty.IsMotionEnabledProperty.AddOwner<TimeView>();

    internal static readonly StyledProperty<bool> FitToContainerHeightProperty =
        AvaloniaProperty.Register<TimeView, bool>(nameof(FitToContainerHeight));

    internal static readonly DirectProperty<TimeView, string?> AmTextProperty =
        AvaloniaProperty.RegisterDirect<TimeView, string?>(nameof(AmText),
            o => o.AmText,
            (o, v) => o.AmText = v);

    internal static readonly DirectProperty<TimeView, string?> PmTextProperty =
        AvaloniaProperty.RegisterDirect<TimeView, string?>(nameof(PmText),
            o => o.PmText,
            (o, v) => o.PmText = v);

    internal static readonly StyledProperty<TimeViewState?> ViewStateProperty =
        AvaloniaProperty.Register<TimeView, TimeViewState?>(nameof(ViewState));

    internal static readonly DirectProperty<TimeView, bool> IsPeriodVisibleProperty =
        AvaloniaProperty.RegisterDirect<TimeView, bool>(nameof(IsPeriodVisible), o => o.IsPeriodVisible);

    internal static readonly DirectProperty<TimeView, bool> IsSecondsVisibleProperty =
        AvaloniaProperty.RegisterDirect<TimeView, bool>(nameof(IsSecondsVisible), o => o.IsSecondsVisible);

    internal static readonly DirectProperty<TimeView, string?> HeaderTextProperty =
        AvaloniaProperty.RegisterDirect<TimeView, string?>(nameof(HeaderText), o => o.HeaderText);

    internal static readonly DirectProperty<TimeView, double> PanelHeightProperty =
        AvaloniaProperty.RegisterDirect<TimeView, double>(nameof(PanelHeight), o => o.PanelHeight);

    private double _spacerWidth;

    internal double SpacerWidth
    {
        get => _spacerWidth;
        set => SetAndRaise(SpacerWidthProperty, ref _spacerWidth, value);
    }

    internal double SpacerLineWidth
    {
        get => GetValue(SpacerLineWidthProperty);
        set => SetValue(SpacerLineWidthProperty, value);
    }

    internal double ItemHeight
    {
        get => GetValue(ItemHeightProperty);
        set => SetValue(ItemHeightProperty, value);
    }

    internal double ItemWidth
    {
        get => GetValue(ItemWidthProperty);
        set => SetValue(ItemWidthProperty, value);
    }

    internal double PeriodHostWidth
    {
        get => GetValue(PeriodHostWidthProperty);
        set => SetValue(PeriodHostWidthProperty, value);
    }

    internal Thickness ItemPadding
    {
        get => GetValue(ItemPaddingProperty);
        set => SetValue(ItemPaddingProperty, value);
    }

    internal Thickness ItemMargin
    {
        get => GetValue(ItemMarginProperty);
        set => SetValue(ItemMarginProperty, value);
    }

    internal Thickness ItemBackgroundInset
    {
        get => GetValue(ItemBackgroundInsetProperty);
        set => SetValue(ItemBackgroundInsetProperty, value);
    }

    internal bool CenterItemContent
    {
        get => GetValue(CenterItemContentProperty);
        set => SetValue(CenterItemContentProperty, value);
    }

    internal Thickness HeaderMargin
    {
        get => GetValue(HeaderMarginProperty);
        set => SetValue(HeaderMarginProperty, value);
    }

    internal bool IsScrollSelectionEnabled
    {
        get => GetValue(IsScrollSelectionEnabledProperty);
        set => SetValue(IsScrollSelectionEnabledProperty, value);
    }

    internal bool IsMotionEnabled
    {
        get => GetValue(IsMotionEnabledProperty);
        set => SetValue(IsMotionEnabledProperty, value);
    }

    internal bool FitToContainerHeight
    {
        get => GetValue(FitToContainerHeightProperty);
        set => SetValue(FitToContainerHeightProperty, value);
    }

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


    internal TimeViewState? ViewState => GetValue(ViewStateProperty);

    private bool _isPeriodVisible;

    internal bool IsPeriodVisible
    {
        get => _isPeriodVisible;
        private set => SetAndRaise(IsPeriodVisibleProperty, ref _isPeriodVisible, value);
    }

    private bool _isSecondsVisible = true;

    internal bool IsSecondsVisible
    {
        get => _isSecondsVisible;
        private set => SetAndRaise(IsSecondsVisibleProperty, ref _isSecondsVisible, value);
    }

    private string? _headerText;

    internal string? HeaderText
    {
        get => _headerText;
        private set => SetAndRaise(HeaderTextProperty, ref _headerText, value);
    }

    private double _panelHeight = double.PositiveInfinity;

    internal double PanelHeight
    {
        get => _panelHeight;
        private set => SetAndRaise(PanelHeightProperty, ref _panelHeight, value);
    }

    #endregion

    #region 内部协作 API

    internal bool HandleForwardedKey(Key key)
    {
        if (_columns.Length == 0)
        {
            return false;
        }
        var index = Math.Max(_keyboardColumn, 0);
        if (key is Key.Left or Key.Right)
        {
            var direction = (key == Key.Right) != (FlowDirection == FlowDirection.RightToLeft) ? 1 : -1;
            if (_keyboardColumn >= 0)
            {
                for (var next = index + direction; next >= 0 && next < _columns.Length; next += direction)
                {
                    if (_columns[next].IsEffectivelyVisible)
                    {
                        index = next;
                        break;
                    }
                }
            }
            SetKeyboardColumn(index);
            return true;
        }

        if (key is not (Key.Up or Key.Down or Key.Home or Key.End or Key.PageUp or Key.PageDown))
        {
            return false;
        }
        SetKeyboardColumn(index);
        return _columns[index].StepByKey(key);
    }

    internal void ResetKeyboardNavigation() => SetKeyboardColumn(-1);

    #endregion

    // The picker terminals' Own Tokens, keyed by their generated TokenKey values so the reads stay visible to the
    // Token consumption analysis. Date pickers have no background inset or centered content; time pickers no header.
    private static readonly IReadOnlyList<(Type OwnerType, IReadOnlyList<(AvaloniaProperty Property, object Key)> Inputs)>
        s_ownerInputs =
        [
            (typeof(RangeTimePicker), [
                (ItemHeightProperty, RangeTimePickerTokenKey.ItemHeight),
                (ItemWidthProperty, RangeTimePickerTokenKey.ItemWidth),
                (PeriodHostWidthProperty, RangeTimePickerTokenKey.PeriodHostWidth),
                (ItemPaddingProperty, RangeTimePickerTokenKey.ItemPadding),
                (ItemMarginProperty, RangeTimePickerTokenKey.ItemMargin),
                (ItemBackgroundInsetProperty, RangeTimePickerTokenKey.ItemBackgroundInset),
                (CenterItemContentProperty, RangeTimePickerTokenKey.CenterItemContent)
            ]),
            (typeof(TimePicker), [
                (ItemHeightProperty, TimePickerTokenKey.ItemHeight),
                (ItemWidthProperty, TimePickerTokenKey.ItemWidth),
                (PeriodHostWidthProperty, TimePickerTokenKey.PeriodHostWidth),
                (ItemPaddingProperty, TimePickerTokenKey.ItemPadding),
                (ItemMarginProperty, TimePickerTokenKey.ItemMargin),
                (ItemBackgroundInsetProperty, TimePickerTokenKey.ItemBackgroundInset),
                (CenterItemContentProperty, TimePickerTokenKey.CenterItemContent)
            ]),
            (typeof(RangeDatePicker), [
                (ItemHeightProperty, RangeDatePickerTokenKey.ItemHeight),
                (ItemWidthProperty, RangeDatePickerTokenKey.ItemWidth),
                (PeriodHostWidthProperty, RangeDatePickerTokenKey.PeriodHostWidth),
                (ItemPaddingProperty, RangeDatePickerTokenKey.ItemPadding),
                (ItemMarginProperty, RangeDatePickerTokenKey.ItemMargin),
                (HeaderMarginProperty, RangeDatePickerTokenKey.HeaderMargin)
            ]),
            (typeof(DatePicker), [
                (ItemHeightProperty, DatePickerTokenKey.ItemHeight),
                (ItemWidthProperty, DatePickerTokenKey.ItemWidth),
                (PeriodHostWidthProperty, DatePickerTokenKey.PeriodHostWidth),
                (ItemPaddingProperty, DatePickerTokenKey.ItemPadding),
                (ItemMarginProperty, DatePickerTokenKey.ItemMargin),
                (HeaderMarginProperty, DatePickerTokenKey.HeaderMargin)
            ])
        ];

    // Lives as long as the view; it subscribes only to the view itself and, while attached, to its resources.
    private readonly IDisposable _ownerInputs;

    private readonly List<IDisposable> _selectorOwnerForwardings = new();
    private TimePickerColumn[] _columns = [];
    private TimeViewState _state;
    private int _keyboardColumn = -1;

    static TimeView()
    {
        AffectsMeasure<TimeView>(FitToContainerHeightProperty, ItemHeightProperty, SelectorRowCountProperty);
        KeyboardNavigation.TabNavigationProperty
                          .OverrideDefaultValue<TimeView>(KeyboardNavigationMode.Cycle);
    }

    public TimeView()
    {
        _ownerInputs = PartTokenBinder.BindFromOwner(this, s_ownerInputs);
        // Each column handles its own scrolling first. Unconsumed focus requests
        // must not continue through the popup's logical owner into the page.
        AddHandler(RequestBringIntoViewEvent, (_, e) =>
        {
            if (e.TargetObject != this)
            {
                e.Handled = true;
            }
        });
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        UpdateSpacerWidth();
        ReadSelection();
    }

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        ResetKeyboardNavigation();
        foreach (var column in _columns)
        {
            column.Chosen -= HandleChoice;
            column.Previewed -= HandlePreview;
            column.Submitted -= HandleSubmit;
        }
        foreach (var forwarding in _selectorOwnerForwardings)
        {
            forwarding.Dispose();
        }
        _selectorOwnerForwardings.Clear();

        base.OnApplyTemplate(e);
        _columns =
        [
            e.NameScope.Get<TimePickerColumn>("PART_HourSelector"),
            e.NameScope.Get<TimePickerColumn>("PART_MinuteSelector"),
            e.NameScope.Get<TimePickerColumn>("PART_SecondSelector"),
            e.NameScope.Get<TimePickerColumn>("PART_PeriodSelector")
        ];
        foreach (var column in _columns)
        {
            // ScrollViewer is itself a registered token owner. Rows use the hosting picker instead.
            _selectorOwnerForwardings.Add(TokenOwnerForwarding.Forward(this, column));
            column.Chosen += HandleChoice;
            column.Previewed += HandlePreview;
            column.Submitted += HandleSubmit;
        }
        ReadSelection();
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == ViewStateProperty || change.Property == SelectedTimeProperty ||
            change.Property == ClockIdentifierProperty)
        {
            ReadSelection();
        }
        else if (change.Property == SpacerLineWidthProperty)
        {
            UpdateSpacerWidth();
        }
        else if (change.Property == AmTextProperty || change.Property == PmTextProperty ||
                 change.Property == IsShowHeaderProperty)
        {
            UpdateHeader();
        }
    }

    protected override Size MeasureOverride(Size availableSize)
    {
        // An embedded date picker can supply a finite calendar height instead of a row count.
        PanelHeight = (FitToContainerHeight || !double.IsNaN(Height)) && double.IsFinite(availableSize.Height)
            ? double.PositiveInfinity
            : ItemHeight * SelectorRowCount;
        return base.MeasureOverride(availableSize);
    }

    private void UpdateSpacerWidth()
    {
        SpacerWidth = SpacerLineWidth / (this.GetPresentationSource()?.RenderScaling ?? 1d);
    }

    private void SetKeyboardColumn(int index)
    {
        if (_keyboardColumn == index)
        {
            return;
        }
        if (_keyboardColumn >= 0)
        {
            _columns[_keyboardColumn].SetKeyboardActive(false);
        }
        _keyboardColumn = index;
        if (index >= 0)
        {
            _columns[index].SetKeyboardActive(true);
        }
    }

    private void ReadSelection()
    {
        // Date pickers retain their date and TimeSpan contract at this boundary.
        var rules = new TimePickerRules(1, 1, 1, true, ClockIdentifier == ClockIdentifierType.HourClock12,
            TimeOnly.MinValue, TimeOnly.MaxValue);
        ApplyState(ViewState ?? new TimeViewState(rules, TimeOnly.FromTimeSpan(SelectedTime ?? TimeSpan.Zero), true));
    }

    private void ApplyState(TimeViewState state)
    {
        _state = state;
        if (IsSecondsVisible != state.Rules.HasSeconds || IsPeriodVisible != state.Rules.Is12Hour)
        {
            ResetKeyboardNavigation();
        }
        IsSecondsVisible = state.Rules.HasSeconds;
        IsPeriodVisible = state.Rules.Is12Hour;
        foreach (var column in _columns)
        {
            column.Configure(state);
        }
        UpdateHeader();
    }

    private void UpdateHeader()
    {
        if (IsShowHeader)
        {
            HeaderText = DateTimeUtils.FormatTimeSpan(_state.Cursor.ToTimeSpan(), _state.Rules.Is12Hour, AmText, PmText);
        }
    }

    private void HandlePreview(TimeColumnKind column, int? value)
    {
        var time = value.HasValue ? _state.Rules.Choose(_state.Cursor, column, value.Value) : null;
        HoverTimeChanged?.Invoke(this, new TimeSelectedEventArgs(time?.ToTimeSpan()));
    }

    private void HandleChoice(TimeColumnKind column, int value)
    {
        if (_state.Rules.Choose(_state.Cursor, column, value) is { } time)
        {
            if (ViewState is null)
            {
                ApplyState(new TimeViewState(_state.Rules, time, true));
            }
            TempTimeSelected?.Invoke(this, new TimeSelectedEventArgs(time.ToTimeSpan()));
        }
    }

    private void HandleSubmit(TimeColumnKind column, int value)
    {
        if (_state.Rules.Choose(_state.Cursor, column, value) is { } time)
        {
            TimeSelected?.Invoke(this, new TimeSelectedEventArgs(time.ToTimeSpan()));
        }
    }
}
