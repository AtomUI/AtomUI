using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace AtomUI.Controls.Commons;

internal sealed class RateCharacter : Control
{
    private readonly FormattedText _text;

    public RateCharacter(string text, Typeface typeface, double size, IBrush brush)
    {
        _text = new FormattedText(text, CultureInfo.CurrentUICulture, FlowDirection.LeftToRight, typeface, size, brush);
    }

    public override void Render(DrawingContext context)
    {
        using var state = context.PushTextOptions(new TextOptions { TextRenderingMode = TextRenderingMode.Antialias });
        var x = (Bounds.Width - _text.Width) / 2;
        var y = (Bounds.Height - _text.Height) / 2 + 1;
        context.DrawText(_text, new Point(x, y));
    }
}
