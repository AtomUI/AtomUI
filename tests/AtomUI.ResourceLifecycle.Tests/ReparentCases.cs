using AtomUI.Icons.AntDesign;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.VisualTree;
using C = AtomUI.Controls;
using D = AtomUI.Desktop.Controls;
using P = AtomUI.Controls.Primitives;

namespace AtomUI.ResourceLifecycle.Tests;

internal static partial class Cases
{
    // Both panels remain live throughout the transfer. The previous parent can still publish inherited values.
    private static Scenario MoveDemo<T>(string path, Func<T> create, Action<T, bool> activate,
        Func<T, bool, bool> active) where T : Control =>
        new(typeof(T), path, async (host, row) =>
        {
            var first = new StackPanel { DataContext = new object() };
            var second = new StackPanel { DataContext = new object() };
            await Mount(host, first);
            await Mount(host, second);
            var target = create();
            var loads = 0;
            var unloads = 0;
            target.Loaded += (_, _) => loads++;
            target.Unloaded += (_, _) => unloads++;
            foreach (var panel in new[] { first, second })
            {
                var moved = panel == second;
                panel.Children.Add(target);
                await Program.Frame(host);
                activate(target, moved);
                await Program.Frame(host);
                if (moved)
                {
                    first.DataContext = new object();
                    first.IsEnabled = false;
                    await Program.Frame(host);
                }
                row.Check(target.IsLoaded && TopLevel.GetTopLevel(target) == host, "missing native parent");
                row.Check(ReferenceEquals(target.DataContext, panel.DataContext), "stale inherited context");
                row.Check(active(target, moved), "sample state missing after transfer " + moved);
                row.Tree(target);
                panel.Children.Remove(target);
                await Program.Frame(host);
                row.Check(!target.IsLoaded && target.GetVisualParent() == null, "removed child still attached");
            }
            row.Check(loads == 2 && unloads == 2, $"unbalanced lifetime {loads}/{unloads}");
            row.Keep(first);
            row.Keep(second);
        });

    private static string Label(bool second) => second ? "Updated" : "Initial";

    private static Scenario SwapContent<T>(Func<T> create) where T : ContentControl =>
        MoveDemo("content-replace-reparent", create,
            (x, b) => x.Content = new D.TextBlock { Text = Label(b) },
            (x, b) => x.Content is D.TextBlock text && text.IsLoaded && text.Text == Label(b));

    private static Scenario SwapChild<T>(Func<T> create) where T : Decorator =>
        MoveDemo("decorated-child-transfer", create,
            (x, b) => x.Child = new D.TextBlock { Text = Label(b) },
            (x, b) => x.Child is D.TextBlock text && text.IsLoaded && text.Text == Label(b));

    private static Scenario SwapPanel<T>(Func<T> create) where T : Panel =>
        MoveDemo("children-replace-reparent", create, (x, b) =>
        {
            x.Children.Clear();
            x.Children.Add(new D.Button { Content = Label(b) });
            x.Children.Add(new D.TextBlock { Text = Label(b) });
        }, (x, b) => x.Children.Count == 2 && x.Children.All(child => child.IsLoaded)
                     && ((D.TextBlock)x.Children[1]).Text == Label(b));

    private static Scenario Shimmer<T>(Func<T> create) where T : C.AbstractSkeleton =>
        MoveDemo("shimmer-detach-restart", create,
            (x, b) =>
            {
                x.IsShimmerEnabled = b;
                x.IsShimmerEnabled = !b;
            },
            (x, b) => x.IsShimmerEnabled != b && x.Bounds.Width > 0);

    private static IEnumerable<Scenario> ReparentPaths()
    {
        yield return MoveDemo("morph-interrupt-reparent", () => new C.TextMorph { Text = "0", IsMotionEnabled = true },
            (x, b) => x.Text = Label(b), (x, b) => x.Text == Label(b) && x.Bounds.Height > 0);
        yield return MoveDemo("shimmer-active-reparent", () => new C.TextShimmer { Text = "Loading", IsMotionEnabled = true },
            (x, b) => x.IsActive = !b, (x, b) => x.IsActive != b && x.Bounds.Height > 0);
        yield return MoveDemo("icon-exchange-reparent", () => new C.IconPresenter(),
            (x, b) => x.Icon = b ? new SearchOutlined() : new HomeOutlined(),
            (x, b) => x.Icon is { IsLoaded: true } && (x.Icon is SearchOutlined) == b);
        yield return MoveDemo("template-exchange-reparent", () => new C.IconTemplatePresenter(),
            (x, b) => x.IconTemplate = new C.IconFuncTemplate(() => b ? new CheckOutlined() : new HomeOutlined()),
            (x, b) => x.GetVisualChildren().Single() is C.Icon { IsLoaded: true } icon && (icon is CheckOutlined) == b);
        yield return MoveDemo("loading-knob-transfer", () => new C.SwitchKnob(),
            (x, b) => x.IsLoading = !b, (x, b) => x.IsLoading != b);
        yield return MoveDemo("progress-mode-transfer", () => new C.SplashProgressBar { Height = 12 },
            (x, b) =>
            {
                x.IsIndeterminate = !b;
                x.Value = b ? 0.8 : 0.1;
            }, (x, b) => x.IsIndeterminate != b && (x.Value > 0.5) == b);
        yield return MoveDemo("thumb-bounds-transfer", () => new C.Commons.SegmentedThumb { Height = 36 },
            (x, b) =>
            {
                x.ThumbBounds = new Rect(b ? 50 : 0, 0, 50, 32);
                x.IsThumbVisible = true;
            }, (x, b) => x.IsThumbVisible && x.ThumbBounds.X == (b ? 50 : 0));
        yield return MoveDemo("rail-orientation-transfer", () => new C.Commons.SeparatorRail { Height = 32 },
            (x, b) => x.Orientation = b ? Orientation.Vertical : Orientation.Horizontal,
            (x, b) => (x.Orientation == Orientation.Vertical) == b);
        yield return MoveDemo("arrow-resize-reparent", () => new C.ArrowIndicator { Height = 30 },
            (x, b) => x.ArrowSize = b ? 12 : 8, (x, b) => x.ArrowSize == (b ? 12 : 8));
        yield return MoveDemo("switch-track-reparent", () => new C.SwitchTrack { Height = 24 },
            (x, b) => x.BorderThickness = b ? 1 : 2, (x, b) => x.BorderThickness == (b ? 1 : 2));
        yield return SwapContent(() => new C.AdaptivePane { CompactContent = "Compact" });
        yield return SwapContent(() => new C.Col());
        yield return SwapContent(() => new P.ContentViewport());
        yield return SwapChild(() => new P.DashedBorder { BorderThickness = new Thickness(1), StrokeDashArray = [3, 2] });
        yield return SwapChild(() => new P.PixelAlignedBorder { BorderThickness = new Thickness(1) });
        yield return SwapPanel(() => new P.AdaptiveSpacingDockPanel());
        yield return SwapPanel(() => new C.FlexPanel { ColumnSpacing = 6 });
        yield return SwapPanel(() => new C.ToggleSwitchContentPanel());
        yield return SwapPanel(() => new P.ScopeAwareOverlayLayerPanel());
        yield return SwapPanel(() => new D.Utils.DataGridFrozenGrid());
        yield return MoveDemo("text-trim-reparent", () => new D.TextBlock { Width = 120, TextTrimming = TextTrimming.CharacterEllipsis },
            (x, b) => x.Text = b ? "New" : new string('W', 50), (x, b) => (x.Text!.Length == 3) == b);
        yield return MoveDemo("empty-footer-transfer", () => new D.Empty { Description = "No selection" },
            (x, b) => x.Footer = new D.Button { Content = Label(b) },
            (x, b) => x.Footer is D.Button { IsLoaded: true } footer && Equals(footer.Content, Label(b)));
        yield return MoveDemo("standard-buttons-regenerate", () => new D.DialogButtonBox(),
            (x, b) => x.StandardButtons = b ? D.DialogStandardButton.Ok : D.DialogStandardButton.OkCancel,
            (x, b) => x.GetVisualDescendants().OfType<D.DialogButton>().Count(v => v.IsVisible) == (b ? 1 : 2));
        yield return MoveDemo("color-value-transfer", () => new D.ColorPickerView(),
            (x, b) => x.Value = b ? Colors.Red : Colors.Blue,
            (x, b) => x.Value == (b ? Colors.Red : Colors.Blue));
        yield return MoveDemo("gradient-stops-transfer", () => new D.GradientColorPickerView(),
            (x, b) => x.Value = new LinearGradientBrush
            {
                GradientStops = [new GradientStop(b ? Colors.Red : Colors.Blue, 0), new GradientStop(Colors.Green, 1)]
            }, (x, b) => x.Value?.GradientStops[0].Color == (b ? Colors.Red : Colors.Blue));
        yield return MoveDemo("loading-indicator-transfer", () => new D.SpinIndicator(),
            (x, b) => x.CustomIndicator = b ? new CheckOutlined() : new SearchOutlined(),
            (x, b) => x.CustomIndicator is Control { IsLoaded: true } icon && (icon is CheckOutlined) == b);
        yield return MoveDemo("upload-icon-replace", () => new D.UploadDefaultDropArea { Header = "Drop here" },
            (x, b) => x.DropIcon = b ? new CheckOutlined() : new HomeOutlined(),
            (x, b) => x.DropIcon is { IsLoaded: true } && (x.DropIcon is CheckOutlined) == b);
        yield return MoveDemo("tour-index-reparent", () => new D.DefaultTourIndicator { StepCount = 3 },
            (x, b) => x.ActiveIndex = b ? 2 : 0, (x, b) => x.ActiveIndex == (b ? 2 : 0));
        yield return MoveDemo("tour-step-text-reparent", () => new D.TextTourIndicator { StepCount = 4 },
            (x, b) => x.ActiveIndex = b ? 1 : 0, (x, b) => x.ActiveIndex == (b ? 1 : 0));
        yield return MoveDemo("track-range-reparent", () => new D.SliderTrack { Height = 32, Maximum = 100 },
            (x, b) =>
            {
                x.IsRangeMode = b;
                x.RangeValues = b ? [15, 65] : null;
                x.Value = 35;
            }, (x, b) => x.IsRangeMode == b && (b ? x.RangeValues is [15, 65] : x.Value == 35));
        yield return MoveDemo("scroll-extent-transfer", () => new D.ScrollBar { Maximum = 100, ViewportSize = 10 },
            (x, b) => x.Value = b ? 80 : 20, (x, b) => x.Value == (b ? 80 : 20));
        yield return MoveDemo("scroll-thumb-mode-transfer", () => new D.ScrollBarThumb { Height = 20 },
            (x, b) => x.IsLiteMode = b, (x, b) => x.IsLiteMode == b);
        yield return MoveDemo("option-switch-reparent", () => new D.SegmentedItem { Content = "First" },
            (x, b) => x.IsSelected = !b, (x, b) => x.IsSelected != b);
        yield return MoveDemo("cascade-toggle-reparent", () => new D.CascaderViewItem { Header = "Parent" },
            (x, b) => x.IsExpanded = b, (x, b) => x.IsExpanded == b);
        yield return MoveDemo("compact-addon-reparent", () => new D.CompactSpaceAddOn(),
            (x, b) => x.Content = new D.TextBlock { Text = Label(b) },
            (x, b) => x.Content is D.TextBlock { IsLoaded: true } text && text.Text == Label(b));
        yield return MoveDemo("compact-axis-transfer", () => new D.CompactSpace { Children = { new D.LineEdit(), new D.Button() } },
            (x, b) => x.Orientation = b ? Orientation.Vertical : Orientation.Horizontal,
            (x, b) => x.Children.All(c => c.IsLoaded) && (x.Orientation == Orientation.Vertical) == b);
        yield return MoveDemo("menu-item-header-transfer", () => new D.MenuItem(),
            (x, b) => x.Header = Label(b), (x, b) => Equals(x.Header, Label(b)));
        yield return MoveDemo("divider-axis-transfer", () => new D.MenuSeparator { Height = 28 },
            (x, b) => x.Orientation = b ? Orientation.Vertical : Orientation.Horizontal,
            (x, b) => (x.Orientation == Orientation.Vertical) == b);
        yield return SwapContent(() => new D.CarouselPage());
        yield return SwapContent(() => new D.CardGridItem());
        yield return SwapContent(() => new D.CardMetaContent { Header = "Metadata" });
        yield return SwapContent(() => new D.GroupBox { HeaderTitle = "Group" });
        yield return SwapContent(() => new D.ComboBoxItem());
        yield return SwapContent(() => new D.ListBoxItem());
        yield return SwapContent(() => new D.ListViewItem());
        yield return SwapContent(() => new D.TransferListItem());
        yield return SwapContent(() => new D.Primitives.CandidateListItem());
        yield return SwapContent(() => new D.TabStripItem());
        yield return SwapContent(() => new D.StepsItem { Header = "Step" });
        yield return SwapContent(() => new D.TimelineItem { Label = "Time" });
        yield return SwapContent(() => new D.ArrowDecoratedBox { IsArrowVisible = true });
        yield return SwapContent(() => new D.FlyoutPresenter { IsArrowVisible = true });
        yield return SwapContent(() => new D.UploadTrigger());
        yield return Shimmer(() => new D.SkeletonAvatar());
        yield return Shimmer(() => new D.SkeletonButton());
        yield return Shimmer(() => new D.SkeletonImage());
        yield return Shimmer(() => new D.SkeletonInput());
        yield return Shimmer(() => new D.SkeletonLine());
        yield return Shimmer(() => new D.SkeletonNode { Content = new D.Button { Content = "Loading" } });
        yield return Shimmer(() => new D.SkeletonParagraph { Rows = 3 });
        yield return Shimmer(() => new D.SkeletonTitle());
    }
}
