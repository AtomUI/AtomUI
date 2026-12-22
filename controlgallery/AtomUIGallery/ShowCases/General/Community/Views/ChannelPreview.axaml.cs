using AtomUI.GalleryKit.Desktop.Controls;
using Avalonia.Input;
using Avalonia.Media;

namespace AtomUIGallery.ShowCases.Community;

/// <summary>
/// Enlarges the original channel image while keeping the community page in place.
/// </summary>
public partial class ChannelPreview : GalleryOverlay
{
    /// <summary>
    /// Creates a resource dialog.
    /// </summary>
    public ChannelPreview()
    {
        InitializeComponent();
    }

    internal void Show(CommunityPage page, IImage source, string? title, string? description)
    {
        DialogTitle.Text = title;
        Description.Text = description;
        ChannelImage.Source = source;
        Open(page, CloseAction);
    }

    private void HandleBackdrop(object? sender, PointerPressedEventArgs e)
    {
        e.Handled = true;
        Close();
    }
}
