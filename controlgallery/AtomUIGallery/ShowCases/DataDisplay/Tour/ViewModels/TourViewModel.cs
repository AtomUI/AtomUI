using System.Collections.ObjectModel;
using AtomUI.Controls;
using Avalonia;
using AtomUI.Desktop.Controls;
using ReactiveUI;

namespace AtomUIGallery.ShowCases.Tour;

/// <summary>
/// Binds the editable tour examples to their current settings.
/// </summary>
public class TourViewModel : ReactiveObject, IRoutableViewModel
{
    /// <summary>
    /// Gallery route for the tour examples.
    /// </summary>
    public static EntityKey ID = "Tour";

    /// <summary>
    /// Screen hosting this showcase.
    /// </summary>
    public IScreen HostScreen { get; }

    /// <summary>
    /// The routing segment for the showcase.
    /// </summary>
    public string? UrlPathSegment => ID.ToString();

    private bool _basicCaseTourOpened;

    /// <summary>
    /// Whether the basic tour is open.
    /// </summary>
    public bool BasicCaseTourOpened
    {
        get => _basicCaseTourOpened;
        set => this.RaiseAndSetIfChanged(ref _basicCaseTourOpened, value);
    }

    private double _radius = 2;
    private double _horizontalGap = 6;
    private double _verticalGap = 6;

    /// <summary>
    /// Uniform corner radius selected by the slider.
    /// </summary>
    public double Radius
    {
        get => _radius;
        set
        {
            this.RaiseAndSetIfChanged(ref _radius, value);
            this.RaisePropertyChanged(nameof(CustomGapRadius));
        }
    }

    /// <summary>
    /// Left and right distances from the highlighted control.
    /// </summary>
    public double HorizontalGap
    {
        get => _horizontalGap;
        set
        {
            this.RaiseAndSetIfChanged(ref _horizontalGap, value);
            this.RaisePropertyChanged(nameof(CustomGap));
        }
    }

    /// <summary>
    /// Top and bottom distances from the highlighted control.
    /// </summary>
    public double VerticalGap
    {
        get => _verticalGap;
        set
        {
            this.RaiseAndSetIfChanged(ref _verticalGap, value);
            this.RaisePropertyChanged(nameof(CustomGap));
        }
    }

    /// <summary>
    /// The mask opening configured by the two gap sliders.
    /// </summary>
    public Thickness CustomGap => new(HorizontalGap, VerticalGap);

    /// <summary>
    /// The corner radii configured by the radius slider.
    /// </summary>
    public CornerRadius CustomGapRadius => new(Radius);

    private int _dynamicIndex;

    /// <summary>
    /// Zero-based index bound to the editable tour.
    /// </summary>
    public int DynamicIndex
    {
        get => _dynamicIndex;
        set => this.RaiseAndSetIfChanged(ref _dynamicIndex, value);
    }

    /// <summary>
    /// Localized items used by the custom description template.
    /// </summary>
    public IReadOnlyList<TourStepOption> DataSteps { get; }

    /// <summary>
    /// Live steps for the controlled navigation example.
    /// </summary>
    public ObservableCollection<TourStepOption> DynamicSteps { get; }

    /// <summary>
    /// Creates localized example steps for the hosting screen.
    /// </summary>
    /// <param name="screen">
    /// The host screen for this showcase.
    /// </param>
    public TourViewModel(IScreen screen)
    {
        HostScreen = screen;
        DataSteps =
        [
            Step(TourShowCaseLangResourceKind.P2TitleUploadFile, TourShowCaseLangResourceKind.P2DescriptionPutYourFilesHere),
            Step(TourShowCaseLangResourceKind.P2TitleSave, TourShowCaseLangResourceKind.P2DescriptionSaveYourChanges),
            Step(TourShowCaseLangResourceKind.P2TitleOtherActions, TourShowCaseLangResourceKind.P2DescriptionClickToSeeOtherActions)
        ];
        DynamicSteps = [DataSteps[0], DataSteps[1]];
    }

    /// <summary>
    /// Adds or removes the final step without replacing the collection.
    /// </summary>
    public void ToggleLastStep()
    {
        if (DynamicSteps.Count == DataSteps.Count)
        {
            DynamicSteps.RemoveAt(DynamicSteps.Count - 1);
        }
        else
        {
            DynamicSteps.Add(DataSteps[^1]);
        }
    }

    private static TourStepOption Step(TourShowCaseLangResourceKind title, TourShowCaseLangResourceKind description)
    {
        var localizer = global::AtomUI.ApplicationExtensions.GetLocalizer(Application.Current!);
        return new TourStepOption { Title = localizer?.Get(title), Description = localizer?.Get(description) };
    }
}
