namespace NutriNor.Inventario.Catalogos_.Web.Aplicacion.DTOs;

public record UnidadMedidaDTO(
    int     Id,
    string  Nombre,
    string  Abreviatura,
    string? IdUnidadSunat,
    bool    Activo);

public record RegistrarUnidadMedidaDTO(
    string  Nombre,
    string  Abreviatura,
    string? IdUnidadSunat);

public record ActualizarUnidadMedidaDTO(
    string  Nombre,
    string  Abreviatura,
    string? IdUnidadSunat,
    bool    Activo);
