using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using SnapLink.Api.Services;

namespace SnapLink.Api.Controllers;

[ApiController]
public sealed class RedirectController(ILinkService linkService) : ControllerBase
{
    [HttpGet("{code}")]
    [EnableRateLimiting("redirect-policy")]
    [ProducesResponseType(StatusCodes.Status302Found)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status410Gone)]
    public async Task<IActionResult> RedirectToTarget(
        string code,
        CancellationToken cancellationToken)
    {
        var (targetUrl, expired) = await linkService.ResolveRedirectAsync(code, cancellationToken);
        if (expired)
        {
            return StatusCode(StatusCodes.Status410Gone, new ProblemDetails
            {
                Status = StatusCodes.Status410Gone,
                Title = "Short link expired",
                Detail = "The requested short link has expired.",
                Instance = HttpContext.Request.Path
            });
        }

        if (targetUrl is null)
        {
            return NotFound(new ProblemDetails
            {
                Status = StatusCodes.Status404NotFound,
                Title = "Short link not found",
                Detail = "No short link exists for the supplied code.",
                Instance = HttpContext.Request.Path
            });
        }

        await linkService.RecordClickAsync(
            code,
            Request.Headers.Referer.ToString(),
            Request.Headers.UserAgent.ToString(),
            cancellationToken);
        return Redirect(targetUrl);
    }
}
