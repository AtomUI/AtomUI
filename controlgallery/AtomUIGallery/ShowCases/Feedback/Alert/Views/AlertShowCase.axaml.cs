using Avalonia.Controls;
using Avalonia.Interactivity;
using DesktopAlert = AtomUI.Desktop.Controls.Alert;

namespace AtomUIGallery.ShowCases.Alert;

/// <summary>
/// Demonstrates inline alerts, including how a host can hide and restore a dismissed message.
/// </summary>
public partial class AlertShowCase : GalleryReactiveUserControl<AlertViewModel>
{
    /// <summary>
    /// Identifies the language resources for this page.
    /// </summary>
    public const string LanguageId = nameof(AlertShowCase);

    public AlertShowCase()
    {
        InitializeComponent();
    }

    private void HandleCloseRequest(object? sender, EventArgs e)
    {
        if (sender is DesktopAlert alert)
        {
            alert.IsVisible = false;
        }
    }

    private void HandleRestoreAlerts(object? sender, RoutedEventArgs e)
    {
        if (sender is Avalonia.Controls.Button { Parent: StackPanel panel })
        {
            foreach (var child in panel.Children)
            {
                if (child is DesktopAlert alert)
                {
                    alert.IsVisible = true;
                }
            }
        }
    }
}
