namespace NutriNor.Api.Middleware;

public class SecurityHeadersMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context)
    {
        var h = context.Response.Headers;

        h.Append("X-Content-Type-Options",    "nosniff");
        h.Append("X-Frame-Options",           "SAMEORIGIN");
        h.Append("Referrer-Policy",           "strict-origin-when-cross-origin");
        h.Append("Permissions-Policy",        "picture-in-picture=()");
        h.Append("Strict-Transport-Security", "max-age=31536000; includeSubDomains");
        h.Append("Content-Security-Policy",
            "default-src 'self'; " +
            "script-src 'self' 'unsafe-inline'; " +
            "img-src 'self' data: https:;");

        await next(context);
    }
}
