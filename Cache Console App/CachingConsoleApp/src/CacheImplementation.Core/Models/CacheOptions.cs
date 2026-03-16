using System.ComponentModel.DataAnnotations;

namespace CacheImplementation.Core.Models;

/// <summary>Bound to the "Cache" section of appsettings.json via the Options pattern.</summary>
public sealed class CacheOptions
{
    public const string SectionName = "Cache";

    [Range(2, int.MaxValue, ErrorMessage = "Cache capacity must be at least 2.")]
    public int Capacity { get; init; } = 100;
}
