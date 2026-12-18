using Microsoft.AspNetCore.Components;
using Rps.Web.Entities.Chat.Model;

namespace Rps.Web.Widgets.ChatFeed.Ui;

public partial class ChatFeed
{
    [Parameter, EditorRequired]
    public IReadOnlyList<ChatMessage> Messages { get; set; } = [];

    [Parameter]
    public bool Busy { get; set; }
}
