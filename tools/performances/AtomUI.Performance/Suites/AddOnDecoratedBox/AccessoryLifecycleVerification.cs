using AtomUI.Controls;
using AtomUI.Desktop.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Primitives;
using Avalonia.Interactivity;
using Avalonia.VisualTree;
using Window = Avalonia.Controls.Window;

namespace AtomUI.Performance;

internal static partial class Program
{
    private static bool RunAccessoryLifecycleVerification()
    {
        var failures = new List<string>();
        VerifyInputAccessories(new LineEdit(), failures);
        VerifyInputAccessories(new SearchEdit(), failures);
        VerifyInputAccessories(new TextArea(), failures);
        VerifySelectionAccessories(new Select(), failures);
        VerifySelectionAccessories(new TreeSelect(), failures);
        VerifySelectionAccessories(new Cascader(), failures);
        VerifySelectionAccessories(new ComboBox(), failures);
        foreach (var failure in failures)
        {
            Console.Error.WriteLine(failure);
        }

        if (failures.Count != 0)
        {
            return false;
        }

        Console.WriteLine("Accessory lifecycle verification passed.");
        return true;
    }

    private static void VerifySelectionAccessories(Avalonia.Controls.Control control, ICollection<string> failures)
    {
        using var realized = RealizeControl(control);
        var window = realized.Window;
        var root = window.Content;
        Check(false);
        Check(true);
        window.Content = null;
        RefreshLayout(window);
        window.Content = root;
        Check(true);
        Check(false);

        void Check(bool enabled)
        {
            if (control is AbstractSelect select)
            {
                select.IsClearButtonEnabled = enabled;
                RefreshLayout(window);
                var handle = FindVisualByName<SelectHandle>(select, "PART_SelectHandle");
                Expect(handle?.IsClearButtonEnabled == enabled,
                    $"{select.GetType().Name} did not forward the clear setting ({enabled}).", failures);
            }
            else if (control is ComboBox combo)
            {
                combo.IsClearButtonEnabled = enabled;
                RefreshLayout(window);
                var button = FindVisualByName<InputClearIconButton>(combo, "PART_ClearButton");
                Expect(button?.GetVisualParent() is Avalonia.Controls.Panel panel && panel.IsVisible == enabled,
                    $"ComboBox did not update the clear button slot ({enabled}).", failures);
            }
        }
    }

    private static void VerifyInputAccessories(AtomUI.Controls.AbstractTextInput input, ICollection<string> failures)
    {
        var name = input.GetType().Name;
        input.Width = 260;
        input.Text = "abc";
        using var realized = RealizeControl(input);
        var window = realized.Window;
        Expect(FindVisualByName<InputClearIconButton>(input, "PART_ClearButton") == null,
            $"{name} should start without a clear button.", failures);

        input.IsClearButtonEnabled = true;
        RefreshLayout(window);
        var button = FindVisualByName<InputClearIconButton>(input, "PART_ClearButton");
        Expect(button is { IsVisible: true } && ReferenceEquals(button.TemplatedParent, input),
            $"{name} should attach its clear button.", failures);
        button?.RaiseEvent(new RoutedEventArgs(Avalonia.Controls.Button.ClickEvent, button));
        RefreshLayout(window);
        Expect(string.IsNullOrEmpty(input.Text) && button is { IsVisible: false },
            $"{name} should hide the clear button after clearing.", failures);

        input.Text = "abc";
        RefreshLayout(window);
        Expect(button is { IsVisible: true } && ReferenceEquals(button,
            FindVisualByName<InputClearIconButton>(input, "PART_ClearButton")),
            $"{name} should reuse the button after typing.", failures);

        var contentRoot = window.Content;
        window.Content = null;
        RefreshLayout(window);
        Expect(button?.TemplatedParent == null, $"{name} retained the template owner after detach.", failures);
        window.Content = contentRoot;
        RefreshLayout(window);
        var attached = FindVisualByName<InputClearIconButton>(input, "PART_ClearButton");
        Expect(attached != null && ReferenceEquals(attached.TemplatedParent, input),
            $"{name} failed to restore the template owner.", failures);
        attached?.RaiseEvent(new RoutedEventArgs(Avalonia.Controls.Button.ClickEvent, attached));
        RefreshLayout(window);
        Expect(string.IsNullOrEmpty(input.Text), $"{name} lost its click handler on reattach.", failures);
        input.IsClearButtonEnabled = false;
        RefreshLayout(window);
        Expect(attached?.GetVisualParent() == null && attached?.TemplatedParent == null &&
               FindVisualByName<InputClearIconButton>(input, "PART_ClearButton") == null,
            $"{name} should release the disabled clear button.", failures);

        var content = new Avalonia.Controls.TextBlock { Text = "kg" };
        input.InnerRightContent = content;
        RefreshLayout(window);
        var presenter = FindVisualByName<ContentPresenter>(input,
            input is TextArea ? "PART_InnerRightContentPresenter" : "InnerRightContentPresenter");
        Expect(ReferenceEquals(presenter?.Content, content), $"{name} lost its suffix.", failures);
        input.InnerRightContent = null;
        RefreshLayout(window);
        Expect(presenter?.Content == null && content.GetVisualParent() == null,
            $"{name} retained the previous suffix.", failures);

        var feedback = new FormValidateFeedback { ValidateStatus = FormValidateStatus.Error };
        var owner = (IFormItemFeedbackAware)input;
        owner.SetFeedbackControl(feedback);
        RefreshLayout(window);
        var status = FindVisualByName<ContentPresenter>(input, input is TextArea ? "PART_FormFeedBack" : "FormFeedBack");
        Expect(status is { IsVisible: true } && ReferenceEquals(status.Content, feedback),
            $"{name} should show the current feedback.", failures);
        feedback.ValidateStatus = FormValidateStatus.Default;
        RefreshLayout(window);
        Expect(status is { IsVisible: false }, $"{name} should hide reset feedback.", failures);
        owner.SetFeedbackControl(null);
        RefreshLayout(window);
        Expect(status?.GetVisualParent() == null && status?.TemplatedParent == null,
            $"{name} retained the removed feedback presenter.", failures);

        if (input is LineEdit editor)
        {
            VerifyPasswordAccessories(editor, window, failures);
        }
    }

    private static void VerifyPasswordAccessories(LineEdit input, Window window, ICollection<string> failures)
    {
        var name = input.GetType().Name;
        input.Text = "abc";
        input.MaxLength = 10;
        input.IsShowCount = true;
        RefreshLayout(window);
        var count = FindVisualByName<Avalonia.Controls.TextBlock>(input, "TextCountIndicator");
        Expect(count?.Text == "3 / 10", $"{name} should count the entered text.", failures);
        input.IsShowCount = false;
        RefreshLayout(window);
        Expect(count?.GetVisualParent() == null && count?.TemplatedParent == null,
            $"{name} retained the count indicator.", failures);

        input.PasswordChar = '*';
        input.IsRevealButtonEnabled = true;
        RefreshLayout(window);
        var reveal = FindVisualByName<RevealButton>(input, "PART_RevealButton");
        input.RevealPassword = true;
        RefreshLayout(window);
        Expect(reveal?.IsChecked == true, $"{name} did not update the reveal button.", failures);
        reveal?.SetCurrentValue(ToggleButton.IsCheckedProperty, false);
        RefreshLayout(window);
        Expect(!input.RevealPassword, $"{name} did not update the password state.", failures);
        input.IsRevealButtonEnabled = false;
        RefreshLayout(window);
        Expect(reveal?.GetVisualParent() == null && reveal?.TemplatedParent == null,
            $"{name} retained the reveal button.", failures);
    }
}
