namespace NutriNor.Contactos.Proveedor_.Web.Aplicacion.DTOs;

public record ProveedorListadoDTO(
    int     Id,
    string  RazonSocial,
    string? NumeroDocumento,
    string? Telefono,
    string? Correo,
    bool    Activo);
