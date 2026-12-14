using Avalonia;
using Avalonia.Controls;

namespace AtomUI.Desktop.Controls;

internal sealed class MessageBoxContent : ContentControl
{
    #region 公共属性定义

    public static readonly StyledProperty<PathIcon?> StyleIconProperty =
        AvaloniaProperty.Register<MessageBoxContent, PathIcon?>(nameof(StyleIcon));

    public static readonly StyledProperty<MessageBoxKind> KindProperty =
        MessageBox.KindProperty.AddOwner<MessageBoxContent>();

    public PathIcon? StyleIcon
    {
        get => GetValue(StyleIconProperty);
        set => SetValue(StyleIconProperty, value);
    }

    public MessageBoxKind Kind
    {
        get => GetValue(KindProperty);
        set => SetValue(KindProperty, value);
    }

    #endregion
}
