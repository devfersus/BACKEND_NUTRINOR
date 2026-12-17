namespace NutriNor.Inventario.Kardex_.Web.Aplicacion.DTOs;

public record RegistrarKardexDTO(
    int      IdProducto,
    int      IdAlmacen,
    int?     IdProductoLote,
    char     TipoMovimiento,
    string   Origen,
    int?     IdOrigen,
    string?  Descripcion,
    decimal  Cantidad,
    decimal  PrecioCompra,
    decimal  Saldo);
