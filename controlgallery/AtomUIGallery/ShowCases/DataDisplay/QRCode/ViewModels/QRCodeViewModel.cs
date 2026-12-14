using System.Reactive;
using System.Reactive.Linq;
using AtomUI.Controls;
using ReactiveUI;

namespace AtomUIGallery.ShowCases.QRCode;

/// <summary>
/// Provides independent inputs for the value, size and error correction examples.
/// </summary>
public class QRCodeViewModel : ReactiveObject, IRoutableViewModel
{
    /// <summary>
    /// Navigation key for the QR code page.
    /// </summary>
    public static EntityKey ID = "QRCode";

    /// <inheritdoc />
    public IScreen HostScreen { get; }

    /// <inheritdoc />
    public string? UrlPathSegment => ID.ToString();

    private const int MinSize = 48;
    private const int MaxSize = 300;

    private string _qrCodeInput = "https://atomui.net";

    /// <summary>
    /// Text shared by the editor and the basic code.
    /// </summary>
    public string QRCodeInput
    {
        get => _qrCodeInput;
        set => this.RaiseAndSetIfChanged(ref _qrCodeInput, value);
    }

    private int _size = 160;

    /// <summary>
    /// Side of the resizable example, limited to 48 through 300 device-independent units.
    /// </summary>
    public int Size
    {
        get => _size;
        set
        {
            value = Math.Clamp(value, MinSize, MaxSize);
            if (_size != value)
            {
                this.RaiseAndSetIfChanged(ref _size, value);
                this.RaisePropertyChanged(nameof(IconSize));
            }
        }
    }

    /// <summary>
    /// Reserves a quarter of the side for the logo.
    /// </summary>
    public int IconSize => Size / 4;

    /// <summary>
    /// Correction levels offered by the segmented selector.
    /// </summary>
    public IReadOnlyList<QRCodeEccLevel> EccLevels { get; } = Enum.GetValues<QRCodeEccLevel>();

    private QRCodeEccLevel _selectedEccLevel = QRCodeEccLevel.M;

    /// <summary>
    /// Correction level selected for the long URL.
    /// </summary>
    public QRCodeEccLevel SelectedEccLevel
    {
        get => _selectedEccLevel;
        set => this.RaiseAndSetIfChanged(ref _selectedEccLevel, value);
    }

    /// <summary>
    /// Decreases the side by up to ten units.
    /// </summary>
    public ReactiveCommand<Unit, Unit> SmallerCommand { get; }

    /// <summary>
    /// Increases the side by up to ten units.
    /// </summary>
    public ReactiveCommand<Unit, Unit> LargerCommand { get; }

    /// <summary>
    /// Creates the example inputs for the supplied navigation host.
    /// </summary>
    public QRCodeViewModel(IScreen screen)
    {
        HostScreen = screen;
        var sizes = this.Changed.Where(change => change.PropertyName == nameof(Size))
                        .Select(_ => Size)
                        .StartWith(Size);
        SmallerCommand = ReactiveCommand.Create(() => { Size -= 10; }, sizes.Select(size => size > MinSize));
        LargerCommand  = ReactiveCommand.Create(() => { Size += 10; }, sizes.Select(size => size < MaxSize));
    }
}
