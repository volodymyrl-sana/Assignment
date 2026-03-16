using CacheImplementation.Core.Abstractions;
using CacheImplementation.Core.Models;
using Microsoft.Extensions.Options;
using static System.Console;

namespace CacheImplementation.Console;

public sealed class CacheInteractiveRunner
{
    private readonly ICache<int, TodoDto> _cache;
    private readonly IRemoteDataService<int, TodoDto> _remoteService;
    private readonly ConsoleRenderer _renderer;
    private readonly int _maxTodoId;

    public CacheInteractiveRunner(
        ICache<int, TodoDto> cache,
        IRemoteDataService<int, TodoDto> remoteService,
        ConsoleRenderer renderer,
        IOptions<RemoteOptions> remoteOptions)
    {
        ArgumentNullException.ThrowIfNull(cache);
        ArgumentNullException.ThrowIfNull(remoteService);
        ArgumentNullException.ThrowIfNull(renderer);
        ArgumentNullException.ThrowIfNull(remoteOptions);

        _cache         = cache;
        _remoteService = remoteService;
        _renderer      = renderer;
        _maxTodoId     = remoteOptions.Value.MaxTodoId;
    }

    public async Task RunAsync(CancellationToken cancellationToken = default)
    {
        _renderer.PrintSectionHeader("INTERACTIVE MODE");
        WriteLine($"  Enter a Todo ID (1–{_maxTodoId}) to fetch, or 'q' to quit.");
        WriteLine();

        while (!cancellationToken.IsCancellationRequested)
        {
            ForegroundColor = ConsoleColor.DarkCyan;
            Write("  Todo ID > ");
            ResetColor();

            var input = ReadLine()?.Trim();

            if (string.IsNullOrEmpty(input) || input.Equals("q", StringComparison.OrdinalIgnoreCase))
                break;

            if (!int.TryParse(input, out var id) || id < 1 || id > _maxTodoId)
            {
                ForegroundColor = ConsoleColor.DarkYellow;
                WriteLine($"  ⚠  Please enter a number between 1 and {_maxTodoId}.");
                ResetColor();
                WriteLine();
                continue;
            }

            try
            {
                var result = await _cache.GetOrAddAsync(
                    id,
                    ct => _remoteService.FetchAsync(id, ct)!,
                    cancellationToken);

                Write("  → ");
                _renderer.PrintResultBadge(result.IsCacheHit);
                WriteLine($"  {result.Value}");
                WriteLine($"     Cache size: {_cache.Count}");
            }
            catch (OperationCanceledException)
            {
                break;
            }
            catch (Exception ex)
            {
                _renderer.PrintRemoteError(ex);
            }

            WriteLine();
        }

        ForegroundColor = ConsoleColor.Cyan;
        WriteLine();
        WriteLine("  Goodbye!");
        ResetColor();
    }
}
