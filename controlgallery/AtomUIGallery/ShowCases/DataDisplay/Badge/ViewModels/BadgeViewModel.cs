using AtomUI.Controls;
using ReactiveUI;

namespace AtomUIGallery.ShowCases.Badge;

/// <summary>
/// Shares the interactive counts and visibility switches across the deferred Badge examples.
/// </summary>
public class BadgeViewModel : ReactiveObject, IRoutableViewModel
{
    /// <summary>
    /// Identifies the Badge page in the Gallery.
    /// </summary>
    public static readonly EntityKey ID = "Badge";

    /// <inheritdoc />
    public IScreen HostScreen { get; }

    /// <inheritdoc />
    public string? UrlPathSegment => ID.ToString();

    private int _dynamicBadgeCount = 5;

    /// <summary>
    /// The number controlled by the increment, decrement and random buttons.
    /// </summary>
    public int DynamicBadgeCount
    {
        get => _dynamicBadgeCount;
        private set => this.RaiseAndSetIfChanged(ref _dynamicBadgeCount, value);
    }

    private bool _isIndicatorVisible = true;

    /// <summary>
    /// Shows or hides both decorated indicators without hiding their targets.
    /// </summary>
    public bool IsIndicatorVisible
    {
        get => _isIndicatorVisible;
        set => this.RaiseAndSetIfChanged(ref _isIndicatorVisible, value);
    }

    private bool _isStandaloneSwitchChecked;

    /// <summary>
    /// Switches all three standalone counts between zero and their sample values.
    /// </summary>
    public bool IsStandaloneSwitchChecked
    {
        get => _isStandaloneSwitchChecked;
        set
        {
            if (_isStandaloneSwitchChecked == value)
            {
                return;
            }

            this.RaiseAndSetIfChanged(ref _isStandaloneSwitchChecked, value);
            this.RaisePropertyChanged(nameof(StandaloneBadgeCount1));
            this.RaisePropertyChanged(nameof(StandaloneBadgeCount2));
            this.RaisePropertyChanged(nameof(StandaloneBadgeCount3));
        }
    }

    /// <summary>
    /// The standalone count that displays zero.
    /// </summary>
    public int StandaloneBadgeCount1 => IsStandaloneSwitchChecked ? 11 : 0;

    /// <summary>
    /// The standalone count that hides at zero.
    /// </summary>
    public int StandaloneBadgeCount2 => IsStandaloneSwitchChecked ? 25 : 0;

    /// <summary>
    /// The standalone count that exceeds the default limit when enabled.
    /// </summary>
    public int StandaloneBadgeCount3 => IsStandaloneSwitchChecked ? 109 : 0;

    /// <summary>
    /// Creates the Badge examples for the supplied navigation host.
    /// </summary>
    public BadgeViewModel(IScreen screen)
    {
        HostScreen = screen;
    }

    /// <summary>
    /// Increments the dynamic count.
    /// </summary>
    public void AddDynamicBadgeCount()
    {
        DynamicBadgeCount++;
    }

    /// <summary>
    /// Decrements the dynamic count down to zero.
    /// </summary>
    public void SubDynamicBadgeCount()
    {
        DynamicBadgeCount = Math.Max(0, DynamicBadgeCount - 1);
    }

    /// <summary>
    /// Picks a count in the range from zero to 109, including overflow values.
    /// </summary>
    public void RandomDynamicBadgeCount()
    {
        DynamicBadgeCount = Random.Shared.Next(110);
    }
}
