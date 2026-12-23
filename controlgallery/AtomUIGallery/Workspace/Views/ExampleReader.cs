using AtomUI.GalleryKit.Desktop.Configuration;
using AtomUI.GalleryKit.Desktop.Controls;
using AtomUI.GalleryKit.Desktop.SourceCode;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Threading;
using Avalonia.VisualTree;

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

    private ExampleLink[] _links = [];
    private bool _isMenuVisible = true;
    private double _browseOffset;

    public ExampleLink[] Links => _links;
    public bool IsMenuVisible => _isMenuVisible;
    public bool IsSourceEnabled => GalleryKitConfigurationProvider.Current?.SourceCodeDisplay.CanShowSourceCode == true;
    public bool IsZoomAvailable => GalleryKitConfigurationProvider.Current?.ShowCaseZoom.IsEnabled ?? true;

    public ExampleReader()
    {
        AddHandler(PointerPressedEvent, HandleInteraction, RoutingStrategies.Tunnel);
        AddHandler(Button.ClickEvent, HandleInteraction, RoutingStrategies.Bubble, handledEventsToo: true);
    }

    protected override void OnInitialized()
    {
        base.OnInitialized();
        var links = Examples?.Children.OfType<ShowCaseItem>()
            .Select((item, index) => new ExampleLink(index + 1, item)).ToArray() ?? [];
        SelectedItem?.Classes.Set("current", true);
        SetAndRaise(LinksProperty, ref _links, links);
        RefreshSource();
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (!IsInitialized || (change.Property != IsReadingModeProperty && change.Property != SelectedItemProperty))
        {
            return;
        }

        if (change.Property == SelectedItemProperty)
        {
            change.GetOldValue<ShowCaseItem?>()?.Classes.Set("current", false);
            SelectedItem?.Classes.Set("current", true);
        }

        RefreshSource();
        if (change.Property == SelectedItemProperty && IsReadingMode)
        {
            RevealSelection();
        }
    }

    protected override Size MeasureOverride(Size availableSize)
    {
        SetAndRaise(IsMenuVisibleProperty, ref _isMenuVisible, !IsReadingMode || availableSize.Width < MinPreviewWidth + 168);
        return base.MeasureOverride(availableSize);
    }

    private void HandleInteraction(object? sender, RoutedEventArgs args)
    {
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

        SetCurrentValue(IsReadingModeProperty, false);
        // A short preview can clamp a deep browsing position. Only restore it once the
        // full list has an extent again. Otherwise keep the current viewport unchanged.
        if (this.FindAncestorOfType<ScrollViewer>() is { } scroll &&
            _browseOffset > Math.Max(0, scroll.Extent.Height - scroll.Viewport.Height))
        {
            Dispatcher.UIThread.Post(() =>
            {
                if (!IsReadingMode && this.FindAncestorOfType<ScrollViewer>() == scroll)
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
            _browseOffset = this.FindAncestorOfType<ScrollViewer>()?.Offset.Y ?? 0;
            SetCurrentValue(IsReadingModeProperty, true);
        }
    }

    public void GoTo(ExampleLink link)
    {
        var target = link.Number - 1;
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
        var target = SelectedItem;
        var focus = IsReadingMode;
        Dispatcher.UIThread.Post(() =>
        {
            if (focus != IsReadingMode || target != SelectedItem || target is not { IsEffectivelyVisible: true } ||
                this.FindAncestorOfType<ScrollViewer>() is not { } scroll ||
                target.TranslatePoint(default, scroll) is not { } position)
            {
                return;
            }
            var top = SelectedIndex == 0 || IsReadingMode ? 0 : position.Y + scroll.Offset.Y - 60;
            scroll.Offset = new Vector(0, Math.Max(0, top));
        }, DispatcherPriority.Loaded);
    }

    private void RefreshSource()
    {
        if (!IsReadingMode)
        {
            return;
        }

        SelectedItem?.MaterializeDeferredContent();
        var config = GalleryKitConfigurationProvider.Current?.SourceCodeDisplay;
        if (SelectedItem is not { } item || config?.CanShowSourceCode != true ||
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
