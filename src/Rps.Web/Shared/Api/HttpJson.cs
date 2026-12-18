using System.Net.Http.Json;

namespace Rps.Web.Shared.Api;

internal static class HttpJson
{
    public static Task<T> PostAsync<T>(HttpClient http, string url, object body, CancellationToken ct) =>
        SendAsync<T>(() => http.PostAsJsonAsync(url, body, ct), ct);

    private static async Task<T> SendAsync<T>(Func<Task<HttpResponseMessage>> send, CancellationToken ct)
    {
        HttpResponseMessage response;
        try
        {
            response = await send();
        }
        catch (HttpRequestException)
        {
            throw new ApiException(null);
        }

        using (response)
        {
            if (!response.IsSuccessStatusCode) throw new ApiException(response.StatusCode);
            return await response.Content.ReadFromJsonAsync<T>(ct) ?? throw new ApiException(response.StatusCode);
        }
    }
}
