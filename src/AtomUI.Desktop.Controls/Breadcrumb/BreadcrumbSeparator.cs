using AtomUI.Generated.AtomUIDesktopControls;
using Avalonia.Controls.Presenters;
using Avalonia.Data;
using Avalonia.Layout;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// A separator follows one realized item until it leaves the panel or becomes the last item.
/// </summary>
internal sealed class BreadcrumbSeparator : IDisposable
{
    internal ContentPresenter Presenter { get; }

    private readonly IDisposable _foreground;
    private readonly IDisposable _margin;

    internal BreadcrumbSeparator(BreadcrumbItem item, IObservable<object?> foreground, IObservable<object?> margin)
    {
        Presenter = new ContentPresenter
        {
            HorizontalContentAlignment = HorizontalAlignment.Center,
            VerticalContentAlignment = VerticalAlignment.Center,
            IsHitTestVisible = false,
            ContentTemplate = item.SeparatorTemplate,
            Content = item.Separator
        };
        Presenter.Classes.Add(BreadcrumbSemanticParts.SeparatorClass);
        // Runtime siblings have no template parent. Template priority leaves semantic styles in control.
        _foreground = Presenter.Bind(ContentPresenter.ForegroundProperty, foreground, BindingPriority.Template);
        _margin = Presenter.Bind(ContentPresenter.MarginProperty, margin, BindingPriority.Template);
    }

    public void Dispose()
    {
        _foreground.Dispose();
        _margin.Dispose();
    }
}
