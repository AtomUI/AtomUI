using AtomUI.Animations;
using AtomUI.Controls;
using Avalonia;
using Avalonia.Animation;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;
using Avalonia.Interactivity;
using Avalonia.Logging;
using Avalonia.Media;
using Avalonia.Styling;

namespace AtomUI.Desktop.Controls;

[PseudoClasses(":selected", ":progress")]
internal sealed class CarouselPageIndicator : Avalonia.Controls.Button
{
    #region 公共属性定义

    public static readonly StyledProperty<bool> IsMotionEnabledProperty =
        MotionAwareControlProperty.IsMotionEnabledProperty.AddOwner<CarouselPageIndicator>();

    public bool IsMotionEnabled
    {
        get => GetValue(IsMotionEnabledProperty);
        set => SetValue(IsMotionEnabledProperty, value);
    }

    #endregion

    #region 内部属性定义

    internal static readonly StyledProperty<double> FrameOpacityProperty =
        AvaloniaProperty.Register<CarouselPageIndicator, double>(nameof(FrameOpacity));

    internal double FrameOpacity
    {
        get => GetValue(FrameOpacityProperty);
        set => SetValue(FrameOpacityProperty, value);
    }

    #endregion

    #region 内部协作 API

    internal int Index { get; }

    internal void SetSelected(bool selected)
    {
        if (!selected)
        {
            StopProgress();
        }
        PseudoClasses.Set(":selected", selected);
    }

    internal void StartProgress(TimeSpan duration, TimeSpan elapsed)
    {
        StopProgress();
        if (_bar is null || elapsed >= duration)
        {
            return;
        }

        var cancellation = new CancellationTokenSource();
        _progress = cancellation;
        PseudoClasses.Set(":progress", true);
        _ = AnimateProgressAsync(_bar, duration, elapsed, cancellation);
    }

    internal void StopProgress()
    {
        if (_progress is not { } progress)
        {
            return;
        }
        _progress = null;
        progress.Cancel();
        PseudoClasses.Set(":progress", false);
    }

    #endregion

    private readonly TransitionInitializationSession _initialization;
    private CancellationTokenSource? _progress;
    private Border? _bar;

    public CarouselPageIndicator(int index)
    {
        Index = index;
        _initialization = new TransitionInitializationSession(this);
    }

    protected override void OnClick()
    {
        if (IsEffectivelyEnabled && Parent is CarouselPagination pagination)
        {
            pagination.Activate(Index);
        }
        base.OnClick();
    }

    protected override void OnTemplateChanged(AvaloniaPropertyChangedEventArgs change)
    {
        StopProgress();
        _bar = null;
        _initialization?.Reset();
        base.OnTemplateChanged(change);
    }

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        _bar = e.NameScope.Find<Border>("Progress");
        if (Classes.Contains(":selected") && Parent is CarouselPagination pagination)
        {
            pagination.UpdateProgress();
        }
        _initialization.CompleteInitialization();
    }

    protected override void OnLoaded(RoutedEventArgs e)
    {
        base.OnLoaded(e);
        _initialization.CompleteInitialization();
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        _initialization.Reset();
        StopProgress();
        base.OnDetachedFromVisualTree(e);
    }

    private async Task AnimateProgressAsync(Border bar, TimeSpan duration, TimeSpan elapsed,
                                           CancellationTokenSource cancellation)
    {
        try
        {
            // Only the timer knows how much of this cycle remains after a template or visibility change.
            var animation = new Animation
            {
                Duration = duration - elapsed,
                PlaybackBehavior = PlaybackBehavior.OnlyIfVisible,
                Children =
                {
                    new KeyFrame
                    {
                        Setters = { new Setter(ScaleTransform.ScaleXProperty, elapsed / duration) },
                        Cue = new Cue(0)
                    },
                    new KeyFrame
                    {
                        Setters = { new Setter(ScaleTransform.ScaleXProperty, 1d) },
                        Cue = new Cue(1)
                    }
                }
            };
            await animation.RunAsync(bar, cancellation.Token);
        }
        catch (OperationCanceledException) when (cancellation.IsCancellationRequested)
        {
            // Changing the current page retires the previous cycle.
        }
        catch (Exception error)
        {
            Logger.TryGet(LogEventLevel.Error, LogArea.Animations)?.Log(this, "Carousel progress failed: {Error}", error);
        }
        finally
        {
            if (ReferenceEquals(_progress, cancellation))
            {
                _progress = null;
                PseudoClasses.Set(":progress", false);
            }
            cancellation.Dispose();
        }
    }
}
