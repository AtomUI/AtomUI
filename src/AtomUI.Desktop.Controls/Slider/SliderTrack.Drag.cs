using System.Collections.Immutable;
using AtomUI.Controls;
using Avalonia;
using Avalonia.Input;

namespace AtomUI.Desktop.Controls;

public partial class SliderTrack
{
    /// <summary>
    /// Occurs once before a pointer drag changes the candidate.
    /// </summary>
    public event EventHandler<SliderDragEventArgs>? DragStarted;

    /// <summary>
    /// Occurs when the snapped and constrained candidate changes.
    /// </summary>
    public event EventHandler<SliderDragEventArgs>? DragPreviewChanged;

    /// <summary>
    /// Occurs after the final write, if any, or when a drag is canceled.
    /// </summary>
    public event EventHandler<SliderDragCompletedEventArgs>? DragCompleted;

    /// <summary>
    /// Raises <see cref="DragStarted" /> with the initial value.
    /// </summary>
    /// <param name="e">
    /// The handle or interval and the values at pointer press.
    /// </param>
    protected virtual void OnDragStarted(SliderDragEventArgs e) => DragStarted?.Invoke(this, e);

    /// <summary>
    /// Raises <see cref="DragPreviewChanged" /> with a distinct candidate.
    /// </summary>
    /// <param name="e">
    /// The handle or interval and its current candidate.
    /// </param>
    protected virtual void OnDragPreviewChanged(SliderDragEventArgs e) => DragPreviewChanged?.Invoke(this, e);

    /// <summary>
    /// Raises <see cref="DragCompleted" /> after the preview has ended.
    /// </summary>
    /// <param name="e">
    /// The last candidate and the cancellation state.
    /// </param>
    protected virtual void OnDragCompleted(SliderDragCompletedEventArgs e) => DragCompleted?.Invoke(this, e);

    // The template forwards input from its slider. A standalone track handles its own input.
    // Both paths use the same geometry and candidate, with exactly one owner for writes and events.
    private IPointer? _dragPointer;
    private Slider? _dragOwner;
    private SliderThumb? _dragThumb;
    private SliderDragEventArgs? _candidate;
    private IReadOnlyList<double>? _initialRange;
    private double _dragOrigin;

    internal bool IsDragging => _dragPointer is not null;

    /// <inheritdoc />
    protected override void OnPointerMoved(PointerEventArgs e)
    {
        base.OnPointerMoved(e);
        if (TemplatedParent is not Slider)
        {
            ContinueDrag(e);
        }
    }

    /// <inheritdoc />
    protected override void OnPointerCaptureLost(PointerCaptureLostEventArgs e)
    {
        if (TemplatedParent is not Slider)
        {
            NotifyCaptureLost(e);
        }
        base.OnPointerCaptureLost(e);
    }

    internal void NotifyCaptureLost(PointerCaptureLostEventArgs e)
    {
        if (e.Pointer == _dragPointer)
        {
            CancelDrag();
        }
    }

    internal void ValidateDrag(AvaloniaObject owner, AvaloniaProperty property)
    {
        if (_candidate is not { } candidate)
        {
            return;
        }

        if (property == IsEffectivelyEnabledProperty || property == IsRangeModeProperty ||
            property == OrientationProperty || property == IsDirectionReversedProperty ||
            property == FlowDirectionProperty || property == MinimumProperty || property == MaximumProperty ||
            property == DragValueUpdateModeProperty ||
            (candidate.HandleIndex is null && (property == IsRangeDragEnabledProperty || property == IsIncludedProperty)))
        {
            CancelDrag();
            return;
        }

        if (candidate.RangeValues is not { } range)
        {
            return;
        }

        if (property == RangeValuesProperty && range.Count != (owner.GetValue(RangeValuesProperty)?.Count ?? 2))
        {
            CancelDrag();
        }
        else if (property == DisabledHandleIndicesProperty)
        {
            var disabled = owner.GetValue(DisabledHandleIndicesProperty);
            if (candidate.HandleIndex is { } index
                    ? SliderRangeMath.IsHandleDisabled(disabled, index)
                    : SliderRangeMath.HasDisabledHandle(range.Count, disabled))
            {
                CancelDrag();
            }
        }
    }

    internal void BeginDrag(PointerPressedEventArgs e)
    {
        if (IsDragging || !IsEffectivelyEnabled || !e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
        {
            return;
        }

        var owner = TemplatedParent as Slider;
        var point = e.GetPosition(this);
        var value = ValueFromPoint(point);
        var thumb = e.Source as SliderThumb;
        var range = IsRangeMode ? RangeValues ?? ImmutableArray.Create(Minimum, Minimum) : null;
        if (thumb is null)
        {
            // Input over a disabled thumb is routed to the panel.
            foreach (var handle in _thumbs)
            {
                if (handle.Bounds.Contains(point) && !handle.IsEffectivelyEnabled)
                {
                    return;
                }
            }

            if (!IsRangeDragEnabled || !CanDragRangeTrackAt(point))
            {
                var mark = GetMarkForPosition(point);
                value = mark?.Value ?? value;
                var index = range is null
                    ? 0
                    : SliderRangeMath.FindNearestEnabledHandleIndex(range, DisabledHandleIndices, value);
                if ((uint)index >= (uint)_thumbs.Count)
                {
                    return;
                }
                thumb = _thumbs[index];
                if (mark is not null)
                {
                    thumb.Focus();
                    if (owner is not null)
                    {
                        owner.MoveHandle(index, owner.QuantizeDragValue(value));
                    }
                    return;
                }
            }
        }

        if (thumb is not null && (!thumb.IsEffectivelyEnabled || !_thumbs.Contains(thumb)))
        {
            return;
        }

        var onThumb = thumb?.Bounds.Contains(point) == true;
        _dragOwner = owner;
        _dragThumb = thumb;
        _dragOrigin = thumb is null ? value : onThumb ? value - GetThumbValue(thumb.HandleIndex) : 0;
        _initialRange = thumb is null || onThumb ? range : null;
        _dragPointer = e.Pointer;
        var initial = new SliderDragEventArgs(thumb?.HandleIndex, range is null ? Value : null, range);
        _candidate = initial;

        if (thumb is null || e.Source != thumb)
        {
            e.Pointer.Capture(owner is null ? this : owner);
            e.PreventGestureRecognition();
        }
        if (thumb is not null)
        {
            ToolTip.SetIsCustomShowAndHide(thumb, true);
            thumb.Focus();
        }
        if (owner is null)
        {
            OnDragStarted(initial);
        }
        else
        {
            owner.NotifyDragStarted(initial, e.GetPosition(owner));
        }
        if (thumb is not null && !onThumb && _candidate == initial)
        {
            PreviewHandle(thumb, Quantize(value));
        }
    }

    internal void ContinueDrag(PointerEventArgs e)
    {
        if (e.Pointer != _dragPointer || _candidate is not { } previous)
        {
            return;
        }

        var position = ValueFromPoint(e.GetPosition(this));
        if (_dragThumb is { } thumb)
        {
            var value = Quantize(position - _dragOrigin);
            if (_initialRange is { } initial && value != initial[thumb.HandleIndex])
            {
                // Resolve overlapping handles once. A later collision must not push a neighbour.
                var index = thumb.HandleIndex;
                var step = value > initial[index] ? 1 : -1;
                while ((uint)(index + step) < (uint)initial.Count && initial[index + step] == initial[index])
                {
                    index += step;
                }
                _initialRange = null;
                if (index != thumb.HandleIndex && _thumbs[index].IsEffectivelyEnabled)
                {
                    ToolTip.SetIsCustomShowAndHide(thumb, false);
                    ToolTip.SetIsOpen(thumb, false);
                    thumb = _thumbs[index];
                    _dragThumb = thumb;
                    ToolTip.SetIsCustomShowAndHide(thumb, true);
                    thumb.Focus();
                }
            }
            PreviewHandle(thumb, value);
        }
        else if (_initialRange is { } range)
        {
            var offset = Quantize(range[0] + (position - _dragOrigin)) - range[0];
            offset = Math.Clamp(offset, Minimum - range[0], Maximum - range[^1]);
            if (previous.RangeValues![0] != range[0] + offset)
            {
                var next = SliderRangeMath.ApplyTrackOffset(range, DisabledHandleIndices, offset, Minimum, Maximum);
                PublishCandidate(new SliderDragEventArgs(null, null, next));
            }
        }
    }

    private double Quantize(double value) => _dragOwner?.QuantizeDragValue(value) ?? Math.Clamp(value, Minimum, Maximum);

    private void PreviewHandle(SliderThumb thumb, double value)
    {
        if (_candidate is not { } previous || !double.IsFinite(value))
        {
            return;
        }

        var index = thumb.HandleIndex;
        if (previous.RangeValues is { } range)
        {
            var next = SliderRangeMath.MoveHandle(range, DisabledHandleIndices, index, value, Minimum, Maximum);
            if (!ReferenceEquals(next, range))
            {
                PublishCandidate(new SliderDragEventArgs(index, null, next));
            }
        }
        else if (previous.Value != value)
        {
            PublishCandidate(new SliderDragEventArgs(index, value, null));
        }
    }

    private void PublishCandidate(SliderDragEventArgs candidate)
    {
        _candidate = candidate;
        if (DragValueUpdateMode == DragValueUpdateMode.Continuous)
        {
            Commit(candidate);
        }
        if (_candidate != candidate)
        {
            return;
        }
        RefreshPreview(_dragOwner, candidate.HandleIndex);
        if (_dragOwner is { } owner)
        {
            owner.NotifyDragPreviewChanged(candidate);
        }
        else
        {
            OnDragPreviewChanged(candidate);
        }
    }

    private void RefreshPreview(Slider? owner, int? index)
    {
        InvalidateArrange();
        if (owner is null)
        {
            return;
        }
        if (index is { } i && (uint)i < (uint)_thumbs.Count)
        {
            owner.UpdateTip(_thumbs[i]);
        }
        else
        {
            foreach (var thumb in _thumbs)
            {
                owner.UpdateTip(thumb);
            }
        }
    }

    private void Commit(SliderDragEventArgs candidate)
    {
        if (candidate.RangeValues is { } range)
        {
            AvaloniaObject target = _dragOwner is null ? this : _dragOwner;
            target.SetCurrentValue(RangeValuesProperty, range);
        }
        else if (candidate.Value is { } value)
        {
            if (_dragOwner is { } owner)
            {
                owner.SetSliderValue(value);
            }
            else
            {
                SetCurrentValue(ValueProperty, value);
            }
        }
    }

    internal void ReleaseDrag(PointerReleasedEventArgs e)
    {
        if (e.Pointer == _dragPointer && e.InitialPressMouseButton == MouseButton.Left)
        {
            if (_dragThumb is { } thumb && !new Rect(thumb.Bounds.Size).Contains(e.GetPosition(thumb)))
            {
                ToolTip.SetIsOpen(thumb, false);
            }
            EndDrag(isCanceled: false);
        }
    }

    internal void CancelDrag() => EndDrag(isCanceled: true);

    private void EndDrag(bool isCanceled)
    {
        if (_candidate is not { } candidate)
        {
            return;
        }

        var pointer = _dragPointer;
        var owner = _dragOwner;
        var thumb = _dragThumb;
        _candidate = null;
        _dragPointer = null;
        _dragThumb = null;
        _initialRange = null;
        if (thumb is not null)
        {
            ToolTip.SetIsCustomShowAndHide(thumb, false);
            if (isCanceled)
            {
                ToolTip.SetIsOpen(thumb, false);
            }
        }
        if (!isCanceled && DragValueUpdateMode == DragValueUpdateMode.OnRelease)
        {
            Commit(candidate);
        }
        _dragOwner = null;
        if (isCanceled && pointer is not null && (pointer.Captured == this ||
            (owner is not null && pointer.Captured == owner) ||
            (pointer.Captured is SliderThumb captured && _thumbs.Contains(captured))))
        {
            pointer.Capture(null);
        }
        RefreshPreview(owner, candidate.HandleIndex);
        var completed = new SliderDragCompletedEventArgs(candidate, isCanceled);
        if (owner is null)
        {
            OnDragCompleted(completed);
        }
        else
        {
            owner.NotifyDragCompleted(completed);
        }
    }
}
