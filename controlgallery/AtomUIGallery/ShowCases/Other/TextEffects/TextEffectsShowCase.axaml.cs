using Avalonia.Interactivity;

namespace AtomUIGallery.ShowCases.TextEffects;

/// <summary>
/// Demonstrates reveal, label transitions and a busy text highlight.
/// </summary>
public partial class TextEffectsShowCase : GalleryReactiveUserControl<TextEffectsViewModel>
{
    /// <summary>
    /// Creates the text effects examples.
    /// </summary>
    public TextEffectsShowCase()
    {
        InitializeComponent();
    }

    private void ReplayReveal(object? sender, RoutedEventArgs e)
    {
        NarrowTitle.Replay();
        WideTitle.Replay();
    }

    private void ChangeLabel(object? sender, RoutedEventArgs e)
    {
        StatusLabel.Text = StatusLabel.Text switch
        {
            "Draft" => "Ready for review",
            "Ready for review" => "已发布",
            _ => "Draft"
        };
    }
}
