using AtomUI.Controls.Commons;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.VisualTree;

namespace AtomUI.Controls;

/// <summary>
/// Template part that paints the outer frame, option separators and selected-option outline for an
/// <see cref="AbstractOptionButtonGroup" />. Omitting this part from a custom template lets a theme render its own
/// group chrome purely in XAML.
/// </summary>
public sealed class OptionButtonGroupChrome : Control
{
    /// <summary>
    /// Disconnects a retired template from the items presenter retained by its owner.
    /// Normal window detachment leaves the reusable template intact.
    /// </summary>
    protected override void OnUnloaded(RoutedEventArgs e)
    {
        base.OnUnloaded(e);
        if (TemplatedParent is null &&
            this.GetVisualParent() is Panel { Children: [OptionButtonGroupChrome, ItemsPresenter presenter] } panel)
        {
            panel.Children.Remove(presenter);
        }
    }

    /// <summary>
    /// Delegates chrome rendering to the owning <see cref="AbstractOptionButtonGroup" /> when hosted inside its
    /// control template.
    /// </summary>
    public override void Render(DrawingContext context)
    {
        if (TemplatedParent is AbstractOptionButtonGroup owner)
        {
            owner.RenderGroupChrome(context, this);
        }
    }
}
