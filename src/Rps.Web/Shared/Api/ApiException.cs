using System.Net;

namespace Rps.Web.Shared.Api;

public sealed class ApiException(HttpStatusCode? statusCode)
    : Exception(statusCode is null ? "The server is unreachable." : $"The server returned {(int)statusCode}.")
{
    public HttpStatusCode? StatusCode { get; } = statusCode;
}
