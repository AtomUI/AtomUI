using System.Reactive.Linq;
using AtomUI;
using AtomUI.Fonts.AlibabaPuHuiTi;
using AtomUI.Fonts.AlibabaSans;
using AtomUI.GalleryKit.Desktop.Configuration;
using AtomUI.GalleryKit.Desktop.Shell;
using AtomUIGallery.Localization;
using AtomUIGallery.Workspace.ViewModels;
using AtomUIGallery.Workspace.Views;
using Avalonia.Controls;
using Avalonia.Markup.Xaml.MarkupExtensions;
using Avalonia.Media;
using ReactiveUI;
using DesktopMenu = AtomUI.Desktop.Controls.Menu;
using DesktopMenuItem = AtomUI.Desktop.Controls.MenuItem;

namespace AtomUIGallery.Browser;

internal sealed class BrowserGalleryView : GalleryBrowserShellView
{
    private static readonly FontFamily s_appFontFamily =
        FontFamily.Parse($"{AlibabaSansFontConstants.FontFamily}, {AlibabaPuHuiTiFontConstants.FontFamily}, $Default");

    public BrowserGalleryView()
        : base(GalleryKitConfigurationProvider.GetRequired(),
               _ => new WorkspaceWindowViewModel(),
               CreateNavigationView,
               CreateSettingsMenu)
    {
        FontFamily = s_appFontFamily;
    }

    private static Control CreateSettingsMenu(GalleryWorkspaceViewModel viewModel)
    {
        var directionMenu = new DesktopMenuItem();
        directionMenu.Bind(DesktopMenuItem.HeaderProperty,
            new DynamicResourceExtension(WorkspaceWindowLangResourceKind.MenuItemLayoutDirection));
        directionMenu.Items.Add(CreateOption(FlowDirectionMode.FollowLanguage,
            WorkspaceWindowLangResourceKind.MenuItemLayoutDirectionFollowLanguage));
        directionMenu.Items.Add(CreateOption(FlowDirectionMode.LeftToRight,
            WorkspaceWindowLangResourceKind.MenuItemLayoutDirectionLeftToRight));
        directionMenu.Items.Add(CreateOption(FlowDirectionMode.RightToLeft,
            WorkspaceWindowLangResourceKind.MenuItemLayoutDirectionRightToLeft));
        return new DesktopMenu
        {
            PopupHostMode = AtomUI.Desktop.Controls.PopupHostMode.Overlay,
            Items = { directionMenu }
        };

        DesktopMenuItem CreateOption(FlowDirectionMode mode, WorkspaceWindowLangResourceKind resource)
        {
            var option = new DesktopMenuItem
            {
                GroupName = "LayoutDirection",
                ToggleType = MenuItemToggleType.Radio
            };
            option.Bind(DesktopMenuItem.HeaderProperty, new DynamicResourceExtension(resource));
            option.Bind(DesktopMenuItem.IsCheckedProperty,
                viewModel.Changed
                    .Where(change => change.PropertyName == nameof(GalleryWorkspaceViewModel.LayoutDirectionMode))
                    .Select(_ => viewModel.LayoutDirectionMode == mode)
                    .StartWith(viewModel.LayoutDirectionMode == mode));
            option.Click += (_, _) => viewModel.LayoutDirectionMode = mode;
            return option;
        }
    }

    private static Control CreateNavigationView(GalleryWorkspaceViewModel workspaceViewModel)
    {
        var viewModel = (WorkspaceWindowViewModel)workspaceViewModel;
        return new CaseNavigation
        {
            Name      = "ShowCaseNavigation",
            ViewModel = viewModel.CaseNavigation
        };
    }
}
