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
    /// Identifies a standard button. For a custom action, use <see cref="IsDefault" /> for Enter
    /// and <see cref="IsCancel" /> for Escape. These shortcuts are active inside the focused dialog.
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

    // Avalonia registers these shortcuts on the entire input root. Coercion removes those
    // registrations when focus leaves a modeless dialog, without replacing a local value or binding.
    internal void SetShortcutScopeActive(bool active)
    {
        if (_isShortcutScopeActive == active)
        {
            return;
        }

        _isShortcutScopeActive = active;
        if (IsSet(IsDefaultProperty))
        {
            CoerceValue(IsDefaultProperty);
        }
        if (IsSet(IsCancelProperty))
        {
            CoerceValue(IsCancelProperty);
        }
    }

    internal void InvokeShortcut()
    {
        OnClick();
    }

    #endregion

    private bool _isShortcutScopeActive = true;

    static DialogButton()
    {
        IsDefaultProperty.OverrideMetadata<DialogButton>(new StyledPropertyMetadata<bool>(coerce: CoerceShortcut));
        IsCancelProperty.OverrideMetadata<DialogButton>(new StyledPropertyMetadata<bool>(coerce: CoerceShortcut));
    }

    private static bool CoerceShortcut(AvaloniaObject sender, bool value) =>
        value && ((DialogButton)sender)._isShortcutScopeActive;

    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(Button);
}
