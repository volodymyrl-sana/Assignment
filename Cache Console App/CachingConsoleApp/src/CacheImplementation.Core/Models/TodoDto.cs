namespace CacheImplementation.Core.Models;

public sealed class TodoDto
{
    public int Id { get; init; }
    public int UserId { get; init; }
    public string Title { get; init; } = string.Empty;
    public bool Completed { get; init; }

    public override string ToString() =>
        $"[{(Completed ? "X" : " ")}] #{Id} (User {UserId}): {Title}";
}
