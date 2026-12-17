namespace NutriNor.Contactos.Empleado_.Web.Aplicacion.DTOs;

public record RegistrarEmpleadoDTO(
    string    Nombres,
    string?   Apellidos,
    string?   NumeroDocumento,
    string?   Direccion,
    string?   Correo,
    string?   Telefono,
    int       IdRol,
    DateOnly? FechaNacimiento,
    char?     Sexo);
