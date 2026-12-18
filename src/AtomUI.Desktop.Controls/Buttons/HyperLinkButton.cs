using AtomUI.Controls.Commons;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Templates;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// A link that opens its address after a click and displays a replaceable loading indicator.
/// </summary>
[PseudoClasses(":custom-loading-icon")]
public class HyperLinkButton : AbstractHyperLinkButton
{
    #region 公共属性定义

    /// <summary>
    /// Identifies the <see cref="LoadingIcon" /> property.
    /// </summary>
    public static readonly StyledProperty<PathIcon?> LoadingIconProperty =
        Button.LoadingIconProperty.AddOwner<HyperLinkButton>();

    /// <summary>
    /// Gets or sets the icon used while loading. A non-null icon takes precedence over
    /// <see cref="LoadingIndicatorTemplate" />. Use the template to share a style across buttons.
    /// </summary>
    public PathIcon? LoadingIcon
    {
        get => GetValue(LoadingIconProperty);
        set => SetValue(LoadingIconProperty, value);
    }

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

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == LoadingIconProperty)
        {
            PseudoClasses.Set(":custom-loading-icon", LoadingIcon is not null);
        }
    }
}
