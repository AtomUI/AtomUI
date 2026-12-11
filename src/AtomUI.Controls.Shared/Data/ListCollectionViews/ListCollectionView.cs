using System.Collections;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Globalization;
using System.Reactive.Disposables;
using Avalonia.Collections;

namespace AtomUI.Controls.Data;

/// <summary>
/// Projects stable source occurrences into ordered records, group memberships and current-page rows.
/// The owner of each list controls expansion and selection independently of this view.
/// </summary>
internal sealed partial class ListCollectionView : IListCollectionView, IListCollectionEntryView, IList, IDisposable
{
    public IEnumerable SourceCollection { get; private set; }
    public int SourceCount => _store.Entries.Count;
    public int FilteredCount => _projection.Ordered.Count;
    public int TotalItemCount => _projection.MembershipCount;

    public int Count
    {
        get
        {
            VerifyReadable();
            return _projection.Count;
        }
    }

    public int PageIndex => _projection.PageIndex;
    public int PageCount => _projection.PageCount;
    public bool CanChangePage => !IsAddingNew && !_disposed;
    public bool IsPageChanging { get; private set; }
    public bool IsEmpty => TotalItemCount == 0;
    public bool IsGrouping => _projection.Grouping is not null;
    public int GroupingDepth => _projection.Grouping?.Depth ?? 0;
    public IAvaloniaReadOnlyList<object>? Groups => _projection.Groups;
    public bool CanGroup => true;
    public bool CanSort => true;
    public bool CanFilter => true;
    public bool NeedsRefresh => _dirty || _sourceInvalid;
    public bool IsAddingNew => _draft is not null;
    public object? CurrentAddItem => _draft?.Item;
    public bool CanRemove => !_disposed && !IsAddingNew && SourceCollection is IList { IsFixedSize: false, IsReadOnly: false };
    public bool CanAddNew => !_disposed && SourceCollection is IList { IsFixedSize: false, IsReadOnly: false } &&
                             (GetFactory() is not null || FindConstructor() is not null);

    public CultureInfo Culture
    {
        get => _culture;
        set
        {
            ArgumentNullException.ThrowIfNull(value);
            VerifyConfigurationChange();
            if (!_culture.Equals(value))
            {
                _culture = value;
                Configure(nameof(Culture));
            }
        }
    }

    public int PageSize
    {
        get => _pageSize;
        set
        {
            VerifyConfigurationChange();
            ArgumentOutOfRangeException.ThrowIfNegative(value);
            if ((_requestedSize ?? PageSize) == value)
            {
                return;
            }
            _requestedSize = value;
            Configure(nameof(PageSize), firstPage: true);
        }
    }

    public Func<object, bool>? Filter
    {
        get => _filters is { Count: > 0 } ? _effectiveFilter ??= CreateEffectiveFilter() : _filter;
        set
        {
            VerifyConfigurationChange();
            if (_filter != value && (value is null || value != _effectiveFilter))
            {
                _filter = value;
                Configure(nameof(Filter));
            }
        }
    }

    public Func<ListCollectionViewGroup, int, IListGroupDescription?>? GroupBySelector
    {
        get => _groupSelector;
        set
        {
            VerifyConfigurationChange();
            if (_groupSelector != value)
            {
                _groupSelector = value;
                Configure(nameof(GroupBySelector));
            }
        }
    }

    public GroupDescriptionList GroupDescriptions => _groups ??= new GroupDescriptionList(this);
    public SortDescriptionList SortDescriptions => _sorts ??= new SortDescriptionList(this);
    public FilterDescriptionList FilterDescriptions => _filters ??= new FilterDescriptionList(this);
    public object? this[int index] => GetItemAt(index);

    public event EventHandler<EventArgs>? PageChanged;
    public event EventHandler<PageChangingEventArgs>? PageChanging;
    public event PropertyChangedEventHandler? PropertyChanged;
    public event NotifyCollectionChangedEventHandler? CollectionChanged;

    internal bool IsListOwned { get; init; }
    internal event EventHandler<ListCollectionEntryChangeEventArgs>? EntryChangePrepared;
    internal event EventHandler? EntryChangeCommitted;
    internal event EventHandler? ProjectionCommitted;

    private IDataMemberAccessorDescriptor? _descriptor;
    private readonly bool _preSorted;
    private readonly bool _groupOrdered;
    private ListCollectionEntryStore _store;
    private Projection _projection;
    private CultureInfo _culture = CultureInfo.InvariantCulture;
    private Func<object, bool>? _filter;
    private Func<object, bool>? _effectiveFilter;
    private Func<ListCollectionViewGroup, int, IListGroupDescription?>? _groupSelector;
    private FilterDescriptionList? _filters;
    private GroupDescriptionList? _groups;
    private SortDescriptionList? _sorts;
    private ListCollectionEntry? _draft;
    private WeakCollectionChangedForwarder? _sourceSubscription;
    private bool _suspended;
    private bool _disposed;
    private bool _updating;
    private bool _dirty;
    private bool _sourceInvalid;
    private bool _explicitRefresh;
    private int _pageSize;
    private int? _requestedSize;
    private int? _requestedPage;
    private int _deferLevel;
    private int _version;

    public ListCollectionView(IEnumerable source) : this(source, false, false, null) { }

    public ListCollectionView(IEnumerable source, IDataMemberAccessorDescriptor? dataMemberAccessorDescriptor)
        : this(source, false, false, dataMemberAccessorDescriptor) { }

    public ListCollectionView(IEnumerable source, bool isDataSorted, bool isDataInGroupOrder)
        : this(source, isDataSorted, isDataInGroupOrder, null) { }

    private ListCollectionView(IEnumerable source, bool isDataSorted, bool isDataInGroupOrder,
                               IDataMemberAccessorDescriptor? descriptor)
    {
        ArgumentNullException.ThrowIfNull(source);
        SourceCollection = source;
        _descriptor = descriptor;
        _preSorted = isDataSorted;
        _groupOrdered = isDataInGroupOrder;
        _store = ListCollectionEntryStore.Read(source);
        _projection = new Projection(_store.Entries, null, null, 0, -1);
        SubscribeSource();
    }

    public void Refresh()
    {
        VerifyWrite();
        _explicitRefresh = true;
        Invalidate();
    }

    public IDisposable DeferRefresh()
    {
        VerifyConfigurationChange();
        _deferLevel++;
        return Disposable.Create(() =>
        {
            if (--_deferLevel == 0 && !_disposed && (_dirty || _requestedPage.HasValue))
            {
                CommitPending();
            }
        });
    }

    internal void DescriptionsChanged(object descriptions)
    {
        if (ReferenceEquals(descriptions, _filters))
        {
            Configure(nameof(FilterDescriptions), firstPage: true);
        }
        else if (ReferenceEquals(descriptions, _sorts))
        {
            Configure(nameof(SortDescriptions), firstPage: true);
        }
        else
        {
            Configure(nameof(GroupDescriptions));
        }
    }

    private Func<object, bool> CreateEffectiveFilter()
    {
        var owner = new WeakReference<ListCollectionView>(this);
        return item => owner.TryGetTarget(out var view) && view.Matches(item);
    }

    private void VerifyReadable()
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        if (_deferLevel > 0)
        {
            throw new InvalidOperationException("The view is being refreshed.");
        }
    }

    private void VerifyWrite()
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        if (_updating || _writingSource)
        {
            throw new InvalidOperationException("A view update is already in progress.");
        }
    }

    internal void VerifyConfigurationChange()
    {
        VerifyWrite();
        if (IsAddingNew)
        {
            throw new InvalidOperationException("Commit or cancel the draft before changing the view rules.");
        }
    }
}
