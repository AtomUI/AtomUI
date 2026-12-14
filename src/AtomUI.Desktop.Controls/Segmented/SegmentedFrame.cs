using AtomUI.Controls.Commons;
using AtomUI.Reflection;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Interactivity;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// Releases the compositor chain of a retired track or an option that can move to another group.
/// </summary>
internal sealed class SegmentedFrame : Border
{
    protected override void OnUnloaded(RoutedEventArgs e)
    {
        base.OnUnloaded(e);
        // The visual still belongs to the presentation source during the detach notification.
        this.ReleaseDetachedCompositionCache();

        // ItemsControl retains its presenter until the next template is applied. Only a retired
        // template loses its templated parent. Normal detachment must keep the tree reusable.
        if (TemplatedParent is null && Child is Panel { Children: [SegmentedThumb, ItemsPresenter presenter] } panel)
        {
            panel.Children.Remove(presenter);
        }
    }
}
