namespace NutriNor.Compras.Compra_.Web.Aplicacion.DTOs;

public record RegistrarCompraDTO(
    int                              IdProveedor,
    string                           TipoCompra,
    DateOnly                         FechaCompra,
    short                            IdTipoDocumentoCompra,
    string?                          NumeroDocumento,
    int                              IdMoneda,
    decimal                          TipoCambio,
    int                              IdAlmacen,
    string?                          GuiasRemision,
    DateOnly?                        FechaVencimiento,
    string?                          Observacion,
    decimal?                         SubtotalManual,
    int?                             IdOrdenCompra,
    int?                             IdCompraOrigen,
    int?                             IdUsuario,
    List<RegistrarDetalleCompraDTO>  Detalles,
    List<RegistrarGastoCompraDTO>    Gastos);

public record RegistrarDetalleCompraDTO(
    short    NumeroItem,
    int      IdProducto,
    int      IdUnidadMedida,
    decimal  Cantidad,
    decimal  CantidadBase,
    decimal  Importe,
    string   TipoIgv,
    decimal  ValorCompra,
    decimal  Impuesto,
    decimal  PrecioUnitario,
    decimal  Gasto,
    decimal  CostoUnitario,
    bool     EsRegalo,
    string?  CodigoLote,
    DateOnly? FechaVencimiento,
    int?     IdProductoLote,
    decimal? PrecioVenta,
    decimal? PorcentajeIncremento,
    List<RegistrarDetalleCompraPrecioUnidadDTO> PreciosUnidad);

public record RegistrarDetalleCompraPrecioUnidadDTO(
    int     IdUnidadMedida,
    decimal PrecioVenta);

public record RegistrarGastoCompraDTO(
    int     IdConcepto,
    decimal Monto,
    string? Nota);
