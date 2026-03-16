namespace FileReader.Contracts;

public interface IDataService
{
    Task<IReadOnlyList<string>> GetLinesAsync(CancellationToken ct = default);
}
