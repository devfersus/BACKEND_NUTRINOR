namespace NutriNor.Contactos.Cliente_.Web.Aplicacion.DTOs;

public record RegistrarClienteDTO(
    string    NombreCompleto,
    short     IdTipoDocumento,
    string?   NumeroDocumento,
    char      TipoCliente,
    string?   Correo,
    string?   Telefono,
    string?   Direccion,
    string?   Referencia,
    string?   Ubigeo,
    short?    EstadoCivil,
    char?     Sexo,
    DateOnly? FechaNacimiento,
    string?   Encargado,
    int?      IdCategoriaCliente,
    int?      IdSubcategoriaCliente,
    decimal?  LineaCredito,
    List<string>? CorreosAdicionales,
    List<string>? DireccionesAdicionales);
