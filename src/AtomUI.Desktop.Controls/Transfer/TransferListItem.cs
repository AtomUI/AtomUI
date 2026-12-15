using AtomUI.Theme;
using Avalonia;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// The container of one row in a <see cref="TransferListView" />. The theme shows the checkbox of a checkable row
/// and the remove button of a row that is not checkable.
/// </summary>
[TokenOwnerTransparent]
public partial class TransferListItem : ListViewItem
{
    #region 内部属性定义

    internal static readonly StyledProperty<bool> IsCheckableProperty =
        AvaloniaProperty.Register<TransferListItem, bool>(nameof(IsCheckable));

    internal bool IsCheckable
    {
        get => GetValue(IsCheckableProperty);
        set => SetValue(IsCheckableProperty, value);
    }

    #endregion
}
