using Rps.Domain;

namespace Rps.Contracts;

public sealed record AskRequest(string Question, string Language, IReadOnlyList<string> Moves, IReadOnlyList<ChatTurn>? History = null)
{
    public const int MaxQuestionLength = 500;
    public const int MaxHistoryLength = 5;
}
