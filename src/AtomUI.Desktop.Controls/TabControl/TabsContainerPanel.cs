using Avalonia;
using Avalonia.Controls;

namespace AtomUI.Desktop.Controls;

internal class TabsContainerPanel : Panel
{
    #region 公共属性定义

    public static readonly DirectProperty<TabsContainerPanel, TabScrollViewer?> TabScrollViewerProperty =
        AvaloniaProperty.RegisterDirect<TabsContainerPanel, TabScrollViewer?>(nameof(TabScrollViewer),
            o => o.TabScrollViewer,
            (o, v) => o.TabScrollViewer = v);

    public static readonly DirectProperty<TabsContainerPanel, IconButton?> AddTabButtonProperty =
        AvaloniaProperty.RegisterDirect<TabsContainerPanel, IconButton?>(nameof(AddTabButton),
            o => o.AddTabButton,
            (o, v) => o.AddTabButton = v);

    private TabScrollViewer? _tabScrollViewer;

    public TabScrollViewer? TabScrollViewer
    {
        get => _tabScrollViewer;
        set => SetAndRaise(TabScrollViewerProperty, ref _tabScrollViewer, value);
    }

    private IconButton? _addTabButton;

    public IconButton? AddTabButton
    {
        get => _addTabButton;
        set => SetAndRaise(AddTabButtonProperty, ref _addTabButton, value);
    }

    #endregion

    #region 内部属性定义

    internal static readonly DirectProperty<TabsContainerPanel, Dock> TabStripPlacementProperty =
        AvaloniaProperty.RegisterDirect<TabsContainerPanel, Dock>(nameof(TabStripPlacement),
            o => o.TabStripPlacement,
            (o, v) => o.TabStripPlacement = v);

    private Dock _tabStripPlacement;

    internal Dock TabStripPlacement
    {
        get => _tabStripPlacement;
        set => SetAndRaise(TabStripPlacementProperty, ref _tabStripPlacement, value);
    }

    #endregion

    static TabsContainerPanel()
    {
        AffectsMeasure<TabsContainerPanel>(TabScrollViewerProperty, AddTabButtonProperty, TabStripPlacementProperty);
    }

    protected override Size MeasureOverride(Size availableSize)
    {
        _addTabButton?.Measure(availableSize);
        var addTabButtonSize = _addTabButton?.DesiredSize ?? default;
        if (TabStripPlacement is Dock.Top or Dock.Bottom)
        {
            _tabScrollViewer?.Measure(new Size(
                Math.Max(0, availableSize.Width - addTabButtonSize.Width), availableSize.Height));
            var scrollViewerSize = _tabScrollViewer?.DesiredSize ?? default;
            return new Size(scrollViewerSize.Width + addTabButtonSize.Width,
                Math.Max(scrollViewerSize.Height, addTabButtonSize.Height));
        }

        _tabScrollViewer?.Measure(new Size(availableSize.Width,
            Math.Max(0, availableSize.Height - addTabButtonSize.Height)));
        var verticalScrollViewerSize = _tabScrollViewer?.DesiredSize ?? default;
        return new Size(Math.Max(verticalScrollViewerSize.Width, addTabButtonSize.Width),
            verticalScrollViewerSize.Height + addTabButtonSize.Height);
    }

    protected override Size ArrangeOverride(Size arrangeSize)
    {
        // In a stretched strip both children meet the same content edge, even when the
        // viewport is smaller than the panel or the add button has a different cross size.
        var tabs = _tabScrollViewer?.DesiredSize ?? default;
        var add = _addTabButton?.DesiredSize ?? default;
        if (TabStripPlacement is Dock.Top or Dock.Bottom)
        {
            var width = Math.Min(tabs.Width, Math.Max(0, arrangeSize.Width - add.Width));
            var height = Math.Min(tabs.Height, arrangeSize.Height);
            var bottom = TabStripPlacement == Dock.Top;
            _tabScrollViewer?.Arrange(new Rect(0, bottom ? arrangeSize.Height - height : 0, width, height));
            _addTabButton?.Arrange(new Rect(width, bottom ? Math.Max(0, arrangeSize.Height - add.Height) : 0,
                add.Width, add.Height));
        }
        else
        {
            var width = Math.Min(tabs.Width, arrangeSize.Width);
            var height = Math.Min(tabs.Height, Math.Max(0, arrangeSize.Height - add.Height));
            var right = TabStripPlacement == Dock.Left;
            _tabScrollViewer?.Arrange(new Rect(right ? arrangeSize.Width - width : 0, 0, width, height));
            _addTabButton?.Arrange(new Rect(right ? Math.Max(0, arrangeSize.Width - add.Width) : 0, height,
                add.Width, add.Height));
        }

        return arrangeSize;
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == TabScrollViewerProperty)
        {
            var oldScrollViewer = change.GetOldValue<TabScrollViewer?>();
            if (oldScrollViewer is not null)
            {
                Children.Remove(oldScrollViewer);
            }

            if (TabScrollViewer is not null)
            {
                Children.Add(TabScrollViewer);
            }
        }
        else if (change.Property == AddTabButtonProperty)
        {
            var oldAddTabButton = change.GetOldValue<IconButton?>();
            if (oldAddTabButton is not null)
            {
                Children.Remove(oldAddTabButton);
            }

            if (AddTabButton is not null)
            {
                Children.Add(AddTabButton);
            }
        }
    }
}
