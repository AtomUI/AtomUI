using AtomUI.Theme;
using AtomUI.Controls.Commons;
using Avalonia;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// A scroll bar of the desktop <see cref="ScrollViewer" />. It carries the lite mode of that scroll viewer and
/// forwards it to its <see cref="ScrollBarThumb" />, which draws a thinner thumb in lite mode.
/// </summary>
[TokenOwnerTransparent]
public class ScrollBar : AbstractScrollBar
{
    #region 公共属性定义
    /// <summary>
    /// Identifies the <see cref="IsLiteMode" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsLiteModeProperty =
        ScrollViewer.IsLiteModeProperty.AddOwner<ScrollBar>();

    /// <summary>
    /// Selects the lite mode of this scroll bar and, through the theme, of its thumb, which is thinner in lite mode.
    /// A viewer forwards its own <c>IsLiteMode</c> to both bars. The default is <see langword="false" />.
    /// </summary>
    public bool IsLiteMode
    {
        get => GetValue(IsLiteModeProperty);
        set => SetValue(IsLiteModeProperty, value);
    }

    #endregion
}
