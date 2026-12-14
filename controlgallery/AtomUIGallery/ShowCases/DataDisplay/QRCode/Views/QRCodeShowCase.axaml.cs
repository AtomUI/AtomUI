using AtomUI.Controls;
using Avalonia.Interactivity;
using QRCodeControl = AtomUI.Desktop.Controls.QRCode;

namespace AtomUIGallery.ShowCases.QRCode;

/// <summary>
/// Demonstrates application-owned QR code input and refresh actions.
/// </summary>
public partial class QRCodeShowCase : GalleryReactiveUserControl<QRCodeViewModel>
{
    /// <summary>
    /// Resource catalog identifier for the page.
    /// </summary>
    public const string LanguageId = nameof(QRCodeShowCase);

    /// <summary>
    /// Creates the page with deferred examples.
    /// </summary>
    public QRCodeShowCase()
    {
        InitializeComponent();
    }

    private void HandleRefreshRequested(object? sender, EventArgs args)
    {
        if (sender is QRCodeControl code)
        {
            RefreshCode(code);
        }
    }

    private void HandleCustomRefresh(object? sender, RoutedEventArgs args)
    {
        if (sender is Avalonia.Controls.Button { Tag: QRCodeControl code })
        {
            RefreshCode(code);
        }
    }

    private static void RefreshCode(QRCodeControl code)
    {
        code.Value = "https://atomui.net/?refreshed";
        code.Status = QRCodeStatus.Active;
    }
}
