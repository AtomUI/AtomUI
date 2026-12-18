namespace AtomUI.Controls;

/// <summary>
/// Visual variant of the options in an option button group.
/// </summary>
public enum OptionButtonStyle
{
    /// <summary>
    /// Options are transparent and divided by separators; the checked option is marked by a border that
    /// the group draws and by its text color.
    /// </summary>
    Outline,
    /// <summary>
    /// The checked option is marked by its own filled background, and the separators next to it are not
    /// drawn.
    /// </summary>
    Solid
}

/// <summary>
/// Position of an option within its group. The group assigns it to each option button, and it decides
/// which corners of the option keep the corner radius.
/// </summary>
public enum OptionButtonPosition
{
    /// <summary>
    /// The option stands alone and keeps all four corner radii.
    /// </summary>
    Single,

    /// <summary>
    /// The first of at least two options, with rounded corners at the start of the group.
    /// </summary>
    First,

    /// <summary>
    /// An option flanked by two neighbors, with square corners.
    /// </summary>
    Middle,

    /// <summary>
    /// The last of at least two options, with rounded corners at the end of the group.
    /// </summary>
    Last
}
