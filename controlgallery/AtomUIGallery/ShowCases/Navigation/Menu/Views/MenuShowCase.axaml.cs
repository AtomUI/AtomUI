using System.Reactive.Disposables;
using System.Reactive.Disposables.Fluent;
using AtomUI.Desktop.Controls;
using AtomUI.Icons.AntDesign;
using AtomUIGallery.Utils;
using Avalonia.Input;
using Avalonia.Interactivity;

namespace AtomUIGallery.ShowCases.Menu;

/// <summary>
/// Demonstrates menu bars, context menus and flyouts with localized entries and semantic styles.
/// </summary>
public partial class MenuShowCase : GalleryReactiveUserControl<MenuViewModel>
{
    /// <summary>
    /// Identifies the language resources for the menu examples.
    /// </summary>
    public const string LanguageId = nameof(MenuShowCase);

    // The plain Menu preview shows popup parts whose content lives outside the visual root.
    private readonly SemanticPreviewPopupRoots _semanticPreviewPopupRoots = new();

    /// <summary>
    /// Initializes the examples and refreshes the active menu data when the language changes.
    /// </summary>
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

    private void HandleMenuOpened(object? sender, RoutedEventArgs args)
    {
        if (sender is AtomUI.Desktop.Controls.Menu { DataContext: MenuViewModel model })
        {
            model.MenuLifecycle = nameof(AtomUI.Desktop.Controls.Menu.Opened);
        }
    }

    private void HandleMenuClosed(object? sender, RoutedEventArgs args)
    {
        if (sender is AtomUI.Desktop.Controls.Menu { DataContext: MenuViewModel model })
        {
            model.MenuLifecycle = nameof(AtomUI.Desktop.Controls.Menu.Closed);
        }
    }

    private void HandleMenuCloseCompleted(object? sender, EventArgs args)
    {
        if (sender is AtomUI.Desktop.Controls.Menu { DataContext: MenuViewModel model })
        {
            model.MenuLifecycle = "Closed → CloseCompleted";
        }
    }

    private void HandlePopupHostSemanticPreviewLoaded(object? sender, RoutedEventArgs args)
    {
        _semanticPreviewPopupRoots.Attach(sender);
    }

    private void HandlePopupHostSemanticPreviewUnloaded(object? sender, RoutedEventArgs args)
    {
        _semanticPreviewPopupRoots.Detach(sender);
    }

    /// <inheritdoc />
    protected override void OnDataContextChanged(EventArgs e)
    {
        base.OnDataContextChanged(e);
        // Initial data belongs to the activation. A live view can also receive another view model.
        if (IsLoaded)
        {
            RefreshCurrentViewModelData();
        }
    }

    private void RefreshCurrentViewModelData()
    {
        if (DataContext is MenuViewModel viewModel)
        {
            InitMenuTreeNodes(viewModel);
            InitContextMenuItems(viewModel);
            InitMenuFlyoutMenuItems(viewModel);
        }
    }

    private void ClearCurrentViewModelData()
    {
        if (DataContext is not MenuViewModel viewModel)
        {
            return;
        }

        viewModel.MenuItems        = null;
        viewModel.MenuFlyoutItems  = null;
        viewModel.ContextMenuItems = null;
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
                {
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
                }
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
                {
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
                }
            },
            new MenuItemData
            {
                Header = DisplayLang(MenuShowCaseLangResourceKind.P2HeaderEdit, "Edit"),
                Children =
                {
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
                }
            },
            new MenuItemData
            {
                Header    = Lang(MenuShowCaseLangResourceKind.P2HeaderDisabledItem, "Disabled Item"),
                IsEnabled = false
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
                {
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
                }
            }
        };
    }
}
