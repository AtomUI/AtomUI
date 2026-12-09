using AtomUI.Controls.Data;
using AtomUI.Media;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Styling;

namespace AtomUI.Desktop.Controls.Primitives.Themes;

/// <summary>
/// Theme of <see cref="CandidateListItem" />, based on the ListBox item theme.
/// </summary>
public class CandidateListItemTheme : ControlTheme
{
}

internal static class CandidateListItemThemeBindings
{
    /// <summary>
    /// The selected text: the host's selected color on the theme's selected fill; on a selected fill the application
    /// supplies, that color where it reads, otherwise fitted by the language's LabelOnFill rule; the host's selected
    /// color token set explicitly is kept.
    /// </summary>
    public static BindingBase SelectedForeground { get; } =
        ContrastAwareForegroundBinding.OnInstanceFill(CandidateListItem.ItemSelectedColorProperty,
            ListBoxItem.ItemSelectedBgProperty, ListBoxItem.ThemeItemSelectedBgProperty, SurfaceUsage.LabelOnFill,
            static item => ItemsControl.ItemsControlFromItemContainer(item) is CandidateList list
                ? list.ItemSelectedColorTokenKey
                : null);

    /// <summary>
    /// The text of the candidate the keyboard highlights: the host's item color on the theme's hover fill; on a hover
    /// fill the application supplies, that color where it reads, otherwise fitted by the LabelOnFill rule.
    /// </summary>
    public static BindingBase HighlightedForeground { get; } =
        ContrastAwareForegroundBinding.OnInstanceFill(CandidateListItem.ItemColorProperty,
            ListBoxItem.ItemHoverBgProperty, ListBoxItem.ThemeItemHoverBgProperty, SurfaceUsage.LabelOnFill,
            static item => ItemsControl.ItemsControlFromItemContainer(item) is CandidateList list
                ? list.ItemColorTokenKey
                : null);
}
