namespace NutriNor.Compras.OrdenCompra_.Web.Aplicacion.DTOs;

public record RegistrarOrdenCompraDTO(
    int                              IdProveedor,
    DateOnly                         FechaOrden,
    int                              IdMoneda,
    decimal                          TipoCambio,
    int                              IdAlmacen,
    string?                          Observacion,
    int?                             IdUsuario,
    string                           Serie,
    List<RegistrarDetalleOrdenCompraDTO> Detalles);

public record RegistrarDetalleOrdenCompraDTO(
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
