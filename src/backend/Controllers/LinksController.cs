using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using SnapLink.Api.DTOs;
using SnapLink.Api.Services;

namespace SnapLink.Api.Controllers;

[ApiController]
[Route("api/links")]
public sealed class LinksController(ILinkService linkService) : ControllerBase
{
    [HttpPost]
    [EnableRateLimiting("write-policy")]
    [ProducesResponseType<ShortLinkResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create(
        [FromBody] CreateLinkRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var link = await linkService.CreateAsync(request, cancellationToken);
            if (link is null)
            {
                return Conflict(CreateProblem(
                    StatusCodes.Status409Conflict,
                    "Short-link conflict",
                    "The custom alias is already in use.",
                    HttpContext.Request.Path));
            }

            return Created($"/api/links/{link.ShortCode}/stats", link);
        }
        catch (ArgumentException exception)
        {
            return BadRequest(CreateProblem(
                StatusCodes.Status400BadRequest,
                "Invalid link request",
                exception.Message,
                HttpContext.Request.Path));
        }
    }

    [HttpGet]
    [ProducesResponseType<PagedLinksResponse>(StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedLinksResponse>> List(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default) =>
        Ok(await linkService.ListAsync(page, pageSize, cancellationToken));

    [HttpGet("{code}/stats")]
    [ProducesResponseType<LinkStatsResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Stats(string code, CancellationToken cancellationToken)
    {
        var stats = await linkService.GetStatsAsync(code, cancellationToken);
        return stats is null
            ? NotFound(CreateProblem(
                StatusCodes.Status404NotFound,
                "Short link not found",
                "No short link exists for the supplied code.",
                HttpContext.Request.Path))
            : Ok(stats);
    }

    [HttpDelete("{code}")]
    [EnableRateLimiting("write-policy")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(string code, CancellationToken cancellationToken)
    {
        var deleted = await linkService.DeleteAsync(code, cancellationToken);
        return deleted
            ? NoContent()
            : NotFound(CreateProblem(
                StatusCodes.Status404NotFound,
                "Short link not found",
                "No short link exists for the supplied code.",
                HttpContext.Request.Path));
    }

    private static ProblemDetails CreateProblem(
        int status,
        string title,
        string detail,
        PathString instance) =>
        new()
        {
            Status = status,
            Title = title,
            Detail = detail,
            Instance = instance.Value
        };
}
