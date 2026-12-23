using System.ComponentModel;
using System.Reactive;
using AtomUI;
using AtomUI.Desktop.Controls;
using AtomUI.Theme;
using AtomUIGallery.Workspace.ViewModels;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Data.Converters;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Media.Immutable;
using Avalonia.Styling;
using Avalonia.Threading;

namespace AtomUIGallery.Workspace.Views;

/// <summary>
/// Window capabilities and workspace appearance share the same modal surface.
/// </summary>
public partial class WorkspacePreferences : Dialog
{
    /// <summary>
    /// Limits the surface to 95% of the window after the two 15 DIP outer insets.
    /// </summary>
    public static IValueConverter MaximumHeight { get; } =
        new FuncValueConverter<double, double>(static height => Math.Max(0, height - 30) * 0.95);

    /// <summary>
    /// Keeps the entire swatch row in the initial viewport. The two gaps above it share
    /// the height reduction, with a minimum gap of 12 DIP.
    /// </summary>
    public static IValueConverter SectionMargin { get; } =
        new FuncValueConverter<double, Thickness>(static height =>
            new Thickness(0, Math.Clamp(20 - (386 - height) / 2, 12, 20), 0, 10));

    /// <summary>
    /// Keeps the body 14 DIP below the header and 21 DIP above the footer. The dialog already
    /// contributes part of both gaps, depending on its design language and density.
    /// </summary>
    public static IMultiValueConverter BodyPadding { get; } =
        new FuncMultiValueConverter<object?, Thickness>(static values => values switch
        {
            [Thickness header, Thickness loading] =>
                new Thickness(9, Math.Max(0, 14 - header.Bottom), 9, Math.Max(0, 21 - loading.Bottom)),
            _ => new Thickness(9, 0)
        });

    /// <summary>
    /// Uses the selected swatch or the Gallery reference accent for the current design language.
    /// </summary>
    public static IMultiValueConverter SwitchAccent { get; } =
        new FuncMultiValueConverter<object?, IBrush>(static values => new ImmutableSolidColorBrush(values switch
        {
            [Color accent, _, _] => accent,
            [_, string language, ThemeVariant variant] => DefaultAccent(language.Split('.')[0], variant == ThemeVariant.Dark),
            _ => DefaultAccent("AntDesign", false)
        }));

    private static Color DefaultAccent(string? family, bool dark) => family switch
    {
        "PrimeNG" => Color.FromRgb(0x0B, 0xAA, 0x83),
        "Shadcn" => dark ? Color.FromRgb(0xE5, 0xE7, 0xED) : Color.FromRgb(0x27, 0x28, 0x2E),
        _ => Color.FromRgb(0x23, 0x6A, 0xFF)
    };

    private WorkspaceWindowViewModel? _model;
    private WorkspaceAppearanceMenu? _tools;
    private bool _refreshing;
    private bool _openAdvanced;

    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(Dialog);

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
        if (owner.Content is not Panel workspace || workspace.Classes.Contains("gallery-modal"))
        {
            return;
        }

        var dialog = new WorkspacePreferences { _model = model, _tools = tools };
        dialog.WindowOptions.DataContext = owner;
        dialog.Classes.Set("window", windowOptions);
        dialog.RowPin.IsVisible = !OperatingSystem.IsLinux() || owner.TryGetPlatformHandle()?.HandleDescriptor == "XID";
        dialog.WindowOptions.IsVisible = windowOptions;
        dialog.AppearanceOptions.IsVisible = dialog.Advanced.IsVisible = !windowOptions;
        if (!windowOptions)
        {
            dialog.RefreshOptions();
        }

        workspace.Children.Add(dialog);
        workspace.Classes.Add("gallery-modal");
        dialog.Opened += dialog.HandleOpened;
        dialog.Closed += dialog.HandleClosed;
        dialog.IsOpen = true;
    }

    private void HandleOpened(object? sender, EventArgs e)
    {
        if (AppearanceOptions.IsVisible && _model is { } model)
        {
            RefreshOptions();
            model.PropertyChanged += HandleOptionsChanged;
            DisplayMode.SelectionChanged += HandleSelectionChanged;
            DesignLanguage.SelectionChanged += HandleSelectionChanged;
            Colors.SelectionChanged += HandleSelectionChanged;
            InterfaceLanguage.SelectionChanged += HandleSelectionChanged;
        }
    }

    private void HandleClosed(object? sender, EventArgs e)
    {
        if (_model is not null)
        {
            _model.PropertyChanged -= HandleOptionsChanged;
        }
        if (Parent is Panel workspace)
        {
            workspace.Classes.Remove("gallery-modal");
            workspace.Children.Remove(this);
        }
        if (_openAdvanced && _tools is { } tools)
        {
            Dispatcher.UIThread.Post(tools.OpenAdvanced);
        }
    }

    private void HandleOptionsChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(WorkspaceWindowViewModel.CurrentDesignLanguage)
            or nameof(WorkspaceWindowViewModel.BrandColor) or nameof(WorkspaceWindowViewModel.CanChooseBrandColor)
            or nameof(WorkspaceWindowViewModel.AppearanceMode)
            or nameof(WorkspaceWindowViewModel.IsZhCN) or nameof(WorkspaceWindowViewModel.IsEnUS))
        {
            RefreshOptions();
        }
    }

    private static Color? GetSwatch(SegmentedItem item)
    {
        return item.Content is Ellipse { Fill: ISolidColorBrush brush } ? brush.Color : null;
    }

    private void RefreshOptions()
    {
        if (_model is not { } model)
        {
            return;
        }

        _refreshing = true;
        try
        {
            var family = model.CurrentDesignLanguage?.Split('.')[0];
            var dark = Application.Current?.GetThemeManager()?.CurrentTheme?.Appearance == ThemeAppearance.Dark;
            DisplayMode.SelectedIndex = dark ? 1 : 0;
            DesignLanguage.SelectedItem = DesignLanguage.Items.OfType<SegmentedItem>()
                .FirstOrDefault(item => Equals(item.Tag, family));
            InterfaceLanguage.SelectedIndex = model.IsZhCN ? 0 : model.IsEnUS ? 1 : -1;
            Colors.IsEnabled = model.CanChooseBrandColor;
            var accent = model.BrandColor ?? DefaultAccent(family, dark);
            Colors.SelectedItem = Colors.Items.OfType<SegmentedItem>().FirstOrDefault(item => GetSwatch(item) == accent);
        }
        finally
        {
            _refreshing = false;
        }
    }

    private void HandleSelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (_refreshing || _model is not { } model ||
            sender is not Segmented { SelectedItem: SegmentedItem item } options)
        {
            return;
        }

        if (options == DisplayMode)
        {
            var mode = options.SelectedIndex == 0 ? ThemePreference.Light : ThemePreference.Dark;
            model.SetAppearanceModeCommand.Execute(mode).Subscribe();
        }
        else if (options == InterfaceLanguage)
        {
            var command = options.SelectedIndex == 0 ? model.SwitchToZhCNCommand : model.SwitchToEnUSCommand;
            command.Execute(Unit.Default).Subscribe();
        }
        else if (options == DesignLanguage && item.Tag is string family)
        {
            _tools?.SelectFamily(family);
        }
        else if (options == Colors && GetSwatch(item) is { } color)
        {
            model.SetBrandColorCommand.Execute(color).Subscribe();
        }
    }

    private void HandleAdvanced(object? sender, RoutedEventArgs e)
    {
        _openAdvanced = true;
        Done();
    }
}
