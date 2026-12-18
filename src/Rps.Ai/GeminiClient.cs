using System.Net;
using System.Net.Http.Json;
using System.Text.Json.Nodes;
using Microsoft.Extensions.Options;

namespace Rps.Ai;

public sealed class GeminiClient(HttpClient http, IOptions<GeminiOptions> options)
{
    private const int MaxAttempts = 3;

    private readonly GeminiOptions settings = options.Value;

    public bool IsConfigured => !string.IsNullOrWhiteSpace(settings.ApiKey);

    public Task<string> GenerateTextAsync(string system, string user, double temperature, CancellationToken ct) =>
        GenerateAsync(system, user, new JsonObject
        {
            ["temperature"] = temperature,
            ["responseMimeType"] = "text/plain"
        }, ct);

    public Task<string> GenerateJsonAsync(string system, string user, JsonObject schema, double temperature, CancellationToken ct) =>
        GenerateAsync(system, user, new JsonObject
        {
            ["temperature"] = temperature,
            ["responseMimeType"] = "application/json",
            ["responseJsonSchema"] = schema.DeepClone()
        }, ct);

    private async Task<string> GenerateAsync(string system, string user, JsonObject generationConfig, CancellationToken ct)
    {
        if (!IsConfigured) throw new GeminiException("Gemini API key is not configured.", missingKey: true);

        var body = new JsonObject
        {
            ["systemInstruction"] = new JsonObject { ["parts"] = new JsonArray(new JsonObject { ["text"] = system }) },
            ["contents"] = new JsonArray(new JsonObject
            {
                ["role"] = "user",
                ["parts"] = new JsonArray(new JsonObject { ["text"] = user })
            }),
            ["generationConfig"] = generationConfig
        };

        try
        {
            for (var attempt = 1; ; attempt++)
            {
                using var request = new HttpRequestMessage(HttpMethod.Post, $"{settings.Endpoint}/models/{settings.Model}:generateContent");
                request.Content = JsonContent.Create(body);
                request.Headers.Add("x-goog-api-key", settings.ApiKey);

                using var response = await http.SendAsync(request, ct);
                if (IsBusy(response.StatusCode) && attempt < MaxAttempts)
                {
                    await Task.Delay(TimeSpan.FromSeconds(attempt), ct);
                    continue;
                }

                if (!response.IsSuccessStatusCode) throw new GeminiException($"Gemini returned status {(int)response.StatusCode}.");

                var reply = await response.Content.ReadFromJsonAsync<JsonNode>(ct);
                return ExtractText(reply);
            }
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or System.Text.Json.JsonException && !ct.IsCancellationRequested)
        {
            throw new GeminiException("Gemini is unreachable.");
        }
    }

    private static bool IsBusy(HttpStatusCode status) =>
        status is HttpStatusCode.ServiceUnavailable or HttpStatusCode.TooManyRequests;

    private static string ExtractText(JsonNode? reply)
    {
        var parts = reply?["candidates"]?[0]?["content"]?["parts"]?.AsArray() ?? [];
        var text = string.Concat(parts
            .Where(part => part?["thought"]?.GetValue<bool>() != true)
            .Select(part => part?["text"]?.GetValue<string>()))
            .Trim();

        return text.Length > 0 ? text : throw new GeminiException("Gemini returned an empty answer.");
    }
}
