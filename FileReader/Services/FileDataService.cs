using FileReader.Contracts;
using FileReader.Options;
using Microsoft.Extensions.Options;

namespace FileReader.Services;

public sealed class FileDataService : IDataService
{
    private readonly string _filePath;

    public FileDataService(IOptions<DataServiceOptions> options, IHostEnvironment env)
    {
        ArgumentNullException.ThrowIfNull(options);
        ArgumentNullException.ThrowIfNull(env);
        _filePath = Path.Combine(env.ContentRootPath, options.Value.FilePath);
    }

    public async Task<IReadOnlyList<string>> GetLinesAsync(CancellationToken ct = default)
    {
        if (!File.Exists(_filePath))
            throw new FileNotFoundException($"Data file not found.", _filePath);

        return await File.ReadAllLinesAsync(_filePath, ct);
    }
}
