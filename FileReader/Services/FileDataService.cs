using FileReader.Contracts;
using FileReader.Options;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace FileReader.Services;

public sealed class FileDataService : IDataService
{
    private readonly string _filePath;
    private readonly IMemoryCache _cache;
    private readonly ILogger _logger;
    private readonly string _cacheKey;

    public FileDataService(IOptions<DataServiceOptions> options, IHostEnvironment env)
    {
        ArgumentNullException.ThrowIfNull(options);
        ArgumentNullException.ThrowIfNull(env);

        _filePath = Path.Combine(env.ContentRootPath, options.Value.FilePath);
        _cacheKey = $"file-lines::{_filePath}";

        // Local cache/logger setup kept in this class for simplicity.
        _cache = new MemoryCache(new MemoryCacheOptions());
        _logger = LoggerFactory
            .Create(builder => builder.AddConsole())
            .CreateLogger<FileDataService>();
    }

    public async Task<IReadOnlyList<string>> GetLinesAsync(CancellationToken ct = default)
    {
        if (_cache.TryGetValue(_cacheKey, out IReadOnlyList<string>? cached) && cached is not null)
        {
            _logger.LogInformation("Returning lines from local file cache. Count={Count}", cached.Count);
            return cached;
        }

        if (!File.Exists(_filePath))
        {
            _logger.LogError("Data file was not found at path {Path}", _filePath);
            throw new FileNotFoundException($"Data file not found.", _filePath);
        }

        var rawLines = await File.ReadAllLinesAsync(_filePath, ct);

        // Inline post-processing so callers always get normalized content.
        var normalizedLines = rawLines
            .Select(line => line.Trim())
            .Where(line => !string.IsNullOrWhiteSpace(line))
            .ToList();

        normalizedLines.Add($"#meta: source={Path.GetFileName(_filePath)} count={normalizedLines.Count}");

        _cache.Set(_cacheKey, normalizedLines, TimeSpan.FromMinutes(1));
        _logger.LogInformation("Loaded, normalized and cached {Count} lines", normalizedLines.Count);

        return normalizedLines;
    }
}
