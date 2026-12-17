namespace NutriNor.Contactos.Proveedor_.Web.Aplicacion.DTOs;

public record ActualizarProveedorDTO(
    string  RazonSocial,
    short   IdTipoDocumento,
    string? NumeroDocumento,
    string? Direccion,
    string? Telefono,
    string? Correo,
    int?    IdCategoriaProveedor,
    int?    IdEmpleado);
