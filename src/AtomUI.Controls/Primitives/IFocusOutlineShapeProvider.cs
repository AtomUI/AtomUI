using Avalonia;

namespace AtomUI.Controls.Primitives;

/// <summary>
/// Lets a focus target whose visual shape differs from its <c>CornerRadius</c> property (for example a
/// round or circle button, or a radio indicator) tell the keyboard focus outline which radius to follow.
/// </summary>
internal interface IFocusOutlineShapeProvider
{
    CornerRadius FocusOutlineCornerRadius { get; }

    /// <summary>
    /// The border thickness rendered around <see cref="FocusOutlineCornerRadius" /> when that radius follows
    /// WinUI/Avalonia stroke-center semantics, so the focus outline can derive the true outer corner radius.
    /// Returns <see langword="default" /> when <see cref="FocusOutlineCornerRadius" /> is already an outer radius.
    /// </summary>
    Thickness FocusOutlineBorderThickness => default;
}
