namespace NutriNor.Almacen.MovimientoInventario_.Web.Aplicacion.DTOs;

public record DetalleMovimientoDTO(
    int     Id,
    short   NumeroItem,
    int     IdProducto,
    int     IdUnidadMedida,
    decimal Cantidad,
    decimal CantidadBase,
    decimal CostoUnitario,
    int?    IdProductoLote);

public record RegistrarDetalleMovimientoDTO(
    short   NumeroItem,
    int     IdProducto,
    int     IdUnidadMedida,
    decimal Cantidad,
    decimal CantidadBase,
    decimal CostoUnitario,
    int?    IdProductoLote);
