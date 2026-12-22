namespace NutriNor.Api.Login_.Web.Aplicacion.DTOs;

/// <param name="ClaveNueva">Solo cuando la clave es temporal: la que elige la persona al primer ingreso.</param>
public record LoginRequestDTO(string NombreUsuario, string Clave, string? ClaveNueva = null);

public record CambiarClaveDTO(string ClaveActual, string ClaveNueva);
