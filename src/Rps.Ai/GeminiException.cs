namespace Rps.Ai;

public sealed class GeminiException(string message, bool missingKey = false) : Exception(message)
{
    public bool MissingKey { get; } = missingKey;
}
