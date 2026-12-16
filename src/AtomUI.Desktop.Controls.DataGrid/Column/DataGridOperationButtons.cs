using AtomUI.Controls;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Interactivity;

namespace AtomUI.Desktop.Controls;

internal class DataGridOperationButtons : TemplatedControl
{
    #region 公共属性定义

    public static readonly StyledProperty<bool> IsMotionEnabledProperty =
        MotionAwareControlProperty.IsMotionEnabledProperty.AddOwner<DataGridOperationButtons>();

    public static readonly StyledProperty<bool> IsEditEnabledProperty =
        AvaloniaProperty.Register<DataGridOperationButtons, bool>(nameof(IsEditEnabled));

    public static readonly StyledProperty<bool> IsDeleteEnabledProperty =
        AvaloniaProperty.Register<DataGridOperationButtons, bool>(nameof(IsDeleteEnabled));

    public bool IsMotionEnabled
    {
        get => GetValue(IsMotionEnabledProperty);
        set => SetValue(IsMotionEnabledProperty, value);
    }

    public bool IsEditEnabled
    {
        get => GetValue(IsEditEnabledProperty);
        set => SetValue(IsEditEnabledProperty, value);
    }

    public bool IsDeleteEnabled
    {
        get => GetValue(IsDeleteEnabledProperty);
        set => SetValue(IsDeleteEnabledProperty, value);
    }

    #endregion

    #region 内部属性定义

    internal static readonly DirectProperty<DataGridOperationButtons, bool> IsEditingProperty =
        AvaloniaProperty.RegisterDirect<DataGridOperationButtons, bool>(
            nameof(IsEditing),
            o => o.IsEditing,
            (o, v) => o.IsEditing = v);

    private bool _isEditing;

    internal bool IsEditing
    {
        get => _isEditing;
        set => SetAndRaise(IsEditingProperty, ref _isEditing, value);
    }

    internal DataGrid? OwningGrid { get; set; }
    internal DataGridRow? OwningRow { get; set; }

    #endregion

    private HyperLinkTextBlock? _editAction;
    private PopupConfirm? _deleteAction;
    private HyperLinkTextBlock? _saveAction;
    private PopupConfirm? _cancelAction;
    private IDisposable? _owningGridBinding;
    private IDisposable? _editingModeBinding;

    static DataGridOperationButtons()
    {
        HyperLinkTextBlock.ClickEvent.AddClassHandler<DataGridOperationButtons>(
            (buttons, args) => buttons.HandleActionClick(args));
        PopupConfirm.ConfirmedEvent.AddClassHandler<DataGridOperationButtons>(
            (buttons, args) => buttons.HandlePopupConfirmed(args));
    }

    #region 内部协作 API

    // The column creates the buttons outside a template. The grid and the assigned row
    // have separate lifetimes because the buttons can be recycled before the column is removed.
    internal void BindOwningGridProperties(DataGrid owningGrid)
    {
        _owningGridBinding?.Dispose();
        _owningGridBinding = Bind(IsMotionEnabledProperty, owningGrid[!DataGrid.IsMotionEnabledProperty]);
    }

    internal void ReleaseOwningGridBinding()
    {
        _owningGridBinding?.Dispose();
        _owningGridBinding = null;
        OwningGrid = null;
        if (OwningRow is { } row)
        {
            NotifyUnLoadingRow(row);
        }
    }

    internal void NotifyLoadingRow(DataGridRow row)
    {
        if (ReferenceEquals(OwningRow, row))
        {
            return;
        }
        _editingModeBinding?.Dispose();
        OwningRow = row;
        _editingModeBinding = Bind(IsEditingProperty, row[!DataGridRow.IsEditingModeProperty]);
    }

    internal void NotifyUnLoadingRow(DataGridRow row)
    {
        if (ReferenceEquals(OwningRow, row))
        {
            _editingModeBinding?.Dispose();
            _editingModeBinding = null;
            OwningRow = null;
            IsEditing = false;
        }
    }

    #endregion

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        _editAction   = e.NameScope.Find<HyperLinkTextBlock>(DataGridOperationButtonsThemeConstants.EditActionPart);
        _deleteAction = e.NameScope.Find<PopupConfirm>(DataGridOperationButtonsThemeConstants.DeleteActionPart);
        _saveAction   = e.NameScope.Find<HyperLinkTextBlock>(DataGridOperationButtonsThemeConstants.SaveActionPart);
        _cancelAction = e.NameScope.Find<PopupConfirm>(DataGridOperationButtonsThemeConstants.CancelActionPart);
    }

    private void HandleActionClick(RoutedEventArgs e)
    {
        if (ReferenceEquals(e.Source, _editAction))
        {
            BeginEditingRow();
        }
        else if (ReferenceEquals(e.Source, _saveAction))
        {
            EndEditingRow(DataGridEditAction.Commit);
        }
    }

    private void HandlePopupConfirmed(RoutedEventArgs e)
    {
        if (ReferenceEquals(e.Source, _deleteAction))
        {
            DeleteRow();
        }
        else if (ReferenceEquals(e.Source, _cancelAction))
        {
            EndEditingRow(DataGridEditAction.Cancel);
        }
    }

    private async void DeleteRow()
    {
        if (OwningGrid is { } grid && OwningRow is { RowKey.IsValid: true } row)
        {
            try
            {
                await grid.DeleteRowAsync(row.RowKey);
            }
            catch (OperationCanceledException)
            {
                // The row/query generation changed before the user action completed.
            }
        }
    }

    // IsEditing follows the row's whole-row editing state, so the buttons only ask the grid to change it.
    private void BeginEditingRow()
    {
        if (OwningRow != null && OwningGrid != null)
        {
            OwningGrid.BeginWholeRowEdit(OwningRow);
        }
    }

    private void EndEditingRow(DataGridEditAction editAction)
    {
        if (OwningRow != null && OwningGrid != null)
        {
            OwningGrid.EndWholeRowEdit(OwningRow, editAction);
        }
    }
}
