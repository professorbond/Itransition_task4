namespace Rps.Contracts;

public sealed record AskRequest(string Question, string Language, IReadOnlyList<string> Moves)
{
    public const int MaxQuestionLength = 500;
}
