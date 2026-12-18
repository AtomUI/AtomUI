using System.Collections;
using System.Collections.Specialized;
using System.Globalization;
using AtomUI.Desktop.Controls.Internal.Calendar;
using AtomUI.Localization;
using AtomUI.Desktop.Controls.Primitives;
using AtomUI.Theme.Resources;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Data;
using Avalonia.Media;
using Avalonia.VisualTree;
using CalendarRangeBarPanelControl = AtomUI.Desktop.Controls.Internal.Calendar.CalendarRangeBarPanel;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// A desktop calendar, and the single owner of its business state: <see cref="Value" />, <see cref="Mode" /> and
/// the three public events are managed here. The date panel and the headers only submit changes.
/// </summary>
[PseudoClasses(
    CalendarRootPseudoClass.Fullscreen,
    CalendarRootPseudoClass.Mini,
    CalendarRootPseudoClass.Month,
    CalendarRootPseudoClass.Year,
    CalendarRootPseudoClass.ShowWeek)]
[TemplatePart(DateViewerPart, typeof(DateViewer))]
[TemplatePart(RangeBarPanelPart, typeof(CalendarRangeBarPanelControl))]
public partial class Calendar : TemplatedControl
{
    #region 公共属性定义

    /// <summary>
    /// Identifies the <see cref="Value" /> property.
    /// </summary>
    public static readonly StyledProperty<DateTime> ValueProperty =
        AvaloniaProperty.Register<Calendar, DateTime>(nameof(Value),
            defaultBindingMode: BindingMode.TwoWay);

    /// <summary>
    /// Identifies the <see cref="Mode" /> property.
    /// </summary>
    public static readonly StyledProperty<CalendarMode> ModeProperty =
        AvaloniaProperty.Register<Calendar, CalendarMode>(
            nameof(Mode), CalendarMode.Month, defaultBindingMode: BindingMode.TwoWay);

    /// <summary>
    /// Identifies the <see cref="Presentation" /> property.
    /// </summary>
    public static readonly StyledProperty<DateViewerPresentation> PresentationProperty =
        DateViewer.PresentationProperty.AddOwner<Calendar>(
            new StyledPropertyMetadata<DateViewerPresentation>(DateViewerPresentation.Content));

    /// <summary>
    /// Identifies the <see cref="IsWeekNumberColumnVisible" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsWeekNumberColumnVisibleProperty =
        AvaloniaProperty.Register<Calendar, bool>(nameof(IsWeekNumberColumnVisible));

    /// <summary>
    /// Identifies the <see cref="ValidRange" /> property.
    /// </summary>
    public static readonly StyledProperty<CalendarDateRange?> ValidRangeProperty =
        AvaloniaProperty.Register<Calendar, CalendarDateRange?>(nameof(ValidRange));

    /// <summary>
    /// Identifies the <see cref="DisabledDate" /> property.
    /// </summary>
    public static readonly StyledProperty<Func<DateTime, bool>?> DisabledDateProperty =
        AvaloniaProperty.Register<Calendar, Func<DateTime, bool>?>(nameof(DisabledDate));

    /// <summary>
    /// Identifies the <see cref="CellTemplate" /> property.
    /// </summary>
    public static readonly StyledProperty<IDataTemplate?> CellTemplateProperty =
        AvaloniaProperty.Register<Calendar, IDataTemplate?>(nameof(CellTemplate));

    /// <summary>
    /// Identifies the <see cref="FullCellTemplate" /> property.
    /// </summary>
    public static readonly StyledProperty<IDataTemplate?> FullCellTemplateProperty =
        AvaloniaProperty.Register<Calendar, IDataTemplate?>(nameof(FullCellTemplate));

    /// <summary>
    /// Identifies the <see cref="HeaderTemplate" /> property.
    /// </summary>
    public static readonly StyledProperty<IDataTemplate?> HeaderTemplateProperty =
        AvaloniaProperty.Register<Calendar, IDataTemplate?>(nameof(HeaderTemplate));

    /// <summary>
    /// Identifies the <see cref="RangeBars" /> property.
    /// </summary>
    public static readonly DirectProperty<Calendar, CalendarRangeBarCollection> RangeBarsProperty =
        AvaloniaProperty.RegisterDirect<Calendar, CalendarRangeBarCollection>(
            nameof(RangeBars),
            o => o.RangeBars,
            (o, v) => o.RangeBars = v);

    /// <summary>
    /// The selected value and anchor of the panel. Selecting a date keeps the current time of day and
    /// <see cref="DateTime.Kind" />. External assignments supply the complete value.
    /// Defaults to <see cref="DateTime.Today" /> taken when the instance is created.
    /// </summary>
    public DateTime Value
    {
        get => GetValue(ValueProperty);
        set => SetValue(ValueProperty, value);
    }

    /// <summary>
    /// Whether the panel shows the days of a month or the months of a year.
    /// Defaults to <see cref="CalendarMode.Month" />.
    /// </summary>
    public CalendarMode Mode
    {
        get => GetValue(ModeProperty);
        set => SetValue(ModeProperty, value);
    }

    /// <summary>
    /// The layout of the header and date grid. The default, <see cref="DateViewerPresentation.Content" />,
    /// reserves space for cell content and supports range bars in month mode.
    /// </summary>
    public DateViewerPresentation Presentation
    {
        get => GetValue(PresentationProperty);
        set => SetValue(PresentationProperty, value);
    }

    /// <summary>
    /// <c>true</c> shows a column with the week numbers beside the date grid in month mode. The default is <c>false</c>.
    /// </summary>
    public bool IsWeekNumberColumnVisible
    {
        get => GetValue(IsWeekNumberColumnVisibleProperty);
        set => SetValue(IsWeekNumberColumnVisibleProperty, value);
    }

    /// <summary>
    /// The range of dates the user may select, both ends included; dates outside it cannot be selected.
    /// <c>null</c>, the default, sets no limit.
    /// </summary>
    public CalendarDateRange? ValidRange
    {
        get => GetValue(ValidRangeProperty);
        set => SetValue(ValidRangeProperty, value);
    }

    /// <summary>
    /// A rule that returns <c>true</c> for each date the user may not select.
    /// <c>null</c>, the default, disables no date.
    /// </summary>
    public Func<DateTime, bool>? DisabledDate
    {
        get => GetValue(DisabledDateProperty);
        set => SetValue(DisabledDateProperty, value);
    }

    /// <summary>
    /// Replaces the content area of the default cell, while the default date or month value and the cell state are
    /// kept. The data context is a <see cref="CalendarCellContext" />.
    /// <c>null</c>, the default, shows the default content.
    /// </summary>
    public IDataTemplate? CellTemplate
    {
        get => GetValue(CellTemplateProperty);
        set => SetValue(CellTemplateProperty, value);
    }

    /// <summary>
    /// Replaces the complete content of a cell and takes precedence over <see cref="CellTemplate" />. Its data
    /// context is a <see cref="CalendarCellContext" />. <c>null</c>, the default, shows the default content.
    /// </summary>
    public IDataTemplate? FullCellTemplate
    {
        get => GetValue(FullCellTemplateProperty);
        set => SetValue(FullCellTemplateProperty, value);
    }

    /// <summary>
    /// Replaces the default header. Its data context is a <see cref="CalendarHeaderContext" />, which provides the
    /// commands that submit <see cref="Value" /> and <see cref="Mode" />.
    /// <c>null</c>, the default, shows the default header.
    /// </summary>
    public IDataTemplate? HeaderTemplate
    {
        get => GetValue(HeaderTemplateProperty);
        set => SetValue(HeaderTemplateProperty, value);
    }

    private CalendarRangeBarCollection _rangeBars = new();

    /// <summary>
    /// The range bars drawn above the date grid, one per continuous range of dates.
    /// They are shown only while <see cref="Presentation" /> is <see cref="DateViewerPresentation.Content" />, <see cref="Mode" /> is
    /// <see cref="CalendarMode.Month" /> and the collection is not empty.
    /// Setting <c>null</c> replaces the collection with an empty one.
    /// </summary>
    public CalendarRangeBarCollection RangeBars
    {
        get => _rangeBars;
        set
        {
            value ??= new CalendarRangeBarCollection();
            if (ReferenceEquals(_rangeBars, value))
            {
                return;
            }

            DetachRangeBarCollection();
            var oldValue = _rangeBars;
            _rangeBars = value;
            if (this.IsAttachedToVisualTree())
            {
                AttachRangeBarCollection();
            }

            RaisePropertyChanged(RangeBarsProperty, oldValue, value);
        }
    }

    #endregion

    #region 公共事件定义

    /// <summary>
    /// Raised after a user selection changed the selected date; the new value is committed before the event.
    /// Setting <see cref="Value" /> in code does not raise it.
    /// </summary>
    public event EventHandler<CalendarValueChangedEventArgs>? ValueChanged;

    /// <summary>
    /// Raised after every user selection, also when the selected date did not change.
    /// The value is committed before the event, and the event reports where the selection came from.
    /// </summary>
    public event EventHandler<CalendarSelectedEventArgs>? Selected;

    /// <summary>
    /// Raised after a user selection moved the shown panel to another month or year, or after a user switched
    /// <see cref="Mode" />. The new value or mode is committed first. It is raised before
    /// <see cref="ValueChanged" /> and <see cref="Selected" />.
    /// Setting <see cref="Value" /> or <see cref="Mode" /> in code does not raise it.
    /// </summary>
    public event EventHandler<CalendarPanelChangedEventArgs>? PanelChanged;

    #endregion

    #region 内部属性定义

    internal static readonly StyledProperty<Avalonia.Styling.ControlTheme?> DateCellThemeProperty =
        AvaloniaProperty.Register<Calendar, Avalonia.Styling.ControlTheme?>(nameof(DateCellTheme));
    internal static readonly StyledProperty<Avalonia.Styling.ControlTheme?> DatePanelThemeProperty =
        AvaloniaProperty.Register<Calendar, Avalonia.Styling.ControlTheme?>(nameof(DatePanelTheme));
    internal static readonly StyledProperty<IBrush?> FullPanelBgProperty =
        AvaloniaProperty.Register<Calendar, IBrush?>(nameof(FullPanelBg));
    internal static readonly StyledProperty<double> YearControlWidthProperty =
        AvaloniaProperty.Register<Calendar, double>(nameof(YearControlWidth));
    internal static readonly StyledProperty<double> MonthControlWidthProperty =
        AvaloniaProperty.Register<Calendar, double>(nameof(MonthControlWidth));
    internal static readonly StyledProperty<double> RangeBarHeightProperty =
        AvaloniaProperty.Register<Calendar, double>(nameof(RangeBarHeight));
    internal static readonly StyledProperty<double> RangeBarGapProperty =
        AvaloniaProperty.Register<Calendar, double>(nameof(RangeBarGap));
    internal static readonly StyledProperty<Thickness> RangeBarLabelPaddingProperty =
        AvaloniaProperty.Register<Calendar, Thickness>(nameof(RangeBarLabelPadding));
    internal static readonly StyledProperty<IDataTemplate?> DefaultDateCellTemplateProperty =
        AvaloniaProperty.Register<Calendar, IDataTemplate?>(nameof(DefaultDateCellTemplate));
    internal static readonly DirectProperty<Calendar, DateViewer?> EffectiveDateViewerProperty =
        AvaloniaProperty.RegisterDirect<Calendar, DateViewer?>(nameof(EffectiveDateViewer), calendar => calendar.EffectiveDateViewer);
    internal static readonly StyledProperty<double> EffectiveMiniContentHeightProperty =
        AvaloniaProperty.Register<Calendar, double>(nameof(EffectiveMiniContentHeight), double.NaN);
    internal static readonly StyledProperty<double> EffectiveFullCellMinHeightProperty =
        AvaloniaProperty.Register<Calendar, double>(nameof(EffectiveFullCellMinHeight), double.NaN);
    internal static readonly StyledProperty<double> EffectiveRangeBarTopOffsetProperty =
        AvaloniaProperty.Register<Calendar, double>(nameof(EffectiveRangeBarTopOffset), double.NaN);

    internal Avalonia.Styling.ControlTheme? DateCellTheme { get => GetValue(DateCellThemeProperty); set => SetValue(DateCellThemeProperty, value); }
    internal Avalonia.Styling.ControlTheme? DatePanelTheme { get => GetValue(DatePanelThemeProperty); set => SetValue(DatePanelThemeProperty, value); }
    internal IBrush? FullPanelBg { get => GetValue(FullPanelBgProperty); set => SetValue(FullPanelBgProperty, value); }
    internal double YearControlWidth { get => GetValue(YearControlWidthProperty); set => SetValue(YearControlWidthProperty, value); }
    internal double MonthControlWidth { get => GetValue(MonthControlWidthProperty); set => SetValue(MonthControlWidthProperty, value); }
    internal double RangeBarHeight { get => GetValue(RangeBarHeightProperty); set => SetValue(RangeBarHeightProperty, value); }
    internal double RangeBarGap { get => GetValue(RangeBarGapProperty); set => SetValue(RangeBarGapProperty, value); }
    internal Thickness RangeBarLabelPadding { get => GetValue(RangeBarLabelPaddingProperty); set => SetValue(RangeBarLabelPaddingProperty, value); }
    internal IDataTemplate? DefaultDateCellTemplate { get => GetValue(DefaultDateCellTemplateProperty); set => SetValue(DefaultDateCellTemplateProperty, value); }
    private DateViewer? _dateViewer;
    internal DateViewer? EffectiveDateViewer => _dateViewer;

    internal double EffectiveMiniContentHeight
    {
        get => GetValue(EffectiveMiniContentHeightProperty);
        set => SetValue(EffectiveMiniContentHeightProperty, value);
    }

    internal double EffectiveFullCellMinHeight
    {
        get => GetValue(EffectiveFullCellMinHeightProperty);
        set => SetValue(EffectiveFullCellMinHeightProperty, value);
    }

    internal double EffectiveRangeBarTopOffset
    {
        get => GetValue(EffectiveRangeBarTopOffsetProperty);
        set => SetValue(EffectiveRangeBarTopOffsetProperty, value);
    }

    #endregion

    #region 内部协作 API

    internal const string DateViewerPart = "PART_DateViewer";
    internal const string RangeBarPanelPart = "PART_RangeBarPanel";
    internal const string DefaultHeaderPart = "PART_DefaultHeader";
    internal const string CustomHeaderPart = "PART_CustomHeader";

    internal CultureInfo CurrentCulture { get; private set; } = CultureInfo.CurrentCulture;

    #endregion

    private ILanguageManager? _subscribedLanguageManager;
    private IDisposable? _dateViewerOwnerBinding;
    private CalendarRangeBarPanelControl? _rangeBarPanel;
    private CalendarHeader? _defaultHeader;
    private ContentControl? _customHeader;
    private protected ICalendarPresentationAdapter PresentationAdapter { get; init; } =
        DefaultCalendarPresentationAdapter.Instance;

    private CalendarRelayCommand? _changeValueCommand;
    private CalendarRelayCommand? _changeModeCommand;
    private readonly Dictionary<CalendarRangeBar, CalendarRangeBarAttachment> _rangeBarAttachments =
        new(ReferenceEqualityComparer.Instance);

    public Calendar()
    {
        // Install the instance default before styles are applied so they can override it and later reveal it.
        SetValue(ValueProperty, DateTime.Today, BindingPriority.Style);
    }

    /// <summary>
    /// Connects the template parts: the date viewer, the range bar panel, the default header and the custom header.
    /// The parts of an earlier call are disconnected first.
    /// Derived overrides must call the base member, otherwise no part is connected.
    /// </summary>
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);

        _dateViewer?.SetContentFactory(null);
        _dateViewer?.SetAutomationNameFactory(null);
        _dateViewer?.SetHost(null);
        _dateViewerOwnerBinding?.Dispose();
        SetAndRaise(EffectiveDateViewerProperty, ref _dateViewer, e.NameScope.Find<DateViewer>(DateViewerPart));
        _dateViewer?.SetHost(this);
        _dateViewer?.SetContentFactory(CreateDateCellContext);
        _dateViewer?.SetAutomationNameFactory(CreateDateAutomationName);
        // The Calendar supplies the panel and cell themes of its date grid, so the grid takes the Calendar's Token owner
        // (instead of the DateViewer identity): Controls[Calendar] / Controls[LunarCalendar] reach the cells. The
        // DateViewer's Own Tokens are still read from the DateViewer identity.
        _dateViewerOwnerBinding = _dateViewer is null ? null : TokenOwnerForwarding.Forward(this, _dateViewer);

        _rangeBarPanel = e.NameScope.Find<CalendarRangeBarPanelControl>(RangeBarPanelPart);
        UpdateRangeBarPanelVisibility();

        if (_defaultHeader is not null)
        {
            _defaultHeader.YearSelected -= HandleHeaderYearSelected;
            _defaultHeader.MonthSelected -= HandleHeaderMonthSelected;
            _defaultHeader.ModeSwitched -= HandleHeaderModeSwitched;
        }

        _defaultHeader = e.NameScope.Find<CalendarHeader>(DefaultHeaderPart);
        if (_defaultHeader is not null)
        {
            _defaultHeader.PresentationAdapter = PresentationAdapter;
            _defaultHeader.YearSelected += HandleHeaderYearSelected;
            _defaultHeader.MonthSelected += HandleHeaderMonthSelected;
            _defaultHeader.ModeSwitched += HandleHeaderModeSwitched;
        }

        if (_customHeader is not null)
        {
            _customHeader.Content = null;
        }

        _customHeader = e.NameScope.Find<ContentControl>(CustomHeaderPart);
        ApplyCulture();
        InvalidateRangeBars();
        UpdateRootPseudoClasses();
    }

    /// <summary>
    /// Sets the content of the custom header to a new <see cref="CalendarHeaderContext" />, or to <c>null</c> when
    /// <see cref="HeaderTemplate" /> is <c>null</c>. The context lets the template submit <see cref="Value" /> and
    /// <see cref="Mode" /> through its commands, and it is rebuilt whenever one of them changes.
    /// </summary>
    private void RefreshCustomHeaderContent()
    {
        if (_customHeader is not null)
        {
            _customHeader.Content = HeaderTemplate is null ? null : BuildHeaderContext();
        }
    }

    /// <summary>
    /// Makes this calendar the host of the date viewer and starts observing the language and <see cref="RangeBars" />.
    /// Derived overrides must call the base member for both.
    /// </summary>
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        _dateViewer?.SetHost(this);
        _dateViewer?.SetContentFactory(CreateDateCellContext);
        _dateViewer?.SetAutomationNameFactory(CreateDateAutomationName);
        AttachLanguageListener();
        AttachRangeBarCollection();
        ApplyCulture();
    }

    /// <summary>
    /// Releases the date viewer, the range bars and the language listener.
    /// Derived overrides must call the base member, otherwise the range bars and the listener stay attached.
    /// </summary>
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        _dateViewer?.SetContentFactory(null);
        _dateViewer?.SetAutomationNameFactory(null);
        _dateViewer?.SetHost(null);
        DetachRangeBarCollection();
        DetachLanguageListener();
        base.OnDetachedFromVisualTree(e);
    }

    private void AttachRangeBarCollection()
    {
        RangeBars.CollectionChanged += HandleRangeBarsCollectionChanged;
        AttachRangeBarsFromList(RangeBars);
        InvalidateRangeBars();
    }

    private void DetachRangeBarCollection()
    {
        RangeBars.CollectionChanged -= HandleRangeBarsCollectionChanged;
        DetachAllRangeBars();
    }

    private void AttachRangeBarsFromList(IList rangeBars)
    {
        for (var i = 0; i < rangeBars.Count; i++)
        {
            if (rangeBars[i] is CalendarRangeBar rangeBar)
            {
                AttachRangeBar(rangeBar);
            }
        }
    }

    private void DetachRangeBarsFromList(IList rangeBars)
    {
        for (var i = 0; i < rangeBars.Count; i++)
        {
            if (rangeBars[i] is CalendarRangeBar rangeBar)
            {
                DetachRangeBar(rangeBar);
            }
        }
    }

    private void AttachRangeBar(CalendarRangeBar rangeBar)
    {
        if (_rangeBarAttachments.TryGetValue(rangeBar, out var attachment))
        {
            attachment.ReferenceCount++;
            return;
        }

        rangeBar.PropertyChanged += HandleRangeBarPropertyChanged;
        _rangeBarAttachments.Add(rangeBar, new CalendarRangeBarAttachment(rangeBar.AttachResourceHost(this)));
    }

    private void DetachRangeBar(CalendarRangeBar rangeBar)
    {
        if (!_rangeBarAttachments.TryGetValue(rangeBar, out var attachment))
        {
            return;
        }

        attachment.ReferenceCount--;
        if (attachment.ReferenceCount > 0)
        {
            return;
        }

        rangeBar.PropertyChanged -= HandleRangeBarPropertyChanged;
        attachment.Dispose();
        _rangeBarAttachments.Remove(rangeBar);
    }

    private void DetachAllRangeBars()
    {
        foreach (var (rangeBar, attachment) in _rangeBarAttachments)
        {
            rangeBar.PropertyChanged -= HandleRangeBarPropertyChanged;
            attachment.Dispose();
        }

        _rangeBarAttachments.Clear();
    }

    private void HandleRangeBarsCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        if (e.Action == NotifyCollectionChangedAction.Reset)
        {
            DetachAllRangeBars();
            AttachRangeBarsFromList(RangeBars);
        }
        else if (e.Action != NotifyCollectionChangedAction.Move)
        {
            if (e.OldItems is not null)
            {
                DetachRangeBarsFromList(e.OldItems);
            }

            if (e.NewItems is not null)
            {
                AttachRangeBarsFromList(e.NewItems);
            }
        }

        InvalidateRangeBars();
    }

    private void HandleRangeBarPropertyChanged(object? sender, AvaloniaPropertyChangedEventArgs e)
    {
        if (e.Property == CalendarRangeBar.BackgroundProperty || e.Property == CalendarRangeBar.LabelProperty)
        {
            _rangeBarPanel?.RefreshBarAppearance();
        }
        else
        {
            _rangeBarPanel?.InvalidateRangeBars();
        }
    }

    private void InvalidateRangeBars()
    {
        UpdateRangeBarPanelVisibility();
        _rangeBarPanel?.InvalidateRangeBars();
    }

    private void UpdateRangeBarPanelVisibility()
    {
        if (_rangeBarPanel is not null)
        {
            _rangeBarPanel.IsVisible = Mode == CalendarMode.Month && Presentation == DateViewerPresentation.Content && RangeBars.Count > 0;
        }
    }

    private void AttachLanguageListener()
    {
        if (_subscribedLanguageManager is not null)
        {
            return;
        }

        var languageManager = Application.Current is { } application
            ? global::AtomUI.ApplicationExtensions.GetLanguageManager(application)
            : null;
        if (languageManager is null)
        {
            return;
        }

        languageManager.LanguageChanged += HandleLanguageChanged;
        _subscribedLanguageManager = languageManager;
    }

    private void DetachLanguageListener()
    {
        if (_subscribedLanguageManager is null)
        {
            return;
        }

        _subscribedLanguageManager.LanguageChanged -= HandleLanguageChanged;
        _subscribedLanguageManager = null;
    }

    private void HandleLanguageChanged(object? sender, LanguageChangedEventArgs e) => ApplyCulture();

    /// <summary>
    /// Resolves the culture of the current language and hands it to the date panel and the default header.
    /// Both refresh themselves. The custom header context is rebuilt as well.
    /// </summary>
    private void ApplyCulture()
    {
        var culture = Application.Current is { } application
            ? global::AtomUI.ApplicationExtensions.GetLanguageManager(application)?.Current.FormattingCulture
            : null;
        culture ??= CultureInfo.CurrentCulture;
        CurrentCulture = culture;
        _dateViewer?.RefreshHost();

        if (_defaultHeader is not null)
        {
            _defaultHeader.Culture = culture;
        }

        RefreshCustomHeaderContent();
    }

    private protected void RefreshPresentation()
    {
        _dateViewer?.RefreshContent();
        RefreshCustomHeaderContent();
    }

    private void HandleHeaderYearSelected(object? sender, DateTime target) =>
        CommitUserSelection(target, CalendarSelectSource.Year);

    private void HandleHeaderMonthSelected(object? sender, DateTime target) =>
        CommitUserSelection(target, CalendarSelectSource.Month);

    private void HandleHeaderModeSwitched(object? sender, CalendarMode mode) =>
        CommitModeChange(mode);

    /// <summary>
    /// Refreshes the date panel, the headers, the range bar panel and the root pseudo classes after
    /// <see cref="Mode" />, <see cref="Value" />, <see cref="Presentation" />, <see cref="IsWeekNumberColumnVisible" />,
    /// <see cref="ValidRange" />, <see cref="DisabledDate" /> or <see cref="HeaderTemplate" /> changed.
    /// Derived overrides must call the base member for these updates.
    /// </summary>
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == ModeProperty)
        {
            RefreshCustomHeaderContent();
            _dateViewer?.RefreshHost();
            UpdateRangeBarPanelVisibility();
            UpdateRootPseudoClasses();
        }
        else if (change.Property == ValueProperty)
        {
            RefreshCustomHeaderContent();
            if (change.GetOldValue<DateTime>().Date != Value.Date)
            {
                _dateViewer?.RefreshHost();
            }
        }
        else if (change.Property == PresentationProperty ||
                 change.Property == IsWeekNumberColumnVisibleProperty)
        {
            _dateViewer?.RefreshHost();
            UpdateRangeBarPanelVisibility();
            UpdateRootPseudoClasses();
        }
        else if (change.Property == HeaderTemplateProperty)
        {
            RefreshCustomHeaderContent();
        }
        else if (change.Property == ValidRangeProperty || change.Property == DisabledDateProperty)
        {
            _dateViewer?.RefreshHost();
        }
    }

    private void UpdateRootPseudoClasses()
    {
        PseudoClasses.Set(CalendarRootPseudoClass.Fullscreen, Presentation == DateViewerPresentation.Content);
        PseudoClasses.Set(CalendarRootPseudoClass.Mini, Presentation == DateViewerPresentation.Compact);
        PseudoClasses.Set(CalendarRootPseudoClass.Month, Mode == CalendarMode.Month);
        PseudoClasses.Set(CalendarRootPseudoClass.Year, Mode == CalendarMode.Year);
        PseudoClasses.Set(CalendarRootPseudoClass.ShowWeek, Mode == CalendarMode.Month && IsWeekNumberColumnVisible);
    }

    /// <summary>
    /// Commits a user selection: writes <see cref="Value" /> and raises <see cref="PanelChanged" />,
    /// <see cref="ValueChanged" /> and <see cref="Selected" /> in that order.
    /// <see cref="ValidRange" /> and <see cref="DisabledDate" /> are not checked here.
    /// </summary>
    /// <param name="target">
    /// The target date. The existing value supplies the time of day and kind.
    /// </param>
    /// <param name="source">
    /// Where the selection came from; <see cref="Selected" /> reports it.
    /// </param>
    private void CommitUserSelection(DateTime target, CalendarSelectSource source)
    {
        var oldValue = Value;
        SetCurrentValue(ValueProperty, oldValue.AddTicks(target.Date.Ticks - oldValue.Date.Ticks));
        // A derived calendar may constrain the requested date further. Events describe the committed selection.
        var selected = Value;
        var mode = Mode;
        var panelChanged = oldValue.Year != selected.Year ||
                           (mode == CalendarMode.Month && oldValue.Month != selected.Month);

        if (panelChanged)
        {
            PanelChanged?.Invoke(this, new CalendarPanelChangedEventArgs(selected, mode));
        }

        if (selected != oldValue)
        {
            ValueChanged?.Invoke(this, new CalendarValueChangedEventArgs(oldValue, selected));
        }

        Selected?.Invoke(this, new CalendarSelectedEventArgs(selected, source));
    }

    /// <summary>
    /// Commits a user Mode switch: writes <see cref="Mode" /> and raises <see cref="PanelChanged" /> once.
    /// <see cref="ValueChanged" /> and <see cref="Selected" /> are not raised.
    /// A switch to the current Mode does nothing.
    /// </summary>
    private void CommitModeChange(CalendarMode mode)
    {
        if (mode == Mode)
        {
            return;
        }

        SetCurrentValue(ModeProperty, mode);

        PanelChanged?.Invoke(this, new CalendarPanelChangedEventArgs(Value, mode));
    }

    /// <summary>
    /// Builds a strongly typed <see cref="CalendarHeaderContext" /> for a custom header template.
    /// The CanExecute of both commands checks the type of the parameter. <c>ChangeValueCommand</c> commits with
    /// <see cref="CalendarSelectSource.Customize" /> and applies neither <see cref="ValidRange" /> nor
    /// <see cref="DisabledDate" />: a custom header enforces them itself.
    /// The mode command accepts only <see cref="CalendarMode.Month" /> and <see cref="CalendarMode.Year" />.
    /// </summary>
    private CalendarHeaderContext BuildHeaderContext()
    {
        _changeValueCommand ??= new CalendarRelayCommand(
            execute: p => CommitUserSelection((DateTime)p!, CalendarSelectSource.Customize),
            canExecute: p => p is DateTime);

        _changeModeCommand ??= new CalendarRelayCommand(
            execute: p => CommitModeChange((CalendarMode)p!),
            canExecute: p => p is CalendarMode mode && (mode == CalendarMode.Month || mode == CalendarMode.Year));

        return PresentationAdapter.CreateHeaderContext(this, _changeValueCommand, _changeModeCommand);
    }

    private sealed class CalendarRangeBarAttachment : IDisposable
    {
        private readonly IDisposable _resourceHostAttachment;

        public int ReferenceCount { get; set; } = 1;

        public CalendarRangeBarAttachment(IDisposable resourceHostAttachment)
        {
            _resourceHostAttachment = resourceHostAttachment;
        }

        public void Dispose()
        {
            _resourceHostAttachment.Dispose();
        }
    }
}
