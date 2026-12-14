using System.Globalization;
using Avalonia.Input;
using Avalonia.VisualTree;

namespace AtomUI.Desktop.Controls;

internal sealed class QuickJumpEdit : LineEdit
{
    protected override Type StyleKeyOverride => typeof(LineEdit);

    protected override void OnKeyUp(KeyEventArgs e)
    {
        base.OnKeyUp(e);
        if (e.Handled || e.Key != Key.Enter || !IsEffectivelyEnabled || !IsEffectivelyVisible ||
            this.FindAncestorOfType<AbstractPagination>() is not { } pager)
        {
            return;
        }

        // Validate the complete edit, including pasted text, only on commit. An empty data set has no target.
        if (int.TryParse(Text.AsSpan().Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out var page))
        {
            pager.NavigateTo(page);
        }
        SetCurrentValue(TextProperty, pager is SimplePagination ? pager.CurrentPage.ToString() : null);
        e.Handled = true;
    }

    protected override void OnTextInput(TextInputEventArgs e)
    {
        if (string.IsNullOrEmpty(e.Text) || e.Text.AsSpan().ContainsAnyExceptInRange('0', '9'))
        {
            e.Handled = true;
            return;
        }
        base.OnTextInput(e);
    }
}
