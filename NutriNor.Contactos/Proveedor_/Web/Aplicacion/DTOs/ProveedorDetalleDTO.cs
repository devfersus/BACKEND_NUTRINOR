namespace NutriNor.Contactos.Proveedor_.Web.Aplicacion.DTOs;

public record ProveedorDetalleDTO(
    int      Id,
    string   RazonSocial,
    short    IdTipoDocumento,
    string?  NumeroDocumento,
    string?  Direccion,
    string?  Telefono,
    string?  Correo,
    int?     IdCategoriaProveedor,
    int?     IdEmpleado,
    bool     Activo,
    DateTime FechaRegistro);
