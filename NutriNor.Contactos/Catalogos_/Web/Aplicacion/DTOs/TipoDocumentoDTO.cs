namespace NutriNor.Contactos.Catalogos_.Web.Aplicacion.DTOs;

public record TipoDocumentoDTO(
    short   Id,
    string  Nombre,
    string  CodigoSunat,
    short?  Longitud,
    bool    Activo);
