using AtomUI.Controls.Commons;
using AtomUI.Controls.Data;
using AtomUI.Media;
using AtomUI.Theme.Resources;
using Avalonia.Controls.Primitives;
using Avalonia.Data;

namespace AtomUI.Desktop.Controls.Themes;

internal static class TagThemeBindings
{
    /// <summary>
    /// The tag text: the computed foreground on the computed fill; on a <c>Background</c> the application supplies,
    /// the computed foreground where it reads, otherwise the language's light or dark ink.
    /// </summary>
    public static BindingBase LabelForeground { get; } =
        ContrastAwareForegroundBinding.OnInstanceFill(AbstractTag.CalculatedForegroundProperty,
            TemplatedControl.BackgroundProperty, AbstractTag.CalculatedBackgroundProperty, SurfaceUsage.SolidLabel,
            static owner => ((AbstractTag)owner).LabelTokenKey);
}
