using AtomUI.DesignLanguages.PrimeNG;
using AtomUI.Theme.Languages;
using AtomUI.Theme.DesignTokens;

namespace AtomUI.Desktop.Controls.Themes.PrimeNG;

/// <summary>
/// Spin under the PrimeNG presets. PrimeNG's spinner keeps turning in every preset and regardless of global UI
/// transition settings, so its indicator cycle uses a fixed 1.2s duration.
/// </summary>
internal static class PrimeNGSpinTokens
{
    internal static readonly TimeSpan IndicatorCycle = TimeSpan.FromMilliseconds(1200);
    internal static void EvaluateGlobal(in TokenEvaluationContext<PrimeNGToken> context, DesignToken controlGlobal)
    {
    }
    internal static void EvaluateOwn(in TokenEvaluationContext<PrimeNGToken> context, DesignToken effectiveGlobal, SpinToken token)
    {
    }
}
