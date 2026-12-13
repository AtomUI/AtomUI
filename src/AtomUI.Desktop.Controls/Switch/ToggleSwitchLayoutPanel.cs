using AtomUI.Controls;
using Avalonia;
using Avalonia.Controls;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// Stacks the switch layers. Only the labels contribute to natural width. A larger knob must neither
/// hide a change in label width from the parent nor be constrained to the height of the track.
/// </summary>
internal sealed class ToggleSwitchLayoutPanel : Panel
{
    protected override Size MeasureOverride(Size availableSize)
    {
        var content = default(Size);
        foreach (var child in Children)
        {
            child.Measure(child is SwitchKnob knob ? knob.KnobSize : availableSize);
            if (child is ToggleSwitchContentPanel)
            {
                content = child.DesiredSize;
            }
        }
        return content;
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        foreach (var child in Children)
        {
            child.Arrange(new Rect(child is SwitchKnob knob ? knob.KnobSize : finalSize));
        }
        return finalSize;
    }
}
