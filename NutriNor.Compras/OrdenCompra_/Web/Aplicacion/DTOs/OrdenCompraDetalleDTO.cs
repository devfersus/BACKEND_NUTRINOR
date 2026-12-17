namespace NutriNor.Compras.OrdenCompra_.Web.Aplicacion.DTOs;

public record OrdenCompraDetalleDTO(
    int                          Id,
    string                       Serie,
    int                          Correlativo,
    string?                      NumeroComprobante,
    int                          IdProveedor,
    DateOnly                     FechaOrden,
    int                          IdMoneda,
    decimal                      TipoCambio,
    int                          IdAlmacen,
    string?                      Observacion,
    decimal                      Subtotal,
    decimal                      Igv,
    decimal                      Total,
    string                       Estado,
    int?                         IdCompra,
    int?                         IdUsuario,
    DateTime                     FechaRegistro,
    DateTime?                    FechaEliminacion,
    List<DetalleOrdenCompraDTO>  Detalles);

public record DetalleOrdenCompraDTO(
    int      Id,
    short    NumeroItem,
    int      IdProducto,
    int      IdUnidadMedida,
    decimal  Cantidad,
    decimal  Importe,
    string   TipoIgv,
    decimal  ValorCompra,
    decimal  Impuesto,
    decimal  PrecioUnitario,
    DateOnly? FechaVencimiento,
    string?  CodigoLote);
