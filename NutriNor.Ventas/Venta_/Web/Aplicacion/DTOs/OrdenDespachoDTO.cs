namespace NutriNor.Ventas.Venta_.Web.Aplicacion.DTOs;

public record OrdenDespachoDTO(
    int      Id,
    int      IdVenta,
    int      IdAlmacen,
    DateOnly FechaDespacho,
    string?  Observacion,
    string   Estado,
    int?     IdUsuario,
    DateTime FechaRegistro,
    List<DetalleOrdenDespachoDTO> Detalles);

public record DetalleOrdenDespachoDTO(
    int     Id,
    int     IdProducto,
    int     IdUnidadMedida,
    decimal Cantidad,
    short   NumeroItem);

public record RegistrarOrdenDespachoDTO(
    int      IdVenta,
    int      IdAlmacen,
    DateOnly FechaDespacho,
    string?  Observacion,
    int?     IdUsuario,
    List<RegistrarDetalleOrdenDespachoDTO> Detalles);

public record RegistrarDetalleOrdenDespachoDTO(
    int     IdProducto,
    int     IdUnidadMedida,
    decimal Cantidad,
    short   NumeroItem);
