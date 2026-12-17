namespace NutriNor.Ventas.Catalogos_.Web.Aplicacion.DTOs;

public record SerieDTO(
    int    Id,
    string Serie,
    short  IdTipoComprobante,
    string NombreTipoComprobante,
    int    Correlativo,
    bool   Activo);

public record RegistrarSerieDTO(
    string Serie,
    short  IdTipoComprobante);

public record ActualizarSerieDTO(
    string Serie,
    short  IdTipoComprobante,
    bool   Activo);
