using System.Reactive.Disposables;
using System.Reactive.Disposables.Fluent;
using AtomUI.Controls.Primitives;
using AtomUI.Desktop.Controls;
using AtomUI.Icons.AntDesign;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Threading;
using Avalonia.VisualTree;
using AvaloniaPopup = Avalonia.Controls.Primitives.Popup;

namespace AtomUIGallery.ShowCases.Menu;

public partial class MenuShowCase : GalleryReactiveUserControl<MenuViewModel>
{
    public const string LanguageId = nameof(MenuShowCase);

    private NavNode? _sideNavDefaultSelectedItem;
    private readonly List<AvaloniaPopup> _trackedSemanticPreviewPopups = [];
    // Semantic previews that host popup parts (the collapsed SideNav, TopNav and plain Menu): the popup content lives
    // outside the visual root, so its root must be registered explicitly.
    private readonly List<SemanticPartPreview> _popupHostPreviews = [];

    public MenuShowCase()
    {
        InitializeComponent();

        this.WhenActivated(disposables =>
        {
            RefreshCurrentViewModelData();

            var languageManager = GalleryLocalization.GetLanguageManager();
            if (languageManager != null)
            {
                EventHandler<LanguageChangedEventArgs> handler = (_, _) => RefreshCurrentViewModelData();
                languageManager.LanguageChanged += handler;
                Disposable.Create(() => languageManager.LanguageChanged -= handler)
                          .DisposeWith(disposables);
            }

            Disposable.Create(ClearCurrentViewModelData).DisposeWith(disposables);
        });
    }

    // The popups of these previews are rendered outside the owner's visual root. The plain Menu creates its submenu
    // popup in the menu item template; SideNav and TopNav open their flyouts through the FlyoutHost of a
    // runtime-generated item container. TemplateExtensions.GetTemplateDescendants only walks down template
    // descendants whose TemplatedParent is the owner and stops at runtime-generated containers, so the highlight
    // session cannot discover those popups by itself. Following the AdditionalRoots pattern also used by
    // DropdownButton and InfoFlyout, the Child of each open popup is registered with the preview explicitly.
    //
    // Keeping the popup open is the job of the public pin property of each control (the previews declare
    // IsPopupPinnedOpen="True" in AXAML). This code only registers the popup root with the preview once the popup is
    // open, and registers it again after the popup closes for lifetime reasons, such as the preview scrolling out of
    // the viewport.
    private void HandlePopupHostSemanticPreviewLoaded(object? sender, RoutedEventArgs args)
    {
        if (sender is not SemanticPartPreview preview)
        {
            return;
        }

        if (!_popupHostPreviews.Contains(preview))
        {
            _popupHostPreviews.Add(preview);
        }
        // The controls open the pinned popup asynchronously after the containers are created, later than this
        // callback, and in overlay mode the popup content hangs in the overlay layer, so it cannot be inferred
        // reliably from the owner subtree. The additional root is registered on layout passes once the popup is
        // really open. The callback only registers idempotently and never writes control state, so it cannot loop
        // with opening and closing.
        preview.LayoutUpdated += HandlePopupHostSemanticPreviewLayoutUpdated;
        RegisterSemanticPreviewPopupRoots();
    }

    private void HandlePopupHostSemanticPreviewUnloaded(object? sender, RoutedEventArgs args)
    {
        if (sender is not SemanticPartPreview preview)
        {
            return;
        }

        preview.LayoutUpdated -= HandlePopupHostSemanticPreviewLayoutUpdated;
        preview.AdditionalRoots.Clear();
        _popupHostPreviews.Remove(preview);
        if (_popupHostPreviews.Count > 0)
        {
            return;
        }

        foreach (var popup in _trackedSemanticPreviewPopups)
        {
            popup.Opened -= HandleSemanticPreviewPopupOpened;
            popup.Closed -= HandleSemanticPreviewPopupClosed;
        }

        _trackedSemanticPreviewPopups.Clear();
    }

    private void HandlePopupHostSemanticPreviewLayoutUpdated(object? sender, EventArgs args)
    {
        RegisterSemanticPreviewPopupRoots();
    }

    private void HandleSemanticPreviewPopupOpened(object? sender, EventArgs args)
    {
        RegisterSemanticPreviewPopupRoots();
    }

    // When the preview scrolls out of the viewport the popup closes for placement-target lifetime reasons;
    // the popup root is registered again when it scrolls back.
    private void HandleSemanticPreviewPopupClosed(object? sender, EventArgs args)
    {
        Dispatcher.UIThread.Post(RegisterSemanticPreviewPopupRoots, DispatcherPriority.Loaded);
    }

    private void RegisterSemanticPreviewPopupRoots()
    {
        foreach (var preview in _popupHostPreviews)
        {
            if (preview.PreviewContent is not { } content)
            {
                continue;
            }

            // No rescan is needed while a registered popup is still open; this early return keeps the LayoutUpdated
            // handler light.
            if (preview.AdditionalRoots.Count > 0 &&
                _trackedSemanticPreviewPopups.Any(static popup => popup.IsOpen))
            {
                continue;
            }

            foreach (var popup in EnumeratePreviewPopups(content))
            {
                if (popup.IsOpen && popup.Child is { } child)
                {
                    TrackSemanticPreviewPopup(popup);
                    if (!preview.AdditionalRoots.Contains(child))
                    {
                        preview.AdditionalRoots.Add(child);
                    }
                }
            }
        }
    }

    // The template popups of the preview content, and the popups of the flyouts that the FlyoutHosts of its item
    // containers have created. A FlyoutHost has no flyout before its first opening.
    private static IEnumerable<AvaloniaPopup> EnumeratePreviewPopups(Avalonia.Visual content)
    {
        foreach (var descendant in content.GetVisualDescendants())
        {
            if (descendant is AvaloniaPopup popup)
            {
                yield return popup;
            }
            else if (descendant is FlyoutHost { Flyout: { } flyout })
            {
                yield return flyout.Popup;
            }
        }
    }

    private void TrackSemanticPreviewPopup(AvaloniaPopup popup)
    {
        if (_trackedSemanticPreviewPopups.Contains(popup))
        {
            return;
        }

        popup.Opened += HandleSemanticPreviewPopupOpened;
        popup.Closed += HandleSemanticPreviewPopupClosed;
        _trackedSemanticPreviewPopups.Add(popup);
    }

    protected override void OnDataContextChanged(EventArgs e)
    {
        base.OnDataContextChanged(e);

        RefreshCurrentViewModelData();
    }

    public void HandleChangeStyleCheckChanged(object? sender, RoutedEventArgs? args)
    {
        if (DataContext is MenuViewModel viewModel)
        {
            viewModel.HandleChangeStyleCheckChanged(sender, args);
        }
    }

    public void HandleToggleInlineCollapsedClick(object? sender, RoutedEventArgs? args)
    {
        if (DataContext is MenuViewModel viewModel)
        {
            viewModel.HandleToggleInlineCollapsedClick(sender, args);
        }
    }

    /// <summary>
    /// Forwards the click of the collapse button in the structured side navigation example to the view model.
    /// </summary>
    public void HandleToggleStructuredSideNavCollapsedClick(object? sender, RoutedEventArgs? args)
    {
        if (DataContext is MenuViewModel viewModel)
        {
            viewModel.HandleToggleStructuredSideNavCollapsedClick(sender, args);
        }
    }

    private void RefreshCurrentViewModelData()
    {
        if (DataContext is MenuViewModel viewModel)
        {
            viewModel.DefaultOpenPaths =
            [
                new TreeNodePath("/3/SubGroup2")
            ];
            viewModel.DefaultSelectedPath = new TreeNodePath("/3/SubGroup1/Option1");
            viewModel.IsInlineCollapsedPaneOpen   = true;
            viewModel.IsStructuredSideNavPaneOpen = true;
            viewModel.InlineCollapsedOpenPaths =
            [
                new TreeNodePath("/NavigationOne")
            ];
            viewModel.InlineCollapsedSelectedPath = new TreeNodePath("/Option1");
            // The semantic fixture mirrors openKeys and selectedKeys of the upstream semantic example: the submenu is
            // expanded and its first item selected by default, so the subMenu.* and popup.root parts are instantiated
            // in both the preview and the Examples.
            viewModel.SemanticPreviewOpenPaths    = [new TreeNodePath("/sub-menu")];
            viewModel.SemanticPreviewSelectedPath = new TreeNodePath("/nav-one");
            RefreshMenuSources(viewModel);
        }
    }

    private void ClearCurrentViewModelData()
    {
        if (DataContext is not MenuViewModel viewModel)
        {
            return;
        }

        viewModel.MenuItems                   = null;
        viewModel.SideNavTemplateNodes        = null;
        viewModel.ItemsSourceDemoSideNavNodes = null;
        viewModel.MenuFlyoutItems             = null;
        viewModel.ContextMenuItems            = null;
        viewModel.DefaultOpenPaths            = null;
        viewModel.DefaultSelectedPath         = null;
        viewModel.IsInlineCollapsedPaneOpen   = true;
        viewModel.IsStructuredSideNavPaneOpen = true;
        viewModel.InlineCollapsedOpenPaths    = null;
        viewModel.InlineCollapsedSelectedPath = null;
        viewModel.SemanticPreviewOpenPaths    = null;
        viewModel.SemanticPreviewSelectedPath = null;
        viewModel.DefaultSelectedNode         = null;
    }

    private void RefreshMenuSources(MenuViewModel viewModel)
    {
        InitSideNavNodes(viewModel);
        InitMenuTreeNodes(viewModel);
        InitContextMenuItems(viewModel);
        InitMenuFlyoutMenuItems(viewModel);
    }

    private static string Lang(MenuShowCaseLangResourceKind resourceKind, string fallback)
    {
        return GalleryLocalization.Get(resourceKind, fallback);
    }

    private static string DisplayLang(MenuShowCaseLangResourceKind resourceKind, string fallback)
    {
        return Lang(resourceKind, fallback).Replace("_", string.Empty, StringComparison.Ordinal);
    }

    private void InitContextMenuItems(MenuViewModel viewModel)
    {
        viewModel.ContextMenuItems = new List<IMenuItemData>
        {
            new MenuItemData
            {
                Header       = Lang(MenuShowCaseLangResourceKind.P2HeaderCut, "Cut"),
                Icon         = new ScissorOutlined(),
                InputGesture = KeyGesture.Parse("Ctrl+X"),
            },
            new MenuItemData
            {
                Header       = Lang(MenuShowCaseLangResourceKind.P2HeaderCopy, "Copy"),
                Icon         = new CopyOutlined(),
                InputGesture = KeyGesture.Parse("Ctrl+C"),
            },
            new MenuItemData
            {
                Header       = Lang(MenuShowCaseLangResourceKind.P2HeaderDelete, "Delete"),
                Icon         = new DeleteOutlined(),
                InputGesture = KeyGesture.Parse("Ctrl+D"),
            },
            new MenuItemData
            {
                Header = Lang(MenuShowCaseLangResourceKind.P2HeaderPaste, "Paste"),
                Children =
                [
                    new MenuItemData
                    {
                        Header       = Lang(MenuShowCaseLangResourceKind.P2HeaderPaste, "Paste"),
                        Icon         = new FileDoneOutlined(),
                        InputGesture = KeyGesture.Parse("Ctrl+P")
                    },
                    new MenuItemData
                    {
                        Header       = Lang(MenuShowCaseLangResourceKind.P2HeaderPasteFromHistory, "Paste from History"),
                        InputGesture = KeyGesture.Parse("Ctrl+Shift+V")
                    }
                ]
            }
        };
    }

    private void InitMenuTreeNodes(MenuViewModel viewModel)
    {
        viewModel.MenuItems = new List<IMenuItemData>
        {
            new MenuItemData
            {
                Header = DisplayLang(MenuShowCaseLangResourceKind.P2HeaderFile, "File"),
                Children =
                [
                    new MenuItemData
                    {
                        Header       = Lang(MenuShowCaseLangResourceKind.P2HeaderNewTextFile, "New Text File"),
                        InputGesture = KeyGesture.Parse("Ctrl+N")
                    },
                    new MenuItemData
                    {
                        Header       = Lang(MenuShowCaseLangResourceKind.P2HeaderNewFile, "New File"),
                        InputGesture = KeyGesture.Parse("Ctrl+Alt+N")
                    },
                    new MenuItemData
                    {
                        Header       = Lang(MenuShowCaseLangResourceKind.P2HeaderNewWindow, "New Window"),
                        InputGesture = KeyGesture.Parse("Ctrl+Shift+N")
                    }
                ]
            },
            new MenuItemData
            {
                Header = DisplayLang(MenuShowCaseLangResourceKind.P2HeaderEdit, "Edit"),
                Children =
                [
                    new MenuItemData
                    {
                        Header       = Lang(MenuShowCaseLangResourceKind.P2HeaderUndo, "Undo"),
                        InputGesture = KeyGesture.Parse("Ctrl+Shift+Z")
                    },
                    new MenuSeparatorData(),
                    new MenuItemData
                    {
                        Header       = Lang(MenuShowCaseLangResourceKind.P2HeaderCut, "Cut"),
                        InputGesture = KeyGesture.Parse("Ctrl+X")
                    }
                ]
            },
            new MenuItemData
            {
                Header    = Lang(MenuShowCaseLangResourceKind.P2HeaderDisabledItem, "Disabled Item"),
                IsEnabled = false
            }
        };
    }

    private void InitSideNavNodes(MenuViewModel viewModel)
    {
        viewModel.SideNavTemplateNodes        = BuildSideNavNodes(out _);
        viewModel.ItemsSourceDemoSideNavNodes = BuildSideNavNodes(out _sideNavDefaultSelectedItem);
        viewModel.DefaultSelectedNode         = _sideNavDefaultSelectedItem;
    }

    private static List<INavNode> BuildSideNavNodes(out NavNode defaultSelected)
    {
        defaultSelected = new NavNode
        {
            Header  = Lang(MenuShowCaseLangResourceKind.P2HeaderOptionN4, "Option 4"),
            ItemKey = "Option4",
            Icon    = new TwitterOutlined()
        };
        return new List<INavNode>
        {
            new NavNode
            {
                Header  = Lang(MenuShowCaseLangResourceKind.P2HeaderNavigationOne, "Navigation One"),
                Icon    = new MailOutlined(),
                ItemKey = "1"
            },
            new NavNode
            {
                Header  = Lang(MenuShowCaseLangResourceKind.P2HeaderNavigationTwo, "Navigation Two"),
                Icon    = new AppstoreOutlined(),
                ItemKey = "2"
            },
            new NavNode
            {
                Header  = Lang(MenuShowCaseLangResourceKind.P2HeaderNavigationThreeSubmenu, "Navigation Three - Submenu"),
                Icon    = new SettingOutlined(),
                ItemKey = "3",
                Children =
                [
                    new NavNode
                    {
                        Header  = Lang(MenuShowCaseLangResourceKind.P2HeaderItemN1, "Item 1"),
                        ItemKey = "SubGroup1",
                        Children =
                        [
                            new NavNode
                            {
                                Header  = Lang(MenuShowCaseLangResourceKind.P2HeaderOptionN1, "Option 1"),
                                ItemKey = "Option1"
                            },
                            new NavNode
                            {
                                Header  = Lang(MenuShowCaseLangResourceKind.P2HeaderOptionN2, "Option 2"),
                                ItemKey = "Option2"
                            }
                        ]
                    },
                    new NavNode
                    {
                        Header  = Lang(MenuShowCaseLangResourceKind.P2HeaderItemN2, "Item 2"),
                        ItemKey = "SubGroup2",
                        Children =
                        [
                            new NavNode
                            {
                                Header  = Lang(MenuShowCaseLangResourceKind.P2HeaderOptionN3, "Option 3"),
                                ItemKey = "Option3"
                            },
                            defaultSelected
                        ]
                    }
                ]
            },
            new NavNode
            {
                Header  = Lang(MenuShowCaseLangResourceKind.P2HeaderNavigationFour, "Navigation Four"),
                ItemKey = "4"
            }
        };
    }

    private void InitMenuFlyoutMenuItems(MenuViewModel viewModel)
    {
        viewModel.MenuFlyoutItems = new List<IMenuItemData>
        {
            new MenuItemData
            {
                Header       = Lang(MenuShowCaseLangResourceKind.P2HeaderCut, "Cut"),
                InputGesture = KeyGesture.Parse("Ctrl+X"),
                Icon         = new ScissorOutlined(),
            },
            new MenuItemData
            {
                Header       = Lang(MenuShowCaseLangResourceKind.P2HeaderCopy, "Copy"),
                InputGesture = KeyGesture.Parse("Ctrl+C"),
                Icon         = new CopyOutlined(),
            },
            new MenuItemData
            {
                Header       = Lang(MenuShowCaseLangResourceKind.P2HeaderDelete, "Delete"),
                InputGesture = KeyGesture.Parse("Ctrl+D"),
                Icon         = new DeleteOutlined(),
            },
            new MenuItemData
            {
                Header = Lang(MenuShowCaseLangResourceKind.P2HeaderPaste, "Paste"),
                Children =
                [
                    new MenuItemData
                    {
                        Header       = Lang(MenuShowCaseLangResourceKind.P2HeaderPaste, "Paste"),
                        InputGesture = KeyGesture.Parse("Ctrl+P"),
                        Icon         = new FileDoneOutlined(),
                    },
                    new MenuSeparatorData(),
                    new MenuItemData
                    {
                        Header       = Lang(MenuShowCaseLangResourceKind.P2HeaderPasteFromHistory, "Paste from History"),
                        InputGesture = KeyGesture.Parse("Ctrl+Shift+V"),
                    }
                ]
            }
        };
    }
}
