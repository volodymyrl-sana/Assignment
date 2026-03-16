using FileReader.Contracts;
using FileReader.Models;
using Microsoft.AspNetCore.Mvc;

namespace FileReader.Controllers;

[ApiController]
[Route("api/data")]
[Produces("application/json")]
public sealed class DataController : ControllerBase
{
    private readonly IDataService _dataService;

    public DataController(IDataService dataService)
    {
        _dataService = dataService ?? throw new ArgumentNullException(nameof(dataService));
    }

    [HttpGet("lines")]
    [ProducesResponseType(typeof(DataLinesResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse),     StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse),     StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorResponse),     StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<DataLinesResponse>> GetLines(CancellationToken ct)
    {
        var lines = await _dataService.GetLinesAsync(ct);

        return Ok(new DataLinesResponse
        {
            Lines = lines,
            Count = lines.Count
        });
    }
}
