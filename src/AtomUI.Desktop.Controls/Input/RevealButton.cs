using AtomUI.Icons.AntDesign;
using Avalonia.Controls.Primitives;

namespace AtomUI.Desktop.Controls;

internal class RevealButton : ToggleIconButton
{
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        if (CheckedIcon == null)
        {
            SetCurrentValue(CheckedIconProperty, new EyeOutlined());
        }

        if (UncheckedIcon == null)
        {
            SetCurrentValue(UncheckedIconProperty, new EyeInvisibleOutlined());
        }
    }
}