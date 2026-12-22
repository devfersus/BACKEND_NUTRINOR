using NutriNor.Api.Login_.Web.Aplicacion.DTOs;

namespace NutriNor.Api.Login_.Web.Aplicacion.Ports;

public interface ILoginCasoUso
{
    /// <summary>Devuelve null si la clave es temporal y falta indicar la nueva.</summary>
    Task<LoginSesionDTO?> LoginAsync(LoginRequestDTO    request,      CancellationToken ct = default);
    Task<LoginSesionDTO> RefrescarAsync(string        refreshToken,  CancellationToken ct = default);
    Task<LoginSesionDTO> CambiarClaveAsync(int idUsuario, CambiarClaveDTO request, CancellationToken ct = default);
    Task                 LogoutAsync(string           refreshToken,  CancellationToken ct = default);
}
