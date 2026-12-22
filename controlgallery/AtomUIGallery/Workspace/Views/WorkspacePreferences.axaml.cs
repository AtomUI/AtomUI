using System.ComponentModel;
using AtomUI;
using AtomUI.GalleryKit.Desktop.Controls;
using AtomUI.Localization;
using AtomUI.Theme;
using AtomUIGallery.Localization;
using AtomUIGallery.Workspace.ViewModels;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Threading;

namespace AtomUIGallery.Workspace.Views;

/// <summary>
/// Window capabilities and workspace appearance share the same modal surface.
/// </summary>
public partial class WorkspacePreferences : GalleryOverlay
{
    private WorkspaceWindowViewModel? _model;
    private WorkspaceAppearanceMenu? _tools;

    /// <summary>
    /// Creates the workspace dialog.
    /// </summary>
    public WorkspacePreferences()
    {
        InitializeComponent();
    }

    internal static void Show(WorkspaceWindow owner, WorkspaceAppearanceMenu tools,
                              WorkspaceWindowViewModel model, bool windowOptions)
    {
        var dialog = new WorkspacePreferences { _model = model, _tools = tools };
        dialog.WindowOptions.DataContext = owner;
        dialog.Commands.Classes.Set("window", windowOptions);
        dialog.RowPin.IsVisible = !OperatingSystem.IsLinux() || owner.TryGetPlatformHandle()?.HandleDescriptor == "XID";
        dialog.WindowOptions.IsVisible = windowOptions;
        dialog.AppearanceOptions.IsVisible = dialog.Advanced.IsVisible = !windowOptions;
        dialog.DialogTitle.Text = Application.Current?.GetLocalizer()?.Get(windowOptions
            ? WorkspaceWindowLangResourceKind.MenuItemWindowOptions : WorkspaceWindowLangResourceKind.Preferences);
        dialog.RefreshOptions();
        dialog.Open(owner, dialog.CloseAction);
    }

    /// <inheritdoc />
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        if (_model is not null)
        {
            _model.PropertyChanged += HandleOptionsChanged;
        }
    }

    /// <inheritdoc />
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        if (_model is not null)
        {
            _model.PropertyChanged -= HandleOptionsChanged;
        }
        base.OnDetachedFromVisualTree(e);
    }

    private void HandleOptionsChanged(object? sender, PropertyChangedEventArgs e)
    {
        RefreshOptions();
    }

    private void RefreshOptions()
    {
        if (_model is not { } model || !AppearanceOptions.IsVisible)
        {
            return;
        }
        var family = model.CurrentDesignLanguage?.Split('.')[0];
        var dark = Application.Current?.GetThemeManager()?.CurrentTheme?.Appearance == ThemeAppearance.Dark;
        Light.Classes.Set("chosen", !dark);
        Dark.Classes.Set("chosen", dark);
        AntDesign.Classes.Set("chosen", family == "AntDesign");
        PrimeNG.Classes.Set("chosen", family == "PrimeNG");
        Shadcn.Classes.Set("chosen", family == "Shadcn");
        Chinese.Classes.Set("chosen", model.IsZhCN);
        English.Classes.Set("chosen", model.IsEnUS);
        Colors.IsEnabled = model.CanChooseBrandColor;
        foreach (var button in Colors.Children.OfType<Button>())
        {
            button.Classes.Set("chosen", button.Tag is string color && Color.Parse(color) == (model.BrandColor ?? Color.Parse("#236AFF")));
        }
        DialogTitle.Text = Application.Current?.GetLocalizer()?.Get(WorkspaceWindowLangResourceKind.Preferences);
    }

    private void HandleOption(object? sender, RoutedEventArgs e)
    {
        if (_model is not { } model || sender is not Button button)
        {
            return;
        }
        if (button == Light || button == Dark)
        {
            model.SetAppearanceModeCommand.Execute(button == Light ? ThemePreference.Light : ThemePreference.Dark).Subscribe();
        }
        else if (button == Chinese || button == English)
        {
            Application.Current?.GetLanguageManager()?.ChangeLanguage(button == Chinese ? LanguageTags.ZhCN : LanguageTags.EnUS);
        }
        else if (button.Name is { } family)
        {
            _tools?.SelectFamily(family);
        }
        RefreshOptions();
    }

    private void HandleColor(object? sender, RoutedEventArgs e)
    {
        if (sender is Button { Tag: string color })
        {
            _model?.SetBrandColorCommand.Execute(Color.Parse(color)).Subscribe();
        }
    }

    private void HandleAdvanced(object? sender, RoutedEventArgs e)
    {
        Close();
        Dispatcher.UIThread.Post(() => _tools?.OpenAdvanced());
    }

    private void HandleBackdrop(object? sender, PointerPressedEventArgs e)
    {
        e.Handled = true;
        Close();
    }
}
