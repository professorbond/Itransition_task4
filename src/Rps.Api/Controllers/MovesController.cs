using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Rps.Api.Infrastructure;
using Rps.Api.Services;
using Rps.Contracts;
using Rps.Domain;

namespace Rps.Api.Controllers;

[ApiController]
[Route("api/moves")]
[EnableRateLimiting(AiRateLimit.Policy)]
public sealed class MovesController(MoveNameService names) : ControllerBase
{
    [HttpPost("suggest")]
    public async Task<ActionResult<SuggestMovesResponse>> Suggest(SuggestMovesRequest request, CancellationToken ct)
    {
        var existing = request.Existing.Select(name => name.Trim()).ToArray();
        if (request.Count < 1 || existing.Length + request.Count > MoveSet.Max || existing.Any(name => name.Length > MoveSet.MaxNameLength))
            return Problem(title: "Invalid request.", statusCode: StatusCodes.Status400BadRequest);

        return new SuggestMovesResponse(await names.SuggestAsync(existing, request.Count, request.Language, ct));
    }
}
