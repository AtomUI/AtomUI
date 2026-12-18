using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Layout;
using Avalonia.Media;

namespace AtomUI.Controls.Commons;

internal sealed class ProgressStepRectangle : Rectangle
{
    #region 内部属性定义

    internal static readonly StyledProperty<IBrush?> StepBrushProperty =
        AvaloniaProperty.Register<ProgressStepRectangle, IBrush?>(nameof(StepBrush));

    /// <summary>
    /// Identifies the <see cref="StepOpacity" /> property used by the step theme.
    /// </summary>
    internal static readonly StyledProperty<double> StepOpacityProperty =
        AvaloniaProperty.Register<ProgressStepRectangle, double>(nameof(StepOpacity), 1d);

    /// <summary>
    /// Gets or sets the brush for the current step. The panel supplies the step brush within the displayed range
    /// and the groove brush elsewhere. The theme binds the rectangle's <c>Fill</c> to this property.
    /// </summary>
    internal IBrush? StepBrush
    {
        get => GetValue(StepBrushProperty);
        set => SetValue(StepBrushProperty, value);
    }

    /// <summary>
    /// Gets or sets the pulse opacity for the single-step indeterminate indicator.
    /// </summary>
    internal double StepOpacity
    {
        get => GetValue(StepOpacityProperty);
        set => SetValue(StepOpacityProperty, value);
    }

    #endregion
}

internal sealed class StepsProgressPanel : Panel
{
    private readonly List<ProgressStepRectangle> _tracks = [];
    private AbstractGeneralStepsProgressBar? _owner;
    private string? _trackSemanticClass;
    private (int Start, int Count)? _displayedRange;

    internal void SetTrackSemanticClass(string semanticClass)
    {
        if (_trackSemanticClass == semanticClass)
        {
            return;
        }

        foreach (var track in _tracks)
        {
            if (_trackSemanticClass is not null)
            {
                track.Classes.Remove(_trackSemanticClass);
            }

            track.Classes.Add(semanticClass);
        }

        _trackSemanticClass = semanticClass;
    }

    internal void SynchronizeTracks()
    {
        if (TemplatedParent is not AbstractGeneralStepsProgressBar owner)
        {
            ClearTracks();
            return;
        }

        SetOwner(owner);
        ReconcileTrackCount();
        UpdateTrackBrushes();
        InvalidateMeasure();
        InvalidateArrange();
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        SynchronizeTracks();
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        SetOwner(null);
        ClearTracks();
        base.OnDetachedFromVisualTree(e);
    }

    protected override Size MeasureOverride(Size availableSize)
    {
        foreach (var child in Children)
        {
            child.Measure(availableSize);
        }

        return default;
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        if (_owner is null)
        {
            foreach (var child in Children)
            {
                child.Arrange(new Rect(finalSize));
            }

            return finalSize;
        }

        var grooveRect = _owner.GetStepsProgressBarRect(finalSize);
        var chunkWidth = _owner.GetStepLength();
        var chunkHeight = _owner.EffectiveStrokeThickness;
        var offsetX = grooveRect.X;
        var offsetY = grooveRect.Y;

        for (var index = 0; index < _tracks.Count; index++)
        {
            Rect trackRect;
            if (_owner.Orientation == Orientation.Horizontal)
            {
                trackRect = new Rect(offsetX, offsetY, chunkWidth, chunkHeight);
                offsetX += chunkWidth + _owner.ChunkSpace;
            }
            else
            {
                trackRect = new Rect(offsetX, offsetY, chunkHeight, chunkWidth);
                offsetY += chunkWidth + _owner.ChunkSpace;
            }

            _tracks[index].Arrange(trackRect);
        }

        foreach (var child in Children)
        {
            if (child is not ProgressStepRectangle)
            {
                child.Arrange(child.Name == AbstractProgressBar.ProgressIndicatorPart
                    ? _owner.GetStepsProgressIndicatorRect(finalSize)
                    : new Rect(finalSize));
            }
        }

        return finalSize;
    }

    private void SetOwner(AbstractGeneralStepsProgressBar? owner)
    {
        if (ReferenceEquals(_owner, owner))
        {
            return;
        }

        if (_owner is not null)
        {
            _owner.PropertyChanged -= HandleOwnerPropertyChanged;
        }

        _owner = owner;
        if (_owner is not null)
        {
            _owner.PropertyChanged += HandleOwnerPropertyChanged;
        }
    }

    private void HandleOwnerPropertyChanged(object? sender, AvaloniaPropertyChangedEventArgs e)
    {
        if (_owner is null)
        {
            return;
        }

        if (e.Property == AbstractGeneralStepsProgressBar.StepsProperty)
        {
            ReconcileTrackCount();
        }

        if (e.Property == AbstractProgressBar.PercentageProperty && !_owner.IsDrawingIndeterminate)
        {
            RefreshTrackRange();
        }
        if (e.Property == AbstractGeneralStepsProgressBar.StepsProperty ||
            e.Property == AbstractProgressBar.IsDrawingIndeterminateProperty ||
            e.Property == AbstractProgressBar.EffectiveStrokeBrushProperty ||
            e.Property == AbstractProgressBar.EffectiveRailBrushProperty ||
            e.Property == AbstractProgressBar.EffectiveSuccessStrokeBrushProperty ||
            e.Property == AbstractProgressBar.SuccessThresholdProperty ||
            e.Property == AbstractProgressBar.MinimumProperty ||
            e.Property == AbstractProgressBar.MaximumProperty ||
            e.Property == AbstractGeneralStepsProgressBar.StepBrushesProperty)
        {
            UpdateTrackBrushes();
        }

        if (e.Property == AbstractGeneralStepsProgressBar.StepsProperty ||
            e.Property == AbstractGeneralStepsProgressBar.StepLengthProperty ||
            e.Property == AbstractProgressBar.EffectiveStrokeThicknessProperty ||
            e.Property == AbstractProgressBar.EffectiveSizeTypeProperty ||
            e.Property == AbstractLineProgress.OrientationProperty ||
            e.Property == AbstractGeneralStepsProgressBar.PercentPositionProperty ||
            e.Property == AbstractProgressBar.IsProgressInfoPresentedProperty ||
            e.Property == AbstractProgressBar.IsProgressInfoVisibleProperty ||
            e.Property == AbstractProgressBar.ProgressInfoContentProperty)
        {
            InvalidateMeasure();
            InvalidateArrange();
        }
    }

    private void ReconcileTrackCount()
    {
        if (_owner is null)
        {
            return;
        }

        while (_tracks.Count > _owner.Steps)
        {
            var index = _tracks.Count - 1;
            var track = _tracks[index];
            _tracks.RemoveAt(index);
            Children.Remove(track);
        }

        while (_tracks.Count < _owner.Steps)
        {
            var track = new ProgressStepRectangle();
            if (_trackSemanticClass is not null)
            {
                track.Classes.Add(_trackSemanticClass);
            }

            Children.Insert(_tracks.Count, track);
            _tracks.Add(track);
        }
    }

    internal void UpdateTrackBrushes()
    {
        if (_owner is null)
        {
            return;
        }

        var (start, count) = _owner.GetDisplayedStepRange();
        var end = start + count;
        _displayedRange = (start, count);
        var pulse = _owner.IsDrawingIndeterminate && _tracks.Count == 1;
        for (var index = 0; index < _tracks.Count; index++)
        {
            var track = _tracks[index];
            track.StepBrush = index >= start && index < end ? _owner.GetStepBrush(index) : _owner.EffectiveRailBrush;
            track.Classes.Set("indeterminate-pulse", pulse);
        }
        if (pulse)
        {
            _tracks[0].StepOpacity = _owner.GetIndeterminatePulseOpacity();
        }
    }

    internal void RefreshTrackRange()
    {
        if (_owner is not { } owner || _tracks.Count == 0)
        {
            return;
        }
        if (owner.IsDrawingIndeterminate && _tracks.Count == 1)
        {
            _tracks[0].StepOpacity = owner.GetIndeterminatePulseOpacity();
            return;
        }

        var next = owner.GetDisplayedStepRange();
        if (_displayedRange is not { } previous || previous == next)
        {
            return;
        }

        var previousEnd = previous.Start + previous.Count;
        var nextEnd = next.Start + next.Count;
        for (var index = previous.Start; index < previousEnd; index++)
        {
            if (index < next.Start || index >= nextEnd)
            {
                _tracks[index].StepBrush = owner.EffectiveRailBrush;
            }
        }
        for (var index = next.Start; index < nextEnd; index++)
        {
            if (index < previous.Start || index >= previousEnd)
            {
                _tracks[index].StepBrush = owner.GetStepBrush(index);
            }
        }

        _displayedRange = next;
    }

    private void ClearTracks()
    {
        foreach (var track in _tracks)
        {
            Children.Remove(track);
        }

        _tracks.Clear();
        _displayedRange = null;
    }
}
