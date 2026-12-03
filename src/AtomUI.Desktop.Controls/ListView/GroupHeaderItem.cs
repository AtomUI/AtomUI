using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.VisualTree;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// Dedicated container for ListView group header entries.
/// The group identity is a construction-time trait, so it never needs to be
/// switched while a container is recycled.
/// </summary>
internal sealed partial class GroupHeaderItem : ListViewItem
{
    #region 内部属性定义

    internal static readonly StyledProperty<bool> IsExpandableProperty =
        AvaloniaProperty.Register<GroupHeaderItem, bool>(nameof(IsExpandable));

    internal static readonly StyledProperty<bool> IsGroupExpandedProperty =
        AvaloniaProperty.Register<GroupHeaderItem, bool>(nameof(IsGroupExpanded), true);

    internal bool IsExpandable
    {
        get => GetValue(IsExpandableProperty);
        set => SetValue(IsExpandableProperty, value);
    }

    internal bool IsGroupExpanded
    {
        get => GetValue(IsGroupExpandedProperty);
        set => SetValue(IsGroupExpandedProperty, value);
    }

    #endregion

    private ToggleButton? _toggleButton;

    public GroupHeaderItem()
    {
        IsGroupItem = true;
    }

    /// <inheritdoc />
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        if (_toggleButton is not null)
        {
            _toggleButton.Click -= HandleToggle;
        }

        _toggleButton = e.NameScope.Find<ToggleButton>("PART_GroupToggle");
        if (_toggleButton is not null)
        {
            _toggleButton.Click += HandleToggle;
        }
    }

    /// <inheritdoc />
    protected override void OnGotFocus(FocusChangedEventArgs e)
    {
        base.OnGotFocus(e);
        if (ReferenceEquals(e.Source, this))
        {
            _toggleButton?.Focus(e.NavigationMethod, e.KeyModifiers);
        }
    }

    private void HandleToggle(object? sender, RoutedEventArgs e)
    {
        this.FindAncestorOfType<ListView>()?.ToggleGroup(this);
        e.Handled = true;
    }
}
