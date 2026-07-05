namespace Cbt.Api.Extensions;

public static class HttpContextExtensions
{
    public const string SessionTokenHeader = "X-Session-Token";

    public static string? GetSessionToken(this HttpContext context) =>
        context.Request.Headers.TryGetValue(SessionTokenHeader, out var value)
            ? value.ToString()
            : null;
}
