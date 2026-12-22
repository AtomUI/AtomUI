using System.Collections;
using AtomUI.Animations;
using AtomUI.Controls;
using AtomUI.Utils;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Threading;
using Avalonia.VisualTree;

namespace AtomUI.Desktop.Controls;

// A press belongs to its host, even if a captured pointer crosses another tab. The
// host creates this tracker on first input and cancels it before replacing its parts.
internal sealed class TabInteraction
{
    private DispatcherTimer? _autoScrollTimer;
    private Control? _pendingContainer;
    private IPointer? _pendingPointer;
    private Control? _container;
    private IPointer? _pointer;
    private object? _item;
    private object? _selectedItem;
    private int _oldIndex = TabReorderHelper.InvalidIndex;
    private int _targetIndex = TabReorderHelper.InvalidIndex;
    private Point _startPointerRootPosition;
    private double _pointerAnchorPrimary;
    private bool _isDragging;
    private TransitionSuppressionScope? _indicatorSuppression;
    private bool _isIndicatorRefreshDeferred;
    private readonly Dictionary<Control, ITransform?> _originalTransforms = new();
    private readonly Dictionary<Control, int> _originalZIndexes = new();
    private readonly Dictionary<Control, Vector> _previewOffsets = new();
    private int _autoScrollDirection;
    private Point _lastPointerRootPosition;
    private const double AutoScrollEdgeThickness = 24;
    private const double AutoScrollStep = 16;
    private static readonly TimeSpan AutoScrollInterval = TimeSpan.FromMilliseconds(16);

    private readonly SelectingItemsControl _owner;
    private Dock TabStripPlacement => _owner.GetValue(AbstractTabControl.TabStripPlacementProperty);

    internal TabInteraction(SelectingItemsControl owner)
    {
        _owner = owner;
        owner.AddHandler(InputElement.PointerMovedEvent, HandleTabReorderPointerMoved, RoutingStrategies.Tunnel, handledEventsToo: true);
        owner.AddHandler(InputElement.PointerReleasedEvent, HandleTabReorderPointerReleased, RoutingStrategies.Tunnel, handledEventsToo: true);
        owner.AddHandler(InputElement.PointerCaptureLostEvent, HandleTabReorderPointerCaptureLost, RoutingStrategies.Tunnel | RoutingStrategies.Bubble, handledEventsToo: true);
    }

    internal void Press(Control tab, PointerPressedEventArgs args, TabActivationTrigger trigger, bool canReorder)
    {
        Cancel();
        if (args.Properties.PointerUpdateKind != PointerUpdateKind.LeftButtonPressed ||
            !tab.IsEffectivelyEnabled || IsPointerFromEmbeddedButton(tab, args.Source as Visual))
        {
            return;
        }

        if (trigger == TabActivationTrigger.PointerReleased)
        {
            _pendingContainer = tab;
            _pendingPointer = args.Pointer;
        }

        if (!canReorder || _owner.ItemCount < 2 ||
            !TabReorderHelper.TryResolveItemsList(_owner, out var list) || !TabReorderHelper.CanMoveItems(list))
        {
            return;
        }

        var oldIndex = _owner.IndexFromContainer(tab);
        if (!TabReorderHelper.IsValidIndex(oldIndex, list.Count))
        {
            return;
        }

        var pointerRootPosition = TabReorderHelper.GetPointerRootPosition(_owner, args);
        if (!TabReorderHelper.TryGetPointerAnchorPrimary(
                _owner,
                TabStripPlacement,
                tab,
                pointerRootPosition,
                out var pointerAnchorPrimary))
        {
            return;
        }

        _container = tab;
        _pointer = args.Pointer;
        _item = list[oldIndex];
        _selectedItem = _owner.SelectedItem;
        _oldIndex = oldIndex;
        _targetIndex = oldIndex;
        _startPointerRootPosition = pointerRootPosition;
        _lastPointerRootPosition = pointerRootPosition;
        _pointerAnchorPrimary = pointerAnchorPrimary;
    }

    internal void CaptureForReorder(Control tab, PointerPressedEventArgs args)
    {
        if (_container != tab || _pointer != args.Pointer)
        {
            return;
        }

        args.Pointer.Capture(tab);
    }

    internal static bool IsPointerFromEmbeddedButton(Control tabItem, Visual? source)
    {
        for (var current = source; current is not null && current != tabItem; current = current.GetVisualParent())
        {
            if (current is Avalonia.Controls.Button)
            {
                return true;
            }
        }

        return false;
    }

    internal bool IsPendingRelease(Visual selectable, PointerEventArgs args)
    {
        if (selectable is not Control tabItem ||
            _pendingContainer != tabItem ||
            _pendingPointer != args.Pointer)
        {
            return false;
        }

        var position = args.GetPosition(tabItem);
        return new Rect(default, tabItem.Bounds.Size).Contains(position);
    }

    internal void EndActivation(IPointer pointer)
    {
        if (_pendingPointer == pointer)
        {
            ClearPendingTabActivation();
        }
    }

    private void ClearPendingTabActivation()
    {
        _pendingContainer = null;
        _pendingPointer = null;
    }

    private void UpdateTabReorderTarget(Point pointerRootPosition)
    {
        _lastPointerRootPosition = pointerRootPosition;
        ResolveTabReorderTarget(pointerRootPosition);
        UpdateAutoScroll(pointerRootPosition);
    }

    private void ResolveTabReorderTarget(Point pointerRootPosition)
    {
        if (_container is null)
        {
            return;
        }

        _targetIndex = TabReorderHelper.GetInsertionIndex(
            _owner,
            TabStripPlacement,
            _container,
            pointerRootPosition,
            _pointerAnchorPrimary,
            _oldIndex);
        SetIndicatorTransitionSuppressed(IsSelectedTabReorderContainerDragging());
        TabReorderHelper.ApplyLivePreview(
            _owner,
            TabStripPlacement,
            _container,
            pointerRootPosition,
            _pointerAnchorPrimary,
            _oldIndex,
            _targetIndex,
            _originalTransforms,
            _originalZIndexes,
            _previewOffsets);
        NotifyTabReorderPreviewChanged();
    }

    private void ClearTabReorderLivePreview()
    {
        TabReorderHelper.ClearLivePreview(
            _originalTransforms,
            _originalZIndexes,
            _previewOffsets);
    }

    internal double GetPreviewOffset(Control container)
    {
        if (!_previewOffsets.TryGetValue(container, out var offset))
        {
            return 0;
        }

        return TabReorderHelper.IsHorizontal(TabStripPlacement) ? offset.X : offset.Y;
    }

    internal bool IsIndicatorRefreshDeferred => _isIndicatorRefreshDeferred;

    private void NotifyTabReorderPreviewChanged()
    {
        if (_owner is TabControl control)
        {
            control.NotifyTabReorderPreviewChanged();
        }
        else if (_owner is TabStrip strip)
        {
            strip.NotifyTabReorderPreviewChanged();
        }
    }

    private void UpdateAutoScroll(Point pointerRootPosition)
    {
        var direction = GetAutoScrollDirection(pointerRootPosition);
        if (direction == 0)
        {
            StopAutoScroll();
            return;
        }

        _autoScrollDirection = direction;
        if (ScrollTabReorderViewport())
        {
            ResolveTabReorderTarget(pointerRootPosition);
        }
        StartAutoScroll();
    }

    private int GetAutoScrollDirection(Point pointerRootPosition)
    {
        var viewer = _owner is BaseTabControl control ? control.HeaderScrollViewer : ((BaseTabStrip)_owner).HeaderScrollViewer;
        if (viewer is null)
        {
            return 0;
        }

        var scrollViewerOffset = TabReorderHelper.TranslateToRoot(_owner, viewer, default);
        if (scrollViewerOffset is null)
        {
            return 0;
        }

        var scrollViewerBounds = new Rect(scrollViewerOffset.Value, viewer.Bounds.Size);
        if (!scrollViewerBounds.Contains(pointerRootPosition))
        {
            return 0;
        }

        var isHorizontal = TabReorderHelper.IsHorizontal(TabStripPlacement);
        var offset       = isHorizontal ? viewer.Offset.X : viewer.Offset.Y;
        var extent       = isHorizontal ? viewer.Extent.Width : viewer.Extent.Height;
        var viewport     = isHorizontal ? viewer.Viewport.Width : viewer.Viewport.Height;
        var maxOffset    = Math.Max(0, extent - viewport);
        if (maxOffset <= 0)
        {
            return 0;
        }

        if (isHorizontal)
        {
            if (pointerRootPosition.X <= scrollViewerBounds.Left + AutoScrollEdgeThickness && offset > 0)
            {
                return -1;
            }

            if (pointerRootPosition.X >= scrollViewerBounds.Right - AutoScrollEdgeThickness && offset < maxOffset)
            {
                return 1;
            }
        }
        else
        {
            if (pointerRootPosition.Y <= scrollViewerBounds.Top + AutoScrollEdgeThickness && offset > 0)
            {
                return -1;
            }

            if (pointerRootPosition.Y >= scrollViewerBounds.Bottom - AutoScrollEdgeThickness && offset < maxOffset)
            {
                return 1;
            }
        }

        return 0;
    }

    private void StartAutoScroll()
    {
        if (_autoScrollTimer is not null)
        {
            return;
        }
        _autoScrollTimer = new DispatcherTimer
        {
            Interval = AutoScrollInterval
        };
        _autoScrollTimer.Tick += HandleAutoScrollTimerTick;
        _autoScrollTimer.Start();
    }

    private void StopAutoScroll()
    {
        _autoScrollDirection = 0;
        if (_autoScrollTimer is null)
        {
            return;
        }

        _autoScrollTimer.Stop();
        _autoScrollTimer.Tick -= HandleAutoScrollTimerTick;
        _autoScrollTimer = null;
    }

    private void HandleAutoScrollTimerTick(object? sender, EventArgs args)
    {
        if (!_isDragging || _pointer is null || _container is not { IsEffectivelyEnabled: true, IsEffectivelyVisible: true })
        {
            StopAutoScroll();
            return;
        }

        if (ScrollTabReorderViewport())
        {
            ResolveTabReorderTarget(_lastPointerRootPosition);
        }
        else
        {
            StopAutoScroll();
        }
    }

    private bool ScrollTabReorderViewport()
    {
        var viewer = _owner is BaseTabControl control ? control.HeaderScrollViewer : ((BaseTabStrip)_owner).HeaderScrollViewer;
        if (viewer is null || _autoScrollDirection == 0)
        {
            return false;
        }

        var isHorizontal = TabReorderHelper.IsHorizontal(TabStripPlacement);
        var offset       = viewer.Offset;
        var maxOffset = isHorizontal
            ? Math.Max(0, viewer.Extent.Width - viewer.Viewport.Width)
            : Math.Max(0, viewer.Extent.Height - viewer.Viewport.Height);
        var currentOffset = isHorizontal ? offset.X : offset.Y;
        var nextOffset = Math.Clamp(
            currentOffset + _autoScrollDirection * AutoScrollStep,
            0,
            maxOffset);
        if (MathUtils.AreClose(nextOffset, currentOffset))
        {
            return false;
        }

        viewer.Offset = isHorizontal
            ? new Vector(nextOffset, offset.Y)
            : new Vector(offset.X, nextOffset);
        return true;
    }

    private bool UpdateTabReorderDrag(Point pointerRootPosition)
    {
        if (!_isDragging)
        {
            var delta             = pointerRootPosition - _startPointerRootPosition;
            var manhattanDistance = Math.Abs(delta.X) + Math.Abs(delta.Y);
            if (manhattanDistance <= Constants.DragThreshold)
            {
                return false;
            }

            _isDragging = true;
            SetTabReorderContainerDragging(true);
            _owner.LayoutUpdated += HandleTabReorderLayoutUpdated;
            ClearPendingTabActivation();
        }

        UpdateTabReorderTarget(pointerRootPosition);
        return true;
    }

    private void HandleTabReorderLayoutUpdated(object? sender, EventArgs args)
    {
        if (!_isDragging || _container is null)
        {
            return;
        }

        ResolveTabReorderTarget(_lastPointerRootPosition);
    }

    private bool UpdateActiveTabReorder(PointerEventArgs args)
    {
        if (_container is null || _pointer != args.Pointer)
        {
            return false;
        }

        return UpdateTabReorderDrag(TabReorderHelper.GetPointerRootPosition(_owner, args));
    }

    private void HandleTabReorderPointerMoved(object? sender, PointerEventArgs args)
    {
        if (UpdateActiveTabReorder(args))
        {
            args.Handled = true;
        }
    }

    private void HandleTabReorderPointerReleased(object? sender, PointerReleasedEventArgs args)
    {
        if (CompleteActiveTabReorder(args))
        {
            args.Handled = true;
        }
    }

    private void HandleTabReorderPointerCaptureLost(object? sender, PointerCaptureLostEventArgs args)
    {
        if (_pointer == args.Pointer &&
            (ReferenceEquals(args.Source, _owner) || ReferenceEquals(args.Source, _container)))
        {
            ClearTabReorder(releasePointer: false);
        }

        EndActivation(args.Pointer);
    }

    private bool CompleteActiveTabReorder(PointerReleasedEventArgs args)
    {
        if (_container is null || _pointer != args.Pointer)
        {
            return false;
        }

        UpdateTabReorderDrag(TabReorderHelper.GetPointerRootPosition(_owner, args));

        var shouldHandle = _isDragging;
        var reorderCommitted = false;
        try
        {
            if (_isDragging)
            {
                _isIndicatorRefreshDeferred = true;
                SetIndicatorTransitionSuppressed(true);
                reorderCommitted = CommitTabReorder();
                if (!reorderCommitted)
                {
                    RestoreSelectionAfterCanceledReorder();
                }
            }
        }
        finally
        {
            ClearTabReorder(releasePointer: true, deferIndicatorRefresh: reorderCommitted);
        }
        return shouldHandle;
    }

    private bool CommitTabReorder()
    {
        if (_container is not { IsEffectivelyEnabled: true, IsEffectivelyVisible: true } ||
            !TabReorderHelper.TryResolveItemsList(_owner, out var list) || !TabReorderHelper.CanMoveItems(list))
        {
            return false;
        }

        var oldIndex = TabReorderHelper.FindItemIndex(list, _item, _oldIndex);
        if (!TabReorderHelper.IsValidIndex(oldIndex, list.Count))
        {
            return false;
        }

        var newIndex = TabReorderHelper.NormalizeTargetIndex(oldIndex, _targetIndex, list.Count);
        if (!TabReorderHelper.IsValidIndex(newIndex, list.Count) || newIndex == oldIndex)
        {
            return false;
        }

        var draggedContainer = _container;
        var item = _item;
        var selectedItem = _selectedItem;
        var reordering = _owner is BaseTabControl ? BaseTabControl.TabReorderingEvent : BaseTabStrip.TabReorderingEvent;
        var reorderingArgs = new TabReorderingEventArgs(reordering, item, oldIndex, newIndex);
        if (!TabReorderHelper.RaiseReorderingEvent(_owner, list, reorderingArgs) ||
            !ReferenceEquals(_container, draggedContainer))
        {
            return false;
        }

        TabReorderHelper.MoveItem(list, oldIndex, newIndex);
        RestoreSelectionAfterReorder(list, selectedItem);
        if (_owner is BaseTabControl control)
        {
            control.RefreshReorderedContent();
        }

        var reordered = _owner is BaseTabControl ? BaseTabControl.TabReorderedEvent : BaseTabStrip.TabReorderedEvent;
        var reorderedArgs = new TabReorderedEventArgs(reordered, item, oldIndex, newIndex);
        _owner.RaiseEvent(reorderedArgs);
        return true;
    }

    private void RestoreSelectionAfterReorder(IList list, object? selectedItem)
    {
        if (selectedItem is null)
        {
            return;
        }

        var selectedIndex = TabReorderHelper.FindItemIndex(list, selectedItem, _owner.SelectedIndex);
        if (TabReorderHelper.IsValidIndex(selectedIndex, list.Count))
        {
            _owner.SelectedIndex = selectedIndex;
        }
    }

    private void RestoreSelectionAfterCanceledReorder()
    {
        if (!TabReorderHelper.TryResolveItemsList(_owner, out var list))
        {
            return;
        }

        RestoreSelectionAfterReorder(list, _selectedItem);
    }

    internal void Cancel()
    {
        ClearPendingTabActivation();
        if (_container is not null || _isIndicatorRefreshDeferred)
        {
            ClearTabReorder(releasePointer: true);
        }
    }

    private void ClearTabReorder(bool releasePointer, bool deferIndicatorRefresh = false)
    {
        var pointer       = _pointer;
        var captureTarget = _container;

        _owner.LayoutUpdated -= HandleIndicatorRefreshLayoutUpdated;
        SetTabReorderContainerDragging(false);

        _container = null;
        _pointer = null;
        _item = null;
        _selectedItem = null;
        _oldIndex = TabReorderHelper.InvalidIndex;
        _targetIndex = TabReorderHelper.InvalidIndex;
        _isDragging = false;
        _startPointerRootPosition = default;
        _lastPointerRootPosition = default;
        _pointerAnchorPrimary = 0;
        _owner.LayoutUpdated -= HandleTabReorderLayoutUpdated;
        ClearTabReorderLivePreview();
        if (deferIndicatorRefresh && _isIndicatorRefreshDeferred)
        {
            // The committed order is reflected by container bounds on the next layout.
            _owner.LayoutUpdated += HandleIndicatorRefreshLayoutUpdated;
        }
        else
        {
            CompleteIndicatorRefresh();
        }
        StopAutoScroll();

        if (releasePointer &&
            pointer is not null &&
            (ReferenceEquals(pointer.Captured, _owner) || ReferenceEquals(pointer.Captured, captureTarget)))
        {
            pointer.Capture(null);
        }
    }

    private void HandleIndicatorRefreshLayoutUpdated(object? sender, EventArgs args)
    {
        _owner.LayoutUpdated -= HandleIndicatorRefreshLayoutUpdated;
        CompleteIndicatorRefresh();
    }

    private void CompleteIndicatorRefresh()
    {
        _isIndicatorRefreshDeferred = false;
        try
        {
            NotifyTabReorderPreviewChanged();
        }
        finally
        {
            SetIndicatorTransitionSuppressed(false);
        }
    }

    private void SetTabReorderContainerDragging(bool isDragging)
    {
        if (_container is TabItem item)
        {
            item.SetTabReorderDragging(isDragging);
        }
        else if (_container is TabStripItem stripItem)
        {
            stripItem.SetTabReorderDragging(isDragging);
        }
    }

    private bool IsSelectedTabReorderContainerDragging()
    {
        return _isDragging &&
               _container is not null &&
               _owner.SelectedItem is not null &&
               ReferenceEquals(_owner.ContainerFromItem(_owner.SelectedItem), _container);
    }

    private void SetIndicatorTransitionSuppressed(bool isSuppressed)
    {
        if (isSuppressed)
        {
            _indicatorSuppression ??= new TransitionSuppressionScope(_owner);
        }
        else
        {
            var suppression = _indicatorSuppression;
            _indicatorSuppression = null;
            suppression?.Dispose();
        }
    }
}
