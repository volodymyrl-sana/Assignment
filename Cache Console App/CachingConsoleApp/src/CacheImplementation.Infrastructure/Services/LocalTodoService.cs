using CacheImplementation.Core.Abstractions;
using CacheImplementation.Core.Models;
using Microsoft.Extensions.Logging;

namespace CacheImplementation.Infrastructure.Services;

public sealed class LocalTodoService : IRemoteDataService<int, TodoDto>
{
    private static readonly string[] Titles =
    [
        "delectus aut autem",
        "quis ut nam facilis et officia qui",
        "fugiat veniam minus",
        "et porro tempora",
        "laboriosam mollitia et enim quasi adipisci quia provident illum",
        "qui ullam ratione quibusdam voluptatem quia omnis",
        "illo expedita consequatur quia in",
        "quo adipisci enim quam ut ab",
        "molestiae perspiciatis ipsa",
        "illo est ratione doloremque quia maiores aut"
    ];

    private readonly ILogger<LocalTodoService> _logger;

    public LocalTodoService(ILogger<LocalTodoService> logger)
    {
        ArgumentNullException.ThrowIfNull(logger);
        _logger = logger;
    }

    public Task<TodoDto?> FetchAsync(int id, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Fetching todo {TodoId} from local stub", id);

        var todo = new TodoDto
        {
            Id        = id,
            UserId    = (id % 10) + 1,
            Title     = Titles[(id - 1) % Titles.Length],
            Completed = id % 3 == 0
        };

        return Task.FromResult<TodoDto?>(todo);
    }
}
