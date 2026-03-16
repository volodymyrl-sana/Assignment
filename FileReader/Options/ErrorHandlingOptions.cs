namespace FileReader.Options;

public sealed class ErrorHandlingOptions
{
    public const string SectionName = "ErrorHandling";

    /// <summary>
    /// When true, exception details are included in the error response body.
    /// Enable in Development or Staging; keep false in Production.
    /// </summary>
    public bool ShowExceptionDetails { get; init; } = false;
}
