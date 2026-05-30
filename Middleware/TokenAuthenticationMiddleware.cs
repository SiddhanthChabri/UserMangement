using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace UserMangement.Middleware;

public sealed class TokenAuthenticationMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<TokenAuthenticationMiddleware> _logger;

    public TokenAuthenticationMiddleware(RequestDelegate next, ILogger<TokenAuthenticationMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        if (!context.Request.Headers.TryGetValue("Authorization", out var authorizationHeader) ||
            !authorizationHeader.ToString().StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase) ||
            !IsValidToken(authorizationHeader.ToString().Substring("Bearer ".Length).Trim()))
        {
            _logger.LogWarning("Unauthorized request to {Path} with method {Method}.",
                context.Request.Path,
                context.Request.Method);

            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            context.Response.ContentType = "application/json";
            await context.Response.WriteAsJsonAsync(new { error = "Unauthorized" });
            return;
        }

        await _next(context);
    }

    private static bool IsValidToken(string token)
    {
        const string validToken = "secret-token";
        return string.Equals(token, validToken, StringComparison.Ordinal);
    }
}
