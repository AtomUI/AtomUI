using System.Globalization;
using AtomUI.Controls;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.VisualTree;

namespace AtomUI.Desktop.Controls;

internal sealed class TimePickerColumn : Panel
{
    #region 公共属性定义

    public static readonly StyledProperty<double> ItemHeightProperty =
        AvaloniaProperty.Register<TimePickerColumn, double>(nameof(ItemHeight), 28);

    public static readonly StyledProperty<TimeColumnKind> PanelTypeProperty =
        AvaloniaProperty.Register<TimePickerColumn, TimeColumnKind>(nameof(PanelType));

    public double ItemHeight
    {
        get => GetValue(ItemHeightProperty);
        set => SetValue(ItemHeightProperty, value);
    }

    public TimeColumnKind PanelType
    {
        get => GetValue(PanelTypeProperty);
        set => SetValue(PanelTypeProperty, value);
    }

    #endregion

    #region 内部属性定义

    internal static readonly StyledProperty<Thickness> ItemMarginProperty =
        AvaloniaProperty.Register<TimePickerColumn, Thickness>(nameof(ItemMargin));

    internal static readonly StyledProperty<Thickness> ItemPaddingProperty =
        AvaloniaProperty.Register<TimePickerColumn, Thickness>(nameof(ItemPadding));

    internal static readonly StyledProperty<Thickness> ItemBackgroundInsetProperty =
        AvaloniaProperty.Register<TimePickerColumn, Thickness>(nameof(ItemBackgroundInset));

    internal static readonly StyledProperty<bool> CenterItemContentProperty =
        AvaloniaProperty.Register<TimePickerColumn, bool>(nameof(CenterItemContent));

    internal static readonly StyledProperty<bool> IsScrollSelectionEnabledProperty =
        TimePicker.IsScrollSelectionEnabledProperty.AddOwner<TimePickerColumn>();

    internal static readonly StyledProperty<bool> IsMotionEnabledProperty =
        MotionAwareControlProperty.IsMotionEnabledProperty.AddOwner<TimePickerColumn>();

    internal static readonly StyledProperty<string?> AmTextProperty =
        AvaloniaProperty.Register<TimePickerColumn, string?>(nameof(AmText));

    internal static readonly StyledProperty<string?> PmTextProperty =
        AvaloniaProperty.Register<TimePickerColumn, string?>(nameof(PmText));

    internal Thickness ItemMargin => GetValue(ItemMarginProperty);
    internal Thickness ItemPadding => GetValue(ItemPaddingProperty);
    internal Thickness ItemBackgroundInset => GetValue(ItemBackgroundInsetProperty);
    internal bool CenterItemContent => GetValue(CenterItemContentProperty);
    internal bool IsScrollSelectionEnabled => GetValue(IsScrollSelectionEnabledProperty);
    internal bool IsMotionEnabled => GetValue(IsMotionEnabledProperty);
    internal string? AmText => GetValue(AmTextProperty);
    internal string? PmText => GetValue(PmTextProperty);

    #endregion

    #region 内部事件定义

    internal event Action<TimeColumnKind, int>? Chosen;
    internal event Action<TimeColumnKind, int>? Submitted;
    internal event Action<TimeColumnKind, int?>? Previewed;

    #endregion

    #region 内部协作 API

    internal void Configure(TimeViewState state)
    {
        var rules = state.Rules;
        var cursor = state.Cursor;
        var count = 0;
        var sequenceChanged = _clock12 != rules.Is12Hour;
        var enabled = 0UL;
        var selected = 0;
        var desired = PanelType switch
        {
            TimeColumnKind.Hour => rules.HourLabel(cursor.Hour),
            TimeColumnKind.Minute => cursor.Minute,
            TimeColumnKind.Second => cursor.Second,
            _ => cursor.Hour / 12
        };
        var first = PanelType == TimeColumnKind.Hour && rules.Is12Hour ? 1 : 0;
        var last = PanelType switch
        {
            TimeColumnKind.Hour => rules.Is12Hour ? 12 : 23,
            TimeColumnKind.TimePeriod => 1,
            _ => 59
        };
        var step = PanelType switch
        {
            TimeColumnKind.Hour when !rules.Is12Hour => rules.HourStep,
            TimeColumnKind.Minute => rules.MinuteStep,
            TimeColumnKind.Second => rules.SecondStep,
            _ => 1
        };
        for (var value = first; value <= last; value += step)
        {
            if (first != 0 && (value % 12 + cursor.Hour / 12 * 12) % rules.HourStep != 0)
            {
                continue;
            }
            if (value == desired)
            {
                selected = count;
            }
            sequenceChanged |= _values[count] != value;
            _values[count] = value;
            if (rules.Choose(cursor, PanelType, value).HasValue)
            {
                enabled |= 1UL << count;
            }
            count++;
        }

        sequenceChanged |= _count != count;
        var move = sequenceChanged || selected != _selected;
        var refresh = move || _enabled != enabled || _hasSelection != state.HasSelection;
        _clock12 = rules.Is12Hour;
        _enabled = enabled;
        _count = count;
        _selected = selected;
        _hasSelection = state.HasSelection;
        if (sequenceChanged)
        {
            InvalidateMeasure();
        }
        if (move)
        {
            CenterSelection();
        }
        if (refresh)
        {
            UpdateRows(_scrollTarget ?? Offset);
            InvalidateArrange();
        }
    }

    internal void SetKeyboardActive(bool active)
    {
        if (_keyboardActive != active)
        {
            _keyboardActive = active;
            if (_selectedCell is not null)
            {
                _selectedCell.IsKeyboardActive = active;
            }
        }
    }

    internal bool StepByKey(Key key)
    {
        var direction = key switch
        {
            Key.Home or Key.Down or Key.PageDown => 1,
            Key.End or Key.Up or Key.PageUp => -1,
            _ => 0
        };
        if (direction == 0 || _enabled == 0)
        {
            return false;
        }

        var index = key switch
        {
            Key.Home => -1,
            Key.End => _count,
            _ => _selected
        };
        var remaining = key is Key.PageUp or Key.PageDown ? 4 : 1;
        for (var i = 0; i < _count * 4 && remaining > 0; i++)
        {
            var next = index + direction;
            if (!Loops && (next < 0 || next >= _count))
            {
                break;
            }
            index = Wrap(next, _count);
            if (IsEnabledAt(index))
            {
                remaining--;
            }
        }
        if (index >= 0 && index < _count && IsEnabledAt(index))
        {
            Select(index);
        }
        return true;
    }

    #endregion

    private static readonly string[] HourLabels = Enumerable.Range(0, 13)
        .Select(i => i.ToString(CultureInfo.InvariantCulture)).ToArray();

    private static readonly string[] Labels = Enumerable.Range(0, 60)
        .Select(i => i.ToString("D2", CultureInfo.InvariantCulture)).ToArray();

    // A minute or second column has at most sixty values. The mask indexes the
    // stepped sequence, independently of how many slots are currently realized.
    private readonly int[] _values = new int[60];
    private ulong _enabled;
    private int _count;
    private int _selected;
    private bool _hasSelection;
    private bool _clock12;
    private bool _keyboardActive;
    private TimeViewCell? _selectedCell;
    private ScrollViewer? _scroller;
    private double? _scrollTarget;

    private bool Loops => PanelType != TimeColumnKind.TimePeriod;
    private double Viewport => _scroller?.Viewport.Height ?? 0;
    private double Offset => _scroller?.Offset.Y ?? 0;
    private int RowCount => !Loops ? _count : (int)Math.Ceiling(Viewport / ItemHeight) + 4;
    private int Cycle => _count * Math.Max(1, (RowCount + _count - 1) / _count);

    static TimePickerColumn()
    {
        FocusableProperty.OverrideDefaultValue<TimePickerColumn>(true);
        BackgroundProperty.OverrideDefaultValue<TimePickerColumn>(Avalonia.Media.Brushes.Transparent);
        AffectsMeasure<TimePickerColumn>(ItemHeightProperty);
    }

    public TimePickerColumn()
    {
        AddHandler(TappedEvent, HandleTapped);
        AddHandler(DoubleTappedEvent, HandleDoubleTapped);
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        _scroller = this.FindAncestorOfType<ScrollViewer>();
        if (_scroller is not null)
        {
            _scroller.ScrollChanged += HandleScrollChanged;
        }
        CenterSelection();
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        if (_scroller is not null)
        {
            _scroller.ScrollChanged -= HandleScrollChanged;
        }
        _scroller = null;
        _scrollTarget = null;
        base.OnDetachedFromVisualTree(e);
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == ItemHeightProperty)
        {
            CenterSelection();
        }
        else if (change.Property == AmTextProperty || change.Property == PmTextProperty)
        {
            UpdateRows(Offset);
        }
    }

    protected override Size MeasureOverride(Size availableSize)
    {
        if (_count == 0 || ItemHeight <= 0 || !double.IsFinite(ItemHeight))
        {
            return default;
        }

        ResizePool(RowCount);
        UpdateRows(_scrollTarget ?? Offset);
        var width = double.IsInfinity(availableSize.Width) ? 56 : availableSize.Width;
        var rowSize = new Size(width, ItemHeight);
        foreach (var cell in Children)
        {
            cell.Measure(rowSize);
        }
        var extent = (Loops ? 3 * Cycle : _count) * ItemHeight + Math.Max(0, Viewport - ItemHeight);
        return new Size(width, extent);
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        if (_count == 0 || ItemHeight <= 0 || !double.IsFinite(ItemHeight))
        {
            return finalSize;
        }

        ApplyScrollTarget();
        var first = Loops ? (int)Math.Round(Offset / ItemHeight) - Children.Count / 2 : 0;
        var top = Math.Max(0, Viewport - ItemHeight) / 2;
        for (var i = 0; i < Children.Count; i++)
        {
            var row = first + i;
            Children[Wrap(row, Children.Count)].Arrange(new Rect(0, top + row * ItemHeight, finalSize.Width, ItemHeight));
        }
        return finalSize;
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        if (e.KeyModifiers == KeyModifiers.None && StepByKey(e.Key))
        {
            e.Handled = true;
        }
        base.OnKeyDown(e);
    }

    private static int Wrap(int index, int count) => (index % count + count) % count;

    private bool IsEnabledAt(int index) => (_enabled & (1UL << index)) != 0;

    private string Label(int value) => PanelType switch
    {
        TimeColumnKind.TimePeriod => value == 0 ? AmText ?? "AM" : PmText ?? "PM",
        TimeColumnKind.Hour when _clock12 => HourLabels[value],
        _ => Labels[value]
    };

    private void UpdateRows(double offset)
    {
        if (_count == 0 || ItemHeight <= 0)
        {
            return;
        }
        var center = (int)Math.Round(offset / ItemHeight);
        var first = Loops ? center - Children.Count / 2 : 0;
        var selected = Loops ? _selected + (int)Math.Round((center - _selected) / (double)_count) * _count : _selected;
        if (selected < first)
        {
            selected += _count;
        }

        _selectedCell = null;
        for (var i = 0; i < Children.Count; i++)
        {
            var row = first + i;
            // Keep the same slot for rows that stay in view. Only entering rows change labels.
            var cell = (TimeViewCell)Children[Wrap(row, Children.Count)];
            var index = Wrap(row, _count);
            var value = _values[index];
            var label = Label(value);
            if (cell.Tag is not int old || old != value || ((TextBlock)cell.Content!).Text != label)
            {
                cell.Tag = value;
                ((TextBlock)cell.Content!).Text = label;
                AutomationProperties.SetName(cell, label);
            }
            var enabled = IsEnabledAt(index);
            if (cell.IsEnabled != enabled)
            {
                cell.IsEnabled = enabled;
            }
            var chosen = _hasSelection && row == selected && enabled;
            if (chosen)
            {
                _selectedCell = cell;
            }
            if (cell.IsSelected != chosen)
            {
                cell.IsSelected = chosen;
            }
            if (cell.IsKeyboardActive != (chosen && _keyboardActive))
            {
                cell.IsKeyboardActive = chosen && _keyboardActive;
            }
        }
    }

    private void ResizePool(int count)
    {
        while (Children.Count < count)
        {
            var cell = new TimeViewCell { Content = new TextBlock { IsHitTestVisible = false } };
            // Generated slots have no templated parent linking them to the column.
            // Each slot owns these bindings until removed from the pool.
            cell[!TimeViewCell.IsMotionEnabledProperty] = this[!IsMotionEnabledProperty];
            cell[!MarginProperty] = this[!ItemMarginProperty];
            cell[!MinHeightProperty] = this[!ItemHeightProperty];
            cell[!TimeViewCell.PaddingProperty] = this[!ItemPaddingProperty];
            cell[!TimeViewCell.ItemBackgroundInsetProperty] = this[!ItemBackgroundInsetProperty];
            cell[!TimeViewCell.CenterItemContentProperty] = this[!CenterItemContentProperty];
            cell.PointerEntered += HandleCellEntered;
            cell.PointerExited += HandleCellExited;
            Children.Add(cell);
        }
        while (Children.Count > count)
        {
            var cell = (TimeViewCell)Children[^1];
            cell.PointerEntered -= HandleCellEntered;
            cell.PointerExited -= HandleCellExited;
            cell.ClearValue(TimeViewCell.IsMotionEnabledProperty);
            cell.ClearValue(MarginProperty);
            cell.ClearValue(MinHeightProperty);
            cell.ClearValue(TimeViewCell.PaddingProperty);
            cell.ClearValue(TimeViewCell.ItemBackgroundInsetProperty);
            cell.ClearValue(TimeViewCell.CenterItemContentProperty);
            Children.RemoveAt(Children.Count - 1);
        }
    }

    private void CenterSelection()
    {
        if (_count == 0 || ItemHeight <= 0 || !double.IsFinite(ItemHeight))
        {
            return;
        }
        _scrollTarget = ((Loops ? Cycle : 0) + _selected) * ItemHeight;
        ApplyScrollTarget();
    }

    private void ApplyScrollTarget()
    {
        if (_scrollTarget is { } target && _scroller is { } scroller &&
            Viewport > 0 && scroller.Extent.Height - Viewport >= target)
        {
            _scrollTarget = null;
            scroller.SetCurrentValue(ScrollViewer.OffsetProperty, new Vector(0, target));
        }
    }

    private void HandleScrollChanged(object? sender, ScrollChangedEventArgs args)
    {
        if (_count == 0 || ItemHeight <= 0 || _scroller is null)
        {
            return;
        }
        if (args.ViewportDelta.Y != 0)
        {
            InvalidateMeasure();
            CenterSelection();
        }
        if (args.ExtentDelta.Y != 0 || args.ViewportDelta.Y != 0)
        {
            ApplyScrollTarget();
            return;
        }
        if (args.OffsetDelta.Y == 0)
        {
            return;
        }
        if (Loops)
        {
            var length = Cycle * ItemHeight;
            if (Offset < length / 2 || Offset > _scroller.Extent.Height - Viewport - length / 2)
            {
                _scroller.SetCurrentValue(ScrollViewer.OffsetProperty, new Vector(0, length + Offset % length));
            }
            UpdateRows(Offset);
            InvalidateArrange();
        }
        if (IsScrollSelectionEnabled && _enabled != 0)
        {
            var index = NearestEnabledIndex((int)Math.Round(Offset / ItemHeight));
            if (index != _selected)
            {
                Select(index);
            }
        }
    }

    private int NearestEnabledIndex(int center)
    {
        var index = Wrap(center, _count);
        if (IsEnabledAt(index))
        {
            return index;
        }

        for (var distance = 1; distance < _count; distance++)
        {
            var before = Wrap(index - distance, _count);
            if (IsEnabledAt(before))
            {
                return before;
            }
            var after = Wrap(index + distance, _count);
            if (IsEnabledAt(after))
            {
                return after;
            }
        }
        return _selected;
    }

    private void Select(int index)
    {
        _selected = index;
        _hasSelection = true;
        CenterSelection();
        UpdateRows(_scrollTarget ?? Offset);
        InvalidateArrange();
        Chosen?.Invoke(PanelType, _values[index]);
    }

    private TimeViewCell? Hit(object? source)
    {
        var cell = (source as Visual)?.FindAncestorOfType<TimeViewCell>(includeSelf: true);
        return cell is { IsEffectivelyEnabled: true } && cell.Parent == this ? cell : null;
    }

    private void HandleTapped(object? sender, TappedEventArgs e)
    {
        if (Hit(e.Source)?.Tag is int value)
        {
            var index = Array.IndexOf(_values, value, 0, _count);
            if (index >= 0)
            {
                Focus();
                Select(index);
                e.Handled = true;
            }
        }
    }

    private void HandleDoubleTapped(object? sender, TappedEventArgs e)
    {
        if (Hit(e.Source)?.Tag is int value)
        {
            Submitted?.Invoke(PanelType, value);
            e.Handled = true;
        }
    }

    private void HandleCellEntered(object? sender, PointerEventArgs e)
    {
        if (sender is TimeViewCell { IsEffectivelyEnabled: true, Tag: int value })
        {
            Previewed?.Invoke(PanelType, value);
        }
    }

    private void HandleCellExited(object? sender, PointerEventArgs e) => Previewed?.Invoke(PanelType, null);
}
