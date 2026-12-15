using AtomUI.Controls;
using Avalonia.Controls;
using Avalonia.Data.Converters;

namespace AtomUI.Desktop.Controls;

internal class ItemDeleteButton : IconButton
{
    public static readonly FuncValueConverter<IIconTemplate?, PathIcon?> BuildIcon =
        new(template => template?.Build());

    protected override Type StyleKeyOverride => typeof(IconButton);
}