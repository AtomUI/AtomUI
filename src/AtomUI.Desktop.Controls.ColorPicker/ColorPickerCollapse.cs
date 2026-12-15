namespace AtomUI.Desktop.Controls;

internal class ColorPickerCollapse : Collapse
{
    protected override Type StyleKeyOverride { get; } = typeof(Collapse);

    protected override bool IsItemInitiallySelected(object? item) =>
        item is ColorPickerPalette palette ? palette.IsOpen : base.IsItemInitiallySelected(item);
}
