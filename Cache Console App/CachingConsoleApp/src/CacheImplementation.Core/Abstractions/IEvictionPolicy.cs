namespace CacheImplementation.Core.Abstractions;

/// <summary>
/// Pluggable eviction strategy. All methods are invoked while the caller holds its
/// own lock — implementations do not need to be independently thread-safe.
/// </summary>
public interface IEvictionPolicy<TKey> where TKey : notnull
{
    /// <summary>Called every time an existing key is read or updated.</summary>
    void KeyAccessed(TKey key);

    /// <summary>Called when a brand-new key is inserted into the cache.</summary>
    void KeyAdded(TKey key);

    /// <summary>Called when a key is explicitly removed or evicted.</summary>
    void KeyRemoved(TKey key);

    /// <summary>Returns the key that should be evicted next.</summary>
    TKey GetKeyToEvict();
}
