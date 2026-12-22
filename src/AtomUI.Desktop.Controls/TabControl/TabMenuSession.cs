using System.Collections.Specialized;
using System.Reactive.Disposables;
using System.Windows.Input;
using AtomUI.Desktop.Controls.Localization;
using AtomUI.Localization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Data;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.VisualTree;

namespace AtomUI.Desktop.Controls;

// One command target per request. A command retained after dismissal must never act on a later tab.
internal sealed class TabMenuSession : ICommand
{
    private readonly CompositeDisposable _values = new();
    private TabContextMenuContext? _context;
    private ContextMenu? _menu;
    private bool _isExecuting;

    public event EventHandler? CanExecuteChanged;

    internal static void Request<T>(T owner, Control target, ContextRequestedEventArgs e)
        where T : SelectingItemsControl, ITabMenuHost
    {
        if (!target.IsEffectivelyEnabled || owner.ContextMenu is not null || owner.ContextFlyout is not null ||
            target.ContextMenu is not null || target.ContextFlyout is not null ||
            TabInteraction.IsPointerFromEmbeddedButton(target, e.Source as Visual))
        {
            return;
        }

        var index = owner.IndexFromContainer(target);
        if (!TabReorderHelper.IsValidIndex(index, owner.ItemsView.Count))
        {
            return;
        }

        e.Handled = true;
        var item = owner.ItemsView[index];
        var isPointer = e.TryGetPosition(null, out _);
        owner.ActiveTabMenu?.Dismiss();
        if (owner.IsSelectOnRightClick && isPointer)
        {
            owner.SelectedIndex = index;
        }

        if (owner.ActiveTabMenu is not null || !IsCurrent(owner, target, index, item))
        {
            return;
        }

        var session = new TabMenuSession();
        owner.ActiveTabMenu = session;
        session.Open(new TabContextMenuContext(owner, target, index), isPointer);
    }

    private static bool IsCurrent(SelectingItemsControl owner, Control target, int index, object? item) =>
        target.IsEffectivelyEnabled && target.IsAttachedToVisualTree() &&
        TabReorderHelper.IsValidIndex(index, owner.ItemsView.Count) &&
        ReferenceEquals(owner.ContainerFromIndex(index), target) &&
        TabReorderHelper.IsSameItem(owner.ItemsView[index], item);

    private void Open(TabContextMenuContext context, bool isPointer)
    {
        _context = context;
        var owner = context.Owner;
        var host = (ITabMenuHost)owner;
        owner.PropertyChanged += HandleOwnerPropertyChanged;
        owner.ItemsView.CollectionChanged += HandleItemsChanged;
        context.Container.DetachedFromVisualTree += HandleTargetDetached;
        try
        {
            var entries = Expand(host.TabContextMenu);
            var args = new TabContextMenuOpeningEventArgs(context, entries);
            host.NotifyTabContextMenuOpening(args);
            if (args.Cancel || _context is null || !IsCurrent(owner, context.Container, context.Index, context.Item))
            {
                return;
            }

            var menu = new ContextMenu
            {
                Placement = isPointer ? PlacementMode.Pointer : PlacementMode.Bottom,
                PlacementTarget = isPointer ? owner : context.Container,
                IsMotionEnabled = owner.GetValue(BaseTabControl.IsMotionEnabledProperty)
            };
            _menu = menu;
            menu.Closed += HandleClosed;
            MenuSeparator? separator = null;
            foreach (var entry in entries)
            {
                if (_context is null)
                {
                    return;
                }
                if (entry is MenuSeparator divider)
                {
                    separator = divider;
                    continue;
                }

                if (separator is not null && menu.ItemCount != 0)
                {
                    menu.Items.Add(separator);
                }
                separator = null;
                PrepareEntry(entry, context);
                menu.Items.Add(entry);
            }

            if (menu.ItemCount > 0 && _context is not null)
            {
                // The host supplies the view model even when the target has its own data context.
                menu.Open(owner);
            }
        }
        finally
        {
            if (_menu?.IsOpen != true)
            {
                Release();
            }
        }
    }

    private static List<Control> Expand(TabContextMenu? definition)
    {
        var entries = new List<Control>();
        if (definition is null)
        {
            AddDefaults(entries);
            return entries;
        }

        foreach (var item in definition.Items)
        {
            switch (item)
            {
                case TabDefaultMenuItems:
                    AddDefaults(entries);
                    break;
                case Control control:
                    entries.Add(control);
                    break;
                default:
                    throw new ArgumentException("A tab menu entry must be a menu control or TabDefaultMenuItems.");
            }
        }
        return entries;
    }

    private static void AddDefaults(List<Control> entries)
    {
        entries.Add(new TabMenuItem { Action = TabMenuAction.Close });
        entries.Add(new TabMenuItem { Action = TabMenuAction.CloseOthers });
        entries.Add(new TabMenuItem { Action = TabMenuAction.CloseAll });
        entries.Add(new MenuSeparator());
        entries.Add(new TabMenuItem { Action = TabMenuAction.CloseBefore });
        entries.Add(new TabMenuItem { Action = TabMenuAction.CloseAfter });
    }

    private void PrepareEntry(Control entry, TabContextMenuContext context)
    {
        // These values belong to this request only. Entries can be application controls outside any
        // tab template. Disposing the priority entries restores explicit bindings, including null.
        if (entry is TabMenuItem builtIn)
        {
            SetDefault(builtIn, MenuItem.HeaderProperty, GetCaption(context.Owner, builtIn.Action));
            SetDefault(builtIn, MenuItem.CommandParameterProperty, builtIn.Action);
            SetDefault(builtIn, MenuItem.CommandProperty, this);
        }
        else if (entry is Avalonia.Controls.MenuItem custom)
        {
            SetDefault(custom, MenuItem.CommandParameterProperty, context.Item);
        }
        if (entry is ItemsControl { ItemsSource: null } parent)
        {
            foreach (var item in parent.Items)
            {
                if (item is Control child)
                {
                    PrepareEntry(child, context);
                }
            }
        }
    }

    private void SetDefault<T>(Control control, StyledProperty<T> property, T value)
    {
        if (!control.IsSet(property) && control.SetValue(property, value, BindingPriority.Template) is { } lease)
        {
            _values.Add(lease);
        }
    }

    private static string GetCaption(SelectingItemsControl owner, TabMenuAction action)
    {
        var vertical = owner.GetValue(BaseTabControl.TabStripPlacementProperty) is Dock.Left or Dock.Right;
        var rtl = owner.FlowDirection == FlowDirection.RightToLeft;
        var (key, fallback) = action switch
        {
            TabMenuAction.Close => (TabMenuLangResourceKind.Close, "Close Tab"),
            TabMenuAction.CloseOthers => (TabMenuLangResourceKind.CloseOthers, "Close Other Tabs"),
            TabMenuAction.CloseAll => (TabMenuLangResourceKind.CloseAll, "Close All Tabs"),
            TabMenuAction.CloseBefore when vertical => (TabMenuLangResourceKind.CloseAbove, "Close Tabs Above"),
            TabMenuAction.CloseAfter when vertical => (TabMenuLangResourceKind.CloseBelow, "Close Tabs Below"),
            TabMenuAction.CloseBefore or TabMenuAction.CloseAfter when (action == TabMenuAction.CloseBefore) != rtl =>
                (TabMenuLangResourceKind.CloseLeft, "Close Tabs to the Left"),
            TabMenuAction.CloseBefore or TabMenuAction.CloseAfter =>
                (TabMenuLangResourceKind.CloseRight, "Close Tabs to the Right"),
            _ => throw new ArgumentOutOfRangeException(nameof(action))
        };
        return Application.Current?.GetLocalizer()?.Get(key) ?? fallback;
    }

    public bool CanExecute(object? parameter) =>
        !_isExecuting && _context is { } context && parameter is TabMenuAction action &&
        IsCurrent(context.Owner, context.Container, context.Index, context.Item) &&
        TabCloseOperations.CanExecute(context.Owner, context.Container, action);

    public void Execute(object? parameter)
    {
        if (_context is not { } context || parameter is not TabMenuAction action || !CanExecute(action))
        {
            return;
        }

        _isExecuting = true;
        try
        {
            CanExecuteChanged?.Invoke(this, EventArgs.Empty);
            TabCloseOperations.Execute(context.Owner, context.Container, action);
        }
        finally
        {
            _menu?.Close();
        }
    }

    internal void NotifyTabAvailabilityChanged()
    {
        if (_isExecuting || _context is null)
        {
            return;
        }
        if (!_context.Container.IsEffectivelyEnabled)
        {
            Dismiss();
            return;
        }
        CanExecuteChanged?.Invoke(this, EventArgs.Empty);
    }

    private void HandleOwnerPropertyChanged(object? sender, AvaloniaPropertyChangedEventArgs e)
    {
        if (e.Property == BaseTabControl.TabContextMenuProperty ||
            e.Property == BaseTabControl.IsTabContextMenuEnabledProperty ||
            e.Property == BaseTabControl.TabStripPlacementProperty ||
            e.Property == Visual.FlowDirectionProperty || e.Property == TemplatedControl.TemplateProperty ||
            e.Property == ItemsControl.ItemsSourceProperty || e.Property == InputElement.IsEffectivelyEnabledProperty)
        {
            Dismiss();
        }
    }

    private void HandleTargetDetached(object? sender, VisualTreeAttachmentEventArgs e) => InvalidateTarget();

    private void HandleItemsChanged(object? sender, NotifyCollectionChangedEventArgs e) => InvalidateTarget();

    private void InvalidateTarget()
    {
        // A built-in operation has already captured its candidates. Let the menu finish its normal
        // dismissal after the command, even if the operation removes the requesting container.
        if (!_isExecuting)
        {
            Dismiss();
        }
    }

    private void Dismiss()
    {
        _menu?.CloseForLifecycle();
        Release();
    }

    private void HandleClosed(object? sender, RoutedEventArgs e)
    {
        if (ReferenceEquals(e.Source, _menu))
        {
            Release();
        }
    }

    private void Release()
    {
        if (_context is not { } context)
        {
            return;
        }
        _context = null;
        ((ITabMenuHost)context.Owner).ActiveTabMenu = null;
        context.Owner.PropertyChanged -= HandleOwnerPropertyChanged;
        context.Owner.ItemsView.CollectionChanged -= HandleItemsChanged;
        context.Container.DetachedFromVisualTree -= HandleTargetDetached;
        if (_menu is { } menu)
        {
            _menu = null;
            menu.Closed -= HandleClosed;
            menu.Items.Clear();
        }
        _values.Dispose();
        CanExecuteChanged = null;
    }
}
