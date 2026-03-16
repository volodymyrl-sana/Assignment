using CacheImplementation.Core.Models;

namespace CacheImplementation.Core.Abstractions;

public interface ICache<TKey, TValue> where TKey : notnull
{
    /// <summary>
    /// Returns the cached value for <paramref name="key"/> if present; otherwise invokes
    /// <paramref name="factory"/>, stores the result, and returns it.
    /// </summary>
    Task<CacheResult<TValue>> GetOrAddAsync(
        TKey key,
        Func<CancellationToken, Task<TValue>> factory,
        CancellationToken cancellationToken = default);

    /// <summary>Returns true and the cached value when the key exists; false otherwise.</summary>
    bool TryGet(TKey key, out TValue? value);

    /// <summary>Adds or replaces a value. Evicts an entry via the configured eviction policy when at capacity.</summary>
    void Set(TKey key, TValue value);

    /// <summary>Removes the entry for <paramref name="key"/>. Returns true if it existed.</summary>
    bool Remove(TKey key);

    /// <summary>Returns true when the key exists without affecting eviction order.</summary>
    bool ContainsKey(TKey key);

    /// <summary>Removes all entries and resets eviction state.</summary>
    void Clear();

    /// <summary>Current number of entries in the cache.</summary>
    int Count { get; }
}
