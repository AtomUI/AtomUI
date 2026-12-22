using System.Reactive;
using AtomUI.Controls;
using AtomUI.Controls.Data;
using AtomUI.Desktop.Controls;
using Avalonia.Controls;
using ReactiveUI;

namespace AtomUIGallery.ShowCases.List;

public class ListViewModel : ReactiveObject, IRoutableViewModel
{
    public static EntityKey ID = "List";

    public IScreen HostScreen { get; }

    public string? UrlPathSegment => ID.ToString();

    private List<IListItemData>? _listItems;

    public List<IListItemData>? ListItems
    {
        get => _listItems;
        set => this.RaiseAndSetIfChanged(ref _listItems, value);
    }

    private List<IListItemData>? _selectionListItems;

    public List<IListItemData>? SelectionListItems
    {
        get => _selectionListItems;
        set => this.RaiseAndSetIfChanged(ref _selectionListItems, value);
    }

    private string? _selectionExampleText;

    public string SelectionExampleText =>
        _selectionExampleText ?? ListShowCase.Lang(ListShowCaseLangResourceKind.P2TextNoSelection, "No selection");

    private List<IListItemData>? _listItemsWidthDisabled = [];

    public List<IListItemData>? ListItemsWidthDisabled
    {
        get => _listItemsWidthDisabled;
        set => this.RaiseAndSetIfChanged(ref _listItemsWidthDisabled, value);
    }

    private List<IListItemData>? _filteredGroupListItems;

    public List<IListItemData>? FilteredGroupListItems
    {
        get => _filteredGroupListItems;
        set => this.RaiseAndSetIfChanged(ref _filteredGroupListItems, value);
    }

    private IListCollectionView? _orderedGroupListItems;

    public IListCollectionView? OrderedGroupListItems
    {
        get => _orderedGroupListItems;
        set
        {
            if (ReferenceEquals(_orderedGroupListItems, value))
            {
                return;
            }
            var previous = _orderedGroupListItems;
            this.RaiseAndSetIfChanged(ref _orderedGroupListItems, value);
            previous?.Dispose();
        }
    }

    private List<IListItemData>? _groupListItems;

    public List<IListItemData>? GroupListItems
    {
        get => _groupListItems;
        set => this.RaiseAndSetIfChanged(ref _groupListItems, value);
    }

    private List<IListItemData>? _emptyDemoItems;

    public List<IListItemData>? EmptyDemoItems
    {
        get => _emptyDemoItems;
        set => this.RaiseAndSetIfChanged(ref _emptyDemoItems, value);
    }

    private SelectionMode _selectionMode;
    private bool _isClickMultiSelectEnabled;
    private string? _searchFilterValue;

    /// <summary>
    /// The mode selected in the example's option group.
    /// </summary>
    public SelectionMode SelectionMode
    {
        get => _selectionMode;
        set
        {
            this.RaiseAndSetIfChanged(ref _selectionMode, value);
            this.RaisePropertyChanged(nameof(EffectiveSelectionMode));
        }
    }

    /// <summary>
    /// When enabled, a plain click toggles one item in Multiple mode.
    /// </summary>
    public bool IsClickMultiSelectEnabled
    {
        get => _isClickMultiSelectEnabled;
        set
        {
            this.RaiseAndSetIfChanged(ref _isClickMultiSelectEnabled, value);
            this.RaisePropertyChanged(nameof(EffectiveSelectionMode));
        }
    }

    /// <summary>
    /// Applies the click preference only when the example allows multiple selections.
    /// </summary>
    public SelectionMode EffectiveSelectionMode =>
        SelectionMode == SelectionMode.Multiple && IsClickMultiSelectEnabled
            ? SelectionMode.Multiple | SelectionMode.Toggle
            : SelectionMode;

    public string? SearchFilterValue
    {
        get => _searchFilterValue;
        set => this.RaiseAndSetIfChanged(ref _searchFilterValue, value);
    }

    /// <summary>
    /// Editable names used to demonstrate filtering on property changes.
    /// </summary>
    public IReadOnlyList<EditableListItem> LiveFilterItems { get; } =
    [
        new("Ada Lovelace"),
        new("Grace Hopper"),
        new("Katherine Johnson")
    ];

    private List<IListItemData>? _basicListBoxItems;

    public List<IListItemData>? BasicListBoxItems
    {
        get => _basicListBoxItems;
        set => this.RaiseAndSetIfChanged(ref _basicListBoxItems, value);
    }

    private List<IListItemData>? _paginationListItems;

    public List<IListItemData>? PaginationListItems
    {
        get => _paginationListItems;
        set => this.RaiseAndSetIfChanged(ref _paginationListItems, value);
    }

    private List<IListItemData>? _semanticListItems;

    public List<IListItemData>? SemanticListItems
    {
        get => _semanticListItems;
        set => this.RaiseAndSetIfChanged(ref _semanticListItems, value);
    }

    private List<IListItemData>? _semanticListBoxItems;

    public List<IListItemData>? SemanticListBoxItems
    {
        get => _semanticListBoxItems;
        set => this.RaiseAndSetIfChanged(ref _semanticListBoxItems, value);
    }

    /// <summary>
    /// Toggles the second and fourth entries through the list selection API.
    /// </summary>
    public ReactiveCommand<IListViewSelection, Unit> ToggleExampleItemsCommand { get; }

    public ReactiveCommand<IListViewSelection, Unit> ClearExampleSelectionCommand { get; }

    public ListViewModel(IScreen screen)
    {
        HostScreen                   = screen;
        ToggleExampleItemsCommand    = ReactiveCommand.Create<IListViewSelection>(ToggleExampleItems);
        ClearExampleSelectionCommand = ReactiveCommand.Create<IListViewSelection>(selection => selection.Clear());
    }

    internal void UpdateSelectionExampleText(IReadOnlyList<object?> selectedItems)
    {
        var text = selectedItems.Count == 0
            ? ListShowCase.Lang(ListShowCaseLangResourceKind.P2TextNoSelection, "No selection")
            : string.Join(", ", selectedItems.OfType<IListItemData>()
                                            .Select(item => item.Content?.ToString())
                                            .Where(content => !string.IsNullOrWhiteSpace(content)));
        this.RaiseAndSetIfChanged(ref _selectionExampleText, text, nameof(SelectionExampleText));
    }

    private void ToggleExampleItems(IListViewSelection selection)
    {
        if (SelectionListItems is { Count: > 3 })
        {
            selection.Toggle(1);
            selection.Toggle(3);
        }
    }
}

/// <summary>
/// A list item that notifies the filter when its title changes.
/// </summary>
public sealed class EditableListItem(string title) : ReactiveObject
{
    private string _title = title;

    /// <summary>
    /// The editable text used to match this item against the filter.
    /// </summary>
    public string Title
    {
        get => _title;
        set => this.RaiseAndSetIfChanged(ref _title, value);
    }

    /// <summary>
    /// Returns the current title for display and filtering.
    /// </summary>
    public override string ToString() => Title;
}
