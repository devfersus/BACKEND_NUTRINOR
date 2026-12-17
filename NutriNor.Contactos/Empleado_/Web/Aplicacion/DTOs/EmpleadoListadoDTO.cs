namespace NutriNor.Contactos.Empleado_.Web.Aplicacion.DTOs;

public record EmpleadoListadoDTO(
    int     Id,
    string  NombreCompleto,
    string? NumeroDocumento,
    string? Correo,
    string? Telefono,
    int     IdRol,
    bool    Activo);
