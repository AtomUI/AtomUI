using Avalonia.Controls;
using Avalonia.Interactivity;

namespace AtomUIGallery.ShowCases.Tag;

/// <summary>
/// Demonstrates tag colors, selection, close requests and semantic styles.
/// </summary>
public partial class TagShowCase : GalleryReactiveUserControl<TagViewModel>
{
    /// <summary>
    /// Resource catalog identifier for this page.
    /// </summary>
    public const string LanguageId = nameof(TagShowCase);

    /// <summary>
    /// Loads the tag examples and their deferred templates.
    /// </summary>
    public TagShowCase()
    {
        InitializeComponent();
    }

    private void HandleTagClosed(object? sender, RoutedEventArgs args)
    {
        if (sender is Control { DataContext: TagViewModel model })
        {
            model.IsTagClosed = true;
        }
    }

    private void HandleRestoreTag(object? sender, RoutedEventArgs args)
    {
        if (sender is Control { DataContext: TagViewModel model })
        {
            model.IsTagClosed = false;
        }
    }
}
