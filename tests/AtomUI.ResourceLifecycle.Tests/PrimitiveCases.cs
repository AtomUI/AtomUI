using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using D = AtomUI.Desktop.Controls;

namespace AtomUI.ResourceLifecycle.Tests;

internal static partial class Cases
{
    // Neither primitive has a current public factory. Exercise its own contract without
    // treating a test-created instance as evidence that a shipped template uses it.
    private static IEnumerable<Scenario> PrimitivePaths()
    {
        yield return new(InternalControl("IndicatorScrollViewer"), "indicator-scroll-replace", IndicatorScroll);
        yield return new(InternalControl("MotionBitmapGhostControl"), "borrowed-bitmap-remount", BitmapGhost);
    }

    private static async Task IndicatorScroll(DemoWindow host, Observation row)
    {
        var type = InternalControl("IndicatorScrollViewer");
        var viewer = (D.ScrollViewer)Activator.CreateInstance(type)!;
        viewer.Height = 130;
        var content = new TextBlock { Text = "First", Height = 1800 };
        viewer.Content = content;
        await Mount(host, viewer);
        viewer.Offset = new Vector(0, 320);
        await Program.Frame(host);
        row.Check(content.IsLoaded && viewer.Offset.Y > 0 && viewer.Extent.Height > viewer.Viewport.Height,
            "scroll not exercised");
        row.Tree(viewer);
        viewer.Content = new D.TextBlock { Text = "Next", Height = 32 };
        await Program.Frame(host);
        row.Check(!content.IsLoaded && viewer.Offset.Y == 0, "old scroll content active");
        row.Keep(content);
    }

    private static async Task BitmapGhost(DemoWindow host, Observation row)
    {
        var type = InternalControl("MotionBitmapGhostControl");
        using var bitmap = new RenderTargetBitmap(new PixelSize(80, 32));
        using (var drawing = bitmap.CreateDrawingContext())
        {
            drawing.FillRectangle(Brushes.Green, new Rect(0, 0, 80, 32));
        }
        for (var i = 0; i < 2; i++)
        {
            var ghost = (Control)Activator.CreateInstance(type, bitmap)!;
            await Mount(host, ghost);
            row.Check(ghost.DesiredSize == bitmap.Size, "bitmap sizing");
            row.Track(ghost);
            host.Samples.Children.Remove(ghost);
            await Program.Frame(host);
        }
        // Rendering a second lease proves the first detach did not dispose a borrowed target.
        using var canvas = bitmap.CreateDrawingContext();
        canvas.FillRectangle(Brushes.Blue, new Rect(0, 0, 8, 8));
        row.Track(bitmap);
    }
}
