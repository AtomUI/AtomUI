using AtomUI.Theme;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Primitives;
using Avalonia.Input;

namespace AtomUI.Desktop.Controls;

internal class ComboBoxTextBox : Avalonia.Controls.TextBox
{
    private TextPresenter? _presenter;

    internal bool IsComposing => !string.IsNullOrEmpty(_presenter?.PreeditText);

    protected override void OnKeyDown(KeyEventArgs e)
    {
        // A single-line TextBox can consume the first arrow to collapse its selection. Let the
        // original key bubble to the open ComboBox before any caret movement in that case.
        if (!IsComposing && e.KeyModifiers == KeyModifiers.None && e.Key is Key.Down or Key.Up &&
            TemplatedParent is ComboBox { IsDropDownOpen: true })
        {
            return;
        }
        base.OnKeyDown(e);
    }

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        DetachPresenter();
        base.OnApplyTemplate(e);
        _presenter = e.NameScope.Find<TextPresenter>("PART_TextPresenter");
        if (_presenter is not null)
        {
            _presenter.PropertyChanged += HandlePresenterPropertyChanged;
            ThemeCompositionProtection.Track(this, !string.IsNullOrEmpty(_presenter.PreeditText));
        }
    }

    protected override void OnTemplateChanged(AvaloniaPropertyChangedEventArgs change)
    {
        DetachPresenter();
        base.OnTemplateChanged(change);
    }

    private void DetachPresenter()
    {
        if (_presenter is not null)
        {
            _presenter.PropertyChanged -= HandlePresenterPropertyChanged;
            _presenter = null;
            ThemeCompositionProtection.Track(this, false);
        }
    }

    private void HandlePresenterPropertyChanged(object? sender, AvaloniaPropertyChangedEventArgs change)
    {
        if (change.Property == TextPresenter.PreeditTextProperty)
        {
            ThemeCompositionProtection.Track(this, !string.IsNullOrEmpty(change.GetNewValue<string?>()));
        }
    }
}
