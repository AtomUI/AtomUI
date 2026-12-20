using System.Windows.Input;
using AtomUI.Controls.Commons;
using AtomUI.Icons.AntDesign;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using D = AtomUI.Desktop.Controls;

namespace AtomUI.ResourceLifecycle.Tests;

internal static partial class Cases
{
    private sealed class ApprovalCommand : ICommand
    {
        internal int Queries { get; private set; }
        private bool _allowed = true;

        public event EventHandler? CanExecuteChanged;

        public bool CanExecute(object? parameter)
        {
            Queries++;
            return _allowed;
        }

        public void Execute(object? parameter) => throw new InvalidOperationException("Unexpected command invocation");

        internal void Publish(bool value)
        {
            _allowed = value;
            CanExecuteChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    private static IEnumerable<Scenario> CommandPaths()
    {
        yield return CommandDemo(() => new SimpleButton { Content = "Continue" });
        yield return CommandDemo(() => new D.Button { Content = "Save" });
        yield return CommandDemo(() => new D.CheckBox { Content = "Remember", IsThreeState = true });
        yield return CommandDemo(() => new D.CheckableTag { Content = "Offline", Icon = new CheckOutlined() });
        yield return CommandDemo(() => new D.OptionButton { Content = "Local", Icon = new HomeOutlined() });
        yield return CommandDemo(() => new D.RadioButton { Content = "Default", GroupName = "lifecycle" });
        yield return CommandDemo(() => new D.HyperLinkButton { Content = "Help" });
        yield return CommandDemo(() => new D.IconButton { Icon = new SearchOutlined() });
        yield return CommandDemo(() => new D.CardActionButton { Icon = new CheckOutlined() });
        yield return CommandDemo(() => new D.CarouselNavButton { Icon = new RightOutlined() });
        yield return CommandDemo(() => new D.TransferRemoveItemButton { Icon = new CloseOutlined() });
        yield return CommandDemo(() => new D.BreadcrumbItem { Content = "Home", Icon = new HomeOutlined() });
        yield return CommandDemo(() => new D.DialogButton { StandardButtonType = D.DialogStandardButton.Ok });
        yield return CommandDemo(() => new D.ResetButton { Content = "Reset" });
        yield return CommandDemo(() => new D.SubmitButton { Content = "Submit", IsWatchValidateResult = false });
    }

    private static Scenario CommandDemo<T>(Func<T> create) where T : Button =>
        new(typeof(T), "command-replace-detach-reuse", async (host, row) =>
        {
            var original = new ApprovalCommand();
            var next = new ApprovalCommand();
            row.Keep(original);
            row.Keep(next);
            var button = create();
            button.Command = original;
            await Mount(host, button);
            if (button is ToggleButton toggle)
            {
                toggle.IsChecked = true;
            }
            original.Publish(false);
            row.Check(!button.IsEffectivelyEnabled && original.Queries > 0, "original command never disabled button");
            button.Command = next;
            var queries = original.Queries;
            original.Publish(true);
            original.Publish(false);
            row.Check(queries == original.Queries && button.IsEffectivelyEnabled, "replaced command still active");
            next.Publish(false);
            row.Check(!button.IsEffectivelyEnabled, "new command ignored");
            row.Tree(button);
            host.Samples.Children.Remove(button);
            await Program.Frame(host);
            var detached = next.Queries;
            next.Publish(true);
            row.Check(detached == next.Queries, "detached button queried publisher");
            await Mount(host, button);
            row.Check(button.IsEffectivelyEnabled, "button did not read current command on reattach");
            var attached = next.Queries;
            next.Publish(false);
            row.Check(!button.IsEffectivelyEnabled && next.Queries == attached + 1, "unexpected reattach callback count");
            host.Samples.Children.Remove(button);
            var fresh = create();
            fresh.Command = next;
            await Mount(host, fresh);
            var reused = next.Queries;
            next.Publish(true);
            row.Check(fresh.IsEffectivelyEnabled && next.Queries == reused + 1, "publisher still reaches old consumer");
            row.Tree(fresh);
        });
}
