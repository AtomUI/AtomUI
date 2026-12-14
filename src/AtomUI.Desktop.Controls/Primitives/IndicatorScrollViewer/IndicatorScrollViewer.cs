using AtomUI.Desktop.Controls.DesignTokens;
using AtomUI.Theme;

namespace AtomUI.Desktop.Controls.Primitives;

/// <summary>
/// Reserves a narrow strip for a vertical scroll indicator. Auto-hide fades the indicator without resizing
/// the viewport and keeps it visible while the thumb is dragged outside the viewer.
/// </summary>
internal sealed class IndicatorScrollViewer : ScrollViewer
{
    public IndicatorScrollViewer()
    {
        // This internal theme has no token identity. AXAML cannot set the internal attached property,
        // so supply the same owner for transition durations as for the scroll bar's colors and sizes.
        SetValue(ThemeScope.TokenOwnerProperty, ScrollViewerTokens.Identity);
    }
}
