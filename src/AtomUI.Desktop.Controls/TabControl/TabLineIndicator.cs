using AtomUI.Animations;
using AtomUI.Controls;
using AtomUI.Utils;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Primitives;
using Avalonia.Media;
using Avalonia.Media.Transformation;
using Avalonia.VisualTree;

namespace AtomUI.Desktop.Controls;

// The header and the ink bar share the same scroll content. A line tab needs only
// the selected container's bounds and the transient displacement of a reorder.
internal sealed class TabLineIndicator(SelectingItemsControl owner, StyledProperty<ITransform?> transform)
{
    private Control? _selected;

    internal TransitionInitializationSession Initialization { get; } = new(owner);
    internal Border? Indicator { get; private set; }
    internal ItemsPresenter? Items { get; private set; }
    internal TabScrollViewer? Scroll { get; private set; }

    internal void Apply(INameScope parts)
    {
        Detach();
        Indicator = parts.Find<Border>("PART_SelectedItemIndicator");
        Items = parts.Find<ItemsPresenter>("PART_ItemsPresenter");
        Scroll = parts.Find<TabScrollViewer>("PART_TabsContainer");
    }

    internal void Detach()
    {
        Initialization.Reset();
        Observe(null);
    }

    private void Observe(Control? selected)
    {
        if (ReferenceEquals(selected, _selected))
        {
            return;
        }
        if (_selected is not null)
        {
            _selected.PropertyChanged -= HandleSelectedBoundsChanged;
        }
        _selected = selected;
        if (_selected is not null)
        {
            _selected.PropertyChanged += HandleSelectedBoundsChanged;
        }
    }

    private void HandleSelectedBoundsChanged(object? sender, AvaloniaPropertyChangedEventArgs change)
    {
        if (change.Property == Visual.BoundsProperty)
        {
            owner.InvalidateArrange();
        }
    }

    internal void SetComposedThickness(double thickness)
    {
        Observe(null);
        var vertical = owner.GetValue(AbstractTabControl.TabStripPlacementProperty) is Dock.Left or Dock.Right;
        // A length written by the composed animation becomes a cross-axis value after rotation.
        Indicator?.SetCurrentValue(vertical ? Control.WidthProperty : Control.HeightProperty, thickness);
    }

    internal void Arrange(double thickness, TabInteraction? interaction)
    {
        if (Indicator is not { } indicator || !owner.IsAttachedToVisualTree())
        {
            return;
        }

        var selected = owner.SelectedIndex < 0 ? null : owner.ContainerFromIndex(owner.SelectedIndex);
        Observe(selected);
        if (owner.SelectedIndex < 0)
        {
            indicator.SetCurrentValue(Visual.IsVisibleProperty, false);
            Initialization.CompleteInitialization();
            return;
        }

        var vertical = owner.GetValue(AbstractTabControl.TabStripPlacementProperty) is Dock.Left or Dock.Right;
        indicator.SetCurrentValue(vertical ? Control.WidthProperty : Control.HeightProperty, thickness);
        if (interaction?.IsIndicatorRefreshDeferred == true || selected is null ||
            Items is not { IsArrangeValid: true } items || !selected.IsArrangeValid || !selected.IsAttachedToVisualTree() ||
            !double.IsFinite(selected.Bounds.Width) || !double.IsFinite(selected.Bounds.Height) ||
            !MathUtils.GreaterThan(selected.Bounds.Width, 0) || !MathUtils.GreaterThan(selected.Bounds.Height, 0))
        {
            return;
        }

        var preview = interaction?.GetPreviewOffset(selected) ?? 0;
        var offset = items.Bounds.Position + (vertical ? new Point(0, preview) : new Point(preview, 0));
        if (!double.IsFinite(offset.X) || !double.IsFinite(offset.Y))
        {
            return;
        }
        var rect = new Rect(selected.Bounds.Position + offset, selected.Bounds.Size);
        var bounds = TabSelectionIndicator.ResolveBounds(selected, rect, vertical,
            owner.GetValue(AbstractTabControl.IndicatorModeProperty),
            owner.GetValue(AbstractTabControl.IndicatorFixedLengthProperty));
        using var snap = !indicator.IsVisible && Initialization.IsReady
            ? new TransitionSuppressionScope(owner)
            : null;
        indicator.SetCurrentValue(Visual.IsVisibleProperty, true);
        indicator.SetCurrentValue(vertical ? Control.HeightProperty : Control.WidthProperty, bounds.Length);
        var translation = Matrix.CreateTranslation(vertical ? 0 : bounds.Start, vertical ? bounds.Start : 0);
        var current = owner.GetBaseValue(transform);
        if (!current.HasValue || current.Value?.Value != translation)
        {
            var builder = new TransformOperations.Builder(1);
            builder.AppendTranslate(translation.M31, translation.M32);
            owner.SetValue(transform, builder.Build());
        }
        Initialization.CompleteInitialization();
    }
}
