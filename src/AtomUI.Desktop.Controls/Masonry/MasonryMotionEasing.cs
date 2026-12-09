using AtomUI.Data;
using AtomUI.Theme.Resources;
using Avalonia.Animation.Easings;
using Avalonia.Controls;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// The easing of the enter and leave motions of a <see cref="Masonry" />: the <c>MotionEaseOut</c> token of the design
/// language in scope, or <see cref="CubicEaseOut" />, the antd value, outside a theme.
/// </summary>
internal static class MasonryMotionEasing
{
    private static readonly CubicEaseOut Fallback = new();

    public static Easing Resolve(Control scope) =>
        TokenResourceUtils.FindTokenResource(scope, SharedTokenKind.MotionEaseOut) as Easing ?? Fallback;
}
