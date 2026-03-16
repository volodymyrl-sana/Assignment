using System.ComponentModel.DataAnnotations;

namespace CacheImplementation.Core.Models;

/// <summary>Bound to the "Demo" section of appsettings.json.</summary>
public sealed class DemoOptions
{
    public const string SectionName = "Demo";

    /// <summary>Pause between automatic demo steps in milliseconds. Set to 0 for no pause.</summary>
    [Range(0, 5000)]
    public int StepDelayMs { get; init; } = 250;
}
