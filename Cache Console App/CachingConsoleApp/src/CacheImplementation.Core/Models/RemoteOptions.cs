using System.ComponentModel.DataAnnotations;

namespace CacheImplementation.Core.Models;

/// <summary>Bound to the "Remote" section of appsettings.json.</summary>
public sealed class RemoteOptions
{
    public const string SectionName = "Remote";

    [Required]
    public string BaseUrl { get; init; } = "http://dummyjson.com/";

    [Range(1, 300)]
    public int TimeoutSeconds { get; init; } = 10;

    /// <summary>Relative resource path appended to BaseUrl (e.g. "todos").</summary>
    [Required]
    public string ResourcePath { get; init; } = "todos";

    /// <summary>Upper bound of valid IDs on the remote API.</summary>
    [Range(1, int.MaxValue)]
    public int MaxTodoId { get; init; } = 200;

    /// <summary>
    /// Disables SSL certificate validation on the HttpClientHandler.
    /// Set to <c>true</c> when a corporate proxy performs SSL inspection and its
    /// root CA is not present in the .NET certificate store.
    /// Never enable in production.
    /// </summary>
    public bool BypassSslValidation { get; init; } = false;

    /// <summary>
    /// When <c>true</c>, uses <c>LocalTodoService</c> instead of the real HTTP API.
    /// Useful when <see cref="BaseUrl"/> is completely unreachable.
    /// </summary>
    public bool UseMockData { get; init; } = false;
}
