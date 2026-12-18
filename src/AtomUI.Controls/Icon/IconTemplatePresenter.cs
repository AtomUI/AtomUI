using System.Reactive.Disposables;
using AtomUI.Data;
using AtomUI.Reflection;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Media;
using Avalonia.Metadata;

namespace AtomUI.Controls;

/// <summary>
/// Hosts the icon built from <see cref="IconTemplatePresenter.IconTemplate" /> as its only child and gives it the
/// presenter's size and brush. Each presenter builds its own icon, so one template can serve many presenters.
/// </summary>
public class IconTemplatePresenter : Control
{
    #region 公共属性定义
    /// <summary>
    /// Identifies the <see cref="IconTemplatePresenter.IconTemplate" /> property.
    /// </summary>
    public static readonly StyledProperty<IIconTemplate?> IconTemplateProperty =
        AvaloniaProperty.Register<IconTemplatePresenter, IIconTemplate?>(nameof(IconTemplate));

    /// <summary>
    /// Identifies the <see cref="IconTemplatePresenter.IconBrush" /> property.
    /// </summary>
    public static readonly StyledProperty<IBrush?> IconBrushProperty =
        AvaloniaProperty.Register<IconTemplatePresenter, IBrush?>(nameof(IconBrush));

    /// <summary>
    /// The template of the icon shown as the presenter's only child.
    /// </summary>
    /// <value>
    /// In XAML the template is the content of the presenter. A change removes the previous icon and
    /// builds a new one. <see langword="null" /> removes the icon without building a new one.
    /// </value>
    [Content]
    public IIconTemplate? IconTemplate
    {
        get => GetValue(IconTemplateProperty);
        set => SetValue(IconTemplateProperty, value);
    }

    /// <summary>
    /// The brush supplied to the icon at template priority. An explicit local brush on the icon takes precedence.
    /// </summary>
    /// <value>
    /// Set on the presenter, usually by the control whose theme contains it. For an
    /// <see cref="AtomUI.Controls.Icon" /> it becomes the stroke, fill, secondary-layer and fallback brushes; for
    /// any other <see cref="PathIcon" /> it becomes the foreground. No default is registered, so an unset or
    /// <see langword="null" /> value relays <see langword="null" /> to those brushes.
    /// </value>
    public IBrush? IconBrush
    {
        get => GetValue(IconBrushProperty);
        set => SetValue(IconBrushProperty, value);
    }

    #endregion

    private CompositeDisposable? _iconBindings;

    static IconTemplatePresenter()
    {
        AffectsMeasure<IconTemplatePresenter>(IconTemplateProperty);
        AffectsRender<IconTemplatePresenter>(IconBrushProperty);
        IconTemplateProperty.Changed.AddClassHandler<IconTemplatePresenter>((x, e) => x.HandleIconTemplateChanged(e));
    }

    private void HandleIconTemplateChanged(AvaloniaPropertyChangedEventArgs change)
    {
        if (VisualChildren.Count != 0 && VisualChildren[0] is PathIcon previous)
        {
            _iconBindings?.Dispose();
            _iconBindings = null;
            LogicalChildren.Remove(previous);
            VisualChildren.Remove(previous);
            // Avalonia walks logical descendants during template construction. The first
            // icon can therefore retain the outer template owner even after both removals.
            if (previous.TemplatedParent is { } owner && ReferenceEquals(owner, TemplatedParent))
            {
                previous.SetTemplatedParent(null);
            }
        }

        if (change.NewValue is IIconTemplate template && template.Build() is { } pathIcon)
        {
            ConfigureIcon(pathIcon);
        }
    }

    private void ConfigureIcon(PathIcon pathIcon)
    {
        // The icon is built at runtime outside the ControlTheme template. Keep the
        // relays scoped to this instance so a retired icon cannot retain its presenter.
        var bindings = new CompositeDisposable(7);
        _iconBindings = bindings;
        bindings.Add(BindUtils.RelayBind(this, WidthProperty, pathIcon));
        bindings.Add(BindUtils.RelayBind(this, HeightProperty, pathIcon));
        if (pathIcon is Icon icon)
        {
            bindings.Add(BindUtils.RelayBind(this, IconBrushProperty, icon, Icon.StrokeBrushProperty, priority: BindingPriority.Template));
            bindings.Add(BindUtils.RelayBind(this, IconBrushProperty, icon, Icon.FillBrushProperty, priority: BindingPriority.Template));
            bindings.Add(BindUtils.RelayBind(this, IconBrushProperty, icon, Icon.SecondaryStrokeBrushProperty, priority: BindingPriority.Template));
            bindings.Add(BindUtils.RelayBind(this, IconBrushProperty, icon, Icon.SecondaryFillBrushProperty, priority: BindingPriority.Template));
            bindings.Add(BindUtils.RelayBind(this, IconBrushProperty, icon, Icon.FallbackBrushProperty, priority: BindingPriority.Template));
        }
        else
        {
            bindings.Add(BindUtils.RelayBind(this, IconBrushProperty, pathIcon, PathIcon.ForegroundProperty, priority: BindingPriority.Template));
        }
        VisualChildren.Add(pathIcon);
        LogicalChildren.Add(pathIcon);
    }
}
