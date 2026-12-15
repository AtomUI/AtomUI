using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Interactivity;

namespace AtomUI.Desktop.Controls;

internal sealed class ImagePreviewerOverlayHost : ContentControl
{
    private readonly ImagePreviewSession _session;
    private readonly TopLevel _parent;
    private IconButton? _closeButton;

    static ImagePreviewerOverlayHost()
    {
        FocusableProperty.OverrideDefaultValue<ImagePreviewerOverlayHost>(true);
    }

    internal ImagePreviewerOverlayHost(ImagePreviewSession session, TopLevel parent)
    {
        _session = session;
        _parent = parent;
    }

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        if (_closeButton != null)
        {
            _closeButton.Click -= HandleCloseButtonClicked;
        }

        _closeButton = e.NameScope.Find<IconButton>("PART_CloseButton");
        if (_closeButton != null)
        {
            _closeButton.Click += HandleCloseButtonClicked;
        }
    }

    protected override Size MeasureOverride(Size availableSize)
    {
        var size = availableSize;
        if (double.IsInfinity(size.Width) || double.IsInfinity(size.Height))
        {
            size = _parent.ClientSize;
        }

        base.MeasureOverride(size);
        return size;
    }

    private void HandleCloseButtonClicked(object? sender, RoutedEventArgs e)
    {
        _session.RequestClose();
    }
}
