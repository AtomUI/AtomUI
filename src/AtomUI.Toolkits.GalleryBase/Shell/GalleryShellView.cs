using System.Reactive.Disposables;
using System.Reactive.Linq;
using AtomUI.Controls;
using AtomUI.Data;
using AtomUI.Desktop.Controls.DesignTokens;
using AtomUI.Theme.Resources;
using AtomUI.Toolkits.GalleryBase.Configuration;
using AtomUI.Toolkits.GalleryBase.Controls;
using Avalonia;
using Avalonia.Animation;
using Avalonia.Animation.Easings;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using ReactiveUI;
using ReactiveUI.Avalonia;
using DesktopHyperLinkButton = AtomUI.Desktop.Controls.HyperLinkButton;
using DesktopSideNav = AtomUI.Desktop.Controls.SideNav;
using DesktopTag = AtomUI.Desktop.Controls.Tag;
using SvgControl = Avalonia.Svg.Svg;

namespace AtomUI.Toolkits.GalleryBase.Shell;

/// <summary>
/// The page shell of a Gallery: a sidebar with brand header, navigation view and optional footer, a separator, and
/// the host that displays the routed views.
/// </summary>
/// <remarks>
/// The shell follows the media breakpoint of the media owner that encloses it: it collapses the sidebar navigation
/// at <see cref="MediaBreakPoint.Medium" /> and below, and expands it above. A manual collapse or expand by the user
/// suspends this until the breakpoint next switches between compact and not compact. The shell owns the width of the
/// sidebar and animates its changes; the navigation never sets its own width.
/// The layout is wrapped in a code drawer host and a zoom overlay host, so the source code drawer and the zoom
/// overlay cover the whole page.
/// </remarks>
public sealed class GalleryShellView : UserControl, IDisposable
{
    #region 内部属性定义

    internal static readonly StyledProperty<double> CollapsedSidebarHeaderSpacingProperty =
        AvaloniaProperty.Register<GalleryShellView, double>(nameof(CollapsedSidebarHeaderSpacing));

    internal double CollapsedSidebarHeaderSpacing
    {
        get => GetValue(CollapsedSidebarHeaderSpacingProperty);
        set => SetValue(CollapsedSidebarHeaderSpacingProperty, value);
    }

    internal static readonly StyledProperty<double> CollapsedSidebarWidthProperty =
        AvaloniaProperty.Register<GalleryShellView, double>(nameof(CollapsedSidebarWidth));

    internal double CollapsedSidebarWidth
    {
        get => GetValue(CollapsedSidebarWidthProperty);
        set => SetValue(CollapsedSidebarWidthProperty, value);
    }

    internal static readonly StyledProperty<TimeSpan> SidebarWidthMotionDurationProperty =
        AvaloniaProperty.Register<GalleryShellView, TimeSpan>(nameof(SidebarWidthMotionDuration));

    internal TimeSpan SidebarWidthMotionDuration
    {
        get => GetValue(SidebarWidthMotionDurationProperty);
        set => SetValue(SidebarWidthMotionDurationProperty, value);
    }

    #endregion

    private const MediaBreakPoint SidebarAutoCollapseBreakPoint = MediaBreakPoint.Medium;
    private readonly CompositeDisposable _themeBindings = new();
    private readonly CompositeDisposable _sidebarBindings = new();
    private readonly Border              _navigationSeparator;
    private readonly GalleryContentMediaBreakHost? _contentMediaBreakHost;
    private DesktopSideNav? _responsiveSidebarNav;
    private IMediaBreakAwareControl? _mediaOwner;
    private IDisposable? _mediaOwnerBreakPointBinding;
    private bool? _lastResponsiveSidebarCompact;
    private bool _hasManualSidebarCollapseOverride;
    private bool _isApplyingResponsiveSidebarState;
    private bool _isDisposed;

    /// <summary>
    /// The border that takes the width left of the sidebar and displays <see cref="RoutedViewHost" />.
    /// </summary>
    /// <remarks>
    /// When the shell was created with content media breakpoints enabled, a <c>GalleryContentMediaBreakHost</c> sits
    /// between the two and publishes the breakpoint of the content width.
    /// </remarks>
    public Border ContentHost { get; }

    /// <summary>
    /// Displays the view of the current routing state of the router, without a page transition.
    /// </summary>
    public RoutedViewHost RoutedViewHost { get; }

    /// <summary>
    /// Builds the shell layout around the given navigation view and router.
    /// </summary>
    /// <param name="configuration">
    /// Supplies the branding and the sidebar settings of the shell.
    /// </param>
    /// <param name="navigationView">
    /// The view shown below the brand header of the sidebar. When it implements <see cref="IGallerySidebarNavHost" />
    /// with a side navigation, the collapsed state of that navigation collapses the sidebar, and the shell switches the
    /// sidebar between the configured width and the collapsed width of the navigation.
    /// </param>
    /// <param name="router">
    /// The routing state whose current view <see cref="RoutedViewHost" /> displays.
    /// </param>
    public GalleryShellView(GalleryBaseConfiguration configuration,
                            Control navigationView,
                            RoutingState router)
        : this(configuration, navigationView, router, false)
    {
    }

    internal GalleryShellView(GalleryBaseConfiguration configuration,
                              Control navigationView,
                              RoutingState router,
                              bool enableContentMediaBreakpoints)
    {
        var sidebarHost = navigationView as IGallerySidebarNavHost;
        var sidebarNav  = sidebarHost?.SidebarNav;
        _responsiveSidebarNav = sidebarNav;

        var sidebar = new Border
        {
            Name         = "WorkspaceSidebar",
            ClipToBounds = sidebarNav is not null,
            Child        = CreateSidebar(configuration,
                                         navigationView,
                                         sidebarNav,
                                         sidebarHost?.SidebarHeaderAction)
        };
        BindToken(sidebar, Border.BackgroundProperty, SharedTokenKind.ColorBgContainer);
        if (sidebarNav is not null)
        {
            BindSidebarWidth(sidebar, sidebarNav, configuration.Shell.SidebarWidth);
        }

        RoutedViewHost = new RoutedViewHost
        {
            Name           = "RoutedViewHost",
            Router         = router,
            PageTransition = null,
            ClipToBounds   = true
        };

        Control content = RoutedViewHost;
        if (enableContentMediaBreakpoints)
        {
            _contentMediaBreakHost = new GalleryContentMediaBreakHost
            {
                Child = RoutedViewHost
            };
            content = _contentMediaBreakHost;
        }

        ContentHost = new Border
        {
            Child = content
        };
        BindToken(ContentHost, Border.BackgroundProperty, SharedTokenKind.ColorBgLayout);
        Grid.SetColumn(ContentHost, 2);

        _navigationSeparator = new Border
        {
            Name             = "WorkspaceNavigationSeparator",
            Width            = 1,
            IsHitTestVisible = false
        };
        BindToken(_navigationSeparator, Border.BackgroundProperty, SharedTokenKind.ColorBorderSecondary);
        Grid.SetColumn(_navigationSeparator, 1);

        var rootLayout = new Grid
        {
            Name = "WorkspaceRootLayout",
            ColumnDefinitions = sidebarNav is not null
                ? new ColumnDefinitions("Auto,Auto,*")
                : new ColumnDefinitions($"{configuration.Shell.SidebarWidth},Auto,*"),
            Children =
            {
                sidebar,
                _navigationSeparator,
                ContentHost
            }
        };
        BindToken(rootLayout, Panel.BackgroundProperty, SharedTokenKind.ColorBgContainer);

        var codeDrawerHost = new GalleryShowCaseCodeDrawerHost(configuration)
        {
            PageContent = rootLayout
        };

        var zoomOverlayHost = new ShowCaseZoomOverlayHost
        {
            PageContent = codeDrawerHost
        };

        Content = zoomOverlayHost;
    }

    /// <summary>
    /// Releases the subscription to the media owner, the content media break host and the token and sidebar bindings.
    /// Calling it again does nothing.
    /// </summary>
    /// <remarks>
    /// Detaching the view from the visual tree disposes it. The token and sidebar bindings are not rebuilt when the
    /// view is attached again, so do not reuse a disposed view.
    /// </remarks>
    public void Dispose()
    {
        if (_isDisposed)
        {
            return;
        }

        _isDisposed = true;
        DetachMediaOwner();
        _contentMediaBreakHost?.Dispose();
        _sidebarBindings.Dispose();
        _themeBindings.Dispose();
    }

    /// <summary>
    /// Calls the base member, then starts following the media owner that encloses the shell and applies the sidebar
    /// state for its breakpoint.
    /// </summary>
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        AttachMediaOwner(MediaQueryHost.FindOwner(this));
    }

    /// <summary>
    /// Disposes the shell, then calls the base member.
    /// </summary>
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        Dispose();
        base.OnDetachedFromVisualTree(e);
    }

    private Grid CreateSidebar(GalleryBaseConfiguration configuration,
                               Control navigationView,
                               DesktopSideNav? sidebarNav,
                               Control? sidebarHeaderAction)
    {
        var brandContent = new Border
        {
            Name                = "WorkspaceBrandContent",
            Margin              = new Thickness(24, 0, 0, 0),
            HorizontalAlignment = HorizontalAlignment.Left,
            Child               = CreateBrandContent(configuration.Branding)
        };
        var brandHeader = new Grid
        {
            Name   = "WorkspaceBrandHost",
            Margin = new Thickness(0, 20, 0, 16),
            Children =
            {
                brandContent
            }
        };

        Border? sidebarHeaderActionHost = null;
        if (sidebarHeaderAction is not null)
        {
            sidebarHeaderActionHost = new Border
            {
                Name                = "WorkspaceSidebarHeaderActionHost",
                Margin              = new Thickness(0, 0, 4, 0),
                HorizontalAlignment = HorizontalAlignment.Right,
                VerticalAlignment   = VerticalAlignment.Center,
                Child               = sidebarHeaderAction
            };
            brandHeader.Children.Add(sidebarHeaderActionHost);
        }
        Grid.SetRow(brandHeader, 0);

        Grid.SetRow(navigationView, 1);

        var sidebar = new Grid
        {
            RowDefinitions = new RowDefinitions("Auto,*,Auto"),
            Children =
            {
                brandHeader,
                navigationView
            }
        };

        var footer = CreateSidebarFooter(configuration);
        if (footer is not null)
        {
            Grid.SetRow(footer, 2);
            sidebar.Children.Add(footer);
        }

        BindSidebarPresentation(brandHeader,
                                brandContent,
                                sidebarHeaderActionHost,
                                footer,
                                sidebarNav,
                                configuration.Shell.CollapsedSidebarHeaderSpacing);

        return sidebar;
    }

    private void BindSidebarPresentation(Control brandHeader,
                                         Control brandContent,
                                         Border? sidebarHeaderActionHost,
                                         Control? footer,
                                         DesktopSideNav? sidebarNav,
                                         double? collapsedSidebarHeaderSpacing)
    {
        if (sidebarNav is null)
        {
            return;
        }

        if (collapsedSidebarHeaderSpacing is { } spacing)
        {
            SetCurrentValue(CollapsedSidebarHeaderSpacingProperty, spacing);
        }
        else
        {
            BindToken(this, CollapsedSidebarHeaderSpacingProperty, SharedTokenKind.UniformlyMarginXXS);
        }

        void UpdatePresentation()
        {
            var isCollapsed = sidebarNav.IsCollapsed;
            // Collapsed: keep the same gap between the header action and the first item as between items.
            brandHeader.SetCurrentValue(MarginProperty, isCollapsed
                ? new Thickness(0, 20, 0, CollapsedSidebarHeaderSpacing)
                : new Thickness(0, 20, 0, 16));
            brandContent.IsVisible = !isCollapsed;
            if (footer is not null)
            {
                footer.IsVisible = !isCollapsed;
            }
            if (sidebarHeaderActionHost is not null)
            {
                sidebarHeaderActionHost.HorizontalAlignment = isCollapsed
                    ? HorizontalAlignment.Center
                    : HorizontalAlignment.Right;
                sidebarHeaderActionHost.SetCurrentValue(MarginProperty, isCollapsed
                    ? default
                    : new Thickness(0, 0, 4, 0));
            }
        }

        _sidebarBindings.Add(this.GetObservable(CollapsedSidebarHeaderSpacingProperty)
                                 .Subscribe(_ => UpdatePresentation()));
        _sidebarBindings.Add(sidebarNav.GetObservable(DesktopSideNav.IsCollapsedProperty)
                                       .Subscribe(_ => UpdatePresentation()));

        var hasObservedInitialCollapsedState = false;
        _sidebarBindings.Add(sidebarNav.GetObservable(DesktopSideNav.IsCollapsedProperty)
                                       .Subscribe(_ =>
                                       {
                                           if (!hasObservedInitialCollapsedState)
                                           {
                                               hasObservedInitialCollapsedState = true;
                                               return;
                                           }

                                           if (!_isApplyingResponsiveSidebarState)
                                           {
                                               _hasManualSidebarCollapseOverride = true;
                                           }
                                       }));
    }

    private void BindSidebarWidth(Border sidebar, DesktopSideNav sidebarNav, double expandedWidth)
    {
        // The collapsed width and the motion duration are read in the scope of the navigation, as its own theme
        // would read them.
        _sidebarBindings.Add(TokenResourceBinder.CreateControlTokenBinding(sidebarNav,
                                                                           this,
                                                                           CollapsedSidebarWidthProperty,
                                                                           SideNavTokenKind.InlineCollapsedWidth));
        _sidebarBindings.Add(TokenResourceBinder.CreateControlTokenBinding(sidebarNav,
                                                                           this,
                                                                           SidebarWidthMotionDurationProperty,
                                                                           SharedTokenKind.MotionDurationMid));

        var width = sidebarNav.GetObservable(DesktopSideNav.IsCollapsedProperty)
                              .CombineLatest(this.GetObservable(CollapsedSidebarWidthProperty),
                                             (isCollapsed, collapsedWidth) =>
                                                 isCollapsed ? collapsedWidth : expandedWidth);
        _sidebarBindings.Add(sidebar.Bind(WidthProperty, width));

        void UpdateWidthMotion()
        {
            // Only a loaded sidebar animates, so the width that the first breakpoint applies is not animated.
            sidebar.Transitions = sidebar.IsLoaded && sidebarNav.IsMotionEnabled
                ? [
                    new DoubleTransition
                    {
                        Property = WidthProperty,
                        Duration = SidebarWidthMotionDuration,
                        Easing   = new CubicEaseOut()
                    }
                ]
                : null;
        }

        void HandleSidebarLoadedChanged(object? sender, RoutedEventArgs args) => UpdateWidthMotion();

        sidebar.Loaded   += HandleSidebarLoadedChanged;
        sidebar.Unloaded += HandleSidebarLoadedChanged;
        _sidebarBindings.Add(Disposable.Create(() =>
        {
            sidebar.Loaded   -= HandleSidebarLoadedChanged;
            sidebar.Unloaded -= HandleSidebarLoadedChanged;
        }));
        _sidebarBindings.Add(sidebarNav.GetObservable(DesktopSideNav.IsMotionEnabledProperty)
                                       .Subscribe(_ => UpdateWidthMotion()));
        _sidebarBindings.Add(this.GetObservable(SidebarWidthMotionDurationProperty)
                                 .Subscribe(_ => UpdateWidthMotion()));
    }

    private void AttachMediaOwner(IMediaBreakAwareControl? mediaOwner)
    {
        if (ReferenceEquals(_mediaOwner, mediaOwner))
        {
            if (_mediaOwner is not null)
            {
                ApplyResponsiveSidebarState(_mediaOwner.MediaBreakPoint);
            }

            return;
        }

        DetachMediaOwner();
        if (mediaOwner is null)
        {
            return;
        }

        _mediaOwner = mediaOwner;
        mediaOwner.MediaBreakPointChanged += HandleMediaBreakChanged;
        if (mediaOwner is AvaloniaObject mediaOwnerObject)
        {
            _mediaOwnerBreakPointBinding =
                mediaOwnerObject.GetObservable(MediaBreakAwareControlProperty.MediaBreakPointProperty)
                                .Subscribe(ApplyResponsiveSidebarState);
        }
        ApplyResponsiveSidebarState(mediaOwner.MediaBreakPoint);
    }

    private void DetachMediaOwner()
    {
        _mediaOwnerBreakPointBinding?.Dispose();
        _mediaOwnerBreakPointBinding = null;
        if (_mediaOwner is not null)
        {
            _mediaOwner.MediaBreakPointChanged -= HandleMediaBreakChanged;
        }

        _mediaOwner = null;
    }

    private void HandleMediaBreakChanged(object? sender, MediaBreakPointChangedEventArgs args)
    {
        ApplyResponsiveSidebarState(args.MediaBreakPoint);
    }

    private void ApplyResponsiveSidebarState(MediaBreakPoint mediaBreakPoint)
    {
        if (_responsiveSidebarNav is null)
        {
            return;
        }

        var isCompact = IsCompactSidebarBreakPoint(mediaBreakPoint);
        if (_lastResponsiveSidebarCompact.HasValue &&
            _lastResponsiveSidebarCompact.Value != isCompact)
        {
            _hasManualSidebarCollapseOverride = false;
        }

        _lastResponsiveSidebarCompact = isCompact;
        if (_hasManualSidebarCollapseOverride)
        {
            return;
        }

        SetResponsiveSidebarCollapsed(isCompact);
    }

    private void SetResponsiveSidebarCollapsed(bool isCollapsed)
    {
        if (_responsiveSidebarNav is null ||
            _responsiveSidebarNav.IsCollapsed == isCollapsed)
        {
            return;
        }

        _isApplyingResponsiveSidebarState = true;
        try
        {
            _responsiveSidebarNav.SetCurrentValue(DesktopSideNav.IsCollapsedProperty, isCollapsed);
        }
        finally
        {
            _isApplyingResponsiveSidebarState = false;
        }
    }

    private static bool IsCompactSidebarBreakPoint(MediaBreakPoint mediaBreakPoint)
    {
        return mediaBreakPoint <= SidebarAutoCollapseBreakPoint;
    }

    private Control CreateBrandContent(GalleryBrandingConfiguration branding)
    {
        var content = branding.Logo switch
        {
            Control control => control,
            string resourcePath => new SvgControl(new Uri("https://atomui.net"))
            {
                Path                = resourcePath,
                FlowDirection       = FlowDirection.LeftToRight,
                Width               = 190,
                Height              = 45,
                HorizontalAlignment = HorizontalAlignment.Left,
                VerticalAlignment   = VerticalAlignment.Center
            },
            null => new TextBlock
            {
                Text         = branding.AppName,
                FontWeight   = FontWeight.SemiBold,
                TextWrapping = TextWrapping.NoWrap
            },
            _ => new ContentControl
            {
                Content = branding.Logo
            }
        };
        if (branding.Logo is null)
        {
            BindToken(content, TextBlock.FontSizeProperty, SharedTokenKind.FontSizeHeading4);
        }
        return content;
    }

    private Border? CreateSidebarFooter(GalleryBaseConfiguration configuration)
    {
        if (configuration.Branding.Links.Count == 0 &&
            string.IsNullOrWhiteSpace(configuration.Branding.VersionText) &&
            !configuration.Shell.IsFooterVisibleWhenEmpty)
        {
            return null;
        }

        var footerLayout = new Grid
        {
            ColumnDefinitions = new ColumnDefinitions("Auto,*")
        };

        var linkButtons = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            Spacing     = 0
        };
        foreach (var link in configuration.Branding.Links)
        {
            linkButtons.Children.Add(CreateFooterLinkButton(link));
        }
        footerLayout.Children.Add(linkButtons);

        if (!string.IsNullOrWhiteSpace(configuration.Branding.VersionText))
        {
            var versionTag = new DesktopTag
            {
                Text                = configuration.Branding.VersionText,
                TagColor            = "Green",
                VerticalAlignment   = VerticalAlignment.Center,
                HorizontalAlignment = HorizontalAlignment.Center
            };
            Grid.SetColumn(versionTag, 1);
            footerLayout.Children.Add(versionTag);
        }

        var footer = new Border
        {
            Name            = "WorkspaceSidebarFooter",
            Padding         = new Thickness(16, 12),
            Child           = footerLayout
        };
        // The shell constructs this Border in code, so its two defaults share one footer-local resource observer.
        var footerTokens = new OwnerTokenPropertyBindings(footer, 2, BindingPriority.Template);
        _themeBindings.Add(footerTokens);
        var borderThickness = footerTokens.Observe(0, SharedTokenKind.LineWidth)
            .Select(static value => value is double lineWidth
                ? (object)new Thickness(0, lineWidth, 0, 0) : AvaloniaProperty.UnsetValue);
        _themeBindings.Add(footer.Bind(Border.BorderThicknessProperty, borderThickness, BindingPriority.Template));
        footerTokens.Bind(1, Border.BorderBrushProperty, SharedTokenKind.ColorBorderSecondary);
        return footer;
    }

    private static DesktopHyperLinkButton CreateFooterLinkButton(GalleryLink link)
    {
        return new DesktopHyperLinkButton
        {
            Width       = 40,
            Height      = 40,
            IconWidth   = 22,
            IconHeight  = 22,
            Icon        = ResolveLinkIcon(link.Icon),
            NavigateUri = new Uri(link.Uri)
        };
    }

    private static PathIcon? ResolveLinkIcon(object? icon)
    {
        return icon switch
        {
            null                   => null,
            PathIcon pathIcon      => pathIcon,
            Func<PathIcon> factory => factory(),
            _                      => null
        };
    }

    private void BindToken(AvaloniaObject target, AvaloniaProperty property, SharedTokenKind tokenKind)
    {
        // Shell nodes are constructed in code and have no ControlTemplate/ControlTheme target.
        _themeBindings.Add(TokenResourceBinder.CreateGlobalTokenBinding(target, property, tokenKind));
    }
}
