using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.VisualTree;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// Draws the keyboard focus outline on the active item while its owner keeps keyboard focus.
/// The outline follows the lifetime of the item's current visual root.
/// </summary>
internal sealed class ManagedFocusOutline
{
    public Visual? Target { get; private set; }

    public bool IsShown => _adorner?.GetVisualParent() is AdornerLayer;

    private Control? _adorner;

    public void Show(Visual target)
    {
        if (ReferenceEquals(Target, target) && IsShown)
        {
            return;
        }

        Hide();
        if (!target.IsAttachedToVisualTree() ||
            AdornerLayer.GetAdornerLayer(target) is not { DefaultFocusAdorner: { } template } layer)
        {
            return;
        }

        var adorner = template.Build();
        Target = target;
        _adorner = adorner;
        target.DetachedFromVisualTree += HandleTargetDetached;
        AdornerLayer.SetAdornedElement(adorner, target);
        if (ReferenceEquals(adorner, _adorner))
        {
            layer.Children.Add(adorner);
        }
    }

    public void Hide()
    {
        if (Target is { } target)
        {
            target.DetachedFromVisualTree -= HandleTargetDetached;
            Target = null;
        }

        var adorner = _adorner;
        _adorner = null;
        if (adorner is not null)
        {
            // Avalonia releases its ancestor tracking only while the adorner is still a layer child.
            AdornerLayer.SetAdornedElement(adorner, null);
            adorner.GetVisualParent<AdornerLayer>()?.Children.Remove(adorner);
        }
    }

    private void HandleTargetDetached(object? sender, VisualTreeAttachmentEventArgs e)
    {
        if (ReferenceEquals(Target, sender))
        {
            Hide();
        }
    }
}
