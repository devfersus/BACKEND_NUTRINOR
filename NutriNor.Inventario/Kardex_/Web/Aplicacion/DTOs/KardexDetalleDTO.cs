namespace NutriNor.Inventario.Kardex_.Web.Aplicacion.DTOs;

public record KardexDetalleDTO(
    long     Id,
    int      IdProducto,
    int      IdAlmacen,
    int?     IdProductoLote,
    DateTime FechaHora,
    char     TipoMovimiento,
    string   Origen,
    int?     IdOrigen,
    string?  Descripcion,
    decimal  Cantidad,
    decimal  PrecioCompra,
    decimal  Saldo);
