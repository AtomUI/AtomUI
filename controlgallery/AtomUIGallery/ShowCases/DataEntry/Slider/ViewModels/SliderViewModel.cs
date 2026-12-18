using System.Linq;
using System.Reactive;
using AtomUI.Controls;
using AtomUI.Desktop.Controls;
using Avalonia.Media;
using ReactiveUI;

namespace AtomUIGallery.ShowCases.Slider;

/// <summary>
/// Provides the initial selections, independent handle locks and live range binding for the Slider page.
/// </summary>
public class SliderViewModel : ReactiveObject, IRoutableViewModel
{
    /// <summary>
    /// Identifies the Slider route in the Gallery navigation tree.
    /// </summary>
    public static EntityKey ID = "Slider";

    /// <inheritdoc />
    public IScreen HostScreen { get; }

    /// <inheritdoc />
    public string? UrlPathSegment => ID.ToString();

    private IReadOnlyList<double> _boundRangeValues = [20, 60];
    private IReadOnlyList<int> _disabledHandleIndices = [];
    private bool _isHandle1Disabled;
    private bool _isHandle2Disabled;
    private bool _isHandle3Disabled;

    /// <summary>
    /// The horizontal and vertical sliders share the same values and label styles.
    /// </summary>
    public List<SliderMark> SliderMarks { get; } =
    [
        new("0°C", 0),
        new("26°C", 26),
        new("37°C", 37),
        new("100°C", 100) { LabelFontWeight = FontWeight.Bold, LabelBrush = Brushes.Red }
    ];

    private bool _normalEnabled = true;

    /// <summary>
    /// Enables all three sliders in the basic example when set.
    /// </summary>
    public bool NormalEnabled
    {
        get => _normalEnabled;
        set => this.RaiseAndSetIfChanged(ref _normalEnabled, value);
    }

    /// <summary>
    /// Initial selection shared by the horizontal and vertical range examples.
    /// </summary>
    public IReadOnlyList<double> DefaultRangeValues { get; } = [20, 80];

    /// <summary>
    /// The initial handles of the discrete range lie on the two inner marks.
    /// </summary>
    public IReadOnlyList<double> MarkRangeValues { get; } = [26, 37];

    /// <summary>
    /// Initial three stops of the gradient range.
    /// </summary>
    public IReadOnlyList<double> MultiHandleRangeValues { get; } = [0, 35, 100];

    /// <summary>
    /// Initial positions of the individually lockable handles.
    /// </summary>
    public IReadOnlyList<double> DisabledHandleRangeValues { get; } = [20, 50, 80];

    /// <summary>
    /// Three handles expose two distinct segments in the semantic preview.
    /// </summary>
    public IReadOnlyList<double> SemanticPartPreviewRangeValues { get; } = [20, 30, 50];

    /// <summary>
    /// Snapshot of the locks in ascending handle order.
    /// </summary>
    public IReadOnlyList<int> DisabledHandleIndices => _disabledHandleIndices;

    /// <summary>
    /// Locks the leftmost handle when set.
    /// </summary>
    public bool IsHandle1Disabled
    {
        get => _isHandle1Disabled;
        set
        {
            if (_isHandle1Disabled == value)
            {
                return;
            }

            this.RaiseAndSetIfChanged(ref _isHandle1Disabled, value);
            UpdateDisabledHandleIndices();
        }
    }

    /// <summary>
    /// Locks the middle handle when set.
    /// </summary>
    public bool IsHandle2Disabled
    {
        get => _isHandle2Disabled;
        set
        {
            if (_isHandle2Disabled == value)
            {
                return;
            }

            this.RaiseAndSetIfChanged(ref _isHandle2Disabled, value);
            UpdateDisabledHandleIndices();
        }
    }

    /// <summary>
    /// Locks the rightmost handle when set.
    /// </summary>
    public bool IsHandle3Disabled
    {
        get => _isHandle3Disabled;
        set
        {
            if (_isHandle3Disabled == value)
            {
                return;
            }

            this.RaiseAndSetIfChanged(ref _isHandle3Disabled, value);
            UpdateDisabledHandleIndices();
        }
    }

    /// <summary>
    /// Current selection shared by the range slider, the command buttons and the live text.
    /// </summary>
    public IReadOnlyList<double> BoundRangeValues
    {
        get => _boundRangeValues;
        set
        {
            if (_boundRangeValues.SequenceEqual(value))
            {
                return;
            }

            this.RaiseAndSetIfChanged(ref _boundRangeValues, value);
            this.RaisePropertyChanged(nameof(BoundRangeValuesText));
        }
    }

    /// <summary>
    /// Formats the current interval using the Gallery culture.
    /// </summary>
    public string BoundRangeValuesText => string.Join(
        " - ",
        BoundRangeValues.Select(value => value.ToString("0.#", GalleryLocalization.GetFormattingCulture())));

    /// <summary>
    /// Sets the bound range to 35 through 85.
    /// </summary>
    public ReactiveCommand<Unit, Unit> SetBoundRangeValuesCommand { get; }

    /// <summary>
    /// Resets both bound handles to zero.
    /// </summary>
    public ReactiveCommand<Unit, Unit> ClearBoundRangeValuesCommand { get; }

    /// <summary>
    /// Creates the commands for the range example on the supplied navigation screen.
    /// </summary>
    public SliderViewModel(IScreen screen)
    {
        HostScreen                   = screen;
        SetBoundRangeValuesCommand   = ReactiveCommand.Create(SetBoundRangeValues);
        ClearBoundRangeValuesCommand = ReactiveCommand.Create(ClearBoundRangeValues);
    }

    private void SetBoundRangeValues()
    {
        BoundRangeValues = [35, 85];
    }

    private void ClearBoundRangeValues()
    {
        BoundRangeValues = [0, 0];
    }

    private void UpdateDisabledHandleIndices()
    {
        var locks = new[] { IsHandle1Disabled, IsHandle2Disabled, IsHandle3Disabled };
        _disabledHandleIndices = Enumerable.Range(0, locks.Length).Where(index => locks[index]).ToArray();
        this.RaisePropertyChanged(nameof(DisabledHandleIndices));
    }
}
