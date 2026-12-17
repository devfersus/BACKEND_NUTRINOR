using Microsoft.Extensions.Caching.Memory;
using NutriNor.Api.Login_.Web.Aplicacion.Ports;

namespace NutriNor.Api.Servicios;

/// <summary>
/// Implementación de ITokenCache con IMemoryCache (adecuado para 5 usuarios).
/// Los refresh tokens se almacenan como registro serializado con TTL de 30 días.
/// </summary>
public class MemoryCacheTokenCache(IMemoryCache cache) : ITokenCache
{
    private static string ClaveSession(int id)       => $"sesion:{id}";
    private static string ClaveRefresh(string token) => $"rt:{token}";

    // ── Sesión activa ────────────────────────────────────────────────────
    public Task GuardarSesionAsync(int idUsuario, string token, TimeSpan expiracion, CancellationToken ct = default)
    {
        cache.Set(ClaveSession(idUsuario), token,
            new MemoryCacheEntryOptions { AbsoluteExpirationRelativeToNow = expiracion });
        return Task.CompletedTask;
    }

    public Task<string?> VerificarTokenAsync(int idUsuario, CancellationToken ct = default)
    {
        cache.TryGetValue<string>(ClaveSession(idUsuario), out var token);
        return Task.FromResult(token);
    }

    public Task EliminarSesionAsync(int idUsuario, CancellationToken ct = default)
    {
        cache.Remove(ClaveSession(idUsuario));
        return Task.CompletedTask;
    }

    // ── Refresh token ────────────────────────────────────────────────────
    public Task GuardarRefreshTokenAsync(
        string refreshToken,
        int    idUsuario,
        string nombre,
        string nombreUsuario,
        CancellationToken ct = default)
    {
        var datos = new DatosRefreshToken(idUsuario, nombre, nombreUsuario);
        cache.Set(ClaveRefresh(refreshToken), datos,
            new MemoryCacheEntryOptions { AbsoluteExpirationRelativeToNow = TimeSpan.FromDays(30) });
        return Task.CompletedTask;
    }

    public Task<(int idUsuario, string nombre, string nombreUsuario)?> ObtenerDatosRefreshTokenAsync(
        string refreshToken, CancellationToken ct = default)
    {
        if (cache.TryGetValue<DatosRefreshToken>(ClaveRefresh(refreshToken), out var datos) && datos is not null)
            return Task.FromResult<(int, string, string)?>((datos.IdUsuario, datos.Nombre, datos.NombreUsuario));

        return Task.FromResult<(int, string, string)?>(null);
    }

    public Task EliminarRefreshTokenAsync(string refreshToken, CancellationToken ct = default)
    {
        cache.Remove(ClaveRefresh(refreshToken));
        return Task.CompletedTask;
    }

    private record DatosRefreshToken(int IdUsuario, string Nombre, string NombreUsuario);
}
