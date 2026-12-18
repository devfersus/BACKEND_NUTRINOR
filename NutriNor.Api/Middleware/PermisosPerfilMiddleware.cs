using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NutriNor.Api.Extensiones;

namespace NutriNor.Api.Middleware;

/// <summary>
/// Marca los endpoints que también puede usar el perfil VENDEDOR.
/// Todo endpoint con [Authorize] que no la tenga es solo para ADMINISTRADOR.
/// </summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public sealed class PermiteVendedorAttribute : Attribute;

/// <summary>Responde 403 cuando el perfil del usuario no tiene acceso al endpoint.</summary>
public class PermisosPerfilMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext ctx)
    {
        var metadatos = ctx.GetEndpoint()?.Metadata;

        if (metadatos?.GetMetadata<IAuthorizeData>() is not null
            && metadatos.GetMetadata<PermiteVendedorAttribute>() is null
            && !ctx.User.EsAdministrador())
        {
            ctx.Response.StatusCode = StatusCodes.Status403Forbidden;
            await ctx.Response.WriteAsJsonAsync(new ProblemDetails
            {
                Status = StatusCodes.Status403Forbidden,
                Title  = "Sin permiso",
                Detail = "Tu usuario no tiene acceso a esta opción."
            }, ctx.RequestAborted);
            return;
        }

        await next(ctx);
    }
}
