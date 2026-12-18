namespace Rps.Ai;

public static class PromptTemplate
{
    public static string Render(string name, IReadOnlyDictionary<string, string> values)
    {
        var assembly = typeof(PromptTemplate).Assembly;
        using var stream = assembly.GetManifestResourceStream($"Rps.Ai.Prompts.{name}.md")
            ?? throw new InvalidOperationException($"Prompt '{name}' is not embedded.");
        using var reader = new StreamReader(stream);

        var text = reader.ReadToEnd();
        foreach (var (key, value) in values) text = text.Replace("{{" + key + "}}", value);
        return text;
    }

    public static string AsData(string tag, string text) =>
        $"<{tag}>{text.Replace("<", "&lt;").Replace(">", "&gt;")}</{tag}>";
}
