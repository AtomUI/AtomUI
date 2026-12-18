using AtomUI.Controls;
using Avalonia;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// One color at one position in the gradient of a <see cref="BorderBeam" /> beam. A stop takes effect once it
/// is in <see cref="BorderBeam.ColorStops" />. A stop with dynamic resources resolves them in the
/// scope of the first attached beam still using it. Use separate instances for independent colors.
/// </summary>
[GenerateScopedResourceHost(UseExplicitInterfaceImplementation = true)]
public partial class BorderBeamColorStop : AvaloniaObject
{
    #region 公共属性定义

    /// <summary>
    /// Identifies the <see cref="Color" /> property.
    /// </summary>
    public static readonly StyledProperty<Color> ColorProperty =
        AvaloniaProperty.Register<BorderBeamColorStop, Color>(nameof(Color));

    /// <summary>
    /// Identifies the <see cref="Percent" /> property.
    /// </summary>
    public static readonly StyledProperty<double> PercentProperty =
        AvaloniaProperty.Register<BorderBeamColorStop, double>(nameof(Percent));

    /// <summary>
    /// Color of the beam at this stop. A stop that was never given a color is fully transparent.
    /// </summary>
    public Color Color
    {
        get => GetValue(ColorProperty);
        set => SetValue(ColorProperty, value);
    }

    /// <summary>
    /// Position of this stop within the colored part of the beam, from 0 to 100. Values outside that range are
    /// clamped to it, and NaN or infinity counts as 0.
    /// </summary>
    public double Percent
    {
        get => GetValue(PercentProperty);
        set => SetValue(PercentProperty, value);
    }

    #endregion

    private readonly List<BorderBeam> _owners = new();
    private IDisposable? _attachment;

    internal void AttachOwner(BorderBeam owner)
    {
        _owners.Add(owner);
        if (_owners.Count == 1)
        {
            UpdateResourceHost();
        }
    }

    internal void DetachOwner(BorderBeam owner)
    {
        var index = _owners.IndexOf(owner);
        if (index >= 0)
        {
            _owners.RemoveAt(index);
            if (index == 0)
            {
                UpdateResourceHost();
            }
        }
    }

    private void UpdateResourceHost()
    {
        // Attach the successor first so resource bindings never see a transient application-only scope.
        var previous = _attachment;
        _attachment = null;
        if (_owners.Count > 0)
        {
            var owner = _owners[0];
            var next = AttachResourceHost(owner);
            if (_attachment is null && _owners.Count > 0 && ReferenceEquals(_owners[0], owner))
            {
                _attachment = next;
            }
            else
            {
                // A color change may reenter the owner list before AttachResourceHost returns.
                next.Dispose();
            }
        }
        previous?.Dispose();
    }
}
