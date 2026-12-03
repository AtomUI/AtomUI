using Avalonia.Media;
using AtomUI.DesignLanguages.Shadcn;
using AtomUI.Theme.DesignTokens;
using AtomUI.Theme.Languages;

namespace AtomUI.Desktop.Controls.Themes.Shadcn;

/// <summary>
/// The shadcn values of the shared <see cref="AbstractTreeViewToken" /> layer.
/// </summary>
public static class TreeViewTokenCalculator
{
    /// <summary>
    /// Assigns the shadcn values to <paramref name="token" />, the shared
    /// <see cref="AbstractTreeViewToken" /> layer of the tree view and the transfer tree view. It starts with
    /// <see cref="TreePresentationLayerTokenCalculator.Calculate" />, which fills the presentation layer first.
    /// </summary>
    public static void Calculate(in TokenEvaluationContext<ShadcnToken> context, DesignToken global, AbstractTreeViewToken token)
    {
        Calculate(global, token, global.ControlItemBgActive);
    }

    internal static void Calculate(DesignToken global, AbstractTreeViewToken token, Color selectedBackground)
    {
        TreePresentationLayerTokenCalculator.Calculate(global, token, selectedBackground);
        token.DragIndicatorLineWidth = global.LineWidthBold;
    }
}
