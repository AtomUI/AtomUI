using Avalonia;
using Avalonia.Controls;
using Avalonia.Data;

namespace AtomUI.Desktop.Controls;

// PreparingContainer runs before Avalonia copies an owner's theme to a generated row.
// Supply live defaults at that point for both direct and generated items. Only actual
// item containers form branches, even when a row's content includes another items control.
internal sealed class FlyoutItemThemeScope : IDisposable
{
    private readonly ItemsControl _branch;
    private readonly FlyoutItemThemeScope? _parent;
    private readonly IDisposable? _childrenTheme;
    private readonly IDisposable? _ownTheme;
    private Dictionary<ItemsControl, FlyoutItemThemeScope>? _children;

    internal FlyoutItemThemeScope(ItemsControl presenter)
    {
        _branch = presenter;
        _branch.PreparingContainer += HandlePreparingContainer;
    }

    private FlyoutItemThemeScope(ItemsControl branch, FlyoutItemThemeScope parent)
        : this(branch)
    {
        _parent = parent;
        _branch.PropertyChanged += HandleParentChanged;
        // A branch may be a direct item or generated in a separate popup. No common
        // template can access its logical owner or clear the defaults when it moves.
        var owner = parent._branch;
        _childrenTheme = branch.Bind(ItemsControl.ItemContainerThemeProperty,
            owner.GetObservable(ItemsControl.ItemContainerThemeProperty), BindingPriority.Template);
        _ownTheme = branch.Bind(StyledElement.ThemeProperty,
            owner.GetObservable(ItemsControl.ItemContainerThemeProperty,
                theme => theme?.TargetType?.IsAssignableFrom(branch.StyleKey) == true ? theme : null),
            BindingPriority.Template);
        // Reparented explicit tree nodes can retain realized descendants. They receive no
        // new preparation callback until their own collection changes.
        foreach (var container in _branch.GetRealizedContainers())
        {
            Attach(container);
        }
    }

    private void HandlePreparingContainer(object? sender, ContainerPreparedEventArgs e)
    {
        Attach(e.Container);
    }

    private void Attach(Control container)
    {
        if (container is not ItemsControl child || _children?.ContainsKey(child) == true)
        {
            return;
        }

        var isRow = _branch switch
        {
            MenuFlyoutPresenter or MenuItem or MenuItemGroup => child is MenuItem or MenuItemGroup,
            TreeViewFlyoutPresenter or TreeViewItem => child is TreeViewItem,
            _ => false
        };
        if (!isRow)
        {
            return;
        }
        (_children ??= new Dictionary<ItemsControl, FlyoutItemThemeScope>()).Add(child,
            new FlyoutItemThemeScope(child, this));
    }

    private void HandleParentChanged(object? sender, AvaloniaPropertyChangedEventArgs e)
    {
        if (e.Property == StyledElement.ParentProperty && !ReferenceEquals(_branch.Parent, _parent?._branch))
        {
            _parent?._children?.Remove(_branch);
            Dispose();
        }
    }

    public void Dispose()
    {
        _branch.PreparingContainer -= HandlePreparingContainer;
        _branch.PropertyChanged -= HandleParentChanged;
        if (_children is { } children)
        {
            _children = null;
            foreach (var child in children.Values)
            {
                child.Dispose();
            }
        }
        _ownTheme?.Dispose();
        _childrenTheme?.Dispose();
    }
}
