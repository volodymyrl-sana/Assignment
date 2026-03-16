using System.Diagnostics;
using FileReader.Contracts;
using FileReader.Options;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace FileReader.Decorators;

public sealed class LoggingDataServiceDecorator : DataServiceDecorator
{
    private readonly ILogger<LoggingDataServiceDecorator> _logger;
    private readonly DataServiceOptions _options;

    private readonly Dictionary<string, object?> _logScope;

    public LoggingDataServiceDecorator(
        IDataService inner,
        ILogger<LoggingDataServiceDecorator> logger,
        IOptions<DataServiceOptions> options) : base(inner)
    {
        _logger  = logger          ?? throw new ArgumentNullException(nameof(logger));
        _options = options?.Value  ?? throw new ArgumentNullException(nameof(options));

        _logScope = new Dictionary<string, object?>
        {
            ["Operation"] = _options.OperationName,
            ["Decorator"] = nameof(LoggingDataServiceDecorator),
            ["FilePath"]  = _options.FilePath
        };
    }

    public override async Task<IReadOnlyList<string>> GetLinesAsync(CancellationToken ct = default)
    {
        using var scope     = _logger.BeginScope(_logScope);
        var       stopwatch = Stopwatch.StartNew();

        _logger.LogInformation("Starting {Operation}", _options.OperationName);

        try
        {
            var lines = await _inner.GetLinesAsync(ct);

            stopwatch.Stop();

            _logger.LogInformation(
                "Completed LineCount={LineCount} ElapsedMilliseconds={ElapsedMilliseconds}",
                lines.Count, stopwatch.ElapsedMilliseconds);

            return lines;
        }
        catch (Exception ex)
        {
            stopwatch.Stop();

            _logger.LogError(
                ex,
                "Failed ElapsedMilliseconds={ElapsedMilliseconds}",
                stopwatch.ElapsedMilliseconds);

            throw;
        }
    }
}
