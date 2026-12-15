using Avalonia;
using Avalonia.Controls.Primitives;
using Avalonia.Interactivity;
using Avalonia.LogicalTree;
using Avalonia.VisualTree;

namespace AtomUI.Desktop.Controls;

internal enum ImagePreviewToolbarSource
{
    TitleBar,
    Floating
}

internal class ImagePreviewToolbarRequestEventArgs : RoutedEventArgs
{
    public ImagePreviewToolbarSource ToolbarSource { get; }

    public ImagePreviewToolbarRequestEventArgs(ImagePreviewToolbarSource source)
    {
        ToolbarSource = source;
    }
}

internal class ImagePreviewBaseToolbar : TemplatedControl
{
    #region 公共属性定义

    public static readonly DirectProperty<ImagePreviewBaseToolbar, int> CurrentIndexProperty =
        AvaloniaProperty.RegisterDirect<ImagePreviewBaseToolbar, int>(
            nameof(CurrentIndex),
            o => o.CurrentIndex,
            (o, v) => o.CurrentIndex = v);

    public static readonly DirectProperty<ImagePreviewBaseToolbar, int> CountProperty =
        AvaloniaProperty.RegisterDirect<ImagePreviewBaseToolbar, int>(
            nameof(Count),
            o => o.Count,
            (o, v) => o.Count = v);

    public static readonly DirectProperty<ImagePreviewBaseToolbar, bool> IsMultiImagesProperty =
        AvaloniaProperty.RegisterDirect<ImagePreviewBaseToolbar, bool>(
            nameof(IsMultiImages),
            o => o.IsMultiImages,
            (o, v) => o.IsMultiImages = v);

    private int _currentIndex;

    public int CurrentIndex
    {
        get => _currentIndex;
        internal set => SetAndRaise(CurrentIndexProperty, ref _currentIndex, value);
    }

    private int _count;

    public int Count
    {
        get => _count;
        internal set => SetAndRaise(CountProperty, ref _count, value);
    }

    private bool _isMultiImages;

    public bool IsMultiImages
    {
        get => _isMultiImages;
        set => SetAndRaise(IsMultiImagesProperty, ref _isMultiImages, value);
    }

    #endregion

    #region 公共事件定义

    public static readonly RoutedEvent<ImagePreviewToolbarRequestEventArgs> HorizontalFlipRequestEvent =
        RoutedEvent.Register<ImagePreviewBaseToolbar, ImagePreviewToolbarRequestEventArgs>(nameof(HorizontalFlipRequest), RoutingStrategies.Bubble);

    public static readonly RoutedEvent<ImagePreviewToolbarRequestEventArgs> VerticalFlipRequestEvent =
        RoutedEvent.Register<ImagePreviewBaseToolbar, ImagePreviewToolbarRequestEventArgs>(nameof(VerticalFlipRequest), RoutingStrategies.Bubble);

    public static readonly RoutedEvent<ImagePreviewToolbarRequestEventArgs> ScaleUpRequestEvent =
        RoutedEvent.Register<ImagePreviewBaseToolbar, ImagePreviewToolbarRequestEventArgs>(nameof(ScaleUpRequest), RoutingStrategies.Bubble);

    public static readonly RoutedEvent<ImagePreviewToolbarRequestEventArgs> ScaleDownRequestEvent =
        RoutedEvent.Register<ImagePreviewBaseToolbar, ImagePreviewToolbarRequestEventArgs>(nameof(ScaleDownRequest), RoutingStrategies.Bubble);

    public static readonly RoutedEvent<ImagePreviewToolbarRequestEventArgs> PreviousRequestEvent =
        RoutedEvent.Register<ImagePreviewBaseToolbar, ImagePreviewToolbarRequestEventArgs>(nameof(PreviousRequest), RoutingStrategies.Bubble);

    public static readonly RoutedEvent<ImagePreviewToolbarRequestEventArgs> NextRequestEvent =
        RoutedEvent.Register<ImagePreviewBaseToolbar, ImagePreviewToolbarRequestEventArgs>(nameof(NextRequest), RoutingStrategies.Bubble);

    public static readonly RoutedEvent<ImagePreviewToolbarRequestEventArgs> RotateLeftRequestEvent =
        RoutedEvent.Register<ImagePreviewBaseToolbar, ImagePreviewToolbarRequestEventArgs>(nameof(RotateLeftRequest), RoutingStrategies.Bubble);

    public static readonly RoutedEvent<ImagePreviewToolbarRequestEventArgs> RotateRightRequestEvent =
        RoutedEvent.Register<ImagePreviewBaseToolbar, ImagePreviewToolbarRequestEventArgs>(nameof(RotateRightRequest), RoutingStrategies.Bubble);

    public static readonly RoutedEvent<ImageFitToWindowEventArgs> FitToWindowRequestEvent =
        RoutedEvent.Register<ImagePreviewBaseToolbar, ImageFitToWindowEventArgs>(nameof(FitToWindowRequest), RoutingStrategies.Bubble);

    public event EventHandler<ImagePreviewToolbarRequestEventArgs>? HorizontalFlipRequest
    {
        add => AddHandler(HorizontalFlipRequestEvent, value);
        remove => RemoveHandler(HorizontalFlipRequestEvent, value);
    }

    public event EventHandler<ImagePreviewToolbarRequestEventArgs>? VerticalFlipRequest
    {
        add => AddHandler(VerticalFlipRequestEvent, value);
        remove => RemoveHandler(VerticalFlipRequestEvent, value);
    }

    public event EventHandler<ImagePreviewToolbarRequestEventArgs>? ScaleUpRequest
    {
        add => AddHandler(ScaleUpRequestEvent, value);
        remove => RemoveHandler(ScaleUpRequestEvent, value);
    }

    public event EventHandler<ImagePreviewToolbarRequestEventArgs>? ScaleDownRequest
    {
        add => AddHandler(ScaleDownRequestEvent, value);
        remove => RemoveHandler(ScaleDownRequestEvent, value);
    }

    public event EventHandler<ImagePreviewToolbarRequestEventArgs>? PreviousRequest
    {
        add => AddHandler(PreviousRequestEvent, value);
        remove => RemoveHandler(PreviousRequestEvent, value);
    }

    public event EventHandler<ImagePreviewToolbarRequestEventArgs>? NextRequest
    {
        add => AddHandler(NextRequestEvent, value);
        remove => RemoveHandler(NextRequestEvent, value);
    }

    public event EventHandler<ImagePreviewToolbarRequestEventArgs>? RotateLeftRequest
    {
        add => AddHandler(RotateLeftRequestEvent, value);
        remove => RemoveHandler(RotateLeftRequestEvent, value);
    }

    public event EventHandler<ImagePreviewToolbarRequestEventArgs>? RotateRightRequest
    {
        add => AddHandler(RotateRightRequestEvent, value);
        remove => RemoveHandler(RotateRightRequestEvent, value);
    }

    public event EventHandler<ImageFitToWindowEventArgs>? FitToWindowRequest
    {
        add => AddHandler(FitToWindowRequestEvent, value);
        remove => RemoveHandler(FitToWindowRequestEvent, value);
    }

    #endregion

    #region 内部属性定义

    internal static readonly DirectProperty<ImagePreviewBaseToolbar, bool> IsScaleDownEnabledProperty =
        AvaloniaProperty.RegisterDirect<ImagePreviewBaseToolbar, bool>(
            nameof(IsScaleDownEnabled),
            o => o.IsScaleDownEnabled,
            (o, v) => o.IsScaleDownEnabled = v);

    internal static readonly DirectProperty<ImagePreviewBaseToolbar, bool> IsScaleUpEnabledProperty =
        AvaloniaProperty.RegisterDirect<ImagePreviewBaseToolbar, bool>(
            nameof(IsScaleUpEnabled),
            o => o.IsScaleUpEnabled,
            (o, v) => o.IsScaleUpEnabled = v);

    private bool _isScaleDownEnabled;

    internal bool IsScaleDownEnabled
    {
        get => _isScaleDownEnabled;
        set => SetAndRaise(IsScaleDownEnabledProperty, ref _isScaleDownEnabled, value);
    }

    private bool _isScaleUpEnabled;

    internal bool IsScaleUpEnabled
    {
        get => _isScaleUpEnabled;
        set => SetAndRaise(IsScaleUpEnabledProperty, ref _isScaleUpEnabled, value);
    }

    #endregion

    static ImagePreviewBaseToolbar()
    {
        // A single routed handler follows the active template, including replacement buttons.
        IconButton.ClickEvent.AddClassHandler<ImagePreviewBaseToolbar>((toolbar, args) => toolbar.HandleButtonClick(args));
    }

    protected virtual ImagePreviewToolbarSource ToolbarSource => ImagePreviewToolbarSource.Floating;

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == CountProperty)
        {
            SetCurrentValue(IsMultiImagesProperty, Count > 1);
        }
    }

    private void HandleButtonClick(RoutedEventArgs e)
    {
        if (e.Source is not IconButton button || !ReferenceEquals(button.TemplatedParent, this))
        {
            return;
        }

        var request = button.Name switch
        {
            "PART_HorizontalFlipButton" => HorizontalFlipRequestEvent,
            "PART_VerticalFlipButton" => VerticalFlipRequestEvent,
            "PART_ScaleUpButton" => ScaleUpRequestEvent,
            "PART_ScaleDownButton" => ScaleDownRequestEvent,
            "PART_PreviousButton" => PreviousRequestEvent,
            "PART_NextButton" => NextRequestEvent,
            "PART_RotateLeftButton" => RotateLeftRequestEvent,
            "PART_RotateRightButton" => RotateRightRequestEvent,
            _ => null
        };
        if (request is not null)
        {
            RaiseRequestEvent(request);
        }
        else if (button.Name == "PART_FitToWindowButton")
        {
            RaiseToolbarEvent(new ImageFitToWindowEventArgs(true)
            {
                RoutedEvent = FitToWindowRequestEvent
            });
        }
    }

    private void RaiseRequestEvent(RoutedEvent<ImagePreviewToolbarRequestEventArgs> routedEvent)
    {
        RaiseToolbarEvent(new ImagePreviewToolbarRequestEventArgs(ToolbarSource)
        {
            RoutedEvent = routedEvent
        });
    }

    private void RaiseToolbarEvent(RoutedEventArgs args)
    {
        if (ResolveCsdTitleBarHostWindow() is { } hostWindow)
        {
            hostWindow.RaiseRoutedEventFromOverlay(this, args);
            return;
        }

        RaiseEvent(args);
    }

    private Window? ResolveCsdTitleBarHostWindow()
    {
        if (ToolbarSource != ImagePreviewToolbarSource.TitleBar)
        {
            return null;
        }

        var titleBar = this.FindLogicalAncestorOfType<WindowTitleBar>() ??
                       this.FindAncestorOfType<WindowTitleBar>();
        var hostWindow = titleBar?.HostWindow;
        return hostWindow is { IsCsdEnabled: true } ? hostWindow : null;
    }
}
