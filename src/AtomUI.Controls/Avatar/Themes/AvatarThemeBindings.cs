using AtomUI.Controls.Data;
using AtomUI.Controls.DesignTokens;
using AtomUI.Media;
using Avalonia;
using Avalonia.Controls.Primitives;
using Avalonia.Data;
using Avalonia.Data.Converters;

namespace AtomUI.Controls.Themes;

internal static class AvatarThemeBindings
{
    public static readonly IValueConverter HalfSize =
        new FuncValueConverter<double, double>(static size => size / 2);

    public static readonly IValueConverter CircleRadius =
        new FuncValueConverter<double, CornerRadius>(static width => new CornerRadius(double.IsFinite(width) ? width / 2 : 0));

    /// <summary>
    /// The text and icon brush: the theme's <c>AvatarColor</c> on the theme fill; on a <c>Background</c> the
    /// application supplies, the theme's ink where it reads, otherwise the language's light or dark ink — the same
    /// SolidLabel rule the avatar token rules pair <c>AvatarColor</c> with.
    /// </summary>
    public static BindingBase LabelForeground { get; } =
        ContrastAwareForegroundBinding.OnInstanceFill(AvatarTokenKind.AvatarColor, TemplatedControl.BackgroundProperty,
            AbstractAvatar.ThemeBackgroundProperty, SurfaceUsage.SolidLabel);
}
