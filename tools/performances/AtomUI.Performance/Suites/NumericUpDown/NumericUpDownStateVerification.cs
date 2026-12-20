using AtomUI.Desktop.Controls;
using AtomUI.Icons.AntDesign;
using Avalonia.Controls.Presenters;
using Avalonia.Interactivity;
using Avalonia.VisualTree;

namespace AtomUI.Performance;

internal static partial class Program
{
    private static bool RunNumericUpDownStateVerification()
    {
        var failures = new List<string>();
        VerifyNumericUpDownAccessoryLifecycle(failures);
        VerifyNumericUpDownStringMode(failures);
        VerifyNumericUpDownKeyboardMode(failures);

        if (failures.Count == 0)
        {
            Console.WriteLine("NumericUpDown state verification passed.");
            return true;
        }

        Console.Error.WriteLine("NumericUpDown state verification failed:");
        foreach (var failure in failures)
        {
            Console.Error.WriteLine($"- {failure}");
        }

        return false;
    }

    private static void VerifyNumericUpDownAccessoryLifecycle(ICollection<string> failures)
    {
        var input = new NumericUpDown
        {
            Width = 260,
            Value = 3
        };
        using var realized = RealizeControl(input);

        var clearButton = FindVisualByName<InputClearIconButton>(input, "PART_ClearButton");
        var innerRightPresenter = FindVisualByName<ContentPresenter>(input, "PART_InnerRightContentPresenter");
        Expect(clearButton is { IsVisible: false },
            "The clear part should start hidden.", failures);
        Expect(innerRightPresenter is { IsVisible: false },
            "The empty right presenter should start hidden.", failures);

        input.SetCurrentValue(NumericUpDown.IsClearButtonEnabledProperty, true);
        RefreshLayout(realized.Window);
        Expect(clearButton?.IsEffectivelyVisible == true,
            "Enabling clear with a value should reveal the existing button.", failures);
        Expect(clearButton?.Icon is CloseCircleFilled,
            "NumericUpDown clear button should use the default clear icon when ClearIcon is unset.", failures);

        var customClearIcon = new InfoCircleOutlined();
        input.SetCurrentValue(NumericUpDown.ClearIconProperty, customClearIcon);
        RefreshLayout(realized.Window);
        Expect(ReferenceEquals(clearButton?.Icon, customClearIcon),
            "NumericUpDown clear button should sync a custom ClearIcon.", failures);

        input.SetCurrentValue(NumericUpDown.ClearIconProperty, null);
        RefreshLayout(realized.Window);
        Expect(clearButton?.Icon is CloseCircleFilled,
            "NumericUpDown clear button should restore the default clear icon after ClearIcon is cleared.", failures);

        clearButton?.RaiseEvent(new RoutedEventArgs(Avalonia.Controls.Button.ClickEvent, clearButton));
        RefreshLayout(realized.Window);
        Expect(input.Value == null,
            "NumericUpDown clear button should clear Value.", failures);
        Expect(clearButton?.IsVisible == false && string.IsNullOrEmpty(input.Text),
            "Clearing should hide the button and empty the editor.", failures);

        var rightContent = new Avalonia.Controls.TextBlock { Text = "RMB" };
        input.SetCurrentValue(NumericUpDown.InnerRightContentProperty, rightContent);
        RefreshLayout(realized.Window);
        Expect(innerRightPresenter?.IsEffectivelyVisible == true && ReferenceEquals(innerRightPresenter.Content, rightContent),
            "NumericUpDown inner right presenter should hold InnerRightContent.", failures);

        input.SetCurrentValue(NumericUpDown.InnerRightContentProperty, null);
        RefreshLayout(realized.Window);
        Expect(innerRightPresenter is { IsVisible: false, Content: null } && rightContent.GetVisualParent() is null,
            "Clearing the right content should release its visual and collapse its presenter.", failures);
    }

    private static void VerifyNumericUpDownStringMode(ICollection<string> failures)
    {
        var input = new NumericUpDown
        {
            Width = 260,
            IsStringMode = true,
            StringValue = "0.123456789012345678901234"
        };
        using var _ = RealizeControl(input);

        Expect(input.StringValue == "0.123456789012345678901234",
            "NumericUpDown string mode should preserve the raw StringValue.", failures);

        input.SetCurrentValue(NumericUpDown.StringValueProperty, "1.25");
        Expect(input.Value == 1.25m,
            $"NumericUpDown string mode should sync parseable StringValue to Value, actual '{input.Value}'.", failures);
    }

    private static void VerifyNumericUpDownKeyboardMode(ICollection<string> failures)
    {
        var input = new NumericUpDown
        {
            Width = 260,
            Value = 3,
            IsKeyboardEnabled = false
        };
        using var _ = RealizeControl(input);

        Expect(input.IsKeyboardEnabled == false,
            "NumericUpDown should keep IsKeyboardEnabled=false.", failures);
    }
}
