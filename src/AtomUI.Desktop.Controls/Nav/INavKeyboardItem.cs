using Avalonia.Controls;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// An item container of a navigation control that <see cref="NavKeyboardFocus" /> can mark as the keyboard active
/// item.
/// </summary>
internal interface INavKeyboardItem
{
    /// <summary>
    /// Whether the item shows the keyboard active mark. The setter writes a current value, so that a style or a local
    /// value of the item is not replaced.
    /// </summary>
    bool IsKeyboardActive { get; set; }

    /// <summary>
    /// The header part that the focus outline adorns, or <see langword="null" /> before the template is applied.
    /// </summary>
    Control? HeaderPart { get; }
}
