using AtomUI.Controls.Commons;
using AtomUI.Generated.AtomUIDesktopControls;
using Avalonia;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// The checkable tag of the desktop control set. It adds no behavior to <see cref="AbstractCheckableTag" />;
/// it is the type the tag theme targets and the container that the items part of a
/// <see cref="CheckableTagGroup" /> creates for each entry of its options.
/// </summary>
public class CheckableTag : AbstractCheckableTag
{
    #region 内部属性定义

    // The theme publishes the fill and the text of the current state here and projects the fill onto Background: the
    // text keeps the theme pair, and only a Background the application supplies gets a fitted label.
    internal static readonly StyledProperty<IBrush?> ThemeBackgroundProperty =
        AvaloniaProperty.Register<CheckableTag, IBrush?>(nameof(ThemeBackground));

    internal static readonly StyledProperty<IBrush?> ThemeLabelProperty =
        AvaloniaProperty.Register<CheckableTag, IBrush?>(nameof(ThemeLabel));

    internal IBrush? ThemeBackground
    {
        get => GetValue(ThemeBackgroundProperty);
        set => SetValue(ThemeBackgroundProperty, value);
    }

    internal IBrush? ThemeLabel
    {
        get => GetValue(ThemeLabelProperty);
        set => SetValue(ThemeLabelProperty, value);
    }

    #endregion

    internal static CheckableTag CreateGroupItem()
    {
        var tag = new CheckableTag();
        tag.PseudoClasses.Add(":group-item");
        tag.Classes.Add(CheckableTagGroupSemanticParts.ItemClass);
        return tag;
    }
}
