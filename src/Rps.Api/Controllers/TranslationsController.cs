using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Rps.Ai;
using Rps.Api.Infrastructure;
using Rps.Api.Services;
using Rps.Domain;

namespace Rps.Api.Controllers;

[ApiController]
[Route("api/translations")]
[EnableRateLimiting(AiRateLimit.Policy)]
public sealed class TranslationsController(TranslationService translations, ILogger<TranslationsController> logger) : ControllerBase
{
    [HttpGet("{language}")]
    public async Task<ActionResult<IReadOnlyDictionary<string, string>>> Get(string language, CancellationToken ct)
    {
        if (!Languages.IsKnown(language) || Languages.IsBuiltIn(language))
            return Problem(title: "Unknown language.", statusCode: StatusCodes.Status404NotFound);

        try
        {
            return Ok(await translations.GetAsync(language, ct));
        }
        catch (GeminiException ex)
        {
            logger.LogWarning("Translation failed: {Reason}", ex.Message);
            var status = ex.MissingKey ? StatusCodes.Status503ServiceUnavailable : StatusCodes.Status502BadGateway;
            return Problem(title: ex.Message, statusCode: status);
        }
    }
}
