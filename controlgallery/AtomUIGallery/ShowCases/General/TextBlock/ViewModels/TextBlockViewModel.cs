using System.Windows.Input;
using AtomUI.Controls;
using ReactiveUI;

namespace AtomUIGallery.ShowCases.TextBlocks;

/// <summary>
/// Keeps bookmark counts and the availability of the second link for the current page.
/// </summary>
public sealed class TextBlockViewModel : ReactiveObject, IRoutableViewModel
{
    /// <summary>
    /// Route key for the text control examples.
    /// </summary>
    public static readonly EntityKey ID = "TextBlock";

    /// <inheritdoc />
    public IScreen HostScreen { get; }

    /// <inheritdoc />
    public string UrlPathSegment => ID.ToString();

    /// <summary>
    /// Command used by the always available link.
    /// </summary>
    public ICommand AddBookmark { get; }

    /// <summary>
    /// Command whose availability follows the checkbox.
    /// </summary>
    public ICommand AddWhenAllowed => _conditionalBookmark;

    /// <summary>
    /// Highlights the first and last components of the sample namespace.
    /// </summary>
    public IReadOnlyList<Range> NamespaceRanges { get; } = [0..6, ^8..];

    private int _bookmarkCount;

    /// <summary>
    /// Activations of the first link.
    /// </summary>
    public int BookmarkCount
    {
        get => _bookmarkCount;
        private set => this.RaiseAndSetIfChanged(ref _bookmarkCount, value);
    }

    private int _conditionalCount;

    /// <summary>
    /// Activations of the link with a CanExecute condition.
    /// </summary>
    public int ConditionalCount
    {
        get => _conditionalCount;
        private set => this.RaiseAndSetIfChanged(ref _conditionalCount, value);
    }

    private bool _isAllowed = true;

    /// <summary>
    /// Whether the conditional command accepts new bookmarks.
    /// </summary>
    public bool IsAllowed
    {
        get => _isAllowed;
        set
        {
            if (_isAllowed != value)
            {
                this.RaiseAndSetIfChanged(ref _isAllowed, value);
                _conditionalBookmark.Refresh();
            }
        }
    }

    private readonly BookmarkCommand _conditionalBookmark;

    /// <summary>
    /// Creates independent commands for the two examples.
    /// </summary>
    public TextBlockViewModel(IScreen screen)
    {
        HostScreen = screen;
        AddBookmark = new BookmarkCommand(() => BookmarkCount++);
        _conditionalBookmark = new BookmarkCommand(() => ConditionalCount++, () => IsAllowed);
    }

    private sealed class BookmarkCommand(Action add, Func<bool>? allowed = null) : ICommand
    {
        public event EventHandler? CanExecuteChanged;

        public bool CanExecute(object? parameter) => allowed?.Invoke() ?? true;

        public void Execute(object? parameter)
        {
            if (CanExecute(parameter))
            {
                add();
            }
        }

        internal void Refresh() => CanExecuteChanged?.Invoke(this, EventArgs.Empty);
    }
}
