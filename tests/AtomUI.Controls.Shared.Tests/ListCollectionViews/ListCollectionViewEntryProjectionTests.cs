using AtomUI.Controls.Data;
using Shouldly;
using Xunit;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using PropertyChangedEventHandler = System.ComponentModel.PropertyChangedEventHandler;

namespace AtomUI.Controls.Shared.Tests.ListCollectionViews;

public class ListCollectionViewEntryProjectionTests
{
    [Fact]
    public void Bridge_Maps_Duplicate_Occurrences_Without_Item_Lookup()
    {
        var repeated = new ThrowingEqualityRow();
        var view     = new ListCollectionView(new[] { repeated, repeated });
        var bridge   = view.ShouldBeAssignableTo<IListCollectionEntryView>();

        bridge.TryGetSourceEntry(0, out var first).ShouldBeTrue();
        bridge.TryGetSourceEntry(1, out var second).ShouldBeTrue();
        first!.Id.ShouldNotBe(second!.Id);
        bridge.TryGetSourceIndex(first.Id, out var firstIndex).ShouldBeTrue();
        bridge.TryGetSourceIndex(second.Id, out var secondIndex).ShouldBeTrue();
        firstIndex.ShouldBe(0);
        secondIndex.ShouldBe(1);
        bridge.TryGetViewNode(1, out var node).ShouldBeTrue();
        node!.Entry.ShouldBeSameAs(second);
        view.GetItemAt(1).ShouldBeSameAs(repeated);
    }

    [Fact]
    public void ObservableCollection_Changes_Use_Indexed_Entry_Transactions()
    {
        var repeated = new ThrowingEqualityRow();
        var source = new ObservableCollection<object?> { repeated, repeated, "last" };
        var view = new ListCollectionView(source);
        var bridge = view.ShouldBeAssignableTo<IListCollectionEntryView>();
        var callbacks = new List<string>();
        bridge.EntryChangePrepared += (_, e) =>
        {
            callbacks.Add("prepared");
            if (e.ChangeSet.Action == NotifyCollectionChangedAction.Remove)
            {
                e.ChangeSet.OldEntries.Count.ShouldBe(1);
            }
            else
            {
                e.ChangeSet.NewEntries.Count.ShouldBe(1);
                ListCollectionEntry? preparedEntry;
                bridge.TryGetSourceEntry(e.ChangeSet.NewStartingIndex, out preparedEntry).ShouldBeTrue();
            }
        };
        view.CollectionChanged += (_, _) => callbacks.Add("collection");
        bridge.EntryChangeCommitted += (_, _) => callbacks.Add("committed");

        var secondId = bridge.LogicalEntries[1].Id;
        source.RemoveAt(0);

        callbacks.ShouldBe(["prepared", "collection", "committed"]);
        bridge.TryGetSourceIndex(secondId, out var secondIndex).ShouldBeTrue();
        secondIndex.ShouldBe(0);
        view.GetItemAt(0).ShouldBeSameAs(repeated);
    }

    /// <summary>
    /// Verifies that reusing a suspended view includes edits made in its absence and delivers subsequent
    /// indexed changes exactly once, even after a second suspend and resume cycle.
    /// </summary>
    [Fact]
    public void Resuming_Source_Tracking_Reconciles_Missed_Changes_And_Subscribes_Once()
    {
        var source = new ObservableCollection<object?> { "first" };
        var view = new ListCollectionView(source);
        var entries = view.ShouldBeAssignableTo<IListCollectionEntryView>();
        var changes = new List<NotifyCollectionChangedAction>();
        entries.EntryChangePrepared += (_, e) => changes.Add(e.ChangeSet.Action);

        for (var cycle = 0; cycle < 2; cycle++)
        {
            changes.Clear();
            view.SuspendSourceTracking();
            source.Clear();
            source.Add("replacement");
            changes.ShouldBeEmpty();

            view.TryResumeSourceTracking().ShouldBeTrue();
            view.TryResumeSourceTracking().ShouldBeFalse();
            source.Add("added");
            changes.ShouldBe([NotifyCollectionChangedAction.Reset, NotifyCollectionChangedAction.Add]);
            entries.SourceEntryCount.ShouldBe(2);
            view.GetItemAt(0).ShouldBe("replacement");
            view.GetItemAt(1).ShouldBe("added");
        }
    }

    [Fact]
    public void Malformed_Indexed_Notification_Is_Rejected()
    {
        var source = new TestCollection { 1 };
        var view = new ListCollectionView(source);

        Should.Throw<InvalidOperationException>(() => source.Raise(
            new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Add, 2)));
    }

    [Fact]
    public void Sorted_Projection_Maps_View_Nodes_Back_To_Source_Occurrences()
    {
        var repeated = new ProjectionRow(2);
        var first    = new ProjectionRow(3);
        var source   = new ObservableCollection<object?> { first, repeated, repeated };
        var view     = new ListCollectionView(source);
        view.SortDescriptions.Add(ListSortDescription.FromComparer(
            Comparer<object>.Create((left, right) =>
                ((ProjectionRow)left).Order.CompareTo(((ProjectionRow)right).Order))));
        var bridge = view.ShouldBeAssignableTo<IListCollectionEntryView>();

        bridge.TryGetSourceEntry(0, out var firstEntry).ShouldBeTrue();
        bridge.TryGetSourceEntry(1, out var repeatedEntry).ShouldBeTrue();
        bridge.TryGetSourceEntry(2, out var secondRepeatedEntry).ShouldBeTrue();
        bridge.TryGetViewNode(0, out var firstNode).ShouldBeTrue();
        bridge.TryGetViewNode(1, out var repeatedNode).ShouldBeTrue();
        bridge.TryGetViewNode(2, out var secondRepeatedNode).ShouldBeTrue();

        firstNode!.Entry!.Id.ShouldBe(repeatedEntry!.Id);
        repeatedNode!.Entry!.Id.ShouldBe(secondRepeatedEntry!.Id);
        secondRepeatedNode!.Entry!.Id.ShouldBe(firstEntry!.Id);
        bridge.TryGetSourceIndex(secondRepeatedNode.Entry.Id, out var secondRepeatedSourceIndex).ShouldBeTrue();
        secondRepeatedSourceIndex.ShouldBe(0);

        view.PageSize = 1;
        view.MoveToPage(1).ShouldBeTrue();
        bridge.LogicalEntries.ShouldBe([repeatedEntry, secondRepeatedEntry, firstEntry]);
        bridge.TryGetViewNode(0, out var pageNode).ShouldBeTrue();
        pageNode!.Entry.ShouldBeSameAs(secondRepeatedEntry);
        bridge.TryGetViewIndex(firstEntry.Id, out _).ShouldBeFalse();
    }

    [Fact]
    public void Filtered_Projection_Refreshes_Entry_Identity_After_Indexed_Move()
    {
        var first    = new ProjectionRow(1);
        var repeated = new ProjectionRow(2);
        var source   = new ObservableCollection<object?> { first, repeated, repeated };
        var view     = new ListCollectionView(source);
        view.Filter = item => ((ProjectionRow)item).Order > 1;
        var bridge = view.ShouldBeAssignableTo<IListCollectionEntryView>();
        var movedEntryId = bridge.LogicalEntries[0].Id;

        source.Move(1, 2);

        bridge.TryGetViewNode(0, out var node).ShouldBeTrue();
        node!.Entry!.Id.ShouldNotBe(movedEntryId);
        bridge.TryGetViewNode(1, out var movedNode).ShouldBeTrue();
        movedNode!.Entry!.Id.ShouldBe(movedEntryId);
        bridge.TryGetSourceIndex(movedEntryId, out var sourceIndex).ShouldBeTrue();
        sourceIndex.ShouldBe(2);
    }

    [Fact]
    public void Grouped_Projection_Leaves_Group_Headers_Unselectable_And_Maps_Leaves()
    {
        var first  = new GroupedProjectionRow("a", 1);
        var second = new GroupedProjectionRow("b", 2);
        var source = new ObservableCollection<object?> { first, second };
        var view   = new ListCollectionView(source);
        view.GroupDescriptions.Add(new ListGroupDescription(item => ((GroupedProjectionRow)item!).Group));
        var bridge = view.ShouldBeAssignableTo<IListCollectionEntryView>();

        bridge.TryGetViewNode(0, out var firstHeader).ShouldBeTrue();
        firstHeader!.IsGroupHeader.ShouldBeTrue();
        bridge.TryGetViewNode(1, out var firstLeaf).ShouldBeTrue();
        firstLeaf!.Entry!.Item.ShouldBeSameAs(first);
        bridge.TryGetViewNode(2, out var secondHeader).ShouldBeTrue();
        secondHeader!.IsGroupHeader.ShouldBeTrue();
        bridge.TryGetViewNode(3, out var secondLeaf).ShouldBeTrue();
        secondLeaf!.Entry!.Item.ShouldBeSameAs(second);
        bridge.LogicalEntries.ShouldBe([firstLeaf.Entry, secondLeaf.Entry]);

        source.Add(first);
        view.PageSize = 1;
        view.TotalItemCount.ShouldBe(3);
        view.MoveToPage(1).ShouldBeTrue();
        view.Count.ShouldBe(2);
        bridge.TryGetViewNode(0, out var secondPageHeader).ShouldBeTrue();
        secondPageHeader!.IsGroupHeader.ShouldBeTrue();
        bridge.TryGetViewNode(1, out var secondPageLeaf).ShouldBeTrue();
        secondPageLeaf!.Entry!.Item.ShouldBeSameAs(first);
        bridge.TryGetSourceIndex(secondPageLeaf.Entry.Id, out var repeatedSourceIndex).ShouldBeTrue();
        repeatedSourceIndex.ShouldBe(2);
        bridge.LogicalEntries.ShouldBe([firstLeaf.Entry, secondPageLeaf.Entry, secondLeaf.Entry]);

        view.MoveToPage(2).ShouldBeTrue();
        bridge.TryGetViewNode(1, out var lastPageLeaf).ShouldBeTrue();
        lastPageLeaf!.Entry!.Item.ShouldBeSameAs(second);
    }

    /// <summary>
    /// Changing page size rebuilds the entry projection once, including when a page move is cancelled.
    /// </summary>
    [Fact]
    public void Page_Size_Changes_Project_Entries_Once_And_Preserve_A_Cancelled_Move()
    {
        var rows = new ObservableCollection<int>(Enumerable.Range(0, 2000));
        var view = new ListCollectionView(rows);
        var calls = 0;
        view.Filter = _ =>
        {
            calls++;
            return true;
        };

        calls = 0;
        view.PageSize = 100;
        calls.ShouldBe(rows.Count);
        view.MoveToPage(1).ShouldBeTrue();

        view.PageChanging += (_, e) => e.Cancel = true;
        calls = 0;
        view.PageSize = 20;
        calls.ShouldBe(rows.Count);
        view.PageIndex.ShouldBe(1);
        view.Count.ShouldBe(20);
        view.TryGetViewNode(0, out var first).ShouldBeTrue();
        first!.Item.ShouldBe(20);
    }

    /// <summary>
    /// Sharing or refreshing a view must preserve the root rule handler until its last observer detaches.
    /// </summary>
    [Fact]
    public void Group_Rule_Subscription_Survives_Refresh_And_Ends_When_The_Last_View_Removes_It()
    {
        var rule = new CountingGroupDescription();
        var rows = new[] { "a", "b", "c" };
        var first = new ListCollectionView(rows) { PageSize = 1 };
        first.GroupDescriptions.Add(rule);
        first.MoveToPage(1).ShouldBeTrue();
        first.Refresh();
        rule.Adds.ShouldBe(1);
        rule.Removes.ShouldBe(0);

        var second = new ListCollectionView(rows);
        second.GroupDescriptions.Add(rule);
        first.GroupDescriptions.Clear();
        rule.Adds.ShouldBe(1);
        rule.Removes.ShouldBe(0);
        second.GroupDescriptions.Clear();
        rule.Removes.ShouldBe(1);
    }

    /// <summary>
    /// Verifies that the page unit is one group membership and that range selection still sees each slot once.
    /// </summary>
    [Fact]
    public void Membership_Paging_Emits_Each_Path_Once_Without_Regrouping()
    {
        var first = new object();
        var second = new object();
        var calls = 0;
        using var view = new ListCollectionView(new[] { first, second });
        view.GroupDescriptions.Add(new ListGroupDescription(item =>
        {
            calls++;
            return ReferenceEquals(item, first) ? new[] { "A", "B" } : new[] { "B" };
        }));
        view.PageSize = 2;
        calls = 0;
        view.TotalItemCount.ShouldBe(3);
        view.FilteredCount.ShouldBe(2);
        view.PageCount.ShouldBe(2);
        view.LogicalEntries.Count.ShouldBe(2);
        view.GetViewIndexes(view.LogicalEntries[0].Id).ShouldBe([1, 3]);
        view.MoveToNextPage().ShouldBeTrue();
        view.Count.ShouldBe(2);
        view.GetItemAt(0).ShouldBeOfType<GroupListItemData>().Content.ShouldBe("B");
        view.GetItemAt(1).ShouldBeSameAs(second);
        calls.ShouldBe(0);
    }

    /// <summary>
    /// A view edit must target the visible occurrence even when a hidden record compares equal to it.
    /// </summary>
    [Fact]
    public void Filtered_RemoveAt_And_Draft_Cancellation_Keep_Equal_Source_Slots()
    {
        var hidden = new EqualRecord();
        var visible = new EqualRecord();
        var source = new ObservableCollection<EqualRecord> { hidden, visible };
        using var view = new ListCollectionView(source) { Filter = x => ReferenceEquals(x, visible) };
        view.RemoveAt(0);
        source.Single().ShouldBeSameAs(hidden);
        view.Count.ShouldBe(0);
        var draft = view.AddNew();
        view.GetItemAt(0).ShouldBeSameAs(draft);
        view.CancelNew();
        source.Single().ShouldBeSameAs(hidden);
        view.SourceCount.ShouldBe(1);
        view.Count.ShouldBe(0);
    }

    /// <summary>
    /// A failed callback leaves the last committed rows and identity map readable until recovery.
    /// </summary>
    [Fact]
    public void Failed_Filter_Does_Not_Publish_A_Partial_Source_Change()
    {
        var source = new ObservableCollection<int> { 1, 2, 3 };
        using var view = new ListCollectionView(source);
        var fail = false;
        view.Filter = _ => fail ? throw new InvalidOperationException() : true;
        var id = view.LogicalEntries[1].Id;
        fail = true;
        Should.Throw<InvalidOperationException>(() => source.RemoveAt(0));
        view.NeedsRefresh.ShouldBeTrue();
        view.GetItemAt(0).ShouldBe(1);
        view.TryGetSourceIndex(id, out var before).ShouldBeTrue();
        before.ShouldBe(1);
        fail = false;
        view.Refresh();
        view.GetItemAt(0).ShouldBe(2);
        view.TryGetSourceIndex(id, out var after).ShouldBeTrue();
        after.ShouldBe(0);
    }

    /// <summary>
    /// A combined rule, size and page change exposes only the final page when the outer deferral closes.
    /// </summary>
    [Fact]
    public void Deferred_Projection_Publishes_Only_The_Final_Slice()
    {
        using var view = new ListCollectionView(Enumerable.Range(0, 10).ToArray()) { PageSize = 3 };
        view.MoveToPage(2);
        var pages = new List<int[]>();
        view.CollectionChanged += (_, _) => pages.Add(view.Cast<int>().ToArray());
        using (view.DeferRefresh())
        {
            view.Filter = item => (int)item % 2 == 0;
            using (view.DeferRefresh())
            {
                view.PageSize = 2;
                view.MoveToPage(1);
            }
            pages.ShouldBeEmpty();
        }
        pages.Single().ShouldBe([4, 6]);
    }

    private sealed record EqualRecord;

    private sealed class CountingGroupDescription() : ListGroupDescription(item => item as string)
    {
        public int Adds { get; private set; }
        public int Removes { get; private set; }

        protected override event PropertyChangedEventHandler? PropertyChanged
        {
            add
            {
                Adds++;
                base.PropertyChanged += value;
            }
            remove
            {
                Removes++;
                base.PropertyChanged -= value;
            }
        }
    }

    private sealed class ThrowingEqualityRow
    {
        public override bool Equals(object? obj) => throw new InvalidOperationException("Equals must not be called.");
        public override int GetHashCode() => throw new InvalidOperationException("GetHashCode must not be called.");
    }

    private sealed class TestCollection : ObservableCollection<object?>
    {
        public void Raise(NotifyCollectionChangedEventArgs args) => OnCollectionChanged(args);
    }

    private sealed class ProjectionRow
    {
        public int Order { get; }

        public ProjectionRow(int order)
        {
            Order = order;
        }
    }

    private sealed class GroupedProjectionRow
    {
        public string Group { get; }
        public int Order { get; }

        public GroupedProjectionRow(string group, int order)
        {
            Group = group;
            Order = order;
        }
    }
}
