using AtomUI.Controls;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using Shouldly;
using Xunit;

namespace AtomUI.Core.Tests.Controls;

/// <summary>
/// Core rendering and loading-animation contracts for <see cref="Icon" />: non-positive durations stop the
/// composition animation instead of clamping to a rapid spin, and <see cref="Icon.Render" /> paints both its
/// background and scaled glyph in local <see cref="Visual.Bounds" /> coordinates.
/// </summary>
public class IconTests
{
    /// <summary>
    /// Verifies that zero or negative loading animation durations prevent <see cref="Icon" /> from starting its
    /// composition spin loop and stop a running animation, while a positive duration resumes it.
    /// </summary>
    [Fact]
    public void Zero_Or_Negative_LoadingAnimationDuration_Does_Not_Start_Animation()
    {
        HeadlessTestApp.Run(() =>
        {
            var icon = new TestGlyphIcon
            {
                Width                    = 16,
                Height                   = 16,
                LoadingAnimation         = IconAnimation.Spin,
                LoadingAnimationDuration = TimeSpan.Zero
            };
            var window = new Window { Width = 120, Height = 120, Content = icon };
            try
            {
                window.Show();
                window.UpdateLayout();
                Dispatcher.UIThread.RunJobs();

                icon.IsLoadingAnimationRunning.ShouldBeFalse();

                icon.LoadingAnimationDuration = TimeSpan.FromSeconds(1);
                Dispatcher.UIThread.RunJobs();
                icon.IsLoadingAnimationRunning.ShouldBeTrue();

                icon.LoadingAnimationDuration = TimeSpan.Zero;
                Dispatcher.UIThread.RunJobs();
                icon.IsLoadingAnimationRunning.ShouldBeFalse();

                icon.LoadingAnimationDuration = TimeSpan.FromMilliseconds(-25);
                Dispatcher.UIThread.RunJobs();
                icon.IsLoadingAnimationRunning.ShouldBeFalse();
            }
            finally
            {
                window.Close();
            }
        });
    }

    /// <summary>
    /// Verifies that <see cref="Icon.Render" /> scales its glyph drawing instructions from <see cref="Visual.Bounds" />
    /// size rather than <see cref="Layoutable.DesiredSize" />, and paints its background in local bounds coordinates.
    /// </summary>
    [Fact]
    public void Render_Scales_Glyph_And_Fills_Background_Using_Local_Bounds_Size()
    {
        HeadlessTestApp.Run(() =>
        {
            var icon = new TestGlyphIcon
            {
                MinWidth            = 12,
                MinHeight           = 12,
                HorizontalAlignment = HorizontalAlignment.Stretch,
                VerticalAlignment   = VerticalAlignment.Stretch,
                Background          = Brushes.Blue,
                FillBrush           = Brushes.Red
            };
            var canvas = new Canvas { Width = 100, Height = 100 };
            Canvas.SetLeft(icon, 10);
            Canvas.SetTop(icon, 12);
            canvas.Children.Add(icon);

            var window = new Window { Width = 120, Height = 120, Content = canvas };
            try
            {
                window.Show();
                window.UpdateLayout();
                Dispatcher.UIThread.RunJobs();

                // Arrange into a larger stretched rectangle at a non-zero parent offset so Bounds.Size (24x24)
                // differs from DesiredSize (12x12) and Bounds.Position is (10, 12).
                icon.Arrange(new Rect(10, 12, 24, 24));
                icon.DesiredSize.ShouldBe(new Size(12, 12));
                icon.Bounds.ShouldBe(new Rect(10, 12, 24, 24));

                var drawingGroup = new DrawingGroup();
                using (var context = drawingGroup.Open())
                {
                    icon.Render(context);
                }

                // First child: initial background fill in local coordinates (0, 0, 24, 24).
                var baseFill = drawingGroup.Children[0].ShouldBeOfType<GeometryDrawing>();
                baseFill.Geometry!.Bounds.ShouldBe(new Rect(0, 0, 24, 24));

                // Second child: glyph transform scaled to localBounds / ViewBox (24 / 100 = 0.24), not DesiredSize (0.12).
                var glyphGroup = drawingGroup.Children[1].ShouldBeOfType<DrawingGroup>();
                var scaleMatrix = glyphGroup.Transform.ShouldBeOfType<MatrixTransform>().Matrix;
                scaleMatrix.M11.ShouldBe(0.24, 0.0001);
                scaleMatrix.M22.ShouldBe(0.24, 0.0001);

                // Third child: opaque background overlay in local coordinates (0, 0, 24, 24).
                var overlayFill = drawingGroup.Children[2].ShouldBeOfType<GeometryDrawing>();
                overlayFill.Geometry!.Bounds.ShouldBe(new Rect(0, 0, 24, 24));
            }
            finally
            {
                window.Close();
            }
        });
    }

    private sealed class TestGlyphIcon : Icon
    {
        private static readonly IList<DrawingInstruction> Instructions =
        [
            new RectDrawingInstruction
            {
                Rect      = new Rect(0, 0, 100, 100),
                FillBrush = IconBrushType.Fill
            }
        ];

        public TestGlyphIcon()
        {
            ViewBox = new Rect(0, 0, 100, 100);
        }

        protected override IList<DrawingInstruction> DrawingInstructions => Instructions;

        public override Icon CreateInstance()
        {
            return new TestGlyphIcon();
        }
    }
}
