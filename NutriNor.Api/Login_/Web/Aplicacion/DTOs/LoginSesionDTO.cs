namespace NutriNor.Api.Login_.Web.Aplicacion.DTOs;

/// <summary>Datos internos de la sesión (token de acceso + refresh token).</summary>
public record LoginSesionDTO(string Token, string RefreshToken);
