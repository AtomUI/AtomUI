using AtomUI;
using AtomUI.Controls;
using AtomUI.Desktop.Controls;
using ReactiveUI;

namespace AtomUIGallery.ShowCases.TimePicker;

public class TimePickerViewModel : ReactiveObject, IRoutableViewModel
{
    public static EntityKey ID = "TimePicker";

    public IScreen HostScreen { get; }

    public string? UrlPathSegment => ID.ToString();

    private CustomizableSizeType _pickerSizeType = CustomizableSizeType.Middle;

    public CustomizableSizeType PickerSizeType
    {
        get => _pickerSizeType;
        set => this.RaiseAndSetIfChanged(ref _pickerSizeType, value);
    }

    private TimeOnly? _boundSelectedTime = new(10, 9, 20);

    /// <summary>
    /// The committed time shared with the noon and clear buttons.
    /// </summary>
    public TimeOnly? BoundSelectedTime
    {
        get => _boundSelectedTime;
        set
        {
            this.RaiseAndSetIfChanged(ref _boundSelectedTime, value);
            this.RaisePropertyChanged(nameof(BoundSelectedTimeText));
        }
    }

    public string BoundSelectedTimeText =>
        BoundSelectedTime?.ToString("HH:mm:ss", GalleryLocalization.GetFormattingCulture()) ?? "-";

    private TimeOnly? _confirmRequiredSelectedTime;

    /// <summary>
    /// The value last accepted with explicit confirmation.
    /// </summary>
    public TimeOnly? ConfirmRequiredSelectedTime
    {
        get => _confirmRequiredSelectedTime;
        set
        {
            this.RaiseAndSetIfChanged(ref _confirmRequiredSelectedTime, value);
            this.RaisePropertyChanged(nameof(ConfirmRequiredSelectedTimeText));
        }
    }

    public string ConfirmRequiredSelectedTimeText =>
        ConfirmRequiredSelectedTime?.ToString("HH:mm:ss", GalleryLocalization.GetFormattingCulture()) ?? "-";

    private TimeOnly? _noConfirmSelectedTime;

    /// <summary>
    /// The value accepted when the user finishes editing without a confirmation button.
    /// </summary>
    public TimeOnly? NoConfirmSelectedTime
    {
        get => _noConfirmSelectedTime;
        set
        {
            this.RaiseAndSetIfChanged(ref _noConfirmSelectedTime, value);
            this.RaisePropertyChanged(nameof(NoConfirmSelectedTimeText));
        }
    }

    public string NoConfirmSelectedTimeText =>
        NoConfirmSelectedTime?.ToString("HH:mm:ss", GalleryLocalization.GetFormattingCulture()) ?? "-";

    private TimeOnly? _boundStartTime = new(9, 0);

    /// <summary>
    /// Start time retained when the example clears the end.
    /// </summary>
    public TimeOnly? BoundStartTime
    {
        get => _boundStartTime;
        set => this.RaiseAndSetIfChanged(ref _boundStartTime, value);
    }

    private TimeOnly? _boundEndTime = new(18, 0);

    /// <summary>
    /// End time updated independently by the clear and reset actions.
    /// </summary>
    public TimeOnly? BoundEndTime
    {
        get => _boundEndTime;
        set => this.RaiseAndSetIfChanged(ref _boundEndTime, value);
    }

    private TimeRange? _boundRange = new(new TimeOnly(9, 0), new TimeOnly(18, 0));

    /// <summary>
    /// The range example publishes both times together after confirmation.
    /// </summary>
    public TimeRange? BoundRange
    {
        get => _boundRange;
        set
        {
            this.RaiseAndSetIfChanged(ref _boundRange, value);
            this.RaisePropertyChanged(nameof(BoundRangeSelectedTimeText));
        }
    }

    /// <summary>
    /// Shows only the committed times so that partial edits remain visible in the picker alone.
    /// </summary>
    public string BoundRangeSelectedTimeText => BoundRange is { } range
        ? $"{range.Start:HH:mm:ss} → {range.End:HH:mm:ss}"
        : "-";

    public TimePickerViewModel(IScreen screen)
    {
        HostScreen = screen;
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

}
