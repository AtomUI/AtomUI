using System.Collections.Specialized;
using AtomUI.Controls;
using AtomUI.Media;
using AtomUI.Utils;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls;

internal class CardActionPanel : TemplatedControl
{
    #region 公共属性定义

    public static readonly StyledProperty<bool> IsMotionEnabledProperty =
        MotionAwareControlProperty.IsMotionEnabledProperty.AddOwner<CardActionPanel>();

    public bool IsMotionEnabled
    {
        get => GetValue(IsMotionEnabledProperty);
        set => SetValue(IsMotionEnabledProperty, value);
    }

    #endregion

    private UniformGrid? _uniformGrid;
    private IPen? _borderPen;

    static CardActionPanel()
    {
        AffectsRender<CardActionPanel>(
            BackgroundProperty,
            CornerRadiusProperty,
            BorderBrushProperty,
            BorderThicknessProperty,
            UseLayoutRoundingProperty);
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property != TemplatedParentProperty)
        {
            return;
        }

        if (change.OldValue is Card previous)
        {
            previous.Actions.CollectionChanged -= HandleActionsChanged;
            _uniformGrid?.Children.Clear();
        }
        if (change.NewValue is Card owner)
        {
            owner.Actions.CollectionChanged += HandleActionsChanged;
            PopulateActions(owner);
        }
    }

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        _uniformGrid?.Children.Clear();
        _uniformGrid = e.NameScope.Find<UniformGrid>("PART_GridPanel");
        if (TemplatedParent is Card owner)
        {
            PopulateActions(owner);
        }
    }

    public override void Render(DrawingContext context)
    {
        // The background is painted here rather than by a template Border so the top border and the separators drawn
        // below stay above it (children render above Render output); only the bottom corners follow the Card.
        if (Background is { } background)
        {
            var radius = new CornerRadius(0, 0, CornerRadius.BottomRight, CornerRadius.BottomLeft);
            context.DrawRectangle(background, null, new RoundedRect(new Rect(Bounds.Size), radius));
        }

        var lineWidth = BorderUtils.BuildRenderScaleAwareThickness(this, BorderThickness.Left);
        PenUtils.TryModifyOrCreate(ref _borderPen, BorderBrush, lineWidth);
        if (_borderPen is null)
        {
            return;
        }
        {
            var startPoint = new Point(0, lineWidth / 2);
            var endPoint   = new Point(Bounds.Width, lineWidth / 2);
            context.DrawLine(_borderPen, startPoint, endPoint);
        }
        if (_uniformGrid is not { } grid)
        {
            return;
        }

        for (var i = 0; i < grid.Children.Count - 1; i++)
        {
            var action     = grid.Children[i];
            var offsetX    = action.Bounds.TopRight.X;
            var offsetY    = lineWidth / 2;
            var deltaY     = action.Bounds.Height * 0.2;
            var startPoint = new Point(offsetX, offsetY + deltaY);
            var endPoint   = new Point(offsetX, offsetY + action.Bounds.Height - deltaY);

            context.DrawLine(_borderPen, startPoint, endPoint);
        }
    }

    private void PopulateActions(Card owner)
    {
        if (_uniformGrid is { } grid)
        {
            grid.SetCurrentValue(UniformGrid.ColumnsProperty, owner.Actions.Count);
            grid.Children.AddRange(owner.Actions);
            InvalidateVisual();
        }
    }

    private void HandleActionsChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        if (_uniformGrid is not { } grid || TemplatedParent is not Card owner)
        {
            return;
        }

        var children = grid.Children;
        switch (e.Action)
        {
            case NotifyCollectionChangedAction.Add:
                ControlCollectionChangedUtils.InsertControls(children, e.NewStartingIndex, e.NewItems!);
                break;
            case NotifyCollectionChangedAction.Remove:
                children.RemoveRange(e.OldStartingIndex, e.OldItems!.Count);
                break;
            case NotifyCollectionChangedAction.Replace:
                for (var i = 0; i < e.NewItems!.Count; ++i)
                {
                    children[e.NewStartingIndex + i] = (Control)e.NewItems[i]!;
                }
                break;
            case NotifyCollectionChangedAction.Move:
                children.MoveRange(e.OldStartingIndex, e.OldItems!.Count, e.NewStartingIndex);
                break;
            case NotifyCollectionChangedAction.Reset:
                children.Clear();
                children.AddRange(owner.Actions);
                break;
        }
        grid.SetCurrentValue(UniformGrid.ColumnsProperty, children.Count);
        InvalidateVisual();
    }
}
