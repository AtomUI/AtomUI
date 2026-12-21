namespace AtomUI.Desktop.Controls;

internal static class InputLayoutValues
{
    // An empty TextPresenter measures to zero. Four DIPs leave room for a centered caret
    // and keep the right edge on whole pixels at 25% scale increments, so rounding the
    // text layout up to whole DIPs does not push the caret beyond the minimum viewport.
    public const double MinimumCaretWidth = 4;
}
