using Rps.Domain;

namespace Rps.Web.Entities.Chat.Api;

public interface IAssistantApi
{
    Task<string> AskAsync(
        string question, string language, IReadOnlyList<string> moves, IReadOnlyList<ChatTurn> history, CancellationToken ct = default);
}
