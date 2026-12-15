using AtomUI.Controls;
using AtomUI.Controls.Utils;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Avalonia.Media;
using Avalonia.Metadata;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// Displays a location path as a row of <see cref="BreadcrumbItem" /> containers, with a separator
/// between each adjacent pair; the last item has no separator.
/// An item that is not a <see cref="BreadcrumbItem" /> gets one generated. An item that implements
/// <see cref="IBreadcrumbItemData" /> can supply its own content, icon, separator and navigation data.
/// </summary>
public partial class Breadcrumb : ItemsControl, IMotionAwareControl
{
    #region 公共属性定义

    /// <summary>
    /// Identifies the <see cref="Separator" /> property.
    /// </summary>
    public static readonly StyledProperty<object?> SeparatorProperty =
        AvaloniaProperty.Register<Breadcrumb, object?>(
            nameof(Separator),
            defaultValue: DefaultSeparator
        );
    
    /// <summary>
    /// Identifies the <see cref="SeparatorTemplate" /> property.
    /// </summary>
    public static readonly StyledProperty<IDataTemplate?> SeparatorTemplateProperty =
        AvaloniaProperty.Register<Breadcrumb, IDataTemplate?>(nameof(SeparatorTemplate));

    /// <summary>
    /// Identifies the <see cref="IsMotionEnabled" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsMotionEnabledProperty =
        MotionAwareControlProperty.IsMotionEnabledProperty.AddOwner<Breadcrumb>();

    /// <summary>
    /// Content drawn as the separator between an item and the next one.
    /// </summary>
    /// <remarks>
    /// The value is applied to every item container and affects the separator that follows the item, so the
    /// last item is not affected. A separator set directly on an item, through
    /// <see cref="BreadcrumbItem.Separator" /> or <see cref="IBreadcrumbItemData.Separator" />, overrides this
    /// value. <see langword="null" /> leaves the separator without content.
    /// </remarks>
    [DependsOn(nameof(SeparatorTemplate))]
    public object? Separator
    {
        get => GetValue(SeparatorProperty);
        set => SetValue(SeparatorProperty, value);
    }
    
    /// <summary>
    /// Template that builds the separator between an item and the next one.
    /// </summary>
    /// <remarks>
    /// Like <see cref="Separator" />, it is applied to every item container and affects the separator that
    /// follows the item. A template set directly on an item, through
    /// <see cref="BreadcrumbItem.SeparatorTemplate" /> or <see cref="IBreadcrumbItemData.SeparatorTemplate" />,
    /// overrides it. When it is <see langword="null" />, the separator content is displayed without a
    /// template.
    /// </remarks>
    public IDataTemplate? SeparatorTemplate
    {
        get => GetValue(SeparatorTemplateProperty);
        set => SetValue(SeparatorTemplateProperty, value);
    }
    
    /// <summary>
    /// When <see langword="true" />, changes of an item's foreground and background colors are animated, for
    /// example when the pointer moves over an item.
    /// </summary>
    /// <remarks>
    /// The value applies to every item container. When it is not set, the theme supplies it from the
    /// <c>EnableMotion</c> design token.
    /// </remarks>
    public bool IsMotionEnabled
    {
        get => GetValue(IsMotionEnabledProperty);
        set => SetValue(IsMotionEnabledProperty, value);
    }

    #endregion

    #region 公共事件定义

    /// <summary>
    /// Occurs when an item that has a <see cref="BreadcrumbItem.NavigateUri" /> or a
    /// <see cref="BreadcrumbItem.NavigateContext" /> is clicked.
    /// </summary>
    /// <remarks>
    /// The event carries the clicked item and cannot be canceled. The system launcher receives the URI
    /// only if the item still belongs to this breadcrumb and the URI has not changed.
    /// </remarks>
    public event EventHandler<BreadcrumbNavigateEventArgs>? NavigateRequest;

    #endregion

    /// <summary>
    /// The default value of the <see cref="Separator" /> property.
    /// </summary>
    public const string DefaultSeparator = "/";

    #region 内部协作 API

    /// <summary>
    /// Raises <see cref="NavigateRequest" /> for an item that was clicked and has a navigation target.
    /// </summary>
    internal void NotifyNavigateRequest(BreadcrumbItem breadcrumbItem)
    {
        NavigateRequest?.Invoke(this, new BreadcrumbNavigateEventArgs(breadcrumbItem));
    }

    /// <summary>
    /// Adds a separator presenter to the logical children of the breadcrumb.
    /// </summary>
    internal void AttachSeparatorLogicalChild(Control presenter)
    {
        LogicalChildren.Add(presenter);
    }

    /// <summary>
    /// Removes a separator presenter from the logical children of the breadcrumb.
    /// </summary>
    internal void DetachSeparatorLogicalChild(Control presenter)
    {
        LogicalChildren.Remove(presenter);
    }

    #endregion

    private BorderRenderHelper? _borderRenderHelper;

    static Breadcrumb()
    {
        AffectsMeasure<Breadcrumb>(BorderThicknessProperty, PaddingProperty);
        AffectsRender<Breadcrumb>(BackgroundProperty,
            BorderBrushProperty,
            BorderThicknessProperty,
            CornerRadiusProperty);
    }

    /// <summary>
    /// Creates a container for a data item.
    /// </summary>
    protected override Control CreateContainerForItemOverride(object? item, int index, object? recycleKey)
    {
        return new BreadcrumbItem();
    }

    /// <summary>
    /// A <see cref="BreadcrumbItem" /> supplies its own container.
    /// </summary>
    protected override bool NeedsContainerOverride(object? item, int index, out object? recycleKey)
    {
        return NeedsContainer<BreadcrumbItem>(item, out recycleKey);
    }

    /// <summary>
    /// Applies the item data and owner defaults before calling <see cref="PrepareBreadcrumbItem" />.
    /// An item template receives the original data object.
    /// </summary>
    protected override void PrepareContainerForItemOverride(Control container, object? item, int index)
    {
        if (container is not BreadcrumbItem breadcrumbItem)
        {
            throw new ArgumentOutOfRangeException(nameof(container), "Expected a BreadcrumbItem.");
        }

        base.PrepareContainerForItemOverride(container, item, index);
        if (item is IBreadcrumbItemData data and not Visual)
        {
            if (ItemTemplate is null && DisplayMemberBinding is null)
            {
                breadcrumbItem.SetCurrentValue(BreadcrumbItem.ContentProperty, data.Content);
            }
            ApplyItemData(breadcrumbItem, data);
        }

        breadcrumbItem.PrepareForOwner(this, item);
        PrepareBreadcrumbItem(breadcrumbItem, item, index);
    }

    /// <summary>
    /// Allows a derived breadcrumb to customize a prepared container at the given source index.
    /// </summary>
    protected virtual void PrepareBreadcrumbItem(BreadcrumbItem breadcrumbItem, object? item, int index)
    {
    }

    /// <summary>
    /// Releases the navigation, icon and separator data of a generated container.
    /// The base class clears its content and template.
    /// </summary>
    protected override void ClearContainerForItemOverride(Control container)
    {
        if (container is BreadcrumbItem item)
        {
            item.ClearValue(BreadcrumbItem.IconProperty);
            item.ClearValue(BreadcrumbItem.NavigateContextProperty);
            item.ClearValue(BreadcrumbItem.NavigateUriProperty);
            item.ClearValue(BreadcrumbItem.SeparatorProperty);
            item.ClearValue(BreadcrumbItem.SeparatorTemplateProperty);
        }
        base.ClearContainerForItemOverride(container);
    }

    /// <summary>
    /// Updates only the owner default that changed, leaving local values and bindings intact.
    /// </summary>
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property != SeparatorProperty && change.Property != SeparatorTemplateProperty &&
            change.Property != IsMotionEnabledProperty)
        {
            return;
        }

        foreach (var container in GetRealizedContainers())
        {
            if (container is BreadcrumbItem item && ReferenceEquals(item.Parent, this))
            {
                if (change.Property == SeparatorProperty)
                {
                    item.SetOwnerSeparator(Separator);
                }
                else if (change.Property == SeparatorTemplateProperty)
                {
                    item.SetOwnerSeparatorTemplate(SeparatorTemplate);
                }
                else
                {
                    item.IsMotionEnabled = IsMotionEnabled;
                }
            }
        }
    }

    /// <summary>
    /// Measures each child against the available size reduced by the padding and border thickness, and
    /// returns the largest desired size plus that inset.
    /// </summary>
    protected override Size MeasureOverride(Size constraint)
    {
        var frameInset       = Padding + BorderThickness;
        var layoutConstraint = new Size(
            Math.Max(0, constraint.Width - frameInset.Left - frameInset.Right),
            Math.Max(0, constraint.Height - frameInset.Top - frameInset.Bottom));

        var childSize = new Size();
        foreach (var visual in VisualChildren)
        {
            if (visual is not Control child)
            {
                continue;
            }

            child.Measure(layoutConstraint);
            childSize = new Size(
                Math.Max(childSize.Width, child.DesiredSize.Width),
                Math.Max(childSize.Height, child.DesiredSize.Height));
        }

        return childSize.Inflate(frameInset);
    }

    /// <summary>
    /// Arranges every child in the same rectangle, inset by the padding and border thickness, and returns
    /// the size it was given.
    /// </summary>
    protected override Size ArrangeOverride(Size finalSize)
    {
        var frameInset = Padding + BorderThickness;
        var layoutSize = finalSize.Deflate(frameInset);

        foreach (var visual in VisualChildren)
        {
            if (visual is Control child)
            {
                child.Arrange(new Rect(frameInset.Left, frameInset.Top, layoutSize.Width, layoutSize.Height));
            }
        }

        return finalSize;
    }

    /// <summary>
    /// Paints the background and border of the control itself; the background ends at the inner edge of the
    /// border.
    /// </summary>
    public sealed override void Render(DrawingContext context)
    {
        var borderRenderHelper = _borderRenderHelper ??= new BorderRenderHelper();
        borderRenderHelper.Render(
            context,
            Bounds.Size,
            BorderThickness,
            CornerRadius,
            BackgroundSizing.InnerBorderEdge,
            Background,
            BorderBrush,
            null,
            0);
    }

    private static void ApplyItemData(BreadcrumbItem item, IBreadcrumbItemData data)
    {
        if (data.Icon is { } icon && !item.IsSet(BreadcrumbItem.IconProperty))
        {
            item.SetCurrentValue(BreadcrumbItem.IconProperty, icon);
        }
        if (data.Separator is { } separator)
        {
            item.Separator = separator;
        }
        if (data.SeparatorTemplate is { } template)
        {
            item.SeparatorTemplate = template;
        }
        if (data.NavigateContext is { } context && !item.IsSet(BreadcrumbItem.NavigateContextProperty))
        {
            item.SetCurrentValue(BreadcrumbItem.NavigateContextProperty, context);
        }
        if (data.NavigateUri is { } uri && !item.IsSet(BreadcrumbItem.NavigateUriProperty))
        {
            item.SetCurrentValue(BreadcrumbItem.NavigateUriProperty, uri);
        }
    }
}
