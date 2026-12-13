namespace AtomUI.Controls.Commons;

internal sealed class CheckableTagOptionItem
{
    public CheckableTagOptionItem(object source, object value, object? content)
    {
        Source  = source;
        Value   = value;
        Content = content;
    }

    public object Source { get; }

    public object Value { get; }

    public object? Content { get; }

    // A projection of the group selection that is available before the container joins the tree.
    public bool IsChecked { get; set; }
}
