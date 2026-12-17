namespace NutriNor.Inventario.Catalogos_.Web.Aplicacion.DTOs;

public record AlmacenDTO(
    int     Id,
    string  Nombre,
    string? Ubicacion,
    bool    Activo);

public record RegistrarAlmacenDTO(
    string  Nombre,
    string? Ubicacion);

public record ActualizarAlmacenDTO(
    string  Nombre,
    string? Ubicacion,
    bool    Activo);
