using AtomUI.Controls.Data;
using AtomUI.Controls.DesignTokens;
using AtomUI.Media;
using Avalonia.Controls.Primitives;
using Avalonia.Data;

namespace AtomUI.Controls.Themes;

internal static class AvatarThemeBindings
{
    /// <summary>
    /// The text and icon brush: the theme's <c>AvatarColor</c> on the theme fill; on a <c>Background</c> the
    /// application supplies, the theme's ink where it reads, otherwise the language's light or dark ink — the same
    /// SolidLabel rule the avatar token rules pair <c>AvatarColor</c> with.
    /// </summary>
    public static BindingBase LabelForeground { get; } =
        ContrastAwareForegroundBinding.OnInstanceFill(AvatarTokenKind.AvatarColor, TemplatedControl.BackgroundProperty,
            AbstractAvatar.ThemeBackgroundProperty, SurfaceUsage.SolidLabel);
}
