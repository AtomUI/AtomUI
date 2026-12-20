using System.Reflection;
using AtomUI.Controls;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.VisualTree;
using D = AtomUI.Desktop.Controls;

namespace AtomUI.ResourceLifecycle.Tests;

internal static partial class Cases
{
    // Exercise the exact types in a real window, independently of the platform's choice of decoration or host.
    private static IEnumerable<Scenario> DirectPartPaths()
    {
        yield return new(InternalControl("LayeredScrollContentPresenter"), "layer-host-scroll-reuse", ScrollLayer);
        yield return new(InternalControl("ImagePreviewBaseToolbar"), "toolbar-retemplate-dispatch", PreviewToolbar);
        yield return new(InternalControl("ImagePreviewerOverlayHost"), "overlay-close-rebind", PreviewOverlay);
        yield return new(InternalControl("WindowResizer"), "resize-grips-retemplate", ResizeGrips);
        yield return new(InternalControl("WindowsCaptionButton"), "caption-state-remount", CaptionState);
        yield return new(InternalControl("WindowContentBackdrop"), "backdrop-release-frame", Backdrop);
        yield return new(InternalControl("WindowVisualLayerClip"), "layer-clip-replace",
            (host, row) => ReplaceClip(host, row, false));
        yield return new(InternalControl("WindowTitleBarShadowBackground"), "shadow-clip-replace",
            (host, row) => ReplaceClip(host, row, true));
    }

    private const BindingFlags InstanceMembers = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

    private static T CreatePart<T>(string name, params object[] args) where T : Control =>
        (T)Activator.CreateInstance(InternalControl(name), InstanceMembers, null, args, null)!;

    private static PropertyInfo PartProperty(Control target, string name) =>
        target.GetType().GetProperty(name, InstanceMembers)
        ?? throw new MissingMemberException(target.GetType().Name, name);

    private static async Task ScrollLayer(DemoWindow host, Observation row)
    {
        var presenter = CreatePart<ScrollContentPresenter>("LayeredScrollContentPresenter");
        presenter.Height = 120;
        presenter.CanVerticallyScroll = true;
        var old = new Border { Height = 900 };
        presenter.Content = old;
        var getLayer = presenter.GetType().GetMethod("GetOrCreateLayerHost", InstanceMembers)!;
        var layer = (Panel)getLayer.Invoke(presenter, null)!;
        layer.Children.Add(new D.Button { Content = "Overlay" });
        await Mount(host, presenter);
        presenter.Offset = new Vector(0, 180);
        await Program.Frame(host);
        row.Check(old.IsLoaded && layer.IsLoaded && presenter.Offset.Y > 0 &&
                  layer.Bounds.Top == -presenter.Offset.Y && layer.Bounds.Height >= presenter.Extent.Height,
            "decoration did not follow scroll content");
        row.Tree(presenter);
        row.Track(layer);
        presenter.Content = new Border { Height = 36 };
        await Program.Frame(host);
        row.Check(!old.IsLoaded && presenter.Offset.Y == 0 && layer.Bounds.Top == 0 &&
                  ReferenceEquals(getLayer.Invoke(presenter, null), layer), "layer not reused after replacement");
        row.Keep(old);
    }

    private static async Task PreviewToolbar(DemoWindow host, Observation row)
    {
        var toolbar = CreatePart<TemplatedControl>("ImagePreviewBaseToolbar");
        var requests = 0;
        var request = (RoutedEvent)toolbar.GetType().GetField("NextRequestEvent")!.GetValue(null)!;
        toolbar.AddHandler(request, new EventHandler<RoutedEventArgs>((_, _) => requests++));
        static FuncControlTemplate<TemplatedControl> Template() =>
            new((_, _) => new D.IconButton { Name = "PART_NextButton", Width = 36, Height = 36 });
        toolbar.Template = Template();
        await Mount(host, toolbar);
        var first = toolbar.GetVisualDescendants().OfType<D.IconButton>().Single();
        PartProperty(toolbar, "Count").SetValue(toolbar, 3);
        var multi = PartProperty(toolbar, "IsMultiImages");
        row.Check(multi.GetValue(toolbar) is true, "multiple images not recognized");
        first.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        row.Check(requests == 1, "first request missing");
        toolbar.Template = Template();
        await Program.Frame(host);
        var second = toolbar.GetVisualDescendants().OfType<D.IconButton>().Single();
        first.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        row.Check(!first.IsLoaded && second.IsLoaded && requests == 1, "retired toolbar button still active");
        second.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        PartProperty(toolbar, "Count").SetValue(toolbar, 1);
        row.Check(requests == 2 && multi.GetValue(toolbar) is false, "replacement toolbar did not respond once");
        row.Track(first);
        row.Tree(toolbar);
    }

    private static async Task PreviewOverlay(DemoWindow host, Observation row)
    {
        var owner = new D.ImagePreviewer { ItemsSource = [new ImagePreviewItem(new BytesImageSource(SampleImage()))] };
        var closing = 0;
        var closed = 0;
        owner.DialogClosing += (_, e) => e.Cancel = ++closing == 1;
        owner.DialogClosed += (_, _) => closed++;
        await Mount(host, owner);
        owner.OpenDialog();
        try
        {
            // Borrow the live desktop session. The overlay close button must address that session,
            // without changing the global platform provider or manufacturing a second session.
            var session = typeof(D.AbstractImagePreviewer).GetField("_session", InstanceMembers)!.GetValue(owner)
                          ?? throw new InvalidOperationException("Preview session did not open.");
            var overlay = CreatePart<ContentControl>("ImagePreviewerOverlayHost", session, host);
            overlay.Content = new D.TextBlock { Text = "Preview" };
            await Mount(host, overlay);
            var close = overlay.GetVisualDescendants().OfType<D.IconButton>().Single(b => b.Name == "PART_CloseButton");
            row.Check(overlay.Focusable && overlay.Bounds.Height > 0 && close.IsLoaded, "overlay was not arranged");
            close.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            row.Check(owner.IsOpen && closing == 1 && closed == 0, "canceled preview did not stay open");
            var template = overlay.Template;
            overlay.Template = null;
            await Program.Frame(host);
            overlay.Template = template;
            await Program.Frame(host);
            close.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            row.Check(!close.IsLoaded && closing == 1 && owner.IsOpen, "old close button still subscribed");
            var current = overlay.GetVisualDescendants().OfType<D.IconButton>().Single(b => b.Name == "PART_CloseButton");
            current.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            await Program.Frame(host);
            row.Check(closing == 2 && closed == 1 && !owner.IsOpen, "replacement button did not close the session");
            row.Track(session);
            row.Track(close);
            row.Tree(overlay);
            row.Tree(owner);
        }
        finally
        {
            owner.IsOpen = false;
        }
    }

    private static async Task ResizeGrips(DemoWindow host, Observation row)
    {
        var resizer = CreatePart<TemplatedControl>("WindowResizer");
        var target = PartProperty(resizer, "TargetWindow");
        target.SetValue(resizer, host);
        await Mount(host, resizer);
        static Border[] Grips(Control parent) => parent.GetVisualDescendants().OfType<Border>()
            .Where(b => b.Tag is ResizeHandleLocation).ToArray();
        var first = Grips(resizer);
        row.Check(first.Select(b => b.Tag).Distinct().Count() == 8, "missing resize edges");
        PartProperty(resizer, "GripThickness").SetValue(resizer, new Thickness(12));
        await Program.Frame(host);
        row.Check(first.Single(b => b.Tag is ResizeHandleLocation.North).Bounds.Height == 12, "grip did not resize");
        var template = resizer.Template;
        resizer.Template = null;
        await Program.Frame(host);
        resizer.Template = template;
        await Program.Frame(host);
        var second = Grips(resizer);
        row.Check(first.All(b => !b.IsLoaded) && second.Length == 8 && second.All(b => b.IsLoaded),
            "resize handles did not retire");
        target.SetValue(resizer, null);
        row.Tree(resizer);
        foreach (var grip in first.Concat(second))
        {
            row.Track(grip);
        }
    }

    private static async Task CaptionState(DemoWindow host, Observation row)
    {
        var caption = CreatePart<Button>("WindowsCaptionButton");
        caption.Width = 36;
        caption.Height = 36;
        var state = PartProperty(caption, "HostWindowState");
        var clicks = 0;
        caption.Click += (_, _) => clicks++;
        await Mount(host, caption);
        state.SetValue(caption, WindowState.Maximized);
        await Program.Frame(host);
        row.Check(caption.DesiredSize == new Size(36, 36) && state.GetValue(caption) is WindowState.Maximized &&
                  caption.GetVisualDescendants().OfType<Border>().Any(b => b.Name == "PART_Frame" && b.IsLoaded),
            "caption template or size missing");
        host.Samples.Children.Remove(caption);
        await Program.Frame(host);
        state.SetValue(caption, WindowState.Normal);
        await Mount(host, caption);
        caption.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        row.Check(clicks == 1 && state.GetValue(caption) is WindowState.Normal, "caption not restored");
        row.Tree(caption);
    }

    private static async Task Backdrop(DemoWindow host, Observation row)
    {
        var backdrop = CreatePart<Control>("WindowContentBackdrop");
        var activate = backdrop.GetType().GetMethod("Activate", InstanceMembers)!;
        var deactivate = backdrop.GetType().GetMethod("Deactivate", InstanceMembers)!;
        var frame = backdrop.GetType().GetField("_frame", InstanceMembers)!;
        var panel = new Panel { Children = { backdrop } };
        await Mount(host, panel);
        foreach (var radius in new[] { 6, 0 })
        {
            var surface = new Border { Background = Brushes.Blue, CornerRadius = new CornerRadius(radius) };
            panel.Children.Insert(0, surface);
            activate.Invoke(backdrop, [surface]);
            await Program.Frame(host);
            row.Check(backdrop.IsEffectivelyVisible && surface.Bounds.Width > 0 && !backdrop.IsHitTestVisible &&
                      ReferenceEquals(frame.GetValue(backdrop), surface), "backdrop missed frame");
            deactivate.Invoke(backdrop, null);
            row.Check(!backdrop.IsVisible && frame.GetValue(backdrop) == null, "frame still borrowed");
            panel.Children.Remove(surface);
            row.Track(surface);
        }
        row.Track(backdrop);
    }

    private static async Task ReplaceClip(DemoWindow host, Observation row, bool title)
    {
        var control = CreatePart<Control>(title ? "WindowTitleBarShadowBackground" : "WindowVisualLayerClip");
        control.Width = 240;
        control.Height = 100;
        if (title)
        {
            // Use the control's own drawing input without changing the platform of the real host.
            PartProperty(control, "OsType").SetValue(control, OsType.Linux);
            PartProperty(control, "TitleBarHeight").SetValue(control, 32d);
            PartProperty(control, "Fill").SetValue(control, Brushes.Blue);
        }
        else
        {
            ((Decorator)control).Child = new Border { Background = Brushes.Blue };
        }
        var shadow = PartProperty(control, "ShadowThickness");
        shadow.SetValue(control, new Thickness(4));
        await Mount(host, control);
        var first = control.Clip ?? throw new InvalidOperationException("Missing initial clip.");
        row.Track(first);
        shadow.SetValue(control, new Thickness(12));
        await Program.Frame(host);
        var second = control.Clip ?? throw new InvalidOperationException("Missing replacement clip.");
        row.Check(second.Bounds.Width < first.Bounds.Width && second.Bounds.Height > 0, "old clip did not shrink");
        row.Track(second);
        shadow.SetValue(control, new Thickness(180));
        await Program.Frame(host);
        row.Check(control.Clip == null, "empty frame still has a clip");
        row.Track(control);
    }
}
