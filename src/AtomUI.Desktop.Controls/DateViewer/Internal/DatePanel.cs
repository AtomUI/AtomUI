using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.VisualTree;
using Avalonia.Automation;
using AtomUI.Desktop.Controls.Localization;
using AtomUI.Controls;
using AtomUI.Utils;
using Avalonia.Input.Raw;
using Avalonia.Media;
using AvaloniaGrid = Avalonia.Controls.Grid;
using DateViewerControl = AtomUI.Desktop.Controls.DateViewer;

namespace AtomUI.Desktop.Controls.Internal.DateViewer;

/// <summary>
/// One realized grid consuming a shared interaction session.
/// </summary>
internal sealed class DatePanel : TemplatedControl
{
    #region 公共属性定义
    public static readonly StyledProperty<DatePanelSession?> SessionProperty =
        AvaloniaProperty.Register<DatePanel, DatePanelSession?>(nameof(Session));
    public static readonly StyledProperty<int> PanelIndexProperty =
        AvaloniaProperty.Register<DatePanel, int>(nameof(PanelIndex));
    public static readonly StyledProperty<IDataTemplate?> CellTemplateProperty = DateViewerControl.CellTemplateProperty.AddOwner<DatePanel>();
    public static readonly StyledProperty<IDataTemplate?> FullCellTemplateProperty = DateViewerControl.FullCellTemplateProperty.AddOwner<DatePanel>();
    public static readonly StyledProperty<DateViewerPresentation> PresentationProperty = DateViewerControl.PresentationProperty.AddOwner<DatePanel>();
    public static readonly StyledProperty<IDataTemplate?> DefaultFullCellTemplateProperty = DateViewerControl.DefaultFullCellTemplateProperty.AddOwner<DatePanel>();
    public static readonly StyledProperty<Avalonia.Styling.ControlTheme?> CellThemeProperty = DateViewerControl.CellThemeProperty.AddOwner<DatePanel>();
    public static readonly StyledProperty<TextAlignment> WeekHeaderTextAlignmentProperty =
        AvaloniaProperty.Register<DatePanel, TextAlignment>(nameof(WeekHeaderTextAlignment), TextAlignment.Center);
    public static readonly StyledProperty<double> WeekHeaderMinHeightProperty =
        AvaloniaProperty.Register<DatePanel, double>(nameof(WeekHeaderMinHeight));
    public static readonly StyledProperty<Thickness> WeekHeaderPaddingProperty =
        AvaloniaProperty.Register<DatePanel, Thickness>(nameof(WeekHeaderPadding));
    public static readonly StyledProperty<double> WeekHeaderHeightProperty =
        AvaloniaProperty.Register<DatePanel, double>(nameof(WeekHeaderHeight));
    public static readonly StyledProperty<FontWeight> WeekHeaderFontWeightProperty =
        AvaloniaProperty.Register<DatePanel, FontWeight>(nameof(WeekHeaderFontWeight), FontWeight.Normal);

    public DatePanelSession? Session
    {
        get => GetValue(SessionProperty);
        set => SetValue(SessionProperty, value);
    }

    public int PanelIndex
    {
        get => GetValue(PanelIndexProperty);
        set => SetValue(PanelIndexProperty, value);
    }
    public IDataTemplate? CellTemplate { get => GetValue(CellTemplateProperty); set => SetValue(CellTemplateProperty, value); }
    public IDataTemplate? FullCellTemplate { get => GetValue(FullCellTemplateProperty); set => SetValue(FullCellTemplateProperty, value); }
    public DateViewerPresentation Presentation { get => GetValue(PresentationProperty); set => SetValue(PresentationProperty, value); }
    public IDataTemplate? DefaultFullCellTemplate { get => GetValue(DefaultFullCellTemplateProperty); set => SetValue(DefaultFullCellTemplateProperty, value); }
    public Avalonia.Styling.ControlTheme? CellTheme { get => GetValue(CellThemeProperty); set => SetValue(CellThemeProperty, value); }
    public TextAlignment WeekHeaderTextAlignment { get => GetValue(WeekHeaderTextAlignmentProperty); set => SetValue(WeekHeaderTextAlignmentProperty, value); }
    public double WeekHeaderMinHeight { get => GetValue(WeekHeaderMinHeightProperty); set => SetValue(WeekHeaderMinHeightProperty, value); }
    public Thickness WeekHeaderPadding { get => GetValue(WeekHeaderPaddingProperty); set => SetValue(WeekHeaderPaddingProperty, value); }
    /// <summary>
    /// The week-day row's minimum height with the names centered in it; 0 falls back to
    /// <see cref="WeekHeaderMinHeight" />.
    /// </summary>
    public double WeekHeaderHeight { get => GetValue(WeekHeaderHeightProperty); set => SetValue(WeekHeaderHeightProperty, value); }
    public FontWeight WeekHeaderFontWeight { get => GetValue(WeekHeaderFontWeightProperty); set => SetValue(WeekHeaderFontWeightProperty, value); }
    #endregion

    #region 内部属性定义
    internal static readonly StyledProperty<double> StandardRowHeightProperty =
        AvaloniaProperty.Register<DatePanel, double>(nameof(StandardRowHeight));

    // Cell presentation set by the owning viewer's theme from its Token; the pooled cells read them from their panel.
    internal static readonly StyledProperty<CornerRadius> CellCornerRadiusProperty =
        AvaloniaProperty.Register<DatePanel, CornerRadius>(nameof(CellCornerRadius));
    internal static readonly StyledProperty<IBrush?> CellTodayBgProperty =
        AvaloniaProperty.Register<DatePanel, IBrush?>(nameof(CellTodayBg));
    internal static readonly StyledProperty<IBrush?> CellTodayColorProperty =
        AvaloniaProperty.Register<DatePanel, IBrush?>(nameof(CellTodayColor));
    internal static readonly StyledProperty<IBrush?> CellTodayBorderColorProperty =
        AvaloniaProperty.Register<DatePanel, IBrush?>(nameof(CellTodayBorderColor));

    /// <summary>
    /// Standard cell row height used in <see cref="DateViewerPresentation.Compact" /> to preserve a six-row body height
    /// across date, month, year and decade panels; 0 leaves the panel to measure from its active rows only.
    /// </summary>
    internal double StandardRowHeight { get => GetValue(StandardRowHeightProperty); set => SetValue(StandardRowHeightProperty, value); }
    internal CornerRadius CellCornerRadius { get => GetValue(CellCornerRadiusProperty); set => SetValue(CellCornerRadiusProperty, value); }
    internal IBrush? CellTodayBg { get => GetValue(CellTodayBgProperty); set => SetValue(CellTodayBgProperty, value); }
    internal IBrush? CellTodayColor { get => GetValue(CellTodayColorProperty); set => SetValue(CellTodayColorProperty, value); }
    internal IBrush? CellTodayBorderColor { get => GetValue(CellTodayBorderColorProperty); set => SetValue(CellTodayBorderColorProperty, value); }

    #endregion

    #region 内部协作 API
    internal event EventHandler? GeometryChanged;

    internal IReadOnlyList<DateCellLayout> GetCellLayouts() => _layouts;

    internal IEnumerable<DateViewerCell> GetRealizedCells() => _pool.Where(cell => cell.Model is not null);
    #endregion

    private AvaloniaGrid? _headers;
    private AvaloniaGrid? _cells;
    private DatePanelSession? _subscribedSession;
    private readonly List<DateViewerCell> _pool = new();
    private IReadOnlyList<DateCellLayout> _layouts = Array.Empty<DateCellLayout>();
    private IDisposable? _pointerSubscription;
    private DatePanelModel? _realizedModel;

    static DatePanel()
    {
        AffectsMeasure<DatePanel>(
            StandardRowHeightProperty,
            WeekHeaderHeightProperty,
            WeekHeaderMinHeightProperty,
            PresentationProperty);
    }

    public DatePanel() => Focusable = true;

    protected override Avalonia.Automation.Peers.AutomationPeer OnCreateAutomationPeer() => new DatePanelAutomationPeer(this);

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        ReleaseCells();
        base.OnApplyTemplate(e);
        _headers = e.NameScope.Find<AvaloniaGrid>("PART_WeekHeader");
        _cells = e.NameScope.Find<AvaloniaGrid>("PART_CellHost");
        if (this.IsAttachedToVisualTree())
        {
            SubscribeSession();
            Realize();
        }
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        _pointerSubscription?.Dispose();
        _pointerSubscription = (AvaloniaLocator.Current.GetService(typeof(IInputManager)) as IInputManager)?.Process.Subscribe(HandleRawPointer);
        SubscribeSession();
        Realize();
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        _pointerSubscription?.Dispose();
        _pointerSubscription = null;
        Session?.Apply(new DatePanelAction.Hover(null));
        UnsubscribeSession();
        ReleaseCells();
        base.OnDetachedFromVisualTree(e);
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == SessionProperty)
        {
            UnsubscribeSession();
            ReleaseCells();
            if (this.IsAttachedToVisualTree())
            {
                SubscribeSession();
            }

            Realize();
        }
        else if (change.Property == PanelIndexProperty || change.Property == CellTemplateProperty ||
                 change.Property == FullCellTemplateProperty || change.Property == DefaultFullCellTemplateProperty ||
                 change.Property == CellThemeProperty || change.Property == PresentationProperty ||
                 change.Property == WeekHeaderTextAlignmentProperty || change.Property == WeekHeaderMinHeightProperty ||
                 change.Property == WeekHeaderPaddingProperty || change.Property == WeekHeaderHeightProperty ||
                 change.Property == WeekHeaderFontWeightProperty)
        {
            Realize();
        }
    }

    protected override Size MeasureOverride(Size availableSize)
    {
        var desired = base.MeasureOverride(availableSize);
        var standardBodyHeight = GetCompactStandardBodyHeight();
        if (standardBodyHeight > desired.Height)
        {
            var targetHeight = Math.Min(standardBodyHeight, availableSize.Height);
            if (targetHeight > desired.Height)
            {
                return desired.WithHeight(targetHeight);
            }
        }

        return desired;
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        var result = base.ArrangeOverride(finalSize);
        var layouts = _pool.Where(cell => cell.Model?.Value is not null)
            .Select(cell => new DateCellLayout(cell.Model!.Value!.Value, cell.Model.Kind, cell.Model.Row, cell.Model.Column,
                new Rect(default, cell.Bounds.Size).TransformToAABB(cell.TransformToVisual(this) ?? Matrix.Identity))).ToArray();
        if (!_layouts.SequenceEqual(layouts))
        {
            _layouts = layouts;
            GeometryChanged?.Invoke(this, EventArgs.Empty);
        }
        return result;
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        if (e.Handled || Session is null || !IsEffectivelyEnabled)
        {
            return;
        }

        var source = e.Source as Visual;
        var sourceCell = source as DateViewerCell ?? source?.GetVisualAncestors().OfType<DateViewerCell>().FirstOrDefault();
        if (sourceCell?.IsNestedInput(e.Source) == true)
        {
            return;
        }

        var isRtl = FlowDirection == FlowDirection.RightToLeft;
        var direction = e.Key switch
        {
            Key.Left => isRtl ? DateFocusDirection.Right : DateFocusDirection.Left,
            Key.Right => isRtl ? DateFocusDirection.Left : DateFocusDirection.Right,
            Key.Up => DateFocusDirection.Up,
            Key.Down => DateFocusDirection.Down,
            _ => (DateFocusDirection?)null
        };
        if (direction is { } movement)
        {
            var previous = Session.FocusedValue;
            Session.Apply(new DatePanelAction.MoveFocus(movement));
            e.Handled = previous != Session.FocusedValue;
        }
    }

    protected override void OnGotFocus(FocusChangedEventArgs e)
    {
        base.OnGotFocus(e);
        if (ReferenceEquals(e.Source, this))
        {
            OnFocusRequested(this, EventArgs.Empty);
        }
    }

    protected override void OnPointerMoved(PointerEventArgs e)
    {
        base.OnPointerMoved(e);
        if (Session is not { } session || _cells is null)
        {
            return;
        }

        var point = e.GetPosition(_cells);
        var hit = _cells.Children.OfType<DateViewerCell>().FirstOrDefault(cell => cell.Bounds.Contains(point));
        if (hit?.Model is { Value: { } value, IsDisabled: false })
        {
            session.Apply(new DatePanelAction.Hover(value));
        }
        else
        {
            session.Apply(new DatePanelAction.Hover(null));
        }
    }

    private void SubscribeSession()
    {
        if (ReferenceEquals(_subscribedSession, Session))
        {
            return;
        }

        UnsubscribeSession();
        _subscribedSession = Session;
        if (_subscribedSession is not null)
        {
            _subscribedSession.ConnectPanel(this);
            _subscribedSession.Changed += OnSessionChanged;
            _subscribedSession.FocusRequested += OnFocusRequested;
        }
    }

    private void UnsubscribeSession()
    {
        if (_subscribedSession is null)
        {
            return;
        }

        _subscribedSession.Changed -= OnSessionChanged;
        _subscribedSession.FocusRequested -= OnFocusRequested;
        _subscribedSession.DisconnectPanel(this);
        _subscribedSession = null;
    }

    private void OnSessionChanged(DatePanelSession session, DatePanelInput _)
    {
        if (!ReferenceEquals(session, _subscribedSession) || _realizedModel is null ||
            PanelIndex < 0 || PanelIndex >= session.Models.Count)
        {
            Realize();
            return;
        }

        var model = session.Models[PanelIndex];
        // State projections share the grid and its header list. A new topology needs the full layout pass.
        if (!ReferenceEquals(_realizedModel.ColumnHeaders, model.ColumnHeaders) ||
            _realizedModel.Kind != model.Kind || _realizedModel.Anchor != model.Anchor)
        {
            Realize();
            return;
        }

        for (var index = 0; index < model.Cells.Count; index++)
        {
            var cell = _pool[index];
            var state = model.Cells[index];
            if (!ReferenceEquals(cell.Model, state) || cell.ContentRevision != session.ContentRevision)
            {
                cell.Bind(session, state);
            }
        }

        _realizedModel = model;
    }

    private void OnFocusRequested(object? sender, EventArgs e)
    {
        var target = _pool.FirstOrDefault(cell => cell.Model is { IsFocusable: true, IsFocused: true });
        target?.Focus(NavigationMethod.Directional);
    }

    private void Realize()
    {
        if (_cells is null || !this.IsAttachedToVisualTree())
        {
            return;
        }

        if (Session is not { } session || PanelIndex < 0 || PanelIndex >= session.Models.Count)
        {
            ReleaseCells();
            return;
        }
        var model = session.Models[PanelIndex];
        var panelKindChanged = _realizedModel?.Kind != model.Kind;
        _realizedModel = model;
        ConfigureGrid(_cells, model.Rows, model.Columns);
        if (_headers is not null)
        {
            _headers.IsVisible = model.ColumnHeaders.Count > 0;
            ConfigureGrid(_headers, 1, model.Columns);
            var rowMinHeight = WeekHeaderHeight > 0 ? WeekHeaderHeight : WeekHeaderMinHeight;
            if (!MathUtils.AreClose(_headers.MinHeight, rowMinHeight))
            {
                _headers.SetCurrentValue(MinHeightProperty, rowMinHeight);
            }
            while (_headers.Children.Count > model.ColumnHeaders.Count)
            {
                _headers.Children.RemoveAt(_headers.Children.Count - 1);
            }

            while (_headers.Children.Count < model.ColumnHeaders.Count)
            {
                _headers.Children.Add(new TextBlock { VerticalAlignment = VerticalAlignment.Center });
            }

            for (var index = 0; index < model.ColumnHeaders.Count; index++)
            {
                var header = (TextBlock)_headers.Children[index];
                // Runtime-created headers have no TemplatedParent, so ControlTheme cannot select them through /template/.
                // The theme sets these metrics on DatePanel; the panel applies them to its pooled headers.
                if (header.TextAlignment != WeekHeaderTextAlignment)
                {
                    header.SetCurrentValue(TextBlock.TextAlignmentProperty, WeekHeaderTextAlignment);
                }

                // Keep the row height on _headers so each TextBlock measures to its natural text height and
                // VerticalAlignment.Center centers the weekday labels symmetrically inside the row.
                if (!MathUtils.AreClose(header.MinHeight, 0d))
                {
                    header.SetCurrentValue(MinHeightProperty, 0d);
                }

                if (header.FontWeight != WeekHeaderFontWeight)
                {
                    header.SetCurrentValue(TextBlock.FontWeightProperty, WeekHeaderFontWeight);
                }

                if (header.Padding != WeekHeaderPadding)
                {
                    header.SetCurrentValue(TextBlock.PaddingProperty, WeekHeaderPadding);
                }

                header.Text = model.ColumnHeaders[index];
                var automationName = index == 0 && model.ColumnHeaders[index].Length == 0
                    ? GetWeekAutomationName() : null;
                AutomationProperties.SetName(_headers.Children[index], automationName);
                AvaloniaGrid.SetColumn(_headers.Children[index], index);
            }
        }

        // Model positions include the optional week column and quarter topology;
        // a bounded pool keeps all runtime cells under this single grid owner.
        while (_pool.Count < model.Cells.Count)
        {
            _pool.Add(new DateViewerCell());
        }

        var layoutValuesChanged = _cells.Children.Count != model.Cells.Count;
        for (var index = _cells.Children.Count - 1; index >= model.Cells.Count; index--)
        {
            ((DateViewerCell)_cells.Children[index]).Unbind();
            _cells.Children.RemoveAt(index);
        }
        for (var index = 0; index < model.Cells.Count; index++)
        {
            var cell = _pool[index];
            var state = model.Cells[index];
            var previous = cell.Model;
            layoutValuesChanged |= previous?.Value != state.Value || previous?.Kind != state.Kind ||
                                   previous?.Row != state.Row || previous?.Column != state.Column;
            var cellTemplate = state.Kind == DateViewerCellType.Week ? null : CellTemplate;
            var fullCellTemplate = state.Kind == DateViewerCellType.Week ? null : FullCellTemplate;
            var defaultFullCellTemplate = state.Kind == DateViewerCellType.Week ? null : DefaultFullCellTemplate;
            var contentChanged = !ReferenceEquals(cell.CellTemplate, cellTemplate) ||
                                 !ReferenceEquals(cell.FullCellTemplate, fullCellTemplate) ||
                                 !ReferenceEquals(cell.DefaultFullCellTemplate, defaultFullCellTemplate) || cell.Presentation != Presentation;
            // Runtime-created, recycled targets cannot be reached by a fixed TemplateBinding.
            cell.CellTemplate = cellTemplate;
            cell.FullCellTemplate = fullCellTemplate;
            cell.DefaultFullCellTemplate = defaultFullCellTemplate;
            cell.Theme = CellTheme;
            cell.Presentation = Presentation;
            if (contentChanged || cell.ContentRevision != session.ContentRevision || !ReferenceEquals(cell.Model, state) || !ReferenceEquals(cell.Session, session))
            {
                cell.Bind(session, state);
            }

            AvaloniaGrid.SetRow(cell, state.Row);
            AvaloniaGrid.SetColumn(cell, state.Column);
            if (_cells.Children.Count <= index)
            {
                _cells.Children.Add(cell);
            }
        }

        if (panelKindChanged)
        {
            InvalidateMeasure();
        }

        if (layoutValuesChanged)
        {
            // Reused cells can change dates without changing size. Publish the new values with their arranged bounds.
            InvalidateArrange();
        }
    }

    private void ReleaseCells()
    {
        _realizedModel = null;
        _cells?.Children.Clear();
        _headers?.Children.Clear();
        foreach (var cell in _pool)
        {
            cell.Unbind();
        }

        if (_layouts.Count > 0)
        {
            _layouts = Array.Empty<DateCellLayout>();
            GeometryChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    private static void ConfigureGrid(AvaloniaGrid grid, int rows, int columns)
    {
        if (grid.RowDefinitions.Count != rows)
        {
            grid.RowDefinitions.Clear();
            for (var index = 0; index < rows; index++)
            {
                grid.RowDefinitions.Add(new RowDefinition(GridLength.Star));
            }
        }
        if (grid.ColumnDefinitions.Count != columns)
        {
            grid.ColumnDefinitions.Clear();
            for (var index = 0; index < columns; index++)
            {
                grid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
            }
        }
    }

    private void HandleRawPointer(RawInputEventArgs args)
    {
        if (args is not RawPointerEventArgs pointer || Session is not { HoveredValue: not null } session)
        {
            return;
        }

        var isInsideSharedPanel = false;
        if (pointer.Type is not (RawPointerEventType.LeaveWindow or RawPointerEventType.TouchCancel))
        {
            var panels = session.ConnectedPanels;
            for (var index = 0; index < panels.Count; index++)
            {
                var panel = panels[index];
                if (panel.IsVisible && panel.TryGetInputPosition(pointer, out var position) &&
                    new Rect(panel.Bounds.Size).Contains(position))
                {
                    isInsideSharedPanel = true;
                    break;
                }
            }
        }
        if (!isInsideSharedPanel && session.HoveredValue.HasValue)
        {
            session.Apply(new DatePanelAction.Hover(null));
        }
    }

    private double GetCompactStandardBodyHeight()
    {
        if (Presentation != DateViewerPresentation.Compact || StandardRowHeight <= 0)
        {
            return 0d;
        }

        if (Session is not { } session || session.Input.PanelKind == DateViewerPanelKind.Quarter)
        {
            return 0d;
        }

        var effectiveWeekHeaderHeight = WeekHeaderHeight > 0 ? WeekHeaderHeight : WeekHeaderMinHeight;
        return Padding.Top + Padding.Bottom + effectiveWeekHeaderHeight + StandardRowHeight * 6;
    }

    private static string GetWeekAutomationName() => Application.Current is { } application
        ? global::AtomUI.ApplicationExtensions.GetLocalizer(application)?.Get(DateViewerLangResourceKind.Week) ?? "Week"
        : "Week";
}

internal readonly record struct DateCellLayout(DateTime Value, DateViewerCellType Kind, int Row, int Column, Rect Bounds);
