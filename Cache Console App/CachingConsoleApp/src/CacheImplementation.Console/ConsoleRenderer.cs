using CacheImplementation.Core.Exceptions;
using static System.Console;

namespace CacheImplementation.Console;

public sealed class ConsoleRenderer
{
    public void PrintHeader(int capacity)
    {
        ForegroundColor = ConsoleColor.Cyan;
        WriteLine();
        WriteLine("  ╔══════════════════════════════════════════════════════════════╗");
        WriteLine("  ║   In-Memory LRU Cache Demo  ·  .NET 8 / C#                  ║");
        WriteLine("  ║   Strategy Pattern · DI · Options · Serilog · HttpClientFactory ║");
        WriteLine("  ╚══════════════════════════════════════════════════════════════╝");
        ResetColor();
        WriteLine();
        WriteLine("  Data source : http://dummyjson.com/todos/{id}");
        WriteLine("  Eviction    : LRU  (pluggable via IEvictionPolicy<TKey>)");
        WriteLine($"  Capacity    : {capacity} entries  (set in appsettings.json)");
        WriteLine("  Logging     : Serilog  (structured, configured from appsettings.json)");
        WriteLine();
    }

    public void PrintSectionHeader(string title)
    {
        ForegroundColor = ConsoleColor.Yellow;
        WriteLine($"  ┌─ {title} " + new string('─', Math.Max(0, 56 - title.Length)));
        ResetColor();
        WriteLine();
    }

    public void PrintResultBadge(bool isCacheHit)
    {
        if (isCacheHit)
        {
            BackgroundColor = ConsoleColor.DarkGreen;
            ForegroundColor = ConsoleColor.White;
            Write(" HIT  ");
        }
        else
        {
            BackgroundColor = ConsoleColor.DarkMagenta;
            ForegroundColor = ConsoleColor.White;
            Write(" MISS ");
        }
        ResetColor();
    }

    /// <summary>
    /// Maps typed remote exceptions to user-facing messages with appropriate colouring.
    /// Non-remote/unexpected exceptions fall back to the raw message.
    /// </summary>
    public void PrintRemoteError(Exception ex)
    {
        ForegroundColor = ConsoleColor.Red;

        var message = ex switch
        {
            RemoteDataNotFoundException notFound => $"Not found — {notFound.Message}",
            RemoteTimeoutException timeout       => $"Timed out — {timeout.Message}",
            RemoteServiceException remote        => $"Remote error — {remote.Message}",
            _                                    => ex.Message
        };

        WriteLine($"  ✗  {message}");
        ResetColor();
    }
}
