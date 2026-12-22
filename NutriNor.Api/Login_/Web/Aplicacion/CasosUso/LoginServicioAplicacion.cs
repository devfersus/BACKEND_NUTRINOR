using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using NutriNor.Api.Actividad_;
using NutriNor.Api.Login_.Web.Aplicacion.DTOs;
using NutriNor.Api.Login_.Web.Aplicacion.Ports;
using NutriNor.Api.Login_.Web.Dominio.Entidad;
using NutriNor.Api.Login_.Web.Dominio.Excepciones;
using NutriNor.Api.Login_.Web.Dominio.Interface;
using System.Security.Cryptography;

namespace NutriNor.Api.Login_.Web.Aplicacion.CasosUso;

public class LoginServicioAplicacion(
    IUsuarioRepositorio usuarioRepositorio,
    IJwtTokenGenerator  tokenGenerator,
    ITokenCache         sesionCache,
    IConfiguration      configuration,
    IMemoryCache        cache,
    RegistroAcceso      registro
) : ILoginCasoUso
{
    private const int IntentosMaximos = 5;
    private static readonly TimeSpan EsperaPorIntentos = TimeSpan.FromMinutes(5);

    public async Task<LoginSesionDTO?> LoginAsync(LoginRequestDTO request, CancellationToken ct = default)
    {
        var usuario = await usuarioRepositorio.ObtenerPorNombreUsuarioAsync(request.NombreUsuario.Trim(), ct);

        if (!usuario.Activo)
            throw new CredencialesInvalidasException();
        if (usuario.ClaveHash is null)
            throw new CredencialesInvalidasException("Tu usuario todavía no tiene contraseña. Pídesela al administrador.");

        await VerificarClaveAsync(usuario, request.Clave, ct);

        if (usuario.ClaveTemporal)
        {
            if (string.IsNullOrEmpty(request.ClaveNueva)) return null;
            usuario.AsignarClave(request.ClaveNueva, temporal: false);
            await usuarioRepositorio.GuardarAsync(usuario, ct);
        }

        await registro.RegistrarAsync(usuario.IdUsuario, "INGRESO", ct);
        return await AbrirSesionAsync(usuario, ct);
    }

    public async Task<LoginSesionDTO> CambiarClaveAsync(int idUsuario, CambiarClaveDTO request, CancellationToken ct = default)
    {
        var usuario = await usuarioRepositorio.ObtenerPorIdAsync(idUsuario, ct);
        if (!usuario.ClaveCorrecta(request.ClaveActual))
            throw new ArgumentException("La contraseña actual no es correcta.");

        usuario.AsignarClave(request.ClaveNueva, temporal: false);
        await usuarioRepositorio.GuardarAsync(usuario, ct);
        return await AbrirSesionAsync(usuario, ct);  // la sesión anterior deja de valer
    }

    /// <summary>Tras varios intentos fallidos seguidos, el usuario espera unos minutos.</summary>
    private async Task VerificarClaveAsync(Usuario usuario, string? clave, CancellationToken ct)
    {
        var llave    = $"intentos:{usuario.IdUsuario}";
        var intentos = cache.Get<int>(llave);
        if (intentos >= IntentosMaximos)
            throw new CredencialesInvalidasException("Demasiados intentos. Espera 5 minutos y vuelve a probar.");

        if (usuario.ClaveCorrecta(clave))
        {
            cache.Remove(llave);
            return;
        }

        cache.Set(llave, intentos + 1, EsperaPorIntentos);
        await registro.RegistrarAsync(usuario.IdUsuario, "INGRESO_FALLIDO", ct);
        throw new CredencialesInvalidasException();
    }

    private async Task<LoginSesionDTO> AbrirSesionAsync(Usuario usuario, CancellationToken ct)
    {
        var token         = tokenGenerator.GenerarToken(usuario.IdUsuario, usuario.Nombre, usuario.NombreUsuario, usuario.Perfil);
        var minutosExpira = int.Parse(configuration["Jwt:ExpirationMinutes"] ?? "60");
        await sesionCache.GuardarSesionAsync(usuario.IdUsuario, token, TimeSpan.FromMinutes(minutosExpira), ct);

        var refreshToken = GenerarRefreshToken();
        await sesionCache.GuardarRefreshTokenAsync(refreshToken, usuario.IdUsuario, usuario.ClaveHash, ct);

        return new LoginSesionDTO(token, refreshToken);
    }

    public async Task<LoginSesionDTO> RefrescarAsync(string refreshToken, CancellationToken ct = default)
    {
        var datos = await sesionCache.ObtenerDatosRefreshTokenAsync(refreshToken, ct)
                    ?? throw new CredencialesInvalidasException();

        // Se relee el usuario: si lo desactivaron, le cambiaron el perfil o la contraseña, se aplica al renovar
        var usuario = await usuarioRepositorio.ObtenerPorIdAsync(datos.idUsuario, ct);
        if (!usuario.Activo || usuario.ClaveHash != datos.claveHash)
        {
            await sesionCache.EliminarRefreshTokenAsync(refreshToken, ct);
            throw new CredencialesInvalidasException();
        }

        var token         = tokenGenerator.GenerarToken(usuario.IdUsuario, usuario.Nombre, usuario.NombreUsuario, usuario.Perfil);
        var minutosExpira = int.Parse(configuration["Jwt:ExpirationMinutes"] ?? "60");
        await sesionCache.GuardarSesionAsync(datos.idUsuario, token, TimeSpan.FromMinutes(minutosExpira), ct);

        // Rotación: eliminar el refresh token anterior y emitir uno nuevo
        await sesionCache.EliminarRefreshTokenAsync(refreshToken, ct);
        var nuevoRefreshToken = GenerarRefreshToken();
        await sesionCache.GuardarRefreshTokenAsync(nuevoRefreshToken, datos.idUsuario, usuario.ClaveHash, ct);

        return new LoginSesionDTO(token, nuevoRefreshToken);
    }

    public async Task LogoutAsync(string refreshToken, CancellationToken ct = default)
    {
        var datos = await sesionCache.ObtenerDatosRefreshTokenAsync(refreshToken, ct);
        if (datos is not null)
        {
            await sesionCache.EliminarSesionAsync(datos.Value.idUsuario, ct);
            await registro.RegistrarAsync(datos.Value.idUsuario, "SALIDA", ct);
        }
        await sesionCache.EliminarRefreshTokenAsync(refreshToken, ct);
    }

    private static string GenerarRefreshToken()
    {
        var bytes = new byte[32];
        RandomNumberGenerator.Fill(bytes);
        return Convert.ToHexString(bytes).ToLowerInvariant();
    }
}
