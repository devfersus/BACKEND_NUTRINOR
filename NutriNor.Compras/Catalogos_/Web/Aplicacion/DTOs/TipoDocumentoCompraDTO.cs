namespace NutriNor.Compras.Catalogos_.Web.Aplicacion.DTOs;

public record TipoDocumentoCompraDTO(
    short   Id,
    string  Nombre,
    string? CodigoSunat,
    bool    Activo);
