using AtomUI;
using AtomUI.Controls;
using AtomUI.Desktop.Controls;
using Avalonia.Controls;
using ReactiveUI;

namespace AtomUIGallery.ShowCases.DatePicker;

public class DatePickerViewModel : ReactiveObject, IRoutableViewModel
{
    public static EntityKey ID = "DatePicker";

    public IScreen HostScreen { get; }

    public string? UrlPathSegment => ID.ToString();

    private CustomizableSizeType _pickerSizeType = CustomizableSizeType.Middle;

    public CustomizableSizeType PickerSizeType
    {
        get => _pickerSizeType;
        set => this.RaiseAndSetIfChanged(ref _pickerSizeType, value);
    }

    private PlacementMode _pickerPlacement;

    public PlacementMode PickerPlacement
    {
        get => _pickerPlacement;
        set => this.RaiseAndSetIfChanged(ref _pickerPlacement, value);
    }

    private List<ISelectOption>? _pickerTypeOptions;

    public List<ISelectOption>? PickerTypeOptions
    {
        get => _pickerTypeOptions;
        set => this.RaiseAndSetIfChanged(ref _pickerTypeOptions, value);
    }

    private ISelectOption? _selectedPickerOption;

    public ISelectOption? SelectedPickerOption
    {
        get => _selectedPickerOption;
        set
        {
            this.RaiseAndSetIfChanged(ref _selectedPickerOption, value);
            this.RaisePropertyChanged(nameof(IsTimePickerVisible));
            this.RaisePropertyChanged(nameof(IsDatePickerVisible));
            this.RaisePropertyChanged(nameof(SelectedPickerMode));
            this.RaisePropertyChanged(nameof(SelectedPickerPlaceholderText));
        }
    }

    public bool IsTimePickerVisible => SelectedPickerType == PickerTypeTime;

    public bool IsDatePickerVisible => !IsTimePickerVisible;

    public DatePickerMode SelectedPickerMode => SelectedPickerType switch
    {
        PickerTypeWeek => DatePickerMode.Week,
        PickerTypeMonth => DatePickerMode.Month,
        PickerTypeQuarter => DatePickerMode.Quarter,
        PickerTypeYear => DatePickerMode.Year,
        _ => DatePickerMode.Date
    };

    public string SelectedPickerPlaceholderText => SelectedPickerType switch
    {
        PickerTypeTime => DatePickerShowCaseLanguage.Get(DatePickerShowCaseLangResourceKind.P2PlaceholderTextSelectTime, "Select time"),
        PickerTypeDate => DatePickerShowCaseLanguage.Get(DatePickerShowCaseLangResourceKind.P2PlaceholderTextSelectDate, "Select date"),
        PickerTypeWeek => DatePickerShowCaseLanguage.Get(DatePickerShowCaseLangResourceKind.P2PlaceholderTextSelectWeek, "Select week"),
        PickerTypeMonth => DatePickerShowCaseLanguage.Get(DatePickerShowCaseLangResourceKind.P2PlaceholderTextSelectMonth, "Select month"),
        PickerTypeQuarter => DatePickerShowCaseLanguage.Get(DatePickerShowCaseLangResourceKind.P2PlaceholderTextSelectQuarter, "Select quarter"),
        PickerTypeYear => DatePickerShowCaseLanguage.Get(DatePickerShowCaseLangResourceKind.P2PlaceholderTextSelectYear, "Select year"),
        _ => DatePickerShowCaseLanguage.Get(DatePickerShowCaseLangResourceKind.P2PlaceholderTextSelectTime, "Select time")
    };

    private DateTime? _boundSelectedDateTime = new DateTime(2026, 7, 5);

    public DateTime? BoundSelectedDateTime
    {
        get => _boundSelectedDateTime;
        set
        {
            this.RaiseAndSetIfChanged(ref _boundSelectedDateTime, value);
            this.RaisePropertyChanged(nameof(BoundSelectedDateTimeText));
        }
    }

    public string BoundSelectedDateTimeText =>
        BoundSelectedDateTime?.ToString("yyyy-MM-dd", GalleryLocalization.GetFormattingCulture()) ?? "-";

    private DateTimeRange? _boundDates = new(new DateTime(2026, 7, 6), new DateTime(2026, 7, 12));

    /// <summary>
    /// The complete or partial selection shared by the date editor and the endpoint actions.
    /// </summary>
    public DateTimeRange? BoundDates
    {
        get => _boundDates;
        set => this.RaiseAndSetIfChanged(ref _boundDates, value);
    }

    private DateTime? _boundStartDateTime = new DateTime(2026, 7, 6);

    /// <summary>
    /// Gets or sets the start of the range in the two-way binding example.
    /// </summary>
    public DateTime? BoundStartDateTime
    {
        get => _boundStartDateTime;
        set
        {
            this.RaiseAndSetIfChanged(ref _boundStartDateTime, value);
            this.RaisePropertyChanged(nameof(BoundRangeSelectedDateText));
        }
    }

    private DateTime? _boundEndDateTime = new DateTime(2026, 7, 12);

    /// <summary>
    /// Gets or sets the end of the range in the two-way binding example.
    /// </summary>
    public DateTime? BoundEndDateTime
    {
        get => _boundEndDateTime;
        set
        {
            this.RaiseAndSetIfChanged(ref _boundEndDateTime, value);
            this.RaisePropertyChanged(nameof(BoundRangeSelectedDateText));
        }
    }

    public string BoundRangeSelectedDateText
    {
        get
        {
            var culture = GalleryLocalization.GetFormattingCulture();
            var startText = BoundStartDateTime?.ToString("yyyy-MM-dd", culture) ?? "-";
            var endText   = BoundEndDateTime?.ToString("yyyy-MM-dd", culture) ?? "-";
            return $"{startText} → {endText}";
        }
    }

    public DatePickerViewModel(IScreen screen)
    {
        HostScreen = screen;
    }

    private DateTime? _semanticPreviewStart = DateTime.Today;

    /// <summary>
    /// Gets or sets the start shown in the semantic part preview. Defaults to today.
    /// </summary>
    public DateTime? SemanticPreviewStart
    {
        get => _semanticPreviewStart;
        set => this.RaiseAndSetIfChanged(ref _semanticPreviewStart, value);
    }

    private DateTime? _semanticPreviewEnd = DateTime.Today.AddDays(16);

    /// <summary>
    /// Gets or sets the end shown in the semantic part preview. Defaults to 16 days from today.
    /// </summary>
    public DateTime? SemanticPreviewEnd
    {
        get => _semanticPreviewEnd;
        set => this.RaiseAndSetIfChanged(ref _semanticPreviewEnd, value);
    }

    /// <summary>
    /// Sets the picker size from the index of the checked option.
    /// </summary>
    public void HandlePickerSizeTypeOptionChecked(object? sender, OptionCheckedEventArgs args)
    {
        PickerSizeType = args.Index switch
        {
            0 => CustomizableSizeType.Large,
            2 => CustomizableSizeType.Small,
            3 => CustomizableSizeType.Custom,
            _ => CustomizableSizeType.Middle
        };
    }

    public void HandlePickerPlacementCheckedChanged(object? sender, OptionCheckedEventArgs args)
    {
        if (args.Index == 0)
        {
            PickerPlacement = PlacementMode.TopEdgeAlignedLeft;
        }
        else if (args.Index == 1)
        {
            PickerPlacement = PlacementMode.TopEdgeAlignedRight;
        }
        else if (args.Index == 2)
        {
            PickerPlacement = PlacementMode.BottomEdgeAlignedLeft;
        }
        else
        {
            PickerPlacement = PlacementMode.BottomEdgeAlignedRight;
        }
    }

    internal const string PickerTypeTime = "time";
    internal const string PickerTypeDate = "date";
    internal const string PickerTypeWeek = "week";
    internal const string PickerTypeMonth = "month";
    internal const string PickerTypeQuarter = "quarter";
    internal const string PickerTypeYear = "year";

    private string SelectedPickerType => SelectedPickerOption?.Content?.ToString() ?? PickerTypeTime;
}
