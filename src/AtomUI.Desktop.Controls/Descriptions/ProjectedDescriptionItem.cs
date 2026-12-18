using AtomUI.Controls.Utils;
using Avalonia;
using Avalonia.Data;

namespace AtomUI.Desktop.Controls;

internal sealed class ProjectedDescriptionItem : DescriptionItem, IDisposable
{
    private readonly BindingEvaluator<string?> _label;
    private readonly BindingEvaluator<object?> _content;

    internal object Source { get; }

    internal ProjectedDescriptionItem(object source, BindingBase label, BindingBase content)
    {
        Source = source;
        // These bindings target data entries before any cell exists and must survive grid layout changes.
        _label = BindingEvaluator<string?>.TryCreate(label);
        try
        {
            _content = BindingEvaluator<object?>.TryCreate(content);
            Label = _label.Evaluate(source) ?? string.Empty;
            Content = _content.Evaluate(source);
            _label.PropertyChanged += HandleValueChanged;
            _content.PropertyChanged += HandleValueChanged;
        }
        catch
        {
            _label.Dispose();
            _content?.Dispose();
            throw;
        }
    }

    private void HandleValueChanged(object? sender, AvaloniaPropertyChangedEventArgs e)
    {
        if (e.Property == BindingEvaluator<string?>.ValueProperty)
        {
            Label = _label.Value ?? string.Empty;
        }
        else if (e.Property == BindingEvaluator<object?>.ValueProperty)
        {
            Content = _content.Value;
        }
    }

    public void Dispose()
    {
        _label.PropertyChanged -= HandleValueChanged;
        _content.PropertyChanged -= HandleValueChanged;
        _label.Dispose();
        _content.Dispose();
    }
}
