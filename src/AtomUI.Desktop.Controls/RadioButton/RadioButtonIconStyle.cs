using AtomUI.Controls.Commons;
using Avalonia;
using Avalonia.Media;
using Avalonia.Styling;

namespace AtomUI.Theme.Styling;

/// <summary>
/// Styles the inner dot of a radio button.
/// </summary>
public sealed partial class RadioButtonIconStyle : Style
{
    /// <summary>
    /// Identifies the existing brush property of the inner dot of a radio button for a qualified AXAML Setter.
    /// </summary>
    public static readonly StyledProperty<IBrush?> RadioInnerBackgroundProperty =
        RadioIndicator.RadioInnerBackgroundProperty;
}
