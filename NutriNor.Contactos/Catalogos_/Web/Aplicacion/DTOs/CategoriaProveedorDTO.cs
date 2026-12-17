namespace NutriNor.Contactos.Catalogos_.Web.Aplicacion.DTOs;

public record CategoriaProveedorDTO(
    int    Id,
    string Nombre,
    bool   Activo);

public record RegistrarCategoriaProveedorDTO(string Nombre);
public record ActualizarCategoriaProveedorDTO(string Nombre, bool Activo);
