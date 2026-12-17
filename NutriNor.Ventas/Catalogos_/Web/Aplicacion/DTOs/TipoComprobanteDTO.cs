namespace NutriNor.Ventas.Catalogos_.Web.Aplicacion.DTOs;

public record TipoComprobanteDTO(
    short   Id,
    string  Nombre,
    string? CodigoSunat,
    bool    EsElectronico,
    bool    Activo);
