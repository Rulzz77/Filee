// A cache that keeps at most a fixed number of entries and, when full, drops the one used longest ago. Unit tested
// (LruCacheTests).

using System.Diagnostics.CodeAnalysis;

namespace Filee.App.Controls;

/// <summary>
/// At most <see cref="Capacity"/> entries; adding one more drops the entry looked up or added longest ago. Not thread
/// safe: callers that share it across threads must synchronize access.
/// </summary>
internal sealed class LruCache<TKey, TValue> where TKey : notnull
{
    private readonly Dictionary<TKey, LinkedListNode<(TKey Key, TValue Value)>> _nodes;

    // Most recently used first.
    private readonly LinkedList<(TKey Key, TValue Value)> _order = new();

    internal LruCache(int capacity, IEqualityComparer<TKey>? comparer = null)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(capacity, 1);
        Capacity = capacity;
        _nodes = new Dictionary<TKey, LinkedListNode<(TKey Key, TValue Value)>>(comparer);
    }

    internal int Capacity { get; }

    internal int Count => _nodes.Count;

    /// <summary>The value for <paramref name="key"/>, which becomes the most recently used entry.</summary>
    internal bool TryGetValue(TKey key, [MaybeNullWhen(false)] out TValue value)
    {
        if (!_nodes.TryGetValue(key, out var node))
        {
            value = default;
            return false;
        }
        MoveToFront(node);
        value = node.Value.Value;
        return true;
    }

    /// <summary>
    /// Stores <paramref name="value"/> for <paramref name="key"/> as the most recently used entry, dropping the least
    /// recently used one when a new key finds the cache full; returns <paramref name="value"/>.
    /// </summary>
    internal TValue Add(TKey key, TValue value)
    {
        if (_nodes.TryGetValue(key, out var node))
        {
            node.Value = (key, value);
            MoveToFront(node);
            return value;
        }
        if (_nodes.Count >= Capacity)
        {
            // Full, so the list has a last entry: reuse its node for the new one.
            node = _order.Last!;
            _nodes.Remove(node.Value.Key);
            _order.RemoveLast();
            node.Value = (key, value);
            _order.AddFirst(node);
        }
        else
            node = _order.AddFirst((key, value));
        _nodes[key] = node;
        return value;
    }

    private void MoveToFront(LinkedListNode<(TKey Key, TValue Value)> node)
    {
        if (node == _order.First)
            return;
        _order.Remove(node);
        _order.AddFirst(node);
    }
}
