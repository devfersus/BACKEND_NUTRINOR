namespace NutriNor.Contactos.Cliente_.Web.Aplicacion.DTOs;

public record ClienteListadoDTO(
    int      Id,
    string   NombreCompleto,
    string?  NumeroDocumento,
    char     TipoCliente,
    string?  Correo,
    string?  Telefono,
    bool     Activo);
