using AtomUI.Controls;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;

namespace AtomUI.Desktop.Controls;

internal class NumericUpDownSpinner : ButtonSpinner
{
    protected override Size MeasureCore(Size availableSize)
    {
        // Applying a different spinner template reparents the same editor during measure. Keep its
        // selection across that move, but never take focus from a newly focused control.
        if (TemplatedParent is not NumericUpDown { InputPart: { IsFocused: true } input })
        {
            return base.MeasureCore(availableSize);
        }

        var frame = DecoratedBox;
        var start = input.SelectionStart;
        var end = input.SelectionEnd;
        var method = input.Classes.Contains(":focus-visible") ? NavigationMethod.Tab : NavigationMethod.Unspecified;
        var size = base.MeasureCore(availableSize);
        if (frame != DecoratedBox && this.GetOwningTopLevel()?.FocusManager?.GetFocusedElement() is null &&
            input.Focus(method))
        {
            input.SelectionStart = start;
            input.SelectionEnd = end;
        }
        return size;
    }
}
