using System.ComponentModel.DataAnnotations;

namespace FileReader.Options;

public sealed class DataServiceOptions
{
    public const string SectionName = "DataService";

    [Required(AllowEmptyStrings = false)]
    public string FilePath { get; init; } = "data/data.txt";

    [Required(AllowEmptyStrings = false)]
    public string CacheKey { get; init; } = "data-service-lines";

    [Range(1, 1440, ErrorMessage = "CacheExpirationMinutes must be between 1 and 1440.")]
    public int CacheExpirationMinutes { get; init; } = 5;

    [Required(AllowEmptyStrings = false)]
    public string OperationName { get; init; } = "GetDataLines";
}
