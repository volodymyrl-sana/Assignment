using CacheImplementation.Core.Abstractions;
using CacheImplementation.Core.Models;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace CacheImplementation.Infrastructure.Caching;

public sealed class InMemoryCache<TKey, TValue> : ICache<TKey, TValue> where TKey : notnull
{
    private readonly Dictionary<TKey, CacheItem<TValue>> _store = new();
    private readonly IEvictionPolicy<TKey> _evictionPolicy;
    private readonly ILogger<InMemoryCache<TKey, TValue>> _logger;
    private readonly int _capacity;
    private readonly object _syncLock = new();

    public InMemoryCache(
        IEvictionPolicy<TKey> evictionPolicy,
        IOptions<CacheOptions> options,
        ILogger<InMemoryCache<TKey, TValue>> logger)
    {
        ArgumentNullException.ThrowIfNull(evictionPolicy);
        ArgumentNullException.ThrowIfNull(options);
        ArgumentNullException.ThrowIfNull(logger);

        if (options.Value.Capacity < 2)
            throw new ArgumentOutOfRangeException(nameof(options), "Cache capacity must be at least 2.");

        _evictionPolicy = evictionPolicy;
        _logger = logger;
        _capacity = options.Value.Capacity;
    }

    public int Count
    {
        get
        {
            lock (_syncLock)
                return _store.Count;
        }
    }

    public bool TryGet(TKey key, out TValue? value)
    {
        lock (_syncLock)
        {
            if (_store.TryGetValue(key, out var item))
            {
                _evictionPolicy.KeyAccessed(key);
                _logger.LogInformation("Cache hit for key {Key}", key);
                value = item.Value;
                return true;
            }

            _logger.LogInformation("Cache miss for key {Key}", key);
            value = default;
            return false;
        }
    }

    public void Set(TKey key, TValue value)
    {
        lock (_syncLock)
        {
            if (_store.TryGetValue(key, out var existing))
            {
                existing.Value = value;
                _evictionPolicy.KeyAccessed(key);
                _logger.LogInformation("Cache updated existing key {Key}", key);
                return;
            }

            if (_store.Count >= _capacity)
                Evict();

            _store[key] = new CacheItem<TValue>(value);
            _evictionPolicy.KeyAdded(key);
            _logger.LogInformation("Cache added key {Key} (Count: {Count}, Capacity: {Capacity})",
                key, _store.Count, _capacity);
        }
    }

    public bool Remove(TKey key)
    {
        lock (_syncLock)
        {
            if (!_store.Remove(key))
                return false;

            _evictionPolicy.KeyRemoved(key);
            _logger.LogInformation("Cache removed key {Key}", key);
            return true;
        }
    }

    public bool ContainsKey(TKey key)
    {
        lock (_syncLock)
            return _store.ContainsKey(key);
    }

    public void Clear()
    {
        lock (_syncLock)
        {
            var keys = _store.Keys.ToArray();
            _store.Clear();
            foreach (var key in keys)
                _evictionPolicy.KeyRemoved(key);
            _logger.LogInformation("Cache cleared ({Count} entries removed)", keys.Length);
        }
    }

    /// <inheritdoc/>
    public async Task<CacheResult<TValue>> GetOrAddAsync(
        TKey key,
        Func<CancellationToken, Task<TValue>> factory,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(factory);

        if (TryGet(key, out var cached))
            return CacheResult<TValue>.Hit(cached!);

        // Factory is called outside the lock intentionally. Concurrent misses for the
        // same key may each invoke the factory (thundering-herd trade-off); avoiding that
        // would require a per-key semaphore, which is out of scope for this demo.
        var value = await factory(cancellationToken).ConfigureAwait(false);

        Set(key, value);
        return CacheResult<TValue>.Miss(value);
    }

    private void Evict()
    {
        var evictedKey = _evictionPolicy.GetKeyToEvict();
        _store.Remove(evictedKey);
        _evictionPolicy.KeyRemoved(evictedKey);
        _logger.LogInformation("Cache evicted key {EvictedKey} due to capacity limit {Capacity}",
            evictedKey, _capacity);
    }
}
