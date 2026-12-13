using System.Collections.ObjectModel;
using AtomUI.Controls;
using ReactiveUI;

namespace AtomUIGallery.ShowCases.Timeline;

/// <summary>
/// Keeps the editable events and layout choices for a visit to the timeline page.
/// </summary>
public class TimelineViewModel : ReactiveObject, IRoutableViewModel
{
    /// <summary>
    /// Route key used by the Gallery navigation tree.
    /// </summary>
    public static EntityKey ID = "Timeline";

    /// <inheritdoc />
    public IScreen HostScreen { get; }

    /// <inheritdoc />
    public string UrlPathSegment { get; } = ID.ToString();

    /// <summary>
    /// Event times displayed by the editable data source example.
    /// </summary>
    public ObservableCollection<string> Events { get; } = ["09:00", "09:15", "09:30"];

    private bool _reverseTimelineIsReverse;
    private TimelineMode _selectedTimelineMode = TimelineMode.Start;

    /// <summary>
    /// Whether the example shows the pending event first.
    /// </summary>
    public bool ReverseTimelineIsReverse
    {
        get => _reverseTimelineIsReverse;
        set => this.RaiseAndSetIfChanged(ref _reverseTimelineIsReverse, value);
    }

    /// <summary>
    /// Position selected in the example with live mode switching.
    /// </summary>
    public TimelineMode SelectedTimelineMode
    {
        get => _selectedTimelineMode;
        set => this.RaiseAndSetIfChanged(ref _selectedTimelineMode, value);
    }

    /// <summary>
    /// Creates the page state for the specified Gallery screen.
    /// </summary>
    public TimelineViewModel(IScreen screen)
    {
        HostScreen = screen;
    }
}
