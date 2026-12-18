using Microsoft.Extensions.Configuration;
using NutriNor.Api.Login_.Web.Aplicacion.DTOs;
using NutriNor.Api.Login_.Web.Aplicacion.Ports;
using NutriNor.Api.Login_.Web.Dominio.Excepciones;
using NutriNor.Api.Login_.Web.Dominio.Interface;
using System.Security.Cryptography;

namespace NutriNor.Api.Login_.Web.Aplicacion.CasosUso;

public class LoginServicioAplicacion(
    IUsuarioRepositorio usuarioRepositorio,
    IJwtTokenGenerator  tokenGenerator,
    ITokenCache         sesionCache,
    IConfiguration      configuration
) : ILoginCasoUso
{
    public async Task<LoginSesionDTO> LoginAsync(LoginRequestDTO request, CancellationToken ct = default)
    {
        var usuario = await usuarioRepositorio.ObtenerPorNombreUsuarioAsync(request.NombreUsuario.Trim(), ct);

        if (!usuario.Activo)
            throw new CredencialesInvalidasException();

        var token         = tokenGenerator.GenerarToken(usuario.IdUsuario, usuario.Nombre, usuario.NombreUsuario, usuario.Perfil);
        var minutosExpira = int.Parse(configuration["Jwt:ExpirationMinutes"] ?? "60");
        await sesionCache.GuardarSesionAsync(usuario.IdUsuario, token, TimeSpan.FromMinutes(minutosExpira), ct);

        var refreshToken = GenerarRefreshToken();
        await sesionCache.GuardarRefreshTokenAsync(refreshToken, usuario.IdUsuario, usuario.Nombre, usuario.NombreUsuario, ct);

        return new LoginSesionDTO(token, refreshToken);
    }

    public async Task<LoginSesionDTO> RefrescarAsync(string refreshToken, CancellationToken ct = default)
    {
        var datos = await sesionCache.ObtenerDatosRefreshTokenAsync(refreshToken, ct)
                    ?? throw new CredencialesInvalidasException();

        // Se relee el usuario: si lo desactivaron o le cambiaron el perfil, se aplica al renovar
        var usuario = await usuarioRepositorio.ObtenerPorIdAsync(datos.idUsuario, ct);
        if (!usuario.Activo)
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
        await sesionCache.GuardarRefreshTokenAsync(nuevoRefreshToken, datos.idUsuario, datos.nombre, datos.nombreUsuario, ct);

        return new LoginSesionDTO(token, nuevoRefreshToken);
    }

    public async Task LogoutAsync(string refreshToken, CancellationToken ct = default)
    {
        var datos = await sesionCache.ObtenerDatosRefreshTokenAsync(refreshToken, ct);
        if (datos is not null)
            await sesionCache.EliminarSesionAsync(datos.Value.idUsuario, ct);
        await sesionCache.EliminarRefreshTokenAsync(refreshToken, ct);
    }

    private static string GenerarRefreshToken()
    {
        var bytes = new byte[32];
        RandomNumberGenerator.Fill(bytes);
        return Convert.ToHexString(bytes).ToLowerInvariant();
    }
}
