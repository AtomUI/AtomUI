using Avalonia;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// A dialog action styled as a regular <see cref="Button" />. Its role controls grouping and closing.
/// </summary>
public class DialogButton : Button
{
    #region 公共属性定义

    /// <summary>
    /// Identifies the <see cref="StandardButtonType" /> property.
    /// </summary>
    public static readonly StyledProperty<DialogStandardButton?> StandardButtonTypeProperty =
        AvaloniaProperty.Register<DialogButton, DialogStandardButton?>(nameof(StandardButtonType));

    /// <summary>
    /// Identifies the <see cref="Role" /> property.
    /// </summary>
    public static readonly StyledProperty<DialogButtonRole> RoleProperty =
        AvaloniaProperty.Register<DialogButton, DialogButtonRole>(nameof(Role), DialogButtonRole.CustomRole);

    /// <summary>
    /// Button identity used to resolve Enter and Escape. A custom action defaults to no identity.
    /// </summary>
    public DialogStandardButton? StandardButtonType
    {
        get => GetValue(StandardButtonTypeProperty);
        set => SetValue(StandardButtonTypeProperty, value);
    }

    /// <summary>
    /// Determines the footer group and click action. Changes take effect while the dialog is open.
    /// The default <see cref="DialogButtonRole.CustomRole" /> requests no close.
    /// </summary>
    public DialogButtonRole Role
    {
        get => GetValue(RoleProperty);
        set => SetValue(RoleProperty, value);
    }

    #endregion

    #region 内部协作 API

    internal void InvokeShortcut()
    {
        OnClick();
    }

    #endregion

    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(Button);
}
