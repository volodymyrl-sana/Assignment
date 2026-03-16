using CacheImplementation.Core.Abstractions;

namespace CacheImplementation.Infrastructure.Caching;

public sealed class LruEvictionPolicy<TKey> : IEvictionPolicy<TKey> where TKey : notnull
{
    private readonly LinkedList<TKey> _accessOrder = new();
    private readonly Dictionary<TKey, LinkedListNode<TKey>> _nodeMap = new();

    public void KeyAdded(TKey key)
    {
        if (_nodeMap.ContainsKey(key))
            throw new InvalidOperationException(
                $"Key '{key}' is already tracked by the eviction policy. Call KeyAccessed instead.");

        var node = _accessOrder.AddLast(key);
        _nodeMap[key] = node;
    }

    public void KeyAccessed(TKey key)
    {
        if (!_nodeMap.TryGetValue(key, out var node))
            return;

        _accessOrder.Remove(node);
        _accessOrder.AddLast(node);
    }

    public void KeyRemoved(TKey key)
    {
        if (!_nodeMap.TryGetValue(key, out var node))
            return;

        _accessOrder.Remove(node);
        _nodeMap.Remove(key);
    }

    public TKey GetKeyToEvict()
    {
        if (_accessOrder.First is null)
            throw new InvalidOperationException("No keys are tracked; cannot determine eviction candidate.");

        return _accessOrder.First.Value;
    }
}
