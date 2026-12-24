using AtomUI.Controls;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Input;
using Avalonia.Interactivity;

namespace AtomUI.Desktop.Controls;

internal partial class DrawerInfoContainer : HeaderedContentControl
{
    #region 内部属性定义

    internal static readonly StyledProperty<bool> IsDragHandleVisibleProperty =
        AvaloniaProperty.Register<DrawerInfoContainer, bool>(nameof(IsDragHandleVisible));

    internal static readonly DirectProperty<DrawerInfoContainer, DrawerPlacement> PlacementProperty =
        AvaloniaProperty.RegisterDirect<DrawerInfoContainer, DrawerPlacement>(nameof(Placement),
            o => o.Placement,
            (o, v) => o.Placement = v);
    
    internal static readonly DirectProperty<DrawerInfoContainer, bool> IsCloseButtonVisibleProperty =
        AvaloniaProperty.RegisterDirect<DrawerInfoContainer, bool>(nameof(IsCloseButtonVisible),
            o => o.IsCloseButtonVisible,
            (o, v) => o.IsCloseButtonVisible = v);
    
    internal static readonly DirectProperty<DrawerInfoContainer, string> TitleProperty =
        AvaloniaProperty.RegisterDirect<DrawerInfoContainer, string>(nameof(Title),
            o => o.Title,
            (o, v) => o.Title = v);
    
    internal static readonly DirectProperty<DrawerInfoContainer, object?> FooterProperty =
        AvaloniaProperty.RegisterDirect<DrawerInfoContainer, object?>(nameof(Footer),
            o => o.Footer,
            (o, v) => o.Footer = v);
    
    internal static readonly DirectProperty<DrawerInfoContainer, IDataTemplate?> FooterTemplateProperty =
        AvaloniaProperty.RegisterDirect<DrawerInfoContainer, IDataTemplate?>(nameof(FooterTemplate),
            o => o.FooterTemplate,
            (o, v) => o.FooterTemplate = v);

    internal static readonly DirectProperty<DrawerInfoContainer, Thickness> ContentPaddingProperty =
        AvaloniaProperty.RegisterDirect<DrawerInfoContainer, Thickness>(nameof(ContentPadding),
            o => o.ContentPadding,
            (o, v) => o.ContentPadding = v);
    
    internal static readonly DirectProperty<DrawerInfoContainer, object?> ExtraProperty =
        AvaloniaProperty.RegisterDirect<DrawerInfoContainer, object?>(nameof(Extra),
            o => o.Extra,
            (o, v) => o.Extra = v);
    
    internal static readonly DirectProperty<DrawerInfoContainer, IDataTemplate?> ExtraTemplateProperty =
        AvaloniaProperty.RegisterDirect<DrawerInfoContainer, IDataTemplate?>(nameof(ExtraTemplate),
            o => o.ExtraTemplate,
            (o, v) => o.ExtraTemplate = v);
    
    internal static readonly DirectProperty<DrawerInfoContainer, bool> IsFooterVisibleProperty =
        AvaloniaProperty.RegisterDirect<DrawerInfoContainer, bool>(nameof(IsFooterVisible),
            o => o.IsFooterVisible);

    internal static readonly DirectProperty<DrawerInfoContainer, bool> IsExtraVisibleProperty =
        AvaloniaProperty.RegisterDirect<DrawerInfoContainer, bool>(nameof(IsExtraVisible),
            o => o.IsExtraVisible);
    
    internal static readonly StyledProperty<bool> IsMotionEnabledProperty =
        MotionAwareControlProperty.IsMotionEnabledProperty.AddOwner<DrawerInfoContainer>();

    internal bool IsDragHandleVisible
    {
        get => GetValue(IsDragHandleVisibleProperty);
        set => SetValue(IsDragHandleVisibleProperty, value);
    }

    private DrawerPlacement _placement = DrawerPlacement.Right;

    internal DrawerPlacement Placement
    {
        get => _placement;
        set => SetAndRaise(PlacementProperty, ref _placement, value);
    }

    private bool _isCloseButtonVisible = true;

    internal bool IsCloseButtonVisible
    {
        get => _isCloseButtonVisible;
        set => SetAndRaise(IsCloseButtonVisibleProperty, ref _isCloseButtonVisible, value);
    }

    private string _title = string.Empty;

    internal string Title
    {
        get => _title;
        set => SetAndRaise(TitleProperty, ref _title, value);
    }

    private object? _footer;

    internal object? Footer
    {
        get => _footer;
        set => SetAndRaise(FooterProperty, ref _footer, value);
    }
    
    private IDataTemplate? _footerTemplate;

    internal IDataTemplate? FooterTemplate
    {
        get => _footerTemplate;
        set => SetAndRaise(FooterTemplateProperty, ref _footerTemplate, value);
    }

    private Thickness _contentPadding;

    internal Thickness ContentPadding
    {
        get => _contentPadding;
        set => SetAndRaise(ContentPaddingProperty, ref _contentPadding, value);
    }
    
    private object? _extra;

    internal object? Extra
    {
        get => _extra;
        set => SetAndRaise(ExtraProperty, ref _extra, value);
    }
    
    private IDataTemplate? _extraTemplate;

    internal IDataTemplate? ExtraTemplate
    {
        get => _extraTemplate;
        set => SetAndRaise(ExtraTemplateProperty, ref _extraTemplate, value);
    }
    
    private bool _isFooterVisible;

    internal bool IsFooterVisible
    {
        get => _isFooterVisible;
        private set => SetAndRaise(IsFooterVisibleProperty, ref _isFooterVisible, value);
    }
    
    private bool _isExtraVisible;

    internal bool IsExtraVisible
    {
        get => _isExtraVisible;
        private set => SetAndRaise(IsExtraVisibleProperty, ref _isExtraVisible, value);
    }
    
    internal bool IsMotionEnabled
    {
        get => GetValue(IsMotionEnabledProperty);
        set => SetValue(IsMotionEnabledProperty, value);
    }

    #endregion

    #region 内部协作 API

    internal event EventHandler? CloseRequested;
    internal Control? DragHandle { get; private set; }

    #endregion

    private IconButton? _closeButton;

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == FooterProperty || change.Property == FooterTemplateProperty)
        {
            IsFooterVisible = Footer != null || FooterTemplate != null;
        }
        else if (change.Property == ExtraProperty || change.Property == ExtraTemplateProperty)
        {
            IsExtraVisible = Extra != null || ExtraTemplate != null;
        }
    }

    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        base.OnPointerPressed(e);
        if (e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
        {
            TryStartResize(e);
            e.Handled = true;
        }
    }
    
    protected override void OnPointerReleased(PointerReleasedEventArgs e)
    {
        base.OnPointerReleased(e);

        if (e.InitialPressMouseButton == MouseButton.Left)
        {
            FinishResize(e.Pointer);
            e.Handled = true;
        }
    }

    protected override void OnTemplateChanged(AvaloniaPropertyChangedEventArgs e)
    {
        if (DragHandle is not null && TemplatedParent is DrawerContainer container)
        {
            container.ResetDrag();
        }
        CancelResize();
        base.OnTemplateChanged(e);
    }

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        _resizeHandle = e.NameScope.Find<Control>("PART_ResizeHandle");
        DragHandle = e.NameScope.Find<Control>("PART_DragHandle");
        if (_closeButton != null)
        {
            _closeButton.Click -= HandleCloseButtonClick;
        }
        _closeButton = e.NameScope.Find<IconButton>("PART_CloseButton");
        if (_closeButton != null)
        {
            _closeButton.Click += HandleCloseButtonClick;
        }
    }

    private void HandleCloseButtonClick(object? sender, RoutedEventArgs e)
    {
        if (IsCloseButtonVisible && _closeButton is { IsEffectivelyVisible: true, IsEffectivelyEnabled: true } &&
            ReferenceEquals(sender, _closeButton))
        {
            CloseRequested?.Invoke(this, EventArgs.Empty);
        }
    }
}
