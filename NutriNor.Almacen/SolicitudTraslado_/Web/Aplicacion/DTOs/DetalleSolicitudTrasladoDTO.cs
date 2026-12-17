namespace NutriNor.Almacen.SolicitudTraslado_.Web.Aplicacion.DTOs;

public record DetalleSolicitudTrasladoDTO(
    int     Id,
    short   NumeroItem,
    int     IdProducto,
    int     IdUnidadMedida,
    decimal Cantidad);

public record RegistrarDetalleSolicitudTrasladoDTO(
    short   NumeroItem,
    int     IdProducto,
    int     IdUnidadMedida,
    decimal Cantidad);
