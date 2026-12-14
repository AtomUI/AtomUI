using AtomUI.DesignLanguages.PrimeNG;
using AtomUI.Theme.DesignTokens;
using AtomUI.Theme.Languages;
using Avalonia;

namespace AtomUI.Desktop.Controls.Themes.PrimeNG;

/// <summary>
/// The PrimeNG values of the shared <see cref="AbstractTimeViewToken" /> layer.
/// </summary>
public static class TimeViewTokenCalculator
{
    /// <summary>
    /// Writes the PrimeNG values into the shared <see cref="AbstractTimeViewToken" /> layer: the horizontal margin of a
    /// column item, the anchor gap and the popup arrow, which the picker stages that run after this calculator turn off again.
    /// </summary>
    public static void Calculate(in TokenEvaluationContext<PrimeNGToken> context, DesignToken global, AbstractTimeViewToken token)
    {
        // Reserve the settled ring once so the popup stays in place while focus animates.
        var ring = global.InputActiveShadow;
        token.PopupMarginToAnchor = global.UniformlyMarginXXS + (ring.Count > 0 ? Math.Max(0, ring[0].Spread) : 0);
        token.ItemMargin          = new Thickness(global.UniformlyMarginXXS, 0);
        token.PopupArrowVisible   = true;
    }


    /// <summary>
    /// Returns <c>ItemPadding</c>, the left padding of a time column item: half of the difference between
    /// <paramref name="itemWidth" /> and <paramref name="itemHeight" />, and nothing on the other sides.
    /// </summary>
    public static Thickness CalculateTimeItemPadding(double itemWidth, double itemHeight) =>
        new((itemWidth - itemHeight) / 2, 0, 0, 0);
}
