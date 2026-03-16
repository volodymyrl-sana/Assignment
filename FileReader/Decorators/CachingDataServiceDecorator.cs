using FileReader.Contracts;
using FileReader.Options;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace FileReader.Decorators;

public sealed class CachingDataServiceDecorator : DataServiceDecorator
{
    private readonly IMemoryCache _cache;
    private readonly ILogger<CachingDataServiceDecorator> _logger;
    private readonly DataServiceOptions _options;
    private readonly Dictionary<string, object?> _logScope;

    public CachingDataServiceDecorator(
        IDataService inner,
        IMemoryCache cache,
        ILogger<CachingDataServiceDecorator> logger,
        IOptions<DataServiceOptions> options) : base(inner)
    {
        _cache   = cache          ?? throw new ArgumentNullException(nameof(cache));
        _logger  = logger         ?? throw new ArgumentNullException(nameof(logger));
        _options = options?.Value ?? throw new ArgumentNullException(nameof(options));

        _logScope = new Dictionary<string, object?>
        {
            ["Operation"] = _options.OperationName,
            ["Decorator"] = nameof(CachingDataServiceDecorator),
            ["CacheKey"]  = _options.CacheKey
        };
    }

    public override async Task<IReadOnlyList<string>> GetLinesAsync(CancellationToken ct = default)
    {
        using var scope = _logger.BeginScope(_logScope);

        if (_cache.TryGetValue(_options.CacheKey, out IReadOnlyList<string>? cached) && cached is not null)
        {
            _logger.LogInformation("Cache hit. CachedLineCount={CachedLineCount}", cached.Count);
            return cached;
        }

        _logger.LogInformation("Cache miss.");

        var lines = await _inner.GetLinesAsync(ct);

        var entryOptions = new MemoryCacheEntryOptions()
            .SetAbsoluteExpiration(TimeSpan.FromMinutes(_options.CacheExpirationMinutes));

        _cache.Set(_options.CacheKey, lines, entryOptions);

        _logger.LogInformation(
            "Cache populated. LineCount={LineCount} ExpirationMinutes={ExpirationMinutes}",
            lines.Count, _options.CacheExpirationMinutes);

        return lines;
    }
}
