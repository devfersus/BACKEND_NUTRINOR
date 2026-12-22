namespace NutriNor.Api.Login_.Web.Aplicacion.DTOs;

/// <summary>Con clave temporal no se entrega token: hay que repetir el ingreso enviando la clave nueva.</summary>
public record LoginResponseDTO(string? Token, bool DebeCambiarClave = false);
