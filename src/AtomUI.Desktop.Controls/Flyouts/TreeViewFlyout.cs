using System.Collections;
using System.ComponentModel;
using System.Reactive.Disposables;
using AtomUI.Controls;
using AtomUI.Desktop.Controls.DesignTokens;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Avalonia.Metadata;
using Avalonia.Styling;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// A flyout that shows a tree of <see cref="TreeViewItem" /> nodes, built from <see cref="Items" /> or
/// <see cref="ItemsSource" />, in a <see cref="TreeViewFlyoutPresenter" />.
/// </summary>
public class TreeViewFlyout : Flyout
{
    #region 公共属性定义

    /// <summary>
    /// Identifies the <see cref="ItemsSource" /> property.
    /// </summary>
    public static readonly StyledProperty<IEnumerable?> ItemsSourceProperty =
        AvaloniaProperty.Register<TreeViewFlyout, IEnumerable?>(
            nameof(ItemsSource));

    /// <summary>
    /// Identifies the <see cref="ItemTemplate" /> property.
    /// </summary>
    public static readonly StyledProperty<IDataTemplate?> ItemTemplateProperty =
        AvaloniaProperty.Register<TreeViewFlyout, IDataTemplate?>(nameof(ItemTemplate));

    /// <summary>
    /// The theme of the <see cref="TreeViewItem" /> containers that the presenter generates for the items. Set it on the flyout;
    /// the value is relayed one-way to the item container theme of the presenter.
    /// </summary>
    public static readonly StyledProperty<ControlTheme?> ItemContainerThemeProperty =
        ItemsControl.ItemContainerThemeProperty.AddOwner<TreeViewFlyout>();

    /// <summary>
    /// Identifies the <see cref="FlyoutPresenterTheme" /> property.
    /// </summary>
    public static readonly StyledProperty<ControlTheme?> FlyoutPresenterThemeProperty =
        AvaloniaProperty.Register<TreeViewFlyout, ControlTheme?>(nameof(FlyoutPresenterTheme));

    /// <summary>
    /// The source of the items shown in the tree. A change is applied to <see cref="Items" />, which then shows the
    /// items of the source and becomes read-only; <see langword="null" /> returns it to an empty collection that
    /// stores its own items. Setting a source while <see cref="Items" /> holds items added directly throws
    /// <see cref="InvalidOperationException" />.
    /// </summary>
    public IEnumerable? ItemsSource
    {
        get => GetValue(ItemsSourceProperty);
        set => SetValue(ItemsSourceProperty, value);
    }

    /// <summary>
    /// The template that displays one item of the tree. It is relayed one-way to the presenter and used for the
    /// <see cref="TreeViewItem" /> the presenter generates for that item; <see langword="null" /> applies no template.
    /// </summary>
    [InheritDataTypeFromItems(nameof(ItemsSource))]
    public IDataTemplate? ItemTemplate
    {
        get => GetValue(ItemTemplateProperty);
        set => SetValue(ItemTemplateProperty, value);
    }

    /// <summary>
    /// Default theme for compatible direct and generated nodes at every level.
    /// A node's own theme wins. A branch can override the default for its children.
    /// </summary>
    public ControlTheme? ItemContainerTheme
    {
        get => GetValue(ItemContainerThemeProperty);
        set => SetValue(ItemContainerThemeProperty, value);
    }

    /// <summary>
    /// Theme for the <see cref="TreeViewFlyoutPresenter" />. Changes apply while open.
    /// Clearing the value restores theme lookup on the presenter.
    /// </summary>
    public ControlTheme? FlyoutPresenterTheme
    {
        get => GetValue(FlyoutPresenterThemeProperty);
        set => SetValue(FlyoutPresenterThemeProperty, value);
    }

    /// <summary>
    /// The items shown in the tree. They can be added in XAML content or through the collection itself, and are
    /// the source of items for the presenter. While <see cref="ItemsSource" /> is set, the collection shows
    /// that source instead and is read-only.
    /// </summary>
    [Content]
    public ItemCollection Items { get; }

    #endregion

    private protected TreeViewFlyoutPresenter? Presenter;
    private CompositeDisposable? _presenterBindingDisposables;

    static TreeViewFlyout()
    {
        PopupHostModeProperty.OverrideDefaultValue<TreeViewFlyout>(PopupHostMode.Overlay);
    }

    public TreeViewFlyout()
    {
        Items = ItemCollectionReflectionExtensions.Create();
        BindPointerPlacementOffsets(FlyoutHostTokenKey.HorizontalOffset, FlyoutHostTokenKey.VerticalOffset);
    }

    /// <summary>
    /// Creates the <see cref="TreeViewFlyoutPresenter" /> that the popup hosts, connects it to <see cref="Items" />,
    /// and relays the item template, the item container theme, the effective arrow visibility, the arrow
    /// position, the motion switch and the pinned-open state to it one-way. The connections to a previous
    /// presenter are released first.
    /// </summary>
    protected override Control CreatePresenter()
    {
        _presenterBindingDisposables?.Dispose();
        _presenterBindingDisposables = new CompositeDisposable(7);

        Presenter = new TreeViewFlyoutPresenter
        {
            TreeViewFlyout = this
        };

        BindItemsPresenter(Presenter, Items, ItemTemplateProperty, _presenterBindingDisposables);
        return Presenter;
    }

    /// <summary>
    /// Applies any explicit presenter theme before raising the opening event.
    /// </summary>
    protected override void OnOpening(CancelEventArgs args)
    {
        if (FlyoutPresenterTheme is { } theme)
        {
            ApplyPresenterTheme(theme);
        }
        base.OnOpening(args);
    }

    /// <summary>
    /// Calls the base implementation, then updates the item source or the current presenter theme.
    /// </summary>
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == ItemsSourceProperty)
        {
            Items.SetItemsSource(change.GetNewValue<IEnumerable?>());
        }
        else if (change.Property == FlyoutPresenterThemeProperty)
        {
            ApplyPresenterTheme(FlyoutPresenterTheme);
        }
    }
}
