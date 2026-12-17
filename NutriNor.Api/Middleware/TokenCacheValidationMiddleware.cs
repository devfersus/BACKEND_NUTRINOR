using Microsoft.AspNetCore.Mvc;
using NutriNor.Api.Login_.Web.Aplicacion.Ports;
using System.Security.Claims;

namespace NutriNor.Api.Middleware;

/// <summary>
/// Valida que el Bearer token recibido coincida con el token activo almacenado en caché.
/// Se ejecuta después de UseAuthentication() para que el usuario ya esté identificado.
/// </summary>
public class TokenCacheValidationMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext ctx, ITokenCache sesionCache)
    {
        if (ctx.User.Identity?.IsAuthenticated == true)
        {
            var subTexto = ctx.User.FindFirstValue(ClaimTypes.NameIdentifier)
                        ?? ctx.User.FindFirstValue("sub");

            var encabezadoAuth = ctx.Request.Headers.Authorization.ToString();
            var tokenRecibido  = encabezadoAuth.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase)
                ? encabezadoAuth["Bearer ".Length..].Trim()
                : null;

            if (subTexto is null || tokenRecibido is null || !int.TryParse(subTexto, out var idUsuario))
            {
                ctx.Response.StatusCode = StatusCodes.Status401Unauthorized;
                return;
            }

            var tokenGuardado = await sesionCache.VerificarTokenAsync(idUsuario, ctx.RequestAborted);

            if (tokenGuardado != tokenRecibido)
            {
                ctx.Response.StatusCode = StatusCodes.Status401Unauthorized;
                await ctx.Response.WriteAsJsonAsync(new ProblemDetails
                {
                    Status = StatusCodes.Status401Unauthorized,
                    Title  = "Sesión inválida",
                    Detail = "El token no corresponde a una sesión activa."
                }, ctx.RequestAborted);
                return;
            }
        }

        await next(ctx);
    }
}
