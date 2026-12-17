namespace NutriNor.Api.Login_.Web.Aplicacion.Ports;

public interface ITokenCache
{
    // Sesión activa (access token)
    Task GuardarSesionAsync(int idUsuario, string token, TimeSpan expiracion, CancellationToken ct = default);
    Task<string?> VerificarTokenAsync(int idUsuario, CancellationToken ct = default);
    Task EliminarSesionAsync(int idUsuario, CancellationToken ct = default);

    // Refresh token (rotación automática en cada uso, TTL 30 días)
    Task GuardarRefreshTokenAsync(string refreshToken, int idUsuario, string nombre, string nombreUsuario, CancellationToken ct = default);
    Task<(int idUsuario, string nombre, string nombreUsuario)?> ObtenerDatosRefreshTokenAsync(string refreshToken, CancellationToken ct = default);
    Task EliminarRefreshTokenAsync(string refreshToken, CancellationToken ct = default);
}
