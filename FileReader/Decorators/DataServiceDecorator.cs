using FileReader.Contracts;

namespace FileReader.Decorators;

public abstract class DataServiceDecorator : IDataService
{
    protected readonly IDataService _inner;

    protected DataServiceDecorator(IDataService inner)
    {
        _inner = inner ?? throw new ArgumentNullException(nameof(inner));
    }

    public abstract Task<IReadOnlyList<string>> GetLinesAsync(CancellationToken ct = default);
}
