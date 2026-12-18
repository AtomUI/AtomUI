using System.ComponentModel;
using AtomUI.Generated.AtomUIDesktopControls;
using Avalonia.Controls.Presenters;
using Avalonia.Styling;

namespace AtomUI.Theme.Styling;

/// <summary>
/// Styles both image presenters and keeps nested SVG and content styles scoped to the matching Empty.
/// </summary>
public sealed partial class EmptyImageStyle : Style, ISupportInitialize
{
    private static readonly string SvgFilter = Selectors.Nesting(null).Is<Avalonia.Svg.Svg>().ToString();
    private static readonly string ContentFilter = Selectors.Nesting(null).Is<ContentPresenter>().ToString();

    void ISupportInitialize.BeginInit()
    {
    }

    void ISupportInitialize.EndInit()
    {
        // In Avalonia 12.2 a terminal :is() reports an unconditional type match even when the
        // preceding nesting selector has an activator. Repeating the image marker keeps that
        // activator live. Only amend the two direct filters, leaving descendant selectors intact.
        foreach (var child in Children)
        {
            if (child is Style { Selector: { } selector } style)
            {
                var filter = selector.ToString();
                if (filter == SvgFilter || filter == ContentFilter)
                {
                    style.Selector = selector.Class(EmptySemanticParts.ImageClass);
                }
            }
        }
    }
}
