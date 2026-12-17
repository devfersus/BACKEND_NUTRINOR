namespace NutriNor.Inventario.Catalogos_.Web.Aplicacion.DTOs;

public record VarianteDTO(
    int    Id,
    string Nombre,
    bool   Activo);

public record RegistrarVarianteDTO(
    string Nombre);

public record ActualizarVarianteDTO(
    string Nombre,
    bool   Activo);
