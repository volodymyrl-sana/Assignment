namespace CacheImplementation.Infrastructure.Caching;

/// <summary>Mutable so Set() can update the value in-place without reallocating the dictionary entry.</summary>
internal sealed class CacheItem<TValue>
{
    public TValue Value { get; set; }

    public CacheItem(TValue value) => Value = value;
}
