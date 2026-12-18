namespace Rps.Web.Entities.Chat.Model;

public sealed record ChatMessage(bool FromUser, string Text, string? ErrorKey = null);
