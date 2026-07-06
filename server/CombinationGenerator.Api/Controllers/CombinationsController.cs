using CombinationGenerator.Api.Application;
using CombinationGenerator.Api.Contracts.Requests;
using CombinationGenerator.Api.Contracts.Responses;
using Microsoft.AspNetCore.Mvc;

namespace CombinationGenerator.Api.Controllers;

[ApiController]
[Route("api/combinations")]
public class CombinationsController : ControllerBase
{
    public const string SessionIdHeaderName = "X-Session-Id";

    private readonly ICombinationService _combinationService;

    public CombinationsController(ICombinationService combinationService)
    {
        _combinationService = combinationService;
    }

    [HttpPost("start")]
    [ProducesResponseType(typeof(StartResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<StartResponse>> Start(
        [FromBody] StartRequest request,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        var response = await _combinationService.StartAsync(request, cancellationToken);
        return Ok(response);
    }

    [HttpGet("next")]
    [ProducesResponseType(typeof(CombinationResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<CombinationResponse>> Next(CancellationToken cancellationToken)
    {
        var sessionId = GetRequiredSessionId();
        var response = await _combinationService.GetNextAsync(sessionId, cancellationToken);
        return Ok(response);
    }

    [HttpGet("all")]
    [ProducesResponseType(typeof(PagedCombinationsResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PagedCombinationsResponse>> GetAll(
        [FromQuery] string page,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var sessionId = GetRequiredSessionId();
        var response = await _combinationService.GetAllAsync(sessionId, page, pageSize, cancellationToken);
        return Ok(response);
    }

    [HttpPost("return-from-all")]
    [ProducesResponseType(typeof(CombinationResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CombinationResponse>> ReturnFromAll(
        [FromBody] ReturnFromAllRequest request,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        var sessionId = GetRequiredSessionId();
        var response = await _combinationService.ReturnFromAllAsync(sessionId, request, cancellationToken);
        return Ok(response);
    }

    [HttpPost("reset")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Reset(CancellationToken cancellationToken)
    {
        var sessionId = GetRequiredSessionId();
        await _combinationService.ResetAsync(sessionId, cancellationToken);
        return NoContent();
    }

    private string GetRequiredSessionId()
    {
        if (!Request.Headers.TryGetValue(SessionIdHeaderName, out var sessionId) ||
            string.IsNullOrWhiteSpace(sessionId))
        {
            throw new ArgumentException($"{SessionIdHeaderName} header is required.");
        }

        return sessionId.ToString();
    }
}
