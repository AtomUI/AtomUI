using System.Collections.ObjectModel;
using AtomUI.Controls;
using Avalonia;
using AtomUI.Desktop.Controls;
using ReactiveUI;

namespace AtomUIGallery.ShowCases.Tour;

public class TourViewModel : ReactiveObject, IRoutableViewModel
{
    public static EntityKey ID = "Tour";

    public IScreen HostScreen { get; }

    public string? UrlPathSegment => ID.ToString();

    private bool _basicCaseTourOpened;

    public bool BasicCaseTourOpened
    {
        get => _basicCaseTourOpened;
        set => this.RaiseAndSetIfChanged(ref _basicCaseTourOpened, value);
    }

    private double _customGapRadius = 2;

    public double CustomGapRadius
    {
        get => _customGapRadius;
        set => this.RaiseAndSetIfChanged(ref _customGapRadius, value);
    }

    private double _customGapOffsetX;

    public double CustomGapOffsetX
    {
        get => _customGapOffsetX;
        set => this.RaiseAndSetIfChanged(ref _customGapOffsetX, value);
    }

    private double _customGapOffsetY;

    public double CustomGapOffsetY
    {
        get => _customGapOffsetY;
        set => this.RaiseAndSetIfChanged(ref _customGapOffsetY, value);
    }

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
