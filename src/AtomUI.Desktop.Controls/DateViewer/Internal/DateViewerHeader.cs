using Avalonia;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls.Internal.DateViewer;

internal sealed class DateViewerHeader : TemplatedControl
{
    #region 公共属性定义
    public static readonly StyledProperty<DateViewerHeaderContext?> ContextProperty =
        AvaloniaProperty.Register<DateViewerHeader, DateViewerHeaderContext?>(nameof(Context));
    public static readonly StyledProperty<IDataTemplate?> HeaderTemplateProperty =
        AtomUI.Desktop.Controls.DateViewer.HeaderTemplateProperty.AddOwner<DateViewerHeader>();

    public DateViewerHeaderContext? Context { get => GetValue(ContextProperty); set => SetValue(ContextProperty, value); }
    public IDataTemplate? HeaderTemplate { get => GetValue(HeaderTemplateProperty); set => SetValue(HeaderTemplateProperty, value); }

    #endregion

    #region 内部属性定义
    /// <summary>
    /// The weight of the period title, set by the owning viewer's theme from its Token.
    /// </summary>
    internal static readonly StyledProperty<FontWeight> TitleFontWeightProperty =
        AvaloniaProperty.Register<DateViewerHeader, FontWeight>(nameof(TitleFontWeight), FontWeight.Bold);

    internal FontWeight TitleFontWeight
    {
        get => GetValue(TitleFontWeightProperty);
        set => SetValue(TitleFontWeightProperty, value);
    }
    #endregion
}
