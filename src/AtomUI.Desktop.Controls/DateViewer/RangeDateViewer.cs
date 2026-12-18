using System.Globalization;
using AtomUI.Controls;
using AtomUI.Desktop.Controls.Internal.DateViewer;
using AtomUI.Localization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Data;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// Two side-by-side calendar panels for picking a date range: the first pick sets the start of
/// <see cref="Value" />, the second sets its end, and the second panel shows the period after the first one.
/// </summary>
public partial class RangeDateViewer : TemplatedControl, IDatePanelHost
{
    #region 公共属性定义
    /// <summary>
    /// Identifies the <see cref="Value" /> property.
    /// </summary>
    public static readonly StyledProperty<DateTimeRange?> ValueProperty = AvaloniaProperty.Register<RangeDateViewer, DateTimeRange?>(nameof(Value), defaultBindingMode: BindingMode.TwoWay, enableDataValidation: true);
    /// <summary>
    /// Identifies the <see cref="DisplayDate" /> property.
    /// </summary>
    public static readonly StyledProperty<DateTime> DisplayDateProperty = DateViewer.DisplayDateProperty.AddOwner<RangeDateViewer>();
    /// <summary>
    /// Identifies the <see cref="SelectionUnit" /> property.
    /// </summary>
    public static readonly StyledProperty<DateViewerSelectionUnit> SelectionUnitProperty = DateViewer.SelectionUnitProperty.AddOwner<RangeDateViewer>();
    /// <summary>
    /// Identifies the <see cref="Presentation" /> property.
    /// </summary>
    public static readonly StyledProperty<DateViewerPresentation> PresentationProperty = DateViewer.PresentationProperty.AddOwner<RangeDateViewer>();
    /// <summary>
    /// Identifies the <see cref="MinDate" /> property.
    /// </summary>
    public static readonly StyledProperty<DateTime?> MinDateProperty = DateViewer.MinDateProperty.AddOwner<RangeDateViewer>();
    /// <summary>
    /// Identifies the <see cref="MaxDate" /> property.
    /// </summary>
    public static readonly StyledProperty<DateTime?> MaxDateProperty = DateViewer.MaxDateProperty.AddOwner<RangeDateViewer>();
    /// <summary>
    /// Identifies the <see cref="DisabledDate" /> property.
    /// </summary>
    public static readonly StyledProperty<Func<DateTime, bool>?> DisabledDateProperty = DateViewer.DisabledDateProperty.AddOwner<RangeDateViewer>();
    /// <summary>
    /// Identifies the <see cref="FirstDayOfWeek" /> property.
    /// </summary>
    public static readonly StyledProperty<DayOfWeek?> FirstDayOfWeekProperty = DateViewer.FirstDayOfWeekProperty.AddOwner<RangeDateViewer>();
    /// <summary>
    /// Identifies the <see cref="IsWeekNumberColumnVisible" /> property.
    /// </summary>
    public static readonly StyledProperty<bool?> IsWeekNumberColumnVisibleProperty = DateViewer.IsWeekNumberColumnVisibleProperty.AddOwner<RangeDateViewer>();
    /// <summary>
    /// Identifies the <see cref="IsHeaderVisible" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsHeaderVisibleProperty = DateViewer.IsHeaderVisibleProperty.AddOwner<RangeDateViewer>();
    /// <summary>
    /// Identifies the <see cref="HeaderTemplate" /> property.
    /// </summary>
    public static readonly StyledProperty<IDataTemplate?> HeaderTemplateProperty = DateViewer.HeaderTemplateProperty.AddOwner<RangeDateViewer>();
    /// <summary>
    /// Identifies the <see cref="CellTemplate" /> property.
    /// </summary>
    public static readonly StyledProperty<IDataTemplate?> CellTemplateProperty = DateViewer.CellTemplateProperty.AddOwner<RangeDateViewer>();
    /// <summary>
    /// Identifies the <see cref="FullCellTemplate" /> property.
    /// </summary>
    public static readonly StyledProperty<IDataTemplate?> FullCellTemplateProperty = DateViewer.FullCellTemplateProperty.AddOwner<RangeDateViewer>();
    /// <summary>
    /// Identifies the <see cref="PanelKind" /> property.
    /// </summary>
    public static readonly DirectProperty<RangeDateViewer, DateViewerPanelKind> PanelKindProperty = AvaloniaProperty.RegisterDirect<RangeDateViewer, DateViewerPanelKind>(nameof(PanelKind), control => control.PanelKind);
    /// <summary>
    /// Identifies the <see cref="FocusedValue" /> property.
    /// </summary>
    public static readonly DirectProperty<RangeDateViewer, DateTime?> FocusedValueProperty = AvaloniaProperty.RegisterDirect<RangeDateViewer, DateTime?>(nameof(FocusedValue), control => control.FocusedValue);
    /// <summary>
    /// Identifies the <see cref="HoveredValue" /> property.
    /// </summary>
    public static readonly DirectProperty<RangeDateViewer, DateTime?> HoveredValueProperty = AvaloniaProperty.RegisterDirect<RangeDateViewer, DateTime?>(nameof(HoveredValue), control => control.HoveredValue);
    /// <summary>
    /// The selected date range. One pick sets <see cref="DateTimeRange.Start" /> and clears
    /// <see cref="DateTimeRange.End" />; the next pick sets the end and orders the two dates, and the pick after
    /// that starts a new range. When only one endpoint is set, the next pick completes the range.
    /// <see langword="null" />, the default, means that nothing is selected.
    /// The default binding mode is <see cref="BindingMode.TwoWay" /> and data validation is enabled.
    /// </summary>
    public DateTimeRange? Value { get => GetValue(ValueProperty); set => SetValue(ValueProperty, value); }
    /// <summary>
    /// The date that anchors the first panel; the second panel shows the period that follows it.
    /// Navigation inside the viewer moves it together with <see cref="PanelKind" />. It starts at today.
    /// Bindings to it default to <see cref="BindingMode.TwoWay" />.
    /// </summary>
    public DateTime DisplayDate { get => GetValue(DisplayDateProperty); set => SetValue(DisplayDateProperty, value); }
    /// <summary>
    /// What a pick selects: a day, a week, a month, a quarter or a year. It also decides the panel in which picks
    /// select; a change of the unit resets <see cref="PanelKind" /> to that panel. The default is a day.
    /// </summary>
    public DateViewerSelectionUnit SelectionUnit { get => GetValue(SelectionUnitProperty); set => SetValue(SelectionUnitProperty, value); }
    /// <summary>
    /// How the cells of both panels are laid out. <see cref="DateViewerPresentation.Compact" />, the default, keeps
    /// fixed-size cells as in a calendar; <see cref="DateViewerPresentation.Content" /> leaves room for cell content.
    /// </summary>
    public DateViewerPresentation Presentation { get => GetValue(PresentationProperty); set => SetValue(PresentationProperty, value); }
    /// <summary>
    /// The earliest date a cell may show; the boundary date itself is not disabled.
    /// Earlier cells are disabled, and the panels cannot be navigated to a period before the one that contains it.
    /// <see langword="null" />, the default, leaves the range open at this side.
    /// </summary>
    public DateTime? MinDate { get => GetValue(MinDateProperty); set => SetValue(MinDateProperty, value); }
    /// <summary>
    /// The latest date a cell may show; the boundary date itself is not disabled.
    /// Later cells are disabled, and the panels cannot be navigated to a period after the one that contains it.
    /// <see langword="null" />, the default, leaves the range open at this side.
    /// </summary>
    public DateTime? MaxDate { get => GetValue(MaxDateProperty); set => SetValue(MaxDateProperty, value); }
    /// <summary>
    /// A predicate that receives the date of a cell and returns <see langword="true" /> to disable the cell.
    /// It applies in addition to <see cref="MinDate" /> and <see cref="MaxDate" />. <see langword="null" />, the
    /// default, disables nothing.
    /// </summary>
    public Func<DateTime, bool>? DisabledDate { get => GetValue(DisabledDateProperty); set => SetValue(DisabledDateProperty, value); }
    /// <summary>
    /// The weekday that starts each week row of the date panels. <see langword="null" />, the default, uses the first
    /// day of the week of the current culture.
    /// </summary>
    public DayOfWeek? FirstDayOfWeek { get => GetValue(FirstDayOfWeekProperty); set => SetValue(FirstDayOfWeekProperty, value); }
    /// <summary>
    /// Shows a column of week numbers in front of each date panel. The default, <see langword="null" />,
    /// shows the column only for <see cref="DateViewerSelectionUnit.Week" />. An explicit value overrides that choice.
    /// </summary>
    public bool? IsWeekNumberColumnVisible { get => GetValue(IsWeekNumberColumnVisibleProperty); set => SetValue(IsWeekNumberColumnVisibleProperty, value); }
    /// <summary>
    /// Shows the headers above the panels, whether they show the default navigation or the content of
    /// <see cref="HeaderTemplate" />. The default is <see langword="true" />.
    /// </summary>
    public bool IsHeaderVisible { get => GetValue(IsHeaderVisibleProperty); set => SetValue(IsHeaderVisibleProperty, value); }
    /// <summary>
    /// A template for custom header content. It replaces the default navigation of both panels while it is set.
    /// Each header passes its own <see cref="DateViewerHeaderContext" />, which exposes the state and the
    /// navigation of that panel. <see langword="null" />, the default, shows the default navigation.
    /// </summary>
    public IDataTemplate? HeaderTemplate { get => GetValue(HeaderTemplateProperty); set => SetValue(HeaderTemplateProperty, value); }
    /// <summary>
    /// A template for extra content shown below the date in every cell of both panels. Its data context is the
    /// <c>DateViewerCellContext</c> of the cell, which exposes the cell state. <see langword="null" />, the
    /// default, shows the date alone.
    /// </summary>
    public IDataTemplate? CellTemplate { get => GetValue(CellTemplateProperty); set => SetValue(CellTemplateProperty, value); }
    /// <summary>
    /// A template that replaces the whole content of every cell of both panels. It takes precedence over
    /// <see cref="CellTemplate" />. <see langword="null" />, the default, shows the default cell: the date and,
    /// when <see cref="CellTemplate" /> is set, its content.
    /// </summary>
    public IDataTemplate? FullCellTemplate { get => GetValue(FullCellTemplateProperty); set => SetValue(FullCellTemplateProperty, value); }

    private IDatePanelHost? _host;
    private DateViewerPanelKind _panelKind;

    /// <summary>
    /// The kind that both panels show, as a <see cref="DateViewerPanelKind" /> value. Navigation inside the viewer
    /// changes it, and a change of <see cref="SelectionUnit" /> resets it to the panel in which picks select.
    /// </summary>
    public DateViewerPanelKind PanelKind => _host?.ReadInput().PanelKind ?? _panelKind;
    /// <summary>
    /// The date of the cell that keyboard navigation is positioned on. It moves with keyboard navigation and starts
    /// at the start of <see cref="Value" />, or at <see cref="DisplayDate" /> when nothing is selected.
    /// </summary>
    public DateTime? FocusedValue => PanelSession?.FocusedValue;
    /// <summary>
    /// The date of the cell under the pointer, or <see langword="null" /> while no cell is hovered.
    /// </summary>
    public DateTime? HoveredValue => PanelSession?.HoveredValue;
    #endregion

    #region 公共事件定义
    /// <summary>
    /// Raised after a pick changed <see cref="Value" />: the new range is committed and the panels are updated.
    /// A pick that results in the same range, and an assignment to <see cref="Value" />, do not raise it.
    /// </summary>
    public event EventHandler<RangeDateViewerValueChangedEventArgs>? ValueChanged;
    /// <summary>
    /// Raised after a pick that produces a selection, also when the range stays the same.
    /// <see cref="ValueChanged" /> is raised first when the range did change.
    /// </summary>
    public event EventHandler<RangeDateViewerSelectedEventArgs>? Selected;
    /// <summary>
    /// Raised after navigation moved the panels to another period or kind, once <see cref="DisplayDate" /> and
    /// <see cref="PanelKind" /> are updated.
    /// Navigation covers the header buttons and picks of month, quarter or year cells while the selection unit
    /// is finer. A change of <see cref="SelectionUnit" /> that resets the kind does not raise it.
    /// </summary>
    public event EventHandler<DateViewerPanelChangedEventArgs>? PanelChanged;
    /// <summary>
    /// Raised when the date under the pointer in a panel changes. The event argument carries the new date, or
    /// <see langword="null" /> when no cell is hovered.
    /// </summary>
    public event EventHandler<DateViewerHoveredValueChangedEventArgs>? HoveredValueChanged;
    #endregion

    #region 内部属性定义
    internal static readonly StyledProperty<Avalonia.Styling.ControlTheme?> PanelThemeProperty = DateViewer.PanelThemeProperty.AddOwner<RangeDateViewer>();
    internal static readonly StyledProperty<IDataTemplate?> DefaultFullCellTemplateProperty = DateViewer.DefaultFullCellTemplateProperty.AddOwner<RangeDateViewer>();
    internal static readonly StyledProperty<Avalonia.Styling.ControlTheme?> CellThemeProperty = DateViewer.CellThemeProperty.AddOwner<RangeDateViewer>();
    internal static readonly DirectProperty<RangeDateViewer, DatePanelSession> PanelSessionProperty = AvaloniaProperty.RegisterDirect<RangeDateViewer, DatePanelSession>(nameof(PanelSession), control => control.PanelSession);
    internal static readonly DirectProperty<RangeDateViewer, DateViewerHeaderContext?> HeaderContextProperty = AvaloniaProperty.RegisterDirect<RangeDateViewer, DateViewerHeaderContext?>(nameof(HeaderContext), control => control.HeaderContext);
    internal static readonly DirectProperty<RangeDateViewer, DateViewerHeaderContext?> SecondaryHeaderContextProperty =
        AvaloniaProperty.RegisterDirect<RangeDateViewer, DateViewerHeaderContext?>(nameof(SecondaryHeaderContext), control => control.SecondaryHeaderContext);
    internal static readonly StyledProperty<double> PanelSpacingProperty =
        AvaloniaProperty.Register<RangeDateViewer, double>(nameof(PanelSpacing), double.NaN);

    internal Avalonia.Styling.ControlTheme? PanelTheme { get => GetValue(PanelThemeProperty); set => SetValue(PanelThemeProperty, value); }
    internal IDataTemplate? DefaultFullCellTemplate { get => GetValue(DefaultFullCellTemplateProperty); set => SetValue(DefaultFullCellTemplateProperty, value); }
    internal Avalonia.Styling.ControlTheme? CellTheme { get => GetValue(CellThemeProperty); set => SetValue(CellThemeProperty, value); }
    internal DatePanelSession PanelSession { get; }
    private DateViewerHeaderContext? _headerContext;
    internal DateViewerHeaderContext? HeaderContext => _headerContext;
    private DateViewerHeaderContext? _secondaryHeaderContext;
    internal DateViewerHeaderContext? SecondaryHeaderContext => _secondaryHeaderContext;
    internal double PanelSpacing { get => GetValue(PanelSpacingProperty); set => SetValue(PanelSpacingProperty, value); }
    #endregion

    #region 内部协作 API
    internal void SetHost(IDatePanelHost? host)
    {
        if (ReferenceEquals(_host, host))
        {
            return;
        }

        var oldKind = PanelKind;
        _host = host;
        PanelSession.ResetInteraction();
        RaisePropertyChanged(PanelKindProperty, oldKind, PanelKind);
    }

    internal void RefreshHost()
    {
        var oldKind = PanelSession.Input.PanelKind;
        PanelSession.UpdateInput();
        RaisePropertyChanged(PanelKindProperty, oldKind, PanelKind);
    }
    #endregion

    private CultureInfo _culture = CultureInfo.CurrentCulture;
    private ILanguageManager? _languageManager;

    public RangeDateViewer()
    {
        SetCurrentValue(DisplayDateProperty, DateTime.Today);
        PanelSession = new DatePanelSession(this);
        PanelSession.Changed += OnSessionChanged;
        RefreshHeaderContext();
    }

    /// <summary>
    /// Calls the base member, then keeps the panels in step with the change: a changed <see cref="SelectionUnit" />
    /// resets <see cref="PanelKind" /> to the panel of the unit, a changed <see cref="Value" /> decides which part of
    /// the range the next pick sets, and a change of a property that feeds the panels refreshes them.
    /// An override must call this member to keep these updates.
    /// </summary>
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == SelectionUnitProperty)
        {
            var old = _panelKind;
            _panelKind = DateViewer.TargetPanel(SelectionUnit);
            RaisePropertyChanged(PanelKindProperty, old, _panelKind);
        }

        if (change.Property == ValueProperty || change.Property == DisplayDateProperty || change.Property == SelectionUnitProperty ||
            change.Property == MinDateProperty || change.Property == MaxDateProperty || change.Property == DisabledDateProperty ||
            change.Property == FirstDayOfWeekProperty || change.Property == IsWeekNumberColumnVisibleProperty)
        {
            PanelSession?.UpdateInput();
        }
    }

    /// <summary>
    /// Calls the base member, then adopts the formatting culture of the language manager, subscribes to
    /// its language changes and refreshes the panels.
    /// An override must call this member for the panels to follow language changes.
    /// </summary>
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        _languageManager = Application.Current is { } application ? global::AtomUI.ApplicationExtensions.GetLanguageManager(application) : null;
        if (_languageManager is not null)
        {
            _languageManager.LanguageChanged += OnLanguageChanged;
            _culture = _languageManager.Current.FormattingCulture;
        }
        PanelSession.UpdateInput();
    }

    /// <summary>
    /// Unsubscribes from the language manager, then calls the base member.
    /// An override must call this member to release the language subscription.
    /// </summary>
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        if (_languageManager is not null)
        {
            _languageManager.LanguageChanged -= OnLanguageChanged;
        }

        _languageManager = null;
        base.OnDetachedFromVisualTree(e);
    }

    #region 实现 IDatePanelHost 接口
    DatePanelInput IDatePanelHost.ReadInput() => _host?.ReadInput() ?? new()
    {
        DisplayDate = DisplayDate, PanelKind = _panelKind, SelectionUnit = SelectionUnit,
        Range = Value, PanelCount = 2, IsRangeSelection = true,
        ActiveRangePart = Value is { Start: not null, End: null } ? DateRangeActivePart.End : DateRangeActivePart.Start,
        Today = DateTime.Today, Culture = _culture, FirstDayOfWeek = FirstDayOfWeek,
        IsWeekNumberColumnVisible = IsWeekNumberColumnVisible ?? SelectionUnit == DateViewerSelectionUnit.Week,
        MinDate = MinDate, MaxDate = MaxDate, DisabledDate = DisabledDate
    };

    void IDatePanelHost.NavigateTo(DateTime displayDate, DateViewerPanelKind panelKind)
    {
        if (_host is { } host)
        {
            host.NavigateTo(displayDate, panelKind);
            return;
        }

        var old = _panelKind;
        var oldAnchor = DatePanelAlgorithms.GetPanelAnchor(DisplayDate, old);
        _panelKind = panelKind;
        SetCurrentValue(DisplayDateProperty, displayDate);
        if (old != _panelKind)
        {
            PanelSession.UpdateInput();
            RaisePropertyChanged(PanelKindProperty, old, _panelKind);
        }

        if (old != _panelKind || oldAnchor != DatePanelAlgorithms.GetPanelAnchor(DisplayDate, _panelKind))
        {
            PanelChanged?.Invoke(this, new DateViewerPanelChangedEventArgs(DisplayDate, _panelKind));
        }
    }

    void IDatePanelHost.Activate(DateCellSelection selection)
    {
        if (_host is { } host)
        {
            host.Activate(selection);
            return;
        }

        if (PanelSession.Input.PanelKind != DateViewer.TargetPanel(SelectionUnit))
        {
            ((IDatePanelHost)this).NavigateTo(selection.Value, DateViewer.NextPanel(PanelSession.Input.PanelKind, SelectionUnit));
            return;
        }

        var old = Value;
        var firstDay = FirstDayOfWeek ?? DatePanelAlgorithms.GetWeekFirstDay(_culture);
        var value = DatePanelAlgorithms.Normalize(selection.Value, SelectionUnit, firstDay);
        var fixedEndpoint = old switch
        {
            { Start: { } start, End: null } => start,
            { Start: null, End: { } end } => end,
            _ => (DateTime?)null
        };
        DateTimeRange result;
        if (fixedEndpoint is { } endpoint)
        {
            var other = DatePanelAlgorithms.Normalize(endpoint, SelectionUnit, firstDay);
            result = other <= value ? new DateTimeRange(other, value) : new DateTimeRange(value, other);
        }
        else
        {
            result = new DateTimeRange(value, null);
        }

        SetCurrentValue(ValueProperty, result);
        if (old != result)
        {
            ValueChanged?.Invoke(this, new RangeDateViewerValueChangedEventArgs(old, result));
        }

        Selected?.Invoke(this, new RangeDateViewerSelectedEventArgs(result, value, SelectionUnit));
    }

    void IDatePanelHost.Preview(DateTime? value)
    {
        if (_host is { } host)
        {
            host.Preview(value);
        }
        else
        {
            HoveredValueChanged?.Invoke(this, new DateViewerHoveredValueChangedEventArgs(value));
        }
    }
    #endregion

    private void OnLanguageChanged(object? sender, LanguageChangedEventArgs e)
    {
        _culture = _languageManager?.Current.FormattingCulture ?? CultureInfo.CurrentCulture;
        PanelSession.UpdateInput();
    }

    private void OnSessionChanged(DatePanelSession session, DatePanelInput previous)
    {
        var input = session.Input;
        if (previous.FocusedValue != input.FocusedValue)
        {
            RaisePropertyChanged(FocusedValueProperty, previous.FocusedValue, input.FocusedValue);
        }

        if (previous.HoveredValue != input.HoveredValue)
        {
            RaisePropertyChanged(HoveredValueProperty, previous.HoveredValue, input.HoveredValue);
        }

        RefreshHeaderContext(previous);
    }

    private void RefreshHeaderContext(DatePanelInput? previous = null)
    {
        var input = PanelSession.Input;
        if (DateViewerHeaderContext.IsCurrent(previous, input))
        {
            return;
        }

        PseudoClasses.Set(":single-panel", input.PanelCount == 1);
        SetAndRaise(SecondaryHeaderContextProperty, ref _secondaryHeaderContext,
            input.PanelCount == 2 ? DateViewerHeaderContext.Create(PanelSession, 1) : null);
        SetAndRaise(HeaderContextProperty, ref _headerContext, DateViewerHeaderContext.Create(PanelSession));
    }
}
