using AtomUI.Controls.Commons;
using Avalonia;
using Avalonia.Controls.Templates;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// A link that opens its address after a click and displays a replaceable loading indicator.
/// </summary>
public class HyperLinkButton : AbstractHyperLinkButton
{
    #region 公共属性定义

    /// <summary>
    /// Identifies the <see cref="LoadingIndicatorTemplate" /> property.
    /// </summary>
    public static readonly StyledProperty<IDataTemplate?> LoadingIndicatorTemplateProperty =
        Button.LoadingIndicatorTemplateProperty.AddOwner<HyperLinkButton>();

    /// <summary>
    /// Template for the icon shown while loading. The default theme supplies a spinning icon.
    /// Set this to null to leave the loading slot empty.
    /// </summary>
    public IDataTemplate? LoadingIndicatorTemplate
    {
        get => GetValue(LoadingIndicatorTemplateProperty);
        set => SetValue(LoadingIndicatorTemplateProperty, value);
    }

    #endregion
}
