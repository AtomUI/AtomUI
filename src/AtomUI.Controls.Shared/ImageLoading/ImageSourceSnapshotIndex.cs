namespace AtomUI.Controls;

internal sealed class ImageSourceSnapshotIndex(int maxEntries)
{
    private sealed class Entry
    {
        public LinkedListNode<ImageSourceSnapshot>? Node;
        public long LastCommit;
        public int Pending;
    }

    private readonly object _gate = new();
    private readonly Dictionary<ImageSourceKey, Entry> _entries = [];
    private readonly LinkedList<ImageSourceSnapshot> _lru = [];
    private long _generation;

    internal bool TryGet(ImageSourceKey key, out ImageSourceSnapshot? snapshot)
    {
        lock (_gate)
        {
            if (_entries.TryGetValue(key, out var entry) && entry.Node is { } node)
            {
                _lru.Remove(node);
                _lru.AddFirst(node);
                snapshot = node.Value;
                return true;
            }
            snapshot = null;
            return false;
        }
    }

    internal Resolution BeginResolution(ImageSourceKey key)
    {
        lock (_gate)
        {
            var generation = checked(++_generation);
            GetOrCreate(key).Pending++;
            return new Resolution(this, key, generation);
        }
    }

    internal bool TryCommit(ImageSourceSnapshot snapshot)
    {
        lock (_gate)
        {
            var entry = GetOrCreate(snapshot.SourceKey);
            if (entry.LastCommit > snapshot.CommitGeneration)
            {
                return false;
            }

            // Persistent snapshots can predate this loader and carry a higher generation.
            _generation = Math.Max(_generation, snapshot.CommitGeneration);
            entry.LastCommit = snapshot.CommitGeneration;
            if (entry.Node is { } node)
            {
                node.Value = snapshot;
                _lru.Remove(node);
                _lru.AddFirst(node);
            }
            else
            {
                entry.Node = _lru.AddFirst(snapshot);
            }
            if (_lru.Count > maxEntries)
            {
                RemoveCore(_lru.Last!.Value.SourceKey);
            }
            return true;
        }
    }

    internal void Remove(ImageSourceKey key)
    {
        lock (_gate)
        {
            RemoveCore(key);
        }
    }

    internal bool RemoveIfNotNewer(ImageSourceKey key, long generation)
    {
        lock (_gate)
        {
            if (_entries.TryGetValue(key, out var entry))
            {
                if (entry.LastCommit > generation)
                {
                    return false;
                }
                entry.LastCommit = generation;
                RemoveCore(key);
            }
            return true;
        }
    }

    internal void Clear(string? partitionHash)
    {
        lock (_gate)
        {
            // In-flight reads still own their counters. The pipeline epoch rejects their late writes.
            foreach (var key in _entries.Keys.Where(key => partitionHash is null || key.PartitionHash == partitionHash).ToArray())
            {
                _entries[key].LastCommit = 0;
                RemoveCore(key);
            }
        }
    }

    private Entry GetOrCreate(ImageSourceKey key)
    {
        if (!_entries.TryGetValue(key, out var entry))
        {
            entry = new Entry();
            _entries.Add(key, entry);
        }
        return entry;
    }

    private void RemoveCore(ImageSourceKey key)
    {
        if (!_entries.TryGetValue(key, out var entry))
        {
            return;
        }
        if (entry.Node is { } node)
        {
            _lru.Remove(node);
            entry.Node = null;
        }
        // A slower read of the same source must not restore an older snapshot after eviction.
        if (entry.Pending == 0)
        {
            _entries.Remove(key);
        }
    }

    private void EndResolution(ImageSourceKey key)
    {
        lock (_gate)
        {
            var entry = _entries[key];
            if (--entry.Pending == 0 && entry.Node is null)
            {
                _entries.Remove(key);
            }
        }
    }

    internal sealed class Resolution(ImageSourceSnapshotIndex index, ImageSourceKey key, long generation) : IDisposable
    {
        private ImageSourceSnapshotIndex? _index = index;

        internal long Generation { get; } = generation;

        public void Dispose() => Interlocked.Exchange(ref _index, null)?.EndResolution(key);
    }
}
