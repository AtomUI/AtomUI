using Avalonia;
using Avalonia.Controls.Shapes;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// Supplies the row separator's template measurements and brush. In a viewport that projects this
/// part, the rows presenter supplies its position and the viewport draws it.
/// </summary>
internal sealed class DataGridRowSeparator : Rectangle
{
    protected override Type StyleKeyOverride => typeof(Rectangle);

    private DataGrid? ProjectingGrid => TemplatedParent switch
    {
        DataGridRow row => row.SeparatorProjectionGrid,
        DataGridRowHeader { Owner: DataGridRow row } => row.SeparatorProjectionGrid,
        _ => null
    };

    /// <inheritdoc />
    protected override Geometry CreateDefiningGeometry() =>
        ProjectingGrid is null ? base.CreateDefiningGeometry() : new StreamGeometry();

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == FillProperty || change.Property == IsVisibleProperty || change.Property == OpacityProperty)
        {
            ProjectingGrid?.InvalidateRowSeparators();
        }
    }
}
