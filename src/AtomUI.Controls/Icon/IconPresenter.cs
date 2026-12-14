using System.Reactive.Disposables;
using AtomUI.Reflection;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Media;
using Avalonia.Metadata;

namespace AtomUI.Controls;

using IconControl = Icon;

/// <summary>
/// Hosts one <see cref="PathIcon" /> as its only child and gives it the presenter's size and brush.
/// </summary>
public class IconPresenter : Control
{
    #region 公共属性定义
    /// <summary>
    /// Identifies the <see cref="IconPresenter.Icon" /> property.
    /// </summary>
    public static readonly StyledProperty<PathIcon?> IconProperty =
        AvaloniaProperty.Register<IconPresenter, PathIcon?>(nameof(Icon));
    
    /// <summary>
    /// Identifies the <see cref="IconPresenter.IconBrush" /> property.
    /// </summary>
    public static readonly StyledProperty<IBrush?> IconBrushProperty =
        AvaloniaProperty.Register<IconPresenter, IBrush?>(nameof(IconBrush));
    
    /// <summary>
    /// The icon shown as the presenter's only visual and logical child.
    /// </summary>
    /// <value>
    /// Set on the presenter; in XAML it is the content of the presenter. Assigning another icon removes the
    /// previous one. <see langword="null" /> leaves the presenter without an icon.
    /// </value>
    [Content]
    public PathIcon? Icon
    {
        get => GetValue(IconProperty);
        set => SetValue(IconProperty, value);
    }
    
    /// <summary>
    /// The brush the displayed icon is painted with.
    /// </summary>
    /// <value>
    /// Set on the presenter. For an <see cref="AtomUI.Controls.Icon" /> it becomes the stroke, fill,
    /// secondary-layer and fallback brushes; for any other <see cref="PathIcon" /> it becomes the foreground.
    /// When no value is set, the control theme supplies the <c>ColorIconHover</c> token color.
    /// </value>
    public IBrush? IconBrush
    {
        get => GetValue(IconBrushProperty);
        set => SetValue(IconBrushProperty, value);
    }
    
    #endregion
    
    private CompositeDisposable? _disposables;
    
    static IconPresenter()
    {
        AffectsMeasure<IconPresenter>(IconProperty);
        AffectsRender<IconPresenter>(IconBrushProperty);
        IconProperty.Changed.AddClassHandler<IconPresenter>((x, e) => x.HandleIconChanged(e));
    }
    
    /// <summary>
    /// Restores the current icon's size and brush bindings after a detach. The first attachment keeps the
    /// bindings created when the icon was assigned. Overrides must call the base method.
    /// </summary>
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        if (_disposables is null && Icon is { } icon)
        {
            ConfigureIcon(icon);
        }
    }

    /// <summary>
    /// Disposes the bindings that give the current icon the presenter's size and brush when the presenter is
    /// detached from the visual tree. An override has to call the base member to release them.
    /// </summary>
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnDetachedFromVisualTree(e);
        _disposables?.Dispose();
        _disposables = null;
    }

    private void HandleIconChanged(AvaloniaPropertyChangedEventArgs change)
    {
        if (change.OldValue is PathIcon oldChild)
        {
            _disposables?.Dispose();
            _disposables = null;
            ((ISetLogicalParent)oldChild).SetParent(null);
            LogicalChildren.Remove(oldChild);
            VisualChildren.Remove(oldChild);

            // The first icon may inherit the outer template owner during template construction.
            // Removing it from both trees leaves that reference intact.
            if (oldChild.TemplatedParent is { } owner && ReferenceEquals(owner, TemplatedParent))
            {
                oldChild.SetTemplatedParent(null);
            }
        }

        if (change.NewValue is PathIcon pathIcon)
        {
            AddIcon(pathIcon);
        }
    }

    private void AddIcon(PathIcon pathIcon)
    {
        ConfigureIcon(pathIcon);
        ((ISetLogicalParent)pathIcon).SetParent(null);
        pathIcon.SetVisualParent(null);
        VisualChildren.Add(pathIcon);
        LogicalChildren.Add(pathIcon);
    }

    private void ConfigureIcon(PathIcon pathIcon)
    {
        // A ControlTheme cannot target the caller-supplied icon as a template part. These bindings
        // belong to the current child and are released on replacement or visual detachment.
        var bindings = new CompositeDisposable(pathIcon is Icon ? 7 : 3);
        _disposables = bindings;
        bindings.Add(pathIcon.Bind(WidthProperty, this.GetObservable(WidthProperty)));
        bindings.Add(pathIcon.Bind(HeightProperty, this.GetObservable(HeightProperty)));

        // Share one source across all brush slots. Template priority preserves local icon brushes.
        var brush = this.GetObservable(IconBrushProperty);
        if (pathIcon is Icon icon)
        {
            bindings.Add(icon.Bind(IconControl.StrokeBrushProperty, brush, BindingPriority.Template));
            bindings.Add(icon.Bind(IconControl.FillBrushProperty, brush, BindingPriority.Template));
            bindings.Add(icon.Bind(IconControl.SecondaryStrokeBrushProperty, brush, BindingPriority.Template));
            bindings.Add(icon.Bind(IconControl.SecondaryFillBrushProperty, brush, BindingPriority.Template));
            bindings.Add(icon.Bind(IconControl.FallbackBrushProperty, brush, BindingPriority.Template));
        }
        else
        {
            bindings.Add(pathIcon.Bind(PathIcon.ForegroundProperty, brush, BindingPriority.Template));
        }
    }
}
