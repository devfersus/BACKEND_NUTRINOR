using System.Security.Claims;
using NutriNor.Api.Login_.Web.Dominio.Entidad;
using NutriNor.Api.Servicios;

namespace NutriNor.Api.Extensiones;

public static class UsuarioActualExtensiones
{
    /// <summary>Id del usuario autenticado (claim "sub"), o null si no hay sesión.</summary>
    public static int? IdUsuario(this ClaimsPrincipal user)
    {
        var sub = user.FindFirstValue(ClaimTypes.NameIdentifier) ?? user.FindFirstValue("sub");
        return int.TryParse(sub, out var id) ? id : null;
    }

    /// <summary>True solo si el token trae el perfil ADMINISTRADOR (sin perfil = sin acceso completo).</summary>
    public static bool EsAdministrador(this ClaimsPrincipal user) =>
        user.FindFirstValue(JwtTokenGeneratorNutriNor.ClaimPerfil) == Perfiles.Administrador;
}
