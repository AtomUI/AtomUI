using System.Reflection;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Primitives;
using Avalonia.VisualTree;

namespace AtomUI.Performance;

using AtomComboBox = AtomUI.Desktop.Controls.ComboBox;
using PopupHostMode = AtomUI.Desktop.Controls.PopupHostMode;

internal static partial class Program
{
    private static bool RunComboBoxStateVerification()
    {
        var failures = new List<string>();
        VerifyClosedComboBoxCost(failures);
        VerifyComboBoxAccessoryLifecycle(failures);
        VerifyComboBoxPopupLifecycle(failures);

        if (failures.Count == 0)
        {
            Console.WriteLine("ComboBox state verification passed.");
            return true;
        }

        Console.Error.WriteLine("ComboBox state verification failed:");
        foreach (var failure in failures)
        {
            Console.Error.WriteLine($"- {failure}");
        }
        return false;
    }

    private static void VerifyClosedComboBoxCost(ICollection<string> failures)
    {
        var comboBox = CreateComboBoxWithItems(4);
        using var realized = RealizeControl(comboBox);

        Expect(FindVisualByName<Popup>(comboBox, "PART_Popup") != null,
            "Closed ComboBox should keep the lightweight Popup shell.",
            failures);
        Expect(GetPopupFrame(comboBox) is { } frame && !frame.IsAttachedToVisualTree(),
            "A closed ComboBox should keep its template frame outside the live popup tree.", failures);
        Expect(FindVisualByName<ItemsPresenter>(comboBox, "PART_ItemsPresenter") == null,
            "The dropdown presenter must not enter the closed control's visual tree.", failures);
        Expect(FindVisualByTypeName(comboBox, "ComboBoxHandle") != null,
            "Closed ComboBox should show its handle.", failures);
    }

    private static void VerifyComboBoxAccessoryLifecycle(ICollection<string> failures)
    {
        var comboBox = CreateComboBoxWithItems(4);
        using var realized = RealizeControl(comboBox);
        var presenter = FindVisualByName<ContentPresenter>(comboBox, "PART_InnerRightContentPresenter");
        Expect(presenter is { Content: null }, "The right add-on slot should start empty.", failures);
        comboBox.SetCurrentValue(AtomComboBox.InnerRightContentProperty, "ms");
        RefreshLayout(realized.Window);
        Expect(presenter is { Content: "ms", IsEffectivelyVisible: true },
            "The right add-on slot should show the supplied unit.", failures);
        comboBox.SetCurrentValue(AtomComboBox.InnerRightContentProperty, null);
        RefreshLayout(realized.Window);
        Expect(presenter is { Content: null } && FindVisualByTypeName(comboBox, "ComboBoxHandle") != null,
            "Clearing the add-on should release its content and preserve the handle.", failures);
    }

    private static void VerifyComboBoxPopupLifecycle(ICollection<string> failures)
    {
        var comboBox = CreateComboBoxWithItems(4);
        comboBox.IsMotionEnabled = false;
        Border? frame;
        ItemsPresenter? presenter;
        using (var realized = RealizeControl(CreateOverlayScope(comboBox)))
        {
            var popup = FindVisualByName<Popup>(comboBox, "PART_Popup");
            frame = GetPopupFrame(comboBox);
            foreach (var overlay in new[] { false, true })
            {
                comboBox.PopupHostMode = overlay ? PopupHostMode.Overlay : PopupHostMode.Native;
                RefreshLayout(realized.Window);
                Expect(popup?.ShouldUseOverlayLayer == overlay, "Popup host selection must follow the control.", failures);
            }
            comboBox.IsDropDownOpen = true;
            RefreshLayout(realized.Window);
            presenter = frame is null ? null : FindVisualByName<ItemsPresenter>(frame, "PART_ItemsPresenter");
            Expect(popup is { IsOpen: true } && presenter is not null && presenter.IsAttachedToVisualTree(),
                "Opening the dropdown should attach its items presenter.", failures);
            comboBox.IsDropDownOpen = false;
            RefreshLayout(realized.Window);
            Expect(popup is { IsOpen: false } && frame is not null && !frame.IsAttachedToVisualTree(),
                "Closing the dropdown should detach the popup content.", failures);
            comboBox.IsDropDownOpen = true;
            RefreshLayout(realized.Window);
            Expect(ReferenceEquals(frame, GetPopupFrame(comboBox)) && frame is not null &&
                   ReferenceEquals(presenter, FindVisualByName<ItemsPresenter>(frame, "PART_ItemsPresenter")),
                "Reopening should reuse the same frame and presenter.", failures);
        }
        Expect(frame is not null && !frame.IsAttachedToVisualTree() &&
               presenter is not null && !presenter.IsAttachedToVisualTree(),
            "Detaching the control should release the entire popup tree.", failures);
    }

    private static void InvokePrivateMethod(object target, string declaringTypeName, string methodName)
    {
        var type = target.GetType();
        while (type is not null)
        {
            if (type.FullName == declaringTypeName)
            {
                type.GetMethod(methodName, BindingFlags.Instance | BindingFlags.NonPublic)?.Invoke(target, null);
                return;
            }

            type = type.BaseType;
        }
    }
}
