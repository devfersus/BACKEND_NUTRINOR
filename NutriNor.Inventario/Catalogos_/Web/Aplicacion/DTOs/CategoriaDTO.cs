namespace NutriNor.Inventario.Catalogos_.Web.Aplicacion.DTOs;

public record CategoriaDTO(
    int    Id,
    string Descripcion,
    bool   Activo);

public record RegistrarCategoriaDTO(
    string Descripcion);

public record ActualizarCategoriaDTO(
    string Descripcion,
    bool   Activo);
