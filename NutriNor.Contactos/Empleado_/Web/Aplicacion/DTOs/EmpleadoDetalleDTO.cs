namespace NutriNor.Contactos.Empleado_.Web.Aplicacion.DTOs;

public record EmpleadoDetalleDTO(
    int       Id,
    string    Nombres,
    string?   Apellidos,
    string    NombreCompleto,
    string?   NumeroDocumento,
    string?   Direccion,
    string?   Correo,
    string?   Telefono,
    int       IdRol,
    DateOnly? FechaNacimiento,
    char?     Sexo,
    string?   Imagen,
    string?   Slug,
    bool      Activo,
    DateTime  FechaRegistro);
