using System.Reflection;
using AtomUI.Controls.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Input.Raw;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Threading;
using Xunit;
using Pointer = Avalonia.Input.Pointer;

namespace AtomUI.Controls.Tests;

/// <summary>
/// Exercises shared pointer-routing and capture contracts through the Headless backend.
/// </summary>
public sealed class GestureDeliveryTests
{
    private static readonly RoutedEvent CaptureChanging = (RoutedEvent)typeof(InputElement)
        .GetField("PointerCaptureChangingEvent", BindingFlags.Static | BindingFlags.NonPublic)!.GetValue(null)!;

    /// <summary>
    /// Verifies that both motion and release use the drag host's coordinate system.
    /// </summary>
    [AvaloniaFact]
    public void Drag_normalizes_move_and_release_from_another_window()
    {
        using var home = new WindowScope(HitBorder(), 100);
        using var other = new WindowScope(HitBorder(), 140);
        var target = (InputElement)home.Window.Content!;
        Assert.Equal(40, other.Window.PointToScreen(default).X - home.Window.PointToScreen(default).X);
        var moves = new List<double>();
        var results = new List<HorizontalDragResult>();
        using var attachment = HorizontalDragGesture.Attach(target, moves.Add, results.Add);
        using var pointer = new Pointer(Pointer.GetNextFreeId(), PointerType.Mouse, true);
        Press(home.Window, target, pointer);
        Move(home.Window, target, pointer, new Point(28, 20));
        Move(other.Window, target, pointer, new Point(8, 20));
        Release(other.Window, target, pointer, new Point(12, 20));
        Assert.Equal(new double[] { 0, 20 }, moves);
        Assert.Equal(new HorizontalDragResult(24, GestureCancellationReason.None), Assert.Single(results));
    }

    /// <summary>
    /// Detects releases that appear local only when the other window's origin is ignored.
    /// </summary>
    [AvaloniaFact]
    public void Hold_does_not_treat_other_window_coordinates_as_inside_its_surface()
    {
        using var home = new WindowScope(HitBorder(), 100);
        using var other = new WindowScope(HitBorder(), 600);
        var target = (InputElement)home.Window.Content!;
        Assert.Equal(500, other.Window.PointToScreen(default).X - home.Window.PointToScreen(default).X);
        var results = new List<HoldGestureResult>();
        using var attachment = HoldGesture.Attach(target, new HoldGestureOptions(TimeSpan.FromMilliseconds(5)), results.Add);
        using var pointer = new Pointer(Pointer.GetNextFreeId(), PointerType.Mouse, true);
        Press(home.Window, target, pointer);
        Release(other.Window, target, pointer, new Point(20, 20));
        Assert.Equal(GestureCancellationReason.OutsideArea, Assert.Single(results).CancellationReason);
    }

    /// <summary>
    /// Verifies that a refused transfer leaves the original capture with the framework.
    /// </summary>
    [AvaloniaFact]
    public void Rejected_capture_does_not_adopt_or_clear_the_framework_capture()
    {
        using var home = new WindowScope(HitBorder());
        var target = (InputElement)home.Window.Content!;
        var moves = new List<double>();
        using var attachment = HorizontalDragGesture.Attach(target, moves.Add, _ => { });
        using var pointer = new Pointer(Pointer.GetNextFreeId(), PointerType.Mouse, true);
        Press(home.Window, target, pointer);
        EventHandler<RoutedEventArgs> veto = (_, e) => e.Handled = true;
        target.AddHandler(CaptureChanging, veto);
        try
        {
            Move(home.Window, target, pointer, new Point(45, 20));
        }
        finally
        {
            target.RemoveHandler(CaptureChanging, veto);
        }
        attachment.Cancel();
        Assert.Empty(moves);
        Assert.Same(target, pointer.Captured);
    }

    /// <summary>
    /// Verifies rollback after acquiring the intermediate capture and failing the return transfer.
    /// </summary>
    [AvaloniaFact]
    public void Rejected_return_to_surface_clears_only_the_checkpoint()
    {
        using var home = new WindowScope(HitBorder());
        var target = (InputElement)home.Window.Content!;
        var moves = new List<double>();
        using var attachment = HorizontalDragGesture.Attach(target, moves.Add, _ => { });
        using var pointer = new Pointer(Pointer.GetNextFreeId(), PointerType.Mouse, true);
        Press(home.Window, target, pointer);
        var requests = new List<IInputElement?>();
        EventHandler<RoutedEventArgs> veto = (_, e) =>
        {
            var requested = (IInputElement?)e.GetType().GetProperty("NewValue")!.GetValue(e);
            requests.Add(requested);
            e.Handled = ReferenceEquals(requested, target);
        };
        home.Window.AddHandler(CaptureChanging, veto);
        try
        {
            Move(home.Window, target, pointer, new Point(45, 20));
        }
        finally
        {
            home.Window.RemoveHandler(CaptureChanging, veto);
        }
        Assert.Equal(new IInputElement?[] { home.Window, target, null }, requests);
        Assert.Empty(moves);
        Assert.Null(pointer.Captured);
    }

    /// <summary>
    /// Verifies that disposing inside a transfer callback releases the intermediate capture silently.
    /// </summary>
    [AvaloniaFact]
    public void Reentrant_dispose_cleans_the_checkpoint_without_notifying()
    {
        using var home = new WindowScope(HitBorder());
        var target = (InputElement)home.Window.Content!;
        var updates = 0;
        using var attachment = HorizontalDragGesture.Attach(target, _ => updates++, _ => updates++);
        using var pointer = new Pointer(Pointer.GetNextFreeId(), PointerType.Mouse, true);
        Press(home.Window, target, pointer);
        EventHandler<RoutedEventArgs> dispose = (_, _) => attachment.Dispose();
        target.AddHandler(CaptureChanging, dispose);
        try
        {
            Move(home.Window, target, pointer, new Point(45, 20));
        }
        finally
        {
            target.RemoveHandler(CaptureChanging, dispose);
        }
        Assert.Null(pointer.Captured);
        Assert.Equal(0, updates);
        using var replacement = HorizontalDragGesture.Attach(target, _ => updates++, _ => updates++);
        Press(home.Window, target, pointer);
        Move(home.Window, target, pointer, new Point(45, 20));
        Release(home.Window, target, pointer, new Point(50, 20));
        Assert.Equal(2, updates);
    }

    /// <summary>
    /// Verifies third-party ownership even when the final capture target matches the checkpoint.
    /// </summary>
    /// <param name="recaptureWindow">
    /// Whether the third party transfers its capture back to the checkpoint window.
    /// </param>
    /// <param name="takeAncestor">
    /// Whether the initial third-party transfer takes capture on an ancestor of the gesture surface.
    /// </param>
    [AvaloniaTheory]
    [InlineData(false, false)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public void Actual_third_party_transfer_is_preserved_during_checkpoint_capture(bool recaptureWindow, bool takeAncestor)
    {
        var target = HitBorder();
        var other = HitBorder();
        var panel = new Panel { Children = { target, other } };
        using var home = new WindowScope(panel);
        using var pointer = new Pointer(Pointer.GetNextFreeId(), PointerType.Mouse, true);
        var transferred = false;
        target.PointerCaptureLost += (_, _) =>
        {
            if (transferred)
            {
                return;
            }

            transferred = true;
            pointer.Capture(takeAncestor ? panel : other);
            if (recaptureWindow)
            {
                pointer.Capture(home.Window);
            }
        };
        var updates = 0;
        using var attachment = HorizontalDragGesture.Attach(target, _ => updates++, _ => updates++);
        Press(home.Window, target, pointer);
        Move(home.Window, target, pointer, new Point(45, 20));
        var expectedCapture = recaptureWindow ? (IInputElement)home.Window : other;
        Assert.True(transferred);
        Assert.Same(expectedCapture, pointer.Captured);
        attachment.Cancel();
        Assert.Same(expectedCapture, pointer.Captured);
        Assert.Equal(0, updates);
    }

    /// <summary>
    /// Verifies that capture acquired for a fresh press survives cancellation of a stale drag.
    /// </summary>
    [AvaloniaFact]
    public void A_new_mouse_button_press_keeps_the_framework_capture()
    {
        var target = HitBorder();
        using var home = new WindowScope(target);
        var results = new List<HorizontalDragResult>();
        IPointer? pointer = null;
        target.PointerPressed += (_, e) => pointer = e.Pointer;
        using var attachment = HorizontalDragGesture.Attach(target, _ => { }, results.Add);
        home.Window.MouseDown(new Point(20, 20), MouseButton.Left);
        home.Window.MouseMove(new Point(45, 20), RawInputModifiers.LeftMouseButton);
        home.Window.MouseDown(new Point(45, 20), MouseButton.Right, RawInputModifiers.LeftMouseButton);
        Assert.Empty(results);
        home.Window.MouseUp(new Point(45, 20), MouseButton.Right, RawInputModifiers.LeftMouseButton);

        // A chord is a move in Avalonia. A new press after an unobserved left release
        // is routed as a press and reinstalls the framework's implicit capture.
        home.Window.MouseDown(new Point(45, 20), MouseButton.Right);
        Assert.Equal(GestureCancellationReason.CaptureLost, Assert.Single(results).CancellationReason);
        Assert.Same(target, pointer!.Captured);
        home.Window.MouseUp(new Point(45, 20), MouseButton.Right);
        Assert.Single(results);
    }

    /// <summary>
    /// Verifies that the framework's missing-position sentinel cancels the current drag.
    /// </summary>
    [AvaloniaFact]
    public void An_event_without_a_position_source_cannot_update_an_active_drag_at_the_origin()
    {
        using var home = new WindowScope(HitBorder());
        var target = (InputElement)home.Window.Content!;
        var moves = new List<double>();
        var results = new List<HorizontalDragResult>();
        using var attachment = HorizontalDragGesture.Attach(target, moves.Add, results.Add);
        using var pointer = new Pointer(Pointer.GetNextFreeId(), PointerType.Mouse, true);
        Press(home.Window, target, pointer);
        Move(home.Window, target, pointer, new Point(45, 20));
        Move(null, target, pointer, new Point(50, 20));
        Assert.Equal(0, Assert.Single(moves));
        Assert.Equal(GestureCancellationReason.Invalidated, Assert.Single(results).CancellationReason);
        Assert.Null(pointer.Captured);
    }

    /// <summary>
    /// Verifies that a missed hold release leaves the next child's native click intact.
    /// </summary>
    [AvaloniaFact]
    public void Next_child_click_is_not_consumed_after_a_release_misses_the_hold_surface()
    {
        var child = new HitButton { Width = 55, Height = 35 };
        Canvas.SetLeft(child, 100);
        Canvas.SetTop(child, 5);
        var surface = new Border { Height = 65, Background = Brushes.Transparent, Child = new Canvas { Children = { child } } };
        using var home = new WindowScope(new StackPanel
        {
            Children = { surface, new Border { Height = 75, Background = Brushes.Transparent } }
        });
        var clicks = 0;
        var results = new List<HoldGestureResult>();
        child.Click += (_, _) => clicks++;
        using var hold = HoldGesture.Attach(surface, new HoldGestureOptions(TimeSpan.FromSeconds(1)), results.Add);
        home.Window.MouseDown(new Point(20, 20), MouseButton.Left);
        home.Window.MouseMove(new Point(20, 100), RawInputModifiers.LeftMouseButton);
        home.Window.MouseUp(new Point(20, 100), MouseButton.Left);
        Assert.Equal(GestureCancellationReason.OutsideArea, Assert.Single(results).CancellationReason);
        home.Window.MouseDown(new Point(120, 20), MouseButton.Left);
        home.Window.MouseUp(new Point(120, 20), MouseButton.Left);
        Assert.Equal(1, clicks);
    }

    private static Control HitBorder() => new Border { Background = Brushes.Transparent };

    private static void Press(Window source, InputElement target, Pointer pointer)
    {
        pointer.Capture(target);
        target.RaiseEvent(new PointerPressedEventArgs(target, pointer, source, new Point(20, 20), 10,
            new PointerPointProperties(RawInputModifiers.LeftMouseButton, PointerUpdateKind.LeftButtonPressed), KeyModifiers.None));
    }

    private static void Move(Window? source, InputElement target, Pointer pointer, Point point) =>
        target.RaiseEvent(new PointerEventArgs(InputElement.PointerMovedEvent, target, pointer, source, point, 15,
            new PointerPointProperties(RawInputModifiers.LeftMouseButton, PointerUpdateKind.Other), KeyModifiers.None));

    private static void Release(Window source, InputElement target, Pointer pointer, Point point) =>
        target.RaiseEvent(new PointerReleasedEventArgs(target, pointer, source, point, 20,
            new PointerPointProperties(RawInputModifiers.None, PointerUpdateKind.LeftButtonReleased), KeyModifiers.None, MouseButton.Left));

    private sealed class WindowScope : IDisposable
    {
        internal WindowScope(Control control, int? x = null)
        {
            Window = new Window { Width = 250, Height = 200, Content = control };
            if (x.HasValue)
            {
                // Headless placement is disabled by default. Enable it for this isolated app
                // so routed events exercise the framework's real window-coordinate converter.
                var impl = typeof(TopLevel).GetProperty("PlatformImpl")!.GetValue(Window)!;
                var options = impl.GetType().GetField("_options", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(impl)!;
                options.GetType().GetProperty("SupportsWindowPositioning")!.SetValue(options, true);
                Window.Position = new PixelPoint(x.Value, 100);
            }

            Window.Show();
            Dispatcher.UIThread.RunJobs();
        }

        internal Window Window { get; }
        public void Dispose() => Window.Close();
    }

    private sealed class HitButton : Button
    {
        public override void Render(DrawingContext context) =>
            context.FillRectangle(Brushes.Transparent, new Rect(Bounds.Size));
    }
}
