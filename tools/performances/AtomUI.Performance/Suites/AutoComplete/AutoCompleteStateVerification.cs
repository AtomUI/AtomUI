using System.Reflection;
using AtomUI.Desktop.Controls;
using AtomUI.Desktop.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Threading;
using Avalonia.VisualTree;
using TextBox = Avalonia.Controls.TextBox;
using Window = AtomUI.Desktop.Controls.Window;

namespace AtomUI.Performance;

internal static partial class Program
{
    private static bool RunAutoCompleteStateVerification()
    {
        var failures = new List<string>();
        VerifyAutoComplete(new AutoComplete(), failures);
        VerifyAutoComplete(new AutoCompleteSearchEdit(), failures);
        VerifyAutoComplete(new AutoCompleteTextArea(), failures);
        foreach (var failure in failures)
        {
            Console.Error.WriteLine(failure);
        }
        Console.WriteLine($"AutoComplete state verification failures: {failures.Count}");
        return failures.Count == 0;
    }

    private static void VerifyAutoComplete(AbstractAutoComplete control, ICollection<string> failures)
    {
        var enumerations = 0;
        IEnumerable<IAutoCompleteOption> ReadOptions()
        {
            enumerations++;
            foreach (var option in CreateAutoCompleteOptions())
            {
                yield return option;
            }
        }

        var label = control.GetType().Name;
        control.Width = 260;
        control.OptionsSource = ReadOptions();
        var opened = 0;
        var closed = 0;
        control.DropDownOpened += (_, _) => opened++;
        var closeFrame = new DispatcherFrame();
        control.DropDownClosed += (_, _) =>
        {
            closed++;
            closeFrame.Continue = false;
        };
        var window = new Window { Width = 500, Height = 450, Content = control };
        try
        {
            window.Show();
            Dispatcher.UIThread.RunJobs();
            window.UpdateLayout();
            var input = control.GetVisualDescendants().OfType<TextBox>().First();
            var popup = control.GetVisualDescendants().OfType<Popup>().Single();
            var content = popup.Child ?? throw new InvalidOperationException($"Missing {label} popup content.");
            var list = content.GetVisualDescendants().OfType<CandidateList>().Single();
            Expect(!popup.IsOpen && enumerations == 0 && list.ItemsSource == null && list.ContainerFromIndex(0) == null,
                $"{label} should defer enumeration and row creation until queried.", failures);

            input.Focus();
            input.RaiseEvent(new TextInputEventArgs { RoutedEvent = InputElement.TextInputEvent, Text = "a" });
            Dispatcher.UIThread.RunJobs();
            window.UpdateLayout();
            Expect(popup.IsOpen && opened == 1 && enumerations == 1 && list.ItemCount == 2,
                $"{label} should open with Apple and Apricot after a single source enumeration.", failures);

            control.IsDropDownOpen = false;
            if (closed == 0)
            {
                // A closing popup needs animation ticks before it can release its overlay.
                using var timeout = DispatcherTimer.RunOnce(() => closeFrame.Continue = false, TimeSpan.FromSeconds(5));
                Dispatcher.UIThread.PushFrame(closeFrame);
            }
            Expect(closed == 1 && !popup.IsOpen,
                $"{label} expected a completed close, got {closed} notifications and IsOpen={popup.IsOpen}.", failures);
            control.IsDropDownOpen = true;
            Dispatcher.UIThread.RunJobs();
            Expect(popup.IsOpen && opened == 2 && closed == 1 && enumerations == 1 &&
                   ReferenceEquals(popup.Child, content) &&
                   ReferenceEquals(content.GetVisualDescendants().OfType<CandidateList>().Single(), list),
                $"{label} should reuse the list and source on reopen.", failures);

            window.Content = null;
            Dispatcher.UIThread.RunJobs();
            Expect(!popup.IsOpen && !control.IsDropDownOpen && !control.IsLoading &&
                   !list.IsAttachedToVisualTree() && list.ItemsSource == null,
                $"{label} should close, stop loading and release the candidate view on detach.", failures);
        }
        finally
        {
            window.Close();
            Dispatcher.UIThread.RunJobs();
        }
    }

    // Other suites in the shared Program use these helpers for their private test hooks.
    private static object? GetPrivateField(object target, string declaringTypeName, string fieldName)
    {
        var type = target.GetType();
        while (type is not null)
        {
            if (type.FullName == declaringTypeName)
            {
                return type.GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic)?.GetValue(target);
            }

            type = type.BaseType;
        }

        return null;
    }

    private static void SetPrivateField(object target, string declaringTypeName, string fieldName, object? value)
    {
        var type = target.GetType();
        while (type is not null)
        {
            if (type.FullName == declaringTypeName)
            {
                type.GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic)?.SetValue(target, value);
                return;
            }

            type = type.BaseType;
        }
    }

    private static void InvokePrivateMethod(object target,
                                            string declaringTypeName,
                                            string methodName,
                                            params object?[] args)
    {
        var type = target.GetType();
        while (type is not null)
        {
            if (type.FullName == declaringTypeName)
            {
                type.GetMethod(methodName, BindingFlags.Instance | BindingFlags.NonPublic)?.Invoke(target, args);
                return;
            }

            type = type.BaseType;
        }
    }
}
