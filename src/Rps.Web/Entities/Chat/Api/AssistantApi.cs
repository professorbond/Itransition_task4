using Rps.Contracts;
using Rps.Web.Shared.Api;

namespace Rps.Web.Entities.Chat.Api;

public sealed class AssistantApi(HttpClient http) : IAssistantApi
{
    public async Task<string> AskAsync(string question, string language, IReadOnlyList<string> moves, CancellationToken ct = default) =>
        (await HttpJson.PostAsync<AskResponse>(http, "api/assistant/ask", new AskRequest(question, language, moves), ct)).Answer;
}
