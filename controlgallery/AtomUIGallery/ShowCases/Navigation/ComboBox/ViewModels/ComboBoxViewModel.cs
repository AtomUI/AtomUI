using System.Reactive;
using AtomUI.Controls;
using ReactiveUI;

namespace AtomUIGallery.ShowCases.ComboBox;

public class ComboBoxViewModel : ReactiveObject, IRoutableViewModel
{
    public static EntityKey ID = "ComboBox";

    public IScreen HostScreen { get; }

    public string? UrlPathSegment => ID.ToString();

    private List<ComboBoxItemData>? _comboBoxItems;
    private ComboBoxItemData? _boundSelectedItem;

    public List<ComboBoxItemData>? ComboBoxItems
    {
        get => _comboBoxItems;
        set => this.RaiseAndSetIfChanged(ref _comboBoxItems, value);
    }

    public ComboBoxItemData? BoundSelectedItem
    {
        get => _boundSelectedItem;
        set
        {
            this.RaiseAndSetIfChanged(ref _boundSelectedItem, value);
            this.RaisePropertyChanged(nameof(BoundSelectedItemText));
        }
    }

    public string BoundSelectedItemText => BoundSelectedItem?.Text ?? "-";

    /// <summary>
    /// Cities shown by name and selected by code.
    /// </summary>
    public IReadOnlyList<ComboBoxCity> Cities { get; } =
    [
        new("OSL", "Oslo"),
        new("PAR", "Paris"),
        new("LIS", "Lisbon")
    ];

    private int _cityCommitCount;

    /// <summary>
    /// Number of confirmed selections reported by the city picker.
    /// </summary>
    public int CityCommitCount
    {
        get => _cityCommitCount;
        set => this.RaiseAndSetIfChanged(ref _cityCommitCount, value);
    }

    private List<ComboBoxItemData>? _semanticPreviewItems;

    public List<ComboBoxItemData>? SemanticPreviewItems
    {
        get => _semanticPreviewItems;
        set => this.RaiseAndSetIfChanged(ref _semanticPreviewItems, value);
    }

    private List<ComboBoxItemData>? _styleClassItems;

    public List<ComboBoxItemData>? StyleClassItems
    {
        get => _styleClassItems;
        set => this.RaiseAndSetIfChanged(ref _styleClassItems, value);
    }

    public ComboBoxViewModel(IScreen screen)
    {
        HostScreen                    = screen;
        ComboBoxItems                 = CreateComboBoxItems();
        SemanticPreviewItems          = CreateSemanticPreviewItems();
        StyleClassItems               = CreateSemanticPreviewItems();
        BoundSelectedItem             = ComboBoxItems[1];
        SetBoundSelectedItemCommand   = ReactiveCommand.Create(SetBoundSelectedItem);
        ClearBoundSelectedItemCommand = ReactiveCommand.Create(ClearBoundSelectedItem);
    }

    public ReactiveCommand<Unit, Unit> SetBoundSelectedItemCommand { get; }

    public ReactiveCommand<Unit, Unit> ClearBoundSelectedItemCommand { get; }

    private void SetBoundSelectedItem()
    {
        if (ComboBoxItems is { Count: > 2 })
        {
            BoundSelectedItem = ComboBoxItems[2];
        }
    }

    private void ClearBoundSelectedItem()
    {
        BoundSelectedItem = null;
    }

    private static List<ComboBoxItemData> CreateComboBoxItems()
    {
        return
        [
            new ComboBoxItemData { Text = "床前明月光" },
            new ComboBoxItemData { Text = "疑是地上霜" },
            new ComboBoxItemData { Text = "举头望明月" },
            new ComboBoxItemData { Text = "低头思故乡" }
        ];
    }

    private static List<ComboBoxItemData> CreateSemanticPreviewItems()
    {
        return
        [
            new ComboBoxItemData { Text = "Alpha" },
            new ComboBoxItemData { Text = "Beta" },
            new ComboBoxItemData { Text = "Gamma" }
        ];
    }

}

/// <summary>
/// Pairs a city code used for binding with the name displayed by the picker.
/// </summary>
public sealed record ComboBoxCity(string Code, string Name);

public class ComboBoxItemData
{
    public string Text { get; set; } = string.Empty;

    // When ComboBox derives the display text of a candidate (the editable text box text, the overflow tip and
    // the filter match), it tries TextSearch.Text, then DisplayMemberBinding, and finally falls back to
    // object.ToString(). This demo model has no binding, so without a text representation the text box would
    // show the type's full name instead of the candidate text.
    public override string ToString() => Text;
}
