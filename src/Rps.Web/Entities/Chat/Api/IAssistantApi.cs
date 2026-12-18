namespace Rps.Web.Entities.Chat.Api;

public interface IAssistantApi
{
    Task<string> AskAsync(string question, string language, IReadOnlyList<string> moves, CancellationToken ct = default);
}
