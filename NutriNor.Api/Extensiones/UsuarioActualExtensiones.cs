using System.Security.Claims;

namespace NutriNor.Api.Extensiones;

public static class UsuarioActualExtensiones
{
    /// <summary>Id del usuario autenticado (claim "sub"), o null si no hay sesión.</summary>
    public static int? IdUsuario(this ClaimsPrincipal user)
    {
        var sub = user.FindFirstValue(ClaimTypes.NameIdentifier) ?? user.FindFirstValue("sub");
        return int.TryParse(sub, out var id) ? id : null;
    }
}
