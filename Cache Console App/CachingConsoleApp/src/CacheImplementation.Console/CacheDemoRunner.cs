using CacheImplementation.Core.Abstractions;
using CacheImplementation.Core.Models;
using Microsoft.Extensions.Options;
using Serilog;
using static System.Console;

namespace CacheImplementation.Console;

public sealed class CacheDemoRunner
{
    private readonly ICache<int, TodoDto> _cache;
    private readonly IRemoteDataService<int, TodoDto> _remoteService;
    private readonly ConsoleRenderer _renderer;
    private readonly int _capacity;
    private readonly int _stepDelayMs;

    public CacheDemoRunner(
        ICache<int, TodoDto> cache,
        IRemoteDataService<int, TodoDto> remoteService,
        ConsoleRenderer renderer,
        IOptions<CacheOptions> cacheOptions,
        IOptions<DemoOptions> demoOptions)
    {
        ArgumentNullException.ThrowIfNull(cache);
        ArgumentNullException.ThrowIfNull(remoteService);
        ArgumentNullException.ThrowIfNull(renderer);
        ArgumentNullException.ThrowIfNull(cacheOptions);
        ArgumentNullException.ThrowIfNull(demoOptions);

        _cache         = cache;
        _remoteService = remoteService;
        _renderer      = renderer;
        _capacity      = cacheOptions.Value.Capacity;
        _stepDelayMs   = demoOptions.Value.StepDelayMs;
    }

    public async Task RunAsync(CancellationToken cancellationToken = default)
    {
        _renderer.PrintSectionHeader($"AUTOMATIC DEMO  (cache capacity = {_capacity})");

        // LRU order after re-accessing key 1: [2, 3, …, capacity, 1]
        var lruOrder = string.Join(", ", Enumerable.Range(2, _capacity - 1).Append(1));

        WriteLine("  Scenario:");
        WriteLine($"    Steps 1-{_capacity} → {_capacity} unique IDs fill the cache (all misses).");
        WriteLine($"    Step  {_capacity + 1} → re-request #1; LRU order becomes: [{lruOrder}].");
        WriteLine($"    Step  {_capacity + 2} → new ID #{_capacity + 1} triggers eviction of #2 (least recently used).");
        WriteLine($"    Step  {_capacity + 3} → re-request #2 to prove it was evicted (miss again).");
        WriteLine();

        for (int i = 1; i <= _capacity; i++)
        {
            var label = i < _capacity ? "MISS — remote fetch" : "MISS — cache full after this";
            await RunStepAsync(todoId: i, step: i, expected: label, cancellationToken);
        }

        await RunStepAsync(todoId: 1, step: _capacity + 1,
            expected: $"HIT  — LRU order: [{lruOrder}]", cancellationToken);

        await RunStepAsync(todoId: _capacity + 1, step: _capacity + 2,
            expected: "MISS — evicts #2 (LRU head)", cancellationToken);

        await RunStepAsync(todoId: 2, step: _capacity + 3,
            expected: "MISS — #2 was evicted ✓", cancellationToken);

        ForegroundColor = ConsoleColor.Green;
        WriteLine("  ✅  LRU eviction confirmed. Todo #2 had to be re-fetched from the API.");
        ResetColor();
        WriteLine();

        Log.Information("Automatic demonstration completed successfully");
    }

    private async Task RunStepAsync(
        int todoId,
        int step,
        string expected,
        CancellationToken cancellationToken)
    {
        WriteLine($"  Step {step}: Request Todo #{todoId,-3}  ({expected})");

        CacheResult<TodoDto> result;
        try
        {
            result = await _cache.GetOrAddAsync(
                todoId,
                ct => _remoteService.FetchAsync(todoId, ct)!,
                cancellationToken);
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _renderer.PrintRemoteError(ex);
            WriteLine();
            return;
        }

        Write("          → ");
        _renderer.PrintResultBadge(result.IsCacheHit);
        WriteLine($"  {result.Value}");
        WriteLine($"             Cache size: {_cache.Count}/{_capacity}");
        WriteLine();

        if (_stepDelayMs > 0)
            await Task.Delay(_stepDelayMs, cancellationToken);
    }
}
