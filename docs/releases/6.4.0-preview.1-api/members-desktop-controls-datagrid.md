# AtomUI.Desktop.Controls.DataGrid · CP0002

[Binary compatibility · 二进制兼容性](compatibility.md#cp0002) · [API index · 变更索引](overview.md)

6.3.5 signatures to migrate · 需要迁移的旧签名

```text
bool AtomUI.Desktop.Controls.DataGrid.AutoGenerateColumns.get
void AtomUI.Desktop.Controls.DataGrid.AutoGenerateColumns.set
Avalonia.StyledProperty<bool> AtomUI.Desktop.Controls.DataGrid.AutoGenerateColumnsProperty
bool AtomUI.Desktop.Controls.DataGrid.CanUserFilterColumns.get
void AtomUI.Desktop.Controls.DataGrid.CanUserFilterColumns.set
Avalonia.StyledProperty<bool> AtomUI.Desktop.Controls.DataGrid.CanUserFilterColumnsProperty
bool AtomUI.Desktop.Controls.DataGrid.CanUserReorderColumns.get
void AtomUI.Desktop.Controls.DataGrid.CanUserReorderColumns.set
Avalonia.StyledProperty<bool> AtomUI.Desktop.Controls.DataGrid.CanUserReorderColumnsProperty
bool AtomUI.Desktop.Controls.DataGrid.CanUserReorderRows.get
void AtomUI.Desktop.Controls.DataGrid.CanUserReorderRows.set
Avalonia.StyledProperty<bool> AtomUI.Desktop.Controls.DataGrid.CanUserReorderRowsProperty
bool AtomUI.Desktop.Controls.DataGrid.CanUserResizeColumns.get
void AtomUI.Desktop.Controls.DataGrid.CanUserResizeColumns.set
Avalonia.StyledProperty<bool> AtomUI.Desktop.Controls.DataGrid.CanUserResizeColumnsProperty
bool AtomUI.Desktop.Controls.DataGrid.CanUserSortColumns.get
void AtomUI.Desktop.Controls.DataGrid.CanUserSortColumns.set
Avalonia.StyledProperty<bool> AtomUI.Desktop.Controls.DataGrid.CanUserSortColumnsProperty
void AtomUI.Desktop.Controls.DataGrid.Filter(int, System.Collections.Generic.List<object>)
void AtomUI.Desktop.Controls.DataGrid.NotifyColumnFiltering(AtomUI.Desktop.Controls.DataGridColumnEventArgs)
void AtomUI.Desktop.Controls.DataGrid.NotifyColumnSorting(AtomUI.Desktop.Controls.DataGridColumnEventArgs)
bool AtomUI.Desktop.Controls.DataGridCell.OwningColumnDragging.get
bool AtomUI.Desktop.Controls.DataGridColumn.CanUserFilter.get
void AtomUI.Desktop.Controls.DataGridColumn.CanUserFilter.set
bool AtomUI.Desktop.Controls.DataGridColumn.CanUserReorder.get
void AtomUI.Desktop.Controls.DataGridColumn.CanUserReorder.set
bool AtomUI.Desktop.Controls.DataGridColumn.CanUserResize.get
void AtomUI.Desktop.Controls.DataGridColumn.CanUserResize.set
bool? AtomUI.Desktop.Controls.DataGridColumn.CanUserSort.get
void AtomUI.Desktop.Controls.DataGridColumn.CanUserSort.set
void AtomUI.Desktop.Controls.DataGridColumn.Filter(System.Collections.Generic.List<object>)
System.Func<object?, object?, bool>? AtomUI.Desktop.Controls.DataGridColumn.FilterEvaluator.get
void AtomUI.Desktop.Controls.DataGridColumn.IsFrozen.set
System.Func<object, object, bool>? AtomUI.Desktop.Controls.DataGridColumn.OnFilter.get
void AtomUI.Desktop.Controls.DataGridColumn.OnFilter.set
AtomUI.Desktop.Controls.DataGridColumnFilterEventArgs.DataGridColumnFilterEventArgs(AtomUI.Desktop.Controls.DataGridColumn, System.Collections.Generic.List<object>)
System.Collections.Generic.List<object> AtomUI.Desktop.Controls.DataGridColumnFilterEventArgs.FilterValues.get
```
