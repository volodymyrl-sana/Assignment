namespace CacheImplementation.Core.Abstractions;

/// <summary>Abstraction over a remote data source.</summary>
public interface IRemoteDataService<TKey, TValue>
{
    /// <summary>Fetches a single item by <paramref name="id"/>; returns <c>null</c> if not found.</summary>
    Task<TValue?> FetchAsync(TKey id, CancellationToken cancellationToken = default);
}
