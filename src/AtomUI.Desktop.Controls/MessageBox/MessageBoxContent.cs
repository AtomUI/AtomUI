using Avalonia;
using Avalonia.Controls;

namespace AtomUI.Desktop.Controls;

internal sealed class MessageBoxContent : ContentControl
{
    #region 公共属性定义

    public static readonly StyledProperty<PathIcon?> StyleIconProperty =
        AvaloniaProperty.Register<MessageBoxContent, PathIcon?>(nameof(StyleIcon));

    public static readonly StyledProperty<MessageBoxKind> TypeProperty =
        MessageBox.TypeProperty.AddOwner<MessageBoxContent>();

    public PathIcon? StyleIcon
    {
        get => GetValue(StyleIconProperty);
        set => SetValue(StyleIconProperty, value);
    }

    public MessageBoxKind Type
    {
        get => GetValue(TypeProperty);
        set => SetValue(TypeProperty, value);
    }

    #endregion
}
