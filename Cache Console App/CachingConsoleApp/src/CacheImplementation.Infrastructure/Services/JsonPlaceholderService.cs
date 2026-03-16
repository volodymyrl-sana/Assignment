using System.Net.Http.Json;
using CacheImplementation.Core.Abstractions;
using CacheImplementation.Core.Models;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace CacheImplementation.Infrastructure.Services;

public sealed class JsonPlaceholderService : IRemoteDataService<int, TodoDto>
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<JsonPlaceholderService> _logger;
    private readonly IOptions<RemoteOptions> _remoteOptions;

    public JsonPlaceholderService(
        HttpClient httpClient,
        ILogger<JsonPlaceholderService> logger,
        IOptions<RemoteOptions> remoteOptions)
    {
        ArgumentNullException.ThrowIfNull(httpClient);
        ArgumentNullException.ThrowIfNull(logger);
        ArgumentNullException.ThrowIfNull(remoteOptions);

        _httpClient = httpClient;
        _logger = logger;
        _remoteOptions = remoteOptions;
    }

    public async Task<TodoDto?> FetchAsync(int id, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Fetching todo {TodoId} from remote API", id);

        var path = $"{_remoteOptions.Value.ResourcePath}/{id}";

        try
        {
            var response = await _httpClient
                .GetAsync(path, cancellationToken)
                .ConfigureAwait(false);

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning(
                    "Remote API returned non-success status {StatusCode} for todo {TodoId}",
                    (int)response.StatusCode, id);
                return null;
            }

            var todo = await response.Content
                .ReadFromJsonAsync<TodoDto>(cancellationToken: cancellationToken)
                .ConfigureAwait(false);

            _logger.LogInformation(
                "Successfully fetched todo {TodoId} from remote API. Title: {Title}",
                id, todo?.Title);

            return todo;
        }
        catch (HttpRequestException ex)
        {
            _logger.LogWarning(
                "HTTP request failed for todo {TodoId}: {ExceptionType} — {ErrorMessage} | InnerException: {InnerMessage}",
                id, ex.GetType().Name, ex.Message, ex.InnerException?.ToString());
            throw;
        }
        catch (TaskCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            _logger.LogWarning("Request timed out while fetching todo {TodoId}", id);
            throw;
        }
    }
}
