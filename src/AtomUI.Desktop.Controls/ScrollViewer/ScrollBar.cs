using AtomUI.Controls.Commons;
using AtomUI.Theme;
using Avalonia;
using Avalonia.Controls;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// A standalone scroll bar or one axis of a desktop <see cref="ScrollViewer" />.
/// The built-in template forwards lite mode to the <see cref="ScrollBarThumb" />.
/// </summary>
[TokenOwnerTransparent]
// The desktop template has one of each part. The internal indicator uses a separate template with neither.
// ScrollBarTrackStyle paints the background behind the range and both page buttons.
[SemanticPart("track", SelectorClass = "semantic-track", SelectorRoute = "/template/ .semantic-track",
    ContractType = typeof(Border), Cardinality = SemanticPartCardinality.Optional, Since = "6.4.0")]
// ScrollBarThumbStyle targets the draggable thumb in either orientation.
[SemanticPart("thumb", SelectorClass = "semantic-thumb", SelectorRoute = "/template/ .semantic-thumb",
    ContractType = typeof(ScrollBarThumb), Cardinality = SemanticPartCardinality.Optional, Since = "6.4.0")]
public partial class ScrollBar : AbstractScrollBar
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
