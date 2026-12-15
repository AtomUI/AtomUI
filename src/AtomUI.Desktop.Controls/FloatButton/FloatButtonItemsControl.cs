using System.Collections.Specialized;
using AtomUI.Controls;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;
using Avalonia.LogicalTree;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls;

using ControlList = Avalonia.Controls.Controls;

internal class FloatButtonItemsControl : TemplatedControl
{
    #region 公共属性定义
    
    public static readonly StyledProperty<FloatButtonShape> ShapeProperty =
        FloatButton.ShapeProperty.AddOwner<FloatButtonItemsControl>();
    
    public static readonly StyledProperty<BoxShadows> BoxShadowProperty =
        Border.BoxShadowProperty.AddOwner<FloatButtonItemsControl>();
    
    public static readonly StyledProperty<Orientation> OrientationProperty =
        StackPanel.OrientationProperty.AddOwner<FloatButtonItemsControl>();
    
    public static readonly StyledProperty<FloatButtonGroupMenuPlacement> MenuPlacementProperty =
        FloatButtonGroup.MenuPlacementProperty.AddOwner<FloatButtonItemsControl>();

    public static readonly StyledProperty<bool> IsTriggerModeProperty =
        AvaloniaProperty.Register<FloatButtonItemsControl, bool>(nameof(IsTriggerMode));
    
    public FloatButtonShape Shape
    {
        get => GetValue(ShapeProperty);
        set => SetValue(ShapeProperty, value);
    }
    
    public BoxShadows BoxShadow
    {
        get => GetValue(BoxShadowProperty);
        set => SetValue(BoxShadowProperty, value);
    }
    
    public Orientation Orientation
    {
        get => GetValue(OrientationProperty);
        set => SetValue(OrientationProperty, value);
    }
    
    public FloatButtonGroupMenuPlacement MenuPlacement
    {
        get => GetValue(MenuPlacementProperty);
        set => SetValue(MenuPlacementProperty, value);
    }
    
    public bool IsTriggerMode
    {
        get => GetValue(IsTriggerModeProperty);
        set => SetValue(IsTriggerModeProperty, value);
    }
    
    #endregion

    #region 内部协作 API

    internal StackPanel? ItemsLayout { get; private set; }

    internal static void ApplyChange(ControlList target, ControlList source, NotifyCollectionChangedEventArgs args)
    {
        switch (args.Action)
        {
            case NotifyCollectionChangedAction.Add:
                ControlCollectionChangedUtils.InsertControls(target, args.NewStartingIndex, args.NewItems!);
                break;
            case NotifyCollectionChangedAction.Move:
                target.MoveRange(args.OldStartingIndex, args.OldItems!.Count, args.NewStartingIndex);
                break;
            case NotifyCollectionChangedAction.Remove:
                target.RemoveRange(args.OldStartingIndex, args.OldItems!.Count);
                break;
            case NotifyCollectionChangedAction.Replace:
                for (var i = 0; i < args.NewItems!.Count; ++i)
                {
                    target[args.NewStartingIndex + i] = (Control)args.NewItems[i]!;
                }
                break;
            case NotifyCollectionChangedAction.Reset:
                target.Clear();
                target.AddRange(source);
                break;
        }
    }

    #endregion

    private FloatButtonAppearanceBinding? _themeInputs;

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        ItemsLayout = e.NameScope.Find<StackPanel>("PART_ItemsLayout");
        if (TemplatedParent is FloatButtonGroup group)
        {
            group.AttachItemsLayout(this);
        }
    }

    protected override void OnAttachedToLogicalTree(LogicalTreeAttachmentEventArgs e)
    {
        base.OnAttachedToLogicalTree(e);
        _themeInputs = new FloatButtonAppearanceBinding(this);
    }

    protected override void OnDetachedFromLogicalTree(LogicalTreeAttachmentEventArgs e)
    {
        _themeInputs?.Dispose();
        _themeInputs = null;
        base.OnDetachedFromLogicalTree(e);
    }
}
