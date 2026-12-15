using Avalonia.Input;

namespace AtomUI.Desktop.Controls;

internal class AutoCompleteSearchEditBox : SearchEdit
{
    protected override Type StyleKeyOverride => typeof(SearchEdit);

    protected override void OnEnterPressedUnhandled(KeyEventArgs args)
    {
        // SearchEdit arms a search on key down and fires it on key up. The list owns the whole
        // keystroke, even if committing the candidate closes the popup before key up.
        if (TemplatedParent is not AbstractAutoComplete { IsDropDownOpen: true })
        {
            base.OnEnterPressedUnhandled(args);
        }
    }

    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        base.OnPointerPressed(e);
        e.Handled = false;
    }

    protected override void OnPointerReleased(PointerReleasedEventArgs e)
    {
        base.OnPointerReleased(e);
        e.Handled = false;
    }
}
