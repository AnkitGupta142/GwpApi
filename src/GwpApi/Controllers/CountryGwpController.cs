using GwpApi.Models;
using GwpApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace GwpApi.Controllers;

/// <summary>
/// Controller for GWP (Gross Written Premium) operations
/// </summary>
[ApiController]
[Route("server/api/gwp")]
[Produces("application/json")]
public class CountryGwpController : ControllerBase
{
    private readonly IGwpService _gwpService;
    private readonly ILogger<CountryGwpController> _logger;

    public CountryGwpController(
        IGwpService gwpService,
        ILogger<CountryGwpController> logger)
    {
        _gwpService = gwpService ?? throw new ArgumentNullException(nameof(gwpService));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// Calculate average GWP for specified country and lines of business (2008-2015)
    /// </summary>
    /// <param name="request">Request containing country and lines of business</param>
    /// <returns>Dictionary containing Lob mapping of avg GMP</returns>
    /// <response code="200">Returns the average GWP values</response>
    /// <response code="400">If the request is invalid</response>
    /// <response code="404">If no data is found for the specified parameters</response>
    /// <response code="500">If an internal server error occurs</response>
    [HttpPost("avg")]
    [ProducesResponseType(typeof(GwpResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<GwpResponse>> CalculateAverageGwp(
        [FromBody] GwpRequest request)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Invalid model state for request");
                return BadRequest(ModelState);
            }

            var result = await _gwpService.CalculateAverageGwpAsync(request);

            _logger.LogInformation(
                "Successfully calculated GWP averages for country={Country}",
                request.Country);

            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Data not found for request");
            return NotFound(new ProblemDetails
            {
                Status = StatusCodes.Status404NotFound,
                Title = "Data Not Found",
                Detail = ex.Message
            });
        }
    }

}
