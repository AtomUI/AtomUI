using AtomUI.Desktop.Controls;
using AtomUI.Desktop.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Window = AtomUI.Desktop.Controls.Window;

namespace AtomUI.Performance;

internal static partial class Program
{
    private static bool RunMentionsStateVerification()
    {
        var failures = new List<string>();
        var enumerations = 0;
        IEnumerable<IMentionOption> ReadOptions()
        {
            enumerations++;
            foreach (var option in CreateMentionOptions())
            {
                yield return option;
            }
        }

        var mentions = new Mentions { Width = 300, OptionsSource = ReadOptions() };
        var opened = 0;
        var closed = 0;
        mentions.DropDownOpened += (_, _) => opened++;
        mentions.DropDownClosed += (_, _) => closed++;
        var window = new Window { Width = 500, Height = 450, Content = mentions };
        try
        {
            window.Show();
            Dispatcher.UIThread.RunJobs();
            window.UpdateLayout();
            var input = mentions.GetVisualDescendants().OfType<TextArea>().Single();
            var popup = mentions.GetVisualDescendants().OfType<Popup>().Single();
            var content = popup.Child ?? throw new InvalidOperationException("Missing Mentions popup content.");
            var list = content.GetVisualDescendants().OfType<CandidateList>().Single();
            var spin = content.GetVisualDescendants().OfType<Spin>().Single();
            Expect(!popup.IsOpen && enumerations == 0 && list.ItemsSource == null,
                "Closed Mentions must defer enumeration until the first query.", failures);

            input.Focus();
            input.RaiseEvent(new TextInputEventArgs { RoutedEvent = InputElement.TextInputEvent, Text = "@a" });
            Dispatcher.UIThread.RunJobs();
            Expect(popup.IsOpen && list.ItemCount > 0 && enumerations == 1 && list.IsVisible && !spin.IsVisible,
                "Typing a prefix must open and populate the template list once.", failures);
            mentions.IsDropDownOpen = false;
            Dispatcher.UIThread.RunJobs();
            Expect(opened == 1 && closed == 1 && !popup.IsOpen, "Opening and closing must each notify once.", failures);

            var request = new TaskCompletionSource<IReadOnlyList<IMentionOption>>();
            mentions.Populating += (_, args) => args.SetOptions(request.Task);
            mentions.IsDropDownOpen = true;
            Dispatcher.UIThread.RunJobs();
            Expect(mentions.IsLoading && spin.IsVisible && !list.IsVisible,
                "A pending query must show the loading indicator in place of the list.", failures);
            // The loader can resume on a worker before it posts the result back to the UI thread.
            var completion = new DispatcherFrame();
            mentions.OptionsLoaded += (_, _) => completion.Continue = false;
            request.SetResult(CreateMentionOptions());
            if (completion.Continue)
            {
                using var timeout = DispatcherTimer.RunOnce(() => completion.Continue = false, TimeSpan.FromSeconds(5));
                Dispatcher.UIThread.PushFrame(completion);
            }
            Dispatcher.UIThread.RunJobs();
            Expect(!mentions.IsLoading && !spin.IsVisible && list.IsVisible && list.ItemCount > 0,
                "Completing the query must restore candidates.", failures);

            mentions.QueryDelay = TimeSpan.FromSeconds(1);
            window.Content = null;
            Dispatcher.UIThread.RunJobs();
            Expect(!popup.IsOpen && !mentions.IsDropDownOpen && !mentions.IsLoading && list.ItemsSource == null,
                "Detach must cancel work, close the popup and release the view.", failures);
        }
        finally
        {
            window.Close();
            Dispatcher.UIThread.RunJobs();
        }

        foreach (var failure in failures)
        {
            Console.Error.WriteLine(failure);
        }
        Console.WriteLine($"Mentions state verification failures: {failures.Count}");
        return failures.Count == 0;
    }
}
