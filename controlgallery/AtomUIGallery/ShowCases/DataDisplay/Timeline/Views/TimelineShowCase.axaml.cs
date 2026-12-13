using AtomUI.Controls;
using Avalonia.Interactivity;

namespace AtomUIGallery.ShowCases.Timeline;

/// <summary>
/// Demonstrates event collections, indicator templates and timeline layout modes.
/// </summary>
public partial class TimelineShowCase : GalleryReactiveUserControl<TimelineViewModel>
{
    /// <summary>
    /// Identifies the language catalog used by this page.
    /// </summary>
    public const string LanguageId = nameof(TimelineShowCase);

    /// <summary>
    /// Creates the timeline example page.
    /// </summary>
    public TimelineShowCase()
    {
        InitializeComponent();
    }

    private void ReverseButtonClick(object? sender, RoutedEventArgs e)
    {
        if (DataContext is TimelineViewModel viewModel)
        {
            viewModel.ReverseTimelineIsReverse = !viewModel.ReverseTimelineIsReverse;
        }
    }

    private void AddEvent(object? sender, RoutedEventArgs e)
    {
        if (DataContext is TimelineViewModel model)
        {
            model.Events.Add(DateTime.Now.ToString("HH:mm:ss"));
        }
    }

    private void MoveEvent(object? sender, RoutedEventArgs e)
    {
        if (DataContext is TimelineViewModel model && model.Events.Count > 1)
        {
            model.Events.Move(0, model.Events.Count - 1);
        }
    }

    private void RemoveEvent(object? sender, RoutedEventArgs e)
    {
        if (DataContext is TimelineViewModel model && model.Events.Count > 0)
        {
            model.Events.RemoveAt(model.Events.Count - 1);
        }
    }

    private void ModeChecked(object? sender, RoutedEventArgs e)
    {
        if (sender is AtomUIRadioButton { IsChecked: true, Tag: TimelineMode mode } &&
            DataContext is TimelineViewModel viewModel)
        {
            viewModel.SelectedTimelineMode = mode;
        }
    }
}
