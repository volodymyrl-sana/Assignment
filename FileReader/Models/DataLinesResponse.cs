namespace FileReader.Models;

public sealed class DataLinesResponse
{
    public IReadOnlyCollection<string> Lines { get; init; } = Array.Empty<string>();
    public int Count { get; init; }
}
