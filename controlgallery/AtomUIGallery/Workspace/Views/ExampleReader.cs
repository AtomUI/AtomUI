using AtomUI.Controls;
using AtomUI.GalleryKit.Desktop.Configuration;
using AtomUI.GalleryKit.Desktop.Controls;
using AtomUI.GalleryKit.Desktop.Navigation;
using AtomUI.GalleryKit.Desktop.SourceCode;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Threading;
using Avalonia.VisualTree;
using ReactiveUI;

namespace AtomUIGallery.Workspace.Views;

// Index entries refer to the original cards. Passing a card to a list directly would reparent its demo.
internal sealed record ExampleLink(int Number, ShowCaseItem Card);

internal sealed class ExampleReader : ShowCaseExplorer
{
    // ShowCaseExplorer.IsFocusMode unmounts the panel's children. Keep its selection model
    // and let the rows layout skip hidden cards so switching views preserves the live demos.
    public static readonly StyledProperty<bool> IsReadingModeProperty =
        AvaloniaProperty.Register<ExampleReader, bool>(nameof(IsReadingMode));

    public bool IsReadingMode
    {
        get => GetValue(IsReadingModeProperty);
        set => SetValue(IsReadingModeProperty, value);
    }

    public static readonly DirectProperty<ExampleReader, ExampleLink[]> LinksProperty =
        AvaloniaProperty.RegisterDirect<ExampleReader, ExampleLink[]>(nameof(Links), reader => reader.Links);

    public static readonly DirectProperty<ExampleReader, bool> IsMenuVisibleProperty =
        AvaloniaProperty.RegisterDirect<ExampleReader, bool>(nameof(IsMenuVisible), reader => reader.IsMenuVisible);

    public static readonly DirectProperty<ExampleReader, GalleryCatalogEntry[]> RelatedProperty =
        AvaloniaProperty.RegisterDirect<ExampleReader, GalleryCatalogEntry[]>(nameof(Related), reader => reader.Related);

    public static readonly DirectProperty<ExampleReader, PaneGrowthRange> DirectoryRangeProperty =
        AvaloniaProperty.RegisterDirect<ExampleReader, PaneGrowthRange>(nameof(DirectoryRange), reader => reader.DirectoryRange);

    public static readonly AttachedProperty<bool> IsAvailableProperty =
        AvaloniaProperty.RegisterAttached<ExampleReader, ShowCaseItem, bool>("IsAvailable", true);

    public static bool GetIsAvailable(ShowCaseItem item) => item.GetValue(IsAvailableProperty);
    public static void SetIsAvailable(ShowCaseItem item, bool value) => item.SetValue(IsAvailableProperty, value);

    public static readonly DirectProperty<ExampleReader, ExampleLink?> SelectedLinkProperty =
        AvaloniaProperty.RegisterDirect<ExampleReader, ExampleLink?>(nameof(SelectedLink), reader => reader.SelectedLink,
            (reader, link) => reader.SelectedLink = link);

    public static readonly DirectProperty<ExampleReader, bool> IsDirectoryVisibleProperty =
        AvaloniaProperty.RegisterDirect<ExampleReader, bool>(nameof(IsDirectoryVisible), reader => reader.IsDirectoryVisible);

    public static readonly DirectProperty<ExampleReader, bool> IsColumnSwitchVisibleProperty =
        AvaloniaProperty.RegisterDirect<ExampleReader, bool>(nameof(IsColumnSwitchVisible), reader => reader.IsColumnSwitchVisible);

    private bool _isColumnSwitchVisible;
    private double _pairWidth = double.PositiveInfinity;
    public bool IsColumnSwitchVisible => _isColumnSwitchVisible;

    private GalleryCatalogEntry[] _related = [];
    public GalleryCatalogEntry[] Related => _related;
    public PaneGrowthRange DirectoryRange => new(MinPreviewWidth, MinPreviewWidth + 200);

    protected override void OnDataContextChanged(EventArgs e)
    {
        base.OnDataContextChanged(e);
        var catalog = GalleryKitConfigurationProvider.Current?.Catalog;
        var related = Array.Empty<GalleryCatalogEntry>();
        if (DataContext is IRoutableViewModel { UrlPathSegment: { } key } && catalog?.Find(key) is { } current)
        {
            related = catalog.Components.Where(entry => entry.Category == current.Category && entry.Key != current.Key)
                             .Take(4).ToArray();
        }
        SetAndRaise(RelatedProperty, ref _related, related);
    }

    private ExampleLink[] _links = [];
    private bool _isMenuVisible = true;
    private double _browseOffset;
    private ShowCaseItem? _browseItem;
    private int _navigationId;
    private bool _isDirectoryVisible;
    private ExampleLink? _selectedLink;

    public bool IsDirectoryVisible => _isDirectoryVisible;
    public ExampleLink? SelectedLink
    {
        get => _selectedLink;
        set
        {
            if (value != null && value.Card != SelectedItem)
            {
                GoTo(value);
            }
        }
    }

    public ExampleLink[] Links => _links;
    public bool IsMenuVisible => _isMenuVisible;
    public bool IsSourceEnabled => GalleryKitConfigurationProvider.Current?.SourceCodeDisplay.CanShowSourceCode == true;
    public bool IsZoomAvailable => GalleryKitConfigurationProvider.Current?.ShowCaseZoom.IsEnabled ?? true;

    static ExampleReader()
    {
        IsAvailableProperty.Changed.AddClassHandler<ShowCaseItem>((card, _) =>
            card.FindAncestorOfType<ExampleReader>()?.RebuildLinks());
    }

    public ExampleReader()
    {
        AddHandler(PointerPressedEvent, HandleInteraction, RoutingStrategies.Tunnel);
        AddHandler(TextInputEvent, HandleInteraction, RoutingStrategies.Tunnel);
        AddHandler(KeyDownEvent, HandleKeyDown, RoutingStrategies.Bubble, handledEventsToo: true);
        AddHandler(Button.ClickEvent, HandleInteraction, RoutingStrategies.Bubble, handledEventsToo: true);
    }

    protected override void OnInitialized()
    {
        base.OnInitialized();
        RebuildLinks();
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        if (IsInitialized)
        {
            RebuildLinks();
        }
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        _navigationId++;
        base.OnDetachedFromVisualTree(e);
    }

    private void RebuildLinks()
    {
        if (Examples is not { } panel)
        {
            return;
        }

        // Availability belongs to the example. IsVisible also reflects the current reading mode.
        var links = panel.Children.OfType<ShowCaseItem>().Where(GetIsAvailable)
            .Select((card, index) => new ExampleLink(index + 1, card)).ToArray();
        // Rows can only pair adjacent eligible cards. The command must still be available
        // when MaxColumns is temporarily set to one by the user.
        _pairWidth = double.PositiveInfinity;
        for (var i = 1; i < links.Length; i++)
        {
            var left = links[i - 1].Card;
            var right = links[i].Card;
            if (left.Span == ShowCaseItemSpan.Auto && right.Span == ShowCaseItemSpan.Auto)
            {
                var slot = Math.Max(panel.MinItemWidth, Math.Max(left.MinColumnWidth, right.MinColumnWidth));
                _pairWidth = Math.Min(_pairWidth, slot * 2 + panel.ColumnGap);
            }
        }

        SetAndRaise(LinksProperty, ref _links, links);
        if (links.Length > 0 && !links.Any(link => link.Card == SelectedItem))
        {
            var next = links.FirstOrDefault(link => panel.Children.IndexOf(link.Card) >= SelectedIndex) ?? links[^1];
            SetCurrentValue(SelectedIndexProperty, panel.Children.IndexOf(next.Card));
        }

        UpdateSelectionState();
        InvalidateMeasure();
    }

    private void UpdateSelectionState()
    {
        var link = Links.FirstOrDefault(entry => entry.Card == SelectedItem);
        SetAndRaise(SelectedLinkProperty, ref _selectedLink, link);
        SelectedItem?.Classes.Set("current", link != null);
        RefreshSource();
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == MinPreviewWidthProperty)
        {
            var oldWidth = change.GetOldValue<double>();
            RaisePropertyChanged(DirectoryRangeProperty, new PaneGrowthRange(oldWidth, oldWidth + 200), DirectoryRange);
        }

        if (!IsInitialized || (change.Property != IsReadingModeProperty && change.Property != SelectedItemProperty))
        {
            return;
        }

        if (change.Property == SelectedItemProperty)
        {
            change.GetOldValue<ShowCaseItem?>()?.Classes.Set("current", false);
        }

        UpdateSelectionState();
        if (change.Property == SelectedItemProperty && IsReadingMode)
        {
            RevealSelection();
        }
    }

    protected override Size MeasureOverride(Size availableSize)
    {
        var multiple = Links.Length > 1;
        SetAndRaise(IsColumnSwitchVisibleProperty, ref _isColumnSwitchVisible, availableSize.Width >= _pairWidth);
        SetAndRaise(IsDirectoryVisibleProperty, ref _isDirectoryVisible, multiple && IsReadingMode);
        SetAndRaise(IsMenuVisibleProperty, ref _isMenuVisible, multiple && (!IsReadingMode || availableSize.Width < MinPreviewWidth + 168));
        return base.MeasureOverride(availableSize);
    }

    private void HandleKeyDown(object? sender, KeyEventArgs args)
    {
        // Tab traversal alone leaves the current example unchanged.
        if (!IsReadingMode && args.Handled &&
            args.Key is Key.Enter or Key.Space or Key.Back or Key.Delete or Key.Up or Key.Down or Key.Left or Key.Right)
        {
            HandleInteraction(sender, args);
        }
    }

    private void HandleInteraction(object? sender, RoutedEventArgs args)
    {
        if (args.RoutedEvent == PointerPressedEvent)
        {
            _navigationId++;
        }

        if (!IsReadingMode && args.Source is Visual target &&
            target.FindAncestorOfType<Button>(includeSelf: true) is not { Name: "ColumnSwitch" } &&
            target.FindAncestorOfType<ShowCaseItem>(includeSelf: true) is { } card &&
            Examples is { } panel)
        {
            var index = panel.Children.IndexOf(card);
            if (index >= 0)
            {
                SetCurrentValue(SelectedIndexProperty, index);
            }
        }
    }

    public void Browse()
    {
        if (!IsReadingMode)
        {
            return;
        }

        var request = ++_navigationId;
        SetCurrentValue(IsReadingModeProperty, false);
        if (SelectedItem != _browseItem)
        {
            RevealSelection();
            return;
        }

        // A short preview can clamp a deep browsing position. Only restore it once the
        // full list has an extent again. Otherwise keep the current viewport unchanged.
        if (this.FindAncestorOfType<ScrollViewer>() is { } scroll &&
            _browseOffset > Math.Max(0, scroll.Extent.Height - scroll.Viewport.Height))
        {
            Dispatcher.UIThread.Post(() =>
            {
                if (request == _navigationId && !IsReadingMode && this.FindAncestorOfType<ScrollViewer>() == scroll)
                {
                    scroll.Offset = scroll.Offset.WithY(_browseOffset);
                }
            }, DispatcherPriority.Loaded);
        }
    }

    public void FocusExample()
    {
        if (!IsReadingMode)
        {
            _navigationId++;
            _browseItem = SelectedItem;
            _browseOffset = this.FindAncestorOfType<ScrollViewer>()?.Offset.Y ?? 0;
            SetCurrentValue(IsReadingModeProperty, true);
        }
    }

    public void GoTo(ExampleLink link)
    {
        if (Examples is not { } panel || !GetIsAvailable(link.Card))
        {
            return;
        }

        var target = panel.Children.IndexOf(link.Card);
        if (target < 0)
        {
            return;
        }
        if (SelectedIndex == target)
        {
            RevealSelection();
            return;
        }

        SetCurrentValue(SelectedIndexProperty, target);
        if (!IsReadingMode)
        {
            RevealSelection();
        }
    }

    public void ToggleColumns()
    {
        if (Examples is { } panel)
        {
            panel.SetCurrentValue(ShowCasePanel.MaxColumnsProperty, panel.MaxColumns == 1 ? 2 : 1);
        }
    }

    private void RevealSelection()
    {
        if (SelectedLink is not { } link || this.FindAncestorOfType<ScrollViewer>() is not { } scroll)
        {
            return;
        }

        var request = ++_navigationId;
        var reading = IsReadingMode;
        var target = link.Card;
        target.MaterializeDeferredContent();
        Dispatcher.UIThread.Post(() => AlignTarget(null), DispatcherPriority.Loaded);

        void AlignTarget(double? previousOffset)
        {
            if (request != _navigationId || reading != IsReadingMode || target != SelectedItem ||
                !target.IsEffectivelyVisible || this.FindAncestorOfType<ScrollViewer>() != scroll ||
                (previousOffset.HasValue && Math.Abs(scroll.Offset.Y - previousOffset.Value) > 0.5) ||
                target.TranslatePoint(default, scroll) is not { } position)
            {
                return;
            }

            var tabs = scroll.FindAncestorOfType<GalleryStickyTabsHost>()?.StickyContent as Control;
            var top = reading || link.Number == 1 ? 0 : position.Y + scroll.Offset.Y - (tabs?.Bounds.Height ?? 0) - Margin.Top;
            scroll.Offset = scroll.Offset.WithY(Math.Max(0, top));

            // Entering a distant row queues the surrounding deferred cards at Loaded priority.
            // Correct their height delta after that batch, unless the user has moved on.
            if (!reading && link.Number > 1 && !previousOffset.HasValue)
            {
                var offset = scroll.Offset.Y;
                Dispatcher.UIThread.Post(() => AlignTarget(offset), DispatcherPriority.Background);
            }
        }
    }

    private void RefreshSource()
    {
        if (!IsReadingMode)
        {
            return;
        }

        SelectedLink?.Card.MaterializeDeferredContent();
        var config = GalleryKitConfigurationProvider.Current?.SourceCodeDisplay;
        if (SelectedLink?.Card is not { } item || config?.CanShowSourceCode != true ||
            this.FindAncestorOfType<UserControl>() is not { } view)
        {
            FocusFooter = null;
            return;
        }

        var key = new ShowCaseCodeSnippetKey(view.GetType().FullName!, Examples!.Name!, SelectedIndex, item.SourceKey);
        if (FocusFooter is ExampleSource current && current.Key == key)
        {
            return;
        }

        config.SnippetProvider!.TryGetSnippetGroup(key, out var group);
        var source = FocusFooter as ExampleSource ?? new ExampleSource();
        source.SetSnippets(key, group?.Snippets ?? []);
        FocusFooter = source;
    }
}
