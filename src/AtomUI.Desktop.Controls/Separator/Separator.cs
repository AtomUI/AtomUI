using AtomUI.Controls.Commons;
using Avalonia.Layout;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// A horizontal or vertical rule with an optional title on horizontal rules.
/// </summary>
public partial class Separator : AbstractSeparator
{
}

/// <summary>
/// A <see cref="Separator" /> whose line is vertical by default.
/// </summary>
public class VerticalSeparator : Separator
{
    static VerticalSeparator()
    {
        OrientationProperty.OverrideDefaultValue<VerticalSeparator>(Orientation.Vertical);
    }

    /// <summary>
    /// Returns <see cref="Separator" /> so that the vertical separator is styled by the separator theme.
    /// </summary>
    protected override Type StyleKeyOverride => typeof(Separator);
}
