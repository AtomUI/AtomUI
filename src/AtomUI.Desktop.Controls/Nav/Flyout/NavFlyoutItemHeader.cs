using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// The header of a <see cref="NavFlyoutItem" />: the icon and the title content of its node. It is a templated part
/// of its own, marked as the header scope, so that the semantic routes that pass the header of a navigation item
/// reach the icon and the content of a flyout item too. The item template forwards the values to it.
/// </summary>
internal sealed class NavFlyoutItemHeader : TemplatedControl
{
    #region 公共属性定义

    public static readonly StyledProperty<object?> HeaderProperty =
        HeaderedContentControl.HeaderProperty.AddOwner<NavFlyoutItemHeader>();

    public static readonly StyledProperty<IDataTemplate?> HeaderTemplateProperty =
        HeaderedContentControl.HeaderTemplateProperty.AddOwner<NavFlyoutItemHeader>();

    public static readonly StyledProperty<PathIcon?> IconProperty =
        AvaloniaProperty.Register<NavFlyoutItemHeader, PathIcon?>(nameof(Icon));

    public object? Header
    {
        get => GetValue(HeaderProperty);
        set => SetValue(HeaderProperty, value);
    }

    public IDataTemplate? HeaderTemplate
    {
        get => GetValue(HeaderTemplateProperty);
        set => SetValue(HeaderTemplateProperty, value);
    }

    public PathIcon? Icon
    {
        get => GetValue(IconProperty);
        set => SetValue(IconProperty, value);
    }

    #endregion
}
