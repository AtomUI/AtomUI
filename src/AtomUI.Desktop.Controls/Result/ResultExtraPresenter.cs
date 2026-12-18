using Avalonia;
using Avalonia.Controls.Presenters;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// Includes the action margin only when the generated content contributes height.
/// </summary>
internal sealed class ResultExtraPresenter : ContentPresenter
{
    protected override Size MeasureCore(Size availableSize)
    {
        // Keep measuring the child so that a hidden button or an empty panel can become visible later.
        var size = base.MeasureCore(availableSize);
        return Child is { IsVisible: true, DesiredSize.Height: > 0 } &&
               !(ContentTemplate is null && Content is string text && string.IsNullOrWhiteSpace(text))
            ? size
            : default;
    }
}
