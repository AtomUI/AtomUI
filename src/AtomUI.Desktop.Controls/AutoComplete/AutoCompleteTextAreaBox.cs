using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Primitives;
using Avalonia.Input;

namespace AtomUI.Desktop.Controls;

internal class AutoCompleteTextAreaBox : TextArea
{
    #region 公共属性定义

    public static readonly StyledProperty<bool> IsDropDownOpenProperty =
        AbstractAutoComplete.IsDropDownOpenProperty.AddOwner<AutoCompleteTextAreaBox>();

    public bool IsDropDownOpen
    {
        get => GetValue(IsDropDownOpenProperty);
        set => SetValue(IsDropDownOpenProperty, value);
    }

    #endregion

    #region 内部协作 API

    internal Rect? GetCaretBounds(Control owner)
    {
        if (_textPresenter is not { } presenter)
        {
            return null;
        }
        var bounds = presenter.TextLayout.HitTestTextPosition(CaretIndex);
        return presenter.TranslatePoint(bounds.Position, owner) is { } point ? new Rect(point, bounds.Size) : null;
    }

    #endregion

    private TextPresenter? _textPresenter;

    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        base.OnPointerPressed(e);
        e.Handled = false;
    }

    protected override void OnPointerReleased(PointerReleasedEventArgs e)
    {
        base.OnPointerReleased(e);
        e.Handled = false;
    }

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        _textPresenter = e.NameScope.Find<TextPresenter>("PART_TextPresenter");
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        if (IsDropDownOpen && !IsComposing && e.Key is Key.Up or Key.Down or Key.Return)
        {
            return;
        }
        base.OnKeyDown(e);
    }
}
