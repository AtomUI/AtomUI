using System.Runtime.CompilerServices;
using AtomUI.Controls.Commons;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using D = AtomUI.Desktop.Controls;

namespace AtomUI.ResourceLifecycle.Tests;

internal static partial class Cases
{
    // Change state with the control attached. A fresh peer then takes its place before the owner closes.
    private static string ChangeState(Control control, bool next, Observation row)
    {
        var text = next ? "Updated" : "Initial";
        switch (control)
        {
            case AtomUI.Controls.Icon icon:
                icon.FillBrush = next ? Avalonia.Media.Brushes.SteelBlue : Avalonia.Media.Brushes.Purple;
                icon.LoadingAnimation = next ? AtomUI.Controls.IconAnimation.Pulse : AtomUI.Controls.IconAnimation.Spin;
                row.Check(icon.IsLoaded && icon.Bounds.Width > 0 && icon.Bounds.Height > 0, "glyph not arranged");
                return "icon-spin-pulse";
            case Avalonia.Controls.TextBox input:
                input.Text = text;
                input.SelectAll();
                row.Check(input.Text == text, "edit");
                return "text-selection";
            case D.OtpLineEdit code:
                code.Text = next ? "654321" : "123456";
                row.Check(code.Text?.Length == 6, "otp length");
                return "code";
            case NumericUpDown number:
                number.Value = next ? 35 : 10;
                row.Check(number.Value == (next ? 35 : 10), "numeric value");
                return "number";
            case ToggleButton toggle:
                toggle.IsChecked = next;
                row.Check(toggle.IsChecked == next, "checked");
                return "toggle";
            case D.Calendar calendar:
                var date = new DateTime(2024, 2, 28).AddDays(next ? 2 : 0);
                calendar.Value = date;
                row.Check(calendar.Value.Date == date, "month boundary");
                return "date";
            case D.AbstractPagination page:
                page.Total = 110;
                page.PageSize = next ? 20 : 10;
                page.CurrentPage = next ? 3 : 1;
                row.Check(page.CurrentPage == (next ? 3 : 1), "page");
                return "page-size";
            case AbstractProgressBar bar:
                bar.Value = next ? bar.Maximum : bar.Minimum;
                row.Check(bar.GetBaseValue(RangeBase.ValueProperty).GetValueOrDefault() == (next ? bar.Maximum : bar.Minimum), "progress target");
                return "progress";
            case AbstractCountBadge badge:
                badge.Count = next ? 120 : 8;
                row.Check(badge.Count == (next ? 120 : 8), "badge");
                return "overflow";
            case AbstractRate rating:
                rating.Value = next ? 4 : 2;
                row.Check(rating.Value == (next ? 4 : 2), "rating");
                return "rating";
            case AbstractTag tag:
                tag.Text = text;
                tag.IsClosable = next;
                row.Check(tag.Text == text && tag.IsClosable == next, "tag");
                return "tag";
            case AbstractQRCode qr:
                qr.Value = text;
                row.Check(qr.Value == text, "code value");
                return "regenerate";
            case D.Card card:
                card.IsLoading = next;
                row.Check(card.IsLoading == next, "card loading");
                return "loading";
            case D.Statistic statistic:
                statistic.Value = next ? 200 : 100;
                statistic.IsLoading = next;
                row.Check(statistic.IsLoading == next, "statistic");
                return "value-loading";
            case AbstractCompositeSkeleton skeleton:
                skeleton.IsLoading = next;
                row.Check(skeleton.IsLoading == next, "skeleton loading");
                return "loading";
            case D.SplitView view:
                view.Pane ??= new D.Button { Content = "Pane" };
                view.IsPaneOpen = next;
                row.Check(view.IsPaneOpen == next, "pane");
                return "pane";
            case D.Alert alert:
                alert.Message = text;
                alert.IsClosable = next;
                row.Check(alert.Message == text && alert.IsClosable == next, "alert");
                return "alert";
            case AtomUI.Controls.Avatar avatar:
                avatar.Text = text;
                row.Check(avatar.Text == text, "avatar");
                return "initials";
            case Avalonia.Controls.TextBlock label:
                label.Text = text;
                row.Check(label.Text == text, "label");
                return "label";
            default:
                control.IsEnabled = next;
                row.Check(control.IsEnabled == next, "enable");
                return "enable";
        }
    }

    internal static async Task RunWindows(D.Window workspace)
    {
        for (var cycle = 0; cycle < Program.Repeats; cycle++)
        {
            foreach (var group in SelectedTypes().GroupBy(IsIcon))
            {
                foreach (var batch in group.Chunk(group.Key ? Program.IconBatch : 12))
                {
                    var rows = batch.Select(t => new Observation(t.FullName!, "replace-close-window", cycle)).ToArray();
                    await CloseBatch(batch, rows);
                    await Program.Frame(workspace);
                    await Task.Delay(300);
                    await Observation.Finish(workspace, rows);
                }
            }
        }
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static async Task CloseBatch(Type[] types, Observation[] rows)
    {
        var window = new DemoWindow();
        window.Scenario.Text = $"{Program.Variant} · {types[0].Name} … {types[^1].Name}";
        var panel = window.Samples;
        panel.Columns = IsIcon(types[0]) ? 16 : Math.Min(types.Length, 3);
        window.Show();
        for (var pass = 0; pass < 2; pass++)
        {
            Program.Write("window-batch", new
            {
                Program.Variant, first = types[0].FullName, last = types[^1].FullName, count = types.Length, pass
            });
            for (var i = 0; i < types.Length; i++)
            {
                var control = pass == 1 && panel.Children[i] is AtomUI.Controls.Icon previous
                    ? previous.CreateInstance() : (Control)Activator.CreateInstance(types[i])!;
                rows[i].Check(control.GetType() == types[i], "replacement glyph type");
                if (control is ContentControl { Content: null } content)
                {
                    content.Content = new TextBlock { Text = types[i].Name };
                }
                if (pass == 0)
                {
                    panel.Children.Add(control);
                }
                else
                {
                    panel.Children[i] = control;
                }
            }
            await Program.Frame(window);
            for (var i = 0; i < types.Length; i++)
            {
                var control = panel.Children[i];
                rows[i].Check(control.IsLoaded && TopLevel.GetTopLevel(control) == window, "window attachment");
                control.DataContext = new object();
                rows[i].Track(control.DataContext);
                ChangeState(control, false, rows[i]);
            }
            await Program.Frame(window);
            for (var i = 0; i < types.Length; i++)
            {
                var control = panel.Children[i];
                rows[i].Tree(control);
                rows[i].State = ChangeState(control, true, rows[i]);
            }
            await Program.Frame(window);
        }
        window.Close();
        foreach (var row in rows)
        {
            row.Check(window.TryGetPlatformHandle() == null, "window handle still active");
            row.Track(window);
        }
    }
}
