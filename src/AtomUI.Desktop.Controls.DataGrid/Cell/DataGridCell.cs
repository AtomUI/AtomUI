// (c) Copyright Microsoft Corporation.
// This source is subject to the Microsoft Public License (Ms-PL).
// Please see http://go.microsoft.com/fwlink/?LinkID=131993 for details.
// All other rights reserved.

using System.Diagnostics;
using AtomUI.Controls;
using AtomUI.Generated.AtomUIDesktopControlsDataGrid;
using AtomUI.Utils;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Shapes;
using Avalonia.Input;
using Avalonia.Media;

using AtomUI.Theme;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// A cell of a <see cref="DataGrid" /> body row. The owning <see cref="DataGridColumn" /> generates
/// the content and supplies the theme and the style classes. The cell mirrors the selection, current,
/// editing, validity and focus state in its <c>:selected</c>, <c>:current</c>, <c>:edited</c>,
/// <c>:invalid</c> and <c>:focus</c> pseudo-classes, and forwards pointer presses to the grid, which
/// handles focus, selection and editing. Cells that have no owning column, row or grid, such as the
/// corner header cells, are skipped by that logic.
/// </summary>
// Visual container follows the DataGrid owner, including TokenTransitions in its template.
[TokenOwnerTransparent]
[TemplatePart(DataGridCellThemeConstants.RightGridLinePart, typeof(Rectangle))]
[PseudoClasses(StdPseudoClass.Selected, StdPseudoClass.Current, StdPseudoClass.Edited, StdPseudoClass.Invalid,
    StdPseudoClass.Focus)]
public class DataGridCell : ContentControl
{
    #region 公共属性定义

    /// <summary>
    /// Identifies the <see cref="IsValid" /> property.
    /// </summary>
    public static readonly DirectProperty<DataGridCell, bool> IsValidProperty =
        AvaloniaProperty.RegisterDirect<DataGridCell, bool>(
            nameof(IsValid),
            o => o.IsValid);

    bool _isValid = true;

    /// <summary>
    /// Gets or sets whether the cell passed validation. It is <see langword="false" /> after the edited
    /// cell failed validation, and the owning grid resets it together with the validity of the editing
    /// row and its cells. A value of <see langword="false" /> makes <see cref="UpdatePseudoClasses" />
    /// set the <c>:invalid</c> pseudo-class.
    /// </summary>
    public bool IsValid
    {
        get => _isValid;
        internal set => SetAndRaise(IsValidProperty, ref _isValid, value);
    }

    bool _isSorting = false;

    /// <summary>
    /// Gets or sets whether the owning column is sorted. The grid keeps it in step with the sort state
    /// of the column; <see langword="true" /> lets the theme paint the cell with the sorted column
    /// background.
    /// </summary>
    public bool IsSorting
    {
        get => _isSorting;
        internal set => SetAndRaise(IsSortingProperty, ref _isSorting, value);
    }

    private bool _isColumnBeingReordered;

    /// <summary>
    /// Whether the user is dragging this cell's column to a new position. Resizing its header
    /// does not activate the reorder background.
    /// </summary>
    public bool IsColumnBeingReordered
    {
        get => _isColumnBeingReordered;
        private set => SetAndRaise(IsColumnBeingReorderedProperty, ref _isColumnBeingReordered, value);
    }

    #endregion

    #region 内部属性定义

    internal static readonly StyledProperty<CustomizableSizeType> SizeTypeProperty =
        CustomizableSizeTypeControlProperty.SizeTypeProperty.AddOwner<DataGridCell>();

    internal static readonly DirectProperty<DataGridCell, bool> IsSortingProperty =
        AvaloniaProperty.RegisterDirect<DataGridCell, bool>(
            nameof(IsSorting),
            o => o.IsSorting, 
            (o, v) => o.IsSorting = v);

    internal static readonly DirectProperty<DataGridCell, bool> IsColumnBeingReorderedProperty =
        AvaloniaProperty.RegisterDirect<DataGridCell, bool>(
            nameof(IsColumnBeingReordered),
            o => o.IsColumnBeingReordered);

    internal static readonly DirectProperty<DataGridCell, bool> IsFrozenProperty =
        AvaloniaProperty.RegisterDirect<DataGridCell, bool>(
            nameof(IsFrozen),
            o => o.IsFrozen, 
            (o, v) => o.IsFrozen = v);

    internal static readonly DirectProperty<DataGridCell, bool> IsClipContentProperty =
        AvaloniaProperty.RegisterDirect<DataGridCell, bool>(
            nameof(IsClipContent),
            o => o.IsClipContent, 
            (o, v) => o.IsClipContent = v);

    internal CustomizableSizeType SizeType
    {
        get => GetValue(SizeTypeProperty);
        set => SetValue(SizeTypeProperty, value);
    }

    bool _isFrozen = false;

    internal bool IsFrozen
    {
        get => _isFrozen;
        set => SetAndRaise(IsFrozenProperty, ref _isFrozen, value);
    }

    bool _isClipContent = true;

    internal bool IsClipContent
    {
        get => _isClipContent;
        set => SetAndRaise(IsClipContentProperty, ref _isClipContent, value);
    }

    internal DataGridRow? OwningRow { get; set; }

    internal DataGridColumn? OwningColumn
    {
        get => _owningColumn;
        set
        {
            if (_owningColumn != value)
            {
                _owningColumn = value;
                OnOwningColumnSet(value);
            }
        }
    }

    internal DataGrid? OwningGrid => OwningRow?.OwningGrid ?? OwningColumn?.OwningGrid;

    internal int ColumnIndex => OwningColumn?.Index ?? -1;
    internal int RowIndex => OwningRow?.Index ?? -1;

    internal bool IsCurrent => OwningGrid != null &&
                               OwningColumn != null &&
                               OwningRow != null &&
                               OwningGrid.CurrentColumnIndex == OwningColumn.Index &&
                               OwningGrid.CurrentSlot == OwningRow.Slot;

    private bool IsEdited => OwningGrid != null &&
                             OwningGrid.EditingRow == OwningRow &&
                             OwningGrid.EditingColumnIndex == ColumnIndex;

    private bool IsMouseOver
    {
        get => OwningRow != null && OwningRow.MouseOverColumnIndex == ColumnIndex;
        set
        {
            Debug.Assert(OwningRow != null);
            if (value != IsMouseOver)
            {
                if (value)
                {
                    OwningRow.MouseOverColumnIndex = ColumnIndex;
                }
                else
                {
                    OwningRow.MouseOverColumnIndex = null;
                }
            }
        }
    }

    #endregion

    private DataGridColumn? _owningColumn;

    private Rectangle? _rightGridLine;
    private RectangleGeometry? _clipGeometry;
    private IDisposable? _owningRowBinding;

    internal bool HasLongLivedSortSubscription => false;

    static DataGridCell()
    {
        PointerPressedEvent.AddClassHandler<DataGridCell>(
            (x, e) => x.HandlePointerPressed(e), handledEventsToo: true);
        FocusableProperty.OverrideDefaultValue<DataGridCell>(true);
        IsTabStopProperty.OverrideDefaultValue<DataGridCell>(false);
        AutomationProperties.IsOffscreenBehaviorProperty.OverrideDefaultValue<DataGridCell>(
            IsOffscreenBehavior.FromClip);
    }

    public DataGridCell()
    {
        Classes.Add(DataGridSemanticParts.BodyCellClass);
    }

    /// <summary>
    /// Applies the cell state and resolves the grid line of the new template.
    /// </summary>
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        UpdatePseudoClasses();
        _rightGridLine = e.NameScope.Find<Rectangle>(DataGridCellThemeConstants.RightGridLinePart);
        if (_rightGridLine != null && OwningColumn == null)
        {
            // Turn off the right GridLine for filler cells
            _rightGridLine.IsVisible = false;
        }
        else
        {
            EnsureGridLine(null);
        }
    }

    /// <summary>
    /// Called when the pointer enters the cell. Calls the base implementation and, for a cell that belongs
    /// to a row, marks the cell's column as the row's mouse-over column.
    /// </summary>
    protected override void OnPointerEntered(PointerEventArgs e)
    {
        base.OnPointerEntered(e);

        if (OwningRow != null)
        {
            IsMouseOver = true;
        }
    }

    /// <summary>
    /// Called when the pointer leaves the cell. Calls the base implementation and, for a cell that belongs
    /// to a row, clears the row's mouse-over column.
    /// </summary>
    protected override void OnPointerExited(PointerEventArgs e)
    {
        base.OnPointerExited(e);

        if (OwningRow != null)
        {
            IsMouseOver = false;
        }
    }

    #region 内部协作 API

    // The grid creates cells outside the row template. The cell collection owns the size
    // binding for the interval between insertion and removal.
    internal void BindOwningRowProperties(DataGridRow owningRow)
    {
        _owningRowBinding?.Dispose();
        _owningRowBinding = Bind(SizeTypeProperty, owningRow[!DataGridRow.SizeTypeProperty]);
    }

    internal void ReleaseOwningRowBinding()
    {
        _owningRowBinding?.Dispose();
        _owningRowBinding = null;
    }

    // Generated content can subscribe directly to the grid and outlive the cell's row binding.
    internal void ReleaseColumnElement()
    {
        if (Content is Control element)
        {
            OwningColumn?.ReleaseElement(element);
        }
    }

    internal void UpdatePseudoClasses()
    {
        if (OwningGrid == null || OwningColumn == null || OwningRow == null || !OwningRow.IsVisible ||
            OwningRow.Slot == -1)
        {
            return;
        }

        PseudoClasses.Set(StdPseudoClass.Selected, OwningRow.IsSelected);
        PseudoClasses.Set(StdPseudoClass.Current, IsCurrent);
        PseudoClasses.Set(StdPseudoClass.Edited, IsEdited);
        PseudoClasses.Set(StdPseudoClass.Invalid, !IsValid);
        PseudoClasses.Set(StdPseudoClass.Focus, OwningGrid.IsFocused && IsCurrent);
    }

    // Makes sure the right gridline has the proper stroke and visibility. If lastVisibleColumn is specified, the
    // right gridline will be collapsed if this cell belongs to the lastVisibleColumn and there is no filler column
    internal void EnsureGridLine(DataGridColumn? lastVisibleColumn)
    {
        if (OwningGrid != null && _rightGridLine != null)
        {
            bool newVisibility =
                OwningGrid.AreVerticalGridLinesVisible
                && ((OwningGrid.ColumnsInternal.FillerColumn != null &&
                     OwningGrid.ColumnsInternal.FillerColumn.IsActive) || OwningColumn != lastVisibleColumn);

            if (newVisibility != _rightGridLine.IsVisible)
            {
                _rightGridLine.IsVisible = newVisibility;
            }

            _rightGridLine.Width = BorderUtils.BuildRenderScaleAwareThickness(OwningGrid, OwningGrid.BorderThickness.Left);
        }
    }

    internal void UpdateClipGeometry(Rect clipRect)
    {
        if (_clipGeometry is null)
        {
            _clipGeometry = new RectangleGeometry
            {
                Rect = clipRect
            };
        }
        else if (!_clipGeometry.Rect.Equals(clipRect))
        {
            _clipGeometry.Rect = clipRect;
            InvalidateVisual();
        }

        if (!ReferenceEquals(Clip, _clipGeometry))
        {
            Clip = _clipGeometry;
        }
    }

    internal void ClearClipGeometry()
    {
        if (Clip is not null)
        {
            Clip = null;
        }
    }

    internal void UpdateColumnState()
    {
        IsSorting = OwningColumn?.SortState.Direction is not null;
        IsColumnBeingReordered = OwningColumn is { HasHeaderCell: true } column &&
                                 column.HeaderCell.HeaderDragMode == DataGridColumnHeader.DragMode.Reorder;
    }

    #endregion

    // TODO TabStop: verify that this handler takes the tab-stop behavior of the grid fully into account
    // and complete it where it is missing. Remove this TODO when that is done.
    private void HandlePointerPressed(PointerPressedEventArgs e)
    {
        // OwningGrid is null for TopLeftHeaderCell and TopRightHeaderCell because they have no OwningRow
        if (OwningGrid == null || OwningColumn == null || OwningRow == null)
        {
            return;
        }

        var handledByChild = e.Handled;
        OwningGrid.NotifyCellPointerPressed(new DataGridCellPointerPressedEventArgs(this, OwningRow, OwningColumn, e));

        // If a child control already handled this click (for example, a ToggleButton),
        // let the child complete its own interaction without DataGrid overriding focus/state.
        if (handledByChild)
        {
            return;
        }

        // If handlers on DataGrid canceled selection explicitly, do not continue.
        if (e.Handled)
        {
            return;
        }

        if (e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
        {
            if (OwningGrid.IsTabStop)
            {
                OwningGrid.Focus();
            }

            if (OwningRow != null)
            {
                var handled = false;
                if (OwningColumn != null && OwningColumn.IsEditable())
                {
                    handled = OwningGrid.UpdateStateOnMouseLeftButtonDown(e, ColumnIndex, OwningRow.Slot, !handledByChild);
                }
                
                // Do not handle PointerPressed with touch or pen,
                // so we can start scroll gesture on the same event.
                if (e.Pointer.Type != PointerType.Touch && e.Pointer.Type != PointerType.Pen)
                {
                    e.Handled = e.Handled || handled;
                }
            }
        }
        else if (e.GetCurrentPoint(this).Properties.IsRightButtonPressed)
        {
            if (OwningGrid.IsTabStop)
            {
                OwningGrid.Focus();
            }

            if (OwningRow != null)
            {
                var handled = OwningGrid.UpdateStateOnMouseRightButtonDown(e, ColumnIndex, OwningRow.Slot, !handledByChild);
                e.Handled = e.Handled || handled;
            }
        }
    }

    private void OnOwningColumnSet(DataGridColumn? column)
    {
        UpdateColumnState();
        if (column == null)
        {
            Classes.Clear();
            Classes.Add(DataGridSemanticParts.BodyCellClass);
            ClearValue(ThemeProperty);
        }
        else
        {
            if (Theme != column.CellTheme)
            {
                Theme = column.CellTheme;
            }

            Classes.Replace(column.CellStyleClasses);
            Classes.Add(DataGridSemanticParts.BodyCellClass);
        }
    }
}
