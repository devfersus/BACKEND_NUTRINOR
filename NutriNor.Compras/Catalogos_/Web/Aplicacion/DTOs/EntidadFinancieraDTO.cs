namespace NutriNor.Compras.Catalogos_.Web.Aplicacion.DTOs;

public record EntidadFinancieraDTO(
    int     Id,
    string  Nombre,
    string? Ruc,
    bool    Activo);

public record RegistrarEntidadFinancieraDTO(
    string  Nombre,
    string? Ruc,
    bool    Activo = true);

public record ActualizarEntidadFinancieraDTO(
    string  Nombre,
    string? Ruc,
    bool    Activo);
