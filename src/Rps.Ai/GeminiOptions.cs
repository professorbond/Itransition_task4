namespace Rps.Ai;

public sealed record GeminiOptions(
    string ApiKey = "",
    string Model = "gemini-3.5-flash-lite",
    string Endpoint = "https://generativelanguage.googleapis.com/v1beta")
{
    public const string SectionName = "Gemini";
}
