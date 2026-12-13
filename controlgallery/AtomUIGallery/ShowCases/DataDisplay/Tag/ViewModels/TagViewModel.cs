using System.Collections;
using System.Collections.ObjectModel;
using AtomUI.Controls;
using ReactiveUI;

namespace AtomUIGallery.ShowCases.Tag;

/// <summary>
/// Provides the state shared by the Tag examples on one gallery page.
/// </summary>
public class TagViewModel : ReactiveObject, IRoutableViewModel
{
    /// <summary>
    /// Navigation key for the Tag page.
    /// </summary>
    public static EntityKey ID = "Tag";

    /// <inheritdoc />
    public IScreen HostScreen { get; }

    /// <inheritdoc />
    public string? UrlPathSegment => ID.ToString();

    private bool _isTagClosed;

    /// <summary>
    /// Tracks the close request in the basic example until the user restores the tag.
    /// </summary>
    public bool IsTagClosed
    {
        get => _isTagClosed;
        set => this.RaiseAndSetIfChanged(ref _isTagClosed, value);
    }

    private bool _isCheckableTagChecked;

    /// <summary>
    /// Selection of the independent checkable tag.
    /// </summary>
    public bool IsCheckableTagChecked
    {
        get => _isCheckableTagChecked;
        set => this.RaiseAndSetIfChanged(ref _isCheckableTagChecked, value);
    }

    private string? _singleCheckedTag;

    /// <summary>
    /// The single selected topic, or null after deselection.
    /// </summary>
    public string? SingleCheckedTag
    {
        get => _singleCheckedTag;
        set => this.RaiseAndSetIfChanged(ref _singleCheckedTag, value);
    }

    private IList? _multipleCheckedTags;

    /// <summary>
    /// Topics selected in the multiple selection example, in selection order.
    /// </summary>
    public IList? MultipleCheckedTags
    {
        get => _multipleCheckedTags;
        set => this.RaiseAndSetIfChanged(ref _multipleCheckedTags, value);
    }

    /// <summary>
    /// Topics shared by the two selection groups.
    /// </summary>
    public ObservableCollection<object> CheckableTagOptions { get; } =
        new ObservableCollection<object> { "Movies", "Books", "Music", "Sports" };

    /// <summary>
    /// Starts the two groups with different selections from the same set of topics.
    /// </summary>
    public TagViewModel(IScreen screen)
    {
        HostScreen = screen;
        IsCheckableTagChecked = true;
        SingleCheckedTag = "Books";
        MultipleCheckedTags = new ObservableCollection<object> { "Movies", "Music" };
    }
}
