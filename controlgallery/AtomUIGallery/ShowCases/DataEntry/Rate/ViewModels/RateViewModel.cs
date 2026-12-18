using System.Reactive;
using AtomUI.Controls;
using ReactiveUI;

namespace AtomUIGallery.ShowCases.Rate;

public class RateViewModel : ReactiveObject, IRoutableViewModel
{
    public static EntityKey ID = "Rate";

    public IScreen HostScreen { get; }

    public string? UrlPathSegment => ID.ToString();

    private IList<string>? _tooltips;
    private double? _tooltipValue;
    private double? _twoWayValue;
    private string? _twoWayValueSummary;

    public IList<string>? Tooltips
    {
        get => _tooltips;
        set
        {
            this.RaiseAndSetIfChanged(ref _tooltips, value);
            this.RaisePropertyChanged(nameof(ActiveTooltip));
        }
    }

    /// <summary>
    /// Committed rating of the label example, preserved when the interface language changes.
    /// </summary>
    public double? TooltipValue
    {
        get => _tooltipValue;
        set
        {
            this.RaiseAndSetIfChanged(ref _tooltipValue, value);
            this.RaisePropertyChanged(nameof(ActiveTooltip));
        }
    }

    /// <summary>
    /// Localized label of the selected star, or null when the rating is cleared.
    /// </summary>
    public string? ActiveTooltip
    {
        get
        {
            var index = (int)Math.Ceiling(TooltipValue.GetValueOrDefault()) - 1;
            return Tooltips is { } tips && index >= 0 && index < tips.Count ? tips[index] : null;
        }
    }

    public double? TwoWayValue
    {
        get => _twoWayValue;
        set
        {
            if (_twoWayValue == value)
            {
                return;
            }

            this.RaiseAndSetIfChanged(ref _twoWayValue, value);
            UpdateTwoWayValueSummary();
        }
    }

    public string? TwoWayValueSummary
    {
        get => _twoWayValueSummary;
        set => this.RaiseAndSetIfChanged(ref _twoWayValueSummary, value);
    }

    public ReactiveCommand<Unit, Unit> SetFourStarsCommand { get; }
    public ReactiveCommand<Unit, Unit> ClearTwoWayValueCommand { get; }

    public RateViewModel(IScreen screen)
    {
        HostScreen = screen;
        _twoWayValue = 2.0;
        SetFourStarsCommand      = ReactiveCommand.Create(HandleSetFourStars);
        ClearTwoWayValueCommand  = ReactiveCommand.Create(HandleClearTwoWayValue);
        UpdateTwoWayValueSummary();
    }

    public void RefreshLocalizedState()
    {
        UpdateTwoWayValueSummary();
    }

    private void HandleSetFourStars()
    {
        TwoWayValue = 4.0;
    }

    private void HandleClearTwoWayValue()
    {
        TwoWayValue = null;
    }

    private void UpdateTwoWayValueSummary()
    {
        TwoWayValueSummary = RateShowCaseLanguage.Format(
            RateShowCaseLangResourceKind.P2TwoWayValueSummaryFormat,
            "Rating {0:0.#}",
            (object?)TwoWayValue ?? "—");
    }
}
