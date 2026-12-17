using NutriNor.Api.Login_.Web.Aplicacion.DTOs;

namespace NutriNor.Api.Login_.Web.Aplicacion.Ports;

public interface ILoginCasoUso
{
    Task<LoginSesionDTO> LoginAsync(LoginRequestDTO    request,      CancellationToken ct = default);
    Task<LoginSesionDTO> RefrescarAsync(string        refreshToken,  CancellationToken ct = default);
    Task                 LogoutAsync(string           refreshToken,  CancellationToken ct = default);
}
