using Microsoft.AspNetCore.Mvc;
using NutriNor.Api.Login_.Web.Aplicacion.DTOs;
using NutriNor.Api.Login_.Web.Aplicacion.Ports;

namespace NutriNor.Api.Controllers.Auth;

[ApiController]
[Route("api/auth")]
public class AuthController(ILoginCasoUso loginCasoUso) : ControllerBase
{
    /// <summary>Inicia sesión. Envía solo el nombre_usuario (sin contraseña).</summary>
    [HttpPost("login")]
    [ProducesResponseType<LoginResponseDTO>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Login([FromBody] LoginRequestDTO request, CancellationToken ct)
    {
        var sesion = await loginCasoUso.LoginAsync(request, ct);
        EstablecerCookieRefreshToken(sesion.RefreshToken);
        return Ok(new LoginResponseDTO(sesion.Token));
    }

    /// <summary>Renueva el access token usando el refresh token de la cookie HttpOnly.</summary>
    [HttpPost("refresh")]
    [ProducesResponseType<LoginResponseDTO>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Refresh(CancellationToken ct)
    {
        var refreshToken = Request.Cookies["refresh_token"];
        if (string.IsNullOrEmpty(refreshToken))
            return Unauthorized();

        var sesion = await loginCasoUso.RefrescarAsync(refreshToken, ct);
        EstablecerCookieRefreshToken(sesion.RefreshToken);
        return Ok(new LoginResponseDTO(sesion.Token));
    }

    /// <summary>Cierra sesión e invalida el refresh token.</summary>
    [HttpPost("logout")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Logout(CancellationToken ct)
    {
        var refreshToken = Request.Cookies["refresh_token"];
        if (!string.IsNullOrEmpty(refreshToken))
            await loginCasoUso.LogoutAsync(refreshToken, ct);

        Response.Cookies.Delete("refresh_token", new CookieOptions { Path = "/api/auth" });
        return NoContent();
    }

    private void EstablecerCookieRefreshToken(string refreshToken) =>
        Response.Cookies.Append("refresh_token", refreshToken, new CookieOptions
        {
            HttpOnly = true,
            Secure   = true,
            SameSite = SameSiteMode.Strict,
            Path     = "/api/auth",
            MaxAge   = TimeSpan.FromDays(30)
        });
}
