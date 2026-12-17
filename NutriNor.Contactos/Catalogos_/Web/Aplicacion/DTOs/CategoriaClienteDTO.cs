namespace NutriNor.Contactos.Catalogos_.Web.Aplicacion.DTOs;

public record CategoriaClienteDTO(
    int    Id,
    string Nombre,
    int?   IdPadre,
    bool   Activo);

public record RegistrarCategoriaClienteDTO(string Nombre, int? IdPadre);
public record ActualizarCategoriaClienteDTO(string Nombre, int? IdPadre, bool Activo);
