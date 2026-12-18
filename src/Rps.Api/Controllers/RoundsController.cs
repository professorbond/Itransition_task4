using Microsoft.AspNetCore.Mvc;
using Rps.Api.Services;
using Rps.Contracts;
using Rps.Domain;

namespace Rps.Api.Controllers;

[ApiController]
[Route("api/rounds")]
public sealed class RoundsController(RoundStore store) : ControllerBase
{
    [HttpPost]
    public ActionResult<StartRoundResponse> Start(StartRoundRequest request)
    {
        if (!MoveSet.TryCreate(request.Moves, out var moves, out var error))
            return Problem(title: error.ToString(), statusCode: StatusCodes.Status400BadRequest);

        var commitment = Commitment.Create(moves);
        var id = store.Add(new Round(moves, commitment));
        return new StartRoundResponse(id, commitment.Hash);
    }

    [HttpPost("{id}/reveal")]
    public ActionResult<RevealResponse> Reveal(string id, RevealRequest request)
    {
        var round = store.Take(id);
        if (round is null) return Problem(title: "Round not found or already revealed.", statusCode: StatusCodes.Status404NotFound);

        var (moves, commitment) = (round.Moves, round.Commitment);
        if (request.PlayerIndex < 0 || request.PlayerIndex >= moves.Count)
            return Problem(title: "Unknown move.", statusCode: StatusCodes.Status400BadRequest);

        var outcome = new RuleBook(moves.Count).Resolve(request.PlayerIndex, commitment.ComputerIndex);
        return new RevealResponse(commitment.ComputerIndex, moves.Moves[commitment.ComputerIndex].Name, commitment.Key, outcome);
    }
}
