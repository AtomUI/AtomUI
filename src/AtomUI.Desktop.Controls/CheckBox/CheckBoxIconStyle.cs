using AtomUI.Controls;
using Avalonia;
using Avalonia.Media;
using Avalonia.Styling;

namespace AtomUI.Theme.Styling;

/// <summary>
/// Styles the indeterminate mark of a check box.
/// </summary>
public sealed partial class CheckBoxIconStyle : Style
{
    /// <summary>
    /// Identifies the existing brush property of the indeterminate mark of a check box for a qualified AXAML Setter.
    /// </summary>
    public static readonly StyledProperty<IBrush?> TristateMarkBrushProperty =
        CheckBoxIndicator.TristateMarkBrushProperty;
}
