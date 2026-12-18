namespace AtomUI.Desktop.Controls;

internal class ColorPickerCollapse : Collapse
{
    protected override Type StyleKeyOverride { get; } = typeof(Collapse);

    protected override bool IsItemInitiallyExpanded(object? item) =>
        item is ColorPickerPalette palette ? palette.IsOpen : base.IsItemInitiallyExpanded(item);
}
