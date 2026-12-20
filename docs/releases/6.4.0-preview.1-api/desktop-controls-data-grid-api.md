# `AtomUI.Desktop.Controls.DataGrid.dll` · API

[API index · 变更索引](overview.md)

`-` 6.3.5 · `+` 6.4.0-preview.1 · `net8.0` · `net10.0` · `net11.0`

## `AtomUI.Generated.AtomUIDesktopControlsDataGrid.ControlPackageGroup_C666E2FC08479954`

```diff
- [System.ComponentModel.EditorBrowsableAttribute(System.ComponentModel.EditorBrowsableState.Never)] public sealed class AtomUI.Generated.AtomUIDesktopControlsDataGrid.ControlPackageGroup_C666E2FC08479954
```

## `AtomUI.Generated.AtomUIDesktopControlsDataGrid.ControlPackageGroup_C84BBB12597CB47E`

```diff
+ [System.ComponentModel.EditorBrowsableAttribute(System.ComponentModel.EditorBrowsableState.Never)] public sealed class AtomUI.Generated.AtomUIDesktopControlsDataGrid.ControlPackageGroup_C84BBB12597CB47E
```

## `AtomUI.Desktop.Controls.DataGrid`

```diff
- public static readonly Avalonia.StyledProperty<bool> AutoGenerateColumnsProperty
- public static readonly Avalonia.StyledProperty<bool> CanUserFilterColumnsProperty
- public static readonly Avalonia.StyledProperty<bool> CanUserReorderColumnsProperty
- public static readonly Avalonia.StyledProperty<bool> CanUserReorderRowsProperty
- public static readonly Avalonia.StyledProperty<bool> CanUserResizeColumnsProperty
- public static readonly Avalonia.StyledProperty<bool> CanUserSortColumnsProperty
+ public static readonly Avalonia.StyledProperty<bool> IsColumnAutoGenerationEnabledProperty
+ public static readonly Avalonia.StyledProperty<bool> IsUserColumnFilteringEnabledProperty
+ public static readonly Avalonia.StyledProperty<bool> IsUserColumnReorderingEnabledProperty
+ public static readonly Avalonia.StyledProperty<bool> IsUserColumnResizingEnabledProperty
+ public static readonly Avalonia.StyledProperty<bool> IsUserColumnSortingEnabledProperty
+ public static readonly Avalonia.StyledProperty<bool> IsUserRowReorderingEnabledProperty
- public bool AutoGenerateColumns { get; set; }
- public bool CanUserFilterColumns { get; set; }
- public bool CanUserReorderColumns { get; set; }
- public bool CanUserReorderRows { get; set; }
- public bool CanUserResizeColumns { get; set; }
- public bool CanUserSortColumns { get; set; }
+ public bool IsColumnAutoGenerationEnabled { get; set; }
+ public bool IsUserColumnFilteringEnabled { get; set; }
+ public bool IsUserColumnReorderingEnabled { get; set; }
+ public bool IsUserColumnResizingEnabled { get; set; }
+ public bool IsUserColumnSortingEnabled { get; set; }
+ public bool IsUserRowReorderingEnabled { get; set; }
- public event System.EventHandler<AtomUI.Desktop.Controls.DataGridColumnEventArgs>? Filtering
+ public event System.EventHandler<AtomUI.Desktop.Controls.DataGridColumnFilterEventArgs>? Filtering
+ public void ClearFilter(AtomUI.Desktop.Controls.DataGridFieldId field)
+ public void ClearFilter(string fieldName)
- public void Filter(int columnIndex, System.Collections.Generic.List<object> filterValues)
- protected internal virtual void NotifyColumnFiltering(AtomUI.Desktop.Controls.DataGridColumnEventArgs e)
- protected internal virtual void NotifyColumnSorting(AtomUI.Desktop.Controls.DataGridColumnEventArgs e)
+ protected internal virtual void OnFiltering(AtomUI.Desktop.Controls.DataGridColumnFilterEventArgs e)
+ protected internal virtual void OnSorting(AtomUI.Desktop.Controls.DataGridColumnEventArgs e)
+ public void SetFilter(AtomUI.Desktop.Controls.DataGridFieldId field, System.Collections.IEnumerable? values)
+ public void SetFilter(AtomUI.Desktop.Controls.DataGridFieldId field, params object?[]? values)
+ public void SetFilter(int columnIndex, System.Collections.IEnumerable? filterValues)
+ public void SetFilter(int columnIndex, params object?[]? filterValues)
+ public void SetFilter(string fieldName, System.Collections.IEnumerable? values)
+ public void SetFilter(string fieldName, params object?[]? values)
```

## `AtomUI.Desktop.Controls.DataGridCell`

```diff
+ public bool IsColumnBeingReordered { get; private set; }
- public bool OwningColumnDragging { get; internal set; }
- protected override void OnAttachedToVisualTree(Avalonia.VisualTreeAttachmentEventArgs e)
- protected override void OnDetachedFromVisualTree(Avalonia.VisualTreeAttachmentEventArgs e)
```

## `AtomUI.Desktop.Controls.DataGridColumn`

```diff
+ public static readonly Avalonia.StyledProperty<AtomUI.Desktop.Controls.DataGridFilterEvaluator?> FilterEvaluatorProperty
+ public static readonly Avalonia.StyledProperty<AtomUI.Desktop.Controls.DataGridFrozenPosition> FrozenPositionProperty
- public bool CanUserFilter { get; set; }
- public bool CanUserReorder { get; set; }
- public bool CanUserResize { get; set; }
- public bool? CanUserSort { get; set; }
- public System.Func<object?, object?, bool>? FilterEvaluator { get; set; }
+ public AtomUI.Desktop.Controls.DataGridFilterEvaluator? FilterEvaluator { get; set; }
+ public AtomUI.Desktop.Controls.DataGridFrozenPosition FrozenPosition { get; set; }
- public bool IsFrozen { get; set; }
+ public bool IsFrozen { get; }
+ public bool IsUserFilteringEnabled { get; set; }
+ public bool IsUserReorderingEnabled { get; set; }
+ public bool IsUserResizingEnabled { get; set; }
+ public bool? IsUserSortingEnabled { get; set; }
- public System.Func<object, object, bool>? OnFilter { get; set; }
- protected internal DataGridColumn()
+ protected DataGridColumn()
- public void Filter(System.Collections.Generic.List<object> filterValues)
+ public void SetFilter(System.Collections.IEnumerable? filterValues)
+ public void SetFilter(params object?[]? filterValues)
```

## `AtomUI.Desktop.Controls.DataGridColumnFilterEventArgs`

```diff
- public class AtomUI.Desktop.Controls.DataGridColumnFilterEventArgs : System.EventArgs
+ public class AtomUI.Desktop.Controls.DataGridColumnFilterEventArgs : AtomUI.Desktop.Controls.DataGridColumnEventArgs
- public AtomUI.Desktop.Controls.DataGridColumn Column { get; }
- public System.Collections.Generic.List<object> FilterValues { get; }
+ public System.Collections.Generic.IReadOnlyList<object?> FilterValues { get; set; }
+ public DataGridColumnFilterEventArgs(AtomUI.Desktop.Controls.DataGridColumn column, System.Collections.Generic.IReadOnlyList<object?> filterValues)
- public DataGridColumnFilterEventArgs(AtomUI.Desktop.Controls.DataGridColumn column, System.Collections.Generic.List<object> filterValues)
```

## `AtomUI.Desktop.Controls.DataGridFilterEvaluator`

```diff
+ public delegate bool AtomUI.Desktop.Controls.DataGridFilterEvaluator(object row, object? filterValue)
+ public DataGridFilterEvaluator(object @object, nint method)
+ public virtual System.IAsyncResult BeginInvoke(object row, object? filterValue, System.AsyncCallback callback, object @object)
+ public virtual bool EndInvoke(System.IAsyncResult result)
+ public virtual bool Invoke(object row, object? filterValue)
```

## `AtomUI.Desktop.Controls.DataGridFrozenPosition`

```diff
+ public enum AtomUI.Desktop.Controls.DataGridFrozenPosition : int
+ Left = 1
+ None = 0
+ Right = 2
+ public DataGridFrozenPosition()
```

## `AtomUI.Desktop.Controls.DataGridLocalSource<T>`

```diff
- public sealed class AtomUI.Desktop.Controls.DataGridLocalSource<T> : AtomUI.Desktop.Controls.IDataGridEditableSource, AtomUI.Desktop.Controls.IDataGridMovableSource, AtomUI.Desktop.Controls.IDataGridMoveAvailability, AtomUI.Desktop.Controls.IDataGridSource, System.IDisposable
+ public sealed class AtomUI.Desktop.Controls.DataGridLocalSource<T> : AtomUI.Desktop.Controls.IDataGridEditableSource, AtomUI.Desktop.Controls.IDataGridLocalSource, AtomUI.Desktop.Controls.IDataGridMovableSource, AtomUI.Desktop.Controls.IDataGridMoveAvailability, AtomUI.Desktop.Controls.IDataGridSource, System.IDisposable
```

## `AtomUI.Desktop.Controls.DataGridToken`

```diff
+ public Avalonia.Media.Color HeaderIconActiveColor { get; set; }
+ public Avalonia.Media.Color RowSelectedLinkColor { get; set; }
```
