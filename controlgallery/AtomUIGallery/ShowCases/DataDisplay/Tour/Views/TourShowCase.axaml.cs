using AtomUI.Desktop.Controls;
using Avalonia.Interactivity;

namespace AtomUIGallery.ShowCases.Tour;

public partial class TourShowCase : GalleryReactiveUserControl<TourViewModel>
{
    public const string LanguageId = nameof(TourShowCase);

    public TourShowCase()
    {
        InitializeComponent();
    }

    private void HandleBasicBeginTour(object? sender, RoutedEventArgs e)
    {
        if (DataContext is TourViewModel vm)
        {
            vm.BasicCaseTourOpened = true;
        }
    }

    private void HandleBeginTour(object? sender, RoutedEventArgs e)
    {
        if (sender is AtomUIButton { Tag: AtomUITour tour })
        {
            tour.ShowTour();
        }
    }

    private void HandleToggleLast(object? sender, RoutedEventArgs e)
    {
        if (DataContext is TourViewModel vm)
        {
            vm.ToggleLastStep();
        }
    }
}

/// <summary>
/// Closes the current tour without completing its final step.
/// </summary>
public sealed class SkipTourActionButton : AtomUIButton, ITourAction
{
    private AtomUITour? _tour;

    /// <inheritdoc />
    public int StepCount { get; set; }
    /// <inheritdoc />
    public int ActiveIndex { get; set; }
    /// <inheritdoc />
    public TourStyleType StyleType { get; set; }

    /// <inheritdoc />
    public void NotifyAttached(AtomUITour tour) => _tour = tour;

    /// <inheritdoc />
    public void NotifyDetached() => _tour = null;

    /// <inheritdoc />
    protected override void OnClick()
    {
        base.OnClick();
        _tour?.HideTour();
    }
}
