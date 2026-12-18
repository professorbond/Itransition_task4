using System.Net;
using Microsoft.AspNetCore.Components;
using Rps.Web.Shared.Api;
using Rps.Web.Entities.Chat.Api;
using Rps.Web.Entities.Chat.Model;
using Rps.Web.Entities.Moves.Model;

namespace Rps.Web.Pages.Assistant;

public partial class AssistantPage
{
    private readonly List<ChatMessage> messages = [];
    private string question = "";
    private bool busy;

    [Inject]
    private GameState State { get; set; } = null!;

    [Inject]
    private IAssistantApi AssistantApi { get; set; } = null!;

    private IReadOnlyList<string> QuickQuestions
    {
        get
        {
            var names = State.Names;
            return
            [
                Loc.Format("assistant.ex1", names[0]),
                Loc.Format("assistant.ex2", names[1], names[0]),
                Loc["assistant.ex3"]
            ];
        }
    }

    private Task SubmitAsync() => AskAsync(question);

    private async Task AskAsync(string text)
    {
        text = text.Trim();
        if (busy || text.Length == 0) return;

        messages.Add(new ChatMessage(true, text));
        question = "";
        busy = true;

        try
        {
            var answer = await AssistantApi.AskAsync(text, Loc.Language, State.Names);
            messages.Add(new ChatMessage(false, answer));
        }
        catch (ApiException ex)
        {
            messages.Add(new ChatMessage(false, "", ErrorKeyFor(ex.StatusCode)));
        }
        finally
        {
            busy = false;
        }
    }

    private static string ErrorKeyFor(HttpStatusCode? status) => status switch
    {
        HttpStatusCode.ServiceUnavailable => "assistant.unavailable",
        HttpStatusCode.TooManyRequests => "assistant.rateLimited",
        _ => "assistant.failed"
    };
}
