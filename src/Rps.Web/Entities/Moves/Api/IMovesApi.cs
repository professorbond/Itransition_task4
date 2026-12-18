namespace Rps.Web.Entities.Moves.Api;

public interface IMovesApi
{
    Task<IReadOnlyList<string>> SuggestAsync(IReadOnlyList<string> existing, int count, string language, CancellationToken ct = default);
}
