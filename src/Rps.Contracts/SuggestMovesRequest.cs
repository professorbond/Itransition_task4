namespace Rps.Contracts;

public sealed record SuggestMovesRequest(IReadOnlyList<string> Existing, int Count, string Language);
