using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Rps.Ai;
using Rps.Api.Infrastructure;
using Rps.Contracts;
using Rps.Domain;

namespace Rps.Api.Controllers;

[ApiController]
[Route("api/assistant")]
[EnableRateLimiting(AiRateLimit.Policy)]
public sealed class AssistantController(AssistantService assistant, ILogger<AssistantController> logger) : ControllerBase
{
    [HttpPost("ask")]
    public async Task<ActionResult<AskResponse>> Ask(AskRequest request, CancellationToken ct)
    {
        var question = request.Question.Trim();
        if (question.Length is 0 or > AskRequest.MaxQuestionLength)
            return Problem(title: "Invalid question.", statusCode: StatusCodes.Status400BadRequest);

        if (!MoveSet.TryCreate(request.Moves, out var moves, out var error))
            return Problem(title: error.ToString(), statusCode: StatusCodes.Status400BadRequest);

        var history = (request.History ?? []).TakeLast(AskRequest.MaxHistoryLength).ToArray();
        try
        {
            return new AskResponse(await assistant.AskAsync(question, request.Language, moves, history, ct));
        }
        catch (GeminiException ex)
        {
            logger.LogWarning("Assistant failed: {Reason}", ex.Message);
            var status = ex.MissingKey ? StatusCodes.Status503ServiceUnavailable : StatusCodes.Status502BadGateway;
            return Problem(title: ex.Message, statusCode: status);
        }
    }
}
