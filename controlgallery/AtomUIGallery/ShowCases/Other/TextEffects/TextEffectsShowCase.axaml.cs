using AtomUI.Controls;
using Avalonia.Controls;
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

    private void HandleReplayReveal(object? sender, RoutedEventArgs e)
    {
        if (sender is Control { Parent: StackPanel panel })
        {
            foreach (var title in panel.Children.OfType<TextReveal>())
            {
                title.Replay();
            }
        }
    }

    private void HandleChangeLabel(object? sender, RoutedEventArgs e)
    {
        if (sender is Control { Parent: WrapPanel panel } && panel.Children.OfType<TextMorph>().FirstOrDefault() is { } label)
        {
            label.Text = label.Text switch
            {
                "Draft" => "Ready for review",
                "Ready for review" => "已发布",
                _ => "Draft"
            };
        }
    }
}
